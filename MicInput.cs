using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Speech.AudioFormat;
using System.Threading;

// One capture session, opened only for an explicit mic test or game voice press.
// The worker owns all native buffers. Neither the UI nor the speech engine has
// to wait for the capture driver when cancelling a blocking read.
internal sealed class MicInput : Stream {
    const int Rate=16000, BytesPerSecond=Rate*2, Block=BytesPerSecond/50;
    const int Done=1, CallbackEvent=0x50000;
    static readonly int HeaderSize=Marshal.SizeOf(typeof(Header));
    static readonly int FlagsOffset=Marshal.OffsetOf(typeof(Header),"flags").ToInt32();
    static readonly int RecordedOffset=Marshal.OffsetOf(typeof(Header),"recorded").ToInt32();
    public static SpeechAudioFormatInfo Format {
        get {return new SpeechAudioFormatInfo(Rate,AudioBitsPerSample.Sixteen,AudioChannel.Mono);}
    }

    [StructLayout(LayoutKind.Sequential, Pack=2)]
    struct WaveFormat {
        public ushort tag,channels;
        public uint samples,bytes;
        public ushort align,bits,extra;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Header {
        public IntPtr data;
        public uint length,recorded;
        public UIntPtr user;
        public uint flags,loops;
        public IntPtr next;
        public UIntPtr reserved;
    }
    [DllImport("winmm.dll")] static extern int waveInOpen(out IntPtr device,uint index,ref WaveFormat fmt,IntPtr signal,IntPtr instance,int options);
    [DllImport("winmm.dll")] static extern int waveInPrepareHeader(IntPtr device,IntPtr header,int size);
    [DllImport("winmm.dll")] static extern int waveInAddBuffer(IntPtr device,IntPtr header,int size);
    [DllImport("winmm.dll")] static extern int waveInStart(IntPtr device);
    [DllImport("winmm.dll")] static extern int waveInReset(IntPtr device);
    [DllImport("winmm.dll")] static extern int waveInUnprepareHeader(IntPtr device,IntPtr header,int size);
    [DllImport("winmm.dll")] static extern int waveInClose(IntPtr device);

    static void Check(int result) {
        switch(result){
            case 0:return;
            case 2:case 5:case 6:throw new IOException("Microphone disconnected. Choose an available input.");
            case 4:case 12:throw new IOException("Microphone busy. Close other recording apps or choose another input.");
            case 8:throw new IOException("Check Windows microphone access for desktop apps.");
            case 32:throw new IOException("This input cannot supply speech audio. Choose another microphone.");
            default:throw new IOException("Microphone unavailable (Windows audio error "+result+").");
        }
    }

    readonly object sync=new object();
    readonly byte[] ring=new byte[BytesPerSecond];
    readonly byte[] block=new byte[Block];
    readonly IntPtr[] slots=new IntPtr[10];
    readonly Stopwatch clock=Stopwatch.StartNew();
    readonly Thread worker;
    AutoResetEvent signal;
    IntPtr device;
    int prepared,head,available,peak;
    long lastBlock,position;
    volatile bool stopping;
    bool failed;

    public MicInput(int index) {
        if(index < -1)throw new ArgumentOutOfRangeException("index");
        var format=new WaveFormat{tag=1,channels=1,samples=Rate,bytes=BytesPerSecond,align=2,bits=16};
        signal=new AutoResetEvent(false);
        try {
            IntPtr opened;
            Check(waveInOpen(out opened,unchecked((uint)index),ref format,signal.SafeWaitHandle.DangerousGetHandle(),IntPtr.Zero,CallbackEvent));
            device=opened;
            for(int i=0;i<slots.Length;i++){
                var p=slots[i]=Marshal.AllocHGlobal(HeaderSize+Block);
                var header=new Header{data=IntPtr.Add(p,HeaderSize),length=Block};
                Marshal.StructureToPtr(header,p,false);
                Check(waveInPrepareHeader(device,p,HeaderSize));
                prepared++;
                Check(waveInAddBuffer(device,p,HeaderSize));
            }
            Check(waveInStart(device));
            lastBlock=clock.ElapsedMilliseconds;
            worker=new Thread(Capture){IsBackground=true,Name="RDA microphone"};
            worker.Start();
        }catch{
            ReleaseDevice();
            throw;
        }
    }

    void Capture() {
        int next=0;
        try {
            while(!stopping){
                // A single event can report several returned headers. Only
                // read headers marked WHDR_DONE and reuse them in queue order.
                signal.WaitOne(75);
                while(!stopping){
                    var p=slots[next];
                    if((Marshal.ReadInt32(p,FlagsOffset)&Done)==0)break;
                    int count=Math.Min(Block,Marshal.ReadInt32(p,RecordedOffset))&~1;
                    if(count>0){
                        Marshal.Copy(IntPtr.Add(p,HeaderSize),block,0,count);
                        Push(count);
                    }
                    if(stopping)break;
                    Marshal.WriteInt32(p,RecordedOffset,0);
                    Check(waveInAddBuffer(device,p,HeaderSize));
                    next=(next+1)%slots.Length;
                }
                if(Stalled)break;
            }
        }catch(Exception){
            lock(sync)failed=true;
        }finally{
            Stop();
            ReleaseDevice();
        }
    }
    void ReleaseDevice() {
        if(device!=IntPtr.Zero)waveInReset(device);
        for(int i=0;i<slots.Length;i++){
            var p=slots[i];
            if(p==IntPtr.Zero)continue;
            // Never free a header still owned by an unresponsive driver.
            if(i>=prepared||waveInUnprepareHeader(device,p,HeaderSize)==0)
                Marshal.FreeHGlobal(p);
        }
        if(device!=IntPtr.Zero)waveInClose(device);
        lock(sync){signal.Dispose();signal=null;}
    }

    void Push(int count) {
        int max=0;
        for(int i=0;i<count;i+=2){
            int sample=unchecked((short)(block[i]|(block[i+1]<<8)));
            max=Math.Max(max,Math.Abs(sample));
        }
        lock(sync){
            if(stopping)return;
            peak=Math.Max(peak,max);
            lastBlock=clock.ElapsedMilliseconds;
            // Keep at most a second of unread PCM if recognition falls behind.
            int drop=available+count-ring.Length;
            if(drop>0){head=(head+drop)%ring.Length;available-=drop;}
            int tail=(head+available)%ring.Length;
            int first=Math.Min(count,ring.Length-tail);
            Buffer.BlockCopy(block,0,ring,tail,first);
            if(first<count)Buffer.BlockCopy(block,first,ring,0,count-first);
            available+=count;
            Monitor.PulseAll(sync);
        }
    }
    public int Peak {
        get {
            int raw;
            lock(sync){raw=peak;peak=0;}
            // Map the last interval's peak from -60..0 dBFS to 0..100.
            return raw<33 ? 0 : (int)Math.Round(100+Math.Log10(raw/32768.0)*(100.0/3));
        }
    }
    public bool Stalled {
        get {
            lock(sync){
                if(!stopping&&clock.ElapsedMilliseconds-lastBlock>2500)failed=true;
                return failed;
            }
        }
    }
    public void Stop() {
        lock(sync){
            if(stopping)return;
            stopping=true;
            Monitor.PulseAll(sync);
            signal.Set();
        }
    }
    protected override void Dispose(bool disposing) {
        if(disposing){
            Stop();
            if(worker!=null&&Thread.CurrentThread!=worker)worker.Join(350);
        }
        base.Dispose(disposing);
    }
    public override int Read(byte[] data,int offset,int count) {
        if(data==null)throw new ArgumentNullException("data");
        if(offset<0||count<0||count>data.Length-offset)throw new ArgumentOutOfRangeException();
        int copied=0;
        lock(sync){
            // SAPI treats a short read as EOF. Supply the entire request unless
            // the owner stopped capture, then return any buffered tail once.
            while(copied<count){
                if(available==0){
                    if(stopping)break;
                    Monitor.Wait(sync);
                    continue;
                }
                int n=Math.Min(count-copied,Math.Min(available,ring.Length-head));
                Buffer.BlockCopy(ring,head,data,offset+copied,n);
                head=(head+n)%ring.Length;available-=n;copied+=n;
            }
            position+=copied;
        }
        return copied;
    }
    public override bool CanRead {get{return true;}}
    public override bool CanSeek {get{return false;}}
    public override bool CanWrite {get{return false;}}
    public override long Length {get{return long.MaxValue;}}
    public override long Position {get{lock(sync)return position;}set{throw new NotSupportedException();}}
    // SAPI asks for the current byte position before reading even on a
    // non-seekable input. Only accept queries that do not move the cursor.
    public override long Seek(long offset,SeekOrigin origin){
        lock(sync){
            if((origin==SeekOrigin.Current&&offset==0)||(origin==SeekOrigin.Begin&&offset==position))
                return position;
            throw new NotSupportedException();
        }
    }
    public override void Flush(){}
    public override void SetLength(long value){throw new NotSupportedException();}
    public override void Write(byte[] data,int offset,int count){throw new NotSupportedException();}
}

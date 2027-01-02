using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

using System.IO;
using System.Collections.Generic;
using System.Linq;

// Resolve a saved endpoint to its current waveIn index each time. The index
// can change when a headset connects. No Windows routing or level changes.
internal sealed class MicChoice {
    public readonly int Index;
    public readonly string Id,Name;
    public readonly int VolumePercent;
    public readonly bool Muted;
    public MicChoice(int index,string id,string name,int volume,bool muted){
        Index=index;Id=id;Name=name;VolumePercent=volume;Muted=muted;
    }
    public string Caption {
        get{return Name+(Muted?"  /  Muted":VolumePercent>=0?"  /  "+VolumePercent+"%":"");}
    }
    static string Settings {get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"RDA Voice","input.txt");}}
    public static string Load(){
        try{
            var f=new FileInfo(Settings);
            if(f.Exists&&f.Length<=1024)return File.ReadAllText(Settings).Trim();
        }catch(Exception){}
        return "";
    }
    public static bool Remember(string id){
        try{
            Directory.CreateDirectory(Path.GetDirectoryName(Settings));
            File.WriteAllText(Settings,id,new UTF8Encoding(false));return true;
        }catch(Exception){return false;}
    }
    internal static class Sources {
 [ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class EnumCOM {}
 [ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface EnumAudio {
  void EnumAudioEndpoints();
  void GetDefaultAudioEndpoint(int flow,int role,out Device ep);
  void GetDevice([MarshalAs(UnmanagedType.LPWStr)] string name,out Device ep);
 }
 [ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface Device {
   void Activate(ref Guid iid, uint cls,IntPtr opt,[MarshalAs(UnmanagedType.IUnknown)]out object obj);
   void OpenPropertyStore();
   void GetId([MarshalAs(UnmanagedType.LPWStr)]out string id);
 }
 [ComImport,Guid("5CDF2C82-841E-4546-9722-0CF74078229A"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface Volume {
   void Reg();void Unreg();void ChannelCount();void Master();void Scalar();void GetMaster();
   void GetMasterVolumeLevelScalar(out float f);
   void SetChannel();void SetChannelScalar();void GetChannel();void GetChannelScalar();void SetMute();
   void GetMute([MarshalAs(UnmanagedType.Bool)]out bool muted);
 }
 [DllImport("winmm.dll")]static extern int waveInGetNumDevs();
 [DllImport("winmm.dll")]static extern int waveInMessage(IntPtr dev,int msg,IntPtr a,IntPtr b);

    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
    struct Caps {
        public ushort manufacturer,product;
        public uint driver;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]public string name;
        public uint formats;
        public ushort channels,reserved;
    }
    [DllImport("winmm.dll",CharSet=CharSet.Unicode)]static extern int waveInGetDevCapsW(IntPtr index,out Caps caps,int size);
    static string EndpointId(int i){
        var data=Marshal.AllocHGlobal(4096);
        try{
            // DRV_QUERYFUNCTIONINSTANCEIDSIZE / DRV_QUERYFUNCTIONINSTANCEID
            Marshal.WriteInt32(data,0);
            if(waveInMessage((IntPtr)i,0x812,data,IntPtr.Zero)!=0)return "";
            int n=Marshal.ReadInt32(data);
            if(n<4||n>4096||n%2!=0||waveInMessage((IntPtr)i,0x811,data,(IntPtr)n)!=0)return "";
            return Marshal.PtrToStringUni(data,n/2).TrimEnd('\0');
        }finally{Marshal.FreeHGlobal(data);}
    }
    static string Label(string endpoint,string fallback){
        try{
            int suffix=endpoint.LastIndexOf('{');
            Guid n;
            if(suffix<0||!Guid.TryParse(endpoint.Substring(suffix),out n))return fallback;
            using(var properties=Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio\Capture\"+n.ToString("B")+@"\Properties")){
                if(properties==null)return fallback;
                var type=properties.GetValue("{a45c254e-df1c-4efd-8020-67d146a850e0},2") as string;
                var name=properties.GetValue("{b3f8fa53-0004-438e-9003-51a46e139bfc},6") as string;
                if(String.IsNullOrEmpty(name)||String.IsNullOrEmpty(type))return fallback;
                return name+" — "+type;
            }
        }catch(Exception){return fallback;}
    }
    public static List<MicChoice> Choices(){
        var available=new List<MicChoice>();
        EnumAudio en=null;
        Device preferred=null;
        string standard="";
        try{
            try{
                en=(EnumAudio)new EnumCOM();
                en.GetDefaultAudioEndpoint(1,0,out preferred);
                preferred.GetId(out standard);
            }catch(COMException){}
            var count=waveInGetNumDevs();
            for(int i=0;i<count;i++){
                string id=EndpointId(i);
                Caps caps;
                if(waveInGetDevCapsW((IntPtr)i,out caps,Marshal.SizeOf(typeof(Caps)))!=0)continue;
                int percent=-1;
                bool muted=false;
                Device ep=null;
                object obj=null;
                if(id.Length>0&&en!=null)try{
                    en.GetDevice(id,out ep);
                    var guid=typeof(Volume).GUID;
                    ep.Activate(ref guid,23,IntPtr.Zero,out obj);
                    float v;
                    ((Volume)obj).GetMasterVolumeLevelScalar(out v);
                    ((Volume)obj).GetMute(out muted);
                    percent=(int)Math.Round(100*v);
                }catch(COMException){}finally{
                    if(obj!=null)Marshal.ReleaseComObject(obj);
                    if(ep!=null)Marshal.ReleaseComObject(ep);
                }
                string title=Label(id,caps.name);
                if(id.Length==0)id="legacy:"+title;
                available.Add(new MicChoice(i,id,title,percent,muted));
            }
        }finally{
            if(preferred!=null)Marshal.ReleaseComObject(preferred);
            if(en!=null)Marshal.ReleaseComObject(en);
        }
        var active=available.FirstOrDefault(x=>x.Id==standard);
        var label=active==null?"Windows default":"Default · "+active.Name;
        available.Insert(0,new MicChoice(active==null?-1:active.Index,"",label,active==null?-1:active.VolumePercent,active!=null&&active.Muted));
        return available;
    }
    }
    public static MicChoice Find(string id){
        var match=Sources.Choices().Where(c=>c.Id==id).ToList();
        return match.Count==1?match[0]:null;
    }
}

// RDA Voice for Windows. No cloud requests, hotkey hooks or recorded files.
// Build with .NET Framework 4.8 csc and the desktop System.Speech assembly.
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Speech.Recognition;
using System.Speech.Synthesis;

static class Words
{
    static readonly string[] Fixed = (
        "on me|follow me|fall in|fall in on me|form up on me|with me|regroup|regroup on me|rally on me|hold position|stay here|stop|hold here|stand down|cancel orders|move there|move here|move up|go over there|move to my mark|"+
        "check that out|check it out|check this out|go check that out|investigate that|check the area|clear the area|clear this area|secure the area|secure this area|secure that area|secure the perimeter|secure this room|secure the room|secure the building|enter the building|enter the room|go inside|"+
        "retrieve that|pick that up|protect the area|guard the area|defend the area|defend this position|hold this position|attack that position|attack the area|release detainee|release the detainee|release prisoner|cancel arrest|protect me|cover me|"+
        "tower request landing|tower request take off|tower request takeoff|tower inbound|tower request departure|tower request permission to land|tower request clearance for take off|"+
        "command open the main gate|command request gate passage|command open the gate|command permission to patrol|command permission to explore|command request patrol|command request exploration|command patrol east|command patrol west|command patrol the mine|command status|command return to base|command patrol complete|"+
        "parker how much ore got through|parker are we making money|parker what is the quota|parker where are the trucks|parker can the crew take a break|parker can you hold the shuttle|parker what do you need me to do|parker how do I get through the gate|parker what about the navi|parker why are you playing golf|parker how many more do we need|parker what happens next|parker how are things going|parker who are you|parker what is happening at the mine|parker hello"
    ).ToLowerInvariant().Split('|');
    public static HashSet<string> Build(string names)
    {
        var set=new HashSet<string>(Fixed, StringComparer.OrdinalIgnoreCase);
        foreach(var area in new[]{"harbour","base"}){
            foreach(var phrase in new[]{"tower request landing at {0}","tower request landing at the {0}","tower request take off from {0}","tower request take off from the {0}","{0} tower request landing","{0} tower request take off","tower inbound to {0}"})
                set.Add(String.Format(phrase,area));
        }
        foreach (var formation in new[]{"single column","single file","column","double column","wedge","line","line abreast","automatic"})
            foreach(var form in new[]{"{0} on me","form {0}","{0} formation","{0}"})
                set.Add(String.Format(form,formation));
        var people=new HashSet<string>(new[]{"him","her","them","that person","that one","that enemy","this person","that soldier","parker selfridge"});
        foreach(var name in names.Split('\n').Take(60)){
            var id=name.Trim().ToLowerInvariant();
            if(!Regex.IsMatch(id,@"^[a-z][a-z0-9 '-]{1,37}$") || id.Contains("--") || id.Contains("''") || id.Contains("  ")) continue;
            people.Add(id);
        }
        foreach(var who in people)
            foreach(var verb in new[]{"protect","secure","guard","escort","arrest","detain","attack","engage"}) set.Add(verb+" "+who);
        return set;
    }
    public static SpeechRecognitionEngine New()
    {
        var available=SpeechRecognitionEngine.InstalledRecognizers().Where(i=>i.Culture.TwoLetterISOLanguageName=="en");
        var info=available.FirstOrDefault(i=>i.Culture.Equals(CultureInfo.CurrentCulture))??available.FirstOrDefault();
        if(info==null) throw new InvalidOperationException("Install an English speech recognition language in Windows settings.");
        return new SpeechRecognitionEngine(info);
    }
    public static HashSet<string> Load(SpeechRecognitionEngine engine,string names)
    {
        var terms=Build(names);
        var grammar=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
        grammar.Append(new Choices(terms.OrderBy(x=>x).ToArray()));
        var g=new Grammar(grammar);
        engine.UnloadAllGrammars();
        engine.LoadGrammar(g);
        return terms;
    }
    // Keep dictation on a separate recognizer. An unavailable grammar must
    // never fall through to the order vocabulary.
    public static SpeechRecognitionEngine Dictation(){
        foreach(var info in SpeechRecognitionEngine.InstalledRecognizers()
            .Where(i=>i.Culture.TwoLetterISOLanguageName=="en")
            .OrderByDescending(i=>i.Culture.Equals(CultureInfo.CurrentCulture))){
            SpeechRecognitionEngine engine=null;
            try{
                engine=new SpeechRecognitionEngine(info);
                engine.LoadGrammar(new DictationGrammar());
                return engine;
            }catch(Exception){if(engine!=null)engine.Dispose();}
        }
        return null;
    }
    static readonly Regex address=new Regex(
        @"^(?:(?:hey|hi|hello|excuse me|good morning|good afternoon|good evening)[ ,.!?\-]+)?"+
        @"(?:(?:(?:mr\.?|mister) +)?(?:parker(?: +selfridge)?|selfridge)(?:[ ,.!?\-]+|$))+",
        RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
    public static string Question(string text){
        if(String.IsNullOrWhiteSpace(text)||text.Length>512||text.Any(Char.IsControl))return null;
        var clean=Regex.Replace(text,@"\s+"," ").Trim();
        var match=address.Match(clean);
        if(!match.Success)return null;
        clean=Regex.Replace(clean.Substring(match.Length),@"[^\p{L}\p{M}\p{N}.,?!'’\- ]+"," ").Trim();
        if(clean.Length==0)clean="hello";
        var phrase="Parker "+clean;
        return Encoding.UTF8.GetByteCount(phrase)<=176?phrase:null;
    }
    static void CheckDictation(List<string> rows,SpeechSynthesizer speaker){
        if(Question("Parker, Parker Selfridge, tell me more")!="Parker tell me more"
            || Question("Parker!")!="Parker hello" || Question("Mr. Selfridge, are you busy?")!="Parker are you busy?"
            || Question("Hey Parker, why")!="Parker why" || Question("Selfridge")!="Parker hello"
            || Question("command status")!=null || Question("arrest him")!=null || Question("What about Parker")!=null
            || Question("Parker's truck")!=null || Question("Parker\ncommand status")!=null || Question("Parkers")!=null
            || Question("Parker "+new string('a',169))==null || Question("Parker "+new string('é',85))!=null)
            throw new InvalidOperationException("Parker prefix or UTF-8 limit failed.");
        rows.Add("PASS addressed questions, greetings, rejection of unrelated speech and 176-byte limit.");
        VoiceSignal.Check();
        rows.Add("PASS bind handling, VC confirmation, timeout, release, stale and cross-session rejection.");
        using(var engine=Dictation()){
            if(engine==null){
                rows.Add("English dictation unavailable. Type questions in normal chat.");
                return;
            }
            const string sentence="Parker what are we going to do about the people working at the mine";
            using(var wav=new MemoryStream())
            using(var done=new System.Threading.ManualResetEvent(false)){
                speaker.SetOutputToWaveStream(wav);
                speaker.Speak(sentence);
                speaker.SetOutputToNull();
                wav.Position=0;
                engine.SetInputToWaveStream(wav);
                var pieces=new List<string>();
                Exception error=null;
                float confidence=0;
                engine.SpeechRecognized+=delegate(object sender,SpeechRecognizedEventArgs e){
                    if(sender!=engine)return;
                    confidence=e.Result.Confidence;
                    if(confidence>=.30f)pieces.Add(e.Result.Text);
                };
                engine.RecognizeCompleted+=delegate(object sender,RecognizeCompletedEventArgs e){
                    error=e.Error;done.Set();
                };
                engine.RecognizeAsync(RecognizeMode.Multiple);
                if(!done.WaitOne(12000)){
                    engine.RecognizeAsyncCancel();
                    throw new TimeoutException("Dictation self-test timed out.");
                }
                engine.SetInputToNull();
                if(error!=null)throw error;
                var text=Question(String.Join(" ",pieces));
                rows.Add("Dictation "+engine.RecognizerInfo.Culture.Name+" | input: "+sentence);
                rows.Add("Dictation result | "+(text??"rejected")+" | "+confidence.ToString("F2",CultureInfo.InvariantCulture));
                if(text==null)throw new InvalidOperationException("Synthetic dictation produced no question.");
            }
        }
    }
    public static string Accept(RecognitionResult r,HashSet<string> known,double threshold){
        if(r==null || !known.Contains(r.Text)) return null;
        var phrase=r.Text.ToLowerInvariant();
        if(phrase.StartsWith("attack ")||phrase.StartsWith("engage ")||phrase.StartsWith("arrest ")||phrase.StartsWith("detain ")) threshold=Math.Max(threshold,.74);
        if(r.Confidence<threshold) return null;
        return phrase;
    }
    // Entry point for synthetic QA only. Does not select a microphone.
    public static int Test(string log){
        var rows=new List<string>();
        int verified=0;
        try{
            using(var engine=New())
            using(var speaker=new SpeechSynthesizer()){
                var terms=Load(engine,"river\ntaylor\nfox\nreed\ncaptain mason\nrifleman 12");
                var voice=speaker.GetInstalledVoices().FirstOrDefault(v=>v.Enabled && v.VoiceInfo.Culture.Equals(engine.RecognizerInfo.Culture));
                if(voice!=null) speaker.SelectVoice(voice.VoiceInfo.Name);
                rows.Add("Local speech test | "+speaker.Voice.Name+" | "+engine.RecognizerInfo.Culture.Name+" | "+terms.Count+" phrases");
                foreach(var line in new[]{"single column on me","check that out","secure the area","on me","wedge formation","attack that enemy","arrest him","arrest her","protect that person","protect captain mason","tower request landing","tower request take off","command open the main gate","command permission to patrol","parker what is the quota","parker why are you playing golf","harbour tower request landing","tower request take off from harbour","tower request landing at base","base tower request take off"}){
                    using(var wav=new MemoryStream()){
                        speaker.SetOutputToWaveStream(wav);
                        speaker.Speak(line);
                        speaker.SetOutputToNull();
                        wav.Position=0;
                        engine.SetInputToWaveStream(wav);
                        var r=engine.Recognize();
                        engine.SetInputToNull();
                        var result=Accept(r,terms,.58);
                        var ok=result!=null && line.Replace("take off","takeoff")==result.Replace("take off","takeoff");
                        if(ok) verified++;
                        rows.Add((ok?"PASS ":"CHECK ")+line+" | "+(result??"rejected")+" | "+(r!=null?r.Confidence.ToString("F2",CultureInfo.InvariantCulture):"-"));
                    }
                }
                rows.Add(verified+" of 20. Synthetic English speech, no microphone.");
                CheckDictation(rows,speaker);
            }
        }catch(Exception e){rows.Add(e.ToString());verified=-1;}
        File.WriteAllLines(log,rows);
        return verified==20?0:1;
    }
}

// The game owns the proximity and visibility check. A local key can start
// input early, but only a live GMod voice transition authorizes a question.
sealed class VoiceSignal
{
    public string Source;
    public Keys Key;
    public bool On;
    static Keys Map(string bind){
        if(bind.Length==1 && bind[0]>='a' && bind[0]<='z')return (Keys)Char.ToUpperInvariant(bind[0]);
        if(bind.Length==1 && bind[0]>='0' && bind[0]<='9')return (Keys)bind[0];
        if(Regex.IsMatch(bind,@"^f(?:[1-9]|1[0-2])$"))return Keys.F1+(int.Parse(bind.Substring(1))-1);
        switch(bind){
            case "mouse1":return Keys.LButton; case "mouse2":return Keys.RButton;
            case "mouse3":return Keys.MButton; case "mouse4":return Keys.XButton1; case "mouse5":return Keys.XButton2;
            case "space":return Keys.Space; case "alt":return Keys.Menu; case "ctrl":return Keys.ControlKey;
            case "shift":return Keys.ShiftKey; case "capslock":return Keys.CapsLock; case "tab":return Keys.Tab;
            default:return Keys.None;
        }
    }
    public static VoiceSignal Parse(string line,string id,long now){
        string[] field=line.Trim().Split(' ');
        long date;
        if(field.Length!=4||field[0]!=id||!Regex.IsMatch(id,@"^[0-9]{15,17}$")
            ||!long.TryParse(field[1],out date)||date<now-2||date>now+1
            ||field[2].Length==0||field[2].Length>32||field[2].Any(Char.IsControl)
            ||(field[3]!="1"&&field[3]!="0"))return null;
        var bind=field[2].ToLowerInvariant();
        return new VoiceSignal{Source=id+" "+bind,Key=Map(bind),On=field[3]=="1"};
    }
    public static VoiceSignal Read(string root,string id,long now){
        if(root.Length==0||id.Length==0)return null;
        var file=new FileInfo(Path.Combine(root,"voice.txt"));
        try{
            if(!file.Exists||file.Length>100||(file.Attributes&FileAttributes.ReparsePoint)!=0)return null;
            return Parse(File.ReadAllText(file.FullName),id,now);
        }catch(IOException){return null;}catch(UnauthorizedAccessException){return null;}
    }
    public enum Action { Idle, Begin, Continue, Discard, Finish }
    public sealed class Gate{
        string source;
        bool armed,collecting,byKey,confirmed;
        long began;
        public void Reset(){source=null;armed=collecting=byKey=confirmed=false;}
        public Action Update(VoiceSignal signal,bool down,bool blocked,long ms){
            if(signal==null||signal.Source!=source||blocked){
                bool discard=collecting;
                Reset();
                if(signal!=null && !blocked){
                    source=signal.Source;
                    armed=!signal.On && !down;
                }
                return discard?Action.Discard:Action.Idle;
            }
            if(!collecting){
                if(!signal.On&&!down){armed=true;return Action.Idle;}
                if(!armed)return Action.Idle;
                armed=false;collecting=true;byKey=down;confirmed=signal.On;began=ms;
                return Action.Begin;
            }
            confirmed|=signal.On;
            if(byKey&&!down || confirmed&&!signal.On || ms-began>=10000 || !confirmed&&ms-began>=1100){
                collecting=false;
                return confirmed?Action.Finish:Action.Discard;
            }
            return Action.Continue;
        }
    }
    public static void Check(){
        const string id="1234567890123456", head=id+" 100 ";
        var idle=Parse(head+"v 0",id,100);
        var talking=Parse(head+"v 1",id,100);
        var noKey=Parse(head+"unbound 0",id,100);
        var live=Parse(head+"unbound 1",id,100);
        var g=new Gate();
        if(idle.Key!=Keys.V||Parse(head+"MOUSE4 0",id,100).Key!=Keys.XButton1||noKey.Key!=Keys.None
            ||Parse(head+"v 1","2234567890123456",100)!=null||Parse(head+"v 1",id,103)!=null
            ||Parse(head+"v 2",id,100)!=null||g.Update(talking,true,false,0)!=Action.Idle
            ||g.Update(idle,false,false,1)!=Action.Idle||g.Update(idle,true,false,2)!=Action.Begin
            ||g.Update(idle,false,false,3)!=Action.Discard||g.Update(idle,false,false,4)!=Action.Idle
            ||g.Update(idle,true,false,5)!=Action.Begin||g.Update(talking,true,false,10)!=Action.Continue
            ||g.Update(talking,false,false,20)!=Action.Finish||g.Update(talking,false,false,21)!=Action.Idle
            ||g.Update(noKey,false,false,25)!=Action.Idle||g.Update(live,false,false,26)!=Action.Begin
            ||g.Update(noKey,false,false,30)!=Action.Finish||g.Update(noKey,false,false,31)!=Action.Idle
            ||g.Update(live,false,false,32)!=Action.Begin||g.Update(live,false,false,10032)!=Action.Finish
            ||g.Update(idle,false,false,10033)!=Action.Idle||g.Update(talking,true,false,10034)!=Action.Begin
            ||g.Update(null,true,false,10035)!=Action.Discard
            ||g.Update(idle,false,false,10036)!=Action.Idle||g.Update(idle,true,false,10037)!=Action.Begin
            ||g.Update(idle,true,false,11137)!=Action.Discard||g.Update(talking,true,false,11138)!=Action.Idle
            ||g.Update(idle,false,false,11139)!=Action.Idle||g.Update(talking,true,false,11140)!=Action.Begin
            ||g.Update(talking,true,true,11141)!=Action.Discard)
            throw new InvalidOperationException("Voice confirmation self-test failed.");
    }
}

sealed class VoiceConsole:Form
{
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr handle, out uint pid);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    readonly Label state=new Label(), last=new Label();
    readonly ComboBox key=new ComboBox();
    readonly VoiceSignal.Gate gate=new VoiceSignal.Gate();
    IntPtr gameWindow;
    string activeVoice;
    bool confirmed,unclear;
    readonly Label capability=new Label();
    readonly Timer poll=new Timer{Interval=45};
    readonly Stopwatch clock=Stopwatch.StartNew();
    SpeechRecognitionEngine engine,dictation,active;
    readonly List<string> parts=new List<string>();
    bool asking;
    HashSet<string> terms;
    string folder="",id="",names="",activeId="",activeFolder="";
    // Lua receives serials as doubles. Microsecond-scale Unix serials
    // are exact across repeated presses and increase across app restarts.
    long began,refresh,recheck,seq=(DateTime.UtcNow.Ticks-621355968000000000L)/10L;
    bool running,stopping,disregard,held,recognizerReady;
    RecognitionResult candidate;
    static long Now {get {return (long)(DateTime.UtcNow-new DateTime(1970,1,1)).TotalSeconds;}}
    static readonly Color green=Color.FromArgb(160,220,186), gold=Color.FromArgb(243,204,85);
    static string ForegroundGame(){
        uint pid;
        if(GetWindowThreadProcessId(GetForegroundWindow(),out pid)==0)return "";
        using(var proc=Process.GetProcessById((int)pid)){
            if(proc.ProcessName!="gmod_win64" && proc.ProcessName!="gmod" && proc.ProcessName!="hl2")return "";
            var exe=Path.GetDirectoryName(proc.MainModule.FileName);
            var d=Path.Combine(exe,"garrysmod","data","rda_voice");
            if(Directory.Exists(d))return d;
        }
        return "";
    }
    void LabelAt(Label c,string text,int y,int height,float size,Color color,int x=23,int width=463){
        c.Text=text;c.Font=new Font("Segoe UI",size,FontStyle.Regular);
        c.ForeColor=color;c.SetBounds(x,y,width,height);Controls.Add(c);
    }
    static bool Down(Keys bind){
        return bind!=Keys.None && (GetAsyncKeyState((int)bind)&0x8000)!=0;
    }
    string KeysHint(){
        return key.Text+" orders"+(dictation==null?"":"   /   GMod voice for Parker");
    }
    void Bind(SpeechRecognitionEngine recognizer,int silence){
        recognizer.SpeechRecognized+=delegate(object sender,SpeechRecognizedEventArgs e){
            if(sender!=active||!running||disregard)return;
            if(asking){
                if(e.Result.Confidence>=.30f)parts.Add(e.Result.Text);else unclear=true;
            }else if(candidate==null)candidate=e.Result;
        };
        recognizer.RecognizeCompleted+=Completed;
        recognizer.EndSilenceTimeout=TimeSpan.FromMilliseconds(silence);
    }
    public VoiceConsole(){
        Text="RDA Voice   /   Field commands";
        BackColor=Color.FromArgb(16,28,26);
        ClientSize=new Size(504,378);
        AutoScaleMode=AutoScaleMode.Dpi;
        FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
        StartPosition=FormStartPosition.CenterScreen;
        LabelAt(new Label(),"RDA     /     FIELD RADIO",19,25,11,gold);
        LabelAt(state,"Preparing local speech…",51,49,15,green);
        LabelAt(new Label(),"Orders",114,25,10,Color.White,23,85);
        LabelAt(new Label(),"Parker   /   GMod voice chat",114,25,10,Color.White,238,245);
        key.DropDownStyle=ComboBoxStyle.DropDownList;
        key.Items.AddRange(new object[]{Keys.F6,Keys.F7,Keys.F8,Keys.F9,Keys.F10,Keys.F11});
        key.SelectedItem=Keys.F8;
        key.SetBounds(114,111,85,27);Controls.Add(key);
        LabelAt(capability,"Preparing English dictation…",153,42,10,green);
        LabelAt(new Label(),"Enable local voice in Q → RDA SEC-OPS → RP radio & voice. GMod voice chat can be heard by other players. Use a separate key for orders.",199,60,10,Color.Gainsboro);
        LabelAt(last,"Try “single column on me” or “check that out”.",263,58,10,gold);
        LabelAt(new Label(),"Windows English speech  •  No audio saved\nGMod receives the recognized words for server validation.",328,46,9,green);
        Shown+=delegate {
            try{
                engine=Words.New();
                terms=Words.Load(engine,"");
                Bind(engine,450);
                dictation=Words.Dictation();
                if(dictation!=null)Bind(dictation,750);
                capability.Text=dictation==null?"English dictation unavailable. Type Parker in ordinary game chat.":"Stand near Parker. Hold your normal voice key, then say “Parker” followed by your question. Up to 10 seconds.";
                recognizerReady=true;poll.Tick+=Tick;poll.Start();
            }catch(Exception e){state.Text="English speech unavailable";capability.Text="Type Parker and your question in normal chat.";last.Text=e.Message;}
        };
        FormClosing+=delegate{
            poll.Stop();disregard=true;
            foreach(var input in new[]{engine,dictation}){
                if(input==null)continue;
                input.RecognizeCompleted-=Completed;
                if(running && input==active)input.RecognizeAsyncCancel();
                input.Dispose();
            }
        };
    }
    static bool ReadLink(string root,out string token,out string people){
        token=people="";
        if(root.Length==0)return false;
        string path=Path.Combine(root,"session.txt");
        var fi=new FileInfo(path);
        if(!fi.Exists || fi.Length>3600 || (fi.Attributes&FileAttributes.ReparsePoint)!=0
            ||(new DirectoryInfo(root).Attributes&FileAttributes.ReparsePoint)!=0)return false;
        var rows=File.ReadAllLines(path);
        long date;
        if(rows.Length<2||!Regex.IsMatch(rows[0],@"^\d{15,17}$")||!long.TryParse(rows[1],out date)||date<Now-5||date>Now+1)return false;
        token=rows[0];people=String.Join("\n",rows.Skip(2).Take(60));
        return true;
    }
    void Send(string kind,string msg){
        if(folder.Length==0 || id.Length==0)return;
        var dest=Path.Combine(folder,"message.txt");
        var line=id+" "+(++seq)+" "+Now+" "+kind+" "+msg;
        try{
            var path=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
            try{
                File.WriteAllText(path,line,new UTF8Encoding(false));
                if(File.Exists(dest))File.Replace(path,dest,null);else File.Move(path,dest);
            }finally{if(File.Exists(path))File.Delete(path);}
        }catch(IOException){last.Text="Missed radio update. Please repeat.";}
    }
    void StopListening(bool cancel){
        if(cancel)disregard=true;
        if(!running||stopping)return;
        stopping=true;
        if(cancel)active.RecognizeAsyncCancel();
        else active.RecognizeAsyncStop();
    }
    void Completed(object sender,RecognizeCompletedEventArgs args){
        if(sender!=active)return;
        running=false;stopping=false;recheck=clock.ElapsedMilliseconds+1200;
        try{
            active.SetInputToNull();
            string token,people;
            if(disregard||activeId!=id||activeFolder!=folder||folder!=ForegroundGame()
                ||!ReadLink(folder,out token,out people)||token!=id)return;
            if(asking){
                var signal=VoiceSignal.Read(folder,id,Now);
                if(!confirmed || signal==null || signal.Source!=activeVoice || unclear || args.Error!=null)return;
                var question=Words.Question(String.Join(" ",parts));
                if(question==null)return;
                last.Text=question;
                Send("parker",question);
                return;
            }
            var phrase=Words.Accept(candidate,terms,.58);
            bool error=args.Error!=null;
            last.Text=error?"Check the Windows input device.":phrase??"Unclear. Hold the key, then try again.";
            Send(phrase!=null&&!error?"cmd":"info",last.Text);
        }catch(Exception e){last.Text=e.Message;}
        finally{state.Text=KeysHint();candidate=null;parts.Clear();active=null;}
    }
    void Tick(object sender,EventArgs args){
        if(!recognizerReady)return;
        var ms=clock.ElapsedMilliseconds;
        Keys orderKey=(Keys)key.SelectedItem;
        bool orders=Down(orderKey),start=orders&&!held;held=orders;
        try{
            var window=GetForegroundWindow();
            if(window!=gameWindow){
                gameWindow=window;gate.Reset();refresh=0;
                if(running)StopListening(true);
            }
            if(start || ms>=refresh){
                refresh=ms+(running||start?130:650);
                var dir=ForegroundGame();
                string session,people;
                if(!ReadLink(dir,out session,out people)){
                    gate.Reset();
                    if(running)StopListening(true);
                    state.Text=dir.Length==0?"Waiting for Garry's Mod":"Enable push-to-talk in the Q menu";
                    id=folder="";return;
                }
                if(id!=session||folder!=dir){
                    gate.Reset();
                    if(running)StopListening(true);
                }
                folder=dir;id=session;
                if(!running){
                    if(names!=people){
                        try{terms=Words.Load(engine,people);}
                        catch{terms=Words.Load(engine,"");}
                        names=people;
                    }
                    state.Text=KeysHint();
                    if(!start && ms>=recheck){
                        Send("ready",KeysHint());recheck=ms+2600;
                    }
                }
            }
            if(id.Length==0||GetForegroundWindow()!=gameWindow){
                gate.Reset();if(running)StopListening(true);return;
            }
            // Only observe the game's current voice key while the addon
            // reports a fresh, nearby conversation opportunity.
            var signal=VoiceSignal.Read(folder,id,Now);
            bool same=signal!=null && signal.Key==orderKey;
            bool voiceKey=signal!=null && Down(signal.Key);
            bool talking=signal!=null && (signal.On || voiceKey);
            bool conflict=orders&&!same;
            var step=gate.Update(signal,voiceKey,
                conflict||dictation==null||stopping||running&&!asking,ms);
            if(running){
                if(asking){
                    if(signal==null||signal.Source!=activeVoice||conflict||step==VoiceSignal.Action.Discard)
                        StopListening(true);
                    else if(step==VoiceSignal.Action.Finish){confirmed=true;StopListening(false);}
                }else if(talking)StopListening(true);
                else if(!orders||ms-began>=6000)StopListening(false);
                return;
            }
            if(same)state.Text="Change the orders key";
            bool parker=step==VoiceSignal.Action.Begin;
            if(!parker&&(!start||same||talking))return;
            var source=parker?signal.Source:null;
            string current,unused;
            if(ForegroundGame()!=folder || !ReadLink(folder,out current,out unused)||current!=id){
                gate.Reset();return;
            }
            signal=VoiceSignal.Read(folder,id,Now);
            if(parker){
                if(signal==null || signal.Source!=source || !(signal.On || Down(signal.Key))){gate.Reset();return;}
            }else if(!Down(orderKey)||signal!=null&&(signal.Key==orderKey||signal.On||Down(signal.Key)))return;
            activeId=id;activeFolder=folder;candidate=null;disregard=false;stopping=false;
            activeVoice=source;confirmed=unclear=false;
            asking=parker;active=asking?dictation:engine;parts.Clear();
            began=clock.ElapsedMilliseconds;
            active.SetInputToDefaultAudioDevice();
            running=true;
            active.RecognizeAsync(RecognizeMode.Multiple);
            state.Text=asking?"GMod voice   /   Parker":"Listening   /   Orders";
            if(!asking)Send("info","Listening");
        }catch(Exception e){
            last.Text="Speech input unavailable. "+e.Message;
            disregard=true;gate.Reset();
            try{if(running)active.RecognizeAsyncCancel();if(active!=null)active.SetInputToNull();}catch{}
            running=false;active=null;candidate=null;parts.Clear();refresh=ms+1600;
        }
    }
    [STAThread] static int Main(string[] args){
        if(args.Length==2&&args[0]=="--selftest")return Words.Test(args[1]);
        bool created;
        using(var mutex=new System.Threading.Mutex(true,@"Local\RDAFieldVoice713",out created)){
            if(!created){MessageBox.Show("RDA Voice is already running.");return 0;}
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new VoiceConsole());
        }
        return 0;
    }
}


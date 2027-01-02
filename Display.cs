// RDA Voice 0.7.29. All UI art is rendered locally with GDI+.
// RDA wordmark and four-circle geometry adapted from the Tactical addon.
// Cody escouade delta / Maxinvestigator (2017), Commons PD-textlogo
// https://commons.wikimedia.org/wiki/File:Resources_Development_Administration_(RDA).svg
// Fan project, unaffiliated with the rights holders.
using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Collections.Generic;

static class Brand {
    public static readonly Color Ink=Color.FromArgb(230,237,222);
    public static readonly Color Gold=Color.FromArgb(246,192,73);
    public static readonly Color Base=Color.FromArgb(12,21,20);
    public static readonly Color Lime=Color.FromArgb(154,224,177);
    static GraphicsPath Wordmark(){
        var p=new GraphicsPath(FillMode.Alternate);
        p.StartFigure();
        p.AddLine(207.753f,39.019f,207.753f,189.608f);
        p.AddLine(207.753f,189.608f,243.065f,189.608f);
        p.AddLine(243.065f,189.608f,243.065f,137.49f);
        p.AddLine(243.065f,137.49f,263.628f,137.49f);
        p.AddBezier(263.628f,137.49f,263.628f,137.49f,265.51f,149.452f,267.628f,155.74f);
        p.AddBezier(267.628f,155.74f,269.103f,160.12f,271.071f,164.39f,273.628f,168.24f);
        p.AddBezier(273.628f,168.24f,275.783f,171.486f,278.496f,174.369f,281.378f,176.99f);
        p.AddBezier(281.378f,176.99f,284.201f,179.559f,287.332f,181.816f,290.628f,183.74f);
        p.AddBezier(290.628f,183.74f,293.236f,185.264f,296.059f,186.403f,298.878f,187.49f);
        p.AddBezier(298.878f,187.49f,300.919f,188.278f,305.128f,189.608f,305.128f,189.608f);
        p.AddLine(305.128f,189.608f,415.378f,189.608f);
        p.AddBezier(415.378f,189.608f,431.909f,186.013f,445.022f,178.165f,455.503f,166.932f);
        p.AddBezier(455.503f,166.932f,465.095f,156.651f,471.425f,144.579f,473.664f,128.859f);
        p.AddBezier(473.664f,128.859f,475.194f,121.528f,475.18f,112.766f,474.731f,107.939f);
        p.AddBezier(474.731f,107.939f,475.129f,90.936f,466.273f,69.474f,452.378f,57.365f);
        p.AddBezier(452.378f,57.365f,441.865f,48.204f,428.278f,41.445f,415.378f,38.681f);
        p.AddLine(415.378f,38.681f,346.378f,38.681f);
        p.AddLine(346.378f,38.681f,346.378f,137.49f);
        p.AddLine(346.378f,137.49f,381.628f,137.49f);
        p.AddLine(381.628f,137.49f,381.628f,73.24f);
        p.AddBezier(381.628f,73.24f,381.628f,73.24f,397.282f,72.251f,403.378f,73.24f);
        p.AddBezier(403.378f,73.24f,406.31f,73.97f,408.677f,74.769f,411.247f,75.759f);
        p.AddBezier(411.247f,75.759f,420.746f,79.418f,428.744f,86.906f,434.017f,95.442f);
        p.AddBezier(434.017f,95.442f,437.529f,101.128f,438.931f,108.192f,438.951f,114.875f);
        p.AddBezier(438.951f,114.875f,438.972f,121.72f,437.596f,128.973f,434.017f,134.808f);
        p.AddBezier(434.017f,134.808f,428.77f,143.359f,420.533f,150.694f,411.247f,154.49f);
        p.AddBezier(411.247f,154.49f,408.814f,155.485f,403.378f,154.99f,403.378f,154.99f);
        p.AddLine(403.378f,154.99f,315.378f,155.49f);
        p.AddBezier(315.378f,155.49f,315.378f,155.49f,310.552f,155.185f,308.378f,154.24f);
        p.AddBezier(308.378f,154.24f,306.467f,153.41f,304.729f,152.076f,303.378f,150.49f);
        p.AddBezier(303.378f,150.49f,302.217f,149.129f,301.534f,147.405f,300.878f,145.74f);
        p.AddBezier(300.878f,145.74f,300.181f,143.972f,299.63f,142.124f,299.378f,140.24f);
        p.AddBezier(299.378f,140.24f,299.201f,138.919f,299.378f,136.24f,299.378f,136.24f);
        p.AddBezier(299.378f,136.24f,308.539f,133.147f,316.991f,127.947f,324.253f,119.115f);
        p.AddBezier(324.253f,119.115f,330.717f,110.79f,334.439f,99.018f,334.399f,89.155f);
        p.AddBezier(334.399f,89.155f,334.815f,80.952f,331.939f,71.335f,327.628f,64.24f);
        p.AddBezier(327.628f,64.24f,320.987f,52.451f,309.876f,42.459f,297.628f,39.019f);
        p.CloseFigure();
        p.StartFigure();
        p.AddLine(243.065f,71.24f,281.753f,71.74f);
        p.AddBezier(281.753f,71.74f,289.172f,71.605f,291.612f,74.046f,294.607f,76.499f);
        p.AddBezier(294.607f,76.499f,297.764f,79.854f,299.14f,83.201f,299.105f,87.365f);
        p.AddBezier(299.105f,87.365f,298.976f,92.08f,296.911f,96.455f,294.443f,98.899f);
        p.AddBezier(294.443f,98.899f,291.766f,101.663f,287.365f,104.021f,281.753f,103.49f);
        p.AddLine(281.753f,103.49f,243.065f,103.49f);
        p.CloseFigure();
        p.StartFigure();
        p.AddBezier(536.169f,38.681f,530.647f,39.524f,526.531f,38.336f,521.951f,39.591f);
        p.AddBezier(521.951f,39.591f,517.006f,40.946f,512.436f,43.618f,508.244f,46.57f);
        p.AddBezier(508.244f,46.57f,504.407f,49.272f,500.857f,52.505f,498.003f,56.23f);
        p.AddBezier(498.003f,56.23f,494.951f,60.213f,492.874f,64.887f,490.878f,69.49f);
        p.AddBezier(490.878f,69.49f,489.373f,72.96f,487.253f,80.24f,487.253f,80.24f);
        p.AddLine(487.253f,80.24f,487.253f,189.608f);
        p.AddLine(487.253f,189.608f,521.534f,189.608f);
        p.AddLine(521.534f,189.608f,521.534f,147.74f);
        p.AddLine(521.534f,147.74f,565.44f,147.74f);
        p.AddLine(565.44f,147.74f,565.44f,189.608f);
        p.AddLine(565.44f,189.608f,599.878f,189.608f);
        p.AddLine(599.878f,189.608f,599.878f,80.24f);
        p.AddBezier(599.878f,80.24f,599.878f,80.24f,596.868f,70.601f,594.512f,66.167f);
        p.AddBezier(594.512f,66.167f,592.516f,62.412f,589.969f,58.936f,587.176f,55.73f);
        p.AddBezier(587.176f,55.73f,584.234f,52.352f,580.998f,49.161f,577.344f,46.57f);
        p.AddBezier(577.344f,46.57f,573.261f,43.676f,568.866f,40.955f,564.051f,39.591f);
        p.AddBezier(564.051f,39.591f,559.793f,38.385f,552.294f,38.871f,550.805f,38.681f);
        p.AddBezier(550.805f,38.681f,544.623f,38.573f,543.155f,38.428f,536.169f,38.681f);
        p.CloseFigure();
        p.StartFigure();
        p.AddBezier(543.487f,71.49f,548.41f,71.477f,553.424f,73.404f,556.961f,76.24f);
        p.AddBezier(556.961f,76.24f,559.238f,78.084f,561.38f,80.285f,562.878f,82.803f);
        p.AddBezier(562.878f,82.803f,564.208f,85.04f,565.44f,90.115f,565.44f,90.115f);
        p.AddLine(565.44f,90.115f,565.44f,118.24f);
        p.AddLine(565.44f,118.24f,521.534f,118.24f);
        p.AddLine(521.534f,118.24f,521.534f,90.115f);
        p.AddBezier(521.534f,90.115f,521.534f,90.115f,523.373f,84.998f,524.878f,82.803f);
        p.AddBezier(524.878f,82.803f,526.616f,80.267f,528.875f,78.138f,531.294f,76.24f);
        p.AddBezier(531.294f,76.24f,535.166f,73.134f,538.861f,71.513f,543.487f,71.49f);
        p.CloseFigure();
        return p;
    }
    static void Emblem(Graphics g){
        using(var brush=new SolidBrush(Gold)){
            g.FillEllipse(brush,62.89f,161.5f,95,95);
            g.FillEllipse(brush,29.74f,.02f,95,95);
        }
        using(var brush=new SolidBrush(Ink))g.FillEllipse(brush,92.9f,71.1f,95,95);
        using(var pen=new Pen(Ink,9f))g.DrawEllipse(pen,4.45f,93.64f,86.1f,86.1f);
    }
    public static void Draw(Graphics g,float x,float y,float width){
        var saved=g.Save(); g.TranslateTransform(x,y);g.ScaleTransform(width/601,width/601);
        Emblem(g);
        using(var path=Wordmark())using(var brush=new SolidBrush(Ink))g.FillPath(brush,path);
        g.Restore(saved);
    }
    public static void SaveIcon(string filename){
        // Multi-resolution PNG icon, generated during the build from the same
        // geometry the desktop application renders in its header.
        var sizes=new[]{16,20,24,32,40,48,64,96,128,256};
        var images=new List<byte[]>();
        foreach(var size in sizes){
            using(var bitmap=new Bitmap(size,size,PixelFormat.Format32bppArgb))
            using(var g=Graphics.FromImage(bitmap))
            using(var image=new MemoryStream()){
                g.SmoothingMode=SmoothingMode.AntiAlias;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
                var s=size/300f;
                g.ScaleTransform(s,s);
                Point[] corners={new Point(0,40),new Point(40,0),new Point(260,0),new Point(300,40),new Point(300,260),new Point(260,300),new Point(40,300),new Point(0,260)};
                using(var brush=new SolidBrush(Base))g.FillPolygon(brush,corners);
                g.TranslateTransform(56,22);Emblem(g);
                bitmap.Save(image,ImageFormat.Png);images.Add(image.ToArray());
            }
        }
        using(var bw=new BinaryWriter(File.Create(filename))){
            bw.Write((short)0);bw.Write((short)1);bw.Write((short)images.Count);
            int offset=6+16*images.Count;
            for(int i=0;i<images.Count;i++){
                bw.Write((byte)sizes[i]);bw.Write((byte)sizes[i]);bw.Write((short)0);
                bw.Write((short)1);bw.Write((short)32);bw.Write(images[i].Length);bw.Write(offset);
                offset+=images[i].Length;
            }
            foreach(var bytes in images)bw.Write(bytes);
        }
    }
}

enum Link { Starting, Waiting, Disabled, Distant, Ready, Live, Processing, Error, Testing, TestMatched, TestHeard, TestMiss, TestSilent, TestError }

class Display:Form {
    const int W=648,H=496;
    static readonly Color
        Dim=Color.FromArgb(154,177,163),Line=Color.FromArgb(50,72,64),
        Pale=Color.FromArgb(202,217,201),TextWhite=Brand.Ink,Gold=Brand.Gold,Lime=Brand.Lime;
    readonly float factor;
    Link link=Link.Starting;
    string mode="",voiceKey="",detail="",last="";
    int level;
    string channel;
    readonly Button minimize,close,monitorTab,guideTab;
    protected readonly Button testMic;
    readonly Button pickMic;
    protected string inputId=MicChoice.Load();
    bool ShowInput {get{return !showGuide&&(link==Link.Waiting||link==Link.Disabled||HasTestResult||IsTesting);}}
    protected void SetMicCaption(MicChoice choice){
        string name=choice==null?"Unavailable · Select a microphone":choice.Caption;
        if(choice!=null){
            name=name.Replace("Virtual Audio Device (WDM) — Microfoon","Virtual Audio")
                .Replace("Virtual Audio Device (WDM) — Microphone","Virtual Audio");
        }
        pickMic.Text="  MIC    "+name;
        pickMic.AccessibleName="Select microphone. "+name;
    }
    void RefreshInput(){
        try{SetMicCaption(MicChoice.Find(inputId));}
        catch{SetMicCaption(null);}
    }
    void PickInput(){
        if(IsTesting||!ShowInput)return;
        var menu=new ContextMenuStrip();
        menu.Font=new Font("Segoe UI",14*factor,FontStyle.Regular,GraphicsUnit.Pixel);
        menu.Closed+=delegate{BeginInvoke((Action)delegate{menu.Dispose();});};
        try{
            foreach(MicChoice item in MicChoice.Sources.Choices()){
                MicChoice choice=item;
                var entry=new ToolStripMenuItem(choice.Caption.Replace("&","&&"));
                entry.Checked=choice.Id==inputId;
                entry.Click+=delegate{
                    inputId=choice.Id;
                    SetMicCaption(choice);
                    bool saved=MicChoice.Remember(inputId);
                    State(Link.Waiting,"","",saved?"Click Test microphone and say “Squad”.":"Input selected for this session. Could not save your choice.",true);
                };
                menu.Items.Add(entry);
                if(item.Id=="")menu.Items.Add(new ToolStripSeparator());
            }
            menu.Show(pickMic,new Point(0,pickMic.Height));
        }catch(Exception){
            menu.Dispose();
            State(Link.TestError,"","","Could not list devices. Reconnect your microphone and try again.");
        }
    }
    protected int signalPeak;
    protected void HeardHint(string words){
        if(!IsTesting)return;
        detail="Possible words  /  “"+words+"”";
        AccessibleDescription=Headline()+". "+detail;
        Invalidate();
    }
    protected bool IsTesting {get{return link==Link.Testing;}}
    protected bool HasTestResult {get{return link==Link.TestMatched||link==Link.TestHeard||link==Link.TestMiss||link==Link.TestSilent||link==Link.TestError;}}
    bool Listening {get{return link==Link.Live||IsTesting;}}
    protected virtual void TestClick(){}
    protected virtual void CancelTest(){}
    protected void TestCountdown(int seconds){
        var label="Cancel test  /  "+seconds+"s";
        if(testMic.Text!=label)testMic.Text=label;
    }
    void TestButton(){
        pickMic.Visible=ShowInput;
        pickMic.TabStop=!IsTesting;
        pickMic.Cursor=IsTesting?Cursors.Default:Cursors.Hand;
        pickMic.ForeColor=IsTesting?Dim:TextWhite;
        testMic.Visible=!showGuide;
        testMic.Enabled=IsTesting||HasTestResult||link==Link.Waiting||link==Link.Disabled;
        if(!IsTesting)testMic.Text=HasTestResult?"Test again":"Test microphone";
        else TestCountdown(8);
        testMic.AccessibleName=IsTesting?"Cancel microphone test":testMic.Text;
        testMic.BackColor=IsTesting?Color.FromArgb(60,47,24):Gold;
        testMic.ForeColor=IsTesting?Gold:Brand.Base;
        testMic.FlatAppearance.BorderSize=IsTesting?1:0;
        testMic.FlatAppearance.BorderColor=Gold;
        testMic.FlatAppearance.MouseOverBackColor=IsTesting?Color.FromArgb(84,64,28):Color.FromArgb(255,214,119);
        testMic.FlatAppearance.MouseDownBackColor=IsTesting?Brand.Base:Color.FromArgb(211,158,55);
    }
    readonly CommandShelf shelf;
    bool showGuide;
    void Choose(bool guide,bool find=false){
        if(guide&&IsTesting)CancelTest();
        showGuide=guide;
        testMic.Visible=!guide;
        pickMic.Visible=ShowInput;
        shelf.Visible=guide;
        monitorTab.ForeColor=guide?Dim:TextWhite;
        guideTab.ForeColor=guide?TextWhite:Dim;
        monitorTab.BackColor=guide?Brand.Base:Color.FromArgb(24,40,34);
        guideTab.BackColor=guide?Color.FromArgb(24,40,34):Brand.Base;
        if(guide&&find)shelf.FocusSearch();
        else if(guide)shelf.Focus();
        else monitorTab.Focus();
        Invalidate();
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys keyData){
        if(IsTesting&&keyData==Keys.Escape){CancelTest();return true;}
        if(keyData==(Keys.Control|Keys.F)){Choose(true,true);return true;}
        if(keyData==(Keys.Control|Keys.Tab)){Choose(!showGuide);return true;}
        if(showGuide){
            if(keyData==Keys.Escape){if(!shelf.ClearQuery())Choose(false);return true;}
            if(shelf.KeysPressed(keyData))return true;
        }
        return base.ProcessCmdKey(ref msg,keyData);
    }
    Button Tool(string name,string symbol,EventHandler act,bool danger){
        var b=new Button{FlatStyle=FlatStyle.Flat,Text=symbol,Font=new Font("Segoe UI",15,FontStyle.Regular,GraphicsUnit.Pixel),
            ForeColor=TextWhite,BackColor=Brand.Base,AccessibleName=name,TabStop=true};
        b.FlatAppearance.BorderSize=0;
        b.FlatAppearance.MouseOverBackColor=danger?Color.FromArgb(154,57,38):Color.FromArgb(46,66,59);
        b.Click+=act;Controls.Add(b);return b;
    }
    int Px(int units){return (int)Math.Round(factor*units);}
    public Display(){
        Text="RDA Voice";BackColor=Brand.Base;
        FormBorderStyle=FormBorderStyle.None;
        using(var g=CreateGraphics())factor=Math.Max(.8f,Math.Min(g.DpiX/96f,Math.Min((Screen.PrimaryScreen.WorkingArea.Height-20f)/H,(Screen.PrimaryScreen.WorkingArea.Width-20f)/W)));
        AutoScaleMode=AutoScaleMode.None;
        ClientSize=new Size(Px(W),Px(H));
        StartPosition=FormStartPosition.CenterScreen;
        DoubleBuffered=true;
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        minimize=Tool("Minimize","—",delegate{WindowState=FormWindowState.Minimized;},false);
        close=Tool("Close","✕",delegate{Close();},true);
        monitorTab=Tool("Monitor","Monitor",delegate{Choose(false);},false);
        guideTab=Tool("Commands","Commands",delegate{Choose(true);},false);
        monitorTab.SetBounds(Px(256),Px(16),Px(103),Px(38));guideTab.SetBounds(Px(362),Px(16),Px(126),Px(38));
        foreach(Button b in new[]{monitorTab,guideTab}){
            b.Font=new Font("Segoe UI",15*factor,FontStyle.Bold,GraphicsUnit.Pixel);
            b.Cursor=Cursors.Hand;b.AccessibleRole=AccessibleRole.PageTab;
        }
        pickMic=Tool("Select microphone","",delegate{PickInput();},false);
        pickMic.SetBounds(Px(24),Px(272),Px(407),Px(34));
        pickMic.Font=new Font("Segoe UI",14*factor,FontStyle.Bold,GraphicsUnit.Pixel);
        pickMic.Cursor=Cursors.Hand;pickMic.TextAlign=ContentAlignment.MiddleLeft;
        pickMic.UseMnemonic=false;pickMic.AutoEllipsis=true;
        pickMic.Padding=new Padding(0,0,Px(25),0);
        pickMic.FlatAppearance.BorderSize=1;pickMic.FlatAppearance.BorderColor=Line;
        pickMic.BackColor=Color.FromArgb(24,40,34);
        pickMic.Paint+=delegate(object src,PaintEventArgs e){
            using(var pen=new Pen(Gold,1.5f*factor)){
                int x=pickMic.Width-Px(17),y=pickMic.Height/2;
                e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
                e.Graphics.DrawLines(pen,new[]{new Point(x-Px(4),y-2),new Point(x,y+2),new Point(x+Px(4),y-2)});
            }
        };
        RefreshInput();
        Activated+=delegate{if(!IsTesting)RefreshInput();};
        testMic=Tool("Test microphone","Test microphone",delegate{TestClick();},false);
        testMic.SetBounds(Px(443),Px(272),Px(181),Px(34));
        testMic.Font=new Font("Segoe UI",15*factor,FontStyle.Bold,GraphicsUnit.Pixel);
        testMic.Cursor=Cursors.Hand;
        testMic.AccessibleDescription="Check a spoken command locally without sending it to the game. Escape cancels.";
        TestButton();
        shelf=new CommandShelf(factor);shelf.Visible=false;Controls.Add(shelf);
        monitorTab.BackColor=Color.FromArgb(24,40,34);guideTab.ForeColor=Dim;
        close.SetBounds(Px(W-56),Px(17),Px(36),Px(32));
        minimize.SetBounds(Px(W-94),Px(17),Px(36),Px(32));
    }
    protected override void WndProc(ref Message m){
        base.WndProc(ref m);
        if(m.Msg!=0x84||m.Result.ToInt32()!=1)return;
        long pos=m.LParam.ToInt64();
        var point=PointToClient(new Point(unchecked((short)pos),unchecked((short)(pos>>16))));
        if(point.Y>=0 && point.Y<Px(66) && point.X<Px(252))m.Result=(IntPtr)2;
    }
    protected void State(Link next,string scope="",string bind="",string note="",bool reset=false){
        // Keep the last local result readable during the idle game poll.
        if(!reset&&next==Link.Waiting&&HasTestResult)return;
        if(next==link&&mode==scope&&voiceKey==bind&&detail==note)return;
        link=next;mode=scope;voiceKey=bind;detail=note;
        if(!Listening)level=0;
        TestButton();
        if(next==Link.Waiting||next==Link.Disabled||next==Link.Error){last="";channel=null;}
        AccessibleDescription=Headline()+". "+Hint();
        Invalidate();
    }
    protected void Level(int value){
        if(!Listening||showGuide||level==value||(value!=0&&Math.Abs(level-value)<2))return;
        level=value;Invalidate(new Rectangle(Px(24),Px(85),Px(600),Px(180)));
    }
    protected void Accepted(string op,string phrase){
        channel=op;last=phrase;Invalidate();
    }
    string Headline(){
        switch(link){
            case Link.Testing:return "Listening for a command";
            case Link.TestMatched:return "Phrase recognized";
            case Link.TestHeard:return "Test phrase heard";
            case Link.TestMiss:return "Sound detected";
            case Link.TestSilent:return "No voice detected";
            case Link.TestError:return "Microphone unavailable";
            case Link.Waiting:return "Waiting for Garry’s Mod";
            case Link.Disabled:return "Voice link inactive";
            case Link.Distant:return "No one in earshot";
            case Link.Ready:return "Ready to talk";
            case Link.Live:return "Listening";
            case Link.Processing:return "Recognizing speech";
            case Link.Error:return "Voice unavailable";
            default:return "Preparing voice link";
        }
    }
    string Hint(){
        if(detail!="")return detail;
        switch(link){
            case Link.Testing:return "Say “Squad” alone or try “Squad, on me” or “Pilot, take off”.";
            case Link.TestSilent:return "Check mute or select a different microphone below. Then try again.";
            case Link.TestMiss:return "Your mic picked up sound. Try a short phrase from Commands in English.";
            case Link.TestError:return "Check the Windows input device and microphone access for desktop apps.";
            case Link.Waiting:return "Select a microphone below and test it before joining a game.";
            case Link.Disabled:return "In Q → RDA SEC-OPS → Voice & subtitles, enable “Use RDA Voice on this PC”.";
            case Link.Distant:return "Move closer to Grace, Parker, Quaritch, your troops or a pilot.";
            case Link.Ready:return "Hold your GMod voice key, speak clearly, then release.";
            case Link.Live:return "Normal voice chat is active. Others may hear you.";
            case Link.Processing:return "Matching your words to nearby listeners.";
            default:return "Starting the local English speech recognizer.";
        }
    }
    string Scope(){
        if(IsTesting||HasTestResult)return "MIC TEST  /  LOCAL ONLY";
        if(mode=="g")return "DR. GRACE AUGUSTINE";
        if(mode.Contains("g")){
            var names=new List<string>{"GRACE"};
            if(VoiceSignal.HasParker(mode))names.Add("PARKER");
            if(mode.Contains("q"))names.Add("QUARITCH");
            if(VoiceSignal.HasSquad(mode))names.Add("SQUAD");
            if(mode.Contains("a"))names.Add("PILOT");
            return String.Join(" + ",names);
        }
        switch(mode){
            case "q":return "COL. MILES QUARITCH";
            case "pq":return "PARKER + QUARITCH";
            case "sq":return "SQUAD + QUARITCH";
            case "aq":return "PILOT + QUARITCH";
            case "psq":case "bq":return "PARKER + SQUAD + QUARITCH";
            case "paq":return "PARKER + PILOT + QUARITCH";
            case "saq":return "SQUAD + PILOT + QUARITCH";
            case "psaq":return "PARKER + QUARITCH + SQUAD + PILOT";
            case "b":return "PARKER + SQUAD"; case "psa":return "PARKER + SQUAD + PILOT";
            case "p":return "PARKER SELFRIDGE"; case "s":return "YOUR SQUAD";
            case "a":return "PILOT";case "pa":return "PARKER + PILOT";case "sa":return "SQUAD + PILOT";
            default:return "LOCAL VOICE";
        }
    }
    static void DrawText(Graphics g,string value,float x,float y,float width,float height,float px,Color ink,bool bold=false,bool mono=false,bool wrap=false){
        using(var brush=new SolidBrush(ink))
        using(var font=new Font(mono?"Consolas":"Segoe UI",px,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var format=new StringFormat(StringFormat.GenericTypographic)){
            if(!wrap)format.FormatFlags|=StringFormatFlags.NoWrap;
            format.Trimming=StringTrimming.EllipsisCharacter;
            g.DrawString(value,font,brush,new RectangleF(x,y,width,height),format);
        }
    }
    static void Fill(Graphics g,int x,int y,int w,int h,Color c){
        using(var b=new SolidBrush(c))g.FillRectangle(b,x,y,w,h);
    }
    static void Rule(Graphics g,int x,int y,int w,Color c){Fill(g,x,y,w,1,c);}
    static void ScopeArt(Graphics g,Color ink,int amplitude){
        var saved=g.Save();g.TranslateTransform(526,175);
        using(var thin=new Pen(Color.FromArgb(76,ink),1))
        using(var bright=new Pen(ink,2))
        using(var mic=new Pen(ink,2.4f){StartCap=LineCap.Round,EndCap=LineCap.Round}){
            g.DrawEllipse(thin,-60,-60,120,120);
            for(int i=0;i<60;i++){
                double a=(i*6)*Math.PI/180;
                float ux=(float)Math.Sin(a),uy=(float)Math.Cos(a);
                float r=i%5==0?52:56;
                g.DrawLine(i%15==0?bright:thin,ux*r,uy*r,ux*60,uy*60);
            }
            g.DrawEllipse(thin,-42,-42,84,84);
            g.DrawArc(bright,-42,-42,84,84,-89,85);
            g.DrawArc(bright,-42,-42,84,84,91,85);
            if(amplitude>0)g.DrawArc(mic,-48,-48,96,96,-90,amplitude*3.6f);
            g.DrawArc(mic,-8,-21,16,16,180,180);
            g.DrawArc(mic,-8,-15,16,16,0,180);
            g.DrawLine(mic,-8,-13,-8,-7);g.DrawLine(mic,8,-13,8,-7);
            g.DrawArc(mic,-15,-15,30,30,0,180);
            g.DrawLine(mic,0,15,0,22);g.DrawLine(mic,-7,22,7,22);
            g.DrawLine(mic,3,-12,7,-12);g.DrawLine(mic,3,-7,7,-7);
        }
        g.Restore(saved);
    }
    static void Emblem(Graphics g,int x,int y,bool team,Color ink){
        GraphicsState saved=g.Save();g.TranslateTransform(x,y);
        using(var line=new Pen(ink,1.8f){LineJoin=LineJoin.Round,StartCap=LineCap.Round,EndCap=LineCap.Round}){
            if(team){
                for(int i=0;i<2;i++)g.DrawLines(line,new Point[]{new Point(0,12+i*7),new Point(11,5+i*7),new Point(22,12+i*7)});
            }else{
                g.DrawEllipse(line,5,0,11,11);
                g.DrawArc(line,0,14,21,17,180,180);
            }
        }
        g.Restore(saved);
    }
    void Instructions(Graphics g,int x,bool team){
        bool officer=mode.Contains("q");
        bool doctor=mode.Contains("g");
        if(doctor&&team==officer){
            Emblem(g,x,319,false,Lime);
            DrawText(g,"Dr. Grace Augustine",x+33,318,247,26,17,TextWhite,true);
            DrawText(g,"“Grace, tell me about Pandora.”",x,353,284,24,15,Pale);
            DrawText(g,"“Grace, tell me about avatars.”",x,378,284,24,15,Pale);
            return;
        }
        if(officer&&!team){
            Emblem(g,x,319,false,Lime);
            DrawText(g,"Col. Miles Quaritch",x+33,318,247,26,17,TextWhite,true);
            DrawText(g,"“Colonel, what are my orders?”",x,353,284,24,15,Pale);
            DrawText(g,"“Quaritch, how are you?”",x,378,284,24,15,Pale);
            return;
        }
        bool pilot=officer||doctor?mode.Contains("a")&&!VoiceSignal.HasSquad(mode):mode.Contains("a")&&(team?mode=="pa":mode!="pa");
        if((officer||doctor)&&!VoiceSignal.HasSquad(mode)&&VoiceSignal.HasParker(mode))team=false;
        bool near=pilot||(team?VoiceSignal.HasSquad(mode):VoiceSignal.HasParker(mode));
        var c=near?Lime:Gold;
        if(pilot){
            using(var line=new Pen(c,1.8f){LineJoin=LineJoin.Round}){
                g.DrawLines(line,new Point[]{new Point(x,330),new Point(x+4,334),new Point(x+18,334),new Point(x+22,330)});
                g.DrawEllipse(line,x+7,321,8,7);
                g.DrawLine(line,x+3,324,x+7,324);g.DrawLine(line,x+15,324,x+19,324);
            }
            DrawText(g,"Your pilot",x+33,318,247,26,17,TextWhite,true);
            DrawText(g,"“Pilot, take off.”",x,353,284,24,15,Pale);
            DrawText(g,"“Pilot, land there.”",x,378,284,24,15,Pale);
            return;
        }
        Emblem(g,x,319,team,c);
        DrawText(g,team?"Your squad":"Parker Selfridge",x+33,318,247,26,17,TextWhite,true);
        DrawText(g,team?"“Single column on me.”":"“Parker, how are you?”",x,353,284,24,15,Pale);
        DrawText(g,team?"“Squad, hold.”":"“Selfridge, are we making money?”",x,378,284,24,15,Pale);
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);
        var g=e.Graphics;g.ScaleTransform(factor,factor);
        g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        Color indicator=link==Link.Error||link==Link.TestError?Color.FromArgb(245,127,99):Listening||link==Link.Ready||link==Link.TestMatched||link==Link.TestHeard?Lime:Gold;
        Fill(g,0,0,W,H,Brand.Base);
        Brand.Draw(g,24,12,100);
        Fill(g,140,17,1,32,Line);
        DrawText(g,"VOICE",157,18,137,35,23,TextWhite,true);
        Fill(g,523,17,1,32,Line);
        Rule(g,24,66,W-48,Line);
        Fill(g,showGuide?362:256,54,showGuide?126:103,2,Gold);
        if(!showGuide){
        using(var grid=new LinearGradientBrush(new Rectangle(24,86,600,178),Color.FromArgb(23,39,34),Color.FromArgb(15,30,27),0f)){
            g.FillRectangle(grid,new Rectangle(24,86,600,178));
        }
        for(int x=406;x<623;x+=15){
            int a=(x-406)/7;
            Fill(g,x,86,1,178,Color.FromArgb(a,Dim));
            for(int y=99;y<264;y+=15)Fill(g,x,y,Math.Min(15,624-x),1,Color.FromArgb(a,Dim));
        }
        Fill(g,24,86,3,178,indicator);
        Rule(g,607,86,17,Dim); Fill(g,623,86,1,16,Dim);
        Rule(g,607,263,17,Dim); Fill(g,623,248,1,16,Dim);
        using(var lamp=new SolidBrush(indicator))g.FillEllipse(lamp,46,109,8,8);
        DrawText(g,Scope(),64,104,360,20,13,indicator,true,true);
        DrawText(g,Headline(),44,129,398,39,27,TextWhite,true);
        DrawText(g,Hint(),46,173,353,49,15,Pale,false,false,true);
        for(int i=0;i<47;i++)Fill(g,46+i*7,229,5,i%5==0?11:7,level>i*100/47?indicator:i%5==0?Color.FromArgb(85,109,93):Line);
        ScopeArt(g,indicator,level);
        string keyLabel=String.IsNullOrEmpty(voiceKey)||voiceKey=="unbound"?"GMOD VOICE KEY":voiceKey.ToUpperInvariant().Replace("MOUSE","MOUSE ");
        if(!ShowInput){
            DrawText(g,"HOLD  /  "+keyLabel,25,281,270,20,13,Gold,true,true);
            Rule(g,303,288,128,Line);Fill(g,429,286,3,5,Gold);
        }
        Instructions(g,28,true);Instructions(g,340,false);
        Fill(g,319,319,1,80,Line);
        Rule(g,24,416,600,Line);
        if(IsTesting||HasTestResult){
            DrawText(g,"TEST",27,432,65,20,12,Gold,true,true);
            string signal=signalPeak==0?"No signal yet":"Peak "+signalPeak+" / 100";
            var note=IsTesting?"Esc cancels. No orders go to the game.":link==Link.TestError?"Check the input above and try again.":(signalPeak==0?"No signal measured":signal)+"    /    No orders sent.";
            DrawText(g,note,98,429,516,25,14,TextWhite);
        }else if(String.IsNullOrEmpty(last)){
            DrawText(g,"SETUP",27,432,83,20,12,Gold,true,true);
            DrawText(g,"Q → RDA SEC-OPS → Voice & subtitles → Use RDA Voice on this PC",98,429,534,25,14,TextWhite);
        }else{
            DrawText(g,channel=="parker"?"PARKER":channel=="quaritch"?"QUARITCH":channel=="grace"?"GRACE":channel=="pilot"?"PILOT":"SQUAD",27,432,83,20,12,Gold,true,true);
            DrawText(g,last,98,429,510,25,14,TextWhite);
        }
        }
        string active=Listening?"MIC ACTIVE":"MIC CLOSED";
        DrawText(g,active,27,464,124,20,12,Listening?Lime:Dim,true,true);
        DrawText(g,"English    /    Local recognition    /    No audio saved",153,464,413,20,12,Dim,false,true);
        DrawText(g,"0.7.29",577,464,55,20,12,Dim,false,true);
        using(var frame=new Pen(Line,1))g.DrawRectangle(frame,0,0,W-1,H-1);
        Fill(g,0,0,4,66,Gold);
    }

    // Commands share their vocabulary with the game. Search and expansion
    // are purely local and never send any instruction to the server.
    sealed class CommandShelf:Panel {
        readonly float factor;
        const int W=600,H=369,ListTop=106,ListBottom=363;
        const int Window=ListBottom-ListTop;
        static readonly string[] Filters={"All","Squad","Individuals","Pilots","Parker","Quaritch","Grace"};
        static readonly int[] L={0,54,137,252,326,410,517,608};
        readonly TextBox query;
        readonly List<Entry> items=new List<Entry>();
        readonly Color PanelDark=Color.FromArgb(22,37,33);
        int selected,scroll,content,hover=-1,grab=-1,keyboard=-1,scrollStart;
        int Px(int units){return (int)Math.Round(factor*units);}
        class Entry{
            public Guide.Row Row;
            public int Top,Height,Normal;
            public string Sample,Alternatives,Detail;
        }
        Guide.Row open;
        public CommandShelf(float scale){
            factor=scale;DoubleBuffered=true;
            SetStyle(ControlStyles.Selectable,true);
            AccessibleName="Voice command reference";
            BackColor=Brand.Base;TabStop=true;
            SetBounds(Px(24),Px(79),Px(W),Px(H));
            query=new TextBox{Font=new Font("Segoe UI",15*factor,FontStyle.Regular,GraphicsUnit.Pixel),
                AccessibleName="Search voice commands",BorderStyle=BorderStyle.None,ForeColor=TextWhite,BackColor=PanelDark,MaxLength=90};
            query.SetBounds(Px(111),Px(8),Px(403),Px(24));
            query.TextChanged+=delegate{UpdateHint();Rebuild(true);};
            query.GotFocus+=delegate{UpdateHint();};
            query.LostFocus+=delegate{UpdateHint();};
            Controls.Add(query);
            Rebuild(true);
        }
        public void FocusSearch(){query.Focus();query.SelectAll();}
        public bool ClearQuery(){
            if(query.TextLength==0)return false;
            query.Clear();return true;
        }
        void UpdateHint(){Invalidate();}
        static int HeightOf(Graphics g,string value,int width,int px,bool bold=false){
            using(var font=new Font("Segoe UI",px,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
                return (int)Math.Ceiling(g.MeasureString(value,font,width,StringFormat.GenericTypographic).Height);
        }
        static bool Matches(Guide.Row row,int filter){
            if(filter==1)return row.Mode=="s"||row.Mode=="u"||row.Mode=="i"&&row.Canonical!="you two on me";
            if(filter==2)return row.Mode=="u"||row.Mode=="i"&&row.Canonical!="full squad on me";
            return filter==0||filter==3&&row.Mode=="a"||filter==4&&row.Mode=="p"||filter==5&&row.Mode=="q"||filter==6&&row.Mode=="g";
        }
        public void Filter(int value){selected=value;Rebuild(true);}
        void Rebuild(bool reset){
            if(reset){open=null;scroll=0;keyboard=-1;hover=-1;}
            string needle=Guide.Index(query.Text);
            string[] words=needle.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
            content=0;items.Clear();
            using(var bitmap=new Bitmap(4,4))
            using(var g=Graphics.FromImage(bitmap)){
                g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                foreach(var row in Guide.All){
                    if(!Matches(row,selected)||!words.All(w=>row.Search.Contains(w)))continue;
                    string sample=row.Sample;
                    bool individual=selected==2&&row.Mode=="u";
                    if(individual&&!sample.StartsWith("You"))
                        sample=row.Canonical=="on me"?"You, follow me":"You two, "+row.Canonical;
                    if(needle.Length>0&&!Guide.Index(sample).Contains(needle)){
                        string match=row.Say.FirstOrDefault(x=>Guide.Index(x)==needle)
                            ??row.Say.FirstOrDefault(x=>Guide.Index(x).Contains(needle));
                        if(match!=null)sample=(individual?"You two, ":"")+match;
                    }
                    if((row.Mode=="u"||row.Mode=="s")&&!sample.Contains(" "))sample="Squad, "+sample;
                    var item=new Entry{Row=row,Top=content,Sample="“"+sample+"”"};
                    item.Normal=Math.Max(54,Math.Max(27+HeightOf(g,row.Title,200,15,true),16+HeightOf(g,item.Sample,320,15)));
                    item.Height=item.Normal;
                    if(row==open){
                        item.Detail=row.Tip;
                        if(row.Mode=="u")item.Detail+=" For a smaller group, start with “you”, “you two”, “you three” or “you four”.";
                        var options=row.Say.Where(p=>!Guide.Index(p).Equals(Guide.Index(sample))&&p.Length>0)
                            .Select(p=>(row.Mode=="s"||row.Mode=="u")&&!p.Contains(" ")?"squad "+p:p).Distinct().ToList();
                        if(options.Count>0)item.Alternatives=String.Join("   /   ",options);
                        item.Height+=HeightOf(g,item.Detail,533,14)+16;
                        if(item.Alternatives!=null)item.Height+=HeightOf(g,item.Alternatives,533,14)+28;
                    }
                    items.Add(item);content+=item.Height;
                }
            }
            scroll=Math.Max(0,Math.Min(scroll,Maximum));
            AccessibleDescription=items.Count+" commands displayed. Use arrow keys, Page Up or Page Down to browse. Enter expands an entry.";
            Invalidate();
        }
        int Maximum{get{return Math.Max(0,content-Window);}}
        int Thumb{get{return Maximum==0?Window:Math.Max(24,Window*Window/content);}}
        int ThumbY{get{return Maximum==0?ListTop:ListTop+(Window-Thumb)*scroll/Maximum;}}
        void MoveList(int target){
            int next=Math.Max(0,Math.Min(Maximum,target));
            if(next==scroll)return;
            scroll=next;hover=-1;Invalidate();
        }
        public void Toggle(int i){
            if(i<0||i>=items.Count)return;
            bool expanding=open!=items[i].Row;
            open=expanding?items[i].Row:null;keyboard=i;
            Rebuild(false);
            if(expanding){
                var item=items[i];
                if(item.Top<scroll||item.Top+item.Height>scroll+Window)MoveList(item.Top);
            }
            Invalidate();
        }
        int Hit(int x,int y){
            if(y<ListTop||y>=ListBottom||x>=582)return -1;
            int local=y-ListTop+scroll;
            return items.FindIndex(r=>r.Top<=local&&r.Top+r.Height>local);
        }
        int Segment(int x,int y){
            if(y<46||y>75)return -1;
            for(int i=0;i<Filters.Length;i++)if(x>=L[i]&&x<L[i+1]-7)return i;
            return -1;
        }
        protected override void OnMouseDown(MouseEventArgs e){
            base.OnMouseDown(e);
            if(e.Button!=MouseButtons.Left)return;
            int x=(int)(e.X/factor),y=(int)(e.Y/factor);
            if(y<=37){if(x>548)query.Clear();FocusSearch();return;}
            Focus();
            int segment=Segment(x,y);
            if(segment>=0){Filter(segment);return;}
            if(x>=582&&y>=ListTop&&y<ListBottom&&Maximum>0){
                if(y>=ThumbY&&y<ThumbY+Thumb){grab=y;scrollStart=scroll;Capture=true;}
                else MoveList(scroll+(y<ThumbY?-1:1)*Window);
                return;
            }
            Toggle(Hit(x,y));
        }
        protected override void OnMouseUp(MouseEventArgs e){
            base.OnMouseUp(e);grab=-1;Capture=false;
        }
        protected override void OnMouseCaptureChanged(EventArgs e){
            base.OnMouseCaptureChanged(e);if(!Capture)grab=-1;
        }
        protected override void OnMouseMove(MouseEventArgs e){
            base.OnMouseMove(e);
            int x=(int)(e.X/factor),y=(int)(e.Y/factor);
            if(grab!=-1&&Maximum>0){MoveList(scrollStart+(y-grab)*Maximum/Math.Max(1,Window-Thumb));return;}
            int next=Hit(x,y);
            Cursor=next>=0||Segment(x,y)!=-1||x>=582&&y>=ListTop||y<=37&&x>=548?Cursors.Hand:y<=37?Cursors.IBeam:Cursors.Default;
            if(hover!=next){hover=next;Invalidate();}
        }
        protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=-1;Invalidate();}
        protected override void OnMouseWheel(MouseEventArgs e){MoveList(scroll-(int)Math.Round(e.Delta*.82));}
        public bool KeysPressed(Keys k){
            if(k==Keys.PageDown||k==Keys.PageUp||k==Keys.Home||k==Keys.End){
                if(query.Focused&&(k==Keys.Home||k==Keys.End))return false;
                MoveList(k==Keys.Home?0:k==Keys.End?Maximum:scroll+(k==Keys.PageDown?216:-216));
                keyboard=-1;return true;
            }
            if(k==Keys.Left||k==Keys.Right){
                if(query.Focused)return false;
                Filter((selected+(k==Keys.Right?1:Filters.Length-1))%Filters.Length);return true;
            }
            if(items.Count==0)return false;
            if(k==Keys.Down||k==Keys.Up){
                if(query.Focused)Focus();
                if(keyboard<0)keyboard=Math.Max(0,items.FindIndex(r=>r.Top>=scroll));
                else keyboard=Math.Max(0,Math.Min(items.Count-1,keyboard+(k==Keys.Down?1:-1)));
                var row=items[keyboard];
                if(row.Top<scroll)MoveList(row.Top);
                else if(row.Top+row.Height>scroll+Window)MoveList(row.Top+Math.Min(row.Height,Window)-Window);
                Invalidate();return true;
            }
            if(k==Keys.Enter){
                if(query.Focused)Focus();
                if(keyboard<0)keyboard=Math.Max(0,items.FindIndex(r=>r.Top>=scroll));
                Toggle(keyboard);return true;
            }
            return false;
        }
        protected override void OnPaint(PaintEventArgs e){
            base.OnPaint(e);
            var g=e.Graphics;g.ScaleTransform(factor,factor);g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            g.SmoothingMode=SmoothingMode.AntiAlias;
            Fill(g,0,0,W,37,PanelDark);Rule(g,0,36,W,query.Focused?Gold:Line);
            using(var pen=new Pen(Dim,1.8f)){g.DrawEllipse(pen,13,10,12,12);g.DrawLine(pen,23,20,29,26);}
            DrawText(g,"SEARCH",39,11,63,18,13,Dim,true,true);
            Fill(g,98,8,1,20,Line);
            if(query.TextLength>0)DrawText(g,"✕",572,7,28,21,15,TextWhite);
            else DrawText(g,"CTRL + F",525,10,73,21,13,Dim,true,true);
            using(var font=new Font("Segoe UI",14,FontStyle.Bold,GraphicsUnit.Pixel))
            using(var center=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
                for(int i=0;i<Filters.Length;++i){
                    int w=L[i+1]-L[i]-8;
                    Fill(g,L[i],46,w,29,i==selected?Color.FromArgb(62,76,44):PanelDark);
                    if(i==selected){Fill(g,L[i],46,3,29,Gold);Rule(g,L[i],74,w,Gold);}
                    using(var brush=new SolidBrush(i==selected?TextWhite:Pale))g.DrawString(Filters[i],font,brush,new RectangleF(L[i],45,w,29),center);
                }
            }
            DrawText(g,items.Count+" COMMAND"+(items.Count==1?"":"S"),1,83,166,19,12,Gold,true,true);
            DrawText(g,"Choose a command to see examples and variations",208,82,387,22,13,Dim);
            Rule(g,0,ListTop-1,W,Line);
            var saved=g.Save();g.SetClip(new Rectangle(0,ListTop,584,Window));
            for(int i=0;i<items.Count;i++){
                var item=items[i];int y=ListTop+item.Top-scroll;
                if(y+item.Height<=ListTop||y>=ListBottom)continue;
                bool expanded=item.Row==open,over=i==hover||Focused&&keyboard==i;
                if(expanded||over)Fill(g,0,y,582,item.Height,expanded?Color.FromArgb(27,44,38):PanelDark);
                if(expanded)Fill(g,0,y,3,item.Height,Gold);
                DrawText(g,item.Row.Group.ToUpperInvariant(),12,y+7,200,18,11,expanded?Gold:Lime,true,true);
                DrawText(g,item.Row.Title,12,y+22,200,item.Normal-22,15,TextWhite,true,false,true);
                var sampleHeight=HeightOf(g,item.Sample,322,15);
                DrawText(g,item.Sample,218,y+Math.Max(5,(item.Normal-sampleHeight)/2-1),324,item.Normal-3,15,Pale,false,false,true);
                Rule(g,556,y+item.Normal/2,12,Gold);
                if(!expanded)Fill(g,561,y+item.Normal/2-5,1,11,Gold);
                if(expanded){
                    int h=HeightOf(g,item.Detail,533,14)+4;
                    DrawText(g,item.Detail,13,y+item.Normal,536,h,14,Pale,false,false,true);
                    if(item.Alternatives!=null){
                        int top=y+item.Normal+h+4;
                        DrawText(g,"ALSO SAY",13,top,526,17,11,Gold,true,true);
                        DrawText(g,item.Alternatives,13,top+17,536,item.Height-(top-y)-17,14,TextWhite,false,false,true);
                    }
                }
                Rule(g,0,y+item.Height-1,582,Line);
            }
            if(items.Count==0){
                DrawText(g,"No matching commands",13,ListTop+66,450,35,22,TextWhite,true);
                DrawText(g,"Try a shorter phrase or choose All to search every listener.",13,ListTop+105,553,51,15,Dim,false,false,true);
            }
            g.Restore(saved);
            if(Maximum>0){Fill(g,594,ListTop,3,Window,Line);Fill(g,593,ThumbY,5,Thumb,Gold);}
        }
        public int Count{get{return items.Count;}}
        public void Search(string text){query.Text=text;}
        public void Verify(){
            if(items.Count!=Guide.All.Length||items.Count==0||Maximum==0)throw new InvalidOperationException("Command list not populated.");
            foreach(var row in Guide.All){
                Search(row.Title);
                if(!items.Any(item=>item.Row==row))throw new InvalidOperationException("Missing from search: "+row.Title);
            }
            Search("no matched phrases xxxyyyzzz");
            if(Count!=0)throw new InvalidOperationException("Command search failed.");
            Search("");
            for(int i=1;i<Filters.Length;i++){
                Filter(i);
                if(Count==0||items.Any(e=>!Matches(e.Row,i)))throw new InvalidOperationException("Empty or invalid filter: "+Filters[i]);
            }
            Filter(0);KeysPressed(Keys.PageDown);
            if(scroll==0)throw new InvalidOperationException("Page navigation failed.");
            KeysPressed(Keys.Home);Toggle(0);
            if(open==null||items[0].Height<=items[0].Normal)throw new InvalidOperationException("Command could not expand.");
            Toggle(0);Filter(0);
            for(int i=0;i<items.Count;i++){
                Toggle(i);
                if(open!=items[i].Row||items[i].Height<=items[i].Normal||
                    items[i].Top<scroll||items[i].Top>=scroll+Window)
                    throw new InvalidOperationException("Command expansion failed: "+items[i].Row.Title);
                Toggle(i);
            }
            Filter(0);
        }
    }

    void Snapshot(string directory,string name){
        using(var bitmap=new Bitmap(Width,Height)){
            DrawToBitmap(bitmap,new Rectangle(0,0,Width,Height));
            bitmap.Save(Path.Combine(directory,name+".png"),ImageFormat.Png);
        }
    }
    public static void Preview(string directory){
        Directory.CreateDirectory(directory);
        using(var form=new Display()){
            form.CreateControl();
            foreach(Control item in form.Controls){var handle=item.Handle;}
            foreach(Link state in new[]{Link.Waiting,Link.Disabled,Link.Distant,Link.Ready,Link.Live,Link.Processing,Link.Error}){
                if(state==Link.Live){form.Accepted("squad","Single column on me");}
                bool near=state==Link.Ready||state==Link.Live||state==Link.Processing;
                form.State(state,near?"b":"",near?"mouse5":"",state==Link.Error?"Install an English desktop speech recognizer in Windows.":"");
                if(state==Link.Live)form.Level(62);
                form.Snapshot(directory,state.ToString());
            }
            form.State(Link.Testing);form.Level(54);form.signalPeak=67;form.TestCountdown(6);
            form.Snapshot(directory,"ListeningTest");
            form.State(Link.TestMatched,"","","Pilot  /  “pilot take off”");form.Snapshot(directory,"TestMatched");
            form.State(Link.TestHeard,"","","“squad hold off”    Practice only. No order sent.");form.Snapshot(directory,"TestHeard");
            form.State(Link.TestHeard,"","","“squad”    Squad heard. No order sent.");form.Snapshot(directory,"SquadHeard");
            form.State(Link.TestMiss,"","","Possible words  /  “take office”. No exact match.");form.Snapshot(directory,"TestMiss");
            form.signalPeak=0;form.State(Link.TestSilent);form.Snapshot(directory,"TestSilent");
            form.State(Link.TestError);form.Snapshot(directory,"TestError");
            form.State(Link.Ready,"psa","x");form.Snapshot(directory,"Crew");
            form.State(Link.Ready,"psaq","mouse5");form.Accepted("quaritch","Quaritch what about Parker");
            form.Snapshot(directory,"Colonel");
            form.State(Link.Ready,"psaqg","mouse5");form.Accepted("grace","Grace tell me about Pandora");
            form.Snapshot(directory,"GraceNearby");
            form.State(Link.Ready,"pq","mouse5");form.Snapshot(directory,"Both");
            form.State(Link.Waiting);
            form.Choose(true);
            foreach(Control item in form.shelf.Controls){var handle=item.Handle;}
            form.shelf.Verify();
            form.Snapshot(directory,"Commands");
            form.shelf.Toggle(2);form.Snapshot(directory,"Expanded");
            form.shelf.Filter(3);form.Snapshot(directory,"Pilots");
            form.shelf.Toggle(2);form.Snapshot(directory,"Landing");
            form.shelf.Filter(2);form.Snapshot(directory,"Individuals");
            form.shelf.Filter(4);form.Snapshot(directory,"Parker");
            form.shelf.Filter(5);form.Snapshot(directory,"Quaritch");
            form.shelf.Filter(6);form.Snapshot(directory,"Grace");
            form.shelf.Filter(0);form.shelf.Search("land");form.Snapshot(directory,"Search");
            form.shelf.Search("unrecognized example");form.Snapshot(directory,"NoResults");
            form.Choose(false);
        }
    }
}


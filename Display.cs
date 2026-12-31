// RDA Voice 0.7.15. All UI art is rendered locally with GDI+.
// RDA wordmark and four-circle geometry adapted from the Tactical addon.
// Cody escouade delta / Maxinvestigator (2017), Commons PD-textlogo
// https://commons.wikimedia.org/wiki/File:Resources_Development_Administration_(RDA).svg
// Fan project, unaffiliated with the rights holders.
using System;
using System.IO;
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

enum Link { Starting, Waiting, Disabled, Distant, Ready, Live, Processing, Error }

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
    readonly Button minimize,close;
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
        close.SetBounds(Px(W-56),Px(17),Px(36),Px(32));
        minimize.SetBounds(Px(W-94),Px(17),Px(36),Px(32));
    }
    protected override void WndProc(ref Message m){
        base.WndProc(ref m);
        if(m.Msg!=0x84||m.Result.ToInt32()!=1)return;
        long pos=m.LParam.ToInt64();
        var point=PointToClient(new Point(unchecked((short)pos),unchecked((short)(pos>>16))));
        if(point.Y>=0 && point.Y<Px(66) && point.X<Px(W-98))m.Result=(IntPtr)2;
    }
    protected void State(Link next,string scope="",string bind="",string note=""){
        if(next==link&&mode==scope&&voiceKey==bind&&detail==note)return;
        link=next;mode=scope;voiceKey=bind;detail=note;
        if(next!=Link.Live)level=0;
        if(next==Link.Waiting||next==Link.Disabled||next==Link.Error){last="";channel=null;}
        AccessibleDescription=Headline()+". "+Hint();
        Invalidate();
    }
    protected void Level(int value){
        if(link!=Link.Live || Math.Abs(level-value)<2)return;
        level=value;Invalidate(new Rectangle(Px(24),Px(85),Px(600),Px(180)));
    }
    protected void Accepted(string op,string phrase){
        channel=op;last=phrase;Invalidate();
    }
    string Headline(){
        switch(link){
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
            case Link.Waiting:return "Join a game with RDA NextBots. Keep the game window active.";
            case Link.Disabled:return "In Q → RDA SEC-OPS → RP radio & voice, enable “Use RDA Voice on this PC”.";
            case Link.Distant:return "Move closer to Parker or a squad you command.";
            case Link.Ready:return "Hold your GMod voice key, speak clearly, then release.";
            case Link.Live:return "Normal voice chat is active. Others may hear you.";
            case Link.Processing:return "Matching your words to nearby listeners.";
            default:return "Starting the local English speech recognizer.";
        }
    }
    string Scope(){
        return mode=="b"?"PARKER + SQUAD":mode=="p"?"PARKER SELFRIDGE":mode=="s"?"YOUR SQUAD":"LOCAL VOICE";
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
        bool near=mode=="b"||mode==(team?"s":"p");
        var c=near?Lime:Gold;
        Emblem(g,x,319,team,c);
        DrawText(g,team?"Your squad":"Parker Selfridge",x+33,318,247,26,17,TextWhite,true);
        DrawText(g,team?"“Single column on me.”":"“Parker, where are the trucks?”",x,353,284,24,15,Pale);
        DrawText(g,team?"“Squad, hold.”":"“Selfridge, are we on time?”",x,378,284,24,15,Pale);
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);
        var g=e.Graphics;g.ScaleTransform(factor,factor);
        g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        Color indicator=link==Link.Error?Color.FromArgb(245,127,99):link==Link.Live||link==Link.Ready?Lime:Gold;
        Fill(g,0,0,W,H,Brand.Base);
        Brand.Draw(g,24,12,100);
        Fill(g,140,17,1,32,Line);
        DrawText(g,"VOICE",157,18,137,35,23,TextWhite,true);
        DrawText(g,"SEC-OPS   /   0.7.15",382,26,173,22,12,Dim,false,true);
        Rule(g,24,66,W-48,Line);
        Rule(g,24,66,100,Gold);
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
        DrawText(g,Scope(),64,104,235,20,13,indicator,true,true);
        DrawText(g,Headline(),44,129,398,39,27,TextWhite,true);
        DrawText(g,Hint(),46,173,353,49,15,Pale,false,false,true);
        for(int i=0;i<47;i++)Fill(g,46+i*7,229,5,i%5==0?11:7,level>i*100/47?indicator:i%5==0?Color.FromArgb(85,109,93):Line);
        ScopeArt(g,indicator,level);
        string keyLabel=String.IsNullOrEmpty(voiceKey)||voiceKey=="unbound"?"GMOD VOICE KEY":voiceKey.ToUpperInvariant().Replace("MOUSE","MOUSE ");
        var instruction="HOLD  /  "+keyLabel;
        DrawText(g,instruction,25,281,223,20,13,Gold,true,true);
        Rule(g,209,288,412,Line);Fill(g,620,286,3,5,Gold);
        Instructions(g,28,true);Instructions(g,340,false);
        Fill(g,319,319,1,80,Line);
        Rule(g,24,416,600,Line);
        if(String.IsNullOrEmpty(last)){
            DrawText(g,"SETUP",27,432,83,20,12,Gold,true,true);
            DrawText(g,"Q → RDA SEC-OPS → RP radio & voice → Use RDA Voice on this PC",98,429,534,25,14,TextWhite);
        }else{
            DrawText(g,channel=="parker"?"PARKER":"SQUAD",27,432,83,20,12,Gold,true,true);
            DrawText(g,last,98,429,510,25,14,TextWhite);
        }
        string active=link==Link.Live?"MIC ACTIVE":"MIC CLOSED";
        DrawText(g,active,27,464,124,20,12,link==Link.Live?Lime:Dim,true,true);
        DrawText(g,"Windows English   /   Local recognition   /   No audio saved",167,464,464,20,12,Dim,false,true);
        using(var frame=new Pen(Line,1))g.DrawRectangle(frame,0,0,W-1,H-1);
        Fill(g,0,0,4,66,Gold);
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
                using(var bitmap=new Bitmap(form.Width,form.Height)){
                    form.DrawToBitmap(bitmap,new Rectangle(0,0,form.Width,form.Height));
                    bitmap.Save(Path.Combine(directory,state.ToString()+".png"), ImageFormat.Png);
                }
            }
        }
    }
}

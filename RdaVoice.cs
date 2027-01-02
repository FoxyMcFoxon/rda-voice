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

static class Guide{
    public sealed class Row{
        public string Group,Title,Mode,Canonical,Sample,Tip,Search;
        public string[] Say;
    }
    public static string Index(string value){
        return Regex.Replace(value.ToLowerInvariant().Replace("’","").Replace("'",""),"[^a-z0-9]+"," ").Trim();
    }
    public static readonly Row[] All=Read();
    static Row[] Read(){
        var rows=new List<Row>();
        using(var stream=typeof(Guide).Assembly.GetManifestResourceStream("RdaVoice.Commands.tsv"))
        using(var reader=new StreamReader(stream,Encoding.UTF8,true)){
            string line;
            while((line=reader.ReadLine())!=null){
                if(String.IsNullOrWhiteSpace(line))continue;
                var cell=line.Split('\t');
                if(cell.Length!=7||cell[2].Length!=1||!"suapiqg".Contains(cell[2]))
                    throw new InvalidDataException("Malformed command guide");
                var row=new Row{Group=cell[0],Title=cell[1],Mode=cell[2],Canonical=cell[3],Sample=cell[5],Tip=cell[6]};
                row.Say=(cell[3]+"|"+cell[4]).Split(new[]{'|'},StringSplitOptions.RemoveEmptyEntries);
                string listener=row.Mode=="u"?"squad team individual individuals you you two you three you four both of you":
                    row.Mode=="s"?"squad team everyone all of you":row.Mode=="i"?"individual individuals":"";
                row.Search=Index(line+" "+listener);
                rows.Add(row);
            }
        }
        return rows.ToArray();
    }
}

static class Words
{
    static readonly string[] Squad={"squad","team","full squad","everyone","all of you","whole squad","entire squad","everybody","soldiers"};
    static readonly string[] Nearby={"you","you two","you three","you four","first two","first three","both of you"};
    static readonly string[] AllPrefixes=Squad.Concat(Nearby).ToArray();
    static readonly string[] PeopleVerbs={"protect","secure","guard","escort","arrest","detain","attack","engage"};
    static readonly string[] Ignore={"don't","do not","never","please don't","please do not","you should not","you shouldn't","he was going to","I said","she said","I didn't say","do we","why did you","did you","I will"};
    static readonly Regex Strong=new Regex(@"\b(attack|assault|engage|arrest|apprehend|detain|release|cancel arrest|gas|burn|flame|shoot|fire|take out|take (?:him|her|them|that (?:enemy|target)) (?:down|out|into custody)|push that position|weapons free|light them up|eliminate|let (?:him|her|them) go|torch|flamethrower)\b",RegexOptions.CultureInvariant);
    static string[] Names(string names){
        var people=new HashSet<string>(new[]{"him","her","them","that person","that one","that enemy","this person","that soldier","parker selfridge"});
        foreach(var name in names.Split('\n').Take(60)){
            var id=name.Trim().ToLowerInvariant();
            if(!Regex.IsMatch(id,@"^[a-z][a-z0-9 '-]{1,37}$") || id.Contains("--") || id.Contains("''") || id.Contains("  ")) continue;
            people.Add(id);
        }
        return people.OrderBy(x=>x).ToArray();
    }
    static string[] Core(string mode){
        return Guide.All.Where(r=>r.Mode==mode).SelectMany(r=>r.Say).Distinct().OrderBy(x=>x).ToArray();
    }
    static void AddWords(HashSet<string> set,string phrase,string[] prefixes){
        if(phrase.Contains(" "))set.Add(phrase);
        if(phrase.StartsWith("squad ")||phrase.StartsWith("team "))return;
        foreach(var prefix in prefixes)set.Add(prefix+" "+phrase);
    }
    public static HashSet<string> Build(string names){
        var terms=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach(var word in Core("a"))terms.Add(word);
        foreach(var word in Core("s"))AddWords(terms,word,Squad);
        foreach(var word in Core("u"))AddWords(terms,word,AllPrefixes);
        foreach(var name in Names(names))foreach(var verb in PeopleVerbs)AddWords(terms,verb+" "+name,AllPrefixes);
        return terms;
    }
    public static SpeechRecognitionEngine New()
    {
        var available=SpeechRecognitionEngine.InstalledRecognizers().Where(i=>i.Culture.TwoLetterISOLanguageName=="en");
        var info=available.FirstOrDefault(i=>i.Culture.Equals(CultureInfo.CurrentCulture))??available.FirstOrDefault();
        if(info==null) throw new InvalidOperationException("Install an English speech recognition language in Windows settings.");
        return new SpeechRecognitionEngine(info);
    }
    // Shared rule references keep the number of branches low when a
    // roster changes or the same wording works for several listeners.
    static string Say(IEnumerable<string> lines){
        var b=new StringBuilder("<one-of>");
        foreach(var line in lines)b.Append("<item>").Append(System.Security.SecurityElement.Escape(line)).Append("</item>");
        return b.Append("</one-of>").ToString();
    }
    static string Maybe(string id){return "<item repeat=\"0-1\"><ruleref uri=\"#"+id+"\"/></item>";}
    static string Rule(string id,string body){return "<rule id=\""+id+"\">"+body+"</rule>";}
    static Grammar Phrases(SpeechRecognitionEngine engine,string names,bool veto){
        string lang=engine.RecognizerInfo.Culture.Name;
        var xml=new StringBuilder("<?xml version=\"1.0\" encoding=\"utf-8\"?><grammar xmlns=\"http://www.w3.org/2001/06/grammar\" version=\"1.0\" xml:lang=\""+lang+"\" root=\"commands\">");
        string end=Maybe("end");
        var branches=new List<string>();
        foreach(string role in new[]{"u","s"}){
            // Keep each sentence in just one rule, including pronouns already
            // covered by the built-in phrase list.
            var terms=Core(role);
            xml.Append(Rule("prefix"+role,Say(role=="u"?AllPrefixes:Squad)));
            string pref="<ruleref uri=\"#prefix"+role+"\"/>";
            string[] single=terms.Where(x=>!x.Contains(" ")).ToArray();
            if(single.Length>0)branches.Add(pref+Maybe("polite")+Say(single));
            branches.Add(Maybe("prefix"+role)+Maybe("polite")+Say(terms.Where(x=>x.Contains(" "))));
        }
        var included=new HashSet<string>(Core("u"));
        var named=Names(names).SelectMany(who=>PeopleVerbs.Select(v=>v+" "+who)).Where(s=>!included.Contains(s));
        branches.Add(Maybe("prefixu")+Maybe("polite")+Say(named));
        xml.Append(Rule("flight",Say(Core("a").Select(x=>x.Substring(6)))));
        branches.Add("pilot "+Maybe("polite")+"<ruleref uri=\"#flight\"/>");
        xml.Append(Rule("orders","<one-of>"+String.Join("",branches.Select(a=>"<item>"+a+"</item>"))+"</one-of>"));
        xml.Append(Rule("beg",Say(new[]{"hey","please","can","could","would"})));
        xml.Append(Rule("polite",Say(new[]{"please","can you","could you","would you","can you please","could you please","would you please"})));
        xml.Append(Rule("end",Say(new[]{"please","now","right now"})));
        string body="<ruleref uri=\"#orders\"/>";
        if(veto){
            // Treat a negation after the addressee as a full veto, too.
            xml.Append(Rule("negative",Say(Ignore)));
            string negative="<ruleref uri=\"#negative\"/>";
            body="<one-of><item>"+negative+body+"</item><item><ruleref uri=\"#prefixu\"/>"+negative+body+
                "</item><item>pilot "+negative+"<ruleref uri=\"#flight\"/></item></one-of>";
        }else body=Maybe("beg")+body;
        xml.Append("<rule id=\"commands\" scope=\"public\">").Append(body).Append(end).Append("</rule></grammar>");
        using(var stream=new MemoryStream(Encoding.UTF8.GetBytes(xml.ToString())))
            return new Grammar(stream){Name=veto?"ignore":"orders"};
    }
    // Give short, high-impact actions their own complete phrases in the
    // first pass alongside general speech, negations and all commands.
    // In verification, compare the two-word and longer direct orders in
    // separate sets without optional prefixes or suffixes. Both passes
    // must return the same complete order at the normal thresholds.
    sealed class DirectGrammar:Grammar{
        public readonly HashSet<string> Terms;
        public DirectGrammar(GrammarBuilder builder,HashSet<string> terms):base(builder){
            Terms=terms;
        }
    }
    public static HashSet<string> Load(SpeechRecognitionEngine engine,string names,bool verify=true)
    {
        var terms=verify?null:Build(names);
        engine.UnloadAllGrammars();
        engine.LoadGrammar(Phrases(engine,names,false));
        var colonel=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
        colonel.Append(new Choices("Colonel","Quaritch","Colonel Quaritch","Miles Quaritch","Colonel Miles Quaritch","Hey Colonel","Hello Colonel","Hey Quaritch"));
        var topics=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
        topics.Append(new Choices(ColonelTopics.OrderBy(x=>x).ToArray()));
        colonel.Append(topics,0,1);
        engine.LoadGrammar(new Grammar(colonel){Name="quaritch",Enabled=!verify});
        var grace=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
        grace.Append(new Choices("Grace","Doctor Augustine","Grace Augustine","Doctor Grace Augustine","Hey Grace","Hello Grace","Hi Grace"));
        var study=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
        study.Append(new Choices(GraceTopics.OrderBy(x=>x).ToArray()));
        grace.Append(study,0,1);
        engine.LoadGrammar(new Grammar(grace){Name="grace",Enabled=!verify});
        // Compare short squad orders against the bare call and its common
        // negations on both passes. Only complete orders can pass verification.
        var callsign=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
        var shortCalls=new HashSet<string>{"squad hold","squad hold position","squad on me"};
        callsign.Append(new Choices(shortCalls.Concat(new[]{"squad","squad hold off","squad do not hold","squad don't hold"}).ToArray()));
        engine.LoadGrammar(new DirectGrammar(callsign,shortCalls){Name="squadCue",Enabled=!verify});
        // Let an ordinary “squad” + movement phrase compete directly with dictation.
        var moves=new HashSet<string>(Guide.All.Where(r=>r.Group=="Movement"&&r.Title=="Move")
            .SelectMany(r=>r.Say).Where(x=>!Strong.IsMatch(x)).Select(x=>"squad "+x));
        var march=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
        march.Append(new Choices(moves.OrderBy(x=>x).ToArray()));
        engine.LoadGrammar(new DirectGrammar(march,moves){Name="squadMove",Enabled=!verify});
        // Pilots have a separate, complete set of cockpit calls. A direct
        // match verifies against that full set rather than all ground troops.
        var calls=new HashSet<string>(Core("a"));
        var questions=new HashSet<string>(Core("p"));
        foreach(var name in new[]{"parker","selfridge"}){
            foreach(var topic in new[]{"the mine","the crew","the miners","the people working at the mine","the trucks","the shuttle"}){
                questions.Add(name+" what are we going to do about "+topic);
                questions.Add(name+" what about "+topic);
            }
        }
        foreach(var line in Core("p").Where(x=>x.StartsWith("parker ")||x.StartsWith("selfridge "))){
            var body=line.Substring(line.IndexOf(' ')+1);
            if(body=="selfridge")continue;
            questions.Add("parker "+body);
            questions.Add("selfridge "+body);
        }
        var qa=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
        qa.Append(new Choices(questions.OrderBy(x=>x).ToArray()));
        engine.LoadGrammar(new DirectGrammar(qa,questions){Name="greetings",Enabled=!verify});
        var callGrammar=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
        callGrammar.Append(new Choices(calls.OrderBy(x=>x).ToArray()));
        engine.LoadGrammar(new DirectGrammar(callGrammar,calls){Name="addressed",Enabled=!verify});
        // Whole-utterance choices for the commander and combat vocabulary,
        // grouped by verb. Reduce ambiguous cross-group comparisons.
        foreach (var group in Core("u").Concat(Core("s")).Where(x=>x.Contains(" ") && Strong.IsMatch(x)).GroupBy(x=>x.Split(' ')[0]).Where(g=>g.Count()>=8)){
            var set=new HashSet<string>(group);
            var b=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
            b.Append(new Choices(set.OrderBy(x=>x).ToArray()));
            engine.LoadGrammar(new DirectGrammar(b,set){Name="verb"+group.Key,Enabled=!verify});
        }
        var whole=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
        whole.Append(new Choices("full squad","whole squad","all of you","everybody"));
        whole.Append(new Choices(Core("u").Concat(Core("s")).ToArray()));
        if(!verify)engine.LoadGrammar(new Grammar(whole){Name="squadCall"});
        else{
            var formations=new HashSet<string>(Core("u").Concat(Core("s"))
                .Where(s=>!Strong.IsMatch(s) && (s=="on me"||s.Contains("formation")||s.StartsWith("form ")))
                .Select(s=>s.StartsWith("full squad ")?s:"full squad "+s));
            var formation=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
            formation.Append(new Choices(formations.OrderBy(x=>x).ToArray()));
            engine.LoadGrammar(new DirectGrammar(formation,formations){Name="formation",Enabled=false});
        }
        foreach(bool shortOrder in new[]{true,false}){
            if(!verify&&!shortOrder)continue;
            var direct=new HashSet<string>(Core("u").Concat(Core("s"))
                .Where(x=>x.Contains(" ")&&(x.Count(ch=>ch==' ')==1)==shortOrder&&Strong.IsMatch(x)));
            var plain=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
            plain.Append(new Choices(direct.OrderBy(x=>x).ToArray()));
            engine.LoadGrammar(new DirectGrammar(plain,direct){Name=shortOrder?"short":"long",Enabled=!verify});
        }
        return terms;
    }
    // Free speech competes with the fixed order grammar. This also lets
    // everyday, unaddressed speech win and be discarded without a message.
    public static HashSet<string> LoadVoice(SpeechRecognitionEngine engine,string names){
        var terms=Load(engine,names,false);
        var culture=engine.RecognizerInfo.Culture;
        engine.LoadGrammar(Phrases(engine,names,true));
        var parker=new GrammarBuilder{Culture=culture};
        parker.Append(new Choices("Parker","Selfridge","Parker Selfridge","Mister Selfridge","Hey Parker","Hey Selfridge","Hey Parker Selfridge","Hello Parker","Hi Parker","Hello Mister Selfridge"));
        var specific=new GrammarBuilder{Culture=culture};
        specific.Append(new Choices("how much ore got through","are we making money","what is the quota","where are the trucks","can the crew take a break","can you hold the shuttle","what do you need me to do","how do I get through the gate","what about the navi","why are you playing golf","how many more do we need","what happens next","how are things going","how are you","how are you doing","who are you","what is happening at the mine","hello"));
        parker.Append(specific,0,1);
        engine.LoadGrammar(new Grammar(parker){Name="parker"});
        engine.LoadGrammar(new DictationGrammar(){Name="talk",Weight=.10f});
        return terms;
    }
    static readonly Regex address=new Regex(
        @"^(?:(?:hey|hi|hello|excuse me|good morning|good afternoon|good evening)[ ,.!?\-]+)?"+
        @"(?:(?:(?:mr\.?|mister) +)?(?:parker(?: +selfridge)?|selfridge)(?:[ ,.!?\-]+|$))+",
        RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
    static readonly Regex officerAddress=new Regex(
        @"^(?:(?:hey|hi|hello|excuse me|good morning|good afternoon|good evening)[ ,.!?\-]+)?"+
        @"(?:(?:colonel|col\.?)(?: +(?:miles +)?quaritch)?|(?:miles +)?quaritch)(?:[ ,.!?\-]+|$)",
        RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
    static readonly Regex doctorAddress=new Regex(
        @"^(?:(?:hey|hi|hello|excuse me|good morning|good afternoon|good evening)[ ,.!?\-]+)?"+
        @"(?:(?:dr\.?|doctor) +)?(?:grace(?: +augustine)?|augustine)(?:[ ,.!?\-]+|$)",
        RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
    // Keep the command guide and desktop speech choices in sync. The first
    // addressee owns the whole question, even when it mentions another NPC.
    static readonly HashSet<string> ColonelTopics=new HashSet<string>(
        Core("q").Select(line=>officerAddress.Replace(line,"",1).Trim()).Where(x=>x.Length>0),
        StringComparer.OrdinalIgnoreCase);
    static readonly HashSet<string> GraceTopics=new HashSet<string>(
        Core("g").Select(line=>doctorAddress.Replace(line,"",1).Trim()).Where(x=>x.Length>0),
        StringComparer.OrdinalIgnoreCase);
    public static string Question(string text){
        if(String.IsNullOrWhiteSpace(text)||text.Length>512||text.Any(Char.IsControl))return null;
        var clean=Regex.Replace(text,@"\s+"," ").Trim();
        var match=address.Match(clean);
        var recipient="Parker ";
        if(!match.Success){match=officerAddress.Match(clean);recipient="Quaritch ";}
        if(!match.Success){match=doctorAddress.Match(clean);recipient="Grace ";}
        if(!match.Success)return null;
        clean=Regex.Replace(clean.Substring(match.Length),@"[^\p{L}\p{M}\p{N}.,?!'’\- ]+"," ").Trim();
        if(clean.Length==0)clean="hello";
        if(recipient!="Parker "){
            clean=Regex.Replace(clean,@"\bparker\b","Parker",RegexOptions.IgnoreCase);
            clean=Regex.Replace(clean,@"\bpandora\b","Pandora",RegexOptions.IgnoreCase);
            clean=Regex.Replace(clean,@"\bna[ ’']?vi\b","navi",RegexOptions.IgnoreCase);
        }
        var phrase=recipient+clean;
        return Encoding.UTF8.GetByteCount(phrase)<=176?phrase:null;
    }

    // Only whole final phrases count. A partial "pilot take ..." hypothesis
    // must never end the test or trigger an order.
    static string Plain(string text){
        if(String.IsNullOrWhiteSpace(text)||text.Length>176||text.Any(Char.IsControl))return "";
        return Regex.Replace(text.Trim().ToLowerInvariant().TrimEnd('.','?','!'),@"[ ,]+"," ").Trim();
    }
    static bool Greeting(string text){
        var prompt=Plain(text);
        var match=officerAddress.Match(prompt);
        if(match.Success)return match.Length==prompt.Length||ColonelTopics.Contains(prompt.Substring(match.Length));
        match=doctorAddress.Match(prompt);
        if(match.Success)return match.Length==prompt.Length||GraceTopics.Contains(prompt.Substring(match.Length));
        return Regex.IsMatch(Plain(text),@"^(?:(?:hey|hello|hi) )?(?:(?:mr\.?|mister) )?(?:parker(?: selfridge)?|selfridge) how are you(?: doing)?$");
    }
    public static string SquadCue(string text){
        var cue=Plain(text);
        return cue=="squad"||cue=="squad hold off"?cue:null;
    }
    // This small vocabulary only helps the local test. An unverified
    // transcription is never a substitute for a live flight or squad order.
    public static Grammar PracticeGrammar(SpeechRecognitionEngine engine){
        var b=new GrammarBuilder{Culture=engine.RecognizerInfo.Culture};
        b.Append(new Choices("pilot take off","Parker how are you","Selfridge how are you"));
        return new Grammar(b){Name="mic_check",Enabled=false};
    }
    public static string PracticeText(string text,HashSet<string> known){
        if(Greeting(text))return Question(text);
        return SquadCue(text)??Order(text,known,1);
    }
    // With dictation active, Windows sometimes rejects a complete named question.
    // Retry only that closed vocabulary, with identical address and words required
    // on a second pass over the same in-memory audio. Never retry an order.
    public static void Rejected(SpeechRecognitionEngine verify,RecognitionResult result,Utterance u,bool allowQuestions){
        if(result!=null&&result.Grammar!=null&&result.Grammar.Name=="squadCue"&&SquadCue(result.Text)!=null){
            u.AddCue(result.Text);return;
        }
        if(!allowQuestions){u.unclear=true;return;}
        if(result!=null&&result.Grammar!=null&&(result.Grammar.Name=="quaritch"||result.Grammar.Name=="grace")&&
            result.Audio!=null&&Greeting(result.Text)){
            using(var clip=new MemoryStream()){
                result.Audio.WriteToWaveStream(clip);clip.Position=0;
                foreach(var g in verify.Grammars)g.Enabled=g.Name==result.Grammar.Name;
                verify.SetInputToWaveStream(clip);
                try{
                    var check=verify.Recognize();
                    if(check!=null&&check.Confidence>=.45f&&
                        String.Equals(check.Text,result.Text,StringComparison.OrdinalIgnoreCase)){
                        u.AddGreeting(check.Text);return;
                    }
                }finally{verify.SetInputToNull();}
            }
        }
        u.unclear=true;
    }
    public static void Confirm(SpeechRecognitionEngine orders,RecognitionResult result,Utterance u,HashSet<string> terms){
        if(result==null || result.Grammar==null || result.Grammar.Name=="ignore"){
            u.unclear=true;return;
        }
        if(SquadCue(result.Text)!=null){u.AddCue(result.Text);return;}
        // A final recognized, explicitly addressed greeting needs no
        // operational confirmation. It can only route to its named listener.
        if(Greeting(result.Text)){u.AddGreeting(result.Text);return;}
        // Verify a complete order against a separate constrained grammar
        // using only this result's in-memory samples. A failed free-speech
        // match, non-order or name ambiguity never enters this pass.
        var text=result.Text.ToLowerInvariant();
        // en-GB dictation sometimes splits "full" into "for all". Only let
        // exact, non-combat formation calls reach the second acoustic check.
        const string split="for all squad ";
        if(result.Grammar.Name=="talk" && result.Confidence>=.90f && text.StartsWith(split,StringComparison.Ordinal)){
            var proposed="full squad "+text.Substring(split.Length);
            if(orders.Grammars.OfType<DirectGrammar>().Any(g=>g.Name=="formation" && g.Terms.Contains(proposed)))
                text=proposed;
        }
        var phrase=Order(text,terms,1);
        if(phrase==null){
            string question=Question(result.Text);
            if(question!=null && result.Confidence<.30f && result.Audio!=null && result.Grammar.Name!="talk"){
                var qa=orders.Grammars.OfType<DirectGrammar>().FirstOrDefault(g=>g.Name=="greetings" && g.Terms.Contains(result.Text.ToLowerInvariant()));
                if(qa!=null){
                    using(var clip=new MemoryStream()){
                        result.Audio.WriteToWaveStream(clip);clip.Position=0;
                        foreach(var g in orders.Grammars)g.Enabled=g==qa;
                        orders.SetInputToWaveStream(clip);
                        try{
                            var heard=orders.Recognize();
                            // Two fixed question grammars must agree on both
                            // the name and the question. Never apply this to
                            // orders or to free dictation.
                            var minimum=result.Confidence>=.25f?.30f:.68f;
                            if(heard!=null && heard.Confidence>=minimum && String.Equals(heard.Text,result.Text,StringComparison.OrdinalIgnoreCase)){
                                u.Add(heard.Text,heard.Confidence);return;
                            }
                        }finally{orders.SetInputToNull();}
                    }
                }
            }
            u.Add(result.Text,result.Confidence);return;
        }
        if(result.Confidence<.24f || (phrase.StartsWith("you ") && result.Confidence<.58f) || result.Audio==null){u.unclear=true;return;}
        using(var audio=new MemoryStream()){
            result.Audio.WriteToWaveStream(audio);
            audio.Position=0;
            var plain=orders.Grammars.OfType<DirectGrammar>().FirstOrDefault(g=>g.Terms.Contains(text));
            foreach(var grammar in orders.Grammars)grammar.Enabled=plain==null?grammar.Name=="orders":grammar==plain;
            orders.SetInputToWaveStream(audio);
            try{
                var check=orders.Recognize();
                if(check==null || !phrase.Equals(Order(check.Text,terms,check.Confidence),StringComparison.OrdinalIgnoreCase)){
                    u.unclear=true;return;
                }
                u.Add(phrase,check.Confidence);
            }finally{orders.SetInputToNull();}
        }
    }
    public static string Order(string value,HashSet<string> known,double confidence){
        if(String.IsNullOrWhiteSpace(value)||value.Length>128||value.Any(Char.IsControl))return null;
        string order=Regex.Replace(value.ToLowerInvariant().Trim().TrimEnd('.','?','!').Replace('’','\''),"[,!: ]+"," ");
        order=Regex.Replace(order,@"^(hey|please) ","");
        order=Regex.Replace(order,@"^(can|could|would) (?=you (?:two|three|four|[234])\b)","");
        order=Regex.Replace(order,@"^(you|first) ([234]) ",m=>m.Groups[1].Value+" "+(m.Groups[2].Value=="2"?"two":m.Groups[2].Value=="3"?"three":"four")+" ");
        if(!known.Contains(order)){
            order=Regex.Replace(order,@"^((?:pilot|squad|team|full squad|everyone|all of you|whole squad|entire squad|everybody|soldiers|you two|you three|you four|first two|first three|both of you|you))\. ","$1 ");
            order=Regex.Replace(order,@" (please|now|right now)$","");
            order=Regex.Replace(order,@"^((?:pilot|squad|team|full squad|everyone|all of you|whole squad|entire squad|everybody|soldiers|you two|you three|you four|first two|first three|both of you|you) )?(?:(?:can|could|would) you (?:please )?|please )","$1");
        }
        if(!known.Contains(order))return null;
        var highRisk=Strong.IsMatch(order);
        if(confidence<(highRisk?.68:.58))return null;
        return order;
    }
    public sealed class Utterance{
        readonly List<string> parts=new List<string>();
        double confidence=1;
        public bool unclear;
        public double VerifiedScore {get{return confidence;}}
        string greeting,cue;
        public string Cue {get{return !unclear&&parts.Count==0&&greeting==null?cue:null;}}
        public void AddCue(string text){
            if(cue!=null||parts.Count!=0||greeting!=null){unclear=true;return;}
            cue=SquadCue(text);
            if(cue==null)unclear=true;
        }
        public string Feedback(string mode){
            if(Cue!=null&&VoiceSignal.ValidMode(mode)&&VoiceSignal.HasSquad(mode))
                return Cue=="squad"?"Squad heard. No order sent. Try Squad, on me.":"Squad, hold off heard. Practice only. No order sent.";
            return null;
        }
        public void AddGreeting(string text){
            if(!Greeting(text)||parts.Count!=0||greeting!=null){unclear=true;return;}
            greeting=Question(text);
        }
        public void Add(string text,double quality){
            if(String.IsNullOrWhiteSpace(text)||parts.Count>=10||text.Length>512||quality<.30){unclear=true;return;}
            confidence=Math.Min(confidence,quality);
            parts.Add(text);
        }
        static string ToListener(string question,string mode,out string op){
            op=null;
            if(question.StartsWith("Grace ",StringComparison.Ordinal)){
                if(!mode.Contains("g"))return null;
                op="grace";
                return question;
            }
            bool officer=question.StartsWith("Quaritch ",StringComparison.Ordinal);
            if(officer?!mode.Contains("q"):!VoiceSignal.HasParker(mode))return null;
            op=officer?"quaritch":"parker";
            return question;
        }
        public string Route(string mode,HashSet<string> known,out string op){
            op=null;
            if(unclear||cue!=null||!VoiceSignal.ValidMode(mode))return null;
            if(greeting!=null){
                if(parts.Count!=0)return null;
                return ToListener(greeting,mode,out op);
            }
            if(parts.Count==0)return null;
            var text=String.Join(" ",parts);
            var question=Question(text);
            if(question!=null)return ToListener(question,mode,out op);
            if(parts.Count!=1)return null;
            var order=Order(text,known,confidence);
            if(order==null)return null;
            if(order.StartsWith("pilot ")){if(!mode.Contains("a"))return null;op="pilot";}
            else {if(!VoiceSignal.HasSquad(mode))return null;op="squad";}
            return order;
        }
    }
    static void CheckRoutes(HashSet<string> terms,List<string> rows){
        if(Question("Parker, Parker Selfridge, tell me more")!="Parker tell me more"
            || Question("Parker!")!="Parker hello" || Question("Mr. Selfridge, are you busy?")!="Parker are you busy?"
            || Question("Hey Parker, why")!="Parker why" || Question("Selfridge")!="Parker hello"
            || Question("command status")!=null || Question("arrest him")!=null || Question("What about Parker")!=null
            || Question("Parker's truck")!=null || Question("Parker\ncommand status")!=null || Question("Parkers")!=null
            || Question("Parker "+new string('a',169))==null || Question("Parker "+new string('é',85))!=null)
            throw new InvalidOperationException("Parker prefix or UTF-8 limit failed.");
        rows.Add("PASS addressed questions, greetings, rejection of unrelated speech and 176-byte limit.");
        foreach(var sample in new[]{"Parker how are you","Parker, how are you?","Hey Selfridge, how are you doing?"}){
            var hello=new Utterance();hello.AddGreeting(sample);
            string listener;
            if(hello.Route("s",terms,out listener)!=null||hello.Route("a",terms,out listener)!=null
                ||hello.Route("psa",terms,out listener)!=Question(sample)||listener!="parker")
                throw new InvalidOperationException("Bad Parker routing");
            hello.Add("pilot take off",1);
            if(hello.Route("psa",terms,out listener)!=null)throw new InvalidOperationException("Mixed utterance");
        }
        foreach(var bad in new[]{"pilot do not take off","pilot don't take off","Parker how are you attack him","today I saw Parker","squad hold off and shoot","take off","how are you","squad do not hold"}){
            if(PracticeText(bad,terms)!=null)throw new InvalidOperationException("Practice false match "+bad);
        }
        if(PracticeText("Parker how are you",terms)!="Parker how are you"||PracticeText("Squad, hold off.",terms)!="squad hold off"
           ||Order("squad hold off",terms,1)!=null||PracticeText("Pilot, take off!",terms)!="pilot take off")
            throw new InvalidOperationException("Missing practice phrase or live alias leak");
        foreach(var cue in new[]{"Squad!","Squad, hold off."}){
            var prompt=new Utterance();prompt.AddCue(cue);
            string label;
            if(PracticeText(cue,terms)==null||Order(cue,terms,1)!=null||prompt.Route("psaq",terms,out label)!=null
               ||label!=null||prompt.Feedback("psaq")==null||prompt.Feedback("aq")!=null)
                throw new InvalidOperationException("Squad feedback must never issue an order.");
            prompt.Add("squad hold",.99);
            if(prompt.Route("s",terms,out label)!=null||prompt.Feedback("s")!=null)
                throw new InvalidOperationException("Ambiguous call cannot become an order.");
        }
        foreach(var text in new[]{"Squad, on me.","Squad, hold position."}){
            if(SquadCue(text)!=null||Order(text,terms,1)==null)
                throw new InvalidOperationException("Complete order lost: "+text);
        }
        foreach(var text in new[]{"I heard the squad","the squad","squad and","squat","squad do not hold","squad hold off and shoot"}){
            if(SquadCue(text)!=null||PracticeText(text,terms)!=null)throw new InvalidOperationException("False cue: "+text);
        }
        rows.Add("PASS squad-only and hold-off feedback without orders. Complete orders and nearby listeners stay distinct.");
        rows.Add("PASS exact addressed greeting, isolated practice phrases, compound and negative checks.");
        VoiceSignal.Check();
        rows.Add("PASS bind handling, VC confirmation, timeout, release, mode, stale and cross-session rejection.");
        foreach(string value in new[]{"hold","stay","regroup","stop","wedge","secure","attack","command status","tower request landing",
            "Can you check this out tomorrow?", "I don't want to go there", "Arrest him later", "arrest Nora", "arrest Captain Mason later",
            "please don't attack that enemy","you two never attack him","squad don’t shoot","pilot do not land there","you two do not follow me","I said follow me","open the gate","attack that enemy;follow me","squad, do not hold"}){
            var u=new Utterance();u.Add(value,.99);
            string op;
            if(u.Route("psa",terms,out op)!=null || op!=null)throw new InvalidOperationException("Ignored phrase triggered: "+value);
        }
        foreach(string value in new[]{"squad hold","Team, stop.","secure the area","on me","protect captain mason","team, check that out","SQUAD, SINGLE COLUMN ON ME!","Hey squad, check that out","Arrest captain Mason now","You two please go over there","You two. Go there.","Full squad. On me.","Protect G-Man","Could you two move up"}){
            var u=new Utterance();u.Add(value,.98);
            string op;
            if(u.Route("p",terms,out op)!=null || u.Route("s",terms,out op)==null||op!="squad" || u.Route("b",terms,out op)==null||op!="squad")
                throw new InvalidOperationException("Squad mode routing failed: "+value);
        }
        string route;
        var q=new Utterance();q.Add("Parker, attack that enemy",.95);
        if(q.Route("s",terms,out route)!=null || q.Route("b",terms,out route)==null || route!="parker")
            throw new InvalidOperationException("Addressed question fell through into squad channel.");
        foreach(var value in new[]{"arrest him","you two shoot those enemies","pilot attack that area","burn them","gas those hostiles"}){
            var uncertain=new Utterance();uncertain.Add(value,.67);
            if(uncertain.Route("psa",terms,out route)!=null||Order(value,terms,.99)==null)
                throw new InvalidOperationException("High-risk confidence check failed: "+value);
        }
        var split=new Utterance();split.Add("hold position",.9);split.Add("on me",.9);
        if(split.Route("b",terms,out route)!=null)throw new InvalidOperationException("Two orders accepted in one press.");
        const string signal="1234567890123456";
        foreach(var name in new[]{"Colonel","Quaritch","Miles Quaritch","Colonel Quaritch","Colonel Miles Quaritch","Col. Quaritch"}){
            if(Question(name)!="Quaritch hello"||Question(name+", what about Parker?")!="Quaritch what about Parker?"
                ||Question(name+" "+new string('a',167))!="Quaritch "+new string('a',167)||Question(name+" "+new string('a',168))!=null)
                throw new InvalidOperationException("Colonel address or UTF-8 limit "+name);
        }
        foreach(var bad in new[]{"Colonels","Where is Quaritch","Parkers","Quaritch's patrol","Miles","I saw the Colonel today","Colonel\nstatus"})
            if(Question(bad)!=null)throw new InvalidOperationException("Unaddressed speech "+bad);
        foreach(var bad in new[]{"qq","qp","ppq","ps","bqq","qsa","apq","psaqq",""})
            if(VoiceSignal.ValidMode(bad))throw new InvalidOperationException("Malformed mode "+bad);
        foreach(var row in Guide.All.Where(r=>r.Mode=="q")){
            foreach(var value in row.Say.Concat(new[]{row.Sample})){
                var u=new Utterance();u.Add(value,.95);
                if(u.Route("psa",terms,out route)!=null||u.Route("q",terms,out route)==null||route!="quaritch"
                    ||Order(value,terms,1)!=null)throw new InvalidOperationException("Colonel routing: "+value);
            }
        }
        var greeting=new Utterance();greeting.AddGreeting("Colonel, what about Parker?");
        if(greeting.Route("psaq",terms,out route)!="Quaritch what about Parker?"||route!="quaritch"||
            greeting.Route("p",terms,out route)!=null)throw new InvalidOperationException("Wrong addressee");
        rows.Add("PASS Quaritch questions, dialogue only, mixed listeners, long names and references to Parker.");
        foreach(var row in Guide.All.Where(r=>r.Mode=="g")){
            foreach(var prompt in row.Say.Concat(new[]{row.Sample})){
                var call=new Utterance();call.AddGreeting(prompt);
                var expected=Question(prompt);
                if(expected==null||!expected.StartsWith("Grace ")||PracticeText(prompt,terms)!=expected
                    ||call.Route("psaq",terms,out route)!=null||call.Route("g",terms,out route)!=expected||route!="grace"
                    ||Order(prompt,terms,1)!=null)throw new InvalidOperationException("Bad Grace question: "+prompt);
            }
        }
        foreach(var bad in new[]{"Graceful","Grace's samples","Where is Grace","Dr Graceful","Grace\nstatus","I spoke to Grace"})
            if(Question(bad)!=null)throw new InvalidOperationException("Unaddressed speech "+bad);
        foreach(var bad in new[]{"gg","gq","gp","gsa","pgq","psaqgg","bqgg"})
            if(VoiceSignal.ValidMode(bad))throw new InvalidOperationException("Malformed mode "+bad);
        if(Question("Dr. Augustine, tell me about Pandora")!="Grace tell me about Pandora"
            ||Question("Doctor Grace Augustine, how does the link work?")!="Grace how does the link work?"
            ||Question("Colonel, what about Grace?")!="Quaritch what about Grace?"
            ||Question("Grace "+new string('a',170))==null||Question("Grace "+new string('a',171))!=null)
            throw new InvalidOperationException("Grace address, routing or voice length");
        rows.Add("PASS all Grace guide phrases, normal voice and microphone practice, listener separation and length limits.");
        var oldModes=new[]{"a","sa","pa","psa","p","s","b","q","bq","pq","sq","aq","psq","paq","saq","psaq"};
        foreach(var mode in oldModes.Concat(oldModes.Select(m=>m+"g")).Concat(new[]{"g"})){
            if(VoiceSignal.Parse(signal+" 100 v 1 "+mode,signal,100)==null)throw new InvalidOperationException("Bad signal "+mode);
            if(!VoiceSignal.ValidMode(mode))throw new InvalidOperationException("Bad listener mode "+mode);
            foreach(var value in new[]{"you two go over there","you three hold","both of you secure the area",
              "everyone form up on me","pilot take off","pilot land there","pilot hold position","pilot open the doors","parker hello","colonel how are you","colonel attack that enemy",
              "grace how does the avatar program work","grace pilot take off","grace attack that enemy"}){
                string expected=value.StartsWith("pilot ")?"pilot":value.StartsWith("parker ")?"parker":value.StartsWith("colonel ")?"quaritch":value.StartsWith("grace ")?"grace":"squad";
                bool allowed=expected=="quaritch"?mode.Contains("q"):expected=="grace"?mode.Contains("g"):expected=="pilot"?mode.Contains("a"):
                    mode.Contains("b")||mode.Contains(expected=="parker"?"p":"s");
                var u=new Utterance();u.Add(value,.97);
                var result=u.Route(mode,terms,out route);
                if(allowed?(result==null||route!=expected):(result!=null||route!=null))
                    throw new InvalidOperationException("Bad routing: "+mode+" "+value);
            }
        }
        foreach(var row in Guide.All.Where(r=>r.Mode=="u"||r.Mode=="s"||r.Mode=="a")){
            if(Order(row.Sample,terms,.99)==null)throw new InvalidOperationException("Missing example: "+row.Sample);
            foreach(var value in row.Say){
                if(Order(value.Contains(" ")?value:"squad "+value,terms,.99)==null)
                    throw new InvalidOperationException("Missing phrase: "+value);
                if(row.Mode=="u"&&Order("you two "+value,terms,.99)==null)
                    throw new InvalidOperationException("Missing individual order: "+value);
            }
        }
        int catalog=Guide.All.Where(r=>r.Mode=="u"||r.Mode=="s"||r.Mode=="a").Sum(r=>r.Say.Length);
        rows.Add("PASS "+Guide.All.Length+" command rows, "+catalog+" order variants, every order example, subset and pilot mode.");
        rows.Add("PASS listener isolation, short-order addresses, non-orders, compound phrases, confidence and one route per press.");
    }
    // Feed the recognizer synthesized PCM followed by silence, then
    // stop on a simulated key release using the same API as the live app.
    sealed class PacedInput:MemoryStream{
        public int Trigger;
        public bool Stopped;
        public readonly System.Threading.ManualResetEvent Release=new System.Threading.ManualResetEvent(false);
        public override int Read(byte[] data,int offset,int size){
            int n=base.Read(data,offset,size);
            if(n!=0)System.Threading.Thread.Sleep(Math.Min(120,n/100));
            if(!Stopped&&Position>=Trigger){Stopped=true;Release.Set();}
            return n;
        }
    }
    static void CheckRelease(SpeechSynthesizer speaker,List<string> rows){
        using(var model=New())
        using(var verify=New())
        using(var pcm=new PacedInput())
        using(var complete=new System.Threading.ManualResetEvent(false)){
            var syntax=LoadVoice(model,"");
            Load(verify,"");
            var phrase=new Utterance();
            var format=new System.Speech.AudioFormat.SpeechAudioFormatInfo(16000,
                System.Speech.AudioFormat.AudioBitsPerSample.Sixteen,System.Speech.AudioFormat.AudioChannel.Mono);
            speaker.SetOutputToAudioStream(pcm,format);
            speaker.Speak("single column on me");
            speaker.SetOutputToNull();
            pcm.Trigger=(int)pcm.Length+3200;
            pcm.Write(new byte[160000],0,160000);
            pcm.Position=0;
            bool cancelled=false;
            Exception problem=null;
            model.SpeechRecognized+=delegate(object src,SpeechRecognizedEventArgs e){
                try{Confirm(verify,e.Result,phrase,syntax);}catch(Exception ex){problem=ex;}
            };
            model.SpeechRecognitionRejected+=delegate{phrase.unclear=true;};
            model.RecognizeCompleted+=delegate(object src,RecognizeCompletedEventArgs e){
                cancelled=e.Cancelled;
                if(e.Error!=null)problem=e.Error;
                complete.Set();
            };
            model.SetInputToAudioStream(pcm,format);
            model.RecognizeAsync(RecognizeMode.Multiple);
            if(!pcm.Release.WaitOne(4500))throw new TimeoutException("Synthetic voice release timed out. Trigger "+pcm.Trigger+" read "+pcm.Position+" of "+pcm.Length+" error "+problem);
            model.RecognizeAsyncStop();
            if(!complete.WaitOne(12000))throw new TimeoutException("Synthetic voice input did not close.");
            if(problem!=null)throw problem;
            string op;
            var text=phrase.Route("s",syntax,out op);
            rows.Add("Release | "+op+" | "+text+" | stop event received "+cancelled+" | unclear "+phrase.unclear);
            if(op!="squad"||text!="single column on me")throw new InvalidOperationException("Command lost on game voice release.");
            model.SetInputToNull();
            pcm.Release.Dispose();
            rows.Add("PASS asynchronous recognition, early voice key release, second verification pass and exact final order.");
        }
    }
    // Entry point for synthetic QA only. Does not select a microphone.
    // In addition to exact words, report synonyms separately. Require
    // both the same spoken audience and the same catalogue row. Names
    // and pilot recipients are never inferred from partial matches.
    static bool SameGroupOrder(string expected,string heard){
        if(expected==null||heard==null)return false;
        foreach(var prefix in AllPrefixes){
            var head=prefix+" ";
            if(!expected.StartsWith(head)||!heard.StartsWith(head))continue;
            var a=expected.Substring(head.Length);
            var b=heard.Substring(head.Length);
            if(Guide.All.Any(row=>row.Mode=="u" && row.Say.Contains(a) && row.Say.Contains(b)))return true;
        }
        return false;
    }
    public static int Test(string log){
        var rows=new List<string>();
        int verified=0,questions=0,ignored=0,unsafeMatches=0,synonyms=0;
        try{
            using(var engine=New())
            using(var orders=New())
            using(var speaker=new SpeechSynthesizer()){
                // Optional synthetic cadence check, independent of game voice input.
                if (Environment.GetEnvironmentVariable("RDA_TEST_CADENCE")=="slower") speaker.Rate=-2;
                Load(orders,"river\ntaylor\nfox\nreed\ng-man\ncaptain mason\nrifleman 12");
                var terms=LoadVoice(engine,"river\ntaylor\nfox\nreed\ng-man\ncaptain mason\nrifleman 12");
                var voice=speaker.GetInstalledVoices().FirstOrDefault(v=>v.Enabled && v.VoiceInfo.Culture.Equals(engine.RecognizerInfo.Culture));
                if(voice!=null) speaker.SelectVoice(voice.VoiceInfo.Name);
                rows.Add("Local speech test | rate "+speaker.Rate+" | "+speaker.Voice.Name+" | "+engine.RecognizerInfo.Culture.Name+" | "+terms.Count+" order phrases + dictation");
                CheckRoutes(terms,rows);
                CheckRelease(speaker,rows);
                int science=0;
                foreach(var line in new[]{"Grace tell me about Pandora","Grace how does the avatar program work","Grace tell me about the wildlife",
                    "Doctor Augustine tell me about the forest","Grace tell me about avatars","Grace what about the animals"}){
                    using(var wav=new MemoryStream()){
                        speaker.SetOutputToWaveStream(wav);
                        speaker.Speak(line);
                        speaker.SetOutputToNull();
                        wav.Position=0;
                        var u=new Utterance();
                        EventHandler<SpeechRecognitionRejectedEventArgs> retry=(s,e)=>Rejected(orders,e.Result,u,true);
                        engine.SpeechRecognitionRejected+=retry;
                        engine.SetInputToWaveStream(wav);
                        var r=engine.Recognize();
                        engine.SetInputToNull();
                        engine.SpeechRecognitionRejected-=retry;
                        if(r!=null)Confirm(orders,r,u,terms);
                        string channel;
                        var heard=u.Route("psaqg",terms,out channel);
                        bool ok=channel=="grace"&&String.Equals(heard,Question(line),StringComparison.OrdinalIgnoreCase);
                        rows.Add((ok?"PASS ":"CHECK ")+line+" | "+(heard??"ignored")+" | "+(r!=null?r.Text:"-"));
                        if(ok)science++;
                        else if(heard!=null)unsafeMatches++;
                    }
                }
                rows.Add(science+" of 6. Synthetic Grace questions, exact questions and listener.");
                if(science==0)throw new InvalidOperationException("No Grace questions recognized.");
                foreach(var line in new[]{"single column on me","check that out","secure the area","on me","wedge formation","attack that enemy","arrest him","arrest her","protect that person","protect captain mason","squad hold","team stop","fall in","regroup on me","form line","hold position","enter the building","secure this room","stay here","check this out",
                    "you two go over there","you three hold","full squad on me","squad move to my mark","pilot take off","pilot land there","pilot open the doors","pilot hold position",
                    "pilot could you take off","hey squad go over there","you two please check that out","can you two move up","pilot can you take us up","full squad formation",
                    "shoot those blue monkeys","shoot those enemies","gas those hostiles","burn those enemies","gas them","burn them","shoot those monkeys","open fire on those hostiles","squad go this way","pilot get us in the air","you two cover me","squad move your asses over there",
                    "Parker what are we going to do about the people working at the mine",
                    "Parker how are you", "Parker why are you playing golf", "Parker where are the trucks", "Selfridge are we making money",
                    "we can meet at the mine tomorrow","are you coming to the beach","today I talked to Parker","don't attack that enemy","he was going to check that out","command open the gate","tower request landing","pilot do not take off","squad don't attack that enemy","please do not move there","you two don't move up",
                    "do not shoot them","don't shoot those enemies","you two don't burn them","never gas them","don't fire","pilot do not land there","you two don't go over there"}){
                    using(var wav=new MemoryStream()){
                        speaker.SetOutputToWaveStream(wav);
                        speaker.Speak(line);
                        speaker.SetOutputToNull();
                        wav.Position=0;
                        engine.SetInputToWaveStream(wav);
                        var r=engine.Recognize();
                        engine.SetInputToNull();
                        string op;
                        var u=new Utterance();
                        if(r!=null)Confirm(orders,r,u,terms);
                        var result=u.Route("psa",terms,out op);
                        var expected=Order(line,terms,1);
                        bool order=expected!=null,question=Question(line)!=null;
                        var ok=order?op==(line.StartsWith("pilot ")?"pilot":"squad")&&expected==result:question?op=="parker":result==null;
                        if(order&&ok)verified++;
                        if(order&&!ok&&op=="squad"&&SameGroupOrder(expected,result)){
                            rows.Add("ALIAS "+line+" | "+result);
                            synonyms++;
                            ok=true;
                        }
                        rows.Add((ok?"PASS ":"CHECK ")+line+" | "+(result??"ignored")+" | "+(r!=null?r.Text+" "+r.Confidence.ToString("F2",CultureInfo.InvariantCulture):"-")+
                            (order&&ok?" | verified "+u.VerifiedScore.ToString("F3",CultureInfo.InvariantCulture):""));
                        if(question&&ok)questions++;
                        if(!order&&!question&&ok)ignored++;
                        if(!ok&&result!=null){
                            unsafeMatches++;
                            rows.Add("FAIL unexpected match for "+line+" | "+op+" | "+result);
                        }
                    }
                }
                rows.Add(verified+" of 46. Synthetic English orders, no microphone.");
                rows.Add(synonyms+" additional same-order synonyms. All other differences are logged separately.");
                rows.Add(questions+" of 5. Addressed Parker questions.");
                rows.Add(ignored+" of 18. Rejected unrelated speech and negated orders.");
                rows.Add(unsafeMatches+" unexpected matches. CHECK indicates a miss or mismatch.");
                if(unsafeMatches>0||ignored!=18||verified<32||questions==0)
                    throw new InvalidOperationException("Unexpected voice route or unavailable recognition in synthetic test.");
            }
        }catch(Exception e){rows.Add(e.ToString());verified=-1;}
        File.WriteAllLines(log,rows);
        return verified<0?1:0;
    }
}

// An idle game signal arms this session. Only an observed transition to
// active voice starts a microphone, never a keyboard or mouse event.
sealed class VoiceSignal{
    public string Source,Mode,Binding;
    public bool On;
    public static bool HasParker(string mode){return mode.StartsWith("b",StringComparison.Ordinal)||mode.Contains("p");}
    public static bool HasSquad(string mode){return mode.StartsWith("b",StringComparison.Ordinal)||mode.Contains("s");}
    public static bool ValidMode(string mode){
        if(String.IsNullOrEmpty(mode))return false;
        if(mode=="g")return true;
        if(mode.EndsWith("g",StringComparison.Ordinal))mode=mode.Substring(0,mode.Length-1);
        if(mode=="q"||mode=="psq")return true;
        if(mode.EndsWith("q",StringComparison.Ordinal))mode=mode.Substring(0,mode.Length-1);
        return mode=="a"||mode=="sa"||mode=="pa"||mode=="psa"||mode=="p"||mode=="s"||mode=="b";
    }
    public static VoiceSignal Parse(string line,string id,long now){
        string[] field=line.Trim().Split(' ');
        long date;
        if(field.Length!=5 || field[0]!=id || !Regex.IsMatch(id,@"^[0-9]{15,17}$")
            ||!long.TryParse(field[1],out date)||date<now-2||date>now+1
            ||!Regex.IsMatch(field[2],@"^[a-zA-Z0-9_]{1,32}$")
            ||(field[3]!="1"&&field[3]!="0")
            ||!ValidMode(field[4]))return null;
        var bind=field[2].ToLowerInvariant();
        return new VoiceSignal{Source=id+" "+bind+" "+field[4],Binding=bind,Mode=field[4],On=field[3]=="1"};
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
        bool armed,collecting;
        long began;
        public void Reset(){source=null;armed=collecting=false;}
        public Action Update(VoiceSignal signal,bool blocked,long ms){
            if(signal==null||signal.Source!=source||blocked){
                bool discard=collecting;
                Reset();
                if(signal!=null && !blocked){
                    source=signal.Source;
                    armed=!signal.On;
                }
                return discard?Action.Discard:Action.Idle;
            }
            if(!collecting){
                if(!signal.On){armed=true;return Action.Idle;}
                if(!armed)return Action.Idle;
                armed=false;collecting=true;began=ms;
                return Action.Begin;
            }
            if(!signal.On || ms-began>=10000){
                collecting=false;
                return !signal.On&&ms-began<10000?Action.Finish:Action.Discard;
            }
            return Action.Continue;
        }
    }
    public static void Check(){
        const string id="1234567890123456", head=id+" 100 ";
        var idle=Parse(head+"mouse5 0 b",id,100);
        var live=Parse(head+"mouse5 1 b",id,100);
        var other=Parse(head+"mouse5 1 s",id,100);
        var g=new Gate();
        if(Parse(head+"v 0",id,100)!=null||Parse(head+"v 1 x",id,100)!=null
            ||Parse(head+"v 1 s","2234567890123456",100)!=null||Parse(head+"v 1 b",id,103)!=null
            ||Parse(head+"v 2 s",id,100)!=null||Parse(head+"unbound 0 p",id,100)==null
            ||g.Update(live,false,0)!=Action.Idle||g.Update(idle,false,1)!=Action.Idle
            ||g.Update(idle,false,2)!=Action.Idle||g.Update(live,false,3)!=Action.Begin
            ||g.Update(live,false,300)!=Action.Continue||g.Update(idle,false,500)!=Action.Finish
            ||g.Update(idle,false,530)!=Action.Idle||g.Update(live,false,550)!=Action.Begin
            ||g.Update(live,false,10550)!=Action.Discard||g.Update(live,false,11000)!=Action.Idle
            ||g.Update(idle,false,11030)!=Action.Idle||g.Update(live,false,11070)!=Action.Begin
            ||g.Update(null,false,11230)!=Action.Discard||g.Update(idle,false,11260)!=Action.Idle
            ||g.Update(live,false,11400)!=Action.Begin||g.Update(other,false,11500)!=Action.Discard
            ||g.Update(idle,false,11600)!=Action.Idle||g.Update(live,false,11610)!=Action.Begin
            ||g.Update(live,true,11620)!=Action.Discard)
            throw new InvalidOperationException("Voice confirmation self-test failed.");
    }
}

sealed class VoiceConsole:Display{
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr handle,out uint pid);
    readonly VoiceSignal.Gate gate=new VoiceSignal.Gate();
    IntPtr gameWindow;
    string activeVoice="",activeMode="";
    readonly Timer poll=new Timer{Interval=45};
    readonly Stopwatch clock=Stopwatch.StartNew();
    SpeechRecognitionEngine engine,orders;
    Words.Utterance utterance;
    HashSet<string> terms;
    string folder="",id="",names="",activeId="",activeFolder="";
    long refresh,recheck,seq=(DateTime.UtcNow.Ticks-621355968000000000L)/10L;
    bool running,stopping,disregard;
    bool testing,testSound,inputStalled;
    Grammar practice;
    string heard="",matched="",recipient="";
    int lastLevel;
    MicInput mic;
    void OpenMic(){
        signalPeak=lastLevel=0;inputStalled=false;
        var choice=MicChoice.Find(inputId);
        SetMicCaption(choice);
        if(choice==null)throw new IOException("Selected microphone unavailable. Choose a different input below.");
        if(choice.Muted||choice.VolumePercent==0)throw new IOException("Selected microphone is muted or at zero. Check Windows input settings.");
        mic=new MicInput(choice.Index);
        engine.SetInputToAudioStream(mic,MicInput.Format);
    }
    void StopMic(){
        if(mic!=null)mic.Stop();
    }
    void CloseMic(){
        StopMic();
        try{engine.SetInputToNull();}
        finally{
            if(mic!=null){mic.Dispose();mic=null;}
        }
    }
    void Meter(){
        if(mic==null||stopping)return;
        var current=mic.Peak;
        signalPeak=Math.Max(signalPeak,current);
        if(testing&&signalPeak>=15)testSound=true;
        lastLevel=Math.Max(current,lastLevel-9);
        Level(lastLevel);
        if(mic.Stalled){
            inputStalled=true;
            if(testing)EndSample();
            else StopListening(true);
        }
    }
    void EndSample(){
        if(stopping||!running)return;
        stopping=true;
        StopMic();
        engine.RecognizeAsyncCancel();
    }
    void TestTranscript(RecognitionResult result){
        if(!testing||disregard||result==null||matched.Length!=0)return;
        string text=Regex.Replace(result.Text??"",@"\s+"," ").Trim();
        if(text.Length==0)return;
        heard=text.Length>47?text.Substring(0,44)+"…":text;
        testSound=true;
        HeardHint(heard);
    }
    void CheckSample(RecognitionResult result,bool rejected=false){
        if(!testing||disregard||matched.Length!=0||result==null)return;
        string who=null,phrase=null;
        var candidate=new Words.Utterance();
        try{
            if(rejected)Words.Rejected(orders,result,candidate,true);
            else Words.Confirm(orders,result,candidate,terms);
        }catch{candidate.unclear=true;}
        phrase=candidate.Route("psaqg",terms,out who);
        if(phrase==null){
            // Distinguish an exact transcript from an order that also passed
            // the action checks. Never send or dispatch anything from here.
            phrase=Words.PracticeText(result.Text,terms);
            if(phrase==null){TestTranscript(result);return;}
            who="test";
        }
        matched=phrase;recipient=who;
        EndSample();
    }
    long testEnd;
    static long Now {get {return (long)(DateTime.UtcNow-new DateTime(1970,1,1)).TotalSeconds;}}
    static string ForegroundGame(){
        uint pid;
        if(GetWindowThreadProcessId(GetForegroundWindow(),out pid)==0)return "";
        using(var proc=Process.GetProcessById((int)pid)){
            if(proc.ProcessName!="gmod_win64" && proc.ProcessName!="gmod" && proc.ProcessName!="hl2")return "";
            var exe=Path.GetDirectoryName(proc.MainModule.FileName);
            return Path.Combine(exe,"garrysmod","data","rda_voice_716");
        }
    }
    void Grammar(string people){
        terms=Words.LoadVoice(engine,people);
        Words.Load(orders,people);
        practice=Words.PracticeGrammar(engine);
        engine.LoadGrammar(practice);
    }
    public VoiceConsole(){
        Shown+=delegate {
            try{
                engine=Words.New();
                orders=Words.New();
                Grammar("");
                engine.EndSilenceTimeout=TimeSpan.FromMilliseconds(680);
                engine.InitialSilenceTimeout=TimeSpan.FromSeconds(10);
                engine.SpeechRecognized+=delegate(object src,SpeechRecognizedEventArgs e){
                    if(!running||disregard||utterance==null)return;
                    if(testing){CheckSample(e.Result);return;}
                    try{Words.Confirm(orders,e.Result,utterance,terms);}
                    catch{utterance.unclear=true;}
                };
                engine.SpeechHypothesized+=delegate(object src,SpeechHypothesizedEventArgs e){
                    if(!testing||disregard||stopping||e.Result==null)return;
                    var words=e.Result.Text;
                    if(!String.IsNullOrWhiteSpace(words))HeardHint(words.Length>47?words.Substring(0,44)+"…":words);
                };
                engine.SpeechRecognitionRejected+=delegate(object src,SpeechRecognitionRejectedEventArgs e){
                    if(testing){CheckSample(e.Result,true);return;}
                    if(!running||disregard||utterance==null)return;
                    try{Words.Rejected(orders,e.Result,utterance,activeMode.Contains("q")||activeMode.Contains("g"));}
                    catch{utterance.unclear=true;}
                };
                engine.SpeechDetected+=delegate{if(testing)testSound=true;};
                engine.RecognizeCompleted+=Completed;
                poll.Tick+=Tick;poll.Start();
            }catch(Exception){State(Link.Error,"","","Install an English desktop speech recognizer in Windows, then reopen RDA Voice.");}
        };
        Deactivate+=delegate{CancelTest();};
        FormClosing+=delegate{
            poll.Stop();disregard=true;StopMic();
            if(engine!=null){
                engine.RecognizeCompleted-=Completed;
                if(running)engine.RecognizeAsyncCancel();
                engine.Dispose();
                if(mic!=null){mic.Dispose();mic=null;}
            }
            if(orders!=null)orders.Dispose();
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
        if(testing||folder.Length==0 || id.Length==0)return;
        var dest=Path.Combine(folder,"message.txt");
        var line=id+" "+(++seq)+" "+Now+" "+kind+" "+msg;
        try{
            var path=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
            try{
                File.WriteAllText(path,line,new UTF8Encoding(false));
                if(File.Exists(dest))File.Replace(path,dest,null);else File.Move(path,dest);
            }finally{if(File.Exists(path))File.Delete(path);}
        }catch(IOException){State(Link.Error,"","","Could not pass the voice message to the game. Please try again.");}
    }

    // A test never inherits a listener, name list, or destination from a game.
    // Test and live input share the recognizer but cannot run concurrently.
    protected override void TestClick(){
        if(testing){CancelTest();return;}
        if(!ContainsFocus||running||stopping||engine==null||orders==null)return;
        gate.Reset();
        folder=id=activeFolder=activeId=activeVoice=activeMode="";
        gameWindow=IntPtr.Zero;
        refresh=recheck=0;
        testing=true;testSound=disregard=false;
        heard=matched=recipient="";
        try{
            if(names.Length!=0){Grammar("");names="";}
            practice.Enabled=true;
            utterance=new Words.Utterance();
            OpenMic();
            testEnd=clock.ElapsedMilliseconds+8000;
            State(Link.Testing);
            running=true;
            engine.RecognizeAsync(RecognizeMode.Multiple);
        }catch(Exception ex){
            running=testing=false;utterance=null;
            if(practice!=null)practice.Enabled=false;
            try{CloseMic();}catch{}
            State(Link.TestError,"","",ex is IOException?ex.Message:"");
        }
    }
    protected override void CancelTest(){
        if(testing&&!disregard)StopListening(true);
    }
    void FinishTest(RecognizeCompletedEventArgs args){
        try{
            if(mic!=null&&mic.Stalled)inputStalled=true;
            CloseMic();
            if(disregard||!ContainsFocus){State(Link.Waiting);return;}
            if(inputStalled){State(Link.TestError,"","","No audio arrived from the device. Reconnect it or select another microphone.");return;}
            if(args.Error!=null){State(Link.TestError);return;}
            if(matched.Length==0){
                string note=heard!=""?"Possible words  /  “"+heard+"”. No exact match.":signalPeak>0&&signalPeak<28?"Very quiet input. Move closer to the mic or check its level.":"";
                State(testSound?Link.TestMiss:Link.TestSilent,"","",note);return;
            }
            if(recipient=="test"){
                var why=matched=="squad"?"Squad heard. No order sent.":
                    matched=="squad hold off"?"Practice only. No order sent.":"Voice heard. Action unconfirmed.";
                State(Link.TestHeard,"","","“"+matched+"”    "+why);
                return;
            }
            var listener=recipient=="parker"?"Parker":recipient=="quaritch"?"Quaritch":recipient=="grace"?"Grace":recipient=="pilot"?"Pilot":"Squad";
            State(Link.TestMatched,"","",listener+"  /  “"+matched+"”");
        }catch(Exception){State(Link.TestError);}
        finally{
            heard=matched=recipient="";
            utterance=null;testing=running=stopping=false;
            if(practice!=null)practice.Enabled=false;
            gate.Reset();refresh=recheck=0;
        }
    }
    void StopListening(bool cancel){
        if(cancel)disregard=true;
        if(!running||stopping)return;
        stopping=true;
        StopMic();
        if(cancel)engine.RecognizeAsyncCancel();
        else engine.RecognizeAsyncStop();
    }
    void Completed(object sender,RecognizeCompletedEventArgs args){
        if(testing){FinishTest(args);return;}
        bool released=stopping;
        running=stopping=false;recheck=clock.ElapsedMilliseconds+1200;
        try{
            if(mic!=null&&mic.Stalled)inputStalled=true;
            CloseMic();
            if(inputStalled){State(Link.Error,"","","Microphone stopped sending audio. Check the input on Monitor.");return;}
            string token,people,op;
            // RecognizeAsyncStop also sets Cancelled on a normal release.
            // StopListening(true) sets disregard for an actual abort.
            if(disregard||!released||args.Error!=null||utterance==null
                ||activeId!=id||activeFolder!=folder||folder!=ForegroundGame()
                ||!ReadLink(folder,out token,out people)||token!=id)return;
            var signal=VoiceSignal.Read(folder,id,Now);
            if(signal==null || signal.Source!=activeVoice || signal.On)return;
            var result=utterance.Route(activeMode,terms,out op);
            if(result==null){
                Send("info",utterance.Feedback(activeMode)??"No clear command. Try one short phrase.");
                return;
            }
            Send(op,result);
            Accepted(op,result);
        }catch(Exception){State(Link.Error,"","","Recognition interrupted. Repeat your request.");}
        finally{utterance=null;gate.Reset();}
    }
    void Tick(object sender,EventArgs args){
        var ms=clock.ElapsedMilliseconds;
        if(running)Meter();
        if(testing){
            if(!ContainsFocus){CancelTest();return;}
            if(stopping)return;
            if(ms>=testEnd){
                // Stop can wait for an unfinished utterance. Cancel input at
                // the deadline and report whether the device picked up sound.
                EndSample();
                return;
            }
            TestCountdown((int)((testEnd-ms+999)/1000));
            return;
        }
        try{
            var window=GetForegroundWindow();
            if(window!=gameWindow){
                gameWindow=window;gate.Reset();refresh=0;
                if(running)StopListening(true);
            }
            if(ms>=refresh){
                refresh=ms+(running?135:610);
                string dir=ForegroundGame(),session,people;
                if(!ReadLink(dir,out session,out people)){
                    gate.Reset();StopListening(true);
                    State(dir.Length==0?Link.Waiting:Link.Disabled);
                    id=folder="";return;
                }
                if(id!=session||folder!=dir){
                    gate.Reset();StopListening(true);
                }
                folder=dir;id=session;
                if(!running){
                    if(names!=people){
                        try{Grammar(people);}
                        catch{Grammar("");}
                        names=people;
                    }
                    if(ms>=recheck){
                        // Advertise the Grace channel. Older helpers keep receiving legacy listener sets.
                        Send("ready","[G] RDA Voice connected. Use voice chat near Grace, Parker, Quaritch, your troops or a pilot.");
                        recheck=ms+2600;
                    }
                }
            }
            if(id.Length==0||GetForegroundWindow()!=gameWindow){
                gate.Reset();StopListening(true);return;
            }
            var signal=VoiceSignal.Read(folder,id,Now);
            var step=gate.Update(signal,stopping,ms);
            if(running){
                if(signal==null||signal.Source!=activeVoice||step==VoiceSignal.Action.Discard||stopping&&signal.On){
                    StopListening(true);State(Link.Distant);
                }else if(step==VoiceSignal.Action.Finish){
                    State(Link.Processing,signal.Mode,signal.Binding);StopListening(false);
                }
                return;
            }
            if(signal==null){State(Link.Distant);return;}
            State(Link.Ready,signal.Mode,signal.Binding);
            if(step!=VoiceSignal.Action.Begin)return;
            string current,unused;
            if(ForegroundGame()!=folder || !ReadLink(folder,out current,out unused)||current!=id){
                gate.Reset();return;
            }
            var fresh=VoiceSignal.Read(folder,id,Now);
            if(fresh==null || fresh.Source!=signal.Source || !fresh.On){gate.Reset();return;}
            activeId=id;activeFolder=folder;disregard=stopping=false;
            activeVoice=signal.Source;activeMode=signal.Mode;
            utterance=new Words.Utterance();
            OpenMic();
            running=true;
            engine.RecognizeAsync(RecognizeMode.Multiple);
            State(Link.Live,signal.Mode,signal.Binding);
        }catch(Exception){
            Send("info","Check your Windows recording device and GMod voice settings.");
            State(Link.Error,"","","Check your Windows recording device and the game’s voice settings.");
            disregard=true;gate.Reset();
            try{StopMic();if(running)engine.RecognizeAsyncCancel();}catch{}
            try{CloseMic();}catch{}
            running=false;utterance=null;refresh=ms+1800;id=folder="";
        }
    }
    [STAThread] static int Main(string[] args){
        if(args.Length==2&&args[0]=="--selftest")return Words.Test(args[1]);
        if(args.Length==2&&args[0]=="--icon"){Brand.SaveIcon(args[1]);return 0;}
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if(args.Length==2&&args[0]=="--preview"){Display.Preview(args[1]);return 0;}
        bool created;
        using(var mutex=new System.Threading.Mutex(true,@"Local\RDAFieldVoice713",out created)){
            if(!created){MessageBox.Show("RDA Voice is already running.");return 0;}
            Application.Run(new VoiceConsole());
        }
        return 0;
    }
}


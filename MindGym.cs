using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace MindGym
{
    public class AttemptRecord
    {
        public string Id { get; set; }
        public double Score { get; set; }
        public string Confidence { get; set; }
        public string Date { get; set; }
    }

    public class SkillRecord
    {
        public int Xp { get; set; }
        public List<AttemptRecord> Attempts { get; set; }
        public SkillRecord() { Xp = 0; Attempts = new List<AttemptRecord>(); }
    }

    public class AppSettings
    {
        public string BaseUrl { get; set; }
        public string ModelId { get; set; }
        public bool LightTheme { get; set; }
        public bool SidebarCollapsed { get; set; }
        public AppSettings() { BaseUrl = "http://127.0.0.1:1234/v1"; ModelId = ""; LightTheme = false; SidebarCollapsed = false; }
    }

    public class UserState
    {
        public Dictionary<string, SkillRecord> Skills { get; set; }
        public Dictionary<string, int> DailyXp { get; set; }
        public AppSettings Settings { get; set; }
        public UserState()
        {
            Skills = new Dictionary<string, SkillRecord>();
            foreach(string id in Bank.SkillIds) Skills[id] = new SkillRecord();
            DailyXp = new Dictionary<string, int>();
            Settings = new AppSettings();
        }
    }

    public class Exercise
    {
        public string Id, Title, Prompt, Context, Rationale;
        public string[] Choices;
        public int[] Answers;
        public bool Multi;
        public Exercise(string id, string title, string prompt, string context, string rationale, string[] choices, int[] answers, bool multi)
        { Id=id; Title=title; Prompt=prompt; Context=context; Rationale=rationale; Choices=choices; Answers=answers; Multi=multi; }
    }

    public static class Bank
    {
        public static readonly string[] SkillIds = new string[] { "evidence", "assumptions", "questioning", "causal", "perspective", "calibration" };
        public static string SkillName(string id) { switch(id){case "evidence":return "Evidence evaluation";case "assumptions":return "Assumption spotting";case "questioning":return "High-value questioning";case "causal":return "Causal reasoning";case "perspective":return "Perspective shifting";default:return "Confidence calibration";} }
        public static string SkillDescription(string id) { switch(id){case "evidence":return "Separate what information supports from what it merely suggests.";case "assumptions":return "Find what must be true for a claim or plan to work.";case "questioning":return "Find the missing information that could change a decision.";case "causal":return "Separate cause from coincidence and test other explanations.";case "perspective":return "Consider plausible views and stakeholders you may have missed.";default:return "Match confidence to evidence and notice misplaced certainty.";} }
        public static string SkillIcon(string id) { switch(id){case "evidence":return "01";case "assumptions":return "02";case "questioning":return "03";case "causal":return "04";case "perspective":return "05";default:return "06";} }
        public static Brush SkillColor(string id) { switch(id){case "evidence":return Theme.Teal;case "assumptions":return Theme.Blue;case "questioning":return Theme.Blue;case "causal":return Theme.Teal;case "perspective":return Theme.Blue;default:return Theme.Blue;} }

        public static List<Exercise> For(string skill)
        {
            if (skill == "evidence") return new List<Exercise> {
                new Exercise("ev-01","A recovery drink survey","Which conclusion goes beyond the evidence?","A small survey asked 40 volunteers at one city gym whether they liked a new recovery drink. 28 said yes. The survey did not track workouts or compare results with people who did not drink it.","The survey measured preference, not recovery. There was no performance measure or comparison group, so the causal claim is unsupported.",new string[]{"The survey found that 70% of participating gym members liked the drink.","The drink improves athletic recovery because most participants liked it.","The survey was small and only included volunteers from one gym."},new int[]{1},false),
                new Exercise("ev-02","The productivity pilot","Pick the strongest conclusion supported by the pilot.","A company gave a new planning app to 12 volunteers for one week. They reported feeling more organized. The company did not compare task completion with a control group or measure longer-term use.","Only volunteers’ reported feelings were measured. The pilot does not establish productivity gains or predict what would happen company-wide.",new string[]{"The app causes employees to finish more work.","Volunteers reported feeling more organized after trying the app.","The app will improve productivity across the company."},new int[]{1},false),
                new Exercise("ev-03","The headline claim","Which sentence is an inference, not a directly measured fact?","A city report says bicycle counts on one downtown bridge rose 18% in April compared with March. It gives no counts for other bridges and does not analyze why the change occurred.","The report covers one bridge and describes a change, but it does not show a city-wide trend or establish why the count rose.",new string[]{"Bicycle counts on the measured bridge were higher in April than March.","Cycling increased across the whole city because a new bike lane opened.","The report compared April and March counts for one bridge."},new int[]{1},false),
                new Exercise("ev-04","The customer rating","Which claim is not established by these ratings?","An online store displays an average rating of 4.8 from 25 reviews. Reviews are voluntary. The page does not show how many customers bought the product or how reviewers were selected.","The rating summarizes voluntary reviews, not all customers. Without the number and selection of buyers, it cannot establish that nearly all customers are satisfied.",new string[]{"The displayed reviews average 4.8 stars.","Most reviewers who left a rating gave a positive score.","Nearly all customers are satisfied with the product."},new int[]{2},false)
            };
            if (skill == "assumptions") return new List<Exercise> {
                new Exercise("as-01","The late-bus proposal","What must be true for this proposal to reduce missed classes?","A school proposes moving the first bell 20 minutes later. The principal says this will improve attendance because students will have more time to get to school.","The proposal assumes students who miss class are mainly late because of morning timing, and that the change will not create other conflicts.",new string[]{"Most absences are caused by students arriving late in the morning.","Students prefer a later school day.","The school has a large parking lot."},new int[]{0},false),
                new Exercise("as-02","The cheaper supplier","Which hidden premise supports the manager’s decision?","A manager chooses a supplier with the lowest unit price and says this will reduce total operating costs.","The conclusion depends on the lower unit price not being offset by shipping, defects, delays, or other costs.",new string[]{"The supplier can meet the required quality and delivery needs without adding offsetting costs.","The supplier has the shortest company name.","The current supplier is located in the same city."},new int[]{0},false),
                new Exercise("as-03","The survey link","Which assumption makes the survey results useful for the whole community?","A town posts a voluntary online survey and concludes that residents want a new sports center because most responses support it.","For the response share to represent the town, people who answered need to reflect the wider resident population; the voluntary link alone does not establish that.",new string[]{"People who chose to respond represent residents who did not answer.","Everyone who answered lives near the proposed site.","The survey was completed on a weekday."},new int[]{0},false),
                new Exercise("as-04","The new checklist","Which assumption connects the checklist to fewer safety incidents?","A workshop introduces a checklist and predicts that incidents will fall next month.","The prediction assumes workers will use the checklist correctly and that the hazards it covers contribute to incidents.",new string[]{"Workers will use it, and it addresses hazards that meaningfully contribute to incidents.","The checklist is printed on bright paper.","The workshop has fewer employees than last year."},new int[]{0},false)
            };
            if (skill == "causal") return new List<Exercise> {
                new Exercise("ca-01","The reading reminder","What is the strongest reason not to credit the reminder alone for the score increase?","After a school emails families a reading reminder, average reading scores rise. There is no comparison group, and the school also added tutoring that month.","The simultaneous tutoring change is an alternative cause; the before-and-after increase cannot isolate the reminder’s effect.",new string[]{"The tutoring added at the same time could have contributed to the increase.","The reminder was sent by email.","The average score rose after the reminder."},new int[]{0},false),
                new Exercise("ca-02","Umbrellas and traffic","Which explanation best fits the relationship without claiming umbrellas cause crashes?","On rainy days, umbrella sales and traffic collisions both rise in a city.","Rain is a plausible common cause: it increases umbrella use and makes roads more hazardous.",new string[]{"Rain likely affects both umbrella sales and road conditions.","Buying umbrellas causes drivers to crash.","The two measures cannot change on the same day."},new int[]{0},false),
                new Exercise("ca-03","The productivity course","Which evidence would best test whether the course caused higher output?","A company’s output rose after employees attended a productivity course. The busiest team attended first.","A fair comparison with similar teams, accounting for baseline differences, helps distinguish course effects from workload or team differences.",new string[]{"Compare change in output with a similar team that did not yet take the course.","Ask attendees whether they liked the instructor.","Compare output this year with the company’s best-ever month."},new int[]{0},false),
                new Exercise("ca-04","The garden and grades","Which missing factor could explain both a new garden and higher grades?","A principal says the school garden improved grades because grades rose after the garden opened.","Other simultaneous changes, such as staffing, student composition, or teaching time, could explain the trend.",new string[]{"A new tutoring program began at the same time.","The garden has six raised beds.","Grades are recorded at the end of each term."},new int[]{0},false)
            };
            if (skill == "perspective") return new List<Exercise> {
                new Exercise("ps-01","The library move","Which stakeholder perspective is most important to add before deciding?","A town plans to move the library farther from downtown. The planning team says most survey respondents support the move.","People who rely on walking, public transport, accessible routes, or the current location may be underrepresented in a general survey.",new string[]{"How the move affects residents who rely on the current location or accessible transit.","Which architect first sketched the building.","Whether the new site has a more modern sign."},new int[]{0},false),
                new Exercise("ps-02","The quiet office","Which view should the team consider before making quiet hours mandatory?","A manager proposes mandatory quiet hours after several employees report better focus in a pilot.","Different roles and needs matter; some work requires collaboration, calls, or accommodations.",new string[]{"How the rule affects employees whose work depends on coordination or who need different arrangements.","Whether the policy uses a catchy title.","Which employee sent the first email."},new int[]{0},false),
                new Exercise("ps-03","The park redesign","What perspective is missing from the design meeting?","A parks group wants to remove a small play area to add more benches. The group’s members mostly live nearby and are adults.","Children, caregivers, and people with mobility needs may experience the space differently from the meeting group.",new string[]{"Ask children, caregivers, and people with different mobility needs how they use the space.","Ask which paint color is trending.","Ask the contractor how long the benches take to install."},new int[]{0},false),
                new Exercise("ps-04","The app redesign","Which alternative interpretation should be checked before concluding users dislike the new app?","A team sees that weekly app sessions fell after a redesign and concludes users dislike the new layout.","Reduced sessions could reflect seasonality, changed notifications, task completion becoming faster, or changes in the user base.",new string[]{"Check whether users now complete the same task in fewer sessions or whether another change affected usage.","Assume every inactive user disliked the colors.","Ask the design team whether it prefers the older version."},new int[]{0},false)
            };
            if (skill == "calibration") return new List<Exercise> {
                new Exercise("cl-01","One early result","Which statement is best calibrated to the evidence?","A pilot tested a new study routine with eight volunteers for one week. Most said they felt more focused; no attention measure or comparison group was used.","A modest statement reports the participants’ experience and avoids treating a tiny, uncontrolled pilot as proof of effectiveness.",new string[]{"The volunteers reported feeling more focused; this small pilot does not show whether the routine caused it.","The routine definitely improves focus for everyone.","The pilot proves the routine has no effect."},new int[]{0},false),
                new Exercise("cl-02","A repeated pattern","Which conclusion matches the strength of this evidence?","A store’s records show that 18 of 20 customers who used a new return form completed it correctly. The records cover one store and one month.","The observed accuracy is clear for this small sample; broader reliability remains uncertain.",new string[]{"The form worked for most observed customers at this store; more locations and time would help check reliability.","The form will work perfectly in every store.","The form is proven unusable."},new int[]{0},false),
                new Exercise("cl-03","The expert forecast","Which response expresses appropriate uncertainty?","Two specialists disagree about whether a local project will finish on time. The schedule has a small buffer and the supplier has not confirmed delivery.","The unknown supplier delivery and narrow buffer make a certain prediction unwarranted; name the key uncertainty.",new string[]{"On-time completion is possible, but supplier timing is a meaningful unresolved risk.","The project will certainly finish early.","The disagreement means no forecast can be useful."},new int[]{0},false),
                new Exercise("cl-04","Your confidence check","Which claim is most defensible from this observation?","A team tried a new meeting format twice. Both meetings ended on time, but attendance and agenda length varied.","Two observations are encouraging but too few and too variable to establish a dependable effect.",new string[]{"Both trials ended on time; more comparable meetings are needed before crediting the format.","The format always prevents overruns.","The format had no effect because the agenda varied."},new int[]{0},false)
            };
            return new List<Exercise> {
                new Exercise("q-01","Should we buy more ads?","Choose the three questions that would most change the decision.","A startup says its new planning app is a hit: 17 of 20 beta testers said they would recommend it. The team wants to spend $50,000 on advertising. No usage or paid-conversion results are included.","These questions check whether the sample represents target users, whether stated enthusiasm becomes actual use or payment, and whether the team can test the investment at lower cost.",new string[]{"How were the 20 beta testers recruited, and do they resemble the intended customers?","How many testers returned to use the app, and how many became paying customers?","What result would justify the ad spend, and can a smaller campaign test that first?","What color should the next app icon use?","Which founder first suggested the idea?"},new int[]{0,1,2},true),
                new Exercise("q-02","A new study is shared","Choose the three questions that would most change how much you trust the claim.","A social post says a supplement improved focus by 30% in a new study. It links to a short press release but gives no study design, participant details, or comparison group.","You need the outcome definition and calculation, study design, and access to the methods and funding context before judging the causal claim.",new string[]{"What exactly was measured, and how was the 30% calculated?","Was there a comparison group, and were participants assigned fairly?","Who funded the study, and can we inspect the full methods and results?","Is the social post written in an exciting tone?","How many likes does the post have?"},new int[]{0,1,2},true),
                new Exercise("q-03","A school wants a new tool","Choose the three questions that would most affect a purchase decision.","A vendor says its reading app improves student engagement. The demo shows colorful screens and a quote from one teacher. The school has not seen an independent evaluation or pricing details.","The claim needs a measurable definition and baseline, evidence that transfers to this school, and a practical view of costs, data, and a low-risk pilot.",new string[]{"How is engagement defined and measured, and compared with what baseline?","What independent results exist for students similar to ours?","What are the full costs, data practices, and conditions for a small pilot?","Can the app be given a more playful name?","Which company designed the logo?"},new int[]{0,1,2},true),
                new Exercise("q-04","A team proposes automation","Choose the three questions that would most change whether to automate this workflow.","A team wants to automate invoice review. A demo handled 9 of 10 sample invoices correctly. The sample was selected by the team and did not include disputed or unusual invoices.","The sample may not represent the real workload. Error consequences and escalation rules matter, and a monitored pilot should compare meaningful outcomes.",new string[]{"How representative were the 10 examples of real invoices, including edge cases?","What is the cost of an error, and who reviews uncertain or disputed cases?","How will we compare time, accuracy, and error cost in a monitored pilot?","Can the demo use a different background color?","Which team member presented the demo?"},new int[]{0,1,2},true)
            };
        }
    }

    public static class Theme
    {
        public static readonly Brush Bg = B(11,13,16), Panel = B(20,23,26), Panel2 = B(28,34,39), Line = B(48,60,66);
        public static readonly Brush Text = B(242,245,244), Muted = B(174,187,190), Subtle = B(125,144,149), Teal = B(15,118,110), Blue = B(95,151,190);
        public static readonly LinearGradientBrush Canvas = new LinearGradientBrush();
        static Theme()
        {
            Canvas.StartPoint=new Point(0,0); Canvas.EndPoint=new Point(1,1);
            Canvas.GradientStops.Add(new GradientStop(Color.FromRgb(11,13,16),0));
            Canvas.GradientStops.Add(new GradientStop(Color.FromRgb(13,32,39),0.58));
            Canvas.GradientStops.Add(new GradientStop(Color.FromRgb(14,38,43),1));
        }
        public static SolidColorBrush B(byte r, byte g, byte b) { return new SolidColorBrush(Color.FromRgb(r,g,b)); }
        static void Set(Brush brush, byte r, byte g, byte b) { var solid=brush as SolidColorBrush; if(solid!=null)solid.Color=Color.FromRgb(r,g,b); }
        static void SetCanvas(Color a,Color b,Color c){Canvas.GradientStops[0].Color=a;Canvas.GradientStops[1].Color=b;Canvas.GradientStops[2].Color=c;}
        public static void SetLightMode(bool light)
        {
            if(light){Set(Bg,244,246,243);Set(Panel,250,252,251);Set(Panel2,232,239,237);Set(Line,202,215,213);Set(Text,31,42,45);Set(Muted,80,98,103);Set(Subtle,111,130,135);Set(Teal,15,118,110);Set(Blue,63,119,158);SetCanvas(Color.FromRgb(246,247,244),Color.FromRgb(231,240,238),Color.FromRgb(231,239,247));}
            else{Set(Bg,11,13,16);Set(Panel,20,23,26);Set(Panel2,28,34,39);Set(Line,48,60,66);Set(Text,242,245,244);Set(Muted,174,187,190);Set(Subtle,125,144,149);Set(Teal,15,118,110);Set(Blue,95,151,190);SetCanvas(Color.FromRgb(11,13,16),Color.FromRgb(13,32,39),Color.FromRgb(14,38,43));}
        }
        public static TextBlock T(string text, double size, Brush color, bool bold=false)
        { return new TextBlock { Text=text, FontFamily=new FontFamily("Segoe UI"), FontSize=size, Foreground=color, FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal, TextWrapping=TextWrapping.Wrap }; }
        public static Border Card(UIElement child, Thickness? margin=null)
        { return new Border { Background=Panel, BorderBrush=Line, BorderThickness=new Thickness(1), CornerRadius=new CornerRadius(10), Padding=new Thickness(18), Margin=margin ?? new Thickness(0), Child=child }; }
        public static Button Button(string text, bool primary=true)
        {
            var b=new Button { Content=text, Padding=new Thickness(15,10,15,10), BorderThickness=new Thickness(1), BorderBrush=primary?Teal:Line, Background=primary?Teal:Panel2, Foreground=primary?Bg:Text, FontWeight=FontWeights.SemiBold, FontSize=12, Cursor=System.Windows.Input.Cursors.Hand };
            return b;
        }
    }

    public static class Services
    {
        public static UserState State = Load();
        static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MindGym");
        static readonly string StatePath = Path.Combine(Folder,"progress.json");
        static readonly JavaScriptSerializer Json = new JavaScriptSerializer();
        static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(90) };
        public static string Today { get { return DateTime.Now.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture); } }

        static UserState Load()
        {
            try { var path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MindGym","progress.json"); if(File.Exists(path)) return Normalize(JsonDeserialize(File.ReadAllText(path,Encoding.UTF8))); }
            catch { }
            return new UserState();
        }
        static UserState JsonDeserialize(string text) { return new JavaScriptSerializer().Deserialize<UserState>(text); }
        static UserState Normalize(UserState s)
        {
            if(s==null)s=new UserState(); if(s.Skills==null)s.Skills=new Dictionary<string,SkillRecord>(); if(s.DailyXp==null)s.DailyXp=new Dictionary<string,int>(); if(s.Settings==null)s.Settings=new AppSettings();
            foreach(string id in Bank.SkillIds){if(!s.Skills.ContainsKey(id)||s.Skills[id]==null)s.Skills[id]=new SkillRecord();if(s.Skills[id].Attempts==null)s.Skills[id].Attempts=new List<AttemptRecord>();}
            if(String.IsNullOrWhiteSpace(s.Settings.BaseUrl))s.Settings.BaseUrl="http://127.0.0.1:1234/v1"; return s;
        }
        public static void Save()
        {
            string tempPath = StatePath + ".tmp";
            try
            {
                Directory.CreateDirectory(Folder);
                File.WriteAllText(tempPath, Json.Serialize(State), Encoding.UTF8);
                if (File.Exists(StatePath)) File.Replace(tempPath, StatePath, null);
                else File.Move(tempPath, StatePath);
            }
            catch(Exception ex)
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                MessageBox.Show("Could not save progress on this device.\n"+ex.Message,"Mind Gym",MessageBoxButton.OK,MessageBoxImage.Warning);
            }
        }
        public static string Root(string baseUrl)
        {
            Uri uri; if(!Uri.TryCreate((baseUrl??"").Trim(),UriKind.Absolute,out uri)||uri.Scheme!="http"||!uri.IsLoopback)throw new InvalidOperationException("For privacy, connect only to an HTTP model server on this laptop (localhost or 127.0.0.1).");
            string root=uri.ToString().TrimEnd('/'); if(root.EndsWith("/v1",StringComparison.OrdinalIgnoreCase))root=root.Substring(0,root.Length-3); return root;
        }
        public static async Task<List<string>> Models(string baseUrl)
        {
            string root=Root(baseUrl); string json=await Client.GetStringAsync(root+"/v1/models"); var obj=Json.Deserialize<Dictionary<string,object>>(json); var list=new List<string>(); object data;
            if(obj.TryGetValue("data",out data)){var items=data as IEnumerable; if(items!=null)foreach(object item in items){var d=item as Dictionary<string,object>;if(d!=null&&d.ContainsKey("id"))list.Add(Convert.ToString(d["id"]));}}
            return list;
        }
        public static async Task<string> Coach(string baseUrl,string model,string skill,string context,string attempt)
        {
            if(String.IsNullOrWhiteSpace(model))throw new InvalidOperationException("Choose a model loaded in LM Studio first.");
            string root=Root(baseUrl); string system="You are a concise coach inside a mental-skills practice app. The learner has already submitted an attempt. Use only the supplied exercise facts. Do not grade, score, praise generically, add outside facts, or give the answer. Ask exactly one specific Socratic question that helps the learner inspect their own reasoning. Use at most 30 words and refer to a detail from the exercise or attempt. Output only the question.";
            string input="Skill: "+skill+"\nExercise context:\n"+context+"\nLearner attempt:\n"+attempt+"\nAsk one short question.";
            var body=new Dictionary<string,object>{{"model",model},{"input",input},{"system_prompt",system},{"reasoning","off"},{"temperature",0.2},{"max_output_tokens",120},{"store",false}};
            string request=Json.Serialize(body); var response=await Client.PostAsync(root+"/api/v1/chat",new StringContent(request,Encoding.UTF8,"application/json")); string raw=await response.Content.ReadAsStringAsync(); if(!response.IsSuccessStatusCode)throw new InvalidOperationException("LM Studio returned "+(int)response.StatusCode+". "+raw);
            var result=Json.Deserialize<Dictionary<string,object>>(raw); var output=result.ContainsKey("output")?result["output"] as IEnumerable:null; var parts=new List<string>(); if(output!=null)foreach(object item in output){var d=item as Dictionary<string,object>;if(d!=null&&d.ContainsKey("type")&&Convert.ToString(d["type"])=="message"&&d.ContainsKey("content"))parts.Add(Convert.ToString(d["content"]));}
            string text=Regex.Replace(String.Join(" ",parts.ToArray()),"<think>.*?</think>","",RegexOptions.Singleline).Trim(); if(!GoodCoach(text,context+" "+attempt))throw new InvalidOperationException("The local coach reply did not meet the short, specific coaching rules. Use the reviewed explanation instead."); return text;
        }
        static bool GoodCoach(string text,string source)
        {
            if(String.IsNullOrWhiteSpace(text)||Regex.Matches(text,@"\b[\w']+\b").Count>30||!text.EndsWith("?")||text.Count(c=>c=='?')!=1)return false;
            if(Regex.IsMatch(text,@"\b(correct answer|answer is|you are (right|wrong)|the best choice)\b",RegexOptions.IgnoreCase))return false;
            var stop=new HashSet<string>(new string[]{"what","when","where","which","would","could","should","does","your","have","from","that","this","with","about","into","than","then","them","they","their","there","here","were","been","being","because","while","rather","just","more","some","only","show","make","made","part","think","look","consider","claim","evidence","support","reason","reasoning"});
            var src=new HashSet<string>(Regex.Matches(source.ToLowerInvariant(),@"[a-z]{4,}").Cast<Match>().Select(m=>m.Value).Where(w=>!stop.Contains(w)));
            return Regex.Matches(text.ToLowerInvariant(),@"[a-z]{4,}").Cast<Match>().Select(m=>m.Value).Any(w=>src.Contains(w)&&!stop.Contains(w));
        }
    }

    public class Program
    {
        [STAThread] public static void Main()
        { try{var app=new Application(); app.ShutdownMode=ShutdownMode.OnMainWindowClose; app.Run(new MainWindow());}catch(Exception ex){try{string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MindGym");Directory.CreateDirectory(folder);File.WriteAllText(Path.Combine(folder,"startup-error.txt"),ex.ToString());}catch{}MessageBox.Show("Mind Gym could not start. Details were saved under %LOCALAPPDATA%\\MindGym\\startup-error.txt.\n\n"+ex.Message,"Mind Gym",MessageBoxButton.OK,MessageBoxImage.Error);} }
    }

    public class MainWindow : Window
    {
        TextBlock coachStatus,skillsCaption,skillXpLabel,skillXpValue;
        ProgressBar skillXpBar;
        Button darkModeButton,profileButton,progressButton,coachButton,sidebarToggle;
        ColumnDefinition sidebarColumn;
        StackPanel sidePanel,sideBrand,brandCopy;
        bool sidebarCollapsed;
        readonly Dictionary<string,Button> navButtons=new Dictionary<string,Button>();
        string activePage="welcome";
        string selectedSkill="evidence";
        string coachReturnPage="welcome";
        ContentControl pageHost;
        public MainWindow()
        {
            Theme.SetLightMode(Services.State.Settings.LightTheme);
            sidebarCollapsed=Services.State.Settings.SidebarCollapsed;
            Title="Mind Gym"; Width=1120; Height=860; MinWidth=860; MinHeight=650; WindowStartupLocation=WindowStartupLocation.CenterScreen; Background=Theme.Canvas; Foreground=Theme.Text;
            var root=new Grid{Background=Theme.Canvas};sidebarColumn=new ColumnDefinition{Width=new GridLength(sidebarCollapsed?72:218)};root.ColumnDefinitions.Add(sidebarColumn);root.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});root.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});root.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});
            sidePanel=new StackPanel{Margin=new Thickness(sidebarCollapsed?8:16,22,sidebarCollapsed?8:14,20)};sideBrand=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(2,2,0,27)};sideBrand.Children.Add(new Border{Width=32,Height=32,Background=Theme.Teal,Child=new TextBlock{Text="M",FontFamily=new FontFamily("Georgia"),FontSize=19,FontWeight=FontWeights.Bold,Foreground=Theme.Bg,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}});brandCopy=new StackPanel{Margin=new Thickness(10,0,0,0),VerticalAlignment=VerticalAlignment.Center};brandCopy.Children.Add(Theme.T("mindgym",17,Theme.Text,true));brandCopy.Children.Add(Theme.T("THINKING PRACTICE",8,Theme.Muted,true));sideBrand.Children.Add(brandCopy);sidePanel.Children.Add(sideBrand);skillsCaption=Theme.T("TRAINABLE SKILLS",9,Theme.Subtle,true);sidePanel.Children.Add(skillsCaption);
            foreach(string skillId in Bank.SkillIds) sidePanel.Children.Add(NavButton(skillId,Bank.SkillIcon(skillId)+"    "+Bank.SkillName(skillId),()=>ShowSkill(skillId)));
            ApplySidebarState();
            var side=new Border{Background=Theme.Panel,BorderBrush=Theme.Line,BorderThickness=new Thickness(0,0,1,0),Child=sidePanel};Grid.SetColumn(side,0);Grid.SetRowSpan(side,2);root.Children.Add(side);
            var header=new Border{Background=Theme.Canvas,BorderBrush=Theme.Line,BorderThickness=new Thickness(0,0,0,1),Padding=new Thickness(26,12,28,12)};
            var hgrid=new Grid();hgrid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});hgrid.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});var leftHeader=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};sidebarToggle=Theme.Button("☰",false);sidebarToggle.Width=36;sidebarToggle.Height=34;sidebarToggle.Padding=new Thickness(0);sidebarToggle.ToolTip=sidebarCollapsed?"Expand skills sidebar":"Collapse skills sidebar";sidebarToggle.Click+=ToggleSidebar;leftHeader.Children.Add(sidebarToggle);var date=Theme.T(DateTime.Now.ToString("dddd, d MMMM",CultureInfo.InvariantCulture).ToUpperInvariant(),10,Theme.Muted,true);date.VerticalAlignment=VerticalAlignment.Center;date.Margin=new Thickness(10,0,0,0);leftHeader.Children.Add(date);var xpPanel=new StackPanel{Width=170,Margin=new Thickness(16,0,0,0),VerticalAlignment=VerticalAlignment.Center};var xpHead=new Grid();xpHead.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});xpHead.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});skillXpLabel=Theme.T("EVIDENCE EVALUATION",9,Theme.Muted,true);skillXpLabel.TextTrimming=TextTrimming.CharacterEllipsis;skillXpValue=Theme.T("0 / 40 XP",9,Theme.Text,true);Grid.SetColumn(skillXpValue,1);xpHead.Children.Add(skillXpLabel);xpHead.Children.Add(skillXpValue);skillXpBar=new ProgressBar{Minimum=0,Maximum=40,Value=0,Height=5,Margin=new Thickness(0,5,0,0),Background=Theme.Panel2,BorderThickness=new Thickness(0)};xpPanel.Children.Add(xpHead);xpPanel.Children.Add(skillXpBar);xpPanel.ToolTip="Practice XP for the selected mental skill; up to 40 XP across four fresh reps.";leftHeader.Children.Add(xpPanel);hgrid.Children.Add(leftHeader);
            var actions=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};coachStatus=Theme.T("●  Local coach ready",9,Theme.Muted);coachStatus.VerticalAlignment=VerticalAlignment.Center;coachStatus.Margin=new Thickness(0,0,12,0);actions.Children.Add(coachStatus);progressButton=Theme.Button("↗",false);progressButton.ToolTip="Training progress";progressButton.Width=36;progressButton.Click+=(s,e)=>ShowProgress();actions.Children.Add(progressButton);profileButton=Theme.Button("T",false);profileButton.ToolTip="Your profile";profileButton.Width=36;profileButton.Margin=new Thickness(6,0,0,0);profileButton.Click+=(s,e)=>ShowProfile();actions.Children.Add(profileButton);coachButton=Theme.Button("Local AI",false);coachButton.ToolTip="Local AI coach settings and model";coachButton.Width=82;coachButton.Margin=new Thickness(6,0,0,0);coachButton.Click+=(s,e)=>OpenSettings();actions.Children.Add(coachButton);darkModeButton=Theme.Button(Services.State.Settings.LightTheme?"☾":"☼",false);darkModeButton.ToolTip=Services.State.Settings.LightTheme?"Switch to dark mode":"Switch to light mode";darkModeButton.Width=36;darkModeButton.Margin=new Thickness(6,0,0,0);darkModeButton.Click+=ToggleTheme;actions.Children.Add(darkModeButton);Grid.SetColumn(actions,1);hgrid.Children.Add(actions);header.Child=hgrid;Grid.SetColumn(header,1);Grid.SetRow(header,0);root.Children.Add(header);
            pageHost=new ContentControl{Content=WelcomePage(),Background=Theme.Canvas};Grid.SetColumn(pageHost,1);Grid.SetRow(pageHost,1);root.Children.Add(pageHost);Content=root;SetNav("welcome");UpdateXpMeter();Loaded+=async(s,e)=>await AutoConnect();
        }
        Button NavButton(string key,string label,Action action)
        {
            var b=new Button{Content=sidebarCollapsed?Bank.SkillIcon(key):label,HorizontalContentAlignment=sidebarCollapsed?HorizontalAlignment.Center:HorizontalAlignment.Left,Padding=sidebarCollapsed?new Thickness(4,10,4,10):new Thickness(9,10,6,10),Margin=new Thickness(0,3,0,3),Width=sidebarCollapsed?50:Double.NaN,Background=Theme.Panel,Foreground=Theme.Muted,BorderBrush=Theme.Panel,BorderThickness=new Thickness(2,0,0,0),FontSize=11,Cursor=System.Windows.Input.Cursors.Hand,ToolTip=Bank.SkillName(key)};b.Click+=(s,e)=>action();navButtons[key]=b;return b;
        }
        void ToggleSidebar(object sender,RoutedEventArgs e)
        {
            sidebarCollapsed=!sidebarCollapsed;Services.State.Settings.SidebarCollapsed=sidebarCollapsed;Services.Save();ApplySidebarState();
        }
        void ApplySidebarState()
        {
            sidebarColumn.Width=new GridLength(sidebarCollapsed?72:218);sidePanel.Margin=new Thickness(sidebarCollapsed?8:16,22,sidebarCollapsed?8:14,20);brandCopy.Visibility=sidebarCollapsed?Visibility.Collapsed:Visibility.Visible;skillsCaption.Visibility=sidebarCollapsed?Visibility.Collapsed:Visibility.Visible;sideBrand.HorizontalAlignment=sidebarCollapsed?HorizontalAlignment.Center:HorizontalAlignment.Left;if(sidebarToggle!=null)sidebarToggle.ToolTip=sidebarCollapsed?"Expand skills sidebar":"Collapse skills sidebar";
            foreach(var item in navButtons){Button b=item.Value;b.Content=sidebarCollapsed?Bank.SkillIcon(item.Key):Bank.SkillIcon(item.Key)+"    "+Bank.SkillName(item.Key);b.HorizontalContentAlignment=sidebarCollapsed?HorizontalAlignment.Center:HorizontalAlignment.Left;b.Padding=sidebarCollapsed?new Thickness(4,10,4,10):new Thickness(9,10,6,10);b.Width=sidebarCollapsed?50:Double.NaN;}
        }
        void SetNav(string key){activePage=key;foreach(var x in navButtons){bool active=x.Key==key;x.Value.Background=active?Theme.Panel2:Theme.Panel;x.Value.Foreground=active?Theme.Text:Theme.Muted;x.Value.BorderBrush=active?Bank.SkillColor(key):Theme.Panel;}}
        void ShowWelcome(){SetNav("welcome");pageHost.Content=WelcomePage();}
        void ShowSkill(string id){selectedSkill=id;UpdateXpMeter();SetNav(id);pageHost.Content=SkillPage(id);}
        void UpdateXpMeter(){var rec=Services.State.Skills[selectedSkill];skillXpLabel.Text=Bank.SkillName(selectedSkill).ToUpperInvariant();skillXpValue.Text=rec.Xp+" / 40 XP";skillXpBar.Value=Math.Min(rec.Xp,40);skillXpBar.Foreground=Bank.SkillColor(selectedSkill);}
        void ShowProgress(){SetNav("progress");pageHost.Content=ProgressPage();}
        void OpenSettings(){coachReturnPage=activePage;SetNav("coach");pageHost.Content=new LocalCoachPage(()=>ReturnToPage(coachReturnPage),UpdateCoachStatus);}
        void ReturnToPage(string key){if(Bank.SkillIds.Contains(key))ShowSkill(key);else if(key=="profile")ShowProfile();else if(key=="progress")ShowProgress();else ShowWelcome();}
        void UpdateCoachStatus(){if(String.IsNullOrWhiteSpace(Services.State.Settings.ModelId))SetStatus("● Local coach offline",false);else SetStatus("● Coach ready · "+Services.State.Settings.ModelId,true);}
        void ShowProfile(){SetNav("profile");pageHost.Content=ProfilePage();}
        void ToggleTheme(object sender,RoutedEventArgs e){Services.State.Settings.LightTheme=!Services.State.Settings.LightTheme;Services.Save();Theme.SetLightMode(Services.State.Settings.LightTheme);darkModeButton.Content=Services.State.Settings.LightTheme?"☾":"☼";darkModeButton.ToolTip=Services.State.Settings.LightTheme?"Switch to dark mode":"Switch to light mode";SetNav(activePage);}
        UIElement WelcomePage()
        {
            var p=new StackPanel{Margin=new Thickness(42,38,42,40)};p.Children.Add(Theme.T("YOUR PRACTICE SPACE",10,Theme.Teal,true));var title=Theme.T(Services.State.Skills.Values.Sum(x=>x.Attempts.Count)>0?"Welcome back.":"Welcome to Mind Gym.",40,Theme.Text,true);title.FontFamily=new FontFamily("Georgia");title.Margin=new Thickness(0,12,0,8);p.Children.Add(title);p.Children.Add(Theme.T("A place to practice the thinking moves you want to keep for yourself.",15,Theme.Muted));
            var feature=new StackPanel{Margin=new Thickness(0,30,0,0)};feature.Children.Add(Theme.T("YOUR FIRST SESSION",10,Theme.Teal,true));var ft=Theme.T("Start with one clear question.",25,Theme.Text,true);ft.FontFamily=new FontFamily("Georgia");ft.Margin=new Thickness(0,9,0,7);feature.Children.Add(ft);feature.Children.Add(Theme.T("Read a short scenario, choose your answer, then review the reasoning. The local coach is optional and only speaks after you commit.",13,Theme.Muted));var start=Theme.Button("Start a thinking rep  →",true);start.HorizontalAlignment=HorizontalAlignment.Left;start.Margin=new Thickness(0,20,0,0);start.Click+=(s,e)=>{var id=Bank.SkillIds.OrderBy(x=>Services.State.Skills[x].Attempts.Count).First();var list=Bank.For(id);var ex=list.FirstOrDefault(z=>!Services.State.Skills[id].Attempts.Any(a=>a.Id==z.Id))??list[0];ShowSkill(id);OpenExercise(id,ex);};feature.Children.Add(start);var hero=Theme.Card(feature,new Thickness(0,25,0,0));hero.Padding=new Thickness(24);hero.BorderBrush=Theme.Teal;p.Children.Add(hero);
            var steps=new UniformGrid{Columns=3,Margin=new Thickness(0,22,0,0)};steps.Children.Add(WelcomeStep("01","Choose a skill","Train one of six thinking skills."));steps.Children.Add(WelcomeStep("02","Think first","Your first answer is always yours."));steps.Children.Add(WelcomeStep("03","Review the rep","Use feedback to inspect your reasoning."));p.Children.Add(steps);p.Children.Add(Theme.T("PROGRESS IS PRACTICE DATA, NOT A MEASURE OF YOUR INTELLIGENCE.",9,Theme.Subtle,true));var disclaimer=p.Children[p.Children.Count-1] as TextBlock;disclaimer.Margin=new Thickness(1,20,0,0);return new ScrollViewer{Content=p,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Background=Theme.Canvas};
        }
        UIElement WelcomeStep(string n,string heading,string detail)
        {var s=new StackPanel();s.Children.Add(Theme.T(n,12,Theme.Teal,true));var h=Theme.T(heading,14,Theme.Text,true);h.Margin=new Thickness(0,8,0,4);s.Children.Add(h);s.Children.Add(Theme.T(detail,11,Theme.Muted));return Theme.Card(s,new Thickness(0,0,8,0));}
        UIElement ProgressPage()
        {
            var p=new StackPanel{Margin=new Thickness(36,30,36,36)};p.Children.Add(Theme.T("YOUR TRAINING RECORD",10,Theme.Teal,true));var title=Theme.T("Progress, by skill.",32,Theme.Text,true);title.FontFamily=new FontFamily("Georgia");title.Margin=new Thickness(0,8,0,6);p.Children.Add(title);p.Children.Add(Theme.T("A record of reps completed here. It describes app practice, not general cognitive ability.",12,Theme.Muted));var overview=new UniformGrid{Columns=2,Margin=new Thickness(0,24,0,20)};foreach(string id in Bank.SkillIds)overview.Children.Add(SkillCard(id));p.Children.Add(overview);p.Children.Add(Theme.T("RECENT REPS",10,Theme.Teal,true));var history=new StackPanel{Margin=new Thickness(0,10,0,0)};var rows=Services.State.Skills.SelectMany(pair=>pair.Value.Attempts.Select(a=>new{Skill=pair.Key,Attempt=a})).OrderByDescending(x=>x.Attempt.Date).ToList();if(rows.Count==0)history.Children.Add(Theme.Card(Theme.T("No reps recorded yet. Start with a short session and your work will appear here.",12,Theme.Muted)));else foreach(var row in rows.Take(12)){var ex=Bank.For(row.Skill).FirstOrDefault(x=>x.Id==row.Attempt.Id);var line=new Grid{Margin=new Thickness(0,0,0,6)};line.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});line.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});var label=new StackPanel();label.Children.Add(Theme.T(ex==null?row.Attempt.Id:ex.Title,13,Theme.Text,true));label.Children.Add(Theme.T(Bank.SkillName(row.Skill)+"  ·  "+row.Attempt.Date,10,Theme.Muted));line.Children.Add(label);var score=Theme.T(Math.Round(row.Attempt.Score*100)+"%",12,Bank.SkillColor(row.Skill),true);Grid.SetColumn(score,1);line.Children.Add(score);history.Children.Add(Theme.Card(line,new Thickness(0,0,0,6)));}p.Children.Add(history);return new ScrollViewer{Content=p,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Background=Theme.Canvas};
        }
        UIElement SkillPage(string id)
        {
            var record=Services.State.Skills[id];var exercises=Bank.For(id);var next=exercises.FirstOrDefault(x=>!record.Attempts.Any(a=>a.Id==x.Id))??exercises[0];var level=Level(id);int remaining=Math.Max(0,4-record.Attempts.Count);
            var p=new StackPanel{Margin=new Thickness(36,30,36,40)};p.Children.Add(Theme.T("SKILL GROUP  /  "+(Array.IndexOf(Bank.SkillIds,id)+1).ToString("00")+" OF 06",10,Bank.SkillColor(id),true));var title=Theme.T(Bank.SkillName(id),34,Theme.Text,true);title.FontFamily=new FontFamily("Georgia");title.Margin=new Thickness(0,9,0,6);p.Children.Add(title);p.Children.Add(Theme.T(Bank.SkillDescription(id),14,Theme.Muted));
            var snapshot=new StackPanel();var levelLine=new Grid();levelLine.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});levelLine.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});levelLine.Children.Add(Theme.T("LEVEL "+level.Item1+"  /  "+level.Item2.ToUpperInvariant(),11,Bank.SkillColor(id),true));var xp=Theme.T(record.Xp+" XP",11,Theme.Text,true);Grid.SetColumn(xp,1);levelLine.Children.Add(xp);snapshot.Children.Add(levelLine);var bar=new ProgressBar{Height=6,Margin=new Thickness(0,12,0,6),Minimum=0,Maximum=4,Value=Math.Min(4,record.Attempts.Count),Foreground=Bank.SkillColor(id),Background=Theme.Line};snapshot.Children.Add(bar);snapshot.Children.Add(Theme.T(record.Attempts.Count+" of 4 first-time reps completed · "+(remaining==0?"track reviewed":""+remaining+" fresh reps to next level"),10,Theme.Muted));var snap=Theme.Card(snapshot,new Thickness(0,20,0,0));p.Children.Add(snap);
            p.Children.Add(Theme.T("NEXT REP",10,Theme.Teal,true));var focus=new Grid{Margin=new Thickness(0,9,0,0)};focus.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});focus.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});var info=new StackPanel();var nextTitle=Theme.T(next.Title,19,Theme.Text,true);info.Children.Add(nextTitle);info.Children.Add(Theme.T("A short challenge for "+Bank.SkillName(id).ToLowerInvariant()+".",11,Theme.Muted));focus.Children.Add(info);var start=Theme.Button("Start rep  →",true);start.VerticalAlignment=VerticalAlignment.Center;start.Click+=(s,e)=>OpenExercise(id,next);Grid.SetColumn(start,1);focus.Children.Add(start);p.Children.Add(Theme.Card(focus,new Thickness(0,8,0,22)));
            p.Children.Add(Theme.T("CHALLENGE SET",10,Theme.Teal,true));var set=new StackPanel{Margin=new Thickness(0,9,0,0)};for(int i=0;i<exercises.Count;i++){var ex=exercises[i];int ix=i;var row=new Grid{Margin=new Thickness(0,0,0,6)};row.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});row.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});row.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});row.Children.Add(Theme.T((i+1).ToString("00"),11,Bank.SkillColor(id),true));var exTitle=Theme.T(ex.Title,12,Theme.Text,true);exTitle.Margin=new Thickness(13,0,0,0);Grid.SetColumn(exTitle,1);row.Children.Add(exTitle);bool done=record.Attempts.Any(a=>a.Id==ex.Id);var play=Theme.Button(done?"Replay":"Start",false);play.Click+=(s,e)=>OpenExercise(id,ex);Grid.SetColumn(play,2);row.Children.Add(play);set.Children.Add(Theme.Card(row,new Thickness(0,0,0,4)));}p.Children.Add(set);p.Children.Add(Theme.T("You make and lock in the answer first. Scoring uses the reviewed key; the local coach is optional feedback after your attempt.",10,Theme.Subtle));var note=p.Children[p.Children.Count-1] as TextBlock;note.Margin=new Thickness(0,18,0,0);return new ScrollViewer{Content=p,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Background=Theme.Canvas};
        }
        UIElement ProfilePage()
        {
            int totalXp=Services.State.Skills.Values.Sum(x=>x.Xp);int totalReps=Services.State.Skills.Values.Sum(x=>x.Attempts.Count);int highMisses=Services.State.Skills.Values.SelectMany(x=>x.Attempts).Count(x=>String.Equals(x.Confidence,"High",StringComparison.OrdinalIgnoreCase)&&x.Score<1);var p=new StackPanel{Margin=new Thickness(36,30,36,36)};p.Children.Add(Theme.T("LOCAL PROFILE",10,Theme.Teal,true));var title=Theme.T("Your practice record.",32,Theme.Text,true);title.FontFamily=new FontFamily("Georgia");title.Margin=new Thickness(0,8,0,6);p.Children.Add(title);p.Children.Add(Theme.T("This profile stays on this laptop. It tracks practice in Mind Gym, not a general measure of your mind.",12,Theme.Muted));var stats=new UniformGrid{Columns=3,Margin=new Thickness(0,22,0,22)};stats.Children.Add(ProfileMetric(totalReps.ToString(),"fresh reps"));stats.Children.Add(ProfileMetric(totalXp.ToString(),"practice XP"));stats.Children.Add(ProfileMetric(highMisses.ToString(),"high-confidence misses"));p.Children.Add(stats);p.Children.Add(Theme.T("SKILL RECORD",10,Theme.Teal,true));foreach(string id in Bank.SkillIds){var r=Services.State.Skills[id];var line=new Grid{Margin=new Thickness(0,7,0,0)};line.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});line.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});line.Children.Add(Theme.T(Bank.SkillName(id),12,Theme.Text,true));var value=Theme.T(r.Attempts.Count+" / 4 reps    ·    "+r.Xp+" XP",10,Theme.Muted);Grid.SetColumn(value,1);line.Children.Add(value);p.Children.Add(Theme.Card(line));}p.Children.Add(Theme.T("Scores are recorded before the coach responds, so first-attempt accuracy reflects your unaided answer.",10,Theme.Subtle));var note=p.Children[p.Children.Count-1] as TextBlock;note.Margin=new Thickness(0,18,0,0);return new ScrollViewer{Content=p,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Background=Theme.Canvas};
        }
        UIElement ProfileMetric(string value,string label){var s=new StackPanel();s.Children.Add(Theme.T(value,23,Theme.Text,true));var t=Theme.T(label.ToUpperInvariant(),9,Theme.Muted,true);t.Margin=new Thickness(0,5,0,0);s.Children.Add(t);return Theme.Card(s,new Thickness(0,0,8,0));}
        async Task AutoConnect(){try{var models=await Services.Models(Services.State.Settings.BaseUrl);if(models.Count>0){if(String.IsNullOrWhiteSpace(Services.State.Settings.ModelId)||!models.Contains(Services.State.Settings.ModelId)){Services.State.Settings.ModelId=models.FirstOrDefault(x=>x.IndexOf("mistral",StringComparison.OrdinalIgnoreCase)>=0&&x.IndexOf("24b",StringComparison.OrdinalIgnoreCase)>=0)??models[0];Services.Save();}SetStatus("● Coach ready · "+Services.State.Settings.ModelId,true);}}catch{SetStatus("● Local coach offline",false);}}
        void SetStatus(string text,bool online){coachStatus.Text=text;coachStatus.Foreground=online?Theme.Teal:Theme.Muted;}
        UIElement SkillCard(string id)
        {
            var rec=Services.State.Skills[id];var level=Level(id);double accuracy=rec.Attempts.Count==0?0:rec.Attempts.Average(a=>a.Score)*100;
            var stack=new StackPanel();var top=new Grid();top.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});top.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});top.Children.Add(Theme.T("0"+(Array.IndexOf(Bank.SkillIds,id)+1),12,Bank.SkillColor(id),true));var chip=Theme.T("LEVEL "+level.Item1+"  /  "+level.Item2.ToUpperInvariant(),9,Theme.Muted);chip.VerticalAlignment=VerticalAlignment.Center;Grid.SetColumn(chip,1);top.Children.Add(chip);stack.Children.Add(top);
            var name=Theme.T(Bank.SkillName(id),16,Theme.Text,true);name.Margin=new Thickness(0,13,0,4);stack.Children.Add(name);var desc=Theme.T(Bank.SkillDescription(id),11,Theme.Muted);desc.MinHeight=32;stack.Children.Add(desc);
            var xp=new Grid{Margin=new Thickness(0,12,0,5)};xp.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});xp.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});xp.Children.Add(Theme.T("PRACTICE XP",9,Theme.Muted));var xpt=Theme.T(rec.Xp+" XP",10,Theme.Text,true);Grid.SetColumn(xpt,1);xp.Children.Add(xpt);stack.Children.Add(xp);
            int remaining=Math.Max(0,4-rec.Attempts.Count);var prog=new ProgressBar{Height=4,Margin=new Thickness(0,0,0,4),Minimum=0,Maximum=4,Value=Math.Min(rec.Attempts.Count,4),Foreground=Bank.SkillColor(id),Background=Theme.Line};stack.Children.Add(prog);stack.Children.Add(Theme.T(rec.Attempts.Count+" / 4 fresh reps · "+(remaining==0?"track complete":"next level in "+remaining),9,Theme.Muted));
            var station=Theme.Button("Open station  →",false);station.HorizontalAlignment=HorizontalAlignment.Left;station.Margin=new Thickness(0,11,0,0);station.Click+=(s,e)=>{var list=Bank.For(id);var next=list.FirstOrDefault(x=>!rec.Attempts.Any(a=>a.Id==x.Id))??list[0];OpenExercise(id,next);};stack.Children.Add(station);
            var border=Theme.Card(stack,new Thickness(0,0,8,8));border.Padding=new Thickness(18,16,18,16);return border;
        }
        void OpenExercise(string id,Exercise exercise){selectedSkill=id;UpdateXpMeter();pageHost.Content=new ExerciseWindow(id,exercise,()=>ShowSkill(id),UpdateXpMeter);}
        Tuple<int,string> Level(string id){var a=Services.State.Skills[id].Attempts;double acc=a.Count==0?0:a.Average(x=>x.Score);if(a.Count>=4&&acc>=.75)return Tuple.Create(3,"Practitioner");if(a.Count>=2&&acc>=.5)return Tuple.Create(2,"Builder");return Tuple.Create(1,"Starter");}
    }

    public class ExerciseWindow : UserControl
    {
        readonly string skill;readonly Exercise exercise;readonly List<Control> options=new List<Control>();readonly StackPanel result;readonly StackPanel coach;readonly Button submit,ask,next;readonly List<int> selected=new List<int>();readonly Action exit,xpUpdated;string confidence="";bool locked=false;
        public ExerciseWindow(string skill,Exercise ex,Action exitAction,Action xpUpdatedAction)
        {
            this.skill=skill;exercise=ex;exit=exitAction;xpUpdated=xpUpdatedAction;Background=Theme.Canvas;Foreground=Theme.Text;
            var body=new StackPanel{Margin=new Thickness(36,24,36,32)};var back=Theme.Button("←  TRAINING FLOOR",false);back.HorizontalAlignment=HorizontalAlignment.Left;back.Click+=(s,e)=>exit();body.Children.Add(back);var eyebrow=Theme.T("FOCUSED REP     /     "+Bank.SkillName(skill).ToUpperInvariant(),10,Bank.SkillColor(skill),true);eyebrow.Margin=new Thickness(0,23,0,0);body.Children.Add(eyebrow);var title=Theme.T(ex.Title,31,Theme.Text,true);title.FontFamily=new FontFamily("Georgia");title.Margin=new Thickness(0,8,0,7);body.Children.Add(title);body.Children.Add(Theme.T(ex.Prompt,14,Theme.Muted));
            var ctx=new StackPanel();ctx.Children.Add(Theme.T("CONTEXT",9,Theme.Teal,true));var ctxt=Theme.T(ex.Context,13,Theme.Text);ctxt.Margin=new Thickness(0,7,0,0);ctx.Children.Add(ctxt);var scenario=Theme.Card(ctx,new Thickness(0,18,0,0));scenario.Background=Theme.Panel;body.Children.Add(scenario);
            var choices=new StackPanel{Margin=new Thickness(0,12,0,0)};for(int i=0;i<ex.Choices.Length;i++){Control c;if(ex.Multi){var cb=new CheckBox{Content=ex.Choices[i],Foreground=Theme.Text,FontSize=13,Padding=new Thickness(10),Margin=new Thickness(0,4,0,4),IsThreeState=false};cb.Checked+=(s,e)=>{if(choices.Children.OfType<CheckBox>().Count(x=>x.IsChecked==true)>3){cb.IsChecked=false;return;} };c=cb;}else{c=new RadioButton{Content=ex.Choices[i],GroupName="answer",Foreground=Theme.Text,FontSize=13,Padding=new Thickness(10),Margin=new Thickness(0,4,0,4)};}options.Add(c);var border=new Border{Background=Theme.Panel2,BorderBrush=Theme.Line,BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(2),Padding=new Thickness(7,4,7,4),Child=c};choices.Children.Add(border);}body.Children.Add(choices);
            var conf=new StackPanel{Margin=new Thickness(0,18,0,0)};conf.Children.Add(Theme.T("HOW CONFIDENT ARE YOU?",9,Theme.Muted,true));var confBtns=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,8,0,0)};foreach(string c in new string[]{"Low","Medium","High"}){var b=Theme.Button(c,false);b.Margin=new Thickness(0,0,7,0);b.Click+=(s,e)=>{confidence=c;foreach(Button x in confBtns.Children)x.BorderBrush=(string)x.Content==c?Theme.Teal:Theme.Line;};confBtns.Children.Add(b);}conf.Children.Add(confBtns);body.Children.Add(conf);
            var actionRow=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,16,0,0)};submit=Theme.Button("Lock in answer  →");submit.Click+=Submit;ask=Theme.Button("Ask local coach",false);ask.Margin=new Thickness(8,0,0,0);ask.Visibility=Visibility.Collapsed;ask.Click+=AskCoach;next=Theme.Button("Return to floor",false);next.Margin=new Thickness(8,0,0,0);next.Visibility=Visibility.Collapsed;next.Click+=(s,e)=>exit();actionRow.Children.Add(submit);actionRow.Children.Add(ask);actionRow.Children.Add(next);body.Children.Add(actionRow);
            result=new StackPanel{Visibility=Visibility.Collapsed,Margin=new Thickness(0,14,0,0)};coach=new StackPanel{Visibility=Visibility.Collapsed,Margin=new Thickness(0,10,0,0)};body.Children.Add(Theme.Card(result));body.Children.Add(Theme.Card(coach));var footer=Theme.T("The reviewed answer key determines your score and XP.",9,Theme.Subtle);footer.Margin=new Thickness(0,14,0,0);body.Children.Add(footer);
            Content=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Content=body};
        }
        void Submit(object sender,RoutedEventArgs e)
        {
            selected.Clear();for(int i=0;i<options.Count;i++){if(options[i] is CheckBox&&((CheckBox)options[i]).IsChecked==true)selected.Add(i);if(options[i] is RadioButton&&((RadioButton)options[i]).IsChecked==true)selected.Add(i);}
            if(selected.Count==0){MessageBox.Show("Choose your answer first.","Mind Gym");return;}if(String.IsNullOrEmpty(confidence)){MessageBox.Show("Choose a confidence level too.","Mind Gym");return;}
            double score;if(!exercise.Multi)score=selected[0]==exercise.Answers[0]?1:0;else{int hits=selected.Count(i=>exercise.Answers.Contains(i)),misses=selected.Count(i=>!exercise.Answers.Contains(i));score=Math.Max(0,(double)(hits-misses)/exercise.Answers.Length);}
            var rec=Services.State.Skills[skill];bool fresh=!rec.Attempts.Any(x=>x.Id==exercise.Id);int gained=0;if(fresh){gained=8+(score>=.999?2:0);rec.Xp+=gained;rec.Attempts.Add(new AttemptRecord{Id=exercise.Id,Score=score,Confidence=confidence,Date=Services.Today});if(!Services.State.DailyXp.ContainsKey(Services.Today))Services.State.DailyXp[Services.Today]=0;Services.State.DailyXp[Services.Today]+=gained;Services.Save();if(xpUpdated!=null)xpUpdated();}
            locked=true;submit.IsEnabled=false;foreach(Control c in options)c.IsEnabled=false;foreach(var b in FindVisualChildren<Button>(this))if(new[]{"Low","Medium","High"}.Contains(Convert.ToString(b.Content)))b.IsEnabled=false;
            result.Children.Clear();var title=Theme.T((score>=.999?"Strong rep.":score>=.66?"Good start.":"That’s a useful miss.")+"  "+(fresh?"+"+gained+" "+Bank.SkillName(skill)+" XP":"Replay · no repeat XP"),13,score>=.66?Theme.Teal:Theme.Blue,true);result.Children.Add(title);var rationale=Theme.T(exercise.Rationale,12,Theme.Text);rationale.Margin=new Thickness(0,6,0,0);result.Children.Add(rationale);var record=Theme.T("Confidence: "+confidence.ToLowerInvariant()+" · Score: "+Math.Round(score*100)+"% · first-attempt records only",9,Theme.Muted);record.Margin=new Thickness(0,7,0,0);result.Children.Add(record);result.Visibility=Visibility.Visible;ask.Visibility=Visibility.Visible;next.Visibility=Visibility.Visible;
        }
        async void AskCoach(object sender,RoutedEventArgs e)
        {
            if(!locked)return;ask.IsEnabled=false;ask.Content="Coach thinking…";coach.Children.Clear();coach.Children.Add(Theme.T("LOCAL COACH",9,Theme.Blue,true));coach.Children.Add(Theme.T("Generating one exercise-specific question…",11,Theme.Muted));coach.Visibility=Visibility.Visible;
            string attempt=String.Join("\n",selected.Select(i=>"• "+exercise.Choices[i]).ToArray())+"\nConfidence: "+confidence+".";
            try{string response=await Services.Coach(Services.State.Settings.BaseUrl,Services.State.Settings.ModelId,Bank.SkillName(skill),exercise.Context,attempt);coach.Children.Clear();coach.Children.Add(Theme.T("LOCAL COACH · "+Services.State.Settings.ModelId,9,Theme.Blue,true));var t=Theme.T(response,13,Theme.Text);t.Margin=new Thickness(0,5,0,0);coach.Children.Add(t);ask.Content="Coach asked ✓";}
            catch(Exception ex){coach.Children.Clear();coach.Children.Add(Theme.T("LOCAL COACH UNAVAILABLE",9,Theme.Blue,true));coach.Children.Add(Theme.T(ex.Message+" Use the reviewed explanation above; your result is saved.",11,Theme.Muted));ask.Content="Coach unavailable";}
        }
        static IEnumerable<T> FindVisualChildren<T>(DependencyObject dep) where T:DependencyObject{if(dep==null)yield break;for(int i=0;i<VisualTreeHelper.GetChildrenCount(dep);i++){DependencyObject child=VisualTreeHelper.GetChild(dep,i);if(child is T)yield return (T)child;foreach(T sub in FindVisualChildren<T>(child))yield return sub;}}
    }

    public class LocalCoachPage : UserControl
    {
        TextBox baseBox;ComboBox modelBox;TextBlock status;Button refresh,test,save;Action back,saved;
        public LocalCoachPage(Action backAction,Action savedAction)
        {
            back=backAction;saved=savedAction;Background=Theme.Canvas;Foreground=Theme.Text;
            var p=new StackPanel{Margin=new Thickness(36,30,36,36)};p.Children.Add(Theme.T("OPTIONAL · LOCAL MODEL ONLY COACHES",9,Theme.Teal,true));var backButton=Theme.Button("← Return to practice",false);backButton.HorizontalAlignment=HorizontalAlignment.Left;backButton.Margin=new Thickness(0,0,0,14);backButton.Click+=(s,e)=>{if(back!=null)back();};p.Children.Add(backButton);var title=Theme.T("Connect LM Studio",26,Theme.Text,true);title.Margin=new Thickness(0,0,0,6);p.Children.Add(title);p.Children.Add(Theme.T("Your local model can offer one short coaching question after an attempt. The reviewed exercise key controls scoring and XP.",12,Theme.Muted));
            var baseLabel=Theme.T("LM Studio local API base",11,Theme.Text,true);baseLabel.Margin=new Thickness(0,20,0,6);p.Children.Add(baseLabel);baseBox=new TextBox{Text=Services.State.Settings.BaseUrl,Padding=new Thickness(9),Background=Theme.Panel2,Foreground=Theme.Text,BorderBrush=Theme.Line};p.Children.Add(baseBox);
            var row=new Grid{Margin=new Thickness(0,15,0,0)};row.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});row.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});modelBox=new ComboBox{Padding=new Thickness(7),Background=Theme.Panel2,Foreground=Theme.Text,BorderBrush=Theme.Line};row.Children.Add(modelBox);refresh=Theme.Button("Refresh",false);refresh.Margin=new Thickness(8,0,0,0);refresh.Click+=async(s,e)=>await RefreshModels();Grid.SetColumn(refresh,1);row.Children.Add(refresh);var modelLabel=Theme.T("Loaded local model",11,Theme.Text,true);modelLabel.Margin=new Thickness(0,15,0,6);p.Children.Add(modelLabel);p.Children.Add(row);
            status=Theme.T("Checking LM Studio…",10,Theme.Muted);status.Margin=new Thickness(0,10,0,0);p.Children.Add(status);var buttons=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,17,0,0)};save=Theme.Button("Save connection");save.Click+=SaveSettings;test=Theme.Button("Test coach",false);test.Margin=new Thickness(8,0,0,0);test.Click+=async(s,e)=>await TestCoach();buttons.Children.Add(save);buttons.Children.Add(test);p.Children.Add(buttons);var foot=Theme.T("No hosted APIs are used. If the model is unavailable, reviewed feedback still works.",10,Theme.Subtle);foot.Margin=new Thickness(0,16,0,0);p.Children.Add(foot);Content=p;Loaded+=async(s,e)=>await RefreshModels();
        }
        async Task RefreshModels()
        {
            refresh.IsEnabled=false;status.Text="Looking for models loaded in LM Studio…";
            try{var models=await Services.Models(baseBox.Text);modelBox.ItemsSource=models;if(models.Count==0){status.Text="No loaded models found. Start LM Studio’s local server and load a model.";return;}string selected=models.Contains(Services.State.Settings.ModelId)?Services.State.Settings.ModelId:models.FirstOrDefault(x=>x.IndexOf("mistral",StringComparison.OrdinalIgnoreCase)>=0&&x.IndexOf("24b",StringComparison.OrdinalIgnoreCase)>=0)??models[0];modelBox.SelectedItem=selected;status.Text=models.Count+" loaded model(s) detected. Coach requests stay on this laptop.";}
            catch(Exception ex){modelBox.ItemsSource=null;status.Text="Could not reach LM Studio. Start its Local Server. "+ex.Message;}
            finally{refresh.IsEnabled=true;}
        }
        void SaveSettings(object sender,RoutedEventArgs e){if(modelBox.SelectedItem==null){status.Text="Load a local model first.";return;}try{Services.Root(baseBox.Text);Services.State.Settings.BaseUrl=baseBox.Text.Trim();Services.State.Settings.ModelId=Convert.ToString(modelBox.SelectedItem);Services.Save();status.Text="Local coach connection saved on this laptop.";if(saved!=null)saved();}catch(Exception ex){status.Text=ex.Message;}}
        async Task TestCoach()
        {
            if(modelBox.SelectedItem==null){status.Text="Load a model before testing the coach.";return;}test.IsEnabled=false;status.Text="Testing a short local coaching prompt…";
            try{string reply=await Services.Coach(baseBox.Text,Convert.ToString(modelBox.SelectedItem),"Evidence evaluation","A survey asked 40 gym volunteers whether they liked a recovery drink. It measured no athletic outcomes.","I think liking the drink proves it improves recovery. Confidence: medium.");status.Text="Coach connected ✓  “"+reply+"”";}
            catch(Exception ex){status.Text="Coach check failed: "+ex.Message;}
            finally{test.IsEnabled=true;}
        }
    }
}

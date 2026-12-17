using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Runtime.InteropServices;

internal class Smoke {
    const BindingFlags Flags=BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    static T Read<T>(object o,string name){return (T)o.GetType().GetField(name,Flags).GetValue(o);}
    static object Call(object o,string name,params object[] args){return o.GetType().GetMethod(name,Flags).Invoke(o,args);}
    static void SetField(object o,string name,object value){o.GetType().GetField(name,Flags).SetValue(o,value);}
    static void Check(bool yes,string key){if(!yes)throw new Exception("FAILED "+key);Console.WriteLine("OK "+key);}
    [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Desktop.Pt pt);
    static bool Hit(FloatWindow w,int dx,int dy){
        Desktop.Pt p=new Desktop.Pt { x=(int)((w.Anchor.X+dx*w.Zoom)*Desktop.Dpi),y=(int)((w.Anchor.Y+dy*w.Zoom)*Desktop.Dpi)};
        return WindowFromPoint(p)==new WindowInteropHelper(w).Handle;
    }
    static void Save(Visual v,int w,int h,string path) {
        var bmp=new RenderTargetBitmap(w,h,144,144,PixelFormats.Pbgra32);
        bmp.Render(v);
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
        using(var file=File.Create(path))png.Save(file);
    }
    static void DrawMenu(){
        var el=new Pocket().Contents(new Settings(),delegate{});
        el.Measure(new Size(320,500));el.Arrange(new Rect(el.DesiredSize));el.UpdateLayout();
        Save(el,(int)(1.5*el.DesiredSize.Width),(int)(1.5*el.DesiredSize.Height),"checks/menu.png");
    }
    static void Click(Pocket pocket,string name){
        var panel=(StackPanel)((Border)Read<Popup>(pocket,"popup").Child).Child;
        foreach(UIElement group in panel.Children){
            if(group is Button&&name.Equals(((Button)group).Content)){
                ((Button)group).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                return;
            }
            if(!(group is UniformGrid))continue;
            foreach(UIElement el in ((UniformGrid)group).Children)
                if(el is Button&&name.Equals(((Button)el).Content)){
                    ((Button)el).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    return;
                }
        }
        throw new Exception("Missing button "+name);
    }
    [STAThread] public static int Main(string[] argv) {
        try{
            var app=new Application(){ShutdownMode=ShutdownMode.OnExplicitShutdown};
            Check(Settings.ChatAddress("https://chatgpt.com/")==Settings.Home,"home");
            Check(Settings.ChatAddress("https://chatgpt.com/c/123?a=b")!=null,"conversation");
            foreach(string x in new[]{"https://chatgpt.com.invalid","mailto:hello","file:///test","http://chatgpt.com","https://chatgpt.com@localhost/","https://chatgpt.com:1234/"})
                Check(Settings.ChatAddress(x)==null,"reject "+x);
            DrawMenu();
            if(argv.Length==0)return 0;
            if(new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory).Name!="checks")
                throw new Exception("Use the checks directory for isolated test settings.");
            var testSettings=new Settings();
            if(Array.IndexOf(argv,"--small")>=0){testSettings.Size=0;testSettings.Pet=new Point(1751,1012);}
            Check(testSettings.Save(),"isolated test settings");
            int count=0;
            string url=null;
            using(var r=new Resident(null,delegate(string dest){url=dest;count++;})){
                var p=Read<FloatWindow>(r,"pet");var d=Read<FloatWindow>(r,"door");
                var snow=Read<FloatWindow>(r,"snow");
                Console.WriteLine("DPI scale="+Desktop.Dpi+" pet="+p.Anchor+" door="+d.Anchor);
                int stage=0;
                Point start=new Point();
                var menu=Read<Pocket>(r,"panel");
                var timer=new DispatcherTimer();
                timer.Interval=TimeSpan.FromMilliseconds(450);
                timer.Tick+=delegate{
                    switch(++stage){
                        case 1:
                            Check(p.IsVisible&&d.IsVisible&&p.Topmost&&!p.ShowInTaskbar&&!d.ShowInTaskbar,"windows");
                            Check(snow.IsVisible&&Hit(snow,0,-96)&&!Hit(snow,121,-110),"snow window and click through");
                            Check(Hit(d,0,-73)&&Hit(p,0,-84),"real window hit");
                            Check(!Hit(p,-108,-75)&&!Hit(d,67,-46),"transparent click through");
                            Save((Visual)p.Content,(int)(p.Width*1.5),(int)(p.Height*1.5),"checks/pet.png");
                            p.Tap(p);p.Tap(p);p.Tap(p);
                            Check(Read<Act>(r,"mode")==Act.Hop,"three taps");
                            d.Tap(d);d.Tap(d);
                            Check(Read<Act>(r,"mode")==Act.Mail,"knock");
                            break;
                        case 3:
                            Check(count==1&&url==Settings.Home,"one browser request, correct destination");
                            p.Menu(p);
                            break;
                        case 4:
                            var pocket=Read<Pocket>(r,"panel");
                            Check(pocket.Open,"menu opens");
                            Click(pocket,"喂块饼干");
                            Check(Read<Act>(r,"mode")==Act.Snack&&!pocket.Open,"feed and close");
                            Call(r,"WindowVisit",true);
                            break;
                        case 6:
                            Check(Read<Act>(r,"mode")==Act.Peek||Read<Act>(r,"mode")==Act.Walk,"window visit");
                            p.Place(d.Anchor,p.Zoom);
                            p.Drag(p,true);
                            Check(Math.Abs(p.Anchor.X-d.Anchor.X)>140*p.Zoom,"avoid overlap");
                            var s=new Settings();s.Load();Check(s.Pet.HasValue,"saved position");
                            start=p.Anchor;
                            d.Menu(d);Click(menu,"立即巡逻");
                            Check(Read<Act>(r,"mode")==Act.Walk&&Read<object>(r,"route")!=null,"start patrol from door");
                            break;
                        case 8:
                            Console.WriteLine("start={0} pos={1} act={2} elapsed={3} destination={4} menu={5} duet={6}",start,p.Anchor,Read<Act>(r,"mode"),Read<double>(r,"now")-Read<double>(r,"started"),Read<Point>(r,"dest"),menu.Open,Read<Duet>(r,"scene"));
                            bool atCorner=Read<Act>(r,"mode")==Act.Scout&&(p.Anchor-Read<Point>(r,"dest")).Length<.1;
                            Check(((p.Anchor-start).Length>20||atCorner&&(p.Anchor-start).Length>1)&&p.Opacity==1,"walk visible or arrived at first scout point");
                            p.Tap(p);
                            Check(Read<Act>(r,"mode")==Act.Love,"pat on patrol");
                            Call(r,"Next");
                            Check(Read<Act>(r,"mode")==Act.Walk,"resume in place");
                            start=p.Anchor;
                            p.Menu(p);
                            break;
                        case 9:
                            Check((p.Anchor-start).Length<1,"menu pauses patrol");
                            Click(menu,"结束本轮");
                            Check(Read<object>(r,"route")==null,"stop this lap");
                            p.Menu(p);Click(menu,"安静陪我");
                            Check(Read<Settings>(r,"prefs").Quiet,"quiet");
                            p.Menu(p);Click(menu,"立即巡逻");
                            Check(Read<object>(r,"route")!=null,"one lap while quiet");
                            // Run the remaining legs in virtual time without waiting for a full lap.
                            int stops=0;
                            for(int i=0;i<32&&Read<object>(r,"route")!=null;i++){
                                if(Read<Act>(r,"mode")==Act.Walk){
                                    SetField(r,"now",Read<double>(r,"until")+.01);
                                    Call(r,"Travel");
                                }else{
                                    if(Read<Act>(r,"mode")==Act.Scout)++stops;
                                    Call(r,"Next");
                                }
                            }
                            Check(stops>=1&&Read<object>(r,"route")==null&&
                                (p.Anchor-Read<Point>(r,"home")).Length<1,"scout and return");
                            SetField(r,"now",Read<System.Diagnostics.Stopwatch>(r,"watch").Elapsed.TotalSeconds);
                            p.Menu(p);Click(menu,"自动巡逻");
                            Check(!Read<Settings>(r,"prefs").Quiet&&Read<object>(r,"route")!=null,"auto patrol");
                            d.Menu(d);Click(menu,"叫回门边");
                            Check(Read<object>(r,"route")==null,"recall");
                            snow.Menu(snow);Click(menu,"分享饼干");
                            break;
                        case 10:
                            Check(Read<Duet>(r,"scene")==Duet.Cookie&&Read<SnowPose>(r,"snowPose")==SnowPose.Present,"snow offers cookie");
                            SetField(r,"sceneAge",2.44);
                            break;
                        case 11:
                            Check(Read<Act>(r,"mode")==Act.Snack&&Read<SnowPose>(r,"snowPose")==SnowPose.Look,"panda received cookie");
                            SetField(r,"sceneAge",4.96);
                            break;
                        case 12:
                            Check(Read<Act>(r,"mode")==Act.Love&&Read<SnowPose>(r,"snowPose")==SnowPose.Shy,"bunny reaction");
                            p.Menu(p);Click(menu,"一起跳舞");
                            break;
                        case 13:
                            Check(Read<Duet>(r,"scene")==Duet.Dance&&Read<SnowPose>(r,"snowPose")==SnowPose.Dance,"dance");
                            snow.Tap(snow);snow.Tap(snow);snow.Tap(snow);
                            Check(Read<SnowPose>(r,"snowPose")==SnowPose.Shy&&Read<Duet>(r,"scene")==Duet.None,"triple pat and interruption");
                            d.Menu(d);Click(menu,"一起打盹");
                            break;
                        case 14:
                            Check(Read<Act>(r,"mode")==Act.Nap&&Read<SnowPose>(r,"snowPose")==SnowPose.Sleep,"nap together");
                            snow.Menu(snow);Click(menu,"雪兔回屋");
                            Check(!snow.IsVisible,"hide snow only");
                            d.Menu(d);Click(menu,"请雪兔出来");
                            Check(snow.IsVisible,"restore snow");
                            snow.Place(p.Anchor,snow.Zoom);
                            snow.Drag(snow,true);
                            Check(Read<Duet>(r,"scene")==Duet.Dance,"drag together");
                            snow.Menu(snow);Click(menu,"立即巡逻");
                            start=snow.Anchor;
                            break;
                        case 16:
                            Console.WriteLine("paired positions={0} & {1}, mode={2}, pose={3}",p.Anchor,snow.Anchor,Read<Act>(r,"mode"),Read<SnowPose>(r,"snowPose"));
                            Check(Read<object>(r,"route")!=null&&(snow.Anchor-start).Length>15&&!((bool)Call(r,"Overlaps",snow.Anchor)),"paired patrol");
                            if(Read<Act>(r,"mode")==Act.Walk)
                                Check(Read<SnowPose>(r,"snowPose")==SnowPose.Walk,"snow step cycle running");
                            snow.Menu(snow);Click(menu,"分享饼干");
                            Check(Read<object>(r,"route")!=null&&Read<Duet>(r,"scene")==Duet.Cookie,"patrol held during duet");
                            for(int step=0;step<90&&Read<bool>(r,"meeting");step++)Call(r,"PlayDuet",.04);
                            SetField(r,"sceneAge",8.2);
                            Call(r,"PlayDuet",.04);
                            Check(Read<Duet>(r,"scene")==Duet.None,"duet complete");
                            Call(r,"Next");
                            Check(Read<object>(r,"route")!=null&&Read<Act>(r,"mode")==Act.Walk,"patrol resumed");
                            timer.Stop();app.Shutdown();break;
                    }
                };
                timer.Start();app.Run();
            }
            Console.WriteLine("OK shutdown");
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}

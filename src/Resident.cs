using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Input;
using Forms=System.Windows.Forms;

internal sealed partial class Resident : IDisposable {
    readonly Stopwatch watch=Stopwatch.StartNew();
    readonly Random random=new Random();
    readonly DispatcherTimer timer=new DispatcherTimer(DispatcherPriority.Background);
    readonly Settings prefs=new Settings();
    readonly FloatWindow pet=new FloatWindow(false), door=new FloatWindow(true);
    readonly Forms.NotifyIcon tray=new Forms.NotifyIcon();
    readonly Action<string> navigate;
    readonly Pocket panel=new Pocket();
    readonly System.Threading.EventWaitHandle summon;
    Desktop.Front front;
    bool hidden,faceLeft,dialog,menuPaused,disposed,firstTrip=true;
    Queue<Patrol.Stop> route;
    Rect patrolArea;
    double nextRound=3.8,pace;
    bool reverse,findBiscuit,foundBiscuit,showBiscuit;
    int rounds;
    double checkAt,drawAt,redrawDoor,last,forcedUntil,editorAt=18,lingerUntil;
    double now,started,until,look,gaze,over,knock=-10,doorHintUntil;
    double spoke,expires,lastPet=-30;
    int clicks,crumbs;
    string words;
    Point home,origin,dest;
    Act mode,arrival;
    bool teleport,opened;
    double Zoom { get {return prefs.Zoom;} }
    double Age { get {return now-started;} }
    public Resident(System.Threading.EventWaitHandle signal, Action<string> openUrl,bool enablePatrol=false) {
        summon=signal;navigate=openUrl;
        prefs.Load();Desktop.Init();
        if(enablePatrol&&prefs.Quiet){prefs.Quiet=false;Save();}
        Point porch=prefs.Door??DefaultDoor();
        door.Place(Desktop.Fit(porch,Zoom,true),Zoom);
        home=ClearOfDoor(Desktop.Fit(prefs.Pet??BesideDoor(),Zoom,false));
        faceLeft=home.X>door.Anchor.X;
        forcedUntil=now+10;
        pet.Place(home,Zoom);
        pet.Draw=PaintPet;door.Draw=PaintDoor;
        door.Tap=delegate{Knock();};pet.Tap=delegate{Pat();};
        pet.Drag=door.Drag=Dragged;
        door.Menu=pet.Menu=delegate{ShowMenu();};
        pet.Hover=delegate{lingerUntil=now+1.7;};
        door.Hover=delegate{doorHintUntil=now+2.4;};
        tray.Icon=System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location);
        tray.Text="33 号小屋  ·  左键叫回，右键打开菜单";
        tray.MouseClick+=delegate(object sender,Forms.MouseEventArgs e){
            if(e.Button==Forms.MouseButtons.Right)ShowMenu();
            else if(e.Button==Forms.MouseButtons.Left)Recall();
        };
        tray.Visible=true;
        door.Show();pet.Show();InitSnow();
        if(enablePatrol)StartPatrol(true);
        else if(prefs.Quiet) Set(Act.Idle,12);
        else {Set(Act.Wave,3.8);Say("我叫栗子，住 33 号。",3.55);doorHintUntil=5.6;}
        timer.Interval=TimeSpan.FromMilliseconds(32);
        timer.Tick+=Tick;timer.Start();
    }
    Point DefaultDoor(){
        var area=SystemParameters.WorkArea;
        return new Point(area.Right-87*Zoom,area.Bottom-24*Zoom);
    }
    Point BesideDoor(){
        Point p=door.Anchor;
        Rect area=Desktop.Area(p);
        int side=(p.X-area.Left<247*Zoom)?1:-1;
        return Desktop.Fit(new Point(p.X+side*153*Zoom,p.Y),Zoom,false);
    }
    bool Overlaps(Point p){
        return Math.Abs(p.X-door.Anchor.X)<146*Zoom&&p.Y-door.Anchor.Y<164*Zoom&&door.Anchor.Y-p.Y<122*Zoom;
    }
    Point ClearOfDoor(Point p){return Overlaps(p)?BesideDoor():p;}
    void Set(Act action,double seconds) {
        showBiscuit=false;
        mode=action;started=now;until=now+seconds;pet.Opacity=1;
        drawAt=0;
    }
    void Say(string content,double seconds){
        words=content;spoke=now;expires=now+seconds;
    }
    void PaintPet(Ink a){
        a.Move(-92,-164);
        bool flipped=(mode==Act.Walk||mode==Act.Scout)?!faceLeft:faceLeft;
        new ChestnutArt(a.d).Draw(mode,now,Age,flipped,look,gaze);
        a.Pop();
        FlyingCookie(a,false);
        if(mode==Act.Scout&&showBiscuit){
            double s=Ink.Smooth(Age/.22)*Ink.Smooth((2.6-Age)/.22);
            if(s>.01){
                a.Move((faceLeft?-1:1)*(84+52*Ink.Smooth(Age/2.6)),-20);
                a.Scale(s,s,0,0);ChestnutArt.Biscuit(a,Age);a.Pop(2);
            }
        }
        if(now<expires&&mode!=Act.Held) {
            double y=mode==Act.Nap?-149:mode==Act.Peek?-147:mode==Act.Hop?-217:-193;
            pet.Bubble(a,words,y,Math.Min(Ink.Smooth((now-spoke)/.16),Ink.Smooth((expires-now)/.23)));
        }
    }
    void PaintDoor(Ink a){
        double q=now-knock;
        double amount=Ink.Smooth((q-.23)/.38)*(1-Ink.Smooth((q-1.65)/.52));
        a.Move(-55,-118);
        if(q<.29)a.Turn(Math.Sin(q*48)*3.3*(1-q/.29),55,118);
        DoorArt.Draw(a.d,now,over,amount);
        if(q<.29)a.Pop();
        a.Pop();
        if(q<2.2)door.Bubble(a,q<.39?"叩叩！":"三三，有人找！",-151,Ink.Smooth((2.2-q)*3));
        else if(!door.Moving&&now<doorHintUntil)door.Bubble(a,"敲门找三三",-148,Ink.Smooth((doorHintUntil-now)*4));
    }
    void Tick(object sender,EventArgs e){
        now=watch.Elapsed.TotalSeconds;
        double elapsed=now-last;
        double delta=Math.Min(.25,elapsed);last=now;
        // Do not skip ahead while the user is reading the menu or in full screen.
        if(route!=null){
            double hold=hidden||panel.Open||dialog||pet.Down||snow.Down||door.Down?elapsed:Math.Max(0,elapsed-.10);
            started+=hold;until+=hold;
        }
        if(summon!=null&&summon.WaitOne(0))Recall();
        if(now>=checkAt){
            checkAt=now+.85;
            var prior=front;
            front=Desktop.Inspect();
            if(front.editing&&!prior.editing)editorAt=Math.Max(editorAt,now+3.5);
            bool hide=front.fullscreen&&now>forcedUntil&&!pet.Down&&!snow.Down&&!door.Down&&!panel.Open&&!dialog;
            if(hide!=hidden){
                hidden=hide;
                if(hidden){pet.Hide();door.Hide();snow.Hide();}
                else{door.Show();pet.Show();if(prefs.ShowSnow)snow.Show();}
            }
            if(route!=null&&Desktop.Area(pet.Anchor)!=patrolArea){
                CancelPatrol();Set(Act.Idle,2);
            }
            if(!hidden&&!pet.Down&&!door.Down&&mode!=Act.Walk){
                var d=Desktop.Fit(door.Anchor,Zoom,true);
                if((d-door.Anchor).Length>1)door.Place(d,Zoom);
                var p=ClearOfDoor(Desktop.Fit(pet.Anchor,Zoom,false));
                if((p-pet.Anchor).Length>1)pet.Place(p,Zoom);
                home=ClearOfDoor(Desktop.Fit(home,Zoom,false));
            }
        }
        if(!opened&&now-knock>.47&&knock>=0){
            opened=true;
            try{navigate(prefs.Url);}
            catch(Exception){Say("浏览器没醒，手动打开 ChatGPT 吧。",5);knock=-10;}
        }
        if(hidden){SetRate(400);return;}
        double target=door.IsMouseOver&&!door.Moving?1:0;
        over+=(target-over)*Math.Min(1,delta*11);
        if(now>=redrawDoor){
            door.Refresh();redrawDoor=now+((now-knock<2.45||target>0||over>.01)?.04:.115);
        }
        bool paused=panel.Open||dialog||pet.Down||snow.Down||door.Down;
        if(!paused&&!Together){
            if(mode==Act.Walk) Travel();
            else if(mode==Act.Nap&&prefs.Quiet&&until-now<10&&Desktop.Rest()<2)Set(Act.Idle,9);
            else if(now>=until&&now>=lingerUntil)Next();
            else if(mode==Act.Bug&&Age>3&&Age<3.35&&now-spoke>2.5)Say("它说它是特性。",2.6);
        }
        TickSnow(delta,paused);
        if(paused!=menuPaused){menuPaused=paused;drawAt=0;}
        Point pnt=Together?new Point(snow.Anchor.X,snow.Anchor.Y-95*Zoom):Desktop.Cursor();
        double tx=Desktop.Limit((pnt.X-pet.Anchor.X)/(210*Zoom),-1,1);
        double ty=Desktop.Limit((pnt.Y-pet.Anchor.Y+80*Zoom)/(190*Zoom),-1,1);
        if(mode==Act.Walk){
            var direction=dest-origin;
            tx=Math.Abs(direction.X)<1?(faceLeft?-.5:.5):Math.Sign(direction.X);
            ty=Desktop.Limit(direction.Y/100,-1,1);
        }
        look+=(tx-look)*Math.Min(1,delta*9);gaze+=(ty-gaze)*Math.Min(1,delta*9);
        if(now>=drawAt||Together){
            pet.Refresh();
            drawAt=now+((mode==Act.Nap&&now>=expires)?.085:mode==Act.Idle&&now>=expires?.059:.025);
        }
        SetRate((Together&&scene!=Duet.Nap||snow.Down||prefs.ShowSnow&&snowPose==SnowPose.Walk)?30:
                mode==Act.Nap&&now>=expires&&now-knock>3&&!door.IsMouseOver?76:
                mode==Act.Idle&&now>=expires&&!pet.IsMouseOver&&!door.IsMouseOver&&now-knock>3?55:30);
    }
    void SetRate(int ms){if(timer.Interval.TotalMilliseconds!=ms)timer.Interval=TimeSpan.FromMilliseconds(ms);}
    void Next(){
        if(route!=null){NextLeg();return;}
        if(prefs.Quiet){
            var rest=Desktop.Rest()>80?Act.Nap:Act.Idle;
            if(mode==rest)until=now+9;else Set(rest,9);
            return;
        }
        if(now>=nextRound){StartPatrol(false);return;}
        if(mode==Act.Peek||mode==Act.Nap||((pet.Anchor-home).Length>20&&mode!=Act.Walk&&random.Next(3)!=0)){
            if(Desktop.Rest()>80&&mode==Act.Nap){until=now+12;return;}
            if((pet.Anchor-home).Length>20){Go(home,Act.Idle);return;}
        }
        if(Desktop.Rest()>70){Set(Act.Nap,17);return;}
        if(front.editing&&now>editorAt){WindowVisit(true);return;}
        if(mode!=Act.Idle){
            Set(Act.Idle,firstTrip?5:random.Next(9,21));return;
        }
        if(firstTrip){firstTrip=false;StartBug();return;}
        int n=random.Next(12);
        if(n<4){
            var r=Desktop.Area(home);
            double sign=home.X<r.Left+r.Width/2?1:-1;
            Point p=new Point(Desktop.Limit(home.X+sign*random.Next(110,299)*Zoom,r.Left+100*Zoom,r.Right-100*Zoom),home.Y);
            if(Math.Abs(p.X-door.Anchor.X)<145*Zoom&&Math.Abs(p.Y-door.Anchor.Y)<125*Zoom)p=BesideDoor();
            Go(p,n==1?Act.Nap:Act.Idle);
        }
        else if(n<6)WindowVisit(false);
        else if(n<8)Set(Act.Nap,random.Next(14,30));
        else if(n==8)Set(Act.Snack,4.5);
        else if(n==9)Set(Act.Hop,1.6);
        else if(n==10)StartBug();
        else Set(Act.Wave,2.6);
    }
    void StartBug(){
        Set(Act.Bug,5.8);Say("抓到一只 bug！",2.76);
    }
    void StartPatrol(bool announce){
        patrolArea=Desktop.Area(pet.Anchor);
        Point back=Desktop.Area(home)==patrolArea?home:pet.Anchor;
        route=Patrol.Plan(patrolArea,door.Anchor,pet.Anchor,back,Zoom,reverse);
        findBiscuit=rounds++==0||random.Next(3)==0;
        foundBiscuit=false;
        reverse=!reverse;
        pace=Desktop.Limit((patrolArea.Width+patrolArea.Height)/18,122,238);
        lingerUntil=0;
        if(announce)Say("33 号巡逻员，出发！",2.3);
        NextLeg();
    }
    void CancelPatrol(){
        route=null;nextRound=now+random.Next(45,71);
    }
    void NextLeg(){
        while(route.Count>0){
            origin=pet.Anchor;dest=route.Peek().Point;
            double length=(dest-origin).Length;
            if(length<.2){route.Dequeue();continue;}
            teleport=false;
            faceLeft=Math.Abs(dest.X-origin.X)>.5?dest.X<origin.X:
                     origin.X>patrolArea.Left+patrolArea.Width/2;
            Set(Act.Walk,Math.Max(.18,length/pace+.19));
            return;
        }
        CancelPatrol();
        faceLeft=pet.Anchor.X>door.Anchor.X;
        if(foundBiscuit){Set(Act.Snack,3.1);Say("证据已销毁。",2.8);return;}
        Set(Act.Wave,2.8);
        string[] reports={"一切正常。饼干除外。","四个角都数过了！","发现一只熊猫。是我。"};
        Say(reports[random.Next(reports.Length)],2.7);
    }
    void WindowVisit(bool code){
        editorAt=now+random.Next(110,216);
        Rect r=Desktop.Area(home);Rect b=front.bounds;
        double x=home.X,y=r.Bottom-11*Zoom;
        if(!b.IsEmpty&&b.Width>260&&b.IntersectsWith(r)){
            x=Desktop.Limit(b.Right-194*Zoom,r.Left+105*Zoom,r.Right-105*Zoom);
            if(b.Top-r.Top>183*Zoom)y=b.Top+4*Zoom;
            else y=Math.Min(y,b.Bottom-6*Zoom);
        }
        if(Math.Abs(x-door.Anchor.X)<145*Zoom&&Math.Abs(y-door.Anchor.Y)<118*Zoom)x=BesideDoor().X;
        Go(Desktop.Fit(new Point(x,y),Zoom,false),code||random.Next(2)==0?Act.Peek:Act.Nap);
    }
    void Go(Point p,Act next){
        origin=pet.Anchor;dest=ClearOfDoor(p);arrival=next;
        var length=(dest-origin).Length;
        teleport=length>560*Zoom||Math.Abs(dest.Y-origin.Y)>85*Zoom;
        faceLeft=dest.X<origin.X;
        Set(Act.Walk,teleport?.68:Desktop.Limit(length/(116*Zoom),.24,4.5));
    }
    void Travel(){
        double x=Ink.Sat(Age/(until-started));
        if(route!=null){
            double progress=Patrol.Progress(x,until-started);
            pet.Place(origin+(dest-origin)*progress,Zoom);
            if(x>=1){
                var stop=route.Dequeue();
                if(stop.Scout){
                    faceLeft=pet.Anchor.X>patrolArea.Left+patrolArea.Width/2;
                    Set(Act.Scout,2.6);
                    if(findBiscuit&&!foundBiscuit&&pet.Anchor.Y-patrolArea.Top>225*Zoom){
                        foundBiscuit=showBiscuit=true;
                        Say("报告！发现可疑饼干。",2.55);
                    }
                }else NextLeg();
            }
            return;
        }
        if(teleport){
            pet.Opacity=Ink.Smooth(Math.Abs(x-.5)*2);
            if(x>=.5)pet.Place(dest,Zoom);
        }else{
            double u=.65*x+.35*Ink.Smooth(x);
            pet.Place(origin+(dest-origin)*u,Zoom);
        }
        if(x>=1){
            faceLeft=pet.Anchor.X>door.Anchor.X;
            Set(arrival,arrival==Act.Nap?20:arrival==Act.Peek?8:random.Next(7,15));
            if(arrival==Act.Peek&&front.editing)Say(random.Next(2)==0?"这行看起来很能跑。":"我就看看，不改。",3.6);
        }
    }
    internal void Knock(){
        if(now-knock<2.3)return;
        StopDuet();
        knock=now;opened=false;redrawDoor=0;doorHintUntil=0;
        faceLeft=door.Anchor.X<pet.Anchor.X;
        Set(Act.Mail,3.2);expires=0;
    }
    void Pat(){
        bool waking=mode==Act.Nap;
        StopDuet();
        clicks=now-lastPet<1.4?clicks+1:1;lastPet=now;
        if(clicks>=3){
            clicks=0;Set(Act.Hop,2.8);Say("再摸就要起静电啦！",2.7);
        }else{
            Set(Act.Love,2.65);
            string[] lines={"摸一次，续租一天。","尾巴算另一只。","给你摸，别告诉老板。","嗯？我在呀。","今天的摸摸已到账。"};
            Say(waking?"没睡。刚在闭眼编译。":lines[random.Next(lines.Length)],2.58);
        }
    }
    void Dragged(FloatWindow piece,bool released){
        StopDuet();
        if(route!=null){
            CancelPatrol();
            Set(Act.Idle,8);expires=0;
        }
        if(!released){if(!piece.Door&&mode!=Act.Held){Set(Act.Held,3600);expires=0;}return;}
        if(piece.Door){
            prefs.Door=door.Anchor;
            if(Overlaps(home))prefs.Pet=home=BesideDoor();
            if(Overlaps(pet.Anchor)||mode==Act.Walk){
                pet.Place(home,Zoom);Set(Act.Idle,8);
                faceLeft=home.X>door.Anchor.X;
            }
        }
        else{
            prefs.Pet=home=ClearOfDoor(pet.Anchor);
            pet.Place(home,Zoom);
            faceLeft=home.X>door.Anchor.X;
            Set(Act.Hop,1.5);
            if(!prefs.Quiet)Say("这块地归我了。",2.3);
        }
        Save();
    }
    void Save(){if(!prefs.Save())Say("这次没能记住设置。",3);}
    void Recall(){
        StopDuet();
        CancelPatrol();
        forcedUntil=now+20;
        if(hidden){hidden=false;door.Show();pet.Show();if(prefs.ShowSnow)snow.Show();}
        home=BesideDoor();prefs.Pet=home;
        if(prefs.ShowSnow){
            prefs.Snow=null;autoPlay=now+14;
            snow.Place(PairSlot(home),Zoom);Pose(SnowPose.Joy,1.1);
        }
        Save();
        Go(home,Act.Idle);Say("下班，回窝。",2.4);
    }
    void ShowMenu(bool fromSnow=false){
        if(panel.Open){panel.Close();return;}
        panel.Show(prefs,delegate(Command c){
            if(c!=Command.Link)StopDuet();
            expires=0;
            if(c==Command.Peek||c==Command.Sleep||c==Command.Quiet||c==Command.Reset||
               c==Command.Smaller||c==Command.Bigger)CancelPatrol();
            switch(c){
                case Command.Cookie:BeginDuet(Duet.Cookie);break;
                case Command.Dance:BeginDuet(Duet.Dance);break;
                case Command.PairNap:BeginDuet(Duet.Nap);break;
                case Command.Snow:ToggleSnow();break;
                case Command.Patrol:
                    if(route==null)StartPatrol(true);
                    else{CancelPatrol();Set(Act.Idle,12);Say("原地待命。",2);}
                    break;
                case Command.Recall:Recall();break;
                case Command.Bug:StartBug();break;
                case Command.Feed:
                    Set(Act.Snack,4.1);
                    Say(++crumbs%3==0?"我有三个胃。真的。":"这块饼干没有热量。",3.5);break;
                case Command.Sleep:Set(Act.Nap,120);Say("有事摸我。小事也行。",3.2);break;
                case Command.Peek:WindowVisit(true);break;
                case Command.Door:Knock();break;
                case Command.Quiet:
                    prefs.Quiet=!prefs.Quiet;
                    if(prefs.Quiet){
                        if(prefs.ShowSnow)prefs.Snow=snow.Anchor;
                        Set(Act.Idle,12);Say("我在这儿，安静陪你。",2.8);
                    }
                    else StartPatrol(true);
                    Save();
                    break;
                case Command.Smaller:case Command.Bigger:
                    prefs.Size=Math.Max(0,Math.Min(3,prefs.Size+(c==Command.Bigger?1:-1)));
                    door.Place(Desktop.Fit(door.Anchor,Zoom,true),Zoom);
                    if(!prefs.Pet.HasValue||(home-door.Anchor).Length<147*Zoom)home=BesideDoor();
                    home=Desktop.Fit(home,Zoom,false);prefs.Pet=home;
                    pet.Place(home,Zoom);snow.Place(SnowHome(),Zoom);Set(Act.Idle,7);Save();break;
                case Command.Link:
                    dialog=true;
                    try{string url=Pocket.Address(prefs.Url);if(url!=null){prefs.Url=url;Save();Say("记好门牌啦。",2.5);}}
                    finally{dialog=false;}break;
                case Command.Reset:
                    prefs.Size=1;prefs.Door=prefs.Pet=prefs.Snow=null;
                    door.Place(DefaultDoor(),Zoom);pet.Place(home=BesideDoor(),Zoom);
                    snow.Place(SnowHome(),Zoom);
                    faceLeft=false;Set(Act.Wave,3);Save();break;
                case Command.Exit:Application.Current.Shutdown();break;
            }
        },route!=null,fromSnow);
    }
    public void Dispose(){
        if(disposed)return;
        disposed=true;timer.Stop();panel.Close();
        tray.Visible=false;var icon=tray.Icon;tray.Dispose();if(icon!=null)icon.Dispose();
        pet.Close();door.Close();snow.Close();
    }
}

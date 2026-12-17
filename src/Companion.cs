using System;
using System.Windows;
using System.Windows.Media;

// Both actors run on the resident's dispatcher. The original patrol is kept in
// the queue during a duet, so the next leg starts from the same place.
internal sealed partial class Resident {
    readonly FloatWindow snow=new FloatWindow(false);
    SnowPose snowPose;
    double snowSince,snowLastTap=-30,snowUntil,snowDraw,snowSaid,snowExpires;
    double snowLook,snowPitch,autoPlay=1.3,sceneAge,followBoost;
    int taps,beat=-1,encounters;
    string snowText;
    Duet scene;
    bool meeting,restored=true;
    Point rendezvous;
    double SnowAge {get{return now-snowSince;}}
    bool Together {get{return scene!=Duet.None;}}
    void InitSnow(){
        snow.Title="雪兔 · 33 号小屋";
        RenderOptions.SetBitmapScalingMode(snow,BitmapScalingMode.HighQuality);
        snow.Tap=delegate{PatSnow();};snow.Drag=DragSnow;
        snow.Menu=delegate{ShowMenu(true);};snow.Draw=PaintSnow;
        snow.Place(SnowHome(),Zoom);
        if(prefs.ShowSnow)snow.Show();
    }
    bool TooClose(Point a,Point b){
        return Math.Abs(a.X-b.X)<149*Zoom&&Math.Abs(a.Y-b.Y)<170*Zoom;
    }
    Point SnowHome(){
        if(prefs.Snow.HasValue){
            var p=Desktop.Fit(prefs.Snow.Value,Zoom,false);
            if(!Overlaps(p)&&!TooClose(p,pet.Anchor))return p;
        }
        return PairSlot(pet.Anchor);
    }
    Point PairSlot(Point center){
        Rect area=Desktop.Area(center);
        int sign=center.X>=area.Left+area.Width*.5?-1:1;
        Point best=center;double cost=Double.PositiveInfinity;
        foreach(int side in new[]{sign,-sign})
        foreach(double up in new[]{0.0,-180,180}){
            Point p=new Point(Desktop.Limit(center.X+side*177*Zoom,area.Left+97*Zoom,area.Right-97*Zoom),
                Desktop.Limit(center.Y+up*Zoom,area.Top+176*Zoom,area.Bottom-11*Zoom));
            if(TooClose(p,center)||Overlaps(p))continue;
            double d=(p-snow.Anchor).Length+Math.Abs(up)*3;
            if(d<cost){cost=d;best=p;}
        }
        if(Double.IsInfinity(cost))return Desktop.Fit(new Point(area.Left+107*Zoom,area.Top+202*Zoom),Zoom,false);
        return best;
    }
    void Pose(SnowPose pose,double duration=0){
        if(pose==snowPose&&duration==0)return;
        snowSince=now;
        snowPose=pose;snowUntil=now+duration;snowDraw=0;
    }
    void SnowSay(string text,double seconds){
        snowSaid=now;snowExpires=now+seconds;snowText=text;snowDraw=0;
    }
    void PaintSnow(Ink a){
        SnowArt.Draw(a,snowPose,now,SnowAge,snowLook,snowPitch);
        FlyingCookie(a,true);
        if(now<snowExpires&&snowPose!=SnowPose.Held){
            double height=snowPose==SnowPose.Sleep?-170:snowPose==SnowPose.Dance?-222:-205;
            snow.Bubble(a,snowText,height,Math.Min(Ink.Smooth((now-snowSaid)/.16),Ink.Smooth((snowExpires-now)/.2)));
        }
    }
    void FlyingCookie(Ink a,bool first){
        if(scene!=Duet.Cookie||meeting||sceneAge<1.52||sceneAge>2.42)return;
        double t=Ink.Sat((sceneAge-1.52)/.90);
        if(first!=(t<.5))return;
        Vector gap=(pet.Anchor-snow.Anchor)/Zoom;
        double x=gap.X*t-24*(1-t),y=gap.Y*t-66+25*t-61*4*t*(1-t);
        a.Move(x-(first?0:gap.X),y-(first?0:gap.Y));
        SnowArt.Cookie(a,t);
        a.Star(-15,11,3+2*Ink.Wave(t));a.Pop();
    }
    void PatSnow(){
        StopDuet();
        taps=now-snowLastTap<1.4?taps+1:1;snowLastTap=now;
        bool shy=taps>=3;
        Pose(shy?SnowPose.Shy:SnowPose.Joy,shy?3:2.35);
        if(shy)taps=0;
        SnowSay(shy?"兔兔，掩护我！":random.Next(2)==0?"手心暖暖的。":"再摸，兔兔要吃醋啦。",shy?2.76:2.32);
        autoPlay=now+28;
        if((snow.Anchor-pet.Anchor).Length<270*Zoom&&mode==Act.Idle&&!prefs.Quiet){
            faceLeft=snow.Anchor.X>pet.Anchor.X;
            Set(shy?Act.Love:Act.Wave,2.55);
        }
    }
    void DragSnow(FloatWindow w,bool done){
        StopDuet();snowExpires=0;autoPlay=now+28;
        if(!done){Pose(SnowPose.Held);return;}
        if(route!=null){CancelPatrol();Set(Act.Idle,9);}
        if((snow.Anchor-pet.Anchor).Length<205*Zoom){
            snow.Place(PairSlot(pet.Anchor),Zoom);
            prefs.Snow=snow.Anchor;Save();BeginDuet(Duet.Dance);return;
        }
        if(Overlaps(snow.Anchor))snow.Place(PairSlot(pet.Anchor),Zoom);
        prefs.Snow=snow.Anchor;Save();Pose(SnowPose.Joy,1.7);
        if(!prefs.Quiet)SnowSay("这里也能看见栗子。",2.1);
    }
    void StopDuet(){
        if(!Together)return;
        scene=Duet.None;meeting=false;beat=-1;
        snowExpires=expires=0;autoPlay=now+random.Next(56,97);
        Set(Act.Idle,1.3);Pose(SnowPose.Rest);
    }
    void BeginDuet(Duet kind){
        if(!prefs.ShowSnow)return;
        StopDuet();
        snowExpires=expires=0;lingerUntil=0;
        Set(Act.Idle,40);Pose(SnowPose.Rest);
        scene=kind;sceneAge=0;beat=-1;meeting=true;
        rendezvous=PairSlot(pet.Anchor);
        faceLeft=rendezvous.X>pet.Anchor.X;
    }
    void PlayDuet(double dt){
        if(meeting){
            if(!Approach(rendezvous,420))return;
            meeting=false;
        }
        sceneAge+=dt;
        int phase;
        switch(scene){
            case Duet.Cookie:
                phase=sceneAge<2.42?0:sceneAge<4.94?1:sceneAge<8?2:3;
                if(phase==beat)break;
                if(phase==0){
                    Set(Act.Idle,3);Pose(SnowPose.Present);SnowSay("一人一半，好吗？",1.98);
                }else if(phase==1){
                    Set(Act.Snack,2.6);Pose(SnowPose.Look);Say("两半我都吃完了！",2.34);
                }else if(phase==2){
                    Set(Act.Love,3.1);Pose(SnowPose.Shy);SnowSay("兔兔，记账。",2.7);
                }else{StopDuet();return;}
                break;
            case Duet.Dance:
                phase=sceneAge<1.48?0:sceneAge<3?1:sceneAge<4.6?2:sceneAge<6.8?3:4;
                if(phase==beat)break;
                if(phase==0){Set(Act.Wave,1.6);Pose(SnowPose.Dance);SnowSay("左、右、跳！",1.4);}
                else if(phase<=2){Set(Act.Hop,1.6);Pose(SnowPose.Dance,1.6);}
                else if(phase==3){Set(Act.Love,2.3);Pose(SnowPose.Joy);Say("尾巴也跟上了！",2);}
                else{StopDuet();return;}
                break;
            default:
                phase=sceneAge<2.4?0:sceneAge<24?1:2;
                if(phase==beat)break;
                if(phase==0){Set(Act.Nap,25);Pose(SnowPose.Sleep);SnowSay("嘘，栗子睡着了。",2.15);}
                else if(phase==1)Say("我听见了。",1.9);
                else{StopDuet();return;}
                break;
        }
        beat=phase;
    }
    // Aim one body length ahead on the actual path. At a corner the target
    // stays on the next segment instead of cutting across the workspace.
    Point CompanionRoute(){
        Point p=pet.Anchor;
        foreach(var stop in route){
            Point next=stop.Point;
            if((next-pet.Anchor).Length>193*Zoom){
                double lo=0,hi=1;
                for(int i=0;i<10;i++){
                    double mid=(lo+hi)*.5;
                    if((p+(next-p)*mid-pet.Anchor).Length>193*Zoom)hi=mid;else lo=mid;
                }
                return p+(next-p)*hi;
            }
            p=next;
        }
        return PairSlot(pet.Anchor);
    }
    double moveDelta;
    bool Approach(Point target,double speed){
        Point current=snow.Anchor;
        Vector v=target-current;
        if(v.Length<=.75){
            if(v.Length>0)snow.Place(target,Zoom);
            return true;
        }
        var barrier=Patrol.Obstacle(door.Anchor,Zoom);
        if(Desktop.Area(current)!=Desktop.Area(target)||v.Length>930||Overlaps(current)||
           !Patrol.Clear(current,target,barrier)){
            // A pet on another monitor reappears next to its companion.
            snow.Place(target,Zoom);Pose(SnowPose.Look);
            return true;
        }
        double amount=Math.Min(1,moveDelta*speed/v.Length);
        snowLook=Desktop.Limit(v.X/v.Length,-1,1);
        snowPitch=Desktop.Limit(v.Y/v.Length,-1,1)*.62;
        Pose(SnowPose.Walk);
        Point step=current+v*amount;
        snow.Place(step,Zoom);
        return amount>=1;
    }
    void TickSnow(double delta,bool paused){
        if(!prefs.ShowSnow||hidden)return;
        moveDelta=Math.Min(delta,.075);
        if(!paused){
            if(Together)PlayDuet(moveDelta);
            else if(now>=snowUntil){
                if(route!=null){
                    if(restored){followBoost=now+1.3;restored=false;}
                    var target=CompanionRoute();
                    Point previous=snow.Anchor;
                    bool close=Approach(target,pace*(now<followBoost?2.65:1.7));
                    if(close&&(previous-snow.Anchor).Length<=.75)
                        Pose(mode==Act.Scout?SnowPose.Look:SnowPose.Rest);
                }else{
                    restored=true;
                    if(!prefs.Quiet&&now>=autoPlay&&(mode==Act.Idle||mode==Act.Wave)){
                        BeginDuet(encounters++%2==0?Duet.Cookie:Duet.Dance);
                    }else if(mode==Act.Nap){
                        Pose(SnowPose.Sleep);
                    }else if(mode==Act.Walk){
                        if(TooClose(pet.Anchor,snow.Anchor))Approach(PairSlot(dest),315);
                        else if(snowPose==SnowPose.Walk)Pose(SnowPose.Rest);
                    }else if(mode!=Act.Held){
                        bool arrived=Approach(SnowHome(),245);
                        if(arrived){
                            if(mode==Act.Love||mode==Act.Hop)Pose(SnowPose.Joy);
                            else if(mode==Act.Bug||mode==Act.Mail)Pose(SnowPose.Look);
                            else Pose(SnowPose.Rest);
                        }
                    }
                }
            }
        }
        if(snowPose!=SnowPose.Walk){
            Point target=Together||route!=null||mode==Act.Love?pet.Anchor:Desktop.Cursor();
            double k=Math.Min(1,delta*9);
            snowLook+=k*(Desktop.Limit((target.X-snow.Anchor.X)/(150*Zoom),-1,1)-snowLook);
            snowPitch+=k*(Desktop.Limit((target.Y-snow.Anchor.Y+(Together?0:80*Zoom))/(190*Zoom),-1,1)-snowPitch);
        }
        if(now>=snowDraw||Together){
            snow.Refresh();snowDraw=now+(snowPose==SnowPose.Sleep?.085:snowPose==SnowPose.Rest?.052:.026);
        }
    }
    void ToggleSnow(){
        if(prefs.ShowSnow){
            StopDuet();prefs.ShowSnow=false;snow.Hide();
        }else{
            prefs.ShowSnow=true;
            snow.Place(SnowHome(),Zoom);snow.Show();BeginDuet(Duet.Cookie);
        }
        Save();
    }
}

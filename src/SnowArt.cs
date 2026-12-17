using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal enum SnowPose { Rest, Walk, Joy, Shy, Present, Dance, Sleep, Held, Look }
internal enum Duet { None, Cookie, Dance, Nap }

// Artwork coordinates are those of the vector illustration, with a pivot at each joint.
internal static class SnowArt {
    sealed class Part {
        public BitmapSource Image;
        public Rect Bounds;
    }
    static readonly Dictionary<string,Part> parts=new Dictionary<string,Part>();
    static SnowArt(){
        using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("Snow.layers"))
        using(var r=new BinaryReader(input)){
            while(input.Position<input.Length){
                string name=r.ReadString();
                int x=r.ReadUInt16(),y=r.ReadUInt16();
                using(var bytes=new MemoryStream(r.ReadBytes(r.ReadInt32()))){
                    var pic=new PngBitmapDecoder(bytes,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad).Frames[0];
                    pic.Freeze();
                    parts[name]=new Part{Image=pic,Bounds=new Rect(x,y,2*pic.PixelWidth,2*pic.PixelHeight)};
                }
            }
        }
    }
    static void Layer(Ink a,string id){
        Part part=parts[id];a.d.DrawImage(part.Image,part.Bounds);
    }
    static void Eye(Ink a,bool right,double closure,bool smile,double gaze,double pitch){
        int x=right?495:281;
        if(closure>=.92){
            a.Move(x,415);
            a.Line(smile?"M-53 11 Q-2 -35 52 8":"M-54 -6 Q1 35 55 -5","#411a33",11);
            a.Line(right?"M42 2l19 6":"M-42 1l-19 4","#411a33",7);a.Pop();return;
        }
        a.Move(gaze*7,pitch*6);
        a.Scale(1,1-closure,0,414);Layer(a,right?"clock":"ruby");a.Pop(2);
    }
    public static void Portrait(Ink a){
        Layer(a,"head");Layer(a,"ruby");Layer(a,"clock");Layer(a,"fringe");
        Layer(a,"tassels");Layer(a,"flower");
    }
    public static void Draw(Ink a,SnowPose pose,double time,double age,double gaze,double pitch){
        bool asleep=pose==SnowPose.Sleep,walk=pose==SnowPose.Walk,happy=pose==SnowPose.Joy;
        bool dance=pose==SnowPose.Dance,held=pose==SnowPose.Held;
        double breathe=Ink.Wave(time*(asleep?.28:.53));
        double step=walk?Ink.Wave(age*2.45):0;
        double turn=dance?Ink.Wave(age*.78):0;
        double present=pose==SnowPose.Present?Ink.Smooth(age/.42)*(1-Ink.Smooth((age-1.55)/.52)):0;
        double shy=pose==SnowPose.Shy?Ink.Smooth(age/.39)*(1-Ink.Smooth((age-2.36)/.54)):0;
        double doze=asleep?Ink.Smooth(age/.7):0;
        double jump=dance?Math.Abs(turn)*21:happy?13*Math.Abs(Ink.Wave(age*1.35))*(1-Ink.Smooth(age/1.2)):0;
        if(!held)a.E(0,0,49-jump*.45,5,"#38432A32");
        a.Move(0,-jump-3.3*Math.Abs(step)-(held?7:0));
        a.Scale(.177,.177,0,0);a.Move(-438,-1014);
        a.Turn(2*step+4*turn+(held?7*Ink.Wave(age*.65):0),440,held?220:993);
        a.Scale(1,1-.12*doze,440,1000);
        a.Turn(3*Ink.Wave(.39*time)-4*step-7*turn+gaze*2,704,276);
        Layer(a,"hairBack");a.Pop();
        for(int i=0;i<2;i++){
            double k=i==0?1:-1;
            a.Move(k*step*43+turn*33,-Math.Max(0,k*step)*52+(held?27:0));
            a.Turn(k*step*14+7*turn,420-k*64,957);
            Layer(a,i==0?"leftSandal":"rightSandal");a.Pop(2);
        }
        a.Move(0,4*breathe);Layer(a,"kimono");
        double tilt=2*Ink.Wave(time*.24)+3*gaze+8*doze-7*shy+turn*8+(happy?6:0);
        a.Move(gaze*12,6*breathe+pitch*7+doze*35);
        a.Turn(4+tilt,425,533);Layer(a,"head");
        double blink=1-Ink.Smooth(Math.Abs((time+.36)%4.36-2.07)/.133);
        double close=(asleep||happy||shy>.53)?1:blink;
        Eye(a,false,close,happy||shy>.53,gaze,pitch);
        Eye(a,true,dance&&turn>.4?1:close,happy||dance||shy>.53,gaze,pitch);
        if(happy||dance){
            a.P("M353 505 Q374 517 407 500 Q386 550 353 505Z","#fa8983","#713145",4);
        }
        if(shy>.18||happy){
            a.E(237,478,39,13,"#66ff7984");a.E(538,478,39,13,"#66ff7984");
        }
        Layer(a,"fringe");
        a.Turn(5*Ink.Wave(time*.66)-tilt*.51+step*5,707,245);
        Layer(a,"tassels");a.Pop();Layer(a,"flower");a.Pop(2);
        // Sleeves and the rabbit rise together. The ears have an additional sway.
        a.Move(87*shy+gaze*present*23,-145*shy-present*44+step*10);
        a.Turn(6*shy-4*present,440,712);
        a.Turn(3.5*Ink.Wave(time*.5)+3*step+turn*5,286,662);
        Layer(a,"rabbit");a.Pop();Layer(a,"arms");
        a.Pop(8);
        if(asleep){
            for(int j=0;j<3;j++){
                double u=(age*.32+j*.33)%1;
                a.Alpha(Math.Sin(Math.PI*u));a.Move(-48-18*u,-110-61*u);a.Turn(-12,0,0);
                a.Scale(.55+u,.55+u,0,0);
                a.Line("M-5 -6H5L-5 6H5","#612d43",5);a.Line("M-5 -6H5L-5 6H5","#fff1db",2.8);a.Pop(4);
            }
        }
        if(happy||dance||shy>.3){
            for(int j=0;j<4;j++){
                double u=(age*.6+j*.25)%1;
                a.Alpha(Math.Sin(Math.PI*u));a.Move((j%2==0?1:-1)*(60+u*23),-98-75*u);
                a.Turn(35*Ink.Wave(u+j*.4),0,0);
                a.P("M0 8C-16 -2 -6 -11 0 -5 C7 -12 15 -1 0 8Z","#ffafaa/#f76983","#91304e",1.6);
                a.Pop(3);
            }
        }
        if(pose==SnowPose.Look){a.Star(70,-150,8+2*breathe);a.Star(81,-126,5-breathe);}
    }
    public static void Cookie(Ink a,double t){
        a.Turn(t*410,0,0);
        a.E(0,0,14,14,"#ffe39e/#e7993c","#5e2f24",2.7);
        a.Line("M-10 -3Q-6 -12 4 -10","#fff6c5",2.6);
        a.E(-5,1,2.6,2.4,"#75362b");a.E(4,-6,2.5,2.3,"#733429");
        a.E(5,5,2.8,2.7,"#80362b");a.E(-4,8,1.9,1.8,"#743929");a.Pop();
    }
}

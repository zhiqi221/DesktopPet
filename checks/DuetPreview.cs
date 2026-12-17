using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
internal static class DuetPreview {
    const int W=526,H=297;
    static BitmapSource Frame(double t){
        var v=new DrawingVisual();
        using(var dc=v.RenderOpen()){
            Ink a=new Ink(dc);
            a.R(0,0,W,H,0,"#f9d9d1/#fff1dd/#fff7e4");
            a.E(326,117,91,91,"#fffbec");
            a.P("M0 196 Q19 149 60 164 Q99 147 118 181 Q153 149 201 185 Q223 195 251 186 Q312 147 355 179 Q383 142 426 161 Q471 138 526 166 V297H0Z","#eec6c1");
            a.P("M0 207 Q97 187 176 224 Q258 202 364 218 Q475 192 526 203 V297H0Z","#fffcf4");
            a.P("M0 266 Q129 227 220 241 Q353 257 526 238V297H0Z","#f7dcd1");
            a.Line("M-5 90 Q49 76 75 34 L105 -8 M57 56 Q62 24 39 -2 M72 40 Q103 28 142 19 M533 24 Q476 80 434 77 M485 61 Q459 46 464 12","#7d4252",5);
            foreach(Point f in new[]{new Point(16,84),new Point(37,68),new Point(55,37),new Point(76,29),new Point(103,27),new Point(131,18),new Point(452,75),new Point(478,53),new Point(459,28),new Point(513,40)}){
                a.Move(f.X,f.Y);
                for(int j=0;j<5;j++){
                    a.Turn(j*72,0,0);a.E(0,-7,5,7,"#fff8ef/#f9a7ad","#d9808a",.85);a.Pop();
                }
                a.E(0,0,3,3,"#ffcd67");a.Pop();
            }
            for(int j=0;j<15;j++){
                double p=(t/8+j*.37)%1;
                a.Move(j*53%W+Ink.Wave(p+j*.1)*13,p*326-15);
                a.Turn(360*p+43*j,0,0);
                a.P("M0 6Q-9 0 -3 -5 L0 -4Q7 -7 0 6","#ffd8df/#f9999f");a.Pop(2);
            }
            a.Move(404,143);DoorArt.Draw(dc,t,0,0);a.Pop();
            SnowPose pose=t<2.42?SnowPose.Present:t<4.94?SnowPose.Look:SnowPose.Shy;
            Act act=t<2.42?Act.Idle:t<4.94?Act.Snack:Act.Love;
            double age=t<2.42?t:t<4.94?t-2.42:t-4.94;
            a.Move(131,258);a.Scale(1.12,1.12,0,0);SnowArt.Draw(a,pose,t,age,1,0);a.Pop(2);
            a.Move(305-92,258-164);new ChestnutArt(dc).Draw(act,t,age,false,-1,0);a.Pop();
            if(t>=1.52&&t<2.42){
                double f=(t-1.52)/.9;
                a.Move(104+201*f,184+33*f-260*f*(1-f));SnowArt.Cookie(a,f);
                a.Star(-15,12,5);a.Pop();
            }
            string text=t<2.42?"一人一半，好吗？":t<4.94?"两半我都吃完了！":"兔兔，记账。";
            double max=t<2.42?2.08:t<4.94?2.34:2.75;
            double opacity=Ink.Smooth(age/.16)*Ink.Smooth((max-age)/.2);
            if(opacity>0){
                a.Alpha(opacity);a.Move(t>=2.42&&t<4.94?296:182,34);
                double w=Ink.Label(text,18,"#522039").Width+40;
                a.R(-w/2,-21,w,42,21,"#fffdf5","#552435",2.4);
                a.Move(t>=2.42&&t<4.94?7:-30,20);
                a.P("M-9 -1L0 10L9 -1","#fffdf5");a.Line("M-9 0L0 10L9 0","#552435",2.4);a.Pop();
                a.Text(text,0,-1,18,"#552435");a.Pop(2);
            }
        }
        var bmp=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);bmp.Render(v);bmp.Freeze();return bmp;
    }
    [STAThread] public static void Main(string[] args){
        var v=new DrawingVisual();
        using(var dc=v.RenderOpen()){
            Ink a=new Ink(dc);a.R(0,0,1052,988,0,"#eedada");
            double[] phases={1.1,1.98,3.61,6.21};
            for(int i=0;i<4;i++)dc.DrawImage(Frame(phases[i]),new Rect(i%2*W,i/2*H,W,H));
            for(int i=0;i<9;i++){
                a.Move(100+203*(i%5),778+186*(i/5));
                SnowArt.Draw(a,(SnowPose)i,1.13,.94,.33,.1);a.Pop();
            }
            a.Move(978,942);a.Scale(.63,.63,0,0);SnowArt.Draw(a,SnowPose.Rest,1.32,.75,0,0);a.Pop(2);
        }
        var bmp=new RenderTargetBitmap(1052,988,96,96,PixelFormats.Pbgra32);bmp.Render(v);
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
        using(var f=File.Create("checks/duet-proof.png"))png.Save(f);
        if(args.Length>0)Preview.Save("雪兔和栗子.gif",W,H,133,6,Frame);
    }
}

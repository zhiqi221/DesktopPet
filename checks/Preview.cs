using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// Standalone WPF preview, compiled with Ink.cs, ChestnutArt.cs, DoorArt.cs.
internal static class Preview
{
    const int Width=464, Height=306, Frames=150, Delay=6;

    static double Fade(double t, double begin, double end, double length=.21) {
        return Ink.Smooth((t-begin)/length)*Ink.Smooth((end-t)/length);
    }
    internal static void Say(Ink a,string text,double x,double y,double visibility,double offset) {
        if(visibility<=0) return;
        double w=Ink.Label(text,19,Ink.Edge).Width+40;
        a.Move(x,y+(1-visibility)*6);
        a.Alpha(visibility);
        a.Scale(.92+.08*visibility,.92+.08*visibility,0,0);
        a.R(-w/2, -18, w,44,20,"#21633716");
        a.R(-w/2, -22, w,44,20,"#FFFFF7",Ink.Edge,2.4);
        a.Move(offset,21);
        a.P("M-11 -1 L-5 10 Q-4 12 -2 10 L9 -1","#FFFFF7",Ink.Edge,2.4);
        a.R(-10,-4,18,5,1,"#FFFFF7");
        a.Pop();
        a.Text(text,0,-1,19,Ink.Edge);
        a.Pop(3);
    }
    internal static void Tuft(Ink a,double x,double y,double scale) {
        a.Move(x,y);
        a.Scale(scale,Math.Abs(scale),0,0);
        a.P("M0 0 Q-13 0 -13 -11 Q-4 -10 -2 -3 Q-4 -16 3 -18 Q7 -13 3 -5 Q9 -13 15 -8 Q12 0 0 0Z", "#91BF73");
        a.Pop(2);
    }
    internal static void Daisy(Ink a, double x,double y,double scale) {
        a.Move(x,y);
        a.Scale(scale,scale,0,0);
        for(int i=0; i<5; ++i) {
            a.Turn(i*72+10,0,0); a.E(0,-4.5,3.1,4.4,"#FFFEF0"); a.Pop();
        }
        a.E(0,0,3,3,"#EFA83D");
        a.Pop(2);
    }
    static void Background(Ink a) {
        a.R(0,0,Width,Height,0,"#ECF4DA");
        a.E(369,120,88,88,"#FFF8D5");
        a.P("M0 193 Q7 176 24 180 Q37 155 72 169 Q99 146 124 189 Q137 165 160 177 Q195 143 209 176 Q246 164 261 195 Q291 187 317 214 Q333 151 381 184 Q405 156 430 167 Q449 139 464 155 V275 H0Z","#D4EAB9");
        a.P("M0 213 Q37 190 68 223 Q127 207 194 217 Q245 193 275 214 Q348 216 394 209 Q431 186 464 197 V260 H0Z","#C5E0A0");
        a.P("M0 239 Q51 215 119 229 Q173 217 239 230 Q288 211 375 229 Q421 215 464 227 V306 H0Z", "#E9EFB9");
        a.P("M-3 296 Q13 271 117 265 Q227 251 388 257 Q320 271 273 275 Q241 284 269 306 H0Z","#FFF0BB");
        a.E(234,263,176,10,"#2AB67538");
        a.E(226,264,102,5,"#23B67538");
        Tuft(a,37,244,.8); Tuft(a,439,234,-.8);
        Tuft(a,296,296,-.68); Tuft(a,19,288,1.1);
        Daisy(a,33,282,.87); Daisy(a,52,288,.5);
        Daisy(a,414,280,.7); Daisy(a,426,288,.5);
        Daisy(a,43,221,.51); Daisy(a,239,215,.57);
        a.E(424,252,5,2,"#B9D288"); a.E(415,257,3,1.8,"#B9D288");
        a.E(70,278,5,2.3,"#EDCF91"); a.E(82,275,3,1.6,"#EDCF91");
        a.E(178,290,4,1.8,"#EDCF91"); a.E(169,296,6,2.1,"#EDCF91");
        a.E(366,285,6,2,"#CEDD8F");
        a.E(36,107,4.5,4.5,"#FFFFE9"); a.E(420,127,4,4,"#FFFFE9");
        a.E(398,65,3,3,"#FFFFE9"); a.E(272,59,3,3,"#FFFFE9");
    }
    static double Knock(double t,double start) {
        double p=Ink.Sat((t-start)/.2);
        return Math.Sin(Math.PI*2*p)*(1-p);
    }
    static BitmapSource Render(double t) {
        var v=new DrawingVisual();
        using(var d=v.RenderOpen()){
            var a=new Ink(d);
            Background(a);
            double open=Fade(t,6.36,8.66,.42), hover=Fade(t,5.45,8.7,.3);
            double knock=Knock(t,5.74)+Knock(t,6.05);
            a.Move(344-55*1.43,261-118*1.43);
            a.Turn(knock*4.5,55*1.43,118*1.43);
            a.Scale(1.43,1.43,0,0);
            DoorArt.Draw(d,t,hover,open);
            a.Pop(3);
            if(open>0) {
                a.Star(428,131,open*(8+Ink.Wave(t*1.4)*2));
                a.Star(418,113,open*(5-Ink.Wave(t*1.4)));
                a.Star(266,121,open*(7+Ink.Wave(t*1.4)*2));
            }
            a.Move(138-92*1.12,261-164*1.12);
            a.Scale(1.12,1.12,0,0);
            Act action=Act.Wave; double start=0;
            if(t>=1.72){action=Act.Idle;start=1.72;}
            if(t>=2.09){action=Act.Bug;start=2.09;}
            if(t>=4.78){action=Act.Idle;start=4.78;}
            if(t>=5.27){action=Act.Hop;start=5.27;}
            if(t>=6.65){action=Act.Love;start=6.65;}
            if(t>=8.52){action=Act.Idle;start=8.52;}
            double look=Fade(t,4.62,8.92,.45);
            new ChestnutArt(d).Draw(action,t,t-start,false,look,-.16*look);
            a.Pop(2);
            Say(a,"我叫栗子，住 33 号。",159,39,Fade(t,-.25,1.94),-47);
            Say(a,"这只 bug 说它是特性。",159,39,Fade(t,2.22,4.98),-48);
            Say(a,"咚咚，三三在吗？",312,39,Fade(t,5.05,6.65),-70);
            Say(a,"在呀！",342,43,Fade(t,6.75,8.67),12);
            Say(a,"我叫栗子，住 33 号。",159,39,Fade(t,8.74,10),-47);
        }
        var bmp=new RenderTargetBitmap(Width,Height,96,96,PixelFormats.Pbgra32);
        bmp.Render(v);
        bmp.Freeze();
        return bmp;
    }

    [STAThread] public static void Main(string[] args) {
        Save(args.Length>0 ? args[0] : "栗子预览.gif",Width,Height,Frames,Delay,Render);
    }

    // Make a consistent palette across all frames and save only changed pixels.
    static readonly byte[] cache=new byte[1<<24];
    static readonly Color[] colors=new Color[256];
    static void GeneratePalette(int Width,int Height,Func<double,BitmapSource> Render) {
        var samples=new DrawingVisual();
        using(var d=samples.RenderOpen()) {
            double[] times={0,2.84,5.96,7.34};
            for(int i=0;i<times.Length;i++)
                d.DrawImage(Render(times[i]),new Rect(0,i*Height,Width,Height));
        }
        var all=new RenderTargetBitmap(Width,Height*4,96,96,PixelFormats.Pbgra32);
        all.Render(samples);
        var pal=new BitmapPalette(all,255);
        for(int i=0;i<255;i++) colors[i+1]=pal.Colors[i%pal.Colors.Count];
    }
    static byte Index(int pixel) {
        int key=pixel&0xffffff;
        byte result=cache[key];
        if(result!=0) return result;
        int best=int.MaxValue;
        for(int i=1;i<256;i++) {
            int r=(key>>16)-colors[i].R,g=((key>>8)&255)-colors[i].G,b=(key&255)-colors[i].B;
            int dist=3*r*r+4*g*g+2*b*b;
            if(dist<best){best=dist;result=(byte)i;if(dist==0) break;}
        }
        return cache[key]=result;
    }
    static byte[] Encode(byte[] pixels) {
        var codes=new Dictionary<int,int>(4096);
        var stream=new MemoryStream();
        int width=9,bits=0,word=0;
        Action<int> write=delegate(int code) {
            word|=code<<bits; bits+=width;
            while(bits>=8){stream.WriteByte((byte)word); bits-=8; word>>=8;}
        };
        write(256);
        int p=pixels[0];
        for(int i=1;i<pixels.Length;i++) {
            int pair=p*256+pixels[i],known;
            if(codes.TryGetValue(pair,out known)){p=known;continue;}
            write(p);
            int next=258+codes.Count;
            if(next==4096){write(256);codes.Clear();width=9;}
            else {
                if(next==(1<<width))width++;
                codes.Add(pair,next);
            }
            p=pixels[i];
        }
        write(p);
        if(258+codes.Count==(1<<width)&&width<12)width++;
        write(257);
        if(bits>0)stream.WriteByte((byte)word);
        return stream.ToArray();
    }
    public static void Save(string path,int Width,int Height,int Frames,int Delay,Func<double,BitmapSource> Render) {
        Array.Clear(cache,0,cache.Length);
        GeneratePalette(Width,Height,Render);
        using(var f=new BinaryWriter(File.Create(path))) {
            f.Write(Encoding.ASCII.GetBytes("GIF89a"));
            f.Write((ushort)Width);f.Write((ushort)Height);
            f.Write(new byte[]{247,0,0});
            foreach(var c in colors){f.Write(c.R);f.Write(c.G);f.Write(c.B);}
            f.Write(new byte[]{33,255,11});
            f.Write(Encoding.ASCII.GetBytes("NETSCAPE2.0"));
            f.Write(new byte[]{3,1,0,0,0});
            var rgb=new int[Width*Height];
            var previous=new byte[rgb.Length];
            var diff=new byte[rgb.Length];
            for(int i=0;i<Frames;i++) {
                Render(i*Delay*.01).CopyPixels(rgb,Width*4,0);
                int left=Width,top=Height,right=0,bottom=0;
                for(int k=0;k<rgb.Length;k++) {
                    byte ink=Index(rgb[k]);
                    if(previous[k]==ink) {diff[k]=0;continue;}
                    int x=k%Width,y=k/Width;
                    if(x<left)left=x;if(x>right)right=x;
                    if(y<top)top=y;if(y>bottom)bottom=y;
                    previous[k]=diff[k]=ink;
                }
                if(left==Width){left=top=right=bottom=0;}
                int w=right-left+1,h=bottom-top+1;
                var pixels=new byte[w*h];
                for(int y=0;y<h;y++) Array.Copy(diff,(top+y)*Width+left,pixels,y*w,w);
                f.Write(new byte[]{33,249,4,5,(byte)Delay,0,0,0,44});
                f.Write((ushort)left);f.Write((ushort)top);f.Write((ushort)w);f.Write((ushort)h);
                f.Write(new byte[]{0,8});
                var data=Encode(pixels);
                for(int k=0;k<data.Length;k+=255){
                    int n=Math.Min(255,data.Length-k);f.Write((byte)n);f.Write(data,k,n);
                }
                f.Write((byte)0);
            }
            f.Write((byte)59);
        }
    }
}

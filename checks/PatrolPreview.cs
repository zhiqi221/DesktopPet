// Build with /main:PatrolPreview, checks/Preview.cs, Ink.cs, ChestnutArt.cs and DoorArt.cs.
using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static class PatrolPreview {
    const int Width=580, Height=310;
    const string Route="M365 258 H130 Q74 258 74 203 V162 Q74 107 130 107 H421 C493 107 458 126 405 144 Q365 158 365 216 Z";
    static double Fade(double t,double start,double end){
        return Ink.Smooth((t-start)/.18)*Ink.Smooth((end-t)/.18);
    }
    static void Garden(Ink a){
        a.R(0,0,Width,Height,0,"#F2F6D5/#DFEDB8");
        a.P("M0 31 Q60 69 131 56 T263 65 Q418 37 580 71 V310 H0Z","#E3EFBC");
        a.P("M0 58 Q53 85 155 72 Q235 59 316 84 Q469 62 580 100 V310 H0Z","#D4E8A9");
        a.Line(Route,"#C1DC94",69);
        a.Line(Route,"#FFEDBC",61);
        a.Line("M365 262 Q440 260 514 257","#FFEDBC",58);
        a.Line("M39 239 Q51 279 102 287 M203 81 H237 M326 135 H356 M146 284 H189 M54 148 Q73 99 123 92","#FFF7D8",4);
        a.Line("M497 118 Q500 147 447 157 M60 239 Q78 266 123 266 M271 254 L307 254","#F4D99F",3);
        for(int i=0;i<86;i++){
            double x=7+(i*183%571),y=7+(i*251%305);
            if(Ink.G(Route).StrokeContains(Ink.Outline("#FFFFFF",50),new Point(x,y)))
                a.E(x,y,2+i%3,1.3,"#EACF94");
        }
        var tufts=new[]{new Point(15,90),new Point(127,38),new Point(262,53),
            new Point(407,43),new Point(562,129),new Point(423,214),new Point(326,306),
            new Point(138,190),new Point(223,222),new Point(13,293),new Point(540,305),
            new Point(286,158),new Point(30,34),new Point(152,307)};
        for(int i=0;i<tufts.Length;i++) {
            Point p=tufts[i];double scale=.6+.14*(i%4);
            Preview.Tuft(a,p.X,p.Y,(i%2==0?1:-1)*scale);
            if(i%3==0||i%4==0) {
                double x=p.X+(p.X>400?-16:16);
                Preview.Daisy(a,x,p.Y-4,.86);
                Preview.Daisy(a,x+(p.X>400?-13:13),p.Y-13,.57);
            }
        }
        a.E(212,45,5,2,"#B9D68B");a.E(221,40,3,1.6,"#B9D68B");
        a.E(441,63,4,2,"#B9D68B");a.E(473,184,3,2,"#B9D68B");
        a.E(150,222,4.5,2,"#B9D68B");a.E(161,219,2,1.8,"#B9D68B");
        a.E(199,173,3,1.5,"#B9D68B");a.E(210,178,4,2.2,"#B9D68B");
        Preview.Daisy(a,185,159,.76);Preview.Daisy(a,175,167,.47);
        Preview.Daisy(a,372,45,.72);Preview.Daisy(a,353,51,.49);
        Preview.Daisy(a,548,96,.86);Preview.Daisy(a,558,88,.54);
        Preview.Daisy(a,23,207,.71);Preview.Daisy(a,34,201,.43);
    }
    static void Biscuit(Ink a,double t){
        double size=Fade(t,1.91,9.40);
        if(size<.01)return;
        double step=Ink.Smooth((t-3.1)/5.94);
        a.Move(237+124*step,189+38*step);
        a.Scale(size,size,0,0);
        ChestnutArt.Biscuit(a,t);
        a.Pop(2);
    }
    static BitmapSource Render(double t) {
        var v=new DrawingVisual();
        using(var d=v.RenderOpen()){
            var a=new Ink(d);Garden(a);
            a.Move(502-55*1.12,259-118*1.12);a.Scale(1.12,1.12,0,0);
            DoorArt.Draw(d,t,0,0);a.Pop(2);
            double u;
            // Stop at the left checkpoint, then continue along the same arc.
            if(t<2.8)u=.341*Ink.Smooth((t-.15)/2.65);
            else if(t<5.4)u=.341;
            else u=.341+.659*Ink.Smooth((t-5.4)/3.98);
            Point pt,tangent;
            RouteGeometry.GetPointAtFractionLength(u,out pt,out tangent);
            bool flip=t>=2.65&&t<7.89;
            Act mode=Act.Walk;double age=t;
            if(t<.15)mode=Act.Idle;
            else if(t>=2.8&&t<5.4){mode=Act.Scout;age=t-2.8;}
            else if(t>=9.38&&t<11.2){mode=Act.Snack;age=t-9.38;}
            else if(t>=11.2)mode=Act.Idle;
            if(t<7.92)Biscuit(a,t);
            a.Move(pt.X-92*.62,pt.Y-164*.62);a.Scale(.62,.62,0,0);
            new ChestnutArt(d).Draw(mode,t,age,flip,mode==Act.Walk?tangent.X:0,tangent.Y*.5);
            a.Pop(2);
            if(t>=7.92)Biscuit(a,t);
            Preview.Say(a,"报告！发现可疑饼干。",221,82,Fade(t,2.84,5.39),-84);
            Preview.Say(a,"证据已销毁。",306,122,Fade(t,9.42,11.32),45);
        }
        var bmp=new RenderTargetBitmap(Width,Height,96,96,PixelFormats.Pbgra32);bmp.Render(v);bmp.Freeze();
        return bmp;
    }
    static readonly PathGeometry RouteGeometry=Ink.G(Route).GetFlattenedPathGeometry();
    [STAThread] public static void Main(string[] args){
        Preview.Save(args.Length>0?args[0]:"栗子巡逻.gif",Width,Height,163,7,Render);
    }
}

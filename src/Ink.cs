using System;
using System.Globalization;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

// All artwork uses local DIP coordinates. Keep the immutable parts between frames.
internal sealed class Ink
{
    public readonly DrawingContext d;
    public const string Edge = "#49292B";
    static readonly Dictionary<string,Brush> brushes = new Dictionary<string,Brush>();
    static readonly Dictionary<string,Geometry> shapes = new Dictionary<string,Geometry>();
    static readonly Dictionary<string,Pen> pens = new Dictionary<string,Pen>();
    static readonly Dictionary<string,FormattedText> labels = new Dictionary<string,FormattedText>();
    public Ink(DrawingContext target) { d=target; }
    public static double Sat(double x) {return Math.Max(0,Math.Min(x,1));}
    public static double Smooth(double x) {x=Sat(x);return x*x*(3-2*x);}
    public static double Wave(double t) { return Math.Sin(t*Math.PI*2); }
    static Color ColorOf(string c) {return (Color)ColorConverter.ConvertFromString(c);}
    public static Brush B(string color)
    {
        if (color==null) return null;
        Brush b;
        if(!brushes.TryGetValue(color,out b)){
            string[] parts=color.Split('/');
            if(parts.Length==1) b=new SolidColorBrush(ColorOf(color));
            else{
                var grad=new LinearGradientBrush();
                grad.StartPoint=new Point(.34,0);grad.EndPoint=new Point(.64,1);
                for(int i=0;i<parts.Length;i++)grad.GradientStops.Add(new GradientStop(ColorOf(parts[i]),i/(parts.Length-1.0)));
                b=grad;
            }
            b.Freeze();brushes[color]=b;
        }
        return b;
    }
    public static Pen Outline(string c,double w)
    {
        if(c==null || w<=0) return null;
        Pen p;string key=c+w.ToString(CultureInfo.InvariantCulture);
        if(!pens.TryGetValue(key,out p)){
            p=new Pen(B(c),w){ StartLineCap=PenLineCap.Round, EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round };
            p.Freeze();pens[key]=p;
        }
        return p;
    }
    public static Geometry G(string s)
    {
        Geometry g;
        if(!shapes.TryGetValue(s,out g)){g=Geometry.Parse(s);g.Freeze();shapes[s]=g;}
        return g;
    }
    public void P(string s,string fill,string stroke=null,double width=3.2) {d.DrawGeometry(B(fill),Outline(stroke,width),G(s));}
    public void Line(string s,string stroke=Edge,double width=2.4) {P(s,null,stroke,width);}
    public void E(double x,double y,double rx,double ry,string fill,string stroke=null,double w=3.2){
        d.DrawEllipse(B(fill),Outline(stroke,w),new Point(x,y),rx,ry);
    }
    public void R(double x,double y,double w,double h,double r,string fill,string stroke=null,double weight=2.4) {
        d.DrawRoundedRectangle(B(fill),Outline(stroke,weight),new Rect(x,y,w,h),r,r);
    }
    public void Move(double x,double y) { d.PushTransform(new TranslateTransform(x,y)); }
    public void Turn(double a,double x,double y) { d.PushTransform(new RotateTransform(a,x,y)); }
    public void Scale(double x,double y,double ox,double oy) {d.PushTransform(new ScaleTransform(x,y,ox,oy));}
    public void Alpha(double a){d.PushOpacity(Sat(a));}
    public void Pop(int count=1) {while(count-->0)d.Pop();}
    public static FormattedText Label(string text,double size,string color,bool bold=true)
    {
        string key=text+"|"+size+"|"+color+"|"+bold;
        FormattedText ft;
        if(!labels.TryGetValue(key,out ft)){
            ft=new FormattedText(text,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,
              new Typeface(new FontFamily("Microsoft YaHei UI, Segoe UI"),FontStyles.Normal,bold?FontWeights.Bold:FontWeights.Normal,FontStretches.Normal),size,B(color),1.0);
            if(labels.Count>150)labels.Clear();
            labels[key]=ft;
        }
        return ft;
    }
    public void Text(string text,double x,double y,double size,string color,bool bold=true){
        var ft=Label(text,size,color,bold);d.DrawText(ft,new Point(x-ft.Width/2,y-ft.Height/2));
    }
    public void Star(double x,double y,double r,string c="#FFDF73"){
        Move(x,y);Scale(r*.1,r*.1,0,0);
        P("M0 -10 Q1 -1 8 0 Q1 1 0 10 Q-1 1 -8 0 Q-1 -1 0 -10Z",c,"#9E5127",1.45);
        Pop(2);
    }
}

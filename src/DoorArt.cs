using System;
using System.Windows;
using System.Windows.Media;

// 110 x 124 DIPs, with the doorstep resting at y=118.
public static class DoorArt
{
    private const string Ink = "#482A29";
    private static readonly DrawingGroup Arch = Paint(PaintArch);
    private static readonly DrawingGroup Door = Paint(PaintDoor);
    private static readonly DrawingGroup Garden = Paint(PaintGarden);
    private static readonly DrawingGroup Lantern = Paint(PaintLantern);
    private static readonly DrawingGroup Glow = Paint(PaintGlow);
    private static readonly DrawingGroup Star = Paint(PaintStar);

    private static DrawingGroup Paint(Action<DrawingContext> paint)
    {
        DrawingGroup art = new DrawingGroup();
        using (DrawingContext d = art.Open()) paint(d);
        art.Freeze();
        return art;
    }

    private static Color C(string s) { return (Color)ColorConverter.ConvertFromString(s); }
    private static Brush B(string s) { return s == null ? null : new SolidColorBrush(C(s)); }
    private static Brush G(string top, string bottom)
    {
        return new LinearGradientBrush(C(top), C(bottom), 90);
    }

    private static Pen Line(string color, double w)
    {
        if (w <= 0) return null;
        return new Pen(B(color), w) {
            StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round,
            LineJoin = PenLineJoin.Round
        };
    }

    private static void Path(DrawingContext d, string path, object fill, double w=0, string stroke=Ink)
    {
        d.DrawGeometry(fill as Brush ?? B((string)fill), Line(stroke, w), Geometry.Parse(path));
    }

    private static void Oval(DrawingContext d, double x, double y, double rx, double ry, object fill, double w=0, string stroke=Ink)
    {
        d.DrawEllipse(fill as Brush ?? B((string)fill), Line(stroke, w), new Point(x,y), rx,ry);
    }

    private static void PaintArch(DrawingContext d)
    {
        Oval(d, 55, 116.8, 52, 5.6, "#35482A29");
        Oval(d, 55, 115.4, 47, 4.2, "#58482A29");
        Path(d, "M12,111 Q15,102 14,62 C13,30 32,16 54,16 C81,16 96,35 96,60 Q95,101 99,111 Z",
            G("#C98953","#754036"), 3.3);
        Path(d, "M18,97 L18,62 Q17,34 38,25 M84,34 Q92,42 92,62 L92,80", null, 2.4, "#EBB574");
        Path(d, "M19,106 Q22,93 20,84 M91,84 Q88,92 92,104 M87,47 Q90,51 90,63", null, 1.5, "#60312A");
        Path(d, "M21,109 L21,61 C21,39 35,27 54,27 C75,27 89,41 89,61 L89,109 Z",
            "#693C30", 2.3);
        Path(d, "M24,109 L24,62 C24,43 36,30 54,30 C72,30 86,43 86,62 L86,109 Z",
            G("#FFAC39","#FFFBD1"), 2.5);
        Path(d, "M27,106 V61 C27,47 38,34 54,34 C71,34 83,47 83,61 V106 Z",
            G("#FFDA69","#FFFFEB"));
        Path(d, "M27,101 V81 L69,38 Q75,42 78,48 Z M46,107 L83,70 V79 L55,107 Z", "#55FFFFFF");
    }

    private static void PaintDoor(DrawingContext d)
    {
        Path(d, "M24,109 L24,62 C24,43 36,30 54,30 C72,30 86,43 86,62 L86,109 Z",
            G("#FFBE61","#DB703B"), 2.8);
        Path(d, "M25.5,62 C25.5,45 36,31.5 54,31.5 C71,31.5 84.5,44 84.5,62 L84.5,108 H25.5 Z M28,64 V104 H82 V64 C82,47 69,37 54,37 C38,37 28,48 28,64 Z",
            "#5580301D");
        Path(d, "M40,35 V107 H54 V32 Q46,32 40,35 M71,37 Q84,46 84,61 V107 H71 Z", "#24FFF0A5");
        Path(d, "M39,37 V107 M55,32 V107 M71,37 V107", null, 2, "#A74B2D");
        Path(d, "M41,38 V107 M57,33 V107 M73,39 V107", null, 1.2, "#FFCB7C");
        Path(d, "M33,56 Q32,61 33,73 M31,85 Q32,80 32,76 M48,72 C48,82 45,81 45,90 Q45,96 47,100 M50,94 Q48,90 50,87 M63,103 Q60,96 63,92 M76,48 Q80,52 79,62 M76,94 V99",
            null, 1.55, "#C56837");
        // Two wrought-iron straps and their rivets.
        for (int i = 0; i < 2; i++) {
            d.PushTransform(new TranslateTransform(0, i*41));
            Path(d, "M24,54 Q25,52 27,53 L35,54 Q40,57 35,60 L24,61 Z", G("#867065","#573D38"), 2.2);
            Oval(d, 33,57,1.55,1.55,"#FFDB83");
            d.Pop();
        }
        // The enamel plate uses drawn numerals so its size is independent of local fonts.
        Path(d, "M39,54 L54,39 L70,54", null, 2.2);
        Oval(d,54,40,2.8,2.8,"#FFDC7D",1.7);
        d.DrawRoundedRectangle(B("#609B3A1F"),null,new Rect(35,51,41,25),8,8);
        d.DrawRoundedRectangle(G("#FFFFDC","#FFDB8F"),Line(Ink,2.6),new Rect(34.5,48.5,41,24),7,7);
        Path(d, "M38,55 Q38,52 42,52 H68", null, 2.1, "#FFFFFF");
        for (int i = 0; i < 2; i++) {
            d.PushTransform(new TranslateTransform(13*i,0));
            Path(d, "M44,56 C46,52 53,53 52,57.3 Q51.5,60.5 47,60 C54.7,59.7 53.2,68.3 47.5,67 Q45,66.8 43.8,64.9", null,3.3);
            d.Pop();
        }
        Oval(d,39,60.5,1.2,1.2,"#B97843");
        Oval(d,71,60.5,1.2,1.2,"#B97843");
        // Sunlit brass knob.
        Oval(d,72.6,88.6,8,7,"#619C3B21");
        Oval(d,71.5,85,7.6,7.6,"#A4542F",2.2);
        Oval(d,70,83.6,6.6,6.4,G("#FFF19B","#F3A127"),2.3);
        Oval(d,68.1,81.7,2.3,1.8,"#FFFCE3");
    }

    private static void PaintGarden(DrawingContext d)
    {
        Path(d, "M16,115 L20,109 Q21,107 25,107 H85 Q89,107 90,110 L94,115 Q95,118 90,118 H19 Q15,118 16,115 Z", G("#FFDF9B","#B97951"), 2.7);
        Path(d, "M24,110 H84 M20,113 H90", null, 1.8, "#FFEDBE");
        Path(d, "M37,108 L35,112 V117 M72,108 L74,112 V117", null, 1.6, "#915B44");
        // Overhanging leafy eaves, casting a narrow cool shadow on the lintel.
        Path(d, "M15,46 Q20,28 34,21 L79,24 Q91,28 95,49 Q83,48 79,39 Q69,41 64,34 Q55,38 47,33 Q38,40 31,37 Q26,45 15,46 Z", "#72482A29");
        Path(d, "M10,41 Q10,29 21,26 Q19,16 33,16 Q37,6 50,10 Q61,0 72,13 Q83,10 86,21 Q95,21 96,31 Q103,37 100,45 Q89,46 84,36 Q75,39 68,30 Q58,34 51,28 Q43,36 34,32 Q27,42 21,38 Q15,44 10,41 Z",
            G("#9FDB72","#399566"), 3);
        Path(d, "M15,36 Q17,29 26,29 Q23,19 35,20 Q38,11 51,15 Q60,4 70,17 Q79,14 82,22", null,3.5,"#D7F18D");
        Path(d, "M25,33 Q31,33 33,27 M57,23 Q64,27 68,23 M89,30 Q89,34 95,38", null,2.2,"#337E59");
        Path(d, "M38,24 Q29,15 24,12 Q36,6 42,19 Q44,6 57,3 Q55,16 46,23 Z", G("#C7EC78","#68B763"), 2.4);
        Path(d, "M34,16 L41,23 M46,18 L50,13",null,1.7,"#4E9556");
        Oval(d,39,25,4.3,4.3,"#F45642",2);
        Oval(d,47,23,4.2,4.2,"#FF7C49",2);
        Oval(d,38,23.4,1.2,1.2,"#FFFBD3");
        Oval(d,46,21.6,1.2,1.2,"#FFFBD3");
        // Moss, a tiny toadstool and two bushes beside the doorstep.
        Path(d, "M6,116 Q2,111 7,106 Q5,98 15,100 Q20,95 23,104 Q32,104 30,114 Q26,118 6,116 Z", G("#B6DD69","#4A9A5A"),2.5);
        Path(d, "M9,108 Q11,104 14,105 M19,111 Q20,107 23,108",null,2.1,"#DCE98A");
        Path(d, "M84,116 Q81,112 88,107 Q78,99 82,94 Q92,92 94,103 Q95,91 105,91 Q108,102 100,105 Q109,104 107,113 Q102,118 84,116 Z",G("#ABE371","#439C68"),2.6);
        Path(d, "M95,113 L88,101 M96,109 L101,98 M98,113 L103,110",null,1.9,"#367E58");
        Path(d, "M77,113 L80,104 H86 L89,113 Q86,119 77,115 Z","#FFF0C6",2.2);
        Path(d, "M73,104 Q73,97 81,95 Q88,93 92,102 Q93,105 87,106 L78,107 Q73,108 73,104 Z",G("#FF9270","#ED5641"),2.3);
        Oval(d,79,100.4,2.2,2.2,"#FFF4CC");
        Oval(d,86.5,101.7,1.6,1.6,"#FFF4CC");
        // Bracket for a hanging lantern.
        Path(d, "M22,51 Q10,42 10,52", null,4.6);
        Path(d, "M21,50 Q10,42 10,51", null,1.5,"#C68652");
    }

    private static void PaintLantern(DrawingContext d)
    {
        Oval(d,0,3,2.8,3.6,null,2.1);
        Path(d, "M-7,10 L-5.4,23 Q0,26 5.4,23 L7,10 Z",G("#FFFCC9","#FFB63F"),2.5);
        Path(d, "M-3.3,14 L-2.8,18",null,2.4,"#FFFFFF");
        Path(d, "M-8,11 Q-8,8 -2,6 Q3,4 8,11 Z M-5,24 H5 Q3,30 -5,24 Z",G("#B97E50","#654336"),2.1);
    }

    private static void PaintGlow(DrawingContext d)
    {
        Oval(d,0,0,16,16,new RadialGradientBrush(C("#F9FFE267"),C("#00FFAF24")));
    }

    private static void PaintStar(DrawingContext d)
    {
        Path(d,"M0,-6 Q0,-1 4.8,0 Q0,1 0,6 Q0,1 -4.8,0 Q0,-1 0,-6 Z","#FFFEE0",0.85,"#FFBC3C");
    }

    private static void Shine(DrawingContext d, double x, double y, double scale)
    {
        if (scale < 0.02) return;
        d.PushTransform(new TranslateTransform(x,y));
        d.PushTransform(new ScaleTransform(scale,scale));
        d.DrawDrawing(Star);
        d.Pop(); d.Pop();
    }

    public static void Draw(DrawingContext d, double t, double hover, double open)
    {
        d.DrawDrawing(Arch);
        if (open > 0) {
            // Swing inwards around the left stile.
            double sx = 1 - 0.91*open;
            double tilt = -0.11*open;
            d.PushTransform(new MatrixTransform(sx,tilt,0,1,24*(1-sx),-24*tilt));
            d.DrawDrawing(Door);
            d.Pop();
            for (int i=0; i<6; i++) {
                double f = (t*0.55+i/6.0)%1;
                Shine(d, 39+(i*17)%40, 103-61*f, open*Math.Sin(Math.PI*f)*(i%2==0 ? 1.3 : 0.75));
            }
        } else d.DrawDrawing(Door);
        d.DrawDrawing(Garden);
        d.PushTransform(new TranslateTransform(10.5,51));
        d.PushTransform(new RotateTransform((2.4+hover*4)*Math.Sin(2*t)));
        d.DrawDrawing(Lantern);
        d.PushTransform(new TranslateTransform(0,16.5));
        d.PushOpacity(0.44 + 0.13*Math.Sin(t*2.8) + hover*0.38);
        d.DrawDrawing(Glow);
        d.Pop(); d.Pop(); d.Pop(); d.Pop();
        if (hover>0 && open<0.05) {
            Shine(d,76,78,hover*(0.94+0.32*Math.Sin(t*5)));
            Shine(d,62,88,hover*(0.46-0.25*Math.Sin(t*5)));
        }
    }
}

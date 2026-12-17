using System;
using System.Windows;
using System.Windows.Media;

internal enum Act { Idle, Walk, Nap, Peek, Love, Snack, Bug, Wave, Held, Hop, Mail, Scout }

// The feet rest on (92,164). The tail, paws, head and ears have independent pivots.
internal class ChestnutArt
{
    const string InkLine=Ink.Edge, Fur="#FFAF53/#F67C32/#D74B24", Cream="#FFFFEB/#FFE9C4", Dark="#824138/#50272C";
    readonly Ink a;
    double t, age, bob, look, gaze, doze, step;
    Act act;
    bool Is(Act mode){return act==mode;}
    double S(double u){return Ink.Smooth(u);}
    double W(double x){return Ink.Wave(x);}
    public ChestnutArt(DrawingContext dc){a=new Ink(dc);}
    public void Draw(Act mode,double time,double elapsed,bool flipped,double lookX,double lookY)
    {
        act=mode; t=time; age=elapsed;
        doze=Is(Act.Nap)?S(age*1.6):0;
        look=(flipped?-1:1)*lookX;gaze=lookY;
        step=Is(Act.Walk)?W(age*2.65):0;
        bob=W(t*(Is(Act.Nap)?.32:.55));
        double scan=0;
        if(Is(Act.Scout)){ scan=W(age/2.6); look=2.7*scan; bob=W(age/1.3); }
        double fly=0, lean=0;
        if(Is(Act.Hop)){
            double p=Ink.Sat(age/1.35);
            fly=Math.Abs(Math.Sin(p*Math.PI*2))*35*(1-p*.7);
            lean=W(p*2)*9;
        }
        if(Is(Act.Held)){fly=9;lean=W(age*.85)*7;}
        if(Is(Act.Love)) fly=Math.Abs(W(age*1.28))*7*(1-S(age/1.6));
        bool peek=Is(Act.Peek);
        if(!peek&&!Is(Act.Held)) {
            a.E(100,164,64-fly*.5,6,"#26402014");
            a.E(96,163,43-fly*.35,4,"#39402014");
        }
        if(flipped)a.Scale(-1,1,92,0);
        if(peek){
            a.d.PushClip(new RectangleGeometry(new Rect(-15,-30,250,192)));
            a.Move(0,100-57*S(age/.6)+5*W(age*.44));
        }
        a.Move(0,-fly-4*Math.Abs(step));
        a.Turn(lean+2*step,92,118);
        a.Scale(1+doze*.08,1-doze*.18+.012*bob,92,164);
        if(!peek){
            if(doze<1){a.Alpha(1-doze);Tail();a.Pop();}
            Body();
        }
        double chew=Is(Act.Snack)?Math.Max(0,W(age*2.4)):0;
        a.Move(look*1.7,1.6*bob+doze*14+chew*4+(Is(Act.Held)?-3:0));
        double tilt=1.7*W(.28*t)+look*3-doze*9;
        if(Is(Act.Scout))tilt=2+scan*4;
        if(Is(Act.Bug))tilt+=9*W(age*.42);
        if(peek)tilt-=9;
        if(Is(Act.Wave)||Is(Act.Love))tilt+=7;
        a.Turn(tilt,92,99);
        Head();
        if(Is(Act.Scout))Telescope(scan);
        a.Pop(2);
        if(!peek&&!Is(Act.Scout)) Paws(chew);
        if(doze>0) CozyTail();
        a.Pop(3);
        if(peek){
            a.Pop(2);
            a.E(93,164,56,4,"#30452C20");
            a.R(36,159,112,6,3,"#FFDB9F",InkLine,2.4);
            for(int i=0;i<2;i++){
                a.Move(61+62*i,158+W(age*.5+i*.5)*1.4);
                a.E(0,0,11,9,Dark,InkLine,2.7);
                a.Line("M-4 5 L-4 8 M3 5 L3 8","#C7805A",1.5);a.Pop();
            }
        }
        if(Is(Act.Love))Hearts();
        if(Is(Act.Nap)) Zzz();
        if(Is(Act.Bug)) Bug();
        if(Is(Act.Wave)||Is(Act.Hop)){
            a.Star(21,68+4*bob,8+2*bob);a.Star(30,46,5-bob);
        }
        if(flipped)a.Pop();
    }
    internal static void Biscuit(Ink a,double t) {
        double bounce=Math.Abs(Ink.Wave(t*2.1));
        a.E(0,17,13-bounce*2,2.8,"#33804626");
        a.Move(0,-4*bounce);
        a.Turn(6*Ink.Wave(2.1*t),0,0);
        double foot=5*Ink.Wave(2.1*t);
        a.E(-6-foot,14+foot*.28,4,2.5,Ink.Edge);a.E(6+foot,14-foot*.28,4,2.5,Ink.Edge);
        a.E(0,0,15,15,"#FFE898/#FFBD55/#EB883F",Ink.Edge,2.2);
        a.E(-5,-9,2.6,2.3,"#9A492E");a.E(8,-8,2.1,2.4,"#934832");
        a.E(-9,6,2.3,2.6,"#8B422E");a.E(3,9,2.7,2.1,"#94422C");
        a.E(-4,-1,1.55,2.45,Ink.Edge);a.E(6,-1,1.55,2.45,Ink.Edge);
        a.E(1,3,1.7,1.8,Ink.Edge);
        a.Pop(2);
    }
    void Tail(){
        a.Turn(5*W(.48*t)+step*11+doze*25,119,145);
        const string outline="M103 152 C140 179 190 149 181 102 C178 83 163 77 152 88 C139 100 161 130 112 126 Z";
        a.P(outline,Fur);
        a.d.PushClip(Ink.G(outline));
        a.P("M140 82 L192 76 L190 104 Q169 94 142 111Z",Cream);
        a.P("M141 107 Q166 95 187 103 L187 119 Q164 110 142 123Z M127 129 Q146 130 151 161 L135 166 Q136 141 118 134Z","#A43724");
        a.P("M144 121 Q170 108 184 126 L178 138 Q159 121 139 131Z","#FFC261");
        a.Line("M163 88 Q174 90 175 99","#FFF7DF",3.7);
        a.Line("M114 153 Q165 170 183 115","#4C9A321D",7);
        a.Pop();a.Line(outline,InkLine,3.5);a.Pop();
    }
    void Body(){
        for(int i=0;i<2;i++){
            double s=i==0?-1:1;
            a.Move(92+s*(20+(Is(Act.Held)?-5:0))+s*step*8,155-Math.Max(0,step*s)*10+(Is(Act.Held)?5:0));
            a.Turn(13*s+step*23,0,0);
            a.E(0,0,14,9,Dark,InkLine,3.1);
            a.Line("M-7 4 L-6 6 M-2 4 L-1 7","#C5805E",1.5);
            a.Pop(2);
        }
        a.P("M53 137 Q55 102 92 101 Q129 100 131 136 Q136 158 92 158 Q49 159 53 137Z",Dark,InkLine,3.2);
        a.E(92,138,22,16,"#A65638/#884138");
        a.P("M114 113 Q138 102 146 126 Q136 125 135 131 Q122 129 114 113Z","#6FC98E/#249780",InkLine,2.8);
        a.P("M64 102 Q52 114 65 120 Q93 134 123 119 Q131 110 120 105Z","#69CA98/#169580",InkLine,3);
        a.Line("M70 116 Q82 122 92 121","#AEF4BA",2.8);
        a.E(91,126,7.4,7.4,"#FFF19A/#F6A027",InkLine,2.4);
        a.E(89,123.5,2.4,1.6,"#FFFBDD");a.Line("M91 129 L91 133",InkLine,2);
    }
    void Ear(){
        a.Turn(3*bob+10*Math.Pow(Math.Max(0,W(t*.39)),14),54,57);
        a.P("M44 63 Q29 52 32 22 Q33 11 45 15 Q64 20 73 38Z","#FFF3CF/#F8B465",InkLine,3.6);
        a.P("M44 53 Q36 43 39 25 Q41 21 48 25 Q61 31 61 44Z","#864135/#552931");
        a.P("M44 49 L43 36 Q48 37 51 43 L52 39 L58 48Z","#F99677");
        a.Pop();
    }
    public void HeadForIcon(){t=1;Head();}
    void Head(){
        Ear();a.Scale(-1,1,92,0);Ear();a.Pop();
        const string face="M40 68 C45 42 63 30 92 31 C122 30 141 44 145 68 Q153 75 155 84 L149 83 L154 93 L147 93 Q142 114 98 117 Q52 119 37 96 L30 96 L35 86 L29 87 Q32 75 40 68Z";
        a.P(face,Fur);
        a.d.PushClip(Ink.G(face));
        a.P("M34 66 Q52 60 67 77 Q79 88 92 85 Q109 88 119 76 Q137 58 160 67 L162 128 H24 L22 70Z",Cream);
        a.P("M31 90 Q55 115 92 111 Q139 109 153 88 L159 122 H30Z","#F4BD84");
        a.P("M85 33 Q68 33 60 46 Q77 38 90 39 L86 37 Q112 36 124 46 Q110 29 85 33Z","#FFBF64");
        for(int i=0;i<2;i++){
            if(i==1)a.Scale(-1,1,92,0);
            a.P("M50 85 C53 68 66 61 74 69 Q82 77 79 87 C76 99 62 101 54 99 Q47 97 50 85Z","#9F4329/#BB5831");
            a.P("M54 59 C56 49 71 45 76 53 Q80 58 72 59 Q65 59 59 63 Q52 66 54 59Z","#FFF4CB");
            a.E(50,93,9,4.8,"#EFFF957C");
            a.Line("M45 93 L46 91 M50 94 L51 92","#FFE1B1",1.6);
            if(i==1)a.Pop();
        }
        a.Pop();a.Line(face,InkLine,3.7);
        a.P("M78 97 C76 89 83 81 92 84 C102 81 109 89 106 97 Q102 107 92 106 Q80 107 78 97Z","#FFFAE8");
        bool closed=Is(Act.Nap)||Is(Act.Love)||(Is(Act.Snack)&&W(age*2.4)>.15);
        double blink=Math.Min(1,Math.Abs(((t+.15)%4.97)-2.4)*10);
        if(Is(Act.Bug)){look=Math.Sin(age*2.4);gaze=-1;}
        for(int i=0;i<2;i++){
            a.Move(65+i*54,81);
            if(Is(Act.Scout)){
                if(i==1)a.Line("M7 -5 L-6 0 L7 4",InkLine,3.7);
            }else if(closed||blink<.12||(i==0&&Is(Act.Wave)&&age<1.5)){
                a.Line(Is(Act.Nap)||blink<.12?"M-7 0 Q0 6 7 0":"M-7 2 Q0 -8 7 2",InkLine,3.5);
            }else{
                a.Scale(1,blink,0,0);
                a.E(0,0,9,10.7,"#FFF2CC");
                a.Move(look*2,gaze*1.7);
                a.E(0,0,7.9,10,"#251C26/#361E24/#77402A","#351D22",1.7);
                a.E(-2.4,-4,3,3,"#FFFFF5");a.E(3.2,3.3,1.65,1.65,"#FFEAC7");
                a.Line("M-3 7 Q0 9 3 6","#E6944F",1.45);
                a.Pop(2);
            }
            a.Pop();
        }
        if(Is(Act.Love)||Is(Act.Wave)||Is(Act.Hop)){
            a.P("M85 94 Q92 90 99 94 Q98 105 92 104 Q86 104 85 94Z","#782C34",InkLine,2.1);
            a.P("M88 100 Q92 97 96 100 Q92 106 88 100Z","#FF9185");
        }
        if(Is(Act.Bug)||Is(Act.Held))a.E(92,98,3,3.7,InkLine);
        else a.Line("M92 91 C91 96 86 97 83 94 M92 91 C93 96 98 97 101 94",InkLine,2.3);
        a.P("M86 88 C85 83 99 83 98 88 Q92 96 86 88Z","#37202A");
        a.E(90,86.8,1.8,.85,"#FFDEC2");
        a.Turn(6*W(.62*t)+step*9+doze*18,96,33);
        a.Line("M95 33 Q96 19 112 17",InkLine,3.6);
        a.P("M98 25 Q99 9 126 12 C123 29 112 32 98 25Z","#D6ED79/#59B758",InkLine,2.7);
        a.Line("M99 25 L115 18","#43854C",1.8);
        a.P("M96 29 Q84 29 81 18 Q94 15 96 29Z","#8AD96E",InkLine,2.3);
        a.Pop();
    }
    void Telescope(double scan){
        // The eyepiece follows the head. The far rim swings in a shallow arc.
        const string brass="#FFF6A4/#FFC34E/#BB6023";
        a.P("M63 138 Q45 131 38 103 L55 98 Q63 113 75 121",Dark,InkLine,3.1);
        a.P("M119 123 Q97 121 77 92 L63 103 Q86 142 112 138",Dark,InkLine,3.1);
        a.Turn(6*scan,65,81);
        a.Scale(1-.115*scan,1,65,81);
        a.R(58,69,18,24,6,Dark,InkLine,2.8);
        a.R(39,70,27,22,5,brass,InkLine,2.6);
        a.Line("M52 75 H62","#FFFADE",2.8);
        a.R(23,66,29,30,5,"#74D7B1/#208E7A/#176159",InkLine,2.9);
        a.Line("M34 71 H48","#BCFDE1",2.6);
        a.R(46,65,8,32,4,brass,InkLine,2.5);
        a.P("M42 112 Q32 101 38 90 Q42 84 49 88 Q58 90 56 100 L56 111",Dark,InkLine,3);
        a.Line("M44 91 L43 95 M50 92 L49 96","#D78D5A",1.8);
        a.P("M67 108 Q57 99 61 89 C66 80 78 83 80 92 L84 103",Dark,InkLine,3);
        a.Line("M65 90 L68 94 M71 88 L74 92","#D78D5A",1.8);
        a.E(28,81,16,20,brass,InkLine,3);
        a.E(22,81,15,20,brass,InkLine,3);
        a.E(22,81,10.4,14.5,"#193666/#1589B7/#70F5EF",InkLine,2.5);
        a.E(19+scan*2.2,75,3.5,4.3,"#FFFFFF");
        a.E(25+scan*2,81,1.6,2,"#E3FFFF");
        a.Line("M19 91 Q24 94 28 86","#B7FFFF",2.3);
        a.Star(13,63,5.5+3*W(age/1.3),"#FFFCBB");
        a.Pop(2);
    }
    void Paws(double chew){
        bool eating=Is(Act.Snack), letter=Is(Act.Mail);
        if(eating||letter){
            a.Move(0,chew*-9+(Is(Act.Mail)?W(age)*3:0));
            if(eating){
                a.E(92,124,17,17,"#FFDA83/#EE963B",InkLine,2.8);
                a.E(91,120,13,11,"#FFDB84");
                a.E(82,119,2.6,2.8,Dark);a.E(97,117,3.2,3.1,Dark);
                a.E(92,128,3.1,3,Dark);a.E(103,126,2,2,Dark);
                a.E(84,129,1,1,"#AC552F");a.E(88,115,1.3,1.4,"#AC552F");
            }else{
                a.R(69,110,46,30,4,"#FFFDE1/#FFDC9F",InkLine,2.8);
                a.Line("M71 113 L92 127 L113 113","#BA6945",2.2);
                a.E(92,126,5,5,"#D94432");
            }
        }
        for(int i=0;i<2;i++){
            if(i==1)a.Scale(-1,1,92,0);
            bool wave=i==0&&(Is(Act.Wave)||Is(Act.Bug));
            if(wave||Is(Act.Love)){
                a.Turn(-8+15*W(age*2),58,130);
                a.P("M67 124 Q59 140 43 126 Q22 113 34 101 Q47 92 54 112 L62 119",Dark,InkLine,3.2);
                a.E(42,113,5.4,4.5,"#FFAF96");
                a.E(36,107,1.8,2.1,"#FFCA9F");a.E(41,104,1.9,2.5,"#FFCA9F");a.E(46,106,1.8,2,"#FFCA9F");
                a.Pop();
            }else{
                a.Move(0,(i==0?step:-step)*6);
                if(eating||letter) a.P("M57 124 C64 115 80 115 81 125 C82 137 66 137 58 134",Dark,InkLine,3);
                else{
                    a.Turn(Is(Act.Held)?32:0,56,125);
                    a.P("M55 123 C49 139 66 150 72 139 Q77 130 65 126",Dark,InkLine,3);
                    a.Line("M66 140 L67 138 M70 138 L70 136","#B2684A",1.5);a.Pop();
                }
                a.Pop();
            }
            if(i==1)a.Pop();
        }
        if(eating||letter)a.Pop();
    }
    void CozyTail(){
        a.Alpha(doze);
        a.Move((1-doze)*34,0);
        const string path="M127 110 C161 113 158 166 111 164 Q72 167 64 154 C54 131 81 130 104 132 Q132 135 127 110Z";
        a.P(path,Fur);
        a.d.PushClip(Ink.G(path));
        a.P("M54 121 H89 Q78 151 94 169 H57Z",Cream);
        a.P("M91 125 Q83 152 102 169 L120 171 Q98 147 109 127Z M118 129 Q116 152 141 157 L153 142 Q132 141 133 120Z","#A43B25");
        a.Pop();a.Line(path,InkLine,3.2);a.Pop(2);
    }
    void Hearts(){
        for(int i=0;i<3;i++){
            double p=(age*.84+i*.33)%1;
            a.Move((i==1?148:35)+9*W(p+i*.31),88-69*p);
            a.Alpha(Math.Sin(p*Math.PI));
            double sc=.6+.55*p;
            a.Scale(sc,sc,0,0);
            a.Turn(i==1?18:-16,0,0);
            a.P("M0 9 C-24 -4 -6 -17 0 -7 C8 -18 22 -4 0 9Z","#FF918D/#F45259",InkLine,2.3);
            a.E(-5,-4,2,1.7,"#FFFDEF");a.Pop(4);
        }
    }
    void Zzz(){
        for(int i=0;i<3;i++){
            double p=(age*.38+i*.33)%1;
            a.Move(136+p*24+W(p)*4,91-78*p);
            a.Alpha(Math.Sin(p*Math.PI)*doze);
            a.Turn(10*W(p),0,0);a.Scale(.6+p,.6+p,0,0);
            a.Line("M-5 -6 H5 L-5 6 H5",InkLine,5);
            a.Line("M-5 -6 H5 L-5 6 H5","#FFF7D2",2.8);a.Pop(4);
        }
    }
    void Bug(){
        double x=22+142*(.5-.5*Math.Cos(age*2.4)), y=27-9*W(age*1.5);
        a.Move(x,y);a.Turn(W(age*1.1)*24,0,0);
        a.Line("M-3 -3 L-7 -10 M3 -3 L7 -10",InkLine,2);
        a.E(-8,-3,5,3+2*W(age*8),"#DAFBFC",InkLine,1.8);
        a.E(8,-3,5,3+2*W(age*8),"#DAFBFC",InkLine,1.8);
        a.E(0,0,7.4,7.6,"#DFFF80/#71C05F",InkLine,2.6);
        a.E(-3,-1,1.1,2,InkLine);a.E(3,-1,1.1,2,InkLine);
        a.Line("M-3 4 H3",InkLine,1.4);a.Pop(2);
    }
}

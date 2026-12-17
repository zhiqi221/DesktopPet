using System;
using System.Windows;

// Headless. Compile with src/Patrol.cs, Desktop.cs and Ink.cs, /main:PatrolTests.
static class PatrolTests {
    static int routes, samples, failures, minScouts=int.MaxValue;
    static double leastCoverage=double.PositiveInfinity;
    static string scenario;
    static void Require(bool condition,string message) {
        if (!condition) throw new Exception(message);
    }
    static void Lap(Rect r,double z,Point door,Point home,bool reverse,bool report=false) {
        scenario="work="+r+" z="+z+" door="+door+" home="+home+" reverse="+reverse;
        ++routes;
        try {
            var legs=Patrol.Plan(r,door,home,home,z,reverse);
            var center=new Point(r.Left+r.Width/2,r.Top+(r.Height+168*z)/2);
            Point from=home, previous=home;
            double turn=0, distance=0, signedArea=0;
            Rect extrema=new Rect(home,home);
            int scouts=0;
            foreach (var leg in legs) {
                if (leg.Scout)++scouts;
                Point to=leg.Point;
                if(report)Console.WriteLine("  {0} -> {1} {2}",from,to,leg.Scout?"scout":"");
                Vector move=to-from;
                Require(move.Length>.001,"zero length segment");
                extrema.Union(to);
                turn+=Vector.AngleBetween(from-center,to-center);
                signedArea+=Vector.CrossProduct(from-center,to-center)*.5;
                distance+=move.Length;
                var seconds=Math.Max(.15,move.Length/160);
                var steps=(int)Math.Ceiling(seconds*60);
                double last=0;
                for(int i=0;i<=steps;i++){
                    var u=Patrol.Progress(i/(double)steps,seconds);
                    Require(u>=last&&u<=1&&u-last<=1.5/steps+1e-8,"progress discontinuity");
                    var p=from+move*u;
                    Require((previous-p).Length<4.001,"position jump");
                    Require(p.X>=r.Left+97*z-1e-7 && p.X<=r.Right-97*z+1e-7 &&
                        p.Y>=r.Top+176*z-1e-7 && p.Y<=r.Bottom-11*z+1e-7,"outside usable area");
                    Require(Math.Abs(p.X-door.X)>=146*z-1e-7||p.Y<=door.Y-122*z+1e-7||
                        p.Y>=door.Y+164*z-1e-7,"crossed door");
                    previous=p;last=u;++samples;
                }
                Require((previous-to).Length<1e-7,"endpoint mismatch");
                from=to;
            }
            minScouts=Math.Min(minScouts,scouts);
            Require((from-home).Length<=.101,"did not return");
            Require(scouts>=1,"did not scout");
            // The door can cover the geometric center on small displays.
            // Require a large oriented loop, plus contact with all four sides.
            double coverage=(reverse?-1:1)*signedArea/((r.Width-202*z)*(r.Height-196*z));
            leastCoverage=Math.Min(leastCoverage,coverage);
            Require(coverage>.35,"insufficient oriented area="+coverage);
            if(report)Require(Math.Abs(turn-(reverse?-360:360))<.1,"winding="+turn);
            Require(extrema.Left<=r.Left+101*z+.1&&extrema.Right>=r.Right-101*z-.1&&
                extrema.Top<=r.Top+182*z+.1&&extrema.Bottom>=r.Bottom-14*z-.1,"missed edge");
            if(report)Console.WriteLine("OK distance={0:F1}, winding={1:F1}, scouts={2}",distance,turn,scouts);
        }catch(Exception e){
            if(++failures<=12)Console.WriteLine("FAIL {0} {1}",e.Message,scenario);
        }
    }
    public static int Main(){
        Rect primary=new Rect(0,0,1920,1032);
        foreach(bool reverse in new[]{false,true})
            Lap(primary,.63,new Point(1865,1017),new Point(1751,1012),reverse,true);
        var rng=new Random(330);
        foreach(Rect r in new[]{primary,new Rect(-2560,-320,2560,1440),new Rect(0,-1080,1366,768),new Rect(-1080,0,1080,1920)})
        foreach(double z in new[]{.63,.84,1.06,1.32})
        for(int n=0;n<100;n++){
            double fx=n<9?(n%3)*.5:rng.NextDouble();
            double fy=n<9?(n/3)*.5:rng.NextDouble();
            var door=new Point(r.Left+59*z+fx*(r.Width-118*z),r.Top+123*z+fy*(r.Height-134*z));
            var home=new Point(r.Left+97*z+rng.NextDouble()*(r.Width-194*z),
                r.Top+176*z+rng.NextDouble()*(r.Height-187*z));
            if(n<9||Patrol.Obstacle(door,z).Contains(home))
                home=new Point(door.X+(fx<.5?153:-153)*z,Math.Max(r.Top+176*z,door.Y));
            Lap(r,z,door,home,false);
            Lap(r,z,door,home,true);
        }
        Console.WriteLine("Routes={0}, checked frame positions={1}, min scouts={2}, failures={3}",routes,samples,minScouts,failures);
        Console.WriteLine("Minimum enclosed area relative to rail={0:P1}",leastCoverage);
        return failures==0?0:1;
    }
}

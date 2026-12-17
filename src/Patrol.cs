using System;
using System.Collections.Generic;
using System.Windows;

// Routes are in desktop DIPs, measured at the pet's feet. The only obstacle is
// the door, enlarged by the space the pet needs on each side of its anchor.
internal static class Patrol {
    internal struct Stop {
        internal Point Point;
        internal bool Scout;
        internal Stop(Point point,bool scout){Point=point;Scout=scout;}
    }
    internal static Rect Obstacle(Point door,double z) {
        return new Rect(door.X-146*z,door.Y-122*z,292*z,286*z);
    }
    static bool Axis(double start,double delta,double lo,double hi,ref double enter,ref double leave){
        if(Math.Abs(delta)<1e-8)return start>lo&&start<hi;
        double a=(lo-start)/delta,b=(hi-start)/delta;
        enter=Math.Max(enter,Math.Min(a,b));leave=Math.Min(leave,Math.Max(a,b));
        return enter<leave;
    }
    internal static bool Clear(Point a,Point b,Rect barrier){
        double enter=0,leave=1;
        return !(Axis(a.X,b.X-a.X,barrier.Left,barrier.Right,ref enter,ref leave)
              && Axis(a.Y,b.Y-a.Y,barrier.Top,barrier.Bottom,ref enter,ref leave));
    }
    // Find the shortest way past the door using only its visible corners.
    static bool Append(Queue<Stop> path,ref Point current,Point goal,bool scout,Rect area,Rect barrier){
        if((goal-current).Length<.1)return true;
        if(!Clear(current,goal,barrier)){
            var points=new List<Point>{current,goal};
            Rect pad=barrier;pad.Inflate(2,2);
            foreach(Point p in new[]{pad.TopLeft,pad.TopRight,pad.BottomLeft,pad.BottomRight})
                if(area.Contains(p))points.Add(p);
            int n=points.Count;
            var cost=new double[n];var last=new int[n];var used=new bool[n];
            for(int i=1;i<n;i++)cost[i]=double.PositiveInfinity;
            for(int i=0;i<n;i++){
                int k=-1;
                for(int j=0;j<n;j++)if(!used[j]&&(k<0||cost[j]<cost[k]))k=j;
                if(k<0||double.IsInfinity(cost[k]))return false;
                if(k==1)break;
                used[k]=true;
                for(int j=1;j<n;j++){
                    double value=cost[k]+(points[k]-points[j]).Length;
                    if(!used[j]&&value<cost[j]&&Clear(points[k],points[j],barrier)){
                        last[j]=k;cost[j]=value;
                    }
                }
            }
            var bends=new Stack<Point>();
            for(int k=last[1];k!=0;k=last[k])bends.Push(points[k]);
            foreach(Point bend in bends)path.Enqueue(new Stop(bend,false));
        }
        path.Enqueue(new Stop(goal,scout));current=goal;
        return true;
    }
    static Point Unblock(Point p,Rect rail,Rect barrier){
        if(!barrier.Contains(p))return p;
        Point best=p;double distance=double.PositiveInfinity;
        foreach(Point option in new[]{new Point(barrier.Left-2,p.Y),new Point(barrier.Right+2,p.Y),
                  new Point(p.X,barrier.Top-2),new Point(p.X,barrier.Bottom+2)}){
            double d=(p-option).Length;
            if(rail.Contains(option)&&d<distance){best=option;distance=d;}
        }
        return best;
    }
    internal static Queue<Stop> Plan(Rect area,Point door,Point start,Point home,double z,bool reverse){
        var path=new Queue<Stop>();
        if(area.Width<202*z||area.Height<198*z)return path;
        Rect safe=new Rect(area.Left+97*z,area.Top+176*z,area.Width-194*z,area.Height-187*z);
        Rect rail=new Rect(area.Left+101*z,area.Top+182*z,area.Width-202*z,area.Height-196*z);
        Rect barrier=Obstacle(door,z);
        if(!safe.Contains(home))home=start;
        Point cursor=start;
        Point[] corners={rail.BottomLeft,rail.TopLeft,rail.TopRight,rail.BottomRight};
        Point entry=start;
        int side=0;
        double distance=double.PositiveInfinity;
        // Pick the nearest side, then keep to the perimeter for a complete lap.
        for(int i=0;i<4;i++){
            Point a=corners[(i+3)%4],b=corners[i];
            Point p=new Point(Desktop.Limit(start.X,Math.Min(a.X,b.X),Math.Max(a.X,b.X)),
                              Desktop.Limit(start.Y,Math.Min(a.Y,b.Y),Math.Max(a.Y,b.Y)));
            p=Unblock(p,rail,barrier);
            double d=(start-p).Length;
            if(!barrier.Contains(p)&&d<distance){side=i;entry=p;distance=d;}
        }
        Append(path,ref cursor,entry,false,safe,barrier);
        for(int i=0;i<4;i++){
            int index=(side+(reverse?7-i:i))%4;
            var corner=Unblock(corners[index],rail,barrier);
            if(!barrier.Contains(corner))Append(path,ref cursor,corner,i==0||i==2,safe,barrier);
        }
        Append(path,ref cursor,entry,false,safe,barrier);
        Append(path,ref cursor,home,false,safe,barrier);
        return path;
    }
    // Ease over a short, fixed part of each leg instead of stopping in mid-stride.
    internal static double Progress(double t,double seconds){
        double f=Math.Min(.32,.24/seconds);
        double x=Ink.Sat(t);
        if(x<f)return x*x/(2*f*(1-f));
        if(x>1-f)return 1-(1-x)*(1-x)/(2*f*(1-f));
        return (x-f/2)/(1-f);
    }
}

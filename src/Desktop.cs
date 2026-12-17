using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Interop;
using System.Windows.Input;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using Forms=System.Windows.Forms;

internal static class Desktop
{
    [StructLayout(LayoutKind.Sequential)] internal struct Pt {public int x,y;}
    [StructLayout(LayoutKind.Sequential)] internal struct Box { public int left,top,right,bottom; }
    [StructLayout(LayoutKind.Sequential)] struct Input {public uint size,tick;}
    [DllImport("user32.dll")] static extern bool GetCursorPos(out Pt p);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out Box b);
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h,out Box b);
    [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h,ref Pt pt);
    [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref Input i);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out int id);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,System.Text.StringBuilder c,int size);
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")] static extern int Style(IntPtr h,int i);
    [DllImport("user32.dll",EntryPoint="SetWindowLongW")] static extern int Style(IntPtr h,int i,int v);
    public static void NoFocus(IntPtr h){
        Style(h,-20,Style(h,-20)|0x08000080);
    }
    public static double Dpi=1;
    public static void Init(){
        using(var g=System.Drawing.Graphics.FromHwnd(IntPtr.Zero))Dpi=g.DpiX/96.0;
    }
    public static Point Cursor(){
        Pt p;GetCursorPos(out p);return new Point(p.x/Dpi,p.y/Dpi);
    }
    public static double Rest(){
        Input info=new Input{size=8};
        return GetLastInputInfo(ref info)?unchecked((uint)Environment.TickCount-info.tick)/1000.0:0;
    }
    public static double Limit(double n,double lo,double hi){return Math.Max(lo,Math.Min(n,hi));}
    public static Rect Area(Point pos){
        var screen=Forms.Screen.FromPoint(new System.Drawing.Point((int)(pos.X*Dpi),(int)(pos.Y*Dpi)));
        var r=screen.WorkingArea;
        return new Rect(r.X/Dpi,r.Y/Dpi,r.Width/Dpi,r.Height/Dpi);
    }
    public static Point Fit(Point p,double size,bool door){
        var r=Area(p); double pad=(door?59:97)*size;
        return new Point(Limit(p.X,r.Left+pad,r.Right-pad),Limit(p.Y,r.Top+(door?123:176)*size,r.Bottom-11*size));
    }
    static readonly HashSet<string> Editors=new HashSet<string>(StringComparer.OrdinalIgnoreCase){
        "Code","Code - Insiders","VSCodium","Cursor","Windsurf","devenv","pycharm64","pycharm",
        "idea64","rider64","webstorm64","clion64","sublime_text","notepad++","RStudio","MATLAB",
        "WindowsTerminal","OpenConsole","wezterm-gui","CodeBuddy","Trae","Trae CN","Zed","antigravity","eclipse"
    };
    internal struct Front {
        public Rect bounds;
        public bool editing,fullscreen;
    }
    static int lastId=-1;
    static bool editing;
    static readonly int me=Process.GetCurrentProcess().Id;
    public static Front Inspect(){
        var info=new Front();
        IntPtr h=GetForegroundWindow(); Box b;
        if(h==IntPtr.Zero||IsIconic(h)||!GetWindowRect(h,out b)||b.right-b.left<280||b.bottom-b.top<180)return info;
        int id;GetWindowThreadProcessId(h,out id);
        if(id==me)return info;
        var name=new System.Text.StringBuilder(100);
        GetClassName(h,name,name.Capacity);
        if(name.ToString()=="Progman"||name.ToString()=="WorkerW"||name.ToString()=="Shell_TrayWnd")return info;
        if(lastId!=id){
            lastId=id;editing=false;
            try{using(var p=Process.GetProcessById(id))editing=Editors.Contains(p.ProcessName);}catch(ArgumentException){}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}
        }
        info.editing=editing;
        info.bounds=new Rect(b.left/Dpi,b.top/Dpi,(b.right-b.left)/Dpi,(b.bottom-b.top)/Dpi);
        var rect=Forms.Screen.FromHandle(h).Bounds;
        Box client;var origin=new Pt();
        if(GetClientRect(h,out client)&&ClientToScreen(h,ref origin)){
            info.fullscreen=Math.Abs(rect.Left-origin.x)<=1&&Math.Abs(rect.Top-origin.y)<=1
              &&client.right>=rect.Width-1&&client.bottom>=rect.Height-1;
        }
        return info;
    }
}

// WPF layered windows pass through fully transparent pixels. Only the painted
// sprite and speech balloon participate in hit testing.
internal sealed class FloatWindow:Window
{
    class Art:FrameworkElement {
        public Action<DrawingContext> paint;
        protected override void OnRender(DrawingContext d){if(paint!=null)paint(d);}
    }
    readonly Art art=new Art();
    readonly int cx,cy;
    public readonly bool Door;
    public Action<Ink> Draw;
    public Action<FloatWindow> Tap,Menu,Hover;
    public Action<FloatWindow,bool> Drag;
    public bool Moving {get;private set;}
    public bool Down {get;private set;}
    public Point Anchor {get;private set;}
    public double Zoom {get;private set;}
    Point start,anchor;
    public FloatWindow(bool door){
        Door=door;
        cx=door?125:159;cy=door?197:274;
        WindowStyle=WindowStyle.None;AllowsTransparency=true;
        Background=Brushes.Transparent;ResizeMode=ResizeMode.NoResize;
        ShowInTaskbar=false;ShowActivated=false;Topmost=true;
        WindowStartupLocation=WindowStartupLocation.Manual;
        Title=door?"33 号小门":"栗子 · 桌面小住客";
        Cursor=Cursors.Hand;Content=art;
        SourceInitialized+=delegate{Desktop.NoFocus(new WindowInteropHelper(this).Handle);};
        art.paint=delegate(DrawingContext d){
            var pen=new Ink(d);
            pen.Scale(Zoom,Zoom,0,0);pen.Move(cx,cy);
            if(Draw!=null)Draw(pen);
            pen.Pop(2);
        };
        MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e){
            if(!OnFigure(e.GetPosition(art)))return;
            if(!CaptureMouse())return;
            start=Desktop.Cursor();anchor=Anchor;Down=true;e.Handled=true;
        };
        MouseMove+=delegate(object sender,MouseEventArgs e){
            if(!Down)return;
            Vector shift=Desktop.Cursor()-start;
            if(!Moving&&shift.Length<4)return;
            Moving=true;Cursor=Cursors.SizeAll;
            Place(Desktop.Fit(anchor+shift,Zoom,Door),Zoom);
            if(Drag!=null)Drag(this,false);
        };
        MouseLeftButtonUp+=delegate(object sender,MouseButtonEventArgs e){
            if(!Down)return;
            Vector shift=Desktop.Cursor()-start;
            if(shift.Length>=4){
                Moving=true;
                Place(Desktop.Fit(anchor+shift,Zoom,Door),Zoom);
            }
            bool wasTap=!Moving&&OnFigure(e.GetPosition(art));
            Finish();
            ReleaseMouseCapture();
            if(wasTap&&Tap!=null)Tap(this);
            e.Handled=true;
        };
        LostMouseCapture+=delegate{Finish();};
        MouseRightButtonUp+=delegate(object sender,MouseButtonEventArgs e){
            if(Menu!=null&&!Down)Menu(this);e.Handled=true;
        };
        MouseEnter+=delegate{if(Hover!=null)Hover(this);};
    }
    bool OnFigure(Point p){
        double x=p.X/Zoom-cx,y=p.Y/Zoom-cy;
        return Door ? Math.Abs(x)<52&&y>=-117&&y<=0 : Math.Abs(x)<94&&y>=-187&&y<=4;
    }
    void Finish(){
        bool moved=Moving;
        Moving=Down=false;Cursor=Cursors.Hand;
        if(moved&&Drag!=null)Drag(this,true);
    }
    public void Place(Point p,double size){
        Anchor=p;
        if(Zoom!=size){
            Zoom=size; Width=Math.Ceiling(2*cx*size);Height=Math.Ceiling((cy+27)*size);Refresh();
        }
        double x=p.X-cx*size,y=p.Y-cy*size;
        if(Double.IsNaN(Left)||Math.Abs(Left-x)>.25)Left=x;
        if(Double.IsNaN(Top)||Math.Abs(Top-y)>.25)Top=y;
    }
    public void Refresh(){art.InvalidateVisual();}
    public void Bubble(Ink a,string text,double y,double opacity){
        if(string.IsNullOrEmpty(text)||opacity<=0)return;
        var rect=Desktop.Area(Anchor);
        double f=Math.Max(15,13/Zoom);
        double w=Math.Ceiling(Ink.Label(text,f,Ink.Edge).Width)+31;
        double max=Math.Min(2*cx-7,cx-9+Math.Min(rect.Right-Anchor.X,Anchor.X-rect.Left)/Zoom);
        if(w>max){f*=(max-31)/(w-31);w=max;}
        double h=Math.Ceiling(f)+21;
        double x=Desktop.Limit(0,(rect.Left-Anchor.X)/Zoom+w/2+5,(rect.Right-Anchor.X)/Zoom-w/2-5);
        x=Desktop.Limit(x,-cx+3+w/2,cx-3-w/2);
        y=Math.Max(y,(rect.Top-Anchor.Y)/Zoom+h/2+4);
        a.Alpha(opacity);a.Move(x,y+4*(1-opacity));
        a.R(-w/2,-h/2+3,w,h,h/2,"#38402922");
        a.R(-w/2,-h/2,w,h,h/2,"#FFFCED",Ink.Edge,2);
        a.Move(-x*.57,h/2-1);
        a.P("M-7 -2 L0 7 L7 -2","#FFFCED");
        a.Line("M-7 0 L0 7 L7 0",Ink.Edge,2);a.Pop();
        a.Text(text,0,-.6,f,Ink.Edge);a.Pop(2);
    }
}

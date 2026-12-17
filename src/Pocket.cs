using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation;
using System.Windows.Media.Effects;

internal enum Command { Patrol, Feed, Sleep, Bug, Peek, Recall, Quiet, Door, Link, Reset, Bigger, Smaller, Exit, Cookie, Dance, PairNap, Snow }
internal sealed class Pocket
{
    readonly Popup popup=new Popup { StaysOpen=false, Placement=PlacementMode.MousePoint, AllowsTransparency=true, PopupAnimation=PopupAnimation.Fade };
    static readonly FontFamily Font=new FontFamily("Microsoft YaHei UI");
    public bool Open { get {return popup.IsOpen;} }
    public void Close(){popup.IsOpen=false;}
    static TextBlock Txt(string s,double size,string color,bool bold){
        return new TextBlock {Text=s,FontFamily=Font,FontSize=size,Foreground=Ink.B(color),
            FontWeight=bold?FontWeights.Bold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center};
    }
    static Button Tile(string title,Action run,string tone,int emphasis=0){
        var btn=new Button{Content=title,FontSize=13,FontFamily=Font,Cursor=Cursors.Hand,Height=35,
            FontWeight=emphasis>0?FontWeights.Bold:FontWeights.Normal,Margin=new Thickness(3),
            Background=Ink.B(tone),Foreground=Ink.B(emphasis==2?"#FFFFFF":emphasis==1?"#207053":Ink.Edge),
            HorizontalContentAlignment=HorizontalAlignment.Center,VerticalContentAlignment=VerticalAlignment.Center,
            BorderThickness=new Thickness(0),Padding=new Thickness(3,0,3,0)};
        var container=new FrameworkElementFactory(typeof(Border));
        container.SetValue(Border.CornerRadiusProperty,new CornerRadius(10));
        container.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(Control.BackgroundProperty));
        var face=new FrameworkElementFactory(typeof(ContentPresenter));
        face.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);
        face.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
        container.AppendChild(face);
        btn.Template=new ControlTemplate(typeof(Button)){VisualTree=container};
        btn.MouseEnter+=delegate{btn.Background=Ink.B(emphasis==2?"#136A52":emphasis==1?"#BCE3C6":"#FFD993");};
        btn.MouseLeave+=delegate{btn.Background=Ink.B(tone);};
        btn.Click+=delegate{run();};
        return btn;
    }
    static Border Card(){
        return new Border{Background=Ink.B("#FFFCF2"),CornerRadius=new CornerRadius(20),BorderBrush=Ink.B("#804E392A"),
            BorderThickness=new Thickness(1),Padding=new Thickness(12),Margin=new Thickness(12),Width=262,
            Effect=new DropShadowEffect{BlurRadius=14,ShadowDepth=3,Opacity=.26,Direction=270}};
    }
    static Image Portrait(bool snow){
        var v=new DrawingGroup();
        using(var dc=v.Open()){
            if(snow)SnowArt.Portrait(new Ink(dc));
            else new ChestnutArt(dc).HeadForIcon();
        }
        v.Freeze();
        return new Image{Source=new DrawingImage(v),Width=47,Height=44,Margin=new Thickness(4,0,12,0)};
    }
    static UniformGrid GridRow(int count){
        return new UniformGrid{Rows=1,Columns=count};
    }
    static StackPanel Header(string title,string sub,bool snow=false){
        var row=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(1,2,0,8)};
        row.Children.Add(Portrait(snow));
        var words=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        words.Children.Add(Txt(title,16,Ink.Edge,true));
        var info=Txt(sub,11.5,"#89644B",false);info.Margin=new Thickness(0,2,0,0);
        words.Children.Add(info);row.Children.Add(words);return row;
    }
    public Border Contents(Settings s,Action<Command> choose,bool patrolling=false,bool snow=false){
        Border border=Card();
        var panel=new StackPanel();
        border.Child=panel;
        panel.Children.Add(Header(s.ShowSnow?"雪兔和栗子":"栗子   ·   33 号",patrolling?"正在巡逻，沿途查岗":s.Quiet?"安静陪伴中":s.ShowSnow?"33 号小屋  ·  两位住客":"自动巡逻中，兼职试吃",snow));
        Func<Command,Action> pick=c=>()=>{Close();choose(c);};
        var main=GridRow(2);
        main.Children.Add(Tile(patrolling?"结束本轮":"立即巡逻",pick(Command.Patrol),"#218064",2));
        main.Children.Add(Tile("敲门找三三",pick(Command.Door),"#218064",2));
        panel.Children.Add(main);
        if(s.ShowSnow){
            var play=new UniformGrid{Columns=2,Rows=2};
            play.Children.Add(Tile("分享饼干",pick(Command.Cookie),"#FDE0DF"));
            play.Children.Add(Tile("一起跳舞",pick(Command.Dance),"#FDE0DF"));
            play.Children.Add(Tile("一起打盹",pick(Command.PairNap),"#FDE0DF"));
            play.Children.Add(Tile("雪兔回屋",pick(Command.Snow),"#FDE0DF"));
            panel.Children.Add(play);
        }else panel.Children.Add(Tile("请雪兔出来",pick(Command.Snow),"#FDE0DF"));
        var grid=new UniformGrid{Columns=2,Rows=3,Margin=new Thickness(0,3,0,3)};
        grid.Children.Add(Tile("喂块饼干",pick(Command.Feed),"#FFECCE"));
        grid.Children.Add(Tile("抓一只 bug",pick(Command.Bug),"#FFECCE"));
        grid.Children.Add(Tile("去探头",pick(Command.Peek),"#FFECCE"));
        grid.Children.Add(Tile("睡个午觉",pick(Command.Sleep),"#FFECCE"));
        grid.Children.Add(Tile("叫回门边",pick(Command.Recall),"#E5F3DE",1));
        grid.Children.Add(Tile(s.Quiet?"自动巡逻":"安静陪我",pick(Command.Quiet),"#E5F3DE",1));
        panel.Children.Add(grid);
        var scale=GridRow(3);
        var minus=Tile("−",pick(Command.Smaller),"#F5EBDC");minus.IsEnabled=s.Size>0;
        var plus=Tile("＋",pick(Command.Bigger),"#F5EBDC");plus.IsEnabled=s.Size<3;
        AutomationProperties.SetName(minus,"缩小");AutomationProperties.SetName(plus,"放大");
        if(!minus.IsEnabled)minus.Opacity=.38;if(!plus.IsEnabled)plus.Opacity=.38;
        scale.Children.Add(minus);
        var caption=Txt(new[]{"小号","中号","大号","特大号"}[s.Size],13,Ink.Edge,true);caption.HorizontalAlignment=HorizontalAlignment.Center;
        scale.Children.Add(caption);scale.Children.Add(plus);
        panel.Children.Add(scale);
        var bottom=GridRow(3);
        bottom.Children.Add(Tile("聊天入口",pick(Command.Link),"#FFFCF2"));
        bottom.Children.Add(Tile("归位",pick(Command.Reset),"#FFFCF2"));
        bottom.Children.Add(Tile("退出",pick(Command.Exit),"#FFFCF2"));
        panel.Children.Add(bottom);
        return border;
    }
    public void Show(Settings s,Action<Command> choose,bool patrolling=false,bool snow=false){
        popup.Child=Contents(s,choose,patrolling,snow);popup.IsOpen=true;
    }
    public static string Address(string current){
        var dialog=new Window {Title="栗子的聊天入口",Width=424,SizeToContent=SizeToContent.Height,
            WindowStartupLocation=WindowStartupLocation.CenterScreen,Background=Ink.B("#FFFCF2"),ResizeMode=ResizeMode.NoResize,
            ShowInTaskbar=true,Topmost=true};
        var body=new StackPanel{Margin=new Thickness(19)};
        body.Children.Add(Header("敲门找三三","在默认浏览器中打开"));
        body.Children.Add(Txt("可以粘贴 ChatGPT 首页或某个对话的网址。",13,Ink.Edge,false));
        var box=new TextBox{Text=current,FontSize=14,Padding=new Thickness(7),Margin=new Thickness(0,9,0,5),
            BorderBrush=Ink.B("#C69974"),MaxLength=2048};
        body.Children.Add(box);
        var hint=Txt("只接受 ChatGPT 的 HTTPS 链接，保存在本机。",12,"#895D48",false);
        body.Children.Add(hint);
        string result=null;
        var row=GridRow(3);row.Margin=new Thickness(0,13,0,0);
        row.Children.Add(Tile("恢复首页",delegate{box.Text=Settings.Home;},"#FFECCE"));
        var cancel=Tile("取消",delegate{dialog.Close();},"#F4EBDB");cancel.IsCancel=true;row.Children.Add(cancel);
        var save=Tile("保存",delegate{
            result=Settings.ChatAddress(box.Text.Trim());
            if(result==null){hint.Text="请检查网址，开头应为 https://chatgpt.com/";hint.Foreground=Ink.B("#B74326");return;}
            dialog.Close();
        },"#218064",2);save.IsDefault=true;row.Children.Add(save);
        body.Children.Add(row);dialog.Content=body;
        dialog.Loaded+=delegate{box.Focus();box.SelectAll();};
        dialog.ShowDialog();return result;
    }
}

using System;
using System.IO;
using System.Globalization;
using System.Windows;

internal sealed class Settings {
    public const string Home="https://chatgpt.com/";
    public string Url=Home;
    public bool Quiet;
    public int Size=1;
    public readonly double[] Sizes={.63,.84,1.06,1.32};
    public double Zoom { get {return Sizes[Size];} }
    public Point? Door,Pet,Snow;
    public bool ShowSnow=true;
    public static readonly string PathName=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"栗子.ini");
    public static string ChatAddress(string input) {
        Uri uri;
        if(!Uri.TryCreate(input,UriKind.Absolute,out uri)||uri.Scheme!="https"||uri.UserInfo!=""||!uri.IsDefaultPort)return null;
        if(uri.Host!="chatgpt.com"&&uri.Host!="chat.openai.com")return null;
        return uri.AbsoluteUri;
    }
    static Point? Location(string value) {
        var fields=value.Split(',');
        int x,y;
        if(fields.Length==2&&int.TryParse(fields[0],out x)&&int.TryParse(fields[1],out y)
          &&Math.Abs((long)x)<1000000&&Math.Abs((long)y)<1000000)return new Point(x,y);
        return null;
    }
    public void Load() {
        try{
            if(!File.Exists(PathName))return;
            foreach(string line in File.ReadAllLines(PathName)){
                var pair=line.Split(new[]{'='},2);if(pair.Length!=2)continue;
                int n;
                switch(pair[0]){
                    case "url": Url=ChatAddress(pair[1])??Home;break;
                    case "quiet": Quiet=pair[1]=="1";break;
                    case "size": if(int.TryParse(pair[1],out n)&&n>=0&&n<Sizes.Length)Size=n;break;
                    case "door": Door=Location(pair[1]);break;
                    case "pet": Pet=Location(pair[1]);break;
                    case "snow": Snow=Location(pair[1]);break;
                    case "showSnow": ShowSnow=pair[1]!="0";break;
                }
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    public bool Save(){
        try{
            string temp=PathName+".new";
            string text="url="+Url+"\r\nsize="+Size+"\r\nquiet="+(Quiet?1:0)+"\r\n";
            if(Door.HasValue)text+="door="+Position(Door.Value)+"\r\n";
            if(Pet.HasValue)text+="pet="+Position(Pet.Value)+"\r\n";
            if(Snow.HasValue)text+="snow="+Position(Snow.Value)+"\r\n";
            text+="showSnow="+(ShowSnow?1:0)+"\r\n";
            File.WriteAllText(temp,text);
            if(File.Exists(PathName)) File.Replace(temp,PathName,null);
            else File.Move(temp,PathName);
            return true;
        }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
    }
    static string Position(Point p) {return ((int)Math.Round(p.X))+","+((int)Math.Round(p.Y));}
}

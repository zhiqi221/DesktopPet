using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;
class Sheet {
 [STAThread] public static void Main(string[] args) {
    DrawingVisual v=new DrawingVisual();
    using(var d=v.RenderOpen()){
      var a=new Ink(d);
      a.R(0,0,800,600,0,"#FFF8E5/#D1ECE2");
      for(int i=0;i<12;i++){
        a.Move(8+200*(i%4),18+200*(i/4));
        if(i==11){a.Move(35,46);DoorArt.Draw(d,0,1,0);a.Pop();}
        else new ChestnutArt(d).Draw((Act)i,1.1,1.35,false,.28,0);
        a.Pop();
      }
    }
    var bmp=new RenderTargetBitmap(1200,900,144,144,PixelFormats.Pbgra32);
    bmp.Render(v);
    var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));
    using(var f=File.Create("checks/sheet.png"))enc.Save(f);
    var icon=new DrawingVisual();
    using(var d=icon.RenderOpen()){
        d.PushTransform(new TranslateTransform(-25,-2));
        new ChestnutArt(d).HeadForIcon();
        d.Pop();
    }
    using(var f=new BinaryWriter(File.Create("src/Chestnut.ico"))){
        int[] sizes={16,24,32,48,64,128,256};
        int offset=6+sizes.Length*16;
        f.Write((short)0);f.Write((short)1);f.Write((short)sizes.Length);
        var stream=new MemoryStream();
        foreach(int r in sizes){
            var b=new RenderTargetBitmap(r,r,96.0*r/134,96.0*r/134,PixelFormats.Pbgra32);b.Render(icon);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(b));
            int before=(int)stream.Length;
            using(var part=new MemoryStream()){png.Save(part);part.WriteTo(stream);}
            int length=(int)stream.Length-before;
            f.Write((byte)r);f.Write((byte)r);f.Write((short)0);f.Write((short)1);f.Write((short)32);f.Write(length);f.Write(offset);offset+=length;
        }
        f.Write(stream.ToArray());
    }
 }
}

using System;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Reflection;

[assembly: AssemblyTitle("雪兔和栗子 · 桌面小住客")]
[assembly: AssemblyDescription("住在 33 号的雪兔和栗子")]
[assembly: AssemblyProduct("栗子")]
[assembly: AssemblyVersion("1.2.0.0")]

internal static class Launch {
    [STAThread]
    static void Main(string[] args){
        bool first;
        using(var instance=new Mutex(true,@"Local\Chestnut33_aaca_7ed1",out first))
        using(var signal=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\Chestnut33_call_aaca_7ed1")){
            if(!first){signal.Set();return;}
            var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
            try{
                using(var friend=new Resident(signal,delegate(string url){
                    if(Settings.ChatAddress(url)==null)throw new ArgumentException("ChatGPT");
                    var process=Process.Start(new ProcessStartInfo(url){UseShellExecute=true});
                    if(process!=null)process.Dispose();
                },Array.IndexOf(args,"--patrol")>=0)){
                    app.Run();
                }
            }catch(Exception e){
                MessageBox.Show("栗子遇到了一点麻烦。\n"+e.Message,"栗子 · 33 号",MessageBoxButton.OK,MessageBoxImage.Information);
            }finally{instance.ReleaseMutex();}
        }
    }
}

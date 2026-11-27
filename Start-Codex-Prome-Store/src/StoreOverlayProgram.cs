using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

[assembly: AssemblyTitle("Start-Codex-Prome-Store")]
[assembly: AssemblyProduct("Start-Codex-Prome-Store")]
[assembly: AssemblyDescription("Animation overlay for Microsoft Store Codex")]
[assembly: AssemblyVersion("0.2.0.0")]
[assembly: AssemblyFileVersion("0.2.0.0")]

namespace DragonCodexBoot {
 internal static class StoreOverlayProgram {
  [STAThread]
  public static int Main(string[] args) {
   bool testing=args.Contains("--self-test");
   if(!testing&&!args.Contains("--observe"))return 0;
   string root=AppDomain.CurrentDomain.BaseDirectory;
   try {
    var cfg=Entry.ReadConfig<Config>(root);
    if(testing)return Entry.SelfTest(root,cfg);

    bool owns;
    using(var mutex=new Mutex(true,@"Local\DragonCodexBoot",out owns)) {
     if(!owns)return 0;
     Entry.RequireVideo(root,cfg.Video);
     IntPtr target=IntPtr.Zero;
     var deadline=Stopwatch.StartNew();
     do {
      target=Native.FindApp(cfg);
      if(target!=IntPtr.Zero&&!Native.IsIconic(target))break;
      target=IntPtr.Zero;
      Thread.Sleep(125);
     } while(deadline.Elapsed.TotalSeconds<12);
     if(target==IntPtr.Zero)return 0;

     var app=new Application();
     app.DispatcherUnhandledException+=delegate(object sender,DispatcherUnhandledExceptionEventArgs e) {
      e.Handled=true;
      Entry.Log(e.Exception.Message);
      app.Shutdown(1);
     };
     return app.Run(new BootWindow(cfg,root,target));
    }
   } catch(Exception e) {
    if(testing)return Entry.TestError(e);
    Entry.Log(e.Message);
    return 1;
   }
  }
 }
}

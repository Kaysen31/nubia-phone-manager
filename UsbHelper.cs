using System.Diagnostics;using System.IO;using System.Threading;using System.Diagnostics.Eventing.Reader;
using System;using System.Text;using System.Runtime.InteropServices;
public static class NubiaWindow{
delegate bool CB(IntPtr h,IntPtr p);
[DllImport("user32.dll")]static extern bool EnumChildWindows(IntPtr h,CB c,IntPtr p);
[DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern IntPtr SendMessageTimeout(IntPtr h,int m,IntPtr w,StringBuilder s,int f,int t,out IntPtr v);
[DllImport("user32.dll")]static extern bool PostMessage(IntPtr h,int m,IntPtr w,IntPtr l);
[DllImport("user32.dll")]static extern bool ShowWindowAsync(IntPtr h,int n);
[DllImport("user32.dll")]static extern bool IsIconic(IntPtr h);
[DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr h);
public static bool Refresh(IntPtr form){bool sent=false;if(IsIconic(form))ShowWindowAsync(form,9);SetForegroundWindow(form);
EnumChildWindows(form,(h,p)=>{var b=new StringBuilder(64);IntPtr v;SendMessageTimeout(h,13,(IntPtr)64,b,2,500,out v);if(b.ToString()=="刷新"){sent=PostMessage(h,245,IntPtr.Zero,IntPtr.Zero);return false;}return true;},IntPtr.Zero);return sent;}

 // Optional foreground-session watcher. Never install a scheduled task.
 [STAThread] static int Main(){
    var serial=Environment.GetEnvironmentVariable("NPM_SERIAL");
    if(String.IsNullOrEmpty(serial))return 2;
    string exe=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"NubiaPhoneManager.exe");
    if(!File.Exists(exe))return 3;
    using(var guard=new Mutex(false,@"Local\NubiaPhoneManagerCommunityWatcher")){
      if(!guard.WaitOne(0))return 4;
      bool seen=false;
      try{
        for(;;Thread.Sleep(4000)){
          try{
            if(Device.Find()!=serial){seen=false;continue;}
            if(seen)continue;
            using(var probe=Process.Start(new ProcessStartInfo(Device.Adb,"-s "+serial+" shell test -r /sdcard/DCIM/Camera"){UseShellExecute=false,CreateNoWindow=true})){
              if(!probe.WaitForExit(5000)){probe.Kill();continue;}
              if(probe.ExitCode!=0)continue;
            }
            bool found=false;
            foreach(var p in Process.GetProcessesByName("NubiaPhoneManager"))using(p){
              if(p.SessionId==Process.GetCurrentProcess().SessionId&&String.Equals(p.MainModule.FileName,exe,StringComparison.OrdinalIgnoreCase)){
                found=true;Refresh(p.MainWindowHandle);break;
              }
            }
            if(!found)Process.Start(new ProcessStartInfo(exe){UseShellExecute=false});
            seen=true;
          }catch{seen=false;}
        }
      }finally{guard.ReleaseMutex();}
    }
 }
}

using System;
using System.IO;
using System.Reflection;
class Tests {
    static void Reject(string list, string target) {
        try { Device.Choose(list, target); }
        catch (IOException) {return;}
        throw new Exception("Unsafe selection");
    }
    static void Main() {
        string one = "List of devices attached\r\nalpha\tdevice\r\n";
        string many = one+"beta\tdevice\n";
        Reject("", null);
        Reject(many, null);
        Reject(one, "beta");
        Reject("bad;command device\n",null);
        Reject("alpha unauthorized\nbeta offline\n",null);
        Reject("emulator-5554 device\n127.0.0.1:5555 device\n",null);
        if(Device.Choose(one,null)!="alpha" || Device.Choose(many,"beta")!="beta")throw new Exception();
        var app=Assembly.LoadFile(Path.GetFullPath("NubiaPhoneManager.exe"));
        foreach(var id in new[]{"manager","intro","loader","Microsoft.Web.WebView2.Core","Microsoft.Web.WebView2.WinForms"})
            using(var stream=app.GetManifestResourceStream(id))if(stream==null||stream.Length<100)throw new Exception(id);
        var lib=Assembly.LoadFile(Path.GetFullPath("Manager.dll"));
        using(var dex=lib.GetManifestResourceStream("album"))
            if(dex.ReadByte()!=100||dex.ReadByte()!=101||dex.ReadByte()!=120)throw new Exception("dex");
        var allowed=lib.GetType("Album").GetMethod("Allowed", BindingFlags.Static|BindingFlags.NonPublic);
        foreach(var path in new[]{"/sdcard/DCIM/Camera/a.jpg","/sdcard/Download/a.pdf","/sdcard/Download/../a.pdf","/sdcard/Download/app.exe","/sdcard/other/a.jpg"}){
            bool ok=(bool)allowed.Invoke(null,new object[]{path,Path.GetFileName(path)});
            if(ok!=(path=="/sdcard/DCIM/Camera/a.jpg"||path=="/sdcard/Download/a.pdf"))throw new Exception(path);
        }
        Console.WriteLine("PASS: device selection, embedded resources, file filters.");
    }
}

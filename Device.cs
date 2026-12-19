using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

internal static class Device
{
    internal static string Adb {
        get {
            var path = Environment.GetEnvironmentVariable("NPM_ADB");
            if (String.IsNullOrEmpty(path)) {
                var sdk = Environment.GetEnvironmentVariable("ANDROID_HOME");
                if (!String.IsNullOrEmpty(sdk)) path = Path.Combine(sdk, @"platform-tools\adb.exe");
            }
            if (String.IsNullOrEmpty(path) || !Regex.IsMatch(path, @"^[A-Za-z]:[\\/]") ||
                !File.Exists(path) || !String.Equals(Path.GetFileName(path),"adb.exe",StringComparison.OrdinalIgnoreCase))
                throw new IOException("请将 NPM_ADB 设为官方 adb.exe 的绝对路径，或设置 ANDROID_HOME。");
            return Path.GetFullPath(path);
        }
    }

    internal static string Choose(string output, string requested)
    {
        var ids = output.Split('\n').Select(x => Regex.Split(x.Trim(), @"\s+"))
            .Where(a => a.Length >= 2 && a[1] == "device" &&
                Regex.IsMatch(a[0], @"\A[A-Za-z0-9][A-Za-z0-9_.-]*\z") &&
                !a[0].StartsWith("emulator-") && !a[0].EndsWith("._adb-tls-connect._tcp"))
            .Select(a => a[0]).ToArray();
        if (!String.IsNullOrEmpty(requested)) ids = ids.Where(x => x == requested).ToArray();
        if (ids.Length != 1) throw new IOException(ids.Length == 0 ?
            "未找到已授权的目标手机，请检查 USB 调试和 NPM_SERIAL。" :
            "设备不唯一，请设置 NPM_SERIAL 并重启。");
        return ids[0];
    }

    internal static string Find()
    {
        using (var p = Process.Start(new ProcessStartInfo(Adb, "devices") {
            UseShellExecute=false, CreateNoWindow=true, RedirectStandardOutput=true
        })) {
            var output = p.StandardOutput.ReadToEndAsync();
            if (!p.WaitForExit(12000)) { p.Kill(); throw new IOException("ADB 超时"); }
            if (p.ExitCode != 0 || !output.Wait(2000)) throw new IOException("ADB 枚举失败");
            return Choose(output.Result, Environment.GetEnvironmentVariable("NPM_SERIAL"));
        }
    }
}

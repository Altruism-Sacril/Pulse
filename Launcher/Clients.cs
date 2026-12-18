using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace Pulse
{
    internal static class Clients
    {
        internal static readonly string Local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        internal static readonly string Home = Path.Combine(Local, "PulseLauncher");
        internal static readonly string Here = AppDomain.CurrentDomain.BaseDirectory;
        internal static bool LocalPath(string p)
        {
            if (string.IsNullOrEmpty(p) || p.Length > 420 || !Regex.IsMatch(p, @"^[A-Za-z]:[\\/]") || p.IndexOf(':', 2) != -1) return false;
            try
            {
                string root = Path.GetPathRoot(Path.GetFullPath(p));
                DriveType t = new DriveInfo(root).DriveType;
                return t == DriveType.Fixed || t == DriveType.Removable || t == DriveType.Ram;
            }
            catch { return false; }
        }

        // Metadata and neighbouring libraries distinguish the two Windows installations.
        // This is a path check, not an authenticity certificate.
        internal static bool Matches(string path)
        {
            try
            {
                if (!LocalPath(path) || !File.Exists(path) || !Path.GetFileName(path).Equals("osu!.exe",StringComparison.OrdinalIgnoreCase)) return false;
                string dir = Path.GetDirectoryName(path);
                FileVersionInfo info = FileVersionInfo.GetVersionInfo(path);
                return info.ProductName == "osu!(lazer)" && (info.CompanyName ?? "").StartsWith("ppy",StringComparison.OrdinalIgnoreCase)
                    && File.Exists(Path.Combine(dir,"osu.Game.dll")) && File.Exists(Path.Combine(dir,"osu.Framework.dll"));
            }
            catch { return false; }
        }

        private static string association(string name)
        {
            try
            {
                string command = (string)Registry.GetValue(@"HKEY_CLASSES_ROOT\" + name + @"\shell\open\command", "", "");
                if (String.IsNullOrEmpty(command)) return "";
                var m = Regex.Match(command, "^\\s*\"([^\"]+\\.exe)\"", RegexOptions.IgnoreCase);
                return m.Success ? m.Groups[1].Value : "";
            }
            catch { return ""; }
        }

        internal static string Find()
        {
            string saved = Read(Path.Combine(Home,"path.ini"),"Exe").Get("Exe");
            return new [] {saved,Path.Combine(Local,"osulazer","current","osu!.exe"),association("osulazer.File.osz")}
                .FirstOrDefault(Matches) ?? "";
        }

        internal static void Remember(string path)
        {
            if (!Matches(path)) return;
            Directory.CreateDirectory(Home);
            string file=Path.Combine(Home,"path.ini");
            if (File.Exists(file) && (File.GetAttributes(file) & FileAttributes.ReparsePoint) != 0) return;
            File.WriteAllText(file,"Exe="+path, Encoding.UTF8);
        }

        internal static ProcessStartInfo Plan(string path)
        {
            return new ProcessStartInfo { UseShellExecute=false,FileName=path,WorkingDirectory=Path.GetDirectoryName(path) };
        }

        internal static bool AlreadyRunning(string path)
        {
            bool found=false;
            foreach (Process game in Process.GetProcessesByName("osu!"))
            {
                try
                {
                    string running=game.MainModule.FileName;
                    if (string.Equals(running,path,StringComparison.OrdinalIgnoreCase) || Matches(running)) found=true;
                }
                catch { if (!game.HasExited) found=true; }
                finally { game.Dispose(); }
            }
            return found;
        }

        // Only a short whitelist of display preferences and file locations.
        internal static Dictionary<string,string> Read(string file, params string[] keys)
        {
            var info = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (!LocalPath(file) || !File.Exists(file) || new FileInfo(file).Length > 1024*1024) return info;
                var accept = new HashSet<string>(keys,StringComparer.OrdinalIgnoreCase);
                using (var stream = new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite | FileShare.Delete))
                using (var input = new StreamReader(stream, Encoding.UTF8, true))
                {
                    string line;
                    while ((line = input.ReadLine()) != null)
                    {
                        int n = line.IndexOf('=');
                        if (n <= 0 || n > 80) continue;
                        string k = line.Substring(0,n).Trim();
                        if (accept.Contains(k)) info[k] = line.Substring(n+1).Trim();
                    }
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return info;
        }

        internal static string Get(this IDictionary<string,string> data, string key, string alt = "")
        {
            string value;
            return data.TryGetValue(key, out value) && !string.IsNullOrWhiteSpace(value) ? value : alt;
        }

        internal static string LazerData(string install)
        {
            string dir=Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            dir=Path.Combine(dir,"osu");
            if (LocalPath(install) && File.Exists(Path.Combine(Path.GetDirectoryName(install),"framework.ini"))) dir=Path.GetDirectoryName(install);
            string pointer=Path.Combine(dir,"storage.ini");
            string target=Read(pointer, "FullPath").Get("FullPath");
            if (target.Length>0) return LocalPath(target) && Directory.Exists(target) ? Path.GetFullPath(target) : "";
            return dir;
        }

        internal static string NeedsSetup(string data)
        {
            var cfg=Read(Path.Combine(data,"framework.ini"),"FrameSync","ExecutionMode");
            if (!cfg.Get("FrameSync").Equals("Unlimited",StringComparison.OrdinalIgnoreCase))
                return Words.UnlimitedHint;
            if (!cfg.Get("ExecutionMode").Equals("MultiThreaded",StringComparison.OrdinalIgnoreCase))
                return Words.ThreadsHint;
            return "";
        }
    }
}

using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Pulse
{
    // One launcher preference. Read by the settings panel the next time it is created.
    internal static class Language
    {
        internal static readonly string Home = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PulseLauncher");

        internal static string Default(string code)
        {
            return code=="zh" || code=="ru" ? code : "en";
        }

        internal static bool Valid(string code)
        {
            return code=="ru" || code=="en" || code=="zh";
        }

        internal static string Read(string directory)
        {
            string fallback=Default(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
            try
            {
                var info=new FileInfo(Path.Combine(directory,"language.txt"));
                if (!info.Exists || info.Length!=2 || (info.Attributes & FileAttributes.ReparsePoint)!=0) return fallback;
                using (var stream = new FileStream(info.FullName,FileMode.Open,FileAccess.Read,FileShare.ReadWrite))
                {
                    string value=new string(new[]{(char)stream.ReadByte(),(char)stream.ReadByte()});
                    return Valid(value) ? value : fallback;
                }
            }
            catch (IOException) { return fallback; }
            catch (UnauthorizedAccessException) { return fallback; }
        }

        internal static bool Save(string directory,string value)
        {
            if (!Valid(value)) return false;
            try
            {
                Directory.CreateDirectory(directory);
                if ((File.GetAttributes(directory) & FileAttributes.ReparsePoint)!=0) return false;
                string file=Path.Combine(directory,"language.txt");
                if (File.Exists(file) && (File.GetAttributes(file) & FileAttributes.ReparsePoint)!=0) return false;
                File.WriteAllText(file,value,Encoding.ASCII);
                return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        internal static string Pick(string code,string ru,string en,string zh)
        {
            return code=="ru" ? ru : code=="zh" ? zh : en;
        }
    }
}

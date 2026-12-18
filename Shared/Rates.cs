using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Pulse
{
    // One small text format shared by the .NET Framework launcher and the .NET 10 add-on.
    internal sealed class Rates
    {
        internal const string Library = "osu.Game.Rulesets.Pulse.dll";
        internal const string Profile = "PulseLauncher.rates";
        internal readonly int Fps;
        internal readonly int Audio;

        internal Rates(int fps, int audio)
        {
            if (fps != 0 && (fps < 1000 || fps > 8000)) throw new ArgumentOutOfRangeException("fps");
            if (audio != 1000 && audio != 2000 && audio != 4000) throw new ArgumentOutOfRangeException("audio");
            Fps = fps;
            Audio = audio;
        }

        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, "Pulse/1 {0} {1}", Fps, Audio);
        }

        internal static Rates Parse(string text)
        {
            if (text == null || text.Length > 40) return null;
            string[] fields = text.Split(' ');
            int fps, audio;
            if (fields.Length != 3 || fields[0] != "Pulse/1"
                || !int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out fps)
                || !int.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out audio))
                return null;
            try
            {
                var value = new Rates(fps, audio);
                return value.ToString() == text ? value : null;
            }
            catch (ArgumentOutOfRangeException) { return null; }
        }

        internal static Rates Read(string directory)
        {
            try
            {
                string file = Path.Combine(directory, Profile);
                var info = new FileInfo(file);
                if (!info.Exists || info.Length > 40 || (info.Attributes & FileAttributes.ReparsePoint) != 0)
                    return null;
                using (var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
                {
                    byte[] data = new byte[41];
                    int length = stream.Read(data, 0, data.Length);
                    return stream.ReadByte() == -1 ? Parse(Encoding.ASCII.GetString(data, 0, length)) : null;
                }
            }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
            catch (ArgumentException) { return null; }
        }
    }
}

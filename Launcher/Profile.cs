using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Security.Cryptography;

namespace Pulse
{
    // Only the two Pulse files in the standard user add-ons directory are managed here.
    internal sealed class Profile
    {
        internal readonly string Folder;
        private readonly string library;
        private readonly string prefs;
        private static readonly byte[] bundled = loadLibrary();

        internal Profile(string data)
        {
            if (!Clients.LocalPath(data) || !Directory.Exists(data) || !File.Exists(Path.Combine(data,"framework.ini")))
                throw new InvalidOperationException(Words.FirstRun);
            Folder = Path.Combine(Path.GetFullPath(data),"rulesets");
            library = Path.Combine(Folder,Rates.Library);
            prefs = Path.Combine(Folder,Rates.Profile);
        }

        private static byte[] loadLibrary()
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(Rates.Library))
            using (var buffer = new MemoryStream())
            {
                if (stream == null) throw new InvalidOperationException(Words.MissingAddOn);
                stream.CopyTo(buffer);
                return buffer.ToArray();
            }
        }

        internal static bool IsOurLibrary(string path)
        {
            var info = new FileInfo(path);
            if (!info.Exists || info.Length != bundled.Length || (info.Attributes & FileAttributes.ReparsePoint) != 0) return false;
            using (var stream = new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))
            {
                for (int i=0; i<bundled.Length; i++) if (stream.ReadByte()!=bundled[i]) return false;
                return stream.ReadByte()==-1;
            }
        }

        // Only the exact v1.0.0 release is eligible for an in-place upgrade.
        // Never load a plugin or trust version metadata from a file in rulesets.
        private const string previousHash = "65F58702DC18A346702356A1514778FDAD7FE580070A5D2C0DE5CCF71FB725C9";
        private static bool previousVersion(string path)
        {
            var info = new FileInfo(path);
            if (!info.Exists || info.Length!=14848 || (info.Attributes & FileAttributes.ReparsePoint)!=0) return false;
            using (var stream = new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))
            using (var hash = SHA256.Create())
                return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-","")==previousHash;
        }

        internal bool NeedsUpdate { get; private set; }

        private static void rejectRedirect(string path)
        {
            try
            {
                if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidOperationException(Words.NoLinks);
            }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
        }

        internal Rates Inspect()
        {
            rejectRedirect(Folder);
            rejectRedirect(library);
            rejectRedirect(prefs);
            NeedsUpdate=previousVersion(library);
            if (File.Exists(library) && !NeedsUpdate && !IsOurLibrary(library))
                throw new InvalidOperationException(Words.VersionConflict);
            Rates rates = Rates.Read(Folder);
            if (File.Exists(prefs) && rates==null)
                throw new InvalidOperationException(Words.UnknownFile);
            if (File.Exists(library) && rates==null)
                throw new InvalidOperationException(Words.NoSettings);
            return File.Exists(library) ? rates : null;
        }

        // Same-directory rename with write-through. File.Replace can require WRITE_DAC
        // on the old file even when the user has permission to update its contents.
        [DllImport("kernel32.dll", EntryPoint="MoveFileExW", CharSet=CharSet.Unicode, SetLastError=true, ExactSpelling=true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool moveFile(string source,string destination,uint flags);

        private static void write(string file, byte[] bytes, bool replace)
        {
            string temp = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var stream = new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                {
                    stream.Write(bytes,0,bytes.Length);
                    stream.Flush(true);
                }
                const uint replaceExisting = 1, writeThrough = 8;
                if (!moveFile(temp,file,writeThrough | (replace ? replaceExisting : 0)))
                    throw new IOException("Cannot save the Pulse profile.",Marshal.GetHRForLastWin32Error());
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }

        internal bool CanRemove()
        {
            rejectRedirect(Folder);
            return IsOurLibrary(library) || previousVersion(library) || (!File.Exists(library) && Rates.Read(Folder)!=null);
        }

        internal void Save(Rates wanted, bool allowUpgrade=false)
        {
            if (wanted==null) throw new ArgumentNullException("wanted");
            var current=Inspect();
            if (File.Exists(library+".broken"))
                throw new InvalidOperationException(Words.Disabled);
            if (File.Exists(Path.Combine(Folder,"osu.Game.Rulesets.CustomFps.dll")))
                throw new InvalidOperationException(Words.Conflict);
            bool upgrading=NeedsUpdate;
            if (upgrading && !allowUpgrade) throw new InvalidOperationException(Words.UpgradeHint);
            bool sameRates=current!=null && current.ToString()==wanted.ToString();
            if (sameRates && !upgrading) return;
            Directory.CreateDirectory(Folder);
            rejectRedirect(Folder);
            bool existed=File.Exists(prefs);
            Rates old=Rates.Read(Folder);
            if (existed && old==null) throw new InvalidOperationException(Words.CheckPrefs);
            byte[] previous=upgrading ? File.ReadAllBytes(library) : null;
            if (!sameRates) write(prefs,Encoding.ASCII.GetBytes(wanted.ToString()),existed);
            try
            {
                if (upgrading)
                {
                    if (!previousVersion(library)) throw new InvalidOperationException(Words.VersionConflict);
                    write(library,bundled,true);
                }
                else if (current==null) write(library,bundled,false);
                var actual=Inspect();
                if (NeedsUpdate || actual==null || actual.ToString()!=wanted.ToString()) throw new IOException(Words.CheckDir);
            }
            catch
            {
                if (upgrading && IsOurLibrary(library)) write(library,previous,true);
                if (!sameRates)
                {
                    if (old==null && !File.Exists(library)) File.Delete(prefs);
                    else if (old!=null) write(prefs,Encoding.ASCII.GetBytes(old.ToString()),true);
                }
                throw;
            }
        }

        internal void Remove()
        {
            rejectRedirect(Folder);
            rejectRedirect(library);
            rejectRedirect(prefs);
            if (File.Exists(library))
            {
                if (!IsOurLibrary(library) && !previousVersion(library)) throw new InvalidOperationException(Words.ForeignVersion);
                File.Delete(library);
            }
            if (Rates.Read(Folder)!=null) File.Delete(prefs);
        }
    }
}

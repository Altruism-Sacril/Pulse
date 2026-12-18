using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Pulse
{
    internal static class Checks
    {
        private static int tests;
        private static void Check(bool v,string message)
        {
            if (!v) throw new InvalidOperationException(message);
            tests++;
        }
        private static void Reject(Action action,string name)
        {
            bool refused = false;
            try { action(); }
            catch (Exception ex) { refused = ex is InvalidOperationException || ex is IOException || ex is UnauthorizedAccessException; }
            Check(refused,name);
        }

        private static void Render(MainWindow m,string mode)
        {
            FrameworkElement root=(FrameworkElement)m.View.Content;
            var size=new Size(m.View.Width,m.View.Height);
            root.Measure(size);
            root.Arrange(new Rect(size));
            root.UpdateLayout();
            RenderTargetBitmap t=new RenderTargetBitmap((int)size.Width,(int)size.Height,96,96,PixelFormats.Pbgra32);
            t.Render(root);
            var p=new PngBitmapEncoder();
            p.Frames.Add(BitmapFrame.Create(t));
            using(var file=File.Create(Path.Combine(Clients.Here,"test-"+mode+".png"))) p.Save(file);
        }

        private static void Storage(string root)
        {
            string fp=Path.Combine(root,"framework.ini");
            const string original="FrameSync = Unlimited\r\nExecutionMode = MultiThreaded\r\nUnrelated = 123\r\n";
            File.WriteAllText(fp,original);
            Check(Clients.NeedsSetup(root)=="","ready");
            File.WriteAllText(fp,"FrameSync = Limit2x\nExecutionMode = MultiThreaded");
            Check(Clients.NeedsSetup(root).Contains("Unlimited"),"explain game limiter");
            File.WriteAllText(fp,"FrameSync = Unlimited\nExecutionMode = SingleThread");
            Check(Clients.NeedsSetup(root).Contains("Multi-threaded"),"explain execution mode");
            File.WriteAllText(fp,original);
            Profile p=new Profile(root);
            string prefs=Path.Combine(p.Folder,Rates.Profile);
            string dll=Path.Combine(p.Folder,Rates.Library);
            Check(p.Inspect()==null && !p.CanRemove(),"not installed");
            Check(!Directory.Exists(p.Folder),"inspect is read-only");
            Directory.CreateDirectory(p.Folder);
            string neighbour=Path.Combine(p.Folder,"osu.Game.Rulesets.Other.dll");
            File.WriteAllText(neighbour,"keep");
            p.Save(new Rates(2000,1000));
            Check(p.CanRemove() && Profile.IsOurLibrary(dll),"has embedded addon");
            Check(p.Inspect().Fps==2000 && p.Inspect().Audio==1000,"installed");
            DateTime stamp=File.GetLastWriteTimeUtc(dll);
            p.Save(new Rates(2000,1000));
            Check(File.GetLastWriteTimeUtc(dll)==stamp,"no reinstall");
            p.Save(new Rates(0,2000));
            Check(p.Inspect().Fps==0 && p.Inspect().Audio==2000,"uncapped");
            Check(File.GetLastWriteTimeUtc(dll)==stamp,"only settings changed");
            // A failed commit must not truncate the existing file or leave a partial profile.
            using (var locked=new FileStream(prefs,FileMode.Open,FileAccess.Read,FileShare.Read))
                Reject(delegate {p.Save(new Rates(3750,4000));},"locked file");
            Check(p.Inspect().Fps==0 && p.Inspect().Audio==2000,"old rates survived a failed save");
            p.Save(new Rates(3750,4000));
            Check(p.Inspect().Fps==3750 && p.Inspect().Audio==4000,"custom");
            p.Remove();
            Check(!File.Exists(prefs) && !File.Exists(dll),"removed both");
            Check(File.ReadAllText(neighbour)=="keep","unrelated add-on preserved");
            File.WriteAllText(dll,"different");
            Reject(delegate {p.Save(new Rates(2000,1000));},"refuse replacement");
            Reject(delegate {p.Remove();},"refuse removal");
            Check(File.ReadAllText(dll)=="different" && !File.Exists(prefs),"no partial installation");
            File.Delete(dll);
            File.WriteAllText(prefs,"foreign data");
            Reject(delegate {p.Save(new Rates(2000,1000));},"unknown settings");
            p.Remove();
            Check(File.ReadAllText(prefs)=="foreign data","unknown file left intact");
            File.Delete(prefs);
            string collision=Path.Combine(p.Folder,"osu.Game.Rulesets.CustomFps.dll");
            File.WriteAllText(collision,"another limiter");
            Reject(delegate {p.Save(new Rates(2000,1000));},"conflicting add-on");
            File.Delete(collision);
            File.WriteAllText(dll+".broken","disabled");
            Reject(delegate {p.Save(new Rates(2000,1000));},"respect game disabling add-on");
            Check(!File.Exists(dll) && !File.Exists(prefs),"no reinstall when disabled");
            File.Delete(dll+".broken");
            Directory.CreateDirectory(dll);
            Reject(delegate {p.Save(new Rates(2000,1000));},"failed install");
            Check(!File.Exists(prefs),"rollback");
            Directory.Delete(dll);
            Check(File.ReadAllText(fp)==original,"game settings untouched");
            Check(Directory.GetFiles(p.Folder,"*.tmp").Length==0,"no temporary files");
        }

        private static void Ui(string root)
        {
            Check(Language.Save(root,"ru"),"create test preference");
            var m=new MainWindow("",root);
            Check(m.Selected().Fps==2000 && m.Selected().Audio==1000,"defaults");
            Check(m.Ui<Button>("Play").IsEnabled,"ready");
            Render(m,"start");
            Check(m.Ui<RadioButton>("LangRu").IsChecked==true,"read Russian preference");
            Check(m.Ui<Button>("Play").Content.ToString()=="Подключить и играть","Russian primary");
            Check(m.Ui<TextBlock>("HintText").Text=="Pulse включится вместе с игрой. Риск бана не гарантируем.","Russian pre-install notice");
            Check(Words.Warning.Contains("блокировка аккаунта"),"Russian confirmation explains risk");
            m.Ui<RadioButton>("LangEn").IsChecked=true;
            Check(Language.Read(root)=="en","save English preference");
            Check(m.Ui<Button>("Play").Content.ToString()=="Install and play","English primary");
            Check(m.Ui<TextBlock>("HintText").Text.Contains("account ban") && Words.Warning.Contains("own risk"),"English risk notice");
            Check(m.Ui<Button>("Normal").Content.ToString()=="Play without Pulse","English secondary");
            Check(m.Ui<TextBlock>("Interval").Text.Contains("0.5"),"English decimal point");
            Render(m,"en");
            m.Ui<RadioButton>("LangZh").IsChecked=true;
            Check(Language.Read(root)=="zh","save Chinese preference");
            Check(m.Ui<Button>("Play").Content.ToString()=="安装并启动","Chinese primary");
            Check(m.Ui<TextBlock>("HintText").Text.Contains("封号风险") && Words.Warning.Contains("自行承担风险"),"Chinese risk notice");
            Check(m.Ui<RadioButton>("Free").Content.ToString()=="不限制","Chinese unlimited choice");
            Check(m.Ui<TextBlock>("HintTitle").Text.Contains("启动"),"Chinese help");
            Render(m,"zh");
            var reopened=new MainWindow("",root);
            Check(reopened.Ui<RadioButton>("LangZh").IsChecked==true,"language after reopening");
            Check(!Language.Save(root,"xx") && Language.Read(root)=="zh","reject invalid language");
            m.Ui<RadioButton>("LangRu").IsChecked=true;
            Check(m.Ui<TextBlock>("Interval").Text.Contains("0,5"),"Russian decimal comma");
            m.Ui<RadioButton>("F2").IsChecked=false;
            Check(m.Selected()==null,"missing selection must not uncap");
            m.Ui<RadioButton>("Free").IsChecked=true;
            m.Ui<RadioButton>("A2").IsChecked=true;
            Check(m.Selected().Fps==0 && m.Selected().Audio==2000,"unlimited and audio");
            Render(m,"free");
            m.Ui<RadioButton>("F4").IsChecked=true;
            m.Ui<RadioButton>("A4").IsChecked=true;
            Check(m.Selected().Fps==4000 && m.Selected().Audio==4000,"4k");
            m.Ui<RadioButton>("Other").IsChecked=true;
            var box=m.Ui<TextBox>("FpsBox");
            foreach(string invalid in new[]{"","-1","1.50","999","8001","0","00","10aa","+3000"," 12"})
            {
                box.Text=invalid;
                Check(m.Selected()==null && !m.Ui<Button>("Play").IsEnabled,"invalid choice "+invalid);
            }
            foreach(string valid in new[]{"1000","8000","1440","2500"})
            {
                box.Text=valid;
                Check(m.Selected().Fps==int.Parse(valid) && m.Ui<Button>("Play").IsEnabled,"valid choice "+valid);
            }
            Render(m,"custom");
            m.Ui<RadioButton>("LangEn").IsChecked=true;
            Check(m.Selected().Fps==2500 && m.Selected().Audio==4000,"preserve FPS and audio across languages");
            Render(m,"custom-en");
            m.Ui<RadioButton>("LangZh").IsChecked=true;
            Check(m.Selected().Fps==2500 && m.Selected().Audio==4000,"preserve Chinese custom");
            Render(m,"custom-zh");
            m.Ui<RadioButton>("LangRu").IsChecked=true;
            m.Ui<Button>("Reset").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(m.Selected().Fps==2000 && m.Selected().Audio==1000,"reset selection");
            var p=new Profile(root);
            p.Save(new Rates(2700,2000));
            var installed=new MainWindow("",root);
            Check(installed.Selected().Fps==2700 && installed.Selected().Audio==2000,"remember rates");
            Render(installed,"active");
            p.Remove();
            var missing=new MainWindow("");
            Check(missing.Ui<Button>("Play").IsEnabled && !missing.Ui<Button>("Normal").IsEnabled,"missing game");
            Render(missing,"missing");
            var path=Clients.Find();
            Console.WriteLine("Local client detected (read only) = "+Clients.Matches(path));
            if (Clients.Matches(path))
            {
                var app=new MainWindow(path);
                Console.WriteLine("Normal launch prompt = "+app.Ui<Button>("Play").Content+"; ready = "+app.Ui<Button>("Play").IsEnabled);
            }
        }

        // An optional release fixture exercises upgrade paths without loading the input DLL.
        private static void Upgrade(string root,string fixture)
        {
            var profile=new Profile(root);
            string prefs=Path.Combine(profile.Folder,Rates.Profile);
            string library=Path.Combine(profile.Folder,Rates.Library);
            Directory.CreateDirectory(profile.Folder);
            File.Copy(fixture,library,false);
            var choice=new Rates(8000,4000);
            File.WriteAllText(prefs,choice.ToString(),System.Text.Encoding.ASCII);
            DateTime stamp=File.GetLastWriteTimeUtc(prefs);
            Check(profile.Inspect().ToString()==choice.ToString() && profile.NeedsUpdate,"recognise release 1.0.0");
            var window=new MainWindow("",root);
            Check(window.Selected().ToString()==choice.ToString(),"read previous choices");
            Check(window.Ui<Button>("Play").Content.ToString()==Words.Upgrade,"update prompt");
            Render(window,"upgrade");
            Reject(delegate {profile.Save(choice);},"upgrade requires explicit consent");
            Check(profile.Inspect().ToString()==choice.ToString() && profile.NeedsUpdate,"cancel keeps old files");
            using(var locked=new FileStream(library,FileMode.Open,FileAccess.Read,FileShare.Read))
                Reject(delegate {profile.Save(new Rates(2500,1000),true);},"upgrade while locked");
            Check(profile.Inspect().ToString()==choice.ToString() && profile.NeedsUpdate,"failed update restores rates");
            // Attempt a second update with a different library of exactly the same size.
            byte[] altered=File.ReadAllBytes(library);
            altered[0]^=1;
            File.WriteAllBytes(library,altered);
            Reject(delegate {profile.Save(choice,true);},"different hash refused");
            Reject(delegate {profile.Remove();},"unknown file cannot be deleted");
            File.Copy(fixture,library,true);
            stamp=File.GetLastWriteTimeUtc(prefs);
            profile.Save(choice,true);
            Check(Profile.IsOurLibrary(library) && !profile.NeedsUpdate,"upgrade to embedded version");
            Check(profile.Inspect().ToString()==choice.ToString(),"preserve saved rates");
            Check(stamp==File.GetLastWriteTimeUtc(prefs),"no rewrite of unchanged profile");
            profile.Remove();
            Check(!File.Exists(library) && !File.Exists(prefs),"remove upgraded release");
        }

        [STAThread]
        public static int Main(string[] args)
        {
            var app=new Application();
            string root=Path.Combine(Clients.Here,"test-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            try
            {
                foreach(string invalid in new[]{null,"","1000","Pulse/1 0 0","Pulse/1 2000 0","Pulse/1 700 1000","Pulse/2 2000 1000","Pulse/1 9999 1000","Pulse/1 1000 8000","Pulse/1 0 1000\n","Pulse/1 -1 2000","Pulse/1 02000 1000","Pulse/1 2000  1000"})
                    Check(Rates.Parse(invalid)==null,"reject invalid profile");
                foreach(int fps in new[]{0,1000,1234,2000,4000,8000}) foreach(int audio in new[]{1000,2000,4000})
                {
                    Rates original=new Rates(fps,audio);
                    Check(Rates.Parse(original.ToString()).ToString()==original.ToString(),"profile round trip");
                }
                Check(!Clients.LocalPath(@"\\host\share\game.exe"),"no network location");
                Check(!Clients.LocalPath(@"C:\folder\game.exe:stream"),"no alternate streams");
                Check(!Clients.LocalPath("https://example.com/"),"no URLs");
                Check(!Clients.Matches(Assembly.GetExecutingAssembly().Location),"no arbitrary launch");
                var start=Clients.Plan(@"C:\Game path\osu!.exe");
                Check(!start.UseShellExecute && start.Arguments=="" && start.WorkingDirectory==@"C:\Game path","direct launch");
                using(var resource=Assembly.GetExecutingAssembly().GetManifestResourceStream("Pulse.Notices.md"))
                    Check(resource!=null && resource.Length>1000,"notices embedded");
                Storage(root);
                Ui(root);
                if (args.Length==1) Upgrade(root,args[0]);
                Console.WriteLine("Passed "+tests+" checks.");
                return 0;
            }
            catch(Exception e)
            {
                Console.Error.WriteLine(e);
                return 1;
            }
            finally
            {
                app.Shutdown();
                if (Path.GetDirectoryName(Path.GetFullPath(root)).TrimEnd('\\')==Path.GetFullPath(Clients.Here).TrimEnd('\\')
                    && Path.GetFileName(root).StartsWith("test-",StringComparison.Ordinal) && Directory.Exists(root))
                    Directory.Delete(root,true);
            }
        }
    }
}

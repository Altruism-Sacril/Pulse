using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Microsoft.Win32;

[assembly: AssemblyTitle("Pulse Launcher")]
[assembly: AssemblyDescription("Independent Windows launcher for osu!lazer")]
[assembly: AssemblyProduct("Pulse Launcher")]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]

namespace Pulse
{
    internal sealed class MainWindow
    {
        internal readonly Window View;
        private string exe;
        private string data;
        private string problem="";
        private string needsSetup="";
        private Profile profile;
        private Rates installed;
        private bool canRemove;
        private bool busy;
        private bool loading;
        private bool missing;
        private readonly string languageDirectory;

        internal T Ui<T>(string name) where T:FrameworkElement { return (T)View.FindName(name); }
        private Button button(string name) { return Ui<Button>(name); }
        private RadioButton radio(string name) { return Ui<RadioButton>(name); }
        private TextBlock label(string name) { return Ui<TextBlock>(name); }

        internal MainWindow(string game, string sampleData=null)
        {
            using (var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Pulse.Main.xaml"))
                View=(Window)XamlReader.Load(stream);
            // Keep every selection local to its window, including off-screen accessibility tests.
            string scope=Guid.NewGuid().ToString("N");
            foreach(string name in new[]{"LangRu","LangEn","LangZh","F2","F4","Free","Other","A1","A2","A4"})
                radio(name).GroupName+=scope;
            languageDirectory=sampleData ?? Language.Home;
            Words.Code=Language.Read(languageDirectory);
            radio(Words.Code=="zh"?"LangZh":Words.Code=="en"?"LangEn":"LangRu").IsChecked=true;
            applyLanguage();
            foreach(string name in new[]{"LangRu","LangEn","LangZh"})
                radio(name).Checked+=changeLanguage;
            var area=SystemParameters.WorkArea;
            double scale=Math.Min(1,Math.Min((area.Height-18)/View.Height,(area.Width-18)/View.Width));
            if (scale>0 && scale<1)
            {
                ((FrameworkElement)View.Content).LayoutTransform=new ScaleTransform(scale,scale);
                View.Width=Math.Ceiling(View.Width*scale);
                View.Height=Math.Ceiling(View.Height*scale);
            }
            Ui<Border>("Top").MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e)
            {
                if(e.LeftButton==MouseButtonState.Pressed) View.DragMove();
            };
            button("Min").Click+=delegate { View.WindowState=WindowState.Minimized; };
            button("Quit").Click+=delegate { View.Close(); };
            View.PreviewKeyDown+=delegate(object sender,KeyEventArgs e) { if(e.Key==Key.Escape) View.Close(); };
            button("About").Click+=delegate
            {
                string notices;
                using (var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Pulse.Notices.md"))
                using (var reader=new StreamReader(stream)) notices=reader.ReadToEnd();
                var about=new Window {
                    Owner=View,Title="Pulse Launcher 1.1.0",Width=Math.Min(View.Width,540),
                    Height=Math.Min(View.Height,475),WindowStartupLocation=WindowStartupLocation.CenterOwner,
                    Background=View.Background,Foreground=View.Foreground,ShowInTaskbar=false
                };
                about.Content=new TextBox {
                    IsReadOnly=true,TextWrapping=TextWrapping.Wrap,FontSize=14,Padding=new Thickness(18),BorderThickness=new Thickness(0),
                    Background=View.Background,Foreground=View.Foreground,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                    Text=Words.AboutText+notices
                };
                about.PreviewKeyDown+=delegate(object src,KeyEventArgs e) { if(e.Key==Key.Escape) about.Close(); };
                about.ShowDialog();
            };
            button("Explain").Click+=delegate
            {
                dialog(Words.AudioTitle,Words.AudioIntro+Words.AudioRates+Words.AudioInfo+Words.AudioAdvice,null);
            };
            foreach(string name in new[]{"F2","F4","Free","Other","A1","A2","A4"})
                radio(name).Checked+=delegate { if (!loading) redraw(); };
            radio("Other").Click+=delegate { var box=Ui<TextBox>("FpsBox"); box.Focus(); box.SelectAll(); };
            Ui<TextBox>("FpsBox").TextChanged+=delegate { if (!loading) redraw(); };
            button("Browse").Click+=delegate { browse(); };
            button("Play").Click+=delegate { if (missing) browse(); else act(true,true); };
            button("Normal").Click+=delegate { act(false,true); };
            button("Reset").Click+=delegate { if (canRemove) act(false,false); else choose(new Rates(2000,1000)); };
            inspect(game,sampleData);
        }

        private void applyLanguage()
        {
            View.Language=XmlLanguage.GetLanguage(Words.Code=="ru"?"ru-RU":Words.Code=="zh"?"zh-CN":"en-US");
            View.FontFamily=new FontFamily("Segoe UI, Microsoft YaHei UI, Microsoft YaHei, SimSun");
            Words.Apply(View);
        }

        private void changeLanguage(object source,RoutedEventArgs args)
        {
            string code=(string)((RadioButton)source).Tag;
            if (code==Words.Code || !Language.Valid(code)) return;
            Words.Code=code;
            applyLanguage();
            if (!missing)
            {
                if (problem.Length>0)
                {
                    try
                    {
                        profile=new Profile(data);
                        canRemove=profile.CanRemove();
                        installed=profile.Inspect();
                        problem="";
                    }
                    catch (Exception ex) { problem=readable(ex); }
                }
                needsSetup=Clients.NeedsSetup(data);
            }
            redraw();
            if (!Language.Save(languageDirectory,code)) hint(Words.FailedSave,Words.ThisWindow,true);
        }

        private void inspect(string game,string sampleData=null)
        {
            exe=game;
            data=sampleData ?? Clients.LazerData(exe);
            profile=null;
            installed=null;
            problem=needsSetup="";
            canRemove=false;
            missing=sampleData==null && !Clients.Matches(exe);
            if (!missing)
            {
                try
                {
                    profile=new Profile(data);
                    canRemove=profile.CanRemove();
                    installed=profile.Inspect();
                    needsSetup=Clients.NeedsSetup(data);
                }
                catch(Exception e) { problem=readable(e); }
            }
            choose(installed ?? new Rates(2000,1000));
        }

        private void choose(Rates rates)
        {
            loading=true;
            Ui<TextBox>("FpsBox").Text=(rates.Fps==0 || rates.Fps==2000 || rates.Fps==4000 ? 3000 : rates.Fps).ToString(CultureInfo.InvariantCulture);
            radio(rates.Fps==2000?"F2":rates.Fps==4000?"F4":rates.Fps==0?"Free":"Other").IsChecked=true;
            radio(rates.Audio==4000?"A4":rates.Audio==2000?"A2":"A1").IsChecked=true;
            loading=false;
            redraw();
        }

        internal Rates Selected()
        {
            if (radio("F2").IsChecked!=true && radio("F4").IsChecked!=true
                && radio("Free").IsChecked!=true && radio("Other").IsChecked!=true) return null;
            if (radio("A1").IsChecked!=true && radio("A2").IsChecked!=true && radio("A4").IsChecked!=true) return null;
            int fps=radio("F2").IsChecked==true?2000:radio("F4").IsChecked==true?4000:0;
            if (radio("Other").IsChecked==true &&
                (!int.TryParse(Ui<TextBox>("FpsBox").Text,NumberStyles.None,CultureInfo.InvariantCulture,out fps) || fps<1000 || fps>8000))
                return null;
            return new Rates(fps,radio("A4").IsChecked==true?4000:radio("A2").IsChecked==true?2000:1000);
        }

        private void hint(string title,string text,bool warning=false)
        {
            label("HintTitle").Foreground=new SolidColorBrush(warning?Color.FromRgb(255,209,139):Color.FromRgb(187,221,255));
            label("HintTitle").Text=title;
            label("HintText").Text=text;
        }

        private void redraw()
        {
            Rates selection=Selected();
            bool valid=selection!=null;
            bool custom=radio("Other").IsChecked==true;
            label("FpsNote").Visibility=custom?Visibility.Collapsed:Visibility.Visible;
            Ui<StackPanel>("CustomRow").Visibility=custom?Visibility.Visible:Visibility.Collapsed;
            label("Range").Text=valid?Words.NumberInfo:Words.NumberError;
            label("Range").Foreground=valid?Brushes.LightGray:Brushes.Orange;
            label("Interval").Text=!valid?"":selection.Fps==0?Words.NoLimit:
                Words.Target+(1000d/selection.Fps).ToString("0.###",CultureInfo.GetCultureInfo(Words.Code=="ru"?"ru-RU":"en-US"))+Words.FrameTime;
            label("FpsNote").Text=radio("Free").IsChecked==true?Words.HighPower:
                radio("F4").IsChecked==true?Words.Powerful:Words.Start2000;
            label("AudioNote").Text=radio("A1").IsChecked==true?Words.Sound1:
                radio("A2").IsChecked==true?Words.Sound2:
                Words.Sound4;
            button("Play").IsEnabled=!busy && (missing || (valid && problem.Length==0));
            button("Normal").IsEnabled=!busy && !missing && (problem.Length==0 || canRemove || profile==null);
            button("Reset").Content=canRemove?Words.Remove:Words.Reset;
            button("Reset").Visibility=!canRemove && valid && selection.Fps==2000 && selection.Audio==1000?Visibility.Hidden:Visibility.Visible;
            bool upgrading=profile!=null && profile.NeedsUpdate;
            button("Play").Content=missing?Words.FindGame:upgrading?Words.Upgrade:installed==null?Words.Install:
                valid && installed.ToString()==selection.ToString()?Words.Play:Words.SaveAndPlay;
            button("Browse").Visibility=missing?Visibility.Hidden:Visibility.Visible;
            if (missing) hint(Words.WhereGame,Words.Locate,true);
            else if (problem.Length!=0) hint(Words.CheckInstall,problem,true);
            else if (needsSetup.Length!=0) hint(Words.OpenOptions,needsSetup,true);
            else if (upgrading) hint(Words.UpgradeTitle,Words.UpgradeHint);
            else if (installed==null) hint(Words.EachLaunch,
                Words.BeforeInstall);
            else hint(Words.Enabled,
                Words.CheckRates);
        }

        private static string readable(Exception e)
        {
            if (e is UnauthorizedAccessException) return Words.NoAccess;
            if (e is InvalidOperationException) return e.Message;
            return Words.CheckDisk;
        }

        private void browse()
        {
            var dialog=new OpenFileDialog {
                Title=Words.SelectPath,Filter="osu!lazer|osu!.exe",CheckFileExists=true,Multiselect=false
            };
            if (dialog.ShowDialog(View)!=true) return;
            if (!Clients.Matches(dialog.FileName))
            {
                hint(Words.NoLazer,Words.BrowseHint,true);
                return;
            }
            inspect(dialog.FileName);
            try { Clients.Remember(exe); }
            catch { hint(Words.NotSaved,Words.ChooseAgain,true); }
        }

        private bool dialog(string title,string body,string accept)
        {
            var popup=new Window {
                Owner=View, Title=title, ShowInTaskbar=false, Width=Math.Min(View.Width,510),
                SizeToContent=SizeToContent.Height, MaxHeight=SystemParameters.WorkArea.Height-20,
                WindowStartupLocation=WindowStartupLocation.CenterOwner, ResizeMode=ResizeMode.NoResize,
                Background=View.Background, Foreground=View.Foreground, FontFamily=View.FontFamily,
                Language=View.Language
            };
            var box=new DockPanel { Margin=new Thickness(22) };
            var actions=new StackPanel { Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,
                Margin=new Thickness(0,20,0,0) };
            var cancel=new Button { Content=accept==null?(string)View.Resources["TextClose"]:Words.Cancel,
                IsCancel=true,IsDefault=accept==null,Style=(Style)View.Resources[typeof(Button)],MinWidth=94,MinHeight=36 };
            actions.Children.Add(cancel);
            if (accept!=null)
            {
                var confirm=new Button { Content=accept,Style=(Style)View.Resources[typeof(Button)],Margin=new Thickness(10,0,0,0),
                    Background=(Brush)View.Resources["Mint"],Foreground=Brushes.Black,MinWidth=105,MinHeight=36 };
                confirm.Click+=delegate { popup.DialogResult=true; };
                actions.Children.Add(confirm);
            }
            DockPanel.SetDock(actions,Dock.Bottom);
            box.Children.Add(actions);
            var heading=new TextBlock { Text=title,FontSize=21,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,14) };
            DockPanel.SetDock(heading,Dock.Top);
            box.Children.Add(heading);
            box.Children.Add(new ScrollViewer {
                VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
                MaxHeight=Math.Max(110,SystemParameters.WorkArea.Height-220),
                Content=new TextBlock { Text=body,FontSize=15,TextWrapping=TextWrapping.Wrap }
            });
            popup.Content=box;
            popup.Loaded+=delegate { cancel.Focus(); };
            return popup.ShowDialog()==true;
        }

        private bool consent(bool install,bool play)
        {
            if (install && profile.NeedsUpdate)
                return dialog(Words.UpgradeQuestion,Words.UpgradeBody+Words.Warning+profile.Folder,Words.Upgrade);
            if (install)
                return dialog(Words.Confirm,Words.AddFiles+profile.Folder+"\n\n"+Words.Warning+Words.BeforePlay,Words.Install);
            return dialog(Words.RemoveTitle,Words.AddonRemove+(play?Words.AndLaunch:Words.Question)+Words.KeepOthers,
                play?(string)View.Resources["TextVanilla"]:Words.Remove);
        }

        private void act(bool enable,bool launch)
        {
            if (busy) return;
            busy=true;
            try
            {
                if (!Clients.Matches(exe)) { inspect(""); return; }
                if (Clients.AlreadyRunning(exe)) { hint(Words.Running,Words.CloseFirst,true); return; }
                string live=Clients.LazerData(exe);
                if (!string.Equals(data,live,StringComparison.OrdinalIgnoreCase))
                {
                    inspect(exe);
                    hint(Words.LocationChanged,Words.DoubleCheck,true);
                    return;
                }
                bool remove=profile!=null && profile.CanRemove();
                if (enable && (Selected()==null || profile==null)) return;
                bool install=enable && profile.Inspect()==null;
                bool upgrade=enable && profile.NeedsUpdate;
                if (install || upgrade || (!enable && remove))
                {
                    if (!consent(enable,launch)) return;
                    if (Clients.AlreadyRunning(exe)) { hint(Words.AlreadyOpen,Words.Retry,true); return; }
                }
                if (enable) profile.Save(Selected(),upgrade);
                else if (remove) profile.Remove();
                if (!launch)
                {
                    inspect(exe);
                    hint(Words.Removed,Words.BackToNormal);
                    return;
                }
                using (Process p=Process.Start(Clients.Plan(exe)))
                {
                    if (p==null) throw new InvalidOperationException(Words.StartError);
                }
                View.Close();
            }
            catch (Exception ex)
            {
                inspect(exe);
                hint(Words.Failed,readable(ex),true);
            }
            finally
            {
                busy=false;
                button("Play").IsEnabled=missing || (Selected()!=null && problem.Length==0);
                button("Normal").IsEnabled=!missing && (problem.Length==0 || canRemove || profile==null);
            }
        }
    }

    internal static class Program
    {
        [STAThread]
        public static void Main()
        {
            bool first;
            using (var guard=new Mutex(true,@"Local\PulseLauncher.1.0",out first))
            {
                if (!first) { MessageBox.Show(Words.AlreadyRunning,"Pulse Launcher"); return; }
                try
                {
                    var app=new Application();
                    app.Run(new MainWindow(Clients.Find()).View);
                }
                catch (Exception)
                {
                    MessageBox.Show(Words.OpenError,
                        "Pulse Launcher",MessageBoxButton.OK,MessageBoxImage.Warning);
                }
                finally { guard.ReleaseMutex(); }
            }
        }
    }
}

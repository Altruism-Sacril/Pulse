using System.Windows;

namespace Pulse
{
    internal static class Words
    {
        internal static string Code=Language.Read(Language.Home);
        private static string tr(string ru,string en,string zh) { return Language.Pick(Code,ru,en,zh); }
        internal static string Cancel { get { return tr("Отмена","Cancel","取消"); } }
        internal static string Go { get { return tr("Продолжить","Continue","继续"); } }
        internal static string FailedSave { get { return tr("Не удалось сохранить язык","Could not save your language","无法保存语言"); } }
        internal static string ThisWindow { get { return tr("Язык изменён только для этого окна.","The change only applies to this window.","语言选择仅对当前窗口有效。"); } }
        internal static string Question { get { return Code=="zh" ? "吗？" : "?"; } }
        internal static string AboutText { get { return tr("Pulse Launcher 1.1.0  ·  Windows x64\n\nНезависимый проект для osu!lazer. Официальное одобрение Pulse для Bancho не подтверждено.\n\ngithub.com/Milan-SV0/Pulse-Launcher\n\n", "Pulse Launcher 1.1.0  ·  Windows x64\n\nAn independent project for osu!lazer. Approval for use on Bancho is unconfirmed.\n\ngithub.com/Milan-SV0/Pulse-Launcher\n\n", "Pulse Launcher 1.1.0  ·  Windows x64\n\n这是面向 osu!lazer 的独立项目。尚未确认 Bancho 是否允许使用 Pulse。\n\ngithub.com/Milan-SV0/Pulse-Launcher\n\n"); } }
        internal static string AudioIntro { get { return tr("Гц показывают, как часто игра обрабатывает звуковые команды, например звук нажатия.\n\n", "Audio Hz is how often the game processes sound commands such as hitsounds.\n\n", "音频处理频率（Hz）表示游戏每秒处理多少次声音指令，例如播放打击音效。\n\n"); } }
        internal static string AudioRates { get { return tr("1000 Гц — примерно раз в 1 мс.\n2000 Гц — раз в 0,5 мс.\n4000 Гц — раз в 0,25 мс.\n\n", "1000 Hz — about every 1 ms.\n2000 Hz — every 0.5 ms.\n4000 Hz — every 0.25 ms.\n\n", "1000 Hz — 约每 1 毫秒处理一次。\n2000 Hz — 每 0.5 毫秒一次。\n4000 Hz — 每 0.25 毫秒一次。\n\n"); } }
        internal static string AudioInfo { get { return tr("Это цель для одного потока игры. Общая задержка также зависит от буфера, драйвера и наушников. Формат звука Windows не меняется.\n\n", "This is a target for one game thread. The audio buffer, driver and headphones also affect latency. The Windows audio format stays the same.\n\n", "这只是游戏音频线程的目标频率。音频缓冲区、驱动和耳机也会影响实际延迟。Windows 的音频格式保持不变。\n\n"); } }
        internal static string AudioAdvice { get { return tr("Начни с 1000 Гц. Попробуй 2000, если есть запас мощности. При треске или подвисаниях верни 1000.", "Start at 1000 Hz. Try 2000 if your CPU has room. Switch back to 1000 if you hear crackling or the game stutters.", "建议从 1000 Hz 开始。如果处理器负载较低，可以尝试 2000 Hz。出现爆音或卡顿时，请调回 1000 Hz。"); } }
        internal static string AudioTitle { get { return tr("Как работает звук", "How Audio Hz works", "音频处理频率说明"); } }
        internal static string NumberInfo { get { return tr("Укажи число от 1000 до 8000.", "Choose a number from 1000 to 8000.", "请输入 1000 至 8000 之间的数字。"); } }
        internal static string NumberError { get { return tr("Введи целое число от 1000 до 8000.", "Enter a whole number from 1000 to 8000.", "请输入 1000 至 8000 之间的整数。"); } }
        internal static string NoLimit { get { return tr("Без ограничения", "Uncapped", "不限制帧率"); } }
        internal static string Target { get { return tr("Цель  ", "Target  ", "目标帧间隔  "); } }
        internal static string FrameTime { get { return tr(" мс на кадр", " ms per frame", " 毫秒"); } }
        internal static string HighPower { get { return tr("Максимальная нагрузка. Если игра дёргается, попробуй 2000.", "Highest load. If the game stutters, try 2000.", "负载最高。如果游戏卡顿，可以试试 2000 FPS。"); } }
        internal static string Powerful { get { return tr("Для мощного ПК. Проверь нагрев и плавность игры.", "For faster PCs. Watch for heat and stuttering.", "适合性能较强的电脑。请留意温度和流畅度。"); } }
        internal static string Start2000 { get { return tr("Начни с 2000. Реальный FPS зависит от твоего компьютера.", "Start at 2000. Actual FPS depends on your PC.", "建议从 2000 FPS 开始。实际帧率取决于电脑性能。"); } }
        internal static string Sound1 { get { return tr("Начни с 1000 Гц. Целевой интервал звуковых команд — 1 мс.", "Start at 1000 Hz. The target interval is 1 ms per audio update.", "建议从 1000 Hz 开始。目标是每 1 毫秒处理一次音频指令。"); } }
        internal static string Sound2 { get { return tr("Цель — раз в 0,5 мс. Если звук трещит, верни 1000 Гц.", "Target interval of 0.5 ms. If audio crackles, go back to 1000 Hz.", "目标间隔为 0.5 毫秒。如果出现爆音，请调回 1000 Hz。"); } }
        internal static string Sound4 { get { return tr("Цель — раз в 0,25 мс. Может сильнее нагружать процессор.", "Target interval of 0.25 ms. This can increase CPU load.", "目标间隔为 0.25 毫秒，可能增加处理器负载。"); } }
        internal static string Remove { get { return tr("Убрать дополнение", "Remove add-on", "移除扩展"); } }
        internal static string Reset { get { return tr("Сбросить выбор", "Reset choices", "重置选项"); } }
        internal static string FindGame { get { return tr("Найти osu!lazer", "Find osu!lazer", "查找 osu!lazer"); } }
        internal static string Install { get { return tr("Подключить и играть", "Install and play", "安装并启动"); } }
        internal static string Play { get { return tr("Играть", "Play", "启动游戏"); } }
        internal static string SaveAndPlay { get { return tr("Сохранить и играть", "Save and play", "保存并启动"); } }
        internal static string WhereGame { get { return tr("Где установлена игра?", "Where is osu!lazer installed?", "游戏安装在哪里？"); } }
        internal static string Locate { get { return tr("Нажми «Найти osu!lazer» и выбери файл osu!.exe из папки lazer.", "Click “Find osu!lazer” and select osu!.exe in the lazer folder.", "点击“查找 osu!lazer”，选择 lazer 文件夹中的 osu!.exe。"); } }
        internal static string CheckInstall { get { return tr("Проверь установку", "Check your installation", "请检查安装情况"); } }
        internal static string OpenOptions { get { return tr("Проверь настройки графики", "Check the graphics settings", "请检查图形设置"); } }
        internal static string EachLaunch { get { return tr("Запуск без лишних шагов", "Ready to launch", "启动后自动生效"); } }
        internal static string BeforeInstall { get { return tr("Pulse включится вместе с игрой. Риск бана не гарантируем.", "Pulse starts with the game. We can’t rule out an account ban.", "Pulse 将随游戏启动。使用此扩展存在封号风险。"); } }
        internal static string Enabled { get { return tr("Pulse установлен  ·  Автозапуск", "Pulse installed  ·  Automatic start", "Pulse 已安装  ·  自动启动"); } }
        internal static string CheckRates { get { return tr("Нажми «Играть». Лимиты применятся автоматически. Чтобы изменить их, закрой игру и открой Pulse.", "Press Play to apply your limits automatically. To change them, close the game and reopen Pulse.", "点击“启动游戏”即可自动应用频率。要更改频率，请先关闭游戏，再打开 Pulse。"); } }
        internal static string NoAccess { get { return tr("Нет доступа к папке rulesets. Проверь права своего пользователя.", "Access denied. Check your permissions for the rulesets folder.", "无法访问 rulesets 文件夹。请检查当前用户的权限。"); } }
        internal static string CheckDisk { get { return tr("Проверь, что игра закрыта, диск доступен и в папке хватает места.", "Close the game, check your drive and make sure there is enough free space.", "请关闭游戏，检查磁盘是否可用，并确认剩余空间充足。"); } }
        internal static string SelectPath { get { return tr("Выбери osu!.exe из папки lazer", "Select osu!.exe from the lazer folder", "选择 lazer 文件夹中的 osu!.exe"); } }
        internal static string NoLazer { get { return tr("Не удалось найти lazer", "Could not find lazer", "找不到 lazer"); } }
        internal static string BrowseHint { get { return tr("Выбери osu!.exe из папки, где есть osu.Game.dll и osu.Framework.dll.", "Select osu!.exe in the folder containing osu.Game.dll and osu.Framework.dll.", "请选择含有 osu.Game.dll 和 osu.Framework.dll 的文件夹中的 osu!.exe。"); } }
        internal static string NotSaved { get { return tr("Путь не сохранён", "Path not saved", "路径未保存"); } }
        internal static string ChooseAgain { get { return tr("Игра найдена. При следующем запуске укажи её снова.", "Game found. Select it again next time you open Pulse.", "已找到游戏。下次启动 Pulse 时请重新选择。"); } }
        internal static string AddFiles { get { return tr("Pulse добавит два файла в папку дополнений lazer.\n\n", "Pulse will add two files to the lazer rulesets folder.\n\n", "Pulse 将向 lazer 的 rulesets 文件夹添加两个文件。\n\n"); } }
        internal static string Warning { get { return tr("Pulse — стороннее дополнение. Разрешение на использование в Bancho не подтверждено. Возможна блокировка аккаунта. Используй Pulse на свой страх и риск.\n\n", "Pulse is a third-party add-on. Approval for use on Bancho is unconfirmed. Your account could be banned. Use Pulse at your own risk.\n\n", "Pulse 是第三方扩展。尚未确认 Bancho 是否允许使用。使用此扩展可能导致账号被封，请自行承担风险。\n\n"); } }
        internal static string BeforePlay { get { return tr("Pulse начнёт работать при запуске. Все настройки останутся в лаунчере. Для отмены выбери «Убрать дополнение».\n\nПодключить Pulse и запустить игру?", "Pulse will start with the game. All controls stay in the launcher. Choose “Remove add-on” to undo this.\n\nInstall Pulse and start the game?", "Pulse 将随游戏启动。所有选项都在启动器中。若要撤销，请选择“移除扩展”。\n\n要安装 Pulse 并启动游戏吗？"); } }
        internal static string Confirm { get { return tr("Подключить Pulse?", "Install Pulse?", "安装 Pulse？"); } }
        internal static string AddonRemove { get { return tr("Убрать файлы Pulse из папки rulesets", "Remove the Pulse files from the rulesets folder", "要从 rulesets 文件夹移除 Pulse 的文件"); } }
        internal static string AndLaunch { get { return tr(" и запустить обычный lazer?", " and start the standard game?", "并启动原版游戏吗？"); } }
        internal static string KeepOthers { get { return tr("\n\nДругие дополнения останутся на месте.", "\n\nOther add-ons will stay in place.", "\n\n其他扩展会保留。"); } }
        internal static string RemoveTitle { get { return tr("Убрать Pulse?", "Remove Pulse?", "移除 Pulse？"); } }
        internal static string Running { get { return tr("Игра уже запущена", "Game already running", "游戏已在运行"); } }
        internal static string CloseFirst { get { return tr("Закрой osu!lazer и нажми кнопку ещё раз.", "Close osu!lazer and press the button again.", "请先关闭 osu!lazer，再点击一次按钮。"); } }
        internal static string LocationChanged { get { return tr("Папка игры изменилась", "Game folder changed", "游戏文件夹已更改"); } }
        internal static string DoubleCheck { get { return tr("Проверь выбор и нажми кнопку ещё раз.", "Check your choices and press the button again.", "请确认选项后再次点击按钮。"); } }
        internal static string AlreadyOpen { get { return tr("Игра запущена", "Game is running", "游戏正在运行"); } }
        internal static string Retry { get { return tr("Закрой игру и повтори попытку.", "Close the game and try again.", "请先关闭游戏再试。"); } }
        internal static string Removed { get { return tr("Готово. Pulse отключён.", "Pulse removed", "已移除 Pulse"); } }
        internal static string BackToNormal { get { return tr("Теперь игра запускается с обычными лимитами.", "The game will use its own limits again.", "游戏已恢复使用自身的帧率限制。"); } }
        internal static string StartError { get { return tr("Не получилось открыть игру. Проверь файл osu!.exe.", "Could not start the game. Check osu!.exe.", "无法启动游戏。请检查 osu!.exe。"); } }
        internal static string Failed { get { return tr("Не удалось выполнить действие", "Could not complete the action", "操作未完成"); } }
        internal static string AlreadyRunning { get { return tr("Pulse уже открыт. Переключись на него через Alt + Tab.", "Pulse is already open. Use Alt + Tab to switch to it.", "Pulse 已打开。请按 Alt + Tab 切换到该窗口。"); } }
        internal static string OpenError { get { return tr("Не удалось открыть Pulse. Проверь установку .NET Framework 4.8 и запусти файл снова.", "Could not open Pulse. Check that .NET Framework 4.8 is installed and try again.", "无法打开 Pulse。请检查是否已安装 .NET Framework 4.8，然后重试。"); } }
        internal static string UnlimitedHint { get { return tr("В игре выбери «Без ограничений» (Unlimited) в ограничителе кадров.", "Set the frame limiter to Unlimited in game settings.", "请在游戏设置中将帧率限制设为无限制（Unlimited）。"); } }
        internal static string ThreadsHint { get { return tr("В игре включи многопоточный режим (Multi-threaded).", "Select Multi-threaded in game settings.", "请在游戏设置中启用多线程模式（Multi-threaded）。"); } }
        internal static string FirstRun { get { return tr("Сначала запусти lazer обычным способом и закрой игру.", "Start lazer normally once, then close it.", "请先正常启动一次 lazer，然后关闭游戏。"); } }
        internal static string MissingAddOn { get { return tr("Не найдено встроенное дополнение.", "The bundled add-on is missing.", "找不到内置扩展。"); } }
        internal static string NoLinks { get { return tr("Pulse не меняет файлы по ссылкам. Проверь папку rulesets.", "Pulse cannot change linked files. Check the rulesets folder.", "Pulse 不会修改链接文件。请检查 rulesets 文件夹。"); } }
        internal static string VersionConflict { get { return tr("В rulesets уже есть другая версия Pulse. Её файлы оставлены на месте.", "A different version of Pulse is installed. Its files have been left in place.", "rulesets 中已有其他版本的 Pulse。现有文件保持不变。"); } }
        internal static string UnknownFile { get { return tr("Файл PulseLauncher.rates не распознан. Проверь папку rulesets.", "Unrecognized PulseLauncher.rates file. Check the rulesets folder.", "无法识别 PulseLauncher.rates。请检查 rulesets 文件夹。"); } }
        internal static string NoSettings { get { return tr("Нет файла настроек Pulse. Удали дополнение кнопкой ниже.", "Pulse settings are missing. Remove the add-on with the button below.", "缺少 Pulse 设置文件。请点击下方按钮移除扩展。"); } }
        internal static string Disabled { get { return tr("lazer отключил Pulse после ошибки. Установка остановлена.", "lazer disabled Pulse after an error. Installation stopped.", "lazer 因错误禁用了 Pulse。安装已停止。"); } }
        internal static string Conflict { get { return tr("Уже есть другое дополнение для FPS. Два ограничителя могут конфликтовать.", "Another FPS limiter is installed. Running both may cause conflicts.", "已安装其他帧率限制扩展。同时使用可能会产生冲突。"); } }
        internal static string CheckPrefs { get { return tr("Проверь файл PulseLauncher.rates.", "Check PulseLauncher.rates.", "请检查 PulseLauncher.rates 文件。"); } }
        internal static string CheckDir { get { return tr("Проверь папку rulesets.", "Check the rulesets folder.", "请检查 rulesets 文件夹。"); } }
        internal static string ForeignVersion { get { return tr("Pulse не удаляет чужие версии дополнений.", "Pulse cannot remove a different version of the add-on.", "Pulse 不会移除其他版本的扩展。"); } }
        internal static string Upgrade { get { return tr("Обновить и играть", "Update and play", "更新并启动"); } }
        internal static string UpgradeTitle { get { return tr("Доступно обновление Pulse 1.1.0", "Pulse 1.1.0 update available", "可更新至 Pulse 1.1.0"); } }
        internal static string UpgradeHint { get { return tr("Проверь частоты и нажми «Обновить и играть». В новой версии Pulse включается автоматически.", "Check your rates and press “Update and play”. Pulse now starts automatically.", "确认频率后点击“更新并启动”。新版本的 Pulse 将自动生效。"); } }
        internal static string UpgradeBody { get { return tr("Лаунчер заменит только дополнение Pulse 1.0.0 в папке rulesets и применит выбранные частоты. Открывать настройки в игре больше не нужно.\n\n", "The launcher will replace only the Pulse 1.0.0 add-on in rulesets and apply the selected rates. You no longer need to open the in-game settings.\n\n", "启动器只会替换 rulesets 中的 Pulse 1.0.0 扩展，并应用所选频率。无需再打开游戏设置。\n\n"); } }
        internal static string UpgradeQuestion { get { return tr("Обновить Pulse до 1.1.0?", "Update Pulse to 1.1.0?", "要将 Pulse 更新至 1.1.0 吗？"); } }
        internal static void Apply(Window view)
        {
            view.Resources["TextAbout"]=tr("О Pulse", "About", "关于");
            view.Resources["TextCredits"]=tr("О приложении и авторах", "About Pulse and credits", "关于 Pulse 与致谢");
            view.Resources["TextMinimize"]=tr("Свернуть", "Minimize", "最小化");
            view.Resources["TextClose"]=tr("Закрыть", "Close", "关闭");
            view.Resources["TextServerHint"]=tr("Вход выполняет игра. Pulse не проверяет подключение к серверу.", "The game signs you in. Pulse does not check the server connection.", "登录由游戏处理。Pulse 不检查服务器连接。");
            view.Resources["TextBrowse"]=tr("Выбрать файл игры", "Select game file", "选择游戏文件");
            view.Resources["TextBrowseTooltip"]=tr("Указать установленный osu!.exe", "Locate the installed osu!.exe", "选择已安装的 osu!.exe");
            view.Resources["TextFrames"]=tr("Кадры в секунду (FPS)", "Frames per second (FPS)", "帧率（FPS）");
            view.Resources["TextFree"]=tr("Без лимита", "Uncapped", "不限制");
            view.Resources["TextOther"]=tr("Свой FPS", "Custom FPS", "自定义");
            view.Resources["TextOtherName"]=tr("Свой лимит от 1000 до 8000 FPS", "Custom limit from 1000 to 8000 FPS", "自定义帧率上限，范围为 1000 至 8000 FPS");
            view.Resources["TextAudio"]=tr("Обработка звука", "Audio processing", "音频处理频率");
            view.Resources["TextWhatHz"]=tr("Что такое Гц?", "What is Hz?", "什么是 Hz？");
            view.Resources["TextRate1"]=tr("1000 Гц", "1000 Hz", "1000 Hz");
            view.Resources["TextRate2"]=tr("2000 Гц", "2000 Hz", "2000 Hz");
            view.Resources["TextRate4"]=tr("4000 Гц", "4000 Hz", "4000 Hz");
            view.Resources["TextPrimary"]=tr("Подключить и играть", "Install and play", "安装并启动");
            view.Resources["TextUndo"]=tr("Вернуть как было", "Undo", "撤销");
            view.Resources["TextVanilla"]=tr("Играть без Pulse", "Play without Pulse", "不使用 Pulse 启动");
        }
    }
}

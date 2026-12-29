using System;
using System.Collections.Generic;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.Win98;

namespace AvaloniaThemeLab.Win98Showcase.ViewModels;

/// <summary>ViewModel for the interactive Windows 98 desktop showcase.</summary>
public partial class MainWindowViewModel : ViewModelBase
{
    #region Properties

    public Win98Theme Theme { get; }

    public IReadOnlyList<string> ColorSchemes { get; } =
    [
        "Windows Standard",
        "Rainy Day",
        "Spruce",
        "Desert",
        "High Contrast Slate"
    ];

    public IReadOnlyList<string> ExplorerFiles { get; } =
    [
        "AUTOEXEC.BAT",
        "CONFIG.SYS",
        "COMMAND.COM",
        "EXPLORER.EXE",
        "NOTEPAD.EXE",
        "CALC.EXE",
        "MSPAINT.EXE",
        "SOL.EXE",
        "WINMINE.EXE",
        "SYSTEM.INI",
        "WIN.INI",
        "README.TXT"
    ];

    public bool IsSystemPropertiesVisible => IsSystemPropertiesOpen && !IsSystemPropertiesMinimized;

    public bool IsSystemPropertiesActive => IsSystemPropertiesVisible && ActiveWindow == "SystemProperties";

    public bool IsExplorerVisible => IsExplorerOpen && !IsExplorerMinimized;

    public bool IsExplorerActive => IsExplorerVisible && ActiveWindow == "Explorer";

    public bool IsNotepadVisible => IsNotepadOpen && !IsNotepadMinimized;

    public bool IsNotepadActive => IsNotepadVisible && ActiveWindow == "Notepad";

    public bool IsNoticeVisible => IsNoticeOpen && !IsNoticeMinimized;

    public bool IsNoticeActive => IsNoticeVisible && ActiveWindow == "Notice";

    public bool IsMyComputerSelected => SelectedDesktopIcon == "MyComputer";

    public bool IsMyDocumentsSelected => SelectedDesktopIcon == "MyDocuments";

    public bool IsRecycleBinSelected => SelectedDesktopIcon == "RecycleBin";

    public bool IsNotepadIconSelected => SelectedDesktopIcon == "Notepad";

    public bool IsSystemPropertiesIconSelected => SelectedDesktopIcon == "SystemProperties";

    public string NotepadStats
    {
        get
        {
            var text = NotepadText ?? string.Empty;
            var lines = text.Length == 0 ? 1 : text.Split('\n').Length;
            return $"Ln {lines}, Chars {text.Length}";
        }
    }

    public string NotepadWordWrapLabel => NotepadWordWrap ? "Word Wrap: On" : "Word Wrap: Off";

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial string ConfigPath { get; set; } = @"C:\WINDOWS\SYSTEM32\WIN98.INI";

    [Observable]
    public partial string SelectedColorScheme { get; set; } = "Windows Standard";

    [Observable]
    public partial string SelectedFile { get; set; } = "EXPLORER.EXE";

    [Observable]
    public partial bool EnableBevels { get; set; } = true;

    [Observable]
    public partial bool EnableClassicDither { get; set; } = true;

    [Observable]
    public partial bool IsLightScheme { get; set; } = true;

    [Observable]
    public partial bool IsDarkScheme { get; set; }

    [Observable]
    public partial double ProgressValue { get; set; } = 68;

    [Observable]
    public partial string StatusMessage { get; set; } = "Ready — AngelSix.Themes.Win98 active";

    [Observable]
    public partial int SelectedTabIndex { get; set; }

    [Observable]
    public partial bool IsStartMenuOpen { get; set; }

    [Observable]
    public partial string ClockText { get; set; } = "9:41 AM";

    [Observable]
    public partial string ActiveWindow { get; set; } = "SystemProperties";

    [Observable]
    public partial string SelectedDesktopIcon { get; set; } = "MyComputer";

    [Observable]
    public partial bool IsSystemPropertiesOpen { get; set; } = true;

    [Observable]
    public partial bool IsSystemPropertiesMinimized { get; set; }

    [Observable]
    public partial bool IsExplorerOpen { get; set; } = true;

    [Observable]
    public partial bool IsExplorerMinimized { get; set; }

    [Observable]
    public partial bool IsNotepadOpen { get; set; } = true;

    [Observable]
    public partial bool IsNotepadMinimized { get; set; }

    [Observable]
    public partial bool IsNoticeOpen { get; set; } = true;

    [Observable]
    public partial bool IsNoticeMinimized { get; set; }

    [Observable]
    public partial string NoticeTitle { get; set; } = "Windows 98 Notice";

    [Observable]
    public partial string NoticeMessage { get; set; } = "Your Windows 98 ThemeEngine configuration is ready. Click OK to confirm classic 3D bevels.";

    [Observable]
    public partial string NotepadText { get; set; } = "Welcome to Windows 98 Notepad!\r\n\r\nBuilt with AngelSix.Themes.Win98:\r\n- Crisp 0px bevels and MS Sans Serif typography\r\n- Whole-chunk segmented progress bars\r\n- Classic Start Menu, Taskbar, and Desktop Context Menu";

    [Observable]
    public partial bool NotepadWordWrap { get; set; } = true;

    #endregion Observable Properties

    #region Commands

    public ICommand ApplyCommand => Command(() =>
        StatusMessage = $"Applied scheme '{SelectedColorScheme}' ({ProgressValue:0}%)");

    public ICommand ResetCommand => Command(() =>
    {
        ConfigPath = @"C:\WINDOWS\SYSTEM32\WIN98.INI";
        SelectedColorScheme = "Windows Standard";
        ProgressValue = 68;
        EnableBevels = true;
        EnableClassicDither = true;
        Theme.IsDark = false;
        IsLightScheme = true;
        IsDarkScheme = false;
        StatusMessage = "Restored Windows 98 defaults";
    });

    public ICommand SelectLightCommand => Command(() =>
    {
        Theme.IsDark = false;
        IsLightScheme = true;
        IsDarkScheme = false;
        StatusMessage = "Switched to Windows Standard (Light)";
    });

    public ICommand SelectDarkCommand => Command(() =>
    {
        Theme.IsDark = true;
        IsLightScheme = false;
        IsDarkScheme = true;
        StatusMessage = "Switched to High Contrast Slate (Dark)";
    });

    public ICommand ToggleStartMenuCommand => Command(() =>
        IsStartMenuOpen = !IsStartMenuOpen);

    public ICommand OpenSystemPropertiesCommand => Command(() =>
    {
        SelectedDesktopIcon = "SystemProperties";
        IsSystemPropertiesOpen = true;
        IsSystemPropertiesMinimized = false;
        ActiveWindow = "SystemProperties";
        IsStartMenuOpen = false;
        StatusMessage = "Opened System Properties";
    });

    public ICommand MinimizeSystemPropertiesCommand => Command(() =>
    {
        IsSystemPropertiesMinimized = true;
        SelectNextActiveWindow("SystemProperties");
    });

    public ICommand CloseSystemPropertiesCommand => Command(() =>
    {
        IsSystemPropertiesOpen = false;
        IsSystemPropertiesMinimized = false;
        SelectNextActiveWindow("SystemProperties");
    });

    public ICommand ToggleSystemPropertiesTaskbarCommand => Command(() =>
    {
        IsStartMenuOpen = false;
        if (IsSystemPropertiesActive)
        {
            IsSystemPropertiesMinimized = true;
            SelectNextActiveWindow("SystemProperties");
        }
        else
        {
            IsSystemPropertiesOpen = true;
            IsSystemPropertiesMinimized = false;
            ActiveWindow = "SystemProperties";
        }
    });

    public ICommand OpenExplorerCommand => Command(() =>
    {
        SelectedDesktopIcon = "MyComputer";
        IsExplorerOpen = true;
        IsExplorerMinimized = false;
        ActiveWindow = "Explorer";
        IsStartMenuOpen = false;
        StatusMessage = "Opened Windows Explorer";
    });

    public ICommand OpenMyDocumentsCommand => Command(() =>
    {
        SelectedDesktopIcon = "MyDocuments";
        IsExplorerOpen = true;
        IsExplorerMinimized = false;
        ActiveWindow = "Explorer";
        IsStartMenuOpen = false;
        SelectedFile = "README.TXT";
        StatusMessage = "Opened My Documents";
    });

    public ICommand OpenRecycleBinCommand => Command(() =>
    {
        SelectedDesktopIcon = "RecycleBin";
        NoticeTitle = "Recycle Bin";
        NoticeMessage = "Recycle Bin is empty (0 objects).";
        IsNoticeOpen = true;
        IsNoticeMinimized = false;
        ActiveWindow = "Notice";
        IsStartMenuOpen = false;
    });

    public ICommand MinimizeExplorerCommand => Command(() =>
    {
        IsExplorerMinimized = true;
        SelectNextActiveWindow("Explorer");
    });

    public ICommand CloseExplorerCommand => Command(() =>
    {
        IsExplorerOpen = false;
        IsExplorerMinimized = false;
        SelectNextActiveWindow("Explorer");
    });

    public ICommand ToggleExplorerTaskbarCommand => Command(() =>
    {
        IsStartMenuOpen = false;
        if (IsExplorerActive)
        {
            IsExplorerMinimized = true;
            SelectNextActiveWindow("Explorer");
        }
        else
        {
            IsExplorerOpen = true;
            IsExplorerMinimized = false;
            ActiveWindow = "Explorer";
        }
    });

    public ICommand OpenNotepadCommand => Command(() =>
    {
        SelectedDesktopIcon = "Notepad";
        IsNotepadOpen = true;
        IsNotepadMinimized = false;
        ActiveWindow = "Notepad";
        IsStartMenuOpen = false;
        StatusMessage = "Opened Notepad";
    });

    public ICommand NewTextDocumentCommand => Command(() =>
    {
        NotepadText = string.Empty;
        IsNotepadOpen = true;
        IsNotepadMinimized = false;
        ActiveWindow = "Notepad";
        IsStartMenuOpen = false;
        StatusMessage = "Created New Text Document in Notepad";
    });

    public ICommand ToggleNotepadWordWrapCommand => Command(() =>
    {
        NotepadWordWrap = !NotepadWordWrap;
        StatusMessage = NotepadWordWrap ? "Notepad Word Wrap enabled" : "Notepad Word Wrap disabled";
    });

    public ICommand MinimizeNotepadCommand => Command(() =>
    {
        IsNotepadMinimized = true;
        SelectNextActiveWindow("Notepad");
    });

    public ICommand CloseNotepadCommand => Command(() =>
    {
        IsNotepadOpen = false;
        IsNotepadMinimized = false;
        SelectNextActiveWindow("Notepad");
    });

    public ICommand ToggleNotepadTaskbarCommand => Command(() =>
    {
        IsStartMenuOpen = false;
        if (IsNotepadActive)
        {
            IsNotepadMinimized = true;
            SelectNextActiveWindow("Notepad");
        }
        else
        {
            IsNotepadOpen = true;
            IsNotepadMinimized = false;
            ActiveWindow = "Notepad";
        }
    });

    public ICommand OpenRunDialogCommand => Command(() =>
    {
        NoticeTitle = "Run";
        NoticeMessage = "Type the name of a program, folder, or document, and Windows 98 will open it for you.";
        IsNoticeOpen = true;
        IsNoticeMinimized = false;
        ActiveWindow = "Notice";
        IsStartMenuOpen = false;
    });

    public ICommand OpenShutDownDialogCommand => Command(() =>
    {
        NoticeTitle = "Shut Down Windows";
        NoticeMessage = "Are you sure you want to shut down Windows 98? Click OK to acknowledge or Cancel to return to the desktop.";
        IsNoticeOpen = true;
        IsNoticeMinimized = false;
        ActiveWindow = "Notice";
        IsStartMenuOpen = false;
    });

    public ICommand AcknowledgeNoticeCommand => Command(() =>
    {
        StatusMessage = "Dialog acknowledged (OK)";
        IsNoticeOpen = false;
        IsNoticeMinimized = false;
        SelectNextActiveWindow("Notice");
    });

    public ICommand CloseNoticeCommand => Command(() =>
    {
        IsNoticeOpen = false;
        IsNoticeMinimized = false;
        SelectNextActiveWindow("Notice");
    });

    public ICommand ArrangeDesktopIconsCommand => Command(() =>
    {
        SelectedDesktopIcon = "MyComputer";
        IsStartMenuOpen = false;
        StatusMessage = "Arranged desktop icons by name";
    });

    public ICommand RefreshDesktopCommand => Command(() =>
    {
        IsStartMenuOpen = false;
        StatusMessage = "Desktop refreshed";
    });

    #endregion Commands

    #region Constructors

    public MainWindowViewModel(Win98Theme theme)
    {
        Theme = theme;
        IsLightScheme = !theme.IsDark;
        IsDarkScheme = theme.IsDark;
    }

    #endregion Constructors

    #region Methods

    partial void OnIsSystemPropertiesOpenChanged(bool value) => NotifyWindowStates();

    partial void OnIsSystemPropertiesMinimizedChanged(bool value) => NotifyWindowStates();

    partial void OnIsExplorerOpenChanged(bool value) => NotifyWindowStates();

    partial void OnIsExplorerMinimizedChanged(bool value) => NotifyWindowStates();

    partial void OnIsNotepadOpenChanged(bool value) => NotifyWindowStates();

    partial void OnIsNotepadMinimizedChanged(bool value) => NotifyWindowStates();

    partial void OnIsNoticeOpenChanged(bool value) => NotifyWindowStates();

    partial void OnIsNoticeMinimizedChanged(bool value) => NotifyWindowStates();

    partial void OnActiveWindowChanged(string value) => NotifyWindowStates();

    partial void OnSelectedDesktopIconChanged(string value)
    {
        OnPropertyChanged(nameof(IsMyComputerSelected));
        OnPropertyChanged(nameof(IsMyDocumentsSelected));
        OnPropertyChanged(nameof(IsRecycleBinSelected));
        OnPropertyChanged(nameof(IsNotepadIconSelected));
        OnPropertyChanged(nameof(IsSystemPropertiesIconSelected));
    }

    partial void OnNotepadTextChanged(string value) => OnPropertyChanged(nameof(NotepadStats));

    partial void OnNotepadWordWrapChanged(bool value) => OnPropertyChanged(nameof(NotepadWordWrapLabel));

    private void NotifyWindowStates()
    {
        OnPropertyChanged(nameof(IsSystemPropertiesVisible));
        OnPropertyChanged(nameof(IsSystemPropertiesActive));
        OnPropertyChanged(nameof(IsExplorerVisible));
        OnPropertyChanged(nameof(IsExplorerActive));
        OnPropertyChanged(nameof(IsNotepadVisible));
        OnPropertyChanged(nameof(IsNotepadActive));
        OnPropertyChanged(nameof(IsNoticeVisible));
        OnPropertyChanged(nameof(IsNoticeActive));
    }

    private void SelectNextActiveWindow(string closingKey)
    {
        if (ActiveWindow != closingKey)
            return;

        if (IsSystemPropertiesVisible) ActiveWindow = "SystemProperties";
        else if (IsExplorerVisible) ActiveWindow = "Explorer";
        else if (IsNotepadVisible) ActiveWindow = "Notepad";
        else if (IsNoticeVisible) ActiveWindow = "Notice";
        else ActiveWindow = string.Empty;
    }

    #endregion Methods
}

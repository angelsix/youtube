using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.Themes.CleanJuice;
using AngelSix.Themes.Default;
using AngelSix.Themes.Default.Dialogs;
using AngelSix.Themes.Pencil;
using AngelSix.Themes.Prism;
using AngelSix.Themes.System7;
using AngelSix.Themes.Win98;
using Avalonia.Threading;

namespace AvaloniaThemeLab.Win98Showcase.ViewModels;

/// <summary>Live taskbar button item synchronized with an open floating <see cref="IDialogHandle"/>.</summary>
public sealed partial class TaskbarItemViewModel : ViewModelBase
{
    #region Properties

    public IDialogHandle Handle { get; }

    public string Title { get; }

    public string IconKey { get; }

    public bool IsActive { get; }

    #endregion Properties

    #region Commands

    public ICommand ToggleCommand => Command(() =>
    {
        if (Handle.ViewModel.IsActive && !Handle.ViewModel.IsMinimized)
            Handle.SetMinimized(true);
        else
            Handle.BringToFront();
    });

    #endregion Commands

    #region Constructors

    public TaskbarItemViewModel(IDialogHandle handle)
    {
        Handle = handle;
        Title = FormatTaskbarTitle(handle.ViewModel.Title);
        IconKey = handle.ViewModel.IconKey ?? nameof(Win98Icons.Win98Computer);
        IsActive = handle.ViewModel.IsActive && !handle.ViewModel.IsMinimized;
    }

    #endregion Constructors

    #region Methods

    private static string FormatTaskbarTitle(string fullTitle)
    {
        if (fullTitle.Contains("Internet Explorer", StringComparison.Ordinal))
            return "Internet Explorer";
        if (fullTitle.StartsWith("System Properties", StringComparison.Ordinal))
            return "System Properties";
        return fullTitle;
    }

    #endregion Methods
}

/// <summary>ViewModel for the interactive Windows 98 desktop shell powered by <see cref="IDialogService"/>.</summary>
public sealed partial class MainWindowViewModel : ViewModelBase
{
    #region Fields

    public const string DesktopScope = "Desktop";

    private readonly ThemeContext? _themeContext;
    private readonly DefaultTheme? _defaultTheme;
    private readonly System7Theme? _system7Theme;
    private readonly PrismTheme? _prismTheme;
    private readonly PencilTheme? _pencilTheme;
    private readonly CleanJuiceTheme? _cleanJuiceTheme;
    private int _cascadeOffset;
    private bool _defaultWorkspaceOpened;

    #endregion Fields

    #region Properties

    public Win98Theme Theme { get; }

    public IDialogService Dialogs { get; }

    public ObservableCollection<TaskbarItemViewModel> TaskbarItems { get; } = [];

    public bool IsMyComputerSelected => SelectedDesktopIcon == "MyComputer";

    public bool IsMyDocumentsSelected => SelectedDesktopIcon == "MyDocuments";

    public bool IsRecycleBinSelected => SelectedDesktopIcon == "RecycleBin";

    public bool IsInternetExplorerSelected => SelectedDesktopIcon == "InternetExplorer";

    public bool IsMinesweeperSelected => SelectedDesktopIcon == "Minesweeper";

    public bool IsNotepadIconSelected => SelectedDesktopIcon == "Notepad";

    public bool IsSystemPropertiesIconSelected => SelectedDesktopIcon == "SystemProperties";

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial bool IsStartMenuOpen { get; set; }

    [Observable]
    public partial string ClockText { get; set; } = "9:41 AM";

    [Observable]
    public partial string SelectedDesktopIcon { get; set; } = "MyComputer";

    [Observable]
    public partial bool IsBooting { get; set; }

    [Observable]
    public partial double BootProgress { get; set; } = 64;

    [Observable]
    public partial string BootStageText { get; set; } = "Starting Windows 98…";

    [Observable]
    public partial string ActiveThemeName { get; set; } = "Win98";

    #endregion Observable Properties

    #region Commands

    public ICommand ToggleStartMenuCommand => Command(() => IsStartMenuOpen = !IsStartMenuOpen);

    public ICommand SelectDesktopIconCommand => Command<string>(id =>
    {
        SelectedDesktopIcon = string.IsNullOrWhiteSpace(id) ? "MyComputer" : id;
        IsStartMenuOpen = false;
    });

    public ICommand OpenMinesweeperCommand => Command(() =>
    {
        SelectedDesktopIcon = "Minesweeper";
        IsStartMenuOpen = false;
        OpenFloatingWindow<MinesweeperViewModel>(initialX: 160 + NextCascade(), initialY: 48 + NextCascade());
    });

    public ICommand OpenInternetExplorerCommand => Command(() =>
    {
        SelectedDesktopIcon = "InternetExplorer";
        IsStartMenuOpen = false;
        OpenFloatingWindow<InternetExplorerViewModel>(initialX: 190 + NextCascade(), initialY: 36 + NextCascade());
    });

    public ICommand OpenNotepadCommand => Command(() =>
    {
        SelectedDesktopIcon = "Notepad";
        IsStartMenuOpen = false;
        OpenFloatingWindow<NotepadViewModel>(initialX: 220 + NextCascade(), initialY: 72 + NextCascade());
    });

    public ICommand NewTextDocumentCommand => Command(() =>
    {
        SelectedDesktopIcon = "Notepad";
        IsStartMenuOpen = false;
        OpenFloatingWindow<NotepadViewModel>(
            configure: vm => vm.LoadDocument("Untitled", string.Empty),
            initialX: 240 + NextCascade(),
            initialY: 84 + NextCascade());
    });

    public ICommand OpenExplorerCommand => Command(() =>
    {
        SelectedDesktopIcon = "MyComputer";
        IsStartMenuOpen = false;
        OpenFloatingWindow<ExplorerViewModel>(initialX: 140 + NextCascade(), initialY: 44 + NextCascade());
    });

    public ICommand OpenMyDocumentsCommand => Command(() =>
    {
        SelectedDesktopIcon = "MyDocuments";
        IsStartMenuOpen = false;
        OpenFloatingWindow<ExplorerViewModel>(
            configure: vm => vm.SelectFolder(@"C:\My Documents"),
            initialX: 155 + NextCascade(),
            initialY: 56 + NextCascade());
    });

    public ICommand OpenSystemPropertiesCommand => Command(() =>
    {
        SelectedDesktopIcon = "SystemProperties";
        IsStartMenuOpen = false;
        OpenFloatingWindow<SystemPropertiesViewModel>(initialX: 116 + NextCascade(), initialY: 26 + NextCascade());
    });

    public ICommand OpenRunDialogCommand => AsyncCommand(async () =>
    {
        IsStartMenuOpen = false;
        var result = await Dialogs.ShowAsync<RunDialogViewModel, string>(scope: DesktopScope);
        if (!result.IsConfirmed || string.IsNullOrWhiteSpace(result.Value))
            return;

        LaunchCommandByName(result.Value);
    });

    public ICommand OpenRecycleBinCommand => AsyncCommand(async () =>
    {
        SelectedDesktopIcon = "RecycleBin";
        IsStartMenuOpen = false;
        await Dialogs.ShowAsync<AlertDialogViewModel, AlertChoice>(
            scope: DesktopScope,
            configure: vm =>
            {
                vm.Title = "Recycle Bin";
                vm.IconKey = nameof(Win98Icons.Win98AlertInfo);
                vm.Message = "Recycle Bin is empty (0 objects).";
                vm.ShowYesNo = false;
                vm.ShowCancel = false;
            });
    });

    public ICommand OpenShutDownDialogCommand => AsyncCommand(async () =>
    {
        IsStartMenuOpen = false;
        await Dialogs.ShowAsync<AlertDialogViewModel, AlertChoice>(
            scope: DesktopScope,
            configure: vm =>
            {
                vm.Title = "Shut Down Windows";
                vm.IconKey = nameof(Win98Icons.Win98AlertWarning);
                vm.Message = "Are you sure you want to shut down Windows 98?\n\nClick OK to acknowledge or Cancel to return to the desktop.";
                vm.ShowYesNo = false;
                vm.ShowCancel = true;
            });
    });

    public ICommand SelectLightCommand => Command(() =>
    {
        var active = (_themeContext ?? ThemeContext.Resolver?.Invoke())?.Active as DefaultTheme ?? Theme;
        active.IsDark = false;
        IsStartMenuOpen = false;
    });

    public ICommand SelectDarkCommand => Command(() =>
    {
        var active = (_themeContext ?? ThemeContext.Resolver?.Invoke())?.Active as DefaultTheme ?? Theme;
        active.IsDark = true;
        IsStartMenuOpen = false;
    });

    public ICommand ArrangeDesktopIconsCommand => Command(() =>
    {
        SelectedDesktopIcon = "MyComputer";
        IsStartMenuOpen = false;
    });

    public ICommand RefreshDesktopCommand => Command(() =>
    {
        IsStartMenuOpen = false;
        SyncTaskbarItems();
    });

    public ICommand SelectThemeCommand => Command<string>(SwitchTheme);

    #endregion Commands

    #region Constructors

    public MainWindowViewModel(
        Win98Theme theme,
        IDialogService dialogs,
        ThemeContext? themeContext = null,
        DefaultTheme? defaultTheme = null,
        System7Theme? system7Theme = null,
        PrismTheme? prismTheme = null,
        PencilTheme? pencilTheme = null,
        CleanJuiceTheme? cleanJuiceTheme = null)
    {
        Theme = theme;
        Dialogs = dialogs;
        _themeContext = themeContext;
        _defaultTheme = defaultTheme;
        _system7Theme = system7Theme;
        _prismTheme = prismTheme;
        _pencilTheme = pencilTheme;
        _cleanJuiceTheme = cleanJuiceTheme;
        Dialogs.OpenDialogsChanged += SyncTaskbarItems;

        Dispatcher.UIThread.Post(EnsureDefaultWorkspaceOpen, DispatcherPriority.Loaded);
    }

    #endregion Constructors

    #region Methods

    /// <summary>Opens the initial staggered Windows 98 desktop apps once the Desktop DialogHost scope is ready.</summary>
    public void EnsureDefaultWorkspaceOpen()
    {
        if (_defaultWorkspaceOpened || Dialogs.OpenDialogs.Count > 0)
            return;

        var probe = OpenFloatingWindow<SystemPropertiesViewModel>(initialX: 104, initialY: 10);
        if (probe.IsRejected)
            return;

        _defaultWorkspaceOpened = true;
        OpenFloatingWindow<InternetExplorerViewModel>(initialX: 604, initialY: 10);
        OpenFloatingWindow<NotepadViewModel>(initialX: 104, initialY: 486);
        OpenFloatingWindow<MinesweeperViewModel>(initialX: 604, initialY: 382);
    }

    public IDialogHandle<TViewModel, object?> OpenFloatingWindow<TViewModel>(
        Action<TViewModel>? configure = null,
        double? initialX = null,
        double? initialY = null)
        where TViewModel : DialogViewModel =>
        Dialogs.Open<TViewModel>(
            scope: DesktopScope,
            configure: configure,
            options: new DialogOptions
            {
                Modal = false,
                Draggable = true,
                Resizable = true,
                ShowCloseButton = true,
                ShowMinimizeButton = true,
                ShowMaximizeButton = true,
                DismissOnEscape = false,
                Backdrop = DialogBackdrop.None,
                InitialX = initialX,
                InitialY = initialY
            });

    public void LaunchCommandByName(string commandText)
    {
        var normalized = commandText.Trim().ToLowerInvariant();
        if (normalized.Contains("mine"))
        {
            OpenMinesweeperCommand.Execute(null);
            return;
        }

        if (normalized.Contains("iexplore") || normalized == "ie" || normalized.StartsWith("http"))
        {
            OpenFloatingWindow<InternetExplorerViewModel>(
                configure: vm =>
                {
                    if (normalized.StartsWith("http"))
                        vm.Navigate(commandText);
                },
                initialX: 190 + NextCascade(),
                initialY: 36 + NextCascade());
            return;
        }

        if (normalized.Contains("notepad"))
        {
            OpenNotepadCommand.Execute(null);
            return;
        }

        if (normalized.Contains("explorer"))
        {
            OpenExplorerCommand.Execute(null);
            return;
        }

        if (normalized.Contains("sysdm") || normalized.Contains("sysprop") || normalized.Contains("properties"))
        {
            OpenSystemPropertiesCommand.Execute(null);
            return;
        }

        _ = Dialogs.ShowAsync<AlertDialogViewModel, AlertChoice>(
            scope: DesktopScope,
            configure: vm =>
            {
                vm.Title = commandText;
                vm.IconKey = nameof(Win98Icons.Win98AlertWarning);
                vm.Message = $"Cannot find the file '{commandText}' (or one of its components). Try winmine, iexplore, notepad, explorer, or sysdm.cpl.";
                vm.ShowYesNo = false;
                vm.ShowCancel = false;
            });
    }

    partial void OnSelectedDesktopIconChanged(string value)
    {
        OnPropertyChanged(nameof(IsMyComputerSelected));
        OnPropertyChanged(nameof(IsMyDocumentsSelected));
        OnPropertyChanged(nameof(IsRecycleBinSelected));
        OnPropertyChanged(nameof(IsInternetExplorerSelected));
        OnPropertyChanged(nameof(IsMinesweeperSelected));
        OnPropertyChanged(nameof(IsNotepadIconSelected));
        OnPropertyChanged(nameof(IsSystemPropertiesIconSelected));
    }

    private int NextCascade()
    {
        _cascadeOffset = (_cascadeOffset + 24) % 120;
        return _cascadeOffset;
    }

    public void SwitchTheme(string? name)
    {
        IsStartMenuOpen = false;
        var context = _themeContext ?? ThemeContext.Resolver?.Invoke();
        if (context is null || string.IsNullOrWhiteSpace(name))
            return;

        DefaultTheme next = name switch
        {
            "Default" => _defaultTheme ?? new DefaultTheme(),
            "System7" => _system7Theme ?? new System7Theme(),
            "Prism" => _prismTheme ?? new PrismTheme(),
            "Pencil" => _pencilTheme ?? new PencilTheme(),
            "CleanJuice" => _cleanJuiceTheme ?? new CleanJuiceTheme(),
            _ => Theme
        };

        if (!ReferenceEquals(context.Active, next))
        {
            if (context.Active is DefaultTheme current)
                next.IsDark = current.IsDark;
            context.Active = next;
        }

        ActiveThemeName = name;
    }

    private void SyncTaskbarItems()
    {
        TaskbarItems.Clear();
        foreach (var handle in Dialogs.OpenDialogs.Where(h => !h.Options.Modal))
            TaskbarItems.Add(new TaskbarItemViewModel(handle));
    }

    #endregion Methods
}

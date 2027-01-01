using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
using Avalonia.Media;
using Avalonia.Threading;

namespace AvaloniaThemeLab.System7Showcase.ViewModels;

/// <summary>Interactive draggable desktop icon entry shown on the System 7 desktop canvas.</summary>
public sealed partial class DesktopIconItem : ViewModelBase
{
    public string Id { get; }
    public string Label { get; }
    public string IconKey { get; }
    public Geometry IconData { get; }
    public double DefaultX { get; }
    public double DefaultY { get; }

    [Observable] public partial double X { get; set; }
    [Observable] public partial double Y { get; set; }
    [Observable] public partial bool IsSelected { get; set; }

    public DesktopIconItem(string id, string label, string iconKey, Geometry iconData, double x = 0, double y = 0)
    {
        Id = id;
        Label = label;
        IconKey = iconKey;
        IconData = iconData;
        DefaultX = x;
        DefaultY = y;
        X = x;
        Y = y;
    }

    public void ResetPosition()
    {
        X = DefaultX;
        Y = DefaultY;
    }
}

/// <summary>ViewModel driving the Classic Mac OS System 7 interactive desktop, menu bar, and <see cref="IDialogService"/> windows.</summary>
public sealed partial class MainWindowViewModel : ViewModelBase
{
    #region Fields

    public const string DesktopScope = "Desktop";

    private readonly IDialogService _dialogs;
    private readonly ThemeContext? _themeContext;
    private readonly DefaultTheme? _defaultTheme;
    private readonly Win98Theme? _win98Theme;
    private readonly PrismTheme? _prismTheme;
    private readonly PencilTheme? _pencilTheme;
    private readonly CleanJuiceTheme? _cleanJuiceTheme;
    private bool _startupOpened;
    private int _cascadeOffset;
    private IDialogHandle<AboutMacintoshDialogViewModel, object?>? _aboutHandle;
    private IDialogHandle<ControlPanelsDialogViewModel, object?>? _controlPanelsHandle;
    private IDialogHandle<CalculatorDialogViewModel, object?>? _calculatorHandle;

    #endregion Fields

    #region Properties

    public System7Theme Theme { get; }

    public IReadOnlyList<DesktopIconItem> DesktopItems { get; } = BuildDesktopItems();

    #endregion Properties

    #region Observable Properties

    [Observable] public partial string StatusMessage { get; set; } = "Ready · System Software 7.5.5";

    [Observable] public partial string ModeButtonLabel { get; set; } = "Invert Screen";

    [Observable] public partial int TrashItemCount { get; set; } = 3;

    [Observable] public partial bool IsBooting { get; set; }

    [Observable] public partial double BootProgress { get; set; } = 68;

    [Observable] public partial string BootStageText { get; set; } = "Starting Up…";

    [Observable] public partial string ActiveThemeName { get; set; } = "System7";

    #endregion Observable Properties

    #region Commands

    public ICommand OpenAboutCommand => Command(() => OpenAbout());

    public ICommand OpenControlPanelsCommand => Command(() => OpenControlPanels());

    public ICommand OpenCalculatorCommand => Command(() => OpenCalculator());

    public ICommand OpenSimpleTextCommand => Command(() => OpenSimpleText());

    public ICommand OpenMacintoshHdCommand => Command(() => OpenMacintoshHd());

    public ICommand OpenSystemFolderCommand => Command(() => OpenSystemFolder());

    public ICommand OpenReadMeCommand => Command(() => OpenReadMe());

    public ICommand SelectDesktopItemCommand => Command<string>(SelectDesktopItem);

    public ICommand OpenDesktopItemCommand => AsyncCommand<string>(OpenDesktopItemAsync);

    public ICommand EmptyTrashCommand => AsyncCommand(EmptyTrashAsync);

    public ICommand CloseActiveWindowCommand => AsyncCommand(CloseActiveWindowAsync);

    public ICommand CleanUpDesktopCommand => Command(CleanUpDesktop);

    public ICommand RestartCommand => AsyncCommand(RestartAsync);

    public ICommand ReplayBootCommand => AsyncCommand(RunBootSequenceAsync);

    public ICommand ToggleModeCommand => Command(() =>
    {
        var active = (_themeContext ?? ThemeContext.Resolver?.Invoke())?.Active as DefaultTheme ?? Theme;
        active.IsDark = !active.IsDark;
        ModeButtonLabel = active.IsDark ? "Normal Screen" : "Invert Screen";
        UpdateStatus(active.IsDark ? "Display inverted (Dark monochrome)." : "Display restored (Classic 1-bit white).");
    });

    public ICommand MenuActionCommand => Command<string>(action =>
        UpdateStatus($"Menu command: {action}"));

    public ICommand SelectThemeCommand => Command<string>(SwitchTheme);

    #endregion Commands

    #region Constructors

    public MainWindowViewModel(
        System7Theme theme,
        IDialogService dialogs,
        ThemeContext? themeContext = null,
        DefaultTheme? defaultTheme = null,
        Win98Theme? win98Theme = null,
        PrismTheme? prismTheme = null,
        PencilTheme? pencilTheme = null,
        CleanJuiceTheme? cleanJuiceTheme = null)
    {
        Theme = theme;
        _dialogs = dialogs;
        _themeContext = themeContext;
        _defaultTheme = defaultTheme;
        _win98Theme = win98Theme;
        _prismTheme = prismTheme;
        _pencilTheme = pencilTheme;
        _cleanJuiceTheme = cleanJuiceTheme;
        Dispatcher.UIThread.Post(OpenStartupWindows, DispatcherPriority.Loaded);
    }

    #endregion Constructors

    #region Methods

    public void OpenStartupWindows()
    {
        if (_startupOpened)
            return;

        _startupOpened = true;
        OpenAbout(initialX: 574, initialY: 20);
        OpenCalculator(initialX: 574, initialY: 312);
        OpenControlPanels(initialX: 20, initialY: 20);
    }

    public IDialogHandle<ControlPanelsDialogViewModel, object?> OpenControlPanels(double? initialX = null, double? initialY = null)
    {
        if (_controlPanelsHandle is { IsOpen: true })
        {
            _controlPanelsHandle.BringToFront();
            UpdateStatus("Activated Control Panels — System 7.5.");
            return _controlPanelsHandle;
        }

        _controlPanelsHandle = _dialogs.Open<ControlPanelsDialogViewModel>(
            scope: DesktopScope,
            configure: vm => vm.StatusCallback = UpdateStatus,
            options: BuildWindowOptions(initialX ?? NextCascadeX(32), initialY ?? NextCascadeY(28), minWidth: 460, minHeight: 420));

        UpdateStatus("Opened Control Panels — System 7.5.");
        return _controlPanelsHandle;
    }

    public IDialogHandle<AboutMacintoshDialogViewModel, object?> OpenAbout(double? initialX = null, double? initialY = null)
    {
        if (_aboutHandle is { IsOpen: true })
        {
            _aboutHandle.BringToFront();
            UpdateStatus("Activated About This Macintosh.");
            return _aboutHandle;
        }

        _aboutHandle = _dialogs.Open<AboutMacintoshDialogViewModel>(
            scope: DesktopScope,
            configure: vm => vm.StatusMessage = StatusMessage,
            options: BuildWindowOptions(initialX ?? NextCascadeX(180), initialY ?? NextCascadeY(44), resizable: false));

        UpdateStatus("Opened About This Macintosh.");
        return _aboutHandle;
    }

    public IDialogHandle<CalculatorDialogViewModel, object?> OpenCalculator(double? initialX = null, double? initialY = null)
    {
        if (_calculatorHandle is { IsOpen: true })
        {
            _calculatorHandle.BringToFront();
            UpdateStatus("Activated Calculator.");
            return _calculatorHandle;
        }

        _calculatorHandle = _dialogs.Open<CalculatorDialogViewModel>(
            scope: DesktopScope,
            options: BuildWindowOptions(initialX ?? NextCascadeX(320), initialY ?? NextCascadeY(72), resizable: false));

        UpdateStatus("Opened Calculator desk accessory.");
        return _calculatorHandle;
    }

    public IDialogHandle<SimpleTextDialogViewModel, object?> OpenSimpleText(double? initialX = null, double? initialY = null)
    {
        var handle = _dialogs.Open<SimpleTextDialogViewModel>(
            scope: DesktopScope,
            options: BuildWindowOptions(initialX ?? NextCascadeX(120), initialY ?? NextCascadeY(60), minWidth: 320, minHeight: 240));

        UpdateStatus("Opened SimpleText.");
        return handle;
    }

    public IDialogHandle<FinderFolderDialogViewModel, object?> OpenMacintoshHd()
    {
        var handle = _dialogs.Open<FinderFolderDialogViewModel>(
            scope: DesktopScope,
            configure: vm =>
            {
                vm.Title = "Macintosh HD";
                vm.DetailsText = "5 items  ·  12.4 MB in disk  ·  27.6 MB available";
                vm.SummaryNote = "Startup volume contents:";
                vm.Items = ["System Folder", "Applications", "SimpleText", "HyperCard 2.1", "Read Me"];
                vm.SelectedItem = "System Folder";
            },
            options: BuildWindowOptions(NextCascadeX(96), NextCascadeY(48)));

        UpdateStatus("Opened Macintosh HD.");
        return handle;
    }

    public IDialogHandle<FinderFolderDialogViewModel, object?> OpenSystemFolder()
    {
        var handle = _dialogs.Open<FinderFolderDialogViewModel>(
            scope: DesktopScope,
            configure: vm =>
            {
                vm.Title = "System Folder";
                vm.DetailsText = "6 items  ·  System Software 7.5.5";
                vm.SummaryNote = "Core System 7 extensions and desk accessories:";
                vm.Items = ["System", "Finder", "Apple Menu Items", "Control Panels", "Extensions", "Fonts"];
                vm.SelectedItem = "Finder";
            },
            options: BuildWindowOptions(NextCascadeX(140), NextCascadeY(70)));

        UpdateStatus("Opened System Folder.");
        return handle;
    }

    public IDialogHandle<FinderFolderDialogViewModel, object?> OpenReadMe()
    {
        var handle = _dialogs.Open<FinderFolderDialogViewModel>(
            scope: DesktopScope,
            configure: vm =>
            {
                vm.Title = "Read Me";
                vm.DetailsText = "SimpleText Document  ·  4 K";
                vm.SummaryNote = "AngelSix.Themes.System7 — Faithful 1-bit Classic Mac OS theme with zero hover jitter, pinstripe title bars, checkered scrollbars, and scoped DI + MVVM dialogs.";
                vm.Items = ["Drag any title bar to move windows", "Click any window to bring it to front", "Edit SimpleText and close it to test CanCloseAsync()", "Click Trash or Special → Empty Trash… for a modal alert"];
                vm.SelectedItem = "Drag any title bar to move windows";
            },
            options: BuildWindowOptions(NextCascadeX(160), NextCascadeY(92)));

        UpdateStatus("Opened Read Me.");
        return handle;
    }

    public async Task EmptyTrashAsync()
    {
        if (TrashItemCount == 0)
        {
            await _dialogs.ShowAsync<AlertDialogViewModel, bool>(
                scope: DesktopScope,
                configure: alert =>
                {
                    alert.Title = string.Empty;
                    alert.AlertTitle = "Trash is Empty";
                    alert.Message = "There are no items in the Trash to remove.";
                    alert.ConfirmText = "OK";
                    alert.ShowCancel = false;
                },
                options: BuildModalAlertOptions());
            return;
        }

        var count = TrashItemCount;
        var result = await _dialogs.ShowAsync<AlertDialogViewModel, bool>(
            scope: DesktopScope,
            configure: alert =>
            {
                alert.Title = string.Empty;
                alert.AlertTitle = "Empty Trash";
                alert.Message = $"Are you sure you want to permanently remove the {count} items in the Trash? You cannot undo this action.";
                alert.ConfirmText = "OK";
                alert.CancelText = "Cancel";
                alert.ShowCancel = true;
            },
            options: BuildModalAlertOptions());

        if (result.IsConfirmed && result.Value)
        {
            TrashItemCount = 0;
            UpdateStatus($"Trash emptied ({count} items permanently removed).");
        }
        else
        {
            UpdateStatus("Empty Trash cancelled.");
        }
    }

    private void SelectDesktopItem(string? id)
    {
        foreach (var item in DesktopItems)
            item.IsSelected = string.Equals(item.Id, id, System.StringComparison.Ordinal);

        if (!string.IsNullOrWhiteSpace(id))
            UpdateStatus($"Selected {DesktopItems.FirstOrDefault(i => i.IsSelected)?.Label ?? id}. Double-click to open.");
    }

    private async Task OpenDesktopItemAsync(string? id)
    {
        SelectDesktopItem(id);
        switch (id)
        {
            case "MacintoshHD": OpenMacintoshHd(); break;
            case "SystemFolder": OpenSystemFolder(); break;
            case "ReadMe": OpenReadMe(); break;
            case "SimpleText": OpenSimpleText(); break;
            case "Calculator": OpenCalculator(); break;
            case "ControlPanels": OpenControlPanels(); break;
            case "Trash": await EmptyTrashAsync(); break;
        }
    }

    private async Task CloseActiveWindowAsync()
    {
        var active = _dialogs.OpenDialogs.LastOrDefault(d => d.ViewModel.IsActive)
            ?? _dialogs.OpenDialogs.LastOrDefault();

        if (active is null)
        {
            UpdateStatus("No open window to close.");
            return;
        }

        var closed = await active.TryCloseAsync();
        if (closed)
            UpdateStatus($"Closed {active.ViewModel.Title}.");
    }

    private void CleanUpDesktop()
    {
        _cascadeOffset = 0;
        TrashItemCount = 3;
        foreach (var item in DesktopItems)
            item.ResetPosition();
        UpdateStatus("Desktop cleaned up.");
    }

    private async Task RestartAsync()
    {
        var result = await _dialogs.ShowAsync<AlertDialogViewModel, bool>(
            scope: DesktopScope,
            configure: alert =>
            {
                alert.Title = string.Empty;
                alert.AlertTitle = "Restart Macintosh";
                alert.Message = "Close all open windows and restore the initial System 7.5 desktop?";
                alert.ConfirmText = "Restart";
                alert.CancelText = "Cancel";
                alert.ShowCancel = true;
            },
            options: BuildModalAlertOptions());

        if (!result.IsConfirmed || !result.Value)
        {
            UpdateStatus("Restart cancelled.");
            return;
        }

        foreach (var handle in _dialogs.OpenDialogs.ToList())
            await handle.TryCloseAsync();

        _startupOpened = false;
        TrashItemCount = 3;
        await RunBootSequenceAsync();
        OpenStartupWindows();
        UpdateStatus("Macintosh restarted · System Software 7.5.5.");
    }

    public async Task RunBootSequenceAsync()
    {
        IsBooting = true;
        BootProgress = 12;
        BootStageText = "Welcome to Macintosh.";
        await Task.Delay(450);
        BootProgress = 48;
        BootStageText = "Loading System Extensions…";
        await Task.Delay(450);
        BootProgress = 86;
        BootStageText = "Starting Finder 7.5.5…";
        await Task.Delay(450);
        BootProgress = 100;
        await Task.Delay(250);
        IsBooting = false;
    }

    public void SwitchTheme(string? name)
    {
        var context = _themeContext ?? ThemeContext.Resolver?.Invoke();
        if (context is null || string.IsNullOrWhiteSpace(name))
            return;

        DefaultTheme next = name switch
        {
            "Default" => _defaultTheme ?? new DefaultTheme(),
            "Win98" => _win98Theme ?? new Win98Theme(),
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
        UpdateStatus($"Switched active theme to {name}.");
    }

    private void UpdateStatus(string message)
    {
        StatusMessage = message;
        if (_aboutHandle is { IsOpen: true })
            _aboutHandle.ViewModel.StatusMessage = message;
    }

    private double NextCascadeX(double baseX)
    {
        var offset = (_cascadeOffset % 5) * 24;
        _cascadeOffset++;
        return baseX + offset;
    }

    private double NextCascadeY(double baseY) => baseY + ((_cascadeOffset % 5) * 20);

    private static DialogOptions BuildWindowOptions(
        double x,
        double y,
        bool resizable = true,
        double? minWidth = 300,
        double? minHeight = 220) => new()
    {
        Modal = false,
        Draggable = true,
        Resizable = resizable,
        ShowCloseButton = true,
        ShowMaximizeButton = resizable,
        DismissOnBackdropClick = false,
        DismissOnEscape = false,
        Backdrop = DialogBackdrop.None,
        InitialX = x,
        InitialY = y,
        MinWidth = minWidth,
        MinHeight = minHeight
    };

    private static IReadOnlyList<DesktopIconItem> BuildDesktopItems()
    {
        var icons = new System7Icons();
        return
        [
            new("MacintoshHD", "Macintosh HD", nameof(System7Icons.ClassicDisk), Geometry.Parse(icons.ClassicDisk), 996, 16),
            new("SystemFolder", "System Folder", nameof(System7Icons.ClassicFolder), Geometry.Parse(icons.ClassicFolder), 996, 94),
            new("ReadMe", "Read Me", nameof(System7Icons.ClassicDocument), Geometry.Parse(icons.ClassicDocument), 996, 172),
            new("SimpleText", "SimpleText", nameof(System7Icons.ClassicSimpleText), Geometry.Parse(icons.ClassicSimpleText), 996, 250),
            new("Calculator", "Calculator", nameof(System7Icons.ClassicCalculator), Geometry.Parse(icons.ClassicCalculator), 996, 328),
            new("ControlPanels", "Control Panels", nameof(System7Icons.ClassicControlPanels), Geometry.Parse(icons.ClassicControlPanels), 996, 406),
            new("Trash", "Trash", nameof(System7Icons.ClassicTrash), Geometry.Parse(icons.ClassicTrash), 996, 598)
        ];
    }

    private static DialogOptions BuildModalAlertOptions() => new()
    {
        Modal = true,
        Draggable = false,
        ShowCloseButton = false,
        DismissOnBackdropClick = false,
        DismissOnEscape = true,
        Backdrop = DialogBackdrop.None
    };

    #endregion Methods
}

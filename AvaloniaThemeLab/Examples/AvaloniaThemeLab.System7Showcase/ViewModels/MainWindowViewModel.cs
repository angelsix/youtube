using System.Collections.Generic;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.System7;

namespace AvaloniaThemeLab.System7Showcase.ViewModels;

/// <summary>Desktop icon entry shown along the right edge of the System 7 desktop.</summary>
public sealed record DesktopIconItem(string Label, string IconKey);

/// <summary>ViewModel driving the Classic Mac OS System 7 showcase desktop, control panels, and alert dialog.</summary>
public sealed partial class MainWindowViewModel : ViewModelBase
{
    #region Properties

    public System7Theme Theme { get; }

    public IReadOnlyList<string> FontChoices { get; } =
    [
        "Chicago 12pt",
        "Geneva 9pt",
        "Monaco 9pt",
        "New York 12pt"
    ];

    public IReadOnlyList<string> FinderItems { get; } =
    [
        "Read Me",
        "TeachText",
        "HyperCard 2.1",
        "MacPaint",
        "MacWrite II",
        "ResEdit 2.1.1",
        "Scrapbook",
        "SimpleText",
        "System Folder"
    ];

    public IReadOnlyList<DesktopIconItem> DesktopItems { get; } =
    [
        new("Macintosh HD", nameof(System7Icons.ClassicDisk)),
        new("System Folder", nameof(System7Icons.ClassicFolder)),
        new("Read Me", nameof(System7Icons.ClassicDocument)),
        new("Trash", nameof(System7Icons.ClassicTrash))
    ];

    #endregion Properties

    #region Observable Properties

    [Observable] public partial string VolumeName { get; set; } = "Macintosh HD";

    [Observable] public partial string SelectedFont { get; set; } = "Chicago 12pt";

    [Observable] public partial string SelectedFinderItem { get; set; } = "HyperCard 2.1";

    [Observable] public partial bool ShowDesktopPattern { get; set; } = true;

    [Observable] public partial bool EnableBalloonHelp { get; set; } = true;

    [Observable] public partial bool Enable32BitAddressing { get; set; } = false;

    [Observable] public partial bool IsMonochromeMode { get; set; } = true;

    [Observable] public partial bool IsSixteenGraysMode { get; set; } = false;

    [Observable] public partial bool IsColorMode { get; set; } = false;

    [Observable] public partial double MemoryUsagePercent { get; set; } = 68;

    [Observable] public partial string StatusMessage { get; set; } = "Ready · System Software 7.5.5";

    [Observable] public partial string ModeButtonLabel { get; set; } = "Invert Screen";

    #endregion Observable Properties

    #region Commands

    public ICommand ApplyControlPanelCommand => Command(() =>
        StatusMessage = $"Saved settings for {VolumeName} ({SelectedFont}).");

    public ICommand ResetDefaultsCommand => Command(() =>
    {
        VolumeName = "Macintosh HD";
        SelectedFont = "Chicago 12pt";
        ShowDesktopPattern = true;
        EnableBalloonHelp = true;
        Enable32BitAddressing = false;
        IsMonochromeMode = true;
        IsSixteenGraysMode = false;
        IsColorMode = false;
        StatusMessage = "Restored System 7 factory defaults.";
    });

    public ICommand EmptyTrashCommand => Command(() =>
        StatusMessage = "Trash emptied (3 items permanently removed).");

    public ICommand CancelAlertCommand => Command(() =>
        StatusMessage = "Empty Trash cancelled.");

    public ICommand ToggleModeCommand => Command(() =>
    {
        Theme.IsDark = !Theme.IsDark;
        ModeButtonLabel = Theme.IsDark ? "Normal Screen" : "Invert Screen";
        StatusMessage = Theme.IsDark ? "Display inverted (Dark monochrome)." : "Display restored (Classic 1-bit white).";
    });

    public ICommand MenuActionCommand => Command<string>(action =>
        StatusMessage = $"Menu command: {action}");

    #endregion Commands

    #region Constructors

    public MainWindowViewModel(System7Theme theme)
    {
        Theme = theme;
    }

    #endregion Constructors
}

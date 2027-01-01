using System;
using System.Collections.Generic;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.Default.Dialogs;

namespace AvaloniaThemeLab.System7Showcase.ViewModels;

/// <summary>ViewModel for the Control Panels — System 7.5 window.</summary>
public sealed partial class ControlPanelsDialogViewModel : DialogViewModel
{
    #region Properties

    public Action<string>? StatusCallback { get; set; }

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

    [Observable] public partial string DiskCacheSize { get; set; } = "512 K";

    [Observable] public partial string DetailsText { get; set; } = "9 items  ·  12.4 MB in disk  ·  27.6 MB available";

    #endregion Observable Properties

    #region Commands

    public ICommand ApplyControlPanelCommand => Command(() =>
        StatusCallback?.Invoke($"Saved settings for {VolumeName} ({SelectedFont})."));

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
        DiskCacheSize = "512 K";
        StatusCallback?.Invoke("Restored System 7 factory defaults.");
    });

    #endregion Commands

    #region Constructors

    public ControlPanelsDialogViewModel()
    {
        Title = "Control Panels — System 7.5";
    }

    #endregion Constructors
}

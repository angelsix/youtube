using System.Collections.Generic;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.Win98;

namespace AvaloniaThemeLab.Win98Showcase.ViewModels;

/// <summary>Classic Windows 98 System Properties dialog with General, Device Manager, Performance, and About tabs, whole-chunk progress bar, pointed slider, and live Light/Dark theme switch.</summary>
public sealed partial class SystemPropertiesViewModel : Win98AppDialogViewModel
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

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial string ConfigPath { get; set; } = @"C:\WINDOWS\SYSTEM32\WIN98.INI";

    [Observable]
    public partial string SelectedColorScheme { get; set; } = "Windows Standard";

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

    #endregion Observable Properties

    #region Commands

    public ICommand OkCommand => Command(() =>
    {
        StatusMessage = $"Applied scheme '{SelectedColorScheme}' ({ProgressValue:0}%)";
        Close();
    });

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

    public ICommand ClosePropertiesCommand => Command(Close);

    #endregion Commands

    #region Constructors

    public SystemPropertiesViewModel(Win98Theme theme)
    {
        Theme = theme;
        Title = "System Properties — AngelSix.Themes.Win98";
        IconKey = nameof(Win98Icons.Win98Settings);
        IsLightScheme = !theme.IsDark;
        IsDarkScheme = theme.IsDark;
    }

    #endregion Constructors
}

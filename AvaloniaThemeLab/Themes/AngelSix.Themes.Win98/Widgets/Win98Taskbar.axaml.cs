using System.Windows.Input;
using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AngelSix.Themes.Win98;

/// <summary>Classic Windows 98 bottom taskbar with raised Start button, live window strip, and sunken system tray clock.</summary>
public partial class Win98Taskbar : UserControl
{
    #region Properties

    [Styled]
    public partial ICommand? StartCommand { get; set; }

    [Styled]
    public partial bool IsStartMenuOpen { get; set; }

    [Styled, Content]
    public partial object? TaskbarItems { get; set; }

    [Styled]
    public partial string ClockText { get; set; }

    #endregion Properties

    #region Constructors

    public Win98Taskbar()
    {
        ClockText = "9:41 AM";
        InitializeComponent();
    }

    #endregion Constructors
}

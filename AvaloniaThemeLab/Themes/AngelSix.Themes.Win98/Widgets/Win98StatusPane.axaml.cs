using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AngelSix.Themes.Win98;

/// <summary>A single sunken pane inside a Windows 98 status bar.</summary>
public partial class Win98StatusPane : UserControl
{
    #region Properties

    [Styled, Content]
    public partial object? Text { get; set; }

    #endregion Properties

    #region Constructors

    public Win98StatusPane() => InitializeComponent();

    #endregion Constructors
}

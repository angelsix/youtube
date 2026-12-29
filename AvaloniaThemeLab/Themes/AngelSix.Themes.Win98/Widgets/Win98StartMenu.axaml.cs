using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AngelSix.Themes.Win98;

/// <summary>Classic Windows 98 Start Menu with a vertical blue-gradient sidebar strip and hierarchical menu items.</summary>
public partial class Win98StartMenu : UserControl
{
    #region Properties

    [Styled]
    public partial string BannerTitle { get; set; }

    [Styled]
    public partial string BannerVersion { get; set; }

    [Styled, Content]
    public partial object? MenuContent { get; set; }

    #endregion Properties

    #region Constructors

    public Win98StartMenu()
    {
        BannerTitle = "Windows";
        BannerVersion = "98";
        InitializeComponent();
    }

    #endregion Constructors
}

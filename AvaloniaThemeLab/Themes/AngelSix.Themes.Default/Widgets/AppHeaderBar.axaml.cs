using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>A reusable spacious application command header bar with title/subtitle, centered command slot, and right actions slot.</summary>
public partial class AppHeaderBar : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Title { get; set; }

    [Styled(Default = "")]
    public partial string Subtitle { get; set; }

    [Styled]
    public partial object? CenterSlot { get; set; }

    [Styled]
    public partial object? ActionsSlot { get; set; }

    #endregion Properties

    #region Constructors

    public AppHeaderBar() => InitializeComponent();

    #endregion Constructors
}
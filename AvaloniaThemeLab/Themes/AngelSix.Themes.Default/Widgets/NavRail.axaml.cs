using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>A reusable collapsible navigation rail container with scrollable items slot and pinned footer slot.</summary>
public partial class NavRail : UserControl
{
    #region Properties

    [Styled(Default = true)]
    public partial bool IsExpanded { get; set; }

    [Styled]
    public partial object? ItemsSlot { get; set; }

    [Styled]
    public partial object? FooterSlot { get; set; }

    #endregion Properties

    #region Constructors

    public NavRail() => InitializeComponent();

    #endregion Constructors
}
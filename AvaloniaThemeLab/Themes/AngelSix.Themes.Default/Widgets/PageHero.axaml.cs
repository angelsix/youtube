using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>A reusable page header pairing an accent eyebrow, display heading, wrapped subtitle, and optional right-aligned actions slot.</summary>
public partial class PageHero : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Eyebrow { get; set; }

    [Styled(Default = "")]
    public partial string Title { get; set; }

    [Styled(Default = "")]
    public partial string Description { get; set; }

    [Styled]
    public partial object? ActionsSlot { get; set; }

    #endregion Properties

    #region Constructors

    public PageHero() => InitializeComponent();

    #endregion Constructors
}
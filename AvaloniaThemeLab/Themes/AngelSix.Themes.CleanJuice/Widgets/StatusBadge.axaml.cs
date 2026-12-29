using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.CleanJuice;

/// <summary>Compact rounded CleanJuice status pill badge with optional live indicator dot, icon, and neon glow.</summary>
public partial class StatusBadge : UserControl
{
    #region Properties

    /// <summary>Label text inside the status pill.</summary>
    [Styled(Default = "Charging")]
    public partial string Text { get; set; }

    /// <summary>Whether to show the leading live indicator dot.</summary>
    [Styled(Default = true)]
    public partial bool ShowDot { get; set; }

    /// <summary>Whether to show an icon before the label.</summary>
    [Styled]
    public partial bool ShowIcon { get; set; }

    /// <summary>Icon name from <see cref="CleanJuiceIcons"/> when <see cref="ShowIcon"/> is true.</summary>
    [Styled(Default = nameof(CleanJuiceIcons.FastChargeBolts))]
    public partial string IconName { get; set; }

    /// <summary>Whether to apply a subtle CleanJuice neon glow halo.</summary>
    [Styled]
    public partial bool Glow { get; set; }

    #endregion Properties

    #region Constructors

    public StatusBadge() => InitializeComponent();

    #endregion Constructors
}

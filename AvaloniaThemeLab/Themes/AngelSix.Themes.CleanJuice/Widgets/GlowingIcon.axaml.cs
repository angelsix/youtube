using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.CleanJuice;

/// <summary>Reusable glowing icon accent powered by <see cref="CleanJuiceGlow"/> and the theme's <c>IconSize</c> ladder.</summary>
public partial class GlowingIcon : UserControl
{
    #region Properties

    /// <summary>Icon name, geometry, or image passed through to the inner <see cref="Default.Icon"/>.</summary>
    [Styled]
    public partial object? Icon { get; set; }

    /// <summary>Square icon dimension; defaults to 24 (IconSizeLg) if not set.</summary>
    [Styled(Default = 24.0)]
    public partial double IconSize { get; set; }

    /// <summary>Blur radius for the neon glow halo.</summary>
    [Styled(Default = 12.0)]
    public partial double GlowBlur { get; set; }

    #endregion Properties

    #region Constructors

    public GlowingIcon() => InitializeComponent();

    #endregion Constructors
}

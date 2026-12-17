using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>Shared theme input for paper, ink and interactive drawing layers.</summary>
public abstract partial class IllustratedLayer : Control
{
    #region Properties

    [Styled(AffectsRender = true)]
    public partial IllustrationPalette Palette { get; set; }

    #endregion Properties

    #region Methods

    protected virtual void OnPaletteChanged() { }

    #endregion Methods
}

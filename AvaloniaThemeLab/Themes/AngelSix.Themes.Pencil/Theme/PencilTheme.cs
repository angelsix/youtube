using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Media;

namespace AngelSix.Themes.Pencil;

/// <summary>Paper, ink and display type for the AngelSix homepage.</summary>
[Theme(FallbackHue = "Neutral")]
public sealed partial class PencilTheme : DefaultTheme
{
    #region Theme Overrides

    public override PencilIcons Icons { get; } = new();
    public override bool AutoHideScrollBars => true;
    public override FontFamily HeadingFontFamily => Fonts.Fraunces;
    public override FontStyle EmphasisStyle => FontStyle.Italic;
    public override Color SurfaceDefault => EffectiveIsDark ? SaturationRamp.Mix(AccentNeutral, Colors.Black, 0.34) : base.SurfaceDefault;
    public override Color HeadingInk => EffectiveIsDark ? SaturationRamp.Mix(AccentPrimary, AccentSurface, 0.65) : AccentPrimary;
    public override Color SectionFill => EffectiveIsDark ? Shade(0.025) : Color.Parse("#ECE3D1");
    public override Color CardFill => EffectiveIsDark ? Shade(0.09) : Color.Parse("#FCF7EC");
    public override Color PageRule => EffectiveIsDark ? Shade(0.29) : Color.Parse("#CFC1A8");
    public override Color BannerFill => SaturationRamp.Mix(AccentNeutral, AccentSuccess, 0.35);
    public override Color StickerTape => WithAlpha(SaturationRamp.Mix(PageRule, AccentWarning, 0.22), 199);
    public override double ActionHeight => (ControlHeightMd + ControlHeightLg) / 2;
    public override Thickness ButtonPadding => new(SpacingXxl, SpacingLg + SpacingSm);
    public override Color BannerInk => Color.Parse("#FFF8E9");
    public override double Radius => BaseSize / 3;
    public override Color BannerAccent => SaturationRamp.Mix(AccentPrimary, AccentSurface, 0.71);
    public override BoxShadows PanelShadow => PaperShadow(false);
    public override BoxShadows HoverPanelShadow => PaperShadow(true);

    #endregion Theme Overrides

    #region Pencil-Only Tokens

    [ThemeFallback(nameof(PageRule))]
    public Color ScrollInk => EffectiveIsDark ? Color.Parse("#A2CFB889") : Color.Parse("#978F784C");

    [ThemeFallback(nameof(PageRule))]
    public Color MarginRule => EffectiveIsDark ? Color.Parse("#55C85A4B") : Color.Parse("#66C85A4B");

    [ThemeFallback(nameof(SectionFill))]
    public Color PaperWash => EffectiveIsDark ? Shade(0.05) : Color.Parse("#F8F2E4");

    [ThemeFallback(nameof(AccentWarning))]
    public Color Highlighter => EffectiveIsDark ? Color.Parse("#66E8C547") : Color.Parse("#88F5DC6B");

    #endregion Pencil-Only Tokens

    #region Constructors

    public PencilTheme()
    {
        FontFamily = Fonts.DMSans;
        AccentSurface = Color.Parse("#F5EFE3");
        AccentNeutral = Color.Parse("#242C26");
        AccentPrimary = Color.Parse("#8C3D2C");
        AccentSuccess = Color.Parse("#4E5941");
        AccentInfo = Color.Parse("#3E8C93");
        AccentSubtle = Color.Parse("#8A5F9C");
        Animation = 190;
    }

    #endregion Constructors

    #region Methods

    private Color Shade(double amount) => SaturationRamp.Mix(AccentNeutral, AccentSurface, amount);
    private BoxShadows PaperShadow(bool raised) => new(
        new BoxShadow { OffsetY = ThicknessLgDouble, Color = SaturationRamp.Mix(PageRule, SectionFill, 0.28) },
        [new BoxShadow
        {
            OffsetY = raised ? SpacingXxl : SpacingLg,
            Blur = raised ? SpacingXxl * 1.5 : SpacingXxl,
            Spread = -SpacingMd,
            Color = EffectiveIsDark ? Color.Parse("#9B101611") : Color.Parse("#52463622")
        }]);

    #endregion Methods
}

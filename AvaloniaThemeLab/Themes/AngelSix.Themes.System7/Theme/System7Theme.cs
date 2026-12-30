using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Media;

namespace AngelSix.Themes.System7;

/// <summary>Classic Mac OS (System 7) 1-bit high-contrast monochrome theme derived from <see cref="DefaultTheme"/>.</summary>
[Theme(FallbackHue = "Neutral")]
public partial class System7Theme : DefaultTheme
{
    #region Fields

    private (bool IsDark, double Scale, Color Paper, Color Ink)? _cachedBrushKey;
    private IBrush? _cachedDesktopBrush;
    private IBrush? _cachedScrollTrackBrush;
    private IBrush? _cachedPinstripeBrush;

    #endregion Fields

    #region Theme Overrides

    public override System7Icons Icons { get; } = new();

    public override bool AutoHideScrollBars => false;

    public override FontFamily HeadingFontFamily => FontFamily;

    public override FontFamily CaptionFontFamily => FontFamily;

    /// <summary>Authentic Classic Mac 12pt Geneva sizing with crisp 1-bit aliased rendering and clean multi-line metrics.</summary>
    public override double FontSize => BaseSize * 0.85;

    public override double Radius => BaseSize * 0.45;

    public override double ActionHeight => ControlHeightSm;

    public override Thickness ButtonPadding => new(SpacingXxl, SpacingMd);

    public override Thickness CardPadding => new(SpacingXl);

    public override Color SurfaceDefault => System7Paper;

    public override Color CardFill => System7Paper;

    public override Color SectionFill => System7Paper;

    public override Color HeaderFill => System7Paper;

    public override Color PageRule => System7Ink;

    public override Color FrameLine => System7Ink;

    public override Color ButtonLine => System7Ink;

    public override Color HeadingInk => System7Ink;

    public override Color TitleInk => System7Ink;

    public override Color BodyInk => System7Ink;

    public override Color BannerFill => System7Ink;

    public override Color BannerInk => System7Paper;

    public override BoxShadows PanelShadow => System7WindowShadow;

    public override BoxShadows HoverPanelShadow => System7WindowShadow;

    public override BoxShadows ActionShadow => BevelShadows.HardOffset(ThicknessSmDouble, ThicknessSmDouble, System7Ink);

    #endregion Theme Overrides

    #region System 7 Tokens

    [ThemeFallback(nameof(TitleInk))]
    public Color System7Ink => EffectiveIsDark ? Color.Parse("#F5F5F5") : Color.Parse("#000000");

    [ThemeFallback(nameof(SurfaceDefault))]
    public Color System7Paper => EffectiveIsDark ? Color.Parse("#111111") : Color.Parse("#FFFFFF");

    [ThemeFallback(nameof(PageRule))]
    public Color System7Border => System7Ink;

    [ThemeFallback(nameof(PageRule))]
    public Color System7DimInk => EffectiveIsDark ? Color.Parse("#9A9A9A") : Color.Parse("#767676");

    [ThemeFallback(nameof(PageRule))]
    public Color System7DesktopDarkStipple => EffectiveIsDark ? Color.Parse("#333333") : System7Ink;

    [ThemeFallback(nameof(PageRule))]
    public Color System7ScrollDarkStipple => EffectiveIsDark ? Color.Parse("#666666") : System7Ink;

    /// <summary>Hard 2px solid offset shadow for System 7 windows and dialogs.</summary>
    public BoxShadows System7WindowShadow => BevelShadows.HardOffset(ThicknessMdDouble, ThicknessMdDouble, System7Ink);

    /// <summary>Hard 2px solid offset shadow for System 7 dropdowns and popups.</summary>
    public BoxShadows System7MenuShadow => BevelShadows.HardOffset(ThicknessMdDouble, ThicknessMdDouble, System7Ink);

    /// <summary>Classic System 7 double-outlined default push-button ring.</summary>
    public BoxShadows System7DefaultButtonRing =>
        BevelShadows.OutlineRing(System7Paper, ThicknessMdDouble, System7Ink, ThicknessXlDouble);

    /// <summary>Classic 50% 1-bit stipple desktop pattern (#000000 / #FFFFFF checkerboard matching real System 7).</summary>
    [ThemeFallback(nameof(SurfaceDefault))]
    public IBrush System7DesktopBrush
    {
        get { EnsureBrushCache(); return _cachedDesktopBrush!; }
    }

    /// <summary>Classic 50% 1-bit checkerboard scrollbar track pattern.</summary>
    [ThemeFallback(nameof(SurfaceDefault))]
    public IBrush System7ScrollTrackBrush
    {
        get { EnsureBrushCache(); return _cachedScrollTrackBrush!; }
    }

    /// <summary>Classic 6-stripe horizontal pinstripe pattern for active System 7 title bars.</summary>
    [ThemeFallback(nameof(BannerFill))]
    public IBrush System7TitlePinstripeBrush
    {
        get { EnsureBrushCache(); return _cachedPinstripeBrush!; }
    }

    #endregion System 7 Tokens

    #region Constructors

    public System7Theme()
    {
        // Theme Exception: FontFamily: Proprietary Classic Mac OS Geneva/Charcoal system font fallback chain cannot be bundled in an MIT package.
        FontFamily = new FontFamily("Geneva, Charcoal, Helvetica, $Default");
        AccentSurface = Color.Parse("#FFFFFF");
        AccentSurfaceDarkSeed = Color.Parse("#111111");
        AccentNeutral = Color.Parse("#000000");
        AccentNeutralDarkSeed = Color.Parse("#F5F5F5");
        AccentPrimary = Color.Parse("#000000");
        AccentFocus = Color.Parse("#000000");
        WebRenderStyle = false;
        Animation = 0;
        HoverScale = 1.0;
        PressedScale = 1.0;
    }

    #endregion Constructors

    #region Methods

    private void EnsureBrushCache()
    {
        var key = (EffectiveIsDark, BaseSize, System7Paper, System7Ink);
        if (_cachedBrushKey == key)
            return;

        _cachedBrushKey = key;
        _cachedDesktopBrush = PatternBrushes.Checker(System7Paper, System7DesktopDarkStipple, cellSize: 2, scale: BaseSize);
        _cachedScrollTrackBrush = PatternBrushes.Checker(System7Paper, System7ScrollDarkStipple, cellSize: 2, scale: BaseSize);
        _cachedPinstripeBrush = PatternBrushes.HorizontalStripes(System7Ink, System7Paper, stripeHeight: 1, gapHeight: 1, scale: BaseSize);
    }

    #endregion Methods
}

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

    private bool? _cachedBrushPolarity;
    private IBrush? _cachedDesktopBrush;
    private IBrush? _cachedScrollTrackBrush;
    private IBrush? _cachedPinstripeBrush;

    #endregion Fields

    #region Theme Overrides

    public override System7Icons Icons { get; } = new();

    public override bool AutoHideScrollBars => false;

    public override FontFamily HeadingFontFamily => new("Geneva, Charcoal, Helvetica, $Default");

    public override FontFamily CaptionFontFamily => new("Geneva, Charcoal, Helvetica, $Default");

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

    public override BoxShadows ActionShadow => new(
        new BoxShadow
        {
            OffsetX = ThicknessSmDouble,
            OffsetY = ThicknessSmDouble,
            Blur = 0,
            Spread = 0,
            Color = System7Ink
        });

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

    /// <summary>Hard 2px solid offset shadow for System 7 windows and dialogs.</summary>
    public BoxShadows System7WindowShadow => new(
        new BoxShadow
        {
            OffsetX = ThicknessMdDouble,
            OffsetY = ThicknessMdDouble,
            Blur = 0,
            Spread = 0,
            Color = System7Ink
        });

    /// <summary>Hard 2px solid offset shadow for System 7 dropdowns and popups.</summary>
    public BoxShadows System7MenuShadow => new(
        new BoxShadow
        {
            OffsetX = ThicknessMdDouble,
            OffsetY = ThicknessMdDouble,
            Blur = 0,
            Spread = 0,
            Color = System7Ink
        });

    /// <summary>Classic System 7 double-outlined default push-button ring.</summary>
    public BoxShadows System7DefaultButtonRing => new(
        new BoxShadow
        {
            OffsetX = 0,
            OffsetY = 0,
            Blur = 0,
            Spread = ThicknessMdDouble,
            Color = System7Paper
        },
        [
            new BoxShadow
            {
                OffsetX = 0,
                OffsetY = 0,
                Blur = 0,
                Spread = ThicknessXlDouble,
                Color = System7Ink
            }
        ]);

    /// <summary>Classic 50% 1-bit stipple desktop pattern (#000000 / #FFFFFF checkerboard matching real System 7).</summary>
    public IBrush System7DesktopBrush
    {
        get { EnsureBrushCache(); return _cachedDesktopBrush!; }
    }

    /// <summary>Classic 50% 1-bit checkerboard scrollbar track pattern.</summary>
    public IBrush System7ScrollTrackBrush
    {
        get { EnsureBrushCache(); return _cachedScrollTrackBrush!; }
    }

    /// <summary>Classic 6-stripe horizontal pinstripe pattern for active System 7 title bars.</summary>
    public IBrush System7TitlePinstripeBrush
    {
        get { EnsureBrushCache(); return _cachedPinstripeBrush!; }
    }

    #endregion System 7 Tokens

    #region Constructors

    public System7Theme()
    {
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
        if (_cachedBrushPolarity == EffectiveIsDark)
            return;

        _cachedBrushPolarity = EffectiveIsDark;
        _cachedDesktopBrush = BuildCheckerBrush(
            System7Paper,
            EffectiveIsDark ? Color.Parse("#333333") : Color.Parse("#000000"),
            tileSize: 2);
        _cachedScrollTrackBrush = BuildCheckerBrush(
            System7Paper,
            EffectiveIsDark ? Color.Parse("#666666") : Color.Parse("#000000"),
            tileSize: 2);
        _cachedPinstripeBrush = BuildPinstripeBrush(System7Paper, System7Ink);
    }

    private static DrawingBrush BuildCheckerBrush(Color light, Color dark, double tileSize)
    {
        var half = tileSize;
        var full = tileSize * 2;
        var lightBrush = new SolidColorBrush(light);
        var darkBrush = new SolidColorBrush(dark);

        var group = new DrawingGroup();
        group.Children.Add(new GeometryDrawing { Brush = lightBrush, Geometry = new RectangleGeometry(new Rect(0, 0, full, full)) });
        group.Children.Add(new GeometryDrawing { Brush = darkBrush, Geometry = new RectangleGeometry(new Rect(0, 0, half, half)) });
        group.Children.Add(new GeometryDrawing { Brush = darkBrush, Geometry = new RectangleGeometry(new Rect(half, half, half, half)) });

        return new DrawingBrush(group)
        {
            TileMode = TileMode.Tile,
            Stretch = Stretch.None,
            SourceRect = new RelativeRect(0, 0, full, full, RelativeUnit.Absolute),
            DestinationRect = new RelativeRect(0, 0, full, full, RelativeUnit.Absolute)
        };
    }

    private static DrawingBrush BuildPinstripeBrush(Color paper, Color ink)
    {
        var paperBrush = new SolidColorBrush(paper);
        var inkBrush = new SolidColorBrush(ink);

        var group = new DrawingGroup();
        group.Children.Add(new GeometryDrawing { Brush = paperBrush, Geometry = new RectangleGeometry(new Rect(0, 0, 8, 2)) });
        group.Children.Add(new GeometryDrawing { Brush = inkBrush, Geometry = new RectangleGeometry(new Rect(0, 0, 8, 1)) });

        return new DrawingBrush(group)
        {
            TileMode = TileMode.Tile,
            Stretch = Stretch.None,
            SourceRect = new RelativeRect(0, 0, 8, 2, RelativeUnit.Absolute),
            DestinationRect = new RelativeRect(0, 0, 8, 2, RelativeUnit.Absolute)
        };
    }

    #endregion Methods
}

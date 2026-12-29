using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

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

    private static unsafe IBrush BuildCheckerBrush(Color light, Color dark, int tileSize)
    {
        var half = tileSize;
        var full = tileSize * 2;
        var bmp = new WriteableBitmap(new PixelSize(full, full), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
        using (var fb = bmp.Lock())
        {
            var l = ToPremulBgra(light);
            var d = ToPremulBgra(dark);
            for (var y = 0; y < full; y++)
            {
                var row = (uint*)((byte*)fb.Address + y * fb.RowBytes);
                for (var x = 0; x < full; x++)
                    row[x] = ((x < half) == (y < half)) ? d : l;
            }
        }

        return new ImageBrush(bmp)
        {
            TileMode = TileMode.Tile,
            Stretch = Stretch.None,
            SourceRect = new RelativeRect(0, 0, full, full, RelativeUnit.Absolute),
            DestinationRect = new RelativeRect(0, 0, full, full, RelativeUnit.Absolute)
        };
    }

    private static unsafe IBrush BuildPinstripeBrush(Color paper, Color ink)
    {
        var bmp = new WriteableBitmap(new PixelSize(1, 2), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
        using (var fb = bmp.Lock())
        {
            var row0 = (uint*)fb.Address;
            var row1 = (uint*)((byte*)fb.Address + fb.RowBytes);
            row0[0] = ToPremulBgra(ink);
            row1[0] = ToPremulBgra(paper);
        }

        return new ImageBrush(bmp)
        {
            TileMode = TileMode.Tile,
            Stretch = Stretch.None,
            SourceRect = new RelativeRect(0, 0, 1, 2, RelativeUnit.Absolute),
            DestinationRect = new RelativeRect(0, 0, 1, 2, RelativeUnit.Absolute)
        };
    }

    private static uint ToPremulBgra(Color c)
    {
        var a = c.A;
        var r = (byte)(c.R * a / 255);
        var g = (byte)(c.G * a / 255);
        var b = (byte)(c.B * a / 255);
        return ((uint)a << 24) | ((uint)r << 16) | ((uint)g << 8) | b;
    }

    #endregion Methods
}

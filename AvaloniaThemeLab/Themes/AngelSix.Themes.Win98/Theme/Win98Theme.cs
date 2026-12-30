using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Media;
using Avalonia.Metadata;

[assembly: XmlnsDefinition("https://github.com/avaloniaui", "AngelSix.Themes.Win98")]

namespace AngelSix.Themes.Win98;

/// <summary>Pixel-authentic Windows 98 theme derived from <see cref="DefaultTheme"/> with 0px corners, 3D raised/sunken bevels, and classic system colors.</summary>
[Theme(FallbackHue = "Neutral")]
public partial class Win98Theme : DefaultTheme
{
    #region Theme Overrides

    public override Win98Icons Icons { get; } = new();

    public override bool AutoHideScrollBars => false;

    public override double Radius => 0;

    public override double ControlHeight => BaseSize * 0.72;

    public override double FontSize => BaseSize * 0.88;

    public override Thickness ButtonPadding => new(SpacingXl, SpacingMd);

    public override Thickness CardPadding => new(SpacingLg);

    public override double ActionHeight => ControlHeightSm;

    public override Color SurfaceDefault => Win98Face;

    public override Color SectionFill => Win98Face;

    public override Color CardFill => Win98Face;

    public override Color HeaderFill => Win98Face;

    public override Color PageRule => Win98Shadow;

    public override Color HeadingInk => Win98TitleActiveStart;

    public override Color TitleInk => EffectiveIsDark ? Color.Parse("#F0F0F0") : Color.Parse("#222222");

    public override Color BodyInk => EffectiveIsDark ? Color.Parse("#E4E4E4") : Color.Parse("#222222");

    public override Color BannerFill => Win98TitleActiveStart;

    public override Color BannerInk => Win98TitleInk;

    public override BoxShadows PanelShadow => Win98WindowBevel;

    public override BoxShadows HoverPanelShadow => Win98WindowBevel;

    #endregion Theme Overrides

    #region Win98 Palette Tokens

    /// <summary>Classic Windows 98 button face / window surface (#C0C0C0 light, #3A3A3F dark).</summary>
    [ThemeFallback(nameof(SurfaceDefault))]
    public Color Win98Face => EffectiveIsDark ? Color.Parse("#3A3A3F") : Color.Parse("#C0C0C0");

    /// <summary>Outer top-left bright bevel highlight (#FFFFFF light, #6A6A74 dark).</summary>
    [ThemeFallback(nameof(SurfaceDefault))]
    public Color Win98Highlight => EffectiveIsDark ? Color.Parse("#6A6A74") : Color.Parse("#FFFFFF");

    /// <summary>Inner top-left light bevel edge (#DFDFDF light, #505058 dark).</summary>
    [ThemeFallback(nameof(SurfaceDefault))]
    public Color Win98LightShadow => EffectiveIsDark ? Color.Parse("#505058") : Color.Parse("#DFDFDF");

    /// <summary>Inner bottom-right shadow bevel edge (#808080 light, #232328 dark).</summary>
    [ThemeFallback(nameof(PageRule))]
    public Color Win98Shadow => EffectiveIsDark ? Color.Parse("#232328") : Color.Parse("#808080");

    /// <summary>Outer bottom-right deep bevel shadow (#0A0A0A light, #0A0A0D dark).</summary>
    [ThemeFallback(nameof(AccentNeutral))]
    public Color Win98DarkShadow => EffectiveIsDark ? Color.Parse("#0A0A0D") : Color.Parse("#0A0A0A");

    /// <summary>White input/list/tree field fill (#FFFFFF light, #1A1A1F dark).</summary>
    [ThemeFallback(nameof(SurfaceDefault))]
    public Color Win98FieldFill => EffectiveIsDark ? Color.Parse("#1A1A1F") : Color.Parse("#FFFFFF");

    /// <summary>Classic Windows 98 teal desktop backdrop (#008080 light, #093535 dark).</summary>
    [ThemeFallback(nameof(SectionFill))]
    public Color Win98Desktop => EffectiveIsDark ? Color.Parse("#093535") : Color.Parse("#008080");

    /// <summary>Active window titlebar gradient start (#000080 navy).</summary>
    [ThemeFallback(nameof(AccentPrimary))]
    public Color Win98TitleActiveStart => EffectiveIsDark ? Color.Parse("#0A246A") : Color.Parse("#000080");

    /// <summary>Active window titlebar gradient end (#1084D0 sky blue).</summary>
    [ThemeFallback(nameof(AccentInfo))]
    public Color Win98TitleActiveEnd => EffectiveIsDark ? Color.Parse("#1E5B94") : Color.Parse("#1084D0");

    /// <summary>Inactive window titlebar gradient start (#808080).</summary>
    [ThemeFallback(nameof(PageRule))]
    public Color Win98TitleInactiveStart => EffectiveIsDark ? Color.Parse("#3D3D44") : Color.Parse("#808080");

    /// <summary>Inactive window titlebar gradient end (#B5B5B5).</summary>
    [ThemeFallback(nameof(PageRule))]
    public Color Win98TitleInactiveEnd => EffectiveIsDark ? Color.Parse("#595962") : Color.Parse("#B5B5B5");

    /// <summary>Active titlebar caption ink (#FFFFFF).</summary>
    [ThemeFallback(nameof(BannerInk))]
    public Color Win98TitleInk => Color.Parse("#FFFFFF");

    /// <summary>Inactive titlebar caption ink (#DFDFDF).</summary>
    [ThemeFallback(nameof(BannerInk))]
    public Color Win98TitleInactiveInk => Color.Parse("#DFDFDF");

    /// <summary>Selection highlight fill for menus, lists, combos, and trees (#000080 navy light, #0B5EA8 dark for >=6.5:1 contrast with white ink).</summary>
    [ThemeFallback(nameof(AccentPrimary))]
    public Color Win98SelectionFill => EffectiveIsDark ? Color.Parse("#0B5EA8") : Color.Parse("#000080");

    /// <summary>Selection highlight foreground ink (#FFFFFF).</summary>
    [ThemeFallback(nameof(BannerInk))]
    public Color Win98SelectionInk => Color.Parse("#FFFFFF");

    /// <summary>Disabled text ink (#808080 light, #7C7C86 dark).</summary>
    [ThemeFallback(nameof(PageRule))]
    public Color Win98DisabledInk => EffectiveIsDark ? Color.Parse("#7C7C86") : Color.Parse("#808080");

    /// <summary>Crisp focus rectangle stroke color (#000000 light, #FFFFFF dark).</summary>
    [ThemeFallback(nameof(AccentFocus))]
    public Color Win98FocusInk => EffectiveIsDark ? Color.Parse("#FFFFFF") : Color.Parse("#000000");

    /// <summary>Classic Minesweeper LED counter background (#000000).</summary>
    [ThemeFallback(nameof(TitleInk))]
    public Color Win98LedBackground => Color.Parse("#000000");

    /// <summary>Classic Minesweeper 7-segment red LED foreground (#FF0000).</summary>
    [ThemeFallback(nameof(AccentDestructive))]
    public Color Win98LedForeground => Color.Parse("#FF0000");

    /// <summary>Classic monospace font family for Minesweeper LED counters.</summary>
    public FontFamily Win98LedFontFamily => CodeFont;

    #endregion Win98 Palette Tokens

    #region Constructors

    public Win98Theme()
    {
        // Theme Exception: FontFamily: Proprietary Windows 98 system font fallback chain cannot be bundled in an MIT package.
        FontFamily = new FontFamily("Microsoft Sans Serif, MS Sans Serif, Tahoma, Geneva, Arial, $Default");
        Win98ProgressQuantizer.Register();
        AccentSurface = Color.Parse("#C0C0C0");
        AccentSurfaceDarkSeed = Color.Parse("#2B2B30");
        AccentNeutral = Color.Parse("#222222");
        AccentNeutralDarkSeed = Color.Parse("#E6E6E6");
        AccentPrimary = Color.Parse("#000080");
        AccentInfo = Color.Parse("#1084D0");
        AccentSuccess = Color.Parse("#008000");
        AccentWarning = Color.Parse("#808000");
        AccentError = Color.Parse("#800000");
        AccentDestructive = Color.Parse("#C00000");
        AccentFavourite = Color.Parse("#FFCC00");
        AccentSubtle = Color.Parse("#800080");
        AccentFocus = Color.Parse("#000000");
        Animation = 0;
        HoverScale = 1.0;
        PressedScale = 1.0;
        WebRenderStyle = false;
    }

    #endregion Constructors
}

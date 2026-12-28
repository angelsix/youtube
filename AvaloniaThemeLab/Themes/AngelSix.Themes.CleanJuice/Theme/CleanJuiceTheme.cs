using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Media;

namespace AngelSix.Themes.CleanJuice;

/// <summary>A cyber-energy hardware-tech theme inspired by RetroSix CleanJuice, pairing deep navy surfaces, electric cyan, emerald, fast-charge pink, and Ultra amber accents with glowing controls and crisp geometry.</summary>
[Theme(FallbackHue = "Neutral")]
public partial class CleanJuiceTheme : DefaultTheme
{
    #region Theme Overrides

    public override CleanJuiceIcons Icons { get; } = new();

    public override bool AutoHideScrollBars => true;

    public override double PlaceholderOpacity => 0.68;

    public override FontFamily HeadingFontFamily => new("Avenir Next, Orbitron, Space Grotesk, Segoe UI Variable Display, $Default");

    public override Color SectionFill => EffectiveIsDark ? TintDark(Color.Parse("#0F1524"), 0.10) : SaturationRamp.Mix(Color.Parse("#EBF1F7"), ActiveAccentSeed(), 0.05);

    public override Color CardFill => EffectiveIsDark ? TintDark(Color.Parse("#131A2C"), 0.12) : SaturationRamp.Mix(Color.Parse("#FFFFFF"), ActiveAccentSeed(), 0.03);

    public override Color HeaderFill => EffectiveIsDark ? TintDark(Color.Parse("#0D1220"), 0.10) : Color.Parse("#F4F7FB");

    public override Color PageRule => EffectiveIsDark ? TintDark(Color.Parse("#26324B"), 0.24) : SaturationRamp.Mix(Color.Parse("#CFD9E6"), ActiveAccentSeed(), 0.14);

    public override Color HeadingInk => ActiveAccentSeed();

    public override Color TitleInk => EffectiveIsDark ? Color.Parse("#F1F5FA") : Color.Parse("#0E1726");

    public override Color BodyInk => EffectiveIsDark ? Color.Parse("#9FB1C9") : Color.Parse("#334155");

    public override Color BannerFill => EffectiveIsDark ? TintDark(Color.Parse("#0E1422"), 0.08) : Color.Parse("#0C101B");

    public override Color BannerInk => Color.Parse("#F1F5FA");

    public override double Radius => BaseSize * 1.1;

    public override double ActionHeight => (ControlHeightMd + ControlHeightLg) / 2;

    public override Thickness ButtonPadding => new(SpacingXxl + SpacingSm, SpacingLg);

    public override BoxShadows PanelShadow => EnergyGlowShadow(false);

    public override BoxShadows HoverPanelShadow => EnergyGlowShadow(true);

    public override IllustrationPalette Illustration =>
        new(new(ActiveAccentSeed()), new(AccentSuccess), TitleInk, CardFill, EffectiveIsDark);

    #endregion Theme Overrides

    #region Constructors

    public CleanJuiceTheme()
    {
        FontFamily = new FontFamily("Avenir Next, Space Grotesk, SF Pro Display, Segoe UI, $Default");
        // Deep cyber-navy dark canvas and crisp cool lab-white light canvas matching cleanjuice.retrosix.co.uk.
        AccentSurface = Color.Parse("#F2F6FA");
        AccentSurfaceDarkSeed = Color.Parse("#0C101B");
        AccentNeutral = Color.Parse("#1E293B");
        AccentNeutralDarkSeed = Color.Parse("#D6E1F0");
        // CleanJuice signature hues: electric cyan (Primary), nominal emerald (Success), Ultra gold (Warning/Favourite), fast-charge pink (Destructive), fault crimson (Error), telemetry blue (Info), cyber violet (Subtle).
        AccentPrimary = Color.Parse("#17D8D6");
        AccentSuccess = Color.Parse("#2BD97C");
        AccentWarning = Color.Parse("#F0BE2E");
        AccentFavourite = Color.Parse("#F0BE2E");
        AccentDestructive = Color.Parse("#F25287");
        AccentError = Color.Parse("#EA4650");
        AccentInfo = Color.Parse("#4A98F8");
        AccentSubtle = Color.Parse("#A978F2");
        AccentFocus = Color.Parse("#22E5E0");
        Animation = 160;
        HoverScale = 1.025;

        // Re-tint cards, rules, shadows, heading ink, and backdrop palette whenever DefaultAccent changes.
        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(DefaultAccent))
            {
                OnPropertyChanged(nameof(CardFill));
                OnPropertyChanged(nameof(SectionFill));
                OnPropertyChanged(nameof(HeaderFill));
                OnPropertyChanged(nameof(PageRule));
                OnPropertyChanged(nameof(HeadingInk));
                OnPropertyChanged(nameof(PanelShadow));
                OnPropertyChanged(nameof(HoverPanelShadow));
                OnPropertyChanged(nameof(Illustration));
            }
        };
    }

    #endregion Constructors

    #region Methods

    private Color TintDark(Color neutral, double amount) => SaturationRamp.Mix(neutral, ActiveAccentSeed(), amount);

    private BoxShadows EnergyGlowShadow(bool hovered)
    {
        var accent = ActiveAccentSeed();
        var glowAlpha = EffectiveIsDark
            ? (hovered ? (byte)72 : (byte)42)
            : (hovered ? (byte)40 : (byte)20);
        return new BoxShadows(new BoxShadow
        {
            OffsetY = hovered ? SpacingMd : SpacingSm,
            Blur = hovered ? SpacingXxl * 1.75 : SpacingXxl * 1.15,
            Spread = -SpacingSm,
            Color = Color.FromArgb(glowAlpha, accent.R, accent.G, accent.B)
        });
    }

    private Color ActiveAccentSeed() => DefaultAccent switch
    {
        AccentKind.Primary => AccentPrimary,
        AccentKind.Success => AccentSuccess,
        AccentKind.Warning => AccentWarning,
        AccentKind.Favourite => AccentFavourite,
        AccentKind.Error => AccentError,
        AccentKind.Info => AccentInfo,
        AccentKind.Destructive => AccentDestructive,
        AccentKind.Subtle => AccentSubtle,
        AccentKind.Neutral => AccentNeutral,
        AccentKind.Surface => EffectiveIsDark ? AccentSurfaceDarkSeed : AccentSurface,
        _ => AccentPrimary
    };

    #endregion Methods
}

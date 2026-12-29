using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Media;

namespace AngelSix.Themes.CleanJuice;

/// <summary>A cyber-energy hardware-tech theme matching RetroSix CleanJuice (cleanjuice.retrosix.co.uk), pairing obsidian-navy surfaces, electric cyan, emerald, fast-charge hot pink, and Ultra gold accents with glowing controls and crisp geometry.</summary>
[Theme(FallbackHue = "Neutral")]
public partial class CleanJuiceTheme : DefaultTheme
{
    #region Theme Overrides

    public override CleanJuiceIcons Icons { get; } = new();

    public override bool AutoHideScrollBars => true;

    public override double PlaceholderOpacity => 0.68;

    public override FontFamily HeadingFontFamily => new("Avenir Next, Orbitron, Eurostile, Space Grotesk, Segoe UI Variable Display, $Default");

    // Exact cleanjuice.retrosix.co.uk dark obsidian-navy surface hierarchy:
    // canvas #04080F, header/sidebar #03060B, card #080F17, elevated section #0E151F, crisp slate rule #212A35.
    public override Color SectionFill => EffectiveIsDark ? TintSubtle(Color.Parse("#0E151F"), 0.03) : SaturationRamp.Mix(Color.Parse("#EBF0F6"), ActiveAccentSeed(), 0.04);

    public override Color CardFill => EffectiveIsDark ? TintSubtle(Color.Parse("#080F17"), 0.025) : SaturationRamp.Mix(Color.Parse("#FFFFFF"), ActiveAccentSeed(), 0.02);

    public override Color HeaderFill => EffectiveIsDark ? TintSubtle(Color.Parse("#03060B"), 0.02) : Color.Parse("#F5F8FC");

    public override Color PageRule => EffectiveIsDark ? TintSubtle(Color.Parse("#212A35"), 0.08) : SaturationRamp.Mix(Color.Parse("#CBD5E1"), ActiveAccentSeed(), 0.12);

    public override Color HeadingInk => ActiveAccentSeed();

    public override Color TitleInk => EffectiveIsDark ? Color.Parse("#ECF3F8") : Color.Parse("#0B1220");

    public override Color BodyInk => EffectiveIsDark ? Color.Parse("#8D9AA8") : Color.Parse("#475569");

    public override Color BannerFill => EffectiveIsDark ? Color.Parse("#060B12") : Color.Parse("#04080F");

    public override Color BannerInk => Color.Parse("#ECF3F8");

    public override double Radius => BaseSize * 1.05;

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
        // Exact cleanjuice-bridge oklch-derived sRGB tokens: obsidian-navy dark canvas (#04080F) and clean lab-white light canvas (#F4F7FB).
        AccentSurface = Color.Parse("#F4F7FB");
        AccentSurfaceDarkSeed = Color.Parse("#04080F");
        AccentNeutral = Color.Parse("#1E293B");
        AccentNeutralDarkSeed = Color.Parse("#D8E2EE");
        // CleanJuice signature hues from cleanjuice-bridge/src/styles.css:
        // electric cyan (#22E7E2), emerald ok (#47E684), Ultra amber (#FDCA3A), fast-charge hot pink (#FF6FB1),
        // fault crimson (#FB4165), telemetry info blue (#59AAF8), cyber violet (#B296FF).
        AccentPrimary = Color.Parse("#22E7E2");
        AccentSuccess = Color.Parse("#47E684");
        AccentWarning = Color.Parse("#FDCA3A");
        AccentFavourite = Color.Parse("#FDCA3A");
        AccentDestructive = Color.Parse("#FF6FB1");
        AccentError = Color.Parse("#FB4165");
        AccentInfo = Color.Parse("#59AAF8");
        AccentSubtle = Color.Parse("#B296FF");
        AccentFocus = Color.Parse("#22E7E2");
        Animation = 160;
        HoverScale = 1.02;

        // Re-tint subtle rules, shadows, heading ink, and backdrop palette whenever DefaultAccent changes.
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

    private Color TintSubtle(Color neutral, double amount) => SaturationRamp.Mix(neutral, ActiveAccentSeed(), amount);

    private BoxShadows EnergyGlowShadow(bool hovered)
    {
        var accent = ActiveAccentSeed();
        var glowAlpha = EffectiveIsDark
            ? (hovered ? (byte)64 : (byte)32)
            : (hovered ? (byte)34 : (byte)16);
        return new BoxShadows(new BoxShadow
        {
            OffsetY = hovered ? SpacingMd : SpacingSm,
            Blur = hovered ? SpacingXxl * 1.9 : SpacingXxl * 1.25,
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

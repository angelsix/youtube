using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;
using Avalonia.Media;

namespace AngelSix.Themes.Prism;

/// <summary>An obsidian-slate, indigo, and cyan theme derived purely from <see cref="DefaultTheme"/> seeds with zero extra tokens.</summary>
[Theme(FallbackHue = "Neutral")]
public partial class PrismTheme : DefaultTheme
{
    #region Theme Overrides

    public override bool AutoHideScrollBars => true;

    public override Color SectionFill => EffectiveIsDark ? TintDark(Color.Parse("#14161D"), 0.05) : Color.Parse("#ECEFF6");

    public override Color CardFill => EffectiveIsDark ? TintDark(Color.Parse("#181B22"), 0.07) : SaturationRamp.Mix(Color.Parse("#FFFFFF"), ActiveAccentSeed(), 0.025);

    public override Color HeaderFill => EffectiveIsDark ? TintDark(Color.Parse("#14161D"), 0.05) : Color.Parse("#F7F9FC");

    public override Color PageRule => EffectiveIsDark ? TintDark(Color.Parse("#2A2E39"), 0.14) : SaturationRamp.Mix(Color.Parse("#DDE3EE"), ActiveAccentSeed(), 0.10);

    public override Color HeadingInk => ActiveAccentSeed();

    public override Color TitleInk => EffectiveIsDark ? Color.Parse("#F1F5F9") : Color.Parse("#111827");

    public override Color BodyInk => EffectiveIsDark ? Color.Parse("#CBD5E1") : Color.Parse("#374151");

    public override Color BannerFill => EffectiveIsDark ? TintDark(Color.Parse("#181B22"), 0.07) : Color.Parse("#111827");

    public override Color BannerInk => Color.Parse("#F8FAFC");

    // Concentric radius ladder: RadiusMd (12) outer surfaces, RadiusSm (6) inner controls.
    public override double Radius => BaseSize;

    public override IllustrationPalette Illustration =>
        new(new(ActiveAccentSeed()), new(AccentInfo), TitleInk, CardFill, EffectiveIsDark);

    #endregion Theme Overrides

    #region Constructors

    public PrismTheme()
    {
        // Neutral obsidian-charcoal dark seed so cards and dropdowns never go pure black or clash with the active accent.
        AccentSurface = Color.Parse("#F4F6FA");
        AccentSurfaceDarkSeed = Color.Parse("#13151B");
        AccentNeutral = Color.Parse("#1F2430");
        AccentNeutralDarkSeed = Color.Parse("#D8DEE9");
        AccentPrimary = Color.Parse("#5B6CF6");
        AccentInfo = Color.Parse("#0EA5E9");
        AccentSuccess = Color.Parse("#10B981");
        AccentWarning = Color.Parse("#F59E0B");
        AccentError = Color.Parse("#F43F5E");
        AccentDestructive = Color.Parse("#EC4899");
        AccentSubtle = Color.Parse("#8B5CF6");
        AccentFocus = Color.Parse("#38BDF8");
        Animation = 150;

        // Re-tint cards, rules, and heading ink whenever DefaultAccent changes.
        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(DefaultAccent))
            {
                OnPropertyChanged(nameof(CardFill));
                OnPropertyChanged(nameof(SectionFill));
                OnPropertyChanged(nameof(HeaderFill));
                OnPropertyChanged(nameof(PageRule));
                OnPropertyChanged(nameof(HeadingInk));
                OnPropertyChanged(nameof(Illustration));
            }
        };
    }

    #endregion Constructors

    #region Methods

    private Color TintDark(Color neutral, double amount) => SaturationRamp.Mix(neutral, ActiveAccentSeed(), amount);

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
        _ => AccentPrimary
    };

    #endregion Methods
}

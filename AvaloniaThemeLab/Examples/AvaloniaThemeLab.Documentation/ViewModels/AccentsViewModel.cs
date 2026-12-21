using System.Collections.Generic;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class AccentsViewModel : PageViewModel
{
    #region Properties

    public override string PageId => "accents";
    public override string Eyebrow => "ACCENTS";
    public override string Title => "One colour key per meaning.";
    public override string Summary => "Accents are where the theme engine started. Pick a small set of named base colours for the meanings every interface needs, and let the engine build colour ramps, stage roles, saturation steps, light and dark shifts, and whole themes from those keys.";

    public IReadOnlyList<AccentSwatchItem> Swatches { get; } =
    [
        new("Neutral", "Fallback controls", AccentKind.Neutral),
        new("Primary", "Main action", AccentKind.Primary),
        new("Success", "Confirmation", AccentKind.Success),
        new("Warning", "Caution", AccentKind.Warning),
        new("Favourite", "Highlight", AccentKind.Favourite),
        new("Error", "Validation", AccentKind.Error),
        new("Info", "Notes & tips", AccentKind.Info),
        new("Destructive", "Delete actions", AccentKind.Destructive),
        new("Subtle", "Quiet tint", AccentKind.Subtle),
        new("Surface", "App canvas", AccentKind.Surface)
    ];

    public IReadOnlyList<AccentKind> SelectableAccents { get; } =
    [
        AccentKind.Primary, AccentKind.Success, AccentKind.Warning,
        AccentKind.Favourite, AccentKind.Error, AccentKind.Info,
        AccentKind.Destructive, AccentKind.Subtle, AccentKind.Neutral
    ];

    public IReadOnlyList<KeyValueRow> DerivedLayers { get; } =
    [
        new("Colour ramps", "[ColorRamp] expands each seed into twenty stages, Light1 to Light10 towards the canvas and Dark1 to Dark10 towards the ink. HueAware = true keeps stage N at the same perceived lightness across every hue."),
        new("Light and dark shifts", "Flipping IsDark (or scoping a subtree with ThemeRegion.IsDark) mirrors every accent ramp automatically. DarkSeed lets a hue such as AccentNeutral or AccentSurface re-centre on a separate dark colour."),
        new("Stage defaults", "[StageDefault] roles (BackgroundDefault, HoverBackgroundDefault, TextDefault, BorderDefault, AccentInkDefault, SolidFillDefault, OnSolidFillInkDefault) pick a stage of whatever accent a control carries."),
        new("Saturation ramps & mixes", "SaturationRamp builds ten steps either side of a seed (-10 to +10) at constant hue and lightness, and SaturationRamp.Mix blends accent seeds with surfaces or ink for illustrations and paper washes."),
        new("Whole themes", "Subclassing DefaultTheme and assigning new accent seeds (as PencilTheme does) re-skins the entire app without copying a single control template.")
    ];

    public string XamlUsageCode => """
        <!-- Compact XAML (use theme:Accent.Kind in standard XAML) -->
        <Button Accent.Kind="Warning" Content="Review" />

        <!-- Inherits to every child control -->
        <StackPanel Orientation="Horizontal" Spacing="@Size.SpacingMd" Accent.Kind="Success">
            <Button Content="Save" />
            <CheckBox Content="Keep open" IsChecked="True" />
        </StackPanel>

        <!-- Bound per item in a DataTemplate -->
        <Button Content="$Action" Accent.Kind="$Accent" />
        """;

    public string CSharpUsageCode => """
        // Adding a custom accent on a derived theme (generates BrandAccent.Kind="Brand")
        [Theme(FallbackHue = "Neutral")]
        public partial class BrandTheme : DefaultTheme
        {
            [AccentHue, ColorRamp(HueAware = true)]
            [Observable] public virtual partial Color AccentBrand { get; set; } = Color.Parse("#7C4DFF");
        }

        // Deriving muted or punchier tints from any accent seed
        var ramp = new SaturationRamp(AccentPrimary);
        var muted = ramp[-3];
        var blended = SaturationRamp.Mix(AccentPrimary, AccentSurface, 0.25);
        """;

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial AccentKind PreviewAccent { get; set; } = AccentKind.Primary;

    #endregion Observable Properties

    #region Commands

    public IRelayCommand<AccentKind> SelectPreviewAccentCommand => Command<AccentKind>(accent => PreviewAccent = accent);

    #endregion Commands
}

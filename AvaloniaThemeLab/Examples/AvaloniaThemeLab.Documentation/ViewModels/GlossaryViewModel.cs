using System;
using System.Collections.Generic;
using System.Linq;
using AngelSix.Mvvm;
using AvaloniaThemeLab.Documentation.Models;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class GlossaryViewModel : PageViewModel
{
    #region Fields

    private readonly IReadOnlyList<GlossaryTerm> _allEntries;

    #endregion Fields

    #region Properties

    public override string PageId => "glossary";
    public override string Eyebrow => "GLOSSARY";
    public override string Title => "Everything you can use.";
    public override string Summary => "Search by name or filter by kind across core classes, attributes, XAML extensions, MVVM helpers, and build features.";

    public IReadOnlyList<string> Kinds { get; } = ["All", "Core", "Attribute", "XAML", "MVVM", "Build"];

    public IReadOnlyList<GlossaryTerm> FilteredEntries => _allEntries
        .Where(entry =>
            (SelectedKind == "All" || string.Equals(entry.Kind, SelectedKind, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrWhiteSpace(SearchQuery) ||
             entry.Term.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
             entry.ShortDescription.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
             entry.Details.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase)))
        .ToList();

    public bool HasResults => FilteredEntries.Count > 0;

    #endregion Properties

    #region Observable Properties

    [Observable, NotifyPropertyChangedFor(nameof(FilteredEntries)), NotifyPropertyChangedFor(nameof(HasResults))]
    public partial string SearchQuery { get; set; } = "";

    [Observable, NotifyPropertyChangedFor(nameof(FilteredEntries)), NotifyPropertyChangedFor(nameof(HasResults))]
    public partial string SelectedKind { get; set; } = "All";

    #endregion Observable Properties

    #region Commands

    public IRelayCommand<string?> SelectKindCommand => Command<string?>(kind =>
    {
        if (!string.IsNullOrWhiteSpace(kind))
            SelectedKind = kind;
    });

    #endregion Commands

    #region Constructors

    public GlossaryViewModel()
    {
        _allEntries =
        [
            new("ThemeBase", "Core", "The base class of every theme.", "An Avalonia Styles that loads its project's control and styles files, registers itself, and owns IsDark, BaseSize, Icons, and ResetToDefaults().", "[Theme(FallbackHue = \"Neutral\")]\npublic partial class MyTheme : ThemeBase { }"),
            new("Current", "Core", "The app's single active instance of a theme.", "Generated automatically on every [Theme] class so DI registration takes one line.", "services.AddSingleton(MyTheme.Current);"),
            new("BaseSize", "Core", "The one number every size ladder grows from.", "Owned by ThemeBase (default 1). Ladders and {size:Scaled} multiply it live.", "theme.BaseSize = 1.25;"),
            new("IsDark / IsLight", "Core", "Switches the app between dark and light palettes.", "Exposed on ThemeBase and as {theme:IsDark} / {theme:IsLight} in XAML. Every ramp mirrors automatically."),
            new("DefaultTheme.Accents", "Core", "Built-in accent list and live DefaultAccent.", "Bind swatch pickers straight to Theme.Accents and Theme.DefaultAccent with zero hand-rolled palettes."),
            new("SaturationRamp", "Core", "Ten saturation steps either side of an accent seed.", "Computes muted or stronger colours at constant hue and lightness, plus SaturationRamp.Mix for surface blending.", "var muted = new SaturationRamp(AccentPrimary)[-3];"),
            new("[AccentHue]", "Attribute", "Marks a colour ramp as a hue controls can wear.", "AccentPrimary generates AccentKind.Primary and resolves through Accent.Kind.", "[AccentHue, ColorRamp(HueAware = true)]\n[Observable] public virtual partial Color AccentPrimary { get; set; }"),
            new("[ColorRamp]", "Attribute", "Expands one seed colour into twenty stages.", "Supports HueAware, DarkSeed (fixed hex or observable property name), OverlayLevels, Stages, and InvertRamp."),
            new("[StageDefault]", "Attribute", "Names a recurring stage role for any hue.", "Supports PinHue, BrightStage, ContrastStage / AlternateStage, and FocusColor / FocusSwitch.", "[StageDefault] protected internal virtual Stage BorderDefault => Stage.Light1;"),
            new("[Styled]", "Attribute", "Generates an Avalonia StyledProperty from a partial property.", "Supports Default, AffectsRender, AffectsMeasure, AffectsArrange, Inherits, and On*Changed hooks.", "[Styled(Default = \"\")]\npublic partial string Title { get; set; }"),
            new("[Attached<THost>]", "Attribute", "Source-generates an Avalonia AttachedProperty.", "Writes RegisterAttached, Get*, Set*, and wires On*Changed automatically.", "[Attached<Control>(Inherits = true)]\npublic static readonly AttachedProperty<bool?> IsDarkProperty;"),
            new("[ThemeFallback]", "Attribute", "Maps a custom theme token to a base token.", "Compile-time checked (ASTE050-052) so switching back to DefaultTheme never leaves a control blank."),
            new("Accent.Kind", "XAML", "Picks a control's accent hue. Inherits.", "Set on any control or parent panel in Compact XAML (or theme:Accent.Kind in standard XAML).", "<Button Accent.Kind=\"Success\" Content=\"Save\" />"),
            new("ThemeRegion.IsDark / Scale", "XAML", "Overrides palette or size scale for a subtree.", "Draws a banner or preview card in dark mode or a different scale from the same theme instance.", "<Border ThemeRegion.IsDark=\"True\" ThemeRegion.Scale=\"1.2\" />"),
            new("@Color.AccentBrush(Stage)", "XAML", "Resolves a stage of whatever hue the control wears.", "Allows one control skin to serve Neutral, Primary, Warning, Error, and custom brand hues.", "<Border Background=\"@Color.AccentBrush(Light8)\" />"),
            new("ui:GuideCard / ui:Callout", "XAML", "Reusable documentation and layout widgets in Default.", "Shipped in AngelSix.Themes.Default alongside Card, HeadingBlock, CodePreview, AccentSwatchGrid, and KeyValueTable."),
            new("ViewModelBase", "MVVM", "Built-in ObservableObject base class from AngelSix.Mvvm.", "Pairs with [Observable], [Property], and inline => Command(...) / => AsyncCommand(...) helpers."),
            new("aaui", "Build", "Generates editor live templates from your widgets.", "Writes Rider .DotSettings, VS Code snippets, and Visual Studio templates automatically on local builds.")
        ];
    }

    #endregion Constructors
}

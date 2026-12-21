using System;
using System.Collections.Generic;
using System.Linq;
using AngelSix.Mvvm;
using AvaloniaThemeLab.Documentation.Models;
using AvaloniaThemeLab.Documentation.Services;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class GlossaryViewModel : PageViewModel
{
    #region Fields

    private readonly INavigationService _navigation;
    private readonly IReadOnlyList<GlossaryTerm> _allEntries;

    #endregion Fields

    #region Properties

    public override string PageId => "glossary";
    public override string Eyebrow => "REFERENCE";
    public override string Title => "Theme glossary";
    public override string Summary => "Find a control, token or attribute. Select a result to try it and see the source.";
    public ExamplesViewModel Examples { get; }
    public IReadOnlyList<string> Kinds { get; }
    public bool HasResults => FilteredEntries.Count != 0;
    public string MatchCount => $"{FilteredEntries.Count} of {_allEntries.Count} entries";
    public string[] Suggestions { get; } = ["ColorRamp", "Spacing", "Button", "ThemeRegion", "Card"];

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial string SearchQuery { get; set; } = "";

    [Observable]
    public partial string SelectedKind { get; set; } = "All";

    [Observable, NotifyPropertyChangedFor(nameof(HasResults), nameof(MatchCount))]
    public partial IReadOnlyList<GlossaryTerm> FilteredEntries { get; private set; } = [];

    [Observable]
    public partial GlossaryTerm? Selected { get; set; }

    #endregion Observable Properties

    #region Commands

    public IRelayCommand ClearCommand => Command(() => Search(""));
    public IRelayCommand<string?> SearchCommand => Command<string?>(term => Search(term ?? ""));
    public IRelayCommand OpenLessonCommand => Command(() =>
    {
        if (Selected?.Lesson is not { } lesson)
            return;
        Examples.Open(lesson);
        _navigation.Navigate("examples");
    });

    #endregion Commands

    #region Constructors

    public GlossaryViewModel(ExamplesViewModel examples, INavigationService navigation)
    {
        Examples = examples;
        _navigation = navigation;
        GlossaryTerm[] definitions =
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
            new("aaui", "Build", "Generates editor live templates from your widgets.", "Writes Rider .DotSettings, VS Code snippets, and Visual Studio templates automatically on local builds."),
            new("Spacing", "Sizes", "Distance between neighbours.", "Use SpacingLg for a small gap. Use SectionPadding at the page boundary and CardPadding around card content.", "<StackPanel Spacing=\"@Size.SpacingLg\" />"),
            new("Radius", "Sizes", "Round the corners of a surface.", "RadiusMd is a CornerRadius. RadiusMdDouble is the matching scalar for properties that take a number.", "<Border CornerRadius=\"@Size.RadiusMd\" />"),
            new("Thickness", "Sizes", "Width of a line or frame.", "ThicknessSm is a four-sided value. ThicknessSmDouble is the corresponding scalar for one edge.", "<Border BorderThickness=\"@Size.ThicknessSm\" />"),
            new("FontSize", "Sizes", "Type sizes for a consistent reading hierarchy.", "Choose FontSizeMd for body text and FontSizeXl for a subheading. Adjust FontSizeScale for the ladder.", "<TextBlock FontSize=\"@Size.FontSizeMd\" />"),
            new("IconSize", "Sizes", "The square size of a glyph.", "Choose the nearest stock step. The icon follows the surrounding foreground.", "<Icon Content=\"@Icons.Book\" Size=\"@Size.IconSizeMd\" />"),
            new("SurfaceWidth", "Sizes", "The preferred width of a panel.", "Use SurfaceWidthSm for a narrow pane and SurfaceWidthLg for a larger specimen.", "<Border MaxWidth=\"@Size.SurfaceWidthLg\" />"),
            new("ControlHeight", "Sizes", "A minimum height for a touch target.", "A minimum lets a taller font or validation message grow without clipping.", "<Button MinHeight=\"@Size.ControlHeightMd\" />"),
            new("SectionPadding", "Sizes", "Outer whitespace for a section.", "Apply SectionPadding once around the reading column. Use Spacing inside it.", "<Border Padding=\"@Size.SectionPadding\" />"),
            new("CardPadding", "Sizes", "The content inset of a card.", "The Card widget applies it automatically. Use it directly for a custom surface.", "<Border Padding=\"@Size.CardPadding\" />"),
            new("Scaled", "Sizes", "Multiply a theme value by a proportion.", "Scale a named step from the appropriate ladder so changing the ladder still updates the result.", "<TextBlock FontSize=\"Scaled(@Size.FontSizeLg, 1.5)\" />"),
            new("[SizeScale]", "Attribute", "Generate a ladder from a single property.", "Multipliers determine each step. Scalable adds a separate factor for the ladder.", "[SizeScale(Multipliers = [4, 8, 12], Scalable = true)]\npublic virtual double Gap => BaseSize;"),
            new("[Observable]", "MVVM", "Notify bindings when a property changes.", "Declare a partial property on a partial ViewModelBase type. The generator supplies storage and notifications.", "[Observable] public partial bool Enabled { get; set; }"),
            new("[Property]", "MVVM", "Expose a constructor dependency.", "Use a concrete dependency on the view model. Bind to the generated property instead of looking up a service in a view."),
            new("Command", "MVVM", "Expose a synchronous action to a button.", "Use a generic command for an item parameter. Keep the state on the model.", "public IRelayCommand ResetCommand => Command(() => Clicks = 0);"),
            new("AsyncCommand", "MVVM", "Run an asynchronous action from a binding.", "Return the operation from the delegate so completion and failures are observable.", "public IAsyncRelayCommand SaveCommand => AsyncCommand(SaveAsync);"),
            new("ThemeRegion", "XAML", "Override a palette or scale in a subtree.", "IsDark changes local colours. Scale multiplies the inherited scale. BaseSize sets an absolute local size.", "<Border ThemeRegion.IsDark=\"True\" />"),
            new("TemplateBinding", "XAML", "Read a property on the templated owner.", "Use Template inside a skin and Parent inside a widget. A local value can defeat a state setter.", "<Border Background=\"Template.Background\" />"),
            new("Preview.State", "XAML", "Show an interaction state in a design preview.", "Use a preview state when comparing hover or pressed appearance. Remove it from an interactive instance.", "<Button Preview.State=\"Hover\" Content=\"Preview\" />"),
            new("DefaultTheme", "Core", "The stock set of skins, roles and widgets.", "Load the theme once in Application.Styles. Override only the values your brand changes.", "public partial class BrandTheme : DefaultTheme { }"),
            new("PencilTheme", "Core", "The paper variation of DefaultTheme.", "Uses a warm surface, display type, specific shadows and accent seeds. Switch to Default to compare the same control tree."),
            new("HueAware", "Core", "Adjust ramp colours for perceived brightness.", "Enable this option on ColorRamp to keep corresponding stages of different hues visually comparable.", "[ColorRamp(HueAware = true)]"),
            new("AccentPrimary", "Core", "Seed for the main action.", "A seed is the base colour. Accent.Kind selects the semantic ramp a control reads.", "theme.AccentPrimary = Color.Parse(\"#4764BA\");"),
            new("BackgroundDefault", "Core", "A control’s resting surface role.", "The chosen stage depends on the current accent. HoverBackgroundDefault supplies the corresponding hover colour."),
            new("AnimationFastMs", "Core", "The fast transition duration.", "Use the generated TimeSpan for immediate feedback such as hover ink. AnimationNormalMs gives larger moves more time."),
            new("ResetToDefaults", "Core", "Restore the theme’s declared observable values.", "Reset the theme when leaving a temporary customisation session.", "theme.ResetToDefaults();"),
            new("[Theme]", "Attribute", "Generate theme accessors for a partial class.", "The fallback hue supplies a role when a skin has no explicit accent.", "[Theme(FallbackHue = \"Neutral\")]\npublic partial class BrandTheme : DefaultTheme { }"),
            new("[UiSnippet]", "Attribute", "Publish a widget insertion template.", "The editor inserts the sample markup at the caret after the project has been built.", "[UiSnippet(Template = \"<ui:Card />\")]")
        ];

        var terms = definitions.Select(term => term with { Lesson = RelatedLesson(term) }).ToList();
        foreach (var lesson in TourCatalogue.Lessons)
        {
            if (terms.Any(term => term.Term.Trim('[', ']') == lesson.Name))
                continue;
            terms.Add(new GlossaryTerm(lesson.Name, lesson.Section, lesson.Description, lesson.Exercise, lesson.Code) { Lesson = lesson });
        }

        _allEntries = terms.OrderBy(item => item.Term.TrimStart('['), StringComparer.OrdinalIgnoreCase).ToArray();
        Kinds = ["All", .. _allEntries.Select(item => item.Category).Distinct().OrderBy(kind => kind)];
        Filter();
    }

    #endregion Constructors

    #region Methods

    private static TourLesson RelatedLesson(GlossaryTerm item)
    {
        var topic = item.Term.Trim('[', ']') switch
        {
            "ThemeBase" or "DefaultTheme" or "PencilTheme" or "Theme" => "Custom themes",
            "IsDark / IsLight" or "ThemeRegion" or "ThemeRegion.IsDark / Scale" => "Palette and regions",
            "AccentHue" or "DefaultTheme.Accents" or "HueAware" or "AccentPrimary" or "@Color.AccentBrush(Stage)" => "ColorRamp",
            "BackgroundDefault" => "StageDefault",
            "Current" or "ResetToDefaults" => "ThemeContext",
            "BaseSize" or "SizeScale" => "Size ladders",
            "Attached<THost>" => "Attached properties",
            "Observable" or "Property" or "ViewModelBase" => "Observable properties",
            "Command" or "AsyncCommand" => "Commands and parameters",
            "Styled" => "Styled properties",
            "aaui" or "UiSnippet" => "Widgets and snippets",
            "ui:GuideCard / ui:Callout" => "GuideCard",
            "TemplateBinding" => "Skin and template",
            "Preview.State" or "AnimationFastMs" => "States and transitions",
            _ when item.Kind == "Sizes" => "Size ladders",
            var name => name
        };
        return TourCatalogue.Lessons.Single(lesson => lesson.Name == topic);
    }

    private void Search(string term)
    {
        SelectedKind = "All";
        SearchQuery = term;
    }

    partial void OnSearchQueryChanged(string value) => Filter();
    partial void OnSelectedKindChanged(string value) => Filter();

    private void Filter()
    {
        var query = (SearchQuery ?? "").Trim();
        var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        FilteredEntries = _allEntries
            .Where(item => (SelectedKind == "All" || item.Category == SelectedKind) && words.All(item.Matches))
            .OrderBy(item => item.Rank(query))
            .ToArray();
        Selected = FilteredEntries.FirstOrDefault();
    }

    #endregion Methods
}

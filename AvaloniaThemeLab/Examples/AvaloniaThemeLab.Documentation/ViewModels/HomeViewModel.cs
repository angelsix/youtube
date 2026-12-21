using System.Collections.Generic;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;
using AvaloniaThemeLab.Documentation.Models;
using AvaloniaThemeLab.Documentation.Services;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class HomeViewModel(INavigationService navigation) : PageViewModel
{
    #region Properties

    public override string PageId => "home";
    public override string Eyebrow => "ANGELSIX  /  AVALONIA THEME ENGINE";
    public override string Title => "A theme is one C# class.";
    public override string Summary => "The theme engine replaces Avalonia's resource-key theming with typed tokens, generated XAML extensions, and automatic file loading. Describe a theme once and the engine does the wiring.";

    public IReadOnlyList<GuideTopic> Topics { get; } =
    [
        new("accents", "Accents", "Base colour keys, 20-stage ramps, saturation steps, and light/dark shifts.", nameof(ThemeIconGallery.Palette), AccentKind.Warning),
        new("how", "How it works", "Auto-loading, tokens, ramps, ladders, regions, icons, MVVM, and bundled fonts.", nameof(ThemeIconGallery.Layers), AccentKind.Info),
        new("compact-xaml", "Compact XAML", "Write skins and widgets without boilerplate, with interactive side-by-side examples.", nameof(ThemeIconGallery.CodeMark), AccentKind.Success),
        new("snippets", "Styled properties & snippets", "Source-generated Avalonia properties and automatic aaui editor templates.", nameof(ThemeIconGallery.Sparkles), AccentKind.Subtle),
        new("examples", "Guided examples", "Six runnable apps in Examples/, plus the live Widget Library showcase.", nameof(ThemeIconGallery.DemoMark), AccentKind.Primary),
        new("knowledge", "Avalonia knowledge", "Style precedence, ControlTheme limits, and transition gotchas that bite in practice.", nameof(ThemeIconGallery.MedalMark), AccentKind.Destructive),
        new("glossary", "Glossary", "Searchable reference for every core class, attribute, XAML extension, and build switch.", nameof(ThemeIconGallery.Book), AccentKind.Info),
        new("changelog", "Changelog", "What changed in Theme Engine 3.2, 3.1 and 2.0, side by side in one place.", nameof(ThemeIconGallery.Star), AccentKind.Favourite)
    ];

    public IReadOnlyList<ComparisonRow> Comparisons { get; } =
    [
        new("Theme values", "Untyped string keys", "Typed C# properties with IntelliSense"),
        new("A typo", "Renders nothing at run time", "Fails the build immediately"),
        new("Control files", "Listed by hand, kept in step", "Discovered and loaded automatically"),
        new("Sizes", "Literals repeated everywhere", "One BaseSize with typed ladders"),
        new("Colours", "Every shade chosen by hand", "One seed generates 20 stages"),
        new("Accent colours", "A copy of each style per colour", "One style reads Accent.Kind"),
        new("Dark mode", "A second set of resources", "One IsDark switch mirrors every ramp")
    ];

    public IReadOnlyList<KeyValueRow> Packages { get; } =
    [
        new("AngelSix.ThemeEngine", "The engine: ThemeBase, attributes, source generators, Compact XAML expansion, and markup extensions.") { Language = "C#" },
        new("AngelSix.Themes.Default", "A complete theme for every Avalonia control plus reusable widgets and visual layers. Subclass DefaultTheme to customise.") { Language = "C#" },
        new("AngelSix.Themes.Pencil", "A derived theme with warm paper textures, Fraunces and DM Sans typography, and hand-drawn accents.") { Language = "C#" },
        new("AngelSix.Mvvm", "Source-generated MVVM: ViewModelBase, [Observable], [Property], inline Command(...), and DesignContext.") { Language = "C#" }
    ];

    public IReadOnlyList<IButtonChoice> HeroChoices { get; } =
    [
        new AccentChoice("Primary", AccentKind.Primary),
        new AccentChoice("Success", AccentKind.Success),
        new AccentChoice("Info", AccentKind.Info),
        new AccentChoice("Warning", AccentKind.Warning),
        new AccentChoice("Destructive", AccentKind.Destructive),
        new AccentChoice("Subtle", AccentKind.Subtle)
    ];

    #endregion Properties

    #region Commands

    public IRelayCommand<string?> OpenTopicCommand => Command<string?>(id =>
    {
        if (!string.IsNullOrWhiteSpace(id))
            navigation.Navigate(id);
    });

    public IRelayCommand OpenAccentsCommand => Command(() => navigation.Navigate("accents"));

    #endregion Commands
}

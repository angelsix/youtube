using System;
using System.Collections.Generic;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;
using AvaloniaThemeLab.Documentation.Models;
using AvaloniaThemeLab.Documentation.Services;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class MainViewModel : ViewModelBase
{
    #region Fields

    private readonly ThemeContext _context;
    private readonly PencilTheme _pencil;
    private readonly DefaultTheme _standard;
    private readonly Dictionary<string, PageViewModel> _pages;

    #endregion Fields

    #region Properties

    public IReadOnlyList<NavigationLink> GuideLinks { get; } =
    [
        new("how", "How it works"),
        new("compact-xaml", "Compact XAML"),
        new("snippets", "Styled properties & snippets"),
        new("knowledge", "Avalonia knowledge")
    ];

    public IReadOnlyList<NavigationLink> ReferenceLinks { get; } =
    [
        new("glossary", "Glossary"),
        new("changelog", "Changelog")
    ];

    public IReadOnlyList<NavigationLink> AllLinks { get; }
    public IReadOnlyList<PageViewModel> AllPages { get; }

    public string ThemeToggleLabel => ShowingDefault ? "Use Pencil" : "Use Default";
    public string ActiveThemeName => ShowingDefault ? "Default" : "Pencil";
    public string ScaleLabel => $"{Scale:P0}";

    public bool IsHomeActive => CurrentPage.PageId == "home";
    public bool IsAccentsActive => CurrentPage.PageId == "accents";
    public bool IsGuideActive => CurrentPage.PageId is "how" or "compact-xaml" or "snippets" or "knowledge";
    public bool IsExamplesActive => CurrentPage.PageId == "examples";
    public bool IsReferenceActive => CurrentPage.PageId is "glossary" or "changelog";

    public int ActiveNavIndex => CurrentPage.PageId switch
    {
        "home" => 0,
        "accents" => 1,
        "how" or "compact-xaml" or "snippets" or "knowledge" => 2,
        "examples" => 3,
        _ => 4
    };

    public ButtonRole HomeNavRole => IsHomeActive ? ButtonRole.Current : ButtonRole.Navigation;
    public ButtonRole AccentsNavRole => IsAccentsActive ? ButtonRole.Current : ButtonRole.Navigation;
    public ButtonRole GuideNavRole => IsGuideActive ? ButtonRole.Current : ButtonRole.Navigation;
    public ButtonRole ExamplesNavRole => IsExamplesActive ? ButtonRole.Current : ButtonRole.Navigation;
    public ButtonRole ReferenceNavRole => IsReferenceActive ? ButtonRole.Current : ButtonRole.Navigation;

    #endregion Properties

    #region Observable Properties

    [Observable]
    [NotifyPropertyChangedFor(nameof(ActiveNavIndex))]
    [NotifyPropertyChangedFor(nameof(IsHomeActive), nameof(HomeNavRole))]
    [NotifyPropertyChangedFor(nameof(IsAccentsActive), nameof(AccentsNavRole))]
    [NotifyPropertyChangedFor(nameof(IsGuideActive), nameof(GuideNavRole))]
    [NotifyPropertyChangedFor(nameof(IsExamplesActive), nameof(ExamplesNavRole))]
    [NotifyPropertyChangedFor(nameof(IsReferenceActive), nameof(ReferenceNavRole))]
    public partial PageViewModel CurrentPage { get; private set; }

    [Observable]
    public partial bool IsDrawerOpen { get; set; }

    [Observable, NotifyPropertyChangedFor(nameof(ThemeToggleLabel)), NotifyPropertyChangedFor(nameof(ActiveThemeName))]
    public partial bool ShowingDefault { get; private set; }

    [Observable, NotifyPropertyChangedFor(nameof(ScaleLabel))]
    public partial double Scale { get; private set; } = 1;

    #endregion Observable Properties

    #region Commands

    public IRelayCommand<string?> NavigateCommand => Command<string?>(id =>
    {
        if (string.IsNullOrWhiteSpace(id))
            return;

        if (_pages.TryGetValue(id, out var target))
        {
            CurrentPage = target;
            IsDrawerOpen = false;
        }
    });

    public IRelayCommand TogglePaletteCommand => Command(() =>
    {
        var active = (DefaultTheme)_context.Active;
        active.IsDark = !active.IsDark;
    });

    public IRelayCommand ToggleThemeCommand => Command(() =>
    {
        DefaultTheme next = ShowingDefault ? _pencil : _standard;
        next.IsDark = ((DefaultTheme)_context.Active).IsDark;
        next.BaseSize = Scale;
        _context.Active = next;
        ShowingDefault = !ShowingDefault;
    });

    public IRelayCommand GrowScaleCommand => Command(() => SetScale(Scale + 0.125));
    public IRelayCommand ShrinkScaleCommand => Command(() => SetScale(Scale - 0.125));
    public IRelayCommand ResetScaleCommand => Command(() => SetScale(1));

    #endregion Commands

    #region Constructors

    public MainViewModel(
        ThemeContext context,
        PencilTheme pencil,
        DefaultTheme standard,
        INavigationService navigation,
        HomeViewModel home,
        AccentsViewModel accents,
        HowItWorksViewModel howItWorks,
        CompactXamlViewModel compactXaml,
        SnippetsViewModel snippets,
        ExamplesViewModel examples,
        KnowledgeViewModel knowledge,
        GlossaryViewModel glossary,
        ChangelogViewModel changelog)
    {
        _context = context;
        _pencil = pencil;
        _standard = standard;

        AllLinks =
        [
            new("home", "Overview"),
            new("accents", "Accents"),
            .. GuideLinks,
            new("examples", "Examples"),
            .. ReferenceLinks
        ];

        _pages = new Dictionary<string, PageViewModel>(StringComparer.OrdinalIgnoreCase)
        {
            [home.PageId] = home,
            [accents.PageId] = accents,
            [howItWorks.PageId] = howItWorks,
            [compactXaml.PageId] = compactXaml,
            [snippets.PageId] = snippets,
            [examples.PageId] = examples,
            [knowledge.PageId] = knowledge,
            [glossary.PageId] = glossary,
            [changelog.PageId] = changelog
        };

        AllPages = [home, accents, howItWorks, compactXaml, snippets, examples, knowledge, glossary, changelog];

        CurrentPage = home;
        navigation.Navigated += id => NavigateCommand.Execute(id);
    }

    #endregion Constructors

    #region Methods

    private void SetScale(double value)
    {
        var active = (DefaultTheme)_context.Active;
        active.BaseSize = Math.Clamp(value, 0.75, 1.5);
        Scale = active.BaseSize;
    }

    #endregion Methods
}

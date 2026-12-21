using System;
using System.Collections.Generic;
using AngelSix.Mvvm;
using AngelSix.Themes.Default;
using AvaloniaThemeLab.Documentation.Models;
using AvaloniaThemeLab.Documentation.Services;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class MainViewModel : ViewModelBase
{
    #region Fields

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

    public ThemeSettingsViewModel Settings { get; }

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

    #endregion Commands

    #region Constructors

    public MainViewModel(
        ThemeSettingsViewModel settings,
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
        Settings = settings;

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
}

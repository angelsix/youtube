using System;
using System.Collections.Generic;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.Default.Dialogs;
using AngelSix.Themes.Win98;

namespace AvaloniaThemeLab.Win98Showcase.ViewModels;

/// <summary>Clickable hyperlink item rendered inside a built-in 1998 Internet Explorer page.</summary>
public sealed record WebLinkItem(string Label, string Url);

/// <summary>Built-in classic 1998 web page served by Internet Explorer 4/5.</summary>
public sealed record WebPageDocument(
    string Url,
    string PageTitle,
    string Heading,
    string Tagline,
    string Body,
    IReadOnlyList<string> Highlights,
    IReadOnlyList<WebLinkItem> Links);

/// <summary>Interactive classic Windows 98 Internet Explorer 4/5 browser with Back/Forward history, Address bar, built-in 1998 pages, and sunken status bar.</summary>
public sealed partial class InternetExplorerViewModel : Win98AppDialogViewModel
{
    #region Fields

    public const string HomeUrl = "http://home.angelsix.com";

    private readonly Dictionary<string, WebPageDocument> _pages;
    private readonly List<string> _history = [];
    private int _historyIndex = -1;

    #endregion Fields

    #region Properties

    public IReadOnlyList<string> QuickAddresses { get; } =
    [
        "http://home.angelsix.com",
        "http://98.css.local",
        "http://cleanjuice.retrosix.co.uk"
    ];

    public bool CanGoBack => _historyIndex > 0;

    public bool CanGoForward => _historyIndex >= 0 && _historyIndex < _history.Count - 1;

    public string PageHeading => CurrentPage.Heading;

    public string PageTagline => CurrentPage.Tagline;

    public string PageBody => CurrentPage.Body;

    public IReadOnlyList<string> PageHighlights => CurrentPage.Highlights;

    public IReadOnlyList<WebLinkItem> PageLinks => CurrentPage.Links;

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial string AddressText { get; set; } = HomeUrl;

    [Observable]
    public partial WebPageDocument CurrentPage { get; set; } = null!;

    [Observable]
    public partial string StatusText { get; set; } = "Done";

    [Observable]
    public partial string ZoneText { get; set; } = "Internet zone";

    #endregion Observable Properties

    #region Commands

    public ICommand BackCommand => Command(GoBack);

    public ICommand ForwardCommand => Command(GoForward);

    public ICommand StopCommand => Command(() => StatusText = "Stopped");

    public ICommand RefreshCommand => Command(() =>
    {
        StatusText = $"Refreshed {CurrentPage.Url}";
    });

    public ICommand HomeCommand => Command(() => Navigate(HomeUrl));

    public ICommand GoCommand => Command(() => Navigate(AddressText));

    public ICommand NavigateLinkCommand => Command<string>(url =>
    {
        if (!string.IsNullOrWhiteSpace(url))
            Navigate(url);
    });

    public ICommand CloseBrowserCommand => Command(Close);

    #endregion Commands

    #region Constructors

    public InternetExplorerViewModel()
    {
        IconKey = nameof(Win98Icons.Win98Internet);
        _pages = BuildBuiltInPages();
        Navigate(HomeUrl);
    }

    #endregion Constructors

    #region Methods

    public void Navigate(string? rawUrl)
    {
        var normalized = NormalizeUrl(rawUrl);
        var doc = _pages.TryGetValue(normalized, out var found)
            ? found
            : BuildNotFoundPage(normalized);

        if (_historyIndex < _history.Count - 1)
            _history.RemoveRange(_historyIndex + 1, _history.Count - _historyIndex - 1);

        if (_history.Count == 0 || !string.Equals(_history[_historyIndex], doc.Url, StringComparison.OrdinalIgnoreCase))
        {
            _history.Add(doc.Url);
            _historyIndex = _history.Count - 1;
        }

        ApplyPage(doc);
    }

    public void GoBack()
    {
        if (!CanGoBack)
            return;

        _historyIndex--;
        var url = _history[_historyIndex];
        ApplyPage(_pages.TryGetValue(url, out var found) ? found : BuildNotFoundPage(url));
    }

    public void GoForward()
    {
        if (!CanGoForward)
            return;

        _historyIndex++;
        var url = _history[_historyIndex];
        ApplyPage(_pages.TryGetValue(url, out var found) ? found : BuildNotFoundPage(url));
    }

    partial void OnCurrentPageChanged(WebPageDocument value)
    {
        OnPropertyChanged(nameof(PageHeading));
        OnPropertyChanged(nameof(PageTagline));
        OnPropertyChanged(nameof(PageBody));
        OnPropertyChanged(nameof(PageHighlights));
        OnPropertyChanged(nameof(PageLinks));
    }

    private void ApplyPage(WebPageDocument doc)
    {
        CurrentPage = doc;
        AddressText = doc.Url;
        Title = $"{doc.PageTitle} - Microsoft Internet Explorer";
        StatusText = "Done";
        ZoneText = doc.Url.Contains(".local", StringComparison.OrdinalIgnoreCase) ? "Local intranet" : "Internet zone";
        OnPropertyChanged(nameof(CanGoBack));
        OnPropertyChanged(nameof(CanGoForward));
    }

    private static string NormalizeUrl(string? rawUrl)
    {
        var trimmed = (rawUrl ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(trimmed))
            return HomeUrl;

        if (!trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
            !trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            trimmed = $"http://{trimmed}";

        return trimmed.TrimEnd('/').ToLowerInvariant();
    }

    private static Dictionary<string, WebPageDocument> BuildBuiltInPages() => new(StringComparer.OrdinalIgnoreCase)
    {
        ["http://home.angelsix.com"] = new WebPageDocument(
            Url: "http://home.angelsix.com",
            PageTitle: "AngelSix Home Page",
            Heading: "Welcome to AngelSix.com (1998 Edition)",
            Tagline: "Software Engineering, Avalonia ThemeEngine & Retro UI Craftsmanship",
            Body: "You are browsing the classic 1998 AngelSix portal inside AngelSix.Themes.Win98. Every window, menu, bevel, and dialog is powered by AngelSix.ThemeEngine and the scoped DI + MVVM IDialogService.",
            Highlights:
            [
                "AngelSix.ThemeEngine — Compact XAML skins & live Light/Dark tokens",
                "Scoped IDialogService — Draggable OS windows & guarded modal prompts",
                "Best viewed in 1024x768 with 256-color Windows Standard bevels"
            ],
            Links:
            [
                new("Visit 98.css Local Reference", "http://98.css.local"),
                new("Explore RetroSix CleanJuice", "http://cleanjuice.retrosix.co.uk")
            ]),

        ["http://98.css.local"] = new WebPageDocument(
            Url: "http://98.css.local",
            PageTitle: "98.css — Retro Design System",
            Heading: "98.css — A Design System for Faithful Retro UIs",
            Tagline: "Crisp 0px corners, 4-edge 3D inset bevels, and zero hover wobble",
            Body: "Authentic Windows 98 geometry relies on exact 2px highlight/shadow bevels (#FFFFFF, #DFDFDF, #808080, #0A0A0A), 8px whole-chunk progress blocks, and MS Sans Serif typography.",
            Highlights:
            [
                "Title bars: #000080 navy to #1084D0 sky-blue active gradient",
                "Scrollbars: 2x2 pixel checkerboard dither track with bevelled arrows",
                "Tabs: Raised top-left-right bevel cutting cleanly into the tab panel"
            ],
            Links:
            [
                new("Back to AngelSix Home", "http://home.angelsix.com"),
                new("Visit CleanJuice Retro Hardware", "http://cleanjuice.retrosix.co.uk")
            ]),

        ["http://cleanjuice.retrosix.co.uk"] = new WebPageDocument(
            Url: "http://cleanjuice.retrosix.co.uk",
            PageTitle: "RetroSix CleanJuice",
            Heading: "RetroSix CleanJuice — Handheld Power Systems",
            Tagline: "USB-C rechargeable battery packs & classic handheld restoration",
            Body: "CleanJuice brings modern reliable power to classic Game Boy, Game Boy Advance, and Sega Game Gear consoles without modifying original shells.",
            Highlights:
            [
                "Drop-in rechargeable Li-Ion packs with USB-C play-and-charge",
                "Zero soldering required — fits cleanly inside the original battery bay",
                "Engineered in the UK by RetroSix"
            ],
            Links:
            [
                new("Return to AngelSix Home", "http://home.angelsix.com"),
                new("Read 98.css Design Reference", "http://98.css.local")
            ])
    };

    private static WebPageDocument BuildNotFoundPage(string url) => new(
        Url: url,
        PageTitle: "The page cannot be displayed",
        Heading: "The page cannot be displayed",
        Tagline: "HTTP 404 — Server not found on this 1998 dial-up connection",
        Body: $"Internet Explorer could not find '{url}'. Try one of the built-in 1998 bookmarks below or click Home.",
        Highlights:
        [
            "Check the spelling of the address in the Address bar",
            "Verify your 56k modem is connected to the local showcase"
        ],
        Links:
        [
            new("http://home.angelsix.com", "http://home.angelsix.com"),
            new("http://98.css.local", "http://98.css.local"),
            new("http://cleanjuice.retrosix.co.uk", "http://cleanjuice.retrosix.co.uk")
        ]);

    #endregion Methods
}

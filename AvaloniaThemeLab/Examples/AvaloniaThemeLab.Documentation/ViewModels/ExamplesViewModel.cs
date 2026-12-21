using System;
using System.Collections.Generic;
using AngelSix.Mvvm;
using AngelSix.Themes.Default;
using AngelSix.ThemeEngine.Generated;
using AvaloniaThemeLab.Documentation.Models;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class ExamplesViewModel(ThemeSettingsViewModel settings, HomeViewModel home, AccentsViewModel accents) : PageViewModel
{
    #region Properties

    public ThemeSettingsViewModel Settings { get; } = settings;

    public override string PageId => "examples";
    public override string Eyebrow => "GUIDED TOUR";
    public override string Title => "Build a themed application";
    public override string Summary => "Start with a single button, explore the control library, then assemble a working page.";

    public IReadOnlyList<string> Sections { get; } = TourCatalogue.Lessons.Select(item => item.Section).Distinct().ToArray();
    public IReadOnlyList<string> Destinations { get; } = ["Actions", "Forms", "Colour tools", "Widget workshop", "Build a site"];
    public bool Searching => !string.IsNullOrWhiteSpace(Query);
    public string Position => $"Lesson {Index + 1} of {TourCatalogue.Lessons.Count}";
    public string ResultCount => Results.Count == 0 ? "No matches. Try another name." : $"{Results.Count} lessons";
    public bool IsCounter => Lesson.Preview == "Counter";
    public bool CanGoBack => Index > 0;
    public bool CanGoForward => Index + 1 < TourCatalogue.Lessons.Count;
    public TourLesson? Selection
    {
        get => Lesson;
        set
        {
            if (value is not null && Lesson != value)
                Lesson = value;
        }
    }

    private int Index => TourCatalogue.Lessons.ToList().IndexOf(Lesson);

    public string GuideIcon => nameof(ThemeIconGallery.Book);
    public DocumentScene Document { get; } = new("DRAFT", "Design notes", "Saved locally");
    public ProjectScene Project { get; } = new("Field journal", "Three chapters in progress");
    public NoticeScene Notice { get; } = new("Draft saved", "Your changes are ready.", nameof(ThemeIconGallery.Book), AccentKind.Success);
    public FeatureCardData Feature => new("WORKSHOP", GuideIcon, "Notebook", "03", "chapters", "A small reading app.",
        ["Open a chapter", "Save a draft"], SelectedAccent, "Next lesson", NextCommand, RestartCommand);
    public IReadOnlyList<IButtonChoice> Choices => home.HeroChoices;
    public IReadOnlyList<AccentSwatchItem> Swatches => accents.Swatches;
    public IReadOnlyList<KeyValueRow> Layers => accents.DerivedLayers;
    public string HoverCaption => Hovering ? "Pointer inside" : "Move over this panel";
    public string SiteTitle => Tab == 0 ? "New draft" : "Saved drafts";
    public bool Editing => Tab == 0;
    public bool CanSave => !string.IsNullOrWhiteSpace(DraftTitle);
    public string DraftCount => $"Drafts ({Drafts.Count})";

    public IReadOnlyList<AccentKind> Accents { get; } = Enum.GetValues<AccentKind>();

    public string SampleXaml => $"""
        <Button Accent.Kind="{SelectedAccent}"
                IsEnabled="{Enabled}"
                Content="Count a click" />
        """;

    public string SampleCSharp => $$"""
        var button = new Button
        {
            Content = "Count a click",
            IsEnabled = {{Enabled.ToString().ToLowerInvariant()}}
        };
        Accent.SetKind(button, AccentKind.{{SelectedAccent}});
        """;

    public IReadOnlyList<GuidedExample> Examples { get; } =
    [
        new("01", "Getting Started", "Examples/AvaloniaThemeLab.GettingStarted", "Build a desktop window with the default theme.", AccentKind.Primary),
        new("02", "Building Widgets", "Examples/AvaloniaThemeLab.BuildingWidgets", "Compose reusable controls and settings panels from theme tokens.", AccentKind.Success),
        new("03", "Custom Icon Pack", "Examples/AvaloniaThemeLab.Icons", "Extend ThemeIconGallery with your own folder of SVG files.", AccentKind.Info),
        new("04", "A Theme From Scratch", "Examples/AvaloniaThemeLab.Minimal", "Build a complete custom theme directly on ThemeBase with minimal code.", AccentKind.Warning),
        new("05", "Theme Playground", "Examples/AvaloniaThemeLab.ThemePlayground", "Inspect every Avalonia control, live accent editing, and BrandTheme.", AccentKind.Subtle),
        new("06", "Widget Library", "Examples/AvaloniaThemeLab.WidgetLibrary", "Cards, visual layers, PaperGrid, PencilTrail, and Default vs Pencil switching.", AccentKind.Destructive)
    ];

    public string ArchiveAction => Archived ? "Restore draft" : "Archive draft";
    public string ArchiveStatus => Archived ? "Draft moved to the archive." : "Draft ready to edit.";

    #endregion Properties

    #region Observable Properties

    [Observable, NotifyPropertyChangedFor(nameof(Searching))]
    public partial string Query { get; set; } = "";

    [Observable]
    public partial string Section { get; set; } = TourCatalogue.Lessons[0].Section;

    [Observable, NotifyPropertyChangedFor(nameof(ResultCount), nameof(Selection))]
    public partial IReadOnlyList<TourLesson> Results { get; private set; } = TourCatalogue.Lessons
        .Where(item => item.Section == TourCatalogue.Lessons[0].Section).ToArray();

    [Observable, NotifyPropertyChangedFor(nameof(CanSave))]
    public partial string DraftTitle { get; set; } = "My first field note";

    [Observable, NotifyPropertyChangedFor(nameof(DraftCount))]
    public partial IReadOnlyList<string> Drafts { get; private set; } = ["Choosing a palette", "Building a card"];

    [Observable, NotifyPropertyChangedFor(nameof(Position), nameof(Selection), nameof(IsCounter), nameof(CanGoBack), nameof(CanGoForward))]
    public partial TourLesson Lesson { get; set; } = TourCatalogue.Lessons[0];

    [Observable, NotifyPropertyChangedFor(nameof(HoverCaption))]
    public partial bool Hovering { get; private set; }

    [Observable]
    public partial bool GridVisible { get; set; } = true;

    [Observable, NotifyPropertyChangedFor(nameof(SiteTitle), nameof(Editing))]
    public partial int Tab { get; private set; }

    [Observable]
    public partial bool DrawerOpen { get; set; }

    [Observable, NotifyPropertyChangedFor(nameof(SampleXaml), nameof(SampleCSharp))]
    public partial AccentKind SelectedAccent { get; set; } = AccentKind.Success;

    [Observable, NotifyPropertyChangedFor(nameof(SampleXaml), nameof(SampleCSharp))]
    public partial bool Enabled { get; set; } = true;

    [Observable]
    public partial int Clicks { get; private set; }

    [Observable, NotifyPropertyChangedFor(nameof(ArchiveAction), nameof(ArchiveStatus))]
    public partial bool Archived { get; private set; }

    #endregion Observable Properties

    #region Commands

    public IRelayCommand ToggleArchiveCommand => Command(() => Archived = !Archived);
    public IRelayCommand CountCommand => Command(() => Clicks++);
    public IRelayCommand ResetCommand => Command(() => Clicks = 0);

    public IRelayCommand ClearDraftCommand => Command(() => DraftTitle = "");
    public IRelayCommand SaveDraftCommand => Command(() =>
    {
        if (!CanSave)
            return;
        Drafts = [DraftTitle.Trim(), .. Drafts];
        DraftTitle = "";
        SelectTab(1);
    });
    public IRelayCommand<string?> ChapterCommand => Command<string?>(name =>
    {
        if (name is not null)
            Section = name;
        Query = "";
    });
    public IRelayCommand<TourLesson?> SelectLessonCommand => Command<TourLesson?>(item => Selection = item);
    public IRelayCommand ClearSearchCommand => Command(() => Open(Lesson));
    public IRelayCommand NextCommand => Command(() => Open(TourCatalogue.Lessons[Math.Min(Index + 1, TourCatalogue.Lessons.Count - 1)]));
    public IRelayCommand PreviousCommand => Command(() => Open(TourCatalogue.Lessons[Math.Max(0, Index - 1)]));
    public IRelayCommand RestartCommand => Command(() => Open(TourCatalogue.Lessons[0]));
    public IRelayCommand<IButtonChoice?> ChooseCommand => Command<IButtonChoice?>(choice => SelectedAccent = choice?.Accent ?? AccentKind.Primary);
    public IRelayCommand EnterCommand => Command(() => Hovering = true);
    public IRelayCommand LeaveCommand => Command(() => Hovering = false);
    public IRelayCommand ReadingCommand => Command(() => SelectTab(0));
    public IRelayCommand DraftsCommand => Command(() => SelectTab(1));

    #endregion Commands

    #region Methods

    public void Open(TourLesson lesson)
    {
        Query = "";
        Section = lesson.Section;
        Lesson = lesson;
        DrawerOpen = false;
    }

    partial void OnQueryChanged(string value)
    {
        Results = string.IsNullOrWhiteSpace(value)
            ? TourCatalogue.Lessons.Where(item => item.Section == Section).ToArray()
            : TourCatalogue.Lessons.Where(item => item.Matches(value))
                .OrderByDescending(item => item.Name.StartsWith(value.Trim(), StringComparison.OrdinalIgnoreCase)).ToArray();
        if (Results.Count > 0)
            Lesson = Results[0];
    }

    partial void OnSectionChanged(string value)
    {
        if (TourCatalogue.Lessons.FirstOrDefault(item => item.Section == value) is { } first)
        {
            Query = "";
            Results = TourCatalogue.Lessons.Where(item => item.Section == value).ToArray();
            Lesson = first;
        }
    }

    private void SelectTab(int index)
    {
        Tab = index;
        DrawerOpen = false;
    }

    #endregion Methods
}

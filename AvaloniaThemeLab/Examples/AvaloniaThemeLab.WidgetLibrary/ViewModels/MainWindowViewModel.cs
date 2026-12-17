using System.Collections.Generic;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;
using AvaloniaThemeLab.WidgetLibrary.Models;
using AvaloniaThemeLab.WidgetLibrary.Navigation;

namespace AvaloniaThemeLab.WidgetLibrary.ViewModels;

public sealed partial class MainWindowViewModel(
    ThemeContext context,
    PencilTheme pencil,
    DefaultTheme standard,
    [Property] IntroTimeline intro) : ViewModelBase
{
    #region Fields

    private FeatureCardData[]? _features;

    #endregion Fields

    #region Properties

    private static Sample[] Examples { get; } =
    [
        new("PROJECT SETUP", "Start a project", "A single primary action moves the setup forward. The name of the next step tells you what follows.", "Continue", AccentKind.Primary,
            "PROJECTS", new ProjectScene("Choose a template", "Desktop application   /   Step 2 of 3"), "Inspect the primary action"),
        new("EDITOR", "Save changes", "The green accent marks a positive action. The file name and change count stay visible while you decide.", "Save", AccentKind.Success,
            "THEME EDITOR", new NoticeScene("Pencil.axaml", "Three changes ready to save", nameof(ThemeIconGallery.Save), AccentKind.Success), "Inspect the save button"),
        new("RELEASE NOTES", "Read the notes", "An information button opens supporting material without competing with the main action.", "Read notes", AccentKind.Info,
            "LIBRARY", new DocumentScene("DESIGN JOURNAL", "A second typeface", "Pairing a display face with a readable body."), "Inspect the information button"),
        new("PUBLISHING", "Check details", "A warning gives you time to review the contrast of a new palette before you publish it.", "Review", AccentKind.Warning,
            "CONTRAST CHECK", new ProjectScene("Two checks left", "Light palette passed   /   Dark pending"), "Inspect the warning"),
        new("FILE MANAGER", "Remove an item", "A destructive action names the file before asking you to confirm. This preview never touches your files.", "Remove", AccentKind.Destructive,
            "ARCHIVE", new NoticeScene("Remove draft?", "Unused palette   /   24 KB", nameof(ThemeIconGallery.Error), AccentKind.Destructive), "Inspect the destructive action"),
        new("PREFERENCES", "More options", "A quieter button opens the advanced settings. The preview keeps the current choice in view.", "Options", AccentKind.Subtle,
            "WORKSPACE", new DocumentScene("TYPOGRAPHY", "Reading preferences", "Automatic size   /   System palette"), "Inspect the secondary action")
    ];

    public IReadOnlyList<Fact> Facts { get; } =
    [
        new("1", "theme class to inherit", nameof(ThemeIconGallery.CodeMark)),
        new("10 + 10", "light and dark stages per hue", nameof(ThemeIconGallery.RampMark)),
        new("2", "palettes from one set of seeds", nameof(ThemeIconGallery.MedalMark)),
        new("0", "copied control templates", nameof(ThemeIconGallery.DemoMark))
    ];

    public IReadOnlyList<FeatureCardData> Features => _features ??=
    [
        new("CHAPTER  01", nameof(ThemeIconGallery.RampMark), "Colour", "One seed", "per accent ramp",
            "Choose an accent once. Text, controls and illustrations can all draw different shades from it.",
            ["Start with a rust primary colour", "Use lighter stages for quiet backgrounds", "Desaturate ink for the pencil hatching"],
            AccentKind.Primary, "Explore colour", SectionLink.Gallery, SectionLink.Guide),
        new("CHAPTER  02", nameof(ThemeIconGallery.CodeMark), "Type", "Two families", "body and display",
            "Compare the same words in two themes. Pencil pairs Fraunces with DM Sans. Default uses Inter.",
            ["Choose a face for paragraphs", "Give headings their own voice", "Keep the size ladder shared"],
            AccentKind.Success, "Compare type", CompareCommand, SectionLink.Guide),
        new("CHAPTER  03", nameof(ThemeIconGallery.DemoMark), "Scale", "One base size", "for the whole page",
            "A single change keeps icons, spacing and type in proportion. Apply it to a preview or an entire page.",
            ["Follow the spacing ladder", "Scale the control beside its label", "Switch themes without losing your scale"],
            AccentKind.Info, "Try scaling", SectionLink.Workshop, SectionLink.Guide),
        new("CHAPTER  04", nameof(ThemeIconGallery.MedalMark), "Motion", "Three speeds", "fast, normal and slow",
            "Short transitions acknowledge a press. A longer sequence gives the pencil time to draw the mark.",
            ["Move across the paper grid", "Hover a card to lift its shadow", "Replay the opening sequence"],
            AccentKind.Subtle, "Replay intro", SectionLink.Introduction, SectionLink.Guide)
    ];

    public IReadOnlyList<Chapter> Steps { get; } =
    [
        new("01", "Inherit Default", "Start with the theme class that already knows how to draw your controls."),
        new("02", "Choose the seeds", "Set the surface, ink and accent colours. Let the ramps supply the other shades."),
        new("03", "Give it a voice", "Pick the body and heading fonts. Keep the existing size ladder."),
        new("04", "Try both palettes", "Check the same view in light and dark, then resize it to a phone width.")
    ];

    public IReadOnlyList<Sample> Samples => Examples;

    public string CompareLabel => ShowingDefault ? "Use Pencil" : "Use Default";
    public string ActiveName => ShowingDefault ? "Default" : "Pencil";
    public string ScaleLabel => $"{Scale:P0}";

    #endregion Properties

    #region Observable Properties

    [Observable] public partial bool MenuOpen { get; set; }

    [Observable, NotifyPropertyChangedFor(nameof(CompareLabel)), NotifyPropertyChangedFor(nameof(ActiveName))]
    public partial bool ShowingDefault { get; private set; }

    [Observable, NotifyPropertyChangedFor(nameof(ScaleLabel))]
    public partial double Scale { get; private set; } = 1;

    [Observable] public partial Sample Selection { get; private set; } = Examples[0];

    #endregion Observable Properties

    #region Commands

    public IRelayCommand PaletteCommand => Command(() =>
    {
        var active = (DefaultTheme)context.Active;
        active.IsDark = !active.IsDark;
    });

    public IRelayCommand CompareCommand => Command(() =>
    {
        DefaultTheme next = ShowingDefault ? pencil : standard;
        next.IsDark = ((DefaultTheme)context.Active).IsDark;
        next.BaseSize = Scale;
        context.Active = next;
        ShowingDefault = !ShowingDefault;
    });

    public IRelayCommand<Sample?> SelectCommand => Command<Sample?>(sample => Selection = sample ?? Samples[0]);
    public IRelayCommand NextCommand => Command(() => Selection = Examples[(System.Array.IndexOf(Examples, Selection) + 1) % Examples.Length]);
    public IRelayCommand GrowCommand => Command(() => SetScale(Scale + 0.125));
    public IRelayCommand ShrinkCommand => Command(() => SetScale(Scale - 0.125));
    public IRelayCommand ResetCommand => Command(() =>
    {
        SetScale(1);
        Selection = Samples[0];
    });

    #endregion Commands

    #region Methods

    private void SetScale(double value)
    {
        var active = (DefaultTheme)context.Active;
        active.BaseSize = System.Math.Clamp(value, 0.75, 1.5);
        Scale = active.BaseSize;
    }

    #endregion Methods
}

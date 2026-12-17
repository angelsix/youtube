using AngelSix.ThemeEngine.Generated;

namespace AngelSix.Themes.Default.Design;

/// <summary>Sample data for the widget designer.</summary>
internal sealed class WidgetDesignData : ObservableObject
{
    #region Properties

    public static IRelayCommand PreviewCommand { get; } = new WidgetDesignData().Command(() => { });

    public static IReadOnlyList<IButtonChoice> Choices { get; } =
    [
        new Choice("Continue", AccentKind.Primary),
        new Choice("Save", AccentKind.Success),
        new Choice("Read notes", AccentKind.Info),
        new Choice("Review", AccentKind.Warning),
        new Choice("Remove", AccentKind.Destructive),
        new Choice("Options", AccentKind.Subtle)
    ];

    public static FeatureCardData Chapter { get; } = new("CHAPTER 01", nameof(ThemeIconGallery.RampMark),
        "Colour", "One seed", "per accent ramp", "Use the same colours across a whole page.",
        ["Choose a seed", "Build a ramp", "Compare both palettes"], AccentKind.Primary, "Explore colour", PreviewCommand, PreviewCommand);

    public static ProjectScene Project { get; } = new("Choose a template", "Desktop application");
    public static DocumentScene Document { get; } = new("DESIGN JOURNAL", "A second typeface", "Pair a display face with a readable body.");
    public static NoticeScene Notice { get; } = new("Remove draft?", "Unused palette", nameof(ThemeIconGallery.Error), AccentKind.Destructive);

    #endregion Properties

    private sealed record Choice(string Action, AccentKind Accent) : IButtonChoice;
}

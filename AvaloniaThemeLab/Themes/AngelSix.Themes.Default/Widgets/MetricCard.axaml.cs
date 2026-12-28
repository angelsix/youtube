using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>A KPI summary card with a muted label, bold metric value, optional live status dot, and accented caption.</summary>
public partial class MetricCard : UserControl
{
    #region Properties

    public static readonly StyledProperty<AccentKind> SubtitleAccentProperty =
        AvaloniaProperty.Register<MetricCard, AccentKind>(nameof(SubtitleAccent), AccentKind.Neutral);

    public static readonly StyledProperty<AccentKind> StatusAccentProperty =
        AvaloniaProperty.Register<MetricCard, AccentKind>(nameof(StatusAccent), AccentKind.Success);

    [Styled(Default = "")]
    public partial string Label { get; set; }

    [Styled(Default = "")]
    public partial string Value { get; set; }

    [Styled(Default = "")]
    public partial string Subtitle { get; set; }

    public AccentKind SubtitleAccent
    {
        get => GetValue(SubtitleAccentProperty);
        set => SetValue(SubtitleAccentProperty, value);
    }

    [Styled]
    public partial bool ShowStatusDot { get; set; }

    public AccentKind StatusAccent
    {
        get => GetValue(StatusAccentProperty);
        set => SetValue(StatusAccentProperty, value);
    }

    #endregion Properties

    #region Constructors

    public MetricCard() => InitializeComponent();

    #endregion Constructors
}

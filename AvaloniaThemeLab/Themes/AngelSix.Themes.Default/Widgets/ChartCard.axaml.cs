using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>A detailed chart card pairing a hue-inheriting badge, headline metric, delta readout, header actions slot, and interactive multi-mode LineGraph.</summary>
public partial class ChartCard : UserControl
{
    #region Properties

    public static readonly StyledProperty<AccentKind> TrendAccentProperty =
        AvaloniaProperty.Register<ChartCard, AccentKind>(nameof(TrendAccent), AccentKind.Success);

    [Styled(Default = "")]
    public partial string Badge { get; set; }

    [Styled(Default = "")]
    public partial string Title { get; set; }

    [Styled(Default = "")]
    public partial string PrimaryValue { get; set; }

    [Styled(Default = "")]
    public partial string DeltaText { get; set; }

    [Styled(Default = "")]
    public partial string Subtitle { get; set; }

    public AccentKind TrendAccent
    {
        get => GetValue(TrendAccentProperty);
        set => SetValue(TrendAccentProperty, value);
    }

    [Styled(Default = GraphStyle.Smooth)]
    public partial GraphStyle GraphStyle { get; set; }

    [Styled]
    public partial IEnumerable<double>? Series { get; set; }

    [Styled]
    public partial IEnumerable<double>? SecondarySeries { get; set; }

    [Styled]
    public partial double? ReferenceValue { get; set; }

    [Styled]
    public partial string? UnitSuffix { get; set; }

    [Styled]
    public partial string? WindowLabel { get; set; }

    [Styled]
    public partial object? HeaderActions { get; set; }

    [Styled]
    public partial object? SecondaryActions { get; set; }

    #endregion Properties

    #region Constructors

    public ChartCard() => InitializeComponent();

    #endregion Constructors
}
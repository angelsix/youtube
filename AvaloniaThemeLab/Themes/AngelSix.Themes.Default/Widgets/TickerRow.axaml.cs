using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>A compact channel row pairing identity, a reusable LineGraph sparkline, value, and delta badge.</summary>
public partial class TickerRow : UserControl
{
    #region Properties

    public static readonly StyledProperty<AccentKind> TrendAccentProperty =
        AvaloniaProperty.Register<TickerRow, AccentKind>(nameof(TrendAccent), AccentKind.Success);

    [Styled(Default = "")]
    public partial string Symbol { get; set; }

    [Styled(Default = "")]
    public partial string Company { get; set; }

    [Styled(Default = "")]
    public partial string PriceText { get; set; }

    [Styled(Default = "")]
    public partial string ChangeText { get; set; }

    public AccentKind TrendAccent
    {
        get => GetValue(TrendAccentProperty);
        set => SetValue(TrendAccentProperty, value);
    }

    [Styled]
    public partial IEnumerable<double>? Series { get; set; }

    #endregion Properties

    #region Constructors

    public TickerRow() => InitializeComponent();

    #endregion Constructors
}

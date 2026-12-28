using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.CleanJuice;

/// <summary>CleanJuice hardware telemetry readout card showing a metric eyebrow, glowing icon, bold value, unit, and status caption.</summary>
public partial class TelemetryCard : UserControl
{
    #region Properties

    public static readonly StyledProperty<AccentKind> ValueAccentProperty =
        AvaloniaProperty.Register<TelemetryCard, AccentKind>(nameof(ValueAccent), AccentKind.Success);

    /// <summary>Metric eyebrow label (e.g., "CHARGE CURRENT").</summary>
    [Styled(Default = "METRIC")]
    public partial string Label { get; set; }

    /// <summary>Primary numeric reading (e.g., "452").</summary>
    [Styled(Default = "0")]
    public partial string Value { get; set; }

    /// <summary>Unit suffix shown beside the reading (e.g., "mA", "V", "W", "°C").</summary>
    [Styled(Default = "")]
    public partial string Unit { get; set; }

    /// <summary>Nominal range or secondary telemetry caption.</summary>
    [Styled(Default = "")]
    public partial string Subtitle { get; set; }

    /// <summary>Optional CleanJuice icon name displayed in the card header with neon glow.</summary>
    [Styled(Default = "TelemetryPulse")]
    public partial string IconName { get; set; }

    /// <summary>Accent hue applied to the value readout and glowing icon.</summary>
    public AccentKind ValueAccent
    {
        get => GetValue(ValueAccentProperty);
        set => SetValue(ValueAccentProperty, value);
    }

    #endregion Properties

    #region Constructors

    public TelemetryCard() => InitializeComponent();

    #endregion Constructors
}

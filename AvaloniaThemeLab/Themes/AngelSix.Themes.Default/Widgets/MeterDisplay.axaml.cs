using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>A reusable digital bench-meter readout with unit badge, mode label, analog bargraph, and min/avg/max statistics.</summary>
public partial class MeterDisplay : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string ModeLabel { get; set; }

    [Styled(Default = "0.000")]
    public partial string Reading { get; set; }

    [Styled(Default = "V")]
    public partial string Unit { get; set; }

    [Styled(Default = "")]
    public partial string RangeText { get; set; }

    [Styled(Default = "")]
    public partial string MinText { get; set; }

    [Styled(Default = "")]
    public partial string AvgText { get; set; }

    [Styled(Default = "")]
    public partial string MaxText { get; set; }

    [Styled(Default = 50.0)]
    public partial double BarValue { get; set; }

    [Styled(Default = 100.0)]
    public partial double BarMaximum { get; set; }

    [Styled]
    public partial object? ControlsSlot { get; set; }

    #endregion Properties

    #region Constructors

    public MeterDisplay() => InitializeComponent();

    #endregion Constructors
}

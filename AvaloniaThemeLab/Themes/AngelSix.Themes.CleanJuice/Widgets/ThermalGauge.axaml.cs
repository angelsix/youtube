using System;
using System.Collections.ObjectModel;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.CleanJuice;

/// <summary>Single thermal band segment inside <see cref="ThermalGauge"/>.</summary>
public sealed partial class ThermalGaugeSegment : ViewModelBase
{
    #region Properties

    /// <summary>Thermal band index (0 = critical red, 1 = warm gold, 2 = cool cyan, 3 = cold blue).</summary>
    public int Band { get; init; }

    public bool IsCriticalBand => Band == 0;

    public bool IsWarmBand => Band == 1;

    public bool IsCoolBand => Band == 2;

    public bool IsColdBand => Band == 3;

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial double SegmentOpacity { get; set; } = 1.0;

    #endregion Observable Properties
}

/// <summary>Vertical segmented CleanJuice pack temperature gauge from ambient to thermal cut-off.</summary>
public partial class ThermalGauge : UserControl
{
    #region Fields

    private const int SegmentCount = 12;

    #endregion Fields

    #region Properties

    /// <summary>Current pack temperature in degrees Celsius.</summary>
    [Styled(Default = 29.9)]
    public partial double TemperatureC { get; set; }

    /// <summary>Thermal cut-off ceiling in degrees Celsius.</summary>
    [Styled(Default = 45.0)]
    public partial double MaxTemperatureC { get; set; }

    /// <summary>Twelve thermal segments ordered top (hottest) to bottom (coolest).</summary>
    public ObservableCollection<ThermalGaugeSegment> Segments { get; } = [];

    #endregion Properties

    #region Constructors

    public ThermalGauge()
    {
        for (var i = 0; i < SegmentCount; i++)
        {
            var band = i switch
            {
                <= 2 => 0,
                <= 5 => 1,
                <= 8 => 2,
                _ => 3
            };
            Segments.Add(new ThermalGaugeSegment { Band = band, SegmentOpacity = 0.14 });
        }

        InitializeComponent();
        UpdateSegments();
    }

    #endregion Constructors

    #region Methods

    private void OnTemperatureCChanged() => UpdateSegments();

    private void OnMaxTemperatureCChanged() => UpdateSegments();

    private void UpdateSegments()
    {
        const double minC = 15.0;
        var span = Math.Max(1.0, MaxTemperatureC - minC);
        var fraction = Math.Clamp((TemperatureC - minC) / span, 0.0, 1.0);
        var litCount = (int)Math.Round(fraction * SegmentCount);

        for (var i = 0; i < Segments.Count; i++)
        {
            var indexFromBottom = SegmentCount - 1 - i;
            Segments[i].SegmentOpacity = indexFromBottom < litCount ? 1.0 : 0.14;
        }
    }

    #endregion Methods
}

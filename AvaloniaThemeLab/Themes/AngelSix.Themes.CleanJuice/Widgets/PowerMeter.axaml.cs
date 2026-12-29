using System;
using System.Collections.ObjectModel;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.CleanJuice;

/// <summary>Single LED segment inside <see cref="PowerMeter"/>.</summary>
public sealed partial class PowerMeterSegment : ViewModelBase
{
    #region Properties

    /// <summary>True for the lower cyan segments (indices 0–6).</summary>
    public bool IsCyanBand { get; init; }

    /// <summary>True for the upper emerald segments (indices 7–11).</summary>
    public bool IsEmeraldBand => !IsCyanBand;

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial double SegmentOpacity { get; set; } = 1.0;

    #endregion Observable Properties
}

/// <summary>CleanJuice 12-segment glowing LED charging meter inspired by the cleanjuice.retrosix.co.uk hero power bar.</summary>
public partial class PowerMeter : UserControl
{
    #region Fields

    private const int SegmentCount = 12;

    #endregion Fields

    #region Properties

    /// <summary>Current pack charge percentage (0–100) driving the lit segment count.</summary>
    [Styled(Default = 66.0)]
    public partial double ChargePercent { get; set; }

    /// <summary>Twelve LED segments transitioning from electric cyan to emerald green.</summary>
    public ObservableCollection<PowerMeterSegment> Segments { get; } = [];

    #endregion Properties

    #region Constructors

    public PowerMeter()
    {
        for (var i = 0; i < SegmentCount; i++)
        {
            Segments.Add(new PowerMeterSegment
            {
                IsCyanBand = i < 7,
                SegmentOpacity = 1.0
            });
        }

        InitializeComponent();
        UpdateSegments();
    }

    #endregion Constructors

    #region Methods

    private void OnChargePercentChanged() => UpdateSegments();

    private void UpdateSegments()
    {
        var litCount = (int)Math.Round(Math.Clamp(ChargePercent, 0, 100) / 100.0 * SegmentCount);
        for (var i = 0; i < Segments.Count; i++)
            Segments[i].SegmentOpacity = i < litCount ? 1.0 : 0.14;
    }

    #endregion Methods
}

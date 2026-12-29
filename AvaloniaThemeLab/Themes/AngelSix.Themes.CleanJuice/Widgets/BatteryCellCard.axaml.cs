using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.CleanJuice;

/// <summary>CleanJuice individual rechargeable battery cell card with terminal cap, fast-charge double-bolt header, vertical charge bar, and thermal readout.</summary>
public partial class BatteryCellCard : UserControl
{
    #region Properties

    /// <summary>Short cell format label shown at the base of the battery cell (e.g., "AA" or "AAA").</summary>
    [Styled(Default = "AA")]
    public partial string CellLabel { get; set; }

    /// <summary>Current cell charge percentage (0–100).</summary>
    [Styled(Default = 66.0)]
    public partial double ChargePercent { get; set; }

    /// <summary>Formatted charge readout shown beneath the cell (e.g., "66%").</summary>
    [Styled(Default = "66%")]
    public partial string ChargeText { get; set; }

    /// <summary>Formatted temperature readout shown beneath the percentage (e.g., "29.9 °C").</summary>
    [Styled(Default = "29.9 °C")]
    public partial string TemperatureText { get; set; }

    /// <summary>Whether fast-charge double-bolt indication is active on this cell.</summary>
    [Styled(Default = true)]
    public partial bool IsFastCharge { get; set; }

    /// <summary>Inverse of <see cref="IsFastCharge"/> for displaying the standard single lightning bolt.</summary>
    public static readonly DirectProperty<BatteryCellCard, bool> IsStandardChargeProperty =
        AvaloniaProperty.RegisterDirect<BatteryCellCard, bool>(
            nameof(IsStandardCharge),
            o => !o.IsFastCharge);

    public bool IsStandardCharge => !IsFastCharge;

    #endregion Properties

    #region Constructors

    public BatteryCellCard() => InitializeComponent();

    #endregion Constructors

    #region Methods

    private void OnIsFastChargeChanged() => RaisePropertyChanged(IsStandardChargeProperty, IsFastCharge, !IsFastCharge);

    #endregion Methods
}

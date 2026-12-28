using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.CleanJuice;

/// <summary>CleanJuice AA/AAA individual battery cell charging readout card with vertical charging bar, fast-charge bolt, percentage, and temperature.</summary>
public partial class BatteryCellCard : UserControl
{
    #region Properties

    /// <summary>Cell format label printed near the base of the battery silhouette (e.g., "AA" or "AAA").</summary>
    [Styled(Default = "AA")]
    public partial string CellLabel { get; set; }

    /// <summary>Charge percentage from 0 to 100.</summary>
    [Styled(Default = 66.0)]
    public partial double ChargePercent { get; set; }

    /// <summary>Formatted charge readout shown below the cell (e.g., "66%").</summary>
    [Styled(Default = "66%")]
    public partial string ChargeText { get; set; }

    /// <summary>Formatted cell temperature shown below the charge percentage (e.g., "29.9 °C").</summary>
    [Styled(Default = "29.9 °C")]
    public partial string TemperatureText { get; set; }

    /// <summary>Whether fast-charge mode is active for this cell, illuminating the top lightning bolt.</summary>
    [Styled(Default = true)]
    public partial bool IsFastCharge { get; set; }

    #endregion Properties

    #region Constructors

    public BatteryCellCard() => InitializeComponent();

    #endregion Constructors
}

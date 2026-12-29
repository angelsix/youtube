using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;

namespace AngelSix.Themes.CleanJuice;

/// <summary>Hardware-tech icon gallery for CleanJuice themes, extending <see cref="ThemeIconGallery"/> with power, battery, thermal, safety, and telemetry glyphs.</summary>
[IconGallery]
public class CleanJuiceIcons : ThemeIconGallery
{
    #region Properties

    /// <summary>Electric lightning bolt for fast charge, energy, and Ultra highlights.</summary>
    public virtual string LightningBolt =>
        "M13 2 L4 14 H11 L10 22 L20 10 H13 Z";

    /// <summary>Double lightning bolt for fast-charge mode indicators.</summary>
    public virtual string FastChargeBolts =>
        "M9 2 L2 13 H7.5 L6.5 22 L14.5 11 H9 Z M17.5 2 L10.5 13 H16 L15 22 L23 11 H17.5 Z";

    /// <summary>Vertical battery cell silhouette with top terminal cap.</summary>
    public virtual string BatteryCell =>
        "M9 2 H15 V4 H18 A2 2 0 0 1 20 6 V20 A2 2 0 0 1 18 22 H6 A2 2 0 0 1 4 20 V6 A2 2 0 0 1 6 4 H9 Z M6 6 V20 H18 V6 Z M8 11 H16 V18 H8 Z";

    /// <summary>Thermometer icon for cell and pack temperature readouts.</summary>
    public virtual string Thermometer =>
        "M14 14.76 V5 A2 2 0 0 0 10 5 V14.76 A4 4 0 1 0 14 14.76 Z M12 19 A2 2 0 1 1 12 15 A2 2 0 0 1 12 19 Z";

    /// <summary>USB-C power plug icon for charger connection controls.</summary>
    public virtual string UsbPlug =>
        "M7 4 H17 A2 2 0 0 1 19 6 V11 A5 5 0 0 1 14 16 H13 V21 H11 V16 H10 A5 5 0 0 1 5 11 V6 A2 2 0 0 1 7 4 Z M8 7 V10 H16 V7 Z";

    /// <summary>Live telemetry pulse waveform icon.</summary>
    public virtual string TelemetryPulse =>
        "M2 12 H6 L9 5 L13 19 L16 10 L18 12 H22 V14 H17 L16 12.5 L13 22 L9 8 L7 14 H2 Z";

    /// <summary>Safety shield with check mark for pack health and thermal protection.</summary>
    public virtual string HealthShield =>
        "M12 2 L4 5 V11 C4 16.5 7.4 20.7 12 22 C16.6 20.7 20 16.5 20 11 V5 Z M10.5 15.5 L7.5 12.5 L8.9 11.1 L10.5 12.7 L15.1 8.1 L16.5 9.5 Z";

    /// <summary>Gauge dial icon for charge current selection and power limits.</summary>
    public virtual string CurrentGauge =>
        "M12 4 A9 9 0 0 0 3 13 A9 9 0 0 0 5.6 19.4 L7 18 A7 7 0 0 1 5 13 A7 7 0 0 1 12 6 A7 7 0 0 1 19 13 A7 7 0 0 1 17 18 L18.4 19.4 A9 9 0 0 0 21 13 A9 9 0 0 0 12 4 Z M12 11 A2 2 0 1 0 12 15 A2 2 0 0 0 12 11 Z M13.2 11.4 L16.8 7.8 L15.4 6.4 L11.8 10 Z";

    /// <summary>History clock icon for recorded charge sessions and event log.</summary>
    public virtual string ChargeHistory =>
        "M12 3 A9 9 0 1 0 21 12 A9 9 0 0 0 12 3 Z M12 5 A7 7 0 1 1 5 12 A7 7 0 0 1 12 5 Z M11 7 V12.5 L15.5 15 L16.5 13.3 L13 11.4 V7 Z";

    /// <summary>Checkmark glyph for tier feature checklists and nominal diagnostics.</summary>
    public virtual string TierCheck =>
        "M9.5 16.2 L5.3 12 L3.9 13.4 L9.5 19 L20.5 8 L19.1 6.6 Z";

    #endregion Properties
}

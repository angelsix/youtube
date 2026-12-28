using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.CleanJuice;
using AngelSix.Themes.Default;

namespace AvaloniaThemeLab.CleanJuiceShowcase.ViewModels;

/// <summary>Live telemetry model for a single rechargeable AA cell in the CleanJuice pack.</summary>
public sealed partial class BatteryCellItemViewModel : ViewModelBase
{
    #region Observable Properties

    [Observable]
    public partial string CellLabel { get; set; } = "AA";

    [Observable]
    public partial double ChargePercent { get; set; } = 66.0;

    [Observable]
    public partial string ChargeText { get; set; } = "66%";

    [Observable]
    public partial string TemperatureText { get; set; } = "29.9 °C";

    [Observable]
    public partial bool IsFastCharge { get; set; } = true;

    #endregion Observable Properties
}

/// <summary>Telemetry metric summary bound to a <see cref="TelemetryCard"/>.</summary>
public sealed partial class TelemetryMetricViewModel : ViewModelBase
{
    #region Observable Properties

    [Observable]
    public partial string Label { get; set; } = "";

    [Observable]
    public partial string Value { get; set; } = "";

    [Observable]
    public partial string Unit { get; set; } = "";

    [Observable]
    public partial string Subtitle { get; set; } = "";

    [Observable]
    public partial string IconName { get; set; } = nameof(CleanJuiceIcons.TelemetryPulse);

    [Observable]
    public partial AccentKind ValueAccent { get; set; } = AccentKind.Success;

    #endregion Observable Properties
}

/// <summary>Selectable icon showcase item displaying a glowing CleanJuice glyph.</summary>
public sealed record GlowingIconShowcaseItem(string Label, string IconName, AccentKind Accent);

/// <summary>ViewModel driving the CleanJuice charging dashboard and theme control showcase.</summary>
public sealed partial class MainWindowViewModel : ViewModelBase
{
    #region Fields

    private readonly ThemeContext _themeContext;

    #endregion Fields

    #region Properties

    /// <summary>Selectable accent hue swatches bound to the header accent picker.</summary>
    public static IReadOnlyList<AccentHue> AccentChoices { get; } =
        [.. Enum.GetValues<AccentKind>()
            .Where(kind => kind != AccentKind.Surface && kind != AccentKind.Neutral)
            .Select(kind => new AccentHue(kind.ToString()))];

    /// <summary>Available charge current steps in milliamps.</summary>
    public static IReadOnlyList<string> ChargeCurrentSteps { get; } =
        ["250 mA", "450 mA", "750 mA", "1000 mA"];

    /// <summary>Glowing icon accent showcase items.</summary>
    public static IReadOnlyList<GlowingIconShowcaseItem> ShowcaseIcons { get; } =
    [
        new("Energy", nameof(CleanJuiceIcons.LightningBolt), AccentKind.Destructive),
        new("Cells", nameof(CleanJuiceIcons.BatteryCell), AccentKind.Primary),
        new("Thermal", nameof(CleanJuiceIcons.Thermometer), AccentKind.Warning),
        new("USB-C", nameof(CleanJuiceIcons.UsbPlug), AccentKind.Info),
        new("Pulse", nameof(CleanJuiceIcons.TelemetryPulse), AccentKind.Success),
        new("Shield", nameof(CleanJuiceIcons.HealthShield), AccentKind.Subtle)
    ];

    /// <summary>The active CleanJuice theme instance.</summary>
    public CleanJuiceTheme Theme { get; }

    /// <summary>Four AA rechargeable cells monitored in the live pack.</summary>
    public ObservableCollection<BatteryCellItemViewModel> Cells { get; } = [];

    /// <summary>Live electrical telemetry cards for the connected pack.</summary>
    public ObservableCollection<TelemetryMetricViewModel> TelemetryMetrics { get; } = [];

    /// <summary>Active accent hue bound to the root window shell.</summary>
    public AccentKind ActiveAccentKind => Enum.TryParse<AccentKind>(SelectedAccent.Name, out var kind) ? kind : AccentKind.Primary;

    /// <summary>Label for the light/dark mode switch button.</summary>
    public string ModeLabel => IsDark ? "Dark" : "Light";

    /// <summary>Formatted pack charge percentage headline.</summary>
    public string PackChargeHeadline => $"{Math.Round(PackChargePercent):0}%";

    /// <summary>Whether the Core tier pill is currently selected.</summary>
    public bool IsCoreSelected => SelectedTier == CleanJuiceTier.Core;

    /// <summary>Whether the Pro tier pill is currently selected.</summary>
    public bool IsProSelected => SelectedTier == CleanJuiceTier.Pro;

    /// <summary>Whether the Ultra tier pill is currently selected.</summary>
    public bool IsUltraSelected => SelectedTier == CleanJuiceTier.Ultra;

    /// <summary>Short summary caption for the selected CleanJuice tier.</summary>
    public string TierSummary => SelectedTier switch
    {
        CleanJuiceTier.Pro => "Pro · Fast charge + thermal cut-off & charge history",
        CleanJuiceTier.Ultra => "Ultra · Full diagnostics, health watch & custom profiles",
        _ => "Core · Live voltage, current & pack telemetry"
    };

    /// <summary>Label for the primary charge action button.</summary>
    public string ChargeActionLabel => IsCharging ? "Pause charge" : "Start charge";

    /// <summary>Status banner headline.</summary>
    public string ChargeStatusLabel => IsCharging ? "CHARGING · 4 × NIMH AA" : "STANDBY · PACK READY";

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial bool IsDark { get; set; } = true;

    [Observable]
    public partial AccentHue SelectedAccent { get; set; } = new(nameof(AccentKind.Primary));

    [Observable]
    public partial CleanJuiceTier SelectedTier { get; set; } = CleanJuiceTier.Ultra;

    [Observable]
    public partial double PackChargePercent { get; set; } = 66.0;

    [Observable]
    public partial bool FastChargeEnabled { get; set; } = true;

    [Observable]
    public partial bool IsCharging { get; set; } = true;

    [Observable]
    public partial string SelectedCurrentStep { get; set; } = "450 mA";

    [Observable]
    public partial string PackNote { get; set; } = "Game Boy DMG · Session #821";

    [Observable]
    public partial decimal ThermalCutoffC { get; set; } = 40;

    [Observable]
    public partial bool AutoBalanceCells { get; set; } = true;

    [Observable]
    public partial bool SoundFeedbackEnabled { get; set; } = true;

    [Observable]
    public partial double BackdropMotionSpeed { get; set; } = 0.0;

    #endregion Observable Properties

    #region Commands

    /// <summary>Toggles between dark cyber-navy and light lab-white palettes.</summary>
    public ICommand ToggleModeCommand => Command(() => IsDark = !IsDark);

    /// <summary>Toggles live charging state.</summary>
    public ICommand ToggleChargingCommand => Command(() => IsCharging = !IsCharging);

    /// <summary>Selects a CleanJuice feature tier (Core, Pro, or Ultra) and updates the live accent hue.</summary>
    public ICommand SelectTierCommand => Command<CleanJuiceTier>(tier => SelectedTier = tier);

    #endregion Commands

    #region Constructors

    public MainWindowViewModel(ThemeContext themeContext, CleanJuiceTheme theme)
    {
        _themeContext = themeContext;
        Theme = theme;
        Theme.IsDark = IsDark;
        Theme.DefaultAccent = ActiveAccentKind;

        SeedCells();
        SeedTelemetry();
    }

    #endregion Constructors

    #region Methods

    partial void OnIsDarkChanged(bool value)
    {
        Theme.IsDark = value;
        OnPropertyChanged(nameof(ModeLabel));
    }

    partial void OnSelectedAccentChanged(AccentHue value)
    {
        Theme.DefaultAccent = ActiveAccentKind;
        OnPropertyChanged(nameof(ActiveAccentKind));
    }

    partial void OnSelectedTierChanged(CleanJuiceTier value)
    {
        var accent = value switch
        {
            CleanJuiceTier.Pro => nameof(AccentKind.Destructive),
            CleanJuiceTier.Ultra => nameof(AccentKind.Warning),
            _ => nameof(AccentKind.Primary)
        };
        SelectedAccent = new AccentHue(accent);
        OnPropertyChanged(nameof(IsCoreSelected));
        OnPropertyChanged(nameof(IsProSelected));
        OnPropertyChanged(nameof(IsUltraSelected));
        OnPropertyChanged(nameof(TierSummary));
    }

    partial void OnPackChargePercentChanged(double value)
    {
        OnPropertyChanged(nameof(PackChargeHeadline));
        SyncCellsFromPackCharge(value);
    }

    partial void OnFastChargeEnabledChanged(bool value)
    {
        foreach (var cell in Cells)
            cell.IsFastCharge = value;
    }

    partial void OnIsChargingChanged(bool value)
    {
        OnPropertyChanged(nameof(ChargeActionLabel));
        OnPropertyChanged(nameof(ChargeStatusLabel));
    }

    private void SeedCells()
    {
        var offsets = new[] { 0.0, 1.0, -1.0, 0.0 };
        var temps = new[] { "29.9 °C", "30.1 °C", "29.8 °C", "29.9 °C" };
        for (var i = 0; i < 4; i++)
        {
            var pct = Math.Clamp(PackChargePercent + offsets[i], 0, 100);
            Cells.Add(new BatteryCellItemViewModel
            {
                CellLabel = "AA",
                ChargePercent = pct,
                ChargeText = $"{Math.Round(pct):0}%",
                TemperatureText = temps[i],
                IsFastCharge = FastChargeEnabled
            });
        }
    }

    private void SyncCellsFromPackCharge(double value)
    {
        var offsets = new[] { 0.0, 1.0, -1.0, 0.0 };
        for (var i = 0; i < Cells.Count; i++)
        {
            var pct = Math.Clamp(value + offsets[i], 0, 100);
            Cells[i].ChargePercent = pct;
            Cells[i].ChargeText = $"{Math.Round(pct):0}%";
        }
    }

    private void SeedTelemetry()
    {
        TelemetryMetrics.Add(new TelemetryMetricViewModel
        {
            Label = "CHARGE CURRENT",
            Value = "452",
            Unit = "mA",
            Subtitle = "Nominal · target 450 mA",
            IconName = nameof(CleanJuiceIcons.LightningBolt),
            ValueAccent = AccentKind.Success
        });
        TelemetryMetrics.Add(new TelemetryMetricViewModel
        {
            Label = "INPUT · 5 V USB",
            Value = "5.36",
            Unit = "V",
            Subtitle = "Nominal · 4.75–5.70 V",
            IconName = nameof(CleanJuiceIcons.UsbPlug),
            ValueAccent = AccentKind.Primary
        });
        TelemetryMetrics.Add(new TelemetryMetricViewModel
        {
            Label = "PACK VOLTAGE",
            Value = "5.40",
            Unit = "V",
            Subtitle = "Nominal · 1.350 V / cell",
            IconName = nameof(CleanJuiceIcons.BatteryCell),
            ValueAccent = AccentKind.Success
        });
        TelemetryMetrics.Add(new TelemetryMetricViewModel
        {
            Label = "PACK POWER",
            Value = "2.44",
            Unit = "W",
            Subtitle = "Nominal · thermal 29.9 °C",
            IconName = nameof(CleanJuiceIcons.Thermometer),
            ValueAccent = AccentKind.Warning
        });
    }

    #endregion Methods
}

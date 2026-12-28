using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;
using AngelSix.Themes.Prism;
using AvaloniaThemeLab.Showcase.Services;

namespace AvaloniaThemeLab.Showcase.ViewModels;

/// <summary>Selectable visual skins layered over <see cref="DefaultTheme"/>.</summary>
public enum SkinChoice { Prism, Default, Pencil }

/// <summary>Base ViewModel for one page in the Showcase gallery.</summary>
public abstract partial class ShowcasePageViewModel(
    [Property] string name,
    [Property] string group,
    [Property] string iconKey) : ViewModelBase
{
    [Observable] public partial bool IsSelected { get; set; }
    [Observable] public partial string? CollapsedTip { get; set; }
}

/// <summary>One titled navigation section in the sidebar, keeping headers outside selectable rows.</summary>
public sealed record ShowcaseNavGroup(string Title, IReadOnlyList<ShowcasePageViewModel> Items)
{
    public bool HasTitle => !string.IsNullOrEmpty(Title);
}

/// <summary>Main gallery shell: floating command bar, collapsible icon rail, global Liquid Glass &amp; finish controls, and live accent inheritance.</summary>
public sealed partial class MainWindowViewModel : ViewModelBase
{
    #region Fields

    private readonly ThemeContext? _context;
    private readonly PrismTheme? _prism;
    private readonly DefaultTheme? _default;
    private readonly PencilTheme? _pencil;
    private readonly IReadOnlyList<ShowcasePageViewModel> _allPages;
    private readonly SurfacesPageViewModel _surfacesPage;
    private readonly BenchMeterPageViewModel _benchMeterPage;

    #endregion Fields

    #region Properties

    public static IReadOnlyList<SkinChoice> SkinChoices { get; } = Enum.GetValues<SkinChoice>();

    public static IReadOnlyList<AccentHue> AccentChoices { get; } =
        [.. Enum.GetValues<AccentKind>().Where(k => k != AccentKind.Surface).Select(k => new AccentHue(k.ToString()))];

    public IReadOnlyList<ShowcasePageViewModel> VisiblePages => FilterPages(SearchText);

    public IReadOnlyList<ShowcaseNavGroup> VisibleGroups => BuildGroups(VisiblePages);

    public bool IsPrismSkin => SelectedSkin == SkinChoice.Prism;

    public bool IsPencilSkin => SelectedSkin == SkinChoice.Pencil;

    public string ModeLabel => IsDark ? "Dark" : "Light";

    public string GlassLabel => GlassEnabled ? "Glass on" : "Glass off";

    public string HeaderSubtitle => $"{SelectedSkin} · {ModeLabel} · {SelectedPage.Name}";

    public string RailToggleLabel => IsSidebarOpen ? "Collapse rail" : "Expand rail";

    public AccentKind ActiveAccentKind =>
        Enum.TryParse<AccentKind>(SelectedAccent.Name, out var kind) ? kind : AccentKind.Primary;

    #endregion Properties

    #region Observable Properties

    [Observable, NotifyPropertyChangedFor(nameof(VisiblePages)), NotifyPropertyChangedFor(nameof(VisibleGroups))]
    public partial string SearchText { get; set; } = string.Empty;

    [Observable, NotifyPropertyChangedFor(nameof(HeaderSubtitle))]
    public partial ShowcasePageViewModel SelectedPage { get; set; }

    [Observable, NotifyPropertyChangedFor(nameof(ActiveAccentKind))]
    public partial AccentHue SelectedAccent { get; set; } = new(nameof(AccentKind.Primary));

    [Observable, NotifyPropertyChangedFor(nameof(RailToggleLabel))]
    public partial bool IsSidebarOpen { get; set; } = true;

    [Observable, NotifyPropertyChangedFor(nameof(GlassLabel))]
    public partial bool GlassEnabled { get; set; } = true;

    [Observable]
    public partial bool CursorFollowEnabled { get; set; } = false;

    [Observable]
    public partial string ActiveBackdropShapeSvg { get; set; } = VectorBackdrop.DefaultCrystalSvg;

    [Observable, NotifyPropertyChangedFor(nameof(ModeLabel)), NotifyPropertyChangedFor(nameof(HeaderSubtitle))]
    public partial bool IsDark { get; set; } = true;

    [Observable, NotifyPropertyChangedFor(nameof(IsPrismSkin)), NotifyPropertyChangedFor(nameof(IsPencilSkin)), NotifyPropertyChangedFor(nameof(HeaderSubtitle))]
    public partial SkinChoice SelectedSkin { get; set; } = SkinChoice.Prism;

    #endregion Observable Properties

    #region Commands

    public IRelayCommand ToggleSidebarCommand => Command(() => IsSidebarOpen = !IsSidebarOpen);
    public IRelayCommand ToggleModeCommand => Command(() => IsDark = !IsDark);
    public IRelayCommand ToggleGlassCommand => Command(() => GlassEnabled = !GlassEnabled);
    public IRelayCommand<ShowcasePageViewModel?> SelectPageCommand => Command<ShowcasePageViewModel?>(page =>
    {
        if (page is not null) SelectedPage = page;
    });

    #endregion Commands

    #region Constructors

    public MainWindowViewModel(
        ThemeContext? context = null,
        PrismTheme? prism = null,
        DefaultTheme? standard = null,
        PencilTheme? pencil = null,
        BenchDemoDataSource? demoSource = null,
        bool autoStartDemo = true)
    {
        _context = context;
        _prism = prism;
        _default = standard;
        _pencil = pencil;

        _benchMeterPage = new BenchMeterPageViewModel(demoSource, autoStartDemo);
        _surfacesPage = new SurfacesPageViewModel(
            context,
            onGlassChanged: enabled => GlassEnabled = enabled,
            onCursorFollowChanged: enabled => CursorFollowEnabled = enabled,
            onShapeChanged: svg => ActiveBackdropShapeSvg = svg);

        _allPages =
        [
            new HomePageViewModel(),
            new ButtonsPageViewModel(),
            new FieldsPageViewModel(),
            new ListsPageViewModel(),
            _surfacesPage,
            new DepthScalePageViewModel(context),
            new ColorRampsPageViewModel(context),
            _benchMeterPage,
            new BuildStudioPageViewModel()
        ];

        SelectedPage = _benchMeterPage;
        UpdateSelectedFlags(SelectedPage);
        if (_context?.Active is DefaultTheme active)
        {
            active.IsDark = IsDark;
            active.DefaultAccent = ActiveAccentKind;
            GlassEnabled = active.LiquidGlass;
            _surfacesPage.SyncFromShell(active.LiquidGlass, active.LiquidGlassFinish, CursorFollowEnabled);
        }
    }

    #endregion Constructors

    #region Methods

    partial void OnSelectedPageChanged(ShowcasePageViewModel value) => UpdateSelectedFlags(value);

    partial void OnIsSidebarOpenChanged(bool value)
    {
        foreach (var page in _allPages)
            page.CollapsedTip = value ? null : page.Name;
    }

    private void UpdateSelectedFlags(ShowcasePageViewModel? selected)
    {
        foreach (var page in _allPages)
            page.IsSelected = ReferenceEquals(page, selected);
        _benchMeterPage.SetPageVisible(ReferenceEquals(selected, _benchMeterPage));
    }

    partial void OnIsDarkChanged(bool value)
    {
        if (_context?.Active is DefaultTheme active)
            active.IsDark = value;
    }

    partial void OnSelectedAccentChanged(AccentHue value)
    {
        if (_context?.Active is DefaultTheme active)
            active.DefaultAccent = ActiveAccentKind;
    }

    partial void OnGlassEnabledChanged(bool value)
    {
        if (_context?.Active is DefaultTheme active && active.LiquidGlass != value)
            active.LiquidGlass = value;
        _surfacesPage.SyncGlassFlag(value);
    }

    partial void OnSelectedSkinChanged(SkinChoice value)
    {
        if (_context is null)
            return;

        DefaultTheme? next = value switch
        {
            SkinChoice.Prism => _prism,
            SkinChoice.Pencil => _pencil,
            _ => _default
        };

        if (next is null || ReferenceEquals(_context.Active, next))
            return;

        if (_context.Active is DefaultTheme current)
        {
            next.IsDark = IsDark;
            next.BaseSize = current.BaseSize;
            next.DefaultAccent = ActiveAccentKind;
        }

        _context.Active = next;
        GlassEnabled = next.LiquidGlass;
        _surfacesPage.SyncFromShell(next.LiquidGlass, next.LiquidGlassFinish, CursorFollowEnabled);
    }

    private IReadOnlyList<ShowcasePageViewModel> FilterPages(string query) =>
        string.IsNullOrWhiteSpace(query)
            ? _allPages
            : _allPages.Where(p =>
                p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                p.Group.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();

    private static IReadOnlyList<ShowcaseNavGroup> BuildGroups(IReadOnlyList<ShowcasePageViewModel> pages)
    {
        var groups = new List<ShowcaseNavGroup>();
        foreach (var g in pages.GroupBy(p => p.Group))
            groups.Add(new ShowcaseNavGroup(g.Key, [.. g]));
        return groups;
    }

    #endregion Methods
}

public sealed record HighlightItem(string Eyebrow, string Title, string Description);

public sealed partial class HomePageViewModel()
    : ShowcasePageViewModel("Home", "", nameof(ThemeIconGallery.Home))
{
    public IReadOnlyList<HighlightItem> Highlights { get; } =
    [
        new("SKINS", "Prism, Default & Pencil", "One token class recolours every control, scrollbar, and ambient backdrop with zero extra tokens."),
        new("ACCENTS", "Live hue inheritance", "Pick any accent swatch in the command bar and every control, card tint, badge, and vector glow follows immediately."),
        new("WIDGETS", "Meters, Scopes & Glass", "Reusable digital multimeter readouts, interactive vector scopes, seamless GPU Liquid Glass, and hardware profiler consoles.")
    ];
}

public sealed partial class ButtonsPageViewModel()
    : ShowcasePageViewModel("Buttons & choices", "Components", nameof(ThemeIconGallery.Toggle))
{
    public static IReadOnlyList<string> Options { get; } = ["Standard", "Compact", "Comfortable"];

    [Observable] public partial bool SwitchOn { get; set; } = true;
    [Observable] public partial bool CheckOne { get; set; } = true;
    [Observable] public partial bool CheckTwo { get; set; }
    [Observable] public partial string SelectedOption { get; set; } = "Standard";
}

public sealed partial class FieldsPageViewModel()
    : ShowcasePageViewModel("Fields & inputs", "Components", nameof(ThemeIconGallery.TypeText))
{
    [Observable] public partial string SampleText { get; set; } = "AngelSix Theme Engine";
    [Observable] public partial decimal SampleNumber { get; set; } = 42;
    [Observable] public partial double SliderValue { get; set; } = 68;
}

public sealed partial class ListsPageViewModel()
    : ShowcasePageViewModel("Lists & data", "Components", nameof(ThemeIconGallery.ListBullets))
{
    public IReadOnlyList<string> Items { get; } = ["Prism Theme", "Default Theme", "Pencil Theme", "MeterDisplay Widget", "LineGraph Control", "LevelTube Meter", "VectorBackdrop Layer"];
    [Observable] public partial string SelectedItem { get; set; } = "Prism Theme";
}

public sealed partial class SurfacesPageViewModel(
    ThemeContext? context = null,
    Action<bool>? onGlassChanged = null,
    Action<bool>? onCursorFollowChanged = null,
    Action<string>? onShapeChanged = null)
    : ShowcasePageViewModel("Surfaces", "Effects", nameof(ThemeIconGallery.Droplet))
{
    private bool _syncing;

    public static IReadOnlyList<GlassFinish> Finishes { get; } = Enum.GetValues<GlassFinish>();
    public static IReadOnlyList<string> BackdropShapes { get; } = ["Crystal", "Hexagon", "Diamond"];

    public string ActiveShapeSvg => SelectedShape switch
    {
        "Hexagon" => VectorBackdrop.HexagonSvg,
        "Diamond" => VectorBackdrop.DiamondSvg,
        _ => VectorBackdrop.DefaultCrystalSvg
    };

    [Observable] public partial GlassFinish SelectedFinish { get; set; } = GlassFinish.Liquid;
    [Observable, NotifyPropertyChangedFor(nameof(ActiveShapeSvg))] public partial string SelectedShape { get; set; } = "Crystal";
    [Observable] public partial bool GlassActive { get; set; } = true;
    [Observable] public partial bool CursorFollow { get; set; } = false;
    [Observable] public partial double SignalGain { get; set; } = 64;

    public IRelayCommand ToggleGlassCommand => Command(() => GlassActive = !GlassActive);

    public void SyncFromShell(bool glassEnabled, GlassFinish finish, bool cursorFollow)
    {
        _syncing = true;
        GlassActive = glassEnabled;
        SelectedFinish = finish;
        CursorFollow = cursorFollow;
        _syncing = false;
    }

    public void SyncGlassFlag(bool glassEnabled)
    {
        if (GlassActive == glassEnabled) return;
        _syncing = true;
        GlassActive = glassEnabled;
        _syncing = false;
    }

    partial void OnGlassActiveChanged(bool value)
    {
        if (_syncing) return;
        if (context?.Active is DefaultTheme active)
            active.LiquidGlass = value;
        onGlassChanged?.Invoke(value);
    }

    partial void OnSelectedFinishChanged(GlassFinish value)
    {
        if (_syncing) return;
        if (context?.Active is DefaultTheme active)
            active.LiquidGlassFinish = value;
    }

    partial void OnSelectedShapeChanged(string value)
    {
        if (_syncing) return;
        onShapeChanged?.Invoke(ActiveShapeSvg);
    }

    partial void OnCursorFollowChanged(bool value)
    {
        if (_syncing) return;
        onCursorFollowChanged?.Invoke(value);
    }
}

public sealed partial class DepthScalePageViewModel(ThemeContext? context = null)
    : ShowcasePageViewModel("Depth & scale", "Effects", nameof(ThemeIconGallery.Sliders))
{
    public string BaseSizeLabel => $"Scale · {BaseSize:0.00}× (proportionally scales fonts, spacing, radii, and controls)";

    [Observable, NotifyPropertyChangedFor(nameof(BaseSizeLabel))]
    public partial double BaseSize { get; set; } = 1.0;

    public IRelayCommand PresetCompactCommand => Command(() => BaseSize = 0.90);
    public IRelayCommand PresetStandardCommand => Command(() => BaseSize = 1.00);
    public IRelayCommand PresetComfortableCommand => Command(() => BaseSize = 1.10);

    partial void OnBaseSizeChanged(double value)
    {
        if (context?.Active is DefaultTheme active)
            active.BaseSize = Math.Clamp(value, 0.85, 1.15);
    }
}

public sealed record AccentPaletteItem(string Name, string Role, AccentKind Kind);

public sealed partial class ColorRampsPageViewModel(ThemeContext? context = null)
    : ShowcasePageViewModel("Color ramps", "Effects", nameof(ThemeIconGallery.Sparkles))
{
    public IReadOnlyList<AccentPaletteItem> SemanticHues { get; } =
    [
        new("Primary", "Brand & primary actions", AccentKind.Primary),
        new("Info", "Secondary telemetry & hints", AccentKind.Info),
        new("Success", "In-spec & verified states", AccentKind.Success),
        new("Warning", "Drift & caution signals", AccentKind.Warning),
        new("Error", "Faults & validation", AccentKind.Error),
        new("Destructive", "Dangerous operations", AccentKind.Destructive),
        new("Subtle", "Low-emphasis highlights", AccentKind.Subtle),
        new("Favourite", "Pinned & starred badges", AccentKind.Favourite)
    ];

    public string AnimationLabel => $"Animation · {AnimationMs:0} ms";
    public string HoverLabel => $"Hover scale · {HoverScale:0.00}×";

    [Observable, NotifyPropertyChangedFor(nameof(AnimationLabel))]
    public partial double AnimationMs { get; set; } = 150;

    [Observable, NotifyPropertyChangedFor(nameof(HoverLabel))]
    public partial double HoverScale { get; set; } = 1.025;

    partial void OnAnimationMsChanged(double value)
    {
        if (context?.Active is DefaultTheme active) active.Animation = value;
    }

    partial void OnHoverScaleChanged(double value)
    {
        if (context?.Active is DefaultTheme active) active.HoverScale = value;
    }
}

public sealed partial class ProbePointViewModel : ViewModelBase
{
    private readonly IReadOnlyDictionary<string, IReadOnlyList<double>> _waveforms;
    private readonly IReadOnlyList<double> _secondaryWaveform;

    public string Code { get; }
    public string Name { get; }
    public string Mode { get; }
    public string Unit { get; }
    public string RangeText { get; }
    public double Nominal { get; }
    public double BarMaximum { get; }
    public double ReadingValue { get; }
    public double MinValue { get; }
    public double AvgValue { get; }
    public double MaxValue { get; }
    public bool WithinTolerance { get; }
    public GraphStyle PreferredStyle { get; }
    public AccentKind StatusAccent => WithinTolerance ? AccentKind.Success : AccentKind.Warning;
    public string ReadingText => ReadingValue.ToString("0.000", CultureInfo.InvariantCulture);
    public string ShortValueText => $"{ReadingValue.ToString("0.00", CultureInfo.InvariantCulture)} {Unit}";
    public string ToleranceText => WithinTolerance ? "IN SPEC" : "DRIFT";
    public string MinText => $"{MinValue.ToString("0.000", CultureInfo.InvariantCulture)} {Unit}";
    public string AvgText => $"{AvgValue.ToString("0.000", CultureInfo.InvariantCulture)} {Unit}";
    public string MaxText => $"{MaxValue.ToString("0.000", CultureInfo.InvariantCulture)} {Unit}";
    public string DeltaText => $"{(ReadingValue - Nominal >= 0 ? "+" : "")}{(ReadingValue - Nominal).ToString("0.000", CultureInfo.InvariantCulture)} {Unit} vs {Nominal.ToString("0.00", CultureInfo.InvariantCulture)}";
    public double LevelFraction => BarMaximum > 0 ? Math.Clamp(ReadingValue / BarMaximum, 0.0, 1.0) : 0.0;
    public IReadOnlyList<double> Sparkline => _waveforms["10ms"];
    public IReadOnlyList<double> SecondaryWaveform => _secondaryWaveform;

    public ProbePointViewModel(
        string code,
        string name,
        string mode,
        string unit,
        string rangeText,
        double nominal,
        double barMaximum,
        bool withinTolerance,
        GraphStyle preferredStyle,
        IReadOnlyDictionary<string, IReadOnlyList<double>> waveforms,
        IReadOnlyList<double> secondaryWaveform)
    {
        Code = code;
        Name = name;
        Mode = mode;
        Unit = unit;
        RangeText = rangeText;
        Nominal = nominal;
        BarMaximum = barMaximum;
        WithinTolerance = withinTolerance;
        PreferredStyle = preferredStyle;
        _waveforms = waveforms;
        _secondaryWaveform = secondaryWaveform;

        var active = waveforms["10ms"];
        ReadingValue = active[^1];
        MinValue = active.Min();
        AvgValue = active.Average();
        MaxValue = active.Max();
    }

    public IReadOnlyList<double> WaveformFor(string timebase) =>
        _waveforms.TryGetValue(timebase, out var w) ? w : Sparkline;
}

public sealed partial class BenchMeterPageViewModel : ShowcasePageViewModel
{
    private readonly BenchDemoDataSource _demoSource;
    private bool _isPageVisible = true;

    public static IReadOnlyList<string> MeterModes { get; } = ["DC V", "AC V", "Diode", "mA", "Ohm", "Hz"];
    public static IReadOnlyList<string> Timebases { get; } = ["1ms", "10ms", "100ms", "1s"];
    public static IReadOnlyList<GraphStyle> GraphStyles { get; } = [GraphStyle.Smooth, GraphStyle.Bars, GraphStyle.Dots, GraphStyle.Step];

    public IReadOnlyList<ProbePointViewModel> Probes { get; }
    public string ProbeCountText => $"{Probes.Count} test points";
    public string MeterModeLabel => $"{SelectedMode} · {(HoldActive ? "HOLD" : LiveStreaming ? "LIVE AUTO" : "STATIC")}{(RelativeMode ? " · REL Δ" : "")}";
    public double CurrentReadingValue => LiveReading ?? SelectedProbe.ReadingValue;
    public string DisplayReading => RelativeMode
        ? (CurrentReadingValue - SelectedProbe.Nominal).ToString("+0.000;-0.000;0.000", CultureInfo.InvariantCulture)
        : CurrentReadingValue.ToString("0.000", CultureInfo.InvariantCulture);
    public string ShortLiveValueText => $"{CurrentReadingValue.ToString("0.00", CultureInfo.InvariantCulture)} {SelectedProbe.Unit}";
    public double LiveLevelFraction => SelectedProbe.BarMaximum > 0 ? Math.Clamp(CurrentReadingValue / SelectedProbe.BarMaximum, 0.0, 1.0) : 0.0;
    public IReadOnlyList<double> ActiveWaveform => LiveWaveform ?? SelectedProbe.WaveformFor(SelectedTimebase);
    public IReadOnlyList<double> ActiveSecondaryWaveform => SelectedProbe.SecondaryWaveform;
    public string ScopeSubtitle => $"{SelectedProbe.Name} · {SelectedTimebase}/div · {SelectedGraphStyle}";
    public string ScopeWindowLabel => $"{SelectedTimebase}/div · {ActiveWaveform.Count} pts";
    public double LoadLevel => Math.Clamp(0.28 + LiveLevelFraction * 0.58, 0.12, 0.96);
    public string LoadValueText => $"{Math.Round(LoadLevel * 24.0, 1).ToString("0.0", CultureInfo.InvariantCulture)} W";

    [Observable, NotifyPropertyChangedFor(nameof(ActiveWaveform))]
    public partial IReadOnlyList<double>? LiveWaveform { get; set; }

    [Observable, NotifyPropertyChangedFor(nameof(CurrentReadingValue)), NotifyPropertyChangedFor(nameof(DisplayReading)), NotifyPropertyChangedFor(nameof(ShortLiveValueText)), NotifyPropertyChangedFor(nameof(LiveLevelFraction)), NotifyPropertyChangedFor(nameof(LoadLevel)), NotifyPropertyChangedFor(nameof(LoadValueText))]
    public partial double? LiveReading { get; set; }

    [Observable, NotifyPropertyChangedFor(nameof(ActiveWaveform)), NotifyPropertyChangedFor(nameof(ActiveSecondaryWaveform)), NotifyPropertyChangedFor(nameof(ScopeSubtitle)), NotifyPropertyChangedFor(nameof(ScopeWindowLabel)), NotifyPropertyChangedFor(nameof(CurrentReadingValue)), NotifyPropertyChangedFor(nameof(DisplayReading)), NotifyPropertyChangedFor(nameof(ShortLiveValueText)), NotifyPropertyChangedFor(nameof(LiveLevelFraction)), NotifyPropertyChangedFor(nameof(LoadLevel)), NotifyPropertyChangedFor(nameof(LoadValueText))]
    public partial ProbePointViewModel SelectedProbe { get; set; }

    [Observable, NotifyPropertyChangedFor(nameof(MeterModeLabel))]
    public partial string SelectedMode { get; set; } = "DC V";

    [Observable, NotifyPropertyChangedFor(nameof(ActiveWaveform)), NotifyPropertyChangedFor(nameof(ScopeSubtitle)), NotifyPropertyChangedFor(nameof(ScopeWindowLabel))]
    public partial string SelectedTimebase { get; set; } = "10ms";

    [Observable, NotifyPropertyChangedFor(nameof(ScopeSubtitle))]
    public partial GraphStyle SelectedGraphStyle { get; set; } = GraphStyle.Smooth;

    [Observable, NotifyPropertyChangedFor(nameof(MeterModeLabel))]
    public partial bool HoldActive { get; set; }

    [Observable, NotifyPropertyChangedFor(nameof(MeterModeLabel)), NotifyPropertyChangedFor(nameof(DisplayReading))]
    public partial bool RelativeMode { get; set; }

    [Observable, NotifyPropertyChangedFor(nameof(MeterModeLabel))]
    public partial bool LiveStreaming { get; set; }

    public BenchMeterPageViewModel(BenchDemoDataSource? demoSource = null, bool autoStartDemo = true)
        : base("Bench meter", "Showcase", nameof(ThemeIconGallery.Chart))
    {
        _demoSource = demoSource ?? new BenchDemoDataSource();
        Probes =
        [
            BuildWaveProbe("TP1", "3.3V Logic Rail", "DC V", "V", "0 – 5.00 V", 3.30, 5.0, true, GraphStyle.Smooth,
                i => 3.302 + Math.Sin(i * 0.42) * 0.014 + Math.Cos(i * 0.19) * 0.009 + (i / 31.0) * 0.010),
            BuildWaveProbe("TP2", "12V AC Ripple", "AC V", "V", "0 – 18.0 V", 12.00, 18.0, true, GraphStyle.Smooth,
                i => 12.00 + Math.Sin(i * 0.62) * 1.45 + Math.Sin(i * 1.24) * 0.18),
            BuildWaveProbe("TP3", "Si Diode Forward", "Diode", "V", "0 – 1.20 V", 0.65, 1.2, true, GraphStyle.Dots,
                i => 0.12 + 0.56 * (1.0 - Math.Exp(-i / 7.5)) + Math.Sin(i * 0.35) * 0.008),
            BuildWaveProbe("TP4", "Current Shunt", "mA", "mA", "0 – 500 mA", 240.0, 500.0, true, GraphStyle.Bars,
                i => 210.0 + 48.0 * (0.5 + 0.5 * Math.Sin(i * 0.48 - 0.6)) + (i % 4 == 0 ? 12.0 : 0.0)),
            BuildWaveProbe("TP5", "1kHz Clock Out", "Hz", "Hz", "0 – 2.00 kHz", 1000.0, 2000.0, true, GraphStyle.Step,
                i => (i / 4) % 2 == 0 ? 1004.5 : 995.5),
            BuildWaveProbe("TP6", "Coil Resistance", "Ohm", "Ω", "0 – 100 Ω", 47.0, 100.0, false, GraphStyle.Smooth,
                i => 46.6 + 0.95 * Math.Sin(i * 0.28) + (i / 31.0) * 0.45)
        ];
        SelectedProbe = Probes[0];

        _demoSource.Tick += OnDemoTick;
        if (autoStartDemo)
            LiveStreaming = true;
    }

    public void SetPageVisible(bool visible)
    {
        _isPageVisible = visible;
        SyncTimer();
    }

    partial void OnLiveStreamingChanged(bool value)
    {
        if (!value)
        {
            LiveWaveform = null;
            LiveReading = null;
        }
        SyncTimer();
    }

    partial void OnSelectedModeChanged(string value)
    {
        var match = Probes.FirstOrDefault(p => string.Equals(p.Mode, value, StringComparison.Ordinal));
        if (match is not null && !ReferenceEquals(match, SelectedProbe))
            SelectedProbe = match;
    }

    partial void OnSelectedProbeChanged(ProbePointViewModel value)
    {
        LiveWaveform = null;
        LiveReading = null;
        if (!string.Equals(SelectedMode, value.Mode, StringComparison.Ordinal))
            SelectedMode = value.Mode;
        SelectedGraphStyle = value.PreferredStyle;
    }

    partial void OnSelectedTimebaseChanged(string value)
    {
        LiveWaveform = null;
        LiveReading = null;
    }

    private void SyncTimer()
    {
        if (_isPageVisible && LiveStreaming)
            _demoSource.Start();
        else
            _demoSource.Stop();
    }

    private void OnDemoTick(int step)
    {
        if (HoldActive || !_isPageVisible)
            return;

        var baseline = SelectedProbe.WaveformFor(SelectedTimebase);
        var (wave, latest) = BenchDemoDataSource.NextFrame(LiveWaveform ?? baseline, baseline, step);
        LiveWaveform = wave;
        LiveReading = latest;
    }

    private static ProbePointViewModel BuildWaveProbe(
        string code, string name, string mode, string unit, string rangeText,
        double nominal, double barMax, bool inSpec, GraphStyle preferredStyle, Func<int, double> generator)
    {
        const int count = 32;
        var ms10 = Enumerable.Range(0, count).Select(generator).ToArray();
        var ms1 = Enumerable.Range(0, count).Select(i => generator((i * 2) % count)).ToArray();
        var ms100 = Enumerable.Range(0, count).Select(i => (ms10[i] + ms10[Math.Max(0, i - 1)]) * 0.5).ToArray();
        var s1 = Enumerable.Range(0, count).Select(i => nominal + (ms10[i] - nominal) * 0.65).ToArray();
        var secondary = Enumerable.Range(0, count)
            .Select(i => 0.35 + 0.30 * Math.Sin(i * 0.31 + 0.8) + 0.15 * Math.Cos(i * 0.17))
            .ToArray();

        return new ProbePointViewModel(code, name, mode, unit, rangeText, nominal, barMax, inSpec, preferredStyle,
            new Dictionary<string, IReadOnlyList<double>>
            {
                ["1ms"] = ms1,
                ["10ms"] = ms10,
                ["100ms"] = ms100,
                ["1s"] = s1
            },
            secondary);
    }
}

public sealed partial class FlashSlotViewModel : ViewModelBase
{
    public string SlotCode { get; }
    public string TargetName { get; }
    public string CheckSummary { get; }
    public string StatusBadge { get; }
    public AccentKind StatusAccent { get; }
    public double Completion { get; }

    [Observable] public partial bool IsArmed { get; set; }

    public FlashSlotViewModel(string slotCode, string targetName, string checkSummary, string statusBadge, AccentKind statusAccent, double completion, bool armed)
    {
        SlotCode = slotCode;
        TargetName = targetName;
        CheckSummary = checkSummary;
        StatusBadge = statusBadge;
        StatusAccent = statusAccent;
        Completion = completion;
        IsArmed = armed;
    }
}

public sealed partial class BuildStudioPageViewModel : ShowcasePageViewModel
{
    public IReadOnlyList<FlashSlotViewModel> Slots { get; }
    public IReadOnlyList<double> PowerProfileSeries { get; } =
        [42, 68, 124, 185, 240, 228, 196, 162, 148, 210, 265, 242, 188, 134, 92, 64];
    public IReadOnlyList<string> DiagnosticLog { get; } =
    [
        "[17:12:04] SWD probe connected @ 4.0 MHz · STM32H743 rev V",
        "[17:12:05] Verified ECDSA-P256 bootloader signature (SHA-256 OK)",
        "[17:12:07] Slot B1–B3 rail power-on current within 240 mA envelope",
        "[17:12:09] SPI NOR flash CRC32 matched release image #482"
    ];

    public string TargetBoard => "STM32H7 · Rev B";
    public string TargetDetail => "4-channel SWD gang programmer";
    public string FirmwareImage => "v4.8.2-signed";
    public string FirmwareDetail => "657 KB · CRC32 verified";
    public string PassRate => "98.6% pass";
    public string PassDetail => "142 of 144 boards this shift";

    [Observable] public partial string LastActionMessage { get; set; } = "Idle · 3 of 4 slots armed for batch flash.";

    public IRelayCommand VerifyCommand => Command(() => LastActionMessage = "Running HIL boundary-scan & rail checks across armed slots…");
    public IRelayCommand FlashCommand => Command(() => LastActionMessage = "Flashing v4.8.2-signed at 4 MHz SWD across armed slots…");
    public IRelayCommand ExportCommand => Command(() => LastActionMessage = "Exported signed firmware bundle + production test report.");

    public BuildStudioPageViewModel() : base("Build studio", "Showcase", nameof(ThemeIconGallery.Home))
    {
        Slots =
        [
            new("B1", "Main Controller PCB", "3.3V · 184 mA · SWD OK", "VERIFIED", AccentKind.Success, 100, true),
            new("B2", "Motor Driver Rev C", "12V · 246 mA · CAN OK", "FLASHING", AccentKind.Info, 76, true),
            new("B3", "Sensor Mezzanine", "3.3V · 62 mA · ADC Cal", "QUEUED", AccentKind.Warning, 35, true),
            new("B4", "Spare Test Fixture", "No target detected", "EMPTY", AccentKind.Neutral, 0, false)
        ];
    }
}
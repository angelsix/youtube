using System;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;

namespace AngelSix.Themes.CleanJuice;

/// <summary>Reusable CleanJuice hero and viewport underlay rendering a subtle engineering grid, dual-tone cyber radial glow washes, a receding retro perspective cyber-grid floor, and subtle theme-colored lightning arcs.</summary>
public sealed partial class CleanJuiceBackdrop : IllustratedLayer
{
    #region Fields

    private readonly TimeProvider _clock;
    private DispatcherTimer? _timer;
    private long _lastTick;
    private double _elapsedSeconds;
    private bool _isAttached;

    #endregion Fields

    #region Properties

    /// <summary>Animation speed multiplier; set to 0 for a deterministic static render.</summary>
    [Styled(AffectsRender = true, Default = 1.0)]
    public partial double MotionSpeed { get; set; }

    /// <summary>Whether the receding perspective cyber-grid floor is rendered along the lower viewport.</summary>
    [Styled(AffectsRender = true, Default = true)]
    public partial bool ShowPerspectiveGrid { get; set; }

    /// <summary>Whether the subtle upper engineering grid is rendered behind content.</summary>
    [Styled(AffectsRender = true, Default = true)]
    public partial bool ShowEngineeringGrid { get; set; }

    /// <summary>Whether subtle animated energy lightning arcs are rendered near the margins.</summary>
    [Styled(AffectsRender = true, Default = true)]
    public partial bool ShowLightning { get; set; }

    /// <summary>Deterministic layout seed controlling lightning arc geometry.</summary>
    [Styled(AffectsRender = true, Default = 7)]
    public partial int Seed { get; set; }

    /// <summary>Number of perspective grid columns spanning the floor.</summary>
    [Styled(AffectsRender = true, Default = 16)]
    public partial int GridDensity { get; set; }

    /// <summary>Current elapsed animation time in seconds (exposed for deterministic testing).</summary>
    public double ElapsedSeconds => _elapsedSeconds;

    #endregion Properties

    #region Constructors

    public CleanJuiceBackdrop() : this(TimeProvider.System) { }

    public CleanJuiceBackdrop(TimeProvider clock)
    {
        _clock = clock ?? TimeProvider.System;
        IsHitTestVisible = false;
        AttachedToVisualTree += OnBackdropAttached;
        DetachedFromVisualTree += OnBackdropDetached;
    }

    #endregion Constructors

    #region Methods

    /// <summary>Advances the animation phase deterministically by the given number of seconds and requests a repaint.</summary>
    public void AdvancePhase(double seconds)
    {
        if (seconds <= 0)
            return;

        _elapsedSeconds += seconds * Math.Max(0, MotionSpeed);
        InvalidateVisual();
    }

    private void OnMotionSpeedChanged() => UpdateTimerState();

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsVisibleProperty)
            UpdateTimerState();
    }

    protected override void OnPaletteChanged() => InvalidateVisual();

    private void OnBackdropAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        _isAttached = true;
        UpdateTimerState();
    }

    private void OnBackdropDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        _isAttached = false;
        StopTimer();
    }

    private void UpdateTimerState()
    {
        if (_isAttached && IsVisible && MotionSpeed > 0)
        {
            if (_timer is null)
            {
                _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
                _timer.Tick += OnTimerTick;
            }

            if (!_timer.IsEnabled)
            {
                _lastTick = _clock.GetTimestamp();
                _timer.Start();
            }
        }
        else
        {
            StopTimer();
        }
    }

    private void StopTimer()
    {
        if (_timer is not null)
        {
            _timer.Stop();
            _timer.Tick -= OnTimerTick;
            _timer = null;
        }
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (!IsVisible || MotionSpeed <= 0)
        {
            StopTimer();
            return;
        }

        var now = _clock.GetTimestamp();
        var dt = Math.Clamp(_clock.GetElapsedTime(_lastTick, now).TotalSeconds, 0.001, 0.1);
        _lastTick = now;
        _elapsedSeconds += dt * MotionSpeed;
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        var width = Bounds.Width;
        var height = Bounds.Height;
        if (width <= 1 || height <= 1)
            return;

        var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
        var isDark = theme.EffectiveIsDark;
        var primary = Palette.Primary[0].A > 0 ? Palette.Primary[0] : theme.AccentPrimary;
        var secondary = theme.AccentSubtle.A > 0 ? theme.AccentSubtle : theme.AccentSuccess;
        var area = new Rect(0, 0, width, height);

        using var clip = context.PushClip(area);

        DrawAmbientEnergyWash(context, width, height, primary, secondary, isDark);

        if (ShowEngineeringGrid)
            DrawEngineeringGrid(context, width, height, primary, isDark);

        if (ShowPerspectiveGrid)
            DrawPerspectiveFloor(context, width, height, primary, isDark);

        if (ShowLightning)
            DrawLightningArcs(context, width, height, primary, theme.AccentDestructive, isDark);
    }

    private static void DrawAmbientEnergyWash(DrawingContext context, double width, double height, Color primary, Color violet, bool isDark)
    {
        // Matches cleanjuice-bridge body radial gradients: cyan at 85% -10%, violet at -10% 110%.
        var topGlow = new RadialGradientBrush
        {
            Center = new RelativePoint(0.85, 0.0, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.85, 0.0, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.55, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.42, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Color.FromArgb(isDark ? (byte)30 : (byte)18, primary.R, primary.G, primary.B), 0),
                new GradientStop(Color.FromArgb(0, primary.R, primary.G, primary.B), 1)
            ]
        };
        context.FillRectangle(topGlow, new Rect(0, 0, width, height));

        var bottomGlow = new RadialGradientBrush
        {
            Center = new RelativePoint(0.05, 1.0, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.05, 1.0, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.48, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.42, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Color.FromArgb(isDark ? (byte)24 : (byte)14, violet.R, violet.G, violet.B), 0),
                new GradientStop(Color.FromArgb(0, violet.R, violet.G, violet.B), 1)
            ]
        };
        context.FillRectangle(bottomGlow, new Rect(0, 0, width, height));
    }

    private static void DrawEngineeringGrid(DrawingContext context, double width, double height, Color primary, bool isDark)
    {
        // Faint 28px engineering grid matching cleanjuice-bridge's bg-grid utility.
        const double step = 28.0;
        var alpha = isDark ? (byte)12 : (byte)12;
        var pen = new Pen(new SolidColorBrush(Color.FromArgb(alpha, primary.R, primary.G, primary.B)), 1.0);
        var geom = new StreamGeometry();
        using (var gc = geom.Open())
        {
            for (var x = step; x < width; x += step)
            {
                gc.BeginFigure(new Point(x, 0), false);
                gc.LineTo(new Point(x, height));
                gc.EndFigure(false);
            }

            for (var y = step; y < height; y += step)
            {
                gc.BeginFigure(new Point(0, y), false);
                gc.LineTo(new Point(width, y));
                gc.EndFigure(false);
            }
        }

        context.DrawGeometry(null, pen, geom);
    }

    private void DrawPerspectiveFloor(DrawingContext context, double width, double height, Color primary, bool isDark)
    {
        // Receding retro perspective grid floor inspired by cleanjuice.retrosix.co.uk .power-hero-floor.
        var horizonY = height * 0.62;
        var floorHeight = height - horizonY;
        if (floorHeight <= 8)
            return;

        var vanishX = width * 0.5;
        var cols = Math.Clamp(GridDensity, 8, 32);
        var halfCols = cols / 2;

        // Soft horizon glow band
        var horizonBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Color.FromArgb(0, primary.R, primary.G, primary.B), 0),
                new GradientStop(Color.FromArgb(isDark ? (byte)32 : (byte)18, primary.R, primary.G, primary.B), 0.14),
                new GradientStop(Color.FromArgb(0, primary.R, primary.G, primary.B), 1)
            ]
        };
        context.FillRectangle(horizonBrush, new Rect(0, horizonY - 2, width, floorHeight + 2));

        var rayPen = new Pen(new SolidColorBrush(Color.FromArgb(isDark ? (byte)76 : (byte)46, primary.R, primary.G, primary.B)), 1.0);
        var rays = new StreamGeometry();
        using (var gc = rays.Open())
        {
            for (var i = -halfCols; i <= halfCols; i++)
            {
                var norm = i / (double)halfCols;
                var topX = vanishX + norm * width * 0.30;
                var bottomX = vanishX + norm * width * 1.25;
                gc.BeginFigure(new Point(topX, horizonY), false);
                gc.LineTo(new Point(bottomX, height));
                gc.EndFigure(false);
            }
        }

        var fadeMask = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Colors.Transparent, 0),
                new GradientStop(Color.FromArgb(205, 0, 0, 0), 0.32),
                new GradientStop(Colors.Black, 1)
            ]
        };

        using (context.PushOpacityMask(fadeMask, new Rect(0, horizonY, width, floorHeight)))
        {
            context.DrawGeometry(null, rayPen, rays);

            const int rowCount = 10;
            var scroll = (_elapsedSeconds * 0.38) % 1.0;
            for (var r = 0; r < rowCount; r++)
            {
                var t = (r + scroll) / rowCount;
                var perspective = t * t;
                var y = horizonY + perspective * floorHeight;
                var lineAlpha = (byte)Math.Clamp((isDark ? 102 : 62) * (0.25 + 0.75 * perspective), 14, 130);
                var rowPen = new Pen(new SolidColorBrush(Color.FromArgb(lineAlpha, primary.R, primary.G, primary.B)), 1.0 + perspective * 0.55);
                context.DrawLine(rowPen, new Point(0, y), new Point(width, y));
            }
        }

        // Crisp horizon energy seam
        var horizonPen = new Pen(new SolidColorBrush(Color.FromArgb(isDark ? (byte)96 : (byte)56, primary.R, primary.G, primary.B)), 1.0);
        context.DrawLine(horizonPen, new Point(0, horizonY), new Point(width, horizonY));
    }

    private void DrawLightningArcs(DrawingContext context, double width, double height, Color primary, Color fastPink, bool isDark)
    {
        var horizonY = height * 0.62;
        var pulseA = 0.60 + 0.40 * Math.Sin(_elapsedSeconds * 2.4 + Seed);
        var pulseB = 0.50 + 0.50 * Math.Sin(_elapsedSeconds * 3.1 + Seed * 1.7 + 1.2);

        // Two subtle branched energy arcs along left/right margins that frame content without obscuring text.
        DrawEnergyBolt(context, new Point(width * 0.92, height * 0.06), new Point(width * 0.80, horizonY * 0.90), primary, pulseA, Seed, isDark);
        DrawEnergyBolt(context, new Point(width * 0.08, horizonY * 0.18), new Point(width * 0.18, horizonY * 0.94), fastPink, pulseB, Seed + 19, isDark);
    }

    private static void DrawEnergyBolt(DrawingContext context, Point start, Point end, Color color, double intensity, int seed, bool isDark)
    {
        const int segments = 8;
        var geom = new StreamGeometry();
        using (var gc = geom.Open())
        {
            gc.BeginFigure(start, false);
            for (var i = 1; i < segments; i++)
            {
                var t = i / (double)segments;
                var bx = start.X + (end.X - start.X) * t;
                var by = start.Y + (end.Y - start.Y) * t;
                var jitter = Math.Sin(seed * 13.7 + i * 4.3) * 24.0 * Math.Sin(t * Math.PI);
                gc.LineTo(new Point(bx + jitter, by));
            }

            gc.LineTo(end);
            gc.EndFigure(false);
        }

        var haloAlpha = (byte)Math.Clamp((isDark ? 56 : 30) * intensity, 10, 80);
        var coreAlpha = (byte)Math.Clamp((isDark ? 145 : 85) * intensity, 24, 175);

        context.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromArgb(haloAlpha, color.R, color.G, color.B)), 6.0, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), geom);
        context.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromArgb(coreAlpha, color.R, color.G, color.B)), 1.5, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), geom);
    }

    #endregion Methods
}

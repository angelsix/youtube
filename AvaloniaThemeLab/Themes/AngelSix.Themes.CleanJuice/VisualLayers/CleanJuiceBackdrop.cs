using System;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;

namespace AngelSix.Themes.CleanJuice;

/// <summary>Reusable CleanJuice hero and viewport underlay rendering a faint engineering grid, a receding retro perspective cyber-grid floor, and subtle theme-colored animated lightning arcs.</summary>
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

    /// <summary>Whether subtle animated energy lightning arcs are rendered near the horizon.</summary>
    [Styled(AffectsRender = true, Default = true)]
    public partial bool ShowLightning { get; set; }

    /// <summary>Deterministic layout seed controlling lightning arc geometry.</summary>
    [Styled(AffectsRender = true, Default = 7)]
    public partial int Seed { get; set; }

    /// <summary>Number of perspective grid columns spanning the floor.</summary>
    [Styled(AffectsRender = true, Default = 14)]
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
        var secondary = Palette.Secondary[0].A > 0 ? Palette.Secondary[0] : theme.AccentSuccess;
        var area = new Rect(0, 0, width, height);

        using var clip = context.PushClip(area);

        DrawAmbientEnergyWash(context, width, height, primary, secondary, isDark);

        if (ShowEngineeringGrid)
            DrawEngineeringGrid(context, width, height, primary, isDark);

        if (ShowPerspectiveGrid)
            DrawPerspectiveFloor(context, width, height, primary, isDark);

        if (ShowLightning)
            DrawLightningArcs(context, width, height, primary, secondary, isDark);
    }

    private static void DrawAmbientEnergyWash(DrawingContext context, double width, double height, Color primary, Color secondary, bool isDark)
    {
        var topGlow = new RadialGradientBrush
        {
            Center = new RelativePoint(0.84, 0.06, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.84, 0.06, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.55, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.45, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Color.FromArgb(isDark ? (byte)34 : (byte)22, primary.R, primary.G, primary.B), 0),
                new GradientStop(Color.FromArgb(0, primary.R, primary.G, primary.B), 1)
            ]
        };
        context.FillRectangle(topGlow, new Rect(0, 0, width, height));

        var bottomGlow = new RadialGradientBrush
        {
            Center = new RelativePoint(0.14, 0.92, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.14, 0.92, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.50, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.40, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Color.FromArgb(isDark ? (byte)24 : (byte)16, secondary.R, secondary.G, secondary.B), 0),
                new GradientStop(Color.FromArgb(0, secondary.R, secondary.G, secondary.B), 1)
            ]
        };
        context.FillRectangle(bottomGlow, new Rect(0, 0, width, height));
    }

    private static void DrawEngineeringGrid(DrawingContext context, double width, double height, Color primary, bool isDark)
    {
        const double step = 32.0;
        var alpha = isDark ? (byte)16 : (byte)14;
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
        var horizonY = height * 0.64;
        var floorHeight = height - horizonY;
        if (floorHeight <= 8)
            return;

        var vanishX = width * 0.5;
        var cols = Math.Clamp(GridDensity, 6, 32);
        var halfCols = cols / 2;

        // Subtle horizon glow band
        var horizonBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Color.FromArgb(0, primary.R, primary.G, primary.B), 0),
                new GradientStop(Color.FromArgb(isDark ? (byte)28 : (byte)18, primary.R, primary.G, primary.B), 0.12),
                new GradientStop(Color.FromArgb(0, primary.R, primary.G, primary.B), 1)
            ]
        };
        context.FillRectangle(horizonBrush, new Rect(0, horizonY - 2, width, floorHeight + 2));

        // Perspective radial lines converging toward the horizon vanishing point
        var rayPen = new Pen(new SolidColorBrush(Color.FromArgb(isDark ? (byte)64 : (byte)42, primary.R, primary.G, primary.B)), 1.0);
        var rays = new StreamGeometry();
        using (var gc = rays.Open())
        {
            for (var i = -halfCols; i <= halfCols; i++)
            {
                var norm = i / (double)halfCols;
                var topX = vanishX + norm * width * 0.34;
                var bottomX = vanishX + norm * width * 1.15;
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
                new GradientStop(Color.FromArgb(190, 0, 0, 0), 0.35),
                new GradientStop(Colors.Black, 1)
            ]
        };

        using (context.PushOpacityMask(fadeMask, new Rect(0, horizonY, width, floorHeight)))
        {
            context.DrawGeometry(null, rayPen, rays);

            // Perspective-spaced horizontal scan rows scrolling gently forward
            const int rowCount = 9;
            var scroll = (_elapsedSeconds * 0.35) % 1.0;
            for (var r = 0; r < rowCount; r++)
            {
                var t = (r + scroll) / rowCount;
                var perspective = t * t;
                var y = horizonY + perspective * floorHeight;
                var lineAlpha = (byte)Math.Clamp((isDark ? 92 : 58) * (0.25 + 0.75 * perspective), 12, 120);
                var rowPen = new Pen(new SolidColorBrush(Color.FromArgb(lineAlpha, primary.R, primary.G, primary.B)), 1.0 + perspective * 0.5);
                context.DrawLine(rowPen, new Point(0, y), new Point(width, y));
            }
        }

        // Crisp horizon hairline
        var horizonPen = new Pen(new SolidColorBrush(Color.FromArgb(isDark ? (byte)84 : (byte)52, primary.R, primary.G, primary.B)), 1.0);
        context.DrawLine(horizonPen, new Point(0, horizonY), new Point(width, horizonY));
    }

    private void DrawLightningArcs(DrawingContext context, double width, double height, Color primary, Color secondary, bool isDark)
    {
        var horizonY = height * 0.64;
        // Two subtle energy bolts flanking the viewport margins so they accent the frame without obscuring center text
        var pulseA = 0.55 + 0.45 * Math.Sin(_elapsedSeconds * 2.4 + Seed);
        var pulseB = 0.45 + 0.55 * Math.Sin(_elapsedSeconds * 3.1 + Seed * 1.7 + 1.2);

        DrawEnergyBolt(context, new Point(width * 0.88, height * 0.08), new Point(width * 0.76, horizonY * 0.88), primary, pulseA, Seed, isDark);
        DrawEnergyBolt(context, new Point(width * 0.12, horizonY * 0.25), new Point(width * 0.22, horizonY * 0.94), secondary, pulseB, Seed + 19, isDark);
    }

    private static void DrawEnergyBolt(DrawingContext context, Point start, Point end, Color color, double intensity, int seed, bool isDark)
    {
        const int segments = 7;
        var geom = new StreamGeometry();
        using (var gc = geom.Open())
        {
            gc.BeginFigure(start, false);
            for (var i = 1; i < segments; i++)
            {
                var t = i / (double)segments;
                var bx = start.X + (end.X - start.X) * t;
                var by = start.Y + (end.Y - start.Y) * t;
                var jitter = Math.Sin(seed * 13.7 + i * 4.3) * 26.0 * Math.Sin(t * Math.PI);
                gc.LineTo(new Point(bx + jitter, by));
            }

            gc.LineTo(end);
            gc.EndFigure(false);
        }

        var haloAlpha = (byte)Math.Clamp((isDark ? 48 : 28) * intensity, 8, 72);
        var coreAlpha = (byte)Math.Clamp((isDark ? 120 : 75) * intensity, 18, 150);

        context.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromArgb(haloAlpha, color.R, color.G, color.B)), 5.0, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), geom);
        context.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromArgb(coreAlpha, color.R, color.G, color.B)), 1.4, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), geom);
    }

    #endregion Methods
}

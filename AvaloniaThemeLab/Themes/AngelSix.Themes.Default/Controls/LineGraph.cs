using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;

namespace AngelSix.Themes.Default;

/// <summary>Visual rendering mode for <see cref="LineGraph"/>.</summary>
public enum GraphStyle
{
    Smooth,
    Bars,
    Dots,
    Step
}

/// <summary>A hue-agnostic animated graph supporting smooth Bézier splines, bars, dots, step traces, dual series, and hover readouts.</summary>
public sealed partial class LineGraph : TemplatedControl
{
    #region Fields

    private INotifyCollectionChanged? _observedValues;
    private INotifyCollectionChanged? _observedSecondary;
    private double[] _targetSamples = [];
    private double[] _fromSamples = [];
    private double[] _renderedSamples = [];
    private double[] _scrollBuffer = [];
    private double[] _targetSecondary = [];
    private double[] _fromSecondary = [];
    private double[] _renderedSecondary = [];
    private DispatcherTimer? _animTimer;
    private long _animStartTicks;
    private long _lastUpdateTicks;
    private long _lastRenderTicks;
    private double _animDurationMs = 260;
    private double _scrollProgress;
    private bool _isScrolling;
    private double _renderedMin;
    private double _renderedMax;
    private bool _hasRange;
    private bool _hasInitialPaint;
    private int _hoveredIndex = -1;

    #endregion Fields

    #region Properties

    [Styled(AffectsRender = true)]
    public partial IEnumerable<double>? Values { get; set; }

    [Styled(AffectsRender = true)]
    public partial IEnumerable<double>? SecondaryValues { get; set; }

    [Styled(AffectsRender = true, Default = GraphStyle.Smooth)]
    public partial GraphStyle GraphStyle { get; set; }

    [Styled(AffectsRender = true)]
    public partial double? ReferenceValue { get; set; }

    [Styled(AffectsRender = true)]
    public partial string? ReferenceLabel { get; set; }

    [Styled(AffectsRender = true)]
    public partial string? UnitSuffix { get; set; }

    [Styled(AffectsRender = true)]
    public partial string? WindowLabel { get; set; }

    [Styled(AffectsRender = true)]
    public partial bool ShowGrid { get; set; }

    [Styled(AffectsRender = true)]
    public partial bool ShowVerticalGrid { get; set; }

    [Styled(AffectsRender = true)]
    public partial bool ShowYAxis { get; set; }

    [Styled(AffectsRender = true, Default = true)]
    public partial bool ShowFill { get; set; }

    [Styled(AffectsRender = true, Default = true)]
    public partial bool ShowGlow { get; set; }

    [Styled(AffectsRender = true)]
    public partial bool ShowEndDot { get; set; }

    [Styled(AffectsRender = true)]
    public partial bool ShowReferenceLine { get; set; }

    [Styled(AffectsRender = true)]
    public partial bool ShowHoverReadout { get; set; }

    [Styled(AffectsRender = true, Default = true)]
    public partial bool IsAnimated { get; set; }

    [Styled(AffectsRender = true, Default = "0.00")]
    public partial string ValueFormat { get; set; }

    [Styled(AffectsRender = true, Default = 5)]
    public partial int GridLines { get; set; }

    [Styled(AffectsRender = true, Default = 6)]
    public partial int VerticalGridLines { get; set; }

    [Styled(AffectsRender = true, Default = 2.2)]
    public partial double StrokeThickness { get; set; }

    [Styled(AffectsRender = true)]
    public partial IBrush? LineBrush { get; set; }

    [Styled(AffectsRender = true)]
    public partial IBrush? SecondaryLineBrush { get; set; }

    [Styled(AffectsRender = true)]
    public partial IBrush? GridBrush { get; set; }

    [Styled(AffectsRender = true)]
    public partial IBrush? AxisForeground { get; set; }

    [Styled(AffectsRender = true)]
    public partial IBrush? ReferenceBadgeBackground { get; set; }

    [Styled(AffectsRender = true)]
    public partial IBrush? ReferenceBadgeBorder { get; set; }

    public int HoveredIndex => _hoveredIndex;

    public double? HoveredValue => _hoveredIndex >= 0 && _hoveredIndex < _targetSamples.Length ? _targetSamples[_hoveredIndex] : null;

    #endregion Properties

    #region Methods

    private void OnValuesChanged()
    {
        if (_observedValues is not null)
        {
            _observedValues.CollectionChanged -= OnValuesCollectionChanged;
            _observedValues = null;
        }

        if (Values is INotifyCollectionChanged observable)
        {
            _observedValues = observable;
            _observedValues.CollectionChanged += OnValuesCollectionChanged;
        }

        RefreshSamples(animate: _hasInitialPaint);
    }

    private void OnSecondaryValuesChanged()
    {
        if (_observedSecondary is not null)
        {
            _observedSecondary.CollectionChanged -= OnValuesCollectionChanged;
            _observedSecondary = null;
        }

        if (SecondaryValues is INotifyCollectionChanged observable)
        {
            _observedSecondary = observable;
            _observedSecondary.CollectionChanged += OnValuesCollectionChanged;
        }

        RefreshSamples(animate: _hasInitialPaint);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (_observedValues is null && Values is INotifyCollectionChanged observablePrimary)
        {
            _observedValues = observablePrimary;
            _observedValues.CollectionChanged += OnValuesCollectionChanged;
        }

        if (_observedSecondary is null && SecondaryValues is INotifyCollectionChanged observableSecondary)
        {
            _observedSecondary = observableSecondary;
            _observedSecondary.CollectionChanged += OnValuesCollectionChanged;
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        StopAnimation();
        if (_observedValues is not null)
        {
            _observedValues.CollectionChanged -= OnValuesCollectionChanged;
            _observedValues = null;
        }

        if (_observedSecondary is not null)
        {
            _observedSecondary.CollectionChanged -= OnValuesCollectionChanged;
            _observedSecondary = null;
        }

        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (!ShowHoverReadout || _targetSamples.Length < 2)
            return;

        var plot = ComputePlotRect();
        if (plot.Width <= 0)
            return;

        var x = Math.Clamp(e.GetPosition(this).X - plot.Left, 0, plot.Width);
        var next = (int)Math.Round(x / plot.Width * (_targetSamples.Length - 1));
        if (next != _hoveredIndex)
        {
            _hoveredIndex = next;
            InvalidateVisual();
        }
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (_hoveredIndex != -1)
        {
            _hoveredIndex = -1;
            InvalidateVisual();
        }
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        _hasInitialPaint = true;

        var samples = _renderedSamples.Length >= 2 ? _renderedSamples : _targetSamples;
        if (samples.Length < 2 || Bounds.Width <= 2 || Bounds.Height <= 2)
            return;

        var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
        var scale = Math.Max(0.5, theme.BaseSize);
        var plot = ComputePlotRect(scale);
        if (plot.Width <= 2 || plot.Height <= 2)
            return;

        var nowTicks = Stopwatch.GetTimestamp();
        var dtSec = _lastRenderTicks > 0 ? Math.Clamp((nowTicks - _lastRenderTicks) / (double)Stopwatch.Frequency, 0.001, 0.1) : 0.016;
        _lastRenderTicks = nowTicks;

        var rangeSource = _isScrolling && _scrollBuffer.Length >= 2 ? _scrollBuffer : samples;
        var (targetMin, targetMax) = ComputeRange(rangeSource);
        if (!_hasRange || !_isScrolling)
        {
            _renderedMin = targetMin;
            _renderedMax = targetMax;
            _hasRange = true;
        }
        else
        {
            // Time-based exponential range damping during live streaming so peaks entering/leaving never bounce vertically.
            var alpha = 1.0 - Math.Exp(-dtSec * 6.0);
            _renderedMin += (targetMin - _renderedMin) * alpha;
            _renderedMax += (targetMax - _renderedMax) * alpha;
        }

        var min = _renderedMin;
        var max = _renderedMax;
        var span = max - min;
        if (span <= double.Epsilon)
            span = 1.0;

        var lineColor = ExtractColor(LineBrush, theme.HeadingInk);
        var secondaryColor = ExtractColor(SecondaryLineBrush, theme.BodyInk);
        var highlightCore = theme.CardFill;
        var gridColor = ExtractColor(GridBrush, theme.PageRule);
        var axisBrush = AxisForeground ?? Foreground ?? new SolidColorBrush(theme.BodyInk);
        var badgeBg = ReferenceBadgeBackground ?? new SolidColorBrush(theme.CardFill);
        var badgeBorder = ReferenceBadgeBorder ?? new SolidColorBrush(theme.PageRule);
        var typeface = new Typeface(FontFamily ?? FontFamily.Default);

        if (ShowGrid || ShowYAxis || ShowVerticalGrid)
            DrawGridAndAxis(context, plot, min, span, gridColor, axisBrush, typeface, scale);

        // Optional secondary trace (background area + thin curve)
        var secondary = _renderedSecondary.Length >= 2 ? _renderedSecondary : _targetSecondary;
        if (secondary.Length >= 2)
            DrawSecondarySeries(context, plot, secondary, secondaryColor);

        if (ShowReferenceLine && ReferenceValue is { } refVal && refVal >= min && refVal <= max)
            DrawReferenceRule(context, plot, refVal, min, span, lineColor, axisBrush, badgeBg, badgeBorder, typeface, scale);

        var points = _isScrolling && _scrollBuffer.Length >= 3
            ? MapScrollingPoints(plot, _scrollBuffer, _scrollProgress, min, span)
            : MapPoints(plot, samples, min, span);

        var clipPad = 12 * scale;
        var traceClip = new Rect(plot.Left, plot.Top - clipPad, plot.Width, plot.Height + clipPad * 2);
        using (context.PushClip(traceClip))
        {
            switch (GraphStyle)
            {
                case GraphStyle.Bars:
                    DrawBars(context, plot, points, lineColor, highlightCore, scale);
                    break;
                case GraphStyle.Dots:
                    DrawDots(context, points, lineColor, highlightCore, scale);
                    break;
                case GraphStyle.Step:
                    DrawStep(context, plot, points, lineColor);
                    break;
                default:
                    DrawSmooth(context, plot, points, lineColor);
                    break;
            }
        }

        if (ShowEndDot && GraphStyle is GraphStyle.Smooth or GraphStyle.Step && points.Length >= 2)
        {
            var endPoint = _isScrolling
                ? new Point(plot.Right, points[^2].Y + (points[^1].Y - points[^2].Y) * _scrollProgress)
                : points[^1];
            DrawGlowingDot(context, endPoint, lineColor, highlightCore, (GraphStyle == GraphStyle.Step ? 4.0 : 4.2) * scale);
        }

        if (!string.IsNullOrWhiteSpace(WindowLabel))
        {
            var winText = new FormattedText(WindowLabel, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, Math.Max(9 * scale, FontSize * 0.85), axisBrush);
            context.DrawText(winText, new Point(plot.Right - winText.Width, plot.Bottom + 4 * scale));
        }

        var hoverSamples = _isScrolling && _scrollBuffer.Length == points.Length ? _scrollBuffer : _targetSamples;
        if (ShowHoverReadout && _hoveredIndex >= 0 && _hoveredIndex < points.Length && _hoveredIndex < hoverSamples.Length)
            DrawHoverOverlay(context, plot, points[_hoveredIndex], hoverSamples[_hoveredIndex], lineColor, highlightCore, axisBrush, badgeBg, badgeBorder, typeface, scale);
    }

    private void DrawSmooth(DrawingContext context, Rect plot, Point[] points, Color lineColor)
    {
        if (ShowFill)
        {
            var area = BuildSmoothAreaGeometry(points, plot.Bottom);
            context.DrawGeometry(CreateAreaGradient(lineColor, 92, 26), null, area);
        }

        var curve = BuildSmoothLineGeometry(points);
        var thickness = Math.Max(1.0, StrokeThickness);

        if (ShowGlow)
        {
            context.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromArgb(30, lineColor.R, lineColor.G, lineColor.B)), thickness * 4.0, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), curve);
            context.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromArgb(72, lineColor.R, lineColor.G, lineColor.B)), thickness * 2.0, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), curve);
        }

        context.DrawGeometry(null, new Pen(new SolidColorBrush(lineColor), thickness, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), curve);
    }

    private void DrawBars(DrawingContext context, Rect plot, Point[] points, Color lineColor, Color highlightCore, double scale)
    {
        var visibleCount = _isScrolling ? Math.Max(2, points.Length - 1) : points.Length;
        var slotW = plot.Width / Math.Max(1, visibleCount);
        var barW = Math.Clamp(slotW * 0.66, 3.0 * scale, 26.0 * scale);
        var radius = Math.Min(4.0 * scale, barW * 0.35);

        for (var i = 0; i < points.Length; i++)
        {
            var centerX = points[i].X;
            var top = points[i].Y;
            var height = Math.Max(3.0 * scale, plot.Bottom - top);
            var rect = new Rect(centerX - barW / 2, top, barW, height);
            var isHovered = i == _hoveredIndex;

            if (ShowGlow && (isHovered || i == points.Length - 1))
            {
                var glowRect = rect.Inflate(2.5 * scale);
                context.DrawRectangle(new SolidColorBrush(Color.FromArgb(46, lineColor.R, lineColor.G, lineColor.B)), null, glowRect, radius + 2 * scale, radius + 2 * scale);
            }

            var fill = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops =
                [
                    new GradientStop(Color.FromArgb(isHovered ? (byte)255 : (byte)228, lineColor.R, lineColor.G, lineColor.B), 0),
                    new GradientStop(Color.FromArgb(isHovered ? (byte)165 : (byte)96, lineColor.R, lineColor.G, lineColor.B), 1)
                ]
            };
            context.DrawRectangle(fill, null, rect, radius, radius);

            // Crisp luminous cap at top of each bar
            var capRect = new Rect(rect.X, rect.Y, rect.Width, Math.Min(2.5 * scale, rect.Height));
            context.DrawRectangle(new SolidColorBrush(Color.FromArgb(200, highlightCore.R, highlightCore.G, highlightCore.B)), null, capRect, radius, radius);
        }
    }

    private void DrawDots(DrawingContext context, Point[] points, Color lineColor, Color highlightCore, double scale)
    {
        // Soft connecting guide curve so the trend stays readable
        var curve = BuildSmoothLineGeometry(points);
        context.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromArgb(85, lineColor.R, lineColor.G, lineColor.B)), Math.Max(1.0 * scale, StrokeThickness * 0.65), lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), curve);

        for (var i = 0; i < points.Length; i++)
        {
            var isFocused = i == _hoveredIndex || (ShowEndDot && i == points.Length - 1);
            var r = (isFocused ? 4.8 : 3.2) * scale;
            DrawGlowingDot(context, points[i], lineColor, highlightCore, r);
        }
    }

    private void DrawStep(DrawingContext context, Rect plot, Point[] points, Color lineColor)
    {
        if (ShowFill)
        {
            var area = new StreamGeometry();
            using (var g = area.Open())
            {
                g.BeginFigure(new Point(points[0].X, plot.Bottom), true);
                g.LineTo(points[0]);
                for (var i = 1; i < points.Length; i++)
                {
                    g.LineTo(new Point(points[i].X, points[i - 1].Y));
                    g.LineTo(points[i]);
                }
                g.LineTo(new Point(points[^1].X, plot.Bottom));
                g.EndFigure(true);
            }
            context.DrawGeometry(CreateAreaGradient(lineColor, 78, 18), null, area);
        }

        var step = new StreamGeometry();
        using (var g = step.Open())
        {
            g.BeginFigure(points[0], false);
            for (var i = 1; i < points.Length; i++)
            {
                g.LineTo(new Point(points[i].X, points[i - 1].Y));
                g.LineTo(points[i]);
            }
            g.EndFigure(false);
        }

        var thickness = Math.Max(1.0, StrokeThickness);
        if (ShowGlow)
            context.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromArgb(60, lineColor.R, lineColor.G, lineColor.B)), thickness * 2.4, lineCap: PenLineCap.Square, lineJoin: PenLineJoin.Miter), step);

        context.DrawGeometry(null, new Pen(new SolidColorBrush(lineColor), thickness, lineCap: PenLineCap.Square, lineJoin: PenLineJoin.Miter), step);
    }

    private void DrawSecondarySeries(DrawingContext context, Rect plot, double[] secondary, Color color)
    {
        var min = secondary.Min();
        var max = secondary.Max();
        var pad = Math.Max(0.01, (max - min) * 0.15);
        var pts = MapPoints(plot, secondary, min - pad, (max - min) + pad * 2);

        var area = BuildSmoothAreaGeometry(pts, plot.Bottom);
        context.DrawGeometry(CreateAreaGradient(color, 46, 8), null, area);

        var curve = BuildSmoothLineGeometry(pts);
        context.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromArgb(145, color.R, color.G, color.B)), Math.Max(1.2, StrokeThickness * 0.72), lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), curve);
    }

    private static void DrawGlowingDot(DrawingContext context, Point center, Color color, Color highlightCore, double radius)
    {
        context.DrawEllipse(new SolidColorBrush(Color.FromArgb(42, color.R, color.G, color.B)), null, center, radius * 2.4, radius * 2.4);
        context.DrawEllipse(new SolidColorBrush(color), null, center, radius, radius);
        context.DrawEllipse(new SolidColorBrush(Color.FromArgb(230, highlightCore.R, highlightCore.G, highlightCore.B)), null, center, radius * 0.48, radius * 0.48);
    }

    private static StreamGeometry BuildSmoothLineGeometry(Point[] points)
    {
        var geometry = new StreamGeometry();
        using var g = geometry.Open();
        g.BeginFigure(points[0], false);
        AppendSmoothCurve(g, points);
        g.EndFigure(false);
        return geometry;
    }

    private static StreamGeometry BuildSmoothAreaGeometry(Point[] points, double bottomY)
    {
        var geometry = new StreamGeometry();
        using var g = geometry.Open();
        g.BeginFigure(new Point(points[0].X, bottomY), true);
        g.LineTo(points[0]);
        AppendSmoothCurve(g, points);
        g.LineTo(new Point(points[^1].X, bottomY));
        g.EndFigure(true);
        return geometry;
    }

    /// <summary>Midpoint quadratic Bézier spline for smooth curves without overshoot spikes.</summary>
    private static void AppendSmoothCurve(StreamGeometryContext g, Point[] points)
    {
        if (points.Length <= 1)
            return;

        for (var i = 1; i < points.Length - 1; i++)
        {
            var cur = points[i];
            var next = points[i + 1];
            var mid = new Point((cur.X + next.X) * 0.5, (cur.Y + next.Y) * 0.5);
            g.QuadraticBezierTo(cur, mid);
        }

        g.LineTo(points[^1]);
    }

    private static LinearGradientBrush CreateAreaGradient(Color color, byte topAlpha, byte midAlpha) =>
        new()
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Color.FromArgb(topAlpha, color.R, color.G, color.B), 0),
                new GradientStop(Color.FromArgb(midAlpha, color.R, color.G, color.B), 0.55),
                new GradientStop(Color.FromArgb(0, color.R, color.G, color.B), 1)
            ]
        };

    private static Point[] MapPoints(Rect plot, double[] samples, double min, double span)
    {
        var points = new Point[samples.Length];
        for (var i = 0; i < samples.Length; i++)
        {
            var px = plot.Left + (double)i / (samples.Length - 1) * plot.Width;
            var py = plot.Bottom - (samples[i] - min) / span * plot.Height;
            points[i] = new Point(px, py);
        }
        return points;
    }

    private static Point[] MapScrollingPoints(Rect plot, double[] buffer, double scrollProgress, double min, double span)
    {
        var visibleIntervals = Math.Max(1, buffer.Length - 2);
        var stepW = plot.Width / visibleIntervals;
        var points = new Point[buffer.Length];
        for (var i = 0; i < buffer.Length; i++)
        {
            var px = plot.Left + (i - scrollProgress) * stepW;
            var py = plot.Bottom - (buffer[i] - min) / span * plot.Height;
            points[i] = new Point(px, py);
        }
        return points;
    }

    private static bool IsRollingShift(double[] previous, double[] next)
    {
        if (previous.Length < 3 || previous.Length != next.Length)
            return false;

        for (var i = 0; i < previous.Length - 1; i++)
        {
            if (Math.Abs(next[i] - previous[i + 1]) > 1e-6)
                return false;
        }
        return true;
    }

    private void OnValuesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RefreshSamples(animate: _hasInitialPaint);
        InvalidateVisual();
    }

    private void RefreshSamples(bool animate)
    {
        var nextPrimary = Values is null ? [] : Values.ToArray();
        var nextSecondary = SecondaryValues is null ? [] : SecondaryValues.ToArray();

        var now = Stopwatch.GetTimestamp();
        var sinceLastMs = _lastUpdateTicks > 0 ? (now - _lastUpdateTicks) * 1000.0 / Stopwatch.Frequency : double.PositiveInfinity;
        _lastUpdateTicks = now;

        var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
        var isRolling = animate && IsAnimated && IsRollingShift(_targetSamples, nextPrimary);
        var duration = isRolling
            ? Math.Clamp(sinceLastMs >= 120 && sinceLastMs <= 1200 ? sinceLastMs : 500.0, 180, 1000)
            : Math.Clamp(theme.Animation > 0 ? theme.Animation * 1.8 : 0, 0, 360);

        if (!animate || !IsAnimated || duration <= 0 || _renderedSamples.Length < 2 || nextPrimary.Length < 2)
        {
            StopAnimation();
            _isScrolling = false;
            _scrollBuffer = [];
            _scrollProgress = 0;
            _hasRange = false;
            _targetSamples = nextPrimary;
            _fromSamples = nextPrimary;
            _renderedSamples = nextPrimary;
            _targetSecondary = nextSecondary;
            _fromSecondary = nextSecondary;
            _renderedSecondary = nextSecondary;
        }
        else if (isRolling)
        {
            // True horizontal oscilloscope scroll: slide [old_0..old_{N-1}, new_{N-1}] smoothly left by 1 step.
            var buffer = new double[_targetSamples.Length + 1];
            Array.Copy(_targetSamples, buffer, _targetSamples.Length);
            buffer[^1] = nextPrimary[^1];

            _scrollBuffer = buffer;
            _scrollProgress = 0;
            _isScrolling = true;
            _targetSamples = nextPrimary;
            _renderedSamples = nextPrimary;
            _targetSecondary = nextSecondary;
            _renderedSecondary = nextSecondary;
            _animDurationMs = duration;
            _animStartTicks = now;
            StartAnimation();
        }
        else
        {
            _isScrolling = false;
            _scrollBuffer = [];
            _scrollProgress = 0;
            _hasRange = false;
            _fromSamples = Resample(_renderedSamples, nextPrimary.Length);
            _targetSamples = nextPrimary;
            _fromSecondary = nextSecondary.Length >= 2 && _renderedSecondary.Length >= 2
                ? Resample(_renderedSecondary, nextSecondary.Length)
                : nextSecondary;
            _targetSecondary = nextSecondary;
            _animDurationMs = duration;
            _animStartTicks = now;
            StartAnimation();
        }

        if (_hoveredIndex >= _targetSamples.Length)
            _hoveredIndex = -1;
    }

    private void StartAnimation()
    {
        if (_animTimer is null)
            _animTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _animTimer.Tick -= OnAnimationTick;
        _animTimer.Tick += OnAnimationTick;

        if (!_animTimer.IsEnabled)
            _animTimer.Start();
    }

    private void StopAnimation()
    {
        if (_animTimer is not null)
        {
            _animTimer.Stop();
            _animTimer.Tick -= OnAnimationTick;
        }
    }

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        var elapsedMs = (Stopwatch.GetTimestamp() - _animStartTicks) * 1000.0 / Stopwatch.Frequency;
        var t = Math.Clamp(elapsedMs / Math.Max(1.0, _animDurationMs), 0.0, 1.0);

        if (_isScrolling)
        {
            _scrollProgress = t;
            InvalidateVisual();
            if (t >= 1.0)
            {
                _scrollProgress = 1.0;
                StopAnimation();
            }
            return;
        }

        var eased = 1.0 - Math.Pow(1.0 - t, 3.0);
        _renderedSamples = Lerp(_fromSamples, _targetSamples, eased);
        _renderedSecondary = Lerp(_fromSecondary, _targetSecondary, eased);
        InvalidateVisual();

        if (t >= 1.0)
            StopAnimation();
    }

    private static double[] Resample(double[] source, int targetLength)
    {
        if (source.Length == targetLength)
            return [.. source];
        var result = new double[targetLength];
        for (var i = 0; i < targetLength; i++)
        {
            var pos = (double)i / Math.Max(1, targetLength - 1) * (source.Length - 1);
            var lo = (int)Math.Floor(pos);
            var hi = Math.Min(source.Length - 1, lo + 1);
            var frac = pos - lo;
            result[i] = source[lo] + (source[hi] - source[lo]) * frac;
        }
        return result;
    }

    private static double[] Lerp(double[] from, double[] to, double t)
    {
        if (to.Length == 0 || from.Length != to.Length)
            return to;
        var result = new double[to.Length];
        for (var i = 0; i < to.Length; i++)
            result[i] = from[i] + (to[i] - from[i]) * t;
        return result;
    }

    private Rect ComputePlotRect(double scale = 1.0)
    {
        var suffixExtra = string.IsNullOrWhiteSpace(UnitSuffix) ? 0 : FontSize * 1.4;
        var rightGutter = ShowYAxis || ShowReferenceLine ? Math.Max(54 * scale, FontSize * 4.6 + suffixExtra) : 2 * scale;
        var topPad = ShowEndDot || ShowHoverReadout ? 12 * scale : 2 * scale;
        var bottomPad = !string.IsNullOrWhiteSpace(WindowLabel) ? Math.Max(20 * scale, FontSize * 1.7) : (ShowEndDot || ShowHoverReadout ? 10 * scale : 2 * scale);
        var leftPad = ShowHoverReadout ? 6 * scale : 2 * scale;
        return new Rect(leftPad, topPad, Math.Max(0, Bounds.Width - leftPad - rightGutter), Math.Max(0, Bounds.Height - topPad - bottomPad));
    }

    private (double Min, double Max) ComputeRange(double[] samples)
    {
        var min = double.PositiveInfinity;
        var max = double.NegativeInfinity;
        foreach (var v in samples)
        {
            if (v < min) min = v;
            if (v > max) max = v;
        }

        if (ShowReferenceLine && ReferenceValue is { } refVal)
        {
            if (refVal < min) min = refVal;
            if (refVal > max) max = refVal;
        }

        var pad = (max - min) * 0.10;
        if (pad <= double.Epsilon)
            pad = Math.Max(1.0, Math.Abs(max) * 0.02);
        return (min - pad, max + pad);
    }

    private void DrawGridAndAxis(DrawingContext context, Rect plot, double min, double span, Color gridColor, IBrush axisBrush, Typeface typeface, double scale)
    {
        var count = Math.Max(2, GridLines);
        var gridPen = new Pen(new SolidColorBrush(Color.FromArgb(48, gridColor.R, gridColor.G, gridColor.B)), 1 * scale);
        for (var i = 0; i < count; i++)
        {
            var fraction = (double)i / (count - 1);
            var y = plot.Top + fraction * plot.Height;
            var val = min + (1 - fraction) * span;

            if (ShowGrid)
                context.DrawLine(gridPen, new Point(plot.Left, y), new Point(plot.Right, y));

            if (ShowYAxis)
            {
                var text = FormatValue(val);
                var label = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, Math.Max(9 * scale, FontSize * 0.88), axisBrush);
                context.DrawText(label, new Point(plot.Right + 8 * scale, y - label.Height / 2));
            }
        }

        if (ShowVerticalGrid)
        {
            var vCount = Math.Max(2, VerticalGridLines);
            var vPen = new Pen(new SolidColorBrush(Color.FromArgb(34, gridColor.R, gridColor.G, gridColor.B)), 1 * scale);
            for (var i = 0; i <= vCount; i++)
            {
                var x = plot.Left + (double)i / vCount * plot.Width;
                context.DrawLine(vPen, new Point(x, plot.Top), new Point(x, plot.Bottom));
            }
        }
    }

    private void DrawReferenceRule(DrawingContext context, Rect plot, double refVal, double min, double span, Color lineColor, IBrush axisBrush, IBrush badgeBg, IBrush badgeBorder, Typeface typeface, double scale)
    {
        var y = plot.Bottom - (refVal - min) / span * plot.Height;
        var dashPen = new Pen(new SolidColorBrush(Color.FromArgb(145, lineColor.R, lineColor.G, lineColor.B)), 1 * scale, new DashStyle([4 * scale, 5 * scale], 0));
        context.DrawLine(dashPen, new Point(plot.Left, y), new Point(plot.Right, y));

        var text = string.IsNullOrWhiteSpace(ReferenceLabel) ? FormatValue(refVal) : ReferenceLabel;
        var formatted = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, Math.Max(9 * scale, FontSize * 0.86), axisBrush);
        var pill = new Rect(plot.Right + 4 * scale, y - formatted.Height / 2 - 2 * scale, formatted.Width + 10 * scale, formatted.Height + 4 * scale);
        context.DrawRectangle(badgeBg, new Pen(badgeBorder, 1 * scale), pill, 4 * scale, 4 * scale);
        context.DrawText(formatted, new Point(pill.X + 5 * scale, pill.Y + 2 * scale));
    }

    private void DrawHoverOverlay(DrawingContext context, Rect plot, Point point, double value, Color lineColor, Color highlightCore, IBrush axisBrush, IBrush badgeBg, IBrush badgeBorder, Typeface typeface, double scale)
    {
        var guidePen = new Pen(new SolidColorBrush(Color.FromArgb(120, lineColor.R, lineColor.G, lineColor.B)), 1 * scale, new DashStyle([2 * scale, 3 * scale], 0));
        context.DrawLine(guidePen, new Point(point.X, plot.Top), new Point(point.X, plot.Bottom));
        DrawGlowingDot(context, point, lineColor, highlightCore, 4.5 * scale);

        var label = new FormattedText(FormatValue(value), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, Math.Max(10 * scale, FontSize * 0.92), axisBrush);
        var pillW = label.Width + 12 * scale;
        var pillH = label.Height + 6 * scale;
        var pillX = Math.Clamp(point.X - pillW / 2, plot.Left, Math.Max(plot.Left, plot.Right - pillW));
        var pillY = Math.Max(plot.Top, point.Y - pillH - 12 * scale);
        var pill = new Rect(pillX, pillY, pillW, pillH);
        context.DrawRectangle(badgeBg, new Pen(badgeBorder, 1 * scale), pill, 5 * scale, 5 * scale);
        context.DrawText(label, new Point(pill.X + 6 * scale, pill.Y + 3 * scale));
    }

    private string FormatValue(double value) =>
        string.IsNullOrWhiteSpace(UnitSuffix)
            ? value.ToString(ValueFormat, CultureInfo.InvariantCulture)
            : $"{value.ToString(ValueFormat, CultureInfo.InvariantCulture)} {UnitSuffix}";

    private static Color ExtractColor(IBrush? brush, Color fallback) =>
        brush is ISolidColorBrush solid ? solid.Color : fallback;

    #endregion Methods
}
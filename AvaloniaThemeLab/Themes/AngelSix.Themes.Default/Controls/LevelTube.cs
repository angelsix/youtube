using System.Diagnostics;
using System.Globalization;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Threading;

namespace AngelSix.Themes.Default;

/// <summary>A vertical liquid-level tube meter with tick marks, specular highlight, glowing meniscus, and smooth animated fill.</summary>
public sealed partial class LevelTube : TemplatedControl
{
    #region Fields

    private double _renderedLevel;
    private double _fromLevel;
    private double _targetLevel;
    private DispatcherTimer? _animTimer;
    private long _animStartTicks;
    private long _lastUpdateTicks;
    private double _animDurationMs = 280;
    private bool _useLinearGlide;
    private bool _hasInitialPaint;

    #endregion Fields

    #region Properties

    [Styled(AffectsRender = true, Default = "LEVEL")]
    public partial string Label { get; set; }

    [Styled(AffectsRender = true, Default = "66%")]
    public partial string ValueText { get; set; }

    [Styled(AffectsRender = true, Default = 0.66)]
    public partial double Level { get; set; }

    [Styled(AffectsRender = true)]
    public partial IBrush? FillBrush { get; set; }

    [Styled(AffectsRender = true)]
    public partial IBrush? TrackBrush { get; set; }

    [Styled(AffectsRender = true)]
    public partial IBrush? TrackBorderBrush { get; set; }

    [Styled(AffectsRender = true)]
    public partial IBrush? TitleForeground { get; set; }

    [Styled(AffectsRender = true)]
    public partial IBrush? MutedForeground { get; set; }

    [Styled(AffectsRender = true, Default = 12.0)]
    public partial double TubeCornerRadius { get; set; }

    #endregion Properties

    #region Methods

    private void OnLevelChanged()
    {
        var clamped = Math.Clamp(Level, 0.0, 1.0);
        var now = Stopwatch.GetTimestamp();
        var sinceLastMs = _lastUpdateTicks > 0 ? (now - _lastUpdateTicks) * 1000.0 / Stopwatch.Frequency : double.PositiveInfinity;
        _lastUpdateTicks = now;

        var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
        var isStreaming = sinceLastMs >= 120 && sinceLastMs <= 1200;
        var duration = isStreaming
            ? Math.Clamp(sinceLastMs, 180, 1000)
            : Math.Clamp(theme.Animation > 0 ? theme.Animation * 2.0 : 0, 0, 420);

        if (!_hasInitialPaint || duration <= 0)
        {
            StopAnimation();
            _targetLevel = clamped;
            _fromLevel = clamped;
            _renderedLevel = clamped;
            return;
        }

        _fromLevel = _renderedLevel;
        _targetLevel = clamped;
        _useLinearGlide = isStreaming;
        _animDurationMs = duration;
        _animStartTicks = now;
        StartAnimation();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _renderedLevel = Math.Clamp(Level, 0.0, 1.0);
        _targetLevel = _renderedLevel;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        StopAnimation();
        base.OnDetachedFromVisualTree(e);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (!_hasInitialPaint)
        {
            _hasInitialPaint = true;
            _renderedLevel = Math.Clamp(Level, 0.0, 1.0);
            _targetLevel = _renderedLevel;
        }

        var w = Bounds.Width;
        var h = Bounds.Height;
        if (w < 16 || h < 48)
            return;

        var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
        var scale = Math.Max(0.5, theme.BaseSize);
        var accentColor = ExtractColor(FillBrush, theme.HeadingInk);
        var trackColor = ExtractColor(TrackBrush, theme.SectionFill);
        var borderColor = ExtractColor(TrackBorderBrush, theme.PageRule);
        var sheenColor = theme.BannerInk;
        var titleBrush = TitleForeground ?? new SolidColorBrush(theme.TitleInk);
        var mutedBrush = MutedForeground ?? new SolidColorBrush(theme.BodyInk);
        var stroke = Math.Max(1.0, scale);
        var radius = Math.Min(TubeCornerRadius, w * 0.42);
        var outerRect = new Rect(stroke * 0.5, stroke * 0.5, w - stroke, h - stroke);

        // Recessed tube track
        var trackGrad = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Color.FromArgb(235, trackColor.R, trackColor.G, trackColor.B), 0),
                new GradientStop(Color.FromArgb(255, trackColor.R, trackColor.G, trackColor.B), 1)
            ]
        };
        context.DrawRectangle(trackGrad, new Pen(new SolidColorBrush(borderColor), stroke), outerRect, radius, radius);

        // Clipped inner liquid fill + specular highlight + tick marks
        var clipGeom = new RectangleGeometry(outerRect.Deflate(stroke), Math.Max(0, radius - stroke), Math.Max(0, radius - stroke));
        using (context.PushGeometryClip(clipGeom))
        {
            var fillH = Math.Clamp(_renderedLevel, 0.0, 1.0) * (h - stroke * 2);
            if (fillH > stroke)
            {
                var fillRect = new Rect(stroke, h - stroke - fillH, w - stroke * 2, fillH);
                var fillGrad = new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                    EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                    GradientStops =
                    [
                        new GradientStop(Color.FromArgb(230, accentColor.R, accentColor.G, accentColor.B), 0),
                        new GradientStop(Color.FromArgb(145, accentColor.R, accentColor.G, accentColor.B), 1)
                    ]
                };
                context.DrawRectangle(fillGrad, null, fillRect);

                // Luminous meniscus cap at liquid surface
                var meniscusGlow = new Rect(stroke, fillRect.Y - 4 * scale, w - stroke * 2, 10 * scale);
                var meniscusBrush = new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                    EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                    GradientStops =
                    [
                        new GradientStop(Color.FromArgb(0, accentColor.R, accentColor.G, accentColor.B), 0),
                        new GradientStop(Color.FromArgb(165, sheenColor.R, sheenColor.G, sheenColor.B), 0.45),
                        new GradientStop(Color.FromArgb(0, accentColor.R, accentColor.G, accentColor.B), 1)
                    ]
                };
                context.DrawRectangle(meniscusBrush, null, meniscusGlow);
            }

            // Left-side calibration ticks
            var tickPen = new Pen(new SolidColorBrush(Color.FromArgb(56, borderColor.R, borderColor.G, borderColor.B)), stroke);
            const int ticks = 8;
            for (var i = 1; i < ticks; i++)
            {
                var ty = 12 * scale + (h - 24 * scale) * i / ticks;
                var len = (i % 2 == 0 ? 10 : 6) * scale;
                context.DrawLine(tickPen, new Point(6 * scale, ty), new Point(6 * scale + len, ty));
            }

            // Vertical glass highlight strip along left edge
            var highlightRect = new Rect(5 * scale, 8 * scale, Math.Max(3 * scale, w * 0.06), Math.Max(12 * scale, h - 16 * scale));
            var highlightBrush = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops =
                [
                    new GradientStop(Color.FromArgb(56, sheenColor.R, sheenColor.G, sheenColor.B), 0),
                    new GradientStop(Color.FromArgb(16, sheenColor.R, sheenColor.G, sheenColor.B), 0.55),
                    new GradientStop(Color.FromArgb(0, sheenColor.R, sheenColor.G, sheenColor.B), 1)
                ]
            };
            context.DrawRectangle(highlightBrush, null, highlightRect, 2 * scale, 2 * scale);
        }

        // Top eyebrow label
        var typeface = new Typeface(FontFamily ?? FontFamily.Default, FontStyle.Normal, FontWeight.SemiBold);
        var boldFace = new Typeface(FontFamily ?? FontFamily.Default, FontStyle.Normal, FontWeight.Bold);
        if (!string.IsNullOrWhiteSpace(Label))
        {
            var topText = new FormattedText(Label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, Math.Max(9 * scale, FontSize * 0.85), mutedBrush);
            context.DrawText(topText, new Point((w - topText.Width) / 2, 10 * scale));
        }

        // Bottom reading pill
        if (!string.IsNullOrWhiteSpace(ValueText))
        {
            var valText = new FormattedText(ValueText, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, boldFace, Math.Max(11 * scale, FontSize * 1.08), titleBrush);
            var pillW = Math.Min(w - 10 * scale, valText.Width + 14 * scale);
            var pillH = valText.Height + 6 * scale;
            var pillRect = new Rect((w - pillW) / 2, h - pillH - 10 * scale, pillW, pillH);
            var pillBg = new SolidColorBrush(Color.FromArgb(190, trackColor.R, trackColor.G, trackColor.B));
            context.DrawRectangle(pillBg, new Pen(new SolidColorBrush(Color.FromArgb(110, accentColor.R, accentColor.G, accentColor.B)), stroke), pillRect, pillH / 2, pillH / 2);
            context.DrawText(valText, new Point((w - valText.Width) / 2, pillRect.Y + 3 * scale));
        }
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
        var eased = _useLinearGlide ? t : 1.0 - Math.Pow(1.0 - t, 3.0);
        _renderedLevel = _fromLevel + (_targetLevel - _fromLevel) * eased;
        InvalidateVisual();
        if (t >= 1.0)
            StopAnimation();
    }

    private static Color ExtractColor(IBrush? brush, Color fallback) =>
        brush is ISolidColorBrush solid ? solid.Color : fallback;

    #endregion Methods
}
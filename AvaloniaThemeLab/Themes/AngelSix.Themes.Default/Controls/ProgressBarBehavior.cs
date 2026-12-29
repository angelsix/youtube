using System;
using System.Threading;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>
/// Attached behaviour that quantizes a <see cref="ProgressBar"/> indicator clip to whole discrete segments
/// (e.g. classic segmented progress bars, VU meters, and battery gauges) so no block is ever rendered half-clipped.
/// </summary>
public sealed partial class ProgressBarBehavior
{
    #region Fields

    private static int registered;

    #endregion Fields

    #region Properties

    /// <summary>Width (in unscaled px) of each discrete segment block; values &gt; 0 enable whole-block quantization.</summary>
    [Attached<ProgressBar>(Default = 0.0)]
    public static readonly AttachedProperty<double> SegmentWidthProperty;

    /// <summary>Gap (in unscaled px) between discrete segment blocks (defaults to 2px).</summary>
    [Attached<ProgressBar>(Default = 2.0)]
    public static readonly AttachedProperty<double> SegmentGapProperty;

    #endregion Properties

    #region Methods

    /// <summary>Ensures global class handlers are registered once so segmented progress bars update on value/bounds changes.</summary>
    public static void EnsureRegistered()
    {
        if (Interlocked.Exchange(ref registered, 1) != 0)
            return;

        TemplatedControl.TemplateAppliedEvent.AddClassHandler<ProgressBar>(OnTemplateApplied);
        RangeBase.ValueProperty.Changed.AddClassHandler<ProgressBar>((bar, _) => UpdateClip(bar));
        RangeBase.MinimumProperty.Changed.AddClassHandler<ProgressBar>((bar, _) => UpdateClip(bar));
        RangeBase.MaximumProperty.Changed.AddClassHandler<ProgressBar>((bar, _) => UpdateClip(bar));
        Visual.BoundsProperty.Changed.AddClassHandler<ProgressBar>((bar, _) => UpdateClip(bar));
        Visual.BoundsProperty.Changed.AddClassHandler<Border>(OnIndicatorBoundsChanged);
    }

    /// <summary>Computes the quantized pixel length so only whole blocks of <paramref name="segmentWidth"/> + <paramref name="segmentGap"/> are shown.</summary>
    public static double QuantizeLength(double rawLength, double segmentWidth, double segmentGap, double baseSize = 1.0)
    {
        if (rawLength <= 0 || segmentWidth <= 0)
            return 0;

        var scale = Math.Max(0.5, baseSize);
        var block = segmentWidth * scale;
        var gap = Math.Max(0, segmentGap) * scale;
        var stride = block + gap;
        var wholeChunks = (int)Math.Floor((rawLength + gap + 0.001) / stride);
        return wholeChunks > 0 ? (wholeChunks * stride) - gap : 0;
    }

    private static void OnSegmentWidthChanged(ProgressBar bar, AvaloniaPropertyChangedEventArgs args)
    {
        EnsureRegistered();
        UpdateClip(bar);
    }

    private static void OnSegmentGapChanged(ProgressBar bar, AvaloniaPropertyChangedEventArgs args)
    {
        EnsureRegistered();
        UpdateClip(bar);
    }

    private static void OnTemplateApplied(ProgressBar bar, TemplateAppliedEventArgs e) =>
        UpdateClip(bar, e.NameScope.Find<Border>("PART_Indicator"));

    private static void OnIndicatorBoundsChanged(Border border, AvaloniaPropertyChangedEventArgs args)
    {
        if (border.Name == "PART_Indicator" && border.TemplatedParent is ProgressBar bar)
            UpdateClip(bar, border);
    }

    private static void UpdateClip(ProgressBar bar, Border? knownIndicator = null)
    {
        var indicator = knownIndicator ?? bar.Find<Border>("PART_Indicator");
        if (indicator is null)
            return;

        var segWidth = GetSegmentWidth(bar);
        if (bar.IsIndeterminate || segWidth <= 0)
        {
            indicator.Clip = null;
            return;
        }

        var segGap = GetSegmentGap(bar);
        var scale = (ThemeContext.Resolver?.Invoke()?.Active as ThemeBase)?.BaseSize ?? 1.0;
        var bounds = indicator.Bounds;
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            indicator.Clip = new RectangleGeometry(new Rect(0, 0, 0, 0));
            return;
        }

        if (bar.Orientation == Orientation.Horizontal)
        {
            var quantized = QuantizeLength(bounds.Width, segWidth, segGap, scale);
            indicator.Clip = new RectangleGeometry(new Rect(0, 0, quantized, bounds.Height));
        }
        else
        {
            var quantized = QuantizeLength(bounds.Height, segWidth, segGap, scale);
            var top = Math.Max(0, bounds.Height - quantized);
            indicator.Clip = new RectangleGeometry(new Rect(0, top, bounds.Width, quantized));
        }
    }

    #endregion Methods
}

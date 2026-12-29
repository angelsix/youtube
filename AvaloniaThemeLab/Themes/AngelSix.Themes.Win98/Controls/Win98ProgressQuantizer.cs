using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace AngelSix.Themes.Win98;

/// <summary>
/// Quantizes <see cref="ProgressBar"/> indicator clips to whole 8px Windows 98 chunks (with 2px gaps)
/// so a segmented block is never rendered half-clipped.
/// </summary>
public static class Win98ProgressQuantizer
{
    #region Fields

    private static int registered;

    #endregion Fields

    #region Methods

    /// <summary>Registers class handlers once to quantize every <see cref="ProgressBar"/> under <see cref="Win98Theme"/>.</summary>
    public static void Register()
    {
        if (Interlocked.Exchange(ref registered, 1) != 0)
            return;

        TemplatedControl.TemplateAppliedEvent.AddClassHandler<ProgressBar>(OnTemplateApplied);
        RangeBase.ValueProperty.Changed.AddClassHandler<ProgressBar>((bar, _) => UpdateClip(bar));
        RangeBase.MinimumProperty.Changed.AddClassHandler<ProgressBar>((bar, _) => UpdateClip(bar));
        RangeBase.MaximumProperty.Changed.AddClassHandler<ProgressBar>((bar, _) => UpdateClip(bar));
        Visual.BoundsProperty.Changed.AddClassHandler<ProgressBar>((bar, _) => UpdateClip(bar));
    }

    /// <summary>
    /// Computes the exact quantized pixel length for a raw indicator length so only whole chunks
    /// (8px * scale with 2px * scale gaps) are visible.
    /// </summary>
    public static double QuantizeLength(double rawLength, double baseSize)
    {
        if (rawLength <= 0)
            return 0;

        var scale = Math.Max(0.5, baseSize);
        var block = 8.0 * scale;
        var gap = 2.0 * scale;
        var stride = block + gap;
        var wholeChunks = (int)Math.Floor((rawLength + gap + 0.001) / stride);
        return wholeChunks > 0 ? (wholeChunks * stride) - gap : 0;
    }

    private static void OnTemplateApplied(ProgressBar bar, TemplateAppliedEventArgs e)
    {
        if (e.NameScope.Find<Border>("PART_Indicator") is { } indicator)
            indicator.PropertyChanged += (_, args) =>
            {
                if (args.Property == Visual.BoundsProperty)
                    UpdateClip(bar, indicator);
            };

        UpdateClip(bar);
    }

    private static void UpdateClip(ProgressBar bar, Border? knownIndicator = null)
    {
        if (bar.IsIndeterminate)
            return;

        var indicator = knownIndicator ?? bar.Find<Border>("PART_Indicator");
        if (indicator is null)
            return;

        // Only quantize when the Win98 segmented block tile brush is active on this ProgressBar.
        if (bar.Foreground is not ITileBrush)
        {
            indicator.Clip = null;
            return;
        }

        var scale = (ThemeContext.Resolver?.Invoke()?.Active as Win98Theme)?.BaseSize ?? 1.0;
        var bounds = indicator.Bounds;
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            indicator.Clip = new RectangleGeometry(new Rect(0, 0, 0, 0));
            return;
        }

        if (bar.Orientation == Orientation.Horizontal)
        {
            var quantized = QuantizeLength(bounds.Width, scale);
            indicator.Clip = new RectangleGeometry(new Rect(0, 0, quantized, bounds.Height));
        }
        else
        {
            var quantized = QuantizeLength(bounds.Height, scale);
            var top = Math.Max(0, bounds.Height - quantized);
            indicator.Clip = new RectangleGeometry(new Rect(0, top, bounds.Width, quantized));
        }
    }

    #endregion Methods
}

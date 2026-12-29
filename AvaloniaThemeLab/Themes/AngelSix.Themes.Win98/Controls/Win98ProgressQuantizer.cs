using AngelSix.Themes.Default;

namespace AngelSix.Themes.Win98;

/// <summary>
/// Thin Windows 98 preset over <see cref="ProgressBarBehavior"/> for whole 8px chunks with 2px gaps.
/// </summary>
public static class Win98ProgressQuantizer
{
    #region Methods

    /// <summary>Ensures segmented progress bar quantization handlers are registered.</summary>
    public static void Register() => ProgressBarBehavior.EnsureRegistered();

    /// <summary>Computes the quantized pixel length for classic 8px Windows 98 progress chunks with 2px gaps.</summary>
    public static double QuantizeLength(double rawLength, double baseSize) =>
        ProgressBarBehavior.QuantizeLength(rawLength, segmentWidth: 8.0, segmentGap: 2.0, baseSize: baseSize);

    #endregion Methods
}

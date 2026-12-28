using System.Collections.Generic;

namespace AngelSix.Themes.Default;

/// <summary>Sample series bound by <see cref="LineGraph"/> design previews.</summary>
public static class LineGraphDesignData
{
    #region Properties

    /// <summary>Rising sample series for compact sparkline previews.</summary>
    public static IReadOnlyList<double> PreviewPositive { get; } =
        [3.27, 3.275, 3.285, 3.29, 3.282, 3.298, 3.312, 3.305, 3.322, 3.338, 3.345, 3.368];

    /// <summary>Falling sample series for compact sparkline previews.</summary>
    public static IReadOnlyList<double> PreviewNegative { get; } =
        [19.92, 19.90, 19.89, 19.91, 19.87, 19.86, 19.88, 19.84, 19.82, 19.80, 19.79, 19.76];

    /// <summary>High-resolution sample series for full instrument graph previews.</summary>
    public static IReadOnlyList<double> PreviewDetailed { get; } =
    [
        3.272, 3.278, 3.286, 3.281, 3.289, 3.297, 3.304, 3.298,
        3.306, 3.314, 3.319, 3.311, 3.305, 3.312, 3.321, 3.329,
        3.324, 3.318, 3.326, 3.335, 3.342, 3.336, 3.329, 3.338,
        3.347, 3.354, 3.349, 3.342, 3.351, 3.360, 3.356, 3.365
    ];

    #endregion Properties
}

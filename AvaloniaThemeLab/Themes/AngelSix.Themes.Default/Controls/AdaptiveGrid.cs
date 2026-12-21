using System;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>Responsive equal-width grid panel that computes its column count from available width and <see cref="MinItemWidth"/>.</summary>
public sealed partial class AdaptiveGrid : Panel
{
    #region Properties

    [Styled(Default = 240d, AffectsMeasure = true, AffectsArrange = true)]
    public partial double MinItemWidth { get; set; }

    [Styled(Default = 4, AffectsMeasure = true, AffectsArrange = true)]
    public partial int MaxColumns { get; set; }

    [Styled(Default = 16d, AffectsMeasure = true, AffectsArrange = true)]
    public partial double ColumnSpacing { get; set; }

    [Styled(Default = 16d, AffectsMeasure = true, AffectsArrange = true)]
    public partial double RowSpacing { get; set; }

    #endregion Properties

    #region Methods

    protected override Size MeasureOverride(Size availableSize)
    {
        var visible = CountVisibleChildren();
        if (visible == 0)
            return default;

        var columns = ComputeColumns(availableSize.Width, visible);
        var cellWidth = double.IsInfinity(availableSize.Width)
            ? Math.Max(1, MinItemWidth)
            : Math.Max(0, (availableSize.Width - ColumnSpacing * (columns - 1)) / columns);

        var rows = (visible + columns - 1) / columns;
        var rowHeights = new double[rows];
        var index = 0;

        foreach (var child in Children)
        {
            if (!child.IsVisible)
                continue;

            child.Measure(new Size(cellWidth, double.PositiveInfinity));
            var row = index / columns;
            rowHeights[row] = Math.Max(rowHeights[row], child.DesiredSize.Height);
            index++;
        }

        var totalHeight = RowSpacing * Math.Max(0, rows - 1);
        for (var r = 0; r < rows; r++)
            totalHeight += rowHeights[r];

        var totalWidth = double.IsInfinity(availableSize.Width)
            ? columns * cellWidth + ColumnSpacing * (columns - 1)
            : availableSize.Width;

        return new Size(totalWidth, totalHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var visible = CountVisibleChildren();
        if (visible == 0)
            return finalSize;

        var columns = ComputeColumns(finalSize.Width, visible);
        var cellWidth = Math.Max(0, (finalSize.Width - ColumnSpacing * (columns - 1)) / columns);
        var rows = (visible + columns - 1) / columns;
        var rowHeights = new double[rows];
        var index = 0;

        foreach (var child in Children)
        {
            if (!child.IsVisible)
                continue;

            var row = index / columns;
            rowHeights[row] = Math.Max(rowHeights[row], child.DesiredSize.Height);
            index++;
        }

        var rowOffsets = new double[rows];
        var y = 0d;
        for (var r = 0; r < rows; r++)
        {
            rowOffsets[r] = y;
            y += rowHeights[r] + RowSpacing;
        }

        index = 0;
        foreach (var child in Children)
        {
            if (!child.IsVisible)
                continue;

            var col = index % columns;
            var row = index / columns;
            var x = col * (cellWidth + ColumnSpacing);
            child.Arrange(new Rect(x, rowOffsets[row], cellWidth, rowHeights[row]));
            index++;
        }

        return finalSize;
    }

    private int CountVisibleChildren()
    {
        var count = 0;
        foreach (var child in Children)
        {
            if (child.IsVisible)
                count++;
        }

        return count;
    }

    private int ComputeColumns(double availableWidth, int visibleCount)
    {
        var maxCols = Math.Max(1, Math.Min(MaxColumns, visibleCount));
        if (double.IsInfinity(availableWidth) || availableWidth <= 0 || MinItemWidth <= 0)
            return maxCols;

        var fitting = (int)Math.Floor((availableWidth + ColumnSpacing) / (MinItemWidth + ColumnSpacing));
        return Math.Clamp(fitting, 1, maxCols);
    }

    #endregion Methods
}

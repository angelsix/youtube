using System;
using System.Linq;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>
/// Attached behaviour for a <see cref="DatePicker"/> button grid (<c>PART_ButtonContentGrid</c>) that replaces
/// Avalonia's hardcoded <c>78* / 132* / 78*</c> star weights with <c>Auto</c> for day/year and <c>*</c> for the
/// longest segment (month), eliminating dead whitespace at auto width and preventing clipping at narrow widths.
/// </summary>
public sealed partial class DatePickerBehavior
{
    #region Properties

    /// <summary>Enables compact segment column sizing on a <see cref="DatePicker"/> button content grid.</summary>
    [Attached<Grid>(Default = false)]
    public static readonly AttachedProperty<bool> FitSegmentsProperty;

    #endregion Properties

    #region Methods

    private static void OnFitSegmentsChanged(Grid grid, AvaloniaPropertyChangedEventArgs args)
    {
        grid.AttachedToVisualTree -= OnAttachedToVisualTree;
        grid.LayoutUpdated -= OnLayoutUpdated;

        if (args.NewValue is not true)
            return;

        grid.AttachedToVisualTree += OnAttachedToVisualTree;
        grid.LayoutUpdated += OnLayoutUpdated;
        ApplyColumnWidths(grid);
    }

    private static void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Grid grid)
            ApplyColumnWidths(grid);
    }

    private static void OnLayoutUpdated(object? sender, EventArgs e)
    {
        if (sender is Grid grid)
            ApplyColumnWidths(grid);
    }

    private static void ApplyColumnWidths(Grid grid)
    {
        var columns = grid.ColumnDefinitions;
        if (columns.Count == 0)
            return;

        var day = grid.Children.OfType<TextBlock>().FirstOrDefault(t => t.Name == "PART_DayTextBlock");
        var month = grid.Children.OfType<TextBlock>().FirstOrDefault(t => t.Name == "PART_MonthTextBlock");
        var year = grid.Children.OfType<TextBlock>().FirstOrDefault(t => t.Name == "PART_YearTextBlock");

        var starColumn = -1;
        if (month is { IsVisible: true })
            starColumn = Grid.GetColumn(month);
        else if (year is { IsVisible: true })
            starColumn = Grid.GetColumn(year);
        else if (day is { IsVisible: true })
            starColumn = Grid.GetColumn(day);

        foreach (var textBlock in new[] { day, month, year })
        {
            if (textBlock is null || !textBlock.IsVisible)
                continue;

            var colIndex = Grid.GetColumn(textBlock);
            if (colIndex < 0 || colIndex >= columns.Count)
                continue;

            var desired = colIndex == starColumn ? GridLength.Star : GridLength.Auto;
            if (columns[colIndex].Width != desired)
                columns[colIndex].Width = desired;
        }
    }

    #endregion Methods
}

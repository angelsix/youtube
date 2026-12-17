using Avalonia;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>Two outlined sheets with a transparent cut corner.</summary>
public sealed class PaperSheets : IllustratedLayer
{
    #region Fields

    internal const double RightInset = 5;
    internal const double FoldSize = 34;

    #endregion Fields

    #region Methods

    public override void Render(DrawingContext context)
    {
        var width = Bounds.Width - RightInset;
        var height = Bounds.Height - 6;
        if (width < 36 || height < 36)
            return;

        var stock = new SolidColorBrush(Palette.Sheet);
        var outline = new Pen(new SolidColorBrush(Palette.Outline));
        var edge = width - FoldSize;
        context.DrawGeometry(stock, outline, Polygon(
            new(4.5, 5.5), new(edge + 4, 5.5), new(width + 4, FoldSize + 5.5),
            new(width + 4, height + 5), new(4.5, height + 5)));
        context.DrawGeometry(stock, outline, Polygon(
            new(0.5, 0.5), new(edge, 0.5), new(width, FoldSize + 0.5),
            new(width, height), new(0.5, height)));
    }

    internal static StreamGeometry Polygon(params Point[] points)
    {
        var geometry = new StreamGeometry();
        using var path = geometry.Open();
        path.BeginFigure(points[0]);
        for (var i = 1; i < points.Length; i++)
            path.LineTo(points[i]);
        path.EndFigure(true);
        return geometry;
    }

    #endregion Methods
}

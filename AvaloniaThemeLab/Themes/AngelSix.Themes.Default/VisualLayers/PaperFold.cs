using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>The flap is a foreground layer so it covers the illustration's inset rules.</summary>
public sealed class PaperFold : IllustratedLayer
{
    #region Methods

    public override void Render(DrawingContext context)
    {
        var right = Bounds.Width - PaperSheets.RightInset;
        var left = right - PaperSheets.FoldSize;
        var bottom = PaperSheets.FoldSize + 0.5;
        if (left < 0 || Bounds.Height < bottom)
            return;

        var fold = new SolidColorBrush(Palette.Fold);
        context.DrawGeometry(fold, null, PaperSheets.Polygon(
            new(left, 0.5), new(right, bottom), new(left, bottom)));
    }

    #endregion Methods
}

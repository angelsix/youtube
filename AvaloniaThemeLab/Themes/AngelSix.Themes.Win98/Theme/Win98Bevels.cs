using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Media;

namespace AngelSix.Themes.Win98;

public partial class Win98Theme
{
    #region Bevel Shadows

    /// <summary>Raised 3D button bevel: inset -1 -1 dark, inset 1 1 white, inset -2 -2 shadow, inset 2 2 light-shadow.</summary>
    public BoxShadows Win98RaisedBevel => Bevel4(Win98DarkShadow, Win98Highlight, Win98Shadow, Win98LightShadow);

    /// <summary>Default (Enter) button bevel: 1px outer black outline around a raised 3D bevel.</summary>
    public BoxShadows Win98DefaultButtonBevel => new(
        Inset(-1, -1, Win98DarkShadow),
        [
            Inset(1, 1, Win98DarkShadow),
            Inset(-2, -2, Win98DarkShadow),
            Inset(2, 2, Win98Highlight),
            Inset(-3, -3, Win98Shadow),
            Inset(3, 3, Win98LightShadow)
        ]);

    /// <summary>Pressed 3D button bevel: inverted inset highlights and shadows.</summary>
    public BoxShadows Win98PressedBevel => Bevel4(Win98Highlight, Win98DarkShadow, Win98LightShadow, Win98Shadow);

    /// <summary>Outer window/dialog/popup bevel: light-shadow outer top-left, white inner top-left, dark outer bottom-right.</summary>
    public BoxShadows Win98WindowBevel => Bevel4(Win98DarkShadow, Win98LightShadow, Win98Shadow, Win98Highlight);

    /// <summary>Sunken input/list/tree/checkbox bevel: shadow outer top-left, dark inner top-left, white outer bottom-right.</summary>
    public BoxShadows Win98SunkenBevel => Bevel4(Win98Highlight, Win98Shadow, Win98LightShadow, Win98DarkShadow);

    /// <summary>Subtle 1px sunken status-bar pane bevel.</summary>
    public BoxShadows Win98StatusFieldBevel => new(
        Inset(-1, -1, Win98Highlight),
        [Inset(1, 1, Win98Shadow)]);

    /// <summary>Raised tab-item top/left/right bevel (no bottom shadow so the active tab merges into the tab panel).</summary>
    public BoxShadows Win98TabBevel => new(
        Inset(-1, 0, Win98DarkShadow),
        [
            Inset(1, 1, Win98LightShadow),
            Inset(-2, 0, Win98Shadow),
            Inset(2, 2, Win98Highlight)
        ]);

    /// <summary>Sunken 2px slider track groove.</summary>
    public BoxShadows Win98TrackGrooveBevel => new(
        Inset(-1, -1, Win98Highlight),
        [Inset(1, 1, Win98DarkShadow)]);

    #endregion Bevel Shadows

    #region Pattern and Gradient Brushes

    /// <summary>Horizontal classic Windows 98 active titlebar gradient (#000080 to #1084D0).</summary>
    [ThemeFallback(nameof(BannerFill))]
    public IBrush Win98TitleBarBrush => new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
        GradientStops =
        [
            new GradientStop(Win98TitleActiveStart, 0),
            new GradientStop(Win98TitleActiveEnd, 1)
        ]
    };

    /// <summary>Horizontal classic Windows 98 inactive titlebar gradient (#808080 to #B5B5B5).</summary>
    [ThemeFallback(nameof(PageRule))]
    public IBrush Win98InactiveTitleBarBrush => new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
        GradientStops =
        [
            new GradientStop(Win98TitleInactiveStart, 0),
            new GradientStop(Win98TitleInactiveEnd, 1)
        ]
    };

    /// <summary>2x2 pixel checkerboard dither pattern for authentic Windows 98 scrollbar tracks.</summary>
    [ThemeFallback(nameof(SurfaceDefault))]
    public IBrush Win98DitherTrackBrush => CreateDitherBrush(Win98Highlight, Win98Face);

    /// <summary>Iconic Windows 98 segmented navy progress blocks (10px block + 2px gap).</summary>
    [ThemeFallback(nameof(AccentPrimary))]
    public IBrush Win98ProgressBlockBrush => CreateSegmentedProgressBrush(Win98SelectionFill);

    #endregion Pattern and Gradient Brushes

    #region Methods

    private BoxShadow Inset(double x, double y, Color color) => new()
    {
        IsInset = true,
        OffsetX = x * BaseSize,
        OffsetY = y * BaseSize,
        Color = color
    };

    private BoxShadows Bevel4(Color outerBottomRight, Color outerTopLeft, Color innerBottomRight, Color innerTopLeft) => new(
        Inset(-1, -1, outerBottomRight),
        [
            Inset(1, 1, outerTopLeft),
            Inset(-2, -2, innerBottomRight),
            Inset(2, 2, innerTopLeft)
        ]);

    private IBrush CreateDitherBrush(Color light, Color dark)
    {
        var pixel = Math.Max(1.0, BaseSize);
        var tile = pixel * 2;
        var lightBrush = new SolidColorBrush(light);
        var darkBrush = new SolidColorBrush(dark);
        var group = new DrawingGroup();
        group.Children.Add(new GeometryDrawing { Brush = lightBrush, Geometry = new RectangleGeometry(new Rect(0, 0, tile, tile)) });
        group.Children.Add(new GeometryDrawing { Brush = darkBrush, Geometry = new RectangleGeometry(new Rect(0, 0, pixel, pixel)) });
        group.Children.Add(new GeometryDrawing { Brush = darkBrush, Geometry = new RectangleGeometry(new Rect(pixel, pixel, pixel, pixel)) });
        return new DrawingBrush
        {
            Drawing = group,
            TileMode = TileMode.Tile,
            Stretch = Stretch.None,
            SourceRect = new RelativeRect(0, 0, tile, tile, RelativeUnit.Absolute),
            DestinationRect = new RelativeRect(0, 0, tile, tile, RelativeUnit.Absolute)
        };
    }

    private IBrush CreateSegmentedProgressBrush(Color blockColor)
    {
        var blockWidth = 10 * BaseSize;
        var gap = 2 * BaseSize;
        var stride = blockWidth + gap;
        var height = 32 * BaseSize;
        var group = new DrawingGroup();
        group.Children.Add(new GeometryDrawing
        {
            Brush = new SolidColorBrush(blockColor),
            Geometry = new RectangleGeometry(new Rect(0, 0, blockWidth, height))
        });
        return new DrawingBrush
        {
            Drawing = group,
            TileMode = TileMode.Tile,
            Stretch = Stretch.None,
            SourceRect = new RelativeRect(0, 0, stride, height, RelativeUnit.Absolute),
            DestinationRect = new RelativeRect(0, 0, stride, height, RelativeUnit.Absolute)
        };
    }

    #endregion Methods
}

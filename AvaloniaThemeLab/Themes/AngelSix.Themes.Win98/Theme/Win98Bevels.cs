using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Media;

namespace AngelSix.Themes.Win98;

public partial class Win98Theme
{
    #region Fields

    private (bool IsDark, double Scale)? _win98BrushCacheKey;
    private IBrush? _win98TitleBarBrush;
    private IBrush? _win98InactiveTitleBarBrush;
    private IBrush? _win98StartBannerBrush;
    private IBrush? _win98DitherTrackBrush;
    private IBrush? _win98ProgressBlockBrush;
    private IBrush? _win98SliderThumbBrush;
    private IBrush? _win98SliderVerticalThumbBrush;

    #endregion Fields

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

    /// <summary>Top-edge raised highlight bevel for the classic bottom Windows 98 taskbar.</summary>
    public BoxShadows Win98TaskbarBevel => new(
        Inset(0, 1, Win98Highlight),
        [Inset(0, 2, Win98LightShadow)]);

    /// <summary>Sunken 2px slider track groove.</summary>
    public BoxShadows Win98TrackGrooveBevel => new(
        Inset(-1, -1, Win98Highlight),
        [Inset(1, 1, Win98DarkShadow)]);

    #endregion Bevel Shadows

    #region Pattern and Gradient Brushes

    /// <summary>Horizontal classic Windows 98 active titlebar gradient (#000080 to #1084D0).</summary>
    [ThemeFallback(nameof(BannerFill))]
    public IBrush Win98TitleBarBrush { get { EnsureWin98BrushCache(); return _win98TitleBarBrush!; } }

    /// <summary>Horizontal classic Windows 98 inactive titlebar gradient (#808080 to #B5B5B5).</summary>
    [ThemeFallback(nameof(PageRule))]
    public IBrush Win98InactiveTitleBarBrush { get { EnsureWin98BrushCache(); return _win98InactiveTitleBarBrush!; } }

    /// <summary>Vertical classic Windows 98 Start Menu sidebar gradient (bottom #000080 navy to top #1084D0 sky blue).</summary>
    [ThemeFallback(nameof(BannerFill))]
    public IBrush Win98StartBannerBrush { get { EnsureWin98BrushCache(); return _win98StartBannerBrush!; } }

    /// <summary>2x2 pixel checkerboard dither pattern for authentic Windows 98 scrollbar tracks and active taskbar buttons.</summary>
    [ThemeFallback(nameof(SurfaceDefault))]
    public IBrush Win98DitherTrackBrush { get { EnsureWin98BrushCache(); return _win98DitherTrackBrush!; } }

    /// <summary>Iconic Windows 98 segmented navy progress blocks (8px block + 2px gap).</summary>
    [ThemeFallback(nameof(AccentPrimary))]
    public IBrush Win98ProgressBlockBrush { get { EnsureWin98BrushCache(); return _win98ProgressBlockBrush!; } }

    /// <summary>Classic Windows 98 11x21 pointed-bottom 3D bevelled horizontal trackbar thumb.</summary>
    [ThemeFallback(nameof(SurfaceDefault))]
    public IBrush Win98SliderThumbBrush { get { EnsureWin98BrushCache(); return _win98SliderThumbBrush!; } }

    /// <summary>Classic Windows 98 21x11 pointed-right 3D bevelled vertical trackbar thumb.</summary>
    [ThemeFallback(nameof(SurfaceDefault))]
    public IBrush Win98SliderVerticalThumbBrush { get { EnsureWin98BrushCache(); return _win98SliderVerticalThumbBrush!; } }

    #endregion Pattern and Gradient Brushes

    #region Methods

    private void EnsureWin98BrushCache()
    {
        var key = (EffectiveIsDark, BaseSize);
        if (_win98BrushCacheKey == key)
            return;

        _win98BrushCacheKey = key;
        _win98TitleBarBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Win98TitleActiveStart, 0),
                new GradientStop(Win98TitleActiveEnd, 1)
            ]
        };
        _win98InactiveTitleBarBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Win98TitleInactiveStart, 0),
                new GradientStop(Win98TitleInactiveEnd, 1)
            ]
        };
        _win98StartBannerBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.5, 1, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.5, 0, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Win98TitleActiveStart, 0),
                new GradientStop(Win98TitleActiveEnd, 1)
            ]
        };
        _win98DitherTrackBrush = CreateDitherBrush(Win98Highlight, Win98Face);
        _win98ProgressBlockBrush = CreateSegmentedProgressBrush(Win98SelectionFill);
        _win98SliderThumbBrush = CreateSliderThumbBrush(vertical: false);
        _win98SliderVerticalThumbBrush = CreateSliderThumbBrush(vertical: true);
    }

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
        var blockWidth = 8 * BaseSize;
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

    private IBrush CreateSliderThumbBrush(bool vertical)
    {
        var group = new DrawingGroup();
        var face = new SolidColorBrush(Win98Face);
        var highlight = new Pen(new SolidColorBrush(Win98Highlight), 1);
        var lightShadow = new Pen(new SolidColorBrush(Win98LightShadow), 1);
        var shadow = new Pen(new SolidColorBrush(Win98Shadow), 1);
        var darkShadow = new Pen(new SolidColorBrush(Win98DarkShadow), 1);

        if (!vertical)
        {
            // Classic 11x21 Windows 98 pointed-bottom trackbar thumb
            group.Children.Add(new GeometryDrawing
            {
                Brush = face,
                Geometry = StreamGeometry.Parse("M 0,0 L 11,0 L 11,15 L 5.5,21 L 0,15 Z")
            });
            group.Children.Add(new GeometryDrawing { Pen = highlight, Geometry = StreamGeometry.Parse("M 0.5,15 L 0.5,0.5 L 10,0.5") });
            group.Children.Add(new GeometryDrawing { Pen = highlight, Geometry = StreamGeometry.Parse("M 0.5,15 L 5.5,20") });
            group.Children.Add(new GeometryDrawing { Pen = lightShadow, Geometry = StreamGeometry.Parse("M 1.5,14.5 L 1.5,1.5 L 9,1.5") });
            group.Children.Add(new GeometryDrawing { Pen = shadow, Geometry = StreamGeometry.Parse("M 9.5,1.5 L 9.5,14.5 L 5.5,18.5") });
            group.Children.Add(new GeometryDrawing { Pen = darkShadow, Geometry = StreamGeometry.Parse("M 10.5,0.5 L 10.5,15 L 5.5,20.5") });
            return new DrawingBrush
            {
                Drawing = group,
                Stretch = Stretch.Fill,
                SourceRect = new RelativeRect(0, 0, 11, 21, RelativeUnit.Absolute)
            };
        }

        // Classic 21x11 Windows 98 pointed-right vertical trackbar thumb
        group.Children.Add(new GeometryDrawing
        {
            Brush = face,
            Geometry = StreamGeometry.Parse("M 0,0 L 15,0 L 21,5.5 L 15,11 L 0,11 Z")
        });
        group.Children.Add(new GeometryDrawing { Pen = highlight, Geometry = StreamGeometry.Parse("M 0.5,10 L 0.5,0.5 L 15,0.5") });
        group.Children.Add(new GeometryDrawing { Pen = lightShadow, Geometry = StreamGeometry.Parse("M 1.5,9 L 1.5,1.5 L 14.5,1.5") });
        group.Children.Add(new GeometryDrawing { Pen = shadow, Geometry = StreamGeometry.Parse("M 1.5,9.5 L 14.5,9.5 L 18.5,5.5") });
        group.Children.Add(new GeometryDrawing { Pen = darkShadow, Geometry = StreamGeometry.Parse("M 0.5,10.5 L 15,10.5 L 20.5,5.5") });
        return new DrawingBrush
        {
            Drawing = group,
            Stretch = Stretch.Fill,
            SourceRect = new RelativeRect(0, 0, 21, 11, RelativeUnit.Absolute)
        };
    }

    #endregion Methods
}

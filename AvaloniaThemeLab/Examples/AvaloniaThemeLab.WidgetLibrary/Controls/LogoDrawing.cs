using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Platform;
using AvaloniaThemeLab.WidgetLibrary.ViewModels;

namespace AvaloniaThemeLab.WidgetLibrary.Controls;

/// <summary>Reveals the separate pen strokes of a supplied SVG by contour length.</summary>
public sealed class LogoDrawing : Control
{
    private (Geometry Shape, Pen Pen)[]? _strokes;
    private Rect _viewBox;

    public static readonly StyledProperty<IntroFrame?> FrameProperty =
        AvaloniaProperty.Register<LogoDrawing, IntroFrame?>(nameof(Frame));

    public static readonly StyledProperty<Color> InkProperty =
        AvaloniaProperty.Register<LogoDrawing, Color>(nameof(Ink));

    public Color Ink { get => GetValue(InkProperty); set => SetValue(InkProperty, value); }

    public IntroFrame? Frame
    {
        get => GetValue(FrameProperty);
        set => SetValue(FrameProperty, value);
    }

    public string? Asset { get; set; }

    /// <summary>The soft edge starts above the colour layer and finishes below it.</summary>
    public static FuncValueConverter<double, IBrush> ColourMask { get; } = new(progress =>
    {
        const double feather = 0.48;
        var edge = progress * (1 + feather);
        return new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, edge - feather, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, edge, RelativeUnit.Relative),
            GradientStops = [new GradientStop(Colors.Black, 0), new GradientStop(Colors.Transparent, 1)]
        };
    });

    static LogoDrawing()
    {
        AffectsRender<LogoDrawing>(FrameProperty, InkProperty);
        InkProperty.Changed.AddClassHandler<LogoDrawing>((drawing, _) => drawing._strokes = null);
    }

    public override void Render(DrawingContext context)
    {
        if (Frame is not { } frame || Bounds.Width <= 0 || Bounds.Height <= 0)
            return;
        if (_strokes is null)
            LoadStrokes();

        var scale = Math.Min(Bounds.Width / _viewBox.Width, Bounds.Height / _viewBox.Height);
        using var transform = context.PushTransform(
            Matrix.CreateTranslation(-_viewBox.Center.X, -_viewBox.Center.Y) * Matrix.CreateScale(scale, scale) *
            Matrix.CreateTranslation(Bounds.Width / 2, Bounds.Height / 2));
        for (var i = 0; i < _strokes!.Length; i++)
        {
            var progress = Asset is null ? (i == 0 ? frame.Underline : frame.Echo)
                : i switch { 0 => frame.Six, 1 => frame.Splash, _ => frame.Drops };
            var (shape, pen) = _strokes[i];
            if (progress >= 1)
                context.DrawGeometry(null, pen, shape);
            else if (progress > 0 && shape.TryGetSegment(0, shape.ContourLength * progress, true, out var segment))
                context.DrawGeometry(null, pen, segment);
        }
    }

    private void LoadStrokes()
    {
        if (Asset is null)
        {
            _viewBox = new Rect(0, 0, 260, 22);
            _strokes =
            [
                (Geometry.Parse("M6 15 C74 6 178 5 254 12"), new Pen(new SolidColorBrush(Ink), 3.6, lineCap: PenLineCap.Round)),
                (Geometry.Parse("M18 19 C92 12 184 11 240 16"), new Pen(new SolidColorBrush(Ink, 0.45), 1.8, lineCap: PenLineCap.Round))
            ];
            return;
        }

        using var stream = AssetLoader.Open(new Uri(Asset));
        var svg = XDocument.Load(stream).Root!;
        _viewBox = Rect.Parse(svg.Attribute("viewBox")!.Value);
        _strokes = [.. svg.Descendants(svg.Name.Namespace + "path")
            .Where(path => path.Attribute("stroke-width") is not null)
            .Select(path => (Geometry.Parse(path.Attribute("d")!.Value),
                new Pen(new SolidColorBrush(Ink),
                    double.Parse(path.Attribute("stroke-width")!.Value, CultureInfo.InvariantCulture),
                    lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round)))];
    }
}

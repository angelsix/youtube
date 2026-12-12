using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaThemeLab.Tests;

/// <summary>Large corner radii, drawn the way a person sees them.</summary>
public sealed class CornerRadiusTests
{
    /// <summary>A hue strip's color fills the same rounded shape as the checkerboard behind it.</summary>
    [AvaloniaFact]
    public void A_hue_strip_fills_its_whole_pill_at_a_large_radius()
    {
        var slider = new ColorSlider
        {
            Orientation = Orientation.Vertical,
            ColorModel = ColorModel.Hsva,
            ColorComponent = ColorComponent.Component1,
            IsAlphaVisible = false,
            IsPerceptive = true,
            Height = 256,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };

        Render(slider, 4, 1, frame =>
        {
            var origin = slider.TranslatePoint(new Point(0, 0), TopLevel.GetTopLevel(slider)!)!.Value;
            // Inside a 12px pill cap, outside the oval the uncapped fill draws
            var (r, g, b) = Rgb(frame, (int)origin.X + 2, (int)origin.Y + 14);
            var saturation = Math.Max(r, Math.Max(g, b)) - Math.Min(r, Math.Min(g, b));

            Assert.True(saturation > 60,
                $"At (2,14) inside the strip's pill the color strip leaves a grey pixel ({r},{g},{b}): its fill stops short of the pill.");
        });
    }

    /// <summary>The strip's color reaches both of its ends at any radius.</summary>
    [AvaloniaTheory]
    [InlineData(1.0)]
    [InlineData(1.5)]
    [InlineData(4.0)]
    public void A_hue_strip_is_colored_to_both_ends(double radiusScale)
    {
        var slider = new ColorSlider
        {
            Orientation = Orientation.Vertical,
            ColorModel = ColorModel.Hsva,
            ColorComponent = ColorComponent.Component1,
            IsAlphaVisible = false,
            IsPerceptive = true,
            Height = 256,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };

        Render(slider, radiusScale, 1, frame =>
        {
            var origin = slider.TranslatePoint(new Point(0, 0), TopLevel.GetTopLevel(slider)!)!.Value;
            var x = (int)(origin.X + slider.Bounds.Width / 2);
            foreach (var y in new[] { (int)origin.Y + 3, (int)(origin.Y + slider.Bounds.Height) - 4 })
            {
                var (r, g, b) = Rgb(frame, x, y);
                Assert.True(Math.Max(r, Math.Max(g, b)) - Math.Min(r, Math.Min(g, b)) > 60,
                    $"RadiusScale {radiusScale}: ({x},{y}) on the strip's centre line paints grey ({r},{g},{b}): the color stops short of the end.");
            }
        });
    }

    /// <summary>A list's frame keeps its rounded corner when it has no padding.</summary>
    [AvaloniaFact]
    public void A_list_keeps_its_corner_arc_with_no_padding()
    {
        var list = new ListBox
        {
            Width = 200,
            Height = 200,
            ItemsSource = new[] { "AutoCompleteBox", "Button", "ButtonSpinner" },
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };

        Render(list, 4, 0, frame =>
        {
            var origin = list.TranslatePoint(new Point(0, 0), TopLevel.GetTopLevel(list)!)!.Value;
            var radius = list.CornerRadius.TopLeft;
            // The frame's stroke at 45 degrees round its top-left arc
            var offset = (int)Math.Round(radius - radius / Math.Sqrt(2));
            var arc = Rgb(frame, (int)origin.X + offset, (int)origin.Y + offset);
            var inside = Rgb(frame, (int)origin.X + 100, (int)origin.Y + 190);

            Assert.True(arc != inside,
                $"The list's top-left arc (r={radius}) at ({offset},{offset}) paints {arc}, the same as its interior: something square covers the frame's corner.");
        });
    }

    /// <summary>A hovered spinner arrow on the frame's edge follows the field's own large radius, never a square corner.</summary>
    [AvaloniaTheory]
    [InlineData(Location.Right)]
    [InlineData(Location.Left)]
    public void A_hovered_spinner_arrow_stays_inside_a_large_field_radius(Location location)
    {
        var field = new NumericUpDown
        {
            Width = 180,
            CornerRadius = new CornerRadius(20),
            Value = 50,
            ButtonSpinnerLocation = location,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };
        var window = new Window { Width = 260, Height = 120, Content = new Panel { Margin = new Thickness(20), Children = { field } } };
        TestTheme.With(null);
        try
        {
            window.Show();
            Settle(window);

            var arrow = field.GetVisualDescendants().OfType<RepeatButton>().Single(b => b.Name == "PART_IncreaseButton");
            var face = arrow.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_Face");
            // The field's 20 radius less half its 1px stroke, on the two corners touching the frame
            var outer = location == Location.Right
                ? (face.CornerRadius.TopRight, face.CornerRadius.BottomRight)
                : (face.CornerRadius.TopLeft, face.CornerRadius.BottomLeft);
            Assert.Equal((19.5, 19.5), outer);

            // A pixel just inside the field's outer corner, outside its curve, on the arrow's side
            var corner = location == Location.Right ? new Point(field.Bounds.Width - 3, 2) : new Point(2, 2);
            var probe = field.TranslatePoint(corner, window)!.Value;
            var before = Rgb(window.CaptureRenderedFrame()!, (int)probe.X, (int)probe.Y);

            window.MouseMove(arrow.TranslatePoint(new Point(arrow.Bounds.Width / 2, arrow.Bounds.Height / 2), window)!.Value);
            Settle(window);
            Assert.True(arrow.IsPointerOver, "The arrow under the pointer is not hovered, so the probe proves nothing.");
            var after = Rgb(window.CaptureRenderedFrame()!, (int)probe.X, (int)probe.Y);

            Assert.True(before == after,
                $"{location}: hovering the arrow paints {after} outside the field's curve at {corner}, where the window shows {before}.");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>A live change in either direction always reaches the drawn frames.</summary>
    [AvaloniaFact]
    public void A_live_radius_change_always_reaches_the_drawn_frame()
    {
        var view = new ColorView { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        var window = new Window { Width = 600, Height = 600, Content = view };
        TestTheme.With(t => { t.RadiusScale = 1; });
        try
        {
            window.Show();
            Settle(window);

            Border getStrip() => view.GetVisualDescendants().OfType<ColorSlider>().First().GetVisualDescendants().OfType<Border>().Single(b => b.Name == "Strip");
            Border getSpectrumFrame() => view.GetVisualDescendants().OfType<ColorSpectrum>().Single().GetVisualDescendants().OfType<Border>().Single(b => b.Name == "BorderRectangle");

            var report = new List<string>();
            foreach (var scale in new[] { 1.0, 4.0, 0.5, 4.0, 1.0 })
            {
                TestTheme.With(t => { t.RadiusScale = scale; });
                Settle(window);
                // RadiusMd 12 on the 24px strip, RadiusSm 6 on the 256px spectrum, both times the scale
                var strip = getStrip();
                var frame = getSpectrumFrame();
                if (strip.CornerRadius != new CornerRadius(12 * scale))
                    report.Add($"RadiusScale {scale}: strip radius {strip.CornerRadius}, theme says {12 * scale}");
                if (frame.CornerRadius != new CornerRadius(6 * scale))
                    report.Add($"RadiusScale {scale}: spectrum frame radius {frame.CornerRadius}, theme says {6 * scale}");
                var outline = view.GetVisualDescendants().OfType<ColorSlider>().First().GetVisualDescendants().OfType<Border>().Single(b => b.Name == "Outline");
                if (outline.CornerRadius != new CornerRadius(12 * scale))
                    report.Add($"RadiusScale {scale}: strip outline radius {outline.CornerRadius}, theme says {12 * scale}");
            }

            Assert.True(report.Count == 0, string.Join("; ", report));
        }
        finally
        {
            window.Close();
        }
    }

    private static void AwaitStrips(Window window)
    {
        static bool current(ColorSlider slider) =>
            slider.Background is ImageBrush { Source: Bitmap bitmap }
            && Math.Abs(bitmap.PixelSize.Width - slider.Bounds.Width) <= 1
            && Math.Abs(bitmap.PixelSize.Height - slider.Bounds.Height) <= 1;

        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (!window.GetVisualDescendants().OfType<ColorSlider>().All(current) && DateTime.UtcNow < deadline)
        {
            Thread.Sleep(10);
            Dispatcher.UIThread.RunJobs();
        }
    }

    private static void Settle(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    // A theme of the test's own, pinned to this window only.
    private static void Render(Control control, double radiusScale, double spacingScale, Action<WriteableBitmap> check)
    {
        var window = new Window { Width = 400, Height = 400, Content = new Panel { Margin = new Thickness(20), Children = { control } } };
        TestTheme.With(t => { t.RadiusScale = radiusScale; t.SpacingScale = spacingScale; });
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            AwaitStrips(window);
            // Not disposed: the headless platform owns the frame it hands back
            check(window.CaptureRenderedFrame()!);
        }
        finally
        {
            window.Close();
        }
    }

    // Bounds-checked: a coordinate outside the frame fails the test rather than reading past the buffer
    private static (int R, int G, int B) Rgb(WriteableBitmap frame, int x, int y)
    {
        Assert.InRange(x, 0, frame.PixelSize.Width - 1);
        Assert.InRange(y, 0, frame.PixelSize.Height - 1);

        var pixel = new int[1];
        var handle = System.Runtime.InteropServices.GCHandle.Alloc(pixel, System.Runtime.InteropServices.GCHandleType.Pinned);
        try
        {
            frame.CopyPixels(new PixelRect(x, y, 1, 1), handle.AddrOfPinnedObject(), sizeof(int), sizeof(int));
        }
        finally
        {
            handle.Free();
        }

        var value = (uint)pixel[0];
        return ((int)((value >> 16) & 0xFF), (int)((value >> 8) & 0xFF), (int)(value & 0xFF));
    }

}

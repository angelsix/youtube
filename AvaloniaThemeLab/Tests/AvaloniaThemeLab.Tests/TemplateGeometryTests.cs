using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaThemeLab.Tests;

/// <summary>Geometry the theme's templates promise, measured on real themed controls in a headless window.</summary>
public sealed class TemplateGeometryTests
{
    /// <summary>A scroll bar's arrows sit dead centre in their buttons, across the bar and along it.</summary>
    [AvaloniaTheory]
    [InlineData(Orientation.Vertical)]
    [InlineData(Orientation.Horizontal)]
    public void Scroll_bar_arrows_are_centred_in_their_buttons(Orientation orientation)
    {
        var bar = new ScrollBar
        {
            Orientation = orientation,
            AllowAutoHide = false,
            Minimum = 0,
            Maximum = 100,
            ViewportSize = 50,
            Width = orientation == Orientation.Vertical ? double.NaN : 240,
            Height = orientation == Orientation.Vertical ? 240 : double.NaN,
        };
        var window = Show(bar);
        try
        {
            foreach (var (button, icon) in new[] { ("PART_LineUpButton", "PART_LineUpIcon"), ("PART_LineDownButton", "PART_LineDownIcon") })
            {
                var host = bar.GetVisualDescendants().OfType<RepeatButton>().Single(b => b.Name == button);
                var glyph = bar.GetVisualDescendants().OfType<PathIcon>().Single(p => p.Name == icon);
                var hostCentre = Centre(host, window);
                var glyphCentre = Centre(glyph, window);

                Assert.True(Math.Abs(hostCentre.X - glyphCentre.X) <= 0.5,
                    $"{orientation} {icon}: centre x {glyphCentre.X:0.##} but its button's is {hostCentre.X:0.##}");
                Assert.True(Math.Abs(hostCentre.Y - glyphCentre.Y) <= 0.5,
                    $"{orientation} {icon}: centre y {glyphCentre.Y:0.##} but its button's is {hostCentre.Y:0.##}");
            }
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>A ColorView is an editor made of parts that each draw their own frame, so it draws none itself.</summary>
    [AvaloniaFact]
    public void A_color_view_draws_no_frame_of_its_own()
    {
        var view = new ColorView();
        var window = Show(view);
        try
        {
            var parts = new HashSet<Visual>(view.GetVisualDescendants().Where(v => v is ColorSpectrum or ColorSlider or ColorPreviewer or TextBox));
            var chrome = view.GetVisualDescendants()
                .Where(v => !parts.Any(p => p == v || p.IsVisualAncestorOf(v)))
                .OfType<Control>()
                .Where(c => c switch
                {
                    Border b => b.Background is not null || b.BorderThickness != default,
                    Panel p => p.Background is not null,
                    ContentPresenter cp => cp.Background is not null || cp.BorderThickness != default,
                    _ => false,
                })
                .Select(c => $"{c.GetType().Name}#{c.Name}")
                .ToList();

            Assert.True(chrome.Count == 0, "ColorView paints chrome of its own: " + string.Join(", ", chrome));
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>A TextBox with an explicit narrow Width shrinks to that Width instead of clamping at 64px.</summary>
    [AvaloniaTheory]
    [InlineData(40)]
    [InlineData(60)]
    public void TextBox_respects_narrow_explicit_width(double width)
    {
        var box = new TextBox { Width = width };
        var window = Show(box);
        try
        {
            Assert.Equal(width, box.Bounds.Width, 0.5);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>An empty CheckBox sizes to its box without reserving 64px MinWidth or content padding.</summary>
    [AvaloniaFact]
    public void Empty_CheckBox_does_not_reserve_content_space()
    {
        var checkBox = new CheckBox();
        var window = Show(checkBox);
        try
        {
            var box = checkBox.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "NormalRectangle");
            Assert.Equal(box.Bounds.Width, checkBox.Bounds.Width, 0.5);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>A TextBox's internal ScrollViewer carries zero corner radius so text and selection corners are never clipped.</summary>
    [AvaloniaFact]
    public void TextBox_internal_ScrollViewer_has_zero_CornerRadius()
    {
        var box = new TextBox { Text = "1234567891", Width = 180 };
        var calendarPicker = new CalendarDatePicker { SelectedDate = new DateTime(2026, 12, 25), Width = 180 };
        var panel = new StackPanel { Spacing = 8, Children = { box, calendarPicker } };
        var window = Show(panel);
        try
        {
            var boxScroller = box.GetVisualDescendants().OfType<ScrollViewer>().Single(s => s.Name == "PART_ScrollViewer");
            var boxPresenter = boxScroller.GetVisualDescendants().OfType<ScrollContentPresenter>().Single(p => p.Name == "PART_ContentPresenter");
            Assert.Equal(new CornerRadius(0), boxScroller.CornerRadius);
            Assert.Equal(new CornerRadius(0), boxPresenter.CornerRadius);

            var pickerBox = calendarPicker.GetVisualDescendants().OfType<TextBox>().Single(t => t.Name == "PART_TextBox");
            var pickerScroller = pickerBox.GetVisualDescendants().OfType<ScrollViewer>().Single(s => s.Name == "PART_ScrollViewer");
            var pickerPresenter = pickerScroller.GetVisualDescendants().OfType<ScrollContentPresenter>().Single(p => p.Name == "PART_ContentPresenter");
            Assert.Equal(new CornerRadius(0), pickerScroller.CornerRadius);
            Assert.Equal(new CornerRadius(0), pickerPresenter.CornerRadius);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>A narrow ScrollBar clamps its thumb within the bar's explicit cross-axis thickness.</summary>
    [AvaloniaTheory]
    [InlineData(Orientation.Vertical, 8)]
    [InlineData(Orientation.Horizontal, 8)]
    public void ScrollBar_narrow_thickness_propagates_to_thumb(Orientation orientation, double thickness)
    {
        var bar = new ScrollBar
        {
            Orientation = orientation,
            AllowAutoHide = false,
            Minimum = 0,
            Maximum = 100,
            ViewportSize = 50,
            Width = orientation == Orientation.Vertical ? thickness : 240,
            Height = orientation == Orientation.Vertical ? 240 : thickness,
        };
        var window = Show(bar);
        try
        {
            var thumb = bar.GetVisualDescendants().OfType<Thumb>().Single(t => t.Name == "PART_Thumb");
            var thumbCross = orientation == Orientation.Vertical ? thumb.Bounds.Width : thumb.Bounds.Height;
            Assert.True(thumbCross <= thickness + 0.5,
                $"{orientation} ScrollBar thickness={thickness}: PART_Thumb cross-axis was {thumbCross:0.##}, overflowing the bar");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Default ComboBox and TextBox render at the same height on a horizontal row.</summary>
    [AvaloniaFact]
    public void ComboBox_and_TextBox_share_the_same_default_height()
    {
        var comboEmpty = new ComboBox();
        var comboFilled = new ComboBox { ItemsSource = new[] { "test" }, SelectedIndex = 0 };
        var textBox = new TextBox { Text = "test" };
        var panel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Children = { comboEmpty, comboFilled, textBox },
        };
        var window = Show(panel);
        try
        {
            Assert.Equal(comboEmpty.Bounds.Height, textBox.Bounds.Height, 0.5);
            Assert.Equal(comboFilled.Bounds.Height, textBox.Bounds.Height, 0.5);
        }
        finally
        {
            window.Close();
        }
    }

    private static Window Show(Control content)
    {
        var window = new Window { Width = 600, Height = 600, Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        return window;
    }

    private static Point Centre(Visual visual, Visual root)
    {
        var origin = visual.TranslatePoint(new Point(0, 0), root)!.Value;
        return new Point(origin.X + visual.Bounds.Width / 2, origin.Y + visual.Bounds.Height / 2);
    }
}

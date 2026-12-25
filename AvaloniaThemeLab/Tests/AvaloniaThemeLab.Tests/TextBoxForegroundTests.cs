using System;
using System.Linq;
using System.Runtime.InteropServices;
using AngelSix.ThemeEngine.Generated;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaThemeLab.Tests;

/// <summary>
/// A TextBox's Foreground (local, state-styled, or region/accent-resolved) must flow past its internal ScrollViewer
/// to PART_TextPresenter without altering PART_Placeholder or breaking ThemeRegion.IsDark / Accent.Kind ink.
/// </summary>
public sealed class TextBoxForegroundTests
{
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Local_foreground_on_textbox_reaches_text_presenter_and_renders_red_ink(bool isDark)
    {
        var box = new TextBox
        {
            Width = 220,
            Text = "MMMMMM",
            PlaceholderText = "Placeholder",
            Foreground = Brushes.Red,
        };

        Render(box, isDark, (window, frame) =>
        {
            var presenter = FindTextPresenter(box);
            var placeholder = FindPlaceholder(box);

            var presenterForeground = TextElement.GetForeground(presenter);
            Assert.Equal(Colors.Red, ColorOf(presenterForeground));

            // Negative: placeholder keeps PlaceholderForeground, never inherits the caller's Red text override.
            Assert.NotEqual(Colors.Red, ColorOf(placeholder.Foreground));

            // Rendered pixels inside PART_TextPresenter must contain red ink.
            var redPixels = CountPixels(frame, BoundsInWindow(presenter, window),
                (r, g, b) => r > 180 && g < 90 && b < 90);
            Assert.True(redPixels > 20,
                $"Expected red rendered text pixels inside PART_TextPresenter (isDark={isDark}), found {redPixels}.");
        });
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Disabled_textbox_foreground_reaches_text_presenter(bool isDark)
    {
        var enabled = new TextBox { Width = 220, Text = "Enabled" };
        var disabled = new TextBox { Width = 220, Text = "Disabled", IsEnabled = false };
        var panel = new StackPanel { Spacing = 8, Children = { enabled, disabled } };

        Render(panel, isDark, (_, _) =>
        {
            var enabledPresenter = FindTextPresenter(enabled);
            var disabledPresenter = FindTextPresenter(disabled);

            var enabledColor = ColorOf(TextElement.GetForeground(enabledPresenter));
            var disabledBoxColor = ColorOf(disabled.Foreground);
            var disabledPresenterColor = ColorOf(TextElement.GetForeground(disabledPresenter));

            Assert.Equal(disabledBoxColor, disabledPresenterColor);
            Assert.NotEqual(enabledColor, disabledPresenterColor);
        });
    }

    [AvaloniaFact]
    public void Dark_region_and_accent_inheritance_still_reach_text_presenter()
    {
        var lightBox = new TextBox { Width = 220, Text = "MMMMMM" };
        var darkBox = new TextBox { Width = 220, Text = "MMMMMM" };
        var darkRegion = new Border { Padding = new Thickness(8), Child = darkBox };
        ThemeRegion.SetIsDark(darkRegion, true);

        var warningBox = new TextBox { Width = 220, Text = "MMMMMM" };
        var warningContainer = new StackPanel { Children = { warningBox } };
        Accent.SetKind(warningContainer, AccentKind.Warning);

        var root = new StackPanel
        {
            Spacing = 12,
            Children = { lightBox, darkRegion, warningContainer },
        };

        Render(root, isDark: false, (_, _) =>
        {
            var lightInk = ColorOf(TextElement.GetForeground(FindTextPresenter(lightBox)));
            var darkInk = ColorOf(TextElement.GetForeground(FindTextPresenter(darkBox)));
            var warningInk = ColorOf(TextElement.GetForeground(FindTextPresenter(warningBox)));

            Assert.Equal(ColorOf(darkBox.Foreground), darkInk);
            Assert.True(Lightness(lightInk) < 0.5, $"Expected dark ink on light window, got {lightInk}.");
            Assert.True(Lightness(darkInk) > 0.5, $"Expected light ink inside ThemeRegion.IsDark=True, got {darkInk}.");

            Assert.Equal(ColorOf(warningBox.Foreground), warningInk);
            Assert.NotEqual(lightInk, warningInk);
        });
    }

    [AvaloniaFact]
    public void Standalone_scrollviewer_in_dark_region_still_provides_light_ink_to_textblock()
    {
        var text = new TextBlock { Text = "Dark region text" };
        var scroller = new ScrollViewer { Width = 220, Height = 60, Content = text };
        var darkRegion = new Border { Padding = new Thickness(8), Child = scroller };
        ThemeRegion.SetIsDark(darkRegion, true);

        Render(darkRegion, isDark: false, (_, _) =>
        {
            var ink = ColorOf(text.Foreground);
            Assert.True(Lightness(ink) > 0.5,
                $"Expected light ink for bare TextBlock inside ScrollViewer in dark region, got {ink}.");
        });
    }

    [AvaloniaFact]
    public void Ancestor_bound_foreground_flows_past_scrollviewer_to_text_presenter()
    {
        // When a TextBox's Foreground tracks an ancestor (e.g., Window.Foreground),
        // PART_ScrollViewer's TemplateBinding must forward that brush to PART_TextPresenter.
        var box = new TextBox
        {
            Width = 220,
            Text = "MMMMMM",
            [!TemplatedControl.ForegroundProperty] = new Binding
            {
                RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor) { AncestorType = typeof(Window) },
                Path = nameof(Window.Foreground),
            },
        };

        var window = new Window
        {
            Width = 360,
            Height = 200,
            Foreground = Brushes.Green,
            Content = new Panel
            {
                Margin = new Thickness(20),
                Children = { box },
            },
        };
        TestTheme.With(t => t.IsDark = false);
        try
        {
            window.Show();
            for (var i = 0; i < 3; i++)
            {
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
            }

            var frame = window.CaptureRenderedFrame()!;
            var presenter = FindTextPresenter(box);
            Assert.Equal(Colors.Green, ColorOf(box.Foreground));
            Assert.Equal(Colors.Green, ColorOf(TextElement.GetForeground(presenter)));

            var greenPixels = CountPixels(frame, BoundsInWindow(presenter, window),
                (r, g, b) => g > 90 && r < 60 && b < 60);
            Assert.True(greenPixels > 20,
                $"Expected green rendered text pixels from Window.Foreground, found {greenPixels}.");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Numeric_up_down_foreground_reaches_its_value_text()
    {
        var field = new NumericUpDown
        {
            Width = 180,
            Value = 50,
            PlaceholderText = "Text",
            Foreground = Brushes.Red,
            Classes = { "clearButton" },
        };

        Render(field, isDark: true, (_, _) =>
        {
            var value = field.GetVisualDescendants().OfType<TextBox>().Single(t => t.Name == "PART_TextBox");
            Assert.Equal(Colors.Red, ColorOf(TextElement.GetForeground(FindTextPresenter(value))));

            var dec = field.GetVisualDescendants().OfType<RepeatButton>().Single(b => b.Name == "PART_DecreaseButton");
            var inc = field.GetVisualDescendants().OfType<RepeatButton>().Single(b => b.Name == "PART_IncreaseButton");
            var clear = field.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_ClearButton");
            Assert.Equal(Colors.Red, ColorOf(dec.Foreground));
            Assert.Equal(Colors.Red, ColorOf(inc.Foreground));
            Assert.Equal(Colors.Red, ColorOf(clear.Foreground));
        });
    }

    [AvaloniaFact]
    public void Editable_combo_box_foreground_and_placeholder_foreground_reach_its_field()
    {
        var typed = new ComboBox { Width = 180, IsEditable = true, Text = "Typed", Foreground = Brushes.Red };
        var empty = new ComboBox { Width = 180, IsEditable = true, PlaceholderText = "Text", PlaceholderForeground = Brushes.Red };
        var panel = new StackPanel { Spacing = 8, Children = { typed, empty } };

        Render(panel, isDark: true, (_, _) =>
        {
            var typedField = typed.GetVisualDescendants().OfType<TextBox>().Single(t => t.Name == "PART_EditableTextBox");
            var emptyField = empty.GetVisualDescendants().OfType<TextBox>().Single(t => t.Name == "PART_EditableTextBox");
            var chevron = typed.GetVisualDescendants().OfType<PathIcon>().Single(p => p.Name == "DropDown");

            Assert.Equal(Colors.Red, ColorOf(TextElement.GetForeground(FindTextPresenter(typedField))));
            Assert.Equal(Colors.Red, ColorOf(chevron.Foreground));
            Assert.Equal(Colors.Red, ColorOf(FindPlaceholder(emptyField).Foreground));
            // Negative: the text override never leaks into a placeholder the caller left alone
            Assert.NotEqual(Colors.Red, ColorOf(FindPlaceholder(typedField).Foreground));
        });
    }

    private static TextPresenter FindTextPresenter(TextBox box) =>
        box.GetVisualDescendants().OfType<TextPresenter>().Single(p => p.Name == "PART_TextPresenter");

    private static TextBlock FindPlaceholder(TextBox box) =>
        box.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PART_Placeholder");

    private static Color ColorOf(IBrush? brush)
    {
        var solid = Assert.IsAssignableFrom<ISolidColorBrush>(brush);
        return solid.Color;
    }

    private static double Lightness(Color c) => (c.R + c.G + c.B) / 3.0 / 255.0;

    private static PixelRect BoundsInWindow(Visual visual, Window window)
    {
        var origin = visual.TranslatePoint(new Point(0, 0), window)!.Value;
        return new PixelRect(
            Math.Max(0, (int)Math.Floor(origin.X)),
            Math.Max(0, (int)Math.Floor(origin.Y)),
            Math.Max(1, (int)Math.Ceiling(visual.Bounds.Width)),
            Math.Max(1, (int)Math.Ceiling(visual.Bounds.Height)));
    }

    private static int CountPixels(WriteableBitmap frame, PixelRect rect, Func<byte, byte, byte, bool> predicate)
    {
        var x = Math.Clamp(rect.X, 0, frame.PixelSize.Width - 1);
        var y = Math.Clamp(rect.Y, 0, frame.PixelSize.Height - 1);
        var w = Math.Clamp(rect.Width, 1, frame.PixelSize.Width - x);
        var h = Math.Clamp(rect.Height, 1, frame.PixelSize.Height - y);

        var pixels = new int[w * h];
        var handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            frame.CopyPixels(new PixelRect(x, y, w, h), handle.AddrOfPinnedObject(), pixels.Length * sizeof(int), w * sizeof(int));
        }
        finally
        {
            handle.Free();
        }

        var isRgba = frame.Format == PixelFormats.Rgba8888;
        var count = 0;
        foreach (var raw in pixels)
        {
            var u = (uint)raw;
            var r = (byte)(isRgba ? (u & 0xFF) : ((u >> 16) & 0xFF));
            var g = (byte)((u >> 8) & 0xFF);
            var b = (byte)(isRgba ? ((u >> 16) & 0xFF) : (u & 0xFF));
            if (predicate(r, g, b))
                count++;
        }

        return count;
    }

    private static void Render(Control content, bool isDark, Action<Window, WriteableBitmap> check)
    {
        var window = new Window
        {
            Width = 360,
            Height = 260,
            Content = new Panel
            {
                Margin = new Thickness(20),
                Children = { content },
            },
        };
        TestTheme.With(t => t.IsDark = isDark);
        try
        {
            window.Show();
            for (var i = 0; i < 3; i++)
            {
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
            }

            var frame = window.CaptureRenderedFrame()!;
            check(window, frame);
        }
        finally
        {
            window.Close();
        }
    }
}

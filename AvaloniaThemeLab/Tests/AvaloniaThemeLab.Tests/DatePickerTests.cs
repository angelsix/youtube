using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaThemeLab.Tests;

[Trait("Tier", "Integration")]
public sealed class DatePickerTests
{
    [AvaloniaFact]
    public void DatePicker_respects_Width_and_MaxWidth_and_centres_segments()
    {
        var defaultPicker = new DatePicker
        {
            SelectedDate = new DateTimeOffset(2026, 9, 18, 0, 0, 0, TimeSpan.Zero),
        };
        var narrowWidthPicker = new DatePicker
        {
            SelectedDate = new DateTimeOffset(2026, 9, 18, 0, 0, 0, TimeSpan.Zero),
            Width = 150,
        };
        var narrowMaxWidthPicker = new DatePicker
        {
            SelectedDate = new DateTimeOffset(2026, 9, 18, 0, 0, 0, TimeSpan.Zero),
            MaxWidth = 150,
        };
        var widePicker = new DatePicker
        {
            SelectedDate = new DateTimeOffset(2026, 9, 18, 0, 0, 0, TimeSpan.Zero),
            Width = 280,
        };

        var panel = new StackPanel
        {
            Spacing = 12,
            Margin = new Thickness(16),
            Children = { defaultPicker, narrowWidthPicker, narrowMaxWidthPicker, widePicker },
        };
        var window = new Window { Width = 340, Height = 260, Content = panel };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            Assert.True(narrowWidthPicker.Bounds.Width <= 150.5,
                $"Expected Width=150 DatePicker to be <= 150px wide, got {narrowWidthPicker.Bounds.Width:0.#}px (MinWidth={narrowWidthPicker.MinWidth:0.#})");
            Assert.True(narrowMaxWidthPicker.Bounds.Width <= 150.5,
                $"Expected MaxWidth=150 DatePicker to be <= 150px wide, got {narrowMaxWidthPicker.Bounds.Width:0.#}px (MinWidth={narrowMaxWidthPicker.MinWidth:0.#})");

            // In a wide picker, the content grid must stretch across the button so day, month and year fill the box
            var grid = widePicker.GetVisualDescendants().OfType<Grid>().First(g => g.Name == "PART_ButtonContentGrid");
            var button = widePicker.GetVisualDescendants().OfType<Button>().First(b => b.Name == "PART_FlyoutButton");
            Assert.True(grid.Bounds.Width >= button.Bounds.Width - 32,
                $"PART_ButtonContentGrid width {grid.Bounds.Width:0.#} did not stretch to fill button width {button.Bounds.Width:0.#}");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void DatePicker_segments_do_not_clip_at_auto_width_or_170px()
    {
        var autoPicker = new DatePicker
        {
            SelectedDate = new DateTimeOffset(2026, 12, 25, 0, 0, 0, TimeSpan.Zero),
        };
        var width170Picker = new DatePicker
        {
            SelectedDate = new DateTimeOffset(2026, 12, 25, 0, 0, 0, TimeSpan.Zero),
            Width = 170,
        };

        var panel = new StackPanel
        {
            Spacing = 12,
            Margin = new Thickness(16),
            Children = { autoPicker, width170Picker },
        };
        var window = new Window { Width = 340, Height = 200, Content = panel };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            foreach (var (label, picker) in new[] { ("auto", autoPicker), ("width170", width170Picker) })
            {
                var grid = picker.GetVisualDescendants().OfType<Grid>().First(g => g.Name == "PART_ButtonContentGrid");
                var day = grid.Children.OfType<TextBlock>().First(t => t.Name == "PART_DayTextBlock");
                var month = grid.Children.OfType<TextBlock>().First(t => t.Name == "PART_MonthTextBlock");
                var year = grid.Children.OfType<TextBlock>().First(t => t.Name == "PART_YearTextBlock");

                foreach (var tb in new[] { day, month, year })
                {
                    tb.Measure(Size.Infinity);
                    var naturalWidth = tb.DesiredSize.Width;
                    Assert.True(tb.Bounds.Width >= naturalWidth - 0.5,
                        $"{label} DatePicker {tb.Name} ('{tb.Text}') clipped: Bounds.Width={tb.Bounds.Width:0.##} < naturalWidth={naturalWidth:0.##} (pickerWidth={picker.Bounds.Width:0.##}, gridWidth={grid.Bounds.Width:0.##})");
                }
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void DatePicker_popup_fits_within_compact_220x260_window(bool isDark)
    {
        var picker = new DatePicker
        {
            SelectedDate = new DateTimeOffset(2026, 9, 18, 0, 0, 0, TimeSpan.Zero),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(8),
        };

        var window = new Window { Width = 220, Height = 260, Content = picker };
        TestTheme.With(t => t.IsDark = isDark);

        try
        {
            window.Show();
            Pump(window);

            OpenPicker(window, picker);

            var popup = picker.GetTemplateDescendants().OfType<Popup>().First(p => p.Name == "PART_Popup");
            Assert.True(popup.IsOpen, "PART_Popup did not open");

            var presenter = (popup.Child as Visual)?.GetVisualDescendants().OfType<DatePickerPresenter>().FirstOrDefault()
                ?? popup.Child as DatePickerPresenter;
            Assert.NotNull(presenter);

            Assert.True(presenter.Bounds.Width <= window.Width + 0.5,
                $"DatePickerPresenter width {presenter.Bounds.Width:0.#} overflows 220px window");
            Assert.True(presenter.Bounds.Height <= window.Height + 0.5,
                $"DatePickerPresenter height {presenter.Bounds.Height:0.#} overflows 260px window");

            var dismiss = presenter.GetVisualDescendants().OfType<Button>().First(b => b.Name == "PART_DismissButton");
            var accept = presenter.GetVisualDescendants().OfType<Button>().First(b => b.Name == "PART_AcceptButton");
            var dismissBottom = dismiss.TranslatePoint(new Point(0, dismiss.Bounds.Height), window);
            var acceptRight = accept.TranslatePoint(new Point(accept.Bounds.Width, 0), window);
            Assert.NotNull(dismissBottom);
            Assert.NotNull(acceptRight);
            Assert.True(dismissBottom.Value.Y <= window.Height + 0.5,
                $"Dismiss/Accept row bottom {dismissBottom.Value.Y:0.#} is clipped below 260px window");
            Assert.True(acceptRight.Value.X <= window.Width + 0.5,
                $"Accept button right {acceptRight.Value.X:0.#} is clipped past 220px window");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void DatePicker_popup_renders_unbroken_highlight_over_column_dividers()
    {
        var picker = new DatePicker
        {
            SelectedDate = new DateTimeOffset(2026, 9, 18, 0, 0, 0, TimeSpan.Zero),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(16),
        };

        var window = new Window { Width = 420, Height = 460, Content = picker };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            OpenPicker(window, picker);

            var popup = picker.GetTemplateDescendants().OfType<Popup>().First(p => p.Name == "PART_Popup");
            Assert.True(popup.IsOpen, "PART_Popup did not open");

            var presenter = (popup.Child as Visual)?.GetVisualDescendants().OfType<DatePickerPresenter>().FirstOrDefault()
                ?? popup.Child as DatePickerPresenter;
            Assert.NotNull(presenter);

            var container = presenter.GetVisualDescendants().OfType<Grid>().First(g => g.Name == "PART_PickerContainer");
            var highlight = container.Children.OfType<Border>().First(b => b.Name == "HighlightRect");
            var firstSpacer = container.Children.OfType<Rectangle>().First(r => r.Name == "PART_FirstSpacer");
            var secondSpacer = container.Children.OfType<Rectangle>().First(r => r.Name == "PART_SecondSpacer");
            var monthHost = container.Children.OfType<Panel>().First(p => p.Name == "PART_MonthHost");

            var firstSpacerIndex = container.Children.IndexOf(firstSpacer);
            var secondSpacerIndex = container.Children.IndexOf(secondSpacer);
            var highlightIndex = container.Children.IndexOf(highlight);
            var monthIndex = container.Children.IndexOf(monthHost);

            Assert.True(firstSpacerIndex < highlightIndex,
                $"Expected PART_FirstSpacer (index {firstSpacerIndex}) behind HighlightRect (index {highlightIndex})");
            Assert.True(secondSpacerIndex < highlightIndex,
                $"Expected PART_SecondSpacer (index {secondSpacerIndex}) behind HighlightRect (index {highlightIndex})");
            Assert.True(highlightIndex < monthIndex,
                $"Expected HighlightRect (index {highlightIndex}) behind PART_MonthHost (index {monthIndex})");

            Assert.Equal(Avalonia.Media.Brushes.Transparent, firstSpacer.Fill);
            Assert.Equal(Avalonia.Media.Brushes.Transparent, secondSpacer.Fill);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void DatePicker_popup_fits_within_narrow_180px_window()
    {
        var picker = new DatePicker
        {
            SelectedDate = new DateTimeOffset(2026, 9, 18, 0, 0, 0, TimeSpan.Zero),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(4),
        };

        var window = new Window { Width = 180, Height = 280, Content = picker };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            OpenPicker(window, picker);

            var popup = picker.GetTemplateDescendants().OfType<Popup>().First(p => p.Name == "PART_Popup");
            Assert.True(popup.IsOpen, "PART_Popup did not open");

            var presenter = (popup.Child as Visual)?.GetVisualDescendants().OfType<DatePickerPresenter>().FirstOrDefault()
                ?? popup.Child as DatePickerPresenter;
            Assert.NotNull(presenter);

            Assert.True(presenter.Bounds.Width <= window.Width + 0.5,
                $"DatePickerPresenter width {presenter.Bounds.Width:0.#} overflows 180px window");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void DatePicker_popup_does_not_force_overlay_layer()
    {
        var picker = new DatePicker
        {
            SelectedDate = new DateTimeOffset(2026, 9, 18, 0, 0, 0, TimeSpan.Zero),
        };
        var window = new Window { Width = 320, Height = 200, Content = picker };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            var popup = picker.GetTemplateDescendants().OfType<Popup>().Single(p => p.Name == "PART_Popup");
            Assert.False(popup.ShouldUseOverlayLayer,
                "DatePicker PART_Popup must not set ShouldUseOverlayLayer=True so desktop popups can extend beyond small dialogs.");
        }
        finally
        {
            window.Close();
        }
    }

    private static void OpenPicker(Window window, DatePicker picker)
    {
        var button = picker.GetVisualDescendants().OfType<Button>().First(b => b.Name == "PART_FlyoutButton");
        var center = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
        window.MouseMove(center);
        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
        Pump(window);
    }

    private static void Pump(Window window)
    {
        for (var i = 0; i < 3; i++)
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
        }
        Dispatcher.UIThread.RunJobs();
    }
}

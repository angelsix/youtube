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
public sealed class TimePickerTests
{
    [AvaloniaFact]
    public void TimePicker_respects_Width_and_MaxWidth_and_centres_segments()
    {
        var defaultPicker = new TimePicker
        {
            ClockIdentifier = "24HourClock",
            MinuteIncrement = 15,
            SelectedTime = new TimeSpan(12, 0, 0),
        };
        var narrowWidthPicker = new TimePicker
        {
            ClockIdentifier = "24HourClock",
            MinuteIncrement = 15,
            SelectedTime = new TimeSpan(12, 0, 0),
            Width = 120,
        };
        var narrowMaxWidthPicker = new TimePicker
        {
            ClockIdentifier = "24HourClock",
            MinuteIncrement = 15,
            SelectedTime = new TimeSpan(12, 0, 0),
            MaxWidth = 120,
        };
        var widePicker = new TimePicker
        {
            ClockIdentifier = "24HourClock",
            MinuteIncrement = 15,
            SelectedTime = new TimeSpan(12, 0, 0),
            Width = 240,
        };

        var panel = new StackPanel
        {
            Spacing = 12,
            Margin = new Thickness(16),
            Children = { defaultPicker, narrowWidthPicker, narrowMaxWidthPicker, widePicker },
        };
        var window = new Window { Width = 320, Height = 260, Content = panel };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            Assert.True(narrowWidthPicker.Bounds.Width <= 120.5,
                $"Expected Width=120 TimePicker to be <= 120px wide, got {narrowWidthPicker.Bounds.Width:0.#}px (MinWidth={narrowWidthPicker.MinWidth:0.#})");
            Assert.True(narrowMaxWidthPicker.Bounds.Width <= 120.5,
                $"Expected MaxWidth=120 TimePicker to be <= 120px wide, got {narrowMaxWidthPicker.Bounds.Width:0.#}px (MinWidth={narrowMaxWidthPicker.MinWidth:0.#})");

            // In a wide picker, the content grid must stretch across the button so hour and minute segments are centred
            var grid = widePicker.GetVisualDescendants().OfType<Grid>().First(g => g.Name == "PART_FlyoutButtonContentGrid");
            var button = widePicker.GetVisualDescendants().OfType<Button>().First(b => b.Name == "PART_FlyoutButton");
            Assert.True(grid.Bounds.Width >= button.Bounds.Width - 32,
                $"PART_FlyoutButtonContentGrid width {grid.Bounds.Width:0.#} did not stretch to fill button width {button.Bounds.Width:0.#}");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void TimePicker_popup_fits_within_compact_220x260_window(bool isDark)
    {
        var picker = new TimePicker
        {
            ClockIdentifier = "24HourClock",
            MinuteIncrement = 15,
            SelectedTime = new TimeSpan(12, 0, 0),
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

            var presenter = (popup.Child as Visual)?.GetVisualDescendants().OfType<TimePickerPresenter>().FirstOrDefault()
                ?? popup.Child as TimePickerPresenter;
            Assert.NotNull(presenter);

            Assert.True(presenter.Bounds.Width <= window.Width + 0.5,
                $"TimePickerPresenter width {presenter.Bounds.Width:0.#} overflows 220px window");
            Assert.True(presenter.Bounds.Height <= window.Height + 0.5,
                $"TimePickerPresenter height {presenter.Bounds.Height:0.#} overflows 260px window");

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
    public void TimePicker_24HourClock_popup_renders_unbroken_highlight_over_column_dividers()
    {
        var picker = new TimePicker
        {
            ClockIdentifier = "24HourClock",
            MinuteIncrement = 15,
            SelectedTime = new TimeSpan(12, 0, 0),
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

            var presenter = (popup.Child as Visual)?.GetVisualDescendants().OfType<TimePickerPresenter>().FirstOrDefault()
                ?? popup.Child as TimePickerPresenter;
            Assert.NotNull(presenter);

            var container = presenter.GetVisualDescendants().OfType<Grid>().First(g => g.Name == "PART_PickerContainer");
            var highlight = container.Children.OfType<Border>().First(b => b.Name == "HighlightRect");
            var firstSpacer = container.Children.OfType<Rectangle>().First(r => r.Name == "PART_FirstSpacer");
            var hourHost = container.Children.OfType<Panel>().First(p => p.Name == "PART_HourHost");

            var spacerIndex = container.Children.IndexOf(firstSpacer);
            var highlightIndex = container.Children.IndexOf(highlight);
            var hourIndex = container.Children.IndexOf(hourHost);

            // Spacers sit behind HighlightRect so the selection band is unbroken, and text hosts sit in front of HighlightRect
            Assert.True(spacerIndex < highlightIndex,
                $"Expected PART_FirstSpacer (index {spacerIndex}) behind HighlightRect (index {highlightIndex})");
            Assert.True(highlightIndex < hourIndex,
                $"Expected HighlightRect (index {highlightIndex}) behind PART_HourHost (index {hourIndex})");

            var visibleSpacers = container.Children
                .OfType<Rectangle>()
                .Where(r => r.Name is "PART_FirstSpacer" or "PART_SecondSpacer" or "PART_ThirdSpacer")
                .Where(r => r.IsVisible && r.Bounds.Width > 0 && r.Bounds.Height > 0)
                .ToList();
            Assert.Single(visibleSpacers);
            Assert.Equal(Avalonia.Media.Brushes.Transparent, visibleSpacers[0].Fill);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void TimePicker_12HourClock_popup_fits_within_narrow_180px_window()
    {
        var picker = new TimePicker
        {
            ClockIdentifier = "12HourClock",
            SelectedTime = new TimeSpan(12, 0, 0),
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

            var presenter = (popup.Child as Visual)?.GetVisualDescendants().OfType<TimePickerPresenter>().FirstOrDefault()
                ?? popup.Child as TimePickerPresenter;
            Assert.NotNull(presenter);

            Assert.True(presenter.Bounds.Width <= window.Width + 0.5,
                $"TimePickerPresenter width {presenter.Bounds.Width:0.#} overflows 180px window");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void TimePicker_12HourClock_with_seconds_popup_fits_within_max_width()
    {
        var picker = new TimePicker
        {
            ClockIdentifier = "12HourClock",
            UseSeconds = true,
            SelectedTime = new TimeSpan(14, 30, 45),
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

            var presenter = (popup.Child as Visual)?.GetVisualDescendants().OfType<TimePickerPresenter>().FirstOrDefault()
                ?? popup.Child as TimePickerPresenter;
            Assert.NotNull(presenter);

            Assert.True(presenter.Bounds.Width <= 360.5,
                $"4-column TimePickerPresenter width {presenter.Bounds.Width:0.#} exceeded 360px MaxWidth");
            Assert.True(presenter.Bounds.Width >= 256,
                $"4-column TimePickerPresenter width {presenter.Bounds.Width:0.#} collapsed too narrow");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData("24HourClock")]
    [InlineData("12HourClock")]
    public void TimePicker_divider_stays_aligned_across_narrow_and_wide_digits(string clockIdentifier)
    {
        var t1 = new TimePicker { ClockIdentifier = clockIdentifier, SelectedTime = new TimeSpan(1, 0, 0) };
        var t2 = new TimePicker { ClockIdentifier = clockIdentifier, SelectedTime = new TimeSpan(19, 11, 0) };
        var panel = new StackPanel { Spacing = 8, Children = { t1, t2 } };
        var window = new Window { Width = 320, Height = 200, Content = panel };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            var d1 = t1.GetVisualDescendants().OfType<Rectangle>().Single(r => r.Name == "PART_FirstColumnDivider");
            var d2 = t2.GetVisualDescendants().OfType<Rectangle>().Single(r => r.Name == "PART_FirstColumnDivider");

            var x1 = d1.TranslatePoint(new Point(d1.Bounds.Width / 2, 0), t1)!.Value.X;
            var x2 = d2.TranslatePoint(new Point(d2.Bounds.Width / 2, 0), t2)!.Value.X;

            Assert.Equal(t1.Bounds.Width, t2.Bounds.Width, 0.5);
            Assert.Equal(x1, x2, 0.5);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void TimePicker_foreground_applies_to_column_dividers()
    {
        var picker = new TimePicker
        {
            SelectedTime = new TimeSpan(12, 30, 0),
            Foreground = Avalonia.Media.Brushes.Red,
        };
        var window = new Window { Width = 320, Height = 120, Content = picker };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            var divider = picker.GetVisualDescendants().OfType<Rectangle>().Single(r => r.Name == "PART_FirstColumnDivider");
            var solid = Assert.IsAssignableFrom<Avalonia.Media.ISolidColorBrush>(divider.Fill);
            Assert.Equal(Avalonia.Media.Colors.Red, solid.Color);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void TimePicker_popup_does_not_force_overlay_layer()
    {
        var picker = new TimePicker
        {
            SelectedTime = new TimeSpan(12, 30, 0),
        };
        var window = new Window { Width = 320, Height = 200, Content = picker };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            var popup = picker.GetTemplateDescendants().OfType<Popup>().Single(p => p.Name == "PART_Popup");
            Assert.False(popup.ShouldUseOverlayLayer,
                "TimePicker PART_Popup must not set ShouldUseOverlayLayer=True so desktop popups can extend beyond small dialogs.");
        }
        finally
        {
            window.Close();
        }
    }

    private static void OpenPicker(Window window, TimePicker picker)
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

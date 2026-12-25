using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaThemeLab.Tests;

[Trait("Tier", "Integration")]
public sealed class CalendarDatePickerTests
{
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void CalendarDatePicker_displays_field_icon_and_selects_date_from_popup(bool isDark)
    {
        var initialMonth = new DateTime(2026, 9, 1);
        var picker = new CalendarDatePicker
        {
            Width = 240,
            DisplayDate = initialMonth,
            PlaceholderText = "Select a date",
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(16),
        };

        var window = new Window { Width = 480, Height = 520, Content = picker };
        TestTheme.With(theme => theme.IsDark = isDark);

        try
        {
            window.Show();
            Pump(window);

            // 1. Control itself renders with a real box, visible text box, placeholder, and non-overlapping calendar button with icon geometry
            Assert.True(picker.Bounds.Width > 0 && picker.Bounds.Height > 0,
                $"CalendarDatePicker collapsed to {picker.Bounds.Width:0.#}x{picker.Bounds.Height:0.#} (isDark={isDark})");

            var textBox = picker.GetVisualDescendants().OfType<TextBox>().FirstOrDefault(t => t.Name == "PART_TextBox");
            var button = picker.GetVisualDescendants().OfType<Button>().FirstOrDefault(b => b.Name == "PART_Button");
            Assert.NotNull(textBox);
            Assert.NotNull(button);
            Assert.True(textBox.Bounds.Width > 0 && textBox.Bounds.Height > 0,
                $"PART_TextBox collapsed to {textBox.Bounds}");
            Assert.True(button.Bounds.Width > 0 && button.Bounds.Height > 0,
                $"PART_Button collapsed to {button.Bounds}");

            Assert.True(textBox.IsEffectivelyVisible, "PART_TextBox must be visible");
            Assert.Equal(1.0, textBox.Opacity, 3);
            Assert.True(button.IsEffectivelyVisible, "PART_Button must be visible");
            Assert.Equal(1.0, button.Opacity, 3);

            // Placeholder text is forwarded into PART_TextBox and rendered
            Assert.Equal("Select a date", textBox.PlaceholderText);
            var placeholder = textBox.GetVisualDescendants().OfType<TextBlock>().FirstOrDefault(t => t.Name == "PART_Placeholder");
            Assert.NotNull(placeholder);
            Assert.True(placeholder.IsEffectivelyVisible, "PART_Placeholder must be visible when no date is selected");
            Assert.Equal("Select a date", placeholder.Text);

            // Calendar button contains a visible PathIcon with non-empty geometry
            var icon = button.GetVisualDescendants().OfType<PathIcon>().FirstOrDefault();
            Assert.NotNull(icon);
            Assert.True(icon.IsEffectivelyVisible, "Calendar button PathIcon must be visible");
            Assert.NotNull(icon.Data);
            Assert.True(icon.Data.Bounds.Width > 0 && icon.Data.Bounds.Height > 0,
                $"Calendar button PathIcon.Data has empty bounds {icon.Data.Bounds}");

            // Button sits to the right of the text box without overlapping it, inside the picker's bounds
            var textBoxTopLeft = textBox.TranslatePoint(new Point(0, 0), picker);
            var buttonTopLeft = button.TranslatePoint(new Point(0, 0), picker);
            Assert.NotNull(textBoxTopLeft);
            Assert.NotNull(buttonTopLeft);
            var textBoxRight = textBoxTopLeft.Value.X + textBox.Bounds.Width;
            var buttonRight = buttonTopLeft.Value.X + button.Bounds.Width;
            Assert.True(buttonTopLeft.Value.X >= textBoxRight - 0.5,
                $"PART_Button X={buttonTopLeft.Value.X:0.#} overlaps PART_TextBox right edge {textBoxRight:0.#}");
            Assert.True(buttonRight <= picker.Bounds.Width + 0.5,
                $"PART_Button right edge {buttonRight:0.#} overflows picker width {picker.Bounds.Width:0.#}");

            // 2. Clicking the calendar button opens the popup with a rendered Calendar
            var buttonCenter = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
            window.MouseMove(buttonCenter);
            window.MouseDown(buttonCenter, MouseButton.Left);
            window.MouseUp(buttonCenter, MouseButton.Left);
            Pump(window);

            Assert.True(picker.IsDropDownOpen, $"Clicking PART_Button did not open CalendarDatePicker popup (isDark={isDark})");

            var popup = picker.GetTemplateDescendants().OfType<Popup>().FirstOrDefault(p => p.Name == "PART_Popup");
            Assert.NotNull(popup);
            Assert.True(popup.IsOpen, "PART_Popup should be open");

            var calendar = popup.Child as Calendar
                ?? (popup.Child as Visual)?.GetVisualDescendants().OfType<Calendar>().FirstOrDefault();
            Assert.NotNull(calendar);
            Assert.True(calendar.Bounds.Width > 100 && calendar.Bounds.Height > 100,
                $"Popup PART_Calendar collapsed to {calendar.Bounds.Width:0.#}x{calendar.Bounds.Height:0.#} (isDark={isDark})");

            // 3. Calendar popup shows interactive day buttons with visible day numbers; clicking day 15 selects 2026-09-15
            var day15 = calendar.GetVisualDescendants()
                .OfType<CalendarDayButton>()
                .FirstOrDefault(d => d.IsEffectivelyVisible
                    && d.DataContext is DateTime dt
                    && dt.Year == 2026 && dt.Month == 9 && dt.Day == 15);
            Assert.NotNull(day15);
            Assert.True(day15.Bounds.Width > 0 && day15.Bounds.Height > 0,
                $"Day 15 button collapsed to {day15.Bounds}");

            var dayPresenter = day15.GetVisualDescendants()
                .OfType<ContentPresenter>()
                .FirstOrDefault(p => p.Name == "PART_ContentPresenter");
            Assert.NotNull(dayPresenter);
            Assert.True(dayPresenter.IsEffectivelyVisible, "Day 15 PART_ContentPresenter must be visible");
            Assert.Equal("15", dayPresenter.Content?.ToString());

            var dayCenter = day15.TranslatePoint(new Point(day15.Bounds.Width / 2, day15.Bounds.Height / 2), window);
            Assert.NotNull(dayCenter);
            window.MouseMove(dayCenter.Value);
            window.MouseDown(dayCenter.Value, MouseButton.Left);
            window.MouseUp(dayCenter.Value, MouseButton.Left);
            Pump(window);

            Assert.Equal(new DateTime(2026, 9, 15), picker.SelectedDate);
            Assert.False(picker.IsDropDownOpen, "Selecting a date should close the popup");
            Assert.False(string.IsNullOrWhiteSpace(textBox.Text), "PART_TextBox should display the selected date");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Disabled_CalendarDatePicker_does_not_double_dim_calendar_button(bool isDark)
    {
        var picker = new CalendarDatePicker
        {
            Width = 240,
            SelectedDate = new DateTime(2026, 9, 18),
            IsEnabled = false,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(16),
        };

        var window = new Window { Width = 480, Height = 300, Content = picker };
        var theme = TestTheme.With(t => t.IsDark = isDark);

        try
        {
            window.Show();
            Pump(window);

            var textBox = picker.GetVisualDescendants().OfType<TextBox>().First(t => t.Name == "PART_TextBox");
            var button = picker.GetVisualDescendants().OfType<Button>().First(b => b.Name == "PART_Button");

            Assert.Equal(theme.DisabledOpacity, picker.Opacity, 3);
            Assert.Equal(1.0, textBox.Opacity, 3);
            Assert.Equal(1.0, button.Opacity, 3);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Narrow_CalendarDatePicker_does_not_overlap_text_field_and_button()
    {
        var picker = new CalendarDatePicker
        {
            Width = 80,
            SelectedDate = new DateTime(2026, 9, 18),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(16),
        };

        var window = new Window { Width = 320, Height = 200, Content = picker };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            var textBox = picker.GetVisualDescendants().OfType<TextBox>().First(t => t.Name == "PART_TextBox");
            var button = picker.GetVisualDescendants().OfType<Button>().First(b => b.Name == "PART_Button");

            var textBoxTopLeft = textBox.TranslatePoint(new Point(0, 0), picker);
            var buttonTopLeft = button.TranslatePoint(new Point(0, 0), picker);
            Assert.NotNull(textBoxTopLeft);
            Assert.NotNull(buttonTopLeft);

            var textBoxRight = textBoxTopLeft.Value.X + textBox.Bounds.Width;
            var buttonRight = buttonTopLeft.Value.X + button.Bounds.Width;

            Assert.True(textBox.Bounds.Width > 0, $"PART_TextBox collapsed to {textBox.Bounds}");
            Assert.True(button.Bounds.Width > 0, $"PART_Button collapsed to {button.Bounds}");
            Assert.True(buttonTopLeft.Value.X >= textBoxRight - 0.5,
                $"At Width=80, PART_Button X={buttonTopLeft.Value.X:0.#} overlaps PART_TextBox right edge {textBoxRight:0.#} (textBox.Width={textBox.Bounds.Width:0.#}, button.Width={button.Bounds.Width:0.#})");
            Assert.True(buttonRight <= picker.Bounds.Width + 0.5,
                $"At Width=80, PART_Button right edge {buttonRight:0.#} overflows picker width {picker.Bounds.Width:0.#}");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Focus_within_updates_and_restores_picker_frame_border()
    {
        var picker = new CalendarDatePicker
        {
            Width = 240,
            SelectedDate = new DateTime(2026, 9, 18),
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        var other = new Button { Content = "Other", HorizontalAlignment = HorizontalAlignment.Left };
        var host = new StackPanel { Spacing = 12, Margin = new Thickness(16), Children = { picker, other } };
        var window = new Window { Width = 480, Height = 300, Content = host };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            var frame = picker.GetVisualDescendants().OfType<Border>().First(b => b.Name == "Background");
            var textBox = picker.GetVisualDescendants().OfType<TextBox>().First(t => t.Name == "PART_TextBox");
            var restingBrush = frame.BorderBrush;
            Assert.NotNull(restingBrush);
            Assert.DoesNotContain(":focus-within", picker.Classes);

            // Focusing the picker delegates focus to PART_TextBox and activates :focus-within on the picker frame
            picker.Focus();
            Pump(window);

            Assert.True(textBox.IsFocused, "Focusing CalendarDatePicker should delegate keyboard focus to PART_TextBox");
            Assert.Contains(":focus-within", picker.Classes);
            var focusedBrush = frame.BorderBrush;
            Assert.NotNull(focusedBrush);
            Assert.NotEqual(restingBrush, focusedBrush);

            // Moving focus away clears :focus-within and restores the resting border brush
            Assert.True(other.Focus());
            Pump(window);

            Assert.False(textBox.IsFocused);
            Assert.DoesNotContain(":focus-within", picker.Classes);
            Assert.Equal(restingBrush, frame.BorderBrush);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Typing_a_date_and_blurring_commits_SelectedDate()
    {
        var picker = new CalendarDatePicker
        {
            Width = 240,
            SelectedDateFormat = CalendarDatePickerFormat.Custom,
            CustomDateFormatString = "yyyy-MM-dd",
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        var other = new Button { Content = "Other", HorizontalAlignment = HorizontalAlignment.Left };
        var host = new StackPanel { Spacing = 12, Margin = new Thickness(16), Children = { picker, other } };
        var window = new Window { Width = 480, Height = 300, Content = host };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            picker.Focus();
            Pump(window);
            window.KeyTextInput("2026-10-21");
            Pump(window);
            Assert.Null(picker.SelectedDate);

            Assert.True(other.Focus());
            Pump(window);

            Assert.Equal(new DateTime(2026, 10, 21), picker.SelectedDate);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Popup_navigation_buttons_switch_displayed_month()
    {
        var picker = new CalendarDatePicker
        {
            Width = 240,
            DisplayDate = new DateTime(2026, 9, 1),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(16),
        };
        var window = new Window { Width = 480, Height = 520, Content = picker };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            var button = picker.GetVisualDescendants().OfType<Button>().First(b => b.Name == "PART_Button");
            var buttonCenter = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
            window.MouseMove(buttonCenter);
            window.MouseDown(buttonCenter, MouseButton.Left);
            window.MouseUp(buttonCenter, MouseButton.Left);
            Pump(window);

            var popup = picker.GetTemplateDescendants().OfType<Popup>().First(p => p.Name == "PART_Popup");
            var calendar = popup.Child as Calendar
                ?? (popup.Child as Visual)?.GetVisualDescendants().OfType<Calendar>().First();
            Assert.NotNull(calendar);

            var nextButton = calendar.GetVisualDescendants().OfType<Button>().FirstOrDefault(b => b.Name == "PART_NextButton");
            var prevButton = calendar.GetVisualDescendants().OfType<Button>().FirstOrDefault(b => b.Name == "PART_PreviousButton");
            Assert.NotNull(nextButton);
            Assert.NotNull(prevButton);

            var nextIcon = nextButton.GetVisualDescendants().OfType<PathIcon>().FirstOrDefault();
            var prevIcon = prevButton.GetVisualDescendants().OfType<PathIcon>().FirstOrDefault();
            Assert.NotNull(nextIcon?.Data);
            Assert.NotNull(prevIcon?.Data);
            Assert.True(nextIcon.Data.Bounds.Width > 0 && nextIcon.Data.Bounds.Height > 0);
            Assert.True(prevIcon.Data.Bounds.Width > 0 && prevIcon.Data.Bounds.Height > 0);

            var nextCenter = nextButton.TranslatePoint(new Point(nextButton.Bounds.Width / 2, nextButton.Bounds.Height / 2), window)!.Value;
            window.MouseMove(nextCenter);
            window.MouseDown(nextCenter, MouseButton.Left);
            window.MouseUp(nextCenter, MouseButton.Left);
            Pump(window);

            Assert.Equal(2026, calendar.DisplayDate.Year);
            Assert.Equal(10, calendar.DisplayDate.Month);

            var prevCenter = prevButton.TranslatePoint(new Point(prevButton.Bounds.Width / 2, prevButton.Bounds.Height / 2), window)!.Value;
            window.MouseMove(prevCenter);
            window.MouseDown(prevCenter, MouseButton.Left);
            window.MouseUp(prevCenter, MouseButton.Left);
            Pump(window);

            Assert.Equal(2026, calendar.DisplayDate.Year);
            Assert.Equal(9, calendar.DisplayDate.Month);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Blackout_day_is_visually_dimmed_and_not_selectable(bool isDark)
    {
        var initialMonth = new DateTime(2026, 9, 1);
        var blackoutDate = new DateTime(2026, 9, 16);
        var picker = new CalendarDatePicker
        {
            Width = 240,
            DisplayDate = initialMonth,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(16),
        };

        var window = new Window { Width = 480, Height = 520, Content = picker };
        var theme = TestTheme.With(t => t.IsDark = isDark);

        try
        {
            window.Show();
            Pump(window);

            Assert.NotNull(picker.BlackoutDates);
            picker.BlackoutDates.Add(new CalendarDateRange(blackoutDate));

            var button = picker.GetVisualDescendants().OfType<Button>().First(b => b.Name == "PART_Button");
            var buttonCenter = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
            window.MouseMove(buttonCenter);
            window.MouseDown(buttonCenter, MouseButton.Left);
            window.MouseUp(buttonCenter, MouseButton.Left);
            Pump(window);

            var popup = picker.GetTemplateDescendants().OfType<Popup>().First(p => p.Name == "PART_Popup");
            var calendar = popup.Child as Calendar
                ?? (popup.Child as Visual)?.GetVisualDescendants().OfType<Calendar>().First();
            Assert.NotNull(calendar);

            var normalDay = calendar.GetVisualDescendants()
                .OfType<CalendarDayButton>()
                .First(d => d.IsEffectivelyVisible && d.DataContext is DateTime dt && dt == new DateTime(2026, 9, 15));
            var blackoutDay = calendar.GetVisualDescendants()
                .OfType<CalendarDayButton>()
                .First(d => d.IsEffectivelyVisible && d.DataContext is DateTime dt && dt == blackoutDate);

            var normalPresenter = normalDay.GetVisualDescendants().OfType<ContentPresenter>().First(p => p.Name == "PART_ContentPresenter");
            var blackoutPresenter = blackoutDay.GetVisualDescendants().OfType<ContentPresenter>().First(p => p.Name == "PART_ContentPresenter");

            Assert.Contains(":blackout", blackoutDay.Classes);
            Assert.Equal(1.0, EffectiveOpacityWithin(normalDay, normalPresenter), 3);

            // Clicking a blackout day must not select it
            var blackoutCenter = blackoutDay.TranslatePoint(new Point(blackoutDay.Bounds.Width / 2, blackoutDay.Bounds.Height / 2), window)!.Value;
            window.MouseMove(blackoutCenter);
            window.MouseDown(blackoutCenter, MouseButton.Left);
            window.MouseUp(blackoutCenter, MouseButton.Left);
            Pump(window);
            Assert.Null(picker.SelectedDate);

            // Effective opacity across the blackout day's visual chain must apply DisabledOpacity
            // (Avalonia sets CalendarDayButton.Opacity=1 as a LocalValue, which shadows a style setter on the button itself)
            Assert.Equal(theme.DisabledOpacity, EffectiveOpacityWithin(blackoutDay, blackoutPresenter), 3);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(50)]
    [InlineData(60)]
    public void CalendarDatePicker_respects_narrow_explicit_width(double width)
    {
        var picker = new CalendarDatePicker
        {
            Width = width,
            SelectedDate = new DateTime(2026, 12, 25),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };
        var window = new Window { Width = 320, Height = 200, Content = picker };
        TestTheme.With(null);

        try
        {
            window.Show();
            Pump(window);

            Assert.Equal(width, picker.Bounds.Width, 0.5);
            var popup = picker.GetTemplateDescendants().OfType<Popup>().Single(p => p.Name == "PART_Popup");
            Assert.False(popup.ShouldUseOverlayLayer);
        }
        finally
        {
            window.Close();
        }
    }

    private static double EffectiveOpacityWithin(Visual ancestor, Visual leaf)
    {
        var opacity = 1.0;
        for (Visual? current = leaf; current is not null; current = current.GetVisualParent())
        {
            opacity *= current.Opacity;
            if (ReferenceEquals(current, ancestor))
                return opacity;
        }
        throw new InvalidOperationException($"{leaf} is not a visual descendant of {ancestor}.");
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

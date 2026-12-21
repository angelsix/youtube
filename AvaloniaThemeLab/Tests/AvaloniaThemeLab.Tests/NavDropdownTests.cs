using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaThemeLab.Tests;

public sealed class NavDropdownTests
{
    #region Methods

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Moving_between_header_links_releases_the_previous_menu_without_moving_the_trigger()
    {
        var guide = new NavDropdown { Label = "Guide", ItemsSource = new[] { "Examples" } };
        var next = new Button { Content = "Reference" };
        var links = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Children = { guide, next } };
        var window = new Window { Content = links, Width = 480, Height = 320 };

        try
        {
            window.Show();
            var trigger = guide.FindControl<Button>("PART_Trigger")!;
            var chevron = guide.FindControl<Control>("PART_Chevron")!;
            chevron.Transitions = null;
            var start = trigger.Bounds;
            window.MouseMove(trigger.TranslatePoint(new Rect(trigger.Bounds.Size).Center, window)!.Value);
            window.UpdateLayout();
            Assert.True(guide.IsOpen);
            var popup = guide.FindControl<Popup>("PART_Popup")!;
            Assert.False(popup.IsLightDismissEnabled);
            Assert.Equal(RelativePoint.Center, chevron.RenderTransformOrigin);
            Assert.Equal(-1, chevron.RenderTransform!.Value.M11, 6);
            Assert.Equal(-1, chevron.RenderTransform.Value.M22, 6);
            Assert.Equal(start, trigger.Bounds);

            window.MouseMove(next.TranslatePoint(new Rect(next.Bounds.Size).Center, window)!.Value);
            Assert.True(next.IsPointerOver);
            Assert.False(guide.IsOpen);
            Assert.Equal(Matrix.Identity, chevron.RenderTransform.Value);
            Assert.Equal(start, trigger.Bounds);

            trigger.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(guide.IsOpen);
            Assert.True(popup.IsLightDismissEnabled);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("Tier", "Unit")]
    public void A_hovered_menu_survives_click_or_diagonal_travel_and_closes_when_detached(bool click)
    {
        var guide = new NavDropdown { Label = "Guide", ItemsSource = new[] { "Examples" }, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left };
        var window = new Window { Content = guide, Width = 480, Height = 320 };
        try
        {
            window.Show();
            var trigger = guide.FindControl<Button>("PART_Trigger")!;
            var centre = trigger.TranslatePoint(new Rect(trigger.Bounds.Size).Center, window)!.Value;
            window.MouseMove(centre);
            Assert.True(guide.IsOpen);
            if (click)
            {
                window.MouseDown(centre, MouseButton.Left);
                window.MouseUp(centre, MouseButton.Left);
            }
            else
            {
                var diagonal = new Point(trigger.Bounds.Width + 4, trigger.Bounds.Height - 2);
                window.MouseMove(trigger.TranslatePoint(diagonal, window)!.Value);
            }

            Assert.True(guide.IsOpen);
            window.Content = null;
            window.UpdateLayout();
            Assert.False(guide.IsOpen);
        }
        finally
        {
            window.Close();
        }
    }

    #endregion Methods
}

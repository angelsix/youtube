using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaThemeLab.Tests;

/// <summary>A combo box's spacing is the same on every side.</summary>
public sealed class ComboBoxSpacingTests
{
    [AvaloniaTheory]
    [InlineData(1)]
    [InlineData(3)]
    public void The_insets_are_equal_on_every_side(double spacing)
    {
        var box = new ComboBox { PlaceholderText = "Select…" };
        var window = new Window { Content = new StackPanel { Children = { box } }, Width = 600, Height = 300 };
        TestTheme.With(t => { t.SpacingScale = spacing; });
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();

            var padding = box.Padding;
            Assert.True(padding.Left == padding.Top && padding.Top == padding.Bottom && padding.Left == padding.Right,
                $"Spacing {spacing}: the padding is {padding}");

            var frame = box.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "Background");
            var chevron = box.GetVisualDescendants().OfType<PathIcon>().Single(p => p.Name == "DropDown");
            var frameRight = frame.TranslatePoint(new Point(frame.Bounds.Width, 0), box)!.Value.X;
            var chevronRight = chevron.TranslatePoint(new Point(chevron.Bounds.Width, 0), box)!.Value.X;
            var frameLeft = frame.TranslatePoint(default, box)!.Value.X;
            var text = box.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "PlaceholderTextBlock");
            var textLeft = text.TranslatePoint(default, box)!.Value.X;
            Assert.Equal(textLeft - frameLeft, frameRight - chevronRight, 0.5);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Editable_combo_box_textbox_stretches_across_the_full_editable_area()
    {
        var box = new ComboBox { Width = 180, IsEditable = true, PlaceholderText = "Text" };
        var window = new Window { Content = new StackPanel { Children = { box } }, Width = 300, Height = 120 };
        TestTheme.With(null);
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();

            var editable = box.GetVisualDescendants().OfType<TextBox>().Single(t => t.Name == "PART_EditableTextBox");
            var chevron = box.GetVisualDescendants().OfType<PathIcon>().Single(p => p.Name == "DropDown");
            var editableRight = editable.TranslatePoint(new Point(editable.Bounds.Width, 0), box)!.Value.X;
            var chevronLeft = chevron.TranslatePoint(default, box)!.Value.X;

            Assert.True(editableRight >= chevronLeft - 1.0,
                $"PART_EditableTextBox right ({editableRight:0.#}) stopped short of DropDown chevron left ({chevronLeft:0.#}); width was only {editable.Bounds.Width:0.#}");
        }
        finally
        {
            window.Close();
        }
    }
}

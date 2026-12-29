using System.Runtime.InteropServices;
using AngelSix.Themes.Default;
using AngelSix.Themes.Win98;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Win98ShowcaseView = AvaloniaThemeLab.Win98Showcase.Views;
using Win98ShowcaseVm = AvaloniaThemeLab.Win98Showcase.ViewModels;
using Xunit;

namespace AvaloniaThemeLab.Tests;

[Trait("Tier", "Unit")]
public sealed class Win98ThemeTests
{
    #region Methods

    [AvaloniaFact]
    public void Win98Theme_exposes_authentic_palette_zero_radius_and_bevel_tokens()
    {
        var win98 = new Win98Theme();
        var standard = new DefaultTheme();

        Assert.Equal(0, win98.Radius);
        Assert.NotEqual(standard.Radius, win98.Radius);
        Assert.Equal(Color.Parse("#C0C0C0"), win98.Win98Face);
        Assert.Equal(Color.Parse("#008080"), win98.Win98Desktop);
        Assert.Equal(Color.Parse("#000080"), win98.Win98TitleActiveStart);
        Assert.Equal(Color.Parse("#1084D0"), win98.Win98TitleActiveEnd);
        Assert.Equal(Color.Parse("#FFFFFF"), win98.Win98FieldFill);
        Assert.False(win98.AutoHideScrollBars);
        Assert.False(win98.WebRenderStyle);
        Assert.Equal(0, win98.Animation);
        Assert.Equal(1.0, win98.HoverScale);
        Assert.Equal(1.0, win98.PressedScale);

        Assert.IsType<LinearGradientBrush>(win98.Win98TitleBarBrush);
        Assert.IsType<LinearGradientBrush>(win98.Win98InactiveTitleBarBrush);
        Assert.IsType<LinearGradientBrush>(win98.Win98StartBannerBrush);
        Assert.IsType<DrawingBrush>(win98.Win98DitherTrackBrush);
        Assert.IsType<DrawingBrush>(win98.Win98ProgressBlockBrush);
        Assert.IsType<DrawingBrush>(win98.Win98SliderThumbBrush);
        Assert.IsType<DrawingBrush>(win98.Win98SliderVerticalThumbBrush);

        win98.IsDark = true;
        Assert.NotEqual(Color.Parse("#C0C0C0"), win98.Win98Face);
        Assert.NotEqual(Color.Parse("#FFFFFF"), win98.Win98FieldFill);
    }

    [AvaloniaTheory]
    [InlineData(0, 0)]
    [InlineData(7, 0)]
    [InlineData(8, 8)]
    [InlineData(9, 8)]
    [InlineData(15, 8)]
    [InlineData(18, 18)]
    [InlineData(27, 18)]
    [InlineData(28, 28)]
    [InlineData(145, 138)]
    public void Win98ProgressQuantizer_quantizes_to_whole_8px_chunks_only(double rawLength, double expected)
    {
        var quantized = Win98ProgressQuantizer.QuantizeLength(rawLength, baseSize: 1.0);
        Assert.Equal(expected, quantized, precision: 3);
    }

    [AvaloniaFact]
    public void Win98Tabs_keep_regular_weight_and_zero_horizontal_shift_and_progressbar_quantizes_clip()
    {
        var win98 = new Win98Theme { IsDark = false };
        using var scope = TestTheme.Activate(win98, out _);

        var vm = new Win98ShowcaseVm.MainWindowViewModel(win98);
        var window = new Win98ShowcaseView.MainWindow { DataContext = vm, Width = 1240, Height = 780 };
        window.Styles.Add(win98);
        try
        {
            window.Show();
            Pump(window);

            // Tabs: selected tab keeps Regular weight and does not shift neighboring tabs horizontally
            var tabs = window.GetVisualDescendants().OfType<TabItem>().ToList();
            Assert.True(tabs.Count >= 3);
            Assert.Equal(FontWeight.Regular, tabs[0].FontWeight);
            var secondTabXBefore = tabs[1].Bounds.X;

            vm.SelectedTabIndex = 1;
            Pump(window);
            Assert.Equal(FontWeight.Regular, tabs[1].FontWeight);
            Assert.Equal(secondTabXBefore, tabs[1].Bounds.X, precision: 1);

            // Switch back to General tab and verify ProgressBar has exact inner padding and whole-chunk Clip
            vm.SelectedTabIndex = 0;
            vm.ProgressValue = 68;
            Pump(window);

            var progressBar = window.GetVisualDescendants().OfType<ProgressBar>().First();
            Assert.Equal(new Thickness(4), progressBar.Padding);

            var indicator = progressBar.GetVisualDescendants().OfType<Border>().First(b => b.Name == "PART_Indicator");
            var clip = Assert.IsType<RectangleGeometry>(indicator.Clip);
            var expectedClip = Win98ProgressQuantizer.QuantizeLength(indicator.Bounds.Width, win98.BaseSize);
            Assert.Equal(expectedClip, clip.Rect.Width, precision: 2);
            Assert.True(clip.Rect.Width <= indicator.Bounds.Width);
            Assert.Equal(0, (clip.Rect.Width + 2) % 10, precision: 2);
        }
        finally
        {
            window.Close();
            window.Styles.Remove(win98);
        }
    }

    [AvaloniaFact]
    public void Win98Showcase_renders_distinct_light_and_dark_frames_and_supports_desktop_interaction()
    {
        var win98 = new Win98Theme { IsDark = false };
        using var scope = TestTheme.Activate(win98, out _);

        var vm = new Win98ShowcaseVm.MainWindowViewModel(win98);
        var window = new Win98ShowcaseView.MainWindow { DataContext = vm, Width = 1240, Height = 780 };
        window.Styles.Add(win98);
        try
        {
            window.Show();
            Pump(window);

            // Verify reusable Win98 chrome & desktop widgets are realized in the visual tree
            Assert.NotEmpty(window.GetVisualDescendants().OfType<Win98WindowFrame>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<Win98StatusPane>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<Win98Taskbar>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<Win98StartMenu>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<TabControl>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<ProgressBar>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<TreeView>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<ListBox>());

            using var lightFrame = window.CaptureRenderedFrame();
            Assert.NotNull(lightFrame);
            var lightSamples = SampleGrid(lightFrame!);
            Assert.True(DistinctColorCount(lightSamples) >= 8);

            // Start Menu toggle visibly changes the rendered desktop
            vm.ToggleStartMenuCommand.Execute(null);
            Assert.True(vm.IsStartMenuOpen);
            Pump(window);
            var startMenu = window.GetVisualDescendants().OfType<Win98StartMenu>().First();
            Assert.True(startMenu.Bounds.Width >= 180, $"Expected StartMenu width >= 180, got {startMenu.Bounds.Width}");
            Assert.True(startMenu.Bounds.Height >= 100, $"Expected StartMenu height >= 100, got {startMenu.Bounds.Height}");
            using var startMenuFrame = window.CaptureRenderedFrame();
            Assert.NotNull(startMenuFrame);
            Assert.True(DifferenceRatio(lightSamples, SampleGrid(startMenuFrame!)) > 0.005);

            // Opening Notepad closes Start Menu and focuses Notepad; Word Wrap & live stats work
            vm.OpenNotepadCommand.Execute(null);
            Assert.False(vm.IsStartMenuOpen);
            Assert.True(vm.IsNotepadVisible);
            Assert.True(vm.IsNotepadActive);
            vm.NotepadText = "Line 1\nLine 2";
            Assert.Equal("Ln 2, Chars 13", vm.NotepadStats);
            vm.ToggleNotepadWordWrapCommand.Execute(null);
            Assert.False(vm.NotepadWordWrap);

            // Minimize & restore via Taskbar
            vm.MinimizeNotepadCommand.Execute(null);
            Assert.False(vm.IsNotepadVisible);
            Assert.True(vm.IsNotepadOpen);
            vm.ToggleNotepadTaskbarCommand.Execute(null);
            Assert.True(vm.IsNotepadVisible);
            Assert.True(vm.IsNotepadActive);

            // Close window cleanly
            vm.CloseNotepadCommand.Execute(null);
            Assert.False(vm.IsNotepadOpen);
            Assert.False(vm.IsNotepadVisible);

            // Exercise ViewModel commands and verify live state updates
            vm.ProgressValue = 90;
            vm.ApplyCommand.Execute(null);
            Assert.Contains("90%", vm.StatusMessage);

            // Switch to Dark mode and verify frame visibly changes
            vm.SelectDarkCommand.Execute(null);
            Pump(window);
            using var darkFrame = window.CaptureRenderedFrame();
            Assert.NotNull(darkFrame);
            var darkSamples = SampleGrid(darkFrame!);
            Assert.True(DifferenceRatio(lightSamples, darkSamples) > 0.30);
            Assert.True(MeanLuminance(darkSamples) < MeanLuminance(lightSamples));

            // Switch tab and verify rendered frame changes
            vm.SelectLightCommand.Execute(null);
            vm.SelectedTabIndex = 1;
            Pump(window);
            using var deviceTabFrame = window.CaptureRenderedFrame();
            Assert.NotNull(deviceTabFrame);
            Assert.True(DifferenceRatio(lightSamples, SampleGrid(deviceTabFrame!)) > 0.05);
        }
        finally
        {
            window.Close();
            window.Styles.Remove(win98);
        }
    }

    private static void Pump(Window window)
    {
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }

    private static uint[] SampleGrid(WriteableBitmap frame)
    {
        using var locked = frame.Lock();
        const int step = 8;
        var cols = frame.PixelSize.Width / step;
        var rows = frame.PixelSize.Height / step;
        var samples = new uint[cols * rows];
        var index = 0;
        for (var y = step / 2; y < frame.PixelSize.Height && index < samples.Length; y += step)
        {
            var rowOffset = y * locked.RowBytes;
            for (var x = step / 2; x < frame.PixelSize.Width && index < samples.Length; x += step)
                samples[index++] = unchecked((uint)Marshal.ReadInt32(locked.Address, rowOffset + x * 4));
        }
        return samples;
    }

    private static int DistinctColorCount(uint[] pixels) => pixels.Distinct().Count();

    private static double MeanLuminance(uint[] pixels)
    {
        double total = 0;
        foreach (var bgra in pixels)
        {
            var b = (byte)(bgra & 0xFF);
            var g = (byte)((bgra >> 8) & 0xFF);
            var r = (byte)((bgra >> 16) & 0xFF);
            total += (0.2126 * r + 0.7152 * g + 0.0722 * b) / 255.0;
        }
        return total / pixels.Length;
    }

    private static double DifferenceRatio(uint[] first, uint[] second)
    {
        var diff = 0;
        for (var i = 0; i < first.Length; i++)
        {
            if (first[i] != second[i]) diff++;
        }
        return (double)diff / first.Length;
    }

    #endregion Methods
}

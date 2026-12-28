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
        Assert.IsType<DrawingBrush>(win98.Win98DitherTrackBrush);
        Assert.IsType<DrawingBrush>(win98.Win98ProgressBlockBrush);

        win98.IsDark = true;
        Assert.NotEqual(Color.Parse("#C0C0C0"), win98.Win98Face);
        Assert.NotEqual(Color.Parse("#FFFFFF"), win98.Win98FieldFill);
    }

    [AvaloniaFact]
    public void Win98Showcase_renders_distinct_light_and_dark_frames_and_supports_live_interaction()
    {
        var win98 = new Win98Theme { IsDark = false };
        using var scope = TestTheme.Activate(win98, out _);

        var vm = new Win98ShowcaseVm.MainWindowViewModel(win98);
        var window = new Win98ShowcaseView.MainWindow { DataContext = vm, Width = 1120, Height = 720 };
        window.Styles.Add(win98);
        try
        {
            window.Show();
            Pump(window);

            // Verify key Win98 chrome and core controls are realized in the visual tree
            Assert.NotEmpty(window.GetVisualDescendants().OfType<Win98WindowFrame>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<Win98StatusPane>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<TabControl>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<ProgressBar>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<TreeView>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<ListBox>());

            using var lightFrame = window.CaptureRenderedFrame();
            Assert.NotNull(lightFrame);
            var lightSamples = SampleGrid(lightFrame!);
            Assert.True(DistinctColorCount(lightSamples) >= 8);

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
            using var hardwareTabFrame = window.CaptureRenderedFrame();
            Assert.NotNull(hardwareTabFrame);
            Assert.True(DifferenceRatio(lightSamples, SampleGrid(hardwareTabFrame!)) > 0.05);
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

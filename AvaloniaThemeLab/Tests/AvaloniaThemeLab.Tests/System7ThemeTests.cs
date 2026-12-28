using System;
using System.Linq;
using System.Runtime.InteropServices;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;
using AngelSix.Themes.Prism;
using AngelSix.Themes.System7;
using AngelSix.Themes.System7.Widgets;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using System7ShowcaseView = AvaloniaThemeLab.System7Showcase.Views;
using System7ShowcaseVm = AvaloniaThemeLab.System7Showcase.ViewModels;
using Xunit;

namespace AvaloniaThemeLab.Tests;

[Trait("Tier", "Unit")]
public sealed class System7ThemeTests
{
    #region Methods

    [AvaloniaFact]
    public void System7_theme_exposes_classic_monochrome_tokens_and_zero_hover_zoom()
    {
        var system7 = new System7Theme();

        Assert.False(system7.AutoHideScrollBars);
        Assert.False(system7.WebRenderStyle);
        Assert.Equal(0, system7.Animation);
        Assert.Equal(1.0, system7.HoverScale);
        Assert.Equal(1.0, system7.PressedScale);
        Assert.Equal(Color.Parse("#FFFFFF"), system7.System7Paper);
        Assert.Equal(Color.Parse("#000000"), system7.System7Ink);
        Assert.NotEqual(default, system7.PanelShadow);
        Assert.NotEqual(default, system7.System7DefaultButtonRing);
        Assert.IsType<DrawingBrush>(system7.System7DesktopBrush);
        Assert.IsType<DrawingBrush>(system7.System7ScrollTrackBrush);
        Assert.IsType<DrawingBrush>(system7.System7TitlePinstripeBrush);

        system7.IsDark = true;
        Assert.Equal(Color.Parse("#111111"), system7.System7Paper);
        Assert.Equal(Color.Parse("#F5F5F5"), system7.System7Ink);
    }

    [AvaloniaFact]
    public void System7_theme_renders_distinct_light_and_dark_frames_pairwise_distinct_from_other_themes()
    {
        var system7Light = CaptureThemeScene(new System7Theme(), isDark: false);
        var system7Dark = CaptureThemeScene(new System7Theme(), isDark: true);
        var defaultLight = CaptureThemeScene(new DefaultTheme(), isDark: false);
        var pencilLight = CaptureThemeScene(new PencilTheme(), isDark: false);
        var prismDark = CaptureThemeScene(new PrismTheme(), isDark: true);

        Assert.True(MeanLuminance(system7Light) > 0.70);
        Assert.True(MeanLuminance(system7Dark) < 0.25);
        Assert.True(DifferenceRatio(system7Light, system7Dark) > 0.50);
        Assert.True(DifferenceRatio(system7Light, defaultLight) > 0.05);
        Assert.True(DifferenceRatio(system7Light, pencilLight) > 0.15);
        Assert.True(DifferenceRatio(system7Dark, prismDark) > 0.05);
    }

    [AvaloniaFact]
    public void System7_showcase_renders_chrome_widgets_and_responds_to_commands_and_mode_toggle()
    {
        var system7 = new System7Theme();
        using var scope = TestTheme.Activate(system7, out _);
        Application.Current!.Styles.Add(system7);

        var vm = new System7ShowcaseVm.MainWindowViewModel(system7);
        var window = new System7ShowcaseView.MainWindow { DataContext = vm, Width = 1120, Height = 740 };

        try
        {
            window.Show();
            Pump(window);

            Assert.NotEmpty(window.GetVisualDescendants().OfType<System7DesktopBackdrop>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<System7WindowFrame>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<System7TitleBar>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<System7AlertDialog>());

            using var lightFrame = window.CaptureRenderedFrame();
            Assert.NotNull(lightFrame);
            var lightSamples = SampleGrid(lightFrame!);
            Assert.True(MeanLuminance(lightSamples) > 0.65);

            vm.VolumeName = "Quadra 700 HD";
            vm.ApplyControlPanelCommand.Execute(null);
            Assert.Contains("Quadra 700 HD", vm.StatusMessage, StringComparison.Ordinal);

            vm.EmptyTrashCommand.Execute(null);
            Assert.Contains("Trash emptied", vm.StatusMessage, StringComparison.Ordinal);

            vm.ToggleModeCommand.Execute(null);
            Pump(window);
            Assert.True(system7.IsDark);
            using var darkFrame = window.CaptureRenderedFrame();
            Assert.NotNull(darkFrame);
            var darkSamples = SampleGrid(darkFrame!);
            Assert.True(MeanLuminance(darkSamples) < 0.30);
            Assert.True(DifferenceRatio(lightSamples, darkSamples) > 0.50);
        }
        finally
        {
            window.Close();
            Application.Current!.Styles.Remove(system7);
        }
    }

    private static uint[] CaptureThemeScene(DefaultTheme theme, bool isDark)
    {
        theme.IsDark = isDark;
        using var scope = TestTheme.Activate(theme, out _);

        var content = new StackPanel
        {
            Margin = new Thickness(24),
            Spacing = 12,
            Children =
            {
                new TextBox { Text = "Macintosh HD" },
                new CheckBox { Content = "Show Desktop Pattern", IsChecked = true },
                new RadioButton { Content = "Black & White (1-Bit)", IsChecked = true },
                new ProgressBar { Minimum = 0, Maximum = 100, Value = 68 },
                new Button { Content = "OK", IsDefault = true }
            }
        };

        var window = new Window { Width = 520, Height = 360, Content = content };
        window.Styles.Add(theme);
        if (theme.TryGetResource(typeof(Window), null, out var wt) && wt is Avalonia.Styling.ControlTheme ct)
            window.Theme = ct;

        try
        {
            window.Show();
            Pump(window);
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
            return SampleGrid(frame!);
        }
        finally
        {
            window.Close();
            window.Styles.Remove(theme);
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
            if (first[i] != second[i])
                diff++;
        }
        return (double)diff / first.Length;
    }

    #endregion Methods
}

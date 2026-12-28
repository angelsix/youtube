using System.Runtime.InteropServices;
using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;
using AngelSix.Themes.Prism;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ShowcaseVm = AvaloniaThemeLab.Showcase.ViewModels;
using ShowcaseView = AvaloniaThemeLab.Showcase.Views;
using Xunit;

namespace AvaloniaThemeLab.Tests;

[Trait("Tier", "Unit")]
public sealed class PrismThemeAndShowcaseTests
{
    [AvaloniaFact]
    public void Prism_theme_renders_distinct_light_and_dark_frames_pairwise_distinct_from_Default_and_Pencil()
    {
        var prism = new PrismTheme();
        var standard = new DefaultTheme();
        var pencil = new PencilTheme();
        Assert.NotEqual(standard.HeadingFontFamily, prism.HeadingFontFamily);
        Assert.NotEqual(standard.Radius, prism.Radius);
        Assert.True(prism.LiquidGlass);
        Assert.False(standard.LiquidGlass);
        Assert.False(pencil.LiquidGlass);

        var prismLight = CaptureThemeScene(new PrismTheme(), isDark: false);
        var prismDark = CaptureThemeScene(new PrismTheme(), isDark: true);
        var defaultDark = CaptureThemeScene(new DefaultTheme(), isDark: true);
        var pencilDark = CaptureThemeScene(new PencilTheme(), isDark: true);

        Assert.True(DistinctColorCount(prismLight) >= 8);
        Assert.True(DistinctColorCount(prismDark) >= 8);
        Assert.True(MeanLuminance(prismLight) > 0.70);
        Assert.True(MeanLuminance(prismDark) < 0.25);
        Assert.True(DifferenceRatio(prismLight, prismDark) > 0.50);
        Assert.True(DifferenceRatio(prismDark, defaultDark) > 0.10);
        Assert.True(DifferenceRatio(prismDark, pencilDark) > 0.10);
    }

    [AvaloniaFact]
    public void LineGraph_renders_sparkline_and_detailed_modes_and_updates_hover_readout()
    {
        var sparkline = new LineGraph { Width = 80, Height = 30, ShowFill = false, Values = LineGraphDesignData.PreviewPositive };
        var detailed = new LineGraph
        {
            Width = 420,
            Height = 200,
            ShowGrid = true,
            ShowYAxis = true,
            ShowFill = true,
            ShowEndDot = true,
            ShowReferenceLine = true,
            ShowHoverReadout = true,
            ReferenceValue = 3.29,
            Values = LineGraphDesignData.PreviewDetailed
        };

        var window = new Window { Width = 520, Height = 300, Content = new StackPanel { Spacing = 16, Children = { sparkline, detailed } } };
        try
        {
            window.Show();
            Pump(window);

            Assert.Equal(-1, detailed.HoveredIndex);
            var pt = detailed.TranslatePoint(new Point(detailed.Bounds.Width * 0.4, detailed.Bounds.Height * 0.5), window)!.Value;
            window.MouseMove(pt);
            Pump(window);

            Assert.True(detailed.HoveredIndex >= 0);
            Assert.NotNull(detailed.HoveredValue);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void LineGraph_renders_distinct_frames_for_Smooth_Bars_Dots_and_Step_modes()
    {
        uint[] CaptureMode(GraphStyle style)
        {
            var graph = new LineGraph
            {
                Width = 420,
                Height = 200,
                GraphStyle = style,
                ShowGrid = true,
                ShowVerticalGrid = true,
                ShowYAxis = true,
                ShowFill = true,
                ShowGlow = true,
                ShowEndDot = true,
                UnitSuffix = "V",
                WindowLabel = "10ms/div",
                Values = LineGraphDesignData.PreviewDetailed,
                SecondaryValues = LineGraphDesignData.PreviewPositive
            };
            var window = new Window { Width = 460, Height = 240, Content = graph };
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
            }
        }

        var smooth = CaptureMode(GraphStyle.Smooth);
        var bars = CaptureMode(GraphStyle.Bars);
        var dots = CaptureMode(GraphStyle.Dots);
        var step = CaptureMode(GraphStyle.Step);

        Assert.True(DifferenceRatio(smooth, bars) > 0.02);
        Assert.True(DifferenceRatio(smooth, dots) > 0.02);
        Assert.True(DifferenceRatio(bars, dots) > 0.02);
        Assert.True(DifferenceRatio(bars, step) > 0.02);
    }

    [AvaloniaFact]
    public void VectorBackdrop_renders_deterministically_and_adapts_to_injected_svg_shapes()
    {
        var prism = new PrismTheme { IsDark = true, Animation = 0 };
        using var scope = TestTheme.Activate(prism, out _);

        uint[] CaptureShape(string svg)
        {
            var backdrop = new VectorBackdrop
            {
                Width = 480,
                Height = 320,
                ShapeData = svg,
                Seed = 42,
                MotionSpeed = 0,
                Palette = prism.Illustration,
                AccentName = nameof(AccentKind.Primary)
            };
            var window = new Window { Width = 480, Height = 320, Content = backdrop };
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
            }
        }

        var crystalA = CaptureShape(VectorBackdrop.DefaultCrystalSvg);
        var crystalB = CaptureShape(VectorBackdrop.DefaultCrystalSvg);
        var hexagon = CaptureShape(VectorBackdrop.HexagonSvg);

        Assert.Equal(crystalA, crystalB);
        Assert.True(DifferenceRatio(crystalA, hexagon) > 0.02);
    }

    [AvaloniaFact]
    public void SurfaceEffect_attaches_and_detaches_glass_layer_when_toggled()
    {
        var panel = new Grid();
        SurfaceEffect.SetKind(panel, SurfaceEffectKind.Glass);
        Assert.Single(panel.Children);

        SurfaceEffect.SetActive(panel, false);
        Assert.Empty(panel.Children);

        SurfaceEffect.SetActive(panel, true);
        Assert.Single(panel.Children);
    }

    [AvaloniaFact]
    public void Showcase_propagates_accent_changes_live_and_switches_skins_and_pages()
    {
        var prism = new PrismTheme { IsDark = true };
        var standard = new DefaultTheme();
        var pencil = new PencilTheme();
        using var scope = TestTheme.Activate(prism, out var context);

        var vm = new ShowcaseVm.MainWindowViewModel(context, prism, standard, pencil, autoStartDemo: false);
        var window = new ShowcaseView.MainWindow { DataContext = vm, Width = 1360, Height = 860 };
        window.Styles.Add(prism);
        try
        {
            window.Show();
            Pump(window);

            // Verify Bench Meter starts active and mode/probe/graph-style switching updates the digital readout and LevelTube
            var benchMeter = Assert.IsType<ShowcaseVm.BenchMeterPageViewModel>(vm.SelectedPage);
            Assert.NotEmpty(window.GetVisualDescendants().OfType<MeterDisplay>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<LevelTube>());
            var initialReading = benchMeter.DisplayReading;
            benchMeter.SelectedMode = "Diode";
            Assert.Equal("TP3", benchMeter.SelectedProbe.Code);
            Assert.Equal(GraphStyle.Dots, benchMeter.SelectedGraphStyle);
            benchMeter.SelectedMode = "mA";
            Assert.Equal("TP4", benchMeter.SelectedProbe.Code);
            Assert.Equal(GraphStyle.Bars, benchMeter.SelectedGraphStyle);
            Assert.NotEqual(initialReading, benchMeter.DisplayReading);
            benchMeter.RelativeMode = true;
            Assert.True(benchMeter.DisplayReading.StartsWith("+") || benchMeter.DisplayReading.StartsWith("-"));
            benchMeter.RelativeMode = false;
            benchMeter.SelectedMode = "DC V";
            Pump(window);

            // Capture Bench Meter in Prism Dark (Primary accent)
            using var darkPrimary = window.CaptureRenderedFrame();
            Assert.NotNull(darkPrimary);
            var darkPrimarySamples = SampleGrid(darkPrimary!);

            // Switch Accent to Warning -> UI must visually change immediately!
            vm.SelectedAccent = new AccentHue(nameof(AccentKind.Warning));
            Pump(window);
            using var darkWarning = window.CaptureRenderedFrame();
            Assert.NotNull(darkWarning);
            Assert.True(DifferenceRatio(darkPrimarySamples, SampleGrid(darkWarning!)) > 0.05);

            // Switch to Prism Light
            vm.SelectedAccent = new AccentHue(nameof(AccentKind.Primary));
            vm.IsDark = false;
            Pump(window);
            using var lightFrame = window.CaptureRenderedFrame();
            Assert.NotNull(lightFrame);
            Assert.True(MeanLuminance(SampleGrid(lightFrame!)) > 0.70);

            // Switch skins live
            vm.SelectedSkin = ShowcaseVm.SkinChoice.Pencil;
            Assert.IsType<PencilTheme>(context.Active);
            vm.SelectedSkin = ShowcaseVm.SkinChoice.Default;
            Assert.IsType<DefaultTheme>(context.Active);
            vm.SelectedSkin = ShowcaseVm.SkinChoice.Prism;
            Assert.IsType<PrismTheme>(context.Active);
        }
        finally
        {
            window.Close();
            window.Styles.Remove(prism);
        }
    }

    private static uint[] CaptureThemeScene(DefaultTheme theme, bool isDark)
    {
        theme.IsDark = isDark;
        using var scope = TestTheme.Activate(theme, out _);

        var card = new ChartCard
        {
            Margin = new Thickness(24),
            Badge = "CORE",
            Title = "3.3V Logic Rail",
            PrimaryValue = "3.37",
            DeltaText = "+0.08 (+2.43%)",
            Subtitle = "Power Supply · 1M",
            ReferenceValue = 3.29,
            Series = LineGraphDesignData.PreviewDetailed
        };

        var window = new Window { Width = 640, Height = 420, Content = card };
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

    [AvaloniaFact]
    public void ToggleButton_keeps_visible_focus_border_and_CardSurface_detaches_glass_when_leaving_Raised()
    {
        var prism = new PrismTheme { IsDark = true, Animation = 0, LiquidGlass = true };
        using var scope = TestTheme.Activate(prism, out _);

        var toggle = new Avalonia.Controls.Primitives.ToggleButton { Content = "Focus me" };
        var innerText = new TextBlock { Text = "Card body" };
        var card = new Border { Child = innerText };
        CardSurface.SetKind(card, CardKind.Raised);

        var window = new Window
        {
            Width = 400,
            Height = 240,
            Content = new StackPanel { Spacing = 12, Children = { toggle, card } }
        };
        try
        {
            window.Show();
            Pump(window);

            toggle.Focus();
            Pump(window);
            Assert.True(toggle.BorderThickness.Left > 0, "Focused ToggleButton must retain a visible focus border.");

            // CardSurface Raised attaches Glass; switching back to Standard detaches cleanly and restores original child.
            Assert.Equal(SurfaceEffectKind.Glass, SurfaceEffect.GetKind(card));
            CardSurface.SetKind(card, CardKind.Standard);
            Pump(window);
            Assert.Equal(SurfaceEffectKind.None, SurfaceEffect.GetKind(card));
            Assert.Same(innerText, card.Child);
        }
        finally
        {
            window.Close();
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
}

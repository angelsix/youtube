using System.Runtime.InteropServices;
using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.CleanJuice;
using AngelSix.Themes.Default;
using AngelSix.Themes.Prism;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CleanJuiceVm = AvaloniaThemeLab.CleanJuiceShowcase.ViewModels;
using CleanJuiceView = AvaloniaThemeLab.CleanJuiceShowcase.Views;
using Xunit;

namespace AvaloniaThemeLab.Tests;

[Trait("Tier", "Unit")]
public sealed class CleanJuiceThemeTests
{
    #region Tests

    [AvaloniaFact]
    public void CleanJuice_theme_renders_distinct_light_and_dark_frames_distinct_from_Default_and_Prism()
    {
        var cleanJuice = new CleanJuiceTheme();
        var standard = new DefaultTheme();
        var prism = new PrismTheme();

        Assert.NotEqual(standard.HeadingFontFamily, cleanJuice.HeadingFontFamily);
        Assert.NotEqual(standard.Radius, cleanJuice.Radius);
        Assert.NotEqual(prism.Radius, cleanJuice.Radius);
        Assert.IsType<CleanJuiceIcons>(cleanJuice.Icons);
        Assert.False(string.IsNullOrWhiteSpace(cleanJuice.Icons.LightningBolt));

        var cjLight = CaptureThemeScene(new CleanJuiceTheme(), isDark: false);
        var cjDark = CaptureThemeScene(new CleanJuiceTheme(), isDark: true);
        var defaultDark = CaptureThemeScene(new DefaultTheme(), isDark: true);
        var prismDark = CaptureThemeScene(new PrismTheme(), isDark: true);

        Assert.True(DistinctColorCount(cjLight) >= 6);
        Assert.True(DistinctColorCount(cjDark) >= 6);
        Assert.True(MeanLuminance(cjLight) > 0.70);
        Assert.True(MeanLuminance(cjDark) < 0.25);
        Assert.True(DifferenceRatio(cjLight, cjDark) > 0.50);
        Assert.True(DifferenceRatio(cjDark, defaultDark) > 0.08);
        Assert.True(DifferenceRatio(cjDark, prismDark) > 0.08);
    }

    [AvaloniaFact]
    public void CleanJuiceBackdrop_renders_deterministically_respects_IsVisible_and_advances_phase()
    {
        var theme = new CleanJuiceTheme { IsDark = true, Animation = 0 };
        using var scope = TestTheme.Activate(theme, out _);

        var backdrop = new CleanJuiceBackdrop(TimeProvider.System)
        {
            Width = 480,
            Height = 320,
            Palette = theme.Illustration,
            MotionSpeed = 0,
            Seed = 7
        };

        var window = new Window { Width = 480, Height = 320, Content = backdrop };
        try
        {
            window.Show();
            Pump(window);

            using var frameA = window.CaptureRenderedFrame();
            Assert.NotNull(frameA);
            var samplesA = SampleGrid(frameA!);

            using var frameB = window.CaptureRenderedFrame();
            Assert.NotNull(frameB);
            Assert.Equal(samplesA, SampleGrid(frameB!));

            // Advancing phase with MotionSpeed > 0 changes the rendered cyber grid / lightning frame
            backdrop.MotionSpeed = 1.0;
            backdrop.AdvancePhase(1.25);
            Pump(window);
            Assert.True(backdrop.ElapsedSeconds >= 1.25);
            using var frameAdvanced = window.CaptureRenderedFrame();
            Assert.NotNull(frameAdvanced);
            Assert.True(DifferenceRatio(samplesA, SampleGrid(frameAdvanced!)) > 0.005);

            // Hiding the layer clears its rendered contribution
            backdrop.IsVisible = false;
            Pump(window);
            using var frameHidden = window.CaptureRenderedFrame();
            Assert.NotNull(frameHidden);
            Assert.True(DifferenceRatio(samplesA, SampleGrid(frameHidden!)) > 0.05);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void TierPill_maps_CleanJuice_tiers_to_accents_and_CleanJuiceGlow_applies_DropShadowEffect()
    {
        var theme = new CleanJuiceTheme { IsDark = true };
        using var scope = TestTheme.Activate(theme, out _);

        var core = new TierPill { Tier = CleanJuiceTier.Core, Label = "CORE", IsSelected = true };
        var pro = new TierPill { Tier = CleanJuiceTier.Pro, Label = "PRO", IsSelected = false };
        var ultra = new TierPill { Tier = CleanJuiceTier.Ultra, Label = "ULTRA", IsSelected = true };

        Assert.Equal(AccentKind.Primary, core.ResolvedAccent);
        Assert.Equal(AccentKind.Destructive, pro.ResolvedAccent);
        Assert.Equal(AccentKind.Warning, ultra.ResolvedAccent);

        var icon = new AngelSix.Themes.Default.Icon { Content = nameof(CleanJuiceIcons.LightningBolt), Size = 24 };
        CleanJuiceGlow.SetEnabled(icon, true);
        Assert.IsType<DropShadowEffect>(icon.Effect);

        CleanJuiceGlow.SetEnabled(icon, false);
        Assert.Null(icon.Effect);
    }

    [AvaloniaFact]
    public void CleanJuiceShowcase_renders_dashboard_and_updates_live_on_tier_mode_and_charge_changes()
    {
        var theme = new CleanJuiceTheme { IsDark = true, Animation = 0 };
        using var scope = TestTheme.Activate(theme, out var context);

        var vm = new CleanJuiceVm.MainWindowViewModel(context, theme)
        {
            BackdropMotionSpeed = 0
        };
        var window = new CleanJuiceView.MainWindow { DataContext = vm, Width = 1360, Height = 880 };
        window.Styles.Add(theme);
        try
        {
            window.Show();
            Pump(window);

            Assert.Equal(4, window.GetVisualDescendants().OfType<BatteryCellCard>().Count());
            Assert.Equal(4, window.GetVisualDescendants().OfType<TelemetryCard>().Count());
            Assert.Equal(3, window.GetVisualDescendants().OfType<TierPill>().Count());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<PowerMeter>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<ThermalGauge>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<LineGraph>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<CleanJuiceBackdrop>());

            using var darkFrame = window.CaptureRenderedFrame();
            Assert.NotNull(darkFrame);
            var darkSamples = SampleGrid(darkFrame!);
            Assert.True(MeanLuminance(darkSamples) < 0.30);

            // Switching tier from Ultra to Pro updates accent live and visually changes the frame
            vm.SelectTierCommand.Execute(CleanJuiceTier.Pro);
            Pump(window);
            Assert.Equal(CleanJuiceTier.Pro, vm.SelectedTier);
            Assert.Equal(AccentKind.Destructive, vm.ActiveAccentKind);
            using var proFrame = window.CaptureRenderedFrame();
            Assert.NotNull(proFrame);
            Assert.True(DifferenceRatio(darkSamples, SampleGrid(proFrame!)) > 0.02);

            // Adjusting PackChargePercent syncs all four AA cells
            vm.PackChargePercent = 85;
            Assert.Equal("85%", vm.PackChargeHeadline);
            Assert.All(vm.Cells, cell => Assert.InRange(cell.ChargePercent, 84, 86));

            // Toggling to Light mode flips canvas luminance cleanly
            vm.ToggleModeCommand.Execute(null);
            Pump(window);
            Assert.False(vm.IsDark);
            using var lightFrame = window.CaptureRenderedFrame();
            Assert.NotNull(lightFrame);
            Assert.True(MeanLuminance(SampleGrid(lightFrame!)) > 0.65);
        }
        finally
        {
            window.Close();
            window.Styles.Remove(theme);
        }
    }

    [AvaloniaFact]
    public void Core_Pro_Ultra_TierPills_have_zero_layout_shift_across_tier_switches()
    {
        var theme = new CleanJuiceTheme { IsDark = true, Animation = 0 };
        using var scope = TestTheme.Activate(theme, out var context);

        var vm = new CleanJuiceVm.MainWindowViewModel(context, theme)
        {
            BackdropMotionSpeed = 0
        };
        var window = new CleanJuiceView.MainWindow { DataContext = vm, Width = 1440, Height = 960 };
        window.Styles.Add(theme);
        try
        {
            window.Show();
            Pump(window);

            var pills = window.GetVisualDescendants().OfType<TierPill>().ToList();
            Assert.Equal(3, pills.Count);

            static (Point Origin, Size Size)[] MeasurePills(List<TierPill> tierPills, Window host) =>
                [.. tierPills.Select(p => (p.TranslatePoint(default, host) ?? default, p.Bounds.Size))];

            vm.SelectTierCommand.Execute(CleanJuiceTier.Core);
            Pump(window);
            var baseline = MeasurePills(pills, window);

            foreach (var tier in new[] { CleanJuiceTier.Pro, CleanJuiceTier.Ultra, CleanJuiceTier.Core })
            {
                vm.SelectTierCommand.Execute(tier);
                Pump(window);
                var current = MeasurePills(pills, window);

                for (var i = 0; i < pills.Count; i++)
                {
                    Assert.InRange(Math.Abs(current[i].Origin.X - baseline[i].Origin.X), 0, 0.01);
                    Assert.InRange(Math.Abs(current[i].Origin.Y - baseline[i].Origin.Y), 0, 0.01);
                    Assert.InRange(Math.Abs(current[i].Size.Width - baseline[i].Size.Width), 0, 0.01);
                    Assert.InRange(Math.Abs(current[i].Size.Height - baseline[i].Size.Height), 0, 0.01);
                }
            }
        }
        finally
        {
            window.Close();
            window.Styles.Remove(theme);
        }
    }

    #endregion Tests

    #region Helpers

    private static uint[] CaptureThemeScene(DefaultTheme theme, bool isDark)
    {
        theme.IsDark = isDark;
        using var scope = TestTheme.Activate(theme, out _);

        var card = new TelemetryCard
        {
            Margin = new Thickness(24),
            Label = "CHARGE CURRENT",
            Value = "452",
            Unit = "mA",
            Subtitle = "Nominal · target 450 mA",
            IconName = nameof(CleanJuiceIcons.LightningBolt),
            ValueAccent = AccentKind.Success
        };

        var window = new Window { Width = 480, Height = 260, Content = card };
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

    private static int DistinctColorCount(uint[] pixels) => pixels.Distinct().Count();

    private static double MeanLuminance(uint[] pixels)
    {
        double total = 0;
        foreach (var bgra in pixels)
        {
            var b = (byte)(bgra & 0xFF);
            var g = (byte)((bgra >> 8) & 0xFF);
            var r = (byte)((bgra >> 16) & 0xFF);
            total += (0.2126 * r + 0.7152 * g + 0.722 * 0 + 0.0722 * b) / 255.0;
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

    #endregion Helpers
}

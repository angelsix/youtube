using System;
using System.Diagnostics;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using AngelSix.Themes.Prism;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Xunit;

namespace AvaloniaThemeLab.Tests;

[Trait("Tier", "Unit")]
public sealed class PerformanceBudgetTests
{
    #region Methods

    [AvaloniaFact]
    public void Prism_glass_cards_and_hover_sweeps_stay_within_low_power_cpu_raster_budget()
    {
        var prism = new PrismTheme { IsDark = true, Animation = 0, LiquidGlass = true };
        using var scope = TestTheme.Activate(prism, out _);

        var buttons = new Button[6];
        var grid = new UniformGrid { Columns = 3, ColumnSpacing = 12, RowSpacing = 12 };
        for (var i = 0; i < buttons.Length; i++)
        {
            buttons[i] = new Button { Content = $"Action {i + 1}" };
            var card = new Border { Padding = new Thickness(12), Child = buttons[i] };
            CardSurface.SetKind(card, CardKind.Raised);
            grid.Children.Add(card);
        }

        var window = new Window { Width = 900, Height = 540, Content = grid };
        try
        {
            window.Show();
            Pump(window);

            // Warm up Skia filter cache once before measuring
            using (var _ = window.CaptureRenderedFrame()) { }

            var sw = Stopwatch.StartNew();
            const int sweeps = 12;
            for (var i = 0; i < sweeps; i++)
            {
                var target = buttons[i % buttons.Length];
                var pt = target.TranslatePoint(new Point(target.Bounds.Width * 0.5, target.Bounds.Height * 0.5), window)!.Value;
                window.MouseMove(pt);
                Pump(window);
                using var frame = window.CaptureRenderedFrame();
                Assert.NotNull(frame);
            }
            sw.Stop();

            var avgMs = sw.Elapsed.TotalMilliseconds / sweeps;
            // Even on CPU-only Skia software rasterizer (simulating a weak/low-power GPU), 6 simultaneous Liquid Glass cards + hover must average < 45ms/frame.
            Assert.True(avgMs < 45.0, $"Expected CPU-rasterized Prism hover frame < 45ms, actual: {avgMs:0.0}ms");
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

    #endregion Methods
}

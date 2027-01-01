using System;
using System.Diagnostics;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using AngelSix.Themes.Default.Dialogs;
using AngelSix.Themes.Prism;
using AngelSix.Themes.Win98;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Xunit;
using Win98ShowcaseView = AvaloniaThemeLab.Win98Showcase.Views;
using Win98ShowcaseVm = AvaloniaThemeLab.Win98Showcase.ViewModels;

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

    [AvaloniaFact]
    public void Win98_dragging_system_properties_stays_within_smooth_cpu_budget()
    {
        var win98 = new Win98Theme();
        using var scope = TestTheme.Activate(win98, out _);
        Application.Current!.Styles.Add(win98);

        var dialogViews = new DialogViewRegistry()
            .Map<Win98ShowcaseVm.MinesweeperViewModel, Win98ShowcaseView.MinesweeperView>()
            .Map<Win98ShowcaseVm.InternetExplorerViewModel, Win98ShowcaseView.InternetExplorerView>()
            .Map<Win98ShowcaseVm.NotepadViewModel, Win98ShowcaseView.NotepadView>()
            .Map<Win98ShowcaseVm.ExplorerViewModel, Win98ShowcaseView.ExplorerView>()
            .Map<Win98ShowcaseVm.SystemPropertiesViewModel, Win98ShowcaseView.SystemPropertiesView>()
            .Map<Win98ShowcaseVm.RunDialogViewModel, Win98ShowcaseView.RunDialogView>()
            .Map<Win98ShowcaseVm.AlertDialogViewModel, Win98ShowcaseView.AlertDialogView>();

        using var services = new ServiceCollection()
            .AddSingleton(win98)
            .AddSingleton(dialogViews)
            .AddSingleton<IDialogService, DialogService>()
            .AddTransient<Win98ShowcaseVm.MinesweeperViewModel>()
            .AddTransient<Win98ShowcaseVm.InternetExplorerViewModel>()
            .AddTransient<Win98ShowcaseVm.NotepadViewModel>()
            .AddTransient<Win98ShowcaseVm.ExplorerViewModel>()
            .AddTransient<Win98ShowcaseVm.SystemPropertiesViewModel>()
            .AddTransient<Win98ShowcaseVm.RunDialogViewModel>()
            .AddTransient<Win98ShowcaseVm.AlertDialogViewModel>()
            .AddSingleton<Win98ShowcaseVm.MainWindowViewModel>()
            .BuildServiceProvider();

        var vm = services.GetRequiredService<Win98ShowcaseVm.MainWindowViewModel>();
        var window = new Win98ShowcaseView.MainWindow { DataContext = vm, Width = 1240, Height = 780 };
        try
        {
            window.Show();
            vm.EnsureDefaultWorkspaceOpen();
            Pump(window);

            var surface = window.GetVisualDescendants().OfType<DialogSurface>().First();
            var transform = (TranslateTransform)surface.RenderTransform!;

            // Warm up once
            using (var _ = window.CaptureRenderedFrame()) { }

            var sw = Stopwatch.StartNew();
            const int frames = 15;
            for (var i = 0; i < frames; i++)
            {
                transform.X += 6;
                transform.Y += 4;
                Pump(window);
                using var frame = window.CaptureRenderedFrame();
                Assert.NotNull(frame);
            }
            sw.Stop();

            var avgMs = sw.Elapsed.TotalMilliseconds / frames;
            Console.WriteLine($"[PERF] Win98 drag avgMs={avgMs:0.2}ms total={sw.Elapsed.TotalMilliseconds:0.0}ms");
            // Full 1240x780 Win98 desktop with 4 windows dragging System Properties must average < 25ms/frame even on CPU-only Skia.
            Assert.True(avgMs < 25.0, $"Expected Win98 drag frame < 25ms, actual: {avgMs:0.0}ms");
        }
        finally
        {
            window.Close();
            Application.Current!.Styles.Remove(win98);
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

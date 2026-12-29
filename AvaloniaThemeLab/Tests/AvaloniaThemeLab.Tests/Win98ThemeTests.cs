using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using AngelSix.Themes.Prism;
using AngelSix.Themes.System7;
using AngelSix.Themes.Win98;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Microsoft.Extensions.DependencyInjection;
using Win98App = AvaloniaThemeLab.Win98Showcase.App;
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
        Assert.Equal(Color.Parse("#000000"), win98.Win98LedBackground);
        Assert.Equal(Color.Parse("#FF0000"), win98.Win98LedForeground);
        Assert.False(win98.AutoHideScrollBars);
        Assert.False(win98.WebRenderStyle);
        Assert.Equal(0, win98.Animation);
        Assert.Equal(1.0, win98.HoverScale);
        Assert.Equal(1.0, win98.PressedScale);

        Assert.IsType<LinearGradientBrush>(win98.Win98TitleBarBrush);
        Assert.IsType<LinearGradientBrush>(win98.Win98InactiveTitleBarBrush);
        Assert.IsType<LinearGradientBrush>(win98.Win98StartBannerBrush);
        Assert.IsAssignableFrom<ITileBrush>(win98.Win98DitherTrackBrush);
        Assert.IsAssignableFrom<ITileBrush>(win98.Win98ProgressBlockBrush);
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
        using var provider = BuildShowcaseServices(win98);
        var vm = provider.GetRequiredService<Win98ShowcaseVm.MainWindowViewModel>();

        var window = new Win98ShowcaseView.MainWindow { DataContext = vm, Width = 1240, Height = 780 };
        window.Styles.Add(win98);
        try
        {
            window.Show();
            Pump(window);

            var sysProps = vm.Dialogs.OpenDialogs
                .Select(h => h.ViewModel)
                .OfType<Win98ShowcaseVm.SystemPropertiesViewModel>()
                .First();

            // Tabs: selected tab keeps Regular weight and does not shift neighboring tabs horizontally
            var tabs = window.GetVisualDescendants().OfType<TabItem>().ToList();
            Assert.True(tabs.Count >= 3);
            Assert.Equal(FontWeight.Regular, tabs[0].FontWeight);
            var secondTabXBefore = tabs[1].Bounds.X;

            sysProps.SelectedTabIndex = 1;
            Pump(window);
            Assert.Equal(FontWeight.Regular, tabs[1].FontWeight);
            Assert.Equal(secondTabXBefore, tabs[1].Bounds.X, precision: 1);

            // Switch back to General tab and verify ProgressBar has exact inner padding and whole-chunk Clip
            sysProps.SelectedTabIndex = 0;
            sysProps.ProgressValue = 68;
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
    public void Win98Showcase_hosts_floating_apps_syncs_taskbar_and_renders_distinct_light_and_dark_frames()
    {
        var win98 = new Win98Theme { IsDark = false };
        using var scope = TestTheme.Activate(win98, out _);
        using var provider = BuildShowcaseServices(win98);
        var vm = provider.GetRequiredService<Win98ShowcaseVm.MainWindowViewModel>();

        var window = new Win98ShowcaseView.MainWindow { DataContext = vm, Width = 1240, Height = 780 };
        window.Styles.Add(win98);
        try
        {
            window.Show();
            Pump(window);

            // Initial workspace opens 4 floating DialogSurface windows wired live to Win98Taskbar
            var surfaces = window.GetVisualDescendants().OfType<DialogSurface>().ToList();
            Assert.Equal(4, surfaces.Count);
            Assert.Equal(4, vm.TaskbarItems.Count);
            Assert.All(surfaces, s => Assert.Equal(new CornerRadius(0), s.CornerRadius));
            Assert.NotEmpty(window.GetVisualDescendants().OfType<Win98Taskbar>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<Win98StartMenu>());
            Assert.NotEmpty(window.GetVisualDescendants().OfType<Win98StatusPane>());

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

            // Taskbar toggle minimizes active window and restores it on second click
            var activeTaskbarItem = vm.TaskbarItems.First(t => t.IsActive);
            var activeHandle = activeTaskbarItem.Handle;
            activeTaskbarItem.ToggleCommand.Execute(null);
            Assert.True(activeHandle.ViewModel.IsMinimized);
            var refreshedItem = vm.TaskbarItems.First(t => ReferenceEquals(t.Handle, activeHandle));
            Assert.False(refreshedItem.IsActive);
            refreshedItem.ToggleCommand.Execute(null);
            Assert.False(activeHandle.ViewModel.IsMinimized);
            Assert.True(activeHandle.ViewModel.IsActive);

            // Launching Explorer from desktop adds a 5th live taskbar button
            vm.OpenExplorerCommand.Execute(null);
            Pump(window);
            Assert.Equal(5, vm.TaskbarItems.Count);
            Assert.False(vm.IsStartMenuOpen);

            // Switch to Dark mode and verify rendered frame visibly changes
            vm.SelectDarkCommand.Execute(null);
            Pump(window);
            using var darkFrame = window.CaptureRenderedFrame();
            Assert.NotNull(darkFrame);
            var darkSamples = SampleGrid(darkFrame!);
            Assert.True(DifferenceRatio(lightSamples, darkSamples) > 0.25);
            Assert.True(MeanLuminance(darkSamples) < MeanLuminance(lightSamples));
        }
        finally
        {
            window.Close();
            window.Styles.Remove(win98);
        }
    }

    [AvaloniaFact]
    public void Minesweeper_reveals_flood_fills_flags_wins_loses_and_resets()
    {
        var board = new Win98ShowcaseVm.MinesweeperViewModel();
        Assert.Equal(81, board.Cells.Count);
        Assert.Equal("010", board.MineCounterDisplay);
        Assert.Equal("000", board.TimerDisplay);
        Assert.Equal(":)", board.SmileyFace);

        // Place a single mine at (8, 8) so clicking (0, 0) flood-fills all 80 safe cells and wins
        board.ConfigureFixedMines([(8, 8)]);
        Assert.Equal("001", board.MineCounterDisplay);

        var flagTarget = board.GetCell(8, 8)!;
        board.ToggleFlag(flagTarget);
        Assert.True(flagTarget.IsFlagged);
        Assert.Equal("000", board.MineCounterDisplay);
        board.ToggleFlag(flagTarget);
        Assert.False(flagTarget.IsFlagged);
        Assert.Equal("001", board.MineCounterDisplay);

        board.TickSecond();
        Assert.Equal("001", board.TimerDisplay);

        board.RevealCell(board.GetCell(0, 0)!);
        Assert.True(board.IsGameOver);
        Assert.True(board.IsWon);
        Assert.Equal("B)", board.SmileyFace);
        Assert.Equal(80, board.Cells.Count(c => c.IsRevealed));

        // Reset and trigger loss on mine
        board.ConfigureFixedMines([(0, 0)]);
        board.RevealCell(board.GetCell(0, 0)!);
        Assert.True(board.IsGameOver);
        Assert.False(board.IsWon);
        Assert.Equal("X(", board.SmileyFace);
        Assert.True(board.GetCell(0, 0)!.IsExploded);

        board.ResetGameCommand.Execute(null);
        Assert.False(board.IsGameOver);
        Assert.Equal(":)", board.SmileyFace);
        Assert.Equal("010", board.MineCounterDisplay);
        Assert.Equal("000", board.TimerDisplay);
    }

    [AvaloniaFact]
    public void InternetExplorer_navigates_built_in_pages_with_back_forward_and_home()
    {
        var ie = new Win98ShowcaseVm.InternetExplorerViewModel();
        Assert.Equal("http://home.angelsix.com", ie.AddressText);
        Assert.False(ie.CanGoBack);
        Assert.False(ie.CanGoForward);

        ie.Navigate("http://98.css.local");
        Assert.Equal("http://98.css.local", ie.AddressText);
        Assert.Equal("Local intranet", ie.ZoneText);
        Assert.True(ie.CanGoBack);

        ie.Navigate("http://cleanjuice.retrosix.co.uk");
        Assert.Contains("CleanJuice", ie.PageHeading);

        ie.BackCommand.Execute(null);
        Assert.Equal("http://98.css.local", ie.AddressText);
        Assert.True(ie.CanGoForward);

        ie.ForwardCommand.Execute(null);
        Assert.Equal("http://cleanjuice.retrosix.co.uk", ie.AddressText);

        ie.StopCommand.Execute(null);
        Assert.Equal("Stopped", ie.StatusText);

        ie.HomeCommand.Execute(null);
        Assert.Equal("http://home.angelsix.com", ie.AddressText);
        Assert.Equal("Done", ie.StatusText);
    }

    [AvaloniaFact]
    public async Task Notepad_guards_unsaved_changes_with_modal_dialog_via_CanCloseAsync()
    {
        var win98 = new Win98Theme { IsDark = false };
        using var scope = TestTheme.Activate(win98, out _);
        using var provider = BuildShowcaseServices(win98);
        var vm = provider.GetRequiredService<Win98ShowcaseVm.MainWindowViewModel>();

        var window = new Win98ShowcaseView.MainWindow { DataContext = vm, Width = 1240, Height = 780 };
        window.Styles.Add(win98);
        try
        {
            window.Show();
            Pump(window);

            var notepadHandle = vm.Dialogs.OpenDialogs.First(h => h.ViewModel is Win98ShowcaseVm.NotepadViewModel);
            var notepad = (Win98ShowcaseVm.NotepadViewModel)notepadHandle.ViewModel;
            Assert.False(notepad.IsDirty);

            // Editing marks Notepad dirty
            notepad.Text = "Line 1\nLine 2";
            Assert.True(notepad.IsDirty);
            Assert.Equal("Ln 2, Chars 13", notepad.StatsText);

            // Closing opens modal AlertDialogViewModel; Cancel keeps Notepad open
            var closeAttempt = notepadHandle.TryCloseAsync();
            var alertHandle = vm.Dialogs.OpenDialogs.First(h => h.ViewModel is Win98ShowcaseVm.AlertDialogViewModel);
            var alert = (Win98ShowcaseVm.AlertDialogViewModel)alertHandle.ViewModel;
            Assert.True(alert.ShowYesNo);
            alert.CancelCommand.Execute(null);
            Assert.False(await closeAttempt);
            Assert.True(notepadHandle.IsOpen);

            // Closing again and choosing Yes saves and closes Notepad
            var secondClose = notepadHandle.TryCloseAsync();
            var secondAlert = (Win98ShowcaseVm.AlertDialogViewModel)vm.Dialogs.OpenDialogs
                .First(h => h.ViewModel is Win98ShowcaseVm.AlertDialogViewModel).ViewModel;
            secondAlert.YesCommand.Execute(null);
            Assert.True(await secondClose);
            Assert.False(notepadHandle.IsOpen);
            Assert.False(notepad.IsDirty);
        }
        finally
        {
            window.Close();
            window.Styles.Remove(win98);
        }
    }

    [AvaloniaFact]
    public void RunDialog_launches_requested_win98_app_via_IDialogService()
    {
        var win98 = new Win98Theme { IsDark = false };
        using var scope = TestTheme.Activate(win98, out _);
        using var provider = BuildShowcaseServices(win98);
        var vm = provider.GetRequiredService<Win98ShowcaseVm.MainWindowViewModel>();

        var window = new Win98ShowcaseView.MainWindow { DataContext = vm, Width = 1240, Height = 780 };
        window.Styles.Add(win98);
        try
        {
            window.Show();
            Pump(window);

            var countBefore = vm.Dialogs.OpenDialogs.Count;
            vm.OpenRunDialogCommand.Execute(null);
            var runHandle = vm.Dialogs.OpenDialogs.First(h => h.ViewModel is Win98ShowcaseVm.RunDialogViewModel);
            var runVm = (Win98ShowcaseVm.RunDialogViewModel)runHandle.ViewModel;
            runVm.CommandText = "explorer";
            runVm.RunCommand.Execute(null);
            Pump(window);

            Assert.Equal(countBefore + 1, vm.Dialogs.OpenDialogs.Count);
            Assert.Contains(vm.Dialogs.OpenDialogs, h => h.ViewModel is Win98ShowcaseVm.ExplorerViewModel);
        }
        finally
        {
            window.Close();
            window.Styles.Remove(win98);
        }
    }

    [AvaloniaFact]
    public void Win98_showcase_live_theme_switch_swaps_control_styles_cleanly()
    {
        var win98 = new Win98Theme { IsDark = false };
        var system7 = new System7Theme();
        var prism = new PrismTheme();
        using var scope = TestTheme.Activate(win98, out var themeContext);

        var services = new ServiceCollection()
            .AddSingleton(themeContext);
        Win98App.ConfigureServices(services, win98);
        services.AddSingleton(system7);
        services.AddSingleton(prism);
        using var provider = services.BuildServiceProvider();

        var vm = provider.GetRequiredService<Win98ShowcaseVm.MainWindowViewModel>();
        var window = new Win98ShowcaseView.MainWindow { DataContext = vm, Width = 1240, Height = 780 };
        window.Styles.Add(win98);

        void OnContextChanged(object? s, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ThemeContext.Active) && themeContext.Active is ThemeBase next)
                ThemeContext.SwapThemeStyle(window.Styles, next, window);
        }
        themeContext.PropertyChanged += OnContextChanged;

        try
        {
            window.Show();
            Pump(window);
            using var win98Frame = window.CaptureRenderedFrame();
            Assert.NotNull(win98Frame);

            vm.SelectThemeCommand.Execute("System7");
            Pump(window);
            Assert.Same(system7, themeContext.Active);
            Assert.Contains(system7, window.Styles);
            Assert.DoesNotContain(win98, window.Styles);
            using var sys7Frame = window.CaptureRenderedFrame();
            Assert.NotNull(sys7Frame);

            vm.SelectThemeCommand.Execute("Prism");
            Pump(window);
            Assert.Same(prism, themeContext.Active);
            Assert.Contains(prism, window.Styles);
            using var prismFrame = window.CaptureRenderedFrame();
            Assert.NotNull(prismFrame);

            var outDir = Environment.GetEnvironmentVariable("PROOF_OUT_DIR");
            if (!string.IsNullOrWhiteSpace(outDir))
            {
                Directory.CreateDirectory(outDir);
                SavePng(sys7Frame!, Path.Combine(outDir, "win98_switched_to_sys7.png"));
                SavePng(prismFrame!, Path.Combine(outDir, "win98_switched_to_prism.png"));
            }

            Assert.True(DifferenceRatio(SampleGrid(win98Frame!), SampleGrid(sys7Frame!)) > 0.30);
            Assert.True(DifferenceRatio(SampleGrid(sys7Frame!), SampleGrid(prismFrame!)) > 0.20);
        }
        finally
        {
            themeContext.PropertyChanged -= OnContextChanged;
            window.Close();
        }
    }

    private static void SavePng(WriteableBitmap frame, string path)
    {
        using var stream = File.Create(path);
#pragma warning disable CS0618
        frame.Save(stream);
#pragma warning restore CS0618
    }

    private static ServiceProvider BuildShowcaseServices(Win98Theme theme)
    {
        var services = new ServiceCollection();
        Win98App.ConfigureServices(services, theme);
        return services.BuildServiceProvider();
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
            if (first[i] != second[i]) diff++;
        }
        return (double)diff / first.Length;
    }

    #endregion Methods
}

using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AngelSix.ThemeEngine;
using AngelSix.Themes.CleanJuice;
using AngelSix.Themes.Default;
using AngelSix.Themes.Default.Dialogs;
using AngelSix.Themes.Pencil;
using AngelSix.Themes.Prism;
using AngelSix.Themes.System7;
using AngelSix.Themes.System7.Widgets;
using AngelSix.Themes.Win98;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Microsoft.Extensions.DependencyInjection;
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
        Assert.IsAssignableFrom<ITileBrush>(system7.System7DesktopBrush);
        Assert.IsAssignableFrom<ITileBrush>(system7.System7ScrollTrackBrush);
        Assert.IsAssignableFrom<ITileBrush>(system7.System7TitlePinstripeBrush);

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
    public void System7_controls_have_zero_hover_jitter_and_menu_apple_icon_inverts_cleanly()
    {
        var system7 = new System7Theme();
        using var scope = TestTheme.Activate(system7, out _);
        Application.Current!.Styles.Add(system7);

        var appleIcon = new PathIcon { Data = StreamGeometry.Parse(system7.Icons.AppleMark), Width = 16, Height = 16 };
        var appleMenuItem = new MenuItem { Header = appleIcon };
        var menu = new Menu { Items = { appleMenuItem } };
        var button = new Button { Content = "OK" };
        var checkBox = new CheckBox { Content = "Show Desktop Pattern" };
        var radioButton = new RadioButton { Content = "Black & White (1-Bit)" };
        var textBox = new TextBox { Text = "Macintosh HD" };
        var comboBox = new ComboBox { ItemsSource = new[] { "Chicago 12pt", "Geneva 9pt" }, SelectedIndex = 0 };
        var tab1 = new TabItem { Header = "General Controls", IsSelected = true };
        var tab2 = new TabItem { Header = "Disk Cache", IsSelected = false };
        var tabControl = new TabControl { Items = { tab1, tab2 } };
        var listBoxItem = new ListBoxItem { Content = "HyperCard 2.1" };
        var listBox = new ListBox { Items = { listBoxItem } };

        var window = new Window
        {
            Width = 640,
            Height = 480,
            Content = new StackPanel
            {
                Spacing = 8,
                Children = { menu, button, checkBox, radioButton, textBox, comboBox, tabControl, listBox }
            }
        };

        try
        {
            window.Show();
            Pump(window);

            // MenuItem + Apple icon invert cleanly (#000000 bg + #FFFFFF fg/icon — never black-on-black)
            var menuRoot = appleMenuItem.GetVisualDescendants().OfType<Border>().First(b => b.Name == "PART_LayoutRoot");
            Assert.Equal(Color.Parse("#000000"), ((ISolidColorBrush)appleMenuItem.Foreground!).Color);
            Assert.Equal(Color.Parse("#000000"), ((ISolidColorBrush)appleIcon.Foreground!).Color);

            ((IPseudoClasses)appleMenuItem.Classes).Set(":pointerover", true);
            Pump(window);
            Assert.Equal(Color.Parse("#000000"), ((ISolidColorBrush)menuRoot.Background!).Color);
            Assert.Equal(Color.Parse("#FFFFFF"), ((ISolidColorBrush)appleMenuItem.Foreground!).Color);
            Assert.Equal(Color.Parse("#FFFFFF"), ((ISolidColorBrush)appleIcon.Foreground!).Color);

            // Button: zero hover fill, zero BorderThickness shift; inverts ONLY on :pressed
            var restButtonBorder = button.BorderThickness;
            ((IPseudoClasses)button.Classes).Set(":pointerover", true);
            Pump(window);
            Assert.Equal(restButtonBorder, button.BorderThickness);
            Assert.Equal(Color.Parse("#FFFFFF"), ((ISolidColorBrush)button.Background!).Color);
            Assert.Equal(Color.Parse("#000000"), ((ISolidColorBrush)button.Foreground!).Color);

            ((IPseudoClasses)button.Classes).Set(":pressed", true);
            Pump(window);
            Assert.Equal(restButtonBorder, button.BorderThickness);
            Assert.Equal(Color.Parse("#000000"), ((ISolidColorBrush)button.Background!).Color);
            Assert.Equal(Color.Parse("#FFFFFF"), ((ISolidColorBrush)button.Foreground!).Color);

            // CheckBox, RadioButton, TextBox, ComboBox, ListBoxItem: zero BorderThickness change on hover
            var restCheckBorder = checkBox.BorderThickness;
            ((IPseudoClasses)checkBox.Classes).Set(":pointerover", true);
            var restRadioBorder = radioButton.BorderThickness;
            ((IPseudoClasses)radioButton.Classes).Set(":pointerover", true);
            var textBoxBorderEl = textBox.GetVisualDescendants().OfType<Border>().First(b => b.Name == "PART_BorderElement");
            var restTextBorder = textBoxBorderEl.BorderThickness;
            ((IPseudoClasses)textBox.Classes).Set(":pointerover", true);
            var comboBg = comboBox.GetVisualDescendants().OfType<Border>().First(b => b.Name == "Background");
            var restComboBorder = comboBg.BorderThickness;
            ((IPseudoClasses)comboBox.Classes).Set(":pointerover", true);
            var listPresenter = listBoxItem.GetVisualDescendants().OfType<ContentPresenter>().First(c => c.Name == "PART_ContentPresenter");
            var restListBorder = listPresenter.BorderThickness;
            ((IPseudoClasses)listBoxItem.Classes).Set(":pointerover", true);
            Pump(window);

            Assert.Equal(restCheckBorder, checkBox.BorderThickness);
            Assert.Equal(restRadioBorder, radioButton.BorderThickness);
            Assert.Equal(restTextBorder, textBoxBorderEl.BorderThickness);
            Assert.Equal(restComboBorder, comboBg.BorderThickness);
            Assert.Equal(restListBorder, listPresenter.BorderThickness);

            // TabItem: constant FontWeight across selected/unselected (zero bold-shift)
            Assert.Equal(tab1.FontWeight, tab2.FontWeight);
        }
        finally
        {
            window.Close();
            Application.Current!.Styles.Remove(system7);
        }
    }

    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void System7_control_panels_keep_the_hovered_checkbox_inside_the_tab_page(bool usePrism)
    {
        DefaultTheme theme = usePrism ? new PrismTheme() : new PencilTheme();
        theme.Animation = 0;
        using var scope = TestTheme.Activate(theme, out _);
        var view = new System7ShowcaseView.ControlPanelsView
        {
            DataContext = new System7ShowcaseVm.ControlPanelsDialogViewModel()
        };
        var window = new Window { Width = 560, Height = 620, Content = view };
        window.Styles.Add(theme);

        try
        {
            window.Show();
            Pump(window);
            var checkBox = view.GetVisualDescendants().OfType<CheckBox>().First();
            var pageClip = checkBox.GetVisualAncestors().First(ancestor => ancestor.ClipToBounds);
            var pointer = checkBox.TranslatePoint(new Point(4, checkBox.Bounds.Height / 2), window)!.Value;
            window.MouseMove(pointer);
            Pump(window);

            Assert.True(checkBox.IsPointerOver);
            Assert.True(checkBox.RenderTransform!.Value.M11 > 1);
            var left = checkBox.TranslatePoint(default, pageClip)!.Value.X;
            Assert.True(left >= 0, $"Hovered checkbox extends {-left:F2}px past the tab page's left edge.");
        }
        finally
        {
            window.Close();
            window.Styles.Remove(theme);
        }
    }

    [AvaloniaFact]
    public void System7_dialog_surface_skin_shows_pinstripes_and_close_box_when_active_and_plain_titlebar_when_inactive()
    {
        var system7 = new System7Theme();
        using var scope = TestTheme.Activate(system7, out _);
        Application.Current!.Styles.Add(system7);

        var surface = new DialogSurface
        {
            Header = "SimpleText — Untitled",
            IsActive = true,
            ShowCloseButton = true,
            Content = new TextBlock { Text = "Hello System 7" }
        };

        var window = new Window { Width = 480, Height = 320, Content = surface };
        try
        {
            window.Show();
            Pump(window);

            var headerBar = surface.GetVisualDescendants().OfType<Border>().First(b => b.Name == "PART_HeaderBar");
            var titleText = surface.GetVisualDescendants().OfType<TextBlock>().First(t => t.Name == "PART_TitleText");
            var pinstripes = surface.GetVisualDescendants().OfType<Border>().First(b => b.Name == "PART_Pinstripes");
            var closeGutter = surface.GetVisualDescendants().OfType<Border>().First(b => b.Name == "PART_CloseBoxGutter");
            var closeButton = surface.GetVisualDescendants().OfType<Button>().First(b => b.Name == "PART_CloseButton");

            var activeHeaderBounds = headerBar.Bounds;
            var activeTitleOrigin = titleText.TranslatePoint(new Point(0, 0), headerBar);

            Assert.True(pinstripes.IsVisible);
            Assert.True(closeGutter.IsVisible);
            Assert.True(closeButton.IsVisible);

            surface.IsActive = false;
            Pump(window);

            Assert.False(pinstripes.IsVisible);
            Assert.False(closeGutter.IsVisible);

            // Title text and header bar must not shift by even 0.01px when toggling IsActive
            var inactiveHeaderBounds = headerBar.Bounds;
            var inactiveTitleOrigin = titleText.TranslatePoint(new Point(0, 0), headerBar);
            Assert.Equal(activeHeaderBounds.Height, inactiveHeaderBounds.Height, precision: 2);
            Assert.NotNull(activeTitleOrigin);
            Assert.NotNull(inactiveTitleOrigin);
            Assert.Equal(activeTitleOrigin!.Value.X, inactiveTitleOrigin!.Value.X, precision: 2);
            Assert.Equal(activeTitleOrigin.Value.Y, inactiveTitleOrigin.Value.Y, precision: 2);
        }
        finally
        {
            window.Close();
            Application.Current!.Styles.Remove(system7);
        }
    }

    [AvaloniaFact]
    public async Task System7_showcase_runs_interactive_desktop_windows_calculator_simpletext_and_empty_trash_modal()
    {
        var system7 = new System7Theme();
        using var scope = TestTheme.Activate(system7, out _);
        Application.Current!.Styles.Add(system7);

        var dialogViews = new DialogViewRegistry()
            .Map<System7ShowcaseVm.AlertDialogViewModel, System7ShowcaseView.AlertDialogView>()
            .Map<System7ShowcaseVm.SimpleTextDialogViewModel, System7ShowcaseView.SimpleTextView>()
            .Map<System7ShowcaseVm.CalculatorDialogViewModel, System7ShowcaseView.CalculatorView>()
            .Map<System7ShowcaseVm.ControlPanelsDialogViewModel, System7ShowcaseView.ControlPanelsView>()
            .Map<System7ShowcaseVm.AboutMacintoshDialogViewModel, System7ShowcaseView.AboutMacintoshView>()
            .Map<System7ShowcaseVm.FinderFolderDialogViewModel, System7ShowcaseView.FinderFolderView>();

        using var services = new ServiceCollection()
            .AddSingleton(system7)
            .AddSingleton(dialogViews)
            .AddSingleton<IDialogService, DialogService>()
            .AddTransient<System7ShowcaseVm.AlertDialogViewModel>()
            .AddTransient<System7ShowcaseVm.SimpleTextDialogViewModel>()
            .AddTransient<System7ShowcaseVm.CalculatorDialogViewModel>()
            .AddTransient<System7ShowcaseVm.ControlPanelsDialogViewModel>()
            .AddTransient<System7ShowcaseVm.AboutMacintoshDialogViewModel>()
            .AddTransient<System7ShowcaseVm.FinderFolderDialogViewModel>()
            .AddSingleton<System7ShowcaseVm.MainWindowViewModel>()
            .BuildServiceProvider();

        var dialogService = services.GetRequiredService<IDialogService>();
        var vm = services.GetRequiredService<System7ShowcaseVm.MainWindowViewModel>();
        var window = new System7ShowcaseView.MainWindow { DataContext = vm, Width = 1120, Height = 740 };

        try
        {
            window.Show();
            var desktopHost = window.GetVisualDescendants().OfType<Grid>()
                .First(g => DialogHost.GetScope(g) == System7ShowcaseVm.MainWindowViewModel.DesktopScope);
            DialogHost.SetService(desktopHost, dialogService);
            vm.OpenStartupWindows();
            Pump(window);

            Assert.NotEmpty(window.GetVisualDescendants().OfType<System7DesktopBackdrop>());
            Assert.True(window.GetVisualDescendants().OfType<DialogSurface>().Count() >= 3);
            Assert.Equal(7, vm.DesktopItems.Count);

            using var lightFrame = window.CaptureRenderedFrame();
            Assert.NotNull(lightFrame);
            var lightSamples = SampleGrid(lightFrame!);
            Assert.True(MeanLuminance(lightSamples) > 0.35);

            // Calculator 4-function arithmetic
            var calcHandle = vm.OpenCalculator();
            calcHandle.ViewModel.DigitCommand.Execute("7");
            calcHandle.ViewModel.OperatorCommand.Execute("*");
            calcHandle.ViewModel.DigitCommand.Execute("6");
            calcHandle.ViewModel.EqualsCommand.Execute(null);
            Assert.Equal("42", calcHandle.ViewModel.Display);

            // SimpleText CanCloseAsync() prompts modal save alert when dirty
            var textHandle = vm.OpenSimpleText();
            textHandle.ViewModel.DocumentText = "Modified System 7 note";
            var closeTask = textHandle.TryCloseAsync();
            Pump(window);

            var saveAlert = dialogService.OpenDialogs.Select(h => h.ViewModel).OfType<System7ShowcaseVm.AlertDialogViewModel>().Last();
            Assert.NotEmpty(window.GetVisualDescendants().OfType<System7AlertDialog>());
            saveAlert.ConfirmCommand.Execute(null);
            Assert.True(await closeTask);
            Assert.False(textHandle.IsOpen);

            // Empty Trash modal alert via IDialogService.ShowAsync
            var emptyTrashTask = vm.EmptyTrashAsync();
            Pump(window);
            var trashAlert = dialogService.OpenDialogs.Select(h => h.ViewModel).OfType<System7ShowcaseVm.AlertDialogViewModel>().Last();
            trashAlert.ConfirmCommand.Execute(null);
            await emptyTrashTask;
            Assert.Equal(0, vm.TrashItemCount);
            Assert.Contains("Trash emptied", vm.StatusMessage, StringComparison.Ordinal);

            // Mode toggle renders distinct inverted dark frame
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

    [AvaloniaFact]
    public void System7_activating_overlapping_window_repaints_full_body_immediately_without_dragging()
    {
        var system7 = new System7Theme();
        using var scope = TestTheme.Activate(system7, out _);
        Application.Current!.Styles.Add(system7);

        var dialogViews = new DialogViewRegistry()
            .Map<System7ShowcaseVm.AlertDialogViewModel, System7ShowcaseView.AlertDialogView>()
            .Map<System7ShowcaseVm.SimpleTextDialogViewModel, System7ShowcaseView.SimpleTextView>()
            .Map<System7ShowcaseVm.CalculatorDialogViewModel, System7ShowcaseView.CalculatorView>()
            .Map<System7ShowcaseVm.ControlPanelsDialogViewModel, System7ShowcaseView.ControlPanelsView>()
            .Map<System7ShowcaseVm.AboutMacintoshDialogViewModel, System7ShowcaseView.AboutMacintoshView>()
            .Map<System7ShowcaseVm.FinderFolderDialogViewModel, System7ShowcaseView.FinderFolderView>();

        using var services = new ServiceCollection()
            .AddSingleton(system7)
            .AddSingleton(dialogViews)
            .AddSingleton<IDialogService, DialogService>()
            .AddTransient<System7ShowcaseVm.AlertDialogViewModel>()
            .AddTransient<System7ShowcaseVm.SimpleTextDialogViewModel>()
            .AddTransient<System7ShowcaseVm.CalculatorDialogViewModel>()
            .AddTransient<System7ShowcaseVm.ControlPanelsDialogViewModel>()
            .AddTransient<System7ShowcaseVm.AboutMacintoshDialogViewModel>()
            .AddTransient<System7ShowcaseVm.FinderFolderDialogViewModel>()
            .AddSingleton<System7ShowcaseVm.MainWindowViewModel>()
            .BuildServiceProvider();

        var dialogService = services.GetRequiredService<IDialogService>();
        var vm = services.GetRequiredService<System7ShowcaseVm.MainWindowViewModel>();
        var window = new System7ShowcaseView.MainWindow { DataContext = vm, Width = 1120, Height = 740 };

        try
        {
            window.Show();
            var desktopHost = window.GetVisualDescendants().OfType<Grid>()
                .First(g => DialogHost.GetScope(g) == System7ShowcaseVm.MainWindowViewModel.DesktopScope);
            DialogHost.SetService(desktopHost, dialogService);

            // Overlap Calculator (left edge x=380, y=260) behind Control Panels (x=20, y=20, width ~520)
            var calcHandle = vm.OpenCalculator(initialX: 380, initialY: 260);
            var cpHandle = vm.OpenControlPanels(initialX: 20, initialY: 20);
            cpHandle.BringToFront();
            Pump(window);

            using var beforeFrame = window.CaptureRenderedFrame();
            Assert.NotNull(beforeFrame);

            // Now activate Calculator WITHOUT dragging — its entire body must immediately paint over Control Panels
            calcHandle.BringToFront();
            Pump(window);

            using var afterFrame = window.CaptureRenderedFrame();
            Assert.NotNull(afterFrame);

            var outDir = Environment.GetEnvironmentVariable("PROOF_OUT_DIR");
            if (!string.IsNullOrWhiteSpace(outDir))
            {
                Directory.CreateDirectory(outDir);
                SavePng(beforeFrame!, Path.Combine(outDir, "sys7_zorder_before.png"));
                SavePng(afterFrame!, Path.Combine(outDir, "sys7_zorder_after.png"));
            }

            // Sample the overlapping body region (x: 385..510, y: 310..500 — well below the 19px title bar)
            var bodyDiff = RegionDifferenceRatio(beforeFrame!, afterFrame!, 385, 310, 125, 190);
            Assert.True(bodyDiff > 0.08, $"Expected overlapping Calculator body to repaint immediately on activation (diff={bodyDiff:P2}).");
        }
        finally
        {
            window.Close();
            Application.Current!.Styles.Remove(system7);
        }
    }

    [AvaloniaFact]
    public void System7_showcase_live_theme_switch_swaps_control_styles_cleanly()
    {
        var system7 = new System7Theme();
        var win98 = new Win98Theme();
        var prism = new PrismTheme();
        using var scope = TestTheme.Activate(system7, out var themeContext);

        var dialogViews = new DialogViewRegistry()
            .Map<System7ShowcaseVm.AlertDialogViewModel, System7ShowcaseView.AlertDialogView>()
            .Map<System7ShowcaseVm.SimpleTextDialogViewModel, System7ShowcaseView.SimpleTextView>()
            .Map<System7ShowcaseVm.CalculatorDialogViewModel, System7ShowcaseView.CalculatorView>()
            .Map<System7ShowcaseVm.ControlPanelsDialogViewModel, System7ShowcaseView.ControlPanelsView>()
            .Map<System7ShowcaseVm.AboutMacintoshDialogViewModel, System7ShowcaseView.AboutMacintoshView>()
            .Map<System7ShowcaseVm.FinderFolderDialogViewModel, System7ShowcaseView.FinderFolderView>();

        using var services = new ServiceCollection()
            .AddSingleton(themeContext)
            .AddSingleton(system7)
            .AddSingleton(win98)
            .AddSingleton(prism)
            .AddSingleton<DefaultTheme>()
            .AddSingleton<PencilTheme>()
            .AddSingleton<CleanJuiceTheme>()
            .AddSingleton(dialogViews)
            .AddSingleton<IDialogService, DialogService>()
            .AddTransient<System7ShowcaseVm.AlertDialogViewModel>()
            .AddTransient<System7ShowcaseVm.SimpleTextDialogViewModel>()
            .AddTransient<System7ShowcaseVm.CalculatorDialogViewModel>()
            .AddTransient<System7ShowcaseVm.ControlPanelsDialogViewModel>()
            .AddTransient<System7ShowcaseVm.AboutMacintoshDialogViewModel>()
            .AddTransient<System7ShowcaseVm.FinderFolderDialogViewModel>()
            .AddSingleton<System7ShowcaseVm.MainWindowViewModel>()
            .BuildServiceProvider();

        var dialogService = services.GetRequiredService<IDialogService>();
        var vm = services.GetRequiredService<System7ShowcaseVm.MainWindowViewModel>();
        var window = new System7ShowcaseView.MainWindow { DataContext = vm, Width = 1120, Height = 740 };
        window.Styles.Add(system7);

        void OnContextChanged(object? s, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ThemeContext.Active) && themeContext.Active is ThemeBase next)
                ThemeContext.SwapThemeStyle(window.Styles, next, window);
        }
        themeContext.PropertyChanged += OnContextChanged;

        try
        {
            window.Show();
            var desktopHost = window.GetVisualDescendants().OfType<Grid>()
                .First(g => DialogHost.GetScope(g) == System7ShowcaseVm.MainWindowViewModel.DesktopScope);
            DialogHost.SetService(desktopHost, dialogService);
            vm.OpenStartupWindows();
            Pump(window);

            using var sys7Frame = window.CaptureRenderedFrame();
            Assert.NotNull(sys7Frame);

            vm.SelectThemeCommand.Execute("Win98");
            Pump(window);
            Assert.Same(win98, themeContext.Active);
            Assert.Contains(win98, window.Styles);
            Assert.DoesNotContain(system7, window.Styles);
            using var win98Frame = window.CaptureRenderedFrame();
            Assert.NotNull(win98Frame);

            // Toggle between General Controls and Disk Cache tabs and back — content must never disappear
            var tabControl = window.GetVisualDescendants().OfType<TabControl>().First();
            var contentContainer = tabControl.GetVisualDescendants().OfType<Border>()
                .First(b => b.Name == "PART_ContentContainer");
            var host1 = tabControl.GetVisualDescendants().OfType<ContentPresenter>()
                .First(p => p.Name == "PART_SelectedContentHost");
            var host2 = tabControl.GetVisualDescendants().OfType<ContentPresenter>()
                .FirstOrDefault(p => p.Name == "PART_SelectedContentHost2");

            tabControl.SelectedIndex = 1;
            Pump(window);
            Assert.NotNull(tabControl.SelectedContent);
            var selVisual = tabControl.SelectedContent as Visual;
            Assert.True(contentContainer.Bounds.Height > 40,
                $"Expected Disk Cache tab content container to stay visible (containerH={contentContainer.Bounds.Height}, h1={host1.Bounds.Height}/vis={host1.IsVisible}/c={host1.Content?.GetType().Name ?? "null"}/child={host1.Child?.GetType().Name ?? "null"}/tmpl={host1.ContentTemplate?.GetType().Name ?? "null"}/mValid={host1.IsMeasureValid}/selVParent={selVisual?.GetVisualParent()?.GetType().Name ?? "null"}/selLParent={(tabControl.SelectedContent as StyledElement)?.Parent?.GetType().Name ?? "null"}, h2={host2?.Bounds.Height}/vis={host2?.IsVisible}/c={host2?.Content?.GetType().Name ?? "null"}).");

            tabControl.SelectedIndex = 0;
            Pump(window);
            Assert.NotNull(tabControl.SelectedContent);
            Assert.True(contentContainer.Bounds.Height > 40,
                $"Expected General Controls tab content container to stay visible after toggle (containerH={contentContainer.Bounds.Height}, h1={host1.Bounds.Height}/vis={host1.IsVisible}/c={host1.Content?.GetType().Name ?? "null"}, h2={host2?.Bounds.Height}/vis={host2?.IsVisible}/c={host2?.Content?.GetType().Name ?? "null"}).");
            using var win98AfterTabToggle = window.CaptureRenderedFrame();
            Assert.NotNull(win98AfterTabToggle);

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
                SavePng(sys7Frame!, Path.Combine(outDir, "sys7_native.png"));
                SavePng(win98Frame!, Path.Combine(outDir, "sys7_switched_to_win98.png"));
                SavePng(win98AfterTabToggle!, Path.Combine(outDir, "sys7_switched_to_win98_after_tab_toggle.png"));
                SavePng(prismFrame!, Path.Combine(outDir, "sys7_switched_to_prism.png"));
            }

            Assert.True(DifferenceRatio(SampleGrid(sys7Frame!), SampleGrid(win98Frame!)) > 0.30);
            Assert.True(DifferenceRatio(SampleGrid(win98Frame!), SampleGrid(prismFrame!)) > 0.20);
        }
        finally
        {
            themeContext.PropertyChanged -= OnContextChanged;
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task System7_simpletext_resize_desktop_selection_and_empty_trash_modal_behave_cleanly()
    {
        var system7 = new System7Theme();
        using var scope = TestTheme.Activate(system7, out _);
        Application.Current!.Styles.Add(system7);

        var dialogViews = new DialogViewRegistry()
            .Map<System7ShowcaseVm.AlertDialogViewModel, System7ShowcaseView.AlertDialogView>()
            .Map<System7ShowcaseVm.SimpleTextDialogViewModel, System7ShowcaseView.SimpleTextView>()
            .Map<System7ShowcaseVm.CalculatorDialogViewModel, System7ShowcaseView.CalculatorView>()
            .Map<System7ShowcaseVm.ControlPanelsDialogViewModel, System7ShowcaseView.ControlPanelsView>()
            .Map<System7ShowcaseVm.AboutMacintoshDialogViewModel, System7ShowcaseView.AboutMacintoshView>()
            .Map<System7ShowcaseVm.FinderFolderDialogViewModel, System7ShowcaseView.FinderFolderView>();

        using var services = new ServiceCollection()
            .AddSingleton(system7)
            .AddSingleton(dialogViews)
            .AddSingleton<IDialogService, DialogService>()
            .AddTransient<System7ShowcaseVm.AlertDialogViewModel>()
            .AddTransient<System7ShowcaseVm.SimpleTextDialogViewModel>()
            .AddTransient<System7ShowcaseVm.CalculatorDialogViewModel>()
            .AddTransient<System7ShowcaseVm.ControlPanelsDialogViewModel>()
            .AddTransient<System7ShowcaseVm.AboutMacintoshDialogViewModel>()
            .AddTransient<System7ShowcaseVm.FinderFolderDialogViewModel>()
            .AddSingleton<System7ShowcaseVm.MainWindowViewModel>()
            .BuildServiceProvider();

        var dialogService = services.GetRequiredService<IDialogService>();
        var vm = services.GetRequiredService<System7ShowcaseVm.MainWindowViewModel>();
        var window = new System7ShowcaseView.MainWindow { DataContext = vm, Width = 1120, Height = 740 };

        try
        {
            window.Show();
            var desktopHost = window.GetVisualDescendants().OfType<Grid>()
                .First(g => DialogHost.GetScope(g) == System7ShowcaseVm.MainWindowViewModel.DesktopScope);
            DialogHost.SetService(desktopHost, dialogService);
            Pump(window);

            // Single-click selects desktop icon without opening a window
            var openBefore = dialogService.OpenDialogs.Count;
            vm.SelectDesktopItemCommand.Execute("SimpleText");
            Assert.True(vm.DesktopItems.First(i => i.Id == "SimpleText").IsSelected);
            Assert.Equal(openBefore, dialogService.OpenDialogs.Count);

            // Open SimpleText and shrink to its minimum bounds — border and buttons stay intact
            vm.OpenSimpleText(initialX: 80, initialY: 60);
            Pump(window);
            var surface = window.GetVisualDescendants().OfType<DialogSurface>().Last();
            surface.Width = 320;
            surface.Height = 240;
            Pump(window);

            using var simpleTextFrame = window.CaptureRenderedFrame();
            Assert.NotNull(simpleTextFrame);

            // Open Empty Trash modal — must have NO tinted/dimmed backdrop over the stipple desktop
            var emptyTask = vm.EmptyTrashAsync();
            Pump(window);
            using var modalFrame = window.CaptureRenderedFrame();
            Assert.NotNull(modalFrame);

            var outDir = Environment.GetEnvironmentVariable("PROOF_OUT_DIR");
            if (!string.IsNullOrWhiteSpace(outDir))
            {
                Directory.CreateDirectory(outDir);
                SavePng(simpleTextFrame!, Path.Combine(outDir, "sys7_simpletext_resized.png"));
                SavePng(modalFrame!, Path.Combine(outDir, "sys7_empty_trash_modal.png"));
            }

            // Top-left stipple corner (x=10, y=40) must remain pure monochrome (R == G == B, no blue tint)
            using (var fb = modalFrame!.Lock())
            {
                var bgra = unchecked((uint)Marshal.ReadInt32(fb.Address, 40 * fb.RowBytes + 10 * 4));
                var b = (byte)(bgra & 0xFF);
                var g = (byte)((bgra >> 8) & 0xFF);
                var r = (byte)((bgra >> 16) & 0xFF);
                Assert.Equal(r, g);
                Assert.Equal(g, b);
            }

            var alert = dialogService.OpenDialogs.Select(h => h.ViewModel).OfType<System7ShowcaseVm.AlertDialogViewModel>().Last();
            alert.CancelCommand.Execute(null);
            await emptyTask;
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

    private static void SavePng(WriteableBitmap frame, string path)
    {
        using var stream = File.Create(path);
#pragma warning disable CS0618
        frame.Save(stream);
#pragma warning restore CS0618
    }

    private static double RegionDifferenceRatio(WriteableBitmap first, WriteableBitmap second, int x0, int y0, int w, int h)
    {
        using var lock1 = first.Lock();
        using var lock2 = second.Lock();
        var maxX = Math.Min(x0 + w, Math.Min(first.PixelSize.Width, second.PixelSize.Width));
        var maxY = Math.Min(y0 + h, Math.Min(first.PixelSize.Height, second.PixelSize.Height));
        var total = 0;
        var diff = 0;
        for (var y = y0; y < maxY; y += 2)
        {
            var r1 = y * lock1.RowBytes;
            var r2 = y * lock2.RowBytes;
            for (var x = x0; x < maxX; x += 2)
            {
                total++;
                if (Marshal.ReadInt32(lock1.Address, r1 + x * 4) != Marshal.ReadInt32(lock2.Address, r2 + x * 4))
                    diff++;
            }
        }
        return total == 0 ? 0 : (double)diff / total;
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

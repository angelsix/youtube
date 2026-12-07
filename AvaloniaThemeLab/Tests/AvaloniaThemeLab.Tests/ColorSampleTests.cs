using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Reactive;
using AngelSix.Themes.Default;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaThemeLab.ThemePlayground.ViewModels;
using AvaloniaThemeLab.ThemePlayground.Views;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AvaloniaThemeLab.Tests;

/// <summary>The color entries' samples share one color per pane, seeded from the selected accent, so the controls follow each other.</summary>
public sealed class ColorSampleTests
{
    private static readonly string[] colorEntries = ["ColorPicker", "ColorPreviewer", "ColorSlider", "ColorSpectrum", "ColorView"];

    public static TheoryData<string> Entries() => [.. colorEntries];

    [AvaloniaTheory]
    [MemberData(nameof(Entries))]
    public void Every_sample_starts_at_the_selected_accent(string entry)
    {
        var (theme, lab) = Lab();
        var accent = lab.SelectedAccent;
        lab.SelectedAccent = MainWindowViewModel.Hue(AccentKind.Warning);
        var window = Show(lab, entry);
        try
        {
            var light = Samples(window, dark: false);
            Assert.NotEmpty(light);
            Assert.All(light, sample => Assert.Equal(theme.AccentWarning, ColorOf(sample)));

            // The dark pane seeds from its own palette's Warning, the same for every sample in it
            var dark = Samples(window, dark: true);
            Assert.NotEmpty(dark);
            Assert.Single(dark.Select(ColorOf).Distinct());
        }
        finally
        {
            lab.SelectedAccent = accent;
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Dragging_the_saturation_strip_moves_every_slider_and_keeps_the_hue()
    {
        var (_, lab) = Lab();
        var window = Show(lab, "ColorSlider");
        try
        {
            var samples = Samples(window, dark: false);
            var hueBefore = HsvOf(samples[0]).H;
            var saturation = samples.OfType<ColorSlider>().First(slider => slider.ColorComponent == ColorComponent.Component2 && slider.IsEnabled);
            Drag(window, saturation, from: 0.9, to: 0);

            Assert.Equal(0, HsvOf(saturation).S, 2);
            Assert.All(samples, sample => Assert.Equal(HsvOf(saturation), HsvOf(sample)));
            Assert.Equal(hueBefore, HsvOf(saturation).H, 2);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Dragging_the_spectrum_moves_every_spectrum()
    {
        AssertDragLinks("ColorSpectrum", samples => samples.OfType<ColorSpectrum>().First(spectrum => spectrum.IsEnabled));
    }

    [AvaloniaFact]
    public void Dragging_an_editor_moves_every_editor()
    {
        AssertDragLinks("ColorView", samples => samples.OfType<ColorView>().First(view => view.IsEnabled)
            .GetVisualDescendants().OfType<ColorSpectrum>().First());
    }

    [AvaloniaFact]
    public void Picking_a_shade_moves_every_previewer()
    {
        var (_, lab) = Lab();
        var window = Show(lab, "ColorPreviewer");
        try
        {
            var samples = Samples(window, dark: false);
            var seed = HsvOf(samples[0]);
            var shade = samples.OfType<ColorPreviewer>().First(previewer => previewer.IsEnabled)
                .GetVisualDescendants().OfType<Border>().First(border => border.Name == "PART_AccentIncrement1Border");
            Click(window, shade);

            Assert.NotEqual(seed, HsvOf(samples[0]));
            Assert.All(samples, sample => Assert.Equal(HsvOf(samples[0]), HsvOf(sample)));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Picking_another_accent_replaces_a_dragged_color()
    {
        var (theme, lab) = Lab();
        var accent = lab.SelectedAccent;
        var window = Show(lab, "ColorSlider");
        try
        {
            var samples = Samples(window, dark: false);
            Drag(window, samples.OfType<ColorSlider>().First(slider => slider.ColorComponent == ColorComponent.Component1 && slider.IsEnabled), from: 0.2, to: 0.7);
            lab.SelectedAccent = MainWindowViewModel.Hue(AccentKind.Success);
            Dispatcher.UIThread.RunJobs();

            Assert.All(samples, sample => Assert.Equal(theme.AccentSuccess, ColorOf(sample)));
        }
        finally
        {
            lab.SelectedAccent = accent;
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Dragging_a_sample_leaves_the_theme_untouched()
    {
        var (theme, lab) = Lab();
        var seeds = Seeds(theme);
        var window = Show(lab, "ColorSlider");
        try
        {
            var saturation = Samples(window, dark: false).OfType<ColorSlider>()
                .First(slider => slider.ColorComponent == ColorComponent.Component2 && slider.IsEnabled);
            var dragged = saturation.Color;
            Drag(window, saturation, from: 0.9, to: 0.1);

            Assert.NotEqual(dragged, saturation.Color);
            Assert.Equal(seeds, Seeds(theme));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Color_picker_flyout_tooltip_anchors_above_selection_ellipse_not_pointer()
    {
        var (theme, lab) = Lab();
        var window = Show(lab, "ColorPicker");
        var actualOpens = new List<(bool IsVisible, Rect Bounds, double CanvasLeft, double CanvasTop)>();
        using var openObserver = ToolTip.IsOpenProperty.Changed.Subscribe(new AnonymousObserver<AvaloniaPropertyChangedEventArgs<bool>>(e =>
        {
            if (e.Sender is Panel { Name: "PART_SelectionEllipsePanel" } panel
                && e.NewValue.GetValueOrDefault()
                && ToolTip.GetIsOpen(panel))
            {
                actualOpens.Add((panel.IsVisible, panel.Bounds, Canvas.GetLeft(panel), Canvas.GetTop(panel)));
            }
        }));

        try
        {
            var picker = window.GetVisualDescendants().OfType<ColorPicker>()
                .First(control => control.TemplatedParent is null && control.IsEnabled && InPane(control, dark: false));
            var face = picker.GetVisualDescendants().OfType<DropDownButton>().Single();
            var flyout = Assert.IsType<Flyout>(face.Flyout);
            var expectedGap = theme.SpacingLg;
            Assert.True(expectedGap > 0, $"Expected positive SpacingLg token, got {expectedGap}.");

            // 1. First open: bitmap generation is async, so the tooltip must not open while the marker is hidden or unarranged at (0,0).
            var firstMarkerRect = OpenAndAssertTooltipAnchored(window, face, flyout, expectedGap, actualOpens);

            // 2. Reopen the same picker: must anchor identically above the selection marker.
            flyout.Hide();
            Dispatcher.UIThread.RunJobs();
            Assert.False(flyout.IsOpen, "Hiding the flyout should close it before reopen.");
            var secondMarkerRect = OpenAndAssertTooltipAnchored(window, face, flyout, expectedGap, actualOpens);
            Assert.True(Math.Abs(secondMarkerRect.X - firstMarkerRect.X) <= 1.0 && Math.Abs(secondMarkerRect.Y - firstMarkerRect.Y) <= 1.0,
                $"Expected unchanged marker position on reopen: first={firstMarkerRect}, second={secondMarkerRect}.");

            // 3. Close, change color externally so the dot moves significantly, then reopen: must not open at the stale bounds.
            flyout.Hide();
            Dispatcher.UIThread.RunJobs();
            picker.HsvColor = new HsvColor(1, 120, 0.2, 0.35);
            Dispatcher.UIThread.RunJobs();
            var movedMarkerRect = OpenAndAssertTooltipAnchored(window, face, flyout, expectedGap, actualOpens);
            Assert.True(
                Math.Abs(movedMarkerRect.X - firstMarkerRect.X) > 20.0 || Math.Abs(movedMarkerRect.Y - firstMarkerRect.Y) > 20.0,
                $"Expected external color change to move the selection marker: before={firstMarkerRect}, after={movedMarkerRect}.");

            // 4. Change color while the flyout stays open: the tooltip must follow the moved dot.
            var colorView = Assert.IsType<ColorView>(flyout.Content);
            var spectrum = colorView.GetVisualDescendants().OfType<ColorSpectrum>().Single();
            var selectionEllipse = spectrum.GetVisualDescendants().OfType<Panel>()
                .Single(panel => panel.Name == "PART_SelectionEllipsePanel");
            picker.HsvColor = new HsvColor(1, 20, 0.85, 0.9);
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();

            var liveMovedRect = AssertTooltipAnchored(window, selectionEllipse, expectedGap);
            Assert.True(
                Math.Abs(liveMovedRect.X - movedMarkerRect.X) > 20.0 || Math.Abs(liveMovedRect.Y - movedMarkerRect.Y) > 20.0,
                $"Expected in-flyout color change to move the selection marker: before={movedMarkerRect}, after={liveMovedRect}.");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Custom_non_canvas_color_spectrum_template_keeps_its_tooltip_working()
    {
        // Ensure DefaultTheme is already loaded in the process before testing a foreign ColorSpectrum template.
        _ = Lab();

        Panel? customMarker = null;
        var customTheme = new Avalonia.Styling.ControlTheme(typeof(ColorSpectrum));
        customTheme.Setters.Add(new Avalonia.Styling.Setter(
            TemplatedControl.TemplateProperty,
            new Avalonia.Controls.Templates.FuncControlTemplate<ColorSpectrum>((owner, scope) =>
            {
                var panel = new Panel
                {
                    Name = "PART_SelectionEllipsePanel",
                    Width = 16,
                    Height = 16,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top,
                    Margin = new Thickness(40, 40, 0, 0),
                };
                ToolTip.SetTip(panel, "Custom");
                scope.Register(panel.Name, panel);
                customMarker = panel;

                var root = new Grid();
                root.Children.Add(panel);
                return root;
            })));

        var spectrum = new ColorSpectrum
        {
            Theme = customTheme,
            Width = 200,
            Height = 200,
        };
        var window = new Window { Width = 400, Height = 300, Content = spectrum };

        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            Assert.NotNull(customMarker);
            customMarker.IsVisible = true;
            window.UpdateLayout();

            Assert.True(customMarker.IsVisible);
            Assert.True(customMarker.Bounds.Width > 0 && customMarker.Bounds.Height > 0);
            Assert.True(double.IsNaN(Canvas.GetLeft(customMarker)));

            ToolTip.SetIsOpen(customMarker, true);
            Dispatcher.UIThread.RunJobs();

            Assert.True(ToolTip.GetIsOpen(customMarker),
                "A foreign non-Canvas ColorSpectrum template must not have its tooltip cancelled by DefaultTheme.");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Pointer_placed_color_spectrum_tooltip_is_not_cancelled_when_unarranged()
    {
        var (_, lab) = Lab();
        var window = Show(lab, "ColorSpectrum");

        try
        {
            var spectrum = Samples(window, dark: false).OfType<ColorSpectrum>().First(control => control.IsEnabled);
            var selectionEllipse = spectrum.GetVisualDescendants().OfType<Panel>()
                .Single(panel => panel.Name == "PART_SelectionEllipsePanel");

            ToolTip.SetIsOpen(selectionEllipse, false);
            ToolTip.SetPlacement(selectionEllipse, PlacementMode.Pointer);

            // Move the marker's Canvas target without running layout so Bounds and Canvas disagree.
            Canvas.SetLeft(selectionEllipse, selectionEllipse.Bounds.X + 60);
            Canvas.SetTop(selectionEllipse, selectionEllipse.Bounds.Y + 60);

            ToolTip.SetIsOpen(selectionEllipse, true);
            Dispatcher.UIThread.RunJobs();

            Assert.True(ToolTip.GetIsOpen(selectionEllipse),
                "Pointer-placed tooltips anchor to the pointer and must not be cancelled while marker layout is pending.");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Unfocused_deferred_color_spectrum_tooltip_opens_after_layout_without_stealing_focus()
    {
        var (theme, lab) = Lab();
        var window = Show(lab, "ColorSpectrum");

        try
        {
            var spectrum = Samples(window, dark: false).OfType<ColorSpectrum>().First(control => control.IsEnabled);
            var selectionEllipse = spectrum.GetVisualDescendants().OfType<Panel>()
                .Single(panel => panel.Name == "PART_SelectionEllipsePanel");

            ToolTip.SetIsOpen(selectionEllipse, false);
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();

            Assert.False(spectrum.IsFocused);
            Assert.True(selectionEllipse.IsVisible && selectionEllipse.Bounds.Width > 0 && selectionEllipse.Bounds.Height > 0);

            // Move to a far color without running layout yet so the marker has stale nonzero bounds.
            spectrum.HsvColor = new HsvColor(1, 200, 0.15, 0.25);
            Assert.True(
                Math.Abs(selectionEllipse.Bounds.X - Canvas.GetLeft(selectionEllipse)) > 20.0
                || Math.Abs(selectionEllipse.Bounds.Y - Canvas.GetTop(selectionEllipse)) > 20.0,
                $"Expected stale nonzero bounds before layout: Bounds={selectionEllipse.Bounds}, Canvas=({Canvas.GetLeft(selectionEllipse)}, {Canvas.GetTop(selectionEllipse)}).");

            ToolTip.SetIsOpen(selectionEllipse, true);
            Assert.False(ToolTip.GetIsOpen(selectionEllipse),
                "Tooltip open must be deferred while marker Bounds still lag behind Canvas.Left/Top.");

            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();

            Assert.True(ToolTip.GetIsOpen(selectionEllipse),
                "Deferred unfocused tooltip open must complete once marker layout settles.");
            Assert.False(spectrum.IsFocused,
                "Completing a deferred tooltip open must not steal keyboard focus.");
            AssertTooltipAnchored(window, selectionEllipse, theme.SpacingLg);

            // Dismissing the tooltip must keep it closed across subsequent marker moves.
            ToolTip.SetIsOpen(selectionEllipse, false);
            Dispatcher.UIThread.RunJobs();
            spectrum.HsvColor = new HsvColor(1, 30, 0.85, 0.9);
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();

            Assert.False(ToolTip.GetIsOpen(selectionEllipse),
                "A dismissed tooltip must not reopen when the marker later moves.");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Focused_stale_nonzero_marker_defers_open_and_cancels_if_blurred_before_layout()
    {
        var (theme, lab) = Lab();
        var window = Show(lab, "ColorSpectrum");

        try
        {
            var spectra = Samples(window, dark: false).OfType<ColorSpectrum>().Where(control => control.IsEnabled).ToList();
            var spectrum = spectra[0];
            var otherSpectrum = spectra[1];
            var selectionEllipse = spectrum.GetVisualDescendants().OfType<Panel>()
                .Single(panel => panel.Name == "PART_SelectionEllipsePanel");

            spectrum.Focus();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Assert.True(spectrum.IsFocused);

            ToolTip.SetIsOpen(selectionEllipse, false);
            Dispatcher.UIThread.RunJobs();
            Assert.True(selectionEllipse.IsVisible && selectionEllipse.Bounds.Width > 0 && selectionEllipse.Bounds.Height > 0);

            // Change color without running layout so Bounds is visible and nonzero, yet stale vs Canvas.Left/Top.
            spectrum.HsvColor = new HsvColor(1, 210, 0.2, 0.3);
            Assert.True(
                !double.IsNaN(Canvas.GetLeft(selectionEllipse))
                && !double.IsNaN(Canvas.GetTop(selectionEllipse))
                && (Math.Abs(selectionEllipse.Bounds.X - Canvas.GetLeft(selectionEllipse)) > 20.0
                    || Math.Abs(selectionEllipse.Bounds.Y - Canvas.GetTop(selectionEllipse)) > 20.0),
                $"Expected stale nonzero bounds before layout: Bounds={selectionEllipse.Bounds}, Canvas=({Canvas.GetLeft(selectionEllipse)}, {Canvas.GetTop(selectionEllipse)}).");

            ToolTip.SetIsOpen(selectionEllipse, true);
            Assert.False(ToolTip.GetIsOpen(selectionEllipse),
                "Focused tooltip open must be cancelled while visible nonzero marker Bounds lag behind Canvas coordinates.");

            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();

            Assert.True(ToolTip.GetIsOpen(selectionEllipse),
                "Focused deferred tooltip must open once marker Bounds match Canvas coordinates.");
            AssertTooltipAnchored(window, selectionEllipse, theme.SpacingLg);

            // Now queue another focus-driven deferred open and blur before layout settles: it must not reopen.
            ToolTip.SetIsOpen(selectionEllipse, false);
            Dispatcher.UIThread.RunJobs();
            spectrum.HsvColor = new HsvColor(1, 45, 0.85, 0.9);
            ToolTip.SetIsOpen(selectionEllipse, true);
            Assert.False(ToolTip.GetIsOpen(selectionEllipse));

            otherSpectrum.Focus();
            Assert.False(spectrum.IsFocused);

            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();

            Assert.False(ToolTip.GetIsOpen(selectionEllipse),
                "A focus-triggered deferred tooltip must not reopen if focus moved away before layout settled.");
        }
        finally
        {
            window.Close();
        }
    }

    private static Rect OpenAndAssertTooltipAnchored(
        Window window,
        DropDownButton face,
        Flyout flyout,
        double expectedGap,
        List<(bool IsVisible, Rect Bounds, double CanvasLeft, double CanvasTop)> actualOpens)
    {
        var openCountBefore = actualOpens.Count;

        Click(window, face);
        AwaitSpectra(window);
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();

        Assert.True(flyout.IsOpen, "Clicking the ColorPicker face should open its flyout.");

        var colorView = Assert.IsType<ColorView>(flyout.Content);
        var spectrum = colorView.GetVisualDescendants().OfType<ColorSpectrum>().Single();
        var selectionEllipse = spectrum.GetVisualDescendants().OfType<Panel>()
            .Single(panel => panel.Name == "PART_SelectionEllipsePanel");

        var opensThisCycle = actualOpens.Skip(openCountBefore).ToList();
        Assert.NotEmpty(opensThisCycle);
        foreach (var open in opensThisCycle)
        {
            Assert.True(
                open.IsVisible
                && open.Bounds.Width > 0
                && open.Bounds.Height > 0
                && !double.IsNaN(open.CanvasLeft)
                && !double.IsNaN(open.CanvasTop)
                && Math.Abs(open.Bounds.X - open.CanvasLeft) <= 1.0
                && Math.Abs(open.Bounds.Y - open.CanvasTop) <= 1.0,
                $"Tooltip opened before selection marker was visible and arranged at its canvas position: IsVisible={open.IsVisible}, Bounds={open.Bounds}, Canvas=({open.CanvasLeft}, {open.CanvasTop}).");
        }

        return AssertTooltipAnchored(window, selectionEllipse, expectedGap);
    }

    private static Rect AssertTooltipAnchored(Window window, Panel selectionEllipse, double expectedGap)
    {
        Assert.True(ToolTip.GetIsOpen(selectionEllipse), "Selection marker tooltip should be open.");
        Assert.Equal(PlacementMode.Top, ToolTip.GetPlacement(selectionEllipse));
        Assert.Equal(-expectedGap, ToolTip.GetVerticalOffset(selectionEllipse), 1);

        // In headless mode both the flyout and tooltip host under window's OverlayLayer; measure both in window coordinates.
        var tooltip = window.GetVisualDescendants().OfType<ToolTip>().Single(tip => tip.IsVisible);

        Assert.True(selectionEllipse.Bounds.Width > 0 && selectionEllipse.Bounds.Height > 0,
            $"Selection marker layout did not settle: bounds {selectionEllipse.Bounds}.");
        Assert.True(tooltip.Bounds.Width > 0 && tooltip.Bounds.Height > 0,
            $"Tooltip layout did not settle: bounds {tooltip.Bounds}.");

        var markerOrigin = selectionEllipse.TranslatePoint(default, window);
        var tooltipOrigin = tooltip.TranslatePoint(default, window);
        Assert.NotNull(markerOrigin);
        Assert.NotNull(tooltipOrigin);

        var markerRect = new Rect(markerOrigin.Value, selectionEllipse.Bounds.Size);
        var tooltipRect = new Rect(tooltipOrigin.Value, tooltip.Bounds.Size);

        var renderedGap = markerRect.Top - tooltipRect.Bottom;
        Assert.True(tooltipRect.Bottom < markerRect.Top,
            $"Expected tooltip bottom ({tooltipRect.Bottom:0.##}) above marker top ({markerRect.Top:0.##}); tooltip={tooltipRect}, marker={markerRect}.");
        Assert.True(Math.Abs(renderedGap - expectedGap) <= 1.0,
            $"Expected rendered gap {expectedGap:0.##} (±1) above marker, got {renderedGap:0.##}; tooltip={tooltipRect}, marker={markerRect}.");

        var markerCenterX = markerRect.X + markerRect.Width / 2;
        var tooltipCenterX = tooltipRect.X + tooltipRect.Width / 2;
        Assert.True(Math.Abs(tooltipCenterX - markerCenterX) <= 2.0,
            $"Expected tooltip horizontally centred over marker (marker X={markerCenterX:0.##}, tooltip X={tooltipCenterX:0.##}); tooltip={tooltipRect}, marker={markerRect}.");

        return markerRect;
    }

    private static void AssertDragLinks(string entry, Func<IReadOnlyList<Control>, Control> pick)
    {
        var (_, lab) = Lab();
        var window = Show(lab, entry);
        try
        {
            var samples = Samples(window, dark: false);
            var seed = HsvOf(samples[0]);
            Drag(window, pick(samples), from: 0.5, to: 0.2);

            Assert.NotEqual(seed, HsvOf(samples[0]));
            Assert.All(samples, sample => Assert.Equal(HsvOf(samples[0]), HsvOf(sample)));
        }
        finally
        {
            window.Close();
        }
    }

    private static IReadOnlyList<Control> Samples(Window window, bool dark)
    {
        return window.GetVisualDescendants().OfType<Control>()
            .Where(control => control is ColorSlider or ColorSpectrum or ColorPreviewer or ColorView)
            .Where(control => control.TemplatedParent is null)
            .Where(control => InPane(control, dark))
            .Where(control => HsvOf(control).A >= 1)
            .ToList();
    }

    private static bool InPane(Visual visual, bool dark)
    {
        return visual.GetVisualAncestors().OfType<Border>().Any(border => border.Name == (dark ? "PART_DarkPane" : "PART_LightPane"));
    }

    private static HsvColor HsvOf(Control sample) => sample switch
    {
        ColorSlider slider => slider.HsvColor,
        ColorSpectrum spectrum => spectrum.HsvColor,
        ColorPreviewer previewer => previewer.HsvColor,
        ColorView view => view.HsvColor,
        _ => throw new ArgumentOutOfRangeException(nameof(sample)),
    };

    private static Color ColorOf(Control sample) => HsvOf(sample).ToRgb();

    private static Color[] Seeds(DefaultTheme theme) =>
        [theme.AccentNeutral, theme.AccentPrimary, theme.AccentSuccess, theme.AccentWarning, theme.AccentError, theme.AccentInfo];

    private static void Drag(Window window, Control control, double from, double to)
    {
        Point at(double fraction) => control.TranslatePoint(new Point(control.Bounds.Width * fraction, control.Bounds.Height * (control is ColorSlider ? 0.5 : fraction)), window)!.Value;
        window.MouseDown(at(from), MouseButton.Left);
        for (var step = 1; step <= 8; step++)
            window.MouseMove(at(from + (to - from) * step / 8));
        window.MouseUp(at(to), MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    private static void Click(Window window, Control control)
    {
        var centre = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;
        window.MouseDown(centre, MouseButton.Left);
        window.MouseUp(centre, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    // The playground's view model is shared with every other test's window, so the entry shown before is put back when this window closes.
    private static Window Show(MainWindowViewModel lab, string entry)
    {
        var window = new MainWindow { DataContext = lab, Width = 1200, Height = 800 };
        var shown = lab.SelectedEntry;
        window.Closed += (_, _) => lab.SelectedEntry = shown;
        lab.SelectedEntry = lab.Catalogue.Entries.Single(e => e.Name == entry);
        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AwaitSpectra(window);
        return window;
    }

    // A ColorSpectrum builds its color map off the UI thread and ignores the pointer until it has one, which is when it paints its field
    private static void AwaitSpectra(Window window)
    {
        static bool painted(ColorSpectrum spectrum) => spectrum.GetVisualDescendants().OfType<Shape>()
            .Any(shape => shape.Name is "PART_SpectrumRectangle" or "PART_SpectrumEllipse" && shape.IsVisible && shape.Fill is not null);

        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (!window.GetVisualDescendants().OfType<ColorSpectrum>().All(painted) && DateTime.UtcNow < deadline)
        {
            Thread.Sleep(10);
            Dispatcher.UIThread.RunJobs();
        }
    }

    private static (DefaultTheme Theme, MainWindowViewModel Gallery) Lab()
    {
        var app = (App)Application.Current!;
        var theme = TestTheme.Current;
        return (theme, app.Services.GetRequiredService<MainWindowViewModel>());
    }
}

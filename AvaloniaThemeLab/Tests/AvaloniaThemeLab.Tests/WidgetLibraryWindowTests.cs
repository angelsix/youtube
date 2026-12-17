using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Headless;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using AvaloniaThemeLab.WidgetLibrary.ViewModels;
using Xunit;

namespace AvaloniaThemeLab.Tests;

public sealed class WidgetLibraryWindowTests
{
    private sealed class StrokeClock : TimeProvider
    {
        public override long GetTimestamp() => 0;
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Mode_switch_changes_the_loaded_theme_and_tracks_external_changes()
    {
        var theme = TestTheme.With(null);
        var window = new WidgetLibrary.Views.MainWindow();
        try
        {
            window.Show();
            var mode = Assert.Single(window.GetVisualDescendants().OfType<ToggleSwitch>());
            Assert.False(window.GetVisualDescendants().OfType<Expander>().Single().IsVisible);
            Assert.False(mode.IsChecked);
            mode.IsChecked = true;
            Assert.True(theme.IsDark);
            theme.IsDark = false;
            Assert.False(mode.IsChecked);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void The_homepage_keeps_vector_artwork_and_navigates_below_the_fold()
    {
        var window = new WidgetLibrary.Views.MainWindow { Width = 1440, Height = 960 };
        try
        {
            window.Show();
            var images = window.GetVisualDescendants().OfType<Image>().ToArray();
            Assert.Contains(images, image => image.Source is Avalonia.Svg.Skia.SvgImage && image.Bounds.Height > 150);
            Assert.DoesNotContain(images, image => image.Source is Avalonia.Media.Imaging.Bitmap);
            var page = window.GetVisualDescendants().OfType<ScrollViewer>().First();
            var link = window.GetVisualDescendants().OfType<Button>().First(button => button.CommandParameter is Border { Name: "Features" });
            Assert.Equal(0, page.Offset.Y);
            var frames = new Queue<Action<TimeSpan>>();
            WidgetLibrary.Navigation.SectionScroll.For(page).RequestFrame = frames.Enqueue;
            link.Command!.Execute(link.CommandParameter);
            frames.Dequeue()(TimeSpan.Zero);
            frames.Dequeue()(TimeSpan.FromMilliseconds(150));
            Assert.True(page.Offset.Y < ((Border)link.CommandParameter!).Bounds.Y);
            Assert.True(page.Offset.Y > 0);
            frames.Dequeue()(TimeSpan.FromSeconds(1));
            Assert.Equal(((Border)link.CommandParameter!).Bounds.Y, page.Offset.Y);
            Assert.Empty(frames);
            var home = window.FindControl<Border>("Home")!;
            WidgetLibrary.Navigation.SectionScroll.For(page).MoveTo(home);
            frames.Dequeue()(TimeSpan.FromSeconds(2));
            page.Offset = new Vector(0, 25);
            frames.Dequeue()(TimeSpan.FromSeconds(3));
            Assert.Equal(25, page.Offset.Y);
            Assert.Empty(frames);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Comparing_preserves_the_palette_and_workshop_selection()
    {
        var pencil = new PencilTheme { IsDark = true };
        var standard = new DefaultTheme();
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var model = new WidgetLibrary.ViewModels.MainWindowViewModel(context, pencil, standard, new IntroTimeline());
        model.SelectCommand.Execute(model.Samples[2]);
        model.GrowCommand.Execute(null);
        model.CompareCommand.Execute(null);
        Assert.Same(standard, context.Active);
        Assert.True(standard.IsDark);
        Assert.Same(model.Samples[2], model.Selection);
        Assert.Equal(1.125, model.Scale);

        standard.IsDark = false;
        model.CompareCommand.Execute(null);
        Assert.Same(pencil, context.Active);
        Assert.False(pencil.IsDark);
        model.ResetCommand.Execute(null);
        Assert.Same(model.Samples[0], model.Selection);
        Assert.Equal(1, model.Scale);
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void A_phone_stacks_the_artwork_below_the_headline_and_closes_the_menu_on_navigation()
    {
        var pencil = new PencilTheme();
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var model = new WidgetLibrary.ViewModels.MainWindowViewModel(context, pencil, new DefaultTheme(), new IntroTimeline());
        var window = new WidgetLibrary.Views.MainWindow { Width = 390, Height = 844, DataContext = model };
        try
        {
            window.Show();
            var visuals = window.GetVisualDescendants().ToArray();
            var art = visuals.OfType<Image>().Single(image => image.Bounds.Height > 150 && image.FindAncestorOfType<WidgetLibrary.Views.Sections.Hero>() != null);
            var headline = visuals.OfType<Viewbox>().Single(box => box.Child is TextBlock { Inlines.Count: > 1 });
            Assert.True(art.TranslatePoint(default, window)!.Value.Y > headline.TranslatePoint(default, window)!.Value.Y + headline.Bounds.Height);
            Assert.True(art.TranslatePoint(default, window)!.Value.X + art.Bounds.Width <= 390);
            var menu = visuals.OfType<Expander>().Single();
            menu.IsExpanded = true;
            window.UpdateLayout();
            Assert.True(model.MenuOpen);
            var link = menu.GetVisualDescendants().OfType<Button>().Last(button => button.CommandParameter is Border);
            var frames = new Queue<Action<TimeSpan>>();
            WidgetLibrary.Navigation.SectionScroll.For(visuals.OfType<ScrollViewer>().First()).RequestFrame = frames.Enqueue;
            link.Command!.Execute(link.CommandParameter);
            Assert.False(menu.IsExpanded);
            window.UpdateLayout();
            frames.Dequeue()(TimeSpan.Zero);
            frames.Dequeue()(TimeSpan.FromSeconds(1));
            Assert.True(visuals.OfType<ScrollViewer>().First().Offset.Y > 0);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Moving_over_the_illustration_leaves_a_pencil_stroke()
    {
        var window = new WidgetLibrary.Views.MainWindow { Width = 1440, Height = 960 };
        try
        {
            window.Show();
            var image = window.GetVisualDescendants().OfType<Image>().Single(item => item.Bounds.Height > 150 && item.FindAncestorOfType<WidgetLibrary.Views.Sections.Hero>() != null);
            var surface = Assert.IsAssignableFrom<Panel>(image.Parent);
            var trail = Assert.Single(surface.Children.OfType<PencilTrail>());
            Assert.False(trail.IsHitTestVisible);
            trail.TimeSource = new StrokeClock();
            var centre = image.TranslatePoint(new Rect(image.Bounds.Size).Center, window)!.Value;
            window.MouseMove(centre - new Vector(60, 0));
            using var before = window.CaptureRenderedFrame()!;
            window.MouseMove(centre + new Vector(60, 0));
            using var after = window.CaptureRenderedFrame()!;
            using var first = before.Lock();
            using var second = after.Lock();
            int Pixel(Avalonia.Platform.ILockedFramebuffer frame, int y) =>
                System.Runtime.InteropServices.Marshal.ReadInt32(frame.Address, ((int)centre.Y + y) * frame.RowBytes + (int)centre.X * 4);
            Assert.Contains(Enumerable.Range(-2, 5), y => Pixel(first, y) != Pixel(second, y));
            Assert.Equal(Pixel(first, 30), Pixel(second, 30));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Pencil_scrollbars_use_the_overlay_track_and_change_back_with_the_theme()
    {
        var pencil = new PencilTheme();
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var page = new ScrollViewer { Content = new Border { Height = 1600 } };
        var window = new Window { Width = 400, Height = 500, Content = page };
        window.Styles.Add(pencil);
        try
        {
            window.Show();
            var bar = page.GetVisualDescendants().OfType<ScrollBar>().Single(item => item.IsVisible);
            Assert.True(page.AllowAutoHide);
            Assert.True(bar.AllowAutoHide);
            Assert.True(bar.Margin.Right > 0);
            var thumb = bar.GetVisualDescendants().OfType<Thumb>().Single();
            var ink = Assert.IsAssignableFrom<ISolidColorBrush>(thumb.Background).Color;
            Assert.InRange(ink.A, 1, 254);
            Assert.True(ink.R > ink.G && ink.G > ink.B);
            context.Active = TestTheme.Current;
            window.UpdateLayout();
            Assert.False(page.AllowAutoHide);
            Assert.Equal(0, bar.Margin.Right);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void The_paper_grid_reacts_to_movement_without_scrolling_the_page()
    {
        var pencil = new PencilTheme();
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var window = new WidgetLibrary.Views.MainWindow
        {
            Width = 1440, Height = 960,
            DataContext = new WidgetLibrary.ViewModels.MainWindowViewModel(context, pencil, new DefaultTheme(), new IntroTimeline())
        };
        try
        {
            window.Show();
            using var rest = window.CaptureRenderedFrame()!;
            window.MouseMove(new Point(40, 400));
            window.MouseMove(new Point(65, 420));
            using var active = window.CaptureRenderedFrame()!;
            using var first = rest.Lock();
            using var second = active.Lock();
            bool Changed(int index)
            {
                var offset = (350 + index / 80) * first.RowBytes + (10 + index % 80) * 4;
                return System.Runtime.InteropServices.Marshal.ReadInt32(first.Address, offset) !=
                       System.Runtime.InteropServices.Marshal.ReadInt32(second.Address, offset);
            }
            Assert.Contains(Enumerable.Range(0, 9600), Changed);
            Assert.Equal(0, window.GetVisualDescendants().OfType<ScrollViewer>().First().Offset.Y);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void The_palette_button_stays_circular_and_matches_the_other_header_actions()
    {
        var pencil = new PencilTheme();
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var model = new WidgetLibrary.ViewModels.MainWindowViewModel(context, pencil, new DefaultTheme(), new IntroTimeline());
        var window = new WidgetLibrary.Views.MainWindow { Width = 1440, Height = 960, DataContext = model };
        window.Styles.Add(pencil);
        try
        {
            window.Show();
            var row = window.GetVisualDescendants().OfType<WrapPanel>().First();
            var buttons = row.GetVisualDescendants().OfType<Button>().ToArray();
            Assert.Equal(3, buttons.Length);
            var header = row.FindAncestorOfType<Border>()!;
            var top = row.TranslatePoint(default, header)!.Value.Y;
            Assert.Equal(top, header.Bounds.Height - header.BorderThickness.Bottom - top - row.Bounds.Height);
            Assert.All(buttons, button => Assert.Equal(44, button.Bounds.Height));
            var round = buttons[0];
            Assert.Equal(44, round.Bounds.Width);
            Assert.Equal(22, round.CornerRadius.TopLeft);
            Assert.True(buttons[1].CornerRadius.TopLeft < round.CornerRadius.TopLeft);
            Assert.Equal(buttons[1].Padding, buttons[2].Padding);
            model.CompareCommand.Execute(null);
            window.UpdateLayout();
            Assert.Equal(round.Bounds.Height / 2, round.CornerRadius.TopLeft);
            top = row.TranslatePoint(default, header)!.Value.Y;
            Assert.Equal(top, header.Bounds.Height - header.BorderThickness.Bottom - top - row.Bounds.Height);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void The_intro_draws_types_and_waits_for_the_visitor()
    {
        var intro = new IntroTimeline();
        var frames = new Queue<Action<TimeSpan>>();
        intro.Play(frames.Enqueue);
        frames.Dequeue()(TimeSpan.Zero);
        Assert.True(intro.IsOpen);
        Assert.False(intro.Ready);
        Assert.Empty(intro.Frame.Prompt);
        frames.Dequeue()(TimeSpan.FromMilliseconds(900));
        Assert.InRange(intro.Frame.Six, 0.1, 0.999);
        Assert.Empty(intro.Frame.Prompt);
        Assert.Equal(0, intro.Frame.Action);
        Assert.Equal(0, intro.Frame.Fill);
        Assert.Equal(0, intro.Frame.Drops);
        frames.Dequeue()(TimeSpan.FromMilliseconds(2150));
        Assert.InRange(intro.Frame.Fill, 0.4, 0.6);
        Assert.Equal(0, intro.Frame.Action);
        frames.Dequeue()(TimeSpan.FromMilliseconds(2800));
        Assert.Equal(1, intro.Frame.Fill);
        Assert.Equal(1, intro.Frame.Splash);
        Assert.Equal(1, intro.Frame.Drops);
        Assert.Equal(0, intro.Frame.Action);
        Assert.Empty(intro.Frame.Prompt);
        intro.BeginCommand.Execute(null);
        Assert.Single(frames);
        frames.Dequeue()(TimeSpan.FromMilliseconds(3300));
        Assert.InRange(intro.Frame.Action, 0.1, 0.999);
        Assert.NotEmpty(intro.Frame.Prompt);
        Assert.False(intro.Ready);
        frames.Dequeue()(TimeSpan.FromMilliseconds(3800));
        Assert.True(intro.Ready);
        Assert.True(intro.IsOpen);
        Assert.Equal("Start the journey", intro.Frame.Prompt);
        Assert.Single(frames);

        intro.BeginCommand.Execute(null);
        intro.BeginCommand.Execute(null);
        Assert.Single(frames);
        frames.Dequeue()(TimeSpan.FromMinutes(2));
        frames.Dequeue()(TimeSpan.FromMinutes(2) + TimeSpan.FromMilliseconds(350));
        Assert.InRange(intro.Fade, 0.001, 0.999);
        Assert.Equal(0.5, intro.PageOpacity);
        Assert.Equal(12, intro.PageOffset);
        Assert.True(intro.IsOpen);
        frames.Dequeue()(TimeSpan.FromMinutes(2) + TimeSpan.FromMilliseconds(700));
        Assert.False(intro.IsOpen);
        Assert.Empty(frames);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("Tier", "Unit")]
    public void The_fold_covers_the_inner_frame(bool introduction)
    {
        var pencil = new PencilTheme();
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var model = new WidgetLibrary.ViewModels.MainWindowViewModel(context, pencil, new DefaultTheme(), new IntroTimeline());
        var window = new WidgetLibrary.Views.MainWindow { Width = 1200, Height = 800, DataContext = model };
        if (introduction)
        {
            var frames = new Queue<Action<TimeSpan>>();
            model.Intro.Play(frames.Enqueue);
            frames.Dequeue()(TimeSpan.Zero);
            frames.Dequeue()(TimeSpan.FromSeconds(5));
        }
        try
        {
            window.Show();
            using var frame = window.CaptureRenderedFrame()!;
            var card = window.GetVisualDescendants().OfType<PaperSheets>()
                .Single(sheet => sheet.IsEffectivelyVisible && (sheet.FindAncestorOfType<WidgetLibrary.Views.IntroView>() != null) == introduction);
            var corner = card.TranslatePoint(new Point(card.Bounds.Width, 0), window)!.Value;
            using var pixels = frame.Lock();
            int Pixel(int left, int down) => System.Runtime.InteropServices.Marshal.ReadInt32(pixels.Address,
                ((int)corner.Y + down) * pixels.RowBytes + ((int)corner.X - left) * 4);
            Assert.NotEqual(Pixel(54, 14), Pixel(30, 14));
            Assert.Equal(Pixel(30, 14), Pixel(30, 27));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Header_tracks_scrolling_and_the_brand_restores_home()
    {
        var pencil = new PencilTheme();
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var model = new WidgetLibrary.ViewModels.MainWindowViewModel(context, pencil, new DefaultTheme(), new IntroTimeline());
        var window = new WidgetLibrary.Views.MainWindow { DataContext = model, Width = 1440, Height = 960 };
        window.Styles.Add(pencil);
        try
        {
            window.Show();
            var page = window.GetVisualDescendants().OfType<ScrollViewer>().First();
            var links = window.GetVisualDescendants().OfType<Button>().Where(b => b.IsEffectivelyVisible && b.CommandParameter is Border).ToArray();
            var features = links.First(b => b.CommandParameter is Border { Name: "Features" });
            var home = links.First(b => b.CommandParameter is Border { Name: "Home" } && b.Content is string);
            var brand = links.Single(b => b.Content is StackPanel && b.CommandParameter is Border { Name: "Home" });
            var target = (Border)features.CommandParameter!;
            page.Offset = new Vector(0, target.Bounds.Y + 12);
            window.UpdateLayout();
            Assert.Equal(ButtonRole.Current, ButtonFace.GetKind(features));
            Assert.NotEqual(ButtonRole.Current, ButtonFace.GetKind(home));
            var position = page.Offset;
            window.GetVisualDescendants().OfType<ToggleSwitch>().Single().Focus();
            window.UpdateLayout();
            Assert.Equal(position, page.Offset);
            var frames = new Queue<Action<TimeSpan>>();
            WidgetLibrary.Navigation.SectionScroll.For(page).RequestFrame = frames.Enqueue;
            brand.Command!.Execute(brand.CommandParameter);
            frames.Dequeue()(TimeSpan.Zero);
            frames.Dequeue()(TimeSpan.FromSeconds(1));
            window.UpdateLayout();
            Assert.Equal(0, page.Offset.Y);
            Assert.Equal(ButtonRole.Current, ButtonFace.GetKind(home));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Replay_fades_then_waits_a_second_before_drawing_again()
    {
        var model = new WidgetLibrary.ViewModels.MainWindowViewModel(ThemeContext.Resolver!(), new PencilTheme(), TestTheme.Current, new IntroTimeline());
        var frames = new Queue<Action<TimeSpan>>();
        model.Intro.Play(frames.Enqueue);
        frames.Dequeue()(TimeSpan.Zero);
        frames.Dequeue()(TimeSpan.FromMilliseconds(3800));
        var window = new WidgetLibrary.Views.MainWindow { DataContext = model };
        try
        {
            window.Show();
            var intro = window.GetVisualDescendants().OfType<WidgetLibrary.Views.IntroView>().Single();
            var replay = intro.GetVisualDescendants().OfType<Button>().Single(b => !b.IsDefault);
            double ReplayOpacity() => replay.GetVisualAncestors().Prepend(replay)
                .Aggregate(1d, (opacity, element) => opacity * element.Opacity);
            Assert.Equal(0, ReplayOpacity());
            Assert.False(replay.Focusable);
            Assert.False(replay.IsHitTestVisible);
            replay.Command!.Execute(null);
            Assert.True(model.Intro.Ready);
            frames.Dequeue()(TimeSpan.FromMilliseconds(4800));
            Assert.Equal(0, ReplayOpacity());
            frames.Dequeue()(TimeSpan.FromMilliseconds(5300));
            Assert.Equal(0.5, ReplayOpacity(), 3);
            frames.Dequeue()(TimeSpan.FromMilliseconds(5800));
            Assert.Equal(1, ReplayOpacity());
            Assert.True(replay.IsHitTestVisible);
            Assert.True(replay.Focusable);
            Assert.Empty(frames);
            replay.IsEnabled = false;
            Assert.InRange(replay.Opacity, 0.01, 0.99);
            replay.IsEnabled = true;
            Assert.True(replay.IsEffectivelyVisible);
            Assert.Equal(default, replay.BorderThickness);
            Assert.Equal(0, Assert.IsAssignableFrom<ISolidColorBrush>(replay.Background).Color.A);
            var outline = intro.GetVisualDescendants().OfType<WidgetLibrary.Controls.LogoDrawing>().Single(d => d.Asset != null);
            var ink = outline.Ink;
            model.PaletteCommand.Execute(null);
            window.UpdateLayout();
            Assert.NotEqual(ink, outline.Ink);
            model.PaletteCommand.Execute(null);
            window.UpdateLayout();
            Assert.Equal(ink, outline.Ink);
            var trail = intro.GetVisualDescendants().OfType<PencilTrail>().Single();
            Assert.False(trail.IsHitTestVisible);
            Assert.True(trail.Overlay);
            Assert.True(trail.GetVisualParent()!.GetVisualChildren().Last() == trail);
            replay.Command!.Execute(null);
            frames.Dequeue()(TimeSpan.FromSeconds(6));
            frames.Dequeue()(TimeSpan.FromMilliseconds(6450));
            Assert.InRange(model.Intro.DrawingOpacity, 0.49, 0.51);
            frames.Dequeue()(TimeSpan.FromMilliseconds(6950));
            Assert.True(model.Intro.IsOpen);
            Assert.False(model.Intro.Ready);
            Assert.Empty(model.Intro.Frame.Prompt);
            Assert.Equal(0, model.Intro.Frame.Card);
            frames.Dequeue()(TimeSpan.FromMilliseconds(7800));
            Assert.Equal(0, model.Intro.Frame.Card);
            frames.Dequeue()(TimeSpan.FromMilliseconds(8300));
            Assert.True(model.Intro.Frame.Six > 0);
            frames.Dequeue()(TimeSpan.FromSeconds(12));
            Assert.True(model.Intro.Ready);
            Assert.Equal(0, ReplayOpacity());
            frames.Dequeue()(TimeSpan.FromSeconds(14));
            Assert.Equal(1, ReplayOpacity());
            Assert.Empty(frames);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Logo_inks_follow_each_theme_and_dark_palette()
    {
        var pencil = new PencilTheme();
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var model = new WidgetLibrary.ViewModels.MainWindowViewModel(context, pencil, new DefaultTheme(), new IntroTimeline());
        var window = new WidgetLibrary.Views.MainWindow { DataContext = model };
        try
        {
            window.Show();
            var hero = window.GetVisualDescendants().OfType<WidgetLibrary.Controls.ThemedLogo>().Single(l => l.Asset == "avares://AvaloniaThemeLab.WidgetLibrary/Assets/hero.svg" && l.FindAncestorOfType<WidgetLibrary.Views.Sections.Hero>() != null);
            int InkPixels()
            {
                var position = hero.TranslatePoint(default, window)!.Value;
                using var frame = window.CaptureRenderedFrame()!;
                using var pixels = frame.Lock();
                var count = 0;
                var ink = hero.Palette.Ink;
                for (var y = (int)position.Y; y < position.Y + hero.Bounds.Height; y++)
                for (var x = (int)position.X; x < position.X + hero.Bounds.Width; x++)
                {
                    var value = System.Runtime.InteropServices.Marshal.ReadInt32(pixels.Address, y * pixels.RowBytes + x * 4);
                    var red = (value >> 16) & 255;
                    var green = (value >> 8) & 255;
                    var blue = value & 255;
                    if (green == ink.G && ((red == ink.R && blue == ink.B) || (red == ink.B && blue == ink.R)))
                        count++;
                }
                return count;
            }
            var viewer = hero.FindAncestorOfType<ScrollViewer>()!;
            viewer.Offset = new Vector(0, 24);
            window.UpdateLayout();
            Assert.True(InkPixels() > 250);
            Assert.IsType<BitmapCache>(hero.CacheMode);
            var day = hero.Source;
            Assert.Equal(Color.Parse("#8C3D2C"), hero.Palette.Primary[0]);
            model.PaletteCommand.Execute(null);
            window.UpdateLayout();
            Assert.True(hero.Palette.Dark);
            Assert.NotSame(day, hero.Source);
            Assert.True(InkPixels() > 250);
            var night = hero.Source;
            model.CompareCommand.Execute(null);
            window.UpdateLayout();
            Assert.True(hero.Palette.Dark);
            Assert.NotSame(night, hero.Source);
            Assert.True(InkPixels() > 250);
            Assert.Equal(Color.Parse("#5BA3C9"), hero.Palette.Primary[0]);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Saturation_steps_preserve_alpha_and_lightness()
    {
        var seed = Color.FromArgb(127, 192, 64, 64);
        var ramp = new SaturationRamp(seed);
        Assert.Equal(seed, ramp[0]);
        Assert.Equal(Color.FromArgb(127, 128, 128, 128), ramp[-10]);
        Assert.Equal(Color.FromArgb(127, 255, 1, 1), ramp[10]);
        Assert.Throws<ArgumentOutOfRangeException>(() => ramp[11]);
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Workshop_exposes_selectable_highlighted_markup_and_a_secondary_return_action()
    {
        var pencil = new PencilTheme();
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var model = new WidgetLibrary.ViewModels.MainWindowViewModel(context, pencil, new DefaultTheme(), new IntroTimeline());
        var window = new WidgetLibrary.Views.MainWindow { Width = 1440, Height = 960, DataContext = model };
        window.Styles.Add(pencil);
        try
        {
            window.Show();
            model.SelectCommand.Execute(model.Samples.Single(sample => sample.Accent == AngelSix.ThemeEngine.Generated.AccentKind.Destructive));
            window.UpdateLayout();
            var controls = window.GetVisualDescendants().ToArray();
            var code = controls.OfType<SelectableTextBlock>().Single();
            Assert.Equal(model.Selection.Markup, code.Text);
            var inks = code.TextLayout.TextLines.SelectMany(line => line.TextRuns)
                .Select(run => (run.Properties?.ForegroundBrush as ISolidColorBrush)?.Color)
                .Where(colour => colour.HasValue).Distinct();
            Assert.True(inks.Count() >= 3);
            var footer = controls.OfType<Button>().Last(button => button.CommandParameter is Border { Name: "Home" });
            Assert.Equal(ButtonRole.Secondary, ButtonFace.GetKind(footer));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData("HTML", "<a href=\"page\">Link</a>")]
    [InlineData("XML", "<item id=\"1\" />")]
    [InlineData("C#", "public string Name = \"Pencil\";")]
    [InlineData("C++", "const int count = 42; // items")]
    [Trait("Tier", "Unit")]
    public void Code_preview_colours_source_without_changing_copy_text(string language, string source)
    {
        var preview = new CodePreview { Language = language, Code = source };
        var window = new Window { Width = 540, Height = 200, Content = preview };
        try
        {
            window.Show();
            var editor = preview.GetVisualDescendants().OfType<SelectableTextBlock>().Single();
            var colours = editor.TextLayout.TextLines.SelectMany(line => line.TextRuns)
                .Select(run => (run.Properties?.ForegroundBrush as ISolidColorBrush)?.Color)
                .Where(colour => colour.HasValue).Distinct().ToArray();
            Assert.True(colours.Length >= 3, $"{language} produced {colours.Length} inks");
            editor.SelectAll();
            Assert.Equal(source, editor.SelectedText);
            preview.Language = "plain";
            preview.Code = "unformatted";
            window.UpdateLayout();
            Assert.Equal("unformatted", editor.Text);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Sticker_tape_is_translucent_and_reacts_to_the_active_palette()
    {
        var pencil = new PencilTheme();
        var day = pencil.StickerTape;
        Assert.InRange(day.A, 1, 254);
        Assert.NotEqual(new DefaultTheme().StickerTape, day);
        pencil.IsDark = true;
        Assert.NotEqual(day, pencil.StickerTape);
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Hovering_the_card_lifts_and_rotates_the_print_without_reflow()
    {
        var pencil = new PencilTheme { Animation = 0 };
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var sticker = new Sticker { Caption = "Print", Body = new TextBlock { Text = "Sketch" } };
        var card = new Card { Header = new TextBlock { Text = "Album" }, Body = sticker };
        var window = new Window { Width = 480, Height = 360, Content = card };
        window.Styles.Add(pencil);
        try
        {
            window.Show();
            var bounds = sticker.Bounds;
            var header = (TextBlock)card.Header;
            window.MouseMove(header.TranslatePoint(new Point(5, 5), window)!.Value);
            window.UpdateLayout();
            Assert.True(card.IsPointerOver);
            Assert.Contains(sticker.GetVisualDescendants().Prepend(sticker),
                visual => visual.RenderTransform?.Value is { M12: < 0, M32: < 0 });
            Assert.Equal(bounds, sticker.Bounds);
            var print = sticker.GetVisualDescendants().OfType<Grid>().First();
            var lift = print.RenderTransform!.Value.M32;
            pencil.BaseSize = 1.5;
            using var resized = window.CaptureRenderedFrame();
            window.UpdateLayout();
            Assert.True(print.RenderTransform!.Value.M32 < lift, $"before {lift} after {print.RenderTransform!.Value.M32} token {pencil.StickerLift.Value.M32} hovered {card.IsPointerOver}");
            window.MouseMove(new Point(-10, -10));
            Assert.DoesNotContain(sticker.GetVisualDescendants().Prepend(sticker),
                visual => visual.RenderTransform?.Value is { M12: < 0, M32: < 0 });
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("Tier", "Unit")]
    public void Every_gallery_preview_tracks_page_mode(bool usePencil)
    {
        var pencil = new PencilTheme();
        var standard = new DefaultTheme();
        DefaultTheme active = usePencil ? pencil : standard;
        using var context = new ThemeContext(active, restorePreviousOnDispose: true);
        var window = new WidgetLibrary.Views.MainWindow
        {
            Width = 1440, Height = 960, DataContext = new WidgetLibrary.ViewModels.MainWindowViewModel(context, pencil, standard, new IntroTimeline())
        };
        window.Styles.Add(active);
        try
        {
            window.Show();
            var previews = window.GetVisualDescendants().OfType<PreviewWindow>().ToArray();
            Assert.Equal(6, previews.Length);
            foreach (var dark in new[] { false, true, false })
            {
                active.IsDark = dark;
                window.UpdateLayout();
                foreach (var preview in previews)
                {
                    var panel = preview.GetVisualDescendants().OfType<Border>().First(b => b.Child is ContentControl);
                    Assert.Equal(active.SurfaceDefault, Assert.IsAssignableFrom<ISolidColorBrush>(panel.Background).Color);
                }
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void A_layer_can_be_replaced_or_removed_without_disturbing_content()
    {
        var button = new Button();
        var panel = new Panel { Children = { button } };
        var window = new Window { Content = new Border { Child = panel } };
        try
        {
            window.Show();
            var paper = new PaperGrid();
            var marker = new PencilTrail();
            Layers.SetUnderlay(panel, paper);
            Layers.SetOverlay(panel, marker);
            Assert.Equal(new Control[] { paper, button, marker }, panel.Children.ToArray());
            Assert.False(paper.IsHitTestVisible);
            Assert.False(marker.IsHitTestVisible);
            var replacement = new PencilTrail();
            Layers.SetOverlay(panel, replacement);
            Assert.Null(marker.Parent);
            Assert.Same(replacement, panel.Children.Last());
            Layers.SetUnderlay(panel, null);
            Layers.SetOverlay(panel, null);
            Assert.Same(button, Assert.Single(panel.Children));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(false, 1440, 960)]
    [InlineData(true, 1440, 960)]
    [InlineData(true, 390, 844)]
    [Trait("Tier", "Unit")]
    public void Workshop_buttons_resize_the_active_theme_and_keep_the_controls_in_view(bool usePencil, int width, int height)
    {
        var pencil = new PencilTheme();
        var standard = new DefaultTheme();
        DefaultTheme active = usePencil ? pencil : standard;
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var model = new WidgetLibrary.ViewModels.MainWindowViewModel(context, pencil, standard, new IntroTimeline());
        if (!usePencil)
            model.CompareCommand.Execute(null);
        var window = new WidgetLibrary.Views.MainWindow { Width = width, Height = height, DataContext = model };
        window.Styles.Add(pencil);
        Assert.True(pencil.TryGetResource(typeof(Window), null, out var windowTheme));
        window.Theme = Assert.IsType<Avalonia.Styling.ControlTheme>(windowTheme);
        try
        {
            window.Show();
            var controls = window.GetVisualDescendants().ToArray();
            var page = controls.OfType<ScrollViewer>().First();
            var settings = controls.OfType<WidgetLibrary.Views.Sections.ScaleSettings>().Single();
            var buttons = settings.GetVisualDescendants().OfType<Button>().ToArray();
            var sample = controls.OfType<Button>().Single(b => b.Command == model.NextCommand);
            var home = controls.OfType<Button>().Single(b => Avalonia.Automation.AutomationProperties.GetName(b) == "AngelSix home");
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            page.ScrollToEnd();
            window.UpdateLayout();
            var originalSize = window.Bounds.Size;
            var homeHeight = home.Bounds.Height;
            var font = sample.FontSize;
            var initial = sample.Bounds.Height;
            void Press(int index)
            {
                buttons[index].Command!.Execute(buttons[index].CommandParameter);
                Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
            }

            Press(2);
            Assert.Equal(1.125, active.BaseSize);
            Assert.True(sample.FontSize > font, $"font {font} to {sample.FontSize} home {homeHeight} to {home.Bounds.Height} button {initial} to {sample.Bounds.Height}");
            Assert.True(sample.Bounds.Height > initial);
            Assert.True(home.Bounds.Height > homeHeight);
            Assert.Equal(originalSize, window.Bounds.Size);
            Assert.InRange(buttons[2].TranslatePoint(default, page)!.Value.Y, 0, page.Bounds.Height - buttons[2].Bounds.Height);
            for (var step = 0; step < 3; step++)
            {
                Press(2);
                Assert.Equal(originalSize, window.Bounds.Size);
                Assert.InRange(buttons[2].TranslatePoint(default, page)!.Value.Y, 0, page.Bounds.Height - buttons[2].Bounds.Height);
            }
            var menu = controls.OfType<Expander>().Single();
            var toggle = controls.OfType<ToggleSwitch>().Single();
            Assert.True(menu.TranslatePoint(new Point(menu.Bounds.Width, 0), window)!.Value.X <= width);
            Assert.True(toggle.TranslatePoint(new Point(toggle.Bounds.Width, 0), window)!.Value.X <= width);
            Assert.Equal(1.5, active.BaseSize);
            Assert.Equal(font * 1.5, sample.FontSize, 2);
            for (var step = 0; step < 3; step++)
                Press(0);
            model.CompareCommand.Execute(null);
            window.UpdateLayout();
            Assert.Equal(1.125, ((DefaultTheme)context.Active).BaseSize);
            Press(0);
            Assert.Equal(1, ((DefaultTheme)context.Active).BaseSize);
            Press(0);
            Assert.Equal(0.875, ((DefaultTheme)context.Active).BaseSize);
            Press(1);
            Assert.Equal(1, ((DefaultTheme)context.Active).BaseSize);
            Assert.Equal(1, model.Scale);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void A_new_palette_starts_a_fresh_stroke()
    {
        var paper = new Panel { Background = Brushes.White };
        var theme = new PencilTheme();
        var trail = new PencilTrail(new StrokeClock()) { Palette = theme.Illustration };
        Layers.SetOverlay(paper, trail);
        var window = new Window { Width = 300, Height = 180, Content = paper };
        try
        {
            window.Show();
            window.MouseMove(new Point(40, 80));
            window.MouseMove(new Point(100, 80));
            var centre = paper.TranslatePoint(new Point(150, 80), window)!.Value;
            int Pixel()
            {
                using var frame = window.CaptureRenderedFrame()!;
                using var pixels = frame.Lock();
                return System.Runtime.InteropServices.Marshal.ReadInt32(pixels.Address,
                    (int)centre.Y * pixels.RowBytes + (int)centre.X * 4);
            }
            var blank = Pixel();
            theme.IsDark = true;
            trail.Palette = theme.Illustration;
            window.MouseMove(new Point(200, 80));
            Assert.Equal(blank, Pixel());
            window.MouseMove(new Point(80, 80));
            Assert.NotEqual(blank, Pixel());
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void Palette_keeps_the_callers_context_and_updates_the_choice_and_command_together()
    {
        var pencil = new PencilTheme();
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var model = new WidgetLibrary.ViewModels.MainWindowViewModel(context, pencil, new DefaultTheme(), new IntroTimeline());
        var palette = new ButtonPalette { DataContext = model };
        var window = new Window { Width = 540, Height = 180, Content = palette };
        try
        {
            window.Show();
            Assert.Empty(palette.GetVisualDescendants().OfType<Button>());
            palette.Command = model.NextCommand;
            palette.Choices = [model.Samples[1]];
            window.UpdateLayout();
            var button = Assert.Single(palette.GetVisualDescendants().OfType<Button>());
            Assert.Equal("Save", button.Content);
            Assert.Same(model.NextCommand, button.Command);
            Assert.Same(button, button.CommandParameter);

            palette.Command = model.ResetCommand;
            palette.Choices = [model.Samples[4]];
            window.UpdateLayout();
            button = Assert.Single(palette.GetVisualDescendants().OfType<Button>());
            Assert.Equal("Remove", button.Content);
            Assert.Same(model.ResetCommand, button.Command);
            Assert.Same(model, palette.DataContext);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void A_feature_card_uses_its_callers_model_and_both_actions()
    {
        var pencil = new PencilTheme();
        using var context = new ThemeContext(pencil, restorePreviousOnDispose: true);
        var model = new WidgetLibrary.ViewModels.MainWindowViewModel(context, pencil, new DefaultTheme(), new IntroTimeline());
        var card = new FeatureCard { DataContext = model.Features[1] };
        var window = new Window { Width = 540, Height = 480, Content = card };
        try
        {
            window.Show();
            var buttons = card.GetVisualDescendants().OfType<Button>().ToArray();
            Assert.Equal(2, buttons.Length);
            Assert.Same(model.CompareCommand, buttons[0].Command);
            Assert.Same(WidgetLibrary.Navigation.SectionLink.Guide, buttons[1].Command);
            card.DataContext = model.Features[2];
            window.UpdateLayout();
            Assert.Same(WidgetLibrary.Navigation.SectionLink.Workshop, buttons[0].Command);
            Assert.Same(buttons[0], buttons[0].CommandParameter);
            Assert.DoesNotContain(card.GetVisualDescendants().OfType<TextBlock>(), text => text.Text == "Type");
        }
        finally
        {
            window.Close();
        }
    }
}

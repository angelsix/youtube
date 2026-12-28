using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using Xunit;

namespace AvaloniaThemeLab.Tests;

/// <summary>The theme's app-wide rules (the ones a ControlTheme cannot hold) live in DefaultThemeStyles.axaml, the XAML half of the DefaultThemeStyles class an app includes.</summary>
public sealed class DefaultThemeStylesTests
{
    [AvaloniaFact]
    public void An_app_page_takes_the_themes_clip_setting()
    {
        // Under the theme's default WebRenderStyle, ControlClipToBounds is false.
        var page = new AppPage { Content = new TextBlock { Text = "Page" } };
        var window = new Window { Content = page, Width = 400, Height = 200 };
        TestTheme.With(t => { t.WebRenderStyle = true; });
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();

            Assert.False(page.ClipToBounds, "A UserControl page still clips: it did not take ControlClipToBounds (false under WebRenderStyle)");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void A_tabbed_page_squares_the_corners_that_meet_its_strip()
    {
        // TabPlacement=Top: the hosted page's top pair meets the strip and squares; the bottom pair keeps the radius.
        var page = new ContentPage { Header = "Home", Content = new TextBlock { Text = "Home" } };
        var tabs = new TabbedPage { TabPlacement = TabPlacement.Top, ItemsSource = new[] { page } };
        var window = new Window { Content = tabs, Width = 600, Height = 400 };
        TestTheme.With(null);
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();

            var corners = page.CornerRadius;
            Assert.True(corners.TopLeft == 0 && corners.TopRight == 0, $"Top corners should be square, were {corners}");
            Assert.True(corners.BottomLeft > 0 && corners.BottomRight > 0, $"Bottom corners should keep the theme radius, were {corners}");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void A_bound_card_shadow_follows_the_brand_settings()
    {
        var theme = Assert.IsType<BrandTheme>(TestTheme.With(null));
        var border = new Border();
        using var binding = border.Bind(Border.BoxShadowProperty, new Binding(nameof(BrandTheme.CardShadow)) { Source = theme });

        Assert.Equal(1, border.BoxShadow.Count);
        Assert.Equal(25, border.BoxShadow[0].Blur);
        Assert.Equal(4, border.BoxShadow[0].Spread);
        Assert.Equal(Colors.White, border.BoxShadow[0].Color);

        theme.CardShadowBlur = 12;
        Assert.Equal(12, border.BoxShadow[0].Blur);
        Assert.Equal(4, border.BoxShadow[0].Spread);

        theme.CardShadowSpread = 7;
        Assert.Equal(7, border.BoxShadow[0].Spread);

        theme.CardShadowColor = Colors.Black;
        Assert.Equal(Colors.Black, border.BoxShadow[0].Color);

        theme.ResetToDefaults();
        Assert.Equal(1, border.BoxShadow.Count);
        Assert.Equal(25, border.BoxShadow[0].Blur);
        Assert.Equal(4, border.BoxShadow[0].Spread);
        Assert.Equal(Colors.White, border.BoxShadow[0].Color);
    }

    [AvaloniaFact]
    [Trait("Tier", "Unit")]
    public void A_derived_theme_can_set_the_dark_seeds()
    {
        var theme = new DarkSeedTheme { IsDark = true };

        Assert.Equal(Color.Parse("#A8B8C8"), theme.NeutralSeed);
        Assert.Equal(Color.Parse("#102030"), theme.SurfaceSeed);

        theme.AccentNeutralDarkSeed = Color.Parse("#B9A8C7");
        theme.AccentSurfaceDarkSeed = Color.Parse("#302010");

        Assert.Equal(Color.Parse("#B9A8C7"), theme.NeutralSeed);
        Assert.Equal(Color.Parse("#302010"), theme.SurfaceSeed);

        theme.IsDark = false;
        Assert.Equal(Color.Parse("#2E2E2E"), theme.NeutralSeed);
        Assert.Equal(Color.Parse("#FDFDFD"), theme.SurfaceSeed);
    }

    private sealed class DarkSeedTheme : DefaultTheme
    {
        public DarkSeedTheme()
        {
            AccentNeutralDarkSeed = Color.Parse("#A8B8C8");
            AccentSurfaceDarkSeed = Color.Parse("#102030");
        }
    }

    /// <summary>An app's own page: a UserControl subclass, as every page in an app is.</summary>
    private sealed class AppPage : UserControl;
}

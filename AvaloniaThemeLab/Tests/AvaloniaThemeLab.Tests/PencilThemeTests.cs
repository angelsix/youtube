using System.Runtime.InteropServices;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AvaloniaThemeLab.Tests;

[Theme(FallbackHue = "Neutral")]
public partial class CustomPencilTheme : PencilTheme
{
    public override Color HeadingInk => EffectiveIsDark ? Color.Parse("#7FA6D6") : Color.Parse("#2B4C7E");

    public override Color CardFill => EffectiveIsDark ? Color.Parse("#1F2630") : Color.Parse("#EEF3FA");
}

[Trait("Tier", "Unit")]
public sealed class PencilThemeTests
{
    [AvaloniaFact]
    public void An_expander_created_under_pencil_follows_the_restored_gallery_theme()
    {
        var original = ThemeContext.Resolver!();
        var expander = new Expander { Header = "Guide" };
        var window = new Window { Content = expander };
        try
        {
            using (TestTheme.Activate(new PencilTheme(), out _))
            {
                window.Show();
                Assert.Same(original, ThemeContext.Resolver!());
            }

            Assert.Same(TestTheme.Current, original.Active);
            TestTheme.Current.BaseSize = 2;
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            var header = expander.GetVisualDescendants().OfType<ToggleButton>().Single(b => b.Name == "ExpanderHeader");
            Assert.Equal(32, header.Padding.Left);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Pencil_subclass_overrides_tokens_and_renders_distinct_light_and_dark_frames()
    {
        var custom = new CustomPencilTheme();
        var stock = new PencilTheme();

        Assert.Equal(Color.Parse("#2B4C7E"), custom.HeadingInk);
        Assert.Equal(Color.Parse("#EEF3FA"), custom.CardFill);
        Assert.NotEqual(stock.HeadingInk, custom.HeadingInk);
        Assert.NotEqual(stock.CardFill, custom.CardFill);
        Assert.True(custom.AutoHideScrollBars);
        Assert.Contains("Fraunces", custom.HeadingFontFamily.Name, StringComparison.Ordinal);
        Assert.Equal(Color.Parse("#F8F2E4"), custom.PaperWash);

        var (customLightPixels, customLightEyebrow, customLightCard, customLightFont) = CaptureThemeScene(custom, isDark: false);
        var (stockLightPixels, _, _, _) = CaptureThemeScene(stock, isDark: false);
        var (customDarkPixels, customDarkEyebrow, customDarkCard, _) = CaptureThemeScene(custom, isDark: true);

        Assert.Equal(Color.Parse("#2B4C7E"), customLightEyebrow);
        Assert.Equal(Color.Parse("#EEF3FA"), customLightCard);
        Assert.Contains("Fraunces", customLightFont, StringComparison.Ordinal);

        Assert.Equal(Color.Parse("#7FA6D6"), customDarkEyebrow);
        Assert.Equal(Color.Parse("#1F2630"), customDarkCard);
        Assert.NotEqual(Color.Parse("#F8F2E4"), custom.PaperWash);

        Assert.True(DistinctColorCount(customLightPixels) >= 8);
        Assert.True(DistinctColorCount(customDarkPixels) >= 8);
        Assert.True(MeanLuminance(customLightPixels) > 0.70);
        Assert.True(MeanLuminance(customDarkPixels) < 0.30);
        Assert.True(DifferenceRatio(customLightPixels, stockLightPixels) > 0.05);
        Assert.True(DifferenceRatio(customLightPixels, customDarkPixels) > 0.50);
    }

    [AvaloniaTheory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void Default_and_Pencil_themes_render_expected_light_and_dark_frames(bool usePencil, bool isDark)
    {
        DefaultTheme theme = usePencil ? new PencilTheme() : new DefaultTheme();
        var (pixels, eyebrowColor, cardColor, headingFont) = CaptureThemeScene(theme, isDark);

        Assert.True(DistinctColorCount(pixels) >= 8);

        var frameLuminance = MeanLuminance(pixels);
        var cardLuminance = RelativeLuminance(cardColor);
        if (isDark)
        {
            Assert.True(frameLuminance < 0.30);
            Assert.True(cardLuminance < 0.30);
        }
        else
        {
            Assert.True(frameLuminance > 0.70);
            Assert.True(cardLuminance > 0.70);
        }

        if (usePencil)
        {
            Assert.Contains("Fraunces", headingFont, StringComparison.Ordinal);
            if (!isDark)
            {
                Assert.True(cardColor.R > cardColor.B);
                Assert.Equal(Color.Parse("#8C3D2C"), eyebrowColor);
            }
        }
        else
        {
            Assert.Contains("Inter", headingFont, StringComparison.Ordinal);
            if (!isDark)
                Assert.True(Math.Abs(cardColor.R - cardColor.B) <= 4);
        }
    }

    [AvaloniaFact]
    public void Default_and_Pencil_light_and_dark_frames_are_pairwise_distinct()
    {
        var (defaultLight, _, _, _) = CaptureThemeScene(new DefaultTheme(), isDark: false);
        var (defaultDark, _, _, _) = CaptureThemeScene(new DefaultTheme(), isDark: true);
        var (pencilLight, _, _, _) = CaptureThemeScene(new PencilTheme(), isDark: false);
        var (pencilDark, _, _, _) = CaptureThemeScene(new PencilTheme(), isDark: true);

        Assert.True(DifferenceRatio(defaultLight, defaultDark) > 0.50);
        Assert.True(DifferenceRatio(pencilLight, pencilDark) > 0.50);
        Assert.True(DifferenceRatio(defaultLight, pencilLight) > 0.20);
        Assert.True(DifferenceRatio(defaultDark, pencilDark) > 0.20);
    }

    private static (uint[] Pixels, Color EyebrowColor, Color CardColor, string HeadingFont) CaptureThemeScene(DefaultTheme theme, bool isDark)
    {
        theme.IsDark = isDark;
        using var themeScope = TestTheme.Activate(theme, out _);

        var heading = new HeadingBlock
        {
            Eyebrow = "THEME",
            Title = "Render check",
            Description = "Card body"
        };

        var card = new Card
        {
            Margin = new Thickness(24),
            Header = heading,
            Body = new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    new TextBox { Text = "Sample" },
                    new CheckBox { Content = "Option", IsChecked = true }
                }
            },
            Footer = new Button { Content = "Apply" }
        };

        var window = new Window
        {
            Width = 640,
            Height = 420,
            Content = card
        };
        window.Styles.Add(theme);
        if (theme.TryGetResource(typeof(Window), null, out var windowTheme) && windowTheme is Avalonia.Styling.ControlTheme controlTheme)
            window.Theme = controlTheme;

        try
        {
            window.Show();
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();

            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
            Assert.Equal(640, frame!.PixelSize.Width);
            Assert.Equal(420, frame.PixelSize.Height);

            var headingBlocks = heading.GetVisualDescendants().OfType<TextBlock>().ToArray();
            Assert.Equal(3, headingBlocks.Length);
            var eyebrowColor = Assert.IsAssignableFrom<ISolidColorBrush>(headingBlocks[0].Foreground).Color;
            var headingFont = headingBlocks[1].FontFamily.Name;

            var cardBorder = card.GetVisualDescendants().OfType<Border>().First();
            var cardColor = Assert.IsAssignableFrom<ISolidColorBrush>(cardBorder.Background).Color;

            return (SampleGrid(frame), eyebrowColor, cardColor, headingFont);
        }
        finally
        {
            window.Close();
            window.Styles.Remove(theme);
        }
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
            {
                samples[index++] = unchecked((uint)Marshal.ReadInt32(locked.Address, rowOffset + x * 4));
            }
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

    private static double RelativeLuminance(Color color) =>
        (0.2126 * color.R + 0.7152 * color.G + 0.0722 * color.B) / 255.0;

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
}

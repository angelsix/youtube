using System;
using System.IO;
using System.Text.RegularExpressions;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Svg.Skia;
using Avalonia.VisualTree;

namespace AvaloniaThemeLab.WidgetLibrary.Controls;

/// <summary>Preserve the site's vector paths, hatching and opacity while resolving its inks from the theme.</summary>
public sealed class ThemedLogo : Image
{
    private string? _svg;
    private ScrollViewer? _page;

    public static readonly StyledProperty<IllustrationPalette> PaletteProperty =
        AvaloniaProperty.Register<ThemedLogo, IllustrationPalette>(nameof(Palette));

    public string Asset { get; set; } = "avares://AvaloniaThemeLab.WidgetLibrary/Assets/graphite.svg";
    public IllustrationPalette Palette { get => GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }

    static ThemedLogo() => PaletteProperty.Changed.AddClassHandler<ThemedLogo>((logo, _) => logo.ApplyPalette());

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _page = this.FindAncestorOfType<ScrollViewer>();
        if (_page != null)
            _page.ScrollChanged += OnScroll;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_page != null)
            _page.ScrollChanged -= OnScroll;
        _page = null;
        CacheMode = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void OnScroll(object? sender, ScrollChangedEventArgs e)
    {
        if (e.ViewportDelta != default)
            CacheMode = null;
        else if (e.OffsetDelta != default && CacheMode is null)
            CacheMode = new BitmapCache();
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        using var input = new StreamReader(AssetLoader.Open(new Uri(Asset)));
        _svg = input.ReadToEnd();
        ApplyPalette();
    }

    private void ApplyPalette()
    {
        if (_svg is null)
            return;

        var (warm, cool, ink, paper, dark) = Palette;
        var markup = Regex.Replace(_svg, "#[0-9a-f]{6}", match =>
        {
            var colour = match.Value switch
            {
                "#242c26" => ink,
                "#fcf7ec" => paper,
                "#dce3d4" => SaturationRamp.Mix(cool[-3], paper, dark ? 0.44 : 0.80),
                "#f0d8c8" => SaturationRamp.Mix(warm[-2], paper, dark ? 0.44 : 0.82),
                "#4e5941" => cool[0],
                "#3c4c3a" => cool[2],
                "#46543d" => cool[-2],
                "#8c3d2c" => warm[0],
                "#a64b35" => warm[2],
                _ => throw new InvalidDataException($"Unknown logo ink {match.Value}")
            };
            return $"#{colour.R:X2}{colour.G:X2}{colour.B:X2}";
        });
        // Changing the SVG alone can leave the previous palette on the retained layer.
        CacheMode = null;
        Source = new SvgImage { Source = SvgSource.LoadFromSvg(markup) };
    }
}

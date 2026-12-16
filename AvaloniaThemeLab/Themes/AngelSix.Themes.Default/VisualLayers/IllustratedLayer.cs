using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>Shared theme input for paper, ink and interactive drawing layers.</summary>
public abstract class IllustratedLayer : Control
{
    public static readonly StyledProperty<IllustrationPalette> PaletteProperty =
        AvaloniaProperty.Register<IllustratedLayer, IllustrationPalette>(nameof(Palette));

    public IllustrationPalette Palette
    {
        get => GetValue(PaletteProperty);
        set => SetValue(PaletteProperty, value);
    }

    static IllustratedLayer()
    {
        AffectsRender<IllustratedLayer>(PaletteProperty);
        PaletteProperty.Changed.AddClassHandler<IllustratedLayer>((layer, _) => layer.OnPaletteChanged());
    }

    protected virtual void OnPaletteChanged() { }
}

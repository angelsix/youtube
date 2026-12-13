using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using Avalonia.Media;

namespace AvaloniaThemeLab.ThemePlayground;

/// <summary>An end-user theme living downstream of the theme library.</summary>
[Theme(FallbackHue = "Neutral")]
public partial class BrandTheme : DefaultTheme
{
    [AccentHue, ColorRamp(HueAware = true)] public virtual Color AccentBrand => Color.Parse("#7C4DFF");

    [Observable]
    [NotifyPropertyChangedFor(nameof(CardShadow))]
    public partial double CardShadowBlur { get; set; } = 25;

    [Observable]
    [NotifyPropertyChangedFor(nameof(CardShadow))]
    public partial int CardShadowSpread { get; set; } = 4;

    [Observable]
    [NotifyPropertyChangedFor(nameof(CardShadow))]
    public partial Color CardShadowColor { get; set; } = Colors.White;

    public BoxShadows CardShadow => new(new BoxShadow
    {
        Blur = CardShadowBlur,
        Spread = CardShadowSpread,
        Color = CardShadowColor,
    });
}

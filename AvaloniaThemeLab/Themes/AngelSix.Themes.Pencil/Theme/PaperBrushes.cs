using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Media;

namespace AngelSix.Themes.Pencil;

public sealed partial class PencilTheme
{
    #region Properties

    public override IBrush IntroPaper => new RadialGradientBrush
    {
        Center = new RelativePoint(0.5, 0.45, RelativeUnit.Relative),
        GradientOrigin = new RelativePoint(0.5, 0.45, RelativeUnit.Relative),
        RadiusX = new RelativeScalar(0.65, RelativeUnit.Relative),
        RadiusY = new RelativeScalar(0.55, RelativeUnit.Relative),
        GradientStops = [new GradientStop(CardFill, 0), new GradientStop(SurfaceDefault, 1)]
    };

    public override FontFamily CaptionFontFamily { get; } = new("avares://AngelSix.Themes.Pencil/Fonts#Fraunces Caption");
    public override Color BodyInk => EffectiveIsDark ? Shade(0.78) : Color.Parse("#554E41");
    public override Color TitleInk => EffectiveIsDark ? Shade(0.97) : AccentNeutral;
    public override Color ButtonLine => EffectiveIsDark ? PageRule : Color.Parse("#8D7B61");
    public override Color FrameLine => EffectiveIsDark ? Shade(0.40) : Color.Parse("#BCA888");
    public override Color HeaderFill => EffectiveIsDark ? AccentNeutral : Color.Parse("#F7F1E5");

    public override BoxShadows ActionShadow => new(
        new BoxShadow { OffsetY = ThicknessMdDouble, Color = Color.FromArgb(69, ButtonLine.R, ButtonLine.G, ButtonLine.B) },
        [new BoxShadow { IsInset = true, OffsetY = ThicknessSmDouble, Color = Color.Parse("#88FFFFFF") }]);

    public override IllustrationPalette Illustration
    {
        get
        {
            var warm = EffectiveIsDark ? HeadingInk : AccentPrimary;
            var cool = EffectiveIsDark ? SaturationRamp.Mix(AccentSuccess, AccentSurface, 0.58) : AccentSuccess;
            var palette = new IllustrationPalette(new(warm), new(cool), TitleInk, CardFill, EffectiveIsDark);
            return EffectiveIsDark ? palette : palette with
            {
                Sheet = Color.Parse("#E9DDC6"),
                Outline = Color.Parse("#B5A17E"),
                Fold = Color.Parse("#D3BF9D")
            };
        }
    }

    private Color Paper => EffectiveIsDark ? Shade(0.03) : Color.Parse("#F5ECDB");
    private Color Ring => EffectiveIsDark ? Shade(0.11) : Color.Parse("#ECE2CF");

    public override IBrush IllustrationPaper => new RadialGradientBrush
    {
        Center = RelativePoint.Center,
        GradientOrigin = RelativePoint.Center,
        RadiusX = new RelativeScalar(0.077, RelativeUnit.Relative),
        RadiusY = new RelativeScalar(0.09, RelativeUnit.Relative),
        SpreadMethod = GradientSpreadMethod.Repeat,
        GradientStops =
        [
            new GradientStop(Paper, 0),
            new GradientStop(Paper, 0.65),
            new GradientStop(Ring, 0.69),
            new GradientStop(Ring, 0.73),
            new GradientStop(Paper, 0.77),
            new GradientStop(Paper, 1)
        ]
    };

    #endregion Properties
}

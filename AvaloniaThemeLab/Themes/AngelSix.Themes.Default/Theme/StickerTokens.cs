using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Transformation;

namespace AngelSix.Themes.Default;

public partial class DefaultTheme
{
    #region Properties

    public virtual Color StickerTape => WithAlpha(SaturationRamp.Mix(AccentPrimary, CardFill, 0.55), 180);
    public virtual double StickerAngle => -2.4;
    public virtual ITransform StickerLift => TransformOperations.Parse(
        FormattableString.Invariant($"translateY({-ThicknessLgDouble}px) rotate(-1.5deg)"));

    public virtual IBrush StickerTexture => Stripe(SaturationRamp.Mix(StickerTape, CardFill, 0.36), StickerTape,
        new Point(SpacingMd, ThicknessSmDouble), 0.25);
    public virtual IBrush StickerEnds => Stripe(WithAlpha(ButtonLine, 120), Colors.Transparent, new Point(0, SpacingMd), 0.5);
    public virtual BoxShadows TapeShadow => new(new BoxShadow
    {
        OffsetY = ThicknessSmDouble, Blur = ThicknessMdDouble, Color = WithAlpha(TitleInk, 36)
    });

    #endregion Properties

    #region Methods

    protected static Color WithAlpha(Color colour, byte alpha) => Color.FromArgb(alpha, colour.R, colour.G, colour.B);

    private static LinearGradientBrush Stripe(Color first, Color second, Point repeat, double split) => new()
    {
        StartPoint = new RelativePoint(default, RelativeUnit.Absolute),
        EndPoint = new RelativePoint(repeat, RelativeUnit.Absolute),
        SpreadMethod = GradientSpreadMethod.Repeat,
        GradientStops = [new GradientStop(first, 0), new GradientStop(first, split),
                         new GradientStop(second, split), new GradientStop(second, 1)]
    };

    #endregion Methods
}

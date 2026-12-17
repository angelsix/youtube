using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>Ten steps either side of a seed at constant hue and lightness.</summary>
public readonly record struct SaturationRamp(Color Seed)
{
    #region Properties

    public Color this[int step]
    {
        get
        {
            if (step is < -10 or > 10)
                throw new ArgumentOutOfRangeException(nameof(step));
            if (step == 0)
                return Seed;

            var hsl = Seed.ToHsl();
            var saturation = hsl.S + step * (step < 0 ? hsl.S : 1 - hsl.S) / 10;
            return new HslColor(hsl.A, hsl.H, saturation, hsl.L).ToRgb();
        }
    }

    #endregion Properties

    #region Methods

    public static Color Mix(Color a, Color b, double amount)
    {
        byte Blend(byte from, byte to) => (byte)Math.Round(from + (to - from) * Math.Clamp(amount, 0, 1));
        return Color.FromArgb(Blend(a.A, b.A), Blend(a.R, b.R), Blend(a.G, b.G), Blend(a.B, b.B));
    }

    #endregion Methods
}

/// <summary>Two accent ramps, the foreground and the paper a drawing sits on.</summary>
public readonly record struct IllustrationPalette(SaturationRamp Primary, SaturationRamp Secondary,
    Color Ink, Color Paper, bool Dark)
{
    #region Properties

    public Color GridLine { get; init; } = Color.FromArgb(14, Ink.R, Ink.G, Ink.B);
    public Color GridDot { get; init; } = Color.FromArgb(28, Ink.R, Ink.G, Ink.B);
    public double TrailOpacity { get; init; } = 0.62;
    public double OverlayOpacity { get; init; } = 0.32;
    public Color Sheet { get; init; } = Paper;
    public Color Outline { get; init; } = SaturationRamp.Mix(Paper, Ink, 0.3);
    public Color Fold { get; init; } = SaturationRamp.Mix(Paper, Ink, 0.24);

    #endregion Properties
}

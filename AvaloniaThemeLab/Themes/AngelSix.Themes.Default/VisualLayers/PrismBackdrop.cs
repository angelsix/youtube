using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>Original geometric prism facets and multi-point ambient glows driven by the active theme's accent hue.</summary>
public sealed partial class PrismBackdrop : InteractiveLayer
{
    #region Fields

    private Point? _pointer;
    private double _energy;
    private Color _primary;
    private Color _secondary;
    private Color _facetStroke;

    // Original geometric prism shards positioned around the canvas margins.
    private static readonly Point[][] Facets =
    [
        [new(0.00, 0.00), new(0.26, 0.00), new(0.14, 0.34), new(0.00, 0.24)],
        [new(0.26, 0.00), new(0.54, 0.00), new(0.38, 0.18), new(0.14, 0.34)],
        [new(0.76, 0.00), new(1.00, 0.00), new(1.00, 0.32), new(0.84, 0.22)],
        [new(0.84, 0.22), new(1.00, 0.32), new(1.00, 0.72), new(0.88, 0.56)],
        [new(0.00, 0.66), new(0.18, 0.76), new(0.28, 1.00), new(0.00, 1.00)],
        [new(0.72, 1.00), new(0.88, 0.56), new(1.00, 0.72), new(1.00, 1.00)]
    ];

    #endregion Fields

    #region Properties

    /// <summary>Active accent hue name tinting the prism glows and facets live.</summary>
    [Styled(AffectsRender = true)]
    public partial string? AccentName { get; set; }

    #endregion Properties

    #region Constructors

    public PrismBackdrop() : this(TimeProvider.System) { }

    public PrismBackdrop(TimeProvider clock) : base(clock) { }

    #endregion Constructors

    #region Methods

    private void OnAccentNameChanged() => ResolveColors();

    protected override void OnPaletteChanged()
    {
        Stop();
        ResolveColors();
    }

    private void ResolveColors()
    {
        var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
        _primary = ResolveAccentSeed(theme, AccentName) ?? Palette.Primary[0];
        // Turn the active accent hue +38 degrees on the wheel so the partner glow always harmonises with the chosen accent.
        var hsl = _primary.ToHsl();
        _secondary = new HslColor(hsl.A, (hsl.H + 38.0) % 360.0, hsl.S, hsl.L).ToRgb();
        _facetStroke = Palette.Dark
            ? Color.FromArgb(28, _primary.R, _primary.G, _primary.B)
            : Color.FromArgb(20, _primary.R, _primary.G, _primary.B);
    }

    private static Color? ResolveAccentSeed(DefaultTheme theme, string? name) => name switch
    {
        "Primary" => theme.AccentPrimary,
        "Success" => theme.AccentSuccess,
        "Warning" => theme.AccentWarning,
        "Favourite" => theme.AccentFavourite,
        "Error" => theme.AccentError,
        "Info" => theme.AccentInfo,
        "Destructive" => theme.AccentDestructive,
        "Subtle" => theme.AccentSubtle,
        "Neutral" => theme.AccentPrimary,
        _ => null
    };

    protected override void MoveTo(Point point, PointerEventArgs args)
    {
        if (args.Pointer.Type == PointerType.Touch || _pointer == point)
            return;
        _pointer = point;
        Animate();
    }

    protected override void LeaveSurface()
    {
        if (_pointer is null)
            return;
        _pointer = null;
        Animate();
    }

    protected override void ResetMotion()
    {
        _pointer = null;
        _energy = 0;
        InvalidateVisual();
    }

    protected override bool Advance(double seconds)
    {
        var target = _pointer is not null ? 1.0 : 0.0;
        _energy += (target - _energy) * Math.Min(1.0, seconds * 7.0);
        if (Math.Abs(_energy - target) < 0.005)
        {
            _energy = target;
            return false;
        }
        return true;
    }

    public override void Render(DrawingContext context)
    {
        if (Bounds.Width <= 1 || Bounds.Height <= 1)
            return;

        ResolveColors();
        var area = new Rect(Bounds.Size);
        using var clip = context.PushClip(area);

        var isDark = Palette.Dark;
        var mid = SaturationRamp.Mix(_primary, _secondary, 0.45);

        // Soft multi-point overlapping ambient glows following the active accent hue.
        DrawGlow(context, area, 0.14, 0.16, 0.48, 0.56, _primary, isDark ? (byte)76 : (byte)34);
        DrawGlow(context, area, 0.58, 0.10, 0.42, 0.36, mid, isDark ? (byte)42 : (byte)20);
        DrawGlow(context, area, 0.12, 0.86, 0.40, 0.46, _secondary, isDark ? (byte)58 : (byte)26);
        DrawGlow(context, area, 0.88, 0.62, 0.46, 0.54, _secondary, isDark ? (byte)52 : (byte)22);

        // Subtle translucent geometric prism facets around the margins.
        var pen = new Pen(new SolidColorBrush(_facetStroke), 1.0);
        for (var f = 0; f < Facets.Length; f++)
        {
            var poly = Facets[f];
            var geo = new StreamGeometry();
            using (var g = geo.Open())
            {
                for (var i = 0; i < poly.Length; i++)
                {
                    var pt = new Point(poly[i].X * Bounds.Width, poly[i].Y * Bounds.Height);
                    if (i == 0) g.BeginFigure(pt, true);
                    else g.LineTo(pt);
                }
                g.EndFigure(true);
            }

            var fillColor = f % 2 == 0 ? _primary : _secondary;
            var fillAlpha = isDark ? (byte)(10 + (f % 3) * 4) : (byte)(7 + (f % 3) * 3);
            context.DrawGeometry(new SolidColorBrush(Color.FromArgb(fillAlpha, fillColor.R, fillColor.G, fillColor.B)), pen, geo);
        }

        // Gentle pointer-reactive prism shimmer.
        if (_pointer is { } p && _energy > 0.01)
        {
            var cx = p.X / Bounds.Width;
            var cy = p.Y / Bounds.Height;
            DrawGlow(context, area, cx, cy, 0.20, 0.24, _primary, (byte)(_energy * (isDark ? 28 : 16)));
        }
    }

    private static void DrawGlow(DrawingContext context, Rect area, double cx, double cy, double rx, double ry, Color color, byte alpha)
    {
        var brush = new RadialGradientBrush
        {
            Center = new RelativePoint(cx, cy, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(cx, cy, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(rx, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(ry, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(Color.FromArgb(alpha, color.R, color.G, color.B), 0.0),
                new GradientStop(Color.FromArgb((byte)(alpha * 0.42), color.R, color.G, color.B), 0.50),
                new GradientStop(Colors.Transparent, 1.0)
            ]
        };
        context.FillRectangle(brush, area);
    }

    #endregion Methods
}

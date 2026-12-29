using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;

namespace AngelSix.Themes.Default;

/// <summary>Generic, reusable animated ambient backdrop that extrudes injected SVG polygon/coordinate-list contours into a deterministic, slowly rotating 3D-tilted parallax vector scene driven by theme colours.</summary>
public sealed partial class VectorBackdrop : InteractiveLayer
{
    #region Types

    private readonly record struct Vec3(double X, double Y, double Z);

    private readonly record struct Poly3(Vec3[] Vertices, bool UseSecondary, double BaseAlpha);

    private readonly record struct PlacedShape(
        Poly3[] Polygons,
        double CenterX,
        double CenterY,
        double Scale,
        double SpeedY,
        double SpeedX,
        double Phase);

    #endregion Types

    #region Fields

    /// <summary>Default analogous hue spread in degrees shared between backdrop and glass partner glows.</summary>
    public const double DefaultHueSpread = 22.0;

    /// <summary>Built-in 6-sided faceted crystal silhouette extruded into a closed 3D bipyramid when no custom <see cref="ShapeData"/> is supplied.</summary>
    public const string DefaultCrystalSvg =
        "<svg viewBox='0 0 100 100'><polygon points='50,4 86,28 92,62 50,96 14,72 8,36'/></svg>";

    /// <summary>Sample hexagonal SVG silhouette extruded into a closed 3D crystal.</summary>
    public const string HexagonSvg =
        "<svg viewBox='0 0 100 100'><polygon points='50,4 90,27 90,73 50,96 10,73 10,27'/></svg>";

    /// <summary>Sample 4-sided diamond SVG silhouette extruded into a closed 3D octahedron.</summary>
    public const string DiamondSvg =
        "<svg viewBox='0 0 100 100'><polygon points='50,4 94,50 50,96 6,50'/></svg>";

    private static readonly Regex polygonPointsRegex = new(@"points\s*=\s*[""']([^""']+)[""']", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex pathDataRegex = new(@"\bd\s*=\s*[""']([^""']+)[""']", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex numberRegex = new(@"[-+]?(?:\d+\.?\d*|\.\d+)(?:[eE][-+]?\d+)?", RegexOptions.Compiled);

    private readonly TimeProvider _clock;
    private readonly SolidColorBrush _reusableFill = new();
    private readonly SolidColorBrush _reusableStroke = new();
    private readonly Pen _reusablePen;
    private TopLevel? _topLevel;
    private DispatcherTimer? _ambientTimer;
    private long _lastTick;
    private double _elapsedSeconds;
    private Point _targetPointer = new(0.5, 0.5);
    private Point _smoothPointer = new(0.5, 0.5);
    private bool _pointerInside;
    private double _pointerEnergy;
    private Color _primary;
    private Color _secondary;
    private Color _highlight;
    private bool _colorsResolved;
    private bool _isAttached;
    private PlacedShape[] _shapes = [];

    #endregion Fields

    #region Properties

    /// <summary>Injected SVG polygon markup or coordinate-pair list to extrude into an animated 3D ambient backdrop.</summary>
    [Styled(AffectsRender = true, Default = DefaultCrystalSvg)]
    public partial string? ShapeData { get; set; }

    /// <summary>Active accent hue name tinting the vector shapes and volumetric glows live.</summary>
    [Styled(AffectsRender = true)]
    public partial string? AccentName { get; set; }

    /// <summary>Deterministic layout seed so identical SVG + seed always produce the same balanced composition.</summary>
    [Styled(AffectsRender = true, Default = 42)]
    public partial int Seed { get; set; }

    /// <summary>Number of floating instances placed around the viewport margins.</summary>
    [Styled(AffectsRender = true, Default = 4)]
    public partial int InstanceCount { get; set; }

    /// <summary>Analogous hue spread in degrees between the primary accent and partner glow.</summary>
    [Styled(AffectsRender = true, Default = DefaultHueSpread)]
    public partial double HueSpread { get; set; }

    /// <summary>Animation speed multiplier (0 disables ambient motion while keeping deterministic layout).</summary>
    [Styled(AffectsRender = true, Default = 1.0)]
    public partial double MotionSpeed { get; set; }

    /// <summary>Whether the soft cursor-following glow and 3D camera tilt react to pointer movement.</summary>
    [Styled(AffectsRender = true, Default = false)]
    public partial bool EnablePointerGlow { get; set; }

    #endregion Properties

    #region Constructors

    public VectorBackdrop() : this(TimeProvider.System) { }

    public VectorBackdrop(TimeProvider clock) : base(clock)
    {
        _clock = clock;
        _reusablePen = new Pen(_reusableStroke, 1.0, lineJoin: PenLineJoin.Round);
        AttachedToVisualTree += OnBackdropAttached;
        DetachedFromVisualTree += OnBackdropDetached;
        RebuildScene();
    }

    #endregion Constructors

    #region Methods

    private void OnShapeDataChanged() => RebuildScene();
    private void OnSeedChanged() => RebuildScene();
    private void OnInstanceCountChanged() => RebuildScene();
    private void OnAccentNameChanged() => ResolveColors();
    private void OnHueSpreadChanged() => ResolveColors();
    private void OnMotionSpeedChanged() => UpdateTimerState();

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsVisibleProperty)
            UpdateTimerState();
    }

    protected override void OnPaletteChanged()
    {
        ResolveColors();
        InvalidateVisual();
    }

    private void OnEnablePointerGlowChanged() => SyncPointerSubscriptions();

    private void OnBackdropAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        _isAttached = true;
        _topLevel = TopLevel.GetTopLevel(this);
        SyncPointerSubscriptions();

        ResolveColors();
        UpdateTimerState();
    }

    private void OnBackdropDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        _isAttached = false;
        StopAmbientTimer();

        if (_topLevel is not null)
        {
            _topLevel.PointerMoved -= OnWindowPointerMoved;
            _topLevel.PointerExited -= OnWindowPointerExited;
            _topLevel = null;
        }
    }

    private void SyncPointerSubscriptions()
    {
        if (_topLevel is null)
            return;

        _topLevel.PointerMoved -= OnWindowPointerMoved;
        _topLevel.PointerExited -= OnWindowPointerExited;
        if (_isAttached && EnablePointerGlow)
        {
            _topLevel.PointerMoved += OnWindowPointerMoved;
            _topLevel.PointerExited += OnWindowPointerExited;
        }
        else
        {
            _pointerInside = false;
            _pointerEnergy = 0;
        }
    }

    private void UpdateTimerState()
    {
        var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
        var shouldRun = _isAttached && IsVisible && theme.Animation > 0 && MotionSpeed > 0;
        if (!shouldRun)
        {
            StopAmbientTimer();
            return;
        }

        _lastTick = _clock.GetTimestamp();
        // Gentle 10fps ambient drift keeps GPU backdrop-blur compositing cool and hover-responsive on all GPUs.
        _ambientTimer ??= new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _ambientTimer.Tick -= OnAmbientTick;
        _ambientTimer.Tick += OnAmbientTick;
        if (!_ambientTimer.IsEnabled)
            _ambientTimer.Start();
    }

    private void StopAmbientTimer()
    {
        if (_ambientTimer is not null)
        {
            _ambientTimer.Stop();
            _ambientTimer.Tick -= OnAmbientTick;
        }
    }

    private void OnWindowPointerMoved(object? sender, PointerEventArgs e)
    {
        if (e.Pointer.Type == PointerType.Touch || Bounds.Width <= 1 || Bounds.Height <= 1)
            return;

        var pos = e.GetPosition(this);
        _targetPointer = new Point(
            Math.Clamp(pos.X / Bounds.Width, 0.0, 1.0),
            Math.Clamp(pos.Y / Bounds.Height, 0.0, 1.0));
        _pointerInside = true;
    }

    private void OnWindowPointerExited(object? sender, PointerEventArgs e) => _pointerInside = false;

    private void OnAmbientTick(object? sender, EventArgs e)
    {
        if (!IsVisible)
        {
            StopAmbientTimer();
            return;
        }

        if (Bounds.Width <= 1 || Bounds.Height <= 1)
            return;

        var now = _clock.GetTimestamp();
        var dt = Math.Clamp((now - _lastTick) / (double)_clock.TimestampFrequency, 0.0, 0.06);
        _lastTick = now;

        _elapsedSeconds += dt * Math.Max(0, MotionSpeed);

        var damp = 1.0 - Math.Exp(-dt * 14.0);
        _smoothPointer = new Point(
            _smoothPointer.X + (_targetPointer.X - _smoothPointer.X) * damp,
            _smoothPointer.Y + (_targetPointer.Y - _smoothPointer.Y) * damp);

        var targetEnergy = EnablePointerGlow && _pointerInside ? 1.0 : 0.0;
        _pointerEnergy += (targetEnergy - _pointerEnergy) * (1.0 - Math.Exp(-dt * 6.0));

        InvalidateVisual();
    }

    protected override void MoveTo(Point point, PointerEventArgs args) { }
    protected override void LeaveSurface() { }
    protected override bool Advance(double seconds) => false;

    protected override void ResetMotion()
    {
        _elapsedSeconds = 0;
        _pointerInside = false;
        _pointerEnergy = 0;
        _targetPointer = new Point(0.5, 0.5);
        _smoothPointer = new Point(0.5, 0.5);
        InvalidateVisual();
    }

    private void RebuildScene()
    {
        var source = string.IsNullOrWhiteSpace(ShapeData) ? DefaultCrystalSvg : ShapeData;
        var basePolys = ParseSvgPolygons(source);
        if (basePolys.Count == 0)
            basePolys = ParseSvgPolygons(DefaultCrystalSvg);

        // Deterministic hash from Seed + ShapeData so the same SVG always yields the same composition,
        // while swapping in a different SVG automatically generates a unique balanced arrangement.
        var hash = ComputeStableHash(source) ^ Seed;
        var rng = new Random(hash);

        // Well-separated corner/margin anchors so 3D polyhedra frame the UI cleanly without colliding.
        (double X, double Y, double BaseScale)[] anchors =
        [
            (0.15, 0.26, 0.35),
            (0.85, 0.22, 0.26),
            (0.80, 0.84, 0.29),
            (0.12, 0.85, 0.23),
            (0.50, 0.12, 0.20),
            (0.52, 0.90, 0.20)
        ];

        var count = Math.Clamp(InstanceCount, 1, anchors.Length);
        var shapes = new PlacedShape[count];
        for (var i = 0; i < count; i++)
        {
            var (ax, ay, bs) = anchors[i];
            var cx = Math.Clamp(ax + (rng.NextDouble() - 0.5) * 0.04, 0.08, 0.92);
            var cy = Math.Clamp(ay + (rng.NextDouble() - 0.5) * 0.04, 0.08, 0.92);
            var scale = bs * (0.92 + rng.NextDouble() * 0.16);
            var dirY = i % 2 == 0 ? 1.0 : -1.0;
            var speedY = dirY * (0.09 + rng.NextDouble() * 0.05);
            var speedX = (rng.NextDouble() - 0.5) * 0.10;
            var phase = rng.NextDouble() * Math.PI * 2.0;

            // Extrude every parsed 2D SVG contour into a water-tight closed 3D faceted crystal/bipyramid
            // (shared equatorial ring + front & back 3D apices) so edges never intersect or flatten out.
            var facets = new List<Poly3>();
            foreach (var contour in basePolys)
            {
                if (contour.Length < 3)
                    continue;

                double sumX = 0, sumY = 0;
                foreach (var pt in contour) { sumX += pt.X; sumY += pt.Y; }
                var midX = sumX / contour.Length;
                var midY = sumY / contour.Length;

                var apexFront = new Vec3(midX, midY, 0.82);
                var apexBack = new Vec3(midX, midY, -0.82);
                var ring = new Vec3[contour.Length];
                for (var k = 0; k < contour.Length; k++)
                {
                    var rimZ = (k % 2 == 0 ? 1 : -1) * 0.14;
                    ring[k] = new Vec3(contour[k].X, contour[k].Y, rimZ);
                }

                for (var k = 0; k < ring.Length; k++)
                {
                    var a = ring[k];
                    var b = ring[(k + 1) % ring.Length];
                    facets.Add(new Poly3([apexFront, a, b], k % 2 == 1, 0.84 + (k % 3) * 0.06));
                    facets.Add(new Poly3([apexBack, b, a], k % 2 == 0, 0.80 + (k % 3) * 0.06));
                }
            }

            shapes[i] = new PlacedShape([.. facets], cx, cy, scale, speedY, speedX, phase);
        }

        _shapes = shapes;
        InvalidateVisual();
    }

    private static List<Point[]> ParseSvgPolygons(string svg)
    {
        var raw = new List<Point[]>();

        // 1. Extract <polygon points="x1,y1 x2,y2 ..."/>
        foreach (Match m in polygonPointsRegex.Matches(svg))
        {
            var pts = ParseNumberPairs(m.Groups[1].Value);
            if (pts.Length >= 3)
                raw.Add(pts);
        }

        // 2. Extract <path d="..."/> or raw coordinate string
        var pathMatches = pathDataRegex.Matches(svg);
        if (pathMatches.Count > 0)
        {
            foreach (Match m in pathMatches)
            {
                var pts = ParsePathPoints(m.Groups[1].Value);
                if (pts.Length >= 3)
                    raw.Add(pts);
            }
        }
        else if (raw.Count == 0)
        {
            var pts = ParsePathPoints(svg);
            if (pts.Length >= 3)
                raw.Add(pts);
        }

        if (raw.Count == 0)
            return raw;

        // Normalize all parsed vertices into [-1, 1] centered at (0, 0) so any SVG viewBox scales cleanly.
        double minX = double.PositiveInfinity, maxX = double.NegativeInfinity;
        double minY = double.PositiveInfinity, maxY = double.NegativeInfinity;
        foreach (var poly in raw)
        {
            foreach (var p in poly)
            {
                if (p.X < minX) minX = p.X;
                if (p.X > maxX) maxX = p.X;
                if (p.Y < minY) minY = p.Y;
                if (p.Y > maxY) maxY = p.Y;
            }
        }

        var cx = (minX + maxX) * 0.5;
        var cy = (minY + maxY) * 0.5;
        var halfExtent = Math.Max(1e-4, Math.Max(maxX - minX, maxY - minY) * 0.5);

        var normalized = new List<Point[]>(raw.Count);
        foreach (var poly in raw)
        {
            var np = new Point[poly.Length];
            for (var i = 0; i < poly.Length; i++)
                np[i] = new Point((poly[i].X - cx) / halfExtent, (poly[i].Y - cy) / halfExtent);
            normalized.Add(np);
        }

        return normalized;
    }

    private static Point[] ParseNumberPairs(string text)
    {
        var matches = numberRegex.Matches(text);
        var count = matches.Count / 2;
        var pts = new Point[count];
        for (var i = 0; i < count; i++)
        {
            var x = double.Parse(matches[i * 2].Value, CultureInfo.InvariantCulture);
            var y = double.Parse(matches[i * 2 + 1].Value, CultureInfo.InvariantCulture);
            pts[i] = new Point(x, y);
        }
        return pts;
    }

    private static Point[] ParsePathPoints(string pathData)
    {
        var pts = new List<Point>();
        var matches = numberRegex.Matches(pathData);
        for (var i = 0; i + 1 < matches.Count; i += 2)
        {
            if (double.TryParse(matches[i].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var x) &&
                double.TryParse(matches[i + 1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var y))
            {
                pts.Add(new Point(x, y));
            }
        }
        return [.. pts];
    }

    private static int ComputeStableHash(string text)
    {
        unchecked
        {
            var h = 2166136261u;
            foreach (var c in text)
                h = (h ^ c) * 16777619u;
            return (int)h;
        }
    }

    private void ResolveColors()
    {
        var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
        _primary = ResolveAccentSeed(theme, AccentName) ?? Palette.Primary[0];
        var hsl = _primary.ToHsl();
        _secondary = new HslColor(hsl.A, (hsl.H + HueSpread + 360.0) % 360.0, hsl.S, hsl.L).ToRgb();
        _highlight = Palette.Dark ? theme.TitleInk : theme.SurfaceDefault;
        _colorsResolved = true;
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
        "Neutral" => theme.AccentNeutral,
        _ => null
    };

    public override void Render(DrawingContext context)
    {
        if (Bounds.Width <= 1 || Bounds.Height <= 1)
            return;

        if (!_colorsResolved)
            ResolveColors();
        if (_shapes.Length == 0)
            RebuildScene();

        var area = new Rect(Bounds.Size);
        using var clip = context.PushClip(area);

        var isDark = Palette.Dark;
        var mid = SaturationRamp.Mix(_primary, _secondary, 0.45);
        var t = _elapsedSeconds;

        var dx1 = Math.Sin(t * 0.22) * 0.04;
        var dy1 = Math.Cos(t * 0.18) * 0.04;
        var dx2 = Math.Cos(t * 0.19 + 1.4) * 0.05;
        var dy2 = Math.Sin(t * 0.16 + 0.9) * 0.04;

        DrawSoftBloom(context, area, 0.14 + dx1, 0.18 + dy1, 0.50, 0.58, _primary, isDark ? (byte)76 : (byte)34);
        DrawSoftBloom(context, area, 0.56 - dx1, 0.12 + dy2, 0.44, 0.38, mid, isDark ? (byte)42 : (byte)20);
        DrawSoftBloom(context, area, 0.14 + dx2, 0.86 - dy1, 0.42, 0.48, _secondary, isDark ? (byte)58 : (byte)26);
        DrawSoftBloom(context, area, 0.86 - dx2, 0.64 + dy2, 0.48, 0.56, _secondary, isDark ? (byte)54 : (byte)24);

        if (_pointerEnergy > 0.01)
        {
            DrawSoftBloom(context, area, _smoothPointer.X, _smoothPointer.Y, 0.44, 0.46, _primary, (byte)(_pointerEnergy * (isDark ? 36 : 18)));
            DrawSoftBloom(context, area, _smoothPointer.X, _smoothPointer.Y, 0.26, 0.28, _secondary, (byte)(_pointerEnergy * (isDark ? 20 : 10)));
        }

        var tiltX = (_smoothPointer.Y - 0.5) * 0.32 * _pointerEnergy;
        var tiltY = (_smoothPointer.X - 0.5) * 0.38 * _pointerEnergy;

        var lightX = (_smoothPointer.X - 0.5) * 1.4;
        var lightY = (_smoothPointer.Y - 0.5) * 1.4;
        var lightLen = Math.Sqrt(lightX * lightX + lightY * lightY + 1.0);
        var lightDir = new Vec3(lightX / lightLen, lightY / lightLen, -1.0 / lightLen);

        var minDim = Math.Min(Bounds.Width, Bounds.Height);
        foreach (var shape in _shapes)
            RenderShape(context, shape, t, tiltX, tiltY, lightDir, minDim, isDark);
    }

    private void RenderShape(DrawingContext context, PlacedShape shape, double t, double tiltX, double tiltY, Vec3 lightDir, double minDim, bool isDark)
    {
        var ay = t * shape.SpeedY + shape.Phase + tiltY;
        var ax = Math.Sin(t * shape.SpeedX + shape.Phase) * 0.35 + 0.22 + tiltX;
        var az = Math.Cos(t * 0.07 + shape.Phase) * 0.18;

        var cx = shape.CenterX * Bounds.Width;
        var cy = shape.CenterY * Bounds.Height;
        var scale = shape.Scale * minDim;
        const double camDist = 3.8;

        var ordered = new (Poly3 Poly, Vec3[] Transformed, Point[] Projected, double AvgZ)[shape.Polygons.Length];
        for (var i = 0; i < shape.Polygons.Length; i++)
        {
            var poly = shape.Polygons[i];
            var transformed = new Vec3[poly.Vertices.Length];
            var projected = new Point[poly.Vertices.Length];
            double zSum = 0;

            for (var k = 0; k < poly.Vertices.Length; k++)
            {
                var v = Rotate(poly.Vertices[k], ax, ay, az);
                transformed[k] = v;
                zSum += v.Z;
                var persp = camDist / (camDist + v.Z);
                projected[k] = new Point(cx + v.X * scale * persp, cy + v.Y * scale * persp);
            }

            ordered[i] = (poly, transformed, projected, zSum / poly.Vertices.Length);
        }

        Array.Sort(ordered, static (a, b) => b.AvgZ.CompareTo(a.AvgZ));

        foreach (var (poly, transformed, projected, _) in ordered)
        {
            if (transformed.Length < 3)
                continue;

            var v0 = transformed[0];
            var v1 = transformed[1];
            var v2 = transformed[2];
            var e1 = new Vec3(v1.X - v0.X, v1.Y - v0.Y, v1.Z - v0.Z);
            var e2 = new Vec3(v2.X - v0.X, v2.Y - v0.Y, v2.Z - v0.Z);
            var nx = e1.Y * e2.Z - e1.Z * e2.Y;
            var ny = e1.Z * e2.X - e1.X * e2.Z;
            var nz = e1.X * e2.Y - e1.Y * e2.X;
            var nLen = Math.Sqrt(nx * nx + ny * ny + nz * nz);
            if (nLen <= 1e-6)
                continue;
            nx /= nLen; ny /= nLen; nz /= nLen;

            var ndotl = Math.Abs(nx * lightDir.X + ny * lightDir.Y + nz * lightDir.Z);
            var baseColor = poly.UseSecondary ? _secondary : _primary;
            var shaded = SaturationRamp.Mix(baseColor, _highlight, ndotl * 0.28);

            var fillAlpha = (byte)Math.Clamp((isDark ? 18 : 12) + ndotl * (isDark ? 34 : 20) * poly.BaseAlpha, 10, 68);
            var strokeAlpha = (byte)Math.Clamp((isDark ? 34 : 22) + ndotl * (isDark ? 56 : 34), 18, 96);

            var geo = new StreamGeometry();
            using (var g = geo.Open())
            {
                g.BeginFigure(projected[0], true);
                for (var k = 1; k < projected.Length; k++)
                    g.LineTo(projected[k]);
                g.EndFigure(true);
            }

            _reusableFill.Color = Color.FromArgb(fillAlpha, shaded.R, shaded.G, shaded.B);
            _reusableStroke.Color = Color.FromArgb(strokeAlpha, shaded.R, shaded.G, shaded.B);
            context.DrawGeometry(_reusableFill, _reusablePen, geo);
        }
    }

    private static Vec3 Rotate(Vec3 v, double ax, double ay, double az)
    {
        var cosY = Math.Cos(ay);
        var sinY = Math.Sin(ay);
        var x1 = v.X * cosY + v.Z * sinY;
        var z1 = -v.X * sinY + v.Z * cosY;

        var cosX = Math.Cos(ax);
        var sinX = Math.Sin(ax);
        var y2 = v.Y * cosX - z1 * sinX;
        var z2 = v.Y * sinX + z1 * cosX;

        var cosZ = Math.Cos(az);
        var sinZ = Math.Sin(az);
        var x3 = x1 * cosZ - y2 * sinZ;
        var y3 = x1 * sinZ + y2 * cosZ;

        return new Vec3(x3, y3, z2);
    }

    private static void DrawSoftBloom(DrawingContext context, Rect area, double cx, double cy, double rx, double ry, Color color, byte alpha)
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
                new GradientStop(Color.FromArgb((byte)(alpha * 0.62), color.R, color.G, color.B), 0.30),
                new GradientStop(Color.FromArgb((byte)(alpha * 0.22), color.R, color.G, color.B), 0.65),
                new GradientStop(Colors.Transparent, 1.0)
            ]
        };
        context.FillRectangle(brush, area);
    }

    #endregion Methods
}
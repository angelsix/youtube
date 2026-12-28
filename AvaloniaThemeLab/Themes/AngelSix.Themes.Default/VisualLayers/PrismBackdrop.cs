using System.Diagnostics;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;

namespace AngelSix.Themes.Default;

/// <summary>Slowly rotating 3D faceted crystal/prism scene with smooth window-wide pointer parallax and volumetric ambient glows.</summary>
public sealed partial class PrismBackdrop : InteractiveLayer
{
    #region Types

    private readonly record struct Vec3(double X, double Y, double Z);

    private readonly record struct Face3(int[] Indices, bool UseSecondary, double BaseAlpha);

    private readonly record struct MeshInstance(
        Vec3[] Vertices,
        Face3[] Faces,
        double CenterX,
        double CenterY,
        double Scale,
        double SpeedY,
        double SpeedX,
        double Phase);

    #endregion Types

    #region Fields

    // Elongated 3D crystal prism (bipyramid) vertices
    private static readonly Vec3[] CrystalVertices =
    [
        new(0, -1.35, 0),
        new(0.85, -0.15, 0.35),
        new(0.35, -0.15, 0.85),
        new(-0.75, 0.10, 0.55),
        new(-0.85, 0.15, -0.35),
        new(-0.25, -0.10, -0.85),
        new(0.65, 0.15, -0.60),
        new(0, 1.35, 0)
    ];

    private static readonly Face3[] CrystalFaces =
    [
        new([0, 1, 2], false, 1.0),
        new([0, 2, 3], true, 0.85),
        new([0, 3, 4], false, 0.90),
        new([0, 4, 5], true, 0.78),
        new([0, 5, 6], false, 0.95),
        new([0, 6, 1], true, 0.88),
        new([7, 2, 1], true, 0.82),
        new([7, 3, 2], false, 0.95),
        new([7, 4, 3], true, 0.76),
        new([7, 5, 4], false, 0.90),
        new([7, 6, 5], true, 0.84),
        new([7, 1, 6], false, 0.92)
    ];

    // Secondary floating diamond shard vertices
    private static readonly Vec3[] ShardVertices =
    [
        new(0, -1.10, 0),
        new(0.95, 0.0, 0.0),
        new(0.0, 0.0, 0.95),
        new(-0.95, 0.0, 0.0),
        new(0.0, 0.0, -0.95),
        new(0, 1.10, 0)
    ];

    private static readonly Face3[] ShardFaces =
    [
        new([0, 1, 2], true, 0.95),
        new([0, 2, 3], false, 0.80),
        new([0, 3, 4], true, 0.88),
        new([0, 4, 1], false, 0.75),
        new([5, 2, 1], false, 0.85),
        new([5, 3, 2], true, 0.92),
        new([5, 4, 3], false, 0.78),
        new([5, 1, 4], true, 0.86)
    ];

    private static readonly MeshInstance[] Meshes =
    [
        // Large hero prism behind the glass sidebar / top-left
        new(CrystalVertices, CrystalFaces, 0.16, 0.28, 0.36, 0.13, 0.06, 0.4),
        // Mid-right floating shard catching light behind main cards
        new(ShardVertices, ShardFaces, 0.84, 0.24, 0.26, -0.10, 0.08, 1.7),
        // Subtle lower-right prism balancing the composition
        new(CrystalVertices, CrystalFaces, 0.78, 0.82, 0.29, 0.09, -0.05, 3.1),
        // Subtle lower-left shard behind the Appearance footer
        new(ShardVertices, ShardFaces, 0.12, 0.84, 0.22, -0.14, -0.07, 4.5)
    ];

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

    #endregion Fields

    #region Properties

    /// <summary>Active accent hue name tinting the 3D prism scene and volumetric glows live.</summary>
    [Styled(AffectsRender = true)]
    public partial string? AccentName { get; set; }

    #endregion Properties

    #region Constructors

    public PrismBackdrop() : this(TimeProvider.System) { }

    public PrismBackdrop(TimeProvider clock) : base(clock)
    {
        AttachedToVisualTree += OnPrismAttached;
        DetachedFromVisualTree += OnPrismDetached;
    }

    #endregion Constructors

    #region Methods

    private void OnAccentNameChanged() => ResolveColors();

    protected override void OnPaletteChanged()
    {
        ResolveColors();
        InvalidateVisual();
    }

    private void OnPrismAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        _topLevel = TopLevel.GetTopLevel(this);
        if (_topLevel is not null)
        {
            _topLevel.PointerMoved += OnWindowPointerMoved;
            _topLevel.PointerExited += OnWindowPointerExited;
        }

        _lastTick = Stopwatch.GetTimestamp();
        var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
        if (theme.Animation > 0)
        {
            _ambientTimer ??= new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
            _ambientTimer.Tick -= OnAmbientTick;
            _ambientTimer.Tick += OnAmbientTick;
            _ambientTimer.Start();
        }
    }

    private void OnPrismDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (_ambientTimer is not null)
        {
            _ambientTimer.Stop();
            _ambientTimer.Tick -= OnAmbientTick;
        }

        if (_topLevel is not null)
        {
            _topLevel.PointerMoved -= OnWindowPointerMoved;
            _topLevel.PointerExited -= OnWindowPointerExited;
            _topLevel = null;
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
        if (!IsVisible || Bounds.Width <= 1 || Bounds.Height <= 1)
            return;

        var now = Stopwatch.GetTimestamp();
        var dt = Math.Clamp((now - _lastTick) / (double)Stopwatch.Frequency, 0.0, 0.06);
        _lastTick = now;

        _elapsedSeconds += dt;

        // Silky-smooth damped pointer tracking across the whole window (never jumps or cuts out at gaps).
        var damp = 1.0 - Math.Exp(-dt * 5.5);
        _smoothPointer = new Point(
            _smoothPointer.X + (_targetPointer.X - _smoothPointer.X) * damp,
            _smoothPointer.Y + (_targetPointer.Y - _smoothPointer.Y) * damp);

        var targetEnergy = _pointerInside ? 1.0 : 0.0;
        _pointerEnergy += (targetEnergy - _pointerEnergy) * (1.0 - Math.Exp(-dt * 3.5));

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

    private void ResolveColors()
    {
        var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
        _primary = ResolveAccentSeed(theme, AccentName) ?? Palette.Primary[0];
        // Tight +22 degree analogous harmony so background crystals and foreground controls always blend naturally.
        var hsl = _primary.ToHsl();
        _secondary = new HslColor(hsl.A, (hsl.H + 22.0) % 360.0, hsl.S, hsl.L).ToRgb();
        _highlight = Palette.Dark ? theme.TitleInk : theme.SurfaceDefault;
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

    public override void Render(DrawingContext context)
    {
        if (Bounds.Width <= 1 || Bounds.Height <= 1)
            return;

        ResolveColors();
        var area = new Rect(Bounds.Size);
        using var clip = context.PushClip(area);

        var isDark = Palette.Dark;
        var mid = SaturationRamp.Mix(_primary, _secondary, 0.45);
        var t = _elapsedSeconds;

        // Gentle orbital drift on the ambient glows so the entire canvas breathes subtly.
        var dx1 = Math.Sin(t * 0.22) * 0.04;
        var dy1 = Math.Cos(t * 0.18) * 0.04;
        var dx2 = Math.Cos(t * 0.19 + 1.4) * 0.05;
        var dy2 = Math.Sin(t * 0.16 + 0.9) * 0.04;

        DrawSoftBloom(context, area, 0.14 + dx1, 0.18 + dy1, 0.50, 0.58, _primary, isDark ? (byte)76 : (byte)34);
        DrawSoftBloom(context, area, 0.56 - dx1, 0.12 + dy2, 0.44, 0.38, mid, isDark ? (byte)42 : (byte)20);
        DrawSoftBloom(context, area, 0.14 + dx2, 0.86 - dy1, 0.42, 0.48, _secondary, isDark ? (byte)58 : (byte)26);
        DrawSoftBloom(context, area, 0.86 - dx2, 0.64 + dy2, 0.48, 0.56, _secondary, isDark ? (byte)54 : (byte)24);

        // Wide, ultra-soft feathered pointer bloom (no sharp edge) that glides smoothly everywhere.
        if (_pointerEnergy > 0.01)
        {
            DrawSoftBloom(context, area, _smoothPointer.X, _smoothPointer.Y, 0.44, 0.46, _primary, (byte)(_pointerEnergy * (isDark ? 36 : 18)));
            DrawSoftBloom(context, area, _smoothPointer.X, _smoothPointer.Y, 0.26, 0.28, _secondary, (byte)(_pointerEnergy * (isDark ? 20 : 10)));
        }

        // 3D camera tilt reacts smoothly to mouse position across the whole window.
        var tiltX = (_smoothPointer.Y - 0.5) * 0.32 * _pointerEnergy;
        var tiltY = (_smoothPointer.X - 0.5) * 0.38 * _pointerEnergy;

        // Light vector shifts subtly with the cursor so 3D prism faces catch specular light as you move!
        var lightX = (_smoothPointer.X - 0.5) * 1.4;
        var lightY = (_smoothPointer.Y - 0.5) * 1.4;
        var lightLen = Math.Sqrt(lightX * lightX + lightY * lightY + 1.0);
        var lightDir = new Vec3(lightX / lightLen, lightY / lightLen, -1.0 / lightLen);

        var minDim = Math.Min(Bounds.Width, Bounds.Height);
        foreach (var mesh in Meshes)
            RenderMesh(context, mesh, t, tiltX, tiltY, lightDir, minDim, isDark);
    }

    private void RenderMesh(DrawingContext context, MeshInstance mesh, double t, double tiltX, double tiltY, Vec3 lightDir, double minDim, bool isDark)
    {
        var ay = t * mesh.SpeedY + mesh.Phase + tiltY;
        var ax = Math.Sin(t * mesh.SpeedX + mesh.Phase) * 0.35 + 0.22 + tiltX;
        var az = Math.Cos(t * 0.07 + mesh.Phase) * 0.18;

        var transformed = new Vec3[mesh.Vertices.Length];
        var projected = new Point[mesh.Vertices.Length];
        var cx = mesh.CenterX * Bounds.Width;
        var cy = mesh.CenterY * Bounds.Height;
        var scale = mesh.Scale * minDim;
        const double camDist = 3.8;

        for (var i = 0; i < mesh.Vertices.Length; i++)
        {
            var v = Rotate(mesh.Vertices[i], ax, ay, az);
            transformed[i] = v;
            var persp = camDist / (camDist + v.Z);
            projected[i] = new Point(cx + v.X * scale * persp, cy + v.Y * scale * persp);
        }

        // Painter's algorithm: sort faces back-to-front by average Z.
        var ordered = new (Face3 Face, double AvgZ)[mesh.Faces.Length];
        for (var i = 0; i < mesh.Faces.Length; i++)
        {
            var f = mesh.Faces[i];
            double zSum = 0;
            foreach (var idx in f.Indices)
                zSum += transformed[idx].Z;
            ordered[i] = (f, zSum / f.Indices.Length);
        }
        Array.Sort(ordered, static (a, b) => b.AvgZ.CompareTo(a.AvgZ));

        foreach (var (face, _) in ordered)
        {
            var v0 = transformed[face.Indices[0]];
            var v1 = transformed[face.Indices[1]];
            var v2 = transformed[face.Indices[2]];

            // Face normal for subtle 3D shading + specular catch-light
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
            var baseColor = face.UseSecondary ? _secondary : _primary;
            var shaded = SaturationRamp.Mix(baseColor, _highlight, ndotl * 0.28);

            var fillAlpha = (byte)Math.Clamp((isDark ? 18 : 12) + ndotl * (isDark ? 34 : 20) * face.BaseAlpha, 10, 68);
            var strokeAlpha = (byte)Math.Clamp((isDark ? 34 : 22) + ndotl * (isDark ? 56 : 34), 18, 96);

            var geo = new StreamGeometry();
            using (var g = geo.Open())
            {
                g.BeginFigure(projected[face.Indices[0]], true);
                for (var k = 1; k < face.Indices.Length; k++)
                    g.LineTo(projected[face.Indices[k]]);
                g.EndFigure(true);
            }

            var fill = new SolidColorBrush(Color.FromArgb(fillAlpha, shaded.R, shaded.G, shaded.B));
            var pen = new Pen(new SolidColorBrush(Color.FromArgb(strokeAlpha, shaded.R, shaded.G, shaded.B)), 1.0, lineJoin: PenLineJoin.Round);
            context.DrawGeometry(fill, pen, geo);
        }
    }

    private static Vec3 Rotate(Vec3 v, double ax, double ay, double az)
    {
        // Rotate Y
        var cosY = Math.Cos(ay);
        var sinY = Math.Sin(ay);
        var x1 = v.X * cosY + v.Z * sinY;
        var z1 = -v.X * sinY + v.Z * cosY;

        // Rotate X
        var cosX = Math.Cos(ax);
        var sinX = Math.Sin(ax);
        var y2 = v.Y * cosX - z1 * sinX;
        var z2 = v.Y * sinX + z1 * cosX;

        // Rotate Z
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
using Avalonia;
using Avalonia.Input;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>A viewport-sized paper grid that reacts to pointer movement behind the content.</summary>
public sealed class PaperGrid : InteractiveLayer
{
    #region Fields

    private const int Spacing = 40;
    private const double Influence = 155;
    private const double Lifetime = 1.05;

    private Pen _rule = new(Brushes.Transparent);
    private IBrush _dot = Brushes.Transparent;
    private IBrush[] _tones = [Brushes.Transparent, Brushes.Transparent, Brushes.Transparent];
    private Pen[] _pens;

    private readonly List<Fleck> _flecks = [];
    private StreamGeometry? _restingLines;
    private StreamGeometry? _restingDots;
    private Node[] _nodes = [];
    private int _columns;
    private Point? _pointer;
    private Vector _speed;
    private long _lastMove;

    #endregion Fields

    #region Constructors

    public PaperGrid() : this(TimeProvider.System) { }

    public PaperGrid(TimeProvider clock) : base(clock)
    {
        _pens = Array.ConvertAll(_tones, tone => new Pen(tone));
    }

    #endregion Constructors

    #region Methods

    protected override void OnPaletteChanged()
    {
        Stop();
        _rule = new Pen(new SolidColorBrush(Palette.GridLine));
        _dot = new SolidColorBrush(Palette.GridDot);
        _tones = [new SolidColorBrush(Palette.Ink), new SolidColorBrush(Palette.Primary[-4]), new SolidColorBrush(Palette.Secondary[-4])];
        _pens = Array.ConvertAll(_tones, tone => new Pen(tone));
    }

    protected override void MoveTo(Point point, PointerEventArgs e)
    {
        if (e.Pointer.Type == PointerType.Touch || _pointer == point)
            return;

        var now = TimeSource.GetTimestamp();
        var seconds = Math.Max(0.008, TimeSource.GetElapsedTime(_lastMove, now).TotalSeconds);
        _speed = _pointer is { } previous
            ? new Vector(Math.Clamp((point.X - previous.X) / seconds, -1400, 1400),
                         Math.Clamp((point.Y - previous.Y) / seconds, -1400, 1400))
            : new Vector(55, 55);
        _pointer = point;
        _lastMove = now;
        Animate();
    }

    protected override void ResetMotion()
    {
        if (_pointer is null && _flecks.Count == 0 && _restingLines != null)
            return;
        _pointer = null;
        _speed = default;
        _flecks.Clear();
        for (var i = 0; i < _nodes.Length; i++)
            _nodes[i] = new Node(_nodes[i].Home, _nodes[i].Tone);
        InvalidateVisual();
    }

    protected override void LeaveSurface()
    {
        if (_pointer is null)
            return;

        _pointer = null;
        _speed = default;
        Animate();
    }

    protected override bool Advance(double dt)
    {
        _speed *= Math.Exp(-10 * dt);
        for (var i = _flecks.Count - 1; i >= 0; i--)
        {
            var fleck = _flecks[i];
            fleck.Life -= dt;
            if (fleck.Life <= 0)
            {
                _flecks.RemoveAt(i);
                continue;
            }
            var pull = 1.4 * (1 - fleck.Life / Lifetime);
            Vector displacement = fleck.Home - fleck.Position;
            fleck.Velocity = (fleck.Velocity + displacement * (pull * dt)) * Math.Exp(-2.6 * dt);
            fleck.Position += fleck.Velocity * dt;
        }

        var spawned = 0;
        var moving = false;
        for (var i = 0; i < _nodes.Length; i++)
        {
            ref var node = ref _nodes[i];
            var target = 0d;
            if (_pointer is { } point)
            {
                Vector delta = node.Home - point;
                var distance = delta.Length;
                if (distance < Influence)
                {
                    var falloff = 1 - distance / Influence;
                    target = falloff * falloff;
                    var direction = delta / (distance == 0 ? 1 : distance);
                    node.Velocity += (direction * 14 + _speed * 0.036) * (target * dt * 15);
                    if (spawned < 2 && _flecks.Count < 36 && target > 0.3 && _speed.Length > 22 &&
                        (i + (int)Math.Floor(point.X + point.Y)) % 3 == 0)
                    {
                        var launch = direction * Math.Min(72, 18 + _speed.Length * 0.11) + _speed * 0.07;
                        _flecks.Add(new Fleck(node.Position, launch, _speed / _speed.Length, 1.6 + target * 1.5, _tones[node.Tone]));
                        spawned++;
                    }
                }
            }
            Vector spring = node.Home - node.Position;
            node.Velocity += (spring * 38 - node.Velocity * 7.8) * dt;
            node.Position += node.Velocity * dt;
            node.Energy += (target - node.Energy) * Math.Min(1, dt * 8.5);
            if (target == 0 && node.Energy < 0.002 && spring.Length < 0.05)
            {
                node.Position = node.Home;
                node.Velocity = default;
                node.Energy = 0;
            }
            moving |= node.Velocity.Length > 0.05 || Math.Abs(node.Energy - target) > 0.002;
        }
        return moving || _flecks.Count > 0;
    }

    public override void Render(DrawingContext context)
    {
        var cols = (int)Math.Ceiling(Bounds.Width / Spacing) + 1;
        var rows = (int)Math.Ceiling(Bounds.Height / Spacing) + 1;
        if (_columns != cols || _nodes.Length != cols * rows)
        {
            _restingLines = _restingDots = null;
            _columns = cols;
            _nodes = new Node[cols * rows];
            for (var i = 0; i < _nodes.Length; i++)
            {
                var row = i / cols;
                var col = i % cols;
                _nodes[i] = new Node(new Point(col * Spacing, row * Spacing), (row * 2 + col) % 3);
            }
            _flecks.Clear();
        }

        var area = new Rect(Bounds.Size);
        using var clip = context.PushClip(area);
        if (_pointer is { } point)
        {
            var center = new RelativePoint(point, RelativeUnit.Absolute);
            var mask = new RadialGradientBrush
            {
                Center = center,
                GradientOrigin = center,
                RadiusX = new RelativeScalar(60, RelativeUnit.Absolute),
                RadiusY = new RelativeScalar(60, RelativeUnit.Absolute),
                GradientStops = [new GradientStop(Colors.Transparent, 1d / 3), new GradientStop(Colors.Black, 1)]
            };
            using var fade = context.PushOpacityMask(mask, area);
            Draw(context);
        }
        else
            Draw(context);
    }

    private void Draw(DrawingContext context)
    {
        var resting = _pointer is null && !Animating;
        if (resting && _restingLines != null && _restingDots != null)
        {
            context.DrawGeometry(null, _rule, _restingLines);
            context.DrawGeometry(_dot, null, _restingDots);
            return;
        }

        var lines = new StreamGeometry();
        var points = new StreamGeometry();
        using (var grid = lines.Open())
        using (var dots = points.Open())
            DrawNodes(context, grid, dots);
        if (resting)
        {
            _restingLines = lines;
            _restingDots = points;
        }
        context.DrawGeometry(null, _rule, lines);
        context.DrawGeometry(_dot, null, points);

        foreach (var fleck in _flecks)
        {
            using var opacity = context.PushOpacity(fleck.Life / Lifetime * 0.48);
            context.DrawLine(fleck.Pen, fleck.Position - fleck.Half, fleck.Position + fleck.Half);
        }
    }

    private void DrawNodes(DrawingContext context, StreamGeometryContext grid, StreamGeometryContext dots)
    {
        for (var i = 0; i < _nodes.Length; i++)
        {
            var node = _nodes[i];
            if (i % _columns + 1 < _columns)
                Segment(context, grid, node, _nodes[i + 1]);
            if (i + _columns < _nodes.Length)
                Segment(context, grid, node, _nodes[i + _columns]);
            if (node.Energy < 0.04)
            {
                var start = node.Position - new Vector(0.5, 0.5);
                dots.BeginFigure(start);
                dots.LineTo(start + new Vector(1.4, 0));
                dots.LineTo(start + new Vector(1.4, 1.4));
                dots.LineTo(start + new Vector(0, 1.4));
                dots.EndFigure(true);
            }
            else
            {
                var size = 1.6 + node.Energy * 1.6;
                using var opacity = context.PushOpacity(0.16 + node.Energy * 0.36);
                context.FillRectangle(_tones[node.Tone], new Rect(node.Position.X - size / 2, node.Position.Y - size / 2, size, size));
            }
        }
    }

    private void Segment(DrawingContext context, StreamGeometryContext grid, Node node, Node next)
    {
        if (node.Energy >= 0.04)
        {
            using var opacity = context.PushOpacity(0.065 + Math.Max(node.Energy, next.Energy) * 0.2);
            context.DrawLine(_pens[node.Tone], node.Position, next.Position);
        }
        else if (next.Energy < 0.04)
        {
            grid.BeginFigure(node.Position, false);
            grid.LineTo(next.Position);
            grid.EndFigure(false);
        }
    }

    #endregion Methods

    #region Types

    private struct Node(Point home, int tone)
    {
        public readonly Point Home = home;
        public readonly int Tone = tone;
        public Point Position = home;
        public Vector Velocity;
        public double Energy;
    }

    private sealed class Fleck(Point home, Vector velocity, Vector direction, double size, IBrush ink)
    {
        public readonly Point Home = home;
        public readonly Vector Half = direction * (size * 1.4);
        public readonly Pen Pen = new(ink, Math.Max(0.9, size * 0.55), lineCap: PenLineCap.Round);
        public Point Position = home;
        public Vector Velocity = velocity;
        public double Life = Lifetime;
    }

    #endregion Types
}

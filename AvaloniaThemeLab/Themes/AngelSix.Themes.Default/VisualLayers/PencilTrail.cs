using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>Draws fading strokes over the host while leaving input available to its children.</summary>
public sealed partial class PencilTrail : InteractiveLayer
{
    #region Fields

    private readonly Queue<Stroke> _strokes = new();
    private IBrush[] _colours = [Brushes.Transparent, Brushes.Transparent, Brushes.Transparent];
    private Point? _last;
    private long _lastTime;
    private int _colour;

    #endregion Fields

    #region Properties

    [Styled(AffectsRender = true)]
    public partial bool Overlay { get; set; }

    private static TimeSpan StrokeLifetime { get; } = TimeSpan.FromMilliseconds(2200);

    #endregion Properties

    #region Constructors

    public PencilTrail() : this(TimeProvider.System) { }

    public PencilTrail(TimeProvider clock) : base(clock) { }

    #endregion Constructors

    #region Methods

    protected override void OnPaletteChanged()
    {
        Stop();
        _colours = [new SolidColorBrush(Palette.Secondary.Seed), new SolidColorBrush(Palette.Ink), new SolidColorBrush(Palette.Primary.Seed)];
    }

    protected override void LeaveSurface() => _last = null;

    protected override void ResetMotion()
    {
        _last = null;
        if (_strokes.Count == 0)
            return;

        _strokes.Clear();
        InvalidateVisual();
    }

    protected override void MoveTo(Point point, PointerEventArgs e)
    {
        if (_last is not { } from)
        {
            Start(point);
            return;
        }

        Vector delta = point - from;
        var distance = delta.Length;
        if (distance < 2.2)
            return;

        var now = TimeSource.GetTimestamp();
        var speed = distance / Math.Max(1, TimeSource.GetElapsedTime(_lastTime, now).TotalMilliseconds);
        var width = Math.Clamp(3.2 - speed * 1.1, 1.2, 3.4);
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            width = Math.Min(4.2, width * 1.25);

        var ink = _colours[_colour];
        _strokes.Enqueue(new Stroke(from, point, now, new Pen(ink, width, lineCap: PenLineCap.Round),
            new Pen(ink, Math.Max(0.7, width * 0.45), lineCap: PenLineCap.Round)));
        if (_strokes.Count > 260)
            _strokes.Dequeue();

        _last = point;
        _lastTime = now;
        Animate();
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        var area = new Rect(Bounds.Size);
        context.FillRectangle(Brushes.Transparent, area);
        var now = TimeSource.GetTimestamp();
        if (_strokes.Count == 0)
            return;

        using var clip = context.PushClip(area);
        var offset = new Vector(1.1, -0.9);
        foreach (var stroke in _strokes)
        {
            var life = Math.Clamp(1 - TimeSource.GetElapsedTime(stroke.Time, now) / StrokeLifetime, 0, 1);
            using var opacity = context.PushOpacity(life * life * (Overlay ? Palette.OverlayOpacity : Palette.TrailOpacity));
            context.DrawLine(stroke.Ink, stroke.Start, stroke.End);
            using var grain = context.PushOpacity(0.45);
            context.DrawLine(stroke.Grain, stroke.Start + offset, stroke.End + offset);
        }
    }

    private void Start(Point point)
    {
        _last = point;
        _lastTime = TimeSource.GetTimestamp();
        _colour = (_colour + 1) % _colours.Length;
    }

    protected override bool Advance(double seconds)
    {
        var now = TimeSource.GetTimestamp();
        while (_strokes.TryPeek(out var first) && TimeSource.GetElapsedTime(first.Time, now) >= StrokeLifetime)
            _strokes.Dequeue();
        if (_strokes.Count > 0)
            return true;

        _last = null;
        return false;
    }

    #endregion Methods

    #region Types

    private readonly record struct Stroke(Point Start, Point End, long Time, Pen Ink, Pen Grain);

    #endregion Types
}

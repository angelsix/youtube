using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AngelSix.Themes.Default;

/// <summary>Observes the host without taking input from its children. Requests frames only while motion remains.</summary>
public abstract class InteractiveLayer(TimeProvider clock) : IllustratedLayer
{
    #region Fields

    private Control? _host;
    private Action<TimeSpan>? _frame;
    private bool _pending;
    private long _lastFrame;

    #endregion Fields

    #region Properties

    public TimeProvider TimeSource { get; set; } = clock;

    protected bool Animating { get; private set; }

    private bool Active => IsEffectivelyVisible && IsEffectivelyEnabled && Opacity > 0;

    #endregion Properties

    #region Methods

    protected sealed override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (Parent is not Control host)
            return;

        _host = host;
        host.AddHandler(PointerMovedEvent, Move, RoutingStrategies.Bubble, true);
        host.AddHandler(PointerPressedEvent, Press, RoutingStrategies.Tunnel, true);
        host.AddHandler(PointerWheelChangedEvent, Scroll, RoutingStrategies.Tunnel, true);
        host.PointerExited += Leave;
        Action<TimeSpan>? callback = null;
        callback = _ =>
        {
            if (ReferenceEquals(callback, _frame))
                Tick();
        };
        _frame = callback;
    }

    protected sealed override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_host is { } host)
        {
            host.RemoveHandler(PointerMovedEvent, Move);
            host.RemoveHandler(PointerPressedEvent, Press);
            host.RemoveHandler(PointerWheelChangedEvent, Scroll);
            host.PointerExited -= Leave;
        }

        _host = null;
        _frame = null;
        _pending = false;
        Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected abstract void MoveTo(Point point, PointerEventArgs args);
    protected abstract void LeaveSurface();
    protected abstract void ResetMotion();
    protected abstract bool Advance(double seconds);

    private void Move(object? sender, PointerEventArgs e)
    {
        var point = e.GetPosition(this);
        if (Active && new Rect(Bounds.Size).Contains(point))
            MoveTo(point, e);
        else
            LeaveSurface();
    }

    private void Press(object? sender, PointerPressedEventArgs e)
    {
        LeaveSurface();
        Move(sender, e);
    }

    private void Leave(object? sender, PointerEventArgs e) => LeaveSurface();

    private void Scroll(object? sender, PointerWheelEventArgs e) => Stop();

    protected void Stop()
    {
        Animating = false;
        ResetMotion();
    }

    protected void Animate()
    {
        if (_frame is null || TopLevel.GetTopLevel(this) is not { } window)
            return;

        if (!Animating)
            _lastFrame = TimeSource.GetTimestamp();
        Animating = true;
        if (_pending)
            return;
        _pending = true;
        window.RequestAnimationFrame(_frame);
    }

    private void Tick()
    {
        _pending = false;
        if (!Animating)
            return;
        if (!Active)
        {
            Stop();
            return;
        }

        var now = TimeSource.GetTimestamp();
        var elapsed = TimeSource.GetElapsedTime(_lastFrame, now);
        _lastFrame = now;
        Animating = Advance(Math.Clamp(elapsed.TotalSeconds, 0.001, 0.05));
        InvalidateVisual();
        if (Animating)
            Animate();
    }

    #endregion Methods
}

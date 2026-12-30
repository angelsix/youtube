using System;
using System.Windows.Input;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AngelSix.Themes.Default;

/// <summary>Attached behavior enabling free-form drag repositioning of desktop icons hosted inside a <see cref="Canvas"/>.</summary>
public sealed partial class DesktopItemDrag
{
    #region Fields

    private static readonly AttachedProperty<DragState?> stateProperty =
        AvaloniaProperty.RegisterAttached<DesktopItemDrag, Control, DragState?>("State");

    #endregion Fields

    #region Properties

    /// <summary>Enables pointer dragging of the control (or its parent <see cref="ContentPresenter"/> inside an <see cref="ItemsControl"/>) across its host <see cref="Canvas"/>.</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<bool> EnabledProperty;

    /// <summary>Optional command invoked on double-click (so single-click can select a desktop icon while double-click opens it).</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<ICommand?> DoubleClickCommandProperty;

    /// <summary>Optional parameter passed to <see cref="DoubleClickCommandProperty"/>.</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<object?> DoubleClickParameterProperty;

    #endregion Properties

    #region Methods

    private static void OnDoubleClickCommandChanged(Control control, AvaloniaPropertyChangedEventArgs args)
    {
        control.DoubleTapped -= OnDoubleTapped;
        if (args.GetNewValue<ICommand?>() is not null)
            control.DoubleTapped += OnDoubleTapped;
    }

    private static void OnDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not Control control)
            return;

        var cmd = GetDoubleClickCommand(control);
        var param = GetDoubleClickParameter(control);
        if (cmd is not null && cmd.CanExecute(param))
        {
            cmd.Execute(param);
            e.Handled = true;
        }
    }

    private static void OnEnabledChanged(Control control, AvaloniaPropertyChangedEventArgs args)
    {
        if (args.GetNewValue<bool>())
        {
            control.AddHandler(InputElement.PointerPressedEvent, OnPointerPressed, RoutingStrategies.Tunnel);
            control.AddHandler(InputElement.PointerMovedEvent, OnPointerMoved, RoutingStrategies.Tunnel);
            control.AddHandler(InputElement.PointerReleasedEvent, OnPointerReleased, RoutingStrategies.Tunnel);
            control.PointerCaptureLost += OnPointerCaptureLost;
        }
        else
        {
            control.RemoveHandler(InputElement.PointerPressedEvent, OnPointerPressed);
            control.RemoveHandler(InputElement.PointerMovedEvent, OnPointerMoved);
            control.RemoveHandler(InputElement.PointerReleasedEvent, OnPointerReleased);
            control.PointerCaptureLost -= OnPointerCaptureLost;
            control.SetValue(stateProperty, null);
        }
    }

    private static (Control Target, Canvas Canvas)? ResolveCanvasTarget(Control control)
    {
        if (control.Parent is Canvas directCanvas)
            return (control, directCanvas);

        var presenter = control.FindAncestorOfType<ContentPresenter>();
        if (presenter?.Parent is Canvas itemsCanvas)
            return (presenter, itemsCanvas);

        return null;
    }

    private static void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Control control || !e.GetCurrentPoint(control).Properties.IsLeftButtonPressed)
            return;

        var resolved = ResolveCanvasTarget(control);
        if (resolved is null)
            return;

        var (target, canvas) = resolved.Value;
        var pos = e.GetPosition(canvas);
        var startLeft = Canvas.GetLeft(target);
        var startTop = Canvas.GetTop(target);
        if (double.IsNaN(startLeft)) startLeft = target.Bounds.X;
        if (double.IsNaN(startTop)) startTop = target.Bounds.Y;

        control.SetValue(stateProperty, new DragState(target, canvas, pos, startLeft, startTop));
    }

    private static void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (sender is not Control control)
            return;

        var state = control.GetValue(stateProperty);
        if (state is null)
            return;

        var current = e.GetPosition(state.Canvas);
        var delta = current - state.Origin;

        var threshold = 4.0 * ((ThemeContext.Resolver?.Invoke()?.Active as ThemeBase)?.BaseSize ?? 1.0);
        if (!state.Moved && (Math.Abs(delta.X) > threshold || Math.Abs(delta.Y) > threshold))
        {
            state.Moved = true;
            e.Pointer.Capture(control);
        }

        if (!state.Moved)
            return;

        var maxX = Math.Max(0, state.Canvas.Bounds.Width - state.Target.Bounds.Width);
        var maxY = Math.Max(0, state.Canvas.Bounds.Height - state.Target.Bounds.Height);
        var nextX = Math.Clamp(state.StartLeft + delta.X, 0, maxX);
        var nextY = Math.Clamp(state.StartTop + delta.Y, 0, maxY);

        // Use SetCurrentValue so TwoWay Canvas.Left/Top bindings push dragged coordinates back to the ViewModel.
        state.Target.SetCurrentValue(Canvas.LeftProperty, nextX);
        state.Target.SetCurrentValue(Canvas.TopProperty, nextY);
        e.Handled = true;
    }

    private static void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (sender is not Control control)
            return;

        var state = control.GetValue(stateProperty);
        control.SetValue(stateProperty, null);

        if (state is { Moved: true })
        {
            e.Pointer.Capture(null);
            e.Handled = true;
        }
    }

    private static void OnPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (sender is Control control)
            control.SetValue(stateProperty, null);
    }

    #endregion Methods

    #region Types

    private sealed class DragState(Control target, Canvas canvas, Point origin, double startLeft, double startTop)
    {
        public Control Target { get; } = target;
        public Canvas Canvas { get; } = canvas;
        public Point Origin { get; } = origin;
        public double StartLeft { get; } = startLeft;
        public double StartTop { get; } = startTop;
        public bool Moved { get; set; }
    }

    #endregion Types
}

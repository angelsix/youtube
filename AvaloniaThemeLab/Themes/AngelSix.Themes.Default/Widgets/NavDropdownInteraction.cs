using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Transformation;
using Avalonia.Threading;

namespace AngelSix.Themes.Default;

public partial class NavDropdown
{
    #region Fields

    private readonly DispatcherTimer _closeTimer = new() { Interval = TimeSpan.FromMilliseconds(160) };
    private readonly DispatcherTimer _dismissTimer = new();
    private bool _connected;
    private bool _openedByHover;
    private bool _pointerInTrigger;
    private bool _pointerInPopup;

    #endregion Fields

    #region Methods

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _closeTimer.Stop();
        _pointerInTrigger = false;
        _pointerInPopup = false;
        IsOpen = false;
        _dismissTimer.Stop();
        if (this.FindControl<Popup>("PART_Popup") is { } popup)
            popup.IsOpen = false;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (_connected)
            return;

        _connected = true;
        _dismissTimer.Tick += (_, _) =>
        {
            _dismissTimer.Stop();
            if (!IsOpen && this.FindControl<Popup>("PART_Popup") is { } popup)
                popup.IsOpen = false;
        };
        OnIsOpenChanged(false, IsOpen);
        _closeTimer.Tick += (_, _) =>
        {
            _closeTimer.Stop();
            if (!_pointerInTrigger && !_pointerInPopup)
                IsOpen = false;
        };

        if (this.FindControl<Button>("PART_Trigger") is { } trigger)
        {
            trigger.Click += (_, _) =>
            {
                _closeTimer.Stop();
                if (_openedByHover)
                {
                    _openedByHover = false;
                    return;
                }

                if (!IsOpen && this.FindControl<Popup>("PART_Popup") is { } menu)
                    menu.IsLightDismissEnabled = true;
                IsOpen = !IsOpen;
            };
            trigger.PointerEntered += (_, e) =>
            {
                if (e.Pointer.Type != PointerType.Mouse)
                    return;
                _pointerInTrigger = true;
                _closeTimer.Stop();
                // Hover must not put a dismiss overlay between the mouse and neighbouring links.
                if (!IsOpen && this.FindControl<Popup>("PART_Popup") is { } menu)
                {
                    _openedByHover = true;
                    menu.IsLightDismissEnabled = false;
                }
                IsOpen = true;
            };
            trigger.PointerExited += (_, e) =>
            {
                if (e.Pointer.Type != PointerType.Mouse)
                    return;
                _pointerInTrigger = false;
                var point = e.GetPosition(trigger);
                if (point.Y > trigger.Bounds.Height / 2)
                    ScheduleClose();
                else if (!_pointerInPopup)
                    IsOpen = false;
            };
        }

        if (this.FindControl<Border>("PART_MenuCard") is { } card)
        {
            card.PointerEntered += (_, e) =>
            {
                if (e.Pointer.Type != PointerType.Mouse)
                    return;
                _pointerInPopup = true;
                _closeTimer.Stop();
            };
            card.PointerExited += (_, e) =>
            {
                if (e.Pointer.Type != PointerType.Mouse)
                    return;
                _pointerInPopup = false;
                ScheduleClose();
            };
            card.AddHandler(Button.ClickEvent, (_, _) =>
            {
                _pointerInPopup = false;
                _closeTimer.Stop();
                IsOpen = false;
            }, RoutingStrategies.Bubble);
        }

        if (this.FindControl<Popup>("PART_Popup") is { } popup)
        {
            popup.Closed += (_, _) =>
            {
                _dismissTimer.Stop();
                _pointerInPopup = false;
                if (IsOpen)
                    IsOpen = false;
            };
        }
    }

    private void OnIsActiveChanged(bool previous, bool current)
        => TriggerRole = current ? ButtonRole.Current : ButtonRole.Navigation;

    private void OnIsOpenChanged(bool previous, bool current)
    {
        if (!current)
            _openedByHover = false;

        if (this.FindControl<Control>("PART_Chevron") is { } chevron)
            chevron.RenderTransform = TransformOperations.Parse(current ? "rotate(180deg)" : "rotate(0deg)");

        if (this.FindControl<Popup>("PART_Popup") is not { } popup ||
            this.FindControl<Border>("PART_MenuCard") is not { } card)
            return;

        _dismissTimer.Stop();
        card.IsHitTestVisible = current;
        if (current)
        {
            popup.IsOpen = true;
            card.Opacity = 1;
            card.RenderTransform = TransformOperations.Parse("translateY(0px) scale(1)");
        }
        else
        {
            card.Opacity = 0;
            card.RenderTransform = TransformOperations.Parse(FormattableString.Invariant($"translateY({-popup.VerticalOffset}px) scale(0.975)"));
            if (!popup.IsOpen)
                return;

            var duration = card.Transitions?.OfType<Avalonia.Animation.DoubleTransition>().FirstOrDefault()?.Duration;
            if (duration is { } delay && delay > TimeSpan.Zero)
            {
                _dismissTimer.Interval = delay;
                _dismissTimer.Start();
            }
            else
                popup.IsOpen = false;
        }
    }

    private void ScheduleClose()
    {
        _closeTimer.Stop();
        _closeTimer.Start();
    }

    #endregion Methods
}

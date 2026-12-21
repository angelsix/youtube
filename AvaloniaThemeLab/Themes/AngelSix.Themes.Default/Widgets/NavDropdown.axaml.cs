using System;
using System.Collections;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace AngelSix.Themes.Default;

/// <summary>
/// A hover- and click-triggered navigation dropdown with a compact rotating chevron
/// and an animated paper-styled popup menu (matching AngelSix.com).
/// </summary>
public partial class NavDropdown : UserControl
{
    #region Fields

    private readonly DispatcherTimer _closeTimer;
    private bool _pointerInTrigger;
    private bool _pointerInPopup;

    #endregion Fields

    #region Properties

    /// <summary>The visible menu group label.</summary>
    [Styled(Default = "")]
    public partial string Label { get; set; }

    /// <summary>True when one of the items in this group is the active page.</summary>
    [Styled]
    public partial bool IsActive { get; set; }

    /// <summary>Computed button role for the trigger label.</summary>
    [Styled(Default = ButtonRole.Navigation)]
    public partial ButtonRole TriggerRole { get; set; }

    /// <summary>Whether the dropdown popup is currently open.</summary>
    [Styled]
    public partial bool IsOpen { get; set; }

    /// <summary>Items shown inside the dropdown popup.</summary>
    [Styled]
    public partial IEnumerable? ItemsSource { get; set; }

    /// <summary>Template for rendering each dropdown item.</summary>
    [Styled]
    public partial IDataTemplate? ItemTemplate { get; set; }

    #endregion Properties

    #region Constructors

    public NavDropdown()
    {
        InitializeComponent();

        _closeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(160) };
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
                IsOpen = !IsOpen;
            };
            trigger.PointerEntered += (_, e) =>
            {
                if (e.Pointer.Type != PointerType.Mouse)
                    return;
                _pointerInTrigger = true;
                _closeTimer.Stop();
                IsOpen = true;
            };
            trigger.PointerExited += (_, e) =>
            {
                if (e.Pointer.Type != PointerType.Mouse)
                    return;
                _pointerInTrigger = false;
                ScheduleClose();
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
                _pointerInPopup = false;
                if (IsOpen)
                    IsOpen = false;
            };
        }
    }

    #endregion Constructors

    #region Methods

    private void OnIsActiveChanged(bool previous, bool current)
        => TriggerRole = current ? ButtonRole.Current : ButtonRole.Navigation;

    private void OnIsOpenChanged(bool previous, bool current)
    {
        if (this.FindControl<Control>("PART_Chevron") is { } chevron)
            chevron.RenderTransform = new RotateTransform(current ? 180 : 0);

        if (this.FindControl<Border>("PART_MenuCard") is { } card)
        {
            if (current)
            {
                card.Opacity = 0;
                card.RenderTransform = new TranslateTransform(0, -5);
                Dispatcher.UIThread.Post(() =>
                {
                    if (IsOpen)
                    {
                        card.Opacity = 1;
                        card.RenderTransform = new TranslateTransform(0, 0);
                    }
                }, DispatcherPriority.Render);
            }
            else
            {
                card.Opacity = 0;
                card.RenderTransform = new TranslateTransform(0, -5);
            }
        }
    }

    private void ScheduleClose()
    {
        _closeTimer.Stop();
        _closeTimer.Start();
    }

    #endregion Methods
}

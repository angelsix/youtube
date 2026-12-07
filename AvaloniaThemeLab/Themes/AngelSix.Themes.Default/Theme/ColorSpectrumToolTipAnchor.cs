using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AngelSix.Themes.Default;

/// <summary>
/// Keeps <see cref="ColorSpectrum"/>'s selection-marker tooltip anchored to <c>PART_SelectionEllipsePanel</c>
/// on first open, reopen, and subsequent moves inside native <see cref="PopupRoot"/> and overlay flyouts.
/// </summary>
/// <remarks>
/// Opt-in via <see cref="IsEnabledProperty"/> on <c>DefaultTheme</c>'s <c>ColorSpectrum</c> template so custom or
/// third-party <see cref="ColorSpectrum"/> templates in the same process are unaffected.
/// <see cref="ColorSpectrum"/> opens its tooltip on focus while its bitmap is still generating on a background
/// thread and the marker panel is hidden at <c>(0, 0)</c>. Inside a <see cref="Window"/>, <see cref="Popup"/>
/// tracks only local <c>Bounds</c> changes on <c>LayoutUpdated</c>; inside a native <see cref="PopupRoot"/>
/// (such as a <see cref="ColorPicker"/> flyout), <see cref="Popup"/> does not subscribe to target layout updates
/// at all, leaving the tooltip stranded until the flyout is reopened.
/// </remarks>
internal sealed class ColorSpectrumToolTipAnchor
{
    private const double PositionTolerance = 1.0;

    private enum PendingOpenKind
    {
        None,
        Focus,
        PointerHover,
        Programmatic,
    }

    private sealed class MarkerState
    {
        public bool Hooked { get; set; }
        public bool VisualSubscribed { get; set; }
        public PendingOpenKind PendingOpen { get; set; }
        public Rect LastBounds { get; set; }
        public Point? LastTopLevelOrigin { get; set; }
        public ColorSpectrum? Spectrum { get; set; }
        public EventHandler<RoutedEventArgs>? LostFocusHandler { get; set; }
    }

    private static readonly ConditionalWeakTable<Panel, MarkerState> states = [];

    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<ColorSpectrumToolTipAnchor, Panel, bool>("IsEnabled");

    static ColorSpectrumToolTipAnchor()
    {
        IsEnabledProperty.Changed.AddClassHandler<Panel>(OnIsEnabledChanged);
    }

    private ColorSpectrumToolTipAnchor()
    {
    }

    public static bool GetIsEnabled(Panel panel) => panel.GetValue(IsEnabledProperty);

    public static void SetIsEnabled(Panel panel, bool value) => panel.SetValue(IsEnabledProperty, value);

    private static void OnIsEnabledChanged(Panel panel, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.NewValue is true)
        {
            var state = states.GetOrCreateValue(panel);
            if (!state.Hooked)
            {
                state.Hooked = true;
                panel.AddHandler(ToolTip.ToolTipOpeningEvent, OnToolTipOpening, RoutingStrategies.Direct);
                panel.AttachedToVisualTree += OnMarkerAttached;
                panel.DetachedFromVisualTree += OnMarkerDetached;
                panel.PointerExited += OnMarkerPointerExited;
            }

            if (panel.IsAttachedToVisualTree())
                EnsureVisualSubscribed(panel, state);

            return;
        }

        if (states.TryGetValue(panel, out var existing))
        {
            DetachAll(panel, existing);
            states.Remove(panel);
        }
    }

    private static void OnToolTipOpening(object? sender, CancelRoutedEventArgs e)
    {
        if (sender is not Panel panel || !states.TryGetValue(panel, out var state))
            return;

        if (ToolTip.GetPlacement(panel) == PlacementMode.Pointer)
        {
            state.PendingOpen = PendingOpenKind.None;
            return;
        }

        EnsureVisualSubscribed(panel, state);

        if (IsArrangedAtCanvasPosition(panel))
        {
            state.PendingOpen = PendingOpenKind.None;
            RecordPosition(panel, state);
            return;
        }

        // Defer opening until the marker is visible and arranged at its computed Canvas position.
        e.Cancel = true;
        state.PendingOpen = panel.IsPointerOver
            ? PendingOpenKind.PointerHover
            : panel.TemplatedParent is ColorSpectrum { IsFocused: true }
                ? PendingOpenKind.Focus
                : PendingOpenKind.Programmatic;
    }

    private static void OnMarkerAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Panel panel && states.TryGetValue(panel, out var state) && state.Hooked)
            EnsureVisualSubscribed(panel, state);
    }

    private static void OnMarkerDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Panel panel && states.TryGetValue(panel, out var state))
            UnsubscribeVisual(panel, state);
    }

    private static void OnMarkerPointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is Panel panel
            && states.TryGetValue(panel, out var state)
            && state.PendingOpen == PendingOpenKind.PointerHover)
        {
            state.PendingOpen = PendingOpenKind.None;
        }
    }

    private static void EnsureVisualSubscribed(Panel panel, MarkerState state)
    {
        if (state.VisualSubscribed)
            return;

        state.VisualSubscribed = true;
        RecordPosition(panel, state);
        panel.LayoutUpdated += OnMarkerLayoutUpdated;

        if (panel.TemplatedParent is ColorSpectrum spectrum)
        {
            EventHandler<RoutedEventArgs> onLostFocus = (_, _) =>
            {
                if (state.PendingOpen == PendingOpenKind.Focus && !panel.IsPointerOver)
                    state.PendingOpen = PendingOpenKind.None;
            };

            state.Spectrum = spectrum;
            state.LostFocusHandler = onLostFocus;
            spectrum.LostFocus += onLostFocus;
        }
    }

    private static void UnsubscribeVisual(Panel panel, MarkerState state)
    {
        state.PendingOpen = PendingOpenKind.None;

        if (!state.VisualSubscribed)
            return;

        state.VisualSubscribed = false;
        panel.LayoutUpdated -= OnMarkerLayoutUpdated;

        if (state.Spectrum is not null && state.LostFocusHandler is not null)
        {
            state.Spectrum.LostFocus -= state.LostFocusHandler;
            state.Spectrum = null;
            state.LostFocusHandler = null;
        }
    }

    private static void DetachAll(Panel panel, MarkerState state)
    {
        UnsubscribeVisual(panel, state);

        if (!state.Hooked)
            return;

        state.Hooked = false;
        panel.RemoveHandler(ToolTip.ToolTipOpeningEvent, OnToolTipOpening);
        panel.AttachedToVisualTree -= OnMarkerAttached;
        panel.DetachedFromVisualTree -= OnMarkerDetached;
        panel.PointerExited -= OnMarkerPointerExited;
    }

    private static void OnMarkerLayoutUpdated(object? sender, EventArgs e)
    {
        if (sender is not Panel panel || !states.TryGetValue(panel, out var state))
            return;

        if (!panel.IsAttachedToVisualTree())
        {
            state.PendingOpen = PendingOpenKind.None;
            return;
        }

        if (state.PendingOpen != PendingOpenKind.None)
        {
            if (ToolTip.GetPlacement(panel) == PlacementMode.Pointer
                || !IsPendingOpenStillValid(panel, state.PendingOpen))
            {
                state.PendingOpen = PendingOpenKind.None;
                return;
            }

            if (IsArrangedAtCanvasPosition(panel))
            {
                state.PendingOpen = PendingOpenKind.None;
                RecordPosition(panel, state);
                ToolTip.SetIsOpen(panel, true);
            }

            return;
        }

        var topLevel = TopLevel.GetTopLevel(panel);
        var currentBounds = panel.Bounds;
        var currentOrigin = topLevel is not null ? panel.TranslatePoint(default, topLevel) : null;

        if (currentBounds == state.LastBounds && currentOrigin == state.LastTopLevelOrigin)
            return;

        state.LastBounds = currentBounds;
        state.LastTopLevelOrigin = currentOrigin;

        if (topLevel is null || !ToolTip.GetIsOpen(panel))
            return;

        RepositionMarkerToolTips(topLevel.OpenedPopups, panel);
    }

    private static bool IsPendingOpenStillValid(Panel panel, PendingOpenKind kind) => kind switch
    {
        PendingOpenKind.Focus => panel.TemplatedParent is ColorSpectrum { IsFocused: true } || panel.IsPointerOver,
        PendingOpenKind.PointerHover => panel.IsPointerOver || panel.TemplatedParent is ColorSpectrum { IsFocused: true },
        PendingOpenKind.Programmatic => panel.TemplatedParent is not ColorSpectrum spectrum || spectrum.IsEffectivelyVisible,
        _ => false,
    };

    private static void RecordPosition(Panel panel, MarkerState state)
    {
        state.LastBounds = panel.Bounds;
        var topLevel = TopLevel.GetTopLevel(panel);
        state.LastTopLevelOrigin = topLevel is not null ? panel.TranslatePoint(default, topLevel) : null;
    }

    private static void RepositionMarkerToolTips(IReadOnlyList<Popup> popups, Panel marker)
    {
        for (var i = 0; i < popups.Count; i++)
        {
            var popup = popups[i];
            if (popup.PlacementTarget == marker && popup.Placement != PlacementMode.Pointer)
            {
                // Toggling PlacementRect triggers Popup.UpdateHostPosition using the marker's updated position.
                var original = popup.PlacementRect;
                var markerRect = new Rect(default, marker.Bounds.Size);
                popup.PlacementRect = original == markerRect
                    ? new Rect(default, new Size(markerRect.Width + 0.01, markerRect.Height))
                    : markerRect;
                popup.PlacementRect = original;
            }

            if (popup.OpenedPopups.Count > 0)
                RepositionMarkerToolTips(popup.OpenedPopups, marker);
        }
    }

    private static bool IsArrangedAtCanvasPosition(Panel panel)
    {
        if (!panel.IsVisible || panel.Bounds.Width <= 0 || panel.Bounds.Height <= 0)
            return false;

        var left = Canvas.GetLeft(panel);
        var top = Canvas.GetTop(panel);
        if (double.IsNaN(left) || double.IsNaN(top))
            return false;

        return Math.Abs(panel.Bounds.X - left) <= PositionTolerance
            && Math.Abs(panel.Bounds.Y - top) <= PositionTolerance;
    }
}

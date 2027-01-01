using System;
using System.Collections.Generic;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AngelSix.Themes.Default.Dialogs;

/// <summary>Attached scope host allowing any Panel, Page, UserControl, or Window to host stacked, draggable, modal or non-modal dialogs inside its bounds.</summary>
public sealed partial class DialogHost
{
    #region Fields

    private static readonly AttachedProperty<DialogOverlayLayer?> overlayLayerProperty =
        AvaloniaProperty.RegisterAttached<DialogHost, Control, DialogOverlayLayer?>("OverlayLayer");

    private static readonly AttachedProperty<bool> syntheticWrapperProperty =
        AvaloniaProperty.RegisterAttached<DialogHost, Panel, bool>("SyntheticWrapper");

    #endregion Fields

    #region Properties

    /// <summary>Named scope key (e.g. <c>Global</c>, <c>Inspector</c>) registered with <see cref="IDialogService"/>.</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<string?> ScopeProperty;

    /// <summary>Owner ViewModel bound to this host so <c>ShowAsync(owner: this)</c> springs inside this parent.</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<object?> OwnerProperty;

    /// <summary>Optional explicit <see cref="IDialogService"/> (auto-resolved from <see cref="IServiceHost"/> when omitted).</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<IDialogService?> ServiceProperty;

    #endregion Properties

    #region Methods

    private static void OnScopeChanged(Control host, AvaloniaPropertyChangedEventArgs args) => SyncHost(host);
    private static void OnOwnerChanged(Control host, AvaloniaPropertyChangedEventArgs args) => SyncHost(host);
    private static void OnServiceChanged(Control host, AvaloniaPropertyChangedEventArgs args) => SyncHost(host);

    private static void SyncHost(Control host)
    {
        var scope = GetScope(host);
        var owner = GetOwner(host);
        var hasScope = !string.IsNullOrWhiteSpace(scope) || owner is not null;
        var existing = host.GetValue(overlayLayerProperty);

        if (!hasScope)
        {
            if (existing is not null)
            {
                existing.Unregister();
                DetachOverlay(host, existing);
                host.SetValue(overlayLayerProperty, null);
            }
            return;
        }

        if (existing is null)
        {
            var layer = new DialogOverlayLayer(host);
            if (!AttachOverlay(host, layer))
                return;

            host.SetValue(overlayLayerProperty, layer);
            existing = layer;
        }

        existing.UpdateRegistration(scope ?? DialogService.GlobalScopeKey, owner, GetService(host));
    }

    private static bool AttachOverlay(Control host, DialogOverlayLayer layer)
    {
        if (host is Panel panel && panel is not StackPanel && panel is not WrapPanel && panel is not DockPanel)
        {
            panel.Children.Add(layer);
            if (panel is Grid grid)
            {
                if (grid.RowDefinitions.Count > 1) Grid.SetRowSpan(layer, grid.RowDefinitions.Count);
                if (grid.ColumnDefinitions.Count > 1) Grid.SetColumnSpan(layer, grid.ColumnDefinitions.Count);
            }
            return true;
        }

        if (host is Decorator decorator && decorator.Child is { } child)
        {
            decorator.Child = null;
            var wrapper = new Panel();
            wrapper.SetValue(syntheticWrapperProperty, true);
            wrapper.Children.Add(child);
            wrapper.Children.Add(layer);
            decorator.Child = wrapper;
            return true;
        }

        if (host is ContentControl contentControl && contentControl.Content is Control contentChild)
        {
            contentControl.Content = null;
            var wrapper = new Panel();
            wrapper.SetValue(syntheticWrapperProperty, true);
            wrapper.Children.Add(contentChild);
            wrapper.Children.Add(layer);
            contentControl.Content = wrapper;
            return true;
        }

        return false;
    }

    private static void DetachOverlay(Control host, DialogOverlayLayer layer)
    {
        if (layer.Parent is Panel parentPanel)
        {
            parentPanel.Children.Remove(layer);
            if (parentPanel.GetValue(syntheticWrapperProperty))
            {
                var original = parentPanel.Children.Count > 0 ? parentPanel.Children[0] : null;
                if (host is Decorator decorator && ReferenceEquals(decorator.Child, parentPanel))
                {
                    parentPanel.Children.Clear();
                    decorator.Child = original;
                }
                else if (host is ContentControl contentControl && ReferenceEquals(contentControl.Content, parentPanel))
                {
                    parentPanel.Children.Clear();
                    contentControl.Content = original;
                }
            }
        }
    }

    #endregion Methods

    #region Types

    private sealed class DialogOverlayLayer : Panel, IDialogHostSurface
    {
        private readonly Control _host;
        private readonly Dictionary<IDialogHandle, DialogSlot> _slots = [];
        private IDialogService? _service;
        private string _scopeKey = DialogService.GlobalScopeKey;
        private object? _owner;

        public DialogOverlayLayer(Control host)
        {
            _host = host;
            ZIndex = 1000;
            ClipToBounds = true;
            IsHitTestVisible = false;
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            RegisterWithService();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            Unregister();
            base.OnDetachedFromVisualTree(e);
        }

        public void UpdateRegistration(string scopeKey, object? owner, IDialogService? explicitService)
        {
            _scopeKey = scopeKey;
            _owner = owner;
            if (explicitService is not null)
                _service = explicitService;
            RegisterWithService();
        }

        public void Unregister()
        {
            _service?.UnregisterScope(this);
        }

        public void MountDialog(IDialogHandle handle, object content)
        {
            var backdropLayer = BuildBackdrop(handle);
            var surface = content is DialogSurface existingSurface
                ? existingSurface
                : new DialogSurface
                {
                    Header = handle.ViewModel.Title,
                    IconKey = handle.ViewModel.IconKey,
                    Content = content,
                    ShowCloseButton = handle.Options.ShowCloseButton,
                    ShowMinimizeButton = handle.Options.ShowMinimizeButton,
                    ShowMaximizeButton = handle.Options.ShowMaximizeButton,
                    IsDraggable = handle.Options.Draggable,
                    IsResizable = handle.Options.Resizable && !handle.Options.Modal,
                    IsActive = handle.ViewModel.IsActive,
                    DataContext = handle.ViewModel
                };

            if (handle.Options.MinWidth.HasValue)
                surface.MinWidth = handle.Options.MinWidth.Value;
            if (handle.Options.MinHeight.HasValue)
                surface.MinHeight = handle.Options.MinHeight.Value;

            surface.CloseRequested += () => _ = handle.TryCloseAsync(DialogOutcome.Dismissed);
            surface.MinimizeRequested += () => handle.SetMinimized(true);
            surface.Activated += () => handle.BringToFront();

            var container = new Panel();
            if (backdropLayer is not null)
                container.Children.Add(backdropLayer);

            var transform = new TranslateTransform(handle.Options.InitialX ?? 0, handle.Options.InitialY ?? 0);
            surface.RenderTransform = transform;
            surface.HorizontalAlignment = handle.Options.InitialX.HasValue ? HorizontalAlignment.Left : HorizontalAlignment.Center;
            surface.VerticalAlignment = handle.Options.InitialY.HasValue ? VerticalAlignment.Top : VerticalAlignment.Center;

            double savedX = 0, savedY = 0, savedW = double.NaN, savedH = double.NaN;
            var savedHAlign = surface.HorizontalAlignment;
            var savedVAlign = surface.VerticalAlignment;

            surface.MaximizeRequested += () =>
            {
                if (!surface.IsMaximized)
                {
                    savedX = transform.X;
                    savedY = transform.Y;
                    savedW = surface.Width;
                    savedH = surface.Height;
                    savedHAlign = surface.HorizontalAlignment;
                    savedVAlign = surface.VerticalAlignment;

                    surface.IsMaximized = true;
                    surface.HorizontalAlignment = HorizontalAlignment.Stretch;
                    surface.VerticalAlignment = VerticalAlignment.Stretch;
                    surface.Width = double.NaN;
                    surface.Height = double.NaN;
                    transform.X = 0;
                    transform.Y = 0;
                }
                else
                {
                    surface.IsMaximized = false;
                    surface.HorizontalAlignment = savedHAlign;
                    surface.VerticalAlignment = savedVAlign;
                    surface.Width = savedW;
                    surface.Height = savedH;
                    transform.X = savedX;
                    transform.Y = savedY;
                }
            };

            surface.DragDelta += delta =>
            {
                if (!handle.Options.Draggable || surface.IsMaximized)
                    return;
                transform.X += delta.X;
                transform.Y += delta.Y;
            };

            surface.ResizeDelta += (delta, edge) =>
            {
                if (!surface.IsResizable || surface.IsMaximized)
                    return;

                var minW = Math.Max(handle.Options.MinWidth ?? 220, double.IsNaN(surface.MinWidth) ? 0 : surface.MinWidth);
                var minH = Math.Max(handle.Options.MinHeight ?? 140, double.IsNaN(surface.MinHeight) ? 0 : surface.MinHeight);
                var currentW = double.IsNaN(surface.Width) ? surface.Bounds.Width : surface.Width;
                var currentH = double.IsNaN(surface.Height) ? surface.Bounds.Height : surface.Height;

                if (surface.HorizontalAlignment != HorizontalAlignment.Left)
                {
                    transform.X = surface.Bounds.X;
                    surface.HorizontalAlignment = HorizontalAlignment.Left;
                }

                if (surface.VerticalAlignment != VerticalAlignment.Top)
                {
                    transform.Y = surface.Bounds.Y;
                    surface.VerticalAlignment = VerticalAlignment.Top;
                }

                var newW = currentW;
                var newH = currentH;

                if (edge is DialogResizeEdge.Right or DialogResizeEdge.TopRight or DialogResizeEdge.BottomRight)
                    newW = Math.Max(minW, currentW + delta.X);
                else if (edge is DialogResizeEdge.Left or DialogResizeEdge.TopLeft or DialogResizeEdge.BottomLeft)
                {
                    var clamped = Math.Max(minW, currentW - delta.X);
                    transform.X += currentW - clamped;
                    newW = clamped;
                }

                if (edge is DialogResizeEdge.Bottom or DialogResizeEdge.BottomLeft or DialogResizeEdge.BottomRight)
                    newH = Math.Max(minH, currentH + delta.Y);
                else if (edge is DialogResizeEdge.Top or DialogResizeEdge.TopLeft or DialogResizeEdge.TopRight)
                {
                    var clamped = Math.Max(minH, currentH - delta.Y);
                    transform.Y += currentH - clamped;
                    newH = clamped;
                }

                surface.Width = newW;
                surface.Height = newH;
            };

            container.Children.Add(surface);
            container.KeyDown += (_, args) =>
            {
                if (args.Key == Key.Escape && handle.Options.DismissOnEscape)
                {
                    args.Handled = true;
                    _ = handle.TryCloseAsync(DialogOutcome.Dismissed);
                }
            };

            var slot = new DialogSlot(container, surface);
            _slots[handle] = slot;
            Children.Add(container);
            IsHitTestVisible = _slots.Count > 0;
        }

        public void UnmountDialog(IDialogHandle handle)
        {
            if (_slots.Remove(handle, out var slot))
                Children.Remove(slot.Container);
            IsHitTestVisible = _slots.Count > 0;
        }

        public void SyncStack(IReadOnlyList<IDialogHandle> orderedHandles)
        {
            var stackChanged = false;
            foreach (var handle in orderedHandles)
            {
                if (!_slots.TryGetValue(handle, out var slot))
                    continue;

                var visible = !handle.ViewModel.IsMinimized;
                var zChanged = slot.Container.ZIndex != handle.ZIndex;
                var visibilityChanged = slot.Container.IsVisible != visible;
                var activeChanged = slot.Surface.IsActive != handle.ViewModel.IsActive;

                slot.Container.ZIndex = handle.ZIndex;
                slot.Container.IsVisible = visible;
                slot.Surface.IsActive = handle.ViewModel.IsActive;
                slot.Surface.Header = handle.ViewModel.Title;
                slot.Surface.IconKey = handle.ViewModel.IconKey;

                if (zChanged || visibilityChanged || activeChanged)
                {
                    stackChanged = true;
                    slot.Container.InvalidateVisual();
                    InvalidateDialogVisuals(slot.Surface);
                }
            }

            if (stackChanged)
                InvalidateVisual();
        }

        private static void InvalidateDialogVisuals(Visual root)
        {
            root.InvalidateVisual();
            foreach (var child in root.GetVisualChildren())
            {
                child.InvalidateVisual();
                foreach (var grandChild in child.GetVisualChildren())
                    grandChild.InvalidateVisual();
            }
        }

        private Control? BuildBackdrop(IDialogHandle handle)
        {
            if (handle.Options.Backdrop == DialogBackdrop.None && handle.Options.BackdropContent is null && !handle.Options.Modal)
                return null;

            var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
            var scrimColor = handle.Options.Backdrop switch
            {
                DialogBackdrop.Dim => Color.FromArgb(135, theme.BannerFill.R, theme.BannerFill.G, theme.BannerFill.B),
                DialogBackdrop.Blur => Color.FromArgb(95, theme.BannerFill.R, theme.BannerFill.G, theme.BannerFill.B),
                _ => Colors.Transparent
            };

            var backdrop = new Border
            {
                Background = new SolidColorBrush(scrimColor),
                IsHitTestVisible = handle.Options.Modal || handle.Options.DismissOnBackdropClick,
                Child = handle.Options.BackdropContent as Control
            };

            if (handle.Options.BackdropContent is not null and not Control)
                backdrop.Child = new ContentControl { Content = handle.Options.BackdropContent };

            if (handle.Options.DismissOnBackdropClick)
            {
                backdrop.PointerPressed += (_, _) => _ = handle.TryCloseAsync(DialogOutcome.Dismissed);
            }

            return backdrop;
        }

        private void RegisterWithService()
        {
            _service ??= ResolveDialogService();
            _service?.RegisterScope(_scopeKey, _owner, this);
        }

        private static IDialogService? ResolveDialogService()
        {
            if (Application.Current is IServiceHost host)
                return host.Services?.GetService(typeof(IDialogService)) as IDialogService;
            return null;
        }

        private sealed record DialogSlot(Panel Container, DialogSurface Surface);
    }

    #endregion Types
}

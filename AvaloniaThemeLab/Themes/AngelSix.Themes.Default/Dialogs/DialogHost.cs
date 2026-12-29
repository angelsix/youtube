using System;
using System.Collections.Generic;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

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
            existing = new DialogOverlayLayer(host);
            host.SetValue(overlayLayerProperty, existing);
            AttachOverlay(host, existing);
        }

        existing.UpdateRegistration(scope ?? DialogService.GlobalScopeKey, owner, GetService(host));
    }

    private static void AttachOverlay(Control host, DialogOverlayLayer layer)
    {
        if (host is Panel panel && panel is not StackPanel && panel is not WrapPanel && panel is not DockPanel)
        {
            panel.Children.Add(layer);
            if (panel is Grid grid)
            {
                if (grid.RowDefinitions.Count > 1) Grid.SetRowSpan(layer, grid.RowDefinitions.Count);
                if (grid.ColumnDefinitions.Count > 1) Grid.SetColumnSpan(layer, grid.ColumnDefinitions.Count);
            }
        }
        else if (host is Decorator decorator && decorator.Child is { } child)
        {
            decorator.Child = null;
            var wrapper = new Panel();
            wrapper.SetValue(syntheticWrapperProperty, true);
            wrapper.Children.Add(child);
            wrapper.Children.Add(layer);
            decorator.Child = wrapper;
        }
    }

    private static void DetachOverlay(Control host, DialogOverlayLayer layer)
    {
        if (layer.Parent is Panel parentPanel)
        {
            parentPanel.Children.Remove(layer);
            if (parentPanel.GetValue(syntheticWrapperProperty) && host is Decorator decorator && ReferenceEquals(decorator.Child, parentPanel))
            {
                var original = parentPanel.Children.Count > 0 ? parentPanel.Children[0] : null;
                parentPanel.Children.Clear();
                decorator.Child = original;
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
                    Content = content,
                    ShowCloseButton = handle.Options.ShowCloseButton,
                    IsDraggable = handle.Options.Draggable,
                    IsActive = handle.ViewModel.IsActive,
                    DataContext = handle.ViewModel
                };

            surface.CloseRequested += () => _ = handle.TryCloseAsync(DialogOutcome.Dismissed);
            surface.Activated += () => handle.BringToFront();

            var container = new Panel { IsHitTestVisible = handle.Options.Modal };
            if (backdropLayer is not null)
                container.Children.Add(backdropLayer);

            var transform = new TranslateTransform(handle.Options.InitialX ?? 0, handle.Options.InitialY ?? 0);
            surface.RenderTransform = transform;
            surface.HorizontalAlignment = handle.Options.InitialX.HasValue ? HorizontalAlignment.Left : HorizontalAlignment.Center;
            surface.VerticalAlignment = handle.Options.InitialY.HasValue ? VerticalAlignment.Top : VerticalAlignment.Center;
            surface.DragDelta += delta =>
            {
                if (!handle.Options.Draggable)
                    return;
                transform.X += delta.X;
                transform.Y += delta.Y;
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
            foreach (var handle in orderedHandles)
            {
                if (!_slots.TryGetValue(handle, out var slot))
                    continue;
                slot.Container.ZIndex = handle.ZIndex;
                slot.Container.IsVisible = !handle.ViewModel.IsMinimized;
                slot.Surface.IsActive = handle.ViewModel.IsActive;
                slot.Surface.Header = handle.ViewModel.Title;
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

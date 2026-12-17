using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>Places a non-interactive visual behind or above the contents of an overlay panel or grid.</summary>
public sealed partial class Layers
{
    #region Properties

    [Attached<Panel>]
    public static readonly AttachedProperty<Control?> UnderlayProperty;

    [Attached<Panel>]
    public static readonly AttachedProperty<Control?> OverlayProperty;

    #endregion Properties

    #region Methods

    private static void OnUnderlayChanged(Panel host, AvaloniaPropertyChangedEventArgs args) => Replace(host, args);
    private static void OnOverlayChanged(Panel host, AvaloniaPropertyChangedEventArgs args) => Replace(host, args);

    private static void Replace(Panel host, AvaloniaPropertyChangedEventArgs args)
    {
        if (args.OldValue is Control previous)
            host.Children.Remove(previous);
        if (args.NewValue is not Control layer)
            return;

        layer.IsHitTestVisible = false;
        layer.ZIndex = args.Property == UnderlayProperty ? -1 : 1;
        if (args.Property == UnderlayProperty)
            host.Children.Insert(0, layer);
        else if (host.IsInitialized)
            host.Children.Add(layer);
        else
        {
            host.Initialized -= AddOverlay;
            host.Initialized += AddOverlay;
        }
    }

    private static void AddOverlay(object? sender, EventArgs args)
    {
        var host = (Panel)sender!;
        host.Initialized -= AddOverlay;
        if (GetOverlay(host) is { } layer)
            host.Children.Add(layer);
    }

    #endregion Methods
}

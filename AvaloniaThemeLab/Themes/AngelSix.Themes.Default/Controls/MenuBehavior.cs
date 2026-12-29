using System;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

namespace AngelSix.Themes.Default;

/// <summary>
/// Attached behaviours for <see cref="Menu"/> controls, such as hover-delay cascading submenus
/// for vertical launchers, Start menus, and sidebar flyouts.
/// </summary>
public sealed partial class MenuBehavior
{
    #region Properties

    /// <summary>When <see langword="true"/>, hovering over a parent <see cref="MenuItem"/> opens its submenu after <see cref="HoverDelayMsProperty"/>.</summary>
    [Attached<Menu>]
    public static readonly AttachedProperty<bool> HoverOpenSubmenuProperty;

    /// <summary>Hover delay in milliseconds before opening a hovered submenu (defaults to 220 ms).</summary>
    [Attached<Menu>(Default = 220)]
    public static readonly AttachedProperty<int> HoverDelayMsProperty;

    #endregion Properties

    #region Methods

    private static void OnHoverOpenSubmenuChanged(Menu menu, AvaloniaPropertyChangedEventArgs args)
    {
        menu.PointerMoved -= OnMenuPointerMoved;
        if (args.GetNewValue<bool>())
            menu.PointerMoved += OnMenuPointerMoved;
    }

    private static void OnMenuPointerMoved(object? sender, PointerEventArgs e)
    {
        if (sender is not Menu menu)
            return;

        MenuItem? hovered = null;
        foreach (var item in menu.Items)
        {
            if (item is MenuItem mi && mi.IsPointerOver)
            {
                hovered = mi;
                break;
            }
        }

        if (hovered is null || hovered.IsSubMenuOpen)
            return;

        foreach (var item in menu.Items)
        {
            if (item is MenuItem sibling && !ReferenceEquals(sibling, hovered) && sibling.IsSubMenuOpen)
                sibling.Close();
        }

        if (hovered.ItemCount > 0)
        {
            var delay = Math.Max(0, GetHoverDelayMs(menu));
            var target = hovered;
            DispatcherTimer.RunOnce(() =>
            {
                if (target.IsPointerOver && !target.IsSubMenuOpen)
                    target.Open();
            }, TimeSpan.FromMilliseconds(delay));
        }
    }

    #endregion Methods
}

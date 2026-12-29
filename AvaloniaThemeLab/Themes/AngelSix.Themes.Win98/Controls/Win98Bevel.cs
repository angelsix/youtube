using System;
using System.Windows.Input;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

namespace AngelSix.Themes.Win98;

/// <summary>Classic Windows 98 3D bevel surface style.</summary>
public enum Win98BevelKind
{
    None,
    Raised,
    Sunken,
    Window,
    StatusField,
    Taskbar
}

/// <summary>Attached bevel styling for Borders and Panels in Windows 98 views.</summary>
public sealed partial class Win98Bevel
{
    #region Properties

    [Attached<Border>]
    public static readonly AttachedProperty<Win98BevelKind> KindProperty;

    /// <summary>Automatically expands Start Menu submenus to the right after a classic Windows 98 hover delay.</summary>
    [Attached<Menu>]
    public static readonly AttachedProperty<bool> HoverOpenSubmenuProperty;

    #endregion Properties

    #region Methods

    private static void OnHoverOpenSubmenuChanged(Menu menu, AvaloniaPropertyChangedEventArgs args)
    {
        menu.PointerMoved -= OnStartMenuPointerMoved;
        if (args.GetNewValue<bool>())
            menu.PointerMoved += OnStartMenuPointerMoved;
    }

    private static void OnStartMenuPointerMoved(object? sender, PointerEventArgs e)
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
            var target = hovered;
            DispatcherTimer.RunOnce(() =>
            {
                if (target.IsPointerOver && !target.IsSubMenuOpen)
                    target.Open();
            }, TimeSpan.FromMilliseconds(220));
        }
    }

    #endregion Methods
}

/// <summary>Attached button role flags for Windows 98 buttons (such as the outer black default-button frame or caption chrome buttons).</summary>
public sealed partial class Win98Button
{
    #region Properties

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsDefaultProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsTitleBarButtonProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsTaskbarButtonProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsTaskbarActiveProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsDesktopIconProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsDesktopIconSelectedProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsMineCellProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsMineCellRevealedProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsMineCellExplodedProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<ICommand?> RightClickCommandProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<object?> RightClickCommandParameterProperty;

    #endregion Properties

    #region Methods

    private static void OnRightClickCommandChanged(Button button, AvaloniaPropertyChangedEventArgs args)
    {
        button.PointerPressed -= OnButtonRightPointerPressed;
        if (args.NewValue is ICommand)
            button.PointerPressed += OnButtonRightPointerPressed;
    }

    private static void OnButtonRightPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Button button || !e.GetCurrentPoint(button).Properties.IsRightButtonPressed)
            return;

        var command = GetRightClickCommand(button);
        var parameter = GetRightClickCommandParameter(button);
        if (command?.CanExecute(parameter) == true)
        {
            command.Execute(parameter);
            e.Handled = true;
        }
    }

    #endregion Methods
}

/// <summary>Attached text-box options for Windows 98 editors such as Notepad.</summary>
public sealed partial class Win98TextBox
{
    #region Properties

    [Attached<TextBox>]
    public static readonly AttachedProperty<bool> WordWrapProperty;

    #endregion Properties
}

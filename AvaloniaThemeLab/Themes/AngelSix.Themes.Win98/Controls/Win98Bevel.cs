using System.Windows.Input;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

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

    #endregion Properties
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

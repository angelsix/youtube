using System.Windows.Input;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace AngelSix.Themes.Default;

/// <summary>
/// Attached MVVM pointer command helpers (<see cref="RightClickCommandProperty"/> and <see cref="MiddleClickCommandProperty"/>)
/// usable on any Avalonia <see cref="Control"/>.
/// </summary>
public sealed partial class PointerCommands
{
    #region Properties

    /// <summary>Command executed when the user presses the secondary (right) mouse button on this control.</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<ICommand?> RightClickCommandProperty;

    /// <summary>Optional parameter passed to <see cref="RightClickCommandProperty"/>.</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<object?> RightClickParameterProperty;

    /// <summary>Command executed when the user presses the middle mouse button on this control.</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<ICommand?> MiddleClickCommandProperty;

    /// <summary>Optional parameter passed to <see cref="MiddleClickCommandProperty"/>.</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<object?> MiddleClickParameterProperty;

    #endregion Properties

    #region Methods

    private static void OnRightClickCommandChanged(Control control, AvaloniaPropertyChangedEventArgs args) =>
        SyncPointerHandler(control);

    private static void OnMiddleClickCommandChanged(Control control, AvaloniaPropertyChangedEventArgs args) =>
        SyncPointerHandler(control);

    private static void SyncPointerHandler(Control control)
    {
        control.PointerPressed -= OnControlPointerPressed;
        if (GetRightClickCommand(control) is not null || GetMiddleClickCommand(control) is not null)
            control.PointerPressed += OnControlPointerPressed;
    }

    private static void OnControlPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Control control)
            return;

        var props = e.GetCurrentPoint(control).Properties;
        if (props.IsRightButtonPressed)
        {
            var command = GetRightClickCommand(control);
            var parameter = GetRightClickParameter(control);
            if (command?.CanExecute(parameter) == true)
            {
                command.Execute(parameter);
                e.Handled = true;
            }
        }
        else if (props.IsMiddleButtonPressed)
        {
            var command = GetMiddleClickCommand(control);
            var parameter = GetMiddleClickParameter(control);
            if (command?.CanExecute(parameter) == true)
            {
                command.Execute(parameter);
                e.Handled = true;
            }
        }
    }

    #endregion Methods
}

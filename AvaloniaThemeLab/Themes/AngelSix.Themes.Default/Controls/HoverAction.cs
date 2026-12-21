using System.Windows.Input;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace AngelSix.Themes.Default;

/// <summary>
/// Attached command triggered when the pointer enters a <see cref="Control"/>,
/// enabling pure MVVM hover interactions without view code-behind.
/// </summary>
public sealed partial class HoverAction
{
    #region Properties

    /// <summary>Command executed when the pointer enters the control.</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<ICommand?> CommandProperty;

    /// <summary>Optional parameter passed to <see cref="CommandProperty"/>.</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<object?> CommandParameterProperty;

    #endregion Properties

    #region Methods

    private static void OnCommandChanged(Control host, AvaloniaPropertyChangedEventArgs args)
    {
        host.PointerEntered -= OnPointerEntered;
        if (args.NewValue is ICommand)
            host.PointerEntered += OnPointerEntered;
    }

    private static void OnPointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is not Control control)
            return;

        var command = GetCommand(control);
        var parameter = GetCommandParameter(control);
        if (command is not null && command.CanExecute(parameter))
            command.Execute(parameter);
    }

    #endregion Methods
}

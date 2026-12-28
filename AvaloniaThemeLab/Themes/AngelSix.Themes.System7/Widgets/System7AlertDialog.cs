using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.System7.Widgets;

/// <summary>Classic Mac OS System 7 double-bordered modal alert dialog with alert icon, copy, and action buttons.</summary>
public class System7AlertDialog : ContentControl
{
    #region Properties

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<System7AlertDialog, string>(nameof(Title), "Alert");

    public static readonly StyledProperty<string> MessageProperty =
        AvaloniaProperty.Register<System7AlertDialog, string>(nameof(Message), string.Empty);

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    #endregion Properties
}

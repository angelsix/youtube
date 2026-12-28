using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.System7.Widgets;

/// <summary>Classic Mac OS System 7 window frame with hard offset drop shadow, pinstripe title bar, and optional details bar.</summary>
public class System7WindowFrame : ContentControl
{
    #region Properties

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<System7WindowFrame, string>(nameof(Title), "Untitled");

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<System7WindowFrame, bool>(nameof(IsActive), true);

    public static readonly StyledProperty<bool> ShowCloseBoxProperty =
        AvaloniaProperty.Register<System7WindowFrame, bool>(nameof(ShowCloseBox), true);

    public static readonly StyledProperty<bool> ShowZoomBoxProperty =
        AvaloniaProperty.Register<System7WindowFrame, bool>(nameof(ShowZoomBox), true);

    public static readonly StyledProperty<string?> DetailsTextProperty =
        AvaloniaProperty.Register<System7WindowFrame, string?>(nameof(DetailsText));

    public static readonly StyledProperty<ICommand?> CloseCommandProperty =
        AvaloniaProperty.Register<System7WindowFrame, ICommand?>(nameof(CloseCommand));

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public bool ShowCloseBox
    {
        get => GetValue(ShowCloseBoxProperty);
        set => SetValue(ShowCloseBoxProperty, value);
    }

    public bool ShowZoomBox
    {
        get => GetValue(ShowZoomBoxProperty);
        set => SetValue(ShowZoomBoxProperty, value);
    }

    public string? DetailsText
    {
        get => GetValue(DetailsTextProperty);
        set => SetValue(DetailsTextProperty, value);
    }

    public ICommand? CloseCommand
    {
        get => GetValue(CloseCommandProperty);
        set => SetValue(CloseCommandProperty, value);
    }

    #endregion Properties
}

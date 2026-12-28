using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Primitives;

namespace AngelSix.Themes.System7.Widgets;

/// <summary>Classic Mac OS System 7 pinstripe window title bar with close box, centered title cutout, and optional zoom box.</summary>
public class System7TitleBar : TemplatedControl
{
    #region Properties

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<System7TitleBar, string>(nameof(Title), "Untitled");

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<System7TitleBar, bool>(nameof(IsActive), true);

    public static readonly StyledProperty<bool> ShowCloseBoxProperty =
        AvaloniaProperty.Register<System7TitleBar, bool>(nameof(ShowCloseBox), true);

    public static readonly StyledProperty<bool> ShowZoomBoxProperty =
        AvaloniaProperty.Register<System7TitleBar, bool>(nameof(ShowZoomBox), true);

    public static readonly StyledProperty<ICommand?> CloseCommandProperty =
        AvaloniaProperty.Register<System7TitleBar, ICommand?>(nameof(CloseCommand));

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

    public ICommand? CloseCommand
    {
        get => GetValue(CloseCommandProperty);
        set => SetValue(CloseCommandProperty, value);
    }

    #endregion Properties
}

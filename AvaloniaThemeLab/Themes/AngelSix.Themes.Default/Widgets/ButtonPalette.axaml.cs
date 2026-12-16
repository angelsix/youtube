using System.Windows.Input;
using AngelSix.ThemeEngine.Generated;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public interface IButtonChoice
{
    string Action { get; }
    AccentKind Accent { get; }
}

public partial class ButtonPalette : UserControl
{
    public static readonly StyledProperty<IEnumerable<IButtonChoice>?> ChoicesProperty =
        AvaloniaProperty.Register<ButtonPalette, IEnumerable<IButtonChoice>?>(nameof(Choices));
    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<ButtonPalette, ICommand?>(nameof(Command));

    public IEnumerable<IButtonChoice>? Choices { get => GetValue(ChoicesProperty); set => SetValue(ChoicesProperty, value); }
    public ICommand? Command { get => GetValue(CommandProperty); set => SetValue(CommandProperty, value); }

    public ButtonPalette() => InitializeComponent();
}

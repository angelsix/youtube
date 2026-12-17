using System.Windows.Input;
using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public interface IButtonChoice
{
    string Action { get; }
    AccentKind Accent { get; }
}

public partial class ButtonPalette : UserControl
{
    #region Properties

    [Styled]
    public partial IEnumerable<IButtonChoice>? Choices { get; set; }

    [Styled]
    public partial ICommand? Command { get; set; }

    #endregion Properties

    #region Constructors

    public ButtonPalette() => InitializeComponent();

    #endregion Constructors
}

using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public partial class SearchField : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Text { get; set; }

    [Styled(Default = "")]
    public partial string Placeholder { get; set; }

    [Styled]
    public partial System.Windows.Input.ICommand? ClearCommand { get; set; }

    #endregion Properties

    #region Constructors

    public SearchField() => InitializeComponent();

    #endregion Constructors
}

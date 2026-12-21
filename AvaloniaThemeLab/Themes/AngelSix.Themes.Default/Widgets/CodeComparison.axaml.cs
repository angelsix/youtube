using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public partial class CodeComparison : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Left { get; set; }

    [Styled(Default = "")]
    public partial string Right { get; set; }

    [Styled(Default = "")]
    public partial string Language { get; set; }

    #endregion Properties

    #region Constructors

    public CodeComparison() => InitializeComponent();

    #endregion Constructors
}

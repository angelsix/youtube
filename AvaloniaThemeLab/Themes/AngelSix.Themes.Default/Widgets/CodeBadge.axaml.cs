using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public partial class CodeBadge : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Text { get; set; }

    [Styled(Default = "")]
    public partial string Language { get; set; }

    #endregion Properties

    #region Constructors

    public CodeBadge() => InitializeComponent();

    #endregion Constructors
}

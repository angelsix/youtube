using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public partial class CodePreview : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Code { get; set; }

    [Styled(Default = "")]
    public partial string Language { get; set; }

    #endregion Properties

    #region Constructors

    public CodePreview() => InitializeComponent();

    #endregion Constructors
}

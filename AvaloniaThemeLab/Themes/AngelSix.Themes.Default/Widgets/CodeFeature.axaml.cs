using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public partial class CodeFeature : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Eyebrow { get; set; }

    [Styled(Default = "")]
    public partial string Title { get; set; }

    [Styled(Default = "")]
    public partial string Description { get; set; }

    [Styled(Default = "")]
    public partial string Code { get; set; }

    [Styled(Default = "")]
    public partial string Language { get; set; }

    #endregion Properties

    #region Constructors

    public CodeFeature() => InitializeComponent();

    #endregion Constructors
}

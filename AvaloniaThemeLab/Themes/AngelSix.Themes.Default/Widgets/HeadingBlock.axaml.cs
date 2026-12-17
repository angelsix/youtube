using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public partial class HeadingBlock : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Eyebrow { get; set; }

    [Styled(Default = "")]
    public partial string Title { get; set; }

    [Styled(Default = "")]
    public partial string Description { get; set; }

    #endregion Properties

    #region Constructors

    public HeadingBlock() => InitializeComponent();

    #endregion Constructors
}

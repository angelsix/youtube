using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AngelSix.Themes.Default;

public partial class PreviewWindow : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Title { get; set; }

    [Styled, Content]
    public partial object? Body { get; set; }

    #endregion Properties

    #region Constructors

    public PreviewWindow() => InitializeComponent();

    #endregion Constructors
}

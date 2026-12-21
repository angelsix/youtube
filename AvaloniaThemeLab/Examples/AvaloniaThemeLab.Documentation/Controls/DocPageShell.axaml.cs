using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AvaloniaThemeLab.Documentation.Controls;

/// <summary>Shared page presenter supplying consistent outer padding, max reading width, and page heading.</summary>
public partial class DocPageShell : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Eyebrow { get; set; }

    [Styled(Default = "")]
    public partial string Title { get; set; }

    [Styled(Default = "")]
    public partial string Summary { get; set; }

    [Styled, Content]
    public partial object? Body { get; set; }

    #endregion Properties

    #region Constructors

    public DocPageShell() => InitializeComponent();

    #endregion Constructors
}

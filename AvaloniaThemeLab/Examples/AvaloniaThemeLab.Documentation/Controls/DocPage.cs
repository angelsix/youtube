using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AvaloniaThemeLab.Documentation.Controls;

/// <summary>Shared page presenter supplying consistent outer padding, max reading width, and page heading.</summary>
public partial class DocPage : UserControl
{
    #region Properties

    [Styled, Content]
    public partial object? Body { get; set; }

    #endregion Properties
}

using System.Collections;
using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace AngelSix.Themes.Default;

/// <summary>
/// A hover- and click-triggered navigation dropdown with a compact rotating chevron
/// and a paper-styled popup menu (matching AngelSix.com).
/// </summary>
public partial class NavDropdown : UserControl
{
    #region Properties

    /// <summary>The visible menu group label.</summary>
    [Styled(Default = "")]
    public partial string Label { get; set; }

    /// <summary>True when one of the items in this group is the active page.</summary>
    [Styled]
    public partial bool IsActive { get; set; }

    /// <summary>Computed button role for the trigger label.</summary>
    [Styled(Default = ButtonRole.Navigation)]
    public partial ButtonRole TriggerRole { get; set; }

    /// <summary>Whether the dropdown popup is currently open.</summary>
    [Styled]
    public partial bool IsOpen { get; set; }

    /// <summary>Items shown inside the dropdown popup.</summary>
    [Styled]
    public partial IEnumerable? ItemsSource { get; set; }

    /// <summary>Template for rendering each dropdown item.</summary>
    [Styled]
    public partial IDataTemplate? ItemTemplate { get; set; }

    #endregion Properties

    #region Constructors

    public NavDropdown() => InitializeComponent();

    #endregion Constructors
}

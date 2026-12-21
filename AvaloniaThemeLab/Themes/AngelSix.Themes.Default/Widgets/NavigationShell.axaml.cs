using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Metadata;

namespace AngelSix.Themes.Default;

[UiSnippet(Template = """
    <ui:NavigationShell IsDrawerOpen="{Binding IsDrawerOpen, Mode=TwoWay}" ShowDrawerToggle="True">
        <ui:NavigationShell.Header>
            $Header$
        </ui:NavigationShell.Header>
        <ui:NavigationShell.Drawer>
            $Drawer$
        </ui:NavigationShell.Drawer>
        $end$
    </ui:NavigationShell>
    """)]
public partial class NavigationShell : UserControl
{
    #region Properties

    [Styled]
    public partial object? Header { get; set; }

    [Styled]
    public partial object? Drawer { get; set; }

    [Styled, Content]
    public partial object? Body { get; set; }

    [Styled(DefaultBindingMode = BindingMode.TwoWay)]
    public partial bool IsDrawerOpen { get; set; }

    [Styled]
    public partial bool ShowDrawerToggle { get; set; }

    #endregion Properties

    #region Constructors

    public NavigationShell() => InitializeComponent();

    #endregion Constructors
}

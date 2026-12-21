using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Metadata;

namespace AngelSix.Themes.Default;

[UiSnippet(Template = """
    <ui:NavigationShell IsDrawerOpen="{Binding IsDrawerOpen, Mode=TwoWay}">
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

    [Styled(Default = 960d)]
    public partial double CompactBreakpoint { get; set; }

    [Styled(Default = 440d)]
    public partial double WordmarkBreakpoint { get; set; }

    [Styled]
    public partial bool IsCompact { get; private set; }

    [Styled(Default = true)]
    public partial bool IsWide { get; private set; }

    [Styled(Default = true)]
    public partial bool ShowWordmark { get; private set; }

    #endregion Properties

    #region Constructors

    public NavigationShell()
    {
        InitializeComponent();
        if (this.FindControl<Button>("PART_MenuToggle") is { } toggle)
            toggle.Click += (_, _) => IsDrawerOpen = !IsDrawerOpen;
    }

    #endregion Constructors

    #region Methods

    protected override Size ArrangeOverride(Size finalSize)
    {
        var width = finalSize.Width;
        var compact = width < CompactBreakpoint;
        if (IsCompact != compact)
        {
            IsCompact = compact;
            IsWide = !compact;
            if (!compact && IsDrawerOpen)
                IsDrawerOpen = false;
        }

        var wordmark = width >= WordmarkBreakpoint;
        if (ShowWordmark != wordmark)
            ShowWordmark = wordmark;

        return base.ArrangeOverride(finalSize);
    }

    #endregion Methods
}

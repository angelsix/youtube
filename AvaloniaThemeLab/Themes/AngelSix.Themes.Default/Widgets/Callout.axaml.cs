using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AngelSix.Themes.Default;

[UiSnippet(Template = """
    <ui:Callout Title="$Title$" Accent.Kind="Info">
        <TextBlock Text="$Body$" TextWrapping="Wrap" />$end$
    </ui:Callout>
    """)]
public partial class Callout : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Title { get; set; }

    [Styled, Content]
    public partial object? Body { get; set; }

    #endregion Properties

    #region Constructors

    public Callout() => InitializeComponent();

    #endregion Constructors
}

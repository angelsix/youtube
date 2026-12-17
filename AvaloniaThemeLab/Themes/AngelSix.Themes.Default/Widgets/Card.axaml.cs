using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AngelSix.Themes.Default;

[UiSnippet(Template = """
    <ui:Card>
        <ui:Card.Header>
            <ui:HeadingBlock Eyebrow="$Eyebrow$" Title="$Title$" Description="$Description$" />
        </ui:Card.Header>
        $end$
        <ui:Card.Footer>
            <Button Content="$Action$" />
        </ui:Card.Footer>
    </ui:Card>
    """)]
public partial class Card : UserControl
{
    #region Properties

    [Styled]
    public partial object? Header { get; set; }

    [Styled]
    public partial object? Footer { get; set; }

    [Styled, Content]
    public partial object? Body { get; set; }

    #endregion Properties

    #region Constructors

    public Card() => InitializeComponent();

    #endregion Constructors
}

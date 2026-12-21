using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AngelSix.Themes.Default;

[UiSnippet(Template = """
    <ui:AccentCard Accent.Kind="Primary">
        $end$
    </ui:AccentCard>
    """)]
public partial class AccentCard : UserControl
{
    #region Properties

    [Styled, Content]
    public partial object? Body { get; set; }

    #endregion Properties

    #region Constructors

    public AccentCard() => InitializeComponent();

    #endregion Constructors
}

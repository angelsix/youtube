using System.Collections.Generic;
using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>One accent swatch entry displayed inside an <see cref="AccentSwatchGrid"/>.</summary>
public sealed record AccentSwatchItem(string Name, string Role, AccentKind Accent);

[UiSnippet(Template = """
    <ui:AccentSwatchGrid ItemsSource="{Binding Swatches}" />$end$
    """)]
public partial class AccentSwatchGrid : UserControl
{
    #region Properties

    [Styled]
    public partial IEnumerable<AccentSwatchItem>? ItemsSource { get; set; }

    [Styled(Default = 5)]
    public partial int MaxColumns { get; set; }

    #endregion Properties

    #region Constructors

    public AccentSwatchGrid() => InitializeComponent();

    #endregion Constructors
}

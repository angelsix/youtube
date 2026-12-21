using System.Collections.Generic;
using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>One two-column row displayed inside a <see cref="KeyValueTable"/>.</summary>
public sealed record KeyValueRow(string Key, string Value)
{
    #region Properties

    public string? Language { get; init; }
    public bool IsCode => Language is not null;

    #endregion Properties
}

[UiSnippet(Template = """
    <ui:KeyValueTable KeyHeader="$KeyHeader$" ValueHeader="$ValueHeader$" ItemsSource="{Binding Rows}" />$end$
    """)]
public partial class KeyValueTable : UserControl
{
    #region Properties

    [Styled(Default = "Item")]
    public partial string KeyHeader { get; set; }

    [Styled(Default = "Details")]
    public partial string ValueHeader { get; set; }

    [Styled]
    public partial IEnumerable<KeyValueRow>? ItemsSource { get; set; }

    #endregion Properties

    #region Constructors

    public KeyValueTable() => InitializeComponent();

    #endregion Constructors
}

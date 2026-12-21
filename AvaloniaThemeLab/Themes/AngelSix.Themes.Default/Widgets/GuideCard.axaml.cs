using System.Windows.Input;
using AngelSix.ThemeEngine;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

[UiSnippet(Template = """
    <ui:GuideCard Title="$Title$" Description="$Description$" Icon="$Icon$" Accent.Kind="Primary" />$end$
    """)]
public partial class GuideCard : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Title { get; set; }

    [Styled(Default = "")]
    public partial string Description { get; set; }

    [Styled(Default = nameof(ThemeIconGallery.CodeMark))]
    public partial string Icon { get; set; }

    [Styled(Default = "Read section")]
    public partial string ActionText { get; set; }

    [Styled]
    public partial ICommand? Command { get; set; }

    [Styled]
    public partial object? CommandParameter { get; set; }

    #endregion Properties

    #region Constructors

    public GuideCard() => InitializeComponent();

    #endregion Constructors
}

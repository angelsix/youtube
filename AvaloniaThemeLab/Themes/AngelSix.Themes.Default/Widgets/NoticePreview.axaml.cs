using AngelSix.ThemeEngine.Generated;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public sealed record NoticeScene(string Title, string Detail, string Icon, AccentKind Accent);

public partial class NoticePreview : UserControl
{
    #region Constructors

    public NoticePreview() => InitializeComponent();

    #endregion Constructors
}

using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public sealed record ProjectScene(string Title, string Detail);

public partial class ProjectPreview : UserControl
{
    #region Constructors

    public ProjectPreview() => InitializeComponent();

    #endregion Constructors
}

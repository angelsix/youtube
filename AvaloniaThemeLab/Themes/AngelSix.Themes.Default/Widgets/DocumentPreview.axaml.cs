using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public sealed record DocumentScene(string Label, string Title, string Detail);

public partial class DocumentPreview : UserControl
{
    public DocumentPreview() => InitializeComponent();
}

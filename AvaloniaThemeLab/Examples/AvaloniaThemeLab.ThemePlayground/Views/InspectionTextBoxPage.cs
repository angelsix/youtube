using Avalonia;
using Avalonia.Controls;

namespace AvaloniaThemeLab.ThemePlayground.Views;

public sealed class InspectionTextBoxPage : Avalonia.Controls.UserControl
{
    public InspectionTextBoxPage() => Content = new AngelSix.ThemeEngine.Controls.LightDarkPreview
    {
        Title = "TextBox",
        ContentTemplate = (Avalonia.Controls.Templates.IDataTemplate)Application.Current!.FindResource("TextBoxPreview")!,
    };
}

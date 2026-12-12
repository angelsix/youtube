using Avalonia;
using Avalonia.Controls;

namespace AvaloniaThemeLab.ThemePlayground.Views;

public sealed class InspectionComboBoxPage : Avalonia.Controls.UserControl
{
    public InspectionComboBoxPage() => Content = new AngelSix.ThemeEngine.Controls.LightDarkPreview
    {
        Title = "ComboBox",
        ContentTemplate = (Avalonia.Controls.Templates.IDataTemplate)Application.Current!.FindResource("ComboBoxPreview")!,
    };
}

using Avalonia;
using Avalonia.Controls;

namespace AvaloniaThemeLab.ThemePlayground.Views;

public sealed class InspectionNumericUpDownPage : Avalonia.Controls.UserControl
{
    public InspectionNumericUpDownPage() => Content = new AngelSix.ThemeEngine.Controls.LightDarkPreview
    {
        Title = "NumericUpDown",
        ContentTemplate = (Avalonia.Controls.Templates.IDataTemplate)Application.Current!.FindResource("NumericUpDownPreview")!,
    };
}

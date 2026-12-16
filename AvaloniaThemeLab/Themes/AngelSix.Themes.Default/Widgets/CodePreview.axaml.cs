using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public partial class CodePreview : UserControl
{
    public static readonly StyledProperty<string> CodeProperty =
        AvaloniaProperty.Register<CodePreview, string>(nameof(Code), "");

    public static readonly StyledProperty<string> LanguageProperty =
        AvaloniaProperty.Register<CodePreview, string>(nameof(Language), "");

    public string Code { get => GetValue(CodeProperty); set => SetValue(CodeProperty, value); }
    public string Language { get => GetValue(LanguageProperty); set => SetValue(LanguageProperty, value); }

    public CodePreview() => InitializeComponent();
}

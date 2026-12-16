using Avalonia;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AngelSix.Themes.Default;

public partial class PreviewWindow : UserControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<PreviewWindow, string>(nameof(Title), "");

    public static readonly StyledProperty<object?> BodyProperty =
        AvaloniaProperty.Register<PreviewWindow, object?>(nameof(Body), null);

    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    [Content]
    public object? Body { get => GetValue(BodyProperty); set => SetValue(BodyProperty, value); }

    public PreviewWindow() => InitializeComponent();
}

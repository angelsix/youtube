using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public partial class HeadingBlock : UserControl
{
    public static readonly StyledProperty<string> EyebrowProperty =
        AvaloniaProperty.Register<HeadingBlock, string>(nameof(Eyebrow), "");

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<HeadingBlock, string>(nameof(Title), "");

    public static readonly StyledProperty<string> DescriptionProperty =
        AvaloniaProperty.Register<HeadingBlock, string>(nameof(Description), "");

    public string Eyebrow { get => GetValue(EyebrowProperty); set => SetValue(EyebrowProperty, value); }
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Description { get => GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }

    public HeadingBlock() => InitializeComponent();
}

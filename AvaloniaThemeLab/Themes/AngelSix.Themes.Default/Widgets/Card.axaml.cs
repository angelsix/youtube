using Avalonia;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AngelSix.Themes.Default;

public partial class Card : UserControl
{
    public static readonly StyledProperty<object?> HeaderProperty =
        AvaloniaProperty.Register<Card, object?>(nameof(Header), null);

    public static readonly StyledProperty<object?> FooterProperty =
        AvaloniaProperty.Register<Card, object?>(nameof(Footer), null);

    public static readonly StyledProperty<object?> BodyProperty =
        AvaloniaProperty.Register<Card, object?>(nameof(Body), null);

    public object? Header { get => GetValue(HeaderProperty); set => SetValue(HeaderProperty, value); }
    public object? Footer { get => GetValue(FooterProperty); set => SetValue(FooterProperty, value); }
    [Content]
    public object? Body { get => GetValue(BodyProperty); set => SetValue(BodyProperty, value); }

    public Card() => InitializeComponent();
}

using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AngelSix.Themes.Default;

public partial class Sticker : UserControl
{
    public static readonly StyledProperty<string> CaptionProperty =
        AvaloniaProperty.Register<Sticker, string>(nameof(Caption), "");

    public static readonly StyledProperty<object?> BodyProperty =
        AvaloniaProperty.Register<Sticker, object?>(nameof(Body), null);

    public string Caption { get => GetValue(CaptionProperty); set => SetValue(CaptionProperty, value); }
    [Content]
    public object? Body { get => GetValue(BodyProperty); set => SetValue(BodyProperty, value); }

    public static FuncMultiValueConverter<object, ITransform?> Lift { get; } =
        new(values => values.Skip(1).Any(value => value is true) ? values[0] as ITransform : null);

    public Sticker() => InitializeComponent();
}

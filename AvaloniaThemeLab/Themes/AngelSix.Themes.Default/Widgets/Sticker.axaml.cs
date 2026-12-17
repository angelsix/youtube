using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AngelSix.Themes.Default;

public partial class Sticker : UserControl
{
    #region Properties

    [Styled(Default = "")]
    public partial string Caption { get; set; }

    [Styled, Content]
    public partial object? Body { get; set; }

    public static FuncMultiValueConverter<object, ITransform?> Lift { get; } =
        new(values => values.Skip(1).Any(value => value is true) ? values[0] as ITransform : null);

    #endregion Properties

    #region Constructors

    public Sticker() => InitializeComponent();

    #endregion Constructors
}

using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public enum TypographyRole { Standard, Heading, Subheading, Eyebrow, Caption }

public sealed partial class Typography
{
    #region Properties

    [Attached<TextBlock>]
    public static readonly AttachedProperty<TypographyRole> KindProperty;

    #endregion Properties
}

public enum CollectionFace { Standard, Bare }

public sealed partial class ItemsFace
{
    #region Properties

    [Attached<ItemsControl>]
    public static readonly AttachedProperty<CollectionFace> KindProperty;

    #endregion Properties
}

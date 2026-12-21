using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

/// <summary>The role of a button in a page action row.</summary>
public enum ButtonRole { Standard, Primary, Secondary, Round, Navigation, Current, Bare, MenuItem }

/// <summary>Opt a button into the shared page action sizes and faces.</summary>
public sealed partial class ButtonFace
{
    #region Properties

    [Attached<Button>]
    public static readonly AttachedProperty<ButtonRole> KindProperty;

    #endregion Properties
}

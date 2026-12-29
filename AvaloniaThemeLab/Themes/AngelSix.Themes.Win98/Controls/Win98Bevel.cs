using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Win98;

/// <summary>Classic Windows 98 3D bevel surface style.</summary>
public enum Win98BevelKind
{
    None,
    Raised,
    Sunken,
    Window,
    StatusField,
    Taskbar
}

/// <summary>Attached bevel styling for Borders and Panels in Windows 98 views.</summary>
public sealed partial class Win98Bevel
{
    #region Properties

    [Attached<Border>]
    public static readonly AttachedProperty<Win98BevelKind> KindProperty;

    #endregion Properties
}

/// <summary>Attached button role flags for Windows 98 buttons (such as the outer black default-button frame or caption chrome buttons).</summary>
public sealed partial class Win98Button
{
    #region Properties

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsDefaultProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsTitleBarButtonProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsTaskbarButtonProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsTaskbarActiveProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsDesktopIconProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsDesktopIconSelectedProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsMineCellProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsMineCellRevealedProperty;

    [Attached<Button>]
    public static readonly AttachedProperty<bool> IsMineCellExplodedProperty;

    #endregion Properties
}

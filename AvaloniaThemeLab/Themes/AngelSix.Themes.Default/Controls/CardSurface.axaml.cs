using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public enum CardKind { Standard, Raised, Inset, Window, Accent }

/// <summary>Shared surfaces for chapters and examples.</summary>
public sealed partial class CardSurface
{
    #region Properties

    [Attached<Border>]
    public static readonly AttachedProperty<CardKind> KindProperty;

    #endregion Properties
}

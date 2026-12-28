using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;

namespace AngelSix.Themes.Default;

public enum CardKind { Standard, Raised, Inset, Window, Accent }

/// <summary>Shared surfaces for chapters and examples; automatically participates in theme-wide LiquidGlass when enabled.</summary>
public sealed partial class CardSurface
{
    #region Properties

    [Attached<Border>]
    public static readonly AttachedProperty<CardKind> KindProperty;

    #endregion Properties

    #region Methods

    private static void OnKindChanged(Border border, AvaloniaPropertyChangedEventArgs args)
    {
        if (args.NewValue is CardKind kind && (kind == CardKind.Raised || kind == CardKind.Accent))
            SurfaceEffect.AttachThemeGlass(border);
        else
            SurfaceEffect.DetachThemeGlass(border);
    }

    #endregion Methods
}
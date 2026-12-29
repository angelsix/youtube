using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>Attached editor helpers for <see cref="TextBox"/> (such as toggling word-wrap alongside horizontal scrollbar visibility).</summary>
public sealed partial class TextBoxBehavior
{
    #region Properties

    /// <summary>When <see langword="true"/>, wraps text and disables the horizontal scrollbar; when <see langword="false"/>, disables wrap and enables auto horizontal scrolling.</summary>
    [Attached<TextBox>]
    public static readonly AttachedProperty<bool> WordWrapProperty;

    #endregion Properties

    #region Methods

    private static void OnWordWrapChanged(TextBox textBox, AvaloniaPropertyChangedEventArgs args)
    {
        var wrap = args.GetNewValue<bool>();
        textBox.TextWrapping = wrap ? TextWrapping.Wrap : TextWrapping.NoWrap;
        ScrollViewer.SetHorizontalScrollBarVisibility(textBox, wrap ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto);
    }

    #endregion Methods
}

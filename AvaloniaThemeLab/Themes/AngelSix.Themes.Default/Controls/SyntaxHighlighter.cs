using System;
using System.Collections.Generic;
using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Utilities;

namespace AngelSix.Themes.Default;

/// <summary>Selectable source text highlighted with the built-in pure C# <see cref="SyntaxTokenizer"/> and active theme inks.</summary>
[UiSnippet(Exclude = true)]
public sealed partial class SyntaxHighlighter : SelectableTextBlock
{
    #region Properties

    [Styled(Default = "text", AffectsMeasure = true)]
    public partial string Language { get; set; }

    [Styled(AffectsMeasure = true)]
    public partial CodePalette Palette { get; set; }

    protected override Type StyleKeyOverride => typeof(SelectableTextBlock);

    #endregion Properties

    #region Methods

    private void OnLanguageChanged() => InvalidateTextLayout();
    private void OnPaletteChanged() => InvalidateTextLayout();

    protected override TextLayout CreateTextLayout(string? text)
    {
        if (string.IsNullOrEmpty(text) || SelectionStart != SelectionEnd)
            return base.CreateTextLayout(text);

        var tokens = SyntaxTokenizer.Tokenize(text, Language);
        if (tokens.Count == 0)
            return base.CreateTextLayout(text);

        var typeface = new Typeface(FontFamily, FontStyle, FontWeight, FontStretch);
        var spans = new List<ValueSpan<TextRunProperties>>(tokens.Count);

        GenericTextRunProperties? keywordProps = null;
        GenericTextRunProperties? identifierProps = null;
        GenericTextRunProperties? literalProps = null;
        GenericTextRunProperties? commentProps = null;
        GenericTextRunProperties? numberProps = null;

        foreach (var token in tokens)
        {
            var props = token.Kind switch
            {
                SyntaxTokenKind.Keyword => keywordProps ??= CreateRunProperties(typeface, Palette.Keyword),
                SyntaxTokenKind.Identifier => identifierProps ??= CreateRunProperties(typeface, Palette.Identifier),
                SyntaxTokenKind.Literal => literalProps ??= CreateRunProperties(typeface, Palette.Literal),
                SyntaxTokenKind.Comment => commentProps ??= CreateRunProperties(typeface, Palette.Comment),
                SyntaxTokenKind.Number => numberProps ??= CreateRunProperties(typeface, Palette.Number),
                _ => null
            };

            if (props is not null)
                spans.Add(new(token.Start, token.Length, props));
        }

        var size = GetMaxSizeFromConstraint();
        return new TextLayout(text, typeface, FontSize, Foreground, TextAlignment, TextWrapping, TextTrimming,
            TextDecorations, FlowDirection, size.Width, size.Height, LineHeight, LetterSpacing, MaxLines, FontFeatures, spans);
    }

    private GenericTextRunProperties CreateRunProperties(Typeface typeface, Color colour)
        => new(typeface, FontSize, foregroundBrush: new SolidColorBrush(colour));

    #endregion Methods
}

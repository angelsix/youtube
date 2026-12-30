using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>Foreground roles for syntax tokens, independent of the tokenizer and font.</summary>
public readonly record struct CodePalette(Color Keyword, Color Identifier, Color Literal, Color Comment, Color Number)
{
    #region Methods

    /// <summary>Maps a semantic <see cref="SyntaxTokenKind"/> to its foreground colour, or <see langword="null"/> for plain text.</summary>
    public Color? Resolve(SyntaxTokenKind kind) => kind switch
    {
        SyntaxTokenKind.Keyword => Keyword,
        SyntaxTokenKind.Identifier => Identifier,
        SyntaxTokenKind.Literal => Literal,
        SyntaxTokenKind.Comment => Comment,
        SyntaxTokenKind.Number => Number,
        _ => null
    };

    #endregion Methods
}

public partial class DefaultTheme
{
    #region Properties

    // Theme Exception: FontFamily: Platform-native monospace fallback chain for syntax-highlighted code blocks.
    public virtual FontFamily CodeFont => new("Menlo, Consolas, DejaVu Sans Mono, monospace");
    public virtual CodePalette Syntax => EffectiveIsDark
        ? new(Color.Parse("#FFAD88"), Color.Parse("#90D1FF"), Color.Parse("#B2DE9E"), Color.Parse("#ADB6AA"), Color.Parse("#E1B4FF"))
        : new(Color.Parse("#933C28"), Color.Parse("#175C82"), Color.Parse("#376331"), Color.Parse("#65655F"), Color.Parse("#75478C"));

    #endregion Properties
}

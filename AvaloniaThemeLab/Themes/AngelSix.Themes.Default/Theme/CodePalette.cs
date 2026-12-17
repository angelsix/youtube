using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>Foreground roles for syntax scopes, independent of the grammar and font.</summary>
public readonly record struct CodePalette(Color Keyword, Color Identifier, Color Literal, Color Comment, Color Number)
{
    #region Methods

    internal Color? Resolve(IEnumerable<string> scopes)
    {
        foreach (var scope in scopes.Reverse())
        {
            if (scope.StartsWith("comment.")) return Comment;
            if (scope.StartsWith("constant.numeric")) return Number;
            if (scope.StartsWith("entity.other.attribute-name") || scope.StartsWith("variable.") ||
                scope.StartsWith("entity.name.function")) return Identifier;
            if (scope.StartsWith("string.") || scope.StartsWith("constant.") ||
                scope.StartsWith("punctuation.definition.string")) return Literal;
            if (scope.StartsWith("keyword.") || scope.StartsWith("entity.name.") ||
                scope.StartsWith("storage.") || scope.StartsWith("support.") ||
                scope.StartsWith("punctuation.definition.tag")) return Keyword;
        }
        return null;
    }

    #endregion Methods
}

public partial class DefaultTheme
{
    #region Properties

    public virtual FontFamily CodeFont => new("Menlo, Consolas, DejaVu Sans Mono, monospace");
    public virtual CodePalette Syntax => EffectiveIsDark
        ? new(Color.Parse("#FFAD88"), Color.Parse("#90D1FF"), Color.Parse("#B2DE9E"), Color.Parse("#ADB6AA"), Color.Parse("#E1B4FF"))
        : new(Color.Parse("#933C28"), Color.Parse("#175C82"), Color.Parse("#376331"), Color.Parse("#65655F"), Color.Parse("#75478C"));

    #endregion Properties
}

using System.Text.RegularExpressions;
using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>Wrapping prose with token-coloured identifiers and backtick-delimited code.</summary>
[UiSnippet(Exclude = true)]
public sealed partial class InlineCodeText : TextBlock
{
    #region Properties

    [Styled]
    public partial string? Source { get; set; }

    [Styled]
    public partial CodePalette Palette { get; set; }

    [Styled]
    public partial FontFamily? CodeFont { get; set; }

    protected override Type StyleKeyOverride => typeof(TextBlock);

    #endregion Properties

    #region Methods

    [GeneratedRegex(@"`[^`\n]+`|\[[A-Za-z_][\w.<>]*\]|<[/]?[A-Za-z][^<>\n]*>|\{[a-zA-Z]+:[^{}]+\}|\b(?:[A-Z][a-z]+[A-Z0-9]\w*|[A-Za-z]+(?:\.\w+)+|true|false|null)\b(?:\.\w+)*")]
    private static partial Regex References();

    private void OnSourceChanged() => Rebuild();
    private void OnCodeFontChanged() => Rebuild();
    private void OnPaletteChanged() => Rebuild();

    private void Rebuild()
    {
        var text = Source ?? string.Empty;
        var runs = new InlineCollection();
        var start = 0;
        foreach (Match match in References().Matches(text))
        {
            if (match.Index > start)
                runs.Add(new Run(text[start..match.Index]));

            var code = match.Value.Trim('`');
            var colour = code switch
            {
                "true" or "false" or "null" => Palette.Literal,
                _ when code[0] is '[' or '<' => Palette.Keyword,
                _ => Palette.Identifier
            };
            runs.Add(new Run(code) { FontFamily = CodeFont ?? FontFamily, Foreground = new SolidColorBrush(colour) });
            start = match.Index + match.Length;
        }

        if (start < text.Length)
            runs.Add(new Run(text[start..]));
        Inlines = runs;
    }

    #endregion Methods
}

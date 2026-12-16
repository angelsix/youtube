using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Utilities;
using TextMateSharp.Grammars;
using TextMateSharp.Registry;

namespace AngelSix.Themes.Default;

/// <summary>Selectable source text with TextMate scopes mapped to the active theme's inks.</summary>
public sealed class SyntaxHighlighter : SelectableTextBlock
{
    public static readonly StyledProperty<string> LanguageProperty =
        AvaloniaProperty.Register<SyntaxHighlighter, string>(nameof(Language), "text");
    public static readonly StyledProperty<CodePalette> PaletteProperty =
        AvaloniaProperty.Register<SyntaxHighlighter, CodePalette>(nameof(Palette));

    public string Language { get => GetValue(LanguageProperty); set => SetValue(LanguageProperty, value); }
    public CodePalette Palette { get => GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
    private static Lazy<RegistryOptions> Options { get; } = new(() => new RegistryOptions(ThemeName.DarkPlus));
    private static Lazy<Registry> RegistryCache { get; } = new(() => new Registry(Options.Value));

    protected override Type StyleKeyOverride => typeof(SelectableTextBlock);

    static SyntaxHighlighter()
    {
        LanguageProperty.Changed.AddClassHandler<SyntaxHighlighter>(Refresh);
        PaletteProperty.Changed.AddClassHandler<SyntaxHighlighter>(Refresh);
    }

    private static void Refresh(SyntaxHighlighter text, AvaloniaPropertyChangedEventArgs change)
    {
        text.InvalidateTextLayout();
        text.InvalidateMeasure();
    }

    protected override TextLayout CreateTextLayout(string? text)
    {
        if (string.IsNullOrEmpty(text) || SelectionStart != SelectionEnd)
            return base.CreateTextLayout(text);

        var extension = Language.Trim().TrimStart('.').ToLowerInvariant() switch
        {
            "c#" or "csharp" => "cs",
            "c++" => "cpp",
            "axaml" or "xaml" => "xml",
            "javascript" => "js",
            "typescript" => "ts",
            "python" => "py",
            var name => name
        };
        var language = Options.Value.GetLanguageByExtension("." + extension);
        if (language == null || RegistryCache.Value.LoadGrammar(Options.Value.GetScopeByLanguageId(language.Id)) is not { } grammar)
            return base.CreateTextLayout(text);

        var typeface = new Typeface(FontFamily, FontStyle, FontWeight, FontStretch);
        var spans = new List<ValueSpan<TextRunProperties>>();
        IStateStack? stack = null;
        var offset = 0;
        foreach (var line in text.Split('\n'))
        {
            var result = grammar.TokenizeLine(line, stack, TimeSpan.FromMilliseconds(100));
            stack = result.RuleStack;
            foreach (var token in result.Tokens)
            {
                var length = Math.Min(token.EndIndex, line.Length) - token.StartIndex;
                if (length <= 0 || Palette.Resolve(token.Scopes) is not { } colour)
                    continue;
                spans.Add(new(offset + token.StartIndex, length,
                    new GenericTextRunProperties(typeface, FontSize, foregroundBrush: new SolidColorBrush(colour))));
            }
            offset += line.Length + 1;
        }

        var size = GetMaxSizeFromConstraint();
        return new TextLayout(text, typeface, FontSize, Foreground, TextAlignment, TextWrapping, TextTrimming,
            TextDecorations, FlowDirection, size.Width, size.Height, LineHeight, LetterSpacing, MaxLines, FontFeatures, spans);
    }
}

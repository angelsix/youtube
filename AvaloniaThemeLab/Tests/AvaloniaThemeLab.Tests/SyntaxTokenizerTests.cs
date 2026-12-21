using System.Diagnostics;
using AngelSix.Themes.Default;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using Xunit;

namespace AvaloniaThemeLab.Tests;

/// <summary>Verifies the pure C# zero-dependency syntax tokenizer, CodePalette resolution, and SyntaxHighlighter layout.</summary>
public sealed class SyntaxTokenizerTests
{
    #region Methods

    [AvaloniaFact]
    public void Xaml_tokenizes_tags_attributes_literals_and_comments()
    {
        const string source = """
            <!-- Header -->
            <ui:AccentCard Accent.Kind="Primary">
                <TextBlock Text="Hello &amp; world" />
            </ui:AccentCard>
            """;

        var tokens = SyntaxTokenizer.Tokenize(source, "XAML");
        AssertValidSpans(source, tokens);

        AssertExactTokens(source, tokens,
            ("<!-- Header -->", SyntaxTokenKind.Comment),
            ("<ui:AccentCard", SyntaxTokenKind.Keyword),
            ("Accent.Kind", SyntaxTokenKind.Identifier),
            ("\"Primary\"", SyntaxTokenKind.Literal),
            (">", SyntaxTokenKind.Keyword),
            ("<TextBlock", SyntaxTokenKind.Keyword),
            ("Text", SyntaxTokenKind.Identifier),
            ("\"Hello &amp; world\"", SyntaxTokenKind.Literal),
            ("/>", SyntaxTokenKind.Keyword),
            ("</ui:AccentCard", SyntaxTokenKind.Keyword),
            (">", SyntaxTokenKind.Keyword));
    }

    [AvaloniaFact]
    public void Xaml_multiline_attributes_do_not_corrupt_following_attributes()
    {
        const string source = "<A x=\"one\r\ntwo\" y=\"ok\"/>";
        var tokens = SyntaxTokenizer.Tokenize(source, "xaml");
        AssertValidSpans(source, tokens);

        AssertExactTokens(source, tokens,
            ("<A", SyntaxTokenKind.Keyword),
            ("x", SyntaxTokenKind.Identifier),
            ("\"one\r\ntwo\"", SyntaxTokenKind.Literal),
            ("y", SyntaxTokenKind.Identifier),
            ("\"ok\"", SyntaxTokenKind.Literal),
            ("/>", SyntaxTokenKind.Keyword));
    }

    [AvaloniaFact]
    public void CSharp_nested_interpolated_string_does_not_leak_false_comment()
    {
        const string source = "var x = $\"{\"//\"}\"; int y = 1;";
        var tokens = SyntaxTokenizer.Tokenize(source, "cs");
        AssertValidSpans(source, tokens);

        AssertExactTokens(source, tokens,
            ("var", SyntaxTokenKind.Keyword),
            ("$\"{\"//\"}\"", SyntaxTokenKind.Literal),
            ("int", SyntaxTokenKind.Keyword),
            ("1", SyntaxTokenKind.Number));
    }

    [AvaloniaFact]
    public void CSharp_nested_interpolated_raw_string_keeps_following_code_intact()
    {
        const string source = "var s = $\"\"\"{\"\"\"a\"\"\"}\"\"\"; return 7;";
        var tokens = SyntaxTokenizer.Tokenize(source, "cs");
        AssertValidSpans(source, tokens);

        AssertExactTokens(source, tokens,
            ("var", SyntaxTokenKind.Keyword),
            ("$\"\"\"{\"\"\"a\"\"\"}\"\"\"", SyntaxTokenKind.Literal),
            ("return", SyntaxTokenKind.Keyword),
            ("7", SyntaxTokenKind.Number));
    }

    [AvaloniaFact]
    public void CSharp_repeated_dollar_prefixes_stay_linear_time()
    {
        var input = new string('$', 80_000) + "x";
        var sw = Stopwatch.StartNew();
        var tokens = SyntaxTokenizer.Tokenize(input, "cs");
        sw.Stop();

        Assert.Empty(tokens);
        Assert.True(sw.ElapsedMilliseconds < 250, $"Expected linear-time scan (<250ms), took {sw.ElapsedMilliseconds}ms");
    }

    [AvaloniaFact]
    public void CSharp_unicode_combining_mark_in_identifier_does_not_split_keyword()
    {
        const string source = "int a\u0301class = 1;";
        var tokens = SyntaxTokenizer.Tokenize(source, "cs");
        AssertValidSpans(source, tokens);

        AssertExactTokens(source, tokens,
            ("int", SyntaxTokenKind.Keyword),
            ("1", SyntaxTokenKind.Number));
    }

    [AvaloniaFact]
    public void CSharp_tokenizes_keywords_strings_numbers_comments_and_preprocessor()
    {
        const string source = """"
            #region Theme
            // Single-line comment
            /* Multi-line
               comment */
            public sealed class BrandTheme : DefaultTheme
            {
                public double Scale => 1.5d;
                public int Mask => 0xFF_00;
                public string Path => @"C:\temp\""quoted""";
                public string Raw => """hello "world" """;
                public bool Active => true;
                public string Escape => @class;
                public void Run() => Apply(42);
            }
            #endregion
            """";

        var tokens = SyntaxTokenizer.Tokenize(source, "C#");
        AssertValidSpans(source, tokens);

        AssertHasToken(source, tokens, "#region", SyntaxTokenKind.Keyword);
        AssertHasToken(source, tokens, "// Single-line comment", SyntaxTokenKind.Comment);
        AssertHasToken(source, tokens, "/* Multi-line\n   comment */", SyntaxTokenKind.Comment);
        AssertHasToken(source, tokens, "BrandTheme", SyntaxTokenKind.Identifier);
        AssertHasToken(source, tokens, "1.5d", SyntaxTokenKind.Number);
        AssertHasToken(source, tokens, "0xFF_00", SyntaxTokenKind.Number);
        AssertHasToken(source, tokens, "@\"C:\\temp\\\"\"quoted\"\"\"", SyntaxTokenKind.Literal);
        AssertHasToken(source, tokens, "\"\"\"hello \"world\" \"\"\"", SyntaxTokenKind.Literal);
        AssertHasToken(source, tokens, "true", SyntaxTokenKind.Literal);
        AssertHasToken(source, tokens, "Apply", SyntaxTokenKind.Identifier);
        AssertHasToken(source, tokens, "42", SyntaxTokenKind.Number);
        Assert.DoesNotContain(tokens, t => Slice(source, t) == "@class" && t.Kind == SyntaxTokenKind.Keyword);
    }

    [AvaloniaFact]
    public void Json_and_jsonc_distinguish_keys_even_with_intervening_comments()
    {
        const string source = "{\"a\" /* key */ : 2, \"b\": \"ok\", \"c\": -4.5e1, \"d\": true}";
        var tokens = SyntaxTokenizer.Tokenize(source, "jsonc");
        AssertValidSpans(source, tokens);

        AssertExactTokens(source, tokens,
            ("\"a\"", SyntaxTokenKind.Identifier),
            ("/* key */", SyntaxTokenKind.Comment),
            ("2", SyntaxTokenKind.Number),
            ("\"b\"", SyntaxTokenKind.Identifier),
            ("\"ok\"", SyntaxTokenKind.Literal),
            ("\"c\"", SyntaxTokenKind.Identifier),
            ("-4.5e1", SyntaxTokenKind.Number),
            ("\"d\"", SyntaxTokenKind.Identifier),
            ("true", SyntaxTokenKind.Literal));
    }

    [AvaloniaFact]
    public void Shell_dollar_hash_is_parameter_not_comment()
    {
        const string source = "echo $#; echo $HOME # tail";
        var tokens = SyntaxTokenizer.Tokenize(source, "sh");
        AssertValidSpans(source, tokens);

        AssertExactTokens(source, tokens,
            ("echo", SyntaxTokenKind.Keyword),
            ("$#", SyntaxTokenKind.Identifier),
            ("echo", SyntaxTokenKind.Keyword),
            ("$HOME", SyntaxTokenKind.Identifier),
            ("# tail", SyntaxTokenKind.Comment));
    }

    [AvaloniaFact]
    public void Python_escaped_line_continuation_handles_crlf_and_lf_identically()
    {
        const string crlf = "s = \"a\\\r\nb\"; print(1)";
        const string lf = "s = \"a\\\nb\"; print(1)";

        var crlfTokens = SyntaxTokenizer.Tokenize(crlf, "py");
        var lfTokens = SyntaxTokenizer.Tokenize(lf, "py");

        AssertValidSpans(crlf, crlfTokens);
        AssertValidSpans(lf, lfTokens);

        AssertExactTokens(crlf, crlfTokens,
            ("\"a\\\r\nb\"", SyntaxTokenKind.Literal),
            ("print", SyntaxTokenKind.Identifier),
            ("1", SyntaxTokenKind.Number));
        AssertExactTokens(lf, lfTokens,
            ("\"a\\\nb\"", SyntaxTokenKind.Literal),
            ("print", SyntaxTokenKind.Identifier),
            ("1", SyntaxTokenKind.Number));
    }

    [AvaloniaFact]
    public void Css_java_and_sql_tokenize_accurately()
    {
        const string css = "a{margin:-10px;color:#abc}";
        var cssTokens = SyntaxTokenizer.Tokenize(css, "css");
        AssertValidSpans(css, cssTokens);
        AssertExactTokens(css, cssTokens,
            ("margin", SyntaxTokenKind.Identifier),
            ("-10px", SyntaxTokenKind.Number),
            ("color", SyntaxTokenKind.Identifier),
            ("#abc", SyntaxTokenKind.Number));

        const string java = "package demo; import java.util.List;";
        var javaTokens = SyntaxTokenizer.Tokenize(java, "java");
        AssertValidSpans(java, javaTokens);
        AssertExactTokens(java, javaTokens,
            ("package", SyntaxTokenKind.Keyword),
            ("import", SyntaxTokenKind.Keyword),
            ("List", SyntaxTokenKind.Identifier));

        const string sql = "SELECT 1 -- comment";
        var sqlTokens = SyntaxTokenizer.Tokenize(sql, "sql");
        AssertValidSpans(sql, sqlTokens);
        AssertExactTokens(sql, sqlTokens,
            ("SELECT", SyntaxTokenKind.Keyword),
            ("1", SyntaxTokenKind.Number),
            ("-- comment", SyntaxTokenKind.Comment));
    }

    [AvaloniaTheory]
    [InlineData("", "C#")]
    [InlineData("plain text", "")]
    [InlineData("plain text", "unknown-lang")]
    [InlineData("<!-- unclosed comment", "xaml")]
    [InlineData("<Button Text=\"unclosed", "xaml")]
    [InlineData("/* unclosed comment", "cs")]
    [InlineData("var s = \"unclosed", "cs")]
    [InlineData("var r = \"\"\"unclosed", "cs")]
    [InlineData("var i = $\"{unclosed", "cs")]
    public void Malformed_or_empty_inputs_never_throw_and_stay_in_bounds(string source, string language)
    {
        var tokens = SyntaxTokenizer.Tokenize(source, language);
        AssertValidSpans(source, tokens);
    }

    [AvaloniaFact]
    public void CodePalette_resolves_every_token_kind()
    {
        var palette = new CodePalette(Colors.Red, Colors.Blue, Colors.Green, Colors.Gray, Colors.Purple);

        Assert.Equal(Colors.Red, palette.Resolve(SyntaxTokenKind.Keyword));
        Assert.Equal(Colors.Blue, palette.Resolve(SyntaxTokenKind.Identifier));
        Assert.Equal(Colors.Green, palette.Resolve(SyntaxTokenKind.Literal));
        Assert.Equal(Colors.Gray, palette.Resolve(SyntaxTokenKind.Comment));
        Assert.Equal(Colors.Purple, palette.Resolve(SyntaxTokenKind.Number));
        Assert.Null(palette.Resolve(SyntaxTokenKind.Plain));
    }

    [AvaloniaFact]
    public void SyntaxHighlighter_lays_out_csharp_and_xaml_without_external_grammars()
    {
        var theme = new DefaultTheme();
        var cs = new SyntaxHighlighter
        {
            Language = "C#",
            Palette = theme.Syntax,
            Text = "public sealed class AppTheme : DefaultTheme { public double Scale => 1.25; }"
        };
        var xaml = new SyntaxHighlighter
        {
            Language = "XAML",
            Palette = theme.Syntax,
            Text = "<Button Content=\"Save\" Accent.Kind=\"Primary\" />"
        };
        var window = new Window
        {
            Content = new StackPanel { Children = { cs, xaml } },
            Width = 600,
            Height = 200
        };

        TestTheme.With(null);
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();

            Assert.True(cs.Bounds.Width > 0 && cs.Bounds.Height > 0);
            Assert.True(xaml.Bounds.Width > 0 && xaml.Bounds.Height > 0);
        }
        finally
        {
            window.Close();
        }
    }

    private static void AssertValidSpans(string source, IReadOnlyList<SyntaxToken> tokens)
    {
        var previousEnd = 0;
        foreach (var token in tokens)
        {
            Assert.True(token.Start >= previousEnd, $"Overlapping or unsorted token at {token.Start} (prev end {previousEnd})");
            Assert.True(token.Length > 0, $"Empty token at {token.Start}");
            Assert.True(token.Start + token.Length <= source.Length, $"Out-of-bounds token {token.Start}+{token.Length} > {source.Length}");
            previousEnd = token.Start + token.Length;
        }
    }

    private static void AssertExactTokens(string source, IReadOnlyList<SyntaxToken> tokens, params (string Text, SyntaxTokenKind Kind)[] expected)
    {
        var actual = tokens.Select(t => (Slice(source, t), t.Kind)).ToArray();
        Assert.Equal(expected, actual);
    }

    private static void AssertHasToken(string source, IReadOnlyList<SyntaxToken> tokens, string expectedText, SyntaxTokenKind expectedKind)
    {
        Assert.Contains(tokens, t => t.Kind == expectedKind && Slice(source, t) == expectedText);
    }

    private static string Slice(string source, SyntaxToken token) => source.Substring(token.Start, token.Length);

    #endregion Methods
}

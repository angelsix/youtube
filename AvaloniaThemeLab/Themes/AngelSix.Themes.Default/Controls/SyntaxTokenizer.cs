using System;
using System.Collections.Generic;
using System.Globalization;

namespace AngelSix.Themes.Default;

/// <summary>Semantic token categories mapped to <see cref="CodePalette"/> inks.</summary>
public enum SyntaxTokenKind
{
    Plain,
    Keyword,
    Identifier,
    Literal,
    Comment,
    Number
}

/// <summary>A non-overlapping, in-bounds source span produced by <see cref="SyntaxTokenizer"/>.</summary>
public readonly record struct SyntaxToken(int Start, int Length, SyntaxTokenKind Kind);

/// <summary>
/// Pure C#, zero-dependency, linear-time lexical tokenizer for <see cref="SyntaxHighlighter"/>.
/// Supports XAML/XML/HTML, C#, C++/C, Java, JSON/JSONC, JS/TS, CSS/SCSS, Shell/Bash/PowerShell, Python, and SQL.
/// </summary>
public static class SyntaxTokenizer
{
    #region Fields

    private static readonly HashSet<string> cSharpKeywords = new(StringComparer.Ordinal)
    {
        "abstract", "and", "as", "async", "await", "base", "bool", "break", "byte", "case", "catch",
        "char", "checked", "class", "const", "continue", "decimal", "default", "delegate", "do",
        "double", "dynamic", "else", "enum", "event", "explicit", "extern", "field", "file", "finally",
        "fixed", "float", "for", "foreach", "from", "get", "global", "goto", "group", "if", "implicit",
        "in", "init", "int", "interface", "internal", "into", "is", "join", "let", "lock", "long",
        "namespace", "new", "nint", "not", "nuint", "object", "operator", "or", "orderby", "out",
        "override", "params", "partial", "private", "protected", "public", "readonly", "record", "ref",
        "required", "return", "sbyte", "scoped", "sealed", "select", "set", "short", "sizeof",
        "stackalloc", "static", "string", "struct", "switch", "this", "throw", "try", "typeof", "uint",
        "ulong", "unchecked", "unsafe", "ushort", "using", "value", "var", "virtual", "void",
        "volatile", "when", "where", "while", "with", "yield"
    };

    private static readonly HashSet<string> javaCppKeywords = new(StringComparer.Ordinal)
    {
        "abstract", "assert", "auto", "bool", "boolean", "break", "byte", "case", "catch", "char",
        "class", "const", "constexpr", "continue", "default", "delete", "do", "double", "else", "enum",
        "explicit", "extends", "extern", "final", "finally", "float", "for", "friend", "goto", "if",
        "implements", "import", "inline", "instanceof", "int", "interface", "long", "mutable",
        "namespace", "native", "new", "noexcept", "operator", "package", "private", "protected",
        "public", "record", "return", "sealed", "short", "signed", "sizeof", "static", "struct",
        "super", "switch", "synchronized", "template", "this", "throw", "throws", "transient", "try",
        "typedef", "typename", "union", "unsigned", "using", "var", "virtual", "void", "volatile",
        "while"
    };

    private static readonly HashSet<string> cStyleLiterals = new(StringComparer.Ordinal)
    {
        "true", "false", "null", "nullptr"
    };

    private static readonly HashSet<string> jsKeywords = new(StringComparer.Ordinal)
    {
        "as", "async", "await", "break", "case", "catch", "class", "const", "continue", "debugger",
        "default", "delete", "do", "else", "enum", "export", "extends", "finally", "for", "from",
        "function", "get", "if", "implements", "import", "in", "instanceof", "interface", "let", "new",
        "of", "private", "protected", "public", "readonly", "return", "set", "static", "super",
        "switch", "this", "throw", "try", "type", "typeof", "var", "void", "while", "with", "yield"
    };

    private static readonly HashSet<string> jsLiterals = new(StringComparer.Ordinal)
    {
        "true", "false", "null", "undefined"
    };

    private static readonly HashSet<string> pythonKeywords = new(StringComparer.Ordinal)
    {
        "and", "as", "assert", "async", "await", "break", "class", "continue", "def", "del", "elif",
        "else", "except", "finally", "for", "from", "global", "if", "import", "in", "is", "lambda",
        "nonlocal", "not", "or", "pass", "raise", "return", "try", "while", "with", "yield"
    };

    private static readonly HashSet<string> pythonLiterals = new(StringComparer.Ordinal)
    {
        "True", "False", "None"
    };

    private static readonly HashSet<string> shellKeywords = new(StringComparer.Ordinal)
    {
        "brew", "case", "cd", "curl", "do", "done", "dotnet", "echo", "elif", "else", "esac", "exit",
        "export", "fi", "for", "function", "git", "guard", "if", "in", "local", "ls", "mkdir", "npm",
        "npx", "python", "python3", "return", "rm", "set", "then", "unset", "while"
    };

    private static readonly HashSet<string> sqlKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "all", "alter", "and", "as", "asc", "begin", "between", "by", "case", "commit", "constraint",
        "create", "cross", "default", "delete", "desc", "distinct", "drop", "else", "end", "exists",
        "foreign", "from", "full", "group", "having", "in", "index", "inner", "insert", "into", "is",
        "join", "key", "left", "like", "limit", "not", "offset", "on", "or", "order", "outer",
        "primary", "references", "right", "rollback", "select", "set", "table", "then", "top",
        "transaction", "union", "unique", "update", "values", "view", "when", "where"
    };

    private static readonly HashSet<string> sqlLiterals = new(StringComparer.OrdinalIgnoreCase)
    {
        "true", "false", "null"
    };

    #endregion Fields

    #region Methods

    /// <summary>Tokenizes <paramref name="text"/> for <paramref name="language"/> into non-overlapping spans.</summary>
    public static IReadOnlyList<SyntaxToken> Tokenize(string? text, string? language)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrWhiteSpace(language))
            return [];

        var lang = language.Trim().TrimStart('.').ToLowerInvariant();
        var tokens = new List<SyntaxToken>();

        switch (lang)
        {
            case "xaml" or "axaml" or "xml" or "html" or "htm" or "svg" or "csproj" or "props" or "targets":
                TokenizeMarkup(text, tokens);
                break;

            case "cs" or "csharp" or "c#":
                TokenizeCStyle(text, tokens, cSharpKeywords, cStyleLiterals, isCSharp: true, hasPreprocessor: true, backtickStrings: false);
                break;

            case "cpp" or "c++" or "c" or "java":
                TokenizeCStyle(text, tokens, javaCppKeywords, cStyleLiterals, isCSharp: false, hasPreprocessor: lang != "java", backtickStrings: false);
                break;

            case "js" or "javascript" or "ts" or "typescript" or "jsx" or "tsx":
                TokenizeCStyle(text, tokens, jsKeywords, jsLiterals, isCSharp: false, hasPreprocessor: false, backtickStrings: true);
                break;

            case "json" or "jsonc":
                TokenizeJson(text, tokens);
                break;

            case "css" or "scss":
                TokenizeCss(text, tokens);
                break;

            case "sh" or "bash" or "zsh" or "shell" or "cmd" or "ps1" or "powershell" or "command":
                TokenizeShell(text, tokens);
                break;

            case "py" or "python":
                TokenizePython(text, tokens);
                break;

            case "sql" or "tsql" or "pgsql" or "sqlite":
                TokenizeSql(text, tokens);
                break;
        }

        return tokens;
    }

    private static void TokenizeMarkup(string text, List<SyntaxToken> tokens)
    {
        var i = 0;
        var n = text.Length;

        while (i < n)
        {
            if (text[i] == '<')
            {
                // XML comment: <!-- ... -->
                if (StartsWith(text, i, "<!--"))
                {
                    var end = text.IndexOf("-->", i + 4, StringComparison.Ordinal);
                    var finish = end >= 0 ? end + 3 : n;
                    tokens.Add(new(i, finish - i, SyntaxTokenKind.Comment));
                    i = finish;
                    continue;
                }

                // CDATA section: <![CDATA[ ... ]]>
                if (StartsWith(text, i, "<![CDATA["))
                {
                    var end = text.IndexOf("]]>", i + 9, StringComparison.Ordinal);
                    var finish = end >= 0 ? end + 3 : n;
                    tokens.Add(new(i, finish - i, SyntaxTokenKind.Literal));
                    i = finish;
                    continue;
                }

                // Processing instruction or declaration: <? ... ?> or <!DOCTYPE ...>
                if (i + 1 < n && (text[i + 1] == '?' || text[i + 1] == '!'))
                {
                    var close = text[i + 1] == '?'
                        ? text.IndexOf("?>", i + 2, StringComparison.Ordinal)
                        : text.IndexOf('>', i + 2);
                    var finish = close >= 0 ? close + (text[i + 1] == '?' ? 2 : 1) : n;
                    tokens.Add(new(i, finish - i, SyntaxTokenKind.Keyword));
                    i = finish;
                    continue;
                }

                // Opening / closing tag: <TagName ... /> or </TagName>
                var tagStart = i;
                i++;
                if (i < n && text[i] == '/')
                    i++;

                var nameStart = i;
                while (i < n && IsMarkupNameChar(text[i]))
                    i++;

                if (i > nameStart)
                    tokens.Add(new(tagStart, i - tagStart, SyntaxTokenKind.Keyword));
                else
                    continue;

                // Scan attributes until '>' or '/>' (XML/XAML attributes may span multiple lines)
                while (i < n)
                {
                    while (i < n && char.IsWhiteSpace(text[i]))
                        i++;

                    if (i >= n)
                        break;

                    if (text[i] == '>')
                    {
                        tokens.Add(new(i, 1, SyntaxTokenKind.Keyword));
                        i++;
                        break;
                    }

                    if (text[i] == '/' && i + 1 < n && text[i + 1] == '>')
                    {
                        tokens.Add(new(i, 2, SyntaxTokenKind.Keyword));
                        i += 2;
                        break;
                    }

                    if (text[i] == '<')
                        break;

                    if (text[i] == '"' || text[i] == '\'')
                    {
                        var start = i;
                        i = ScanQuoted(text, i, text[i], allowEscapes: false, allowMultiLine: true);
                        tokens.Add(new(start, i - start, SyntaxTokenKind.Literal));
                        continue;
                    }

                    if (IsMarkupNameChar(text[i]))
                    {
                        var attrStart = i;
                        while (i < n && IsMarkupNameChar(text[i]))
                            i++;
                        tokens.Add(new(attrStart, i - attrStart, SyntaxTokenKind.Identifier));
                        continue;
                    }

                    i++;
                }

                continue;
            }

            // XML entity in text content: &amp; &#x20;
            if (text[i] == '&')
            {
                var semi = i + 1;
                while (semi < n && semi - i <= 12 && (char.IsLetterOrDigit(text[semi]) || text[semi] == '#'))
                    semi++;
                if (semi < n && text[semi] == ';' && semi > i + 1)
                {
                    tokens.Add(new(i, semi - i + 1, SyntaxTokenKind.Literal));
                    i = semi + 1;
                    continue;
                }
            }

            i++;
        }
    }

    private static void TokenizeCStyle(
        string text,
        List<SyntaxToken> tokens,
        HashSet<string> keywords,
        HashSet<string> literals,
        bool isCSharp,
        bool hasPreprocessor,
        bool backtickStrings)
    {
        var i = 0;
        var n = text.Length;
        var atLineStart = true;

        while (i < n)
        {
            var ch = text[i];

            if (ch is '\n' or '\r')
            {
                atLineStart = true;
                i++;
                continue;
            }

            if (char.IsWhiteSpace(ch))
            {
                i++;
                continue;
            }

            // Preprocessor directive (#region, #if, #include, etc.)
            if (hasPreprocessor && atLineStart && ch == '#')
            {
                var start = i;
                i++;
                while (i < n && char.IsWhiteSpace(text[i]) && text[i] is not ('\n' or '\r'))
                    i++;
                while (i < n && (char.IsLetterOrDigit(text[i]) || text[i] == '_'))
                    i++;
                tokens.Add(new(start, i - start, SyntaxTokenKind.Keyword));
                atLineStart = false;
                continue;
            }

            atLineStart = false;

            // Single-line comment: // ...
            if (ch == '/' && i + 1 < n && text[i + 1] == '/')
            {
                var start = i;
                i = ScanToLineEnd(text, i + 2);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Comment));
                continue;
            }

            // Multi-line comment: /* ... */
            if (ch == '/' && i + 1 < n && text[i + 1] == '*')
            {
                var start = i;
                var end = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                i = end >= 0 ? end + 2 : n;
                tokens.Add(new(start, i - start, SyntaxTokenKind.Comment));
                continue;
            }

            // C# raw / verbatim / interpolated strings (strictly O(n): skips dead $/$ runs once)
            if (isCSharp && (ch == '$' || ch == '@' || ch == '"'))
            {
                if (TryScanCSharpString(text, i, out var csStringEnd, out var deadPrefixEnd))
                {
                    tokens.Add(new(i, csStringEnd - i, SyntaxTokenKind.Literal));
                    i = csStringEnd;
                    continue;
                }

                if (deadPrefixEnd > i)
                {
                    i = deadPrefixEnd;
                    continue;
                }
            }

            // Standard quoted strings & char literals
            if (ch == '"' || ch == '\'' || (backtickStrings && ch == '`'))
            {
                var start = i;
                i = ScanQuoted(text, i, ch, allowEscapes: true, allowMultiLine: backtickStrings);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Literal));
                continue;
            }

            // Numbers
            if (char.IsDigit(ch))
            {
                var start = i;
                i = ScanNumber(text, i);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Number));
                continue;
            }

            // Identifiers & keywords
            if (IsIdentStart(ch) || (isCSharp && ch == '@' && i + 1 < n && IsIdentStart(text[i + 1])))
            {
                var start = i;
                var escaped = ch == '@';
                if (escaped)
                    i++;
                while (i < n && IsIdentPart(text[i]))
                    i++;

                var word = text.Substring(escaped ? start + 1 : start, i - (escaped ? start + 1 : start));
                if (!escaped && literals.Contains(word))
                    tokens.Add(new(start, i - start, SyntaxTokenKind.Literal));
                else if (!escaped && keywords.Contains(word))
                    tokens.Add(new(start, i - start, SyntaxTokenKind.Keyword));
                else if (IsFollowedByCall(text, i) || (word.Length > 0 && char.IsUpper(word[0])))
                    tokens.Add(new(start, i - start, SyntaxTokenKind.Identifier));

                continue;
            }

            i++;
        }
    }

    private static void TokenizeJson(string text, List<SyntaxToken> tokens)
    {
        var i = 0;
        var n = text.Length;

        while (i < n)
        {
            var ch = text[i];

            if (ch == '/' && i + 1 < n && text[i + 1] == '/')
            {
                var start = i;
                i = ScanToLineEnd(text, i + 2);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Comment));
                continue;
            }

            if (ch == '/' && i + 1 < n && text[i + 1] == '*')
            {
                var start = i;
                var end = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                i = end >= 0 ? end + 2 : n;
                tokens.Add(new(start, i - start, SyntaxTokenKind.Comment));
                continue;
            }

            if (ch == '"')
            {
                var start = i;
                i = ScanQuoted(text, i, '"', allowEscapes: true);
                var look = SkipWhitespaceAndCComments(text, i);
                var kind = look < n && text[look] == ':' ? SyntaxTokenKind.Identifier : SyntaxTokenKind.Literal;
                tokens.Add(new(start, i - start, kind));
                continue;
            }

            if (char.IsDigit(ch) || (ch == '-' && i + 1 < n && char.IsDigit(text[i + 1])))
            {
                var start = i;
                if (ch == '-')
                    i++;
                i = ScanNumber(text, i);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Number));
                continue;
            }

            if (IsIdentStart(ch))
            {
                var start = i;
                while (i < n && IsIdentPart(text[i]))
                    i++;
                var word = text.Substring(start, i - start);
                if (word is "true" or "false" or "null")
                    tokens.Add(new(start, i - start, SyntaxTokenKind.Literal));
                continue;
            }

            i++;
        }
    }

    private static void TokenizeCss(string text, List<SyntaxToken> tokens)
    {
        var i = 0;
        var n = text.Length;

        while (i < n)
        {
            var ch = text[i];

            if (ch == '/' && i + 1 < n && text[i + 1] == '*')
            {
                var start = i;
                var end = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                i = end >= 0 ? end + 2 : n;
                tokens.Add(new(start, i - start, SyntaxTokenKind.Comment));
                continue;
            }

            if (ch == '/' && i + 1 < n && text[i + 1] == '/')
            {
                var start = i;
                i = ScanToLineEnd(text, i + 2);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Comment));
                continue;
            }

            if (ch == '"' || ch == '\'')
            {
                var start = i;
                i = ScanQuoted(text, i, ch, allowEscapes: true);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Literal));
                continue;
            }

            if (ch == '@' && i + 1 < n && IsCssNameChar(text[i + 1]))
            {
                var start = i;
                i++;
                while (i < n && IsCssNameChar(text[i]))
                    i++;
                tokens.Add(new(start, i - start, SyntaxTokenKind.Keyword));
                continue;
            }

            if (ch == '#' && i + 1 < n && IsHexDigit(text[i + 1]))
            {
                var start = i;
                i++;
                while (i < n && IsHexDigit(text[i]))
                    i++;
                tokens.Add(new(start, i - start, SyntaxTokenKind.Number));
                continue;
            }

            if (char.IsDigit(ch) || (ch == '-' && i + 1 < n && char.IsDigit(text[i + 1])))
            {
                var start = i;
                if (ch == '-')
                    i++;
                i = ScanNumber(text, i);
                while (i < n && (char.IsLetter(text[i]) || text[i] == '%'))
                    i++;
                tokens.Add(new(start, i - start, SyntaxTokenKind.Number));
                continue;
            }

            if (IsCssNameChar(ch))
            {
                var start = i;
                while (i < n && IsCssNameChar(text[i]))
                    i++;
                var look = i;
                while (look < n && (text[look] == ' ' || text[look] == '\t'))
                    look++;
                if (look < n && text[look] == ':')
                    tokens.Add(new(start, i - start, SyntaxTokenKind.Identifier));
                continue;
            }

            i++;
        }
    }

    private static void TokenizeShell(string text, List<SyntaxToken> tokens)
    {
        var i = 0;
        var n = text.Length;

        while (i < n)
        {
            var ch = text[i];

            // POSIX shell comment: '#' starts a comment only at line start or after whitespace
            if (ch == '#' && (i == 0 || char.IsWhiteSpace(text[i - 1])))
            {
                var start = i;
                i = ScanToLineEnd(text, i + 1);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Comment));
                continue;
            }

            if (ch == '"' || ch == '\'')
            {
                var start = i;
                i = ScanQuoted(text, i, ch, allowEscapes: ch == '"', allowMultiLine: true);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Literal));
                continue;
            }

            if (ch == '$')
            {
                var start = i;
                i++;
                if (i < n && text[i] == '{')
                {
                    var close = text.IndexOf('}', i + 1);
                    i = close >= 0 ? close + 1 : n;
                }
                else if (i < n && (text[i] is '#' or '?' or '$' or '!' or '*' or '@' or '-' || char.IsDigit(text[i])))
                {
                    i++;
                }
                else
                {
                    while (i < n && IsIdentPart(text[i]))
                        i++;
                }

                if (i > start + 1)
                    tokens.Add(new(start, i - start, SyntaxTokenKind.Identifier));
                continue;
            }

            if (ch == '-' && i + 1 < n && (char.IsLetter(text[i + 1]) || text[i + 1] == '-') &&
                (i == 0 || char.IsWhiteSpace(text[i - 1])))
            {
                var start = i;
                while (i < n && !char.IsWhiteSpace(text[i]) && text[i] != '=')
                    i++;
                tokens.Add(new(start, i - start, SyntaxTokenKind.Identifier));
                continue;
            }

            if (char.IsDigit(ch) && (i == 0 || char.IsWhiteSpace(text[i - 1]) || text[i - 1] == '='))
            {
                var start = i;
                i = ScanNumber(text, i);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Number));
                continue;
            }

            if (IsIdentStart(ch))
            {
                var start = i;
                while (i < n && (IsIdentPart(text[i]) || text[i] == '-'))
                    i++;
                var word = text.Substring(start, i - start);
                if (shellKeywords.Contains(word))
                    tokens.Add(new(start, i - start, SyntaxTokenKind.Keyword));
                continue;
            }

            i++;
        }
    }

    private static void TokenizePython(string text, List<SyntaxToken> tokens)
    {
        var i = 0;
        var n = text.Length;

        while (i < n)
        {
            var ch = text[i];

            if (ch == '#')
            {
                var start = i;
                i = ScanToLineEnd(text, i + 1);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Comment));
                continue;
            }

            if (StartsWith(text, i, "\"\"\"") || StartsWith(text, i, "'''"))
            {
                var delim = text.Substring(i, 3);
                var end = text.IndexOf(delim, i + 3, StringComparison.Ordinal);
                var finish = end >= 0 ? end + 3 : n;
                tokens.Add(new(i, finish - i, SyntaxTokenKind.Literal));
                i = finish;
                continue;
            }

            if (ch == '"' || ch == '\'')
            {
                var start = i;
                i = ScanQuoted(text, i, ch, allowEscapes: true);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Literal));
                continue;
            }

            if (char.IsDigit(ch))
            {
                var start = i;
                i = ScanNumber(text, i);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Number));
                continue;
            }

            if (IsIdentStart(ch))
            {
                var start = i;
                while (i < n && IsIdentPart(text[i]))
                    i++;
                var word = text.Substring(start, i - start);
                if (pythonLiterals.Contains(word))
                    tokens.Add(new(start, i - start, SyntaxTokenKind.Literal));
                else if (pythonKeywords.Contains(word))
                    tokens.Add(new(start, i - start, SyntaxTokenKind.Keyword));
                else if (IsFollowedByCall(text, i))
                    tokens.Add(new(start, i - start, SyntaxTokenKind.Identifier));
                continue;
            }

            i++;
        }
    }

    private static void TokenizeSql(string text, List<SyntaxToken> tokens)
    {
        var i = 0;
        var n = text.Length;

        while (i < n)
        {
            var ch = text[i];

            // SQL line comment: -- ...
            if (ch == '-' && i + 1 < n && text[i + 1] == '-')
            {
                var start = i;
                i = ScanToLineEnd(text, i + 2);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Comment));
                continue;
            }

            // SQL block comment: /* ... */
            if (ch == '/' && i + 1 < n && text[i + 1] == '*')
            {
                var start = i;
                var end = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                i = end >= 0 ? end + 2 : n;
                tokens.Add(new(start, i - start, SyntaxTokenKind.Comment));
                continue;
            }

            // SQL string literal: '...' with '' escape
            if (ch == '\'')
            {
                var start = i;
                i++;
                while (i < n)
                {
                    if (text[i] == '\'')
                    {
                        if (i + 1 < n && text[i + 1] == '\'')
                        {
                            i += 2;
                            continue;
                        }

                        i++;
                        break;
                    }

                    i++;
                }

                tokens.Add(new(start, i - start, SyntaxTokenKind.Literal));
                continue;
            }

            if (char.IsDigit(ch))
            {
                var start = i;
                i = ScanNumber(text, i);
                tokens.Add(new(start, i - start, SyntaxTokenKind.Number));
                continue;
            }

            if (IsIdentStart(ch))
            {
                var start = i;
                while (i < n && IsIdentPart(text[i]))
                    i++;
                var word = text.Substring(start, i - start);
                if (sqlLiterals.Contains(word))
                    tokens.Add(new(start, i - start, SyntaxTokenKind.Literal));
                else if (sqlKeywords.Contains(word))
                    tokens.Add(new(start, i - start, SyntaxTokenKind.Keyword));
                continue;
            }

            i++;
        }
    }

    private static bool TryScanCSharpString(string text, int start, out int end, out int deadPrefixEnd)
    {
        var i = start;
        var n = text.Length;
        var dollarCount = 0;
        var atCount = 0;

        while (i < n && (text[i] == '$' || text[i] == '@'))
        {
            if (text[i] == '$')
                dollarCount++;
            else
                atCount++;
            i++;
        }

        if (i >= n || text[i] != '"')
        {
            end = start;
            // Preserve a single trailing '@' before an identifier (verbatim @class), otherwise skip the whole run in O(1)
            deadPrefixEnd = i > start && text[i - 1] == '@' && i < n && IsIdentStart(text[i])
                ? i - 1
                : i;
            return false;
        }

        deadPrefixEnd = start;
        var isVerbatim = atCount > 0;
        var isInterpolated = dollarCount > 0;

        // Raw string literal: 3 or more double quotes (not combined with @)
        if (!isVerbatim && i + 2 < n && text[i + 1] == '"' && text[i + 2] == '"')
        {
            var quoteCount = 0;
            while (i < n && text[i] == '"')
            {
                quoteCount++;
                i++;
            }

            end = isInterpolated
                ? ScanCSharpInterpolatedRawString(text, i, dollarCount, quoteCount)
                : ScanRawStringBody(text, i, quoteCount);
            return true;
        }

        if (isInterpolated)
        {
            end = ScanCSharpInterpolatedString(text, i, isVerbatim);
            return true;
        }

        if (isVerbatim)
        {
            end = ScanVerbatimString(text, i);
            return true;
        }

        end = ScanQuoted(text, i, '"', allowEscapes: true);
        return true;
    }

    private static int ScanRawStringBody(string text, int bodyStart, int quoteCount)
    {
        var i = bodyStart;
        var n = text.Length;
        while (i < n)
        {
            if (text[i] == '"')
            {
                var run = 0;
                while (i + run < n && text[i + run] == '"')
                    run++;
                if (run >= quoteCount)
                    return i + run;
                i += run;
                continue;
            }

            i++;
        }

        return n;
    }

    private static int ScanCSharpInterpolatedRawString(string text, int bodyStart, int dollarCount, int quoteCount)
    {
        var i = bodyStart;
        var n = text.Length;

        while (i < n)
        {
            if (text[i] == '"')
            {
                var run = 0;
                while (i + run < n && text[i + run] == '"')
                    run++;
                if (run >= quoteCount)
                    return i + run;
                i += run;
                continue;
            }

            if (text[i] == '{')
            {
                var braces = 0;
                while (i + braces < n && text[i + braces] == '{')
                    braces++;
                if (braces >= dollarCount && braces < dollarCount * 2)
                {
                    i = ScanInterpolationHole(text, i + dollarCount, dollarCount);
                    continue;
                }

                i += braces;
                continue;
            }

            i++;
        }

        return n;
    }

    private static int ScanCSharpInterpolatedString(string text, int quoteStart, bool isVerbatim)
    {
        var i = quoteStart + 1;
        var n = text.Length;

        while (i < n)
        {
            var ch = text[i];

            if (!isVerbatim && ch == '\\' && i + 1 < n)
            {
                i += text[i + 1] == '\r' && i + 2 < n && text[i + 2] == '\n' ? 3 : 2;
                continue;
            }

            if (ch == '"')
            {
                if (isVerbatim && i + 1 < n && text[i + 1] == '"')
                {
                    i += 2;
                    continue;
                }

                return i + 1;
            }

            if (ch == '{')
            {
                if (i + 1 < n && text[i + 1] == '{')
                {
                    i += 2;
                    continue;
                }

                i = ScanInterpolationHole(text, i + 1, closeBraceCount: 1);
                continue;
            }

            if (!isVerbatim && (ch == '\n' || ch == '\r'))
                return i;

            i++;
        }

        return n;
    }

    private static int ScanInterpolationHole(string text, int start, int closeBraceCount)
    {
        var i = start;
        var n = text.Length;
        var depth = 0;

        while (i < n)
        {
            var ch = text[i];

            if (ch == '{')
            {
                depth++;
                i++;
                continue;
            }

            if (ch == '}')
            {
                if (depth > 0)
                {
                    depth--;
                    i++;
                    continue;
                }

                var run = 0;
                while (i + run < n && text[i + run] == '}')
                    run++;
                if (run >= closeBraceCount)
                    return i + closeBraceCount;
                i += run;
                continue;
            }

            if (ch is '$' or '@' or '"')
            {
                if (TryScanCSharpString(text, i, out var nestedEnd, out var deadEnd))
                {
                    i = nestedEnd;
                    continue;
                }

                if (deadEnd > i)
                {
                    i = deadEnd;
                    continue;
                }
            }

            if (ch == '\'')
            {
                i = ScanQuoted(text, i, '\'', allowEscapes: true);
                continue;
            }

            i++;
        }

        return n;
    }

    private static int ScanVerbatimString(string text, int quoteStart)
    {
        var i = quoteStart + 1;
        var n = text.Length;

        while (i < n)
        {
            if (text[i] == '"')
            {
                if (i + 1 < n && text[i + 1] == '"')
                {
                    i += 2;
                    continue;
                }

                return i + 1;
            }

            i++;
        }

        return n;
    }

    private static int ScanQuoted(string text, int start, char quote, bool allowEscapes, bool allowMultiLine = false)
    {
        var i = start + 1;
        var n = text.Length;

        while (i < n)
        {
            var ch = text[i];
            if (allowEscapes && ch == '\\' && i + 1 < n)
            {
                i += text[i + 1] == '\r' && i + 2 < n && text[i + 2] == '\n' ? 3 : 2;
                continue;
            }

            if (ch == quote)
                return i + 1;

            if (!allowMultiLine && (ch == '\n' || ch == '\r'))
                return i;

            i++;
        }

        return n;
    }

    private static int SkipWhitespaceAndCComments(string text, int start)
    {
        var i = start;
        var n = text.Length;

        while (i < n)
        {
            if (char.IsWhiteSpace(text[i]))
            {
                i++;
                continue;
            }

            if (text[i] == '/' && i + 1 < n && text[i + 1] == '/')
            {
                i = ScanToLineEnd(text, i + 2);
                continue;
            }

            if (text[i] == '/' && i + 1 < n && text[i + 1] == '*')
            {
                var end = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                i = end >= 0 ? end + 2 : n;
                continue;
            }

            break;
        }

        return i;
    }

    private static int ScanNumber(string text, int start)
    {
        var i = start;
        var n = text.Length;

        if (text[i] == '0' && i + 1 < n && (text[i + 1] is 'x' or 'X' or 'b' or 'B'))
        {
            i += 2;
            while (i < n && (IsHexDigit(text[i]) || text[i] == '_'))
                i++;
        }
        else
        {
            while (i < n && (char.IsDigit(text[i]) || text[i] == '_'))
                i++;

            if (i + 1 < n && text[i] == '.' && char.IsDigit(text[i + 1]))
            {
                i++;
                while (i < n && (char.IsDigit(text[i]) || text[i] == '_'))
                    i++;
            }

            if (i < n && text[i] is 'e' or 'E')
            {
                var exp = i + 1;
                if (exp < n && text[exp] is '+' or '-')
                    exp++;
                if (exp < n && char.IsDigit(text[exp]))
                {
                    i = exp;
                    while (i < n && (char.IsDigit(text[i]) || text[i] == '_'))
                        i++;
                }
            }
        }

        while (i < n && text[i] is 'f' or 'F' or 'd' or 'D' or 'm' or 'M' or 'u' or 'U' or 'l' or 'L')
            i++;

        return i;
    }

    private static int ScanToLineEnd(string text, int start)
    {
        var i = start;
        while (i < text.Length && text[i] is not ('\n' or '\r'))
            i++;
        return i;
    }

    private static bool StartsWith(string text, int index, string value)
        => index + value.Length <= text.Length && string.Compare(text, index, value, 0, value.Length, StringComparison.Ordinal) == 0;

    private static bool IsFollowedByCall(string text, int index)
    {
        var i = index;
        while (i < text.Length && (text[i] == ' ' || text[i] == '\t'))
            i++;
        return i < text.Length && text[i] == '(';
    }

    private static bool IsMarkupNameChar(char ch)
        => char.IsLetterOrDigit(ch) || ch is ':' or '.' or '-' or '_';

    private static bool IsCssNameChar(char ch)
        => char.IsLetterOrDigit(ch) || ch is '-' or '_';

    private static bool IsIdentStart(char ch)
        => char.IsLetter(ch) || ch == '_';

    private static bool IsIdentPart(char ch)
        => char.IsLetterOrDigit(ch) || ch == '_' ||
           CharUnicodeInfo.GetUnicodeCategory(ch) is
               UnicodeCategory.NonSpacingMark or
               UnicodeCategory.SpacingCombiningMark or
               UnicodeCategory.ConnectorPunctuation or
               UnicodeCategory.Format;

    private static bool IsHexDigit(char ch)
        => char.IsDigit(ch) || (ch >= 'a' && ch <= 'f') || (ch >= 'A' && ch <= 'F');

    #endregion Methods
}

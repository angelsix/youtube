using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using AngelSix.Themes.Default;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Xunit;

namespace AvaloniaThemeLab.Tests;

/// <summary>The theme registers its own fonts: no AppBuilder font call is needed for Inter to resolve.</summary>
public sealed class FontRegistrationTests
{
    [AvaloniaFact]
    public void The_theme_font_resolves_to_real_Inter_not_the_fallback()
    {
        // TestApp boots with no .WithInterFont(); the theme's FontFamily (ThemeFonts.Inter) must
        // have registered the embedded collection on its own.
        var theme = TestTheme.With(null);
        var family = theme.FontFamily;

        Assert.True(FontManager.Current.TryGetGlyphTypeface(new Typeface(family), out var glyph),
            "The theme's font family resolved no glyph typeface at all.");

        // The headless platform's fallback font is not Inter; if registration had not happened the
        // family would fall back to it, so the resolved family name is the proof.
        Assert.Equal("Inter", glyph!.FamilyName);
    }

    [AvaloniaFact]
    public void The_typed_choice_and_the_string_form_name_the_same_collection()
    {
        var typed = AngelSix.ThemeEngine.Fonts.ThemeFonts.Inter;
        var fromString = new FontFamily("fonts:AngelSix.Inter#Inter, $Default");

        Assert.Equal(fromString.Key, typed.Key);
        Assert.True(FontManager.Current.TryGetGlyphTypeface(new Typeface(fromString), out var glyph));
        Assert.Equal("Inter", glyph!.FamilyName);
    }

    [AvaloniaFact]
    public void An_unregistered_collection_falls_back_so_the_inter_assertion_means_registration()
    {
        // The refusal case: the same shape of family, but a key nothing registered. It must NOT
        // resolve to Inter — if it did, the tests above would prove nothing.
        var unregistered = new FontFamily("fonts:AngelSix.NeverRegistered#Inter, $Default");

        Assert.True(FontManager.Current.TryGetGlyphTypeface(new Typeface(unregistered), out var glyph));
        Assert.NotEqual("Inter", glyph!.FamilyName);
    }

    [AvaloniaFact]
    public void All_themes_use_typed_fonts_or_explicit_font_exception_comments()
    {
        var labRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var themesDir = Path.Combine(labRoot, "Themes");
        Assert.True(Directory.Exists(themesDir), $"Themes directory not found at {themesDir}");

        var pattern = new Regex(
            @"(?:\bnew\s+FontFamily\s*\(\s*""[^""]+""|\bFontFamily\b[^;\r\n]*?(?:=|=>)\s*new\s*\(\s*""[^""]+"")",
            RegexOptions.Compiled);

        var violations = new System.Collections.Generic.List<string>();
        foreach (var file in Directory.EnumerateFiles(themesDir, "*.cs", SearchOption.AllDirectories))
        {
            var normalized = file.Replace('\\', '/');
            if (normalized.Contains("/obj/", StringComparison.OrdinalIgnoreCase)
                || normalized.Contains("/bin/", StringComparison.OrdinalIgnoreCase)
                || normalized.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase))
                continue;

            var text = File.ReadAllText(file);
            var lines = text.Split('\n');
            foreach (Match match in pattern.Matches(text))
            {
                var lineIndex = text[..match.Index].Count(static c => c == '\n');
                var hasBypass = (lineIndex < lines.Length && lines[lineIndex].Contains("Theme Exception: FontFamily:", StringComparison.OrdinalIgnoreCase))
                    || (lineIndex > 0 && lines[lineIndex - 1].Contains("Theme Exception: FontFamily:", StringComparison.OrdinalIgnoreCase));
                if (!hasBypass)
                    violations.Add($"{Path.GetRelativePath(labRoot, file)}:{lineIndex + 1}");
            }
        }

        Assert.True(violations.Count == 0,
            "Hand-typed FontFamily strings found without '// Theme Exception: FontFamily:' bypass:\n" + string.Join("\n", violations));
    }
}
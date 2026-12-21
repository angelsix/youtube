using System.Collections.Generic;
using AngelSix.ThemeEngine.Generated;

namespace AvaloniaThemeLab.Documentation.Models;

/// <summary>One structured release highlight carrying a headline, code tag, description, and optional snippet.</summary>
public sealed record ReleaseHighlight(string Title, string TokenTag, string Description, string? CodeSnippet = null, string CodeLanguage = "XAML");

/// <summary>One version section in the Changelog page.</summary>
public sealed record ReleaseNote(string Version, string Heading, AccentKind Accent, IReadOnlyList<ReleaseHighlight> Highlights);

using AngelSix.ThemeEngine.Generated;

namespace AvaloniaThemeLab.Documentation.Models;

/// <summary>One priority band in Avalonia's style precedence ladder.</summary>
public sealed record PrecedenceBand(string Priority, string Name, string Summary, string Example, AccentKind Accent);

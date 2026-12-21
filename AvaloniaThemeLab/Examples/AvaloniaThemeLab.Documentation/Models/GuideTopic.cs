using AngelSix.ThemeEngine.Generated;

namespace AvaloniaThemeLab.Documentation.Models;

/// <summary>One topic card in the homepage guide directory.</summary>
public sealed record GuideTopic(string PageId, string Title, string Description, string Icon, AccentKind Accent);

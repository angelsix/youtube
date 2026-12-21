using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;

namespace AvaloniaThemeLab.Documentation.Models;

/// <summary>One accented button choice displayed in the homepage live theme preview.</summary>
public sealed record AccentChoice(string Action, AccentKind Accent) : IButtonChoice;

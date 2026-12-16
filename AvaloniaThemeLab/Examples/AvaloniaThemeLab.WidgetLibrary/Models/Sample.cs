using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;

namespace AvaloniaThemeLab.WidgetLibrary.Models;

public sealed record Sample(string Label, string Title, string Description, string Action, AccentKind Accent,
    string App, object Scene, string Link) : IButtonChoice
{
    public string Markup => $"<Button\n    Content=\"{Action}\"\n    theme:Accent.Kind=\"{Accent}\" />";
}

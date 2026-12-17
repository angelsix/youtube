using System.Windows.Input;
using Avalonia.Controls;
using AngelSix.ThemeEngine.Generated;

namespace AngelSix.Themes.Default;

/// <summary>Content and actions for a chapter card.</summary>
public sealed record FeatureCardData(string Label, string Icon, string Title, string Value, string Caption,
    string Body, IReadOnlyList<string> Points, AccentKind Accent, string Action, ICommand Open, ICommand Guide);

public partial class FeatureCard : UserControl
{
    #region Constructors

    public FeatureCard() => InitializeComponent();

    #endregion Constructors
}

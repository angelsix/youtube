using System.Collections.Generic;
using AngelSix.ThemeEngine.Generated;
using AvaloniaThemeLab.Documentation.Models;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class KnowledgeViewModel : PageViewModel
{
    #region Properties

    public override string PageId => "knowledge";
    public override string Eyebrow => "AVALONIA KNOWLEDGE";
    public override string Title => "Things Avalonia does that catch you out.";
    public override string Summary => "Not the engine's rules, but Avalonia's. Each one cost real time to find, and each has a straightforward fix.";

    public IReadOnlyList<PrecedenceBand> Precedence { get; } =
    [
        new("-1", "Animation", "Always wins while running.", "A running Animation or Transition", AccentKind.Success),
        new("0", "LocalValue", "Set directly on the element.", "<Border BorderThickness=\"2\" /> or any {Binding}", AccentKind.Warning),
        new("1", "StyleTrigger", ":state or .class selector.", "<Style Selector=\"Border:pointerover\">", AccentKind.Primary),
        new("2", "Template", "A bare TemplateBinding.", "BorderThickness=\"{TemplateBinding BorderThickness}\"", AccentKind.Info),
        new("3", "Style", "Plain type selector.", "<Style Selector=\"Border\">", AccentKind.Subtle),
        new("4", "Inherited", "Flows down from an ancestor.", "FontSize or Accent.Kind set on a parent", AccentKind.Neutral)
    ];

    public string WrappedTemplateFixCode => """
        <!-- Put the wrapped value in a plain style (priority 3) so :state (priority 1) still wins -->
        <Style Selector="^ /template/ RepeatButton">
          <Setter Property="BorderThickness" Value="{size:Edges {TemplateBinding BorderThickness}}" />
        </Style>
        <Style Selector="^:left /template/ RepeatButton">
          <Setter Property="BorderThickness" Value="0" />
        </Style>
        """;

    #endregion Properties
}

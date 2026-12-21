using System.Collections.Generic;
using AngelSix.ThemeEngine.Generated;
using AvaloniaThemeLab.Documentation.Models;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class ExamplesViewModel : PageViewModel
{
    #region Properties

    public override string PageId => "examples";
    public override string Eyebrow => "GUIDED EXAMPLES";
    public override string Title => "Learn by building, step by step.";
    public override string Summary => "Runnable apps in Examples/ covering everything from your first themed window to custom icon packs, a theme from scratch, the Widget Library, and this Documentation site.";

    public IReadOnlyList<GuidedExample> Examples { get; } =
    [
        new("01", "Getting Started", "Examples/AvaloniaThemeLab.GettingStarted", "Drop <DefaultTheme /> into App.axaml and build a themed desktop window.", AccentKind.Primary),
        new("02", "Building Widgets", "Examples/AvaloniaThemeLab.BuildingWidgets", "Compose reusable controls and settings panels from theme tokens.", AccentKind.Success),
        new("03", "Custom Icon Pack", "Examples/AvaloniaThemeLab.Icons", "Extend ThemeIconGallery with your own folder of SVG files.", AccentKind.Info),
        new("04", "A Theme From Scratch", "Examples/AvaloniaThemeLab.Minimal", "Build a complete custom theme directly on ThemeBase with minimal code.", AccentKind.Warning),
        new("05", "Theme Playground", "Examples/AvaloniaThemeLab.ThemePlayground", "Inspect every Avalonia control, live accent editing, and BrandTheme.", AccentKind.Subtle),
        new("06", "Widget Library", "Examples/AvaloniaThemeLab.WidgetLibrary", "Cards, visual layers, PaperGrid, PencilTrail, and Default vs Pencil switching.", AccentKind.Destructive)
    ];

    public string WidgetCardCode => """
        <ui:Card>
            <ui:Card.Header>
                <ui:HeadingBlock Eyebrow="FILE MANAGER"
                                 Title="Remove an item"
                                 Description="Check the file before removing it." />
            </ui:Card.Header>
            <ui:PreviewWindow Title="Archive">
                <TextBlock Text="Draft.axaml" />
            </ui:PreviewWindow>
            <ui:Card.Footer>
                <Button Content="Remove" Accent.Kind="Destructive" />
            </ui:Card.Footer>
        </ui:Card>
        """;

    public string VisualLayersCode => """
        <Panel Background="Transparent">
            <ui:Layers.Underlay>
                <ui:PaperGrid Palette="{theme:Illustration}" />
            </ui:Layers.Underlay>
            <Button Content="Draw across me" />
            <ui:Layers.Overlay>
                <ui:PencilTrail Palette="{theme:Illustration}" />
            </ui:Layers.Overlay>
        </Panel>
        """;

    #endregion Properties
}

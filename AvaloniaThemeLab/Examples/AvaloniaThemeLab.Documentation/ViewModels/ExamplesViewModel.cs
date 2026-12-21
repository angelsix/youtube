using System;
using System.Collections.Generic;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine.Generated;
using AvaloniaThemeLab.Documentation.Models;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class ExamplesViewModel(ThemeSettingsViewModel settings) : PageViewModel
{
    #region Properties

    public ThemeSettingsViewModel Settings { get; } = settings;

    public override string PageId => "examples";
    public override string Eyebrow => "INTERACTIVE EXAMPLES";
    public override string Title => "Try the theme on a live control.";
    public override string Summary => "Pick an accent, enable the button and count a few clicks. The code follows your choices. Theme, palette and scale apply to the whole site.";

    public IReadOnlyList<AccentKind> Accents { get; } = Enum.GetValues<AccentKind>();

    public string SampleXaml => $"""
        <Button Accent.Kind="{SelectedAccent}"
                IsEnabled="{Enabled}"
                Content="Count a click" />
        """;

    public string SampleCSharp => $$"""
        var button = new Button
        {
            Content = "Count a click",
            IsEnabled = {{Enabled.ToString().ToLowerInvariant()}}
        };
        Accent.SetKind(button, AccentKind.{{SelectedAccent}});
        """;

    public IReadOnlyList<GuidedExample> Examples { get; } =
    [
        new("01", "Getting Started", "Examples/AvaloniaThemeLab.GettingStarted", "Build a desktop window with the default theme.", AccentKind.Primary),
        new("02", "Building Widgets", "Examples/AvaloniaThemeLab.BuildingWidgets", "Compose reusable controls and settings panels from theme tokens.", AccentKind.Success),
        new("03", "Custom Icon Pack", "Examples/AvaloniaThemeLab.Icons", "Extend ThemeIconGallery with your own folder of SVG files.", AccentKind.Info),
        new("04", "A Theme From Scratch", "Examples/AvaloniaThemeLab.Minimal", "Build a complete custom theme directly on ThemeBase with minimal code.", AccentKind.Warning),
        new("05", "Theme Playground", "Examples/AvaloniaThemeLab.ThemePlayground", "Inspect every Avalonia control, live accent editing, and BrandTheme.", AccentKind.Subtle),
        new("06", "Widget Library", "Examples/AvaloniaThemeLab.WidgetLibrary", "Cards, visual layers, PaperGrid, PencilTrail, and Default vs Pencil switching.", AccentKind.Destructive)
    ];

    public string ArchiveAction => Archived ? "Restore draft" : "Archive draft";
    public string ArchiveStatus => Archived ? "Draft moved to the archive." : "Draft ready to edit.";

    public string WidgetCardCode => """
        <ui:Card>
            <ui:PreviewWindow Title="Archive">
                <TextBlock Text="{Binding ArchiveStatus}" />
            </ui:PreviewWindow>
            <ui:Card.Footer>
                <Button Content="{Binding ArchiveAction}"
                        Command="{Binding ToggleArchiveCommand}"
                        Accent.Kind="Primary" />
            </ui:Card.Footer>
        </ui:Card>
        """;

    public string VisualLayersCode => """
        <Panel Background="Transparent">
            <ui:Layers.Underlay>
                <ui:PaperGrid Palette="{theme:Illustration}" />
            </ui:Layers.Underlay>
            <TextBlock Text="Move the pointer here" />
            <ui:Layers.Overlay>
                <ui:PencilTrail Palette="{theme:Illustration}" />
            </ui:Layers.Overlay>
        </Panel>
        """;

    #endregion Properties

    #region Observable Properties

    [Observable, NotifyPropertyChangedFor(nameof(SampleXaml), nameof(SampleCSharp))]
    public partial AccentKind SelectedAccent { get; set; } = AccentKind.Success;

    [Observable, NotifyPropertyChangedFor(nameof(SampleXaml), nameof(SampleCSharp))]
    public partial bool Enabled { get; set; } = true;

    [Observable]
    public partial int Clicks { get; private set; }

    [Observable, NotifyPropertyChangedFor(nameof(ArchiveAction), nameof(ArchiveStatus))]
    public partial bool Archived { get; private set; }

    #endregion Observable Properties

    #region Commands

    public IRelayCommand ToggleArchiveCommand => Command(() => Archived = !Archived);
    public IRelayCommand CountCommand => Command(() => Clicks++);
    public IRelayCommand ResetCommand => Command(() => Clicks = 0);

    #endregion Commands
}

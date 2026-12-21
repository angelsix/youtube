using System.Collections.Generic;
using AngelSix.Mvvm;
using AvaloniaThemeLab.Documentation.Models;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class CompactXamlViewModel : PageViewModel
{
    #region Properties

    public override string PageId => "compact-xaml";
    public override string Eyebrow => "COMPACT XAML";
    public override string Title => "Write intent, not XAML boilerplate.";
    public override string Summary => "Compact XAML strips out XML namespace headers, curly-brace noise, converter ceremony, and nested Setter/Style scaffolding. Hover over any block below to highlight its exact expansion side by side.";

    public IReadOnlyList<CompactXamlExample> Samples { get; } =
    [
        new(
            "skin",
            "Control skin & states",
            "Hover over any Compact XAML or Standard Avalonia XAML block to highlight its matching counterpart.",
            [
                new("root", "Skin root → ResourceDictionary + ControlTheme + namespaces",
                    "<Skin Target=\"Button\">",
                    "<ResourceDictionary xmlns=\"https://github.com/avaloniaui\" xmlns:x=\"...\" xmlns:color=\"...\" xmlns:size=\"...\">\n  <ControlTheme x:Key=\"{x:Type Button}\" TargetType=\"Button\">"),
                new("props", "Flat <Properties> → individual Avalonia <Setter> elements",
                    "  <Properties Background=\"@Color.BackgroundDefault\"\n              Foreground=\"@Color.TextDefault\"\n              CornerRadius=\"@Size.RadiusSm\"\n              Padding=\"@Size.ButtonPadding\" />",
                    "    <Setter Property=\"Background\" Value=\"{color:BackgroundDefault}\" />\n    <Setter Property=\"Foreground\" Value=\"{color:TextDefault}\" />\n    <Setter Property=\"CornerRadius\" Value=\"{size:RadiusSm}\" />\n    <Setter Property=\"Padding\" Value=\"{size:ButtonPadding}\" />"),
                new("hover", "Flat <Hover> state → :pointerover Style + TransformScale",
                    "  <States>\n    <Hover Background=\"@Color.HoverBackgroundDefault\"\n           RenderTransform=\"Scale(@Size.HoverScale)\" />\n  </States>",
                    "    <Style Selector=\"^:pointerover\">\n      <Setter Property=\"Background\" Value=\"{color:HoverBackgroundDefault}\" />\n      <Setter Property=\"RenderTransform\" Value=\"{theme:TransformScale {size:HoverScale}}\" />\n    </Style>"),
                new("error", "Flat <Error> state → :error pseudo-class Style",
                    "  <Error BorderBrush=\"@Color.AccentErrorBrush\" />",
                    "    <Style Selector=\"^:error\">\n      <Setter Property=\"BorderBrush\" Value=\"{color:AccentErrorBrush}\" />\n    </Style>")
            ]),
        new(
            "widget",
            "Data-bound widget",
            "Hover over any block to see how $Path, Parent.*, and Edges(...) expand at build time.",
            [
                new("wroot", "<Widget> → <UserControl> with auto-injected theme namespaces",
                    "<Widget x:DataType=\"IButtonChoice\">",
                    "<UserControl xmlns=\"https://github.com/avaloniaui\" xmlns:x=\"...\" xmlns:size=\"...\" xmlns:theme=\"...\"\n             x:DataType=\"IButtonChoice\">"),
                new("edges", "Edges(...) helper → {size:Edges ...} markup extension",
                    "  <Button Padding=\"Edges(@Size.SpacingMd, @Size.SpacingXl)\"",
                    "  <Button Padding=\"{size:Edges {size:SpacingMd}, {size:SpacingXl}}\""),
                new("bind", "$Path & . → compiled {Binding} expressions",
                    "          Content=\"$Action\"\n          Accent.Kind=\"$Accent\"\n          CommandParameter=\".\"",
                    "          Content=\"{Binding Action}\"\n          theme:Accent.Kind=\"{Binding Accent}\"\n          CommandParameter=\"{Binding}\""),
                new("parent", "Parent.Command → ancestor binding to the owning Widget",
                    "          Command=\"Parent.Command\" />",
                    "          Command=\"{Binding $parent[ButtonPalette].Command}\" />")
            ])
    ];

    public IReadOnlyList<SyntaxReferenceItem> SyntaxReference { get; } =
    [
        new("Repeat / Root",
            "Repeat compiles the item template. Root resolves commands on the page while the current item supplies the parameter.",
            "<Repeat Items=\"$Topics\">\n    <Button Content=\"$Title\" Command=\"Root.OpenTopicCommand\" CommandParameter=\"$PageId\" />\n</Repeat>",
            "<ItemsControl ItemsSource=\"{Binding Topics}\" Background=\"Transparent\" BorderThickness=\"0\" Padding=\"0\">\n    <ItemsControl.ItemsPanel><ItemsPanelTemplate><StackPanel /></ItemsPanelTemplate></ItemsControl.ItemsPanel>\n    <ItemsControl.ItemTemplate>\n        <DataTemplate x:DataType=\"models:GuideTopic\">\n            <Button Content=\"{Binding Title}\" Command=\"{Binding $parent[pages:HomePage].DataContext.OpenTopicCommand}\" CommandParameter=\"{Binding PageId}\" />\n        </DataTemplate>\n    </ItemsControl.ItemTemplate>\n</ItemsControl>"),
        new("Panel spacing",
            "Set both axes together, then override just the axis that differs.",
            "<WrapPanel Spacing=\"@Size.SpacingLg\" LineSpacing=\"@Size.SpacingMd\" />",
            "<WrapPanel ItemSpacing=\"{size:SpacingLg}\" LineSpacing=\"{size:SpacingMd}\" />"),
        new(
            "$Path / . / $#Element",
            "DataContext and named-element compiled bindings without curly-brace ceremony.",
            "<TextBlock Text=\"$Title\" />\n<Button CommandParameter=\".\" />\n<TextBlock Text=\"$#Root.Caption\" />",
            "<TextBlock Text=\"{Binding Title}\" />\n<Button CommandParameter=\"{Binding}\" />\n<TextBlock Text=\"{Binding #Root.Caption}\" />"),
        new(
            "@Color / @Size / @Theme / @Icons",
            "Theme token extensions bound live to the active theme, palette, and scale.",
            "<Border Background=\"@Color.CardFillBrush\"\n        Padding=\"@Size.CardPadding\"\n        BoxShadow=\"@Theme.PanelShadow\" />\n<Icon Content=\"@Icons.ArrowRight\" />",
            "<Border Background=\"{color:CardFillBrush}\"\n        Padding=\"{size:CardPadding}\"\n        BoxShadow=\"{theme:PanelShadow}\" />\n<Icon Content=\"{icons:ArrowRight}\" />"),
        new(
            "Template.X / Parent.X / Self.X",
            "TemplateBinding, ancestor binding to the owning Widget/Skin, and RelativeSource Self.",
            "<Border Background=\"Template.Background\" />\n<Button Command=\"Parent.Command\" />\n<TextBlock IsVisible=\"Self.IsEnabled\" />",
            "<Border Background=\"{TemplateBinding Background}\" />\n<Button Command=\"{Binding $parent[MyWidget].Command}\" />\n<TextBlock IsVisible=\"{Binding $self.IsEnabled}\" />"),
        new(
            "Has / Missing / Not",
            "Null and boolean predicates that generate converters automatically.",
            "<PathIcon IsVisible=\"Has(Icon.Data)\" />\n<TextBlock IsVisible=\"Missing(Subtitle)\" />\n<Panel IsVisible=\"Not(IsReadOnly)\" />",
            "<PathIcon IsVisible=\"{Binding Icon.Data, Converter={x:Static ObjectConverters.IsNotNull}}\" />\n<TextBlock IsVisible=\"{Binding Subtitle, Converter={x:Static ObjectConverters.IsNull}}\" />\n<Panel IsVisible=\"{Binding !IsReadOnly}\" />"),
        new(
            "Edges / Corners / Scaled / Scale",
            "Layout and transform helpers so Thickness, CornerRadius, and scale math stay token-driven.",
            "<Border Padding=\"Edges(@Size.SpacingMd, @Size.SpacingXl)\"\n        CornerRadius=\"Corners(Top: @Size.RadiusMd)\" />\n<TextBlock FontSize=\"Scaled(@Size.FontSizeXxl, 1.5)\" />",
            "<Border Padding=\"{size:Edges {size:SpacingMd}, {size:SpacingXl}}\"\n        CornerRadius=\"{size:Corners Top={size:RadiusMd}}\" />\n<TextBlock FontSize=\"{size:Scaled {size:FontSizeXxl}, 1.5}\" />"),
        new(
            "Transitions & <States>",
            "Inline transition lists and flat state blocks instead of nested Style + Setter boilerplate.",
            "<Properties Transitions=\"Foreground(@Theme.AnimationNormalMs)\" />\n<States>\n  <Hover Background=\"@Color.HoverBackgroundDefault\"\n         RenderTransform=\"Scale(@Size.HoverScale)\" />\n</States>",
            "<Setter Property=\"Transitions\">\n  <Transitions>\n    <BrushTransition Property=\"Foreground\" Duration=\"{theme:AnimationNormalMs}\" />\n  </Transitions>\n</Setter>\n<Style Selector=\"^:pointerover\">...</Style>")
    ];

    public bool ShowCompact => ViewMode is "compact" or "split";
    public bool ShowStandard => ViewMode is "standard" or "split";

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial CompactXamlExample SelectedSample { get; set; }

    [Observable]
    public partial string ActiveMappingLabel { get; set; } = "Hover over any code block below to highlight its exact expansion in both panes.";

    [Observable, NotifyPropertyChangedFor(nameof(ShowCompact)), NotifyPropertyChangedFor(nameof(ShowStandard))]
    public partial string ViewMode { get; set; } = "split";

    #endregion Observable Properties

    #region Commands

    public IRelayCommand<CompactXamlExample?> SelectSampleCommand => Command<CompactXamlExample?>(sample =>
    {
        if (sample is null)
            return;

        SelectedSample = sample;
        HighlightChunk(sample.Chunks[0]);
    });

    public IRelayCommand<CompactXamlChunk?> HighlightChunkCommand => Command<CompactXamlChunk?>(HighlightChunk);

    public IRelayCommand ResetHighlightCommand => Command(() => HighlightChunk(SelectedSample.Chunks[0]));

    public IRelayCommand<string?> SetViewModeCommand => Command<string?>(mode =>
    {
        if (!string.IsNullOrWhiteSpace(mode))
            ViewMode = mode;
    });

    #endregion Commands

    #region Constructors

    public CompactXamlViewModel()
    {
        SelectedSample = Samples[0];
        HighlightChunk(SelectedSample.Chunks[0]);
    }

    #endregion Constructors

    #region Methods

    public void HighlightChunk(CompactXamlChunk? target)
    {
        if (target is null)
            return;

        foreach (var chunk in SelectedSample.Chunks)
            chunk.IsHighlighted = ReferenceEquals(chunk, target);

        ActiveMappingLabel = target.Label;
    }

    #endregion Methods
}

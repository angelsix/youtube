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
            ]),
        new(
            "window-modes",
            "Minimal Window & on/off switch",
            "Omitting xmlns turns Compact XAML on automatically; keeping xmlns stays in standard Avalonia XAML unless you add BindingFirst=\"true\".",
            [
                new("compact-win", "Compact mode (automatic): omit xmlns and use Design.Width / Design.Height — zero xmlns:d boilerplate; x:Class, x:DataType, and Design.DataContext are inferred",
                    "<Window Background=\"@Color.AccentBrush\"\n        Design.Width=\"400\" Design.Height=\"450\"\n        Title=\"MyApp\">",
                    "<Window xmlns=\"https://github.com/avaloniaui\"\n        xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"\n        xmlns:color=\"using:AngelSix.ThemeEngine.Colors\"\n        x:Class=\"MyApp.MainWindow\"\n        x:DataType=\"vm:MainWindowViewModel\"\n        Design.DataContext=\"{DesignContext}\"\n        Design.Width=\"400\" Design.Height=\"450\"\n        Background=\"{color:AccentBrush}\"\n        Title=\"MyApp\">"),
                new("mixed-win", "Mixed mode: keep xmlns and add BindingFirst=\"true\" on the root or a subtree to opt in to @Color. / $Path shorthand",
                    "<Window xmlns=\"https://github.com/avaloniaui\"\n        BindingFirst=\"true\"\n        Background=\"@Color.AccentBrush\">",
                    "<Window xmlns=\"https://github.com/avaloniaui\"\n        xmlns:color=\"using:AngelSix.ThemeEngine.Colors\"\n        Background=\"{color:AccentBrush}\">"),
                new("standard-win", "Standard mode & opting out: keep xmlns for native Avalonia XAML, use BindingFirst=\"false\" on a subtree for literal values, or start a native file with <!-- compact:off -->",
                    "<Window xmlns=\"https://github.com/avaloniaui\"\n        Background=\"{color:AccentBrush}\">",
                    "<Window xmlns=\"https://github.com/avaloniaui\"\n        Background=\"{color:AccentBrush}\">")
            ]),
        new(
            "predicates-32",
            "Compact XAML 3.2: Gradients & Predicates",
            "Hover any block to see its hover tooltip and exact Standard Avalonia XAML expansion for LinearGradient(...), Edges(...), If(...), In(...), HasText(...), and Gt(...).",
            [
                new("grad", "LinearGradient(...) + forgiving Edges/Corners → reactive LinearGradientBrush & thickness markup",
                    "<Border Padding=\"Edges(Top: @Size.SpacingLg, Horizontal = @Size.SpacingXl)\"\n        CornerRadius=\"Corners(Radius: @Size.RadiusMd)\"\n        Background=\"LinearGradient(From: @Color.AccentPrimary, To: @Color.AccentInfo)\">",
                    "<Border Padding=\"{size:Edges Top={size:SpacingLg}, Left={size:SpacingXl}, Right={size:SpacingXl}}\"\n        CornerRadius=\"{size:Corners Radius={size:RadiusMd}}\">\n  <Border.Background>\n    <LinearGradientBrush StartPoint=\"0%,0%\" EndPoint=\"100%,0%\">\n      <GradientStop Color=\"{color:AccentPrimary}\" Offset=\"0\" />\n      <GradientStop Color=\"{color:AccentInfo}\" Offset=\"1\" />\n    </LinearGradientBrush>\n  </Border.Background>",
                    "LinearGradient(From: @Color.A, To: @Color.B) compiles to a theme-reactive LinearGradientBrush; Edges/Corners accept forgiving whitespace and both : and =."),
                new("if-trans", "If(...) + one-line Transitions → inline ternary MultiBinding + DoubleTransition",
                    "  <Border Opacity=\"If($IsArchived, 0.5, 1.0)\"\n          Transitions=\"Opacity @Theme.AnimationDuration\">",
                    "  <Border Opacity=\"{MultiBinding Converter={x:Static theme:PagePredicates.Choose}, ...}\">\n    <Border.Transitions>\n      <Transitions>\n        <DoubleTransition Property=\"Opacity\" Duration=\"{theme:AnimationDuration}\" />\n      </Transitions>\n    </Border.Transitions>",
                    "If($cond, trueVal, falseVal) replaces one-off bool IValueConverters; Transitions compiles to a reactive <Transitions> block."),
                new("in-has", "In(...) & HasText(...) → MultiBinding candidate matching & non-whitespace check",
                    "    <Button Content=\"Retry\"\n            IsVisible=\"In($Status, 'Failed', 'Timed Out')\"\n            IsEnabled=\"HasText($CustomerEmail)\" />",
                    "    <Button Content=\"Retry\"\n            IsVisible=\"{MultiBinding Converter={x:Static theme:PagePredicates.In}, ...}\"\n            IsEnabled=\"{Binding CustomerEmail, Converter={x:Static theme:PagePredicates.HasText}}\" />",
                    "In($value, 'A', 'B', ...) matches strings, enums (by name), and numbers — wrap spaced strings in single quotes. HasText() checks non-null, non-whitespace strings."),
                new("gt", "Gt($Total, 500) → inline numeric comparison (Gt / Gte / Lt / Lte)",
                    "    <TextBlock Text=\"VIP\" IsVisible=\"Gt($Total, 500)\" />",
                    "    <TextBlock Text=\"VIP\"\n               IsVisible=\"{Binding Total, Converter={x:Static theme:PagePredicates.Gt}, ConverterParameter=500}\" />",
                    "Gt(), Gte(), Lt(), and Lte() compare int, double, and decimal bindings directly in XAML without custom converters.")
            ])
    ];

    public IReadOnlyList<SyntaxReferenceItem> SyntaxReference { get; } =
    [
        new("xmlns switch & minimal <Window>",
            "Omit xmlns=\"https://github.com/avaloniaui\" on a Window, View, UserControl, or custom page (or use <Skin> / <Widget>) to turn Compact XAML on automatically; the compiler injects standard namespaces, x:Class, x:DataType, and Design.DataContext (when IServiceHost is present), and built-in Design.Width / Design.Height replace xmlns:d and xmlns:mc. Keep xmlns for standard Avalonia XAML so literals like @handle or $abc are never rewritten, add BindingFirst=\"true\" to mix compact shorthand into an xmlns file, or opt out with BindingFirst=\"false\" / <!-- compact:off --> ({...} expressions are always preserved).",
            "<!-- Compact (automatic, zero xmlns / xmlns:d) -->\n<Window Background=\"@Color.AccentBrush\" Design.Width=\"400\" Design.Height=\"450\" Title=\"MyApp\">\n\n<!-- Mixed (keep xmlns, opt in explicitly) -->\n<Window xmlns=\"https://github.com/avaloniaui\" BindingFirst=\"true\" Background=\"@Color.AccentBrush\">\n\n<!-- Standard (native Avalonia XAML) -->\n<Window xmlns=\"https://github.com/avaloniaui\" Background=\"{color:AccentBrush}\">",
            "<Window xmlns=\"https://github.com/avaloniaui\"\n        xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"\n        xmlns:color=\"using:AngelSix.ThemeEngine.Colors\"\n        x:Class=\"MyApp.MainWindow\"\n        x:DataType=\"vm:MainWindowViewModel\"\n        Design.DataContext=\"{DesignContext}\"\n        Design.Width=\"400\" Design.Height=\"450\"\n        Background=\"{color:AccentBrush}\" Title=\"MyApp\">"),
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
            "Layout and transform helpers so Thickness, CornerRadius, and scale math stay token-driven. Unset edges default to 0, and literal numbers work alongside tokens.",
            "<Border Padding=\"Edges(Horizontal: @Size.SpacingMd)\"\n        Margin=\"Edges(All: @Size.SpacingMd, Bottom: 0)\"\n        CornerRadius=\"Corners(@Size.RadiusMd, Top: True)\" />\n<TextBlock FontSize=\"Scaled(@Size.FontSizeXxl, 1.5)\" />",
            "<Border Padding=\"{size:Edges Horizontal={size:SpacingMd}}\"\n        Margin=\"{size:Edges All={size:SpacingMd}, Bottom=0}\"\n        CornerRadius=\"{size:ConcentricCorners {size:RadiusMd}, Top=True}\" />\n<TextBlock FontSize=\"{size:Scaled {size:FontSizeXxl}, 1.5}\" />"),
        new(
            "Transitions & <States>",
            "Inline transition lists and flat state blocks instead of nested Style + Setter boilerplate.",
            "<Properties Transitions=\"Foreground(@Theme.AnimationNormalMs)\" />\n<States>\n  <Hover Background=\"@Color.HoverBackgroundDefault\"\n         RenderTransform=\"Scale(@Size.HoverScale)\" />\n</States>",
            "<Setter Property=\"Transitions\">\n  <Transitions>\n    <BrushTransition Property=\"Foreground\" Duration=\"{theme:AnimationNormalMs}\" />\n  </Transitions>\n</Setter>\n<Style Selector=\"^:pointerover\">...</Style>"),
        new(
            "If / In / HasText / Gt / LinearGradient",
            "Compact XAML 3.2 inline predicates and reactive gradients eliminate one-off IValueConverters and multi-line gradient blocks. Wrap spaced values in single quotes inside In(...).",
            "<Border Background=\"LinearGradient(From: @Color.AccentPrimary, To: @Color.AccentInfo)\"\n        Opacity=\"If($IsArchived, 0.5, 1.0)\">\n  <Button IsVisible=\"In($Status, 'Failed', 'Timed Out')\"\n          IsEnabled=\"HasText($CustomerEmail)\" />\n  <TextBlock Text=\"VIP\" IsVisible=\"Gt($Total, 500)\" />\n</Border>",
            "<Border Opacity=\"{MultiBinding Converter={x:Static theme:PagePredicates.Choose}, ...}\">\n  <Border.Background>\n    <LinearGradientBrush StartPoint=\"0%,0%\" EndPoint=\"100%,0%\">...</LinearGradientBrush>\n  </Border.Background>\n  <Button IsVisible=\"{MultiBinding Converter={x:Static theme:PagePredicates.In}, ...}\"\n          IsEnabled=\"{Binding CustomerEmail, Converter={x:Static theme:PagePredicates.HasText}}\" />\n  <TextBlock Text=\"VIP\" IsVisible=\"{Binding Total, Converter={x:Static theme:PagePredicates.Gt}, ConverterParameter=500}\" />\n</Border>")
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

    public IRelayCommand ResetHighlightCommand => Command(() =>
    {
        foreach (var chunk in SelectedSample.Chunks)
        {
            chunk.IsHighlighted = false;
            chunk.IsDimmed = false;
        }

        ActiveMappingLabel = "Hover over any code block below to highlight its exact expansion in both panes.";
    });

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
        {
            var isHit = ReferenceEquals(chunk, target);
            chunk.IsHighlighted = isHit;
            chunk.IsDimmed = !isHit;
        }

        ActiveMappingLabel = target.Label;
    }

    #endregion Methods
}

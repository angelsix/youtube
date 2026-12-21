using System.Collections.Generic;
using AngelSix.ThemeEngine.Generated;
using AvaloniaThemeLab.Documentation.Models;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class ChangelogViewModel : PageViewModel
{
    #region Properties

    public override string PageId => "changelog";
    public override string Eyebrow => "CHANGELOG";
    public override string Title => "What's new.";
    public override string Summary => "Release highlights for AngelSix Theme Engine 3.2, 3.1 and 2.0, with code tags and live syntax examples.";

    public IReadOnlyList<ReleaseNote> Releases { get; } =
    [
        new("3.2", "Theme Engine 3.2", AccentKind.Success,
        [
            new("Compact pages", "<DocPage> · Root.",
                "The app supplies one page frame. The compiler matches the page to its model and the design context follows the model.",
                "<DocPage>\n    <TextBlock Typography.Kind=\"Heading\" Text=\"$Title\" />\n</DocPage>", "XAML"),
            new("Typed collections", "<Repeat> · Spacing",
                "The collection supplies the item type. Root reads the page model from inside a template.",
                "<Repeat Items=\"$Releases\" Spacing=\"Scaled(@Size.SpacingXxl, 2)\">\n    <TextBlock Text=\"$Heading\" />\n</Repeat>", "XAML"),
            new("Theme widgets", "InlineCodeText · CodeFeature",
                "Default 2.2 supplies typography roles, code badges, sections, comparisons, search fields and a reusable accent ramp.")
        ]),
        new("3.1", "Theme Engine 3.1", AccentKind.Primary,
        [
            new("Compact XAML & BindingFirst", "<Skin> · $Path · @Color",
                "Write control skins and widgets without XML namespace boilerplate, curly-brace noise, or nested Setter scaffolding. Everything expands to standard Avalonia XAML at build time.",
                "<Hover Background=\"@Color.HoverBackgroundDefault\" RenderTransform=\"Scale(@Size.HoverScale)\" />", "XAML"),
            new("[Styled] properties & aaui snippets", "[Styled] · aaui · [UiSnippet]",
                "Source-generate Avalonia StyledProperty boilerplate from one partial property and auto-discover public widgets and visual layers into Rider, VS Code, and Visual Studio snippets.",
                "[Styled(Default = \"\")] public partial string Caption { get; set; }", "C#"),
            new("Theme fallbacks & bundled Fonts", "[ThemeFallback] · Fonts.*",
                "Keep custom theme tokens safe across runtime theme switches with compile-time checks (ASTE050-052), and generate strongly-typed Fonts accessors directly from .ttf/.otf binaries.",
                "[ThemeFallback(nameof(PageRule))] public Color ScrollInk => ...;", "C#"),
            new("Inline transitions & inner-part states", "<Properties Transitions=\"...\" />",
                "Declare transitions inline as a single attribute, pin validation errors with Preview.Error, and target inner template parts directly from flat <States> blocks.",
                "<Properties Transitions=\"RenderTransform(@Theme.AnimationFastMs), Background(@Theme.AnimationFastMs, CubicEaseOut)\" />", "XAML")
        ]),
        new("2.0", "Theme Engine 2.0", AccentKind.Success,
        [
            new("One-class theme architecture", "DefaultTheme : ThemeBase",
                "A single C# class owns both typed tokens and auto-loaded control styles. Include <DefaultTheme /> in App.axaml with zero hand-maintained ResourceInclude lists."),
            new("AngelSix.Mvvm built in", "ViewModelBase · [Observable] · Command(...)",
                "Replaces CommunityToolkit with source-generated [Observable], primary-constructor [Property], inline cached Command(...) / AsyncCommand(...), and ResetToDefaults()."),
            new("Ink profiles & shared brushes", "InkProfile · DefaultTheme.Accents",
                "Light-mode ink stays vibrant instead of muddy brown, DefaultTheme exposes Accents and DefaultAccent, and cached brush instances prevent transition stack overflows.")
        ])
    ];

    #endregion Properties
}

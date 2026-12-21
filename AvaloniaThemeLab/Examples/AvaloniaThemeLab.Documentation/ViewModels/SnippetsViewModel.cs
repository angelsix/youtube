using System.Collections.Generic;
using AngelSix.Themes.Default;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class SnippetsViewModel : PageViewModel
{
    #region Properties

    public override string PageId => "snippets";
    public override string Eyebrow => "STYLED PROPERTIES  &  UI SNIPPETS";
    public override string Title => "From a property to an editor shortcut.";
    public override string Summary => "Declare bindable Avalonia control properties in one line with [Styled], and let the build automatically generate aaui editor snippets for Rider, VS Code, and Visual Studio.";

    public string StyledPropertyCode => """
        using AngelSix.ThemeEngine;
        using Avalonia.Controls;

        namespace Demo.Widgets;

        public partial class CaptionBox : UserControl
        {
            [Styled(Default = "")]
            public partial string Caption { get; set; }

            public CaptionBox() => InitializeComponent();
        }
        """;

    public string CustomSnippetCode => """"
        [UiSnippet(Shortcut = "aauicaption",
            Prefix = "demo",
            Template = """<demo:CaptionBox Caption="$Caption$" />$end$""")]
        public partial class CaptionBox : UserControl { ... }
        """";

    public IReadOnlyList<KeyValueRow> PropertyOwnership { get; } =
    [
        new("[Observable]", "View model state that notifies bindings (AngelSix.Mvvm)."),
        new("[Property]", "Constructor-injected dependency exposed as a get-only property."),
        new("[Styled]", "A control's own bindable Avalonia StyledProperty (supports Default, AffectsRender, Inherits)."),
        new("[Attached<THost>]", "An Avalonia AttachedProperty registered on another control type, with Get/Set and change hooks.")
    ];

    public IReadOnlyList<KeyValueRow> UiSnippets { get; } =
    [
        new("aaui", "Adds the shared xmlns:ui=\"using:AngelSix.Themes.Default\" declaration."),
        new("aauicard", "Inserts a Card with Header, Body, and Footer slots."),
        new("aauiguidecard", "Inserts a clickable GuideCard tinted by its inherited Accent.Kind."),
        new("aauicallout", "Inserts an accent-tinted Callout note box."),
        new("aauiaccentSwatchGrid", "Inserts a live AccentSwatchGrid bound to a theme's accent hues."),
        new("aauicodepreview", "Inserts a syntax-highlighted CodePreview widget.")
    ];

    #endregion Properties
}

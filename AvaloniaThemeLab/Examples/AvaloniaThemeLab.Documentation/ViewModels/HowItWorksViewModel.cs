using System.Collections.Generic;
using AngelSix.Themes.Default;
using AvaloniaThemeLab.Documentation.Models;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class HowItWorksViewModel : PageViewModel
{
    #region Properties

    public override string PageId => "how";
    public override string Eyebrow => "HOW IT WORKS";
    public override string Title => "What happens after the one line.";
    public override string Summary => "The engine does its work in two places: at build time, where source generators turn your theme class into XAML extensions and a list of files; and at start-up, where the theme loads that list and registers itself.";

    public IReadOnlyList<PipelineStage> Pipeline { get; } =
    [
        new("01", "Build", "Generators read the theme class and the project's .axaml files."),
        new("02", "Generate", "One XAML extension per token, plus the list of control files."),
        new("03", "Start", "The app creates the theme in its styles collection."),
        new("04", "Load", "The theme loads base files first, then registers itself."),
        new("05", "Resolve", "Bindings read the current theme whenever a token changes.")
    ];

    public IReadOnlyList<KeyValueRow> TokenNamespaces { get; } =
    [
        new("<TextBlock Foreground=\"{color:TitleInkBrush}\" />\n<TextBlock Foreground=\"@Color.TitleInkBrush\" />", "Colours and brushes: AccentBrush, BackgroundDefault, TextDefault, SurfaceDefaultBrush.") { Language = "XAML" },
        new("<StackPanel Spacing=\"{size:SpacingLg}\" />\n<StackPanel Spacing=\"@Size.SpacingLg\" />", "Numbers, Thickness, CornerRadius: SpacingMd, RadiusSm, ControlHeightMd, IconSizeLg.") { Language = "XAML" },
        new("<TextBlock FontFamily=\"{theme:HeadingFontFamily}\" />\n<TextBlock FontFamily=\"@Theme.HeadingFontFamily\" />", "Everything else: FontFamily, HeadingFontFamily, FontWeightBold, IsDark, IsLight, Illustration.") { Language = "XAML" },
        new("<PathIcon Data=\"{icons:ArrowRight}\" />\n<PathIcon Data=\"@Icons.ArrowRight\" />", "SVG icon geometry from your [IconGallery]: Save, ArrowRight, Palette, Contrast.") { Language = "XAML" }
    ];

    public string LiveTokenCode => """
        [Observable]
        public virtual partial double HoverScale { get; set; } = 1.05;

        [SizeScale(Multipliers = [4, 8, 12, 16], Scalable = true)]
        public virtual double Spacing => BaseSize;
        """;

    public string DarkSeedCode => """
        [Theme]
        public partial class AppTheme : DefaultTheme
        {
            [Observable]
            public partial Color SurfaceDarkSeed { get; set; } = Color.Parse("#222222");

            [AccentHue, ColorRamp(DarkSeed = nameof(SurfaceDarkSeed))]
            [Observable]
            public override partial Color AccentSurface { get; set; } = Color.Parse("#FDFDFD");
        }
        """;

    public string RegionCode => """
        <Border ThemeRegion.IsDark="True" ThemeRegion.Scale="1.25">
            <!-- Everything inside draws in the dark palette at 125% scale -->
        </Border>
        """;

    public string IconsAndMvvmCode => """
        [IconGallery(SvgFolder = "Icons/Svg")]
        public partial class MyIcons : ThemeIconGallery { }

        public sealed partial class MainViewModel(
            [Property] DefaultTheme theme) : ViewModelBase
        {
            public IRelayCommand ToggleDarkCommand => Command(() => Theme.IsDark = !Theme.IsDark);
        }
        """;

    public string FallbackAndFontsCode => """
        [ThemeFallback(nameof(PageRule))]
        public Color ScrollInk => EffectiveIsDark ? Color.Parse("#A2CFB889") : Color.Parse("#978F784C");

        // Strongly-typed bundled Fonts generated from .ttf/.otf files
        public override FontFamily HeadingFontFamily => Fonts.Fraunces;
        """;

    #endregion Properties
}

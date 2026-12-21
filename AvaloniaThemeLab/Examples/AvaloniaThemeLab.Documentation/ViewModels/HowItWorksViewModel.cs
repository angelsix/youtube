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
        new("03", "Start", "<MyTheme /> creates the theme inside Application.Styles."),
        new("04", "Load", "The theme loads base files first, then registers itself."),
        new("05", "Resolve", "Every {color:…} and @Color.… reads the live theme.")
    ];

    public IReadOnlyList<KeyValueRow> TokenNamespaces { get; } =
    [
        new("{color:…} / @Color.…", "Colours and brushes: AccentBrush, BackgroundDefault, TextDefault, SurfaceDefaultBrush."),
        new("{size:…} / @Size.…", "Numbers, Thickness, CornerRadius: SpacingMd, RadiusSm, ControlHeightMd, IconSizeLg."),
        new("{theme:…} / @Theme.…", "Everything else: FontFamily, HeadingFontFamily, FontWeightBold, IsDark, IsLight, Illustration."),
        new("{icons:…} / @Icons.…", "SVG icon geometry from your [IconGallery]: Save, ArrowRight, Palette, Contrast.")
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

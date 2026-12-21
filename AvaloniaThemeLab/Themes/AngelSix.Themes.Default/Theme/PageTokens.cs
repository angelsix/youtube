using Avalonia;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

public partial class DefaultTheme
{
    #region Properties

    public virtual Thickness ButtonPadding => new(SpacingXl, SpacingLg);
    public virtual Thickness TableCellPadding => new(SpacingXl, SpacingLg);
    public virtual double ActionHeight => ControlHeightMd;
    public CornerRadius RoundActionRadius => new(ActionHeight / 2);
    public virtual Color BannerInk => Colors.WhiteSmoke;
    public virtual double PageWidth => SurfaceWidthLg * 3 + SpacingXxl * 4;
    public virtual Thickness SectionPadding => new(SpacingXxl, SpacingXxl * 4);
    public virtual Thickness FeaturePadding => new(SpacingXxl * 2);
    public virtual double SectionTitleSize => FontSizeXxl * 2.25;
    public virtual double PreviewHeight => ControlHeightLg * 4.5;
    public virtual Color BannerAccent => AccentFavourite;
    public virtual Color BannerPanel => SaturationRamp.Mix(BannerFill, BannerInk, 0.08);
    public virtual Color BannerHover => SaturationRamp.Mix(BannerFill, BannerInk, 0.16);
    public virtual BoxShadows HoverPanelShadow => PanelShadow;
    public virtual Thickness CardPadding => new(SpacingXxl);
    public virtual bool AutoHideScrollBars => false;
    public virtual FontFamily HeadingFontFamily => FontFamily;
    public virtual FontStyle EmphasisStyle => FontStyle.Normal;
    public virtual Color HeadingInk => AccentPrimary;
    public virtual Color SectionFill => SurfaceDefault;
    public virtual Color CardFill => SurfaceDefault;
    public virtual Color PageRule => EffectiveIsDark ? Colors.DimGray : Colors.LightGray;
    public virtual Color BannerFill => AccentNeutral;
    public virtual BoxShadows PanelShadow => default;
    public virtual FontFamily CaptionFontFamily => HeadingFontFamily;
    public virtual Color TitleInk => EffectiveIsDark ? Colors.WhiteSmoke : AccentNeutral;
    public virtual Color BodyInk => TitleInk;
    public virtual Color ButtonLine => PageRule;
    public virtual IllustrationPalette Illustration => new(new(AccentPrimary), new(AccentSuccess), TitleInk, CardFill, EffectiveIsDark);
    public virtual Color FrameLine => PageRule;
    public virtual Color HeaderFill => SurfaceDefault;
    public virtual BoxShadows ActionShadow => default;
    public virtual IBrush IntroPaper => new SolidColorBrush(SurfaceDefault);
    public virtual IBrush IllustrationPaper => Brushes.Transparent;
    public virtual BoxShadows PreviewEdge => new(new BoxShadow { IsInset = true, Spread = ThicknessMdDouble, Color = ButtonLine });
    public virtual Color PreviewHeader => SectionFill;
    public virtual Color PreviewHeaderHover => SaturationRamp.Mix(SectionFill, AccentPrimary, 0.25);

    #endregion Properties
}

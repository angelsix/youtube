using AngelSix.ThemeEngine;
using Avalonia.Media;

namespace AngelSix.Themes.Win98;

public partial class Win98Theme
{
    #region Fields

    private (bool IsDark, double Scale)? _win98BrushCacheKey;
    private IBrush? _win98TitleBarBrush;
    private IBrush? _win98InactiveTitleBarBrush;
    private IBrush? _win98StartBannerBrush;
    private IBrush? _win98DitherTrackBrush;
    private IBrush? _win98ProgressBlockBrush;

    #endregion Fields

    #region Bevel Shadows

    /// <summary>Raised 3D button bevel: crisp 2-pass inset highlight/shadow (half the Skia shadow passes of 4-layer bevels).</summary>
    public BoxShadows Win98RaisedBevel => Bevel2(Win98DarkShadow, Win98Highlight);

    /// <summary>Default (Enter) button bevel: 1px outer black outline around a raised 3D bevel.</summary>
    public BoxShadows Win98DefaultButtonBevel => new(
        Inset(-1, -1, Win98DarkShadow),
        [
            Inset(1, 1, Win98DarkShadow),
            Inset(-2, -2, Win98Shadow),
            Inset(2, 2, Win98Highlight)
        ]);

    /// <summary>Pressed 3D button bevel: inverted inset highlights and shadows.</summary>
    public BoxShadows Win98PressedBevel => Bevel2(Win98Highlight, Win98DarkShadow);

    /// <summary>Outer window/dialog/popup bevel: light-shadow outer top-left, white inner top-left, dark outer bottom-right.</summary>
    public BoxShadows Win98WindowBevel => Bevel4(Win98DarkShadow, Win98LightShadow, Win98Shadow, Win98Highlight);

    /// <summary>Sunken input/list/tree/checkbox bevel: dark top-left, white bottom-right.</summary>
    public BoxShadows Win98SunkenBevel => Bevel2(Win98Highlight, Win98Shadow);

    /// <summary>Subtle 1px sunken status-bar pane bevel.</summary>
    public BoxShadows Win98StatusFieldBevel => Bevel2(Win98Highlight, Win98Shadow);

    /// <summary>Raised tab-item top/left/right bevel (no bottom shadow so the active tab merges into the tab panel).</summary>
    public BoxShadows Win98TabBevel => new(
        Inset(-1, 0, Win98DarkShadow),
        [Inset(1, 1, Win98Highlight)]);

    /// <summary>Top-edge raised highlight bevel for the classic bottom Windows 98 taskbar.</summary>
    public BoxShadows Win98TaskbarBevel => new(
        Inset(0, 1, Win98Highlight),
        [Inset(0, 2, Win98LightShadow)]);

    /// <summary>Sunken 2px slider track groove.</summary>
    public BoxShadows Win98TrackGrooveBevel => new(
        Inset(-1, -1, Win98Highlight),
        [Inset(1, 1, Win98DarkShadow)]);

    #endregion Bevel Shadows

    #region Pattern and Gradient Brushes

    /// <summary>Horizontal classic Windows 98 active titlebar gradient (#000080 to #1084D0).</summary>
    [ThemeFallback(nameof(BannerFill))]
    public IBrush Win98TitleBarBrush { get { EnsureWin98BrushCache(); return _win98TitleBarBrush!; } }

    /// <summary>Horizontal classic Windows 98 inactive titlebar gradient (#808080 to #B5B5B5).</summary>
    [ThemeFallback(nameof(PageRule))]
    public IBrush Win98InactiveTitleBarBrush { get { EnsureWin98BrushCache(); return _win98InactiveTitleBarBrush!; } }

    /// <summary>Vertical classic Windows 98 Start Menu sidebar gradient (bottom #000080 navy to top #1084D0 sky blue).</summary>
    [ThemeFallback(nameof(BannerFill))]
    public IBrush Win98StartBannerBrush { get { EnsureWin98BrushCache(); return _win98StartBannerBrush!; } }

    /// <summary>2x2 pixel checkerboard dither pattern for authentic Windows 98 scrollbar tracks and active taskbar buttons.</summary>
    [ThemeFallback(nameof(SurfaceDefault))]
    public IBrush Win98DitherTrackBrush { get { EnsureWin98BrushCache(); return _win98DitherTrackBrush!; } }

    /// <summary>Iconic Windows 98 segmented navy progress blocks (8px block + 2px gap).</summary>
    [ThemeFallback(nameof(AccentPrimary))]
    public IBrush Win98ProgressBlockBrush { get { EnsureWin98BrushCache(); return _win98ProgressBlockBrush!; } }

    #endregion Pattern and Gradient Brushes

    #region Methods

    private void EnsureWin98BrushCache()
    {
        var key = (EffectiveIsDark, BaseSize);
        if (_win98BrushCacheKey == key)
            return;

        _win98BrushCacheKey = key;
        _win98TitleBarBrush = GradientBrushes.Horizontal(Win98TitleActiveStart, Win98TitleActiveEnd);
        _win98InactiveTitleBarBrush = GradientBrushes.Horizontal(Win98TitleInactiveStart, Win98TitleInactiveEnd);
        _win98StartBannerBrush = GradientBrushes.VerticalUp(Win98TitleActiveStart, Win98TitleActiveEnd);
        _win98DitherTrackBrush = PatternBrushes.Dither50(Win98Highlight, Win98Face, scale: BaseSize);
        _win98ProgressBlockBrush = PatternBrushes.VerticalBlocks(
            Win98SelectionFill,
            blockWidth: 8,
            gapWidth: 2,
            height: 1,
            scale: BaseSize);
    }

    private BoxShadow Inset(double x, double y, Color color) => BevelShadows.InsetEdge(x, y, color, BaseSize);

    private BoxShadows Bevel2(Color outerBottomRight, Color outerTopLeft) => BevelShadows.Bevel2(outerBottomRight, outerTopLeft, BaseSize);

    private BoxShadows Bevel4(Color outerBottomRight, Color outerTopLeft, Color innerBottomRight, Color innerTopLeft) =>
        BevelShadows.Bevel4(outerBottomRight, outerTopLeft, innerBottomRight, innerTopLeft, BaseSize);

    #endregion Methods
}

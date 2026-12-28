using System.ComponentModel;
using System.Diagnostics;
using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using Avalonia.Styling;
using Avalonia.Threading;
using SkiaSharp;

namespace AngelSix.Themes.Default;

/// <summary>Opt-in visual surface effects toggleable on any panel or border.</summary>
public enum SurfaceEffectKind { None, Glass }

/// <summary>Visual material finish for a surface effect: refractive Liquid / Prism / Clear glass, Smoked Obsidian, or Frosted Satin.</summary>
public enum GlassFinish { Liquid, Prism, Smoke, Frosted, Clear }

/// <summary>Applies GPU-accelerated Liquid Glass (backdrop blur, normal-map optical curvature, crisp Fresnel rim, and smooth cross-fade) or Smoked/Frosted surfaces derived from the active theme.</summary>
public sealed partial class SurfaceEffect
{
    #region Fields

    private static readonly AttachedProperty<GlassSurfaceLayer?> layerProperty =
        AvaloniaProperty.RegisterAttached<SurfaceEffect, Control, GlassSurfaceLayer?>("Layer");

    private static readonly AttachedProperty<Action?> themeGlassCleanupProperty =
        AvaloniaProperty.RegisterAttached<SurfaceEffect, Border, Action?>("ThemeGlassCleanup");

    private static readonly AttachedProperty<bool> syntheticWrapperProperty =
        AvaloniaProperty.RegisterAttached<SurfaceEffect, Panel, bool>("SyntheticWrapper");

    #endregion Fields

    #region Properties

    [Attached<Control>]
    public static readonly AttachedProperty<SurfaceEffectKind> KindProperty;

    [Attached<Control>(Default = true)]
    public static readonly AttachedProperty<bool> ActiveProperty;

    [Attached<Control>]
    public static readonly AttachedProperty<CornerRadius> CornerRadiusProperty;

    [Attached<Control>(Default = GlassFinish.Liquid)]
    public static readonly AttachedProperty<GlassFinish> FinishProperty;

    #endregion Properties

    #region Methods

    private static void OnKindChanged(Control host, AvaloniaPropertyChangedEventArgs args) => SyncLayer(host);
    private static void OnActiveChanged(Control host, AvaloniaPropertyChangedEventArgs args) => SyncLayer(host);
    private static void OnCornerRadiusChanged(Control host, AvaloniaPropertyChangedEventArgs args) => SyncLayer(host);
    private static void OnFinishChanged(Control host, AvaloniaPropertyChangedEventArgs args) => SyncLayer(host);

    /// <summary>Subscribes a <see cref="CardSurface"/> border to the active theme's <see cref="DefaultTheme.LiquidGlass"/> and <see cref="DefaultTheme.LiquidGlassFinish"/> properties.</summary>
    internal static void AttachThemeGlass(Border border)
    {
        if (border.GetValue(themeGlassCleanupProperty) is not null)
            return;

        DefaultTheme? subscribedTheme = null;
        ThemeContext? subscribedContext = null;

        void SyncThemeGlass()
        {
            var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
            var enabled = theme.LiquidGlass;

            // Keep GlassSurfaceLayer mounted once attached and smoothly cross-fade GlassAmount (0 = solid CardFill, 1 = Liquid Glass).
            if (enabled || border.GetValue(layerProperty) is not null)
            {
                EnsureBorderGlassHost(border);
                SetKind(border, SurfaceEffectKind.Glass);
                SetActive(border, true);
                if (border.GetValue(layerProperty) is { } layer)
                {
                    layer.Finish = theme.LiquidGlassFinish;
                    layer.IsVisible = true;
                    layer.SetGlassTarget(enabled ? 1.0 : 0.0);
                }
            }
        }

        void OnThemePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(DefaultTheme.LiquidGlass)
                or nameof(DefaultTheme.LiquidGlassFinish)
                or nameof(DefaultTheme.DefaultAccent)
                or nameof(DefaultTheme.IsDark)
                or nameof(DefaultTheme.CardFill))
                SyncThemeGlass();
        }

        void BindActiveTheme()
        {
            var next = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
            if (!ReferenceEquals(subscribedTheme, next))
            {
                if (subscribedTheme is not null)
                    subscribedTheme.PropertyChanged -= OnThemePropertyChanged;
                subscribedTheme = next;
                subscribedTheme.PropertyChanged += OnThemePropertyChanged;
            }
            SyncThemeGlass();
        }

        void OnContextChanged(object? sender, PropertyChangedEventArgs e) => BindActiveTheme();

        void OnAttached(object? sender, VisualTreeAttachmentEventArgs e)
        {
            subscribedContext = ThemeContext.Resolver?.Invoke();
            if (subscribedContext is not null)
                subscribedContext.PropertyChanged += OnContextChanged;
            BindActiveTheme();
        }

        void UnsubscribeTheme()
        {
            if (subscribedContext is not null)
            {
                subscribedContext.PropertyChanged -= OnContextChanged;
                subscribedContext = null;
            }
            if (subscribedTheme is not null)
            {
                subscribedTheme.PropertyChanged -= OnThemePropertyChanged;
                subscribedTheme = null;
            }
        }

        void OnDetached(object? sender, VisualTreeAttachmentEventArgs e) => UnsubscribeTheme();

        border.AttachedToVisualTree += OnAttached;
        border.DetachedFromVisualTree += OnDetached;
        border.SetValue(themeGlassCleanupProperty, () =>
        {
            border.AttachedToVisualTree -= OnAttached;
            border.DetachedFromVisualTree -= OnDetached;
            UnsubscribeTheme();
        });

        // Apply immediately so newly mounted pages render the active material on Frame 1.
        SyncThemeGlass();
    }

    /// <summary>Detaches theme-glass subscriptions and removes the glass layer when a border leaves <c>Raised</c>/<c>Accent</c>.</summary>
    internal static void DetachThemeGlass(Border border)
    {
        if (border.GetValue(themeGlassCleanupProperty) is { } cleanup)
        {
            cleanup();
            border.SetValue(themeGlassCleanupProperty, null);
        }

        if (border.GetValue(layerProperty) is { } layer)
        {
            if (layer.Parent is Panel parentPanel)
            {
                parentPanel.Children.Remove(layer);
                if (parentPanel.GetValue(syntheticWrapperProperty) && ReferenceEquals(border.Child, parentPanel))
                {
                    var original = parentPanel.Children.Count > 0 ? parentPanel.Children[0] : null;
                    parentPanel.Children.Clear();
                    border.Child = original;
                }
            }
            border.SetValue(layerProperty, null);
        }

        SetKind(border, SurfaceEffectKind.None);
        SetActive(border, false);
    }

    private static void EnsureBorderGlassHost(Border border)
    {
        if (border.GetValue(layerProperty) is not null)
            return;

        if (border.Child is null)
            return;

        var layer = new GlassSurfaceLayer(border, fullBleedBorder: border);
        border.SetValue(layerProperty, layer);

        if (border.Child is Panel existingPanel && existingPanel is not StackPanel && existingPanel is not WrapPanel && existingPanel is not DockPanel)
        {
            existingPanel.Children.Insert(0, layer);
            if (existingPanel is Grid grid)
            {
                if (grid.RowDefinitions.Count > 1) Grid.SetRowSpan(layer, grid.RowDefinitions.Count);
                if (grid.ColumnDefinitions.Count > 1) Grid.SetColumnSpan(layer, grid.ColumnDefinitions.Count);
            }
        }
        else
        {
            var originalChild = border.Child;
            border.Child = null;
            var wrapper = new Panel { ClipToBounds = false };
            wrapper.SetValue(syntheticWrapperProperty, true);
            wrapper.Children.Add(layer);
            wrapper.Children.Add(originalChild);
            border.Child = wrapper;
        }
    }

    private static void SyncLayer(Control host)
    {
        if (host is not Panel panel)
            return;

        var isGlass = GetKind(host) == SurfaceEffectKind.Glass;
        var active = isGlass && GetActive(host);
        var existing = panel.GetValue(layerProperty);

        if (!isGlass || !active)
        {
            if (existing is not null)
            {
                panel.Children.Remove(existing);
                panel.SetValue(layerProperty, null);
            }
            return;
        }

        if (existing is null)
        {
            existing = new GlassSurfaceLayer(host, fullBleedBorder: null);
            panel.SetValue(layerProperty, existing);
            panel.Children.Insert(0, existing);
        }

        existing.CornerRadius = GetCornerRadius(host);
        existing.Finish = GetFinish(host);
        existing.IsVisible = true;

        if (panel is Grid grid)
        {
            if (grid.RowDefinitions.Count > 1)
                Grid.SetRowSpan(existing, grid.RowDefinitions.Count);
            if (grid.ColumnDefinitions.Count > 1)
                Grid.SetColumnSpan(existing, grid.ColumnDefinitions.Count);
        }
    }

    #endregion Methods

    #region Types

    /// <summary>GPU-accelerated Skia backdrop blur, normal-map optical lens displacement, and crisp Fresnel rim.</summary>
    private sealed class LiquidGlassDrawOperation(
        Rect bounds,
        double radius,
        GlassFinish finish,
        double glassAmount,
        Color solidCardFill,
        Color solidBorderColor,
        Color neutralBase,
        Color accentPrimary,
        Color accentPartner,
        Color specularLight,
        bool isDark) : ICustomDrawOperation
    {
        // Cached once per process: wide 22% smooth parabolic lens normal map for organic optical bending.
        private static readonly Lazy<SKImage> lensNormalMap = new(BuildLensNormalMap);

        public Rect Bounds => bounds;

        public void Dispose() { }

        public bool HitTest(Point p) => false;

        public bool Equals(ICustomDrawOperation? other) => false;

        public void Render(ImmediateDrawingContext context)
        {
            if (bounds.Width <= 2 || bounds.Height <= 2)
                return;

            var leaseFeature = context.TryGetFeature<ISkiaSharpApiLeaseFeature>();
            if (leaseFeature is null)
                return;

            using var lease = leaseFeature.Lease();
            var canvas = lease.SkCanvas;

            var skRect = new SKRect(
                (float)bounds.X,
                (float)bounds.Y,
                (float)bounds.Right,
                (float)bounds.Bottom);
            var r = (float)Math.Min(radius, Math.Min(skRect.Width, skRect.Height) * 0.5);
            using var outerRRect = new SKRoundRect(skRect, r, r);

            var (blurSigma, satBoost, topAlpha, botAlpha, dispScale, hasGrain) = finish switch
            {
                GlassFinish.Prism => isDark
                    ? (9.5f, 1.42f, (byte)56, (byte)80, 22f, false)
                    : (9.5f, 1.24f, (byte)162, (byte)184, 22f, false),
                GlassFinish.Smoke => isDark
                    ? (20f, 1.18f, (byte)132, (byte)162, 0f, false)
                    : (20f, 1.12f, (byte)196, (byte)214, 0f, false),
                GlassFinish.Frosted => isDark
                    ? (26f, 1.14f, (byte)112, (byte)138, 0f, true)
                    : (26f, 1.10f, (byte)204, (byte)222, 0f, true),
                GlassFinish.Clear => isDark
                    ? (6f, 1.32f, (byte)34, (byte)52, 24f, false)
                    : (6f, 1.18f, (byte)138, (byte)162, 24f, false),
                // Default: Natural seamless Liquid Glass — wide 20px optical curvature, soft feathered volume, zero 1px bright border.
                _ => isDark
                    ? (11f, 1.34f, (byte)58, (byte)82, 22f, false)
                    : (11f, 1.20f, (byte)172, (byte)194, 22f, false)
            };

            var t = Math.Clamp((float)glassAmount, 0f, 1f);
            var hasLens = dispScale > 0.1f && t > 0.02f;

            // Fast path when fully solid (t == 0): draw exact solid CardFill + PageRule border with zero GPU blur cost.
            if (t <= 0.005f)
            {
                using var solidFill = new SKPaint { IsAntialias = true, Color = new SKColor(solidCardFill.R, solidCardFill.G, solidCardFill.B, 255) };
                canvas.DrawRoundRect(outerRRect, solidFill);
                var solidEdge = new SKRect(skRect.Left + 0.5f, skRect.Top + 0.5f, skRect.Right - 0.5f, skRect.Bottom - 0.5f);
                using var solidEdgeRR = new SKRoundRect(solidEdge, Math.Max(0, r - 0.5f), Math.Max(0, r - 0.5f));
                using var solidPen = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1f, Color = new SKColor(solidBorderColor.R, solidBorderColor.G, solidBorderColor.B, solidBorderColor.A) };
                canvas.DrawRoundRect(solidEdgeRR, solidPen);
                return;
            }

            // 0. Soft deep ambient elevation shadow so the glass floats organically above the scene.
            using (var bleedPaint = new SKPaint
            {
                IsAntialias = true,
                Style = SKPaintStyle.Fill,
                Color = isDark
                    ? new SKColor(0, 0, 0, (byte)(74 * t))
                    : new SKColor(accentPrimary.R, accentPrimary.G, accentPrimary.B, (byte)(22 * t)),
                MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 16f)
            })
            {
                var shadowRect = new SKRect(skRect.Left, skRect.Top + 4f, skRect.Right, skRect.Bottom + 8f);
                using var shadowRRect = new SKRoundRect(shadowRect, r + 2f, r + 2f);
                canvas.DrawRoundRect(shadowRRect, bleedPaint);
            }

            // 1. Single-pass GPU backdrop blur + gentle vibrancy + wide smooth normal-map lens displacement (scaled smoothly by t).
            canvas.Save();
            canvas.ClipRoundRect(outerRRect, SKClipOperation.Intersect, true);
            {
                var activeBlur = Math.Max(0.5f, blurSigma * t);
                var activeSat = 1f + (satBoost - 1f) * t;
                using var blur = SKImageFilter.CreateBlur(activeBlur, activeBlur, SKShaderTileMode.Clamp);
                using var sat = SKColorFilter.CreateColorMatrix(BuildSaturationMatrix(activeSat));
                using var vibrantBlur = SKImageFilter.CreateColorFilter(sat, blur);

                if (hasLens && skRect.Width > 32 && skRect.Height > 32)
                {
                    var mapImg = lensNormalMap.Value;
                    var srcRect = new SKRect(0, 0, mapImg.Width, mapImg.Height);
                    using var mapFilter = SKImageFilter.CreateImage(mapImg, srcRect, skRect, new SKSamplingOptions(SKFilterMode.Linear));
                    using var displaced = SKImageFilter.CreateDisplacementMapEffect(
                        SKColorChannel.R,
                        SKColorChannel.G,
                        dispScale * t,
                        mapFilter,
                        vibrantBlur);
                    canvas.SaveLayer(new SKCanvasSaveLayerRec { Bounds = skRect, Backdrop = displaced });
                    canvas.Restore();
                }
                else
                {
                    canvas.SaveLayer(new SKCanvasSaveLayerRec { Bounds = skRect, Backdrop = vibrantBlur });
                    canvas.Restore();
                }
            }

            // 2. Seamless cross-fade body: interpolates smoothly from 100% opaque solidCardFill (t=0) to translucent neutralBase (t=1) — NEVER drops through 0% alpha!
            var blendTopColor = MixColor(solidCardFill, neutralBase, t);
            var blendBotColor = MixColor(solidCardFill, neutralBase, t);
            var effTopAlpha = (byte)Math.Clamp((int)MathF.Round(255f + (topAlpha - 255f) * t), 0, 255);
            var effBotAlpha = (byte)Math.Clamp((int)MathF.Round(255f + (botAlpha - 255f) * t), 0, 255);
            using (var bodyPaint = new SKPaint { IsAntialias = true })
            {
                bodyPaint.Shader = SKShader.CreateLinearGradient(
                    new SKPoint(skRect.Left, skRect.Top),
                    new SKPoint(skRect.Left, skRect.Bottom),
                    [
                        new SKColor(blendTopColor.R, blendTopColor.G, blendTopColor.B, effTopAlpha),
                        new SKColor(blendBotColor.R, blendBotColor.G, blendBotColor.B, effBotAlpha)
                    ],
                    [0f, 1f],
                    SKShaderTileMode.Clamp);
                canvas.DrawRoundRect(outerRRect, bodyPaint);
            }

            // 3. Optional optical micro-grain for Frosted Satin finish.
            if (hasGrain)
            {
                using var grainPaint = new SKPaint
                {
                    Color = new SKColor(specularLight.R, specularLight.G, specularLight.B, isDark ? (byte)11 : (byte)16),
                    Shader = SKShader.CreatePerlinNoiseFractalNoise(0.85f, 0.85f, 2, 0f)
                };
                canvas.DrawRoundRect(outerRRect, grainPaint);
            }

            // 4. Subtle internal bottom-right convex lens depth shadow (clipped sharply inside the glass silhouette — zero fuzzy outer halo).
            if (hasLens)
            {
                var innerDepthRect = new SKRect(skRect.Left + 1.5f, skRect.Top + 1.5f, skRect.Right - 1.5f, skRect.Bottom - 1.5f);
                using var innerDepthRRect = new SKRoundRect(innerDepthRect, Math.Max(0, r - 1.5f), Math.Max(0, r - 1.5f));
                using var depthPaint = new SKPaint
                {
                    IsAntialias = true,
                    Style = SKPaintStyle.Stroke,
                    StrokeWidth = 4.0f,
                    MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 3.0f),
                    Shader = SKShader.CreateLinearGradient(
                        new SKPoint(innerDepthRect.Left, innerDepthRect.Top),
                        new SKPoint(innerDepthRect.Right, innerDepthRect.Bottom),
                        [
                            new SKColor(accentPrimary.R, accentPrimary.G, accentPrimary.B, isDark ? (byte)28 : (byte)18),
                            SKColors.Transparent,
                            new SKColor(0, 0, 0, isDark ? (byte)76 : (byte)22)
                        ],
                        [0f, 0.45f, 1f],
                        SKShaderTileMode.Clamp)
                };
                canvas.DrawRoundRect(innerDepthRRect, depthPaint);
            }

            canvas.Restore();

            // 5. Crisp, unblurred, low-key physical glass rim (sharp silhouette, never fuzzy Gaussian blur, never harsh bright white).
            var edgeRect = new SKRect(skRect.Left + 0.5f, skRect.Top + 0.5f, skRect.Right - 0.5f, skRect.Bottom - 0.5f);
            using var edgeRRect = new SKRoundRect(edgeRect, Math.Max(0, r - 0.5f), Math.Max(0, r - 0.5f));
            using var rimPaint = new SKPaint
            {
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.0f,
                Shader = finish == GlassFinish.Prism
                    ? SKShader.CreateLinearGradient(
                        new SKPoint(edgeRect.Left, edgeRect.Top),
                        new SKPoint(edgeRect.Right, edgeRect.Bottom),
                        [
                            new SKColor(accentPrimary.R, accentPrimary.G, accentPrimary.B, isDark ? (byte)96 : (byte)110),
                            new SKColor(specularLight.R, specularLight.G, specularLight.B, isDark ? (byte)24 : (byte)52),
                            new SKColor(accentPartner.R, accentPartner.G, accentPartner.B, isDark ? (byte)84 : (byte)96)
                        ],
                        [0f, 0.5f, 1f],
                        SKShaderTileMode.Clamp)
                    : SKShader.CreateLinearGradient(
                        new SKPoint(edgeRect.Left, edgeRect.Top),
                        new SKPoint(edgeRect.Right, edgeRect.Bottom),
                        [
                            new SKColor(specularLight.R, specularLight.G, specularLight.B, isDark ? (byte)58 : (byte)165),
                            new SKColor(accentPrimary.R, accentPrimary.G, accentPrimary.B, isDark ? (byte)32 : (byte)58),
                            new SKColor(specularLight.R, specularLight.G, specularLight.B, isDark ? (byte)14 : (byte)32),
                            new SKColor(accentPartner.R, accentPartner.G, accentPartner.B, isDark ? (byte)48 : (byte)85)
                        ],
                        [0f, 0.30f, 0.68f, 1f],
                        SKShaderTileMode.Clamp)
            };
            canvas.DrawRoundRect(edgeRRect, rimPaint);
        }

        /// <summary>Builds a wide, smooth zero-seam parabolic lens normal map (22% outer curvature tapering smoothly to 0).</summary>
        private static SKImage BuildLensNormalMap()
        {
            const int size = 96;
            const float bevel = 0.22f;
            using var bitmap = new SKBitmap(size, size, SKColorType.Rgba8888, SKAlphaType.Opaque);
            for (var y = 0; y < size; y++)
            {
                var v = (y + 0.5f) / size;
                var dyEdge = MathF.Min(v, 1f - v);
                var ny = v < 0.5f ? -1f : 1f;

                for (var x = 0; x < size; x++)
                {
                    var u = (x + 0.5f) / size;
                    var dxEdge = MathF.Min(u, 1f - u);
                    var nx = u < 0.5f ? -1f : 1f;

                    var sx = dxEdge < bevel ? MathF.Pow(1f - dxEdge / bevel, 2.4f) : 0f;
                    var sy = dyEdge < bevel ? MathF.Pow(1f - dyEdge / bevel, 2.4f) : 0f;

                    var rByte = (byte)Math.Clamp((int)MathF.Round(128f + nx * sx * 127f), 0, 255);
                    var gByte = (byte)Math.Clamp((int)MathF.Round(128f + ny * sy * 127f), 0, 255);
                    bitmap.SetPixel(x, y, new SKColor(rByte, gByte, 128, 255));
                }
            }
            return SKImage.FromPixelCopy(bitmap.Info, bitmap.GetPixels(), bitmap.RowBytes);
        }

        private static Color MixColor(Color a, Color b, float t) =>
            Color.FromRgb(
                (byte)Math.Clamp((int)MathF.Round(a.R + (b.R - a.R) * t), 0, 255),
                (byte)Math.Clamp((int)MathF.Round(a.G + (b.G - a.G) * t), 0, 255),
                (byte)Math.Clamp((int)MathF.Round(a.B + (b.B - a.B) * t), 0, 255));

        private static float[] BuildSaturationMatrix(float s)
        {
            const float rw = 0.2126f;
            const float gw = 0.7152f;
            const float bw = 0.0722f;
            var sr = (1f - s) * rw;
            var sg = (1f - s) * gw;
            var sb = (1f - s) * bw;
            return
            [
                sr + s, sg,     sb,     0, 0,
                sr,     sg + s, sb,     0, 0,
                sr,     sg,     sb + s, 0, 0,
                0,      0,      0,      1, 0
            ];
        }
    }

    /// <summary>Draws GPU-blurred optical Liquid Glass behind any panel or CardSurface border, honouring local ThemeRegion polarity.</summary>
    internal sealed class GlassSurfaceLayer : Control
    {
        private readonly Control _host;
        private readonly Border? _fullBleedBorder;
        private ThemeContext? _subscribedContext;
        private CornerRadius _cornerRadius;
        private GlassFinish _finish = GlassFinish.Liquid;
        private double _glassAmount = 1.0;
        private double _fromAmount = 1.0;
        private double _targetAmount = 1.0;
        private DispatcherTimer? _fadeTimer;
        private long _fadeStartTicks;
        private bool _hasPainted;

        public CornerRadius CornerRadius
        {
            get => _cornerRadius;
            set
            {
                if (_cornerRadius == value) return;
                _cornerRadius = value;
                InvalidateVisual();
            }
        }

        public GlassFinish Finish
        {
            get => _finish;
            set
            {
                if (_finish == value) return;
                _finish = value;
                InvalidateVisual();
            }
        }

        public GlassSurfaceLayer(Control host, Border? fullBleedBorder = null)
        {
            _host = host;
            _fullBleedBorder = fullBleedBorder;
            IsHitTestVisible = false;
            ClipToBounds = false;
            ZIndex = -1;
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            _host.ActualThemeVariantChanged += OnHostThemeVariantChanged;
            _subscribedContext = ThemeContext.Resolver?.Invoke();
            if (_subscribedContext is not null)
                _subscribedContext.PropertyChanged += OnContextChanged;
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            StopFade();
            _host.ActualThemeVariantChanged -= OnHostThemeVariantChanged;
            if (_subscribedContext is not null)
            {
                _subscribedContext.PropertyChanged -= OnContextChanged;
                _subscribedContext = null;
            }
            base.OnDetachedFromVisualTree(e);
        }

        public void SetGlassTarget(double target)
        {
            target = Math.Clamp(target, 0.0, 1.0);
            if (!_hasPainted)
            {
                StopFade();
                _glassAmount = _fromAmount = _targetAmount = target;
                InvalidateVisual();
                return;
            }

            if (Math.Abs(_targetAmount - target) < 0.001)
                return;

            _fromAmount = _glassAmount;
            _targetAmount = target;
            _fadeStartTicks = Stopwatch.GetTimestamp();
            _fadeTimer ??= new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            _fadeTimer.Tick -= OnFadeTick;
            _fadeTimer.Tick += OnFadeTick;
            if (!_fadeTimer.IsEnabled)
                _fadeTimer.Start();
        }

        public override void Render(DrawingContext context)
        {
            var drawRect = ComputeFullBleedRect(out var radius);
            if (drawRect.Width <= 2 || drawRect.Height <= 2)
                return;

            _hasPainted = true;

            var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
            var isDark = ResolveRegionIsDark(_fullBleedBorder ?? (Control)this) ?? theme.EffectiveIsDark;

            var accent = theme.HeadingInk;
            var hsl = accent.ToHsl();
            var partner = new HslColor(hsl.A, (hsl.H + VectorBackdrop.DefaultHueSpread) % 360.0, hsl.S, hsl.L).ToRgb();

            var neutralBase = isDark ? theme.AccentSurfaceDarkSeed : theme.AccentSurface;
            var solidCardFill = isDark ? theme.CardFill : theme.AccentSurface;
            var solidBorderColor = theme.PageRule;
            var specularLight = isDark ? theme.TitleInk : theme.SurfaceDefault;

            context.Custom(new LiquidGlassDrawOperation(
                drawRect,
                radius,
                _finish,
                _glassAmount,
                solidCardFill,
                solidBorderColor,
                neutralBase,
                accent,
                partner,
                specularLight,
                isDark));
        }

        private void OnHostThemeVariantChanged(object? sender, EventArgs e) => InvalidateVisual();

        private void OnContextChanged(object? sender, PropertyChangedEventArgs e) => InvalidateVisual();

        private void OnFadeTick(object? sender, EventArgs e)
        {
            var elapsedMs = (Stopwatch.GetTimestamp() - _fadeStartTicks) * 1000.0 / Stopwatch.Frequency;
            var t = Math.Clamp(elapsedMs / 240.0, 0.0, 1.0);
            var smooth = t * t * (3.0 - 2.0 * t);
            _glassAmount = _fromAmount + (_targetAmount - _fromAmount) * smooth;
            InvalidateVisual();
            if (t >= 1.0)
                StopFade();
        }

        private void StopFade()
        {
            if (_fadeTimer is not null)
            {
                _fadeTimer.Stop();
                _fadeTimer.Tick -= OnFadeTick;
            }
        }

        private static bool? ResolveRegionIsDark(Visual start)
        {
            for (Visual? cur = start; cur is not null; cur = cur.Parent as Visual)
            {
                if (cur is StyledElement se && ThemeRegion.GetIsDark(se) is { } explicitDark)
                    return explicitDark;
            }
            return null;
        }

        private Rect ComputeFullBleedRect(out double radius)
        {
            if (_fullBleedBorder is not null)
            {
                var pad = _fullBleedBorder.Padding;
                var bt = _fullBleedBorder.BorderThickness;
                radius = _fullBleedBorder.CornerRadius.TopLeft;
                return new Rect(
                    -(pad.Left + bt.Left),
                    -(pad.Top + bt.Top),
                    _fullBleedBorder.Bounds.Width,
                    _fullBleedBorder.Bounds.Height);
            }

            radius = _cornerRadius.TopLeft;
            return new Rect(0, 0, Bounds.Width, Bounds.Height);
        }
    }

    #endregion Types
}
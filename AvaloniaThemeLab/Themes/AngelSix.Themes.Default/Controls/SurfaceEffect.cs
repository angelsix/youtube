using System.ComponentModel;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using SkiaSharp;

namespace AngelSix.Themes.Default;

/// <summary>Opt-in visual surface effects toggleable on any panel or border.</summary>
public enum SurfaceEffectKind { None, Glass }

/// <summary>Visual material finish for a surface effect: refractive Liquid / Prism / Clear glass, Smoked Obsidian, or Frosted Satin.</summary>
public enum GlassFinish { Liquid, Prism, Smoke, Frosted, Clear }

/// <summary>Applies GPU-accelerated Apple-style Liquid Glass (with refractive edge-bending lens rim) or Smoked/Frosted surfaces derived purely from the active theme.</summary>
public sealed partial class SurfaceEffect
{
    #region Fields

    private static readonly AttachedProperty<GlassSurfaceLayer?> LayerProperty =
        AvaloniaProperty.RegisterAttached<SurfaceEffect, Control, GlassSurfaceLayer?>("Layer");

    private static readonly AttachedProperty<bool> ThemeGlassAttachedProperty =
        AvaloniaProperty.RegisterAttached<SurfaceEffect, Border, bool>("ThemeGlassAttached");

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

    /// <summary>Subscribes a <see cref="CardSurface"/> border to the active theme's <see cref="DefaultTheme.LiquidGlass"/> flag.</summary>
    internal static void AttachThemeGlass(Border border)
    {
        if (border.GetValue(ThemeGlassAttachedProperty))
            return;

        border.SetValue(ThemeGlassAttachedProperty, true);

        DefaultTheme? subscribedTheme = null;
        ThemeContext? subscribedContext = null;

        void SyncThemeGlass()
        {
            var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
            var enabled = theme.LiquidGlass;

            if (enabled)
            {
                EnsureBorderGlassHost(border);
                SetKind(border, SurfaceEffectKind.Glass);
                SetActive(border, true);
                if (border.GetValue(LayerProperty) is { } layer)
                {
                    layer.IsVisible = true;
                    layer.Opacity = 1.0;
                    layer.InvalidateVisual();
                }
            }
            else
            {
                if (GetKind(border) == SurfaceEffectKind.Glass)
                    SetActive(border, false);
                if (border.GetValue(LayerProperty) is { } layer)
                {
                    layer.Opacity = 0.0;
                    layer.IsVisible = false;
                }
            }
        }

        void OnThemePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(DefaultTheme.LiquidGlass) or nameof(DefaultTheme.DefaultAccent) or nameof(DefaultTheme.IsDark) or nameof(DefaultTheme.CardFill))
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

        border.AttachedToVisualTree += (_, _) =>
        {
            subscribedContext = ThemeContext.Resolver?.Invoke();
            if (subscribedContext is not null)
                subscribedContext.PropertyChanged += OnContextChanged;
            BindActiveTheme();
        };

        border.DetachedFromVisualTree += (_, _) =>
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
        };
    }

    private static void EnsureBorderGlassHost(Border border)
    {
        if (border.GetValue(LayerProperty) is not null)
            return;

        if (border.Child is null)
            return;

        var layer = new GlassSurfaceLayer(border, fullBleedBorder: border);
        border.SetValue(LayerProperty, layer);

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
        var existing = panel.GetValue(LayerProperty);

        if (!isGlass || !active)
        {
            if (existing is not null)
            {
                panel.Children.Remove(existing);
                panel.SetValue(LayerProperty, null);
            }
            return;
        }

        if (existing is null)
        {
            existing = new GlassSurfaceLayer(host, fullBleedBorder: null);
            panel.SetValue(LayerProperty, existing);
            panel.Children.Insert(0, existing);
        }

        existing.CornerRadius = GetCornerRadius(host);
        existing.Finish = GetFinish(host);
        existing.Opacity = 1.0;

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

    /// <summary>GPU-accelerated Skia backdrop blur + real normal-map optical lens displacement + crisp curved specular bevel.</summary>
    private sealed class LiquidGlassDrawOperation(
        Rect bounds,
        double radius,
        GlassFinish finish,
        Color neutralBase,
        Color accentPrimary,
        Color accentPartner,
        Color specularLight,
        bool isDark) : ICustomDrawOperation
    {
        // Cached once per process: smooth zero-seam parabolic rounded-rect lens normal map (R = dx, G = dy, 128 = 0).
        private static readonly Lazy<SKImage> LensNormalMap = new(BuildLensNormalMap);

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
                    ? (8.5f, 1.48f, (byte)54, (byte)76, 18f, false)
                    : (8.5f, 1.28f, (byte)112, (byte)138, 18f, false),
                GlassFinish.Smoke => isDark
                    ? (20f, 1.18f, (byte)132, (byte)162, 0f, false)
                    : (20f, 1.15f, (byte)172, (byte)194, 0f, false),
                GlassFinish.Frosted => isDark
                    ? (26f, 1.15f, (byte)112, (byte)138, 0f, true)
                    : (26f, 1.12f, (byte)182, (byte)204, 0f, true),
                GlassFinish.Clear => isDark
                    ? (5.5f, 1.38f, (byte)32, (byte)50, 22f, false)
                    : (5.5f, 1.22f, (byte)78, (byte)98, 22f, false),
                // Default: True optical Apple Liquid Glass — crystal-clear neutral body (ZERO white fog), real GPU normal-map lens bending.
                _ => isDark
                    ? (10f, 1.38f, (byte)56, (byte)78, 18f, false)
                    : (10f, 1.24f, (byte)120, (byte)146, 18f, false)
            };

            var hasLens = dispScale > 0.1f;

            // 0. Soft dark grounding shadow outside the glass so it lifts organically off the 3D scene.
            using (var bleedPaint = new SKPaint
            {
                IsAntialias = true,
                Style = SKPaintStyle.Fill,
                Color = isDark
                    ? new SKColor(0, 0, 0, 72)
                    : new SKColor(accentPrimary.R, accentPrimary.G, accentPrimary.B, 20),
                MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 14f)
            })
            {
                var shadowRect = new SKRect(skRect.Left, skRect.Top + 4f, skRect.Right, skRect.Bottom + 7f);
                using var shadowRRect = new SKRoundRect(shadowRect, r + 2f, r + 2f);
                canvas.DrawRoundRect(shadowRRect, bleedPaint);
            }

            // 1. Primary GPU backdrop blur + natural vibrancy + TRUE GPU optical lens displacement map (bends backdrop smoothly around curved bevel with ZERO inner seam!).
            canvas.Save();
            canvas.ClipRoundRect(outerRRect, SKClipOperation.Intersect, true);
            {
                using var blur = SKImageFilter.CreateBlur(blurSigma, blurSigma, SKShaderTileMode.Clamp);
                using var sat = SKColorFilter.CreateColorMatrix(BuildSaturationMatrix(satBoost));
                using var vibrantBlur = SKImageFilter.CreateColorFilter(sat, blur);

                if (hasLens && skRect.Width > 32 && skRect.Height > 32)
                {
                    var mapImg = LensNormalMap.Value;
                    var srcRect = new SKRect(0, 0, mapImg.Width, mapImg.Height);
                    using var mapFilter = SKImageFilter.CreateImage(mapImg, srcRect, skRect, new SKSamplingOptions(SKFilterMode.Linear));
                    using var displaced = SKImageFilter.CreateDisplacementMapEffect(
                        SKColorChannel.R,
                        SKColorChannel.G,
                        dispScale,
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

            // 2. Crystal-clear deep neutral tint (ZERO white haze/ghost wash across the face!).
            using (var bodyPaint = new SKPaint { IsAntialias = true })
            {
                bodyPaint.Shader = SKShader.CreateLinearGradient(
                    new SKPoint(skRect.Left, skRect.Top),
                    new SKPoint(skRect.Left, skRect.Bottom),
                    [
                        new SKColor(neutralBase.R, neutralBase.G, neutralBase.B, topAlpha),
                        new SKColor(neutralBase.R, neutralBase.G, neutralBase.B, botAlpha)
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

            // 4. Tight inner optical depth shadow along the bottom-right curve (creates genuine 3D convex lens thickness without any white fog).
            if (hasLens)
            {
                var innerShadowRect = new SKRect(skRect.Left + 1.5f, skRect.Top + 1.5f, skRect.Right - 1.5f, skRect.Bottom - 1.5f);
                using var innerShadowRRect = new SKRoundRect(innerShadowRect, Math.Max(0, r - 1.5f), Math.Max(0, r - 1.5f));
                using var innerDepth = new SKPaint
                {
                    IsAntialias = true,
                    Style = SKPaintStyle.Stroke,
                    StrokeWidth = 3.5f,
                    MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 2.5f),
                    Shader = SKShader.CreateLinearGradient(
                        new SKPoint(innerShadowRect.Left, innerShadowRect.Top),
                        new SKPoint(innerShadowRect.Right, innerShadowRect.Bottom),
                        [
                            SKColors.Transparent,
                            SKColors.Transparent,
                            new SKColor(0, 0, 0, isDark ? (byte)95 : (byte)28)
                        ],
                        [0f, 0.58f, 1f],
                        SKShaderTileMode.Clamp)
                };
                canvas.DrawRoundRect(innerShadowRRect, innerDepth);
            }

            canvas.Restore();

            // 5. Razor-crisp, tight curved glass specular highlight strictly on the outer bevel edge (bright specular catch on top-left curve, soft bounce on bottom-right, zero white bleed onto the face).
            var edgeRect = new SKRect(skRect.Left + 0.6f, skRect.Top + 0.6f, skRect.Right - 0.6f, skRect.Bottom - 0.6f);
            using var edgeRRect = new SKRoundRect(edgeRect, Math.Max(0, r - 0.6f), Math.Max(0, r - 0.6f));
            using var rimPaint = new SKPaint
            {
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = hasLens ? 1.25f : 0.9f,
                Shader = finish == GlassFinish.Prism
                    ? SKShader.CreateLinearGradient(
                        new SKPoint(edgeRect.Left, edgeRect.Top),
                        new SKPoint(edgeRect.Right, edgeRect.Bottom),
                        [
                            new SKColor(accentPrimary.R, accentPrimary.G, accentPrimary.B, isDark ? (byte)135 : (byte)125),
                            new SKColor(specularLight.R, specularLight.G, specularLight.B, isDark ? (byte)28 : (byte)55),
                            new SKColor(accentPartner.R, accentPartner.G, accentPartner.B, isDark ? (byte)115 : (byte)110)
                        ],
                        [0f, 0.5f, 1f],
                        SKShaderTileMode.Clamp)
                    : SKShader.CreateLinearGradient(
                        new SKPoint(edgeRect.Left, edgeRect.Top),
                        new SKPoint(edgeRect.Right, edgeRect.Bottom),
                        [
                            new SKColor(specularLight.R, specularLight.G, specularLight.B, isDark ? (byte)(hasLens ? 145 : 54) : (byte)225),
                            new SKColor(specularLight.R, specularLight.G, specularLight.B, isDark ? (byte)22 : (byte)45),
                            new SKColor(specularLight.R, specularLight.G, specularLight.B, isDark ? (byte)8 : (byte)18),
                            new SKColor(specularLight.R, specularLight.G, specularLight.B, isDark ? (byte)(hasLens ? 74 : 28) : (byte)125)
                        ],
                        [0f, 0.20f, 0.78f, 1f],
                        SKShaderTileMode.Clamp)
            };
            canvas.DrawRoundRect(edgeRRect, rimPaint);
        }

        /// <summary>Builds a smooth, zero-seam parabolic lens normal map (R = X displacement, G = Y displacement, 128 = neutral).</summary>
        private static SKImage BuildLensNormalMap()
        {
            const int size = 96;
            const float bevel = 0.16f; // outer 16% curves smoothly into flat center (zero inner seam)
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

                    // Smoothly combine X and Y lens curvature near corners and edges
                    var sx = dxEdge < bevel ? MathF.Pow(1f - dxEdge / bevel, 2.2f) : 0f;
                    var sy = dyEdge < bevel ? MathF.Pow(1f - dyEdge / bevel, 2.2f) : 0f;

                    var rByte = (byte)Math.Clamp((int)MathF.Round(128f + nx * sx * 127f), 0, 255);
                    var gByte = (byte)Math.Clamp((int)MathF.Round(128f + ny * sy * 127f), 0, 255);
                    bitmap.SetPixel(x, y, new SKColor(rByte, gByte, 128, 255));
                }
            }
            return SKImage.FromBitmap(bitmap);
        }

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

    /// <summary>Draws GPU-blurred, optical edge-bending Liquid Glass behind any panel or CardSurface border.</summary>
    public sealed class GlassSurfaceLayer : Control
    {
        private readonly Border? _fullBleedBorder;
        private CornerRadius _cornerRadius;
        private GlassFinish _finish = GlassFinish.Liquid;

        public CornerRadius CornerRadius
        {
            get => _cornerRadius;
            set
            {
                _cornerRadius = value;
                InvalidateVisual();
            }
        }

        public GlassFinish Finish
        {
            get => _finish;
            set
            {
                _finish = value;
                InvalidateVisual();
            }
        }

        public GlassSurfaceLayer(Control host, Border? fullBleedBorder = null)
        {
            _fullBleedBorder = fullBleedBorder;
            IsHitTestVisible = false;
            ClipToBounds = false;
            ZIndex = -1;
            Transitions =
            [
                new DoubleTransition
                {
                    Property = OpacityProperty,
                    Duration = TimeSpan.FromMilliseconds(180),
                    Easing = new CubicEaseOut()
                }
            ];
            host.ActualThemeVariantChanged += (_, _) => InvalidateVisual();
            if (ThemeContext.Resolver?.Invoke() is { } ctx)
            {
                void OnContextChanged(object? sender, PropertyChangedEventArgs e) => InvalidateVisual();
                ctx.PropertyChanged += OnContextChanged;
                host.DetachedFromVisualTree += (_, _) => ctx.PropertyChanged -= OnContextChanged;
            }
        }

        public override void Render(DrawingContext context)
        {
            var drawRect = ComputeFullBleedRect(out var radius);
            if (drawRect.Width <= 2 || drawRect.Height <= 2)
                return;

            var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
            var isDark = theme.EffectiveIsDark;
            var accent = theme.HeadingInk;
            var hsl = accent.ToHsl();
            var partner = new HslColor(hsl.A, (hsl.H + 22.0) % 360.0, hsl.S, hsl.L).ToRgb();

            // Pure neutral obsidian/alabaster base (never paints contradictory blue over the backdrop!).
            var neutralBase = isDark ? theme.AccentSurfaceDarkSeed : theme.AccentSurface;
            var specularLight = isDark ? theme.TitleInk : theme.SurfaceDefault;

            context.Custom(new LiquidGlassDrawOperation(
                drawRect,
                radius,
                _finish,
                neutralBase,
                accent,
                partner,
                specularLight,
                isDark));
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
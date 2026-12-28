using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>Opt-in visual surface effects toggleable on any panel or border.</summary>
public enum SurfaceEffectKind { None, Glass }

/// <summary>Visual finish for a glass surface effect.</summary>
public enum GlassFinish { Liquid, Frosted, Clear }

/// <summary>Applies a toggleable, borderless translucent glass surface derived purely from the active theme.</summary>
public sealed partial class SurfaceEffect
{
    #region Fields

    private static readonly AttachedProperty<GlassSurfaceLayer?> LayerProperty =
        AvaloniaProperty.RegisterAttached<SurfaceEffect, Panel, GlassSurfaceLayer?>("Layer");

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

    private static void SyncLayer(Control host)
    {
        if (host is not Panel panel)
            return;

        var active = GetKind(host) == SurfaceEffectKind.Glass && GetActive(host);
        var existing = panel.GetValue(LayerProperty);

        if (!active)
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
            existing = new GlassSurfaceLayer(host);
            panel.SetValue(LayerProperty, existing);
            panel.Children.Insert(0, existing);
        }

        existing.CornerRadius = GetCornerRadius(host);
        existing.Finish = GetFinish(host);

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

    /// <summary>Draws a borderless translucent glass fill and soft specular top sheen using only the active theme palette.</summary>
    public sealed class GlassSurfaceLayer : Control
    {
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

        public GlassSurfaceLayer(Control host)
        {
            IsHitTestVisible = false;
            ZIndex = -1;
            host.ActualThemeVariantChanged += (_, _) => InvalidateVisual();
            if (ThemeContext.Resolver?.Invoke() is { } ctx)
            {
                void OnContextChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e) => InvalidateVisual();
                ctx.PropertyChanged += OnContextChanged;
                host.DetachedFromVisualTree += (_, _) => ctx.PropertyChanged -= OnContextChanged;
            }
        }

        public override void Render(DrawingContext context)
        {
            if (Bounds.Width <= 2 || Bounds.Height <= 2)
                return;

            var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
            var isDark = theme.EffectiveIsDark;
            var baseColor = theme.CardFill;
            var sheenColor = isDark ? theme.TitleInk : theme.SurfaceDefault;
            var r = _cornerRadius.TopLeft;
            var fullRect = new Rect(0, 0, Bounds.Width, Bounds.Height);

            var (topAlpha, midAlpha) = _finish switch
            {
                GlassFinish.Frosted => isDark ? ((byte)176, (byte)156) : ((byte)222, (byte)204),
                GlassFinish.Clear => isDark ? ((byte)52, (byte)36) : ((byte)92, (byte)72),
                _ => isDark ? ((byte)124, (byte)102) : ((byte)192, (byte)174)
            };

            // Borderless liquid-glass body: translucent frosted tint letting prism facets and glows shine through.
            var body = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.15, 1, RelativeUnit.Relative),
                GradientStops =
                [
                    new GradientStop(Color.FromArgb(topAlpha, baseColor.R, baseColor.G, baseColor.B), 0.0),
                    new GradientStop(Color.FromArgb(midAlpha, baseColor.R, baseColor.G, baseColor.B), 0.52),
                    new GradientStop(Color.FromArgb((byte)Math.Min(255, midAlpha + 16), baseColor.R, baseColor.G, baseColor.B), 1.0)
                ]
            };
            context.DrawRectangle(body, null, fullRect, r, r);

            // Liquid-glass overhead specular reflection + gentle chromatic bottom depth.
            var sheen = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.05, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.25, 1, RelativeUnit.Relative),
                GradientStops =
                [
                    new GradientStop(Color.FromArgb(isDark ? (byte)34 : (byte)112, sheenColor.R, sheenColor.G, sheenColor.B), 0.0),
                    new GradientStop(Color.FromArgb(isDark ? (byte)12 : (byte)36, sheenColor.R, sheenColor.G, sheenColor.B), 0.22),
                    new GradientStop(Colors.Transparent, 0.48),
                    new GradientStop(Color.FromArgb(isDark ? (byte)16 : (byte)28, sheenColor.R, sheenColor.G, sheenColor.B), 1.0)
                ]
            };
            context.DrawRectangle(sheen, null, fullRect, r, r);

            // Pure luminous liquid-glass Fresnel edge (light-only gradient, never dark/black) catching light at top-left and bottom-right.
            var edgeRect = new Rect(0.75, 0.75, Bounds.Width - 1.5, Bounds.Height - 1.5);
            var fresnel = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
                [
                    new GradientStop(Color.FromArgb(isDark ? (byte)92 : (byte)220, sheenColor.R, sheenColor.G, sheenColor.B), 0.0),
                    new GradientStop(Color.FromArgb(isDark ? (byte)28 : (byte)72, sheenColor.R, sheenColor.G, sheenColor.B), 0.26),
                    new GradientStop(Color.FromArgb(isDark ? (byte)10 : (byte)24, sheenColor.R, sheenColor.G, sheenColor.B), 0.65),
                    new GradientStop(Color.FromArgb(isDark ? (byte)46 : (byte)120, sheenColor.R, sheenColor.G, sheenColor.B), 1.0)
                ]
            };
            context.DrawRectangle(null, new Pen(fresnel, 1.15), edgeRect, Math.Max(0, r - 0.75), Math.Max(0, r - 0.75));
        }
    }

    #endregion Types
}

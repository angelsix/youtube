using System;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>Attached behavior drawing a theme-bound dotted desktop selection marquee ("ants nest") when dragging on empty desktop space.</summary>
public sealed partial class DesktopMarquee
{
    #region Fields

    private static readonly AttachedProperty<MarqueeState?> stateProperty =
        AvaloniaProperty.RegisterAttached<DesktopMarquee, Canvas, MarqueeState?>("State");

    #endregion Fields

    #region Properties

    /// <summary>Enables dotted marquee selection dragging on empty areas of a desktop <see cref="Canvas"/>.</summary>
    [Attached<Canvas>]
    public static readonly AttachedProperty<bool> EnabledProperty;

    /// <summary>Optional theme-bound stroke brush for the selection marquee (defaults to the active theme's <see cref="DefaultTheme.BannerInk"/>).</summary>
    [Attached<Canvas>]
    public static readonly AttachedProperty<IBrush?> StrokeBrushProperty;

    /// <summary>Optional theme-bound fill brush for the selection marquee (defaults to a translucent tint of the active theme's <see cref="DefaultTheme.AccentPrimary"/>).</summary>
    [Attached<Canvas>]
    public static readonly AttachedProperty<IBrush?> FillBrushProperty;

    #endregion Properties

    #region Methods

    private static void OnEnabledChanged(Canvas canvas, AvaloniaPropertyChangedEventArgs args)
    {
        if (args.GetNewValue<bool>())
        {
            canvas.PointerPressed += OnPointerPressed;
            canvas.PointerMoved += OnPointerMoved;
            canvas.PointerReleased += OnPointerReleased;
            canvas.PointerCaptureLost += OnPointerCaptureLost;
        }
        else
        {
            canvas.PointerPressed -= OnPointerPressed;
            canvas.PointerMoved -= OnPointerMoved;
            canvas.PointerReleased -= OnPointerReleased;
            canvas.PointerCaptureLost -= OnPointerCaptureLost;
            ClearMarquee(canvas);
        }
    }

    private static void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Canvas canvas || !ReferenceEquals(e.Source, canvas))
            return;

        if (!e.GetCurrentPoint(canvas).Properties.IsLeftButtonPressed)
            return;

        var activeTheme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme;
        var stroke = GetStrokeBrush(canvas)
            ?? new SolidColorBrush(activeTheme?.BannerInk ?? activeTheme?.PageRule ?? Avalonia.Media.Colors.Gray);
        var accent = activeTheme?.AccentPrimary ?? activeTheme?.BannerFill ?? Avalonia.Media.Colors.Gray;
        var fill = GetFillBrush(canvas)
            ?? new SolidColorBrush(Color.FromArgb(40, accent.R, accent.G, accent.B));
        var thickness = activeTheme?.ThicknessSmDouble ?? 1.0;

        var origin = e.GetPosition(canvas);
        var rect = new Rectangle
        {
            Stroke = stroke,
            StrokeThickness = thickness,
            StrokeDashArray = new AvaloniaList<double> { 1, 1 },
            Fill = fill,
            IsHitTestVisible = false,
            ZIndex = 900
        };

        Canvas.SetLeft(rect, origin.X);
        Canvas.SetTop(rect, origin.Y);
        canvas.Children.Add(rect);
        canvas.SetValue(stateProperty, new MarqueeState(origin, rect));
        e.Pointer.Capture(canvas);
    }

    private static void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (sender is not Canvas canvas)
            return;

        var state = canvas.GetValue(stateProperty);
        if (state is null)
            return;

        var current = e.GetPosition(canvas);
        var x = Math.Min(state.Origin.X, current.X);
        var y = Math.Min(state.Origin.Y, current.Y);
        var w = Math.Abs(current.X - state.Origin.X);
        var h = Math.Abs(current.Y - state.Origin.Y);

        Canvas.SetLeft(state.Box, x);
        Canvas.SetTop(state.Box, y);
        state.Box.Width = w;
        state.Box.Height = h;
    }

    private static void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (sender is not Canvas canvas)
            return;

        ClearMarquee(canvas);
        e.Pointer.Capture(null);
    }

    private static void OnPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (sender is Canvas canvas)
            ClearMarquee(canvas);
    }

    private static void ClearMarquee(Canvas canvas)
    {
        var state = canvas.GetValue(stateProperty);
        if (state is not null)
            canvas.Children.Remove(state.Box);
        canvas.SetValue(stateProperty, null);
    }

    #endregion Methods

    #region Types

    private sealed record MarqueeState(Point Origin, Rectangle Box);

    #endregion Types
}

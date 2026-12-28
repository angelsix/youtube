using System;
using System.ComponentModel;
using AngelSix.ThemeEngine;
using AngelSix.ThemeEngine.Generated;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AngelSix.Themes.CleanJuice;

/// <summary>Attached neon energy glow effect driven by the control's active <see cref="AccentKind"/> and theme tokens.</summary>
public sealed partial class CleanJuiceGlow
{
    #region Properties

    /// <summary>When true, applies a theme-colored <see cref="DropShadowEffect"/> matching the element's inherited accent hue.</summary>
    [Attached<Control>]
    public static readonly AttachedProperty<bool> EnabledProperty;

    /// <summary>Blur radius multiplier for the glow halo (default 12 at BaseSize 1).</summary>
    [Attached<Control>(Default = 12.0)]
    public static readonly AttachedProperty<double> BlurProperty;

    #endregion Properties

    #region Methods

    private static void OnEnabledChanged(Control control, AvaloniaPropertyChangedEventArgs args)
    {
        if (args.NewValue is true)
        {
            Attach(control);
            ApplyGlow(control);
        }
        else
        {
            Detach(control);
            if (control.Effect is DropShadowEffect)
                control.Effect = null;
        }
    }

    private static void OnBlurChanged(Control control, AvaloniaPropertyChangedEventArgs args)
    {
        if (GetEnabled(control))
            ApplyGlow(control);
    }

    private static void Attach(Control control)
    {
        control.PropertyChanged -= OnControlPropertyChanged;
        control.PropertyChanged += OnControlPropertyChanged;
        control.AttachedToVisualTree -= OnAttached;
        control.AttachedToVisualTree += OnAttached;
        control.DetachedFromVisualTree -= OnDetached;
        control.DetachedFromVisualTree += OnDetached;
    }

    private static void Detach(Control control)
    {
        control.PropertyChanged -= OnControlPropertyChanged;
        control.AttachedToVisualTree -= OnAttached;
        control.DetachedFromVisualTree -= OnDetached;
        if (ThemeContext.Resolver?.Invoke() is { } context)
            context.PropertyChanged -= OnThemeContextChanged;
    }

    private static void OnAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is not Control control)
            return;

        if (ThemeContext.Resolver?.Invoke() is { } context)
        {
            context.PropertyChanged -= OnThemeContextChanged;
            context.PropertyChanged += OnThemeContextChanged;
        }

        ApplyGlow(control);
    }

    private static void OnDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (ThemeContext.Resolver?.Invoke() is { } context)
            context.PropertyChanged -= OnThemeContextChanged;
    }

    private static void OnThemeContextChanged(object? sender, PropertyChangedEventArgs e)
    {
        // Re-resolved lazily on next layout/property update; theme swaps trigger resource & Accent invalidations.
    }

    private static void OnControlPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is Control control && GetEnabled(control) && e.Property == Accent.KindProperty)
            ApplyGlow(control);
    }

    private static void ApplyGlow(Control control)
    {
        var theme = ThemeContext.Resolver?.Invoke()?.Active as DefaultTheme ?? DefaultTheme.Current;
        var accent = Accent.GetKind(control);
        var color = ResolveAccentColor(theme, accent);
        var blur = Math.Max(2.0, GetBlur(control) * Math.Max(0.5, theme.BaseSize));

        control.Effect = new DropShadowEffect
        {
            OffsetX = 0,
            OffsetY = 0,
            BlurRadius = blur,
            Opacity = theme.EffectiveIsDark ? 0.85 : 0.45,
            Color = color
        };
    }

    private static Color ResolveAccentColor(DefaultTheme theme, AccentKind kind) => kind switch
    {
        AccentKind.Primary => theme.AccentPrimary,
        AccentKind.Success => theme.AccentSuccess,
        AccentKind.Warning => theme.AccentWarning,
        AccentKind.Favourite => theme.AccentFavourite,
        AccentKind.Error => theme.AccentError,
        AccentKind.Info => theme.AccentInfo,
        AccentKind.Destructive => theme.AccentDestructive,
        AccentKind.Subtle => theme.AccentSubtle,
        AccentKind.Neutral => theme.HeadingInk,
        AccentKind.Surface => theme.HeadingInk,
        _ => theme.AccentPrimary
    };

    #endregion Methods
}

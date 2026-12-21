using System;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace AngelSix.Themes.Default;

/// <summary>
/// Draws an underline beneath the active item in a horizontal navigation <see cref="Panel"/>
/// and smoothly slides it across when <see cref="ActiveIndex"/> changes.
/// </summary>
public sealed partial class NavIndicator : Control
{
    #region Fields

    private Rect _current;
    private Rect _from;
    private Rect _target;
    private TimeSpan? _start;
    private bool _animating;

    #endregion Fields

    #region Properties

    /// <summary>The horizontal panel containing the navigation items.</summary>
    [Styled]
    public partial Panel? Links { get; set; }

    /// <summary>Zero-based index of the currently active navigation item in <see cref="Links"/>.</summary>
    [Styled(Default = -1)]
    public partial int ActiveIndex { get; set; }

    /// <summary>Thickness of the drawn underline.</summary>
    [Styled(Default = 2d, AffectsArrange = true)]
    public partial double LineThickness { get; set; }

    /// <summary>Brush used to paint the underline.</summary>
    [Styled(AffectsRender = true)]
    public partial IBrush? Ink { get; set; }

    /// <summary>Duration of the traveling slide animation.</summary>
    [Styled]
    public partial TimeSpan Duration { get; set; }

    #endregion Properties

    #region Methods

    private void OnActiveIndexChanged(int previous, int current) => UpdateIndicator(animate: true);

    private void OnLinksChanged(Panel? previous, Panel? current) => UpdateIndicator(animate: false);

    protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
    {
        base.OnLoaded(e);
        UpdateIndicator(animate: false);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var result = base.ArrangeOverride(finalSize);
        UpdateIndicator(animate: false);
        return result;
    }

    private void UpdateIndicator(bool animate)
    {
        if (Links is not { } links || !IsEffectivelyVisible)
            return;

        if (ActiveIndex < 0 || ActiveIndex >= links.Children.Count)
        {
            _animating = false;
            _current = default;
            _target = default;
            InvalidateVisual();
            return;
        }

        var selected = links.Children[ActiveIndex];
        var bounds = selected.Bounds;
        if (bounds.Width <= 0)
            return;

        var padding = selected is NavDropdown dropdown
            ? dropdown.FindControl<Button>("PART_Trigger")?.Padding ?? default
            : selected is TemplatedControl control ? control.Padding : default;
        var padLeft = padding.Left;
        var padRight = padding.Right;
        var width = Math.Max(0, bounds.Width - padLeft - padRight);
        var next = new Rect(bounds.X + padLeft, Bounds.Height - LineThickness, width, LineThickness);

        if (_target == next)
            return;

        _from = _current;
        _target = next;
        _start = null;

        if ((animate || _animating) && _current.Width > 0 && TopLevel.GetTopLevel(this) is { } owner)
        {
            if (!_animating)
                owner.RequestAnimationFrame(Slide);
            _animating = true;
        }
        else
        {
            _animating = false;
            _current = _target;
            InvalidateVisual();
        }
    }

    private void Slide(TimeSpan now)
    {
        if (!_animating)
            return;

        _start ??= now;
        var t = Duration > TimeSpan.Zero ? Math.Clamp((now - _start.Value) / Duration, 0, 1) : 1;
        var amount = t * t * (3 - 2 * t);
        _current = new Rect(
            _from.X + (_target.X - _from.X) * amount,
            _from.Y + (_target.Y - _from.Y) * amount,
            _from.Width + (_target.Width - _from.Width) * amount,
            _target.Height);

        InvalidateVisual();
        _animating = t < 1;
        if (_animating)
            TopLevel.GetTopLevel(this)?.RequestAnimationFrame(Slide);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Ink is not null && _current.Width > 0)
            context.FillRectangle(Ink, _current);
    }

    #endregion Methods
}

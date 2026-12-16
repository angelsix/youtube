using System;
using System.Linq;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AvaloniaThemeLab.WidgetLibrary.Controls;

public sealed class SectionNavigation : Control
{
    private Button? _active;
    private Rect _current;
    private Rect _from;
    private Rect _target;
    private TimeSpan? _start;
    private bool _animating;

    public static readonly StyledProperty<StackPanel?> LinksProperty =
        AvaloniaProperty.Register<SectionNavigation, StackPanel?>(nameof(Links));
    public static readonly StyledProperty<ScrollViewer?> PageProperty =
        AvaloniaProperty.Register<SectionNavigation, ScrollViewer?>(nameof(Page));
    public static readonly StyledProperty<double> LineThicknessProperty =
        AvaloniaProperty.Register<SectionNavigation, double>(nameof(LineThickness), 1);
    public static readonly StyledProperty<IBrush?> InkProperty =
        AvaloniaProperty.Register<SectionNavigation, IBrush?>(nameof(Ink));
    public static readonly StyledProperty<TimeSpan> DurationProperty =
        AvaloniaProperty.Register<SectionNavigation, TimeSpan>(nameof(Duration));

    public StackPanel? Links { get => GetValue(LinksProperty); set => SetValue(LinksProperty, value); }
    public ScrollViewer? Page { get => GetValue(PageProperty); set => SetValue(PageProperty, value); }
    public double LineThickness { get => GetValue(LineThicknessProperty); set => SetValue(LineThicknessProperty, value); }
    public IBrush? Ink { get => GetValue(InkProperty); set => SetValue(InkProperty, value); }
    public TimeSpan Duration { get => GetValue(DurationProperty); set => SetValue(DurationProperty, value); }

    static SectionNavigation()
    {
        AffectsRender<SectionNavigation>(InkProperty);
        AffectsArrange<SectionNavigation>(LineThicknessProperty);
        PageProperty.Changed.AddClassHandler<SectionNavigation>((indicator, change) =>
        {
            if (change.OldValue is ScrollViewer previous)
                previous.ScrollChanged -= indicator.OnScroll;
            if (change.NewValue is ScrollViewer currentPage)
                currentPage.ScrollChanged += indicator.OnScroll;
        });
    }

    protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
    {
        base.OnLoaded(e);
        UpdateIndicator(false);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var result = base.ArrangeOverride(finalSize);
        UpdateIndicator(false);
        return result;
    }

    private void OnScroll(object? sender, ScrollChangedEventArgs e) => UpdateIndicator(true);

    private void UpdateIndicator(bool animate)
    {
        if (Page is not { } page || Links is not { } links || !IsEffectivelyVisible)
            return;

        var marker = page.Offset.Y <= 0 ? 0 : page.Offset.Y + page.Viewport.Height * 0.22;
        var atEnd = page.ScrollBarMaximum.Y > 0 && page.Offset.Y >= page.ScrollBarMaximum.Y - 1;
        Button? selected = null;
        foreach (var button in links.Children.OfType<Button>())
        {
            if (button.CommandParameter is Control section && (atEnd || section.Bounds.Y <= marker))
                selected = button;
        }
        if (selected is null)
            return;

        if (_active != selected)
        {
            if (_active != null)
                ButtonFace.SetKind(_active, ButtonRole.Navigation);
            ButtonFace.SetKind(selected, ButtonRole.Current);
            _active = selected;
        }

        var bounds = selected.Bounds;
        var next = new Rect(bounds.X + selected.Padding.Left, bounds.Bottom - LineThickness,
            Math.Max(0, bounds.Width - selected.Padding.Left - selected.Padding.Right), LineThickness);
        if (_target == next)
            return;

        _from = _current;
        _target = next;
        _start = null;
        if (animate && _current.Width > 0 && TopLevel.GetTopLevel(this) is { } owner)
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
        _current = new Rect(_from.X + (_target.X - _from.X) * amount, _target.Y,
            _from.Width + (_target.Width - _from.Width) * amount, _target.Height);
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
}

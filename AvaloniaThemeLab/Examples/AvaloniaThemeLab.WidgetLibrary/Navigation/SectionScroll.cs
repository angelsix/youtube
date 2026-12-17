using System;
using System.Runtime.CompilerServices;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;

namespace AvaloniaThemeLab.WidgetLibrary.Navigation;

/// <summary>One section jump per viewer. New links retarget it and manual scrolling takes over.</summary>
public sealed partial class SectionScroll
{
    #region Fields

    private readonly ScrollViewer _page;
    private Control? _destination;
    private TimeSpan? _start;
    private TimeSpan _duration;
    private Vector _initial;
    private Vector _last;

    #endregion Fields

    #region Properties

    [Attached<ScrollViewer>]
    public static readonly AttachedProperty<TimeSpan> DurationProperty;

    [Attached<Control>]
    public static readonly AttachedProperty<ScrollViewer?> AnchorInProperty;

    private static ConditionalWeakTable<ScrollViewer, SectionScroll> Instances { get; } = [];

    public Action<Action<TimeSpan>> RequestFrame { get; set; }

    #endregion Properties

    #region Constructors

    private SectionScroll(ScrollViewer viewer)
    {
        _page = viewer;
        RequestFrame = callback => TopLevel.GetTopLevel(_page)?.RequestAnimationFrame(callback);
    }

    #endregion Constructors

    #region Methods

    public static SectionScroll For(ScrollViewer viewer) => Instances.GetValue(viewer, value => new SectionScroll(value));

    private static void OnAnchorInChanged(Control target, AvaloniaPropertyChangedEventArgs change)
    {
        target.Loaded -= RegisterAnchor;
        if (change.OldValue is ScrollViewer previous)
            previous.UnregisterAnchorCandidate(target);
        if (change.NewValue is ScrollViewer current)
        {
            if (target.IsLoaded)
                current.RegisterAnchorCandidate(target);
            else
                target.Loaded += RegisterAnchor;
        }
    }

    private static void RegisterAnchor(object? sender, Avalonia.Interactivity.RoutedEventArgs args)
    {
        var target = (Control)sender!;
        target.Loaded -= RegisterAnchor;
        GetAnchorIn(target)?.RegisterAnchorCandidate(target);
    }

    public void MoveTo(Control section)
    {
        var pending = _destination != null;
        _destination = section;
        _initial = _last = _page.Offset;
        _start = null;
        _duration = GetDuration(_page);
        if (!pending)
            RequestFrame(Advance);
    }

    private void Advance(TimeSpan now)
    {
        if (_page.Offset != _last || _page.Content is not Control content ||
            _destination?.TranslatePoint(default, content) is not { } point)
        {
            _destination = null;
            return;
        }

        _start ??= now;
        var progress = _duration > TimeSpan.Zero ? Math.Clamp((now - _start.Value) / _duration, 0, 1) : 1;
        var amount = progress * progress * (3 - 2 * progress);
        var end = Math.Clamp(point.Y, 0, Math.Max(0, _page.Extent.Height - _page.Viewport.Height));
        _page.Offset = new Vector(_initial.X, _initial.Y + (end - _initial.Y) * amount);
        _last = _page.Offset;
        if (progress < 1)
            RequestFrame(Advance);
        else
            _destination = null;
    }

    #endregion Methods
}

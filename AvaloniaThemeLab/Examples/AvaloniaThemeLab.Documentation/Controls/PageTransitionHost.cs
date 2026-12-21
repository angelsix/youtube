using System;
using System.Collections;
using System.Collections.Generic;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Threading;

namespace AvaloniaThemeLab.Documentation.Controls;

/// <summary>
/// Keeps instantiated pages alive in memory (preloading siblings in the background after first paint)
/// so page switches are instant, and plays a smooth fade + gentle upward rise entrance animation.
/// </summary>
public sealed partial class PageTransitionHost : Panel
{
    #region Fields

    private readonly Dictionary<object, Control> _cache = new();
    private Control? _visiblePage;
    private Control? _animatingPage;
    private TranslateTransform? _animatingTransform;
    private TimeSpan? _animStart;
    private bool _animating;
    private bool _preloadStarted;

    #endregion Fields

    #region Properties

    /// <summary>The currently active page ViewModel.</summary>
    [Styled]
    public partial object? ActivePage { get; set; }

    /// <summary>All page ViewModels to preload in the background after initial load.</summary>
    [Styled]
    public partial IEnumerable? PreloadPages { get; set; }

    /// <summary>Optional parent ScrollViewer reset to top whenever the page changes.</summary>
    [Styled]
    public partial ScrollViewer? ScrollContainer { get; set; }

    /// <summary>Duration of the page entrance animation.</summary>
    [Styled]
    public partial TimeSpan Duration { get; set; }

    /// <summary>Vertical travel distance in DIPs for the gentle rise entrance.</summary>
    [Styled(Default = 12d)]
    public partial double SlideOffset { get; set; }

    #endregion Properties

    #region Methods

    protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
    {
        base.OnLoaded(e);

        if (ActivePage is not null)
            ShowPage(ActivePage, animate: false);

        StartBackgroundPreload();
    }

    private void OnActivePageChanged(object? previous, object? current)
    {
        if (current is not null)
            ShowPage(current, animate: previous is not null);
    }

    private void OnPreloadPagesChanged(IEnumerable? previous, IEnumerable? current)
    {
        if (IsLoaded)
            StartBackgroundPreload();
    }

    private void ShowPage(object pageModel, bool animate)
    {
        var view = GetOrCreateView(pageModel);
        if (view is null)
            return;

        if (ReferenceEquals(_visiblePage, view))
            return;

        if (_visiblePage is not null)
        {
            _visiblePage.IsVisible = false;
            _visiblePage.IsHitTestVisible = false;
        }

        _visiblePage = view;
        view.IsVisible = true;
        view.IsHitTestVisible = true;

        if (ScrollContainer is { } scroller)
            scroller.Offset = new Vector(scroller.Offset.X, 0);

        if (animate && Duration > TimeSpan.Zero && TopLevel.GetTopLevel(this) is { } owner)
        {
            _animatingPage = view;
            _animatingTransform = new TranslateTransform(0, SlideOffset);
            view.RenderTransform = _animatingTransform;
            view.Opacity = 0;
            _animStart = null;

            if (!_animating)
            {
                _animating = true;
                owner.RequestAnimationFrame(TickAnimation);
            }
        }
        else
        {
            _animating = false;
            view.Opacity = 1;
            view.RenderTransform = null;
        }
    }

    private void TickAnimation(TimeSpan now)
    {
        if (!_animating || _animatingPage is null || _animatingTransform is null)
            return;

        _animStart ??= now;
        var t = Duration > TimeSpan.Zero ? Math.Clamp((now - _animStart.Value) / Duration, 0, 1) : 1;
        // Cubic ease-out: fast start, crisp settle.
        var ease = 1 - Math.Pow(1 - t, 3);

        _animatingPage.Opacity = ease;
        _animatingTransform.Y = SlideOffset * (1 - ease);

        if (t < 1)
        {
            TopLevel.GetTopLevel(this)?.RequestAnimationFrame(TickAnimation);
        }
        else
        {
            _animating = false;
            _animatingPage.Opacity = 1;
            _animatingPage.RenderTransform = null;
            _animatingPage = null;
            _animatingTransform = null;
        }
    }

    private Control? GetOrCreateView(object pageModel)
    {
        if (_cache.TryGetValue(pageModel, out var existing))
            return existing;

        var template = this.FindDataTemplate(pageModel);
        var built = template?.Build(pageModel);
        if (built is null)
            return null;

        built.DataContext = pageModel;
        built.IsVisible = false;
        built.IsHitTestVisible = false;
        _cache[pageModel] = built;
        Children.Add(built);
        return built;
    }

    private void StartBackgroundPreload()
    {
        if (_preloadStarted || PreloadPages is null)
            return;

        _preloadStarted = true;
        var queue = new Queue<object>();
        foreach (var item in PreloadPages)
        {
            if (item is not null && !_cache.ContainsKey(item))
                queue.Enqueue(item);
        }

        void PreloadNext()
        {
            if (queue.Count == 0)
                return;

            var next = queue.Dequeue();
            if (!_cache.ContainsKey(next))
                GetOrCreateView(next);

            if (queue.Count > 0)
                Dispatcher.UIThread.Post(PreloadNext, DispatcherPriority.Background);
        }

        if (queue.Count > 0)
            Dispatcher.UIThread.Post(PreloadNext, DispatcherPriority.Background);
    }

    #endregion Methods
}

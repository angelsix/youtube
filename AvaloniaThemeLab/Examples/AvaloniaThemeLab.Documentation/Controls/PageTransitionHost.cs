using System.Collections;
using System.Collections.Generic;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Threading;

namespace AvaloniaThemeLab.Documentation.Controls;

/// <summary>
/// Keeps instantiated pages alive in memory (preloading siblings in the background after first paint)
/// and switches at the final position without hiding the incoming page for a frame.
/// </summary>
public sealed partial class PageTransitionHost : Panel
{
    #region Fields

    private readonly Dictionary<object, Control> _cache = new();
    private Control? _visiblePage;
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

    #endregion Properties

    #region Methods

    protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
    {
        base.OnLoaded(e);

        if (ActivePage is not null)
            ShowPage(ActivePage);

        StartBackgroundPreload();
    }

    private void OnActivePageChanged(object? previous, object? current)
    {
        if (current is not null)
            ShowPage(current);
    }

    private void OnPreloadPagesChanged(IEnumerable? previous, IEnumerable? current)
    {
        if (IsLoaded)
            StartBackgroundPreload();
    }

    private void ShowPage(object pageModel)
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
            if (!_cache.ContainsKey(next) && GetOrCreateView(next) is { } page && Bounds.Width > 0)
            {
                // Realise templates and text at the reading width before the first click.
                page.IsVisible = true;
                page.Measure(new Size(Bounds.Width, double.PositiveInfinity));
                page.IsVisible = false;
            }

            if (queue.Count > 0)
                Dispatcher.UIThread.Post(PreloadNext, DispatcherPriority.Background);
        }

        if (queue.Count > 0)
            Dispatcher.UIThread.Post(PreloadNext, DispatcherPriority.Background);
    }

    #endregion Methods
}

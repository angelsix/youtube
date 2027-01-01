using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;

namespace AngelSix.Themes.Default.Dialogs;

/// <summary>Maps dialog ViewModel types to View factories for DI-driven dialog presentation.</summary>
public sealed class DialogViewRegistry
{
    #region Fields

    private readonly Dictionary<Type, Func<IServiceProvider, Control>> _factories = [];

    #endregion Fields

    #region Methods

    public DialogViewRegistry Map<TViewModel, TView>()
        where TViewModel : DialogViewModelBase
        where TView : Control, new()
    {
        _factories[typeof(TViewModel)] = _ => new TView();
        return this;
    }

    public DialogViewRegistry Map<TViewModel>(Func<IServiceProvider, Control> factory)
        where TViewModel : DialogViewModelBase
    {
        _factories[typeof(TViewModel)] = factory;
        return this;
    }

    internal Control? TryCreateView(Type viewModelType, IServiceProvider services) =>
        _factories.TryGetValue(viewModelType, out var factory) ? factory(services) : null;

    #endregion Methods
}

/// <summary>Default DI + MVVM implementation of <see cref="IDialogService"/> supporting parent-scoped stacking, modal/non-modal overlays, and concurrency rules.</summary>
public sealed class DialogService : IDialogService
{
    #region Fields

    public const string GlobalScopeKey = "Global";

    private readonly IServiceProvider _services;
    private readonly DialogViewRegistry _views;
    private readonly List<ScopeRegistration> _scopes = [];
    private readonly List<DialogEntry> _openEntries = [];
    private int _nextZIndex = 10;

    #endregion Fields

    #region Events

    public event Action? OpenDialogsChanged;

    #endregion Events

    #region Properties

    public IReadOnlyList<IDialogHandle> OpenDialogs => [.. _openEntries.Select(e => e.Handle)];

    #endregion Properties

    #region Constructors

    public DialogService(IServiceProvider services, DialogViewRegistry? views = null)
    {
        _services = services;
        _views = views ?? new DialogViewRegistry();
    }

    #endregion Constructors

    #region Methods

    public void RegisterScope(string scopeKey, object? owner, IDialogHostSurface host)
    {
        _scopes.RemoveAll(s => ReferenceEquals(s.Host, host));
        _scopes.Add(new ScopeRegistration(string.IsNullOrWhiteSpace(scopeKey) ? GlobalScopeKey : scopeKey, owner, host));
    }

    public void UnregisterScope(IDialogHostSurface host)
    {
        _scopes.RemoveAll(s => ReferenceEquals(s.Host, host));
        var stale = _openEntries.Where(e => ReferenceEquals(e.Scope.Host, host)).ToList();
        foreach (var entry in stale)
            entry.ForceComplete(DialogOutcome.Dismissed, null);
    }

    public async Task<DialogResult> ShowAsync<TViewModel>(
        object? owner = null,
        string? scope = null,
        Action<TViewModel>? configure = null,
        DialogOptions? options = null)
        where TViewModel : DialogViewModel
    {
        var handle = Open(owner, scope, configure, options);
        var typed = await handle.Result;
        return new DialogResult(typed.Outcome);
    }

    public Task<DialogResult<TResult>> ShowAsync<TViewModel, TResult>(
        object? owner = null,
        string? scope = null,
        Action<TViewModel>? configure = null,
        DialogOptions? options = null)
        where TViewModel : DialogViewModel<TResult>
    {
        var handle = Open<TViewModel, TResult>(owner, scope, configure, options);
        return handle.Result;
    }

    public IDialogHandle<TViewModel, object?> Open<TViewModel>(
        object? owner = null,
        string? scope = null,
        Action<TViewModel>? configure = null,
        DialogOptions? options = null)
        where TViewModel : DialogViewModel =>
        OpenCore<TViewModel, object?>(owner, scope, configure, options);

    public IDialogHandle<TViewModel, TResult> Open<TViewModel, TResult>(
        object? owner = null,
        string? scope = null,
        Action<TViewModel>? configure = null,
        DialogOptions? options = null)
        where TViewModel : DialogViewModel<TResult> =>
        OpenCore<TViewModel, TResult>(owner, scope, configure, options);

    private IDialogHandle<TViewModel, TResult> OpenCore<TViewModel, TResult>(
        object? owner,
        string? scope,
        Action<TViewModel>? configure,
        DialogOptions? options)
        where TViewModel : DialogViewModelBase
    {
        var opts = options ?? DialogOptions.Default;
        var vm = ResolveViewModel<TViewModel>();
        configure?.Invoke(vm);

        var targetScope = ResolveScope(owner, scope);
        if (targetScope is null || IsRejectedByConcurrency(targetScope, opts))
            return DialogHandle<TViewModel, TResult>.Rejected(vm, opts, scope ?? GlobalScopeKey);

        var handle = new DialogHandle<TViewModel, TResult>(this, vm, opts, targetScope.ScopeKey, ++_nextZIndex);
        var entry = new DialogEntry(targetScope, handle, (outcome, value) => handle.Complete(outcome, value));

        vm.CompleteCallback = (outcome, value) => CloseEntry(entry, outcome, value);
        _openEntries.Add(entry);

        object content = _views.TryCreateView(typeof(TViewModel), _services) is { } view
            ? BindView(view, vm)
            : vm;

        targetScope.Host.MountDialog(handle, content);
        BringEntryToFront(entry);
        OpenDialogsChanged?.Invoke();
        return handle;
    }

    private TViewModel ResolveViewModel<TViewModel>() where TViewModel : DialogViewModelBase
    {
        if (_services.GetService(typeof(TViewModel)) is TViewModel resolved)
            return resolved;
        return Activator.CreateInstance<TViewModel>();
    }

    private ScopeRegistration? ResolveScope(object? owner, string? scope)
    {
        if (owner is not null)
        {
            var byOwner = _scopes.LastOrDefault(s => ReferenceEquals(s.Owner, owner));
            if (byOwner is not null)
                return byOwner;
        }

        if (!string.IsNullOrWhiteSpace(scope))
        {
            var byKey = _scopes.LastOrDefault(s => string.Equals(s.ScopeKey, scope, StringComparison.Ordinal));
            if (byKey is not null)
                return byKey;
        }

        return _scopes.LastOrDefault(s => string.Equals(s.ScopeKey, GlobalScopeKey, StringComparison.Ordinal))
            ?? _scopes.LastOrDefault();
    }

    private bool IsRejectedByConcurrency(ScopeRegistration targetScope, DialogOptions requested)
    {
        if (_openEntries.Any(e => e.Handle.Options.Concurrency == DialogConcurrency.RejectGlobally))
            return true;

        if (requested.Concurrency == DialogConcurrency.RejectGlobally && _openEntries.Count > 0)
            return true;

        var openInScope = _openEntries.Where(e => ReferenceEquals(e.Scope.Host, targetScope.Host)).ToList();
        if (openInScope.Any(e => e.Handle.Options.Concurrency == DialogConcurrency.RejectInScope))
            return true;

        if (requested.Concurrency == DialogConcurrency.RejectInScope && openInScope.Count > 0)
            return true;

        return false;
    }

    private void BringHandleToFront(IDialogHandle handle)
    {
        var entry = _openEntries.FirstOrDefault(e => ReferenceEquals(e.Handle, handle));
        if (entry is not null)
            BringEntryToFront(entry);
    }

    private void BringEntryToFront(DialogEntry entry)
    {
        entry.SetZIndex(++_nextZIndex);
        entry.Handle.ViewModel.IsMinimized = false;

        var scopeEntries = _openEntries
            .Where(e => ReferenceEquals(e.Scope.Host, entry.Scope.Host))
            .OrderBy(e => e.Handle.ZIndex)
            .ToList();

        foreach (var sibling in scopeEntries)
            sibling.Handle.ViewModel.IsActive = ReferenceEquals(sibling, entry);

        entry.Scope.Host.SyncStack([.. scopeEntries.Select(e => e.Handle)]);
        OpenDialogsChanged?.Invoke();
    }

    private void SetHandleMinimized(IDialogHandle handle, bool minimized)
    {
        var entry = _openEntries.FirstOrDefault(e => ReferenceEquals(e.Handle, handle));
        if (entry is null)
            return;

        entry.Handle.ViewModel.IsMinimized = minimized;
        if (minimized)
            entry.Handle.ViewModel.IsActive = false;
        else
            BringEntryToFront(entry);

        var scopeEntries = _openEntries
            .Where(e => ReferenceEquals(e.Scope.Host, entry.Scope.Host))
            .OrderBy(e => e.Handle.ZIndex)
            .ToList();
        entry.Scope.Host.SyncStack([.. scopeEntries.Select(e => e.Handle)]);
        OpenDialogsChanged?.Invoke();
    }

    private async Task<bool> TryCloseHandleAsync(IDialogHandle handle, DialogOutcome outcome)
    {
        var entry = _openEntries.FirstOrDefault(e => ReferenceEquals(e.Handle, handle));
        if (entry is null)
            return false;

        if (!await entry.Handle.ViewModel.CanCloseAsync())
            return false;

        CloseEntry(entry, outcome, null);
        return true;
    }

    private void CloseEntry(DialogEntry entry, DialogOutcome outcome, object? value)
    {
        if (!_openEntries.Remove(entry))
            return;

        entry.Handle.ViewModel.IsActive = false;
        entry.Handle.ViewModel.CompleteCallback = null;
        entry.Scope.Host.UnmountDialog(entry.Handle);

        var remaining = _openEntries
            .Where(e => ReferenceEquals(e.Scope.Host, entry.Scope.Host))
            .OrderBy(e => e.Handle.ZIndex)
            .ToList();

        if (remaining.Count > 0)
        {
            var top = remaining[^1];
            foreach (var item in remaining)
                item.Handle.ViewModel.IsActive = ReferenceEquals(item, top) && !item.Handle.ViewModel.IsMinimized;
        }

        entry.Scope.Host.SyncStack([.. remaining.Select(e => e.Handle)]);
        entry.ForceComplete(outcome, value);
        OpenDialogsChanged?.Invoke();
    }

    private static Control BindView(Control view, DialogViewModelBase vm)
    {
        view.DataContext = vm;
        return view;
    }

    #endregion Methods

    #region Types

    private sealed record ScopeRegistration(string ScopeKey, object? Owner, IDialogHostSurface Host);

    private sealed class DialogEntry(ScopeRegistration scope, IDialogHandle handle, Action<DialogOutcome, object?> complete)
    {
        public ScopeRegistration Scope { get; } = scope;
        public IDialogHandle Handle { get; } = handle;

        public void SetZIndex(int zIndex)
        {
            if (Handle is ISettableZIndex settable)
                settable.ZIndex = zIndex;
        }

        public void ForceComplete(DialogOutcome outcome, object? value) => complete(outcome, value);
    }

    private interface ISettableZIndex
    {
        int ZIndex { set; }
    }

    private sealed class DialogHandle<TViewModel, TResult> : IDialogHandle<TViewModel, TResult>, ISettableZIndex
        where TViewModel : DialogViewModelBase
    {
        private readonly DialogService? _service;
        private readonly TaskCompletionSource<DialogResult<TResult>> _tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public TViewModel ViewModel { get; }
        DialogViewModelBase IDialogHandle.ViewModel => ViewModel;
        public DialogOptions Options { get; }
        public string ScopeKey { get; }
        public bool IsOpen { get; private set; }
        public bool IsRejected { get; }
        public int ZIndex { get; set; }
        public Task<DialogResult<TResult>> Result => _tcs.Task;

        public DialogHandle(DialogService service, TViewModel vm, DialogOptions options, string scopeKey, int zIndex)
        {
            _service = service;
            ViewModel = vm;
            Options = options;
            ScopeKey = scopeKey;
            ZIndex = zIndex;
            IsOpen = true;
        }

        private DialogHandle(TViewModel vm, DialogOptions options, string scopeKey)
        {
            ViewModel = vm;
            Options = options;
            ScopeKey = scopeKey;
            IsRejected = true;
            IsOpen = false;
            _tcs.TrySetResult(DialogResult<TResult>.Rejected());
        }

        public static DialogHandle<TViewModel, TResult> Rejected(TViewModel vm, DialogOptions options, string scopeKey) =>
            new(vm, options, scopeKey);

        public void BringToFront() => _service?.BringHandleToFront(this);

        public void SetMinimized(bool minimized) => _service?.SetHandleMinimized(this, minimized);

        public Task<bool> TryCloseAsync(DialogOutcome outcome = DialogOutcome.Dismissed) =>
            _service is null ? Task.FromResult(false) : _service.TryCloseHandleAsync(this, outcome);

        internal void Complete(DialogOutcome outcome, object? value)
        {
            IsOpen = false;
            var typed = value is TResult result ? result : default;
            _tcs.TrySetResult(new DialogResult<TResult>(outcome, typed));
        }
    }

    #endregion Types
}

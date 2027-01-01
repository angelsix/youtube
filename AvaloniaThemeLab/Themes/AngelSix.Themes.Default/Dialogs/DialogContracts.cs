using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AngelSix.Mvvm;
using AngelSix.Themes.Default;

namespace AngelSix.Themes.Default.Dialogs;

/// <summary>Outcome reported when a dialog closes or is refused.</summary>
public enum DialogOutcome
{
    Confirmed,
    Cancelled,
    Dismissed,
    Rejected
}

/// <summary>Backdrop treatment drawn behind a dialog inside its parent host.</summary>
public enum DialogBackdrop
{
    None,
    Dim,
    Blur
}

/// <summary>Policy governing whether another dialog may open while one is already active.</summary>
public enum DialogConcurrency
{
    Stack,
    RejectInScope,
    RejectGlobally
}

/// <summary>Outcome-only result returned by a <see cref="DialogViewModel"/>.</summary>
public sealed record DialogResult(DialogOutcome Outcome)
{
    public bool IsConfirmed => Outcome == DialogOutcome.Confirmed;
    public bool IsCancelled => Outcome == DialogOutcome.Cancelled;
    public bool IsDismissed => Outcome == DialogOutcome.Dismissed;
    public bool IsRejected => Outcome == DialogOutcome.Rejected;

    public static DialogResult Confirmed() => new(DialogOutcome.Confirmed);
    public static DialogResult Cancelled() => new(DialogOutcome.Cancelled);
    public static DialogResult Dismissed() => new(DialogOutcome.Dismissed);
    public static DialogResult Rejected() => new(DialogOutcome.Rejected);
}

/// <summary>Typed result returned by a <see cref="DialogViewModel{TResult}"/>.</summary>
public sealed record DialogResult<TResult>(DialogOutcome Outcome, TResult? Value = default)
{
    public bool IsConfirmed => Outcome == DialogOutcome.Confirmed;
    public bool IsCancelled => Outcome == DialogOutcome.Cancelled;
    public bool IsDismissed => Outcome == DialogOutcome.Dismissed;
    public bool IsRejected => Outcome == DialogOutcome.Rejected;

    public static DialogResult<TResult> Confirmed(TResult value) => new(DialogOutcome.Confirmed, value);
    public static DialogResult<TResult> Cancelled() => new(DialogOutcome.Cancelled);
    public static DialogResult<TResult> Dismissed() => new(DialogOutcome.Dismissed);
    public static DialogResult<TResult> Rejected() => new(DialogOutcome.Rejected);
}

/// <summary>Edge or corner being dragged to resize a <see cref="DialogSurface"/>.</summary>
public enum DialogResizeEdge
{
    Left,
    Right,
    Top,
    Bottom,
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight
}

/// <summary>Behavioral and visual options for opening a dialog or floating window inside a <see cref="DialogHost"/>.</summary>
public sealed record DialogOptions
{
    public static DialogOptions Default { get; } = new();

    public bool Modal { get; init; } = true;
    public bool Draggable { get; init; } = true;
    public bool Resizable { get; init; } = true;
    public bool ShowCloseButton { get; init; } = true;
    public bool ShowMinimizeButton { get; init; }
    public bool ShowMaximizeButton { get; init; }
    public bool DismissOnBackdropClick { get; init; }
    public bool DismissOnEscape { get; init; } = true;
    public DialogBackdrop Backdrop { get; init; } = DialogBackdrop.Dim;
    public DialogConcurrency Concurrency { get; init; } = DialogConcurrency.Stack;
    public object? BackdropContent { get; init; }
    public double? InitialX { get; init; }
    public double? InitialY { get; init; }
    public double? MinWidth { get; init; }
    public double? MinHeight { get; init; }
}

/// <summary>Base ViewModel for any dialog or floating window hosted by <see cref="IDialogService"/>.</summary>
public abstract partial class DialogViewModelBase : ViewModelBase
{
    #region Properties

    internal Action<DialogOutcome, object?>? CompleteCallback { get; set; }

    [Observable]
    public partial string Title { get; set; } = string.Empty;

    [Observable]
    public partial bool IsActive { get; set; }

    [Observable]
    public partial bool IsMinimized { get; set; }

    [Observable]
    public partial string? IconKey { get; set; }

    #endregion Properties

    #region Methods

    /// <summary>Override to guard closing (for example, prompting to save unsaved changes).</summary>
    public virtual Task<bool> CanCloseAsync() => Task.FromResult(true);

    protected void Complete(DialogOutcome outcome, object? value = null) =>
        CompleteCallback?.Invoke(outcome, value);

    #endregion Methods
}

/// <summary>Dialog ViewModel with no typed return payload (returns <see cref="DialogResult"/>).</summary>
public abstract partial class DialogViewModel : DialogViewModelBase
{
    #region Methods

    public void Close() => Complete(DialogOutcome.Confirmed);
    public void Cancel() => Complete(DialogOutcome.Cancelled);
    public void Dismiss() => Complete(DialogOutcome.Dismissed);

    #endregion Methods
}

/// <summary>Dialog ViewModel returning a strongly typed <typeparamref name="TResult"/> payload.</summary>
public abstract partial class DialogViewModel<TResult> : DialogViewModelBase
{
    #region Methods

    public void Close(TResult value) => Complete(DialogOutcome.Confirmed, value);
    public void Cancel() => Complete(DialogOutcome.Cancelled);
    public void Dismiss() => Complete(DialogOutcome.Dismissed);

    #endregion Methods
}

/// <summary>Non-generic live handle to an open dialog or floating window.</summary>
public interface IDialogHandle
{
    DialogViewModelBase ViewModel { get; }
    DialogOptions Options { get; }
    string ScopeKey { get; }
    bool IsOpen { get; }
    bool IsRejected { get; }
    int ZIndex { get; }

    void BringToFront();
    void SetMinimized(bool minimized);
    Task<bool> TryCloseAsync(DialogOutcome outcome = DialogOutcome.Dismissed);
}

/// <summary>Strongly typed live handle to an open dialog or floating window.</summary>
public interface IDialogHandle<out TViewModel, TResult> : IDialogHandle
    where TViewModel : DialogViewModelBase
{
    new TViewModel ViewModel { get; }
    Task<DialogResult<TResult>> Result { get; }
}

/// <summary>Internal contract implemented by <see cref="DialogHost"/> overlay layers to mount and stack dialogs.</summary>
public interface IDialogHostSurface
{
    void MountDialog(IDialogHandle handle, object content);
    void UnmountDialog(IDialogHandle handle);
    void SyncStack(IReadOnlyList<IDialogHandle> orderedHandles);
}

/// <summary>DI-friendly, parent-scoped MVVM dialog and floating-window service.</summary>
public interface IDialogService
{
    IReadOnlyList<IDialogHandle> OpenDialogs { get; }

    event Action? OpenDialogsChanged;

    Task<DialogResult> ShowAsync<TViewModel>(
        object? owner = null,
        string? scope = null,
        Action<TViewModel>? configure = null,
        DialogOptions? options = null)
        where TViewModel : DialogViewModel;

    Task<DialogResult<TResult>> ShowAsync<TViewModel, TResult>(
        object? owner = null,
        string? scope = null,
        Action<TViewModel>? configure = null,
        DialogOptions? options = null)
        where TViewModel : DialogViewModel<TResult>;

    IDialogHandle<TViewModel, object?> Open<TViewModel>(
        object? owner = null,
        string? scope = null,
        Action<TViewModel>? configure = null,
        DialogOptions? options = null)
        where TViewModel : DialogViewModel;

    IDialogHandle<TViewModel, TResult> Open<TViewModel, TResult>(
        object? owner = null,
        string? scope = null,
        Action<TViewModel>? configure = null,
        DialogOptions? options = null)
        where TViewModel : DialogViewModel<TResult>;

    void RegisterScope(string scopeKey, object? owner, IDialogHostSurface host);
    void UnregisterScope(IDialogHostSurface host);
}

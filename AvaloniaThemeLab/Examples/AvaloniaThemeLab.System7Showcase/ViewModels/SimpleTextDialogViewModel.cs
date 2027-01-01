using System;
using System.Threading.Tasks;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.Default.Dialogs;

namespace AvaloniaThemeLab.System7Showcase.ViewModels;

/// <summary>ViewModel for Classic Mac OS SimpleText with unsaved-changes close confirmation via <see cref="IDialogService"/>.</summary>
public sealed partial class SimpleTextDialogViewModel : DialogViewModel
{
    #region Fields

    private readonly IDialogService _dialogs;

    #endregion Fields

    #region Properties

    public bool HasUnsavedChanges => !string.Equals(DocumentText, SavedText, StringComparison.Ordinal);

    #endregion Properties

    #region Observable Properties

    [Observable] public partial string DocumentText { get; set; } = "Welcome to SimpleText on System Software 7.5.5.\n\nEdit this text and click the close box to test CanCloseAsync() with a modal System 7 save prompt.";

    [Observable] public partial string SavedText { get; set; } = "Welcome to SimpleText on System Software 7.5.5.\n\nEdit this text and click the close box to test CanCloseAsync() with a modal System 7 save prompt.";

    [Observable] public partial string StatusLine { get; set; } = "Saved · Edit text to mark dirty";

    #endregion Observable Properties

    #region Commands

    public ICommand SaveCommand => Command(() =>
    {
        SavedText = DocumentText;
        StatusLine = "Document saved.";
    });

    public ICommand RevertCommand => Command(() =>
    {
        DocumentText = SavedText;
        StatusLine = "Reverted to last saved version.";
    });

    #endregion Commands

    #region Constructors

    public SimpleTextDialogViewModel(IDialogService dialogs)
    {
        _dialogs = dialogs;
        Title = "SimpleText — Untitled";
    }

    #endregion Constructors

    #region Methods

    public override async Task<bool> CanCloseAsync()
    {
        if (!HasUnsavedChanges)
            return true;

        var result = await _dialogs.ShowAsync<AlertDialogViewModel, bool>(
            scope: "Desktop",
            configure: alert =>
            {
                alert.Title = string.Empty;
                alert.AlertTitle = "Save changes before closing?";
                alert.Message = "Your SimpleText document has unsaved edits. Save your changes before closing this window?";
                alert.ConfirmText = "Save & Close";
                alert.CancelText = "Keep Editing";
                alert.ShowCancel = true;
            },
            options: new DialogOptions
            {
                Modal = true,
                Draggable = false,
                ShowCloseButton = false,
                DismissOnBackdropClick = false,
                DismissOnEscape = true,
                Backdrop = DialogBackdrop.Dim
            });

        if (result.IsConfirmed && result.Value)
        {
            SavedText = DocumentText;
            StatusLine = "Document saved.";
            return true;
        }

        StatusLine = "Close cancelled — unsaved changes kept.";
        return false;
    }

    #endregion Methods
}

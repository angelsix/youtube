using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.Default.Dialogs;

namespace AvaloniaThemeLab.System7Showcase.ViewModels;

/// <summary>ViewModel for classic System 7 double-bordered modal confirmation alerts.</summary>
public sealed partial class AlertDialogViewModel : DialogViewModel<bool>
{
    #region Observable Properties

    [Observable] public partial string AlertTitle { get; set; } = "Alert";

    [Observable] public partial string Message { get; set; } = string.Empty;

    [Observable] public partial string ConfirmText { get; set; } = "OK";

    [Observable] public partial string CancelText { get; set; } = "Cancel";

    [Observable] public partial bool ShowCancel { get; set; } = true;

    #endregion Observable Properties

    #region Commands

    public ICommand ConfirmCommand => Command(() => Close(true));

    public ICommand CancelCommand => Command(() => Close(false));

    #endregion Commands
}

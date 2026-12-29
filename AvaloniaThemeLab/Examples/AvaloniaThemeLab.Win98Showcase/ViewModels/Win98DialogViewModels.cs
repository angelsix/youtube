using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.Default;
using AngelSix.Themes.Win98;

namespace AvaloniaThemeLab.Win98Showcase.ViewModels;

/// <summary>Result choice returned by a classic Windows 98 modal alert or confirmation dialog.</summary>
public enum AlertChoice
{
    Ok,
    Cancel,
    Yes,
    No
}

/// <summary>Base ViewModel for floating Windows 98 desktop application windows hosted by <see cref="IDialogService"/>.</summary>
public abstract partial class Win98AppDialogViewModel : DialogViewModel
{
    #region Observable Properties

    [Observable]
    public partial string IconKey { get; set; } = nameof(Win98Icons.Win98Computer);

    #endregion Observable Properties
}

/// <summary>Classic Windows 98 modal alert / confirmation dialog ViewModel (OK/Cancel or Yes/No/Cancel).</summary>
public sealed partial class AlertDialogViewModel : DialogViewModel<AlertChoice>
{
    #region Observable Properties

    [Observable]
    public partial string Message { get; set; } = string.Empty;

    [Observable]
    public partial string IconKey { get; set; } = nameof(Win98Icons.Win98AlertWarning);

    [Observable]
    public partial bool ShowYesNo { get; set; }

    [Observable]
    public partial bool ShowCancel { get; set; } = true;

    #endregion Observable Properties

    #region Properties

    public bool ShowOk => !ShowYesNo;

    #endregion Properties

    #region Commands

    public ICommand OkCommand => Command(() => Close(AlertChoice.Ok));

    public ICommand YesCommand => Command(() => Close(AlertChoice.Yes));

    public ICommand NoCommand => Command(() => Close(AlertChoice.No));

    public ICommand CancelCommand => Command(() => Cancel());

    #endregion Commands

    #region Methods

    partial void OnShowYesNoChanged(bool value) => OnPropertyChanged(nameof(ShowOk));

    #endregion Methods
}

/// <summary>Classic Windows 98 modal Run... dialog ViewModel returning the command to launch.</summary>
public sealed partial class RunDialogViewModel : DialogViewModel<string>
{
    #region Properties

    public IReadOnlyList<string> QuickCommands { get; } =
    [
        "winmine",
        "iexplore",
        "notepad",
        "explorer",
        "sysdm.cpl"
    ];

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial string CommandText { get; set; } = "winmine";

    #endregion Observable Properties

    #region Commands

    public ICommand RunCommand => Command(() =>
    {
        if (!string.IsNullOrWhiteSpace(CommandText))
            Close(CommandText.Trim());
    });

    public ICommand CancelCommand => Command(() => Cancel());

    #endregion Commands

    #region Constructors

    public RunDialogViewModel()
    {
        Title = "Run";
    }

    #endregion Constructors
}

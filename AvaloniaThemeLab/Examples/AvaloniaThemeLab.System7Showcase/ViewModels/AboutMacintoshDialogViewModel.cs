using AngelSix.Mvvm;
using AngelSix.Themes.Default.Dialogs;

namespace AvaloniaThemeLab.System7Showcase.ViewModels;

/// <summary>ViewModel for the About This Macintosh system information window.</summary>
public sealed partial class AboutMacintoshDialogViewModel : DialogViewModel
{
    #region Observable Properties

    [Observable] public partial string DetailsText { get; set; } = "System Software 7.5.5  ·  Macintosh Quadra 700";

    [Observable] public partial string TotalMemoryText { get; set; } = "Total Memory: 16,384 K";

    [Observable] public partial string UnusedBlockText { get; set; } = "Largest Unused Block: 9,840 K";

    [Observable] public partial double MemoryUsagePercent { get; set; } = 48;

    [Observable] public partial string StatusMessage { get; set; } = "Ready · System Software 7.5.5";

    #endregion Observable Properties

    #region Constructors

    public AboutMacintoshDialogViewModel()
    {
        Title = "About This Macintosh";
    }

    #endregion Constructors
}

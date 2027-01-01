using System.Collections.Generic;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.Default.Dialogs;

namespace AvaloniaThemeLab.System7Showcase.ViewModels;

/// <summary>ViewModel for Classic Mac Finder folder and document windows (Macintosh HD, System Folder, Read Me).</summary>
public sealed partial class FinderFolderDialogViewModel : DialogViewModel
{
    #region Observable Properties

    [Observable] public partial string DetailsText { get; set; } = "4 items  ·  12.4 MB in disk  ·  27.6 MB available";

    [Observable] public partial string SummaryNote { get; set; } = string.Empty;

    [Observable] public partial IReadOnlyList<string> Items { get; set; } = [];

    [Observable] public partial string? SelectedItem { get; set; }

    #endregion Observable Properties

    #region Commands

    public ICommand CloseWindowCommand => Command(Close);

    #endregion Commands
}

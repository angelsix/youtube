using AngelSix.Mvvm;

namespace AvaloniaThemeLab.Documentation.ViewModels;

/// <summary>Base class for every documentation page view model.</summary>
public abstract partial class PageViewModel : ViewModelBase
{
    #region Properties

    public abstract string PageId { get; }
    public abstract string Eyebrow { get; }
    public abstract string Title { get; }
    public abstract string Summary { get; }

    #endregion Properties
}

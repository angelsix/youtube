using System;

namespace AvaloniaThemeLab.Documentation.Services;

/// <summary>Navigates between top-level documentation pages by route key.</summary>
public interface INavigationService
{
    event Action<string>? Navigated;
    void Navigate(string pageId);
}

public sealed class NavigationService : INavigationService
{
    #region Events

    public event Action<string>? Navigated;

    #endregion Events

    #region Methods

    public void Navigate(string pageId)
    {
        if (!string.IsNullOrWhiteSpace(pageId))
            Navigated?.Invoke(pageId);
    }

    #endregion Methods
}

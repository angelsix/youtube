using System;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;

namespace AvaloniaThemeLab.Documentation.ViewModels;

public sealed partial class ThemeSettingsViewModel(ThemeContext context, PencilTheme pencil, DefaultTheme standard) : ViewModelBase
{
    #region Properties

    public string ThemeToggleLabel => ShowingDefault ? "Use Pencil" : "Use Default";
    public string ActiveThemeName => ShowingDefault ? "Default" : "Pencil";
    public string ScaleLabel => $"{Scale:P0}";

    #endregion Properties

    #region Observable Properties

    [Observable, NotifyPropertyChangedFor(nameof(ThemeToggleLabel)), NotifyPropertyChangedFor(nameof(ActiveThemeName))]
    public partial bool ShowingDefault { get; private set; }

    [Observable, NotifyPropertyChangedFor(nameof(ScaleLabel))]
    public partial double Scale { get; private set; } = 1;

    #endregion Observable Properties

    #region Commands

    public IRelayCommand TogglePaletteCommand => Command(() =>
    {
        var active = (DefaultTheme)context.Active;
        active.IsDark = !active.IsDark;
    });

    public IRelayCommand ToggleThemeCommand => Command(() =>
    {
        DefaultTheme next = ShowingDefault ? pencil : standard;
        next.IsDark = ((DefaultTheme)context.Active).IsDark;
        next.BaseSize = Scale;
        context.Active = next;
        ShowingDefault = !ShowingDefault;
    });

    public IRelayCommand GrowScaleCommand => Command(() => SetScale(Scale + 0.125));
    public IRelayCommand ShrinkScaleCommand => Command(() => SetScale(Scale - 0.125));
    public IRelayCommand ResetScaleCommand => Command(() => SetScale(1));

    #endregion Commands

    #region Methods

    private void SetScale(double value)
    {
        var active = (DefaultTheme)context.Active;
        active.BaseSize = Math.Clamp(value, 0.75, 1.5);
        Scale = active.BaseSize;
    }

    #endregion Methods
}

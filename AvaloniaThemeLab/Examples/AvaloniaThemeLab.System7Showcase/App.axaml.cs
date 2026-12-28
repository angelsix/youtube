using System;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.Themes.System7;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaThemeLab.System7Showcase.ViewModels;
using AvaloniaThemeLab.System7Showcase.Views;
using Microsoft.Extensions.DependencyInjection;

[assembly: UiSnippet(Exclude = true)]

namespace AvaloniaThemeLab.System7Showcase;

public partial class App : Application, IServiceHost
{
    #region Fields

    private ThemeContext? _themeContext;

    #endregion Fields

    #region Properties

    public IServiceProvider Services { get; private set; } = null!;

    #endregion Properties

    #region Methods

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

        var active = ThemeContext.Resolver?.Invoke();
        _themeContext = ReferenceEquals(active?.Active, System7Theme.Current)
            ? active : new ThemeContext(System7Theme.Current);

        Services = new ServiceCollection()
            .AddSingleton(_themeContext)
            .AddSingleton(System7Theme.Current)
            .AddSingleton<MainWindowViewModel>()
            .BuildServiceProvider();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var vm = Services.GetRequiredService<MainWindowViewModel>();
            desktop.MainWindow = new MainWindow { DataContext = vm };
            desktop.Exit += (_, _) =>
            {
                (_themeContext as IDisposable)?.Dispose();
                (Services as IDisposable)?.Dispose();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    #endregion Methods
}

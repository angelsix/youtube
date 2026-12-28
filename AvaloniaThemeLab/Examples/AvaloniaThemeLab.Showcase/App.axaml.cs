using System;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;
using AngelSix.Themes.Prism;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaThemeLab.Showcase.Services;
using AvaloniaThemeLab.Showcase.ViewModels;
using AvaloniaThemeLab.Showcase.Views;
using Microsoft.Extensions.DependencyInjection;

[assembly: UiSnippet(Exclude = true)]

namespace AvaloniaThemeLab.Showcase;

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
        _themeContext = ReferenceEquals(active?.Active, PrismTheme.Current)
            ? active : new ThemeContext(PrismTheme.Current);

        Services = new ServiceCollection()
            .AddSingleton(_themeContext)
            .AddSingleton(PrismTheme.Current)
            .AddSingleton<DefaultTheme>()
            .AddSingleton<PencilTheme>()
            .AddSingleton<BenchDemoDataSource>()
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

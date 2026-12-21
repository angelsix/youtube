using System;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaThemeLab.Documentation.Services;
using AvaloniaThemeLab.Documentation.ViewModels;
using AvaloniaThemeLab.Documentation.Views;
using Microsoft.Extensions.DependencyInjection;

[assembly: UiSnippet(Exclude = true)]

namespace AvaloniaThemeLab.Documentation;

public class App : Application, IServiceHost
{
    #region Properties

    public IServiceProvider Services { get; private set; } = null!;

    #endregion Properties

    #region Methods

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        Services = new ServiceCollection()
            .AddSingleton(ThemeContext.Resolver!())
            .AddSingleton(PencilTheme.Current)
            .AddSingleton<DefaultTheme>()
            .AddSingleton<INavigationService, NavigationService>()
            .AddSingleton<HomeViewModel>()
            .AddSingleton<AccentsViewModel>()
            .AddSingleton<HowItWorksViewModel>()
            .AddSingleton<CompactXamlViewModel>()
            .AddSingleton<SnippetsViewModel>()
            .AddSingleton<ThemeSettingsViewModel>()
            .AddSingleton<ExamplesViewModel>()
            .AddSingleton<KnowledgeViewModel>()
            .AddSingleton<GlossaryViewModel>()
            .AddSingleton<ChangelogViewModel>()
            .AddSingleton<MainViewModel>()
            .BuildServiceProvider();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var model = Services.GetRequiredService<MainViewModel>();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new MainWindow { DataContext = model };
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
            singleView.MainView = new MainView { DataContext = model };

        base.OnFrameworkInitializationCompleted();
    }

    #endregion Methods
}

using System;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaThemeLab.WidgetLibrary.ViewModels;
using AvaloniaThemeLab.WidgetLibrary.Views;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaThemeLab.WidgetLibrary;

public partial class App : Application, IServiceHost
{
    public IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        Services = new ServiceCollection()
            .AddSingleton(ThemeContext.Resolver!())
            .AddSingleton(PencilTheme.Current)
            .AddSingleton<DefaultTheme>()
            .AddSingleton<IntroTimeline>()
            .AddSingleton<MainWindowViewModel>()
            .BuildServiceProvider();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var model = Services.GetRequiredService<MainWindowViewModel>();
            var window = new MainWindow { DataContext = model };
            desktop.MainWindow = window;
            model.Intro.Play(window.RequestAnimationFrame);
        }

        base.OnFrameworkInitializationCompleted();
    }
}

using System;
using System.ComponentModel;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.Themes.CleanJuice;
using AngelSix.Themes.Default;
using AngelSix.Themes.Default.Dialogs;
using AngelSix.Themes.Pencil;
using AngelSix.Themes.Prism;
using AngelSix.Themes.System7;
using AngelSix.Themes.Win98;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaThemeLab.Win98Showcase.ViewModels;
using AvaloniaThemeLab.Win98Showcase.Views;
using Microsoft.Extensions.DependencyInjection;

[assembly: UiSnippet(Exclude = true)]

namespace AvaloniaThemeLab.Win98Showcase;

public partial class App : Application, IServiceHost
{
    #region Fields

    private ThemeContext? _themeContext;

    #endregion Fields

    #region Properties

    public IServiceProvider Services { get; private set; } = null!;

    #endregion Properties

    #region Methods

    public static IServiceCollection ConfigureServices(IServiceCollection services, Win98Theme theme)
    {
        var registry = new DialogViewRegistry()
            .Map<MinesweeperViewModel, MinesweeperView>()
            .Map<InternetExplorerViewModel, InternetExplorerView>()
            .Map<NotepadViewModel, NotepadView>()
            .Map<ExplorerViewModel, ExplorerView>()
            .Map<SystemPropertiesViewModel, SystemPropertiesView>()
            .Map<RunDialogViewModel, RunDialogView>()
            .Map<AlertDialogViewModel, AlertDialogView>();

        return services
            .AddSingleton(theme)
            .AddSingleton<DefaultTheme>()
            .AddSingleton<System7Theme>()
            .AddSingleton<PrismTheme>()
            .AddSingleton<PencilTheme>()
            .AddSingleton<CleanJuiceTheme>()
            .AddSingleton(registry)
            .AddSingleton<IDialogService, DialogService>()
            .AddTransient<MinesweeperViewModel>()
            .AddTransient<InternetExplorerViewModel>()
            .AddTransient<NotepadViewModel>()
            .AddTransient<ExplorerViewModel>()
            .AddTransient<SystemPropertiesViewModel>()
            .AddTransient<RunDialogViewModel>()
            .AddTransient<AlertDialogViewModel>()
            .AddSingleton<MainWindowViewModel>();
    }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

        var active = ThemeContext.Resolver?.Invoke();
        _themeContext = ReferenceEquals(active?.Active, Win98Theme.Current)
            ? active : new ThemeContext(Win98Theme.Current);
        _themeContext.PropertyChanged += OnThemeContextPropertyChanged;

        var services = new ServiceCollection()
            .AddSingleton(_themeContext);
        ConfigureServices(services, Win98Theme.Current);
        Services = services.BuildServiceProvider();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var vm = Services.GetRequiredService<MainWindowViewModel>();
            desktop.MainWindow = new MainWindow { DataContext = vm };
            desktop.Exit += (_, _) =>
            {
                if (_themeContext is not null)
                    _themeContext.PropertyChanged -= OnThemeContextPropertyChanged;
                (_themeContext as IDisposable)?.Dispose();
                (Services as IDisposable)?.Dispose();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void OnThemeContextPropertyChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName != nameof(ThemeContext.Active) || _themeContext?.Active is not ThemeBase nextTheme)
            return;

        Visual? root = ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop ? desktop.MainWindow : null;
        ThemeContext.SwapThemeStyle(Styles, nextTheme, root);
    }

    #endregion Methods
}

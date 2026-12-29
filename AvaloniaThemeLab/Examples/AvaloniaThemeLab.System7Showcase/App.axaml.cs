using System;
using System.ComponentModel;
using AngelSix.Mvvm;
using AngelSix.ThemeEngine;
using AngelSix.Themes.CleanJuice;
using AngelSix.Themes.Default;
using AngelSix.Themes.Pencil;
using AngelSix.Themes.Prism;
using AngelSix.Themes.System7;
using AngelSix.Themes.Win98;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Avalonia.VisualTree;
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
        _themeContext.PropertyChanged += OnThemeContextPropertyChanged;

        var dialogViews = new DialogViewRegistry()
            .Map<AlertDialogViewModel, AlertDialogView>()
            .Map<SimpleTextDialogViewModel, SimpleTextView>()
            .Map<CalculatorDialogViewModel, CalculatorView>()
            .Map<ControlPanelsDialogViewModel, ControlPanelsView>()
            .Map<AboutMacintoshDialogViewModel, AboutMacintoshView>()
            .Map<FinderFolderDialogViewModel, FinderFolderView>();

        Services = new ServiceCollection()
            .AddSingleton(_themeContext)
            .AddSingleton(System7Theme.Current)
            .AddSingleton<DefaultTheme>()
            .AddSingleton<Win98Theme>()
            .AddSingleton<PrismTheme>()
            .AddSingleton<PencilTheme>()
            .AddSingleton<CleanJuiceTheme>()
            .AddSingleton(dialogViews)
            .AddSingleton<IDialogService, DialogService>()
            .AddTransient<AlertDialogViewModel>()
            .AddTransient<SimpleTextDialogViewModel>()
            .AddTransient<CalculatorDialogViewModel>()
            .AddTransient<ControlPanelsDialogViewModel>()
            .AddTransient<AboutMacintoshDialogViewModel>()
            .AddTransient<FinderFolderDialogViewModel>()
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
        SwapThemeStyle(Styles, nextTheme, root);
    }

    /// <summary>Replaces the active <see cref="ThemeBase"/> in <paramref name="styles"/> and refreshes open <see cref="DialogSurface"/> control themes.</summary>
    public static void SwapThemeStyle(Styles styles, ThemeBase nextTheme, Visual? root = null)
    {
        var replaced = false;
        for (var i = 0; i < styles.Count; i++)
        {
            if (styles[i] is ThemeBase existing)
            {
                if (!ReferenceEquals(existing, nextTheme))
                    styles[i] = nextTheme;
                replaced = true;
                break;
            }
        }

        if (!replaced)
            styles.Add(nextTheme);

        if (root is not null)
        {
            ControlTheme? dialogTheme = nextTheme.TryGetResource(typeof(DialogSurface), null, out var res) && res is ControlTheme ct ? ct : null;
            foreach (var surface in root.GetVisualDescendants())
            {
                if (surface is DialogSurface ds)
                    ds.Theme = dialogTheme;
            }
        }
    }

    #endregion Methods
}

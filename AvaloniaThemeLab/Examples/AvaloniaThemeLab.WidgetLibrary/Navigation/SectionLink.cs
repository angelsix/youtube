using System;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.VisualTree;
using AvaloniaThemeLab.WidgetLibrary.Models;
using AvaloniaThemeLab.WidgetLibrary.ViewModels;

namespace AvaloniaThemeLab.WidgetLibrary.Navigation;

public sealed class SectionLink : ICommand
{
    #region Fields

    private readonly string? _destination;

    #endregion Fields

    #region Properties

    public static SectionLink Go { get; } = new(null);
    public static SectionLink Features { get; } = new("Features");
    public static SectionLink Workshop { get; } = new("Workshop");
    public static SectionLink Guide { get; } = new("Guide");
    public static SectionLink Gallery { get; } = new("Gallery");
    public static SectionLink Introduction { get; } = new(null);
    public static SectionLink Example { get; } = new("Workshop");

    #endregion Properties

    #region Events

    public event EventHandler? CanExecuteChanged { add { } remove { } }

    #endregion Events

    #region Constructors

    private SectionLink(string? name) => _destination = name;

    #endregion Constructors

    #region Methods

    public bool CanExecute(object? parameter) => parameter is Control;

    public void Execute(object? parameter)
    {
        if (parameter is not Control source)
            return;
        var window = TopLevel.GetTopLevel(source) as Window;
        if (this == Introduction)
        {
            if (window?.DataContext is MainWindowViewModel host)
                host.Intro.Play(window.RequestAnimationFrame);
            return;
        }

        var section = _destination == null ? source : window?.FindControl<Border>(_destination);
        if (section?.FindAncestorOfType<ScrollViewer>() is not { } page)
            return;

        if (page.DataContext is MainWindowViewModel model)
        {
            model.MenuOpen = false;
            if (this == Example && source.DataContext is Sample sample)
                model.SelectCommand.Execute(sample);
        }
        SectionScroll.For(page).MoveTo(section);
    }

    #endregion Methods
}

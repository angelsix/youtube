using System.Windows.Input;
using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AngelSix.Themes.Win98;

/// <summary>Classic Windows 98 window/dialog chrome with active blue-gradient title bar and caption buttons.</summary>
public partial class Win98WindowFrame : UserControl
{
    #region Properties

    [Styled]
    public partial string Title { get; set; }

    [Styled]
    public partial Geometry? TitleIcon { get; set; }

    [Styled]
    public partial bool IsActive { get; set; }

    [Styled]
    public partial bool ShowMinimize { get; set; }

    [Styled]
    public partial bool ShowMaximize { get; set; }

    [Styled]
    public partial bool ShowClose { get; set; }

    [Styled]
    public partial ICommand? MinimizeCommand { get; set; }

    [Styled]
    public partial ICommand? MaximizeCommand { get; set; }

    [Styled]
    public partial ICommand? CloseCommand { get; set; }

    [Styled]
    public partial object? MenuBar { get; set; }

    [Styled, Content]
    public partial object? Body { get; set; }

    [Styled]
    public partial object? StatusBar { get; set; }

    #endregion Properties

    #region Constructors

    public Win98WindowFrame()
    {
        Title = "Windows 98";
        IsActive = true;
        ShowMinimize = true;
        ShowMaximize = true;
        ShowClose = true;
        InitializeComponent();
    }

    #endregion Constructors
}

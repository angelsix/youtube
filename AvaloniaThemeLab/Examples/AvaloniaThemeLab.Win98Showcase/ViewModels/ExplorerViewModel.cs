using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.Default.Dialogs;
using AngelSix.Themes.Win98;

namespace AvaloniaThemeLab.Win98Showcase.ViewModels;

/// <summary>Classic Windows 98 Explorer with interactive folder tree, file list, toolbar, app launcher, and sunken status bar.</summary>
public sealed partial class ExplorerViewModel : Win98AppDialogViewModel
{
    #region Fields

    private readonly IDialogService _dialogs;
    private readonly Dictionary<string, IReadOnlyList<string>> _folderContents;

    #endregion Fields

    #region Properties

    public IReadOnlyList<string> Folders { get; } =
    [
        @"C:\WINDOWS",
        @"C:\Program Files",
        @"C:\My Documents",
        @"A:\ (3½ Floppy)"
    ];

    public string ObjectCountText => $"{CurrentFiles.Count} object(s)";

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial string SelectedFolder { get; set; } = @"C:\WINDOWS";

    [Observable]
    public partial IReadOnlyList<string> CurrentFiles { get; set; } = [];

    [Observable]
    public partial string SelectedFile { get; set; } = "EXPLORER.EXE";

    #endregion Observable Properties

    #region Commands

    public ICommand UpCommand => Command(() => SelectedFolder = @"C:\WINDOWS");

    public ICommand OpenSelectedFileCommand => Command(OpenSelectedFile);

    public ICommand LaunchNotepadCommand => Command(() =>
        _dialogs.Open<NotepadViewModel>(
            scope: "Desktop",
            options: new DialogOptions { Modal = false, Backdrop = DialogBackdrop.None, DismissOnEscape = false, InitialX = 240, InitialY = 90 }));

    public ICommand LaunchMinesweeperCommand => Command(() =>
        _dialogs.Open<MinesweeperViewModel>(
            scope: "Desktop",
            options: new DialogOptions { Modal = false, Backdrop = DialogBackdrop.None, DismissOnEscape = false, InitialX = 160, InitialY = 60 }));

    public ICommand LaunchInternetExplorerCommand => Command(() =>
        _dialogs.Open<InternetExplorerViewModel>(
            scope: "Desktop",
            options: new DialogOptions { Modal = false, Backdrop = DialogBackdrop.None, DismissOnEscape = false, InitialX = 200, InitialY = 50 }));

    public ICommand LaunchSystemPropertiesCommand => Command(() =>
        _dialogs.Open<SystemPropertiesViewModel>(
            scope: "Desktop",
            options: new DialogOptions { Modal = false, Backdrop = DialogBackdrop.None, DismissOnEscape = false, InitialX = 120, InitialY = 40 }));

    public ICommand CloseExplorerCommand => Command(Close);

    #endregion Commands

    #region Constructors

    public ExplorerViewModel(IDialogService dialogs)
    {
        _dialogs = dialogs;
        IconKey = nameof(Win98Icons.Win98Folder);
        _folderContents = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase)
        {
            [@"C:\WINDOWS"] =
            [
                "AUTOEXEC.BAT",
                "CONFIG.SYS",
                "COMMAND.COM",
                "EXPLORER.EXE",
                "NOTEPAD.EXE",
                "WINMINE.EXE",
                "IEXPLORE.EXE",
                "SYSDM.CPL",
                "SYSTEM.INI",
                "WIN.INI",
                "README.TXT"
            ],
            [@"C:\Program Files"] =
            [
                "Internet Explorer",
                "Accessories",
                "AngelSix ThemeEngine"
            ],
            [@"C:\My Documents"] =
            [
                "README.TXT",
                "NOTES.TXT",
                "WIN98_CHECKLIST.TXT"
            ],
            [@"A:\ (3½ Floppy)"] =
            [
                "BOOTDISK.IMG",
                "INSTALL.EXE"
            ]
        };

        ApplyFolder(SelectedFolder);
    }

    #endregion Constructors

    #region Methods

    public void SelectFolder(string folderPath)
    {
        if (_folderContents.ContainsKey(folderPath))
            SelectedFolder = folderPath;
    }

    public void OpenSelectedFile()
    {
        if (string.IsNullOrWhiteSpace(SelectedFile))
            return;

        var upper = SelectedFile.ToUpperInvariant();
        if (upper.Contains("WINMINE"))
        {
            LaunchMinesweeperCommand.Execute(null);
            return;
        }

        if (upper.Contains("IEXPLORE") || upper.Contains("INTERNET EXPLORER"))
        {
            LaunchInternetExplorerCommand.Execute(null);
            return;
        }

        if (upper.Contains("SYSDM"))
        {
            LaunchSystemPropertiesCommand.Execute(null);
            return;
        }

        _dialogs.Open<NotepadViewModel>(
            scope: "Desktop",
            configure: vm => vm.LoadDocument(
                SelectedFile,
                $"File: {SelectedFolder}\\{SelectedFile}\r\nOpened from Windows 98 Explorer."),
            options: new DialogOptions { Modal = false, Backdrop = DialogBackdrop.None, DismissOnEscape = false, InitialX = 250, InitialY = 100 });
    }

    partial void OnSelectedFolderChanged(string value) => ApplyFolder(value);

    partial void OnCurrentFilesChanged(IReadOnlyList<string> value) => OnPropertyChanged(nameof(ObjectCountText));

    private void ApplyFolder(string folder)
    {
        CurrentFiles = _folderContents.TryGetValue(folder, out var files) ? files : [];
        SelectedFile = CurrentFiles.FirstOrDefault() ?? string.Empty;
        Title = $"Exploring — {folder}";
    }

    #endregion Methods
}

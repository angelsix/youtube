using System;
using System.Threading.Tasks;
using System.Windows.Input;
using AngelSix.Mvvm;
using AngelSix.Themes.Default.Dialogs;
using AngelSix.Themes.Win98;

namespace AvaloniaThemeLab.Win98Showcase.ViewModels;

/// <summary>Classic Windows 98 Notepad with editable text, Word Wrap, live line/char counts, and guarded CanCloseAsync() save prompt via IDialogService.</summary>
public sealed partial class NotepadViewModel : Win98AppDialogViewModel
{
    #region Fields

    private readonly IDialogService _dialogs;
    private string _savedText;

    #endregion Fields

    #region Properties

    public string StatsText
    {
        get
        {
            var content = Text ?? string.Empty;
            var lines = content.Length == 0 ? 1 : content.Split('\n').Length;
            return $"Ln {lines}, Chars {content.Length}";
        }
    }

    public string WordWrapLabel => WordWrap ? "Word Wrap: On" : "Word Wrap: Off";

    public string DirtyLabel => IsDirty ? "Modified" : "Saved";

    #endregion Properties

    #region Observable Properties

    [Observable]
    public partial string DocumentName { get; set; } = "Untitled";

    [Observable]
    public partial string Text { get; set; } = string.Empty;

    [Observable]
    public partial bool WordWrap { get; set; } = true;

    [Observable]
    public partial bool IsDirty { get; set; }

    #endregion Observable Properties

    #region Commands

    public ICommand NewDocumentCommand => Command(() =>
    {
        DocumentName = "Untitled";
        _savedText = string.Empty;
        Text = string.Empty;
        IsDirty = false;
        UpdateTitle();
    });

    public ICommand SaveCommand => Command(SaveDocument);

    public ICommand ExitCommand => AsyncCommand(async () =>
    {
        if (await CanCloseAsync())
            Close();
    });

    public ICommand ToggleWordWrapCommand => Command(() => WordWrap = !WordWrap);

    public ICommand InsertTimeDateCommand => Command(() =>
    {
        var stamp = "9:41 AM 12/29/1998";
        Text = string.IsNullOrEmpty(Text) ? stamp : $"{Text}\n{stamp}";
    });

    public ICommand AboutCommand => AsyncCommand(async () =>
    {
        await _dialogs.ShowAsync<AlertDialogViewModel, AlertChoice>(
            scope: "Desktop",
            configure: vm =>
            {
                vm.Title = "About Notepad";
                vm.IconKey = nameof(Win98Icons.Win98AlertInfo);
                vm.Message = "Windows 98 Notepad\nBuilt on AngelSix.Themes.Win98 and IDialogService.\n\nEdit the text and click X to test the guarded CanCloseAsync() save prompt.";
                vm.ShowYesNo = false;
                vm.ShowCancel = false;
            });
    });

    #endregion Commands

    #region Constructors

    public NotepadViewModel(IDialogService dialogs)
    {
        _dialogs = dialogs;
        IconKey = nameof(Win98Icons.Win98Notepad);
        var initial = "Welcome to Windows 98 Notepad!\r\n\r\nBuilt with AngelSix.Themes.Win98:\r\n- Scoped DI + MVVM IDialogService floating windows\r\n- Guarded CanCloseAsync() save-changes modal dialog\r\n- Classic 0px 3D bevels and live taskbar integration";
        _savedText = initial;
        Text = initial;
        IsDirty = false;
        UpdateTitle();
    }

    #endregion Constructors

    #region Methods

    public void LoadDocument(string name, string content)
    {
        DocumentName = name;
        _savedText = content;
        Text = content;
        IsDirty = false;
        UpdateTitle();
    }

    public void SaveDocument()
    {
        _savedText = Text ?? string.Empty;
        IsDirty = false;
        UpdateTitle();
    }

    public override async Task<bool> CanCloseAsync()
    {
        if (!IsDirty)
            return true;

        var result = await _dialogs.ShowAsync<AlertDialogViewModel, AlertChoice>(
            scope: "Desktop",
            configure: vm =>
            {
                vm.Title = "Notepad";
                vm.IconKey = nameof(Win98Icons.Win98AlertWarning);
                vm.Message = $"The text in the {DocumentName} file has changed.\n\nDo you want to save the changes?";
                vm.ShowYesNo = true;
                vm.ShowCancel = true;
            });

        if (!result.IsConfirmed)
            return false;

        if (result.Value == AlertChoice.Yes)
        {
            SaveDocument();
            return true;
        }

        return result.Value == AlertChoice.No;
    }

    partial void OnTextChanged(string value)
    {
        IsDirty = !string.Equals(value ?? string.Empty, _savedText, StringComparison.Ordinal);
        OnPropertyChanged(nameof(StatsText));
        UpdateTitle();
    }

    partial void OnWordWrapChanged(bool value) => OnPropertyChanged(nameof(WordWrapLabel));

    partial void OnIsDirtyChanged(bool value)
    {
        OnPropertyChanged(nameof(DirtyLabel));
        UpdateTitle();
    }

    partial void OnDocumentNameChanged(string value) => UpdateTitle();

    private void UpdateTitle() =>
        Title = $"{DocumentName}{(IsDirty ? "*" : string.Empty)} - Notepad";

    #endregion Methods
}

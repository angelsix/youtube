using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data.Converters;

namespace AvaloniaThemeLab.Documentation.Controls;

public sealed partial class TourPreview : ContentControl
{
    #region Properties

    [Styled]
    public partial string? PreviewKey { get; set; }

    public static FuncMultiValueConverter<object, bool> IsCurrent { get; } =
        new(values => values.Count == 2 && ReferenceEquals(values[0], values[1]));

    protected override Type StyleKeyOverride => typeof(ContentControl);

    #endregion Properties

    #region Methods

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ShowPreview();
    }

    private void OnPreviewKeyChanged() => ShowPreview();

    private void ShowPreview()
    {
        if (PreviewKey is not { } key || TopLevel.GetTopLevel(this) is null)
            return;

        if (!this.TryFindResource(key, ActualThemeVariant, out var template) || template is not IDataTemplate sample)
            throw new InvalidOperationException($"No compiled lesson template for {key}.");

        ContentTemplate = sample;
    }

    #endregion Methods
}

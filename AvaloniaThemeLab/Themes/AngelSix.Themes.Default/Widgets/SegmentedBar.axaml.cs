using System.Collections;
using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;

namespace AngelSix.Themes.Default;

/// <summary>A reusable horizontally-centered segmented pill selector.</summary>
public partial class SegmentedBar : UserControl
{
    #region Properties

    public static IReadOnlyList<string> PreviewItems { get; } = ["1ms", "10ms", "100ms", "1s"];

    public static readonly StyledProperty<object?> SelectedItemProperty =
        AvaloniaProperty.Register<SegmentedBar, object?>(nameof(SelectedItem), defaultBindingMode: BindingMode.TwoWay);

    [Styled]
    public partial IEnumerable? ItemsSource { get; set; }

    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    #endregion Properties

    #region Constructors

    public SegmentedBar() => InitializeComponent();

    #endregion Constructors
}
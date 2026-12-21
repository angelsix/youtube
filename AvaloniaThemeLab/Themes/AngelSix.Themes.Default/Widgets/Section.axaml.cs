using AngelSix.ThemeEngine;
using Avalonia.Controls;
using Avalonia.Metadata;

namespace AngelSix.Themes.Default;

public enum SectionDivider { None, Top }

public partial class Section : UserControl
{
    #region Properties

    [Content]
    public Avalonia.Collections.AvaloniaList<Control> Children { get; } = new();

    [Styled]
    public partial SectionDivider Divider { get; set; }

    [Styled]
    public partial bool ShowDivider { get; private set; }

    [Styled]
    public partial double Spacing { get; set; }

    #endregion Properties

    #region Constructors

    public Section() => InitializeComponent();

    #endregion Constructors

    #region Methods

    private void OnDividerChanged(SectionDivider previous, SectionDivider current) => ShowDivider = current == SectionDivider.Top;

    #endregion Methods
}

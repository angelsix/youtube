using AngelSix.ThemeEngine;
using AngelSix.Themes.Default;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;

namespace AvaloniaThemeLab.Documentation.ValueConverters;

public sealed partial class PageLayout
{
    #region Fields

    public const double InitialWidth = 1440;
    public const double InitialHeight = 960;
    public const double MinimumWidth = 360;

    #endregion Fields

    #region Properties

    [Attached<UserControl>]
    public static readonly AttachedProperty<double> AvailableWidthProperty;

    public static FuncMultiValueConverter<double, double> Normalize { get; } =
        new(values => values[1] > 0 ? values[0] / values[1] : values[0]);

    public static FuncValueConverter<double, bool> Wide { get; } = new(width => width >= 960);
    public static FuncValueConverter<double, bool> Compact { get; } = new(width => width < 960);
    public static FuncValueConverter<double, bool> ShowWordmark { get; } = new(width => width >= 440);
    public static FuncValueConverter<double, int> GuideColumns { get; } = new(width => width >= 1120 ? 4 : width >= 680 ? 2 : 1);
    public static FuncValueConverter<double, int> SwatchColumns { get; } = new(width => width >= 1020 ? 5 : width >= 620 ? 2 : 1);
    public static FuncValueConverter<double, int> ExampleColumns { get; } = new(width => width >= 1020 ? 3 : width >= 640 ? 2 : 1);
    public static FuncValueConverter<double, int> TwoColumns { get; } = new(width => width >= 840 ? 2 : 1);
    public static FuncValueConverter<double, int> PipelineColumns { get; } = new(width => width >= 960 ? 5 : width >= 540 ? 2 : 1);
    public static FuncValueConverter<double, int> HeroSpan { get; } = new(width => width >= 900 ? 1 : 2);
    public static FuncValueConverter<double, int> HeroArtRow { get; } = new(width => width >= 900 ? 0 : 1);
    public static FuncValueConverter<double, int> HeroArtColumn { get; } = new(width => width >= 900 ? 1 : 0);
    public static FuncValueConverter<double, int> FooterSpan { get; } = new(width => width >= 760 ? 1 : 2);
    public static FuncValueConverter<double, int> FooterActionsRow { get; } = new(width => width >= 760 ? 0 : 1);
    public static FuncValueConverter<double, int> FooterActionsColumn { get; } = new(width => width >= 760 ? 1 : 0);
    public static FuncValueConverter<bool, ButtonRole> ActiveNavRole { get; } = new(active => active ? ButtonRole.Current : ButtonRole.Navigation);

    #endregion Properties
}

using AngelSix.ThemeEngine;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;

namespace AvaloniaThemeLab.WidgetLibrary.ValueConverters;

public sealed partial class PageLayout
{
    #region Fields

    public const double InitialWidth = 1440;
    public const double InitialHeight = 960;
    public const double MinimumWidth = 320;

    #endregion Fields

    #region Properties

    [Attached<Window>]
    public static readonly AttachedProperty<double> AvailableWidthProperty;

    public static FuncMultiValueConverter<double, double> Normalize { get; } =
        new(values => values[0] / values[1]);

    public static FuncValueConverter<double, double?> ChromeScale { get; } =
        new(width => width < MinimumWidth ? 1 : null);

    public static FuncValueConverter<double, int> SettingsRow { get; } = new(width => width < 360 ? 1 : 0);
    public static FuncValueConverter<double, bool> Compact { get; } = new(width => width < 1020);
    public static FuncValueConverter<double, int> ActionRow { get; } = new(width => width >= 1020 ? 0 : 1);
    public static FuncValueConverter<double, int> ActionColumn { get; } = new(width => width >= 1020 ? 2 : 0);
    public static FuncValueConverter<double, int> ActionSpan { get; } = new(width => width >= 1020 ? 1 : 3);
    public static FuncValueConverter<double, bool> Wide { get; } = new(width => width >= 1020);
    public static FuncValueConverter<double, int> Options { get; } = new(width => width >= 540 ? 2 : 1);
    public static FuncValueConverter<double, int> Pairs { get; } = new(width => width >= 820 ? 2 : 1);
    public static FuncValueConverter<double, int> Gallery { get; } = new(width => width >= 1100 ? 3 : width >= 760 ? 2 : 1);
    public static FuncValueConverter<double, int> Quarters { get; } = new(width => width >= 960 ? 4 : width >= 620 ? 2 : 1);
    public static FuncValueConverter<double, int> Facts { get; } = new(width => width >= 960 ? 4 : 2);
    public static FuncValueConverter<double, int> HeroSpan { get; } = new(width => width >= 960 ? 1 : 2);
    public static FuncValueConverter<double, int> ArtColumn { get; } = new(width => width >= 960 ? 1 : 0);
    public static FuncValueConverter<double, int> ArtRow { get; } = new(width => width >= 960 ? 0 : 1);

    #endregion Properties
}

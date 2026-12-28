using System;
using Avalonia;

namespace AvaloniaThemeLab.System7Showcase;

internal sealed class Program
{
    #region Methods

    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();

    #endregion Methods
}

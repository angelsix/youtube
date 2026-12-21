using System;
using Avalonia;
#if BROWSER
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Avalonia.Browser;

[assembly: SupportedOSPlatform("browser")]
#endif

namespace AvaloniaThemeLab.Documentation;

internal sealed class Program
{
    #region Methods

#if BROWSER
    private static Task Main(string[] args) => BuildAvaloniaApp()
        .StartBrowserAppAsync("out");

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>();
#else
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UsePlatformDetect()
        .LogToTrace();
#endif

    #endregion Methods
}

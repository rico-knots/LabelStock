using Avalonia;
using LabelStock.Core.Settings;

namespace LabelStock.Desktop;

sealed class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
	    AppDomain.CurrentDomain.UnhandledException += (_, e) => LogCrash(e.ExceptionObject as Exception);

	    try
	    {
		    throw new Exception("Pee and poo");
		    BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
	    }
	    catch (Exception ex)
	    {
		    LogCrash(ex);
		    throw;
	    }
    }

    private static void LogCrash(Exception? ex)
    {
	    try
	    {
		    File.AppendAllText(AppSettings.CrashLogFile, $"{DateTime.Now:O}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
	    }
	    catch (Exception)
	    { }
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
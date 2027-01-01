namespace LabelStock.Core.Settings;

public sealed class AppSettings
{
	public static string AppDataDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LabelStock");

	public static string SettingsFilePath => Path.Combine(AppDataDirectory, "settings.json");

	public static string CrashLogFile = Path.Combine(AppDataDirectory, "crash.log");

	public string DatabaseFile { get; } = Path.Combine(AppDataDirectory, "labelstock.db");
	public string PasswordFile { get; } = Path.Combine(AppDataDirectory, "admin.hash");


	static AppSettings()
	{
		Directory.CreateDirectory(AppDataDirectory);
	}
}
using Microsoft.UI.Xaml;

namespace ParcelFlow.Maui.WinUI;

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
public partial class App : MauiWinUIApplication
{
	public App()
	{
#if DEBUG
		// WebView2 keeps a persistent profile next to the exe (*.exe.WebView2).
		// Without clearing it, HybridWebView keeps serving yesterday's React after a rebuild.
		ClearStaleHybridWebCaches();
#endif
		this.InitializeComponent();
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

#if DEBUG
	private static void ClearStaleHybridWebCaches()
	{
		try
		{
			var baseDir = AppContext.BaseDirectory;
			foreach (var dir in Directory.EnumerateDirectories(baseDir, "*.WebView2"))
			{
				TryDeleteDirectory(dir);
			}

			TryDeleteDirectory(Path.Combine(baseDir, "AppX"));
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"ParcelFlow: failed to clear HybridWebView caches: {ex.Message}");
		}
	}

	private static void TryDeleteDirectory(string path)
	{
		if (!Directory.Exists(path))
		{
			return;
		}

		try
		{
			Directory.Delete(path, recursive: true);
			System.Diagnostics.Debug.WriteLine($"ParcelFlow: cleared stale cache {path}");
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"ParcelFlow: could not delete {path}: {ex.Message}");
		}
	}
#endif
}

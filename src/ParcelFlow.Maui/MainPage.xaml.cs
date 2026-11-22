namespace ParcelFlow.Maui;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private async void OnHybridWebViewLoaded(object? sender, EventArgs e)
	{
		try
		{
			// Wait for the packaged React bundle to settle before reading the origin.
			await Task.Delay(1500);
			var origin = await RootWebView.EvaluateJavaScriptAsync("window.location.origin");
			origin = origin?.Trim().Trim('"');
			if (string.IsNullOrWhiteSpace(origin))
			{
				return;
			}

			var path = Path.Combine(Path.GetTempPath(), "parcelflow-hwv-origin.txt");
			await File.WriteAllTextAsync(path, origin);
			System.Diagnostics.Debug.WriteLine($"ParcelFlow HybridWebView origin: {origin}");
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Failed to capture HybridWebView origin: {ex}");
		}
	}
}

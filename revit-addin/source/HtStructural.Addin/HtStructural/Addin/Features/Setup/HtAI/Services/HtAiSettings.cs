namespace HtStructural.Addin.Features.Setup.HtAI.Services;

public class HtAiSettings
{
	private static object bMAdcAw1rYCbo2Q0nc2y;

	public string ProviderKey { get; set; } = "openrouter";

	public string ApiKey { get; set; } = string.Empty;

	public string ApiKeyProtected { get; set; } = string.Empty;

	public string ServerUrl { get; set; } = "https://openrouter.ai/api/v1";

	public string ModelName { get; set; } = "google/gemini-2.5-flash";

	public int MaxTokens { get; set; } = 16384;

	public bool SendScreenshot { get; set; } = true;

	public int McpPort { get; set; } = 7777;

	public int ExecutionMode { get; set; }

	public bool ConfirmBeforeWrite { get; set; } = true;

	internal static bool dq6eqfw1Xhuj4Ko1eJ3r()
	{
		return bMAdcAw1rYCbo2Q0nc2y == null;
	}
}

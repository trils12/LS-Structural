using System;
using System.IO;
using System.Text;
using HtStructural.Addin.Features.Setup.HtAI.Services;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public static class HtAiSettingsStorage
{
	private static readonly string yOTL7xSsaVX;

	private static readonly string wQgL7mquOi8;

	internal static object N6RCrnw12AobGXH2sHcS;

	private static bool Mr2L7lVnoYX(string? string_2)
	{
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			if (Uri.TryCreate(string_2.Trim(), UriKind.Absolute, out Uri result))
			{
				if (string.Equals(result.Scheme, "http", StringComparison.OrdinalIgnoreCase) || string.Equals(result.Scheme, "https", StringComparison.OrdinalIgnoreCase))
				{
					string text = result.Host.ToLowerInvariant();
					switch (text)
					{
					case "localhost":
					case "127.0.0.1":
					case "::1":
					case "[::1]":
						return true;
					default:
						if (!text.StartsWith("192.168.", StringComparison.Ordinal) && !text.StartsWith("10.", StringComparison.Ordinal) && !text.EndsWith(".local", StringComparison.Ordinal) && result.Port != 11434 && result.Port != 1234)
						{
							if (text.StartsWith("172.", StringComparison.Ordinal))
							{
								string[] array = text.Split(new char[1] { '.' }, StringSplitOptions.RemoveEmptyEntries);
								if (array.Length >= 2 && int.TryParse(array[1], out var result2) && result2 >= 16 && result2 <= 31)
								{
									return true;
								}
							}
							return false;
						}
						goto case "localhost";
					}
				}
				return true;
			}
			return true;
		}
		return true;
	}

	private static string gLvL7M0COG1(string? serverUrl)
	{
		string text = (serverUrl ?? string.Empty).Trim();
		if (string.IsNullOrEmpty(text))
		{
			return "openrouter";
		}
		if (text.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (text.IndexOf("googleapis.com", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (text.IndexOf("api.openai.com", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (text.IndexOf("api.deepseek.com", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (text.IndexOf("api.meta.ai", StringComparison.OrdinalIgnoreCase) < 0)
						{
							return "custom_cloud";
						}
						return "meta";
					}
					return "deepseek";
				}
				return "openai";
			}
			return "gemini";
		}
		return "openrouter";
	}

	private static string rZ3L79f8xfu(string? providerKey)
	{
		switch ((providerKey ?? string.Empty).Trim().ToLowerInvariant())
		{
		case "openai":
		case "custom_cloud":
			return "gpt-4o";
		case "deepseek":
			return "deepseek-chat";
		case "meta":
			return "muse-spark-1.3";
		case "gemini":
			return "gemini-2.5-flash";
		default:
			return "google/gemini-2.5-flash";
		}
	}

	public static HtAiSettings Load()
	{
		try
		{
			if (File.Exists(wQgL7mquOi8))
			{
				HtAiSettings htAiSettings = JsonConvert.DeserializeObject<HtAiSettings>(File.ReadAllText(wQgL7mquOi8, Encoding.UTF8));
				if (htAiSettings != null)
				{
					if (string.IsNullOrEmpty(htAiSettings.ApiKeyProtected))
					{
						if (!string.IsNullOrEmpty(htAiSettings.ApiKey))
						{
							Save(htAiSettings);
						}
					}
					else
					{
						htAiSettings.ApiKey = ApiKeyProtector.AQdL7PUergn(htAiSettings.ApiKeyProtected) ?? string.Empty;
					}
					if (Mr2L7lVnoYX(htAiSettings.ServerUrl))
					{
						htAiSettings.ServerUrl = "https://openrouter.ai/api/v1";
						htAiSettings.ProviderKey = "openrouter";
						htAiSettings.ModelName = string.Empty;
					}
					else if (string.IsNullOrWhiteSpace(htAiSettings.ProviderKey) || string.Equals(htAiSettings.ProviderKey, "local", StringComparison.OrdinalIgnoreCase))
					{
						htAiSettings.ProviderKey = gLvL7M0COG1(htAiSettings.ServerUrl);
					}
					if (!string.IsNullOrWhiteSpace(htAiSettings.ModelName))
					{
						htAiSettings.ModelName = AiChatClient.zSvL1uOL9kW(htAiSettings.ModelName, htAiSettings.ServerUrl);
					}
					else
					{
						htAiSettings.ModelName = rZ3L79f8xfu(htAiSettings.ProviderKey);
					}
					if (htAiSettings.MaxTokens >= 16384)
					{
						if (htAiSettings.MaxTokens > 65536)
						{
							htAiSettings.MaxTokens = 65536;
						}
					}
					else
					{
						htAiSettings.MaxTokens = 16384;
					}
					return htAiSettings;
				}
			}
		}
		catch
		{
		}
		return new HtAiSettings();
	}

	public static void Save(HtAiSettings settings)
	{
		if (settings == null)
		{
			return;
		}
		try
		{
			if (!Directory.Exists(yOTL7xSsaVX))
			{
				Directory.CreateDirectory(yOTL7xSsaVX);
			}
			string text = (settings.ApiKey ?? string.Empty).Trim();
			int maxTokens = ((settings.MaxTokens < 16384) ? 16384 : Math.Min(65536, settings.MaxTokens));
			string serverUrl = (Mr2L7lVnoYX(settings.ServerUrl) ? "https://openrouter.ai/api/v1" : settings.ServerUrl);
			string providerKey = ((string.IsNullOrWhiteSpace(settings.ProviderKey) || string.Equals(settings.ProviderKey, "local", StringComparison.OrdinalIgnoreCase)) ? gLvL7M0COG1(serverUrl) : settings.ProviderKey);
			string contents = JsonConvert.SerializeObject(new HtAiSettings
			{
				ProviderKey = providerKey,
				ApiKey = string.Empty,
				ApiKeyProtected = (string.IsNullOrEmpty(text) ? string.Empty : (ApiKeyProtector.IwwL7ZRbYxs(text) ?? string.Empty)),
				ServerUrl = serverUrl,
				ModelName = settings.ModelName,
				MaxTokens = maxTokens,
				SendScreenshot = settings.SendScreenshot,
				McpPort = settings.McpPort,
				ExecutionMode = settings.ExecutionMode,
				ConfirmBeforeWrite = settings.ConfirmBeforeWrite
			}, Formatting.Indented);
			File.WriteAllText(wQgL7mquOi8, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	static HtAiSettingsStorage()
	{
		yOTL7xSsaVX = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		wQgL7mquOi8 = Path.Combine(yOTL7xSsaVX, "ai_settings.json");
	}

	internal static bool R5s3F8w1fFmkpiNra92m()
	{
		return N6RCrnw12AobGXH2sHcS == null;
	}
}

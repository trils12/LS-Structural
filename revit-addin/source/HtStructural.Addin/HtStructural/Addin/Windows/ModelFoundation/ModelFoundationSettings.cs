using System;
using System.IO;
using System.Text.Json.Serialization;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Windows.ModelFoundation;

public sealed class ModelFoundationSettings
{
	private static readonly string SettingsDirectory;

	private static readonly string SettingsFilePath;

	internal static object V1jLbDhay2MCesYpVIOA;

	[JsonPropertyName("lastA")]
	public double LastA { get; set; } = 900.0;

	[JsonPropertyName("lastB")]
	public double LastB { get; set; } = 300.0;

	[JsonPropertyName("lastRotation")]
	public double LastRotation { get; set; }

	[JsonPropertyName("lastBlindingOffset")]
	public double LastBlindingOffset { get; set; } = 100.0;

	[JsonPropertyName("lastLayoutId")]
	public int LastLayoutId { get; set; } = 1;

	[JsonPropertyName("lastPileTypeId")]
	public string LastPileTypeId { get; set; } = string.Empty;

	[JsonPropertyName("lastFoundationTypeId")]
	public string LastFoundationTypeId { get; set; } = string.Empty;

	[JsonPropertyName("lastBlindingTypeId")]
	public string LastBlindingTypeId { get; set; } = string.Empty;

	[JsonPropertyName("lastLevelId")]
	public string LastLevelId { get; set; } = string.Empty;

	[JsonPropertyName("lastDiameterParamName")]
	public string LastDiameterParamName { get; set; } = string.Empty;

	[JsonPropertyName("lastPileCountX")]
	public int LastPileCountX { get; set; } = 2;

	[JsonPropertyName("lastPileCountY")]
	public int LastPileCountY { get; set; } = 2;

	[JsonPropertyName("lastOffsetPileToEdgeX")]
	public double LastOffsetPileToEdgeX { get; set; } = 400.0;

	[JsonPropertyName("lastOffsetPileToEdgeY")]
	public double LastOffsetPileToEdgeY { get; set; } = 400.0;

	public static ModelFoundationSettings Load()
	{
		try
		{
			if (File.Exists(SettingsFilePath))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<ModelFoundationSettings>(File.ReadAllText(SettingsFilePath)) ?? new ModelFoundationSettings();
			}
		}
		catch
		{
		}
		return new ModelFoundationSettings();
	}

	public void Save()
	{
		try
		{
			Directory.CreateDirectory(SettingsDirectory);
			string contents = JsonSerializerHelper.McUnYeWLV6q(this);
			File.WriteAllText(SettingsFilePath, contents);
		}
		catch
		{
		}
	}

	static ModelFoundationSettings()
	{
		SettingsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "ModelFoundation");
		SettingsFilePath = Path.Combine(SettingsDirectory, "settings.json");
	}

	internal static bool KWUFeahaS8DjsKaLe3lj()
	{
		return V1jLbDhay2MCesYpVIOA == null;
	}
}

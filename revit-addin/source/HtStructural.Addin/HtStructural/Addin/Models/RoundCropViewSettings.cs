using System;
using System.IO;
using System.Text.Json.Serialization;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Models;

public sealed class RoundCropViewSettings
{
	private static readonly string SettingsDirectory;

	private static readonly string SettingsFilePath;

	internal static object gbOwERht0Shd6Lwhbsb1;

	[JsonPropertyName("cornerTopLeft")]
	public bool CornerTopLeft { get; set; } = true;

	[JsonPropertyName("cornerTopRight")]
	public bool CornerTopRight { get; set; } = true;

	[JsonPropertyName("cornerBottomLeft")]
	public bool CornerBottomLeft { get; set; } = true;

	[JsonPropertyName("cornerBottomRight")]
	public bool CornerBottomRight { get; set; } = true;

	[JsonPropertyName("radiusMillimeters")]
	public double RadiusMillimeters { get; set; } = 500.0;

	[JsonPropertyName("segments")]
	public int Segments { get; set; } = 8;

	[JsonPropertyName("linePatternName")]
	public string LinePatternName { get; set; } = "Dash4";

	[JsonPropertyName("colorHex")]
	public string ColorHex { get; set; } = "#000000";

	[JsonPropertyName("lineWeight")]
	public int LineWeight { get; set; } = 5;

	[JsonPropertyName("executionScope")]
	public string ExecutionScope { get; set; } = "CurrentView";

	public static RoundCropViewSettings Load()
	{
		try
		{
			if (File.Exists(SettingsFilePath))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<RoundCropViewSettings>(File.ReadAllText(SettingsFilePath)) ?? new RoundCropViewSettings();
			}
		}
		catch
		{
		}
		return new RoundCropViewSettings();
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

	static RoundCropViewSettings()
	{
		SettingsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "RoundCropView");
		SettingsFilePath = Path.Combine(SettingsDirectory, "settings.json");
	}

	internal static bool NDb7FBht2fmkDdsPLH6A()
	{
		return gbOwERht0Shd6Lwhbsb1 == null;
	}
}

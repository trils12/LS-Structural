using System;
using System.IO;
using System.Text.Json.Serialization;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Models;

public class DimOffsetSettings
{
	private static readonly string SettingsDirectory;

	private static readonly string SettingsFilePath;

	internal static object DRc02Mh417WLNiGPcmJF;

	[JsonPropertyName("autoTrackOnCreation")]
	public bool AutoTrackOnCreation { get; set; }

	[JsonPropertyName("autoTrackOnModify")]
	public bool AutoTrackOnModify { get; set; }

	[JsonPropertyName("offsetFactor")]
	public double OffsetFactor { get; set; } = 0.6;

	[JsonPropertyName("textWidthFactor")]
	public double TextWidthFactor { get; set; } = 1.0;

	[JsonPropertyName("moveDownInsteadSide")]
	public bool MoveDownInsteadSide { get; set; }

	[JsonPropertyName("offsetDirection")]
	public int OffsetDirection { get; set; } = 1;

	public static DimOffsetSettings Load()
	{
		try
		{
			if (File.Exists(SettingsFilePath))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<DimOffsetSettings>(File.ReadAllText(SettingsFilePath)) ?? new DimOffsetSettings();
			}
		}
		catch
		{
		}
		return new DimOffsetSettings();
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

	static DimOffsetSettings()
	{
		SettingsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Settings");
		SettingsFilePath = Path.Combine(SettingsDirectory, "DimOffsetSettings.json");
	}

	internal static bool akDuqrh476TUJ3KO1Tv1()
	{
		return DRc02Mh417WLNiGPcmJF == null;
	}
}

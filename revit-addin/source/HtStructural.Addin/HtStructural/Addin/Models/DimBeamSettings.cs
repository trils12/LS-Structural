using System;
using System.IO;
using System.Text.Json.Serialization;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Models;

public sealed class DimBeamSettings
{
	private static readonly string SettingsDirectory;

	private static readonly string SettingsFilePath;

	internal static object CvDG5eh4L6d3TnNgG16Y;

	[JsonPropertyName("dimBeam")]
	public bool DimBeam { get; set; }

	[JsonPropertyName("dimBeamCenter")]
	public bool DimBeamCenter { get; set; }

	[JsonPropertyName("dimBeamLeftEdge")]
	public bool DimBeamLeftEdge { get; set; } = true;

	[JsonPropertyName("dimBeamRightEdge")]
	public bool DimBeamRightEdge { get; set; } = true;

	[JsonPropertyName("dimFloor")]
	public bool DimFloor { get; set; }

	[JsonPropertyName("dimFloorOutside")]
	public bool DimFloorOutside { get; set; }

	[JsonPropertyName("dimFloorIntersection")]
	public bool DimFloorIntersection { get; set; }

	[JsonPropertyName("dimOpening")]
	public bool DimOpening { get; set; }

	[JsonPropertyName("dimAxis")]
	public bool DimAxis { get; set; } = true;

	[JsonPropertyName("autoMoveSmallDimText")]
	public bool AutoMoveSmallDimText { get; set; } = true;

	[JsonPropertyName("dimDiagonalBeam")]
	public bool DimDiagonalBeam { get; set; }

	[JsonPropertyName("textOffsetFactor")]
	public double TextOffsetFactor { get; set; } = 0.6;

	[JsonPropertyName("textMoveThreshold")]
	public double TextMoveThreshold { get; set; } = 1.0;

	[JsonPropertyName("autoDeleteZeroDim")]
	public bool AutoDeleteZeroDim { get; set; } = true;

	[JsonPropertyName("selectedDimTypeName")]
	public string SelectedDimTypeName { get; set; } = string.Empty;

	[JsonPropertyName("beammToDim")]
	public double BeammToDim { get; set; } = 500.0;

	[JsonPropertyName("kc2Dim")]
	public double KC2Dim { get; set; } = 500.0;

	public static DimBeamSettings Load()
	{
		try
		{
			if (File.Exists(SettingsFilePath))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<DimBeamSettings>(File.ReadAllText(SettingsFilePath)) ?? new DimBeamSettings();
			}
		}
		catch
		{
		}
		return new DimBeamSettings();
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

	static DimBeamSettings()
	{
		SettingsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "DimBeam");
		SettingsFilePath = Path.Combine(SettingsDirectory, "settings.json");
	}

	internal static bool Igcusuh4C4yZqAaJNhBl()
	{
		return CvDG5eh4L6d3TnNgG16Y == null;
	}
}

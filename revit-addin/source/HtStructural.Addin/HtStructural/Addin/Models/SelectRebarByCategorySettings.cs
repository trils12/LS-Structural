using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Models;

public sealed class SelectRebarByCategorySettings
{
	private static readonly string SettingsDirectory;

	private static readonly string SettingsFilePath;

	internal static object FHHXQ0hd2eqU0tGtyDJg;

	[JsonPropertyName("scopeIndex")]
	public int ScopeIndex { get; set; } = 1;

	[JsonPropertyName("columns")]
	public bool Columns { get; set; } = true;

	[JsonPropertyName("walls")]
	public bool Walls { get; set; }

	[JsonPropertyName("framing")]
	public bool Framing { get; set; }

	[JsonPropertyName("floors")]
	public bool Floors { get; set; }

	[JsonPropertyName("foundations")]
	public bool Foundations { get; set; }

	[JsonPropertyName("generic")]
	public bool Generic { get; set; }

	[JsonPropertyName("hostMarkPattern")]
	public string HostMarkPattern { get; set; } = "";

	[JsonPropertyName("useAdvancedFilter")]
	public bool UseAdvancedFilter { get; set; }

	[JsonPropertyName("selectedDiameters")]
	public List<string> SelectedDiameters { get; set; } = new List<string>();

	[JsonPropertyName("selectedShapes")]
	public List<string> SelectedShapes { get; set; } = new List<string>();

	[JsonPropertyName("partitionPattern")]
	public string PartitionPattern { get; set; } = "";

	[JsonPropertyName("rebarNumberPattern")]
	public string RebarNumberPattern { get; set; } = "";

	[JsonPropertyName("useLengthFilter")]
	public bool UseLengthFilter { get; set; }

	[JsonPropertyName("minLengthMm")]
	public double MinLengthMm { get; set; }

	[JsonPropertyName("maxLengthMm")]
	public double MaxLengthMm { get; set; } = 11700.0;

	[JsonPropertyName("useDisplayAction")]
	public bool UseDisplayAction { get; set; }

	[JsonPropertyName("isolate")]
	public bool Isolate { get; set; }

	[JsonPropertyName("showSolid3D")]
	public bool ShowSolid3D { get; set; }

	[JsonPropertyName("colorOverrideEnabled")]
	public bool ColorOverrideEnabled { get; set; }

	[JsonPropertyName("selectedColorIndex")]
	public int SelectedColorIndex { get; set; }

	[JsonPropertyName("paramName")]
	public string ParamName { get; set; } = "";

	[JsonPropertyName("paramValue")]
	public string ParamValue { get; set; } = "";

	public static SelectRebarByCategorySettings Load()
	{
		try
		{
			if (File.Exists(SettingsFilePath))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<SelectRebarByCategorySettings>(File.ReadAllText(SettingsFilePath)) ?? new SelectRebarByCategorySettings();
			}
		}
		catch
		{
		}
		return new SelectRebarByCategorySettings();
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

	static SelectRebarByCategorySettings()
	{
		SettingsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "SelectRebarByCategory");
		SettingsFilePath = Path.Combine(SettingsDirectory, "settings.json");
	}

	internal static bool pHwcc1hdffAsZwnEVfIu()
	{
		return FHHXQ0hd2eqU0tGtyDJg == null;
	}
}

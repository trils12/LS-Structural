using System;
using System.IO;
using System.Text.Json.Serialization;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Models;

public sealed class SelectStructureSettings
{
	private static readonly string SettingsDirectory;

	private static readonly string SettingsFilePath;

	internal static object WHyfRGhtUk5vI3IEaOlV;

	[JsonPropertyName("columns")]
	public bool Columns { get; set; } = true;

	[JsonPropertyName("framing")]
	public bool Framing { get; set; } = true;

	[JsonPropertyName("floors")]
	public bool Floors { get; set; } = true;

	[JsonPropertyName("foundations")]
	public bool Foundations { get; set; } = true;

	[JsonPropertyName("walls")]
	public bool Walls { get; set; } = true;

	[JsonPropertyName("rebar")]
	public bool Rebar { get; set; } = true;

	[JsonPropertyName("generic")]
	public bool Generic { get; set; } = true;

	[JsonPropertyName("stiffeners")]
	public bool Stiffeners { get; set; } = true;

	[JsonPropertyName("trusses")]
	public bool Trusses { get; set; } = true;

	[JsonPropertyName("connections")]
	public bool Connections { get; set; } = true;

	[JsonPropertyName("beamSystems")]
	public bool BeamSystems { get; set; } = true;

	[JsonPropertyName("parts")]
	public bool Parts { get; set; } = true;

	public static SelectStructureSettings Load()
	{
		try
		{
			if (File.Exists(SettingsFilePath))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<SelectStructureSettings>(File.ReadAllText(SettingsFilePath)) ?? new SelectStructureSettings();
			}
		}
		catch
		{
		}
		return new SelectStructureSettings();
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

	static SelectStructureSettings()
	{
		SettingsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "SelectStructure");
		SettingsFilePath = Path.Combine(SettingsDirectory, "settings.json");
	}

	internal static bool bgYtPHhtLSujjvg6Qkrc()
	{
		return WHyfRGhtUk5vI3IEaOlV == null;
	}
}

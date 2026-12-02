using System;
using System.IO;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Beam.SimpleDamMong;

public class SimpleDamMongSettings
{
	private static readonly string SettingsDirectory;

	private static readonly string SettingsFilePath;

	internal static object O7DMxwQxBWvMEBiVyZcY;

	public int TopBarQty { get; set; } = 3;

	public int BottomBarQty { get; set; } = 3;

	public double StirrupSpacingDense { get; set; } = 100.0;

	public double StirrupSpacingSparse { get; set; } = 200.0;

	public string SelectedStirrupMethod { get; set; } = "Chia zone L/4";

	public bool UseSideBars { get; set; } = true;

	public int SideBarLayers { get; set; } = 1;

	public double CrossTieSpacing { get; set; } = 300.0;

	public double CoverMm { get; set; } = 50.0;

	public bool UseTopHooks { get; set; } = true;

	public bool UseBottomHooks { get; set; }

	public double TopHookLengthMm { get; set; } = 250.0;

	public double BottomHookLengthMm { get; set; } = 250.0;

	public string SelectedTopHookMethod { get; set; } = "Đến mép thép dưới";

	public string SelectedTopBarTypeName { get; set; } = "";

	public string SelectedBottomBarTypeName { get; set; } = "";

	public string SelectedStirrupBarTypeName { get; set; } = "";

	public string SelectedSideBarTypeName { get; set; } = "";

	public string SelectedCrossTieBarTypeName { get; set; } = "";

	public string SelectedMainHookTypeName { get; set; } = "";

	public string SelectedStirrupHookTypeName { get; set; } = "";

	public static SimpleDamMongSettings Load()
	{
		try
		{
			if (File.Exists(SettingsFilePath))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<SimpleDamMongSettings>(File.ReadAllText(SettingsFilePath)) ?? new SimpleDamMongSettings();
			}
		}
		catch
		{
		}
		return new SimpleDamMongSettings();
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

	static SimpleDamMongSettings()
	{
		SettingsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "SimpleDamMong");
		SettingsFilePath = Path.Combine(SettingsDirectory, "settings.json");
	}

	internal static bool a0Z5tXQxG4dyne2U0Ti8()
	{
		return O7DMxwQxBWvMEBiVyZcY == null;
	}
}

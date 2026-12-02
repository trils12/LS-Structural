using System;
using System.IO;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Models;

public class DimSectionSettings
{
	private static object hDM3uvh423YQJK4KSWSS;

	public string OffsetX { get; set; } = "500";

	public string OffsetY { get; set; } = "500";

	public bool IsTopChecked { get; set; }

	public bool IsBottomChecked { get; set; } = true;

	public bool IsLeftChecked { get; set; } = true;

	public bool IsRightChecked { get; set; }

	public string SelectedDimTypeName { get; set; }

	private static string GetSettingsPath()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Settings");
		Directory.CreateDirectory(text);
		return Path.Combine(text, "DimSectionSettings.json");
	}

	public static DimSectionSettings Load()
	{
		try
		{
			string settingsPath = GetSettingsPath();
			if (File.Exists(settingsPath))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<DimSectionSettings>(File.ReadAllText(settingsPath)) ?? new DimSectionSettings();
			}
		}
		catch
		{
		}
		return new DimSectionSettings();
	}

	public void Save()
	{
		try
		{
			string settingsPath = GetSettingsPath();
			string contents = JsonSerializerHelper.McUnYeWLV6q(this);
			File.WriteAllText(settingsPath, contents);
		}
		catch
		{
		}
	}

	internal static bool USCh2Ih4fPDBxlr06hEY()
	{
		return hDM3uvh423YQJK4KSWSS == null;
	}
}

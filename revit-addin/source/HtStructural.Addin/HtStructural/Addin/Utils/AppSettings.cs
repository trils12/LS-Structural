using System;
using System.IO;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Utils;

public class AppSettings
{
	private static readonly string SettingsFolder;

	private static readonly string SettingsFile;

	private static object yKNsO5wVHEK0xF0mmFGw;

	public double ShaftTopOffset { get; set; }

	public double ShaftBottomOffset { get; set; }

	public string ShaftSymbolicLine { get; set; } = "";

	public bool ShaftDrawDiagonal { get; set; } = true;

	public bool ShaftUseDetailLine { get; set; } = true;

	public bool ShaftIsFamilyMode { get; set; }

	public bool ShaftAutoGroup { get; set; } = true;

	public double ShaftCutDepth { get; set; } = 500.0;

	public string ShaftFamilyName { get; set; } = "";

	public static AppSettings Load()
	{
		try
		{
			if (File.Exists(SettingsFile))
			{
				AppSettings appSettings = JsonSerializerHelper.cGBnYC0I6N9<AppSettings>(File.ReadAllText(SettingsFile));
				if (appSettings != null)
				{
					return appSettings;
				}
			}
		}
		catch (Exception)
		{
		}
		return new AppSettings();
	}

	public void Save()
	{
		try
		{
			if (!Directory.Exists(SettingsFolder))
			{
				Directory.CreateDirectory(SettingsFolder);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(this);
			File.WriteAllText(SettingsFile, contents);
		}
		catch (Exception)
		{
		}
	}

	static AppSettings()
	{
		SettingsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		SettingsFile = Path.Combine(SettingsFolder, "settings.json");
	}

	internal static bool IajHhXwVUMbUXUSpoLjA()
	{
		return yKNsO5wVHEK0xF0mmFGw == null;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Models;

public class TagMultiRebarSettings
{
	private static readonly string SettingsDirectory;

	private static readonly string SettingsFilePath;

	private static readonly string SlabConfigDirectory;

	internal static object Qv84JvhdydR8kZ8NESJP;

	public string SelectedTypeName { get; set; } = "";

	public double OffsetFromBar { get; set; } = 200.0;

	public double PositionAlongBar { get; set; } = 50.0;

	public double TagShiftFromDim { get; set; }

	public string SelectedDimTypeName { get; set; } = "";

	public bool PlaceBDSide1 { get; set; } = true;

	public bool PlaceBDMiddle { get; set; } = true;

	public bool PlaceBDSide2 { get; set; } = true;

	public double BDOffset { get; set; } = 350.0;

	public bool PlaceDimSide1 { get; set; } = true;

	public bool PlaceDimSide2 { get; set; } = true;

	public bool IsAutoDimension { get; set; }

	public string SlabBottomFamilyName { get; set; } = "HT_ThepSan_LopDuoi";

	public string SlabTopFamilyName { get; set; } = "HT_ThepSan_LopTren";

	public string SlabHatFamilyName { get; set; } = "HT_ThepSan_LopTren";

	public string SlabRebarTagTypeName { get; set; } = "";

	public double Slab2DOffsetX { get; set; }

	public double Slab2DOffsetY { get; set; }

	public double TagOffsetX { get; set; }

	public double TagOffsetY { get; set; }

	public double DimOffsetFromCenter { get; set; }

	public bool IsSlab2LayerMode { get; set; }

	public string Slab2LayerFamilyName { get; set; } = "HT_ThepSan_2Lop";

	public double DefaultHookLength { get; set; } = 100.0;

	public double DefaultYDistance { get; set; } = 100.0;

	public bool IsAutoTag { get; set; } = true;

	public double MinTagOffsetBuffer { get; set; } = 100.0;

	public string LastSlabConfigName { get; set; } = "Default";

	public static TagMultiRebarSettings Load()
	{
		try
		{
			if (File.Exists(SettingsFilePath))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<TagMultiRebarSettings>(File.ReadAllText(SettingsFilePath)) ?? new TagMultiRebarSettings();
			}
		}
		catch
		{
		}
		return new TagMultiRebarSettings();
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

	public static TagMultiRebarSettings LoadSlabConfig(string configName)
	{
		try
		{
			if (string.IsNullOrEmpty(configName))
			{
				configName = "Default";
			}
			string slabConfigPath = GetSlabConfigPath(configName);
			if (!string.IsNullOrEmpty(slabConfigPath) && File.Exists(slabConfigPath))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<TagMultiRebarSettings>(File.ReadAllText(slabConfigPath)) ?? new TagMultiRebarSettings();
			}
		}
		catch
		{
		}
		return new TagMultiRebarSettings();
	}

	public void SaveSlabConfig(string configName)
	{
		try
		{
			if (string.IsNullOrEmpty(configName))
			{
				configName = "Default";
			}
			if (!string.IsNullOrEmpty(SlabConfigDirectory))
			{
				Directory.CreateDirectory(SlabConfigDirectory);
				string slabConfigPath = GetSlabConfigPath(configName);
				if (!string.IsNullOrEmpty(slabConfigPath))
				{
					string contents = JsonSerializerHelper.McUnYeWLV6q(this);
					File.WriteAllText(slabConfigPath, contents);
				}
			}
		}
		catch
		{
		}
	}

	public static bool DeleteSlabConfig(string configName)
	{
		try
		{
			if (string.IsNullOrEmpty(configName) || configName == "Default")
			{
				return false;
			}
			string slabConfigPath = GetSlabConfigPath(configName);
			if (File.Exists(slabConfigPath))
			{
				File.Delete(slabConfigPath);
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static List<string> GetAllSlabConfigNames()
	{
		List<string> list = new List<string>();
		try
		{
			if (!string.IsNullOrEmpty(SlabConfigDirectory) && Directory.Exists(SlabConfigDirectory))
			{
				string[] files = Directory.GetFiles(SlabConfigDirectory, "*.json");
				if (files != null)
				{
					string[] array = files;
					foreach (string path in array)
					{
						list.Add(Path.GetFileNameWithoutExtension(path));
					}
				}
			}
		}
		catch (Exception)
		{
		}
		if (!list.Contains("Default"))
		{
			list.Insert(0, "Default");
		}
		return list;
	}

	private static string GetSlabConfigPath(string configName)
	{
		if (!string.IsNullOrEmpty(SlabConfigDirectory))
		{
			if (string.IsNullOrEmpty(configName))
			{
				configName = "Default";
			}
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char oldChar in invalidFileNameChars)
			{
				configName = configName.Replace(oldChar, '_');
			}
			return Path.Combine(SlabConfigDirectory, configName + ".json");
		}
		return null;
	}

	static TagMultiRebarSettings()
	{
		SettingsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Settings");
		SettingsFilePath = Path.Combine(SettingsDirectory, "TagMultiRebarSettings.json");
		SlabConfigDirectory = Path.Combine(SettingsDirectory, "TagMultiRebar");
	}

	internal static bool WHsAPVhdS3hRJNOyDScU()
	{
		return Qv84JvhdydR8kZ8NESJP == null;
	}
}

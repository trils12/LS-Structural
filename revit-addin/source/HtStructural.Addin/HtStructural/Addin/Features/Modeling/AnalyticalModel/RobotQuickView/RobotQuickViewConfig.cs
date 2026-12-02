using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RobotQuickView;

public class RobotQuickViewConfig
{
	internal static object iK5Lk361Qtyd52BUMTNc;

	public string Name { get; set; } = "Default";

	public bool ShowBarNumbers { get; set; }

	public bool ShowNodeNumbers { get; set; }

	public bool ShowPanelNumbers { get; set; }

	public bool ShowBarNames { get; set; }

	public bool ShowSectionName { get; set; } = true;

	public bool ShowSectionShape { get; set; }

	public bool ShowSectionColors { get; set; }

	public bool ShowSectionMaterial { get; set; }

	public bool ShowSupports { get; set; } = true;

	public bool ShowLoadSymbols { get; set; }

	public bool ShowLoadValues { get; set; }

	public bool ShowFiniteElements { get; set; }

	public bool ShowPanelInterior { get; set; } = true;

	public bool ShowPanelThicknessLabel { get; set; }

	public bool ShowPanelThickness3D { get; set; }

	public bool ShowPanelLocalAxes { get; set; }

	public bool ShowPanelContours { get; set; } = true;

	public bool ShowCharacteristicPoints { get; set; }

	public bool ShowContourComponents { get; set; }

	public bool ShowCladdingInterior { get; set; }

	public string ForceUnit { get; set; } = "kN";

	public int SymbolSize { get; set; } = 30;

	public int ScaleStep { get; set; } = 10;

	public double DiagramScaleFor1Cm { get; set; } = 30.0;

	public static string GetConfigDirectory()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Config", "RobotQuickView");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	private static string GetConfigPath(string name)
	{
		string text = ((!string.IsNullOrWhiteSpace(name)) ? name.Trim() : "Default");
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		return Path.Combine(GetConfigDirectory(), text + ".json");
	}

	public static List<string> GetSavedConfigNames()
	{
		try
		{
			return (from f in Directory.GetFiles(GetConfigDirectory(), "*.json")
				select Path.GetFileNameWithoutExtension(f) into n
				orderby n
				select n).ToList();
		}
		catch
		{
			return new List<string>();
		}
	}

	public static RobotQuickViewConfig LoadNamed(string name)
	{
		try
		{
			string configPath = GetConfigPath(name);
			if (File.Exists(configPath))
			{
				RobotQuickViewConfig robotQuickViewConfig = JsonConvert.DeserializeObject<RobotQuickViewConfig>(File.ReadAllText(configPath, Encoding.UTF8));
				if (robotQuickViewConfig != null)
				{
					robotQuickViewConfig.Name = name;
					return robotQuickViewConfig;
				}
			}
		}
		catch
		{
		}
		return new RobotQuickViewConfig
		{
			Name = name
		};
	}

	public void SaveNamed(string name)
	{
		try
		{
			string name2 = (Name = (string.IsNullOrWhiteSpace(name) ? "Default" : name.Trim()));
			string configPath = GetConfigPath(name2);
			string contents = JsonConvert.SerializeObject(this, Formatting.Indented);
			File.WriteAllText(configPath, contents, Encoding.UTF8);
		}
		catch
		{
		}
	}

	public static void DeleteNamed(string name)
	{
		try
		{
			string configPath = GetConfigPath(name);
			if (File.Exists(configPath))
			{
				File.Delete(configPath);
			}
		}
		catch
		{
		}
	}

	internal static bool g9WMPQ616iWUg77eWTAZ()
	{
		return iK5Lk361Qtyd52BUMTNc == null;
	}
}

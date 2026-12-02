using System;
using System.IO;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadLinkRevit;

public class CadLinkConfig
{
	private static object TfscI5rn4HIS00y4OOtl;

	public string ExportDirectory { get; set; } = string.Empty;

	public string FilePrefix { get; set; } = "CAD_";

	public double[] RevitBasePoint { get; set; } = new double[3];

	public bool IsFlattenBlocksEnabled { get; set; }

	public bool IsCleanGarbageEnabled { get; set; } = true;

	public bool IsHalftoneEnabled { get; set; } = true;

	private static string GetGlobalConfigPath()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "CadLink");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "cadlink_settings.json");
	}

	public static CadLinkConfig Load(string preferredDir = null)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(preferredDir) && Directory.Exists(preferredDir))
			{
				string path = Path.Combine(preferredDir, "cad_link_config.json");
				if (File.Exists(path))
				{
					CadLinkConfig cadLinkConfig = JsonConvert.DeserializeObject<CadLinkConfig>(File.ReadAllText(path));
					if (cadLinkConfig != null)
					{
						return cadLinkConfig;
					}
				}
			}
			string globalConfigPath = GetGlobalConfigPath();
			if (File.Exists(globalConfigPath))
			{
				CadLinkConfig cadLinkConfig2 = JsonConvert.DeserializeObject<CadLinkConfig>(File.ReadAllText(globalConfigPath));
				if (cadLinkConfig2 != null)
				{
					return cadLinkConfig2;
				}
			}
		}
		catch
		{
		}
		return new CadLinkConfig();
	}

	public void Save()
	{
		try
		{
			string contents = JsonConvert.SerializeObject(this, Formatting.Indented);
			File.WriteAllText(GetGlobalConfigPath(), contents);
			if (!string.IsNullOrWhiteSpace(ExportDirectory) && Directory.Exists(ExportDirectory))
			{
				File.WriteAllText(Path.Combine(ExportDirectory, "cad_link_config.json"), contents);
			}
		}
		catch
		{
		}
	}

	internal static bool aDk4sornorPu0BMJMdrt()
	{
		return TfscI5rn4HIS00y4OOtl == null;
	}
}

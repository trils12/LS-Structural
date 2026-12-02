using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Rebar.Utility;

public static class BeamStirrupDataStorage
{
	private static string QwynGkiC8N9;

	private static Dictionary<string, BeamStirrupSetting> QWSnGAYMmCR;

	internal static object NXDTAphATWghZN3Bbhg8;

	public static void Load()
	{
		try
		{
			if (File.Exists(QwynGkiC8N9))
			{
				QWSnGAYMmCR = JsonConvert.DeserializeObject<Dictionary<string, BeamStirrupSetting>>(File.ReadAllText(QwynGkiC8N9)) ?? new Dictionary<string, BeamStirrupSetting>();
			}
		}
		catch
		{
			QWSnGAYMmCR = new Dictionary<string, BeamStirrupSetting>();
		}
	}

	public static void Save(object mark, object setting)
	{
		try
		{
			Load();
			if (!QWSnGAYMmCR.ContainsKey((string)mark))
			{
				QWSnGAYMmCR.Add((string)mark, (BeamStirrupSetting)setting);
			}
			else
			{
				QWSnGAYMmCR[(string)mark] = (BeamStirrupSetting)setting;
			}
			string directoryName = Path.GetDirectoryName(QwynGkiC8N9);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(QWSnGAYMmCR, Formatting.Indented);
			File.WriteAllText(QwynGkiC8N9, contents);
		}
		catch
		{
		}
	}

	public static BeamStirrupSetting Get(object mark)
	{
		Load();
		if (!QWSnGAYMmCR.ContainsKey((string)mark))
		{
			return null;
		}
		return QWSnGAYMmCR[(string)mark];
	}

	static BeamStirrupDataStorage()
	{
		QwynGkiC8N9 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "BeamStirrupData.json");
		QWSnGAYMmCR = new Dictionary<string, BeamStirrupSetting>();
	}

	internal static bool donDEohA3XePoaE8J10i()
	{
		return NXDTAphATWghZN3Bbhg8 == null;
	}
}

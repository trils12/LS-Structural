using System;
using System.IO;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Numbering.ToaDoCoc;

public class PileCoordinateSettings
{
	internal static object FZusZpwvmEJjQad6ERix;

	public string CoordinateOrigin { get; set; } = "ProjectBasePoint";

	public string DisplayUnit { get; set; } = "mm";

	public int DecimalPlaces { get; set; }

	public bool AutoUpdate { get; set; }

	private static string GetPath()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "PileCoordinateSettings.json");
	}

	public static void Save(object settings)
	{
		try
		{
			string contents = JsonConvert.SerializeObject(settings, Formatting.Indented);
			File.WriteAllText(GetPath(), contents);
		}
		catch
		{
		}
	}

	public static PileCoordinateSettings Load()
	{
		try
		{
			string path = GetPath();
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<PileCoordinateSettings>(File.ReadAllText(path)) ?? new PileCoordinateSettings();
			}
		}
		catch
		{
		}
		return new PileCoordinateSettings();
	}

	internal static bool dta5TtwvjMfGaDCLCM3Y()
	{
		return FZusZpwvmEJjQad6ERix == null;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace HtStructural.Addin.Models;

internal class ColumnWallStirrupSettings
{
	internal static object H03nRDhFfUtEfuJ7wL02;

	public bool IsUniformMode { get; set; }

	public double SpacingSupport { get; set; } = 100.0;

	public double SpacingCenter { get; set; } = 200.0;

	public double SpacingUniform { get; set; } = 150.0;

	public double ZoneDivisor { get; set; } = 4.0;

	public double SupportRounding { get; set; } = 50.0;

	public Dictionary<string, ColumnWallSpacingData> GroupSettings { get; set; } = new Dictionary<string, ColumnWallSpacingData>();

	private static string GetPath(string key)
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "StirrupSettings");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "CW_" + key + ".json");
	}

	public static ColumnWallStirrupSettings Get(string key)
	{
		try
		{
			string path = GetPath(key);
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<ColumnWallStirrupSettings>(File.ReadAllText(path));
			}
		}
		catch
		{
		}
		return null;
	}

	public static void Save(string key, object settings)
	{
		try
		{
			string path = GetPath(key);
			string contents = JsonConvert.SerializeObject(settings, Formatting.Indented);
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	internal static bool MJTV3shFInZg1PGpDNqP()
	{
		return H03nRDhFfUtEfuJ7wL02 == null;
	}
}

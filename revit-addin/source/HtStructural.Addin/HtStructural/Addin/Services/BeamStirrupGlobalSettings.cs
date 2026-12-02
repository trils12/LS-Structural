using System;
using System.IO;
using Newtonsoft.Json;

namespace HtStructural.Addin.Services;

internal class BeamStirrupGlobalSettings
{
	internal static object Beguv9wH5yPdxIRKGDyW;

	public string SelectedBarType { get; set; }

	public string SelectedOuterHook { get; set; }

	public string SelectedInnerHook { get; set; }

	public string SelectedRebarShape { get; set; }

	public double ZoneDivisor { get; set; }

	public double SupportRounding { get; set; }

	public double EndOffset { get; set; }

	public double Cover { get; set; }

	public bool IsInnerLegsUniform { get; set; }

	public double InnerLegsSpacing { get; set; }

	private static string GetPath()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "BeamStirrupSettings.json");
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

	public static BeamStirrupGlobalSettings Load()
	{
		try
		{
			string path = GetPath();
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<BeamStirrupGlobalSettings>(File.ReadAllText(path));
			}
		}
		catch
		{
		}
		return null;
	}

	internal static bool evZRwcwHu1IUIdnxyiWR()
	{
		return Beguv9wH5yPdxIRKGDyW == null;
	}
}

using System;
using System.IO;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Numbering.RanhDat;

public class RanhDatSettings
{
	private static object LwP2n6wbkiIlj7ujYyyn;

	public string DrawType { get; set; } = "ModelLine";

	public string CoordinateOrigin { get; set; } = "ProjectBasePoint";

	public string InputUnit { get; set; } = "m";

	public bool DrawPoints { get; set; } = true;

	public bool DrawAbsoluteCoordinate { get; set; }

	public double PointRadius { get; set; } = 500.0;

	public double TextHeight { get; set; } = 2.5;

	public string SelectedFloorType { get; set; } = "";

	public string SelectedLevel { get; set; } = "";

	private static string GetPath()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "RanhDatSettings.json");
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

	public static RanhDatSettings Load()
	{
		try
		{
			string path = GetPath();
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<RanhDatSettings>(File.ReadAllText(path)) ?? new RanhDatSettings();
			}
		}
		catch
		{
		}
		return new RanhDatSettings();
	}

	internal static bool uwMAEJwbA3dioal1kiMW()
	{
		return LwP2n6wbkiIlj7ujYyyn == null;
	}
}

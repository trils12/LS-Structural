using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using HtStructural.Addin.Windows;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.ViewSheet.View.FloorFilterLegend;

public static class FloorFilterLegendConfigStorage
{
	private static readonly string ECaEH6e8Qs;

	private static readonly string nEWEUoBM8p;

	private static readonly string dt0ELhuvK6;

	private static readonly string AbUECev7up;

	internal static object VHQWO7hqbmPyqipR6Eph;

	public static string vJuKFCVo03()
	{
		if (!Directory.Exists(nEWEUoBM8p))
		{
			Directory.CreateDirectory(nEWEUoBM8p);
		}
		return nEWEUoBM8p;
	}

	public static List<string> wRaKYOq6aA()
	{
		List<string> list = new List<string>();
		try
		{
			string path = vJuKFCVo03();
			if (Directory.Exists(path))
			{
				string[] files = Directory.GetFiles(path, "*.json");
				for (int i = 0; i < files.Length; i++)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[i]);
					if (!string.IsNullOrWhiteSpace(fileNameWithoutExtension))
					{
						list.Add(fileNameWithoutExtension);
					}
				}
			}
		}
		catch
		{
		}
		if (list.Contains("Default", StringComparer.OrdinalIgnoreCase))
		{
			list.RemoveAll((string x) => string.Equals(x, "Default", StringComparison.OrdinalIgnoreCase));
			list.Insert(0, "Default");
		}
		else
		{
			list.Insert(0, "Default");
		}
		return list;
	}

	public static FloorFilterLegendConfig eqfKdHTMFS(string string_4)
	{
		if (string.IsNullOrWhiteSpace(string_4))
		{
			string_4 = "Default";
		}
		try
		{
			string path = Path.Combine(vJuKFCVo03(), string_4 + ".json");
			if (File.Exists(path))
			{
				FloorFilterLegendConfig floorFilterLegendConfig = JsonConvert.DeserializeObject<FloorFilterLegendConfig>(File.ReadAllText(path, Encoding.UTF8));
				if (floorFilterLegendConfig != null)
				{
					floorFilterLegendConfig.Name = string_4;
					return floorFilterLegendConfig;
				}
			}
		}
		catch
		{
		}
		return new FloorFilterLegendConfig
		{
			Name = string_4
		};
	}

	public static bool goWKpYRyhg(FloorFilterLegendConfig floorFilterLegendConfig_0)
	{
		if (floorFilterLegendConfig_0 == null || string.IsNullOrWhiteSpace(floorFilterLegendConfig_0.Name))
		{
			return false;
		}
		try
		{
			string path = Path.Combine(vJuKFCVo03(), floorFilterLegendConfig_0.Name + ".json");
			string contents = JsonConvert.SerializeObject(floorFilterLegendConfig_0, Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
			aElEsCLxLj(floorFilterLegendConfig_0.Name);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool klZKtc8jt6(string string_4)
	{
		if (string.IsNullOrWhiteSpace(string_4))
		{
			return false;
		}
		try
		{
			string path = Path.Combine(vJuKFCVo03(), string_4 + ".json");
			if (File.Exists(path))
			{
				File.Delete(path);
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool lAoKzLV1ij(object object_1, string string_4)
	{
		if (object_1 == null || string.IsNullOrWhiteSpace(string_4))
		{
			return false;
		}
		try
		{
			string contents = JsonConvert.SerializeObject(object_1, Formatting.Indented);
			File.WriteAllText(string_4, contents, Encoding.UTF8);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static FloorFilterLegendConfig? CgXEVvlkrc(string string_4)
	{
		if (!string.IsNullOrWhiteSpace(string_4) && File.Exists(string_4))
		{
			try
			{
				FloorFilterLegendConfig floorFilterLegendConfig = JsonConvert.DeserializeObject<FloorFilterLegendConfig>(File.ReadAllText(string_4, Encoding.UTF8));
				if (floorFilterLegendConfig != null)
				{
					if (string.IsNullOrWhiteSpace(floorFilterLegendConfig.Name))
					{
						floorFilterLegendConfig.Name = Path.GetFileNameWithoutExtension(string_4);
					}
					goWKpYRyhg(floorFilterLegendConfig);
					return floorFilterLegendConfig;
				}
			}
			catch
			{
			}
			return null;
		}
		return null;
	}

	public static string IAJEnpODHE()
	{
		try
		{
			if (File.Exists(AbUECev7up))
			{
				string text = File.ReadAllText(AbUECev7up, Encoding.UTF8).Trim();
				if (!string.IsNullOrWhiteSpace(text))
				{
					return text;
				}
			}
		}
		catch
		{
		}
		return "Default";
	}

	public static void aElEsCLxLj(object object_1)
	{
		try
		{
			vJuKFCVo03();
			File.WriteAllText(AbUECev7up, (string?)(object_1 ?? "Default"), Encoding.UTF8);
		}
		catch
		{
		}
	}

	public static FloorFilterLegendSettings Load()
	{
		try
		{
			if (File.Exists(dt0ELhuvK6))
			{
				return JsonConvert.DeserializeObject<FloorFilterLegendSettings>(File.ReadAllText(dt0ELhuvK6, Encoding.UTF8)) ?? new FloorFilterLegendSettings();
			}
		}
		catch
		{
		}
		return new FloorFilterLegendSettings();
	}

	public static void Save(object settings)
	{
		try
		{
			if (!Directory.Exists(ECaEH6e8Qs))
			{
				Directory.CreateDirectory(ECaEH6e8Qs);
			}
			string contents = JsonConvert.SerializeObject(settings, Formatting.Indented);
			File.WriteAllText(dt0ELhuvK6, contents, Encoding.UTF8);
		}
		catch
		{
		}
	}

	static FloorFilterLegendConfigStorage()
	{
		ECaEH6e8Qs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Config");
		nEWEUoBM8p = Path.Combine(ECaEH6e8Qs, "FloorFilterLegend");
		dt0ELhuvK6 = Path.Combine(ECaEH6e8Qs, "FloorFilterLegendSettings.json");
		AbUECev7up = Path.Combine(nEWEUoBM8p, "last_used.txt");
	}

	internal static bool h7H75XhqvhdH0yp8r2hK()
	{
		return VHQWO7hqbmPyqipR6Eph == null;
	}
}

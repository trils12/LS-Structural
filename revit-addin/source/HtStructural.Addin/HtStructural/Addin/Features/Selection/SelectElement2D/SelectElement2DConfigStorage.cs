using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using HtStructural.Addin.Windows;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Selection.SelectElement2D;

public static class SelectElement2DConfigStorage
{
	private static readonly string LOAuOXmmBQ;

	private static readonly string I5muqkBmXf;

	private static readonly string siUugvDTyV;

	private static readonly object cNOuaI44wj;

	private static bool jFcuKaAIIF;

	private static object fxRydBh7A3l8GC9QpRG9;

	private static void kmVufj9ovG()
	{
		if (jFcuKaAIIF)
		{
			return;
		}
		lock (cNOuaI44wj)
		{
			if (jFcuKaAIIF)
			{
				return;
			}
			try
			{
				if (!Directory.Exists(I5muqkBmXf))
				{
					Directory.CreateDirectory(I5muqkBmXf);
				}
				string text = c7auyboK98("Mặc Định");
				if (!File.Exists(text))
				{
					xXWuI9VcVg(text, SelectElement2DConfig.CreateDefault());
				}
				string text2 = c7auyboK98("MB Thép Mũ");
				if (!File.Exists(text2))
				{
					xXWuI9VcVg(text2, SelectElement2DConfig.CreateMbThepMu());
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				jFcuKaAIIF = true;
			}
		}
	}

	private static bool xXWuI9VcVg(string string_3, object object_2)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(string_3);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(object_2, Formatting.Indented);
			File.WriteAllText(string_3, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static string c7auyboK98(string string_3)
	{
		string text = TcruSo9lIj(string_3);
		return Path.Combine(I5muqkBmXf, text + ".json");
	}

	private static string TcruSo9lIj(string string_3)
	{
		if (string.IsNullOrWhiteSpace(string_3))
		{
			return "Mặc Định";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		StringBuilder stringBuilder = new StringBuilder(string_3.Length);
		string text = string_3.Trim();
		foreach (char value in text)
		{
			if (!Enumerable.Contains(invalidFileNameChars, value))
			{
				stringBuilder.Append(value);
			}
		}
		string text2 = stringBuilder.ToString();
		if (string.IsNullOrWhiteSpace(text2))
		{
			return "Mặc Định";
		}
		return text2;
	}

	public static List<string> vnRuWSPjJO()
	{
		kmVufj9ovG();
		List<string> list = new List<string>();
		try
		{
			if (Directory.Exists(I5muqkBmXf))
			{
				string[] files = Directory.GetFiles(I5muqkBmXf, "*.json");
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
		catch (Exception)
		{
		}
		if (!list.Contains("Mặc Định"))
		{
			list.Insert(0, "Mặc Định");
		}
		return list;
	}

	public static SelectElement2DConfig AZcu8vQXDT(string string_3)
	{
		kmVufj9ovG();
		try
		{
			string path = c7auyboK98(string_3);
			if (File.Exists(path))
			{
				SelectElement2DConfig selectElement2DConfig = JsonConvert.DeserializeObject<SelectElement2DConfig>(File.ReadAllText(path, Encoding.UTF8));
				if (selectElement2DConfig != null)
				{
					return selectElement2DConfig;
				}
			}
		}
		catch (Exception)
		{
		}
		return SelectElement2DConfig.CreateDefault();
	}

	public static bool K2bu51d94T(string string_3, object object_2)
	{
		kmVufj9ovG();
		return xXWuI9VcVg(c7auyboK98(string_3), object_2);
	}

	public static bool BtyuuWF3lR(string string_3)
	{
		if (!string.Equals(string_3, "Mặc Định", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				string path = c7auyboK98(string_3);
				if (File.Exists(path))
				{
					File.Delete(path);
					return true;
				}
			}
			catch (Exception)
			{
			}
			return false;
		}
		return false;
	}

	public static string OoBu1riBHf()
	{
		kmVufj9ovG();
		try
		{
			if (File.Exists(siUugvDTyV))
			{
				string text = File.ReadAllText(siUugvDTyV, Encoding.UTF8)?.Trim();
				if (!string.IsNullOrWhiteSpace(text) && File.Exists(c7auyboK98(text)))
				{
					return text;
				}
			}
		}
		catch (Exception)
		{
		}
		return "Mặc Định";
	}

	public static void uudu7dVxDd(string string_3)
	{
		kmVufj9ovG();
		try
		{
			if (!string.IsNullOrWhiteSpace(string_3))
			{
				File.WriteAllText(siUugvDTyV, string_3.Trim(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
		}
		catch (Exception)
		{
		}
	}

	static SelectElement2DConfigStorage()
	{
		LOAuOXmmBQ = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "SelectElement2D");
		I5muqkBmXf = Path.Combine(LOAuOXmmBQ, "Configs");
		siUugvDTyV = Path.Combine(LOAuOXmmBQ, "last_config.txt");
		cNOuaI44wj = new object();
		jFcuKaAIIF = false;
	}

	internal static bool WCvf1wh7FHbGBBkQlT6y()
	{
		return fxRydBh7A3l8GC9QpRG9 == null;
	}
}

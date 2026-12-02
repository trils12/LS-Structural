using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Detailing.Section2DStudio.Services;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public static class Section2DPresetStorage
{
	private static object Er7Mu8w4vR1WHxyTZNWV;

	public static string d0ACvMSdWdP()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Section2DStudio");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static List<string> evMCv9i7ioS()
	{
		List<string> list = new List<string>();
		try
		{
			foreach (string item in from x in Directory.GetFiles(d0ACvMSdWdP(), "*.json")
				orderby x
				select x)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item);
				if (!string.IsNullOrWhiteSpace(fileNameWithoutExtension))
				{
					list.Add(fileNameWithoutExtension);
				}
			}
		}
		catch
		{
		}
		if (!list.Contains("Default"))
		{
			list.Insert(0, "Default");
		}
		return list;
	}

	public static bool Bm0Cvx82PlS(string string_0, Section2DPresentationSpec section2DPresentationSpec_0, Section2DRebarSpec section2DRebarSpec_0)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(string_0))
			{
				string_0 = "Default";
			}
			string text = iwDCvNDYOqN(string_0);
			string path = Path.Combine(d0ACvMSdWdP(), text + ".json");
			Section2DPresetFileModel section2DPresetFileModel = new Section2DPresetFileModel
			{
				PresetName = text
			};
			object obj;
			if (section2DPresentationSpec_0 != null)
			{
				obj = section2DPresentationSpec_0.Clone();
				if (obj != null)
				{
					goto IL_0045;
				}
			}
			else
			{
				obj = null;
			}
			obj = new Section2DPresentationSpec();
			goto IL_0045;
			IL_0045:
			section2DPresetFileModel.Presentation = (Section2DPresentationSpec)obj;
			object obj2;
			if (section2DRebarSpec_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = section2DRebarSpec_0.Clone();
				if (obj2 != null)
				{
					goto IL_006d;
				}
			}
			obj2 = new Section2DRebarSpec();
			goto IL_006d;
			IL_006d:
			section2DPresetFileModel.DefaultRebarSpec = (Section2DRebarSpec)obj2;
			string contents = JsonConvert.SerializeObject(section2DPresetFileModel, Formatting.Indented);
			File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static Section2DPresetFileModel QXBCvmOw02b(string string_0)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(string_0))
			{
				string_0 = "Default";
			}
			string text = iwDCvNDYOqN(string_0);
			string path = Path.Combine(d0ACvMSdWdP(), text + ".json");
			if (File.Exists(path))
			{
				Section2DPresetFileModel section2DPresetFileModel = JsonConvert.DeserializeObject<Section2DPresetFileModel>(File.ReadAllText(path, Encoding.UTF8));
				if (section2DPresetFileModel != null)
				{
					return section2DPresetFileModel;
				}
			}
		}
		catch
		{
		}
		return new Section2DPresetFileModel();
	}

	public static bool tjFCvjyLoMF(string string_0)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(string_0) || string.Equals(string_0, "Default", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			string text = iwDCvNDYOqN(string_0);
			string path = Path.Combine(d0ACvMSdWdP(), text + ".json");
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

	private static string iwDCvNDYOqN(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			string text = string_0.Trim();
			char[] array = invalidFileNameChars;
			foreach (char oldChar in array)
			{
				text = text.Replace(oldChar, '_');
			}
			return text;
		}
		return "Default";
	}

	internal static bool dlvBRrw4BFxrZY5JEL9d()
	{
		return Er7Mu8w4vR1WHxyTZNWV == null;
	}
}

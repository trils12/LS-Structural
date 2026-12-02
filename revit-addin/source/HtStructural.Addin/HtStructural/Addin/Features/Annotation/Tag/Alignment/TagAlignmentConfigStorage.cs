using System;
using System.IO;
using System.Text;
using System.Text.Json;
using HtStructural.Addin.Windows;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Annotation.Tag.Alignment;

public static class TagAlignmentConfigStorage
{
	public static readonly string[] ElementTypes;

	internal static object muysloh5iurIjwYDDY1O;

	public static string YroPYSyIFP()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "TagAlignment");
	}

	public static string TofPdVBorZ()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\HtStructural", writable: false);
			string text = registryKey?.GetValue("TagAlignmentConfigPath") as string;
			if (!string.IsNullOrEmpty(text) && Directory.Exists(text))
			{
				return text;
			}
		}
		catch
		{
		}
		string text2 = YroPYSyIFP();
		if (!Directory.Exists(text2))
		{
			Directory.CreateDirectory(text2);
		}
		return text2;
	}

	public static void uLJPp6J050(object object_1)
	{
		using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\HtStructural");
		registryKey?.SetValue("TagAlignmentConfigPath", object_1 ?? string.Empty);
	}

	public static string tAwPtS9OaA(string string_0)
	{
		return Path.Combine(TofPdVBorZ(), "TagAlignment_" + string_0 + ".json");
	}

	public static bool FT2PzP2Gkh(string string_0)
	{
		try
		{
			return File.Exists(tAwPtS9OaA(string_0));
		}
		catch
		{
			return false;
		}
	}

	public static TagAlignmentTabSettings TVlRV0cIO3(string string_0)
	{
		TagAlignmentTabSettings tagAlignmentTabSettings = new TagAlignmentTabSettings();
		if (string_0 == "Floor")
		{
			tagAlignmentTabSettings.AttachedLeader = false;
		}
		return tagAlignmentTabSettings;
	}

	public static void Save(string elementType, TagAlignmentTabSettings? settings)
	{
		if (settings != null)
		{
			u8jRCNkhQc(tAwPtS9OaA(elementType), RJaRiEN2Xd(settings));
		}
	}

	public static TagAlignmentTabSettings? Load(string elementType)
	{
		string path = tAwPtS9OaA(elementType);
		if (File.Exists(path))
		{
			return PdbRMrhpfX<TagAlignmentTabSettings>(File.ReadAllText(path, Encoding.UTF8));
		}
		return ELrRLVsqsG(elementType);
	}

	public static void dvJRnmJCSI(object object_1)
	{
		if (object_1 != null)
		{
			u8jRCNkhQc(Path.Combine(TofPdVBorZ(), "TagAlignment_General.json"), RJaRiEN2Xd((TagAlignmentGeneralSettings)object_1));
		}
	}

	public static TagAlignmentGeneralSettings? VhbRsexwiL()
	{
		try
		{
			string path = Path.Combine(TofPdVBorZ(), "TagAlignment_General.json");
			if (File.Exists(path))
			{
				return PdbRMrhpfX<TagAlignmentGeneralSettings>(File.ReadAllText(path, Encoding.UTF8));
			}
			TagAlignmentAllSettings tagAlignmentAllSettings = I3PRUH4MGI();
			if (tagAlignmentAllSettings != null)
			{
				return new TagAlignmentGeneralSettings
				{
					LastActiveTab = tagAlignmentAllSettings.LastActiveTab
				};
			}
		}
		catch
		{
		}
		return null;
	}

	private static string jnbRHvHWip()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "TagAlignmentSettings.json");
	}

	private static TagAlignmentAllSettings? I3PRUH4MGI()
	{
		try
		{
			string path = jnbRHvHWip();
			if (File.Exists(path))
			{
				return PdbRMrhpfX<TagAlignmentAllSettings>(File.ReadAllText(path, Encoding.UTF8));
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private static TagAlignmentTabSettings? ELrRLVsqsG(string string_0)
	{
		TagAlignmentAllSettings tagAlignmentAllSettings = I3PRUH4MGI();
		if (tagAlignmentAllSettings == null)
		{
			return null;
		}
		return string_0 switch
		{
			"Floor" => tagAlignmentAllSettings.Floor, 
			"Column" => tagAlignmentAllSettings.Column, 
			"Beam" => tagAlignmentAllSettings.Beam, 
			"Foundation" => tagAlignmentAllSettings.Foundation, 
			"Wall" => tagAlignmentAllSettings.Wall, 
			"Pile" => tagAlignmentAllSettings.Pile, 
			_ => null, 
		};
	}

	private static void u8jRCNkhQc(string string_0, string string_1)
	{
		string directoryName = Path.GetDirectoryName(string_0);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		string text = string_0 + ".tmp";
		File.WriteAllText(text, string_1, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		if (File.Exists(string_0))
		{
			File.Delete(string_0);
		}
		File.Move(text, string_0);
	}

	private static string RJaRiEN2Xd<T>(T gparam_0)
	{
		return JsonSerializer.Serialize(gparam_0, new JsonSerializerOptions
		{
			WriteIndented = true
		});
	}

	private static T? PdbRMrhpfX<T>(string string_0) where T : class
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			return JsonSerializer.Deserialize<T>(string_0, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
		}
		return null;
	}

	static TagAlignmentConfigStorage()
	{
		ElementTypes = new string[6] { "Column", "Beam", "Wall", "Foundation", "Pile", "Floor" };
	}

	internal static bool rK50cuh5eemEf7TfwTEL()
	{
		return muysloh5iurIjwYDDY1O == null;
	}
}

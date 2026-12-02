using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public static class ShearWallConfigStorage
{
	private static object SB8DKTwAdXaUvI6OBZt9;

	public static string tgJCSCRRRlO()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "ShearWallDetailing");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	private static string TvHCSirPRXv(Document document_0)
	{
		string text = document_0.PathName;
		if (string.IsNullOrEmpty(text))
		{
			text = document_0.Title;
		}
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(text.ToLower());
		byte[] array = mD.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("X2"));
		}
		return stringBuilder.ToString().Substring(0, 8);
	}

	private static string FLRCSedPNKl(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "Unknown";
		}
		return string.Join("_", string_0.Split(Path.GetInvalidFileNameChars()));
	}

	public static string pu0CSlwXr5C(Document document_0, string string_0)
	{
		string path = tgJCSCRRRlO();
		string path2 = TvHCSirPRXv(document_0) + "_" + FLRCSedPNKl(string_0) + ".swcfg";
		return Path.Combine(path, path2);
	}

	public static void vjACSMe4ugh(Document document_0, string string_0, ShearWallConfigData shearWallConfigData_0)
	{
		try
		{
			string path = tgJCSCRRRlO();
			string path2 = TvHCSirPRXv(document_0) + "_" + FLRCSedPNKl(string_0) + ".swcfg";
			string path3 = Path.Combine(path, path2);
			shearWallConfigData_0.LastSaved = DateTime.Now;
			string contents = JsonSerializerHelper.McUnYeWLV6q(shearWallConfigData_0);
			File.WriteAllText(path3, contents);
		}
		catch (Exception)
		{
		}
	}

	public static ShearWallConfigData T5ZCS9vk9rk(Document document_0, string string_0)
	{
		try
		{
			string path = tgJCSCRRRlO();
			string path2 = TvHCSirPRXv(document_0) + "_" + FLRCSedPNKl(string_0) + ".swcfg";
			string path3 = Path.Combine(path, path2);
			if (File.Exists(path3))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<ShearWallConfigData>(File.ReadAllText(path3));
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	internal static bool MkIKiqwAplssumGWm0Jn()
	{
		return SB8DKTwAdXaUvI6OBZt9 == null;
	}
}

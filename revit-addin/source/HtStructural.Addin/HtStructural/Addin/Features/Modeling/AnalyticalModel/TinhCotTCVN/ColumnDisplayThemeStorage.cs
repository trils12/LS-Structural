using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public static class ColumnDisplayThemeStorage
{
	internal static object CBVvU26J8B74r49U3nr7;

	public static string tqFmj6jVAgS()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "TinhCotTCVN", "display_theme.json");
	}

	public static ColumnDisplayThemeSettings Load()
	{
		try
		{
			string path = tqFmj6jVAgS();
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				if (!string.IsNullOrWhiteSpace(value))
				{
					ColumnDisplayThemeSettings columnDisplayThemeSettings = JsonConvert.DeserializeObject<ColumnDisplayThemeSettings>(value);
					if (columnDisplayThemeSettings != null)
					{
						columnDisplayThemeSettings.EnsureInitialized();
						return columnDisplayThemeSettings;
					}
				}
			}
		}
		catch
		{
		}
		ColumnDisplayThemeSettings columnDisplayThemeSettings2 = new ColumnDisplayThemeSettings();
		columnDisplayThemeSettings2.EnsureInitialized();
		return columnDisplayThemeSettings2;
	}

	public static void Save(ColumnDisplayThemeSettings settings)
	{
		if (settings == null)
		{
			return;
		}
		settings.EnsureInitialized();
		try
		{
			string path = tqFmj6jVAgS();
			string directoryName = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(settings, Formatting.Indented);
			File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	internal static bool XvQUB26J5GgAnwrXcE6W()
	{
		return CBVvU26J8B74r49U3nr7 == null;
	}
}

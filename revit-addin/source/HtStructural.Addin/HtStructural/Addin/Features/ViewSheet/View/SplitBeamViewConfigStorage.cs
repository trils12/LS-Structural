using System;
using System.IO;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.ViewSheet.View;

public class SplitBeamViewConfigStorage
{
	private readonly string wtYLL9ln5aS;

	private static object CCchqrwXSwBSSKZ87qgI;

	public SplitBeamViewConfigStorage()
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Settings");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			wtYLL9ln5aS = Path.Combine(text, "SplitBeamViewSettings.json");
		}
		catch
		{
			wtYLL9ln5aS = string.Empty;
		}
	}

	public SplitBeamViewSettings Load()
	{
		try
		{
			if (File.Exists(wtYLL9ln5aS))
			{
				SplitBeamViewSettings splitBeamViewSettings = JsonSerializerHelper.cGBnYC0I6N9<SplitBeamViewSettings>(File.ReadAllText(wtYLL9ln5aS));
				if (splitBeamViewSettings != null)
				{
					return splitBeamViewSettings;
				}
			}
		}
		catch
		{
		}
		return new SplitBeamViewSettings();
	}

	public void Save(SplitBeamViewSettings settings)
	{
		try
		{
			if (!string.IsNullOrEmpty(wtYLL9ln5aS))
			{
				string contents = JsonSerializerHelper.McUnYeWLV6q(settings);
				File.WriteAllText(wtYLL9ln5aS, contents);
			}
		}
		catch
		{
		}
	}

	internal static bool pfWnwvwXWA0nenoaKqej()
	{
		return CCchqrwXSwBSSKZ87qgI == null;
	}
}

using System;
using System.IO;
using HtStructural.Addin.Services;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

public static class ArrangeFoundationViewsSettingsStorage
{
	private static readonly string NDusCIIKNsL;

	private static readonly string ckgsCycpfsy;

	private static object S7dqvvwU4Zk98cEAWhK0;

	public static void IsesC2Q7M9X(object object_1)
	{
		try
		{
			if (!Directory.Exists(NDusCIIKNsL))
			{
				Directory.CreateDirectory(NDusCIIKNsL);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q((ArrangeFoundationViewsSettings)object_1);
			File.WriteAllText(ckgsCycpfsy, contents);
		}
		catch (Exception)
		{
		}
	}

	public static ArrangeFoundationViewsSettings yDbsCfp9ZI3()
	{
		try
		{
			if (File.Exists(ckgsCycpfsy))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<ArrangeFoundationViewsSettings>(File.ReadAllText(ckgsCycpfsy)) ?? new ArrangeFoundationViewsSettings();
			}
		}
		catch (Exception)
		{
		}
		return new ArrangeFoundationViewsSettings();
	}

	static ArrangeFoundationViewsSettingsStorage()
	{
		NDusCIIKNsL = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "ViewArranger");
		ckgsCycpfsy = Path.Combine(NDusCIIKNsL, "ArrangeFoundationViews.json");
	}

	internal static bool tOwwlEwUoNa7Ifr49S5h()
	{
		return S7dqvvwU4Zk98cEAWhK0 == null;
	}
}

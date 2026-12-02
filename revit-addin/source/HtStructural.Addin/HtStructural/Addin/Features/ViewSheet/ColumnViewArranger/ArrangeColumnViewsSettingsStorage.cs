using System;
using System.IO;
using System.Text;
using HtStructural.Addin.Services;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

public static class ArrangeColumnViewsSettingsStorage
{
	private static readonly string NbNsC6F4vwf;

	private static readonly string IKosCr1XcSD;

	internal static object nr18nbwUOjpEeKUFeR1g;

	public static void sI1sCw0ZpLJ(object object_1)
	{
		try
		{
			if (!Directory.Exists(NbNsC6F4vwf))
			{
				Directory.CreateDirectory(NbNsC6F4vwf);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q((ArrangeColumnViewsSettings)object_1);
			File.WriteAllText(IKosCr1XcSD, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (Exception)
		{
		}
	}

	public static ArrangeColumnViewsSettings PE8sCQvcIX7()
	{
		try
		{
			if (File.Exists(IKosCr1XcSD))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<ArrangeColumnViewsSettings>(File.ReadAllText(IKosCr1XcSD, Encoding.UTF8)) ?? new ArrangeColumnViewsSettings();
			}
		}
		catch (Exception)
		{
		}
		return new ArrangeColumnViewsSettings();
	}

	static ArrangeColumnViewsSettingsStorage()
	{
		NbNsC6F4vwf = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "ViewArranger");
		IKosCr1XcSD = Path.Combine(NbNsC6F4vwf, "ArrangeColumnViews.json");
	}

	internal static bool xEnJ6qwUqC2oORvvRXZb()
	{
		return nr18nbwUOjpEeKUFeR1g == null;
	}
}

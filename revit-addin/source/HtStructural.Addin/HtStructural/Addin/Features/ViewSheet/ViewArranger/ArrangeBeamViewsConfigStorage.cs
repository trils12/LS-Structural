using System;
using System.IO;
using HtStructural.Addin.Services;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

public static class ArrangeBeamViewsConfigStorage
{
	private static readonly string FapsCv6v2wB;

	private static readonly string B0hsCBZnecn;

	internal static object H2VJVXwUWtatQGdf4W8m;

	public static void XGTsCDtcR47(object object_1)
	{
		try
		{
			if (!Directory.Exists(FapsCv6v2wB))
			{
				Directory.CreateDirectory(FapsCv6v2wB);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q((ArrangeBeamViewsSettings)object_1);
			File.WriteAllText(B0hsCBZnecn, contents);
		}
		catch (Exception)
		{
		}
	}

	public static ArrangeBeamViewsSettings D8CsCb3riIq()
	{
		try
		{
			if (File.Exists(B0hsCBZnecn))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<ArrangeBeamViewsSettings>(File.ReadAllText(B0hsCBZnecn)) ?? new ArrangeBeamViewsSettings();
			}
		}
		catch (Exception)
		{
		}
		return new ArrangeBeamViewsSettings();
	}

	static ArrangeBeamViewsConfigStorage()
	{
		FapsCv6v2wB = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "ViewArranger");
		B0hsCBZnecn = Path.Combine(FapsCv6v2wB, "ArrangeBeamViews.json");
	}

	internal static bool LmTT4AwU8U8XMRpawXsP()
	{
		return H2VJVXwUWtatQGdf4W8m == null;
	}
}

using System;
using System.IO;
using HtStructural.Addin.Services;

namespace HtStructural.Addin.Features.Rebar.Foundation;

internal static class FoundationDetailingConfigStorage
{
	private static readonly string dR3sLA2dYg3;

	private static readonly string h3wsLF1GFYC;

	private static object uMs6VuwUZy4Pue5egkow;

	public static void DjBsLoVrcYp(object object_1)
	{
		try
		{
			if (!Directory.Exists(dR3sLA2dYg3))
			{
				Directory.CreateDirectory(dR3sLA2dYg3);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q((FoundationDetailingSettings)object_1);
			File.WriteAllText(h3wsLF1GFYC, contents);
		}
		catch (Exception)
		{
		}
	}

	public static FoundationDetailingSettings hXXsLkBcOWP()
	{
		try
		{
			if (File.Exists(h3wsLF1GFYC))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<FoundationDetailingSettings>(File.ReadAllText(h3wsLF1GFYC)) ?? new FoundationDetailingSettings();
			}
		}
		catch (Exception)
		{
		}
		return new FoundationDetailingSettings();
	}

	static FoundationDetailingConfigStorage()
	{
		dR3sLA2dYg3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "FoundationDetailing");
		h3wsLF1GFYC = Path.Combine(dR3sLA2dYg3, "settings.json");
	}

	internal static bool CETufywUPBWcXbFvfw2m()
	{
		return uMs6VuwUZy4Pue5egkow == null;
	}
}

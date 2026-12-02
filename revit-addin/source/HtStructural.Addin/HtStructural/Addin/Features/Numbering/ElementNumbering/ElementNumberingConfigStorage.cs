#define TRACE
using System;
using System.Diagnostics;
using System.IO;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Numbering.ElementNumbering;

public static class ElementNumberingConfigStorage
{
	private static readonly string RlOsnorJs2J;

	private static readonly string Mhgsnk5yI5o;

	internal static object hTaLaGwsFkDipHkp1tbh;

	public static void Vepsna1M32F(ElementNumberingSettings elementNumberingSettings_0)
	{
		try
		{
			if (!Directory.Exists(RlOsnorJs2J))
			{
				Directory.CreateDirectory(RlOsnorJs2J);
			}
			elementNumberingSettings_0.LastUpdated = DateTime.Now;
			string contents = JsonSerializerHelper.McUnYeWLV6q(elementNumberingSettings_0);
			File.WriteAllText(Mhgsnk5yI5o, contents);
			Trace.WriteLine("[ElementNumbering] Settings saved to: " + Mhgsnk5yI5o);
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[ElementNumbering] Error saving settings: " + ex.Message);
		}
	}

	public static ElementNumberingSettings? V2NsnKDlmFT()
	{
		try
		{
			if (File.Exists(Mhgsnk5yI5o))
			{
				ElementNumberingSettings? result = JsonSerializerHelper.cGBnYC0I6N9<ElementNumberingSettings>(File.ReadAllText(Mhgsnk5yI5o));
				Trace.WriteLine("[ElementNumbering] Settings loaded from: " + Mhgsnk5yI5o);
				return result;
			}
			Trace.WriteLine("[ElementNumbering] Settings file not found: " + Mhgsnk5yI5o);
			return null;
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[ElementNumbering] Error loading settings: " + ex.Message);
			return null;
		}
	}

	public static bool KWosnEiYoMF()
	{
		return File.Exists(Mhgsnk5yI5o);
	}

	public static void b25sn4OG4Cc()
	{
		try
		{
			if (File.Exists(Mhgsnk5yI5o))
			{
				File.Delete(Mhgsnk5yI5o);
				Trace.WriteLine("[ElementNumbering] Settings cleared");
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[ElementNumbering] Error clearing settings: " + ex.Message);
		}
	}

	static ElementNumberingConfigStorage()
	{
		RlOsnorJs2J = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Settings");
		Mhgsnk5yI5o = Path.Combine(RlOsnorJs2J, "ElementNumberingSettings.json");
	}

	internal static bool Jr219HwsY05tA3UMUVhp()
	{
		return hTaLaGwsFkDipHkp1tbh == null;
	}
}

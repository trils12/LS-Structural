using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Foundation;

public static class CommandFavoritesStorage
{
	private static readonly string aqxsCqIFsmL;

	private static HashSet<string> fEQsCgZrph4;

	internal static object a4oL3ZwUAECaUHBqfiTj;

	static CommandFavoritesStorage()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		aqxsCqIFsmL = Path.Combine(text, "CommandFavorites.json");
		fEQsCgZrph4 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Au3sC8gwPlD();
	}

	private static void Au3sC8gwPlD()
	{
		try
		{
			if (File.Exists(aqxsCqIFsmL))
			{
				List<string> list = JsonSerializerHelper.cGBnYC0I6N9<List<string>>(File.ReadAllText(aqxsCqIFsmL));
				if (list != null)
				{
					fEQsCgZrph4 = new HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error loading favorites", ex);
		}
	}

	private static void bInsC5u7XTM()
	{
		try
		{
			string contents = JsonSerializerHelper.McUnYeWLV6q(fEQsCgZrph4.ToList());
			File.WriteAllText(aqxsCqIFsmL, contents);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error saving favorites", ex);
		}
	}

	public static bool E7fsCuaexKR(object object_1)
	{
		return fEQsCgZrph4.Contains((string)object_1);
	}

	public static void wr0sC1MpW0n(object object_1)
	{
		if (fEQsCgZrph4.Add((string)object_1))
		{
			bInsC5u7XTM();
		}
	}

	public static void SWAsC7Fg01X(object object_1)
	{
		if (fEQsCgZrph4.Remove((string)object_1))
		{
			bInsC5u7XTM();
		}
	}

	public static void WVvsCOvGCyb(object object_1, bool bool_0)
	{
		if (bool_0)
		{
			wr0sC1MpW0n(object_1);
		}
		else
		{
			SWAsC7Fg01X(object_1);
		}
	}

	internal static bool BDqhFVwUFuINLwhh7OLb()
	{
		return a4oL3ZwUAECaUHBqfiTj == null;
	}
}

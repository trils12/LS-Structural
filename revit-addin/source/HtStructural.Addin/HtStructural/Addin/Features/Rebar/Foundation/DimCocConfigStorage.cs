using System;
using System.IO;
using HtStructural.Addin.ViewModels;

namespace HtStructural.Addin.Features.Rebar.Foundation;

public static class DimCocConfigStorage
{
	private static readonly string EqlHl9vlys8;

	private static readonly string bKAHlxgwpF2;

	private static object eU6MYQwmnFDDhtE5Ve9y;

	public static void fh2HllU4Isi(object object_1)
	{
		try
		{
			if (!Directory.Exists(EqlHl9vlys8))
			{
				Directory.CreateDirectory(EqlHl9vlys8);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q((DimCocSettings)object_1);
			File.WriteAllText(bKAHlxgwpF2, contents);
		}
		catch (Exception)
		{
		}
	}

	public static DimCocSettings F9tHlMmZGAK()
	{
		try
		{
			if (File.Exists(bKAHlxgwpF2))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<DimCocSettings>(File.ReadAllText(bKAHlxgwpF2)) ?? new DimCocSettings();
			}
		}
		catch (Exception)
		{
		}
		return new DimCocSettings();
	}

	static DimCocConfigStorage()
	{
		EqlHl9vlys8 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "DimCoc");
		bKAHlxgwpF2 = Path.Combine(EqlHl9vlys8, "settings.json");
	}

	internal static bool vtId1ZwmsAuvNOS6QaCd()
	{
		return eU6MYQwmnFDDhtE5Ve9y == null;
	}
}

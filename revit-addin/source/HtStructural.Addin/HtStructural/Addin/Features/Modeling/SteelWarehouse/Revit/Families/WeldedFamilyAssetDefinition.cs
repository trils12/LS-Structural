using System;
using System.IO;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Revit.Families;

internal sealed class WeldedFamilyAssetDefinition
{
	internal static object uMkLCsQ1A9PWKSSEkCc4;

	public string Key { get; set; } = string.Empty;

	public string FileName { get; set; } = string.Empty;

	public string FamilyName { get; set; } = string.Empty;

	public string Category { get; set; } = string.Empty;

	public bool SupportsTaper { get; set; }

	public WeldedFamilyCategory GetCategory()
	{
		if (!Enum.TryParse<WeldedFamilyCategory>(Category, ignoreCase: true, out var result))
		{
			throw new InvalidDataException("Category family khong hop le: " + Category);
		}
		return result;
	}

	internal static bool NlXt23Q1FV2Hy3u3OB1s()
	{
		return uMkLCsQ1A9PWKSSEkCc4 == null;
	}
}

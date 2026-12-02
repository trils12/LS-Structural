namespace HtStructural.Addin.Features.Modeling.SteelStair.Models;

public sealed class SteelStairProfileReference
{
	private static object YGgWBuQR1ja9pJsVScUd;

	public string UniqueId { get; set; } = string.Empty;

	public string FamilyName { get; set; } = string.Empty;

	public string TypeName { get; set; } = string.Empty;

	public double SectionWidthMm { get; set; }

	public double SectionHeightMm { get; set; }

	public SteelStairSectionKind SectionKind { get; set; }

	public double WebThicknessMm { get; set; }

	public double FlangeThicknessMm { get; set; }

	public bool IsValid
	{
		get
		{
			if (string.IsNullOrWhiteSpace(UniqueId))
			{
				if (!string.IsNullOrWhiteSpace(FamilyName))
				{
					return !string.IsNullOrWhiteSpace(TypeName);
				}
				return false;
			}
			return true;
		}
	}

	public override string ToString()
	{
		if (!string.IsNullOrWhiteSpace(FamilyName))
		{
			return FamilyName + " : " + TypeName;
		}
		return TypeName;
	}

	internal static bool viZcriQR7sX49JkHoVJx()
	{
		return YGgWBuQR1ja9pJsVScUd == null;
	}
}

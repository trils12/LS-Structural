using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal sealed class DrawingTypeSelection
{
	[CompilerGenerated]
	private readonly string N7bMOtXHfsr;

	[CompilerGenerated]
	private readonly string qw8MOzZCDxA;

	[CompilerGenerated]
	private readonly string AUcMqVjGYxd;

	[CompilerGenerated]
	private readonly string WMPMqnJ9p1I;

	[CompilerGenerated]
	private readonly string mHXMqs7pJhc;

	private static object N49QK2Qa340HnYjV0Ylm;

	public string PlanViewFamilyType
	{
		[CompilerGenerated]
		get
		{
			return N7bMOtXHfsr;
		}
	}

	public string SectionViewFamilyType
	{
		[CompilerGenerated]
		get
		{
			return qw8MOzZCDxA;
		}
	}

	public string DetailViewFamilyType
	{
		[CompilerGenerated]
		get
		{
			return AUcMqVjGYxd;
		}
	}

	public string TitleBlockType
	{
		[CompilerGenerated]
		get
		{
			return WMPMqnJ9p1I;
		}
	}

	public string ViewportType
	{
		[CompilerGenerated]
		get
		{
			return mHXMqs7pJhc;
		}
	}

	public bool IsComplete
	{
		get
		{
			if (string.IsNullOrWhiteSpace(PlanViewFamilyType) || string.IsNullOrWhiteSpace(SectionViewFamilyType) || string.IsNullOrWhiteSpace(DetailViewFamilyType) || string.IsNullOrWhiteSpace(TitleBlockType))
			{
				return false;
			}
			return !string.IsNullOrWhiteSpace(ViewportType);
		}
	}

	public DrawingTypeSelection(string string_5, string string_6, string string_7, string string_8, string string_9)
	{
		N7bMOtXHfsr = string_5;
		qw8MOzZCDxA = string_6;
		AUcMqVjGYxd = string_7;
		WMPMqnJ9p1I = string_8;
		mHXMqs7pJhc = string_9;
	}

	internal static bool DZXAerQaZFkFnBAhlWGT()
	{
		return N49QK2Qa340HnYjV0Ylm == null;
	}
}

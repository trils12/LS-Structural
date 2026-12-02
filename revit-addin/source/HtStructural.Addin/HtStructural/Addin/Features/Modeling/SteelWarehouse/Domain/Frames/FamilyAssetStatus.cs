using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Revit.Families;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class FamilyAssetStatus
{
	[CompilerGenerated]
	private readonly WeldedFamilyAssetDefinition VJ6MyDyjl0G;

	[CompilerGenerated]
	private readonly bool dYIMybVFTZv;

	[CompilerGenerated]
	private readonly string koyMyvirjTt;

	internal static object blnZR2Q1zcvcJyl8NgYD;

	public WeldedFamilyAssetDefinition Asset
	{
		[CompilerGenerated]
		get
		{
			return VJ6MyDyjl0G;
		}
	}

	public bool Embedded
	{
		[CompilerGenerated]
		get
		{
			return dYIMybVFTZv;
		}
	}

	public string Message
	{
		[CompilerGenerated]
		get
		{
			return koyMyvirjTt;
		}
	}

	public FamilyAssetStatus(WeldedFamilyAssetDefinition weldedFamilyAssetDefinition_1, bool bool_1, string string_0)
	{
		VJ6MyDyjl0G = weldedFamilyAssetDefinition_1;
		dYIMybVFTZv = bool_1;
		koyMyvirjTt = string_0;
	}

	internal static bool o8agJ4Q7VblL5FKSY3l4()
	{
		return blnZR2Q1zcvcJyl8NgYD == null;
	}
}

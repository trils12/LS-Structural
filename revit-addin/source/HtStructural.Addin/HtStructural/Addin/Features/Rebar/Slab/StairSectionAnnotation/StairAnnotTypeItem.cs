using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Slab.StairSectionAnnotation;

internal sealed class StairAnnotTypeItem
{
	[CompilerGenerated]
	private ElementId RyGiEbCXX5D = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string IAoiEvnPO9V = string.Empty;

	internal static object Dtb08xQLzBA5Tv2CJjaX;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return RyGiEbCXX5D;
		}
		[CompilerGenerated]
		set
		{
			RyGiEbCXX5D = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return IAoiEvnPO9V;
		}
		[CompilerGenerated]
		set
		{
			IAoiEvnPO9V = value;
		}
	}

	public override string ToString()
	{
		return Name;
	}

	internal static bool ifplAxQCVCesBOmuQu8j()
	{
		return Dtb08xQLzBA5Tv2CJjaX == null;
	}
}

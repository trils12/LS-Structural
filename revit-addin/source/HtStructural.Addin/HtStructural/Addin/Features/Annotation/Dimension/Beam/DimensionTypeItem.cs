using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam;

public class DimensionTypeItem
{
	[CompilerGenerated]
	private DimensionType Eq6nPfZxgkE;

	[CompilerGenerated]
	private string SYUnPIXJ3tx;

	private static object HA6m7eh4r6eS5oHtkJXP;

	public DimensionType Dim
	{
		[CompilerGenerated]
		get
		{
			return Eq6nPfZxgkE;
		}
		[CompilerGenerated]
		set
		{
			Eq6nPfZxgkE = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return SYUnPIXJ3tx;
		}
		[CompilerGenerated]
		set
		{
			SYUnPIXJ3tx = value;
		}
	}

	public DimensionTypeItem(DimensionType dimensionType_1)
	{
		Dim = dimensionType_1;
		if (Dim == null)
		{
			Name = "<None>";
		}
		else
		{
			Name = Dim.Name;
		}
	}

	internal static bool gyUTQMh4X5AsqHOuRSyw()
	{
		return HA6m7eh4r6eS5oHtkJXP == null;
	}
}

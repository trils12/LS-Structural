using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalCauThang;

public class StairSectionItem
{
	[CompilerGenerated]
	private ElementId QiIj3SQ6VGe;

	[CompilerGenerated]
	private string iJtj3Wl6nOr;

	internal static object wuwyNi6firSr2Ld8jXY0;

	public ElementId SectionId
	{
		[CompilerGenerated]
		get
		{
			return QiIj3SQ6VGe;
		}
		[CompilerGenerated]
		set
		{
			QiIj3SQ6VGe = value;
		}
	}

	public string SectionName
	{
		[CompilerGenerated]
		get
		{
			return iJtj3Wl6nOr;
		}
		[CompilerGenerated]
		set
		{
			iJtj3Wl6nOr = value;
		}
	}

	public override string ToString()
	{
		return SectionName;
	}

	internal static bool JFKmSG6feY6glk9Kt88M()
	{
		return wuwyNi6firSr2Ld8jXY0 == null;
	}
}

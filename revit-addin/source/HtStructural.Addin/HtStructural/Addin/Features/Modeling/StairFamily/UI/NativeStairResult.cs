using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal sealed class NativeStairResult
{
	[CompilerGenerated]
	private ElementId pSDcdxiiJym = ElementId.InvalidElementId;

	[CompilerGenerated]
	private int sorcdmP2F91;

	[CompilerGenerated]
	private int AGDcdjHCkN7;

	[CompilerGenerated]
	private readonly List<string> xjbcdNXXcL1 = new List<string>();

	internal static object YwOx2IrL9pNygyxhYbWe;

	public ElementId StairId
	{
		[CompilerGenerated]
		get
		{
			return pSDcdxiiJym;
		}
		[CompilerGenerated]
		set
		{
			pSDcdxiiJym = value;
		}
	}

	public int RunCount
	{
		[CompilerGenerated]
		get
		{
			return sorcdmP2F91;
		}
		[CompilerGenerated]
		set
		{
			sorcdmP2F91 = value;
		}
	}

	public int LandingCount
	{
		[CompilerGenerated]
		get
		{
			return AGDcdjHCkN7;
		}
		[CompilerGenerated]
		set
		{
			AGDcdjHCkN7 = value;
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return xjbcdNXXcL1;
		}
	}

	internal static bool w4TiIirLxUoaHoOwfQiW()
	{
		return YwOx2IrL9pNygyxhYbWe == null;
	}
}

using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Unsorted;

public class ElementMoveResult
{
	[CompilerGenerated]
	private ElementId TGSnPORbUIL;

	[CompilerGenerated]
	private bool fyFnPqESPWo;

	[CompilerGenerated]
	private string Y0FnPg5iFrf;

	[CompilerGenerated]
	private double S9BnPaQjPMZ;

	private static object pEGgTih4ovy1abiSKf7B;

	public ElementId ElementId
	{
		[CompilerGenerated]
		get
		{
			return TGSnPORbUIL;
		}
		[CompilerGenerated]
		set
		{
			TGSnPORbUIL = value;
		}
	}

	public bool Success
	{
		[CompilerGenerated]
		get
		{
			return fyFnPqESPWo;
		}
		[CompilerGenerated]
		set
		{
			fyFnPqESPWo = value;
		}
	}

	public string ErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return Y0FnPg5iFrf;
		}
		[CompilerGenerated]
		set
		{
			Y0FnPg5iFrf = value;
		}
	}

	public double DistanceMoved
	{
		[CompilerGenerated]
		get
		{
			return S9BnPaQjPMZ;
		}
		[CompilerGenerated]
		set
		{
			S9BnPaQjPMZ = value;
		}
	}

	public ElementMoveResult(ElementId elementId_1)
	{
		ElementId = elementId_1;
		Success = false;
		ErrorMessage = string.Empty;
		DistanceMoved = 0.0;
	}

	internal static bool y8gEXFh4kmgn3thy39Sj()
	{
		return pEGgTih4ovy1abiSKf7B == null;
	}
}

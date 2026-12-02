using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.ModelFromIFCLink;

public class IfcBeamData : IfcElementData
{
	[CompilerGenerated]
	private Curve C42lBduIDCM;

	[CompilerGenerated]
	private double jKXlBpHvwZn;

	[CompilerGenerated]
	private double N9ylBt78g3x;

	[CompilerGenerated]
	private double YV1lBzFSTPX;

	private static object oJACxDQw41Sw3XVvB3Xs;

	public Curve LocationCurveGlobal
	{
		[CompilerGenerated]
		get
		{
			return C42lBduIDCM;
		}
		[CompilerGenerated]
		set
		{
			C42lBduIDCM = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return jKXlBpHvwZn;
		}
		[CompilerGenerated]
		set
		{
			jKXlBpHvwZn = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return N9ylBt78g3x;
		}
		[CompilerGenerated]
		set
		{
			N9ylBt78g3x = value;
		}
	}

	public double ElevationGlobal
	{
		[CompilerGenerated]
		get
		{
			return YV1lBzFSTPX;
		}
		[CompilerGenerated]
		set
		{
			YV1lBzFSTPX = value;
		}
	}

	internal static bool gQfqSMQwoORHOj16BVc5()
	{
		return oJACxDQw41Sw3XVvB3Xs == null;
	}
}

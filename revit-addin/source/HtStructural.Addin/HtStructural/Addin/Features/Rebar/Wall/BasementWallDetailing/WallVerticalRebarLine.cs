using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

public sealed class WallVerticalRebarLine
{
	[CompilerGenerated]
	private double wRECSrNEsKr;

	[CompilerGenerated]
	private double XJ6CSX2vZlk;

	[CompilerGenerated]
	private double nwJCS0Q7ccE;

	[CompilerGenerated]
	private XYZ gMOCS2JRVEm;

	[CompilerGenerated]
	private XYZ R3xCSfDFWo5;

	private static object i8AYofwFe1KNkOJUnr3G;

	public double StationU
	{
		[CompilerGenerated]
		get
		{
			return wRECSrNEsKr;
		}
		[CompilerGenerated]
		set
		{
			wRECSrNEsKr = value;
		}
	}

	public double ZBottom
	{
		[CompilerGenerated]
		get
		{
			return XJ6CSX2vZlk;
		}
		[CompilerGenerated]
		set
		{
			XJ6CSX2vZlk = value;
		}
	}

	public double ZTop
	{
		[CompilerGenerated]
		get
		{
			return nwJCS0Q7ccE;
		}
		[CompilerGenerated]
		set
		{
			nwJCS0Q7ccE = value;
		}
	}

	public double Height => ZTop - ZBottom;

	public XYZ TopPointWorld
	{
		[CompilerGenerated]
		get
		{
			return gMOCS2JRVEm;
		}
		[CompilerGenerated]
		set
		{
			gMOCS2JRVEm = value;
		}
	}

	public XYZ BottomPointWorld
	{
		[CompilerGenerated]
		get
		{
			return R3xCSfDFWo5;
		}
		[CompilerGenerated]
		set
		{
			R3xCSfDFWo5 = value;
		}
	}

	internal static bool UEIKmQwFljUdVfyZ9Btq()
	{
		return i8AYofwFe1KNkOJUnr3G == null;
	}
}

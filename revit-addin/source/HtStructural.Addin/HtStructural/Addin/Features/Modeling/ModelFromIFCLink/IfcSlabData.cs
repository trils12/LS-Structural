using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.ModelFromIFCLink;

public class IfcSlabData : IfcElementData
{
	[CompilerGenerated]
	private IList<CurveLoop> WTVlGsYvXDh;

	[CompilerGenerated]
	private double mhQlGHcqAVX;

	[CompilerGenerated]
	private double W9TlGUoFT8D;

	private static object iTyRbaQwANA2bV4hgaB2;

	public IList<CurveLoop> ProfileGlobal
	{
		[CompilerGenerated]
		get
		{
			return WTVlGsYvXDh;
		}
		[CompilerGenerated]
		set
		{
			WTVlGsYvXDh = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return mhQlGHcqAVX;
		}
		[CompilerGenerated]
		set
		{
			mhQlGHcqAVX = value;
		}
	}

	public double ElevationGlobal
	{
		[CompilerGenerated]
		get
		{
			return W9TlGUoFT8D;
		}
		[CompilerGenerated]
		set
		{
			W9TlGUoFT8D = value;
		}
	}

	internal static bool PAE8YoQwFjDSE3GdYGb0()
	{
		return iTyRbaQwANA2bV4hgaB2 == null;
	}
}

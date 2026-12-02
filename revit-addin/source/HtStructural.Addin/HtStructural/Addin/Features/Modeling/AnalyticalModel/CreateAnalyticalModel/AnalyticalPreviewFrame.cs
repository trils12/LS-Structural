using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

public class AnalyticalPreviewFrame : AnalyticalPreviewElement
{
	[CompilerGenerated]
	private string H43jsoDLWVJ;

	[CompilerGenerated]
	private double wt4jskctXFN;

	[CompilerGenerated]
	private double jNPjsAfAyWZ;

	[CompilerGenerated]
	private double uDAjsFI3oUW;

	[CompilerGenerated]
	private double hEVjsYAL1mN;

	[CompilerGenerated]
	private double xebjsd7I8A9;

	[CompilerGenerated]
	private double e9vjspsPC21;

	[CompilerGenerated]
	private double r2Ejst4jU4X;

	[CompilerGenerated]
	private AnalyticalStructuralRole nUXjszD1lQ6;

	[CompilerGenerated]
	private double BoZjHVx5x65;

	[CompilerGenerated]
	private double qy0jHn3k2em;

	[CompilerGenerated]
	private bool mhMjHsgvXnb;

	[CompilerGenerated]
	private string vwmjHHv00p4;

	private static object orhrG36r78tOOwNons25;

	public string FrameType
	{
		[CompilerGenerated]
		get
		{
			return H43jsoDLWVJ;
		}
		[CompilerGenerated]
		set
		{
			H43jsoDLWVJ = value;
		}
	}

	public double X1
	{
		[CompilerGenerated]
		get
		{
			return wt4jskctXFN;
		}
		[CompilerGenerated]
		set
		{
			wt4jskctXFN = value;
		}
	}

	public double Y1
	{
		[CompilerGenerated]
		get
		{
			return jNPjsAfAyWZ;
		}
		[CompilerGenerated]
		set
		{
			jNPjsAfAyWZ = value;
		}
	}

	public double Z1
	{
		[CompilerGenerated]
		get
		{
			return uDAjsFI3oUW;
		}
		[CompilerGenerated]
		set
		{
			uDAjsFI3oUW = value;
		}
	}

	public double X2
	{
		[CompilerGenerated]
		get
		{
			return hEVjsYAL1mN;
		}
		[CompilerGenerated]
		set
		{
			hEVjsYAL1mN = value;
		}
	}

	public double Y2
	{
		[CompilerGenerated]
		get
		{
			return xebjsd7I8A9;
		}
		[CompilerGenerated]
		set
		{
			xebjsd7I8A9 = value;
		}
	}

	public double Z2
	{
		[CompilerGenerated]
		get
		{
			return e9vjspsPC21;
		}
		[CompilerGenerated]
		set
		{
			e9vjspsPC21 = value;
		}
	}

	public double Rotation
	{
		[CompilerGenerated]
		get
		{
			return r2Ejst4jU4X;
		}
		[CompilerGenerated]
		set
		{
			r2Ejst4jU4X = value;
		}
	}

	public AnalyticalStructuralRole StructuralRole
	{
		[CompilerGenerated]
		get
		{
			return nUXjszD1lQ6;
		}
		[CompilerGenerated]
		set
		{
			nUXjszD1lQ6 = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return BoZjHVx5x65;
		}
		[CompilerGenerated]
		set
		{
			BoZjHVx5x65 = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return qy0jHn3k2em;
		}
		[CompilerGenerated]
		set
		{
			qy0jHn3k2em = value;
		}
	}

	public bool WasGridSnapped
	{
		[CompilerGenerated]
		get
		{
			return mhMjHsgvXnb;
		}
		[CompilerGenerated]
		set
		{
			mhMjHsgvXnb = value;
		}
	}

	public string SectionShape
	{
		[CompilerGenerated]
		get
		{
			return vwmjHHv00p4;
		}
		[CompilerGenerated]
		set
		{
			vwmjHHv00p4 = value;
		}
	}

	public double Length => Math.Sqrt((X2 - X1) * (X2 - X1) + (Y2 - Y1) * (Y2 - Y1) + (Z2 - Z1) * (Z2 - Z1));

	public string CoordinatesDisplay => $"({X1:F2}, {Y1:F2}, {Z1:F2}) -> ({X2:F2}, {Y2:F2}, {Z2:F2})";

	internal static bool oFC6dO6rO9uqupd9jjGO()
	{
		return orhrG36r78tOOwNons25 == null;
	}
}

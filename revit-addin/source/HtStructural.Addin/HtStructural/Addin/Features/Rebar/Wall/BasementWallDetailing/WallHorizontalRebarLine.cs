using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

public sealed class WallHorizontalRebarLine
{
	[CompilerGenerated]
	private double bg2CSSsYDMG;

	[CompilerGenerated]
	private double d4rCSWbPi8n;

	[CompilerGenerated]
	private double YIiCS81SxNn;

	[CompilerGenerated]
	private XYZ rkTCS5ZwjQS;

	[CompilerGenerated]
	private XYZ rwfCSuySF8E;

	private static object gGxCmXwF9ftIBD72AYaA;

	public double ElevationZ
	{
		[CompilerGenerated]
		get
		{
			return bg2CSSsYDMG;
		}
		[CompilerGenerated]
		set
		{
			bg2CSSsYDMG = value;
		}
	}

	public double UStart
	{
		[CompilerGenerated]
		get
		{
			return d4rCSWbPi8n;
		}
		[CompilerGenerated]
		set
		{
			d4rCSWbPi8n = value;
		}
	}

	public double UEnd
	{
		[CompilerGenerated]
		get
		{
			return YIiCS81SxNn;
		}
		[CompilerGenerated]
		set
		{
			YIiCS81SxNn = value;
		}
	}

	public double SpanLength => Math.Max(0.0, UEnd - UStart);

	public XYZ StartPointWorld
	{
		[CompilerGenerated]
		get
		{
			return rkTCS5ZwjQS;
		}
		[CompilerGenerated]
		set
		{
			rkTCS5ZwjQS = value;
		}
	}

	public XYZ EndPointWorld
	{
		[CompilerGenerated]
		get
		{
			return rwfCSuySF8E;
		}
		[CompilerGenerated]
		set
		{
			rwfCSuySF8E = value;
		}
	}

	internal static bool v4XCtxwFxiX2Xfd0HKoa()
	{
		return gGxCmXwF9ftIBD72AYaA == null;
	}
}

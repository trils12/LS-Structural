using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationPileInfo
{
	[CompilerGenerated]
	private ElementId LgHnydpQ0rW = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string AU4nypYCVYP = "";

	[CompilerGenerated]
	private double rkrnytSFGcw;

	[CompilerGenerated]
	private double a8pnyzKAOdb;

	[CompilerGenerated]
	private double mmnnSVPvk4Z = 300.0;

	[CompilerGenerated]
	private double PbmnSn28peD = 300.0;

	[CompilerGenerated]
	private double bYunSsKyNWC = 100.0;

	[CompilerGenerated]
	private double XAWnSHA7IDG = 700.0;

	[CompilerGenerated]
	private bool fPInSUpNASy;

	[CompilerGenerated]
	private List<(double, double)> qsUnSLL566K = new List<(double, double)>();

	internal static object f6s2qyhYcAYV2BuwFvaZ;

	public ElementId ElementId
	{
		[CompilerGenerated]
		get
		{
			return LgHnydpQ0rW;
		}
		[CompilerGenerated]
		set
		{
			LgHnydpQ0rW = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return AU4nypYCVYP;
		}
		[CompilerGenerated]
		set
		{
			AU4nypYCVYP = value;
		}
	}

	public double CenterXMm
	{
		[CompilerGenerated]
		get
		{
			return rkrnytSFGcw;
		}
		[CompilerGenerated]
		set
		{
			rkrnytSFGcw = value;
		}
	}

	public double CenterYMm
	{
		[CompilerGenerated]
		get
		{
			return a8pnyzKAOdb;
		}
		[CompilerGenerated]
		set
		{
			a8pnyzKAOdb = value;
		}
	}

	public double WidthXMm
	{
		[CompilerGenerated]
		get
		{
			return mmnnSVPvk4Z;
		}
		[CompilerGenerated]
		set
		{
			mmnnSVPvk4Z = value;
		}
	}

	public double WidthYMm
	{
		[CompilerGenerated]
		get
		{
			return PbmnSn28peD;
		}
		[CompilerGenerated]
		set
		{
			PbmnSn28peD = value;
		}
	}

	public double EmbedmentMm
	{
		[CompilerGenerated]
		get
		{
			return bYunSsKyNWC;
		}
		[CompilerGenerated]
		set
		{
			bYunSsKyNWC = value;
		}
	}

	public double VisibleDepthMm
	{
		[CompilerGenerated]
		get
		{
			return XAWnSHA7IDG;
		}
		[CompilerGenerated]
		set
		{
			XAWnSHA7IDG = value;
		}
	}

	public bool IsCircular
	{
		[CompilerGenerated]
		get
		{
			return fPInSUpNASy;
		}
		[CompilerGenerated]
		set
		{
			fPInSUpNASy = value;
		}
	}

	public List<(double X, double Y)> OutlineVertices
	{
		[CompilerGenerated]
		get
		{
			return qsUnSLL566K;
		}
		[CompilerGenerated]
		set
		{
			qsUnSLL566K = value;
		}
	}

	internal static bool ijJJfGhYTASWaoVVwogg()
	{
		return f6s2qyhYcAYV2BuwFvaZ == null;
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationStepRegion
{
	[CompilerGenerated]
	private ElementId sPXnSqUvxO7 = ElementId.InvalidElementId;

	[CompilerGenerated]
	private double VyCnSgNHGau;

	[CompilerGenerated]
	private double I8BnSaLUdqj;

	[CompilerGenerated]
	private double gBvnSKLV1l6;

	[CompilerGenerated]
	private double X4gnSEQTaiJ;

	[CompilerGenerated]
	private double zF0nS4Sx9kO = 100.0;

	[CompilerGenerated]
	private double DpinSoO7hi8 = 100.0;

	[CompilerGenerated]
	private double NX6nSk353fH = 100.0;

	[CompilerGenerated]
	private double TTYnSAO67ub = 100.0;

	[CompilerGenerated]
	private double BvnnSF4Wf0a = 100.0;

	[CompilerGenerated]
	private List<(double, double)> W40nSY1xGkx = new List<(double, double)>();

	internal static object AIf0SxhYvXxbDRt4TfmJ;

	public ElementId ElementId
	{
		[CompilerGenerated]
		get
		{
			return sPXnSqUvxO7;
		}
		[CompilerGenerated]
		set
		{
			sPXnSqUvxO7 = value;
		}
	}

	public double MinXMm
	{
		[CompilerGenerated]
		get
		{
			return VyCnSgNHGau;
		}
		[CompilerGenerated]
		set
		{
			VyCnSgNHGau = value;
		}
	}

	public double MaxXMm
	{
		[CompilerGenerated]
		get
		{
			return I8BnSaLUdqj;
		}
		[CompilerGenerated]
		set
		{
			I8BnSaLUdqj = value;
		}
	}

	public double MinYMm
	{
		[CompilerGenerated]
		get
		{
			return gBvnSKLV1l6;
		}
		[CompilerGenerated]
		set
		{
			gBvnSKLV1l6 = value;
		}
	}

	public double MaxYMm
	{
		[CompilerGenerated]
		get
		{
			return X4gnSEQTaiJ;
		}
		[CompilerGenerated]
		set
		{
			X4gnSEQTaiJ = value;
		}
	}

	public double ThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return zF0nS4Sx9kO;
		}
		[CompilerGenerated]
		set
		{
			zF0nS4Sx9kO = value;
		}
	}

	public double OverhangLeftMm
	{
		[CompilerGenerated]
		get
		{
			return DpinSoO7hi8;
		}
		[CompilerGenerated]
		set
		{
			DpinSoO7hi8 = value;
		}
	}

	public double OverhangRightMm
	{
		[CompilerGenerated]
		get
		{
			return NX6nSk353fH;
		}
		[CompilerGenerated]
		set
		{
			NX6nSk353fH = value;
		}
	}

	public double OverhangBottomMm
	{
		[CompilerGenerated]
		get
		{
			return TTYnSAO67ub;
		}
		[CompilerGenerated]
		set
		{
			TTYnSAO67ub = value;
		}
	}

	public double OverhangTopMm
	{
		[CompilerGenerated]
		get
		{
			return BvnnSF4Wf0a;
		}
		[CompilerGenerated]
		set
		{
			BvnnSF4Wf0a = value;
		}
	}

	public List<(double X, double Y)> OutlineVertices
	{
		[CompilerGenerated]
		get
		{
			return W40nSY1xGkx;
		}
		[CompilerGenerated]
		set
		{
			W40nSY1xGkx = value;
		}
	}

	internal static bool q84R3PhYBRVVoxOqWLtY()
	{
		return AIf0SxhYvXxbDRt4TfmJ == null;
	}
}

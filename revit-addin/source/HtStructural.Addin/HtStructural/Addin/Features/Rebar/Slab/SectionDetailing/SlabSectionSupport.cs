using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Slab.SectionDetailing;

public class SlabSectionSupport
{
	[CompilerGenerated]
	private ElementId L8jiKJPy3nq;

	[CompilerGenerated]
	private double htBiKDIllMQ;

	[CompilerGenerated]
	private double HDyiKb8xtwg;

	[CompilerGenerated]
	private double kCbiKveICUs;

	[CompilerGenerated]
	private double EYTiKBwTypw;

	[CompilerGenerated]
	private Reference V2JiKGQRavP;

	[CompilerGenerated]
	private Reference rwSiKhb4KMa;

	internal static object vUTQtxQLWlOP5tRW3P5d;

	public ElementId ElementId
	{
		[CompilerGenerated]
		get
		{
			return L8jiKJPy3nq;
		}
		[CompilerGenerated]
		set
		{
			L8jiKJPy3nq = value;
		}
	}

	public double MinU
	{
		[CompilerGenerated]
		get
		{
			return htBiKDIllMQ;
		}
		[CompilerGenerated]
		set
		{
			htBiKDIllMQ = value;
		}
	}

	public double MaxU
	{
		[CompilerGenerated]
		get
		{
			return HDyiKb8xtwg;
		}
		[CompilerGenerated]
		set
		{
			HDyiKb8xtwg = value;
		}
	}

	public double CenterU => (MinU + MaxU) / 2.0;

	public double TopV
	{
		[CompilerGenerated]
		get
		{
			return kCbiKveICUs;
		}
		[CompilerGenerated]
		set
		{
			kCbiKveICUs = value;
		}
	}

	public double BottomV
	{
		[CompilerGenerated]
		get
		{
			return EYTiKBwTypw;
		}
		[CompilerGenerated]
		set
		{
			EYTiKBwTypw = value;
		}
	}

	public Reference LeftRef
	{
		[CompilerGenerated]
		get
		{
			return V2JiKGQRavP;
		}
		[CompilerGenerated]
		set
		{
			V2JiKGQRavP = value;
		}
	}

	public Reference RightRef
	{
		[CompilerGenerated]
		get
		{
			return rwSiKhb4KMa;
		}
		[CompilerGenerated]
		set
		{
			rwSiKhb4KMa = value;
		}
	}

	internal static bool AKBnDRQL8vB50mGAnqiD()
	{
		return vUTQtxQLWlOP5tRW3P5d == null;
	}
}

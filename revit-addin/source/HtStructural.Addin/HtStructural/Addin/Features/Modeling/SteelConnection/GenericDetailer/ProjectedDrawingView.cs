using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public class ProjectedDrawingView
{
	[CompilerGenerated]
	private DrawingViewDef KZSTcMe3ycN = new DrawingViewDef();

	[CompilerGenerated]
	private int CU1Tc9ahwjo;

	[CompilerGenerated]
	private readonly List<DrawingSegment> GoyTcxAeD49 = new List<DrawingSegment>();

	[CompilerGenerated]
	private readonly List<V2[]> p4ZTcmtiTJa = new List<V2[]>();

	[CompilerGenerated]
	private readonly List<List<V2>> LBxTcjo5i6q = new List<List<V2>>();

	[CompilerGenerated]
	private readonly List<V2[]> gLJTcNZGhic = new List<V2[]>();

	[CompilerGenerated]
	private readonly List<List<V2>> LsfTccLmuGn = new List<List<V2>>();

	[CompilerGenerated]
	private readonly List<V2[]> kvjTcTxIIwI = new List<V2[]>();

	[CompilerGenerated]
	private readonly List<V2[]> pMTTc3avkeh = new List<V2[]>();

	[CompilerGenerated]
	private readonly List<DrawingCircle> Tv5TcZwh2tr = new List<DrawingCircle>();

	[CompilerGenerated]
	private readonly List<V2[]> yToTcPe7let = new List<V2[]>();

	[CompilerGenerated]
	private readonly List<List<V2>> wEjTcRdrQjO = new List<List<V2>>();

	[CompilerGenerated]
	private readonly List<SectionCallout> tF7TcJYIIXm = new List<SectionCallout>();

	[CompilerGenerated]
	private readonly List<DrawingDimension> qYmTcDZOsWC = new List<DrawingDimension>();

	[CompilerGenerated]
	private readonly List<DrawingTag> fQhTcbauMWc = new List<DrawingTag>();

	[CompilerGenerated]
	private V2 IHPTcv6Gce4;

	[CompilerGenerated]
	private bool YtfTcBpoTTv;

	[CompilerGenerated]
	private readonly List<double[]> z6hTcGL5KEs = new List<double[]>();

	public double nZdTchQkt5i = double.MaxValue;

	public double c36TcwtgaPv = double.MaxValue;

	public double xSNTcQTaGqr = double.MinValue;

	public double F4HTc6yO3sm = double.MinValue;

	private static object pAON5DrMJucwrrI0snhi;

	public DrawingViewDef Def
	{
		[CompilerGenerated]
		get
		{
			return KZSTcMe3ycN;
		}
		[CompilerGenerated]
		set
		{
			KZSTcMe3ycN = value;
		}
	}

	public int ViewIndex
	{
		[CompilerGenerated]
		get
		{
			return CU1Tc9ahwjo;
		}
		[CompilerGenerated]
		set
		{
			CU1Tc9ahwjo = value;
		}
	}

	public List<DrawingSegment> Segments
	{
		[CompilerGenerated]
		get
		{
			return GoyTcxAeD49;
		}
	}

	public List<V2[]> HatchLines
	{
		[CompilerGenerated]
		get
		{
			return p4ZTcmtiTJa;
		}
	}

	public List<List<V2>> CutLoops
	{
		[CompilerGenerated]
		get
		{
			return LBxTcjo5i6q;
		}
	}

	public List<V2[]> CenterLines
	{
		[CompilerGenerated]
		get
		{
			return gLJTcNZGhic;
		}
	}

	public List<List<V2>> BreakLines
	{
		[CompilerGenerated]
		get
		{
			return LsfTccLmuGn;
		}
	}

	public List<V2[]> SymbolLines
	{
		[CompilerGenerated]
		get
		{
			return kvjTcTxIIwI;
		}
	}

	public List<V2[]> SymbolThinLines
	{
		[CompilerGenerated]
		get
		{
			return pMTTc3avkeh;
		}
	}

	public List<DrawingCircle> SymbolCircles
	{
		[CompilerGenerated]
		get
		{
			return Tv5TcZwh2tr;
		}
	}

	public List<V2[]> WeldLines
	{
		[CompilerGenerated]
		get
		{
			return yToTcPe7let;
		}
	}

	public List<List<V2>> WeldFills
	{
		[CompilerGenerated]
		get
		{
			return wEjTcRdrQjO;
		}
	}

	public List<SectionCallout> SectionCallouts
	{
		[CompilerGenerated]
		get
		{
			return tF7TcJYIIXm;
		}
	}

	public List<DrawingDimension> Dims
	{
		[CompilerGenerated]
		get
		{
			return qYmTcDZOsWC;
		}
	}

	public List<DrawingTag> Tags
	{
		[CompilerGenerated]
		get
		{
			return fQhTcbauMWc;
		}
	}

	public V2 JointCenter
	{
		[CompilerGenerated]
		get
		{
			return IHPTcv6Gce4;
		}
		[CompilerGenerated]
		set
		{
			IHPTcv6Gce4 = value;
		}
	}

	public bool HasJointCenter
	{
		[CompilerGenerated]
		get
		{
			return YtfTcBpoTTv;
		}
		[CompilerGenerated]
		set
		{
			YtfTcBpoTTv = value;
		}
	}

	public List<double[]> AssemblyObstacleBoxes
	{
		[CompilerGenerated]
		get
		{
			return z6hTcGL5KEs;
		}
	}

	public bool IsEmpty => nZdTchQkt5i > xSNTcQTaGqr;

	public double Width
	{
		get
		{
			if (!IsEmpty)
			{
				return xSNTcQTaGqr - nZdTchQkt5i;
			}
			return 0.0;
		}
	}

	public double Height
	{
		get
		{
			if (IsEmpty)
			{
				return 0.0;
			}
			return F4HTc6yO3sm - c36TcwtgaPv;
		}
	}

	public void cVUTclWkmDy(V2 v2_1)
	{
		if (!(v2_1.X >= nZdTchQkt5i))
		{
			nZdTchQkt5i = v2_1.X;
		}
		if (!(v2_1.Y >= c36TcwtgaPv))
		{
			c36TcwtgaPv = v2_1.Y;
		}
		if (!(v2_1.X <= xSNTcQTaGqr))
		{
			xSNTcQTaGqr = v2_1.X;
		}
		if (v2_1.Y > F4HTc6yO3sm)
		{
			F4HTc6yO3sm = v2_1.Y;
		}
	}

	internal static bool v7huVorMDJBYECbt70Xg()
	{
		return pAON5DrMJucwrrI0snhi == null;
	}
}

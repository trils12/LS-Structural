using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FemLoadArea
{
	[CompilerGenerated]
	private int I6ANGQBU8bX;

	[CompilerGenerated]
	private string Qs1NG6R5cWc = string.Empty;

	[CompilerGenerated]
	private List<HtVec> kMINGrWK9mO = new List<HtVec>();

	[CompilerGenerated]
	private string CBYNGXIrtkK = "OneWay";

	[CompilerGenerated]
	private HtVec yRtNG04gxXl = new HtVec(1.0, 0.0);

	[CompilerGenerated]
	private readonly Dictionary<string, double> f8QNG2fqH1q = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	[CompilerGenerated]
	private bool Vw1NGfNWG7w = true;

	private static object e3sQgp6og6ZbHi06IPP9;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return I6ANGQBU8bX;
		}
		[CompilerGenerated]
		set
		{
			I6ANGQBU8bX = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return Qs1NG6R5cWc;
		}
		[CompilerGenerated]
		set
		{
			Qs1NG6R5cWc = value;
		}
	}

	public List<HtVec> Boundary
	{
		[CompilerGenerated]
		get
		{
			return kMINGrWK9mO;
		}
		[CompilerGenerated]
		set
		{
			kMINGrWK9mO = value;
		}
	}

	public string DistributionType
	{
		[CompilerGenerated]
		get
		{
			return CBYNGXIrtkK;
		}
		[CompilerGenerated]
		set
		{
			CBYNGXIrtkK = value;
		}
	}

	public HtVec OneWayDirection
	{
		[CompilerGenerated]
		get
		{
			return yRtNG04gxXl;
		}
		[CompilerGenerated]
		set
		{
			yRtNG04gxXl = value;
		}
	}

	public Dictionary<string, double> CaseLoads
	{
		[CompilerGenerated]
		get
		{
			return f8QNG2fqH1q;
		}
	}

	public bool IsNormalLoad
	{
		[CompilerGenerated]
		get
		{
			return Vw1NGfNWG7w;
		}
		[CompilerGenerated]
		set
		{
			Vw1NGfNWG7w = value;
		}
	}

	public HtVec ARWNGhsWi4f()
	{
		if (Boundary != null && Boundary.Count >= 3)
		{
			HtVec htVec = Boundary[1] - Boundary[0];
			HtVec b = Boundary[2] - Boundary[0];
			HtVec htVec2 = htVec.Cross(b);
			if (htVec2.Length >= 1E-09)
			{
				return htVec2.Unit();
			}
			return new HtVec(0.0, 0.0, 1.0);
		}
		return new HtVec(0.0, 0.0, 1.0);
	}

	public double GLaNGwgkphO()
	{
		if (Boundary == null || Boundary.Count < 3)
		{
			return 0.0;
		}
		HtVec htVec = default;
		for (int i = 0; i < Boundary.Count; i++)
		{
			HtVec htVec2 = Boundary[i];
			HtVec b = Boundary[(i + 1) % Boundary.Count];
			htVec += htVec2.Cross(b);
		}
		return htVec.Length * 0.5;
	}

	internal static bool phKJ1X6oamRoq3wpQZoy()
	{
		return e3sQgp6og6ZbHi06IPP9 == null;
	}
}

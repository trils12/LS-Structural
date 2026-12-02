using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public sealed class TrussShopDrawingPayload
{
	[CompilerGenerated]
	private List<TrussNodeData> YoKlJ8UvRgc = new List<TrussNodeData>();

	[CompilerGenerated]
	private List<TrussMemberData> SEklJ5K12h1 = new List<TrussMemberData>();

	[CompilerGenerated]
	private string w4vlJuZhQLT;

	[CompilerGenerated]
	private double X0wlJ1lrSBG = 10.0;

	[CompilerGenerated]
	private double y1BlJ7paROw = 40.0;

	[CompilerGenerated]
	private double LLflJOEoXkp = 20.0;

	[CompilerGenerated]
	private double lt4lJqL3MJS = 150.0;

	[CompilerGenerated]
	private string bEelJgUuTmt;

	[CompilerGenerated]
	private GussetChordAttachment lQelJaINRhx;

	[CompilerGenerated]
	private double xy8lJKdOx4t = 15.0;

	[CompilerGenerated]
	private double EjslJEkKW4O = 15.0;

	[CompilerGenerated]
	private double OjmlJ4xkHSA;

	[CompilerGenerated]
	private Dictionary<int, GussetJointConfig> gIPlJoReZ1e;

	[CompilerGenerated]
	private TrussShopDrawingOptions hfElJkhnNlV = new TrussShopDrawingOptions();

	internal static object JJ1jX1Qh7gJ8s103BA0k;

	public List<TrussNodeData> Nodes
	{
		[CompilerGenerated]
		get
		{
			return YoKlJ8UvRgc;
		}
		[CompilerGenerated]
		set
		{
			YoKlJ8UvRgc = value;
		}
	}

	public List<TrussMemberData> Members
	{
		[CompilerGenerated]
		get
		{
			return SEklJ5K12h1;
		}
		[CompilerGenerated]
		set
		{
			SEklJ5K12h1 = value;
		}
	}

	public string TrussName
	{
		[CompilerGenerated]
		get
		{
			return w4vlJuZhQLT;
		}
		[CompilerGenerated]
		set
		{
			w4vlJuZhQLT = value;
		}
	}

	public double GussetPlateThickness
	{
		[CompilerGenerated]
		get
		{
			return X0wlJ1lrSBG;
		}
		[CompilerGenerated]
		set
		{
			X0wlJ1lrSBG = value;
		}
	}

	public double GussetMemberClearanceGap
	{
		[CompilerGenerated]
		get
		{
			return y1BlJ7paROw;
		}
		[CompilerGenerated]
		set
		{
			y1BlJ7paROw = value;
		}
	}

	public double GussetEdgeClearanceGap
	{
		[CompilerGenerated]
		get
		{
			return LLflJOEoXkp;
		}
		[CompilerGenerated]
		set
		{
			LLflJOEoXkp = value;
		}
	}

	public double GussetLapLength
	{
		[CompilerGenerated]
		get
		{
			return lt4lJqL3MJS;
		}
		[CompilerGenerated]
		set
		{
			lt4lJqL3MJS = value;
		}
	}

	public string GussetLayoutMode
	{
		[CompilerGenerated]
		get
		{
			return bEelJgUuTmt;
		}
		[CompilerGenerated]
		set
		{
			bEelJgUuTmt = value;
		}
	}

	public GussetChordAttachment GussetChordAttachment
	{
		[CompilerGenerated]
		get
		{
			return lQelJaINRhx;
		}
		[CompilerGenerated]
		set
		{
			lQelJaINRhx = value;
		}
	}

	public double GussetEdgeProtrusionTop
	{
		[CompilerGenerated]
		get
		{
			return xy8lJKdOx4t;
		}
		[CompilerGenerated]
		set
		{
			xy8lJKdOx4t = value;
		}
	}

	public double GussetEdgeProtrusionBottom
	{
		[CompilerGenerated]
		get
		{
			return EjslJEkKW4O;
		}
		[CompilerGenerated]
		set
		{
			EjslJEkKW4O = value;
		}
	}

	public double MemberExtensionMm
	{
		[CompilerGenerated]
		get
		{
			return OjmlJ4xkHSA;
		}
		[CompilerGenerated]
		set
		{
			OjmlJ4xkHSA = value;
		}
	}

	public Dictionary<int, GussetJointConfig> JointsCache
	{
		[CompilerGenerated]
		get
		{
			return gIPlJoReZ1e;
		}
		[CompilerGenerated]
		set
		{
			gIPlJoReZ1e = value;
		}
	}

	public TrussShopDrawingOptions Options
	{
		[CompilerGenerated]
		get
		{
			return hfElJkhnNlV;
		}
		[CompilerGenerated]
		set
		{
			hfElJkhnNlV = value;
		}
	}

	internal static bool fZ0MTpQhO5AyFM3m5JVd()
	{
		return JJ1jX1Qh7gJ8s103BA0k == null;
	}
}

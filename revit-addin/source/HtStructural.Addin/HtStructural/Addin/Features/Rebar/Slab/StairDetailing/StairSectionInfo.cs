using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public class StairSectionInfo : ObservableObject
{
	[CompilerGenerated]
	private int YnUHd5ZLWgK;

	[CompilerGenerated]
	private string GQaHduGCZ8d;

	[CompilerGenerated]
	private XYZ FEHHd1ycgFD;

	[CompilerGenerated]
	private XYZ URsHd7fArxs;

	[CompilerGenerated]
	private XYZ pqDHdODcfck;

	[CompilerGenerated]
	private XYZ u6nHdqIesDZ;

	[CompilerGenerated]
	private XYZ edUHdgIi6H1;

	[CompilerGenerated]
	private Plane VVjHda3ZD48;

	[CompilerGenerated]
	private List<Curve> DX7HdKUFJ9w = new List<Curve>();

	[CompilerGenerated]
	private List<Curve> l4xHdEaUarI = new List<Curve>();

	[CompilerGenerated]
	private double n3DHd4oV5bE = 1000.0;

	[CompilerGenerated]
	private XYZ NwbHdooSyhI;

	[CompilerGenerated]
	private XYZ D5eHdk7nWVD;

	[CompilerGenerated]
	private XYZ EwxHdAOm6qO;

	private bool G8SHdFv3ogo = true;

	[CompilerGenerated]
	private bool rtfHdYaqKYx = true;

	[CompilerGenerated]
	private bool DnkHddxjpiQ = true;

	[CompilerGenerated]
	private double? yZTHdpXF2np;

	[CompilerGenerated]
	private double? erJHdtMfEco;

	[CompilerGenerated]
	private bool VBWHdzjxLMx;

	[CompilerGenerated]
	private bool xNSHpVP12NS;

	[CompilerGenerated]
	private List<XYZ> GQsHpnRgky2 = new List<XYZ>();

	[CompilerGenerated]
	private List<XYZ> hCQHpsvUfhd;

	[CompilerGenerated]
	private bool AXiHpHwMYhe;

	[CompilerGenerated]
	private int p53HpUdlkuJ = -1;

	[CompilerGenerated]
	private int RptHpLArKJN;

	[CompilerGenerated]
	private double nvFHpCKeM33;

	[CompilerGenerated]
	private double I7ZHpi9F4UQ;

	[CompilerGenerated]
	private double MjcHpeXwNfR;

	[CompilerGenerated]
	private double khBHplaggBy;

	[CompilerGenerated]
	private double Kc5HpMlcGRh;

	[CompilerGenerated]
	private bool wSjHp9Cf9O3;

	[CompilerGenerated]
	private XYZ Aa4HpxdpB1X;

	[CompilerGenerated]
	private XYZ P7RHpmlB3SI;

	[CompilerGenerated]
	private XYZ uWsHpjA3eNf;

	internal static object vSdwgJwcik285pjtLgf2;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return YnUHd5ZLWgK;
		}
		[CompilerGenerated]
		set
		{
			YnUHd5ZLWgK = value;
		}
	}

	public string ViewName
	{
		[CompilerGenerated]
		get
		{
			return GQaHduGCZ8d;
		}
		[CompilerGenerated]
		set
		{
			GQaHduGCZ8d = value;
		}
	}

	public string Name => $"{ViewName} (Lần {Index + 1})";

	public string ShortName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(ViewName))
			{
				return ViewName.Replace(" (3-Seg)", "").Trim();
			}
			return $"Mặt cắt {Index + 1}";
		}
	}

	public XYZ PickedStartPoint
	{
		[CompilerGenerated]
		get
		{
			return FEHHd1ycgFD;
		}
		[CompilerGenerated]
		set
		{
			FEHHd1ycgFD = value;
		}
	}

	public XYZ PickedEndPoint
	{
		[CompilerGenerated]
		get
		{
			return URsHd7fArxs;
		}
		[CompilerGenerated]
		set
		{
			URsHd7fArxs = value;
		}
	}

	public XYZ ViewNormal
	{
		[CompilerGenerated]
		get
		{
			return pqDHdODcfck;
		}
		[CompilerGenerated]
		set
		{
			pqDHdODcfck = value;
		}
	}

	public XYZ ViewRight
	{
		[CompilerGenerated]
		get
		{
			return u6nHdqIesDZ;
		}
		[CompilerGenerated]
		set
		{
			u6nHdqIesDZ = value;
		}
	}

	public XYZ ViewUp
	{
		[CompilerGenerated]
		get
		{
			return edUHdgIi6H1;
		}
		[CompilerGenerated]
		set
		{
			edUHdgIi6H1 = value;
		}
	}

	public Plane CuttingPlane
	{
		[CompilerGenerated]
		get
		{
			return VVjHda3ZD48;
		}
		[CompilerGenerated]
		set
		{
			VVjHda3ZD48 = value;
		}
	}

	public List<Curve> Profiles
	{
		[CompilerGenerated]
		get
		{
			return DX7HdKUFJ9w;
		}
		[CompilerGenerated]
		set
		{
			DX7HdKUFJ9w = value;
		}
	}

	public List<Curve> SupportBeamProfiles
	{
		[CompilerGenerated]
		get
		{
			return l4xHdEaUarI;
		}
		[CompilerGenerated]
		set
		{
			l4xHdEaUarI = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return n3DHd4oV5bE;
		}
		[CompilerGenerated]
		set
		{
			n3DHd4oV5bE = value;
		}
	}

	public XYZ WidthCenterPoint
	{
		[CompilerGenerated]
		get
		{
			return NwbHdooSyhI;
		}
		[CompilerGenerated]
		set
		{
			NwbHdooSyhI = value;
		}
	}

	public XYZ WidthEdgeStart
	{
		[CompilerGenerated]
		get
		{
			return D5eHdk7nWVD;
		}
		[CompilerGenerated]
		set
		{
			D5eHdk7nWVD = value;
		}
	}

	public XYZ WidthEdgeEnd
	{
		[CompilerGenerated]
		get
		{
			return EwxHdAOm6qO;
		}
		[CompilerGenerated]
		set
		{
			EwxHdAOm6qO = value;
		}
	}

	public bool HasPickedWidth => WidthCenterPoint != null;

	public double? PickedWidth
	{
		get
		{
			if (HasPickedWidth)
			{
				return Width;
			}
			return null;
		}
	}

	public bool HasSupportAnchor
	{
		get
		{
			return G8SHdFv3ogo;
		}
		set
		{
			if (G8SHdFv3ogo != value)
			{
				G8SHdFv3ogo = value;
				OnPropertyChanged("HasSupportAnchor");
			}
		}
	}

	public bool HasStartSupportAnchor
	{
		[CompilerGenerated]
		get
		{
			return rtfHdYaqKYx;
		}
		[CompilerGenerated]
		set
		{
			rtfHdYaqKYx = value;
		}
	}

	public bool HasEndSupportAnchor
	{
		[CompilerGenerated]
		get
		{
			return DnkHddxjpiQ;
		}
		[CompilerGenerated]
		set
		{
			DnkHddxjpiQ = value;
		}
	}

	public double? StartSupportAnchorLengthMm
	{
		[CompilerGenerated]
		get
		{
			return yZTHdpXF2np;
		}
		[CompilerGenerated]
		set
		{
			yZTHdpXF2np = value;
		}
	}

	public double? EndSupportAnchorLengthMm
	{
		[CompilerGenerated]
		get
		{
			return erJHdtMfEco;
		}
		[CompilerGenerated]
		set
		{
			erJHdtMfEco = value;
		}
	}

	public bool StartAnchorVerticalDownOnly
	{
		[CompilerGenerated]
		get
		{
			return VBWHdzjxLMx;
		}
		[CompilerGenerated]
		set
		{
			VBWHdzjxLMx = value;
		}
	}

	public bool EndAnchorForceDown
	{
		[CompilerGenerated]
		get
		{
			return xNSHpVP12NS;
		}
		[CompilerGenerated]
		set
		{
			xNSHpVP12NS = value;
		}
	}

	public List<XYZ> PickedPoints
	{
		[CompilerGenerated]
		get
		{
			return GQsHpnRgky2;
		}
		[CompilerGenerated]
		set
		{
			GQsHpnRgky2 = value;
		}
	}

	public List<XYZ> TopPointsOverride
	{
		[CompilerGenerated]
		get
		{
			return hCQHpsvUfhd;
		}
		[CompilerGenerated]
		set
		{
			hCQHpsvUfhd = value;
		}
	}

	public bool IsZigzag
	{
		[CompilerGenerated]
		get
		{
			return AXiHpHwMYhe;
		}
		[CompilerGenerated]
		set
		{
			AXiHpHwMYhe = value;
		}
	}

	public int FlightFirstInterval
	{
		[CompilerGenerated]
		get
		{
			return p53HpUdlkuJ;
		}
		[CompilerGenerated]
		set
		{
			p53HpUdlkuJ = value;
		}
	}

	public int StepCount
	{
		[CompilerGenerated]
		get
		{
			return RptHpLArKJN;
		}
		[CompilerGenerated]
		set
		{
			RptHpLArKJN = value;
		}
	}

	public double StepTreadMm
	{
		[CompilerGenerated]
		get
		{
			return nvFHpCKeM33;
		}
		[CompilerGenerated]
		set
		{
			nvFHpCKeM33 = value;
		}
	}

	public double StepRiserMm
	{
		[CompilerGenerated]
		get
		{
			return I7ZHpi9F4UQ;
		}
		[CompilerGenerated]
		set
		{
			I7ZHpi9F4UQ = value;
		}
	}

	public double BaseElevationMm
	{
		[CompilerGenerated]
		get
		{
			return MjcHpeXwNfR;
		}
		[CompilerGenerated]
		set
		{
			MjcHpeXwNfR = value;
		}
	}

	public double ZigzagThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return khBHplaggBy;
		}
		[CompilerGenerated]
		set
		{
			khBHplaggBy = value;
		}
	}

	public double LandingDepthMm
	{
		[CompilerGenerated]
		get
		{
			return Kc5HpMlcGRh;
		}
		[CompilerGenerated]
		set
		{
			Kc5HpMlcGRh = value;
		}
	}

	public bool IsLastFlight
	{
		[CompilerGenerated]
		get
		{
			return wSjHp9Cf9O3;
		}
		[CompilerGenerated]
		set
		{
			wSjHp9Cf9O3 = value;
		}
	}

	public XYZ FlightOrigin
	{
		[CompilerGenerated]
		get
		{
			return Aa4HpxdpB1X;
		}
		[CompilerGenerated]
		set
		{
			Aa4HpxdpB1X = value;
		}
	}

	public XYZ FlightDirection
	{
		[CompilerGenerated]
		get
		{
			return P7RHpmlB3SI;
		}
		[CompilerGenerated]
		set
		{
			P7RHpmlB3SI = value;
		}
	}

	public XYZ FlightWidthVector
	{
		[CompilerGenerated]
		get
		{
			return uWsHpjA3eNf;
		}
		[CompilerGenerated]
		set
		{
			uWsHpjA3eNf = value;
		}
	}

	internal static bool yhTXBOwce7fi3MLeJX0U()
	{
		return vSdwgJwcik285pjtLgf2 == null;
	}
}

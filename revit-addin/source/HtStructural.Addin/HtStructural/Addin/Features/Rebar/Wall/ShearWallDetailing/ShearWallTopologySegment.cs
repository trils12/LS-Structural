using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public class ShearWallTopologySegment
{
	[CompilerGenerated]
	private int Qvun7hdVIWi;

	[CompilerGenerated]
	private ElementId N3gn7wtfdac;

	[CompilerGenerated]
	private XYZ nnEn7Q0EwPS;

	[CompilerGenerated]
	private XYZ WCNn76NIXJY;

	[CompilerGenerated]
	private XYZ NOrn7rHPkbD;

	[CompilerGenerated]
	private XYZ NDln7X5QSnx;

	[CompilerGenerated]
	private double Vxrn702LCXo;

	[CompilerGenerated]
	private double OKFn728HGX7;

	[CompilerGenerated]
	private double FpXn7ftBedC;

	[CompilerGenerated]
	private double xrLn7IwmwRF;

	[CompilerGenerated]
	private ShearWallTopologySegment CTsn7yLL3Jx;

	[CompilerGenerated]
	private ShearWallTopologySegment Tpxn7SofOkm;

	[CompilerGenerated]
	private List<ShearWallMidConnection> xAdn7W0yWYq = new List<ShearWallMidConnection>();

	[CompilerGenerated]
	private bool cbZn78vOjde = true;

	[CompilerGenerated]
	private bool PZrn750S7nM = true;

	[CompilerGenerated]
	private ShearWallSegment ftJn7uViXY2;

	[CompilerGenerated]
	private ShearWallStory PGSn71xyIQc;

	[CompilerGenerated]
	private double mpnn77xSRfq;

	[CompilerGenerated]
	private double J4Zn7Oav5YB;

	[CompilerGenerated]
	private double WrRn7qpsgos;

	[CompilerGenerated]
	private XYZ GfKn7gZujyc;

	[CompilerGenerated]
	private XYZ zQWn7adY1gg;

	[CompilerGenerated]
	private double J3tn7Kcb44O;

	[CompilerGenerated]
	private double oIqn7EPXVSW;

	[CompilerGenerated]
	private double mm4n74RZt7w;

	[CompilerGenerated]
	private double? FA6n7ogvyU9;

	[CompilerGenerated]
	private double? jVsn7ko5tNn;

	[CompilerGenerated]
	private double RPPn7AQkEqf;

	[CompilerGenerated]
	private int? Cqen7F6GPck;

	[CompilerGenerated]
	private int? aQHn7Yq9ODA;

	[CompilerGenerated]
	private int? P7en7d7KtQF;

	internal static object y7gN9rhdFicud1ldjb2n;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return Qvun7hdVIWi;
		}
		[CompilerGenerated]
		set
		{
			Qvun7hdVIWi = value;
		}
	}

	public ElementId WallId
	{
		[CompilerGenerated]
		get
		{
			return N3gn7wtfdac;
		}
		[CompilerGenerated]
		set
		{
			N3gn7wtfdac = value;
		}
	}

	public XYZ Start
	{
		[CompilerGenerated]
		get
		{
			return nnEn7Q0EwPS;
		}
		[CompilerGenerated]
		set
		{
			nnEn7Q0EwPS = value;
		}
	}

	public XYZ End
	{
		[CompilerGenerated]
		get
		{
			return WCNn76NIXJY;
		}
		[CompilerGenerated]
		set
		{
			WCNn76NIXJY = value;
		}
	}

	public XYZ Dir
	{
		[CompilerGenerated]
		get
		{
			return NOrn7rHPkbD;
		}
		[CompilerGenerated]
		set
		{
			NOrn7rHPkbD = value;
		}
	}

	public XYZ Norm
	{
		[CompilerGenerated]
		get
		{
			return NDln7X5QSnx;
		}
		[CompilerGenerated]
		set
		{
			NDln7X5QSnx = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return Vxrn702LCXo;
		}
		[CompilerGenerated]
		set
		{
			Vxrn702LCXo = value;
		}
	}

	public double Length
	{
		[CompilerGenerated]
		get
		{
			return OKFn728HGX7;
		}
		[CompilerGenerated]
		set
		{
			OKFn728HGX7 = value;
		}
	}

	public double BotZ
	{
		[CompilerGenerated]
		get
		{
			return FpXn7ftBedC;
		}
		[CompilerGenerated]
		set
		{
			FpXn7ftBedC = value;
		}
	}

	public double TopZ
	{
		[CompilerGenerated]
		get
		{
			return xrLn7IwmwRF;
		}
		[CompilerGenerated]
		set
		{
			xrLn7IwmwRF = value;
		}
	}

	public ShearWallTopologySegment ConnStart
	{
		[CompilerGenerated]
		get
		{
			return CTsn7yLL3Jx;
		}
		[CompilerGenerated]
		set
		{
			CTsn7yLL3Jx = value;
		}
	}

	public ShearWallTopologySegment ConnEnd
	{
		[CompilerGenerated]
		get
		{
			return Tpxn7SofOkm;
		}
		[CompilerGenerated]
		set
		{
			Tpxn7SofOkm = value;
		}
	}

	public List<ShearWallMidConnection> MidConns
	{
		[CompilerGenerated]
		get
		{
			return xAdn7W0yWYq;
		}
		[CompilerGenerated]
		set
		{
			xAdn7W0yWYq = value;
		}
	}

	public bool IsBottom
	{
		[CompilerGenerated]
		get
		{
			return cbZn78vOjde;
		}
		[CompilerGenerated]
		set
		{
			cbZn78vOjde = value;
		}
	}

	public bool IsTop
	{
		[CompilerGenerated]
		get
		{
			return PZrn750S7nM;
		}
		[CompilerGenerated]
		set
		{
			PZrn750S7nM = value;
		}
	}

	public ShearWallSegment Segment
	{
		[CompilerGenerated]
		get
		{
			return ftJn7uViXY2;
		}
		[CompilerGenerated]
		set
		{
			ftJn7uViXY2 = value;
		}
	}

	public ShearWallStory Story
	{
		[CompilerGenerated]
		get
		{
			return PGSn71xyIQc;
		}
		[CompilerGenerated]
		set
		{
			PGSn71xyIQc = value;
		}
	}

	public double ExtStart
	{
		[CompilerGenerated]
		get
		{
			return mpnn77xSRfq;
		}
		[CompilerGenerated]
		set
		{
			mpnn77xSRfq = value;
		}
	}

	public double ExtEnd
	{
		[CompilerGenerated]
		get
		{
			return J4Zn7Oav5YB;
		}
		[CompilerGenerated]
		set
		{
			J4Zn7Oav5YB = value;
		}
	}

	public double PhysLength
	{
		[CompilerGenerated]
		get
		{
			return WrRn7qpsgos;
		}
		[CompilerGenerated]
		set
		{
			WrRn7qpsgos = value;
		}
	}

	public XYZ PhysStart
	{
		[CompilerGenerated]
		get
		{
			return GfKn7gZujyc;
		}
		[CompilerGenerated]
		set
		{
			GfKn7gZujyc = value;
		}
	}

	public XYZ PhysEnd
	{
		[CompilerGenerated]
		get
		{
			return zQWn7adY1gg;
		}
		[CompilerGenerated]
		set
		{
			zQWn7adY1gg = value;
		}
	}

	public double LcStart
	{
		[CompilerGenerated]
		get
		{
			return J3tn7Kcb44O;
		}
		[CompilerGenerated]
		set
		{
			J3tn7Kcb44O = value;
		}
	}

	public double LcEnd
	{
		[CompilerGenerated]
		get
		{
			return oIqn7EPXVSW;
		}
		[CompilerGenerated]
		set
		{
			oIqn7EPXVSW = value;
		}
	}

	public double LcFixed
	{
		[CompilerGenerated]
		get
		{
			return mm4n74RZt7w;
		}
		[CompilerGenerated]
		set
		{
			mm4n74RZt7w = value;
		}
	}

	public double? LcMidLeft
	{
		[CompilerGenerated]
		get
		{
			return FA6n7ogvyU9;
		}
		[CompilerGenerated]
		set
		{
			FA6n7ogvyU9 = value;
		}
	}

	public double? LcMidRight
	{
		[CompilerGenerated]
		get
		{
			return jVsn7ko5tNn;
		}
		[CompilerGenerated]
		set
		{
			jVsn7ko5tNn = value;
		}
	}

	public double ClearLength
	{
		[CompilerGenerated]
		get
		{
			return RPPn7AQkEqf;
		}
		[CompilerGenerated]
		set
		{
			RPPn7AQkEqf = value;
		}
	}

	public int? CustomBdVertCountStart
	{
		[CompilerGenerated]
		get
		{
			return Cqen7F6GPck;
		}
		[CompilerGenerated]
		set
		{
			Cqen7F6GPck = value;
		}
	}

	public int? CustomBdVertCountEnd
	{
		[CompilerGenerated]
		get
		{
			return aQHn7Yq9ODA;
		}
		[CompilerGenerated]
		set
		{
			aQHn7Yq9ODA = value;
		}
	}

	public int? CustomBdVertCountMid
	{
		[CompilerGenerated]
		get
		{
			return P7en7d7KtQF;
		}
		[CompilerGenerated]
		set
		{
			P7en7d7KtQF = value;
		}
	}

	internal static bool m342PQhdYrEH5QjrunGv()
	{
		return y7gN9rhdFicud1ldjb2n == null;
	}
}

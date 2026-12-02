using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

public class SlabDetailingSlab : ObservableObject
{
	private string Gnsn8gl8n2G = "S1";

	[CompilerGenerated]
	private string ysJn8adw6Ro = "";

	[CompilerGenerated]
	private double DmSn8KvhqRK;

	[CompilerGenerated]
	private List<ElementId> iL3n8EgaT0R = new List<ElementId>();

	[CompilerGenerated]
	private double c1kn84Zhvwy;

	[CompilerGenerated]
	private double GSWn8o2E3PU;

	[CompilerGenerated]
	private double ijsn8kLMff5;

	[CompilerGenerated]
	private XYZ BZUn8AS6Vfc;

	private double wR3n8F9J6UY;

	[CompilerGenerated]
	private List<(double, double)> cPZn8YxrZ7L = new List<(double, double)>();

	[CompilerGenerated]
	private List<List<(double, double)>> smdn8dsKW8j = new List<List<(double, double)>>();

	[CompilerGenerated]
	private List<SlabCoverageRegion> LDjn8pSixMS = new List<SlabCoverageRegion>();

	[CompilerGenerated]
	private ObservableCollection<SlabPanel> f60n8tFGrL7 = new ObservableCollection<SlabPanel>();

	[CompilerGenerated]
	private List<List<(double, double)>> WIln8znCV3v = new List<List<(double, double)>>();

	[CompilerGenerated]
	private List<List<(double, double)>> FXOn5VcOyyx = new List<List<(double, double)>>();

	[CompilerGenerated]
	private List<List<(double, double)>> oJBn5nXpnev = new List<List<(double, double)>>();

	[CompilerGenerated]
	private List<List<(double, double)>> IYXn5stv3pC = new List<List<(double, double)>>();

	[CompilerGenerated]
	private List<List<(double, double)>> E0on5HCjypd = new List<List<(double, double)>>();

	[CompilerGenerated]
	private double TuBn5UZUQLR;

	[CompilerGenerated]
	private List<SlabTopRebarZone> sJOn5LYPf00 = new List<SlabTopRebarZone>();

	[CompilerGenerated]
	private List<SlabZoneJoinRange> m18n5CFfyEk = new List<SlabZoneJoinRange>();

	[CompilerGenerated]
	private List<SlabRebarZoneRange> OZdn5iFWnQ3 = new List<SlabRebarZoneRange>();

	[CompilerGenerated]
	private List<SlabGridLine> oBKn5edklto = new List<SlabGridLine>();

	[CompilerGenerated]
	private ObservableCollection<SlabRebarSetItem> z8Zn5l0etXR = new ObservableCollection<SlabRebarSetItem>();

	private double PUen5MMAmIc = 20.0;

	private double NrFn59sbHLt = 15.0;

	private double DTfn5xqTf4Z = 15.0;

	private double pK3n5mgj6Zb = 15.0;

	private string uBdn5jsAN30 = "L/4";

	private double wTLn5Nhafre = 50.0;

	private double zdRn5cqkJns = 800.0;

	private double fOtn5TriUHx = 150.0;

	private double OiBn53py65h = 100.0;

	private bool o0Yn5ZfBjVW = true;

	private bool ByQn5P4FvqV;

	private bool BFCn5RnsxAn;

	private bool U9tn5J59Aj0;

	private bool idqn5Du0jlf;

	private bool OJ7n5bQ4m91;

	private string OA8n5vePJKu = "None";

	private bool hMSn5B8iD9l;

	private string Cb7n5GBsBJp = "None";

	private bool p1Cn5hUyC18 = true;

	private bool GQTn5wP6xSw;

	private bool YPon5Q8PrMS = true;

	private string fXpn565wL8k = "D6";

	private double GSfn5roYdmK = 300.0;

	private bool XbOn5XcoEKO;

	private string Umrn50QTpLt = "D10";

	private double dUUn52POTlu = 1000.0;

	private double wW5n5fxhaSK = 1000.0;

	private double Aykn5I4KrwR = 200.0;

	private bool h3Nn5yW5tPJ;

	private double rCjn5SmkPiE = 1000.0;

	private double Vy4n5WQ4jFO = 100.0;

	internal static object Jp1N14hds69MFSgrsvSo;

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return ysJn8adw6Ro;
		}
		[CompilerGenerated]
		set
		{
			ysJn8adw6Ro = value;
		}
	}

	public double LevelElevation
	{
		[CompilerGenerated]
		get
		{
			return DmSn8KvhqRK;
		}
		[CompilerGenerated]
		set
		{
			DmSn8KvhqRK = value;
		}
	}

	public string Mark
	{
		get
		{
			return Gnsn8gl8n2G;
		}
		set
		{
			Gnsn8gl8n2G = value;
			OnPropertyChanged("Mark");
		}
	}

	public List<ElementId> SlabElementIds
	{
		[CompilerGenerated]
		get
		{
			return iL3n8EgaT0R;
		}
		[CompilerGenerated]
		set
		{
			iL3n8EgaT0R = value;
		}
	}

	public double Length
	{
		[CompilerGenerated]
		get
		{
			return c1kn84Zhvwy;
		}
		[CompilerGenerated]
		set
		{
			c1kn84Zhvwy = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return GSWn8o2E3PU;
		}
		[CompilerGenerated]
		set
		{
			GSWn8o2E3PU = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return ijsn8kLMff5;
		}
		[CompilerGenerated]
		set
		{
			ijsn8kLMff5 = value;
		}
	}

	public XYZ BasePoint
	{
		[CompilerGenerated]
		get
		{
			return BZUn8AS6Vfc;
		}
		[CompilerGenerated]
		set
		{
			BZUn8AS6Vfc = value;
		}
	}

	public double AxisAngle
	{
		get
		{
			return wR3n8F9J6UY;
		}
		set
		{
			wR3n8F9J6UY = value;
			OnPropertyChanged("AxisAngle");
			OnPropertyChanged("AxisAngleDeg");
		}
	}

	public double AxisAngleDeg => AxisAngle * 180.0 / Math.PI;

	public List<(double X, double Y)> BoundaryVertices
	{
		[CompilerGenerated]
		get
		{
			return cPZn8YxrZ7L;
		}
		[CompilerGenerated]
		set
		{
			cPZn8YxrZ7L = value;
		}
	}

	public List<List<(double X, double Y)>> BoundaryLoops
	{
		[CompilerGenerated]
		get
		{
			return smdn8dsKW8j;
		}
		[CompilerGenerated]
		set
		{
			smdn8dsKW8j = value;
		}
	}

	public List<SlabCoverageRegion> SlabCoverageRegions
	{
		[CompilerGenerated]
		get
		{
			return LDjn8pSixMS;
		}
		[CompilerGenerated]
		set
		{
			LDjn8pSixMS = value;
		}
	}

	public ObservableCollection<SlabPanel> Panels
	{
		[CompilerGenerated]
		get
		{
			return f60n8tFGrL7;
		}
		[CompilerGenerated]
		set
		{
			f60n8tFGrL7 = value;
		}
	}

	public List<List<(double X, double Y)>> BeamGeometries
	{
		[CompilerGenerated]
		get
		{
			return WIln8znCV3v;
		}
		[CompilerGenerated]
		set
		{
			WIln8znCV3v = value;
		}
	}

	public List<List<(double X, double Y)>> ColumnGeometries
	{
		[CompilerGenerated]
		get
		{
			return FXOn5VcOyyx;
		}
		[CompilerGenerated]
		set
		{
			FXOn5VcOyyx = value;
		}
	}

	public List<List<(double X, double Y)>> WallGeometries
	{
		[CompilerGenerated]
		get
		{
			return oJBn5nXpnev;
		}
		[CompilerGenerated]
		set
		{
			oJBn5nXpnev = value;
		}
	}

	public List<List<(double X, double Y)>> HoleVertices
	{
		[CompilerGenerated]
		get
		{
			return IYXn5stv3pC;
		}
		[CompilerGenerated]
		set
		{
			IYXn5stv3pC = value;
		}
	}

	public List<List<(double X, double Y)>> IgnoredOpeningVertices
	{
		[CompilerGenerated]
		get
		{
			return E0on5HCjypd;
		}
		[CompilerGenerated]
		set
		{
			E0on5HCjypd = value;
		}
	}

	public double ReferenceElevationTop
	{
		[CompilerGenerated]
		get
		{
			return TuBn5UZUQLR;
		}
		[CompilerGenerated]
		set
		{
			TuBn5UZUQLR = value;
		}
	}

	public List<SlabTopRebarZone> TopRebarZones
	{
		[CompilerGenerated]
		get
		{
			return sJOn5LYPf00;
		}
		[CompilerGenerated]
		set
		{
			sJOn5LYPf00 = value;
		}
	}

	public List<SlabZoneJoinRange> ZoneJoins
	{
		[CompilerGenerated]
		get
		{
			return m18n5CFfyEk;
		}
		[CompilerGenerated]
		set
		{
			m18n5CFfyEk = value;
		}
	}

	public List<SlabRebarZoneRange> RebarZoneExclusions
	{
		[CompilerGenerated]
		get
		{
			return OZdn5iFWnQ3;
		}
		[CompilerGenerated]
		set
		{
			OZdn5iFWnQ3 = value;
		}
	}

	public List<SlabGridLine> Grids
	{
		[CompilerGenerated]
		get
		{
			return oBKn5edklto;
		}
		[CompilerGenerated]
		set
		{
			oBKn5edklto = value;
		}
	}

	public ObservableCollection<SlabRebarSetItem> RebarSets
	{
		[CompilerGenerated]
		get
		{
			return z8Zn5l0etXR;
		}
		[CompilerGenerated]
		set
		{
			z8Zn5l0etXR = value;
		}
	}

	public double Cover
	{
		get
		{
			return PUen5MMAmIc;
		}
		set
		{
			PUen5MMAmIc = value;
			OnPropertyChanged("Cover");
		}
	}

	public double CoverTop
	{
		get
		{
			return NrFn59sbHLt;
		}
		set
		{
			NrFn59sbHLt = value;
			OnPropertyChanged("CoverTop");
			OnPropertyChanged("EffectiveCoverTop");
		}
	}

	public double CoverBottom
	{
		get
		{
			return DTfn5xqTf4Z;
		}
		set
		{
			DTfn5xqTf4Z = value;
			OnPropertyChanged("CoverBottom");
			OnPropertyChanged("EffectiveCoverBottom");
		}
	}

	public double CoverAnchor
	{
		get
		{
			return pK3n5mgj6Zb;
		}
		set
		{
			pK3n5mgj6Zb = value;
			OnPropertyChanged("CoverAnchor");
			OnPropertyChanged("EffectiveCoverAnchor");
		}
	}

	public double EffectiveCoverTop => Math.Max(0.0, NrFn59sbHLt);

	public double EffectiveCoverBottom => Math.Max(0.0, DTfn5xqTf4Z);

	public double EffectiveCoverAnchor => Math.Max(0.0, pK3n5mgj6Zb);

	public string HatLengthFactor
	{
		get
		{
			return uBdn5jsAN30;
		}
		set
		{
			uBdn5jsAN30 = value;
			OnPropertyChanged("HatLengthFactor");
		}
	}

	public double L4Rounding
	{
		get
		{
			return wTLn5Nhafre;
		}
		set
		{
			wTLn5Nhafre = value;
			OnPropertyChanged("L4Rounding");
		}
	}

	public double MinHatSpan
	{
		get
		{
			return zdRn5cqkJns;
		}
		set
		{
			zdRn5cqkJns = value;
			OnPropertyChanged("MinHatSpan");
		}
	}

	public double BendLengthA
	{
		get
		{
			return fOtn5TriUHx;
		}
		set
		{
			fOtn5TriUHx = value;
			OnPropertyChanged("BendLengthA");
		}
	}

	public double BendLengthB
	{
		get
		{
			return OiBn53py65h;
		}
		set
		{
			OiBn53py65h = value;
			OnPropertyChanged("BendLengthB");
		}
	}

	public bool IsCreateBottom
	{
		get
		{
			return o0Yn5ZfBjVW;
		}
		set
		{
			o0Yn5ZfBjVW = value;
			OnPropertyChanged("IsCreateBottom");
		}
	}

	public bool IsCreateTop
	{
		get
		{
			return ByQn5P4FvqV;
		}
		set
		{
			ByQn5P4FvqV = value;
			OnPropertyChanged("IsCreateTop");
		}
	}

	public bool IsInvertBottom
	{
		get
		{
			return BFCn5RnsxAn;
		}
		set
		{
			BFCn5RnsxAn = value;
			OnPropertyChanged("IsInvertBottom");
		}
	}

	public bool IsInvertTop
	{
		get
		{
			return U9tn5J59Aj0;
		}
		set
		{
			U9tn5J59Aj0 = value;
			OnPropertyChanged("IsInvertTop");
		}
	}

	public bool IsCreateBottomHook
	{
		get
		{
			return idqn5Du0jlf;
		}
		set
		{
			idqn5Du0jlf = value;
			OnPropertyChanged("IsCreateBottomHook");
		}
	}

	public bool UseVaryingConstraints
	{
		get
		{
			return OJ7n5bQ4m91;
		}
		set
		{
			OJ7n5bQ4m91 = value;
			OnPropertyChanged("UseVaryingConstraints");
		}
	}

	public string BottomHookType
	{
		get
		{
			return OA8n5vePJKu;
		}
		set
		{
			OA8n5vePJKu = value;
			OnPropertyChanged("BottomHookType");
		}
	}

	public bool IsCreateTopHook
	{
		get
		{
			return hMSn5B8iD9l;
		}
		set
		{
			hMSn5B8iD9l = value;
			OnPropertyChanged("IsCreateTopHook");
		}
	}

	public string TopHookType
	{
		get
		{
			return Cb7n5GBsBJp;
		}
		set
		{
			Cb7n5GBsBJp = value;
			OnPropertyChanged("TopHookType");
		}
	}

	public bool IsCreateTopAdd
	{
		get
		{
			return p1Cn5hUyC18;
		}
		set
		{
			p1Cn5hUyC18 = value;
			OnPropertyChanged("IsCreateTopAdd");
		}
	}

	public bool ExtendTopAddToCantileverBoundary
	{
		get
		{
			return GQTn5wP6xSw;
		}
		set
		{
			GQTn5wP6xSw = value;
			OnPropertyChanged("ExtendTopAddToCantileverBoundary");
		}
	}

	public bool IsCreateTopAddDistribution
	{
		get
		{
			return YPon5Q8PrMS;
		}
		set
		{
			YPon5Q8PrMS = value;
			OnPropertyChanged("IsCreateTopAddDistribution");
		}
	}

	public string TopAddDistributionDiameter
	{
		get
		{
			return fXpn565wL8k;
		}
		set
		{
			fXpn565wL8k = value;
			OnPropertyChanged("TopAddDistributionDiameter");
		}
	}

	public double TopAddDistributionSpacing
	{
		get
		{
			return GSfn5roYdmK;
		}
		set
		{
			GSfn5roYdmK = value;
			OnPropertyChanged("TopAddDistributionSpacing");
		}
	}

	public bool IsCreateSpacer
	{
		get
		{
			return XbOn5XcoEKO;
		}
		set
		{
			XbOn5XcoEKO = value;
			OnPropertyChanged("IsCreateSpacer");
		}
	}

	public string SpacerDiameter
	{
		get
		{
			return Umrn50QTpLt;
		}
		set
		{
			Umrn50QTpLt = value;
			OnPropertyChanged("SpacerDiameter");
		}
	}

	public double SpacerSpacingX
	{
		get
		{
			return dUUn52POTlu;
		}
		set
		{
			dUUn52POTlu = value;
			OnPropertyChanged("SpacerSpacingX");
		}
	}

	public double SpacerSpacingY
	{
		get
		{
			return wW5n5fxhaSK;
		}
		set
		{
			wW5n5fxhaSK = value;
			OnPropertyChanged("SpacerSpacingY");
		}
	}

	public double SpacerHookLength
	{
		get
		{
			return Aykn5I4KrwR;
		}
		set
		{
			Aykn5I4KrwR = value;
			OnPropertyChanged("SpacerHookLength");
		}
	}

	public bool IgnoreSmallHoles
	{
		get
		{
			return h3Nn5yW5tPJ;
		}
		set
		{
			h3Nn5yW5tPJ = value;
			OnPropertyChanged("IgnoreSmallHoles");
		}
	}

	public double SmallHoleThreshold
	{
		get
		{
			return rCjn5SmkPiE;
		}
		set
		{
			rCjn5SmkPiE = value;
			OnPropertyChanged("SmallHoleThreshold");
		}
	}

	public double SplitThreshold
	{
		get
		{
			return Vy4n5WQ4jFO;
		}
		set
		{
			Vy4n5WQ4jFO = value;
			OnPropertyChanged("SplitThreshold");
		}
	}

	public string DisplayName => $"[{LevelName}] {Mark} ({Length:F0}x{Width:F0}x{Thickness:F0})";

	public void Wlsn8Wl6STY(double double_20)
	{
		double num = double_20 - AxisAngle;
		if (!(Math.Abs(num) >= 1E-09))
		{
			return;
		}
		double yVo3VW4FPTK = Math.Cos(0.0 - num);
		double zBK3V84uRDB = Math.Sin(0.0 - num);
		HashSet<List<(double, double)>> b8M3V5QAkOo = new HashSet<List<(double, double)>>(new PolygonPointListComparer());
		J2On8OOH32Z(BoundaryVertices);
		t9Qn8qccQjU(BoundaryLoops);
		t9Qn8qccQjU(BeamGeometries);
		t9Qn8qccQjU(ColumnGeometries);
		t9Qn8qccQjU(WallGeometries);
		t9Qn8qccQjU(HoleVertices);
		t9Qn8qccQjU(IgnoredOpeningVertices);
		foreach (SlabPanel panel in Panels)
		{
			J2On8OOH32Z(panel.BoundaryVertices);
			t9Qn8qccQjU(panel.HoleVertices);
		}
		foreach (SlabCoverageRegion slabCoverageRegion in SlabCoverageRegions)
		{
			J2On8OOH32Z(slabCoverageRegion.BoundaryVertices);
			t9Qn8qccQjU(slabCoverageRegion.HoleVertices);
		}
		foreach (SlabGridLine grid in Grids)
		{
			(double, double) tuple = aaMn87NrqEx((grid.X1, grid.Y1));
			(double, double) tuple2 = aaMn87NrqEx((grid.X2, grid.Y2));
			(grid.X1, grid.Y1) = tuple;
			(grid.X2, grid.Y2) = tuple2;
		}
		TopRebarZones.Clear();
		AxisAngle = double_20;
		void J2On8OOH32Z(List<(double, double)> list_13)
		{
			if (list_13 != null && b8M3V5QAkOo.Add(list_13))
			{
				for (int i = 0; i < list_13.Count; i++)
				{
					list_13[i] = aaMn87NrqEx(list_13[i]);
				}
			}
		}
		(double, double) aaMn87NrqEx((double, double) valueTuple_0)
		{
			return (valueTuple_0.Item1 * yVo3VW4FPTK - valueTuple_0.Item2 * zBK3V84uRDB, valueTuple_0.Item1 * zBK3V84uRDB + valueTuple_0.Item2 * yVo3VW4FPTK);
		}
		void t9Qn8qccQjU(List<List<(double, double)>> list_13)
		{
			if (list_13 != null)
			{
				foreach (List<(double, double)> item in list_13)
				{
					J2On8OOH32Z(item);
				}
			}
		}
	}

	public XYZ lbXn88UwEAo(double double_20, double double_21, double double_22)
	{
		double num = Math.Cos(AxisAngle);
		double num2 = Math.Sin(AxisAngle);
		double num3 = double_20 / 304.8;
		double num4 = double_21 / 304.8;
		return new XYZ(BasePoint.X + num3 * num - num4 * num2, BasePoint.Y + num3 * num2 + num4 * num, double_22);
	}

	public Transform t96n85AHCRi()
	{
		return Transform.CreateRotationAtPoint(XYZ.BasisZ, AxisAngle, BasePoint);
	}

	public double XWYn8u0PXEB(bool bool_12)
	{
		return EffectiveCoverAnchor;
	}

	public double Gkqn81m2wdY(bool bool_12)
	{
		return EffectiveCoverAnchor;
	}

	internal static bool NdBLDlhdHSHHvfs9GRGb()
	{
		return Jp1N14hds69MFSgrsvSo == null;
	}
}

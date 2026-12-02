using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamSpanModel : ObservableObject
{
	[CompilerGenerated]
	private int hnXnbUwtuiM;

	[CompilerGenerated]
	private Element wLJnbLCQsDB;

	[CompilerGenerated]
	private XYZ PofnbCbm0TF;

	[CompilerGenerated]
	private XYZ rSVnbiIVW6r;

	[CompilerGenerated]
	private string dHTnbeX0mbA = "";

	[CompilerGenerated]
	private double rdnnblnFMSk;

	[CompilerGenerated]
	private double hyTnbMZrdqK;

	[CompilerGenerated]
	private double Ragnb93tEvq;

	[CompilerGenerated]
	private double gJAnbxMqf1I;

	[CompilerGenerated]
	private double yNDnbmkY9wK;

	[CompilerGenerated]
	private double eQQnbjlq1rA;

	[CompilerGenerated]
	private BeamDetailSupportType KLZnbNAQGlV;

	[CompilerGenerated]
	private BeamDetailSupportType onhnbc81guO;

	[CompilerGenerated]
	private double hvinbTgYqMj;

	[CompilerGenerated]
	private double lKnnb3gGyMa;

	[CompilerGenerated]
	private double UJ9nbZ8hTNd;

	[CompilerGenerated]
	private double xJgnbPhhGLK;

	[CompilerGenerated]
	private double EP9nbRMmD5q;

	[CompilerGenerated]
	private double BDrnbJMuPu1;

	[CompilerGenerated]
	private double S9ynbDartNG;

	[CompilerGenerated]
	private double FFZnbb7sIoF;

	[CompilerGenerated]
	private double Deinbvs5kIc;

	[CompilerGenerated]
	private double gZenbBFE9u5;

	[CompilerGenerated]
	private double d0EnbGKw5ib;

	[CompilerGenerated]
	private double qybnbhhbpTH;

	[CompilerGenerated]
	private double RwEnbwLU1cA;

	[CompilerGenerated]
	private List<Element> QnBnbQhsfdP = new List<Element>();

	[CompilerGenerated]
	private List<BeamSectionChangePoint> Ifunb6RY7XH = new List<BeamSectionChangePoint>();

	[CompilerGenerated]
	private List<BeamDropInfo> oFAnbrbapBx = new List<BeamDropInfo>();

	[CompilerGenerated]
	private bool OdWnbXDBC9M;

	[CompilerGenerated]
	private bool c25nb0tjRkE;

	[CompilerGenerated]
	private double EtCnb21SYPW;

	[CompilerGenerated]
	private double Qs9nbffvdQY;

	[CompilerGenerated]
	private XYZ TndnbIK81mV;

	[CompilerGenerated]
	private List<XYZ> IKFnbynWedP = new List<XYZ>();

	[CompilerGenerated]
	private List<Curve> qQynbSvww6H = new List<Curve>();

	internal static object tjA29ohkhhXIwcMhLaDK;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return hnXnbUwtuiM;
		}
		[CompilerGenerated]
		set
		{
			hnXnbUwtuiM = value;
		}
	}

	public Element BeamElement
	{
		[CompilerGenerated]
		get
		{
			return wLJnbLCQsDB;
		}
		[CompilerGenerated]
		set
		{
			wLJnbLCQsDB = value;
		}
	}

	public XYZ StartPoint
	{
		[CompilerGenerated]
		get
		{
			return PofnbCbm0TF;
		}
		[CompilerGenerated]
		set
		{
			PofnbCbm0TF = value;
		}
	}

	public XYZ EndPoint
	{
		[CompilerGenerated]
		get
		{
			return rSVnbiIVW6r;
		}
		[CompilerGenerated]
		set
		{
			rSVnbiIVW6r = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return dHTnbeX0mbA;
		}
		[CompilerGenerated]
		set
		{
			dHTnbeX0mbA = value;
		}
	}

	public double LeftSupportWidth
	{
		[CompilerGenerated]
		get
		{
			return rdnnblnFMSk;
		}
		[CompilerGenerated]
		set
		{
			rdnnblnFMSk = value;
		}
	}

	public double RightSupportWidth
	{
		[CompilerGenerated]
		get
		{
			return hyTnbMZrdqK;
		}
		[CompilerGenerated]
		set
		{
			hyTnbMZrdqK = value;
		}
	}

	public double LeftSupportHeight
	{
		[CompilerGenerated]
		get
		{
			return Ragnb93tEvq;
		}
		[CompilerGenerated]
		set
		{
			Ragnb93tEvq = value;
		}
	}

	public double RightSupportHeight
	{
		[CompilerGenerated]
		get
		{
			return gJAnbxMqf1I;
		}
		[CompilerGenerated]
		set
		{
			gJAnbxMqf1I = value;
		}
	}

	public double DrawLeftSupportWidth
	{
		[CompilerGenerated]
		get
		{
			return yNDnbmkY9wK;
		}
		[CompilerGenerated]
		set
		{
			yNDnbmkY9wK = value;
		}
	}

	public double DrawRightSupportWidth
	{
		[CompilerGenerated]
		get
		{
			return eQQnbjlq1rA;
		}
		[CompilerGenerated]
		set
		{
			eQQnbjlq1rA = value;
		}
	}

	public BeamDetailSupportType LeftSupportType
	{
		[CompilerGenerated]
		get
		{
			return KLZnbNAQGlV;
		}
		[CompilerGenerated]
		set
		{
			KLZnbNAQGlV = value;
		}
	}

	public BeamDetailSupportType RightSupportType
	{
		[CompilerGenerated]
		get
		{
			return onhnbc81guO;
		}
		[CompilerGenerated]
		set
		{
			onhnbc81guO = value;
		}
	}

	public double LeftTopColumnWidth
	{
		[CompilerGenerated]
		get
		{
			return hvinbTgYqMj;
		}
		[CompilerGenerated]
		set
		{
			hvinbTgYqMj = value;
		}
	}

	public double RightTopColumnWidth
	{
		[CompilerGenerated]
		get
		{
			return lKnnb3gGyMa;
		}
		[CompilerGenerated]
		set
		{
			lKnnb3gGyMa = value;
		}
	}

	public double LeftTopColumnOffset
	{
		[CompilerGenerated]
		get
		{
			return UJ9nbZ8hTNd;
		}
		[CompilerGenerated]
		set
		{
			UJ9nbZ8hTNd = value;
		}
	}

	public double RightTopColumnOffset
	{
		[CompilerGenerated]
		get
		{
			return xJgnbPhhGLK;
		}
		[CompilerGenerated]
		set
		{
			xJgnbPhhGLK = value;
		}
	}

	public double LeftSupportSectionWidth
	{
		[CompilerGenerated]
		get
		{
			return EP9nbRMmD5q;
		}
		[CompilerGenerated]
		set
		{
			EP9nbRMmD5q = value;
		}
	}

	public double RightSupportSectionWidth
	{
		[CompilerGenerated]
		get
		{
			return BDrnbJMuPu1;
		}
		[CompilerGenerated]
		set
		{
			BDrnbJMuPu1 = value;
		}
	}

	public double LeftSupportSectionHeight
	{
		[CompilerGenerated]
		get
		{
			return S9ynbDartNG;
		}
		[CompilerGenerated]
		set
		{
			S9ynbDartNG = value;
		}
	}

	public double RightSupportSectionHeight
	{
		[CompilerGenerated]
		get
		{
			return FFZnbb7sIoF;
		}
		[CompilerGenerated]
		set
		{
			FFZnbb7sIoF = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return Deinbvs5kIc;
		}
		[CompilerGenerated]
		set
		{
			Deinbvs5kIc = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return gZenbBFE9u5;
		}
		[CompilerGenerated]
		set
		{
			gZenbBFE9u5 = value;
		}
	}

	public double Length
	{
		[CompilerGenerated]
		get
		{
			return d0EnbGKw5ib;
		}
		[CompilerGenerated]
		set
		{
			d0EnbGKw5ib = value;
		}
	}

	public double DrawX
	{
		[CompilerGenerated]
		get
		{
			return qybnbhhbpTH;
		}
		[CompilerGenerated]
		set
		{
			qybnbhhbpTH = value;
		}
	}

	public double DrawWidth
	{
		[CompilerGenerated]
		get
		{
			return RwEnbwLU1cA;
		}
		[CompilerGenerated]
		set
		{
			RwEnbwLU1cA = value;
		}
	}

	public List<Element> AdditionalBeamElements
	{
		[CompilerGenerated]
		get
		{
			return QnBnbQhsfdP;
		}
		[CompilerGenerated]
		set
		{
			QnBnbQhsfdP = value;
		}
	}

	public List<BeamSectionChangePoint> VirtualSupports
	{
		[CompilerGenerated]
		get
		{
			return Ifunb6RY7XH;
		}
		[CompilerGenerated]
		set
		{
			Ifunb6RY7XH = value;
		}
	}

	public List<BeamDropInfo> DropInfos
	{
		[CompilerGenerated]
		get
		{
			return oFAnbrbapBx;
		}
		[CompilerGenerated]
		set
		{
			oFAnbrbapBx = value;
		}
	}

	public BeamDropInfo DropInfo
	{
		get
		{
			if (DropInfos == null || DropInfos.Count <= 0)
			{
				return null;
			}
			return DropInfos[0];
		}
		set
		{
			if (DropInfos == null)
			{
				DropInfos = new List<BeamDropInfo>();
			}
			DropInfos.Clear();
			if (value != null)
			{
				DropInfos.Add(value);
			}
		}
	}

	public bool HasDropCote
	{
		get
		{
			if (DropInfos == null || DropInfos.Count <= 0)
			{
				return false;
			}
			return DropInfos.Any((BeamDropInfo d) => d.DropDepth > 1.0);
		}
	}

	public bool IsCurved
	{
		[CompilerGenerated]
		get
		{
			return OdWnbXDBC9M;
		}
		[CompilerGenerated]
		set
		{
			OdWnbXDBC9M = value;
		}
	}

	public bool IsSpline
	{
		[CompilerGenerated]
		get
		{
			return c25nb0tjRkE;
		}
		[CompilerGenerated]
		set
		{
			c25nb0tjRkE = value;
		}
	}

	public double ArcRadiusMm
	{
		[CompilerGenerated]
		get
		{
			return EtCnb21SYPW;
		}
		[CompilerGenerated]
		set
		{
			EtCnb21SYPW = value;
		}
	}

	public double SweepAngleDeg
	{
		[CompilerGenerated]
		get
		{
			return Qs9nbffvdQY;
		}
		[CompilerGenerated]
		set
		{
			Qs9nbffvdQY = value;
		}
	}

	public XYZ ArcCenterFt
	{
		[CompilerGenerated]
		get
		{
			return TndnbIK81mV;
		}
		[CompilerGenerated]
		set
		{
			TndnbIK81mV = value;
		}
	}

	public List<XYZ> PlanTessellatedPointsFt
	{
		[CompilerGenerated]
		get
		{
			return IKFnbynWedP;
		}
		[CompilerGenerated]
		set
		{
			IKFnbynWedP = value;
		}
	}

	public List<Curve> SpanCenterlineCurvesFt
	{
		[CompilerGenerated]
		get
		{
			return qQynbSvww6H;
		}
		[CompilerGenerated]
		set
		{
			qQynbSvww6H = value;
		}
	}

	internal static bool NNJ0djhkw80Pv3IXXcj9()
	{
		return tjA29ohkhhXIwcMhLaDK == null;
	}
}

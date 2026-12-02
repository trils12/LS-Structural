using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public class StairInfo : ObservableObject
{
	private string OWsn175hfR6;

	private double T7An1OC2Ww3 = 150.0;

	private double Ouwn1qt1WZl = 1000.0;

	private string J1mn1g0Egc3 = "D12";

	private double y8wn1atQAdL = 150.0;

	private string FLtn1K633sS = "D10";

	private double o0sn1EJkoHI = 200.0;

	private double jdhn14WPsQB = 170.0;

	private string QbHn1oYx2CW = "D8";

	private int UlPn1k4DG5f = 1;

	[CompilerGenerated]
	private Element nkHn1ASpJXd;

	[CompilerGenerated]
	private XYZ CbEn1FF0272;

	private double bmOn1YKSWY4 = 150.0;

	private bool BFfn1dCvcB4;

	private bool VF3n1pZILgT;

	private double TVon1tO4UCu = 100.0;

	[CompilerGenerated]
	private StairFamilyContext uePn1z4TjJu;

	internal static object DBEQ3ehdwUU0D4QNhoRf;

	public Element StairElement
	{
		[CompilerGenerated]
		get
		{
			return nkHn1ASpJXd;
		}
		[CompilerGenerated]
		set
		{
			nkHn1ASpJXd = value;
		}
	}

	public string Mark
	{
		get
		{
			return OWsn175hfR6;
		}
		set
		{
			OWsn175hfR6 = value;
			OnPropertyChanged("Mark");
		}
	}

	public double Thickness
	{
		get
		{
			return T7An1OC2Ww3;
		}
		set
		{
			T7An1OC2Ww3 = value;
			OnPropertyChanged("Thickness");
		}
	}

	public double Width
	{
		get
		{
			return Ouwn1qt1WZl;
		}
		set
		{
			Ouwn1qt1WZl = value;
			OnPropertyChanged("Width");
		}
	}

	public XYZ WidthCenterPoint
	{
		[CompilerGenerated]
		get
		{
			return CbEn1FF0272;
		}
		[CompilerGenerated]
		set
		{
			CbEn1FF0272 = value;
		}
	}

	public string MainBarDiameter
	{
		get
		{
			return J1mn1g0Egc3;
		}
		set
		{
			J1mn1g0Egc3 = value;
			OnPropertyChanged("MainBarDiameter");
		}
	}

	public double MainBarSpacing
	{
		get
		{
			return y8wn1atQAdL;
		}
		set
		{
			y8wn1atQAdL = value;
			OnPropertyChanged("MainBarSpacing");
		}
	}

	public string DistBarDiameter
	{
		get
		{
			return FLtn1K633sS;
		}
		set
		{
			FLtn1K633sS = value;
			OnPropertyChanged("DistBarDiameter");
		}
	}

	public double DistBarSpacing
	{
		get
		{
			return o0sn1EJkoHI;
		}
		set
		{
			o0sn1EJkoHI = value;
			OnPropertyChanged("DistBarSpacing");
		}
	}

	public string TreadBarDiameter
	{
		get
		{
			return QbHn1oYx2CW;
		}
		set
		{
			QbHn1oYx2CW = value;
			OnPropertyChanged("TreadBarDiameter");
		}
	}

	public int TreadBarCount
	{
		get
		{
			return UlPn1k4DG5f;
		}
		set
		{
			UlPn1k4DG5f = Math.Max(1, Math.Min(3, value));
			OnPropertyChanged("TreadBarCount");
		}
	}

	public double AnchorLength
	{
		get
		{
			return jdhn14WPsQB;
		}
		set
		{
			jdhn14WPsQB = value;
			OnPropertyChanged("AnchorLength");
		}
	}

	public double AnchorBendLength
	{
		get
		{
			return bmOn1YKSWY4;
		}
		set
		{
			bmOn1YKSWY4 = value;
			OnPropertyChanged("AnchorBendLength");
		}
	}

	public bool IsAnchorBendFlipped
	{
		get
		{
			return BFfn1dCvcB4;
		}
		set
		{
			BFfn1dCvcB4 = value;
			OnPropertyChanged("IsAnchorBendFlipped");
		}
	}

	public bool IsZigzag
	{
		get
		{
			return VF3n1pZILgT;
		}
		set
		{
			VF3n1pZILgT = value;
			OnPropertyChanged("IsZigzag");
		}
	}

	public double ZigzagThicknessMm
	{
		get
		{
			return TVon1tO4UCu;
		}
		set
		{
			TVon1tO4UCu = value;
			OnPropertyChanged("ZigzagThicknessMm");
		}
	}

	internal StairFamilyContext HtSource
	{
		[CompilerGenerated]
		get
		{
			return uePn1z4TjJu;
		}
		[CompilerGenerated]
		set
		{
			uePn1z4TjJu = value;
		}
	}

	internal static bool uapqFahdQVMmTinS6XSJ()
	{
		return DBEQ3ehdwUU0D4QNhoRf == null;
	}
}

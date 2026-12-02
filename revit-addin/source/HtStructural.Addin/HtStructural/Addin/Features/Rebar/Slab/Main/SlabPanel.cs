using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

public class SlabPanel : ObservableObject
{
	private string s1RnWK9UehU = "P1";

	[CompilerGenerated]
	private List<(double, double)> G5fnWE06Mms = new List<(double, double)>();

	[CompilerGenerated]
	private List<List<(double, double)>> la6nW49ov6q = new List<List<(double, double)>>();

	[CompilerGenerated]
	private double cWenWoEoFEE;

	[CompilerGenerated]
	private double RySnWk7x6er;

	[CompilerGenerated]
	private double q2hnWASl37l;

	[CompilerGenerated]
	private double HI1nWFWfhlH;

	[CompilerGenerated]
	private double wiknWYDwiJD;

	[CompilerGenerated]
	private double EFanWdRMSbd;

	[CompilerGenerated]
	private double swVnWpeZ5g8;

	[CompilerGenerated]
	private XYZ OoVnWtRqrAI = XYZ.BasisZ;

	[CompilerGenerated]
	private XYZ VGenWzIDQSP;

	[CompilerGenerated]
	private List<int> mFEn8V7NNjP = new List<int>();

	[CompilerGenerated]
	private List<int> uVJn8nEuS1j = new List<int>();

	[CompilerGenerated]
	private List<SlabEdgeLink> Dr7n8sehsrt = new List<SlabEdgeLink>();

	[CompilerGenerated]
	private List<int> o2Vn8HUNN3v = new List<int>();

	private bool CVIn8Uno2FU;

	private bool eWyn8LRFSx1;

	[CompilerGenerated]
	private bool ywZn8COB7U0;

	[CompilerGenerated]
	private bool J9kn8itd39S;

	[CompilerGenerated]
	private double Iwon8emPXvQ = 4.0;

	[CompilerGenerated]
	private double SwVn8lPuaOM = 50.0;

	private bool VI7n8MOuQsm;

	[CompilerGenerated]
	private SlabPanel JR0n89ODvGP;

	[CompilerGenerated]
	private SlabPanel YnWn8xkW74i;

	[CompilerGenerated]
	private SlabPanel EQUn8mDTAES;

	[CompilerGenerated]
	private SlabPanel l5Mn8jnCWSA;

	[CompilerGenerated]
	private bool JoTn8NZYLvs;

	[CompilerGenerated]
	private bool hDYn8cDhIiK;

	[CompilerGenerated]
	private bool A0on8TTIeXx;

	[CompilerGenerated]
	private bool cX2n83r7768;

	private static object Nset9qhY4PVJcJ4yJvqJ;

	public string Mark
	{
		get
		{
			return s1RnWK9UehU;
		}
		set
		{
			s1RnWK9UehU = value;
			OnPropertyChanged("Mark");
		}
	}

	public List<(double X, double Y)> BoundaryVertices
	{
		[CompilerGenerated]
		get
		{
			return G5fnWE06Mms;
		}
		[CompilerGenerated]
		set
		{
			G5fnWE06Mms = value;
		}
	}

	public List<List<(double X, double Y)>> HoleVertices
	{
		[CompilerGenerated]
		get
		{
			return la6nW49ov6q;
		}
		[CompilerGenerated]
		set
		{
			la6nW49ov6q = value;
		}
	}

	public double Length
	{
		[CompilerGenerated]
		get
		{
			return cWenWoEoFEE;
		}
		[CompilerGenerated]
		set
		{
			cWenWoEoFEE = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return RySnWk7x6er;
		}
		[CompilerGenerated]
		set
		{
			RySnWk7x6er = value;
		}
	}

	public double BaseElevation
	{
		[CompilerGenerated]
		get
		{
			return q2hnWASl37l;
		}
		[CompilerGenerated]
		set
		{
			q2hnWASl37l = value;
		}
	}

	public double ElevationTop
	{
		[CompilerGenerated]
		get
		{
			return HI1nWFWfhlH;
		}
		[CompilerGenerated]
		set
		{
			HI1nWFWfhlH = value;
		}
	}

	public double ElevationBottom
	{
		[CompilerGenerated]
		get
		{
			return wiknWYDwiJD;
		}
		[CompilerGenerated]
		set
		{
			wiknWYDwiJD = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return EFanWdRMSbd;
		}
		[CompilerGenerated]
		set
		{
			EFanWdRMSbd = value;
		}
	}

	public double Elevation
	{
		[CompilerGenerated]
		get
		{
			return swVnWpeZ5g8;
		}
		[CompilerGenerated]
		set
		{
			swVnWpeZ5g8 = value;
		}
	}

	public XYZ SlopeNormal
	{
		[CompilerGenerated]
		get
		{
			return OoVnWtRqrAI;
		}
		[CompilerGenerated]
		set
		{
			OoVnWtRqrAI = value;
		}
	}

	public XYZ SlopeOrigin
	{
		[CompilerGenerated]
		get
		{
			return VGenWzIDQSP;
		}
		[CompilerGenerated]
		set
		{
			VGenWzIDQSP = value;
		}
	}

	public List<int> AlignedEdges
	{
		[CompilerGenerated]
		get
		{
			return mFEn8V7NNjP;
		}
		[CompilerGenerated]
		set
		{
			mFEn8V7NNjP = value;
		}
	}

	public List<int> FullSpanEdges
	{
		[CompilerGenerated]
		get
		{
			return uVJn8nEuS1j;
		}
		[CompilerGenerated]
		set
		{
			uVJn8nEuS1j = value;
		}
	}

	public List<SlabEdgeLink> FullSpanTargets
	{
		[CompilerGenerated]
		get
		{
			return Dr7n8sehsrt;
		}
		[CompilerGenerated]
		set
		{
			Dr7n8sehsrt = value;
		}
	}

	public List<int> SkipTopEdges
	{
		[CompilerGenerated]
		get
		{
			return o2Vn8HUNN3v;
		}
		[CompilerGenerated]
		set
		{
			o2Vn8HUNN3v = value;
		}
	}

	public bool SkipTop
	{
		get
		{
			return CVIn8Uno2FU;
		}
		set
		{
			CVIn8Uno2FU = value;
			OnPropertyChanged("SkipTop");
		}
	}

	public bool SkipBot
	{
		get
		{
			return eWyn8LRFSx1;
		}
		set
		{
			eWyn8LRFSx1 = value;
			OnPropertyChanged("SkipBot");
		}
	}

	public bool IsSunken
	{
		[CompilerGenerated]
		get
		{
			return ywZn8COB7U0;
		}
		[CompilerGenerated]
		set
		{
			ywZn8COB7U0 = value;
		}
	}

	public bool IsCantileverRegion
	{
		[CompilerGenerated]
		get
		{
			return J9kn8itd39S;
		}
		[CompilerGenerated]
		set
		{
			J9kn8itd39S = value;
		}
	}

	public double Divisor
	{
		[CompilerGenerated]
		get
		{
			return Iwon8emPXvQ;
		}
		[CompilerGenerated]
		set
		{
			Iwon8emPXvQ = value;
		}
	}

	public double Rounding
	{
		[CompilerGenerated]
		get
		{
			return SwVn8lPuaOM;
		}
		[CompilerGenerated]
		set
		{
			SwVn8lPuaOM = value;
		}
	}

	public bool IsFullHat
	{
		get
		{
			return VI7n8MOuQsm;
		}
		set
		{
			VI7n8MOuQsm = value;
			OnPropertyChanged("IsFullHat");
		}
	}

	public double L4Width
	{
		get
		{
			if (!IsFullHat)
			{
				double num = Math.Min(Length, Width) / ((Divisor <= 0.0) ? 4.0 : Divisor);
				if (Rounding <= 0.0)
				{
					return num;
				}
				return Math.Round(num / Rounding) * Rounding;
			}
			return Math.Max(Length, Width);
		}
	}

	public string DisplayName => $"{Mark} ({Length:F0}x{Width:F0})";

	public SlabPanel AdjacentPanelMinX
	{
		[CompilerGenerated]
		get
		{
			return JR0n89ODvGP;
		}
		[CompilerGenerated]
		set
		{
			JR0n89ODvGP = value;
		}
	}

	public SlabPanel AdjacentPanelMaxX
	{
		[CompilerGenerated]
		get
		{
			return YnWn8xkW74i;
		}
		[CompilerGenerated]
		set
		{
			YnWn8xkW74i = value;
		}
	}

	public SlabPanel AdjacentPanelMinY
	{
		[CompilerGenerated]
		get
		{
			return EQUn8mDTAES;
		}
		[CompilerGenerated]
		set
		{
			EQUn8mDTAES = value;
		}
	}

	public SlabPanel AdjacentPanelMaxY
	{
		[CompilerGenerated]
		get
		{
			return l5Mn8jnCWSA;
		}
		[CompilerGenerated]
		set
		{
			l5Mn8jnCWSA = value;
		}
	}

	public bool HasBeamAtMinX
	{
		[CompilerGenerated]
		get
		{
			return JoTn8NZYLvs;
		}
		[CompilerGenerated]
		set
		{
			JoTn8NZYLvs = value;
		}
	}

	public bool HasBeamAtMaxX
	{
		[CompilerGenerated]
		get
		{
			return hDYn8cDhIiK;
		}
		[CompilerGenerated]
		set
		{
			hDYn8cDhIiK = value;
		}
	}

	public bool HasBeamAtMinY
	{
		[CompilerGenerated]
		get
		{
			return A0on8TTIeXx;
		}
		[CompilerGenerated]
		set
		{
			A0on8TTIeXx = value;
		}
	}

	public bool HasBeamAtMaxY
	{
		[CompilerGenerated]
		get
		{
			return cX2n83r7768;
		}
		[CompilerGenerated]
		set
		{
			cX2n83r7768 = value;
		}
	}

	internal static bool tSrn39hYocbeG3xHUdPO()
	{
		return Nset9qhY4PVJcJ4yJvqJ == null;
	}
}

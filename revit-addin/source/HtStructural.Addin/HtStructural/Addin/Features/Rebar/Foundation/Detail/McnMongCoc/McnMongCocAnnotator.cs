using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongCoc;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class McnMongCocAnnotator
{
	private class mvT7u2RrJCHJUcV6X0QQ
	{
		[CompilerGenerated]
		private BoundingBoxXYZ D42RrDWDDwa;

		[CompilerGenerated]
		private double adqRrbsY4ZI;

		[CompilerGenerated]
		private double yQERrvGWBSx;

		[CompilerGenerated]
		private double on9RrB6lJNN;

		[CompilerGenerated]
		private double JnLRrGohQyP;

		[CompilerGenerated]
		private double u4jRrh8iWxX;

		[CompilerGenerated]
		private ElementId iSARrwQYxtZ;

		[CompilerGenerated]
		private double iH2RrQUvtgT;

		[CompilerGenerated]
		private double niERr6cE2H5;

		[CompilerGenerated]
		private double GfuRrri7Ee9;

		[CompilerGenerated]
		private double K0hRrX3DOFr;

		[CompilerGenerated]
		private Element LneRr0NbyhG;

		[CompilerGenerated]
		private bool LfERr2Z71g4;

		[CompilerGenerated]
		private double M4PRrfya82c;

		[CompilerGenerated]
		private double OhsRrIcB61q;

		[CompilerGenerated]
		private double NPRRryU7E5E;

		[CompilerGenerated]
		private double rEHRrSV9Z9Y;

		[CompilerGenerated]
		private double HUsRrW4ibuq;

		[CompilerGenerated]
		private List<XYZ> uXnRr8xx488 = new List<XYZ>();

		[CompilerGenerated]
		private List<LAZIuTRXL70QTC2ueUV4> OB0Rr5wGji2 = new List<LAZIuTRXL70QTC2ueUV4>();

		[CompilerGenerated]
		private bool gmURruJK9m4;

		[CompilerGenerated]
		private Element DfuRr1OsPu2;

		[CompilerGenerated]
		private Reference KXPRr7geVYj;

		[CompilerGenerated]
		private double kMIRrOT7GGf;

		[CompilerGenerated]
		private double XLIRrqrjqqG;

		[CompilerGenerated]
		private List<Element> YbnRrgD1N7o = new List<Element>();

		[CompilerGenerated]
		private List<Element> oU9RraYwBLM = new List<Element>();

		[CompilerGenerated]
		private XYZ m19RrKujlj2;

		[CompilerGenerated]
		private XYZ PAjRrEPGZwn;

		[CompilerGenerated]
		private XYZ IRURr4AIXsM;

		[CompilerGenerated]
		private XYZ DM3RroUlrcO;

		[CompilerGenerated]
		private Reference N20RrkArTt2;

		[CompilerGenerated]
		private Reference VKDRrAcpNki;

		[CompilerGenerated]
		private Reference d3LRrFI2bWR;

		[CompilerGenerated]
		private Reference xX5RrY0dXJJ;

		[CompilerGenerated]
		private Reference BG6RrdwFXWx;

		[CompilerGenerated]
		private Reference S8xRrpgfWXX;

		[CompilerGenerated]
		private Reference gwnRrt0ou83;

		[CompilerGenerated]
		private Element kkVRrzIXLX5;

		[CompilerGenerated]
		private double Kt9RXVDHPwi;

		[CompilerGenerated]
		private double hfRRXnfjkxe;

		[CompilerGenerated]
		private double iMiRXsivkqF;

		[CompilerGenerated]
		private double yDjRXHbLpSb;

		[CompilerGenerated]
		private Element C7ARXUBCKbf;

		internal static object IjNSHV2N59m2uD2vZs4a;

		public BoundingBoxXYZ BBox
		{
			[CompilerGenerated]
			get
			{
				return D42RrDWDDwa;
			}
			[CompilerGenerated]
			set
			{
				D42RrDWDDwa = value;
			}
		}

		public double TopZ
		{
			[CompilerGenerated]
			get
			{
				return adqRrbsY4ZI;
			}
			[CompilerGenerated]
			set
			{
				adqRrbsY4ZI = value;
			}
		}

		public double BottomZ
		{
			[CompilerGenerated]
			get
			{
				return yQERrvGWBSx;
			}
			[CompilerGenerated]
			set
			{
				yQERrvGWBSx = value;
			}
		}

		public double LeftX
		{
			[CompilerGenerated]
			get
			{
				return on9RrB6lJNN;
			}
			[CompilerGenerated]
			set
			{
				on9RrB6lJNN = value;
			}
		}

		public double RightX
		{
			[CompilerGenerated]
			get
			{
				return JnLRrGohQyP;
			}
			[CompilerGenerated]
			set
			{
				JnLRrGohQyP = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return u4jRrh8iWxX;
			}
			[CompilerGenerated]
			set
			{
				u4jRrh8iWxX = value;
			}
		}

		public ElementId FoundationId
		{
			[CompilerGenerated]
			get
			{
				return iSARrwQYxtZ;
			}
			[CompilerGenerated]
			set
			{
				iSARrwQYxtZ = value;
			}
		}

		public double WorldTopZ
		{
			[CompilerGenerated]
			get
			{
				return iH2RrQUvtgT;
			}
			[CompilerGenerated]
			set
			{
				iH2RrQUvtgT = value;
			}
		}

		public double WorldBottomZ
		{
			[CompilerGenerated]
			get
			{
				return niERr6cE2H5;
			}
			[CompilerGenerated]
			set
			{
				niERr6cE2H5 = value;
			}
		}

		public double WorldLeftX
		{
			[CompilerGenerated]
			get
			{
				return GfuRrri7Ee9;
			}
			[CompilerGenerated]
			set
			{
				GfuRrri7Ee9 = value;
			}
		}

		public double WorldRightX
		{
			[CompilerGenerated]
			get
			{
				return K0hRrX3DOFr;
			}
			[CompilerGenerated]
			set
			{
				K0hRrX3DOFr = value;
			}
		}

		public Element LeanConcrete
		{
			[CompilerGenerated]
			get
			{
				return LneRr0NbyhG;
			}
			[CompilerGenerated]
			set
			{
				LneRr0NbyhG = value;
			}
		}

		public bool HasLeanConcrete
		{
			[CompilerGenerated]
			get
			{
				return LfERr2Z71g4;
			}
			[CompilerGenerated]
			set
			{
				LfERr2Z71g4 = value;
			}
		}

		public double LeanConcreteTopZ
		{
			[CompilerGenerated]
			get
			{
				return M4PRrfya82c;
			}
			[CompilerGenerated]
			set
			{
				M4PRrfya82c = value;
			}
		}

		public double LeanConcreteBottomZ
		{
			[CompilerGenerated]
			get
			{
				return OhsRrIcB61q;
			}
			[CompilerGenerated]
			set
			{
				OhsRrIcB61q = value;
			}
		}

		public double LeanConcreteLeftX
		{
			[CompilerGenerated]
			get
			{
				return NPRRryU7E5E;
			}
			[CompilerGenerated]
			set
			{
				NPRRryU7E5E = value;
			}
		}

		public double LeanConcreteRightX
		{
			[CompilerGenerated]
			get
			{
				return rEHRrSV9Z9Y;
			}
			[CompilerGenerated]
			set
			{
				rEHRrSV9Z9Y = value;
			}
		}

		public double LeanConcreteWorldBottomZ
		{
			[CompilerGenerated]
			get
			{
				return HUsRrW4ibuq;
			}
			[CompilerGenerated]
			set
			{
				HUsRrW4ibuq = value;
			}
		}

		public List<XYZ> PilePositions
		{
			[CompilerGenerated]
			get
			{
				return uXnRr8xx488;
			}
			[CompilerGenerated]
			set
			{
				uXnRr8xx488 = value;
			}
		}

		public List<LAZIuTRXL70QTC2ueUV4> Piles
		{
			[CompilerGenerated]
			get
			{
				return OB0Rr5wGji2;
			}
			[CompilerGenerated]
			set
			{
				OB0Rr5wGji2 = value;
			}
		}

		public bool HasPiles
		{
			[CompilerGenerated]
			get
			{
				return gmURruJK9m4;
			}
			[CompilerGenerated]
			set
			{
				gmURruJK9m4 = value;
			}
		}

		public Element PileElement
		{
			[CompilerGenerated]
			get
			{
				return DfuRr1OsPu2;
			}
			[CompilerGenerated]
			set
			{
				DfuRr1OsPu2 = value;
			}
		}

		public Reference PileTopRef
		{
			[CompilerGenerated]
			get
			{
				return KXPRr7geVYj;
			}
			[CompilerGenerated]
			set
			{
				KXPRr7geVYj = value;
			}
		}

		public double PileTopZ
		{
			[CompilerGenerated]
			get
			{
				return kMIRrOT7GGf;
			}
			[CompilerGenerated]
			set
			{
				kMIRrOT7GGf = value;
			}
		}

		public double PileTopViewY
		{
			[CompilerGenerated]
			get
			{
				return XLIRrqrjqqG;
			}
			[CompilerGenerated]
			set
			{
				XLIRrqrjqqG = value;
			}
		}

		public List<Element> Slabs
		{
			[CompilerGenerated]
			get
			{
				return YbnRrgD1N7o;
			}
			[CompilerGenerated]
			set
			{
				YbnRrgD1N7o = value;
			}
		}

		public List<Element> IntersectingGrids
		{
			[CompilerGenerated]
			get
			{
				return oU9RraYwBLM;
			}
			[CompilerGenerated]
			set
			{
				oU9RraYwBLM = value;
			}
		}

		public XYZ ViewRight
		{
			[CompilerGenerated]
			get
			{
				return m19RrKujlj2;
			}
			[CompilerGenerated]
			set
			{
				m19RrKujlj2 = value;
			}
		}

		public XYZ ViewUp
		{
			[CompilerGenerated]
			get
			{
				return PAjRrEPGZwn;
			}
			[CompilerGenerated]
			set
			{
				PAjRrEPGZwn = value;
			}
		}

		public XYZ ViewDirection
		{
			[CompilerGenerated]
			get
			{
				return IRURr4AIXsM;
			}
			[CompilerGenerated]
			set
			{
				IRURr4AIXsM = value;
			}
		}

		public XYZ ViewOrigin
		{
			[CompilerGenerated]
			get
			{
				return DM3RroUlrcO;
			}
			[CompilerGenerated]
			set
			{
				DM3RroUlrcO = value;
			}
		}

		public Reference TopRef
		{
			[CompilerGenerated]
			get
			{
				return N20RrkArTt2;
			}
			[CompilerGenerated]
			set
			{
				N20RrkArTt2 = value;
			}
		}

		public Reference BottomRef
		{
			[CompilerGenerated]
			get
			{
				return VKDRrAcpNki;
			}
			[CompilerGenerated]
			set
			{
				VKDRrAcpNki = value;
			}
		}

		public Reference LeftRef
		{
			[CompilerGenerated]
			get
			{
				return d3LRrFI2bWR;
			}
			[CompilerGenerated]
			set
			{
				d3LRrFI2bWR = value;
			}
		}

		public Reference RightRef
		{
			[CompilerGenerated]
			get
			{
				return xX5RrY0dXJJ;
			}
			[CompilerGenerated]
			set
			{
				xX5RrY0dXJJ = value;
			}
		}

		public Reference LeanConcreteBottomRef
		{
			[CompilerGenerated]
			get
			{
				return BG6RrdwFXWx;
			}
			[CompilerGenerated]
			set
			{
				BG6RrdwFXWx = value;
			}
		}

		public Reference LeanConcreteLeftRef
		{
			[CompilerGenerated]
			get
			{
				return S8xRrpgfWXX;
			}
			[CompilerGenerated]
			set
			{
				S8xRrpgfWXX = value;
			}
		}

		public Reference LeanConcreteRightRef
		{
			[CompilerGenerated]
			get
			{
				return gwnRrt0ou83;
			}
			[CompilerGenerated]
			set
			{
				gwnRrt0ou83 = value;
			}
		}

		public Element ColumnAbove
		{
			[CompilerGenerated]
			get
			{
				return kkVRrzIXLX5;
			}
			[CompilerGenerated]
			set
			{
				kkVRrzIXLX5 = value;
			}
		}

		public double ColumnLeftX
		{
			[CompilerGenerated]
			get
			{
				return Kt9RXVDHPwi;
			}
			[CompilerGenerated]
			set
			{
				Kt9RXVDHPwi = value;
			}
		}

		public double ColumnRightX
		{
			[CompilerGenerated]
			get
			{
				return hfRRXnfjkxe;
			}
			[CompilerGenerated]
			set
			{
				hfRRXnfjkxe = value;
			}
		}

		public double ColumnTopZ
		{
			[CompilerGenerated]
			get
			{
				return iMiRXsivkqF;
			}
			[CompilerGenerated]
			set
			{
				iMiRXsivkqF = value;
			}
		}

		public double ColumnBottomZ
		{
			[CompilerGenerated]
			get
			{
				return yDjRXHbLpSb;
			}
			[CompilerGenerated]
			set
			{
				yDjRXHbLpSb = value;
			}
		}

		public Element BeamAbove
		{
			[CompilerGenerated]
			get
			{
				return C7ARXUBCKbf;
			}
			[CompilerGenerated]
			set
			{
				C7ARXUBCKbf = value;
			}
		}

		internal static bool mkaKqC2NuDuCysUQR5WJ()
		{
			return IjNSHV2N59m2uD2vZs4a == null;
		}
	}

	private class LAZIuTRXL70QTC2ueUV4
	{
		[CompilerGenerated]
		private Element OomRXCphmqv;

		[CompilerGenerated]
		private XYZ MJ4RXiqVm6r;

		[CompilerGenerated]
		private double sGkRXegtrx7;

		[CompilerGenerated]
		private double zyARXluEpjG;

		[CompilerGenerated]
		private double m4uRXMQNMno;

		[CompilerGenerated]
		private double TZ2RX9KxU3U;

		[CompilerGenerated]
		private string jsERXxeGOBa;

		[CompilerGenerated]
		private Reference Bt3RXmsqQPl;

		internal static object LP4RhP2N7OMnGIEVlra3;

		public Element Element
		{
			[CompilerGenerated]
			get
			{
				return OomRXCphmqv;
			}
			[CompilerGenerated]
			set
			{
				OomRXCphmqv = value;
			}
		}

		public XYZ TopPoint
		{
			[CompilerGenerated]
			get
			{
				return MJ4RXiqVm6r;
			}
			[CompilerGenerated]
			set
			{
				MJ4RXiqVm6r = value;
			}
		}

		public double ViewU
		{
			[CompilerGenerated]
			get
			{
				return sGkRXegtrx7;
			}
			[CompilerGenerated]
			set
			{
				sGkRXegtrx7 = value;
			}
		}

		public double ViewTopV
		{
			[CompilerGenerated]
			get
			{
				return zyARXluEpjG;
			}
			[CompilerGenerated]
			set
			{
				zyARXluEpjG = value;
			}
		}

		public double WorldTopZ
		{
			[CompilerGenerated]
			get
			{
				return m4uRXMQNMno;
			}
			[CompilerGenerated]
			set
			{
				m4uRXMQNMno = value;
			}
		}

		public double WidthMm
		{
			[CompilerGenerated]
			get
			{
				return TZ2RX9KxU3U;
			}
			[CompilerGenerated]
			set
			{
				TZ2RX9KxU3U = value;
			}
		}

		public string Why
		{
			[CompilerGenerated]
			get
			{
				return jsERXxeGOBa;
			}
			[CompilerGenerated]
			set
			{
				jsERXxeGOBa = value;
			}
		}

		public Reference TopRef
		{
			[CompilerGenerated]
			get
			{
				return Bt3RXmsqQPl;
			}
			[CompilerGenerated]
			set
			{
				Bt3RXmsqQPl = value;
			}
		}

		internal static bool vdvEBW2NOBcyneWICRrP()
		{
			return LP4RhP2N7OMnGIEVlra3 == null;
		}
	}

	private class ggkSqJRXjb2C7uYOGyX0
	{
		public double JGVRXN3Q3Kl;

		public double LdwRXcWBoT9;

		public double TPaRXTTipHH;

		public double VMax;

		public double auhRX3uGOsT;

		public double e3aRXZbfGbM;

		public Reference OUeRXPPkZQM;

		public Reference GPERXR4VqtJ;

		public Reference KjPRXJka7gc;

		public Reference yJ3RXDfdOpT;

		private static object JScsD72NgYakZ3EkIa9H;

		public double WidthMm => (LdwRXcWBoT9 - JGVRXN3Q3Kl) * 304.8;

		public double HeightMm => (VMax - TPaRXTTipHH) * 304.8;

		internal static bool dAOZ0P2Naxs34DMXogPR()
		{
			return JScsD72NgYakZ3EkIa9H == null;
		}
	}

	private class IeBudpRXb2iZOvVOsOnQ
	{
		[CompilerGenerated]
		private Rebar ENIRXv6o34I;

		[CompilerGenerated]
		private string FZQRXB5JYbY;

		[CompilerGenerated]
		private bool EveRXG1VVwW;

		[CompilerGenerated]
		private Reference tHlRXhVCJYF;

		[CompilerGenerated]
		private XYZ KNdRXw7G0sS;

		[CompilerGenerated]
		private FamilySymbol W5fRXQgjxid;

		[CompilerGenerated]
		private double k4yRX6dhbsl;

		internal static object Def5CD2NE1MM1W5OkPTS;

		public Rebar Rebar
		{
			[CompilerGenerated]
			get
			{
				return ENIRXv6o34I;
			}
			[CompilerGenerated]
			set
			{
				ENIRXv6o34I = value;
			}
		}

		public string LayerType
		{
			[CompilerGenerated]
			get
			{
				return FZQRXB5JYbY;
			}
			[CompilerGenerated]
			set
			{
				FZQRXB5JYbY = value;
			}
		}

		public bool IsDot
		{
			[CompilerGenerated]
			get
			{
				return EveRXG1VVwW;
			}
			[CompilerGenerated]
			set
			{
				EveRXG1VVwW = value;
			}
		}

		public Reference TagReference
		{
			[CompilerGenerated]
			get
			{
				return tHlRXhVCJYF;
			}
			[CompilerGenerated]
			set
			{
				tHlRXhVCJYF = value;
			}
		}

		public XYZ LeaderEnd
		{
			[CompilerGenerated]
			get
			{
				return KNdRXw7G0sS;
			}
			[CompilerGenerated]
			set
			{
				KNdRXw7G0sS = value;
			}
		}

		public FamilySymbol TagType
		{
			[CompilerGenerated]
			get
			{
				return W5fRXQgjxid;
			}
			[CompilerGenerated]
			set
			{
				W5fRXQgjxid = value;
			}
		}

		public double Z_Score
		{
			[CompilerGenerated]
			get
			{
				return k4yRX6dhbsl;
			}
			[CompilerGenerated]
			set
			{
				k4yRX6dhbsl = value;
			}
		}

		internal static bool Sy0bcU2N4wUf5NjiJy47()
		{
			return Def5CD2NE1MM1W5OkPTS == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public ViewSection wS3RXfKgVab;

		public McnMongCocAnnotator xp4RXIKqIee;

		public string JCJRXy0r404;

		public XYZ KXWRXSCB2ae;

		public XYZ BbnRXWES965;

		public XYZ D4ZRX8uiCLZ;

		private static _003C_003Ec__DisplayClass17_0 pfpHj72NY9ZZ5o9Ap79D;

		internal bool dqBRXr6pI2H(Element e)
		{
			return e.get_BoundingBox((View)wS3RXfKgVab) != null;
		}

		internal bool u3YRXX2NDig(Element e)
		{
			FUdiGk1aGrx(xp4RXIKqIee.uUNihygoBGI, e, out var string_, out var string_2);
			return !lTriGAyR1yp(string_, string_2);
		}

		internal bool CjvRX0IDhJq(Element e)
		{
			FUdiGk1aGrx(xp4RXIKqIee.uUNihygoBGI, e, out var string_, out var _);
			if (!(string_ == JCJRXy0r404))
			{
				return e.Name == JCJRXy0r404;
			}
			return true;
		}

		internal double vBgRX2SJaYO(Element e)
		{
			BoundingBoxXYZ boundingBoxXYZ_ = e.get_BoundingBox((View)wS3RXfKgVab);
			xp4RXIKqIee.NrKihweCYfA(boundingBoxXYZ_, KXWRXSCB2ae, BbnRXWES965, D4ZRX8uiCLZ, out var double_, out var double_2, out var double_3, out var double_4);
			return (double_2 - double_) * (double_4 - double_3);
		}

		internal static bool rWUgUF2NdUwdaw8NcNwv()
		{
			return pfpHj72NY9ZZ5o9Ap79D == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public ViewSection v1YR0ccDQwb;

		public XYZ x1IR0T0bLg2;

		public XYZ qhqR03QiJMJ;

		public XYZ f19R0ZWur6p;

		public double W73R0Pt3GiL;

		public List<Tuple<double, Reference, string>> JLLR0RUdEBU;

		public double xVWR0Ju3grf;

		public McnMongCocAnnotator EowR0D210Pl;

		public double bEwR0bImSQe;

		public int row;

		public double Y99R0v7J154;

		public double GL3R0B2OxjW;

		public double PPlR0GZuqIG;

		public DimensionType z1gR0h2rJs2;

		internal static _003C_003Ec__DisplayClass35_0 uvXmZK2chPhwTFJ9AEpX;

		internal XYZ vhZR0mAj53D(double viewX, double viewY)
		{
			return v1YR0ccDQwb.Origin + x1IR0T0bLg2 * viewX + qhqR03QiJMJ * viewY + f19R0ZWur6p * W73R0Pt3GiL;
		}

		internal void fJbR0jhjj3l(double u, Reference r, string label)
		{
			if (r != null)
			{
				if (JLLR0RUdEBU.Any((Tuple<double, Reference, string> p) => Math.Abs(p.Item1 - u) < xVWR0Ju3grf))
				{
					EowR0D210Pl.Log($"CreateBottomDimensions: Bo moc '{label}' tai U={u:F4} do trung moc khac (< 10mm)");
				}
				else
				{
					JLLR0RUdEBU.Add(Tuple.Create(u, r, label));
				}
			}
		}

		internal void jm8R0NpX4oK(ReferenceArray refs, string label)
		{
			if (refs.Size >= 2)
			{
				double num = bEwR0bImSQe - (double)row * Y99R0v7J154;
				Line line = Line.CreateBound(vhZR0mAj53D(GL3R0B2OxjW, num), vhZR0mAj53D(PPlR0GZuqIG, num));
				try
				{
					EowR0D210Pl.uUNihygoBGI.Create.NewDimension(v1YR0ccDQwb, line, refs, z1gR0h2rJs2);
					EowR0D210Pl.Log($"CreateBottomDimensions: {label} OK ({refs.Size} refs) tai V={num:F4}");
					row++;
					return;
				}
				catch (Exception ex)
				{
					EowR0D210Pl.Log("CreateBottomDimensions: " + label + " FAILED - " + ex.Message);
					return;
				}
			}
			EowR0D210Pl.Log($"CreateBottomDimensions: {label} SKIPPED (chi {refs.Size} ref)");
		}

		internal static bool nxrkyD2cw4qyESXfwDst()
		{
			return uvXmZK2chPhwTFJ9AEpX == null;
		}
	}

	private readonly UIApplication zsiihfnqaVK;

	private readonly UIDocument SMWihI0RNcW;

	private readonly Document uUNihygoBGI;

	private readonly McnMongCocSettings VI3ihS2FNnV;

	[CompilerGenerated]
	private ElementId iGsihWT9Wff = ElementId.InvalidElementId;

	private static object tiMJbNQn7BoJr6aMdtB5;

	public ElementId TargetFoundationElementId
	{
		[CompilerGenerated]
		get
		{
			return iGsihWT9Wff;
		}
		[CompilerGenerated]
		set
		{
			iGsihWT9Wff = value;
		}
	}

	public McnMongCocAnnotator(UIDocument uidocument_1, McnMongCocSettings mcnMongCocSettings_1)
	{
		SMWihI0RNcW = uidocument_1;
		zsiihfnqaVK = SMWihI0RNcW.Application;
		uUNihygoBGI = SMWihI0RNcW.Document;
		VI3ihS2FNnV = mcnMongCocSettings_1;
	}

	private void Log(string message)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongCoc");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(Path.Combine(text, "McnMongCoc.log"), $"{DateTime.Now:HH:mm:ss} - {message}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	public void I1jiG4QAMWi(ViewSection viewSection_0 = null)
	{
		ViewSection viewSection = viewSection_0 ?? (uUNihygoBGI.ActiveView as ViewSection);
		if (viewSection == null)
		{
			TaskDialog.Show(Strings.Common_Dialog_Warning, "Vui lòng chạy lệnh trên View Section/Detail hoặc chọn Sheet chứa section view.");
			return;
		}
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongCoc");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllText(Path.Combine(text, "McnMongCoc.log"), $"=== START RUN: {DateTime.Now} ==={Environment.NewLine}");
		}
		catch
		{
		}
		Log($"Active View: {viewSection.Name} (Id: {viewSection.Id})");
		using Transaction transaction = new Transaction(uUNihygoBGI, "Auto Dim/Tag MCN Móng Cọc");
		transaction.Start();
		try
		{
			ElementId elementId = ElementId.InvalidElementId;
			if (!string.IsNullOrEmpty(VI3ihS2FNnV.SelectedSectionViewTemplateName))
			{
				View view = new FilteredElementCollector(uUNihygoBGI).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View view_0) => view_0.IsTemplate && string.Equals(view_0.Name, VI3ihS2FNnV.SelectedSectionViewTemplateName, StringComparison.OrdinalIgnoreCase));
				if (view != null)
				{
					elementId = view.Id;
				}
			}
			else if (viewSection.ViewTemplateId != null && viewSection.ViewTemplateId != ElementId.InvalidElementId)
			{
				elementId = viewSection.ViewTemplateId;
			}
			int scale = viewSection.Scale;
			if (elementId != null && elementId != ElementId.InvalidElementId)
			{
				try
				{
					viewSection.ViewTemplateId = elementId;
					uUNihygoBGI.Regenerate();
					if (viewSection.Scale > 0)
					{
						scale = viewSection.Scale;
					}
				}
				catch
				{
				}
			}
			try
			{
				viewSection.ViewTemplateId = ElementId.InvalidElementId;
			}
			catch
			{
			}
			try
			{
				if (scale > 0)
				{
					viewSection.Scale = scale;
				}
			}
			catch
			{
			}
			try
			{
				viewSection.ViewTemplateId = ElementId.InvalidElementId;
			}
			catch
			{
			}
			sdxihBawoUc(viewSection);
			try
			{
				if (viewSection.DetailLevel != ViewDetailLevel.Fine)
				{
					viewSection.DetailLevel = ViewDetailLevel.Fine;
					uUNihygoBGI.Regenerate();
				}
			}
			catch
			{
				Log("WARNING: Could not set Detail Level to Fine (View Template active?). Rebar might be hidden.");
			}
			Log("0. Cleanup Existing Elements...");
			if (VI3ihS2FNnV.CleanupTags || VI3ihS2FNnV.CleanupDimensions || VI3ihS2FNnV.CleanupDetailLines || VI3ihS2FNnV.CleanupDetailComponents)
			{
				try
				{
					oRLiGohhB0v(viewSection);
				}
				catch (Exception ex)
				{
					Log("ERROR Cleanup: " + ex.Message);
				}
			}
			Log("1. Finding Target Foundation...");
			Element element = onfiGFwy6F2(viewSection);
			if (element != null)
			{
				Log($"Using Foundation: {element.Name} (Id: {element.Id})");
			}
			if (element == null)
			{
				Log("ERROR: No Foundation found.");
				transaction.RollBack();
				Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongCoc"), "McnMongCoc.log");
				TaskDialog.Show("Error", "Không tìm thấy móng nào trong View này! (Xem log)");
				return;
			}
			Log($"FOUND Foundation: {element.Name} (Id: {element.Id})");
			Log("2. Analyzing Geometry...");
			mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ2 = OTFiGdy9rNt(viewSection, element);
			if (mvT7u2RrJCHJUcV6X0QQ2 != null)
			{
				Log($"Geometry Analyzed. BBox: {mvT7u2RrJCHJUcV6X0QQ2.BBox.Min} - {mvT7u2RrJCHJUcV6X0QQ2.BBox.Max}");
				Log($"Refs Status: Top={mvT7u2RrJCHJUcV6X0QQ2.TopRef != null}, Bottom={mvT7u2RrJCHJUcV6X0QQ2.BottomRef != null}, Left={mvT7u2RrJCHJUcV6X0QQ2.LeftRef != null}, Right={mvT7u2RrJCHJUcV6X0QQ2.RightRef != null}");
				Log($"Grids: {mvT7u2RrJCHJUcV6X0QQ2.IntersectingGrids.Count}, Piles: {mvT7u2RrJCHJUcV6X0QQ2.Piles.Count}, LeanConcrete: {(mvT7u2RrJCHJUcV6X0QQ2.HasLeanConcrete ? "Yes" : "No")}");
				if (VI3ihS2FNnV.IsCreateDimHeight)
				{
					Log("3. Creating Height Dims...");
					try
					{
						vq9ihiwa1rP(viewSection, element, mvT7u2RrJCHJUcV6X0QQ2);
					}
					catch (Exception ex2)
					{
						Log("ERROR Step 3: " + ex2.Message);
					}
				}
				if (VI3ihS2FNnV.IsCreateDimBottom)
				{
					Log("4. Creating Bottom Dims...");
					try
					{
						YYMihxiOcIt(viewSection, element, mvT7u2RrJCHJUcV6X0QQ2);
					}
					catch (Exception ex3)
					{
						Log("ERROR Step 4: " + ex3.Message);
					}
				}
				if (VI3ihS2FNnV.IsCreateSpotElevation)
				{
					Log("5. Creating Spot Elevations...");
					try
					{
						yH3ihjcr8GJ(viewSection, element, mvT7u2RrJCHJUcV6X0QQ2);
					}
					catch (Exception ex4)
					{
						Log("ERROR Step 5: " + ex4.Message);
					}
				}
				Log("6. Tagging Rebars...");
				try
				{
					U8tihNWV0Lh(viewSection, element, mvT7u2RrJCHJUcV6X0QQ2);
				}
				catch (Exception ex5)
				{
					Log("ERROR Step 6: " + ex5.Message);
				}
				if (VI3ihS2FNnV.IsCreateBreakLine)
				{
					Log("7. Creating Break Lines...");
					try
					{
						zAQihheUaVf(viewSection, mvT7u2RrJCHJUcV6X0QQ2);
					}
					catch (Exception ex6)
					{
						Log("ERROR Step 7: " + ex6.Message);
					}
				}
				if (VI3ihS2FNnV.IsPlace2DPile)
				{
					Log("8. Placing 2D Pile Family...");
					try
					{
						rBIihQMKyOi(viewSection, element, mvT7u2RrJCHJUcV6X0QQ2);
					}
					catch (Exception ex7)
					{
						Log("ERROR Step 8: " + ex7.Message);
					}
				}
				if (elementId != null && elementId != ElementId.InvalidElementId)
				{
					try
					{
						viewSection.ViewTemplateId = elementId;
						uUNihygoBGI.Regenerate();
					}
					catch
					{
					}
				}
				sdxihBawoUc(viewSection);
				Log("Committing Transaction...");
				transaction.Commit();
				Log("SUCCESS.");
			}
			else
			{
				Log("ERROR: Geometry Analysis failed (returns null).");
				transaction.RollBack();
				TaskDialog.Show(Strings.Common_Dialog_Error, "Không thể phân tích Geometry của Móng.\n(BoundingBox is null?)");
			}
		}
		catch (Exception ex8)
		{
			Log($"EXCEPTION FATAL: {ex8}");
			transaction.RollBack();
			Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongCoc"), "McnMongCoc.log");
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex8.Message));
		}
	}

	private void oRLiGohhB0v(ViewSection viewSection_0)
	{
		List<ElementId> list = new List<ElementId>();
		if (VI3ihS2FNnV.CleanupTags)
		{
			ICollection<ElementId> collection = new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfClass(typeof(IndependentTag)).ToElementIds();
			list.AddRange(collection);
		}
		if (VI3ihS2FNnV.CleanupDimensions)
		{
			ICollection<ElementId> collection2 = new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfClass(typeof(Dimension)).ToElementIds();
			list.AddRange(collection2);
			ICollection<ElementId> collection3 = new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfClass(typeof(SpotDimension)).ToElementIds();
			list.AddRange(collection3);
		}
		if (VI3ihS2FNnV.CleanupDetailLines)
		{
			ICollection<ElementId> collection4 = new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Lines).WhereElementIsNotElementType().ToElementIds();
			list.AddRange(collection4);
		}
		if (VI3ihS2FNnV.CleanupDetailComponents)
		{
			ICollection<ElementId> collection5 = new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfCategory(BuiltInCategory.OST_DetailComponents).WhereElementIsNotElementType().ToElementIds();
			list.AddRange(collection5);
		}
		foreach (ElementId item in list)
		{
			try
			{
				uUNihygoBGI.Delete(item);
			}
			catch
			{
			}
		}
	}

	internal static void FUdiGk1aGrx(Document document_1, Element element_0, out string string_0, out string string_1)
	{
		string_0 = element_0.Name ?? "";
		string_1 = "";
		if (!(element_0 is FamilyInstance familyInstance))
		{
			if (document_1.GetElement(element_0.GetTypeId()) is ElementType elementType)
			{
				string_0 = elementType.Name ?? string_0;
				string_1 = elementType.FamilyName ?? "";
			}
			return;
		}
		FamilySymbol symbol = familyInstance.Symbol;
		object obj;
		if (symbol == null)
		{
			obj = null;
		}
		else
		{
			obj = symbol.FamilyName;
			if (obj != null)
			{
				goto IL_0060;
			}
		}
		obj = "";
		goto IL_0060;
		IL_0093:
		object obj2;
		string_0 = (string)obj2;
		return;
		IL_0060:
		string_1 = (string)obj;
		FamilySymbol symbol2 = familyInstance.Symbol;
		if (symbol2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = symbol2.Name;
			if (obj2 != null)
			{
				goto IL_0093;
			}
		}
		obj2 = string_0;
		goto IL_0093;
	}

	internal static bool lTriGAyR1yp(string string_0, string string_1)
	{
		string text = string_0 + " " + string_1;
		if (text.IndexOf("Coc", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Cọc", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Pile", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			string[] array = new string[9] { "Đài", "Dai", "Bệ", "Be ", "Móng", "Mong", "Cap", "Footing", "Slab" };
			int num = 0;
			while (true)
			{
				if (num >= array.Length)
				{
					return true;
				}
				string value = array[num];
				if (text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					break;
				}
				num++;
			}
			return false;
		}
		return false;
	}

	private Element onfiGFwy6F2(ViewSection viewSection_0)
	{
		if (TargetFoundationElementId != null && TargetFoundationElementId != ElementId.InvalidElementId)
		{
			Element element = uUNihygoBGI.GetElement(TargetFoundationElementId);
			if (element != null && element.get_BoundingBox((View)viewSection_0) != null)
			{
				return element;
			}
		}
		return QHZiGYlqBPQ(viewSection_0);
	}

	private Element QHZiGYlqBPQ(ViewSection viewSection_0)
	{
		_003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals24 = new _003C_003Ec__DisplayClass17_0();
		CS_0024_003C_003E8__locals24.wS3RXfKgVab = viewSection_0;
		CS_0024_003C_003E8__locals24.xp4RXIKqIee = this;
		CS_0024_003C_003E8__locals24.JCJRXy0r404 = VI3ihS2FNnV.SelectedFoundationTypeName;
		Log("FindTargetFoundation: TargetTypeName='" + (CS_0024_003C_003E8__locals24.JCJRXy0r404 ?? "(auto)") + "'");
		CS_0024_003C_003E8__locals24.BbnRXWES965 = CS_0024_003C_003E8__locals24.wS3RXfKgVab.RightDirection;
		CS_0024_003C_003E8__locals24.D4ZRX8uiCLZ = CS_0024_003C_003E8__locals24.wS3RXfKgVab.UpDirection;
		CS_0024_003C_003E8__locals24.KXWRXSCB2ae = CS_0024_003C_003E8__locals24.wS3RXfKgVab.Origin;
		List<Element> list = (from e in new FilteredElementCollector(uUNihygoBGI, CS_0024_003C_003E8__locals24.wS3RXfKgVab.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements()
			where e.get_BoundingBox((View)CS_0024_003C_003E8__locals24.wS3RXfKgVab) != null
			select e).Where((Element e) =>
		{
			FUdiGk1aGrx(CS_0024_003C_003E8__locals24.xp4RXIKqIee.uUNihygoBGI, e, out var string_3, out var string_4);
			return !lTriGAyR1yp(string_3, string_4);
		}).ToList();
		if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals24.JCJRXy0r404))
		{
			List<Element> list2 = list.Where((Element e) =>
			{
				FUdiGk1aGrx(CS_0024_003C_003E8__locals24.xp4RXIKqIee.uUNihygoBGI, e, out var string_3, out var _);
				return string_3 == CS_0024_003C_003E8__locals24.JCJRXy0r404 || e.Name == CS_0024_003C_003E8__locals24.JCJRXy0r404;
			}).ToList();
			Log($"Filter by TypeName '{CS_0024_003C_003E8__locals24.JCJRXy0r404}': {list2.Count}/{list.Count} matches.");
			if (list2.Count > 0)
			{
				list = list2;
			}
		}
		list = list.OrderByDescending((Element e) =>
		{
			BoundingBoxXYZ boundingBoxXYZ_ = e.get_BoundingBox((View)CS_0024_003C_003E8__locals24.wS3RXfKgVab);
			CS_0024_003C_003E8__locals24.xp4RXIKqIee.NrKihweCYfA(boundingBoxXYZ_, CS_0024_003C_003E8__locals24.KXWRXSCB2ae, CS_0024_003C_003E8__locals24.BbnRXWES965, CS_0024_003C_003E8__locals24.D4ZRX8uiCLZ, out var double_, out var double_2, out var double_3, out var double_4);
			return (double_2 - double_) * (double_4 - double_3);
		}).ToList();
		Log($"Found {list.Count} Visible Foundations in View.");
		foreach (Element item in list)
		{
			FUdiGk1aGrx(uUNihygoBGI, item, out var string_, out var string_2);
			string value = ((!(item is FamilyInstance)) ? item.GetType().Name : "FamilyFoundation");
			Log($" - Candidate [{value}]: Family='{string_2}' Type='{string_}' (Id: {item.Id}), AreaInView: {CS_0024_003C_003E8__locals24.vBgRX2SJaYO(item):F2}");
		}
		return list.FirstOrDefault();
	}

	private mvT7u2RrJCHJUcV6X0QQ OTFiGdy9rNt(ViewSection viewSection_0, Element element_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)viewSection_0);
		if (boundingBoxXYZ == null)
		{
			return null;
		}
		NrKihweCYfA(boundingBoxXYZ, viewSection_0.Origin, viewSection_0.RightDirection, viewSection_0.UpDirection, out var double_, out var double_2, out var double_3, out var double_4);
		mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ2 = new mvT7u2RrJCHJUcV6X0QQ
		{
			BBox = boundingBoxXYZ,
			TopZ = double_4,
			BottomZ = double_3,
			Height = double_4 - double_3,
			LeftX = double_,
			RightX = double_2,
			FoundationId = element_0.Id,
			ViewRight = viewSection_0.RightDirection,
			ViewUp = viewSection_0.UpDirection,
			ViewDirection = viewSection_0.ViewDirection,
			ViewOrigin = viewSection_0.Origin,
			ColumnLeftX = double_ + 0.5,
			ColumnRightX = double_2 - 0.5,
			WorldTopZ = boundingBoxXYZ.Max.Z,
			WorldBottomZ = boundingBoxXYZ.Min.Z,
			WorldLeftX = boundingBoxXYZ.Min.X,
			WorldRightX = boundingBoxXYZ.Max.X
		};
		List<ggkSqJRXjb2C7uYOGyX0> list_ = Yk8iGpWxIwT(viewSection_0, element_0);
		if (!b9viGtQtLID(viewSection_0, mvT7u2RrJCHJUcV6X0QQ2, list_))
		{
			if (element_0 is FamilyInstance familyInstance)
			{
				try
				{
					mvT7u2RrJCHJUcV6X0QQ2.TopRef = familyInstance.GetReferences(FamilyInstanceReferenceType.Top).FirstOrDefault();
					mvT7u2RrJCHJUcV6X0QQ2.BottomRef = familyInstance.GetReferences(FamilyInstanceReferenceType.Bottom).FirstOrDefault();
					mvT7u2RrJCHJUcV6X0QQ2.LeftRef = familyInstance.GetReferences(FamilyInstanceReferenceType.Left).FirstOrDefault();
					mvT7u2RrJCHJUcV6X0QQ2.RightRef = familyInstance.GetReferences(FamilyInstanceReferenceType.Right).FirstOrDefault();
				}
				catch
				{
				}
			}
			if (mvT7u2RrJCHJUcV6X0QQ2.TopRef == null || mvT7u2RrJCHJUcV6X0QQ2.LeftRef == null)
			{
				HX3iGzYbfpi(viewSection_0, element_0, mvT7u2RrJCHJUcV6X0QQ2);
			}
		}
		if (!mvT7u2RrJCHJUcV6X0QQ2.HasLeanConcrete)
		{
			Ge6ihnYVmTJ(viewSection_0, mvT7u2RrJCHJUcV6X0QQ2);
		}
		LSbihLdVHEB(viewSection_0, mvT7u2RrJCHJUcV6X0QQ2);
		CZCihC6hxYX(viewSection_0, mvT7u2RrJCHJUcV6X0QQ2);
		DPAihUTPCFR(viewSection_0, mvT7u2RrJCHJUcV6X0QQ2);
		if (!mvT7u2RrJCHJUcV6X0QQ2.Piles.Any())
		{
			C4cihsJQiPW(viewSection_0, element_0, mvT7u2RrJCHJUcV6X0QQ2);
		}
		return mvT7u2RrJCHJUcV6X0QQ2;
	}

	private List<ggkSqJRXjb2C7uYOGyX0> Yk8iGpWxIwT(ViewSection viewSection_0, Element element_0)
	{
		List<ggkSqJRXjb2C7uYOGyX0> list = new List<ggkSqJRXjb2C7uYOGyX0>();
		List<Solid> KelRX5duNDT = new List<Solid>();
		try
		{
			Options options = new Options
			{
				View = viewSection_0,
				ComputeReferences = true,
				IncludeNonVisibleObjects = false
			};
			ULfihr6t7lD(element_0.get_Geometry(options), 0);
		}
		catch (Exception ex)
		{
			Log("DecomposeFoundation: ERROR " + ex.Message);
			return list;
		}
		XYZ origin = viewSection_0.Origin;
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		foreach (Solid item in KelRX5duNDT)
		{
			ggkSqJRXjb2C7uYOGyX0 ggkSqJRXjb2C7uYOGyX1 = new ggkSqJRXjb2C7uYOGyX0
			{
				JGVRXN3Q3Kl = double.MaxValue,
				LdwRXcWBoT9 = double.MinValue,
				TPaRXTTipHH = double.MaxValue,
				VMax = double.MinValue,
				auhRX3uGOsT = double.MaxValue,
				e3aRXZbfGbM = double.MinValue
			};
			foreach (Face face in item.Faces)
			{
				face.GetBoundingBox();
				foreach (XYZ vertex in face.Triangulate().Vertices)
				{
					double num = (vertex - origin).DotProduct(rightDirection);
					double num2 = (vertex - origin).DotProduct(upDirection);
					if (!(num >= ggkSqJRXjb2C7uYOGyX1.JGVRXN3Q3Kl))
					{
						ggkSqJRXjb2C7uYOGyX1.JGVRXN3Q3Kl = num;
					}
					if (!(num <= ggkSqJRXjb2C7uYOGyX1.LdwRXcWBoT9))
					{
						ggkSqJRXjb2C7uYOGyX1.LdwRXcWBoT9 = num;
					}
					if (!(num2 >= ggkSqJRXjb2C7uYOGyX1.TPaRXTTipHH))
					{
						ggkSqJRXjb2C7uYOGyX1.TPaRXTTipHH = num2;
					}
					if (!(num2 <= ggkSqJRXjb2C7uYOGyX1.VMax))
					{
						ggkSqJRXjb2C7uYOGyX1.VMax = num2;
					}
					if (!(vertex.Z >= ggkSqJRXjb2C7uYOGyX1.auhRX3uGOsT))
					{
						ggkSqJRXjb2C7uYOGyX1.auhRX3uGOsT = vertex.Z;
					}
					if (vertex.Z > ggkSqJRXjb2C7uYOGyX1.e3aRXZbfGbM)
					{
						ggkSqJRXjb2C7uYOGyX1.e3aRXZbfGbM = vertex.Z;
					}
				}
			}
			double num3 = double.MinValue;
			double num4 = double.MaxValue;
			double num5 = double.MaxValue;
			double num6 = double.MinValue;
			foreach (Face face2 in item.Faces)
			{
				if (!(face2 is PlanarFace { Reference: not null } planarFace))
				{
					continue;
				}
				double num7 = (planarFace.Origin - origin).DotProduct(rightDirection);
				double num8 = (planarFace.Origin - origin).DotProduct(upDirection);
				double num9 = planarFace.FaceNormal.DotProduct(XYZ.BasisZ);
				double num10 = planarFace.FaceNormal.DotProduct(rightDirection);
				if (num9 <= 0.9 || !(num8 > num3))
				{
					if (num9 >= -0.9 || !(num8 < num4))
					{
						if (num10 >= -0.9 || !(num7 < num5))
						{
							if (num10 > 0.9 && num7 > num6)
							{
								num6 = num7;
								ggkSqJRXjb2C7uYOGyX1.yJ3RXDfdOpT = planarFace.Reference;
							}
						}
						else
						{
							num5 = num7;
							ggkSqJRXjb2C7uYOGyX1.KjPRXJka7gc = planarFace.Reference;
						}
					}
					else
					{
						num4 = num8;
						ggkSqJRXjb2C7uYOGyX1.GPERXR4VqtJ = planarFace.Reference;
					}
				}
				else
				{
					num3 = num8;
					ggkSqJRXjb2C7uYOGyX1.OUeRXPPkZQM = planarFace.Reference;
				}
			}
			list.Add(ggkSqJRXjb2C7uYOGyX1);
		}
		Log($"DecomposeFoundation: {list.Count} solid(s) trong móng {element_0.Id}");
		foreach (ggkSqJRXjb2C7uYOGyX0 item2 in list)
		{
			Log($"  Part: U=[{item2.JGVRXN3Q3Kl:F4},{item2.LdwRXcWBoT9:F4}] ({item2.WidthMm:F0}mm), V=[{item2.TPaRXTTipHH:F4},{item2.VMax:F4}] ({item2.HeightMm:F0}mm), refs T={item2.OUeRXPPkZQM != null} B={item2.GPERXR4VqtJ != null} L={item2.KjPRXJka7gc != null} R={item2.yJ3RXDfdOpT != null}");
		}
		return list;
		void ULfihr6t7lD(object object_1, int int_0)
		{
			if (!((GeometryObject)object_1 == null) && int_0 <= 4)
			{
				foreach (GeometryObject item3 in (GeometryElement)object_1)
				{
					if (!(item3 is Solid solid))
					{
						if (item3 is GeometryInstance geometryInstance)
						{
							ULfihr6t7lD(geometryInstance.GetInstanceGeometry(), int_0 + 1);
						}
					}
					else if (solid.Volume > 1E-06 && solid.Faces.Size > 0)
					{
						KelRX5duNDT.Add(solid);
					}
				}
			}
		}
	}

	private bool b9viGtQtLID(ViewSection viewSection_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0, List<ggkSqJRXjb2C7uYOGyX0> list_0)
	{
		if (list_0.Count >= 2)
		{
			ggkSqJRXjb2C7uYOGyX0 ggkSqJRXjb2C7uYOGyX1 = list_0.OrderByDescending((ggkSqJRXjb2C7uYOGyX0 ggkSqJRXjb2C7uYOGyX2) => (ggkSqJRXjb2C7uYOGyX2.LdwRXcWBoT9 - ggkSqJRXjb2C7uYOGyX2.JGVRXN3Q3Kl) * (ggkSqJRXjb2C7uYOGyX2.VMax - ggkSqJRXjb2C7uYOGyX2.TPaRXTTipHH)).First();
			double num = 25.0 / 381.0;
			double num2 = VI3ihS2FNnV.PileMaxWidth / 304.8;
			double num3 = 0.49212598425196846;
			Log($"ClassifyNestedParts: CAP = U=[{ggkSqJRXjb2C7uYOGyX1.JGVRXN3Q3Kl:F4},{ggkSqJRXjb2C7uYOGyX1.LdwRXcWBoT9:F4}] ({ggkSqJRXjb2C7uYOGyX1.WidthMm:F0}mm), V=[{ggkSqJRXjb2C7uYOGyX1.TPaRXTTipHH:F4},{ggkSqJRXjb2C7uYOGyX1.VMax:F4}] ({ggkSqJRXjb2C7uYOGyX1.HeightMm:F0}mm)");
			mvT7u2RrJCHJUcV6X0QQ_0.LeftX = ggkSqJRXjb2C7uYOGyX1.JGVRXN3Q3Kl;
			mvT7u2RrJCHJUcV6X0QQ_0.RightX = ggkSqJRXjb2C7uYOGyX1.LdwRXcWBoT9;
			mvT7u2RrJCHJUcV6X0QQ_0.TopZ = ggkSqJRXjb2C7uYOGyX1.VMax;
			mvT7u2RrJCHJUcV6X0QQ_0.BottomZ = ggkSqJRXjb2C7uYOGyX1.TPaRXTTipHH;
			mvT7u2RrJCHJUcV6X0QQ_0.Height = ggkSqJRXjb2C7uYOGyX1.VMax - ggkSqJRXjb2C7uYOGyX1.TPaRXTTipHH;
			mvT7u2RrJCHJUcV6X0QQ_0.WorldTopZ = ggkSqJRXjb2C7uYOGyX1.e3aRXZbfGbM;
			mvT7u2RrJCHJUcV6X0QQ_0.WorldBottomZ = ggkSqJRXjb2C7uYOGyX1.auhRX3uGOsT;
			mvT7u2RrJCHJUcV6X0QQ_0.TopRef = ggkSqJRXjb2C7uYOGyX1.OUeRXPPkZQM;
			mvT7u2RrJCHJUcV6X0QQ_0.BottomRef = ggkSqJRXjb2C7uYOGyX1.GPERXR4VqtJ;
			mvT7u2RrJCHJUcV6X0QQ_0.LeftRef = ggkSqJRXjb2C7uYOGyX1.KjPRXJka7gc;
			mvT7u2RrJCHJUcV6X0QQ_0.RightRef = ggkSqJRXjb2C7uYOGyX1.yJ3RXDfdOpT;
			foreach (ggkSqJRXjb2C7uYOGyX0 item in list_0)
			{
				if (item == ggkSqJRXjb2C7uYOGyX1)
				{
					continue;
				}
				bool flag = item.TPaRXTTipHH < ggkSqJRXjb2C7uYOGyX1.TPaRXTTipHH + num;
				bool flag2 = item.VMax - item.TPaRXTTipHH <= num3;
				bool flag3 = item.LdwRXcWBoT9 - item.JGVRXN3Q3Kl > num2;
				bool flag4 = Math.Abs(item.VMax - ggkSqJRXjb2C7uYOGyX1.TPaRXTTipHH) < 0.5;
				if (!(flag & flag2) || !(flag3 | flag4))
				{
					if (!flag || flag3 || !(item.VMax <= ggkSqJRXjb2C7uYOGyX1.VMax + num))
					{
						Log($"  -> (bỏ qua) khối U=[{item.JGVRXN3Q3Kl:F4},{item.LdwRXcWBoT9:F4}] {item.WidthMm:F0}mm, V=[{item.TPaRXTTipHH:F4},{item.VMax:F4}] {item.HeightMm:F0}mm");
					}
					else
					{
						double num4 = (item.JGVRXN3Q3Kl + item.LdwRXcWBoT9) / 2.0;
						mvT7u2RrJCHJUcV6X0QQ_0.Piles.Add(new LAZIuTRXL70QTC2ueUV4
						{
							Element = null,
							TopPoint = null,
							ViewU = num4,
							ViewTopV = item.VMax,
							WorldTopZ = item.e3aRXZbfGbM,
							WidthMm = item.WidthMm,
							Why = "nested-solid",
							TopRef = item.OUeRXPPkZQM
						});
						Log($"  -> CỌC (nested): U={num4:F4}, đỉnh V={item.VMax:F4}, rộng {item.WidthMm:F0}mm, TopRef={item.OUeRXPPkZQM != null}");
					}
				}
				else
				{
					mvT7u2RrJCHJUcV6X0QQ_0.HasLeanConcrete = true;
					mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteTopZ = item.VMax;
					mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomZ = item.TPaRXTTipHH;
					mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteLeftX = item.JGVRXN3Q3Kl;
					mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteRightX = item.LdwRXcWBoT9;
					mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteWorldBottomZ = item.auhRX3uGOsT;
					mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomRef = item.GPERXR4VqtJ;
					mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteLeftRef = item.KjPRXJka7gc;
					mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteRightRef = item.yJ3RXDfdOpT;
					Log($"  -> BT LÓT (nested): dày {item.HeightMm:F0}mm, rộng {item.WidthMm:F0}mm, refs B={item.GPERXR4VqtJ != null} L={item.KjPRXJka7gc != null} R={item.yJ3RXDfdOpT != null}");
				}
			}
			List<LAZIuTRXL70QTC2ueUV4> list = new List<LAZIuTRXL70QTC2ueUV4>();
			foreach (LAZIuTRXL70QTC2ueUV4 p in mvT7u2RrJCHJUcV6X0QQ_0.Piles.OrderBy((LAZIuTRXL70QTC2ueUV4 x) => x.ViewU))
			{
				if (!list.Any((LAZIuTRXL70QTC2ueUV4 u) => Math.Abs(u.ViewU - p.ViewU) < 125.0 / 762.0))
				{
					list.Add(p);
				}
			}
			mvT7u2RrJCHJUcV6X0QQ_0.Piles = list;
			if (mvT7u2RrJCHJUcV6X0QQ_0.Piles.Any())
			{
				double XY3RX7fopUK = (mvT7u2RrJCHJUcV6X0QQ_0.LeftX + mvT7u2RrJCHJUcV6X0QQ_0.RightX) / 2.0;
				LAZIuTRXL70QTC2ueUV4 lAZIuTRXL70QTC2ueUV = mvT7u2RrJCHJUcV6X0QQ_0.Piles.OrderBy((LAZIuTRXL70QTC2ueUV4 lAZIuTRXL70QTC2ueUV2) => Math.Abs(lAZIuTRXL70QTC2ueUV2.ViewU - XY3RX7fopUK)).First();
				mvT7u2RrJCHJUcV6X0QQ_0.PileTopZ = lAZIuTRXL70QTC2ueUV.WorldTopZ;
				mvT7u2RrJCHJUcV6X0QQ_0.PileTopViewY = lAZIuTRXL70QTC2ueUV.ViewTopV;
				mvT7u2RrJCHJUcV6X0QQ_0.PileTopRef = lAZIuTRXL70QTC2ueUV.TopRef;
				mvT7u2RrJCHJUcV6X0QQ_0.HasPiles = true;
				Log($"ClassifyNestedParts: {mvT7u2RrJCHJUcV6X0QQ_0.Piles.Count} cọc lồng, đỉnh cọc đại diện V={mvT7u2RrJCHJUcV6X0QQ_0.PileTopViewY:F4}, TopRef={mvT7u2RrJCHJUcV6X0QQ_0.PileTopRef != null}");
			}
			return true;
		}
		return false;
	}

	private void HX3iGzYbfpi(ViewSection viewSection_0, Element element_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		Options options = new Options
		{
			View = viewSection_0,
			ComputeReferences = true,
			IncludeNonVisibleObjects = true
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement == null)
		{
			return;
		}
		Log($"Analyzing Geometry for Element {element_0.Id}: Name={element_0.Name}");
		foreach (GeometryObject item in geometryElement)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				continue;
			}
			Log($" - Solid found. Faces: {solid.Faces.Size}");
			foreach (Face face in solid.Faces)
			{
				if (!(face is PlanarFace { FaceNormal: var faceNormal } planarFace))
				{
					continue;
				}
				Log($"   - Face Normal: {faceNormal}, OriginZ: {planarFace.Origin.Z:F2}");
				double num = faceNormal.DotProduct(new XYZ(0.0, 0.0, 1.0));
				if (num <= 0.9)
				{
					if (num >= -0.9)
					{
						double num2 = faceNormal.DotProduct(mvT7u2RrJCHJUcV6X0QQ_0.ViewRight);
						double num3 = (planarFace.Origin - mvT7u2RrJCHJUcV6X0QQ_0.ViewOrigin).DotProduct(mvT7u2RrJCHJUcV6X0QQ_0.ViewRight);
						Log($"     -> DotX with ViewRight: {num2:F2}, U={num3:F2}");
						if (num2 >= -0.9)
						{
							if (num2 > 0.9 && (mvT7u2RrJCHJUcV6X0QQ_0.RightRef == null || num3 > mvT7u2RrJCHJUcV6X0QQ_0.RightX))
							{
								mvT7u2RrJCHJUcV6X0QQ_0.RightRef = planarFace.Reference;
								mvT7u2RrJCHJUcV6X0QQ_0.RightX = num3;
								Log("     -> MATCHED RIGHT");
							}
						}
						else if (mvT7u2RrJCHJUcV6X0QQ_0.LeftRef == null || num3 < mvT7u2RrJCHJUcV6X0QQ_0.LeftX)
						{
							mvT7u2RrJCHJUcV6X0QQ_0.LeftRef = planarFace.Reference;
							mvT7u2RrJCHJUcV6X0QQ_0.LeftX = num3;
							Log("     -> MATCHED LEFT");
						}
					}
					else if (mvT7u2RrJCHJUcV6X0QQ_0.BottomRef == null || planarFace.Origin.Z < mvT7u2RrJCHJUcV6X0QQ_0.WorldBottomZ + 0.5)
					{
						mvT7u2RrJCHJUcV6X0QQ_0.BottomRef = planarFace.Reference;
						mvT7u2RrJCHJUcV6X0QQ_0.BottomZ = (planarFace.Origin - mvT7u2RrJCHJUcV6X0QQ_0.ViewOrigin).DotProduct(mvT7u2RrJCHJUcV6X0QQ_0.ViewUp);
						Log($"     -> MATCHED BOTTOM (ViewZ={mvT7u2RrJCHJUcV6X0QQ_0.BottomZ:F2})");
					}
				}
				else if (mvT7u2RrJCHJUcV6X0QQ_0.TopRef == null || planarFace.Origin.Z > mvT7u2RrJCHJUcV6X0QQ_0.WorldTopZ - 0.5)
				{
					mvT7u2RrJCHJUcV6X0QQ_0.TopRef = planarFace.Reference;
					mvT7u2RrJCHJUcV6X0QQ_0.TopZ = (planarFace.Origin - mvT7u2RrJCHJUcV6X0QQ_0.ViewOrigin).DotProduct(mvT7u2RrJCHJUcV6X0QQ_0.ViewUp);
					Log($"     -> MATCHED TOP (ViewZ={mvT7u2RrJCHJUcV6X0QQ_0.TopZ:F2})");
				}
			}
		}
	}

	private bool ldHihVOrwoq(XYZ xyz_0, XYZ xyz_1, double double_0 = 0.01)
	{
		return Math.Abs(Math.Abs(xyz_0.DotProduct(xyz_1)) - 1.0) < double_0;
	}

	private void Ge6ihnYVmTJ(ViewSection viewSection_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		double num = 0.49212598425196846;
		Log($"FindLeanConcrete: Looking for thin element (<150mm) topping at WorldBottomZ={mvT7u2RrJCHJUcV6X0QQ_0.WorldBottomZ:F4}");
		List<Element> list = new List<Element>();
		BuiltInCategory[] array = new BuiltInCategory[2]
		{
			BuiltInCategory.OST_StructuralFoundation,
			BuiltInCategory.OST_Floors
		};
		foreach (BuiltInCategory category in array)
		{
			list.AddRange(from e in new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfCategory(category).WhereElementIsNotElementType().ToElements()
				where e.Id != mvT7u2RrJCHJUcV6X0QQ_0.FoundationId
				select e);
		}
		Log($"FindLeanConcrete: {list.Count} candidate elements (StructuralFoundation + Floors) in view");
		List<Element> list2 = new List<Element>();
		foreach (Element item in list)
		{
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				Log($"  Element {item.Id}: BBox=null, skipped");
				continue;
			}
			double z = boundingBoxXYZ.Max.Z;
			double num2 = boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z;
			double value = num2 * 304.8;
			FUdiGk1aGrx(uUNihygoBGI, item, out var string_, out var string_2);
			bool flag = Math.Abs(z - mvT7u2RrJCHJUcV6X0QQ_0.WorldBottomZ) < 0.5;
			bool flag2 = num2 < num;
			Log($"  Element {item.Id} [{item.Category?.Name}] '{string_2}' Type='{string_}': WorldTopZ={z:F4}, Height={value:F0}mm, topNear={flag}, thin={flag2}");
			if (flag & flag2)
			{
				list2.Add(item);
				Log("    -> MATCHED as BT lót!");
			}
		}
		if (list2.Any())
		{
			mvT7u2RrJCHJUcV6X0QQ_0.LeanConcrete = list2.OrderBy((Element e) => Math.Abs(e.get_BoundingBox((View)null).Max.Z - mvT7u2RrJCHJUcV6X0QQ_0.WorldBottomZ)).First();
			mvT7u2RrJCHJUcV6X0QQ_0.HasLeanConcrete = true;
			mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteWorldBottomZ = mvT7u2RrJCHJUcV6X0QQ_0.LeanConcrete.get_BoundingBox((View)null).Min.Z;
			BoundingBoxXYZ boundingBoxXYZ2 = mvT7u2RrJCHJUcV6X0QQ_0.LeanConcrete.get_BoundingBox((View)null);
			double z2 = boundingBoxXYZ2.Min.Z;
			double z3 = boundingBoxXYZ2.Max.Z;
			double num3 = 9.84251968503937;
			double num4 = mvT7u2RrJCHJUcV6X0QQ_0.LeftX - num3;
			double num5 = mvT7u2RrJCHJUcV6X0QQ_0.RightX + num3;
			Log($"FindLeanConcrete: FOUND! Id={mvT7u2RrJCHJUcV6X0QQ_0.LeanConcrete.Id}, WorldTopZ={z3:F4}, WorldBottomZ={z2:F4}");
			Options options = new Options
			{
				View = viewSection_0,
				ComputeReferences = true
			};
			GeometryElement geometryElement = mvT7u2RrJCHJUcV6X0QQ_0.LeanConcrete.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item2 in geometryElement)
				{
					if (!(item2 is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace)
						{
							double num6 = planarFace.FaceNormal.DotProduct(new XYZ(0.0, 0.0, 1.0));
							if (!(num6 >= -0.9) && Math.Abs(planarFace.Origin.Z - z2) < 0.1)
							{
								mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomRef = planarFace.Reference;
								mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomZ = (planarFace.Origin - mvT7u2RrJCHJUcV6X0QQ_0.ViewOrigin).DotProduct(mvT7u2RrJCHJUcV6X0QQ_0.ViewUp);
							}
							if (!(num6 <= 0.9) && Math.Abs(planarFace.Origin.Z - z3) < 0.1)
							{
								mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteTopZ = (planarFace.Origin - mvT7u2RrJCHJUcV6X0QQ_0.ViewOrigin).DotProduct(mvT7u2RrJCHJUcV6X0QQ_0.ViewUp);
							}
							double num7 = planarFace.FaceNormal.DotProduct(mvT7u2RrJCHJUcV6X0QQ_0.ViewRight);
							double num8 = (planarFace.Origin - mvT7u2RrJCHJUcV6X0QQ_0.ViewOrigin).DotProduct(mvT7u2RrJCHJUcV6X0QQ_0.ViewRight);
							if (num7 < -0.9 && num8 >= num4 && num8 <= mvT7u2RrJCHJUcV6X0QQ_0.LeftX + 0.01 && (mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteLeftRef == null || num8 < mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteLeftX))
							{
								mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteLeftRef = planarFace.Reference;
								mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteLeftX = num8;
							}
							if (num7 > 0.9 && num8 <= num5 && num8 >= mvT7u2RrJCHJUcV6X0QQ_0.RightX - 0.01 && (mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteRightRef == null || num8 > mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteRightX))
							{
								mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteRightRef = planarFace.Reference;
								mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteRightX = num8;
							}
						}
					}
				}
			}
			Log($"FindLeanConcrete: ViewRelative - TopZ={mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteTopZ:F4}, BottomZ={mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomZ:F4}, LeftX={mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteLeftX:F4}, RightX={mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteRightX:F4}");
			Log($"FindLeanConcrete: Refs - Bottom={mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomRef != null}, Left={mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteLeftRef != null}, Right={mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteRightRef != null}");
		}
		else
		{
			Log("FindLeanConcrete: NOT FOUND - no matching element");
		}
	}

	private void C4cihsJQiPW(ViewSection viewSection_0, Element element_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		XYZ origin = viewSection_0.Origin;
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		double worldBottomZ = mvT7u2RrJCHJUcV6X0QQ_0.WorldBottomZ;
		double worldTopZ = mvT7u2RrJCHJUcV6X0QQ_0.WorldTopZ;
		double num = VI3ihS2FNnV.PileMaxWidth / 304.8;
		double num2 = 25.0 / 381.0;
		Log($"FindPilePositions: FoundZ=[{worldBottomZ:F4}, {worldTopZ:F4}], U=[{mvT7u2RrJCHJUcV6X0QQ_0.LeftX:F4}, {mvT7u2RrJCHJUcV6X0QQ_0.RightX:F4}], PileMaxWidth={VI3ihS2FNnV.PileMaxWidth}mm");
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		hashSet.Add(element_0.Id);
		if (mvT7u2RrJCHJUcV6X0QQ_0.LeanConcrete != null)
		{
			hashSet.Add(mvT7u2RrJCHJUcV6X0QQ_0.LeanConcrete.Id);
		}
		if (mvT7u2RrJCHJUcV6X0QQ_0.ColumnAbove != null)
		{
			hashSet.Add(mvT7u2RrJCHJUcV6X0QQ_0.ColumnAbove.Id);
		}
		if (mvT7u2RrJCHJUcV6X0QQ_0.BeamAbove != null)
		{
			hashSet.Add(mvT7u2RrJCHJUcV6X0QQ_0.BeamAbove.Id);
		}
		HashSet<ElementId> hashSet2 = new HashSet<ElementId>();
		List<Element> list = new List<Element>();
		BuiltInCategory[] array = new BuiltInCategory[4]
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_StructuralFoundation,
			BuiltInCategory.OST_GenericModel,
			BuiltInCategory.OST_StructuralFraming
		};
		foreach (BuiltInCategory category in array)
		{
			foreach (Element item in new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfCategory(category).WhereElementIsNotElementType().ToElements())
			{
				if (!hashSet.Contains(item.Id) && hashSet2.Add(item.Id))
				{
					list.Add(item);
				}
			}
		}
		Log($"FindPilePositions: {list.Count} candidate elements in view.");
		foreach (Element item2 in list)
		{
			BoundingBoxXYZ boundingBoxXYZ = item2.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			FUdiGk1aGrx(uUNihygoBGI, item2, out var string_, out var string_2);
			Category category2 = item2.Category;
			object obj;
			if (category2 != null)
			{
				obj = category2.Name;
				if (obj != null)
				{
					goto IL_02bf;
				}
			}
			else
			{
				obj = null;
			}
			obj = "?";
			goto IL_02bf;
			IL_02bf:
			string value = (string)obj;
			NrKihweCYfA(boundingBoxXYZ, origin, rightDirection, upDirection, out var double_, out var double_2, out var _, out var double_4);
			double num3 = double_2 - double_;
			double num4 = (double_ + double_2) / 2.0;
			bool flag = lTriGAyR1yp(string_, string_2);
			bool flag2 = !(double_2 <= mvT7u2RrJCHJUcV6X0QQ_0.LeftX + num2) && double_ < mvT7u2RrJCHJUcV6X0QQ_0.RightX - num2;
			bool flag3 = num3 <= num;
			bool flag4 = boundingBoxXYZ.Min.Z < worldBottomZ - num2;
			bool flag5 = boundingBoxXYZ.Max.Z <= worldTopZ + num2;
			bool flag6 = flag2 & flag3 & flag4 & flag5;
			if (flag || flag6)
			{
				if (flag && !flag2)
				{
					Log($"  - {item2.Id} [{value}] '{string_2}': tên là cọc nhưng U=[{double_:F4},{double_2:F4}] ngoài đài, bỏ qua.");
					continue;
				}
				double x = (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0;
				double y = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
				double z = boundingBoxXYZ.Max.Z;
				XYZ xYZ = new XYZ(x, y, z);
				LAZIuTRXL70QTC2ueUV4 lAZIuTRXL70QTC2ueUV = new LAZIuTRXL70QTC2ueUV4
				{
					Element = item2,
					TopPoint = xYZ,
					ViewU = num4,
					ViewTopV = double_4,
					WorldTopZ = z,
					WidthMm = num3 * 304.8,
					Why = ((!flag) ? "geometry" : "name")
				};
				mvT7u2RrJCHJUcV6X0QQ_0.Piles.Add(lAZIuTRXL70QTC2ueUV);
				mvT7u2RrJCHJUcV6X0QQ_0.PilePositions.Add(xYZ);
				Log($"  + PILE {item2.Id} [{value}] '{string_2}':'{string_}' by {lAZIuTRXL70QTC2ueUV.Why}: U={num4:F4}, topV={double_4:F4}, worldTopZ={z:F4}, w={lAZIuTRXL70QTC2ueUV.WidthMm:F0}mm");
			}
			else
			{
				Log($"  - {item2.Id} [{value}] '{string_2}':'{string_}' NOT pile (overlapU={flag2}, narrow={flag3} w={num3 * 304.8:F0}mm, goesDown={flag4}, topInCap={flag5})");
			}
		}
		List<LAZIuTRXL70QTC2ueUV4> list2 = new List<LAZIuTRXL70QTC2ueUV4>();
		foreach (LAZIuTRXL70QTC2ueUV4 p in mvT7u2RrJCHJUcV6X0QQ_0.Piles.OrderBy((LAZIuTRXL70QTC2ueUV4 lAZIuTRXL70QTC2ueUV3) => lAZIuTRXL70QTC2ueUV3.ViewU))
		{
			if (!list2.Any((LAZIuTRXL70QTC2ueUV4 u) => Math.Abs(u.ViewU - p.ViewU) < 125.0 / 762.0))
			{
				list2.Add(p);
			}
		}
		mvT7u2RrJCHJUcV6X0QQ_0.Piles = list2;
		mvT7u2RrJCHJUcV6X0QQ_0.PilePositions = mvT7u2RrJCHJUcV6X0QQ_0.Piles.Select((LAZIuTRXL70QTC2ueUV4 lAZIuTRXL70QTC2ueUV3) => lAZIuTRXL70QTC2ueUV3.TopPoint).ToList();
		Log($"FindPilePositions: {mvT7u2RrJCHJUcV6X0QQ_0.Piles.Count} unique piles accepted.");
		if (mvT7u2RrJCHJUcV6X0QQ_0.Piles.Any())
		{
			double aLiRXEhQ43D = (mvT7u2RrJCHJUcV6X0QQ_0.LeftX + mvT7u2RrJCHJUcV6X0QQ_0.RightX) / 2.0;
			LAZIuTRXL70QTC2ueUV4 lAZIuTRXL70QTC2ueUV2 = mvT7u2RrJCHJUcV6X0QQ_0.Piles.OrderBy((LAZIuTRXL70QTC2ueUV4 lAZIuTRXL70QTC2ueUV3) => Math.Abs(lAZIuTRXL70QTC2ueUV3.ViewU - aLiRXEhQ43D)).First();
			mvT7u2RrJCHJUcV6X0QQ_0.PileElement = lAZIuTRXL70QTC2ueUV2.Element;
			mvT7u2RrJCHJUcV6X0QQ_0.PileTopZ = lAZIuTRXL70QTC2ueUV2.WorldTopZ;
			mvT7u2RrJCHJUcV6X0QQ_0.PileTopViewY = lAZIuTRXL70QTC2ueUV2.ViewTopV;
			Log($"FindPilePositions: Best pile = {lAZIuTRXL70QTC2ueUV2.Element.Id}, WorldTopZ={mvT7u2RrJCHJUcV6X0QQ_0.PileTopZ:F4}, ViewTopV={mvT7u2RrJCHJUcV6X0QQ_0.PileTopViewY:F4}");
			mvT7u2RrJCHJUcV6X0QQ_0.PileTopRef = Y9XihHZtIlh(viewSection_0, lAZIuTRXL70QTC2ueUV2.Element, lAZIuTRXL70QTC2ueUV2.WorldTopZ);
			if (mvT7u2RrJCHJUcV6X0QQ_0.PileTopRef == null)
			{
				Log("FindPilePositions: WARNING - Không lấy được PileTopRef (cọc bị join vào đài?), sẽ dùng detail line ẩn.");
			}
		}
	}

	private Reference Y9XihHZtIlh(ViewSection viewSection_0, Element element_0, double double_0)
	{
		if (element_0 is FamilyInstance familyInstance)
		{
			try
			{
				Reference reference = familyInstance.GetReferences(FamilyInstanceReferenceType.Top)?.FirstOrDefault();
				if (reference != null)
				{
					Log("  TopRef from FamilyInstanceReferenceType.Top");
					return reference;
				}
			}
			catch
			{
			}
		}
		try
		{
			Options options = new Options
			{
				View = viewSection_0,
				ComputeReferences = true
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					if (!(item is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace && planarFace.FaceNormal.DotProduct(XYZ.BasisZ) > 0.9 && !(Math.Abs(planarFace.Origin.Z - double_0) >= 0.1) && planarFace.Reference != null)
						{
							Log("  TopRef from Geometry Face");
							return planarFace.Reference;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("  TryGetTopFaceReference error: " + ex.Message);
		}
		return null;
	}

	private void DPAihUTPCFR(ViewSection viewSection_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		XYZ origin = viewSection_0.Origin;
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		double num = 25.0 / 381.0;
		IList<Element> list = new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToElements();
		Log($"FindSlabs: {list.Count} floors in view");
		foreach (Element item in list)
		{
			if (item.Id == mvT7u2RrJCHJUcV6X0QQ_0.FoundationId || (mvT7u2RrJCHJUcV6X0QQ_0.LeanConcrete != null && item.Id == mvT7u2RrJCHJUcV6X0QQ_0.LeanConcrete.Id))
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				NrKihweCYfA(boundingBoxXYZ, origin, rightDirection, upDirection, out var double_, out var double_2, out var double_3, out var double_4);
				bool flag = double_ < mvT7u2RrJCHJUcV6X0QQ_0.LeftX - num;
				bool flag2 = double_2 > mvT7u2RrJCHJUcV6X0QQ_0.RightX + num;
				bool flag3 = !(double_4 <= mvT7u2RrJCHJUcV6X0QQ_0.BottomZ - num) && double_3 < mvT7u2RrJCHJUcV6X0QQ_0.TopZ + num;
				Log($"  Floor {item.Id}: U=[{double_:F4},{double_2:F4}], V=[{double_3:F4},{double_4:F4}], extL={flag}, extR={flag2}, zOverlap={flag3}");
				if (flag3 && (flag | flag2))
				{
					mvT7u2RrJCHJUcV6X0QQ_0.Slabs.Add(item);
					Log("    -> SLAB nhận (cần nét ngắt)");
				}
			}
		}
		Log($"FindSlabs: {mvT7u2RrJCHJUcV6X0QQ_0.Slabs.Count} slabs cần nét ngắt.");
	}

	private void LSbihLdVHEB(ViewSection viewSection_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		foreach (Element item in new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Grids).WhereElementIsNotElementType().ToElements()
			.ToList())
		{
			if (item is Grid grid && grid.Curve is Line)
			{
				mvT7u2RrJCHJUcV6X0QQ_0.IntersectingGrids.Add(grid);
			}
		}
	}

	private void CZCihC6hxYX(ViewSection viewSection_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		double BwBRXdYELCU = mvT7u2RrJCHJUcV6X0QQ_0.WorldTopZ;
		double qa3RXpEoq2S = mvT7u2RrJCHJUcV6X0QQ_0.WorldLeftX;
		double H2kRXt1ywx0 = mvT7u2RrJCHJUcV6X0QQ_0.WorldRightX;
		double eH0R0sRau17 = (qa3RXpEoq2S + H2kRXt1ywx0) / 2.0;
		Log($"FindColumnAbove: foundationCenter={eH0R0sRau17:F4}, WorldTopZ={BwBRXdYELCU:F4} (ViewTopZ={mvT7u2RrJCHJUcV6X0QQ_0.TopZ:F4})");
		XYZ XJcR0n7VWG8 = viewSection_0.RightDirection;
		_ = viewSection_0.UpDirection;
		XYZ gjHRXzHvUvJ = viewSection_0.ViewDirection;
		List<Element> list = new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements()
			.Where((Element e) =>
			{
				BoundingBoxXYZ boundingBoxXYZ2 = e.get_BoundingBox((View)viewSection_0);
				if (boundingBoxXYZ2 == null)
				{
					return false;
				}
				bool flag = !(boundingBoxXYZ2.Min.Z > BwBRXdYELCU + 1.0) && boundingBoxXYZ2.Max.Z >= BwBRXdYELCU;
				bool flag2 = !(boundingBoxXYZ2.Max.X <= qa3RXpEoq2S) && boundingBoxXYZ2.Min.X < H2kRXt1ywx0;
				bool flag3 = true;
				if (e.Location is LocationCurve locationCurve)
				{
					XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize();
					double num = Math.Abs(xYZ.DotProduct(XYZ.BasisZ));
					double num2 = Math.Abs(xYZ.DotProduct(gjHRXzHvUvJ));
					flag3 = !(num <= 0.7) && num2 < 0.5;
				}
				else if (e.Location is LocationPoint)
				{
					flag3 = true;
				}
				Log($"  Column {e.Id}: BB=({boundingBoxXYZ2.Min.X:F2},{boundingBoxXYZ2.Min.Z:F2})-({boundingBoxXYZ2.Max.X:F2},{boundingBoxXYZ2.Max.Z:F2}), zOk={flag}, xOk={flag2}, dirOk={flag3}");
				return flag & flag2 & flag3;
			})
			.ToList();
		Log($"FindColumnAbove: Found {list.Count} columns (after direction filter)");
		List<Element> list2 = new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements()
			.Where((Element e) =>
			{
				BoundingBoxXYZ boundingBoxXYZ2 = e.get_BoundingBox((View)viewSection_0);
				if (boundingBoxXYZ2 != null)
				{
					bool flag = !(boundingBoxXYZ2.Min.Z > BwBRXdYELCU + 1.0) && boundingBoxXYZ2.Max.Z >= BwBRXdYELCU;
					bool flag2 = !(boundingBoxXYZ2.Max.X <= qa3RXpEoq2S) && boundingBoxXYZ2.Min.X < H2kRXt1ywx0;
					bool flag3 = false;
					if (e.Location is LocationCurve locationCurve)
					{
						XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize();
						double num = Math.Abs(xYZ.DotProduct(XJcR0n7VWG8));
						double num2 = Math.Abs(xYZ.DotProduct(gjHRXzHvUvJ));
						flag3 = !(num <= 0.7) && num2 < 0.5;
						Log($"    Beam dir check: dotRight={num:F3}, dotViewDir={num2:F3}, dirOk={flag3}");
					}
					Log($"  Beam {e.Id}: BB=({boundingBoxXYZ2.Min.X:F2},{boundingBoxXYZ2.Min.Z:F2})-({boundingBoxXYZ2.Max.X:F2},{boundingBoxXYZ2.Max.Z:F2}), zOk={flag}, xOk={flag2}, dirOk={flag3}");
					return flag & flag2 & flag3;
				}
				return false;
			})
			.ToList();
		Log($"FindColumnAbove: Found {list2.Count} beams (after direction filter)");
		if (list.Any())
		{
			Element element = (mvT7u2RrJCHJUcV6X0QQ_0.ColumnAbove = list.OrderBy((Element c) =>
			{
				BoundingBoxXYZ boundingBoxXYZ2 = c.get_BoundingBox((View)viewSection_0);
				return Math.Abs((boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) / 2.0 - eH0R0sRau17);
			}).First());
			BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)viewSection_0);
			mvT7u2RrJCHJUcV6X0QQ_0.ColumnLeftX = boundingBoxXYZ.Min.X;
			mvT7u2RrJCHJUcV6X0QQ_0.ColumnRightX = boundingBoxXYZ.Max.X;
			mvT7u2RrJCHJUcV6X0QQ_0.ColumnTopZ = boundingBoxXYZ.Max.Z;
			mvT7u2RrJCHJUcV6X0QQ_0.ColumnBottomZ = boundingBoxXYZ.Min.Z;
			Log($"FindColumnAbove: SELECTED COLUMN {element.Category.Name} Id={element.Id}, X=[{mvT7u2RrJCHJUcV6X0QQ_0.ColumnLeftX:F4}, {mvT7u2RrJCHJUcV6X0QQ_0.ColumnRightX:F4}], Z=[{mvT7u2RrJCHJUcV6X0QQ_0.ColumnBottomZ:F4}, {mvT7u2RrJCHJUcV6X0QQ_0.ColumnTopZ:F4}]");
		}
		else
		{
			Log("FindColumnAbove: No column found above foundation.");
		}
		if (list2.Any())
		{
			Element element3 = (mvT7u2RrJCHJUcV6X0QQ_0.BeamAbove = list2.OrderBy((Element b) =>
			{
				BoundingBoxXYZ boundingBoxXYZ2 = b.get_BoundingBox((View)viewSection_0);
				return Math.Abs((boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) / 2.0 - eH0R0sRau17);
			}).First());
			Log($"FindColumnAbove: SELECTED BEAM {element3.Category.Name} Id={element3.Id}");
		}
		else
		{
			Log("FindColumnAbove: No beam found above foundation.");
		}
	}

	private void vq9ihiwa1rP(ViewSection viewSection_0, Element element_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		if (mvT7u2RrJCHJUcV6X0QQ_0.TopRef == null || mvT7u2RrJCHJUcV6X0QQ_0.BottomRef == null)
		{
			return;
		}
		DimensionType dimensionType = IMnihMZL5HC(VI3ihS2FNnV.SelectedDimTypeName);
		if (dimensionType == null)
		{
			return;
		}
		XYZ jc8R0UbGGYw = viewSection_0.RightDirection;
		XYZ KuaR0LOYRpM = viewSection_0.UpDirection;
		XYZ JEuR0CIpgAM = viewSection_0.ViewDirection;
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)viewSection_0);
		XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		double dI7R0i1c5n2 = (xYZ - viewSection_0.Origin).DotProduct(JEuR0CIpgAM);
		double num = VI3ihS2FNnV.DimOffsetHeight / 304.8;
		double num2 = mvT7u2RrJCHJUcV6X0QQ_0.LeftX - num;
		List<Tuple<double, Reference, string>> HwFR0e04n3G = new List<Tuple<double, Reference, string>>();
		URrih0mVDVs(mvT7u2RrJCHJUcV6X0QQ_0.TopZ, mvT7u2RrJCHJUcV6X0QQ_0.TopRef, "Đỉnh móng");
		URrih0mVDVs(mvT7u2RrJCHJUcV6X0QQ_0.BottomZ, mvT7u2RrJCHJUcV6X0QQ_0.BottomRef, "Đáy móng");
		if (mvT7u2RrJCHJUcV6X0QQ_0.Piles.Any())
		{
			Reference object_ = mvT7u2RrJCHJUcV6X0QQ_0.PileTopRef ?? ub1ihesDEYE(viewSection_0, mvT7u2RrJCHJUcV6X0QQ_0.PileTopViewY, mvT7u2RrJCHJUcV6X0QQ_0.LeftX, dI7R0i1c5n2, "PileTop");
			URrih0mVDVs(mvT7u2RrJCHJUcV6X0QQ_0.PileTopViewY, object_, "Đỉnh cọc (ngàm)");
		}
		if (mvT7u2RrJCHJUcV6X0QQ_0.HasLeanConcrete)
		{
			Reference object_2 = mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomRef ?? ub1ihesDEYE(viewSection_0, mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomZ, mvT7u2RrJCHJUcV6X0QQ_0.LeftX, dI7R0i1c5n2, "LeanBottom");
			URrih0mVDVs(mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomZ, object_2, "Đáy BT lót");
		}
		HwFR0e04n3G = HwFR0e04n3G.OrderByDescending((Tuple<double, Reference, string> x) => x.Item1).ToList();
		Log($"CreateHeightDimensions: {HwFR0e04n3G.Count} mốc: {string.Join(" | ", HwFR0e04n3G.Select((Tuple<double, Reference, string> x) => $"{x.Item3}@{x.Item1:F4}"))}");
		if (HwFR0e04n3G.Count >= 2)
		{
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (Tuple<double, Reference, string> item2 in HwFR0e04n3G)
			{
				referenceArray.Append(item2.Item2);
			}
			double item = HwFR0e04n3G.Last().Item1;
			Line line = Line.CreateBound(d3EihXXQ6ay(num2, HwFR0e04n3G.First().Item1), d3EihXXQ6ay(num2, item - 2.0));
			try
			{
				uUNihygoBGI.Create.NewDimension(viewSection_0, line, referenceArray, dimensionType);
				Log($"CreateHeightDimensions: Detail dim OK ({referenceArray.Size} refs)");
			}
			catch (Exception ex)
			{
				Log("CreateHeightDimensions: Detail dim FAILED - " + ex.Message);
			}
		}
		ReferenceArray referenceArray2 = new ReferenceArray();
		referenceArray2.Append(mvT7u2RrJCHJUcV6X0QQ_0.TopRef);
		referenceArray2.Append(mvT7u2RrJCHJUcV6X0QQ_0.BottomRef);
		double num3 = M5Sih9leJXV(dimensionType);
		double num4 = (double)viewSection_0.Scale * num3;
		double double_ = num2 - num4;
		Line line2 = Line.CreateBound(d3EihXXQ6ay(double_, mvT7u2RrJCHJUcV6X0QQ_0.TopZ), d3EihXXQ6ay(double_, mvT7u2RrJCHJUcV6X0QQ_0.BottomZ - 2.0));
		try
		{
			uUNihygoBGI.Create.NewDimension(viewSection_0, line2, referenceArray2, dimensionType);
			Log("CreateHeightDimensions: Total dim OK");
		}
		catch (Exception ex2)
		{
			Log("CreateHeightDimensions: Total dim FAILED - " + ex2.Message);
		}
		void URrih0mVDVs(double num5, object obj, object item2)
		{
			if (obj != null && !HwFR0e04n3G.Any((Tuple<double, Reference, string> x) => Math.Abs(x.Item1 - num5) < 0.001))
			{
				HwFR0e04n3G.Add(Tuple.Create(num5, (Reference)obj, (string)item2));
			}
		}
		XYZ d3EihXXQ6ay(double num5, double num6)
		{
			return viewSection_0.Origin + jc8R0UbGGYw * num5 + KuaR0LOYRpM * num6 + JEuR0CIpgAM * dI7R0i1c5n2;
		}
	}

	private Reference ub1ihesDEYE(ViewSection viewSection_0, double double_0, double double_1, double double_2, string string_0)
	{
		try
		{
			XYZ rightDirection = viewSection_0.RightDirection;
			XYZ upDirection = viewSection_0.UpDirection;
			XYZ viewDirection = viewSection_0.ViewDirection;
			double num = 0.0032808398950131233;
			XYZ endpoint = viewSection_0.Origin + rightDirection * (double_1 - num) + upDirection * double_0 + viewDirection * double_2;
			XYZ endpoint2 = viewSection_0.Origin + rightDirection * (double_1 + num) + upDirection * double_0 + viewDirection * double_2;
			DetailCurve detailCurve = uUNihygoBGI.Create.NewDetailCurve(viewSection_0, Line.CreateBound(endpoint, endpoint2));
			MLWihlbxcWl(detailCurve);
			Log($"  Hidden ref '{string_0}' created at V={double_0:F4}");
			return detailCurve.GeometryCurve.Reference ?? new Reference(detailCurve);
		}
		catch (Exception ex)
		{
			Log("  Hidden ref '" + string_0 + "' FAILED: " + ex.Message);
			return null;
		}
	}

	private void MLWihlbxcWl(DetailCurve detailCurve_0)
	{
		try
		{
			GraphicsStyle graphicsStyle = new FilteredElementCollector(uUNihygoBGI).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle gs) => gs.Name.IndexOf("Invisible", StringComparison.OrdinalIgnoreCase) >= 0);
			if (graphicsStyle != null)
			{
				detailCurve_0.LineStyle = graphicsStyle;
			}
		}
		catch
		{
		}
	}

	private DimensionType IMnihMZL5HC(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return null;
		}
		return new FilteredElementCollector(uUNihygoBGI).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType x) => x.Name == string_0);
	}

	private double M5Sih9leJXV(DimensionType dimensionType_0)
	{
		try
		{
			if (dimensionType_0 != null)
			{
				Parameter parameter = ((Element)dimensionType_0).get_Parameter(BuiltInParameter.DIM_STYLE_DIM_LINE_SNAP_DIST);
				if (parameter != null && parameter.HasValue)
				{
					double num = parameter.AsDouble();
					if (num > 0.0)
					{
						return num;
					}
				}
			}
		}
		catch
		{
		}
		return 0.008202099737532808;
	}

	private void YYMihxiOcIt(ViewSection viewSection_0, Element element_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		_003C_003Ec__DisplayClass35_0 obj = new _003C_003Ec__DisplayClass35_0();
		obj.v1YR0ccDQwb = viewSection_0;
		obj.EowR0D210Pl = this;
		if (mvT7u2RrJCHJUcV6X0QQ_0.LeftRef == null || mvT7u2RrJCHJUcV6X0QQ_0.RightRef == null)
		{
			return;
		}
		obj.z1gR0h2rJs2 = IMnihMZL5HC(VI3ihS2FNnV.SelectedDimTypeName);
		if (obj.z1gR0h2rJs2 == null)
		{
			return;
		}
		obj.x1IR0T0bLg2 = obj.v1YR0ccDQwb.RightDirection;
		obj.qhqR03QiJMJ = obj.v1YR0ccDQwb.UpDirection;
		obj.f19R0ZWur6p = obj.v1YR0ccDQwb.ViewDirection;
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)obj.v1YR0ccDQwb);
		XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		obj.W73R0Pt3GiL = (xYZ - obj.v1YR0ccDQwb.Origin).DotProduct(obj.f19R0ZWur6p);
		double num = ((!mvT7u2RrJCHJUcV6X0QQ_0.HasLeanConcrete || mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomRef == null) ? mvT7u2RrJCHJUcV6X0QQ_0.BottomZ : mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomZ);
		double num2 = VI3ihS2FNnV.DimOffsetBottom / 304.8;
		obj.bEwR0bImSQe = num - num2;
		Log($"CreateBottomDimensions: scalarYBase={num:F4}, offset={num2:F4}, dimViewY={obj.bEwR0bImSQe:F4}");
		obj.GL3R0B2OxjW = mvT7u2RrJCHJUcV6X0QQ_0.LeftX - 5.0;
		obj.PPlR0GZuqIG = mvT7u2RrJCHJUcV6X0QQ_0.RightX + 5.0;
		List<LAZIuTRXL70QTC2ueUV4> list = new List<LAZIuTRXL70QTC2ueUV4>();
		foreach (LAZIuTRXL70QTC2ueUV4 p in mvT7u2RrJCHJUcV6X0QQ_0.Piles.OrderBy((LAZIuTRXL70QTC2ueUV4 x) => x.ViewU))
		{
			if (!list.Any((LAZIuTRXL70QTC2ueUV4 u) => Math.Abs(u.ViewU - p.ViewU) < 125.0 / 762.0))
			{
				list.Add(p);
			}
		}
		obj.JLLR0RUdEBU = new List<Tuple<double, Reference, string>>();
		obj.xVWR0Ju3grf = 25.0 / 762.0;
		if (mvT7u2RrJCHJUcV6X0QQ_0.HasLeanConcrete && mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteLeftX < mvT7u2RrJCHJUcV6X0QQ_0.LeftX - obj.xVWR0Ju3grf)
		{
			Reference r = mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteLeftRef ?? RQSihmKNboP(obj.v1YR0ccDQwb, mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteLeftX, mvT7u2RrJCHJUcV6X0QQ_0.BottomZ, obj.W73R0Pt3GiL, "LeanLeft");
			obj.fJbR0jhjj3l(mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteLeftX, r, "BT lot trai");
		}
		obj.fJbR0jhjj3l(mvT7u2RrJCHJUcV6X0QQ_0.LeftX, mvT7u2RrJCHJUcV6X0QQ_0.LeftRef, "Dai trai");
		foreach (LAZIuTRXL70QTC2ueUV4 item in list)
		{
			if (item.ViewU > mvT7u2RrJCHJUcV6X0QQ_0.LeftX + obj.xVWR0Ju3grf && item.ViewU < mvT7u2RrJCHJUcV6X0QQ_0.RightX - obj.xVWR0Ju3grf)
			{
				try
				{
					double bottomZ = mvT7u2RrJCHJUcV6X0QQ_0.BottomZ;
					double num3 = 0.0032808398950131233;
					DetailCurve detailCurve = uUNihygoBGI.Create.NewDetailCurve(obj.v1YR0ccDQwb, Line.CreateBound(obj.vhZR0mAj53D(item.ViewU, bottomZ - num3), obj.vhZR0mAj53D(item.ViewU, bottomZ + num3)));
					MLWihlbxcWl(detailCurve);
					Reference r2 = detailCurve.GeometryCurve.Reference ?? new Reference(detailCurve);
					obj.fJbR0jhjj3l(item.ViewU, r2, "Tim coc (" + item.Why + ")");
					Log($"CreateBottomDimensions: Tim coc ({item.Why}) tai U={item.ViewU:F4}");
				}
				catch (Exception ex)
				{
					Log("CreateBottomDimensions: Pile line error: " + ex.Message);
				}
			}
		}
		obj.fJbR0jhjj3l(mvT7u2RrJCHJUcV6X0QQ_0.RightX, mvT7u2RrJCHJUcV6X0QQ_0.RightRef, "Dai phai");
		if (mvT7u2RrJCHJUcV6X0QQ_0.HasLeanConcrete && !(mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteRightX <= mvT7u2RrJCHJUcV6X0QQ_0.RightX + obj.xVWR0Ju3grf))
		{
			Reference r3 = mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteRightRef ?? RQSihmKNboP(obj.v1YR0ccDQwb, mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteRightX, mvT7u2RrJCHJUcV6X0QQ_0.BottomZ, obj.W73R0Pt3GiL, "LeanRight");
			obj.fJbR0jhjj3l(mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteRightX, r3, "BT lot phai");
		}
		obj.JLLR0RUdEBU = obj.JLLR0RUdEBU.OrderBy((Tuple<double, Reference, string> x) => x.Item1).ToList();
		obj.Y99R0v7J154 = (double)obj.v1YR0ccDQwb.Scale * M5Sih9leJXV(obj.z1gR0h2rJs2);
		obj.row = 0;
		if (obj.JLLR0RUdEBU.Count >= 2)
		{
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (Tuple<double, Reference, string> item2 in obj.JLLR0RUdEBU)
			{
				referenceArray.Append(item2.Item2);
			}
			obj.jm8R0NpX4oK(referenceArray, "Hang chi tiet");
		}
		ReferenceArray referenceArray2 = new ReferenceArray();
		referenceArray2.Append(mvT7u2RrJCHJUcV6X0QQ_0.LeftRef);
		referenceArray2.Append(mvT7u2RrJCHJUcV6X0QQ_0.RightRef);
		obj.jm8R0NpX4oK(referenceArray2, "Hang tong (canh dai mong)");
	}

	private Reference RQSihmKNboP(ViewSection viewSection_0, double double_0, double double_1, double double_2, string string_0)
	{
		try
		{
			XYZ rightDirection = viewSection_0.RightDirection;
			XYZ upDirection = viewSection_0.UpDirection;
			XYZ viewDirection = viewSection_0.ViewDirection;
			double num = 0.0032808398950131233;
			XYZ endpoint = viewSection_0.Origin + rightDirection * double_0 + upDirection * (double_1 - num) + viewDirection * double_2;
			XYZ endpoint2 = viewSection_0.Origin + rightDirection * double_0 + upDirection * (double_1 + num) + viewDirection * double_2;
			DetailCurve detailCurve = uUNihygoBGI.Create.NewDetailCurve(viewSection_0, Line.CreateBound(endpoint, endpoint2));
			MLWihlbxcWl(detailCurve);
			Log($"  Hidden ref '{string_0}' created at U={double_0:F4}");
			return detailCurve.GeometryCurve.Reference ?? new Reference(detailCurve);
		}
		catch (Exception ex)
		{
			Log("  Hidden ref '" + string_0 + "' FAILED: " + ex.Message);
			return null;
		}
	}

	private void yH3ihjcr8GJ(ViewSection viewSection_0, Element element_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		if (mvT7u2RrJCHJUcV6X0QQ_0.TopRef == null && mvT7u2RrJCHJUcV6X0QQ_0.BottomRef == null)
		{
			return;
		}
		SpotDimensionType spotDimensionType = null;
		if (!string.IsNullOrEmpty(VI3ihS2FNnV.SelectedSpotElevationTypeName))
		{
			spotDimensionType = new FilteredElementCollector(uUNihygoBGI).OfClass(typeof(SpotDimensionType)).Cast<SpotDimensionType>().FirstOrDefault((SpotDimensionType spotDimensionType_0) => spotDimensionType_0.Name == VI3ihS2FNnV.SelectedSpotElevationTypeName);
		}
		if (spotDimensionType == null)
		{
			spotDimensionType = new FilteredElementCollector(uUNihygoBGI).OfClass(typeof(SpotDimensionType)).Cast<SpotDimensionType>().FirstOrDefault();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 2);
		defaultInterpolatedStringHandler.AppendLiteral("CreateSpotElevations: SpotType=");
		object obj;
		if (spotDimensionType != null)
		{
			obj = spotDimensionType.Name;
			if (obj != null)
			{
				goto IL_00aa;
			}
		}
		else
		{
			obj = null;
		}
		obj = "NULL";
		goto IL_00aa;
		IL_00aa:
		defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
		defaultInterpolatedStringHandler.AppendLiteral(", Setting='");
		defaultInterpolatedStringHandler.AppendFormatted(VI3ihS2FNnV.SelectedSpotElevationTypeName);
		defaultInterpolatedStringHandler.AppendLiteral("'");
		Log(defaultInterpolatedStringHandler.ToStringAndClear());
		if (spotDimensionType == null)
		{
			Log("CreateSpotElevations: NO SpotDimensionType found!");
			return;
		}
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ viewDirection = viewSection_0.ViewDirection;
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox((View)viewSection_0);
		double num = ((boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0 - viewSection_0.Origin).DotProduct(viewDirection);
		double num2 = VI3ihS2FNnV.ElevationOffsetX / 304.8;
		double num3 = VI3ihS2FNnV.DimOffsetHeight / 304.8;
		double num4 = mvT7u2RrJCHJUcV6X0QQ_0.LeftX - num3 - num2;
		double x = (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0;
		double y = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
		if (mvT7u2RrJCHJUcV6X0QQ_0.TopRef != null)
		{
			XYZ xYZ = new XYZ(x, y, mvT7u2RrJCHJUcV6X0QQ_0.WorldTopZ);
			XYZ bend = viewSection_0.Origin + rightDirection * (num4 + 0.5) + upDirection * mvT7u2RrJCHJUcV6X0QQ_0.TopZ + viewDirection * num;
			XYZ end = viewSection_0.Origin + rightDirection * num4 + upDirection * mvT7u2RrJCHJUcV6X0QQ_0.TopZ + viewDirection * num;
			Log($"CreateSpotElevations: TOP - ptOrigin(world)={xYZ}, WorldTopZ={mvT7u2RrJCHJUcV6X0QQ_0.WorldTopZ:F4}");
			try
			{
				SpotDimension spotDimension = uUNihygoBGI.Create.NewSpotElevation(viewSection_0, mvT7u2RrJCHJUcV6X0QQ_0.TopRef, xYZ, bend, end, xYZ, hasLeader: true);
				if (spotDimension != null && spotDimensionType != null)
				{
					spotDimension.ChangeTypeId(spotDimensionType.Id);
				}
				Log($"CreateSpotElevations: TOP spot created! Id={spotDimension?.Id}, Type={spotDimensionType?.Name}");
			}
			catch (Exception ex)
			{
				Log("CreateSpotElevations: TOP FAILED - " + ex.Message);
			}
		}
		else
		{
			Log("CreateSpotElevations: TopRef is NULL");
		}
		Reference reference = mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomRef ?? mvT7u2RrJCHJUcV6X0QQ_0.BottomRef;
		double num5 = mvT7u2RrJCHJUcV6X0QQ_0.WorldBottomZ;
		if (mvT7u2RrJCHJUcV6X0QQ_0.HasLeanConcrete && mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomRef != null)
		{
			num5 = mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteWorldBottomZ;
		}
		double num6 = ((mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomRef != null) ? mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomZ : mvT7u2RrJCHJUcV6X0QQ_0.BottomZ);
		Log($"CreateSpotElevations: BOT ref={reference != null}, worldBotZ={num5:F4}, useLeanConcrete={mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomRef != null}");
		if (reference != null)
		{
			XYZ xYZ2 = new XYZ(x, y, num5);
			XYZ bend2 = viewSection_0.Origin + rightDirection * (num4 + 0.5) + upDirection * num6 + viewDirection * num;
			XYZ end2 = viewSection_0.Origin + rightDirection * num4 + upDirection * num6 + viewDirection * num;
			Log($"CreateSpotElevations: BOT - ptOrigin(world)={xYZ2}, worldBotZ={num5:F4}");
			try
			{
				SpotDimension spotDimension2 = uUNihygoBGI.Create.NewSpotElevation(viewSection_0, reference, xYZ2, bend2, end2, xYZ2, hasLeader: true);
				if (spotDimension2 != null && spotDimensionType != null)
				{
					spotDimension2.ChangeTypeId(spotDimensionType.Id);
				}
				Log($"CreateSpotElevations: BOT spot created! Id={spotDimension2?.Id}, Type={spotDimensionType?.Name}");
				return;
			}
			catch (Exception ex2)
			{
				Log("CreateSpotElevations: BOT FAILED - " + ex2.Message);
				return;
			}
		}
		Log("CreateSpotElevations: BotRef is NULL");
	}

	private void U8tihNWV0Lh(ViewSection viewSection_0, Element element_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		if (VI3ihS2FNnV.TagOptionMode != 1)
		{
			GTHihcosrmP(viewSection_0, element_0, mvT7u2RrJCHJUcV6X0QQ_0);
		}
		else
		{
			bVCihTiO1qs(viewSection_0, element_0, mvT7u2RrJCHJUcV6X0QQ_0);
		}
	}

	private void GTHihcosrmP(ViewSection viewSection_0, Element element_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		List<Rebar> list = new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().Cast<Rebar>()
			.ToList();
		if (!list.Any())
		{
			return;
		}
		List<IeBudpRXb2iZOvVOsOnQ> list2 = new List<IeBudpRXb2iZOvVOsOnQ>();
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ viewDirection = viewSection_0.ViewDirection;
		foreach (Rebar item in list)
		{
			if (item.IsHidden(viewSection_0))
			{
				continue;
			}
			Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			object obj;
			if (parameter == null)
			{
				obj = null;
			}
			else
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_046e;
				}
			}
			obj = "";
			goto IL_046e;
			IL_046e:
			string text = (string)obj;
			string text2 = "";
			if (string.IsNullOrEmpty(VI3ihS2FNnV.TopLayerComment) || text.IndexOf(VI3ihS2FNnV.TopLayerComment, StringComparison.OrdinalIgnoreCase) < 0 || !VI3ihS2FNnV.IsTagTopRebar)
			{
				if (string.IsNullOrEmpty(VI3ihS2FNnV.BottomLayerComment) || text.IndexOf(VI3ihS2FNnV.BottomLayerComment, StringComparison.OrdinalIgnoreCase) < 0 || !VI3ihS2FNnV.IsTagBottomRebar)
				{
					if (string.IsNullOrEmpty(VI3ihS2FNnV.SideHorizontalLayerComment) || text.IndexOf(VI3ihS2FNnV.SideHorizontalLayerComment, StringComparison.OrdinalIgnoreCase) < 0 || !VI3ihS2FNnV.IsTagSideRebar)
					{
						if (string.IsNullOrEmpty(VI3ihS2FNnV.SideVerticalLayerComment) || text.IndexOf(VI3ihS2FNnV.SideVerticalLayerComment, StringComparison.OrdinalIgnoreCase) < 0 || !VI3ihS2FNnV.IsTagVerticalRebar)
						{
							if (!string.IsNullOrEmpty(VI3ihS2FNnV.ConstructionLayerComment) && text.IndexOf(VI3ihS2FNnV.ConstructionLayerComment, StringComparison.OrdinalIgnoreCase) >= 0 && VI3ihS2FNnV.IsTagVerticalRebar)
							{
								text2 = "construction";
							}
						}
						else
						{
							text2 = "vertical";
						}
					}
					else
					{
						text2 = "side";
					}
				}
				else
				{
					text2 = "bottom";
				}
			}
			else
			{
				text2 = "top";
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = XATihPU8nno(item, viewSection_0, mvT7u2RrJCHJUcV6X0QQ_0, text);
			}
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			FamilySymbol familySymbol = null;
			switch (text2)
			{
			case "top":
			case "bottom":
				familySymbol = pEYihGs4pj5(VI3ihS2FNnV.SelectedMainTagTypeName);
				break;
			case "vertical":
			case "construction":
				familySymbol = pEYihGs4pj5(VI3ihS2FNnV.SelectedVerticalTagTypeName);
				break;
			case "side":
				familySymbol = pEYihGs4pj5(VI3ihS2FNnV.SelectedSideTagTypeName);
				break;
			}
			if (familySymbol == null)
			{
				continue;
			}
			Reference reference = null;
			try
			{
				IList<Subelement> subelements = item.GetSubelements();
				if (subelements != null && subelements.Count > 0)
				{
					reference = lwYihJnbCf0(item, viewSection_0);
				}
			}
			catch
			{
			}
			if (reference == null)
			{
				reference = new Reference(item);
			}
			bool bool_ = false;
			XYZ xYZ = SdAihbvmwHb(item, viewSection_0, text2, out bool_);
			if (xYZ == null)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)viewSection_0);
				if (boundingBoxXYZ != null)
				{
					xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				}
			}
			if (xYZ != null && (text2 == "top" || text2 == "bottom"))
			{
				if (!bool_)
				{
					double num = mvT7u2RrJCHJUcV6X0QQ_0.RightX - 0.49212598425196846;
					double num2 = (xYZ - viewSection_0.Origin).DotProduct(upDirection);
					double num3 = (xYZ - viewSection_0.Origin).DotProduct(viewSection_0.ViewDirection);
					xYZ = viewSection_0.Origin + rightDirection * num + upDirection * num2 + viewSection_0.ViewDirection * num3;
					Log($"Parallel bar: overrode LeaderEnd X to {num:F4} (150mm from RightX={mvT7u2RrJCHJUcV6X0QQ_0.RightX:F4})");
				}
				else
				{
					XYZ xYZ2 = xR2ihv9HU5L(item, viewSection_0, 2, out var reference_);
					if (xYZ2 != null)
					{
						xYZ = xYZ2;
						if (reference_ != null)
						{
							reference = reference_;
						}
						Log($"Dot bar: found 2nd dot from right at X={(xYZ2 - viewSection_0.Origin).DotProduct(rightDirection):F4}");
					}
				}
			}
			if (xYZ != null)
			{
				list2.Add(new IeBudpRXb2iZOvVOsOnQ
				{
					Rebar = item,
					LayerType = text2,
					IsDot = bool_,
					TagReference = reference,
					LeaderEnd = xYZ,
					TagType = familySymbol,
					Z_Score = (xYZ - viewSection_0.Origin).DotProduct(upDirection)
				});
			}
		}
		list2 = list2.OrderByDescending((IeBudpRXb2iZOvVOsOnQ r) => r.Z_Score).ToList();
		Log($"Total Tags to create: {list2.Count}");
		double num4 = VI3ihS2FNnV.TagOffsetX / 304.8;
		double num5 = VI3ihS2FNnV.TagVerticalOffsetX / 304.8;
		double num6 = VI3ihS2FNnV.TagTopParallelOffsetY / 304.8;
		double num7 = VI3ihS2FNnV.TagTopDotOffsetY / 304.8;
		double num8 = VI3ihS2FNnV.TagBotParallelOffsetY / 304.8;
		double num9 = VI3ihS2FNnV.TagBotDotOffsetY / 304.8;
		double num10 = VI3ihS2FNnV.TagSideOffsetY / 304.8;
		double num11 = VI3ihS2FNnV.TagVerticalOffsetY / 304.8;
		Log($"Tag Offsets (mm): TopPar={VI3ihS2FNnV.TagTopParallelOffsetY}, TopDot={VI3ihS2FNnV.TagTopDotOffsetY}, BotPar={VI3ihS2FNnV.TagBotParallelOffsetY}, BotDot={VI3ihS2FNnV.TagBotDotOffsetY}, Side={VI3ihS2FNnV.TagSideOffsetY}, Vert={VI3ihS2FNnV.TagVerticalOffsetY}, VertX={VI3ihS2FNnV.TagVerticalOffsetX}");
		BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox((View)viewSection_0);
		_ = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
		double num12 = mvT7u2RrJCHJUcV6X0QQ_0.RightX + num4;
		double num13 = mvT7u2RrJCHJUcV6X0QQ_0.RightX + num5;
		foreach (IeBudpRXb2iZOvVOsOnQ item2 in list2)
		{
			double z_Score = item2.Z_Score;
			double num14 = 0.0;
			if (!(item2.LayerType == "top") || item2.IsDot)
			{
				if (item2.LayerType == "top" && item2.IsDot)
				{
					num14 = num7;
				}
				else if (item2.LayerType == "bottom" && !item2.IsDot)
				{
					num14 = 0.0 - num8;
				}
				else if (item2.LayerType == "bottom" && item2.IsDot)
				{
					num14 = 0.0 - num9;
				}
				else if (item2.LayerType == "side")
				{
					num14 = num10;
				}
				else if (item2.LayerType == "vertical" || item2.LayerType == "construction")
				{
					num14 = num11;
				}
			}
			else
			{
				num14 = num6;
			}
			double num15 = z_Score + num14;
			double num16 = (item2.LeaderEnd - viewSection_0.Origin).DotProduct(viewDirection);
			double num17 = ((!(item2.LayerType == "vertical") && !(item2.LayerType == "construction")) ? num12 : num13);
			XYZ xYZ3 = viewSection_0.Origin + rightDirection * num17 + upDirection * num15 + viewDirection * num16;
			Log($"Tag {item2.LayerType}: RebarViewY={z_Score:F4}, Offset={num14:F4}, TargetViewY={num15:F4}");
			try
			{
				IndependentTag independentTag = IndependentTag.Create(uUNihygoBGI, viewSection_0.Id, item2.TagReference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ3);
				if (independentTag == null)
				{
					continue;
				}
				try
				{
					independentTag.ChangeTypeId(item2.TagType.Id);
				}
				catch
				{
				}
				independentTag.LeaderEndCondition = LeaderEndCondition.Free;
				independentTag.TagHeadPosition = xYZ3;
				independentTag.SetLeaderEnd(item2.TagReference, item2.LeaderEnd);
				if (!(item2.LayerType == "top") && !(item2.LayerType == "bottom"))
				{
					double num18 = (item2.LeaderEnd - viewSection_0.Origin).DotProduct(rightDirection);
					XYZ xYZ4 = viewSection_0.Origin + rightDirection * num18 + upDirection * num15 + viewDirection * num16;
					independentTag.SetLeaderEnd(item2.TagReference, xYZ4);
					try
					{
						independentTag.SetLeaderElbow(item2.TagReference, xYZ4);
					}
					catch
					{
					}
				}
				else
				{
					double num19 = (item2.LeaderEnd - viewSection_0.Origin).DotProduct(rightDirection);
					XYZ elbowPosition = viewSection_0.Origin + rightDirection * num19 + upDirection * num15 + viewDirection * num16;
					try
					{
						independentTag.SetLeaderElbow(item2.TagReference, elbowPosition);
					}
					catch
					{
					}
				}
			}
			catch (Exception ex)
			{
				Log($"Failed to tag rebar {item2.Rebar.Id}: {ex.Message}");
			}
		}
	}

	private void bVCihTiO1qs(ViewSection viewSection_0, Element element_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		List<Rebar> list = new FilteredElementCollector(uUNihygoBGI, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().Cast<Rebar>()
			.ToList();
		if (!list.Any())
		{
			return;
		}
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ viewDirection = viewSection_0.ViewDirection;
		FamilySymbol familySymbol = pEYihGs4pj5(VI3ihS2FNnV.SelectedLeftTagTypeName) ?? pEYihGs4pj5(VI3ihS2FNnV.SelectedMainTagTypeName);
		FamilySymbol familySymbol2 = pEYihGs4pj5(VI3ihS2FNnV.SelectedRightTagTypeName) ?? pEYihGs4pj5(VI3ihS2FNnV.SelectedMainTagTypeName);
		FamilySymbol familySymbol3 = pEYihGs4pj5(VI3ihS2FNnV.SelectedSideTagTypeName);
		FamilySymbol familySymbol4 = pEYihGs4pj5(VI3ihS2FNnV.SelectedVerticalTagTypeName);
		double num = VI3ihS2FNnV.TopTagOffsetMM / 304.8;
		double num2 = VI3ihS2FNnV.BottomTagOffsetMM / 304.8;
		double num3 = VI3ihS2FNnV.ShoulderLengthMM / 304.8;
		double num4 = VI3ihS2FNnV.LongitudinalTagShiftMM / 304.8;
		double num5 = (mvT7u2RrJCHJUcV6X0QQ_0.LeftX + mvT7u2RrJCHJUcV6X0QQ_0.RightX) / 2.0;
		double topZ = mvT7u2RrJCHJUcV6X0QQ_0.TopZ;
		double num6 = mvT7u2RrJCHJUcV6X0QQ_0.BottomZ;
		if (mvT7u2RrJCHJUcV6X0QQ_0.HasLeanConcrete && mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomRef != null)
		{
			num6 = mvT7u2RrJCHJUcV6X0QQ_0.LeanConcreteBottomZ;
		}
		List<Rebar> list2 = new List<Rebar>();
		List<Rebar> list3 = new List<Rebar>();
		List<Rebar> list4 = new List<Rebar>();
		List<Rebar> list5 = new List<Rebar>();
		List<Rebar> list6 = new List<Rebar>();
		List<Rebar> list7 = new List<Rebar>();
		foreach (Rebar item in list)
		{
			if (item.IsHidden(viewSection_0))
			{
				continue;
			}
			Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			object obj;
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_0425;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0425;
			IL_0425:
			string text = (string)obj;
			string text2 = "";
			if (string.IsNullOrEmpty(VI3ihS2FNnV.TopLayerComment) || text.IndexOf(VI3ihS2FNnV.TopLayerComment, StringComparison.OrdinalIgnoreCase) < 0 || !VI3ihS2FNnV.IsTagTopRebar)
			{
				if (string.IsNullOrEmpty(VI3ihS2FNnV.BottomLayerComment) || text.IndexOf(VI3ihS2FNnV.BottomLayerComment, StringComparison.OrdinalIgnoreCase) < 0 || !VI3ihS2FNnV.IsTagBottomRebar)
				{
					if (string.IsNullOrEmpty(VI3ihS2FNnV.SideHorizontalLayerComment) || text.IndexOf(VI3ihS2FNnV.SideHorizontalLayerComment, StringComparison.OrdinalIgnoreCase) < 0 || !VI3ihS2FNnV.IsTagSideRebar)
					{
						if (string.IsNullOrEmpty(VI3ihS2FNnV.SideVerticalLayerComment) || text.IndexOf(VI3ihS2FNnV.SideVerticalLayerComment, StringComparison.OrdinalIgnoreCase) < 0 || !VI3ihS2FNnV.IsTagVerticalRebar)
						{
							if (!string.IsNullOrEmpty(VI3ihS2FNnV.ConstructionLayerComment) && text.IndexOf(VI3ihS2FNnV.ConstructionLayerComment, StringComparison.OrdinalIgnoreCase) >= 0 && VI3ihS2FNnV.IsTagVerticalRebar)
							{
								text2 = "construction";
							}
						}
						else
						{
							text2 = "vertical";
						}
					}
					else
					{
						text2 = "side";
					}
				}
				else
				{
					text2 = "bottom";
				}
			}
			else
			{
				text2 = "top";
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = XATihPU8nno(item, viewSection_0, mvT7u2RrJCHJUcV6X0QQ_0, text);
			}
			if (string.IsNullOrEmpty(text2))
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)viewSection_0);
				if (boundingBoxXYZ != null)
				{
					double num7 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max).DotProduct(upDirection) / 2.0;
					double num8 = (topZ + num6) / 2.0;
					if (!(num7 > num8) || !VI3ihS2FNnV.IsTagTopRebar)
					{
						if (num7 <= num8 && VI3ihS2FNnV.IsTagBottomRebar)
						{
							text2 = "bottom";
						}
					}
					else
					{
						text2 = "top";
					}
				}
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = XATihPU8nno(item, viewSection_0, mvT7u2RrJCHJUcV6X0QQ_0, text);
			}
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			bool bool_ = false;
			SdAihbvmwHb(item, viewSection_0, text2, out bool_);
			switch (text2)
			{
			case "top":
				if (bool_)
				{
					list3.Add(item);
				}
				else
				{
					list2.Add(item);
				}
				break;
			case "side":
				list6.Add(item);
				break;
			case "bottom":
				if (bool_)
				{
					list5.Add(item);
				}
				else
				{
					list4.Add(item);
				}
				break;
			case "vertical":
			case "construction":
				list7.Add(item);
				break;
			}
		}
		if (VI3ihS2FNnV.IsTagTopRebar && familySymbol2 != null)
		{
			foreach (Rebar item2 in list2)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item2).get_BoundingBox((View)viewSection_0);
					if (boundingBoxXYZ2 == null)
					{
						continue;
					}
					double val = (boundingBoxXYZ2.Min - viewSection_0.Origin).DotProduct(rightDirection);
					double val2 = (boundingBoxXYZ2.Max - viewSection_0.Origin).DotProduct(rightDirection);
					double num9 = Math.Min(val, val2);
					double num10 = Math.Max(val, val2);
					double val3 = num5 + num4;
					val3 = Math.Max(num9 + 125.0 / 762.0, Math.Min(val3, num10 - 125.0 / 762.0));
					double val4 = (boundingBoxXYZ2.Min - viewSection_0.Origin).DotProduct(upDirection);
					double val5 = (boundingBoxXYZ2.Max - viewSection_0.Origin).DotProduct(upDirection);
					double num11 = Math.Max(val4, val5);
					double num12 = ((boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0 - viewSection_0.Origin).DotProduct(viewDirection);
					XYZ pointEnd = viewSection_0.Origin + rightDirection * val3 + upDirection * num11 + viewDirection * num12;
					XYZ xYZ = viewSection_0.Origin + rightDirection * (val3 + num3) + upDirection * (topZ + num) + viewDirection * num12;
					XYZ elbowPosition = viewSection_0.Origin + rightDirection * val3 + upDirection * (topZ + num) + viewDirection * num12;
					Reference reference = lwYihJnbCf0(item2, viewSection_0);
					IndependentTag independentTag = IndependentTag.Create(uUNihygoBGI, viewSection_0.Id, reference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ);
					if (independentTag != null)
					{
						try
						{
							independentTag.ChangeTypeId(familySymbol2.Id);
						}
						catch
						{
						}
						independentTag.LeaderEndCondition = LeaderEndCondition.Free;
						independentTag.SetLeaderEnd(reference, pointEnd);
						independentTag.TagHeadPosition = xYZ;
						independentTag.SetLeaderElbow(reference, elbowPosition);
					}
				}
				catch (Exception ex)
				{
					Log("Tag Top Main error: " + ex.Message);
				}
			}
		}
		if (VI3ihS2FNnV.IsTagTopRebar && familySymbol != null)
		{
			foreach (Rebar item3 in list3)
			{
				try
				{
					yEFih3Ggf2e(viewSection_0, item3, topZ + num, num3, familySymbol, bool_0: true);
				}
				catch (Exception ex2)
				{
					Log("Tag Top Dot error: " + ex2.Message);
				}
			}
		}
		if (VI3ihS2FNnV.IsTagBottomRebar && familySymbol2 != null)
		{
			foreach (Rebar item4 in list4)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item4).get_BoundingBox((View)viewSection_0);
					if (boundingBoxXYZ3 == null)
					{
						continue;
					}
					double val6 = (boundingBoxXYZ3.Min - viewSection_0.Origin).DotProduct(rightDirection);
					double val7 = (boundingBoxXYZ3.Max - viewSection_0.Origin).DotProduct(rightDirection);
					double num13 = Math.Min(val6, val7);
					double num14 = Math.Max(val6, val7);
					double val8 = num5 + num4;
					val8 = Math.Max(num13 + 125.0 / 762.0, Math.Min(val8, num14 - 125.0 / 762.0));
					double val9 = (boundingBoxXYZ3.Min - viewSection_0.Origin).DotProduct(upDirection);
					double val10 = (boundingBoxXYZ3.Max - viewSection_0.Origin).DotProduct(upDirection);
					double num15 = Math.Min(val9, val10);
					double num16 = ((boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) / 2.0 - viewSection_0.Origin).DotProduct(viewDirection);
					XYZ pointEnd2 = viewSection_0.Origin + rightDirection * val8 + upDirection * num15 + viewDirection * num16;
					XYZ xYZ2 = viewSection_0.Origin + rightDirection * (val8 + num3) + upDirection * (num6 - num2) + viewDirection * num16;
					XYZ elbowPosition2 = viewSection_0.Origin + rightDirection * val8 + upDirection * (num6 - num2) + viewDirection * num16;
					Reference reference2 = lwYihJnbCf0(item4, viewSection_0);
					IndependentTag independentTag2 = IndependentTag.Create(uUNihygoBGI, viewSection_0.Id, reference2, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ2);
					if (independentTag2 != null)
					{
						try
						{
							independentTag2.ChangeTypeId(familySymbol2.Id);
						}
						catch
						{
						}
						independentTag2.LeaderEndCondition = LeaderEndCondition.Free;
						independentTag2.SetLeaderEnd(reference2, pointEnd2);
						independentTag2.TagHeadPosition = xYZ2;
						independentTag2.SetLeaderElbow(reference2, elbowPosition2);
					}
				}
				catch (Exception ex3)
				{
					Log("Tag Bottom Main error: " + ex3.Message);
				}
			}
		}
		if (VI3ihS2FNnV.IsTagBottomRebar && familySymbol != null)
		{
			foreach (Rebar item5 in list5)
			{
				try
				{
					yEFih3Ggf2e(viewSection_0, item5, num6 - num2, num3, familySymbol, bool_0: false);
				}
				catch (Exception ex4)
				{
					Log("Tag Bottom Dot error: " + ex4.Message);
				}
			}
		}
		if (VI3ihS2FNnV.IsTagSideRebar && familySymbol3 != null)
		{
			double num17 = mvT7u2RrJCHJUcV6X0QQ_0.RightX + VI3ihS2FNnV.TagOffsetX / 304.8;
			foreach (Rebar item6 in list6)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ4 = ((Element)item6).get_BoundingBox((View)viewSection_0);
					if (boundingBoxXYZ4 == null)
					{
						continue;
					}
					XYZ xYZ3 = (boundingBoxXYZ4.Min + boundingBoxXYZ4.Max) / 2.0;
					double num18 = (xYZ3 - viewSection_0.Origin).DotProduct(upDirection);
					double num19 = (xYZ3 - viewSection_0.Origin).DotProduct(viewDirection);
					double num20 = num18 + VI3ihS2FNnV.TagSideOffsetY / 304.8;
					XYZ xYZ4 = viewSection_0.Origin + rightDirection * num17 + upDirection * num20 + viewDirection * num19;
					XYZ xYZ5 = viewSection_0.Origin + rightDirection * mvT7u2RrJCHJUcV6X0QQ_0.RightX + upDirection * num20 + viewDirection * num19;
					Reference reference3 = lwYihJnbCf0(item6, viewSection_0);
					IndependentTag independentTag3 = IndependentTag.Create(uUNihygoBGI, viewSection_0.Id, reference3, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ4);
					if (independentTag3 != null)
					{
						try
						{
							independentTag3.ChangeTypeId(familySymbol3.Id);
						}
						catch
						{
						}
						independentTag3.LeaderEndCondition = LeaderEndCondition.Free;
						independentTag3.TagHeadPosition = xYZ4;
						independentTag3.SetLeaderEnd(reference3, xYZ5);
						independentTag3.SetLeaderElbow(reference3, xYZ5);
					}
				}
				catch (Exception ex5)
				{
					Log("Tag Side error: " + ex5.Message);
				}
			}
		}
		if (!VI3ihS2FNnV.IsTagVerticalRebar || familySymbol4 == null)
		{
			return;
		}
		double num21 = mvT7u2RrJCHJUcV6X0QQ_0.RightX + VI3ihS2FNnV.TagVerticalOffsetX / 304.8;
		foreach (Rebar item7 in list7)
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ5 = ((Element)item7).get_BoundingBox((View)viewSection_0);
				if (boundingBoxXYZ5 == null)
				{
					continue;
				}
				XYZ xYZ6 = (boundingBoxXYZ5.Min + boundingBoxXYZ5.Max) / 2.0;
				double num22 = (xYZ6 - viewSection_0.Origin).DotProduct(upDirection);
				double num23 = (xYZ6 - viewSection_0.Origin).DotProduct(viewDirection);
				double num24 = num22 + VI3ihS2FNnV.TagVerticalOffsetY / 304.8;
				XYZ xYZ7 = viewSection_0.Origin + rightDirection * num21 + upDirection * num24 + viewDirection * num23;
				XYZ xYZ8 = viewSection_0.Origin + rightDirection * ((boundingBoxXYZ5.Min + boundingBoxXYZ5.Max).DotProduct(rightDirection) / 2.0) + upDirection * num24 + viewDirection * num23;
				Reference reference4 = lwYihJnbCf0(item7, viewSection_0);
				IndependentTag independentTag4 = IndependentTag.Create(uUNihygoBGI, viewSection_0.Id, reference4, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ7);
				if (independentTag4 != null)
				{
					try
					{
						independentTag4.ChangeTypeId(familySymbol4.Id);
					}
					catch
					{
					}
					independentTag4.LeaderEndCondition = LeaderEndCondition.Free;
					independentTag4.TagHeadPosition = xYZ7;
					independentTag4.SetLeaderEnd(reference4, xYZ8);
					independentTag4.SetLeaderElbow(reference4, xYZ8);
				}
			}
			catch (Exception ex6)
			{
				Log("Tag Vert error: " + ex6.Message);
			}
		}
	}

	private void yEFih3Ggf2e(ViewSection viewSection_0, Rebar rebar_0, double double_0, double double_1, FamilySymbol familySymbol_0, bool bool_0)
	{
		XYZ a6ER02WPmb5 = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ viewDirection = viewSection_0.ViewDirection;
		IList<Subelement> list = null;
		try
		{
			list = rebar_0.GetSubelements();
		}
		catch
		{
		}
		int num = ((list == null || list.Count <= 0) ? rebar_0.NumberOfBarPositions : list.Count);
		if (num >= 2)
		{
			List<Tuple<int, XYZ, Reference>> list2 = new List<Tuple<int, XYZ, Reference>>();
			for (int i = 0; i < num; i++)
			{
				XYZ xYZ = ywhihZhx9yj(rebar_0, i, viewSection_0);
				Reference item = ((list == null || i >= list.Count) ? null : list[i].GetReference());
				if (xYZ != null)
				{
					list2.Add(Tuple.Create(i, xYZ, item));
				}
			}
			if (list2.Count < 2)
			{
				return;
			}
			list2 = list2.OrderBy((Tuple<int, XYZ, Reference> x) => (x.Item2 - viewSection_0.Origin).DotProduct(a6ER02WPmb5)).ToList();
			int num2 = list2.Count / 2;
			int num3 = ((num2 - 1 >= 0) ? (num2 - 1) : 0);
			int index = ((num3 + 1 >= list2.Count) ? (list2.Count - 1) : (num3 + 1));
			XYZ item2 = list2[num3].Item2;
			XYZ item3 = list2[index].Item2;
			Reference reference = list2[num3].Item3 ?? lwYihJnbCf0(rebar_0);
			Reference reference2 = list2[index].Item3 ?? reference;
			double num4 = (item2 - viewSection_0.Origin).DotProduct(a6ER02WPmb5);
			double num5 = (item3 - viewSection_0.Origin).DotProduct(a6ER02WPmb5);
			double num6 = (num4 + num5) / 2.0;
			double num7 = ((item2 + item3) / 2.0 - viewSection_0.Origin).DotProduct(viewDirection);
			XYZ xYZ2 = viewSection_0.Origin + a6ER02WPmb5 * (num6 - double_1) + upDirection * double_0 + viewDirection * num7;
			XYZ elbowPosition = viewSection_0.Origin + a6ER02WPmb5 * num6 + upDirection * double_0 + viewDirection * num7;
			IndependentTag independentTag = IndependentTag.Create(uUNihygoBGI, viewSection_0.Id, reference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ2);
			if (independentTag == null)
			{
				return;
			}
			try
			{
				independentTag.ChangeTypeId(familySymbol_0.Id);
			}
			catch
			{
			}
			independentTag.LeaderEndCondition = LeaderEndCondition.Free;
			try
			{
				if (reference2 != null && !reference2.Equals(reference))
				{
					independentTag.AddReferences(new List<Reference> { reference2 });
				}
			}
			catch (Exception ex)
			{
				Log("AddReferences 2-feet error: " + ex.Message);
			}
			uUNihygoBGI.Regenerate();
			independentTag.TagHeadPosition = xYZ2;
			List<Reference> list3 = independentTag.GetTaggedReferences().ToList();
			if (list3.Count < 2)
			{
				independentTag.SetLeaderEnd(reference, item2);
				independentTag.SetLeaderElbow(reference, elbowPosition);
				return;
			}
			independentTag.SetLeaderEnd(list3[0], item2);
			independentTag.SetLeaderElbow(list3[0], elbowPosition);
			independentTag.SetLeaderEnd(list3[1], item3);
			independentTag.SetLeaderElbow(list3[1], elbowPosition);
			return;
		}
		Reference reference3 = lwYihJnbCf0(rebar_0);
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)viewSection_0);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		XYZ xYZ3 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		double num8 = (xYZ3 - viewSection_0.Origin).DotProduct(a6ER02WPmb5);
		double num9 = (xYZ3 - viewSection_0.Origin).DotProduct(upDirection);
		double num10 = (xYZ3 - viewSection_0.Origin).DotProduct(viewDirection);
		XYZ xYZ4 = viewSection_0.Origin + a6ER02WPmb5 * (num8 - double_1) + upDirection * double_0 + viewDirection * num10;
		XYZ elbowPosition2 = viewSection_0.Origin + a6ER02WPmb5 * num8 + upDirection * double_0 + viewDirection * num10;
		XYZ pointEnd = viewSection_0.Origin + a6ER02WPmb5 * num8 + upDirection * num9 + viewDirection * num10;
		IndependentTag independentTag2 = IndependentTag.Create(uUNihygoBGI, viewSection_0.Id, reference3, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ4);
		if (independentTag2 != null)
		{
			try
			{
				independentTag2.ChangeTypeId(familySymbol_0.Id);
			}
			catch
			{
			}
			independentTag2.LeaderEndCondition = LeaderEndCondition.Free;
			independentTag2.SetLeaderEnd(reference3, pointEnd);
			independentTag2.TagHeadPosition = xYZ4;
			independentTag2.SetLeaderElbow(reference3, elbowPosition2);
		}
	}

	private XYZ ywhihZhx9yj(Rebar rebar_0, int int_0, ViewSection viewSection_0)
	{
		try
		{
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
			if (shapeDrivenAccessor != null)
			{
				IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
				XYZ xYZ = null;
				if (centerlineCurves != null && centerlineCurves.Count > 0)
				{
					foreach (Curve item in centerlineCurves)
					{
						if (!(Math.Abs((item.GetEndPoint(1) - item.GetEndPoint(0)).Normalize().DotProduct(viewSection_0.ViewDirection)) <= 0.8))
						{
							xYZ = (item.GetEndPoint(0) + item.GetEndPoint(1)) / 2.0;
							break;
						}
					}
					if (xYZ == null)
					{
						xYZ = (centerlineCurves[0].GetEndPoint(0) + centerlineCurves[0].GetEndPoint(1)) / 2.0;
					}
				}
				if (xYZ != null)
				{
					if (rebar_0.NumberOfBarPositions > 1)
					{
						Transform barPositionTransform = shapeDrivenAccessor.GetBarPositionTransform(int_0);
						if (barPositionTransform != null)
						{
							return barPositionTransform.OfPoint(xYZ);
						}
					}
					return xYZ;
				}
			}
		}
		catch (Exception ex)
		{
			Log($"GetBarCenterPoint error at idx {int_0}: {ex.Message}");
		}
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)viewSection_0);
		if (boundingBoxXYZ != null)
		{
			return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		}
		return null;
	}

	private string XATihPU8nno(Rebar rebar_0, ViewSection viewSection_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0, string string_0)
	{
		string_0 = (string_0 ?? "").Trim();
		if (!string.IsNullOrEmpty(string_0))
		{
			if ((!string.IsNullOrEmpty(VI3ihS2FNnV.TopLayerComment) && string_0.IndexOf(VI3ihS2FNnV.TopLayerComment, StringComparison.OrdinalIgnoreCase) >= 0) || string_0.IndexOf("lớp trên", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("lop tren", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("thep tren", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (VI3ihS2FNnV.IsTagTopRebar)
				{
					return "top";
				}
				return "";
			}
			if ((!string.IsNullOrEmpty(VI3ihS2FNnV.BottomLayerComment) && string_0.IndexOf(VI3ihS2FNnV.BottomLayerComment, StringComparison.OrdinalIgnoreCase) >= 0) || string_0.IndexOf("lớp dưới", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("lop duoi", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("thep duoi", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (VI3ihS2FNnV.IsTagBottomRebar)
				{
					return "bottom";
				}
				return "";
			}
			if ((!string.IsNullOrEmpty(VI3ihS2FNnV.SideHorizontalLayerComment) && string_0.IndexOf(VI3ihS2FNnV.SideHorizontalLayerComment, StringComparison.OrdinalIgnoreCase) >= 0) || string_0.IndexOf("hông ngang", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("hong ngang", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("dai hong", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (!VI3ihS2FNnV.IsTagSideRebar)
				{
					return "";
				}
				return "side";
			}
			if ((!string.IsNullOrEmpty(VI3ihS2FNnV.SideVerticalLayerComment) && string_0.IndexOf(VI3ihS2FNnV.SideVerticalLayerComment, StringComparison.OrdinalIgnoreCase) >= 0) || string_0.IndexOf("hông đứng", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("hong dung", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (!VI3ihS2FNnV.IsTagVerticalRebar)
				{
					return "";
				}
				return "vertical";
			}
			if ((!string.IsNullOrEmpty(VI3ihS2FNnV.ConstructionLayerComment) && string_0.IndexOf(VI3ihS2FNnV.ConstructionLayerComment, StringComparison.OrdinalIgnoreCase) >= 0) || string_0.IndexOf("cấu tạo", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("cau tao", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("chân chó", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("chan cho", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (!VI3ihS2FNnV.IsTagVerticalRebar)
				{
					return "";
				}
				return "construction";
			}
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)viewSection_0);
			if (boundingBoxXYZ != null && mvT7u2RrJCHJUcV6X0QQ_0 != null)
			{
				double num = (boundingBoxXYZ.Min + boundingBoxXYZ.Max).DotProduct(viewSection_0.UpDirection) / 2.0;
				double num2 = (mvT7u2RrJCHJUcV6X0QQ_0.TopZ + mvT7u2RrJCHJUcV6X0QQ_0.BottomZ) / 2.0;
				if (!(num <= num2) && VI3ihS2FNnV.IsTagTopRebar)
				{
					return "top";
				}
				if (num <= num2 && VI3ihS2FNnV.IsTagBottomRebar)
				{
					return "bottom";
				}
			}
		}
		catch
		{
		}
		return "";
	}

	private int OFAihRx2hUR(Rebar rebar_0, View view_0)
	{
		try
		{
			int num = Math.Max(1, rebar_0.NumberOfBarPositions);
			for (int i = 0; i < num; i++)
			{
				if (!rebar_0.DoesBarExistAtPosition(i))
				{
					continue;
				}
				try
				{
					if (view_0 != null && rebar_0.IsBarHidden(view_0, i))
					{
						continue;
					}
				}
				catch
				{
				}
				return i;
			}
		}
		catch
		{
		}
		return 0;
	}

	private Reference lwYihJnbCf0(Rebar rebar_0, View view_0 = null)
	{
		try
		{
			IList<Subelement> subelements = rebar_0.GetSubelements();
			if (subelements != null && subelements.Count > 0)
			{
				int num = OFAihRx2hUR(rebar_0, view_0);
				if (num < 0 || num >= subelements.Count)
				{
					return subelements[0].GetReference();
				}
				return subelements[num].GetReference();
			}
		}
		catch
		{
		}
		return new Reference(rebar_0);
	}

	private Reference U3UihDtQXCL(Rebar rebar_0)
	{
		try
		{
			IList<Subelement> subelements = rebar_0.GetSubelements();
			if (subelements != null && subelements.Count > 0)
			{
				return subelements[0].GetReference();
			}
		}
		catch
		{
		}
		return new Reference(rebar_0);
	}

	private XYZ SdAihbvmwHb(Rebar rebar_0, ViewSection viewSection_0, string string_0, out bool bool_0)
	{
		bool_0 = false;
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			_ = viewSection_0.RightDirection;
			XYZ upDirection = viewSection_0.UpDirection;
			XYZ viewDirection = viewSection_0.ViewDirection;
			Curve curve = null;
			foreach (Curve item in centerlineCurves)
			{
				XYZ xYZ = (item.GetEndPoint(1) - item.GetEndPoint(0)).Normalize();
				double num = Math.Abs(xYZ.DotProduct(upDirection));
				double num2 = Math.Abs(xYZ.DotProduct(viewDirection));
				switch (string_0)
				{
				case "side":
					if (!(num2 <= 0.9))
					{
						bool_0 = true;
						return (item.GetEndPoint(0) + item.GetEndPoint(1)) / 2.0;
					}
					break;
				case "vertical":
				case "construction":
					if (num > 0.9 && num2 < 0.1 && (curve == null || item.Length > curve.Length))
					{
						curve = item;
					}
					break;
				case "top":
				case "bottom":
					if (!(num2 > 0.9))
					{
						if (num < 0.1 && num2 < 0.1 && (curve == null || item.Length > curve.Length))
						{
							curve = item;
						}
						break;
					}
					bool_0 = true;
					return (item.GetEndPoint(0) + item.GetEndPoint(1)) / 2.0;
				}
			}
			if (curve != null)
			{
				bool_0 = false;
				XYZ xYZ2 = (curve.GetEndPoint(0) + curve.GetEndPoint(1)) / 2.0;
				int num3 = OFAihRx2hUR(rebar_0, viewSection_0);
				if (num3 > 0)
				{
					try
					{
						xYZ2 = rebar_0.GetMovedBarTransform(num3).OfPoint(xYZ2);
					}
					catch
					{
					}
				}
				return xYZ2;
			}
		}
		catch
		{
		}
		return null;
	}

	private XYZ xR2ihv9HU5L(Rebar rebar_0, ViewSection viewSection_0, int int_0, out Reference reference_0)
	{
		reference_0 = null;
		try
		{
			XYZ rightDirection = viewSection_0.RightDirection;
			XYZ upDirection = viewSection_0.UpDirection;
			XYZ viewDirection = viewSection_0.ViewDirection;
			IList<Subelement> subelements = rebar_0.GetSubelements();
			int num = ((subelements == null || subelements.Count <= 0) ? rebar_0.NumberOfBarPositions : subelements.Count);
			if (num >= int_0)
			{
				IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
				XYZ xYZ = null;
				double num2 = 0.0;
				double num3 = 0.0;
				foreach (Curve item in centerlineCurves)
				{
					if (!(Math.Abs((item.GetEndPoint(1) - item.GetEndPoint(0)).Normalize().DotProduct(viewDirection)) <= 0.9))
					{
						xYZ = (item.GetEndPoint(0) + item.GetEndPoint(1)) / 2.0;
						num2 = (xYZ - viewSection_0.Origin).DotProduct(upDirection);
						num3 = (xYZ - viewSection_0.Origin).DotProduct(viewDirection);
						break;
					}
				}
				if (xYZ == null)
				{
					return null;
				}
				double num4 = (xYZ - viewSection_0.Origin).DotProduct(rightDirection);
				RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
				Transform barPositionTransform = shapeDrivenAccessor.GetBarPositionTransform(0);
				Transform barPositionTransform2 = shapeDrivenAccessor.GetBarPositionTransform(num - 1);
				double num5 = (barPositionTransform.Origin - viewSection_0.Origin).DotProduct(rightDirection);
				double num6 = (barPositionTransform2.Origin - viewSection_0.Origin).DotProduct(rightDirection);
				double num7 = ((num <= 1) ? 0.0 : (Math.Abs(num6 - num5) / (double)(num - 1)));
				double num8 = Math.Max(num5, num6);
				double num9 = num4 - num5;
				double num10 = num8 + num9 - (double)(int_0 - 1) * num7;
				XYZ result = viewSection_0.Origin + rightDirection * num10 + upDirection * num2 + viewDirection * num3;
				bool flag = num6 > num5;
				if (subelements != null && subelements.Count > 0)
				{
					int num11 = ((!flag) ? (int_0 - 1) : (num - int_0));
					if (num11 < 0)
					{
						num11 = 0;
					}
					if (num11 >= subelements.Count)
					{
						num11 = subelements.Count - 1;
					}
					reference_0 = subelements[num11].GetReference();
				}
				Log($"GetNthDotFromRight: barCount={num}, spacing={num7 * 304.8:F0}mm, bar0X={num4:F4}, targetX={num10:F4}, goesRight={flag}");
				return result;
			}
			return null;
		}
		catch (Exception ex)
		{
			Log("GetNthDotFromRight error: " + ex.Message);
		}
		return null;
	}

	private static void sdxihBawoUc(View view_0)
	{
		if (view_0 == null)
		{
			return;
		}
		BuiltInCategory[] array = new BuiltInCategory[7]
		{
			BuiltInCategory.OST_Rebar,
			BuiltInCategory.OST_RebarTags,
			BuiltInCategory.OST_StructuralFoundation,
			BuiltInCategory.OST_Grids,
			BuiltInCategory.OST_Dimensions,
			BuiltInCategory.OST_SpotElevations,
			BuiltInCategory.OST_DetailComponents
		};
		foreach (BuiltInCategory categoryId in array)
		{
			try
			{
				view_0.SetCategoryHidden(new ElementId(categoryId), hide: false);
			}
			catch
			{
			}
		}
	}

	private FamilySymbol pEYihGs4pj5(string string_0)
	{
		List<FamilySymbol> list = new FilteredElementCollector(uUNihygoBGI).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags).Cast<FamilySymbol>()
			.ToList();
		if (list.Count != 0)
		{
			if (!string.IsNullOrEmpty(string_0))
			{
				FamilySymbol familySymbol = list.FirstOrDefault((FamilySymbol x) => x.Name == string_0 || x.FamilyName + " : " + x.Name == string_0);
				if (familySymbol != null)
				{
					return familySymbol;
				}
			}
			return list.FirstOrDefault();
		}
		return null;
	}

	private void zAQihheUaVf(ViewSection viewSection_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		FamilySymbol familySymbol = null;
		string vorR0WQM881 = VI3ihS2FNnV.BreakLineFamilyName;
		string yvgR085ixo5 = VI3ihS2FNnV.BreakLineFamilyTypeName;
		if (!string.IsNullOrEmpty(vorR0WQM881))
		{
			IEnumerable<FamilySymbol> source = from FamilySymbol fs in new FilteredElementCollector(uUNihygoBGI).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
				where fs.FamilyName == vorR0WQM881
				select fs;
			if (!string.IsNullOrEmpty(yvgR085ixo5))
			{
				familySymbol = source.FirstOrDefault((FamilySymbol fs) => fs.Name == yvgR085ixo5);
			}
			if (familySymbol == null)
			{
				familySymbol = source.FirstOrDefault();
			}
		}
		if (familySymbol != null)
		{
			if (!familySymbol.IsActive)
			{
				familySymbol.Activate();
			}
			Log("CreateBreakLines: ColumnAbove=" + ((mvT7u2RrJCHJUcV6X0QQ_0.ColumnAbove != null) ? mvT7u2RrJCHJUcV6X0QQ_0.ColumnAbove.Id.ToString() : "null") + ", BeamAbove=" + ((mvT7u2RrJCHJUcV6X0QQ_0.BeamAbove != null) ? mvT7u2RrJCHJUcV6X0QQ_0.BeamAbove.Id.ToString() : "null"));
			XYZ origin = viewSection_0.Origin;
			XYZ rightDirection = viewSection_0.RightDirection;
			XYZ upDirection = viewSection_0.UpDirection;
			if (mvT7u2RrJCHJUcV6X0QQ_0.ColumnAbove != null)
			{
				BoundingBoxXYZ boundingBoxXYZ = mvT7u2RrJCHJUcV6X0QQ_0.ColumnAbove.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					NrKihweCYfA(boundingBoxXYZ, origin, rightDirection, upDirection, out var double_, out var double_2, out var double_3, out var double_4);
					Log($"  Column ViewSpace: U=[{double_:F4}, {double_2:F4}], V=[{double_3:F4}, {double_4:F4}]");
					if (!(Math.Abs(double_2 - double_) < 0.01))
					{
						double num = mvT7u2RrJCHJUcV6X0QQ_0.TopZ + VI3ihS2FNnV.BreakLineColumnOffset / 304.8;
						XYZ endpoint = origin + double_2 * rightDirection + num * upDirection;
						XYZ endpoint2 = origin + double_ * rightDirection + num * upDirection;
						Line line = Line.CreateBound(endpoint, endpoint2);
						Log($"  Break Column (view): U=[{double_:F4},{double_2:F4}], V={num:F4}");
						try
						{
							FamilyInstance familyInstance = uUNihygoBGI.Create.NewFamilyInstance(line, familySymbol, viewSection_0);
							Log($"  Break line COLUMN placed: Id={familyInstance.Id}");
						}
						catch (Exception ex)
						{
							Log("ERROR placing column break line: " + ex.Message);
						}
					}
					else
					{
						Log("WARNING: Column width ≈ 0 in view, skipping column break line.");
					}
				}
			}
			if (mvT7u2RrJCHJUcV6X0QQ_0.BeamAbove != null)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = mvT7u2RrJCHJUcV6X0QQ_0.BeamAbove.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					NrKihweCYfA(boundingBoxXYZ2, origin, rightDirection, upDirection, out var double_5, out var double_6, out var double_7, out var double_8);
					NrKihweCYfA(mvT7u2RrJCHJUcV6X0QQ_0.BBox, origin, rightDirection, upDirection, out var double_9, out var double_10, out var _, out var _);
					Log($"  Beam ViewSpace: U=[{double_5:F4}, {double_6:F4}], V=[{double_7:F4}, {double_8:F4}]");
					Log($"  Foundation ViewSpace U: [{double_9:F4}, {double_10:F4}]");
					bool flag = double_5 < double_9 - 0.01;
					bool flag2 = double_6 > double_10 + 0.01;
					Log($"  Beam extends: Left={flag}, Right={flag2}");
					if (!(flag | flag2) || Math.Abs(double_8 - double_7) < 0.01)
					{
						if (flag || flag2)
						{
							Log("WARNING: Beam height ≈ 0 in view, skipping beam break lines.");
						}
						else
						{
							Log("  Beam does not extend beyond foundation, skipping beam break lines.");
						}
					}
					else
					{
						double num2 = VI3ihS2FNnV.BreakLineBeamOffset / 304.8;
						if (flag)
						{
							double num3 = double_9 - num2;
							XYZ endpoint3 = origin + num3 * rightDirection + double_8 * upDirection;
							XYZ endpoint4 = origin + num3 * rightDirection + double_7 * upDirection;
							Line line2 = Line.CreateBound(endpoint3, endpoint4);
							Log($"  Break Beam Left (view): U={num3:F4}, V=[{double_8:F4}→{double_7:F4}] (top→bottom)");
							try
							{
								FamilyInstance familyInstance2 = uUNihygoBGI.Create.NewFamilyInstance(line2, familySymbol, viewSection_0);
								Log($"  Break line BEAM LEFT placed: Id={familyInstance2.Id}");
							}
							catch (Exception ex2)
							{
								Log("ERROR placing beam left break line: " + ex2.Message);
							}
						}
						if (flag2)
						{
							double num4 = double_10 + num2;
							XYZ endpoint5 = origin + num4 * rightDirection + double_7 * upDirection;
							XYZ endpoint6 = origin + num4 * rightDirection + double_8 * upDirection;
							Line line3 = Line.CreateBound(endpoint5, endpoint6);
							Log($"  Break Beam Right (view): U={num4:F4}, V=[{double_7:F4}→{double_8:F4}] (bottom→top)");
							try
							{
								FamilyInstance familyInstance3 = uUNihygoBGI.Create.NewFamilyInstance(line3, familySymbol, viewSection_0);
								Log($"  Break line BEAM RIGHT placed: Id={familyInstance3.Id}");
							}
							catch (Exception ex3)
							{
								Log("ERROR placing beam right break line: " + ex3.Message);
							}
						}
						if (!flag && !flag2)
						{
							Log("  Beam does not extend beyond foundation on either side, skipping beam break lines.");
						}
					}
				}
			}
			if (VI3ihS2FNnV.IsCreateBreakLineSlab && mvT7u2RrJCHJUcV6X0QQ_0.Slabs.Any())
			{
				double num5 = VI3ihS2FNnV.BreakLineSlabOffset / 304.8;
				double num6 = 25.0 / 381.0;
				foreach (Element slab in mvT7u2RrJCHJUcV6X0QQ_0.Slabs)
				{
					BoundingBoxXYZ boundingBoxXYZ3 = slab.get_BoundingBox((View)null);
					if (boundingBoxXYZ3 == null)
					{
						continue;
					}
					NrKihweCYfA(boundingBoxXYZ3, origin, rightDirection, upDirection, out var double_13, out var double_14, out var double_15, out var double_16);
					if (Math.Abs(double_16 - double_15) >= 0.01)
					{
						if (!(double_13 >= mvT7u2RrJCHJUcV6X0QQ_0.LeftX - num6))
						{
							double num7 = mvT7u2RrJCHJUcV6X0QQ_0.LeftX - num5;
							try
							{
								FamilyInstance familyInstance4 = uUNihygoBGI.Create.NewFamilyInstance(Line.CreateBound(origin + num7 * rightDirection + double_16 * upDirection, origin + num7 * rightDirection + double_15 * upDirection), familySymbol, viewSection_0);
								Log($"  Break line SLAB LEFT {slab.Id} placed: Id={familyInstance4.Id}, U={num7:F4}, V=[{double_16:F4}→{double_15:F4}]");
							}
							catch (Exception ex4)
							{
								Log("ERROR placing slab left break line: " + ex4.Message);
							}
						}
						if (double_14 > mvT7u2RrJCHJUcV6X0QQ_0.RightX + num6)
						{
							double num8 = mvT7u2RrJCHJUcV6X0QQ_0.RightX + num5;
							try
							{
								FamilyInstance familyInstance5 = uUNihygoBGI.Create.NewFamilyInstance(Line.CreateBound(origin + num8 * rightDirection + double_15 * upDirection, origin + num8 * rightDirection + double_16 * upDirection), familySymbol, viewSection_0);
								Log($"  Break line SLAB RIGHT {slab.Id} placed: Id={familyInstance5.Id}, U={num8:F4}, V=[{double_15:F4}→{double_16:F4}]");
							}
							catch (Exception ex5)
							{
								Log("ERROR placing slab right break line: " + ex5.Message);
							}
						}
					}
					else
					{
						Log($"  Slab {slab.Id}: chiều dày ≈ 0 trong view, bỏ qua.");
					}
				}
			}
			if (mvT7u2RrJCHJUcV6X0QQ_0.ColumnAbove == null && mvT7u2RrJCHJUcV6X0QQ_0.BeamAbove == null && !mvT7u2RrJCHJUcV6X0QQ_0.Slabs.Any())
			{
				Log("WARNING: No ColumnAbove / BeamAbove / Slab, no break lines created.");
			}
		}
		else
		{
			Log("WARNING: Break line family not found, skipping.");
		}
	}

	private void NrKihweCYfA(BoundingBoxXYZ boundingBoxXYZ_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		XYZ min = boundingBoxXYZ_0.Min;
		XYZ max = boundingBoxXYZ_0.Max;
		double[] array = new double[8];
		double[] array2 = new double[8];
		int num = 0;
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				for (int k = 0; k < 2; k++)
				{
					XYZ xYZ = new XYZ((i != 0) ? max.X : min.X, (j == 0) ? min.Y : max.Y, (k != 0) ? max.Z : min.Z) - xyz_0;
					array[num] = xYZ.DotProduct(xyz_1);
					array2[num] = xYZ.DotProduct(xyz_2);
					num++;
				}
			}
		}
		double_0 = array.Min();
		double_1 = array.Max();
		double_2 = array2.Min();
		double_3 = array2.Max();
	}

	private void rBIihQMKyOi(ViewSection viewSection_0, Element element_0, mvT7u2RrJCHJUcV6X0QQ mvT7u2RrJCHJUcV6X0QQ_0)
	{
		if (!mvT7u2RrJCHJUcV6X0QQ_0.Piles.Any())
		{
			Log("Place2DPile: No pile positions found, skipping.");
			return;
		}
		Log($"Place2DPile: {mvT7u2RrJCHJUcV6X0QQ_0.Piles.Count} pile positions found.");
		string GtmR0130yJD = VI3ihS2FNnV.PileFamilyName;
		string kHfR075KMJw = VI3ihS2FNnV.PileFamilyTypeName;
		FamilySymbol familySymbol = null;
		IEnumerable<FamilySymbol> source = new FilteredElementCollector(uUNihygoBGI).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents).Cast<FamilySymbol>();
		if (!string.IsNullOrEmpty(kHfR075KMJw))
		{
			familySymbol = source.FirstOrDefault((FamilySymbol x) => x.FamilyName == GtmR0130yJD && x.Name == kHfR075KMJw);
		}
		if (familySymbol == null)
		{
			familySymbol = source.FirstOrDefault((FamilySymbol x) => x.FamilyName == GtmR0130yJD);
		}
		if (familySymbol != null)
		{
			if (!familySymbol.IsActive)
			{
				familySymbol.Activate();
			}
			Log($"Place2DPile: Using symbol '{familySymbol.FamilyName} : {familySymbol.Name}'");
			XYZ origin = viewSection_0.Origin;
			XYZ rightDirection = viewSection_0.RightDirection;
			XYZ upDirection = viewSection_0.UpDirection;
			List<LAZIuTRXL70QTC2ueUV4> list = new List<LAZIuTRXL70QTC2ueUV4>();
			foreach (LAZIuTRXL70QTC2ueUV4 p in mvT7u2RrJCHJUcV6X0QQ_0.Piles.OrderBy((LAZIuTRXL70QTC2ueUV4 x) => x.ViewU))
			{
				if (!list.Any((LAZIuTRXL70QTC2ueUV4 u) => Math.Abs(u.ViewU - p.ViewU) < 125.0 / 762.0))
				{
					list.Add(p);
				}
			}
			int num = 0;
			foreach (LAZIuTRXL70QTC2ueUV4 item in list)
			{
				try
				{
					XYZ origin2 = origin + item.ViewU * rightDirection + item.ViewTopV * upDirection;
					FamilyInstance familyInstance = uUNihygoBGI.Create.NewFamilyInstance(origin2, familySymbol, viewSection_0);
					num++;
					Log($"  Placed 2D pile ({item.Why}) at U={item.ViewU:F4}, V={item.ViewTopV:F4} -> Id={familyInstance.Id}");
				}
				catch (Exception ex)
				{
					Log($"ERROR placing pile ({item.Why}) at U={item.ViewU:F4}: {ex.Message}");
				}
			}
			Log($"Place2DPile: {num}/{list.Count} piles placed successfully.");
		}
		else
		{
			Log("WARNING: Pile family '" + GtmR0130yJD + "' not found, skipping.");
		}
	}

	[CompilerGenerated]
	private bool SlLih6CTar8(View view_0)
	{
		if (!view_0.IsTemplate)
		{
			return false;
		}
		return string.Equals(view_0.Name, VI3ihS2FNnV.SelectedSectionViewTemplateName, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool ny0ih2klv87(SpotDimensionType spotDimensionType_0)
	{
		return spotDimensionType_0.Name == VI3ihS2FNnV.SelectedSpotElevationTypeName;
	}

	internal static bool SSmZFhQnO2VObNL4lkI3()
	{
		return tiMJbNQn7BoJr6aMdtB5 == null;
	}
}

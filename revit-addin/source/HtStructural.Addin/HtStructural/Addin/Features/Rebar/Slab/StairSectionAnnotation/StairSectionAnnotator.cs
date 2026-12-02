using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Slab.StairSectionAnnotation;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal sealed class StairSectionAnnotator
{
	private sealed class qW0LJjROIYtEw9TdwE4x
	{
		[CompilerGenerated]
		private Grid NWjROyo3HIm;

		[CompilerGenerated]
		private string noVROSr6YKg = string.Empty;

		[CompilerGenerated]
		private double Fy8ROWg3DNJ;

		[CompilerGenerated]
		private bool L8PRO8tlxGs;

		internal static object pfBSSO2BPxbtxw4vqtPg;

		public Grid Grid
		{
			[CompilerGenerated]
			get
			{
				return NWjROyo3HIm;
			}
			[CompilerGenerated]
			set
			{
				NWjROyo3HIm = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return noVROSr6YKg;
			}
			[CompilerGenerated]
			set
			{
				noVROSr6YKg = value;
			}
		}

		public double U
		{
			[CompilerGenerated]
			get
			{
				return Fy8ROWg3DNJ;
			}
			[CompilerGenerated]
			set
			{
				Fy8ROWg3DNJ = value;
			}
		}

		public bool IsLeft
		{
			[CompilerGenerated]
			get
			{
				return L8PRO8tlxGs;
			}
			[CompilerGenerated]
			set
			{
				L8PRO8tlxGs = value;
			}
		}

		internal static bool aPy18Y2BRmanZ6sFFdON()
		{
			return pfBSSO2BPxbtxw4vqtPg == null;
		}
	}

	private sealed class cC5kvLRO5E0ErtmCTFPJ
	{
		[CompilerGenerated]
		private Grid aQQROuUUQTD;

		[CompilerGenerated]
		private Grid I3LRO13nsJh;

		[CompilerGenerated]
		private double ejsRO7IrxRg;

		[CompilerGenerated]
		private double psxROOCQyXQ;

		[CompilerGenerated]
		private double teUROqamPVo;

		[CompilerGenerated]
		private double aVAROgZ5DAv;

		[CompilerGenerated]
		private double rXOROa4edgo;

		[CompilerGenerated]
		private double CxIROKayqqO;

		[CompilerGenerated]
		private double WJKROExbmC6;

		[CompilerGenerated]
		private double GQdRO42rAYT;

		[CompilerGenerated]
		private double QUxROorgvlO;

		[CompilerGenerated]
		private double IZJROkUXfbe;

		[CompilerGenerated]
		private double Ic8ROAgomFw;

		[CompilerGenerated]
		private double HBVROFjxtEc;

		[CompilerGenerated]
		private double hmYROYM6LVg;

		[CompilerGenerated]
		private double LVtROdiSBm2;

		[CompilerGenerated]
		private double EIAROp2Fa7H;

		[CompilerGenerated]
		private double yM0ROtbblfT;

		[CompilerGenerated]
		private double WPWROzEl0io;

		[CompilerGenerated]
		private double SfdRqV4pRaT;

		[CompilerGenerated]
		private double F0WRqn5evNW;

		[CompilerGenerated]
		private string G4nRqsZ4iXs = "3";

		[CompilerGenerated]
		private string Oa7RqHYaIvg = "2";

		private static object ymkTQH2BDLwnB9TFM27k;

		public Grid GridLeft
		{
			[CompilerGenerated]
			get
			{
				return aQQROuUUQTD;
			}
			[CompilerGenerated]
			set
			{
				aQQROuUUQTD = value;
			}
		}

		public Grid GridRight
		{
			[CompilerGenerated]
			get
			{
				return I3LRO13nsJh;
			}
			[CompilerGenerated]
			set
			{
				I3LRO13nsJh = value;
			}
		}

		public double U_GridLeft
		{
			[CompilerGenerated]
			get
			{
				return ejsRO7IrxRg;
			}
			[CompilerGenerated]
			set
			{
				ejsRO7IrxRg = value;
			}
		}

		public double U_TopOuter
		{
			[CompilerGenerated]
			get
			{
				return psxROOCQyXQ;
			}
			[CompilerGenerated]
			set
			{
				psxROOCQyXQ = value;
			}
		}

		public double U_TopSlopeStart
		{
			[CompilerGenerated]
			get
			{
				return teUROqamPVo;
			}
			[CompilerGenerated]
			set
			{
				teUROqamPVo = value;
			}
		}

		public double U_TopSlopeStartBottom
		{
			[CompilerGenerated]
			get
			{
				return aVAROgZ5DAv;
			}
			[CompilerGenerated]
			set
			{
				aVAROgZ5DAv = value;
			}
		}

		public double U_BotSlopeEnd
		{
			[CompilerGenerated]
			get
			{
				return rXOROa4edgo;
			}
			[CompilerGenerated]
			set
			{
				rXOROa4edgo = value;
			}
		}

		public double U_BotSlopeEndBottom
		{
			[CompilerGenerated]
			get
			{
				return CxIROKayqqO;
			}
			[CompilerGenerated]
			set
			{
				CxIROKayqqO = value;
			}
		}

		public double U_BotBeamInner
		{
			[CompilerGenerated]
			get
			{
				return WJKROExbmC6;
			}
			[CompilerGenerated]
			set
			{
				WJKROExbmC6 = value;
			}
		}

		public double U_BotOuter
		{
			[CompilerGenerated]
			get
			{
				return GQdRO42rAYT;
			}
			[CompilerGenerated]
			set
			{
				GQdRO42rAYT = value;
			}
		}

		public double U_GridRight
		{
			[CompilerGenerated]
			get
			{
				return QUxROorgvlO;
			}
			[CompilerGenerated]
			set
			{
				QUxROorgvlO = value;
			}
		}

		public double V_TopLanding
		{
			[CompilerGenerated]
			get
			{
				return IZJROkUXfbe;
			}
			[CompilerGenerated]
			set
			{
				IZJROkUXfbe = value;
			}
		}

		public double V_TopLandingBottom
		{
			[CompilerGenerated]
			get
			{
				return Ic8ROAgomFw;
			}
			[CompilerGenerated]
			set
			{
				Ic8ROAgomFw = value;
			}
		}

		public double V_StepTransition
		{
			[CompilerGenerated]
			get
			{
				return HBVROFjxtEc;
			}
			[CompilerGenerated]
			set
			{
				HBVROFjxtEc = value;
			}
		}

		public double V_BotLanding
		{
			[CompilerGenerated]
			get
			{
				return hmYROYM6LVg;
			}
			[CompilerGenerated]
			set
			{
				hmYROYM6LVg = value;
			}
		}

		public double V_BotLandingBottom
		{
			[CompilerGenerated]
			get
			{
				return LVtROdiSBm2;
			}
			[CompilerGenerated]
			set
			{
				LVtROdiSBm2 = value;
			}
		}

		public double StepTreadMm
		{
			[CompilerGenerated]
			get
			{
				return EIAROp2Fa7H;
			}
			[CompilerGenerated]
			set
			{
				EIAROp2Fa7H = value;
			}
		}

		public double StepRiserMm
		{
			[CompilerGenerated]
			get
			{
				return yM0ROtbblfT;
			}
			[CompilerGenerated]
			set
			{
				yM0ROtbblfT = value;
			}
		}

		public double MidFlightU
		{
			[CompilerGenerated]
			get
			{
				return WPWROzEl0io;
			}
			[CompilerGenerated]
			set
			{
				WPWROzEl0io = value;
			}
		}

		public double MidFlightV
		{
			[CompilerGenerated]
			get
			{
				return SfdRqV4pRaT;
			}
			[CompilerGenerated]
			set
			{
				SfdRqV4pRaT = value;
			}
		}

		public double WaistThickness
		{
			[CompilerGenerated]
			get
			{
				return F0WRqn5evNW;
			}
			[CompilerGenerated]
			set
			{
				F0WRqn5evNW = value;
			}
		}

		public string NameGridLeft
		{
			[CompilerGenerated]
			get
			{
				return G4nRqsZ4iXs;
			}
			[CompilerGenerated]
			set
			{
				G4nRqsZ4iXs = value;
			}
		}

		public string NameGridRight
		{
			[CompilerGenerated]
			get
			{
				return Oa7RqHYaIvg;
			}
			[CompilerGenerated]
			set
			{
				Oa7RqHYaIvg = value;
			}
		}

		internal static bool gjXDcZ2BbbV2JDeyOO9N()
		{
			return ymkTQH2BDLwnB9TFM27k == null;
		}
	}

	private sealed class W7iIjhRqUBIjWU6YZRL3
	{
		[CompilerGenerated]
		private Solid OSxRqLO69Ae;

		[CompilerGenerated]
		private Transform RdZRqCHHBN8;

		[CompilerGenerated]
		private ElementId XU9RqiZIQ06;

		private static object M42THc2BBCr9fM3iI8YL;

		public Solid Solid
		{
			[CompilerGenerated]
			get
			{
				return OSxRqLO69Ae;
			}
			[CompilerGenerated]
			set
			{
				OSxRqLO69Ae = value;
			}
		}

		public Transform Transform
		{
			[CompilerGenerated]
			get
			{
				return RdZRqCHHBN8;
			}
			[CompilerGenerated]
			set
			{
				RdZRqCHHBN8 = value;
			}
		}

		public ElementId InheritedGraphicsStyleId
		{
			[CompilerGenerated]
			get
			{
				return XU9RqiZIQ06;
			}
			[CompilerGenerated]
			set
			{
				XU9RqiZIQ06 = value;
			}
		}

		internal static bool DWgnlC2BGi2tpiT5sVJS()
		{
			return M42THc2BBCr9fM3iI8YL == null;
		}
	}

	private sealed class udrwWZRqeITpN3Ew8bVj
	{
		[CompilerGenerated]
		private Mesh dsjRqlIMfNr;

		[CompilerGenerated]
		private Transform P2lRqMqN71j;

		internal static object aFR6Uh2BwaEU8oeyOGVe;

		public Mesh Mesh
		{
			[CompilerGenerated]
			get
			{
				return dsjRqlIMfNr;
			}
			[CompilerGenerated]
			set
			{
				dsjRqlIMfNr = value;
			}
		}

		public Transform Transform
		{
			[CompilerGenerated]
			get
			{
				return P2lRqMqN71j;
			}
			[CompilerGenerated]
			set
			{
				P2lRqMqN71j = value;
			}
		}

		internal static bool cAhyQC2BQCdaPw5LluTq()
		{
			return aFR6Uh2BwaEU8oeyOGVe == null;
		}
	}

	private enum DimensionReferenceSide
	{
		Top,
		Bottom,
		Left
	}

	private enum StairTagZone
	{
		UpperLanding,
		Flight,
		LowerLanding
	}

	private sealed class jYmUGKRq996guvMsHeYM
	{
		[CompilerGenerated]
		private readonly int rurRqxMnTeL;

		[CompilerGenerated]
		private readonly List<TJVViqRqY6c75MsWs1N1> BytRqmWdL1x;

		[CompilerGenerated]
		private readonly List<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>> lODRqjrHpat;

		[CompilerGenerated]
		private readonly double z20RqNsMM7w;

		[CompilerGenerated]
		private readonly double ewjRqcydkL8;

		private static object rsGmVl2ByTZICwYfm336;

		public int PositionIndex
		{
			[CompilerGenerated]
			get
			{
				return rurRqxMnTeL;
			}
		}

		public List<TJVViqRqY6c75MsWs1N1> Points
		{
			[CompilerGenerated]
			get
			{
				return BytRqmWdL1x;
			}
		}

		public List<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>> Segments
		{
			[CompilerGenerated]
			get
			{
				return lODRqjrHpat;
			}
		}

		public double DepthAlignment
		{
			[CompilerGenerated]
			get
			{
				return z20RqNsMM7w;
			}
		}

		public double ViewDistance
		{
			[CompilerGenerated]
			get
			{
				return ewjRqcydkL8;
			}
		}

		public double MinU
		{
			get
			{
				if (Points.Count > 0)
				{
					return Points.Min((TJVViqRqY6c75MsWs1N1 point) => point.U);
				}
				return 0.0;
			}
		}

		public double MaxU
		{
			get
			{
				if (Points.Count > 0)
				{
					return Points.Max((TJVViqRqY6c75MsWs1N1 point) => point.U);
				}
				return 0.0;
			}
		}

		public double MinV
		{
			get
			{
				if (Points.Count > 0)
				{
					return Points.Min((TJVViqRqY6c75MsWs1N1 point) => point.V);
				}
				return 0.0;
			}
		}

		public double MaxV
		{
			get
			{
				if (Points.Count > 0)
				{
					return Points.Max((TJVViqRqY6c75MsWs1N1 point) => point.V);
				}
				return 0.0;
			}
		}

		public double CenterU => (MinU + MaxU) * 0.5;

		public double ProjectedSpan
		{
			get
			{
				double num = MaxU - MinU;
				double num2 = MaxV - MinV;
				return Math.Sqrt(num * num + num2 * num2);
			}
		}

		public jYmUGKRq996guvMsHeYM(int int_0, List<TJVViqRqY6c75MsWs1N1> list_2, List<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>> list_3, double double_2, double double_3)
		{
			rurRqxMnTeL = int_0;
			BytRqmWdL1x = list_2 ?? new List<TJVViqRqY6c75MsWs1N1>();
			lODRqjrHpat = list_3 ?? new List<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>>();
			z20RqNsMM7w = double_2;
			ewjRqcydkL8 = double_3;
		}

		internal static bool gInSpu2BSiVQTaMGYSYn()
		{
			return rsGmVl2ByTZICwYfm336 == null;
		}
	}

	private sealed class RebarInfo
	{
		[CompilerGenerated]
		private readonly Rebar lAvRqZy4q9U;

		[CompilerGenerated]
		private readonly string XExRqPKnBnw;

		[CompilerGenerated]
		private string u2WRqRYPJZG;

		[CompilerGenerated]
		private readonly List<TJVViqRqY6c75MsWs1N1> ce2RqJO3Qjf;

		[CompilerGenerated]
		private readonly double aejRqDviRm8;

		[CompilerGenerated]
		private readonly double Gh5RqbucORS;

		[CompilerGenerated]
		private readonly double u1uRqvyEQQo;

		[CompilerGenerated]
		private bool cSfRqBfPVPX;

		[CompilerGenerated]
		private readonly bool ltmRqGfuPcn;

		[CompilerGenerated]
		private readonly StairTagZone scFRqh97kqE;

		[CompilerGenerated]
		private readonly int vHVRqwTNLM5;

		[CompilerGenerated]
		private readonly int LYWRqQj0RwA;

		[CompilerGenerated]
		private readonly double L7PRq6dOo9O;

		[CompilerGenerated]
		private readonly string Rd1RqrXoqYU;

		private static object Sa0qgZ2B8rAreZlImWVc;

		public Rebar Rebar
		{
			[CompilerGenerated]
			get
			{
				return lAvRqZy4q9U;
			}
		}

		public string Role
		{
			[CompilerGenerated]
			get
			{
				return XExRqPKnBnw;
			}
		}

		public string GroupKey
		{
			[CompilerGenerated]
			get
			{
				return u2WRqRYPJZG;
			}
			[CompilerGenerated]
			private set
			{
				u2WRqRYPJZG = value;
			}
		}

		public List<TJVViqRqY6c75MsWs1N1> Points
		{
			[CompilerGenerated]
			get
			{
				return ce2RqJO3Qjf;
			}
		}

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return aejRqDviRm8;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return Gh5RqbucORS;
			}
		}

		public double CenterU
		{
			[CompilerGenerated]
			get
			{
				return u1uRqvyEQQo;
			}
		}

		public double Width => MaxU - MinU;

		public bool IsTop
		{
			[CompilerGenerated]
			get
			{
				return cSfRqBfPVPX;
			}
			[CompilerGenerated]
			set
			{
				cSfRqBfPVPX = value;
			}
		}

		public bool IsDistribution
		{
			[CompilerGenerated]
			get
			{
				return ltmRqGfuPcn;
			}
		}

		public StairTagZone Zone
		{
			[CompilerGenerated]
			get
			{
				return scFRqh97kqE;
			}
		}

		public int SectionIndex
		{
			[CompilerGenerated]
			get
			{
				return vHVRqwTNLM5;
			}
		}

		public int PreferredPositionIndex
		{
			[CompilerGenerated]
			get
			{
				return LYWRqQj0RwA;
			}
		}

		public double LayerV
		{
			[CompilerGenerated]
			get
			{
				return L7PRq6dOo9O;
			}
		}

		public string TagIdentity
		{
			[CompilerGenerated]
			get
			{
				return Rd1RqrXoqYU;
			}
		}

		public RebarInfo(Rebar rebar_1, string string_3, string string_4, List<TJVViqRqY6c75MsWs1N1> list_1, double double_3, double double_4, double double_5, bool bool_2, bool bool_3, StairTagZone stairTagZone_1, int int_2, int int_3, double double_6, string string_5)
		{
			lAvRqZy4q9U = rebar_1;
			XExRqPKnBnw = string_3;
			GroupKey = string_4;
			ce2RqJO3Qjf = list_1;
			aejRqDviRm8 = double_3;
			Gh5RqbucORS = double_4;
			u1uRqvyEQQo = double_5;
			IsTop = bool_2;
			ltmRqGfuPcn = bool_3;
			scFRqh97kqE = stairTagZone_1;
			vHVRqwTNLM5 = int_2;
			LYWRqQj0RwA = int_3;
			L7PRq6dOo9O = double_6;
			Rd1RqrXoqYU = string_5 ?? string.Empty;
		}

		public void LALRqTQETSe()
		{
			GroupKey = Zone.ToString() + "_" + (IsDistribution ? "DIST" : "MAIN") + "_" + ((!IsTop) ? "B" : "T");
		}

		public TJVViqRqY6c75MsWs1N1 rtORq3tP8UU(double double_3)
		{
			if (Points != null && Points.Count != 0)
			{
				TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N = Points[0];
				double num = Math.Abs(tJVViqRqY6c75MsWs1N.U - double_3);
				for (int i = 0; i < Points.Count - 1; i++)
				{
					TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N2 = Points[i];
					TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N3 = Points[i + 1];
					double num2 = Math.Min(tJVViqRqY6c75MsWs1N2.U, tJVViqRqY6c75MsWs1N3.U);
					double num3 = Math.Max(tJVViqRqY6c75MsWs1N2.U, tJVViqRqY6c75MsWs1N3.U);
					double num4 = tJVViqRqY6c75MsWs1N3.U - tJVViqRqY6c75MsWs1N2.U;
					if (!(double_3 >= num2 - 1E-09) || !(double_3 <= num3 + 1E-09) || !(Math.Abs(num4) > 1E-09))
					{
						double num5 = Math.Abs(tJVViqRqY6c75MsWs1N2.U - double_3);
						if (num5 < num)
						{
							tJVViqRqY6c75MsWs1N = tJVViqRqY6c75MsWs1N2;
							num = num5;
						}
						double num6 = Math.Abs(tJVViqRqY6c75MsWs1N3.U - double_3);
						if (!(num6 >= num))
						{
							tJVViqRqY6c75MsWs1N = tJVViqRqY6c75MsWs1N3;
							num = num6;
						}
						continue;
					}
					double num7 = (double_3 - tJVViqRqY6c75MsWs1N2.U) / num4;
					return new TJVViqRqY6c75MsWs1N1(double_3, tJVViqRqY6c75MsWs1N2.V + (tJVViqRqY6c75MsWs1N3.V - tJVViqRqY6c75MsWs1N2.V) * num7);
				}
				return tJVViqRqY6c75MsWs1N;
			}
			return new TJVViqRqY6c75MsWs1N1(double_3, 0.0);
		}

		internal static bool MBcCEq2B5vGgI8Onpx5K()
		{
			return Sa0qgZ2B8rAreZlImWVc == null;
		}
	}

	private sealed class ck8DUvRqXWkeC8KXBSki
	{
		[CompilerGenerated]
		private readonly DDaa14RqttpvkAjgPbTe nRhRqWhQiC2 = new DDaa14RqttpvkAjgPbTe();

		[CompilerGenerated]
		private readonly DDaa14RqttpvkAjgPbTe lMJRq8IWbiv = new DDaa14RqttpvkAjgPbTe();

		[CompilerGenerated]
		private readonly List<TJVViqRqY6c75MsWs1N1> mZrRq5CnB5L = new List<TJVViqRqY6c75MsWs1N1>();

		[CompilerGenerated]
		private readonly List<OBwbo3Rqatg8DlGA9lrn> sluRqut87NA = new List<OBwbo3Rqatg8DlGA9lrn>();

		[CompilerGenerated]
		private readonly List<Pr1w1MRq7RDcLucCKXMR> qHkRq1823n0 = new List<Pr1w1MRq7RDcLucCKXMR>();

		private static object aQOl8S2B10jdo1rh3PrX;

		public DDaa14RqttpvkAjgPbTe Bounds
		{
			[CompilerGenerated]
			get
			{
				return nRhRqWhQiC2;
			}
		}

		public DDaa14RqttpvkAjgPbTe BeamBounds
		{
			[CompilerGenerated]
			get
			{
				return lMJRq8IWbiv;
			}
		}

		public List<TJVViqRqY6c75MsWs1N1> Points
		{
			[CompilerGenerated]
			get
			{
				return mZrRq5CnB5L;
			}
		}

		public List<OBwbo3Rqatg8DlGA9lrn> Edges
		{
			[CompilerGenerated]
			get
			{
				return sluRqut87NA;
			}
		}

		public List<Pr1w1MRq7RDcLucCKXMR> PointReferences
		{
			[CompilerGenerated]
			get
			{
				return qHkRq1823n0;
			}
		}

		public IEnumerable<OBwbo3Rqatg8DlGA9lrn> ConcreteEdges => Edges.Where((OBwbo3Rqatg8DlGA9lrn edge) => !edge.IsStep);

		public IEnumerable<OBwbo3Rqatg8DlGA9lrn> StepEdges => Edges.Where((OBwbo3Rqatg8DlGA9lrn edge) => edge.IsStep);

		public IEnumerable<OBwbo3Rqatg8DlGA9lrn> HorizontalEdges => ConcreteEdges.Where((OBwbo3Rqatg8DlGA9lrn edge) => edge.IsHorizontal);

		public IEnumerable<OBwbo3Rqatg8DlGA9lrn> VerticalEdges => ConcreteEdges.Where((OBwbo3Rqatg8DlGA9lrn edge) => edge.IsVertical);

		public IEnumerable<OBwbo3Rqatg8DlGA9lrn> StepHorizontalEdges => StepEdges.Where((OBwbo3Rqatg8DlGA9lrn edge) => edge.IsHorizontal);

		public IEnumerable<OBwbo3Rqatg8DlGA9lrn> StepVerticalEdges => StepEdges.Where((OBwbo3Rqatg8DlGA9lrn edge) => edge.IsVertical);

		public void c4MRq0XYoFQ(View view_0, XYZ xyz_0)
		{
			double num = AEbiobuMmm8(view_0, xyz_0);
			double num2 = BKRiov1cHxB(view_0, xyz_0);
			Points.Add(new TJVViqRqY6c75MsWs1N1(num, num2));
			Bounds.Add(num, num2);
		}

		public void o8eRq2FEdfe(View view_0, XYZ xyz_0, XYZ xyz_1, Reference reference_0, bool bool_0 = false, bool bool_1 = false)
		{
			TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N = new TJVViqRqY6c75MsWs1N1(AEbiobuMmm8(view_0, xyz_0), BKRiov1cHxB(view_0, xyz_0));
			TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N2 = new TJVViqRqY6c75MsWs1N1(AEbiobuMmm8(view_0, xyz_1), BKRiov1cHxB(view_0, xyz_1));
			if (!bool_0)
			{
				Points.Add(tJVViqRqY6c75MsWs1N);
				Points.Add(tJVViqRqY6c75MsWs1N2);
				Bounds.Add(tJVViqRqY6c75MsWs1N.U, tJVViqRqY6c75MsWs1N.V);
				Bounds.Add(tJVViqRqY6c75MsWs1N2.U, tJVViqRqY6c75MsWs1N2.V);
			}
			if (bool_1)
			{
				BeamBounds.Add(tJVViqRqY6c75MsWs1N.U, tJVViqRqY6c75MsWs1N.V);
				BeamBounds.Add(tJVViqRqY6c75MsWs1N2.U, tJVViqRqY6c75MsWs1N2.V);
			}
			Edges.Add(new OBwbo3Rqatg8DlGA9lrn(tJVViqRqY6c75MsWs1N, tJVViqRqY6c75MsWs1N2, reference_0, bool_0));
		}

		public void N7dRqfKsxoa(View view_0, XYZ xyz_0, Reference reference_0, bool bool_0)
		{
			if (xyz_0 != null && reference_0 != null)
			{
				TJVViqRqY6c75MsWs1N1 k4mhJyPWxwM = new TJVViqRqY6c75MsWs1N1(AEbiobuMmm8(view_0, xyz_0), BKRiov1cHxB(view_0, xyz_0));
				if (!PointReferences.Any((Pr1w1MRq7RDcLucCKXMR item) => item.IsStep == bool_0 && Math.Abs(item.Point.U - k4mhJyPWxwM.U) <= TrlioGF4xTn(2.0) && Math.Abs(item.Point.V - k4mhJyPWxwM.V) <= TrlioGF4xTn(2.0)))
				{
					PointReferences.Add(new Pr1w1MRq7RDcLucCKXMR(k4mhJyPWxwM, reference_0, bool_0));
				}
			}
		}

		public double jeORqIu5mUu(double double_0)
		{
			return VpwRqSVMrqF(double_0, bool_0: true);
		}

		public double sSFRqy4tWdx(double double_0)
		{
			return VpwRqSVMrqF(double_0, bool_0: false);
		}

		private double VpwRqSVMrqF(double double_0, bool bool_0)
		{
			if (Points.Count == 0)
			{
				if (!bool_0)
				{
					return Bounds.MinV;
				}
				return Bounds.MaxV;
			}
			double TykhJ5ZqVBv = Math.Max(TrlioGF4xTn(80.0), Bounds.Width * 0.025);
			List<double> list = new List<double>();
			foreach (OBwbo3Rqatg8DlGA9lrn concreteEdge in ConcreteEdges)
			{
				double u = concreteEdge.First.U;
				double u2 = concreteEdge.Second.U;
				double num = Math.Min(u, u2);
				double num2 = Math.Max(u, u2);
				double num3 = u2 - u;
				if (Math.Abs(num3) > 1E-09)
				{
					if (!(double_0 < num - TykhJ5ZqVBv) && !(double_0 > num2 + TykhJ5ZqVBv))
					{
						double num4 = (lf4ioQbiowd(double_0, num, num2) - u) / num3;
						list.Add(concreteEdge.First.V + (concreteEdge.Second.V - concreteEdge.First.V) * num4);
					}
				}
				else if (Math.Abs(double_0 - u) <= TykhJ5ZqVBv)
				{
					list.Add(concreteEdge.First.V);
					list.Add(concreteEdge.Second.V);
				}
			}
			if (list.Count <= 0)
			{
				List<TJVViqRqY6c75MsWs1N1> list2 = Points.Where((TJVViqRqY6c75MsWs1N1 point) => Math.Abs(point.U - double_0) <= TykhJ5ZqVBv).ToList();
				if (list2.Count == 0)
				{
					list2 = Points.OrderBy((TJVViqRqY6c75MsWs1N1 point) => Math.Abs(point.U - double_0)).Take(4).ToList();
				}
				if (!bool_0)
				{
					return list2.Min((TJVViqRqY6c75MsWs1N1 point) => point.V);
				}
				return list2.Max((TJVViqRqY6c75MsWs1N1 point) => point.V);
			}
			if (bool_0)
			{
				return list.Max();
			}
			return list.Min();
		}

		internal static bool zcvErc2B7bNOXtrt1xNy()
		{
			return aQOl8S2B10jdo1rh3PrX == null;
		}
	}

	private sealed class Pr1w1MRq7RDcLucCKXMR
	{
		[CompilerGenerated]
		private readonly TJVViqRqY6c75MsWs1N1 bvuRqO9bjaa;

		[CompilerGenerated]
		private readonly Reference BYgRqqggvMS;

		[CompilerGenerated]
		private readonly bool eRCRqgGxkd2;

		private static object rUpxgE2Bqqict5PZWM0Y;

		public TJVViqRqY6c75MsWs1N1 Point
		{
			[CompilerGenerated]
			get
			{
				return bvuRqO9bjaa;
			}
		}

		public Reference Reference
		{
			[CompilerGenerated]
			get
			{
				return BYgRqqggvMS;
			}
		}

		public bool IsStep
		{
			[CompilerGenerated]
			get
			{
				return eRCRqgGxkd2;
			}
		}

		public Pr1w1MRq7RDcLucCKXMR(TJVViqRqY6c75MsWs1N1 tjvviqRqY6c75MsWs1N1_1, Reference reference_1, bool bool_1)
		{
			bvuRqO9bjaa = tjvviqRqY6c75MsWs1N1_1;
			BYgRqqggvMS = reference_1;
			eRCRqgGxkd2 = bool_1;
		}

		internal static bool OXNOA62Bg3k60AFthFuM()
		{
			return rUpxgE2Bqqict5PZWM0Y == null;
		}
	}

	private sealed class OBwbo3Rqatg8DlGA9lrn
	{
		[CompilerGenerated]
		private readonly TJVViqRqY6c75MsWs1N1 XG4RqE3bAfg;

		[CompilerGenerated]
		private readonly TJVViqRqY6c75MsWs1N1 HYFRq4SYd4U;

		[CompilerGenerated]
		private readonly Reference iuyRqoYaIo2;

		[CompilerGenerated]
		private readonly bool o9lRqkGVZhw;

		[CompilerGenerated]
		private readonly bool Th3RqAVT2nA;

		[CompilerGenerated]
		private readonly bool URNRqFRxP8e;

		private static object mxnIKb2BKGi1uLKJIopn;

		public TJVViqRqY6c75MsWs1N1 First
		{
			[CompilerGenerated]
			get
			{
				return XG4RqE3bAfg;
			}
		}

		public TJVViqRqY6c75MsWs1N1 Second
		{
			[CompilerGenerated]
			get
			{
				return HYFRq4SYd4U;
			}
		}

		public Reference Reference
		{
			[CompilerGenerated]
			get
			{
				return iuyRqoYaIo2;
			}
		}

		public bool IsStep
		{
			[CompilerGenerated]
			get
			{
				return o9lRqkGVZhw;
			}
		}

		public double CenterU => (First.U + Second.U) * 0.5;

		public double CenterV => (First.V + Second.V) * 0.5;

		public double LengthU => Math.Abs(Second.U - First.U);

		public bool IsHorizontal
		{
			[CompilerGenerated]
			get
			{
				return Th3RqAVT2nA;
			}
		}

		public bool IsVertical
		{
			[CompilerGenerated]
			get
			{
				return URNRqFRxP8e;
			}
		}

		public OBwbo3Rqatg8DlGA9lrn(TJVViqRqY6c75MsWs1N1 tjvviqRqY6c75MsWs1N1_2, TJVViqRqY6c75MsWs1N1 tjvviqRqY6c75MsWs1N1_3, Reference reference_0, bool bool_3)
		{
			XG4RqE3bAfg = tjvviqRqY6c75MsWs1N1_2;
			HYFRq4SYd4U = tjvviqRqY6c75MsWs1N1_3;
			iuyRqoYaIo2 = reference_0;
			o9lRqkGVZhw = bool_3;
			double num = Math.Abs(tjvviqRqY6c75MsWs1N1_3.U - tjvviqRqY6c75MsWs1N1_2.U);
			double num2 = Math.Abs(tjvviqRqY6c75MsWs1N1_3.V - tjvviqRqY6c75MsWs1N1_2.V);
			double num3 = Math.Sqrt(num * num + num2 * num2);
			Th3RqAVT2nA = !(num <= TrlioGF4xTn(50.0)) && num2 <= Math.Max(TrlioGF4xTn(3.0), num3 * 0.08);
			URNRqFRxP8e = !(num2 <= TrlioGF4xTn(50.0)) && num <= Math.Max(TrlioGF4xTn(3.0), num3 * 0.08);
		}

		public TJVViqRqY6c75MsWs1N1 jimRqKYxCWE(double double_0)
		{
			if (!(Math.Abs(First.U - double_0) > Math.Abs(Second.U - double_0)))
			{
				return First;
			}
			return Second;
		}

		internal static bool GXZtJF2BE55DAdp5xokR()
		{
			return mxnIKb2BKGi1uLKJIopn == null;
		}
	}

	private sealed class TJVViqRqY6c75MsWs1N1
	{
		[CompilerGenerated]
		private readonly double tvwRqdr4g4K;

		[CompilerGenerated]
		private readonly double eBwRqpEAlQ4;

		private static object XFdAXL2BoNc0Tn9jmLtn;

		public double U
		{
			[CompilerGenerated]
			get
			{
				return tvwRqdr4g4K;
			}
		}

		public double V
		{
			[CompilerGenerated]
			get
			{
				return eBwRqpEAlQ4;
			}
		}

		public TJVViqRqY6c75MsWs1N1(double double_2, double double_3)
		{
			tvwRqdr4g4K = double_2;
			eBwRqpEAlQ4 = double_3;
		}

		internal static bool pjikG82Bk9CDCJ0X3pmv()
		{
			return XFdAXL2BoNc0Tn9jmLtn == null;
		}
	}

	private sealed class DDaa14RqttpvkAjgPbTe
	{
		[CompilerGenerated]
		private bool PNtRqzu3of2;

		[CompilerGenerated]
		private double veVRgV4EMxA;

		[CompilerGenerated]
		private double sPTRgnnnsEb;

		[CompilerGenerated]
		private double vA0RgslVqoM;

		[CompilerGenerated]
		private double A4jRgHFEDTb;

		private static object CqJtxi2BF37FvHhTNdq6;

		public bool HasValue
		{
			[CompilerGenerated]
			get
			{
				return PNtRqzu3of2;
			}
			[CompilerGenerated]
			private set
			{
				PNtRqzu3of2 = value;
			}
		}

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return veVRgV4EMxA;
			}
			[CompilerGenerated]
			private set
			{
				veVRgV4EMxA = value;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return sPTRgnnnsEb;
			}
			[CompilerGenerated]
			private set
			{
				sPTRgnnnsEb = value;
			}
		}

		public double MinV
		{
			[CompilerGenerated]
			get
			{
				return vA0RgslVqoM;
			}
			[CompilerGenerated]
			private set
			{
				vA0RgslVqoM = value;
			}
		}

		public double MaxV
		{
			[CompilerGenerated]
			get
			{
				return A4jRgHFEDTb;
			}
			[CompilerGenerated]
			private set
			{
				A4jRgHFEDTb = value;
			}
		}

		public double Width => MaxU - MinU;

		public double Height => MaxV - MinV;

		public double CenterU => (MinU + MaxU) * 0.5;

		public double CenterV => (MinV + MaxV) * 0.5;

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "[{0:F3},{1:F3}]x[{2:F3},{3:F3}]", MinU, MaxU, MinV, MaxV);
		}

		public void Add(double u, double v)
		{
			if (!HasValue)
			{
				double minU = (MaxU = u);
				MinU = minU;
				minU = (MaxV = v);
				MinV = minU;
				HasValue = true;
			}
			else
			{
				MinU = Math.Min(MinU, u);
				MaxU = Math.Max(MaxU, u);
				MinV = Math.Min(MinV, v);
				MaxV = Math.Max(MaxV, v);
			}
		}

		internal static bool oaxite2BYy5stVIBFjN0()
		{
			return CqJtxi2BF37FvHhTNdq6 == null;
		}
	}

	private sealed class rmoUMZRgU8jeOApC3nFM
	{
		[CompilerGenerated]
		private readonly double YF4RgiQFgtW;

		[CompilerGenerated]
		private readonly double ASARgeW3P3Q;

		[CompilerGenerated]
		private readonly double jRHRglFsaBc;

		[CompilerGenerated]
		private readonly double zwERgMI1Cf9;

		internal static object TkCx7R2BpEpXodt44BED;

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return YF4RgiQFgtW;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return ASARgeW3P3Q;
			}
		}

		public double MinV
		{
			[CompilerGenerated]
			get
			{
				return jRHRglFsaBc;
			}
		}

		public double MaxV
		{
			[CompilerGenerated]
			get
			{
				return zwERgMI1Cf9;
			}
		}

		public rmoUMZRgU8jeOApC3nFM(double double_4, double double_5, double double_6, double double_7)
		{
			YF4RgiQFgtW = Math.Min(double_4, double_5);
			ASARgeW3P3Q = Math.Max(double_4, double_5);
			jRHRglFsaBc = Math.Min(double_6, double_7);
			zwERgMI1Cf9 = Math.Max(double_6, double_7);
		}

		public bool lwrRgLwD6F7(rmoUMZRgU8jeOApC3nFM rmoUMZRgU8jeOApC3nFM_0, double double_4)
		{
			if (rmoUMZRgU8jeOApC3nFM_0 != null)
			{
				if (MinU >= rmoUMZRgU8jeOApC3nFM_0.MaxU + double_4 || !(MaxU > rmoUMZRgU8jeOApC3nFM_0.MinU - double_4) || !(MinV < rmoUMZRgU8jeOApC3nFM_0.MaxV + double_4))
				{
					return false;
				}
				return MaxV > rmoUMZRgU8jeOApC3nFM_0.MinV - double_4;
			}
			return false;
		}

		public rmoUMZRgU8jeOApC3nFM veKRgCF84j4(double double_4, double double_5)
		{
			return new rmoUMZRgU8jeOApC3nFM(MinU + double_4, MaxU + double_4, MinV + double_5, MaxV + double_5);
		}

		internal static bool SnIwp52Btg85iDsJt0sH()
		{
			return TkCx7R2BpEpXodt44BED == null;
		}
	}

	private sealed class IcOd2hRg91XBAsQyTobm
	{
		[CompilerGenerated]
		private readonly double jcsRgxr0fkv;

		[CompilerGenerated]
		private readonly Reference cS5RgmtRMN3;

		[CompilerGenerated]
		private readonly bool XRdRgjyZf09;

		[CompilerGenerated]
		private readonly double SmYRgNJN6pW;

		private static object IYjuRh2GViP2o1LT7oOc;

		public double Coord
		{
			[CompilerGenerated]
			get
			{
				return jcsRgxr0fkv;
			}
		}

		public Reference Reference
		{
			[CompilerGenerated]
			get
			{
				return cS5RgmtRMN3;
			}
		}

		public bool IsGrid
		{
			[CompilerGenerated]
			get
			{
				return XRdRgjyZf09;
			}
		}

		public double SortKey
		{
			[CompilerGenerated]
			get
			{
				return SmYRgNJN6pW;
			}
		}

		public IcOd2hRg91XBAsQyTobm(double double_2, Reference reference_1, bool bool_1, double double_3)
		{
			jcsRgxr0fkv = double_2;
			cS5RgmtRMN3 = reference_1;
			XRdRgjyZf09 = bool_1;
			SmYRgNJN6pW = double_3;
		}

		internal static bool X90Sii2Gnm70fm2270U4()
		{
			return IYjuRh2GViP2o1LT7oOc == null;
		}
	}

	private sealed class DjrA7rRgclLUywAwbh0b
	{
		[CompilerGenerated]
		private readonly Reference xmNRgTm1fcl;

		[CompilerGenerated]
		private readonly TJVViqRqY6c75MsWs1N1 a0gRg3hK8OB;

		internal static object Vx276o2GH0eLOI1j57sp;

		public Reference Reference
		{
			[CompilerGenerated]
			get
			{
				return xmNRgTm1fcl;
			}
		}

		public TJVViqRqY6c75MsWs1N1 Point
		{
			[CompilerGenerated]
			get
			{
				return a0gRg3hK8OB;
			}
		}

		public DjrA7rRgclLUywAwbh0b(Reference reference_1, TJVViqRqY6c75MsWs1N1 tjvviqRqY6c75MsWs1N1_1)
		{
			xmNRgTm1fcl = reference_1;
			a0gRg3hK8OB = tjvviqRqY6c75MsWs1N1_1;
		}

		internal static bool bpPNwD2GUdxqxZNkvkVQ()
		{
			return Vx276o2GH0eLOI1j57sp == null;
		}
	}

	private sealed class MWhfD8RgZkY7truBCJIj
	{
		[CompilerGenerated]
		private string HSaRgPs7KTc = string.Empty;

		[CompilerGenerated]
		private readonly List<Rebar> cB3RgRBYhnu = new List<Rebar>();

		[CompilerGenerated]
		private readonly List<DjrA7rRgclLUywAwbh0b> P7iRgJSASP3 = new List<DjrA7rRgclLUywAwbh0b>();

		[CompilerGenerated]
		private readonly List<Reference> vf2RgDfN9B9 = new List<Reference>();

		[CompilerGenerated]
		private bool svyRgb8Ay4r;

		[CompilerGenerated]
		private bool SK4Rgv0bBrq;

		[CompilerGenerated]
		private bool S5PRgBUgT2v;

		[CompilerGenerated]
		private double mAIRgGB65UJ;

		[CompilerGenerated]
		private double zQnRghxtNS5 = 1.0;

		[CompilerGenerated]
		private double IM0RgwyOKnA;

		[CompilerGenerated]
		private readonly List<TJVViqRqY6c75MsWs1N1> R8iRgQXveM5 = new List<TJVViqRqY6c75MsWs1N1>();

		[CompilerGenerated]
		private string GiBRg6Kcmvw = string.Empty;

		[CompilerGenerated]
		private int p9URgrVSvAu;

		[CompilerGenerated]
		private bool dO5RgX40wcj = true;

		internal static object S4wgem2GCdBqJyg2e7g4;

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return HSaRgPs7KTc;
			}
			[CompilerGenerated]
			set
			{
				HSaRgPs7KTc = value;
			}
		}

		public List<Rebar> Rebars
		{
			[CompilerGenerated]
			get
			{
				return cB3RgRBYhnu;
			}
		}

		public List<DjrA7rRgclLUywAwbh0b> Targets
		{
			[CompilerGenerated]
			get
			{
				return P7iRgJSASP3;
			}
		}

		public List<Reference> FallbackReferences
		{
			[CompilerGenerated]
			get
			{
				return vf2RgDfN9B9;
			}
		}

		public bool Above
		{
			[CompilerGenerated]
			get
			{
				return svyRgb8Ay4r;
			}
			[CompilerGenerated]
			set
			{
				svyRgb8Ay4r = value;
			}
		}

		public bool IsDistribution
		{
			[CompilerGenerated]
			get
			{
				return SK4Rgv0bBrq;
			}
			[CompilerGenerated]
			set
			{
				SK4Rgv0bBrq = value;
			}
		}

		public bool IsDot
		{
			[CompilerGenerated]
			get
			{
				return S5PRgBUgT2v;
			}
			[CompilerGenerated]
			set
			{
				S5PRgBUgT2v = value;
			}
		}

		public double ElbowU
		{
			[CompilerGenerated]
			get
			{
				return mAIRgGB65UJ;
			}
			[CompilerGenerated]
			set
			{
				mAIRgGB65UJ = value;
			}
		}

		public double DirU
		{
			[CompilerGenerated]
			get
			{
				return zQnRghxtNS5;
			}
			[CompilerGenerated]
			set
			{
				zQnRghxtNS5 = value;
			}
		}

		public double DirV
		{
			[CompilerGenerated]
			get
			{
				return IM0RgwyOKnA;
			}
			[CompilerGenerated]
			set
			{
				IM0RgwyOKnA = value;
			}
		}

		public List<TJVViqRqY6c75MsWs1N1> Anchors
		{
			[CompilerGenerated]
			get
			{
				return R8iRgQXveM5;
			}
		}

		public string GroupId
		{
			[CompilerGenerated]
			get
			{
				return GiBRg6Kcmvw;
			}
			[CompilerGenerated]
			set
			{
				GiBRg6Kcmvw = value;
			}
		}

		public int GroupOrder
		{
			[CompilerGenerated]
			get
			{
				return p9URgrVSvAu;
			}
			[CompilerGenerated]
			set
			{
				p9URgrVSvAu = value;
			}
		}

		public bool PreferRight
		{
			[CompilerGenerated]
			get
			{
				return dO5RgX40wcj;
			}
			[CompilerGenerated]
			set
			{
				dO5RgX40wcj = value;
			}
		}

		internal static bool PcdYdv2GinjmkWtxVYOJ()
		{
			return S4wgem2GCdBqJyg2e7g4 == null;
		}
	}

	private sealed class pX9cnQRg0BZysaIIWDFk
	{
		[CompilerGenerated]
		private readonly Rebar K47Rg2e8G94;

		[CompilerGenerated]
		private readonly int lkDRgfdTV3O;

		[CompilerGenerated]
		private readonly jYmUGKRq996guvMsHeYM bNjRgIA4YXA;

		internal static object PnsyLo2Gljeu5IP44N6Z;

		public Rebar Rebar
		{
			[CompilerGenerated]
			get
			{
				return K47Rg2e8G94;
			}
		}

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return lkDRgfdTV3O;
			}
		}

		public jYmUGKRq996guvMsHeYM Projection
		{
			[CompilerGenerated]
			get
			{
				return bNjRgIA4YXA;
			}
		}

		public pX9cnQRg0BZysaIIWDFk(Rebar rebar_1, int int_1, jYmUGKRq996guvMsHeYM jYmUGKRq996guvMsHeYM_1)
		{
			K47Rg2e8G94 = rebar_1;
			lkDRgfdTV3O = int_1;
			bNjRgIA4YXA = jYmUGKRq996guvMsHeYM_1;
		}

		internal static bool bbvXYt2GMpkPPnqee0ME()
		{
			return PnsyLo2Gljeu5IP44N6Z == null;
		}
	}

	private sealed class nXGr68RgyE5hFni8E4iy
	{
		[CompilerGenerated]
		private double juNRgSdP3o0;

		[CompilerGenerated]
		private IcOd2hRg91XBAsQyTobm FaaRgWlXQSE;

		[CompilerGenerated]
		private IcOd2hRg91XBAsQyTobm BP5Rg8qk9pJ;

		[CompilerGenerated]
		private OBwbo3Rqatg8DlGA9lrn kHfRg59hNeM;

		[CompilerGenerated]
		private bool EANRguSM4uW;

		internal static object IYS6PI2GxmjWZLyMopZE;

		public double V
		{
			[CompilerGenerated]
			get
			{
				return juNRgSdP3o0;
			}
			[CompilerGenerated]
			set
			{
				juNRgSdP3o0 = value;
			}
		}

		public IcOd2hRg91XBAsQyTobm SurfaceRef
		{
			[CompilerGenerated]
			get
			{
				return FaaRgWlXQSE;
			}
			[CompilerGenerated]
			set
			{
				FaaRgWlXQSE = value;
			}
		}

		public IcOd2hRg91XBAsQyTobm BottomRef
		{
			[CompilerGenerated]
			get
			{
				return BP5Rg8qk9pJ;
			}
			[CompilerGenerated]
			set
			{
				BP5Rg8qk9pJ = value;
			}
		}

		public OBwbo3Rqatg8DlGA9lrn SurfaceEdge
		{
			[CompilerGenerated]
			get
			{
				return kHfRg59hNeM;
			}
			[CompilerGenerated]
			set
			{
				kHfRg59hNeM = value;
			}
		}

		public bool FromLevel
		{
			[CompilerGenerated]
			get
			{
				return EANRguSM4uW;
			}
			[CompilerGenerated]
			set
			{
				EANRguSM4uW = value;
			}
		}

		internal static bool bNmSb22GmMV4CHSmMuOr()
		{
			return IYS6PI2GxmjWZLyMopZE == null;
		}
	}

	private sealed class uGs9vVRg1xqaxsLhQtOX
	{
		[CompilerGenerated]
		private readonly string AfCRg70NZ6R;

		[CompilerGenerated]
		private readonly ElementId AO1RgODmcRT;

		[CompilerGenerated]
		private readonly Rebar gaKRgqVaHTE;

		[CompilerGenerated]
		private readonly List<TJVViqRqY6c75MsWs1N1> CB4RggooGPV;

		[CompilerGenerated]
		private readonly bool H6FRgafrE7e;

		[CompilerGenerated]
		private readonly double I7PRgKfLxkg;

		[CompilerGenerated]
		private readonly double YerRgECP5mx;

		[CompilerGenerated]
		private readonly double YFeRg4lmZ5f;

		[CompilerGenerated]
		private readonly double EdJRgo5wIVw;

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return AfCRg70NZ6R;
			}
		}

		public ElementId TagId
		{
			[CompilerGenerated]
			get
			{
				return AO1RgODmcRT;
			}
		}

		public Rebar Rebar
		{
			[CompilerGenerated]
			get
			{
				return gaKRgqVaHTE;
			}
		}

		public List<TJVViqRqY6c75MsWs1N1> Targets
		{
			[CompilerGenerated]
			get
			{
				return CB4RggooGPV;
			}
		}

		public bool Manual
		{
			[CompilerGenerated]
			get
			{
				return H6FRgafrE7e;
			}
		}

		public double DxMin
		{
			[CompilerGenerated]
			get
			{
				return I7PRgKfLxkg;
			}
		}

		public double DxMax
		{
			[CompilerGenerated]
			get
			{
				return YerRgECP5mx;
			}
		}

		public double DyMin
		{
			[CompilerGenerated]
			get
			{
				return YFeRg4lmZ5f;
			}
		}

		public double DyMax
		{
			[CompilerGenerated]
			get
			{
				return EdJRgo5wIVw;
			}
		}

		public uGs9vVRg1xqaxsLhQtOX(string string_1, ElementId elementId_1, Rebar rebar_1, List<TJVViqRqY6c75MsWs1N1> list_1, bool bool_1, double double_4, double double_5, double double_6, double double_7)
		{
			AfCRg70NZ6R = string_1 ?? string.Empty;
			AO1RgODmcRT = elementId_1;
			gaKRgqVaHTE = rebar_1;
			CB4RggooGPV = list_1 ?? new List<TJVViqRqY6c75MsWs1N1>();
			H6FRgafrE7e = bool_1;
			I7PRgKfLxkg = double_4;
			YerRgECP5mx = double_5;
			YFeRg4lmZ5f = double_6;
			EdJRgo5wIVw = double_7;
		}
	}

	private sealed class mr2d85RgkHlkAl3Dpcfe : IFailuresPreprocessor
	{
		internal static object cqITQt2G3lvkkk9F4MFm;

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
			{
				if (failureMessage.GetSeverity() == FailureSeverity.Warning)
				{
					failuresAccessor_0.DeleteWarning(failureMessage);
				}
			}
			return FailureProcessingResult.Continue;
		}

		internal static bool KuK82T2GZYvtIyHuge43()
		{
			return cqITQt2G3lvkkk9F4MFm == null;
		}
	}

	private readonly Document qV2ikvCc1yK;

	private readonly Dictionary<ElementId, string> k2ZikBxT60w = new Dictionary<ElementId, string>();

	private readonly List<rmoUMZRgU8jeOApC3nFM> CB6ikGsHEN4 = new List<rmoUMZRgU8jeOApC3nFM>();

	private readonly List<rmoUMZRgU8jeOApC3nFM> fEIikh15ZkO = new List<rmoUMZRgU8jeOApC3nFM>();

	private readonly List<MWhfD8RgZkY7truBCJIj> Y4bikw3c8vI = new List<MWhfD8RgZkY7truBCJIj>();

	private readonly Dictionary<string, Tuple<double, bool>> QWkikQAEROk = new Dictionary<string, Tuple<double, bool>>(StringComparer.Ordinal);

	private readonly List<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>> pTlik6KFJAM = new List<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>>();

	private readonly List<uGs9vVRg1xqaxsLhQtOX> q56ikrnQNug = new List<uGs9vVRg1xqaxsLhQtOX>();

	private Dictionary<string, StairTagOverride> JKnikXTTQlm;

	internal static object Ay6VpNQCrnHrMiehceoI;

	public void f6xi46eDKb0(View view_0, StairAnnotationResult stairAnnotationResult_0)
	{
		int num = 0;
		foreach (KeyValuePair<ElementId, string> item in k2ZikBxT60w)
		{
			IndependentTag independentTag = qV2ikvCc1yK.GetElement(item.Key) as IndependentTag;
			bool flag;
			string text = ((!(flag = independentTag != null && !independentTag.IsOrphaned)) ? string.Empty : independentTag.TagText);
			Log("TAG COMMITTED slot=" + item.Value + " id=" + item.Key.bqynAg4Pog4() + " valid=" + flag + " text=" + text);
			if (flag)
			{
				foreach (Reference taggedReference in independentTag.GetTaggedReferences())
				{
					if (qV2ikvCc1yK.GetElement(taggedReference.ElementId) is Rebar rebar)
					{
						int barIndexFromReference = rebar.GetBarIndexFromReference(taggedReference);
						Log("TAG VISIBILITY slot=" + item.Value + " rebar=" + rebar.Id.bqynAg4Pog4() + " bar=" + barIndexFromReference + " visiblePosition=" + (barIndexFromReference >= 0 && dlyioN5XF02(rebar, view_0, barIndexFromReference)) + " tagHidden=" + independentTag.IsHidden(view_0) + " hasViewBounds=" + (((Element)independentTag).get_BoundingBox(view_0) != null));
					}
				}
			}
			if (flag)
			{
				num++;
			}
			else
			{
				stairAnnotationResult_0.Warnings.Add(item.Value + ": tag không còn hợp lệ sau commit.");
			}
		}
		stairAnnotationResult_0.RebarTagCount = num;
	}

	public StairSectionAnnotator(Document document_1)
	{
		qV2ikvCc1yK = document_1 ?? throw new ArgumentNullException("document");
	}

	public StairAnnotationResult gjDi4rZlsk5(ViewSection viewSection_0, Element element_0, StairSectionAnnotationSettings stairSectionAnnotationSettings_0)
	{
		if (viewSection_0 == null)
		{
			throw new ArgumentNullException("view");
		}
		if (element_0 == null)
		{
			throw new ArgumentNullException("stairHost");
		}
		if (stairSectionAnnotationSettings_0 == null)
		{
			throw new ArgumentNullException("settings");
		}
		StairAnnotationResult stairAnnotationResult2 = new StairAnnotationResult();
		List<Rebar> list = a8Ui4IpDf0N(viewSection_0, element_0.Id);
		stairAnnotationResult2.RebarCount = list.Count;
		if (list.Count != 0)
		{
			ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki2 = BbJi48pCseF(viewSection_0, element_0, list);
			DDaa14RqttpvkAjgPbTe dDaa14RqttpvkAjgPbTe = ck8DUvRqXWkeC8KXBSki2?.Bounds;
			if (dDaa14RqttpvkAjgPbTe == null || dDaa14RqttpvkAjgPbTe.Width < TrlioGF4xTn(10.0) || dDaa14RqttpvkAjgPbTe.Height < TrlioGF4xTn(10.0))
			{
				throw new InvalidOperationException("Không đọc được phạm vi hình học cầu thang trong mặt cắt.");
			}
			DDaa14RqttpvkAjgPbTe dDaa14RqttpvkAjgPbTe2 = x7ci4K27nyG(viewSection_0);
			Log("RUN view=" + viewSection_0.Name + " host=" + element_0.Id.bqynAg4Pog4() + " rebars=" + list.Count + " bounds=" + dDaa14RqttpvkAjgPbTe?.ToString() + " crop=" + dDaa14RqttpvkAjgPbTe2);
			if (stairSectionAnnotationSettings_0.ReplaceExistingAnnotations)
			{
				RV9i4yQMDGX(viewSection_0, list, dDaa14RqttpvkAjgPbTe, element_0.Id);
				qV2ikvCc1yK.Regenerate();
			}
			CB6ikGsHEN4.Clear();
			fEIikh15ZkO.Clear();
			pTlik6KFJAM.Clear();
			q56ikrnQNug.Clear();
			JKnikXTTQlm = stairSectionAnnotationSettings_0.TagOverrides;
			double double_ = dDaa14RqttpvkAjgPbTe.MinU;
			if (stairSectionAnnotationSettings_0.AddOverallDimensions || stairSectionAnnotationSettings_0.AddStepDimensions)
			{
				double_ = g0Qio6gf0gX(viewSection_0, ck8DUvRqXWkeC8KXBSki2, stairSectionAnnotationSettings_0, stairAnnotationResult2);
			}
			if (stairSectionAnnotationSettings_0.AddSpotElevations)
			{
				HdpiofhfEnM(viewSection_0, ck8DUvRqXWkeC8KXBSki2, stairSectionAnnotationSettings_0, double_, stairAnnotationResult2);
			}
			if (stairSectionAnnotationSettings_0.AddConstructionNote)
			{
				double num = (dDaa14RqttpvkAjgPbTe.MaxU - dDaa14RqttpvkAjgPbTe.MinU) * 0.1;
				bool value = ck8DUvRqXWkeC8KXBSki2.jeORqIu5mUu(dDaa14RqttpvkAjgPbTe.MinU + num) < ck8DUvRqXWkeC8KXBSki2.jeORqIu5mUu(dDaa14RqttpvkAjgPbTe.MaxU - num);
				xb7iochNQgP(viewSection_0, list, dDaa14RqttpvkAjgPbTe, stairSectionAnnotationSettings_0, stairAnnotationResult2, value);
				A7cioEoIBLB(viewSection_0);
			}
			if (stairSectionAnnotationSettings_0.AddRebarTags)
			{
				L0RioIElAZu(viewSection_0, list, ck8DUvRqXWkeC8KXBSki2, dDaa14RqttpvkAjgPbTe2, stairSectionAnnotationSettings_0, stairAnnotationResult2);
			}
			return stairAnnotationResult2;
		}
		throw new InvalidOperationException("Không tìm thấy thép cầu thang (HT_Stair_* / HT_Stair3D_*) được host bởi bản thang đã chọn trong mặt cắt hiện hành.");
	}

	private List<qW0LJjROIYtEw9TdwE4x> Nn0i4X2aeMC(ViewSection viewSection_0, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0)
	{
		List<qW0LJjROIYtEw9TdwE4x> list = new List<qW0LJjROIYtEw9TdwE4x>();
		if (viewSection_0 == null || ddaa14RqttpvkAjgPbTe_0 == null)
		{
			return list;
		}
		try
		{
			List<Grid> list2 = new FilteredElementCollector(qV2ikvCc1yK, viewSection_0.Id).OfClass(typeof(Grid)).Cast<Grid>().ToList();
			if (list2.Count == 0)
			{
				list2 = new FilteredElementCollector(qV2ikvCc1yK).OfClass(typeof(Grid)).Cast<Grid>().ToList();
			}
			XYZ source = viewSection_0.RightDirection.Normalize();
			XYZ origin = viewSection_0.Origin;
			List<qW0LJjROIYtEw9TdwE4x> list3 = new List<qW0LJjROIYtEw9TdwE4x>();
			foreach (Grid item in list2)
			{
				try
				{
					if (item.IsCurved)
					{
						continue;
					}
					IList<Curve> curvesInView = item.GetCurvesInView(DatumExtentType.ViewSpecific, viewSection_0);
					if (curvesInView == null || curvesInView.Count == 0)
					{
						curvesInView = item.GetCurvesInView(DatumExtentType.Model, viewSection_0);
					}
					object obj;
					if (curvesInView != null)
					{
						obj = curvesInView.OfType<Line>().FirstOrDefault();
						if (obj != null)
						{
							goto IL_00cb;
						}
					}
					else
					{
						obj = null;
					}
					obj = item.Curve as Line;
					goto IL_00cb;
					IL_00cb:
					Line line = (Line)obj;
					if (!(line == null))
					{
						XYZ endPoint = line.GetEndPoint(0);
						if (Math.Abs((line.GetEndPoint(1) - endPoint).Normalize().DotProduct(source)) <= 0.45)
						{
							double num = (endPoint - origin).DotProduct(source);
							list3.Add(new qW0LJjROIYtEw9TdwE4x
							{
								Grid = item,
								Name = item.Name,
								U = num,
								IsLeft = (num < (ddaa14RqttpvkAjgPbTe_0.MinU + ddaa14RqttpvkAjgPbTe_0.MaxU) * 0.5)
							});
						}
					}
				}
				catch
				{
				}
			}
			List<qW0LJjROIYtEw9TdwE4x> list4 = (from g in list3
				where g.U <= ddaa14RqttpvkAjgPbTe_0.MinU + TrlioGF4xTn(400.0)
				orderby g.U descending
				select g).ToList();
			if (list4.Count > 0)
			{
				qW0LJjROIYtEw9TdwE4x qW0LJjROIYtEw9TdwE4x2 = list4.First();
				qW0LJjROIYtEw9TdwE4x2.IsLeft = true;
				list.Add(qW0LJjROIYtEw9TdwE4x2);
			}
			List<qW0LJjROIYtEw9TdwE4x> list5 = (from g in list3
				where g.U >= ddaa14RqttpvkAjgPbTe_0.MaxU - TrlioGF4xTn(400.0)
				orderby g.U
				select g).ToList();
			if (list5.Count > 0)
			{
				qW0LJjROIYtEw9TdwE4x qW0LJjROIYtEw9TdwE4x3 = list5.First();
				qW0LJjROIYtEw9TdwE4x3.IsLeft = false;
				list.Add(qW0LJjROIYtEw9TdwE4x3);
			}
		}
		catch
		{
		}
		return list;
	}

	private static double vvci40EmGv2(OBwbo3Rqatg8DlGA9lrn obwbo3Rqatg8DlGA9lrn_0, double double_0)
	{
		if (obwbo3Rqatg8DlGA9lrn_0 != null)
		{
			double num = obwbo3Rqatg8DlGA9lrn_0.Second.U - obwbo3Rqatg8DlGA9lrn_0.First.U;
			if (Math.Abs(num) >= 1E-09)
			{
				double val = (double_0 - obwbo3Rqatg8DlGA9lrn_0.First.U) / num;
				val = Math.Max(0.0, Math.Min(1.0, val));
				return obwbo3Rqatg8DlGA9lrn_0.First.V + (obwbo3Rqatg8DlGA9lrn_0.Second.V - obwbo3Rqatg8DlGA9lrn_0.First.V) * val;
			}
			return obwbo3Rqatg8DlGA9lrn_0.CenterV;
		}
		return double.MinValue;
	}

	private cC5kvLRO5E0ErtmCTFPJ yjUi42YQiAo(ViewSection viewSection_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, List<Rebar> list_5, StairSectionAnnotationSettings stairSectionAnnotationSettings_0)
	{
		cC5kvLRO5E0ErtmCTFPJ QAaR4yFfKZI = new cC5kvLRO5E0ErtmCTFPJ();
		qW0LJjROIYtEw9TdwE4x qW0LJjROIYtEw9TdwE4x3;
		cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ2;
		object obj2;
		if (ck8DUvRqXWkeC8KXBSki_0?.Bounds != null)
		{
			double minU = ck8DUvRqXWkeC8KXBSki_0.Bounds.MinU;
			double maxU = ck8DUvRqXWkeC8KXBSki_0.Bounds.MaxU;
			double IhfR460hB4e = (minU + maxU) * 0.5;
			double num = double.MinValue;
			double num2 = double.MinValue;
			if (list_5 != null && list_5.Count > 0)
			{
				List<double> list = new List<double>();
				List<double> list2 = new List<double>();
				foreach (Rebar item2 in list_5)
				{
					try
					{
						IList<Curve> centerlineCurves = item2.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
						if (centerlineCurves == null)
						{
							continue;
						}
						foreach (Curve item3 in centerlineCurves)
						{
							foreach (XYZ item4 in item3.Tessellate())
							{
								double num3 = AEbiobuMmm8(viewSection_0, item4);
								double item = BKRiov1cHxB(viewSection_0, item4);
								if (num3 >= minU + TrlioGF4xTn(400.0))
								{
									if (num3 > maxU - TrlioGF4xTn(400.0))
									{
										list2.Add(item);
									}
								}
								else
								{
									list.Add(item);
								}
							}
						}
					}
					catch
					{
					}
				}
				if (list.Count > 0)
				{
					num = list.Max();
				}
				if (list2.Count > 0)
				{
					num2 = list2.Max();
				}
			}
			List<OBwbo3Rqatg8DlGA9lrn> source = (from e in ck8DUvRqXWkeC8KXBSki_0.HorizontalEdges
				where e.LengthU >= TrlioGF4xTn(80.0)
				orderby e.CenterU
				select e).ToList();
			double s4KR4rmKnND = ((num <= double.MinValue) ? double.NaN : (num + TrlioGF4xTn(25.0)));
			List<OBwbo3Rqatg8DlGA9lrn> list3 = source.Where((OBwbo3Rqatg8DlGA9lrn e) => e.CenterU < IhfR460hB4e).ToList();
			double Y64R42bBUd1;
			if (double.IsNaN(s4KR4rmKnND) || list3.Count <= 0)
			{
				Y64R42bBUd1 = ((list3.Count <= 0) ? ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(minU + TrlioGF4xTn(200.0)) : list3.OrderByDescending((OBwbo3Rqatg8DlGA9lrn e) => e.CenterV).First().CenterV);
			}
			else
			{
				List<OBwbo3Rqatg8DlGA9lrn> list4 = (from e in list3
					where Math.Abs(e.CenterV - s4KR4rmKnND) < TrlioGF4xTn(50.0)
					orderby Math.Abs(e.CenterV - s4KR4rmKnND)
					select e).ToList();
				Y64R42bBUd1 = ((list4.Count <= 0) ? s4KR4rmKnND : list4.First().CenterV);
			}
			double bk5R4XHN44f = ((num2 <= double.MinValue) ? double.NaN : (num2 + TrlioGF4xTn(25.0)));
			List<OBwbo3Rqatg8DlGA9lrn> list5 = source.Where((OBwbo3Rqatg8DlGA9lrn e) => e.CenterU > IhfR460hB4e).ToList();
			double IchR4ft59uL;
			if (double.IsNaN(bk5R4XHN44f) || list5.Count <= 0)
			{
				IchR4ft59uL = ((list5.Count <= 0) ? ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(maxU - TrlioGF4xTn(200.0)) : list5.OrderByDescending((OBwbo3Rqatg8DlGA9lrn e) => e.CenterV).First().CenterV);
			}
			else
			{
				List<OBwbo3Rqatg8DlGA9lrn> list6 = (from e in list5
					where Math.Abs(e.CenterV - bk5R4XHN44f) < TrlioGF4xTn(50.0)
					orderby Math.Abs(e.CenterV - bk5R4XHN44f)
					select e).ToList();
				IchR4ft59uL = ((list6.Count <= 0) ? bk5R4XHN44f : list6.First().CenterV);
			}
			bool LElR40YZWu6 = Y64R42bBUd1 >= IchR4ft59uL;
			if (!LElR40YZWu6)
			{
				double num4 = Y64R42bBUd1;
				Y64R42bBUd1 = IchR4ft59uL;
				IchR4ft59uL = num4;
			}
			List<OBwbo3Rqatg8DlGA9lrn> list7 = (from e in source
				where (LElR40YZWu6 ? (e.CenterU < IhfR460hB4e) : (e.CenterU > IhfR460hB4e)) && e.CenterV < Y64R42bBUd1 - TrlioGF4xTn(50.0)
				orderby e.CenterV descending
				select e).ToList();
			double num5 = ((list7.Count <= 0) ? (Y64R42bBUd1 - TrlioGF4xTn(120.0)) : list7.First().CenterV);
			List<OBwbo3Rqatg8DlGA9lrn> list8 = (from e in source
				where ((!LElR40YZWu6) ? (e.CenterU < IhfR460hB4e) : (e.CenterU > IhfR460hB4e)) && e.CenterV < IchR4ft59uL
				orderby e.CenterV
				select e).ToList();
			double v_BotLandingBottom = ((list8.Count <= 0) ? (IchR4ft59uL - TrlioGF4xTn(120.0)) : list8.First().CenterV);
			QAaR4yFfKZI.V_TopLanding = Y64R42bBUd1;
			QAaR4yFfKZI.V_TopLandingBottom = num5;
			QAaR4yFfKZI.V_BotLanding = IchR4ft59uL;
			QAaR4yFfKZI.V_BotLandingBottom = v_BotLandingBottom;
			QAaR4yFfKZI.WaistThickness = Math.Max(TrlioGF4xTn(80.0), Y64R42bBUd1 - num5);
			QAaR4yFfKZI.U_TopOuter = minU;
			QAaR4yFfKZI.U_BotOuter = maxU;
			List<OBwbo3Rqatg8DlGA9lrn> list9 = (from edge in ck8DUvRqXWkeC8KXBSki_0.ConcreteEdges
				where !edge.IsHorizontal && !edge.IsVertical && edge.LengthU > TrlioGF4xTn(300.0)
				orderby edge.LengthU descending
				select edge).Take(2).ToList();
			double num6 = TrlioGF4xTn((stairSectionAnnotationSettings_0.LandingDepthMm <= 0.0) ? 1150.0 : stairSectionAnnotationSettings_0.LandingDepthMm);
			OBwbo3Rqatg8DlGA9lrn oMIR4I6jkDv = null;
			OBwbo3Rqatg8DlGA9lrn oBwbo3Rqatg8DlGA9lrn = null;
			if (list9.Count >= 2)
			{
				double num7 = list9.Max((OBwbo3Rqatg8DlGA9lrn edge) => Math.Min(edge.First.U, edge.Second.U));
				double num8 = list9.Min((OBwbo3Rqatg8DlGA9lrn edge) => Math.Max(edge.First.U, edge.Second.U));
				double t7PR4WknxkZ = ((num8 <= num7) ? IhfR460hB4e : ((num7 + num8) * 0.5));
				oMIR4I6jkDv = list9.OrderByDescending((OBwbo3Rqatg8DlGA9lrn edge) => vvci40EmGv2(edge, t7PR4WknxkZ)).First();
				oBwbo3Rqatg8DlGA9lrn = list9.First((OBwbo3Rqatg8DlGA9lrn edge) => edge != oMIR4I6jkDv);
			}
			QAaR4yFfKZI.U_TopSlopeStart = ((oMIR4I6jkDv == null) ? (minU + num6) : Math.Min(oMIR4I6jkDv.First.U, oMIR4I6jkDv.Second.U));
			QAaR4yFfKZI.U_BotSlopeEnd = ((oMIR4I6jkDv == null) ? (maxU - num6) : Math.Max(oMIR4I6jkDv.First.U, oMIR4I6jkDv.Second.U));
			QAaR4yFfKZI.U_TopSlopeStartBottom = ((oBwbo3Rqatg8DlGA9lrn == null) ? (QAaR4yFfKZI.U_TopSlopeStart + TrlioGF4xTn(50.0)) : Math.Min(oBwbo3Rqatg8DlGA9lrn.First.U, oBwbo3Rqatg8DlGA9lrn.Second.U));
			QAaR4yFfKZI.U_BotSlopeEndBottom = ((oBwbo3Rqatg8DlGA9lrn == null) ? (QAaR4yFfKZI.U_BotSlopeEnd - TrlioGF4xTn(50.0)) : Math.Max(oBwbo3Rqatg8DlGA9lrn.First.U, oBwbo3Rqatg8DlGA9lrn.Second.U));
			List<OBwbo3Rqatg8DlGA9lrn> list10 = (from e in ck8DUvRqXWkeC8KXBSki_0.HorizontalEdges
				where !(e.CenterU <= IhfR460hB4e) && e.CenterV > QAaR4yFfKZI.V_BotLanding && e.CenterV < QAaR4yFfKZI.V_TopLandingBottom
				orderby e.CenterV
				select e).ToList();
			QAaR4yFfKZI.V_StepTransition = ((list10.Count <= 0) ? (QAaR4yFfKZI.V_BotLanding + TrlioGF4xTn(291.0)) : list10.First().CenterV);
			double num9 = TrlioGF4xTn(100.0);
			if (QAaR4yFfKZI.U_BotSlopeEnd + num9 >= QAaR4yFfKZI.U_BotOuter - TrlioGF4xTn(200.0))
			{
				QAaR4yFfKZI.U_BotBeamInner = QAaR4yFfKZI.U_BotSlopeEnd;
			}
			else
			{
				QAaR4yFfKZI.U_BotBeamInner = QAaR4yFfKZI.U_BotSlopeEnd + num9;
			}
			List<qW0LJjROIYtEw9TdwE4x> source2 = Nn0i4X2aeMC(viewSection_0, ck8DUvRqXWkeC8KXBSki_0.Bounds);
			qW0LJjROIYtEw9TdwE4x qW0LJjROIYtEw9TdwE4x2 = source2.FirstOrDefault((qW0LJjROIYtEw9TdwE4x g) => g.IsLeft);
			qW0LJjROIYtEw9TdwE4x3 = source2.FirstOrDefault((qW0LJjROIYtEw9TdwE4x g) => !g.IsLeft);
			QAaR4yFfKZI.GridLeft = qW0LJjROIYtEw9TdwE4x2?.Grid;
			QAaR4yFfKZI.GridRight = qW0LJjROIYtEw9TdwE4x3?.Grid;
			QAaR4yFfKZI.U_GridLeft = qW0LJjROIYtEw9TdwE4x2?.U ?? (QAaR4yFfKZI.U_TopOuter - TrlioGF4xTn(220.0));
			QAaR4yFfKZI.U_GridRight = qW0LJjROIYtEw9TdwE4x3?.U ?? (QAaR4yFfKZI.U_BotOuter + TrlioGF4xTn(150.0));
			cC5kvLRO5E0ErtmCTFPJ2 = QAaR4yFfKZI;
			if (qW0LJjROIYtEw9TdwE4x2 != null)
			{
				obj2 = qW0LJjROIYtEw9TdwE4x2.Name;
				if (obj2 != null)
				{
					goto IL_0549;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "3";
			goto IL_0549;
		}
		return QAaR4yFfKZI;
		IL_0549:
		cC5kvLRO5E0ErtmCTFPJ2.NameGridLeft = (string)obj2;
		cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ3 = QAaR4yFfKZI;
		object obj3;
		if (qW0LJjROIYtEw9TdwE4x3 != null)
		{
			obj3 = qW0LJjROIYtEw9TdwE4x3.Name;
			if (obj3 != null)
			{
				goto IL_0568;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "2";
		goto IL_0568;
		IL_0568:
		cC5kvLRO5E0ErtmCTFPJ3.NameGridRight = (string)obj3;
		List<OBwbo3Rqatg8DlGA9lrn> list11 = ck8DUvRqXWkeC8KXBSki_0.HorizontalEdges.Where((OBwbo3Rqatg8DlGA9lrn e) => !(e.LengthU < TrlioGF4xTn(180.0)) && e.LengthU <= TrlioGF4xTn(400.0)).ToList();
		List<OBwbo3Rqatg8DlGA9lrn> list12 = ck8DUvRqXWkeC8KXBSki_0.VerticalEdges.Where((OBwbo3Rqatg8DlGA9lrn e) => !(Math.Abs(e.Second.V - e.First.V) < TrlioGF4xTn(100.0)) && Math.Abs(e.Second.V - e.First.V) <= TrlioGF4xTn(250.0)).ToList();
		double stepTreadMm;
		if (list11.Count > 0)
		{
			stepTreadMm = UnitUtils.ConvertFromInternalUnits(list11.Average((OBwbo3Rqatg8DlGA9lrn e) => e.LengthU), UnitTypeId.Millimeters);
		}
		else
		{
			stepTreadMm = ((stairSectionAnnotationSettings_0.TreadMm <= 0.0) ? 250.0 : stairSectionAnnotationSettings_0.TreadMm);
		}
		double stepRiserMm;
		if (list12.Count > 0)
		{
			stepRiserMm = UnitUtils.ConvertFromInternalUnits(list12.Average((OBwbo3Rqatg8DlGA9lrn e) => Math.Abs(e.Second.V - e.First.V)), UnitTypeId.Millimeters);
		}
		else
		{
			stepRiserMm = ((stairSectionAnnotationSettings_0.RiserMm <= 0.0) ? 174.0 : stairSectionAnnotationSettings_0.RiserMm);
		}
		QAaR4yFfKZI.StepTreadMm = stepTreadMm;
		QAaR4yFfKZI.StepRiserMm = stepRiserMm;
		QAaR4yFfKZI.MidFlightU = (QAaR4yFfKZI.U_TopSlopeStart + QAaR4yFfKZI.U_BotSlopeEnd) * 0.5;
		QAaR4yFfKZI.MidFlightV = ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(QAaR4yFfKZI.MidFlightU);
		return QAaR4yFfKZI;
	}

	public StairAnnotScene Kjki4fAI3PL(ViewSection viewSection_0, Element element_0, StairSectionAnnotationSettings stairSectionAnnotationSettings_0)
	{
		//IL_0b75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_0969: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		StairAnnotScene stairAnnotScene = new StairAnnotScene();
		if (viewSection_0 != null && element_0 != null)
		{
			try
			{
				List<Rebar> list = a8Ui4IpDf0N(viewSection_0, element_0.Id);
				ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki2 = BbJi48pCseF(viewSection_0, element_0, list);
				if (ck8DUvRqXWkeC8KXBSki2?.Bounds == null)
				{
					return stairAnnotScene;
				}
				DDaa14RqttpvkAjgPbTe dDaa14RqttpvkAjgPbTe = x7ci4K27nyG(viewSection_0);
				int int_ = Math.Max(1, viewSection_0.Scale);
				double num = fGwiow2DAQH(stairSectionAnnotationSettings_0.DimensionOffsetPaperMm, int_);
				cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ2 = yjUi42YQiAo(viewSection_0, ck8DUvRqXWkeC8KXBSki2, null, stairSectionAnnotationSettings_0);
				double topV = ck8DUvRqXWkeC8KXBSki2.Bounds.MaxV + num * 2.2;
				double botV = ck8DUvRqXWkeC8KXBSki2.Bounds.MinV - num * 1.5;
				stairAnnotScene.Grids.Add(new StairAnnotGrid
				{
					Name = cC5kvLRO5E0ErtmCTFPJ2.NameGridLeft,
					U = cC5kvLRO5E0ErtmCTFPJ2.U_GridLeft,
					TopV = topV,
					BotV = botV
				});
				stairAnnotScene.Grids.Add(new StairAnnotGrid
				{
					Name = cC5kvLRO5E0ErtmCTFPJ2.NameGridRight,
					U = cC5kvLRO5E0ErtmCTFPJ2.U_GridRight,
					TopV = topV,
					BotV = botV
				});
				foreach (OBwbo3Rqatg8DlGA9lrn edge in ck8DUvRqXWkeC8KXBSki2.Edges)
				{
					stairAnnotScene.Polygons.Add(new List<Point>
					{
						new Point(edge.First.U, edge.First.V),
						new Point(edge.Second.U, edge.Second.V)
					});
				}
				int num2 = 1;
				foreach (Rebar item in list)
				{
					try
					{
						IList<Curve> centerlineCurves = item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
						if (centerlineCurves == null)
						{
							continue;
						}
						List<Point> list2 = new List<Point>();
						foreach (Curve item2 in centerlineCurves)
						{
							foreach (XYZ item3 in item2.Tessellate())
							{
								list2.Add(new Point(AEbiobuMmm8(viewSection_0, item3), BKRiov1cHxB(viewSection_0, item3)));
							}
						}
						string text = I10ioPre47c(item);
						bool isTop = lxGioZ3c4ZC(text, out var bool_) & bool_;
						string text2 = ((Element)item).get_Parameter(BuiltInParameter.REBAR_NUMBER)?.AsString();
						if (string.IsNullOrWhiteSpace(text2))
						{
							text2 = item.LookupParameter("Schedule Mark")?.AsString();
						}
						if (string.IsNullOrWhiteSpace(text2))
						{
							text2 = num2++.ToString(CultureInfo.InvariantCulture);
						}
						double a = UnitUtils.ConvertFromInternalUnits(((Element)item).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble() ?? TrlioGF4xTn(10.0), UnitTypeId.Millimeters);
						string tagSpec = $"Ø{Math.Round(a):0}a200";
						stairAnnotScene.Rebars.Add(new StairAnnotRebarItem
						{
							Points = list2,
							IsTop = isTop,
							Role = text,
							TagNumber = text2,
							TagSpec = tagSpec
						});
					}
					catch
					{
					}
				}
				double lineCoordinate = ck8DUvRqXWkeC8KXBSki2.Bounds.MaxV + num * 0.65;
				double num3 = ck8DUvRqXWkeC8KXBSki2.Bounds.MaxV + num * 1.25;
				double num4 = ck8DUvRqXWkeC8KXBSki2.Bounds.MinV - num * 0.65;
				double lineCoordinate2 = ck8DUvRqXWkeC8KXBSki2.Bounds.MinU - num * 0.65;
				double num5 = ck8DUvRqXWkeC8KXBSki2.Bounds.MinU - num * 1.25;
				if (stairSectionAnnotationSettings_0.AddOverallDimensions)
				{
					List<double> coordinates = new List<double>
					{
						ck8DUvRqXWkeC8KXBSki2.Bounds.MinU,
						cC5kvLRO5E0ErtmCTFPJ2.U_TopSlopeStart,
						cC5kvLRO5E0ErtmCTFPJ2.U_BotSlopeEnd,
						ck8DUvRqXWkeC8KXBSki2.Bounds.MaxU
					}.OrderBy((double u) => u).Distinct().ToList();
					stairAnnotScene.Dimensions.Add(new StairAnnotDimension
					{
						IsHorizontal = true,
						Coordinates = coordinates,
						LineCoordinate = lineCoordinate,
						Label = "Phân đoạn trên"
					});
					stairAnnotScene.Dimensions.Add(new StairAnnotDimension
					{
						IsHorizontal = true,
						Coordinates = new List<double>
						{
							ck8DUvRqXWkeC8KXBSki2.Bounds.MinU,
							ck8DUvRqXWkeC8KXBSki2.Bounds.MaxU
						},
						LineCoordinate = num3,
						Label = "Tổng phía trên"
					});
					List<double> coordinates2 = new List<double>
					{
						ck8DUvRqXWkeC8KXBSki2.Bounds.MinU,
						cC5kvLRO5E0ErtmCTFPJ2.U_TopSlopeStartBottom,
						cC5kvLRO5E0ErtmCTFPJ2.U_BotSlopeEndBottom,
						ck8DUvRqXWkeC8KXBSki2.Bounds.MaxU
					}.OrderBy((double u) => u).Distinct().ToList();
					stairAnnotScene.Dimensions.Add(new StairAnnotDimension
					{
						IsHorizontal = true,
						Coordinates = coordinates2,
						LineCoordinate = num4,
						Label = "Phân đoạn dưới"
					});
					List<double> coordinates3 = new List<double>
					{
						ck8DUvRqXWkeC8KXBSki2.Bounds.MinV,
						cC5kvLRO5E0ErtmCTFPJ2.V_BotLanding,
						cC5kvLRO5E0ErtmCTFPJ2.V_TopLandingBottom,
						ck8DUvRqXWkeC8KXBSki2.Bounds.MaxV
					}.OrderBy((double v) => v).Distinct().ToList();
					stairAnnotScene.Dimensions.Add(new StairAnnotDimension
					{
						IsHorizontal = false,
						Coordinates = coordinates3,
						LineCoordinate = lineCoordinate2,
						Label = "Phân đoạn đứng"
					});
					List<double> coordinates4 = new List<double>
					{
						ck8DUvRqXWkeC8KXBSki2.Bounds.MinV,
						ck8DUvRqXWkeC8KXBSki2.Bounds.MaxV
					};
					stairAnnotScene.Dimensions.Add(new StairAnnotDimension
					{
						IsHorizontal = false,
						Coordinates = coordinates4,
						LineCoordinate = num5,
						Label = "Tổng cao"
					});
				}
				if (stairSectionAnnotationSettings_0.AddStepDimensions)
				{
					double num6 = TrlioGF4xTn(cC5kvLRO5E0ErtmCTFPJ2.StepTreadMm);
					double num7 = TrlioGF4xTn(cC5kvLRO5E0ErtmCTFPJ2.StepRiserMm);
					double midFlightU = cC5kvLRO5E0ErtmCTFPJ2.MidFlightU;
					double midFlightV = cC5kvLRO5E0ErtmCTFPJ2.MidFlightV;
					stairAnnotScene.Dimensions.Add(new StairAnnotDimension
					{
						IsHorizontal = true,
						Coordinates = new List<double>
						{
							midFlightU - num6 * 0.5,
							midFlightU + num6 * 0.5
						},
						LineCoordinate = midFlightV + fGwiow2DAQH(6.0, int_),
						Label = $"{cC5kvLRO5E0ErtmCTFPJ2.StepTreadMm:0}",
						IsStepOrWaist = true
					});
					stairAnnotScene.Dimensions.Add(new StairAnnotDimension
					{
						IsHorizontal = false,
						Coordinates = new List<double>
						{
							midFlightV - num7 * 0.5,
							midFlightV + num7 * 0.5
						},
						LineCoordinate = midFlightU + num6 * 0.5 + fGwiow2DAQH(4.0, int_),
						Label = $"{cC5kvLRO5E0ErtmCTFPJ2.StepRiserMm:0}",
						IsStepOrWaist = true
					});
				}
				if (stairSectionAnnotationSettings_0.AddSpotElevations)
				{
					double leaderU = cC5kvLRO5E0ErtmCTFPJ2.U_TopOuter - num * 1.8;
					stairAnnotScene.SpotElevations.Add(new StairAnnotSpotElevation
					{
						Point = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_TopOuter, cC5kvLRO5E0ErtmCTFPJ2.V_TopLanding),
						LeaderU = leaderU,
						Text = string.Format(CultureInfo.InvariantCulture, "{0:+0.000;-0.000;+0.000}", UnitUtils.ConvertFromInternalUnits(cC5kvLRO5E0ErtmCTFPJ2.V_TopLanding, UnitTypeId.Meters)),
						Side = -1.0
					});
					stairAnnotScene.SpotElevations.Add(new StairAnnotSpotElevation
					{
						Point = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_BotOuter, cC5kvLRO5E0ErtmCTFPJ2.V_BotLanding),
						LeaderU = leaderU,
						Text = string.Format(CultureInfo.InvariantCulture, "{0:+0.000;-0.000;+0.000}", UnitUtils.ConvertFromInternalUnits(cC5kvLRO5E0ErtmCTFPJ2.V_BotLanding, UnitTypeId.Meters)),
						Side = -1.0
					});
				}
				if (stairSectionAnnotationSettings_0.AddRebarTags && stairAnnotScene.Rebars.Count > 0)
				{
					double num8 = fGwiow2DAQH(10.0, int_);
					double num9 = Math.Max(TrlioGF4xTn(300.0), cC5kvLRO5E0ErtmCTFPJ2.U_TopSlopeStart - cC5kvLRO5E0ErtmCTFPJ2.U_TopOuter);
					stairAnnotScene.Tags.Add(new StairAnnotTag
					{
						Target = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_TopOuter + num9 * 0.4, cC5kvLRO5E0ErtmCTFPJ2.V_TopLanding - TrlioGF4xTn(30.0)),
						Elbow = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_TopOuter + num9 * 0.4, cC5kvLRO5E0ErtmCTFPJ2.V_TopLanding + num * 0.4),
						Head = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_TopOuter + num9 * 0.4 + num8, cC5kvLRO5E0ErtmCTFPJ2.V_TopLanding + num * 0.4),
						TagNumber = "9",
						TagSpec = "Ø10a200"
					});
					stairAnnotScene.Tags.Add(new StairAnnotTag
					{
						Target = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_TopOuter + num9 * 0.7, cC5kvLRO5E0ErtmCTFPJ2.V_TopLanding - TrlioGF4xTn(30.0)),
						Elbow = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_TopOuter + num9 * 0.7, cC5kvLRO5E0ErtmCTFPJ2.V_TopLanding + num * 0.6),
						Head = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_TopOuter + num9 * 0.7 + num8, cC5kvLRO5E0ErtmCTFPJ2.V_TopLanding + num * 0.6),
						TagNumber = "6",
						TagSpec = "Ø10a200"
					});
					stairAnnotScene.Tags.Add(new StairAnnotTag
					{
						Target = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_TopOuter + num9 * 0.3, cC5kvLRO5E0ErtmCTFPJ2.V_TopLandingBottom + TrlioGF4xTn(30.0)),
						Elbow = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_TopOuter + num9 * 0.3, cC5kvLRO5E0ErtmCTFPJ2.V_TopLandingBottom - num * 0.3),
						Head = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_TopOuter + num9 * 0.3 - num8, cC5kvLRO5E0ErtmCTFPJ2.V_TopLandingBottom - num * 0.3),
						TagNumber = "11",
						TagSpec = "Ø10a200"
					});
					double midFlightU2 = cC5kvLRO5E0ErtmCTFPJ2.MidFlightU;
					double midFlightV2 = cC5kvLRO5E0ErtmCTFPJ2.MidFlightV;
					stairAnnotScene.Tags.Add(new StairAnnotTag
					{
						Target = new Point(midFlightU2 + TrlioGF4xTn(150.0), midFlightV2),
						Elbow = new Point(midFlightU2 + TrlioGF4xTn(300.0), midFlightV2 + num * 0.3),
						Head = new Point(midFlightU2 + TrlioGF4xTn(300.0) + num8, midFlightV2 + num * 0.3),
						TagNumber = "6",
						TagSpec = "Ø10a200"
					});
					stairAnnotScene.Tags.Add(new StairAnnotTag
					{
						Target = new Point(midFlightU2 + TrlioGF4xTn(200.0), midFlightV2 - cC5kvLRO5E0ErtmCTFPJ2.WaistThickness),
						Elbow = new Point(midFlightU2 + TrlioGF4xTn(350.0), midFlightV2 - cC5kvLRO5E0ErtmCTFPJ2.WaistThickness - num * 0.2),
						Head = new Point(midFlightU2 + TrlioGF4xTn(350.0) + num8, midFlightV2 - cC5kvLRO5E0ErtmCTFPJ2.WaistThickness - num * 0.2),
						TagNumber = "8",
						TagSpec = "Ø10a200"
					});
					stairAnnotScene.Tags.Add(new StairAnnotTag
					{
						Target = new Point(midFlightU2 - TrlioGF4xTn(100.0), midFlightV2 - cC5kvLRO5E0ErtmCTFPJ2.WaistThickness * 0.5),
						Elbow = new Point(midFlightU2 - TrlioGF4xTn(300.0), midFlightV2 - cC5kvLRO5E0ErtmCTFPJ2.WaistThickness * 0.5 - num * 0.3),
						Head = new Point(midFlightU2 - TrlioGF4xTn(300.0) - num8, midFlightV2 - cC5kvLRO5E0ErtmCTFPJ2.WaistThickness * 0.5 - num * 0.3),
						TagNumber = "4",
						TagSpec = "Ø8a200"
					});
					double num10 = Math.Max(TrlioGF4xTn(300.0), cC5kvLRO5E0ErtmCTFPJ2.U_BotOuter - cC5kvLRO5E0ErtmCTFPJ2.U_BotSlopeEnd);
					stairAnnotScene.Tags.Add(new StairAnnotTag
					{
						Target = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_BotOuter - num10 * 0.4, cC5kvLRO5E0ErtmCTFPJ2.V_BotLanding - TrlioGF4xTn(30.0)),
						Elbow = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_BotOuter + num * 0.2, cC5kvLRO5E0ErtmCTFPJ2.V_BotLanding + num * 0.1),
						Head = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_BotOuter + num * 0.2 + num8, cC5kvLRO5E0ErtmCTFPJ2.V_BotLanding + num * 0.1),
						TagNumber = "5",
						TagSpec = "Ø10a200"
					});
					stairAnnotScene.Tags.Add(new StairAnnotTag
					{
						Target = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_BotOuter - num10 * 0.4, cC5kvLRO5E0ErtmCTFPJ2.V_BotLandingBottom + TrlioGF4xTn(30.0)),
						Elbow = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_BotOuter + num * 0.2, cC5kvLRO5E0ErtmCTFPJ2.V_BotLandingBottom - num * 0.1),
						Head = new Point(cC5kvLRO5E0ErtmCTFPJ2.U_BotOuter + num * 0.2 + num8, cC5kvLRO5E0ErtmCTFPJ2.V_BotLandingBottom - num * 0.1),
						TagNumber = "7",
						TagSpec = "Ø10a200"
					});
				}
				stairAnnotScene.Bounds = new Rect(num5 - num * 0.5, num4 - num * 0.5, ck8DUvRqXWkeC8KXBSki2.Bounds.MaxU - num5 + num, num3 - num4 + num);
				if (dDaa14RqttpvkAjgPbTe != null)
				{
					stairAnnotScene.CropBounds = new Rect(dDaa14RqttpvkAjgPbTe.MinU, dDaa14RqttpvkAjgPbTe.MinV, dDaa14RqttpvkAjgPbTe.Width, dDaa14RqttpvkAjgPbTe.Height);
				}
			}
			catch (Exception ex)
			{
				Log("GetPreviewData error: " + ex.Message);
			}
			return stairAnnotScene;
		}
		return stairAnnotScene;
	}

	private List<Rebar> a8Ui4IpDf0N(View view_0, ElementId elementId_0)
	{
		long WyZRKH7vIUp = elementId_0?.bqynAg4Pog4() ?? ElementId.InvalidElementId.bqynAg4Pog4();
		List<Rebar> list = (from Rebar item in new FilteredElementCollector(qV2ikvCc1yK, view_0.Id).OfClass(typeof(Rebar))
			where item.GetHostId().bqynAg4Pog4() == WyZRKH7vIUp
			orderby item.Id.bqynAg4Pog4()
			select item).ToList();
		List<Rebar> list2 = list.Where(XwYioTghGdd).ToList();
		if (list2.Count > 0)
		{
			return list2;
		}
		return list;
	}

	private void RV9i4yQMDGX(View view_0, IEnumerable<Rebar> ienumerable_0, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0, ElementId elementId_0)
	{
		HashSet<long> IK9RKNXvSXu = new HashSet<long>(ienumerable_0.Select((Func<Rebar, long>)((Rebar rebar) => rebar.Id.bqynAg4Pog4())));
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (IndependentTag item in new FilteredElementCollector(qV2ikvCc1yK, view_0.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>())
		{
			try
			{
				IList<Reference> taggedReferences = item.GetTaggedReferences();
				if (taggedReferences != null && taggedReferences.Any((Reference reference) => IK9RKNXvSXu.Contains(reference.ElementId.bqynAg4Pog4())))
				{
					hashSet.Add(item.Id);
				}
			}
			catch
			{
			}
		}
		foreach (TextNote item2 in new FilteredElementCollector(qV2ikvCc1yK, view_0.Id).OfClass(typeof(TextNote)).Cast<TextNote>())
		{
			if ((item2.Text ?? string.Empty).StartsWith("CẦU THANG BTCT |", StringComparison.OrdinalIgnoreCase))
			{
				hashSet.Add(item2.Id);
			}
		}
		foreach (Dimension item3 in new FilteredElementCollector(qV2ikvCc1yK, view_0.Id).OfClass(typeof(Dimension)).Cast<Dimension>())
		{
			try
			{
				ReferenceArray references = item3.References;
				if (references == null || !references.Cast<Reference>().Any((Reference reference) => reference?.ElementId?.bqynAg4Pog4() == elementId_0.bqynAg4Pog4()))
				{
					if (references != null && references.Size >= 2 && references.Cast<Reference>().All((Reference reference) => reference != null && qV2ikvCc1yK.GetElement(reference.ElementId) is Grid) && atAi4SFHFmC(view_0, ((Element)item3).get_BoundingBox(view_0), ddaa14RqttpvkAjgPbTe_0, TrlioGF4xTn(1200.0)))
					{
						hashSet.Add(item3.Id);
					}
				}
				else
				{
					hashSet.Add(item3.Id);
				}
			}
			catch
			{
			}
		}
		foreach (SpotDimension item4 in new FilteredElementCollector(qV2ikvCc1yK, view_0.Id).OfClass(typeof(SpotDimension)).Cast<SpotDimension>())
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ_ = ((Element)item4).get_BoundingBox(view_0);
				if (atAi4SFHFmC(view_0, boundingBoxXYZ_, ddaa14RqttpvkAjgPbTe_0, TrlioGF4xTn(1200.0)))
				{
					hashSet.Add(item4.Id);
				}
			}
			catch
			{
			}
		}
		foreach (DetailCurve item5 in new FilteredElementCollector(qV2ikvCc1yK, view_0.Id).OfClass(typeof(CurveElement)).OfType<DetailCurve>())
		{
			try
			{
				if (!(item5.GeometryCurve as Line == null))
				{
					BoundingBoxXYZ boundingBoxXYZ_2 = ((Element)item5).get_BoundingBox(view_0);
					if (atAi4SFHFmC(view_0, boundingBoxXYZ_2, ddaa14RqttpvkAjgPbTe_0, TrlioGF4xTn(1200.0)) && item5.LineStyle != null && item5.LineStyle.Name.Equals("<Invisible lines>", StringComparison.OrdinalIgnoreCase))
					{
						hashSet.Add(item5.Id);
					}
				}
			}
			catch
			{
			}
		}
		foreach (ElementId item6 in hashSet)
		{
			try
			{
				qV2ikvCc1yK.Delete(item6);
			}
			catch
			{
			}
		}
		Log("CLEAN deleted=" + hashSet.Count);
	}

	private static bool atAi4SFHFmC(View view_0, BoundingBoxXYZ boundingBoxXYZ_0, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0, double double_0)
	{
		if (boundingBoxXYZ_0 == null || ddaa14RqttpvkAjgPbTe_0 == null)
		{
			return false;
		}
		DDaa14RqttpvkAjgPbTe dDaa14RqttpvkAjgPbTe = new DDaa14RqttpvkAjgPbTe();
		FH4i4Eayg4J(view_0, boundingBoxXYZ_0, dDaa14RqttpvkAjgPbTe);
		if (!dDaa14RqttpvkAjgPbTe.HasValue || dDaa14RqttpvkAjgPbTe.MaxU < ddaa14RqttpvkAjgPbTe_0.MinU - double_0 || !(dDaa14RqttpvkAjgPbTe.MinU <= ddaa14RqttpvkAjgPbTe_0.MaxU + double_0) || !(dDaa14RqttpvkAjgPbTe.MaxV >= ddaa14RqttpvkAjgPbTe_0.MinV - double_0))
		{
			return false;
		}
		return dDaa14RqttpvkAjgPbTe.MinV <= ddaa14RqttpvkAjgPbTe_0.MaxV + double_0;
	}

	private static bool RTCi4WZm29H(Element element_0)
	{
		if (element_0 != null)
		{
			if (string.Equals(element_0.Name, "<Invisible lines>", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return string.Equals(element_0.Name, "Invisible lines", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private ck8DUvRqXWkeC8KXBSki BbJi48pCseF(ViewSection viewSection_0, Element element_0, List<Rebar> list_5)
	{
		ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki2 = new ck8DUvRqXWkeC8KXBSki();
		try
		{
			double num = double.MaxValue;
			double num2 = double.MinValue;
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			if (list_5 != null && list_5.Count > 0)
			{
				foreach (Rebar item in list_5)
				{
					try
					{
						IList<Curve> centerlineCurves = item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
						if (centerlineCurves == null)
						{
							continue;
						}
						foreach (Curve item2 in centerlineCurves)
						{
							foreach (XYZ item3 in item2.Tessellate())
							{
								double num5 = AEbiobuMmm8(viewSection_0, item3);
								double num6 = BKRiov1cHxB(viewSection_0, item3);
								if (!(num5 >= num))
								{
									num = num5;
								}
								if (!(num5 <= num2))
								{
									num2 = num5;
								}
								if (!(num6 >= num3))
								{
									num3 = num6;
								}
								if (num6 > num4)
								{
									num4 = num6;
								}
							}
						}
					}
					catch
					{
					}
				}
			}
			bool num7 = !(num > num2) && num3 <= num4;
			double num8 = TrlioGF4xTn(500.0);
			double num9 = ((!num7) ? double.MinValue : (num - num8));
			double num10 = ((!num7) ? double.MaxValue : (num2 + num8));
			double num11 = ((!num7) ? double.MinValue : (num3 - TrlioGF4xTn(300.0)));
			double num12 = ((!num7) ? double.MaxValue : (num4 + TrlioGF4xTn(120.0)));
			Options options = new Options
			{
				View = viewSection_0,
				ComputeReferences = true,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			List<W7iIjhRqUBIjWU6YZRL3> list = new List<W7iIjhRqUBIjWU6YZRL3>();
			List<udrwWZRqeITpN3Ew8bVj> list2 = new List<udrwWZRqeITpN3Ew8bVj>();
			if (geometryElement != null)
			{
				bYGi4upied0(geometryElement, Transform.Identity, ElementId.InvalidElementId, list, list2);
			}
			if (list.Count == 0 && list2.Count == 0)
			{
				Options options2 = new Options
				{
					ComputeReferences = true,
					IncludeNonVisibleObjects = false,
					DetailLevel = ViewDetailLevel.Fine
				};
				GeometryElement geometryElement2 = element_0.get_Geometry(options2);
				if (geometryElement2 != null)
				{
					bYGi4upied0(geometryElement2, Transform.Identity, ElementId.InvalidElementId, list, list2);
				}
			}
			if (list.Count <= 0)
			{
				foreach (udrwWZRqeITpN3Ew8bVj item4 in list2)
				{
					Mesh mesh = item4.Mesh;
					for (int i = 0; i < mesh.Vertices.Count; i++)
					{
						XYZ xyz_ = item4.Transform.OfPoint(mesh.Vertices[i]);
						double num13 = AEbiobuMmm8(viewSection_0, xyz_);
						double num14 = BKRiov1cHxB(viewSection_0, xyz_);
						if (!(num13 < num9) && num13 <= num10 && num14 >= num11 && num14 <= num12)
						{
							ck8DUvRqXWkeC8KXBSki2.c4MRq0XYoFQ(viewSection_0, xyz_);
						}
					}
				}
			}
			else
			{
				ElementId MYbRKI3gMaX = p1Ni47N3f86(element_0);
				List<W7iIjhRqUBIjWU6YZRL3> xSlRKyUVuXU = list.Where((W7iIjhRqUBIjWU6YZRL3 item) => PZUi4Obfn66(item, MYbRKI3gMaX)).ToList();
				string text = string.Join(",", from name in (from name in list.Select(vkui4gokVj9)
						where !string.IsNullOrWhiteSpace(name)
						select name).Distinct(StringComparer.OrdinalIgnoreCase)
					orderby name
					select name);
				Log("PROFILE subcat concrete=" + xSlRKyUVuXU.Count + " total=" + list.Count + " material=" + (MYbRKI3gMaX?.bqynAg4Pog4() ?? (-1)) + " styles=[" + text + "]");
				foreach (W7iIjhRqUBIjWU6YZRL3 item5 in xSlRKyUVuXU)
				{
					adIi45DiOeL(viewSection_0, item5.Solid, item5.Transform, num9, num10, num11, num12, ck8DUvRqXWkeC8KXBSki2, bool_0: false);
				}
				foreach (W7iIjhRqUBIjWU6YZRL3 item6 in list.Where((W7iIjhRqUBIjWU6YZRL3 solid) => !xSlRKyUVuXU.Contains(solid)))
				{
					bool flag = ba7i4qAjLOn(item6);
					adIi45DiOeL(viewSection_0, item6.Solid, item6.Transform, num9, num10, (!flag) ? num11 : (num11 - TrlioGF4xTn(600.0)), num12 + TrlioGF4xTn(600.0), ck8DUvRqXWkeC8KXBSki2, bool_0: true, flag);
				}
				Log("PROFILE refs edges=" + ck8DUvRqXWkeC8KXBSki2.ConcreteEdges.Count() + " points=" + Enumerable.Count(ck8DUvRqXWkeC8KXBSki2.PointReferences, (Pr1w1MRq7RDcLucCKXMR item) => !item.IsStep));
			}
		}
		catch (Exception ex)
		{
			Log("PROFILE geometry error: " + ex.Message);
		}
		if (!ck8DUvRqXWkeC8KXBSki2.Bounds.HasValue)
		{
			FH4i4Eayg4J(viewSection_0, element_0.get_BoundingBox((View)viewSection_0), ck8DUvRqXWkeC8KXBSki2.Bounds);
		}
		if (ck8DUvRqXWkeC8KXBSki2.Bounds.HasValue)
		{
			return ck8DUvRqXWkeC8KXBSki2;
		}
		return null;
	}

	private static void adIi45DiOeL(View view_0, Solid solid_0, Transform transform_0, double double_0, double double_1, double double_2, double double_3, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, bool bool_0, bool bool_1 = false)
	{
		if (solid_0?.Edges == null)
		{
			return;
		}
		XYZ origin = view_0.Origin;
		XYZ viewDirection = view_0.ViewDirection;
		double num = TrlioGF4xTn(50.0);
		foreach (Edge edge in solid_0.Edges)
		{
			IList<XYZ> list;
			try
			{
				list = edge.Tessellate();
			}
			catch
			{
				continue;
			}
			if (list == null || list.Count < 2)
			{
				continue;
			}
			XYZ xYZ = transform_0.OfPoint(list.First());
			XYZ xYZ2 = transform_0.OfPoint(list.Last());
			double num2 = (xYZ - origin).DotProduct(viewDirection);
			double num3 = (xYZ2 - origin).DotProduct(viewDirection);
			double num4 = AEbiobuMmm8(view_0, xYZ);
			double num5 = BKRiov1cHxB(view_0, xYZ);
			double num6 = AEbiobuMmm8(view_0, xYZ2);
			double num7 = BKRiov1cHxB(view_0, xYZ2);
			if (!((!(Math.Abs(num4 - num6) > TrlioGF4xTn(3.0)) && Math.Abs(num5 - num7) <= TrlioGF4xTn(3.0) && Math.Abs(num2 - num3) > TrlioGF4xTn(50.0)) & (!(Math.Abs(num2) > num) || Math.Abs(num3) <= num || num2 * num3 <= 0.0)) || num4 < double_0 || !(num4 <= double_1) || !(num5 >= double_2) || !(num5 <= double_3))
			{
				for (int i = 0; i < list.Count - 1; i++)
				{
					XYZ xYZ3 = transform_0.OfPoint(list[i]);
					XYZ xYZ4 = transform_0.OfPoint(list[i + 1]);
					double num8 = Math.Abs((xYZ3 - origin).DotProduct(viewDirection));
					double num9 = Math.Abs((xYZ4 - origin).DotProduct(viewDirection));
					if (num8 <= num && !(num9 > num))
					{
						double num10 = AEbiobuMmm8(view_0, xYZ3);
						double num11 = BKRiov1cHxB(view_0, xYZ3);
						double num12 = AEbiobuMmm8(view_0, xYZ4);
						double num13 = BKRiov1cHxB(view_0, xYZ4);
						if ((!(num10 < double_0) && num10 <= double_1 && num11 >= double_2 && num11 <= double_3) & (!(num12 < double_0) && num12 <= double_1 && num13 >= double_2 && num13 <= double_3))
						{
							ck8DUvRqXWkeC8KXBSki_0.o8eRq2FEdfe(view_0, xYZ3, xYZ4, edge.Reference, bool_0, bool_1);
						}
					}
				}
			}
			else
			{
				ck8DUvRqXWkeC8KXBSki_0.N7dRqfKsxoa(view_0, xYZ, edge.Reference, bool_0);
				if (bool_1)
				{
					ck8DUvRqXWkeC8KXBSki_0.BeamBounds.Add(num4, num5);
				}
			}
		}
	}

	private void bYGi4upied0(GeometryElement geometryElement_0, Transform transform_0, ElementId elementId_0, List<W7iIjhRqUBIjWU6YZRL3> list_5, List<udrwWZRqeITpN3Ew8bVj> list_6)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			ElementId graphicsStyleId = item.GraphicsStyleId;
			ElementId elementId = ((graphicsStyleId != null && graphicsStyleId != ElementId.InvalidElementId) ? graphicsStyleId : elementId_0);
			if (!(item is GeometryInstance geometryInstance))
			{
				if (!(item is Solid { Volume: >1E-06, Faces: not null } solid) || solid.Faces.Size <= 0)
				{
					if (item is Mesh mesh && mesh.Vertices.Count > 0)
					{
						list_6.Add(new udrwWZRqeITpN3Ew8bVj
						{
							Mesh = mesh,
							Transform = transform_0
						});
					}
				}
				else
				{
					list_5.Add(new W7iIjhRqUBIjWU6YZRL3
					{
						Solid = solid,
						Transform = transform_0,
						InheritedGraphicsStyleId = elementId
					});
				}
			}
			else
			{
				GeometryElement geometryElement = null;
				try
				{
					geometryElement = geometryInstance.GetSymbolGeometry();
				}
				catch
				{
				}
				if (geometryElement != null)
				{
					Transform transform_1 = transform_0.Multiply(geometryInstance.Transform);
					bYGi4upied0(geometryElement, transform_1, elementId, list_5, list_6);
				}
			}
		}
	}

	private bool e6Ni41NnggQ(Solid solid_0)
	{
		if (solid_0 == null)
		{
			return false;
		}
		if (solid_0.GraphicsStyleId != null && solid_0.GraphicsStyleId != ElementId.InvalidElementId)
		{
			GraphicsStyle graphicsStyle = qV2ikvCc1yK.GetElement(solid_0.GraphicsStyleId) as GraphicsStyle;
			if (graphicsStyle?.GraphicsStyleCategory != null)
			{
				string name = graphicsStyle.GraphicsStyleCategory.Name;
				if (name.IndexOf("StepTopping", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Mortar", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("TreadFinish", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("RiserFinish", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("HoanThien", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("BacXay", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("VuaLot", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("GachLat", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("GachOp", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Riser", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Tread", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private ElementId p1Ni47N3f86(Element element_0)
	{
		Parameter parameter = element_0?.LookupParameter("HT_Material_ConcreteSlab");
		if (parameter == null && element_0 is FamilyInstance { Symbol: var symbol })
		{
			parameter = symbol?.LookupParameter("HT_Material_ConcreteSlab");
		}
		if (parameter != null && parameter.StorageType == StorageType.ElementId)
		{
			return parameter.AsElementId() ?? ElementId.InvalidElementId;
		}
		return ElementId.InvalidElementId;
	}

	private bool PZUi4Obfn66(W7iIjhRqUBIjWU6YZRL3 w7iIjhRqUBIjWU6YZRL3_0, ElementId elementId_0)
	{
		Solid solid = w7iIjhRqUBIjWU6YZRL3_0?.Solid;
		if (!(solid == null))
		{
			if (!e6Ni41NnggQ(solid))
			{
				ElementId[] array = new ElementId[2] { solid.GraphicsStyleId, w7iIjhRqUBIjWU6YZRL3_0.InheritedGraphicsStyleId };
				foreach (ElementId elementId in array)
				{
					if (!(elementId == null) && !(elementId == ElementId.InvalidElementId))
					{
						GraphicsStyle graphicsStyle = qV2ikvCc1yK.GetElement(elementId) as GraphicsStyle;
						if (graphicsStyle?.GraphicsStyleCategory != null && string.Equals(graphicsStyle.GraphicsStyleCategory.Name, "HT_Stair_ConcreteSlab", StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
					}
				}
				long num = elementId_0?.bqynAg4Pog4() ?? ElementId.InvalidElementId.bqynAg4Pog4();
				if (num != ElementId.InvalidElementId.bqynAg4Pog4())
				{
					foreach (Face face in solid.Faces)
					{
						if (face?.MaterialElementId?.bqynAg4Pog4() == num)
						{
							return true;
						}
					}
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private bool ba7i4qAjLOn(W7iIjhRqUBIjWU6YZRL3 w7iIjhRqUBIjWU6YZRL3_0)
	{
		string text = vkui4gokVj9(w7iIjhRqUBIjWU6YZRL3_0);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text.IndexOf("LandingBeam", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	private string vkui4gokVj9(W7iIjhRqUBIjWU6YZRL3 w7iIjhRqUBIjWU6YZRL3_0)
	{
		if (w7iIjhRqUBIjWU6YZRL3_0?.Solid == null)
		{
			return string.Empty;
		}
		ElementId[] array = new ElementId[2]
		{
			w7iIjhRqUBIjWU6YZRL3_0.Solid.GraphicsStyleId,
			w7iIjhRqUBIjWU6YZRL3_0.InheritedGraphicsStyleId
		};
		int num = 0;
		string text;
		while (true)
		{
			if (num >= array.Length)
			{
				return string.Empty;
			}
			ElementId elementId = array[num];
			if (!(elementId == null) && !(elementId == ElementId.InvalidElementId))
			{
				text = (qV2ikvCc1yK.GetElement(elementId) as GraphicsStyle)?.GraphicsStyleCategory?.Name;
				if (!string.IsNullOrWhiteSpace(text))
				{
					break;
				}
			}
			num++;
		}
		return text;
	}

	private static void jKGi4amihHE(View view_0, Solid solid_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0)
	{
		if (solid_0?.Edges == null)
		{
			return;
		}
		foreach (Edge edge in solid_0.Edges)
		{
			IList<XYZ> list;
			try
			{
				list = edge.Tessellate();
			}
			catch
			{
				continue;
			}
			if (list != null && list.Count >= 2)
			{
				for (int i = 0; i < list.Count - 1; i++)
				{
					ck8DUvRqXWkeC8KXBSki_0.o8eRq2FEdfe(view_0, list[i], list[i + 1], edge.Reference);
				}
			}
		}
	}

	private static DDaa14RqttpvkAjgPbTe x7ci4K27nyG(View view_0)
	{
		if (view_0 == null || !view_0.CropBoxActive)
		{
			return null;
		}
		DDaa14RqttpvkAjgPbTe dDaa14RqttpvkAjgPbTe = new DDaa14RqttpvkAjgPbTe();
		try
		{
			FH4i4Eayg4J(view_0, view_0.CropBox, dDaa14RqttpvkAjgPbTe);
		}
		catch
		{
		}
		if (dDaa14RqttpvkAjgPbTe.HasValue)
		{
			return dDaa14RqttpvkAjgPbTe;
		}
		return null;
	}

	private static void FH4i4Eayg4J(View view_0, BoundingBoxXYZ boundingBoxXYZ_0, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0)
	{
		if (boundingBoxXYZ_0 == null || ddaa14RqttpvkAjgPbTe_0 == null)
		{
			return;
		}
		Transform transform = boundingBoxXYZ_0.Transform ?? Transform.Identity;
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				for (int k = 0; k < 2; k++)
				{
					XYZ point = new XYZ((i != 0) ? boundingBoxXYZ_0.Max.X : boundingBoxXYZ_0.Min.X, (j == 0) ? boundingBoxXYZ_0.Min.Y : boundingBoxXYZ_0.Max.Y, (k == 0) ? boundingBoxXYZ_0.Min.Z : boundingBoxXYZ_0.Max.Z);
					XYZ xyz_ = transform.OfPoint(point);
					ddaa14RqttpvkAjgPbTe_0.Add(AEbiobuMmm8(view_0, xyz_), BKRiov1cHxB(view_0, xyz_));
				}
			}
		}
	}

	private Reference Sv6i44IXJHb(View view_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, double double_0, HashSet<string> hashSet_0, DimensionReferenceSide dimensionReferenceSide_0)
	{
		double zF0RK76m8qD = ((dimensionReferenceSide_0 != DimensionReferenceSide.Bottom) ? ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(double_0) : ck8DUvRqXWkeC8KXBSki_0.sSFRqy4tWdx(double_0));
		foreach (Pr1w1MRq7RDcLucCKXMR item3 in (from pr1w1MRq7RDcLucCKXMR in ck8DUvRqXWkeC8KXBSki_0.PointReferences
			where !pr1w1MRq7RDcLucCKXMR.IsStep && pr1w1MRq7RDcLucCKXMR.Reference != null && Math.Abs(pr1w1MRq7RDcLucCKXMR.Point.U - double_0) <= TrlioGF4xTn(100.0)
			orderby Math.Abs(pr1w1MRq7RDcLucCKXMR.Point.U - double_0) + Math.Abs(pr1w1MRq7RDcLucCKXMR.Point.V - zF0RK76m8qD) * 0.35
			select pr1w1MRq7RDcLucCKXMR).ToList())
		{
			string item = item3.Reference.ConvertToStableRepresentation(qV2ikvCc1yK);
			if (!hashSet_0.Contains(item))
			{
				return item3.Reference;
			}
		}
		foreach (OBwbo3Rqatg8DlGA9lrn item4 in (from edge in ck8DUvRqXWkeC8KXBSki_0.ConcreteEdges
			where edge.Reference != null && !edge.IsHorizontal
			where !(Math.Min(Math.Abs(edge.First.U - double_0), Math.Abs(edge.Second.U - double_0)) > TrlioGF4xTn(100.0)) || Math.Abs(edge.CenterU - double_0) <= TrlioGF4xTn(100.0)
			orderby Math.Min(Math.Abs(edge.First.U - double_0), Math.Abs(edge.Second.U - double_0)) + Math.Min(Math.Abs(edge.First.V - zF0RK76m8qD), Math.Abs(edge.Second.V - zF0RK76m8qD)) * 0.35
			select edge).ToList())
		{
			string item2 = item4.Reference.ConvertToStableRepresentation(qV2ikvCc1yK);
			if (!hashSet_0.Contains(item2))
			{
				return item4.Reference;
			}
		}
		return null;
	}

	private Reference nXdi4ouXXJm(View view_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, double double_0, HashSet<string> hashSet_0)
	{
		foreach (Pr1w1MRq7RDcLucCKXMR item3 in (from pr1w1MRq7RDcLucCKXMR in ck8DUvRqXWkeC8KXBSki_0.PointReferences
			where !pr1w1MRq7RDcLucCKXMR.IsStep && pr1w1MRq7RDcLucCKXMR.Reference != null && Math.Abs(pr1w1MRq7RDcLucCKXMR.Point.V - double_0) <= TrlioGF4xTn(100.0)
			orderby Math.Abs(pr1w1MRq7RDcLucCKXMR.Point.V - double_0) + (pr1w1MRq7RDcLucCKXMR.Point.U - ck8DUvRqXWkeC8KXBSki_0.Bounds.MinU) * 0.12
			select pr1w1MRq7RDcLucCKXMR).ToList())
		{
			string item = item3.Reference.ConvertToStableRepresentation(qV2ikvCc1yK);
			if (!hashSet_0.Contains(item))
			{
				return item3.Reference;
			}
		}
		foreach (OBwbo3Rqatg8DlGA9lrn item4 in (from edge in ck8DUvRqXWkeC8KXBSki_0.ConcreteEdges
			where edge.Reference != null && !edge.IsVertical
			where !(Math.Min(Math.Abs(edge.First.V - double_0), Math.Abs(edge.Second.V - double_0)) > TrlioGF4xTn(100.0)) || Math.Abs(edge.CenterV - double_0) <= TrlioGF4xTn(100.0)
			orderby Math.Min(Math.Abs(edge.First.V - double_0), Math.Abs(edge.Second.V - double_0)) + (Math.Min(edge.First.U, edge.Second.U) - ck8DUvRqXWkeC8KXBSki_0.Bounds.MinU) * 0.12
			select edge).ToList())
		{
			string item2 = item4.Reference.ConvertToStableRepresentation(qV2ikvCc1yK);
			if (!hashSet_0.Contains(item2))
			{
				return item4.Reference;
			}
		}
		return null;
	}

	private void dYHi4kS0C6J(ViewSection viewSection_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, List<Rebar> list_5, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0, StairSectionAnnotationSettings stairSectionAnnotationSettings_0, StairAnnotationResult stairAnnotationResult_0)
	{
		DDaa14RqttpvkAjgPbTe bounds = ck8DUvRqXWkeC8KXBSki_0.Bounds;
		if (qV2ikvCc1yK.GetElement(stairSectionAnnotationSettings_0.DimensionTypeId) is DimensionType dimensionType_)
		{
			cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ2 = yjUi42YQiAo(viewSection_0, ck8DUvRqXWkeC8KXBSki_0, null, stairSectionAnnotationSettings_0);
			double num = fGwiow2DAQH(stairSectionAnnotationSettings_0.DimensionOffsetPaperMm, viewSection_0.Scale);
			if (stairSectionAnnotationSettings_0.AddOverallDimensions)
			{
				double num2 = bounds.MaxV + num * 0.65;
				double num3 = bounds.MaxV + num * 1.25;
				List<double> list = (from u in new List<double> { bounds.MinU, cC5kvLRO5E0ErtmCTFPJ2.U_TopSlopeStart, cC5kvLRO5E0ErtmCTFPJ2.U_BotSlopeEnd, bounds.MaxU }.Concat(fORi4AneCIi(cC5kvLRO5E0ErtmCTFPJ2))
					orderby u
					select u).Distinct().ToList();
				M6Li4Ytw32K(viewSection_0, dimensionType_, bool_0: true, list, num2, ck8DUvRqXWkeC8KXBSki_0, DimensionReferenceSide.Top, "dim phân đoạn trên", stairAnnotationResult_0, slii4Fcxy1s(cC5kvLRO5E0ErtmCTFPJ2));
				double item = ((cC5kvLRO5E0ErtmCTFPJ2.GridLeft == null) ? bounds.MinU : cC5kvLRO5E0ErtmCTFPJ2.U_GridLeft);
				double item2 = ((cC5kvLRO5E0ErtmCTFPJ2.GridRight == null) ? bounds.MaxU : cC5kvLRO5E0ErtmCTFPJ2.U_GridRight);
				M6Li4Ytw32K(viewSection_0, dimensionType_, bool_0: true, new List<double> { item, item2 }, num3, ck8DUvRqXWkeC8KXBSki_0, DimensionReferenceSide.Top, "dim tổng phía trên", stairAnnotationResult_0, slii4Fcxy1s(cC5kvLRO5E0ErtmCTFPJ2));
				double num4 = bounds.MinV - num * 0.65;
				List<double> list2 = (from u in new List<double> { bounds.MinU, cC5kvLRO5E0ErtmCTFPJ2.U_TopSlopeStartBottom, cC5kvLRO5E0ErtmCTFPJ2.U_BotSlopeEndBottom, bounds.MaxU }.Concat(fORi4AneCIi(cC5kvLRO5E0ErtmCTFPJ2))
					orderby u
					select u).Distinct().ToList();
				if (list.Count >= 4 && list2.Count >= 4)
				{
					Log(string.Format(CultureInfo.InvariantCulture, "DIM contour topMm=[{0:F0},{1:F0},{2:F0}] bottomMm=[{3:F0},{4:F0},{5:F0}]", AR6iohhvHNx(list[1] - list[0]), AR6iohhvHNx(list[2] - list[1]), AR6iohhvHNx(list[3] - list[2]), AR6iohhvHNx(list2[1] - list2[0]), AR6iohhvHNx(list2[2] - list2[1]), AR6iohhvHNx(list2[3] - list2[2])));
				}
				M6Li4Ytw32K(viewSection_0, dimensionType_, bool_0: true, list2, num4, ck8DUvRqXWkeC8KXBSki_0, DimensionReferenceSide.Bottom, "dim phân đoạn dưới", stairAnnotationResult_0, slii4Fcxy1s(cC5kvLRO5E0ErtmCTFPJ2));
				double num5 = bounds.MinU - num * 0.65;
				double num6 = bounds.MinU - num * 1.25;
				List<double> ilist_ = new List<double> { bounds.MinV, cC5kvLRO5E0ErtmCTFPJ2.V_BotLanding, cC5kvLRO5E0ErtmCTFPJ2.V_TopLandingBottom, bounds.MaxV }.OrderBy((double v) => v).Distinct().ToList();
				M6Li4Ytw32K(viewSection_0, dimensionType_, bool_0: false, ilist_, num5, ck8DUvRqXWkeC8KXBSki_0, DimensionReferenceSide.Left, "dim phân đoạn đứng", stairAnnotationResult_0);
				M6Li4Ytw32K(viewSection_0, dimensionType_, bool_0: false, new List<double> { bounds.MinV, bounds.MaxV }, num6, ck8DUvRqXWkeC8KXBSki_0, DimensionReferenceSide.Left, "dim tổng chiều cao", stairAnnotationResult_0);
				Log(string.Format(CultureInfo.InvariantCulture, "DIM placed subcat=HT_Stair_ConcreteSlab top1={0:F3} top2={1:F3} bot1={2:F3} left1={3:F3} left2={4:F3}", num2, num3, num4, num5, num6));
			}
			if (stairSectionAnnotationSettings_0.AddStepDimensions)
			{
				stairAnnotationResult_0.Warnings.Add("Đã bỏ dim mặt bậc/cổ bậc vì chỉ cho phép reference HT_Stair_ConcreteSlab.");
			}
		}
		else
		{
			stairAnnotationResult_0.Warnings.Add("Chưa chọn Dimension Type.");
		}
	}

	private static IEnumerable<double> fORi4AneCIi(cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0)
	{
		if (cC5kvLRO5E0ErtmCTFPJ_0?.GridLeft != null)
		{
			yield return cC5kvLRO5E0ErtmCTFPJ_0.U_GridLeft;
		}
		if (cC5kvLRO5E0ErtmCTFPJ_0?.GridRight != null)
		{
			yield return cC5kvLRO5E0ErtmCTFPJ_0.U_GridRight;
		}
	}

	private static IList<Tuple<double, Reference>> slii4Fcxy1s(cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0)
	{
		List<Tuple<double, Reference>> list = new List<Tuple<double, Reference>>();
		if (cC5kvLRO5E0ErtmCTFPJ_0?.GridLeft != null)
		{
			list.Add(Tuple.Create(cC5kvLRO5E0ErtmCTFPJ_0.U_GridLeft, new Reference(cC5kvLRO5E0ErtmCTFPJ_0.GridLeft)));
		}
		if (cC5kvLRO5E0ErtmCTFPJ_0?.GridRight != null)
		{
			list.Add(Tuple.Create(cC5kvLRO5E0ErtmCTFPJ_0.U_GridRight, new Reference(cC5kvLRO5E0ErtmCTFPJ_0.GridRight)));
		}
		return list;
	}

	private void M6Li4Ytw32K(View view_0, DimensionType dimensionType_0, bool bool_0, IList<double> ilist_0, double double_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, DimensionReferenceSide dimensionReferenceSide_0, string string_0, StairAnnotationResult stairAnnotationResult_0, IList<Tuple<double, Reference>> ilist_1 = null)
	{
		if (ilist_0 == null || ilist_0.Count < 2)
		{
			return;
		}
		try
		{
			List<double> list = ilist_0.OrderBy((double c) => c).Distinct().ToList();
			List<(double, Reference)> list2 = new List<(double, Reference)>();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (double dHPRKo8s24v in list)
			{
				Reference reference = ilist_1?.Where((Tuple<double, Reference> tuple2) => tuple2?.Item2 != null && Math.Abs(tuple2.Item1 - dHPRKo8s24v) <= TrlioGF4xTn(1.0)).Select((Tuple<double, Reference> tuple2) => tuple2.Item2).FirstOrDefault();
				if (reference == null)
				{
					reference = ((!bool_0) ? nXdi4ouXXJm(view_0, ck8DUvRqXWkeC8KXBSki_0, dHPRKo8s24v, hashSet) : Sv6i44IXJHb(view_0, ck8DUvRqXWkeC8KXBSki_0, dHPRKo8s24v, hashSet, dimensionReferenceSide_0));
				}
				if (reference != null)
				{
					string item = reference.ConvertToStableRepresentation(qV2ikvCc1yK);
					if (!hashSet.Contains(item))
					{
						hashSet.Add(item);
						list2.Add((dHPRKo8s24v, reference));
					}
				}
			}
			if (list2.Count >= 2)
			{
				list2 = list2.OrderBy(((double coord, Reference r) x) => x.coord).ToList();
				ReferenceArray referenceArray = new ReferenceArray();
				List<double> list3 = new List<double>();
				double num = double.MinValue;
				foreach (var (num2, item2) in list2)
				{
					if (!(Math.Abs(num2 - num) < TrlioGF4xTn(15.0)))
					{
						referenceArray.Append(item2);
						list3.Add(num2);
						num = num2;
					}
				}
				if (referenceArray.Size < 2 || list3.Count < 2)
				{
					return;
				}
				double num3 = list3.First() - TrlioGF4xTn(500.0);
				double num4 = list3.Last() + TrlioGF4xTn(500.0);
				XYZ endpoint = ((!bool_0) ? TUnioBtAQxO(view_0, double_0, num3) : TUnioBtAQxO(view_0, num3, double_0));
				XYZ endpoint2 = ((!bool_0) ? TUnioBtAQxO(view_0, double_0, num4) : TUnioBtAQxO(view_0, num4, double_0));
				if (qV2ikvCc1yK.Create.NewDimension(view_0, Line.CreateBound(endpoint, endpoint2), referenceArray, dimensionType_0) != null)
				{
					stairAnnotationResult_0.DimensionCount++;
					int num5 = ((ilist_1 != null) ? Enumerable.Count(ilist_1, (Tuple<double, Reference> tuple2) => tuple2?.Item2 != null) : 0);
					Log("DIM reference subcat=HT_Stair_ConcreteSlab label=" + string_0 + " refs=" + referenceArray.Size + " grids=" + num5);
				}
			}
			else
			{
				stairAnnotationResult_0.Warnings.Add(string_0 + ": không đủ reference HT_Stair_ConcreteSlab/Grid.");
			}
		}
		catch (Exception ex)
		{
			stairAnnotationResult_0.Warnings.Add(string_0 + ": " + ex.Message);
		}
	}

	private void Afki4djmiDD(ViewSection viewSection_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, List<Rebar> list_5, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0, StairSectionAnnotationSettings stairSectionAnnotationSettings_0, StairAnnotationResult stairAnnotationResult_0)
	{
		if (qV2ikvCc1yK.GetElement(stairSectionAnnotationSettings_0.SpotElevationTypeId) is SpotDimensionType spotDimensionType_)
		{
			cC5kvLRO5E0ErtmCTFPJ nR8RKFgC21m = yjUi42YQiAo(viewSection_0, ck8DUvRqXWkeC8KXBSki_0, null, stairSectionAnnotationSettings_0);
			double double_ = fGwiow2DAQH(stairSectionAnnotationSettings_0.DimensionOffsetPaperMm, viewSection_0.Scale);
			List<OBwbo3Rqatg8DlGA9lrn> list = (from e in ck8DUvRqXWkeC8KXBSki_0.Edges
				where e.Reference != null && e.IsHorizontal && Math.Abs(e.CenterV - nR8RKFgC21m.V_TopLanding) < TrlioGF4xTn(40.0)
				orderby e.CenterU
				select e).ToList();
			if (list.Count > 0)
			{
				OBwbo3Rqatg8DlGA9lrn oBwbo3Rqatg8DlGA9lrn = list.First();
				XYZ xyz_ = TUnioBtAQxO(viewSection_0, oBwbo3Rqatg8DlGA9lrn.CenterU, oBwbo3Rqatg8DlGA9lrn.CenterV);
				YC7i4poKB8Y(viewSection_0, spotDimensionType_, xyz_, -1.0, double_, oBwbo3Rqatg8DlGA9lrn.Reference, ddaa14RqttpvkAjgPbTe_0, stairAnnotationResult_0);
			}
			List<OBwbo3Rqatg8DlGA9lrn> list2 = (from e in ck8DUvRqXWkeC8KXBSki_0.Edges
				where e.Reference != null && e.IsHorizontal && Math.Abs(e.CenterV - nR8RKFgC21m.V_BotLanding) < TrlioGF4xTn(40.0)
				orderby e.CenterU
				select e).ToList();
			if (list2.Count > 0)
			{
				OBwbo3Rqatg8DlGA9lrn oBwbo3Rqatg8DlGA9lrn2 = list2.First();
				XYZ xyz_2 = TUnioBtAQxO(viewSection_0, oBwbo3Rqatg8DlGA9lrn2.CenterU, oBwbo3Rqatg8DlGA9lrn2.CenterV);
				YC7i4poKB8Y(viewSection_0, spotDimensionType_, xyz_2, -1.0, double_, oBwbo3Rqatg8DlGA9lrn2.Reference, ddaa14RqttpvkAjgPbTe_0, stairAnnotationResult_0);
			}
		}
		else
		{
			stairAnnotationResult_0.Warnings.Add("Chưa chọn Spot Elevation Type.");
		}
	}

	private void YC7i4poKB8Y(ViewSection viewSection_0, SpotDimensionType spotDimensionType_0, XYZ xyz_0, double double_0, double double_1, Reference reference_0, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0, StairAnnotationResult stairAnnotationResult_0)
	{
		if (reference_0 == null || xyz_0 == null)
		{
			return;
		}
		try
		{
			double num = AEbiobuMmm8(viewSection_0, xyz_0);
			double num2 = BKRiov1cHxB(viewSection_0, xyz_0);
			double num3 = num + double_0 * double_1 * 1.5;
			if (ddaa14RqttpvkAjgPbTe_0 != null)
			{
				num3 = lf4ioQbiowd(num3, ddaa14RqttpvkAjgPbTe_0.MinU + double_1 * 0.25, ddaa14RqttpvkAjgPbTe_0.MaxU - double_1 * 0.25);
			}
			XYZ bend = TUnioBtAQxO(viewSection_0, num + (num3 - num) * 0.5, num2 + double_1 * 0.2);
			XYZ end = TUnioBtAQxO(viewSection_0, num3, num2 + double_1 * 0.2);
			SpotDimension spotDimension = qV2ikvCc1yK.Create.NewSpotElevation(viewSection_0, reference_0, xyz_0, bend, end, xyz_0, hasLeader: true);
			if (spotDimension != null)
			{
				spotDimension.SpotDimensionType = spotDimensionType_0;
				stairAnnotationResult_0.SpotElevationCount++;
			}
		}
		catch (Exception ex)
		{
			stairAnnotationResult_0.Warnings.Add("ghi cao độ: " + ex.Message);
		}
	}

	private void bYLi4tf6Uk1(ViewSection viewSection_0, IEnumerable<Rebar> ienumerable_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0, StairSectionAnnotationSettings stairSectionAnnotationSettings_0, StairAnnotationResult stairAnnotationResult_0)
	{
		if (qV2ikvCc1yK.GetElement(stairSectionAnnotationSettings_0.RebarTagTypeId) is FamilySymbol familySymbol)
		{
			if (!familySymbol.IsActive)
			{
				familySymbol.Activate();
				qV2ikvCc1yK.Regenerate();
			}
			List<Rebar> list = ienumerable_0.ToList();
			cC5kvLRO5E0ErtmCTFPJ RW0REshZ0mm = yjUi42YQiAo(viewSection_0, ck8DUvRqXWkeC8KXBSki_0, list, stairSectionAnnotationSettings_0);
			HashSet<long> UH6RKzsW4IM = R76ioJ0D4b2(viewSection_0);
			List<RebarInfo> list2 = (from item in list.Where((Rebar rebar) => !UH6RKzsW4IM.Contains(rebar.Id.bqynAg4Pog4())).SelectMany((Rebar rebar) => pTli4zWxqVh(viewSection_0, rebar, ck8DUvRqXWkeC8KXBSki_0, RW0REshZ0mm))
				where item != null
				select item).ToList();
			foreach (RebarInfo item in list2)
			{
				Log(string.Format(CultureInfo.InvariantCulture, "TAG candidate id={0} role={1} zone={2} top={3} dist={4} pos={5} u=[{6:F3},{7:F3}] center={8:F3}", item.Rebar.Id.bqynAg4Pog4(), item.Role, item.Zone, item.IsTop, item.IsDistribution, item.PreferredPositionIndex, item.MinU, item.MaxU, item.CenterU));
			}
			List<RebarInfo> list3 = (from @group in list2.GroupBy((RebarInfo item) => item.GroupKey, StringComparer.OrdinalIgnoreCase)
				select (from item in @group
					orderby Math.Abs(item.CenterU - KopioM3Qo6e(item.Zone, RW0REshZ0mm)), item.Width descending
					select item).First() into item
				orderby (int)item.Zone, eCfio9CVylu(item), item.SectionIndex
				select item).ToList();
			foreach (StairTagZone MFZRELQkOUD in Enum.GetValues(typeof(StairTagZone)))
			{
				List<RebarInfo> list4 = list3.Where((RebarInfo item) => item.Zone == MFZRELQkOUD).ToList();
				Log("TAG PLAN zone=" + MFZRELQkOUD.ToString() + " groups=" + list4.Count + " mainTop=" + Enumerable.Count(list4, (RebarInfo item) => !item.IsDistribution && item.IsTop) + " mainBot=" + Enumerable.Count(list4, (RebarInfo item) => !item.IsDistribution && !item.IsTop) + " distTop=" + Enumerable.Count(list4, (RebarInfo item) => item.IsDistribution && item.IsTop) + " distBot=" + Enumerable.Count(list4, (RebarInfo item) => item.IsDistribution && !item.IsTop));
				bool[] array = new bool[2] { false, true };
				foreach (bool cHeRECtsv3s in array)
				{
					bool[] array2 = new bool[2] { true, false };
					foreach (bool top in array2)
					{
						if (!list4.Any((RebarInfo item) => item.IsDistribution == cHeRECtsv3s && item.IsTop == top))
						{
							stairAnnotationResult_0.Warnings.Add(MFZRELQkOUD.ToString() + ": thiếu thép " + ((!cHeRECtsv3s) ? "dọc" : "chấm") + ((!top) ? " lớp dưới." : " lớp trên."));
						}
					}
				}
			}
			if (list3.Count != 0)
			{
				double num3 = fGwiow2DAQH(Math.Max(4.0, Math.Min(7.0, stairSectionAnnotationSettings_0.TagOffsetPaperMm)), viewSection_0.Scale);
				double num4 = fGwiow2DAQH(5.5, viewSection_0.Scale);
				double num5 = fGwiow2DAQH(6.0, viewSection_0.Scale);
				Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
				Dictionary<string, int> dictionary2 = list3.GroupBy((RebarInfo item) => item.Zone.ToString() + ((!item.IsDistribution) ? "_M" : "_D"), StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, RebarInfo> group) => group.Key, (IGrouping<string, RebarInfo> group) => group.Count(), StringComparer.OrdinalIgnoreCase);
				for (int num6 = 0; num6 < list3.Count; num6++)
				{
					RebarInfo rebarInfo = list3[num6];
					try
					{
						bool flag = rebarInfo.Zone == StairTagZone.Flight || !rebarInfo.IsDistribution;
						double num7 = Math.Min(TrlioGF4xTn(50.0), rebarInfo.Width * 0.2);
						double double_ = lf4ioQbiowd(UQaiox84cVr(rebarInfo, RW0REshZ0mm), rebarInfo.MinU + num7, rebarInfo.MaxU - num7);
						TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N = rebarInfo.rtORq3tP8UU(double_);
						double num8 = KopioM3Qo6e(rebarInfo.Zone, RW0REshZ0mm);
						double num9 = ((rebarInfo.Zone != StairTagZone.Flight) ? 0.0 : fGwiow2DAQH((!rebarInfo.IsDistribution) ? (-16.0) : 16.0, viewSection_0.Scale));
						double num10 = num8 + num9;
						double num11 = ((!flag) ? ck8DUvRqXWkeC8KXBSki_0.sSFRqy4tWdx(num10) : ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(num10));
						string key = rebarInfo.Zone.ToString() + ((!rebarInfo.IsDistribution) ? "_M" : "_D");
						int num12 = (dictionary.TryGetValue(key, out var value) ? value : 0);
						int num13 = ((!dictionary2.TryGetValue(key, out var value2)) ? 1 : value2);
						double num14 = (double)Math.Max(0, num13 - 1) * num4;
						double num15 = num10;
						double num16 = num11 + ((!flag) ? (-1.0) : 1.0) * num3;
						if (ddaa14RqttpvkAjgPbTe_0 != null)
						{
							double num17 = fGwiow2DAQH(3.0, viewSection_0.Scale);
							num15 = lf4ioQbiowd(num15, ddaa14RqttpvkAjgPbTe_0.MinU + num17, ddaa14RqttpvkAjgPbTe_0.MaxU - num17);
							num16 = lf4ioQbiowd(num16, ddaa14RqttpvkAjgPbTe_0.MinV + num17 + num14, ddaa14RqttpvkAjgPbTe_0.MaxV - num17);
						}
						double num18 = num16 - (double)num12 * num4;
						dictionary[key] = num12 + 1;
						XYZ tagHeadPosition = TUnioBtAQxO(viewSection_0, num15, num18);
						XYZ xYZ = TUnioBtAQxO(viewSection_0, tJVViqRqY6c75MsWs1N.U, tJVViqRqY6c75MsWs1N.V);
						IndependentTag independentTag = null;
						Exception ex = null;
						foreach (Reference item2 in lTEiojb3y5H(viewSection_0, rebarInfo))
						{
							using SubTransaction subTransaction = new SubTransaction(qV2ikvCc1yK);
							subTransaction.Start();
							try
							{
								independentTag = IndependentTag.Create(qV2ikvCc1yK, familySymbol.Id, viewSection_0.Id, item2, addLeader: true, TagOrientation.Horizontal, xYZ);
								if (independentTag != null)
								{
									independentTag.LeaderEndCondition = LeaderEndCondition.Free;
									independentTag.TagHeadPosition = tagHeadPosition;
									qV2ikvCc1yK.Regenerate();
									if (((Element)independentTag).get_BoundingBox((View)viewSection_0) != null)
									{
										subTransaction.Commit();
										break;
									}
									Log("TAG REFERENCE rejected slot=" + rebarInfo.GroupKey + " reference=" + item2.ConvertToStableRepresentation(qV2ikvCc1yK) + " reason=no-view-bounds");
									ex = new InvalidOperationException("Reference tạo tag nhưng không hiển thị trong mặt cắt.");
									subTransaction.RollBack();
									independentTag = null;
									continue;
								}
								throw new InvalidOperationException("Không tạo được tag.");
							}
							catch (Exception ex2)
							{
								if (subTransaction.GetStatus() == TransactionStatus.Started)
								{
									subTransaction.RollBack();
								}
								independentTag = null;
								ex = ex2;
							}
						}
						if (independentTag != null)
						{
							independentTag.HasLeader = true;
							independentTag.LeaderEndCondition = LeaderEndCondition.Free;
							independentTag.TagHeadPosition = tagHeadPosition;
							qV2ikvCc1yK.Regenerate();
							IList<Reference> taggedReferences = independentTag.GetTaggedReferences();
							if (taggedReferences != null && taggedReferences.Count > 0)
							{
								Reference referenceTagged = taggedReferences[0];
								independentTag.SetLeaderEnd(referenceTagged, xYZ);
								double double_2 = ((tJVViqRqY6c75MsWs1N.U < num15) ? Math.Max(tJVViqRqY6c75MsWs1N.U, num15 - num5) : Math.Min(tJVViqRqY6c75MsWs1N.U, num15 + num5));
								XYZ elbowPosition = TUnioBtAQxO(viewSection_0, double_2, num18);
								independentTag.SetLeaderElbow(referenceTagged, elbowPosition);
							}
							qV2ikvCc1yK.Regenerate();
							XYZ tagHeadPosition2 = independentTag.TagHeadPosition;
							string text = "no-ref";
							if (taggedReferences != null && taggedReferences.Count > 0)
							{
								Reference referenceTagged2 = taggedReferences[0];
								try
								{
									XYZ leaderEnd = independentTag.GetLeaderEnd(referenceTagged2);
									bool flag2;
									XYZ xYZ2 = ((!(flag2 = independentTag.HasLeaderElbow(referenceTagged2))) ? null : independentTag.GetLeaderElbow(referenceTagged2));
									text = string.Format(CultureInfo.InvariantCulture, "end=({0:F3},{1:F3}) elbow={2}", AEbiobuMmm8(viewSection_0, leaderEnd), BKRiov1cHxB(viewSection_0, leaderEnd), (flag2 && xYZ2 != null) ? string.Format(CultureInfo.InvariantCulture, "({0:F3},{1:F3})", AEbiobuMmm8(viewSection_0, xYZ2), BKRiov1cHxB(viewSection_0, xYZ2)) : "none");
									if (!flag2)
									{
										stairAnnotationResult_0.Warnings.Add("tag " + rebarInfo.Role + ": Revit không giữ được elbow của leader.");
									}
								}
								catch (Exception ex3)
								{
									text = "verify-error=" + ex3.Message;
								}
							}
							stairAnnotationResult_0.RebarTagCount++;
							k2ZikBxT60w[independentTag.Id] = rebarInfo.GroupKey;
							Log(string.Format(CultureInfo.InvariantCulture, "TAG role={0} key={1} zone={2} above={3} target=({4:F3},{5:F3}) head=({6:F3},{7:F3}) actual=({8:F3},{9:F3}) {10}", rebarInfo.Role, rebarInfo.GroupKey, rebarInfo.Zone, flag, tJVViqRqY6c75MsWs1N.U, tJVViqRqY6c75MsWs1N.V, num15, num18, AEbiobuMmm8(viewSection_0, tagHeadPosition2), BKRiov1cHxB(viewSection_0, tagHeadPosition2), text));
							continue;
						}
						List<string> warnings = stairAnnotationResult_0.Warnings;
						string role = rebarInfo.Role;
						object obj;
						if (ex != null)
						{
							obj = ex.Message;
							if (obj != null)
							{
								goto IL_0c01;
							}
						}
						else
						{
							obj = null;
						}
						obj = "không lấy được reference thanh con để tag.";
						goto IL_0c01;
						IL_0c01:
						warnings.Add("tag " + role + ": " + (string?)obj);
					}
					catch (Exception ex4)
					{
						stairAnnotationResult_0.Warnings.Add("tag " + rebarInfo.Role + ": " + ex4.Message);
					}
				}
			}
			else
			{
				stairAnnotationResult_0.Warnings.Add("Các nhóm thép đã có tag hoặc không còn thép hợp lệ trong View.");
			}
		}
		else
		{
			stairAnnotationResult_0.Warnings.Add("Chưa chọn Rebar Tag Type.");
		}
	}

	private static IEnumerable<RebarInfo> pTli4zWxqVh(View view_0, object object_1, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0)
	{
		List<RebarInfo> list = new List<RebarInfo>();
		string text = I10ioPre47c((Element)object_1);
		List<jYmUGKRq996guvMsHeYM> list2 = new List<jYmUGKRq996guvMsHeYM>();
		int num = Math.Max(1, ((Rebar)object_1).NumberOfBarPositions);
		try
		{
			RebarShapeDrivenAccessor shapeDrivenAccessor = ((Rebar)object_1).GetShapeDrivenAccessor();
			IList<Curve> list3 = shapeDrivenAccessor?.ComputeDrivingCurves();
			if (list3 != null && list3.Count > 0)
			{
				for (int i = 0; i < num; i++)
				{
					bool flag = true;
					try
					{
						flag = ((Rebar)object_1).DoesBarExistAtPosition(i);
					}
					catch
					{
					}
					if (flag && dlyioN5XF02((Rebar)object_1, view_0, i))
					{
						Transform AfVREm4N9O5 = shapeDrivenAccessor.GetBarPositionTransform(i) ?? Transform.Identity;
						IList<Curve> ilist_ = list3.Select((Curve curve) => curve.CreateTransformed(AfVREm4N9O5)).ToList();
						jYmUGKRq996guvMsHeYM jYmUGKRq996guvMsHeYM2 = zKfioUP90YZ(view_0, i, ilist_);
						if (jYmUGKRq996guvMsHeYM2 != null)
						{
							list2.Add(jYmUGKRq996guvMsHeYM2);
						}
					}
				}
			}
		}
		catch
		{
		}
		if (list2.Count == 0)
		{
			for (int num2 = 0; num2 < num; num2++)
			{
				try
				{
					if (!dlyioN5XF02((Rebar)object_1, view_0, num2))
					{
						continue;
					}
					IList<Curve> centerlineCurves = ((Rebar)object_1).GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, num2);
					if (centerlineCurves != null && centerlineCurves.Count != 0)
					{
						jYmUGKRq996guvMsHeYM jYmUGKRq996guvMsHeYM3 = zKfioUP90YZ(view_0, num2, centerlineCurves);
						if (jYmUGKRq996guvMsHeYM3 != null)
						{
							list2.Add(jYmUGKRq996guvMsHeYM3);
						}
					}
				}
				catch
				{
				}
			}
		}
		if (list2.Count == 0)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox(view_0);
			if (boundingBoxXYZ == null)
			{
				return list;
			}
			XYZ xyz_ = LBfioDvlyqh(boundingBoxXYZ);
			TJVViqRqY6c75MsWs1N1 item = new TJVViqRqY6c75MsWs1N1(AEbiobuMmm8(view_0, xyz_), BKRiov1cHxB(view_0, xyz_));
			list2.Add(new jYmUGKRq996guvMsHeYM(0, new List<TJVViqRqY6c75MsWs1N1> { item }, new List<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>>(), 0.0, 0.0));
		}
		bool flag2 = text.IndexOf("Dist", StringComparison.OrdinalIgnoreCase) >= 0;
		double depthAlignment = list2.OrderBy((jYmUGKRq996guvMsHeYM jYmUGKRq996guvMsHeYM5) => jYmUGKRq996guvMsHeYM5.DepthAlignment).ElementAt(list2.Count / 2).DepthAlignment;
		double projectedSpan = list2.OrderBy((jYmUGKRq996guvMsHeYM jYmUGKRq996guvMsHeYM5) => jYmUGKRq996guvMsHeYM5.ProjectedSpan).ElementAt(list2.Count / 2).ProjectedSpan;
		bool flag3 = flag2 || (!(depthAlignment < 0.65) && projectedSpan <= TrlioGF4xTn(500.0));
		List<Tuple<StairTagZone, jYmUGKRq996guvMsHeYM>> list4 = new List<Tuple<StairTagZone, jYmUGKRq996guvMsHeYM>>();
		if (!flag3)
		{
			jYmUGKRq996guvMsHeYM jYmUGKRq996guvMsHeYM4 = list2.OrderBy((jYmUGKRq996guvMsHeYM jYmUGKRq996guvMsHeYM5) => jYmUGKRq996guvMsHeYM5.ViewDistance).First();
			List<StairTagZone> list5 = EIBionHYNBr(jYmUGKRq996guvMsHeYM4, cC5kvLRO5E0ErtmCTFPJ_0);
			if (list5.Count == 0)
			{
				list5.Add(K6mioeaoy36(jYmUGKRq996guvMsHeYM4.CenterU, jYmUGKRq996guvMsHeYM4.MinU, jYmUGKRq996guvMsHeYM4.MaxU, cC5kvLRO5E0ErtmCTFPJ_0, jYmUGKRq996guvMsHeYM4.Segments));
			}
			foreach (StairTagZone item5 in list5)
			{
				list4.Add(Tuple.Create(item5, jYmUGKRq996guvMsHeYM4));
			}
		}
		else
		{
			foreach (IGrouping<StairTagZone, jYmUGKRq996guvMsHeYM> item6 in from position in list2
				group position by mUjioi8X1xg(position.CenterU, cC5kvLRO5E0ErtmCTFPJ_0))
			{
				double ppyRENKBCas = KopioM3Qo6e(item6.Key, cC5kvLRO5E0ErtmCTFPJ_0);
				jYmUGKRq996guvMsHeYM item2 = (from position in item6
					orderby Math.Abs(position.CenterU - ppyRENKBCas), position.ViewDistance
					select position).First();
				list4.Add(Tuple.Create(item6.Key, item2));
			}
		}
		bool flag4 = lxGioZ3c4ZC(text, out var bool_);
		bool flag5 = flag4 & bool_;
		bool flag6 = flag4 && !bool_;
		int int_ = BcuiolnGVtk(text);
		string string_ = dtLioROyUas((Element)object_1);
		foreach (Tuple<StairTagZone, jYmUGKRq996guvMsHeYM> item7 in list4)
		{
			StairTagZone item3 = item7.Item1;
			jYmUGKRq996guvMsHeYM item4 = item7.Item2;
			List<TJVViqRqY6c75MsWs1N1> points = item4.Points;
			double num3 = points.Min((TJVViqRqY6c75MsWs1N1 point) => point.U);
			double num4 = points.Max((TJVViqRqY6c75MsWs1N1 point) => point.U);
			double num5 = KopioM3Qo6e(item3, cC5kvLRO5E0ErtmCTFPJ_0);
			if (flag3 || (!(num5 < num3) && !(num5 > num4)))
			{
				TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N = dA7ioHcD9up(points, num5);
				double num6 = tJVViqRqY6c75MsWs1N.V - (ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(tJVViqRqY6c75MsWs1N.U) + ck8DUvRqXWkeC8KXBSki_0.sSFRqy4tWdx(tJVViqRqY6c75MsWs1N.U)) * 0.5;
				bool flag7 = flag5 || (!flag6 && num6 >= 0.0);
				string text2 = ((!flag3) ? "MAIN" : "DIST");
				string text3 = ((!flag7) ? "B" : "T");
				string string_2 = item3.ToString() + "_" + text2 + "_" + text3;
				list.Add(new RebarInfo((Rebar)object_1, text, string_2, points, num3, num4, tJVViqRqY6c75MsWs1N.U, flag7, flag3, item3, int_, item4.PositionIndex, tJVViqRqY6c75MsWs1N.V, string_));
			}
		}
		return list;
	}

	private static void xvjioVhif4V(IList<RebarInfo> ilist_0)
	{
		if (ilist_0 == null)
		{
			return;
		}
		foreach (IGrouping<string, RebarInfo> item in from item in ilist_0
			where item != null && !lxGioZ3c4ZC(item.Role, out var _)
			group item by item.Zone.ToString() + "_" + ((!item.IsDistribution) ? "M" : "D"))
		{
			List<RebarInfo> list = item.OrderBy((RebarInfo item) => item.LayerV).ToList();
			if (list.Count >= 2)
			{
				int num = list.Count / 2;
				for (int num2 = 0; num2 < list.Count; num2++)
				{
					list[num2].IsTop = num2 >= num;
				}
			}
		}
		foreach (RebarInfo item2 in ilist_0)
		{
			item2.LALRqTQETSe();
		}
	}

	private static List<StairTagZone> EIBionHYNBr(jYmUGKRq996guvMsHeYM jYmUGKRq996guvMsHeYM_0, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0)
	{
		List<StairTagZone> list = new List<StairTagZone>();
		if (jYmUGKRq996guvMsHeYM_0 == null || cC5kvLRO5E0ErtmCTFPJ_0 == null)
		{
			return list;
		}
		double num = TrlioGF4xTn(150.0);
		if (!(SBbiosllIhw(jYmUGKRq996guvMsHeYM_0.MinU, jYmUGKRq996guvMsHeYM_0.MaxU, cC5kvLRO5E0ErtmCTFPJ_0.U_TopOuter, cC5kvLRO5E0ErtmCTFPJ_0.U_TopSlopeStart) < num))
		{
			list.Add(StairTagZone.UpperLanding);
		}
		if (!(SBbiosllIhw(jYmUGKRq996guvMsHeYM_0.MinU, jYmUGKRq996guvMsHeYM_0.MaxU, cC5kvLRO5E0ErtmCTFPJ_0.U_TopSlopeStart, cC5kvLRO5E0ErtmCTFPJ_0.U_BotSlopeEnd) < num))
		{
			list.Add(StairTagZone.Flight);
		}
		if (SBbiosllIhw(jYmUGKRq996guvMsHeYM_0.MinU, jYmUGKRq996guvMsHeYM_0.MaxU, cC5kvLRO5E0ErtmCTFPJ_0.U_BotSlopeEnd, cC5kvLRO5E0ErtmCTFPJ_0.U_BotOuter) >= num)
		{
			list.Add(StairTagZone.LowerLanding);
		}
		return list;
	}

	private static double SBbiosllIhw(double double_0, double double_1, double double_2, double double_3)
	{
		double val = Math.Min(double_0, double_1);
		double val2 = Math.Max(double_0, double_1);
		double val3 = Math.Min(double_2, double_3);
		double val4 = Math.Max(double_2, double_3);
		return Math.Max(0.0, Math.Min(val2, val4) - Math.Max(val, val3));
	}

	private static TJVViqRqY6c75MsWs1N1 dA7ioHcD9up(IList<TJVViqRqY6c75MsWs1N1> ilist_0, double double_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return new TJVViqRqY6c75MsWs1N1(double_0, 0.0);
		}
		for (int i = 0; i < ilist_0.Count - 1; i++)
		{
			TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N = ilist_0[i];
			TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N2 = ilist_0[i + 1];
			double num = Math.Min(tJVViqRqY6c75MsWs1N.U, tJVViqRqY6c75MsWs1N2.U);
			double num2 = Math.Max(tJVViqRqY6c75MsWs1N.U, tJVViqRqY6c75MsWs1N2.U);
			double num3 = tJVViqRqY6c75MsWs1N2.U - tJVViqRqY6c75MsWs1N.U;
			if (double_0 >= num - 1E-09 && !(double_0 > num2 + 1E-09) && !(Math.Abs(num3) <= 1E-09))
			{
				double num4 = (double_0 - tJVViqRqY6c75MsWs1N.U) / num3;
				return new TJVViqRqY6c75MsWs1N1(double_0, tJVViqRqY6c75MsWs1N.V + (tJVViqRqY6c75MsWs1N2.V - tJVViqRqY6c75MsWs1N.V) * num4);
			}
		}
		return ilist_0.OrderBy((TJVViqRqY6c75MsWs1N1 point) => Math.Abs(point.U - double_0)).First();
	}

	private static jYmUGKRq996guvMsHeYM zKfioUP90YZ(View view_0, int int_0, IList<Curve> ilist_0)
	{
		List<TJVViqRqY6c75MsWs1N1> list = new List<TJVViqRqY6c75MsWs1N1>();
		List<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>> list2 = new List<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>>();
		double num = 0.0;
		double num2 = 0.0;
		double num3 = double.MaxValue;
		foreach (Curve item in ilist_0)
		{
			if (item == null)
			{
				continue;
			}
			List<TJVViqRqY6c75MsWs1N1> list3 = (from point in item.Tessellate()
				select new TJVViqRqY6c75MsWs1N1(AEbiobuMmm8(view_0, point), BKRiov1cHxB(view_0, point))).ToList();
			list.AddRange(list3);
			for (int num4 = 0; num4 < list3.Count - 1; num4++)
			{
				list2.Add(Tuple.Create(list3[num4], list3[num4 + 1]));
			}
			try
			{
				XYZ endPoint = item.GetEndPoint(0);
				XYZ xYZ = item.GetEndPoint(1) - endPoint;
				double num5 = Math.Max(item.Length, xYZ.GetLength());
				if (xYZ.GetLength() > 1E-09)
				{
					num += num5 * Math.Abs(xYZ.Normalize().DotProduct(view_0.ViewDirection));
					num2 += num5;
				}
				XYZ xYZ2 = item.Evaluate(0.5, normalized: true);
				num3 = Math.Min(num3, Math.Abs((xYZ2 - view_0.Origin).DotProduct(view_0.ViewDirection)));
			}
			catch
			{
			}
		}
		if (list.Count != 0)
		{
			double double_ = ((num2 <= 1E-09) ? 0.0 : (num / num2));
			if (num3 == double.MaxValue)
			{
				num3 = 0.0;
			}
			return new jYmUGKRq996guvMsHeYM(int_0, list, list2, double_, num3);
		}
		return null;
	}

	private static StairTagZone vqOioLgHg0m(IList<jYmUGKRq996guvMsHeYM> ilist_0, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0 || cC5kvLRO5E0ErtmCTFPJ_0 == null)
		{
			return StairTagZone.Flight;
		}
		double num = ilist_0.Average((jYmUGKRq996guvMsHeYM position) => position.CenterU);
		double num2 = TrlioGF4xTn(350.0);
		double num3 = KopioM3Qo6e(StairTagZone.Flight, cC5kvLRO5E0ErtmCTFPJ_0);
		if (num >= num3 || !(num <= cC5kvLRO5E0ErtmCTFPJ_0.U_TopSlopeStart + num2))
		{
			if (num <= num3 || !(num >= cC5kvLRO5E0ErtmCTFPJ_0.U_BotSlopeEnd - num2))
			{
				Dictionary<StairTagZone, int> dictionary = new Dictionary<StairTagZone, int>();
				foreach (jYmUGKRq996guvMsHeYM item in ilist_0)
				{
					StairTagZone key = BOcioCFcYt9(item.CenterU, cC5kvLRO5E0ErtmCTFPJ_0);
					dictionary[key] = ((!dictionary.TryGetValue(key, out var value)) ? 1 : (value + 1));
				}
				return (from item in dictionary
					orderby item.Value descending, Math.Abs(KopioM3Qo6e(item.Key, cC5kvLRO5E0ErtmCTFPJ_0) - ilist_0.Average((jYmUGKRq996guvMsHeYM position) => position.CenterU))
					select item).First().Key;
			}
			return StairTagZone.LowerLanding;
		}
		return StairTagZone.UpperLanding;
	}

	private static StairTagZone BOcioCFcYt9(double double_0, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0)
	{
		if (cC5kvLRO5E0ErtmCTFPJ_0 == null)
		{
			return StairTagZone.Flight;
		}
		if (double_0 > cC5kvLRO5E0ErtmCTFPJ_0.U_TopSlopeStart)
		{
			if (double_0 < cC5kvLRO5E0ErtmCTFPJ_0.U_BotSlopeEnd)
			{
				return StairTagZone.Flight;
			}
			return StairTagZone.LowerLanding;
		}
		return StairTagZone.UpperLanding;
	}

	private static StairTagZone mUjioi8X1xg(double double_0, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0)
	{
		if (cC5kvLRO5E0ErtmCTFPJ_0 == null)
		{
			return StairTagZone.Flight;
		}
		double num = TrlioGF4xTn(350.0);
		double num2 = KopioM3Qo6e(StairTagZone.Flight, cC5kvLRO5E0ErtmCTFPJ_0);
		if (double_0 < num2 && !(double_0 > cC5kvLRO5E0ErtmCTFPJ_0.U_TopSlopeStart + num))
		{
			return StairTagZone.UpperLanding;
		}
		if (double_0 <= num2 || !(double_0 >= cC5kvLRO5E0ErtmCTFPJ_0.U_BotSlopeEnd - num))
		{
			return StairTagZone.Flight;
		}
		return StairTagZone.LowerLanding;
	}

	private static StairTagZone K6mioeaoy36(double double_0, double double_1, double double_2, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0, IList<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>> ilist_0)
	{
		if (cC5kvLRO5E0ErtmCTFPJ_0 != null)
		{
			double num = TrlioGF4xTn(100.0);
			Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> tuple = ilist_0?.Where((Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> segment) => segment?.Item1 != null && segment.Item2 != null).OrderByDescending((Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> segment) =>
			{
				double num5 = segment.Item2.U - segment.Item1.U;
				double num6 = segment.Item2.V - segment.Item1.V;
				return Math.Sqrt(num5 * num5 + num6 * num6);
			}).FirstOrDefault();
			if (tuple != null)
			{
				double num2 = Math.Abs(tuple.Item2.U - tuple.Item1.U);
				double num3 = Math.Abs(tuple.Item2.V - tuple.Item1.V);
				double num4 = (tuple.Item1.U + tuple.Item2.U) * 0.5;
				if (!(num2 < TrlioGF4xTn(250.0)) && num3 >= num2 * 0.15)
				{
					return StairTagZone.Flight;
				}
				if (num2 >= TrlioGF4xTn(150.0))
				{
					double_0 = num4;
				}
			}
			if (double_0 > cC5kvLRO5E0ErtmCTFPJ_0.U_TopSlopeStart + num)
			{
				if (double_0 < cC5kvLRO5E0ErtmCTFPJ_0.U_BotSlopeEnd - num)
				{
					return StairTagZone.Flight;
				}
				return StairTagZone.LowerLanding;
			}
			return StairTagZone.UpperLanding;
		}
		return StairTagZone.Flight;
	}

	private static int BcuiolnGVtk(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Split('_');
			if (array.Length > 3 && int.TryParse(array[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			if (array.Length <= 2 || !array[2].StartsWith("MC", StringComparison.OrdinalIgnoreCase) || !int.TryParse(array[2].Substring(2), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
			{
				return -1;
			}
			return result2;
		}
		return -1;
	}

	private static double KopioM3Qo6e(StairTagZone stairTagZone_0, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0)
	{
		if (cC5kvLRO5E0ErtmCTFPJ_0 != null)
		{
			return stairTagZone_0 switch
			{
				StairTagZone.LowerLanding => (cC5kvLRO5E0ErtmCTFPJ_0.U_BotSlopeEnd + cC5kvLRO5E0ErtmCTFPJ_0.U_BotOuter) * 0.5, 
				StairTagZone.UpperLanding => (cC5kvLRO5E0ErtmCTFPJ_0.U_TopOuter + cC5kvLRO5E0ErtmCTFPJ_0.U_TopSlopeStart) * 0.5, 
				_ => (cC5kvLRO5E0ErtmCTFPJ_0.U_TopSlopeStart + cC5kvLRO5E0ErtmCTFPJ_0.U_BotSlopeEnd) * 0.5, 
			};
		}
		return 0.0;
	}

	private static int eCfio9CVylu(RebarInfo rebarInfo_0)
	{
		if (rebarInfo_0 != null)
		{
			if (!rebarInfo_0.IsTop || rebarInfo_0.IsDistribution)
			{
				if (rebarInfo_0.IsTop || rebarInfo_0.IsDistribution)
				{
					if (rebarInfo_0.IsTop)
					{
						return 2;
					}
					return 3;
				}
				return 1;
			}
			return 0;
		}
		return int.MaxValue;
	}

	private static double UQaiox84cVr(RebarInfo rebarInfo_0, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0)
	{
		if (rebarInfo_0 == null || cC5kvLRO5E0ErtmCTFPJ_0 == null)
		{
			return rebarInfo_0?.CenterU ?? 0.0;
		}
		double num = KopioM3Qo6e(rebarInfo_0.Zone, cC5kvLRO5E0ErtmCTFPJ_0);
		double num2 = TrlioGF4xTn(rebarInfo_0.IsTop ? (-70.0) : 70.0);
		return num + num2;
	}

	private static double zb1iomdHQDZ(StairTagZone stairTagZone_0, bool bool_0, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0, object object_1, double double_0)
	{
		if (cC5kvLRO5E0ErtmCTFPJ_0 == null || object_1 == null)
		{
			return 0.0;
		}
		return KopioM3Qo6e(stairTagZone_0, cC5kvLRO5E0ErtmCTFPJ_0) + double_0 * 1.5;
	}

	private static IEnumerable<Reference> lTEiojb3y5H(View view_0, RebarInfo rebarInfo_0)
	{
		Rebar rebar = rebarInfo_0?.Rebar;
		if (rebar == null)
		{
			yield break;
		}
		List<Tuple<double, Reference>> list = new List<Tuple<double, Reference>>();
		try
		{
			IList<Subelement> subelements = rebar.GetSubelements();
			int num = Math.Max(0, rebar.NumberOfBarPositions);
			if (subelements != null)
			{
				for (int i = 0; i < subelements.Count; i++)
				{
					Reference reference = null;
					try
					{
						reference = subelements[i].GetReference();
					}
					catch
					{
					}
					if (reference == null)
					{
						continue;
					}
					double item = double.MaxValue - (double)i;
					int num2 = -1;
					try
					{
						num2 = rebar.GetBarIndexFromReference(reference);
					}
					catch
					{
					}
					if (num2 < 0 || !dlyioN5XF02(rebar, view_0, num2))
					{
						continue;
					}
					if (num2 == rebarInfo_0.PreferredPositionIndex)
					{
						item = -1.0;
					}
					if (num2 >= 0 && num2 < num)
					{
						try
						{
							IList<Curve> centerlineCurves = rebar.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, num2);
							if (centerlineCurves != null && centerlineCurves.Count > 0)
							{
								XYZ xYZ = centerlineCurves[0].Evaluate(0.5, normalized: true);
								if (num2 != rebarInfo_0.PreferredPositionIndex)
								{
									item = Math.Abs((xYZ - view_0.Origin).DotProduct(view_0.ViewDirection));
								}
							}
						}
						catch
						{
						}
					}
					list.Add(Tuple.Create(item, reference));
				}
			}
		}
		catch
		{
		}
		foreach (Reference item2 in from tuple in list
			orderby tuple.Item1
			select tuple.Item2)
		{
			yield return item2;
		}
		yield return new Reference(rebar);
	}

	private static bool dlyioN5XF02(Rebar rebar_0, View view_0, int int_0)
	{
		try
		{
			return rebar_0.DoesBarExistAtPosition(int_0) && !rebar_0.IsBarHidden(view_0, int_0);
		}
		catch
		{
			return false;
		}
	}

	private void xb7iochNQgP(ViewSection viewSection_0, IEnumerable<Rebar> ienumerable_0, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0, StairSectionAnnotationSettings stairSectionAnnotationSettings_0, StairAnnotationResult stairAnnotationResult_0, bool? nullable_0 = null)
	{
		ElementId elementId = stairSectionAnnotationSettings_0.TextNoteTypeId;
		if (elementId == null || elementId.bqynAg4Pog4() == ElementId.InvalidElementId.bqynAg4Pog4())
		{
			elementId = qV2ikvCc1yK.GetDefaultElementTypeId(ElementTypeGroup.TextNoteType);
		}
		if (elementId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4())
		{
			try
			{
				string text = string.Format(CultureInfo.CurrentCulture, "CẦU THANG BTCT | MẶT BẬC {0:0.#} mm | CỔ BẬC {1:0.#} mm", stairSectionAnnotationSettings_0.TreadMm, stairSectionAnnotationSettings_0.RiserMm);
				TextNoteOptions options = new TextNoteOptions(elementId)
				{
					HorizontalAlignment = ((!nullable_0.HasValue) ? HorizontalTextAlignment.Center : ((!nullable_0.Value) ? HorizontalTextAlignment.Right : HorizontalTextAlignment.Left)),
					VerticalAlignment = VerticalTextAlignment.Middle,
					Rotation = 0.0
				};
				double num = fGwiow2DAQH(stairSectionAnnotationSettings_0.DimensionOffsetPaperMm, viewSection_0.Scale);
				double double_;
				if (nullable_0.HasValue)
				{
					double_ = ((!nullable_0.Value) ? (ddaa14RqttpvkAjgPbTe_0.MaxU - num * 0.5) : (ddaa14RqttpvkAjgPbTe_0.MinU + num * 0.5));
				}
				else
				{
					double_ = (ddaa14RqttpvkAjgPbTe_0.MinU + ddaa14RqttpvkAjgPbTe_0.MaxU) * 0.5;
				}
				XYZ position = TUnioBtAQxO(viewSection_0, double_, ddaa14RqttpvkAjgPbTe_0.MaxV + num * 0.65);
				TextNote.Create(qV2ikvCc1yK, viewSection_0.Id, position, text, options);
				stairAnnotationResult_0.TextNoteCount++;
				return;
			}
			catch (Exception ex)
			{
				stairAnnotationResult_0.Warnings.Add("ghi chú cấu tạo: " + ex.Message);
				return;
			}
		}
		stairAnnotationResult_0.Warnings.Add("Project không có Text Note Type.");
	}

	internal static bool XwYioTghGdd(Element element_0)
	{
		if (element_0 != null)
		{
			string text = I10ioPre47c(element_0);
			if (text.StartsWith("HT_Stair_", StringComparison.OrdinalIgnoreCase) || text.StartsWith("HT_Stair3D_", StringComparison.OrdinalIgnoreCase) || text.StartsWith("HT_Zigzag_", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return text.StartsWith("HT_StairRebar", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool E4Vio3HBtqZ(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		return string_0.IndexOf("_DCN_", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	internal static bool lxGioZ3c4ZC(string string_0, out bool bool_0)
	{
		bool_0 = false;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Trim();
			if (text.EndsWith("_Noi", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(0, text.Length - 4);
			}
			if (text.EndsWith("_Top", StringComparison.OrdinalIgnoreCase) || text.IndexOf("_Top_Left", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_Top_Right", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_Top_Flight", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_DCN_Top_", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("LandingTop", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_Top_F", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				bool_0 = true;
				return true;
			}
			if (text.EndsWith("_Bot", StringComparison.OrdinalIgnoreCase) || text.IndexOf("_Bot_Left", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_Bot_Right", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_Bot_Flight", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_DCN_Bot_", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("LandingBot", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_Bot_F", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				bool_0 = false;
				return true;
			}
			if (text.IndexOf("Lop tren", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Mu", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				bool_0 = true;
				return true;
			}
			return false;
		}
		return false;
	}

	private static string I10ioPre47c(Element element_0)
	{
		string text = element_0?.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.AsString();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = element_0?.LookupParameter("Comments")?.AsString();
		}
		object obj;
		if (text != null)
		{
			obj = text.Trim();
			if (obj != null)
			{
				goto IL_0060;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0060;
		IL_0060:
		return (string)obj;
	}

	private static string dtLioROyUas(Element element_0)
	{
		if (element_0 != null)
		{
			string text = null;
			try
			{
				text = element_0.get_Parameter(BuiltInParameter.REBAR_NUMBER)?.AsString();
			}
			catch
			{
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				try
				{
					text = element_0.get_Parameter(BuiltInParameter.REBAR_ELEM_SCHEDULE_MARK)?.AsString();
				}
				catch
				{
				}
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				text = element_0.LookupParameter("Schedule Mark")?.AsString();
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				return element_0.Id.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture);
			}
			return text.Trim();
		}
		return string.Empty;
	}

	private static HashSet<long> R76ioJ0D4b2(Element element_0)
	{
		HashSet<long> hashSet = new HashSet<long>();
		foreach (IndependentTag item in new FilteredElementCollector(element_0.Document, element_0.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>())
		{
			try
			{
				IList<Reference> taggedReferences = item.GetTaggedReferences();
				if (taggedReferences == null)
				{
					continue;
				}
				foreach (Reference item2 in taggedReferences)
				{
					if (item2?.ElementId != null)
					{
						hashSet.Add(item2.ElementId.bqynAg4Pog4());
					}
				}
			}
			catch
			{
			}
		}
		return hashSet;
	}

	private static XYZ LBfioDvlyqh(BoundingBoxXYZ boundingBoxXYZ_0)
	{
		XYZ point = (boundingBoxXYZ_0.Min + boundingBoxXYZ_0.Max) * 0.5;
		return (boundingBoxXYZ_0.Transform ?? Transform.Identity).OfPoint(point);
	}

	private static double AEbiobuMmm8(View view_0, XYZ xyz_0)
	{
		return (xyz_0 - view_0.Origin).DotProduct(view_0.RightDirection);
	}

	private static double BKRiov1cHxB(View view_0, XYZ xyz_0)
	{
		return (xyz_0 - view_0.Origin).DotProduct(view_0.UpDirection);
	}

	private static XYZ TUnioBtAQxO(View view_0, double double_0, double double_1)
	{
		return view_0.Origin + view_0.RightDirection * double_0 + view_0.UpDirection * double_1;
	}

	private static double TrlioGF4xTn(double double_0)
	{
		return UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	private static double AR6iohhvHNx(double double_0)
	{
		return UnitUtils.ConvertFromInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	private static double fGwiow2DAQH(double double_0, int int_0)
	{
		return TrlioGF4xTn(Math.Max(1.0, double_0) * (double)Math.Max(1, int_0));
	}

	private static double lf4ioQbiowd(double double_0, double double_1, double double_2)
	{
		if (double_2 >= double_1)
		{
			return Math.Max(double_1, Math.Min(double_2, double_0));
		}
		return (double_1 + double_2) * 0.5;
	}

	private static void Log(object message)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HT-Structural", "Logs");
			Directory.CreateDirectory(text);
			File.AppendAllText(Path.Combine(text, "StairSectionAnnotation.log"), "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture) + "] " + (string)message + Environment.NewLine);
		}
		catch
		{
		}
	}

	private double g0Qio6gf0gX(ViewSection viewSection_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, StairSectionAnnotationSettings stairSectionAnnotationSettings_0, StairAnnotationResult stairAnnotationResult_0)
	{
		DDaa14RqttpvkAjgPbTe bounds = ck8DUvRqXWkeC8KXBSki_0.Bounds;
		double num = bounds.MinU;
		DimensionType dimensionType = qV2ikvCc1yK.GetElement(stairSectionAnnotationSettings_0.DimensionTypeId) as DimensionType;
		cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ2 = yjUi42YQiAo(viewSection_0, ck8DUvRqXWkeC8KXBSki_0, null, stairSectionAnnotationSettings_0);
		if (cC5kvLRO5E0ErtmCTFPJ2.GridLeft != null)
		{
			num = Math.Min(num, cC5kvLRO5E0ErtmCTFPJ2.U_GridLeft);
		}
		if (dimensionType != null)
		{
			int int_ = Math.Max(1, viewSection_0.Scale);
			double num2 = fGwiow2DAQH(Math.Max(4.0, stairSectionAnnotationSettings_0.DimensionOffsetPaperMm), int_);
			double num3 = fGwiow2DAQH(6.0, int_);
			double FMhREroAU8X = TrlioGF4xTn(3.0);
			List<Pr1w1MRq7RDcLucCKXMR> list = ck8DUvRqXWkeC8KXBSki_0.PointReferences.Where((Pr1w1MRq7RDcLucCKXMR item) => !item.IsStep && item.Reference != null).ToList();
			List<OBwbo3Rqatg8DlGA9lrn> YCuRE6FNrD2 = ck8DUvRqXWkeC8KXBSki_0.VerticalEdges.Where((OBwbo3Rqatg8DlGA9lrn edge) => Math.Abs(edge.Second.V - edge.First.V) >= TrlioGF4xTn(50.0)).ToList();
			IList<Tuple<double, Reference>> list2 = slii4Fcxy1s(cC5kvLRO5E0ErtmCTFPJ2);
			Func<Pr1w1MRq7RDcLucCKXMR, bool> vE5RE219Ake = (Pr1w1MRq7RDcLucCKXMR vertex) => YCuRE6FNrD2.Any((OBwbo3Rqatg8DlGA9lrn edge) => !(Math.Abs(edge.CenterU - vertex.Point.U) > FMhREroAU8X) && vertex.Point.V >= Math.Min(edge.First.V, edge.Second.V) - FMhREroAU8X && vertex.Point.V <= Math.Max(edge.First.V, edge.Second.V) + FMhREroAU8X);
			Func<Pr1w1MRq7RDcLucCKXMR, bool> x5aRE0nHipJ = (Pr1w1MRq7RDcLucCKXMR vertex) => Math.Abs(vertex.Point.V - ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(vertex.Point.U)) <= TrlioGF4xTn(5.0);
			Func<Pr1w1MRq7RDcLucCKXMR, bool> predicate = (Pr1w1MRq7RDcLucCKXMR vertex) => Math.Abs(vertex.Point.V - ck8DUvRqXWkeC8KXBSki_0.sSFRqy4tWdx(vertex.Point.U)) <= TrlioGF4xTn(5.0);
			Log("DIM2 vertices=" + list.Count + " vertical=" + YCuRE6FNrD2.Count + " grids=" + list2.Count);
			if (stairSectionAnnotationSettings_0.AddOverallDimensions)
			{
				List<IcOd2hRg91XBAsQyTobm> list3 = new List<IcOd2hRg91XBAsQyTobm>();
				list3.AddRange(list2.Select((Tuple<double, Reference> item) => new IcOd2hRg91XBAsQyTobm(item.Item1, item.Item2, bool_1: true, 0.0)));
				foreach (Pr1w1MRq7RDcLucCKXMR item in list.Where((Pr1w1MRq7RDcLucCKXMR vertex) => x5aRE0nHipJ(vertex) || vE5RE219Ake(vertex)))
				{
					Pr1w1MRq7RDcLucCKXMR pr1w1MRq7RDcLucCKXMR = (vE5RE219Ake(item) ? null : uB1ike57xST(ck8DUvRqXWkeC8KXBSki_0, item.Point.U));
					list3.Add((pr1w1MRq7RDcLucCKXMR == null) ? new IcOd2hRg91XBAsQyTobm(item.Point.U, item.Reference, bool_1: false, 0.0 - item.Point.V) : new IcOd2hRg91XBAsQyTobm(pr1w1MRq7RDcLucCKXMR.Point.U, pr1w1MRq7RDcLucCKXMR.Reference, bool_1: false, 0.0 - pr1w1MRq7RDcLucCKXMR.Point.V));
				}
				List<IcOd2hRg91XBAsQyTobm> list4 = vBciorHIBDY(list3);
				Tuple<double, double> tuple = gkxikl0LHUB(viewSection_0, bounds);
				double num4 = Math.Max(Math.Max(bounds.MaxV, tuple.Item2), I1wikVaROpk(ck8DUvRqXWkeC8KXBSki_0, bounds.MinU, bounds.MaxU));
				double num5 = num4 + num2;
				double num6 = num5 + num3;
				double num7 = EV3ikMPH8h9(viewSection_0, cC5kvLRO5E0ErtmCTFPJ2);
				if (!double.IsNaN(num7))
				{
					double num8 = num7 - fGwiow2DAQH(3.5, int_);
					if (num6 > num8)
					{
						num6 = Math.Max(num8, num4 + fGwiow2DAQH(3.0, int_) + num3);
						num5 = num6 - num3;
					}
				}
				if (list4.Count < 2)
				{
					stairAnnotationResult_0.Warnings.Add("dim phân đoạn trên: không đủ reference.");
				}
				else
				{
					kIvio2BGEro(viewSection_0, dimensionType, bool_0: true, list4, num5, "dim phân đoạn trên", stairAnnotationResult_0);
					if (list4.Count >= 3)
					{
						kIvio2BGEro(viewSection_0, dimensionType, bool_0: true, new List<IcOd2hRg91XBAsQyTobm>
						{
							list4.First(),
							list4.Last()
						}, num6, "dim tổng phía trên", stairAnnotationResult_0);
					}
				}
				List<IcOd2hRg91XBAsQyTobm> list5 = new List<IcOd2hRg91XBAsQyTobm>();
				list5.AddRange(list2.Select((Tuple<double, Reference> item) => new IcOd2hRg91XBAsQyTobm(item.Item1, item.Item2, bool_1: true, 0.0)));
				list5.AddRange(from vertex in list.Where(predicate)
					select new IcOd2hRg91XBAsQyTobm(vertex.Point.U, vertex.Reference, bool_1: false, vertex.Point.V));
				List<IcOd2hRg91XBAsQyTobm> list6 = vBciorHIBDY(list5);
				if (list6.Count >= 2)
				{
					kIvio2BGEro(viewSection_0, dimensionType, bool_0: true, list6, Math.Min(Math.Min(bounds.MinV, tuple.Item1), PdPiksG07xY(ck8DUvRqXWkeC8KXBSki_0, bounds.MinU, bounds.MaxU)) - num2 - (stairSectionAnnotationSettings_0.AddRebarTags ? fGwiow2DAQH(12.0, int_) : 0.0), "dim phân đoạn dưới", stairAnnotationResult_0);
				}
				double num9 = num - fGwiow2DAQH(6.0, int_);
				double double_ = num9 - num3;
				CiTikLDc4S5(viewSection_0, ck8DUvRqXWkeC8KXBSki_0, list, out var nXGr68RgyE5hFni8E4iy_, out var nXGr68RgyE5hFni8E4iy_2);
				List<IcOd2hRg91XBAsQyTobm> list7 = vBciorHIBDY(new IcOd2hRg91XBAsQyTobm[4]
				{
					nXGr68RgyE5hFni8E4iy_?.SurfaceRef,
					nXGr68RgyE5hFni8E4iy_?.BottomRef,
					nXGr68RgyE5hFni8E4iy_2?.SurfaceRef,
					nXGr68RgyE5hFni8E4iy_2?.BottomRef
				}.Where((IcOd2hRg91XBAsQyTobm item) => item != null).ToList());
				if (list7.Count >= 2)
				{
					kIvio2BGEro(viewSection_0, dimensionType, bool_0: false, list7, num9, "dim phân đoạn đứng", stairAnnotationResult_0);
				}
				IcOd2hRg91XBAsQyTobm icOd2hRg91XBAsQyTobm = nXGr68RgyE5hFni8E4iy_?.SurfaceRef;
				IcOd2hRg91XBAsQyTobm icOd2hRg91XBAsQyTobm2 = nXGr68RgyE5hFni8E4iy_2?.SurfaceRef;
				if (icOd2hRg91XBAsQyTobm != null && icOd2hRg91XBAsQyTobm2 != null && !(Math.Abs(icOd2hRg91XBAsQyTobm.Coord - icOd2hRg91XBAsQyTobm2.Coord) <= TrlioGF4xTn(50.0)) && list7.Count >= 3)
				{
					kIvio2BGEro(viewSection_0, dimensionType, bool_0: false, new List<IcOd2hRg91XBAsQyTobm> { icOd2hRg91XBAsQyTobm2, icOd2hRg91XBAsQyTobm }, double_, "dim tổng chênh cao chiếu nghỉ", stairAnnotationResult_0);
				}
				ReAio0YHA3G(viewSection_0, dimensionType, ck8DUvRqXWkeC8KXBSki_0, list, YCuRE6FNrD2, cC5kvLRO5E0ErtmCTFPJ2, stairAnnotationResult_0);
			}
			if (stairSectionAnnotationSettings_0.AddStepDimensions)
			{
				stairAnnotationResult_0.Warnings.Add("Đã bỏ dim mặt bậc/cổ bậc vì chỉ cho phép reference HT_Stair_ConcreteSlab.");
			}
			return num;
		}
		stairAnnotationResult_0.Warnings.Add("Chưa chọn Dimension Type.");
		return num;
	}

	private List<IcOd2hRg91XBAsQyTobm> vBciorHIBDY(IEnumerable<IcOd2hRg91XBAsQyTobm> ienumerable_0)
	{
		List<IcOd2hRg91XBAsQyTobm> list = new List<IcOd2hRg91XBAsQyTobm>();
		HashSet<string> hashSet = new HashSet<string>();
		double num = TrlioGF4xTn(15.0);
		foreach (IcOd2hRg91XBAsQyTobm item2 in from icOd2hRg91XBAsQyTobm in ienumerable_0
			where icOd2hRg91XBAsQyTobm?.Reference != null
			orderby icOd2hRg91XBAsQyTobm.Coord, icOd2hRg91XBAsQyTobm.IsGrid descending, icOd2hRg91XBAsQyTobm.SortKey
			select icOd2hRg91XBAsQyTobm)
		{
			string item;
			try
			{
				item = item2.Reference.ConvertToStableRepresentation(qV2ikvCc1yK);
			}
			catch
			{
				continue;
			}
			if (!hashSet.Contains(item) && (list.Count <= 0 || !(Math.Abs(item2.Coord - list[list.Count - 1].Coord) < num)))
			{
				hashSet.Add(item);
				list.Add(item2);
			}
		}
		return list;
	}

	private static IcOd2hRg91XBAsQyTobm HtfioXtwljm(ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, IList<Pr1w1MRq7RDcLucCKXMR> ilist_0, double double_0)
	{
		if (double.IsNaN(double_0) || double.IsInfinity(double_0))
		{
			return null;
		}
		double mTOREu3w3X0 = TrlioGF4xTn(3.0);
		Pr1w1MRq7RDcLucCKXMR pr1w1MRq7RDcLucCKXMR = (from item in ilist_0
			where Math.Abs(item.Point.V - double_0) <= mTOREu3w3X0
			orderby item.Point.U
			select item).FirstOrDefault();
		if (pr1w1MRq7RDcLucCKXMR == null)
		{
			OBwbo3Rqatg8DlGA9lrn oBwbo3Rqatg8DlGA9lrn = (from item in ck8DUvRqXWkeC8KXBSki_0.HorizontalEdges
				where item.Reference != null && Math.Abs(item.CenterV - double_0) <= mTOREu3w3X0
				orderby Math.Min(item.First.U, item.Second.U)
				select item).FirstOrDefault();
			if (oBwbo3Rqatg8DlGA9lrn == null)
			{
				return null;
			}
			return new IcOd2hRg91XBAsQyTobm(oBwbo3Rqatg8DlGA9lrn.CenterV, oBwbo3Rqatg8DlGA9lrn.Reference, bool_1: false, Math.Min(oBwbo3Rqatg8DlGA9lrn.First.U, oBwbo3Rqatg8DlGA9lrn.Second.U));
		}
		return new IcOd2hRg91XBAsQyTobm(pr1w1MRq7RDcLucCKXMR.Point.V, pr1w1MRq7RDcLucCKXMR.Reference, bool_1: false, pr1w1MRq7RDcLucCKXMR.Point.U);
	}

	private void ReAio0YHA3G(ViewSection viewSection_0, DimensionType dimensionType_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, IList<Pr1w1MRq7RDcLucCKXMR> ilist_0, IList<OBwbo3Rqatg8DlGA9lrn> ilist_1, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0, StairAnnotationResult stairAnnotationResult_0)
	{
		double iuWREOe5ao8 = TrlioGF4xTn(5.0);
		DDaa14RqttpvkAjgPbTe fvdRE7LXALc = ck8DUvRqXWkeC8KXBSki_0.Bounds;
		List<OBwbo3Rqatg8DlGA9lrn> source = ck8DUvRqXWkeC8KXBSki_0.ConcreteEdges.Where((OBwbo3Rqatg8DlGA9lrn edge) => !edge.IsHorizontal && !edge.IsVertical && Math.Abs(edge.Second.U - edge.First.U) > TrlioGF4xTn(100.0)).ToList();
		List<double> list = new List<double>();
		foreach (OBwbo3Rqatg8DlGA9lrn item in from edge in ilist_1
			where !(edge.CenterU <= fvdRE7LXALc.MinU + TrlioGF4xTn(50.0)) && edge.CenterU < fvdRE7LXALc.MaxU - TrlioGF4xTn(50.0) && Math.Abs(edge.Second.V - edge.First.V) >= TrlioGF4xTn(150.0)
			orderby Math.Min(edge.First.V, edge.Second.V)
			select edge)
		{
			double zRgRE4TKVPt = item.CenterU;
			if ((cC5kvLRO5E0ErtmCTFPJ_0.GridLeft != null && Math.Abs(zRgRE4TKVPt - cC5kvLRO5E0ErtmCTFPJ_0.U_GridLeft) < TrlioGF4xTn(50.0)) || (cC5kvLRO5E0ErtmCTFPJ_0.GridRight != null && Math.Abs(zRgRE4TKVPt - cC5kvLRO5E0ErtmCTFPJ_0.U_GridRight) < TrlioGF4xTn(50.0)) || list.Any((double item) => Math.Abs(item - zRgRE4TKVPt) < TrlioGF4xTn(150.0)))
			{
				continue;
			}
			double cOHREopU56M = Math.Max(item.First.V, item.Second.V);
			double Cv2REk3ViSh = Math.Min(item.First.V, item.Second.V);
			if (source.Any((OBwbo3Rqatg8DlGA9lrn slope) =>
			{
				if (!(Math.Abs(slope.First.U - zRgRE4TKVPt) > iuWREOe5ao8) && !(Math.Abs(slope.First.V - cOHREopU56M) > iuWREOe5ao8))
				{
					return true;
				}
				return !(Math.Abs(slope.Second.U - zRgRE4TKVPt) > iuWREOe5ao8) && Math.Abs(slope.Second.V - cOHREopU56M) <= iuWREOe5ao8;
			}))
			{
				Pr1w1MRq7RDcLucCKXMR pr1w1MRq7RDcLucCKXMR = ilist_0.Where((Pr1w1MRq7RDcLucCKXMR item) => !(Math.Abs(item.Point.U - zRgRE4TKVPt) > iuWREOe5ao8) && Math.Abs(item.Point.V - cOHREopU56M) <= iuWREOe5ao8).FirstOrDefault();
				Pr1w1MRq7RDcLucCKXMR pr1w1MRq7RDcLucCKXMR2 = ilist_0.Where((Pr1w1MRq7RDcLucCKXMR item) => !(Math.Abs(item.Point.U - zRgRE4TKVPt) > iuWREOe5ao8) && Math.Abs(item.Point.V - Cv2REk3ViSh) <= iuWREOe5ao8).FirstOrDefault();
				if (pr1w1MRq7RDcLucCKXMR != null && pr1w1MRq7RDcLucCKXMR2 != null)
				{
					list.Add(zRgRE4TKVPt);
					double double_ = zRgRE4TKVPt - fGwiow2DAQH(5.0, viewSection_0.Scale);
					kIvio2BGEro(viewSection_0, dimensionType_0, bool_0: false, new List<IcOd2hRg91XBAsQyTobm>
					{
						new IcOd2hRg91XBAsQyTobm(Cv2REk3ViSh, pr1w1MRq7RDcLucCKXMR2.Reference, bool_1: false, 0.0),
						new IcOd2hRg91XBAsQyTobm(cOHREopU56M, pr1w1MRq7RDcLucCKXMR.Reference, bool_1: false, 0.0)
					}, double_, "dim đoạn tường rơi", stairAnnotationResult_0);
				}
			}
		}
	}

	private void kIvio2BGEro(View view_0, DimensionType dimensionType_0, bool bool_0, IList<IcOd2hRg91XBAsQyTobm> ilist_0, double double_0, string string_0, StairAnnotationResult stairAnnotationResult_0)
	{
		if (ilist_0 == null || ilist_0.Count < 2)
		{
			return;
		}
		try
		{
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (IcOd2hRg91XBAsQyTobm item in ilist_0)
			{
				referenceArray.Append(item.Reference);
			}
			double coord = ilist_0.First().Coord;
			double coord2 = ilist_0.Last().Coord;
			XYZ xYZ = ((!bool_0) ? TUnioBtAQxO(view_0, double_0, coord) : TUnioBtAQxO(view_0, coord, double_0));
			XYZ xYZ2 = ((!bool_0) ? TUnioBtAQxO(view_0, double_0, coord2) : TUnioBtAQxO(view_0, coord2, double_0));
			if (!(xYZ.DistanceTo(xYZ2) >= TrlioGF4xTn(5.0)))
			{
				return;
			}
			using (SubTransaction subTransaction = new SubTransaction(qV2ikvCc1yK))
			{
				subTransaction.Start();
				Dimension dimension = qV2ikvCc1yK.Create.NewDimension(view_0, Line.CreateBound(xYZ, xYZ2), referenceArray, dimensionType_0);
				if (dimension == null)
				{
					subTransaction.RollBack();
					stairAnnotationResult_0.Warnings.Add(string_0 + ": Revit không tạo được dim.");
					return;
				}
				qV2ikvCc1yK.Regenerate();
				XYZ source = ((!bool_0) ? view_0.UpDirection : view_0.RightDirection);
				Line line = dimension.Curve as Line;
				bool flag = line != null && Math.Abs(line.Direction.Normalize().DotProduct(source)) > 0.999;
				bool flag2 = false;
				try
				{
					if (dimension.NumberOfSegments <= 1)
					{
						if (dimension.Value.GetValueOrDefault() < TrlioGF4xTn(1.0))
						{
							flag2 = true;
						}
					}
					else
					{
						foreach (DimensionSegment segment in dimension.Segments)
						{
							if (segment.Value.GetValueOrDefault() < TrlioGF4xTn(1.0))
							{
								flag2 = true;
							}
						}
					}
				}
				catch
				{
				}
				if (!flag | flag2)
				{
					subTransaction.RollBack();
					stairAnnotationResult_0.Warnings.Add(string_0 + ": reference không song song/trùng nhau, đã bỏ.");
					Log("DIM2 rejected label=" + string_0 + " aligned=" + flag + " zero=" + flag2);
					return;
				}
				subTransaction.Commit();
			}
			stairAnnotationResult_0.DimensionCount++;
			int int_ = Math.Max(1, view_0.Scale);
			double num = fGwiow2DAQH(3.5, int_);
			double num2 = fGwiow2DAQH(1.0, int_);
			CB6ikGsHEN4.Add((!bool_0) ? new rmoUMZRgU8jeOApC3nFM(double_0 - num, double_0 + num2, coord, coord2) : new rmoUMZRgU8jeOApC3nFM(coord, coord2, double_0 - num2, double_0 + num));
			Log(string.Format(CultureInfo.InvariantCulture, "DIM2 label={0} refs={1} line={2:F3} span=[{3:F3},{4:F3}]", string_0, ilist_0.Count, double_0, coord, coord2));
		}
		catch (Exception ex)
		{
			stairAnnotationResult_0.Warnings.Add(string_0 + ": " + ex.Message);
		}
	}

	private void HdpiofhfEnM(ViewSection viewSection_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, StairSectionAnnotationSettings stairSectionAnnotationSettings_0, double double_0, StairAnnotationResult stairAnnotationResult_0)
	{
		if (!(qV2ikvCc1yK.GetElement(stairSectionAnnotationSettings_0.SpotElevationTypeId) is SpotDimensionType spotDimensionType))
		{
			stairAnnotationResult_0.Warnings.Add("Chưa chọn Spot Elevation Type.");
			return;
		}
		int int_ = Math.Max(1, viewSection_0.Scale);
		double num = double_0 - fGwiow2DAQH(15.0, int_);
		List<Pr1w1MRq7RDcLucCKXMR> ilist_ = ck8DUvRqXWkeC8KXBSki_0.PointReferences.Where((Pr1w1MRq7RDcLucCKXMR item) => !item.IsStep && item.Reference != null).ToList();
		CiTikLDc4S5(viewSection_0, ck8DUvRqXWkeC8KXBSki_0, ilist_, out var nXGr68RgyE5hFni8E4iy_, out var nXGr68RgyE5hFni8E4iy_2);
		List<nXGr68RgyE5hFni8E4iy> list = new nXGr68RgyE5hFni8E4iy[2] { nXGr68RgyE5hFni8E4iy_, nXGr68RgyE5hFni8E4iy_2 }.Where((nXGr68RgyE5hFni8E4iy item) => item != null && !item.FromLevel && item.SurfaceEdge != null).ToList();
		if (list.Count == 0)
		{
			stairAnnotationResult_0.Warnings.Add("ghi cao độ: không tìm thấy mặt chiếu nghỉ.");
		}
		foreach (nXGr68RgyE5hFni8E4iy item in list)
		{
			double SGwREYGqgC0 = item.V;
			OBwbo3Rqatg8DlGA9lrn oBwbo3Rqatg8DlGA9lrn = (from e in ck8DUvRqXWkeC8KXBSki_0.HorizontalEdges
				where e.Reference != null && Math.Abs(e.CenterV - SGwREYGqgC0) <= TrlioGF4xTn(5.0)
				orderby Math.Min(e.First.U, e.Second.U)
				select e).FirstOrDefault() ?? item.SurfaceEdge;
			double double_1 = Math.Min(oBwbo3Rqatg8DlGA9lrn.First.U, oBwbo3Rqatg8DlGA9lrn.Second.U) + TrlioGF4xTn(5.0);
			XYZ xYZ = TUnioBtAQxO(viewSection_0, double_1, oBwbo3Rqatg8DlGA9lrn.CenterV);
			XYZ bend = TUnioBtAQxO(viewSection_0, num + fGwiow2DAQH(1.0, int_), oBwbo3Rqatg8DlGA9lrn.CenterV);
			XYZ end = TUnioBtAQxO(viewSection_0, num, oBwbo3Rqatg8DlGA9lrn.CenterV);
			try
			{
				SpotDimension spotDimension = qV2ikvCc1yK.Create.NewSpotElevation(viewSection_0, oBwbo3Rqatg8DlGA9lrn.Reference, xYZ, bend, end, xYZ, hasLeader: true);
				if (spotDimension != null)
				{
					spotDimension.SpotDimensionType = spotDimensionType;
					stairAnnotationResult_0.SpotElevationCount++;
					qV2ikvCc1yK.Regenerate();
					CB6ikGsHEN4.Add(new rmoUMZRgU8jeOApC3nFM(num - fGwiow2DAQH(12.0, int_), num + fGwiow2DAQH(4.0, int_), oBwbo3Rqatg8DlGA9lrn.CenterV - fGwiow2DAQH(1.0, int_), oBwbo3Rqatg8DlGA9lrn.CenterV + fGwiow2DAQH(6.0, int_)));
				}
			}
			catch (Exception ex)
			{
				stairAnnotationResult_0.Warnings.Add("ghi cao độ: " + ex.Message);
			}
		}
	}

	private void L0RioIElAZu(ViewSection viewSection_0, IEnumerable<Rebar> ienumerable_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0, StairSectionAnnotationSettings stairSectionAnnotationSettings_0, StairAnnotationResult stairAnnotationResult_0)
	{
		if (qV2ikvCc1yK.GetElement(stairSectionAnnotationSettings_0.RebarTagTypeId) is FamilySymbol familySymbol)
		{
			if (!familySymbol.IsActive)
			{
				familySymbol.Activate();
				qV2ikvCc1yK.Regenerate();
			}
			List<Rebar> list = ienumerable_0.ToList();
			cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_ = yjUi42YQiAo(viewSection_0, ck8DUvRqXWkeC8KXBSki_0, list, stairSectionAnnotationSettings_0);
			HashSet<long> ipaR4Vbobmc = R76ioJ0D4b2(viewSection_0);
			List<Rebar> list2 = list.Where((Rebar rebar) => !ipaR4Vbobmc.Contains(rebar.Id.bqynAg4Pog4())).ToList();
			if (list2.Count != 0)
			{
				int int_ = Math.Max(1, viewSection_0.Scale);
				double double_ = fGwiow2DAQH(5.0, int_);
				List<MWhfD8RgZkY7truBCJIj> dFpR4HQ5brG = new List<MWhfD8RgZkY7truBCJIj>();
				List<double> list3 = new List<double>();
				foreach (IGrouping<string, Rebar> item in list2.Where((Rebar rebar) => !GEIioyaFNrD(viewSection_0, rebar)).GroupBy(dtLioROyUas, StringComparer.OrdinalIgnoreCase))
				{
					MWhfD8RgZkY7truBCJIj mWhfD8RgZkY7truBCJIj = qn9io8lYGDU(viewSection_0, item.ToList(), ck8DUvRqXWkeC8KXBSki_0, list3, double_);
					if (mWhfD8RgZkY7truBCJIj != null)
					{
						dFpR4HQ5brG.Add(mWhfD8RgZkY7truBCJIj);
						list3.Add(mWhfD8RgZkY7truBCJIj.ElbowU);
					}
					else
					{
						stairAnnotationResult_0.Warnings.Add("tag số " + item.Key + ": không lấy được vị trí thanh.");
					}
				}
				foreach (IGrouping<string, Rebar> item2 in list2.Where((Rebar rebar) => GEIioyaFNrD(viewSection_0, rebar)).GroupBy(dtLioROyUas, StringComparer.OrdinalIgnoreCase))
				{
					MWhfD8RgZkY7truBCJIj mWhfD8RgZkY7truBCJIj2 = nYaio1W48IT(viewSection_0, item2.ToList(), ck8DUvRqXWkeC8KXBSki_0, cC5kvLRO5E0ErtmCTFPJ_, list3, double_);
					if (mWhfD8RgZkY7truBCJIj2 != null)
					{
						dFpR4HQ5brG.Add(mWhfD8RgZkY7truBCJIj2);
						list3.Add(mWhfD8RgZkY7truBCJIj2.ElbowU);
					}
					else
					{
						stairAnnotationResult_0.Warnings.Add("tag thép phân bố số " + item2.Key + ": không lấy được vị trí.");
					}
				}
				DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_1 = WuNioAk1nyn(viewSection_0, ddaa14RqttpvkAjgPbTe_0);
				SgbiokcIU5t(viewSection_0, dFpR4HQ5brG, cC5kvLRO5E0ErtmCTFPJ_);
				QWkikQAEROk.Clear();
				Y4bikw3c8vI.Clear();
				Y4bikw3c8vI.AddRange(dFpR4HQ5brG);
				{
					foreach (MWhfD8RgZkY7truBCJIj item3 in from item in dFpR4HQ5brG
						orderby item.Above descending, item.IsDistribution descending, (!string.IsNullOrEmpty(item.GroupId)) ? GhXioFNm3U5(dFpR4HQ5brG, item.GroupId) : item.ElbowU, item.GroupOrder
						select item)
					{
						Y4bikw3c8vI.Remove(item3);
						Fv4iog0RHgd(viewSection_0, familySymbol, item3, ck8DUvRqXWkeC8KXBSki_0, ddaa14RqttpvkAjgPbTe_1, stairAnnotationResult_0);
					}
					return;
				}
			}
			stairAnnotationResult_0.Warnings.Add("Các thanh thép đã có tag hoặc không còn thép hợp lệ trong View.");
		}
		else
		{
			stairAnnotationResult_0.Warnings.Add("Chưa chọn Rebar Tag Type.");
		}
	}

	private bool GEIioyaFNrD(View view_0, Rebar rebar_0)
	{
		string text = I10ioPre47c(rebar_0);
		if (text.IndexOf("_Dist", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("LandingDist", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (text.IndexOf("_Main", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_STIR", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_LANDING_", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_BOT_FLIGHT", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_TOP_FLIGHT", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_TOP_LEFT", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_TOP_RIGHT", StringComparison.OrdinalIgnoreCase) >= 0 || E4Vio3HBtqZ(text))
		{
			return false;
		}
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			jYmUGKRq996guvMsHeYM jYmUGKRq996guvMsHeYM2 = ((centerlineCurves != null && centerlineCurves.Count != 0) ? zKfioUP90YZ(view_0, 0, centerlineCurves) : null);
			return jYmUGKRq996guvMsHeYM2 != null && jYmUGKRq996guvMsHeYM2.DepthAlignment >= 0.65 && jYmUGKRq996guvMsHeYM2.ProjectedSpan <= TrlioGF4xTn(500.0);
		}
		catch
		{
			return false;
		}
	}

	private static List<pX9cnQRg0BZysaIIWDFk> bR9ioS63Onl(View view_0, Rebar rebar_0)
	{
		List<pX9cnQRg0BZysaIIWDFk> list = e9cioW1fc4c(view_0, rebar_0, bool_0: true);
		if (list.Count > 0)
		{
			return list;
		}
		return e9cioW1fc4c(view_0, rebar_0, bool_0: false);
	}

	private static List<pX9cnQRg0BZysaIIWDFk> e9cioW1fc4c(View view_0, Rebar rebar_0, bool bool_0)
	{
		List<pX9cnQRg0BZysaIIWDFk> list = new List<pX9cnQRg0BZysaIIWDFk>();
		int num = Math.Max(1, rebar_0.NumberOfBarPositions);
		IList<Curve> list2 = null;
		Transform transform = null;
		RebarShapeDrivenAccessor rebarShapeDrivenAccessor = null;
		try
		{
			list2 = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
		}
		catch
		{
		}
		try
		{
			rebarShapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
			transform = rebarShapeDrivenAccessor?.GetBarPositionTransform(0);
		}
		catch
		{
			rebarShapeDrivenAccessor = null;
		}
		for (int i = 0; i < num; i++)
		{
			if (bool_0 && !dlyioN5XF02(rebar_0, view_0, i))
			{
				continue;
			}
			if (!bool_0)
			{
				bool flag = true;
				try
				{
					flag = rebar_0.DoesBarExistAtPosition(i);
				}
				catch
				{
				}
				if (!flag)
				{
					continue;
				}
			}
			try
			{
				IList<Curve> list3 = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, i);
				if (list3 == null || list3.Count == 0)
				{
					continue;
				}
				if (i > 0 && rebarShapeDrivenAccessor != null && transform != null && list2 != null && list2.Count > 0 && list3[0].GetEndPoint(0).DistanceTo(list2[0].GetEndPoint(0)) < TrlioGF4xTn(1.0))
				{
					Transform c4XR4eUQSlS = rebarShapeDrivenAccessor.GetBarPositionTransform(i).Multiply(transform.Inverse);
					list3 = list2.Select((Curve curve) => curve.CreateTransformed(c4XR4eUQSlS)).ToList();
				}
				jYmUGKRq996guvMsHeYM jYmUGKRq996guvMsHeYM2 = zKfioUP90YZ(view_0, i, list3);
				if (jYmUGKRq996guvMsHeYM2 != null)
				{
					list.Add(new pX9cnQRg0BZysaIIWDFk(rebar_0, i, jYmUGKRq996guvMsHeYM2));
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private MWhfD8RgZkY7truBCJIj qn9io8lYGDU(View view_0, IList<Rebar> ilist_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, IList<double> ilist_1, double double_0)
	{
		pX9cnQRg0BZysaIIWDFk pX9cnQRg0BZysaIIWDFk2 = null;
		List<TJVViqRqY6c75MsWs1N1> list = null;
		Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> tuple = null;
		double num = 0.0;
		foreach (Rebar item in ilist_0)
		{
			List<pX9cnQRg0BZysaIIWDFk> list2 = bR9ioS63Onl(view_0, item);
			pX9cnQRg0BZysaIIWDFk pX9cnQRg0BZysaIIWDFk3 = list2.OrderBy((pX9cnQRg0BZysaIIWDFk item) => item.Projection.ViewDistance).FirstOrDefault();
			Log("TAG2 plan rebar=" + item.Id.bqynAg4Pog4() + " no=" + dtLioROyUas(item) + " positions=" + list2.Count + " visible0=" + dlyioN5XF02(item, view_0, 0) + ((pX9cnQRg0BZysaIIWDFk3 != null) ? string.Format(CultureInfo.InvariantCulture, " idx={0} u=[{1:F3},{2:F3}] v=[{3:F3},{4:F3}] segs={5}", pX9cnQRg0BZysaIIWDFk3.Index, pX9cnQRg0BZysaIIWDFk3.Projection.MinU, pX9cnQRg0BZysaIIWDFk3.Projection.MaxU, pX9cnQRg0BZysaIIWDFk3.Projection.MinV, pX9cnQRg0BZysaIIWDFk3.Projection.MaxV, pX9cnQRg0BZysaIIWDFk3.Projection.Segments.Count) : ""));
			if (pX9cnQRg0BZysaIIWDFk3 == null)
			{
				continue;
			}
			bool bool_ = E4Vio3HBtqZ(I10ioPre47c(item));
			if (pX9cnQRg0BZysaIIWDFk3.Projection.MaxU - pX9cnQRg0BZysaIIWDFk3.Projection.MinU < TrlioGF4xTn(60.0))
			{
				continue;
			}
			foreach (Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> item2 in V3tiooVjrwE(pX9cnQRg0BZysaIIWDFk3.Projection.Segments))
			{
				double num2 = KZViotwA0em(item2);
				if (!(num2 >= TrlioGF4xTn(30.0)))
				{
					continue;
				}
				List<TJVViqRqY6c75MsWs1N1> list3 = new List<TJVViqRqY6c75MsWs1N1>();
				for (int num3 = 1; num3 < 20; num3++)
				{
					TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N = pP9iozbvt79(item2.Item1, item2.Item2, (double)num3 / 20.0);
					if (HhMik9T2YHE(ck8DUvRqXWkeC8KXBSki_0, tJVViqRqY6c75MsWs1N, bool_))
					{
						list3.Add(tJVViqRqY6c75MsWs1N);
					}
				}
				Log(string.Format(CultureInfo.InvariantCulture, "TAG2   seg ({0:F3},{1:F3})-({2:F3},{3:F3}) inside={4} top={5:F3} bot={6:F3}", item2.Item1.U, item2.Item1.V, item2.Item2.U, item2.Item2.V, list3.Count, ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu((item2.Item1.U + item2.Item2.U) * 0.5), ck8DUvRqXWkeC8KXBSki_0.sSFRqy4tWdx((item2.Item1.U + item2.Item2.U) * 0.5)));
				if (list3.Count != 0)
				{
					bool flag = Math.Abs(item2.Item2.U - item2.Item1.U) < Math.Abs(item2.Item2.V - item2.Item1.V) * 0.6;
					double num4 = num2 * (double)list3.Count / 19.0 * ((!flag) ? 1.0 : 0.25);
					if (num4 > num)
					{
						num = num4;
						pX9cnQRg0BZysaIIWDFk2 = pX9cnQRg0BZysaIIWDFk3;
						list = list3;
						tuple = item2;
					}
				}
			}
		}
		if (pX9cnQRg0BZysaIIWDFk2 == null || list == null || list.Count == 0)
		{
			return J5Oio5gmZto(view_0, ilist_0, ck8DUvRqXWkeC8KXBSki_0, ilist_1, double_0);
		}
		double FR4R4jMoCpw = (list.Min((TJVViqRqY6c75MsWs1N1 point) => point.U) + list.Max((TJVViqRqY6c75MsWs1N1 point) => point.U)) * 0.5;
		TJVViqRqY6c75MsWs1N1 ODlR4TRvscN = list.OrderBy((TJVViqRqY6c75MsWs1N1 point) => Math.Abs(point.U - FR4R4jMoCpw)).FirstOrDefault((TJVViqRqY6c75MsWs1N1 point) => ilist_1.All((double u) => Math.Abs(u - point.U) >= double_0)) ?? list.OrderBy((TJVViqRqY6c75MsWs1N1 point) => Math.Abs(point.U - FR4R4jMoCpw)).First();
		MWhfD8RgZkY7truBCJIj mWhfD8RgZkY7truBCJIj = new MWhfD8RgZkY7truBCJIj
		{
			Key = dtLioROyUas(pX9cnQRg0BZysaIIWDFk2.Rebar),
			Above = false,
			IsDistribution = false,
			ElbowU = ODlR4TRvscN.U
		};
		kWTioYEuDLM(mWhfD8RgZkY7truBCJIj, tuple.Item2.U - tuple.Item1.U, tuple.Item2.V - tuple.Item1.V);
		mWhfD8RgZkY7truBCJIj.Anchors.Add(ODlR4TRvscN);
		mWhfD8RgZkY7truBCJIj.Anchors.AddRange(from point in list
			where Math.Abs(point.U - ODlR4TRvscN.U) > TrlioGF4xTn(20.0)
			orderby Math.Abs(point.U - ODlR4TRvscN.U)
			select point);
		mWhfD8RgZkY7truBCJIj.Rebars.Add(pX9cnQRg0BZysaIIWDFk2.Rebar);
		Reference reference_ = Pbuioq95rGt(pX9cnQRg0BZysaIIWDFk2.Rebar, pX9cnQRg0BZysaIIWDFk2.Index);
		mWhfD8RgZkY7truBCJIj.Targets.Add(new DjrA7rRgclLUywAwbh0b(reference_, ODlR4TRvscN));
		NcCio7bQBgT(mWhfD8RgZkY7truBCJIj, pX9cnQRg0BZysaIIWDFk2.Rebar, pX9cnQRg0BZysaIIWDFk2.Index);
		return mWhfD8RgZkY7truBCJIj;
	}

	private MWhfD8RgZkY7truBCJIj J5Oio5gmZto(View view_0, IList<Rebar> ilist_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, IList<double> ilist_1, double double_0)
	{
		List<Tuple<pX9cnQRg0BZysaIIWDFk, TJVViqRqY6c75MsWs1N1>> list = new List<Tuple<pX9cnQRg0BZysaIIWDFk, TJVViqRqY6c75MsWs1N1>>();
		foreach (Rebar item in ilist_0)
		{
			bool bool_ = E4Vio3HBtqZ(I10ioPre47c(item));
			foreach (pX9cnQRg0BZysaIIWDFk item2 in e9cioW1fc4c(view_0, item, bool_0: false))
			{
				TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N = FtriouRa00i(item2.Projection, ck8DUvRqXWkeC8KXBSki_0, bool_);
				if (tJVViqRqY6c75MsWs1N != null)
				{
					list.Add(Tuple.Create(item2, tJVViqRqY6c75MsWs1N));
				}
			}
		}
		Log("TAG2 dot plan no=" + ((ilist_0.Count <= 0) ? "?" : dtLioROyUas(ilist_0[0])) + " dots=" + list.Count + " u=[" + string.Join(",", list.Select((Tuple<pX9cnQRg0BZysaIIWDFk, TJVViqRqY6c75MsWs1N1> item) => item.Item2.U.ToString("F2", CultureInfo.InvariantCulture))) + "]");
		if (list.Count != 0)
		{
			List<double> list2 = (from item in list
				select item.Item2.U into u
				orderby u
				select u).ToList();
			double ukQRanpxWEC = list2[list2.Count / 2];
			Tuple<pX9cnQRg0BZysaIIWDFk, TJVViqRqY6c75MsWs1N1> TrERaUnbKgn = list.OrderBy((Tuple<pX9cnQRg0BZysaIIWDFk, TJVViqRqY6c75MsWs1N1> item) => Math.Abs(item.Item2.U - ukQRanpxWEC)).FirstOrDefault((Tuple<pX9cnQRg0BZysaIIWDFk, TJVViqRqY6c75MsWs1N1> item) => ilist_1.All((double u) => Math.Abs(u - item.Item2.U) >= double_0)) ?? list.OrderBy((Tuple<pX9cnQRg0BZysaIIWDFk, TJVViqRqY6c75MsWs1N1> item) => Math.Abs(item.Item2.U - ukQRanpxWEC)).First();
			TJVViqRqY6c75MsWs1N1 RXxRaLcWO8L = TrERaUnbKgn.Item2;
			string string_ = I10ioPre47c(TrERaUnbKgn.Item1.Rebar);
			bool above = !E4Vio3HBtqZ(string_) || !lxGioZ3c4ZC(string_, out var bool_2) || bool_2;
			MWhfD8RgZkY7truBCJIj mWhfD8RgZkY7truBCJIj = new MWhfD8RgZkY7truBCJIj
			{
				Key = dtLioROyUas(TrERaUnbKgn.Item1.Rebar),
				Above = above,
				IsDot = true,
				IsDistribution = false,
				ElbowU = RXxRaLcWO8L.U
			};
			Tuple<double, double> tuple = Y9uiodw5mZV(ck8DUvRqXWkeC8KXBSki_0, RXxRaLcWO8L.U);
			kWTioYEuDLM(mWhfD8RgZkY7truBCJIj, tuple.Item1, tuple.Item2);
			mWhfD8RgZkY7truBCJIj.Anchors.Add(RXxRaLcWO8L);
			mWhfD8RgZkY7truBCJIj.Anchors.AddRange(from item in list
				where item.Item1.Rebar.Id == TrERaUnbKgn.Item1.Rebar.Id && Math.Abs(item.Item2.U - RXxRaLcWO8L.U) > TrlioGF4xTn(20.0)
				select item.Item2 into point
				orderby Math.Abs(point.U - RXxRaLcWO8L.U)
				select point);
			mWhfD8RgZkY7truBCJIj.Rebars.Add(TrERaUnbKgn.Item1.Rebar);
			mWhfD8RgZkY7truBCJIj.Targets.Add(new DjrA7rRgclLUywAwbh0b(Pbuioq95rGt(TrERaUnbKgn.Item1.Rebar, TrERaUnbKgn.Item1.Index), RXxRaLcWO8L));
			NcCio7bQBgT(mWhfD8RgZkY7truBCJIj, TrERaUnbKgn.Item1.Rebar, TrERaUnbKgn.Item1.Index);
			return mWhfD8RgZkY7truBCJIj;
		}
		return null;
	}

	private static TJVViqRqY6c75MsWs1N1 FtriouRa00i(jYmUGKRq996guvMsHeYM jYmUGKRq996guvMsHeYM_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, bool bool_0 = false)
	{
		if (jYmUGKRq996guvMsHeYM_0 == null || jYmUGKRq996guvMsHeYM_0.Points.Count == 0)
		{
			return null;
		}
		if (jYmUGKRq996guvMsHeYM_0.MaxU - jYmUGKRq996guvMsHeYM_0.MinU > TrlioGF4xTn(60.0))
		{
			return null;
		}
		foreach (Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> segment in jYmUGKRq996guvMsHeYM_0.Segments)
		{
			if (KZViotwA0em(segment) <= TrlioGF4xTn(5.0))
			{
				TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N = pP9iozbvt79(segment.Item1, segment.Item2, 0.5);
				if (HhMik9T2YHE(ck8DUvRqXWkeC8KXBSki_0, tJVViqRqY6c75MsWs1N, bool_0))
				{
					return tJVViqRqY6c75MsWs1N;
				}
			}
		}
		foreach (Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> segment2 in jYmUGKRq996guvMsHeYM_0.Segments)
		{
			for (int i = 0; i <= 10; i++)
			{
				TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N2 = pP9iozbvt79(segment2.Item1, segment2.Item2, (double)i / 10.0);
				if (HhMik9T2YHE(ck8DUvRqXWkeC8KXBSki_0, tJVViqRqY6c75MsWs1N2, bool_0))
				{
					return tJVViqRqY6c75MsWs1N2;
				}
			}
		}
		return null;
	}

	private MWhfD8RgZkY7truBCJIj nYaio1W48IT(View view_0, IList<Rebar> ilist_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0, IList<double> ilist_1, double double_0)
	{
		double YOERaxruF23 = Math.Min(cC5kvLRO5E0ErtmCTFPJ_0.U_TopSlopeStart, cC5kvLRO5E0ErtmCTFPJ_0.U_BotSlopeEnd);
		double tHZRamksL5o = Math.Max(cC5kvLRO5E0ErtmCTFPJ_0.U_TopSlopeStart, cC5kvLRO5E0ErtmCTFPJ_0.U_BotSlopeEnd);
		double num = tHZRamksL5o - YOERaxruF23;
		List<Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool>> list = new List<Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool>>();
		foreach (Rebar item2 in ilist_0)
		{
			List<pX9cnQRg0BZysaIIWDFk> list2 = e9cioW1fc4c(view_0, item2, bool_0: false);
			if (list2.Count != 0)
			{
				bool item;
				if (!lxGioZ3c4ZC(I10ioPre47c(item2), out var bool_))
				{
					pX9cnQRg0BZysaIIWDFk pX9cnQRg0BZysaIIWDFk2 = list2[list2.Count / 2];
					double centerU = pX9cnQRg0BZysaIIWDFk2.Projection.CenterU;
					item = (pX9cnQRg0BZysaIIWDFk2.Projection.MinV + pX9cnQRg0BZysaIIWDFk2.Projection.MaxV) * 0.5 >= (ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(centerU) + ck8DUvRqXWkeC8KXBSki_0.sSFRqy4tWdx(centerU)) * 0.5;
				}
				else
				{
					item = bool_;
				}
				list.Add(Tuple.Create(item2, list2, item));
			}
		}
		if (list.Count != 0)
		{
			Func<Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool>, int> keySelector = (Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool> set) => Enumerable.Count(set.Item2, (pX9cnQRg0BZysaIIWDFk position) => !(position.Projection.CenterU <= YOERaxruF23) && position.Projection.CenterU < tHZRamksL5o);
			Func<Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool>, bool> keySelector2 = (Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool> set) =>
			{
				string text = I10ioPre47c(set.Item1);
				return text.IndexOf("Xi", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("_FL_", StringComparison.OrdinalIgnoreCase) >= 0;
			};
			Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool> tuple = list.Where((Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool> set) => set.Item3).OrderByDescending(keySelector2).ThenByDescending(keySelector)
				.ThenByDescending((Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool> set) => set.Item1.NumberOfBarPositions)
				.FirstOrDefault();
			Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool> tuple2 = list.Where((Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool> set) => !set.Item3).OrderByDescending(keySelector2).ThenByDescending(keySelector)
				.ThenByDescending((Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool> set) => set.Item1.NumberOfBarPositions)
				.FirstOrDefault();
			Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool> tuple3 = tuple ?? tuple2;
			if (tuple3 != null)
			{
				double u_TopSlopeStart = cC5kvLRO5E0ErtmCTFPJ_0.U_TopSlopeStart;
				double u_BotSlopeEnd = cC5kvLRO5E0ErtmCTFPJ_0.U_BotSlopeEnd;
				List<double> mDHRaN1GtdO = new List<double>();
				if (num <= TrlioGF4xTn(200.0))
				{
					mDHRaN1GtdO.Add(tuple3.Item2.Average((pX9cnQRg0BZysaIIWDFk position) => position.Projection.CenterU));
				}
				else
				{
					double[] array = new double[5] { 0.3, 0.4, 0.2, 0.5, 0.6 };
					foreach (double num3 in array)
					{
						mDHRaN1GtdO.Add(u_TopSlopeStart + (u_BotSlopeEnd - u_TopSlopeStart) * num3);
					}
				}
				pX9cnQRg0BZysaIIWDFk pX9cnQRg0BZysaIIWDFk3 = null;
				foreach (double FLBRa39DEW8 in mDHRaN1GtdO)
				{
					pX9cnQRg0BZysaIIWDFk fHkRaRF8VAU = tuple3.Item2.OrderBy((pX9cnQRg0BZysaIIWDFk position) => Math.Abs(position.Projection.CenterU - FLBRa39DEW8)).First();
					if (ilist_1.All((double used) => Math.Abs(used - fHkRaRF8VAU.Projection.CenterU) >= double_0))
					{
						pX9cnQRg0BZysaIIWDFk3 = fHkRaRF8VAU;
						break;
					}
				}
				if (pX9cnQRg0BZysaIIWDFk3 == null)
				{
					pX9cnQRg0BZysaIIWDFk3 = tuple3.Item2.OrderBy((pX9cnQRg0BZysaIIWDFk position) => Math.Abs(position.Projection.CenterU - mDHRaN1GtdO[0])).First();
				}
				double centerU2 = pX9cnQRg0BZysaIIWDFk3.Projection.CenterU;
				MWhfD8RgZkY7truBCJIj plan = new MWhfD8RgZkY7truBCJIj
				{
					Key = dtLioROyUas(tuple3.Item1),
					Above = false,
					IsDistribution = true,
					ElbowU = centerU2
				};
				Tuple<double, double> tuple4 = Y9uiodw5mZV(ck8DUvRqXWkeC8KXBSki_0, centerU2);
				kWTioYEuDLM(plan, tuple4.Item1, tuple4.Item2);
				J4OioOZDUbV(plan, pX9cnQRg0BZysaIIWDFk3);
				Tuple<Rebar, List<pX9cnQRg0BZysaIIWDFk>, bool> tuple5 = ((tuple3 != tuple) ? null : tuple2);
				if (tuple5 != null)
				{
					double AUqRabhGR1M = pX9cnQRg0BZysaIIWDFk3.Projection.CenterU;
					double AcpRavJVXDA = (pX9cnQRg0BZysaIIWDFk3.Projection.MinV + pX9cnQRg0BZysaIIWDFk3.Projection.MaxV) * 0.5;
					pX9cnQRg0BZysaIIWDFk pX9cnQRg0BZysaIIWDFk_ = tuple5.Item2.OrderBy((pX9cnQRg0BZysaIIWDFk position) => Math.Abs((position.Projection.CenterU - AUqRabhGR1M) * plan.DirU + ((position.Projection.MinV + position.Projection.MaxV) * 0.5 - AcpRavJVXDA) * plan.DirV)).First();
					J4OioOZDUbV(plan, pX9cnQRg0BZysaIIWDFk_);
				}
				plan.FallbackReferences.Add(new Reference(tuple3.Item1));
				return plan;
			}
			return null;
		}
		return null;
	}

	private static void NcCio7bQBgT(MWhfD8RgZkY7truBCJIj mwhfD8RgZkY7truBCJIj_0, object object_1, int int_0)
	{
		int num = Math.Max(1, ((Rebar)object_1).NumberOfBarPositions);
		List<int> list = new List<int>();
		if (int_0 != 0)
		{
			list.Add(0);
		}
		if (num > 1 && int_0 != num - 1)
		{
			list.Add(num - 1);
		}
		for (int i = 1; i < num - 1; i++)
		{
			if (i != int_0)
			{
				list.Add(i);
			}
		}
		foreach (int item in list)
		{
			bool flag = true;
			try
			{
				flag = ((Rebar)object_1).DoesBarExistAtPosition(item);
			}
			catch
			{
			}
			if (flag)
			{
				mwhfD8RgZkY7truBCJIj_0.FallbackReferences.Add(Pbuioq95rGt(object_1, item));
			}
		}
		mwhfD8RgZkY7truBCJIj_0.FallbackReferences.Add(new Reference((Element)object_1));
	}

	private static void J4OioOZDUbV(MWhfD8RgZkY7truBCJIj mwhfD8RgZkY7truBCJIj_0, pX9cnQRg0BZysaIIWDFk pX9cnQRg0BZysaIIWDFk_0)
	{
		jYmUGKRq996guvMsHeYM projection = pX9cnQRg0BZysaIIWDFk_0.Projection;
		TJVViqRqY6c75MsWs1N1 tjvviqRqY6c75MsWs1N1_ = new TJVViqRqY6c75MsWs1N1(projection.CenterU, (projection.MinV + projection.MaxV) * 0.5);
		mwhfD8RgZkY7truBCJIj_0.Rebars.Add(pX9cnQRg0BZysaIIWDFk_0.Rebar);
		mwhfD8RgZkY7truBCJIj_0.Targets.Add(new DjrA7rRgclLUywAwbh0b(Pbuioq95rGt(pX9cnQRg0BZysaIIWDFk_0.Rebar, pX9cnQRg0BZysaIIWDFk_0.Index), tjvviqRqY6c75MsWs1N1_));
	}

	private static Reference Pbuioq95rGt(object object_1, int int_0)
	{
		try
		{
			IList<Subelement> subelements = ((Element)object_1).GetSubelements();
			if (subelements != null)
			{
				foreach (Subelement item in subelements)
				{
					Reference reference = null;
					try
					{
						reference = item.GetReference();
					}
					catch
					{
					}
					if (reference != null)
					{
						int num = -1;
						try
						{
							num = ((Rebar)object_1).GetBarIndexFromReference(reference);
						}
						catch
						{
						}
						if (num == int_0)
						{
							return reference;
						}
					}
				}
			}
		}
		catch
		{
		}
		return new Reference((Element)object_1);
	}

	private void Fv4iog0RHgd(ViewSection viewSection_0, FamilySymbol familySymbol_0, MWhfD8RgZkY7truBCJIj mwhfD8RgZkY7truBCJIj_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0, StairAnnotationResult stairAnnotationResult_0)
	{
		int int_ = Math.Max(1, viewSection_0.Scale);
		double num = fGwiow2DAQH(1.5, int_);
		double val = fGwiow2DAQH(4.5, int_);
		double num2 = fGwiow2DAQH(2.0, int_);
		double KwERahkNRXR = fGwiow2DAQH(1.5, int_);
		double num3 = fGwiow2DAQH(2.0, int_);
		double num4 = fGwiow2DAQH(25.0, int_);
		TJVViqRqY6c75MsWs1N1 point = mwhfD8RgZkY7truBCJIj_0.Targets[0].Point;
		XYZ pnt = TUnioBtAQxO(viewSection_0, mwhfD8RgZkY7truBCJIj_0.ElbowU + num2, point.V + (mwhfD8RgZkY7truBCJIj_0.Above ? num : (0.0 - num)));
		IndependentTag independentTag = null;
		Exception ex = null;
		List<List<Reference>> list = new List<List<Reference>> { mwhfD8RgZkY7truBCJIj_0.Targets.Select((DjrA7rRgclLUywAwbh0b djrA7rRgclLUywAwbh0b) => djrA7rRgclLUywAwbh0b.Reference).ToList() };
		if (mwhfD8RgZkY7truBCJIj_0.Targets.Count > 1)
		{
			list.Add(new List<Reference> { mwhfD8RgZkY7truBCJIj_0.Targets[0].Reference });
		}
		foreach (Reference fallbackReference in mwhfD8RgZkY7truBCJIj_0.FallbackReferences)
		{
			list.Add(new List<Reference> { fallbackReference });
		}
		foreach (List<Reference> item2 in list)
		{
			using (SubTransaction subTransaction = new SubTransaction(qV2ikvCc1yK))
			{
				subTransaction.Start();
				try
				{
					independentTag = IndependentTag.Create(qV2ikvCc1yK, familySymbol_0.Id, viewSection_0.Id, item2[0], addLeader: false, TagOrientation.Horizontal, pnt);
					if (independentTag == null)
					{
						throw new InvalidOperationException("Không tạo được tag.");
					}
					if (item2.Count > 1)
					{
						independentTag.AddReferences(item2.Skip(1).ToList());
					}
					qV2ikvCc1yK.Regenerate();
					if (((Element)independentTag).get_BoundingBox((View)viewSection_0) == null)
					{
						throw new InvalidOperationException("Tag không hiển thị trong mặt cắt.");
					}
					subTransaction.Commit();
				}
				catch (Exception ex2)
				{
					if (subTransaction.GetStatus() == TransactionStatus.Started)
					{
						subTransaction.RollBack();
					}
					independentTag = null;
					ex = ex2;
					continue;
				}
			}
			break;
		}
		if (independentTag != null)
		{
			XYZ tagHeadPosition = independentTag.TagHeadPosition;
			double num5 = AEbiobuMmm8(viewSection_0, tagHeadPosition);
			double num6 = BKRiov1cHxB(viewSection_0, tagHeadPosition);
			rmoUMZRgU8jeOApC3nFM rmoUMZRgU8jeOApC3nFM2 = JVSikxRHi77(viewSection_0, ((Element)independentTag).get_BoundingBox((View)viewSection_0)) ?? new rmoUMZRgU8jeOApC3nFM(num5, num5 + fGwiow2DAQH(12.0, int_), num6 - fGwiow2DAQH(1.5, int_), num6 + fGwiow2DAQH(1.5, int_));
			double num7 = rmoUMZRgU8jeOApC3nFM2.MinU - num5;
			double num8 = rmoUMZRgU8jeOApC3nFM2.MaxU - num5;
			double num9 = rmoUMZRgU8jeOApC3nFM2.MinV - num6;
			double num10 = rmoUMZRgU8jeOApC3nFM2.MaxV - num6;
			double num11 = fGwiow2DAQH(12.0 + 0.8 * (double)Math.Max(1, mwhfD8RgZkY7truBCJIj_0.Key.Length), int_);
			if (!(num8 - num7 >= num11))
			{
				num8 = num7 + num11;
			}
			double num12 = fGwiow2DAQH(4.0, int_);
			if (!(num10 - num9 >= num12))
			{
				double num13 = (num9 + num10) * 0.5;
				num9 = num13 - num12 * 0.5;
				num10 = num13 + num12 * 0.5;
			}
			double num14 = num8 - num7;
			double JfZRaQHyyhN = fGwiow2DAQH(0.4, int_);
			val = Math.Max(val, num10 - num9 + JfZRaQHyyhN + fGwiow2DAQH(0.4, int_));
			if (mwhfD8RgZkY7truBCJIj_0.Anchors.Count == 0)
			{
				mwhfD8RgZkY7truBCJIj_0.Anchors.Add(mwhfD8RgZkY7truBCJIj_0.Targets[0].Point);
			}
			TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N = mwhfD8RgZkY7truBCJIj_0.Anchors[0];
			TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N2 = tJVViqRqY6c75MsWs1N;
			TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N3 = tJVViqRqY6c75MsWs1N;
			bool flag = mwhfD8RgZkY7truBCJIj_0.PreferRight;
			bool flag2 = mwhfD8RgZkY7truBCJIj_0.PreferRight;
			double? num15 = null;
			bool flag3 = mwhfD8RgZkY7truBCJIj_0.PreferRight;
			if (!string.IsNullOrEmpty(mwhfD8RgZkY7truBCJIj_0.GroupId) && QWkikQAEROk.TryGetValue(mwhfD8RgZkY7truBCJIj_0.GroupId, out var value))
			{
				num15 = value.Item1;
				flag3 = value.Item2;
			}
			double num16 = (num10 - num9) * 0.5;
			rmoUMZRgU8jeOApC3nFM rmoUMZRgU8jeOApC3nFM3 = null;
			double num17 = 0.0;
			double num18 = 0.0;
			double num19 = tJVViqRqY6c75MsWs1N.U;
			double num20 = tJVViqRqY6c75MsWs1N.V;
			double num21 = double.MaxValue;
			rmoUMZRgU8jeOApC3nFM rmoUMZRgU8jeOApC3nFM4 = null;
			double num22 = 0.0;
			double num23 = 0.0;
			double num24 = tJVViqRqY6c75MsWs1N.U;
			double num25 = tJVViqRqY6c75MsWs1N.V;
			int num26 = int.MaxValue;
			StairTagOverride value2 = null;
			if (JKnikXTTQlm != null && !string.IsNullOrEmpty(mwhfD8RgZkY7truBCJIj_0.Key))
			{
				JKnikXTTQlm.TryGetValue(mwhfD8RgZkY7truBCJIj_0.Key, out value2);
			}
			if (value2 != null)
			{
				TJVViqRqY6c75MsWs1N1 V3xRaX5KgAp = new TJVViqRqY6c75MsWs1N1(value2.TargetU, value2.TargetV);
				tJVViqRqY6c75MsWs1N2 = ((mwhfD8RgZkY7truBCJIj_0.Targets.Count != 1) ? mwhfD8RgZkY7truBCJIj_0.Targets[0].Point : (from a in mwhfD8RgZkY7truBCJIj_0.Anchors.Concat(new TJVViqRqY6c75MsWs1N1[1] { mwhfD8RgZkY7truBCJIj_0.Targets[0].Point })
					orderby Distance(a, V3xRaX5KgAp)
					select a).First());
				num17 = value2.HeadU;
				num18 = value2.HeadV;
				num19 = value2.ElbowU;
				num20 = value2.ElbowV;
				flag = value2.HeadU + num7 >= value2.ElbowU;
				rmoUMZRgU8jeOApC3nFM3 = new rmoUMZRgU8jeOApC3nFM(value2.HeadU + num7, value2.HeadU + num8, value2.HeadV + num9, value2.HeadV + num10);
			}
			for (int num27 = 0; num27 < 2; num27++)
			{
				if (rmoUMZRgU8jeOApC3nFM3 != null)
				{
					break;
				}
				bool PvsRa0UjvdD = ((num27 != 0) ? (!mwhfD8RgZkY7truBCJIj_0.Above) : mwhfD8RgZkY7truBCJIj_0.Above);
				double num28 = (PvsRa0UjvdD ? 1.0 : (-1.0));
				double num29 = 0.0 - mwhfD8RgZkY7truBCJIj_0.DirV;
				double num30 = mwhfD8RgZkY7truBCJIj_0.DirU;
				if (num30 * num28 < 0.0)
				{
					num29 = 0.0 - num29;
					num30 = 0.0 - num30;
				}
				if (!(Math.Abs(num30) >= 0.5))
				{
					num29 = 0.0;
					num30 = num28;
				}
				double num31 = (PvsRa0UjvdD ? mwhfD8RgZkY7truBCJIj_0.Targets.Max((DjrA7rRgclLUywAwbh0b djrA7rRgclLUywAwbh0b) => djrA7rRgclLUywAwbh0b.Point.V) : mwhfD8RgZkY7truBCJIj_0.Targets.Min((DjrA7rRgclLUywAwbh0b djrA7rRgclLUywAwbh0b) => djrA7rRgclLUywAwbh0b.Point.V));
				bool[][] array = (string.IsNullOrEmpty(mwhfD8RgZkY7truBCJIj_0.GroupId) ? new bool[1][] { (!mwhfD8RgZkY7truBCJIj_0.PreferRight) ? new bool[2] { false, true } : new bool[2] { true, false } } : new bool[2][]
				{
					new bool[1] { flag3 },
					new bool[1] { !flag3 }
				});
				foreach (bool[] array2 in array)
				{
					if (rmoUMZRgU8jeOApC3nFM3 != null)
					{
						break;
					}
					for (int num33 = 0; num33 < 12; num33++)
					{
						if (rmoUMZRgU8jeOApC3nFM3 != null)
						{
							break;
						}
						foreach (TJVViqRqY6c75MsWs1N1 anchor in mwhfD8RgZkY7truBCJIj_0.Anchors)
						{
							if (rmoUMZRgU8jeOApC3nFM3 != null)
							{
								break;
							}
							tJVViqRqY6c75MsWs1N = anchor;
							double num34 = ((mwhfD8RgZkY7truBCJIj_0.Targets.Count == 1) ? tJVViqRqY6c75MsWs1N.V : num31);
							bool[] array3 = array2;
							foreach (bool flag4 in array3)
							{
								double num36 = num34 + num28 * (num + num16);
								double u = tJVViqRqY6c75MsWs1N.U;
								double num37 = 0.0;
								double num38 = 0.0;
								for (int num39 = 0; num39 < 3; num39++)
								{
									u = tJVViqRqY6c75MsWs1N.U + num29 * ((num36 - tJVViqRqY6c75MsWs1N.V) / num30);
									num37 = ((!flag4) ? (u - num2 - num14) : (u + num2));
									if (num15.HasValue && flag4 == flag3)
									{
										num37 = (flag4 ? Math.Max(num37, num15.Value) : Math.Min(num37, num15.Value - num14));
									}
									num38 = num37 + num14;
									double double_ = Math.Min(num37, u);
									double double_2 = Math.Max(num38, u);
									double num40 = ((!PvsRa0UjvdD) ? (Math.Min(aCkikHIhquK(ck8DUvRqXWkeC8KXBSki_0, double_, double_2), num34) - num - num10 - (double)num33 * val) : (Math.Max(PKNiknZGnfA(ck8DUvRqXWkeC8KXBSki_0, double_, double_2), num34) + num - num9 + (double)num33 * val));
									if (Math.Abs(num40 - num36) >= TrlioGF4xTn(1.0))
									{
										num36 = (PvsRa0UjvdD ? Math.Max(num36, num40) : Math.Min(num36, num40));
										if (num33 > 0)
										{
											num36 = num40;
										}
										continue;
									}
									num36 = num40;
									break;
								}
								u = tJVViqRqY6c75MsWs1N.U + num29 * ((num36 - tJVViqRqY6c75MsWs1N.V) / num30);
								double num41 = u - tJVViqRqY6c75MsWs1N.U;
								if ((num41 > TrlioGF4xTn(5.0) && !flag4) || ((num41 < 0.0 - TrlioGF4xTn(5.0)) & flag4))
								{
									continue;
								}
								num37 = (flag4 ? (u + num2) : (u - num2 - num14));
								if (num15.HasValue && flag4 == flag3)
								{
									num37 = (flag4 ? Math.Max(num37, num15.Value) : Math.Min(num37, num15.Value - num14));
								}
								num38 = num37 + num14;
								double num42 = num37 - num7;
								double num43 = num36;
								rmoUMZRgU8jeOApC3nFM I5iRa1SnUMl = new rmoUMZRgU8jeOApC3nFM(num37, num38, num36 + num9, num36 + num10);
								if (ddaa14RqttpvkAjgPbTe_0 != null && (I5iRa1SnUMl.MinU < ddaa14RqttpvkAjgPbTe_0.MinU + num3 || I5iRa1SnUMl.MaxU > ddaa14RqttpvkAjgPbTe_0.MaxU - num3 || I5iRa1SnUMl.MinV < ddaa14RqttpvkAjgPbTe_0.MinV + num3 || I5iRa1SnUMl.MaxV > ddaa14RqttpvkAjgPbTe_0.MaxV - num3))
								{
									continue;
								}
								TJVViqRqY6c75MsWs1N1 TyCRauaDJTb = new TJVViqRqY6c75MsWs1N1(u, num36);
								List<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>> rRtRa7ZuPjR = ((mwhfD8RgZkY7truBCJIj_0.Targets.Count != 1) ? mwhfD8RgZkY7truBCJIj_0.Targets.Select((DjrA7rRgclLUywAwbh0b djrA7rRgclLUywAwbh0b) => Tuple.Create(djrA7rRgclLUywAwbh0b.Point, TyCRauaDJTb)).ToList() : new List<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>> { Tuple.Create(tJVViqRqY6c75MsWs1N, TyCRauaDJTb) });
								if (!(((IEnumerable<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>>)rRtRa7ZuPjR).Max((Func<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>, double>)KZViotwA0em) <= num4))
								{
									continue;
								}
								int num44 = Enumerable.Count(Y4bikw3c8vI, (MWhfD8RgZkY7truBCJIj other) => other.Above == PvsRa0UjvdD && other.ElbowU > I5iRa1SnUMl.MinU - KwERahkNRXR && other.ElbowU < I5iRa1SnUMl.MaxU + KwERahkNRXR);
								int num45 = Enumerable.Count(CB6ikGsHEN4, (rmoUMZRgU8jeOApC3nFM rmoUMZRgU8jeOApC3nFM7) => rmoUMZRgU8jeOApC3nFM7.lwrRgLwD6F7(I5iRa1SnUMl, (!fEIikh15ZkO.Contains(rmoUMZRgU8jeOApC3nFM7)) ? KwERahkNRXR : JfZRaQHyyhN)) * 10 + Enumerable.Count(pTlik6KFJAM, (Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> segment) => QyDiopLiLX5(segment, I5iRa1SnUMl, KwERahkNRXR)) * 10 + num44 * 3 + Enumerable.Count(fEIikh15ZkO, (rmoUMZRgU8jeOApC3nFM label) => rRtRa7ZuPjR.Any((Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> leader) => QyDiopLiLX5(leader, label, 0.0)));
								if (num45 != 0)
								{
									if (num27 == 0)
									{
										num26 = Math.Min(num26, num45);
									}
									if (num27 == 0 && num45 >= 10 && num33 < 3 && flag4 == array2[0])
									{
										IEnumerable<string> values = (from rmoUMZRgU8jeOApC3nFM7 in CB6ikGsHEN4
											where rmoUMZRgU8jeOApC3nFM7.lwrRgLwD6F7(I5iRa1SnUMl, fEIikh15ZkO.Contains(rmoUMZRgU8jeOApC3nFM7) ? JfZRaQHyyhN : KwERahkNRXR)
											select string.Format(CultureInfo.InvariantCulture, "O[{0:F2},{1:F2}]x[{2:F2},{3:F2}]{4}", rmoUMZRgU8jeOApC3nFM7.MinU, rmoUMZRgU8jeOApC3nFM7.MaxU, rmoUMZRgU8jeOApC3nFM7.MinV, rmoUMZRgU8jeOApC3nFM7.MaxV, (!fEIikh15ZkO.Contains(rmoUMZRgU8jeOApC3nFM7)) ? "" : "L")).Concat(from segment in pTlik6KFJAM
											where QyDiopLiLX5(segment, I5iRa1SnUMl, KwERahkNRXR)
											select string.Format(CultureInfo.InvariantCulture, "S({0:F2},{1:F2})-({2:F2},{3:F2})", segment.Item1.U, segment.Item1.V, segment.Item2.U, segment.Item2.V));
										Log(string.Format(CultureInfo.InvariantCulture, "TAG2 blocked key={0} lane={1} rect=[{2:F2},{3:F2}]x[{4:F2},{5:F2}] by {6}", mwhfD8RgZkY7truBCJIj_0.Key, num33, I5iRa1SnUMl.MinU, I5iRa1SnUMl.MaxU, I5iRa1SnUMl.MinV, I5iRa1SnUMl.MaxV, string.Join(" ", values)));
									}
									double num46 = (double)num45 * 100.0 + (double)num33 + (double)num27 * 50.0 + (flag4 ? 0.0 : 0.5);
									if (num46 < num21)
									{
										num21 = num46;
										rmoUMZRgU8jeOApC3nFM4 = I5iRa1SnUMl;
										num22 = num42;
										num23 = num43;
										num24 = u;
										num25 = num36;
										tJVViqRqY6c75MsWs1N3 = tJVViqRqY6c75MsWs1N;
										flag2 = flag4;
									}
									continue;
								}
								rmoUMZRgU8jeOApC3nFM3 = I5iRa1SnUMl;
								num17 = num42;
								num18 = num43;
								num19 = u;
								num20 = num36;
								tJVViqRqY6c75MsWs1N2 = tJVViqRqY6c75MsWs1N;
								flag = flag4;
								break;
							}
						}
					}
				}
				if (rmoUMZRgU8jeOApC3nFM3 == null && num27 == 0 && rmoUMZRgU8jeOApC3nFM4 != null && num26 < 10)
				{
					rmoUMZRgU8jeOApC3nFM3 = rmoUMZRgU8jeOApC3nFM4;
					num17 = num22;
					num18 = num23;
					num19 = num24;
					num20 = num25;
					tJVViqRqY6c75MsWs1N2 = tJVViqRqY6c75MsWs1N3;
					flag = flag2;
				}
			}
			if (rmoUMZRgU8jeOApC3nFM3 == null)
			{
				if (rmoUMZRgU8jeOApC3nFM4 == null)
				{
					stairAnnotationResult_0.Warnings.Add("tag số " + mwhfD8RgZkY7truBCJIj_0.Key + ": không có vị trí hợp lệ trong crop.");
					double num47 = (mwhfD8RgZkY7truBCJIj_0.Above ? (tJVViqRqY6c75MsWs1N.V + num - num9) : (tJVViqRqY6c75MsWs1N.V - num - num10));
					num24 = tJVViqRqY6c75MsWs1N.U;
					num25 = num47;
					num22 = tJVViqRqY6c75MsWs1N.U + num2 - num7;
					num23 = num47;
					rmoUMZRgU8jeOApC3nFM4 = new rmoUMZRgU8jeOApC3nFM(tJVViqRqY6c75MsWs1N.U + num2, tJVViqRqY6c75MsWs1N.U + num2 + num14, num47 + num9, num47 + num10);
				}
				else
				{
					stairAnnotationResult_0.Warnings.Add("tag số " + mwhfD8RgZkY7truBCJIj_0.Key + ": không tìm được chỗ trống, có thể chồng ghi chú.");
				}
				rmoUMZRgU8jeOApC3nFM3 = rmoUMZRgU8jeOApC3nFM4;
				num17 = num22;
				num18 = num23;
				num19 = num24;
				num20 = num25;
				tJVViqRqY6c75MsWs1N2 = tJVViqRqY6c75MsWs1N3;
				flag = flag2;
			}
			if (mwhfD8RgZkY7truBCJIj_0.Targets.Count == 1 && tJVViqRqY6c75MsWs1N2 != null)
			{
				mwhfD8RgZkY7truBCJIj_0.Targets[0] = new DjrA7rRgclLUywAwbh0b(mwhfD8RgZkY7truBCJIj_0.Targets[0].Reference, tJVViqRqY6c75MsWs1N2);
			}
			double num48 = num19;
			double num49 = num20;
			bool flag5;
			if (!(flag5 = qmcioa1cgCD(viewSection_0, independentTag, mwhfD8RgZkY7truBCJIj_0, num17, num18, num48, num49, stairAnnotationResult_0)))
			{
				IndependentTag independentTag2 = EZeioKdwl3c(viewSection_0, familySymbol_0, independentTag, mwhfD8RgZkY7truBCJIj_0, stairAnnotationResult_0);
				if (independentTag2 != null)
				{
					independentTag = independentTag2;
					flag5 = qmcioa1cgCD(viewSection_0, independentTag, mwhfD8RgZkY7truBCJIj_0, num17, num18, num48, num49, stairAnnotationResult_0);
				}
				Log("TAG2 recreate key=" + mwhfD8RgZkY7truBCJIj_0.Key + " ok=" + flag5);
			}
			rmoUMZRgU8jeOApC3nFM rmoUMZRgU8jeOApC3nFM5 = null;
			try
			{
				XYZ tagHeadPosition2 = independentTag.TagHeadPosition;
				double double_3 = AEbiobuMmm8(viewSection_0, tagHeadPosition2) - num17;
				double double_4 = BKRiov1cHxB(viewSection_0, tagHeadPosition2) - num18;
				rmoUMZRgU8jeOApC3nFM5 = rmoUMZRgU8jeOApC3nFM3.veKRgCF84j4(double_3, double_4);
			}
			catch
			{
			}
			CB6ikGsHEN4.Add(rmoUMZRgU8jeOApC3nFM5 ?? rmoUMZRgU8jeOApC3nFM3);
			fEIikh15ZkO.Add(rmoUMZRgU8jeOApC3nFM5 ?? rmoUMZRgU8jeOApC3nFM3);
			if (!string.IsNullOrEmpty(mwhfD8RgZkY7truBCJIj_0.GroupId) && !QWkikQAEROk.ContainsKey(mwhfD8RgZkY7truBCJIj_0.GroupId))
			{
				rmoUMZRgU8jeOApC3nFM rmoUMZRgU8jeOApC3nFM6 = rmoUMZRgU8jeOApC3nFM5 ?? rmoUMZRgU8jeOApC3nFM3;
				QWkikQAEROk[mwhfD8RgZkY7truBCJIj_0.GroupId] = Tuple.Create((!flag) ? rmoUMZRgU8jeOApC3nFM6.MaxU : rmoUMZRgU8jeOApC3nFM6.MinU, flag);
			}
			TJVViqRqY6c75MsWs1N1 item = new TJVViqRqY6c75MsWs1N1(num48, num49);
			foreach (DjrA7rRgclLUywAwbh0b target in mwhfD8RgZkY7truBCJIj_0.Targets)
			{
				pTlik6KFJAM.Add(Tuple.Create(target.Point, item));
			}
			stairAnnotationResult_0.RebarTagCount++;
			k2ZikBxT60w[independentTag.Id] = "No." + mwhfD8RgZkY7truBCJIj_0.Key;
			q56ikrnQNug.Add(new uGs9vVRg1xqaxsLhQtOX(mwhfD8RgZkY7truBCJIj_0.Key, independentTag.Id, mwhfD8RgZkY7truBCJIj_0.Rebars.FirstOrDefault(), mwhfD8RgZkY7truBCJIj_0.Targets.Select((DjrA7rRgclLUywAwbh0b djrA7rRgclLUywAwbh0b) => djrA7rRgclLUywAwbh0b.Point).ToList(), value2 != null, num7, num8, num9, num10));
			Log(string.Format(CultureInfo.InvariantCulture, "TAG2 key={0} dist={1} above={2} targets={3} elbow=({4:F3},{5:F3}) head=({6:F3},{7:F3}) dir=({8:F2},{9:F2}) pass0MinHits={10} anchors={11}", mwhfD8RgZkY7truBCJIj_0.Key, mwhfD8RgZkY7truBCJIj_0.IsDistribution, mwhfD8RgZkY7truBCJIj_0.Above, mwhfD8RgZkY7truBCJIj_0.Targets.Count, num48, num49, num17, num18, mwhfD8RgZkY7truBCJIj_0.DirU, mwhfD8RgZkY7truBCJIj_0.DirV, num26, mwhfD8RgZkY7truBCJIj_0.Anchors.Count));
			return;
		}
		List<string> warnings = stairAnnotationResult_0.Warnings;
		string key = mwhfD8RgZkY7truBCJIj_0.Key;
		object obj2;
		if (ex != null)
		{
			obj2 = ex.Message;
			if (obj2 != null)
			{
				goto IL_135c;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "không tạo được tag.";
		goto IL_135c;
		IL_135c:
		warnings.Add("tag số " + key + ": " + (string?)obj2);
	}

	private bool qmcioa1cgCD(View view_0, IndependentTag independentTag_0, MWhfD8RgZkY7truBCJIj mwhfD8RgZkY7truBCJIj_0, double double_0, double double_1, double double_2, double double_3, StairAnnotationResult stairAnnotationResult_0)
	{
		bool result = true;
		try
		{
			independentTag_0.HasLeader = true;
			independentTag_0.LeaderEndCondition = LeaderEndCondition.Free;
			independentTag_0.TagHeadPosition = TUnioBtAQxO(view_0, double_0, double_1);
			qV2ikvCc1yK.Regenerate();
			IList<Reference> taggedReferences = independentTag_0.GetTaggedReferences();
			int num = 0;
			while (taggedReferences != null && num < taggedReferences.Count)
			{
				Reference reference = taggedReferences[num];
				DjrA7rRgclLUywAwbh0b djrA7rRgclLUywAwbh0b = FHEio4MVtLS(mwhfD8RgZkY7truBCJIj_0, reference, num);
				if (djrA7rRgclLUywAwbh0b != null)
				{
					XYZ pointEnd = TUnioBtAQxO(view_0, djrA7rRgclLUywAwbh0b.Point.U, djrA7rRgclLUywAwbh0b.Point.V);
					independentTag_0.SetLeaderEnd(reference, pointEnd);
					independentTag_0.SetLeaderElbow(reference, TUnioBtAQxO(view_0, double_2, double_3));
					qV2ikvCc1yK.Regenerate();
					XYZ leaderEnd = independentTag_0.GetLeaderEnd(reference);
					double num2 = AEbiobuMmm8(view_0, leaderEnd) - djrA7rRgclLUywAwbh0b.Point.U;
					double num3 = BKRiov1cHxB(view_0, leaderEnd) - djrA7rRgclLUywAwbh0b.Point.V;
					if (Math.Sqrt(num2 * num2 + num3 * num3) > TrlioGF4xTn(5.0))
					{
						result = false;
						Log(string.Format(CultureInfo.InvariantCulture, "TAG2 leader-end mismatch key={0} want=({1:F3},{2:F3}) got=({3:F3},{4:F3})", mwhfD8RgZkY7truBCJIj_0.Key, djrA7rRgclLUywAwbh0b.Point.U, djrA7rRgclLUywAwbh0b.Point.V, AEbiobuMmm8(view_0, leaderEnd), BKRiov1cHxB(view_0, leaderEnd)));
					}
				}
				num++;
			}
		}
		catch (Exception ex)
		{
			result = false;
			Log("TAG2 leader error key=" + mwhfD8RgZkY7truBCJIj_0.Key + " " + ex.Message);
			stairAnnotationResult_0.Warnings.Add("tag số " + mwhfD8RgZkY7truBCJIj_0.Key + " leader: " + ex.Message);
		}
		return result;
	}

	private IndependentTag EZeioKdwl3c(View view_0, FamilySymbol familySymbol_0, IndependentTag independentTag_0, MWhfD8RgZkY7truBCJIj mwhfD8RgZkY7truBCJIj_0, StairAnnotationResult stairAnnotationResult_0)
	{
		try
		{
			List<Reference> list = independentTag_0.GetTaggedReferences().ToList();
			if (list.Count == 0)
			{
				return null;
			}
			DjrA7rRgclLUywAwbh0b djrA7rRgclLUywAwbh0b = FHEio4MVtLS(mwhfD8RgZkY7truBCJIj_0, list[0], 0);
			XYZ pnt = TUnioBtAQxO(view_0, djrA7rRgclLUywAwbh0b.Point.U, djrA7rRgclLUywAwbh0b.Point.V);
			qV2ikvCc1yK.Delete(independentTag_0.Id);
			IndependentTag independentTag = IndependentTag.Create(qV2ikvCc1yK, familySymbol_0.Id, view_0.Id, list[0], addLeader: true, TagOrientation.Horizontal, pnt);
			if (list.Count > 1)
			{
				independentTag.AddReferences(list.Skip(1).ToList());
			}
			qV2ikvCc1yK.Regenerate();
			return independentTag;
		}
		catch (Exception ex)
		{
			Log("TAG2 recreate error key=" + mwhfD8RgZkY7truBCJIj_0.Key + " " + ex.Message);
			return null;
		}
	}

	private void A7cioEoIBLB(View view_0)
	{
		try
		{
			qV2ikvCc1yK.Regenerate();
		}
		catch
		{
		}
		foreach (TextNote item in new FilteredElementCollector(qV2ikvCc1yK, view_0.Id).OfClass(typeof(TextNote)).Cast<TextNote>())
		{
			if ((item.Text ?? string.Empty).StartsWith("CẦU THANG BTCT |", StringComparison.OrdinalIgnoreCase))
			{
				rmoUMZRgU8jeOApC3nFM rmoUMZRgU8jeOApC3nFM2 = JVSikxRHi77(view_0, ((Element)item).get_BoundingBox(view_0));
				if (rmoUMZRgU8jeOApC3nFM2 != null)
				{
					CB6ikGsHEN4.Add(rmoUMZRgU8jeOApC3nFM2);
				}
			}
		}
	}

	private DjrA7rRgclLUywAwbh0b FHEio4MVtLS(MWhfD8RgZkY7truBCJIj mwhfD8RgZkY7truBCJIj_0, Reference reference_0, int int_0)
	{
		string text = null;
		try
		{
			text = reference_0.ConvertToStableRepresentation(qV2ikvCc1yK);
		}
		catch
		{
		}
		if (text != null)
		{
			foreach (DjrA7rRgclLUywAwbh0b target in mwhfD8RgZkY7truBCJIj_0.Targets)
			{
				try
				{
					if (!(target.Reference.ConvertToStableRepresentation(qV2ikvCc1yK) == text))
					{
						continue;
					}
					return target;
				}
				catch
				{
				}
			}
			foreach (DjrA7rRgclLUywAwbh0b target2 in mwhfD8RgZkY7truBCJIj_0.Targets)
			{
				if (target2.Reference.ElementId == reference_0.ElementId)
				{
					return target2;
				}
			}
		}
		if (int_0 >= mwhfD8RgZkY7truBCJIj_0.Targets.Count)
		{
			return mwhfD8RgZkY7truBCJIj_0.Targets[0];
		}
		return mwhfD8RgZkY7truBCJIj_0.Targets[int_0];
	}

	private static IEnumerable<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>> V3tiooVjrwE(IList<Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1>> ilist_0)
	{
		Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> tuple = null;
		foreach (Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> segment in ilist_0)
		{
			if (segment == null || KZViotwA0em(segment) < 1E-06)
			{
				continue;
			}
			if (tuple == null)
			{
				tuple = segment;
				continue;
			}
			bool flag = Distance(tuple.Item2, segment.Item1) < TrlioGF4xTn(1.0);
			double value = Cross(tuple, segment);
			if (!flag || !(Math.Abs(value) < 0.01))
			{
				yield return tuple;
				tuple = segment;
			}
			else
			{
				tuple = Tuple.Create(tuple.Item1, segment.Item2);
			}
		}
		if (tuple != null)
		{
			yield return tuple;
		}
	}

	private void SgbiokcIU5t(View view_0, List<MWhfD8RgZkY7truBCJIj> list_5, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0)
	{
		double num = fGwiow2DAQH(4.5, Math.Max(1, view_0.Scale));
		foreach (IGrouping<string, MWhfD8RgZkY7truBCJIj> item in (from plan in list_5
			where !plan.IsDistribution && plan.Targets.Count == 1 && plan.Anchors.Count > 0
			group plan by ((!plan.Above) ? "B_" : "A_") + BOcioCFcYt9(plan.Anchors[0].U, cC5kvLRO5E0ErtmCTFPJ_0) into @group
			where @group.Count() >= 2
			select @group).ToList())
		{
			List<MWhfD8RgZkY7truBCJIj> list = item.ToList();
			MWhfD8RgZkY7truBCJIj ABfRakuJExT = list[0];
			double num2 = ((!ABfRakuJExT.Above) ? (-1.0) : 1.0);
			double num3 = 0.0 - ABfRakuJExT.DirV;
			double num4 = ABfRakuJExT.DirU;
			if (!(num4 * num2 >= 0.0))
			{
				num3 = 0.0 - num3;
				num4 = 0.0 - num4;
			}
			bool flag = !(Math.Abs(num4) < 0.5) && Math.Abs(num3) > 0.05;
			List<double> list2 = (from plan in list
				select plan.Anchors[0].U into u
				orderby u
				select u).ToList();
			double num5 = list2[list2.Count / 2];
			double num6 = (cC5kvLRO5E0ErtmCTFPJ_0.U_TopOuter + cC5kvLRO5E0ErtmCTFPJ_0.U_BotOuter) * 0.5;
			bool right = (flag ? (num3 > 0.0) : (!ABfRakuJExT.Above || !(num5 < num6)));
			Func<MWhfD8RgZkY7truBCJIj, double> ogERaAlYeYE = (MWhfD8RgZkY7truBCJIj plan) => ABfRakuJExT.Above ? (0.0 - plan.Anchors[0].V) : plan.Anchors[0].V;
			double DZuRaFYcifS = TrlioGF4xTn(10.0);
			List<MWhfD8RgZkY7truBCJIj> list3;
			if (flag)
			{
				list3 = ((!right) ? list.OrderBy((MWhfD8RgZkY7truBCJIj plan) => plan.Anchors[0].U).ToList() : list.OrderByDescending((MWhfD8RgZkY7truBCJIj plan) => plan.Anchors[0].U).ToList());
			}
			else
			{
				list3 = (from plan in list
					orderby Math.Round(ogERaAlYeYE(plan) / DZuRaFYcifS), (!right) ? plan.Anchors[0].U : (0.0 - plan.Anchors[0].U)
					select plan).ToList();
			}
			for (int num7 = 0; num7 < list3.Count; num7++)
			{
				MWhfD8RgZkY7truBCJIj mWhfD8RgZkY7truBCJIj = list3[num7];
				double BhaRad9W2xl = num5 + ((!right) ? 1.0 : (-1.0)) * (double)num7 * num;
				TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N = mWhfD8RgZkY7truBCJIj.Anchors.OrderBy((TJVViqRqY6c75MsWs1N1 point) => Math.Abs(point.U - BhaRad9W2xl)).First();
				mWhfD8RgZkY7truBCJIj.Anchors.Clear();
				mWhfD8RgZkY7truBCJIj.Anchors.Add(tJVViqRqY6c75MsWs1N);
				mWhfD8RgZkY7truBCJIj.ElbowU = tJVViqRqY6c75MsWs1N.U;
				mWhfD8RgZkY7truBCJIj.GroupId = item.Key;
				mWhfD8RgZkY7truBCJIj.GroupOrder = num7;
				mWhfD8RgZkY7truBCJIj.PreferRight = right;
			}
			Log("TAG2 group " + item.Key + " right=" + right + " order=" + string.Join(",", list3.Select((MWhfD8RgZkY7truBCJIj plan) => plan.Key)));
		}
	}

	private static DDaa14RqttpvkAjgPbTe WuNioAk1nyn(object object_1, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0)
	{
		if (ddaa14RqttpvkAjgPbTe_0 == null)
		{
			return null;
		}
		int num = Math.Max(1, ((View)object_1).Scale);
		double num2 = fGwiow2DAQH(40.0, num);
		double num3 = num2;
		double num4 = num2;
		double num5 = num2;
		double num6 = num2;
		try
		{
			Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
			if (parameter != null && parameter.AsInteger() == 1)
			{
				ViewCropRegionShapeManager cropRegionShapeManager = ((View)object_1).GetCropRegionShapeManager();
				num3 = Math.Min(cropRegionShapeManager.LeftAnnotationCropOffset * (double)num, num2);
				num4 = Math.Min(cropRegionShapeManager.RightAnnotationCropOffset * (double)num, num2);
				num5 = Math.Min(cropRegionShapeManager.TopAnnotationCropOffset * (double)num, num2);
				num6 = Math.Min(cropRegionShapeManager.BottomAnnotationCropOffset * (double)num, num2);
			}
		}
		catch
		{
		}
		DDaa14RqttpvkAjgPbTe dDaa14RqttpvkAjgPbTe = new DDaa14RqttpvkAjgPbTe();
		dDaa14RqttpvkAjgPbTe.Add(ddaa14RqttpvkAjgPbTe_0.MinU - num3, ddaa14RqttpvkAjgPbTe_0.MinV - num6);
		dDaa14RqttpvkAjgPbTe.Add(ddaa14RqttpvkAjgPbTe_0.MaxU + num4, ddaa14RqttpvkAjgPbTe_0.MaxV + num5);
		return dDaa14RqttpvkAjgPbTe;
	}

	private static double GhXioFNm3U5(List<MWhfD8RgZkY7truBCJIj> list_5, string string_0)
	{
		return list_5.Where((MWhfD8RgZkY7truBCJIj plan) => plan.GroupId == string_0).Min((MWhfD8RgZkY7truBCJIj plan) => plan.ElbowU);
	}

	private static void kWTioYEuDLM(MWhfD8RgZkY7truBCJIj mwhfD8RgZkY7truBCJIj_0, double double_0, double double_1)
	{
		double num = Math.Sqrt(double_0 * double_0 + double_1 * double_1);
		if (num >= 1E-09)
		{
			if (!(double_0 >= 0.0))
			{
				double_0 = 0.0 - double_0;
				double_1 = 0.0 - double_1;
			}
			mwhfD8RgZkY7truBCJIj_0.DirU = double_0 / num;
			mwhfD8RgZkY7truBCJIj_0.DirV = double_1 / num;
			if (!(Math.Abs(mwhfD8RgZkY7truBCJIj_0.DirV) >= 0.05))
			{
				mwhfD8RgZkY7truBCJIj_0.DirU = 1.0;
				mwhfD8RgZkY7truBCJIj_0.DirV = 0.0;
			}
		}
		else
		{
			mwhfD8RgZkY7truBCJIj_0.DirU = 1.0;
			mwhfD8RgZkY7truBCJIj_0.DirV = 0.0;
		}
	}

	private static Tuple<double, double> Y9uiodw5mZV(ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, double double_0)
	{
		double top = ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(double_0);
		OBwbo3Rqatg8DlGA9lrn oBwbo3Rqatg8DlGA9lrn = (from item in ck8DUvRqXWkeC8KXBSki_0.ConcreteEdges
			where !item.IsVertical && Math.Min(item.First.U, item.Second.U) <= double_0 + TrlioGF4xTn(1.0) && Math.Max(item.First.U, item.Second.U) >= double_0 - TrlioGF4xTn(1.0) && Math.Abs(item.Second.U - item.First.U) > TrlioGF4xTn(50.0)
			orderby Math.Abs(hsbikUAiY34(item, double_0, double_0, bool_0: true) - top)
			select item).FirstOrDefault();
		if (oBwbo3Rqatg8DlGA9lrn != null)
		{
			return Tuple.Create(oBwbo3Rqatg8DlGA9lrn.Second.U - oBwbo3Rqatg8DlGA9lrn.First.U, oBwbo3Rqatg8DlGA9lrn.Second.V - oBwbo3Rqatg8DlGA9lrn.First.V);
		}
		return Tuple.Create(1.0, 0.0);
	}

	private static bool QyDiopLiLX5(Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> tuple_0, rmoUMZRgU8jeOApC3nFM rmoUMZRgU8jeOApC3nFM_0, double double_0)
	{
		if (tuple_0 == null || rmoUMZRgU8jeOApC3nFM_0 == null)
		{
			return false;
		}
		for (int i = 0; i <= 16; i++)
		{
			TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N = pP9iozbvt79(tuple_0.Item1, tuple_0.Item2, (double)i / 16.0);
			if (!(tJVViqRqY6c75MsWs1N.U <= rmoUMZRgU8jeOApC3nFM_0.MinU - double_0) && tJVViqRqY6c75MsWs1N.U < rmoUMZRgU8jeOApC3nFM_0.MaxU + double_0 && tJVViqRqY6c75MsWs1N.V > rmoUMZRgU8jeOApC3nFM_0.MinV - double_0 && tJVViqRqY6c75MsWs1N.V < rmoUMZRgU8jeOApC3nFM_0.MaxV + double_0)
			{
				return true;
			}
		}
		return false;
	}

	private static double Cross(Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> a, Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> b)
	{
		double num = a.Item2.U - a.Item1.U;
		double num2 = a.Item2.V - a.Item1.V;
		double num3 = b.Item2.U - b.Item1.U;
		double num4 = b.Item2.V - b.Item1.V;
		double num5 = Math.Sqrt(num * num + num2 * num2);
		double num6 = Math.Sqrt(num3 * num3 + num4 * num4);
		if (!(num5 >= 1E-09) || !(num6 >= 1E-09))
		{
			return 0.0;
		}
		return (num * num4 - num2 * num3) / (num5 * num6);
	}

	private static double KZViotwA0em(Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> tuple_0)
	{
		return Distance(tuple_0.Item1, tuple_0.Item2);
	}

	private static double Distance(TJVViqRqY6c75MsWs1N1 a, TJVViqRqY6c75MsWs1N1 b)
	{
		double num = b.U - a.U;
		double num2 = b.V - a.V;
		return Math.Sqrt(num * num + num2 * num2);
	}

	private static TJVViqRqY6c75MsWs1N1 pP9iozbvt79(TJVViqRqY6c75MsWs1N1 tjvviqRqY6c75MsWs1N1_0, TJVViqRqY6c75MsWs1N1 tjvviqRqY6c75MsWs1N1_1, double double_0)
	{
		return new TJVViqRqY6c75MsWs1N1(tjvviqRqY6c75MsWs1N1_0.U + (tjvviqRqY6c75MsWs1N1_1.U - tjvviqRqY6c75MsWs1N1_0.U) * double_0, tjvviqRqY6c75MsWs1N1_0.V + (tjvviqRqY6c75MsWs1N1_1.V - tjvviqRqY6c75MsWs1N1_0.V) * double_0);
	}

	private static double I1wikVaROpk(ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, double double_0, double double_1)
	{
		double num = Math.Min(double_0, double_1);
		double num2 = Math.Max(double_0, double_1);
		double num3 = double.MinValue;
		foreach (OBwbo3Rqatg8DlGA9lrn edge in ck8DUvRqXWkeC8KXBSki_0.Edges)
		{
			double num4 = Math.Min(edge.First.U, edge.Second.U);
			if (!(Math.Max(edge.First.U, edge.Second.U) < num) && !(num4 > num2))
			{
				num3 = Math.Max(num3, hsbikUAiY34(edge, num, num2, bool_0: true));
			}
		}
		if (num3 == double.MinValue)
		{
			num3 = Math.Max(ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(num), ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(num2));
		}
		return num3;
	}

	private static double PKNiknZGnfA(ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, double double_0, double double_1)
	{
		double num = Math.Min(double_0, double_1);
		double num2 = Math.Max(double_0, double_1);
		double num3 = double.MinValue;
		foreach (OBwbo3Rqatg8DlGA9lrn concreteEdge in ck8DUvRqXWkeC8KXBSki_0.ConcreteEdges)
		{
			double num4 = Math.Min(concreteEdge.First.U, concreteEdge.Second.U);
			if (!(Math.Max(concreteEdge.First.U, concreteEdge.Second.U) < num) && !(num4 > num2))
			{
				num3 = Math.Max(num3, hsbikUAiY34(concreteEdge, num, num2, bool_0: true));
			}
		}
		if (num3 == double.MinValue)
		{
			return Math.Max(ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(num), ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(num2));
		}
		return num3;
	}

	private static double PdPiksG07xY(ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, double double_0, double double_1)
	{
		double num = Math.Min(double_0, double_1);
		double num2 = Math.Max(double_0, double_1);
		double num3 = double.MaxValue;
		foreach (OBwbo3Rqatg8DlGA9lrn edge in ck8DUvRqXWkeC8KXBSki_0.Edges)
		{
			double num4 = Math.Min(edge.First.U, edge.Second.U);
			if (!(Math.Max(edge.First.U, edge.Second.U) < num) && !(num4 > num2))
			{
				num3 = Math.Min(num3, hsbikUAiY34(edge, num, num2, bool_0: false));
			}
		}
		if (num3 == double.MaxValue)
		{
			return ck8DUvRqXWkeC8KXBSki_0.sSFRqy4tWdx((num + num2) * 0.5);
		}
		return num3;
	}

	private static double aCkikHIhquK(ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, double double_0, double double_1)
	{
		double num = Math.Min(double_0, double_1);
		double num2 = Math.Max(double_0, double_1);
		double num3 = double.MaxValue;
		foreach (OBwbo3Rqatg8DlGA9lrn edge in ck8DUvRqXWkeC8KXBSki_0.Edges)
		{
			double num4 = Math.Min(edge.First.U, edge.Second.U);
			if (!(Math.Max(edge.First.U, edge.Second.U) < num) && !(num4 > num2))
			{
				num3 = Math.Min(num3, hsbikUAiY34(edge, num, num2, bool_0: false));
			}
		}
		if (num3 == double.MaxValue)
		{
			num3 = Math.Min(ck8DUvRqXWkeC8KXBSki_0.sSFRqy4tWdx(num), ck8DUvRqXWkeC8KXBSki_0.sSFRqy4tWdx(num2));
		}
		return num3;
	}

	private static double hsbikUAiY34(OBwbo3Rqatg8DlGA9lrn obwbo3Rqatg8DlGA9lrn_0, double double_0, double double_1, bool bool_0)
	{
		double num = obwbo3Rqatg8DlGA9lrn_0.Second.U - obwbo3Rqatg8DlGA9lrn_0.First.U;
		if (Math.Abs(num) >= 1E-09)
		{
			double num2 = lf4ioQbiowd(double_0, Math.Min(obwbo3Rqatg8DlGA9lrn_0.First.U, obwbo3Rqatg8DlGA9lrn_0.Second.U), Math.Max(obwbo3Rqatg8DlGA9lrn_0.First.U, obwbo3Rqatg8DlGA9lrn_0.Second.U));
			double num3 = lf4ioQbiowd(double_1, Math.Min(obwbo3Rqatg8DlGA9lrn_0.First.U, obwbo3Rqatg8DlGA9lrn_0.Second.U), Math.Max(obwbo3Rqatg8DlGA9lrn_0.First.U, obwbo3Rqatg8DlGA9lrn_0.Second.U));
			double val = obwbo3Rqatg8DlGA9lrn_0.First.V + (obwbo3Rqatg8DlGA9lrn_0.Second.V - obwbo3Rqatg8DlGA9lrn_0.First.V) * (num2 - obwbo3Rqatg8DlGA9lrn_0.First.U) / num;
			double val2 = obwbo3Rqatg8DlGA9lrn_0.First.V + (obwbo3Rqatg8DlGA9lrn_0.Second.V - obwbo3Rqatg8DlGA9lrn_0.First.V) * (num3 - obwbo3Rqatg8DlGA9lrn_0.First.U) / num;
			if (!bool_0)
			{
				return Math.Min(val, val2);
			}
			return Math.Max(val, val2);
		}
		if (!bool_0)
		{
			return Math.Min(obwbo3Rqatg8DlGA9lrn_0.First.V, obwbo3Rqatg8DlGA9lrn_0.Second.V);
		}
		return Math.Max(obwbo3Rqatg8DlGA9lrn_0.First.V, obwbo3Rqatg8DlGA9lrn_0.Second.V);
	}

	private void CiTikLDc4S5(View view_0, ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, IList<Pr1w1MRq7RDcLucCKXMR> ilist_0, out nXGr68RgyE5hFni8E4iy nXGr68RgyE5hFni8E4iy_0, out nXGr68RgyE5hFni8E4iy nXGr68RgyE5hFni8E4iy_1)
	{
		DDaa14RqttpvkAjgPbTe bounds = ck8DUvRqXWkeC8KXBSki_0.Bounds;
		double yJNRKCIMQD4 = TrlioGF4xTn(5.0);
		List<OBwbo3Rqatg8DlGA9lrn> source = ck8DUvRqXWkeC8KXBSki_0.HorizontalEdges.Where((OBwbo3Rqatg8DlGA9lrn edge) => edge.Reference != null && !(edge.LengthU < TrlioGF4xTn(300.0)) && Math.Abs(edge.CenterV - ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(edge.CenterU)) <= yJNRKCIMQD4).ToList();
		nXGr68RgyE5hFni8E4iy_0 = null;
		nXGr68RgyE5hFni8E4iy_1 = null;
		OBwbo3Rqatg8DlGA9lrn oBwbo3Rqatg8DlGA9lrn = source.OrderByDescending((OBwbo3Rqatg8DlGA9lrn edge) => edge.CenterV).FirstOrDefault();
		if (oBwbo3Rqatg8DlGA9lrn != null && Math.Abs(oBwbo3Rqatg8DlGA9lrn.CenterV - bounds.MaxV) <= TrlioGF4xTn(20.0))
		{
			nXGr68RgyE5hFni8E4iy_0 = V4DikCXgxyV(ck8DUvRqXWkeC8KXBSki_0, ilist_0, oBwbo3Rqatg8DlGA9lrn);
		}
		OBwbo3Rqatg8DlGA9lrn oBwbo3Rqatg8DlGA9lrn2 = source.OrderBy((OBwbo3Rqatg8DlGA9lrn edge) => edge.CenterV).FirstOrDefault();
		if (oBwbo3Rqatg8DlGA9lrn2 != null && (nXGr68RgyE5hFni8E4iy_0 == null || oBwbo3Rqatg8DlGA9lrn2.CenterV < nXGr68RgyE5hFni8E4iy_0.V - TrlioGF4xTn(100.0)))
		{
			nXGr68RgyE5hFni8E4iy_1 = V4DikCXgxyV(ck8DUvRqXWkeC8KXBSki_0, ilist_0, oBwbo3Rqatg8DlGA9lrn2);
		}
		if (nXGr68RgyE5hFni8E4iy_0 == null)
		{
			double double_ = (nXGr68RgyE5hFni8E4iy_1?.V ?? bounds.MinV) + TrlioGF4xTn(100.0);
			nXGr68RgyE5hFni8E4iy_0 = F7likiNpA26(view_0, double_, bounds.MaxV + TrlioGF4xTn(800.0), bounds.MaxV);
		}
		if (nXGr68RgyE5hFni8E4iy_1 == null)
		{
			double double_2 = (nXGr68RgyE5hFni8E4iy_0?.V ?? bounds.MaxV) - TrlioGF4xTn(100.0);
			nXGr68RgyE5hFni8E4iy_1 = F7likiNpA26(view_0, bounds.MinV - TrlioGF4xTn(300.0), double_2, double.NaN);
		}
		Log(string.Format(CultureInfo.InvariantCulture, "LANDING upper={0} lower={1}", (nXGr68RgyE5hFni8E4iy_0 != null) ? (((!nXGr68RgyE5hFni8E4iy_0.FromLevel) ? "slab " : "level ") + nXGr68RgyE5hFni8E4iy_0.V.ToString("F3", CultureInfo.InvariantCulture)) : "none", (nXGr68RgyE5hFni8E4iy_1 != null) ? (((!nXGr68RgyE5hFni8E4iy_1.FromLevel) ? "slab " : "level ") + nXGr68RgyE5hFni8E4iy_1.V.ToString("F3", CultureInfo.InvariantCulture)) : "none"));
	}

	private static nXGr68RgyE5hFni8E4iy V4DikCXgxyV(ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, IList<Pr1w1MRq7RDcLucCKXMR> ilist_0, OBwbo3Rqatg8DlGA9lrn obwbo3Rqatg8DlGA9lrn_0)
	{
		double GWbRKeaLNfH = obwbo3Rqatg8DlGA9lrn_0.CenterV;
		double xY5RKl1dMM6 = Math.Min(obwbo3Rqatg8DlGA9lrn_0.First.U, obwbo3Rqatg8DlGA9lrn_0.Second.U);
		double blJRKMaEF34 = Math.Max(obwbo3Rqatg8DlGA9lrn_0.First.U, obwbo3Rqatg8DlGA9lrn_0.Second.U);
		OBwbo3Rqatg8DlGA9lrn oBwbo3Rqatg8DlGA9lrn = (from edge in ck8DUvRqXWkeC8KXBSki_0.HorizontalEdges
			where !(edge.LengthU < TrlioGF4xTn(200.0)) && edge.CenterV < GWbRKeaLNfH - TrlioGF4xTn(30.0) && edge.CenterV > GWbRKeaLNfH - TrlioGF4xTn(400.0) && Math.Max(edge.First.U, edge.Second.U) > xY5RKl1dMM6 && Math.Min(edge.First.U, edge.Second.U) < blJRKMaEF34 && Math.Abs(edge.CenterV - ck8DUvRqXWkeC8KXBSki_0.sSFRqy4tWdx(edge.CenterU)) <= TrlioGF4xTn(5.0)
			orderby edge.CenterV descending
			select edge).FirstOrDefault();
		return new nXGr68RgyE5hFni8E4iy
		{
			V = GWbRKeaLNfH,
			SurfaceEdge = obwbo3Rqatg8DlGA9lrn_0,
			SurfaceRef = HtfioXtwljm(ck8DUvRqXWkeC8KXBSki_0, ilist_0, GWbRKeaLNfH),
			BottomRef = ((oBwbo3Rqatg8DlGA9lrn != null) ? HtfioXtwljm(ck8DUvRqXWkeC8KXBSki_0, ilist_0, oBwbo3Rqatg8DlGA9lrn.CenterV) : null),
			FromLevel = false
		};
	}

	private nXGr68RgyE5hFni8E4iy F7likiNpA26(View view_0, double double_0, double double_1, double double_2)
	{
		Level level = null;
		double num = 0.0;
		double num2 = double.MaxValue;
		foreach (Level item in new FilteredElementCollector(qV2ikvCc1yK).OfClass(typeof(Level)).Cast<Level>())
		{
			double num3;
			try
			{
				num3 = BKRiov1cHxB(view_0, new XYZ(0.0, 0.0, item.ProjectElevation));
			}
			catch
			{
				continue;
			}
			if (!(num3 < double_0) && !(num3 > double_1))
			{
				double num4 = ((!double.IsNaN(double_2)) ? Math.Abs(num3 - double_2) : (0.0 - num3));
				if (num4 < num2)
				{
					num2 = num4;
					level = item;
					num = num3;
				}
			}
		}
		if (level != null)
		{
			return new nXGr68RgyE5hFni8E4iy
			{
				V = num,
				SurfaceRef = new IcOd2hRg91XBAsQyTobm(num, new Reference(level), bool_1: false, 0.0),
				FromLevel = true
			};
		}
		return null;
	}

	private static Pr1w1MRq7RDcLucCKXMR uB1ike57xST(ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, double double_0)
	{
		return (from item in ck8DUvRqXWkeC8KXBSki_0.PointReferences
			where item.IsStep && item.Reference != null && Math.Abs(item.Point.U - double_0) > TrlioGF4xTn(3.0) && Math.Abs(item.Point.U - double_0) <= TrlioGF4xTn(40.0) && item.Point.V >= ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(item.Point.U) - TrlioGF4xTn(5.0) && item.Point.V <= ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(item.Point.U) + TrlioGF4xTn(400.0)
			orderby Math.Abs(item.Point.U - double_0), item.Point.V
			select item).FirstOrDefault();
	}

	private Tuple<double, double> gkxikl0LHUB(View view_0, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0)
	{
		double minV = ddaa14RqttpvkAjgPbTe_0.MinV;
		double maxV = ddaa14RqttpvkAjgPbTe_0.MaxV;
		try
		{
			foreach (Element item in new FilteredElementCollector(qV2ikvCc1yK, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType())
			{
				rmoUMZRgU8jeOApC3nFM rmoUMZRgU8jeOApC3nFM2 = JVSikxRHi77(view_0, item.get_BoundingBox(view_0));
				if (rmoUMZRgU8jeOApC3nFM2 != null && !(rmoUMZRgU8jeOApC3nFM2.MaxU < ddaa14RqttpvkAjgPbTe_0.MinU - TrlioGF4xTn(50.0)) && !(rmoUMZRgU8jeOApC3nFM2.MinU > ddaa14RqttpvkAjgPbTe_0.MaxU + TrlioGF4xTn(50.0)))
				{
					if (rmoUMZRgU8jeOApC3nFM2.MinV < minV && rmoUMZRgU8jeOApC3nFM2.MinV > ddaa14RqttpvkAjgPbTe_0.MinV - TrlioGF4xTn(1000.0))
					{
						minV = rmoUMZRgU8jeOApC3nFM2.MinV;
					}
					if (rmoUMZRgU8jeOApC3nFM2.MaxV > maxV && rmoUMZRgU8jeOApC3nFM2.MaxV < ddaa14RqttpvkAjgPbTe_0.MaxV + TrlioGF4xTn(1000.0))
					{
						maxV = rmoUMZRgU8jeOApC3nFM2.MaxV;
					}
				}
			}
		}
		catch
		{
		}
		return Tuple.Create(minV, maxV);
	}

	private static double EV3ikMPH8h9(View view_0, cC5kvLRO5E0ErtmCTFPJ cC5kvLRO5E0ErtmCTFPJ_0)
	{
		double num = double.NaN;
		Grid[] array = new Grid[2]
		{
			cC5kvLRO5E0ErtmCTFPJ_0?.GridLeft,
			cC5kvLRO5E0ErtmCTFPJ_0?.GridRight
		};
		foreach (Grid grid in array)
		{
			if (grid == null)
			{
				continue;
			}
			try
			{
				Curve curve = grid.GetCurvesInView(DatumExtentType.ViewSpecific, view_0)?.FirstOrDefault();
				if (!(curve == null))
				{
					double num2 = Math.Max(BKRiov1cHxB(view_0, curve.GetEndPoint(0)), BKRiov1cHxB(view_0, curve.GetEndPoint(1)));
					num = (double.IsNaN(num) ? num2 : Math.Min(num, num2));
				}
			}
			catch
			{
			}
		}
		return num;
	}

	private static bool HhMik9T2YHE(ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki_0, TJVViqRqY6c75MsWs1N1 tjvviqRqY6c75MsWs1N1_0, bool bool_0 = false)
	{
		DDaa14RqttpvkAjgPbTe bounds = ck8DUvRqXWkeC8KXBSki_0.Bounds;
		double num = TrlioGF4xTn(15.0);
		if (tjvviqRqY6c75MsWs1N1_0.U < bounds.MinU - num || !(tjvviqRqY6c75MsWs1N1_0.U <= bounds.MaxU + num) || !(tjvviqRqY6c75MsWs1N1_0.V <= ck8DUvRqXWkeC8KXBSki_0.jeORqIu5mUu(tjvviqRqY6c75MsWs1N1_0.U) + num) || !(tjvviqRqY6c75MsWs1N1_0.V >= ck8DUvRqXWkeC8KXBSki_0.sSFRqy4tWdx(tjvviqRqY6c75MsWs1N1_0.U) - num))
		{
			if (bool_0 && ck8DUvRqXWkeC8KXBSki_0.BeamBounds.HasValue)
			{
				DDaa14RqttpvkAjgPbTe beamBounds = ck8DUvRqXWkeC8KXBSki_0.BeamBounds;
				if (!(tjvviqRqY6c75MsWs1N1_0.U < beamBounds.MinU - num) && tjvviqRqY6c75MsWs1N1_0.U <= beamBounds.MaxU + num && tjvviqRqY6c75MsWs1N1_0.V >= beamBounds.MinV - num && tjvviqRqY6c75MsWs1N1_0.V <= beamBounds.MaxV + num)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private static rmoUMZRgU8jeOApC3nFM JVSikxRHi77(View view_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		if (boundingBoxXYZ_0 == null)
		{
			return null;
		}
		DDaa14RqttpvkAjgPbTe dDaa14RqttpvkAjgPbTe = new DDaa14RqttpvkAjgPbTe();
		FH4i4Eayg4J(view_0, boundingBoxXYZ_0, dDaa14RqttpvkAjgPbTe);
		if (!dDaa14RqttpvkAjgPbTe.HasValue)
		{
			return null;
		}
		return new rmoUMZRgU8jeOApC3nFM(dDaa14RqttpvkAjgPbTe.MinU, dDaa14RqttpvkAjgPbTe.MaxU, dDaa14RqttpvkAjgPbTe.MinV, dDaa14RqttpvkAjgPbTe.MaxV);
	}

	public StairAnnotScene zldikmhYjfp(ViewSection viewSection_0, Element element_0, StairSectionAnnotationSettings stairSectionAnnotationSettings_0)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		StairAnnotScene stairAnnotScene = Kjki4fAI3PL(viewSection_0, element_0, stairSectionAnnotationSettings_0);
		stairAnnotScene.Dimensions.Clear();
		stairAnnotScene.SpotElevations.Clear();
		stairAnnotScene.Tags.Clear();
		stairAnnotScene.Notes.Clear();
		if (viewSection_0 == null || element_0 == null || stairSectionAnnotationSettings_0 == null)
		{
			return stairAnnotScene;
		}
		stairAnnotScene.PaperMm = fGwiow2DAQH(1.0, Math.Max(1, viewSection_0.Scale));
		try
		{
			fO1ikRAE8DB(viewSection_0, element_0, stairAnnotScene);
		}
		catch (Exception ex)
		{
			Log("PREVIEW rebars error: " + ex.Message);
		}
		try
		{
			RgoikDZhk3o(viewSection_0, stairAnnotScene);
		}
		catch (Exception ex2)
		{
			Log("PREVIEW grids error: " + ex2.Message);
		}
		if (qV2ikvCc1yK.IsModifiable || qV2ikvCc1yK.IsReadOnly)
		{
			stairAnnotScene.Message = "Không chạy thử được (tài liệu đang bận) - chỉ hiện hình học.";
			stairAnnotScene.Bounds = ARYikbspdO4(stairAnnotScene);
			return stairAnnotScene;
		}
		HashSet<long> hashSet_ = new HashSet<long>(jRvikjEZIJf(viewSection_0).Select((Func<Element, long>)((Element element) => element.Id.bqynAg4Pog4())));
		using (Transaction transaction = new Transaction(qV2ikvCc1yK, "HT - Xem trước ghi chú cầu thang"))
		{
			FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
			failureHandlingOptions.SetFailuresPreprocessor(new mr2d85RgkHlkAl3Dpcfe());
			failureHandlingOptions.SetClearAfterRollback(bFlag: true);
			transaction.SetFailureHandlingOptions(failureHandlingOptions);
			transaction.Start();
			try
			{
				StairAnnotationResult stairAnnotationResult2 = gjDi4rZlsk5(viewSection_0, element_0, stairSectionAnnotationSettings_0);
				qV2ikvCc1yK.Regenerate();
				DvVikNTOHXN(viewSection_0, hashSet_, stairAnnotScene);
				stairAnnotScene.IsLive = true;
				if (stairAnnotationResult2.Warnings.Count > 0)
				{
					stairAnnotScene.Message = "Cảnh báo: " + string.Join(" | ", stairAnnotationResult2.Warnings.Take(3));
				}
			}
			catch (Exception ex3)
			{
				stairAnnotScene.Message = "Chạy thử lỗi: " + ex3.Message;
				Log("PREVIEW error: " + ex3);
			}
			finally
			{
				if (transaction.GetStatus() == TransactionStatus.Started)
				{
					transaction.RollBack();
				}
			}
		}
		k2ZikBxT60w.Clear();
		stairAnnotScene.Bounds = ARYikbspdO4(stairAnnotScene);
		return stairAnnotScene;
	}

	private IEnumerable<Element> jRvikjEZIJf(View view_0)
	{
		return (from element in new FilteredElementCollector(qV2ikvCc1yK, view_0.Id).WhereElementIsNotElementType()
			where element is Dimension || element is IndependentTag || element is TextNote
			select element).ToList();
	}

	private void DvVikNTOHXN(View view_0, HashSet<long> hashSet_0, StairAnnotScene stairAnnotScene_0)
	{
		foreach (Element item in jRvikjEZIJf(view_0))
		{
			if (hashSet_0.Contains(item.Id.bqynAg4Pog4()))
			{
				continue;
			}
			try
			{
				if (!(item is SpotDimension object_))
				{
					if (!(item is Dimension dimension_))
					{
						if (item is TextNote object_2)
						{
							MWqik3tr8em(view_0, object_2, stairAnnotScene_0);
						}
					}
					else
					{
						WFJikcMj8aK(view_0, dimension_, stairAnnotScene_0);
					}
				}
				else
				{
					WBcikTAi5ru(view_0, object_, stairAnnotScene_0);
				}
			}
			catch (Exception ex)
			{
				Log("PREVIEW read error id=" + item.Id.bqynAg4Pog4() + " " + ex.Message);
			}
		}
		foreach (uGs9vVRg1xqaxsLhQtOX item2 in q56ikrnQNug)
		{
			if (qV2ikvCc1yK.GetElement(item2.TagId) is IndependentTag independentTag_)
			{
				try
				{
					cRMikZd0riT(view_0, independentTag_, item2, stairAnnotScene_0);
				}
				catch (Exception ex2)
				{
					Log("PREVIEW tag read error key=" + item2.Key + " " + ex2.Message);
				}
			}
		}
	}

	private static void WFJikcMj8aK(View view_0, Dimension dimension_0, StairAnnotScene stairAnnotScene_0)
	{
		Line line = dimension_0.Curve as Line;
		if (line == null)
		{
			return;
		}
		XYZ direction = line.Direction;
		double value = direction.DotProduct(view_0.RightDirection);
		double value2 = direction.DotProduct(view_0.UpDirection);
		bool XmCRKBin4E4 = Math.Abs(value) >= Math.Abs(value2);
		List<XYZ> list = new List<XYZ>();
		if (dimension_0.NumberOfSegments != 0)
		{
			foreach (DimensionSegment segment in dimension_0.Segments)
			{
				double valueOrDefault = segment.Value.GetValueOrDefault();
				list.Add(segment.Origin - direction * (valueOrDefault * 0.5));
				list.Add(segment.Origin + direction * (valueOrDefault * 0.5));
			}
		}
		else
		{
			double valueOrDefault2 = dimension_0.Value.GetValueOrDefault();
			list.Add(dimension_0.Origin - direction * (valueOrDefault2 * 0.5));
			list.Add(dimension_0.Origin + direction * (valueOrDefault2 * 0.5));
		}
		List<double> list2 = new List<double>();
		foreach (double item in from point in list
			select XmCRKBin4E4 ? AEbiobuMmm8(view_0, point) : BKRiov1cHxB(view_0, point) into c
			orderby c
			select c)
		{
			if (list2.Count == 0 || Math.Abs(item - list2[list2.Count - 1]) > 0.0001)
			{
				list2.Add(item);
			}
		}
		if (list2.Count >= 2)
		{
			XYZ xyz_ = ((dimension_0.NumberOfSegments == 0) ? dimension_0.Origin : dimension_0.Segments.get_Item(0).Origin);
			stairAnnotScene_0.Dimensions.Add(new StairAnnotDimension
			{
				IsHorizontal = XmCRKBin4E4,
				Coordinates = list2,
				LineCoordinate = (XmCRKBin4E4 ? BKRiov1cHxB(view_0, xyz_) : AEbiobuMmm8(view_0, xyz_)),
				Label = (dimension_0.Name ?? string.Empty)
			});
		}
	}

	private static void WBcikTAi5ru(View view_0, object object_1, StairAnnotScene stairAnnotScene_0)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		rmoUMZRgU8jeOApC3nFM rmoUMZRgU8jeOApC3nFM2 = JVSikxRHi77(view_0, ((Element)object_1).get_BoundingBox(view_0));
		XYZ xYZ = null;
		try
		{
			xYZ = ((Dimension)object_1).Origin;
		}
		catch
		{
		}
		double num = ((xYZ != null) ? BKRiov1cHxB(view_0, xYZ) : (rmoUMZRgU8jeOApC3nFM2?.MinV ?? 0.0));
		double num2 = ((xYZ != null) ? AEbiobuMmm8(view_0, xYZ) : (rmoUMZRgU8jeOApC3nFM2?.MaxU ?? 0.0));
		double num3 = rmoUMZRgU8jeOApC3nFM2?.MinU ?? num2;
		try
		{
			XYZ leaderEndPosition = ((Dimension)object_1).LeaderEndPosition;
			if (leaderEndPosition != null)
			{
				num3 = AEbiobuMmm8(view_0, leaderEndPosition);
			}
		}
		catch
		{
		}
		string text = null;
		try
		{
			text = ((Dimension)object_1).ValueString;
		}
		catch
		{
		}
		if (string.IsNullOrWhiteSpace(text) && xYZ != null)
		{
			text = UnitUtils.ConvertFromInternalUnits(xYZ.Z, UnitTypeId.Meters).ToString("+0.000;-0.000;+0.000", CultureInfo.InvariantCulture);
		}
		stairAnnotScene_0.SpotElevations.Add(new StairAnnotSpotElevation
		{
			Point = new Point(num2, num),
			LeaderU = num3,
			Text = (text ?? string.Empty),
			Side = ((num3 >= num2) ? 1.0 : (-1.0))
		});
	}

	private static void MWqik3tr8em(View view_0, object object_1, StairAnnotScene stairAnnotScene_0)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		rmoUMZRgU8jeOApC3nFM rmoUMZRgU8jeOApC3nFM2 = JVSikxRHi77(view_0, ((Element)object_1).get_BoundingBox(view_0));
		if (rmoUMZRgU8jeOApC3nFM2 != null)
		{
			stairAnnotScene_0.Notes.Add(new StairAnnotNote
			{
				Text = (((TextElement)object_1).Text ?? string.Empty).Trim(),
				Rect = new Rect(rmoUMZRgU8jeOApC3nFM2.MinU, rmoUMZRgU8jeOApC3nFM2.MinV, rmoUMZRgU8jeOApC3nFM2.MaxU - rmoUMZRgU8jeOApC3nFM2.MinU, rmoUMZRgU8jeOApC3nFM2.MaxV - rmoUMZRgU8jeOApC3nFM2.MinV)
			});
		}
	}

	private void cRMikZd0riT(View view_0, IndependentTag independentTag_0, uGs9vVRg1xqaxsLhQtOX uGs9vVRg1xqaxsLhQtOX_0, StairAnnotScene stairAnnotScene_0)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		XYZ tagHeadPosition = independentTag_0.TagHeadPosition;
		double num = AEbiobuMmm8(view_0, tagHeadPosition);
		double num2 = BKRiov1cHxB(view_0, tagHeadPosition);
		StairAnnotTag stairAnnotTag2 = new StairAnnotTag
		{
			Key = uGs9vVRg1xqaxsLhQtOX_0.Key,
			TagNumber = uGs9vVRg1xqaxsLhQtOX_0.Key,
			TagSpec = iThikPDkaSo(uGs9vVRg1xqaxsLhQtOX_0.Rebar),
			Head = new Point(num, num2),
			LabelRect = new Rect(num + uGs9vVRg1xqaxsLhQtOX_0.DxMin, num2 + uGs9vVRg1xqaxsLhQtOX_0.DyMin, Math.Max(1E-06, uGs9vVRg1xqaxsLhQtOX_0.DxMax - uGs9vVRg1xqaxsLhQtOX_0.DxMin), Math.Max(1E-06, uGs9vVRg1xqaxsLhQtOX_0.DyMax - uGs9vVRg1xqaxsLhQtOX_0.DyMin)),
			IsOverridden = uGs9vVRg1xqaxsLhQtOX_0.Manual
		};
		XYZ xYZ = null;
		foreach (Reference taggedReference in independentTag_0.GetTaggedReferences())
		{
			try
			{
				XYZ leaderEnd = independentTag_0.GetLeaderEnd(taggedReference);
				stairAnnotTag2.Targets.Add(new Point(AEbiobuMmm8(view_0, leaderEnd), BKRiov1cHxB(view_0, leaderEnd)));
			}
			catch
			{
			}
			if (xYZ != null)
			{
				continue;
			}
			try
			{
				if (independentTag_0.HasLeaderElbow(taggedReference))
				{
					xYZ = independentTag_0.GetLeaderElbow(taggedReference);
				}
			}
			catch
			{
			}
		}
		if (stairAnnotTag2.Targets.Count == 0)
		{
			stairAnnotTag2.Targets.AddRange(((IEnumerable<TJVViqRqY6c75MsWs1N1>)uGs9vVRg1xqaxsLhQtOX_0.Targets).Select((Func<TJVViqRqY6c75MsWs1N1, Point>)((TJVViqRqY6c75MsWs1N1 point) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				return new Point(point.U, point.V);
			})));
		}
		if (stairAnnotTag2.Targets.Count != 0)
		{
			stairAnnotTag2.Target = stairAnnotTag2.Targets[0];
			Point elbow;
			if (xYZ == null)
			{
				Point target = stairAnnotTag2.Target;
				elbow = new Point(target.X, num2);
			}
			else
			{
				elbow = new Point(AEbiobuMmm8(view_0, xYZ), BKRiov1cHxB(view_0, xYZ));
			}
			stairAnnotTag2.Elbow = elbow;
			stairAnnotTag2.Text = stairAnnotTag2.TagNumber + " " + stairAnnotTag2.TagSpec;
			stairAnnotScene_0.Tags.Add(stairAnnotTag2);
		}
	}

	private string iThikPDkaSo(Rebar rebar_0)
	{
		if (rebar_0 == null)
		{
			return string.Empty;
		}
		double num = 0.0;
		try
		{
			Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
			if (parameter != null && parameter.HasValue)
			{
				num = AR6iohhvHNx(parameter.AsDouble());
			}
		}
		catch
		{
		}
		double num2 = 0.0;
		try
		{
			num2 = AR6iohhvHNx(rebar_0.MaxSpacing);
		}
		catch
		{
		}
		string text = ((num <= 0.0) ? "Ø?" : ("Ø" + Math.Round(num).ToString(CultureInfo.InvariantCulture)));
		if (num2 > 1.0)
		{
			text = text + "a" + Math.Round(num2).ToString(CultureInfo.InvariantCulture);
		}
		return text;
	}

	private void fO1ikRAE8DB(View view_0, Element element_0, StairAnnotScene stairAnnotScene_0)
	{
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		List<Rebar> list = a8Ui4IpDf0N(view_0, element_0.Id);
		if (list.Count == 0)
		{
			return;
		}
		ck8DUvRqXWkeC8KXBSki ck8DUvRqXWkeC8KXBSki2 = ((!(view_0 is ViewSection viewSection_)) ? null : BbJi48pCseF(viewSection_, element_0, list));
		DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_ = x7ci4K27nyG(view_0);
		stairAnnotScene_0.Rebars.Clear();
		stairAnnotScene_0.Dots.Clear();
		HashSet<string> hashSet = new HashSet<string>();
		double num = TrlioGF4xTn(60.0);
		foreach (Rebar item3 in list)
		{
			string text = I10ioPre47c(item3);
			bool isTop = lxGioZ3c4ZC(text, out var bool_) & bool_;
			bool bool_2 = E4Vio3HBtqZ(text);
			foreach (pX9cnQRg0BZysaIIWDFk item4 in e9cioW1fc4c(view_0, item3, bool_0: true))
			{
				jYmUGKRq996guvMsHeYM projection = item4.Projection;
				TJVViqRqY6c75MsWs1N1 tJVViqRqY6c75MsWs1N = null;
				if (projection.ProjectedSpan >= num)
				{
					if (ck8DUvRqXWkeC8KXBSki2 != null && projection.MaxU - projection.MinU <= num && projection.Segments.Any((Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> segment) => KZViotwA0em(segment) <= TrlioGF4xTn(5.0)))
					{
						tJVViqRqY6c75MsWs1N = FtriouRa00i(projection, ck8DUvRqXWkeC8KXBSki2, bool_2);
					}
				}
				else
				{
					tJVViqRqY6c75MsWs1N = new TJVViqRqY6c75MsWs1N1((projection.MinU + projection.MaxU) * 0.5, (projection.MinV + projection.MaxV) * 0.5);
				}
				if (tJVViqRqY6c75MsWs1N == null)
				{
					foreach (Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> segment in projection.Segments)
					{
						Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> tuple = sU9ikJPvfpy(segment, ddaa14RqttpvkAjgPbTe_);
						if (tuple != null && !(KZViotwA0em(tuple) < TrlioGF4xTn(2.0)))
						{
							string item = string.Join("_", new double[4]
							{
								tuple.Item1.U,
								tuple.Item1.V,
								tuple.Item2.U,
								tuple.Item2.V
							}.Select((double value) => Math.Round(value, 3).ToString(CultureInfo.InvariantCulture)));
							if (hashSet.Add(item))
							{
								stairAnnotScene_0.Rebars.Add(new StairAnnotRebarItem
								{
									Points = new List<Point>
									{
										new Point(tuple.Item1.U, tuple.Item1.V),
										new Point(tuple.Item2.U, tuple.Item2.V)
									},
									IsTop = isTop,
									Role = text,
									TagNumber = dtLioROyUas(item3)
								});
							}
						}
					}
				}
				else
				{
					string item2 = "D" + Math.Round(tJVViqRqY6c75MsWs1N.U, 3).ToString(CultureInfo.InvariantCulture) + "_" + Math.Round(tJVViqRqY6c75MsWs1N.V, 3).ToString(CultureInfo.InvariantCulture);
					if (hashSet.Add(item2))
					{
						stairAnnotScene_0.Dots.Add(new Point(tJVViqRqY6c75MsWs1N.U, tJVViqRqY6c75MsWs1N.V));
					}
				}
			}
		}
	}

	private static Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> sU9ikJPvfpy(Tuple<TJVViqRqY6c75MsWs1N1, TJVViqRqY6c75MsWs1N1> tuple_0, DDaa14RqttpvkAjgPbTe ddaa14RqttpvkAjgPbTe_0)
	{
		if (tuple_0 == null || ddaa14RqttpvkAjgPbTe_0 == null || !ddaa14RqttpvkAjgPbTe_0.HasValue)
		{
			return tuple_0;
		}
		double u = tuple_0.Item1.U;
		double v = tuple_0.Item1.V;
		double num = tuple_0.Item2.U - u;
		double num2 = tuple_0.Item2.V - v;
		double num3 = 0.0;
		double num4 = 1.0;
		double[] array = new double[4]
		{
			0.0 - num,
			num,
			0.0 - num2,
			num2
		};
		double[] array2 = new double[4]
		{
			u - ddaa14RqttpvkAjgPbTe_0.MinU,
			ddaa14RqttpvkAjgPbTe_0.MaxU - u,
			v - ddaa14RqttpvkAjgPbTe_0.MinV,
			ddaa14RqttpvkAjgPbTe_0.MaxV - v
		};
		for (int i = 0; i < 4; i++)
		{
			if (Math.Abs(array[i]) >= 1E-12)
			{
				double num5 = array2[i] / array[i];
				if (array[i] >= 0.0)
				{
					if (!(num5 >= num3))
					{
						return null;
					}
					if (!(num5 >= num4))
					{
						num4 = num5;
					}
				}
				else
				{
					if (!(num5 <= num4))
					{
						return null;
					}
					if (num5 > num3)
					{
						num3 = num5;
					}
				}
			}
			else if (array2[i] < 0.0)
			{
				return null;
			}
		}
		return Tuple.Create(new TJVViqRqY6c75MsWs1N1(u + num * num3, v + num2 * num3), new TJVViqRqY6c75MsWs1N1(u + num * num4, v + num2 * num4));
	}

	private void RgoikDZhk3o(View view_0, StairAnnotScene stairAnnotScene_0)
	{
		List<StairAnnotGrid> list = new List<StairAnnotGrid>();
		foreach (Grid item in new FilteredElementCollector(qV2ikvCc1yK, view_0.Id).OfClass(typeof(Grid)).Cast<Grid>())
		{
			IList<Curve> list2 = null;
			try
			{
				list2 = item.GetCurvesInView(DatumExtentType.ViewSpecific, view_0);
			}
			catch
			{
			}
			Curve curve = list2?.FirstOrDefault();
			if (!(curve == null))
			{
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				double num = AEbiobuMmm8(view_0, endPoint);
				double num2 = BKRiov1cHxB(view_0, endPoint);
				double num3 = AEbiobuMmm8(view_0, endPoint2);
				double num4 = BKRiov1cHxB(view_0, endPoint2);
				if (!(Math.Abs(num - num3) > Math.Abs(num2 - num4)))
				{
					list.Add(new StairAnnotGrid
					{
						Name = item.Name,
						U = (num + num3) * 0.5,
						TopV = Math.Max(num2, num4),
						BotV = Math.Min(num2, num4)
					});
				}
			}
		}
		if (list.Count > 0)
		{
			stairAnnotScene_0.Grids.Clear();
			stairAnnotScene_0.Grids.AddRange(list.OrderBy((StairAnnotGrid item) => item.U));
		}
	}

	private static Rect ARYikbspdO4(StairAnnotScene stairAnnotScene_0)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		double wTKRKQryFOy = double.MaxValue;
		double fuKRK6hNjqh = double.MinValue;
		double UEKRKrjPFDJ = double.MaxValue;
		double G6uRKX6bXhj = double.MinValue;
		Action<double, double> action = (double u, double v) =>
		{
			wTKRKQryFOy = Math.Min(wTKRKQryFOy, u);
			fuKRK6hNjqh = Math.Max(fuKRK6hNjqh, u);
			UEKRKrjPFDJ = Math.Min(UEKRKrjPFDJ, v);
			G6uRKX6bXhj = Math.Max(G6uRKX6bXhj, v);
		};
		foreach (List<Point> polygon in stairAnnotScene_0.Polygons)
		{
			foreach (Point item in polygon)
			{
				Point current = item;
				action(current.X, current.Y);
			}
		}
		foreach (StairAnnotRebarItem rebar in stairAnnotScene_0.Rebars)
		{
			foreach (Point point2 in rebar.Points)
			{
				Point current2 = point2;
				action(current2.X, current2.Y);
			}
		}
		foreach (StairAnnotDimension dimension in stairAnnotScene_0.Dimensions)
		{
			foreach (double coordinate in dimension.Coordinates)
			{
				if (!dimension.IsHorizontal)
				{
					action(dimension.LineCoordinate, coordinate);
				}
				else
				{
					action(coordinate, dimension.LineCoordinate);
				}
			}
		}
		foreach (StairAnnotSpotElevation spotElevation in stairAnnotScene_0.SpotElevations)
		{
			Point point = spotElevation.Point;
			double x = point.X;
			point = spotElevation.Point;
			action(x, point.Y);
			double leaderU = spotElevation.LeaderU;
			point = spotElevation.Point;
			action(leaderU, point.Y);
		}
		Rect val;
		foreach (StairAnnotTag tag in stairAnnotScene_0.Tags)
		{
			val = tag.LabelRect;
			double left = val.Left;
			val = tag.LabelRect;
			action(left, val.Top);
			val = tag.LabelRect;
			double right = val.Right;
			val = tag.LabelRect;
			action(right, val.Bottom);
			foreach (Point target in tag.Targets)
			{
				Point current7 = target;
				action(current7.X, current7.Y);
			}
		}
		foreach (StairAnnotNote note in stairAnnotScene_0.Notes)
		{
			val = note.Rect;
			double left2 = val.Left;
			val = note.Rect;
			action(left2, val.Top);
			val = note.Rect;
			double right2 = val.Right;
			val = note.Rect;
			action(right2, val.Bottom);
		}
		foreach (StairAnnotGrid grid in stairAnnotScene_0.Grids)
		{
			action(grid.U, grid.TopV);
			action(grid.U, grid.BotV);
		}
		if (wTKRKQryFOy <= fuKRK6hNjqh)
		{
			return new Rect(wTKRKQryFOy, UEKRKrjPFDJ, fuKRK6hNjqh - wTKRKQryFOy, G6uRKX6bXhj - UEKRKrjPFDJ);
		}
		return stairAnnotScene_0.Bounds;
	}

	internal static bool PGMTJKQCX7MJ3QmvK5bL()
	{
		return Ay6VpNQCrnHrMiehceoI == null;
	}
}

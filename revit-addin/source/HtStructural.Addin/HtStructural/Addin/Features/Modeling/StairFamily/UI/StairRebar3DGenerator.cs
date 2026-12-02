using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class StairRebar3DGenerator
{
	private sealed class gONf6uhLrvF7hvOvC7ID
	{
		[CompilerGenerated]
		private int bhFhLXpHXXC;

		[CompilerGenerated]
		private XYZ RrGhL0QJrJA;

		[CompilerGenerated]
		private XYZ i3shL2D88gi;

		[CompilerGenerated]
		private XYZ x9EhLf6e89h;

		[CompilerGenerated]
		private double gNYhLIEAGPk;

		[CompilerGenerated]
		private double f2phLytheLb;

		[CompilerGenerated]
		private double uYmhLS3BqvG;

		private static object MHSI8yyDFX2PbVnDnYvc;

		public int SectionIndex
		{
			[CompilerGenerated]
			get
			{
				return bhFhLXpHXXC;
			}
			[CompilerGenerated]
			set
			{
				bhFhLXpHXXC = value;
			}
		}

		public XYZ StartMidMm
		{
			[CompilerGenerated]
			get
			{
				return RrGhL0QJrJA;
			}
			[CompilerGenerated]
			set
			{
				RrGhL0QJrJA = value;
			}
		}

		public XYZ DirU
		{
			[CompilerGenerated]
			get
			{
				return i3shL2D88gi;
			}
			[CompilerGenerated]
			set
			{
				i3shL2D88gi = value;
			}
		}

		public XYZ DirV
		{
			[CompilerGenerated]
			get
			{
				return x9EhLf6e89h;
			}
			[CompilerGenerated]
			set
			{
				x9EhLf6e89h = value;
			}
		}

		public double WidthMm
		{
			[CompilerGenerated]
			get
			{
				return gNYhLIEAGPk;
			}
			[CompilerGenerated]
			set
			{
				gNYhLIEAGPk = value;
			}
		}

		public double UKneeBotMm
		{
			[CompilerGenerated]
			get
			{
				return f2phLytheLb;
			}
			[CompilerGenerated]
			set
			{
				f2phLytheLb = value;
			}
		}

		public double Z0FamilyMm
		{
			[CompilerGenerated]
			get
			{
				return uYmhLS3BqvG;
			}
			[CompilerGenerated]
			set
			{
				uYmhLS3BqvG = value;
			}
		}

		internal static bool bDd3f9yDYhJ92XuiCAj8()
		{
			return MHSI8yyDFX2PbVnDnYvc == null;
		}
	}

	private sealed class vPcgMEhLWZQ1v20RXoCH
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9;

			public static Func<XYZ, XYZ> _003C_003E9__8_0;

			internal static _003C_003Ec H0RRQryW4fg2CEaYiGUq;

			static _003C_003Ec()
			{
				_003C_003E9 = new _003C_003Ec();
			}

			internal XYZ _003C_002Ector_003Eb__8_0(XYZ v)
			{
				return v;
			}

			internal static bool AUvckAyWoaQmoJYgBp4X()
			{
				return H0RRQryW4fg2CEaYiGUq == null;
			}
		}

		[CompilerGenerated]
		private Transform tk4hL8bRYJP = Transform.Identity;

		[CompilerGenerated]
		private Func<XYZ, XYZ> Q42hL5qCHUI = _003C_003Ec._003C_003E9__8_0 ?? (_003C_003Ec._003C_003E9__8_0 = _003C_003Ec._003C_003E9._003C_002Ector_003Eb__8_0);

		internal static object At25EEyDpZt0T4iLUjhB;

		public Transform CurveTransform
		{
			[CompilerGenerated]
			get
			{
				return tk4hL8bRYJP;
			}
			[CompilerGenerated]
			set
			{
				tk4hL8bRYJP = value;
			}
		}

		public Func<XYZ, XYZ> VectorTransform
		{
			[CompilerGenerated]
			get
			{
				return Q42hL5qCHUI;
			}
			[CompilerGenerated]
			set
			{
				Q42hL5qCHUI = value;
			}
		}

		internal static bool mnbknFyDtCTjGbK3PsSO()
		{
			return At25EEyDpZt0T4iLUjhB == null;
		}
	}

	private sealed class zbc6EqhLuMDvwH3SBGZR
	{
		[CompilerGenerated]
		private XYZ f8GhL17Zy3G;

		[CompilerGenerated]
		private double yrihL74Siri;

		[CompilerGenerated]
		private double JtghLOTMgML;

		[CompilerGenerated]
		private double rtWhLqrYsgb;

		[CompilerGenerated]
		private double XBbhLgMgKk7;

		[CompilerGenerated]
		private double cKahLau1LYt;

		[CompilerGenerated]
		private double R38hLK2uVSt;

		private static object tuf8vyybVbXLgGxiWWVi;

		public XYZ BarDir
		{
			[CompilerGenerated]
			get
			{
				return f8GhL17Zy3G;
			}
			[CompilerGenerated]
			set
			{
				f8GhL17Zy3G = value;
			}
		}

		public double MinXFt
		{
			[CompilerGenerated]
			get
			{
				return yrihL74Siri;
			}
			[CompilerGenerated]
			set
			{
				yrihL74Siri = value;
			}
		}

		public double MaxXFt
		{
			[CompilerGenerated]
			get
			{
				return JtghLOTMgML;
			}
			[CompilerGenerated]
			set
			{
				JtghLOTMgML = value;
			}
		}

		public double MinYFt
		{
			[CompilerGenerated]
			get
			{
				return rtWhLqrYsgb;
			}
			[CompilerGenerated]
			set
			{
				rtWhLqrYsgb = value;
			}
		}

		public double MaxYFt
		{
			[CompilerGenerated]
			get
			{
				return XBbhLgMgKk7;
			}
			[CompilerGenerated]
			set
			{
				XBbhLgMgKk7 = value;
			}
		}

		public double MinZFt
		{
			[CompilerGenerated]
			get
			{
				return cKahLau1LYt;
			}
			[CompilerGenerated]
			set
			{
				cKahLau1LYt = value;
			}
		}

		public double MaxZFt
		{
			[CompilerGenerated]
			get
			{
				return R38hLK2uVSt;
			}
			[CompilerGenerated]
			set
			{
				R38hLK2uVSt = value;
			}
		}

		internal static bool WaJ1Ilybn8fThLiXZDSP()
		{
			return tuf8vyybVbXLgGxiWWVi == null;
		}
	}

	private sealed class QE8oighLE8oKuXMRo1YJ : IFailuresPreprocessor
	{
		internal static object G5IaFUybHnO4cegqEfiK;

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			if (failuresAccessor_0 != null)
			{
				System.Collections.Generic.IList<FailureMessageAccessor> failureMessages = failuresAccessor_0.GetFailureMessages();
				if (failureMessages != null && ((System.Collections.Generic.ICollection<FailureMessageAccessor>)failureMessages).Count != 0)
				{
					bool flag = false;
					System.Collections.Generic.IEnumerator<FailureMessageAccessor> enumerator = ((System.Collections.Generic.IEnumerable<FailureMessageAccessor>)failureMessages).GetEnumerator();
					try
					{
						while (((System.Collections.IEnumerator)enumerator).MoveNext())
						{
							FailureMessageAccessor current = enumerator.Current;
							switch (current.GetSeverity())
							{
							case FailureSeverity.Error:
								if (current.HasResolutions())
								{
									failuresAccessor_0.ResolveFailure(current);
									flag = true;
								}
								break;
							case FailureSeverity.Warning:
								failuresAccessor_0.DeleteWarning(current);
								break;
							}
						}
					}
					finally
					{
						((System.IDisposable)enumerator)?.Dispose();
					}
					if (!flag)
					{
						return FailureProcessingResult.Continue;
					}
					return FailureProcessingResult.ProceedWithCommit;
				}
				return FailureProcessingResult.Continue;
			}
			return FailureProcessingResult.Continue;
		}

		internal static bool EjQitgybUaQhGGFLYS6o()
		{
			return G5IaFUybHnO4cegqEfiK == null;
		}
	}

	public sealed class ocZZCshL4A5m0RsgjkAs
	{
		[CompilerGenerated]
		private List<XYZ> RLkhLoDpMkE = new List<XYZ>();

		[CompilerGenerated]
		private double RnOhLkw0njf;

		[CompilerGenerated]
		private int EJbhLApkunV;

		[CompilerGenerated]
		private int FIYhLFTMxub;

		[CompilerGenerated]
		private string jQahLYFOt75;

		[CompilerGenerated]
		private bool icrhLdEZgGM;

		[CompilerGenerated]
		private bool bdOhLpPHNqO;

		[CompilerGenerated]
		private bool UMrhLtIxVY4;

		[CompilerGenerated]
		private bool p13hLzmTS8M;

		internal static object XhV8XJybC7Z3SahivO6B;

		public List<XYZ> PointsMm
		{
			[CompilerGenerated]
			get
			{
				return RLkhLoDpMkE;
			}
			[CompilerGenerated]
			set
			{
				RLkhLoDpMkE = value;
			}
		}

		public double DiameterMm
		{
			[CompilerGenerated]
			get
			{
				return RnOhLkw0njf;
			}
			[CompilerGenerated]
			set
			{
				RnOhLkw0njf = value;
			}
		}

		public int Mark
		{
			[CompilerGenerated]
			get
			{
				return EJbhLApkunV;
			}
			[CompilerGenerated]
			set
			{
				EJbhLApkunV = value;
			}
		}

		public int SectionIndex
		{
			[CompilerGenerated]
			get
			{
				return FIYhLFTMxub;
			}
			[CompilerGenerated]
			set
			{
				FIYhLFTMxub = value;
			}
		}

		public string Role
		{
			[CompilerGenerated]
			get
			{
				return jQahLYFOt75;
			}
			[CompilerGenerated]
			set
			{
				jQahLYFOt75 = value;
			}
		}

		public bool IsTopLayer
		{
			[CompilerGenerated]
			get
			{
				return icrhLdEZgGM;
			}
			[CompilerGenerated]
			set
			{
				icrhLdEZgGM = value;
			}
		}

		public bool IsDistribution
		{
			[CompilerGenerated]
			get
			{
				return bdOhLpPHNqO;
			}
			[CompilerGenerated]
			set
			{
				bdOhLpPHNqO = value;
			}
		}

		public bool IsBeamRebar
		{
			[CompilerGenerated]
			get
			{
				return UMrhLtIxVY4;
			}
			[CompilerGenerated]
			set
			{
				UMrhLtIxVY4 = value;
			}
		}

		public bool IsStirrup
		{
			[CompilerGenerated]
			get
			{
				return p13hLzmTS8M;
			}
			[CompilerGenerated]
			set
			{
				p13hLzmTS8M = value;
			}
		}

		internal static bool mpvABpybiVlaLRhKrR7S()
		{
			return XhV8XJybC7Z3SahivO6B == null;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<StairFootprintHelper.XTEcbDhxh0e12LTdepbK, bool> _003C_003E9__7_0;

		public static Func<XYZ, XYZ> _003C_003E9__14_0;

		public static Func<Stair2DDcnSegment, double> _003C_003E9__21_0;

		public static Func<Stair2DDcnSegment, double> _003C_003E9__21_1;

		public static Func<StairLandingBeam, bool> _003C_003E9__21_2;

		public static Func<PolylineBeamBarPath, bool> _003C_003E9__21_5;

		public static Func<Stair2DDcnSegment, double> _003C_003E9__22_0;

		public static Func<Stair2DDcnSegment, double> _003C_003E9__22_1;

		public static Func<StairPlanPoint, double> _003C_003E9__22_2;

		public static Func<StairPlanPoint, double> _003C_003E9__22_3;

		public static Func<StairPlanPoint, StairPlanPoint> _003C_003E9__29_0;

		public static Func<PolylineBeamBarPath, bool> _003C_003E9__39_6;

		private static _003C_003Ec xDQVh7yblk6UHR2ZHDMk;

		static _003C_003Ec()
		{
			_003C_003E9 = new _003C_003Ec();
		}

		internal bool _003CBuildFlight3DFrames_003Eb__7_0(StairFootprintHelper.XTEcbDhxh0e12LTdepbK it)
		{
			if (it != null)
			{
				return !it.l87hx6lLV7q;
			}
			return false;
		}

		internal XYZ _003CCreateRebarWithCalibration_003Eb__14_0(XYZ v)
		{
			return v;
		}

		internal double _003CCreateLandingBeamRebars_003Eb__21_0(Stair2DDcnSegment s)
		{
			return Math.Max(0.0, s.HorizontalLengthMm);
		}

		internal double _003CCreateLandingBeamRebars_003Eb__21_1(Stair2DDcnSegment s)
		{
			return s.ElevationDeltaMm;
		}

		internal bool _003CCreateLandingBeamRebars_003Eb__21_2(StairLandingBeam b)
		{
			return b?.IsValid ?? false;
		}

		internal bool _003CCreateLandingBeamRebars_003Eb__21_5(PolylineBeamBarPath b)
		{
			return !b.IsStirrup;
		}

		internal double _003CBuildSyncedTopPolylineFromCustomSegments_003Eb__22_0(Stair2DDcnSegment s)
		{
			return Math.Max(0.0, s.HorizontalLengthMm);
		}

		internal double _003CBuildSyncedTopPolylineFromCustomSegments_003Eb__22_1(Stair2DDcnSegment s)
		{
			return s.ElevationDeltaMm;
		}

		internal double _003CBuildSyncedTopPolylineFromCustomSegments_003Eb__22_2(StairPlanPoint p)
		{
			return p.Y;
		}

		internal double _003CBuildSyncedTopPolylineFromCustomSegments_003Eb__22_3(StairPlanPoint p)
		{
			return p.Y;
		}

		internal StairPlanPoint _003CBuildAdjustedLongitudinalBarFor3D_003Eb__29_0(StairPlanPoint p)
		{
			return new StairPlanPoint(p.X, p.Y);
		}

		internal bool _003CBuildPreview3DRebarItems_003Eb__39_6(PolylineBeamBarPath b)
		{
			return !b.IsStirrup;
		}

		internal static bool EuhWHZybMSRKcJXVx7W1()
		{
			return xDQVh7yblk6UHR2ZHDMk == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public Transform R0WhCn2j34k;

		private static _003C_003Ec__DisplayClass14_0 lD6otHybxAQH9kJTn4Ev;

		internal XYZ dhMhCVmGRld(XYZ v)
		{
			return R0WhCn2j34k.OfVector(v);
		}

		internal static bool hSxUBEybmaZVnMK16Ubv()
		{
			return lD6otHybxAQH9kJTn4Ev == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public vPcgMEhLWZQ1v20RXoCH RRmhCHAlZre;

		internal static _003C_003Ec__DisplayClass15_0 wViFcRybNsBaIEPtSDyT;

		internal Curve RtJhCsuTXgH(Curve c)
		{
			return c.CreateTransformed(RRmhCHAlZre.CurveTransform);
		}

		internal static bool Gr02VJybcWZgy7bSVmOC()
		{
			return wViFcRybNsBaIEPtSDyT == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public Transform mNIhCUWP95A;

		public double dlXhCLSbeZ2;

		private static _003C_003Ec__DisplayClass21_0 asZy1nyb3KXtQIh3y9Ym;

		internal static bool eHdopUybZPl6Ca4DZci4()
		{
			return asZy1nyb3KXtQIh3y9Ym == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_1
	{
		public double njPhCiURbko;

		public double Hp8hCeNcqYH;

		internal static _003C_003Ec__DisplayClass21_1 X0LRBfybR4qIOur5Xi3l;

		internal double TZthCCRZv43(StairLandingBeam b)
		{
			List<StairPlanPoint> val = b.BuildTopPolyline();
			return Math.Abs(((val == null || val.Count < 2) ? 0.0 : Math.Abs(val[val.Count - 1].Y - val[0].Y)) - Math.Abs(njPhCiURbko)) * 2.0 + Math.Abs(b.LengthMm - Hp8hCeNcqYH);
		}

		internal static bool hba39vybJ6C89Zl2NjeV()
		{
			return X0LRBfybR4qIOur5Xi3l == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_2
	{
		public XYZ UMBhC9qA5yS;

		public XYZ QSYhCxVmxsb;

		public XYZ mZshCmh2CQe;

		public _003C_003Ec__DisplayClass21_0 blshCjxAwKo;

		public Func<DamGayKhuc2DVec2, XYZ> Sg4hCNRWESx;

		internal static _003C_003Ec__DisplayClass21_2 DNr214ybbF5SD0u0UM3V;

		internal XYZ KivhClyGKoT(double stationMm, double outwardMm, double zMm)
		{
			XYZ xYZ = UMBhC9qA5yS + QSYhCxVmxsb * stationMm + mZshCmh2CQe * outwardMm + XYZ.BasisZ * zMm;
			return blshCjxAwKo.mNIhCUWP95A.OfPoint(xYZ / 304.8);
		}

		internal XYZ HX2hCMyrB7T(DamGayKhuc2DVec2 p)
		{
			return KivhClyGKoT(p.X, blshCjxAwKo.dlXhCLSbeZ2, p.Y);
		}

		internal static bool KIUWdVybvBFt6rsXtd1D()
		{
			return DNr214ybbF5SD0u0UM3V == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public double yYhhCTeu5Zm;

		private static _003C_003Ec__DisplayClass22_0 unknMXybGW65Cttk6n1p;

		internal StairPlanPoint awvhCcFoiXT(StairPlanPoint p)
		{
			return new StairPlanPoint(Math.Round(p.X, 1), Math.Round(p.Y + yYhhCTeu5Zm, 1));
		}

		internal static bool OMf3kyybhNRspuwY2Vle()
		{
			return unknMXybGW65Cttk6n1p == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass30_0
	{
		public double ED7hCZOLTY7;

		private static _003C_003Ec__DisplayClass30_0 i2449SybQxk76PXNMS1Y;

		internal bool udQhC37AEk0(StairPlanPoint d)
		{
			return d.X >= ED7hCZOLTY7;
		}

		internal static bool nyO96Wyb6A8pJLX48mAo()
		{
			return i2449SybQxk76PXNMS1Y == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass30_1
	{
		public double B9LhCRCQFSo;

		private static _003C_003Ec__DisplayClass30_1 NKRWr3ybXKYpiouEk5nn;

		internal bool OOChCPKKqxv(StairPlanPoint d)
		{
			return d.X <= B9LhCRCQFSo;
		}

		internal static bool rr8pWeyb0xhKHDPNPvIP()
		{
			return NKRWr3ybXKYpiouEk5nn == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public List<StairSectionData> sections;

		private static _003C_003Ec__DisplayClass39_0 aZ7RgmybfJ7MdFjFib77;

		internal static bool yf86dBybIYVnE9eNrl2o()
		{
			return aZ7RgmybfJ7MdFjFib77 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_1
	{
		public int KKRhCDLRkyt;

		public _003C_003Ec__DisplayClass39_0 cHuhCbADjMM;

		internal static _003C_003Ec__DisplayClass39_1 i45o0KybSCHMKsTrhJ1a;

		internal bool P1UhCJ3dO9g(gONf6uhLrvF7hvOvC7ID f)
		{
			return f.SectionIndex == cHuhCbADjMM.sections[KKRhCDLRkyt - 1].SectionIndex;
		}

		internal static bool vE8DZBybWQvvJ5ekkZl0()
		{
			return i45o0KybSCHMKsTrhJ1a == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_2
	{
		public StairSectionData WyWhCBjHtiG;

		internal static _003C_003Ec__DisplayClass39_2 qiQDDGyb5aAHZN7cQOFj;

		internal bool FXchCvYhnMO(gONf6uhLrvF7hvOvC7ID f)
		{
			return f.SectionIndex == WyWhCBjHtiG.SectionIndex;
		}

		internal static bool txBAwRybuhssk8FlOIsY()
		{
			return qiQDDGyb5aAHZN7cQOFj == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_3
	{
		public int IYYhCwq5kD0;

		public _003C_003Ec__DisplayClass39_0 gIOhCQke8mH;

		private static _003C_003Ec__DisplayClass39_3 HSCyEwyb73JQpQslJiCu;

		internal bool Kf6hCG5R5I4(gONf6uhLrvF7hvOvC7ID f)
		{
			return f.SectionIndex == gIOhCQke8mH.sections[IYYhCwq5kD0 - 1].SectionIndex;
		}

		internal bool P3ShChbCAMb(gONf6uhLrvF7hvOvC7ID f)
		{
			return f.SectionIndex == gIOhCQke8mH.sections[IYYhCwq5kD0 + 1].SectionIndex;
		}

		internal static bool oLrRqGybOU9sgTJPb3Yd()
		{
			return HSCyEwyb73JQpQslJiCu == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_4
	{
		public StairSectionData wMnhCrBeFQH;

		private static _003C_003Ec__DisplayClass39_4 CL0uHAybgWL5H04xUhXO;

		internal bool R80hC6JmJt7(gONf6uhLrvF7hvOvC7ID f)
		{
			return f.SectionIndex == wMnhCrBeFQH.SectionIndex;
		}

		internal static bool evPLxTyba6jDHi8ULPcL()
		{
			return CL0uHAybgWL5H04xUhXO == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_5
	{
		public XYZ d3EhC0SNJvg;

		public XYZ h3nhC2IaX0j;

		public XYZ lwnhCfdVtK0;

		internal static _003C_003Ec__DisplayClass39_5 icNCePybEw4E3p5dh1ov;

		internal XYZ S2RhCXuAF53(double stationMm, double outwardMm, double zMm)
		{
			return d3EhC0SNJvg + h3nhC2IaX0j * stationMm + lwnhCfdVtK0 * outwardMm + XYZ.BasisZ * zMm;
		}

		internal static bool kNfK1Kyb4BTyQNJOqRI7()
		{
			return icNCePybEw4E3p5dh1ov == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_6
	{
		public double awYhCyROUc2;

		public _003C_003Ec__DisplayClass39_5 wqthCSPQQp4;

		internal static _003C_003Ec__DisplayClass39_6 V6TW7dybkDOfsUOp8UXY;

		internal XYZ ImKhCIAbFeZ(DamGayKhuc2DVec2 p)
		{
			return wqthCSPQQp4.S2RhCXuAF53(p.X, awYhCyROUc2, p.Y);
		}

		internal static bool pYfmMsybArS5MXWMoyjd()
		{
			return V6TW7dybkDOfsUOp8UXY == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public Document SG5hC8TCCm0;

		public List<StairSectionData> sections;

		public Dictionary<int, RebarBarType> YCFhC5wRTnD;

		private static _003C_003Ec__DisplayClass5_0 XhdcQ6ybYJNNJWo4CNHA;

		internal RebarBarType dPmhCWmA5vS(int diaMm)
		{
			int num = Math.Max(6, diaMm);
			RebarBarType rebarBarType = default(RebarBarType);
			if (!YCFhC5wRTnD.TryGetValue(num, out rebarBarType) || rebarBarType == null)
			{
				rebarBarType = StairRebarUtils.qolntMdKUT6(SG5hC8TCCm0, num.ToString((IFormatProvider)(object)CultureInfo.InvariantCulture));
				YCFhC5wRTnD[num] = rebarBarType;
			}
			return rebarBarType;
		}

		internal static bool zBxENbybdYg8CvT64gAd()
		{
			return XhdcQ6ybYJNNJWo4CNHA == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_1
	{
		public int FGjhC7cRw08;

		public _003C_003Ec__DisplayClass5_0 iM6hCOJEAit;

		private static _003C_003Ec__DisplayClass5_1 JLDyKvybtgp7KbQ7s27V;

		internal bool atDhCuVhYju(gONf6uhLrvF7hvOvC7ID f)
		{
			return f.SectionIndex == iM6hCOJEAit.sections[FGjhC7cRw08 - 1].SectionIndex;
		}

		internal bool RTThC1Opjts(gONf6uhLrvF7hvOvC7ID f)
		{
			return f.SectionIndex == iM6hCOJEAit.sections[FGjhC7cRw08 + 1].SectionIndex;
		}

		internal static bool ktePsPybzoAFT1V6Jfon()
		{
			return JLDyKvybtgp7KbQ7s27V == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_2
	{
		public StairSectionData uvUhCghrCXE;

		private static _003C_003Ec__DisplayClass5_2 owXwlDyvn2U7plMDEb6C;

		internal bool wXChCq3uXgX(gONf6uhLrvF7hvOvC7ID f)
		{
			return f.SectionIndex == uvUhCghrCXE.SectionIndex;
		}

		internal static bool bUf9C8yvsTTpx6pvDwxD()
		{
			return owXwlDyvn2U7plMDEb6C == null;
		}
	}

	private static object l1etb4rH7UQv1reUAP1F;

	public static int cgmcqAdVLWm(Document document_0, ElementId elementId_0)
	{
		if (document_0 != null && !(elementId_0 == null) && !(elementId_0 == ElementId.InvalidElementId))
		{
			long num = elementId_0.bqynAg4Pog4();
			List<ElementId> val = new List<ElementId>();
			System.Collections.Generic.IEnumerator<Element> enumerator = new FilteredElementCollector(document_0).OfClass(typeof(Rebar)).GetEnumerator();
			try
			{
				while (((System.Collections.IEnumerator)enumerator).MoveNext())
				{
					if (!(enumerator.Current is Rebar rebar))
					{
						continue;
					}
					try
					{
						ElementId hostId = rebar.GetHostId();
						if (hostId != null && hostId.bqynAg4Pog4() == num)
						{
							val.Add(rebar.Id);
						}
					}
					catch
					{
					}
				}
			}
			finally
			{
				((System.IDisposable)enumerator)?.Dispose();
			}
			if (val.Count > 0)
			{
				document_0.Delete((System.Collections.Generic.ICollection<ElementId>)val);
			}
			return val.Count;
		}
		return 0;
	}

	public static bool RYlcqFlhYDx(Document document_0, object object_1, StairLayout stairLayout_0, out string string_0)
	{
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass5_0 _003C_003Ec__DisplayClass5_ = new _003C_003Ec__DisplayClass5_0();
		_003C_003Ec__DisplayClass5_.SG5hC8TCCm0 = document_0;
		string_0 = string.Empty;
		if (_003C_003Ec__DisplayClass5_.SG5hC8TCCm0 == null)
		{
			string_0 = "Khong co Document Revit hop le.";
			return false;
		}
		if (object_1 != null && ((Element)object_1).IsValidObject)
		{
			if (stairLayout_0 == null)
			{
				string_0 = "Chua co du lieu StairLayout.";
				return false;
			}
			if (stairLayout_0.Rebar2D == null)
			{
				stairLayout_0.Rebar2D = new Stair2DRebarConfig();
			}
			if ((stairLayout_0.LandingBeams == null || stairLayout_0.LandingBeams.Count == 0) && ((FamilyInstance)object_1).Symbol != null && StairDesignDataSerializer.jQEc40UXqlH(((FamilyInstance)object_1).Symbol, out var stairLayout_1, out var _) && stairLayout_1?.LandingBeams != null && stairLayout_1.LandingBeams.Count > 0)
			{
				stairLayout_0.LandingBeams = stairLayout_1.LandingBeams;
			}
			_003C_003Ec__DisplayClass5_.sections = StairSectionBuilder.BkMcq1dCxeS(stairLayout_0);
			if (_003C_003Ec__DisplayClass5_.sections == null || _003C_003Ec__DisplayClass5_.sections.Count == 0)
			{
				string_0 = "Khong trich xuat duoc mat cat ve thang de sinh thep 3D.";
				return false;
			}
			StairRebarLayoutBuilder.sOmcaUvnjme(stairLayout_0, _003C_003Ec__DisplayClass5_.sections, out var _);
			Transform right = StairFamilyBuilder.qXscEYrdIQA(stairLayout_0);
			Transform transform_ = ((Instance)object_1).GetTotalTransform().Multiply(right);
			List<gONf6uhLrvF7hvOvC7ID> val = ylecqddUGte(stairLayout_0, (System.Collections.Generic.IReadOnlyList<StairSectionData>)_003C_003Ec__DisplayClass5_.sections);
			if (val.Count == 0)
			{
				string_0 = "Khong anh xa duoc he toa do 3D cho cac ve thang.";
				return false;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			using (Transaction transaction = new Transaction(_003C_003Ec__DisplayClass5_.SG5hC8TCCm0, "HT Stair - Generate 3D Rebar"))
			{
				transaction.Start();
				FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
				failureHandlingOptions.SetFailuresPreprocessor(new QE8oighLE8oKuXMRo1YJ());
				transaction.SetFailureHandlingOptions(failureHandlingOptions);
				jelcqYlZqoZ((FamilyInstance)object_1, stairLayout_0);
				num = cgmcqAdVLWm(_003C_003Ec__DisplayClass5_.SG5hC8TCCm0, ((Element)object_1).Id);
				_003C_003Ec__DisplayClass5_.YCFhC5wRTnD = new Dictionary<int, RebarBarType>();
				string string_2 = (string.IsNullOrWhiteSpace(stairLayout_0.Rebar2D.StairName) ? "CT1" : stairLayout_0.Rebar2D.StairName.Trim());
				double num5 = Math.Max(15.0, stairLayout_0.Rebar2D.CoverMm);
				vPcgMEhLWZQ1v20RXoCH vPcgMEhLWZQ1v20RXoCH_ = null;
				List<zbc6EqhLuMDvwH3SBGZR> val2 = new List<zbc6EqhLuMDvwH3SBGZR>();
				_003C_003Ec__DisplayClass5_1 _003C_003Ec__DisplayClass5_2 = new _003C_003Ec__DisplayClass5_1();
				_003C_003Ec__DisplayClass5_2.iM6hCOJEAit = _003C_003Ec__DisplayClass5_;
				_003C_003Ec__DisplayClass5_2.FGjhC7cRw08 = 0;
				while (_003C_003Ec__DisplayClass5_2.FGjhC7cRw08 < _003C_003Ec__DisplayClass5_2.iM6hCOJEAit.sections.Count)
				{
					_003C_003Ec__DisplayClass5_2 _003C_003Ec__DisplayClass5_3 = new _003C_003Ec__DisplayClass5_2();
					_003C_003Ec__DisplayClass5_3.uvUhCghrCXE = _003C_003Ec__DisplayClass5_2.iM6hCOJEAit.sections[_003C_003Ec__DisplayClass5_2.FGjhC7cRw08];
					gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID = Enumerable.FirstOrDefault<gONf6uhLrvF7hvOvC7ID>((System.Collections.Generic.IEnumerable<gONf6uhLrvF7hvOvC7ID>)val, (Func<gONf6uhLrvF7hvOvC7ID, bool>)_003C_003Ec__DisplayClass5_3.wXChCq3uXgX) ?? ((_003C_003Ec__DisplayClass5_2.FGjhC7cRw08 >= val.Count) ? null : val[_003C_003Ec__DisplayClass5_2.FGjhC7cRw08]);
					if (gONf6uhLrvF7hvOvC7ID != null)
					{
						gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID2 = ((_003C_003Ec__DisplayClass5_2.FGjhC7cRw08 > 0) ? (Enumerable.FirstOrDefault<gONf6uhLrvF7hvOvC7ID>((System.Collections.Generic.IEnumerable<gONf6uhLrvF7hvOvC7ID>)val, (Func<gONf6uhLrvF7hvOvC7ID, bool>)_003C_003Ec__DisplayClass5_2.atDhCuVhYju) ?? ((_003C_003Ec__DisplayClass5_2.FGjhC7cRw08 - 1 < val.Count) ? val[_003C_003Ec__DisplayClass5_2.FGjhC7cRw08 - 1] : null)) : null);
						gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID3 = ((_003C_003Ec__DisplayClass5_2.FGjhC7cRw08 + 1 >= _003C_003Ec__DisplayClass5_2.iM6hCOJEAit.sections.Count) ? null : (Enumerable.FirstOrDefault<gONf6uhLrvF7hvOvC7ID>((System.Collections.Generic.IEnumerable<gONf6uhLrvF7hvOvC7ID>)val, (Func<gONf6uhLrvF7hvOvC7ID, bool>)_003C_003Ec__DisplayClass5_2.RTThC1Opjts) ?? ((_003C_003Ec__DisplayClass5_2.FGjhC7cRw08 + 1 >= val.Count) ? null : val[_003C_003Ec__DisplayClass5_2.FGjhC7cRw08 + 1])));
						bool bool_ = _003C_003Ec__DisplayClass5_2.FGjhC7cRw08 > 0 && _003C_003Ec__DisplayClass5_3.uvUhCghrCXE.BotLandingLengthMm > 50.0 && _003C_003Ec__DisplayClass5_2.iM6hCOJEAit.sections[_003C_003Ec__DisplayClass5_2.FGjhC7cRw08 - 1].TopLandingLengthMm > 50.0 && gONf6uhLrvF7hvOvC7ID2 != null && Math.Abs(gONf6uhLrvF7hvOvC7ID.DirU.DotProduct(gONf6uhLrvF7hvOvC7ID2.DirU)) < 0.5;
						bool bool_2 = _003C_003Ec__DisplayClass5_2.FGjhC7cRw08 + 1 < _003C_003Ec__DisplayClass5_2.iM6hCOJEAit.sections.Count && _003C_003Ec__DisplayClass5_3.uvUhCghrCXE.TopLandingLengthMm > 50.0 && _003C_003Ec__DisplayClass5_2.iM6hCOJEAit.sections[_003C_003Ec__DisplayClass5_2.FGjhC7cRw08 + 1].BotLandingLengthMm > 50.0 && gONf6uhLrvF7hvOvC7ID3 != null && Math.Abs(gONf6uhLrvF7hvOvC7ID.DirU.DotProduct(gONf6uhLrvF7hvOvC7ID3.DirU)) < 0.5;
						StairFlightStations k0NW8IcgGbVmW6wqfvdC_ = StairRebarLayoutBuilder.gAncaHi6UZZ(_003C_003Ec__DisplayClass5_3.uvUhCghrCXE);
						double num6 = Math.Max(300.0, gONf6uhLrvF7hvOvC7ID.WidthMm);
						double num7 = Math.Max(15.0, num5);
						double num8 = Math.Max(80.0, 0.5 * num6 - num7);
						double double_ = 2.0 * num8 / 304.8;
						XYZ xYZ = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID, transform_, gONf6uhLrvF7hvOvC7ID.UKneeBotMm, 0.0 - num8, 0.0);
						XYZ xyz_ = JaMcgck6KcT(whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID, transform_, gONf6uhLrvF7hvOvC7ID.UKneeBotMm, num8, 0.0) - xYZ, XYZ.BasisX);
						if (_003C_003Ec__DisplayClass5_3.uvUhCghrCXE.LongitudinalBars != null)
						{
							var enumerator = _003C_003Ec__DisplayClass5_3.uvUhCghrCXE.LongitudinalBars.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									StairPlanRebarOverride current = enumerator.Current;
									if (current == null || current.Points == null || current.Points.Count < 2)
									{
										continue;
									}
									RebarBarType rebarBarType = _003C_003Ec__DisplayClass5_2.iM6hCOJEAit.dPmhCWmA5vS(current.DiameterMm);
									if (rebarBarType != null)
									{
										StairPlanRebarOverride hFwTolcpKwU6BPGhtu = mFEcg3TZO5X(_003C_003Ec__DisplayClass5_3.uvUhCghrCXE, current, k0NW8IcgGbVmW6wqfvdC_, num5, bool_);
										double double_2 = Math.Max(50.0, hFwTolcpKwU6BPGhtu.SpacingMm) / 304.8;
										Rebar rebar = dBFcqzqGQYk(_003C_003Ec__DisplayClass5_2.iM6hCOJEAit.SG5hC8TCCm0, (Instance)object_1, rebarBarType, gONf6uhLrvF7hvOvC7ID, transform_, hFwTolcpKwU6BPGhtu, 0.0 - num8, xyz_, double_2, double_, ref vPcgMEhLWZQ1v20RXoCH_);
										if (rebar != null)
										{
											AiwcgmsFycW(rebar, string_2, hFwTolcpKwU6BPGhtu.Mark, $"HT_Stair3D_MC{_003C_003Ec__DisplayClass5_3.uvUhCghrCXE.SectionIndex}_{hFwTolcpKwU6BPGhtu.Role}");
											StairRebarUtils.MDAntLNpI1g(_003C_003Ec__DisplayClass5_2.iM6hCOJEAit.SG5hC8TCCm0, rebar);
											R1WcgPPnsey(val2, gONf6uhLrvF7hvOvC7ID, transform_, (System.Collections.Generic.IReadOnlyList<StairPlanPoint>)hFwTolcpKwU6BPGhtu.Points, num8);
											num2++;
										}
									}
								}
							}
							finally
							{
								((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
							}
						}
						if (_003C_003Ec__DisplayClass5_3.uvUhCghrCXE.DistributionGroups != null)
						{
							var enumerator2 = _003C_003Ec__DisplayClass5_3.uvUhCghrCXE.DistributionGroups.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									StairSectionRebarOverride current2 = enumerator2.Current;
									if (current2 == null || current2.DotCenters == null || current2.DotCenters.Count == 0)
									{
										continue;
									}
									System.Collections.Generic.IReadOnlyList<StairPlanPoint> readOnlyList = MlxcgZ7AksT(current2, k0NW8IcgGbVmW6wqfvdC_, bool_, bool_2);
									if (readOnlyList == null || ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)readOnlyList).Count == 0)
									{
										continue;
									}
									RebarBarType rebarBarType2 = _003C_003Ec__DisplayClass5_2.iM6hCOJEAit.dPmhCWmA5vS(current2.DiameterMm);
									if (rebarBarType2 == null)
									{
										continue;
									}
									double double_3 = ((current2.BarLengthMm <= 100.0) ? num8 : Math.Min(num8, 0.5 * current2.BarLengthMm));
									var enumerator3 = TVLcgnkTRQo(readOnlyList).GetEnumerator();
									try
									{
										while (enumerator3.MoveNext())
										{
											List<StairPlanPoint> current3 = enumerator3.Current;
											if (current3 == null || current3.Count == 0)
											{
												continue;
											}
											zbc6EqhLuMDvwH3SBGZR zbc6EqhLuMDvwH3SBGZR = KwNcgR2D2EK(gONf6uhLrvF7hvOvC7ID, transform_, (System.Collections.Generic.IReadOnlyList<StairPlanPoint>)current3, double_3);
											if (OvUcgDWjgDq((System.Collections.Generic.IReadOnlyList<zbc6EqhLuMDvwH3SBGZR>)val2, zbc6EqhLuMDvwH3SBGZR))
											{
												continue;
											}
											Rebar rebar2 = vEtcgVxkUmg(_003C_003Ec__DisplayClass5_2.iM6hCOJEAit.SG5hC8TCCm0, (Instance)object_1, rebarBarType2, gONf6uhLrvF7hvOvC7ID, transform_, (System.Collections.Generic.IReadOnlyList<StairPlanPoint>)current3, double_3, ref vPcgMEhLWZQ1v20RXoCH_);
											if (rebar2 != null)
											{
												AiwcgmsFycW(rebar2, string_2, current2.Mark, $"HT_Stair3D_MC{_003C_003Ec__DisplayClass5_3.uvUhCghrCXE.SectionIndex}_{current2.ZoneRole}");
												StairRebarUtils.MDAntLNpI1g(_003C_003Ec__DisplayClass5_2.iM6hCOJEAit.SG5hC8TCCm0, rebar2);
												if (zbc6EqhLuMDvwH3SBGZR != null)
												{
													val2.Add(zbc6EqhLuMDvwH3SBGZR);
												}
												num3++;
											}
										}
									}
									finally
									{
										((System.IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
									}
								}
							}
							finally
							{
								((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
							}
						}
					}
					_003C_003Ec__DisplayClass5_2.FGjhC7cRw08++;
				}
				if (stairLayout_0.LandingBeams != null && stairLayout_0.LandingBeams.Count > 0)
				{
					num4 = w0EcgMOMoGW(_003C_003Ec__DisplayClass5_.SG5hC8TCCm0, (Instance)object_1, stairLayout_0, transform_, _003C_003Ec__DisplayClass5_.dPmhCWmA5vS, string_2, ref vPcgMEhLWZQ1v20RXoCH_);
				}
				transaction.Commit();
			}
			int num9 = num2 + num3 + num4;
			if (num9 > 0)
			{
				string text = ((num <= 0) ? string.Empty : $" (da cap nhat thay the {num} nhom thep cu)");
				string_0 = string.Format((IFormatProvider)(object)CultureInfo.InvariantCulture, "Da ve {0} nhom thep 3D cau thang ({1} nhom thep doc/dai, {2} nhom thep phan bo ngang{3}){4}.", new object[5]
				{
					num9,
					num2,
					num3,
					(num4 <= 0) ? string.Empty : $", {num4} nhom thep dam CN",
					text
				});
				return true;
			}
			string_0 = "Khong tao duoc thanh thep 3D nao (kiem tra Family co bat 'Can host rebar' va RebarBarType trong du an).";
			return false;
		}
		string_0 = "Khong tim thay doi tuong FamilyInstance cau thang de bo tri thep 3D.";
		return false;
	}

	private static void jelcqYlZqoZ(FamilyInstance familyInstance_0, StairLayout stairLayout_0)
	{
		try
		{
			FamilySymbol familySymbol = familyInstance_0?.Symbol;
			if (familySymbol != null)
			{
				StairDesignDataSerializer.zX3c4rrXUHh(stairLayout_0);
				Parameter parameter = familySymbol.LookupParameter("HT_Stair_DesignId");
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(stairLayout_0.DesignId ?? string.Empty);
				}
				Parameter parameter2 = familySymbol.LookupParameter("HT_Stair_DesignData");
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(StairDesignDataSerializer.Rrgc4X58D15(stairLayout_0));
				}
			}
		}
		catch
		{
		}
	}

	private static List<gONf6uhLrvF7hvOvC7ID> ylecqddUGte(StairLayout stairLayout_0, System.Collections.Generic.IReadOnlyList<StairSectionData> ireadOnlyList_0)
	{
		List<gONf6uhLrvF7hvOvC7ID> val = new List<gONf6uhLrvF7hvOvC7ID>();
		if (stairLayout_0 == null || ireadOnlyList_0 == null || ((System.Collections.Generic.IReadOnlyCollection<StairSectionData>)ireadOnlyList_0).Count == 0)
		{
			return val;
		}
		double num = (stairLayout_0.Rebar2D?.BottomElevM ?? 0.0) * 1000.0;
		double num2 = Math.Max(0.0, stairLayout_0.TreadFinishMm);
		double num3 = Math.Max(0.0, stairLayout_0.MortarThicknessMm);
		if (!stairLayout_0.HasImportedPlan || stairLayout_0.ImportedPlan == null || !stairLayout_0.ImportedPlan.IsValid)
		{
			List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> val2 = Enumerable.ToList<StairFootprintHelper.XTEcbDhxh0e12LTdepbK>(Enumerable.Where<StairFootprintHelper.XTEcbDhxh0e12LTdepbK>((System.Collections.Generic.IEnumerable<StairFootprintHelper.XTEcbDhxh0e12LTdepbK>)StairFootprintHelper.nmgcFznFOfo(stairLayout_0), _003C_003Ec._003C_003E9__7_0 ?? (_003C_003Ec._003C_003E9__7_0 = _003C_003Ec._003C_003E9._003CBuildFlight3DFrames_003Eb__7_0)));
			for (int i = 0; i < ((System.Collections.Generic.IReadOnlyCollection<StairSectionData>)ireadOnlyList_0).Count; i++)
			{
				StairSectionData StairSectionData = ireadOnlyList_0[i];
				StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK = ((i >= val2.Count) ? Enumerable.LastOrDefault<StairFootprintHelper.XTEcbDhxh0e12LTdepbK>((System.Collections.Generic.IEnumerable<StairFootprintHelper.XTEcbDhxh0e12LTdepbK>)val2) : val2[i]);
				if (xTEcbDhxh0e12LTdepbK != null)
				{
					StairFlightStations StairFlightStations = StairRebarLayoutBuilder.gAncaHi6UZZ(StairSectionData);
					XYZ xYZ = JaMcgck6KcT(new XYZ(xTEcbDhxh0e12LTdepbK.Direction.X, xTEcbDhxh0e12LTdepbK.Direction.Y, 0.0), XYZ.BasisY);
					XYZ dirV = JaMcgck6KcT(new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0), XYZ.BasisX);
					double num4 = StairSectionData.ElevStartMm - num - num2;
					double z0FamilyMm = ((!StairSectionData.IsZigzag) ? (num4 - num3 / Math.Max(0.25, StairFlightStations.CosA)) : num4);
					val.Add(new gONf6uhLrvF7hvOvC7ID
					{
						SectionIndex = StairSectionData.SectionIndex,
						StartMidMm = new XYZ(xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J.X, xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J.Y, 0.0),
						DirU = xYZ,
						DirV = dirV,
						WidthMm = Math.Max(300.0, xTEcbDhxh0e12LTdepbK.Width),
						UKneeBotMm = StairFlightStations.UKneeBot,
						Z0FamilyMm = z0FamilyMm
					});
				}
			}
			return val;
		}
		List<StairSectionBuilder.NajRTRhL3NXQFKk4gihb> val3 = StairSectionBuilder.UX7cqOR1NtI(stairLayout_0.ImportedPlan, Math.Max(50.0, stairLayout_0.ActualRiserMm), num2);
		for (int j = 0; j < ((System.Collections.Generic.IReadOnlyCollection<StairSectionData>)ireadOnlyList_0).Count; j++)
		{
			StairSectionData stairSectionData2 = ireadOnlyList_0[j];
			StairSectionBuilder.NajRTRhL3NXQFKk4gihb najRTRhL3NXQFKk4gihb = ((j >= val3.Count) ? Enumerable.LastOrDefault<StairSectionBuilder.NajRTRhL3NXQFKk4gihb>((System.Collections.Generic.IEnumerable<StairSectionBuilder.NajRTRhL3NXQFKk4gihb>)val3) : val3[j]);
			if (najRTRhL3NXQFKk4gihb == null)
			{
				continue;
			}
			StairFlightStations stairFlightStations2 = StairRebarLayoutBuilder.gAncaHi6UZZ(stairSectionData2);
			XYZ xYZ2 = JaMcgck6KcT(new XYZ(najRTRhL3NXQFKk4gihb.Direction.X, najRTRhL3NXQFKk4gihb.Direction.Y, 0.0), XYZ.BasisY);
			XYZ dirV2 = JaMcgck6KcT(new XYZ(0.0 - xYZ2.Y, xYZ2.X, 0.0), XYZ.BasisX);
			double num5 = stairSectionData2.ElevStartMm - num - num2;
			double z0FamilyMm2 = ((!stairSectionData2.IsZigzag) ? (num5 - num3 / Math.Max(0.25, stairFlightStations2.CosA)) : num5);
			if (najRTRhL3NXQFKk4gihb.PrismFrame != null && najRTRhL3NXQFKk4gihb.PrismGroupEndIndex + 1 < najRTRhL3NXQFKk4gihb.PrismFrame.Stations.Count)
			{
				StairFlightProfile stairFlightProfile = StairFlightProfileFacade.QqtcFdoyG1e(stairLayout_0, najRTRhL3NXQFKk4gihb.PrismFrame, stairLayout_0.ImportedPlan, Math.Max(50.0, stairLayout_0.ActualRiserMm), num2);
				if (stairFlightProfile != null && stairFlightProfile.IsValid)
				{
					double double_ = najRTRhL3NXQFKk4gihb.PrismFrame.Stations[najRTRhL3NXQFKk4gihb.PrismGroupStartIndex];
					z0FamilyMm2 = ((!stairSectionData2.IsZigzag) ? (stairFlightProfile.QaHcF7YsAB8(double_) * 304.8) : (stairFlightProfile.SimcFqt6kbQ(double_) * 304.8));
				}
			}
			val.Add(new gONf6uhLrvF7hvOvC7ID
			{
				SectionIndex = stairSectionData2.SectionIndex,
				StartMidMm = new XYZ(najRTRhL3NXQFKk4gihb.StartMid.X, najRTRhL3NXQFKk4gihb.StartMid.Y, 0.0),
				DirU = xYZ2,
				DirV = dirV2,
				WidthMm = Math.Max(300.0, najRTRhL3NXQFKk4gihb.WidthMm),
				UKneeBotMm = stairFlightStations2.UKneeBot,
				Z0FamilyMm = z0FamilyMm2
			});
		}
		return val;
	}

	private static XYZ qFucqpnuR2Y(gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID_0, double double_0, double double_1, double double_2)
	{
		double num = double_0 - gONf6uhLrvF7hvOvC7ID_0.UKneeBotMm;
		double x = gONf6uhLrvF7hvOvC7ID_0.StartMidMm.X + num * gONf6uhLrvF7hvOvC7ID_0.DirU.X + double_1 * gONf6uhLrvF7hvOvC7ID_0.DirV.X;
		double y = gONf6uhLrvF7hvOvC7ID_0.StartMidMm.Y + num * gONf6uhLrvF7hvOvC7ID_0.DirU.Y + double_1 * gONf6uhLrvF7hvOvC7ID_0.DirV.Y;
		double z = gONf6uhLrvF7hvOvC7ID_0.Z0FamilyMm + double_2;
		return new XYZ(x, y, z);
	}

	private static XYZ whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID_0, Transform transform_0, double double_0, double double_1, double double_2)
	{
		XYZ xYZ = qFucqpnuR2Y(gONf6uhLrvF7hvOvC7ID_0, double_0, double_1, double_2);
		XYZ xYZ2 = new XYZ(xYZ.X / 304.8, xYZ.Y / 304.8, xYZ.Z / 304.8);
		if (transform_0 != null)
		{
			return transform_0.OfPoint(xYZ2);
		}
		return xYZ2;
	}

	private static Rebar dBFcqzqGQYk(Document document_0, Instance instance_0, object object_1, gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID_0, Transform transform_0, StairPlanRebarOverride stairPlanRebarOverride_0, double double_0, XYZ xyz_0, double double_1, double double_2, ref vPcgMEhLWZQ1v20RXoCH vPcgMEhLWZQ1v20RXoCH_0)
	{
		List<XYZ> val = new List<XYZ>(stairPlanRebarOverride_0.Points.Count);
		for (int i = 0; i < stairPlanRebarOverride_0.Points.Count; i++)
		{
			StairPlanPoint stairPlanPoint = stairPlanRebarOverride_0.Points[i];
			val.Add(whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint.X, double_0, stairPlanPoint.Y));
		}
		bool flag = string.Equals(stairPlanRebarOverride_0.Role, "ZIGZAG_STIRRUP", (StringComparison)5) || string.Equals(stairPlanRebarOverride_0.Role, "BOT_BEAM_STIRRUP", (StringComparison)5) || string.Equals(stairPlanRebarOverride_0.Role, "TOP_BEAM_STIRRUP", (StringComparison)5) || (val.Count >= 4 && val[0].DistanceTo(val[val.Count - 1]) < 0.016404199475065617);
		double double_3 = Math.Max(55.0, 5.0 * (double)stairPlanRebarOverride_0.DiameterMm) / 304.8;
		System.Collections.Generic.IList<Curve> list = qMLcgs3ms2y((System.Collections.Generic.IReadOnlyList<XYZ>)val, flag, bool_1: false, bool_2: false, double_3);
		if (((System.Collections.Generic.ICollection<Curve>)list).Count > 0)
		{
			Rebar rebar = Fa6cgHk9Cp1(document_0, instance_0, object_1, xyz_0, list, ref vPcgMEhLWZQ1v20RXoCH_0);
			if (rebar != null)
			{
				Uxrcgxu47lR(rebar, double_1, double_2, xyz_0, vPcgMEhLWZQ1v20RXoCH_0);
				return rebar;
			}
		}
		if (!flag)
		{
			System.Collections.Generic.IList<Curve> list2 = qMLcgs3ms2y((System.Collections.Generic.IReadOnlyList<XYZ>)val, bool_0: false, bool_1: true, bool_2: false, double_3);
			if (((System.Collections.Generic.ICollection<Curve>)list2).Count > 0)
			{
				Rebar rebar2 = Fa6cgHk9Cp1(document_0, instance_0, object_1, xyz_0, list2, ref vPcgMEhLWZQ1v20RXoCH_0);
				if (rebar2 != null)
				{
					Uxrcgxu47lR(rebar2, double_1, double_2, xyz_0, vPcgMEhLWZQ1v20RXoCH_0);
					return rebar2;
				}
			}
			System.Collections.Generic.IList<Curve> list3 = qMLcgs3ms2y((System.Collections.Generic.IReadOnlyList<XYZ>)val, bool_0: false, bool_1: false, bool_2: true, double_3);
			if (((System.Collections.Generic.ICollection<Curve>)list3).Count > 0)
			{
				Rebar rebar3 = Fa6cgHk9Cp1(document_0, instance_0, object_1, xyz_0, list3, ref vPcgMEhLWZQ1v20RXoCH_0);
				if (rebar3 != null)
				{
					Uxrcgxu47lR(rebar3, double_1, double_2, xyz_0, vPcgMEhLWZQ1v20RXoCH_0);
					return rebar3;
				}
			}
		}
		return null;
	}

	private static Rebar vEtcgVxkUmg(Document document_0, Instance instance_0, object object_1, gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID_0, Transform transform_0, System.Collections.Generic.IReadOnlyList<StairPlanPoint> ireadOnlyList_0, double double_0, ref vPcgMEhLWZQ1v20RXoCH vPcgMEhLWZQ1v20RXoCH_0)
	{
		if (ireadOnlyList_0 == null || ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count == 0)
		{
			return null;
		}
		StairPlanPoint stairPlanPoint = ireadOnlyList_0[0];
		XYZ xYZ = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint.X, 0.0 - double_0, stairPlanPoint.Y);
		XYZ xYZ2 = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint.X, double_0, stairPlanPoint.Y);
		if (xYZ.DistanceTo(xYZ2) >= 0.08202099737532809)
		{
			List<Curve> obj = new List<Curve>();
			obj.Add((Curve)Line.CreateBound(xYZ, xYZ2));
			System.Collections.Generic.IList<Curve> ilist_ = (System.Collections.Generic.IList<Curve>)obj;
			XYZ source = JaMcgck6KcT(xYZ2 - xYZ, XYZ.BasisX);
			if (((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count != 1)
			{
				StairPlanPoint stairPlanPoint2 = ireadOnlyList_0[((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count - 1];
				XYZ xYZ3 = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint.X, 0.0, stairPlanPoint.Y);
				XYZ xYZ4 = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint2.X, 0.0, stairPlanPoint2.Y) - xYZ3;
				double length = xYZ4.GetLength();
				if (length >= 0.049212598425196846)
				{
					XYZ xYZ5 = xYZ4.Normalize();
					Rebar rebar = Fa6cgHk9Cp1(document_0, instance_0, object_1, xYZ5, ilist_, ref vPcgMEhLWZQ1v20RXoCH_0);
					if (rebar != null)
					{
						try
						{
							RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
							if (shapeDrivenAccessor != null)
							{
								bool flag = true;
								XYZ source2 = ((vPcgMEhLWZQ1v20RXoCH_0?.VectorTransform == null) ? xYZ5 : JaMcgck6KcT(vPcgMEhLWZQ1v20RXoCH_0.VectorTransform.Invoke(xYZ5), xYZ5));
								try
								{
									XYZ normal = shapeDrivenAccessor.Normal;
									if (normal != null && normal.DotProduct(source2) < 0.0)
									{
										flag = false;
									}
								}
								catch
								{
								}
								shapeDrivenAccessor.SetLayoutAsFixedNumber(((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count, length, flag, includeFirstBar: true, includeLastBar: true);
								if (rebar.NumberOfBarPositions > 1)
								{
									try
									{
										Transform barPositionTransform = shapeDrivenAccessor.GetBarPositionTransform(rebar.NumberOfBarPositions - 1);
										if (barPositionTransform != null && barPositionTransform.Origin.DotProduct(source2) < -1E-05)
										{
											shapeDrivenAccessor.SetLayoutAsFixedNumber(((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count, length, !flag, includeFirstBar: true, includeLastBar: true);
										}
									}
									catch
									{
									}
								}
							}
						}
						catch
						{
						}
					}
					return rebar;
				}
				XYZ object_2 = JaMcgck6KcT(transform_0.OfVector(gONf6uhLrvF7hvOvC7ID_0.DirU), XYZ.BasisY);
				Rebar rebar2 = Fa6cgHk9Cp1(document_0, instance_0, object_1, object_2, ilist_, ref vPcgMEhLWZQ1v20RXoCH_0);
				if (rebar2 != null)
				{
					try
					{
						rebar2.GetShapeDrivenAccessor()?.SetLayoutAsSingle();
					}
					catch
					{
					}
				}
				return rebar2;
			}
			XYZ xYZ6 = JaMcgck6KcT(transform_0.OfVector(gONf6uhLrvF7hvOvC7ID_0.DirU), XYZ.BasisY);
			if (!(Math.Abs(xYZ6.DotProduct(source)) <= 0.98))
			{
				xYZ6 = XYZ.BasisZ;
			}
			Rebar rebar3 = Fa6cgHk9Cp1(document_0, instance_0, object_1, xYZ6, ilist_, ref vPcgMEhLWZQ1v20RXoCH_0);
			if (rebar3 != null)
			{
				try
				{
					rebar3.GetShapeDrivenAccessor()?.SetLayoutAsSingle();
				}
				catch
				{
				}
			}
			return rebar3;
		}
		return null;
	}

	private static List<List<StairPlanPoint>> TVLcgnkTRQo(System.Collections.Generic.IReadOnlyList<StairPlanPoint> ireadOnlyList_0)
	{
		List<List<StairPlanPoint>> val = new List<List<StairPlanPoint>>();
		if (ireadOnlyList_0 == null || ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count == 0)
		{
			return val;
		}
		int num = 0;
		while (num < ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count)
		{
			if (num + 1 < ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count)
			{
				StairPlanPoint stairPlanPoint = ireadOnlyList_0[num];
				StairPlanPoint stairPlanPoint2 = ireadOnlyList_0[num + 1];
				double num2 = stairPlanPoint2.X - stairPlanPoint.X;
				double num3 = stairPlanPoint2.Y - stairPlanPoint.Y;
				double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
				if (!(num4 >= 20.0) || !(num4 <= 450.0))
				{
					List<StairPlanPoint> obj = new List<StairPlanPoint>();
					obj.Add(stairPlanPoint);
					val.Add(obj);
					num++;
					continue;
				}
				double num5 = num2 / num4;
				double num6 = num3 / num4;
				List<StairPlanPoint> obj2 = new List<StairPlanPoint>();
				obj2.Add(stairPlanPoint);
				obj2.Add(stairPlanPoint2);
				List<StairPlanPoint> val2 = obj2;
				int num7 = num + 2;
				while (num7 < ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count)
				{
					StairPlanPoint stairPlanPoint3 = val2[val2.Count - 1];
					StairPlanPoint stairPlanPoint4 = ireadOnlyList_0[num7];
					double num8 = stairPlanPoint4.X - stairPlanPoint3.X;
					double num9 = stairPlanPoint4.Y - stairPlanPoint3.Y;
					double num10 = Math.Sqrt(num8 * num8 + num9 * num9);
					if (num10 >= 20.0)
					{
						if ((num8 * num5 + num9 * num6) / num10 < 0.998 || !(Math.Abs(num10 - num4) <= 6.0))
						{
							break;
						}
						val2.Add(stairPlanPoint4);
						num7++;
					}
					else
					{
						num7++;
					}
				}
				val.Add(val2);
				num = num7;
				continue;
			}
			List<StairPlanPoint> obj3 = new List<StairPlanPoint>();
			obj3.Add(ireadOnlyList_0[num]);
			val.Add(obj3);
			break;
		}
		return val;
	}

	private static System.Collections.Generic.IList<Curve> qMLcgs3ms2y(System.Collections.Generic.IReadOnlyList<XYZ> ireadOnlyList_0, bool bool_0, bool bool_1, bool bool_2, double double_0)
	{
		List<Curve> val = new List<Curve>();
		if (ireadOnlyList_0 == null || ((System.Collections.Generic.IReadOnlyCollection<XYZ>)ireadOnlyList_0).Count < 2)
		{
			return (System.Collections.Generic.IList<Curve>)val;
		}
		double num = 10.0 / 381.0;
		List<XYZ> val2 = new List<XYZ>(((System.Collections.Generic.IReadOnlyCollection<XYZ>)ireadOnlyList_0).Count);
		int num2 = ((!bool_0) ? ((System.Collections.Generic.IReadOnlyCollection<XYZ>)ireadOnlyList_0).Count : (((System.Collections.Generic.IReadOnlyCollection<XYZ>)ireadOnlyList_0).Count - 1));
		for (int i = 0; i < num2; i++)
		{
			XYZ xYZ = ireadOnlyList_0[i];
			if (val2.Count == 0 || val2[val2.Count - 1].DistanceTo(xYZ) > num)
			{
				val2.Add(xYZ);
			}
		}
		if (!bool_0)
		{
			int num3 = 1;
			while (num3 + 1 < val2.Count)
			{
				XYZ xYZ2 = (val2[num3] - val2[num3 - 1]).Normalize();
				XYZ source = (val2[num3 + 1] - val2[num3]).Normalize();
				if (xYZ2.DotProduct(source) <= 0.9992)
				{
					num3++;
				}
				else
				{
					val2.RemoveAt(num3);
				}
			}
			if (val2.Count >= 3 && (bool_1 || bool_2))
			{
				double num4 = val2[0].DistanceTo(val2[1]);
				if (!(num4 >= double_0))
				{
					if (!bool_2)
					{
						if (bool_1 && num4 > 0.0001)
						{
							XYZ xYZ3 = (val2[0] - val2[1]).Normalize();
							val2[0] = val2[1] + xYZ3 * double_0;
						}
					}
					else
					{
						val2.RemoveAt(0);
					}
				}
				if (val2.Count >= 3)
				{
					int num5 = val2.Count - 1;
					double num6 = val2[num5].DistanceTo(val2[num5 - 1]);
					if (num6 < double_0)
					{
						if (!bool_2)
						{
							if (bool_1 && num6 > 0.0001)
							{
								XYZ xYZ4 = (val2[num5] - val2[num5 - 1]).Normalize();
								val2[num5] = val2[num5 - 1] + xYZ4 * double_0;
							}
						}
						else
						{
							val2.RemoveAt(num5);
						}
					}
				}
			}
			for (int j = 0; j + 1 < val2.Count; j++)
			{
				if (!(val2[j].DistanceTo(val2[j + 1]) <= num))
				{
					val.Add((Curve)Line.CreateBound(val2[j], val2[j + 1]));
				}
			}
			return (System.Collections.Generic.IList<Curve>)val;
		}
		if (val2.Count >= 3)
		{
			for (int k = 0; k < val2.Count; k++)
			{
				XYZ xYZ5 = val2[k];
				XYZ xYZ6 = val2[(k + 1) % val2.Count];
				if (!(xYZ5.DistanceTo(xYZ6) <= num))
				{
					val.Add((Curve)Line.CreateBound(xYZ5, xYZ6));
				}
			}
			return (System.Collections.Generic.IList<Curve>)val;
		}
		return (System.Collections.Generic.IList<Curve>)val;
	}

	private static Rebar Fa6cgHk9Cp1(Document document_0, Instance instance_0, object object_1, object object_2, System.Collections.Generic.IList<Curve> ilist_0, ref vPcgMEhLWZQ1v20RXoCH vPcgMEhLWZQ1v20RXoCH_0)
	{
		_003C_003Ec__DisplayClass14_0 _003C_003Ec__DisplayClass14_ = new _003C_003Ec__DisplayClass14_0();
		if (ilist_0 == null || ((System.Collections.Generic.ICollection<Curve>)ilist_0).Count == 0 || object_1 == null)
		{
			return null;
		}
		if (vPcgMEhLWZQ1v20RXoCH_0 == null)
		{
			_003C_003Ec__DisplayClass14_.R0WhCn2j34k = instance_0.GetTotalTransform().Inverse;
			vPcgMEhLWZQ1v20RXoCH[] obj = new vPcgMEhLWZQ1v20RXoCH[2]
			{
				new vPcgMEhLWZQ1v20RXoCH
				{
					CurveTransform = Transform.Identity,
					VectorTransform = (_003C_003Ec._003C_003E9__14_0 ?? (_003C_003Ec._003C_003E9__14_0 = _003C_003Ec._003C_003E9._003CCreateRebarWithCalibration_003Eb__14_0))
				},
				new vPcgMEhLWZQ1v20RXoCH
				{
					CurveTransform = _003C_003Ec__DisplayClass14_.R0WhCn2j34k,
					VectorTransform = _003C_003Ec__DisplayClass14_.dhMhCVmGRld
				}
			};
			XYZ source = REncgjnT1bm(ilist_0);
			vPcgMEhLWZQ1v20RXoCH[] array = obj;
			foreach (vPcgMEhLWZQ1v20RXoCH vPcgMEhLWZQ1v20RXoCH in array)
			{
				Rebar rebar = WZqcgUEEtTH(document_0, instance_0, object_1, object_2, ilist_0, vPcgMEhLWZQ1v20RXoCH);
				if (rebar != null)
				{
					XYZ xYZ = LJecgNYSQML(rebar);
					if (xYZ == null || !(xYZ.DistanceTo(source) > 1.0))
					{
						vPcgMEhLWZQ1v20RXoCH_0 = vPcgMEhLWZQ1v20RXoCH;
						return rebar;
					}
					document_0.Delete(rebar.Id);
				}
			}
			return null;
		}
		return WZqcgUEEtTH(document_0, instance_0, object_1, object_2, ilist_0, vPcgMEhLWZQ1v20RXoCH_0);
	}

	private static Rebar WZqcgUEEtTH(Document document_0, object object_1, object object_2, object object_3, System.Collections.Generic.IList<Curve> ilist_0, vPcgMEhLWZQ1v20RXoCH vPcgMEhLWZQ1v20RXoCH_0)
	{
		_003C_003Ec__DisplayClass15_0 _003C_003Ec__DisplayClass15_ = new _003C_003Ec__DisplayClass15_0();
		_003C_003Ec__DisplayClass15_.RRmhCHAlZre = vPcgMEhLWZQ1v20RXoCH_0;
		try
		{
			System.Collections.Generic.IList<Curve> list = (System.Collections.Generic.IList<Curve>)Enumerable.ToList<Curve>(Enumerable.Select<Curve, Curve>((System.Collections.Generic.IEnumerable<Curve>)ilist_0, (Func<Curve, Curve>)_003C_003Ec__DisplayClass15_.RtJhCsuTXgH));
			XYZ xYZ = JaMcgck6KcT(_003C_003Ec__DisplayClass15_.RRmhCHAlZre.VectorTransform.Invoke((XYZ)object_3), XYZ.BasisX);
			if (((System.Collections.Generic.ICollection<Curve>)list).Count < 3 || !(list[0].GetEndPoint(0).DistanceTo(list[((System.Collections.Generic.ICollection<Curve>)list).Count - 1].GetEndPoint(1)) < 0.016404199475065617))
			{
				return RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, object_2, null, null, object_1, xYZ, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			}
			return ovAcgLvvATu(document_0, object_1, object_2, xYZ, list);
		}
		catch
		{
			return null;
		}
	}

	private static Rebar ovAcgLvvATu(Document document_0, object object_1, object object_2, XYZ xyz_0, System.Collections.Generic.IList<Curve> ilist_0)
	{
		if (ilist_0 == null || ((System.Collections.Generic.ICollection<Curve>)ilist_0).Count < 3)
		{
			return null;
		}
		List<XYZ> val = new List<XYZ>(((System.Collections.Generic.ICollection<Curve>)ilist_0).Count);
		for (int i = 0; i < ((System.Collections.Generic.ICollection<Curve>)ilist_0).Count; i++)
		{
			val.Add(ilist_0[i].GetEndPoint(0));
		}
		XYZ xYZ = val[1] - val[0];
		XYZ source = val[2] - val[1];
		bool num = xYZ.CrossProduct(source).DotProduct(xyz_0) > 0.0;
		List<XYZ> ireadOnlyList_ = ((!num) ? new List<XYZ>((System.Collections.Generic.IEnumerable<XYZ>)val) : TxrcgCVxWO6((System.Collections.Generic.IReadOnlyList<XYZ>)val));
		List<XYZ> ireadOnlyList_2 = ((!num) ? TxrcgCVxWO6((System.Collections.Generic.IReadOnlyList<XYZ>)val) : new List<XYZ>((System.Collections.Generic.IEnumerable<XYZ>)val));
		System.Collections.Generic.IList<Curve> list = oGTcgiuAoKr((System.Collections.Generic.IReadOnlyList<XYZ>)ireadOnlyList_);
		System.Collections.Generic.IList<Curve> list2 = oGTcgiuAoKr((System.Collections.Generic.IReadOnlyList<XYZ>)ireadOnlyList_2);
		RebarHookType rebarHookType = SnwcglLSTqX(document_0, 135.0);
		RebarHookType rebarHookType2 = SnwcglLSTqX(document_0, 90.0);
		RebarHookType[] array = new RebarHookType[2] { rebarHookType, rebarHookType2 };
		foreach (RebarHookType rebarHookType3 in array)
		{
			if (rebarHookType3 == null)
			{
				continue;
			}
			try
			{
				Rebar rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.StirrupTie, object_2, rebarHookType3, rebarHookType3, object_1, xyz_0, list, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					return rebar;
				}
			}
			catch
			{
			}
			try
			{
				Rebar rebar2 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.StirrupTie, object_2, rebarHookType3, rebarHookType3, object_1, xyz_0, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar2 == null)
				{
					continue;
				}
				return rebar2;
			}
			catch
			{
			}
		}
		System.Collections.Generic.IList<Curve>[] array2 = new System.Collections.Generic.IList<Curve>[2] { list, list2 };
		foreach (System.Collections.Generic.IList<Curve> curves in array2)
		{
			HTRebarHookOrientation[] array3 = new HTRebarHookOrientation[2]
			{
				HTRebarHookOrientation.Right,
				HTRebarHookOrientation.Left
			};
			foreach (HTRebarHookOrientation hTRebarHookOrientation in array3)
			{
				try
				{
					Rebar rebar3 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.StirrupTie, object_2, null, null, object_1, xyz_0, curves, hTRebarHookOrientation, hTRebarHookOrientation, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar3 == null)
					{
						continue;
					}
					return rebar3;
				}
				catch
				{
				}
			}
		}
		System.Collections.Generic.IList<Curve> list3 = Icecgewycpy((System.Collections.Generic.IReadOnlyList<XYZ>)ireadOnlyList_);
		if (((System.Collections.Generic.ICollection<Curve>)list3).Count >= 3)
		{
			array = new RebarHookType[3] { rebarHookType, rebarHookType2, null };
			foreach (RebarHookType rebarHookType4 in array)
			{
				try
				{
					Rebar rebar4 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.StirrupTie, object_2, rebarHookType4, rebarHookType4, object_1, xyz_0, list3, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar4 == null)
					{
						continue;
					}
					return rebar4;
				}
				catch
				{
				}
			}
			try
			{
				Rebar rebar5 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, object_2, null, null, object_1, xyz_0, list3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar5 != null)
				{
					return rebar5;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private static List<XYZ> TxrcgCVxWO6(System.Collections.Generic.IReadOnlyList<XYZ> ireadOnlyList_0)
	{
		List<XYZ> obj = new List<XYZ>(((System.Collections.Generic.IReadOnlyCollection<XYZ>)ireadOnlyList_0).Count);
		obj.Add(ireadOnlyList_0[0]);
		List<XYZ> val = obj;
		for (int num = ((System.Collections.Generic.IReadOnlyCollection<XYZ>)ireadOnlyList_0).Count - 1; num >= 1; num--)
		{
			val.Add(ireadOnlyList_0[num]);
		}
		return val;
	}

	private static System.Collections.Generic.IList<Curve> oGTcgiuAoKr(System.Collections.Generic.IReadOnlyList<XYZ> ireadOnlyList_0)
	{
		List<Curve> val = new List<Curve>(((System.Collections.Generic.IReadOnlyCollection<XYZ>)ireadOnlyList_0).Count);
		double num = 0.016404199475065617;
		for (int i = 0; i < ((System.Collections.Generic.IReadOnlyCollection<XYZ>)ireadOnlyList_0).Count; i++)
		{
			XYZ xYZ = ireadOnlyList_0[i];
			XYZ xYZ2 = ireadOnlyList_0[(i + 1) % ((System.Collections.Generic.IReadOnlyCollection<XYZ>)ireadOnlyList_0).Count];
			if (!(xYZ.DistanceTo(xYZ2) <= num))
			{
				val.Add((Curve)Line.CreateBound(xYZ, xYZ2));
			}
		}
		return (System.Collections.Generic.IList<Curve>)val;
	}

	private static System.Collections.Generic.IList<Curve> Icecgewycpy(System.Collections.Generic.IReadOnlyList<XYZ> ireadOnlyList_0)
	{
		List<Curve> val = new List<Curve>();
		if (ireadOnlyList_0 == null || ((System.Collections.Generic.IReadOnlyCollection<XYZ>)ireadOnlyList_0).Count < 3)
		{
			return (System.Collections.Generic.IList<Curve>)val;
		}
		double num = 10.0 / 381.0;
		for (int i = 0; i < ((System.Collections.Generic.IReadOnlyCollection<XYZ>)ireadOnlyList_0).Count - 1; i++)
		{
			if (!(ireadOnlyList_0[i].DistanceTo(ireadOnlyList_0[i + 1]) <= num))
			{
				val.Add((Curve)Line.CreateBound(ireadOnlyList_0[i], ireadOnlyList_0[i + 1]));
			}
		}
		XYZ xYZ = ireadOnlyList_0[((System.Collections.Generic.IReadOnlyCollection<XYZ>)ireadOnlyList_0).Count - 1];
		XYZ xYZ2 = ireadOnlyList_0[0];
		double num2 = xYZ.DistanceTo(xYZ2);
		if (num2 > num * 2.5)
		{
			double num3 = Math.Min(0.22 * num2, 15.0 / 254.0);
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			XYZ xYZ4 = xYZ2 - xYZ3 * num3;
			if (xYZ.DistanceTo(xYZ4) > num)
			{
				val.Add((Curve)Line.CreateBound(xYZ, xYZ4));
			}
		}
		return (System.Collections.Generic.IList<Curve>)val;
	}

	private static RebarHookType SnwcglLSTqX(Document document_0, double double_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (document_0 == null)
		{
			return null;
		}
		try
		{
			var enumerator = Enumerable.ToList<RebarHookType>(Enumerable.Cast<RebarHookType>((System.Collections.IEnumerable)new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)))).GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					RebarHookType current = enumerator.Current;
					if (current != null && (!(Math.Abs(current.HookAngle * 180.0 / Math.PI - double_0) >= 1.5) || (!string.IsNullOrEmpty(current.Name) && current.Name.Contains($"{double_0:0}"))))
					{
						return current;
					}
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		catch
		{
		}
		return null;
	}

	private static int w0EcgMOMoGW(Document document_0, Instance instance_0, StairLayout stairLayout_0, Transform transform_0, Func<int, RebarBarType> func_0, string string_0, ref vPcgMEhLWZQ1v20RXoCH vPcgMEhLWZQ1v20RXoCH_0)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass21_0 _003C_003Ec__DisplayClass21_ = new _003C_003Ec__DisplayClass21_0();
		_003C_003Ec__DisplayClass21_.mNIhCUWP95A = transform_0;
		int num = 0;
		Stair2DRebarConfig stair2DRebarConfig = stairLayout_0.Rebar2D ?? new Stair2DRebarConfig();
		JXWcgTncQpt(stair2DRebarConfig.BeamTopSpec, 2, 16, out var int_, out var int_2);
		JXWcgTncQpt(stair2DRebarConfig.BeamBotSpec, 2, 16, out var int_3, out var int_4);
		jHwcgvldXqa(stair2DRebarConfig.BeamStirrupSpec, 8, 150.0, out var int_5, out var double_);
		JXWcgTncQpt(stair2DRebarConfig.DcnTopAddSpec, 2, int_2, out var int_6, out var int_7);
		JXWcgTncQpt(stair2DRebarConfig.DcnBotAddSpec, 2, int_4, out var int_8, out var int_9);
		_003C_003Ec__DisplayClass21_.dlXhCLSbeZ2 = Math.Max(20.0, stair2DRebarConfig.CoverMm);
		RebarBarType rebarBarType = func_0.Invoke(int_5);
		bool num2 = string.Equals(stair2DRebarConfig.DcnProfileMode, "CUSTOM", (StringComparison)5) && stair2DRebarConfig.CustomDcnSegments != null && stair2DRebarConfig.CustomDcnSegments.Count > 0;
		StairLandingBeam stairLandingBeam = null;
		if (num2 && stairLayout_0.LandingBeams.Count > 0)
		{
			_003C_003Ec__DisplayClass21_1 _003C_003Ec__DisplayClass21_2 = new _003C_003Ec__DisplayClass21_1();
			_003C_003Ec__DisplayClass21_2.Hp8hCeNcqYH = Enumerable.Sum<Stair2DDcnSegment>((System.Collections.Generic.IEnumerable<Stair2DDcnSegment>)stair2DRebarConfig.CustomDcnSegments, _003C_003Ec._003C_003E9__21_0 ?? (_003C_003Ec._003C_003E9__21_0 = _003C_003Ec._003C_003E9._003CCreateLandingBeamRebars_003Eb__21_0));
			_003C_003Ec__DisplayClass21_2.njPhCiURbko = Enumerable.Sum<Stair2DDcnSegment>((System.Collections.Generic.IEnumerable<Stair2DDcnSegment>)stair2DRebarConfig.CustomDcnSegments, _003C_003Ec._003C_003E9__21_1 ?? (_003C_003Ec._003C_003E9__21_1 = _003C_003Ec._003C_003E9._003CCreateLandingBeamRebars_003Eb__21_1));
			stairLandingBeam = Enumerable.FirstOrDefault<StairLandingBeam>((System.Collections.Generic.IEnumerable<StairLandingBeam>)Enumerable.OrderBy<StairLandingBeam, double>(Enumerable.Where<StairLandingBeam>((System.Collections.Generic.IEnumerable<StairLandingBeam>)stairLayout_0.LandingBeams, _003C_003Ec._003C_003E9__21_2 ?? (_003C_003Ec._003C_003E9__21_2 = _003C_003Ec._003C_003E9._003CCreateLandingBeamRebars_003Eb__21_2)), (Func<StairLandingBeam, double>)_003C_003Ec__DisplayClass21_2.TZthCCRZv43));
		}
		var enumerator = stairLayout_0.LandingBeams.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				StairLandingBeam current = enumerator.Current;
				_003C_003Ec__DisplayClass21_2 _003C_003Ec__DisplayClass21_3 = new _003C_003Ec__DisplayClass21_2();
				_003C_003Ec__DisplayClass21_3.blshCjxAwKo = _003C_003Ec__DisplayClass21_;
				if (current == null || !current.IsValid)
				{
					continue;
				}
				double num3 = Math.Max(150.0, current.WidthMm);
				double num4 = Math.Max(200.0, current.HeightMm);
				double num5 = Math.Max(60.0, num3 - 2.0 * _003C_003Ec__DisplayClass21_3.blshCjxAwKo.dlXhCLSbeZ2);
				_003C_003Ec__DisplayClass21_3.UMBhC9qA5yS = new XYZ(current.Start.X, current.Start.Y, 0.0);
				_003C_003Ec__DisplayClass21_3.QSYhCxVmxsb = JaMcgck6KcT(new XYZ(current.End.X - current.Start.X, current.End.Y - current.Start.Y, 0.0), XYZ.BasisX);
				_003C_003Ec__DisplayClass21_3.mZshCmh2CQe = JaMcgck6KcT(new XYZ(current.OutwardX, current.OutwardY, 0.0), XYZ.BasisY);
				System.Collections.Generic.IReadOnlyList<StairPlanPoint> readOnlyList = (System.Collections.Generic.IReadOnlyList<StairPlanPoint>)current.BuildTopPolyline();
				if (readOnlyList == null || ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)readOnlyList).Count < 2)
				{
					continue;
				}
				if (current == stairLandingBeam)
				{
					readOnlyList = (System.Collections.Generic.IReadOnlyList<StairPlanPoint>)UIQcg9PDWfx(current, readOnlyList, (System.Collections.Generic.IReadOnlyList<Stair2DDcnSegment>)stair2DRebarConfig.CustomDcnSegments);
					current.TopProfile = Enumerable.ToList<StairPlanPoint>((System.Collections.Generic.IEnumerable<StairPlanPoint>)readOnlyList);
				}
				PolylineBeamModel polylineBeamModel = new PolylineBeamModel
				{
					BeamName = ((!string.IsNullOrWhiteSpace(stair2DRebarConfig.BeamName)) ? stair2DRebarConfig.BeamName.Trim() : "DCN"),
					BeamCount = 1,
					StartElevationMm = readOnlyList[0].Y,
					CoverMm = _003C_003Ec__DisplayClass21_3.blshCjxAwKo.dlXhCLSbeZ2,
					AnchorageFactorD = Math.Max(25.0, (stair2DRebarConfig.AnchorageFactor <= 0.0) ? 35.0 : stair2DRebarConfig.AnchorageFactor),
					EndHookFactorD = 10.0,
					TopMainCount = Math.Max(1, int_),
					TopMainDiameter = int_2,
					BotMainCount = Math.Max(1, int_3),
					BotMainDiameter = int_4,
					EnableTopAddRebar = stair2DRebarConfig.EnableDcnTopAddRebar,
					DefaultTopAddCount = Math.Max(2, int_6),
					DefaultTopAddDiameter = int_7,
					DefaultTopAddReachRatio = 0.25,
					EnableBotAddRebar = stair2DRebarConfig.EnableDcnBotAddRebar,
					DefaultBotAddCount = Math.Max(2, int_8),
					DefaultBotAddDiameter = int_9,
					DefaultBotAddTrimRatio = 0.15,
					EnableSideRebar = false
				};
				for (int i = 0; i + 1 < ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)readOnlyList).Count; i++)
				{
					double num6 = readOnlyList[i + 1].X - readOnlyList[i].X;
					double num7 = readOnlyList[i + 1].Y - readOnlyList[i].Y;
					if (Math.Abs(num6) >= 5.0 || !(Math.Abs(num7) < 5.0))
					{
						double num8 = ((Math.Abs(num6) >= 5.0) ? Math.Max(50.0, Math.Abs(num6)) : 0.0);
						bool flag2;
						bool flag = !(flag2 = !(num8 >= 25.0) && Math.Abs(num7) >= 25.0) && (!(Math.Abs(num7) <= 1.0) || (i > 0 && i + 2 < ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)readOnlyList).Count));
						((Collection<PolylineBeamSegment>)(object)polylineBeamModel.Segments).Add(new PolylineBeamSegment
						{
							Index = ((Collection<PolylineBeamSegment>)(object)polylineBeamModel.Segments).Count + 1,
							HorizontalLengthMm = num8,
							ElevationDeltaMm = num7,
							WidthMm = num3,
							HeightMm = num4,
							StirrupDiameter = int_5,
							StirrupLegs = 2,
							StirrupMode = PolylineBeamStirrupMode.Uniform,
							SpacingSupportMm = double_,
							SpacingMidMm = double_,
							BotAddCount = ((!flag2 && stair2DRebarConfig.EnableDcnBotAddRebar && flag) ? Math.Max(2, int_8) : 0),
							BotAddDiameter = int_9,
							BotAddTrimRatio = 0.15
						});
					}
				}
				if (((Collection<PolylineBeamSegment>)(object)polylineBeamModel.Segments).Count == 0)
				{
					continue;
				}
				int count = ((Collection<PolylineBeamSegment>)(object)polylineBeamModel.Segments).Count;
				for (int j = 0; j <= count; j++)
				{
					bool flag3 = j == 0 || j == count;
					((Collection<PolylineBeamNode>)(object)polylineBeamModel.Nodes).Add(new PolylineBeamNode
					{
						NodeIndex = j,
						NodeName = $"N{j}",
						SupportKind = PolylineBeamSupportKind.FreeKnee,
						SupportWidthMm = 0.0,
						SupportHeightBelowMm = num4,
						SupportHeightAboveMm = num4,
						TopNodeRule = KinkNodeRule.AutoTcvn,
						BottomNodeRule = KinkNodeRule.AutoTcvn,
						TopAddCount = ((flag3 && stair2DRebarConfig.EnableDcnTopAddRebar) ? Math.Max(2, int_6) : 0),
						TopAddDiameter = int_7,
						TopAddReachRatio = 0.25
					});
				}
				PolylineBeamContour polylineBeamContour = PolylineBeamGeometryBuilder.YHIePPVXiLl(polylineBeamModel);
				XYZ object_ = JaMcgck6KcT(_003C_003Ec__DisplayClass21_3.blshCjxAwKo.mNIhCUWP95A.OfVector(_003C_003Ec__DisplayClass21_3.mZshCmh2CQe), XYZ.BasisY);
				System.Collections.Generic.IEnumerator<PolylineBeamBarPath> enumerator2 = Enumerable.Where<PolylineBeamBarPath>((System.Collections.Generic.IEnumerable<PolylineBeamBarPath>)polylineBeamContour.PulloutBars, _003C_003Ec._003C_003E9__21_5 ?? (_003C_003Ec._003C_003E9__21_5 = _003C_003Ec._003C_003E9._003CCreateLandingBeamRebars_003Eb__21_5)).GetEnumerator();
				try
				{
					while (((System.Collections.IEnumerator)enumerator2).MoveNext())
					{
						PolylineBeamBarPath current2 = enumerator2.Current;
						if (current2.Points2D == null || current2.Points2D.Count < 2)
						{
							continue;
						}
						RebarBarType rebarBarType2 = func_0.Invoke(current2.DiameterMm);
						if (rebarBarType2 == null)
						{
							continue;
						}
						int num9 = Math.Max(1, current2.CountPerBeam);
						List<XYZ> ireadOnlyList_ = Enumerable.ToList<XYZ>(Enumerable.Select<DamGayKhuc2DVec2, XYZ>((System.Collections.Generic.IEnumerable<DamGayKhuc2DVec2>)current2.Points2D, _003C_003Ec__DisplayClass21_3.Sg4hCNRWESx ?? (_003C_003Ec__DisplayClass21_3.Sg4hCNRWESx = _003C_003Ec__DisplayClass21_3.HX2hCMyrB7T)));
						double double_2 = Math.Max(55.0, 5.0 * (double)current2.DiameterMm) / 304.8;
						Rebar rebar = null;
						System.Collections.Generic.IList<Curve> list = qMLcgs3ms2y((System.Collections.Generic.IReadOnlyList<XYZ>)ireadOnlyList_, bool_0: false, bool_1: false, bool_2: false, double_2);
						if (((System.Collections.Generic.ICollection<Curve>)list).Count > 0)
						{
							rebar = Fa6cgHk9Cp1(document_0, instance_0, rebarBarType2, object_, list, ref vPcgMEhLWZQ1v20RXoCH_0);
						}
						if (rebar == null)
						{
							System.Collections.Generic.IList<Curve> list2 = qMLcgs3ms2y((System.Collections.Generic.IReadOnlyList<XYZ>)ireadOnlyList_, bool_0: false, bool_1: true, bool_2: false, double_2);
							if (((System.Collections.Generic.ICollection<Curve>)list2).Count > 0)
							{
								rebar = Fa6cgHk9Cp1(document_0, instance_0, rebarBarType2, object_, list2, ref vPcgMEhLWZQ1v20RXoCH_0);
							}
						}
						if (rebar == null)
						{
							System.Collections.Generic.IList<Curve> list3 = qMLcgs3ms2y((System.Collections.Generic.IReadOnlyList<XYZ>)ireadOnlyList_, bool_0: false, bool_1: false, bool_2: true, double_2);
							if (((System.Collections.Generic.ICollection<Curve>)list3).Count > 0)
							{
								rebar = Fa6cgHk9Cp1(document_0, instance_0, rebarBarType2, object_, list3, ref vPcgMEhLWZQ1v20RXoCH_0);
							}
						}
						if (rebar == null)
						{
							continue;
						}
						try
						{
							if (num9 < 2)
							{
								rebar.GetShapeDrivenAccessor()?.SetLayoutAsSingle();
							}
							else
							{
								rebar.GetShapeDrivenAccessor()?.SetLayoutAsFixedNumber(num9, num5 / 304.8, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
							}
						}
						catch
						{
						}
						AiwcgmsFycW(rebar, string_0, 90 + current2.BarMark, $"HT_Stair3D_DCN_{current2.LayerGroup}_{current2.BarMark}");
						StairRebarUtils.MDAntLNpI1g(document_0, rebar);
						num++;
					}
				}
				finally
				{
					((System.IDisposable)enumerator2)?.Dispose();
				}
				if (rebarBarType == null)
				{
					continue;
				}
				XYZ object_2 = JaMcgck6KcT(_003C_003Ec__DisplayClass21_3.blshCjxAwKo.mNIhCUWP95A.OfVector(_003C_003Ec__DisplayClass21_3.QSYhCxVmxsb), XYZ.BasisX);
				for (int k = 0; k < ((Collection<PolylineBeamSegment>)(object)polylineBeamModel.Segments).Count; k++)
				{
					PolylineBeamSegment PolylineBeamSegment = ((Collection<PolylineBeamSegment>)(object)polylineBeamModel.Segments)[k];
					if (!(PolylineBeamSegment.HorizontalLengthMm >= 50.0))
					{
						continue;
					}
					PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q = polylineBeamContour.SegmentStirrups[k];
					if (yjKXnyeDDjuqmu4HZ1Q.TotalStirrupCount <= 0)
					{
						continue;
					}
					DamGayKhuc2DVec2 DamGayKhuc2DVec2 = polylineBeamContour.SpineNodes[k];
					DamGayKhuc2DVec2 damGayKhuc2DVec22 = polylineBeamContour.SegmentDirVectors[k];
					double x = damGayKhuc2DVec22.X;
					double y = damGayKhuc2DVec22.Y;
					double leftClearStartMm = yjKXnyeDDjuqmu4HZ1Q.LeftClearStartMm;
					double rightClearEndMm = yjKXnyeDDjuqmu4HZ1Q.RightClearEndMm;
					if (rightClearEndMm <= leftClearStartMm + 25.0)
					{
						continue;
					}
					double num10 = Math.Max(80.0, PolylineBeamSegment.HeightMm - 2.0 * _003C_003Ec__DisplayClass21_3.blshCjxAwKo.dlXhCLSbeZ2);
					XYZ xYZ = JaMcgck6KcT(_003C_003Ec__DisplayClass21_3.QSYhCxVmxsb * x + XYZ.BasisZ * y, _003C_003Ec__DisplayClass21_3.QSYhCxVmxsb);
					XYZ xYZ2 = JaMcgck6KcT(-_003C_003Ec__DisplayClass21_3.QSYhCxVmxsb * y + XYZ.BasisZ * x, XYZ.BasisZ);
					XYZ xYZ3 = _003C_003Ec__DisplayClass21_3.UMBhC9qA5yS + _003C_003Ec__DisplayClass21_3.QSYhCxVmxsb * DamGayKhuc2DVec2.X + XYZ.BasisZ * DamGayKhuc2DVec2.Y + xYZ * leftClearStartMm - xYZ2 * _003C_003Ec__DisplayClass21_3.blshCjxAwKo.dlXhCLSbeZ2;
					XYZ xYZ4 = xYZ3 - xYZ2 * num10;
					List<XYZ> obj2 = new List<XYZ>();
					obj2.Add(_003C_003Ec__DisplayClass21_3.blshCjxAwKo.mNIhCUWP95A.OfPoint((xYZ4 + _003C_003Ec__DisplayClass21_3.mZshCmh2CQe * _003C_003Ec__DisplayClass21_3.blshCjxAwKo.dlXhCLSbeZ2) / 304.8));
					obj2.Add(_003C_003Ec__DisplayClass21_3.blshCjxAwKo.mNIhCUWP95A.OfPoint((xYZ4 + _003C_003Ec__DisplayClass21_3.mZshCmh2CQe * (num3 - _003C_003Ec__DisplayClass21_3.blshCjxAwKo.dlXhCLSbeZ2)) / 304.8));
					obj2.Add(_003C_003Ec__DisplayClass21_3.blshCjxAwKo.mNIhCUWP95A.OfPoint((xYZ3 + _003C_003Ec__DisplayClass21_3.mZshCmh2CQe * (num3 - _003C_003Ec__DisplayClass21_3.blshCjxAwKo.dlXhCLSbeZ2)) / 304.8));
					obj2.Add(_003C_003Ec__DisplayClass21_3.blshCjxAwKo.mNIhCUWP95A.OfPoint((xYZ3 + _003C_003Ec__DisplayClass21_3.mZshCmh2CQe * _003C_003Ec__DisplayClass21_3.blshCjxAwKo.dlXhCLSbeZ2) / 304.8));
					obj2.Add(_003C_003Ec__DisplayClass21_3.blshCjxAwKo.mNIhCUWP95A.OfPoint((xYZ4 + _003C_003Ec__DisplayClass21_3.mZshCmh2CQe * _003C_003Ec__DisplayClass21_3.blshCjxAwKo.dlXhCLSbeZ2) / 304.8));
					System.Collections.Generic.IList<Curve> list4 = qMLcgs3ms2y((System.Collections.Generic.IReadOnlyList<XYZ>)obj2, bool_0: true, bool_1: false, bool_2: false, 0.1);
					if (((System.Collections.Generic.ICollection<Curve>)list4).Count >= 4)
					{
						XYZ xYZ5 = JaMcgck6KcT(_003C_003Ec__DisplayClass21_3.blshCjxAwKo.mNIhCUWP95A.OfVector(xYZ), object_2);
						Rebar rebar2 = Fa6cgHk9Cp1(document_0, instance_0, rebarBarType, xYZ5, list4, ref vPcgMEhLWZQ1v20RXoCH_0);
						if (rebar2 != null)
						{
							Uxrcgxu47lR(rebar2, double_ / 304.8, (rightClearEndMm - leftClearStartMm) / 304.8, xYZ5, vPcgMEhLWZQ1v20RXoCH_0);
							AiwcgmsFycW(rebar2, string_0, 92, "HT_Stair3D_DCN_STIR");
							StairRebarUtils.MDAntLNpI1g(document_0, rebar2);
							num++;
						}
					}
				}
			}
			return num;
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	private static List<StairPlanPoint> UIQcg9PDWfx(StairLandingBeam stairLandingBeam_0, System.Collections.Generic.IReadOnlyList<StairPlanPoint> ireadOnlyList_0, System.Collections.Generic.IReadOnlyList<Stair2DDcnSegment> ireadOnlyList_1)
	{
		_003C_003Ec__DisplayClass22_0 _003C_003Ec__DisplayClass22_ = new _003C_003Ec__DisplayClass22_0();
		object obj;
		if (ireadOnlyList_1 == null || ((System.Collections.Generic.IReadOnlyCollection<Stair2DDcnSegment>)ireadOnlyList_1).Count == 0)
		{
			if (ireadOnlyList_0 != null)
			{
				obj = Enumerable.ToList<StairPlanPoint>((System.Collections.Generic.IEnumerable<StairPlanPoint>)ireadOnlyList_0);
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<StairPlanPoint>();
			goto IL_001b;
		}
		double num = Enumerable.Sum<Stair2DDcnSegment>((System.Collections.Generic.IEnumerable<Stair2DDcnSegment>)ireadOnlyList_1, _003C_003Ec._003C_003E9__22_0 ?? (_003C_003Ec._003C_003E9__22_0 = _003C_003Ec._003C_003E9._003CBuildSyncedTopPolylineFromCustomSegments_003Eb__22_0));
		double num2 = Enumerable.Sum<Stair2DDcnSegment>((System.Collections.Generic.IEnumerable<Stair2DDcnSegment>)ireadOnlyList_1, _003C_003Ec._003C_003E9__22_1 ?? (_003C_003Ec._003C_003E9__22_1 = _003C_003Ec._003C_003E9._003CBuildSyncedTopPolylineFromCustomSegments_003Eb__22_1));
		if (num >= 50.0)
		{
			double num3 = ((ireadOnlyList_0 != null && ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count > 0) ? ireadOnlyList_0[0].Y : stairLandingBeam_0.StructureTopMm);
			double num4 = ((ireadOnlyList_0 != null && ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count > 0) ? ireadOnlyList_0[((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count - 1].Y : stairLandingBeam_0.StructureTopMm);
			double num5 = ((ireadOnlyList_0 != null && ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count > 0) ? Enumerable.Max<StairPlanPoint>((System.Collections.Generic.IEnumerable<StairPlanPoint>)ireadOnlyList_0, _003C_003Ec._003C_003E9__22_2 ?? (_003C_003Ec._003C_003E9__22_2 = _003C_003Ec._003C_003E9._003CBuildSyncedTopPolylineFromCustomSegments_003Eb__22_2)) : stairLandingBeam_0.StructureTopMm);
			bool num6 = (num4 - num3) * num2 < -1.0;
			double num7 = stairLandingBeam_0.LengthMm / Math.Max(1.0, num);
			List<StairPlanPoint> obj2 = new List<StairPlanPoint>();
			obj2.Add(new StairPlanPoint(0.0, 0.0));
			List<StairPlanPoint> val = obj2;
			double num8 = 0.0;
			double num9 = 0.0;
			if (num6)
			{
				for (int num10 = ((System.Collections.Generic.IReadOnlyCollection<Stair2DDcnSegment>)ireadOnlyList_1).Count - 1; num10 >= 0; num10--)
				{
					num8 += Math.Max(0.0, ireadOnlyList_1[num10].HorizontalLengthMm) * num7;
					num9 -= ireadOnlyList_1[num10].ElevationDeltaMm;
					val.Add(new StairPlanPoint(num8, num9));
				}
			}
			else
			{
				for (int i = 0; i < ((System.Collections.Generic.IReadOnlyCollection<Stair2DDcnSegment>)ireadOnlyList_1).Count; i++)
				{
					num8 += Math.Max(0.0, ireadOnlyList_1[i].HorizontalLengthMm) * num7;
					num9 += ireadOnlyList_1[i].ElevationDeltaMm;
					val.Add(new StairPlanPoint(num8, num9));
				}
			}
			double num11 = Enumerable.Max<StairPlanPoint>((System.Collections.Generic.IEnumerable<StairPlanPoint>)val, _003C_003Ec._003C_003E9__22_3 ?? (_003C_003Ec._003C_003E9__22_3 = _003C_003Ec._003C_003E9._003CBuildSyncedTopPolylineFromCustomSegments_003Eb__22_3));
			_003C_003Ec__DisplayClass22_.yYhhCTeu5Zm = num5 - num11;
			return Enumerable.ToList<StairPlanPoint>(Enumerable.Select<StairPlanPoint, StairPlanPoint>((System.Collections.Generic.IEnumerable<StairPlanPoint>)val, (Func<StairPlanPoint, StairPlanPoint>)_003C_003Ec__DisplayClass22_.awvhCcFoiXT));
		}
		object obj3;
		if (ireadOnlyList_0 != null)
		{
			obj3 = Enumerable.ToList<StairPlanPoint>((System.Collections.Generic.IEnumerable<StairPlanPoint>)ireadOnlyList_0);
			if (obj3 != null)
			{
				goto IL_0195;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = new List<StairPlanPoint>();
		goto IL_0195;
		IL_001b:
		return (List<StairPlanPoint>)obj;
		IL_0195:
		return (List<StairPlanPoint>)obj3;
	}

	private static void Uxrcgxu47lR(Rebar rebar_0, double double_0, double double_1, XYZ xyz_0 = null, vPcgMEhLWZQ1v20RXoCH vPcgMEhLWZQ1v20RXoCH_0 = null)
	{
		if (rebar_0 == null)
		{
			return;
		}
		try
		{
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
			if (shapeDrivenAccessor == null || !(double_0 > 0.0001) || !(double_1 > double_0 * 0.5))
			{
				return;
			}
			bool flag = true;
			XYZ xYZ = null;
			if (xyz_0 != null)
			{
				xYZ = ((vPcgMEhLWZQ1v20RXoCH_0 != null && vPcgMEhLWZQ1v20RXoCH_0.VectorTransform != null) ? JaMcgck6KcT(vPcgMEhLWZQ1v20RXoCH_0.VectorTransform.Invoke(xyz_0), xyz_0) : xyz_0);
				try
				{
					XYZ normal = shapeDrivenAccessor.Normal;
					if (normal != null && !(normal.DotProduct(xYZ) >= 0.0))
					{
						flag = false;
					}
				}
				catch
				{
				}
			}
			shapeDrivenAccessor.SetLayoutAsMaximumSpacing(double_0, double_1, flag, includeFirstBar: true, includeLastBar: true);
			if (xYZ == null || rebar_0.NumberOfBarPositions <= 1)
			{
				return;
			}
			try
			{
				Transform barPositionTransform = shapeDrivenAccessor.GetBarPositionTransform(rebar_0.NumberOfBarPositions - 1);
				if (barPositionTransform != null && barPositionTransform.Origin.DotProduct(xYZ) < -1E-05)
				{
					shapeDrivenAccessor.SetLayoutAsMaximumSpacing(double_0, double_1, !flag, includeFirstBar: true, includeLastBar: true);
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	private static void AiwcgmsFycW(Element element_0, string string_0, int int_0, string string_1)
	{
		if (element_0 == null)
		{
			return;
		}
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
			if (parameter != null && !parameter.IsReadOnly && !string.IsNullOrWhiteSpace(string_0))
			{
				parameter.Set(string_0);
			}
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.REBAR_ELEM_SCHEDULE_MARK);
			if (parameter2 != null && !parameter2.IsReadOnly && int_0 > 0)
			{
				parameter2.Set(int_0.ToString((IFormatProvider)(object)CultureInfo.InvariantCulture));
			}
			Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter3 != null && !parameter3.IsReadOnly && !string.IsNullOrWhiteSpace(string_1))
			{
				parameter3.Set(string_1);
			}
		}
		catch
		{
		}
	}

	private static XYZ REncgjnT1bm(System.Collections.Generic.IList<Curve> ilist_0)
	{
		if (ilist_0 == null || ((System.Collections.Generic.ICollection<Curve>)ilist_0).Count == 0)
		{
			return XYZ.Zero;
		}
		return ilist_0[((System.Collections.Generic.ICollection<Curve>)ilist_0).Count / 2].Evaluate(0.5, normalized: true);
	}

	private static XYZ LJecgNYSQML(Rebar rebar_0)
	{
		try
		{
			System.Collections.Generic.IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves == null || ((System.Collections.Generic.ICollection<Curve>)centerlineCurves).Count == 0)
			{
				return null;
			}
			return REncgjnT1bm(centerlineCurves);
		}
		catch
		{
			return null;
		}
	}

	private static XYZ JaMcgck6KcT(XYZ xyz_0, object object_1)
	{
		if (xyz_0 != null)
		{
			double length = xyz_0.GetLength();
			if (!(length <= 1E-06))
			{
				return xyz_0 / length;
			}
			return (XYZ)object_1;
		}
		return (XYZ)object_1;
	}

	private static void JXWcgTncQpt(string string_0, int int_0, int int_1, out int int_2, out int int_3)
	{
		int_2 = int_0;
		int_3 = int_1;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		string text = string_0.Trim().ToLowerInvariant();
		int num = text.IndexOf('d');
		if (num < 0)
		{
			num = text.IndexOf('ø');
		}
		if (num > 0)
		{
			int num2 = default(int);
			if (int.TryParse(text.Substring(0, num).Trim(), out num2) && num2 > 0)
			{
				int_2 = num2;
			}
			int num3 = default(int);
			if (int.TryParse(text.Substring(num + 1).Trim(), out num3) && num3 >= 6)
			{
				int_3 = num3;
			}
		}
	}

	private static StairPlanRebarOverride mFEcg3TZO5X(object object_1, StairPlanRebarOverride stairPlanRebarOverride_0, StairFlightStations stairFlightStations_0, double double_0, bool bool_0)
	{
		if (stairPlanRebarOverride_0 == null || object_1 == null || stairFlightStations_0 == null || stairPlanRebarOverride_0.Points == null || stairPlanRebarOverride_0.Points.Count < 2)
		{
			return stairPlanRebarOverride_0;
		}
		string text = stairPlanRebarOverride_0.Role ?? string.Empty;
		double num = Math.Max(8.0, (double)stairPlanRebarOverride_0.DiameterMm);
		List<StairPlanPoint> val = Enumerable.ToList<StairPlanPoint>(Enumerable.Select<StairPlanPoint, StairPlanPoint>((System.Collections.Generic.IEnumerable<StairPlanPoint>)stairPlanRebarOverride_0.Points, _003C_003Ec._003C_003E9__29_0 ?? (_003C_003Ec._003C_003E9__29_0 = _003C_003Ec._003C_003E9._003CBuildAdjustedLongitudinalBarFor3D_003Eb__29_0)));
		if (bool_0)
		{
			if (!string.Equals(text, "BOT_LANDING_BOT", (StringComparison)5))
			{
				if (!string.Equals(text, "TOP_LANDING_BOT", (StringComparison)5))
				{
					if (stairFlightStations_0.HasWinderBot || !string.Equals(text, "BOT_FLIGHT", (StringComparison)5))
					{
						if (!stairFlightStations_0.HasWinderBot && (string.Equals(text, "TOP_LEFT", (StringComparison)5) || string.Equals(text, "TOP_FLIGHT", (StringComparison)5)))
						{
							for (int i = 0; i < Math.Min(3, val.Count); i++)
							{
								if (!(val[i].X > stairFlightStations_0.UKneeBot + stairFlightStations_0.Hs + 25.0))
								{
									val[i] = new StairPlanPoint(val[i].X, val[i].Y - num);
								}
							}
						}
					}
					else
					{
						for (int j = 0; j < Math.Min(3, val.Count); j++)
						{
							if (!(val[j].X > stairFlightStations_0.UKneeBot + stairFlightStations_0.Hs + 25.0))
							{
								val[j] = new StairPlanPoint(val[j].X, val[j].Y + num);
							}
						}
					}
				}
				else
				{
					for (int k = 0; k < val.Count; k++)
					{
						if (val[k].X <= stairFlightStations_0.UKneeBot + stairFlightStations_0.Hs + 10.0)
						{
							val[k] = new StairPlanPoint(val[k].X, val[k].Y - num);
						}
					}
				}
			}
			else
			{
				for (int l = 0; l < val.Count; l++)
				{
					if (!(val[l].X > stairFlightStations_0.UKneeBot + stairFlightStations_0.Hs + 10.0))
					{
						val[l] = new StairPlanPoint(val[l].X, val[l].Y + num);
					}
				}
			}
			return new StairPlanRebarOverride
			{
				Mark = stairPlanRebarOverride_0.Mark,
				DiameterMm = stairPlanRebarOverride_0.DiameterMm,
				SpacingMm = stairPlanRebarOverride_0.SpacingMm,
				Role = stairPlanRebarOverride_0.Role,
				OverrideKey = stairPlanRebarOverride_0.OverrideKey,
				OverrideCount = stairPlanRebarOverride_0.OverrideCount,
				DistributionWidthMm = stairPlanRebarOverride_0.DistributionWidthMm,
				Note = stairPlanRebarOverride_0.Note,
				Points = val,
				PickPoint = stairPlanRebarOverride_0.PickPoint,
				ShelfPoint = stairPlanRebarOverride_0.ShelfPoint,
				CircleOnRight = stairPlanRebarOverride_0.CircleOnRight
			};
		}
		return stairPlanRebarOverride_0;
	}

	private static System.Collections.Generic.IReadOnlyList<StairPlanPoint> MlxcgZ7AksT(StairSectionRebarOverride stairSectionRebarOverride_0, StairFlightStations stairFlightStations_0, bool bool_0, bool bool_1)
	{
		if (stairSectionRebarOverride_0 == null || stairSectionRebarOverride_0.DotCenters == null || stairFlightStations_0 == null)
		{
			return (System.Collections.Generic.IReadOnlyList<StairPlanPoint>)(stairSectionRebarOverride_0?.DotCenters);
		}
		string text = stairSectionRebarOverride_0.ZoneRole ?? string.Empty;
		if (!bool_0 || (!string.Equals(text, "DIST_LD1_BOT", (StringComparison)5) && !string.Equals(text, "DIST_LD1_TOP", (StringComparison)5)))
		{
			if (!bool_1 || (!string.Equals(text, "DIST_LD2_BOT", (StringComparison)5) && !string.Equals(text, "DIST_LD2_TOP", (StringComparison)5)))
			{
				return (System.Collections.Generic.IReadOnlyList<StairPlanPoint>)stairSectionRebarOverride_0.DotCenters;
			}
			_003C_003Ec__DisplayClass30_1 _003C_003Ec__DisplayClass30_ = new _003C_003Ec__DisplayClass30_1();
			_003C_003Ec__DisplayClass30_.B9LhCRCQFSo = stairFlightStations_0.UKneeTop + 65.0;
			return (System.Collections.Generic.IReadOnlyList<StairPlanPoint>)Enumerable.ToList<StairPlanPoint>(Enumerable.Where<StairPlanPoint>((System.Collections.Generic.IEnumerable<StairPlanPoint>)stairSectionRebarOverride_0.DotCenters, (Func<StairPlanPoint, bool>)_003C_003Ec__DisplayClass30_.OOChCPKKqxv));
		}
		_003C_003Ec__DisplayClass30_0 _003C_003Ec__DisplayClass30_2 = new _003C_003Ec__DisplayClass30_0();
		_003C_003Ec__DisplayClass30_2.ED7hCZOLTY7 = stairFlightStations_0.UKneeBot - 25.0;
		return (System.Collections.Generic.IReadOnlyList<StairPlanPoint>)Enumerable.ToList<StairPlanPoint>(Enumerable.Where<StairPlanPoint>((System.Collections.Generic.IEnumerable<StairPlanPoint>)stairSectionRebarOverride_0.DotCenters, (Func<StairPlanPoint, bool>)_003C_003Ec__DisplayClass30_2.udQhC37AEk0));
	}

	private static void R1WcgPPnsey(List<zbc6EqhLuMDvwH3SBGZR> list_0, gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID_0, Transform transform_0, System.Collections.Generic.IReadOnlyList<StairPlanPoint> ireadOnlyList_0, double double_0)
	{
		if (list_0 == null || gONf6uhLrvF7hvOvC7ID_0 == null || ireadOnlyList_0 == null || ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count < 2)
		{
			return;
		}
		for (int i = 0; i + 1 < ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count; i++)
		{
			StairPlanPoint stairPlanPoint = ireadOnlyList_0[i];
			StairPlanPoint stairPlanPoint2 = ireadOnlyList_0[i + 1];
			if (Math.Sqrt((stairPlanPoint2.X - stairPlanPoint.X) * (stairPlanPoint2.X - stairPlanPoint.X) + (stairPlanPoint2.Y - stairPlanPoint.Y) * (stairPlanPoint2.Y - stairPlanPoint.Y)) >= 250.0)
			{
				XYZ xYZ = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint.X, 0.0 - double_0, stairPlanPoint.Y);
				XYZ xYZ2 = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint.X, double_0, stairPlanPoint.Y);
				XYZ xYZ3 = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint2.X, 0.0 - double_0, stairPlanPoint2.Y);
				XYZ xYZ4 = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint2.X, double_0, stairPlanPoint2.Y);
				XYZ xyz_ = JaMcgck6KcT(xYZ3 - xYZ, XYZ.BasisX);
				list_0.Add(XZgcgJFn4Gd(xyz_, xYZ, xYZ2, xYZ3, xYZ4));
			}
		}
	}

	private static zbc6EqhLuMDvwH3SBGZR KwNcgR2D2EK(gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID_0, Transform transform_0, System.Collections.Generic.IReadOnlyList<StairPlanPoint> ireadOnlyList_0, double double_0)
	{
		if (gONf6uhLrvF7hvOvC7ID_0 == null || ireadOnlyList_0 == null || ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count == 0)
		{
			return null;
		}
		StairPlanPoint stairPlanPoint = ireadOnlyList_0[0];
		StairPlanPoint stairPlanPoint2 = ireadOnlyList_0[((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count - 1];
		XYZ xYZ = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint.X, 0.0 - double_0, stairPlanPoint.Y);
		XYZ xYZ2 = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint.X, double_0, stairPlanPoint.Y);
		XYZ xYZ3 = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint2.X, 0.0 - double_0, stairPlanPoint2.Y);
		XYZ xYZ4 = whHcqt6wbyC(gONf6uhLrvF7hvOvC7ID_0, transform_0, stairPlanPoint2.X, double_0, stairPlanPoint2.Y);
		return XZgcgJFn4Gd(JaMcgck6KcT(xYZ2 - xYZ, XYZ.BasisX), xYZ, xYZ2, xYZ3, xYZ4);
	}

	private static zbc6EqhLuMDvwH3SBGZR XZgcgJFn4Gd(XYZ xyz_0, params XYZ[] corners)
	{
		double num = 1.7976931348623157E+308;
		double num2 = -1.7976931348623157E+308;
		double num3 = 1.7976931348623157E+308;
		double num4 = -1.7976931348623157E+308;
		double num5 = 1.7976931348623157E+308;
		double num6 = -1.7976931348623157E+308;
		foreach (XYZ xYZ in corners)
		{
			if (xYZ != null)
			{
				if (!(xYZ.X >= num))
				{
					num = xYZ.X;
				}
				if (!(xYZ.X <= num2))
				{
					num2 = xYZ.X;
				}
				if (!(xYZ.Y >= num3))
				{
					num3 = xYZ.Y;
				}
				if (!(xYZ.Y <= num4))
				{
					num4 = xYZ.Y;
				}
				if (!(xYZ.Z >= num5))
				{
					num5 = xYZ.Z;
				}
				if (!(xYZ.Z <= num6))
				{
					num6 = xYZ.Z;
				}
			}
		}
		return new zbc6EqhLuMDvwH3SBGZR
		{
			BarDir = xyz_0,
			MinXFt = num,
			MaxXFt = num2,
			MinYFt = num3,
			MaxYFt = num4,
			MinZFt = num5,
			MaxZFt = num6
		};
	}

	private static bool OvUcgDWjgDq(System.Collections.Generic.IReadOnlyList<zbc6EqhLuMDvwH3SBGZR> ireadOnlyList_0, zbc6EqhLuMDvwH3SBGZR zbc6EqhLuMDvwH3SBGZR_0)
	{
		if (ireadOnlyList_0 == null || zbc6EqhLuMDvwH3SBGZR_0 == null || zbc6EqhLuMDvwH3SBGZR_0.BarDir == null)
		{
			return false;
		}
		double num = 0.0853018372703412;
		double num2 = 0.11482939632545931;
		System.Collections.Generic.IEnumerator<zbc6EqhLuMDvwH3SBGZR> enumerator = ((System.Collections.Generic.IEnumerable<zbc6EqhLuMDvwH3SBGZR>)ireadOnlyList_0).GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				zbc6EqhLuMDvwH3SBGZR current = enumerator.Current;
				if (current == null || current.BarDir == null || Math.Abs(current.BarDir.DotProduct(zbc6EqhLuMDvwH3SBGZR_0.BarDir)) < 0.96)
				{
					continue;
				}
				double num3 = 0.5 * (current.MinZFt + current.MaxZFt);
				double num4 = 0.5 * (zbc6EqhLuMDvwH3SBGZR_0.MinZFt + zbc6EqhLuMDvwH3SBGZR_0.MaxZFt);
				if (Math.Abs(num3 - num4) > num)
				{
					continue;
				}
				double num5 = Math.Min(current.MaxXFt + num2, zbc6EqhLuMDvwH3SBGZR_0.MaxXFt + num2) - Math.Max(current.MinXFt - num2, zbc6EqhLuMDvwH3SBGZR_0.MinXFt - num2);
				double num6 = Math.Min(current.MaxYFt + num2, zbc6EqhLuMDvwH3SBGZR_0.MaxYFt + num2) - Math.Max(current.MinYFt - num2, zbc6EqhLuMDvwH3SBGZR_0.MinYFt - num2);
				if (!(num5 <= 0.0) && !(num6 <= 0.0))
				{
					double num7 = Math.Max(100.0 / 381.0, zbc6EqhLuMDvwH3SBGZR_0.MaxXFt - zbc6EqhLuMDvwH3SBGZR_0.MinXFt);
					double num8 = Math.Max(100.0 / 381.0, zbc6EqhLuMDvwH3SBGZR_0.MaxYFt - zbc6EqhLuMDvwH3SBGZR_0.MinYFt);
					if (num5 >= 0.65 * num7 && !(num6 < 0.65 * num8))
					{
						return true;
					}
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
		return false;
	}

	private static List<StairPlanPoint> dsocgbLAoGg(System.Collections.Generic.IReadOnlyList<StairPlanPoint> ireadOnlyList_0, double double_0)
	{
		List<StairPlanPoint> val = new List<StairPlanPoint>();
		if (ireadOnlyList_0 == null || ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count < 2)
		{
			return val;
		}
		double x = ireadOnlyList_0[0].X;
		double x2 = ireadOnlyList_0[((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count - 1].X;
		List<StairPlanPoint> val2 = new List<StairPlanPoint>();
		List<StairPlanPoint> val3 = new List<StairPlanPoint>();
		for (int i = 0; i + 1 < ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count; i++)
		{
			double num = ireadOnlyList_0[i + 1].X - ireadOnlyList_0[i].X;
			double num2 = ireadOnlyList_0[i + 1].Y - ireadOnlyList_0[i].Y;
			if (num >= 35.0)
			{
				double num3 = num2 / num;
				double num4 = double_0 * Math.Sqrt(1.0 + num3 * num3);
				val2.Add(new StairPlanPoint(ireadOnlyList_0[i].X, ireadOnlyList_0[i].Y - num4));
				val3.Add(new StairPlanPoint(ireadOnlyList_0[i + 1].X, ireadOnlyList_0[i + 1].Y - num4));
			}
		}
		if (val2.Count != 0)
		{
			int num5 = 0;
			while (num5 + 1 < val2.Count)
			{
				double num6 = (val3[num5].Y - val2[num5].Y) / Math.Max(1.0, val3[num5].X - val2[num5].X);
				double num7 = (val3[num5 + 1].Y - val2[num5 + 1].Y) / Math.Max(1.0, val3[num5 + 1].X - val2[num5 + 1].X);
				if (Math.Abs(num6 - num7) >= 0.03)
				{
					num5++;
					continue;
				}
				val3[num5] = val3[num5 + 1];
				val2.RemoveAt(num5 + 1);
				val3.RemoveAt(num5 + 1);
			}
			val.Add(val2[0]);
			for (int j = 0; j + 1 < val2.Count; j++)
			{
				StairPlanPoint stairPlanPoint = val2[j];
				StairPlanPoint stairPlanPoint2 = val3[j];
				StairPlanPoint stairPlanPoint3 = val2[j + 1];
				StairPlanPoint stairPlanPoint4 = val3[j + 1];
				double num8 = stairPlanPoint2.X - stairPlanPoint.X;
				double num9 = stairPlanPoint2.Y - stairPlanPoint.Y;
				double num10 = stairPlanPoint4.X - stairPlanPoint3.X;
				double num11 = stairPlanPoint4.Y - stairPlanPoint3.Y;
				double num12 = num8 * num11 - num9 * num10;
				if (Math.Abs(num12) > 1E-06)
				{
					double num13 = ((stairPlanPoint3.X - stairPlanPoint.X) * num11 - (stairPlanPoint3.Y - stairPlanPoint.Y) * num10) / num12;
					double num14 = stairPlanPoint.X + num13 * num8;
					double y = stairPlanPoint.Y + num13 * num9;
					if (num14 > x + 45.0 && num14 < x2 - 45.0)
					{
						val.Add(new StairPlanPoint(num14, y));
						continue;
					}
				}
				double x3 = 0.5 * (stairPlanPoint2.X + stairPlanPoint3.X);
				double y2 = 0.5 * (stairPlanPoint2.Y + stairPlanPoint3.Y);
				val.Add(new StairPlanPoint(x3, y2));
			}
			val.Add(val3[val3.Count - 1]);
			return val;
		}
		val.Add(new StairPlanPoint(ireadOnlyList_0[0].X, ireadOnlyList_0[0].Y - double_0));
		val.Add(new StairPlanPoint(ireadOnlyList_0[((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count - 1].X, ireadOnlyList_0[((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)ireadOnlyList_0).Count - 1].Y - double_0));
		return val;
	}

	private static void jHwcgvldXqa(string string_0, int int_0, double double_0, out int int_1, out double double_1)
	{
		int_1 = int_0;
		double_1 = double_0;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Trim().ToLowerInvariant().TrimStart(new char[2] { 'd', 'ø' });
			char[] array = new char[4] { 'a', '@', '-', '/' };
			string[] array2 = text.Split(array, (StringSplitOptions)1);
			int num = default(int);
			if (array2.Length >= 1 && int.TryParse(array2[0].Trim(), out num) && num >= 6)
			{
				int_1 = num;
			}
			double num2 = default(double);
			if (array2.Length >= 2 && double.TryParse(array2[1].Trim(), (NumberStyles)167, (IFormatProvider)(object)CultureInfo.InvariantCulture, out num2) && num2 >= 50.0)
			{
				double_1 = num2;
			}
		}
	}

	public static List<ocZZCshL4A5m0RsgjkAs> sQrcgBMCkZh(StairLayout stairLayout_0, out int int_0, out int int_1, out int int_2)
	{
		//IL_0bba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass39_0 _003C_003Ec__DisplayClass39_ = new _003C_003Ec__DisplayClass39_0();
		int_0 = 0;
		int_1 = 0;
		int_2 = 0;
		List<ocZZCshL4A5m0RsgjkAs> val = new List<ocZZCshL4A5m0RsgjkAs>();
		if (stairLayout_0 != null)
		{
			Stair2DRebarConfig stair2DRebarConfig = stairLayout_0.Rebar2D ?? new Stair2DRebarConfig();
			double num = Math.Max(15.0, stair2DRebarConfig.CoverMm);
			Transform transform_ = null;
			_003C_003Ec__DisplayClass39_.sections = StairSectionBuilder.BkMcq1dCxeS(stairLayout_0);
			if (_003C_003Ec__DisplayClass39_.sections == null || _003C_003Ec__DisplayClass39_.sections.Count == 0)
			{
				return val;
			}
			StairRebarLayoutBuilder.sOmcaUvnjme(stairLayout_0, _003C_003Ec__DisplayClass39_.sections, out var _);
			List<gONf6uhLrvF7hvOvC7ID> val2 = ylecqddUGte(stairLayout_0, (System.Collections.Generic.IReadOnlyList<StairSectionData>)_003C_003Ec__DisplayClass39_.sections);
			List<zbc6EqhLuMDvwH3SBGZR> val3 = new List<zbc6EqhLuMDvwH3SBGZR>();
			_003C_003Ec__DisplayClass39_1 _003C_003Ec__DisplayClass39_2 = new _003C_003Ec__DisplayClass39_1();
			_003C_003Ec__DisplayClass39_2.cHuhCbADjMM = _003C_003Ec__DisplayClass39_;
			_003C_003Ec__DisplayClass39_2.KKRhCDLRkyt = 0;
			while (_003C_003Ec__DisplayClass39_2.KKRhCDLRkyt < _003C_003Ec__DisplayClass39_2.cHuhCbADjMM.sections.Count && _003C_003Ec__DisplayClass39_2.KKRhCDLRkyt < val2.Count)
			{
				_003C_003Ec__DisplayClass39_2 _003C_003Ec__DisplayClass39_3 = new _003C_003Ec__DisplayClass39_2();
				_003C_003Ec__DisplayClass39_3.WyWhCBjHtiG = _003C_003Ec__DisplayClass39_2.cHuhCbADjMM.sections[_003C_003Ec__DisplayClass39_2.KKRhCDLRkyt];
				gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID = Enumerable.FirstOrDefault<gONf6uhLrvF7hvOvC7ID>((System.Collections.Generic.IEnumerable<gONf6uhLrvF7hvOvC7ID>)val2, (Func<gONf6uhLrvF7hvOvC7ID, bool>)_003C_003Ec__DisplayClass39_3.FXchCvYhnMO) ?? ((_003C_003Ec__DisplayClass39_2.KKRhCDLRkyt >= val2.Count) ? null : val2[_003C_003Ec__DisplayClass39_2.KKRhCDLRkyt]);
				if (_003C_003Ec__DisplayClass39_3.WyWhCBjHtiG != null && gONf6uhLrvF7hvOvC7ID != null)
				{
					gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID2 = ((_003C_003Ec__DisplayClass39_2.KKRhCDLRkyt <= 0) ? null : (Enumerable.FirstOrDefault<gONf6uhLrvF7hvOvC7ID>((System.Collections.Generic.IEnumerable<gONf6uhLrvF7hvOvC7ID>)val2, (Func<gONf6uhLrvF7hvOvC7ID, bool>)_003C_003Ec__DisplayClass39_2.P1UhCJ3dO9g) ?? ((_003C_003Ec__DisplayClass39_2.KKRhCDLRkyt - 1 >= val2.Count) ? null : val2[_003C_003Ec__DisplayClass39_2.KKRhCDLRkyt - 1])));
					bool bool_ = _003C_003Ec__DisplayClass39_2.KKRhCDLRkyt > 0 && _003C_003Ec__DisplayClass39_3.WyWhCBjHtiG.BotLandingLengthMm > 50.0 && _003C_003Ec__DisplayClass39_2.cHuhCbADjMM.sections[_003C_003Ec__DisplayClass39_2.KKRhCDLRkyt - 1].TopLandingLengthMm > 50.0 && gONf6uhLrvF7hvOvC7ID2 != null && Math.Abs(gONf6uhLrvF7hvOvC7ID.DirU.DotProduct(gONf6uhLrvF7hvOvC7ID2.DirU)) < 0.5;
					StairFlightStations k0NW8IcgGbVmW6wqfvdC_ = StairRebarLayoutBuilder.gAncaHi6UZZ(_003C_003Ec__DisplayClass39_3.WyWhCBjHtiG);
					double num2 = Math.Max(160.0, gONf6uhLrvF7hvOvC7ID.WidthMm - 2.0 * num);
					double num3 = 0.5 * num2;
					if (_003C_003Ec__DisplayClass39_3.WyWhCBjHtiG.LongitudinalBars != null)
					{
						var enumerator = _003C_003Ec__DisplayClass39_3.WyWhCBjHtiG.LongitudinalBars.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								StairPlanRebarOverride current = enumerator.Current;
								if (current?.Points == null || current.Points.Count < 2 || string.Equals(current.Role, "BOT_BEAM_STIRRUP", (StringComparison)5) || string.Equals(current.Role, "TOP_BEAM_STIRRUP", (StringComparison)5))
								{
									continue;
								}
								StairPlanRebarOverride hFwTolcpKwU6BPGhtu = mFEcg3TZO5X(_003C_003Ec__DisplayClass39_3.WyWhCBjHtiG, current, k0NW8IcgGbVmW6wqfvdC_, num, bool_);
								if (hFwTolcpKwU6BPGhtu?.Points == null || hFwTolcpKwU6BPGhtu.Points.Count < 2)
								{
									continue;
								}
								double num4 = Math.Max(60.0, (hFwTolcpKwU6BPGhtu.SpacingMm <= 10.0) ? 150.0 : hFwTolcpKwU6BPGhtu.SpacingMm);
								int num5 = ((hFwTolcpKwU6BPGhtu.OverrideCount <= 0) ? Math.Max(2, (int)Math.Floor(num2 / num4) + 1) : Math.Max(2, hFwTolcpKwU6BPGhtu.OverrideCount));
								double num6 = ((num5 <= 1) ? 0.0 : (num2 / (double)(num5 - 1)));
								string text = (hFwTolcpKwU6BPGhtu.Role ?? string.Empty).ToUpperInvariant();
								bool flag = text.IndexOf("STIRRUP", (StringComparison)5) >= 0 || text.IndexOf("ZICZAC", (StringComparison)5) >= 0;
								bool isTopLayer = text.IndexOf("TOP", (StringComparison)5) >= 0;
								for (int i = 0; i < num5; i++)
								{
									double double_ = ((num5 <= 1) ? 0.0 : (0.0 - num3 + (double)i * num6));
									List<XYZ> val4 = new List<XYZ>(hFwTolcpKwU6BPGhtu.Points.Count);
									for (int j = 0; j < hFwTolcpKwU6BPGhtu.Points.Count; j++)
									{
										StairPlanPoint stairPlanPoint = hFwTolcpKwU6BPGhtu.Points[j];
										val4.Add(qFucqpnuR2Y(gONf6uhLrvF7hvOvC7ID, stairPlanPoint.X, double_, stairPlanPoint.Y));
									}
									val.Add(new ocZZCshL4A5m0RsgjkAs
									{
										PointsMm = val4,
										DiameterMm = Math.Max(6.0, (double)hFwTolcpKwU6BPGhtu.DiameterMm),
										Mark = hFwTolcpKwU6BPGhtu.Mark,
										SectionIndex = _003C_003Ec__DisplayClass39_2.KKRhCDLRkyt + 1,
										Role = (hFwTolcpKwU6BPGhtu.Role ?? string.Empty),
										IsTopLayer = isTopLayer,
										IsDistribution = false,
										IsBeamRebar = false,
										IsStirrup = flag
									});
									int_0++;
								}
								if (!flag)
								{
									R1WcgPPnsey(val3, gONf6uhLrvF7hvOvC7ID, transform_, (System.Collections.Generic.IReadOnlyList<StairPlanPoint>)hFwTolcpKwU6BPGhtu.Points, num3);
								}
							}
						}
						finally
						{
							((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
						}
					}
				}
				_003C_003Ec__DisplayClass39_2.KKRhCDLRkyt++;
			}
			_003C_003Ec__DisplayClass39_3 _003C_003Ec__DisplayClass39_4 = new _003C_003Ec__DisplayClass39_3();
			_003C_003Ec__DisplayClass39_4.gIOhCQke8mH = _003C_003Ec__DisplayClass39_;
			_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 = 0;
			while (_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 < _003C_003Ec__DisplayClass39_4.gIOhCQke8mH.sections.Count && _003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 < val2.Count)
			{
				_003C_003Ec__DisplayClass39_4 _003C_003Ec__DisplayClass39_5 = new _003C_003Ec__DisplayClass39_4();
				_003C_003Ec__DisplayClass39_5.wMnhCrBeFQH = _003C_003Ec__DisplayClass39_4.gIOhCQke8mH.sections[_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0];
				gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID3 = Enumerable.FirstOrDefault<gONf6uhLrvF7hvOvC7ID>((System.Collections.Generic.IEnumerable<gONf6uhLrvF7hvOvC7ID>)val2, (Func<gONf6uhLrvF7hvOvC7ID, bool>)_003C_003Ec__DisplayClass39_5.R80hC6JmJt7) ?? ((_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 >= val2.Count) ? null : val2[_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0]);
				if (_003C_003Ec__DisplayClass39_5.wMnhCrBeFQH != null && gONf6uhLrvF7hvOvC7ID3 != null && _003C_003Ec__DisplayClass39_5.wMnhCrBeFQH.DistributionGroups != null)
				{
					gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID4 = ((_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 <= 0) ? null : (Enumerable.FirstOrDefault<gONf6uhLrvF7hvOvC7ID>((System.Collections.Generic.IEnumerable<gONf6uhLrvF7hvOvC7ID>)val2, (Func<gONf6uhLrvF7hvOvC7ID, bool>)_003C_003Ec__DisplayClass39_4.Kf6hCG5R5I4) ?? ((_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 - 1 >= val2.Count) ? null : val2[_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 - 1])));
					gONf6uhLrvF7hvOvC7ID gONf6uhLrvF7hvOvC7ID5 = ((_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 + 1 >= _003C_003Ec__DisplayClass39_4.gIOhCQke8mH.sections.Count) ? null : (Enumerable.FirstOrDefault<gONf6uhLrvF7hvOvC7ID>((System.Collections.Generic.IEnumerable<gONf6uhLrvF7hvOvC7ID>)val2, (Func<gONf6uhLrvF7hvOvC7ID, bool>)_003C_003Ec__DisplayClass39_4.P3ShChbCAMb) ?? ((_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 + 1 >= val2.Count) ? null : val2[_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 + 1])));
					bool bool_2 = _003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 > 0 && _003C_003Ec__DisplayClass39_5.wMnhCrBeFQH.BotLandingLengthMm > 50.0 && _003C_003Ec__DisplayClass39_4.gIOhCQke8mH.sections[_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 - 1].TopLandingLengthMm > 50.0 && gONf6uhLrvF7hvOvC7ID4 != null && Math.Abs(gONf6uhLrvF7hvOvC7ID3.DirU.DotProduct(gONf6uhLrvF7hvOvC7ID4.DirU)) < 0.5;
					bool bool_3 = _003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 + 1 < _003C_003Ec__DisplayClass39_4.gIOhCQke8mH.sections.Count && _003C_003Ec__DisplayClass39_5.wMnhCrBeFQH.TopLandingLengthMm > 50.0 && _003C_003Ec__DisplayClass39_4.gIOhCQke8mH.sections[_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 + 1].BotLandingLengthMm > 50.0 && gONf6uhLrvF7hvOvC7ID5 != null && Math.Abs(gONf6uhLrvF7hvOvC7ID3.DirU.DotProduct(gONf6uhLrvF7hvOvC7ID5.DirU)) < 0.5;
					StairFlightStations stairFlightStations_2 = StairRebarLayoutBuilder.gAncaHi6UZZ(_003C_003Ec__DisplayClass39_5.wMnhCrBeFQH);
					double num7 = Math.Max(160.0, gONf6uhLrvF7hvOvC7ID3.WidthMm - 2.0 * num);
					var enumerator2 = _003C_003Ec__DisplayClass39_5.wMnhCrBeFQH.DistributionGroups.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							StairSectionRebarOverride current2 = enumerator2.Current;
							if (current2?.DotCenters == null || current2.DotCenters.Count == 0)
							{
								continue;
							}
							string text2 = current2.ZoneRole ?? string.Empty;
							if (string.Equals(text2, "BOT_BEAM_DOTS", (StringComparison)5) || string.Equals(text2, "TOP_BEAM_DOTS", (StringComparison)5))
							{
								continue;
							}
							System.Collections.Generic.IReadOnlyList<StairPlanPoint> readOnlyList = MlxcgZ7AksT(current2, stairFlightStations_2, bool_2, bool_3);
							if (readOnlyList == null || ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)readOnlyList).Count == 0)
							{
								continue;
							}
							double num8 = ((current2.BarLengthMm <= 100.0) ? num7 : current2.BarLengthMm);
							double num9 = 0.5 * Math.Min(num8, gONf6uhLrvF7hvOvC7ID3.WidthMm - 2.0 * num);
							bool isTopLayer2 = text2.IndexOf("TOP", (StringComparison)5) >= 0;
							var enumerator3 = TVLcgnkTRQo(readOnlyList).GetEnumerator();
							try
							{
								while (enumerator3.MoveNext())
								{
									List<StairPlanPoint> current3 = enumerator3.Current;
									if (current3 == null || current3.Count == 0)
									{
										continue;
									}
									zbc6EqhLuMDvwH3SBGZR zbc6EqhLuMDvwH3SBGZR = KwNcgR2D2EK(gONf6uhLrvF7hvOvC7ID3, transform_, (System.Collections.Generic.IReadOnlyList<StairPlanPoint>)current3, num9);
									if (!OvUcgDWjgDq((System.Collections.Generic.IReadOnlyList<zbc6EqhLuMDvwH3SBGZR>)val3, zbc6EqhLuMDvwH3SBGZR))
									{
										if (zbc6EqhLuMDvwH3SBGZR != null)
										{
											val3.Add(zbc6EqhLuMDvwH3SBGZR);
										}
										for (int k = 0; k < current3.Count; k++)
										{
											StairPlanPoint stairPlanPoint2 = current3[k];
											XYZ xYZ = qFucqpnuR2Y(gONf6uhLrvF7hvOvC7ID3, stairPlanPoint2.X, 0.0 - num9, stairPlanPoint2.Y);
											XYZ xYZ2 = qFucqpnuR2Y(gONf6uhLrvF7hvOvC7ID3, stairPlanPoint2.X, num9, stairPlanPoint2.Y);
											ocZZCshL4A5m0RsgjkAs ocZZCshL4A5m0RsgjkAs = new ocZZCshL4A5m0RsgjkAs();
											List<XYZ> obj = new List<XYZ>();
											obj.Add(xYZ);
											obj.Add(xYZ2);
											ocZZCshL4A5m0RsgjkAs.PointsMm = obj;
											ocZZCshL4A5m0RsgjkAs.DiameterMm = Math.Max(6.0, (double)current2.DiameterMm);
											ocZZCshL4A5m0RsgjkAs.Mark = current2.Mark;
											ocZZCshL4A5m0RsgjkAs.SectionIndex = _003C_003Ec__DisplayClass39_4.IYYhCwq5kD0 + 1;
											ocZZCshL4A5m0RsgjkAs.Role = text2;
											ocZZCshL4A5m0RsgjkAs.IsTopLayer = isTopLayer2;
											ocZZCshL4A5m0RsgjkAs.IsDistribution = true;
											ocZZCshL4A5m0RsgjkAs.IsBeamRebar = false;
											ocZZCshL4A5m0RsgjkAs.IsStirrup = false;
											val.Add(ocZZCshL4A5m0RsgjkAs);
											int_1++;
										}
									}
								}
							}
							finally
							{
								((System.IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
							}
						}
					}
					finally
					{
						((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
					}
				}
				_003C_003Ec__DisplayClass39_4.IYYhCwq5kD0++;
			}
			if (stairLayout_0.LandingBeams != null && stairLayout_0.LandingBeams.Count > 0)
			{
				JXWcgTncQpt(stair2DRebarConfig.BeamTopSpec, 2, 16, out var int_3, out var int_4);
				JXWcgTncQpt(stair2DRebarConfig.BeamBotSpec, 2, 16, out var int_5, out var int_6);
				jHwcgvldXqa(stair2DRebarConfig.BeamStirrupSpec, 8, 150.0, out var int_7, out var double_2);
				JXWcgTncQpt(stair2DRebarConfig.DcnTopAddSpec, 2, int_4, out var int_8, out var int_9);
				JXWcgTncQpt(stair2DRebarConfig.DcnBotAddSpec, 2, int_6, out var int_10, out var int_11);
				double num10 = Math.Max(20.0, stair2DRebarConfig.CoverMm);
				var enumerator4 = stairLayout_0.LandingBeams.GetEnumerator();
				try
				{
					while (enumerator4.MoveNext())
					{
						StairLandingBeam current4 = enumerator4.Current;
						_003C_003Ec__DisplayClass39_5 _003C_003Ec__DisplayClass39_6 = new _003C_003Ec__DisplayClass39_5();
						if (current4 == null || !current4.IsValid)
						{
							continue;
						}
						System.Collections.Generic.IReadOnlyList<StairPlanPoint> readOnlyList2 = (System.Collections.Generic.IReadOnlyList<StairPlanPoint>)current4.BuildTopPolyline();
						if (readOnlyList2 == null || ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)readOnlyList2).Count < 2)
						{
							continue;
						}
						double num11 = Math.Max(150.0, current4.WidthMm);
						double num12 = Math.Max(200.0, current4.HeightMm);
						double num13 = Math.Max(60.0, num11 - 2.0 * num10);
						_003C_003Ec__DisplayClass39_6.d3EhC0SNJvg = new XYZ(current4.Start.X, current4.Start.Y, 0.0);
						_003C_003Ec__DisplayClass39_6.h3nhC2IaX0j = JaMcgck6KcT(new XYZ(current4.End.X - current4.Start.X, current4.End.Y - current4.Start.Y, 0.0), XYZ.BasisX);
						_003C_003Ec__DisplayClass39_6.lwnhCfdVtK0 = JaMcgck6KcT(new XYZ(current4.OutwardX, current4.OutwardY, 0.0), XYZ.BasisY);
						PolylineBeamModel polylineBeamModel = new PolylineBeamModel
						{
							BeamName = ((!string.IsNullOrWhiteSpace(stair2DRebarConfig.BeamName)) ? stair2DRebarConfig.BeamName.Trim() : "DCN"),
							BeamCount = 1,
							StartElevationMm = readOnlyList2[0].Y,
							CoverMm = num10,
							AnchorageFactorD = Math.Max(25.0, (stair2DRebarConfig.AnchorageFactor <= 0.0) ? 35.0 : stair2DRebarConfig.AnchorageFactor),
							EndHookFactorD = 10.0,
							TopMainCount = Math.Max(1, int_3),
							TopMainDiameter = int_4,
							BotMainCount = Math.Max(1, int_5),
							BotMainDiameter = int_6,
							EnableTopAddRebar = stair2DRebarConfig.EnableDcnTopAddRebar,
							DefaultTopAddCount = Math.Max(2, int_8),
							DefaultTopAddDiameter = int_9,
							DefaultTopAddReachRatio = 0.25,
							EnableBotAddRebar = stair2DRebarConfig.EnableDcnBotAddRebar,
							DefaultBotAddCount = Math.Max(2, int_10),
							DefaultBotAddDiameter = int_11,
							DefaultBotAddTrimRatio = 0.15,
							EnableSideRebar = false
						};
						for (int l = 0; l + 1 < ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)readOnlyList2).Count; l++)
						{
							double num14 = readOnlyList2[l + 1].X - readOnlyList2[l].X;
							double num15 = readOnlyList2[l + 1].Y - readOnlyList2[l].Y;
							if (Math.Abs(num14) >= 5.0 || !(Math.Abs(num15) < 5.0))
							{
								double num16 = ((Math.Abs(num14) >= 5.0) ? Math.Max(50.0, Math.Abs(num14)) : 0.0);
								bool flag3;
								bool flag2 = !(flag3 = !(num16 >= 25.0) && Math.Abs(num15) >= 25.0) && (!(Math.Abs(num15) <= 1.0) || (l > 0 && l + 2 < ((System.Collections.Generic.IReadOnlyCollection<StairPlanPoint>)readOnlyList2).Count));
								((Collection<PolylineBeamSegment>)(object)polylineBeamModel.Segments).Add(new PolylineBeamSegment
								{
									Index = ((Collection<PolylineBeamSegment>)(object)polylineBeamModel.Segments).Count + 1,
									HorizontalLengthMm = num16,
									ElevationDeltaMm = num15,
									WidthMm = num11,
									HeightMm = num12,
									StirrupDiameter = int_7,
									StirrupLegs = 2,
									StirrupMode = PolylineBeamStirrupMode.Uniform,
									SpacingSupportMm = double_2,
									SpacingMidMm = double_2,
									BotAddCount = ((!flag3 && stair2DRebarConfig.EnableDcnBotAddRebar && flag2) ? Math.Max(2, int_10) : 0),
									BotAddDiameter = int_11,
									BotAddTrimRatio = 0.15
								});
							}
						}
						if (((Collection<PolylineBeamSegment>)(object)polylineBeamModel.Segments).Count == 0)
						{
							continue;
						}
						int count = ((Collection<PolylineBeamSegment>)(object)polylineBeamModel.Segments).Count;
						for (int m = 0; m <= count; m++)
						{
							bool flag4 = m == 0 || m == count;
							((Collection<PolylineBeamNode>)(object)polylineBeamModel.Nodes).Add(new PolylineBeamNode
							{
								NodeIndex = m,
								NodeName = $"N{m}",
								SupportKind = PolylineBeamSupportKind.FreeKnee,
								SupportWidthMm = 0.0,
								SupportHeightBelowMm = num12,
								SupportHeightAboveMm = num12,
								TopNodeRule = KinkNodeRule.AutoTcvn,
								BottomNodeRule = KinkNodeRule.AutoTcvn,
								TopAddCount = ((flag4 && stair2DRebarConfig.EnableDcnTopAddRebar) ? Math.Max(2, int_8) : 0),
								TopAddDiameter = int_9,
								TopAddReachRatio = 0.25
							});
						}
						PolylineBeamContour polylineBeamContour = PolylineBeamGeometryBuilder.YHIePPVXiLl(polylineBeamModel);
						System.Collections.Generic.IEnumerator<PolylineBeamBarPath> enumerator5 = Enumerable.Where<PolylineBeamBarPath>((System.Collections.Generic.IEnumerable<PolylineBeamBarPath>)polylineBeamContour.PulloutBars, _003C_003Ec._003C_003E9__39_6 ?? (_003C_003Ec._003C_003E9__39_6 = _003C_003Ec._003C_003E9._003CBuildPreview3DRebarItems_003Eb__39_6)).GetEnumerator();
						try
						{
							while (((System.Collections.IEnumerator)enumerator5).MoveNext())
							{
								PolylineBeamBarPath current5 = enumerator5.Current;
								if (current5.Points2D != null && current5.Points2D.Count >= 2)
								{
									int num17 = Math.Max(1, current5.CountPerBeam);
									double num18 = ((num17 <= 1) ? 0.0 : (num13 / (double)(num17 - 1)));
									bool isTopLayer3 = (current5.LayerGroup ?? string.Empty).IndexOf("TOP", (StringComparison)5) >= 0;
									for (int n = 0; n < num17; n++)
									{
										_003C_003Ec__DisplayClass39_6 _003C_003Ec__DisplayClass39_7 = new _003C_003Ec__DisplayClass39_6();
										_003C_003Ec__DisplayClass39_7.wqthCSPQQp4 = _003C_003Ec__DisplayClass39_6;
										_003C_003Ec__DisplayClass39_7.awYhCyROUc2 = ((num17 <= 1) ? (0.5 * num11) : (num10 + (double)n * num18));
										List<XYZ> pointsMm = Enumerable.ToList<XYZ>(Enumerable.Select<DamGayKhuc2DVec2, XYZ>((System.Collections.Generic.IEnumerable<DamGayKhuc2DVec2>)current5.Points2D, (Func<DamGayKhuc2DVec2, XYZ>)_003C_003Ec__DisplayClass39_7.ImKhCIAbFeZ));
										val.Add(new ocZZCshL4A5m0RsgjkAs
										{
											PointsMm = pointsMm,
											DiameterMm = Math.Max(6.0, (double)current5.DiameterMm),
											Mark = 90 + current5.BarMark,
											SectionIndex = 0,
											Role = "DCN_" + (current5.LayerGroup ?? "MAIN"),
											IsTopLayer = isTopLayer3,
											IsDistribution = false,
											IsBeamRebar = true,
											IsStirrup = false
										});
										int_2++;
									}
								}
							}
						}
						finally
						{
							((System.IDisposable)enumerator5)?.Dispose();
						}
						for (int num19 = 0; num19 < ((Collection<PolylineBeamSegment>)(object)polylineBeamModel.Segments).Count; num19++)
						{
							PolylineBeamSegment PolylineBeamSegment = ((Collection<PolylineBeamSegment>)(object)polylineBeamModel.Segments)[num19];
							if (!(PolylineBeamSegment.HorizontalLengthMm >= 50.0))
							{
								continue;
							}
							PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q = polylineBeamContour.SegmentStirrups[num19];
							if (yjKXnyeDDjuqmu4HZ1Q.TotalStirrupCount <= 0)
							{
								continue;
							}
							DamGayKhuc2DVec2 DamGayKhuc2DVec2 = polylineBeamContour.SpineNodes[num19];
							DamGayKhuc2DVec2 damGayKhuc2DVec22 = polylineBeamContour.SegmentDirVectors[num19];
							double x = damGayKhuc2DVec22.X;
							double y = damGayKhuc2DVec22.Y;
							double leftClearStartMm = yjKXnyeDDjuqmu4HZ1Q.LeftClearStartMm;
							double rightClearEndMm = yjKXnyeDDjuqmu4HZ1Q.RightClearEndMm;
							if (!(rightClearEndMm <= leftClearStartMm + 25.0))
							{
								double num20 = Math.Max(80.0, PolylineBeamSegment.HeightMm - 2.0 * num10);
								XYZ xYZ3 = JaMcgck6KcT(_003C_003Ec__DisplayClass39_6.h3nhC2IaX0j * x + XYZ.BasisZ * y, _003C_003Ec__DisplayClass39_6.h3nhC2IaX0j);
								XYZ xYZ4 = JaMcgck6KcT(-_003C_003Ec__DisplayClass39_6.h3nhC2IaX0j * y + XYZ.BasisZ * x, XYZ.BasisZ);
								XYZ xYZ5 = _003C_003Ec__DisplayClass39_6.d3EhC0SNJvg + _003C_003Ec__DisplayClass39_6.h3nhC2IaX0j * DamGayKhuc2DVec2.X + XYZ.BasisZ * DamGayKhuc2DVec2.Y;
								int num21 = Math.Max(2, (int)Math.Floor((rightClearEndMm - leftClearStartMm) / Math.Max(50.0, double_2)) + 1);
								double num22 = ((num21 <= 1) ? 0.0 : ((rightClearEndMm - leftClearStartMm) / (double)(num21 - 1)));
								for (int num23 = 0; num23 < num21; num23++)
								{
									double num24 = leftClearStartMm + (double)num23 * num22;
									XYZ xYZ6 = xYZ5 + xYZ3 * num24 - xYZ4 * num10;
									XYZ xYZ7 = xYZ6 - xYZ4 * num20;
									List<XYZ> obj2 = new List<XYZ>();
									obj2.Add(xYZ7 + _003C_003Ec__DisplayClass39_6.lwnhCfdVtK0 * num10);
									obj2.Add(xYZ7 + _003C_003Ec__DisplayClass39_6.lwnhCfdVtK0 * (num11 - num10));
									obj2.Add(xYZ6 + _003C_003Ec__DisplayClass39_6.lwnhCfdVtK0 * (num11 - num10));
									obj2.Add(xYZ6 + _003C_003Ec__DisplayClass39_6.lwnhCfdVtK0 * num10);
									obj2.Add(xYZ7 + _003C_003Ec__DisplayClass39_6.lwnhCfdVtK0 * num10);
									List<XYZ> pointsMm2 = obj2;
									val.Add(new ocZZCshL4A5m0RsgjkAs
									{
										PointsMm = pointsMm2,
										DiameterMm = Math.Max(6.0, (double)int_7),
										Mark = 92,
										SectionIndex = 0,
										Role = "DCN_STIR",
										IsTopLayer = false,
										IsDistribution = false,
										IsBeamRebar = true,
										IsStirrup = true
									});
									int_2++;
								}
							}
						}
					}
				}
				finally
				{
					((System.IDisposable)enumerator4/*cast due to .constrained prefix*/).Dispose();
				}
			}
			return val;
		}
		return val;
	}

	internal static bool xl7FALrHObdvFCoEIHET()
	{
		return l1etb4rH7UQv1reUAP1F == null;
	}
}

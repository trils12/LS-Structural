using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.Services;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairSolidModelBuilder
{
	private sealed class BjAW7eJcRqw9KcacCPfL
	{
		public StairPart Part;

		public V3 Normal;

		public double DG2JcDn7RK9;

		public double uRUJcb7q1C9;

		public double DrrJcvyFfox;

		public double jEEJcBp0fNt = -1000000000.0;

		public double h0MJcGj6j0B = 1000000000.0;

		public double Top;

		public double Bottom;

		public double HdmJchf3lg2 = 1000000000.0;

		public double KMGJcwsO79s = -1000000000.0;

		public bool d3RJcQkwmdD;

		public double F3dJc6Uf20n;

		public double Q87JcreZfvX;

		public double f97JcXnY3sb;

		public double YQiJc0STAhK;

		public bool HOGJc2YJ9yh;

		public string Label = string.Empty;

		internal static object s67UEY24v8hCRvIRLRYA;

		public double Coord(V3 p)
		{
			return V3.Dot(p, Normal);
		}

		public V3 hgiJcJLROBA(V3 v3_0, double double_10)
		{
			return v3_0 + Normal * (double_10 - Coord(v3_0));
		}

		internal static bool peUdVO24B2eZoO2FE8oF()
		{
			return s67UEY24v8hCRvIRLRYA == null;
		}
	}

	private sealed class PaeaPAJcfjHZrob1DHVZ
	{
		public StairPart Part;

		public MemberAxisFrame Frame;

		public bool OB0JcIC67oS;

		public SteelStairSolidBuilder.BentShape Shape;

		public double MFcJcyQb1Uc;

		public double H;

		public double B;

		public double T;

		public double Tf;

		public double Top;

		public SteelStairProfileReference Profile;

		internal static object k8SPhJ24hfivOLrQurxr;

		public V3 End(bool atStart)
		{
			if (atStart)
			{
				return Frame.gpue4YhomAV;
			}
			return Frame.gpue4YhomAV + Frame.Axis * Frame.Length;
		}

		internal static bool zaFt3b24wKNqSR7Rm0Ol()
		{
			return k8SPhJ24hfivOLrQurxr == null;
		}
	}

	private sealed class DumgtoJcSF30v0K780H1
	{
		public StairFlightGeometry z8iJcWrC9FP;

		public double Y;

		public double KlfJc8XGN1O;

		public double fkiJc5wM7LX;

		public double B7UJcueJbv2;

		public double aisJc1dspjl;

		public double K;

		public double cC6Jc7CXrOm;

		public double ckPJcOvviYb;

		public double RV3JcqCSpRc;

		public double QiGJcgLHNGC;

		public double asyJcaZX70x;

		public Func<double, double> NJUJcK8GdWG;

		public Func<double, double> DVnJcEM7aQ6;

		public StairPart Part;

		public V3 Axis;

		public double UL4Jc4hB5BD;

		public int ASwJcoNxtXk;

		public double JOhJckNvYj2;

		public double nR8JcAOgTHo;

		public V3? rXOJcFlxOZO;

		public V3? FeHJcYP1Xbf;

		internal static object TPsXJ4246dwviBgQUYtF;

		internal static bool lKEe9y24rFHI4GYsfy2Y()
		{
			return TPsXJ4246dwviBgQUYtF == null;
		}
	}

	private sealed class OHJg8EJcdggDXUH4bPvx
	{
		public StairLandingGeometry Landing;

		public double jueJcpFC5sb;

		public double S;

		public double NedJctTE9RH;

		public double T9PJczlFeIm;

		public readonly BjAW7eJcRqw9KcacCPfL[] e4sJTVQOfgx = new BjAW7eJcRqw9KcacCPfL[4];

		public readonly PaeaPAJcfjHZrob1DHVZ[] Members = new PaeaPAJcfjHZrob1DHVZ[4];

		public readonly bool[] G7dJTnbupb7 = new bool[4];

		public readonly object bZJJTsCY4hi = new double?[4];

		public bool p8PJTHS6OUx;

		internal static object iCADxq240vcOcNDEqC5C;

		internal static bool YrR1u3242Lp9SU1tTePw()
		{
			return iCADxq240vcOcNDEqC5C == null;
		}
	}

	private sealed class w7ZijdJTUnIQfww9wZAH
	{
		public StairPart Part;

		public V3 A;

		public V3 B;

		public V3 P2MJTLQOEG7;

		public double Length;

		public bool iCmJTChb1T5;

		public PlaneFrame Plane;

		public double sKKJTiG1sCN;

		private static object IXut2M24IsNK2Efc1xpd;

		internal static bool KTHb1W24yDOappOk8sOr()
		{
			return IXut2M24IsNK2Efc1xpd == null;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<StairLandingGeometry, bool> _003C_003E9__17_0;

		public static Func<StairLandingGeometry, bool> _003C_003E9__17_1;

		public static Func<StairLandingGeometry, bool> _003C_003E9__17_2;

		public static Func<StairLandingGeometry, bool> _003C_003E9__17_3;

		public static Func<PartSolid, bool> _003C_003E9__21_0;

		public static Func<V2, double> _003C_003E9__23_0;

		public static Func<V2, double> _003C_003E9__23_1;

		public static Func<V2, double> _003C_003E9__23_2;

		public static Func<V2, double> _003C_003E9__23_3;

		public static Func<StairPart, bool> _003C_003E9__25_0;

		public static Func<StairLandingGeometry, bool> _003C_003E9__33_0;

		public static Func<ProfilePointMm, V2> _003C_003E9__34_1;

		public static Func<List<ProfilePointMm>, double> _003C_003E9__34_0;

		public static Func<StairPart, bool> _003C_003E9__35_0;

		public static Func<StairMemberLine, bool> _003C_003E9__36_1;

		public static Func<StairMemberLine, bool> _003C_003E9__37_0;

		public static Func<ProfilePointMm, V2> _003C_003E9__39_1;

		public static Func<List<ProfilePointMm>, double> _003C_003E9__39_0;

		public static Func<ProfilePointMm, double> _003C_003E9__39_2;

		public static Func<ProfilePointMm, double> _003C_003E9__39_3;

		public static Func<PartSolid, bool> _003C_003E9__70_1;

		public static Func<PartSolid, bool> _003C_003E9__99_3;

		public static Func<PartSolid, bool> _003C_003E9__99_5;

		public static Func<SteelStairProfileReference, bool> _003C_003E9__103_2;

		public static Func<SteelStairProfileReference, double> _003C_003E9__103_3;

		public static Func<StairPlateGeometry, int> _003C_003E9__107_1;

		public static Func<StairLandingGeometry, bool> _003C_003E9__114_0;

		public static Func<StairLandingGeometry, double> _003C_003E9__114_1;

		public static Func<StairLandingGeometry, bool> _003C_003E9__114_2;

		public static Func<StairLandingGeometry, bool> _003C_003E9__118_0;

		public static Func<StairLandingGeometry, double> _003C_003E9__118_1;

		public static Func<KeyValuePair<ValueTuple<int, int>, List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>>, int> _003C_003E9__118_3;

		public static Func<KeyValuePair<ValueTuple<int, int>, List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>>, int> _003C_003E9__118_4;

		public static Func<StairPart, bool> _003C_003E9__135_0;

		public static Func<StairFlightGeometry, int> _003C_003E9__136_0;

		public static Func<StairFlightGeometry, double> _003C_003E9__136_1;

		public static Func<StairFlightGeometry, double> _003C_003E9__136_2;

		public static Func<ValueTuple<StairFlightGeometry, double>, double> _003C_003E9__136_3;

		public static Func<ValueTuple<StairFlightGeometry, double>, double> _003C_003E9__136_4;

		internal static _003C_003Ec PvRHXI24W70B7aHVkEI9;

		static _003C_003Ec()
		{
			_003C_003E9 = new _003C_003Ec();
		}

		internal bool _003CRun_003Eb__17_0(StairLandingGeometry item)
		{
			return !item.IsGround;
		}

		internal bool _003CRun_003Eb__17_1(StairLandingGeometry item)
		{
			return !item.IsGround;
		}

		internal bool _003CRun_003Eb__17_2(StairLandingGeometry item)
		{
			return !item.IsGround;
		}

		internal bool _003CRun_003Eb__17_3(StairLandingGeometry item)
		{
			if (!item.IsGround)
			{
				return item.IsFloorLevel;
			}
			return false;
		}

		internal bool _003CAddMember_003Eb__21_0(PartSolid s)
		{
			if (s == null)
			{
				return false;
			}
			return s.Faces.Count > 0;
		}

		internal double _003CAddPolygonPlate_003Eb__23_0(V2 p)
		{
			return p.X;
		}

		internal double _003CAddPolygonPlate_003Eb__23_1(V2 p)
		{
			return p.X;
		}

		internal double _003CAddPolygonPlate_003Eb__23_2(V2 p)
		{
			return p.Y;
		}

		internal double _003CAddPolygonPlate_003Eb__23_3(V2 p)
		{
			return p.Y;
		}

		internal bool _003CAddJoint_003Eb__25_0(StairPart p)
		{
			return p != null;
		}

		internal bool _003CBuildColumns_003Eb__33_0(StairLandingGeometry item)
		{
			return !item.IsGround;
		}

		internal double _003CBuildTreadProfile_003Eb__34_0(List<ProfilePointMm> loop)
		{
			return Math.Abs(Polygon2DUtils.n5STJxCdkEP((System.Collections.Generic.IList<V2>)Enumerable.ToList<V2>(Enumerable.Select<ProfilePointMm, V2>((System.Collections.Generic.IEnumerable<ProfilePointMm>)loop, _003C_003E9__34_1 ?? (_003C_003E9__34_1 = _003C_003E9._003CBuildTreadProfile_003Eb__34_1)))));
		}

		internal V2 _003CBuildTreadProfile_003Eb__34_1(ProfilePointMm p)
		{
			return new V2(p.Xmm, p.Ymm);
		}

		internal bool _003CBuildLandingPlate_003Eb__35_0(StairPart p)
		{
			return p.Role == StairPartRole.StringerBasePlate;
		}

		internal bool _003CBuildRailing_003Eb__36_1(StairMemberLine m)
		{
			return m.Role == SteelStairMemberRole.RailingPost;
		}

		internal bool _003CHandrailChains_003Eb__37_0(StairMemberLine m)
		{
			return m.Role == SteelStairMemberRole.Handrail;
		}

		internal double _003CRailingOutline_003Eb__39_0(List<ProfilePointMm> loop)
		{
			return Math.Abs(Polygon2DUtils.n5STJxCdkEP((System.Collections.Generic.IList<V2>)Enumerable.ToList<V2>(Enumerable.Select<ProfilePointMm, V2>((System.Collections.Generic.IEnumerable<ProfilePointMm>)loop, _003C_003E9__39_1 ?? (_003C_003E9__39_1 = _003C_003E9._003CRailingOutline_003Eb__39_1)))));
		}

		internal V2 _003CRailingOutline_003Eb__39_1(ProfilePointMm p)
		{
			return new V2(p.Xmm, p.Ymm);
		}

		internal double _003CRailingOutline_003Eb__39_2(ProfilePointMm p)
		{
			return p.Xmm;
		}

		internal double _003CRailingOutline_003Eb__39_3(ProfilePointMm p)
		{
			return p.Ymm;
		}

		internal bool _003CCutAll_003Eb__70_1(PartSolid p)
		{
			if (p != null)
			{
				return p.Faces.Count > 0;
			}
			return false;
		}

		internal bool _003CKinkEnd_003Eb__99_3(PartSolid x)
		{
			if (x != null)
			{
				return x.Faces.Count > 0;
			}
			return false;
		}

		internal bool _003CKinkEnd_003Eb__99_5(PartSolid x)
		{
			if (x == null)
			{
				return false;
			}
			return x.Faces.Count > 0;
		}

		internal bool _003CAddEdgeBeamOnStringers_003Eb__103_2(SteelStairProfileReference q)
		{
			return q.SectionKind == SteelStairSectionKind.Channel;
		}

		internal double _003CAddEdgeBeamOnStringers_003Eb__103_3(SteelStairProfileReference q)
		{
			return q.SectionHeightMm;
		}

		internal int _003CBuildTreads_003Eb__107_1(StairPlateGeometry p)
		{
			return p.StepIndex;
		}

		internal bool _003CColumnSpliceZs_003Eb__114_0(StairLandingGeometry l)
		{
			if (!l.IsGround)
			{
				return l.IsFloorLevel;
			}
			return false;
		}

		internal double _003CColumnSpliceZs_003Eb__114_1(StairLandingGeometry l)
		{
			return l.TopZ;
		}

		internal bool _003CColumnSpliceZs_003Eb__114_2(StairLandingGeometry l)
		{
			return !l.IsGround;
		}

		internal bool _003CBuildBracing_003Eb__118_0(StairLandingGeometry l)
		{
			if (l.IsGround)
			{
				return false;
			}
			return l.IsFloorLevel;
		}

		internal double _003CBuildBracing_003Eb__118_1(StairLandingGeometry l)
		{
			return l.TopZ;
		}

		internal int _003CBuildBracing_003Eb__118_3(KeyValuePair<ValueTuple<int, int>, List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>> e)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			return e.Key.Item2;
		}

		internal int _003CBuildBracing_003Eb__118_4(KeyValuePair<ValueTuple<int, int>, List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>> e)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			return e.Key.Item1;
		}

		internal bool _003CFinHitsBrace_003Eb__135_0(StairPart p)
		{
			return p.Role == StairPartRole.Brace;
		}

		internal int _003CBuildCenterRailing_003Eb__136_0(StairFlightGeometry f)
		{
			return f.StoryIndex;
		}

		internal double _003CBuildCenterRailing_003Eb__136_1(StairFlightGeometry f)
		{
			return Math.Min(f.StartX, f.EndX);
		}

		internal double _003CBuildCenterRailing_003Eb__136_2(StairFlightGeometry f)
		{
			return Math.Max(f.StartX, f.EndX);
		}

		internal double _003CBuildCenterRailing_003Eb__136_3(ValueTuple<StairFlightGeometry, double> t)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return t.Item2;
		}

		internal double _003CBuildCenterRailing_003Eb__136_4(ValueTuple<StairFlightGeometry, double> t)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return t.Item2;
		}

		internal static bool LovrOM248gB4Icek16HE()
		{
			return PvRHXI24W70B7aHVkEI9 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass100_0
	{
		public DumgtoJcSF30v0K780H1 c;

		public MemberAxisFrame a6NJTMH97nf;

		public double swAJT9o8KP7;

		public double h;

		public double l9FJTxcUR6Q;

		public StairSolidModelBuilder EXrJTmMibpF;

		public OHJg8EJcdggDXUH4bPvx BNiJTjhUMRw;

		public int eCnJTN7YskV;

		public BjAW7eJcRqw9KcacCPfL RlxJTcUOnPs;

		public int YHLJTTcbRpw;

		public bool gF1JT3QkMHU;

		public double vKZJTZjcJIr;

		public V3 G3aJTP3fRp0;

		public V3 WUJJTRPXkJ9;

		public V3 OGBJTJtItg0;

		public double OviJTDc9jY9;

		public double KDoJTbPWNwF;

		public double ULcJTvxucEO;

		public bool CjfJTBuuW9K;

		internal static _003C_003Ec__DisplayClass100_0 yLGSlP24unlBJTws0xaQ;

		internal double OtDJTeWeRmX(double x)
		{
			return c.NJUJcK8GdWG.Invoke(x) - c.B7UJcueJbv2 / 2.0;
		}

		internal void sOGJTlyRdPJ()
		{
			PaeaPAJcfjHZrob1DHVZ paeaPAJcfjHZrob1DHVZ = new PaeaPAJcfjHZrob1DHVZ
			{
				Part = c.Part,
				Frame = a6NJTMH97nf,
				OB0JcIC67oS = false,
				Shape = SteelStairSolidBuilder.BentShape.C,
				MFcJcyQb1Uc = swAJT9o8KP7,
				H = h,
				B = c.cC6Jc7CXrOm,
				T = c.ckPJcOvviYb,
				Tf = c.RV3JcqCSpRc,
				Top = l9FJTxcUR6Q,
				Profile = EXrJTmMibpF.Td7ekYK9j9V
			};
			BNiJTjhUMRw.Members[eCnJTN7YskV] = paeaPAJcfjHZrob1DHVZ;
			V3 v3_ = ((c.Y > (EXrJTmMibpF.vBcektIGYJ4 + EXrJTmMibpF.PZqeAnwqWpP) / 2.0) ? (-V3.UnitY) : V3.UnitY);
			EXrJTmMibpF.vGTeoK6fCOY(paeaPAJcfjHZrob1DHVZ, bool_4: false, RlxJTcUOnPs, EXrJTmMibpF.DaCeke9gdUX(RlxJTcUOnPs), v3_, YHLJTTcbRpw);
			string string_ = ((!gF1JT3QkMHU) ? "Xương thang gãy khúc tại mép chiếu nghỉ (ghép vát xiên - ngang)" : "Xương thang gãy đứng tại mép chiếu nghỉ (xiên - đứng - ngang cùng tiết diện, nối vát)");
			StairJoint stairJoint = EXrJTmMibpF.HwAeoh3pmRj(StairJointType.StringerKink, string_, new V3(gF1JT3QkMHU ? vKZJTZjcJIr : G3aJTP3fRp0.X, c.Y, (!gF1JT3QkMHU) ? OviJTDc9jY9 : ((WUJJTRPXkJ9.Z + OGBJTJtItg0.Z) / 2.0)), new V3(0.0, c.KlfJc8XGN1O, 0.0), Math.Max(450.0, KDoJTbPWNwF + 2.0 * h + 250.0), string.Concat(new string[7]
			{
				c.Part.Spec,
				"|",
				Math.Round(ULcJTvxucEO, 1).ToString((IFormatProvider)(object)CultureInfo.InvariantCulture),
				"|",
				CjfJTBuuW9K ? "T" : "B",
				"|V",
				gF1JT3QkMHU ? Math.Round(KDoJTbPWNwF).ToString((IFormatProvider)(object)CultureInfo.InvariantCulture) : "0"
			}), c.Part);
			stairJoint.FlightIndex = c.z8iJcWrC9FP.FlightIndex;
			stairJoint.LandingIndex = YHLJTTcbRpw;
			stairJoint.Note = ((!gF1JT3QkMHU) ? "CẮT VÁT 2 ĐẦU THEO PHÂN GIÁC TẠI MÉP CHIẾU NGHỈ - HÀN NGẤU HOÀN TOÀN" : string.Concat(new string[5]
			{
				"ĐOẠN ĐỨNG ",
				c.Part.Spec,
				" (TIM ",
				LyGeo6YjeC6(KDoJTbPWNwF),
				") DƯỚI BẬC ĐẦU - CẮT VÁT 2 ĐẦU THEO PHÂN GIÁC - HÀN NGẤU HOÀN TOÀN"
			}));
		}

		internal static bool GS0mXu2419rVETuC9tVI()
		{
			return yLGSlP24unlBJTws0xaQ == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass102_0
	{
		public StairLandingGeometry z3pJThn1tLG;

		public int fwaJTw49ay1;

		public StairSolidModelBuilder rqhJTQUZPJU;

		internal static _003C_003Ec__DisplayClass102_0 WWGnNI24O2E2vR7hh9LN;

		internal bool MI6JTGE84gq(StairFlightGeometry f)
		{
			if (f.ToLandingIndex != z3pJThn1tLG.StationIndex)
			{
				return false;
			}
			if (fwaJTw49ay1 == 0)
			{
				return f.LaneMinY < rqhJTQUZPJU.GEYekzWEMcO;
			}
			return f.LaneMinY > rqhJTQUZPJU.GEYekzWEMcO;
		}

		internal static bool tI8Jph24qt3oaakUP6iK()
		{
			return WWGnNI24O2E2vR7hh9LN == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass103_0
	{
		public StairLandingGeometry riTJTXU8mZU;

		public int zuNJT07PgPm;

		public StairSolidModelBuilder fvjJT2tVGh9;

		public StairFlightGeometry SD7JTfIwDlB;

		public double WhXJTIfgD10;

		public double k;

		internal static _003C_003Ec__DisplayClass103_0 EZKS6A24atXE8x97wtJk;

		internal bool Pg8JT6Vwn3F(StairFlightGeometry fl)
		{
			if (fl.ToLandingIndex != riTJTXU8mZU.StationIndex)
			{
				return false;
			}
			if (zuNJT07PgPm == 0)
			{
				return fl.LaneMinY < fvjJT2tVGh9.GEYekzWEMcO;
			}
			return fl.LaneMinY > fvjJT2tVGh9.GEYekzWEMcO;
		}

		internal double jyGJTrU1KbD(double x)
		{
			return SD7JTfIwDlB.BottomZ + SD7JTfIwDlB.ActualRiserMm - WhXJTIfgD10 + k * (x - SD7JTfIwDlB.StartX);
		}

		internal static bool Y9OOOd24KLigcJT22vpf()
		{
			return EZKS6A24atXE8x97wtJk == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass107_0
	{
		public StairFlightGeometry BkrJTSh9Utr;

		public Func<StairPlateGeometry, bool> zcgJTW6aQID;

		internal static _003C_003Ec__DisplayClass107_0 JiYIpa2440lVSvJoocDt;

		internal bool NPLJTybS7ID(StairPlateGeometry p)
		{
			if (p.Role == SteelStairPlateRole.Tread)
			{
				return p.FlightIndex == BkrJTSh9Utr.FlightIndex;
			}
			return false;
		}

		internal static bool wt1r4424oPUKdmyBTFdJ()
		{
			return JiYIpa2440lVSvJoocDt == null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003C_003Ec__DisplayClass110_0
	{
		public StairFlightGeometry YqJJT8mhhOU;

		public double Y8OJT5clI2T;

		public double k;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass114_0
	{
		public double jy4JTue5y1c;

		public StairSolidModelBuilder zBhJT18gOaM;

		private static _003C_003Ec__DisplayClass114_0 AZKHVn24dFia5XkqOCe4;

		internal static bool tURNdL24pio4nnxTSSw4()
		{
			return AZKHVn24dFia5XkqOCe4 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass114_1
	{
		public double boRJTOVLmgF;

		public double h;

		public _003C_003Ec__DisplayClass114_0 ckIJTqSfcHN;

		internal static _003C_003Ec__DisplayClass114_1 npBSFL24zAonnXvjsbD1;

		internal bool aSCJT7S1BdY(StairLandingGeometry l)
		{
			if (boRJTOVLmgF + ckIJTqSfcHN.jy4JTue5y1c + 60.0 <= ckIJTqSfcHN.zBhJT18gOaM.NtyeorcU5KW(l) - h - 150.0)
			{
				return false;
			}
			return boRJTOVLmgF - ckIJTqSfcHN.jy4JTue5y1c - 60.0 < ckIJTqSfcHN.zBhJT18gOaM.NtyeorcU5KW(l) + 150.0;
		}

		internal static bool EN2UKn2oVEiO1wZFOmtV()
		{
			return npBSFL24zAonnXvjsbD1 == null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003C_003Ec__DisplayClass118_0
	{
		public Dictionary<ValueTuple<int, int>, List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>> dFeJTga8rZr;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass124_0
	{
		public StairLandingGeometry OTRJTKAoQER;

		private static _003C_003Ec__DisplayClass124_0 rx2TOt2oL2ZBNOa6FoiG;

		internal bool TA6JTaQYQB4(StairPart p)
		{
			if (p.Role != StairPartRole.OuterBeam)
			{
				return false;
			}
			return p.LandingIndex == OTRJTKAoQER.StationIndex;
		}

		internal static bool CsZMZM2oCU6adSKEcjsv()
		{
			return rx2TOt2oL2ZBNOa6FoiG == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass125_0
	{
		public double aKmJTErLN3i;

		internal static _003C_003Ec__DisplayClass125_0 G7TC1B2oeTCDfHdOaIBr;

		internal static bool Sf6ox42olvxlTyOhnyLR()
		{
			return G7TC1B2oeTCDfHdOaIBr == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass125_1
	{
		public double dQ6JTod7NHo;

		public _003C_003Ec__DisplayClass125_0 oLEJTkomi2L;

		private static _003C_003Ec__DisplayClass125_1 oCoEgR2o9Krx987oyyZe;

		internal bool aSGJT437CpD(double p)
		{
			return Math.Abs(p - dQ6JTod7NHo) < oLEJTkomi2L.aKmJTErLN3i;
		}

		internal static bool YIKw0F2oxeeKhcuxW5Zp()
		{
			return oCoEgR2o9Krx987oyyZe == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass133_0
	{
		public int UvGJTFuIaPQ;

		internal static _003C_003Ec__DisplayClass133_0 janKcV2ojBfZg5v6mqQs;

		internal bool EKnJTAiHVAC(StairFlightGeometry fl)
		{
			return fl.FlightIndex == UvGJTFuIaPQ;
		}

		internal static bool Ufm9bb2oN6iAPGGn29mt()
		{
			return janKcV2ojBfZg5v6mqQs == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass36_0
	{
		public double omAJTdRgo2Q;

		private static _003C_003Ec__DisplayClass36_0 hZe2DE2oTE0V2ZJSB41m;

		internal V2 UibJTYsXBhN(int i)
		{
			return new V2(omAJTdRgo2Q / 2.0 * Math.Cos((double)i * Math.PI / 8.0), omAJTdRgo2Q / 2.0 * Math.Sin((double)i * Math.PI / 8.0));
		}

		internal static bool tt3bQE2o3cuuTJOnUMlW()
		{
			return hZe2DE2oTE0V2ZJSB41m == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass36_1
	{
		public StairMemberLine t0mJTzYdj6D;

		internal static _003C_003Ec__DisplayClass36_1 cItFcX2oPL6D39nQ38rc;

		internal bool gyIJTpMTV3U(StairFlightGeometry f)
		{
			return f.FlightIndex == t0mJTzYdj6D.FlightIndex;
		}

		internal bool a0dJTtwdbFY(StairFlightGeometry f)
		{
			return f.FlightIndex == t0mJTzYdj6D.FlightIndex;
		}

		internal static bool hMKWaV2oRTs7J4BSpE8f()
		{
			return cItFcX2oPL6D39nQ38rc == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public double m;

		public double ItJJ3n5ckvA;

		public double ITxJ3sduycM;

		public double ku5J3HbZWxM;

		public double tUNJ3UdWA3P;

		internal static _003C_003Ec__DisplayClass39_0 TLN8ml2oDguCiq3CjpYY;

		internal V2 PDdJ3V7bfAe(ProfilePointMm p)
		{
			double num = m * (p.Xmm - ItJJ3n5ckvA);
			double num2 = p.Ymm - ITxJ3sduycM;
			return new V2(num * ku5J3HbZWxM - num2 * tUNJ3UdWA3P, num * tUNJ3UdWA3P + num2 * ku5J3HbZWxM);
		}

		internal static bool p3TDKn2obAQL27mLZOCX()
		{
			return TLN8ml2oDguCiq3CjpYY == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass69_0
	{
		public double ymkJ3lOvuKc;

		public double k;

		public StairFlightGeometry Cg0J3MbFM0n;

		public StairSolidModelBuilder HJFJ39WJZQk;

		public DumgtoJcSF30v0K780H1 WbnJ3x3sHr4;

		public double dlIJ3mNWSV1;

		public double wllJ3jjG47k;

		private static _003C_003Ec__DisplayClass69_0 oy2tuQ2oBEJsUWJMGlfj;

		internal double QY9J3LsKSWT(double x)
		{
			return ymkJ3lOvuKc + k * (x - Cg0J3MbFM0n.StartX);
		}

		internal double kUfJ3CvsGN5(double z)
		{
			if (!(Math.Abs(k) >= 1E-09))
			{
				return Cg0J3MbFM0n.StartX;
			}
			return Cg0J3MbFM0n.StartX + (z - ymkJ3lOvuKc) / k;
		}

		internal bool hw9J3ic0L4v(StairLandingGeometry item)
		{
			return item.StationIndex == Cg0J3MbFM0n.ToLandingIndex;
		}

		internal bool PqaJ3eW38CW(StairLandingGeometry item)
		{
			return item.StationIndex == Cg0J3MbFM0n.FromLandingIndex;
		}

		internal static bool PKTiuD2oGNrrOWmSsf2g()
		{
			return oy2tuQ2oBEJsUWJMGlfj == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass69_1
	{
		public double vSLJ3coCQdl;

		public _003C_003Ec__DisplayClass69_0 yeOJ3Til71v;

		internal static _003C_003Ec__DisplayClass69_1 d9oftj2owjMMY9Ab5q1i;

		internal void PO5J3NKyCF6()
		{
			yeOJ3Til71v.HJFJ39WJZQk.X2IekneYkeY(yeOJ3Til71v.WbnJ3x3sHr4.Part, yeOJ3Til71v.Cg0J3MbFM0n, yeOJ3Til71v.dlIJ3mNWSV1, vSLJ3coCQdl, yeOJ3Til71v.wllJ3jjG47k, yeOJ3Til71v.QY9J3LsKSWT, yeOJ3Til71v.WbnJ3x3sHr4.B7UJcueJbv2);
		}

		internal static bool vJv2Th2oQQ5wcSbcgRtX()
		{
			return d9oftj2owjMMY9Ab5q1i == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass70_0
	{
		public V3 C5HJ3ZLXna3;

		public double c;

		internal static _003C_003Ec__DisplayClass70_0 l8O82p2orDvFDBDT6rtB;

		internal PartSolid QB1J33PuAIl(PartSolid p)
		{
			return SteelStairSolidBuilder.Cut(p, C5HJ3ZLXna3, c);
		}

		internal static bool M9osmE2oXeCKvwWcRg1Z()
		{
			return l8O82p2orDvFDBDT6rtB == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass72_0
	{
		public double nx;

		public DumgtoJcSF30v0K780H1 c;

		public StairSolidModelBuilder ha2J3JRffin;

		public BjAW7eJcRqw9KcacCPfL KMvJ3D8jGtx;

		public StairLandingGeometry TfRJ3bNLvoS;

		public double pGKJ3v7IAMe;

		internal static _003C_003Ec__DisplayClass72_0 BxpWpK2o2KUxtod18SlR;

		internal double AjqJ3PyP7GN(double coord)
		{
			return coord * nx;
		}

		internal double JDSJ3RUUKIL(double coord)
		{
			return c.NJUJcK8GdWG.Invoke(AjqJ3PyP7GN(coord));
		}

		internal static bool LrH2F72ofIRFJEWqZl8p()
		{
			return BxpWpK2o2KUxtod18SlR == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass72_1
	{
		public double cFCJ3GZwJGm;

		public double CtwJ3hc0m7s;

		public double VSRJ3wTfIeK;

		public _003C_003Ec__DisplayClass72_0 mN5J3QVdQSx;

		internal static _003C_003Ec__DisplayClass72_1 cDfFlY2oyje8Eby5fMJW;

		internal void v5xJ3Bk5fJK()
		{
			mN5J3QVdQSx.ha2J3JRffin.TY6eopf5KRf(mN5J3QVdQSx.c, mN5J3QVdQSx.KMvJ3D8jGtx, cFCJ3GZwJGm, CtwJ3hc0m7s, VSRJ3wTfIeK, mN5J3QVdQSx.AjqJ3PyP7GN, mN5J3QVdQSx.TfRJ3bNLvoS, bool_4: true);
		}

		internal static bool ueO3382oS3PFkKN9AvJ1()
		{
			return cDfFlY2oyje8Eby5fMJW == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass72_2
	{
		public double pg2J3rDCXuq;

		public double yR8J3XchSis;

		public double Rd1J30fi987;

		public bool a5xJ32Z4Ell;

		public _003C_003Ec__DisplayClass72_0 t3gJ3f57Z3C;

		internal static _003C_003Ec__DisplayClass72_2 VnTicI2o8oN0EuLNTclL;

		internal void IXyJ36BLIc3()
		{
			t3gJ3f57Z3C.ha2J3JRffin.qpQeotpEqD9(t3gJ3f57Z3C.c, t3gJ3f57Z3C.KMvJ3D8jGtx, pg2J3rDCXuq, yR8J3XchSis, Rd1J30fi987, t3gJ3f57Z3C.AjqJ3PyP7GN, a5xJ32Z4Ell, t3gJ3f57Z3C.TfRJ3bNLvoS);
		}

		internal static bool mU6NIG2o5XaI3dLy3mty()
		{
			return VnTicI2o8oN0EuLNTclL == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass72_3
	{
		public double w8qJ3yNMUXJ;

		public _003C_003Ec__DisplayClass72_0 ffyJ3S9wuJ1;

		internal static _003C_003Ec__DisplayClass72_3 QfVGFY2o1HnIkr5tvv61;

		internal void IGxJ3ILRJ7j()
		{
			ffyJ3S9wuJ1.ha2J3JRffin.iWDeodUfTxD(ffyJ3S9wuJ1.c, ffyJ3S9wuJ1.KMvJ3D8jGtx, w8qJ3yNMUXJ, -1000000000.0, ffyJ3S9wuJ1.AjqJ3PyP7GN, ffyJ3S9wuJ1.TfRJ3bNLvoS);
		}

		internal static bool VCNPI52o77tlOjKuW8UQ()
		{
			return QfVGFY2o1HnIkr5tvv61 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass72_4
	{
		public double SpSJ38pt6PF;

		public double rKlJ354Y9nJ;

		public double NNlJ3ux3Wud;

		public _003C_003Ec__DisplayClass72_0 LL6J310AZbU;

		private static _003C_003Ec__DisplayClass72_4 epgyw02oq04dFbl1dDmt;

		internal void kilJ3WGlHEO()
		{
			LL6J310AZbU.ha2J3JRffin.TY6eopf5KRf(LL6J310AZbU.c, LL6J310AZbU.KMvJ3D8jGtx, SpSJ38pt6PF, rKlJ354Y9nJ, NNlJ3ux3Wud, LL6J310AZbU.AjqJ3PyP7GN, LL6J310AZbU.TfRJ3bNLvoS, bool_4: false);
		}

		internal static bool b1B2LS2ogKcg2WBvqCYG()
		{
			return epgyw02oq04dFbl1dDmt == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass72_5
	{
		public double NE9J3OIMV7X;

		public _003C_003Ec__DisplayClass72_0 L3sJ3qTD4uZ;

		internal static _003C_003Ec__DisplayClass72_5 M4C85l2oKtqsFW7VaIFB;

		internal void WpCJ37i2qUO()
		{
			L3sJ3qTD4uZ.ha2J3JRffin.eDpekV32hmd(L3sJ3qTD4uZ.c.Part, L3sJ3qTD4uZ.c.z8iJcWrC9FP, L3sJ3qTD4uZ.TfRJ3bNLvoS, L3sJ3qTD4uZ.c.Y, NE9J3OIMV7X, L3sJ3qTD4uZ.c.fkiJc5wM7LX, L3sJ3qTD4uZ.c.NJUJcK8GdWG, L3sJ3qTD4uZ.pGKJ3v7IAMe);
		}

		internal static bool txO2JB2oEG3eWXquDx87()
		{
			return M4C85l2oKtqsFW7VaIFB == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass78_0
	{
		public StairSolidModelBuilder qp6J3a5DfkJ;

		public double sVMJ3K6lC8q;

		public double sbOJ3Ec1MYL;

		public double mHbJ34DotaP;

		public Func<double, double> X;

		public BjAW7eJcRqw9KcacCPfL d52J3ow5QkU;

		public DumgtoJcSF30v0K780H1 c;

		public double U0XJ3k7ovLL;

		public double w9wJ3AUlc2R;

		public double p37J3F02Hii;

		public double FsJJ3YvsdAk;

		public double vPNJ3dPAMxI;

		public StairLandingGeometry CjaJ3piNC0x;

		public double DrAJ3trjURL;

		internal static _003C_003Ec__DisplayClass78_0 SVYpQR2ooUuvyRfJkkaU;

		internal void V9UJ3gHuhKP()
		{
			_003C_003Ec__DisplayClass78_1 _003C_003Ec__DisplayClass78_ = new _003C_003Ec__DisplayClass78_1
			{
				qybJZnfBEpk = this
			};
			double num = qp6J3a5DfkJ.XsuekEy7K7o.BentRadius(sVMJ3K6lC8q);
			List<bool> list_2;
			List<V2> list_ = SteelStairSolidBuilder.YD1eoiGFfNw(sbOJ3Ec1MYL, mHbJ34DotaP + sVMJ3K6lC8q, sVMJ3K6lC8q, num, out list_2);
			V3 v3_ = new V3(X.Invoke(d52J3ow5QkU.DG2JcDn7RK9), c.Y, U0XJ3k7ovLL);
			PartSolid partSolid = SteelStairSolidBuilder.GLZeoUxURno(new PlaneFrame(v3_, d52J3ow5QkU.Normal, -V3.UnitZ), list_, list_2, (0.0 - w9wJ3AUlc2R) / 2.0, w9wJ3AUlc2R / 2.0);
			StairPart StairPart = qp6J3a5DfkJ.EfTeoDBrSs3(StairPartRole.BentSeat, PartKind.Plate, string.Concat(new string[6]
			{
				"L chấn ",
				LyGeo6YjeC6(sbOJ3Ec1MYL),
				"x",
				LyGeo6YjeC6(mHbJ34DotaP + sVMJ3K6lC8q),
				"x",
				LyGeo6YjeC6(sVMJ3K6lC8q)
			}), "Gối L gập đỡ chân xương", new PartSolid[1] { partSolid });
			StairPart.LengthMm = w9wJ3AUlc2R;
			StairPart.WidthMm = sbOJ3Ec1MYL + mHbJ34DotaP + sVMJ3K6lC8q;
			StairPart.ThicknessMm = sVMJ3K6lC8q;
			StairPart.MassKg = (sbOJ3Ec1MYL + mHbJ34DotaP) * sVMJ3K6lC8q * w9wJ3AUlc2R * 1E-09 * 7850.0;
			StairPart.Signature = "Seat|" + StairPart.Spec + "|" + Math.Round(w9wJ3AUlc2R);
			double num2 = X.Invoke(p37J3F02Hii);
			double num3 = X.Invoke(p37J3F02Hii + FsJJ3YvsdAk + 10.0);
			StairPart stairPart2 = qp6J3a5DfkJ.f8ieovsYgxV(StairPartRole.StringerBasePlate, "Bản đế chân xương", SteelStairSolidBuilder.Box(Math.Min(num2, num3), c.Y - w9wJ3AUlc2R / 2.0, U0XJ3k7ovLL, Math.Max(num2, num3), c.Y + w9wJ3AUlc2R / 2.0, U0XJ3k7ovLL + vPNJ3dPAMxI), vPNJ3dPAMxI, w9wJ3AUlc2R, Math.Abs(num3 - num2));
			StairJoint stairJoint = qp6J3a5DfkJ.HwAeoh3pmRj(StairJointType.StringerBentSeat, "Chân xương thang - gối L gập trên " + d52J3ow5QkU.Label + " (bản đế + bu lông)", new V3(X.Invoke(d52J3ow5QkU.DG2JcDn7RK9), c.Y, U0XJ3k7ovLL), new V3(0.0, c.KlfJc8XGN1O, 0.0), Math.Max(380.0, sbOJ3Ec1MYL + 220.0), string.Concat(new string[7]
			{
				c.Part.Spec,
				"|",
				d52J3ow5QkU.Label,
				"|",
				StairPart.Spec,
				"|",
				stairPart2.Spec
			}), c.Part, StairPart, stairPart2, d52J3ow5QkU.Part);
			stairJoint.FlightIndex = c.z8iJcWrC9FP.FlightIndex;
			stairJoint.LandingIndex = CjaJ3piNC0x.StationIndex;
			stairJoint.Note = "BẢN ĐẾ HÀN CHÂN XƯƠNG h=6 - GỐI L BẮT BU LÔNG";
			_003C_003Ec__DisplayClass78_.kXqJZV3dHyH = Math.Min(Math.Max(p37J3F02Hii + DrAJ3trjURL, (p37J3F02Hii + d52J3ow5QkU.DG2JcDn7RK9 + sbOJ3Ec1MYL) / 2.0), d52J3ow5QkU.DG2JcDn7RK9 + sbOJ3Ec1MYL - DrAJ3trjURL);
			List<V3> ienumerable_ = Enumerable.ToList<V3>(Enumerable.Select<double, V3>((System.Collections.Generic.IEnumerable<double>)new double[2] { -1.0, 1.0 }, (Func<double, V3>)_003C_003Ec__DisplayClass78_.ywdJ3zg1XsO));
			qp6J3a5DfkJ.vvIeoGuHriq(stairJoint, (System.Collections.Generic.IEnumerable<V3>)ienumerable_, -V3.UnitZ, qp6J3a5DfkJ.XsuekEy7K7o.BoltDiameterMm, vPNJ3dPAMxI + sVMJ3K6lC8q);
			List<V3> val = new List<V3>();
			double[] array = BoltRows(U0XJ3k7ovLL - sVMJ3K6lC8q - mHbJ34DotaP, U0XJ3k7ovLL - sVMJ3K6lC8q - num, DrAJ3trjURL);
			foreach (double z in array)
			{
				double[] array2 = new double[2] { -1.0, 1.0 };
				foreach (double num4 in array2)
				{
					val.Add(new V3(X.Invoke(d52J3ow5QkU.DG2JcDn7RK9 + sVMJ3K6lC8q), c.Y + num4 * (c.cC6Jc7CXrOm / 2.0 + 25.0), z));
				}
			}
			qp6J3a5DfkJ.vvIeoGuHriq(stairJoint, (System.Collections.Generic.IEnumerable<V3>)val, -d52J3ow5QkU.Normal, qp6J3a5DfkJ.XsuekEy7K7o.BoltDiameterMm, sVMJ3K6lC8q + d52J3ow5QkU.DrrJcvyFfox);
		}

		internal static bool RtF6YE2ok69OBrgnglmR()
		{
			return SVYpQR2ooUuvyRfJkkaU == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass78_1
	{
		public double kXqJZV3dHyH;

		public _003C_003Ec__DisplayClass78_0 qybJZnfBEpk;

		private static _003C_003Ec__DisplayClass78_1 TLV0Il2oF8dIuWMt2OCk;

		internal V3 ywdJ3zg1XsO(double sy)
		{
			return new V3(qybJZnfBEpk.X.Invoke(kXqJZV3dHyH), qybJZnfBEpk.c.Y + sy * (qybJZnfBEpk.c.cC6Jc7CXrOm / 2.0 + 25.0), qybJZnfBEpk.U0XJ3k7ovLL + qybJZnfBEpk.vPNJ3dPAMxI);
		}

		internal static bool CKIRR12oY8UPEDL451P5()
		{
			return TLV0Il2oF8dIuWMt2OCk == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass92_0
	{
		public double w0eJZHqhKjD;

		private static _003C_003Ec__DisplayClass92_0 xPBycb2opCPu8XB0wv47;

		internal bool m8CJZsntFjG(double c)
		{
			return Math.Abs(c - w0eJZHqhKjD) < 1.0;
		}

		internal static bool DShY7F2otXR2bVm5vGqo()
		{
			return xPBycb2opCPu8XB0wv47 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass97_0
	{
		public StairLandingGeometry iNXJZLOZGkU;

		public Func<StairFlightGeometry, bool> uYRJZCo6Wpk;

		private static _003C_003Ec__DisplayClass97_0 fbfLt42kVHwXPwPaGwiN;

		internal bool WOWJZUm8wG7(StairFlightGeometry f)
		{
			if (f.ToLandingIndex == iNXJZLOZGkU.StationIndex)
			{
				return true;
			}
			return f.FromLandingIndex == iNXJZLOZGkU.StationIndex;
		}

		internal static bool kQXZML2knjkb7PcgVDFO()
		{
			return fbfLt42kVHwXPwPaGwiN == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass99_0
	{
		public DumgtoJcSF30v0K780H1 c;

		public V3 b;

		public MemberAxisFrame SryJZlsmFo6;

		public double ViTJZMLhqt7;

		public StairSolidModelBuilder ipTJZ9DOeyK;

		public double r7CJZxn5BVn;

		public OHJg8EJcdggDXUH4bPvx roZJZmIf26M;

		public int mGwJZjsQ2We;

		public BjAW7eJcRqw9KcacCPfL dDAJZNTLbyZ;

		public int JcyJZcoVccN;

		public StairKinkJointKind JLYJZTq1K51;

		public double KTAJZ30qkky;

		public double mXaJZZPTs9v;

		public double K8VJZPZdvDV;

		public double y89JZRgaF0W;

		public bool bckJZJQg2Kw;

		internal static _003C_003Ec__DisplayClass99_0 SqhgKd2kHUQh3whn7eLD;

		internal bool vO6JZia5MO3(double y)
		{
			return Math.Abs(y - c.Y) < 1.0;
		}

		internal void nKgJZeaZijU()
		{
			PaeaPAJcfjHZrob1DHVZ paeaPAJcfjHZrob1DHVZ = new PaeaPAJcfjHZrob1DHVZ
			{
				Part = c.Part,
				Frame = SryJZlsmFo6,
				OB0JcIC67oS = false,
				Shape = SteelStairSolidBuilder.BentShape.C,
				MFcJcyQb1Uc = ViTJZMLhqt7,
				H = ipTJZ9DOeyK.Td7ekYK9j9V.SectionHeightMm,
				B = c.cC6Jc7CXrOm,
				T = c.ckPJcOvviYb,
				Tf = c.RV3JcqCSpRc,
				Top = r7CJZxn5BVn,
				Profile = ipTJZ9DOeyK.Td7ekYK9j9V
			};
			roZJZmIf26M.Members[mGwJZjsQ2We] = paeaPAJcfjHZrob1DHVZ;
			V3 v3_ = ((c.Y > (ipTJZ9DOeyK.vBcektIGYJ4 + ipTJZ9DOeyK.PZqeAnwqWpP) / 2.0) ? (-V3.UnitY) : V3.UnitY);
			ipTJZ9DOeyK.vGTeoK6fCOY(paeaPAJcfjHZrob1DHVZ, bool_4: false, dDAJZNTLbyZ, ipTJZ9DOeyK.DaCeke9gdUX(dDAJZNTLbyZ), v3_, JcyJZcoVccN);
			string string_ = ((JLYJZTq1K51 == StairKinkJointKind.RadiusBend) ? ("Xương thang uốn cong liền tại chiếu nghỉ (R=" + LyGeo6YjeC6(KTAJZ30qkky) + ", không mối nối)") : ((JLYJZTq1K51 == StairKinkJointKind.NotchBend) ? "Xương thang bẻ gập liền tại chiếu nghỉ (cắt khấc V, cánh ngoài liền)" : "Xương thang gãy khúc tại chiếu nghỉ (ghép vát, hàn ngấu hoàn toàn)"));
			StairJoint stairJoint = ipTJZ9DOeyK.HwAeoh3pmRj(StairJointType.StringerKink, string_, new V3(mXaJZZPTs9v, c.Y, r7CJZxn5BVn - ipTJZ9DOeyK.Td7ekYK9j9V.SectionHeightMm / 2.0), new V3(0.0, c.KlfJc8XGN1O, 0.0), Math.Max(450.0, c.B7UJcueJbv2 + 250.0 + ((JLYJZTq1K51 != StairKinkJointKind.RadiusBend) ? 0.0 : K8VJZPZdvDV)), string.Concat(new string[7]
			{
				c.Part.Spec,
				"|",
				Math.Round(y89JZRgaF0W, 1).ToString((IFormatProvider)(object)CultureInfo.InvariantCulture),
				"|",
				(!bckJZJQg2Kw) ? "B" : "T",
				"|",
				((object)JLYJZTq1K51/*cast due to .constrained prefix*/).ToString()
			}), c.Part);
			stairJoint.FlightIndex = c.z8iJcWrC9FP.FlightIndex;
			stairJoint.LandingIndex = JcyJZcoVccN;
			stairJoint.Note = ((JLYJZTq1K51 != StairKinkJointKind.RadiusBend) ? ((JLYJZTq1K51 != StairKinkJointKind.NotchBend) ? "CẮT VÁT 2 ĐẦU - HÀN NGẤU HOÀN TOÀN MỐI GHÉP GÃY KHÚC" : "CẮT KHẤC CHỮ V BỤNG + CÁNH TRONG, GIỮ CÁNH NGOÀI LIỀN - BẺ GẬP RỒI HÀN KÍN KHE VÁT") : ("UỐN NGUỘI BẰNG MÁY UỐN THÉP HÌNH R=" + LyGeo6YjeC6(KTAJZ30qkky) + " (MẶT TRÊN XƯƠNG) - KHÔNG CẮT, KHÔNG HÀN - KIỂM TRA KHẢ NĂNG UỐN CỦA XƯỞNG"));
		}

		internal static bool m8tdMl2kUmnafrJ1EXsQ()
		{
			return SqhgKd2kHUQh3whn7eLD == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass99_1
	{
		public V3 AVOJZbI6VTt;

		public _003C_003Ec__DisplayClass99_0 OOiJZvp9LOd;

		internal static _003C_003Ec__DisplayClass99_1 cREOLe2kC9JrTQhq8Mme;

		internal PartSolid AEKJZDrfxWC(PartSolid x)
		{
			return SteelStairSolidBuilder.Cut(x, OOiJZvp9LOd.b, V3.Dot(OOiJZvp9LOd.b, AVOJZbI6VTt));
		}

		internal static bool qACDXh2ki6f2MHbYn36k()
		{
			return cREOLe2kC9JrTQhq8Mme == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass99_2
	{
		public V3 n;

		public double SpkJZGZZMf3;

		private static _003C_003Ec__DisplayClass99_2 VQcTEZ2klAUWPYlZYi0k;

		internal PartSolid eEpJZBlDvsi(PartSolid x)
		{
			return SteelStairSolidBuilder.Cut(x, n, SpkJZGZZMf3);
		}

		internal static bool l3KoE72kMhnqbdWKAy3l()
		{
			return VQcTEZ2klAUWPYlZYi0k == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CBraceEndCorners_003Ed__121 : System.Collections.Generic.IEnumerable<V3>, System.Collections.IEnumerable, System.Collections.Generic.IEnumerator<V3>, System.Collections.IEnumerator, System.IDisposable
	{
		private int _003C_003E1__state;

		private V3 _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private bool atA;

		public bool _003C_003E3__atA;

		private w7ZijdJTUnIQfww9wZAH b;

		public w7ZijdJTUnIQfww9wZAH _003C_003E3__b;

		private double lap;

		public double _003C_003E3__lap;

		private double bw;

		public double _003C_003E3__bw;

		private V3 _003Ce_003E5__2;

		private V3 _003Cinward_003E5__3;

		private V3 _003Cu_003E5__4;

		private double[] _003C_003E7__wrap4;

		private int _003C_003E7__wrap5;

		private double _003Cs_003E5__7;

		private double[] _003C_003E7__wrap7;

		private int _003C_003E7__wrap8;

		internal static _003CBraceEndCorners_003Ed__121 RIBYCy2kx12H5rIYkqAt;

		V3 System.Collections.Generic.IEnumerator<V3>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CBraceEndCorners_003Ed__121(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void System.IDisposable.Dispose()
		{
			_003C_003E7__wrap4 = null;
			_003C_003E7__wrap7 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			if (num == 0)
			{
				_003C_003E1__state = -1;
				_003Ce_003E5__2 = (atA ? b.A : b.B);
				_003Cinward_003E5__3 = ((!atA) ? (-b.P2MJTLQOEG7) : b.P2MJTLQOEG7);
				_003Cu_003E5__4 = new V3(0.0 - b.P2MJTLQOEG7.Z, 0.0, b.P2MJTLQOEG7.X);
				_003C_003E7__wrap4 = new double[2] { 0.0, lap };
				_003C_003E7__wrap5 = 0;
				goto IL_009d;
			}
			if (num != 1)
			{
				return false;
			}
			_003C_003E1__state = -1;
			_003C_003E7__wrap8++;
			goto IL_00ee;
			IL_009d:
			if (_003C_003E7__wrap5 < _003C_003E7__wrap4.Length)
			{
				_003Cs_003E5__7 = _003C_003E7__wrap4[_003C_003E7__wrap5];
				_003C_003E7__wrap7 = new double[2] { -0.5, 0.5 };
				_003C_003E7__wrap8 = 0;
				goto IL_00ee;
			}
			_003C_003E7__wrap4 = null;
			return false;
			IL_00ee:
			if (_003C_003E7__wrap8 < _003C_003E7__wrap7.Length)
			{
				double num2 = _003C_003E7__wrap7[_003C_003E7__wrap8];
				_003C_003E2__current = _003Ce_003E5__2 + _003Cinward_003E5__3 * _003Cs_003E5__7 + _003Cu_003E5__4 * (num2 * bw);
				_003C_003E1__state = 1;
				return true;
			}
			_003C_003E7__wrap7 = null;
			_003C_003E7__wrap5++;
			goto IL_009d;
		}

		bool System.Collections.IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void System.Collections.IEnumerator.Reset()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		System.Collections.Generic.IEnumerator<V3> System.Collections.Generic.IEnumerable<V3>.GetEnumerator()
		{
			_003CBraceEndCorners_003Ed__121 _003CBraceEndCorners_003Ed__;
			if (_003C_003E1__state != -2 || _003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
			{
				_003CBraceEndCorners_003Ed__ = new _003CBraceEndCorners_003Ed__121(0);
			}
			else
			{
				_003C_003E1__state = 0;
				_003CBraceEndCorners_003Ed__ = this;
			}
			_003CBraceEndCorners_003Ed__.b = _003C_003E3__b;
			_003CBraceEndCorners_003Ed__.atA = _003C_003E3__atA;
			_003CBraceEndCorners_003Ed__.lap = _003C_003E3__lap;
			_003CBraceEndCorners_003Ed__.bw = _003C_003E3__bw;
			return _003CBraceEndCorners_003Ed__;
		}

		[DebuggerHidden]
		System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return (System.Collections.IEnumerator)((System.Collections.Generic.IEnumerable<V3>)this).GetEnumerator();
		}

		internal static bool t8FhyO2kmWu4QijaUDR2()
		{
			return RIBYCy2kx12H5rIYkqAt == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CColumnYs_003Ed__91 : System.Collections.Generic.IEnumerable<double>, System.Collections.IEnumerable, System.Collections.Generic.IEnumerator<double>, System.Collections.IEnumerator, System.IDisposable
	{
		private int _003C_003E1__state;

		private double _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public StairSolidModelBuilder _003C_003E4__this;

		private static _003CColumnYs_003Ed__91 gG9SVI2kN2yS5ynjI8jR;

		double System.Collections.Generic.IEnumerator<double>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CColumnYs_003Ed__91(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void System.IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			StairSolidModelBuilder stairSolidModelBuilder2 = _003C_003E4__this;
			switch (num)
			{
			case 3:
				_003C_003E1__state = -1;
				goto IL_002d;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = stairSolidModelBuilder2.PZqeAnwqWpP;
				_003C_003E1__state = 3;
				return true;
			case 0:
				_003C_003E1__state = -1;
				if (!stairSolidModelBuilder2.aYOekaUmMAP.CreateColumns)
				{
					return false;
				}
				switch (stairSolidModelBuilder2.HBWeAchatXl)
				{
				case StairLandingSupportKind.WallAtEnd:
					break;
				default:
					_003C_003E2__current = stairSolidModelBuilder2.vBcektIGYJ4;
					_003C_003E1__state = 2;
					return true;
				case StairLandingSupportKind.WallSideA:
					_003C_003E2__current = stairSolidModelBuilder2.PZqeAnwqWpP;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_002d;
			case 1:
				_003C_003E1__state = -1;
				goto IL_002d;
			default:
				{
					return false;
				}
				IL_002d:
				return false;
			}
		}

		bool System.Collections.IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void System.Collections.IEnumerator.Reset()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		System.Collections.Generic.IEnumerator<double> System.Collections.Generic.IEnumerable<double>.GetEnumerator()
		{
			_003CColumnYs_003Ed__91 result;
			if (_003C_003E1__state != -2 || _003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
			{
				result = new _003CColumnYs_003Ed__91(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			else
			{
				_003C_003E1__state = 0;
				result = this;
			}
			return result;
		}

		[DebuggerHidden]
		System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return (System.Collections.IEnumerator)((System.Collections.Generic.IEnumerable<double>)this).GetEnumerator();
		}

		internal static bool AFRLQu2kcEIX8ODudSF3()
		{
			return gG9SVI2kN2yS5ynjI8jR == null;
		}
	}

	private readonly SteelStairDesign aYOekaUmMAP;

	private readonly SteelStairGeometry hNJekK8v2o0;

	private readonly SteelStairConstructionSettings XsuekEy7K7o;

	private readonly StairSolidModel YqBek4OYW1v = new StairSolidModel();

	private int cXqeko1YsC9;

	private int zw6ekklgpPK;

	private readonly SteelStairProfileReference F7dekAb98VX;

	private readonly SteelStairProfileReference PHRekFZFTIU;

	private readonly SteelStairProfileReference Td7ekYK9j9V;

	private readonly double NlMekd87UAo;

	private readonly double JveekpIFcya;

	private readonly double vBcektIGYJ4;

	private readonly double GEYekzWEMcO;

	private readonly double SkDeAV2kVd9;

	private readonly double PZqeAnwqWpP;

	private double nAPeAsvFnHV;

	private double B5SeAHHGUOl;

	private bool y8VeAUnj1lq;

	private SteelStairSolidBuilder.BentShape HFjeALvO5Xg;

	private double PZWeACPmJ17;

	private double z79eAi7ac6f;

	private SteelStairProfileReference nkweAe57itg;

	private bool p7ceAlXVb1J;

	private double SiueAMP6iXL;

	private double CWoeA9cy1Ko;

	private SteelStairProfileReference zHbeAxNJNSf;

	private readonly Dictionary<int, BjAW7eJcRqw9KcacCPfL> r8oeAmJni1f = new Dictionary<int, BjAW7eJcRqw9KcacCPfL>();

	private bool jG9eAjLsUmw;

	private bool uE6eANX0Di5;

	private StairLandingSupportKind HBWeAchatXl;

	private readonly Dictionary<int, OHJg8EJcdggDXUH4bPvx> mRneATXDjrF = new Dictionary<int, OHJg8EJcdggDXUH4bPvx>();

	private readonly Dictionary<int, List<double[]>> ngNeA30S6wC = new Dictionary<int, List<double[]>>();

	private readonly HashSet<string> OHOeAZ4VH0J = new HashSet<string>((IEqualityComparer<string>)(object)StringComparer.Ordinal);

	private static object FBdsCBQP6OUITudHYh5Z;

	private double[] Lines => new double[4] { vBcektIGYJ4, GEYekzWEMcO, SkDeAV2kVd9, PZqeAnwqWpP };

	private StairSolidModelBuilder(SteelStairDesign steelStairDesign_1, SteelStairGeometry steelStairGeometry_1)
	{
		aYOekaUmMAP = steelStairDesign_1;
		hNJekK8v2o0 = steelStairGeometry_1;
		XsuekEy7K7o = steelStairDesign_1.Construction ?? new SteelStairConstructionSettings();
		F7dekAb98VX = hoAeoRjhXGJ(steelStairDesign_1.ColumnProfile, 200.0, 200.0);
		PHRekFZFTIU = hoAeoRjhXGJ(steelStairDesign_1.LandingBeamProfile, 100.0, 200.0);
		Td7ekYK9j9V = hoAeoRjhXGJ(steelStairDesign_1.StringerProfile, 75.0, 200.0);
		NlMekd87UAo = (steelStairDesign_1.CreateTreadsAndLandings ? Math.Max(0.0, steelStairDesign_1.LandingPlateThicknessMm) : 0.0);
		JveekpIFcya = steelStairGeometry_1.TotalLengthMm;
		List<double> frameSideCentersY = steelStairGeometry_1.FrameSideCentersY;
		vBcektIGYJ4 = ((frameSideCentersY.Count <= 0) ? 0.0 : frameSideCentersY[0]);
		GEYekzWEMcO = ((frameSideCentersY.Count <= 1) ? steelStairDesign_1.StairWidthMm : frameSideCentersY[1]);
		SkDeAV2kVd9 = ((frameSideCentersY.Count <= 2) ? (steelStairDesign_1.StairWidthMm + steelStairDesign_1.FlightGapMm) : frameSideCentersY[2]);
		PZqeAnwqWpP = ((frameSideCentersY.Count <= 3) ? steelStairGeometry_1.TotalWidthMm : frameSideCentersY[3]);
		S37eo5CG2fM();
	}

	public static StairSolidModel YMveoZlSj5t(SteelStairDesign steelStairDesign_1, SteelStairGeometry steelStairGeometry_1 = null)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (steelStairDesign_1 == null)
		{
			throw new ArgumentNullException("design");
		}
		if (steelStairGeometry_1 == null)
		{
			steelStairGeometry_1 = StairGeometryBuilder.tpXeAB1eYI9(steelStairDesign_1);
		}
		return new StairSolidModelBuilder(steelStairDesign_1, steelStairGeometry_1).CQeeoPTYhbU();
	}

	private StairSolidModel CQeeoPTYhbU()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		YqBek4OYW1v.GridX.AddRange((System.Collections.Generic.IEnumerable<double>)new double[2] { 0.0, JveekpIFcya });
		YqBek4OYW1v.GridY.AddRange((System.Collections.Generic.IEnumerable<double>)new double[2] { vBcektIGYJ4, PZqeAnwqWpP });
		if (aYOekaUmMAP.CreateColumns)
		{
			HjDeoffksjg();
		}
		System.Collections.Generic.IEnumerator<StairLandingGeometry> enumerator = Enumerable.Where<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)hNJekK8v2o0.Landings, _003C_003Ec._003C_003E9__17_0 ?? (_003C_003Ec._003C_003E9__17_0 = _003C_003Ec._003C_003E9._003CRun_003Eb__17_0)).GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				StairLandingGeometry current = enumerator.Current;
				HDRekMU8fsc(current);
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
		var enumerator2 = hNJekK8v2o0.Flights.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				StairFlightGeometry current2 = enumerator2.Current;
				trJeo4Obfi5(current2, bool_4: true);
				trJeo4Obfi5(current2, bool_4: false);
				if (aYOekaUmMAP.CreateTreadsAndLandings)
				{
					YDXekZvBPyH(current2);
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
		}
		if (jG9eAjLsUmw)
		{
			enumerator = Enumerable.Where<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)hNJekK8v2o0.Landings, _003C_003Ec._003C_003E9__17_1 ?? (_003C_003Ec._003C_003E9__17_1 = _003C_003Ec._003C_003E9._003CRun_003Eb__17_1)).GetEnumerator();
			try
			{
				while (((System.Collections.IEnumerator)enumerator).MoveNext())
				{
					StairLandingGeometry current3 = enumerator.Current;
					dnMekmhckqM(current3);
				}
			}
			finally
			{
				((System.IDisposable)enumerator)?.Dispose();
			}
		}
		if (aYOekaUmMAP.CreateTreadsAndLandings)
		{
			enumerator = Enumerable.Where<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)hNJekK8v2o0.Landings, _003C_003Ec._003C_003E9__17_2 ?? (_003C_003Ec._003C_003E9__17_2 = _003C_003Ec._003C_003E9._003CRun_003Eb__17_2)).GetEnumerator();
			try
			{
				while (((System.Collections.IEnumerator)enumerator).MoveNext())
				{
					StairLandingGeometry current4 = enumerator.Current;
					EWreoy8e3n6(current4);
				}
			}
			finally
			{
				((System.IDisposable)enumerator)?.Dispose();
			}
		}
		if (aYOekaUmMAP.CreateColumns && XsuekEy7K7o.BracingKind != StairBracingKind.None)
		{
			srsekhpQQAW();
		}
		if (XsuekEy7K7o.FloorLandingTieKind == StairFloorLandingTieKind.SlabEdgeSeat)
		{
			enumerator = Enumerable.Where<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)hNJekK8v2o0.Landings, _003C_003Ec._003C_003E9__17_3 ?? (_003C_003Ec._003C_003E9__17_3 = _003C_003Ec._003C_003E9._003CRun_003Eb__17_3)).GetEnumerator();
			try
			{
				while (((System.Collections.IEnumerator)enumerator).MoveNext())
				{
					StairLandingGeometry current5 = enumerator.Current;
					C5cek0ah5iV(current5);
				}
			}
			finally
			{
				((System.IDisposable)enumerator)?.Dispose();
			}
		}
		if (aYOekaUmMAP.CreateRailing)
		{
			HJLeoSiSYM9();
		}
		StairMarkAssigner.Assign(YqBek4OYW1v);
		return YqBek4OYW1v;
	}

	private static SteelStairProfileReference hoAeoRjhXGJ(SteelStairProfileReference steelStairProfileReference_5, double double_12, double double_13)
	{
		SteelStairProfileReference steelStairProfileReference = new SteelStairProfileReference();
		object obj;
		if (steelStairProfileReference_5 == null)
		{
			obj = null;
		}
		else
		{
			obj = steelStairProfileReference_5.UniqueId;
			if (obj != null)
			{
				goto IL_0013;
			}
		}
		obj = string.Empty;
		goto IL_0013;
		IL_0026:
		object obj2;
		steelStairProfileReference.FamilyName = (string)obj2;
		object obj3;
		if (steelStairProfileReference_5 != null)
		{
			obj3 = steelStairProfileReference_5.TypeName;
			if (obj3 != null)
			{
				goto IL_0041;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = string.Empty;
		goto IL_0041;
		IL_0041:
		steelStairProfileReference.TypeName = (string)obj3;
		steelStairProfileReference.SectionKind = steelStairProfileReference_5?.SectionKind ?? SteelStairSectionKind.IShape;
		steelStairProfileReference.SectionWidthMm = ((steelStairProfileReference_5 == null || steelStairProfileReference_5.SectionWidthMm <= 1.0) ? double_12 : steelStairProfileReference_5.SectionWidthMm);
		steelStairProfileReference.SectionHeightMm = ((steelStairProfileReference_5 != null && !(steelStairProfileReference_5.SectionHeightMm <= 1.0)) ? steelStairProfileReference_5.SectionHeightMm : double_13);
		SteelStairProfileReference steelStairProfileReference2 = steelStairProfileReference;
		steelStairProfileReference2.WebThicknessMm = ((steelStairProfileReference_5 == null || steelStairProfileReference_5.WebThicknessMm <= 0.0) ? Math.Max(4.0, steelStairProfileReference2.SectionWidthMm * 0.07) : steelStairProfileReference_5.WebThicknessMm);
		steelStairProfileReference2.FlangeThicknessMm = ((steelStairProfileReference_5 == null || steelStairProfileReference_5.FlangeThicknessMm <= 0.0) ? Math.Max(5.0, steelStairProfileReference2.SectionHeightMm * 0.05) : steelStairProfileReference_5.FlangeThicknessMm);
		return steelStairProfileReference2;
		IL_0013:
		steelStairProfileReference.UniqueId = (string)obj;
		if (steelStairProfileReference_5 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = steelStairProfileReference_5.FamilyName;
			if (obj2 != null)
			{
				goto IL_0026;
			}
		}
		obj2 = string.Empty;
		goto IL_0026;
	}

	private string BQreoJvaNGM()
	{
		int num = ++cXqeko1YsC9;
		return "P" + num.ToString("0000", (IFormatProvider)(object)CultureInfo.InvariantCulture);
	}

	private StairPart EfTeoDBrSs3(StairPartRole stairPartRole_0, PartKind partKind_0, string string_0, string string_1, System.Collections.Generic.IEnumerable<PartSolid> ienumerable_0)
	{
		StairPart StairPart = new StairPart
		{
			Id = BQreoJvaNGM(),
			Role = stairPartRole_0,
			Kind = partKind_0,
			Spec = string_0,
			Name = string_1
		};
		System.Collections.Generic.IEnumerator<PartSolid> enumerator = ienumerable_0.GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				PartSolid current = enumerator.Current;
				if (current != null && current.Faces.Count > 0)
				{
					StairPart.Solids.Add(current);
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
		YqBek4OYW1v.Parts.Add(StairPart);
		return StairPart;
	}

	private StairPart oB4eob6DpOR(StairPartRole stairPartRole_0, SteelStairProfileReference steelStairProfileReference_5, string string_0, System.Collections.Generic.IEnumerable<PartSolid> ienumerable_0, V3 v3_0, V3 v3_1, string string_1 = "")
	{
		List<PartSolid> val = Enumerable.ToList<PartSolid>(Enumerable.Where<PartSolid>(ienumerable_0, _003C_003Ec._003C_003E9__21_0 ?? (_003C_003Ec._003C_003E9__21_0 = _003C_003Ec._003C_003E9._003CAddMember_003Eb__21_0)));
		double num = ((val.Count <= 0) ? (v3_1 - v3_0).Length : QI8eowPfetN((System.Collections.Generic.IEnumerable<PartSolid>)val, v3_0, (v3_1 - v3_0).Normalize()));
		StairPart StairPart = EfTeoDBrSs3(stairPartRole_0, PartKind.Member, StairProfileSectionReader.ShortName(steelStairProfileReference_5), string_0, (System.Collections.Generic.IEnumerable<PartSolid>)val);
		StairPart.AxisStart = v3_0;
		StairPart.AxisEnd = v3_1;
		StairPart.LengthMm = num;
		StairPart.MassKg = StairProfileSectionReader.NYmedznK9HE(steelStairProfileReference_5) * num / 1000.0;
		StairPart.Signature = string.Concat(new string[7]
		{
			((object)stairPartRole_0/*cast due to .constrained prefix*/).ToString(),
			"|",
			StairPart.Spec,
			"|",
			Math.Round(num).ToString((IFormatProvider)(object)CultureInfo.InvariantCulture),
			"|",
			string_1
		});
		return StairPart;
	}

	private StairPart f8ieovsYgxV(StairPartRole stairPartRole_0, string string_0, PartSolid partSolid_0, double double_12, double double_13, double double_14, string string_1 = "")
	{
		double num = Math.Max(double_13, double_14);
		double num2 = Math.Min(double_13, double_14);
		string text = string.Concat(new string[6]
		{
			"PL",
			LyGeo6YjeC6(double_12),
			"x",
			LyGeo6YjeC6(num2),
			"x",
			LyGeo6YjeC6(num)
		});
		StairPart StairPart = EfTeoDBrSs3(stairPartRole_0, PartKind.Plate, text, string_0, new PartSolid[1] { partSolid_0 });
		StairPart.ThicknessMm = double_12;
		StairPart.WidthMm = num2;
		StairPart.LengthMm = num;
		StairPart.MassKg = StairProfileSectionReader.yOlepVSxMkA(num, num2, double_12);
		StairPart.Signature = string.Concat(new string[5]
		{
			((object)stairPartRole_0/*cast due to .constrained prefix*/).ToString(),
			"|",
			text,
			"|",
			string_1
		});
		return StairPart;
	}

	private StairPart r8MeoB6uE9f(StairPartRole stairPartRole_0, string string_0, PartSolid partSolid_0, double double_12, System.Collections.Generic.IList<V2> ilist_0, string string_1 = "")
	{
		double num = Enumerable.Min<V2>((System.Collections.Generic.IEnumerable<V2>)ilist_0, _003C_003Ec._003C_003E9__23_0 ?? (_003C_003Ec._003C_003E9__23_0 = _003C_003Ec._003C_003E9._003CAddPolygonPlate_003Eb__23_0));
		double num2 = Enumerable.Max<V2>((System.Collections.Generic.IEnumerable<V2>)ilist_0, _003C_003Ec._003C_003E9__23_1 ?? (_003C_003Ec._003C_003E9__23_1 = _003C_003Ec._003C_003E9._003CAddPolygonPlate_003Eb__23_1));
		double num3 = Enumerable.Min<V2>((System.Collections.Generic.IEnumerable<V2>)ilist_0, _003C_003Ec._003C_003E9__23_2 ?? (_003C_003Ec._003C_003E9__23_2 = _003C_003Ec._003C_003E9._003CAddPolygonPlate_003Eb__23_2));
		double num4 = Enumerable.Max<V2>((System.Collections.Generic.IEnumerable<V2>)ilist_0, _003C_003Ec._003C_003E9__23_3 ?? (_003C_003Ec._003C_003E9__23_3 = _003C_003Ec._003C_003E9._003CAddPolygonPlate_003Eb__23_3));
		StairPart StairPart = f8ieovsYgxV(stairPartRole_0, string_0, partSolid_0, double_12, num4 - num3, num2 - num, string_1);
		double num5 = SteelStairSolidBuilder.EnueomWGrb7(ilist_0);
		StairPart.MassKg = num5 * double_12 * 1E-09 * 7850.0;
		StairPart.Signature = StairPart.Signature + "|A" + Math.Round(num5 / 100.0).ToString((IFormatProvider)(object)CultureInfo.InvariantCulture);
		return StairPart;
	}

	private List<StairPart> vvIeoGuHriq(StairJoint stairJoint_0, System.Collections.Generic.IEnumerable<V3> ienumerable_0, V3 v3_0, double double_12, double double_13, StairPartRole stairPartRole_0 = StairPartRole.Bolt)
	{
		List<StairPart> val = new List<StairPart>();
		SolidPrimitiveBuilder.Iy5TDxU5dOF(double_12, out var _, out var _, out var double_16);
		double num = V1seoQndsw3(double_13 + double_16 + Math.Max(3.0, double_12 * 0.4), 5.0);
		System.Collections.Generic.IEnumerator<V3> enumerator = ienumerable_0.GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				V3 current = enumerator.Current;
				StairPart StairPart = EfTeoDBrSs3(stairPartRole_0, PartKind.Bolt, "M" + LyGeo6YjeC6(double_12) + "x" + LyGeo6YjeC6(num), "Bu lông", (System.Collections.Generic.IEnumerable<PartSolid>)SteelStairSolidBuilder.Bolt(current, v3_0, double_12, double_13));
				StairPart.LengthMm = num;
				StairPart.MassKg = Math.PI * double_12 * double_12 / 4.0 * num * 1E-09 * 7850.0 * 1.35;
				StairPart.Signature = ((object)stairPartRole_0/*cast due to .constrained prefix*/).ToString() + "|" + StairPart.Spec;
				object obj;
				if (stairJoint_0 != null)
				{
					obj = stairJoint_0.Id;
					if (obj != null)
					{
						goto IL_010f;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
				goto IL_010f;
				IL_010f:
				StairPart.JointId = (string)obj;
				stairJoint_0?.PartIds.Add(StairPart.Id);
				val.Add(StairPart);
			}
			return val;
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	private StairJoint HwAeoh3pmRj(StairJointType stairJointType_0, string string_0, V3 v3_0, V3 v3_1, double double_12, string string_1, params StairPart[] parts)
	{
		StairJoint stairJoint = new StairJoint();
		int num = ++zw6ekklgpPK;
		stairJoint.Id = "J" + num.ToString("000", (IFormatProvider)(object)CultureInfo.InvariantCulture);
		stairJoint.Type = stairJointType_0;
		stairJoint.Description = string_0;
		stairJoint.Location = v3_0;
		stairJoint.ViewLook = v3_1.Normalize();
		stairJoint.ViewUp = V3.UnitZ;
		stairJoint.DetailRadiusMm = double_12;
		stairJoint.Signature = ((object)stairJointType_0/*cast due to .constrained prefix*/).ToString() + "|" + string_1;
		StairJoint stairJoint2 = stairJoint;
		System.Collections.Generic.IEnumerator<StairPart> enumerator = Enumerable.Where<StairPart>((System.Collections.Generic.IEnumerable<StairPart>)parts, _003C_003Ec._003C_003E9__25_0 ?? (_003C_003Ec._003C_003E9__25_0 = _003C_003Ec._003C_003E9._003CAddJoint_003Eb__25_0)).GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				StairPart current = enumerator.Current;
				stairJoint2.PartIds.Add(current.Id);
				if (string.IsNullOrEmpty(current.JointId))
				{
					current.JointId = stairJoint2.Id;
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
		YqBek4OYW1v.Joints.Add(stairJoint2);
		return stairJoint2;
	}

	private static double QI8eowPfetN(System.Collections.Generic.IEnumerable<PartSolid> ienumerable_0, V3 v3_0, V3 v3_1)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		double num = 1.7976931348623157E+308;
		double num2 = -1.7976931348623157E+308;
		System.Collections.Generic.IEnumerator<PartSolid> enumerator = ienumerable_0.GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				var enumerator2 = enumerator.Current.Faces.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						var enumerator3 = enumerator2.Current.Vertices.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								double num3 = V3.Dot(enumerator3.Current - v3_0, v3_1);
								if (!(num3 >= num))
								{
									num = num3;
								}
								if (num3 > num2)
								{
									num2 = num3;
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
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
		if (!(num2 <= num))
		{
			return num2 - num;
		}
		return 0.0;
	}

	private static double V1seoQndsw3(double double_12, double double_13)
	{
		return Math.Ceiling(double_12 / double_13) * double_13;
	}

	private static string LyGeo6YjeC6(double double_12)
	{
		if (!(Math.Abs(double_12 - Math.Round(double_12)) >= 0.05))
		{
			return Math.Round(double_12).ToString("0", (IFormatProvider)(object)CultureInfo.InvariantCulture);
		}
		return double_12.ToString("0.#", (IFormatProvider)(object)CultureInfo.InvariantCulture);
	}

	private double NtyeorcU5KW(StairLandingGeometry stairLandingGeometry_0)
	{
		return stairLandingGeometry_0.TopZ - NlMekd87UAo;
	}

	private double fyLeoXu3hw4(StairLandingGeometry stairLandingGeometry_0)
	{
		if (stairLandingGeometry_0.IsLeft)
		{
			return 0.0;
		}
		return JveekpIFcya;
	}

	private double Omieo0M1wpU(StairLandingGeometry stairLandingGeometry_0)
	{
		if (stairLandingGeometry_0.IsLeft)
		{
			return aYOekaUmMAP.LandingDepthMm;
		}
		return JveekpIFcya - aYOekaUmMAP.LandingDepthMm;
	}

	private static double wXMeo2iXnDn(StairLandingGeometry stairLandingGeometry_0)
	{
		if (stairLandingGeometry_0.IsLeft)
		{
			return 1.0;
		}
		return -1.0;
	}

	private void HjDeoffksjg()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		double basePlateThicknessMm = XsuekEy7K7o.BasePlateThicknessMm;
		List<StairLandingGeometry> val = Enumerable.ToList<StairLandingGeometry>(Enumerable.Where<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)hNJekK8v2o0.Landings, _003C_003Ec._003C_003E9__33_0 ?? (_003C_003Ec._003C_003E9__33_0 = _003C_003Ec._003C_003E9._003CBuildColumns_003Eb__33_0)));
		double num = ((val.Count <= 0) ? hNJekK8v2o0.TotalHeightMm : Enumerable.Max<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)val, (Func<StairLandingGeometry, double>)NtyeorcU5KW));
		double sectionHeightMm = F7dekAb98VX.SectionHeightMm;
		double sectionWidthMm = F7dekAb98VX.SectionWidthMm;
		double basePlateMarginMm = XsuekEy7K7o.BasePlateMarginMm;
		List<double> val2 = oHwekvwqUgh(basePlateThicknessMm, num);
		double num2 = Math.Max(10.0, XsuekEy7K7o.SplicePlateThicknessMm);
		bool flag = XsuekEy7K7o.FootKind == StairFootKind.ChemAnchors;
		double[] array = new double[2] { 0.0, JveekpIFcya };
		foreach (double num3 in array)
		{
			System.Collections.Generic.IEnumerator<double> enumerator = l0IekHYkniQ().GetEnumerator();
			try
			{
				while (((System.Collections.IEnumerator)enumerator).MoveNext())
				{
					double current = enumerator.Current;
					List<double> obj = new List<double>();
					obj.Add(basePlateThicknessMm);
					List<double> val3 = obj;
					var enumerator2 = val2.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							double current2 = enumerator2.Current;
							val3.Add(current2 - num2);
							val3.Add(current2 + num2);
						}
					}
					finally
					{
						((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
					}
					val3.Add(num);
					List<StairPart> val4 = new List<StairPart>();
					for (int j = 0; j + 1 < val3.Count; j += 2)
					{
						V3 v = new V3(num3, current, val3[j]);
						V3 v2 = new V3(num3, current, val3[j + 1]);
						PartSolid partSolid = SteelStairSolidBuilder.g44eoVptfPZ(MemberAxisFrame.Create(v, v2, V3.UnitX), F7dekAb98VX, 1.0, bool_0: false, 0.0, val3[j + 1] - val3[j]);
						string string_ = ((val2.Count != 0) ? ("Cột - đoạn " + (j / 2 + 1).ToString((IFormatProvider)(object)CultureInfo.InvariantCulture)) : "Cột");
						val4.Add(oB4eob6DpOR(StairPartRole.Column, F7dekAb98VX, string_, new PartSolid[1] { partSolid }, v, v2));
					}
					StairPart StairPart = val4[0];
					double num4 = sectionHeightMm / 2.0 + basePlateMarginMm;
					double num5 = sectionWidthMm / 2.0 + basePlateMarginMm;
					StairPart stairPart2 = f8ieovsYgxV(StairPartRole.BasePlate, "Bản đế cột", SteelStairSolidBuilder.Box(num3 - num4, current - num5, 0.0, num3 + num4, current + num5, basePlateThicknessMm), basePlateThicknessMm, 2.0 * num5, 2.0 * num4);
					StairJoint stairJoint = HwAeoh3pmRj(StairJointType.ColumnBase, (!flag) ? "Chân cột - bản đế + bu lông neo" : "Chân cột - bản đế + bu lông hóa chất vào móng/sàn BTCT", new V3(num3, current, 0.0), (current >= hNJekK8v2o0.TotalWidthMm / 2.0) ? (-V3.UnitY) : V3.UnitY, Math.Max(400.0, num4 + 200.0), string.Concat(new string[5]
					{
						StairPart.Spec,
						"|",
						stairPart2.Spec,
						"|",
						(!flag) ? "N" : "H"
					}), StairPart, stairPart2);
					double num6 = sectionHeightMm / 2.0 + basePlateMarginMm / 2.0;
					double num7 = sectionWidthMm / 2.0 + basePlateMarginMm / 2.0;
					List<V3> val5 = new List<V3>();
					double[] array2 = new double[2] { -1.0, 1.0 };
					foreach (double num8 in array2)
					{
						double[] array3 = new double[2] { -1.0, 1.0 };
						foreach (double num9 in array3)
						{
							val5.Add(new V3(num3 + num8 * num6, current + num9 * num7, basePlateThicknessMm));
						}
					}
					TXsekGeEdEf(stairJoint, (System.Collections.Generic.IEnumerable<V3>)val5, basePlateThicknessMm, XsuekEy7K7o.AnchorDiameterMm, XsuekEy7K7o.AnchorEmbedMm, flag);
					if (flag)
					{
						stairJoint.Note = string.Concat(new string[5]
						{
							"BU LÔNG HÓA CHẤT M",
							LyGeo6YjeC6(XsuekEy7K7o.AnchorDiameterMm),
							" NEO SÂU ",
							LyGeo6YjeC6(XsuekEy7K7o.AnchorEmbedMm),
							" - VỮA RÓT KHÔNG CO NGÓT DÀY 30 DƯỚI BẢN ĐẾ"
						});
					}
					for (int m = 0; m < val2.Count; m++)
					{
						N2CekBJBmsK(val4[m], val4[m + 1], num3, current, val2[m]);
					}
					double capPlateThicknessMm = XsuekEy7K7o.CapPlateThicknessMm;
					f8ieovsYgxV(StairPartRole.CapPlate, "Bản bịt đỉnh cột", SteelStairSolidBuilder.Box(num3 - sectionHeightMm / 2.0 - 10.0, current - sectionWidthMm / 2.0 - 10.0, num, num3 + sectionHeightMm / 2.0 + 10.0, current + sectionWidthMm / 2.0 + 10.0, num + capPlateThicknessMm), capPlateThicknessMm, sectionWidthMm + 20.0, sectionHeightMm + 20.0);
				}
			}
			finally
			{
				((System.IDisposable)enumerator)?.Dispose();
			}
		}
	}

	private PartSolid ojqeoIr6kR7(StairPlateGeometry stairPlateGeometry_0, ProfileDefinition profileDefinition_0, out double double_12)
	{
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		double num = ((stairPlateGeometry_0.FlightIndex % 2 == 0 != aYOekaUmMAP.StartOnLeft) ? (-1.0) : 1.0);
		double x = (stairPlateGeometry_0.MinX + stairPlateGeometry_0.MaxX) / 2.0;
		ProfileCurveLoopHelper.qRblnHgW8Vb(profileDefinition_0, aYOekaUmMAP.TreadProfileRotationDeg, aYOekaUmMAP.MirrorTreadProfile, out var _, out var _, out var double_15, out var double_16);
		double_12 = Math.Max(1.0, double_16 - double_15);
		double z = stairPlateGeometry_0.TopZ - double_16;
		double num2 = aYOekaUmMAP.TreadProfileRotationDeg * Math.PI / 180.0;
		double num3 = Math.Cos(num2);
		double num4 = Math.Sin(num2);
		double num5 = ((!aYOekaUmMAP.MirrorTreadProfile) ? 1.0 : (-1.0));
		List<ProfilePointMm> val = Enumerable.FirstOrDefault<List<ProfilePointMm>>((System.Collections.Generic.IEnumerable<List<ProfilePointMm>>)Enumerable.OrderByDescending<List<ProfilePointMm>, double>((System.Collections.Generic.IEnumerable<List<ProfilePointMm>>)ProfileCurveLoopHelper.AmTlnsHvqOl(profileDefinition_0), _003C_003Ec._003C_003E9__34_0 ?? (_003C_003Ec._003C_003E9__34_0 = _003C_003Ec._003C_003E9._003CBuildTreadProfile_003Eb__34_0)));
		if (val == null || val.Count < 3)
		{
			return new PartSolid();
		}
		List<V2> val2 = new List<V2>();
		var enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ProfilePointMm current = enumerator.Current;
				double num6 = num5 * current.Xmm;
				val2.Add(new V2(num * (num6 * num3 - current.Ymm * num4), num6 * num4 + current.Ymm * num3));
			}
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		return SolidPrimitiveBuilder.seOTDVidMBm(new PlaneFrame(new V3(x, 0.0, z), V3.UnitX, V3.UnitZ), (System.Collections.Generic.IList<V2>)val2, 0.0 - stairPlateGeometry_0.MaxY, 0.0 - stairPlateGeometry_0.MinY);
	}

	private void EWreoy8e3n6(StairLandingGeometry stairLandingGeometry_0)
	{
		double nlMekd87UAo = NlMekd87UAo;
		if (!(nlMekd87UAo > 0.0))
		{
			return;
		}
		double topZ = stairLandingGeometry_0.TopZ;
		double num = topZ - nlMekd87UAo;
		List<double[]> val = new List<double[]>();
		double num2 = 5.0;
		double sectionHeightMm = F7dekAb98VX.SectionHeightMm;
		double sectionWidthMm = F7dekAb98VX.SectionWidthMm;
		double num3 = fyLeoXu3hw4(stairLandingGeometry_0);
		System.Collections.Generic.IEnumerator<double> enumerator = l0IekHYkniQ().GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				double current = enumerator.Current;
				val.Add(new double[4]
				{
					num3 - sectionHeightMm / 2.0 - num2,
					current - sectionWidthMm / 2.0 - num2,
					num3 + sectionHeightMm / 2.0 + num2,
					current + sectionWidthMm / 2.0 + num2
				});
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
		List<double[]> val2 = default(List<double[]>);
		if (ngNeA30S6wC.TryGetValue(stairLandingGeometry_0.StationIndex, out val2))
		{
			val.AddRange((System.Collections.Generic.IEnumerable<double[]>)val2);
		}
		System.Collections.Generic.IEnumerator<StairPart> enumerator2 = Enumerable.Where<StairPart>((System.Collections.Generic.IEnumerable<StairPart>)YqBek4OYW1v.Parts, _003C_003Ec._003C_003E9__35_0 ?? (_003C_003Ec._003C_003E9__35_0 = _003C_003Ec._003C_003E9._003CBuildLandingPlate_003Eb__35_0)).GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator2).MoveNext())
			{
				enumerator2.Current.DOre4CeuLsG(out var v3_, out var v3_2);
				if (!(Math.Abs(v3_.Z - num) > 1.0))
				{
					val.Add(new double[4]
					{
						v3_.X - num2,
						v3_.Y - num2,
						v3_2.X + num2,
						v3_2.Y + num2
					});
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator2)?.Dispose();
		}
		List<V2> val3 = SteelStairSolidBuilder.ShpeoxyoBUt(stairLandingGeometry_0.MinX, stairLandingGeometry_0.MinY, stairLandingGeometry_0.MaxX, stairLandingGeometry_0.MaxY, (System.Collections.Generic.IList<double[]>)val);
		if (val3.Count >= 3)
		{
			PartSolid cguYPNTJXhq2BXiUG8vq_ = SolidPrimitiveBuilder.seOTDVidMBm(new PlaneFrame(new V3(0.0, 0.0, 0.0), V3.UnitX, V3.UnitY), (System.Collections.Generic.IList<V2>)val3, num, topZ);
			StairPart StairPart = r8MeoB6uE9f(StairPartRole.LandingPlate, "Tấm sàn chiếu nghỉ", cguYPNTJXhq2BXiUG8vq_, nlMekd87UAo, (System.Collections.Generic.IList<V2>)val3);
			StairPart.LandingIndex = stairLandingGeometry_0.StationIndex;
			StairPart.StoryIndex = stairLandingGeometry_0.StoryIndex;
		}
	}

	private void HJLeoSiSYM9()
	{
		double num = ((aYOekaUmMAP.RailingPostProfile != null) ? Math.Max(aYOekaUmMAP.RailingPostProfile.Width, aYOekaUmMAP.RailingPostProfile.Height) : aYOekaUmMAP.RailingBarSizeMm);
		double num2 = ((aYOekaUmMAP.HandrailProfile != null) ? Math.Max(aYOekaUmMAP.HandrailProfile.Width, aYOekaUmMAP.HandrailProfile.Height) : aYOekaUmMAP.RailingBarSizeMm);
		num = Math.Max(10.0, num);
		num2 = Math.Max(10.0, num2);
		List<V2> val = EFNeo8UDRjZ(aYOekaUmMAP.RailingPostProfile, aYOekaUmMAP.RailingPostProfileRotationDeg, aYOekaUmMAP.MirrorRailingPostProfile, num);
		List<V2> val2 = EFNeo8UDRjZ(aYOekaUmMAP.HandrailProfile, aYOekaUmMAP.HandrailProfileRotationDeg, aYOekaUmMAP.MirrorHandrailProfile, num2);
		ProfileDefinition railingPostProfile = aYOekaUmMAP.RailingPostProfile;
		object obj;
		if (railingPostProfile == null)
		{
			obj = null;
		}
		else
		{
			obj = railingPostProfile.Name;
			if (obj != null)
			{
				goto IL_00e1;
			}
		}
		obj = "SHS" + LyGeo6YjeC6(num) + "x" + LyGeo6YjeC6(num);
		goto IL_00e1;
		IL_00ff:
		object obj2;
		string text = (string)obj2;
		ProfileDefinition railingPostProfile2 = aYOekaUmMAP.RailingPostProfile;
		double num3 = ((railingPostProfile2 != null && railingPostProfile2.WeightKgM > 0.0) ? aYOekaUmMAP.RailingPostProfile.WeightKgM : (num * num * 0.3 * 1E-06 * 7850.0));
		ProfileDefinition handrailProfile = aYOekaUmMAP.HandrailProfile;
		double num4 = ((handrailProfile != null && handrailProfile.WeightKgM > 0.0) ? aYOekaUmMAP.HandrailProfile.WeightKgM : (num2 * num2 * 0.3 * 1E-06 * 7850.0));
		if (aYOekaUmMAP.HandrailProfile == null && XsuekEy7K7o.HandrailRoundTube)
		{
			_003C_003Ec__DisplayClass36_0 _003C_003Ec__DisplayClass36_ = new _003C_003Ec__DisplayClass36_0();
			_003C_003Ec__DisplayClass36_.omAJTdRgo2Q = Math.Max(20.0, XsuekEy7K7o.HandrailTubeDiameterMm);
			double num5 = Math.Max(1.0, XsuekEy7K7o.HandrailTubeThicknessMm);
			num2 = _003C_003Ec__DisplayClass36_.omAJTdRgo2Q;
			val2 = Enumerable.ToList<V2>(Enumerable.Select<int, V2>(Enumerable.Range(0, 16), (Func<int, V2>)_003C_003Ec__DisplayClass36_.UibJTYsXBhN));
			text = "Ø" + LyGeo6YjeC6(_003C_003Ec__DisplayClass36_.omAJTdRgo2Q) + "x" + LyGeo6YjeC6(num5);
			num4 = Math.PI * (_003C_003Ec__DisplayClass36_.omAJTdRgo2Q - num5) * num5 * 1E-06 * 7850.0;
		}
		HashSet<string> val3 = new HashSet<string>();
		System.Collections.Generic.IEnumerator<StairMemberLine> enumerator = Enumerable.Where<StairMemberLine>((System.Collections.Generic.IEnumerable<StairMemberLine>)hNJekK8v2o0.RailingMembers, _003C_003Ec._003C_003E9__36_1 ?? (_003C_003Ec._003C_003E9__36_1 = _003C_003Ec._003C_003E9._003CBuildRailing_003Eb__36_1)).GetEnumerator();
		string text3;
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				_003C_003Ec__DisplayClass36_1 _003C_003Ec__DisplayClass36_2 = new _003C_003Ec__DisplayClass36_1();
				_003C_003Ec__DisplayClass36_2.t0mJTzYdj6D = enumerator.Current;
				string text2 = string.Concat(new string[5]
				{
					Math.Round(_003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.Start.X).ToString(),
					"|",
					Math.Round(_003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.Start.Y).ToString(),
					"|",
					Math.Round(_003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.Start.Z).ToString()
				});
				if (!val3.Add(text2) || DTBekSE2Nl1(_003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.Start.X, _003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.Start.Y, _003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.FlightIndex))
				{
					continue;
				}
				V3 v3_ = eqsek88KJGG(_003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.Start.X, _003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.Start.Y, _003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.FlightIndex, num);
				if (v3_.Length <= 1E-06)
				{
					V3 v3_2 = new V3(_003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.Start.X, _003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.Start.Y, _003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.Start.Z);
					double z = _003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.End.Z - num2 / 2.0;
					bool flag;
					StairFlightGeometry stairFlightGeometry = ((!(flag = _003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.FlightIndex < 0)) ? Enumerable.FirstOrDefault<StairFlightGeometry>((System.Collections.Generic.IEnumerable<StairFlightGeometry>)hNJekK8v2o0.Flights, (Func<StairFlightGeometry, bool>)_003C_003Ec__DisplayClass36_2.gyIJTpMTV3U) : null);
					double num6 = ((stairFlightGeometry != null) ? gtoekDQyNw6(stairFlightGeometry) : 0.0);
					double z2 = ((!flag) ? (v3_2.Z - 80.0 - num6) : (v3_2.Z + XsuekEy7K7o.PostBasePlateThicknessMm));
					V3 v = new V3(v3_2.X, v3_2.Y, z2);
					V3 v2 = new V3(v3_2.X, v3_2.Y, z);
					MemberAxisFrame MemberAxisFrame = MemberAxisFrame.Create(v, v2, V3.UnitX);
					PartSolid partSolid = SolidPrimitiveBuilder.seOTDVidMBm(MemberAxisFrame.BGOe4FIcZe2(), (System.Collections.Generic.IList<V2>)val, 0.0, MemberAxisFrame.Length);
					if (!flag)
					{
						StairFlightGeometry stairFlightGeometry2 = Enumerable.FirstOrDefault<StairFlightGeometry>((System.Collections.Generic.IEnumerable<StairFlightGeometry>)hNJekK8v2o0.Flights, (Func<StairFlightGeometry, bool>)_003C_003Ec__DisplayClass36_2.a0dJTtwdbFY);
						if (stairFlightGeometry2 != null)
						{
							double num7 = stairFlightGeometry2.BottomZ + stairFlightGeometry2.ActualRiserMm;
							double num8 = stairFlightGeometry2.EndX - stairFlightGeometry2.StartX;
							double num9 = ((Math.Abs(num8) >= 1E-06) ? ((stairFlightGeometry2.TopZ - num7) / num8) : 0.0);
							V3 v3_3 = new V3(0.0 - num9, 0.0, 1.0);
							double z3 = num7 + num9 * (v3_2.X - stairFlightGeometry2.StartX) - num6;
							partSolid = SteelStairSolidBuilder.zK4eoMMBFHv(partSolid, new V3(v3_2.X, v3_2.Y, z3), v3_3);
						}
					}
					StairPart StairPart = EfTeoDBrSs3(StairPartRole.RailingPost, PartKind.Member, text3, "Trụ lan can", new PartSolid[1] { partSolid });
					StairPart.AxisStart = v;
					StairPart.AxisEnd = v2;
					StairPart.LengthMm = QI8eowPfetN((System.Collections.Generic.IEnumerable<PartSolid>)StairPart.Solids, v, V3.UnitZ);
					StairPart.MassKg = num3 * StairPart.LengthMm / 1000.0;
					StairPart.Signature = string.Concat(new string[5]
					{
						"Post|",
						text3,
						"|",
						Math.Round(StairPart.LengthMm).ToString(),
						flag ? "|L" : "|F"
					});
					StairPart.FlightIndex = _003C_003Ec__DisplayClass36_2.t0mJTzYdj6D.FlightIndex;
					if (flag)
					{
						double postBasePlateSizeMm = XsuekEy7K7o.PostBasePlateSizeMm;
						double postBasePlateThicknessMm = XsuekEy7K7o.PostBasePlateThicknessMm;
						StairPart stairPart2 = f8ieovsYgxV(StairPartRole.PostBasePlate, "Bản đế trụ lan can", SteelStairSolidBuilder.Box(v3_2.X - postBasePlateSizeMm / 2.0, v3_2.Y - postBasePlateSizeMm / 2.0, v3_2.Z, v3_2.X + postBasePlateSizeMm / 2.0, v3_2.Y + postBasePlateSizeMm / 2.0, v3_2.Z + postBasePlateThicknessMm), postBasePlateThicknessMm, postBasePlateSizeMm, postBasePlateSizeMm);
						HwAeoh3pmRj(StairJointType.PostBase, "Chân trụ lan can (bản đế hàn, liên kết sàn)", v3_2, V3.UnitY, 220.0, StairPart.Spec + "|" + stairPart2.Spec, StairPart, stairPart2);
					}
				}
				else
				{
					SddekuUwpBl(_003C_003Ec__DisplayClass36_2.t0mJTzYdj6D, v3_, num, num2, val, text3, num3);
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
		System.Collections.Generic.IEnumerator<List<StairMemberLine>> enumerator2 = yiqeoWL7FB3().GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator2).MoveNext())
			{
				List<StairMemberLine> current = enumerator2.Current;
				V3 v3 = new V3(current[0].Start.X, current[0].Start.Y, current[0].Start.Z);
				V3 v4 = new V3(current[current.Count - 1].End.X, current[current.Count - 1].End.Y, current[current.Count - 1].End.Z);
				if (!((v4 - v3).Length < 1.0) && !DTBekSE2Nl1(v3.X, v3.Y, current[0].FlightIndex))
				{
					v3 += eqsek88KJGG(v3.X, v3.Y, current[0].FlightIndex, num);
					v4 += eqsek88KJGG(v4.X, v4.Y, current[0].FlightIndex, num);
					MemberAxisFrame memberAxisFrame2 = MemberAxisFrame.Create(v3, v4, V3.UnitZ);
					PartSolid partSolid2 = SolidPrimitiveBuilder.seOTDVidMBm(memberAxisFrame2.BGOe4FIcZe2(), (System.Collections.Generic.IList<V2>)val2, (0.0 - num2) / 2.0, memberAxisFrame2.Length + num2 / 2.0);
					StairPart stairPart3 = EfTeoDBrSs3(StairPartRole.Handrail, PartKind.Member, text, "Tay vịn", new PartSolid[1] { partSolid2 });
					stairPart3.AxisStart = v3;
					stairPart3.AxisEnd = v4;
					stairPart3.LengthMm = memberAxisFrame2.Length + num2;
					stairPart3.MassKg = num4 * stairPart3.LengthMm / 1000.0;
					stairPart3.Signature = string.Concat(new string[6]
					{
						"Rail|",
						text,
						"|",
						Math.Round(stairPart3.LengthMm).ToString(),
						"|",
						Math.Round(Math.Abs(v4.Z - v3.Z)).ToString()
					});
					stairPart3.FlightIndex = current[0].FlightIndex;
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator2)?.Dispose();
		}
		vEXek21juQw(num, num2);
		if (XsuekEy7K7o.InnerRailingKind == StairInnerRailingKind.CenterPosts)
		{
			BopekOkxLDf(num, num2, val, val2, text3, text, num3, num4);
		}
		return;
		IL_00e1:
		text3 = (string)obj;
		ProfileDefinition handrailProfile2 = aYOekaUmMAP.HandrailProfile;
		if (handrailProfile2 != null)
		{
			obj2 = handrailProfile2.Name;
			if (obj2 != null)
			{
				goto IL_00ff;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "SHS" + LyGeo6YjeC6(num2) + "x" + LyGeo6YjeC6(num2);
		goto IL_00ff;
	}

	private System.Collections.Generic.IEnumerable<List<StairMemberLine>> yiqeoWL7FB3()
	{
		List<List<StairMemberLine>> val = new List<List<StairMemberLine>>();
		List<StairMemberLine> val2 = null;
		System.Collections.Generic.IEnumerator<StairMemberLine> enumerator = Enumerable.Where<StairMemberLine>((System.Collections.Generic.IEnumerable<StairMemberLine>)hNJekK8v2o0.RailingMembers, _003C_003Ec._003C_003E9__37_0 ?? (_003C_003Ec._003C_003E9__37_0 = _003C_003Ec._003C_003E9._003CHandrailChains_003Eb__37_0)).GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				StairMemberLine current = enumerator.Current;
				if (val2 != null)
				{
					StairMemberLine stairMemberLine = val2[val2.Count - 1];
					bool num = Dist(stairMemberLine.End, current.Start) < 0.5;
					V3 a = new V3(stairMemberLine.End.X - stairMemberLine.Start.X, stairMemberLine.End.Y - stairMemberLine.Start.Y, stairMemberLine.End.Z - stairMemberLine.Start.Z).Normalize();
					V3 b = new V3(current.End.X - current.Start.X, current.End.Y - current.Start.Y, current.End.Z - current.Start.Z).Normalize();
					if (num && V3.Dot(a, b) > 0.9999)
					{
						val2.Add(current);
						continue;
					}
				}
				List<StairMemberLine> obj = new List<StairMemberLine>();
				obj.Add(current);
				val2 = obj;
				val.Add(val2);
			}
			return (System.Collections.Generic.IEnumerable<List<StairMemberLine>>)val;
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	private static double Dist(SteelStairStairPoint3 a, SteelStairStairPoint3 b)
	{
		double num = a.X - b.X;
		double num2 = a.Y - b.Y;
		double num3 = a.Z - b.Z;
		return Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	private static List<V2> EFNeo8UDRjZ(ProfileDefinition profileDefinition_0, double double_12, bool bool_4, double double_13)
	{
		if (profileDefinition_0?.CurveLoops != null && profileDefinition_0.CurveLoops.Count > 0)
		{
			List<ProfilePointMm> val = Enumerable.FirstOrDefault<List<ProfilePointMm>>((System.Collections.Generic.IEnumerable<List<ProfilePointMm>>)Enumerable.OrderByDescending<List<ProfilePointMm>, double>((System.Collections.Generic.IEnumerable<List<ProfilePointMm>>)ProfileCurveLoopHelper.AmTlnsHvqOl(profileDefinition_0), _003C_003Ec._003C_003E9__39_0 ?? (_003C_003Ec._003C_003E9__39_0 = _003C_003Ec._003C_003E9._003CRailingOutline_003Eb__39_0)));
			if (val != null && val.Count >= 3)
			{
				_003C_003Ec__DisplayClass39_0 _003C_003Ec__DisplayClass39_ = new _003C_003Ec__DisplayClass39_0();
				double num = double_12 * Math.PI / 180.0;
				_003C_003Ec__DisplayClass39_.ku5J3HbZWxM = Math.Cos(num);
				_003C_003Ec__DisplayClass39_.tUNJ3UdWA3P = Math.Sin(num);
				_003C_003Ec__DisplayClass39_.m = ((!bool_4) ? 1.0 : (-1.0));
				_003C_003Ec__DisplayClass39_.ItJJ3n5ckvA = Enumerable.Average<ProfilePointMm>((System.Collections.Generic.IEnumerable<ProfilePointMm>)val, _003C_003Ec._003C_003E9__39_2 ?? (_003C_003Ec._003C_003E9__39_2 = _003C_003Ec._003C_003E9._003CRailingOutline_003Eb__39_2));
				_003C_003Ec__DisplayClass39_.ITxJ3sduycM = Enumerable.Average<ProfilePointMm>((System.Collections.Generic.IEnumerable<ProfilePointMm>)val, _003C_003Ec._003C_003E9__39_3 ?? (_003C_003Ec._003C_003E9__39_3 = _003C_003Ec._003C_003E9._003CRailingOutline_003Eb__39_3));
				return Enumerable.ToList<V2>(Enumerable.Select<ProfilePointMm, V2>((System.Collections.Generic.IEnumerable<ProfilePointMm>)val, (Func<ProfilePointMm, V2>)_003C_003Ec__DisplayClass39_.PDdJ3V7bfAe));
			}
		}
		double num2 = double_13 / 2.0;
		return SteelStairSolidBuilder.r9xeolAS6Cv(0.0 - num2, 0.0 - num2, num2, num2);
	}

	private void S37eo5CG2fM()
	{
		ULAeksGYdiR();
		nAPeAsvFnHV = Math.Max(2.0, XsuekEy7K7o.BentThicknessMm);
		B5SeAHHGUOl = Math.Max(0.0, XsuekEy7K7o.BentRadius(nAPeAsvFnHV));
		y8VeAUnj1lq = XsuekEy7K7o.FrameBeamKind != StairFrameBeamKind.Rolled;
		HFjeALvO5Xg = ((XsuekEy7K7o.FrameBeamKind != StairFrameBeamKind.BentC) ? SteelStairSolidBuilder.BentShape.LTop : SteelStairSolidBuilder.BentShape.C);
		PZWeACPmJ17 = ((!y8VeAUnj1lq || XsuekEy7K7o.FrameBentHeightMm <= 1.0) ? PHRekFZFTIU.SectionHeightMm : XsuekEy7K7o.FrameBentHeightMm);
		z79eAi7ac6f = ((!y8VeAUnj1lq || XsuekEy7K7o.FrameBentWidthMm <= 1.0) ? PHRekFZFTIU.SectionWidthMm : XsuekEy7K7o.FrameBentWidthMm);
		if (!y8VeAUnj1lq)
		{
			nkweAe57itg = PHRekFZFTIU;
		}
		else
		{
			z79eAi7ac6f = Math.Max(z79eAi7ac6f, nAPeAsvFnHV + B5SeAHHGUOl + 25.0);
			PZWeACPmJ17 = Math.Max(PZWeACPmJ17, 2.0 * (nAPeAsvFnHV + B5SeAHHGUOl) + 60.0);
			nkweAe57itg = yHweouUMJeJ((XsuekEy7K7o.FrameBeamKind != StairFrameBeamKind.BentC) ? "L" : "C", PZWeACPmJ17, z79eAi7ac6f, nAPeAsvFnHV);
		}
		p7ceAlXVb1J = XsuekEy7K7o.SupportBeamKind == StairSupportBeamKind.BentL;
		SiueAMP6iXL = ((XsuekEy7K7o.SupportBentHeightMm <= 1.0) ? (PZWeACPmJ17 + nAPeAsvFnHV) : XsuekEy7K7o.SupportBentHeightMm);
		CWoeA9cy1Ko = Math.Max(nAPeAsvFnHV + B5SeAHHGUOl + 40.0, XsuekEy7K7o.SupportBentWidthMm);
		zHbeAxNJNSf = ((!p7ceAlXVb1J) ? PHRekFZFTIU : yHweouUMJeJ("L", SiueAMP6iXL, CWoeA9cy1Ko, nAPeAsvFnHV));
	}

	private static SteelStairProfileReference yHweouUMJeJ(string string_0, double double_12, double double_13, double double_14)
	{
		SteelStairProfileReference steelStairProfileReference = new SteelStairProfileReference();
		steelStairProfileReference.TypeName = string.Concat(new string[7]
		{
			string_0,
			" chấn ",
			LyGeo6YjeC6(double_12),
			"x",
			LyGeo6YjeC6(double_13),
			"x",
			LyGeo6YjeC6(double_14)
		});
		steelStairProfileReference.SectionKind = ((!(string_0 == "C")) ? SteelStairSectionKind.Angle : SteelStairSectionKind.Channel);
		steelStairProfileReference.SectionHeightMm = double_12;
		steelStairProfileReference.SectionWidthMm = double_13;
		steelStairProfileReference.WebThicknessMm = double_14;
		steelStairProfileReference.FlangeThicknessMm = double_14;
		return steelStairProfileReference;
	}

	private BjAW7eJcRqw9KcacCPfL Yrxeo1F6Wdl(StairPart stairPart_0, double double_12, double double_13, double double_14, double double_15 = 0.0)
	{
		double sectionHeightMm = PHRekFZFTIU.SectionHeightMm;
		double sectionWidthMm = PHRekFZFTIU.SectionWidthMm;
		double webThicknessMm = PHRekFZFTIU.WebThicknessMm;
		double flangeThicknessMm = PHRekFZFTIU.FlangeThicknessMm;
		double fitGapMm = XsuekEy7K7o.FitGapMm;
		BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL = new BjAW7eJcRqw9KcacCPfL
		{
			Part = stairPart_0,
			Normal = new V3(double_14, 0.0, 0.0),
			DG2JcDn7RK9 = double_14 * double_12 + webThicknessMm / 2.0,
			uRUJcb7q1C9 = double_14 * double_12 + sectionWidthMm / 2.0,
			DrrJcvyFfox = webThicknessMm,
			Top = double_13,
			Bottom = double_13 - sectionHeightMm,
			HdmJchf3lg2 = double_13 - flangeThicknessMm - fitGapMm,
			KMGJcwsO79s = double_13 - sectionHeightMm + flangeThicknessMm + fitGapMm,
			jEEJcBp0fNt = double_13 - sectionHeightMm + flangeThicknessMm + fitGapMm,
			h0MJcGj6j0B = double_13 - flangeThicknessMm - fitGapMm,
			Label = "bụng dầm"
		};
		bool num = PHRekFZFTIU.SectionKind == SteelStairSectionKind.Channel && Math.Abs(double_15) > 0.5;
		bool flag = PHRekFZFTIU.SectionKind == SteelStairSectionKind.Hollow || PHRekFZFTIU.SectionKind == SteelStairSectionKind.Rectangle;
		if (num)
		{
			if (Math.Sign(double_15) != Math.Sign(double_14))
			{
				bjAW7eJcRqw9KcacCPfL.DG2JcDn7RK9 = (bjAW7eJcRqw9KcacCPfL.uRUJcb7q1C9 = double_14 * double_12 + sectionWidthMm / 2.0);
				bjAW7eJcRqw9KcacCPfL.jEEJcBp0fNt = double_13 - sectionHeightMm + fitGapMm;
				bjAW7eJcRqw9KcacCPfL.h0MJcGj6j0B = double_13 - fitGapMm;
				bjAW7eJcRqw9KcacCPfL.HdmJchf3lg2 = 1000000000.0;
				bjAW7eJcRqw9KcacCPfL.KMGJcwsO79s = -1000000000.0;
			}
			else
			{
				bjAW7eJcRqw9KcacCPfL.DG2JcDn7RK9 = double_14 * double_12 - (sectionWidthMm / 2.0 - webThicknessMm);
				bjAW7eJcRqw9KcacCPfL.uRUJcb7q1C9 = double_14 * double_12 + sectionWidthMm / 2.0;
			}
		}
		else if (flag)
		{
			bjAW7eJcRqw9KcacCPfL.DG2JcDn7RK9 = (bjAW7eJcRqw9KcacCPfL.uRUJcb7q1C9 = double_14 * double_12 + sectionWidthMm / 2.0);
			bjAW7eJcRqw9KcacCPfL.jEEJcBp0fNt = double_13 - sectionHeightMm + fitGapMm;
			bjAW7eJcRqw9KcacCPfL.h0MJcGj6j0B = double_13 - fitGapMm;
			bjAW7eJcRqw9KcacCPfL.HdmJchf3lg2 = 1000000000.0;
			bjAW7eJcRqw9KcacCPfL.KMGJcwsO79s = -1000000000.0;
			bjAW7eJcRqw9KcacCPfL.DrrJcvyFfox = ((PHRekFZFTIU.SectionKind != SteelStairSectionKind.Hollow) ? Math.Min(20.0, sectionWidthMm / 2.0) : webThicknessMm);
			bjAW7eJcRqw9KcacCPfL.Label = "mặt dầm";
		}
		return bjAW7eJcRqw9KcacCPfL;
	}

	private BjAW7eJcRqw9KcacCPfL HJaeo76Kcjx(StairPart stairPart_0, double double_12, double double_13, double double_14)
	{
		double fitGapMm = XsuekEy7K7o.FitGapMm;
		bool flag = HFjeALvO5Xg == SteelStairSolidBuilder.BentShape.C;
		BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL = new BjAW7eJcRqw9KcacCPfL
		{
			Part = stairPart_0,
			Normal = new V3(double_14, 0.0, 0.0),
			DrrJcvyFfox = nAPeAsvFnHV,
			Top = double_13,
			Bottom = double_13 - PZWeACPmJ17,
			HdmJchf3lg2 = double_13 - nAPeAsvFnHV - B5SeAHHGUOl - fitGapMm,
			KMGJcwsO79s = ((!flag) ? (-1000000000.0) : (double_13 - PZWeACPmJ17 + nAPeAsvFnHV + B5SeAHHGUOl + fitGapMm)),
			Label = "dầm chấn"
		};
		bjAW7eJcRqw9KcacCPfL.DG2JcDn7RK9 = double_14 * (double_12 - double_14 * z79eAi7ac6f / 2.0 + double_14 * nAPeAsvFnHV);
		bjAW7eJcRqw9KcacCPfL.uRUJcb7q1C9 = double_14 * (double_12 + double_14 * z79eAi7ac6f / 2.0);
		bjAW7eJcRqw9KcacCPfL.h0MJcGj6j0B = bjAW7eJcRqw9KcacCPfL.HdmJchf3lg2;
		bjAW7eJcRqw9KcacCPfL.jEEJcBp0fNt = ((!flag) ? (double_13 - PZWeACPmJ17 + fitGapMm) : bjAW7eJcRqw9KcacCPfL.KMGJcwsO79s);
		return bjAW7eJcRqw9KcacCPfL;
	}

	private double EndOffset()
	{
		if (XsuekEy7K7o.FrameEndKind != StairFrameEndKind.EndPlate)
		{
			return XsuekEy7K7o.FitGapMm;
		}
		return XsuekEy7K7o.EndPlateThicknessMm;
	}

	private double EndOffset(BjAW7eJcRqw9KcacCPfL face)
	{
		if (face != null && face.HOGJc2YJ9yh)
		{
			return XsuekEy7K7o.WallPlateThicknessMm;
		}
		return EndOffset();
	}

	private double JX8eoOuf8X3(BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0, double double_12)
	{
		double num = bjAW7eJcRqw9KcacCPfL_0.uRUJcb7q1C9 + XsuekEy7K7o.FitGapMm - (bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + double_12);
		if (bjAW7eJcRqw9KcacCPfL_0.uRUJcb7q1C9 <= bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + 0.5 || num <= 0.5)
		{
			return 0.0;
		}
		return num;
	}

	private PaeaPAJcfjHZrob1DHVZ jAyeoqNDDom(StairPartRole stairPartRole_0, string string_0, double double_12, double double_13, BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0, BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_1, V3 v3_0)
	{
		double num = EndOffset(bjAW7eJcRqw9KcacCPfL_0);
		double num2 = EndOffset(bjAW7eJcRqw9KcacCPfL_1);
		double x = (bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + num) * bjAW7eJcRqw9KcacCPfL_0.Normal.X;
		double x2 = (bjAW7eJcRqw9KcacCPfL_1.DG2JcDn7RK9 + num2) * bjAW7eJcRqw9KcacCPfL_1.Normal.X;
		return KVZeog1507O(stairPartRole_0, string_0, new V3(x, double_12, double_13), new V3(x2, double_12, double_13), y8VeAUnj1lq, HFjeALvO5Xg, PZWeACPmJ17, z79eAi7ac6f, nkweAe57itg, v3_0, JX8eoOuf8X3(bjAW7eJcRqw9KcacCPfL_0, num), JX8eoOuf8X3(bjAW7eJcRqw9KcacCPfL_1, num2), string.Empty);
	}

	private PaeaPAJcfjHZrob1DHVZ KVZeog1507O(StairPartRole stairPartRole_0, string string_0, V3 v3_0, V3 v3_1, bool bool_4, SteelStairSolidBuilder.BentShape bentShape_1, double double_12, double double_13, SteelStairProfileReference steelStairProfileReference_5, V3 v3_2, double double_14, double double_15, string string_1)
	{
		MemberAxisFrame MemberAxisFrame = MemberAxisFrame.Create(v3_0, v3_1, V3.UnitZ);
		double num = SteelStairSolidBuilder.afMe4tVOKpm(MemberAxisFrame, v3_2);
		List<PartSolid> ienumerable_;
		if (!bool_4)
		{
			if (!(double_14 <= 0.5) || !(double_15 <= 0.5))
			{
				ienumerable_ = SteelStairSolidBuilder.yOfeosM9Wx7(MemberAxisFrame, steelStairProfileReference_5, num, 0.0, MemberAxisFrame.Length, double_14, double_15);
			}
			else
			{
				List<PartSolid> obj = new List<PartSolid>();
				obj.Add(SteelStairSolidBuilder.g44eoVptfPZ(MemberAxisFrame, steelStairProfileReference_5, num, bool_0: true, 0.0, MemberAxisFrame.Length));
				ienumerable_ = obj;
			}
		}
		else
		{
			ienumerable_ = SteelStairSolidBuilder.VkWeoCRxXna(MemberAxisFrame, bentShape_1, double_12, double_13, nAPeAsvFnHV, B5SeAHHGUOl, num, 0.0, MemberAxisFrame.Length, double_14, double_15);
		}
		string string_2 = string_1 + ((double_14 <= 0.5) ? string.Empty : ("C" + Math.Round(double_14))) + ((double_15 <= 0.5) ? string.Empty : ("C" + Math.Round(double_15)));
		StairPart part = oB4eob6DpOR(stairPartRole_0, steelStairProfileReference_5, string_0, (System.Collections.Generic.IEnumerable<PartSolid>)ienumerable_, v3_0, v3_1, string_2);
		return new PaeaPAJcfjHZrob1DHVZ
		{
			Part = part,
			Frame = MemberAxisFrame,
			OB0JcIC67oS = bool_4,
			Shape = bentShape_1,
			MFcJcyQb1Uc = num,
			H = double_12,
			B = double_13,
			T = (bool_4 ? nAPeAsvFnHV : Math.Max(1.0, steelStairProfileReference_5.WebThicknessMm)),
			Tf = (bool_4 ? nAPeAsvFnHV : Math.Max(1.0, steelStairProfileReference_5.FlangeThicknessMm)),
			Top = v3_0.Z,
			Profile = steelStairProfileReference_5
		};
	}

	private void slJeoa9SiUG(PaeaPAJcfjHZrob1DHVZ paeaPAJcfjHZrob1DHVZ_0, out double double_12, out double double_13, out double double_14, out double double_15, out double double_16)
	{
		double fitGapMm = XsuekEy7K7o.FitGapMm;
		if (paeaPAJcfjHZrob1DHVZ_0.OB0JcIC67oS || paeaPAJcfjHZrob1DHVZ_0.Profile.SectionKind == SteelStairSectionKind.Channel)
		{
			double num = (0.0 - paeaPAJcfjHZrob1DHVZ_0.B) / 2.0 * paeaPAJcfjHZrob1DHVZ_0.MFcJcyQb1Uc;
			double_14 = paeaPAJcfjHZrob1DHVZ_0.T;
			double_12 = num + paeaPAJcfjHZrob1DHVZ_0.MFcJcyQb1Uc * double_14;
			double_13 = paeaPAJcfjHZrob1DHVZ_0.MFcJcyQb1Uc;
		}
		else
		{
			double_14 = paeaPAJcfjHZrob1DHVZ_0.T;
			double_12 = double_14 / 2.0;
			double_13 = 1.0;
		}
		if (paeaPAJcfjHZrob1DHVZ_0.OB0JcIC67oS)
		{
			bool flag = paeaPAJcfjHZrob1DHVZ_0.Shape == SteelStairSolidBuilder.BentShape.LTop || paeaPAJcfjHZrob1DHVZ_0.Shape == SteelStairSolidBuilder.BentShape.C;
			bool flag2 = paeaPAJcfjHZrob1DHVZ_0.Shape == SteelStairSolidBuilder.BentShape.LBottom || paeaPAJcfjHZrob1DHVZ_0.Shape == SteelStairSolidBuilder.BentShape.C;
			double_16 = paeaPAJcfjHZrob1DHVZ_0.Top - ((!flag) ? 0.0 : (paeaPAJcfjHZrob1DHVZ_0.T + B5SeAHHGUOl)) - fitGapMm;
			double_15 = paeaPAJcfjHZrob1DHVZ_0.Top - paeaPAJcfjHZrob1DHVZ_0.H + ((!flag2) ? 0.0 : (paeaPAJcfjHZrob1DHVZ_0.T + B5SeAHHGUOl)) + fitGapMm;
		}
		else
		{
			double_16 = paeaPAJcfjHZrob1DHVZ_0.Top - paeaPAJcfjHZrob1DHVZ_0.Tf - fitGapMm;
			double_15 = paeaPAJcfjHZrob1DHVZ_0.Top - paeaPAJcfjHZrob1DHVZ_0.H + paeaPAJcfjHZrob1DHVZ_0.Tf + fitGapMm;
		}
	}

	private void vGTeoK6fCOY(PaeaPAJcfjHZrob1DHVZ paeaPAJcfjHZrob1DHVZ_0, bool bool_4, BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0, StairJointType stairJointType_0, V3 v3_0, int int_2)
	{
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		if (paeaPAJcfjHZrob1DHVZ_0 == null || bjAW7eJcRqw9KcacCPfL_0 == null)
		{
			return;
		}
		if (bjAW7eJcRqw9KcacCPfL_0.HOGJc2YJ9yh)
		{
			Gqqek3MQRkC(paeaPAJcfjHZrob1DHVZ_0, bool_4, bjAW7eJcRqw9KcacCPfL_0, v3_0, int_2);
			return;
		}
		double boltEdgeMm = XsuekEy7K7o.BoltEdgeMm;
		double num = XsuekEy7K7o.BoltGaugeMm / 2.0;
		_ = XsuekEy7K7o.BoltDiameterMm;
		V3 v = paeaPAJcfjHZrob1DHVZ_0.End(bool_4);
		V3 u = paeaPAJcfjHZrob1DHVZ_0.Frame.U;
		slJeoa9SiUG(paeaPAJcfjHZrob1DHVZ_0, out var double_, out var double_2, out var double_3, out var double_4, out var double_5);
		double num2 = Math.Max(double_4, bjAW7eJcRqw9KcacCPfL_0.jEEJcBp0fNt);
		double num3 = Math.Min(double_5, bjAW7eJcRqw9KcacCPfL_0.h0MJcGj6j0B);
		if (num3 - num2 < 40.0)
		{
			double num4 = (num2 + num3) / 2.0;
			num2 = num4 - 20.0;
			num3 = num4 + 20.0;
		}
		List<StairPart> obj = new List<StairPart>();
		obj.Add(paeaPAJcfjHZrob1DHVZ_0.Part);
		List<StairPart> val = obj;
		if (bjAW7eJcRqw9KcacCPfL_0.Part != null)
		{
			val.Add(bjAW7eJcRqw9KcacCPfL_0.Part);
		}
		List<ValueTuple<V3, V3, double>> val2 = new List<ValueTuple<V3, V3, double>>();
		string text;
		string text2;
		string text3;
		if (XsuekEy7K7o.FrameEndKind == StairFrameEndKind.EndPlate)
		{
			double endPlateThicknessMm = XsuekEy7K7o.EndPlateThicknessMm;
			bool num5 = bjAW7eJcRqw9KcacCPfL_0.YQiJc0STAhK > 0.0;
			double num6 = ((!num5) ? (XsuekEy7K7o.BoltGaugeMm + 2.0 * boltEdgeMm) : Math.Min(bjAW7eJcRqw9KcacCPfL_0.YQiJc0STAhK, paeaPAJcfjHZrob1DHVZ_0.B + 40.0));
			double num7 = (num5 ? (paeaPAJcfjHZrob1DHVZ_0.Top - paeaPAJcfjHZrob1DHVZ_0.H) : num2);
			double num8 = ((!num5) ? num3 : paeaPAJcfjHZrob1DHVZ_0.Top);
			V3 center = bjAW7eJcRqw9KcacCPfL_0.hgiJcJLROBA(new V3(v.X, v.Y, (num7 + num8) / 2.0), bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + endPlateThicknessMm / 2.0);
			StairPart StairPart = f8ieovsYgxV(StairPartRole.EndPlate, "Bản mã đầu dầm", SteelStairSolidBuilder.Plate(center, u, V3.UnitZ, num6, num8 - num7, (0.0 - endPlateThicknessMm) / 2.0, endPlateThicknessMm / 2.0), endPlateThicknessMm, num6, num8 - num7);
			val.Add(StairPart);
			double[] array = ((num5 && !paeaPAJcfjHZrob1DHVZ_0.OB0JcIC67oS) ? new double[2]
			{
				paeaPAJcfjHZrob1DHVZ_0.Top - paeaPAJcfjHZrob1DHVZ_0.Tf - boltEdgeMm,
				paeaPAJcfjHZrob1DHVZ_0.Top - paeaPAJcfjHZrob1DHVZ_0.H + paeaPAJcfjHZrob1DHVZ_0.Tf + boltEdgeMm
			} : BoltRows(num7, num8, boltEdgeMm));
			foreach (double z in array)
			{
				double[] array2 = new double[2] { -1.0, 1.0 };
				foreach (double num9 in array2)
				{
					val2.Add(new ValueTuple<V3, V3, double>(bjAW7eJcRqw9KcacCPfL_0.hgiJcJLROBA(new V3(v.X, v.Y, z) + u * (num9 * num), bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + endPlateThicknessMm), -bjAW7eJcRqw9KcacCPfL_0.Normal, endPlateThicknessMm + bjAW7eJcRqw9KcacCPfL_0.DrrJcvyFfox));
				}
			}
			text = "bản mã đầu";
			text2 = "BẢN MÃ HÀN ĐẦU DẦM h=6";
			text3 = StairPart.Spec;
		}
		else
		{
			double double_6;
			double double_7;
			StairPart stairPart2 = CbveoEfkYW9(bjAW7eJcRqw9KcacCPfL_0, v + u * double_, u * double_2, num2, num3, out double_6, out double_7);
			val.Add(stairPart2);
			double bentCleatThicknessMm = XsuekEy7K7o.BentCleatThicknessMm;
			double double_8 = bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + Math.Max(XsuekEy7K7o.FitGapMm + boltEdgeMm, double_6 - boltEdgeMm);
			double num10 = Math.Max(double_3 + boltEdgeMm, double_7 * 0.55);
			V3 v2 = u * double_2;
			V3 v3 = v + u * double_;
			double[] array = BoltRows(num2, num3, boltEdgeMm);
			foreach (double z2 in array)
			{
				V3 v4 = new V3(v3.X, v3.Y, z2);
				val2.Add(new ValueTuple<V3, V3, double>(bjAW7eJcRqw9KcacCPfL_0.hgiJcJLROBA(v4, double_8) + v2 * bentCleatThicknessMm, -v2, bentCleatThicknessMm + double_3));
				val2.Add(new ValueTuple<V3, V3, double>(bjAW7eJcRqw9KcacCPfL_0.hgiJcJLROBA(v4 + v2 * num10, bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + bentCleatThicknessMm), -bjAW7eJcRqw9KcacCPfL_0.Normal, bentCleatThicknessMm + bjAW7eJcRqw9KcacCPfL_0.DrrJcvyFfox));
			}
			text = "ke L gập";
			text2 = "KE L GẬP BẮT BU LÔNG";
			text3 = stairPart2.Spec + "|" + Math.Round(stairPart2.LengthMm);
		}
		if (bjAW7eJcRqw9KcacCPfL_0.d3RJcQkwmdD && Math.Abs(paeaPAJcfjHZrob1DHVZ_0.Top - paeaPAJcfjHZrob1DHVZ_0.H - bjAW7eJcRqw9KcacCPfL_0.F3dJc6Uf20n) < 1.0)
		{
			if (!paeaPAJcfjHZrob1DHVZ_0.OB0JcIC67oS || paeaPAJcfjHZrob1DHVZ_0.Shape == SteelStairSolidBuilder.BentShape.C)
			{
				double double_9 = (bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + XsuekEy7K7o.FitGapMm + bjAW7eJcRqw9KcacCPfL_0.f97JcXnY3sb) / 2.0;
				double[] array = ((paeaPAJcfjHZrob1DHVZ_0.OB0JcIC67oS || paeaPAJcfjHZrob1DHVZ_0.Profile.SectionKind == SteelStairSectionKind.Channel) ? new double[1] { paeaPAJcfjHZrob1DHVZ_0.MFcJcyQb1Uc * (paeaPAJcfjHZrob1DHVZ_0.T / 2.0 + 5.0) } : new double[2]
				{
					(0.0 - num) * 0.8,
					num * 0.8
				});
				foreach (double num11 in array)
				{
					val2.Add(new ValueTuple<V3, V3, double>(bjAW7eJcRqw9KcacCPfL_0.hgiJcJLROBA(new V3(v.X, v.Y, bjAW7eJcRqw9KcacCPfL_0.F3dJc6Uf20n - bjAW7eJcRqw9KcacCPfL_0.Q87JcreZfvX) + u * num11, double_9), V3.UnitZ, bjAW7eJcRqw9KcacCPfL_0.Q87JcreZfvX + paeaPAJcfjHZrob1DHVZ_0.Tf));
				}
			}
			text += " + tựa gối L";
			text2 += " - DẦM TỰA GỐI L";
		}
		string text4 = ((paeaPAJcfjHZrob1DHVZ_0.Part.Role == StairPartRole.Stringer) ? "Xương thang" : ((stairJointType_0 == StairJointType.BeamToBeam) ? "Dầm khung" : ((paeaPAJcfjHZrob1DHVZ_0.Part.Role == StairPartRole.EdgeBeam) ? "Dầm biên" : "Dầm ngang")));
		V3 v3_1 = bjAW7eJcRqw9KcacCPfL_0.hgiJcJLROBA(new V3(v.X, v.Y, (num2 + num3) / 2.0), bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9);
		StairJoint stairJoint = HwAeoh3pmRj(stairJointType_0, string.Concat(new string[6] { text4, " - ", bjAW7eJcRqw9KcacCPfL_0.Label, " (", text, ")" }), v3_1, v3_0, Math.Max(320.0, paeaPAJcfjHZrob1DHVZ_0.H + 160.0), string.Concat(new string[7]
		{
			paeaPAJcfjHZrob1DHVZ_0.Part.Spec,
			"|",
			bjAW7eJcRqw9KcacCPfL_0.Label,
			"|",
			text,
			"|",
			text3
		}), val.ToArray());
		stairJoint.LandingIndex = int_2;
		stairJoint.Note = text2;
		var enumerator = val2.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ValueTuple<V3, V3, double> current = enumerator.Current;
				vvIeoGuHriq(stairJoint, new V3[1] { current.Item1 }, current.Item2, XsuekEy7K7o.BoltDiameterMm, current.Item3);
			}
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	private static double[] BoltRows(double z0, double z1, double edge)
	{
		double num = Math.Min(z0, z1);
		double num2 = Math.Max(z0, z1);
		if (num2 - num < 2.0 * edge + 40.0)
		{
			return new double[1] { (num + num2) / 2.0 };
		}
		return new double[2]
		{
			num2 - edge,
			num + edge
		};
	}

	private StairPart CbveoEfkYW9(BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0, V3 v3_0, V3 v3_1, double double_12, double double_13, out double double_14, out double double_15)
	{
		double num = Math.Max(3.0, XsuekEy7K7o.BentCleatThicknessMm);
		double_14 = Math.Max(2.0 * num + 30.0, XsuekEy7K7o.BentCleatLegMm);
		double_15 = double_14;
		double double_16 = XsuekEy7K7o.BentRadius(num);
		V3 v3_2 = bjAW7eJcRqw9KcacCPfL_0.hgiJcJLROBA(new V3(v3_0.X, v3_0.Y, 0.0), bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9);
		List<bool> list_2;
		List<V2> list_ = SteelStairSolidBuilder.YD1eoiGFfNw(double_14, double_15, num, double_16, out list_2);
		PlaneFrame gLyLilTJsDWwSNMTopQU_ = new PlaneFrame(v3_2, bjAW7eJcRqw9KcacCPfL_0.Normal, v3_1.Normalize());
		double num2 = ((V3.Cross(bjAW7eJcRqw9KcacCPfL_0.Normal, v3_1.Normalize()).Z < 0.0) ? (-1.0) : 1.0);
		PartSolid partSolid = SteelStairSolidBuilder.GLZeoUxURno(gLyLilTJsDWwSNMTopQU_, list_, list_2, num2 * double_12, num2 * double_13);
		double num3 = Math.Abs(double_13 - double_12);
		StairPart StairPart = EfTeoDBrSs3(StairPartRole.BentCleat, PartKind.Plate, string.Concat(new string[6]
		{
			"L chấn ",
			LyGeo6YjeC6(double_14),
			"x",
			LyGeo6YjeC6(double_15),
			"x",
			LyGeo6YjeC6(num)
		}), "Ke L gập", new PartSolid[1] { partSolid });
		StairPart.LengthMm = num3;
		StairPart.WidthMm = double_14 + double_15;
		StairPart.ThicknessMm = num;
		StairPart.MassKg = (double_14 + double_15 - num) * num * num3 * 1E-09 * 7850.0;
		StairPart.Signature = "Cleat|" + StairPart.Spec + "|" + Math.Round(num3);
		return StairPart;
	}

	private void trJeo4Obfi5(StairFlightGeometry stairFlightGeometry_0, bool bool_4)
	{
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Expected O, but got Unknown
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass69_0 _003C_003Ec__DisplayClass69_ = new _003C_003Ec__DisplayClass69_0();
		_003C_003Ec__DisplayClass69_.Cg0J3MbFM0n = stairFlightGeometry_0;
		_003C_003Ec__DisplayClass69_.HJFJ39WJZQk = this;
		_003C_003Ec__DisplayClass69_.dlIJ3mNWSV1 = (bool_4 ? _003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.StringerYA : _003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.StringerYB);
		double num = (bool_4 ? 1.0 : (-1.0));
		_003C_003Ec__DisplayClass69_.wllJ3jjG47k = _003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.Direction;
		double num2 = gtoekDQyNw6(_003C_003Ec__DisplayClass69_.Cg0J3MbFM0n);
		_003C_003Ec__DisplayClass69_.ymkJ3lOvuKc = _003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.BottomZ + _003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.ActualRiserMm - num2;
		double num3 = _003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.TopZ - num2;
		double num4 = _003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.EndX - _003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.StartX;
		_003C_003Ec__DisplayClass69_.k = ((Math.Abs(num4) >= 1E-06) ? ((num3 - _003C_003Ec__DisplayClass69_.ymkJ3lOvuKc) / num4) : 0.0);
		V3 v = new V3(_003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.StartX, _003C_003Ec__DisplayClass69_.dlIJ3mNWSV1, _003C_003Ec__DisplayClass69_.ymkJ3lOvuKc);
		V3 v2 = new V3(_003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.EndX, _003C_003Ec__DisplayClass69_.dlIJ3mNWSV1, num3);
		V3 v3 = (v2 - v).Normalize();
		double num5 = 800.0;
		V3 start = v - v3 * num5;
		V3 end = v2 + v3 * num5;
		MemberAxisFrame nMXJ29e4oT6q5NI3450r_ = MemberAxisFrame.Create(start, end, V3.UnitZ);
		double num6 = SteelStairSolidBuilder.afMe4tVOKpm(nMXJ29e4oT6q5NI3450r_, new V3(0.0, 0.0 - num, 0.0));
		PartSolid partSolid = SteelStairSolidBuilder.g44eoVptfPZ(nMXJ29e4oT6q5NI3450r_, Td7ekYK9j9V, num6, bool_0: true, 0.0, nMXJ29e4oT6q5NI3450r_.Length);
		double sectionHeightMm = Td7ekYK9j9V.SectionHeightMm;
		double sectionWidthMm = Td7ekYK9j9V.SectionWidthMm;
		double num7 = Math.Max(0.2, (Math.Abs(v3.X) >= 1E-09) ? Math.Cos(Math.Atan(Math.Abs(_003C_003Ec__DisplayClass69_.k))) : 1.0);
		_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4 = new DumgtoJcSF30v0K780H1
		{
			z8iJcWrC9FP = _003C_003Ec__DisplayClass69_.Cg0J3MbFM0n,
			Y = _003C_003Ec__DisplayClass69_.dlIJ3mNWSV1,
			KlfJc8XGN1O = num,
			fkiJc5wM7LX = _003C_003Ec__DisplayClass69_.wllJ3jjG47k,
			B7UJcueJbv2 = sectionHeightMm / num7,
			aisJc1dspjl = num7,
			K = _003C_003Ec__DisplayClass69_.k,
			cC6Jc7CXrOm = sectionWidthMm,
			ckPJcOvviYb = Td7ekYK9j9V.WebThicknessMm,
			RV3JcqCSpRc = Td7ekYK9j9V.FlangeThicknessMm,
			NJUJcK8GdWG = _003C_003Ec__DisplayClass69_.QY9J3LsKSWT,
			DVnJcEM7aQ6 = _003C_003Ec__DisplayClass69_.kUfJ3CvsGN5,
			Axis = v3,
			UL4Jc4hB5BD = num6
		};
		bool flag = Td7ekYK9j9V.SectionKind == SteelStairSectionKind.Channel;
		_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4.QiGJcgLHNGC = (flag ? (_003C_003Ec__DisplayClass69_.dlIJ3mNWSV1 + num * sectionWidthMm / 2.0) : (_003C_003Ec__DisplayClass69_.dlIJ3mNWSV1 + num * Td7ekYK9j9V.WebThicknessMm / 2.0));
		_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4.asyJcaZX70x = (flag ? (_003C_003Ec__DisplayClass69_.dlIJ3mNWSV1 + num * (sectionWidthMm / 2.0 - Td7ekYK9j9V.WebThicknessMm)) : (_003C_003Ec__DisplayClass69_.dlIJ3mNWSV1 - num * Td7ekYK9j9V.WebThicknessMm / 2.0));
		List<PartSolid> obj = new List<PartSolid>();
		obj.Add(partSolid);
		List<PartSolid> val = obj;
		List<Action> val2 = new List<Action>();
		StairLandingGeometry StairLandingGeometry = Enumerable.FirstOrDefault<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)hNJekK8v2o0.Landings, (Func<StairLandingGeometry, bool>)_003C_003Ec__DisplayClass69_.hw9J3ic0L4v);
		string text;
		BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_ = default(BjAW7eJcRqw9KcacCPfL);
		if (jG9eAjLsUmw && StairLandingGeometry != null && !StairLandingGeometry.IsGround)
		{
			text = Fmpek92Rn6u(_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4, val, StairLandingGeometry, bool_4: true, val2);
		}
		else if (StairLandingGeometry == null || StairLandingGeometry.IsGround || !r8oeAmJni1f.TryGetValue(StairLandingGeometry.StationIndex, out bjAW7eJcRqw9KcacCPfL_))
		{
			double num8 = _003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.EndX - _003C_003Ec__DisplayClass69_.wllJ3jjG47k * (PHRekFZFTIU.SectionWidthMm / 2.0 + XsuekEy7K7o.FitGapMm);
			val = TM4eoofMUyD((System.Collections.Generic.IEnumerable<PartSolid>)val, new V3(0.0 - _003C_003Ec__DisplayClass69_.wllJ3jjG47k, 0.0, 0.0), (0.0 - _003C_003Ec__DisplayClass69_.wllJ3jjG47k) * num8);
			text = "P";
		}
		else
		{
			text = KWEeoAl3tRd(_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4, val, bjAW7eJcRqw9KcacCPfL_, bool_4: true, StairLandingGeometry, val2);
		}
		StairLandingGeometry stairLandingGeometry2 = Enumerable.FirstOrDefault<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)hNJekK8v2o0.Landings, (Func<StairLandingGeometry, bool>)_003C_003Ec__DisplayClass69_.PqaJ3eW38CW);
		string text2;
		if (stairLandingGeometry2 != null && !stairLandingGeometry2.IsGround)
		{
			BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_2 = default(BjAW7eJcRqw9KcacCPfL);
			text2 = (jG9eAjLsUmw ? Fmpek92Rn6u(_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4, val, stairLandingGeometry2, bool_4: false, val2) : ((!r8oeAmJni1f.TryGetValue(stairLandingGeometry2.StationIndex, out bjAW7eJcRqw9KcacCPfL_2)) ? "?" : KWEeoAl3tRd(_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4, val, bjAW7eJcRqw9KcacCPfL_2, bool_4: false, stairLandingGeometry2, val2)));
		}
		else
		{
			_003C_003Ec__DisplayClass69_1 _003C_003Ec__DisplayClass69_2 = new _003C_003Ec__DisplayClass69_1();
			_003C_003Ec__DisplayClass69_2.yeOJ3Til71v = _003C_003Ec__DisplayClass69_;
			double num9 = ((XsuekEy7K7o.FootKind == StairFootKind.EmbedPlate) ? 0.0 : XsuekEy7K7o.StringerBasePlateThicknessMm);
			_003C_003Ec__DisplayClass69_2.vSLJ3coCQdl = _003C_003Ec__DisplayClass69_2.yeOJ3Til71v.kUfJ3CvsGN5(num9 + 0.55 * _003C_003Ec__DisplayClass69_2.yeOJ3Til71v.WbnJ3x3sHr4.B7UJcueJbv2);
			val = TM4eoofMUyD((System.Collections.Generic.IEnumerable<PartSolid>)val, new V3(_003C_003Ec__DisplayClass69_2.yeOJ3Til71v.wllJ3jjG47k, 0.0, 0.0), _003C_003Ec__DisplayClass69_2.yeOJ3Til71v.wllJ3jjG47k * _003C_003Ec__DisplayClass69_2.vSLJ3coCQdl);
			val = TM4eoofMUyD((System.Collections.Generic.IEnumerable<PartSolid>)val, V3.UnitZ, num9);
			val2.Add(new Action(_003C_003Ec__DisplayClass69_2.PO5J3NKyCF6));
			text2 = "G";
		}
		StairPart StairPart = oB4eob6DpOR(StairPartRole.Stringer, Td7ekYK9j9V, "Xương thang", (System.Collections.Generic.IEnumerable<PartSolid>)val, v, v2, string.Concat(new string[7]
		{
			text,
			"|",
			text2,
			"|",
			Math.Round(_003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.ActualRiserMm, 1).ToString(),
			"|",
			_003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.TreadCount.ToString()
		}));
		StairPart.FlightIndex = _003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.FlightIndex;
		StairPart.StoryIndex = _003C_003Ec__DisplayClass69_.Cg0J3MbFM0n.StoryIndex;
		if (_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4.ASwJcoNxtXk > 0)
		{
			StairPart.Name = "Xương thang gãy khúc";
			_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4.nR8JcAOgTHo = ((_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4.rXOJcFlxOZO ?? v2) - (_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4.FeHJcYP1Xbf ?? v)).Length;
			StairPart.LengthMm = Math.Round(_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4.nR8JcAOgTHo + _003C_003Ec__DisplayClass69_.WbnJ3x3sHr4.JOhJckNvYj2);
			StairPart.MassKg = StairProfileSectionReader.NYmedznK9HE(Td7ekYK9j9V) * StairPart.LengthMm / 1000.0;
			StairPart.Signature = StairPart.Signature + "|K" + Math.Round(_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4.JOhJckNvYj2);
		}
		_003C_003Ec__DisplayClass69_.WbnJ3x3sHr4.Part = StairPart;
		var enumerator = val2.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Invoke();
			}
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	private static List<PartSolid> TM4eoofMUyD(System.Collections.Generic.IEnumerable<PartSolid> ienumerable_0, V3 v3_0, double double_12)
	{
		_003C_003Ec__DisplayClass70_0 _003C_003Ec__DisplayClass70_ = new _003C_003Ec__DisplayClass70_0();
		_003C_003Ec__DisplayClass70_.C5HJ3ZLXna3 = v3_0;
		_003C_003Ec__DisplayClass70_.c = double_12;
		return Enumerable.ToList<PartSolid>(Enumerable.Where<PartSolid>(Enumerable.Select<PartSolid, PartSolid>(ienumerable_0, (Func<PartSolid, PartSolid>)_003C_003Ec__DisplayClass70_.QB1J33PuAIl), _003C_003Ec._003C_003E9__70_1 ?? (_003C_003Ec._003C_003E9__70_1 = _003C_003Ec._003C_003E9._003CCutAll_003Eb__70_1)));
	}

	private static List<PartSolid> heAeok2vVhm(List<PartSolid> list_0, V3 v3_0, double double_12, double double_13, double double_14, double double_15)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		List<PartSolid> val = TM4eoofMUyD((System.Collections.Generic.IEnumerable<PartSolid>)list_0, v3_0, double_12);
		if (!(double_13 > 0.5) || (!(double_14 > -500000000.0) && double_15 >= 500000000.0))
		{
			return val;
		}
		List<PartSolid> val2 = new List<PartSolid>();
		var enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				PartSolid current = enumerator.Current;
				PartSolid partSolid = SteelStairSolidBuilder.Cut(current, v3_0, double_12 + double_13);
				if (partSolid != null && partSolid.Faces.Count > 0)
				{
					val2.Add(partSolid);
				}
				PartSolid partSolid2 = SteelStairSolidBuilder.Cut(current, -v3_0, 0.0 - (double_12 + double_13));
				if (double_14 > -500000000.0)
				{
					partSolid2 = SteelStairSolidBuilder.Cut(partSolid2, V3.UnitZ, double_14);
				}
				if (!(double_15 >= 500000000.0))
				{
					partSolid2 = SteelStairSolidBuilder.Cut(partSolid2, -V3.UnitZ, 0.0 - double_15);
				}
				if (partSolid2 != null && partSolid2.Faces.Count > 0)
				{
					val2.Add(partSolid2);
				}
			}
			return val2;
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	private string KWEeoAl3tRd(DumgtoJcSF30v0K780H1 dumgtoJcSF30v0K780H1_0, List<PartSolid> list_0, BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0, bool bool_4, StairLandingGeometry stairLandingGeometry_0, List<Action> list_1)
	{
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected O, but got Unknown
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Expected O, but got Unknown
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Expected O, but got Unknown
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Expected O, but got Unknown
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Expected O, but got Unknown
		_003C_003Ec__DisplayClass72_0 _003C_003Ec__DisplayClass72_ = new _003C_003Ec__DisplayClass72_0();
		_003C_003Ec__DisplayClass72_.c = dumgtoJcSF30v0K780H1_0;
		_003C_003Ec__DisplayClass72_.ha2J3JRffin = this;
		_003C_003Ec__DisplayClass72_.KMvJ3D8jGtx = bjAW7eJcRqw9KcacCPfL_0;
		_003C_003Ec__DisplayClass72_.TfRJ3bNLvoS = stairLandingGeometry_0;
		double fitGapMm = XsuekEy7K7o.FitGapMm;
		double endPlateThicknessMm = XsuekEy7K7o.EndPlateThicknessMm;
		V3 normal = _003C_003Ec__DisplayClass72_.KMvJ3D8jGtx.Normal;
		_003C_003Ec__DisplayClass72_.nx = normal.X;
		_003C_003Ec__DisplayClass72_.pGKJ3v7IAMe = _003C_003Ec__DisplayClass72_.c.B7UJcueJbv2;
		string result;
		List<PartSolid> val;
		if (!bool_4)
		{
			StairStringerSeatKind stairStringerSeatKind = XsuekEy7K7o.StringerSeatKind;
			if (stairStringerSeatKind == StairStringerSeatKind.SeatOnFlange && p7ceAlXVb1J)
			{
				stairStringerSeatKind = StairStringerSeatKind.BentSeat;
				vTbeoFDFftO("Bản đế tựa trên cánh dầm chỉ dùng với dầm đỡ thép hình; với dầm đỡ chấn L tự chuyển sang gối L gập.");
			}
			switch (stairStringerSeatKind)
			{
			case StairStringerSeatKind.BentSeat:
				val = cF4eoz8FZo2(_003C_003Ec__DisplayClass72_.c, list_0, _003C_003Ec__DisplayClass72_.KMvJ3D8jGtx, _003C_003Ec__DisplayClass72_.TfRJ3bNLvoS, list_1, _003C_003Ec__DisplayClass72_.AjqJ3PyP7GN);
				result = "B";
				break;
			default:
			{
				_003C_003Ec__DisplayClass72_5 _003C_003Ec__DisplayClass72_3 = new _003C_003Ec__DisplayClass72_5();
				_003C_003Ec__DisplayClass72_3.L3sJ3qTD4uZ = _003C_003Ec__DisplayClass72_;
				double sectionWidthMm = PHRekFZFTIU.SectionWidthMm;
				double double_2 = NtyeorcU5KW(_003C_003Ec__DisplayClass72_3.L3sJ3qTD4uZ.TfRJ3bNLvoS) + XsuekEy7K7o.FinPlateThicknessMm;
				_003C_003Ec__DisplayClass72_3.NE9J3OIMV7X = _003C_003Ec__DisplayClass72_3.L3sJ3qTD4uZ.c.z8iJcWrC9FP.StartX - _003C_003Ec__DisplayClass72_3.L3sJ3qTD4uZ.c.fkiJc5wM7LX * (sectionWidthMm / 2.0 - 5.0);
				if (!(_003C_003Ec__DisplayClass72_3.L3sJ3qTD4uZ.c.NJUJcK8GdWG.Invoke(_003C_003Ec__DisplayClass72_3.NE9J3OIMV7X) >= _003C_003Ec__DisplayClass72_3.L3sJ3qTD4uZ.TfRJ3bNLvoS.TopZ + 20.0))
				{
					_003C_003Ec__DisplayClass72_3.NE9J3OIMV7X = _003C_003Ec__DisplayClass72_3.L3sJ3qTD4uZ.c.DVnJcEM7aQ6.Invoke(_003C_003Ec__DisplayClass72_3.L3sJ3qTD4uZ.TfRJ3bNLvoS.TopZ + 20.0);
				}
				val = TM4eoofMUyD((System.Collections.Generic.IEnumerable<PartSolid>)list_0, new V3(_003C_003Ec__DisplayClass72_3.L3sJ3qTD4uZ.c.fkiJc5wM7LX, 0.0, 0.0), _003C_003Ec__DisplayClass72_3.L3sJ3qTD4uZ.c.fkiJc5wM7LX * _003C_003Ec__DisplayClass72_3.NE9J3OIMV7X);
				val = TM4eoofMUyD((System.Collections.Generic.IEnumerable<PartSolid>)val, V3.UnitZ, double_2);
				list_1.Add(new Action(_003C_003Ec__DisplayClass72_3.WpCJ37i2qUO));
				result = "S";
				break;
			}
			case StairStringerSeatKind.EndPlate:
			{
				_003C_003Ec__DisplayClass72_4 _003C_003Ec__DisplayClass72_2 = new _003C_003Ec__DisplayClass72_4();
				_003C_003Ec__DisplayClass72_2.LL6J310AZbU = _003C_003Ec__DisplayClass72_;
				_003C_003Ec__DisplayClass72_2.SpSJ38pt6PF = _003C_003Ec__DisplayClass72_2.LL6J310AZbU.KMvJ3D8jGtx.DG2JcDn7RK9 + endPlateThicknessMm;
				double double_ = Math.Max(0.0, _003C_003Ec__DisplayClass72_2.LL6J310AZbU.KMvJ3D8jGtx.uRUJcb7q1C9 + fitGapMm - _003C_003Ec__DisplayClass72_2.SpSJ38pt6PF) + 15.0;
				_003C_003Ec__DisplayClass72_2.rKlJ354Y9nJ = Math.Max(_003C_003Ec__DisplayClass72_2.LL6J310AZbU.KMvJ3D8jGtx.KMGJcwsO79s, _003C_003Ec__DisplayClass72_2.LL6J310AZbU.KMvJ3D8jGtx.Bottom);
				_003C_003Ec__DisplayClass72_2.NNlJ3ux3Wud = _003C_003Ec__DisplayClass72_2.LL6J310AZbU.KMvJ3D8jGtx.HdmJchf3lg2;
				val = heAeok2vVhm(list_0, normal, _003C_003Ec__DisplayClass72_2.SpSJ38pt6PF, double_, _003C_003Ec__DisplayClass72_2.rKlJ354Y9nJ, _003C_003Ec__DisplayClass72_2.NNlJ3ux3Wud);
				brgeoY4D0HN(_003C_003Ec__DisplayClass72_2.LL6J310AZbU.c, _003C_003Ec__DisplayClass72_2.LL6J310AZbU.KMvJ3D8jGtx, _003C_003Ec__DisplayClass72_2.SpSJ38pt6PF, double_, _003C_003Ec__DisplayClass72_2.rKlJ354Y9nJ, _003C_003Ec__DisplayClass72_2.NNlJ3ux3Wud, _003C_003Ec__DisplayClass72_2.LL6J310AZbU.AjqJ3PyP7GN);
				list_1.Add(new Action(_003C_003Ec__DisplayClass72_2.kilJ3WGlHEO));
				result = "E";
				break;
			}
			}
		}
		else
		{
			switch (XsuekEy7K7o.StringerTopKind)
			{
			case StairStringerTopKind.EndPlate:
			{
				_003C_003Ec__DisplayClass72_1 _003C_003Ec__DisplayClass72_5 = new _003C_003Ec__DisplayClass72_1();
				_003C_003Ec__DisplayClass72_5.mN5J3QVdQSx = _003C_003Ec__DisplayClass72_;
				_003C_003Ec__DisplayClass72_5.cFCJ3GZwJGm = _003C_003Ec__DisplayClass72_5.mN5J3QVdQSx.KMvJ3D8jGtx.DG2JcDn7RK9 + endPlateThicknessMm;
				double double_3 = Math.Max(0.0, _003C_003Ec__DisplayClass72_5.mN5J3QVdQSx.KMvJ3D8jGtx.uRUJcb7q1C9 + fitGapMm - _003C_003Ec__DisplayClass72_5.cFCJ3GZwJGm) + 15.0;
				_003C_003Ec__DisplayClass72_5.CtwJ3hc0m7s = Math.Max(_003C_003Ec__DisplayClass72_5.mN5J3QVdQSx.KMvJ3D8jGtx.KMGJcwsO79s, _003C_003Ec__DisplayClass72_5.mN5J3QVdQSx.KMvJ3D8jGtx.Bottom);
				_003C_003Ec__DisplayClass72_5.VSRJ3wTfIeK = _003C_003Ec__DisplayClass72_5.mN5J3QVdQSx.KMvJ3D8jGtx.HdmJchf3lg2;
				val = heAeok2vVhm(list_0, normal, _003C_003Ec__DisplayClass72_5.cFCJ3GZwJGm, double_3, _003C_003Ec__DisplayClass72_5.CtwJ3hc0m7s, _003C_003Ec__DisplayClass72_5.VSRJ3wTfIeK);
				brgeoY4D0HN(_003C_003Ec__DisplayClass72_5.mN5J3QVdQSx.c, _003C_003Ec__DisplayClass72_5.mN5J3QVdQSx.KMvJ3D8jGtx, _003C_003Ec__DisplayClass72_5.cFCJ3GZwJGm, double_3, _003C_003Ec__DisplayClass72_5.CtwJ3hc0m7s, _003C_003Ec__DisplayClass72_5.VSRJ3wTfIeK, _003C_003Ec__DisplayClass72_5.mN5J3QVdQSx.AjqJ3PyP7GN);
				list_1.Add(new Action(_003C_003Ec__DisplayClass72_5.v5xJ3Bk5fJK));
				result = "E";
				break;
			}
			case StairStringerTopKind.BentCleatSingle:
			case StairStringerTopKind.BentCleatDouble:
			{
				_003C_003Ec__DisplayClass72_2 _003C_003Ec__DisplayClass72_6 = new _003C_003Ec__DisplayClass72_2();
				_003C_003Ec__DisplayClass72_6.t3gJ3f57Z3C = _003C_003Ec__DisplayClass72_;
				_003C_003Ec__DisplayClass72_6.a5xJ32Z4Ell = XsuekEy7K7o.StringerTopKind == StairStringerTopKind.BentCleatDouble;
				_003C_003Ec__DisplayClass72_6.pg2J3rDCXuq = _003C_003Ec__DisplayClass72_6.t3gJ3f57Z3C.KMvJ3D8jGtx.DG2JcDn7RK9 + fitGapMm;
				double double_4 = Math.Max(0.0, _003C_003Ec__DisplayClass72_6.t3gJ3f57Z3C.KMvJ3D8jGtx.uRUJcb7q1C9 + fitGapMm - _003C_003Ec__DisplayClass72_6.pg2J3rDCXuq) + 15.0;
				_003C_003Ec__DisplayClass72_6.yR8J3XchSis = Math.Max(_003C_003Ec__DisplayClass72_6.t3gJ3f57Z3C.KMvJ3D8jGtx.KMGJcwsO79s, _003C_003Ec__DisplayClass72_6.t3gJ3f57Z3C.KMvJ3D8jGtx.Bottom);
				_003C_003Ec__DisplayClass72_6.Rd1J30fi987 = _003C_003Ec__DisplayClass72_6.t3gJ3f57Z3C.KMvJ3D8jGtx.HdmJchf3lg2;
				val = heAeok2vVhm(list_0, normal, _003C_003Ec__DisplayClass72_6.pg2J3rDCXuq, double_4, _003C_003Ec__DisplayClass72_6.yR8J3XchSis, _003C_003Ec__DisplayClass72_6.Rd1J30fi987);
				brgeoY4D0HN(_003C_003Ec__DisplayClass72_6.t3gJ3f57Z3C.c, _003C_003Ec__DisplayClass72_6.t3gJ3f57Z3C.KMvJ3D8jGtx, _003C_003Ec__DisplayClass72_6.pg2J3rDCXuq, double_4, _003C_003Ec__DisplayClass72_6.yR8J3XchSis, _003C_003Ec__DisplayClass72_6.Rd1J30fi987, _003C_003Ec__DisplayClass72_6.t3gJ3f57Z3C.AjqJ3PyP7GN);
				list_1.Add(new Action(_003C_003Ec__DisplayClass72_6.IXyJ36BLIc3));
				result = ((!_003C_003Ec__DisplayClass72_6.a5xJ32Z4Ell) ? "K1" : "K2");
				break;
			}
			default:
			{
				_003C_003Ec__DisplayClass72_3 _003C_003Ec__DisplayClass72_4 = new _003C_003Ec__DisplayClass72_3();
				_003C_003Ec__DisplayClass72_4.ffyJ3S9wuJ1 = _003C_003Ec__DisplayClass72_;
				_003C_003Ec__DisplayClass72_4.w8qJ3yNMUXJ = _003C_003Ec__DisplayClass72_4.ffyJ3S9wuJ1.KMvJ3D8jGtx.uRUJcb7q1C9 + fitGapMm;
				val = TM4eoofMUyD((System.Collections.Generic.IEnumerable<PartSolid>)list_0, normal, _003C_003Ec__DisplayClass72_4.w8qJ3yNMUXJ);
				double num = _003C_003Ec__DisplayClass72_4.ffyJ3S9wuJ1.KMvJ3D8jGtx.Bottom - (_003C_003Ec__DisplayClass72_4.ffyJ3S9wuJ1.JDSJ3RUUKIL(_003C_003Ec__DisplayClass72_4.w8qJ3yNMUXJ) - _003C_003Ec__DisplayClass72_4.ffyJ3S9wuJ1.pGKJ3v7IAMe);
				if (!(num <= 10.0))
				{
					vTbeoFDFftO(string.Format((IFormatProvider)(object)CultureInfo.InvariantCulture, "Đáy xương thang thò dưới đáy {0} {1:0} mm tại đầu trên (bản mã bụng) - có thể đổi sang bản mã đầu / ke L để cắt vát gọn.", (object)_003C_003Ec__DisplayClass72_4.ffyJ3S9wuJ1.KMvJ3D8jGtx.Label, (object)num));
				}
				list_1.Add(new Action(_003C_003Ec__DisplayClass72_4.IGxJ3ILRJ7j));
				result = "F";
				break;
			}
			}
		}
		list_0.Clear();
		list_0.AddRange((System.Collections.Generic.IEnumerable<PartSolid>)val);
		return result;
	}

	private void vTbeoFDFftO(string string_0)
	{
		if (!YqBek4OYW1v.Warnings.Contains(string_0))
		{
			YqBek4OYW1v.Warnings.Add(string_0);
		}
	}

	private void brgeoY4D0HN(DumgtoJcSF30v0K780H1 dumgtoJcSF30v0K780H1_0, BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0, double double_12, double double_13, double double_14, double double_15, Func<double, double> func_0)
	{
		double num = 1.7976931348623157E+308;
		double[] array = new double[2]
		{
			double_12,
			double_12 + double_13
		};
		foreach (double num2 in array)
		{
			double num3 = Math.Min(dumgtoJcSF30v0K780H1_0.NJUJcK8GdWG.Invoke(func_0.Invoke(num2)), double_15);
			double num4 = Math.Max(dumgtoJcSF30v0K780H1_0.NJUJcK8GdWG.Invoke(func_0.Invoke(num2)) - dumgtoJcSF30v0K780H1_0.B7UJcueJbv2, double_14);
			num = Math.Min(num, num3 - num4);
		}
		if (num < 0.5 * dumgtoJcSF30v0K780H1_0.B7UJcueJbv2)
		{
			vTbeoFDFftO(string.Format((IFormatProvider)(object)CultureInfo.InvariantCulture, "Xương thang bị cắt vát tại {0} còn {1:0} mm (< 50% chiều cao {2:0} mm) - nên tăng chiều cao dầm đỡ hoặc đổi kiểu liên kết.", (object)bjAW7eJcRqw9KcacCPfL_0.Label, (object)num, (object)dumgtoJcSF30v0K780H1_0.B7UJcueJbv2));
		}
	}

	private void iWDeodUfTxD(DumgtoJcSF30v0K780H1 dumgtoJcSF30v0K780H1_0, BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0, double double_12, double double_13, Func<double, double> func_0, StairLandingGeometry stairLandingGeometry_0)
	{
		double finPlateThicknessMm = XsuekEy7K7o.FinPlateThicknessMm;
		double boltEdgeMm = XsuekEy7K7o.BoltEdgeMm;
		double num = Math.Max(2.0 * boltEdgeMm, XsuekEy7K7o.FinOverlapMm);
		double num2 = double_12 + num;
		double[] array = ((!(num < 2.0 * boltEdgeMm + 50.0)) ? new double[2]
		{
			double_12 + boltEdgeMm,
			num2 - boltEdgeMm
		} : new double[1] { double_12 + num / 2.0 });
		double num3 = 1.7976931348623157E+308;
		double num4 = -1.7976931348623157E+308;
		double[] array2 = array;
		foreach (double num5 in array2)
		{
			double num6 = dumgtoJcSF30v0K780H1_0.NJUJcK8GdWG.Invoke(func_0.Invoke(num5));
			num3 = Math.Min(num3, num6 - dumgtoJcSF30v0K780H1_0.RV3JcqCSpRc / dumgtoJcSF30v0K780H1_0.aisJc1dspjl - 8.0);
			num4 = Math.Max(num4, num6 - dumgtoJcSF30v0K780H1_0.B7UJcueJbv2 + dumgtoJcSF30v0K780H1_0.RV3JcqCSpRc / dumgtoJcSF30v0K780H1_0.aisJc1dspjl + 8.0);
		}
		num3 = Math.Min(num3, bjAW7eJcRqw9KcacCPfL_0.h0MJcGj6j0B);
		num4 = Math.Max(num4, Math.Max(bjAW7eJcRqw9KcacCPfL_0.jEEJcBp0fNt, double_13 + XsuekEy7K7o.FitGapMm));
		if (!(num3 - num4 >= 70.0))
		{
			double num7 = (num3 + num4) / 2.0;
			num3 = num7 + 35.0;
			num4 = num7 - 35.0;
		}
		num4 = num3 - Math.Floor((num3 - num4) / 5.0) * 5.0;
		double qiGJcgLHNGC = dumgtoJcSF30v0K780H1_0.QiGJcgLHNGC;
		double num8 = dumgtoJcSF30v0K780H1_0.QiGJcgLHNGC + dumgtoJcSF30v0K780H1_0.KlfJc8XGN1O * finPlateThicknessMm;
		double num9 = func_0.Invoke(bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9);
		double num10 = func_0.Invoke(num2);
		StairPart StairPart = f8ieovsYgxV(StairPartRole.FinPlate, "Bản mã bụng xương", SteelStairSolidBuilder.Box(Math.Min(num9, num10), Math.Min(qiGJcgLHNGC, num8), num4, Math.Max(num9, num10), Math.Max(qiGJcgLHNGC, num8), num3), finPlateThicknessMm, num3 - num4, Math.Abs(num10 - num9));
		int num11 = array.Length * BoltRows(num4, num3, boltEdgeMm).Length;
		StairJoint stairJoint = HwAeoh3pmRj(StairJointType.StringerToBeam, string.Concat(new string[5]
		{
			"Xương thang - ",
			bjAW7eJcRqw9KcacCPfL_0.Label,
			" (bản mã bụng, ",
			num11.ToString(),
			" bu lông)"
		}), new V3(func_0.Invoke(double_12), dumgtoJcSF30v0K780H1_0.QiGJcgLHNGC, (num3 + num4) / 2.0), new V3(0.0, dumgtoJcSF30v0K780H1_0.KlfJc8XGN1O, 0.0), 380.0, string.Concat(new string[7]
		{
			dumgtoJcSF30v0K780H1_0.Part.Spec,
			"|",
			bjAW7eJcRqw9KcacCPfL_0.Label,
			"|",
			StairPart.Spec,
			"|",
			num11.ToString()
		}), dumgtoJcSF30v0K780H1_0.Part, StairPart, bjAW7eJcRqw9KcacCPfL_0.Part);
		stairJoint.FlightIndex = dumgtoJcSF30v0K780H1_0.z8iJcWrC9FP.FlightIndex;
		stairJoint.LandingIndex = stairLandingGeometry_0.StationIndex;
		stairJoint.Note = "BẢN MÃ HÀN VÀO DẦM ĐỠ h=6";
		List<V3> val = new List<V3>();
		array2 = array;
		foreach (double num12 in array2)
		{
			double[] array3 = BoltRows(num4, num3, boltEdgeMm);
			foreach (double z in array3)
			{
				val.Add(new V3(func_0.Invoke(num12), num8, z));
			}
		}
		vvIeoGuHriq(stairJoint, (System.Collections.Generic.IEnumerable<V3>)val, new V3(0.0, 0.0 - dumgtoJcSF30v0K780H1_0.KlfJc8XGN1O, 0.0), XsuekEy7K7o.BoltDiameterMm, finPlateThicknessMm + dumgtoJcSF30v0K780H1_0.ckPJcOvviYb);
	}

	private void TY6eopf5KRf(DumgtoJcSF30v0K780H1 dumgtoJcSF30v0K780H1_0, BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0, double double_12, double double_13, double double_14, Func<double, double> func_0, StairLandingGeometry stairLandingGeometry_0, bool bool_4)
	{
		double endPlateThicknessMm = XsuekEy7K7o.EndPlateThicknessMm;
		double boltEdgeMm = XsuekEy7K7o.BoltEdgeMm;
		double num = func_0.Invoke(double_12);
		double num2 = Math.Min(Math.Min(dumgtoJcSF30v0K780H1_0.NJUJcK8GdWG.Invoke(num), double_14), bjAW7eJcRqw9KcacCPfL_0.h0MJcGj6j0B + XsuekEy7K7o.FitGapMm);
		double num3 = Math.Max(Math.Max(dumgtoJcSF30v0K780H1_0.NJUJcK8GdWG.Invoke(num) - dumgtoJcSF30v0K780H1_0.B7UJcueJbv2, double_13), bjAW7eJcRqw9KcacCPfL_0.jEEJcBp0fNt - XsuekEy7K7o.FitGapMm);
		if (!(num2 - num3 >= 60.0))
		{
			double num4 = (num3 + num2) / 2.0;
			num3 = num4 - 30.0;
			num2 = num4 + 30.0;
		}
		num3 = num2 - Math.Floor((num2 - num3) / 5.0) * 5.0;
		double num5 = dumgtoJcSF30v0K780H1_0.cC6Jc7CXrOm / 2.0 + 50.0;
		double num6 = func_0.Invoke(bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9);
		double num7 = func_0.Invoke(bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + endPlateThicknessMm);
		StairPart StairPart = f8ieovsYgxV(StairPartRole.EndPlate, "Bản mã đầu xương", SteelStairSolidBuilder.Box(Math.Min(num6, num7), dumgtoJcSF30v0K780H1_0.Y - num5, num3, Math.Max(num6, num7), dumgtoJcSF30v0K780H1_0.Y + num5, num2), endPlateThicknessMm, 2.0 * num5, num2 - num3);
		StairJoint stairJoint = HwAeoh3pmRj(StairJointType.StringerEndPlate, ((!bool_4) ? "Chân xương thang" : "Đầu xương thang") + " - " + bjAW7eJcRqw9KcacCPfL_0.Label + " (bản mã đầu xương, 4 bu lông)", new V3(num6, dumgtoJcSF30v0K780H1_0.Y, (num3 + num2) / 2.0), new V3(0.0, dumgtoJcSF30v0K780H1_0.KlfJc8XGN1O, 0.0), 380.0, string.Concat(new string[7]
		{
			dumgtoJcSF30v0K780H1_0.Part.Spec,
			"|",
			bjAW7eJcRqw9KcacCPfL_0.Label,
			"|",
			StairPart.Spec,
			"|",
			(!bool_4) ? "B" : "T"
		}), dumgtoJcSF30v0K780H1_0.Part, StairPart, bjAW7eJcRqw9KcacCPfL_0.Part);
		stairJoint.FlightIndex = dumgtoJcSF30v0K780H1_0.z8iJcWrC9FP.FlightIndex;
		stairJoint.LandingIndex = stairLandingGeometry_0.StationIndex;
		stairJoint.Note = "BẢN MÃ HÀN BAO ĐẦU XƯƠNG h=6";
		List<V3> val = new List<V3>();
		double[] array = BoltRows(num3, num2, boltEdgeMm);
		foreach (double z in array)
		{
			double[] array2 = new double[2] { -1.0, 1.0 };
			foreach (double num8 in array2)
			{
				val.Add(new V3(num7, dumgtoJcSF30v0K780H1_0.Y + num8 * (dumgtoJcSF30v0K780H1_0.cC6Jc7CXrOm / 2.0 + 25.0), z));
			}
		}
		vvIeoGuHriq(stairJoint, (System.Collections.Generic.IEnumerable<V3>)val, -bjAW7eJcRqw9KcacCPfL_0.Normal, XsuekEy7K7o.BoltDiameterMm, endPlateThicknessMm + bjAW7eJcRqw9KcacCPfL_0.DrrJcvyFfox);
	}

	private void qpQeotpEqD9(DumgtoJcSF30v0K780H1 dumgtoJcSF30v0K780H1_0, BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0, double double_12, double double_13, double double_14, Func<double, double> func_0, bool bool_4, StairLandingGeometry stairLandingGeometry_0)
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		double fitGapMm = XsuekEy7K7o.FitGapMm;
		double boltEdgeMm = XsuekEy7K7o.BoltEdgeMm;
		double bentCleatThicknessMm = XsuekEy7K7o.BentCleatThicknessMm;
		double num = Math.Max(2.0 * bentCleatThicknessMm + 30.0, XsuekEy7K7o.BentCleatLegMm);
		double num2 = Math.Min(double_14, bjAW7eJcRqw9KcacCPfL_0.h0MJcGj6j0B);
		double num3 = Math.Max(double_13, bjAW7eJcRqw9KcacCPfL_0.jEEJcBp0fNt);
		double[] array = new double[2]
		{
			double_12,
			bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + num
		};
		foreach (double num4 in array)
		{
			double num5 = dumgtoJcSF30v0K780H1_0.NJUJcK8GdWG.Invoke(func_0.Invoke(num4));
			double num6 = ((!bool_4) ? 0.0 : (dumgtoJcSF30v0K780H1_0.RV3JcqCSpRc / dumgtoJcSF30v0K780H1_0.aisJc1dspjl));
			num2 = Math.Min(num2, num5 - num6 - fitGapMm);
			num3 = Math.Max(num3, num5 - dumgtoJcSF30v0K780H1_0.B7UJcueJbv2 + num6 + fitGapMm);
		}
		if (!(num2 - num3 >= 60.0))
		{
			double num7 = (num2 + num3) / 2.0;
			num2 = num7 + 30.0;
			num3 = num7 - 30.0;
		}
		num3 = num2 - Math.Floor((num2 - num3) / 5.0) * 5.0;
		List<ValueTuple<double, double>> obj = new List<ValueTuple<double, double>>();
		obj.Add(new ValueTuple<double, double>(dumgtoJcSF30v0K780H1_0.QiGJcgLHNGC, dumgtoJcSF30v0K780H1_0.KlfJc8XGN1O));
		List<ValueTuple<double, double>> val = obj;
		if (bool_4)
		{
			val.Add(new ValueTuple<double, double>(dumgtoJcSF30v0K780H1_0.asyJcaZX70x, 0.0 - dumgtoJcSF30v0K780H1_0.KlfJc8XGN1O));
		}
		List<StairPart> obj2 = new List<StairPart>();
		obj2.Add(dumgtoJcSF30v0K780H1_0.Part);
		List<StairPart> val2 = obj2;
		if (bjAW7eJcRqw9KcacCPfL_0.Part != null)
		{
			val2.Add(bjAW7eJcRqw9KcacCPfL_0.Part);
		}
		List<V3> val3 = new List<V3>();
		List<V3> val4 = new List<V3>();
		double x = func_0.Invoke(bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + Math.Max(fitGapMm + boltEdgeMm, num - boltEdgeMm));
		double num8 = Math.Max(dumgtoJcSF30v0K780H1_0.ckPJcOvviYb + boltEdgeMm, num * 0.55);
		var enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ValueTuple<double, double> current = enumerator.Current;
				V3 v3_ = new V3(func_0.Invoke(bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9), current.Item1, 0.0);
				double double_15;
				double double_16;
				StairPart StairPart = CbveoEfkYW9(bjAW7eJcRqw9KcacCPfL_0, v3_, new V3(0.0, current.Item2, 0.0), num3, num2, out double_15, out double_16);
				val2.Add(StairPart);
				array = BoltRows(num3, num2, boltEdgeMm);
				foreach (double z in array)
				{
					val4.Add(bjAW7eJcRqw9KcacCPfL_0.hgiJcJLROBA(new V3(0.0, current.Item1 + current.Item2 * num8, z), bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + bentCleatThicknessMm));
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		array = BoltRows(num3, num2, boltEdgeMm);
		foreach (double z2 in array)
		{
			val3.Add(new V3(x, dumgtoJcSF30v0K780H1_0.QiGJcgLHNGC + dumgtoJcSF30v0K780H1_0.KlfJc8XGN1O * bentCleatThicknessMm, z2));
		}
		StairJoint stairJoint = HwAeoh3pmRj(StairJointType.StringerCleat, string.Concat(new string[5]
		{
			"Xương thang - ",
			bjAW7eJcRqw9KcacCPfL_0.Label,
			" (",
			(!bool_4) ? "1 ke" : "2 ke",
			" L gập)"
		}), new V3(func_0.Invoke(bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9), dumgtoJcSF30v0K780H1_0.QiGJcgLHNGC, (num3 + num2) / 2.0), new V3(0.0, dumgtoJcSF30v0K780H1_0.KlfJc8XGN1O, 0.0), 380.0, string.Concat(new string[9]
		{
			dumgtoJcSF30v0K780H1_0.Part.Spec,
			"|",
			bjAW7eJcRqw9KcacCPfL_0.Label,
			"|",
			(!bool_4) ? "1" : "2",
			"|",
			val2[val2.Count - 1].Spec,
			"|",
			Math.Round(num2 - num3).ToString()
		}), val2.ToArray());
		stairJoint.FlightIndex = dumgtoJcSF30v0K780H1_0.z8iJcWrC9FP.FlightIndex;
		stairJoint.LandingIndex = stairLandingGeometry_0.StationIndex;
		stairJoint.Note = "KE L GẬP BẮT BU LÔNG";
		vvIeoGuHriq(stairJoint, (System.Collections.Generic.IEnumerable<V3>)val3, new V3(0.0, 0.0 - dumgtoJcSF30v0K780H1_0.KlfJc8XGN1O, 0.0), XsuekEy7K7o.BoltDiameterMm, ((!bool_4) ? bentCleatThicknessMm : (2.0 * bentCleatThicknessMm)) + dumgtoJcSF30v0K780H1_0.ckPJcOvviYb);
		vvIeoGuHriq(stairJoint, (System.Collections.Generic.IEnumerable<V3>)val4, -bjAW7eJcRqw9KcacCPfL_0.Normal, XsuekEy7K7o.BoltDiameterMm, bentCleatThicknessMm + bjAW7eJcRqw9KcacCPfL_0.DrrJcvyFfox);
	}

	private List<PartSolid> cF4eoz8FZo2(DumgtoJcSF30v0K780H1 dumgtoJcSF30v0K780H1_0, List<PartSolid> list_0, BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0, StairLandingGeometry stairLandingGeometry_0, List<Action> list_1, Func<double, double> func_0)
	{
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Expected O, but got Unknown
		_003C_003Ec__DisplayClass78_0 _003C_003Ec__DisplayClass78_ = new _003C_003Ec__DisplayClass78_0();
		_003C_003Ec__DisplayClass78_.qp6J3a5DfkJ = this;
		_003C_003Ec__DisplayClass78_.X = func_0;
		_003C_003Ec__DisplayClass78_.d52J3ow5QkU = bjAW7eJcRqw9KcacCPfL_0;
		_003C_003Ec__DisplayClass78_.c = dumgtoJcSF30v0K780H1_0;
		_003C_003Ec__DisplayClass78_.CjaJ3piNC0x = stairLandingGeometry_0;
		double fitGapMm = XsuekEy7K7o.FitGapMm;
		_003C_003Ec__DisplayClass78_.DrAJ3trjURL = XsuekEy7K7o.BoltEdgeMm;
		_003C_003Ec__DisplayClass78_.sVMJ3K6lC8q = Math.Max(4.0, XsuekEy7K7o.BentSeatThicknessMm);
		_003C_003Ec__DisplayClass78_.vPNJ3dPAMxI = XsuekEy7K7o.FinPlateThicknessMm;
		double num = Math.Max(_003C_003Ec__DisplayClass78_.DrAJ3trjURL * 2.0 + 20.0, XsuekEy7K7o.BentSeatLegMm);
		_003C_003Ec__DisplayClass78_.sbOJ3Ec1MYL = V1seoQndsw3(_003C_003Ec__DisplayClass78_.d52J3ow5QkU.uRUJcb7q1C9 - _003C_003Ec__DisplayClass78_.d52J3ow5QkU.DG2JcDn7RK9 + num, 5.0);
		_003C_003Ec__DisplayClass78_.p37J3F02Hii = _003C_003Ec__DisplayClass78_.d52J3ow5QkU.uRUJcb7q1C9 + fitGapMm;
		double num2 = Math.Max(0.05, Math.Abs(_003C_003Ec__DisplayClass78_.c.K));
		double num3 = _003C_003Ec__DisplayClass78_.c.NJUJcK8GdWG.Invoke(_003C_003Ec__DisplayClass78_.X.Invoke(_003C_003Ec__DisplayClass78_.p37J3F02Hii)) - 0.55 * _003C_003Ec__DisplayClass78_.c.B7UJcueJbv2;
		_003C_003Ec__DisplayClass78_.U0XJ3k7ovLL = num3 - _003C_003Ec__DisplayClass78_.vPNJ3dPAMxI;
		double num4 = _003C_003Ec__DisplayClass78_.d52J3ow5QkU.h0MJcGj6j0B - 5.0;
		double num5 = _003C_003Ec__DisplayClass78_.d52J3ow5QkU.jEEJcBp0fNt + _003C_003Ec__DisplayClass78_.sVMJ3K6lC8q + 60.0;
		if (!(_003C_003Ec__DisplayClass78_.U0XJ3k7ovLL <= num4))
		{
			_003C_003Ec__DisplayClass78_.U0XJ3k7ovLL = num4;
		}
		if (_003C_003Ec__DisplayClass78_.U0XJ3k7ovLL < num5)
		{
			_003C_003Ec__DisplayClass78_.U0XJ3k7ovLL = num5;
		}
		num3 = _003C_003Ec__DisplayClass78_.U0XJ3k7ovLL + _003C_003Ec__DisplayClass78_.vPNJ3dPAMxI;
		_003C_003Ec__DisplayClass78_.mHbJ34DotaP = Math.Max(40.0, Math.Floor(Math.Min(XsuekEy7K7o.BentSeatHeightMm, _003C_003Ec__DisplayClass78_.U0XJ3k7ovLL - _003C_003Ec__DisplayClass78_.sVMJ3K6lC8q - _003C_003Ec__DisplayClass78_.d52J3ow5QkU.jEEJcBp0fNt) / 5.0) * 5.0);
		_003C_003Ec__DisplayClass78_.FsJJ3YvsdAk = V1seoQndsw3(Math.Max(60.0, (num3 - (_003C_003Ec__DisplayClass78_.c.NJUJcK8GdWG.Invoke(_003C_003Ec__DisplayClass78_.X.Invoke(_003C_003Ec__DisplayClass78_.p37J3F02Hii)) - _003C_003Ec__DisplayClass78_.c.B7UJcueJbv2)) / num2), 5.0);
		_003C_003Ec__DisplayClass78_.w9wJ3AUlc2R = _003C_003Ec__DisplayClass78_.c.cC6Jc7CXrOm + 90.0;
		List<PartSolid> result = TM4eoofMUyD((System.Collections.Generic.IEnumerable<PartSolid>)TM4eoofMUyD((System.Collections.Generic.IEnumerable<PartSolid>)list_0, _003C_003Ec__DisplayClass78_.d52J3ow5QkU.Normal, _003C_003Ec__DisplayClass78_.p37J3F02Hii), V3.UnitZ, num3);
		list_1.Add(new Action(_003C_003Ec__DisplayClass78_.V9UJ3gHuhKP));
		return result;
	}

	private void eDpekV32hmd(StairPart stairPart_0, StairFlightGeometry stairFlightGeometry_0, StairLandingGeometry stairLandingGeometry_0, double double_12, double double_13, double double_14, Func<double, double> func_0, double double_15)
	{
		double num = NtyeorcU5KW(stairLandingGeometry_0);
		double finPlateThicknessMm = XsuekEy7K7o.FinPlateThicknessMm;
		double sectionWidthMm = Td7ekYK9j9V.SectionWidthMm;
		double num2 = (func_0.Invoke(double_13 + double_14 * 100.0) - func_0.Invoke(double_13)) / 100.0 * double_14;
		double num3 = ((num2 <= 1E-06) ? 150.0 : Math.Max(60.0, (num + finPlateThicknessMm + double_15 - func_0.Invoke(double_13)) / num2));
		double num4 = double_13 - double_14 * 10.0;
		double num5 = double_13 + double_14 * (num3 + 10.0);
		double num6 = sectionWidthMm / 2.0 + 40.0;
		StairPart StairPart = f8ieovsYgxV(StairPartRole.StringerBasePlate, "Bản mã đế chân xương", SteelStairSolidBuilder.Box(Math.Min(num4, num5), double_12 - num6, num, Math.Max(num4, num5), double_12 + num6, num + finPlateThicknessMm), finPlateThicknessMm, 2.0 * num6, Math.Abs(num5 - num4));
		double x = Omieo0M1wpU(stairLandingGeometry_0);
		StairJoint stairJoint = HwAeoh3pmRj(StairJointType.StringerToBeam, "Chân xương thang - tựa cánh dầm chiếu nghỉ (bản đế, 2 bu lông)", new V3(x, double_12, num), V3.UnitY, 380.0, stairPart_0.Spec + "|" + StairPart.Spec, stairPart_0, StairPart);
		stairJoint.FlightIndex = stairFlightGeometry_0.FlightIndex;
		stairJoint.LandingIndex = stairLandingGeometry_0.StationIndex;
		stairJoint.Note = "HÀN GÓC h=6 BẢN ĐẾ CHÂN XƯƠNG";
		double num7 = sectionWidthMm / 2.0 + 20.0;
		V3[] ienumerable_ = new V3[2]
		{
			new V3(x, double_12 - num7, num + finPlateThicknessMm),
			new V3(x, double_12 + num7, num + finPlateThicknessMm)
		};
		vvIeoGuHriq(stairJoint, ienumerable_, new V3(0.0, 0.0, -1.0), XsuekEy7K7o.BoltDiameterMm, finPlateThicknessMm + PHRekFZFTIU.FlangeThicknessMm);
	}

	private void X2IekneYkeY(StairPart stairPart_0, StairFlightGeometry stairFlightGeometry_0, double double_12, double double_13, double double_14, Func<double, double> func_0, double double_15)
	{
		double stringerBasePlateThicknessMm = XsuekEy7K7o.StringerBasePlateThicknessMm;
		bool flag = XsuekEy7K7o.FootKind == StairFootKind.EmbedPlate;
		bool flag2 = XsuekEy7K7o.FootKind == StairFootKind.ChemAnchors;
		double num = ((!flag) ? stringerBasePlateThicknessMm : 0.0);
		double sectionWidthMm = Td7ekYK9j9V.SectionWidthMm;
		double num2 = (func_0.Invoke(double_13 + double_14 * 100.0) - func_0.Invoke(double_13)) / 100.0 * double_14;
		double num3 = ((num2 <= 1E-06) ? 200.0 : Math.Max(80.0, (num + double_15 - func_0.Invoke(double_13)) / num2));
		double num4 = double_13 - double_14 * 60.0;
		double num5 = double_13 + double_14 * (num3 + 60.0);
		double num6 = sectionWidthMm / 2.0 + ((!flag) ? 60.0 : 80.0);
		double minZ = ((!flag) ? 0.0 : (0.0 - stringerBasePlateThicknessMm));
		double maxZ = ((!flag) ? stringerBasePlateThicknessMm : 0.0);
		StairPart StairPart = ((!flag) ? f8ieovsYgxV(StairPartRole.StringerBasePlate, "Bản đế chân xương thang", SteelStairSolidBuilder.Box(Math.Min(num4, num5), double_12 - num6, minZ, Math.Max(num4, num5), double_12 + num6, maxZ), stringerBasePlateThicknessMm, 2.0 * num6, Math.Abs(num5 - num4)) : f8ieovsYgxV(StairPartRole.EmbedPlate, "Bản mã chôn sẵn chân xương", SteelStairSolidBuilder.Box(Math.Min(num4, num5), double_12 - num6, minZ, Math.Max(num4, num5), double_12 + num6, maxZ), stringerBasePlateThicknessMm, 2.0 * num6, Math.Abs(num5 - num4)));
		string string_ = (flag ? "Chân xương thang - bản mã chôn sẵn trong BTCT (hàn tại hiện trường)" : ((!flag2) ? "Chân xương thang tại mặt đất (bản đế + 2 bu lông neo)" : "Chân xương thang - bản đế + 2 bu lông hóa chất vào sàn BTCT"));
		StairJoint stairJoint = HwAeoh3pmRj(StairJointType.StringerBase, string_, new V3((num4 + num5) / 2.0, double_12, 0.0), V3.UnitY, 400.0, string.Concat(new string[5]
		{
			stairPart_0.Spec,
			"|",
			StairPart.Spec,
			"|",
			((object)XsuekEy7K7o.FootKind/*cast due to .constrained prefix*/).ToString()
		}), stairPart_0, StairPart);
		stairJoint.FlightIndex = stairFlightGeometry_0.FlightIndex;
		double num7 = (num4 + num5) / 2.0;
		double[] array;
		if (!flag)
		{
			List<V3> val = new List<V3>();
			array = new double[2] { -1.0, 1.0 };
			foreach (double num8 in array)
			{
				val.Add(new V3(num7, double_12 + num8 * (sectionWidthMm / 2.0 + 30.0), stringerBasePlateThicknessMm));
			}
			TXsekGeEdEf(stairJoint, (System.Collections.Generic.IEnumerable<V3>)val, stringerBasePlateThicknessMm, 16.0, (!flag2) ? 250.0 : 125.0, flag2);
			if (flag2)
			{
				stairJoint.Note = "BU LÔNG HÓA CHẤT M16 NEO SÂU 125 VÀO SÀN BTCT";
			}
			return;
		}
		double num9 = Math.Abs(num5 - num4) / 2.0 - 40.0;
		array = new double[2] { -1.0, 1.0 };
		foreach (double num10 in array)
		{
			double[] array2 = new double[2] { -1.0, 1.0 };
			foreach (double num11 in array2)
			{
				V3 v3_ = new V3(num7 + num10 * num9, double_12 + num11 * (num6 - 40.0), 0.0 - stringerBasePlateThicknessMm);
				StairPart stairPart2 = EfTeoDBrSs3(StairPartRole.AnchorBolt, PartKind.Bolt, "RÂU NEO D12 L=200", "Râu neo bản mã chôn", new PartSolid[1] { SolidPrimitiveBuilder.FnxTDHwt3cN(v3_, V3.UnitZ, 6.0, -200.0, 0.0, 12) });
				stairPart2.LengthMm = 200.0;
				stairPart2.MassKg = 0.1775628167808951;
				stairPart2.Signature = "Stud|" + stairPart2.Spec;
				stairPart2.JointId = stairJoint.Id;
				stairJoint.PartIds.Add(stairPart2.Id);
			}
		}
		stairJoint.Note = "BẢN MÃ CHÔN SẴN PL" + LyGeo6YjeC6(stringerBasePlateThicknessMm) + " + 4 RÂU NEO D12 - ĐỔ BT CÙNG SÀN - HÀN CHÂN XƯƠNG h=6 BAO QUANH";
	}

	private void ULAeksGYdiR()
	{
		jG9eAjLsUmw = XsuekEy7K7o.StringerLandingKind == StairStringerLandingKind.Kinked;
		uE6eANX0Di5 = XsuekEy7K7o.TreadPosition == StairTreadPosition.OnTopBrackets;
		HBWeAchatXl = XsuekEy7K7o.LandingSupportKind;
	}

	[IteratorStateMachine(typeof(_003CColumnYs_003Ed__91))]
	private System.Collections.Generic.IEnumerable<double> l0IekHYkniQ()
	{
		if (aYOekaUmMAP.CreateColumns)
		{
			switch (HBWeAchatXl)
			{
			case StairLandingSupportKind.WallAtEnd:
				break;
			default:
				yield return vBcektIGYJ4;
				yield return PZqeAnwqWpP;
				break;
			case StairLandingSupportKind.WallSideA:
				yield return PZqeAnwqWpP;
				break;
			}
		}
	}

	private bool RHoekUeLOvB(double double_12)
	{
		_003C_003Ec__DisplayClass92_0 _003C_003Ec__DisplayClass92_ = new _003C_003Ec__DisplayClass92_0();
		_003C_003Ec__DisplayClass92_.w0eJZHqhKjD = double_12;
		return Enumerable.Any<double>(l0IekHYkniQ(), (Func<double, bool>)_003C_003Ec__DisplayClass92_.m8CJZsntFjG);
	}

	private double IXnekLHheH1()
	{
		return Math.Max(Math.Max(PHRekFZFTIU.SectionWidthMm, z79eAi7ac6f), Td7ekYK9j9V.SectionWidthMm) / 2.0;
	}

	private BjAW7eJcRqw9KcacCPfL gxFekC58ELm()
	{
		double num = vBcektIGYJ4 - IXnekLHheH1() - XsuekEy7K7o.WallClearanceMm;
		if (OHOeAZ4VH0J.Add("A"))
		{
			YqBek4OYW1v.WallRects.Add(new double[4]
			{
				-600.0,
				num - XsuekEy7K7o.WallThicknessMm,
				JveekpIFcya + 600.0,
				num
			});
		}
		return new BjAW7eJcRqw9KcacCPfL
		{
			Normal = V3.UnitY,
			DG2JcDn7RK9 = num,
			uRUJcb7q1C9 = num,
			DrrJcvyFfox = 0.0,
			HOGJc2YJ9yh = true,
			Label = "tường BTCT"
		};
	}

	private BjAW7eJcRqw9KcacCPfL F2DekiueC3Z(StairLandingGeometry stairLandingGeometry_0)
	{
		double num = wXMeo2iXnDn(stairLandingGeometry_0);
		double num2 = fyLeoXu3hw4(stairLandingGeometry_0) - num * (Math.Max(PHRekFZFTIU.SectionWidthMm, z79eAi7ac6f) / 2.0 + XsuekEy7K7o.WallClearanceMm);
		string text = (stairLandingGeometry_0.IsLeft ? "L" : "R");
		if (OHOeAZ4VH0J.Add(text))
		{
			double num3 = num2;
			double num4 = num2 - num * XsuekEy7K7o.WallThicknessMm;
			YqBek4OYW1v.WallRects.Add(new double[4]
			{
				Math.Min(num3, num4),
				vBcektIGYJ4 - 600.0,
				Math.Max(num3, num4),
				PZqeAnwqWpP + 600.0
			});
		}
		return new BjAW7eJcRqw9KcacCPfL
		{
			Normal = new V3(num, 0.0, 0.0),
			DG2JcDn7RK9 = num * num2,
			uRUJcb7q1C9 = num * num2,
			DrrJcvyFfox = 0.0,
			HOGJc2YJ9yh = true,
			Label = "tường BTCT"
		};
	}

	private StairJointType DaCeke9gdUX(BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0)
	{
		if (bjAW7eJcRqw9KcacCPfL_0.HOGJc2YJ9yh)
		{
			return StairJointType.BeamToWall;
		}
		if (bjAW7eJcRqw9KcacCPfL_0.YQiJc0STAhK <= 0.0)
		{
			if (bjAW7eJcRqw9KcacCPfL_0.Label == "bụng cột" || bjAW7eJcRqw9KcacCPfL_0.Label == "mặt cột")
			{
				return StairJointType.BeamToColumnWeb;
			}
			return StairJointType.BeamToBeam;
		}
		return StairJointType.BeamToColumnFlange;
	}

	private bool[] DHZeklSqp06(StairLandingGeometry stairLandingGeometry_0)
	{
		_003C_003Ec__DisplayClass97_0 _003C_003Ec__DisplayClass97_ = new _003C_003Ec__DisplayClass97_0();
		_003C_003Ec__DisplayClass97_.iNXJZLOZGkU = stairLandingGeometry_0;
		bool[] array = new bool[4];
		double[] lines = Lines;
		System.Collections.Generic.IEnumerator<StairFlightGeometry> enumerator = Enumerable.Where<StairFlightGeometry>((System.Collections.Generic.IEnumerable<StairFlightGeometry>)hNJekK8v2o0.Flights, _003C_003Ec__DisplayClass97_.uYRJZCo6Wpk ?? (_003C_003Ec__DisplayClass97_.uYRJZCo6Wpk = _003C_003Ec__DisplayClass97_.WOWJZUm8wG7)).GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				StairFlightGeometry current = enumerator.Current;
				double[] array2 = new double[2] { current.StringerYA, current.StringerYB };
				foreach (double num in array2)
				{
					for (int j = 0; j < 4; j++)
					{
						if (!(Math.Abs(lines[j] - num) >= 1.0))
						{
							array[j] = true;
						}
					}
				}
			}
			return array;
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	private void HDRekMU8fsc(StairLandingGeometry stairLandingGeometry_0)
	{
		double num = NtyeorcU5KW(stairLandingGeometry_0);
		double num2 = fyLeoXu3hw4(stairLandingGeometry_0);
		double num3 = Omieo0M1wpU(stairLandingGeometry_0);
		double num4 = wXMeo2iXnDn(stairLandingGeometry_0);
		double sectionWidthMm = PHRekFZFTIU.SectionWidthMm;
		double fitGapMm = XsuekEy7K7o.FitGapMm;
		double sectionHeightMm = F7dekAb98VX.SectionHeightMm;
		double webThicknessMm = F7dekAb98VX.WebThicknessMm;
		double flangeThicknessMm = F7dekAb98VX.FlangeThicknessMm;
		double sectionWidthMm2 = F7dekAb98VX.SectionWidthMm;
		bool flag;
		double num5 = ((flag = F7dekAb98VX.SectionKind == SteelStairSectionKind.IShape || F7dekAb98VX.SectionKind == SteelStairSectionKind.Channel) ? (webThicknessMm / 2.0) : (sectionWidthMm2 / 2.0));
		double num6 = (flag ? webThicknessMm : ((F7dekAb98VX.SectionKind != SteelStairSectionKind.Hollow) ? 20.0 : webThicknessMm));
		string label = (flag ? "bụng cột" : "mặt cột");
		int stationIndex = stairLandingGeometry_0.StationIndex;
		double num7 = Math.Max(sectionWidthMm, z79eAi7ac6f) / 2.0 + fitGapMm;
		OHJg8EJcdggDXUH4bPvx oHJg8EJcdggDXUH4bPvx = new OHJg8EJcdggDXUH4bPvx
		{
			Landing = stairLandingGeometry_0,
			jueJcpFC5sb = num,
			S = num4,
			NedJctTE9RH = num2,
			T9PJczlFeIm = num3
		};
		mRneATXDjrF[stationIndex] = oHJg8EJcdggDXUH4bPvx;
		bool flag2 = HBWeAchatXl == StairLandingSupportKind.WallSideA;
		bool flag3 = HBWeAchatXl == StairLandingSupportKind.WallAtEnd;
		BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL = (flag2 ? gxFekC58ELm() : null);
		BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL2 = null;
		if (!jG9eAjLsUmw)
		{
			double y = (flag2 ? (bjAW7eJcRqw9KcacCPfL.DG2JcDn7RK9 + EndOffset(bjAW7eJcRqw9KcacCPfL)) : (vBcektIGYJ4 - num7));
			V3 v = new V3(0.0, y, num);
			V3 v2 = new V3(0.0, PZqeAnwqWpP + num7, num);
			PaeaPAJcfjHZrob1DHVZ paeaPAJcfjHZrob1DHVZ;
			BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL3;
			if (p7ceAlXVb1J)
			{
				double num8 = num3 + num4 * sectionWidthMm / 2.0;
				double x = num8 - num4 * CWoeA9cy1Ko / 2.0;
				paeaPAJcfjHZrob1DHVZ = KVZeog1507O(StairPartRole.InnerBeam, "Dầm đỡ xương thang (thép chấn L)", new V3(x, v.Y, num), new V3(x, v2.Y, num), bool_4: true, SteelStairSolidBuilder.BentShape.LBottom, SiueAMP6iXL, CWoeA9cy1Ko, zHbeAxNJNSf, new V3(0.0 - num4, 0.0, 0.0), 0.0, 0.0, "S");
				double num9 = num - SiueAMP6iXL;
				bjAW7eJcRqw9KcacCPfL2 = new BjAW7eJcRqw9KcacCPfL
				{
					Part = paeaPAJcfjHZrob1DHVZ.Part,
					Normal = new V3(0.0 - num4, 0.0, 0.0),
					DrrJcvyFfox = nAPeAsvFnHV,
					Top = num,
					Bottom = num9,
					jEEJcBp0fNt = num9 + nAPeAsvFnHV + fitGapMm,
					h0MJcGj6j0B = num - fitGapMm,
					d3RJcQkwmdD = true,
					F3dJc6Uf20n = num9 + nAPeAsvFnHV,
					Q87JcreZfvX = nAPeAsvFnHV,
					Label = "dầm đỡ chấn L"
				};
				bjAW7eJcRqw9KcacCPfL2.DG2JcDn7RK9 = (0.0 - num4) * (num8 - num4 * nAPeAsvFnHV);
				bjAW7eJcRqw9KcacCPfL2.uRUJcb7q1C9 = bjAW7eJcRqw9KcacCPfL2.DG2JcDn7RK9;
				bjAW7eJcRqw9KcacCPfL2.f97JcXnY3sb = (0.0 - num4) * (num8 - num4 * CWoeA9cy1Ko);
				bjAW7eJcRqw9KcacCPfL3 = new BjAW7eJcRqw9KcacCPfL
				{
					Part = paeaPAJcfjHZrob1DHVZ.Part,
					Normal = new V3(num4, 0.0, 0.0),
					DG2JcDn7RK9 = num4 * num8,
					uRUJcb7q1C9 = num4 * num8,
					DrrJcvyFfox = nAPeAsvFnHV,
					Top = num,
					Bottom = num9,
					jEEJcBp0fNt = num9 + fitGapMm,
					h0MJcGj6j0B = num - fitGapMm,
					Label = "dầm đỡ chấn L"
				};
				if (Math.Abs(bjAW7eJcRqw9KcacCPfL2.F3dJc6Uf20n - (num - PZWeACPmJ17)) > 1.0)
				{
					bjAW7eJcRqw9KcacCPfL2.d3RJcQkwmdD = false;
					vTbeoFDFftO("Chiều cao dầm đỡ chấn L không khớp đáy dầm khung: dầm khung không tựa lên gối, chỉ nối bằng bản mã / ke.");
				}
			}
			else
			{
				paeaPAJcfjHZrob1DHVZ = KVZeog1507O(StairPartRole.InnerBeam, "Dầm ngang đỡ xương thang", new V3(num3, v.Y, num), new V3(num3, v2.Y, num), bool_4: false, SteelStairSolidBuilder.BentShape.C, PHRekFZFTIU.SectionHeightMm, sectionWidthMm, PHRekFZFTIU, new V3(0.0 - num4, 0.0, 0.0), 0.0, 0.0, string.Empty);
				bjAW7eJcRqw9KcacCPfL2 = Yrxeo1F6Wdl(paeaPAJcfjHZrob1DHVZ.Part, num3, num, 0.0 - num4, 0.0 - num4);
				bjAW7eJcRqw9KcacCPfL3 = Yrxeo1F6Wdl(paeaPAJcfjHZrob1DHVZ.Part, num3, num, num4, 0.0 - num4);
			}
			paeaPAJcfjHZrob1DHVZ.Part.LandingIndex = stationIndex;
			paeaPAJcfjHZrob1DHVZ.Part.StoryIndex = stairLandingGeometry_0.StoryIndex;
			r8oeAmJni1f[stationIndex] = bjAW7eJcRqw9KcacCPfL3;
			if (flag2)
			{
				vGTeoK6fCOY(paeaPAJcfjHZrob1DHVZ, bool_4: true, bjAW7eJcRqw9KcacCPfL, StairJointType.BeamToWall, new V3(0.0 - num4, 0.0, 0.0), stationIndex);
			}
		}
		BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL4;
		if (flag3)
		{
			bjAW7eJcRqw9KcacCPfL4 = F2DekiueC3Z(stairLandingGeometry_0);
		}
		else
		{
			BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL5 = null;
			BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL6 = null;
			if (!flag2)
			{
				if (RHoekUeLOvB(vBcektIGYJ4))
				{
					bjAW7eJcRqw9KcacCPfL5 = new BjAW7eJcRqw9KcacCPfL
					{
						Normal = V3.UnitY,
						DG2JcDn7RK9 = vBcektIGYJ4 + num5,
						uRUJcb7q1C9 = vBcektIGYJ4 + num5,
						DrrJcvyFfox = num6,
						Label = label
					};
				}
			}
			else
			{
				bjAW7eJcRqw9KcacCPfL5 = bjAW7eJcRqw9KcacCPfL;
			}
			if (RHoekUeLOvB(PZqeAnwqWpP))
			{
				bjAW7eJcRqw9KcacCPfL6 = new BjAW7eJcRqw9KcacCPfL
				{
					Normal = -V3.UnitY,
					DG2JcDn7RK9 = 0.0 - (PZqeAnwqWpP - num5),
					uRUJcb7q1C9 = 0.0 - (PZqeAnwqWpP - num5),
					DrrJcvyFfox = num6,
					Label = label
				};
			}
			double y2 = ((bjAW7eJcRqw9KcacCPfL5 == null) ? (vBcektIGYJ4 - num7) : (bjAW7eJcRqw9KcacCPfL5.DG2JcDn7RK9 + EndOffset(bjAW7eJcRqw9KcacCPfL5)));
			double y3 = ((bjAW7eJcRqw9KcacCPfL6 != null) ? (0.0 - (bjAW7eJcRqw9KcacCPfL6.DG2JcDn7RK9 + EndOffset(bjAW7eJcRqw9KcacCPfL6))) : (PZqeAnwqWpP + num7));
			PaeaPAJcfjHZrob1DHVZ paeaPAJcfjHZrob1DHVZ2 = KVZeog1507O(StairPartRole.OuterBeam, (!y8VeAUnj1lq) ? "Dầm ngang chiếu nghỉ" : "Dầm ngang chiếu nghỉ (thép chấn)", new V3(num2, y2, num), new V3(num2, y3, num), y8VeAUnj1lq, HFjeALvO5Xg, PZWeACPmJ17, z79eAi7ac6f, nkweAe57itg, new V3(num4, 0.0, 0.0), 0.0, 0.0, string.Empty);
			paeaPAJcfjHZrob1DHVZ2.Part.LandingIndex = stationIndex;
			paeaPAJcfjHZrob1DHVZ2.Part.StoryIndex = stairLandingGeometry_0.StoryIndex;
			if (bjAW7eJcRqw9KcacCPfL5 != null)
			{
				vGTeoK6fCOY(paeaPAJcfjHZrob1DHVZ2, bool_4: true, bjAW7eJcRqw9KcacCPfL5, DaCeke9gdUX(bjAW7eJcRqw9KcacCPfL5), new V3(0.0 - num4, 0.0, 0.0), stationIndex);
			}
			if (bjAW7eJcRqw9KcacCPfL6 != null)
			{
				vGTeoK6fCOY(paeaPAJcfjHZrob1DHVZ2, bool_4: false, bjAW7eJcRqw9KcacCPfL6, DaCeke9gdUX(bjAW7eJcRqw9KcacCPfL6), new V3(0.0 - num4, 0.0, 0.0), stationIndex);
			}
			bjAW7eJcRqw9KcacCPfL4 = (y8VeAUnj1lq ? HJaeo76Kcjx(paeaPAJcfjHZrob1DHVZ2.Part, num2, num, num4) : Yrxeo1F6Wdl(paeaPAJcfjHZrob1DHVZ2.Part, num2, num, num4, num4));
		}
		double[] lines = Lines;
		bool[] array = (jG9eAjLsUmw ? DHZeklSqp06(stairLandingGeometry_0) : new bool[4]);
		for (int i = 0; i < 4; i++)
		{
			double num10 = lines[i];
			bool flag4;
			if (!(flag4 = i == 0 || i == 3) && (!(num10 - vBcektIGYJ4 >= Math.Max(sectionWidthMm, z79eAi7ac6f)) || PZqeAnwqWpP - num10 < Math.Max(sectionWidthMm, z79eAi7ac6f)))
			{
				continue;
			}
			BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL7 = ((!(!flag3 && flag4) || !RHoekUeLOvB(num10)) ? bjAW7eJcRqw9KcacCPfL4 : new BjAW7eJcRqw9KcacCPfL
			{
				Normal = new V3(num4, 0.0, 0.0),
				DG2JcDn7RK9 = num4 * num2 + sectionHeightMm / 2.0,
				uRUJcb7q1C9 = num4 * num2 + sectionHeightMm / 2.0,
				DrrJcvyFfox = (flag ? flangeThicknessMm : num6),
				YQiJc0STAhK = sectionWidthMm2,
				Label = ((!flag) ? "mặt cột" : "cánh cột")
			});
			oHJg8EJcdggDXUH4bPvx.e4sJTVQOfgx[i] = bjAW7eJcRqw9KcacCPfL7;
			if (array[i])
			{
				oHJg8EJcdggDXUH4bPvx.G7dJTnbupb7[i] = true;
				continue;
			}
			V3 v3 = ((num10 > (vBcektIGYJ4 + PZqeAnwqWpP) / 2.0) ? (-V3.UnitY) : V3.UnitY);
			if (i == 1)
			{
				v3 = -V3.UnitY;
			}
			if (i == 2)
			{
				v3 = V3.UnitY;
			}
			StairPartRole stairPartRole_ = (flag4 ? StairPartRole.EdgeBeam : StairPartRole.MidBeam);
			string string_ = ((!flag4) ? "Dầm dọc giữa chiếu nghỉ" : "Dầm biên chiếu nghỉ") + (y8VeAUnj1lq ? " (thép chấn)" : string.Empty);
			PaeaPAJcfjHZrob1DHVZ paeaPAJcfjHZrob1DHVZ3;
			if (!jG9eAjLsUmw)
			{
				paeaPAJcfjHZrob1DHVZ3 = jAyeoqNDDom(stairPartRole_, string_, num10, num, bjAW7eJcRqw9KcacCPfL7, bjAW7eJcRqw9KcacCPfL2, v3);
			}
			else
			{
				double num11 = EndOffset(bjAW7eJcRqw9KcacCPfL7);
				double x2 = (bjAW7eJcRqw9KcacCPfL7.DG2JcDn7RK9 + num11) * bjAW7eJcRqw9KcacCPfL7.Normal.X;
				double x3 = num3 + num4 * sectionWidthMm / 2.0;
				paeaPAJcfjHZrob1DHVZ3 = KVZeog1507O(stairPartRole_, string_, new V3(x2, num10, num), new V3(x3, num10, num), y8VeAUnj1lq, HFjeALvO5Xg, PZWeACPmJ17, z79eAi7ac6f, nkweAe57itg, v3, JX8eoOuf8X3(bjAW7eJcRqw9KcacCPfL7, num11), 0.0, string.Empty);
			}
			paeaPAJcfjHZrob1DHVZ3.Part.LandingIndex = stationIndex;
			paeaPAJcfjHZrob1DHVZ3.Part.StoryIndex = stairLandingGeometry_0.StoryIndex;
			V3 v3_ = ((num10 > (vBcektIGYJ4 + PZqeAnwqWpP) / 2.0) ? (-V3.UnitY) : V3.UnitY);
			vGTeoK6fCOY(paeaPAJcfjHZrob1DHVZ3, bool_4: true, bjAW7eJcRqw9KcacCPfL7, DaCeke9gdUX(bjAW7eJcRqw9KcacCPfL7), v3_, stationIndex);
			if (!jG9eAjLsUmw)
			{
				vGTeoK6fCOY(paeaPAJcfjHZrob1DHVZ3, bool_4: false, bjAW7eJcRqw9KcacCPfL2, StairJointType.BeamToBeam, v3_, stationIndex);
			}
			oHJg8EJcdggDXUH4bPvx.Members[i] = paeaPAJcfjHZrob1DHVZ3;
		}
	}

	private string Fmpek92Rn6u(DumgtoJcSF30v0K780H1 dumgtoJcSF30v0K780H1_0, List<PartSolid> list_0, StairLandingGeometry stairLandingGeometry_0, bool bool_4, List<Action> list_1)
	{
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Expected O, but got Unknown
		_003C_003Ec__DisplayClass99_0 _003C_003Ec__DisplayClass99_ = new _003C_003Ec__DisplayClass99_0();
		_003C_003Ec__DisplayClass99_.c = dumgtoJcSF30v0K780H1_0;
		_003C_003Ec__DisplayClass99_.ipTJZ9DOeyK = this;
		_003C_003Ec__DisplayClass99_.bckJZJQg2Kw = bool_4;
		if (mRneATXDjrF.TryGetValue(stairLandingGeometry_0.StationIndex, out _003C_003Ec__DisplayClass99_.roZJZmIf26M))
		{
			double[] lines = Lines;
			_003C_003Ec__DisplayClass99_.mGwJZjsQ2We = System.Array.FindIndex<double>(lines, (Predicate<double>)_003C_003Ec__DisplayClass99_.vO6JZia5MO3);
			if (_003C_003Ec__DisplayClass99_.mGwJZjsQ2We < 0 || _003C_003Ec__DisplayClass99_.roZJZmIf26M.e4sJTVQOfgx[_003C_003Ec__DisplayClass99_.mGwJZjsQ2We] == null)
			{
				return "?";
			}
			_003C_003Ec__DisplayClass99_.r7CJZxn5BVn = _003C_003Ec__DisplayClass99_.roZJZmIf26M.jueJcpFC5sb;
			_003C_003Ec__DisplayClass99_.mXaJZZPTs9v = _003C_003Ec__DisplayClass99_.c.DVnJcEM7aQ6.Invoke(_003C_003Ec__DisplayClass99_.r7CJZxn5BVn);
			V3 v = new V3(_003C_003Ec__DisplayClass99_.mXaJZZPTs9v, _003C_003Ec__DisplayClass99_.c.Y, _003C_003Ec__DisplayClass99_.r7CJZxn5BVn);
			double num = ((!_003C_003Ec__DisplayClass99_.bckJZJQg2Kw) ? (0.0 - _003C_003Ec__DisplayClass99_.c.fkiJc5wM7LX) : _003C_003Ec__DisplayClass99_.c.fkiJc5wM7LX);
			_003C_003Ec__DisplayClass99_.dDAJZNTLbyZ = _003C_003Ec__DisplayClass99_.roZJZmIf26M.e4sJTVQOfgx[_003C_003Ec__DisplayClass99_.mGwJZjsQ2We];
			double num2 = EndOffset(_003C_003Ec__DisplayClass99_.dDAJZNTLbyZ);
			double num3 = (_003C_003Ec__DisplayClass99_.dDAJZNTLbyZ.DG2JcDn7RK9 + num2) * _003C_003Ec__DisplayClass99_.dDAJZNTLbyZ.Normal.X;
			if ((num3 - _003C_003Ec__DisplayClass99_.mXaJZZPTs9v) * num > 50.0)
			{
				V3 end = new V3(num3, _003C_003Ec__DisplayClass99_.c.Y, _003C_003Ec__DisplayClass99_.r7CJZxn5BVn);
				_003C_003Ec__DisplayClass99_.SryJZlsmFo6 = MemberAxisFrame.Create(v, end, V3.UnitZ);
				_003C_003Ec__DisplayClass99_.ViTJZMLhqt7 = SteelStairSolidBuilder.afMe4tVOKpm(_003C_003Ec__DisplayClass99_.SryJZlsmFo6, new V3(0.0, 0.0 - _003C_003Ec__DisplayClass99_.c.KlfJc8XGN1O, 0.0));
				double num4 = JX8eoOuf8X3(_003C_003Ec__DisplayClass99_.dDAJZNTLbyZ, num2);
				List<PartSolid> obj;
				if (!(num4 <= 0.5))
				{
					obj = SteelStairSolidBuilder.yOfeosM9Wx7(_003C_003Ec__DisplayClass99_.SryJZlsmFo6, Td7ekYK9j9V, _003C_003Ec__DisplayClass99_.ViTJZMLhqt7, 0.0 - _003C_003Ec__DisplayClass99_.c.B7UJcueJbv2, _003C_003Ec__DisplayClass99_.SryJZlsmFo6.Length, 0.0, num4);
				}
				else
				{
					obj = new List<PartSolid>();
					obj.Add(SteelStairSolidBuilder.g44eoVptfPZ(_003C_003Ec__DisplayClass99_.SryJZlsmFo6, Td7ekYK9j9V, _003C_003Ec__DisplayClass99_.ViTJZMLhqt7, bool_0: true, 0.0 - _003C_003Ec__DisplayClass99_.c.B7UJcueJbv2, _003C_003Ec__DisplayClass99_.SryJZlsmFo6.Length));
				}
				List<PartSolid> val = obj;
				if (XsuekEy7K7o.KinkJointKind != StairKinkJointKind.VerticalStep)
				{
					V3 v2 = ((!_003C_003Ec__DisplayClass99_.bckJZJQg2Kw) ? (-_003C_003Ec__DisplayClass99_.c.Axis) : _003C_003Ec__DisplayClass99_.c.Axis);
					_003C_003Ec__DisplayClass99_.b = new V3(num, 0.0, 0.0);
					_003C_003Ec__DisplayClass99_.JLYJZTq1K51 = XsuekEy7K7o.KinkJointKind;
					double num5 = Math.Acos(Math.Max(-1.0, Math.Min(1.0, V3.Dot(v2, _003C_003Ec__DisplayClass99_.b))));
					_003C_003Ec__DisplayClass99_.KTAJZ30qkky = Math.Max(Td7ekYK9j9V.SectionHeightMm * 1.5, XsuekEy7K7o.KinkBendRadiusMm);
					_003C_003Ec__DisplayClass99_.K8VJZPZdvDV = _003C_003Ec__DisplayClass99_.KTAJZ30qkky * Math.Tan(num5 / 2.0);
					if (_003C_003Ec__DisplayClass99_.JLYJZTq1K51 == StairKinkJointKind.RadiusBend && (!(num5 >= 0.001) || Math.Abs(num3 - _003C_003Ec__DisplayClass99_.mXaJZZPTs9v) < _003C_003Ec__DisplayClass99_.K8VJZPZdvDV + 100.0 || Math.Abs(_003C_003Ec__DisplayClass99_.c.z8iJcWrC9FP.EndX - _003C_003Ec__DisplayClass99_.c.z8iJcWrC9FP.StartX) / Math.Max(0.3, Math.Abs(_003C_003Ec__DisplayClass99_.c.Axis.X)) < 2.0 * _003C_003Ec__DisplayClass99_.K8VJZPZdvDV + 200.0))
					{
						YqBek4OYW1v.Warnings.Add("Xương gãy khúc: không đủ chiều dài để uốn cong R=" + LyGeo6YjeC6(_003C_003Ec__DisplayClass99_.KTAJZ30qkky) + " - dùng mối gập sắc.");
						_003C_003Ec__DisplayClass99_.JLYJZTq1K51 = StairKinkJointKind.NotchBend;
					}
					if (_003C_003Ec__DisplayClass99_.JLYJZTq1K51 != StairKinkJointKind.RadiusBend)
					{
						_003C_003Ec__DisplayClass99_2 _003C_003Ec__DisplayClass99_2 = new _003C_003Ec__DisplayClass99_2();
						_003C_003Ec__DisplayClass99_2.n = (v2 + _003C_003Ec__DisplayClass99_.b).Normalize();
						_003C_003Ec__DisplayClass99_2.SpkJZGZZMf3 = V3.Dot(v, _003C_003Ec__DisplayClass99_2.n);
						PartSolid partSolid = SteelStairSolidBuilder.Cut(list_0[0], -_003C_003Ec__DisplayClass99_2.n, 0.0 - _003C_003Ec__DisplayClass99_2.SpkJZGZZMf3);
						if (partSolid != null && partSolid.Faces.Count > 0)
						{
							list_0[0] = partSolid;
						}
						list_0.AddRange(Enumerable.Where<PartSolid>(Enumerable.Select<PartSolid, PartSolid>((System.Collections.Generic.IEnumerable<PartSolid>)val, (Func<PartSolid, PartSolid>)_003C_003Ec__DisplayClass99_2.eEpJZBlDvsi), _003C_003Ec._003C_003E9__99_5 ?? (_003C_003Ec._003C_003E9__99_5 = _003C_003Ec._003C_003E9._003CKinkEnd_003Eb__99_5)));
					}
					else
					{
						_003C_003Ec__DisplayClass99_1 _003C_003Ec__DisplayClass99_3 = new _003C_003Ec__DisplayClass99_1();
						_003C_003Ec__DisplayClass99_3.OOiJZvp9LOd = _003C_003Ec__DisplayClass99_;
						V3 v3 = v - v2 * _003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.K8VJZPZdvDV;
						_003C_003Ec__DisplayClass99_3.AVOJZbI6VTt = v + _003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.b * _003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.K8VJZPZdvDV;
						V3 v4 = (_003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.b - v2).Normalize();
						V3 v5 = v + v4 * (_003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.KTAJZ30qkky / Math.Cos(num5 / 2.0));
						V3 v6 = (v3 - v5) * (1.0 / _003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.KTAJZ30qkky);
						V3 v7 = (_003C_003Ec__DisplayClass99_3.AVOJZbI6VTt - v5) * (1.0 / _003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.KTAJZ30qkky);
						int num6 = Math.Max(6, (int)Math.Ceiling(num5 * 180.0 / Math.PI / 3.0));
						List<PlaneFrame> val2 = new List<PlaneFrame>();
						double double_ = 1.0;
						for (int i = 0; i <= num6; i++)
						{
							double num7 = (double)i / (double)num6;
							double num8 = Math.Sin((1.0 - num7) * num5) / Math.Sin(num5);
							double num9 = Math.Sin(num7 * num5) / Math.Sin(num5);
							V3 v8 = v5 + (v6 * num8 + v7 * num9) * _003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.KTAJZ30qkky;
							V3 v9 = (v2 * num8 + _003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.b * num9).Normalize();
							MemberAxisFrame nMXJ29e4oT6q5NI3450r_ = MemberAxisFrame.Create(v8, v8 + v9 * 100.0, V3.UnitZ);
							if (i == 0)
							{
								double_ = SteelStairSolidBuilder.afMe4tVOKpm(nMXJ29e4oT6q5NI3450r_, new V3(0.0, 0.0 - _003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.c.KlfJc8XGN1O, 0.0));
							}
							val2.Add(nMXJ29e4oT6q5NI3450r_.BGOe4FIcZe2());
						}
						List<List<V2>> val3 = SteelStairSolidBuilder.z3Fe4zgvk1U(Td7ekYK9j9V, double_, bool_0: true);
						PartSolid partSolid2 = SteelStairSolidBuilder.nUieoefo5SP((System.Collections.Generic.IList<PlaneFrame>)val2, (System.Collections.Generic.IList<V2>)val3[0]);
						PartSolid partSolid3 = SteelStairSolidBuilder.Cut(list_0[0], -v2, 0.0 - V3.Dot(v2, v3));
						if (partSolid3 != null && partSolid3.Faces.Count > 0)
						{
							list_0[0] = partSolid3;
						}
						if (partSolid2.Faces.Count > 0)
						{
							list_0.Add(partSolid2);
						}
						list_0.AddRange(Enumerable.Where<PartSolid>(Enumerable.Select<PartSolid, PartSolid>((System.Collections.Generic.IEnumerable<PartSolid>)val, (Func<PartSolid, PartSolid>)_003C_003Ec__DisplayClass99_3.AEKJZDrfxWC), _003C_003Ec._003C_003E9__99_3 ?? (_003C_003Ec._003C_003E9__99_3 = _003C_003Ec._003C_003E9._003CKinkEnd_003Eb__99_3)));
						_003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.c.JOhJckNvYj2 -= 2.0 * _003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.K8VJZPZdvDV - _003C_003Ec__DisplayClass99_3.OOiJZvp9LOd.KTAJZ30qkky * num5;
					}
					if (_003C_003Ec__DisplayClass99_.bckJZJQg2Kw && uE6eANX0Di5)
					{
						((double?[])_003C_003Ec__DisplayClass99_.roZJZmIf26M.bZJJTsCY4hi)[_003C_003Ec__DisplayClass99_.mGwJZjsQ2We] = ((_003C_003Ec__DisplayClass99_.JLYJZTq1K51 != StairKinkJointKind.RadiusBend) ? _003C_003Ec__DisplayClass99_.mXaJZZPTs9v : (_003C_003Ec__DisplayClass99_.mXaJZZPTs9v + num * _003C_003Ec__DisplayClass99_.K8VJZPZdvDV));
					}
					if (_003C_003Ec__DisplayClass99_.bckJZJQg2Kw && uE6eANX0Di5)
					{
						_003C_003Ec__DisplayClass99_.roZJZmIf26M.p8PJTHS6OUx = true;
					}
					if (!_003C_003Ec__DisplayClass99_.bckJZJQg2Kw)
					{
						((double?[])_003C_003Ec__DisplayClass99_.roZJZmIf26M.bZJJTsCY4hi)[_003C_003Ec__DisplayClass99_.mGwJZjsQ2We] = ((_003C_003Ec__DisplayClass99_.JLYJZTq1K51 != StairKinkJointKind.RadiusBend) ? (_003C_003Ec__DisplayClass99_.mXaJZZPTs9v + num * _003C_003Ec__DisplayClass99_.c.B7UJcueJbv2 * Math.Tan(num5 / 2.0)) : (_003C_003Ec__DisplayClass99_.mXaJZZPTs9v + num * _003C_003Ec__DisplayClass99_.K8VJZPZdvDV));
					}
					_003C_003Ec__DisplayClass99_.c.ASwJcoNxtXk++;
					_003C_003Ec__DisplayClass99_.c.JOhJckNvYj2 += Math.Abs(num3 - _003C_003Ec__DisplayClass99_.mXaJZZPTs9v);
					if (!_003C_003Ec__DisplayClass99_.bckJZJQg2Kw)
					{
						_003C_003Ec__DisplayClass99_.c.FeHJcYP1Xbf = v;
					}
					else
					{
						_003C_003Ec__DisplayClass99_.c.rXOJcFlxOZO = v;
					}
					double num10 = _003C_003Ec__DisplayClass99_.roZJZmIf26M.T9PJczlFeIm + _003C_003Ec__DisplayClass99_.roZJZmIf26M.S * PHRekFZFTIU.SectionWidthMm / 2.0;
					double num11 = Math.Max(stairLandingGeometry_0.MinX, Math.Min(_003C_003Ec__DisplayClass99_.mXaJZZPTs9v, num10));
					double num12 = Math.Min(stairLandingGeometry_0.MaxX, Math.Max(_003C_003Ec__DisplayClass99_.mXaJZZPTs9v, num10));
					if (!(num12 - num11 <= 1.0) && !_003C_003Ec__DisplayClass99_.bckJZJQg2Kw && !uE6eANX0Di5)
					{
						List<double[]> val4 = default(List<double[]>);
						if (!ngNeA30S6wC.TryGetValue(stairLandingGeometry_0.StationIndex, out val4))
						{
							val4 = (ngNeA30S6wC[stairLandingGeometry_0.StationIndex] = new List<double[]>());
						}
						val4.Add(new double[4]
						{
							num11 - 5.0,
							_003C_003Ec__DisplayClass99_.c.Y - _003C_003Ec__DisplayClass99_.c.cC6Jc7CXrOm / 2.0 - 5.0,
							num12 + 5.0,
							_003C_003Ec__DisplayClass99_.c.Y + _003C_003Ec__DisplayClass99_.c.cC6Jc7CXrOm / 2.0 + 5.0
						});
					}
					_003C_003Ec__DisplayClass99_.JcyJZcoVccN = stairLandingGeometry_0.StationIndex;
					_003C_003Ec__DisplayClass99_.y89JZRgaF0W = Math.Atan(Math.Abs(_003C_003Ec__DisplayClass99_.c.K)) * 180.0 / Math.PI;
					list_1.Add(new Action(_003C_003Ec__DisplayClass99_.nKgJZeaZijU));
					if (_003C_003Ec__DisplayClass99_.bckJZJQg2Kw)
					{
						return "KT";
					}
					return "KB";
				}
				return hS5ekxFwoSE(_003C_003Ec__DisplayClass99_.c, list_0, stairLandingGeometry_0, _003C_003Ec__DisplayClass99_.bckJZJQg2Kw, list_1, _003C_003Ec__DisplayClass99_.roZJZmIf26M, _003C_003Ec__DisplayClass99_.mGwJZjsQ2We, _003C_003Ec__DisplayClass99_.dDAJZNTLbyZ, num3, num);
			}
			return "?";
		}
		return "?";
	}

	private string hS5ekxFwoSE(DumgtoJcSF30v0K780H1 dumgtoJcSF30v0K780H1_0, List<PartSolid> list_0, StairLandingGeometry stairLandingGeometry_0, bool bool_4, List<Action> list_1, OHJg8EJcdggDXUH4bPvx ohjg8EJcdggDXUH4bPvx_0, int int_2, BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0, double double_12, double double_13)
	{
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Expected O, but got Unknown
		_003C_003Ec__DisplayClass100_0 _003C_003Ec__DisplayClass100_ = new _003C_003Ec__DisplayClass100_0();
		_003C_003Ec__DisplayClass100_.c = dumgtoJcSF30v0K780H1_0;
		_003C_003Ec__DisplayClass100_.EXrJTmMibpF = this;
		_003C_003Ec__DisplayClass100_.BNiJTjhUMRw = ohjg8EJcdggDXUH4bPvx_0;
		_003C_003Ec__DisplayClass100_.eCnJTN7YskV = int_2;
		_003C_003Ec__DisplayClass100_.RlxJTcUOnPs = bjAW7eJcRqw9KcacCPfL_0;
		_003C_003Ec__DisplayClass100_.CjfJTBuuW9K = bool_4;
		_003C_003Ec__DisplayClass100_.l9FJTxcUR6Q = _003C_003Ec__DisplayClass100_.BNiJTjhUMRw.jueJcpFC5sb;
		_003C_003Ec__DisplayClass100_.h = Td7ekYK9j9V.SectionHeightMm;
		double num = ((!_003C_003Ec__DisplayClass100_.CjfJTBuuW9K) ? _003C_003Ec__DisplayClass100_.c.z8iJcWrC9FP.StartX : _003C_003Ec__DisplayClass100_.c.z8iJcWrC9FP.EndX);
		V3 v = ((!_003C_003Ec__DisplayClass100_.CjfJTBuuW9K) ? (-_003C_003Ec__DisplayClass100_.c.Axis) : _003C_003Ec__DisplayClass100_.c.Axis);
		V3 v2 = new V3(double_13, 0.0, 0.0);
		_003C_003Ec__DisplayClass100_.OviJTDc9jY9 = _003C_003Ec__DisplayClass100_.l9FJTxcUR6Q - _003C_003Ec__DisplayClass100_.h / 2.0;
		_003C_003Ec__DisplayClass100_.vKZJTZjcJIr = num - double_13 * _003C_003Ec__DisplayClass100_.h / 2.0;
		_003C_003Ec__DisplayClass100_.WUJJTRPXkJ9 = new V3(_003C_003Ec__DisplayClass100_.vKZJTZjcJIr, _003C_003Ec__DisplayClass100_.c.Y, _003C_003Ec__DisplayClass100_.OviJTDc9jY9);
		_003C_003Ec__DisplayClass100_.OGBJTJtItg0 = new V3(_003C_003Ec__DisplayClass100_.vKZJTZjcJIr, _003C_003Ec__DisplayClass100_.c.Y, _003C_003Ec__DisplayClass100_.OtDJTeWeRmX(_003C_003Ec__DisplayClass100_.vKZJTZjcJIr));
		_003C_003Ec__DisplayClass100_.gF1JT3QkMHU = _003C_003Ec__DisplayClass100_.OGBJTJtItg0.Z - _003C_003Ec__DisplayClass100_.WUJJTRPXkJ9.Z > 40.0;
		double double_14 = EndOffset(_003C_003Ec__DisplayClass100_.RlxJTcUOnPs);
		double num2 = JX8eoOuf8X3(_003C_003Ec__DisplayClass100_.RlxJTcUOnPs, double_14);
		List<PartSolid> val = new List<PartSolid>();
		_003C_003Ec__DisplayClass100_.KDoJTbPWNwF = 0.0;
		V3 v3;
		if (!_003C_003Ec__DisplayClass100_.gF1JT3QkMHU)
		{
			double x = _003C_003Ec__DisplayClass100_.c.DVnJcEM7aQ6.Invoke(_003C_003Ec__DisplayClass100_.l9FJTxcUR6Q + (_003C_003Ec__DisplayClass100_.c.B7UJcueJbv2 - _003C_003Ec__DisplayClass100_.h) / 2.0);
			_003C_003Ec__DisplayClass100_.G3aJTP3fRp0 = new V3(x, _003C_003Ec__DisplayClass100_.c.Y, _003C_003Ec__DisplayClass100_.OviJTDc9jY9);
			v3 = v;
			V3 v4 = (v + v2).Normalize();
			PartSolid partSolid = SteelStairSolidBuilder.Cut(list_0[0], -v4, 0.0 - V3.Dot(v4, _003C_003Ec__DisplayClass100_.G3aJTP3fRp0));
			if (partSolid != null && partSolid.Faces.Count > 0)
			{
				list_0[0] = partSolid;
			}
		}
		else
		{
			V3 v5 = new V3(0.0, 0.0, -1.0);
			V3 v6 = (v + v5).Normalize();
			PartSolid partSolid2 = SteelStairSolidBuilder.Cut(list_0[0], -v6, 0.0 - V3.Dot(v6, _003C_003Ec__DisplayClass100_.OGBJTJtItg0));
			if (partSolid2 != null && partSolid2.Faces.Count > 0)
			{
				list_0[0] = partSolid2;
			}
			MemberAxisFrame nMXJ29e4oT6q5NI3450r_ = MemberAxisFrame.Create(new V3(_003C_003Ec__DisplayClass100_.vKZJTZjcJIr, _003C_003Ec__DisplayClass100_.c.Y, _003C_003Ec__DisplayClass100_.WUJJTRPXkJ9.Z - 2.0 * _003C_003Ec__DisplayClass100_.h), new V3(_003C_003Ec__DisplayClass100_.vKZJTZjcJIr, _003C_003Ec__DisplayClass100_.c.Y, _003C_003Ec__DisplayClass100_.OGBJTJtItg0.Z + 2.0 * _003C_003Ec__DisplayClass100_.h), new V3(0.0 - double_13, 0.0, 0.0));
			double double_15 = SteelStairSolidBuilder.afMe4tVOKpm(nMXJ29e4oT6q5NI3450r_, new V3(0.0, 0.0 - _003C_003Ec__DisplayClass100_.c.KlfJc8XGN1O, 0.0));
			PartSolid solid = SteelStairSolidBuilder.g44eoVptfPZ(nMXJ29e4oT6q5NI3450r_, Td7ekYK9j9V, double_15, bool_0: false, 0.0, nMXJ29e4oT6q5NI3450r_.Length);
			solid = SteelStairSolidBuilder.Cut(solid, v6, V3.Dot(v6, _003C_003Ec__DisplayClass100_.OGBJTJtItg0));
			V3 v7 = (v5 + v2).Normalize();
			solid = SteelStairSolidBuilder.Cut(solid, -v7, 0.0 - V3.Dot(v7, _003C_003Ec__DisplayClass100_.WUJJTRPXkJ9));
			if (solid != null && solid.Faces.Count > 0)
			{
				val.Add(solid);
			}
			_003C_003Ec__DisplayClass100_.KDoJTbPWNwF = _003C_003Ec__DisplayClass100_.OGBJTJtItg0.Z - _003C_003Ec__DisplayClass100_.WUJJTRPXkJ9.Z;
			_003C_003Ec__DisplayClass100_.G3aJTP3fRp0 = _003C_003Ec__DisplayClass100_.WUJJTRPXkJ9;
			v3 = v5;
		}
		if ((double_12 - _003C_003Ec__DisplayClass100_.G3aJTP3fRp0.X) * double_13 > 50.0)
		{
			V3 start = new V3(_003C_003Ec__DisplayClass100_.G3aJTP3fRp0.X - double_13 * 2.0 * _003C_003Ec__DisplayClass100_.h, _003C_003Ec__DisplayClass100_.c.Y, _003C_003Ec__DisplayClass100_.l9FJTxcUR6Q);
			V3 end = new V3(double_12, _003C_003Ec__DisplayClass100_.c.Y, _003C_003Ec__DisplayClass100_.l9FJTxcUR6Q);
			MemberAxisFrame memberAxisFrame_2 = MemberAxisFrame.Create(start, end, V3.UnitZ);
			_003C_003Ec__DisplayClass100_.swAJT9o8KP7 = SteelStairSolidBuilder.afMe4tVOKpm(memberAxisFrame_2, new V3(0.0, 0.0 - _003C_003Ec__DisplayClass100_.c.KlfJc8XGN1O, 0.0));
			List<PartSolid> obj;
			if (!(num2 <= 0.5))
			{
				obj = SteelStairSolidBuilder.yOfeosM9Wx7(memberAxisFrame_2, Td7ekYK9j9V, _003C_003Ec__DisplayClass100_.swAJT9o8KP7, 0.0, memberAxisFrame_2.Length, 0.0, num2);
			}
			else
			{
				obj = new List<PartSolid>();
				obj.Add(SteelStairSolidBuilder.g44eoVptfPZ(memberAxisFrame_2, Td7ekYK9j9V, _003C_003Ec__DisplayClass100_.swAJT9o8KP7, bool_0: true, 0.0, memberAxisFrame_2.Length));
			}
			V3 v8 = (v3 + v2).Normalize();
			var enumerator = obj.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					PartSolid partSolid3 = SteelStairSolidBuilder.Cut(enumerator.Current, v8, V3.Dot(v8, _003C_003Ec__DisplayClass100_.G3aJTP3fRp0));
					if (partSolid3 != null && partSolid3.Faces.Count > 0)
					{
						val.Add(partSolid3);
					}
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			list_0.AddRange((System.Collections.Generic.IEnumerable<PartSolid>)val);
			double num3 = ((!_003C_003Ec__DisplayClass100_.gF1JT3QkMHU) ? (_003C_003Ec__DisplayClass100_.G3aJTP3fRp0.X + double_13 * _003C_003Ec__DisplayClass100_.h / 2.0) : num);
			if (!_003C_003Ec__DisplayClass100_.CjfJTBuuW9K || uE6eANX0Di5)
			{
				((double?[])_003C_003Ec__DisplayClass100_.BNiJTjhUMRw.bZJJTsCY4hi)[_003C_003Ec__DisplayClass100_.eCnJTN7YskV] = num3;
			}
			if (_003C_003Ec__DisplayClass100_.CjfJTBuuW9K && uE6eANX0Di5)
			{
				_003C_003Ec__DisplayClass100_.BNiJTjhUMRw.p8PJTHS6OUx = true;
			}
			_003C_003Ec__DisplayClass100_.c.ASwJcoNxtXk++;
			_003C_003Ec__DisplayClass100_.c.JOhJckNvYj2 += Math.Abs(double_12 - _003C_003Ec__DisplayClass100_.G3aJTP3fRp0.X) + _003C_003Ec__DisplayClass100_.KDoJTbPWNwF;
			V3 v9 = new V3((!_003C_003Ec__DisplayClass100_.gF1JT3QkMHU) ? _003C_003Ec__DisplayClass100_.G3aJTP3fRp0.X : num, _003C_003Ec__DisplayClass100_.c.Y, _003C_003Ec__DisplayClass100_.l9FJTxcUR6Q);
			if (!_003C_003Ec__DisplayClass100_.CjfJTBuuW9K)
			{
				_003C_003Ec__DisplayClass100_.c.FeHJcYP1Xbf = v9;
			}
			else
			{
				_003C_003Ec__DisplayClass100_.c.rXOJcFlxOZO = v9;
			}
			_003C_003Ec__DisplayClass100_.YHLJTTcbRpw = stairLandingGeometry_0.StationIndex;
			_003C_003Ec__DisplayClass100_.ULcJTvxucEO = Math.Atan(Math.Abs(_003C_003Ec__DisplayClass100_.c.K)) * 180.0 / Math.PI;
			_003C_003Ec__DisplayClass100_.a6NJTMH97nf = MemberAxisFrame.Create(new V3(num3, _003C_003Ec__DisplayClass100_.c.Y, _003C_003Ec__DisplayClass100_.l9FJTxcUR6Q), end, V3.UnitZ);
			list_1.Add(new Action(_003C_003Ec__DisplayClass100_.sOGJTlyRdPJ));
			if (_003C_003Ec__DisplayClass100_.CjfJTBuuW9K)
			{
				return "KT";
			}
			return "KB";
		}
		return "?";
	}

	private void dnMekmhckqM(StairLandingGeometry stairLandingGeometry_0)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		OHJg8EJcdggDXUH4bPvx oHJg8EJcdggDXUH4bPvx = default(OHJg8EJcdggDXUH4bPvx);
		if (!mRneATXDjrF.TryGetValue(stairLandingGeometry_0.StationIndex, out oHJg8EJcdggDXUH4bPvx))
		{
			return;
		}
		int stationIndex = stairLandingGeometry_0.StationIndex;
		ValueTuple<int, int>[] array = new ValueTuple<int, int>[2]
		{
			new ValueTuple<int, int>(0, 1),
			new ValueTuple<int, int>(2, 3)
		};
		for (int i = 0; i < array.Length; i++)
		{
			ValueTuple<int, int> val = array[i];
			PaeaPAJcfjHZrob1DHVZ paeaPAJcfjHZrob1DHVZ = oHJg8EJcdggDXUH4bPvx.Members[val.Item1];
			PaeaPAJcfjHZrob1DHVZ paeaPAJcfjHZrob1DHVZ2 = oHJg8EJcdggDXUH4bPvx.Members[val.Item2];
			if (paeaPAJcfjHZrob1DHVZ == null || paeaPAJcfjHZrob1DHVZ2 == null)
			{
				continue;
			}
			BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL = RZeekTXSn0s(paeaPAJcfjHZrob1DHVZ, 1.0, oHJg8EJcdggDXUH4bPvx.G7dJTnbupb7[val.Item1]);
			BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL2 = RZeekTXSn0s(paeaPAJcfjHZrob1DHVZ2, -1.0, oHJg8EJcdggDXUH4bPvx.G7dJTnbupb7[val.Item2]);
			double num = EndOffset(bjAW7eJcRqw9KcacCPfL);
			double num2 = EndOffset(bjAW7eJcRqw9KcacCPfL2);
			double num3 = bjAW7eJcRqw9KcacCPfL.DG2JcDn7RK9 + num;
			double num4 = 0.0 - (bjAW7eJcRqw9KcacCPfL2.DG2JcDn7RK9 + num2);
			if (num4 - num3 < 150.0)
			{
				continue;
			}
			double x = oHJg8EJcdggDXUH4bPvx.T9PJczlFeIm;
			double num5 = 0.0 - oHJg8EJcdggDXUH4bPvx.S;
			double num6 = 0.0;
			int[] array2 = new int[2] { val.Item1, val.Item2 };
			foreach (int num7 in array2)
			{
				if (((double?[])oHJg8EJcdggDXUH4bPvx.bZJJTsCY4hi)[num7].HasValue)
				{
					num6 = Math.Max(num6, (((double?[])oHJg8EJcdggDXUH4bPvx.bZJJTsCY4hi)[num7].Value - oHJg8EJcdggDXUH4bPvx.T9PJczlFeIm) * num5 + PHRekFZFTIU.SectionWidthMm / 2.0 + 30.0);
				}
			}
			if (!(num6 <= 0.0))
			{
				x = oHJg8EJcdggDXUH4bPvx.T9PJczlFeIm + num5 * V1seoQndsw3(num6, 10.0);
				if (!oHJg8EJcdggDXUH4bPvx.p8PJTHS6OUx || !((val.Item1 <= 1) ? yJsekjqBST2(stairLandingGeometry_0, 0) : yJsekjqBST2(stairLandingGeometry_0, 1)))
				{
					jFGekcWnPLq(oHJg8EJcdggDXUH4bPvx, bjAW7eJcRqw9KcacCPfL.DG2JcDn7RK9, 0.0 - bjAW7eJcRqw9KcacCPfL2.DG2JcDn7RK9);
				}
				else
				{
					evuekNEfFvr(oHJg8EJcdggDXUH4bPvx, stairLandingGeometry_0, bjAW7eJcRqw9KcacCPfL.DG2JcDn7RK9, 0.0 - bjAW7eJcRqw9KcacCPfL2.DG2JcDn7RK9, (val.Item1 > 1) ? 1 : 0);
				}
			}
			PaeaPAJcfjHZrob1DHVZ paeaPAJcfjHZrob1DHVZ3 = KVZeog1507O(StairPartRole.InnerBeam, "Dầm mép chiếu nghỉ" + (y8VeAUnj1lq ? " (thép chấn)" : string.Empty), new V3(x, num3, oHJg8EJcdggDXUH4bPvx.jueJcpFC5sb), new V3(x, num4, oHJg8EJcdggDXUH4bPvx.jueJcpFC5sb), y8VeAUnj1lq, HFjeALvO5Xg, PZWeACPmJ17, z79eAi7ac6f, nkweAe57itg, new V3(0.0 - oHJg8EJcdggDXUH4bPvx.S, 0.0, 0.0), JX8eoOuf8X3(bjAW7eJcRqw9KcacCPfL, num), JX8eoOuf8X3(bjAW7eJcRqw9KcacCPfL2, num2), string.Empty);
			paeaPAJcfjHZrob1DHVZ3.Part.LandingIndex = stationIndex;
			paeaPAJcfjHZrob1DHVZ3.Part.StoryIndex = stairLandingGeometry_0.StoryIndex;
			vGTeoK6fCOY(paeaPAJcfjHZrob1DHVZ3, bool_4: true, bjAW7eJcRqw9KcacCPfL, StairJointType.BeamToBeam, new V3(oHJg8EJcdggDXUH4bPvx.S, 0.0, 0.0), stationIndex);
			vGTeoK6fCOY(paeaPAJcfjHZrob1DHVZ3, bool_4: false, bjAW7eJcRqw9KcacCPfL2, StairJointType.BeamToBeam, new V3(oHJg8EJcdggDXUH4bPvx.S, 0.0, 0.0), stationIndex);
		}
	}

	private bool yJsekjqBST2(StairLandingGeometry stairLandingGeometry_0, int int_2)
	{
		_003C_003Ec__DisplayClass102_0 _003C_003Ec__DisplayClass102_ = new _003C_003Ec__DisplayClass102_0();
		_003C_003Ec__DisplayClass102_.z3pJThn1tLG = stairLandingGeometry_0;
		_003C_003Ec__DisplayClass102_.fwaJTw49ay1 = int_2;
		_003C_003Ec__DisplayClass102_.rqhJTQUZPJU = this;
		return Enumerable.Any<StairFlightGeometry>((System.Collections.Generic.IEnumerable<StairFlightGeometry>)hNJekK8v2o0.Flights, (Func<StairFlightGeometry, bool>)_003C_003Ec__DisplayClass102_.MI6JTGE84gq);
	}

	private void evuekNEfFvr(OHJg8EJcdggDXUH4bPvx ohjg8EJcdggDXUH4bPvx_0, StairLandingGeometry stairLandingGeometry_0, double double_12, double double_13, int int_2)
	{
		_003C_003Ec__DisplayClass103_0 _003C_003Ec__DisplayClass103_ = new _003C_003Ec__DisplayClass103_0();
		_003C_003Ec__DisplayClass103_.riTJTXU8mZU = stairLandingGeometry_0;
		_003C_003Ec__DisplayClass103_.zuNJT07PgPm = int_2;
		_003C_003Ec__DisplayClass103_.fvjJT2tVGh9 = this;
		_003C_003Ec__DisplayClass103_.SD7JTfIwDlB = Enumerable.FirstOrDefault<StairFlightGeometry>((System.Collections.Generic.IEnumerable<StairFlightGeometry>)hNJekK8v2o0.Flights, (Func<StairFlightGeometry, bool>)_003C_003Ec__DisplayClass103_.Pg8JT6Vwn3F);
		if (_003C_003Ec__DisplayClass103_.SD7JTfIwDlB == null)
		{
			return;
		}
		double t9PJczlFeIm = ohjg8EJcdggDXUH4bPvx_0.T9PJczlFeIm;
		double jueJcpFC5sb = ohjg8EJcdggDXUH4bPvx_0.jueJcpFC5sb;
		double num = _003C_003Ec__DisplayClass103_.SD7JTfIwDlB.EndX - _003C_003Ec__DisplayClass103_.SD7JTfIwDlB.StartX;
		_003C_003Ec__DisplayClass103_.k = ((Math.Abs(num) >= 1E-06) ? ((_003C_003Ec__DisplayClass103_.SD7JTfIwDlB.TopZ - _003C_003Ec__DisplayClass103_.SD7JTfIwDlB.BottomZ - _003C_003Ec__DisplayClass103_.SD7JTfIwDlB.ActualRiserMm) / num) : 0.0);
		_003C_003Ec__DisplayClass103_.WhXJTIfgD10 = gtoekDQyNw6(_003C_003Ec__DisplayClass103_.SD7JTfIwDlB);
		SteelStairProfileReference steelStairProfileReference = null;
		double num2 = _003C_003Ec__DisplayClass103_.jyGJTrU1KbD(t9PJczlFeIm);
		double num3 = jueJcpFC5sb - num2;
		System.Collections.Generic.IEnumerator<SteelStairProfileReference> enumerator = ((System.Collections.Generic.IEnumerable<SteelStairProfileReference>)Enumerable.OrderByDescending<SteelStairProfileReference, double>(Enumerable.Where<SteelStairProfileReference>(StairProfileCatalog.lbkepUttJdD(SteelStairCatalogUse.Beam), _003C_003Ec._003C_003E9__103_2 ?? (_003C_003Ec._003C_003E9__103_2 = _003C_003Ec._003C_003E9._003CAddEdgeBeamOnStringers_003Eb__103_2)), _003C_003Ec._003C_003E9__103_3 ?? (_003C_003Ec._003C_003E9__103_3 = _003C_003Ec._003C_003E9._003CAddEdgeBeamOnStringers_003Eb__103_3))).GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				SteelStairProfileReference current = enumerator.Current;
				double num4 = Math.Max(_003C_003Ec__DisplayClass103_.jyGJTrU1KbD(t9PJczlFeIm), _003C_003Ec__DisplayClass103_.jyGJTrU1KbD(t9PJczlFeIm - ohjg8EJcdggDXUH4bPvx_0.S * current.SectionWidthMm));
				if (!(current.SectionHeightMm > jueJcpFC5sb - num4 - 3.0))
				{
					steelStairProfileReference = current;
					num2 = num4;
					num3 = jueJcpFC5sb - num4;
					break;
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
		if (steelStairProfileReference == null)
		{
			YqBek4OYW1v.Warnings.Add("Mép chiếu nghỉ: khe giữa mặt xương và mặt sàn " + LyGeo6YjeC6(num3) + " mm quá nhỏ để đặt dầm mép C.");
			return;
		}
		double sectionHeightMm = steelStairProfileReference.SectionHeightMm;
		double num5 = Math.Max(0.0, num3 - sectionHeightMm);
		double y = Math.Min(double_12, double_13) - Td7ekYK9j9V.SectionWidthMm;
		double y2 = Math.Max(double_12, double_13) + Td7ekYK9j9V.SectionWidthMm;
		V3 v = new V3(t9PJczlFeIm - ohjg8EJcdggDXUH4bPvx_0.S * steelStairProfileReference.SectionWidthMm / 2.0, y, jueJcpFC5sb);
		V3 v2 = new V3(v.X, y2, jueJcpFC5sb);
		MemberAxisFrame nMXJ29e4oT6q5NI3450r_ = MemberAxisFrame.Create(v, v2, V3.UnitZ);
		double double_14 = SteelStairSolidBuilder.afMe4tVOKpm(nMXJ29e4oT6q5NI3450r_, new V3(0.0 - ohjg8EJcdggDXUH4bPvx_0.S, 0.0, 0.0));
		PartSolid partSolid = SteelStairSolidBuilder.g44eoVptfPZ(nMXJ29e4oT6q5NI3450r_, steelStairProfileReference, double_14, bool_0: true, 0.0, nMXJ29e4oT6q5NI3450r_.Length);
		StairPart StairPart = oB4eob6DpOR(StairPartRole.InnerBeam, steelStairProfileReference, "Dầm mép chiếu nghỉ (tựa trên xương)", new PartSolid[1] { partSolid }, v, v2, "OnStr");
		StairPart.LandingIndex = _003C_003Ec__DisplayClass103_.riTJTXU8mZU.StationIndex;
		StairPart.StoryIndex = _003C_003Ec__DisplayClass103_.riTJTXU8mZU.StoryIndex;
		List<StairPart> obj = new List<StairPart>();
		obj.Add(StairPart);
		List<StairPart> val = obj;
		List<V3> val2 = new List<V3>();
		double[] array = new double[2]
		{
			_003C_003Ec__DisplayClass103_.SD7JTfIwDlB.StringerYA,
			_003C_003Ec__DisplayClass103_.SD7JTfIwDlB.StringerYB
		};
		foreach (double num6 in array)
		{
			if (!(num5 < 2.0))
			{
				StairPart stairPart2 = f8ieovsYgxV(StairPartRole.EndPlate, "Bản kê dầm mép", SteelStairSolidBuilder.Box(v.X - steelStairProfileReference.SectionWidthMm / 2.0, num6 - Td7ekYK9j9V.SectionWidthMm / 2.0, num2, v.X + steelStairProfileReference.SectionWidthMm / 2.0, num6 + Td7ekYK9j9V.SectionWidthMm / 2.0, num2 + num5), num5, Td7ekYK9j9V.SectionWidthMm, steelStairProfileReference.SectionWidthMm);
				val.Add(stairPart2);
			}
			double[] array2 = new double[2] { -1.0, 1.0 };
			foreach (double num7 in array2)
			{
				val2.Add(new V3(v.X, num6 + num7 * Td7ekYK9j9V.SectionWidthMm / 4.0, num2 - Td7ekYK9j9V.FlangeThicknessMm));
			}
		}
		StairJoint stairJoint = HwAeoh3pmRj(StairJointType.BeamToBeam, "Dầm mép chiếu nghỉ tựa trên xương (bản kê + 2 bu lông)", new V3(v.X, _003C_003Ec__DisplayClass103_.SD7JTfIwDlB.StringerYA, num2), V3.UnitY, 320.0, steelStairProfileReference.TypeName + "|" + LyGeo6YjeC6(num5) + "|OnStr", val.ToArray());
		stairJoint.LandingIndex = _003C_003Ec__DisplayClass103_.riTJTXU8mZU.StationIndex;
		stairJoint.Note = string.Concat(new string[5]
		{
			"DẦM MÉP ",
			steelStairProfileReference.TypeName,
			" ĐẶT TRÊN XƯƠNG - BẢN KÊ DÀY ",
			LyGeo6YjeC6(num5),
			" - 2 BU LÔNG M16 MỖI XƯƠNG"
		});
		vvIeoGuHriq(stairJoint, (System.Collections.Generic.IEnumerable<V3>)val2, V3.UnitZ, 16.0, Td7ekYK9j9V.FlangeThicknessMm + num5 + steelStairProfileReference.FlangeThicknessMm);
	}

	private void jFGekcWnPLq(OHJg8EJcdggDXUH4bPvx ohjg8EJcdggDXUH4bPvx_0, double double_12, double double_13)
	{
		double num = 50.0;
		double num2 = 5.0;
		double t9PJczlFeIm = ohjg8EJcdggDXUH4bPvx_0.T9PJczlFeIm;
		double jueJcpFC5sb = ohjg8EJcdggDXUH4bPvx_0.jueJcpFC5sb;
		double num3 = 0.0 - ohjg8EJcdggDXUH4bPvx_0.S;
		List<V2> obj = new List<V2>();
		obj.Add(new V2(t9PJczlFeIm, jueJcpFC5sb));
		obj.Add(new V2(t9PJczlFeIm + num3 * num, jueJcpFC5sb));
		obj.Add(new V2(t9PJczlFeIm + num3 * num, jueJcpFC5sb - num2));
		obj.Add(new V2(t9PJczlFeIm + num3 * num2, jueJcpFC5sb - num2));
		obj.Add(new V2(t9PJczlFeIm + num3 * num2, jueJcpFC5sb - num));
		obj.Add(new V2(t9PJczlFeIm, jueJcpFC5sb - num));
		List<V2> ilist_ = obj;
		PlaneFrame gLyLilTJsDWwSNMTopQU_ = new PlaneFrame(new V3(0.0, 0.0, 0.0), V3.UnitX, V3.UnitZ);
		double num4 = Math.Min(double_12, double_13) + 2.0;
		double num5 = Math.Max(double_12, double_13) - 2.0;
		PartSolid partSolid = SolidPrimitiveBuilder.seOTDVidMBm(gLyLilTJsDWwSNMTopQU_, (System.Collections.Generic.IList<V2>)ilist_, 0.0 - num5, 0.0 - num4);
		string text = string.Concat(new string[6]
		{
			"L",
			LyGeo6YjeC6(num),
			"x",
			LyGeo6YjeC6(num),
			"x",
			LyGeo6YjeC6(num2)
		});
		StairPart StairPart = EfTeoDBrSs3(StairPartRole.TreadCleat, PartKind.Plate, text, "Thép góc đỡ mép chiếu nghỉ", new PartSolid[1] { partSolid });
		StairPart.LengthMm = num5 - num4;
		StairPart.MassKg = 475.0 * StairPart.LengthMm * 1E-09 * 7850.0;
		StairPart.Signature = "EdgeAngle|" + text + "|" + Math.Round(StairPart.LengthMm);
		StairPart.LandingIndex = ohjg8EJcdggDXUH4bPvx_0.Landing.StationIndex;
		StairJoint stairJoint = HwAeoh3pmRj(StairJointType.TreadCleat, "Mép chiếu nghỉ - thép góc đỡ tấm sàn hàn bụng xương", new V3(t9PJczlFeIm, num4, jueJcpFC5sb), V3.UnitY, 300.0, "EdgeAngle|" + text, StairPart);
		stairJoint.LandingIndex = ohjg8EJcdggDXUH4bPvx_0.Landing.StationIndex;
		stairJoint.Note = "THÉP GÓC " + text + " HÀN 2 ĐẦU VÀO BỤNG XƯƠNG h=5 - TẤM SÀN HÀN GIÁN ĐOẠN LÊN THÉP GÓC";
	}

	private BjAW7eJcRqw9KcacCPfL RZeekTXSn0s(PaeaPAJcfjHZrob1DHVZ paeaPAJcfjHZrob1DHVZ_0, double double_12, bool bool_4)
	{
		double fitGapMm = XsuekEy7K7o.FitGapMm;
		double y = paeaPAJcfjHZrob1DHVZ_0.Frame.gpue4YhomAV.Y;
		double y2 = paeaPAJcfjHZrob1DHVZ_0.Frame.U.Y;
		bool num = paeaPAJcfjHZrob1DHVZ_0.OB0JcIC67oS || paeaPAJcfjHZrob1DHVZ_0.Profile.SectionKind == SteelStairSectionKind.Channel;
		BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL = new BjAW7eJcRqw9KcacCPfL
		{
			Part = paeaPAJcfjHZrob1DHVZ_0.Part,
			Normal = new V3(0.0, double_12, 0.0),
			DrrJcvyFfox = paeaPAJcfjHZrob1DHVZ_0.T,
			Top = paeaPAJcfjHZrob1DHVZ_0.Top,
			Bottom = paeaPAJcfjHZrob1DHVZ_0.Top - paeaPAJcfjHZrob1DHVZ_0.H,
			Label = (bool_4 ? "xương thang" : "dầm dọc")
		};
		slJeoa9SiUG(paeaPAJcfjHZrob1DHVZ_0, out var _, out var _, out var _, out var double_16, out var double_17);
		bjAW7eJcRqw9KcacCPfL.jEEJcBp0fNt = double_16;
		bjAW7eJcRqw9KcacCPfL.h0MJcGj6j0B = double_17;
		if (!num)
		{
			bjAW7eJcRqw9KcacCPfL.DG2JcDn7RK9 = double_12 * y + paeaPAJcfjHZrob1DHVZ_0.T / 2.0;
			bjAW7eJcRqw9KcacCPfL.uRUJcb7q1C9 = double_12 * y + paeaPAJcfjHZrob1DHVZ_0.B / 2.0;
			bjAW7eJcRqw9KcacCPfL.HdmJchf3lg2 = paeaPAJcfjHZrob1DHVZ_0.Top - paeaPAJcfjHZrob1DHVZ_0.Tf - fitGapMm;
			bjAW7eJcRqw9KcacCPfL.KMGJcwsO79s = paeaPAJcfjHZrob1DHVZ_0.Top - paeaPAJcfjHZrob1DHVZ_0.H + paeaPAJcfjHZrob1DHVZ_0.Tf + fitGapMm;
		}
		else
		{
			double num2 = (0.0 - paeaPAJcfjHZrob1DHVZ_0.B) / 2.0 * paeaPAJcfjHZrob1DHVZ_0.MFcJcyQb1Uc;
			double num3 = y + y2 * num2;
			if (Math.Sign(y2 * paeaPAJcfjHZrob1DHVZ_0.MFcJcyQb1Uc) != Math.Sign(double_12))
			{
				bjAW7eJcRqw9KcacCPfL.DG2JcDn7RK9 = double_12 * num3;
				bjAW7eJcRqw9KcacCPfL.uRUJcb7q1C9 = bjAW7eJcRqw9KcacCPfL.DG2JcDn7RK9;
			}
			else
			{
				bjAW7eJcRqw9KcacCPfL.DG2JcDn7RK9 = double_12 * (num3 + y2 * paeaPAJcfjHZrob1DHVZ_0.MFcJcyQb1Uc * paeaPAJcfjHZrob1DHVZ_0.T);
				bjAW7eJcRqw9KcacCPfL.uRUJcb7q1C9 = double_12 * (y + y2 * paeaPAJcfjHZrob1DHVZ_0.MFcJcyQb1Uc * paeaPAJcfjHZrob1DHVZ_0.B / 2.0);
				bool num4 = !paeaPAJcfjHZrob1DHVZ_0.OB0JcIC67oS || paeaPAJcfjHZrob1DHVZ_0.Shape == SteelStairSolidBuilder.BentShape.LTop || paeaPAJcfjHZrob1DHVZ_0.Shape == SteelStairSolidBuilder.BentShape.C;
				bool flag = !paeaPAJcfjHZrob1DHVZ_0.OB0JcIC67oS || paeaPAJcfjHZrob1DHVZ_0.Shape == SteelStairSolidBuilder.BentShape.LBottom || paeaPAJcfjHZrob1DHVZ_0.Shape == SteelStairSolidBuilder.BentShape.C;
				double num5 = (paeaPAJcfjHZrob1DHVZ_0.OB0JcIC67oS ? B5SeAHHGUOl : 0.0);
				if (num4)
				{
					bjAW7eJcRqw9KcacCPfL.HdmJchf3lg2 = paeaPAJcfjHZrob1DHVZ_0.Top - paeaPAJcfjHZrob1DHVZ_0.Tf - num5 - fitGapMm;
				}
				if (flag)
				{
					bjAW7eJcRqw9KcacCPfL.KMGJcwsO79s = paeaPAJcfjHZrob1DHVZ_0.Top - paeaPAJcfjHZrob1DHVZ_0.H + paeaPAJcfjHZrob1DHVZ_0.Tf + num5 + fitGapMm;
				}
			}
		}
		return bjAW7eJcRqw9KcacCPfL;
	}

	private void Gqqek3MQRkC(PaeaPAJcfjHZrob1DHVZ paeaPAJcfjHZrob1DHVZ_0, bool bool_4, BjAW7eJcRqw9KcacCPfL bjAW7eJcRqw9KcacCPfL_0, V3 v3_0, int int_2)
	{
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(6.0, XsuekEy7K7o.WallPlateThicknessMm);
		double num2 = Math.Max(10.0, XsuekEy7K7o.ChemAnchorDiameterMm);
		double num3 = Math.Max(80.0, XsuekEy7K7o.ChemAnchorEmbedMm);
		V3 v = paeaPAJcfjHZrob1DHVZ_0.End(bool_4);
		V3 u = paeaPAJcfjHZrob1DHVZ_0.Frame.U;
		double num4 = Math.Max(35.0, 2.0 * num2);
		double num5 = V1seoQndsw3(paeaPAJcfjHZrob1DHVZ_0.B + 2.0 * (num4 + 25.0), 10.0);
		double num6 = V1seoQndsw3(Math.Max(paeaPAJcfjHZrob1DHVZ_0.H, 2.0 * num4 + 100.0), 10.0);
		double top = paeaPAJcfjHZrob1DHVZ_0.Top;
		double num7 = paeaPAJcfjHZrob1DHVZ_0.Top - num6;
		V3 center = bjAW7eJcRqw9KcacCPfL_0.hgiJcJLROBA(new V3(v.X, v.Y, (top + num7) / 2.0), bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + num / 2.0);
		StairPart StairPart = f8ieovsYgxV(StairPartRole.EndPlate, "Bản mã liên kết tường", SteelStairSolidBuilder.Plate(center, u, V3.UnitZ, num5, num6, (0.0 - num) / 2.0, num / 2.0), num, num5, num6);
		string text = ((paeaPAJcfjHZrob1DHVZ_0.Part.Role == StairPartRole.Stringer) ? "Xương thang" : ((paeaPAJcfjHZrob1DHVZ_0.Part.Role != StairPartRole.EdgeBeam && paeaPAJcfjHZrob1DHVZ_0.Part.Role != StairPartRole.MidBeam) ? "Dầm ngang" : "Dầm khung"));
		StairJoint stairJoint = HwAeoh3pmRj(StairJointType.BeamToWall, text + " - tường BTCT (bản mã + 4 bu lông hóa chất)", bjAW7eJcRqw9KcacCPfL_0.hgiJcJLROBA(new V3(v.X, v.Y, (top + num7) / 2.0), bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9), v3_0, Math.Max(350.0, num6 + 160.0), string.Concat(new string[7]
		{
			paeaPAJcfjHZrob1DHVZ_0.Part.Spec,
			"|",
			StairPart.Spec,
			"|M",
			LyGeo6YjeC6(num2),
			"x",
			LyGeo6YjeC6(num3)
		}), paeaPAJcfjHZrob1DHVZ_0.Part, StairPart);
		stairJoint.LandingIndex = int_2;
		stairJoint.Note = "BẢN MÃ HÀN ĐẦU DẦM h=6 - BU LÔNG HÓA CHẤT M" + LyGeo6YjeC6(num2) + " NEO SÂU " + LyGeo6YjeC6(num3);
		double num8 = num5 / 2.0 - num4;
		List<V3> val = new List<V3>();
		double[] array = new double[2]
		{
			top - num4,
			num7 + num4
		};
		foreach (double z in array)
		{
			double[] array2 = new double[2] { -1.0, 1.0 };
			foreach (double num9 in array2)
			{
				val.Add(bjAW7eJcRqw9KcacCPfL_0.hgiJcJLROBA(new V3(v.X, v.Y, z) + u * (num9 * num8), bjAW7eJcRqw9KcacCPfL_0.DG2JcDn7RK9 + num));
			}
		}
		var enumerator = vvIeoGuHriq(stairJoint, (System.Collections.Generic.IEnumerable<V3>)val, -bjAW7eJcRqw9KcacCPfL_0.Normal, num2, num + num3, StairPartRole.ChemAnchor).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Name = "Bu lông hóa chất";
			}
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	private void YDXekZvBPyH(StairFlightGeometry stairFlightGeometry_0)
	{
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass107_0 _003C_003Ec__DisplayClass107_ = new _003C_003Ec__DisplayClass107_0();
		_003C_003Ec__DisplayClass107_.BkrJTSh9Utr = stairFlightGeometry_0;
		ProfileDefinition treadProfile = aYOekaUmMAP.TreadProfile;
		bool flag;
		StairTreadKind stairTreadKind = ((!(flag = treadProfile?.CurveLoops != null && treadProfile.CurveLoops.Count > 0)) ? XsuekEy7K7o.TreadKind : StairTreadKind.FlatPlate);
		System.Collections.Generic.IEnumerator<StairPlateGeometry> enumerator = ((System.Collections.Generic.IEnumerable<StairPlateGeometry>)Enumerable.OrderBy<StairPlateGeometry, int>(Enumerable.Where<StairPlateGeometry>((System.Collections.Generic.IEnumerable<StairPlateGeometry>)hNJekK8v2o0.Plates, _003C_003Ec__DisplayClass107_.zcgJTW6aQID ?? (_003C_003Ec__DisplayClass107_.zcgJTW6aQID = _003C_003Ec__DisplayClass107_.NPLJTybS7ID)), _003C_003Ec._003C_003E9__107_1 ?? (_003C_003Ec._003C_003E9__107_1 = _003C_003Ec._003C_003E9._003CBuildTreads_003Eb__107_1))).GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				StairPlateGeometry current = enumerator.Current;
				StairPlateGeometry stairPlateGeometry = current;
				if (uE6eANX0Di5)
				{
					double num = (aYOekaUmMAP.CreateRailing ? 25.0 : ((0.0 - Td7ekYK9j9V.SectionWidthMm) / 2.0));
					stairPlateGeometry = new StairPlateGeometry
					{
						Role = current.Role,
						MinX = current.MinX,
						MaxX = current.MaxX,
						TopZ = current.TopZ,
						ThicknessMm = current.ThicknessMm,
						StoryIndex = current.StoryIndex,
						FlightIndex = current.FlightIndex,
						StepIndex = current.StepIndex,
						MinY = Math.Min(_003C_003Ec__DisplayClass107_.BkrJTSh9Utr.StringerYA, _003C_003Ec__DisplayClass107_.BkrJTSh9Utr.StringerYB) + num,
						MaxY = Math.Max(_003C_003Ec__DisplayClass107_.BkrJTSh9Utr.StringerYA, _003C_003Ec__DisplayClass107_.BkrJTSh9Utr.StringerYB) - num
					};
				}
				double num2 = ((_003C_003Ec__DisplayClass107_.BkrJTSh9Utr.Direction < 0.0) ? (-1.0) : 1.0);
				double num3 = ((num2 <= 0.0) ? stairPlateGeometry.MaxX : stairPlateGeometry.MinX);
				double num4 = stairPlateGeometry.MaxX - stairPlateGeometry.MinX;
				double topZ = stairPlateGeometry.TopZ;
				double num5 = Math.Max(2.0, stairPlateGeometry.ThicknessMm);
				double num6 = stairPlateGeometry.MaxY - stairPlateGeometry.MinY;
				string text = string.Empty;
				StairPart StairPart = null;
				bool flag2 = true;
				bool flag3 = true;
				StairPart stairPart2;
				double num10;
				switch (stairTreadKind)
				{
				case StairTreadKind.ConcretePan:
				{
					double num12 = Math.Max(25.0, XsuekEy7K7o.PanDepthMm);
					double num13 = Math.Max(1.5, XsuekEy7K7o.PanThicknessMm);
					List<V2> obj3 = new List<V2>();
					obj3.Add(A(num3, num2, 0.0, topZ));
					obj3.Add(A(num3, num2, 0.0, topZ - num12));
					obj3.Add(A(num3, num2, num4, topZ - num12));
					obj3.Add(A(num3, num2, num4, topZ));
					obj3.Add(A(num3, num2, num4 - num13, topZ));
					obj3.Add(A(num3, num2, num4 - num13, topZ - num12 + num13));
					obj3.Add(A(num3, num2, num13, topZ - num12 + num13));
					obj3.Add(A(num3, num2, num13, topZ));
					List<V2> list_3 = obj3;
					stairPart2 = V5cekPbCI2y(StairPartRole.Tread, "Khay bậc chấn U đổ bê tông", string.Concat(new string[6]
					{
						"KHAY CHẤN U ",
						LyGeo6YjeC6(num4),
						"x",
						LyGeo6YjeC6(num12),
						"x",
						LyGeo6YjeC6(num13)
					}), list_3, stairPlateGeometry.MinY, stairPlateGeometry.MaxY, num13);
					double minX = Math.Min(num3 + num2 * num13, num3 + num2 * (num4 - num13));
					double maxX = Math.Max(num3 + num2 * num13, num3 + num2 * (num4 - num13));
					StairPart = EfTeoDBrSs3(StairPartRole.TreadFill, PartKind.Plate, "BT ĐÁ 1x2 M250 DÀY " + LyGeo6YjeC6(num12 - num13), "Bê tông lấp khay bậc", new PartSolid[1] { SteelStairSolidBuilder.Box(minX, stairPlateGeometry.MinY + num13, topZ - num12 + num13, maxX, stairPlateGeometry.MaxY - num13, topZ) });
					StairPart.Signature = "Fill|" + Math.Round(num4) + "|" + Math.Round(num6);
					StairPart.FlightIndex = _003C_003Ec__DisplayClass107_.BkrJTSh9Utr.FlightIndex;
					num10 = topZ - num12;
					text = "KHAY CHẤN t=" + LyGeo6YjeC6(num13) + " - ĐỔ BT ĐÁ 1x2 M250 DÀY " + LyGeo6YjeC6(num12 - num13);
					break;
				}
				case StairTreadKind.Grating:
				{
					double num14 = Math.Max(20.0, XsuekEy7K7o.GratingBarHeightMm);
					double num15 = Math.Max(4.0, XsuekEy7K7o.GratingEndPlateThicknessMm);
					double num16 = stairPlateGeometry.MinY + num15;
					double num17 = stairPlateGeometry.MaxY - num15;
					stairPart2 = EfTeoDBrSs3(StairPartRole.Tread, PartKind.Plate, string.Concat(new string[6]
					{
						"GRATING ",
						LyGeo6YjeC6(num14),
						"x5@30 ",
						LyGeo6YjeC6(num4),
						"x",
						LyGeo6YjeC6(num17 - num16)
					}), "Bậc grating", new PartSolid[1] { SteelStairSolidBuilder.Box(stairPlateGeometry.MinX, num16, topZ - num14, stairPlateGeometry.MaxX, num17, topZ) });
					stairPart2.LengthMm = num17 - num16;
					stairPart2.WidthMm = num4;
					stairPart2.ThicknessMm = num14;
					stairPart2.MassKg = num4 * (num17 - num16) * num14 * 1E-09 * 7850.0 * 0.19;
					stairPart2.Signature = "Grating|" + stairPart2.Spec;
					num10 = topZ - num14;
					flag2 = false;
					flag3 = false;
					text = "GRATING HÀN BẢN ĐẦU TẠI XƯỞNG - BẮT 2 BU LÔNG M" + LyGeo6YjeC6(XsuekEy7K7o.GratingBoltDiameterMm) + " MỖI ĐẦU";
					break;
				}
				default:
					flag3 = false;
					if (flag)
					{
						double double_;
						PartSolid partSolid = ojqeoIr6kR7(stairPlateGeometry, treadProfile, out double_);
						stairPart2 = EfTeoDBrSs3(StairPartRole.Tread, PartKind.Plate, "BẬC " + (treadProfile.Name ?? "PROFILE"), "Bậc thang", new PartSolid[1] { partSolid });
						stairPart2.LengthMm = stairPlateGeometry.MaxY - stairPlateGeometry.MinY;
						stairPart2.WidthMm = num4;
						stairPart2.ThicknessMm = double_;
						stairPart2.MassKg = ((treadProfile.WeightKgM <= 0.0) ? 0.0 : treadProfile.WeightKgM) * stairPart2.LengthMm / 1000.0;
						stairPart2.Signature = "Tread|" + stairPart2.Spec + "|" + Math.Round(stairPart2.LengthMm);
						num10 = topZ - double_;
					}
					else
					{
						stairPart2 = f8ieovsYgxV(StairPartRole.Tread, "Tấm bậc", SteelStairSolidBuilder.Box(stairPlateGeometry.MinX, stairPlateGeometry.MinY, topZ - stairPlateGeometry.ThicknessMm, stairPlateGeometry.MaxX, stairPlateGeometry.MaxY, topZ), stairPlateGeometry.ThicknessMm, num4, num6);
						num10 = topZ - stairPlateGeometry.ThicknessMm;
					}
					break;
				case StairTreadKind.BentNosing:
				{
					double num11 = Math.Max(2.0 * num5 + 5.0, XsuekEy7K7o.TreadNosingMm);
					List<V2> obj2 = new List<V2>();
					obj2.Add(A(num3, num2, 0.0, topZ - num11));
					obj2.Add(A(num3, num2, 0.0, topZ));
					obj2.Add(A(num3, num2, num4, topZ));
					obj2.Add(A(num3, num2, num4, topZ - num5));
					obj2.Add(A(num3, num2, num5, topZ - num5));
					obj2.Add(A(num3, num2, num5, topZ - num11));
					List<V2> list_2 = obj2;
					stairPart2 = V5cekPbCI2y(StairPartRole.Tread, "Tấm bậc chống trượt chấn L", string.Concat(new string[6]
					{
						"TẤM CHẤN L ",
						LyGeo6YjeC6(num4),
						"x",
						LyGeo6YjeC6(num11),
						"x",
						LyGeo6YjeC6(num5)
					}), list_2, stairPlateGeometry.MinY, stairPlateGeometry.MaxY, num5);
					num10 = topZ - num5;
					text = "TẤM CHỐNG TRƯỢT CHẤN MŨI BẬC - HÀN THÉP GÓC ĐỠ h=4";
					break;
				}
				case StairTreadKind.PlateWithRiser:
				{
					double num7 = Math.Max(2.0 * num5 + 5.0, XsuekEy7K7o.TreadNosingMm);
					double num8 = Math.Max(30.0, _003C_003Ec__DisplayClass107_.BkrJTSh9Utr.ActualRiserMm - num5 - 2.0);
					double num9 = num4 - 2.0;
					List<V2> obj = new List<V2>();
					obj.Add(A(num3, num2, 0.0, topZ - num7));
					obj.Add(A(num3, num2, 0.0, topZ));
					obj.Add(A(num3, num2, num9 - num5, topZ));
					obj.Add(A(num3, num2, num9 - num5, topZ + num8));
					obj.Add(A(num3, num2, num9, topZ + num8));
					obj.Add(A(num3, num2, num9, topZ - num5));
					obj.Add(A(num3, num2, num5, topZ - num5));
					obj.Add(A(num3, num2, num5, topZ - num7));
					List<V2> list_ = obj;
					stairPart2 = V5cekPbCI2y(StairPartRole.Tread, "Bậc + cổ bậc chấn liền", string.Concat(new string[6]
					{
						"TẤM CHẤN Z ",
						LyGeo6YjeC6(num4),
						"x",
						LyGeo6YjeC6(Math.Round(num8 + num5)),
						"x",
						LyGeo6YjeC6(num5)
					}), list_, stairPlateGeometry.MinY, stairPlateGeometry.MaxY, num5);
					num10 = topZ - num5;
					text = "BẬC + CỔ BẬC CHẤN LIỀN - HÀN THÉP GÓC ĐỠ h=4";
					break;
				}
				}
				stairPart2.FlightIndex = _003C_003Ec__DisplayClass107_.BkrJTSh9Utr.FlightIndex;
				stairPart2.StoryIndex = _003C_003Ec__DisplayClass107_.BkrJTSh9Utr.StoryIndex;
				List<StairPart> obj4 = new List<StairPart>();
				obj4.Add(stairPart2);
				List<StairPart> val = obj4;
				if (StairPart != null)
				{
					val.Add(StairPart);
				}
				List<ValueTuple<V3, V3, double, double>> val2 = new List<ValueTuple<V3, V3, double, double>>();
				if (!uE6eANX0Di5)
				{
					if (flag2)
					{
						val.AddRange((System.Collections.Generic.IEnumerable<StairPart>)hFXekbLscd0(stairPlateGeometry, num10, _003C_003Ec__DisplayClass107_.BkrJTSh9Utr));
					}
					else if (!uE6eANX0Di5)
					{
						double num18 = Math.Max(20.0, XsuekEy7K7o.GratingBarHeightMm);
						double num19 = Math.Max(4.0, XsuekEy7K7o.GratingEndPlateThicknessMm);
						double num20 = num18 + 40.0;
						double num21 = stairPlateGeometry.MinX + 5.0;
						double num22 = stairPlateGeometry.MaxX - 5.0;
						bool[] array = new bool[2] { true, false };
						foreach (bool num23 in array)
						{
							bool flag4 = num23;
							double num24 = (num23 ? stairPlateGeometry.MinY : (stairPlateGeometry.MaxY - num19));
							double num25 = num24 + num19;
							StairPart stairPart3 = f8ieovsYgxV(StairPartRole.EndPlate, "Bản đầu grating", SteelStairSolidBuilder.Box(num21, num24, topZ - num20, num22, num25, topZ - 2.0), num19, num20 - 2.0, num22 - num21);
							stairPart3.FlightIndex = _003C_003Ec__DisplayClass107_.BkrJTSh9Utr.FlightIndex;
							val.Add(stairPart3);
							double y = ((!flag4) ? num24 : num25);
							V3 v = new V3(0.0, (!flag4) ? 1.0 : (-1.0), 0.0);
							double[] array2 = new double[2] { 0.25, 0.75 };
							foreach (double num26 in array2)
							{
								val2.Add(new ValueTuple<V3, V3, double, double>(new V3(num21 + (num22 - num21) * num26, y, topZ - num18 - 20.0), v, XsuekEy7K7o.GratingBoltDiameterMm, num19 + Td7ekYK9j9V.WebThicknessMm));
							}
						}
					}
				}
				else
				{
					val.AddRange((System.Collections.Generic.IEnumerable<StairPart>)WHwekRgiHv7(stairPlateGeometry, num10, _003C_003Ec__DisplayClass107_.BkrJTSh9Utr));
					flag3 = true;
				}
				string string_ = (uE6eANX0Di5 ? "Bậc đặt trên xương - ke tam giác hàn trên cánh xương" : ((stairTreadKind == StairTreadKind.Grating) ? "Bậc grating - xương thang (bản đầu + 2 bu lông mỗi đầu)" : ((stairTreadKind == StairTreadKind.ConcretePan) ? "Khay bậc đổ BT - xương thang (thép góc đỡ hàn bụng xương)" : ((stairTreadKind == StairTreadKind.PlateWithRiser) ? "Bậc + cổ bậc chấn liền - xương thang (thép góc đỡ)" : ((stairTreadKind != StairTreadKind.BentNosing) ? "Bậc - xương thang (thép góc đỡ hàn bụng xương)" : "Bậc chấn mũi - xương thang (thép góc đỡ hàn bụng xương)")))));
				V3 v3_ = (flag3 ? (-V3.UnitY) : (V3.UnitX * _003C_003Ec__DisplayClass107_.BkrJTSh9Utr.Direction));
				V3 v3_2 = (flag3 ? new V3((stairPlateGeometry.MinX + stairPlateGeometry.MaxX) / 2.0, stairPlateGeometry.MinY + Math.Max(20.0, XsuekEy7K7o.CleatThicknessMm + 15.0), topZ) : new V3((stairPlateGeometry.MinX + stairPlateGeometry.MaxX) / 2.0, stairPlateGeometry.MinY, num10));
				StairJoint stairJoint = HwAeoh3pmRj(StairJointType.TreadCleat, string_, v3_2, v3_, Math.Max(300.0, Td7ekYK9j9V.SectionHeightMm + 120.0), string.Concat(new string[5]
				{
					stairPart2.Spec,
					"|",
					(val.Count <= 1) ? string.Empty : val[val.Count - 1].Spec,
					"|",
					((object)stairTreadKind/*cast due to .constrained prefix*/).ToString()
				}), val.ToArray());
				stairJoint.FlightIndex = _003C_003Ec__DisplayClass107_.BkrJTSh9Utr.FlightIndex;
				if (!string.IsNullOrEmpty(text))
				{
					stairJoint.Note = text;
				}
				if (flag3)
				{
					stairJoint.CutDepthMm = 1.0;
				}
				if (uE6eANX0Di5)
				{
					stairJoint.Note = "KE TAM GIÁC PL" + LyGeo6YjeC6(Math.Max(6.0, XsuekEy7K7o.TreadBracketThicknessMm)) + " HÀN TRÊN CÁNH XƯƠNG h=6 - BẬC HÀN / BẮT VÍT LÊN KE";
				}
				var enumerator2 = val2.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						ValueTuple<V3, V3, double, double> current2 = enumerator2.Current;
						vvIeoGuHriq(stairJoint, new V3[1] { current2.Item1 }, current2.Item2, current2.Item3, current2.Item4);
					}
				}
				finally
				{
					((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	private static V2 A(double xn, double dir, double a, double z)
	{
		return new V2(xn + dir * a, z);
	}

	private StairPart V5cekPbCI2y(StairPartRole stairPartRole_0, string string_0, string string_1, List<V2> list_0, double double_12, double double_13, double double_14)
	{
		PartSolid partSolid = SolidPrimitiveBuilder.seOTDVidMBm(new PlaneFrame(new V3(0.0, 0.0, 0.0), V3.UnitX, V3.UnitZ), (System.Collections.Generic.IList<V2>)list_0, 0.0 - double_13, 0.0 - double_12);
		StairPart StairPart = EfTeoDBrSs3(stairPartRole_0, PartKind.Plate, string_1, string_0, new PartSolid[1] { partSolid });
		double num = Math.Abs(SteelStairSolidBuilder.EnueomWGrb7((System.Collections.Generic.IList<V2>)list_0));
		StairPart.LengthMm = double_13 - double_12;
		StairPart.ThicknessMm = double_14;
		StairPart.WidthMm = num / Math.Max(1.0, double_14);
		StairPart.MassKg = num * StairPart.LengthMm * 1E-09 * 7850.0;
		StairPart.Signature = string.Concat(new string[5]
		{
			((object)stairPartRole_0/*cast due to .constrained prefix*/).ToString(),
			"|",
			string_1,
			"|",
			Math.Round(StairPart.LengthMm).ToString()
		});
		return StairPart;
	}

	private List<StairPart> WHwekRgiHv7(StairPlateGeometry stairPlateGeometry_0, double double_12, StairFlightGeometry stairFlightGeometry_0)
	{
		_003C_003Ec__DisplayClass110_0 _003C_003Ec__DisplayClass110_0_ = default(_003C_003Ec__DisplayClass110_0);
		_003C_003Ec__DisplayClass110_0_.YqJJT8mhhOU = stairFlightGeometry_0;
		double num = Math.Max(6.0, XsuekEy7K7o.TreadBracketThicknessMm);
		double sectionWidthMm = Td7ekYK9j9V.SectionWidthMm;
		double num2 = _003C_003Ec__DisplayClass110_0_.YqJJT8mhhOU.EndX - _003C_003Ec__DisplayClass110_0_.YqJJT8mhhOU.StartX;
		_003C_003Ec__DisplayClass110_0_.k = ((Math.Abs(num2) >= 1E-06) ? ((_003C_003Ec__DisplayClass110_0_.YqJJT8mhhOU.TopZ - _003C_003Ec__DisplayClass110_0_.YqJJT8mhhOU.BottomZ - _003C_003Ec__DisplayClass110_0_.YqJJT8mhhOU.ActualRiserMm) / num2) : 0.0);
		_003C_003Ec__DisplayClass110_0_.Y8OJT5clI2T = gtoekDQyNw6(_003C_003Ec__DisplayClass110_0_.YqJJT8mhhOU);
		double num3 = stairPlateGeometry_0.MinX + 10.0;
		double num4 = stairPlateGeometry_0.MaxX - 10.0;
		List<StairPart> val = new List<StairPart>();
		bool[] array = new bool[2] { true, false };
		for (int i = 0; i < array.Length; i++)
		{
			double num5 = ((!array[i]) ? _003C_003Ec__DisplayClass110_0_.YqJJT8mhhOU.StringerYB : _003C_003Ec__DisplayClass110_0_.YqJJT8mhhOU.StringerYA);
			double num6 = ((num5 >= (_003C_003Ec__DisplayClass110_0_.YqJJT8mhhOU.LaneMinY + _003C_003Ec__DisplayClass110_0_.YqJJT8mhhOU.LaneMaxY) / 2.0) ? (-1.0) : 1.0);
			double num7 = num5 + num6 * (sectionWidthMm / 2.0 - num / 2.0 - 3.0);
			double num8 = hl7ekqmGjHM(num3, ref _003C_003Ec__DisplayClass110_0_);
			double num9 = hl7ekqmGjHM(num4, ref _003C_003Ec__DisplayClass110_0_);
			List<V2> val2 = new List<V2>();
			if (double_12 - num8 <= 2.0 || !(double_12 - num9 > 2.0))
			{
				if (Math.Abs(num9 - num8) > 1E-06)
				{
					double num10 = num3 + (double_12 - num8) / (num9 - num8) * (num4 - num3);
					double num11 = ((double_12 - num8 <= 2.0) ? num4 : num3);
					double y = ((double_12 - num8 <= 2.0) ? num9 : num8);
					if (Math.Abs(num10 - num11) > 5.0)
					{
						val2.AddRange((System.Collections.Generic.IEnumerable<V2>)new V2[3]
						{
							new V2(num11, y),
							new V2(num10, double_12),
							new V2(num11, double_12)
						});
					}
				}
			}
			else
			{
				val2.AddRange((System.Collections.Generic.IEnumerable<V2>)new V2[4]
				{
					new V2(num3, num8),
					new V2(num4, num9),
					new V2(num4, double_12),
					new V2(num3, double_12)
				});
			}
			if (val2.Count >= 3)
			{
				PartSolid partSolid = SolidPrimitiveBuilder.seOTDVidMBm(new PlaneFrame(new V3(0.0, 0.0, 0.0), V3.UnitX, V3.UnitZ), (System.Collections.Generic.IList<V2>)val2, 0.0 - (num7 + num / 2.0), 0.0 - (num7 - num / 2.0));
				double num12 = Math.Abs(SteelStairSolidBuilder.EnueomWGrb7((System.Collections.Generic.IList<V2>)val2));
				StairPart StairPart = EfTeoDBrSs3(StairPartRole.TreadCleat, PartKind.Plate, "PL" + LyGeo6YjeC6(num) + " KE ĐỠ BẬC", "Ke tam giác đỡ bậc", new PartSolid[1] { partSolid });
				StairPart.ThicknessMm = num;
				StairPart.LengthMm = Math.Abs(num4 - num3);
				StairPart.MassKg = num12 * num * 1E-09 * 7850.0;
				StairPart.Signature = "Bracket|" + LyGeo6YjeC6(num) + "|" + Math.Round(num12 / 100.0);
				StairPart.FlightIndex = _003C_003Ec__DisplayClass110_0_.YqJJT8mhhOU.FlightIndex;
				val.Add(StairPart);
			}
		}
		return val;
	}

	private double cYRekJwUjPt()
	{
		return XsuekEy7K7o.TreadKind switch
		{
			StairTreadKind.Grating => Math.Max(20.0, XsuekEy7K7o.GratingBarHeightMm), 
			StairTreadKind.ConcretePan => Math.Max(25.0, XsuekEy7K7o.PanDepthMm), 
			_ => Math.Max(2.0, aYOekaUmMAP.TreadPlateThicknessMm), 
		};
	}

	private double gtoekDQyNw6(StairFlightGeometry stairFlightGeometry_0)
	{
		if (uE6eANX0Di5)
		{
			return stairFlightGeometry_0.ActualRiserMm + Math.Max(NlMekd87UAo, cYRekJwUjPt());
		}
		return 0.0;
	}

	private List<StairPart> hFXekbLscd0(StairPlateGeometry stairPlateGeometry_0, double double_12, StairFlightGeometry stairFlightGeometry_0)
	{
		double cleatLegMm = XsuekEy7K7o.CleatLegMm;
		double cleatThicknessMm = XsuekEy7K7o.CleatThicknessMm;
		List<StairPart> val = new List<StairPart>();
		bool[] array = new bool[2] { true, false };
		foreach (bool num in array)
		{
			double num2 = ((!num) ? (-1.0) : 1.0);
			double num3 = ((!num) ? stairPlateGeometry_0.MaxY : stairPlateGeometry_0.MinY);
			List<V2> obj = new List<V2>();
			obj.Add(new V2(num3, double_12));
			obj.Add(new V2(num3 + num2 * cleatLegMm, double_12));
			obj.Add(new V2(num3 + num2 * cleatLegMm, double_12 - cleatThicknessMm));
			obj.Add(new V2(num3 + num2 * cleatThicknessMm, double_12 - cleatThicknessMm));
			obj.Add(new V2(num3 + num2 * cleatThicknessMm, double_12 - cleatLegMm));
			obj.Add(new V2(num3, double_12 - cleatLegMm));
			List<V2> ilist_ = obj;
			PartSolid partSolid = SolidPrimitiveBuilder.seOTDVidMBm(new PlaneFrame(new V3(0.0, 0.0, 0.0), V3.UnitY, V3.UnitZ), (System.Collections.Generic.IList<V2>)ilist_, stairPlateGeometry_0.MinX + 10.0, stairPlateGeometry_0.MaxX - 10.0);
			double num4 = stairPlateGeometry_0.MaxX - stairPlateGeometry_0.MinX - 20.0;
			StairPart StairPart = EfTeoDBrSs3(StairPartRole.TreadCleat, PartKind.Plate, string.Concat(new string[6]
			{
				"L",
				LyGeo6YjeC6(cleatLegMm),
				"x",
				LyGeo6YjeC6(cleatLegMm),
				"x",
				LyGeo6YjeC6(cleatThicknessMm)
			}), "Thép góc đỡ bậc", new PartSolid[1] { partSolid });
			StairPart.LengthMm = num4;
			StairPart.MassKg = (2.0 * cleatLegMm - cleatThicknessMm) * cleatThicknessMm * 1E-06 * 7850.0 * num4 / 1000.0;
			StairPart.Signature = "Cleat|" + StairPart.Spec + "|" + Math.Round(num4);
			StairPart.FlightIndex = stairFlightGeometry_0.FlightIndex;
			val.Add(StairPart);
		}
		return val;
	}

	private List<double> oHwekvwqUgh(double double_12, double double_13)
	{
		_003C_003Ec__DisplayClass114_0 _003C_003Ec__DisplayClass114_ = new _003C_003Ec__DisplayClass114_0();
		_003C_003Ec__DisplayClass114_.zBhJT18gOaM = this;
		List<double> val = new List<double>();
		int columnSpliceEveryStories = XsuekEy7K7o.ColumnSpliceEveryStories;
		if (columnSpliceEveryStories > 0)
		{
			List<StairLandingGeometry> val2 = Enumerable.ToList<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)Enumerable.OrderBy<StairLandingGeometry, double>(Enumerable.Where<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)hNJekK8v2o0.Landings, _003C_003Ec._003C_003E9__114_0 ?? (_003C_003Ec._003C_003E9__114_0 = _003C_003Ec._003C_003E9._003CColumnSpliceZs_003Eb__114_0)), _003C_003Ec._003C_003E9__114_1 ?? (_003C_003Ec._003C_003E9__114_1 = _003C_003Ec._003C_003E9._003CColumnSpliceZs_003Eb__114_1)));
			List<StairLandingGeometry> val3 = Enumerable.ToList<StairLandingGeometry>(Enumerable.Where<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)hNJekK8v2o0.Landings, _003C_003Ec._003C_003E9__114_2 ?? (_003C_003Ec._003C_003E9__114_2 = _003C_003Ec._003C_003E9._003CColumnSpliceZs_003Eb__114_2)));
			_003C_003Ec__DisplayClass114_.jy4JTue5y1c = Math.Max(10.0, XsuekEy7K7o.SplicePlateThicknessMm);
			for (int i = columnSpliceEveryStories; i <= val2.Count; i += columnSpliceEveryStories)
			{
				_003C_003Ec__DisplayClass114_1 _003C_003Ec__DisplayClass114_2 = new _003C_003Ec__DisplayClass114_1();
				_003C_003Ec__DisplayClass114_2.ckIJTqSfcHN = _003C_003Ec__DisplayClass114_;
				_003C_003Ec__DisplayClass114_2.boRJTOVLmgF = val2[i - 1].TopZ + Math.Max(300.0, XsuekEy7K7o.ColumnSpliceAboveFloorMm);
				if (_003C_003Ec__DisplayClass114_2.boRJTOVLmgF <= double_13 - 1500.0 && !(_003C_003Ec__DisplayClass114_2.boRJTOVLmgF < double_12 + 1500.0))
				{
					_003C_003Ec__DisplayClass114_2.h = PHRekFZFTIU.SectionHeightMm;
					if (!Enumerable.Any<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)val3, (Func<StairLandingGeometry, bool>)_003C_003Ec__DisplayClass114_2.aSCJT7S1BdY))
					{
						val.Add(_003C_003Ec__DisplayClass114_2.boRJTOVLmgF);
					}
					else
					{
						YqBek4OYW1v.Warnings.Add("Mối nối cột tại cao độ " + LyGeo6YjeC6(_003C_003Ec__DisplayClass114_2.boRJTOVLmgF) + " trùng vùng dầm chiếu nghỉ - đã bỏ, cần chỉnh cao độ nối cột.");
					}
				}
			}
			return val;
		}
		return val;
	}

	private void N2CekBJBmsK(StairPart stairPart_0, StairPart stairPart_1, double double_12, double double_13, double double_14)
	{
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(10.0, XsuekEy7K7o.SplicePlateThicknessMm);
		double num2 = Math.Max(12.0, XsuekEy7K7o.SpliceBoltDiameterMm);
		double sectionHeightMm = F7dekAb98VX.SectionHeightMm;
		double sectionWidthMm = F7dekAb98VX.SectionWidthMm;
		double num3 = Math.Max(30.0, 1.5 * num2);
		double num4 = Math.Max(15.0, 0.8 * num2);
		double double_15 = sectionHeightMm / 2.0 + num4 + num3;
		double double_16 = sectionWidthMm / 2.0 + num4 + num3;
		double_15 = V1seoQndsw3(double_15, 5.0);
		double_16 = V1seoQndsw3(double_16, 5.0);
		StairPart StairPart = f8ieovsYgxV(StairPartRole.SplicePlate, "Bản mã nối cột", SteelStairSolidBuilder.Box(double_12 - double_15, double_13 - double_16, double_14 - num, double_12 + double_15, double_13 + double_16, double_14), num, 2.0 * double_16, 2.0 * double_15);
		StairPart stairPart2 = f8ieovsYgxV(StairPartRole.SplicePlate, "Bản mã nối cột", SteelStairSolidBuilder.Box(double_12 - double_15, double_13 - double_16, double_14, double_12 + double_15, double_13 + double_16, double_14 + num), num, 2.0 * double_16, 2.0 * double_15);
		V3 v3_ = ((double_13 >= hNJekK8v2o0.TotalWidthMm / 2.0) ? (-V3.UnitY) : V3.UnitY);
		StairJoint stairJoint = HwAeoh3pmRj(StairJointType.ColumnSplice, "Nối cột - 2 bản mã đầu cột + 4 bu lông M" + LyGeo6YjeC6(num2) + " (10.9)", new V3(double_12, double_13, double_14), v3_, Math.Max(350.0, double_15 + 200.0), string.Concat(new string[5]
		{
			stairPart_0.Spec,
			"|",
			StairPart.Spec,
			"|M",
			LyGeo6YjeC6(num2)
		}), stairPart_0, stairPart_1, StairPart, stairPart2);
		stairJoint.Note = "BẢN MÃ HÀN ĐẦU CỘT h=8 BAO QUANH - XIẾT BU LÔNG CƯỜNG ĐỘ CAO M" + LyGeo6YjeC6(num2) + " (10.9) TẠI HIỆN TRƯỜNG";
		double num5 = sectionHeightMm / 2.0 + num4;
		double num6 = sectionWidthMm / 2.0 + num4;
		List<V3> val = new List<V3>();
		double[] array = new double[2] { -1.0, 1.0 };
		foreach (double num7 in array)
		{
			double[] array2 = new double[2] { -1.0, 1.0 };
			foreach (double num8 in array2)
			{
				val.Add(new V3(double_12 + num7 * num5, double_13 + num8 * num6, double_14 - num));
			}
		}
		var enumerator = vvIeoGuHriq(stairJoint, (System.Collections.Generic.IEnumerable<V3>)val, V3.UnitZ, num2, 2.0 * num).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				StairPart current = enumerator.Current;
				current.Spec += " (10.9)";
				current.Signature += "|10.9";
			}
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	private void TXsekGeEdEf(StairJoint stairJoint_0, System.Collections.Generic.IEnumerable<V3> ienumerable_0, double double_12, double double_13, double double_14, bool bool_4)
	{
		System.Collections.Generic.IEnumerator<V3> enumerator = ienumerable_0.GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				V3 current = enumerator.Current;
				double double_15 = ((!bool_4) ? (double_14 + double_12 + 60.0) : (double_14 + double_12 + double_13 * 1.5));
				StairPart StairPart = EfTeoDBrSs3((!bool_4) ? StairPartRole.AnchorBolt : StairPartRole.ChemAnchor, PartKind.Bolt, "M" + LyGeo6YjeC6(double_13) + "x" + LyGeo6YjeC6(V1seoQndsw3(double_15, 5.0)), (!bool_4) ? "Bu lông neo" : "Bu lông hóa chất", (System.Collections.Generic.IEnumerable<PartSolid>)SteelStairSolidBuilder.g7teo9xve4E(current, double_13, double_14, double_12));
				StairPart.LengthMm = V1seoQndsw3(double_15, 5.0);
				StairPart.MassKg = Math.PI * double_13 * double_13 / 4.0 * StairPart.LengthMm * 1E-09 * 7850.0;
				StairPart.Signature = ((!bool_4) ? "Anchor|" : "Chem|") + StairPart.Spec;
				StairPart.JointId = stairJoint_0.Id;
				stairJoint_0.PartIds.Add(StairPart.Id);
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	private void srsekhpQQAW()
	{
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		double sectionHeightMm = F7dekAb98VX.SectionHeightMm;
		double sectionWidthMm = F7dekAb98VX.SectionWidthMm;
		double num = Math.Max(30.0, XsuekEy7K7o.BraceFlatWidthMm);
		double num2 = Math.Max(4.0, XsuekEy7K7o.BraceFlatThicknessMm);
		double num3 = Math.Max(6.0, XsuekEy7K7o.BraceGussetThicknessMm);
		double num4 = 150.0;
		double double_ = sectionHeightMm / 2.0 + 25.0;
		string text = "FB" + LyGeo6YjeC6(num) + "x" + LyGeo6YjeC6(num2);
		List<double> obj = new List<double>();
		obj.Add(XsuekEy7K7o.BasePlateThicknessMm + 250.0);
		List<double> val = obj;
		System.Collections.Generic.IEnumerator<StairLandingGeometry> enumerator = ((System.Collections.Generic.IEnumerable<StairLandingGeometry>)Enumerable.OrderBy<StairLandingGeometry, double>(Enumerable.Where<StairLandingGeometry>((System.Collections.Generic.IEnumerable<StairLandingGeometry>)hNJekK8v2o0.Landings, _003C_003Ec._003C_003E9__118_0 ?? (_003C_003Ec._003C_003E9__118_0 = _003C_003Ec._003C_003E9._003CBuildBracing_003Eb__118_0)), _003C_003Ec._003C_003E9__118_1 ?? (_003C_003Ec._003C_003E9__118_1 = _003C_003Ec._003C_003E9._003CBuildBracing_003Eb__118_1))).GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				StairLandingGeometry current = enumerator.Current;
				val.Add(NtyeorcU5KW(current) - PHRekFZFTIU.SectionHeightMm / 2.0);
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
		if (val.Count < 2)
		{
			return;
		}
		System.Collections.Generic.IEnumerator<double> enumerator2 = l0IekHYkniQ().GetEnumerator();
		try
		{
			_003C_003Ec__DisplayClass118_0 _003C_003Ec__DisplayClass118_0_ = default(_003C_003Ec__DisplayClass118_0);
			while (((System.Collections.IEnumerator)enumerator2).MoveNext())
			{
				double current2 = enumerator2.Current;
				double num5 = ((current2 >= hNJekK8v2o0.TotalWidthMm / 2.0) ? 1.0 : (-1.0));
				double num6 = current2 + num5 * sectionWidthMm / 2.0;
				double num7 = num6 + num5 * num3;
				_003C_003Ec__DisplayClass118_0_.dFeJTga8rZr = new Dictionary<ValueTuple<int, int>, List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>>();
				for (int i = 0; i + 1 < val.Count; i++)
				{
					w7ZijdJTUnIQfww9wZAH w7ZijdJTUnIQfww9wZAH = CNAekQKIYnA(0.0, val[i], JveekpIFcya, val[i + 1], double_, num7, num5, num, num2, bool_4: false, text);
					w7ZijdJTUnIQfww9wZAH w7ZijdJTUnIQfww9wZAH2 = CNAekQKIYnA(JveekpIFcya, val[i], 0.0, val[i + 1], double_, num7 + num5 * num2, num5, num, num2, bool_4: true, text);
					MOVekgPAfmZ(0, i, w7ZijdJTUnIQfww9wZAH, bool_4: true, ref _003C_003Ec__DisplayClass118_0_);
					MOVekgPAfmZ(1, i + 1, w7ZijdJTUnIQfww9wZAH, bool_4: false, ref _003C_003Ec__DisplayClass118_0_);
					MOVekgPAfmZ(1, i, w7ZijdJTUnIQfww9wZAH2, bool_4: true, ref _003C_003Ec__DisplayClass118_0_);
					MOVekgPAfmZ(0, i + 1, w7ZijdJTUnIQfww9wZAH2, bool_4: false, ref _003C_003Ec__DisplayClass118_0_);
					double num8 = Math.Atan2(Math.Abs(val[i + 1] - val[i]), JveekpIFcya) * 180.0 / Math.PI;
					if (!(num8 >= 25.0) || num8 > 65.0)
					{
						YqBek4OYW1v.Warnings.Add(string.Concat(new string[5]
						{
							"Góc giằng chéo tầng ",
							(i + 1).ToString((IFormatProvider)(object)CultureInfo.InvariantCulture),
							" = ",
							num8.ToString("0", (IFormatProvider)(object)CultureInfo.InvariantCulture),
							"° (nên 30°-60°)."
						}));
					}
					W0LekXY8Tk5(w7ZijdJTUnIQfww9wZAH, w7ZijdJTUnIQfww9wZAH2, num5, num2);
				}
				System.Collections.Generic.IEnumerator<KeyValuePair<ValueTuple<int, int>, List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>>> enumerator3 = ((System.Collections.Generic.IEnumerable<KeyValuePair<ValueTuple<int, int>, List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>>>)Enumerable.ThenBy<KeyValuePair<ValueTuple<int, int>, List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>>, int>(Enumerable.OrderBy<KeyValuePair<ValueTuple<int, int>, List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>>, int>((System.Collections.Generic.IEnumerable<KeyValuePair<ValueTuple<int, int>, List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>>>)_003C_003Ec__DisplayClass118_0_.dFeJTga8rZr, _003C_003Ec._003C_003E9__118_3 ?? (_003C_003Ec._003C_003E9__118_3 = _003C_003Ec._003C_003E9._003CBuildBracing_003Eb__118_3)), _003C_003Ec._003C_003E9__118_4 ?? (_003C_003Ec._003C_003E9__118_4 = _003C_003Ec._003C_003E9._003CBuildBracing_003Eb__118_4))).GetEnumerator();
				try
				{
					while (((System.Collections.IEnumerator)enumerator3).MoveNext())
					{
						KeyValuePair<ValueTuple<int, int>, List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>> current3 = enumerator3.Current;
						double num9 = ((current3.Key.Item1 == 0) ? 0.0 : JveekpIFcya);
						double z = val[current3.Key.Item2];
						double num10 = ((current3.Key.Item1 == 0) ? 1.0 : (-1.0));
						double num11 = 1.7976931348623157E+308;
						double num12 = -1.7976931348623157E+308;
						double num13 = 1.7976931348623157E+308;
						double num14 = -1.7976931348623157E+308;
						var enumerator4 = current3.Value.GetEnumerator();
						try
						{
							while (enumerator4.MoveNext())
							{
								ValueTuple<w7ZijdJTUnIQfww9wZAH, bool> current4 = enumerator4.Current;
								System.Collections.Generic.IEnumerator<V3> enumerator5 = o3Pek6XePAv(current4.Item1, current4.Item2, num4, num).GetEnumerator();
								try
								{
									while (((System.Collections.IEnumerator)enumerator5).MoveNext())
									{
										V3 current5 = enumerator5.Current;
										num11 = Math.Min(num11, current5.X);
										num12 = Math.Max(num12, current5.X);
										num13 = Math.Min(num13, current5.Z);
										num14 = Math.Max(num14, current5.Z);
									}
								}
								finally
								{
									((System.IDisposable)enumerator5)?.Dispose();
								}
							}
						}
						finally
						{
							((System.IDisposable)enumerator4/*cast due to .constrained prefix*/).Dispose();
						}
						double num15 = num9 - num10 * sectionHeightMm / 2.0;
						double num16 = ((num10 <= 0.0) ? JVGekwSRW9V(num11 - 25.0, 5.0) : V1seoQndsw3(num12 + 25.0, 5.0));
						double num17 = JVGekwSRW9V(num13 - 25.0, 5.0);
						double num18 = V1seoQndsw3(num14 + 25.0, 5.0);
						num17 = Math.Max(num17, XsuekEy7K7o.BasePlateThicknessMm + 40.0);
						double num19 = Math.Abs(num16 - num15);
						double num20 = num18 - num17;
						StairPart StairPart = f8ieovsYgxV(StairPartRole.BraceGusset, "Bản mã giằng", SteelStairSolidBuilder.Box(Math.Min(num15, num16), Math.Min(num6, num6 + num5 * num3), num17, Math.Max(num15, num16), Math.Max(num6, num6 + num5 * num3), num18), num3, num19, num20);
						StairJoint stairJoint = HwAeoh3pmRj(StairJointType.BraceEnd, "Nút giằng chéo - bản mã ốp mép cánh cột (" + (2 * current3.Value.Count).ToString((IFormatProvider)(object)CultureInfo.InvariantCulture) + " bu lông)", new V3(num9, num6 + num5 * num3, z), new V3(0.0, 0.0 - num5, 0.0), Math.Max(380.0, Math.Max(num19, num20) / 2.0 + 120.0), string.Concat(new string[5]
						{
							text,
							"|",
							StairPart.Spec,
							"|",
							current3.Value.Count.ToString((IFormatProvider)(object)CultureInfo.InvariantCulture)
						}), StairPart);
						stairJoint.Note = "BẢN MÃ GIẰNG HÀN MÉP CÁNH CỘT h=6 - MỖI THANH 2 BU LÔNG M16 (THANH NGOÀI CÓ BẢN ĐỆM)";
						enumerator4 = current3.Value.GetEnumerator();
						try
						{
							while (enumerator4.MoveNext())
							{
								ValueTuple<w7ZijdJTUnIQfww9wZAH, bool> current6 = enumerator4.Current;
								fqCekr0pTED(stairJoint, current6.Item1, current6.Item2, num5, num2, num3, num4);
							}
						}
						finally
						{
							((System.IDisposable)enumerator4/*cast due to .constrained prefix*/).Dispose();
						}
					}
				}
				finally
				{
					((System.IDisposable)enumerator3)?.Dispose();
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator2)?.Dispose();
		}
	}

	private static double JVGekwSRW9V(double double_12, double double_13)
	{
		return Math.Floor(double_12 / double_13) * double_13;
	}

	private w7ZijdJTUnIQfww9wZAH CNAekQKIYnA(double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, bool bool_4, string string_0)
	{
		double num = ((double_14 <= double_12) ? (-1.0) : 1.0);
		double num2 = double_12 + num * double_16;
		double num3 = double_14 - num * double_16;
		double num4 = (double_15 - double_13) / (double_14 - double_12);
		V3 v = new V3(num2, double_17, double_13 + num4 * (num2 - double_12));
		V3 v2 = new V3(num3, double_17, double_13 + num4 * (num3 - double_12));
		V3 p2MJTLQOEG = (v2 - v).Normalize();
		V3 v3_ = new V3(0.0 - p2MJTLQOEG.Z, 0.0, p2MJTLQOEG.X);
		V3 v3_2 = new V3(0.0, double_18, 0.0);
		PlaneFrame PlaneFrame = new PlaneFrame(v, v3_, v3_2);
		double num5 = V3.Dot(v2 - v, PlaneFrame.N);
		PartSolid partSolid = SolidPrimitiveBuilder.seOTDVidMBm(PlaneFrame, (System.Collections.Generic.IList<V2>)SteelStairSolidBuilder.r9xeolAS6Cv((0.0 - double_19) / 2.0, 0.0, double_19 / 2.0, double_20), 0.0, num5);
		double length = (v2 - v).Length;
		StairPart StairPart = EfTeoDBrSs3(StairPartRole.Brace, PartKind.Member, string_0, "Thanh giằng chéo", new PartSolid[1] { partSolid });
		StairPart.AxisStart = v;
		StairPart.AxisEnd = v2;
		StairPart.LengthMm = length;
		StairPart.ThicknessMm = double_20;
		StairPart.WidthMm = double_19;
		StairPart.MassKg = double_19 * double_20 * length * 1E-09 * 7850.0;
		StairPart.Signature = "Brace|" + string_0 + "|" + Math.Round(length).ToString((IFormatProvider)(object)CultureInfo.InvariantCulture);
		return new w7ZijdJTUnIQfww9wZAH
		{
			Part = StairPart,
			A = v,
			B = v2,
			P2MJTLQOEG7 = p2MJTLQOEG,
			Length = length,
			iCmJTChb1T5 = bool_4,
			Plane = PlaneFrame,
			sKKJTiG1sCN = num5
		};
	}

	[IteratorStateMachine(typeof(_003CBraceEndCorners_003Ed__121))]
	private static System.Collections.Generic.IEnumerable<V3> o3Pek6XePAv(w7ZijdJTUnIQfww9wZAH w7ZijdJTUnIQfww9wZAH_0, bool bool_4, double double_12, double double_13)
	{
		V3 e = (bool_4 ? w7ZijdJTUnIQfww9wZAH_0.A : w7ZijdJTUnIQfww9wZAH_0.B);
		V3 inward = ((!bool_4) ? (-w7ZijdJTUnIQfww9wZAH_0.P2MJTLQOEG7) : w7ZijdJTUnIQfww9wZAH_0.P2MJTLQOEG7);
		V3 u = new V3(0.0 - w7ZijdJTUnIQfww9wZAH_0.P2MJTLQOEG7.Z, 0.0, w7ZijdJTUnIQfww9wZAH_0.P2MJTLQOEG7.X);
		double[] array = new double[2] { 0.0, double_12 };
		foreach (double s in array)
		{
			double[] array2 = new double[2] { -0.5, 0.5 };
			foreach (double num in array2)
			{
				yield return e + inward * s + u * (num * double_13);
			}
		}
	}

	private void fqCekr0pTED(StairJoint stairJoint_0, w7ZijdJTUnIQfww9wZAH w7ZijdJTUnIQfww9wZAH_0, bool bool_4, double double_12, double double_13, double double_14, double double_15)
	{
		V3 v = (bool_4 ? w7ZijdJTUnIQfww9wZAH_0.A : w7ZijdJTUnIQfww9wZAH_0.B);
		V3 v2 = ((!bool_4) ? (-w7ZijdJTUnIQfww9wZAH_0.P2MJTLQOEG7) : w7ZijdJTUnIQfww9wZAH_0.P2MJTLQOEG7);
		stairJoint_0.PartIds.Add(w7ZijdJTUnIQfww9wZAH_0.Part.Id);
		if (w7ZijdJTUnIQfww9wZAH_0.iCmJTChb1T5)
		{
			double double_16 = ((!bool_4) ? (w7ZijdJTUnIQfww9wZAH_0.sKKJTiG1sCN - (double)Math.Sign(w7ZijdJTUnIQfww9wZAH_0.sKKJTiG1sCN) * double_15) : 0.0);
			double double_17 = ((!bool_4) ? w7ZijdJTUnIQfww9wZAH_0.sKKJTiG1sCN : ((double)Math.Sign(w7ZijdJTUnIQfww9wZAH_0.sKKJTiG1sCN) * double_15));
			PartSolid cguYPNTJXhq2BXiUG8vq_ = SolidPrimitiveBuilder.seOTDVidMBm(w7ZijdJTUnIQfww9wZAH_0.Plane, (System.Collections.Generic.IList<V2>)SteelStairSolidBuilder.r9xeolAS6Cv((0.0 - w7ZijdJTUnIQfww9wZAH_0.Part.WidthMm) / 2.0, 0.0 - double_13, w7ZijdJTUnIQfww9wZAH_0.Part.WidthMm / 2.0, 0.0), double_16, double_17);
			StairPart StairPart = f8ieovsYgxV(StairPartRole.EndPlate, "Bản đệm giằng", cguYPNTJXhq2BXiUG8vq_, double_13, w7ZijdJTUnIQfww9wZAH_0.Part.WidthMm, double_15);
			StairPart.JointId = stairJoint_0.Id;
			stairJoint_0.PartIds.Add(StairPart.Id);
		}
		double double_18 = double_13 + double_14 + ((!w7ZijdJTUnIQfww9wZAH_0.iCmJTChb1T5) ? 0.0 : double_13);
		double y = v.Y + double_12 * double_13;
		List<V3> val = new List<V3>();
		double[] array = new double[2] { 45.0, 105.0 };
		foreach (double num in array)
		{
			V3 v3 = v + v2 * num;
			val.Add(new V3(v3.X, y, v3.Z));
		}
		vvIeoGuHriq(stairJoint_0, (System.Collections.Generic.IEnumerable<V3>)val, new V3(0.0, 0.0 - double_12, 0.0), 16.0, double_18);
	}

	private void W0LekXY8Tk5(w7ZijdJTUnIQfww9wZAH w7ZijdJTUnIQfww9wZAH_0, w7ZijdJTUnIQfww9wZAH w7ZijdJTUnIQfww9wZAH_1, double double_12, double double_13)
	{
		double x = w7ZijdJTUnIQfww9wZAH_0.A.X;
		double z = w7ZijdJTUnIQfww9wZAH_0.A.Z;
		double x2 = w7ZijdJTUnIQfww9wZAH_0.P2MJTLQOEG7.X;
		double z2 = w7ZijdJTUnIQfww9wZAH_0.P2MJTLQOEG7.Z;
		double x3 = w7ZijdJTUnIQfww9wZAH_1.A.X;
		double z3 = w7ZijdJTUnIQfww9wZAH_1.A.Z;
		double x4 = w7ZijdJTUnIQfww9wZAH_1.P2MJTLQOEG7.X;
		double z4 = w7ZijdJTUnIQfww9wZAH_1.P2MJTLQOEG7.Z;
		double num = x2 * z4 - z2 * x4;
		if (Math.Abs(num) >= 1E-09)
		{
			double num2 = ((x3 - x) * z4 - (z3 - z) * x4) / num;
			if (num2 >= 0.0 && !(num2 > w7ZijdJTUnIQfww9wZAH_0.Length))
			{
				V3 v = new V3(x + x2 * num2, w7ZijdJTUnIQfww9wZAH_1.A.Y + double_12 * double_13, z + z2 * num2);
				StairJoint stairJoint = HwAeoh3pmRj(StairJointType.BraceCross, "Giao 2 thanh giằng chéo (1 bu lông)", new V3(v.X, w7ZijdJTUnIQfww9wZAH_0.A.Y, v.Z), new V3(0.0, 0.0 - double_12, 0.0), 250.0, w7ZijdJTUnIQfww9wZAH_0.Part.Spec + "|X", w7ZijdJTUnIQfww9wZAH_0.Part, w7ZijdJTUnIQfww9wZAH_1.Part);
				stairJoint.Note = "BU LÔNG M16 TẠI GIAO ĐIỂM - KHÔNG HÀN";
				vvIeoGuHriq(stairJoint, new V3[1] { v }, new V3(0.0, 0.0 - double_12, 0.0), 16.0, 2.0 * double_13);
			}
		}
	}

	private void C5cek0ah5iV(StairLandingGeometry stairLandingGeometry_0)
	{
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass124_0 _003C_003Ec__DisplayClass124_ = new _003C_003Ec__DisplayClass124_0();
		_003C_003Ec__DisplayClass124_.OTRJTKAoQER = stairLandingGeometry_0;
		StairPart StairPart = Enumerable.FirstOrDefault<StairPart>((System.Collections.Generic.IEnumerable<StairPart>)YqBek4OYW1v.Parts, (Func<StairPart, bool>)_003C_003Ec__DisplayClass124_.TA6JTaQYQB4);
		if (StairPart == null)
		{
			YqBek4OYW1v.Warnings.Add("Chiếu nghỉ " + _003C_003Ec__DisplayClass124_.OTRJTKAoQER.LevelName + ": không có dầm ngoài để gác lên mép sàn.");
			return;
		}
		StairPart.DOre4CeuLsG(out var v3_, out var v3_2);
		double num = fyLeoXu3hw4(_003C_003Ec__DisplayClass124_.OTRJTKAoQER);
		double num2 = (_003C_003Ec__DisplayClass124_.OTRJTKAoQER.IsLeft ? (-1.0) : 1.0);
		double num3 = ((num2 <= 0.0) ? (num - v3_.X) : (v3_2.X - num));
		double num4 = ((!Enumerable.Any<double>(l0IekHYkniQ())) ? 0.0 : (F7dekAb98VX.SectionHeightMm / 2.0));
		double num5 = num + num2 * (Math.Max(num3, num4) + 10.0);
		double num6 = Math.Max(6.0, XsuekEy7K7o.SlabSeatAngleThicknessMm);
		double num7 = Math.Max(num3, num4) + 10.0 - num3 + 50.0;
		double num8 = Math.Max(XsuekEy7K7o.SlabSeatAngleLegMm, num7);
		num8 = ((num8 > 100.0) ? ((num8 <= 125.0) ? 125.0 : 150.0) : 100.0);
		double z = v3_.Z;
		double double_ = Math.Max(10.0, XsuekEy7K7o.ChemAnchorDiameterMm);
		double num9 = Math.Max(80.0, XsuekEy7K7o.ChemAnchorEmbedMm);
		double num10 = Math.Max(4.0, PHRekFZFTIU.FlangeThicknessMm);
		string text = string.Concat(new string[6]
		{
			"L",
			LyGeo6YjeC6(num8),
			"x",
			LyGeo6YjeC6(num8),
			"x",
			LyGeo6YjeC6(num6)
		});
		double num11 = Math.Min(_003C_003Ec__DisplayClass124_.OTRJTKAoQER.TopZ - 400.0, z - num8 - 100.0);
		YqBek4OYW1v.SlabBoxes.Add(new double[6]
		{
			Math.Min(num5, num5 + num2 * 500.0),
			-800.0,
			Math.Max(num5, num5 + num2 * 500.0),
			hNJekK8v2o0.TotalWidthMm + 800.0,
			num11,
			_003C_003Ec__DisplayClass124_.OTRJTKAoQER.TopZ
		});
		double num12 = v3_.Y + 150.0;
		double num13 = v3_2.Y - 150.0;
		int num14 = Math.Max(2, (int)Math.Ceiling((num13 - num12) / 1200.0) + 1);
		double num15 = 150.0;
		List<V2> obj = new List<V2>();
		obj.Add(new V2(num5, z));
		obj.Add(new V2(num5 - num2 * num8, z));
		obj.Add(new V2(num5 - num2 * num8, z - num6));
		obj.Add(new V2(num5 - num2 * num6, z - num6));
		obj.Add(new V2(num5 - num2 * num6, z - num8));
		obj.Add(new V2(num5, z - num8));
		List<V2> ilist_ = obj;
		PlaneFrame gLyLilTJsDWwSNMTopQU_ = new PlaneFrame(new V3(0.0, 0.0, 0.0), V3.UnitX, V3.UnitZ);
		for (int i = 0; i < num14; i++)
		{
			double num16 = ((num14 != 1) ? (num12 + (num13 - num12) * (double)i / (double)(num14 - 1)) : ((num12 + num13) / 2.0));
			PartSolid partSolid = SolidPrimitiveBuilder.seOTDVidMBm(gLyLilTJsDWwSNMTopQU_, (System.Collections.Generic.IList<V2>)ilist_, 0.0 - (num16 + num15 / 2.0), 0.0 - (num16 - num15 / 2.0));
			StairPart stairPart2 = EfTeoDBrSs3(StairPartRole.SlabSeat, PartKind.Plate, text, "Gối thép góc mép sàn", new PartSolid[1] { partSolid });
			stairPart2.LengthMm = num15;
			stairPart2.MassKg = (2.0 * num8 - num6) * num6 * num15 * 1E-09 * 7850.0;
			stairPart2.Signature = "SlabSeat|" + text + "|" + LyGeo6YjeC6(num15);
			stairPart2.LandingIndex = _003C_003Ec__DisplayClass124_.OTRJTKAoQER.StationIndex;
			StairJoint stairJoint = HwAeoh3pmRj(StairJointType.SlabEdgeSeat, "Dầm chiếu nghỉ tầng - gối thép góc " + text + " bắt mép sàn BTCT", new V3(num5, num16, z), V3.UnitY, 320.0, string.Concat(new string[5]
			{
				StairPart.Spec,
				"|",
				text,
				"|M",
				LyGeo6YjeC6(double_)
			}), StairPart, stairPart2);
			stairJoint.LandingIndex = _003C_003Ec__DisplayClass124_.OTRJTKAoQER.StationIndex;
			stairJoint.Note = string.Concat(new string[5]
			{
				"GỐI THÉP GÓC BẮT 2 BU LÔNG HÓA CHẤT M",
				LyGeo6YjeC6(double_),
				" NEO SÂU ",
				LyGeo6YjeC6(num9),
				" VÀO MÉP SÀN / DẦM BIÊN - DẦM BẮT 2 BU LÔNG M16 LỖ OVAN"
			});
			double x = num + num2 * (num3 - 22.0);
			List<V3> val = new List<V3>();
			double[] array = new double[2] { -1.0, 1.0 };
			foreach (double num17 in array)
			{
				val.Add(new V3(x, num16 + num17 * 40.0, z - num6));
			}
			vvIeoGuHriq(stairJoint, (System.Collections.Generic.IEnumerable<V3>)val, V3.UnitZ, 16.0, num6 + num10);
			List<V3> val2 = new List<V3>();
			array = new double[2] { -1.0, 1.0 };
			foreach (double num18 in array)
			{
				val2.Add(new V3(num5 - num2 * num6, num16 + num18 * 40.0, z - num8 * 0.6));
			}
			var enumerator = vvIeoGuHriq(stairJoint, (System.Collections.Generic.IEnumerable<V3>)val2, new V3(num2, 0.0, 0.0), double_, num6 + num9, StairPartRole.ChemAnchor).GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Name = "Bu lông hóa chất";
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
	}

	private void vEXek21juQw(double double_12, double double_13)
	{
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		double railingHeightMm = aYOekaUmMAP.RailingHeightMm;
		double num = Math.Max(10.0, XsuekEy7K7o.RailingInfillBarMm);
		double num2 = ((num > 25.0) ? 2.0 : 1.4);
		string text = string.Concat(new string[6]
		{
			"SHS",
			LyGeo6YjeC6(num),
			"x",
			LyGeo6YjeC6(num),
			"x",
			LyGeo6YjeC6(num2)
		});
		double num3 = (4.0 * num * num2 - 4.0 * num2 * num2) * 1E-06 * 7850.0;
		List<V2> val = SteelStairSolidBuilder.r9xeolAS6Cv((0.0 - num) / 2.0, (0.0 - num) / 2.0, num / 2.0, num / 2.0);
		System.Collections.Generic.IEnumerator<List<StairMemberLine>> enumerator = yiqeoWL7FB3().GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				List<StairMemberLine> current = enumerator.Current;
				V3 v = new V3(current[0].Start.X, current[0].Start.Y, current[0].Start.Z);
				V3 v2 = new V3(current[current.Count - 1].End.X, current[current.Count - 1].End.Y, current[current.Count - 1].End.Z);
				if ((v2 - v).Length < 1.0)
				{
					continue;
				}
				int flightIndex = current[0].FlightIndex;
				if (DTBekSE2Nl1(v.X, v.Y, flightIndex))
				{
					continue;
				}
				V3 v3 = v;
				V3 v4 = v2;
				v += eqsek88KJGG(v.X, v.Y, flightIndex, double_12);
				v2 += eqsek88KJGG(v2.X, v2.Y, flightIndex, double_12);
				V3 v5 = new V3(0.0, 0.0, 0.0 - railingHeightMm);
				List<double> obj = new List<double>();
				obj.Add(0.0);
				List<double> val2 = obj;
				double length = (v2 - v).Length;
				double num4 = 0.0;
				var enumerator2 = current.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						StairMemberLine current2 = enumerator2.Current;
						num4 += new V3(current2.End.X - current2.Start.X, current2.End.Y - current2.Start.Y, current2.End.Z - current2.Start.Z).Length;
						val2.Add(num4 / length);
					}
				}
				finally
				{
					((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
				if (XsuekEy7K7o.RailingInfillKind != StairRailingInfillKind.Rails)
				{
					if (XsuekEy7K7o.RailingInfillKind == StairRailingInfillKind.Balusters)
					{
						_003C_003Ec__DisplayClass125_0 _003C_003Ec__DisplayClass125_ = new _003C_003Ec__DisplayClass125_0();
						double num5 = 100.0 + num / 2.0;
						lRNekfgc6lJ(v + v5 + new V3(0.0, 0.0, num5), v2 + v5 + new V3(0.0, 0.0, num5), val, text, num3, flightIndex, "Thanh dưới lan can");
						double num6 = Math.Max(num + 20.0, XsuekEy7K7o.BalusterClearGapMm + num);
						_003C_003Ec__DisplayClass125_.aKmJTErLN3i = (double_12 / 2.0 + num / 2.0 + 10.0) / length;
						for (double num7 = num6 / 2.0; num7 < length - num6 / 4.0; num7 += num6)
						{
							_003C_003Ec__DisplayClass125_1 _003C_003Ec__DisplayClass125_2 = new _003C_003Ec__DisplayClass125_1();
							_003C_003Ec__DisplayClass125_2.oLEJTkomi2L = _003C_003Ec__DisplayClass125_;
							_003C_003Ec__DisplayClass125_2.dQ6JTod7NHo = num7 / length;
							if (!Enumerable.Any<double>((System.Collections.Generic.IEnumerable<double>)val2, (Func<double, bool>)_003C_003Ec__DisplayClass125_2.aSGJT437CpD))
							{
								V3 v6 = v + (v2 - v) * _003C_003Ec__DisplayClass125_2.dQ6JTod7NHo;
								V3 v7 = new V3(v6.X, v6.Y, v6.Z - railingHeightMm + num5 + num / 2.0);
								V3 axisEnd = new V3(v6.X, v6.Y, v6.Z - double_13 / 2.0);
								if (!(axisEnd.Z - v7.Z < 50.0))
								{
									PartSolid partSolid = SolidPrimitiveBuilder.seOTDVidMBm(new PlaneFrame(v7, V3.UnitX, V3.UnitY), (System.Collections.Generic.IList<V2>)val, 0.0, axisEnd.Z - v7.Z);
									StairPart StairPart = EfTeoDBrSs3(StairPartRole.RailingInfill, PartKind.Member, text, "Song đứng lan can", new PartSolid[1] { partSolid });
									StairPart.AxisStart = v7;
									StairPart.AxisEnd = axisEnd;
									StairPart.LengthMm = axisEnd.Z - v7.Z;
									StairPart.MassKg = num3 * StairPart.LengthMm / 1000.0;
									StairPart.Signature = "Baluster|" + text + "|" + Math.Round(StairPart.LengthMm / 5.0) * 5.0;
									StairPart.FlightIndex = flightIndex;
								}
							}
						}
					}
				}
				else
				{
					int num8 = Math.Max(1, Math.Min(5, XsuekEy7K7o.RailingRailCount));
					for (int i = 1; i <= num8; i++)
					{
						double z = railingHeightMm * (double)i / ((double)num8 + 1.0);
						lRNekfgc6lJ(v + v5 + new V3(0.0, 0.0, z), v2 + v5 + new V3(0.0, 0.0, z), val, text, num3, flightIndex, "Thanh ngang lan can");
					}
				}
				if (XsuekEy7K7o.ToePlate && flightIndex < 0 && Math.Abs(v2.Z - v.Z) < 1.0)
				{
					cb4ekIWmgPg(v3 + v5, v4 + v5);
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	private void lRNekfgc6lJ(V3 v3_0, V3 v3_1, List<V2> list_0, string string_0, double double_12, int int_2, string string_1)
	{
		MemberAxisFrame MemberAxisFrame = MemberAxisFrame.Create(v3_0, v3_1, V3.UnitZ);
		PartSolid partSolid = SolidPrimitiveBuilder.seOTDVidMBm(MemberAxisFrame.BGOe4FIcZe2(), (System.Collections.Generic.IList<V2>)list_0, 0.0, MemberAxisFrame.Length);
		StairPart StairPart = EfTeoDBrSs3(StairPartRole.RailingInfill, PartKind.Member, string_0, string_1, new PartSolid[1] { partSolid });
		StairPart.AxisStart = v3_0;
		StairPart.AxisEnd = v3_1;
		StairPart.LengthMm = MemberAxisFrame.Length;
		StairPart.MassKg = double_12 * StairPart.LengthMm / 1000.0;
		StairPart.Signature = string.Concat(new string[6]
		{
			"InfillRail|",
			string_0,
			"|",
			Math.Round(StairPart.LengthMm).ToString(),
			"|",
			Math.Round(Math.Abs(v3_1.Z - v3_0.Z)).ToString()
		});
		StairPart.FlightIndex = int_2;
	}

	private void cb4ekIWmgPg(V3 v3_0, V3 v3_1)
	{
		double num = Math.Max(3.0, XsuekEy7K7o.ToePlateThicknessMm);
		double num2 = Math.Max(50.0, XsuekEy7K7o.ToePlateHeightMm);
		V3 v = new V3(v3_1.X - v3_0.X, v3_1.Y - v3_0.Y, 0.0);
		double length = v.Length;
		if (length >= 200.0)
		{
			v = v.Normalize();
			V3 v2 = new V3(0.0 - v.Y, v.X, 0.0);
			V3 v3 = (v3_0 + v3_1) * 0.5;
			if (!(V3.Dot(new V3(JveekpIFcya / 2.0, hNJekK8v2o0.TotalWidthMm / 2.0, v3.Z) - v3, v2) >= 0.0))
			{
				v2 = -v2;
			}
			double num3 = ((!OMNekyMxcGF()) ? (XsuekEy7K7o.PostBasePlateSizeMm / 2.0 + 3.0) : 0.0);
			PartSolid partSolid = SolidPrimitiveBuilder.seOTDVidMBm(new PlaneFrame(v3_0 + v2 * num3, v, V3.UnitZ), (System.Collections.Generic.IList<V2>)SteelStairSolidBuilder.r9xeolAS6Cv(num3, 0.0, length - num3, num2), 0.0 - num, 0.0);
			string text = "FB" + LyGeo6YjeC6(num2) + "x" + LyGeo6YjeC6(num);
			StairPart StairPart = EfTeoDBrSs3(StairPartRole.ToePlate, PartKind.Plate, text, "Tấm chắn chân lan can", new PartSolid[1] { partSolid });
			StairPart.LengthMm = length - 2.0 * num3;
			StairPart.WidthMm = num2;
			StairPart.ThicknessMm = num;
			StairPart.MassKg = num2 * num * StairPart.LengthMm * 1E-09 * 7850.0;
			StairPart.Signature = "Toe|" + text + "|" + Math.Round(StairPart.LengthMm);
		}
	}

	private bool OMNekyMxcGF()
	{
		return XsuekEy7K7o.RailingPostMount == StairRailingPostMount.SideMounted;
	}

	private bool DTBekSE2Nl1(double double_12, double double_13, int int_2)
	{
		if (XsuekEy7K7o.InnerRailingKind != StairInnerRailingKind.CenterPosts || int_2 < 0)
		{
			return false;
		}
		if (Math.Abs(double_13 - GEYekzWEMcO) < 1.0)
		{
			return true;
		}
		return Math.Abs(double_13 - SkDeAV2kVd9) < 1.0;
	}

	private double OWgekWwpfHs(double double_12)
	{
		double num = Math.Max(Td7ekYK9j9V.SectionWidthMm, Math.Max(PHRekFZFTIU.SectionWidthMm, z79eAi7ac6f)) / 2.0 + 30.0;
		if (aYOekaUmMAP.CreateColumns && Enumerable.Any<double>(l0IekHYkniQ()))
		{
			num = Math.Max(num, Math.Max(F7dekAb98VX.SectionHeightMm, F7dekAb98VX.SectionWidthMm) / 2.0 + 20.0);
		}
		if (aYOekaUmMAP.CreateColumns && XsuekEy7K7o.BracingKind != StairBracingKind.None)
		{
			num = Math.Max(num, F7dekAb98VX.SectionWidthMm / 2.0 + XsuekEy7K7o.BraceGussetThicknessMm + 2.0 * XsuekEy7K7o.BraceFlatThicknessMm + 15.0);
		}
		return V1seoQndsw3(num + double_12 / 2.0, 5.0);
	}

	private V3 eqsek88KJGG(double double_12, double double_13, int int_2, double double_14)
	{
		if (OMNekyMxcGF())
		{
			double num = 0.0;
			double num2 = 0.0;
			if (Math.Abs(double_13 - vBcektIGYJ4) >= 1.0)
			{
				if (!(Math.Abs(double_13 - PZqeAnwqWpP) >= 1.0))
				{
					num2 = 1.0;
				}
			}
			else
			{
				num2 = -1.0;
			}
			if (int_2 < 0)
			{
				if (Math.Abs(double_12) >= 1.0)
				{
					if (Math.Abs(double_12 - JveekpIFcya) < 1.0)
					{
						num = 1.0;
					}
				}
				else
				{
					num = -1.0;
				}
			}
			double num3 = OWgekWwpfHs(double_14);
			return new V3(num * num3, num2 * num3, 0.0);
		}
		return new V3(0.0, 0.0, 0.0);
	}

	private double fu7ek5WCL5G(StairFlightGeometry stairFlightGeometry_0, double double_12)
	{
		double num = stairFlightGeometry_0.EndX - stairFlightGeometry_0.StartX;
		double num2 = ((Math.Abs(num) >= 1E-06) ? ((stairFlightGeometry_0.TopZ - stairFlightGeometry_0.BottomZ - stairFlightGeometry_0.ActualRiserMm) / num) : 0.0);
		return stairFlightGeometry_0.BottomZ + stairFlightGeometry_0.ActualRiserMm - gtoekDQyNw6(stairFlightGeometry_0) + num2 * (double_12 - stairFlightGeometry_0.StartX);
	}

	private void SddekuUwpBl(StairMemberLine stairMemberLine_0, V3 v3_0, double double_12, double double_13, List<V2> list_0, string string_0, double double_14)
	{
		_003C_003Ec__DisplayClass133_0 _003C_003Ec__DisplayClass133_ = new _003C_003Ec__DisplayClass133_0();
		double num = Math.Max(6.0, XsuekEy7K7o.PostFinThicknessMm);
		_003C_003Ec__DisplayClass133_.UvGJTFuIaPQ = stairMemberLine_0.FlightIndex;
		StairFlightGeometry stairFlightGeometry = ((_003C_003Ec__DisplayClass133_.UvGJTFuIaPQ < 0) ? null : Enumerable.FirstOrDefault<StairFlightGeometry>((System.Collections.Generic.IEnumerable<StairFlightGeometry>)hNJekK8v2o0.Flights, (Func<StairFlightGeometry, bool>)_003C_003Ec__DisplayClass133_.EKnJTAiHVAC));
		double x = stairMemberLine_0.Start.X;
		double y = stairMemberLine_0.Start.Y;
		double z = stairMemberLine_0.End.Z;
		double num2 = 0.0;
		if (stairFlightGeometry != null)
		{
			double num3 = stairFlightGeometry.EndX - stairFlightGeometry.StartX;
			num2 = ((Math.Abs(num3) >= 1E-06) ? ((stairFlightGeometry.TopZ - stairFlightGeometry.BottomZ - stairFlightGeometry.ActualRiserMm) / num3) : 0.0);
		}
		double num4 = 0.0;
		double[] array = new double[5] { 0.0, 90.0, -90.0, 180.0, -180.0 };
		double[] array2 = array;
		foreach (double num5 in array2)
		{
			num4 = num5;
			double num6 = ((stairFlightGeometry == null) ? Otcek1qKHFl(stairMemberLine_0) : fu7ek5WCL5G(stairFlightGeometry, x + num5));
			if (!iLmek7g7JLr(x + num5, y, v3_0, num6 - 160.0, num6 - 20.0))
			{
				break;
			}
		}
		x += num4;
		z += num2 * num4;
		double num7 = ((stairFlightGeometry == null) ? Otcek1qKHFl(stairMemberLine_0) : fu7ek5WCL5G(stairFlightGeometry, x));
		double num8 = num7 - 160.0;
		double num9 = num7 - 20.0;
		V3 v = new V3(x + v3_0.X, y + v3_0.Y, 0.0);
		V3 v2 = new V3(v.X, v.Y, num8);
		V3 v3 = new V3(v.X, v.Y, z - double_13 / 2.0);
		MemberAxisFrame MemberAxisFrame = MemberAxisFrame.Create(v2, v3, V3.UnitX);
		PartSolid partSolid = SolidPrimitiveBuilder.seOTDVidMBm(MemberAxisFrame.BGOe4FIcZe2(), (System.Collections.Generic.IList<V2>)list_0, 0.0, MemberAxisFrame.Length);
		StairPart StairPart = EfTeoDBrSs3(StairPartRole.RailingPost, PartKind.Member, string_0, "Trụ lan can hàn hông", new PartSolid[1] { partSolid });
		StairPart.AxisStart = v2;
		StairPart.AxisEnd = v3;
		StairPart.LengthMm = MemberAxisFrame.Length;
		StairPart.MassKg = double_14 * StairPart.LengthMm / 1000.0;
		StairPart.Signature = "SidePost|" + string_0 + "|" + Math.Round(StairPart.LengthMm / 5.0) * 5.0;
		StairPart.FlightIndex = _003C_003Ec__DisplayClass133_.UvGJTFuIaPQ;
		List<StairPart> val = new List<StairPart>();
		double num10 = double_12 / 2.0;
		bool flag;
		if (!(flag = !(Math.Abs(v3_0.X) <= 1E-06) && Math.Abs(v3_0.Y) > 1E-06) || !aYOekaUmMAP.CreateColumns)
		{
			if (Math.Abs(v3_0.Y) <= 1E-06)
			{
				if (!(Math.Abs(v3_0.X) <= 1E-06))
				{
					double num11 = Math.Sign(v3_0.X);
					double num12 = x + num11 * (PHRekFZFTIU.SectionWidthMm / 2.0 - 2.0);
					double num13 = v.X - num11 * num10;
					val.Add(f8ieovsYgxV(StairPartRole.EndPlate, "Bản mã chân trụ", SteelStairSolidBuilder.Box(Math.Min(num12, num13), y - num / 2.0, num8, Math.Max(num12, num13), y + num / 2.0, num9), num, num9 - num8, Math.Abs(num13 - num12)));
				}
			}
			else
			{
				double num14 = Math.Sign(v3_0.Y);
				double num15 = ((_003C_003Ec__DisplayClass133_.UvGJTFuIaPQ < 0) ? (Math.Max(PHRekFZFTIU.SectionWidthMm, Td7ekYK9j9V.SectionWidthMm) / 2.0) : (Td7ekYK9j9V.SectionWidthMm / 2.0));
				double num16 = y + num14 * (num15 - 2.0);
				double num17 = v.Y - num14 * num10;
				val.Add(f8ieovsYgxV(StairPartRole.EndPlate, "Bản mã chân trụ", SteelStairSolidBuilder.Box(x - num / 2.0, Math.Min(num16, num17), num8, x + num / 2.0, Math.Max(num16, num17), num9), num, num9 - num8, Math.Abs(num17 - num16)));
			}
		}
		else
		{
			double num18 = Math.Sign(v3_0.X);
			double num19 = Math.Sign(v3_0.Y);
			double num20 = x + num18 * (F7dekAb98VX.SectionHeightMm / 2.0 - 20.0);
			double num21 = y + num19 * (F7dekAb98VX.SectionWidthMm / 2.0 - 20.0);
			array2 = new double[2]
			{
				num9 - num,
				num8
			};
			foreach (double num22 in array2)
			{
				val.Add(f8ieovsYgxV(StairPartRole.EndPlate, "Bản mã chân trụ góc", SteelStairSolidBuilder.Box(Math.Min(num20, v.X + num18 * num10), Math.Min(num21, v.Y + num19 * num10), num22, Math.Max(num20, v.X + num18 * num10), Math.Max(num21, v.Y + num19 * num10), num22 + num), num, Math.Abs(v.Y + num19 * num10 - num21), Math.Abs(v.X + num18 * num10 - num20)));
			}
		}
		List<StairPart> obj = new List<StairPart>();
		obj.Add(StairPart);
		List<StairPart> val2 = obj;
		val2.AddRange((System.Collections.Generic.IEnumerable<StairPart>)val);
		StairJoint stairJoint = HwAeoh3pmRj(StairJointType.PostBase, (!flag) ? ("Trụ lan can hàn hông " + ((_003C_003Ec__DisplayClass133_.UvGJTFuIaPQ < 0) ? "dầm" : "xương") + " (bản mã đứng)") : "Trụ lan can góc chiếu nghỉ - 2 bản mã ngang hàn cột", new V3(x, y, (num8 + num9) / 2.0), (Math.Abs(v3_0.Y) <= 1E-06) ? V3.UnitY : V3.UnitX, 260.0, string.Concat(new string[5]
		{
			string_0,
			"|",
			(val.Count <= 0) ? "-" : val[0].Spec,
			"|",
			flag ? "C" : ((_003C_003Ec__DisplayClass133_.UvGJTFuIaPQ < 0) ? "L" : "F")
		}), val2.ToArray());
		stairJoint.FlightIndex = _003C_003Ec__DisplayClass133_.UvGJTFuIaPQ;
		stairJoint.Note = string.Concat(new string[5]
		{
			"BẢN MÃ PL",
			LyGeo6YjeC6(num),
			" HÀN MÉP CÁNH ",
			(_003C_003Ec__DisplayClass133_.UvGJTFuIaPQ < 0) ? "DẦM" : "XƯƠNG",
			" VÀ HÔNG TRỤ h=6 BAO QUANH"
		});
	}

	private double Otcek1qKHFl(StairMemberLine stairMemberLine_0)
	{
		return stairMemberLine_0.Start.Z - NlMekd87UAo;
	}

	private bool iLmek7g7JLr(double double_12, double double_13, V3 v3_0, double double_14, double double_15)
	{
		if (Math.Abs(v3_0.Y) >= 1E-06)
		{
			double braceFlatWidthMm = XsuekEy7K7o.BraceFlatWidthMm;
			System.Collections.Generic.IEnumerator<StairPart> enumerator = Enumerable.Where<StairPart>((System.Collections.Generic.IEnumerable<StairPart>)YqBek4OYW1v.Parts, _003C_003Ec._003C_003E9__135_0 ?? (_003C_003Ec._003C_003E9__135_0 = _003C_003Ec._003C_003E9._003CFinHitsBrace_003Eb__135_0)).GetEnumerator();
			try
			{
				while (((System.Collections.IEnumerator)enumerator).MoveNext())
				{
					StairPart current = enumerator.Current;
					if (Math.Sign(current.AxisStart.Y - double_13) != Math.Sign(v3_0.Y))
					{
						continue;
					}
					double x = current.AxisStart.X;
					double z = current.AxisStart.Z;
					double x2 = current.AxisEnd.X;
					double z2 = current.AxisEnd.Z;
					if (!(double_12 < Math.Min(x, x2) - braceFlatWidthMm) && !(double_12 > Math.Max(x, x2) + braceFlatWidthMm))
					{
						double num = ((Math.Abs(x2 - x) >= 1E-06) ? ((double_12 - x) / (x2 - x)) : 0.0);
						double num2 = z + (z2 - z) * num;
						double num3 = Math.Abs(z2 - z) / Math.Max(1.0, Math.Abs(x2 - x));
						double num4 = braceFlatWidthMm / 2.0 * Math.Sqrt(1.0 + num3 * num3) + 10.0 * num3 + 10.0;
						if (num2 + num4 > double_14 && !(num2 - num4 >= double_15))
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
		return false;
	}

	private void BopekOkxLDf(double double_12, double double_13, List<V2> list_0, List<V2> list_1, string string_0, string string_1, double double_14, double double_15)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		double sectionWidthMm = Td7ekYK9j9V.SectionWidthMm;
		double num = Math.Max(6.0, XsuekEy7K7o.PostFinThicknessMm);
		double num2 = (GEYekzWEMcO + SkDeAV2kVd9) / 2.0;
		double num3 = SkDeAV2kVd9 - sectionWidthMm / 2.0 - (GEYekzWEMcO + sectionWidthMm / 2.0);
		if (num3 >= double_12 + 10.0)
		{
			double railingHeightMm = aYOekaUmMAP.RailingHeightMm;
			System.Collections.Generic.IEnumerator<IGrouping<int, StairFlightGeometry>> enumerator = Enumerable.GroupBy<StairFlightGeometry, int>((System.Collections.Generic.IEnumerable<StairFlightGeometry>)hNJekK8v2o0.Flights, _003C_003Ec._003C_003E9__136_0 ?? (_003C_003Ec._003C_003E9__136_0 = _003C_003Ec._003C_003E9._003CBuildCenterRailing_003Eb__136_0)).GetEnumerator();
			try
			{
				while (((System.Collections.IEnumerator)enumerator).MoveNext())
				{
					List<StairFlightGeometry> val = Enumerable.ToList<StairFlightGeometry>((System.Collections.Generic.IEnumerable<StairFlightGeometry>)enumerator.Current);
					double num4 = Enumerable.Max<StairFlightGeometry>((System.Collections.Generic.IEnumerable<StairFlightGeometry>)val, _003C_003Ec._003C_003E9__136_1 ?? (_003C_003Ec._003C_003E9__136_1 = _003C_003Ec._003C_003E9._003CBuildCenterRailing_003Eb__136_1)) + 150.0;
					double num5 = Enumerable.Min<StairFlightGeometry>((System.Collections.Generic.IEnumerable<StairFlightGeometry>)val, _003C_003Ec._003C_003E9__136_2 ?? (_003C_003Ec._003C_003E9__136_2 = _003C_003Ec._003C_003E9._003CBuildCenterRailing_003Eb__136_2)) - 150.0;
					if (!(num5 - num4 >= 200.0))
					{
						continue;
					}
					int num6 = Math.Max(2, (int)Math.Ceiling((num5 - num4) / Math.Max(600.0, aYOekaUmMAP.RailingPostSpacingMm)) + 1);
					var enumerator2 = val.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							StairFlightGeometry current = enumerator2.Current;
							bool flag = current.LaneMinY < GEYekzWEMcO;
							double y = num2 + ((!flag) ? 1.0 : (-1.0)) * (double_12 / 2.0 + double_13 / 2.0);
							double z = current.BottomZ + current.ActualRiserMm + railingHeightMm;
							double z2 = current.TopZ + railingHeightMm;
							V3 v = new V3(current.StartX, y, z);
							V3 v2 = new V3(current.EndX, y, z2);
							MemberAxisFrame MemberAxisFrame = MemberAxisFrame.Create(v, v2, V3.UnitZ);
							PartSolid partSolid = SolidPrimitiveBuilder.seOTDVidMBm(MemberAxisFrame.BGOe4FIcZe2(), (System.Collections.Generic.IList<V2>)list_1, 0.0, MemberAxisFrame.Length);
							StairPart StairPart = EfTeoDBrSs3(StairPartRole.Handrail, PartKind.Member, string_1, "Tay vịn giữa khe", new PartSolid[1] { partSolid });
							StairPart.AxisStart = v;
							StairPart.AxisEnd = v2;
							StairPart.LengthMm = MemberAxisFrame.Length;
							StairPart.MassKg = double_15 * StairPart.LengthMm / 1000.0;
							StairPart.Signature = "RailC|" + string_1 + "|" + Math.Round(StairPart.LengthMm);
							StairPart.FlightIndex = current.FlightIndex;
						}
					}
					finally
					{
						((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
					}
					for (int i = 0; i < num6; i++)
					{
						double num7 = num4 + (num5 - num4) * (double)i / (double)(num6 - 1);
						List<double> val2 = new List<double>();
						List<ValueTuple<StairFlightGeometry, double>> val3 = new List<ValueTuple<StairFlightGeometry, double>>();
						enumerator2 = val.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								StairFlightGeometry current2 = enumerator2.Current;
								double num8 = current2.EndX - current2.StartX;
								double num9 = ((Math.Abs(num8) >= 1E-06) ? ((current2.TopZ - current2.BottomZ - current2.ActualRiserMm) / num8) : 0.0);
								val2.Add(current2.BottomZ + current2.ActualRiserMm + num9 * (num7 - current2.StartX) + railingHeightMm);
								val3.Add(new ValueTuple<StairFlightGeometry, double>(current2, fu7ek5WCL5G(current2, num7)));
							}
						}
						finally
						{
							((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
						}
						double z3 = Enumerable.Min<ValueTuple<StairFlightGeometry, double>>((System.Collections.Generic.IEnumerable<ValueTuple<StairFlightGeometry, double>>)val3, _003C_003Ec._003C_003E9__136_3 ?? (_003C_003Ec._003C_003E9__136_3 = _003C_003Ec._003C_003E9._003CBuildCenterRailing_003Eb__136_3)) - 160.0;
						double z4 = Enumerable.Max((System.Collections.Generic.IEnumerable<double>)val2) + double_13 / 2.0;
						V3 v3 = new V3(num7, num2, z3);
						V3 v4 = new V3(num7, num2, z4);
						MemberAxisFrame memberAxisFrame2 = MemberAxisFrame.Create(v3, v4, V3.UnitX);
						PartSolid partSolid2 = SolidPrimitiveBuilder.seOTDVidMBm(memberAxisFrame2.BGOe4FIcZe2(), (System.Collections.Generic.IList<V2>)list_0, 0.0, memberAxisFrame2.Length);
						StairPart stairPart2 = EfTeoDBrSs3(StairPartRole.RailingPost, PartKind.Member, string_0, "Trụ lan can giữa khe", new PartSolid[1] { partSolid2 });
						stairPart2.AxisStart = v3;
						stairPart2.AxisEnd = v4;
						stairPart2.LengthMm = memberAxisFrame2.Length;
						stairPart2.MassKg = double_14 * stairPart2.LengthMm / 1000.0;
						stairPart2.Signature = "CenterPost|" + string_0 + "|" + Math.Round(stairPart2.LengthMm / 5.0) * 5.0;
						stairPart2.FlightIndex = val[0].FlightIndex;
						List<StairPart> obj = new List<StairPart>();
						obj.Add(stairPart2);
						List<StairPart> val4 = obj;
						var enumerator3 = val3.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								ValueTuple<StairFlightGeometry, double> current3 = enumerator3.Current;
								bool flag2;
								double num10 = ((!(flag2 = current3.Item1.LaneMinY < GEYekzWEMcO)) ? (SkDeAV2kVd9 - sectionWidthMm / 2.0 + 2.0) : (GEYekzWEMcO + sectionWidthMm / 2.0 - 2.0));
								double num11 = num2 + ((!flag2) ? 1.0 : (-1.0)) * double_12 / 2.0;
								val4.Add(f8ieovsYgxV(StairPartRole.EndPlate, "Bản mã trụ giữa", SteelStairSolidBuilder.Box(num7 - num / 2.0, Math.Min(num10, num11), current3.Item2 - 160.0, num7 + num / 2.0, Math.Max(num10, num11), current3.Item2 - 20.0), num, 140.0, Math.Abs(num11 - num10)));
							}
						}
						finally
						{
							((System.IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
						}
						HwAeoh3pmRj(StairJointType.PostBase, "Trụ lan can giữa khe 2 vế - bản mã hàn hông 2 xương", new V3(num7, num2, Enumerable.Min<ValueTuple<StairFlightGeometry, double>>((System.Collections.Generic.IEnumerable<ValueTuple<StairFlightGeometry, double>>)val3, _003C_003Ec._003C_003E9__136_4 ?? (_003C_003Ec._003C_003E9__136_4 = _003C_003Ec._003C_003E9._003CBuildCenterRailing_003Eb__136_4)) - 90.0), V3.UnitX, 320.0, string_0 + "|" + LyGeo6YjeC6(num) + "|Center", val4.ToArray()).Note = "TRỤ GIỮA KHE: BẢN MÃ PL" + LyGeo6YjeC6(num) + " HÀN MÉP CÁNH 2 XƯƠNG - TAY VỊN MỖI VẾ HÀN HÔNG TRỤ";
					}
				}
				return;
			}
			finally
			{
				((System.IDisposable)enumerator)?.Dispose();
			}
		}
		YqBek4OYW1v.Warnings.Add("Khe giữa 2 vế (" + LyGeo6YjeC6(num3) + " mm giữa mép xương) quá hẹp để đặt trụ lan can giữa - giữ lan can từng vế.");
	}

	[CompilerGenerated]
	private static double hl7ekqmGjHM(double double_12, ref _003C_003Ec__DisplayClass110_0 _003C_003Ec__DisplayClass110_0_0)
	{
		return _003C_003Ec__DisplayClass110_0_0.YqJJT8mhhOU.BottomZ + _003C_003Ec__DisplayClass110_0_0.YqJJT8mhhOU.ActualRiserMm - _003C_003Ec__DisplayClass110_0_0.Y8OJT5clI2T + _003C_003Ec__DisplayClass110_0_0.k * (double_12 - _003C_003Ec__DisplayClass110_0_0.YqJJT8mhhOU.StartX);
	}

	[CompilerGenerated]
	private static void MOVekgPAfmZ(int int_2, int int_3, object object_1, bool bool_4, ref _003C_003Ec__DisplayClass118_0 _003C_003Ec__DisplayClass118_0_0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>> val = default(List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>);
		if (!_003C_003Ec__DisplayClass118_0_0.dFeJTga8rZr.TryGetValue(new ValueTuple<int, int>(int_2, int_3), out val))
		{
			val = (_003C_003Ec__DisplayClass118_0_0.dFeJTga8rZr[new ValueTuple<int, int>(int_2, int_3)] = new List<ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>>());
		}
		val.Add(new ValueTuple<w7ZijdJTUnIQfww9wZAH, bool>((w7ZijdJTUnIQfww9wZAH)object_1, bool_4));
	}

	internal static bool ByiKwiQPrrv3iFPCY60R()
	{
		return FBdsCBQP6OUITudHYh5Z == null;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public static class EdgeRebarLayoutGenerator
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<RectangularRegion, System.Collections.Generic.IEnumerable<ValueTuple<double, double>>> _003C_003E9__4_0;

		public static Func<ValueTuple<double, double>, string> _003C_003E9__4_1;

		public static Func<RectangularRegion, bool> _003C_003E9__6_0;

		public static Func<RectangularRegion, List<ValueTuple<double, double>>> _003C_003E9__6_1;

		public static Func<List<ValueTuple<double, double>>, System.Collections.Generic.IEnumerable<SectionEdge>> _003C_003E9__6_2;

		public static Func<SectionEdge, double> _003C_003E9__6_4;

		public static Func<SectionEdge, double> _003C_003E9__6_5;

		public static Func<SectionEdge, double> _003C_003E9__6_6;

		public static Func<SectionEdge, double> _003C_003E9__6_7;

		public static Func<PlacedSectionBar, bool> _003C_003E9__9_0;

		public static Func<PlacedSectionBar, int> _003C_003E9__9_6;

		public static Func<PlacedSectionBar, double> _003C_003E9__9_7;

		public static Func<RectangularRegion, List<ValueTuple<double, double>>> _003C_003E9__11_0;

		public static Func<SectionEdge, double> _003C_003E9__12_0;

		public static Func<SectionEdge, double> _003C_003E9__12_1;

		public static Func<SectionEdge, double> _003C_003E9__12_2;

		public static Func<SectionEdge, double> _003C_003E9__12_3;

		internal static _003C_003Ec l68qfsI0ju12L4Vu0Igt;

		static _003C_003Ec()
		{
			_003C_003E9 = new _003C_003Ec();
		}

		internal System.Collections.Generic.IEnumerable<ValueTuple<double, double>> _003CKey_003Eb__4_0(RectangularRegion r)
		{
			return (System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)r.Polygon();
		}

		internal string _003CKey_003Eb__4_1(ValueTuple<double, double> p)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return CanvasRebarLayout.F(p.Item1) + "," + CanvasRebarLayout.F(p.Item2);
		}

		internal bool _003CBoundary_003Eb__6_0(RectangularRegion r)
		{
			if (r.IsHole || !yDDNivNKnBN(r.L))
			{
				return true;
			}
			return !yDDNivNKnBN(r.B);
		}

		internal List<ValueTuple<double, double>> _003CBoundary_003Eb__6_1(RectangularRegion r)
		{
			return r.Polygon();
		}

		internal System.Collections.Generic.IEnumerable<SectionEdge> _003CBoundary_003Eb__6_2(List<ValueTuple<double, double>> p)
		{
			_003C_003Ec__DisplayClass6_1 _003C_003Ec__DisplayClass6_ = new _003C_003Ec__DisplayClass6_1
			{
				p = p
			};
			return Enumerable.Select<ValueTuple<double, double>, SectionEdge>((System.Collections.Generic.IEnumerable<ValueTuple<double, double>>)_003C_003Ec__DisplayClass6_.p, (Func<ValueTuple<double, double>, int, SectionEdge>)_003C_003Ec__DisplayClass6_.eeqBE5WGd5V);
		}

		internal double _003CBoundary_003Eb__6_4(SectionEdge e)
		{
			return e.A.X;
		}

		internal double _003CBoundary_003Eb__6_5(SectionEdge e)
		{
			return e.A.Y;
		}

		internal double _003CBoundary_003Eb__6_6(SectionEdge e)
		{
			return e.B.X;
		}

		internal double _003CBoundary_003Eb__6_7(SectionEdge e)
		{
			return e.B.Y;
		}

		internal bool _003CGenerate_003Eb__9_0(PlacedSectionBar p)
		{
			return p.Group >= 0;
		}

		internal int _003CGenerate_003Eb__9_6(PlacedSectionBar p)
		{
			return p.Group;
		}

		internal double _003CGenerate_003Eb__9_7(PlacedSectionBar p)
		{
			return p.Bar.Dia;
		}

		internal List<ValueTuple<double, double>> _003CValidate_003Eb__11_0(RectangularRegion r)
		{
			return r.Polygon();
		}

		internal double _003CMirror_003Eb__12_0(SectionEdge e)
		{
			return e.A.X;
		}

		internal double _003CMirror_003Eb__12_1(SectionEdge e)
		{
			return e.A.X;
		}

		internal double _003CMirror_003Eb__12_2(SectionEdge e)
		{
			return e.A.Y;
		}

		internal double _003CMirror_003Eb__12_3(SectionEdge e)
		{
			return e.A.Y;
		}

		internal static bool GQoNfNI0N4SuPiF3JTIN()
		{
			return l68qfsI0ju12L4Vu0Igt == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public Vec2 p;

		internal static _003C_003Ec__DisplayClass11_0 A8EQwAI0TtOQdg4UDTMt;

		internal bool oG0BEXJBXNS(List<ValueTuple<double, double>> poly)
		{
			return PointInPolygonHelper.VmnNU708KaI(p.X, p.Y, poly);
		}

		internal double PPVBE0BblbK(SectionEdge e)
		{
			return Distance(p, e);
		}

		internal static bool tH9jhfI03iMlUDECnT1w()
		{
			return A8EQwAI0TtOQdg4UDTMt == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public bool cgvBEfWHis9;

		public double o3TBEIqUvb5;

		internal static _003C_003Ec__DisplayClass12_0 R9q37LI0P8dObtHCtIcW;

		internal Vec2 rQ9BE2Ut2Jd(Vec2 p)
		{
			if (!cgvBEfWHis9)
			{
				return new Vec2(p.X, o3TBEIqUvb5 - p.Y);
			}
			return new Vec2(o3TBEIqUvb5 - p.X, p.Y);
		}

		internal static bool OVaq6RI0R5qPdM87sKpS()
		{
			return R9q37LI0P8dObtHCtIcW == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_1
	{
		public SectionEdge bVZBEScuBI0;

		public _003C_003Ec__DisplayClass12_0 mI3BEWWqSJq;

		private static _003C_003Ec__DisplayClass12_1 LZKYLtI0DGTkVEDpbhRX;

		internal bool Uf7BEylhEx7(SectionEdge x)
		{
			if (!Near(x.A, mI3BEWWqSJq.rQ9BE2Ut2Jd(bVZBEScuBI0.B)))
			{
				return false;
			}
			return Near(x.B, mI3BEWWqSJq.rQ9BE2Ut2Jd(bVZBEScuBI0.A));
		}

		internal static bool XtHurrI0bByAGWi9WWyT()
		{
			return LZKYLtI0DGTkVEDpbhRX == null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003C_003Ec__DisplayClass6_0
	{
		public List<List<ValueTuple<double, double>>> NAeBE8m5XKU;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_1
	{
		public List<ValueTuple<double, double>> p;

		private static _003C_003Ec__DisplayClass6_1 GqAXV3I0w06OPRvnDZaa;

		internal SectionEdge eeqBE5WGd5V(ValueTuple<double, double> a, int i)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			return new SectionEdge
			{
				A = new Vec2(a.Item1, a.Item2),
				B = new Vec2(p[(i + 1) % p.Count].Item1, p[(i + 1) % p.Count].Item2)
			};
		}

		internal static bool SJpJw0I0Q6jXnVKGKP0D()
		{
			return GqAXV3I0w06OPRvnDZaa == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_2
	{
		public Vec2 p;

		internal static _003C_003Ec__DisplayClass6_2 skQGuUI0rmbRx8CUFabn;

		internal bool dxCBEugG71D(List<ValueTuple<double, double>> poly)
		{
			return PointInPolygonHelper.VmnNU708KaI(p.X, p.Y, poly);
		}

		internal static bool UqyhfCI0XwSIbABlZvkm()
		{
			return skQGuUI0rmbRx8CUFabn == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_3
	{
		public SectionEdge pFCBE7cxMp3;

		private static _003C_003Ec__DisplayClass6_3 qU52CLI02ZjWVHy5KGCe;

		internal bool oOZBE1kpcNq(SectionEdge x)
		{
			if (Near(x.A, pFCBE7cxMp3.A))
			{
				return Near(x.B, pFCBE7cxMp3.B);
			}
			return false;
		}

		internal static bool LHw6BVI0fg7O53eMMy9k()
		{
			return qU52CLI02ZjWVHy5KGCe == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public CanvasRebarLayout nZgBEgMBpDV;

		public List<PlacedSectionBar> bGjBEapVRhb;

		public double zXtBEKC41rR;

		public List<SectionEdge> hAMBEEO1aJQ;

		public List<PlacedSectionBar> all;

		internal static _003C_003Ec__DisplayClass9_0 mmknJvI0yZCIyo7guJpF;

		internal bool T7TBEOSdbFa(PlacedSectionBar p)
		{
			_003C_003Ec__DisplayClass9_3 _003C_003Ec__DisplayClass9_ = new _003C_003Ec__DisplayClass9_3
			{
				u7ABEtxNwMT = this,
				p = p
			};
			if (_003C_003Ec__DisplayClass9_.p.Group >= 0)
			{
				return false;
			}
			return Enumerable.Any<PlacedSectionBar>((System.Collections.Generic.IEnumerable<PlacedSectionBar>)bGjBEapVRhb, (Func<PlacedSectionBar, bool>)_003C_003Ec__DisplayClass9_.g2FBEpa9XHd);
		}

		internal void hstBEqaoZb5(EdgeRange range, double dia, double spacing, int group)
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass9_5 _003C_003Ec__DisplayClass9_ = new _003C_003Ec__DisplayClass9_5
			{
				UnFB4slPUU0 = hAMBEEO1aJQ[range.Edge]
			};
			double num = nZgBEgMBpDV.Cover + dia / 2.0;
			SectionEdge sectionEdge = Enumerable.FirstOrDefault<SectionEdge>((System.Collections.Generic.IEnumerable<SectionEdge>)hAMBEEO1aJQ, (Func<SectionEdge, bool>)_003C_003Ec__DisplayClass9_.OE8B4VMU5Jv);
			SectionEdge sectionEdge2 = Enumerable.FirstOrDefault<SectionEdge>((System.Collections.Generic.IEnumerable<SectionEdge>)hAMBEEO1aJQ, (Func<SectionEdge, bool>)_003C_003Ec__DisplayClass9_.iSPB4nL0weY);
			if (sectionEdge == null || sectionEdge2 == null)
			{
				throw new InvalidOperationException("Đường bao tiết diện chưa khép kín.");
			}
			Vec2 Vec2 = LG5NiBSnkh6(_003C_003Ec__DisplayClass9_.UnFB4slPUU0, sectionEdge, _003C_003Ec__DisplayClass9_.UnFB4slPUU0.A, num);
			Vec2 vec22 = LG5NiBSnkh6(_003C_003Ec__DisplayClass9_.UnFB4slPUU0, sectionEdge2, _003C_003Ec__DisplayClass9_.UnFB4slPUU0.B, num);
			double num2 = Math.Max(Dot(Vec2 - _003C_003Ec__DisplayClass9_.UnFB4slPUU0.A, _003C_003Ec__DisplayClass9_.UnFB4slPUU0.Unit), range.Start);
			double num3 = Math.Min(Dot(vec22 - _003C_003Ec__DisplayClass9_.UnFB4slPUU0.A, _003C_003Ec__DisplayClass9_.UnFB4slPUU0.Unit), range.End);
			if (num3 < num2 - 0.0001)
			{
				throw new InvalidOperationException("Cạnh hoặc vùng quá ngắn so với lớp bảo vệ và đường kính.");
			}
			double num4 = Math.Ceiling((num3 - num2) / spacing);
			if (double.IsNaN(num4) || double.IsInfinity(num4) || !(num4 <= 2000.0) || all.Count > 10000)
			{
				throw new InvalidOperationException("Số thanh quá lớn; kiểm tra khoảng cách nhập.");
			}
			int num5 = Math.Max(1, (int)num4);
			for (int i = 0; i <= num5; i++)
			{
				Vec2 vec23 = _003C_003Ec__DisplayClass9_.UnFB4slPUU0.A + _003C_003Ec__DisplayClass9_.UnFB4slPUU0.Unit * (num2 + (num3 - num2) * (double)i / (double)num5) + _003C_003Ec__DisplayClass9_.UnFB4slPUU0.Normal * num;
				all.Add(new PlacedSectionBar
				{
					Bar = new SectionBar(vec23.X, vec23.Y, dia),
					Group = group
				});
			}
		}

		internal static bool pMRbTZI0S8glANUcKDqN()
		{
			return mmknJvI0yZCIyo7guJpF == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_1
	{
		public EdgeRange ET2BEo8LbTs;

		public _003C_003Ec__DisplayClass9_0 gxeBEk95kRJ;

		public Func<EdgeRange, bool> D8MBEAxeqsC;

		internal static _003C_003Ec__DisplayClass9_1 lN7AtXI08kR6cjyygmvc;

		internal bool p2VBE4LPKfh(EdgeRange r)
		{
			if (r.Edge != ET2BEo8LbTs.Edge)
			{
				return false;
			}
			return Math.Min(r.End, ET2BEo8LbTs.End) - Math.Max(r.Start, ET2BEo8LbTs.Start) > 0.0001;
		}

		internal static bool hs1FiDI05vGVxvwW3NRl()
		{
			return lN7AtXI08kR6cjyygmvc == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_2
	{
		public SectionEdge I6QBEYrLgIJ;

		public _003C_003Ec__DisplayClass9_1 QyFBEdHjqbH;

		internal static _003C_003Ec__DisplayClass9_2 mDkwSlI01P18dRxMQIcr;

		internal bool QFABEFuoqb3(PlacedSectionBar p)
		{
			if (p.Group != -1)
			{
				return false;
			}
			return SahNiGeCIYx(p.Bar, I6QBEYrLgIJ, QyFBEdHjqbH.ET2BEo8LbTs, QyFBEdHjqbH.gxeBEk95kRJ.nZgBEgMBpDV.Cover);
		}

		internal static bool gT2bYfI075ocT6dMvQ4L()
		{
			return mDkwSlI01P18dRxMQIcr == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_3
	{
		public PlacedSectionBar p;

		public _003C_003Ec__DisplayClass9_0 u7ABEtxNwMT;

		private static _003C_003Ec__DisplayClass9_3 qkNPDdI0qjs4YZnMQ0VV;

		internal bool g2FBEpa9XHd(PlacedSectionBar q)
		{
			return (new Vec2(p.Bar.X, p.Bar.Y) - new Vec2(q.Bar.X, q.Bar.Y)).Length < (p.Bar.Dia + q.Bar.Dia) / 2.0 + u7ABEtxNwMT.zXtBEKC41rR - 0.0001;
		}

		internal static bool cnOBulI0gqaRK2IMKODP()
		{
			return qkNPDdI0qjs4YZnMQ0VV == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_4
	{
		public PlacedSectionBar p;

		internal static _003C_003Ec__DisplayClass9_4 QYApRXI0KbbR1L30fC2L;

		internal bool IicBEzcKtdJ(PlacedSectionBar q)
		{
			return Near(new Vec2(p.Bar.X, p.Bar.Y), new Vec2(q.Bar.X, q.Bar.Y));
		}

		internal static bool IGnjfUI0EoGkINr7b6ap()
		{
			return QYApRXI0KbbR1L30fC2L == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_5
	{
		public SectionEdge UnFB4slPUU0;

		internal static _003C_003Ec__DisplayClass9_5 GYWWn9I0oDgWbamaKN0H;

		internal bool OE8B4VMU5Jv(SectionEdge e)
		{
			return Near(e.B, UnFB4slPUU0.A);
		}

		internal bool iSPB4nL0weY(SectionEdge e)
		{
			return Near(e.A, UnFB4slPUU0.B);
		}

		internal static bool jsSsM5I0kbvKRQIGIDih()
		{
			return GYWWn9I0oDgWbamaKN0H == null;
		}
	}

	private static object HZMLQu6qgy5iOSwsHLDY;

	public static double Dot(Vec2 a, Vec2 b)
	{
		return a.X * b.X + a.Y * b.Y;
	}

	private static double Cross(Vec2 a, Vec2 b)
	{
		return a.X * b.Y - a.Y * b.X;
	}

	public static bool Near(Vec2 a, Vec2 b)
	{
		return (a - b).Length < 0.0001;
	}

	public static string Key(List<RectangularRegion> regions)
	{
		return string.Join(";", Enumerable.Select<ValueTuple<double, double>, string>(Enumerable.SelectMany<RectangularRegion, ValueTuple<double, double>>((System.Collections.Generic.IEnumerable<RectangularRegion>)regions, _003C_003Ec._003C_003E9__4_0 ?? (_003C_003Ec._003C_003E9__4_0 = _003C_003Ec._003C_003E9._003CKey_003Eb__4_0)), _003C_003Ec._003C_003E9__4_1 ?? (_003C_003Ec._003C_003E9__4_1 = _003C_003Ec._003C_003E9._003CKey_003Eb__4_1)));
	}

	public static double Distance(Vec2 p, SectionEdge edge)
	{
		double num = Math.Max(0.0, Math.Min(edge.Length, Dot(p - edge.A, edge.Unit)));
		return (p - (edge.A + edge.Unit * num)).Length;
	}

	public static List<SectionEdge> eFPNibZH82w(List<RectangularRegion> list_0)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		if (list_0.Count == 0 || Enumerable.Any<RectangularRegion>((System.Collections.Generic.IEnumerable<RectangularRegion>)list_0, _003C_003Ec._003C_003E9__6_0 ?? (_003C_003Ec._003C_003E9__6_0 = _003C_003Ec._003C_003E9._003CBoundary_003Eb__6_0)))
		{
			throw new InvalidOperationException("Tiết diện không hợp lệ cho bố trí canvas.");
		}
		_003C_003Ec__DisplayClass6_0 _003C_003Ec__DisplayClass6_0_ = default(_003C_003Ec__DisplayClass6_0);
		_003C_003Ec__DisplayClass6_0_.NAeBE8m5XKU = Enumerable.ToList<List<ValueTuple<double, double>>>(Enumerable.Select<RectangularRegion, List<ValueTuple<double, double>>>((System.Collections.Generic.IEnumerable<RectangularRegion>)list_0, _003C_003Ec._003C_003E9__6_1 ?? (_003C_003Ec._003C_003E9__6_1 = _003C_003Ec._003C_003E9._003CBoundary_003Eb__6_1)));
		List<SectionEdge> val = Enumerable.ToList<SectionEdge>(Enumerable.SelectMany<List<ValueTuple<double, double>>, SectionEdge>((System.Collections.Generic.IEnumerable<List<ValueTuple<double, double>>>)_003C_003Ec__DisplayClass6_0_.NAeBE8m5XKU, _003C_003Ec._003C_003E9__6_2 ?? (_003C_003Ec._003C_003E9__6_2 = _003C_003Ec._003C_003E9._003CBoundary_003Eb__6_2)));
		List<SectionEdge> val2 = new List<SectionEdge>();
		var enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SectionEdge current = enumerator.Current;
				List<double> obj = new List<double>();
				obj.Add(0.0);
				obj.Add(current.Length);
				List<double> val3 = obj;
				var enumerator2 = val.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						SectionEdge current2 = enumerator2.Current;
						Vec2[] array = new Vec2[2] { current2.A, current2.B };
						foreach (Vec2 Vec2 in array)
						{
							if (!(Distance(Vec2, current) >= 0.0001))
							{
								val3.Add(Math.Max(0.0, Math.Min(current.Length, Dot(Vec2 - current.A, current.Unit))));
							}
						}
						double num = Cross(current.Unit, current2.Unit);
						if (!(Math.Abs(num) < 1E-08))
						{
							double num2 = Cross(current2.A - current.A, current2.Unit) / num;
							double num3 = Cross(current2.A - current.A, current.Unit) / num;
							if (num2 > 0.0001 && num2 < current.Length - 0.0001 && num3 >= -0.0001 && num3 <= current2.Length + 0.0001)
							{
								val3.Add(num2);
							}
						}
					}
				}
				finally
				{
					((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
				val3.Sort();
				for (int j = 1; j < val3.Count; j++)
				{
					_003C_003Ec__DisplayClass6_3 _003C_003Ec__DisplayClass6_ = new _003C_003Ec__DisplayClass6_3();
					if (!(val3[j] - val3[j - 1] >= 0.0001))
					{
						continue;
					}
					Vec2 vec22 = current.A + current.Unit * val3[j - 1];
					Vec2 vec23 = current.A + current.Unit * val3[j];
					Vec2 vec24 = (vec22 + vec23) * 0.5;
					bool flag = KbtNihb737i(vec24 + current.Normal * 0.001, ref _003C_003Ec__DisplayClass6_0_);
					bool flag2 = KbtNihb737i(vec24 - current.Normal * 0.001, ref _003C_003Ec__DisplayClass6_0_);
					if (flag != flag2)
					{
						_003C_003Ec__DisplayClass6_.pFCBE7cxMp3 = ((!flag) ? new SectionEdge
						{
							A = vec23,
							B = vec22
						} : new SectionEdge
						{
							A = vec22,
							B = vec23
						});
						if (!Enumerable.Any<SectionEdge>((System.Collections.Generic.IEnumerable<SectionEdge>)val2, (Func<SectionEdge, bool>)_003C_003Ec__DisplayClass6_.oOZBE1kpcNq))
						{
							val2.Add(_003C_003Ec__DisplayClass6_.pFCBE7cxMp3);
						}
					}
				}
			}
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		bool flag3;
		do
		{
			flag3 = false;
			for (int k = 0; k < val2.Count; k++)
			{
				if (flag3)
				{
					break;
				}
				for (int l = 0; l < val2.Count; l++)
				{
					if (k != l && Near(val2[k].B, val2[l].A) && Dot(val2[k].Unit, val2[l].Unit) > 0.999999999)
					{
						val2[k].B = val2[l].B;
						val2.RemoveAt(l);
						flag3 = true;
						break;
					}
				}
			}
		}
		while (flag3);
		if (val2.Count < 4)
		{
			throw new InvalidOperationException("Không xác định được đường bao tiết diện.");
		}
		return Enumerable.ToList<SectionEdge>((System.Collections.Generic.IEnumerable<SectionEdge>)Enumerable.ThenBy<SectionEdge, double>(Enumerable.ThenBy<SectionEdge, double>(Enumerable.ThenBy<SectionEdge, double>(Enumerable.OrderBy<SectionEdge, double>((System.Collections.Generic.IEnumerable<SectionEdge>)val2, _003C_003Ec._003C_003E9__6_4 ?? (_003C_003Ec._003C_003E9__6_4 = _003C_003Ec._003C_003E9._003CBoundary_003Eb__6_4)), _003C_003Ec._003C_003E9__6_5 ?? (_003C_003Ec._003C_003E9__6_5 = _003C_003Ec._003C_003E9._003CBoundary_003Eb__6_5)), _003C_003Ec._003C_003E9__6_6 ?? (_003C_003Ec._003C_003E9__6_6 = _003C_003Ec._003C_003E9._003CBoundary_003Eb__6_6)), _003C_003Ec._003C_003E9__6_7 ?? (_003C_003Ec._003C_003E9__6_7 = _003C_003Ec._003C_003E9._003CBoundary_003Eb__6_7)));
	}

	private static bool yDDNivNKnBN(double double_0)
	{
		if (double_0 <= 0.0 || double.IsNaN(double_0))
		{
			return false;
		}
		return !double.IsInfinity(double_0);
	}

	private static Vec2 LG5NiBSnkh6(SectionEdge ac9ppANC4ucCZ3jBL3G7_0, SectionEdge ac9ppANC4ucCZ3jBL3G7_1, Vec2 vec2_0, double double_0)
	{
		double num = Cross(ac9ppANC4ucCZ3jBL3G7_0.Unit, ac9ppANC4ucCZ3jBL3G7_1.Unit);
		if (Math.Abs(num) >= 1E-09)
		{
			Vec2 Vec2 = vec2_0 + ac9ppANC4ucCZ3jBL3G7_0.Normal * double_0;
			Vec2 vec22 = vec2_0 + ac9ppANC4ucCZ3jBL3G7_1.Normal * double_0;
			return Vec2 + ac9ppANC4ucCZ3jBL3G7_0.Unit * (Cross(vec22 - Vec2, ac9ppANC4ucCZ3jBL3G7_1.Unit) / num);
		}
		return vec2_0 + ac9ppANC4ucCZ3jBL3G7_0.Normal * double_0;
	}

	public static List<PlacedSectionBar> Generate(List<RectangularRegion> regions, CanvasRebarLayout layout, double clearMin = 25.0)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass9_0 _003C_003Ec__DisplayClass9_ = new _003C_003Ec__DisplayClass9_0();
		_003C_003Ec__DisplayClass9_.nZgBEgMBpDV = layout;
		_003C_003Ec__DisplayClass9_.zXtBEKC41rR = clearMin;
		if (!(_003C_003Ec__DisplayClass9_.nZgBEgMBpDV.GeometryKey != Key(regions)))
		{
			if (!_003C_003Ec__DisplayClass9_.nZgBEgMBpDV.RectangleMode)
			{
				if (!yDDNivNKnBN(_003C_003Ec__DisplayClass9_.nZgBEgMBpDV.Cover) || !yDDNivNKnBN(_003C_003Ec__DisplayClass9_.nZgBEgMBpDV.BaseDiameter) || !yDDNivNKnBN(_003C_003Ec__DisplayClass9_.nZgBEgMBpDV.BaseSpacing))
				{
					throw new InvalidOperationException("Lớp bảo vệ, đường kính và khoảng cách phải lớn hơn 0.");
				}
				_003C_003Ec__DisplayClass9_.hAMBEEO1aJQ = eFPNibZH82w(regions);
				_003C_003Ec__DisplayClass9_.all = new List<PlacedSectionBar>();
				for (int i = 0; i < _003C_003Ec__DisplayClass9_.hAMBEEO1aJQ.Count; i++)
				{
					_003C_003Ec__DisplayClass9_.hstBEqaoZb5(new EdgeRange
					{
						Edge = i,
						End = _003C_003Ec__DisplayClass9_.hAMBEEO1aJQ[i].Length
					}, _003C_003Ec__DisplayClass9_.nZgBEgMBpDV.BaseDiameter, _003C_003Ec__DisplayClass9_.nZgBEgMBpDV.BaseSpacing, -1);
				}
				for (int j = 0; j < _003C_003Ec__DisplayClass9_.nZgBEgMBpDV.Groups.Count; j++)
				{
					EdgeRebarZone jvuI1XNCzuqWlcrQYac = _003C_003Ec__DisplayClass9_.nZgBEgMBpDV.Groups[j];
					if (!yDDNivNKnBN(jvuI1XNCzuqWlcrQYac.Diameter) || !yDDNivNKnBN(jvuI1XNCzuqWlcrQYac.Spacing) || jvuI1XNCzuqWlcrQYac.Ranges.Count == 0)
					{
						throw new InvalidOperationException("Vùng thép thiếu cạnh hoặc có Ø/khoảng cách không hợp lệ.");
					}
					var enumerator = jvuI1XNCzuqWlcrQYac.Ranges.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							_003C_003Ec__DisplayClass9_1 _003C_003Ec__DisplayClass9_2 = new _003C_003Ec__DisplayClass9_1();
							_003C_003Ec__DisplayClass9_2.gxeBEk95kRJ = _003C_003Ec__DisplayClass9_;
							_003C_003Ec__DisplayClass9_2.ET2BEo8LbTs = enumerator.Current;
							_003C_003Ec__DisplayClass9_2 _003C_003Ec__DisplayClass9_3 = new _003C_003Ec__DisplayClass9_2();
							_003C_003Ec__DisplayClass9_3.QyFBEdHjqbH = _003C_003Ec__DisplayClass9_2;
							if (_003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.ET2BEo8LbTs.Edge < 0 || _003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.ET2BEo8LbTs.Edge >= _003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.gxeBEk95kRJ.hAMBEEO1aJQ.Count || double.IsNaN(_003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.ET2BEo8LbTs.Start) || double.IsNaN(_003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.ET2BEo8LbTs.End) || _003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.ET2BEo8LbTs.Start < 0.0 || _003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.ET2BEo8LbTs.End > _003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.gxeBEk95kRJ.hAMBEEO1aJQ[_003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.ET2BEo8LbTs.Edge].Length + 0.0001 || !(_003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.ET2BEo8LbTs.End > _003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.ET2BEo8LbTs.Start))
							{
								throw new InvalidOperationException("Chiều dài vùng phải nằm trong cạnh đã chọn.");
							}
							for (int k = 0; k < j; k++)
							{
								if (Enumerable.Any<EdgeRange>((System.Collections.Generic.IEnumerable<EdgeRange>)_003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.gxeBEk95kRJ.nZgBEgMBpDV.Groups[k].Ranges, _003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.D8MBEAxeqsC ?? (_003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.D8MBEAxeqsC = _003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.p2VBE4LPKfh)))
								{
									throw new InvalidOperationException("Hai vùng tăng cường chồng nhau. Sửa hoặc xóa vùng cũ trước.");
								}
							}
							_003C_003Ec__DisplayClass9_3.I6QBEYrLgIJ = _003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.gxeBEk95kRJ.hAMBEEO1aJQ[_003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.ET2BEo8LbTs.Edge];
							_003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.gxeBEk95kRJ.all.RemoveAll((Predicate<PlacedSectionBar>)_003C_003Ec__DisplayClass9_3.QFABEFuoqb3);
							_003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.gxeBEk95kRJ.hstBEqaoZb5(_003C_003Ec__DisplayClass9_3.QyFBEdHjqbH.ET2BEo8LbTs, jvuI1XNCzuqWlcrQYac.Diameter, jvuI1XNCzuqWlcrQYac.Spacing, j);
						}
					}
					finally
					{
						((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
				}
				_003C_003Ec__DisplayClass9_.bGjBEapVRhb = Enumerable.ToList<PlacedSectionBar>(Enumerable.Where<PlacedSectionBar>((System.Collections.Generic.IEnumerable<PlacedSectionBar>)_003C_003Ec__DisplayClass9_.all, _003C_003Ec._003C_003E9__9_0 ?? (_003C_003Ec._003C_003E9__9_0 = _003C_003Ec._003C_003E9._003CGenerate_003Eb__9_0)));
				_003C_003Ec__DisplayClass9_.all.RemoveAll((Predicate<PlacedSectionBar>)_003C_003Ec__DisplayClass9_.T7TBEOSdbFa);
				List<PlacedSectionBar> val = new List<PlacedSectionBar>();
				System.Collections.Generic.IEnumerator<PlacedSectionBar> enumerator2 = ((System.Collections.Generic.IEnumerable<PlacedSectionBar>)Enumerable.ThenByDescending<PlacedSectionBar, double>(Enumerable.OrderByDescending<PlacedSectionBar, int>((System.Collections.Generic.IEnumerable<PlacedSectionBar>)_003C_003Ec__DisplayClass9_.all, _003C_003Ec._003C_003E9__9_6 ?? (_003C_003Ec._003C_003E9__9_6 = _003C_003Ec._003C_003E9._003CGenerate_003Eb__9_6)), _003C_003Ec._003C_003E9__9_7 ?? (_003C_003Ec._003C_003E9__9_7 = _003C_003Ec._003C_003E9._003CGenerate_003Eb__9_7))).GetEnumerator();
				try
				{
					while (((System.Collections.IEnumerator)enumerator2).MoveNext())
					{
						_003C_003Ec__DisplayClass9_4 _003C_003Ec__DisplayClass9_4 = new _003C_003Ec__DisplayClass9_4();
						_003C_003Ec__DisplayClass9_4.p = enumerator2.Current;
						PlacedSectionBar placedSectionBar = Enumerable.FirstOrDefault<PlacedSectionBar>((System.Collections.Generic.IEnumerable<PlacedSectionBar>)val, (Func<PlacedSectionBar, bool>)_003C_003Ec__DisplayClass9_4.IicBEzcKtdJ);
						if (placedSectionBar != null)
						{
							if (_003C_003Ec__DisplayClass9_4.p.Bar.Dia > placedSectionBar.Bar.Dia)
							{
								placedSectionBar.Bar.Dia = _003C_003Ec__DisplayClass9_4.p.Bar.Dia;
							}
						}
						else
						{
							val.Add(_003C_003Ec__DisplayClass9_4.p);
						}
					}
				}
				finally
				{
					((System.IDisposable)enumerator2)?.Dispose();
				}
				if (val.Count == 0)
				{
					throw new InvalidOperationException("Không tạo được thanh thép nào.");
				}
				return val;
			}
			return RectZoneBarGenerator.Generate(regions, _003C_003Ec__DisplayClass9_.nZgBEgMBpDV, _003C_003Ec__DisplayClass9_.zXtBEKC41rR);
		}
		throw new InvalidOperationException("Hình học đã đổi. Mở Bố trí canvas để tạo lại bố trí theo tiết diện mới.");
	}

	private static bool SahNiGeCIYx(SectionBar sectionBar_0, SectionEdge ac9ppANC4ucCZ3jBL3G7_0, EdgeRange edgeRange_0, double double_0)
	{
		Vec2 Vec2 = new Vec2(sectionBar_0.X, sectionBar_0.Y);
		double num = Dot(Vec2 - ac9ppANC4ucCZ3jBL3G7_0.A, ac9ppANC4ucCZ3jBL3G7_0.Unit);
		if (num < edgeRange_0.Start - 0.0001 || !(num <= edgeRange_0.End + 0.0001))
		{
			return false;
		}
		return Distance(Vec2, ac9ppANC4ucCZ3jBL3G7_0) <= double_0 + sectionBar_0.Dia / 2.0 + 0.0001;
	}

	public static List<string> Validate(List<RectangularRegion> regions, CanvasRebarLayout layout, List<PlacedSectionBar> bars, double clearMin)
	{
		List<SectionEdge> val = eFPNibZH82w(regions);
		List<List<ValueTuple<double, double>>> val2 = Enumerable.ToList<List<ValueTuple<double, double>>>(Enumerable.Select<RectangularRegion, List<ValueTuple<double, double>>>((System.Collections.Generic.IEnumerable<RectangularRegion>)regions, _003C_003Ec._003C_003E9__11_0 ?? (_003C_003Ec._003C_003E9__11_0 = _003C_003Ec._003C_003E9._003CValidate_003Eb__11_0)));
		List<string> val3 = new List<string>();
		for (int i = 0; i < bars.Count; i++)
		{
			_003C_003Ec__DisplayClass11_0 _003C_003Ec__DisplayClass11_ = new _003C_003Ec__DisplayClass11_0();
			SectionBar bar = bars[i].Bar;
			_003C_003Ec__DisplayClass11_.p = new Vec2(bar.X, bar.Y);
			if (!Enumerable.Any<List<ValueTuple<double, double>>>((System.Collections.Generic.IEnumerable<List<ValueTuple<double, double>>>)val2, (Func<List<ValueTuple<double, double>>, bool>)_003C_003Ec__DisplayClass11_.oG0BEXJBXNS) || Enumerable.Min<SectionEdge>((System.Collections.Generic.IEnumerable<SectionEdge>)val, (Func<SectionEdge, double>)_003C_003Ec__DisplayClass11_.PPVBE0BblbK) < layout.Cover + bar.Dia / 2.0 - 0.0001)
			{
				val3.Add($"Thanh {i + 1} ({bar.X:0.#}; {bar.Y:0.#}) thiếu lớp bảo vệ.");
			}
			for (int j = 0; j < i; j++)
			{
				SectionBar bar2 = bars[j].Bar;
				double num = (_003C_003Ec__DisplayClass11_.p - new Vec2(bar2.X, bar2.Y)).Length - (bar2.Dia + bar.Dia) / 2.0;
				if (!(num >= clearMin - 0.0001))
				{
					val3.Add($"Thanh {j + 1}–{i + 1}: hở {num:0.#} mm < {clearMin:g} mm.");
				}
				if (val3.Count >= 12)
				{
					return val3;
				}
			}
		}
		return val3;
	}

	public static EdgeRebarZone Mirror(EdgeRebarZone group, List<SectionEdge> edges, bool flipX)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass12_0 _003C_003Ec__DisplayClass12_ = new _003C_003Ec__DisplayClass12_0();
		_003C_003Ec__DisplayClass12_.cgvBEfWHis9 = flipX;
		_003C_003Ec__DisplayClass12_.o3TBEIqUvb5 = ((!_003C_003Ec__DisplayClass12_.cgvBEfWHis9) ? (Enumerable.Min<SectionEdge>((System.Collections.Generic.IEnumerable<SectionEdge>)edges, _003C_003Ec._003C_003E9__12_2 ?? (_003C_003Ec._003C_003E9__12_2 = _003C_003Ec._003C_003E9._003CMirror_003Eb__12_2)) + Enumerable.Max<SectionEdge>((System.Collections.Generic.IEnumerable<SectionEdge>)edges, _003C_003Ec._003C_003E9__12_3 ?? (_003C_003Ec._003C_003E9__12_3 = _003C_003Ec._003C_003E9._003CMirror_003Eb__12_3))) : (Enumerable.Min<SectionEdge>((System.Collections.Generic.IEnumerable<SectionEdge>)edges, _003C_003Ec._003C_003E9__12_0 ?? (_003C_003Ec._003C_003E9__12_0 = _003C_003Ec._003C_003E9._003CMirror_003Eb__12_0)) + Enumerable.Max<SectionEdge>((System.Collections.Generic.IEnumerable<SectionEdge>)edges, _003C_003Ec._003C_003E9__12_1 ?? (_003C_003Ec._003C_003E9__12_1 = _003C_003Ec._003C_003E9._003CMirror_003Eb__12_1))));
		EdgeRebarZone jvuI1XNCzuqWlcrQYac = group.HgGNin72gHQ();
		jvuI1XNCzuqWlcrQYac.Name += ((!_003C_003Ec__DisplayClass12_.cgvBEfWHis9) ? " đối xứng Y" : " đối xứng X");
		var enumerator = jvuI1XNCzuqWlcrQYac.Ranges.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				EdgeRange current = enumerator.Current;
				_003C_003Ec__DisplayClass12_1 _003C_003Ec__DisplayClass12_2 = new _003C_003Ec__DisplayClass12_1();
				_003C_003Ec__DisplayClass12_2.mI3BEWWqSJq = _003C_003Ec__DisplayClass12_;
				_003C_003Ec__DisplayClass12_2.bVZBEScuBI0 = edges[current.Edge];
				int num = edges.FindIndex((Predicate<SectionEdge>)_003C_003Ec__DisplayClass12_2.Uf7BEylhEx7);
				if (num >= 0)
				{
					double start = _003C_003Ec__DisplayClass12_2.bVZBEScuBI0.Length - current.End;
					current.End = _003C_003Ec__DisplayClass12_2.bVZBEScuBI0.Length - current.Start;
					current.Start = start;
					current.Edge = num;
					current.AnchorAtEnd = !current.AnchorAtEnd;
					continue;
				}
				throw new InvalidOperationException("Tiết diện không đối xứng theo phương này.");
			}
			return jvuI1XNCzuqWlcrQYac;
		}
		finally
		{
			((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	[CompilerGenerated]
	private static bool KbtNihb737i(Vec2 vec2_0, ref _003C_003Ec__DisplayClass6_0 _003C_003Ec__DisplayClass6_0_0)
	{
		_003C_003Ec__DisplayClass6_2 _003C_003Ec__DisplayClass6_ = new _003C_003Ec__DisplayClass6_2();
		_003C_003Ec__DisplayClass6_.p = vec2_0;
		return Enumerable.Any<List<ValueTuple<double, double>>>((System.Collections.Generic.IEnumerable<List<ValueTuple<double, double>>>)_003C_003Ec__DisplayClass6_0_0.NAeBE8m5XKU, (Func<List<ValueTuple<double, double>>, bool>)_003C_003Ec__DisplayClass6_.dxCBEugG71D);
	}

	internal static bool UTp7fD6qaQqmceVhmtsk()
	{
		return HZMLQu6qgy5iOSwsHLDY == null;
	}
}

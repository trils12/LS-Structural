using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

internal static class FemShellMeshBuilder
{
	private enum MeshStrategy
	{
		Grid,
		Gmsh,
		Legacy
	}

	private sealed class sexLGmGNMFmFEjNCJJS7
	{
		public readonly List<FemPanel> Panels = new List<FemPanel>();

		public HtVec[] uDTGNxiNvY0 = Array.Empty<HtVec>();

		public double Offset;

		public MeshStrategy HCSGNmEyMFS;

		public List<double> WcqGNjCZ6pi = new List<double>();

		public List<double> aH9GNNedkhA = new List<double>();

		public List<double> xuFGNcxr48s = new List<double>();

		public List<double> CPBGNTvibbU = new List<double>();

		public List<double> bL4GN3usv0G = new List<double>();

		public List<double> dIYGNZecENa = new List<double>();

		public List<double> AcqGNPsvNmq = new List<double>();

		public List<double> EXgGNReYKmr = new List<double>();

		public List<(HtVec A, HtVec B)> Edges = new List<(HtVec, HtVec)>();

		internal static object XIc4c4I5cx7CvRUcE3ZP;

		public double SC8GN9xGPmm(HtVec htVec_1)
		{
			return Math.Abs(htVec_1.Dot(uDTGNxiNvY0[2]) - Offset);
		}

		internal static bool wmYCraI5Tlt0gLrGSTLu()
		{
			return XIc4c4I5cx7CvRUcE3ZP == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_1
	{
		public sexLGmGNMFmFEjNCJJS7 g;

		public HtVec ex;

		public HtVec ey;

		public double FkLGN6E9tQN;

		public double N6vGNrklCw0;

		public double fuWGNXNtimW;

		public double GLAGN0hU1av;

		public HtVec NJGGN20D6Ba;

		public Func<FemSupport, bool> nyrGNftP02b;

		public Func<HtVec, bool> t23GNIOXe0e;

		public Func<FemPanelLoad, bool> P00GNy5kc1y;

		internal static _003C_003Ec__DisplayClass12_1 tP3DHwI5v4DAerw5IpvV;

		internal HtVec SBgGNv8ZbmG(HtVec v)
		{
			return new HtVec(v.Dot(ex), v.Dot(ey));
		}

		internal bool frYGNBnT1ST(HtVec v)
		{
			if (v.X < FkLGN6E9tQN - 0.002 || !(v.X <= N6vGNrklCw0 + 0.002) || !(v.Y >= fuWGNXNtimW - 0.002))
			{
				return false;
			}
			return v.Y <= GLAGN0hU1av + 0.002;
		}

		internal double EWIGNGLh7ER(HtVec v)
		{
			return Math.Abs(v.Dot(NJGGN20D6Ba) - g.Offset);
		}

		internal bool X8fGNhs2KMg(FemSupport s)
		{
			if (s.Kind != 0 || s.S16NStV6GDI.Count <= 0)
			{
				return false;
			}
			return EWIGNGLh7ER(s.S16NStV6GDI[0]) < 0.05;
		}

		internal bool QIBGNwaxXZB(FemPanelLoad a)
		{
			if (a.DvKNSk3UHtR.Count > 0)
			{
				return a.DvKNSk3UHtR.All((HtVec v) => EWIGNGLh7ER(v) < 0.05);
			}
			return false;
		}

		internal bool qkZGNQM5Fao(HtVec v)
		{
			return EWIGNGLh7ER(v) < 0.05;
		}

		internal static bool LewEoQI5BZHOjyuyg2tQ()
		{
			return tP3DHwI5v4DAerw5IpvV == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public CultureInfo HboGcILH1a5;

		internal static _003C_003Ec__DisplayClass17_0 AAOnq2I5zmwbNPeVRd5I;

		internal string kaqGc27tskL(HtVec v)
		{
			return string.Format(HboGcILH1a5, "{0:R},{1:R},{2:R}", v.X, v.Y, v.Z);
		}

		internal string tJnGcfLeva1(IEnumerable<HtVec> l)
		{
			return string.Join(";", l.Select((HtVec v) => string.Format(HboGcILH1a5, "{0:R},{1:R},{2:R}", v.X, v.Y, v.Z)));
		}

		internal static bool V81jRMIuVaZYvbdUcixM()
		{
			return AAOnq2I5zmwbNPeVRd5I == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_1
	{
		public FemPanel Ex4GTBl1soW;

		public HtVec lITGTGePfIk;

		public HtVec[] FrOGTh536Go;

		public double TG5GTwsBgZV;

		public double DvtGTQPJ6m5;

		public double b59GT60mWZO;

		public double mMdGTrAeCto;

		public double GuoGTXkMLZI;

		public double aKHGT0Y0shR;

		public Func<FemSupport, bool> piaGT2W1TNj;

		public Func<FemSupport, bool> xC7GTfI1qE9;

		public Func<FemFrameLoad, bool> DK3GTIUmMpm;

		public Func<FemPanel, bool> bWeGTy7D7PD;

		public Func<FemSupport, bool> NYbGTSZwp2w;

		public Func<FemFrameLoad, bool> zqKGTWxsMFH;

		public Func<FemPanelLoad, bool> vW7GT8epr5N;

		public Func<HtVec, bool> IJyGT5wsw3t;

		public Func<FemPanel, bool> yDgGTuY8PRE;

		public Func<FemPanelLoad, bool> JlnGT1tuu8T;

		public Func<HtVec, bool> r1fGT7wg8WE;

		public Func<FemSupport, bool> GxDGTOASZJY;

		public Func<HtVec, bool> TjZGTqX52Op;

		public Func<FemFrameLoad, bool> O2JGTg2hIQE;

		public Func<FemSupport, bool> B3UGTaGR7Gq;

		public Func<FemFrameLoad, bool> ut9GTKclh26;

		public Func<FemPanel, bool> kl5GTEo5UxL;

		internal static _003C_003Ec__DisplayClass19_1 V1bQmSIu9MmDgYNTv5hu;

		internal HtVec Py3Gc4kYU8C(HtVec v)
		{
			return new HtVec((v - lITGTGePfIk).Dot(FrOGTh536Go[0]), (v - lITGTGePfIk).Dot(FrOGTh536Go[1]));
		}

		internal HtVec s19GcodoYZP(HtVec v)
		{
			return lITGTGePfIk + FrOGTh536Go[0] * v.X + FrOGTh536Go[1] * v.Y;
		}

		internal bool AD6GckImy3F(HtVec v)
		{
			return Math.Abs((v - lITGTGePfIk).Dot(FrOGTh536Go[2])) < TG5GTwsBgZV;
		}

		internal bool bUKGcAmuu1A(HtVec a, HtVec b)
		{
			double num = Math.Abs((a - lITGTGePfIk).Dot(FrOGTh536Go[2]));
			double num2 = Math.Abs((b - lITGTGePfIk).Dot(FrOGTh536Go[2]));
			double num3 = Math.Abs((b - a).Dot(FrOGTh536Go[2]));
			if (num >= DvtGTQPJ6m5 || num2 >= DvtGTQPJ6m5)
			{
				if (num3 >= 0.15)
				{
					return false;
				}
				return (num + num2) * 0.5 < DvtGTQPJ6m5;
			}
			return true;
		}

		internal bool GSLGcFE2IQN(HtVec p)
		{
			return !AD6GckImy3F(p);
		}

		internal List<HtVec> HdrGcYmLAHI(List<HtVec> h)
		{
			return h.Select((HtVec v) => new HtVec((v - lITGTGePfIk).Dot(FrOGTh536Go[0]), (v - lITGTGePfIk).Dot(FrOGTh536Go[1]))).ToList();
		}

		internal bool HLVGcd3vVba(FemSupport s)
		{
			if (s.Kind != 0)
			{
				return false;
			}
			return s.S16NStV6GDI.All((HtVec v) => Math.Abs((v - lITGTGePfIk).Dot(FrOGTh536Go[2])) < TG5GTwsBgZV);
		}

		internal bool JRoGcpXDr4e(FemPanel p)
		{
			if (p == Ex4GTBl1soW)
			{
				return false;
			}
			return p.Uq3NS2pXvGq.All((HtVec v) => Math.Abs((v - lITGTGePfIk).Dot(FrOGTh536Go[2])) < TG5GTwsBgZV);
		}

		internal bool LlHGctORVtO(FemSupport s)
		{
			if (s.Kind != 0)
			{
				return false;
			}
			return s.S16NStV6GDI.All((HtVec v) => Math.Abs((v - lITGTGePfIk).Dot(FrOGTh536Go[2])) < TG5GTwsBgZV);
		}

		internal bool v8yGczfDFvX(FemFrameLoad l)
		{
			if (!l.lNJNSK8uVjR)
			{
				return false;
			}
			return AD6GckImy3F(l.JndNSqJn3ot);
		}

		internal bool j7TGTV0lTIV(HtVec p)
		{
			if (Math.Abs(p.X - b59GT60mWZO) >= 0.08)
			{
				return false;
			}
			return Math.Abs(p.Y - mMdGTrAeCto) < 0.08;
		}

		internal bool ksiGTn4bPuL(HtVec p)
		{
			if (Math.Abs(p.X - GuoGTXkMLZI) >= 0.08)
			{
				return false;
			}
			return Math.Abs(p.Y - mMdGTrAeCto) < 0.08;
		}

		internal bool qqKGTsNjoa0(HtVec p)
		{
			return p.Y > mMdGTrAeCto + 0.1;
		}

		internal bool ygvGTHX8LBi(HtVec p)
		{
			if (Math.Abs(p.X - GuoGTXkMLZI) >= 0.08)
			{
				return false;
			}
			return Math.Abs(p.Y - mMdGTrAeCto) < 0.08;
		}

		internal bool D40GTUvUVMQ(HtVec p)
		{
			if (Math.Abs(p.X - GuoGTXkMLZI) >= 0.08)
			{
				return false;
			}
			return Math.Abs(p.Y - aKHGT0Y0shR) < 0.08;
		}

		internal bool XsBGTLkBMXp(HtVec p)
		{
			return p.X < GuoGTXkMLZI - 0.1;
		}

		internal bool QPpGTCFxuMH(HtVec p)
		{
			if (Math.Abs(p.X - b59GT60mWZO) >= 0.08)
			{
				return false;
			}
			return Math.Abs(p.Y - aKHGT0Y0shR) < 0.08;
		}

		internal bool G7pGTi96RvW(HtVec p)
		{
			if (Math.Abs(p.X - GuoGTXkMLZI) >= 0.08)
			{
				return false;
			}
			return Math.Abs(p.Y - aKHGT0Y0shR) < 0.08;
		}

		internal bool s4rGTeVehNv(HtVec p)
		{
			return p.Y < aKHGT0Y0shR - 0.1;
		}

		internal bool qF9GTl4Axf7(HtVec p)
		{
			if (Math.Abs(p.X - b59GT60mWZO) >= 0.08)
			{
				return false;
			}
			return Math.Abs(p.Y - mMdGTrAeCto) < 0.08;
		}

		internal bool CROGTM1vc6f(HtVec p)
		{
			if (Math.Abs(p.X - b59GT60mWZO) >= 0.08)
			{
				return false;
			}
			return Math.Abs(p.Y - aKHGT0Y0shR) < 0.08;
		}

		internal bool GIpGT9MP1pH(HtVec p)
		{
			return p.X > b59GT60mWZO + 0.1;
		}

		internal bool eiQGTxfN53h(FemPanel p)
		{
			if (p == Ex4GTBl1soW)
			{
				return false;
			}
			return p.Uq3NS2pXvGq.All((HtVec v) => Math.Abs((v - lITGTGePfIk).Dot(FrOGTh536Go[2])) < TG5GTwsBgZV);
		}

		internal bool RtZGTmbt1FQ(FemSupport s)
		{
			if (s.Kind == 0)
			{
				return s.S16NStV6GDI.All((HtVec v) => Math.Abs((v - lITGTGePfIk).Dot(FrOGTh536Go[2])) < TG5GTwsBgZV);
			}
			return false;
		}

		internal bool F5MGTjUmyBR(FemFrameLoad l)
		{
			return AD6GckImy3F(l.JndNSqJn3ot);
		}

		internal bool w1fGTN3blpo(FemPanelLoad a)
		{
			if (a.DvKNSk3UHtR.Count <= 0)
			{
				return false;
			}
			return a.DvKNSk3UHtR.All((HtVec v) => Math.Abs((v - lITGTGePfIk).Dot(FrOGTh536Go[2])) < TG5GTwsBgZV);
		}

		internal bool MOvGTcbT0yE(HtVec p)
		{
			if (p.X < b59GT60mWZO - 0.002 || !(p.X <= GuoGTXkMLZI + 0.002) || !(p.Y >= mMdGTrAeCto - 0.002))
			{
				return false;
			}
			return p.Y <= aKHGT0Y0shR + 0.002;
		}

		internal bool d6rGTT162xC(FemPanel p)
		{
			if (p == Ex4GTBl1soW)
			{
				return false;
			}
			return p.Uq3NS2pXvGq.All((HtVec v) => Math.Abs((v - lITGTGePfIk).Dot(FrOGTh536Go[2])) < TG5GTwsBgZV);
		}

		internal bool chFGT38FlyY(FemPanelLoad a)
		{
			if (a.DvKNSk3UHtR.Count <= 0)
			{
				return false;
			}
			return a.DvKNSk3UHtR.All((HtVec v) => Math.Abs((v - lITGTGePfIk).Dot(FrOGTh536Go[2])) < TG5GTwsBgZV);
		}

		internal bool wf7GTZvDHx0(HtVec p)
		{
			if (p.X < b59GT60mWZO - 0.002 || !(p.X <= GuoGTXkMLZI + 0.002) || !(p.Y >= mMdGTrAeCto - 0.002))
			{
				return false;
			}
			return p.Y <= aKHGT0Y0shR + 0.002;
		}

		internal bool wwEGTPN3KR4(FemSupport s)
		{
			return s.S16NStV6GDI.All((HtVec v) => Math.Abs((v - lITGTGePfIk).Dot(FrOGTh536Go[2])) < TG5GTwsBgZV);
		}

		internal bool inZGTRw0QSN(HtVec p)
		{
			if (p.X < b59GT60mWZO - 0.002 || !(p.X <= GuoGTXkMLZI + 0.002) || !(p.Y >= mMdGTrAeCto - 0.002))
			{
				return false;
			}
			return p.Y <= aKHGT0Y0shR + 0.002;
		}

		internal bool i4VGTJoU1Du(FemFrameLoad l)
		{
			if (!l.lNJNSK8uVjR && AD6GckImy3F(l.JndNSqJn3ot))
			{
				return AD6GckImy3F(l.End);
			}
			return false;
		}

		internal bool lcvGTDlNoxb(FemSupport s)
		{
			if (s.Kind == 0)
			{
				return s.S16NStV6GDI.All((HtVec v) => Math.Abs((v - lITGTGePfIk).Dot(FrOGTh536Go[2])) < TG5GTwsBgZV);
			}
			return false;
		}

		internal bool Q7AGTbwQY2E(FemFrameLoad l)
		{
			if (l.lNJNSK8uVjR)
			{
				return AD6GckImy3F(l.JndNSqJn3ot);
			}
			return false;
		}

		internal bool ze3GTvJUfyx(FemPanel p)
		{
			if (p == Ex4GTBl1soW)
			{
				return false;
			}
			return p.Uq3NS2pXvGq.All((HtVec v) => Math.Abs((v - lITGTGePfIk).Dot(FrOGTh536Go[2])) < TG5GTwsBgZV);
		}

		internal static bool WNGRsnIuxO1yvDk0V7Cf()
		{
			return V1bQmSIu9MmDgYNTv5hu == null;
		}
	}

	private static object qC1Ia86FEkwIyJjuJsiE;

	public static bool GoPN8VN33cc(HtVec htVec_0, HtVec htVec_1, HtVec htVec_2, out double double_0)
	{
		HtVec htVec = htVec_2 - htVec_1;
		double num = htVec.Dot(htVec);
		double_0 = ((num <= 4E-06) ? 0.0 : ((htVec_0 - htVec_1).Dot(htVec) / num));
		if (double_0 < -0.002 || !(double_0 <= 1.002))
		{
			return false;
		}
		return (htVec_0 - (htVec_1 + htVec * double_0)).Length < 0.002;
	}

	public static bool P59N8nUXeaX(HtVec htVec_0, IList<HtVec> ilist_0, double double_0 = 0.002, bool bool_0 = true)
	{
		bool flag = false;
		int num = 0;
		int index = ilist_0.Count - 1;
		while (num < ilist_0.Count)
		{
			HtVec htVec = ilist_0[num] - ilist_0[index];
			double num2 = htVec.Dot(htVec);
			double num3 = ((num2 <= 0.0) ? 0.0 : ((htVec_0 - ilist_0[index]).Dot(htVec) / num2));
			if (!(num3 >= 0.0) || !(num3 <= 1.0) || !((htVec_0 - ilist_0[index] - htVec * num3).Length <= double_0))
			{
				if (ilist_0[num].Y > htVec_0.Y != ilist_0[index].Y > htVec_0.Y && htVec_0.X < (ilist_0[index].X - ilist_0[num].X) * (htVec_0.Y - ilist_0[num].Y) / (ilist_0[index].Y - ilist_0[num].Y) + ilist_0[num].X)
				{
					flag = !flag;
				}
				index = num++;
				continue;
			}
			return bool_0;
		}
		return flag;
	}

	public static double Area(IList<HtVec> poly)
	{
		double num = 0.0;
		for (int i = 0; i < poly.Count; i++)
		{
			num += poly[i].X * poly[(i + 1) % poly.Count].Y - poly[(i + 1) % poly.Count].X * poly[i].Y;
		}
		return num / 2.0;
	}

	public static HtVec[] Plane(string p)
	{
		if (((FemPanel)(object)p).Uq3NS2pXvGq.Count >= 3)
		{
			HtVec htVec = default;
			HtVec htVec2 = ((FemPanel)(object)p).Uq3NS2pXvGq[0];
			for (int i = 1; i < ((FemPanel)(object)p).Uq3NS2pXvGq.Count - 1; i++)
			{
				htVec += (((FemPanel)(object)p).Uq3NS2pXvGq[i] - htVec2).Cross(((FemPanel)(object)p).Uq3NS2pXvGq[i + 1] - htVec2);
			}
			htVec = htVec.Unit();
			if (!(htVec.Z >= 0.0))
			{
				htVec *= -1.0;
			}
			HtVec htVec3 = ((Math.Abs(htVec.X) >= 0.9) ? new HtVec(0.0, 1.0) : new HtVec(1.0, 0.0));
			HtVec htVec4 = (htVec3 - htVec * htVec3.Dot(htVec)).Unit();
			return new HtVec[3]
			{
				htVec4,
				htVec.Cross(htVec4),
				htVec
			};
		}
		throw new InvalidOperationException("Biên sàn không hợp lệ: " + ((FemPanel)(object)p).Name + ".");
	}

	private static List<HtVec> aITN8sI2k2O(List<HtVec> list_0, HtVec htVec_0, HtVec htVec_1, double double_0)
	{
		List<HtVec> list = new List<HtVec>();
		HtVec d = htVec_1 - htVec_0;
		for (int i = 0; i < list_0.Count; i++)
		{
			HtVec htVec = list_0[i];
			HtVec htVec2 = list_0[(i + 1) % list_0.Count];
			double num = Wr2N8mbmnpK(htVec);
			double num2 = Wr2N8mbmnpK(htVec2);
			if (!(num < -1E-10))
			{
				list.Add(htVec);
			}
			if ((!(num <= 1E-10) && !(num2 >= -1E-10)) || (!(num >= -1E-10) && num2 > 1E-10))
			{
				list.Add(htVec + (htVec2 - htVec) * (num / (num - num2)));
			}
		}
		int num3 = list.Count - 1;
		while (num3 >= 0 && list.Count > 1)
		{
			if (!((list[num3] - list[(num3 + 1) % list.Count]).Length >= 0.002))
			{
				list.RemoveAt(num3);
			}
			num3--;
		}
		return list;
		double Wr2N8mbmnpK(HtVec htVec3)
		{
			return double_0 * (d.X * (htVec3.Y - htVec_0.Y) - d.Y * (htVec3.X - htVec_0.X));
		}
	}

	public static List<HtVec> R3vN8HHNPPu(List<HtVec> list_0, double double_0 = 0.002)
	{
		if (list_0 == null || list_0.Count <= 3)
		{
			return list_0 ?? new List<HtVec>();
		}
		List<HtVec> list = list_0.ToList();
		bool flag = true;
		while (flag && list.Count > 3)
		{
			flag = false;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				HtVec htVec = list[(i + count - 1) % count];
				HtVec htVec2 = list[i];
				HtVec b = list[(i + 1) % count] - htVec;
				double length = b.Length;
				if (length >= 1E-09)
				{
					double num = Math.Abs(b.X * (htVec2.Y - htVec.Y) - b.Y * (htVec2.X - htVec.X)) / length;
					double num2 = (htVec2 - htVec).Dot(b) / (length * length);
					if (!(num >= double_0) && num2 >= -0.0001 && num2 <= 1.0001)
					{
						list.RemoveAt(i);
						flag = true;
						break;
					}
					continue;
				}
				list.RemoveAt(i);
				flag = true;
				break;
			}
		}
		return list;
	}

	public static double LMAN8UG0dKm(HtVec htVec_0, IList<HtVec> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count < 2)
		{
			return double.MaxValue;
		}
		double num = double.MaxValue;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			HtVec htVec = ilist_0[i];
			HtVec htVec2 = ilist_0[(i + 1) % ilist_0.Count] - htVec;
			double num2 = htVec2.Dot(htVec2);
			double length;
			if (num2 >= 1E-10)
			{
				double num3 = Math.Max(0.0, Math.Min(1.0, (htVec_0 - htVec).Dot(htVec2) / num2));
				HtVec htVec3 = htVec + htVec2 * num3;
				length = (htVec_0 - htVec3).Length;
			}
			else
			{
				length = (htVec_0 - htVec).Length;
			}
			if (!(length >= num))
			{
				num = length;
			}
		}
		return num;
	}

	private static Dictionary<FemPanel, sexLGmGNMFmFEjNCJJS7> I28N8L7OeF9(object object_1)
	{
		List<sexLGmGNMFmFEjNCJJS7> list = new List<sexLGmGNMFmFEjNCJJS7>();
		foreach (FemPanel panel in ((FemSolverModel)object_1).Panels)
		{
			HtVec[] bDEGNDY7roj;
			try
			{
				bDEGNDY7roj = Plane((string)(object)panel);
			}
			catch
			{
				continue;
			}
			double oI8GNbWLiFJ = bDEGNDY7roj[2].Dot(panel.Uq3NS2pXvGq[0]);
			sexLGmGNMFmFEjNCJJS7 sexLGmGNMFmFEjNCJJS8 = list.FirstOrDefault((sexLGmGNMFmFEjNCJJS7 q) => !(q.uDTGNxiNvY0[2].Dot(bDEGNDY7roj[2]) <= 0.99995) && q.uDTGNxiNvY0[0].Dot(bDEGNDY7roj[0]) > 0.99995 && Math.Abs(q.Offset - oI8GNbWLiFJ) < 0.03);
			if (sexLGmGNMFmFEjNCJJS8 == null)
			{
				sexLGmGNMFmFEjNCJJS8 = new sexLGmGNMFmFEjNCJJS7
				{
					uDTGNxiNvY0 = bDEGNDY7roj,
					Offset = oI8GNbWLiFJ
				};
				list.Add(sexLGmGNMFmFEjNCJJS8);
			}
			sexLGmGNMFmFEjNCJJS8.Panels.Add(panel);
		}
		bool flag = GmshRunner.H2LN8Jqg9Zi(out var _);
		Dictionary<FemPanel, sexLGmGNMFmFEjNCJJS7> dictionary = new Dictionary<FemPanel, sexLGmGNMFmFEjNCJJS7>();
		using (List<sexLGmGNMFmFEjNCJJS7>.Enumerator enumerator2 = list.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				_003C_003Ec__DisplayClass12_1 CS_0024_003C_003E8__locals59 = new _003C_003Ec__DisplayClass12_1();
				CS_0024_003C_003E8__locals59.g = enumerator2.Current;
				CS_0024_003C_003E8__locals59.ex = CS_0024_003C_003E8__locals59.g.uDTGNxiNvY0[0];
				CS_0024_003C_003E8__locals59.ey = CS_0024_003C_003E8__locals59.g.uDTGNxiNvY0[1];
				CS_0024_003C_003E8__locals59.NJGGN20D6Ba = CS_0024_003C_003E8__locals59.g.uDTGNxiNvY0[2];
				List<List<HtVec>> list2 = new List<List<HtVec>>();
				foreach (FemPanel panel2 in CS_0024_003C_003E8__locals59.g.Panels)
				{
					list2.Add(R3vN8HHNPPu(panel2.Uq3NS2pXvGq.Select((HtVec htVec17) => new HtVec(htVec17.Dot(CS_0024_003C_003E8__locals59.ex), htVec17.Dot(CS_0024_003C_003E8__locals59.ey))).ToList(), 0.05));
					foreach (List<HtVec> item in panel2.Ux9NSfne4ph)
					{
						list2.Add(R3vN8HHNPPu(item.Select((HtVec htVec17) => new HtVec(htVec17.Dot(CS_0024_003C_003E8__locals59.ex), htVec17.Dot(CS_0024_003C_003E8__locals59.ey))).ToList(), 0.02));
					}
				}
				CS_0024_003C_003E8__locals59.FkLGN6E9tQN = list2.SelectMany((List<HtVec> l) => l).Min((HtVec htVec17) => htVec17.X);
				CS_0024_003C_003E8__locals59.N6vGNrklCw0 = list2.SelectMany((List<HtVec> l) => l).Max((HtVec htVec17) => htVec17.X);
				CS_0024_003C_003E8__locals59.fuWGNXNtimW = list2.SelectMany((List<HtVec> l) => l).Min((HtVec htVec17) => htVec17.Y);
				CS_0024_003C_003E8__locals59.GLAGN0hU1av = list2.SelectMany((List<HtVec> l) => l).Max((HtVec htVec17) => htVec17.Y);
				bool flag2 = list2.All((List<HtVec> l) => Enumerable.Range(0, l.Count).All((int i) => pRnN8jhWad0(l[(i + 1) % l.Count] - l[i])));
				List<double> list3 = new List<double>();
				List<double> list4 = new List<double>();
				List<double> list5 = new List<double>();
				List<double> list6 = new List<double>();
				List<double> list7 = new List<double>();
				List<double> list8 = new List<double>();
				foreach (List<HtVec> item2 in list2)
				{
					foreach (HtVec item3 in item2)
					{
						list3.Add(item3.X);
						list4.Add(item3.Y);
					}
				}
				foreach (FemMember member in ((FemSolverModel)object_1).Members)
				{
					HtVec p = ((FemSolverModel)object_1).Nodes[member.p8INSwraEM3].P;
					HtVec p2 = ((FemSolverModel)object_1).Nodes[member.End].P;
					bool flag3 = CS_0024_003C_003E8__locals59.EWIGNGLh7ER(p) < 0.45;
					bool flag4 = CS_0024_003C_003E8__locals59.EWIGNGLh7ER(p2) < 0.45;
					HtVec htVec = CS_0024_003C_003E8__locals59.SBgGNv8ZbmG(p);
					HtVec htVec2 = CS_0024_003C_003E8__locals59.SBgGNv8ZbmG(p2);
					if (!(flag3 & flag4) || !(Math.Abs((p2 - p).Dot(CS_0024_003C_003E8__locals59.NJGGN20D6Ba)) < 0.15))
					{
						if (flag3 != flag4)
						{
							HtVec v = ((!flag3) ? htVec2 : htVec);
							if (CS_0024_003C_003E8__locals59.EWIGNGLh7ER((!flag3) ? p2 : p) < 0.05 && CS_0024_003C_003E8__locals59.frYGNBnT1ST(v))
							{
								list3.Add(v.X);
								list4.Add(v.Y);
								list7.Add(v.X);
								list8.Add(v.Y);
							}
						}
					}
					else
					{
						if (!CS_0024_003C_003E8__locals59.frYGNBnT1ST(htVec) && !CS_0024_003C_003E8__locals59.frYGNBnT1ST(htVec2) && !rZRN8iky2K6(htVec, htVec2, CS_0024_003C_003E8__locals59.FkLGN6E9tQN, CS_0024_003C_003E8__locals59.N6vGNrklCw0, CS_0024_003C_003E8__locals59.fuWGNXNtimW, CS_0024_003C_003E8__locals59.GLAGN0hU1av))
						{
							continue;
						}
						HtVec htVec_ = htVec2 - htVec;
						if (htVec_.Length < 0.02)
						{
							continue;
						}
						if (pRnN8jhWad0(htVec_))
						{
							if (Math.Abs(htVec_.Y) > Math.Abs(htVec_.X))
							{
								list3.Add((htVec.X + htVec2.X) / 2.0);
								list4.Add(htVec.Y);
								list4.Add(htVec2.Y);
								list7.Add((htVec.X + htVec2.X) / 2.0);
								list8.Add(htVec.Y);
								list8.Add(htVec2.Y);
							}
							else
							{
								list4.Add((htVec.Y + htVec2.Y) / 2.0);
								list3.Add(htVec.X);
								list3.Add(htVec2.X);
								list8.Add((htVec.Y + htVec2.Y) / 2.0);
								list7.Add(htVec.X);
								list7.Add(htVec2.X);
							}
						}
						else
						{
							flag2 = false;
						}
					}
				}
				foreach (FemSupport item4 in ((FemSolverModel)object_1).Supports.Where((FemSupport s) => s.Kind == 0 && s.S16NStV6GDI.Count > 0 && CS_0024_003C_003E8__locals59.EWIGNGLh7ER(s.S16NStV6GDI[0]) < 0.05))
				{
					HtVec v2 = CS_0024_003C_003E8__locals59.SBgGNv8ZbmG(item4.S16NStV6GDI[0]);
					if (CS_0024_003C_003E8__locals59.frYGNBnT1ST(v2))
					{
						list3.Add(v2.X);
						list4.Add(v2.Y);
					}
				}
				foreach (FemFrameLoad load in ((FemSolverModel)object_1).Loads)
				{
					HtVec[] array = (load.lNJNSK8uVjR ? new HtVec[1] { load.JndNSqJn3ot } : new HtVec[2] { load.JndNSqJn3ot, load.End });
					foreach (HtVec v3 in array)
					{
						if (!(CS_0024_003C_003E8__locals59.EWIGNGLh7ER(v3) >= 0.05))
						{
							HtVec v4 = CS_0024_003C_003E8__locals59.SBgGNv8ZbmG(v3);
							if (CS_0024_003C_003E8__locals59.frYGNBnT1ST(v4))
							{
								list5.Add(v4.X);
								list6.Add(v4.Y);
							}
						}
					}
				}
				foreach (FemPanelLoad item5 in ((FemSolverModel)object_1).matNWcob2df.Where((FemPanelLoad a) => a.DvKNSk3UHtR.Count > 0 && a.DvKNSk3UHtR.All((HtVec v6) => CS_0024_003C_003E8__locals59.EWIGNGLh7ER(v6) < 0.05)))
				{
					foreach (HtVec item6 in item5.DvKNSk3UHtR)
					{
						HtVec v5 = CS_0024_003C_003E8__locals59.SBgGNv8ZbmG(item6);
						if (CS_0024_003C_003E8__locals59.frYGNBnT1ST(v5))
						{
							list5.Add(v5.X);
							list6.Add(v5.Y);
						}
					}
				}
				if (!(((FemSolverModel)object_1).MeshMethod == "Gmsh"))
				{
					if (!flag2)
					{
						if (CS_0024_003C_003E8__locals59.g.Panels.Count != 1)
						{
							CS_0024_003C_003E8__locals59.g.HCSGNmEyMFS = (flag ? MeshStrategy.Gmsh : MeshStrategy.Legacy);
						}
						else
						{
							CS_0024_003C_003E8__locals59.g.HCSGNmEyMFS = MeshStrategy.Legacy;
						}
					}
					else
					{
						CS_0024_003C_003E8__locals59.g.HCSGNmEyMFS = MeshStrategy.Grid;
					}
				}
				else
				{
					CS_0024_003C_003E8__locals59.g.HCSGNmEyMFS = (flag ? MeshStrategy.Gmsh : ((!flag2) ? MeshStrategy.Legacy : MeshStrategy.Grid));
				}
				double num2 = qu5N8CVf3qE(((FemSolverModel)object_1).MeshSize);
				if (num2 > 0.0)
				{
					foreach (double item7 in list7)
					{
						if (!(item7 - num2 < CS_0024_003C_003E8__locals59.FkLGN6E9tQN - 0.002))
						{
							CS_0024_003C_003E8__locals59.g.AcqGNPsvNmq.Add(item7 - num2);
						}
						if (item7 + num2 <= CS_0024_003C_003E8__locals59.N6vGNrklCw0 + 0.002)
						{
							CS_0024_003C_003E8__locals59.g.AcqGNPsvNmq.Add(item7 + num2);
						}
					}
					foreach (double item8 in list8)
					{
						if (!(item8 - num2 < CS_0024_003C_003E8__locals59.fuWGNXNtimW - 0.002))
						{
							CS_0024_003C_003E8__locals59.g.EXgGNReYKmr.Add(item8 - num2);
						}
						if (item8 + num2 <= CS_0024_003C_003E8__locals59.GLAGN0hU1av + 0.002)
						{
							CS_0024_003C_003E8__locals59.g.EXgGNReYKmr.Add(item8 + num2);
						}
					}
				}
				CS_0024_003C_003E8__locals59.g.xuFGNcxr48s = list3;
				CS_0024_003C_003E8__locals59.g.CPBGNTvibbU = list4;
				CS_0024_003C_003E8__locals59.g.bL4GN3usv0G = list5;
				CS_0024_003C_003E8__locals59.g.dIYGNZecENa = list6;
				foreach (FemPanel panel3 in CS_0024_003C_003E8__locals59.g.Panels)
				{
					for (int num3 = 0; num3 < panel3.Uq3NS2pXvGq.Count; num3++)
					{
						CS_0024_003C_003E8__locals59.g.Edges.Add((panel3.Uq3NS2pXvGq[num3], panel3.Uq3NS2pXvGq[(num3 + 1) % panel3.Uq3NS2pXvGq.Count]));
					}
				}
				foreach (FemPanel panel4 in CS_0024_003C_003E8__locals59.g.Panels)
				{
					dictionary[panel4] = CS_0024_003C_003E8__locals59.g;
				}
			}
		}
		List<sexLGmGNMFmFEjNCJJS7> list9 = list.Where((sexLGmGNMFmFEjNCJJS7 g) => g.HCSGNmEyMFS == MeshStrategy.Grid).ToList();
		foreach (sexLGmGNMFmFEjNCJJS7 item9 in list9)
		{
			foreach (sexLGmGNMFmFEjNCJJS7 item10 in list.Where((sexLGmGNMFmFEjNCJJS7 o) => o.HCSGNmEyMFS != MeshStrategy.Grid))
			{
				foreach (var (htVec3, htVec4) in item10.Edges)
				{
					if (item9.SC8GN9xGPmm(htVec3) > 0.05 || item9.SC8GN9xGPmm(htVec4) > 0.05)
					{
						continue;
					}
					HtVec htVec5 = htVec4 - htVec3;
					double length = htVec5.Length;
					if (!(length >= 0.02))
					{
						continue;
					}
					HtVec htVec6 = htVec5 / length;
					for (int num4 = 0; num4 < 2; num4++)
					{
						if (Math.Abs(htVec6.Dot(item9.uDTGNxiNvY0[num4])) >= 0.999)
						{
							double YkuGN5hP1al = Math.Min(htVec3.Dot(item9.uDTGNxiNvY0[num4]), htVec4.Dot(item9.uDTGNxiNvY0[num4]));
							double rdSGNuLgh7P = Math.Max(htVec3.Dot(item9.uDTGNxiNvY0[num4]), htVec4.Dot(item9.uDTGNxiNvY0[num4]));
							((num4 != 0) ? item9.EXgGNReYKmr : item9.AcqGNPsvNmq).RemoveAll((double num15) => !(num15 <= YkuGN5hP1al - 0.02) && num15 < rdSGNuLgh7P + 0.02);
						}
					}
					if (Math.Abs(htVec6.Dot(item9.uDTGNxiNvY0[0])) < 0.999 && Math.Abs(htVec6.Dot(item9.uDTGNxiNvY0[1])) < 0.999)
					{
						double RKyGNOfJyZo = Math.Min(htVec3.Dot(item9.uDTGNxiNvY0[0]), htVec4.Dot(item9.uDTGNxiNvY0[0]));
						double SHjGNqyONNE = Math.Max(htVec3.Dot(item9.uDTGNxiNvY0[0]), htVec4.Dot(item9.uDTGNxiNvY0[0]));
						double rxgGNgkpx4S = Math.Min(htVec3.Dot(item9.uDTGNxiNvY0[1]), htVec4.Dot(item9.uDTGNxiNvY0[1]));
						double oVIGNaZDAII = Math.Max(htVec3.Dot(item9.uDTGNxiNvY0[1]), htVec4.Dot(item9.uDTGNxiNvY0[1]));
						item9.AcqGNPsvNmq.RemoveAll((double num15) => !(num15 <= RKyGNOfJyZo - 0.02) && num15 < SHjGNqyONNE + 0.02);
						item9.EXgGNReYKmr.RemoveAll((double num15) => !(num15 <= rxgGNgkpx4S - 0.02) && num15 < oVIGNaZDAII + 0.02);
					}
				}
			}
		}
		Dictionary<sexLGmGNMFmFEjNCJJS7, List<double>> dictionary2 = list9.ToDictionary((sexLGmGNMFmFEjNCJJS7 g) => g, (sexLGmGNMFmFEjNCJJS7 g) => new List<double>());
		Dictionary<sexLGmGNMFmFEjNCJJS7, List<double>> dictionary3 = list9.ToDictionary((sexLGmGNMFmFEjNCJJS7 g) => g, (sexLGmGNMFmFEjNCJJS7 g) => new List<double>());
		Dictionary<sexLGmGNMFmFEjNCJJS7, List<double>> dictionary4 = list9.ToDictionary((sexLGmGNMFmFEjNCJJS7 g) => g, (sexLGmGNMFmFEjNCJJS7 g) => new List<double>());
		Dictionary<sexLGmGNMFmFEjNCJJS7, List<double>> dictionary5 = list9.ToDictionary((sexLGmGNMFmFEjNCJJS7 g) => g, (sexLGmGNMFmFEjNCJJS7 g) => new List<double>());
		foreach (sexLGmGNMFmFEjNCJJS7 item11 in list9)
		{
			foreach (sexLGmGNMFmFEjNCJJS7 item12 in list9)
			{
				if (item11 == item12)
				{
					continue;
				}
				foreach (var (htVec7, htVec8) in item11.Edges.Concat(item12.Edges))
				{
					if (item11.SC8GN9xGPmm(htVec7) > 0.05 || item11.SC8GN9xGPmm(htVec8) > 0.05 || item12.SC8GN9xGPmm(htVec7) > 0.05 || item12.SC8GN9xGPmm(htVec8) > 0.05)
					{
						continue;
					}
					HtVec htVec9 = htVec8 - htVec7;
					double length2 = htVec9.Length;
					if (!(length2 >= 0.05))
					{
						continue;
					}
					HtVec htVec10 = htVec9 / length2;
					for (int num5 = 0; num5 < 2; num5++)
					{
						if (!(Math.Abs(htVec10.Dot(item12.uDTGNxiNvY0[num5])) >= 0.999))
						{
							continue;
						}
						double num6 = htVec7.Dot(item12.uDTGNxiNvY0[num5]);
						double num7 = htVec8.Dot(item12.uDTGNxiNvY0[num5]);
						double MdJGNEx4n94 = Math.Min(num6, num7) - 0.002;
						double mwxGN4g4hNj = Math.Max(num6, num7) + 0.002;
						for (int num8 = 0; num8 < 2; num8++)
						{
							List<double> source;
							if (num8 != 0)
							{
								source = ((num5 != 0) ? item12.dIYGNZecENa : item12.bL4GN3usv0G);
							}
							else
							{
								source = ((num5 != 0) ? item12.CPBGNTvibbU : item12.xuFGNcxr48s);
							}
							foreach (double item13 in source.Where((double num15) => !(num15 < MdJGNEx4n94) && num15 <= mwxGN4g4hNj))
							{
								HtVec htVec11 = htVec7 + htVec9 * ((item13 - num6) / (num7 - num6));
								for (int num9 = 0; num9 < 2; num9++)
								{
									if (!(Math.Abs(htVec10.Dot(item11.uDTGNxiNvY0[num9])) < 0.999))
									{
										List<double> list10;
										if (num8 != 0)
										{
											list10 = ((num9 != 0) ? dictionary5[item11] : dictionary4[item11]);
										}
										else
										{
											list10 = ((num9 != 0) ? dictionary3[item11] : dictionary2[item11]);
										}
										list10.Add(htVec11.Dot(item11.uDTGNxiNvY0[num9]));
									}
								}
							}
						}
					}
				}
			}
		}
		foreach (sexLGmGNMFmFEjNCJJS7 item14 in list9)
		{
			item14.xuFGNcxr48s.AddRange(dictionary2[item14]);
			item14.CPBGNTvibbU.AddRange(dictionary3[item14]);
			item14.bL4GN3usv0G.AddRange(dictionary4[item14]);
			item14.dIYGNZecENa.AddRange(dictionary5[item14]);
			double double_ = Math.Max(0.08, ((FemSolverModel)object_1).MeshSize * 0.4);
			item14.WcqGNjCZ6pi = WUwN8etfOHM(item14.xuFGNcxr48s, item14.bL4GN3usv0G, item14.AcqGNPsvNmq, double_, ((FemSolverModel)object_1).MeshSize);
			item14.aH9GNNedkhA = WUwN8etfOHM(item14.CPBGNTvibbU, item14.dIYGNZecENa, item14.EXgGNReYKmr, double_, ((FemSolverModel)object_1).MeshSize);
			if ((long)(item14.WcqGNjCZ6pi.Count - 1) * (long)(item14.aH9GNNedkhA.Count - 1) > 400000L)
			{
				item14.HCSGNmEyMFS = (flag ? MeshStrategy.Gmsh : MeshStrategy.Legacy);
			}
		}
		List<sexLGmGNMFmFEjNCJJS7> list11 = list.Where((sexLGmGNMFmFEjNCJJS7 g) => g.HCSGNmEyMFS == MeshStrategy.Grid).ToList();
		for (int num10 = 0; num10 < 6; num10++)
		{
			HashSet<sexLGmGNMFmFEjNCJJS7> hashSet = new HashSet<sexLGmGNMFmFEjNCJJS7>();
			foreach (sexLGmGNMFmFEjNCJJS7 item15 in list11)
			{
				foreach (sexLGmGNMFmFEjNCJJS7 item16 in list11)
				{
					if (item15 == item16)
					{
						continue;
					}
					foreach (var (htVec12, htVec13) in item15.Edges.Concat(item16.Edges))
					{
						if (item15.SC8GN9xGPmm(htVec12) > 0.05 || item15.SC8GN9xGPmm(htVec13) > 0.05 || item16.SC8GN9xGPmm(htVec12) > 0.05 || item16.SC8GN9xGPmm(htVec13) > 0.05)
						{
							continue;
						}
						HtVec htVec14 = htVec13 - htVec12;
						double length3 = htVec14.Length;
						if (!(length3 >= 0.05))
						{
							continue;
						}
						HtVec htVec15 = htVec14 / length3;
						for (int num11 = 0; num11 < 2; num11++)
						{
							if (!(Math.Abs(htVec15.Dot(item16.uDTGNxiNvY0[num11])) >= 0.999))
							{
								continue;
							}
							double num12 = htVec12.Dot(item16.uDTGNxiNvY0[num11]);
							double num13 = htVec13.Dot(item16.uDTGNxiNvY0[num11]);
							double bJiGNAZHVEZ = Math.Min(num12, num13) + 0.003;
							double rsbGNFAfiQt = Math.Max(num12, num13) - 0.003;
							foreach (double item17 in ((num11 != 0) ? item16.aH9GNNedkhA : item16.WcqGNjCZ6pi).Where((double num15) => !(num15 <= bJiGNAZHVEZ) && num15 < rsbGNFAfiQt))
							{
								HtVec htVec16 = htVec12 + htVec14 * ((item17 - num12) / (num13 - num12));
								for (int num14 = 0; num14 < 2; num14++)
								{
									if (Math.Abs(htVec15.Dot(item15.uDTGNxiNvY0[num14])) >= 0.999)
									{
										double uPAGNpCTDlp = htVec16.Dot(item15.uDTGNxiNvY0[num14]);
										if (!((num14 != 0) ? item15.aH9GNNedkhA : item15.WcqGNjCZ6pi).Any((double num15) => Math.Abs(num15 - uPAGNpCTDlp) < 0.003))
										{
											((num14 != 0) ? item15.CPBGNTvibbU : item15.xuFGNcxr48s).Add(uPAGNpCTDlp);
											hashSet.Add(item15);
										}
									}
								}
							}
						}
					}
				}
			}
			if (hashSet.Count == 0)
			{
				break;
			}
			foreach (sexLGmGNMFmFEjNCJJS7 item18 in hashSet)
			{
				double double_2 = Math.Max(0.08, ((FemSolverModel)object_1).MeshSize * 0.4);
				item18.WcqGNjCZ6pi = WUwN8etfOHM(item18.xuFGNcxr48s, item18.bL4GN3usv0G, item18.AcqGNPsvNmq, double_2, ((FemSolverModel)object_1).MeshSize);
				item18.aH9GNNedkhA = WUwN8etfOHM(item18.CPBGNTvibbU, item18.dIYGNZecENa, item18.EXgGNReYKmr, double_2, ((FemSolverModel)object_1).MeshSize);
			}
		}
		return dictionary;
	}

	internal static double qu5N8CVf3qE(double double_0)
	{
		if (!(Environment.GetEnvironmentVariable("HT_MESH_BAND") == "0"))
		{
			if (!(double_0 <= 0.3))
			{
				return Math.Min(0.25, double_0 / 2.0);
			}
			return 0.0;
		}
		return 0.0;
	}

	private static bool rZRN8iky2K6(HtVec htVec_0, HtVec htVec_1, double double_0, double double_1, double double_2, double double_3)
	{
		if (Math.Max(htVec_0.X, htVec_1.X) < double_0 - 0.002 || !(Math.Min(htVec_0.X, htVec_1.X) <= double_1 + 0.002) || !(Math.Max(htVec_0.Y, htVec_1.Y) >= double_2 - 0.002))
		{
			return false;
		}
		return Math.Min(htVec_0.Y, htVec_1.Y) <= double_3 + 0.002;
	}

	private static List<double> WUwN8etfOHM(List<double> list_0, List<double> list_1, List<double> list_2, double double_0, double double_1)
	{
		list_0.Sort();
		List<double> list = new List<double>();
		int num = 0;
		while (num < list_0.Count)
		{
			int i = num;
			double num2 = 0.0;
			for (; i < list_0.Count && list_0[i] - list_0[num] <= 0.02; i++)
			{
				num2 += list_0[i];
			}
			list.Add(num2 / (double)(i - num));
			num = i;
		}
		double BkVGNtgFUM4 = 0.6 * qu5N8CVf3qE(double_1);
		foreach (double b in list_2.OrderBy((double v) => v))
		{
			if (!(b < list[0]) && !(b > list[list.Count - 1]) && list.All((double k) => Math.Abs(k - b) > BkVGNtgFUM4))
			{
				list.Add(b);
				list.Sort();
			}
		}
		foreach (double s in list_1.OrderBy((double v) => v))
		{
			if (!(s < list[0]) && !(s > list[list.Count - 1]) && list.All((double k) => Math.Abs(k - s) > double_0))
			{
				list.Add(s);
				list.Sort();
			}
		}
		List<double> list2 = new List<double>(list);
		double num3 = 0.4 * double_1;
		long num4 = (long)Math.Ceiling(list[0] / double_1);
		long num5 = (long)Math.Floor(list[list.Count - 1] / double_1);
		int num6 = 0;
		for (long num7 = num4; num7 <= num5; num7++)
		{
			double num8;
			for (num8 = (double)num7 * double_1; num6 < list.Count - 1 && list[num6 + 1] < num8; num6++)
			{
			}
			if (!(Math.Min(Math.Abs(num8 - list[num6]), (num6 + 1 >= list.Count) ? double.MaxValue : Math.Abs(list[num6 + 1] - num8)) <= num3))
			{
				list2.Add(num8);
			}
		}
		list2.Sort();
		return list2;
	}

	private static double dZKN8ls0dge(FemSolverModel femSolverModel_0, FemPanel femPanel_0, HtVec[] htVec_0, List<HtVec> list_0, List<List<HtVec>> list_1, HtVec htVec_1, HtVec[] htVec_2, double double_0, double double_1, double double_2, double double_3, Func<HtVec, bool> func_0, Func<HtVec, HtVec> func_1, List<FemElement> list_2, out bool bool_0)
	{
		bool_0 = false;
		double JWYGcN9H6wo = htVec_1.Dot(((sexLGmGNMFmFEjNCJJS7)(object)htVec_0).uDTGNxiNvY0[0]);
		double hOaGc3yJNXN = htVec_1.Dot(((sexLGmGNMFmFEjNCJJS7)(object)htVec_0).uDTGNxiNvY0[1]);
		List<double> list = (from v in ((sexLGmGNMFmFEjNCJJS7)(object)htVec_0).WcqGNjCZ6pi
			select v - JWYGcN9H6wo into v
			where !(v < double_0 - 0.02 - 0.002) && v <= double_1 + 0.02 + 0.002
			select v).ToList();
		List<double> list2 = (from v in ((sexLGmGNMFmFEjNCJJS7)(object)htVec_0).aH9GNNedkhA
			select v - hOaGc3yJNXN into v
			where !(v < double_2 - 0.02 - 0.002) && v <= double_3 + 0.02 + 0.002
			select v).ToList();
		if (list.Count < 2 || list2.Count < 2)
		{
			return 0.0;
		}
		List<(List<HtVec>, List<List<HtVec>>)> source = (from p in femSolverModel_0.Panels
			where p != femPanel_0 && p.Id < femPanel_0.Id && p.Uq3NS2pXvGq.All((HtVec v) => func_0(v))
			select (p.Uq3NS2pXvGq.Select((HtVec v) => new HtVec((v - htVec_1).Dot(htVec_2[0]), (v - htVec_1).Dot(htVec_2[1]))).ToList(), p.Ux9NSfne4ph.Select((List<HtVec> h) => h.Select((HtVec v) => new HtVec((v - htVec_1).Dot(htVec_2[0]), (v - htVec_1).Dot(htVec_2[1]))).ToList()).ToList())).ToList();
		double num = 0.0;
		int num2 = 0;
		for (int num3 = 0; num3 < list.Count - 1; num3++)
		{
			double num4 = list[num3];
			double num5 = list[num3 + 1];
			if (!(num5 - num4 > 0.002))
			{
				continue;
			}
			for (int num6 = 0; num6 < list2.Count - 1; num6++)
			{
				double num7 = list2[num6];
				double num8 = list2[num6 + 1];
				if (!(num8 - num7 > 0.002))
				{
					continue;
				}
				HtVec c = new HtVec((num4 + num5) / 2.0, (num7 + num8) / 2.0);
				if (!P59N8nUXeaX(c, list_0, 0.0001) || list_1.Any((List<HtVec> h) => P59N8nUXeaX(c, h, 0.0001)) || source.Any(((List<HtVec> B, List<List<HtVec>> H) o) => P59N8nUXeaX(c, o.B, 1E-10, bool_0: false) && !o.H.Any((List<HtVec> h) => P59N8nUXeaX(c, h, 1E-10))))
				{
					continue;
				}
				HtVec[] source2 = new HtVec[4]
				{
					new HtVec(num4, num7),
					new HtVec(num5, num7),
					new HtVec(num5, num8),
					new HtVec(num4, num8)
				};
				try
				{
					int[] array = source2.Select((HtVec q) => femSolverModel_0.AddNode(func_1(q))).ToArray();
					if (array.Distinct().Count() == 4)
					{
						list_2.Add(FemElementFactory.Shell(femSolverModel_0, femPanel_0, array, htVec_2));
						num += (num5 - num4) * (num8 - num7);
						num2++;
					}
				}
				catch (InvalidOperationException ex)
				{
					HtVec htVec = func_1(c);
					femSolverModel_0.I16NWZjLyMo.Add(new FemModelIssue
					{
						ElementId = femPanel_0.Id,
						Kind = "Sàn/Bản thang",
						Name = femPanel_0.Name,
						Story = femPanel_0.Story.ToString(),
						X = htVec.X,
						Y = htVec.Y,
						Z = htVec.Z,
						Issue = FormattableString.Invariant($"Lưới sàn có ô suy biến tại ({htVec.X:F2}, {htVec.Y:F2}, {htVec.Z:F2}) m: {ex.Message}.")
					});
				}
			}
		}
		bool_0 = num2 > 0;
		return num;
	}

	private static void BTIN8M8GNnd(object object_1, List<FemElement> list_0, HashSet<int> hashSet_0)
	{
		try
		{
			_003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals15 = new _003C_003Ec__DisplayClass17_0();
			CS_0024_003C_003E8__locals15.HboGcILH1a5 = CultureInfo.InvariantCulture;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Format(CS_0024_003C_003E8__locals15.HboGcILH1a5, "MESH {0:R} {1}", ((FemSolverModel)object_1).MeshSize, ((FemSolverModel)object_1).MeshMethod));
			foreach (FemPanel panel in ((FemSolverModel)object_1).Panels)
			{
				stringBuilder.AppendLine(string.Format(CS_0024_003C_003E8__locals15.HboGcILH1a5, "P|{0}|{1}|{2:R}|{3}|{4}", panel.Id, panel.Name.Replace("|", "/"), panel.Thickness, CS_0024_003C_003E8__locals15.tJnGcfLeva1(panel.Uq3NS2pXvGq), string.Join("#", ((IEnumerable<List<HtVec>>)panel.Ux9NSfne4ph).Select((Func<List<HtVec>, string>)((List<HtVec> l) => string.Join(";", l.Select((HtVec v) => string.Format(CS_0024_003C_003E8__locals15.HboGcILH1a5, "{0:R},{1:R},{2:R}", v.X, v.Y, v.Z))))))));
			}
			foreach (FemMember member in ((FemSolverModel)object_1).Members)
			{
				stringBuilder.AppendLine(string.Format(CS_0024_003C_003E8__locals15.HboGcILH1a5, "M|{0}|{1}|{2}|{3}", member.Id, member.DFFNSQLGvUO ? 1 : 0, CS_0024_003C_003E8__locals15.kaqGc27tskL(((FemSolverModel)object_1).Nodes[member.p8INSwraEM3].P), CS_0024_003C_003E8__locals15.kaqGc27tskL(((FemSolverModel)object_1).Nodes[member.End].P)));
			}
			foreach (FemSupport support in ((FemSolverModel)object_1).Supports)
			{
				stringBuilder.AppendLine(string.Format(CS_0024_003C_003E8__locals15.HboGcILH1a5, "S|{0}|{1}", support.Kind, CS_0024_003C_003E8__locals15.tJnGcfLeva1(support.S16NStV6GDI)));
			}
			foreach (FemFrameLoad load in ((FemSolverModel)object_1).Loads)
			{
				stringBuilder.AppendLine(string.Format(CS_0024_003C_003E8__locals15.HboGcILH1a5, "L|{0}|{1}|{2}", load.lNJNSK8uVjR ? 1 : 0, CS_0024_003C_003E8__locals15.kaqGc27tskL(load.JndNSqJn3ot), CS_0024_003C_003E8__locals15.kaqGc27tskL(load.End)));
			}
			foreach (int n in hashSet_0)
			{
				IEnumerable<int> values = (from e in list_0
					where e.Panel != null && Enumerable.Contains(e.Nodes, n)
					select e.Panel.Id).Distinct();
				stringBuilder.AppendLine(string.Format(CS_0024_003C_003E8__locals15.HboGcILH1a5, "H|{0}|{1}|{2}", n, CS_0024_003C_003E8__locals15.kaqGc27tskL(((FemSolverModel)object_1).Nodes[n].P), string.Join(",", values)));
			}
			File.WriteAllText(Path.Combine(Path.GetTempPath(), "HtFemMeshDebug.txt"), stringBuilder.ToString());
		}
		catch
		{
		}
	}

	private static void A9NN89ELsen(object object_1, List<FemElement> list_0)
	{
		List<FemElement> list = list_0.Where((FemElement e) => e.Panel != null && e.Nodes.Length == 4).ToList();
		if (list.Count == 0)
		{
			return;
		}
		Dictionary<(int, int), int> dictionary = new Dictionary<(int, int), int>();
		foreach (FemElement item in list)
		{
			for (int num = 0; num < 4; num++)
			{
				int num2 = item.Nodes[num];
				int num3 = item.Nodes[(num + 1) % 4];
				(int, int) key = ((num2 >= num3) ? (num3, num2) : (num2, num3));
				dictionary[key] = ((!dictionary.TryGetValue(key, out var value)) ? 1 : (value + 1));
			}
		}
		double vyNGcS1E0it = Math.Max(0.5, ((FemSolverModel)object_1).MeshSize);
		Dictionary<(long, long, long), List<int>> dictionary2 = new Dictionary<(long, long, long), List<int>>();
		foreach (int item2 in list.SelectMany((FemElement e) => e.Nodes).Distinct())
		{
			(long, long, long) key2 = arcN8NTmZ3j(((FemSolverModel)object_1).Nodes[item2].P);
			if (!dictionary2.TryGetValue(key2, out var value2))
			{
				value2 = (dictionary2[key2] = new List<int>());
			}
			value2.Add(item2);
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<(int, int), int> item3 in dictionary.Where((KeyValuePair<(int, int), int> kv) => kv.Value == 1))
		{
			HtVec p = ((FemSolverModel)object_1).Nodes[item3.Key.Item1].P;
			HtVec p2 = ((FemSolverModel)object_1).Nodes[item3.Key.Item2].P;
			(long, long, long) tuple = arcN8NTmZ3j(p);
			(long, long, long) tuple2 = arcN8NTmZ3j(p2);
			for (long num4 = Math.Min(tuple.Item1, tuple2.Item1) - 1L; num4 <= Math.Max(tuple.Item1, tuple2.Item1) + 1L; num4++)
			{
				for (long num5 = Math.Min(tuple.Item2, tuple2.Item2) - 1L; num5 <= Math.Max(tuple.Item2, tuple2.Item2) + 1L; num5++)
				{
					for (long num6 = Math.Min(tuple.Item3, tuple2.Item3) - 1L; num6 <= Math.Max(tuple.Item3, tuple2.Item3) + 1L; num6++)
					{
						if (!dictionary2.TryGetValue((num4, num5, num6), out var value3))
						{
							continue;
						}
						foreach (int item4 in value3)
						{
							if (item4 != item3.Key.Item1 && item4 != item3.Key.Item2 && GoPN8VN33cc(((FemSolverModel)object_1).Nodes[item4].P, p, p2, out var double_) && double_ > 0.001 && double_ < 0.999)
							{
								hashSet.Add(item4);
							}
						}
					}
				}
			}
		}
		if (hashSet.Count == 0)
		{
			return;
		}
		BTIN8M8GNnd(object_1, list_0, hashSet);
		((FemSolverModel)object_1).Warnings.Add($"Lưới sàn không liền tại {hashSet.Count} nút (nút treo giữa cạnh phần tử kề): kết quả nội lực quanh các vị trí này kém chính xác.");
		foreach (int item5 in hashSet.Take(30))
		{
			HtVec p3 = ((FemSolverModel)object_1).Nodes[item5].P;
			((FemSolverModel)object_1).I16NWZjLyMo.Add(new FemModelIssue
			{
				Kind = "Lưới sàn",
				Name = "Nút treo",
				NodeNumber = item5,
				X = p3.X,
				Y = p3.Y,
				Z = p3.Z,
				Issue = FormattableString.Invariant($"Nút {item5} tại ({p3.X:F2}, {p3.Y:F2}, {p3.Z:F2}) nằm giữa cạnh phần tử sàn kề nhưng không được nối (lưới không liền).")
			});
		}
		(long, long, long) arcN8NTmZ3j(HtVec htVec_0)
		{
			return ((long)Math.Floor(htVec_0.X / vyNGcS1E0it), (long)Math.Floor(htVec_0.Y / vyNGcS1E0it), (long)Math.Floor(htVec_0.Z / vyNGcS1E0it));
		}
	}

	public static List<FemElement> UkjN8xM3TQo(FemSolverModel femSolverModel_0)
	{
		if (femSolverModel_0.MeshSize < 0.05 || double.IsInfinity(femSolverModel_0.MeshSize))
		{
			throw new InvalidOperationException("Kích thước lưới phải hữu hạn và từ 0,05 m.");
		}
		List<FemElement> list = new List<FemElement>();
		foreach (FemSupport support in femSolverModel_0.Supports)
		{
			foreach (HtVec item2 in support.S16NStV6GDI)
			{
				femSolverModel_0.AddNode(item2);
			}
		}
		foreach (FemFrameLoad load in femSolverModel_0.Loads)
		{
			femSolverModel_0.AddNode(load.JndNSqJn3ot);
			if (!load.lNJNSK8uVjR)
			{
				femSolverModel_0.AddNode(load.End);
			}
		}
		femSolverModel_0.Nodes.Select((FemNode n) => n.P).ToList();
		femSolverModel_0.MeshMethod = ((!string.Equals(femSolverModel_0.MeshMethod, "Gmsh", StringComparison.OrdinalIgnoreCase)) ? "Auto" : "Gmsh");
		femSolverModel_0.JcoNWGHutyX = true;
		femSolverModel_0.xOtNWJtpdEW = true;
		Dictionary<FemPanel, sexLGmGNMFmFEjNCJJS7> dictionary = I28N8L7OeF9(femSolverModel_0);
		using (List<FemPanel>.Enumerator enumerator4 = femSolverModel_0.Panels.GetEnumerator())
		{
			while (enumerator4.MoveNext())
			{
				_003C_003Ec__DisplayClass19_1 CS_0024_003C_003E8__locals293 = new _003C_003Ec__DisplayClass19_1();
				CS_0024_003C_003E8__locals293.Ex4GTBl1soW = enumerator4.Current;
				CS_0024_003C_003E8__locals293.FrOGTh536Go = Plane((string)(object)CS_0024_003C_003E8__locals293.Ex4GTBl1soW);
				CS_0024_003C_003E8__locals293.lITGTGePfIk = CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Uq3NS2pXvGq[0];
				CS_0024_003C_003E8__locals293.FrOGTh536Go[2].Dot(CS_0024_003C_003E8__locals293.lITGTGePfIk);
				CS_0024_003C_003E8__locals293.TG5GTwsBgZV = Math.Max(0.002, 0.03);
				CS_0024_003C_003E8__locals293.DvtGTQPJ6m5 = 0.45;
				List<HtVec> qj3GTdgcX2F;
				List<HtVec> LyoGTYIWe8D;
				List<(HtVec, HtVec)> NMQG3s3wpYl;
				HashSet<string> eHdG3UDajHF;
				double YmQG3HTDRLw;
				if (!CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Uq3NS2pXvGq.Concat(CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Ux9NSfne4ph.SelectMany((List<HtVec> h) => h)).Any((HtVec v) => !CS_0024_003C_003E8__locals293.AD6GckImy3F(v)))
				{
					List<HtVec> list2 = CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Uq3NS2pXvGq.Select((HtVec v) => new HtVec((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[0]), (v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[1]))).ToList();
					List<List<HtVec>> list3 = CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Ux9NSfne4ph.Select((List<HtVec> h) => h.Select((HtVec v) => new HtVec((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[0]), (v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[1]))).ToList()).ToList();
					CS_0024_003C_003E8__locals293.b59GT60mWZO = list2.Min((HtVec htVec52) => htVec52.X);
					CS_0024_003C_003E8__locals293.GuoGTXkMLZI = list2.Max((HtVec htVec52) => htVec52.X);
					CS_0024_003C_003E8__locals293.mMdGTrAeCto = list2.Min((HtVec htVec52) => htVec52.Y);
					CS_0024_003C_003E8__locals293.aKHGT0Y0shR = list2.Max((HtVec htVec52) => htVec52.Y);
					double num = Math.Abs(Area(list2)) - list3.Sum((List<HtVec> h) => Math.Abs(Area(h)));
					List<HtVec> list4 = R3vN8HHNPPu(list2, 0.05);
					if (!(Area(list4) >= 0.0))
					{
						list4.Reverse();
					}
					bool bool_ = false;
					double num2 = 0.0;
					dictionary.TryGetValue(CS_0024_003C_003E8__locals293.Ex4GTBl1soW, out var value);
					if (value != null && value.HCSGNmEyMFS == MeshStrategy.Grid)
					{
						num2 += dZKN8ls0dge(femSolverModel_0, CS_0024_003C_003E8__locals293.Ex4GTBl1soW, (HtVec[])(object)value, list2, list3, CS_0024_003C_003E8__locals293.lITGTGePfIk, CS_0024_003C_003E8__locals293.FrOGTh536Go, CS_0024_003C_003E8__locals293.b59GT60mWZO, CS_0024_003C_003E8__locals293.GuoGTXkMLZI, CS_0024_003C_003E8__locals293.mMdGTrAeCto, CS_0024_003C_003E8__locals293.aKHGT0Y0shR, (HtVec v) => Math.Abs((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[2])) < CS_0024_003C_003E8__locals293.TG5GTwsBgZV, (HtVec v) => CS_0024_003C_003E8__locals293.lITGTGePfIk + CS_0024_003C_003E8__locals293.FrOGTh536Go[0] * v.X + CS_0024_003C_003E8__locals293.FrOGTh536Go[1] * v.Y, list, out bool_);
					}
					bool flag = femSolverModel_0.MeshMethod == "Gmsh" || (value != null && value.HCSGNmEyMFS == MeshStrategy.Gmsh) || (value == null && (list3.Count > 0 || list4.Count > 4));
					if ((!bool_ & flag) && GmshRunner.H2LN8Jqg9Zi(out var _))
					{
						List<FemElement> list5 = GmshRunner.AEmN8DZbSiB(femSolverModel_0, CS_0024_003C_003E8__locals293.Ex4GTBl1soW, list4, list3, CS_0024_003C_003E8__locals293.lITGTGePfIk, CS_0024_003C_003E8__locals293.FrOGTh536Go, femSolverModel_0.MeshSize, out var double_);
						if (list5 != null && list5.Count > 0)
						{
							list.AddRange(list5);
							num2 += double_;
							bool_ = true;
						}
					}
					if ((!bool_ & flag) && value != null && value.Panels.Count > 1)
					{
						femSolverModel_0.Warnings.Add("Sàn " + CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Name + ": không chạy được Gmsh cho nhóm sàn xiên; dùng lưới dự phòng, có thể không liền với ô kề.");
					}
					if (!bool_ && list3.Count == 0 && list4.Count == 4)
					{
						bool flag2 = true;
						double num3 = 0.0;
						for (int num4 = 0; num4 < 4; num4++)
						{
							HtVec htVec = list4[(num4 + 1) % 4] - list4[num4];
							HtVec htVec2 = list4[(num4 + 2) % 4] - list4[(num4 + 1) % 4];
							double value2 = htVec.X * htVec2.Y - htVec.Y * htVec2.X;
							if (Math.Abs(value2) <= 1E-06)
							{
								continue;
							}
							if (num3 != 0.0)
							{
								if ((double)Math.Sign(value2) != num3)
								{
									flag2 = false;
									break;
								}
							}
							else
							{
								num3 = Math.Sign(value2);
							}
						}
						bool flag3 = false;
						if (flag2)
						{
							foreach (FemSupport item3 in femSolverModel_0.Supports.Where((FemSupport s) => s.Kind == 0 && s.S16NStV6GDI.All((HtVec v) => Math.Abs((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[2])) < CS_0024_003C_003E8__locals293.TG5GTwsBgZV)))
							{
								HtVec htVec_ = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(item3.S16NStV6GDI[0]);
								if (LMAN8UG0dKm(htVec_, list4) > 0.15 && P59N8nUXeaX(htVec_, list4, 0.0001, bool_0: false))
								{
									flag3 = true;
									break;
								}
							}
							if (!flag3)
							{
								foreach (FemMember member in femSolverModel_0.Members)
								{
									HtVec p = femSolverModel_0.Nodes[member.p8INSwraEM3].P;
									HtVec p2 = femSolverModel_0.Nodes[member.End].P;
									if (CS_0024_003C_003E8__locals293.bUKGcAmuu1A(p, p2))
									{
										HtVec htVec_2 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C((p + p2) * 0.5);
										if (LMAN8UG0dKm(htVec_2, list4) > 0.15 && P59N8nUXeaX(htVec_2, list4, 0.0001, bool_0: false))
										{
											flag3 = true;
											break;
										}
									}
								}
							}
						}
						bool flag4 = true;
						for (int num5 = 0; num5 < 4; num5++)
						{
							HtVec htVec3 = list4[(num5 + 1) % 4] - list4[num5];
							if (!(htVec3.Length <= 0.02))
							{
								HtVec htVec4 = htVec3 / htVec3.Length;
								if (Math.Min(Math.Abs(htVec4.X), Math.Abs(htVec4.Y)) > 0.05)
								{
									flag4 = false;
									break;
								}
							}
						}
						bool flag5 = flag4 && femSolverModel_0.JcoNWGHutyX && femSolverModel_0.xOtNWJtpdEW && !femSolverModel_0.MeshMethod.Equals("Coons", StringComparison.OrdinalIgnoreCase) && femSolverModel_0.Panels.Any((FemPanel femPanel2) => femPanel2 != CS_0024_003C_003E8__locals293.Ex4GTBl1soW && femPanel2.Uq3NS2pXvGq.All((HtVec v) => Math.Abs((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[2])) < CS_0024_003C_003E8__locals293.TG5GTwsBgZV));
						bool flag6 = (!flag3 && !flag5) || femSolverModel_0.MeshMethod.Equals("Coons", StringComparison.OrdinalIgnoreCase);
						if (flag2 & flag6)
						{
							int num6 = 0;
							for (int num7 = 1; num7 < 4; num7++)
							{
								if (!(list4[num7].Y >= list4[num6].Y - 0.002) || (Math.Abs(list4[num7].Y - list4[num6].Y) <= 0.002 && list4[num7].X < list4[num6].X))
								{
									num6 = num7;
								}
							}
							HtVec htVec5 = list4[num6];
							HtVec htVec6 = list4[(num6 + 1) % 4];
							HtVec htVec7 = list4[(num6 + 2) % 4];
							HtVec htVec8 = list4[(num6 + 3) % 4];
							double num8 = ((htVec6 - htVec5).Length + (htVec7 - htVec8).Length) * 0.5;
							double num9 = ((htVec7 - htVec6).Length + (htVec8 - htVec5).Length) * 0.5;
							int num10 = Math.Max(1, (int)Math.Round(num8 / femSolverModel_0.MeshSize));
							int num11 = Math.Max(1, (int)Math.Round(num9 / femSolverModel_0.MeshSize));
							HtVec[,] array = new HtVec[num10 + 1, num11 + 1];
							for (int num12 = 0; num12 <= num10; num12++)
							{
								double num13 = (double)num12 / (double)num10;
								for (int num14 = 0; num14 <= num11; num14++)
								{
									double num15 = (double)num14 / (double)num11;
									array[num12, num14] = htVec5 * ((1.0 - num13) * (1.0 - num15)) + htVec6 * (num13 * (1.0 - num15)) + htVec7 * (num13 * num15) + htVec8 * ((1.0 - num13) * num15);
								}
							}
							for (int num16 = 0; num16 < num10; num16++)
							{
								for (int num17 = 0; num17 < num11; num17++)
								{
									HtVec htVec9 = array[num16, num17];
									HtVec htVec10 = array[num16 + 1, num17];
									HtVec htVec11 = array[num16 + 1, num17 + 1];
									HtVec htVec12 = array[num16, num17 + 1];
									HtVec[] array2 = new HtVec[4] { htVec9, htVec10, htVec11, htVec12 };
									if (!(Area(array2) >= 0.0))
									{
										Array.Reverse(array2);
									}
									HtVec[] source = array2.Select((HtVec v) => CS_0024_003C_003E8__locals293.lITGTGePfIk + CS_0024_003C_003E8__locals293.FrOGTh536Go[0] * v.X + CS_0024_003C_003E8__locals293.FrOGTh536Go[1] * v.Y).ToArray();
									try
									{
										int[] array3 = source.Select((HtVec q) => femSolverModel_0.AddNode(q)).ToArray();
										if (array3.Distinct().Count() == 4)
										{
											list.Add(FemElementFactory.Shell(femSolverModel_0, CS_0024_003C_003E8__locals293.Ex4GTBl1soW, array3, CS_0024_003C_003E8__locals293.FrOGTh536Go));
											num2 += Math.Abs(Area(array2));
										}
									}
									catch (InvalidOperationException ex)
									{
										HtVec htVec13 = CS_0024_003C_003E8__locals293.s19GcodoYZP((htVec9 + htVec10 + htVec11 + htVec12) * 0.25);
										femSolverModel_0.I16NWZjLyMo.Add(new FemModelIssue
										{
											ElementId = CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Id,
											Kind = "Sàn/Bản thang",
											Name = CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Name,
											Story = CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Story.ToString(),
											X = htVec13.X,
											Y = htVec13.Y,
											Z = htVec13.Z,
											Issue = FormattableString.Invariant($"Lưới sàn có ô suy biến tại ({htVec13.X:F2}, {htVec13.Y:F2}, {htVec13.Z:F2}) m: {ex.Message}.")
										});
									}
								}
							}
							bool_ = true;
						}
					}
					bool flag7 = false;
					if (!bool_ && list3.Count == 0 && list4.Count > 4)
					{
						foreach (FemSupport item4 in femSolverModel_0.Supports.Where((FemSupport s) => s.Kind == 0 && s.S16NStV6GDI.All((HtVec v) => Math.Abs((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[2])) < CS_0024_003C_003E8__locals293.TG5GTwsBgZV)))
						{
							if (P59N8nUXeaX(CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(item4.S16NStV6GDI[0]), list4, -0.05, bool_0: false))
							{
								flag7 = true;
								break;
							}
						}
						if (!flag7)
						{
							foreach (FemFrameLoad item5 in femSolverModel_0.Loads.Where((FemFrameLoad l) => l.lNJNSK8uVjR && CS_0024_003C_003E8__locals293.AD6GckImy3F(l.JndNSqJn3ot)))
							{
								if (P59N8nUXeaX(CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(item5.JndNSqJn3ot), list4, -0.05, bool_0: false))
								{
									flag7 = true;
									break;
								}
							}
						}
						if (!flag7)
						{
							foreach (FemMember member2 in femSolverModel_0.Members)
							{
								HtVec p3 = femSolverModel_0.Nodes[member2.p8INSwraEM3].P;
								HtVec p4 = femSolverModel_0.Nodes[member2.End].P;
								if (CS_0024_003C_003E8__locals293.bUKGcAmuu1A(p3, p4) && P59N8nUXeaX(CS_0024_003C_003E8__locals293.Py3Gc4kYU8C((p3 + p4) * 0.5), list4, -0.05, bool_0: false))
								{
									flag7 = true;
									break;
								}
							}
						}
					}
					if (!bool_ && !flag7 && list3.Count == 0 && list4.Count > 4)
					{
						_003C_003Ec__DisplayClass19_1 hhrGTFbskd3 = CS_0024_003C_003E8__locals293;
						double num18 = hhrGTFbskd3.GuoGTXkMLZI - hhrGTFbskd3.b59GT60mWZO;
						double num19 = hhrGTFbskd3.aKHGT0Y0shR - hhrGTFbskd3.mMdGTrAeCto;
						bool rabGTkRHdYR = list4.Any((HtVec htVec52) => !(Math.Abs(htVec52.X - hhrGTFbskd3.b59GT60mWZO) >= 0.08) && Math.Abs(htVec52.Y - hhrGTFbskd3.mMdGTrAeCto) < 0.08) && list4.Any((HtVec htVec52) => !(Math.Abs(htVec52.X - hhrGTFbskd3.GuoGTXkMLZI) >= 0.08) && Math.Abs(htVec52.Y - hhrGTFbskd3.mMdGTrAeCto) < 0.08) && list4.Any((HtVec htVec52) => htVec52.Y > hhrGTFbskd3.mMdGTrAeCto + 0.1);
						bool TkUGTAxdkja = list4.Any((HtVec htVec52) => !(Math.Abs(htVec52.X - hhrGTFbskd3.GuoGTXkMLZI) >= 0.08) && Math.Abs(htVec52.Y - hhrGTFbskd3.mMdGTrAeCto) < 0.08) && list4.Any((HtVec htVec52) => !(Math.Abs(htVec52.X - hhrGTFbskd3.GuoGTXkMLZI) >= 0.08) && Math.Abs(htVec52.Y - hhrGTFbskd3.aKHGT0Y0shR) < 0.08) && list4.Any((HtVec htVec52) => htVec52.X < hhrGTFbskd3.GuoGTXkMLZI - 0.1);
						bool flag8 = !rabGTkRHdYR && list4.Any((HtVec htVec52) => !(Math.Abs(htVec52.X - hhrGTFbskd3.b59GT60mWZO) >= 0.08) && Math.Abs(htVec52.Y - hhrGTFbskd3.aKHGT0Y0shR) < 0.08) && list4.Any((HtVec htVec52) => !(Math.Abs(htVec52.X - hhrGTFbskd3.GuoGTXkMLZI) >= 0.08) && Math.Abs(htVec52.Y - hhrGTFbskd3.aKHGT0Y0shR) < 0.08) && list4.Any((HtVec htVec52) => htVec52.Y < hhrGTFbskd3.aKHGT0Y0shR - 0.1);
						bool flag9 = !TkUGTAxdkja && list4.Any((HtVec htVec52) => !(Math.Abs(htVec52.X - hhrGTFbskd3.b59GT60mWZO) >= 0.08) && Math.Abs(htVec52.Y - hhrGTFbskd3.mMdGTrAeCto) < 0.08) && list4.Any((HtVec htVec52) => !(Math.Abs(htVec52.X - hhrGTFbskd3.b59GT60mWZO) >= 0.08) && Math.Abs(htVec52.Y - hhrGTFbskd3.aKHGT0Y0shR) < 0.08) && list4.Any((HtVec htVec52) => htVec52.X > hhrGTFbskd3.b59GT60mWZO + 0.1);
						if (!(rabGTkRHdYR | flag8))
						{
							if (TkUGTAxdkja | flag9)
							{
								double num20 = ((!TkUGTAxdkja) ? hhrGTFbskd3.b59GT60mWZO : hhrGTFbskd3.GuoGTXkMLZI);
								qj3GTdgcX2F = (from htVec52 in list4
									where TkUGTAxdkja ? (htVec52.X < hhrGTFbskd3.GuoGTXkMLZI - 0.05) : (htVec52.X > hhrGTFbskd3.b59GT60mWZO + 0.05)
									orderby htVec52.Y
									select htVec52).ToList();
								double num21 = ((qj3GTdgcX2F.Count < 2) ? 0.0 : (qj3GTdgcX2F.Max((HtVec htVec52) => htVec52.X) - qj3GTdgcX2F.Min((HtVec htVec52) => htVec52.X)));
								if (qj3GTdgcX2F.Count >= 2 && num21 > 0.05)
								{
									int num22 = Math.Max(Math.Max(qj3GTdgcX2F.Count - 1, 12), (int)Math.Round(num19 / Math.Min(femSolverModel_0.MeshSize, 0.35)));
									double num23 = num19 / (double)num22;
									double num24 = 0.0;
									for (int num25 = 0; num25 <= num22; num25++)
									{
										num24 += Math.Abs(num20 - kjaN8TPD9qT(hhrGTFbskd3.mMdGTrAeCto + (double)num25 * num23));
									}
									num24 /= (double)(num22 + 1);
									int num26 = Math.Max(1, (int)Math.Round(num24 / femSolverModel_0.MeshSize));
									HtVec[,] array4 = new HtVec[num26 + 1, num22 + 1];
									for (int num27 = 0; num27 <= num22; num27++)
									{
										double num28 = hhrGTFbskd3.mMdGTrAeCto + (double)num27 * num23;
										double num29 = kjaN8TPD9qT(num28);
										for (int num30 = 0; num30 <= num26; num30++)
										{
											double num31 = (double)num30 / (double)num26;
											array4[num30, num27] = new HtVec(num20 + num31 * (num29 - num20), num28);
										}
									}
									for (int num32 = 0; num32 < num26; num32++)
									{
										for (int num33 = 0; num33 < num22; num33++)
										{
											HtVec htVec14 = array4[num32, num33];
											HtVec htVec15 = array4[num32 + 1, num33];
											HtVec htVec16 = array4[num32 + 1, num33 + 1];
											HtVec htVec17 = array4[num32, num33 + 1];
											HtVec[] array5 = new HtVec[4] { htVec14, htVec15, htVec16, htVec17 };
											if (!(Area(array5) >= 0.0))
											{
												Array.Reverse(array5);
											}
											HtVec[] source2 = array5.Select((HtVec v) => hhrGTFbskd3.lITGTGePfIk + hhrGTFbskd3.FrOGTh536Go[0] * v.X + hhrGTFbskd3.FrOGTh536Go[1] * v.Y).ToArray();
											try
											{
												int[] array6 = source2.Select((HtVec q) => femSolverModel_0.AddNode(q)).ToArray();
												if (array6.Distinct().Count() == 4)
												{
													list.Add(FemElementFactory.Shell(femSolverModel_0, hhrGTFbskd3.Ex4GTBl1soW, array6, hhrGTFbskd3.FrOGTh536Go));
													num2 += Math.Abs(Area(array5));
												}
											}
											catch
											{
											}
										}
									}
									bool_ = true;
								}
							}
						}
						else
						{
							double num34 = ((!rabGTkRHdYR) ? hhrGTFbskd3.aKHGT0Y0shR : hhrGTFbskd3.mMdGTrAeCto);
							LyoGTYIWe8D = (from htVec52 in list4
								where rabGTkRHdYR ? (htVec52.Y > hhrGTFbskd3.mMdGTrAeCto + 0.05) : (htVec52.Y < hhrGTFbskd3.aKHGT0Y0shR - 0.05)
								orderby htVec52.X
								select htVec52).ToList();
							double num35 = ((LyoGTYIWe8D.Count < 2) ? 0.0 : (LyoGTYIWe8D.Max((HtVec htVec52) => htVec52.Y) - LyoGTYIWe8D.Min((HtVec htVec52) => htVec52.Y)));
							if (LyoGTYIWe8D.Count >= 2 && num35 > 0.05)
							{
								int num36 = Math.Max(Math.Max(LyoGTYIWe8D.Count - 1, 12), (int)Math.Round(num18 / Math.Min(femSolverModel_0.MeshSize, 0.35)));
								double num37 = num18 / (double)num36;
								double num38 = 0.0;
								for (int num39 = 0; num39 <= num36; num39++)
								{
									num38 += Math.Abs(zNwN8cWeC4l(hhrGTFbskd3.b59GT60mWZO + (double)num39 * num37) - num34);
								}
								num38 /= (double)(num36 + 1);
								int num40 = Math.Max(1, (int)Math.Round(num38 / femSolverModel_0.MeshSize));
								HtVec[,] array7 = new HtVec[num36 + 1, num40 + 1];
								for (int num41 = 0; num41 <= num36; num41++)
								{
									double num42 = hhrGTFbskd3.b59GT60mWZO + (double)num41 * num37;
									double num43 = zNwN8cWeC4l(num42);
									for (int num44 = 0; num44 <= num40; num44++)
									{
										double num45 = (double)num44 / (double)num40;
										array7[num41, num44] = new HtVec(num42, num34 + num45 * (num43 - num34));
									}
								}
								for (int num46 = 0; num46 < num36; num46++)
								{
									for (int num47 = 0; num47 < num40; num47++)
									{
										HtVec htVec18 = array7[num46, num47];
										HtVec htVec19 = array7[num46 + 1, num47];
										HtVec htVec20 = array7[num46 + 1, num47 + 1];
										HtVec htVec21 = array7[num46, num47 + 1];
										HtVec[] array8 = new HtVec[4] { htVec18, htVec19, htVec20, htVec21 };
										if (!(Area(array8) >= 0.0))
										{
											Array.Reverse(array8);
										}
										HtVec[] source3 = array8.Select((HtVec v) => hhrGTFbskd3.lITGTGePfIk + hhrGTFbskd3.FrOGTh536Go[0] * v.X + hhrGTFbskd3.FrOGTh536Go[1] * v.Y).ToArray();
										try
										{
											int[] array9 = source3.Select((HtVec q) => femSolverModel_0.AddNode(q)).ToArray();
											if (array9.Distinct().Count() == 4)
											{
												list.Add(FemElementFactory.Shell(femSolverModel_0, hhrGTFbskd3.Ex4GTBl1soW, array9, hhrGTFbskd3.FrOGTh536Go));
												num2 += Math.Abs(Area(array8));
											}
										}
										catch
										{
										}
									}
								}
								bool_ = true;
							}
						}
					}
					if (!bool_)
					{
						List<List<HtVec>> list6 = (from h in list3
							select R3vN8HHNPPu(h, 0.02) into h
							where Math.Abs(Area(h)) > 0.0001
							select h).ToList();
						bool flag10 = true;
						for (int num48 = 0; num48 < list4.Count; num48++)
						{
							HtVec htVec22 = list4[(num48 + 1) % list4.Count] - list4[num48];
							if (!(htVec22.Length <= 0.02))
							{
								HtVec htVec23 = htVec22 / htVec22.Length;
								if (Math.Min(Math.Abs(htVec23.X), Math.Abs(htVec23.Y)) > 0.05)
								{
									flag10 = false;
									break;
								}
							}
						}
						if (flag10)
						{
							foreach (List<HtVec> item6 in list6)
							{
								for (int num49 = 0; num49 < item6.Count; num49++)
								{
									HtVec htVec24 = item6[(num49 + 1) % item6.Count] - item6[num49];
									if (!(htVec24.Length <= 0.02))
									{
										HtVec htVec25 = htVec24 / htVec24.Length;
										if (Math.Min(Math.Abs(htVec25.X), Math.Abs(htVec25.Y)) > 0.05)
										{
											flag10 = false;
											break;
										}
									}
								}
								if (!flag10)
								{
									break;
								}
							}
						}
						if (flag10)
						{
							foreach (FemMember member3 in femSolverModel_0.Members)
							{
								HtVec p5 = femSolverModel_0.Nodes[member3.p8INSwraEM3].P;
								HtVec p6 = femSolverModel_0.Nodes[member3.End].P;
								if (!CS_0024_003C_003E8__locals293.bUKGcAmuu1A(p5, p6))
								{
									continue;
								}
								HtVec htVec26 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(p5);
								HtVec htVec27 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(p6);
								double num50 = Math.Min(htVec26.X, htVec27.X);
								double num51 = Math.Max(htVec26.X, htVec27.X);
								double num52 = Math.Min(htVec26.Y, htVec27.Y);
								double num53 = Math.Max(htVec26.Y, htVec27.Y);
								if (!(num51 >= CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002) || !(num50 <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002) || !(num53 >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002) || !(num52 <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002))
								{
									continue;
								}
								HtVec htVec28 = htVec27 - htVec26;
								if (htVec28.Length > 0.02)
								{
									HtVec htVec29 = htVec28 / htVec28.Length;
									if (!(Math.Min(Math.Abs(htVec29.X), Math.Abs(htVec29.Y)) <= 0.05))
									{
										flag10 = false;
										break;
									}
								}
							}
						}
						if (flag10 && femSolverModel_0.xOtNWJtpdEW)
						{
							List<double> list7 = new List<double> { CS_0024_003C_003E8__locals293.b59GT60mWZO, CS_0024_003C_003E8__locals293.GuoGTXkMLZI };
							List<double> list8 = new List<double> { CS_0024_003C_003E8__locals293.mMdGTrAeCto, CS_0024_003C_003E8__locals293.aKHGT0Y0shR };
							foreach (HtVec item7 in list4)
							{
								list7.Add(item7.X);
								list8.Add(item7.Y);
							}
							foreach (List<HtVec> item8 in list6)
							{
								foreach (HtVec item9 in item8)
								{
									list7.Add(item9.X);
									list8.Add(item9.Y);
								}
							}
							if (femSolverModel_0.JcoNWGHutyX && !femSolverModel_0.MeshMethod.Equals("Coons", StringComparison.OrdinalIgnoreCase))
							{
								foreach (FemPanel item10 in femSolverModel_0.Panels.Where((FemPanel femPanel2) => femPanel2 != CS_0024_003C_003E8__locals293.Ex4GTBl1soW && femPanel2.Uq3NS2pXvGq.All((HtVec v) => Math.Abs((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[2])) < CS_0024_003C_003E8__locals293.TG5GTwsBgZV)))
								{
									foreach (HtVec item11 in item10.Uq3NS2pXvGq)
									{
										HtVec htVec30 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(item11);
										if (htVec30.X >= CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002 && htVec30.X <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002)
										{
											list7.Add(htVec30.X);
										}
										if (htVec30.Y >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002 && htVec30.Y <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002)
										{
											list8.Add(htVec30.Y);
										}
									}
									foreach (List<HtVec> item12 in item10.Ux9NSfne4ph)
									{
										foreach (HtVec item13 in item12)
										{
											HtVec htVec31 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(item13);
											if (htVec31.X >= CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002 && htVec31.X <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002)
											{
												list7.Add(htVec31.X);
											}
											if (htVec31.Y >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002 && htVec31.Y <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002)
											{
												list8.Add(htVec31.Y);
											}
										}
									}
								}
							}
							if (femSolverModel_0.VIDNWDrFbFJ && !femSolverModel_0.MeshMethod.Equals("Coons", StringComparison.OrdinalIgnoreCase))
							{
								foreach (FemMember member4 in femSolverModel_0.Members)
								{
									HtVec p7 = femSolverModel_0.Nodes[member4.p8INSwraEM3].P;
									HtVec p8 = femSolverModel_0.Nodes[member4.End].P;
									if (!CS_0024_003C_003E8__locals293.bUKGcAmuu1A(p7, p8))
									{
										continue;
									}
									HtVec htVec32 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(p7);
									HtVec htVec33 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(p8);
									double num54 = Math.Min(htVec32.X, htVec33.X);
									double num55 = Math.Max(htVec32.X, htVec33.X);
									double num56 = Math.Min(htVec32.Y, htVec33.Y);
									double num57 = Math.Max(htVec32.Y, htVec33.Y);
									if ((num55 < CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002 || !(num54 <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002) || !(num57 >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002) || num56 > CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002) && !femSolverModel_0.JcoNWGHutyX)
									{
										continue;
									}
									HtVec htVec34 = htVec33 - htVec32;
									if (!(htVec34.Length > 0.02))
									{
										continue;
									}
									HtVec htVec35 = htVec34 / htVec34.Length;
									if (Math.Abs(htVec35.Y) > 0.05)
									{
										if (Math.Abs(htVec35.X) > 0.05)
										{
											if (num55 >= CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002 && num54 <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002 && num57 >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002 && num56 <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002)
											{
												list7.Add(htVec32.X);
												list7.Add(htVec33.X);
												list8.Add(htVec32.Y);
												list8.Add(htVec33.Y);
											}
											continue;
										}
										double num58 = (htVec32.X + htVec33.X) * 0.5;
										if (!(num58 < CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002) && num58 <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002)
										{
											list7.Add(num58);
										}
										if (!(htVec32.Y < CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002) && htVec32.Y <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002)
										{
											list8.Add(htVec32.Y);
										}
										if (htVec33.Y >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002 && htVec33.Y <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002)
										{
											list8.Add(htVec33.Y);
										}
									}
									else
									{
										double num59 = (htVec32.Y + htVec33.Y) * 0.5;
										if (!(num59 < CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002) && num59 <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002)
										{
											list8.Add(num59);
										}
										if (!(htVec32.X < CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002) && htVec32.X <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002)
										{
											list7.Add(htVec32.X);
										}
										if (htVec33.X >= CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002 && htVec33.X <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002)
										{
											list7.Add(htVec33.X);
										}
									}
								}
								foreach (FemSupport item14 in femSolverModel_0.Supports.Where((FemSupport s) => s.Kind == 0 && s.S16NStV6GDI.All((HtVec v) => Math.Abs((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[2])) < CS_0024_003C_003E8__locals293.TG5GTwsBgZV)))
								{
									HtVec htVec36 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(item14.S16NStV6GDI[0]);
									if (htVec36.X >= CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002 && htVec36.X <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002)
									{
										list7.Add(htVec36.X);
									}
									if (htVec36.Y >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002 && htVec36.Y <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002)
									{
										list8.Add(htVec36.Y);
									}
								}
							}
							foreach (FemFrameLoad item15 in femSolverModel_0.Loads.Where((FemFrameLoad l) => CS_0024_003C_003E8__locals293.AD6GckImy3F(l.JndNSqJn3ot)))
							{
								HtVec htVec37 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(item15.JndNSqJn3ot);
								if (htVec37.X >= CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002 && htVec37.X <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002 && htVec37.Y >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002 && htVec37.Y <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002)
								{
									list7.Add(htVec37.X);
									list8.Add(htVec37.Y);
								}
								if (!item15.lNJNSK8uVjR && CS_0024_003C_003E8__locals293.AD6GckImy3F(item15.End))
								{
									HtVec htVec38 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(item15.End);
									if (htVec38.X >= CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002 && htVec38.X <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002 && htVec38.Y >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002 && htVec38.Y <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002)
									{
										list7.Add(htVec38.X);
										list8.Add(htVec38.Y);
									}
								}
							}
							foreach (FemPanelLoad item16 in femSolverModel_0.matNWcob2df.Where((FemPanelLoad femPanelLoad) => femPanelLoad.DvKNSk3UHtR.Count > 0 && femPanelLoad.DvKNSk3UHtR.All((HtVec v) => Math.Abs((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[2])) < CS_0024_003C_003E8__locals293.TG5GTwsBgZV)))
							{
								List<HtVec> list9 = item16.DvKNSk3UHtR.Select((HtVec v) => new HtVec((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[0]), (v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[1]))).ToList();
								if (!list9.Any((HtVec htVec52) => !(htVec52.X < CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002) && htVec52.X <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002 && htVec52.Y >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002 && htVec52.Y <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002))
								{
									continue;
								}
								foreach (HtVec item17 in list9)
								{
									list7.Add(item17.X);
									list8.Add(item17.Y);
								}
							}
							list7.Sort();
							list8.Sort();
							double num60 = Math.Max(0.08, femSolverModel_0.MeshSize * 0.4);
							List<double> list10 = new List<double>();
							foreach (double item18 in list7)
							{
								if (!(item18 < CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002) && !(item18 > CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002) && (list10.Count == 0 || Math.Abs(item18 - list10.Last()) > num60))
								{
									list10.Add(item18);
								}
							}
							List<double> list11 = new List<double>();
							foreach (double item19 in list8)
							{
								if (!(item19 < CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002) && !(item19 > CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002) && (list11.Count == 0 || Math.Abs(item19 - list11.Last()) > num60))
								{
									list11.Add(item19);
								}
							}
							if (list10.Count == 0)
							{
								list10.Add(CS_0024_003C_003E8__locals293.b59GT60mWZO);
							}
							if (Math.Abs(list10[0] - CS_0024_003C_003E8__locals293.b59GT60mWZO) > num60)
							{
								if (!(list10[0] <= CS_0024_003C_003E8__locals293.b59GT60mWZO))
								{
									list10.Insert(0, CS_0024_003C_003E8__locals293.b59GT60mWZO);
								}
							}
							else
							{
								list10[0] = CS_0024_003C_003E8__locals293.b59GT60mWZO;
							}
							if (list10.Count <= 1 || !(Math.Abs(list10.Last() - CS_0024_003C_003E8__locals293.GuoGTXkMLZI) <= num60))
							{
								if (!(list10.Last() >= CS_0024_003C_003E8__locals293.GuoGTXkMLZI - 0.002))
								{
									list10.Add(CS_0024_003C_003E8__locals293.GuoGTXkMLZI);
								}
							}
							else
							{
								list10[list10.Count - 1] = CS_0024_003C_003E8__locals293.GuoGTXkMLZI;
							}
							if (list11.Count == 0)
							{
								list11.Add(CS_0024_003C_003E8__locals293.mMdGTrAeCto);
							}
							if (Math.Abs(list11[0] - CS_0024_003C_003E8__locals293.mMdGTrAeCto) > num60)
							{
								if (!(list11[0] <= CS_0024_003C_003E8__locals293.mMdGTrAeCto))
								{
									list11.Insert(0, CS_0024_003C_003E8__locals293.mMdGTrAeCto);
								}
							}
							else
							{
								list11[0] = CS_0024_003C_003E8__locals293.mMdGTrAeCto;
							}
							if (list11.Count <= 1 || !(Math.Abs(list11.Last() - CS_0024_003C_003E8__locals293.aKHGT0Y0shR) <= num60))
							{
								if (!(list11.Last() >= CS_0024_003C_003E8__locals293.aKHGT0Y0shR - 0.002))
								{
									list11.Add(CS_0024_003C_003E8__locals293.aKHGT0Y0shR);
								}
							}
							else
							{
								list11[list11.Count - 1] = CS_0024_003C_003E8__locals293.aKHGT0Y0shR;
							}
							List<double> list12 = new List<double>();
							for (int num61 = 0; num61 < list10.Count - 1; num61++)
							{
								double num62 = list10[num61];
								double num63 = list10[num61 + 1] - num62;
								if (num63 > num60 * 0.5)
								{
									int num64 = Math.Max(1, (int)Math.Round(num63 / femSolverModel_0.MeshSize));
									double num65 = num63 / (double)num64;
									for (int num66 = 0; num66 < num64; num66++)
									{
										list12.Add(num62 + (double)num66 * num65);
									}
								}
							}
							list12.Add(list10.Last());
							List<double> list13 = new List<double>();
							for (int num67 = 0; num67 < list11.Count - 1; num67++)
							{
								double num68 = list11[num67];
								double num69 = list11[num67 + 1] - num68;
								if (num69 > num60 * 0.5)
								{
									int num70 = Math.Max(1, (int)Math.Round(num69 / femSolverModel_0.MeshSize));
									double num71 = num69 / (double)num70;
									for (int num72 = 0; num72 < num70; num72++)
									{
										list13.Add(num68 + (double)num72 * num71);
									}
								}
							}
							list13.Add(list11.Last());
							if ((list12.Count - 1) * (list13.Count - 1) <= 25000)
							{
								int num73 = 0;
								for (int num74 = 0; num74 < list12.Count - 1; num74++)
								{
									double num75 = list12[num74];
									double num76 = list12[num74 + 1];
									if (!(num76 - num75 > 0.002))
									{
										continue;
									}
									for (int num77 = 0; num77 < list13.Count - 1; num77++)
									{
										_003C_003Ec__DisplayClass19_1 SnGG3VPi1sY = CS_0024_003C_003E8__locals293;
										double num78 = list13[num77];
										double num79 = list13[num77 + 1];
										if (!(num79 - num78 > 0.002))
										{
											continue;
										}
										HtVec abkGTzONZHE = new HtVec((num75 + num76) * 0.5, (num78 + num79) * 0.5);
										if (!P59N8nUXeaX(abkGTzONZHE, list2, 0.0001) || list6.Any((List<HtVec> h) => P59N8nUXeaX(abkGTzONZHE, h, 0.0001)))
										{
											continue;
										}
										bool flag11 = false;
										foreach (FemPanel item20 in femSolverModel_0.Panels.Where((FemPanel femPanel2) => femPanel2 != SnGG3VPi1sY.Ex4GTBl1soW && femPanel2.Uq3NS2pXvGq.All((HtVec v) => Math.Abs((v - SnGG3VPi1sY.lITGTGePfIk).Dot(SnGG3VPi1sY.FrOGTh536Go[2])) < SnGG3VPi1sY.TG5GTwsBgZV)))
										{
											if (P59N8nUXeaX(abkGTzONZHE, item20.Uq3NS2pXvGq.Select((HtVec v) => new HtVec((v - SnGG3VPi1sY.lITGTGePfIk).Dot(SnGG3VPi1sY.FrOGTh536Go[0]), (v - SnGG3VPi1sY.lITGTGePfIk).Dot(SnGG3VPi1sY.FrOGTh536Go[1]))).ToList(), 1E-10, bool_0: false) && !item20.Ux9NSfne4ph.Any((List<HtVec> h) => P59N8nUXeaX(abkGTzONZHE, h.Select((HtVec v) => new HtVec((v - SnGG3VPi1sY.lITGTGePfIk).Dot(SnGG3VPi1sY.FrOGTh536Go[0]), (v - SnGG3VPi1sY.lITGTGePfIk).Dot(SnGG3VPi1sY.FrOGTh536Go[1]))).ToList(), 1E-10)) && item20.Id < SnGG3VPi1sY.Ex4GTBl1soW.Id)
											{
												flag11 = true;
												break;
											}
										}
										if (flag11)
										{
											continue;
										}
										HtVec[] source4 = new HtVec[4]
										{
											new HtVec(num75, num78),
											new HtVec(num76, num78),
											new HtVec(num76, num79),
											new HtVec(num75, num79)
										}.Select((HtVec v) => SnGG3VPi1sY.lITGTGePfIk + SnGG3VPi1sY.FrOGTh536Go[0] * v.X + SnGG3VPi1sY.FrOGTh536Go[1] * v.Y).ToArray();
										try
										{
											int[] array10 = source4.Select((HtVec q) => femSolverModel_0.AddNode(q)).ToArray();
											if (array10.Distinct().Count() == 4)
											{
												list.Add(FemElementFactory.Shell(femSolverModel_0, SnGG3VPi1sY.Ex4GTBl1soW, array10, SnGG3VPi1sY.FrOGTh536Go));
												num2 += (num76 - num75) * (num79 - num78);
												num73++;
											}
										}
										catch (InvalidOperationException ex2)
										{
											HtVec htVec39 = SnGG3VPi1sY.s19GcodoYZP(abkGTzONZHE);
											femSolverModel_0.I16NWZjLyMo.Add(new FemModelIssue
											{
												ElementId = SnGG3VPi1sY.Ex4GTBl1soW.Id,
												Kind = "Sàn/Bản thang",
												Name = SnGG3VPi1sY.Ex4GTBl1soW.Name,
												Story = SnGG3VPi1sY.Ex4GTBl1soW.Story.ToString(),
												X = htVec39.X,
												Y = htVec39.Y,
												Z = htVec39.Z,
												Issue = FormattableString.Invariant($"Lưới sàn có ô suy biến tại ({htVec39.X:F2}, {htVec39.Y:F2}, {htVec39.Z:F2}) m: {ex2.Message}. Đã tự động bỏ qua ô này.")
											});
										}
									}
								}
								if (num73 > 0)
								{
									bool_ = true;
								}
							}
						}
					}
					if (!bool_)
					{
						NMQG3s3wpYl = new List<(HtVec, HtVec)>();
						eHdG3UDajHF = new HashSet<string>();
						YmQG3HTDRLw = Math.Max(0.002, 0.005);
						t1HN8ZqBCiI(list2);
						foreach (List<HtVec> item21 in list3)
						{
							t1HN8ZqBCiI(item21);
						}
						foreach (FemPanelLoad item22 in femSolverModel_0.matNWcob2df.Where((FemPanelLoad femPanelLoad) => femPanelLoad.DvKNSk3UHtR.Count > 0 && femPanelLoad.DvKNSk3UHtR.All((HtVec v) => Math.Abs((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[2])) < CS_0024_003C_003E8__locals293.TG5GTwsBgZV)))
						{
							List<HtVec> list14 = item22.DvKNSk3UHtR.Select((HtVec v) => new HtVec((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[0]), (v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[1]))).ToList();
							if (!list14.Any((HtVec htVec52) => !(htVec52.X < CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002) && htVec52.X <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002 && htVec52.Y >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002 && htVec52.Y <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002))
							{
								continue;
							}
							t1HN8ZqBCiI(list14);
							foreach (List<HtVec> item23 in item22.jqrNSAuhW2D)
							{
								t1HN8ZqBCiI(item23.Select((HtVec v) => new HtVec((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[0]), (v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[1]))).ToList());
							}
						}
						foreach (FemSupport item24 in femSolverModel_0.Supports.Where((FemSupport s) => s.S16NStV6GDI.All((HtVec v) => Math.Abs((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[2])) < CS_0024_003C_003E8__locals293.TG5GTwsBgZV)))
						{
							List<HtVec> list15 = item24.S16NStV6GDI.Select((HtVec v) => new HtVec((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[0]), (v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[1]))).ToList();
							if (!list15.Any((HtVec htVec52) => !(htVec52.X < CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002) && htVec52.X <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002 && htVec52.Y >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002 && htVec52.Y <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002))
							{
								continue;
							}
							if (item24.Kind == 2)
							{
								t1HN8ZqBCiI(list15);
							}
							if (item24.Kind == 1)
							{
								for (int num80 = 0; num80 < list15.Count - 1; num80++)
								{
									TjtN83jCN8h(list15[num80], list15[num80 + 1]);
								}
							}
						}
						foreach (FemMember member5 in femSolverModel_0.Members)
						{
							HtVec p9 = femSolverModel_0.Nodes[member5.p8INSwraEM3].P;
							HtVec p10 = femSolverModel_0.Nodes[member5.End].P;
							if (!CS_0024_003C_003E8__locals293.bUKGcAmuu1A(p9, p10))
							{
								continue;
							}
							HtVec htVec40 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(p9);
							HtVec htVec41 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(p10);
							double num81 = Math.Min(htVec40.X, htVec41.X);
							double num82 = Math.Max(htVec40.X, htVec41.X);
							double num83 = Math.Min(htVec40.Y, htVec41.Y);
							double num84 = Math.Max(htVec40.Y, htVec41.Y);
							if (num82 >= CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002 && num81 <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002 && num84 >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002 && num83 <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002)
							{
								HtVec htVec_3 = (htVec40 + htVec41) * 0.5;
								if (P59N8nUXeaX(htVec_3, list4, 0.0001, bool_0: false) && LMAN8UG0dKm(htVec_3, list4) > 0.15)
								{
									TjtN83jCN8h(htVec40, htVec41);
								}
							}
						}
						foreach (FemFrameLoad item25 in femSolverModel_0.Loads.Where((FemFrameLoad l) => !l.lNJNSK8uVjR && CS_0024_003C_003E8__locals293.AD6GckImy3F(l.JndNSqJn3ot) && CS_0024_003C_003E8__locals293.AD6GckImy3F(l.End)))
						{
							HtVec htVec42 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(item25.JndNSqJn3ot);
							HtVec htVec43 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(item25.End);
							if (Math.Max(htVec42.X, htVec43.X) >= CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002 && Math.Min(htVec42.X, htVec43.X) <= CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002 && Math.Max(htVec42.Y, htVec43.Y) >= CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002 && Math.Min(htVec42.Y, htVec43.Y) <= CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002)
							{
								HtVec htVec_4 = (htVec42 + htVec43) * 0.5;
								if (P59N8nUXeaX(htVec_4, list4, 0.0001, bool_0: false) && LMAN8UG0dKm(htVec_4, list4) > 0.15)
								{
									TjtN83jCN8h(htVec42, htVec43);
								}
							}
						}
						List<double> list16 = new List<double> { CS_0024_003C_003E8__locals293.b59GT60mWZO, CS_0024_003C_003E8__locals293.GuoGTXkMLZI };
						List<double> list17 = new List<double> { CS_0024_003C_003E8__locals293.mMdGTrAeCto, CS_0024_003C_003E8__locals293.aKHGT0Y0shR };
						foreach (var item26 in NMQG3s3wpYl)
						{
							HtVec htVec44 = (item26.Item2 - item26.Item1).Unit();
							if (Math.Abs(htVec44.X) >= 0.015)
							{
								if (Math.Abs(htVec44.Y) >= 0.015)
								{
									if (!(item26.Item1.X <= CS_0024_003C_003E8__locals293.b59GT60mWZO + 0.002) && item26.Item1.X < CS_0024_003C_003E8__locals293.GuoGTXkMLZI - 0.002)
									{
										list16.Add(item26.Item1.X);
									}
									if (!(item26.Item2.X <= CS_0024_003C_003E8__locals293.b59GT60mWZO + 0.002) && item26.Item2.X < CS_0024_003C_003E8__locals293.GuoGTXkMLZI - 0.002)
									{
										list16.Add(item26.Item2.X);
									}
									if (!(item26.Item1.Y <= CS_0024_003C_003E8__locals293.mMdGTrAeCto + 0.002) && item26.Item1.Y < CS_0024_003C_003E8__locals293.aKHGT0Y0shR - 0.002)
									{
										list17.Add(item26.Item1.Y);
									}
									if (item26.Item2.Y > CS_0024_003C_003E8__locals293.mMdGTrAeCto + 0.002 && item26.Item2.Y < CS_0024_003C_003E8__locals293.aKHGT0Y0shR - 0.002)
									{
										list17.Add(item26.Item2.Y);
									}
								}
								else
								{
									double y = item26.Item1.Y;
									if (y > CS_0024_003C_003E8__locals293.mMdGTrAeCto + 0.002 && y < CS_0024_003C_003E8__locals293.aKHGT0Y0shR - 0.002)
									{
										list17.Add(y);
									}
								}
							}
							else
							{
								double x = item26.Item1.X;
								if (x > CS_0024_003C_003E8__locals293.b59GT60mWZO + 0.002 && x < CS_0024_003C_003E8__locals293.GuoGTXkMLZI - 0.002)
								{
									list16.Add(x);
								}
							}
						}
						if (femSolverModel_0.xOtNWJtpdEW || femSolverModel_0.JcoNWGHutyX)
						{
							foreach (FemSupport item27 in femSolverModel_0.Supports.Where((FemSupport s) => s.Kind == 0 && s.S16NStV6GDI.All((HtVec v) => Math.Abs((v - CS_0024_003C_003E8__locals293.lITGTGePfIk).Dot(CS_0024_003C_003E8__locals293.FrOGTh536Go[2])) < CS_0024_003C_003E8__locals293.TG5GTwsBgZV)))
							{
								HtVec htVec_5 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(item27.S16NStV6GDI[0]);
								if (htVec_5.X > CS_0024_003C_003E8__locals293.b59GT60mWZO + 0.002 && htVec_5.X < CS_0024_003C_003E8__locals293.GuoGTXkMLZI - 0.002 && htVec_5.Y > CS_0024_003C_003E8__locals293.mMdGTrAeCto + 0.002 && htVec_5.Y < CS_0024_003C_003E8__locals293.aKHGT0Y0shR - 0.002 && P59N8nUXeaX(htVec_5, list4, 0.0001, bool_0: false) && LMAN8UG0dKm(htVec_5, list4) > 0.2)
								{
									list16.Add(htVec_5.X);
									list17.Add(htVec_5.Y);
								}
							}
							foreach (FemFrameLoad item28 in femSolverModel_0.Loads.Where((FemFrameLoad l) => l.lNJNSK8uVjR && CS_0024_003C_003E8__locals293.AD6GckImy3F(l.JndNSqJn3ot)))
							{
								HtVec htVec_6 = CS_0024_003C_003E8__locals293.Py3Gc4kYU8C(item28.JndNSqJn3ot);
								if (htVec_6.X > CS_0024_003C_003E8__locals293.b59GT60mWZO + 0.002 && htVec_6.X < CS_0024_003C_003E8__locals293.GuoGTXkMLZI - 0.002 && htVec_6.Y > CS_0024_003C_003E8__locals293.mMdGTrAeCto + 0.002 && htVec_6.Y < CS_0024_003C_003E8__locals293.aKHGT0Y0shR - 0.002 && P59N8nUXeaX(htVec_6, list4, 0.0001, bool_0: false) && LMAN8UG0dKm(htVec_6, list4) > 0.2)
								{
									list16.Add(htVec_6.X);
									list17.Add(htVec_6.Y);
								}
							}
						}
						list16.Sort();
						list17.Sort();
						double num85 = Math.Max(0.3, femSolverModel_0.MeshSize * 0.45);
						List<double> list18 = new List<double>();
						foreach (double item29 in list16)
						{
							if (!(item29 < CS_0024_003C_003E8__locals293.b59GT60mWZO - 0.002) && !(item29 > CS_0024_003C_003E8__locals293.GuoGTXkMLZI + 0.002) && (list18.Count == 0 || Math.Abs(item29 - list18.Last()) > num85))
							{
								list18.Add(item29);
							}
						}
						List<double> list19 = new List<double>();
						foreach (double item30 in list17)
						{
							if (!(item30 < CS_0024_003C_003E8__locals293.mMdGTrAeCto - 0.002) && !(item30 > CS_0024_003C_003E8__locals293.aKHGT0Y0shR + 0.002) && (list19.Count == 0 || Math.Abs(item30 - list19.Last()) > num85))
							{
								list19.Add(item30);
							}
						}
						if (list18.Count == 0)
						{
							list18.Add(CS_0024_003C_003E8__locals293.b59GT60mWZO);
						}
						if (Math.Abs(list18[0] - CS_0024_003C_003E8__locals293.b59GT60mWZO) > num85)
						{
							if (!(list18[0] <= CS_0024_003C_003E8__locals293.b59GT60mWZO))
							{
								list18.Insert(0, CS_0024_003C_003E8__locals293.b59GT60mWZO);
							}
						}
						else
						{
							list18[0] = CS_0024_003C_003E8__locals293.b59GT60mWZO;
						}
						if (list18.Count <= 1 || !(Math.Abs(list18.Last() - CS_0024_003C_003E8__locals293.GuoGTXkMLZI) <= num85))
						{
							if (!(list18.Last() >= CS_0024_003C_003E8__locals293.GuoGTXkMLZI - 0.002))
							{
								list18.Add(CS_0024_003C_003E8__locals293.GuoGTXkMLZI);
							}
						}
						else
						{
							list18[list18.Count - 1] = CS_0024_003C_003E8__locals293.GuoGTXkMLZI;
						}
						if (list19.Count == 0)
						{
							list19.Add(CS_0024_003C_003E8__locals293.mMdGTrAeCto);
						}
						if (Math.Abs(list19[0] - CS_0024_003C_003E8__locals293.mMdGTrAeCto) > num85)
						{
							if (!(list19[0] <= CS_0024_003C_003E8__locals293.mMdGTrAeCto))
							{
								list19.Insert(0, CS_0024_003C_003E8__locals293.mMdGTrAeCto);
							}
						}
						else
						{
							list19[0] = CS_0024_003C_003E8__locals293.mMdGTrAeCto;
						}
						if (list19.Count <= 1 || !(Math.Abs(list19.Last() - CS_0024_003C_003E8__locals293.aKHGT0Y0shR) <= num85))
						{
							if (!(list19.Last() >= CS_0024_003C_003E8__locals293.aKHGT0Y0shR - 0.002))
							{
								list19.Add(CS_0024_003C_003E8__locals293.aKHGT0Y0shR);
							}
						}
						else
						{
							list19[list19.Count - 1] = CS_0024_003C_003E8__locals293.aKHGT0Y0shR;
						}
						for (int num86 = 0; num86 < list18.Count - 1; num86++)
						{
							double num87 = list18[num86];
							double num88 = list18[num86 + 1] - num87;
							if (num88 > num85 * 0.5)
							{
								if (num86 > 0 && num87 > CS_0024_003C_003E8__locals293.b59GT60mWZO + 0.002 && num87 < CS_0024_003C_003E8__locals293.GuoGTXkMLZI - 0.002)
								{
									TjtN83jCN8h(new HtVec(num87, CS_0024_003C_003E8__locals293.mMdGTrAeCto), new HtVec(num87, CS_0024_003C_003E8__locals293.aKHGT0Y0shR));
								}
								int num89 = Math.Max(1, (int)Math.Round(num88 / femSolverModel_0.MeshSize));
								double num90 = num88 / (double)num89;
								for (int num91 = 1; num91 < num89; num91++)
								{
									TjtN83jCN8h(new HtVec(num87 + (double)num91 * num90, CS_0024_003C_003E8__locals293.mMdGTrAeCto), new HtVec(num87 + (double)num91 * num90, CS_0024_003C_003E8__locals293.aKHGT0Y0shR));
								}
							}
						}
						for (int num92 = 0; num92 < list19.Count - 1; num92++)
						{
							double num93 = list19[num92];
							double num94 = list19[num92 + 1] - num93;
							if (num94 > num85 * 0.5)
							{
								if (num92 > 0 && num93 > CS_0024_003C_003E8__locals293.mMdGTrAeCto + 0.002 && num93 < CS_0024_003C_003E8__locals293.aKHGT0Y0shR - 0.002)
								{
									TjtN83jCN8h(new HtVec(CS_0024_003C_003E8__locals293.b59GT60mWZO, num93), new HtVec(CS_0024_003C_003E8__locals293.GuoGTXkMLZI, num93));
								}
								int num95 = Math.Max(1, (int)Math.Round(num94 / femSolverModel_0.MeshSize));
								double num96 = num94 / (double)num95;
								for (int num97 = 1; num97 < num95; num97++)
								{
									TjtN83jCN8h(new HtVec(CS_0024_003C_003E8__locals293.b59GT60mWZO, num93 + (double)num97 * num96), new HtVec(CS_0024_003C_003E8__locals293.GuoGTXkMLZI, num93 + (double)num97 * num96));
								}
							}
						}
						List<List<HtVec>> list20 = new List<List<HtVec>>
						{
							new List<HtVec>
							{
								new HtVec(CS_0024_003C_003E8__locals293.b59GT60mWZO, CS_0024_003C_003E8__locals293.mMdGTrAeCto),
								new HtVec(CS_0024_003C_003E8__locals293.GuoGTXkMLZI, CS_0024_003C_003E8__locals293.mMdGTrAeCto),
								new HtVec(CS_0024_003C_003E8__locals293.GuoGTXkMLZI, CS_0024_003C_003E8__locals293.aKHGT0Y0shR),
								new HtVec(CS_0024_003C_003E8__locals293.b59GT60mWZO, CS_0024_003C_003E8__locals293.aKHGT0Y0shR)
							}
						};
						foreach (var item31 in NMQG3s3wpYl)
						{
							List<List<HtVec>> list21 = new List<List<HtVec>>();
							foreach (List<HtVec> item32 in list20)
							{
								List<HtVec> list22 = aITN8sI2k2O(item32, item31.Item1, item31.Item2, 1.0);
								List<HtVec> list23 = aITN8sI2k2O(item32, item31.Item1, item31.Item2, -1.0);
								if (list22.Count >= 3 && Area(list22) > 4E-06)
								{
									list21.Add(list22);
								}
								if (list23.Count >= 3 && Area(list23) > 4E-06)
								{
									list21.Add(list23);
								}
							}
							list20 = list21;
							if (list20.Count > 12000)
							{
								throw new InvalidOperationException("Lưới sàn " + CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Name + " quá lớn. Tăng kích thước lưới hoặc chia mô hình.");
							}
						}
						foreach (List<HtVec> item33 in (from c in list20
							select R3vN8HHNPPu(c, 0.005) into c
							where c.Count >= 3 && Area(c) > 0.0001
							select c).ToList())
						{
							_003C_003Ec__DisplayClass19_1 pZcG3eVBwFP = CS_0024_003C_003E8__locals293;
							HtVec NOwG3iHOyQi = item33.Aggregate(default, (HtVec htVec52, HtVec htVec53) => htVec52 + htVec53) / item33.Count;
							if (!P59N8nUXeaX(NOwG3iHOyQi, list2, 0.0001) || list3.Any((List<HtVec> h) => P59N8nUXeaX(NOwG3iHOyQi, h, 0.0001)))
							{
								continue;
							}
							bool flag12 = false;
							foreach (FemPanel item34 in femSolverModel_0.Panels.Where((FemPanel femPanel2) => femPanel2 != pZcG3eVBwFP.Ex4GTBl1soW && femPanel2.Uq3NS2pXvGq.All((HtVec v) => Math.Abs((v - pZcG3eVBwFP.lITGTGePfIk).Dot(pZcG3eVBwFP.FrOGTh536Go[2])) < pZcG3eVBwFP.TG5GTwsBgZV)))
							{
								if (P59N8nUXeaX(NOwG3iHOyQi, item34.Uq3NS2pXvGq.Select((HtVec v) => new HtVec((v - pZcG3eVBwFP.lITGTGePfIk).Dot(pZcG3eVBwFP.FrOGTh536Go[0]), (v - pZcG3eVBwFP.lITGTGePfIk).Dot(pZcG3eVBwFP.FrOGTh536Go[1]))).ToList(), 1E-10, bool_0: false) && !item34.Ux9NSfne4ph.Any((List<HtVec> h) => P59N8nUXeaX(NOwG3iHOyQi, h.Select((HtVec v) => new HtVec((v - pZcG3eVBwFP.lITGTGePfIk).Dot(pZcG3eVBwFP.FrOGTh536Go[0]), (v - pZcG3eVBwFP.lITGTGePfIk).Dot(pZcG3eVBwFP.FrOGTh536Go[1]))).ToList(), 1E-10)) && item34.Id < pZcG3eVBwFP.Ex4GTBl1soW.Id)
								{
									flag12 = true;
									break;
								}
							}
							if (flag12)
							{
								continue;
							}
							num2 += Area(item33);
							if (item33.Count != 4)
							{
								List<HtVec> list24 = item33.ToList();
								if (!(Area(list24) >= 0.0))
								{
									list24.Reverse();
								}
								for (int num98 = 0; num98 < list24.Count; num98++)
								{
									HtVec htVec45 = list24[num98];
									HtVec htVec46 = list24[(num98 + 1) % list24.Count];
									HtVec htVec47 = list24[(num98 + list24.Count - 1) % list24.Count];
									HtVec[] source5 = new HtVec[4]
									{
										htVec45,
										(htVec45 + htVec46) / 2.0,
										NOwG3iHOyQi,
										(htVec47 + htVec45) / 2.0
									}.Select((HtVec v) => pZcG3eVBwFP.lITGTGePfIk + pZcG3eVBwFP.FrOGTh536Go[0] * v.X + pZcG3eVBwFP.FrOGTh536Go[1] * v.Y).ToArray();
									try
									{
										int[] array11 = source5.Select((HtVec q) => femSolverModel_0.AddNode(q)).ToArray();
										if (array11.Distinct().Count() == 4)
										{
											list.Add(FemElementFactory.Shell(femSolverModel_0, pZcG3eVBwFP.Ex4GTBl1soW, array11, pZcG3eVBwFP.FrOGTh536Go));
										}
									}
									catch (InvalidOperationException ex3)
									{
										HtVec htVec48 = pZcG3eVBwFP.s19GcodoYZP(NOwG3iHOyQi);
										femSolverModel_0.I16NWZjLyMo.Add(new FemModelIssue
										{
											ElementId = pZcG3eVBwFP.Ex4GTBl1soW.Id,
											Kind = "Sàn/Bản thang",
											Name = pZcG3eVBwFP.Ex4GTBl1soW.Name,
											Story = pZcG3eVBwFP.Ex4GTBl1soW.Story.ToString(),
											X = htVec48.X,
											Y = htVec48.Y,
											Z = htVec48.Z,
											Issue = FormattableString.Invariant($"Lưới sàn có ô suy biến tại ({htVec48.X:F2}, {htVec48.Y:F2}, {htVec48.Z:F2}) m: {ex3.Message}. Đã tự động bỏ qua ô này.")
										});
									}
								}
								continue;
							}
							List<HtVec> list25 = item33.ToList();
							if (!(Area(list25) >= 0.0))
							{
								list25.Reverse();
							}
							int num99 = 0;
							for (int num100 = 1; num100 < 4; num100++)
							{
								if (!(list25[num100].Y >= list25[num99].Y - 0.002) || (Math.Abs(list25[num100].Y - list25[num99].Y) <= 0.002 && list25[num100].X < list25[num99].X))
								{
									num99 = num100;
								}
							}
							HtVec[] source6 = new HtVec[4]
							{
								list25[num99],
								list25[(num99 + 1) % 4],
								list25[(num99 + 2) % 4],
								list25[(num99 + 3) % 4]
							}.Select((HtVec v) => pZcG3eVBwFP.lITGTGePfIk + pZcG3eVBwFP.FrOGTh536Go[0] * v.X + pZcG3eVBwFP.FrOGTh536Go[1] * v.Y).ToArray();
							try
							{
								int[] array12 = source6.Select((HtVec q) => femSolverModel_0.AddNode(q)).ToArray();
								if (array12.Distinct().Count() == 4)
								{
									list.Add(FemElementFactory.Shell(femSolverModel_0, pZcG3eVBwFP.Ex4GTBl1soW, array12, pZcG3eVBwFP.FrOGTh536Go));
								}
							}
							catch (InvalidOperationException ex4)
							{
								HtVec htVec49 = pZcG3eVBwFP.s19GcodoYZP(NOwG3iHOyQi);
								femSolverModel_0.I16NWZjLyMo.Add(new FemModelIssue
								{
									ElementId = pZcG3eVBwFP.Ex4GTBl1soW.Id,
									Kind = "Sàn/Bản thang",
									Name = pZcG3eVBwFP.Ex4GTBl1soW.Name,
									Story = pZcG3eVBwFP.Ex4GTBl1soW.Story.ToString(),
									X = htVec49.X,
									Y = htVec49.Y,
									Z = htVec49.Z,
									Issue = FormattableString.Invariant($"Lưới sàn có ô suy biến tại ({htVec49.X:F2}, {htVec49.Y:F2}, {htVec49.Z:F2}) m: {ex4.Message}. Đã tự động bỏ qua ô này.")
								});
							}
						}
					}
					if (num > 0.0)
					{
						if (Math.Abs(num2 - num) > Math.Max(0.05, num * 0.05))
						{
							femSolverModel_0.Warnings.Add($"Dien tich luoi ({num2:F2} m2) lech bien ({num:F2} m2) cua san {CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Name}.");
						}
					}
					else
					{
						femSolverModel_0.Warnings.Add("Dien tich bien san " + CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Name + " khong hop le.");
					}
					continue;
				}
				throw new InvalidOperationException($"Sàn {CS_0024_003C_003E8__locals293.Ex4GTBl1soW.Name} không phẳng (độ lệch mặt phẳng > {Math.Round(CS_0024_003C_003E8__locals293.TG5GTwsBgZV * 1000.0)}mm).");
				void TjtN83jCN8h(HtVec htVec54, HtVec htVec53)
				{
					HtVec htVec52 = htVec53 - htVec54;
					if (htVec52.Length >= 0.002)
					{
						htVec52 = htVec52.Unit();
						if (Math.Abs(htVec52.X) >= 0.015)
						{
							if (!(Math.Abs(htVec52.Y) >= 0.015))
							{
								htVec52 = new HtVec(Math.Sign((htVec52.X != 0.0) ? htVec52.X : 1.0), 0.0);
							}
						}
						else
						{
							htVec52 = new HtVec(0.0, Math.Sign((htVec52.Y != 0.0) ? htVec52.Y : 1.0));
						}
						if (!(htVec52.X >= -0.002) || (Math.Abs(htVec52.X) < 0.002 && htVec52.Y < 0.0))
						{
							htVec52 *= -1.0;
						}
						foreach (var item35 in NMQG3s3wpYl)
						{
							HtVec b3 = (item35.Item2 - item35.Item1).Unit();
							if (Math.Abs(htVec52.Dot(b3)) > 0.9999 && !(Math.Abs(htVec52.X * (htVec54.Y - item35.Item1.Y) - htVec52.Y * (htVec54.X - item35.Item1.X)) >= YmQG3HTDRLw))
							{
								return;
							}
						}
						double value3 = htVec52.X * htVec54.Y - htVec52.Y * htVec54.X;
						string item = Math.Round(htVec52.X, 8) + ":" + Math.Round(htVec52.Y, 8) + ":" + Math.Round(value3, 7);
						if (eHdG3UDajHF.Add(item))
						{
							NMQG3s3wpYl.Add((htVec54, htVec54 + htVec52));
						}
					}
				}
				double kjaN8TPD9qT(double num112)
				{
					if (!(num112 > qj3GTdgcX2F[0].Y))
					{
						return qj3GTdgcX2F[0].X;
					}
					if (!(num112 < qj3GTdgcX2F.Last().Y))
					{
						return qj3GTdgcX2F.Last().X;
					}
					for (int i = 0; i < qj3GTdgcX2F.Count - 1; i++)
					{
						HtVec htVec52 = qj3GTdgcX2F[i];
						HtVec htVec53 = qj3GTdgcX2F[i + 1];
						if ((!(htVec52.Y > num112) && num112 <= htVec53.Y) || (!(htVec53.Y > num112) && num112 <= htVec52.Y))
						{
							double num113 = htVec53.Y - htVec52.Y;
							if (Math.Abs(num113) >= 1E-06)
							{
								double num114 = (num112 - htVec52.Y) / num113;
								return htVec52.X + num114 * (htVec53.X - htVec52.X);
							}
							return htVec52.X;
						}
					}
					return qj3GTdgcX2F[0].X;
				}
				void t1HN8ZqBCiI(IList<HtVec> ilist_0)
				{
					for (int i = 0; i < ilist_0.Count; i++)
					{
						TjtN83jCN8h(ilist_0[i], ilist_0[(i + 1) % ilist_0.Count]);
					}
				}
				double zNwN8cWeC4l(double num112)
				{
					if (!(num112 > LyoGTYIWe8D[0].X))
					{
						return LyoGTYIWe8D[0].Y;
					}
					if (num112 < LyoGTYIWe8D.Last().X)
					{
						for (int i = 0; i < LyoGTYIWe8D.Count - 1; i++)
						{
							HtVec htVec52 = LyoGTYIWe8D[i];
							HtVec htVec53 = LyoGTYIWe8D[i + 1];
							if ((!(htVec52.X > num112) && num112 <= htVec53.X) || (!(htVec53.X > num112) && num112 <= htVec52.X))
							{
								double num113 = htVec53.X - htVec52.X;
								if (!(Math.Abs(num113) < 1E-06))
								{
									double num114 = (num112 - htVec52.X) / num113;
									return htVec52.Y + num114 * (htVec53.Y - htVec52.Y);
								}
								return htVec52.Y;
							}
						}
						return LyoGTYIWe8D[0].Y;
					}
					return LyoGTYIWe8D.Last().Y;
				}
			}
		}
		A9NN89ELsen(femSolverModel_0, list);
		bool flag13 = false;
		foreach (FemMember a in femSolverModel_0.Members)
		{
			foreach (FemMember b in femSolverModel_0.Members.Where((FemMember femMember) => femMember.Id > a.Id))
			{
				HtVec p11 = femSolverModel_0.Nodes[a.p8INSwraEM3].P;
				HtVec p12 = femSolverModel_0.Nodes[b.p8INSwraEM3].P;
				HtVec htVec50 = femSolverModel_0.Nodes[a.End].P - p11;
				HtVec htVec51 = femSolverModel_0.Nodes[b.End].P - p12;
				HtVec b2 = p11 - p12;
				double num101 = htVec50.Dot(htVec50);
				double num102 = htVec50.Dot(htVec51);
				double num103 = htVec51.Dot(htVec51);
				double num104 = htVec50.Dot(b2);
				double num105 = htVec51.Dot(b2);
				double num106 = num101 * num103 - num102 * num102;
				if (num106 >= 1E-12)
				{
					double num107 = (num102 * num105 - num103 * num104) / num106;
					double num108 = (num101 * num105 - num102 * num104) / num106;
					if (num107 >= 0.0 && num107 <= 1.0 && num108 >= 0.0 && num108 <= 1.0 && (p11 + htVec50 * num107 - p12 - htVec51 * num108).Length < 0.002)
					{
						femSolverModel_0.AddNode(p11 + htVec50 * num107);
					}
				}
				else
				{
					if (a.DFFNSQLGvUO || b.DFFNSQLGvUO || !(num101 > 4E-06) || !(htVec50.Cross(p12 - p11).Length / Math.Sqrt(num101) < 0.002))
					{
						continue;
					}
					double val = (p12 - p11).Dot(htVec50) / num101;
					double val2 = (p12 + htVec51 - p11).Dot(htVec50) / num101;
					if ((Math.Min(1.0, Math.Max(val, val2)) - Math.Max(0.0, Math.Min(val, val2))) * Math.Sqrt(num101) > 0.002)
					{
						flag13 = true;
						if (!femSolverModel_0.I16NWZjLyMo.Any((FemModelIssue d) => d.ElementId == a.Id && d.Issue.Contains(b.Id.ToString())))
						{
							femSolverModel_0.I16NWZjLyMo.Add(new FemModelIssue
							{
								ElementId = a.Id,
								Kind = ((a.Column != null) ? "Cột" : ((!a.DFFNSQLGvUO) ? "Dầm" : "Dầm None")),
								Name = a.Name,
								X = p11.X,
								Y = p11.Y,
								Z = p11.Z,
								Issue = $"Thanh {a.Id} và {b.Id} chồng chiều dài; cần xử lý phần tử trùng trước khi giải."
							});
						}
						if (!femSolverModel_0.I16NWZjLyMo.Any((FemModelIssue d) => d.ElementId == b.Id && d.Issue.Contains(a.Id.ToString())))
						{
							femSolverModel_0.I16NWZjLyMo.Add(new FemModelIssue
							{
								ElementId = b.Id,
								Kind = ((b.Column != null) ? "Cột" : ((!b.DFFNSQLGvUO) ? "Dầm" : "Dầm None")),
								Name = b.Name,
								X = p12.X,
								Y = p12.Y,
								Z = p12.Z,
								Issue = $"Thanh {b.Id} và {a.Id} chồng chiều dài; cần xử lý phần tử trùng trước khi giải."
							});
						}
					}
				}
			}
		}
		if (!flag13)
		{
			foreach (FemMember item36 in femSolverModel_0.Members.Where((FemMember femMember) => !femMember.DFFNSQLGvUO))
			{
				HtVec p13 = femSolverModel_0.Nodes[item36.p8INSwraEM3].P;
				HtVec p14 = femSolverModel_0.Nodes[item36.End].P;
				double length = (p14 - p13).Length;
				if (length >= 0.002)
				{
					List<(int, double)> list26 = new List<(int, double)>();
					for (int num109 = 0; num109 < femSolverModel_0.Nodes.Count; num109++)
					{
						if (GoPN8VN33cc(femSolverModel_0.Nodes[num109].P, p13, p14, out var double_2))
						{
							list26.Add((num109, Math.Max(0.0, Math.Min(1.0, double_2))));
						}
					}
					list26 = list26.OrderBy(((int Id, double T) tuple2) => tuple2.T).ToList();
					List<(int, double)> list27 = new List<(int, double)>();
					for (int num110 = 0; num110 < list26.Count; num110++)
					{
						if (list27.Count != 0)
						{
							(int, double) tuple = list27[list27.Count - 1];
							if (list26[num110].Item1 != tuple.Item1)
							{
								if ((list26[num110].Item2 - tuple.Item2) * length > 0.002)
								{
									list27.Add(list26[num110]);
								}
								else if (list26[num110].Item2 > 0.999)
								{
									list27[list27.Count - 1] = list26[num110];
								}
							}
						}
						else
						{
							list27.Add(list26[num110]);
						}
					}
					if (list27.Count < 2)
					{
						list27.Clear();
						list27.Add((item36.p8INSwraEM3, 0.0));
						list27.Add((item36.End, 1.0));
					}
					for (int num111 = 0; num111 < list27.Count - 1; num111++)
					{
						list.Add(FemElementFactory.Frame((List<FemNode>)(object)femSolverModel_0, item36, list27[num111].Item1, list27[num111 + 1].Item1, list27[num111].Item2 * length));
					}
				}
			}
			return list;
		}
		FemModelIssue femModelIssue = femSolverModel_0.I16NWZjLyMo.FirstOrDefault((FemModelIssue d) => d.Issue.Contains("chồng chiều dài"));
		throw new InvalidOperationException((femModelIssue == null) ? "Phát hiện các thanh chồng chiều dài; cần xử lý phần tử trùng trước khi giải." : femModelIssue.Issue);
	}

	[CompilerGenerated]
	internal static bool pRnN8jhWad0(HtVec htVec_0)
	{
		double length = htVec_0.Length;
		if (length >= 0.02)
		{
			return Math.Min(Math.Abs(htVec_0.X), Math.Abs(htVec_0.Y)) / length <= 0.05;
		}
		return true;
	}

	internal static bool JFjLAH6F4DpEMLCMvxw8()
	{
		return qC1Ia86FEkwIyJjuJsiE == null;
	}
}

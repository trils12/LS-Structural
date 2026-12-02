using System;
using System.Collections.Generic;
using System.Globalization;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public static class SolidEdgeProjector
{
	private struct R0XI03hRnBqi9BeankJP
	{
		public V2 A;

		public V2 B;

		public V2 C;

		public double gePhRs3CdCR;

		public double XtehRHflkCV;

		public double pfxhRU1Y2mY;

		public double kFhhRLP3t0F;

		public double ERuhRC4Y6Nf;

		public double K;

		public double kL4hRiMVpmq;

		public double Nu;

		public double Nd;

		public int L4ThReg9btH;

		public int g5NhRlh2gRY;
	}

	internal static object dj0OaTrxYHDTN2C70RPa;

	public static List<DrawingSegment> NIOTDqZc1Xj(IList<PartSolid> ilist_0, ViewProjectionFrame viewProjectionFrame_0, Func<PartKind, bool>? hiddenFor)
	{
		List<R0XI03hRnBqi9BeankJP> list = new List<R0XI03hRnBqi9BeankJP>();
		for (int i = 0; i < ilist_0.Count; i++)
		{
			PartSolid partSolid = ilist_0[i];
			for (int j = 0; j < partSolid.Faces.Count; j++)
			{
				SolidFace solidFace2 = partSolid.Faces[j];
				double num = V3.Dot(solidFace2.Normal, viewProjectionFrame_0.HbqTD2L5dl6);
				if (!(num <= -1E-06))
				{
					continue;
				}
				double k = V3.Dot(solidFace2.Normal, solidFace2.Vertices[0]);
				double kL4hRiMVpmq = V3.Dot(solidFace2.Normal, viewProjectionFrame_0.Right);
				double nu = V3.Dot(solidFace2.Normal, viewProjectionFrame_0.Up);
				List<int> list2 = PolygonTriangulator.t5TTJK2G8mA(solidFace2);
				for (int l = 0; l + 2 < list2.Count; l += 3)
				{
					V3 p = solidFace2.Vertices[list2[l]];
					V3 p2 = solidFace2.Vertices[list2[l + 1]];
					V3 p3 = solidFace2.Vertices[list2[l + 2]];
					R0XI03hRnBqi9BeankJP item = new R0XI03hRnBqi9BeankJP
					{
						A = viewProjectionFrame_0.Project(p),
						B = viewProjectionFrame_0.Project(p2),
						C = viewProjectionFrame_0.Project(p3),
						K = k,
						kL4hRiMVpmq = kL4hRiMVpmq,
						Nu = nu,
						Nd = num,
						L4ThReg9btH = i,
						g5NhRlh2gRY = j,
						ERuhRC4Y6Nf = Math.Min(viewProjectionFrame_0.Depth(p), Math.Min(viewProjectionFrame_0.Depth(p2), viewProjectionFrame_0.Depth(p3)))
					};
					if (!(V2.Cross(item.B - item.A, item.C - item.A) >= 0.0))
					{
						V2 b = item.B;
						item.B = item.C;
						item.C = b;
					}
					if (Math.Abs(V2.Cross(item.B - item.A, item.C - item.A)) >= 1E-09)
					{
						item.gePhRs3CdCR = Math.Min(item.A.X, Math.Min(item.B.X, item.C.X));
						item.pfxhRU1Y2mY = Math.Max(item.A.X, Math.Max(item.B.X, item.C.X));
						item.XtehRHflkCV = Math.Min(item.A.Y, Math.Min(item.B.Y, item.C.Y));
						item.kFhhRLP3t0F = Math.Max(item.A.Y, Math.Max(item.B.Y, item.C.Y));
						list.Add(item);
					}
				}
			}
		}
		List<DrawingSegment> list3 = new List<DrawingSegment>();
		HashSet<string> hashSet_ = new HashSet<string>();
		List<double[]> list4 = new List<double[]>();
		for (int m = 0; m < ilist_0.Count; m++)
		{
			PartSolid partSolid2 = ilist_0[m];
			bool flag = hiddenFor?.Invoke(partSolid2.Kind) ?? false;
			foreach (SharedFaceEdge item2 in partSolid2.MycTJSUZ9kr())
			{
				if (item2.jTbTJ6yx2FT && (item2.XJ7TJrZ3GWW || item2.F1 < 0 || V3.Dot(partSolid2.Faces[item2.F0].Normal, viewProjectionFrame_0.HbqTD2L5dl6) < -1E-09 == V3.Dot(partSolid2.Faces[item2.F1].Normal, viewProjectionFrame_0.HbqTD2L5dl6) < -1E-09))
				{
					continue;
				}
				V2 v = viewProjectionFrame_0.Project(item2.A);
				V2 v2 = viewProjectionFrame_0.Project(item2.B);
				if ((v2 - v).Length < 1E-06)
				{
					continue;
				}
				double num2 = viewProjectionFrame_0.Depth(item2.A);
				double num3 = viewProjectionFrame_0.Depth(item2.B);
				list4.Clear();
				double num4 = Math.Min(v.X, v2.X);
				double num5 = Math.Max(v.X, v2.X);
				double num6 = Math.Min(v.Y, v2.Y);
				double num7 = Math.Max(v.Y, v2.Y);
				double num8 = Math.Max(num2, num3);
				foreach (R0XI03hRnBqi9BeankJP item3 in list)
				{
					if (!(item3.pfxhRU1Y2mY < num4) && !(item3.gePhRs3CdCR > num5) && !(item3.kFhhRLP3t0F < num6) && !(item3.XtehRHflkCV > num7) && !(item3.ERuhRC4Y6Nf > num8 - 1E-06) && (item3.L4ThReg9btH != m || (item3.g5NhRlh2gRY != item2.F0 && item3.g5NhRlh2gRY != item2.F1)) && FXQTDabROtx(item3, v, v2, num2, num3, out var double_, out var double_2))
					{
						list4.Add(new double[2] { double_, double_2 });
					}
				}
				List<double[]> list5 = Merge(list4);
				double num9 = 0.0;
				foreach (double[] item4 in list5)
				{
					if (!(item4[0] <= num9 + 1E-09))
					{
						mpwTDgKyoK8(list3, hashSet_, v, v2, num9, item4[0], bool_0: false, partSolid2);
					}
					if (flag)
					{
						mpwTDgKyoK8(list3, hashSet_, v, v2, item4[0], item4[1], bool_0: true, partSolid2);
					}
					num9 = Math.Max(num9, item4[1]);
				}
				if (num9 < 0.999999999)
				{
					mpwTDgKyoK8(list3, hashSet_, v, v2, num9, 1.0, bool_0: false, partSolid2);
				}
			}
		}
		return list3;
	}

	private static void mpwTDgKyoK8(List<DrawingSegment> list_0, HashSet<string> hashSet_0, V2 v2_0, V2 v2_1, double double_0, double double_1, bool bool_0, PartSolid partSolid_0)
	{
		V2 v = v2_0 + (v2_1 - v2_0) * double_0;
		V2 v2 = v2_0 + (v2_1 - v2_0) * double_1;
		if ((v2 - v).Length >= 0.05)
		{
			string text = K2(v);
			string text2 = K2(v2);
			string item = ((string.CompareOrdinal(text, text2) >= 0) ? (text2 + "|" + text) : (text + "|" + text2)) + ((!bool_0) ? "v" : "h");
			if (hashSet_0.Add(item))
			{
				list_0.Add(new DrawingSegment
				{
					A = v,
					B = v2,
					Hidden = bool_0,
					Kind = partSolid_0.Kind,
					gcTTDyMJ6cp = partSolid_0.PartId
				});
			}
		}
	}

	private static string K2(V2 p)
	{
		return Math.Round(p.X * 100.0).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(p.Y * 100.0).ToString(CultureInfo.InvariantCulture);
	}

	private static List<double[]> Merge(List<double[]> ivs)
	{
		List<double[]> list = new List<double[]>();
		if (ivs.Count != 0)
		{
			ivs.Sort((double[] x, double[] y) => x[0].CompareTo(y[0]));
			double num = ivs[0][0];
			double num2 = ivs[0][1];
			for (int num3 = 1; num3 < ivs.Count; num3++)
			{
				if (ivs[num3][0] > num2 + 1E-09)
				{
					list.Add(new double[2] { num, num2 });
					num = ivs[num3][0];
					num2 = ivs[num3][1];
				}
				else if (ivs[num3][1] > num2)
				{
					num2 = ivs[num3][1];
				}
			}
			list.Add(new double[2] { num, num2 });
			return list;
		}
		return list;
	}

	private static bool FXQTDabROtx(R0XI03hRnBqi9BeankJP r0XI03hRnBqi9BeankJP_0, V2 v2_0, V2 v2_1, double double_0, double double_1, out double double_2, out double double_3)
	{
		double_2 = 0.0;
		double_3 = 1.0;
		V2 v = v2_1 - v2_0;
		if (lc7TDKbuvIB(r0XI03hRnBqi9BeankJP_0.A, r0XI03hRnBqi9BeankJP_0.B, v2_0, v, ref double_2, ref double_3))
		{
			if (lc7TDKbuvIB(r0XI03hRnBqi9BeankJP_0.B, r0XI03hRnBqi9BeankJP_0.C, v2_0, v, ref double_2, ref double_3))
			{
				if (lc7TDKbuvIB(r0XI03hRnBqi9BeankJP_0.C, r0XI03hRnBqi9BeankJP_0.A, v2_0, v, ref double_2, ref double_3))
				{
					if (double_3 - double_2 >= 1E-09)
					{
						double num = G(r0XI03hRnBqi9BeankJP_0, v2_0, v, double_0, double_1, double_2);
						double num2 = G(r0XI03hRnBqi9BeankJP_0, v2_0, v, double_0, double_1, double_3);
						bool flag = num > 0.02;
						bool flag2 = num2 > 0.02;
						if (!flag && !flag2)
						{
							return false;
						}
						if (!(flag & flag2))
						{
							double num3 = double_2 + (double_3 - double_2) * (0.02 - num) / (num2 - num);
							if (flag)
							{
								double_3 = num3;
							}
							else
							{
								double_2 = num3;
							}
							return double_3 - double_2 > 1E-09;
						}
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static double G(R0XI03hRnBqi9BeankJP tr, V2 a, V2 d, double za, double zb, double t)
	{
		double num = a.X + d.X * t;
		double num2 = a.Y + d.Y * t;
		double num3 = (tr.K - tr.kL4hRiMVpmq * num - tr.Nu * num2) / tr.Nd;
		return za + (zb - za) * t - num3;
	}

	private static bool lc7TDKbuvIB(V2 v2_0, V2 v2_1, V2 v2_2, V2 v2_3, ref double double_0, ref double double_1)
	{
		V2 a = v2_1 - v2_0;
		double length = a.Length;
		if (length >= 1E-12)
		{
			double num = 0.0001 * length;
			double num2 = V2.Cross(a, v2_2 - v2_0) - num;
			double num3 = V2.Cross(a, v2_3);
			if (Math.Abs(num3) >= 1E-15)
			{
				double num4 = (0.0 - num2) / num3;
				if (num3 <= 0.0)
				{
					if (!(num4 >= double_1))
					{
						double_1 = num4;
					}
				}
				else if (num4 > double_0)
				{
					double_0 = num4;
				}
				return double_0 <= double_1;
			}
			return num2 >= 0.0;
		}
		return true;
	}

	internal static bool h146JVrxdfDx9v2N1KlP()
	{
		return dj0OaTrxYHDTN2C70RPa == null;
	}
}

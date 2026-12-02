using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public static class PolygonTriangulator
{
	private static object tZ6h1orxSMNPPn8hpUTx;

	public static List<int> QaqTJa7dbcZ(IList<V2> ilist_0)
	{
		List<int> list = new List<int>();
		int count = ilist_0.Count;
		if (count >= 3)
		{
			List<int> list2 = new List<int>(count);
			bool flag = Polygon2DUtils.n5STJxCdkEP(ilist_0) >= 0.0;
			for (int i = 0; i < count; i++)
			{
				list2.Add((!flag) ? (count - 1 - i) : i);
			}
			int num = list2.Count - 1;
			while (num >= 0 && list2.Count > 3)
			{
				V2 v = ilist_0[list2[num]];
				if (!((ilist_0[list2[(num + 1) % list2.Count]] - v).Length >= 1E-06))
				{
					list2.RemoveAt(num);
				}
				num--;
			}
			int num2 = 0;
			while (list2.Count > 3 && num2 < 10000)
			{
				num2++;
				int num3 = -1;
				double num4 = -1.0;
				for (int j = 0; j < list2.Count; j++)
				{
					int num5 = list2[(j - 1 + list2.Count) % list2.Count];
					int num6 = list2[j];
					int num7 = list2[(j + 1) % list2.Count];
					V2 v2 = ilist_0[num5];
					V2 v3 = ilist_0[num6];
					V2 v4 = ilist_0[num7];
					double num8 = V2.Cross(v3 - v2, v4 - v3);
					if (!(num8 > 1E-07))
					{
						continue;
					}
					bool flag2 = false;
					for (int k = 0; k < list2.Count; k++)
					{
						int num9 = list2[k];
						if (num9 != num5 && num9 != num6 && num9 != num7 && !((ilist_0[num9] - v2).Length < 1E-06) && !((ilist_0[num9] - v3).Length < 1E-06) && !((ilist_0[num9] - v4).Length < 1E-06) && Fr9TJEp5E9I(ilist_0[num9], v2, v3, v4, -1E-05))
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						V2 v5 = v3 - v2;
						V2 v6 = v4 - v3;
						V2 v7 = v2 - v4;
						double num10 = V2.Dot(v5, v5) + V2.Dot(v6, v6) + V2.Dot(v7, v7);
						double num11 = ((num10 <= 1E-09) ? num8 : (num8 / num10));
						if (num11 > num4)
						{
							num4 = num11;
							num3 = j;
						}
					}
				}
				if (num3 < 0)
				{
					for (int l = 0; l < list2.Count; l++)
					{
						int num12 = list2[(l - 1 + list2.Count) % list2.Count];
						int num13 = list2[l];
						int num14 = list2[(l + 1) % list2.Count];
						V2 v8 = ilist_0[num12];
						V2 v9 = ilist_0[num13];
						V2 v10 = ilist_0[num14];
						if (!(V2.Cross(v9 - v8, v10 - v9) > 1E-09))
						{
							continue;
						}
						bool flag3 = false;
						for (int m = 0; m < list2.Count; m++)
						{
							int num15 = list2[m];
							if (num15 != num12 && num15 != num13 && num15 != num14 && Fr9TJEp5E9I(ilist_0[num15], v8, v9, v10, 1E-05))
							{
								flag3 = true;
								break;
							}
						}
						if (!flag3)
						{
							num3 = l;
							break;
						}
					}
				}
				if (num3 < 0)
				{
					bool flag4 = false;
					for (int n = 0; n < list2.Count; n++)
					{
						int index = list2[(n - 1 + list2.Count) % list2.Count];
						int index2 = list2[n];
						int index3 = list2[(n + 1) % list2.Count];
						V2 v11 = ilist_0[index];
						V2 v12 = ilist_0[index2];
						V2 v13 = ilist_0[index3];
						if (!(Math.Abs(V2.Cross(v12 - v11, v13 - v12)) > 0.0001))
						{
							list2.RemoveAt(n);
							flag4 = true;
							break;
						}
					}
					if (!flag4)
					{
						break;
					}
				}
				else
				{
					int item = list2[(num3 - 1 + list2.Count) % list2.Count];
					int item2 = list2[num3];
					int item3 = list2[(num3 + 1) % list2.Count];
					list.Add(item);
					list.Add(item2);
					list.Add(item3);
					list2.RemoveAt(num3);
				}
			}
			if (list2.Count == 3)
			{
				list.Add(list2[0]);
				list.Add(list2[1]);
				list.Add(list2[2]);
			}
			return list;
		}
		return list;
	}

	public static List<int> t5TTJK2G8mA(SolidFace solidFace_0)
	{
		List<V3> vertices = solidFace_0.Vertices;
		if (vertices.Count != 3)
		{
			V3 normal = solidFace_0.Normal;
			V3 b = V3.Cross((Math.Abs(normal.Z) >= 0.9) ? V3.UnitX : V3.UnitZ, normal).Normalize();
			V3 b2 = V3.Cross(normal, b).Normalize();
			List<V2> list = new List<V2>(vertices.Count);
			foreach (V3 item in vertices)
			{
				list.Add(new V2(V3.Dot(item, b), V3.Dot(item, b2)));
			}
			return QaqTJa7dbcZ(list);
		}
		return new List<int> { 0, 1, 2 };
	}

	private static bool Fr9TJEp5E9I(V2 v2_0, V2 v2_1, V2 v2_2, V2 v2_3, double double_0)
	{
		V2 a = v2_2 - v2_1;
		V2 a2 = v2_3 - v2_2;
		V2 a3 = v2_1 - v2_3;
		double num = V2.Cross(a, v2_0 - v2_1);
		double num2 = V2.Cross(a2, v2_0 - v2_2);
		double num3 = V2.Cross(a3, v2_0 - v2_3);
		double num4 = double_0 * Math.Max(1.0, a.Length);
		double num5 = double_0 * Math.Max(1.0, a2.Length);
		double num6 = double_0 * Math.Max(1.0, a3.Length);
		if (num < num4 || !(num2 >= num5))
		{
			return false;
		}
		return num3 >= num6;
	}

	internal static bool PaV5RYrxWBVnGCBtDedv()
	{
		return tZ6h1orxSMNPPn8hpUTx == null;
	}
}

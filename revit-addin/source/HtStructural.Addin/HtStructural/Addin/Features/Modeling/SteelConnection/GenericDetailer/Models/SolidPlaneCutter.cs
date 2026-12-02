using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public static class SolidPlaneCutter
{
	internal static object TQLf7srxkA9egIwD58sN;

	public static PartSolid? zEyTD8wlV04(PartSolid partSolid_0, V3 v3_0, double double_0, List<List<V3>> list_0)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (SolidFace face in partSolid_0.Faces)
		{
			foreach (V3 vertex in face.Vertices)
			{
				double num = V3.Dot(vertex, v3_0) - double_0;
				if (!(num < -1E-07))
				{
					flag = true;
				}
				if (num < -1E-07)
				{
					flag2 = true;
				}
			}
		}
		if (flag2)
		{
			if (flag)
			{
				PartSolid partSolid = new PartSolid
				{
					PartId = partSolid_0.PartId,
					Kind = partSolid_0.Kind,
					Tag = partSolid_0.Tag
				};
				List<V3[]> list = new List<V3[]>();
				for (int i = 0; i < partSolid_0.Faces.Count; i++)
				{
					SolidFace solidFace2 = partSolid_0.Faces[i];
					int int_ = partSolid_0.SmoothGroups[i];
					List<V3> vertices = solidFace2.Vertices;
					bool flag3 = true;
					bool flag4 = true;
					foreach (V3 item in vertices)
					{
						if (V3.Dot(item, v3_0) - double_0 >= -1E-07)
						{
							flag4 = false;
						}
						else
						{
							flag3 = false;
						}
					}
					if (flag4)
					{
						continue;
					}
					if (!flag3)
					{
						List<int> list2 = PolygonTriangulator.t5TTJK2G8mA(solidFace2);
						for (int j = 0; j + 2 < list2.Count; j += 3)
						{
							List<V3> list3 = kCOTD5ZCT4h(new List<V3>
							{
								vertices[list2[j]],
								vertices[list2[j + 1]],
								vertices[list2[j + 2]]
							}, v3_0, double_0, out V3[] chord);
							if (list3.Count >= 3)
							{
								partSolid.vMZTJ2S4Chp(list3, int_);
							}
							if (chord != null)
							{
								list.Add(chord);
							}
						}
					}
					else
					{
						partSolid.vMZTJ2S4Chp(new List<V3>(vertices), int_);
					}
				}
				List<List<V3>> list4 = S5TTDuaAey0(list);
				if (list4.Count > 0)
				{
					PlaneFrame planeFrame2 = SolidPrimitiveBuilder.T5rTDspXVuv(v3_0 * double_0, v3_0);
					List<List<V2>> list5 = new List<List<V2>>();
					foreach (List<V3> item2 in list4)
					{
						List<V2> list6 = new List<V2>(item2.Count);
						foreach (V3 item3 in item2)
						{
							list6.Add(planeFrame2.I60TJCK3bHL(item3));
						}
						list5.Add(list6);
					}
					for (int k = 0; k < list4.Count; k++)
					{
						list_0.Add(list4[k]);
						int num2 = 0;
						for (int l = 0; l < list4.Count; l++)
						{
							if (k != l && list5[k].Count != 0 && Polygon2DUtils.RILTJjwnsS3(list5[l], list5[k][0], 0.0) && Math.Abs(Polygon2DUtils.n5STJxCdkEP(list5[l])) > Math.Abs(Polygon2DUtils.n5STJxCdkEP(list5[k])))
							{
								num2++;
							}
						}
						if (num2 % 2 == 0)
						{
							List<V3> list7 = new List<V3>(list4[k]);
							if (!(V3.Dot(SolidFace.pWLTJDr1fdQ(list7), v3_0) <= 0.0))
							{
								list7.Reverse();
							}
							partSolid.vMZTJ2S4Chp(list7);
						}
					}
				}
				if (partSolid.Faces.Count > 0)
				{
					return partSolid;
				}
				return null;
			}
			return null;
		}
		return partSolid_0;
	}

	private static List<V3> kCOTD5ZCT4h(List<V3> list_0, V3 v3_0, double double_0, out V3[]? chord)
	{
		List<V3> list = new List<V3>();
		List<V3> list2 = new List<V3>();
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			V3 v = list_0[i];
			V3 v2 = list_0[(i + 1) % count];
			double num = V3.Dot(v, v3_0) - double_0;
			double num2 = V3.Dot(v2, v3_0) - double_0;
			bool flag = num >= -1E-07;
			bool flag2 = num2 >= -1E-07;
			if (flag)
			{
				list.Add(v);
			}
			if (flag != flag2)
			{
				double num3 = num / (num - num2);
				V3 item = v + (v2 - v) * num3;
				list.Add(item);
				list2.Add(item);
			}
		}
		chord = null;
		if (list2.Count == 2 && V3.Distance(list2[0], list2[1]) > 1E-06)
		{
			chord = new V3[2]
			{
				list2[0],
				list2[1]
			};
		}
		return list;
	}

	private static string Key(V3 p)
	{
		long num = (long)Math.Round(p.X * 1000.0);
		long num2 = (long)Math.Round(p.Y * 1000.0);
		long num3 = (long)Math.Round(p.Z * 1000.0);
		return num + "," + num2 + "," + num3;
	}

	public static List<List<V3>> S5TTDuaAey0(List<V3[]> list_0)
	{
		List<List<V3>> list = new List<List<V3>>();
		Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
		for (int i = 0; i < list_0.Count; i++)
		{
			V3[] array = list_0[i];
			for (int j = 0; j < array.Length; j++)
			{
				string key = Key(array[j]);
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = (dictionary[key] = new List<int>(2));
				}
				value.Add(i);
			}
		}
		bool[] array2 = new bool[list_0.Count];
		for (int k = 0; k < list_0.Count; k++)
		{
			if (array2[k])
			{
				continue;
			}
			array2[k] = true;
			List<V3> list3 = new List<V3>
			{
				list_0[k][0],
				list_0[k][1]
			};
			string text = Key(list_0[k][0]);
			int num = 0;
			while (num++ < 100000)
			{
				string text2 = Key(list3[list3.Count - 1]);
				if (!(text2 == text))
				{
					int num2 = -1;
					if (dictionary.TryGetValue(text2, out var value2))
					{
						foreach (int item in value2)
						{
							if (!array2[item])
							{
								num2 = item;
								break;
							}
						}
					}
					if (num2 >= 0)
					{
						array2[num2] = true;
						V3[] array3 = list_0[num2];
						list3.Add((!(Key(array3[0]) == text2)) ? array3[0] : array3[1]);
						continue;
					}
					list3 = null;
					break;
				}
				list3.RemoveAt(list3.Count - 1);
				break;
			}
			if (list3 != null && list3.Count >= 3)
			{
				list.Add(iPXTD18Kunf(list3));
			}
		}
		return list;
	}

	private static List<V3> iPXTD18Kunf(List<V3> list_0)
	{
		List<V3> list = new List<V3>();
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			V3 v = list_0[(i - 1 + count) % count];
			V3 v2 = list_0[i];
			V3 v3 = list_0[(i + 1) % count];
			V3 a = v2 - v;
			V3 b = v3 - v2;
			if (a.Length >= 1E-06 && (V3.Cross(a.Normalize(), b.Normalize()).Length >= 1E-06 || !(V3.Dot(a, b) > 0.0)))
			{
				list.Add(v2);
			}
		}
		if (list.Count >= 3)
		{
			return list;
		}
		return list_0;
	}

	internal static bool KbaR6LrxAqL2xTjZOPFd()
	{
		return TQLf7srxkA9egIwD58sN == null;
	}
}

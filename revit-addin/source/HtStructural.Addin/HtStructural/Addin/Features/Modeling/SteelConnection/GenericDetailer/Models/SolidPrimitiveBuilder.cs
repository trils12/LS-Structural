using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public static class SolidPrimitiveBuilder
{
	public struct EnCbf1hPFLQchpxxOReX
	{
		public V3 D8thPY1kiEo;

		public V3 End;

		public V3 roVhPdZvsX8;

		public V3 U60hPpQVymZ;
	}

	internal static object KoadOBrx7u7JdpOudNyw;

	public static PartSolid seOTDVidMBm(PlaneFrame planeFrame_0, IList<V2> ilist_0, double double_0, double double_1, int int_0 = 0)
	{
		PartSolid partSolid = new PartSolid();
		List<V2> list = Polygon2DUtils.P6FTJmIlNxC(ilist_0);
		if (list.Count < 3 || !(Math.Abs(double_1 - double_0) >= 1E-06))
		{
			return partSolid;
		}
		if (!(double_1 >= double_0))
		{
			double num = double_0;
			double_0 = double_1;
			double_1 = num;
		}
		int count = list.Count;
		List<V3> list2 = new List<V3>(count);
		List<V3> list3 = new List<V3>(count);
		foreach (V2 item in list)
		{
			list2.Add(planeFrame_0.MI8TJL3O5W3(item, double_0));
			list3.Add(planeFrame_0.MI8TJL3O5W3(item, double_1));
		}
		List<V3> list4 = new List<V3>(list2);
		list4.Reverse();
		partSolid.vMZTJ2S4Chp(list4);
		partSolid.vMZTJ2S4Chp(new List<V3>(list3));
		for (int i = 0; i < count; i++)
		{
			int index = (i + 1) % count;
			partSolid.vMZTJ2S4Chp(new List<V3>
			{
				list2[i],
				list2[index],
				list3[index],
				list3[i]
			}, int_0);
		}
		return partSolid;
	}

	public static PartSolid MDlTDnj55w0(PlaneFrame planeFrame_0, IList<V2> ilist_0, IList<V2> ilist_1, double double_0, double double_1, bool bool_0)
	{
		PartSolid partSolid = new PartSolid();
		int count = ilist_0.Count;
		if (count < 3 || ilist_1.Count != count)
		{
			return partSolid;
		}
		if (!(double_1 >= double_0))
		{
			double num = double_0;
			double_0 = double_1;
			double_1 = num;
		}
		List<V2> list = new List<V2>(ilist_0);
		List<V2> list2 = new List<V2>(ilist_1);
		if (!(Polygon2DUtils.n5STJxCdkEP(list) >= 0.0))
		{
			list.Reverse();
			list2.Reverse();
		}
		List<V3> list3 = new List<V3>(count);
		List<V3> list4 = new List<V3>(count);
		List<V3> list5 = new List<V3>(count);
		List<V3> list6 = new List<V3>(count);
		for (int i = 0; i < count; i++)
		{
			list3.Add(planeFrame_0.MI8TJL3O5W3(list[i], double_0));
			list4.Add(planeFrame_0.MI8TJL3O5W3(list[i], double_1));
			list5.Add(planeFrame_0.MI8TJL3O5W3(list2[i], double_0));
			list6.Add(planeFrame_0.MI8TJL3O5W3(list2[i], double_1));
		}
		int int_ = (bool_0 ? 1 : 0);
		int int_2 = (bool_0 ? 2 : 0);
		for (int j = 0; j < count; j++)
		{
			int index = (j + 1) % count;
			partSolid.vMZTJ2S4Chp(new List<V3>
			{
				list3[j],
				list3[index],
				list4[index],
				list4[j]
			}, int_);
			partSolid.vMZTJ2S4Chp(new List<V3>
			{
				list5[j],
				list6[j],
				list6[index],
				list5[index]
			}, int_2);
			partSolid.vMZTJ2S4Chp(new List<V3>
			{
				list4[j],
				list4[index],
				list6[index],
				list6[j]
			});
			partSolid.vMZTJ2S4Chp(new List<V3>
			{
				list3[j],
				list5[j],
				list5[index],
				list3[index]
			});
		}
		return partSolid;
	}

	public static List<V2> Circle(double radius, int segments, double phase = 0.0)
	{
		List<V2> list = new List<V2>(segments);
		for (int i = 0; i < segments; i++)
		{
			double num = phase + Math.PI * 2.0 * (double)i / (double)segments;
			list.Add(new V2(radius * Math.Cos(num), radius * Math.Sin(num)));
		}
		return list;
	}

	public static PlaneFrame T5rTDspXVuv(V3 v3_0, V3 v3_1)
	{
		V3 v = v3_1.Normalize();
		V3 v2 = V3.Cross((Math.Abs(v.Z) >= 0.9) ? V3.UnitX : V3.UnitZ, v).Normalize();
		V3 v3_2 = V3.Cross(v, v2).Normalize();
		return new PlaneFrame(v3_0, v2, v3_2);
	}

	public static PartSolid FnxTDHwt3cN(V3 v3_0, V3 v3_1, double double_0, double double_1, double double_2, int int_0 = 24)
	{
		return seOTDVidMBm(T5rTDspXVuv(v3_0, v3_1), Circle(double_0, int_0), double_1, double_2, 1);
	}

	public static PartSolid XgITDUWjPEK(V3 v3_0, V3 v3_1, double double_0, double double_1, double double_2)
	{
		double radius = double_0 / Math.Sqrt(3.0);
		return seOTDVidMBm(T5rTDspXVuv(v3_0, v3_1), Circle(radius, 6, Math.PI / 6.0), double_1, double_2);
	}

	public static PartSolid th8TDLifMkI(V3 v3_0, V3 v3_1, V3 v3_2, double double_0, double double_1, int int_0 = 6, int int_1 = 16, int int_2 = 1)
	{
		PartSolid partSolid = new PartSolid();
		V3 v = v3_1.Normalize();
		V3 v2 = v3_2.Normalize();
		V3 v3 = V3.Cross(v, v2).Normalize();
		if (v3.Length >= 0.5)
		{
			List<List<V3>> list = new List<List<V3>>(int_0 + 1);
			List<V3> list2 = new List<V3>(int_0 + 1);
			for (int i = 0; i <= int_0; i++)
			{
				double num = Math.PI / 2.0 * (double)i / (double)int_0;
				double num2 = Math.Cos(num);
				double num3 = Math.Sin(num);
				V3 v4 = -v2 * num2 - v * num3;
				V3 v5 = v3_0 + v4 * double_0;
				list2.Add(v5);
				List<V3> list3 = new List<V3>(int_1);
				for (int j = 0; j < int_1; j++)
				{
					double num4 = Math.PI * 2.0 * (double)j / (double)int_1;
					list3.Add(v5 + v4 * (double_1 * Math.Cos(num4)) + v3 * (double_1 * Math.Sin(num4)));
				}
				list.Add(list3);
			}
			for (int k = 0; k < int_0; k++)
			{
				List<V3> list4 = list[k];
				List<V3> list5 = list[k + 1];
				V3 v6 = (list2[k] + list2[k + 1]) * 0.5;
				for (int l = 0; l < int_1; l++)
				{
					int index = (l + 1) % int_1;
					List<V3> list6 = new List<V3>
					{
						list4[l],
						list4[index],
						list5[index],
						list5[l]
					};
					V3 v7 = (list6[0] + list6[1] + list6[2] + list6[3]) * 0.25;
					if (!(V3.Dot(SolidFace.pWLTJDr1fdQ(list6), v7 - v6) >= 0.0))
					{
						list6.Reverse();
					}
					partSolid.vMZTJ2S4Chp(list6, int_2);
				}
			}
			return partSolid;
		}
		return partSolid;
	}

	public static PlaneFrame yBiTDCBDiDu(MemberPart memberPart_0)
	{
		V3 v = (memberPart_0.End - memberPart_0.Start).Normalize();
		if (!(v.Length >= 0.5))
		{
			v = V3.UnitX;
		}
		V3 v2 = ((Math.Abs(V3.Dot(v, V3.UnitZ)) <= 0.99) ? V3.UnitZ : V3.UnitX);
		V3 v3 = (v2 - v * V3.Dot(v2, v)).Normalize();
		V3 v4 = V3.Cross(v3, v).Normalize();
		double num = memberPart_0.Roll * Math.PI / 180.0;
		if (Math.Abs(num) > 1E-09)
		{
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num);
			V3 v5 = v4 * num2 + v3 * num3;
			V3 v6 = v3 * num2 - v4 * num3;
			v4 = v5;
			v3 = v6;
		}
		return new PlaneFrame(memberPart_0.Start, v4, v3);
	}

	public static List<V2> qHtTDijpqVT(MemberPart memberPart_0)
	{
		double num = Math.Max(memberPart_0.H, 1.0);
		double num2 = Math.Max(memberPart_0.B, 1.0);
		double num3 = Polygon2DUtils.LIQTJ9ofBZV(memberPart_0.Tw, 0.5, num2 * 0.9);
		double num4 = Polygon2DUtils.LIQTJ9ofBZV(memberPart_0.Tf, 0.5, num * 0.45);
		double num5 = num / 2.0;
		double num6 = num2 / 2.0;
		double num7 = num3 / 2.0;
		switch (memberPart_0.Profile)
		{
		case ProfileKind.Angle:
		{
			double num8 = num3;
			return new List<V2>
			{
				new V2(0.0, 0.0),
				new V2(num2, 0.0),
				new V2(num2, num8),
				new V2(num8, num8),
				new V2(num8, num),
				new V2(0.0, num)
			};
		}
		case ProfileKind.I:
			return new List<V2>
			{
				new V2(0.0 - num6, 0.0 - num5),
				new V2(num6, 0.0 - num5),
				new V2(num6, 0.0 - num5 + num4),
				new V2(num7, 0.0 - num5 + num4),
				new V2(num7, num5 - num4),
				new V2(num6, num5 - num4),
				new V2(num6, num5),
				new V2(0.0 - num6, num5),
				new V2(0.0 - num6, num5 - num4),
				new V2(0.0 - num7, num5 - num4),
				new V2(0.0 - num7, 0.0 - num5 + num4),
				new V2(0.0 - num6, 0.0 - num5 + num4)
			};
		case ProfileKind.Channel:
			return new List<V2>
			{
				new V2(0.0 - num6, 0.0 - num5),
				new V2(num6, 0.0 - num5),
				new V2(num6, 0.0 - num5 + num4),
				new V2(0.0 - num6 + num3, 0.0 - num5 + num4),
				new V2(0.0 - num6 + num3, num5 - num4),
				new V2(num6, num5 - num4),
				new V2(num6, num5),
				new V2(0.0 - num6, num5)
			};
		default:
			return new List<V2>
			{
				new V2(0.0 - num6, 0.0 - num5),
				new V2(num6, 0.0 - num5),
				new V2(num6, num5),
				new V2(0.0 - num6, num5)
			};
		}
	}

	public static PartSolid bpITDeJ05uv(object object_1)
	{
		PlaneFrame gLyLilTJsDWwSNMTopQU_ = yBiTDCBDiDu((MemberPart)object_1);
		double length = ((MemberPart)object_1).Length;
		ProfileKind profile = ((MemberPart)object_1).Profile;
		PartSolid partSolid;
		if (profile == ProfileKind.Box)
		{
			double num = Math.Max(((MemberPart)object_1).B, 2.0) / 2.0;
			double num2 = Math.Max(((MemberPart)object_1).H, 2.0) / 2.0;
			double num3 = Polygon2DUtils.LIQTJ9ofBZV(((MemberPart)object_1).Tw, 0.5, Math.Min(num, num2) * 0.9);
			List<V2> ilist_ = new List<V2>
			{
				new V2(0.0 - num, 0.0 - num2),
				new V2(num, 0.0 - num2),
				new V2(num, num2),
				new V2(0.0 - num, num2)
			};
			List<V2> ilist_2 = new List<V2>
			{
				new V2(0.0 - num + num3, 0.0 - num2 + num3),
				new V2(num - num3, 0.0 - num2 + num3),
				new V2(num - num3, num2 - num3),
				new V2(0.0 - num + num3, num2 - num3)
			};
			partSolid = MDlTDnj55w0(gLyLilTJsDWwSNMTopQU_, ilist_, ilist_2, 0.0, length, bool_0: false);
		}
		else if (profile == ProfileKind.Pipe)
		{
			double num4 = Math.Max(((MemberPart)object_1).H, 2.0) / 2.0;
			double radius = Math.Max(num4 - Math.Max(((MemberPart)object_1).Tw, 0.5), 0.5);
			partSolid = MDlTDnj55w0(gLyLilTJsDWwSNMTopQU_, Circle(num4, 32), Circle(radius, 32), 0.0, length, bool_0: true);
		}
		else
		{
			partSolid = seOTDVidMBm(gLyLilTJsDWwSNMTopQU_, qHtTDijpqVT((MemberPart)object_1), 0.0, length);
		}
		if (((MemberPart)object_1).StartCut != MemberEndCut.Square || ((MemberPart)object_1).EndCut != MemberEndCut.Square)
		{
			Dl0TDljnSoO(partSolid, (MemberPart)object_1);
		}
		partSolid.PartId = ((PartBase)object_1).Id;
		partSolid.Kind = PartKind.Member;
		partSolid.Tag = ((PartBase)object_1).Name;
		return partSolid;
	}

	private static void Dl0TDljnSoO(PartSolid partSolid_0, MemberPart memberPart_0)
	{
		V3 v = (memberPart_0.End - memberPart_0.Start).Normalize();
		double length = memberPart_0.Length;
		if (!(length >= 0.001) || !(v.Length >= 0.5))
		{
			return;
		}
		V3? v2 = HpkTDMl4ekC(memberPart_0.StartCut);
		V3? v3 = HpkTDMl4ekC(memberPart_0.EndCut);
		double num = ((!v2.HasValue) ? 0.0 : V3.Dot(v, v2.Value));
		double num2 = ((!v3.HasValue) ? 0.0 : V3.Dot(v, v3.Value));
		List<SolidFace> list = new List<SolidFace>(partSolid_0.Faces);
		List<int> list2 = new List<int>(partSolid_0.SmoothGroups);
		partSolid_0.Faces.Clear();
		partSolid_0.SmoothGroups.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			List<V3> vertices = list[i].Vertices;
			List<V3> list3 = new List<V3>(vertices.Count);
			foreach (V3 item in vertices)
			{
				double num3 = V3.Dot(item - memberPart_0.Start, v);
				if (num3 >= length * 0.5 || !v2.HasValue || !(Math.Abs(num) > 0.15))
				{
					if (num3 < length * 0.5 || !v3.HasValue || !(Math.Abs(num2) > 0.15))
					{
						list3.Add(item);
						continue;
					}
					double num4 = V3.Dot(memberPart_0.End - item, v3.Value) / num2;
					list3.Add(item + v * num4);
				}
				else
				{
					double num5 = V3.Dot(memberPart_0.Start - item, v2.Value) / num;
					list3.Add(item + v * num5);
				}
			}
			partSolid_0.vMZTJ2S4Chp(list3, list2[i]);
		}
	}

	private static V3? HpkTDMl4ekC(MemberEndCut memberEndCut_0)
	{
		return memberEndCut_0 switch
		{
			MemberEndCut.VerticalYZ => (V3?)V3.UnitX, 
			MemberEndCut.HorizontalXY => V3.UnitZ, 
			_ => null, 
		};
	}

	public static PartSolid NmDTD9fiyZr(object object_1)
	{
		PlaneFrame gLyLilTJsDWwSNMTopQU_ = PartPlaneHelper.Frame(((PlatePart)object_1).Plane, ((PlatePart)object_1).Depth);
		PartPlaneHelper.Fn4TPsYjE4Z(((PlatePart)object_1).Depth, Math.Max(((PlatePart)object_1).Thickness, 0.1), ((PlatePart)object_1).Side, out var double_, out var double_2);
		double num = V3.Dot(gLyLilTJsDWwSNMTopQU_.N, PartPlaneHelper.bT8TZpUt0cK(((PlatePart)object_1).Plane));
		PartSolid partSolid = seOTDVidMBm(double_0: num * (double_ - ((PlatePart)object_1).Depth), double_1: num * (double_2 - ((PlatePart)object_1).Depth), planeFrame_0: gLyLilTJsDWwSNMTopQU_, ilist_0: ((PlatePart)object_1).Outline);
		partSolid.PartId = ((PartBase)object_1).Id;
		partSolid.Kind = PartKind.Plate;
		partSolid.Tag = ((PartBase)object_1).Name;
		return partSolid;
	}

	public static void Iy5TDxU5dOF(double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_1 = ((double_0 > 12.0) ? (1.5 * double_0) : (1.6 * double_0 + 1.0));
		double_2 = 0.65 * double_0;
		double_3 = 0.8 * double_0;
	}

	public static bool kULTDmO9nYO(V3 v3_0, V3 v3_1, double double_0, IList<PartSolid> ilist_0, out double double_1, out double double_2)
	{
		List<double[]> list = new List<double[]>();
		foreach (PartSolid item in ilist_0)
		{
			VUTTDNXrxh2(item, v3_0, v3_1, list);
		}
		double_1 = (double_2 = double_0);
		if (list.Count != 0)
		{
			list.Sort((double[] a, double[] b) => a[0].CompareTo(b[0]));
			List<double[]> list2 = new List<double[]>();
			foreach (double[] item2 in list)
			{
				if (list2.Count <= 0 || !(item2[0] <= list2[list2.Count - 1][1] + 3.0))
				{
					list2.Add(new double[2]
					{
						item2[0],
						item2[1]
					});
					continue;
				}
				double[] array = list2[list2.Count - 1];
				if (item2[1] > array[1])
				{
					array[1] = item2[1];
				}
			}
			double num = double.MaxValue;
			foreach (double[] item3 in list2)
			{
				double num2;
				if (double_0 >= item3[0])
				{
					num2 = ((double_0 <= item3[1]) ? 0.0 : (double_0 - item3[1]));
				}
				else
				{
					num2 = item3[0] - double_0;
				}
				if (num2 < num)
				{
					num = num2;
					double_1 = item3[0];
					double_2 = item3[1];
				}
			}
			return true;
		}
		return false;
	}

	public static bool OXXTDjNM91O(V3 v3_0, V3 v3_1, double double_0, IList<PartSolid> ilist_0, out double double_1, out double double_2)
	{
		double_1 = double_0;
		double_2 = double_0 + 25.0;
		double num = double.MaxValue;
		bool result = false;
		foreach (PartSolid item in ilist_0)
		{
			if (item.Kind != PartKind.Plate)
			{
				continue;
			}
			List<double[]> list = new List<double[]>();
			VUTTDNXrxh2(item, v3_0, v3_1, list);
			foreach (double[] item2 in list)
			{
				double num2 = item2[1] - item2[0];
				if (!(num2 < 3.0) && !(num2 > 85.0))
				{
					double num3;
					if (double_0 >= item2[0])
					{
						num3 = ((double_0 <= item2[1]) ? 0.0 : (double_0 - item2[1]));
					}
					else
					{
						num3 = item2[0] - double_0;
					}
					if (num3 < num)
					{
						num = num3;
						double_1 = item2[0];
						double_2 = item2[1];
						result = true;
					}
				}
			}
		}
		return result;
	}

	public static void VUTTDNXrxh2(PartSolid partSolid_0, V3 v3_0, V3 v3_1, List<double[]> list_0)
	{
		List<KeyValuePair<double, int>> list = new List<KeyValuePair<double, int>>();
		foreach (SolidFace face in partSolid_0.Faces)
		{
			double num = V3.Dot(face.Normal, v3_1);
			if (!(Math.Abs(num) >= 1E-09))
			{
				continue;
			}
			List<int> list2 = PolygonTriangulator.t5TTJK2G8mA(face);
			for (int i = 0; i + 2 < list2.Count; i += 3)
			{
				if (AwBTDcT3WOc(v3_0, v3_1, face.Vertices[list2[i]], face.Vertices[list2[i + 1]], face.Vertices[list2[i + 2]], out var double_))
				{
					list.Add(new KeyValuePair<double, int>(double_, (!(num >= 0.0)) ? 1 : (-1)));
					break;
				}
			}
		}
		if (list.Count < 2)
		{
			return;
		}
		list.Sort((KeyValuePair<double, int> a, KeyValuePair<double, int> b) => a.Key.CompareTo(b.Key));
		int num2 = 0;
		double num3 = 0.0;
		foreach (KeyValuePair<double, int> item in list)
		{
			if (item.Value <= 0)
			{
				if (num2 > 0)
				{
					num2--;
					if (num2 == 0 && item.Key - num3 > 1E-06)
					{
						list_0.Add(new double[2] { num3, item.Key });
					}
				}
			}
			else
			{
				if (num2 == 0)
				{
					num3 = item.Key;
				}
				num2++;
			}
		}
	}

	public static bool AwBTDcT3WOc(V3 v3_0, V3 v3_1, V3 v3_2, V3 v3_3, V3 v3_4, out double double_0)
	{
		double_0 = 0.0;
		V3 v = v3_3 - v3_2;
		V3 v2 = v3_4 - v3_2;
		V3 b = V3.Cross(v3_1, v2);
		double num = V3.Dot(v, b);
		if (Math.Abs(num) >= 1E-12)
		{
			double num2 = 1.0 / num;
			V3 a = v3_0 - v3_2;
			double num3 = V3.Dot(a, b) * num2;
			if (!(num3 >= -1E-09) || num3 > 1.000000001)
			{
				return false;
			}
			V3 b2 = V3.Cross(a, v);
			double num4 = V3.Dot(v3_1, b2) * num2;
			if (num4 < -1E-09 || num3 + num4 > 1.000000001)
			{
				return false;
			}
			double_0 = V3.Dot(v2, b2) * num2;
			return true;
		}
		return false;
	}

	public static List<PartSolid> tAsTDTG4WIk(object object_1, IList<PartSolid> ilist_0, List<BoltGripInfo>? infos = null)
	{
		List<PartSolid> list = new List<PartSolid>();
		V3 v = PartPlaneHelper.bT8TZpUt0cK(((BoltGroup)object_1).Plane);
		double num = Math.Max(((BoltGroup)object_1).Diameter, 4.0);
		Iy5TDxU5dOF(num, out var double_, out var double_2, out var double_3);
		double num2 = 0.3 * num + 3.0;
		for (int i = 0; i < ((BoltGroup)object_1).Points.Count; i++)
		{
			V3 v2 = PartPlaneHelper.CspTPVf2uGx(((BoltGroup)object_1).Plane, ((BoltGroup)object_1).Points[i], 0.0);
			bool gripFound;
			if (!(gripFound = kULTDmO9nYO(v2, v, ((BoltGroup)object_1).Depth, ilist_0, out var double_4, out var double_5)) || double_5 - double_4 < 1.0)
			{
				double_4 = ((BoltGroup)object_1).Depth - 10.0;
				double_5 = ((BoltGroup)object_1).Depth + 10.0;
			}
			bool flag;
			double num3 = ((flag = ((BoltGroup)object_1).HeadSide != ThicknessSide.Positive) ? 1 : (-1));
			double num4 = ((!flag) ? double_5 : double_4);
			double num5 = ((!flag) ? double_4 : double_5);
			PartSolid partSolid = new PartSolid
			{
				PartId = ((PartBase)object_1).Id,
				Kind = PartKind.Bolt,
				Tag = ((PartBase)object_1).Name + "#" + (i + 1)
			};
			if (!((BoltGroup)object_1).IsRamsetBolt)
			{
				if (!((BoltGroup)object_1).IsAnchorBolt)
				{
					PartSolid cguYPNTJXhq2BXiUG8vq_ = XgITDUWjPEK(v2, v, double_, num4 - num3 * double_2, num4);
					PartSolid partSolid_2 = FnxTDHwt3cN(v2, v, num / 2.0, num4, num5 + num3 * (double_3 + num2), 16);
					PartSolid partSolid_3 = XgITDUWjPEK(v2, v, double_, num5, num5 + num3 * double_3);
					partSolid.X6KTJfkpw3y(cguYPNTJXhq2BXiUG8vq_, 0);
					partSolid.X6KTJfkpw3y(partSolid_2, 10);
					partSolid.X6KTJfkpw3y(partSolid_3, 20);
					list.Add(partSolid);
					if (infos != null)
					{
						double num6 = Math.Abs(double_5 - double_4) + double_3 + num2;
						infos.Add(new BoltGripInfo
						{
							GroupId = ((PartBase)object_1).Id,
							Index = i,
							GripStart = Math.Min(double_4, double_5),
							GripEnd = Math.Max(double_4, double_5),
							SuggestedLength = Math.Ceiling(num6 / 5.0) * 5.0,
							GripFound = gripFound
						});
					}
					continue;
				}
				if (!OXXTDjNM91O(v2, v, ((BoltGroup)object_1).Depth, ilist_0, out var double_6, out var double_7))
				{
					double_6 = ((BoltGroup)object_1).Depth;
					double_7 = ((BoltGroup)object_1).Depth + 25.0;
				}
				double num7 = Math.Max(double_6, double_7);
				double num8 = Math.Min(double_6, double_7);
				double num9 = Math.Max(4.0, 0.2 * num);
				double double_8 = 1.05 * num;
				double num10 = num7 + num9;
				double num11 = num10 + double_3;
				double num12 = num11 + 0.65 * double_3;
				double double_9 = num12 + 1.1 * num;
				double num13 = Math.Max(3.5 * num, ((BoltGroup)object_1).AnchorEmbedLength);
				double num14 = Math.Max(((BoltGroup)object_1).AnchorHookLength, 0.0);
				double num15 = 1.6 * num;
				double num16 = num8 - num13 + num * 0.5;
				double num17 = ((num14 <= num) ? (num16 - num * 0.5) : (num16 + num15));
				PartSolid partSolid_4 = FnxTDHwt3cN(v2, v, double_8, num7, num10, 16);
				PartSolid partSolid_5 = XgITDUWjPEK(v2, v, double_, num10, num11);
				PartSolid partSolid_6 = XgITDUWjPEK(v2, v, double_, num11, num12);
				PartSolid partSolid_7 = FnxTDHwt3cN(v2, v, num / 2.0, num12, double_9, 16);
				PartSolid partSolid_8 = FnxTDHwt3cN(v2, v, num / 2.0, num17, num7, 16);
				partSolid.X6KTJfkpw3y(partSolid_4, 0);
				partSolid.X6KTJfkpw3y(partSolid_5, 10);
				partSolid.X6KTJfkpw3y(partSolid_6, 20);
				partSolid.X6KTJfkpw3y(partSolid_7, 30);
				partSolid.X6KTJfkpw3y(partSolid_8, 35);
				if (!(num14 <= num))
				{
					V3 v3 = PartPlaneHelper.yRxTZtIs2jy(((BoltGroup)object_1).Plane);
					double num18 = ((((BoltGroup)object_1).Points[i].X < 0.0) ? (-1.0) : 1.0);
					V3 v4 = v3 * num18;
					PartSolid partSolid_9 = th8TDLifMkI(v2 + v * num17 + v4 * num15, v, v4, num15, num / 2.0, 6, 16, 40);
					partSolid.X6KTJfkpw3y(partSolid_9, 40);
					double num19 = Math.Max(1.5 * num, num14 - num15);
					PartSolid partSolid_10 = FnxTDHwt3cN(v2 + v * num16, v4, num / 2.0, num15, num15 + num19, 16);
					partSolid.X6KTJfkpw3y(partSolid_10, 45);
				}
				list.Add(partSolid);
				if (infos != null)
				{
					double num20 = num13 + (num7 - num8) + num9 + 1.65 * double_3 + 1.1 * num;
					infos.Add(new BoltGripInfo
					{
						GroupId = ((PartBase)object_1).Id,
						Index = i,
						GripStart = num8,
						GripEnd = num7,
						SuggestedLength = Math.Ceiling(num20 / 10.0) * 10.0,
						GripFound = true
					});
				}
			}
			else
			{
				if (!OXXTDjNM91O(v2, v, ((BoltGroup)object_1).Depth, ilist_0, out var double_10, out var double_11))
				{
					double_10 = ((BoltGroup)object_1).Depth - 8.0;
					double_11 = ((BoltGroup)object_1).Depth + 8.0;
				}
				double num21 = ((!flag) ? (-1.0) : 1.0);
				double num22 = ((num21 <= 0.0) ? Math.Min(double_10, double_11) : Math.Max(double_10, double_11));
				double num23 = ((num21 <= 0.0) ? Math.Max(double_10, double_11) : Math.Min(double_10, double_11));
				double num24 = Math.Max(3.5, 0.18 * num);
				double double_12 = 1.05 * num;
				double num25 = num22 + num21 * num24;
				double num26 = num25 + num21 * double_3;
				double val = num26 + num21 * (0.95 * num);
				double num27 = Math.Max(3.5 * num, ((BoltGroup)object_1).AnchorEmbedLength);
				double val2 = num23 - num21 * num27;
				double val3 = num23 - num21 * (0.28 * num27);
				double val4 = num23 - num21 * (0.68 * num27);
				PartSolid partSolid_11 = FnxTDHwt3cN(v2, v, double_12, Math.Min(num22, num25), Math.Max(num22, num25), 16);
				PartSolid partSolid_12 = XgITDUWjPEK(v2, v, double_, Math.Min(num25, num26), Math.Max(num25, num26));
				PartSolid partSolid_13 = FnxTDHwt3cN(v2, v, num / 2.0, Math.Min(val2, val), Math.Max(val2, val), 16);
				PartSolid partSolid_14 = FnxTDHwt3cN(v2, v, 0.65 * num, Math.Min(val3, val4), Math.Max(val3, val4), 16);
				partSolid.X6KTJfkpw3y(partSolid_11, 0);
				partSolid.X6KTJfkpw3y(partSolid_12, 10);
				partSolid.X6KTJfkpw3y(partSolid_13, 30);
				partSolid.X6KTJfkpw3y(partSolid_14, 35);
				list.Add(partSolid);
				if (infos != null)
				{
					double num28 = num27 + Math.Abs(num22 - num23) + num24 + double_3 + 0.95 * num;
					infos.Add(new BoltGripInfo
					{
						GroupId = ((PartBase)object_1).Id,
						Index = i,
						GripStart = Math.Min(double_10, double_11),
						GripEnd = Math.Max(double_10, double_11),
						SuggestedLength = Math.Ceiling(num28 / 5.0) * 5.0,
						GripFound = true
					});
				}
			}
		}
		return list;
	}

	public static PartSolid McoTD3OO4Y4(object object_1)
	{
		PartSolid partSolid = new PartSolid
		{
			PartId = ((PartBase)object_1).Id,
			Kind = PartKind.Weld,
			Tag = ((PartBase)object_1).Name
		};
		double num = Math.Max(((WeldPart)object_1).Size, 1.0);
		V3 v = ((WeldPart)object_1).Leg1Dir.Normalize() * num;
		V3 v2 = ((WeldPart)object_1).Leg2Dir.Normalize() * num;
		V3 v3 = ((WeldPart)object_1).End - ((WeldPart)object_1).Start;
		if (!(v3.Length >= 1E-06) || v.Length < 1E-06 || v2.Length < 1E-06)
		{
			return partSolid;
		}
		V3 start = ((WeldPart)object_1).Start;
		V3 v4 = ((WeldPart)object_1).Start + v;
		V3 v5 = ((WeldPart)object_1).Start + v2;
		V3 v6 = start + v3;
		V3 v7 = v4 + v3;
		V3 v8 = v5 + v3;
		V3 v3_ = (start + v4 + v5 + v6 + v7 + v8) / 6.0;
		EFMTDZQeDXY(partSolid, new List<V3> { start, v4, v5 }, v3_);
		EFMTDZQeDXY(partSolid, new List<V3> { v6, v7, v8 }, v3_);
		EFMTDZQeDXY(partSolid, new List<V3> { start, v4, v7, v6 }, v3_);
		EFMTDZQeDXY(partSolid, new List<V3> { v4, v5, v8, v7 }, v3_);
		EFMTDZQeDXY(partSolid, new List<V3> { v5, start, v6, v8 }, v3_);
		return partSolid;
	}

	private static void EFMTDZQeDXY(PartSolid partSolid_0, List<V3> list_0, V3 v3_0)
	{
		V3 a = SolidFace.pWLTJDr1fdQ(list_0);
		V3 zero = V3.Zero;
		foreach (V3 item in list_0)
		{
			zero += item;
		}
		zero /= (double)list_0.Count;
		if (V3.Dot(a, zero - v3_0) < 0.0)
		{
			list_0.Reverse();
		}
		partSolid_0.vMZTJ2S4Chp(list_0);
	}

	public static List<PartSolid> bJOTDP10Tg5(ConnectionModel connectionModel_0, List<BoltGripInfo>? boltInfos = null)
	{
		List<PartSolid> list = new List<PartSolid>();
		List<PartSolid> list2 = new List<PartSolid>();
		foreach (MemberPart member in connectionModel_0.Members)
		{
			if (!(member.Length < 1.0))
			{
				PartSolid item = bpITDeJ05uv(member);
				list.Add(item);
				list2.Add(item);
			}
		}
		foreach (PlatePart plate in connectionModel_0.Plates)
		{
			if (plate.Outline.Count >= 3)
			{
				PartSolid partSolid = NmDTD9fiyZr(plate);
				if (partSolid.Faces.Count != 0)
				{
					list.Add(partSolid);
					list2.Add(partSolid);
				}
			}
		}
		foreach (BoltGroup bolt in connectionModel_0.Bolts)
		{
			list.AddRange(tAsTDTG4WIk(bolt, list2, boltInfos));
		}
		foreach (WeldPart weld in connectionModel_0.Welds)
		{
			PartSolid partSolid2 = McoTD3OO4Y4(weld);
			if (partSolid2.Faces.Count > 0)
			{
				list.Add(partSolid2);
			}
		}
		return list;
	}

	public static List<EnCbf1hPFLQchpxxOReX> Qb5TDRoqHdd(PartSolid partSolid_0, PartSolid partSolid_1, double double_0 = 3.0)
	{
		List<EnCbf1hPFLQchpxxOReX> list = new List<EnCbf1hPFLQchpxxOReX>();
		if (partSolid_0 == null || partSolid_1 == null || partSolid_0.Faces.Count == 0 || partSolid_1.Faces.Count == 0)
		{
			return list;
		}
		g29TDJSYp5O(partSolid_0, partSolid_1, double_0, list);
		g29TDJSYp5O(partSolid_1, partSolid_0, double_0, list);
		List<EnCbf1hPFLQchpxxOReX> list2 = new List<EnCbf1hPFLQchpxxOReX>();
		foreach (EnCbf1hPFLQchpxxOReX item in list.OrderByDescending((EnCbf1hPFLQchpxxOReX c) => (c.End - c.D8thPY1kiEo).Length))
		{
			double length = (item.End - item.D8thPY1kiEo).Length;
			if (length < 16.0)
			{
				continue;
			}
			V3 v = (item.D8thPY1kiEo + item.End) * 0.5;
			V3 a = (item.End - item.D8thPY1kiEo).Normalize();
			bool flag = false;
			foreach (EnCbf1hPFLQchpxxOReX item2 in list2)
			{
				V3 v2 = (item2.End - item2.D8thPY1kiEo).Normalize();
				if (Math.Abs(V3.Dot(a, v2)) < 0.96)
				{
					continue;
				}
				V3 v3 = (item2.D8thPY1kiEo + item2.End) * 0.5;
				V3 v4 = v - v3;
				double length2 = (v4 - v2 * V3.Dot(v4, v2)).Length;
				double val = V3.Dot(item.D8thPY1kiEo - item2.D8thPY1kiEo, v2);
				double val2 = V3.Dot(item.End - item2.D8thPY1kiEo, v2);
				double val3 = Math.Min(val, val2);
				double val4 = Math.Max(val, val2);
				double length3 = (item2.End - item2.D8thPY1kiEo).Length;
				if (Math.Min(length3, val4) - Math.Max(0.0, val3) > length * 0.5)
				{
					if (!(length2 >= 3.5))
					{
						flag = true;
						break;
					}
					if (length2 <= 18.0 && !(length >= length3 * 0.85))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	private static void g29TDJSYp5O(PartSolid partSolid_0, PartSolid partSolid_1, double double_0, List<EnCbf1hPFLQchpxxOReX> list_0)
	{
		partSolid_0.viQTJIvH7Jj(out var v3_, out var v3_2);
		partSolid_1.viQTJIvH7Jj(out var v3_3, out var v3_4);
		if (!(v3_2.X + double_0 >= v3_3.X) || v3_4.X + double_0 < v3_.X || v3_2.Y + double_0 < v3_3.Y || v3_4.Y + double_0 < v3_.Y || v3_2.Z + double_0 < v3_3.Z || !(v3_4.Z + double_0 >= v3_.Z))
		{
			return;
		}
		foreach (SolidFace face in partSolid_0.Faces)
		{
			if (face.Vertices.Count < 3)
			{
				continue;
			}
			V3 normal = face.Normal;
			if (!(normal.Length >= 0.5))
			{
				continue;
			}
			int count = face.Vertices.Count;
			for (int i = 0; i < count; i++)
			{
				V3 v = face.Vertices[i];
				V3 v2 = face.Vertices[(i + 1) % count];
				if (!((v2 - v).Length >= 16.0))
				{
					continue;
				}
				foreach (SolidFace face2 in partSolid_1.Faces)
				{
					if (face2.Vertices.Count < 3)
					{
						continue;
					}
					V3 normal2 = face2.Normal;
					if (normal2.Length < 0.5 || Math.Abs(V3.Dot(normal, normal2)) > 0.85)
					{
						continue;
					}
					double value = V3.Dot(v - face2.Vertices[0], normal2);
					double value2 = V3.Dot(v2 - face2.Vertices[0], normal2);
					if (Math.Abs(value) > double_0 || Math.Abs(value2) > double_0 || !aCcTDbvZ1hl(v, v2, face2, double_0, out var v3_5, out var v3_6) || (v3_6 - v3_5).Length < 16.0)
					{
						continue;
					}
					V3 zero = V3.Zero;
					foreach (V3 vertex in face.Vertices)
					{
						zero += vertex;
					}
					zero /= (double)face.Vertices.Count;
					if (V3.Dot(zero - v3_5, normal2) < 0.0 - double_0)
					{
						continue;
					}
					V3 v3 = (v3_5 + v3_6) * 0.5;
					V3 v4 = (v3_6 - v3_5).Normalize();
					V3 v5 = (normal - v4 * V3.Dot(normal, v4)).Normalize();
					V3 v6 = (normal2 - v4 * V3.Dot(normal2, v4)).Normalize();
					if (v5.Length < 0.3 || v6.Length < 0.3)
					{
						continue;
					}
					if (!(V3.Dot(zero - v3, v6) >= 0.0))
					{
						v6 = -v6;
					}
					if (!(V3.Dot(v5, normal) >= 0.0))
					{
						v5 = -v5;
					}
					V3 v3_7 = v3 + v5 * 3.5;
					if (!n1gTDDn85nS(face2, v3_7, double_0 + 1.5))
					{
						continue;
					}
					V3 v3_8 = v3 + v5 * 3.0 + v6 * 3.0;
					if (!mPUTDBlO4b0(partSolid_0, v3_8) && !mPUTDBlO4b0(partSolid_1, v3_8))
					{
						V3 v3_9 = v3 - v5 * 1.5 + v6 * 2.0;
						V3 v3_10 = v3 + v5 * 2.0 - normal2 * 1.5;
						if (mPUTDBlO4b0(partSolid_0, v3_9) && mPUTDBlO4b0(partSolid_1, v3_10))
						{
							list_0.Add(new EnCbf1hPFLQchpxxOReX
							{
								D8thPY1kiEo = new V3(Math.Round(v3_5.X, 1), Math.Round(v3_5.Y, 1), Math.Round(v3_5.Z, 1)),
								End = new V3(Math.Round(v3_6.X, 1), Math.Round(v3_6.Y, 1), Math.Round(v3_6.Z, 1)),
								roVhPdZvsX8 = v5,
								U60hPpQVymZ = v6
							});
						}
					}
				}
			}
		}
	}

	private static bool n1gTDDn85nS(SolidFace solidFace_0, V3 v3_0, double double_0)
	{
		V3 normal = solidFace_0.Normal;
		if (Math.Abs(V3.Dot(v3_0 - solidFace_0.Vertices[0], normal)) <= double_0)
		{
			V3 b = V3.Cross((Math.Abs(normal.Z) >= 0.9) ? V3.UnitX : V3.UnitZ, normal).Normalize();
			V3 b2 = V3.Cross(normal, b).Normalize();
			V3 v = solidFace_0.Vertices[0];
			List<V2> list = new List<V2>(solidFace_0.Vertices.Count);
			foreach (V3 vertex in solidFace_0.Vertices)
			{
				list.Add(new V2(V3.Dot(vertex - v, b), V3.Dot(vertex - v, b2)));
			}
			V2 v2_ = new V2(V3.Dot(v3_0 - v, b), V3.Dot(v3_0 - v, b2));
			return Tt4TDvRyZVD(list, v2_, double_0);
		}
		return false;
	}

	private static bool aCcTDbvZ1hl(V3 v3_0, V3 v3_1, SolidFace solidFace_0, double double_0, out V3 v3_2, out V3 v3_3)
	{
		v3_2 = v3_0;
		v3_3 = v3_1;
		V3 normal = solidFace_0.Normal;
		V3 a = ((Math.Abs(normal.Z) >= 0.9) ? V3.UnitX : V3.UnitZ);
		V3 kMahPzJWHUj = V3.Cross(a, normal).Normalize();
		V3 FGkhRV5ZxaL = V3.Cross(normal, kMahPzJWHUj).Normalize();
		V3 uLChPtQQdhc = solidFace_0.Vertices[0];
		List<V2> list = new List<V2>(solidFace_0.Vertices.Count);
		foreach (V3 vertex in solidFace_0.Vertices)
		{
			list.Add(BMgTD6S0IUu(vertex));
		}
		V2 v = BMgTD6S0IUu(v3_0);
		V2 v2 = BMgTD6S0IUu(v3_1);
		V2 v3 = v2 - v;
		double num = V2.Dot(v3, v3);
		if (num >= 0.0001)
		{
			List<double> list2 = new List<double> { 0.0, 1.0 };
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				V2 v4 = list[i];
				V2 v2_ = list[(i + 1) % count];
				if (Polygon2DUtils.DIRTJ34tn3f(v, v2, v4, v2_, out var v2_2, double_0))
				{
					double item = Polygon2DUtils.LIQTJ9ofBZV(V2.Dot(v2_2 - v, v3) / num, 0.0, 1.0);
					list2.Add(item);
				}
				double num2 = Polygon2DUtils.LIQTJ9ofBZV(V2.Dot(v4 - v, v3) / num, 0.0, 1.0);
				V2 v5 = v + v3 * num2;
				if (!((v4 - v5).Length > double_0 + 0.5))
				{
					list2.Add(num2);
				}
			}
			list2.Sort();
			double num3 = -1.0;
			double num4 = -1.0;
			double num5 = 0.0;
			double num6 = -1.0;
			double num7 = -1.0;
			for (int j = 0; j + 1 < list2.Count; j++)
			{
				double num8 = list2[j];
				double num9 = list2[j + 1];
				if (num9 - num8 < 1E-05)
				{
					continue;
				}
				V2 v2_3 = v + v3 * (0.5 * (num8 + num9));
				if (!Tt4TDvRyZVD(list, v2_3, double_0))
				{
					num6 = -1.0;
					continue;
				}
				if (num6 < 0.0)
				{
					num6 = num8;
				}
				num7 = num9;
				if (num7 - num6 > num5)
				{
					num5 = num7 - num6;
					num3 = num6;
					num4 = num7;
				}
			}
			if (!(num3 < 0.0) && num4 > num3)
			{
				v3_2 = v3_0 + (v3_1 - v3_0) * num3;
				v3_3 = v3_0 + (v3_1 - v3_0) * num4;
				return true;
			}
			return false;
		}
		return false;
		V2 BMgTD6S0IUu(V3 v6)
		{
			return new V2(V3.Dot(v6 - uLChPtQQdhc, kMahPzJWHUj), V3.Dot(v6 - uLChPtQQdhc, FGkhRV5ZxaL));
		}
	}

	private static bool Tt4TDvRyZVD(IList<V2> ilist_0, V2 v2_0, double double_0)
	{
		if (!Polygon2DUtils.RILTJjwnsS3(ilist_0, v2_0))
		{
			int count = ilist_0.Count;
			for (int i = 0; i < count; i++)
			{
				if (!(Polygon2DUtils.fGVTJNIAcap(v2_0, ilist_0[i], ilist_0[(i + 1) % count]) > double_0))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public static bool mPUTDBlO4b0(PartSolid partSolid_0, V3 v3_0)
	{
		partSolid_0.viQTJIvH7Jj(out var v3_1, out var v3_2);
		if (!(v3_0.X >= v3_1.X) || v3_0.X > v3_2.X || v3_0.Y < v3_1.Y || v3_0.Y > v3_2.Y || v3_0.Z < v3_1.Z || !(v3_0.Z <= v3_2.Z))
		{
			return false;
		}
		List<double[]> list = new List<double[]>();
		VUTTDNXrxh2(v3_1: new V3(0.57735027, 0.53452248, 0.6172134), partSolid_0: partSolid_0, v3_0: v3_0, list_0: list);
		foreach (double[] item in list)
		{
			if (item[0] < -0.15 && !(item[1] <= 0.15))
			{
				return true;
			}
		}
		return false;
	}

	public static bool DRlTDGW78tM(IList<PartSolid> ilist_0, PartPlane partPlane_0, V2 v2_0, V2 v2_1, double double_0, out EnCbf1hPFLQchpxxOReX enCbf1hPFLQchpxxOReX_0)
	{
		enCbf1hPFLQchpxxOReX_0 = default;
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return false;
		}
		V2 v = v2_1 - v2_0;
		double length = v.Length;
		if (length >= 1.0)
		{
			V2 a = v * (1.0 / length);
			V2 v2 = (v2_0 + v2_1) * 0.5;
			List<PartSolid> list = ilist_0.Where((PartSolid s) => s.Kind == PartKind.Member || s.Kind == PartKind.Plate).ToList();
			List<EnCbf1hPFLQchpxxOReX> list2 = new List<EnCbf1hPFLQchpxxOReX>();
			for (int num = 0; num < list.Count; num++)
			{
				for (int num2 = num + 1; num2 < list.Count; num2++)
				{
					list2.AddRange(Qb5TDRoqHdd(list[num], list[num2], 3.5));
				}
			}
			double num3 = double.MaxValue;
			bool flag = false;
			foreach (EnCbf1hPFLQchpxxOReX item in list2)
			{
				V2 v3 = PartPlaneHelper.Project(partPlane_0, item.D8thPY1kiEo);
				V2 v4 = PartPlaneHelper.Project(partPlane_0, item.End);
				V2 v5 = v4 - v3;
				double length2 = v5.Length;
				if (length2 < 4.0)
				{
					continue;
				}
				V2 b = v5 * (1.0 / length2);
				if (Math.Abs(V2.Dot(a, b)) < 0.9)
				{
					continue;
				}
				V2 v6 = v2 - (v3 + v4) * 0.5;
				double num4 = Math.Abs(v6.X * (0.0 - b.Y) + v6.Y * b.X);
				if (num4 > 30.0)
				{
					continue;
				}
				double num5 = V2.Dot(v2_0 - v3, b);
				double num6 = V2.Dot(v2_1 - v3, b);
				double val = Math.Min(num5, num6);
				double val2 = Math.Max(num5, num6);
				double num7 = Math.Min(length2, val2) - Math.Max(0.0, val);
				if (num7 < -15.0)
				{
					continue;
				}
				double num8 = Math.Abs(0.5 * (PartPlaneHelper.gK4TPnATRBh(partPlane_0, item.D8thPY1kiEo) + PartPlaneHelper.gK4TPnATRBh(partPlane_0, item.End)) - double_0);
				double num9 = num4 * 3.0 + Math.Max(0.0, 0.0 - num7) + num8 * 0.05;
				if (num9 < num3)
				{
					num3 = num9;
					flag = true;
					double num10 = Polygon2DUtils.LIQTJ9ofBZV(num5 / length2, 0.0, 1.0);
					double num11 = Polygon2DUtils.LIQTJ9ofBZV(num6 / length2, 0.0, 1.0);
					if (!(Math.Abs(num11 - num10) * length2 >= 12.0))
					{
						num10 = 0.0;
						num11 = 1.0;
					}
					V3 v7 = item.D8thPY1kiEo + (item.End - item.D8thPY1kiEo) * num10;
					V3 v8 = item.D8thPY1kiEo + (item.End - item.D8thPY1kiEo) * num11;
					enCbf1hPFLQchpxxOReX_0 = new EnCbf1hPFLQchpxxOReX
					{
						D8thPY1kiEo = new V3(Math.Round(v7.X, 1), Math.Round(v7.Y, 1), Math.Round(v7.Z, 1)),
						End = new V3(Math.Round(v8.X, 1), Math.Round(v8.Y, 1), Math.Round(v8.Z, 1)),
						roVhPdZvsX8 = item.roVhPdZvsX8,
						U60hPpQVymZ = item.U60hPpQVymZ
					};
				}
			}
			if (!flag)
			{
				double num12 = double.MaxValue;
				{
					foreach (PartSolid item2 in list)
					{
						foreach (SharedFaceEdge item3 in item2.MycTJSUZ9kr())
						{
							if (item3.jTbTJ6yx2FT)
							{
								continue;
							}
							V2 v9 = PartPlaneHelper.Project(partPlane_0, item3.A);
							V2 v10 = PartPlaneHelper.Project(partPlane_0, item3.B);
							V2 v11 = v10 - v9;
							double length3 = v11.Length;
							if (length3 < 8.0)
							{
								continue;
							}
							V2 b2 = v11 * (1.0 / length3);
							if (Math.Abs(V2.Dot(a, b2)) < 0.92)
							{
								continue;
							}
							V2 v12 = v2 - (v9 + v10) * 0.5;
							double num13 = Math.Abs(v12.X * (0.0 - b2.Y) + v12.Y * b2.X);
							if (num13 > 20.0)
							{
								continue;
							}
							double num14 = V2.Dot(v2_0 - v9, b2);
							double num15 = V2.Dot(v2_1 - v9, b2);
							if (!(Math.Min(length3, Math.Max(num14, num15)) - Math.Max(0.0, Math.Min(num14, num15)) < 5.0))
							{
								double num16 = 0.5 * (PartPlaneHelper.gK4TPnATRBh(partPlane_0, item3.A) + PartPlaneHelper.gK4TPnATRBh(partPlane_0, item3.B));
								double num17 = num13 * 3.0 + Math.Abs(num16 - double_0) * 0.08 + ((item2.Kind != PartKind.Plate) ? 5.0 : 0.0);
								if (num17 < num12)
								{
									num12 = num17;
									double num18 = Polygon2DUtils.LIQTJ9ofBZV(num14 / length3, 0.0, 1.0);
									double num19 = Polygon2DUtils.LIQTJ9ofBZV(num15 / length3, 0.0, 1.0);
									V3 v13 = item3.A + (item3.B - item3.A) * num18;
									V3 v14 = item3.A + (item3.B - item3.A) * num19;
									V3 v15 = ((item3.F0 >= 0 && item3.F0 < item2.Faces.Count) ? item2.Faces[item3.F0].Normal : PartPlaneHelper.bT8TZpUt0cK(partPlane_0));
									V2 v16 = new V2(0.0 - a.Y, a.X);
									V3 u60hPpQVymZ = PartPlaneHelper.yRxTZtIs2jy(partPlane_0) * v16.X + PartPlaneHelper.hgkTZzDFgQu(partPlane_0) * v16.Y;
									enCbf1hPFLQchpxxOReX_0 = new EnCbf1hPFLQchpxxOReX
									{
										D8thPY1kiEo = new V3(Math.Round(v13.X, 1), Math.Round(v13.Y, 1), Math.Round(v13.Z, 1)),
										End = new V3(Math.Round(v14.X, 1), Math.Round(v14.Y, 1), Math.Round(v14.Z, 1)),
										roVhPdZvsX8 = ((v15.Length <= 0.5) ? PartPlaneHelper.bT8TZpUt0cK(partPlane_0) : v15),
										U60hPpQVymZ = u60hPpQVymZ
									};
									flag = true;
								}
							}
						}
					}
					return flag;
				}
			}
			return true;
		}
		return false;
	}

	public static int uYuTDh79Mi8(ConnectionModel connectionModel_0)
	{
		if (connectionModel_0 == null || connectionModel_0.Welds.Count == 0)
		{
			return 0;
		}
		List<PartSolid> list = new List<PartSolid>();
		foreach (MemberPart member in connectionModel_0.Members)
		{
			if (member.Length >= 1.0)
			{
				list.Add(bpITDeJ05uv(member));
			}
		}
		foreach (PlatePart plate in connectionModel_0.Plates)
		{
			if (plate.Outline.Count >= 3)
			{
				PartSolid partSolid = NmDTD9fiyZr(plate);
				if (partSolid.Faces.Count > 0)
				{
					list.Add(partSolid);
				}
			}
		}
		if (list.Count >= 2)
		{
			List<EnCbf1hPFLQchpxxOReX> list2 = new List<EnCbf1hPFLQchpxxOReX>();
			for (int i = 0; i < list.Count; i++)
			{
				for (int j = i + 1; j < list.Count; j++)
				{
					list2.AddRange(Qb5TDRoqHdd(list[i], list[j], 3.5));
				}
			}
			if (list2.Count != 0)
			{
				int num = 0;
				{
					foreach (WeldPart weld in connectionModel_0.Welds)
					{
						if (weld.Length < 2.0)
						{
							continue;
						}
						V3 v = (weld.Start + weld.End) * 0.5;
						int num2 = 0;
						foreach (PartSolid item in list)
						{
							bool flag = false;
							foreach (SolidFace face in item.Faces)
							{
								if (face.Vertices.Count >= 3 && n1gTDDn85nS(face, v, 4.0))
								{
									flag = true;
									break;
								}
							}
							if (flag)
							{
								num2++;
							}
						}
						if (num2 >= 2)
						{
							continue;
						}
						V3 a = (weld.End - weld.Start).Normalize();
						double num3 = 140.0;
						EnCbf1hPFLQchpxxOReX? enCbf1hPFLQchpxxOReX = null;
						foreach (EnCbf1hPFLQchpxxOReX item2 in list2)
						{
							V3 b = (item2.End - item2.D8thPY1kiEo).Normalize();
							if (!(Math.Abs(V3.Dot(a, b)) < 0.92))
							{
								V3 v2 = (item2.D8thPY1kiEo + item2.End) * 0.5;
								double length = (v - v2).Length;
								if (length < num3)
								{
									num3 = length;
									enCbf1hPFLQchpxxOReX = item2;
								}
							}
						}
						if (enCbf1hPFLQchpxxOReX.HasValue)
						{
							EnCbf1hPFLQchpxxOReX value = enCbf1hPFLQchpxxOReX.Value;
							weld.Start = value.D8thPY1kiEo;
							weld.End = value.End;
							weld.Leg1Dir = value.roVhPdZvsX8;
							weld.Leg2Dir = value.U60hPpQVymZ;
							weld.NotifyGeometryChanged();
							num++;
						}
					}
					return num;
				}
			}
			return 0;
		}
		return 0;
	}

	public static bool RvHTDwJSSy9(IList<PartSolid> ilist_0, V3 v3_0, V3 v3_1, double double_0, out EnCbf1hPFLQchpxxOReX enCbf1hPFLQchpxxOReX_0, out string string_0)
	{
		enCbf1hPFLQchpxxOReX_0 = default;
		string_0 = string.Empty;
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return false;
		}
		V3 v3_2 = v3_1.Normalize();
		double num = double_0;
		bool result = false;
		foreach (PartSolid item in ilist_0)
		{
			if (item.Kind == PartKind.Bolt || item.Kind == PartKind.Weld)
			{
				continue;
			}
			foreach (SharedFaceEdge item2 in item.MycTJSUZ9kr())
			{
				if (item2.jTbTJ6yx2FT || (item2.B - item2.A).Length < 12.0)
				{
					continue;
				}
				double num2 = tJlTDQnBiMa(v3_0, v3_2, item2.A, item2.B, out var v3_3);
				if (!(num2 < num))
				{
					continue;
				}
				num = num2;
				string_0 = item.PartId;
				result = true;
				V3 v = (item2.B - item2.A).Normalize();
				V3 v2 = ((item2.F0 >= 0 && item2.F0 < item.Faces.Count) ? item.Faces[item2.F0].Normal : V3.UnitY);
				V3 v3 = ((item2.F1 >= 0 && item2.F1 < item.Faces.Count) ? item.Faces[item2.F1].Normal : V3.UnitZ);
				V3 v4 = ((v2.Length <= 0.5) ? V3.UnitY : v2);
				V3 v5 = ((v3.Length <= 0.5) ? V3.UnitZ : v3);
				foreach (PartSolid item3 in ilist_0)
				{
					if (item3 == item || item3.Kind == PartKind.Bolt || item3.Kind == PartKind.Weld)
					{
						continue;
					}
					foreach (SolidFace face in item3.Faces)
					{
						if (face.Vertices.Count >= 3 && n1gTDDn85nS(face, v3_3, 3.5) && !(Math.Abs(V3.Dot(v, face.Normal)) >= 0.25))
						{
							V3 v6 = ((!(v2.Length <= 0.5) && !(Math.Abs(V3.Dot(v2, face.Normal)) >= 0.85)) ? v2 : v3);
							if (!(v6.Length <= 0.5))
							{
								v4 = (v6 - v * V3.Dot(v6, v)).Normalize();
								v5 = (face.Normal - v * V3.Dot(face.Normal, v)).Normalize();
							}
							break;
						}
					}
				}
				enCbf1hPFLQchpxxOReX_0 = new EnCbf1hPFLQchpxxOReX
				{
					D8thPY1kiEo = new V3(Math.Round(item2.A.X, 1), Math.Round(item2.A.Y, 1), Math.Round(item2.A.Z, 1)),
					End = new V3(Math.Round(item2.B.X, 1), Math.Round(item2.B.Y, 1), Math.Round(item2.B.Z, 1)),
					roVhPdZvsX8 = ((v4.Length <= 0.3) ? V3.UnitY : v4),
					U60hPpQVymZ = ((v5.Length <= 0.3) ? V3.UnitZ : v5)
				};
			}
		}
		return result;
	}

	private static double tJlTDQnBiMa(V3 v3_0, V3 v3_1, V3 v3_2, V3 v3_3, out V3 v3_4)
	{
		V3 v = v3_3 - v3_2;
		V3 b = v3_2 - v3_0;
		double num = V3.Dot(v, v);
		double num2 = V3.Dot(v, v3_1);
		double num3 = V3.Dot(v3_1, v3_1);
		double num4 = V3.Dot(v, b);
		double num5 = V3.Dot(v3_1, b);
		double num6 = num * num3 - num2 * num2;
		double num7 = ((num6 >= 1E-06) ? Polygon2DUtils.LIQTJ9ofBZV((num2 * num5 - num3 * num4) / num6, 0.0, 1.0) : 0.5);
		v3_4 = v3_2 + v * num7;
		double num8 = V3.Dot(v3_4 - v3_0, v3_1);
		V3 v2 = v3_0 + v3_1 * num8;
		return (v3_4 - v2).Length;
	}

	internal static bool rvqXV8rxODiGymskbMSl()
	{
		return KoadOBrx7u7JdpOudNyw == null;
	}
}

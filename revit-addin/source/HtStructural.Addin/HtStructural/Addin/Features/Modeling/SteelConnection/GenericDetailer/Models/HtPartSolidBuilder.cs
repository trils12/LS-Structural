using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal static class HtPartSolidBuilder
{
	internal enum MemberProfileKind
	{
		ISection,
		CSection,
		ZSection,
		LSection,
		RoundRod,
		BoxTube
	}

	private struct Euidi8JAflHelHhijf37
	{
		public int Pj0JAIel01o;

		public double T;

		public double GZVJAySNfwF;

		public double sbkJASNJhRM;
	}

	private sealed class imwr4LJAWJuZSTbO4S8g
	{
		public V2 dmrJA843Otn;

		public double Radius;

		public List<V3> yMyJA5nrrOw = new List<V3>();

		private static object otf4iWfvN8LH4Kmf2lT6;

		internal static bool Vb1ROCfvcPoYxFE5qHCJ()
		{
			return otf4iWfvN8LH4Kmf2lT6 == null;
		}
	}

	private sealed class jjQPf4JAu8OjTF9WeSVb
	{
		public List<V3> sBkJA1YIq5e = new List<V3>();

		public List<V3> o7gJA7kxrWh = new List<V3>();

		public V3 sUKJAOAOJU4;

		internal static object PV9QiKfv3A3M7LxJ8tBr;

		internal static bool ra6wPVfvZDE0MasLnxht()
		{
			return PV9QiKfv3A3M7LxJ8tBr == null;
		}
	}

	internal static object BqfgrEQ5KIrJNq8u0TIN;

	public static PartSolid RUOMwCVryiR(HtPart htPart_0, bool bool_0 = true)
	{
		if (htPart_0 == null)
		{
			throw new ArgumentNullException("part");
		}
		PartSolid partSolid;
		switch (htPart_0.Kind)
		{
		default:
			throw new NotSupportedException("Kernel chua ho tro loai part: " + htPart_0.Kind);
		case HtPartKind.Beam:
		case HtPartKind.Column:
			partSolid = OCOMwcEO9jk(htPart_0);
			goto IL_0011;
		case HtPartKind.Plate:
			partSolid = kBZMwm4MtxH(htPart_0);
			goto IL_0011;
		case HtPartKind.BoltGroup:
			{
				return GcTMwl4wfci(htPart_0);
			}
			IL_0011:
			if (bool_0 && htPart_0.Holes != null && htPart_0.Holes.Count > 0 && !string.Equals(htPart_0.Role, "Weld", StringComparison.OrdinalIgnoreCase) && !string.Equals(htPart_0.Role, "SagRod", StringComparison.OrdinalIgnoreCase))
			{
				Fx5MwGCxhMS(partSolid, htPart_0.Holes);
			}
			return partSolid;
		}
	}

	internal static List<HtHole3D> docMwipZsVL(HtPart htPart_0)
	{
		List<HtHole3D> list = new List<HtHole3D>();
		if (htPart_0 == null || htPart_0.Kind != HtPartKind.BoltGroup || htPart_0.Section == null)
		{
			return list;
		}
		if (htPart_0.LengthMm >= 1.0)
		{
			PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart_0);
			e7dMwe4sAAE(htPart_0, partAxisFrame, out var v3_, out var v3_2);
			hHXMwx8xrng(htPart_0, out var int_, out var double_, out var bool_);
			double diameterMm = double_ + ((!(htPart_0.BoltHoleToleranceMm <= 0.05)) ? htPart_0.BoltHoleToleranceMm : ((!bool_) ? 2.0 : 4.0));
			V3 axis = partAxisFrame.Axis;
			V3 v = (partAxisFrame.Start + partAxisFrame.End) * 0.5;
			if (bool_ && htPart_0.LengthMm >= 140.0)
			{
				v = partAxisFrame.End - axis * 35.0;
			}
			if (htPart_0.BoltPoints2D == null || htPart_0.BoltPoints2D.Count <= 0)
			{
				double num = Math.Max(0.0, htPart_0.Section.TopFlangeWidthStart);
				double num2 = Math.Max(0.0, htPart_0.Section.DepthStart);
				int num3;
				int num4;
				if (int_ > 1)
				{
					if (num2 > double_ * 2.2 || !(num > double_ * 2.2))
					{
						if (num > double_ * 2.2 || !(num2 > double_ * 2.2))
						{
							num3 = 2;
							num4 = Math.Max(1, (int_ + 1) / 2);
						}
						else
						{
							num3 = 1;
							num4 = int_;
						}
					}
					else
					{
						num3 = int_;
						num4 = 1;
					}
				}
				else
				{
					num3 = 1;
					num4 = 1;
				}
				double num5 = ((num3 <= 1) ? 0.0 : Math.Max(double_ * 3.0, num * 0.72));
				double num6 = ((num4 <= 1) ? 0.0 : Math.Max(double_ * 2.8 * (double)(num4 - 1), num2 * 0.78));
				for (int i = 0; i < num3; i++)
				{
					double num7 = ((num3 != 1) ? (-0.5 * num5 + num5 * (double)i / (double)(num3 - 1)) : 0.0);
					for (int j = 0; j < num4; j++)
					{
						double num8 = ((num4 != 1) ? (-0.5 * num6 + num6 * (double)j / (double)(num4 - 1)) : 0.0);
						V3 v2 = v + v3_ * num7 + v3_2 * num8;
						list.Add(new HtHole3D(new HtPoint3(v2.X, v2.Y, v2.Z), new HtPoint3(axis.X, axis.Y, axis.Z), diameterMm));
					}
				}
				return list;
			}
			{
				foreach (HtPoint2 item in htPart_0.BoltPoints2D)
				{
					V3 v3 = v + v3_ * item.X + v3_2 * item.Y;
					list.Add(new HtHole3D(new HtPoint3(v3.X, v3.Y, v3.Z), new HtPoint3(axis.X, axis.Y, axis.Z), diameterMm));
				}
				return list;
			}
		}
		return list;
	}

	private static void e7dMwe4sAAE(HtPart htPart_0, PartAxisFrame partAxisFrame_0, out V3 v3_0, out V3 v3_1)
	{
		if (htPart_0.LocalU != null && htPart_0.LocalV != null)
		{
			V3 v = new V3(htPart_0.LocalU.X, htPart_0.LocalU.Y, htPart_0.LocalU.Z);
			V3 v2 = new V3(htPart_0.LocalV.X, htPart_0.LocalV.Y, htPart_0.LocalV.Z);
			if (!(v.Length <= 0.0001) && v2.Length > 0.0001)
			{
				v3_0 = v.Normalize();
				v3_1 = v2.Normalize();
				return;
			}
		}
		v3_0 = partAxisFrame_0.Width;
		v3_1 = partAxisFrame_0.Depth;
	}

	private static PartSolid GcTMwl4wfci(HtPart htPart_0)
	{
		HtISection htISection = htPart_0.Section ?? throw new InvalidOperationException("Part thieu tiet dien: " + htPart_0.Id);
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart_0);
		e7dMwe4sAAE(htPart_0, partAxisFrame, out var v3_, out var v3_2);
		hHXMwx8xrng(htPart_0, out var int_, out var double_, out var bool_);
		PartSolid partSolid = new PartSolid
		{
			PartId = htPart_0.Id,
			Kind = PartKind.Bolt,
			Tag = htPart_0.Mark
		};
		int num = 0;
		if (htPart_0.BoltPoints2D == null || htPart_0.BoltPoints2D.Count <= 0)
		{
			double num2 = Math.Max(0.0, htISection.TopFlangeWidthStart);
			double num3 = Math.Max(0.0, htISection.DepthStart);
			int num4;
			int num5;
			if (int_ <= 1)
			{
				num4 = 1;
				num5 = 1;
			}
			else if (!(num3 <= double_ * 2.2) || !(num2 > double_ * 2.2))
			{
				if (num2 > double_ * 2.2 || !(num3 > double_ * 2.2))
				{
					num4 = 2;
					num5 = Math.Max(1, (int_ + 1) / 2);
				}
				else
				{
					num4 = 1;
					num5 = int_;
				}
			}
			else
			{
				num4 = int_;
				num5 = 1;
			}
			double num6 = ((num4 <= 1) ? 0.0 : Math.Max(double_ * 3.0, num2 * 0.72));
			double num7 = ((num5 <= 1) ? 0.0 : Math.Max(double_ * 2.8 * (double)(num5 - 1), num3 * 0.78));
			for (int i = 0; i < num4; i++)
			{
				double num8 = ((num4 != 1) ? (-0.5 * num6 + num6 * (double)i / (double)(num4 - 1)) : 0.0);
				for (int j = 0; j < num5; j++)
				{
					double num9 = ((num5 != 1) ? (-0.5 * num7 + num7 * (double)j / (double)(num5 - 1)) : 0.0);
					V3 v = v3_ * num8 + v3_2 * num9;
					num++;
					XN9MwMLNxZS(partSolid, partAxisFrame.Start + v, partAxisFrame.End + v, v3_, v3_2, double_, bool_, num);
				}
			}
			return partSolid;
		}
		foreach (HtPoint2 item in htPart_0.BoltPoints2D)
		{
			V3 v2 = v3_ * item.X + v3_2 * item.Y;
			num++;
			XN9MwMLNxZS(partSolid, partAxisFrame.Start + v2, partAxisFrame.End + v2, v3_, v3_2, double_, bool_, num);
		}
		return partSolid;
	}

	private static void XN9MwMLNxZS(PartSolid partSolid_0, V3 v3_0, V3 v3_1, V3 v3_2, V3 v3_3, double double_0, bool bool_0, int int_0)
	{
		V3 v = v3_1 - v3_0;
		double num = v.Length;
		if (!(num >= 10.0))
		{
			num = 60.0;
		}
		V3 aA3JAgJZuDK = v.Normalize();
		if (!bool_0 || num < 140.0)
		{
			double num2 = Math.Max(6.0, double_0 * 0.52);
			double double_1 = (bool_0 ? (num2 * 2.1) : (num2 * 1.85));
			double double_2 = ((!bool_0) ? (num2 * 1.9) : (num2 * 2.05));
			double num3 = ((!bool_0) ? Math.Min(double_0 * 0.7, num * 0.28) : Math.Min(double_0 * 1.2, num * 0.15));
			double num4 = (bool_0 ? Math.Min(double_0 * 1.15, num * 0.18) : Math.Min(double_0 * 0.5, num * 0.22));
			double num5 = (bool_0 ? Math.Min(double_0 * 0.95, num * 0.18) : Math.Min(double_0 * 0.85, num * 0.28));
			double double_3 = 0.0;
			double double_4 = num;
			double num6 = Math.Max(num3 + 6.0, num - num4);
			double double_5 = Math.Max(num3 + 2.0, num6 - num5);
			List<V3> list = wfrMwuFb1Z4(double_3, double_1);
			List<V3> list2 = wfrMwuFb1Z4(num3, double_1);
			List<V3> list3 = wfrMwuFb1Z4(num3, num2);
			List<V3> list4 = wfrMwuFb1Z4(double_5, num2);
			List<V3> list5 = wfrMwuFb1Z4(double_5, double_2);
			List<V3> list6 = wfrMwuFb1Z4(num6, double_2);
			List<V3> list7 = wfrMwuFb1Z4(num6, num2);
			List<V3> list8 = wfrMwuFb1Z4(double_4, num2);
			List<V3> list9 = new List<V3>(list);
			list9.Reverse();
			partSolid_0.vMZTJ2S4Chp(list9, int_0);
			OklMw1p4gSn(list, list2);
			lSOMw7SUJX7(list2, list3);
			OklMw1p4gSn(list3, list4);
			lSOMw7SUJX7(list4, list5);
			OklMw1p4gSn(list5, list6);
			lSOMw7SUJX7(list6, list7);
			OklMw1p4gSn(list7, list8);
			partSolid_0.vMZTJ2S4Chp(list8, int_0);
		}
		else
		{
			bnGMw9EnEW0(partSolid_0, v3_0, v3_1, aA3JAgJZuDK, num, v3_2, v3_3, double_0, int_0);
		}
		void OklMw1p4gSn(List<V3> list_0, List<V3> list_1)
		{
			for (int i = 0; i < 6; i++)
			{
				int index = (i + 1) % 6;
				partSolid_0.vMZTJ2S4Chp(new List<V3>
				{
					list_0[i],
					list_0[index],
					list_1[index],
					list_1[i]
				}, int_0);
			}
		}
		void lSOMw7SUJX7(List<V3> list_0, List<V3> list_1)
		{
			for (int i = 0; i < 6; i++)
			{
				int index = (i + 1) % 6;
				partSolid_0.vMZTJ2S4Chp(new List<V3>
				{
					list_0[i],
					list_0[index],
					list_1[index],
					list_1[i]
				}, int_0);
			}
		}
		List<V3> wfrMwuFb1Z4(double num7, double num9)
		{
			V3 v2 = v3_0 + aA3JAgJZuDK * num7;
			List<V3> list10 = new List<V3>(6);
			for (int i = 0; i < 6; i++)
			{
				double num8 = Math.PI / 6.0 + Math.PI * 2.0 * (double)i / 6.0;
				list10.Add(v2 + v3_2 * (num9 * Math.Cos(num8)) + v3_3 * (num9 * Math.Sin(num8)));
			}
			if (V3.Dot(SolidFace.pWLTJDr1fdQ(list10), aA3JAgJZuDK) < 0.0)
			{
				list10.Reverse();
			}
			return list10;
		}
	}

	private static void bnGMw9EnEW0(PartSolid partSolid_0, V3 v3_0, V3 v3_1, V3 v3_2, double double_0, V3 v3_3, V3 v3_4, double double_1, int int_0)
	{
		double num = Math.Max(6.0, double_1 * 0.5);
		double double_2 = num * 2.18;
		double double_3 = num * 1.92;
		double double_4 = num * 1.78;
		double num2 = Math.Max(4.0, double_1 * 0.22);
		double num3 = double_1 * 0.82;
		double num4 = double_1 * 0.56;
		double num5 = double_1 * 0.5;
		double num6 = num2 + num3 + num4 + num5;
		double num7 = Math.Max(double_0 * 0.45, double_0 - num6);
		double num8 = num7 + num2;
		double num9 = num8 + num3;
		double double_5 = num9 + num4;
		double num10 = Math.Min(double_1 * 1.65, num7 * 0.32);
		double num11 = double_1 * 3.0;
		V3 v = v3_0 + v3_2 * num10 + v3_4 * num10;
		List<List<V3>> list = new List<List<V3>>(5);
		for (int i = 0; i <= 4; i++)
		{
			double num12 = Math.PI / 2.0 * (double)(4 - i) / 4.0;
			double num13 = Math.Cos(num12);
			double num14 = Math.Sin(num12);
			V3 v2 = -v3_4 * num13 - v3_2 * num14;
			V3 v3_5 = -v3_4 * num14 + v3_2 * num13;
			V3 v3_6 = v + v2 * num10;
			list.Add(SMEMwOTIVUc(v3_6, v3_3, v2, v3_5, num));
		}
		_ = v3_0 + v3_4 * num10;
		List<V3> list2 = SMEMwOTIVUc(v3_0 + v3_4 * (num10 + num11), v3_3, -v3_2, -v3_4, num);
		List<V3> list_ = list[0];
		List<V3> list3 = new List<V3>(list2);
		list3.Reverse();
		partSolid_0.vMZTJ2S4Chp(list3, int_0);
		BsRMwgqGida(list2, list_);
		for (int j = 0; j < 4; j++)
		{
			BsRMwgqGida(list[j], list[j + 1]);
		}
		List<V3> list_2 = list[4];
		List<V3> list4 = cEjMwqdLFBi(num7, num);
		BsRMwgqGida(list_2, list4);
		List<V3> list5 = cEjMwqdLFBi(num7, double_2);
		List<V3> list6 = cEjMwqdLFBi(num8, double_2);
		BsRMwgqGida(list4, list5);
		BsRMwgqGida(list5, list6);
		List<V3> list7 = cEjMwqdLFBi(num8, double_3);
		List<V3> list8 = cEjMwqdLFBi(num9, double_3);
		BsRMwgqGida(list6, list7);
		BsRMwgqGida(list7, list8);
		List<V3> list9 = cEjMwqdLFBi(num9, double_4);
		List<V3> list10 = cEjMwqdLFBi(double_5, double_4);
		BsRMwgqGida(list8, list9);
		BsRMwgqGida(list9, list10);
		List<V3> list11 = cEjMwqdLFBi(double_5, num);
		List<V3> list12 = cEjMwqdLFBi(double_0, num);
		BsRMwgqGida(list10, list11);
		BsRMwgqGida(list11, list12);
		partSolid_0.vMZTJ2S4Chp(list12, int_0);
		void BsRMwgqGida(List<V3> list13, List<V3> list14)
		{
			for (int k = 0; k < 6; k++)
			{
				int index = (k + 1) % 6;
				partSolid_0.vMZTJ2S4Chp(new List<V3>
				{
					list13[k],
					list13[index],
					list14[index],
					list14[k]
				}, int_0);
			}
		}
		List<V3> cEjMwqdLFBi(double num15, double double_6)
		{
			return SMEMwOTIVUc(v3_0 + v3_2 * num15, v3_3, v3_4, v3_2, double_6);
		}
	}

	private static void hHXMwx8xrng(HtPart htPart_0, out int int_0, out double double_0, out bool bool_0)
	{
		int_0 = 6;
		double_0 = 22.0;
		string obj = htPart_0.Mark ?? string.Empty;
		HtISection? section = htPart_0.Section;
		object obj2;
		if (section == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = section.Name;
			if (obj2 != null)
			{
				goto IL_002e;
			}
		}
		obj2 = string.Empty;
		goto IL_002e;
		IL_002e:
		string text = (string)obj2;
		string text2 = obj + " " + text;
		bool_0 = text2.IndexOf("AB", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("NEO", StringComparison.OrdinalIgnoreCase) >= 0;
		int num = text2.IndexOf('M');
		while (num >= 0 && num + 2 <= text2.Length)
		{
			int i;
			for (i = 0; num + 1 + i < text2.Length && char.IsDigit(text2[num + 1 + i]); i++)
			{
			}
			if (i < 2 || !double.TryParse(text2.Substring(num + 1, i), out var result) || !(result >= 12.0) || !(result <= 48.0))
			{
				num = text2.IndexOf('M', num + 1);
				continue;
			}
			double_0 = result;
			break;
		}
		Match match = Regex.Match(text2, "(\\d{1,2})\\s*[-xX]?\\s*M\\d{2}", RegexOptions.IgnoreCase);
		if (match.Success && int.TryParse(match.Groups[1].Value, out var result2) && result2 >= 1 && result2 <= 24)
		{
			int_0 = result2;
		}
	}

	private static PartSolid kBZMwm4MtxH(HtPart htPart_0)
	{
		HtISection htISection = htPart_0.Section ?? throw new InvalidOperationException("Part thieu tiet dien: " + htPart_0.Id);
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart_0);
		e7dMwe4sAAE(htPart_0, partAxisFrame, out var v3_, out var v3_2);
		List<V2> list;
		List<V2> list_;
		if (htPart_0.Outline2D == null || htPart_0.Outline2D.Count < 3)
		{
			list = mugMwjmiCoR(htISection.DepthStart, htISection.TopFlangeWidthStart);
			list_ = mugMwjmiCoR(htISection.DepthEnd, htISection.TopFlangeWidthEnd);
		}
		else
		{
			list = new List<V2>(htPart_0.Outline2D.Count);
			foreach (HtPoint2 item in htPart_0.Outline2D)
			{
				list.Add(new V2(item.X, item.Y));
			}
			list_ = new List<V2>(list);
		}
		V3 v3_3 = partAxisFrame.Start + v3_2 * BlaMwBktCyO(htPart_0.Anchor, htISection.DepthStart);
		V3 v3_4 = partAxisFrame.End + v3_2 * BlaMwBktCyO(htPart_0.Anchor, htISection.DepthEnd);
		List<V3> list2 = weRMwvw5qBQ(list, v3_3, v3_, v3_2);
		List<V3> list3 = weRMwvw5qBQ(list_, v3_4, v3_, v3_2);
		if (!(V3.Dot(SolidFace.pWLTJDr1fdQ(list2), partAxisFrame.Axis) >= 0.0))
		{
			list2.Reverse();
			list3.Reverse();
		}
		PartSolid partSolid = new PartSolid
		{
			PartId = htPart_0.Id,
			Kind = ((htPart_0.Kind == HtPartKind.Plate) ? PartKind.Plate : PartKind.Bolt),
			Tag = htPart_0.Mark
		};
		List<V3> list4 = new List<V3>(list2);
		list4.Reverse();
		partSolid.vMZTJ2S4Chp(list4);
		partSolid.vMZTJ2S4Chp(new List<V3>(list3));
		int count = list2.Count;
		for (int i = 0; i < count; i++)
		{
			int index = (i + 1) % count;
			partSolid.vMZTJ2S4Chp(new List<V3>
			{
				list2[i],
				list2[index],
				list3[index],
				list3[i]
			});
		}
		return partSolid;
	}

	private static List<V2> mugMwjmiCoR(double double_0, double double_1)
	{
		double num = Math.Max(1.0, double_1) * 0.5;
		double num2 = Math.Max(1.0, double_0) * 0.5;
		return new List<V2>
		{
			new V2(0.0 - num, num2),
			new V2(num, num2),
			new V2(num, 0.0 - num2),
			new V2(0.0 - num, 0.0 - num2)
		};
	}

	internal static MemberProfileKind wl3MwNeRQkl(HtPart htPart_0, HtISection htISection_0)
	{
		string a = (htPart_0.Role ?? string.Empty).Trim();
		string text = (htISection_0.Name ?? string.Empty).Trim().ToUpperInvariant();
		if (string.Equals(a, "SagRod", StringComparison.OrdinalIgnoreCase) || text.StartsWith("TG-D", StringComparison.Ordinal) || text.StartsWith("ROD", StringComparison.Ordinal) || (text.Length >= 2 && text[0] == 'D' && char.IsDigit(text[1])))
		{
			return MemberProfileKind.RoundRod;
		}
		if (text.Contains("-Z") || (text.Length >= 2 && text[0] == 'Z' && char.IsDigit(text[1])))
		{
			return MemberProfileKind.ZSection;
		}
		if (!text.Contains("-C") || text.StartsWith("CT-", StringComparison.Ordinal) || text.StartsWith("CSL-", StringComparison.Ordinal) || text.StartsWith("CMP-", StringComparison.Ordinal))
		{
			if (text.Length < 2 || (text[0] != 'C' && text[0] != 'U') || !char.IsDigit(text[1]))
			{
				if (text.Contains("-L") || (text.Length >= 2 && text[0] == 'L' && char.IsDigit(text[1])))
				{
					return MemberProfileKind.LSection;
				}
				if (!text.StartsWith("RHS", StringComparison.Ordinal) && !text.StartsWith("SHS", StringComparison.Ordinal) && !text.StartsWith("BOX", StringComparison.Ordinal))
				{
					return MemberProfileKind.ISection;
				}
				return MemberProfileKind.BoxTube;
			}
			return MemberProfileKind.CSection;
		}
		return MemberProfileKind.CSection;
	}

	private static PartSolid OCOMwcEO9jk(HtPart htPart_0)
	{
		HtISection htISection = htPart_0.Section ?? throw new InvalidOperationException("Part thieu tiet dien: " + htPart_0.Id);
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart_0);
		MemberProfileKind memberProfileKind = wl3MwNeRQkl(htPart_0, htISection);
		List<V2> list_ = qZMMw3Kc4Kh(memberProfileKind, htISection.DepthStart, htISection.TopFlangeWidthStart, htISection.BottomFlangeWidthStart, htISection);
		List<V2> list_2 = qZMMw3Kc4Kh(memberProfileKind, htISection.DepthEnd, htISection.TopFlangeWidthEnd, htISection.BottomFlangeWidthEnd, htISection);
		List<V3> list;
		List<V3> list2;
		if (memberProfileKind != MemberProfileKind.ISection || !string.Equals(htPart_0.Role, "Rafter", StringComparison.OrdinalIgnoreCase) || Math.Abs(partAxisFrame.Axis.Y) >= 0.05 || !(Math.Abs(partAxisFrame.Axis.Z) > 0.001) || !(Math.Abs(partAxisFrame.Axis.Z) < 0.65))
		{
			V3 v3_ = partAxisFrame.Start + partAxisFrame.Depth * BlaMwBktCyO(htPart_0.Anchor, htISection.DepthStart);
			V3 v3_2 = partAxisFrame.End + partAxisFrame.Depth * BlaMwBktCyO(htPart_0.Anchor, htISection.DepthEnd);
			list = KYfMwb0ECYh(list_, v3_, partAxisFrame);
			list2 = KYfMwb0ECYh(list_2, v3_2, partAxisFrame);
		}
		else
		{
			V3 v = new V3(htPart_0.StartCutDxPerDz, 0.0, 1.0);
			V3 v2 = new V3(htPart_0.EndCutDxPerDz, 0.0, 1.0);
			V3 v3_3 = partAxisFrame.Start + v * BlaMwBktCyO(htPart_0.Anchor, htISection.DepthStart);
			V3 v3_4 = partAxisFrame.End + v2 * BlaMwBktCyO(htPart_0.Anchor, htISection.DepthEnd);
			list = weRMwvw5qBQ(list_, v3_3, partAxisFrame.Width, v);
			list2 = weRMwvw5qBQ(list_2, v3_4, partAxisFrame.Width, v2);
		}
		if (!(V3.Dot(SolidFace.pWLTJDr1fdQ(list), partAxisFrame.Axis) >= 0.0))
		{
			list.Reverse();
			list2.Reverse();
		}
		PartSolid partSolid = new PartSolid
		{
			PartId = htPart_0.Id,
			Kind = PartKind.Member,
			Tag = htPart_0.Mark
		};
		List<V3> list3 = new List<V3>(list);
		list3.Reverse();
		partSolid.vMZTJ2S4Chp(list3);
		partSolid.vMZTJ2S4Chp(new List<V3>(list2));
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			int index = (i + 1) % count;
			partSolid.vMZTJ2S4Chp(new List<V3>
			{
				list[i],
				list[index],
				list2[index],
				list2[i]
			});
		}
		return partSolid;
	}

	internal static List<V2> KthMwTYXbaf(HtISection htISection_0, string? role, bool bool_0 = true)
	{
		if (htISection_0 != null)
		{
			MemberProfileKind memberProfileKind_ = wl3MwNeRQkl(new HtPart
			{
				Role = (role ?? string.Empty),
				Section = htISection_0
			}, htISection_0);
			if (bool_0)
			{
				return qZMMw3Kc4Kh(memberProfileKind_, htISection_0.DepthStart, htISection_0.TopFlangeWidthStart, htISection_0.BottomFlangeWidthStart, htISection_0);
			}
			return qZMMw3Kc4Kh(memberProfileKind_, htISection_0.DepthEnd, htISection_0.TopFlangeWidthEnd, htISection_0.BottomFlangeWidthEnd, htISection_0);
		}
		return new List<V2>();
	}

	private static List<V2> qZMMw3Kc4Kh(MemberProfileKind memberProfileKind_0, double double_0, double double_1, double double_2, HtISection htISection_0)
	{
		return memberProfileKind_0 switch
		{
			MemberProfileKind.BoxTube => mugMwjmiCoR(double_0, double_1), 
			MemberProfileKind.CSection => hZXMwPnubXW(double_0, double_1, htISection_0), 
			MemberProfileKind.ZSection => xQbMwRNi06B(double_0, double_1, htISection_0), 
			MemberProfileKind.LSection => OLsMwJmInqE(double_0, double_1, htISection_0), 
			MemberProfileKind.RoundRod => mg6MwDVCqjo(Math.Max(12.0, Math.Min(double_0, double_1))), 
			_ => qM8MwZuYPug(double_0, double_1, double_2, htISection_0), 
		};
	}

	private static List<V2> qM8MwZuYPug(double double_0, double double_1, double double_2, HtISection htISection_0)
	{
		double num = double_1 * 0.5;
		double num2 = double_2 * 0.5;
		double num3 = htISection_0.WebThickness * 0.5;
		double num4 = double_0 * 0.5;
		double num5 = num4 - htISection_0.TopFlangeThickness;
		if (!(htISection_0.BottomFlangeThickness > 0.1) || !(num2 > num3 + 0.1))
		{
			return new List<V2>
			{
				new V2(0.0 - num, num4),
				new V2(num, num4),
				new V2(num, num5),
				new V2(num3, num5),
				new V2(num3, 0.0 - num4),
				new V2(0.0 - num3, 0.0 - num4),
				new V2(0.0 - num3, num5),
				new V2(0.0 - num, num5)
			};
		}
		double num6 = 0.0 - num4 + htISection_0.BottomFlangeThickness;
		if (num5 <= num6)
		{
			throw new InvalidOperationException("Tiet dien " + htISection_0.Name + " co tong chieu day canh >= chieu cao.");
		}
		return new List<V2>
		{
			new V2(0.0 - num, num4),
			new V2(num, num4),
			new V2(num, num5),
			new V2(num3, num5),
			new V2(num3, num6),
			new V2(num2, num6),
			new V2(num2, 0.0 - num4),
			new V2(0.0 - num2, 0.0 - num4),
			new V2(0.0 - num2, num6),
			new V2(0.0 - num3, num6),
			new V2(0.0 - num3, num5),
			new V2(0.0 - num, num5)
		};
	}

	private static List<V2> hZXMwPnubXW(double double_0, double double_1, HtISection htISection_0)
	{
		double num = Math.Max(40.0, double_0) * 0.5;
		double num2 = Math.Max(20.0, double_1) * 0.5;
		double num3 = Math.Min(num2 * 0.35, Math.Max(4.2, htISection_0.WebThickness));
		double num4 = Math.Min(num * 0.42, Math.Max(16.0, double_1 * 0.3));
		return new List<V2>
		{
			new V2(0.0 - num2, 0.0 - num),
			new V2(num2, 0.0 - num),
			new V2(num2, 0.0 - num + num4),
			new V2(num2 - num3, 0.0 - num + num4),
			new V2(num2 - num3, 0.0 - num + num3),
			new V2(0.0 - num2 + num3, 0.0 - num + num3),
			new V2(0.0 - num2 + num3, num - num3),
			new V2(num2 - num3, num - num3),
			new V2(num2 - num3, num - num4),
			new V2(num2, num - num4),
			new V2(num2, num),
			new V2(0.0 - num2, num)
		};
	}

	private static List<V2> xQbMwRNi06B(double double_0, double double_1, HtISection htISection_0)
	{
		double num = Math.Max(40.0, double_0) * 0.5;
		double num2 = Math.Max(24.0, double_1);
		double num3 = Math.Min(num2 * 0.25, Math.Max(4.2, htISection_0.WebThickness));
		double num4 = num3 * 0.5;
		double num5 = Math.Min(num * 0.42, Math.Max(16.0, num2 * 0.28));
		return new List<V2>
		{
			new V2(0.0 - num4, num),
			new V2(num2, num),
			new V2(num2, num - num5),
			new V2(num2 - num3, num - num5),
			new V2(num2 - num3, num - num3),
			new V2(num4, num - num3),
			new V2(num4, 0.0 - num),
			new V2(0.0 - num2, 0.0 - num),
			new V2(0.0 - num2, 0.0 - num + num5),
			new V2(0.0 - num2 + num3, 0.0 - num + num5),
			new V2(0.0 - num2 + num3, 0.0 - num + num3),
			new V2(0.0 - num4, 0.0 - num + num3)
		};
	}

	private static List<V2> OLsMwJmInqE(double double_0, double double_1, HtISection htISection_0)
	{
		double num = Math.Max(25.0, double_0) * 0.5;
		double num2 = Math.Max(25.0, double_1) * 0.5;
		double num3 = Math.Min(Math.Min(num, num2) * 0.5, Math.Max(5.5, htISection_0.WebThickness));
		return new List<V2>
		{
			new V2(0.0 - num2, 0.0 - num),
			new V2(num2, 0.0 - num),
			new V2(num2, 0.0 - num + num3),
			new V2(0.0 - num2 + num3, 0.0 - num + num3),
			new V2(0.0 - num2 + num3, num),
			new V2(0.0 - num2, num)
		};
	}

	private static List<V2> mg6MwDVCqjo(double double_0)
	{
		double num = Math.Max(6.5, double_0 * 0.5);
		List<V2> list = new List<V2>(10);
		for (int i = 0; i < 10; i++)
		{
			double num2 = Math.PI * 2.0 * (double)i / 10.0;
			list.Add(new V2(num * Math.Cos(num2), num * Math.Sin(num2)));
		}
		return list;
	}

	private static List<V3> KYfMwb0ECYh(List<V2> list_0, V3 v3_0, PartAxisFrame partAxisFrame_0)
	{
		return weRMwvw5qBQ(list_0, v3_0, partAxisFrame_0.Width, partAxisFrame_0.Depth);
	}

	private static List<V3> weRMwvw5qBQ(List<V2> list_0, V3 v3_0, V3 v3_1, V3 v3_2)
	{
		List<V3> list = new List<V3>(list_0.Count);
		foreach (V2 item in list_0)
		{
			list.Add(v3_0 + v3_1 * item.X + v3_2 * item.Y);
		}
		return list;
	}

	private static double BlaMwBktCyO(HtSectionAnchor htSectionAnchor_0, double double_0)
	{
		return htSectionAnchor_0 switch
		{
			HtSectionAnchor.TopCenter => (0.0 - double_0) * 0.5, 
			HtSectionAnchor.BottomCenter => double_0 * 0.5, 
			_ => 0.0, 
		};
	}

	private static void Fx5MwGCxhMS(PartSolid partSolid_0, List<HtHole3D> list_0)
	{
		if (partSolid_0 == null || partSolid_0.Faces.Count < 2 || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		int count = partSolid_0.Faces.Count;
		Dictionary<int, List<imwr4LJAWJuZSTbO4S8g>> dictionary = new Dictionary<int, List<imwr4LJAWJuZSTbO4S8g>>();
		List<jjQPf4JAu8OjTF9WeSVb> list = new List<jjQPf4JAu8OjTF9WeSVb>();
		foreach (HtHole3D item2 in list_0)
		{
			if (item2 == null || item2.DiameterMm < 6.0)
			{
				continue;
			}
			V3 v = new V3(item2.Center.X, item2.Center.Y, item2.Center.Z);
			V3 v2 = new V3(item2.Axis.X, item2.Axis.Y, item2.Axis.Z);
			if (!(v2.Length >= 0.0001))
			{
				continue;
			}
			v2 = v2.Normalize();
			double val = Math.Max(3.5, item2.DiameterMm * 0.5);
			List<Euidi8JAflHelHhijf37> list2 = new List<Euidi8JAflHelHhijf37>();
			List<Euidi8JAflHelHhijf37> list3 = new List<Euidi8JAflHelHhijf37>();
			for (int i = 0; i < count; i++)
			{
				SolidFace solidFace2 = partSolid_0.Faces[i];
				if (solidFace2.Vertices.Count < 3)
				{
					continue;
				}
				V3 normal = solidFace2.Normal;
				double num = V3.Dot(normal, v2);
				if (Math.Abs(num) < 0.78)
				{
					continue;
				}
				double num2 = V3.Dot(solidFace2.Vertices[0] - v, normal) / num;
				if (Math.Abs(num2) > 42.0)
				{
					continue;
				}
				V3 v3 = v + v2 * num2;
				NGrMwyPXFXi(solidFace2, out var v3_, out var v3_2, out var v3_3);
				List<V2> list_1 = CuBMwSQU5Vl(solidFace2.Vertices, v3_, v3_2, v3_3);
				V2 v2_ = new V2(V3.Dot(v3 - v3_, v3_2), V3.Dot(v3 - v3_, v3_3));
				if (!O7xMwWr6laR(list_1, v2_))
				{
					continue;
				}
				double num3 = A5nMw8UGbcM(list_1, v2_);
				if (!(num3 < 3.5))
				{
					Euidi8JAflHelHhijf37 item = new Euidi8JAflHelHhijf37
					{
						Pj0JAIel01o = i,
						T = num2,
						GZVJAySNfwF = num,
						sbkJASNJhRM = num3
					};
					if (num >= 0.0)
					{
						list3.Add(item);
					}
					else
					{
						list2.Add(item);
					}
				}
			}
			if (list2.Count == 0 || list3.Count == 0)
			{
				continue;
			}
			list2.Sort((Euidi8JAflHelHhijf37 a, Euidi8JAflHelHhijf37 b) => a.T.CompareTo(b.T));
			list3.Sort((Euidi8JAflHelHhijf37 a, Euidi8JAflHelHhijf37 b) => a.T.CompareTo(b.T));
			foreach (Euidi8JAflHelHhijf37 item3 in list2)
			{
				Euidi8JAflHelHhijf37? euidi8JAflHelHhijf = null;
				double num4 = double.MaxValue;
				foreach (Euidi8JAflHelHhijf37 item4 in list3)
				{
					if (item4.Pj0JAIel01o == item3.Pj0JAIel01o)
					{
						continue;
					}
					double num5 = item4.T - item3.T;
					if (!(num5 < 1.0) && !(num5 > 45.0) && !(Math.Abs(0.5 * (item3.T + item4.T)) > 26.0))
					{
						V3 normal2 = partSolid_0.Faces[item3.Pj0JAIel01o].Normal;
						V3 normal3 = partSolid_0.Faces[item4.Pj0JAIel01o].Normal;
						if (!(V3.Dot(normal2, normal3) > -0.85) && num5 < num4)
						{
							num4 = num5;
							euidi8JAflHelHhijf = item4;
						}
					}
				}
				if (!euidi8JAflHelHhijf.HasValue)
				{
					continue;
				}
				Euidi8JAflHelHhijf37 value = euidi8JAflHelHhijf.Value;
				double val2 = Math.Min(item3.sbkJASNJhRM, value.sbkJASNJhRM) - 1.2;
				double num6 = Math.Min(val, val2);
				if (num6 < 2.8)
				{
					continue;
				}
				SolidFace solidFace3 = partSolid_0.Faces[item3.Pj0JAIel01o];
				SolidFace solidFace4 = partSolid_0.Faces[value.Pj0JAIel01o];
				NGrMwyPXFXi(solidFace3, out var v3_4, out var v3_5, out var v3_6);
				NGrMwyPXFXi(solidFace4, out var v3_7, out var v3_8, out var v3_9);
				V3 v4 = v + v2 * item3.T;
				V3 v5 = v + v2 * value.T;
				V2 v6 = new V2(V3.Dot(v4 - v3_4, v3_5), V3.Dot(v4 - v3_4, v3_6));
				V2 v7 = new V2(V3.Dot(v5 - v3_7, v3_8), V3.Dot(v5 - v3_7, v3_9));
				if (!vcXMwhbq12M(dictionary, item3.Pj0JAIel01o, v6, num6) && !vcXMwhbq12M(dictionary, value.Pj0JAIel01o, v7, num6))
				{
					V3 v8 = V3.Cross((Math.Abs(v2.Z) >= 0.9) ? V3.UnitX : V3.UnitZ, v2).Normalize();
					V3 v9 = V3.Cross(v2, v8).Normalize();
					List<V3> list4 = new List<V3>(12);
					List<V3> list5 = new List<V3>(12);
					for (int num7 = 0; num7 < 12; num7++)
					{
						double num8 = Math.PI * 2.0 * (double)num7 / 12.0;
						V3 v10 = v + v8 * (num6 * Math.Cos(num8)) + v9 * (num6 * Math.Sin(num8));
						double num9 = V3.Dot(solidFace3.Vertices[0] - v10, solidFace3.Normal) / item3.GZVJAySNfwF;
						double num10 = V3.Dot(solidFace4.Vertices[0] - v10, solidFace4.Normal) / value.GZVJAySNfwF;
						list4.Add(v10 + v2 * num9);
						list5.Add(v10 + v2 * num10);
					}
					olxMwwJ9B1e(dictionary, item3.Pj0JAIel01o, new imwr4LJAWJuZSTbO4S8g
					{
						dmrJA843Otn = v6,
						Radius = num6,
						yMyJA5nrrOw = list4
					});
					olxMwwJ9B1e(dictionary, value.Pj0JAIel01o, new imwr4LJAWJuZSTbO4S8g
					{
						dmrJA843Otn = v7,
						Radius = num6,
						yMyJA5nrrOw = list5
					});
					list.Add(new jjQPf4JAu8OjTF9WeSVb
					{
						sBkJA1YIq5e = list4,
						o7gJA7kxrWh = list5,
						sUKJAOAOJU4 = (v4 + v5) * 0.5
					});
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		List<SolidFace> list6 = new List<SolidFace>(partSolid_0.Faces);
		List<int> list7 = new List<int>(partSolid_0.SmoothGroups);
		partSolid_0.Faces.Clear();
		partSolid_0.SmoothGroups.Clear();
		for (int num11 = 0; num11 < list6.Count; num11++)
		{
			SolidFace solidFace5 = list6[num11];
			int int_ = ((num11 < list7.Count) ? list7[num11] : 0);
			if (!dictionary.TryGetValue(num11, out var value2) || value2 == null || value2.Count == 0)
			{
				partSolid_0.vMZTJ2S4Chp(solidFace5.Vertices, int_);
			}
			else if (!jGfMwQMNCxt(partSolid_0, solidFace5, value2, int_))
			{
				partSolid_0.vMZTJ2S4Chp(solidFace5.Vertices, int_);
			}
		}
		for (int num12 = 0; num12 < list.Count; num12++)
		{
			jjQPf4JAu8OjTF9WeSVb jjQPf4JAu8OjTF9WeSVb2 = list[num12];
			int int_2 = 200 + num12;
			int count2 = jjQPf4JAu8OjTF9WeSVb2.sBkJA1YIq5e.Count;
			for (int num13 = 0; num13 < count2; num13++)
			{
				int index = (num13 + 1) % count2;
				List<V3> list8 = new List<V3>
				{
					jjQPf4JAu8OjTF9WeSVb2.sBkJA1YIq5e[num13],
					jjQPf4JAu8OjTF9WeSVb2.o7gJA7kxrWh[num13],
					jjQPf4JAu8OjTF9WeSVb2.o7gJA7kxrWh[index],
					jjQPf4JAu8OjTF9WeSVb2.sBkJA1YIq5e[index]
				};
				V3 v11 = (list8[0] + list8[1] + list8[2] + list8[3]) * 0.25;
				if (!(V3.Dot(SolidFace.pWLTJDr1fdQ(list8), v11 - jjQPf4JAu8OjTF9WeSVb2.sUKJAOAOJU4) <= 0.0))
				{
					list8.Reverse();
				}
				partSolid_0.vMZTJ2S4Chp(list8, int_2);
			}
		}
	}

	private static bool vcXMwhbq12M(Dictionary<int, List<imwr4LJAWJuZSTbO4S8g>> dictionary_0, int int_0, V2 v2_0, double double_0)
	{
		if (!dictionary_0.TryGetValue(int_0, out var value) || value == null)
		{
			return false;
		}
		foreach (imwr4LJAWJuZSTbO4S8g item in value)
		{
			if (!((item.dmrJA843Otn - v2_0).Length >= item.Radius + double_0 + 0.8))
			{
				return true;
			}
		}
		return false;
	}

	private static void olxMwwJ9B1e(Dictionary<int, List<imwr4LJAWJuZSTbO4S8g>> dictionary_0, int int_0, object object_1)
	{
		if (!dictionary_0.TryGetValue(int_0, out var value) || value == null)
		{
			value = (dictionary_0[int_0] = new List<imwr4LJAWJuZSTbO4S8g>());
		}
		value.Add((imwr4LJAWJuZSTbO4S8g)object_1);
	}

	private static bool jGfMwQMNCxt(PartSolid partSolid_0, SolidFace solidFace_0, List<imwr4LJAWJuZSTbO4S8g> list_0, int int_0)
	{
		NGrMwyPXFXi(solidFace_0, out var v3_, out var v3_2, out var v3_3);
		List<V2> list = CuBMwSQU5Vl(solidFace_0.Vertices, v3_, v3_2, v3_3);
		if (list.Count < 3 || list_0.Count == 0)
		{
			return false;
		}
		if (!(Polygon2DUtils.n5STJxCdkEP(list) >= 0.0))
		{
			list.Reverse();
		}
		int count = list_0.Count;
		List<List<V2>> list2 = new List<List<V2>>(count);
		for (int i = 0; i < count; i++)
		{
			List<V2> list3 = new List<V2>(list);
			V2 dmrJA843Otn = list_0[i].dmrJA843Otn;
			for (int j = 0; j < count; j++)
			{
				if (i == j)
				{
					continue;
				}
				V2 dmrJA843Otn2 = list_0[j].dmrJA843Otn;
				V2 v = dmrJA843Otn2 - dmrJA843Otn;
				if (!(V2.Dot(v, v) < 0.0001))
				{
					V2 v2_ = (dmrJA843Otn + dmrJA843Otn2) * 0.5;
					list3 = CjvMw0ykGJv(list3, v2_, v);
					if (list3.Count < 3)
					{
						break;
					}
				}
			}
			if (list3.Count >= 3)
			{
				list2.Add(list3);
				continue;
			}
			return false;
		}
		List<V2> list4 = new List<V2>();
		for (int k = 0; k < list2.Count; k++)
		{
			List<V2> list5 = list2[k];
			for (int l = 0; l < list5.Count; l++)
			{
				list5[l] = AO4Mw6UbcSg(list4, list5[l]);
			}
		}
		for (int m = 0; m < list2.Count; m++)
		{
			list2[m] = x8UMwrY8vnR(list2[m], list4);
			if (!(Polygon2DUtils.n5STJxCdkEP(list2[m]) >= 0.0))
			{
				list2[m].Reverse();
			}
		}
		int num = 0;
		for (int n = 0; n < count; n++)
		{
			List<V2> list6 = list2[n];
			if (list6.Count >= 3)
			{
				imwr4LJAWJuZSTbO4S8g imwr4LJAWJuZSTbO4S8g2 = list_0[n];
				List<V2> list7 = CuBMwSQU5Vl(imwr4LJAWJuZSTbO4S8g2.yMyJA5nrrOw, v3_, v3_2, v3_3);
				List<V3> list8 = new List<V3>(imwr4LJAWJuZSTbO4S8g2.yMyJA5nrrOw);
				if (list7.Count >= 3)
				{
					if (!(Polygon2DUtils.n5STJxCdkEP(list7) >= 0.0))
					{
						list7.Reverse();
						list8.Reverse();
					}
					List<V3> list9 = new List<V3>(list6.Count);
					for (int num2 = 0; num2 < list6.Count; num2++)
					{
						list9.Add(jsVMwXuKTER(list6[num2], solidFace_0.Vertices, list, v3_, v3_2, v3_3));
					}
					num += JlwMw2CYx87(partSolid_0, solidFace_0.Normal, int_0, imwr4LJAWJuZSTbO4S8g2.dmrJA843Otn, list6, list9, list7, list8);
					continue;
				}
				return false;
			}
			return false;
		}
		return num >= count * 6;
	}

	private static V2 AO4Mw6UbcSg(List<V2> list_0, V2 v2_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			if (!((list_0[i] - v2_0).Length >= 0.008))
			{
				return list_0[i];
			}
		}
		V2 v = new V2(Math.Round(v2_0.X * 1000.0) / 1000.0, Math.Round(v2_0.Y * 1000.0) / 1000.0);
		list_0.Add(v);
		return v;
	}

	private static List<V2> x8UMwrY8vnR(List<V2> list_0, List<V2> list_1)
	{
		List<V2> list = new List<V2>(list_0.Count + 4);
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			V2 v = list_0[i];
			V2 v2 = list_0[(i + 1) % count];
			list.Add(v);
			V2 v3 = v2 - v;
			double num = V2.Dot(v3, v3);
			if (!(num >= 0.0001))
			{
				continue;
			}
			List<(double, V2)> list2 = new List<(double, V2)>();
			for (int j = 0; j < list_1.Count; j++)
			{
				V2 v4 = list_1[j];
				if (!((v4 - v).Length >= 0.01) || (v4 - v2).Length < 0.01)
				{
					continue;
				}
				double num2 = V2.Dot(v4 - v, v3) / num;
				if (!(num2 <= 0.002) && !(num2 >= 0.998))
				{
					V2 v5 = v + v3 * num2;
					if ((v4 - v5).Length < 0.01)
					{
						list2.Add((num2, v4));
					}
				}
			}
			if (list2.Count <= 0)
			{
				continue;
			}
			list2.Sort(((double t, V2 pt) x, (double t, V2 pt) y) => x.t.CompareTo(y.t));
			for (int num3 = 0; num3 < list2.Count; num3++)
			{
				if (!((list[list.Count - 1] - list2[num3].Item2).Length < 0.01))
				{
					list.Add(list2[num3].Item2);
				}
			}
		}
		return list;
	}

	private static V3 jsVMwXuKTER(V2 v2_0, List<V3> list_0, List<V2> list_1, V3 v3_0, V3 v3_1, V3 v3_2)
	{
		int num = 0;
		V3 v;
		while (true)
		{
			if (num >= list_1.Count || num >= list_0.Count)
			{
				return v3_0 + v3_1 * v2_0.X + v3_2 * v2_0.Y;
			}
			if (!((list_1[num] - v2_0).Length >= 0.015))
			{
				v = list_0[num];
				if ((new V2(V3.Dot(v - v3_0, v3_1), V3.Dot(v - v3_0, v3_2)) - v2_0).Length < 0.015)
				{
					break;
				}
			}
			num++;
		}
		return v;
	}

	private static List<V2> CjvMw0ykGJv(List<V2> list_0, V2 v2_0, V2 v2_1)
	{
		List<V2> list = new List<V2>(list_0.Count + 2);
		int count = list_0.Count;
		if (count >= 3)
		{
			for (int i = 0; i < count; i++)
			{
				V2 v = list_0[i];
				V2 v2 = list_0[(i + 1) % count];
				double num = V2.Dot(v - v2_0, v2_1);
				double num2 = V2.Dot(v2 - v2_0, v2_1);
				bool flag = num <= 1E-06;
				bool flag2 = num2 <= 1E-06;
				if (!(flag & flag2))
				{
					if (!flag || flag2)
					{
						if (!flag & flag2)
						{
							double num3 = num - num2;
							double val = ((Math.Abs(num3) <= 1E-09) ? 0.5 : (num / num3));
							list.Add(v + (v2 - v) * Math.Max(0.0, Math.Min(1.0, val)));
							list.Add(v2);
						}
					}
					else
					{
						double num4 = num - num2;
						double val2 = ((Math.Abs(num4) <= 1E-09) ? 0.5 : (num / num4));
						list.Add(v + (v2 - v) * Math.Max(0.0, Math.Min(1.0, val2)));
					}
				}
				else
				{
					list.Add(v2);
				}
			}
			List<V2> list2 = new List<V2>(list.Count);
			for (int j = 0; j < list.Count; j++)
			{
				V2 v3 = list[j];
				V2 v4 = list[(j - 1 + list.Count) % list.Count];
				if (!((v3 - v4).Length < 0.001))
				{
					list2.Add(v3);
				}
			}
			return list2;
		}
		return list;
	}

	private static int JlwMw2CYx87(PartSolid partSolid_0, V3 v3_0, int int_0, V2 v2_0, List<V2> list_0, List<V3> list_1, List<V2> list_2, List<V3> list_3)
	{
		int count = list_0.Count;
		int count2 = list_2.Count;
		int num = 0;
		V2 v2_1 = list_0[0] - v2_0;
		int num2 = 0;
		double num3 = double.MaxValue;
		for (int i = 0; i < count2; i++)
		{
			double num4 = Math.Abs(jHtMwfQHGxs(v2_1, list_2[i] - v2_0));
			if (!(num4 >= num3))
			{
				num3 = num4;
				num2 = i;
			}
		}
		double[] array = new double[count + 1];
		array[0] = 0.0;
		for (int j = 0; j < count; j++)
		{
			V2 v2_2 = list_0[(num + j) % count] - v2_0;
			V2 v2_3 = list_0[(num + j + 1) % count] - v2_0;
			array[j + 1] = array[j] + IjBMwISxoNv(v2_2, v2_3);
		}
		double[] array2 = new double[count2 + 1];
		array2[0] = jHtMwfQHGxs(v2_1, list_2[num2] - v2_0);
		for (int k = 0; k < count2; k++)
		{
			V2 v2_4 = list_2[(num2 + k) % count2] - v2_0;
			V2 v2_5 = list_2[(num2 + k + 1) % count2] - v2_0;
			array2[k + 1] = array2[k] + IjBMwISxoNv(v2_4, v2_5);
		}
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		while (num5 < count || num6 < count2)
		{
			int index = (num + num5) % count;
			int index2 = (num + num5 + 1) % count;
			int index3 = (num2 + num6) % count2;
			int index4 = (num2 + num6 + 1) % count2;
			bool flag;
			if (num5 < count)
			{
				if (num6 < count2)
				{
					double num8 = 0.5 * (array[num5] + array[num5 + 1]);
					double num9 = 0.5 * (array2[num6] + array2[num6 + 1]);
					flag = num8 <= num9;
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = false;
			}
			V3 v;
			V3 v2;
			V3 v3;
			if (!flag)
			{
				v = list_1[index];
				v2 = list_3[index4];
				v3 = list_3[index3];
				num6++;
			}
			else
			{
				v = list_1[index];
				v2 = list_1[index2];
				v3 = list_3[index3];
				num5++;
			}
			if ((v2 - v).Length < 0.0001 || (v3 - v2).Length < 0.0001 || (v - v3).Length < 0.0001)
			{
				continue;
			}
			V3 a = V3.Cross(v2 - v, v3 - v);
			if (!(a.Length < 0.001))
			{
				if (V3.Dot(a, v3_0) >= 0.0)
				{
					partSolid_0.vMZTJ2S4Chp(new List<V3> { v, v2, v3 }, int_0);
				}
				else
				{
					partSolid_0.vMZTJ2S4Chp(new List<V3> { v, v3, v2 }, int_0);
				}
				num7++;
			}
		}
		return num7;
	}

	private static double jHtMwfQHGxs(V2 v2_0, V2 v2_1)
	{
		double y = V2.Cross(v2_0, v2_1);
		double x = V2.Dot(v2_0, v2_1);
		return Math.Atan2(y, x);
	}

	private static double IjBMwISxoNv(V2 v2_0, V2 v2_1)
	{
		double num = jHtMwfQHGxs(v2_0, v2_1);
		if (num < -1E-06)
		{
			num += Math.PI * 2.0;
		}
		return Math.Max(0.0, num);
	}

	private static void NGrMwyPXFXi(SolidFace solidFace_0, out V3 v3_0, out V3 v3_1, out V3 v3_2)
	{
		v3_0 = solidFace_0.Vertices[0];
		V3 normal = solidFace_0.Normal;
		V3 a = ((Math.Abs(normal.Z) >= 0.9) ? V3.UnitX : V3.UnitZ);
		v3_1 = V3.Cross(a, normal).Normalize();
		v3_2 = V3.Cross(normal, v3_1).Normalize();
	}

	private static List<V2> CuBMwSQU5Vl(List<V3> list_0, V3 v3_0, V3 v3_1, V3 v3_2)
	{
		List<V2> list = new List<V2>(list_0.Count);
		foreach (V3 item in list_0)
		{
			V3 a = item - v3_0;
			list.Add(new V2(V3.Dot(a, v3_1), V3.Dot(a, v3_2)));
		}
		return list;
	}

	private static bool O7xMwWr6laR(List<V2> list_0, V2 v2_0)
	{
		bool flag = false;
		int count = list_0.Count;
		int num = 0;
		int index = count - 1;
		while (num < count)
		{
			V2 v = list_0[num];
			V2 v2 = list_0[index];
			if (v.Y > v2_0.Y != v2.Y > v2_0.Y && v2_0.X < (v2.X - v.X) * (v2_0.Y - v.Y) / (v2.Y - v.Y + 1E-12) + v.X)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	private static double A5nMw8UGbcM(List<V2> list_0, V2 v2_0)
	{
		double num = double.MaxValue;
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			double num2 = X1JMw59F4Te(v2_0, list_0[i], list_0[(i + 1) % count]);
			if (!(num2 >= num))
			{
				num = num2;
			}
		}
		return num;
	}

	private static double X1JMw59F4Te(V2 v2_0, V2 v2_1, V2 v2_2)
	{
		V2 v = v2_2 - v2_1;
		double num = V2.Dot(v, v);
		if (num >= 1E-08)
		{
			double num2 = Math.Max(0.0, Math.Min(1.0, V2.Dot(v2_0 - v2_1, v) / num));
			V2 v2 = v2_1 + v * num2;
			return (v2_0 - v2).Length;
		}
		return (v2_0 - v2_1).Length;
	}

	[CompilerGenerated]
	internal static List<V3> SMEMwOTIVUc(V3 v3_0, V3 v3_1, V3 v3_2, V3 v3_3, double double_0)
	{
		List<V3> list = new List<V3>(6);
		for (int i = 0; i < 6; i++)
		{
			double num = Math.PI / 6.0 + Math.PI * 2.0 * (double)i / 6.0;
			list.Add(v3_0 + v3_1 * (double_0 * Math.Cos(num)) + v3_2 * (double_0 * Math.Sin(num)));
		}
		if (V3.Dot(SolidFace.pWLTJDr1fdQ(list), v3_3) < 0.0)
		{
			list.Reverse();
		}
		return list;
	}

	internal static bool eoGHXiQ5Em7CWvNBEyUx()
	{
		return BqfgrEQ5KIrJNq8u0TIN == null;
	}
}

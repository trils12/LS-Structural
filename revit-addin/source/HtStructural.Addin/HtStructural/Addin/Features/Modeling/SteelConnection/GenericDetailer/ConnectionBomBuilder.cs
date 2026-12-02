using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Drawing;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public static class ConnectionBomBuilder
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public double C9AhcDGa0Df;

		public DrawingScene AEAhcb41IBf;

		public double BpOhcvJOvYT;

		public double joMhcBqN6C9;

		internal static _003C_003Ec__DisplayClass12_0 bpaw0Zy29TAs0UPp19Fc;

		internal double cHShcPkH8Mr(double c)
		{
			return c * C9AhcDGa0Df;
		}

		internal void HekhcRyENyk(double y, string layer)
		{
			AEAhcb41IBf.Lines.Add(new SceneLine
			{
				X1 = BpOhcvJOvYT,
				Y1 = y,
				X2 = BpOhcvJOvYT + joMhcBqN6C9,
				Y2 = y,
				Layer = layer,
				Symbol = true
			});
		}

		internal void hL8hcJWvAxk(double x, double ya, double yb, string layer)
		{
			AEAhcb41IBf.Lines.Add(new SceneLine
			{
				X1 = x,
				Y1 = ya,
				X2 = x,
				Y2 = yb,
				Layer = layer,
				Symbol = true
			});
		}

		internal static bool pleLWqy2xcBxP8jpx2Ym()
		{
			return bpaw0Zy29TAs0UPp19Fc == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_1
	{
		public V2 LRuhcws2TgT;

		public V2 CKChcQ0FSmb;

		internal static _003C_003Ec__DisplayClass13_1 juXC2ay2TcGwYYL2JERR;

		internal V2 UnBhchjbiSZ(V2 q)
		{
			return new V2(V2.Dot(q, LRuhcws2TgT), V2.Dot(q, CKChcQ0FSmb));
		}

		internal static bool WwHyT6y23rn8NEZ0fntb()
		{
			return juXC2ay2TcGwYYL2JERR == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public V2 Nghhc130mBW;

		public V2 cGrhc7vlBv9;

		public List<V2> RUmhcOxlGK5;

		public double ljohcq6eTFm;

		public double THRhcgl5kqC;

		internal static _003C_003Ec__DisplayClass15_0 NYbsN0y2PZNds585ep1d;

		internal V2 IaVhc6oPmYp(V2 q)
		{
			return new V2(V2.Dot(q, Nghhc130mBW), V2.Dot(q, cGrhc7vlBv9));
		}

		internal V2 s2Qhcrr6Hoc(double x)
		{
			List<V2> list = RUmhcOxlGK5.Where((V2 q) => Math.Abs(q.X - x) <= 1.8).ToList();
			double y = ((list.Count <= 0) ? ljohcq6eTFm : list.Max((V2 q) => q.Y));
			return new V2(x, y);
		}

		internal V2 DJuhcXsO6Yd(double x)
		{
			List<V2> list = RUmhcOxlGK5.Where((V2 q) => Math.Abs(q.X - x) <= 1.8).ToList();
			double y = ((list.Count <= 0) ? 0.0 : list.Min((V2 q) => q.Y));
			return new V2(x, y);
		}

		internal V2 Br1hc04P3iW(double y)
		{
			List<V2> list = RUmhcOxlGK5.Where((V2 q) => Math.Abs(q.Y - y) <= 1.8).ToList();
			return new V2((list.Count <= 0) ? 0.0 : list.Min((V2 q) => q.X), y);
		}

		internal V2 G0whc2OvmaM(double y)
		{
			List<V2> list = RUmhcOxlGK5.Where((V2 q) => Math.Abs(q.Y - y) <= 1.8).ToList();
			return new V2((list.Count <= 0) ? THRhcgl5kqC : list.Max((V2 q) => q.X), y);
		}

		internal bool WPshcfQZjIA(PlateHole h)
		{
			return h.Center.Y >= 0.5 * ljohcq6eTFm;
		}

		internal bool OgRhcIXqZPM(PlateHole h)
		{
			return h.Center.Y < 0.5 * ljohcq6eTFm;
		}

		internal bool u0ahcyV6ZES(V2 q)
		{
			return q.Y > 0.2 * ljohcq6eTFm;
		}

		internal bool tfehcSD2VsQ(V2 q)
		{
			if (q.Y >= 0.8 * ljohcq6eTFm)
			{
				return false;
			}
			return q.Y <= 0.35 * ljohcq6eTFm;
		}

		internal bool adKhcWPvJPy(PlateHole h)
		{
			return h.Center.X < 0.5 * THRhcgl5kqC;
		}

		internal bool QF6hc8jBuNT(PlateHole h)
		{
			return h.Center.X >= 0.5 * THRhcgl5kqC;
		}

		internal bool gCZhc5mmgdq(V2 q)
		{
			return q.X <= 0.55 * THRhcgl5kqC;
		}

		internal bool AkmhcuHQ2wc(V2 q)
		{
			return q.X >= 0.45 * THRhcgl5kqC;
		}

		internal static bool N2V1h7y2RgYq2MYvrIfK()
		{
			return NYbsN0y2PZNds585ep1d == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public V2 XhYhT3lwDY1;

		public V2 Cd0hTZG2FrW;

		private static _003C_003Ec__DisplayClass19_0 jketb0y2oM7LySZgr5Us;

		internal V2 a2phTTcUdUT(V2 q)
		{
			return new V2(V2.Dot(q, XhYhT3lwDY1), V2.Dot(q, Cd0hTZG2FrW));
		}

		internal static bool whFK9qy2kDdbZ4oOUO30()
		{
			return jketb0y2oM7LySZgr5Us == null;
		}
	}

	internal static object GmnRFWrMuC5RBA7R8nh6;

	public static double DUpTTw2u6M8(double double_0)
	{
		if (double_0 > 14.0)
		{
			if (double_0 > 24.0)
			{
				return double_0 + 3.0;
			}
			return double_0 + 2.0;
		}
		return double_0 + 1.0;
	}

	public static double ARtTTQMMivC(IList<V2> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count < 2)
		{
			return 0.0;
		}
		double num = 0.0;
		int count = ilist_0.Count;
		for (int i = 0; i < count; i++)
		{
			num += (ilist_0[(i + 1) % count] - ilist_0[i]).Length;
		}
		return num;
	}

	public static List<V2> g0hTT6MibqB(PlatePart platePart_0, IList<PlateHole>? holes = null)
	{
		if (platePart_0.ShopOutline == null || platePart_0.ShopOutline.Count < 3 || (holes != null && holes.Count != 0))
		{
			return platePart_0.Outline;
		}
		return platePart_0.ShopOutline;
	}

	public static double FZ3TTrG9XUv(PlatePart platePart_0, IList<PlateHole>? holes = null)
	{
		List<V2> list = g0hTT6MibqB(platePart_0, holes);
		if (list == null || list.Count < 3)
		{
			return 0.0;
		}
		double num = Math.Abs(Polygon2DUtils.n5STJxCdkEP(list));
		double num2 = holes?.Sum((PlateHole h) => Math.PI / 4.0 * h.NK3TcF4hMbv * h.NK3TcF4hMbv) ?? 0.0;
		double num3 = Math.Max(0.0, num - num2);
		double num4 = ARtTTQMMivC(list) * Math.Max(platePart_0.Thickness, 0.1);
		return (2.0 * num3 + num4) * 1E-06;
	}

	public static double BVHTTXZHiEF(MemberPart memberPart_0)
	{
		double num = Math.Max(memberPart_0.H, 1.0);
		double num2 = Math.Max(memberPart_0.B, 1.0);
		double num3 = Polygon2DUtils.LIQTJ9ofBZV(memberPart_0.Tw, 0.5, num2 * 0.9);
		double num4 = Polygon2DUtils.LIQTJ9ofBZV(memberPart_0.Tf, 0.5, num * 0.45);
		switch (memberPart_0.Profile)
		{
		case ProfileKind.Angle:
			return (num + num2 - num3) * num3;
		default:
			return num * num2;
		case ProfileKind.I:
		case ProfileKind.Channel:
			return 2.0 * num2 * num4 + Math.Max(0.0, num - 2.0 * num4) * num3;
		case ProfileKind.Box:
			return num2 * num - Math.Max(0.0, num2 - 2.0 * num3) * Math.Max(0.0, num - 2.0 * num3);
		case ProfileKind.Pipe:
		{
			double num5 = Math.Max(0.0, 0.5 * num - num3);
			return Math.PI * (0.25 * num * num - num5 * num5);
		}
		}
	}

	public static double TYPTT0qnIcP(MemberPart memberPart_0)
	{
		double num = Math.Max(memberPart_0.H, 1.0);
		double num2 = Math.Max(memberPart_0.B, 1.0);
		double num3 = Polygon2DUtils.LIQTJ9ofBZV(memberPart_0.Tw, 0.5, num2 * 0.9);
		switch (memberPart_0.Profile)
		{
		case ProfileKind.I:
		case ProfileKind.Channel:
			return Math.Max(0.0, 2.0 * num + 4.0 * num2 - 2.0 * num3);
		case ProfileKind.Pipe:
			return Math.PI * num;
		default:
			return 2.0 * (num + num2);
		}
	}

	public static List<PlateHole> rXLTT2sMPSs(PlatePart platePart_0, ConnectionModel connectionModel_0, IList<BoltGripInfo>? boltInfos)
	{
		List<PlateHole> list = new List<PlateHole>();
		if (platePart_0.Outline == null || platePart_0.Outline.Count < 3)
		{
			return list;
		}
		PartPlaneHelper.Fn4TPsYjE4Z(platePart_0.Depth, Math.Max(platePart_0.Thickness, 0.1), platePart_0.Side, out var double_, out var double_2);
		foreach (BoltGroup bolt in connectionModel_0.Bolts)
		{
			if (bolt.Plane != platePart_0.Plane || bolt.Points.Count == 0)
			{
				continue;
			}
			double nK3TcF4hMbv = DUpTTw2u6M8(Math.Max(bolt.Diameter, 4.0));
			for (int i = 0; i < bolt.Points.Count; i++)
			{
				V2 FZnhTRv5QIC = bolt.Points[i];
				if (!Polygon2DUtils.RILTJjwnsS3(platePart_0.Outline, FZnhTRv5QIC))
				{
					continue;
				}
				bool flag = true;
				if (boltInfos == null || boltInfos.Count <= 0)
				{
					flag = Math.Abs(bolt.Depth - platePart_0.Depth) <= 400.0;
				}
				else
				{
					BoltGripInfo boltGripInfo2 = null;
					foreach (BoltGripInfo boltInfo in boltInfos)
					{
						if (boltInfo.GroupId == bolt.Id && boltInfo.Index == i)
						{
							boltGripInfo2 = boltInfo;
							break;
						}
					}
					if (boltGripInfo2 != null && boltGripInfo2.GripFound)
					{
						flag = !(boltGripInfo2.GripStart > double_2 + 2.0) && boltGripInfo2.GripEnd >= double_ - 2.0;
					}
				}
				if (flag && !list.Any((PlateHole h) => (h.Center - FZnhTRv5QIC).Length < 1.0))
				{
					list.Add(new PlateHole
					{
						Center = FZnhTRv5QIC,
						vGwTcAExbmf = bolt.Diameter,
						NK3TcF4hMbv = nK3TcF4hMbv
					});
				}
			}
		}
		return list;
	}

	public static List<PlateMarkGroup> vkmTTf5hi6r(ConnectionModel connectionModel_0, IList<BoltGripInfo>? boltInfos, bool bool_0, out Dictionary<string, PlateMarkGroup> dictionary_0)
	{
		dictionary_0 = new Dictionary<string, PlateMarkGroup>();
		List<PlateMarkGroup> list = new List<PlateMarkGroup>();
		Dictionary<string, PlateMarkGroup> dictionary = new Dictionary<string, PlateMarkGroup>();
		foreach (PlatePart plate in connectionModel_0.Plates)
		{
			if (plate.Outline != null && plate.Outline.Count >= 3)
			{
				List<PlateHole> list2 = rXLTT2sMPSs(plate, connectionModel_0, boltInfos);
				List<V2> ilist_ = g0hTT6MibqB(plate, list2);
				MS1TTS3Fncq(ilist_, out var double_, out var double_2, out var _);
				double num = Math.Abs(Polygon2DUtils.n5STJxCdkEP(ilist_));
				double num2 = list2.Sum((PlateHole h) => Math.PI / 4.0 * h.NK3TcF4hMbv * h.NK3TcF4hMbv);
				double netAreaMm = Math.Max(0.0, num - num2);
				double unitWeightKg = num * Math.Max(plate.Thickness, 0.1) * 7.85E-06;
				double unitPaintAreaM = FZ3TTrG9XUv(plate, list2);
				string key = ((!bool_0) ? plate.Id : nGNTTIY8Iko(plate, ilist_, double_, double_2, num, list2));
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = new PlateMarkGroup
					{
						Mark = ((!string.IsNullOrWhiteSpace(plate.Name)) ? plate.Name.Trim() : "PL"),
						Representative = plate,
						Thickness = plate.Thickness,
						WidthB = Math.Round(double_),
						LengthL = Math.Round(double_2),
						NetAreaMm2 = netAreaMm,
						UnitWeightKg = unitWeightKg,
						UnitPaintAreaM2 = unitPaintAreaM
					};
					value.Holes.AddRange(list2);
					dictionary[key] = value;
					list.Add(value);
				}
				value.Members.Add(plate);
				dictionary_0[plate.Id] = value;
			}
		}
		return list;
	}

	private static string nGNTTIY8Iko(object object_1, IList<V2> ilist_0, double double_0, double double_1, double double_2, List<PlateHole> list_0)
	{
		List<V2> list = Polygon2DUtils.P6FTJmIlNxC(ilist_0);
		int count = list.Count;
		List<string> list2 = new List<string>(count);
		for (int i = 0; i < count; i++)
		{
			double length = (list[(i + 1) % count] - list[i]).Length;
			list2.Add(Math.Round(length).ToString("0", CultureInfo.InvariantCulture));
		}
		string text = nGCTTyP1Tom(list2);
		V2 c = V2.Zero;
		foreach (V2 item in list)
		{
			c += item;
		}
		c *= 1.0 / (double)count;
		List<string> values = list_0.Select((PlateHole h) => string.Format(CultureInfo.InvariantCulture, "{0:0.#}@{1:0}", h.NK3TcF4hMbv, (h.Center - c).Length)).OrderBy((string s) => s, StringComparer.Ordinal).ToList();
		string text2 = ((!string.IsNullOrWhiteSpace(((PartBase)object_1).Name)) ? ((PartBase)object_1).Name.Trim().ToUpperInvariant() : "PL");
		return string.Format(CultureInfo.InvariantCulture, "MK{0}|T{1:0.#}|M{2}|B{3:0}|L{4:0}|A{5:0}|E({6})|H({7})", text2, ((PlatePart)object_1).Thickness, (((PlatePart)object_1).Material ?? "CCT38").Trim().ToUpperInvariant(), double_0, double_1, double_2 / 100.0, text, string.Join(",", values));
	}

	private static string nGCTTyP1Tom(List<string> list_0)
	{
		if (list_0.Count != 0)
		{
			int count = list_0.Count;
			string text = string.Empty;
			for (int i = 0; i < 2; i++)
			{
				List<string> list = ((i != 0) ? list_0.AsEnumerable().Reverse().ToList() : list_0);
				for (int j = 0; j < count; j++)
				{
					List<string> list2 = new List<string>(count);
					for (int k = 0; k < count; k++)
					{
						list2.Add(list[(j + k) % count]);
					}
					string text2 = string.Join("-", list2);
					if (text.Length == 0 || string.CompareOrdinal(text2, text) < 0)
					{
						text = text2;
					}
				}
			}
			return text;
		}
		return string.Empty;
	}

	public static void MS1TTS3Fncq(IList<V2> ilist_0, out double double_0, out double double_1, out V2 v2_0)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		v2_0 = new V2(1.0, 0.0);
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		int count = ilist_0.Count;
		V2 zero = V2.Zero;
		foreach (V2 item in ilist_0)
		{
			zero += item;
		}
		zero *= 1.0 / (double)count;
		double num = -1.0;
		int num2 = -1;
		for (int i = 0; i < count; i++)
		{
			V2 v = ilist_0[(i + 1) % count] - ilist_0[i];
			double length = v.Length;
			if (!(length >= 25.0))
			{
				continue;
			}
			V2 a = v.Normalize();
			for (int j = i + 1; j < count; j++)
			{
				V2 v2 = ilist_0[(j + 1) % count] - ilist_0[j];
				double length2 = v2.Length;
				if (!(length2 >= 25.0))
				{
					continue;
				}
				V2 b = v2.Normalize();
				if (Math.Abs(V2.Dot(a, b)) <= 0.05)
				{
					double num3 = length + length2;
					if (num3 > num)
					{
						num = num3;
						num2 = ((length < length2) ? j : i);
					}
				}
			}
		}
		if (num2 < 0)
		{
			double num4 = double.MaxValue;
			for (int k = 0; k < count; k++)
			{
				V2 v3 = ilist_0[(k + 1) % count] - ilist_0[k];
				if (!(v3.Length >= 1E-06))
				{
					continue;
				}
				V2 v4 = v3.Normalize();
				V2 v5 = new V2(0.0 - v4.Y, v4.X);
				double num5 = double.MaxValue;
				double num6 = double.MinValue;
				double num7 = double.MaxValue;
				double num8 = double.MinValue;
				foreach (V2 item2 in ilist_0)
				{
					double num9 = V2.Dot(item2, v4);
					double num10 = V2.Dot(item2, v5);
					if (!(num9 >= num5))
					{
						num5 = num9;
					}
					if (!(num9 <= num6))
					{
						num6 = num9;
					}
					if (!(num10 >= num7))
					{
						num7 = num10;
					}
					if (num10 > num8)
					{
						num8 = num10;
					}
				}
				double num11 = num6 - num5;
				double num12 = num8 - num7;
				double num13 = num11 * num12;
				if (num13 < num4 - 0.001)
				{
					num4 = num13;
					if (num11 < num12)
					{
						double_1 = num12;
						double_0 = num11;
						v2_0 = v5;
					}
					else
					{
						double_1 = num11;
						double_0 = num12;
						v2_0 = v4;
					}
				}
			}
			if (!(v2_0.X >= -1E-06) || (Math.Abs(v2_0.X) <= 1E-06 && !(v2_0.Y >= 0.0)))
			{
				v2_0 = -v2_0;
			}
			return;
		}
		V2 v6 = ilist_0[num2];
		V2 v7 = ilist_0[(num2 + 1) % count];
		V2 v8 = (v7 - v6).Normalize();
		V2 v9 = new V2(0.0 - v8.Y, v8.X);
		V2 v10 = (v6 + v7) * 0.5;
		if (!(V2.Dot(zero - v10, v9) >= 0.0))
		{
			v8 = -v8;
			v9 = new V2(0.0 - v8.Y, v8.X);
		}
		double num14 = double.MaxValue;
		double num15 = double.MinValue;
		double num16 = double.MaxValue;
		double num17 = double.MinValue;
		foreach (V2 item3 in ilist_0)
		{
			double num18 = V2.Dot(item3, v8);
			double num19 = V2.Dot(item3, v9);
			if (!(num18 >= num14))
			{
				num14 = num18;
			}
			if (!(num18 <= num15))
			{
				num15 = num18;
			}
			if (!(num19 >= num16))
			{
				num16 = num19;
			}
			if (num19 > num17)
			{
				num17 = num19;
			}
		}
		double num20 = num15 - num14;
		double num21 = num17 - num16;
		if (num20 < num21)
		{
			double_1 = num21;
			double_0 = num20;
			v2_0 = v9;
		}
		else
		{
			double_1 = num20;
			double_0 = num21;
			v2_0 = v8;
		}
	}

	public static ConnectionBomResult FcbTTWAb5rp(ConnectionModel connectionModel_0, IList<BoltGripInfo> ilist_0, bool bool_0)
	{
		ConnectionBomResult connectionBomResult = new ConnectionBomResult();
		List<PlateMarkGroup> list = vkmTTf5hi6r(connectionModel_0, ilist_0, bool_0, out var _);
		foreach (MemberPart member in connectionModel_0.Members)
		{
			if (!(member.Length < 1.0))
			{
				connectionBomResult.Rows.Add(new ConnectionBomRow
				{
					RowKind = PartKind.Member,
					MemberProfile = member.Profile,
					Mark = member.Name,
					Spec = member.ProfileText,
					SizeText = "Cấu kiện chính",
					QuantityText = "-",
					Material = "CCT38",
					UnitWeightText = "-",
					TotalWeightText = "-",
					PaintAreaText = "-"
				});
			}
		}
		foreach (PlateMarkGroup item in list)
		{
			connectionBomResult.Rows.Add(new ConnectionBomRow
			{
				RowKind = PartKind.Plate,
				PlateGroup = item,
				Mark = item.Mark,
				Spec = string.Format(CultureInfo.InvariantCulture, "PL{0:0.#}", item.Thickness),
				SizeText = string.Format(CultureInfo.InvariantCulture, "{0:0} x {1:0}", item.WidthB, item.LengthL),
				QuantityText = item.Quantity.ToString(CultureInfo.InvariantCulture),
				Material = item.Material,
				UnitWeightText = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", item.UnitWeightKg),
				TotalWeightText = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", item.TotalWeightKg),
				PaintAreaText = string.Format(CultureInfo.InvariantCulture, "{0:0.000}", item.TotalPaintAreaM2)
			});
			connectionBomResult.TotalConnectionWeightKg += item.TotalWeightKg;
			connectionBomResult.TotalConnectionPaintM2 += item.TotalPaintAreaM2;
			connectionBomResult.TotalAllWeightKg += item.TotalWeightKg;
			connectionBomResult.TotalAllPaintM2 += item.TotalPaintAreaM2;
		}
		foreach (BoltGroup g in connectionModel_0.Bolts)
		{
			if (g.Points.Count != 0)
			{
				List<BoltGripInfo> list2 = ilist_0.Where((BoltGripInfo i) => i.GroupId == g.Id).ToList();
				double num = ((list2.Count <= 0) ? (Math.Ceiling(g.Diameter * 3.0 / 5.0) * 5.0) : list2.Max((BoltGripInfo i) => i.SuggestedLength));
				double num2 = Math.Max(g.Diameter, 6.0);
				double num3 = Math.PI / 4.0 * num2 * num2 * num * 7.85E-06;
				double num4 = Math.PI * 33.0 / 80.0 * num2 * num2 * (1.8 * num2) * 7.85E-06;
				double num5 = num3 + num4;
				double num6 = num5 * (double)g.Points.Count;
				connectionBomResult.Rows.Add(new ConnectionBomRow
				{
					RowKind = PartKind.Bolt,
					Mark = g.Name,
					Spec = (g.IsRamsetBolt ? string.Format(CultureInfo.InvariantCulture, "BL Ramset M{0:0}", num2) : ((!g.IsAnchorBolt) ? string.Format(CultureInfo.InvariantCulture, "Bu lông M{0:0}", num2) : string.Format(CultureInfo.InvariantCulture, "BL neo M{0:0}", num2))),
					SizeText = (g.IsRamsetBolt ? string.Format(CultureInfo.InvariantCulture, "L cấy = {0:0}", g.AnchorEmbedLength) : ((!g.IsAnchorBolt) ? string.Format(CultureInfo.InvariantCulture, "L = {0:0}", num) : string.Format(CultureInfo.InvariantCulture, "L={0:0}+móc {1:0}", g.AnchorEmbedLength, g.AnchorHookLength))),
					QuantityText = g.Points.Count.ToString(CultureInfo.InvariantCulture),
					Material = ((!g.IsRamsetBolt) ? ("Cấp " + ((!string.IsNullOrWhiteSpace(g.Grade)) ? g.Grade : "8.8")) : ("Ramset " + ((!string.IsNullOrWhiteSpace(g.Grade)) ? g.Grade : "8.8"))),
					UnitWeightText = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", num5),
					TotalWeightText = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", num6),
					PaintAreaText = "-"
				});
				connectionBomResult.TotalConnectionWeightKg += num6;
				connectionBomResult.TotalAllWeightKg += num6;
			}
		}
		foreach (IGrouping<double, WeldPart> item2 in from w in connectionModel_0.Welds
			where w.Length >= 1.0
			group w by Math.Round(w.Size, 1) into grouping
			orderby grouping.Key
			select grouping)
		{
			double num7 = Math.Max(item2.Key, 1.0);
			double num8 = item2.Sum((WeldPart w) => w.Length);
			int num9 = item2.Count();
			double num10 = 0.5 * num7 * num7 * num8 * 7.85E-06;
			connectionBomResult.Rows.Add(new ConnectionBomRow
			{
				RowKind = PartKind.Weld,
				Mark = string.Format(CultureInfo.InvariantCulture, "Hàn hf={0:0.#}", num7),
				Spec = string.Format(CultureInfo.InvariantCulture, "Hàn góc z={0:0.#}", num7),
				SizeText = string.Format(CultureInfo.InvariantCulture, "ΣL = {0:0}", num8),
				QuantityText = num9.ToString(CultureInfo.InvariantCulture),
				Material = "E42",
				UnitWeightText = "-",
				TotalWeightText = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", num10),
				PaintAreaText = "-"
			});
			connectionBomResult.TotalConnectionWeightKg += num10;
			connectionBomResult.TotalAllWeightKg += num10;
		}
		return connectionBomResult;
	}

	public static Rect nI0TT8vNCde(DrawingScene drawingScene_0, ConnectionBomResult sahdorTTPRJgZxvQGWJ1_0, double double_0, double double_1, double double_2, double double_3, double double_4, string? customTitle = null, string? customFooterLabel = null, double double_5 = 1.0)
	{
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals38 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals38.AEAhcb41IBf = drawingScene_0;
		if (sahdorTTPRJgZxvQGWJ1_0.Rows.Count != 0)
		{
			CS_0024_003C_003E8__locals38.C9AhcDGa0Df = Math.Max(0.65, Math.Min(1.25, double_5));
			double num = ((CS_0024_003C_003E8__locals38.C9AhcDGa0Df >= 0.95) ? 1.0 : Math.Max(0.82, CS_0024_003C_003E8__locals38.C9AhcDGa0Df + 0.08));
			double[] array = new double[9] { 16.0, 18.0, 32.0, 26.0, 11.0, 18.0, 18.0, 19.0, 21.0 }.Select((double c) => c * CS_0024_003C_003E8__locals38.C9AhcDGa0Df).ToArray();
			string[] array2 = new string[9] { "KÝ HIỆU", "HÌNH DẠNG", "PROFILE / QUY CÁCH", "KÍCH THƯỚC", "SL", "VẬT LIỆU", "KL 1 CK", "TỔNG KL", "DT SƠN (m²)" };
			double num2 = array.Sum();
			double num3 = 6.6 * num;
			double num4 = 6.2 * num;
			double num5 = 7.0 * num;
			double num6 = 5.6 * num;
			int count = sahdorTTPRJgZxvQGWJ1_0.Rows.Count;
			int num7 = 1;
			double num8 = num5 + num4 + (double)count * num3 + 1.0 * num6;
			CS_0024_003C_003E8__locals38.joMhcBqN6C9 = num2 * double_2;
			double num9 = num8 * double_2;
			CS_0024_003C_003E8__locals38.BpOhcvJOvYT = double_0 - CS_0024_003C_003E8__locals38.joMhcBqN6C9;
			double num10 = double_1 + num9;
			double num11 = ((CS_0024_003C_003E8__locals38.C9AhcDGa0Df >= 0.95) ? 1.0 : Math.Max(0.78, CS_0024_003C_003E8__locals38.C9AhcDGa0Df + 0.05));
			double height = double_3 * 0.9 * num11 * double_2;
			double height2 = double_4 * 0.95 * num11 * double_2;
			CS_0024_003C_003E8__locals38.HekhcRyENyk(num10, "HT_net thay");
			CS_0024_003C_003E8__locals38.HekhcRyENyk(double_1, "HT_net thay");
			CS_0024_003C_003E8__locals38.hL8hcJWvAxk(CS_0024_003C_003E8__locals38.BpOhcvJOvYT, double_1, num10, "HT_net thay");
			CS_0024_003C_003E8__locals38.hL8hcJWvAxk(CS_0024_003C_003E8__locals38.BpOhcvJOvYT + CS_0024_003C_003E8__locals38.joMhcBqN6C9, double_1, num10, "HT_net thay");
			string text = ((!string.IsNullOrWhiteSpace(customTitle)) ? customTitle : "BẢNG THỐNG KÊ VẬT TƯ & DIỆN TÍCH SƠN LIÊN KẾT");
			double num12 = num10 - num5 * double_2;
			CS_0024_003C_003E8__locals38.HekhcRyENyk(num12, "HT_net thay");
			CS_0024_003C_003E8__locals38.AEAhcb41IBf.Texts.Add(new SceneText
			{
				X = CS_0024_003C_003E8__locals38.BpOhcvJOvYT + CS_0024_003C_003E8__locals38.joMhcBqN6C9 / 2.0,
				Y = num12 + 0.5 * num5 * double_2,
				Text = text,
				Height = height2,
				Layer = "HT_Name",
				Align = "CENTER"
			});
			double num13 = num12 - num4 * double_2;
			double num14 = double_1 + (double)num7 * num6 * double_2;
			CS_0024_003C_003E8__locals38.HekhcRyENyk(num13, "HT_net thay");
			double num15 = CS_0024_003C_003E8__locals38.BpOhcvJOvYT;
			for (int num16 = 0; num16 < array.Length; num16++)
			{
				double num17 = array[num16] * double_2;
				if (num16 > 0)
				{
					CS_0024_003C_003E8__locals38.hL8hcJWvAxk(num15, num14, num12, "HT_net manh");
				}
				CS_0024_003C_003E8__locals38.AEAhcb41IBf.Texts.Add(new SceneText
				{
					X = num15 + num17 / 2.0,
					Y = num13 + 0.5 * num4 * double_2,
					Text = array2[num16],
					Height = height,
					Layer = "HT_text",
					Align = "CENTER"
				});
				num15 += num17;
			}
			double num18 = num13;
			foreach (ConnectionBomRow row in sahdorTTPRJgZxvQGWJ1_0.Rows)
			{
				double num19 = num18 - num3 * double_2;
				CS_0024_003C_003E8__locals38.HekhcRyENyk(num19, "HT_net manh");
				string[] array3 = new string[9]
				{
					row.Mark,
					string.Empty,
					row.Spec,
					row.SizeText,
					row.QuantityText,
					row.Material,
					row.UnitWeightText,
					row.TotalWeightText,
					row.PaintAreaText
				};
				double num20 = CS_0024_003C_003E8__locals38.BpOhcvJOvYT;
				for (int num21 = 0; num21 < array.Length; num21++)
				{
					double num22 = array[num21] * double_2;
					if (num21 != 1)
					{
						CS_0024_003C_003E8__locals38.AEAhcb41IBf.Texts.Add(new SceneText
						{
							X = num20 + num22 / 2.0,
							Y = num19 + 0.5 * num3 * double_2,
							Text = array3[num21],
							Height = height,
							Layer = "HT_text",
							Align = "CENTER"
						});
					}
					else
					{
						mnlTT5mbSU7(CS_0024_003C_003E8__locals38.AEAhcb41IBf, row, num20, num19, num22, num3 * double_2, double_2);
					}
					num20 += num22;
				}
				num18 = num19;
			}
			double num23 = array.Take(array.Length - 2).Sum() * double_2;
			double num24 = array[^2] * double_2;
			double num25 = array[^1] * double_2;
			double num26 = CS_0024_003C_003E8__locals38.BpOhcvJOvYT + num23;
			double num27 = num26 + num24;
			CS_0024_003C_003E8__locals38.hL8hcJWvAxk(num26, double_1, num14, "HT_net manh");
			CS_0024_003C_003E8__locals38.hL8hcJWvAxk(num27, double_1, num14, "HT_net manh");
			string text2 = (string.IsNullOrWhiteSpace(customFooterLabel) ? "TỔNG CỘNG PHỤ KIỆN LIÊN KẾT (Bản mã + Bu lông + Hàn)" : customFooterLabel);
			CS_0024_003C_003E8__locals38.AEAhcb41IBf.Texts.Add(new SceneText
			{
				X = CS_0024_003C_003E8__locals38.BpOhcvJOvYT + num23 / 2.0,
				Y = double_1 + 0.5 * num6 * double_2,
				Text = text2,
				Height = height,
				Layer = "HT_Name",
				Align = "CENTER"
			});
			CS_0024_003C_003E8__locals38.AEAhcb41IBf.Texts.Add(new SceneText
			{
				X = num26 + num24 / 2.0,
				Y = double_1 + 0.5 * num6 * double_2,
				Text = string.Format(CultureInfo.InvariantCulture, "{0:0.00} kg", sahdorTTPRJgZxvQGWJ1_0.TotalConnectionWeightKg),
				Height = height,
				Layer = "HT_Name",
				Align = "CENTER"
			});
			CS_0024_003C_003E8__locals38.AEAhcb41IBf.Texts.Add(new SceneText
			{
				X = num27 + num25 / 2.0,
				Y = double_1 + 0.5 * num6 * double_2,
				Text = string.Format(CultureInfo.InvariantCulture, "{0:0.000} m²", sahdorTTPRJgZxvQGWJ1_0.TotalConnectionPaintM2),
				Height = height,
				Layer = "HT_Name",
				Align = "CENTER"
			});
			return new Rect(CS_0024_003C_003E8__locals38.BpOhcvJOvYT - 4.0 * double_2, double_1, CS_0024_003C_003E8__locals38.joMhcBqN6C9 + 4.0 * double_2, num9 + 4.0 * double_2);
		}
		return Rect.Empty;
	}

	private static void mnlTT5mbSU7(DrawingScene drawingScene_0, ConnectionBomRow connectionBomRow_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		double num = double_0 + 0.5 * double_2;
		double num2 = double_1 + 0.5 * double_3;
		double num3 = 0.3 * double_2;
		double num4 = 0.32 * double_3;
		switch (connectionBomRow_0.RowKind)
		{
		case PartKind.Weld:
		{
			O2uTTdvnHMb(num - num3 * 0.8, num2 - num4 * 0.35, num + num3 * 0.8, num2 - num4 * 0.35, "HT_net manh");
			double num25 = num4 * 1.05;
			ScenePolyline scenePolyline = new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = "HT_net thay",
				Fill = "#9AA0B0",
				Symbol = true
			};
			scenePolyline.gl8sm2foyLO.Add(new Point(num - num25 * 0.5, num2 - num4 * 0.35));
			scenePolyline.gl8sm2foyLO.Add(new Point(num + num25 * 0.5, num2 - num4 * 0.35));
			scenePolyline.gl8sm2foyLO.Add(new Point(num - num25 * 0.5, num2 - num4 * 0.35 + num25));
			drawingScene_0.Polys.Add(scenePolyline);
			break;
		}
		case PartKind.Plate:
		{
			PlateMarkGroup plateGroup = connectionBomRow_0.PlateGroup;
			List<V2> list = ((plateGroup?.Representative == null) ? null : g0hTT6MibqB(plateGroup.Representative, plateGroup.Holes));
			if (list != null && list.Count >= 3)
			{
				_003C_003Ec__DisplayClass13_1 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass13_1();
				List<V2> list2 = Polygon2DUtils.P6FTJmIlNxC(list);
				MS1TTS3Fncq(list2, out var _, out var _, out CS_0024_003C_003E8__locals7.LRuhcws2TgT);
				CS_0024_003C_003E8__locals7.CKChcQ0FSmb = new V2(0.0 - CS_0024_003C_003E8__locals7.LRuhcws2TgT.Y, CS_0024_003C_003E8__locals7.LRuhcws2TgT.X);
				List<V2> list3 = list2.Select((V2 q) => new V2(V2.Dot(q, CS_0024_003C_003E8__locals7.LRuhcws2TgT), V2.Dot(q, CS_0024_003C_003E8__locals7.CKChcQ0FSmb))).ToList();
				double num15 = list3.Min((V2 p) => p.X);
				double num16 = list3.Max((V2 p) => p.X);
				double num17 = list3.Min((V2 p) => p.Y);
				double num18 = list3.Max((V2 p) => p.Y);
				double num19 = Math.Max(1.0, num16 - num15);
				double num20 = Math.Max(1.0, num18 - num17);
				double num21 = Math.Min(double_2 * 0.68 / num19, double_3 * 0.64 / num20);
				double num22 = num - 0.5 * (num15 + num16) * num21;
				double num23 = num2 - 0.5 * (num17 + num18) * num21;
				for (int num24 = 0; num24 < list3.Count; num24++)
				{
					V2 v = list3[num24];
					V2 v2 = list3[(num24 + 1) % list3.Count];
					O2uTTdvnHMb(num22 + v.X * num21, num23 + v.Y * num21, num22 + v2.X * num21, num23 + v2.Y * num21);
				}
				{
					foreach (PlateHole hole in plateGroup.Holes)
					{
						V2 v3 = CS_0024_003C_003E8__locals7.UnBhchjbiSZ(hole.Center);
						double r = Math.Max(0.28 * double_4, 0.5 * hole.NK3TcF4hMbv * num21);
						drawingScene_0.Circles.Add(new SceneCircle
						{
							CX = num22 + v3.X * num21,
							CY = num23 + v3.Y * num21,
							R = r,
							Layer = "HT_net manh",
							Symbol = true
						});
					}
					break;
				}
			}
			MuaTTpBv8FC(num - num3, num2 - num4 * 0.7, num + num3, num2 + num4 * 0.7);
			break;
		}
		case PartKind.Bolt:
		{
			double num9 = num - num3 * 0.85;
			double num10 = num + num3 * 0.85;
			double num11 = num3 * 0.32;
			double num12 = num3 * 0.3;
			double num13 = num4 * 0.62;
			double num14 = num4 * 0.28;
			MuaTTpBv8FC(num9, num2 - num13, num9 + num11, num2 + num13);
			O2uTTdvnHMb(num9 + num11, num2 + num14, num10, num2 + num14);
			O2uTTdvnHMb(num9 + num11, num2 - num14, num10, num2 - num14);
			O2uTTdvnHMb(num10, num2 - num14, num10, num2 + num14);
			MuaTTpBv8FC(num10 - num12 - num3 * 0.15, num2 - num13, num10 - num3 * 0.15, num2 + num13);
			break;
		}
		case PartKind.Member:
		{
			double num5 = num4;
			double num6 = Math.Min(num3 * 0.75, num5 * 0.85);
			double num7 = num5 * 0.22;
			double num8 = num6 * 0.22;
			switch (connectionBomRow_0.MemberProfile)
			{
			case ProfileKind.Angle:
				O2uTTdvnHMb(num - num6, num2 - num5, num + num6, num2 - num5);
				O2uTTdvnHMb(num + num6, num2 - num5, num + num6, num2 - num5 + num7);
				O2uTTdvnHMb(num + num6, num2 - num5 + num7, num - num6 + num7, num2 - num5 + num7);
				O2uTTdvnHMb(num - num6 + num7, num2 - num5 + num7, num - num6 + num7, num2 + num5);
				O2uTTdvnHMb(num - num6 + num7, num2 + num5, num - num6, num2 + num5);
				O2uTTdvnHMb(num - num6, num2 + num5, num - num6, num2 - num5);
				break;
			case ProfileKind.Box:
				MuaTTpBv8FC(num - num6, num2 - num5, num + num6, num2 + num5);
				MuaTTpBv8FC(num - num6 + num7, num2 - num5 + num7, num + num6 - num7, num2 + num5 - num7, "HT_net manh");
				break;
			case ProfileKind.Pipe:
				drawingScene_0.Circles.Add(new SceneCircle
				{
					CX = num,
					CY = num2,
					R = num5,
					Layer = "HT_net thay",
					Symbol = true
				});
				drawingScene_0.Circles.Add(new SceneCircle
				{
					CX = num,
					CY = num2,
					R = num5 * 0.72,
					Layer = "HT_net manh",
					Symbol = true
				});
				break;
			case ProfileKind.I:
				MuaTTpBv8FC(num - num6, num2 + num5 - num7, num + num6, num2 + num5);
				MuaTTpBv8FC(num - num6, num2 - num5, num + num6, num2 - num5 + num7);
				O2uTTdvnHMb(num - num8 * 0.5, num2 - num5 + num7, num - num8 * 0.5, num2 + num5 - num7);
				O2uTTdvnHMb(num + num8 * 0.5, num2 - num5 + num7, num + num8 * 0.5, num2 + num5 - num7);
				break;
			default:
				MuaTTpBv8FC(num - num6, num2 - num5 * 0.5, num + num6, num2 + num5 * 0.5);
				break;
			case ProfileKind.Channel:
				O2uTTdvnHMb(num - num6, num2 - num5, num + num6, num2 - num5);
				O2uTTdvnHMb(num + num6, num2 - num5, num + num6, num2 - num5 + num7);
				O2uTTdvnHMb(num + num6, num2 - num5 + num7, num - num6 + num7, num2 - num5 + num7);
				O2uTTdvnHMb(num - num6 + num7, num2 - num5 + num7, num - num6 + num7, num2 + num5 - num7);
				O2uTTdvnHMb(num - num6 + num7, num2 + num5 - num7, num + num6, num2 + num5 - num7);
				O2uTTdvnHMb(num + num6, num2 + num5 - num7, num + num6, num2 + num5);
				O2uTTdvnHMb(num + num6, num2 + num5, num - num6, num2 + num5);
				O2uTTdvnHMb(num - num6, num2 + num5, num - num6, num2 - num5);
				break;
			}
			break;
		}
		}
		void MuaTTpBv8FC(double num26, double num27, double num28, double num29, string string_0 = "HT_net thay")
		{
			O2uTTdvnHMb(num26, num27, num28, num27, string_0);
			O2uTTdvnHMb(num28, num27, num28, num29, string_0);
			O2uTTdvnHMb(num28, num29, num26, num29, string_0);
			O2uTTdvnHMb(num26, num29, num26, num27, string_0);
		}
		void O2uTTdvnHMb(double x, double y, double x2, double y2, string string_0 = "HT_net thay")
		{
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = x,
				Y1 = y,
				X2 = x2,
				Y2 = y2,
				Layer = string_0,
				Symbol = true
			});
		}
	}

	public static List<ProjectedDrawingView> CvCTTu1XGjH(ConnectionModel connectionModel_0, IList<BoltGripInfo> ilist_0, DrawingSheetSettings drawingSheetSettings_0, int int_0)
	{
		List<ProjectedDrawingView> list = new List<ProjectedDrawingView>();
		if (drawingSheetSettings_0.IncludePlateDetails)
		{
			List<PlateMarkGroup> list2 = vkmTTf5hi6r(connectionModel_0, ilist_0, drawingSheetSettings_0.GroupIdenticalPlates, out var _);
			int num = int_0;
			{
				foreach (PlateMarkGroup item in list2)
				{
					ProjectedDrawingView projectedDrawingView2 = VCETT1CjGpD(item, drawingSheetSettings_0.FrameScale, num++, drawingSheetSettings_0.ShowBomTable);
					if (!projectedDrawingView2.IsEmpty)
					{
						list.Add(projectedDrawingView2);
					}
				}
				return list;
			}
		}
		return list;
	}

	private static ProjectedDrawingView VCETT1CjGpD(PlateMarkGroup plateMarkGroup_0, int int_0, int int_1, bool bool_0 = true)
	{
		_003C_003Ec__DisplayClass15_0 CS_0024_003C_003E8__locals74 = new _003C_003Ec__DisplayClass15_0();
		PlatePart representative = plateMarkGroup_0.Representative;
		string name = (bool_0 ? string.Format(CultureInfo.InvariantCulture, "BẢN MÃ {0} (t={1:0.#})", plateMarkGroup_0.Mark, plateMarkGroup_0.Thickness) : string.Format(CultureInfo.InvariantCulture, "BẢN MÃ {0} (PL{1:0.#}×{2:0}×{3:0} - SL:{4})", plateMarkGroup_0.Mark, plateMarkGroup_0.Thickness, plateMarkGroup_0.WidthB, plateMarkGroup_0.LengthL, plateMarkGroup_0.Quantity));
		DrawingViewDef def = new DrawingViewDef
		{
			Name = name,
			Kind = DrawingViewKind.Front,
			Scale = Math.Max(1, int_0),
			ShowDims = true,
			ShowTags = true
		};
		ProjectedDrawingView projectedDrawingView2 = new ProjectedDrawingView
		{
			Def = def,
			ViewIndex = int_1
		};
		List<V2> list = Polygon2DUtils.P6FTJmIlNxC(g0hTT6MibqB(representative, plateMarkGroup_0.Holes));
		if (list.Count >= 3)
		{
			MS1TTS3Fncq(list, out var _, out var _, out CS_0024_003C_003E8__locals74.Nghhc130mBW);
			CS_0024_003C_003E8__locals74.cGrhc7vlBv9 = new V2(0.0 - CS_0024_003C_003E8__locals74.Nghhc130mBW.Y, CS_0024_003C_003E8__locals74.Nghhc130mBW.X);
			CS_0024_003C_003E8__locals74.RUmhcOxlGK5 = Polygon2DUtils.P6FTJmIlNxC(list.Select((V2 q) => new V2(V2.Dot(q, CS_0024_003C_003E8__locals74.Nghhc130mBW), V2.Dot(q, CS_0024_003C_003E8__locals74.cGrhc7vlBv9))).ToList());
			double num = CS_0024_003C_003E8__locals74.RUmhcOxlGK5.Min((V2 q) => q.X);
			double num2 = CS_0024_003C_003E8__locals74.RUmhcOxlGK5.Min((V2 q) => q.Y);
			for (int num3 = 0; num3 < CS_0024_003C_003E8__locals74.RUmhcOxlGK5.Count; num3++)
			{
				CS_0024_003C_003E8__locals74.RUmhcOxlGK5[num3] = new V2(CS_0024_003C_003E8__locals74.RUmhcOxlGK5[num3].X - num, CS_0024_003C_003E8__locals74.RUmhcOxlGK5[num3].Y - num2);
			}
			CS_0024_003C_003E8__locals74.THRhcgl5kqC = CS_0024_003C_003E8__locals74.RUmhcOxlGK5.Max((V2 q) => q.X);
			CS_0024_003C_003E8__locals74.ljohcq6eTFm = CS_0024_003C_003E8__locals74.RUmhcOxlGK5.Max((V2 q) => q.Y);
			for (int num4 = 0; num4 < CS_0024_003C_003E8__locals74.RUmhcOxlGK5.Count; num4++)
			{
				V2 v = CS_0024_003C_003E8__locals74.RUmhcOxlGK5[num4];
				V2 v2 = CS_0024_003C_003E8__locals74.RUmhcOxlGK5[(num4 + 1) % CS_0024_003C_003E8__locals74.RUmhcOxlGK5.Count];
				projectedDrawingView2.Segments.Add(new DrawingSegment
				{
					A = v,
					B = v2,
					Hidden = false,
					gcTTDyMJ6cp = representative.Id,
					Kind = PartKind.Plate
				});
				projectedDrawingView2.cVUTclWkmDy(v);
				projectedDrawingView2.cVUTclWkmDy(v2);
			}
			List<PlateHole> list2 = new List<PlateHole>();
			foreach (PlateHole hole in plateMarkGroup_0.Holes)
			{
				V2 v3 = CS_0024_003C_003E8__locals74.IaVhc6oPmYp(hole.Center) - new V2(num, num2);
				list2.Add(new PlateHole
				{
					Center = v3,
					vGwTcAExbmf = hole.vGwTcAExbmf,
					NK3TcF4hMbv = hole.NK3TcF4hMbv
				});
				double double_3 = hole.NK3TcF4hMbv * 0.5;
				double num5 = hole.NK3TcF4hMbv * 0.8;
				projectedDrawingView2.SymbolCircles.Add(new DrawingCircle(v3, double_3));
				projectedDrawingView2.SymbolThinLines.Add(new V2[2]
				{
					v3 - new V2(num5, 0.0),
					v3 + new V2(num5, 0.0)
				});
				projectedDrawingView2.SymbolThinLines.Add(new V2[2]
				{
					v3 - new V2(0.0, num5),
					v3 + new V2(0.0, num5)
				});
				projectedDrawingView2.cVUTclWkmDy(v3 - new V2(num5, num5));
				projectedDrawingView2.cVUTclWkmDy(v3 + new V2(num5, num5));
			}
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			List<PlateHole> source = list2.Where((PlateHole h) => h.Center.Y >= 0.5 * CS_0024_003C_003E8__locals74.ljohcq6eTFm).ToList();
			List<PlateHole> source2 = list2.Where((PlateHole h) => h.Center.Y < 0.5 * CS_0024_003C_003E8__locals74.ljohcq6eTFm).ToList();
			List<double> list3 = tdsTTzVa8DC(list2.Select((PlateHole h) => h.Center.X), 0.0, CS_0024_003C_003E8__locals74.THRhcgl5kqC);
			List<double> list4 = tdsTTzVa8DC(source.Select((PlateHole h) => h.Center.X), 0.0, CS_0024_003C_003E8__locals74.THRhcgl5kqC);
			List<double> list5 = tdsTTzVa8DC(source2.Select((PlateHole h) => h.Center.X), 0.0, CS_0024_003C_003E8__locals74.THRhcgl5kqC);
			bool flag;
			if (!(flag = list4.Count > 2 && list5.Count > 2 && !WqRT3VjK50S(list4, list5)))
			{
				if (list3.Count > 2)
				{
					for (int num10 = 0; num10 + 1 < list3.Count; num10++)
					{
						double G7AhTivLEPJ = list3[num10];
						double rZQhTe9W9cD = list3[num10 + 1];
						V2 a = (from h in list2
							where Math.Abs(h.Center.X - G7AhTivLEPJ) <= 1.8
							orderby h.Center.Y descending
							select h.Center).DefaultIfEmpty(CS_0024_003C_003E8__locals74.s2Qhcrr6Hoc(G7AhTivLEPJ)).First();
						V2 b = (from h in list2
							where Math.Abs(h.Center.X - rZQhTe9W9cD) <= 1.8
							orderby h.Center.Y descending
							select h.Center).DefaultIfEmpty(CS_0024_003C_003E8__locals74.s2Qhcrr6Hoc(rZQhTe9W9cD)).First();
						projectedDrawingView2.Dims.Add(new DrawingDimension
						{
							A = a,
							B = b,
							Horizontal = true,
							Side = 1,
							Level = num6,
							Key = string.Format(CultureInfo.InvariantCulture, "PD|HT|H|{0}", num10)
						});
					}
					num6++;
				}
			}
			else
			{
				for (int num11 = 0; num11 + 1 < list4.Count; num11++)
				{
					double RuIhczT1QQm = list4[num11];
					double ow3hTVTREyM = list4[num11 + 1];
					V2 a2 = (from h in source
						where Math.Abs(h.Center.X - RuIhczT1QQm) <= 1.8
						select h.Center).DefaultIfEmpty(CS_0024_003C_003E8__locals74.s2Qhcrr6Hoc(RuIhczT1QQm)).First();
					V2 b2 = (from h in source
						where Math.Abs(h.Center.X - ow3hTVTREyM) <= 1.8
						select h.Center).DefaultIfEmpty(CS_0024_003C_003E8__locals74.s2Qhcrr6Hoc(ow3hTVTREyM)).First();
					projectedDrawingView2.Dims.Add(new DrawingDimension
					{
						A = a2,
						B = b2,
						Horizontal = true,
						Side = 1,
						Level = num6,
						Key = string.Format(CultureInfo.InvariantCulture, "PD|HT|H|{0}", num11)
					});
				}
				num6++;
				for (int num12 = 0; num12 + 1 < list5.Count; num12++)
				{
					double jOBhTHX88G4 = list5[num12];
					double lHjhTUSZoH5 = list5[num12 + 1];
					V2 a3 = (from h in source2
						where Math.Abs(h.Center.X - jOBhTHX88G4) <= 1.8
						select h.Center).DefaultIfEmpty(CS_0024_003C_003E8__locals74.DJuhcXsO6Yd(jOBhTHX88G4)).First();
					V2 b3 = (from h in source2
						where Math.Abs(h.Center.X - lHjhTUSZoH5) <= 1.8
						select h.Center).DefaultIfEmpty(CS_0024_003C_003E8__locals74.DJuhcXsO6Yd(lHjhTUSZoH5)).First();
					projectedDrawingView2.Dims.Add(new DrawingDimension
					{
						A = a3,
						B = b3,
						Horizontal = true,
						Side = -1,
						Level = num7,
						Key = string.Format(CultureInfo.InvariantCulture, "PD|HB|H|{0}", num12)
					});
				}
				num7++;
			}
			List<double> list6 = tdsTTzVa8DC(from q in CS_0024_003C_003E8__locals74.RUmhcOxlGK5
				where q.Y > 0.2 * CS_0024_003C_003E8__locals74.ljohcq6eTFm
				select q.X, 0.0, CS_0024_003C_003E8__locals74.THRhcgl5kqC);
			List<double> list7 = tdsTTzVa8DC(from q in CS_0024_003C_003E8__locals74.RUmhcOxlGK5
				where !(q.Y >= 0.8 * CS_0024_003C_003E8__locals74.ljohcq6eTFm) && q.Y <= 0.35 * CS_0024_003C_003E8__locals74.ljohcq6eTFm
				select q.X, 0.0, CS_0024_003C_003E8__locals74.THRhcgl5kqC);
			if (list6.Count > 2 && (list3.Count <= 2 || flag || !WqRT3VjK50S(list6, list3)))
			{
				for (int num13 = 0; num13 + 1 < list6.Count; num13++)
				{
					V2 a4 = CS_0024_003C_003E8__locals74.s2Qhcrr6Hoc(list6[num13]);
					V2 b4 = CS_0024_003C_003E8__locals74.s2Qhcrr6Hoc(list6[num13 + 1]);
					projectedDrawingView2.Dims.Add(new DrawingDimension
					{
						A = a4,
						B = b4,
						Horizontal = true,
						Side = 1,
						Level = num6,
						Key = string.Format(CultureInfo.InvariantCulture, "PD|HT|V|{0}", num13)
					});
				}
				num6++;
			}
			if (list7.Count > 2 && !WqRT3VjK50S(list7, list6))
			{
				for (int num14 = 0; num14 + 1 < list7.Count; num14++)
				{
					V2 a5 = CS_0024_003C_003E8__locals74.DJuhcXsO6Yd(list7[num14]);
					V2 b5 = CS_0024_003C_003E8__locals74.DJuhcXsO6Yd(list7[num14 + 1]);
					projectedDrawingView2.Dims.Add(new DrawingDimension
					{
						A = a5,
						B = b5,
						Horizontal = true,
						Side = -1,
						Level = num7,
						Key = string.Format(CultureInfo.InvariantCulture, "PD|HB|V|{0}", num14)
					});
				}
				num7++;
			}
			if (num6 <= 0)
			{
				projectedDrawingView2.Dims.Add(new DrawingDimension
				{
					A = CS_0024_003C_003E8__locals74.s2Qhcrr6Hoc(0.0),
					B = CS_0024_003C_003E8__locals74.s2Qhcrr6Hoc(CS_0024_003C_003E8__locals74.THRhcgl5kqC),
					Horizontal = true,
					Side = 1,
					Level = 0,
					Key = "PD|H|ALL"
				});
			}
			else
			{
				projectedDrawingView2.Dims.Add(new DrawingDimension
				{
					A = CS_0024_003C_003E8__locals74.DJuhcXsO6Yd(0.0),
					B = CS_0024_003C_003E8__locals74.DJuhcXsO6Yd(CS_0024_003C_003E8__locals74.THRhcgl5kqC),
					Horizontal = true,
					Side = -1,
					Level = num7,
					Key = "PD|H|ALL"
				});
			}
			List<PlateHole> source3 = list2.Where((PlateHole h) => h.Center.X < 0.5 * CS_0024_003C_003E8__locals74.THRhcgl5kqC).ToList();
			List<PlateHole> source4 = list2.Where((PlateHole h) => h.Center.X >= 0.5 * CS_0024_003C_003E8__locals74.THRhcgl5kqC).ToList();
			List<double> list8 = tdsTTzVa8DC(list2.Select((PlateHole h) => h.Center.Y), 0.0, CS_0024_003C_003E8__locals74.ljohcq6eTFm);
			List<double> list9 = tdsTTzVa8DC(source3.Select((PlateHole h) => h.Center.Y), 0.0, CS_0024_003C_003E8__locals74.ljohcq6eTFm);
			List<double> list10 = tdsTTzVa8DC(source4.Select((PlateHole h) => h.Center.Y), 0.0, CS_0024_003C_003E8__locals74.ljohcq6eTFm);
			if (list9.Count > 2 && list10.Count > 2 && !WqRT3VjK50S(list9, list10))
			{
				for (int num15 = 0; num15 + 1 < list9.Count; num15++)
				{
					double go1hT9ONlS4 = list9[num15];
					double EunhTxk0GLR = list9[num15 + 1];
					V2 a6 = (from h in source3
						where Math.Abs(h.Center.Y - go1hT9ONlS4) <= 1.8
						select h.Center).DefaultIfEmpty(CS_0024_003C_003E8__locals74.Br1hc04P3iW(go1hT9ONlS4)).First();
					V2 b6 = (from h in source3
						where Math.Abs(h.Center.Y - EunhTxk0GLR) <= 1.8
						select h.Center).DefaultIfEmpty(CS_0024_003C_003E8__locals74.Br1hc04P3iW(EunhTxk0GLR)).First();
					projectedDrawingView2.Dims.Add(new DrawingDimension
					{
						A = a6,
						B = b6,
						Horizontal = false,
						Side = -1,
						Level = num8,
						Key = string.Format(CultureInfo.InvariantCulture, "PD|VL|H|{0}", num15)
					});
				}
				num8++;
				for (int num16 = 0; num16 + 1 < list10.Count; num16++)
				{
					double gqAhTN9jU6E = list10[num16];
					double smVhTcE2Fjx = list10[num16 + 1];
					V2 a7 = (from h in source4
						where Math.Abs(h.Center.Y - gqAhTN9jU6E) <= 1.8
						select h.Center).DefaultIfEmpty(CS_0024_003C_003E8__locals74.G0whc2OvmaM(gqAhTN9jU6E)).First();
					V2 b7 = (from h in source4
						where Math.Abs(h.Center.Y - smVhTcE2Fjx) <= 1.8
						select h.Center).DefaultIfEmpty(CS_0024_003C_003E8__locals74.G0whc2OvmaM(smVhTcE2Fjx)).First();
					projectedDrawingView2.Dims.Add(new DrawingDimension
					{
						A = a7,
						B = b7,
						Horizontal = false,
						Side = 1,
						Level = num9,
						Key = string.Format(CultureInfo.InvariantCulture, "PD|VR|H|{0}", num16)
					});
				}
				num9++;
			}
			else if (list8.Count > 2)
			{
				for (int num17 = 0; num17 + 1 < list8.Count; num17++)
				{
					double yKnhc4j4FBV = list8[num17];
					double vJshcooBBCE = list8[num17 + 1];
					V2 a8 = (from h in list2
						where Math.Abs(h.Center.Y - yKnhc4j4FBV) <= 1.8
						orderby h.Center.X descending
						select h.Center).DefaultIfEmpty(CS_0024_003C_003E8__locals74.G0whc2OvmaM(yKnhc4j4FBV)).First();
					V2 b8 = (from h in list2
						where Math.Abs(h.Center.Y - vJshcooBBCE) <= 1.8
						orderby h.Center.X descending
						select h.Center).DefaultIfEmpty(CS_0024_003C_003E8__locals74.G0whc2OvmaM(vJshcooBBCE)).First();
					projectedDrawingView2.Dims.Add(new DrawingDimension
					{
						A = a8,
						B = b8,
						Horizontal = false,
						Side = 1,
						Level = num9,
						Key = string.Format(CultureInfo.InvariantCulture, "PD|VR|H|{0}", num17)
					});
				}
				num9++;
			}
			List<double> list11 = tdsTTzVa8DC(from q in CS_0024_003C_003E8__locals74.RUmhcOxlGK5
				where q.X <= 0.55 * CS_0024_003C_003E8__locals74.THRhcgl5kqC
				select q.Y, 0.0, CS_0024_003C_003E8__locals74.ljohcq6eTFm);
			List<double> list12 = tdsTTzVa8DC(from q in CS_0024_003C_003E8__locals74.RUmhcOxlGK5
				where q.X >= 0.45 * CS_0024_003C_003E8__locals74.THRhcgl5kqC
				select q.Y, 0.0, CS_0024_003C_003E8__locals74.ljohcq6eTFm);
			if (list11.Count > 2)
			{
				for (int num18 = 0; num18 + 1 < list11.Count; num18++)
				{
					V2 a9 = CS_0024_003C_003E8__locals74.Br1hc04P3iW(list11[num18]);
					V2 b9 = CS_0024_003C_003E8__locals74.Br1hc04P3iW(list11[num18 + 1]);
					projectedDrawingView2.Dims.Add(new DrawingDimension
					{
						A = a9,
						B = b9,
						Horizontal = false,
						Side = -1,
						Level = num8,
						Key = string.Format(CultureInfo.InvariantCulture, "PD|VL|V|{0}", num18)
					});
				}
				num8++;
			}
			if (list12.Count > 2 && !WqRT3VjK50S(list12, list11))
			{
				for (int num19 = 0; num19 + 1 < list12.Count; num19++)
				{
					V2 a10 = CS_0024_003C_003E8__locals74.G0whc2OvmaM(list12[num19]);
					V2 b10 = CS_0024_003C_003E8__locals74.G0whc2OvmaM(list12[num19 + 1]);
					projectedDrawingView2.Dims.Add(new DrawingDimension
					{
						A = a10,
						B = b10,
						Horizontal = false,
						Side = 1,
						Level = num9,
						Key = string.Format(CultureInfo.InvariantCulture, "PD|VR|V|{0}", num19)
					});
				}
				num9++;
			}
			projectedDrawingView2.Dims.Add(new DrawingDimension
			{
				A = CS_0024_003C_003E8__locals74.G0whc2OvmaM(0.0),
				B = CS_0024_003C_003E8__locals74.G0whc2OvmaM(CS_0024_003C_003E8__locals74.ljohcq6eTFm),
				Horizontal = false,
				Side = 1,
				Level = num9,
				Key = "PD|V|ALL"
			});
			if (list2.Count > 0)
			{
				PlateHole fgkjLuTcoUc6KrpvWkI1 = (from h in list2
					orderby h.Center.Y descending, h.Center.X
					select h).First();
				projectedDrawingView2.Tags.Add(new DrawingTag
				{
					Anchor = fgkjLuTcoUc6KrpvWkI1.Center,
					Text = string.Format(CultureInfo.InvariantCulture, "{0} lỗ Ø{1:0.#}", list2.Count, fgkjLuTcoUc6KrpvWkI1.NK3TcF4hMbv),
					Key = "T|HOLE|" + plateMarkGroup_0.Mark,
					Kind = AnnKind.Part
				});
			}
			return projectedDrawingView2;
		}
		return projectedDrawingView2;
	}

	public static string pFKTT7blxf6(ConnectionModel connectionModel_0, IList<BoltGripInfo> ilist_0, DrawingSheetSettings drawingSheetSettings_0)
	{
		List<PlateMarkGroup> list = vkmTTf5hi6r(connectionModel_0, ilist_0, drawingSheetSettings_0.GroupIdenticalPlates, out var _);
		if (list.Count != 0)
		{
			string text = eYiTTqWrAir((!string.IsNullOrWhiteSpace(connectionModel_0.Name)) ? connectionModel_0.Name : "LK");
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "Xuất bản vẽ Shop Bản Mã (DXF 1:1 CNC + Tổng hợp)",
				Filter = "AutoCAD DXF 1:1 (*.dxf)|*.dxf",
				FileName = text + "_SHOP_PLATES.dxf"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				string fileName = saveFileDialog.FileName;
				string text2 = Path.GetDirectoryName(fileName) ?? Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
				int num = 0;
				foreach (PlateMarkGroup item in list)
				{
					string path = string.Format(CultureInfo.InvariantCulture, "{0}_{1}_PL{2:0.#}_SL{3}.dxf", eYiTTqWrAir(fileNameWithoutExtension), eYiTTqWrAir(item.Mark), item.Thickness, item.Quantity);
					string path2 = Path.Combine(text2, path);
					string contents = AAcTTaogwkB(item, connectionModel_0.Name ?? "LK");
					File.WriteAllText(path2, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					num++;
				}
				string contents2 = bWCTTKxNF7V(list, connectionModel_0.Name ?? "LK");
				File.WriteAllText(fileName, contents2, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				string text3 = string.Empty;
				try
				{
					List<ProjectedDrawingView> list2 = new List<ProjectedDrawingView>();
					int num2 = 0;
					foreach (PlateMarkGroup item2 in list)
					{
						ProjectedDrawingView projectedDrawingView2 = VCETT1CjGpD(item2, drawingSheetSettings_0.FrameScale, num2++);
						if (!projectedDrawingView2.IsEmpty)
						{
							list2.Add(projectedDrawingView2);
						}
					}
					if (list2.Count > 0)
					{
						ConnectionBomResult bom = w0ITTOVT6Zl(list);
						DrawingSheetSettings drawingSheetSettings = new DrawingSheetSettings
						{
							Paper = drawingSheetSettings_0.Paper,
							FrameScale = drawingSheetSettings_0.FrameScale,
							SheetPrefix = drawingSheetSettings_0.SheetPrefix + "-PL",
							ShowBomTable = true,
							IncludePlateDetails = true,
							SeparatePlateShopSheet = false,
							GroupIdenticalPlates = drawingSheetSettings_0.GroupIdenticalPlates
						};
						if (!AutoCadComInterop.Export(DrawingSheetLayoutEngine.OCST3prSsYo(list2, drawingSheetSettings, (connectionModel_0.Name ?? "LK") + " - SHOP BẢN MÃ", bom), drawingSheetSettings.FrameScale, (connectionModel_0.Name ?? "LK") + "_SHOP_PL").StartsWith("Không tìm thấy", StringComparison.OrdinalIgnoreCase))
						{
							text3 = " + Đã bắn tờ Shop Bản Mã sang AutoCAD.";
						}
					}
				}
				catch
				{
				}
				return string.Format(CultureInfo.InvariantCulture, "Đã xuất {0} file DXF 1:1 CNC từng tấm + 1 file tổng hợp ({1}) tại: {2}{3}", num, Path.GetFileName(fileName), text2, text3);
			}
			return "Đã hủy xuất Shop bản mã.";
		}
		return "Chưa có bản mã nào trong liên kết để xuất Shop.";
	}

	private static ConnectionBomResult w0ITTOVT6Zl(IList<PlateMarkGroup> ilist_0)
	{
		ConnectionBomResult connectionBomResult = new ConnectionBomResult();
		foreach (PlateMarkGroup item in ilist_0)
		{
			connectionBomResult.Rows.Add(new ConnectionBomRow
			{
				RowKind = PartKind.Plate,
				PlateGroup = item,
				Mark = item.Mark,
				Spec = string.Format(CultureInfo.InvariantCulture, "PL{0:0.#}", item.Thickness),
				SizeText = string.Format(CultureInfo.InvariantCulture, "{0:0} x {1:0}", item.WidthB, item.LengthL),
				QuantityText = item.Quantity.ToString(CultureInfo.InvariantCulture),
				Material = item.Material,
				UnitWeightText = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", item.UnitWeightKg),
				TotalWeightText = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", item.TotalWeightKg),
				PaintAreaText = string.Format(CultureInfo.InvariantCulture, "{0:0.000}", item.TotalPaintAreaM2)
			});
			connectionBomResult.TotalConnectionWeightKg += item.TotalWeightKg;
			connectionBomResult.TotalConnectionPaintM2 += item.TotalPaintAreaM2;
			connectionBomResult.TotalAllWeightKg += item.TotalWeightKg;
			connectionBomResult.TotalAllPaintM2 += item.TotalPaintAreaM2;
		}
		return connectionBomResult;
	}

	private static string eYiTTqWrAir(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "PL";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		StringBuilder stringBuilder = new StringBuilder(string_0.Length);
		string text = string_0.Trim();
		foreach (char c in text)
		{
			stringBuilder.Append((!Enumerable.Contains(invalidFileNameChars, c) && c != ' ') ? c : '_');
		}
		return stringBuilder.ToString();
	}

	private static void Q7WTTgWQkHF(PlateMarkGroup plateMarkGroup_0, out List<V2> list_0, out List<PlateHole> list_1, out double double_0, out double double_1)
	{
		_003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass19_0();
		List<V2> list = Polygon2DUtils.P6FTJmIlNxC(g0hTT6MibqB(plateMarkGroup_0.Representative, plateMarkGroup_0.Holes));
		MS1TTS3Fncq(list, out var _, out var _, out CS_0024_003C_003E8__locals7.XhYhT3lwDY1);
		CS_0024_003C_003E8__locals7.Cd0hTZG2FrW = new V2(0.0 - CS_0024_003C_003E8__locals7.XhYhT3lwDY1.Y, CS_0024_003C_003E8__locals7.XhYhT3lwDY1.X);
		list_0 = list.Select((V2 q) => new V2(V2.Dot(q, CS_0024_003C_003E8__locals7.XhYhT3lwDY1), V2.Dot(q, CS_0024_003C_003E8__locals7.Cd0hTZG2FrW))).ToList();
		double num = list_0.Min((V2 q) => q.X);
		double num2 = list_0.Min((V2 q) => q.Y);
		for (int num3 = 0; num3 < list_0.Count; num3++)
		{
			list_0[num3] = new V2(list_0[num3].X - num, list_0[num3].Y - num2);
		}
		double_0 = list_0.Max((V2 q) => q.X);
		double_1 = list_0.Max((V2 q) => q.Y);
		list_1 = new List<PlateHole>(plateMarkGroup_0.Holes.Count);
		foreach (PlateHole hole in plateMarkGroup_0.Holes)
		{
			list_1.Add(new PlateHole
			{
				Center = CS_0024_003C_003E8__locals7.a2phTTcUdUT(hole.Center) - new V2(num, num2),
				vGwTcAExbmf = hole.vGwTcAExbmf,
				NK3TcF4hMbv = hole.NK3TcF4hMbv
			});
		}
	}

	private static string AAcTTaogwkB(PlateMarkGroup plateMarkGroup_0, object object_1)
	{
		Q7WTTgWQkHF(plateMarkGroup_0, out var list_, out var list_2, out var double_, out var double_2);
		StringBuilder stringBuilder = new StringBuilder();
		BIfTTEnx5d6(stringBuilder);
		FTaTTYwnig1(stringBuilder, plateMarkGroup_0, list_, list_2, double_, double_2, 0.0, 0.0, bool_0: true);
		b00TT4CR2Rc(stringBuilder);
		return stringBuilder.ToString();
	}

	private static string bWCTTKxNF7V(IList<PlateMarkGroup> ilist_0, object object_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		BIfTTEnx5d6(stringBuilder);
		double num = 0.0;
		foreach (PlateMarkGroup item in ilist_0)
		{
			Q7WTTgWQkHF(item, out var list_, out var list_2, out var double_, out var double_2);
			FTaTTYwnig1(stringBuilder, item, list_, list_2, double_, double_2, num, 0.0, bool_0: true);
			num += Math.Max(double_, 120.0) + 140.0;
		}
		b00TT4CR2Rc(stringBuilder);
		return stringBuilder.ToString();
	}

	private static void BIfTTEnx5d6(StringBuilder stringBuilder_0)
	{
		stringBuilder_0.AppendLine("0\nSECTION\n2\nHEADER\n9\n$INSUNITS\n70\n4\n0\nENDSEC");
		stringBuilder_0.AppendLine("0\nSECTION\n2\nENTITIES");
	}

	private static void b00TT4CR2Rc(StringBuilder stringBuilder_0)
	{
		stringBuilder_0.AppendLine("0\nENDSEC\n0\nEOF");
	}

	private static string jt6TTou5Msx(double double_0)
	{
		return double_0.ToString("0.###", CultureInfo.InvariantCulture);
	}

	private static void V3FTTkMkD18(StringBuilder stringBuilder_0, double double_0, double double_1, double double_2, double double_3, string string_0, int int_0)
	{
		stringBuilder_0.AppendLine("0\nLINE\n8\n" + string_0 + "\n62\n" + int_0);
		stringBuilder_0.AppendLine("10\n" + jt6TTou5Msx(double_0) + "\n20\n" + jt6TTou5Msx(double_1) + "\n30\n0");
		stringBuilder_0.AppendLine("11\n" + jt6TTou5Msx(double_2) + "\n21\n" + jt6TTou5Msx(double_3) + "\n31\n0");
	}

	private static void w56TTAxxw6T(StringBuilder stringBuilder_0, double double_0, double double_1, double double_2, string string_0, int int_0)
	{
		stringBuilder_0.AppendLine("0\nCIRCLE\n8\n" + string_0 + "\n62\n" + int_0);
		stringBuilder_0.AppendLine("10\n" + jt6TTou5Msx(double_0) + "\n20\n" + jt6TTou5Msx(double_1) + "\n30\n0\n40\n" + jt6TTou5Msx(double_2));
	}

	private static void eFbTTF208TG(StringBuilder stringBuilder_0, double double_0, double double_1, double double_2, string string_0, string string_1, int int_0)
	{
		stringBuilder_0.AppendLine("0\nTEXT\n8\n" + string_1 + "\n62\n" + int_0);
		stringBuilder_0.AppendLine("10\n" + jt6TTou5Msx(double_0) + "\n20\n" + jt6TTou5Msx(double_1) + "\n30\n0\n40\n" + jt6TTou5Msx(double_2));
		stringBuilder_0.AppendLine("1\n" + string_0);
	}

	private static void FTaTTYwnig1(StringBuilder stringBuilder_0, PlateMarkGroup plateMarkGroup_0, List<V2> list_0, List<PlateHole> list_1, double double_0, double double_1, double double_2, double double_3, bool bool_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			V2 v = list_0[i];
			V2 v2 = list_0[(i + 1) % list_0.Count];
			V3FTTkMkD18(stringBuilder_0, double_2 + v.X, double_3 + v.Y, double_2 + v2.X, double_3 + v2.Y, "CUT_OUTER", 3);
		}
		foreach (PlateHole item in list_1)
		{
			double num = double_2 + item.Center.X;
			double num2 = double_3 + item.Center.Y;
			double double_4 = item.NK3TcF4hMbv * 0.5;
			double num3 = item.NK3TcF4hMbv * 0.75;
			w56TTAxxw6T(stringBuilder_0, num, num2, double_4, "CUT_HOLES", 1);
			V3FTTkMkD18(stringBuilder_0, num - num3, num2, num + num3, num2, "CENTER", 8);
			V3FTTkMkD18(stringBuilder_0, num, num2 - num3, num, num2 + num3, "CENTER", 8);
		}
		if (!bool_0)
		{
			return;
		}
		List<double> list = (from x in list_0.Select((V2 q) => tsUT3nscjK5(q.X)).Concat(list_1.Select((PlateHole h) => tsUT3nscjK5(h.Center.X))).Distinct()
			orderby x
			select x).ToList();
		for (int num4 = list.Count - 1; num4 > 0; num4--)
		{
			if (!(list[num4] - list[num4 - 1] >= 1.0))
			{
				list.RemoveAt(num4);
			}
		}
		double num5 = double_3 + double_1 + 18.0;
		for (int num6 = 0; num6 + 1 < list.Count; num6++)
		{
			double num7 = double_2 + list[num6];
			double num8 = double_2 + list[num6 + 1];
			V3FTTkMkD18(stringBuilder_0, num7, double_3 + double_1 + 3.0, num7, num5 + 4.0, "DIM", 8);
			V3FTTkMkD18(stringBuilder_0, num8, double_3 + double_1 + 3.0, num8, num5 + 4.0, "DIM", 8);
			V3FTTkMkD18(stringBuilder_0, num7, num5, num8, num5, "DIM", 2);
			eFbTTF208TG(stringBuilder_0, 0.5 * (num7 + num8) - 4.0, num5 + 2.5, 5.5, (list[num6 + 1] - list[num6]).ToString("0.#", CultureInfo.InvariantCulture), "DIM", 2);
		}
		if (list.Count > 2)
		{
			double num9 = double_2 + list[0];
			double num10 = double_2 + list[list.Count - 1];
			double num11 = num5 + 14.0;
			V3FTTkMkD18(stringBuilder_0, num9, num5, num9, num11 + 4.0, "DIM", 8);
			V3FTTkMkD18(stringBuilder_0, num10, num5, num10, num11 + 4.0, "DIM", 8);
			V3FTTkMkD18(stringBuilder_0, num9, num11, num10, num11, "DIM", 2);
			eFbTTF208TG(stringBuilder_0, 0.5 * (num9 + num10) - 6.0, num11 + 2.5, 6.0, (list[list.Count - 1] - list[0]).ToString("0.#", CultureInfo.InvariantCulture), "DIM", 2);
		}
		List<double> list2 = (from y in list_0.Select((V2 q) => tsUT3nscjK5(q.Y)).Concat(list_1.Select((PlateHole h) => tsUT3nscjK5(h.Center.Y))).Distinct()
			orderby y
			select y).ToList();
		for (int num12 = list2.Count - 1; num12 > 0; num12--)
		{
			if (!(list2[num12] - list2[num12 - 1] >= 1.0))
			{
				list2.RemoveAt(num12);
			}
		}
		double num13 = double_2 + double_0 + 18.0;
		for (int num14 = 0; num14 + 1 < list2.Count; num14++)
		{
			double num15 = double_3 + list2[num14];
			double num16 = double_3 + list2[num14 + 1];
			V3FTTkMkD18(stringBuilder_0, double_2 + double_0 + 3.0, num15, num13 + 4.0, num15, "DIM", 8);
			V3FTTkMkD18(stringBuilder_0, double_2 + double_0 + 3.0, num16, num13 + 4.0, num16, "DIM", 8);
			V3FTTkMkD18(stringBuilder_0, num13, num15, num13, num16, "DIM", 2);
			eFbTTF208TG(stringBuilder_0, num13 + 3.0, 0.5 * (num15 + num16) - 2.5, 5.5, (list2[num14 + 1] - list2[num14]).ToString("0.#", CultureInfo.InvariantCulture), "DIM", 2);
		}
		if (list2.Count > 2)
		{
			double num17 = double_3 + list2[0];
			double num18 = double_3 + list2[list2.Count - 1];
			double num19 = num13 + 16.0;
			V3FTTkMkD18(stringBuilder_0, num13, num17, num19 + 4.0, num17, "DIM", 8);
			V3FTTkMkD18(stringBuilder_0, num13, num18, num19 + 4.0, num18, "DIM", 8);
			V3FTTkMkD18(stringBuilder_0, num19, num17, num19, num18, "DIM", 2);
			eFbTTF208TG(stringBuilder_0, num19 + 3.0, 0.5 * (num17 + num18) - 2.5, 6.0, (list2[list2.Count - 1] - list2[0]).ToString("0.#", CultureInfo.InvariantCulture), "DIM", 2);
		}
		string string_ = string.Format(CultureInfo.InvariantCulture, "{0}: PL{1:0.#} x {2:0} x {3:0}  |  VL: {4}  |  SL: {5}  |  KL: {6:0.00} kg/ck ({7:0.00} kg)", plateMarkGroup_0.Mark, plateMarkGroup_0.Thickness, plateMarkGroup_0.WidthB, plateMarkGroup_0.LengthL, plateMarkGroup_0.Material, plateMarkGroup_0.Quantity, plateMarkGroup_0.UnitWeightKg, plateMarkGroup_0.TotalWeightKg);
		eFbTTF208TG(stringBuilder_0, double_2, double_3 - 14.0, 7.0, string_, "TEXT", 7);
		if (list_1.Count > 0)
		{
			string string_2 = string.Format(CultureInfo.InvariantCulture, "Lỗ khoan: {0} lỗ D={1:0.#} mm (Bu lông M{2:0})", list_1.Count, list_1[0].NK3TcF4hMbv, list_1[0].vGwTcAExbmf);
			eFbTTF208TG(stringBuilder_0, double_2, double_3 - 25.0, 5.8, string_2, "TEXT", 7);
		}
	}

	[CompilerGenerated]
	internal static double FFDTTtgWYvt(double double_0)
	{
		return Math.Round(double_0 * 2.0) / 2.0;
	}

	[CompilerGenerated]
	internal static List<double> tdsTTzVa8DC(IEnumerable<double> ienumerable_0, double double_0, double double_1)
	{
		List<double> list = (from v in (from num2 in ienumerable_0.Concat(new double[2] { double_0, double_1 })
				select Math.Round(num2 * 2.0) / 2.0).Distinct()
			orderby v
			select v).ToList();
		for (int num = list.Count - 1; num > 0; num--)
		{
			if (!(list[num] - list[num - 1] >= 2.0))
			{
				if (num != list.Count - 1)
				{
					list.RemoveAt(num);
				}
				else
				{
					list.RemoveAt(num - 1);
				}
			}
		}
		return list;
	}

	[CompilerGenerated]
	internal static bool WqRT3VjK50S(List<double> list_0, List<double> list_1)
	{
		if (list_0.Count == list_1.Count)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				if (!(Math.Abs(list_0[i] - list_1[i]) <= 1.5))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	internal static double tsUT3nscjK5(double double_0)
	{
		return Math.Round(double_0 * 2.0) / 2.0;
	}

	internal static bool Vkt9LLrM14Udt4NuI1jm()
	{
		return GmnRFWrMuC5RBA7R8nh6 == null;
	}
}

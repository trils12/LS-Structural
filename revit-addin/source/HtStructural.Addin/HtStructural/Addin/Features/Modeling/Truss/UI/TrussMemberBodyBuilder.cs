using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public static class TrussMemberBodyBuilder
{
	private static object C2GgY8Qv5yT4S0iDAcCI;

	public static List<TrussMemberBody> mw8lxOcwSut(List<TrussMemberData> list_0, List<TrussNodeData> list_1, double double_0, double double_1, double double_2 = 60.0)
	{
		List<TrussMemberBody> list = new List<TrussMemberBody>();
		if (list_0 == null || list_1 == null || list_0.Count == 0 || list_1.Count == 0)
		{
			return list;
		}
		Dictionary<int, TrussNodeData> dictionary = new Dictionary<int, TrussNodeData>();
		foreach (TrussNodeData item in list_1)
		{
			dictionary[item.Id] = item;
		}
		foreach (TrussMemberData item2 in list_0)
		{
			if (dictionary.TryGetValue(item2.StartNodeId, out var value) && dictionary.TryGetValue(item2.EndNodeId, out var value2))
			{
				TrussMemberBody trussMemberBody2 = Bp9lxqpdl07(item2, value, value2, list_0, list_1, double_0, double_1, double_2);
				if (trussMemberBody2 != null)
				{
					list.Add(trussMemberBody2);
				}
			}
		}
		return list;
	}

	public static TrussMemberBody Bp9lxqpdl07(TrussMemberData trussMemberData_0, TrussNodeData trussNodeData_0, TrussNodeData trussNodeData_1, List<TrussMemberData> list_0, List<TrussNodeData> list_1, double double_0, double double_1, double double_2 = 60.0)
	{
		if (trussMemberData_0 == null || trussNodeData_0 == null || trussNodeData_1 == null)
		{
			return null;
		}
		double x = trussNodeData_0.X;
		double y = trussNodeData_0.Y;
		double x2 = trussNodeData_1.X;
		double y2 = trussNodeData_1.Y;
		double num = x2 - x;
		double num2 = y2 - y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 > 0.001)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = 0.0 - num5;
			double num7 = num4;
			double num8 = ((trussMemberData_0.Profile != null && !(trussMemberData_0.Profile.Height <= 0.0)) ? trussMemberData_0.Profile.Height : double_2);
			double num9 = num8 / 2.0;
			double double_3 = ((double_0 <= 0.0) ? 40.0 : double_0);
			double num10 = GussetPlateCalculator.jhGlMZy5FUO(trussMemberData_0, trussNodeData_0, list_0, list_1, double_3);
			double num11 = GussetPlateCalculator.jhGlMZy5FUO(trussMemberData_0, trussNodeData_1, list_0, list_1, double_3);
			double num12 = x + num4 * num10;
			double num13 = y + num5 * num10;
			double num14 = x2 - num4 * num11;
			double num15 = y2 - num5 * num11;
			double num16 = Math.Atan2(num2, num) * 180.0 / Math.PI;
			if (!(num16 >= 0.0))
			{
				num16 += 360.0;
			}
			TrussMemberBody trussMemberBody2 = new TrussMemberBody();
			trussMemberBody2.MemberId = trussMemberData_0.Id;
			trussMemberBody2.Type = trussMemberData_0.Type;
			trussMemberBody2.ProfileName = trussMemberData_0.Profile?.Name;
			trussMemberBody2.ProfileDepthMm = num8;
			trussMemberBody2.CenterStart = new TrussPoint2D(x, y);
			trussMemberBody2.CenterEnd = new TrussPoint2D(x2, y2);
			trussMemberBody2.CutStart = new TrussPoint2D(num12, num13);
			trussMemberBody2.CutEnd = new TrussPoint2D(num14, num15);
			trussMemberBody2.Corners = new TrussPoint2D[4]
			{
				new TrussPoint2D(num12 + num6 * num9, num13 + num7 * num9),
				new TrussPoint2D(num14 + num6 * num9, num15 + num7 * num9),
				new TrussPoint2D(num14 - num6 * num9, num15 - num7 * num9),
				new TrussPoint2D(num12 - num6 * num9, num13 - num7 * num9)
			};
			trussMemberBody2.AngleDeg = num16;
			trussMemberBody2.GeomLengthMm = num3;
			trussMemberBody2.CutLengthMm = num3 - num10 - num11 + double_1;
			trussMemberBody2.SetbackStartMm = num10;
			trussMemberBody2.SetbackEndMm = num11;
			trussMemberBody2.ExtensionMm = double_1;
			return trussMemberBody2;
		}
		return null;
	}

	public static TrussPoint2D[] wnYlxgvoZOx(TrussMemberBody trussMemberBody_0, TrussNodeData trussNodeData_0, double double_0)
	{
		if (trussMemberBody_0 == null || trussNodeData_0 == null)
		{
			return new TrussPoint2D[0];
		}
		bool flag = Dist(trussMemberBody_0.CenterStart, new TrussPoint2D(trussNodeData_0.X, trussNodeData_0.Y)) <= Dist(trussMemberBody_0.CenterEnd, new TrussPoint2D(trussNodeData_0.X, trussNodeData_0.Y));
		TrussPoint2D trussPoint2D2 = ((!flag) ? trussMemberBody_0.CutEnd : trussMemberBody_0.CutStart);
		TrussPoint2D trussPoint2D3 = ((!flag) ? trussMemberBody_0.CutStart : trussMemberBody_0.CutEnd);
		double num = trussPoint2D3.X - trussPoint2D2.X;
		double num2 = trussPoint2D3.Y - trussPoint2D2.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 > 1E-06)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = 0.0 - num5;
			double num7 = num4;
			double num8 = trussMemberBody_0.ProfileDepthMm / 2.0;
			double num9 = Math.Min(double_0, num3);
			double x = trussNodeData_0.X;
			double y = trussNodeData_0.Y;
			double num10 = trussPoint2D2.X - x;
			double num11 = trussPoint2D2.Y - y;
			double num12 = num10 + num4 * num9;
			double num13 = num11 + num5 * num9;
			return new TrussPoint2D[4]
			{
				new TrussPoint2D(num10 + num6 * num8, num11 + num7 * num8),
				new TrussPoint2D(num12 + num6 * num8, num13 + num7 * num8),
				new TrussPoint2D(num12 - num6 * num8, num13 - num7 * num8),
				new TrussPoint2D(num10 - num6 * num8, num11 - num7 * num8)
			};
		}
		return new TrussPoint2D[0];
	}

	private static double Dist(TrussPoint2D a, TrussPoint2D b)
	{
		double num = a.X - b.X;
		double num2 = a.Y - b.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	internal static bool D9AAvpQvuCfD51dvVCgA()
	{
		return C2GgY8Qv5yT4S0iDAcCI == null;
	}
}

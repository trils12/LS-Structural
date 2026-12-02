using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal static class ConnectionSideViewBuilder
{
	private static object LkJ9ftQWkujybe9yxw5L;

	private static V3 P3(HtPoint3 p)
	{
		return new V3(p.X, p.Y, p.Z);
	}

	internal static ConnectionSideViewData? biBMP485Ybe(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0)
	{
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> BZYJEfJS4Sp = new HashSet<string>(htConnectionComponent_0.PartIds, StringComparer.Ordinal);
		List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) => BZYJEfJS4Sp.Contains(p.Id)).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		HtPart htPart = list.FirstOrDefault((HtPart p) => p.Kind == HtPartKind.BoltGroup && p.BoltPoints2D != null && p.BoltPoints2D.Count > 0);
		V3 v = ((htPart?.LocalU != null) ? P3(htPart.LocalU).Normalize() : new V3(0.0, 1.0, 0.0));
		if (v.Length < 0.5)
		{
			v = new V3(0.0, 1.0, 0.0);
		}
		V3 b = ((Math.Abs(v.Z) <= 0.9) ? new V3(0.0, 0.0, 1.0) : new V3(1.0, 0.0, 0.0));
		V3 v2 = V3.Cross(v, b).Normalize();
		b = V3.Cross(v2, v).Normalize();
		ConnectionSideViewData connectionSideViewData = new ConnectionSideViewData
		{
			Title = htConnectionComponent_0.Name
		};
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		List<(HtPart, PartSolid)> list2 = new List<(HtPart, PartSolid)>();
		foreach (HtPart item3 in list)
		{
			PartSolid partSolid;
			try
			{
				partSolid = HtPartSolidBuilder.RUOMwCVryiR(item3, bool_0: false);
			}
			catch
			{
				continue;
			}
			list2.Add((item3, partSolid));
			foreach (SolidFace face in partSolid.Faces)
			{
				foreach (V3 vertex in face.Vertices)
				{
					double val = V3.Dot(vertex, v2);
					double val2 = V3.Dot(vertex, b);
					num = Math.Min(num, val);
					num2 = Math.Max(num2, val);
					num3 = Math.Min(num3, val2);
					num4 = Math.Max(num4, val2);
				}
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		double num5 = Math.Max(150.0, (num2 - num) * 0.35);
		double num6 = Math.Max(150.0, (num4 - num3) * 0.35);
		connectionSideViewData.ViewMin = new Point(num - num5, num3 - num6);
		connectionSideViewData.ViewMax = new Point(num2 + num5, num4 + num6);
		string[] array = new string[2] { htConnectionComponent_0.PrimaryPartId, htConnectionComponent_0.SecondaryPartId };
		foreach (string dBQJEyPLIYc in array)
		{
			HtPart htPart2 = (string.IsNullOrEmpty(dBQJEyPLIYc) ? null : htSteelModel_0.Parts.FirstOrDefault((HtPart p) => p.Id == dBQJEyPLIYc));
			if (htPart2 != null)
			{
				try
				{
					list2.Insert(0, (htPart2, HtPartSolidBuilder.RUOMwCVryiR(htPart2, bool_0: false)));
				}
				catch
				{
				}
			}
		}
		List<ProjectedFace> list3 = new List<ProjectedFace>();
		foreach (var item4 in list2)
		{
			HtPart item = item4.Item1;
			PartSolid item2 = item4.Item2;
			Color color = HtSteelViewport3D.f66MbUKDRqN(item.Role);
			foreach (SolidFace face2 in item2.Faces)
			{
				double num8 = V3.Dot(face2.Normal, v);
				if (num8 > 1E-06)
				{
					continue;
				}
				PointCollection pointCollection = new PointCollection(face2.Vertices.Count);
				double num9 = 0.0;
				bool flag = false;
				foreach (V3 vertex2 in face2.Vertices)
				{
					double num10 = V3.Dot(vertex2, v2);
					double num11 = V3.Dot(vertex2, b);
					pointCollection.Add(new Point(num10, num11));
					num9 += V3.Dot(vertex2, v);
					Point val3 = connectionSideViewData.ViewMin;
					if (!(num10 >= val3.X))
					{
						continue;
					}
					val3 = connectionSideViewData.ViewMax;
					if (!(num10 <= val3.X))
					{
						continue;
					}
					val3 = connectionSideViewData.ViewMin;
					if (num11 >= val3.Y)
					{
						val3 = connectionSideViewData.ViewMax;
						if (num11 <= val3.Y)
						{
							flag = true;
						}
					}
				}
				if (flag || BZYJEfJS4Sp.Contains(item.Id))
				{
					((Freezable)pointCollection).Freeze();
					double num12 = 0.45 + 0.55 * Math.Abs(num8);
					list3.Add(new ProjectedFace
					{
						Points = pointCollection,
						Depth = num9 / (double)face2.Vertices.Count,
						Fill = Color.FromRgb((byte)((double)(int)color.R * num12), (byte)((double)(int)color.G * num12), (byte)((double)(int)color.B * num12))
					});
				}
			}
		}
		connectionSideViewData.Faces = list3.OrderByDescending((ProjectedFace f) => f.Depth).ToList();
		if (htPart != null)
		{
			w4qMPo7xhCU(list, htPart, htConnectionComponent_0, connectionSideViewData);
		}
		return connectionSideViewData;
	}

	private static void w4qMPo7xhCU(List<HtPart> list_0, HtPart htPart_0, HtConnectionComponent htConnectionComponent_0, ConnectionSideViewData oh4S47MJoNMQLAL2OZw3_0)
	{
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		V3 v = P3(htPart_0.Start);
		V3 v2 = P3(htPart_0.End);
		V3 v3 = (v2 - v).Normalize();
		V3 b = ((htPart_0.LocalU == null) ? new V3(0.0, 1.0, 0.0) : P3(htPart_0.LocalU).Normalize());
		V3 b2 = ((htPart_0.LocalV == null) ? V3.Cross(v3, b).Normalize() : P3(htPart_0.LocalV).Normalize());
		V3 v4 = (v + v2) * 0.5;
		HtPart htPart = null;
		double num = double.MaxValue;
		foreach (HtPart item in list_0.Where((HtPart p) => p.Kind == HtPartKind.Plate && p.Section != null && p.Outline2D == null))
		{
			V3 v5 = P3(item.Start);
			V3 v6 = P3(item.End);
			V3 v7 = v6 - v5;
			if (!(v7.Length < 1.0) && !(Math.Abs(V3.Dot(v7.Normalize(), v3)) > 0.2))
			{
				V3 v8 = (v5 + v6) * 0.5;
				double num2 = Math.Abs(V3.Dot(v8 - v4, v3));
				double num3 = Math.Abs(V3.Dot(v8 - v4, b));
				double num4 = num2 + num3 * 0.2;
				if (item.Mark.StartsWith("EP", StringComparison.OrdinalIgnoreCase) || item.Mark.StartsWith("BP", StringComparison.OrdinalIgnoreCase))
				{
					num4 -= 50.0;
				}
				if (num4 < num)
				{
					num = num4;
					htPart = item;
				}
			}
		}
		if (htPart == null)
		{
			return;
		}
		V3 v9 = P3(htPart.Start);
		V3 v10 = P3(htPart.End);
		V3 v11 = (v9 + v10) * 0.5;
		double val = V3.Dot(v9 - v4, b2);
		double val2 = V3.Dot(v10 - v4, b2);
		double topFlangeWidthStart = htPart.Section.TopFlangeWidthStart;
		double depthStart = htPart.Section.DepthStart;
		double num5 = V3.Dot(v11 - v4, b);
		bool flag;
		double num6 = ((!(flag = Math.Abs(b2.Z) > 0.3)) ? Math.Min(val, val2) : Math.Max(val, val2));
		double num7 = ((!flag) ? Math.Max(val, val2) : Math.Min(val, val2));
		double num8 = ((num7 >= num6) ? 1.0 : (-1.0));
		oh4S47MJoNMQLAL2OZw3_0.HasPlate = true;
		oh4S47MJoNMQLAL2OZw3_0.PlateWidth = topFlangeWidthStart;
		oh4S47MJoNMQLAL2OZw3_0.PlateLength = Math.Abs(num7 - num6);
		oh4S47MJoNMQLAL2OZw3_0.PlateThickness = depthStart;
		oh4S47MJoNMQLAL2OZw3_0.PlateMark = htPart.Mark;
		oh4S47MJoNMQLAL2OZw3_0.StartLabel = ((!flag) ? "đầu ngoài" : "đầu trên");
		oh4S47MJoNMQLAL2OZw3_0.EndLabel = ((!flag) ? "đầu trong" : "đầu dưới");
		HtISection? section = htPart_0.Section;
		object obj;
		if (section != null)
		{
			obj = section.Name;
			if (obj != null)
			{
				goto IL_0310;
			}
		}
		else
		{
			obj = null;
		}
		obj = htPart_0.Mark;
		goto IL_0310;
		IL_0310:
		double num9 = 20.0;
		Match match = Regex.Match((string)obj, "M(\\d+)");
		if (match.Success)
		{
			num9 = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
		}
		oh4S47MJoNMQLAL2OZw3_0.BoltDia = num9;
		double num10 = num9 + ((htPart_0.BoltHoleToleranceMm <= 0.05) ? 2.0 : htPart_0.BoltHoleToleranceMm);
		oh4S47MJoNMQLAL2OZw3_0.BoltCaption = string.Format(CultureInfo.InvariantCulture, "{0} BL M{1:0} · lỗ Ø{2:0.#} · {3}", htPart_0.BoltPoints2D.Count, num9, num10, htConnectionComponent_0.BoltGrade);
		foreach (HtPoint2 item2 in htPart_0.BoltPoints2D)
		{
			double num11 = item2.X - num5;
			double num12 = (item2.Y - num6) * num8;
			oh4S47MJoNMQLAL2OZw3_0.Bolts.Add(new Point(num11, num12));
		}
	}

	internal static bool OPpnSSQWAgtyRXXx6w05()
	{
		return LkJ9ftQWkujybe9yxw5L == null;
	}
}

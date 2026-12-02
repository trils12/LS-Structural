using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairSolidProjector
{
	private struct ifQSwYJlgHmlsLLqyGi9
	{
		public Point A;

		public Point B;

		public bool Hidden;

		public PartKind Kind;
	}

	private static object RcydmTQZC0dxvb7ewVnS;

	public static Point Project(ViewProjectionFrame frame, V3 p)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return new Point(V3.Dot(p, frame.Right), V3.Dot(p, frame.Up));
	}

	public static void F9Se1n34Y0K(StairViewDrawer stairViewDrawer_0, StairSolidModel stairSolidModel_0, StairViewProjection stairViewProjection_0)
	{
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		if (stairSolidModel_0 == null || stairViewProjection_0 == null)
		{
			return;
		}
		List<PartSolid> list = new List<PartSolid>();
		List<List<V3>> list2 = new List<List<V3>>();
		Dictionary<StairPart, List<PartSolid>> dictionary = new Dictionary<StairPart, List<PartSolid>>();
		foreach (StairPart part in stairSolidModel_0.Parts)
		{
			if ((stairViewProjection_0.Filter != null && !stairViewProjection_0.Filter(part)) || !stairViewDrawer_0.Ma1e5s9gFxf(part))
			{
				continue;
			}
			foreach (PartSolid solid in part.Solids)
			{
				if (solid.Faces.Count == 0)
				{
					continue;
				}
				PartSolid partSolid = solid;
				partSolid.PartId = part.Id;
				partSolid.Kind = part.Kind;
				partSolid.Tag = part.Mark;
				foreach (ClipPlane limit in stairViewProjection_0.Limits)
				{
					partSolid = wA7e1Uk1C6A(partSolid, limit);
					if (partSolid == null)
					{
						break;
					}
				}
				if (partSolid == null)
				{
					continue;
				}
				if (stairViewProjection_0.Cut.HasValue)
				{
					List<List<V3>> list3 = new List<List<V3>>();
					PartSolid partSolid2 = SolidPlaneCutter.zEyTD8wlV04(partSolid, stairViewProjection_0.Cut.Value.Normal, stairViewProjection_0.Cut.Value.Value, list3);
					if (partSolid2 == null || partSolid2.Faces.Count == 0)
					{
						continue;
					}
					partSolid2.PartId = part.Id;
					partSolid2.Kind = part.Kind;
					partSolid2.Tag = part.Mark;
					partSolid = partSolid2;
					if (part.Kind != PartKind.Bolt)
					{
						list2.AddRange(list3);
					}
				}
				list.Add(partSolid);
				if (!dictionary.TryGetValue(part, out var value))
				{
					value = (dictionary[part] = new List<PartSolid>());
				}
				value.Add(partSolid);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		pyNe1sJEYkv(stairViewDrawer_0.View, stairViewProjection_0.Frame, dictionary);
		List<DrawingSegment> segments = SolidEdgeProjector.NIOTDqZc1Xj(list, stairViewProjection_0.Frame, stairViewProjection_0.HiddenFor);
		bool flag = !stairViewDrawer_0.m1we5n3dhX8("P:Hidden");
		foreach (ifQSwYJlgHmlsLLqyGi9 item in Merge(segments))
		{
			if (!item.Hidden || flag)
			{
				string layer;
				if (item.Hidden)
				{
					layer = "HT_net khuat";
				}
				else
				{
					layer = ((item.Kind == PartKind.Bolt) ? "HT_net manh" : "HT_net thay");
				}
				Point val = item.A;
				double x = val.X;
				val = item.A;
				double y = val.Y;
				val = item.B;
				double x2 = val.X;
				val = item.B;
				stairViewDrawer_0.Line(x, y, x2, val.Y, layer, item.Hidden ? "DASHED" : "SOLID");
			}
		}
		foreach (List<V3> item2 in list2)
		{
			if (item2 != null && item2.Count >= 3)
			{
				stairViewDrawer_0.E3Se5LpAWRK(item2.Select((V3 p) =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					return Project(stairViewProjection_0.Frame, p);
				}), bool_0: true, "HT_net thay", "#8C93A8");
			}
		}
	}

	private static void pyNe1sJEYkv(StairDrawingView gofOiBe8fRvqOlKSW217_0, ViewProjectionFrame viewProjectionFrame_0, Dictionary<StairPart, List<PartSolid>> dictionary_0)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		if (gofOiBe8fRvqOlKSW217_0 == null)
		{
			return;
		}
		foreach (KeyValuePair<StairPart, List<PartSolid>> item in dictionary_0)
		{
			List<Point> list = new List<Point>();
			foreach (PartSolid item2 in item.Value)
			{
				foreach (SolidFace face in item2.Faces)
				{
					foreach (V3 vertex in face.Vertices)
					{
						list.Add(Project(viewProjectionFrame_0, vertex));
					}
				}
			}
			if (list.Count < 3)
			{
				continue;
			}
			List<Point> list2 = K94e1He7UZO(list);
			if (list2.Count >= 2)
			{
				StairPartHitRegion stairPartHitRegion = new StairPartHitRegion
				{
					PartId = item.Key.Id,
					Mark = (item.Key.Mark ?? string.Empty),
					Part = item.Key
				};
				stairPartHitRegion.Hull.AddRange(list2);
				double num = list2.Min((Point p) => p.X);
				double num2 = list2.Max((Point p) => p.X);
				double num3 = list2.Min((Point p) => p.Y);
				double num4 = list2.Max((Point p) => p.Y);
				stairPartHitRegion.Bounds = new Rect(num, num3, Math.Max(0.1, num2 - num), Math.Max(0.1, num4 - num3));
				double num5 = 0.0;
				for (int num6 = 0; num6 < list2.Count; num6++)
				{
					Point val = list2[num6];
					Point val2 = list2[(num6 + 1) % list2.Count];
					num5 += val.X * val2.Y - val2.X * val.Y;
				}
				stairPartHitRegion.Area = Math.Max(1.0, Math.Abs(num5) / 2.0);
				gofOiBe8fRvqOlKSW217_0.PartHits.Add(stairPartHitRegion);
			}
		}
	}

	private static List<Point> K94e1He7UZO(List<Point> list_0)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = (from q in list_0.Distinct()
			orderby q.X, q.Y
			select q).ToList();
		if (list.Count >= 3)
		{
			List<Point> list2 = new List<Point>();
			foreach (Point item in list)
			{
				while (list2.Count >= 2 && l0ve1iE1tUE(list2[list2.Count - 2], list2[list2.Count - 1], item) <= 1E-09)
				{
					list2.RemoveAt(list2.Count - 1);
				}
				list2.Add(item);
			}
			int num = list2.Count + 1;
			for (int num2 = list.Count - 2; num2 >= 0; num2--)
			{
				Point val = list[num2];
				while (list2.Count >= num && l0ve1iE1tUE(list2[list2.Count - 2], list2[list2.Count - 1], val) <= 1E-09)
				{
					list2.RemoveAt(list2.Count - 1);
				}
				list2.Add(val);
			}
			list2.RemoveAt(list2.Count - 1);
			return list2;
		}
		return list;
	}

	private static PartSolid wA7e1Uk1C6A(PartSolid partSolid_0, ClipPlane clipPlane_0)
	{
		PartSolid partSolid = SolidPlaneCutter.zEyTD8wlV04(partSolid_0, clipPlane_0.Normal, clipPlane_0.Value, new List<List<V3>>());
		if (partSolid == null || partSolid.Faces.Count == 0)
		{
			return null;
		}
		partSolid.PartId = partSolid_0.PartId;
		partSolid.Kind = partSolid_0.Kind;
		partSolid.Tag = partSolid_0.Tag;
		return partSolid;
	}

	private static IEnumerable<ifQSwYJlgHmlsLLqyGi9> Merge(List<DrawingSegment> segments)
	{
		Dictionary<string, List<(double, double, double, double, double, double, double, bool, PartKind)>> dictionary = new Dictionary<string, List<(double, double, double, double, double, double, double, bool, PartKind)>>();
		foreach (DrawingSegment segment in segments)
		{
			double num = segment.B.X - segment.A.X;
			double num2 = segment.B.Y - segment.A.Y;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (!(num3 < 0.2))
			{
				double num4 = num / num3;
				double num5 = num2 / num3;
				if (!(num4 >= -1E-09) || (Math.Abs(num4) <= 1E-09 && num5 < 0.0))
				{
					num4 = 0.0 - num4;
					num5 = 0.0 - num5;
				}
				double num6 = 0.0 - num5;
				double num7 = num4;
				double num8 = segment.A.X * num6 + segment.A.Y * num7;
				double num9 = Math.Atan2(num5, num4);
				PartKind partKind = ((segment.Kind == PartKind.Bolt) ? PartKind.Bolt : PartKind.Member);
				string[] array = new string[7]
				{
					(!segment.Hidden) ? "V" : "H",
					"|",
					null,
					null,
					null,
					null,
					null
				};
				int num10 = (int)partKind;
				array[2] = num10.ToString();
				array[3] = "|";
				array[4] = Math.Round(num9 * 2000.0).ToString(CultureInfo.InvariantCulture);
				array[5] = "|";
				array[6] = Math.Round(num8 / 0.5).ToString(CultureInfo.InvariantCulture);
				string key = string.Concat(array);
				double val = segment.A.X * num4 + segment.A.Y * num5;
				double val2 = segment.B.X * num4 + segment.B.Y * num5;
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = (dictionary[key] = new List<(double, double, double, double, double, double, double, bool, PartKind)>());
				}
				value.Add((Math.Min(val, val2), Math.Max(val, val2), num4, num5, num6, num7, num8, segment.Hidden, partKind));
			}
		}
		foreach (List<(double, double, double, double, double, double, double, bool, PartKind)> value2 in dictionary.Values)
		{
			value2.Sort(((double t0, double t1, double ux, double uy, double nx, double ny, double off, bool hidden, PartKind kind) p, (double t0, double t1, double ux, double uy, double nx, double ny, double off, bool hidden, PartKind kind) q) => p.t0.CompareTo(q.t0));
			(double t0, double t1, double ux, double uy, double nx, double ny, double off, bool hidden, PartKind kind) first = value2[0];
			double double_ = first.t0;
			double num11 = first.t1;
			double offAvg = value2.Average(((double t0, double t1, double ux, double uy, double nx, double ny, double off, bool hidden, PartKind kind) tuple2) => tuple2.off);
			foreach (var item in value2.Skip(1))
			{
				if (item.Item1 <= num11 + 0.5)
				{
					num11 = Math.Max(num11, item.Item2);
					continue;
				}
				yield return B9ie1LWQKpu(first, offAvg, double_, num11);
				(double_, num11, _, _, _, _, _, _, _) = item;
			}
			yield return B9ie1LWQKpu(first, offAvg, double_, num11);
		}
	}

	private static ifQSwYJlgHmlsLLqyGi9 B9ie1LWQKpu((double, double, double, double, double, double, double, bool, PartKind) valueTuple_0, double double_0, double double_1, double double_2)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		return new ifQSwYJlgHmlsLLqyGi9
		{
			A = new Point(valueTuple_0.Item3 * double_1 + valueTuple_0.Item5 * double_0, valueTuple_0.Item4 * double_1 + valueTuple_0.Item6 * double_0),
			B = new Point(valueTuple_0.Item3 * double_2 + valueTuple_0.Item5 * double_0, valueTuple_0.Item4 * double_2 + valueTuple_0.Item6 * double_0),
			Hidden = valueTuple_0.Item8,
			Kind = valueTuple_0.Item9
		};
	}

	public static V3 Anchor(StairPart part)
	{
		if (part.Kind != PartKind.Member || !((part.AxisEnd - part.AxisStart).Length > 1.0))
		{
			part.DOre4CeuLsG(out var v3_, out var v3_2);
			return new V3((v3_.X + v3_2.X) / 2.0, (v3_.Y + v3_2.Y) / 2.0, v3_2.Z);
		}
		return (part.AxisStart + part.AxisEnd) * 0.5;
	}

	public static string PWle1Cke2YS(StairPart stairPart_0)
	{
		switch (stairPart_0.Role)
		{
		case StairPartRole.Bolt:
		case StairPartRole.AnchorBolt:
			return stairPart_0.Spec;
		case StairPartRole.Column:
		case StairPartRole.EdgeBeam:
		case StairPartRole.OuterBeam:
		case StairPartRole.InnerBeam:
		case StairPartRole.MidBeam:
		case StairPartRole.Stringer:
		case StairPartRole.TreadCleat:
		case StairPartRole.RailingPost:
		case StairPartRole.Handrail:
			return stairPart_0.Mark + " - " + stairPart_0.Spec;
		default:
			return stairPart_0.Mark + " - " + stairPart_0.Spec;
		}
	}

	[CompilerGenerated]
	internal static double l0ve1iE1tUE(Point point_0, Point point_1, Point point_2)
	{
		return (point_1.X - point_0.X) * (point_2.Y - point_0.Y) - (point_1.Y - point_0.Y) * (point_2.X - point_0.X);
	}

	internal static bool Vlr2LfQZiGRUF6e2gVPG()
	{
		return RcydmTQZC0dxvb7ewVnS == null;
	}
}

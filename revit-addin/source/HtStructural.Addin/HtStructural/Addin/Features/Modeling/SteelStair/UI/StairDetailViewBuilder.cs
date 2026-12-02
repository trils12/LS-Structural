using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairDetailViewBuilder
{
	internal static object pYPMfsQZxArdZYuubgpf;

	public static string OlOe1JoQkKc(string string_0)
	{
		return "DET|" + string_0;
	}

	public static List<StairDrawingView> J3le1Dw0MOI(StairDrawingContext stairDrawingContext_0, int int_0)
	{
		List<StairDrawingView> list = new List<StairDrawingView>();
		StairSolidModel model = stairDrawingContext_0.Model;
		int num = 0;
		foreach (IGrouping<string, StairJoint> item in from j in model.Joints
			group j by j.Mark into g
			orderby XDQe1brr0aU(g.Key)
			select g)
		{
			StairJoint cmMPHKe4v3tkFx08sB2t_ = item.First();
			list.Add(nhXe1vMXH7u(stairDrawingContext_0, cmMPHKe4v3tkFx08sB2t_, item.Count(), int_0, 500 + num++));
		}
		return list;
	}

	private static int XDQe1brr0aU(object object_1)
	{
		if (!int.TryParse(new string(((IEnumerable<char>)(object_1 ?? string.Empty)).Where(char.IsDigit).ToArray()), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 999;
		}
		return result;
	}

	public static StairDrawingView nhXe1vMXH7u(StairDrawingContext stairDrawingContext_0, StairJoint stairJoint_0, int int_0, int int_1, int int_2)
	{
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_0939: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		string text = OlOe1JoQkKc(stairJoint_0.Mark);
		StairDrawingView stairDrawingView = new StairDrawingView
		{
			Key = text,
			Kind = StairViewKind.Detail,
			Scale = int_1,
			Order = int_2,
			Title = "CHI TIẾT " + stairJoint_0.Mark,
			Subtitle = stairJoint_0.Description + " - " + int_0.ToString(CultureInfo.InvariantCulture) + " VỊ TRÍ"
		};
		StairViewDrawer stairViewDrawer = new StairViewDrawer(stairDrawingView, stairDrawingContext_0.Edit(text));
		StairSolidModel model = stairDrawingContext_0.Model;
		V3 v = ((stairJoint_0.ViewLook.Length <= 1E-09) ? V3.UnitY : stairJoint_0.ViewLook.Normalize());
		V3 b = ((Math.Abs(v.Z) <= 0.9) ? V3.UnitZ : V3.UnitX);
		V3 v2 = V3.Cross(v, b).Normalize();
		b = V3.Cross(v2, v).Normalize();
		ViewProjectionFrame dtZql0TDrji3ljh9Mvi6 = new ViewProjectionFrame(v2, b, v);
		double QjZJMxq5NOB = Math.Max(150.0, stairJoint_0.DetailRadiusMm);
		V3 c = stairJoint_0.Location;
		V3 euyJMlGDA7S = new V3(c.X - QjZJMxq5NOB, c.Y - QjZJMxq5NOB, c.Z - QjZJMxq5NOB);
		V3 XyaJMMkDPZN = new V3(c.X + QjZJMxq5NOB, c.Y + QjZJMxq5NOB, c.Z + QjZJMxq5NOB);
		StairViewProjection vasuWeukqephL4tgRqf = new StairViewProjection
		{
			Frame = dtZql0TDrji3ljh9Mvi6,
			HiddenFor = (PartKind kind) => kind == PartKind.Member || kind == PartKind.Plate,
			Filter = (StairPart part) => StairViewAnnotationHelper.e97e19H0VII(part, euyJMlGDA7S, XyaJMMkDPZN) && Epce1GGKgya(model, stairJoint_0, part) && FRfe1BP0Hhf(model, stairJoint_0, part)
		};
		vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(c - v2 * QjZJMxq5NOB, v2));
		vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(c + v2 * QjZJMxq5NOB, -v2));
		vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(c - b * QjZJMxq5NOB, b));
		vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(c + b * QjZJMxq5NOB, -b));
		double num = ((stairJoint_0.CutDepthMm <= 0.0) ? QjZJMxq5NOB : Math.Min(QjZJMxq5NOB, stairJoint_0.CutDepthMm));
		vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(c - v * num, v));
		vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(c + v * QjZJMxq5NOB, -v));
		StairSolidProjector.F9Se1n34Y0K(stairViewDrawer, model, vasuWeukqephL4tgRqf);
		Point val = StairSolidProjector.Project(dtZql0TDrji3ljh9Mvi6, c);
		double num2 = val.X - QjZJMxq5NOB;
		double num3 = val.X + QjZJMxq5NOB;
		double num4 = val.Y - QjZJMxq5NOB;
		double num5 = val.Y + QjZJMxq5NOB;
		foreach (double[] wallRect in model.WallRects)
		{
			double num6 = Math.Max(wallRect[0], euyJMlGDA7S.X);
			double num7 = Math.Min(wallRect[2], XyaJMMkDPZN.X);
			double num8 = Math.Max(wallRect[1], euyJMlGDA7S.Y);
			double num9 = Math.Min(wallRect[3], XyaJMMkDPZN.Y);
			if (num7 - num6 < 1.0 || !(num9 - num8 >= 1.0))
			{
				continue;
			}
			Rect empty = Rect.Empty;
			double[] array = new double[2] { num6, num7 };
			foreach (double x in array)
			{
				double[] array2 = new double[2] { num8, num9 };
				foreach (double y in array2)
				{
					double[] array3 = new double[2] { euyJMlGDA7S.Z, XyaJMMkDPZN.Z };
					foreach (double z in array3)
					{
						empty.Union(StairSolidProjector.Project(dtZql0TDrji3ljh9Mvi6, new V3(x, y, z)));
					}
				}
			}
			if (empty.Width > 1.0 && empty.Height > 1.0)
			{
				StairViewAnnotationHelper.ioMe1cAepj6(stairViewDrawer, empty.Left, empty.Top, empty.Right, empty.Bottom, "TƯỜNG BTCT");
			}
		}
		List<(double[], string)> list = new List<(double[], string)>();
		foreach (double[] slabBox in model.SlabBoxes)
		{
			list.Add((slabBox, "SÀN / DẦM BIÊN BTCT"));
		}
		if ((stairJoint_0.Type == StairJointType.ColumnBase || stairJoint_0.Type == StairJointType.StringerBase) && Math.Abs(c.Z) < 50.0)
		{
			list.Add((new double[6] { euyJMlGDA7S.X, euyJMlGDA7S.Y, XyaJMMkDPZN.X, XyaJMMkDPZN.Y, -300.0, 0.0 }, "MÓNG / SÀN BTCT"));
		}
		foreach (var item2 in list)
		{
			double[] item = item2.Item1;
			double num13 = Math.Max(item[0], euyJMlGDA7S.X);
			double num14 = Math.Min(item[2], XyaJMMkDPZN.X);
			double num15 = Math.Max(item[1], euyJMlGDA7S.Y);
			double num16 = Math.Min(item[3], XyaJMMkDPZN.Y);
			double num17 = Math.Max(item[4], euyJMlGDA7S.Z);
			double num18 = Math.Min(item[5], XyaJMMkDPZN.Z);
			if (num14 - num13 < 1.0 || num16 - num15 < 1.0 || !(num18 - num17 >= 1.0))
			{
				continue;
			}
			Rect empty2 = Rect.Empty;
			double[] array = new double[2] { num13, num14 };
			foreach (double x2 in array)
			{
				double[] array2 = new double[2] { num15, num16 };
				foreach (double y2 in array2)
				{
					double[] array3 = new double[2] { num17, num18 };
					foreach (double z2 in array3)
					{
						empty2.Union(StairSolidProjector.Project(dtZql0TDrji3ljh9Mvi6, new V3(x2, y2, z2)));
					}
				}
			}
			if (empty2.Width > 1.0 && empty2.Height > 1.0)
			{
				StairViewAnnotationHelper.ioMe1cAepj6(stairViewDrawer, empty2.Left, empty2.Top, empty2.Right, empty2.Bottom, item2.Item2);
			}
		}
		Hqge1Ql4mag(stairViewDrawer, model, stairJoint_0, dtZql0TDrji3ljh9Mvi6, c, QjZJMxq5NOB);
		List<StairPart> source = (from p in stairJoint_0.PartIds.Select(model.Find)
			where p != null
			select p).ToList();
		List<StairPart> list2 = source.Where((StairPart p) => p.Kind == PartKind.Bolt).ToList();
		StairViewAnnotationHelper.TVwe1xah5rv(stairViewDrawer, dtZql0TDrji3ljh9Mvi6, source.Where((StairPart p) => p.Kind != PartKind.Bolt), (StairPart part) => WEae1wQwOao(part, c, QjZJMxq5NOB));
		if (list2.Count > 0)
		{
			StairPart stairPart2 = list2[0];
			stairPart2.DOre4CeuLsG(out var v3_, out var v3_2);
			Point val2 = StairSolidProjector.Project(dtZql0TDrji3ljh9Mvi6, (v3_ + v3_2) * 0.5);
			StairViewDrawer stairViewDrawer2 = stairViewDrawer;
			double x3 = val2.X;
			double y3 = val2.Y;
			string text2 = list2.Count.ToString(CultureInfo.InvariantCulture);
			string spec = stairPart2.Spec;
			string? text3;
			if (stairPart2.Role == StairPartRole.AnchorBolt)
			{
				text3 = " (NEO)";
			}
			else if (stairPart2.Role == StairPartRole.ChemAnchor)
			{
				text3 = " (HÓA CHẤT)";
			}
			else
			{
				text3 = ((!stairPart2.Spec.Contains("(")) ? " (8.8)" : string.Empty);
			}
			stairViewDrawer2.MUse59RYEHx("TAG|BOLT", x3, y3, text2 + "-" + spec + text3);
		}
		stairViewDrawer.bPXe5xkyYDW(num5 + stairViewDrawer.P(6.0), stairViewDrawer.P(6.0));
		List<double> list3 = new List<double>();
		List<double> list4 = new List<double>();
		foreach (StairPart item3 in list2)
		{
			item3.DOre4CeuLsG(out var v3_3, out var v3_4);
			Point val3 = StairSolidProjector.Project(dtZql0TDrji3ljh9Mvi6, (v3_3 + v3_4) * 0.5);
			list3.Add(Math.Round(val3.X, 1));
			list4.Add(Math.Round(val3.Y, 1));
		}
		foreach (StairPart item4 in source.Where((StairPart p) => p.Kind == PartKind.Plate && p.Role != StairPartRole.Tread && p.Role != StairPartRole.LandingPlate && p.Role != StairPartRole.TreadCleat))
		{
			Rect val4 = StairViewAnnotationHelper.iUMe1T141hN(dtZql0TDrji3ljh9Mvi6, new StairPart[1] { item4 });
			val4.Intersect(new Rect(num2, num4, 2.0 * QjZJMxq5NOB, 2.0 * QjZJMxq5NOB));
			if (!val4.IsEmpty)
			{
				list3.Add(Math.Round(val4.Left, 1));
				list3.Add(Math.Round(val4.Right, 1));
				list4.Add(Math.Round(val4.Top, 1));
				list4.Add(Math.Round(val4.Bottom, 1));
			}
		}
		List<double> list5 = URRe1h4q6Re(list3, 2.0);
		List<double> list6 = URRe1h4q6Re(list4, 2.0);
		if (list5.Count >= 2)
		{
			stairViewDrawer.J6Ce5lUYal0("DIM|X", list5, num4, num4 - stairViewDrawer.P(6.0));
		}
		if (list6.Count >= 2)
		{
			stairViewDrawer.iiAe5M2E9Se("DIM|Y", list6, num3, num3 + stairViewDrawer.P(6.0));
		}
		string text4 = ((!string.IsNullOrEmpty(stairJoint_0.Note)) ? stairJoint_0.Note : myhe1rcTi1X(stairJoint_0.Type, stairDrawingContext_0.Design.Construction));
		if (!string.IsNullOrEmpty(text4))
		{
			Point val5 = StairSolidProjector.Project(dtZql0TDrji3ljh9Mvi6, c);
			stairViewDrawer.Tag("TAG|WELD", val5.X, val5.Y, text4, -14.0, -14.0);
		}
		stairViewDrawer.Title(val.X, num4 - stairViewDrawer.P(18.0), stairDrawingView.Title, stairDrawingView.Subtitle);
		stairViewDrawer.F1Ne5cmS9vn(stairDrawingContext_0.Model);
		return stairDrawingView;
	}

	private static bool FRfe1BP0Hhf(StairSolidModel stairSolidModel_0, StairJoint stairJoint_0, StairPart stairPart_0)
	{
		if (stairJoint_0.Type == StairJointType.BraceEnd || stairJoint_0.Type == StairJointType.BraceCross || stairJoint_0.PartIds.Contains(stairPart_0.Id))
		{
			return true;
		}
		if (stairPart_0.Role != StairPartRole.Brace && stairPart_0.Role != StairPartRole.BraceGusset)
		{
			if (string.IsNullOrEmpty(stairPart_0.JointId))
			{
				return true;
			}
			StairJoint stairJoint = stairSolidModel_0.Joints.FirstOrDefault((StairJoint j) => j.Id == stairPart_0.JointId);
			if (stairJoint != null)
			{
				if (stairJoint.Type == StairJointType.BraceEnd)
				{
					return false;
				}
				return stairJoint.Type != StairJointType.BraceCross;
			}
			return true;
		}
		return false;
	}

	private static bool Epce1GGKgya(StairSolidModel stairSolidModel_0, StairJoint stairJoint_0, StairPart stairPart_0)
	{
		if (stairJoint_0.FlightIndex < 0 || stairJoint_0.PartIds.Contains(stairPart_0.Id))
		{
			return true;
		}
		int num = stairPart_0.FlightIndex;
		if (num < 0 && !string.IsNullOrEmpty(stairPart_0.JointId))
		{
			num = stairSolidModel_0.Joints.FirstOrDefault((StairJoint j) => j.Id == stairPart_0.JointId)?.FlightIndex ?? (-1);
		}
		if (num < 0)
		{
			return true;
		}
		return num == stairJoint_0.FlightIndex;
	}

	private static List<double> URRe1h4q6Re(List<double> list_0, double double_0)
	{
		List<double> list = list_0.OrderBy((double v) => v).ToList();
		List<double> list2 = new List<double>();
		foreach (double item in list)
		{
			if (list2.Count == 0 || item - list2[list2.Count - 1] > double_0)
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	private static V3 WEae1wQwOao(StairPart stairPart_0, V3 v3_0, double double_0)
	{
		if (stairPart_0.Kind != PartKind.Member || (stairPart_0.AxisEnd - stairPart_0.AxisStart).Length <= 1.0)
		{
			stairPart_0.DOre4CeuLsG(out var v3_1, out var v3_2);
			V3 v = (v3_1 + v3_2) * 0.5;
			V3 v2 = v - v3_0;
			if (!(v2.Length <= double_0 * 0.8))
			{
				v = v3_0 + v2.Normalize() * double_0 * 0.8;
			}
			return v;
		}
		V3 v3 = stairPart_0.AxisEnd - stairPart_0.AxisStart;
		double num = Math.Max(0.0, Math.Min(1.0, V3.Dot(v3_0 - stairPart_0.AxisStart, v3) / V3.Dot(v3, v3)));
		V3 v4 = stairPart_0.AxisStart + v3 * num;
		V3 v5 = v4 - v3_0;
		if (v5.Length > double_0 * 0.7)
		{
			v4 = v3_0 + v5.Normalize() * double_0 * 0.7;
		}
		return v4;
	}

	private static void Hqge1Ql4mag(StairViewDrawer stairViewDrawer_0, object object_1, StairJoint stairJoint_0, ViewProjectionFrame viewProjectionFrame_0, V3 v3_0, double double_0)
	{
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		foreach (StairPart item in from p in stairJoint_0.PartIds.Select(((StairSolidModel)object_1).Find)
			where p != null && p.Kind == PartKind.Member
			select p)
		{
			V3 v = item.AxisEnd - item.AxisStart;
			if (!(v.Length >= 1.0))
			{
				continue;
			}
			V3 v2 = v.Normalize();
			V3[] array = new V3[2] { item.AxisStart, item.AxisEnd };
			for (int num = 0; num < array.Length; num++)
			{
				V3 v3 = array[num];
				if (!(Math.Abs(v3.X - v3_0.X) > double_0) && Math.Abs(v3.Y - v3_0.Y) <= double_0 && Math.Abs(v3.Z - v3_0.Z) <= double_0)
				{
					continue;
				}
				double double_1 = Math.Sign(V3.Dot(v3 - v3_0, v2));
				V3 v4 = NEbe16aiAms(v3_0, item.AxisStart, item.AxisEnd, double_0, double_1);
				if (Math.Abs(v4.X - v3_0.X) <= double_0 * 1.05 && !(Math.Abs(v4.Y - v3_0.Y) > double_0 * 1.05) && !(Math.Abs(v4.Z - v3_0.Z) > double_0 * 1.05))
				{
					Point val = StairSolidProjector.Project(viewProjectionFrame_0, v4);
					Point val2 = StairSolidProjector.Project(viewProjectionFrame_0, v4 + v2);
					double num2 = val2.X - val.X;
					double num3 = val2.Y - val.Y;
					double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
					if (!(num4 < 1E-06))
					{
						double num5 = (0.0 - num3) / num4;
						double num6 = num2 / num4;
						double num7 = stairViewDrawer_0.P(6.0);
						stairViewDrawer_0.BreakLine(val.X - num5 * num7, val.Y - num6 * num7, val.X + num5 * num7, val.Y + num6 * num7);
					}
				}
			}
		}
	}

	private static V3 NEbe16aiAms(V3 v3_0, V3 v3_1, V3 v3_2, double double_0, double double_1)
	{
		V3 v = v3_2 - v3_1;
		double num = double.MaxValue;
		V3 result = ((double_1 <= 0.0) ? v3_1 : v3_2);
		int[] array = new int[3] { 0, 1, 2 };
		foreach (int num2 in array)
		{
			double num3;
			if (num2 != 0)
			{
				num3 = ((num2 == 1) ? v.Y : v.Z);
			}
			else
			{
				num3 = v.X;
			}
			if (Math.Abs(num3) < 1E-09)
			{
				continue;
			}
			double[] array2 = new double[2]
			{
				0.0 - double_0,
				double_0
			};
			foreach (double num4 in array2)
			{
				double num5;
				if (num2 != 0)
				{
					num5 = ((num2 != 1) ? v3_0.Z : v3_0.Y);
				}
				else
				{
					num5 = v3_0.X;
				}
				double num6;
				if (num2 != 0)
				{
					num6 = ((num2 != 1) ? v3_1.Z : v3_1.Y);
				}
				else
				{
					num6 = v3_1.X;
				}
				double num7 = (num5 + num4 - num6) / num3;
				if (num7 < 0.0 || num7 > 1.0)
				{
					continue;
				}
				V3 v2 = v3_1 + v * num7;
				if (!(Math.Abs(v2.X - v3_0.X) > double_0 + 1.0) && !(Math.Abs(v2.Y - v3_0.Y) > double_0 + 1.0) && !(Math.Abs(v2.Z - v3_0.Z) > double_0 + 1.0))
				{
					double num8 = V3.Dot(v2 - v3_0, v.Normalize()) * double_1;
					if (num8 > 0.0 && num8 < num)
					{
						num = num8;
						result = v2;
					}
				}
			}
		}
		return result;
	}

	private static string myhe1rcTi1X(StairJointType stairJointType_0, object object_1)
	{
		switch (stairJointType_0)
		{
		case StairJointType.PostBase:
			return "HÀN BAO QUANH h=4";
		default:
			return string.Empty;
		case StairJointType.ColumnBase:
			return "HÀN GÓC h=8 BAO QUANH CHÂN CỘT";
		case StairJointType.BeamToColumnFlange:
		case StairJointType.BeamToColumnWeb:
		case StairJointType.BeamToBeam:
			return "BẢN MÃ HÀN ĐẦU DẦM h=6";
		case StairJointType.StringerToBeam:
			return "BẢN MÃ HÀN VÀO DẦM h=6";
		case StairJointType.StringerBase:
			return "HÀN GÓC h=6 CHÂN XƯƠNG";
		case StairJointType.TreadCleat:
			return "HÀN GÓC h=4 THÉP GÓC VÀO BỤNG XƯƠNG";
		}
	}

	internal static bool gmYEV5QZme33eZHqxJAc()
	{
		return pYPMfsQZxArdZYuubgpf == null;
	}
}

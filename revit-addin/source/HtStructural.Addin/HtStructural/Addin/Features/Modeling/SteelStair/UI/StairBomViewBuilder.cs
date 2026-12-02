using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelStair.Drawing;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairBomViewBuilder
{
	private static readonly double[] GBVe1gWCBhv;

	private static readonly string[] JfOe1aq6H7c;

	private static object t50cR0QZ3RZKKFGgxh6T;

	public static List<StairBomRow> Rows(StairSolidModel model)
	{
		List<StairBomRow> list = new List<StairBomRow>();
		foreach (IGrouping<string, StairPart> item in from p in model.Parts
			where !string.IsNullOrEmpty(p.Mark) && p.Role != StairPartRole.TreadFill
			group p by p.Mark)
		{
			StairPart stairPart2 = item.First();
			list.Add(new StairBomRow
			{
				Mark = stairPart2.Mark,
				Name = stairPart2.Name,
				Spec = stairPart2.Spec,
				LengthMm = stairPart2.LengthMm,
				Quantity = item.Count(),
				UnitMassKg = item.Average((StairPart p) => p.MassKg),
				Role = stairPart2.Role
			});
		}
		list = (from r in list
			orderby MYfe1qVyemH(r.Role), Prefix(r.Mark), Number(r.Mark)
			select r).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			list[num].Index = num + 1;
		}
		return list;
	}

	public static List<StairDrawingView> XQre17VP3TA(StairDrawingContext stairDrawingContext_0, double double_1)
	{
		List<StairDrawingView> list = new List<StairDrawingView>();
		List<StairBomRow> list2 = Rows(stairDrawingContext_0.Model);
		if (list2.Count != 0)
		{
			int num = Math.Max(5, (int)Math.Floor((double_1 - 8.0 - 6.0 - 20.0) / 6.0));
			int num2 = (int)Math.Ceiling((double)list2.Count / (double)num);
			double value = list2.Sum((StairBomRow r) => r.TotalMassKg);
			for (int num3 = 0; num3 < num2; num3++)
			{
				List<StairBomRow> list_ = list2.Skip(num3 * num).Take(num).ToList();
				bool flag = num3 == num2 - 1;
				string text = "BOM|" + (num3 + 1).ToString(CultureInfo.InvariantCulture);
				StairDrawingView stairDrawingView = new StairDrawingView();
				stairDrawingView.Key = text;
				stairDrawingView.Kind = StairViewKind.Table;
				stairDrawingView.Scale = 1;
				stairDrawingView.Order = 900 + num3;
				stairDrawingView.Title = "BẢNG THỐNG KÊ VẬT TƯ";
				stairDrawingView.Subtitle = ((num2 <= 1) ? string.Empty : ("(" + (num3 + 1) + "/" + num2 + ")"));
				StairDrawingView stairDrawingView2 = stairDrawingView;
				Hy0e1OuQGeS(new StairViewDrawer(stairDrawingView2, stairDrawingContext_0.Edit(text)), list_, (!flag) ? ((double?)null) : new double?(value));
				list.Add(stairDrawingView2);
			}
			return list;
		}
		return list;
	}

	private static void Hy0e1OuQGeS(StairViewDrawer stairViewDrawer_0, List<StairBomRow> list_0, double? nullable_0)
	{
		double num = GBVe1gWCBhv.Sum();
		int num2 = list_0.Count + (nullable_0.HasValue ? 1 : 0);
		double num3 = 8.0 + (double)num2 * 6.0;
		double num4 = 0.0;
		double num5 = 0.0 - num3;
		double num6 = 0.0;
		double smallMm = StairViewDrawer.SmallMm;
		stairViewDrawer_0.Rect(num6, num5, num6 + num, num4, "HT_net khung");
		stairViewDrawer_0.Line(num6, -8.0, num6 + num, -8.0, "HT_net khung");
		for (int i = 1; i < num2; i++)
		{
			stairViewDrawer_0.Line(num6, num4 - 8.0 - (double)i * 6.0, num6 + num, num4 - 8.0 - (double)i * 6.0, "HT_net manh");
		}
		double num7 = num6;
		for (int j = 0; j < GBVe1gWCBhv.Length - 1; j++)
		{
			num7 += GBVe1gWCBhv[j];
			stairViewDrawer_0.Line(num7, num4, num7, num5, "HT_net manh");
		}
		num7 = num6;
		for (int k = 0; k < GBVe1gWCBhv.Length; k++)
		{
			stairViewDrawer_0.Text("BOM.H" + k, num7 + GBVe1gWCBhv[k] / 2.0, num4 - 4.0, JfOe1aq6H7c[k], smallMm, "CENTER", 0.0, "HT_Name");
			num7 += GBVe1gWCBhv[k];
		}
		for (int l = 0; l < list_0.Count; l++)
		{
			StairBomRow stairBomRow = list_0[l];
			double y = num4 - 8.0 - ((double)l + 0.5) * 6.0;
			string[] cells = new string[8]
			{
				stairBomRow.Index.ToString(CultureInfo.InvariantCulture),
				stairBomRow.Mark,
				stairBomRow.Name,
				stairBomRow.Spec,
				(stairBomRow.LengthMm <= 0.0) ? "-" : Math.Round(stairBomRow.LengthMm).ToString("0", CultureInfo.InvariantCulture),
				stairBomRow.Quantity.ToString(CultureInfo.InvariantCulture),
				stairBomRow.UnitMassKg.ToString("0.00", CultureInfo.InvariantCulture),
				stairBomRow.TotalMassKg.ToString("0.0", CultureInfo.InvariantCulture)
			};
			Cells(stairViewDrawer_0, "BOM.R" + stairBomRow.Mark, num6, y, cells, smallMm);
		}
		if (nullable_0.HasValue)
		{
			double y2 = num4 - 8.0 - ((double)list_0.Count + 0.5) * 6.0;
			double num8 = num6 + GBVe1gWCBhv.Take(GBVe1gWCBhv.Length - 1).Sum();
			stairViewDrawer_0.Text("BOM.TOTAL.L", num8 - 2.0, y2, "TỔNG KHỐI LƯỢNG THÉP", smallMm, "RIGHT", 0.0, "HT_Name");
			stairViewDrawer_0.Text("BOM.TOTAL", num8 + GBVe1gWCBhv[GBVe1gWCBhv.Length - 1] / 2.0, y2, nullable_0.Value.ToString("0.0", CultureInfo.InvariantCulture), smallMm, "CENTER", 0.0, "HT_Name");
		}
		string text = stairViewDrawer_0.View.Title + ((!string.IsNullOrEmpty(stairViewDrawer_0.View.Subtitle)) ? (" " + stairViewDrawer_0.View.Subtitle) : string.Empty);
		stairViewDrawer_0.Text("TITLE", num6 + num / 2.0, num4 + StairViewDrawer.TitleMm + 2.0, text, StairViewDrawer.TitleMm, "CENTER", 0.0, "HT_Name", underline: true, StairAnnotationKind.Title);
	}

	private static void Cells(StairViewDrawer w, string keyPrefix, double x0, double y, object cells, double th)
	{
		double num = x0;
		for (int i = 0; i < ((Array)cells).Length; i++)
		{
			bool flag;
			double x1 = ((flag = i == 2 || i == 3) ? (num + 1.5) : (num + GBVe1gWCBhv[i] / 2.0));
			w.Text(keyPrefix + "." + i, x1, y, (string)((object[])cells)[i], th, (!flag) ? "CENTER" : "LEFT");
			num += GBVe1gWCBhv[i];
		}
	}

	private static int MYfe1qVyemH(StairPartRole stairPartRole_0)
	{
		switch (stairPartRole_0)
		{
		case StairPartRole.RailingPost:
		case StairPartRole.Handrail:
		case StairPartRole.RailingInfill:
		case StairPartRole.ToePlate:
			return 4;
		case StairPartRole.Column:
			return 0;
		case StairPartRole.EdgeBeam:
		case StairPartRole.OuterBeam:
		case StairPartRole.InnerBeam:
		case StairPartRole.MidBeam:
		case StairPartRole.Brace:
			return 1;
		case StairPartRole.Stringer:
			return 2;
		case StairPartRole.Tread:
		case StairPartRole.TreadCleat:
		case StairPartRole.LandingPlate:
			return 3;
		case StairPartRole.Bolt:
		case StairPartRole.AnchorBolt:
		case StairPartRole.ChemAnchor:
			return 6;
		default:
			return 5;
		}
	}

	private static string Prefix(object mark)
	{
		return new string(((IEnumerable<char>)(mark ?? string.Empty)).TakeWhile((char ch) => !char.IsDigit(ch)).ToArray());
	}

	private static int Number(object mark)
	{
		if (!int.TryParse(new string(((IEnumerable<char>)(mark ?? string.Empty)).Where(char.IsDigit).ToArray()), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return result;
	}

	static StairBomViewBuilder()
	{
		GBVe1gWCBhv = new double[8] { 10.0, 16.0, 46.0, 36.0, 18.0, 12.0, 22.0, 24.0 };
		JfOe1aq6H7c = new string[8] { "STT", "SỐ HIỆU", "TÊN CHI TIẾT", "QUY CÁCH", "DÀI (mm)", "SL", "KL 1 CK (kg)", "KL TỔNG (kg)" };
	}

	internal static bool IDs8vaQZZvow1y4tbobe()
	{
		return t50cR0QZ3RZKKFGgxh6T == null;
	}
}

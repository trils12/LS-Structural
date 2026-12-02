using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelStair.Drawing;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairCodeCheckViewBuilder
{
	private static readonly double[] F0Je1omm4k6;

	private static readonly string[] wYJe1kZOJod;

	internal static object zxwKBBQZRoiSx0at9lkV;

	public static StairDrawingView fPJe14Jq3y7(StairDrawingContext stairDrawingContext_0)
	{
		List<StairCodeCheckItem> list = StairCodeChecker.NARepPsighD(stairDrawingContext_0.Design, stairDrawingContext_0.Geometry);
		if (list.Count == 0)
		{
			return null;
		}
		StairDrawingView stairDrawingView = new StairDrawingView
		{
			Key = "QC|1",
			Kind = StairViewKind.Table,
			Scale = 1,
			Order = 950,
			Title = "KIỂM TRA THEO QCVN 06:2022/BXD",
			Subtitle = "(THANG BỘ THOÁT NẠN NGOÀI NHÀ)"
		};
		StairViewDrawer stairViewDrawer = new StairViewDrawer(stairDrawingView, stairDrawingContext_0.Edit("QC|1"));
		double smallMm = StairViewDrawer.SmallMm;
		double num = F0Je1omm4k6.Sum();
		int num2 = list.Count + 1;
		double num3 = 8.0 + (double)num2 * 6.0;
		double num4 = 0.0;
		double minY = 0.0 - num3;
		double num5 = 0.0;
		stairViewDrawer.Rect(num5, minY, num5 + num, num4, "HT_net khung");
		stairViewDrawer.Line(num5, -8.0, num5 + num, -8.0, "HT_net khung");
		for (int i = 1; i < num2; i++)
		{
			stairViewDrawer.Line(num5, num4 - 8.0 - (double)i * 6.0, num5 + num, num4 - 8.0 - (double)i * 6.0, "HT_net manh");
		}
		double num6 = num5;
		for (int j = 0; j < F0Je1omm4k6.Length - 1; j++)
		{
			num6 += F0Je1omm4k6[j];
			stairViewDrawer.Line(num6, num4, num6, num4 - 8.0 - (double)list.Count * 6.0, "HT_net manh");
		}
		num6 = num5;
		for (int k = 0; k < F0Je1omm4k6.Length; k++)
		{
			stairViewDrawer.Text("QC.H" + k, num6 + F0Je1omm4k6[k] / 2.0, num4 - 4.0, wYJe1kZOJod[k], smallMm, "CENTER", 0.0, "HT_Name");
			num6 += F0Je1omm4k6[k];
		}
		for (int l = 0; l < list.Count; l++)
		{
			StairCodeCheckItem stairCodeCheckItem2 = list[l];
			double y = num4 - 8.0 - ((double)l + 0.5) * 6.0;
			string[] array = new string[6]
			{
				(l + 1).ToString(CultureInfo.InvariantCulture),
				stairCodeCheckItem2.Item,
				stairCodeCheckItem2.Value,
				stairCodeCheckItem2.Limit,
				stairCodeCheckItem2.Clause,
				stairCodeCheckItem2.Ok ? "ĐẠT" : "KHÔNG ĐẠT"
			};
			num6 = num5;
			for (int m = 0; m < array.Length; m++)
			{
				bool flag;
				double x = ((!(flag = m == 1 || m == 3)) ? (num6 + F0Je1omm4k6[m] / 2.0) : (num6 + 1.5));
				stairViewDrawer.Text("QC.R" + l + "." + m, x, y, array[m], smallMm, (!flag) ? "CENTER" : "LEFT", 0.0, (m != 5) ? "HT_text" : "HT_Name");
				num6 += F0Je1omm4k6[m];
			}
		}
		double y2 = num4 - 8.0 - ((double)list.Count + 0.5) * 6.0;
		stairViewDrawer.Text("QC.NOTE", num5 + 1.5, y2, "GHI CHÚ: THEO QCVN 06:2022/BXD BẢN GỐC - ĐỐI CHIẾU SỬA ĐỔI 1:2023 VÀ YÊU CẦU RIÊNG CỦA CÔNG TRÌNH.", smallMm, "LEFT");
		string text = stairDrawingView.Title + " " + stairDrawingView.Subtitle;
		stairViewDrawer.Text("TITLE", num5 + num / 2.0, num4 + StairViewDrawer.TitleMm + 2.0, text, StairViewDrawer.TitleMm, "CENTER", 0.0, "HT_Name", underline: true, StairAnnotationKind.Title);
		return stairDrawingView;
	}

	static StairCodeCheckViewBuilder()
	{
		F0Je1omm4k6 = new double[6] { 10.0, 62.0, 34.0, 52.0, 14.0, 18.0 };
		wYJe1kZOJod = new string[6] { "STT", "HẠNG MỤC KIỂM TRA", "GIÁ TRỊ", "YÊU CẦU", "MỤC", "KẾT QUẢ" };
	}

	internal static bool xtRi5kQZJW0DueGOklwf()
	{
		return zxwKBBQZRoiSx0at9lkV == null;
	}
}

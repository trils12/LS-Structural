using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public static class TankRebarTableDrawer
{
	private static object nyf6IcQctvCAQ0CBss6D;

	private static string N(double v, string fmt)
	{
		return v.ToString(fmt, CultureInfo.InvariantCulture);
	}

	public static DrawingScene Nf8eyG5qXSU(TankDesignContext tankDesignContext_0, double double_0)
	{
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		double[] array = new double[10] { 18.0, 9.0, 58.0, 9.0, 15.0, 11.0, 10.0, 12.0, 15.0, 15.0 };
		string[] array2 = new string[10] { "CẤU KIỆN", "SH", "HÌNH DẠNG - KÍCH THƯỚC (mm)", "Ø", "DÀI 1 THANH", "SL 1 CK", "SỐ CK", "TỔNG SL", "TỔNG DÀI (m)", "KL (kg)" };
		double[] array3 = Columns(paperSceneWriter, array);
		double num = array3[^1];
		double num2 = paperSceneWriter.P(9.0);
		double num3 = paperSceneWriter.P(10.0);
		paperSceneWriter.Text(0.0, paperSceneWriter.P(3.0), "BẢNG THỐNG KÊ CỐT THÉP " + tankDesignContext_0.Model.Code, PaperSceneWriter.TitleMm, "LEFT", 0.0, "HT_Name", underline: true);
		double num4 = 0.0;
		paperSceneWriter.Line(0.0, num4, num, num4);
		for (int i = 0; i < array2.Length; i++)
		{
			uoUeyhSHZuV(paperSceneWriter, array3, i, num4 - num2 * 0.62, array2[i], PaperSceneWriter.SmallMm * 0.85);
		}
		num4 -= num2;
		paperSceneWriter.Line(0.0, num4, num, num4);
		double num5 = 0.0;
		string text = null;
		double num6 = num4;
		List<double[]> list = new List<double[]>();
		foreach (TankRebarItem item in tankDesignContext_0.Items)
		{
			if (item.Element != text)
			{
				if (text != null)
				{
					list.Add(new double[2] { num6, num4 });
				}
				num6 = num4;
				text = item.Element;
				paperSceneWriter.Text((array3[0] + array3[1]) / 2.0, num4 - num3 * 0.6, item.Element.ToUpperInvariant(), PaperSceneWriter.SmallMm * 0.85);
			}
			double double_1 = num4 - num3 * 0.62;
			uoUeyhSHZuV(paperSceneWriter, array3, 1, double_1, item.Mark, PaperSceneWriter.SmallMm);
			ceseywppYZo(paperSceneWriter, item, array3[2], num4 - num3, array3[3], num4);
			uoUeyhSHZuV(paperSceneWriter, array3, 3, double_1, item.Dia.ToString(CultureInfo.InvariantCulture), PaperSceneWriter.SmallMm);
			uoUeyhSHZuV(paperSceneWriter, array3, 4, double_1, N(item.LengthEach, "0"), PaperSceneWriter.SmallMm);
			uoUeyhSHZuV(paperSceneWriter, array3, 5, double_1, item.CountPerUnit.ToString(CultureInfo.InvariantCulture), PaperSceneWriter.SmallMm);
			uoUeyhSHZuV(paperSceneWriter, array3, 6, double_1, item.Units.ToString(CultureInfo.InvariantCulture), PaperSceneWriter.SmallMm);
			uoUeyhSHZuV(paperSceneWriter, array3, 7, double_1, item.Count.ToString(CultureInfo.InvariantCulture), PaperSceneWriter.SmallMm);
			uoUeyhSHZuV(paperSceneWriter, array3, 8, double_1, N(item.TotalLength, "0.0"), PaperSceneWriter.SmallMm);
			uoUeyhSHZuV(paperSceneWriter, array3, 9, double_1, N(item.Weight, "0.0"), PaperSceneWriter.SmallMm);
			num5 += item.Weight;
			num4 -= num3;
			paperSceneWriter.Line(array3[1], num4, num, num4, "HT_net manh");
		}
		if (text != null)
		{
			list.Add(new double[2] { num6, num4 });
		}
		foreach (double[] item2 in list)
		{
			paperSceneWriter.Line(0.0, item2[1], array3[1], item2[1], "HT_net manh");
		}
		double num7 = num4 - num2;
		paperSceneWriter.Text((array3[0] + array3[8]) / 2.0, num7 + num2 * 0.38, "TỔNG KHỐI LƯỢNG THÉP", PaperSceneWriter.SmallMm);
		uoUeyhSHZuV(paperSceneWriter, array3, 9, num7 + num2 * 0.38, N(num5, "0.0"), PaperSceneWriter.SmallMm);
		paperSceneWriter.Line(0.0, num7, num, num7);
		paperSceneWriter.Line(0.0, 0.0, 0.0, num7);
		paperSceneWriter.Line(num, 0.0, num, num7);
		for (int j = 1; j < array.Length; j++)
		{
			paperSceneWriter.Line(array3[j], 0.0, array3[j], (j <= 8 && j >= 1) ? num4 : num7, "HT_net manh");
		}
		paperSceneWriter.Line(array3[9], num4, array3[9], num7, "HT_net manh");
		double y = num7 - paperSceneWriter.P(6.0);
		List<string> list2 = new List<string>();
		foreach (KeyValuePair<int, double> rebarByDium in tankDesignContext_0.Quantity.RebarByDia)
		{
			list2.Add("Ø" + rebarByDium.Key + ": " + N(rebarByDium.Value, "0.0") + " kg");
		}
		paperSceneWriter.Text(0.0, y, string.Join("   |   ", list2), PaperSceneWriter.SmallMm, "LEFT");
		return paperSceneWriter.Scene;
	}

	private static double[] Columns(PaperSceneWriter w, object colsMm)
	{
		double[] array = new double[((Array)colsMm).Length + 1];
		for (int i = 0; i < ((Array)colsMm).Length; i++)
		{
			array[i + 1] = array[i] + w.P(((double[])colsMm)[i]);
		}
		return array;
	}

	private static void uoUeyhSHZuV(PaperSceneWriter paperSceneWriter_0, object object_1, int int_0, double double_0, string string_0, double double_1)
	{
		paperSceneWriter_0.Text((((double[])object_1)[int_0] + ((double[])object_1)[int_0 + 1]) / 2.0, double_0, string_0, double_1);
	}

	private static void ceseywppYZo(PaperSceneWriter paperSceneWriter_0, TankRebarItem tankRebarItem_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		double num3 = (double_0 + double_2) / 2.0;
		double num4 = double_1 + num2 * 0.42;
		double num5 = num * 0.34;
		double num6 = num2 * 0.3;
		double num7 = PaperSceneWriter.SmallMm * 0.75;
		double[] s = tankRebarItem_0.Segs ?? new double[0];
		Func<int, string> func = (int i) => (i < s.Length) ? PaperSceneWriter.EMmeICo69Vg(s[i]) : "";
		string text = "HT_net thay";
		switch (tankRebarItem_0.ShapeKind)
		{
		case TankShapeKind.LiftHook:
			paperSceneWriter_0.UaUeIUksIMB(new Point[6]
			{
				new Point(num3 - num5 * 0.6, num4 - num6 * 0.5),
				new Point(num3 - num5 * 0.2, num4 - num6 * 0.5),
				new Point(num3 - num5 * 0.2, num4 + num6 * 0.7),
				new Point(num3 + num5 * 0.2, num4 + num6 * 0.7),
				new Point(num3 + num5 * 0.2, num4 - num6 * 0.5),
				new Point(num3 + num5 * 0.6, num4 - num6 * 0.5)
			}, bool_0: false, text);
			paperSceneWriter_0.Text(num3, num4 + num6 * 0.7 + paperSceneWriter_0.P(0.5), func(2), num7);
			paperSceneWriter_0.Text(num3 - num5 * 0.2 - paperSceneWriter_0.P(0.6), num4, func(1), num7, "RIGHT");
			paperSceneWriter_0.Text(num3 - num5 * 0.4, num4 - num6 * 0.5 - paperSceneWriter_0.P(num7) - paperSceneWriter_0.P(0.3), func(0), num7);
			break;
		case TankShapeKind.Ring:
		case TankShapeKind.Stirrup:
		{
			double num10 = ((tankRebarItem_0.ShapeKind != TankShapeKind.Ring) ? (num5 * 0.45) : num5);
			double num11 = num2 * 0.28;
			paperSceneWriter_0.Rect(num3 - num10, num4 - num11, num3 + num10, num4 + num11, text);
			if (tankRebarItem_0.ShapeKind == TankShapeKind.Stirrup)
			{
				paperSceneWriter_0.Line(num3 - num10, num4 + num11, num3 - num10 + num11 * 0.6, num4 + num11 * 0.4, text);
				paperSceneWriter_0.Line(num3 - num10 + paperSceneWriter_0.P(0.5), num4 + num11, num3 - num10 + num11 * 0.6 + paperSceneWriter_0.P(0.5), num4 + num11 * 0.4, text);
			}
			paperSceneWriter_0.Text(num3, num4 - num11 - paperSceneWriter_0.P(num7) - paperSceneWriter_0.P(0.3), func(0), num7);
			paperSceneWriter_0.Text(num3 + num10 + paperSceneWriter_0.P(0.6), num4 - paperSceneWriter_0.P(num7 * 0.4), func(1), num7, "LEFT");
			break;
		}
		case TankShapeKind.HookBoth:
		case TankShapeKind.UBar:
		{
			bool flag;
			double num8 = ((!(flag = tankRebarItem_0.ShapeKind == TankShapeKind.UBar)) ? (num4 - num6 * 0.3) : (num4 + num6 * 0.6));
			double num9 = ((!flag) ? (num8 + num6) : (num8 - num6));
			paperSceneWriter_0.UaUeIUksIMB(new Point[4]
			{
				new Point(num3 - num5, num9),
				new Point(num3 - num5, num8),
				new Point(num3 + num5, num8),
				new Point(num3 + num5, num9)
			}, bool_0: false, text);
			paperSceneWriter_0.Text(num3, num8 + ((!flag) ? (0.0 - paperSceneWriter_0.P(num7) - paperSceneWriter_0.P(0.4)) : paperSceneWriter_0.P(0.6)), func(1), num7);
			paperSceneWriter_0.Text(num3 - num5 - paperSceneWriter_0.P(0.6), (num8 + num9) / 2.0 - paperSceneWriter_0.P(num7 * 0.4), func(0), num7, "RIGHT");
			paperSceneWriter_0.Text(num3 + num5 + paperSceneWriter_0.P(0.6), (num8 + num9) / 2.0 - paperSceneWriter_0.P(num7 * 0.4), func(2), num7, "LEFT");
			break;
		}
		case TankShapeKind.Chair:
			paperSceneWriter_0.UaUeIUksIMB(new Point[6]
			{
				new Point(num3 - num5 * 0.7, num4 - num6 * 0.5),
				new Point(num3 - num5 * 0.35, num4 - num6 * 0.5),
				new Point(num3 - num5 * 0.35, num4 + num6 * 0.6),
				new Point(num3 + num5 * 0.35, num4 + num6 * 0.6),
				new Point(num3 + num5 * 0.35, num4 - num6 * 0.5),
				new Point(num3 + num5 * 0.7, num4 - num6 * 0.5)
			}, bool_0: false, text);
			paperSceneWriter_0.Text(num3, num4 + num6 * 0.6 + paperSceneWriter_0.P(0.5), func(1), num7);
			paperSceneWriter_0.Text(num3 - num5 * 0.35 - paperSceneWriter_0.P(0.6), num4, func(0), num7, "RIGHT");
			break;
		case TankShapeKind.LBar:
			paperSceneWriter_0.UaUeIUksIMB(new Point[3]
			{
				new Point(num3 - num5, num4 + num6),
				new Point(num3 - num5, num4 - num6 * 0.3),
				new Point(num3 + num5, num4 - num6 * 0.3)
			}, bool_0: false, text);
			paperSceneWriter_0.Text(num3, num4 - num6 * 0.3 + paperSceneWriter_0.P(0.6), func(1), num7);
			paperSceneWriter_0.Text(num3 - num5 - paperSceneWriter_0.P(0.6), num4 + num6 * 0.3, func(0), num7, "RIGHT");
			break;
		default:
			paperSceneWriter_0.Line(num3 - num5, num4, num3 + num5, num4, text);
			paperSceneWriter_0.Text(num3, num4 + paperSceneWriter_0.P(0.6), func(0), num7);
			break;
		case TankShapeKind.Tie:
			paperSceneWriter_0.Line(num3 - num5 * 0.6, num4, num3 + num5 * 0.6, num4, text);
			paperSceneWriter_0.Line(num3 - num5 * 0.6, num4, num3 - num5 * 0.6 + num6 * 0.6, num4 + num6 * 0.6, text);
			paperSceneWriter_0.Line(num3 + num5 * 0.6, num4, num3 + num5 * 0.6 - num6 * 0.6, num4 - num6 * 0.6, text);
			paperSceneWriter_0.Text(num3, num4 + paperSceneWriter_0.P(0.6), func(0), num7);
			break;
		}
		paperSceneWriter_0.Text(num3, double_1 + paperSceneWriter_0.P(0.8), tankRebarItem_0.Description, PaperSceneWriter.SmallMm * 0.7);
	}

	public static DrawingScene L0JeyQND6Qt(TankDesignContext tankDesignContext_0, double double_0)
	{
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		double[] object_ = new double[4] { 22.0, 62.0, 14.0, 22.0 };
		string[] object_2 = new string[4] { "NHÓM", "HẠNG MỤC", "ĐV", "KHỐI LƯỢNG" };
		List<string[]> list = new List<string[]>();
		foreach (TankQuantityLine line in tankDesignContext_0.Quantity.Lines)
		{
			list.Add(new string[4]
			{
				line.Category,
				line.Name,
				line.Unit,
				N(line.Quantity, "0.00")
			});
		}
		f4weyrpPqYq(paperSceneWriter, "BẢNG KHỐI LƯỢNG " + tankDesignContext_0.Model.Code, object_, object_2, list);
		return paperSceneWriter.Scene;
	}

	public static DrawingScene Hxyey6K5wwP(TankDesignContext tankDesignContext_0, double double_0)
	{
		PaperSceneWriter paperSceneWriter = new PaperSceneWriter(double_0);
		TankModel model = tankDesignContext_0.Model;
		TankRebarConfig config = tankDesignContext_0.Config;
		List<string> R2KJiP3b7Sw = new List<string>();
		int o17JiR8tIWa = 1;
		Action<string> action = (string s) =>
		{
			R2KJiP3b7Sw.Add(o17JiR8tIWa++ + ". " + s);
		};
		action("Bê tông đáy" + ((!model.IsBrick()) ? ", thành, vách" : ", giằng") + ((!model.IsPrecast()) ? ", nắp: " : ", tấm đan: ") + model.ConcreteGrade + ((!model.IsBrick()) ? (", chống thấm " + model.WaterproofGrade) : "") + ".");
		action("Bê tông lót đá 4x6 " + model.LeanGrade + " dày " + PaperSceneWriter.EMmeICo69Vg(model.LeanThk) + ", rộng hơn đáy mỗi bên " + PaperSceneWriter.EMmeICo69Vg(model.LeanExtension) + ".");
		if (model.IsBrick())
		{
			action("Thành, vách ngăn xây gạch đặc VXM M75; giằng BTCT đỉnh và chân tường " + PaperSceneWriter.EMmeICo69Vg(model.WallThk) + "x" + PaperSceneWriter.EMmeICo69Vg(Math.Max(model.BeamTop(), model.BeamBottom())) + ".");
		}
		action("Mặt trong thành trát VXM M75 dày 20, đánh màu xi măng nguyên chất; đáy láng VXM M75 dày 20; các góc trát lượn tròn.");
		action("Lớp bảo vệ cốt thép (TCVN 5574:2018): mặt tiếp xúc đất " + PaperSceneWriter.EMmeICo69Vg(model.CoverSoil) + ", mặt trong " + PaperSceneWriter.EMmeICo69Vg(model.CoverInner) + (model.IsPrecast() ? (", tấm đan " + PaperSceneWriter.EMmeICo69Vg(config.SlabCover)) : "") + ".");
		action("Cốt thép Ø<10: CB240-T (Rs = 210 MPa); Ø≥10: CB300-V (Rs = 260 MPa).");
		action("Neo thép " + N(config.AnchorD, "0") + "d, nối chồng " + N(config.LapD, "0") + "d, móc vuông " + N(config.HookBendD, "0") + "d (≥ " + N(config.HookMinMm, "0") + ").");
		if (model.Kind != TankKind.Septic)
		{
			action("Ống xuyên thành dùng ống lồng có bích chống thấm, đặt sẵn trước khi đổ bê tông.");
		}
		else
		{
			action("Ống vào, ống ra PVC D110 có cút T ngập " + PaperSceneWriter.EMmeICo69Vg(model.TeeDip) + " dưới mặt nước; ống ra thấp hơn ống vào 50-100.");
			action("Cửa thông nước giữa các ngăn so le (đặt lệch phương và cao độ) để tăng thời gian lắng.");
			action("Ống thông hơi PVC D60, cao hơn mái tối thiểu 700. Vị trí bể cách nhà 3-5 m, xa giếng / bể nước.");
		}
		if (model.IsPrecast())
		{
			action("Tấm đan đúc sẵn, lắp sau khi bể đạt cường độ; trát kín khe giữa các tấm bằng VXM M75.");
		}
		action("Mạch ngừng thi công đáy - thành đặt gioăng PVC chống thấm, cách mặt đáy 300.");
		action("Thử kín nước theo TCVN 5641:1991 trước khi hoàn thiện và lấp đất.");
		double num = 0.0;
		paperSceneWriter.Text(0.0, num, "GHI CHÚ:", PaperSceneWriter.TitleMm, "LEFT", 0.0, "HT_Name", underline: true);
		num -= paperSceneWriter.P(7.0);
		foreach (string item in R2KJiP3b7Sw)
		{
			paperSceneWriter.Text(0.0, num, item, PaperSceneWriter.SmallMm, "LEFT");
			num -= paperSceneWriter.P(4.6);
		}
		if (model.Kind == TankKind.UndergroundWater)
		{
			num -= paperSceneWriter.P(3.0);
			paperSceneWriter.Text(0.0, num, "CẤU TẠO ĐÁY BỂ (TỪ TRÊN XUỐNG):", PaperSceneWriter.TextMm, "LEFT", 0.0, "HT_Name", underline: true);
			num -= paperSceneWriter.P(6.0);
			string[] array = new string[5]
			{
				"- Láng tinh xi măng nguyên chất dày 5, vết lõm Ø3",
				"- Lớp vữa XM M75 dày 10",
				"- Chống thấm gốc xi măng - polymer (Sika) 3 lớp",
				"- Bê tông đáy " + model.ConcreteGrade + " dày " + PaperSceneWriter.EMmeICo69Vg(model.BaseThk) + ", rửa sạch trước khi quét chống thấm",
				"- Lớp bê tông lót " + model.LeanGrade + " dày " + PaperSceneWriter.EMmeICo69Vg(model.LeanThk)
			};
			foreach (string text in array)
			{
				paperSceneWriter.Text(0.0, num, text, PaperSceneWriter.SmallMm, "LEFT");
				num -= paperSceneWriter.P(4.6);
			}
		}
		return paperSceneWriter.Scene;
	}

	private static void f4weyrpPqYq(PaperSceneWriter paperSceneWriter_0, string string_0, object object_1, object object_2, List<string[]> list_0)
	{
		double g1LJiDhu4uD = paperSceneWriter_0.P(6.0);
		double[] pfKJibBg5IZ = Columns(paperSceneWriter_0, object_1);
		double num = pfKJibBg5IZ[pfKJibBg5IZ.Length - 1];
		paperSceneWriter_0.Text(0.0, paperSceneWriter_0.P(3.0), string_0, PaperSceneWriter.TitleMm, "LEFT", 0.0, "HT_Name", underline: true);
		int num2 = list_0.Count + 1;
		double num3 = (double)(-num2) * g1LJiDhu4uD;
		paperSceneWriter_0.Rect(0.0, num3, num, 0.0);
		for (int i = 1; i < num2; i++)
		{
			paperSceneWriter_0.Line(0.0, (double)(-i) * g1LJiDhu4uD, num, (double)(-i) * g1LJiDhu4uD, (i != 1) ? "HT_net manh" : "HT_net thay");
		}
		for (int j = 1; j < ((Array)object_1).Length; j++)
		{
			paperSceneWriter_0.Line(pfKJibBg5IZ[j], num3, pfKJibBg5IZ[j], 0.0, "HT_net manh");
		}
		Action<string[], int> action = (string[] cells, int r) =>
		{
			double y = (double)(-r) * g1LJiDhu4uD - g1LJiDhu4uD * 0.7;
			for (int k = 0; k < cells.Length; k++)
			{
				bool flag;
				double x = ((!(flag = k == 1)) ? ((pfKJibBg5IZ[k] + pfKJibBg5IZ[k + 1]) / 2.0) : (pfKJibBg5IZ[k] + paperSceneWriter_0.P(1.0)));
				paperSceneWriter_0.Text(x, y, cells[k], PaperSceneWriter.SmallMm, flag ? "LEFT" : "CENTER");
			}
		};
		action((string[])object_2, 0);
		for (int num4 = 0; num4 < list_0.Count; num4++)
		{
			action(list_0[num4], num4 + 1);
		}
	}

	internal static bool HaU58HQczkBioSk5jNKW()
	{
		return nyf6IcQctvCAQ0CBss6D == null;
	}
}

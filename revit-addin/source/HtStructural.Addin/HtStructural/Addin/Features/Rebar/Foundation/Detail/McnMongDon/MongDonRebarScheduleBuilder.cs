using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

public static class MongDonRebarScheduleBuilder
{
	private static object RXONMGQnGff8e8EDdQnI;

	public static double I4niBCxRprP(double double_0)
	{
		if (double_0 > 0.0)
		{
			return Math.Round(0.006165 * double_0 * double_0, 3, MidpointRounding.AwayFromZero);
		}
		return 0.0;
	}

	public static List<MongDonRebarScheduleRow> TvciBiDD1WJ(MongDonFootingItem mongDonFootingItem_0)
	{
		List<MongDonRebarScheduleRow> list = new List<MongDonRebarScheduleRow>();
		if (mongDonFootingItem_0 != null)
		{
			string text = ((!string.IsNullOrWhiteSpace(mongDonFootingItem_0.Mark)) ? mongDonFootingItem_0.Mark.Trim() : "MĐ-1");
			string string_ = text;
			int int_ = Math.Max(1, mongDonFootingItem_0.Count);
			double num = Math.Max(400.0, mongDonFootingItem_0.WidthB);
			double num2 = Math.Max(400.0, mongDonFootingItem_0.LengthL);
			double num3 = Math.Max(20.0, mongDonFootingItem_0.CoverMm);
			double num4 = Math.Max(100.0, mongDonFootingItem_0.BaseRectH1) + Math.Max(0.0, mongDonFootingItem_0.ChamferH2);
			a58iBeJS5uK(mongDonFootingItem_0, out var _, out var _, out var double_3);
			double num5 = MongDonFootingItem.tBkiDd44TvC(mongDonFootingItem_0.BottomXDia, 10.0);
			double num6 = Math.Max(50.0, mongDonFootingItem_0.BottomXSpacing);
			int int_2 = Math.Max(2, (int)Math.Floor(Math.Max(0.0, num2 - 2.0 * num3) / num6) + 1);
			double num7 = Math.Round(Math.Max(100.0, num - 2.0 * num3));
			bool flag;
			double num8 = ((!(flag = mongDonFootingItem_0.IsHookFootingRebar && mongDonFootingItem_0.BottomXHookMm > 1.0)) ? 0.0 : Math.Round(Math.Max(50.0, mongDonFootingItem_0.BottomXHookMm)));
			double double_4 = ((!flag) ? num7 : (num8 + num7 + num8));
			list.Add(rKgiBl7kAWJ(text, string_, "(1)", num5, (!flag) ? "01" : "04", (!flag) ? num7 : num8, (!flag) ? 0.0 : num7, (!flag) ? 0.0 : num8, double_4, int_2, int_));
			double num9 = MongDonFootingItem.tBkiDd44TvC(mongDonFootingItem_0.BottomYDia, 10.0);
			double num10 = Math.Max(50.0, mongDonFootingItem_0.BottomYSpacing);
			int int_3 = Math.Max(2, (int)Math.Floor(Math.Max(0.0, num - 2.0 * num3) / num10) + 1);
			double num11 = Math.Round(Math.Max(100.0, num2 - 2.0 * num3));
			bool flag2;
			double num12 = ((!(flag2 = mongDonFootingItem_0.IsHookFootingRebar && mongDonFootingItem_0.BottomYHookMm > 1.0)) ? 0.0 : Math.Round(Math.Max(50.0, mongDonFootingItem_0.BottomYHookMm)));
			double double_5 = ((!flag2) ? num11 : (num12 + num11 + num12));
			list.Add(rKgiBl7kAWJ(text, string_, "(2)", num9, (!flag2) ? "01" : "04", (!flag2) ? num11 : num12, (!flag2) ? 0.0 : num11, (!flag2) ? 0.0 : num12, double_5, int_3, int_));
			List<MongDonColumnInfo> list2 = mongDonFootingItem_0.QamiD1imN7e();
			if (list2 == null || list2.Count == 0)
			{
				list2 = new List<MongDonColumnInfo>
				{
					new MongDonColumnInfo
					{
						WidthBc = mongDonFootingItem_0.ColumnWidthBc,
						LengthHc = mongDonFootingItem_0.ColumnLengthHc,
						BarsCountB = mongDonFootingItem_0.ColBarsCountB,
						BarsCountH = mongDonFootingItem_0.ColBarsCountH,
						BarDia = mongDonFootingItem_0.ColBarDia,
						StirrupDia = mongDonFootingItem_0.ColStirrupDia,
						StirrupSpacing = mongDonFootingItem_0.ColStirrupSpacing
					}
				};
			}
			int num13 = Math.Max(4, mongDonFootingItem_0.ColBarCount) * list2.Count;
			double colBarDiameterMm = mongDonFootingItem_0.ColBarDiameterMm;
			double num14 = Math.Round(Math.Max(100.0, mongDonFootingItem_0.ColHookLengthMm));
			double num15 = Math.Round(Math.Max(50.0, num4 - num3 - Math.Round(num5 + num9)) + double_3);
			double num16 = Math.Round(Math.Max(200.0, mongDonFootingItem_0.ColLapLengthMm));
			if (!mongDonFootingItem_0.IsStaggeredColStarter || num13 < 2)
			{
				double num17 = num15 + num16;
				list.Add(rKgiBl7kAWJ(text, string_, "(3)", colBarDiameterMm, "02", num14, num17, 0.0, num14 + num17, num13, int_));
			}
			else
			{
				int num18 = (num13 + 1) / 2;
				int num19 = num13 - num18;
				double num20 = num15 + num16;
				double num21 = num15 + 2.0 * num16;
				list.Add(rKgiBl7kAWJ(text, string_, "(3a)", colBarDiameterMm, "02", num14, num20, 0.0, num14 + num20, num18, int_));
				if (num19 > 0)
				{
					list.Add(rKgiBl7kAWJ(text, string_, "(3b)", colBarDiameterMm, "02", num14, num21, 0.0, num14 + num21, num19, int_));
				}
			}
			double num22 = MongDonFootingItem.tBkiDd44TvC(mongDonFootingItem_0.ColStirrupDia, 6.0);
			double num23 = Math.Max(50.0, mongDonFootingItem_0.ColStirrupSpacing);
			double num24 = Math.Max(50.0, Math.Round(Math.Max(10.0 * num22, 75.0) / 5.0) * 5.0);
			double num25 = Math.Max(150.0, double_3 + num16 - 100.0);
			int num26 = Math.Max(2, (int)Math.Floor(num25 / num23) + 1);
			List<(double, double, int)> list3 = new List<(double, double, int)>();
			foreach (MongDonColumnInfo item in list2)
			{
				double num27 = Math.Round(Math.Max(60.0, item.WidthBc - 50.0));
				double num28 = Math.Round(Math.Max(60.0, item.LengthHc - 50.0));
				int num29 = -1;
				for (int i = 0; i < list3.Count; i++)
				{
					if (!(Math.Abs(list3[i].Item1 - num27) >= 1.0) && Math.Abs(list3[i].Item2 - num28) < 1.0)
					{
						num29 = i;
						break;
					}
				}
				if (num29 < 0)
				{
					list3.Add((num27, num28, num26));
				}
				else
				{
					list3[num29] = (list3[num29].Item1, list3[num29].Item2, list3[num29].Item3 + num26);
				}
			}
			for (int j = 0; j < list3.Count; j++)
			{
				(double, double, int) tuple = list3[j];
				string string_2 = ((list3.Count != 1) ? $"(4{(char)(ushort)(97 + j)})" : "(4)");
				double double_6 = Math.Round(2.0 * (tuple.Item1 + tuple.Item2) + 2.0 * num24);
				list.Add(rKgiBl7kAWJ(text, string_, string_2, num22, "22", tuple.Item1, tuple.Item2, num24, double_6, tuple.Item3, int_));
			}
			return list;
		}
		return list;
	}

	private static void a58iBeJS5uK(MongDonFootingItem mongDonFootingItem_0, out double double_0, out double double_1, out double double_2)
	{
		if (mongDonFootingItem_0.HasRealGroundBeamData)
		{
			double val = ((!mongDonFootingItem_0.HasBeamAlongX) ? 0.0 : Math.Max(0.0, mongDonFootingItem_0.BeamXHeightMm));
			double val2 = ((!mongDonFootingItem_0.HasBeamAlongY) ? 0.0 : Math.Max(0.0, mongDonFootingItem_0.BeamYHeightMm));
			double_1 = Math.Max(val, val2);
		}
		else
		{
			double_1 = MongDonFootingItem.LRciDYLHXJm(mongDonFootingItem_0.Lg7iDOBuUnS(bool_7: true), mongDonFootingItem_0.GroundBeamBelowGradeMm + mongDonFootingItem_0.GroundBeamAboveGradeMm);
		}
		double_0 = mongDonFootingItem_0.NeckHeightMm;
		if (MongDonFootingItem.Im7iDANR5sN(mongDonFootingItem_0.ElevationZeroText, out var double_3) && MongDonFootingItem.Im7iDANR5sN(mongDonFootingItem_0.ElevationNeckTopText, out var double_4))
		{
			double num = Math.Round((double_3 - double_4) * 1000.0);
			if (!(num < 0.0) && num <= 8000.0)
			{
				double_2 = num;
				double num2 = num - double_1;
				if (num2 >= 0.0 && !(num2 > 6000.0))
				{
					double_0 = num2;
				}
				return;
			}
		}
		if (mongDonFootingItem_0.HasRealGroundBeamData)
		{
			double val3 = (mongDonFootingItem_0.HasBeamAlongX ? Math.Max(0.0, mongDonFootingItem_0.BeamXBotOffsetFromFootTopMm + mongDonFootingItem_0.BeamXHeightMm) : 0.0);
			double val4 = (mongDonFootingItem_0.HasBeamAlongY ? Math.Max(0.0, mongDonFootingItem_0.BeamYBotOffsetFromFootTopMm + mongDonFootingItem_0.BeamYHeightMm) : 0.0);
			double val5 = Math.Max(val3, val4);
			double_2 = Math.Max(Math.Max(0.0, double_0), val5);
		}
		else
		{
			double_2 = Math.Max(0.0, double_0) + Math.Max(0.0, double_1);
		}
	}

	private static MongDonRebarScheduleRow rKgiBl7kAWJ(string string_0, string string_1, string string_2, double double_0, string string_3, double double_1, double double_2, double double_3, double double_4, int int_0, int int_1)
	{
		int num = int_0 * int_1;
		double num2 = Math.Round(double_4);
		double num3 = Math.Round((double)num * num2 / 1000.0, 2, MidpointRounding.AwayFromZero);
		double num4 = I4niBCxRprP(double_0);
		double totalWeightKg = Math.Round(num3 * num4, 2, MidpointRounding.AwayFromZero);
		return new MongDonRebarScheduleRow
		{
			Mark = string_0,
			ComponentName = string_1,
			BarLabel = string_2,
			DiameterMm = double_0,
			ShapeCode = string_3,
			SegA = Math.Round(double_1),
			SegB = Math.Round(double_2),
			SegC = Math.Round(double_3),
			SingleLengthMm = num2,
			BarsPerUnit = int_0,
			UnitCount = int_1,
			TotalBars = num,
			TotalLengthM = num3,
			TotalWeightKg = totalWeightKg
		};
	}

	public static void Dx0iBMNuOsj(MongDonShopScene mongDonShopScene_0, MongDonFootingItem mongDonFootingItem_0, double double_0, double double_1)
	{
		umiiB9V63kP(mongDonShopScene_0, mongDonFootingItem_0, double_0, double_1, 25);
	}

	public static void umiiB9V63kP(MongDonShopScene mongDonShopScene_0, MongDonFootingItem mongDonFootingItem_0, double double_0, double double_1, int int_0, string string_0 = null)
	{
		if (mongDonShopScene_0 == null || mongDonFootingItem_0 == null)
		{
			return;
		}
		List<MongDonRebarScheduleRow> list = TvciBiDD1WJ(mongDonFootingItem_0);
		if (list.Count == 0)
		{
			return;
		}
		double num = Math.Max(10, int_0);
		string text = (string.IsNullOrWhiteSpace(mongDonFootingItem_0.Mark) ? "MĐ-1" : mongDonFootingItem_0.Mark.Trim());
		double[] array = new double[10] { 20.0, 9.0, 43.0, 9.0, 14.0, 10.0, 11.0, 11.0, 12.0, 13.0 };
		double[] KwWR6KcW2UY = new double[array.Length + 1];
		KwWR6KcW2UY[0] = double_0;
		for (int i = 0; i < array.Length; i++)
		{
			KwWR6KcW2UY[i + 1] = KwWR6KcW2UY[i] + array[i] * num;
		}
		double num2 = KwWR6KcW2UY[0];
		double num3 = KwWR6KcW2UY[10];
		double double_2 = 0.5 * (num2 + num3);
		double num4 = 12.5 * num;
		double num5 = 11.5 * num;
		double num6 = 7.5 * num;
		double num7 = 7.2 * num;
		double num8 = 8.2 * num;
		double double_3 = 3.0 * num;
		double num9 = 1.85 * num;
		double num10 = 1.85 * num;
		double num11 = 1.5 * num;
		uw9iB3Hx6Go(mongDonShopScene_0, double_2, double_1 + 4.5 * num, "BẢNG THỐNG KÊ CỐT THÉP - MÓNG " + text, double_3, "HT_Name", 1, 0.0, bool_0: true);
		double num12 = double_1 - num4;
		double num13 = double_1 - 5.5 * num;
		lshiBcq0v5x(mongDonShopScene_0, num2, double_1, num3, double_1, "HT_net khung", 1.5);
		lshiBcq0v5x(mongDonShopScene_0, num2, num12, num3, num12, "HT_net khung", 1.4);
		lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[6], num13, KwWR6KcW2UY[8], num13, "HT_net manh", 0.9);
		int[] array2 = new int[10] { 0, 1, 2, 3, 4, 5, 6, 8, 9, 10 };
		foreach (int num14 in array2)
		{
			bool flag = num14 == 0 || num14 == 10;
			lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[num14], double_1, KwWR6KcW2UY[num14], num12, flag ? "HT_net khung" : "HT_net manh", flag ? 1.5 : 0.9);
		}
		lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[7], num13, KwWR6KcW2UY[7], num12, "HT_net manh", 0.9);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(0), double_1 - 4.3 * num, "TÊN", num9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(0), double_1 - 8.2 * num, "CẤU KIỆN", num9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(1), double_1 - 4.3 * num, "SỐ", num9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(1), double_1 - 8.2 * num, "HIỆU", num9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(2), double_1 - 4.3 * num, "HÌNH DẠNG &", num9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(2), double_1 - 8.2 * num, "KÍCH THƯỚC (mm)", num9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(3), double_1 - 4.3 * num, "Ø", num9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(3), double_1 - 8.2 * num, "(mm)", num9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(4), double_1 - 3.0 * num, "CHIỀU DÀI", num9 * 0.95, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(4), double_1 - 6.3 * num, "1 THANH", num9 * 0.95, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(4), double_1 - 9.6 * num, "(mm)", num9 * 0.95, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(5), double_1 - 4.3 * num, "SỐ", num9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(5), double_1 - 8.2 * num, "C.KIỆN", num9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, 0.5 * (KwWR6KcW2UY[6] + KwWR6KcW2UY[8]), 0.5 * (double_1 + num13), "SỐ THANH", num9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(6), num13 - 2.3 * num, "MỘT", num9 * 0.92, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(6), num13 - 5.1 * num, "CK", num9 * 0.92, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(7), num13 - 2.3 * num, "TOÀN", num9 * 0.92, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(7), num13 - 5.1 * num, "BỘ", num9 * 0.92, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(8), double_1 - 3.0 * num, "TỔNG", num9 * 0.95, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(8), double_1 - 6.3 * num, "CHIỀU DÀI", num9 * 0.9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(8), double_1 - 9.6 * num, "(m)", num9 * 0.95, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(9), double_1 - 3.0 * num, "TRỌNG", num9 * 0.95, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(9), double_1 - 6.3 * num, "LƯỢNG", num9 * 0.95, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(9), double_1 - 9.6 * num, "(kg)", num9 * 0.95, "HT_text", 1);
		double num15 = num12;
		double num16 = 1.4 * num;
		for (int k = 0; k < list.Count; k++)
		{
			MongDonRebarScheduleRow mongDonRebarScheduleRow2 = list[k];
			double num17 = num15;
			double num18 = num15 - num5;
			double double_4 = 0.5 * (num17 + num18);
			bool flag2 = k == list.Count - 1;
			lshiBcq0v5x(mongDonShopScene_0, flag2 ? KwWR6KcW2UY[0] : KwWR6KcW2UY[1], num18, KwWR6KcW2UY[10], num18, (!flag2) ? "HT_net manh" : "HT_net khung", flag2 ? 1.4 : 0.8);
			for (int l = 0; l < KwWR6KcW2UY.Length; l++)
			{
				bool flag3 = l == 0 || l == 10;
				lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[l], num17, KwWR6KcW2UY[l], num18, (!flag3) ? "HT_net manh" : "HT_net khung", (!flag3) ? 0.8 : 1.5);
			}
			uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(1), double_4, mongDonRebarScheduleRow2.BarLabel, num10, "HT_text", 1);
			MdEiBxu4X7p(mongDonShopScene_0, mongDonRebarScheduleRow2, KwWR6KcW2UY[2], KwWR6KcW2UY[3], num17, num18, num, num11);
			uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(3), double_4, $"Ø{mongDonRebarScheduleRow2.DiameterMm:0}", num10, "HT_text", 1);
			uw9iB3Hx6Go(mongDonShopScene_0, KwWR6KcW2UY[5] - num16, double_4, mongDonRebarScheduleRow2.SingleLengthMm.ToString("0", CultureInfo.InvariantCulture), num10, "HT_text", 2);
			uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(5), double_4, mongDonRebarScheduleRow2.UnitCount.ToString(CultureInfo.InvariantCulture), num10, "HT_text", 1);
			uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(6), double_4, mongDonRebarScheduleRow2.BarsPerUnit.ToString(CultureInfo.InvariantCulture), num10, "HT_text", 1);
			uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(7), double_4, mongDonRebarScheduleRow2.TotalBars.ToString(CultureInfo.InvariantCulture), num10, "HT_text", 1);
			uw9iB3Hx6Go(mongDonShopScene_0, KwWR6KcW2UY[9] - num16, double_4, mongDonRebarScheduleRow2.TotalLengthM.ToString("0.00", CultureInfo.InvariantCulture), num10, "HT_text", 2);
			uw9iB3Hx6Go(mongDonShopScene_0, KwWR6KcW2UY[10] - num16, double_4, mongDonRebarScheduleRow2.TotalWeightKg.ToString("0.00", CultureInfo.InvariantCulture), num10, "HT_text", 2);
			num15 = num18;
		}
		double num19 = 0.5 * (num12 + num15);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(0), num19 + 1.4 * num, text, num10 * 1.05, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(0), num19 - 1.6 * num, $"{mongDonFootingItem_0.WidthB:0}x{mongDonFootingItem_0.LengthL:0}", num11 * 0.95, "HT_text", 1);
		List<MongDonRebarWeightSummary> list2 = new List<MongDonRebarWeightSummary>();
		foreach (MongDonRebarScheduleRow item in list)
		{
			MongDonRebarWeightSummary mongDonRebarWeightSummary2 = null;
			for (int m = 0; m < list2.Count; m++)
			{
				if (!(Math.Abs(list2[m].DiameterMm - item.DiameterMm) >= 0.1))
				{
					mongDonRebarWeightSummary2 = list2[m];
					break;
				}
			}
			if (mongDonRebarWeightSummary2 == null)
			{
				mongDonRebarWeightSummary2 = new MongDonRebarWeightSummary
				{
					DiameterMm = item.DiameterMm,
					UnitWeightKgPerM = I4niBCxRprP(item.DiameterMm)
				};
				list2.Add(mongDonRebarWeightSummary2);
			}
			mongDonRebarWeightSummary2.TotalLengthM += item.TotalLengthM;
			mongDonRebarWeightSummary2.TotalWeightKg += item.TotalWeightKg;
		}
		list2 = list2.OrderBy((MongDonRebarWeightSummary d) => d.DiameterMm).ToList();
		double num20 = num15;
		double num21 = num15 - num6;
		double double_5 = 0.5 * (num20 + num21);
		lshiBcq0v5x(mongDonShopScene_0, num2, num21, num3, num21, "HT_net manh", 0.9);
		lshiBcq0v5x(mongDonShopScene_0, num2, num20, num2, num21, "HT_net khung", 1.5);
		lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[3], num20, KwWR6KcW2UY[3], num21, "HT_net manh", 0.8);
		lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[4], num20, KwWR6KcW2UY[4], num21, "HT_net manh", 0.8);
		lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[8], num20, KwWR6KcW2UY[8], num21, "HT_net manh", 0.8);
		lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[9], num20, KwWR6KcW2UY[9], num21, "HT_net manh", 0.8);
		lshiBcq0v5x(mongDonShopScene_0, num3, num20, num3, num21, "HT_net khung", 1.5);
		uw9iB3Hx6Go(mongDonShopScene_0, KwWR6KcW2UY[0] + 2.0 * num, double_5, "Tổng hợp theo đường kính", num9 * 0.95, "HT_text", 0);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(3), double_5, "ĐK", num9 * 0.92, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, 0.5 * (KwWR6KcW2UY[4] + KwWR6KcW2UY[8]), double_5, "ĐƠN TRỌNG (kg/m)", num9 * 0.88, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(8), double_5, "DÀI (m)", num9 * 0.9, "HT_text", 1);
		uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(9), double_5, "KL (kg)", num9 * 0.9, "HT_text", 1);
		num15 = num21;
		double num22 = 0.0;
		double num23 = 0.0;
		for (int num24 = 0; num24 < list2.Count; num24++)
		{
			MongDonRebarWeightSummary mongDonRebarWeightSummary3 = list2[num24];
			double num25 = Math.Round(mongDonRebarWeightSummary3.TotalLengthM, 2, MidpointRounding.AwayFromZero);
			double num26 = Math.Round(mongDonRebarWeightSummary3.TotalWeightKg, 2, MidpointRounding.AwayFromZero);
			num22 += num25;
			num23 += num26;
			double num27 = num15;
			double num28 = num15 - num7;
			double double_6 = 0.5 * (num27 + num28);
			lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[3], num28, num3, num28, (num24 != list2.Count - 1) ? "HT_net manh" : "HT_net khung", (num24 != list2.Count - 1) ? 0.8 : 1.2);
			if (num24 == list2.Count - 1)
			{
				lshiBcq0v5x(mongDonShopScene_0, num2, num28, KwWR6KcW2UY[3], num28, "HT_net khung", 1.2);
			}
			lshiBcq0v5x(mongDonShopScene_0, num2, num27, num2, num28, "HT_net khung", 1.5);
			lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[3], num27, KwWR6KcW2UY[3], num28, "HT_net manh", 0.8);
			lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[4], num27, KwWR6KcW2UY[4], num28, "HT_net manh", 0.8);
			lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[8], num27, KwWR6KcW2UY[8], num28, "HT_net manh", 0.8);
			lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[9], num27, KwWR6KcW2UY[9], num28, "HT_net manh", 0.8);
			lshiBcq0v5x(mongDonShopScene_0, num3, num27, num3, num28, "HT_net khung", 1.5);
			string string_1 = ((!(mongDonRebarWeightSummary3.DiameterMm <= 10.0)) ? "Thép Ø > 10 mm" : "Thép Ø ≤ 10 mm");
			uw9iB3Hx6Go(mongDonShopScene_0, KwWR6KcW2UY[0] + 2.5 * num, double_6, string_1, num10 * 0.92, "HT_text", 0);
			uw9iB3Hx6Go(mongDonShopScene_0, ptwiBZekw8X(3), double_6, $"Ø{mongDonRebarWeightSummary3.DiameterMm:0}", num10 * 0.95, "HT_text", 1);
			uw9iB3Hx6Go(mongDonShopScene_0, 0.5 * (KwWR6KcW2UY[4] + KwWR6KcW2UY[8]), double_6, mongDonRebarWeightSummary3.UnitWeightKgPerM.ToString("0.000", CultureInfo.InvariantCulture), num10 * 0.95, "HT_text", 1);
			uw9iB3Hx6Go(mongDonShopScene_0, KwWR6KcW2UY[9] - num16, double_6, num25.ToString("0.00", CultureInfo.InvariantCulture), num10 * 0.95, "HT_text", 2);
			uw9iB3Hx6Go(mongDonShopScene_0, KwWR6KcW2UY[10] - num16, double_6, num26.ToString("0.00", CultureInfo.InvariantCulture), num10 * 0.95, "HT_text", 2);
			num15 = num28;
		}
		double num29 = num15;
		double num30 = num15 - num8;
		double double_7 = 0.5 * (num29 + num30);
		lshiBcq0v5x(mongDonShopScene_0, num2, num30, num3, num30, "HT_net khung", 1.5);
		lshiBcq0v5x(mongDonShopScene_0, num2, num29, num2, num30, "HT_net khung", 1.5);
		lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[8], num29, KwWR6KcW2UY[8], num30, "HT_net manh", 0.9);
		lshiBcq0v5x(mongDonShopScene_0, KwWR6KcW2UY[9], num29, KwWR6KcW2UY[9], num30, "HT_net manh", 0.9);
		lshiBcq0v5x(mongDonShopScene_0, num3, num29, num3, num30, "HT_net khung", 1.5);
		int num31 = Math.Max(1, list[0].UnitCount);
		double value = Math.Round(num23 / (double)num31, 2, MidpointRounding.AwayFromZero);
		string string_2 = ((num31 > 1) ? $"TỔNG CỘNG ({num31} MÓNG {text} - {value:0.00} kg/móng):" : ("TỔNG CỘNG MÓNG " + text + ":"));
		uw9iB3Hx6Go(mongDonShopScene_0, KwWR6KcW2UY[0] + 2.5 * num, double_7, string_2, num9 * 0.96, "HT_Name", 0);
		uw9iB3Hx6Go(mongDonShopScene_0, KwWR6KcW2UY[9] - num16, double_7, Math.Round(num22, 2).ToString("0.00", CultureInfo.InvariantCulture), num9 * 0.98, "HT_text", 2);
		uw9iB3Hx6Go(mongDonShopScene_0, KwWR6KcW2UY[10] - num16, double_7, $"{Math.Round(num23, 2):0.00}", num9 * 1.0, "HT_Name", 2);
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			uw9iB3Hx6Go(mongDonShopScene_0, num2, num30 - 3.2 * num, string_0.Trim(), num11 * 0.98, "HT_text", 0);
		}
		double ptwiBZekw8X(int num32)
		{
			return 0.5 * (KwWR6KcW2UY[num32] + KwWR6KcW2UY[num32 + 1]);
		}
	}

	private static void MdEiBxu4X7p(MongDonShopScene mongDonShopScene_0, MongDonRebarScheduleRow mongDonRebarScheduleRow_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		string text = (mongDonRebarScheduleRow_0.ShapeCode ?? "01").Trim();
		double num = 0.5 * (double_0 + double_1);
		double num2 = 0.5 * (double_2 + double_3);
		double num3 = Math.Max(18.0 * double_4, double_1 - double_0 - 16.0 * double_4);
		double num4 = num - 0.5 * num3;
		double num5 = num + 0.5 * num3;
		double num6 = double_3 + 3.0 * double_4;
		double num7 = double_2 - 2.6 * double_4;
		switch (text)
		{
		case "01":
		{
			double num15 = num2 - 0.8 * double_4;
			lshiBcq0v5x(mongDonShopScene_0, num4, num15, num5, num15, "HT_thep chu", 1.5);
			uw9iB3Hx6Go(mongDonShopScene_0, num, num15 + 2.0 * double_4, $"{mongDonRebarScheduleRow_0.SegA:0}", double_5, "HT_text", 1);
			break;
		}
		case "22":
		{
			double num8 = num - 10.5 * double_4;
			double num9 = num + 10.5 * double_4;
			double num10 = double_3 + 3.2 * double_4;
			double num11 = double_2 - 3.2 * double_4;
			double num12 = 0.9 * double_4;
			double num13 = num12 * 0.29289322;
			List<(double, double)> list_ = new List<(double, double)>
			{
				(num8 + num12, num10),
				(num9 - num12, num10),
				(num9 - num13, num10 + num13),
				(num9, num10 + num12),
				(num9, num11 - num12),
				(num9 - num13, num11 - num13),
				(num9 - num12, num11),
				(num8 + num12, num11),
				(num8 + num13, num11 - num13),
				(num8, num11 - num12),
				(num8, num10 + num12),
				(num8 + num13, num10 + num13)
			};
			e4DiBTEmAJO(mongDonShopScene_0, list_, bool_0: true, "HT_thep chu", 1.5);
			double num14 = 2.0 * double_4;
			lshiBcq0v5x(mongDonShopScene_0, num9 - num12, num11, num9 - num12 - num14, num11 - num14, "HT_thep chu", 1.3);
			lshiBcq0v5x(mongDonShopScene_0, num9, num11 - num12, num9 - num14, num11 - num12 - num14, "HT_thep chu", 1.3);
			double value = Math.Max(mongDonRebarScheduleRow_0.SegA, mongDonRebarScheduleRow_0.SegB);
			double value2 = Math.Min(mongDonRebarScheduleRow_0.SegA, mongDonRebarScheduleRow_0.SegB);
			uw9iB3Hx6Go(mongDonShopScene_0, num, num11 + 1.5 * double_4, $"{value:0}", double_5, "HT_text", 1);
			uw9iB3Hx6Go(mongDonShopScene_0, num8 - 2.2 * double_4, 0.5 * (num10 + num11), $"{value2:0}", double_5, "HT_text", 1, 90.0);
			uw9iB3Hx6Go(mongDonShopScene_0, num9 + 3.6 * double_4, num11 - 0.5 * double_4, $"2x{mongDonRebarScheduleRow_0.SegC:0}", double_5 * 0.9, "HT_text", 1);
			break;
		}
		case "02":
			e4DiBTEmAJO(mongDonShopScene_0, new List<(double, double)>
			{
				(num4, num6),
				(num4, num7),
				(num5, num7)
			}, bool_0: false, "HT_thep chu", 1.5);
			uw9iB3Hx6Go(mongDonShopScene_0, num4 - 2.2 * double_4, 0.5 * (num6 + num7), $"{mongDonRebarScheduleRow_0.SegA:0}", double_5, "HT_text", 1, 90.0);
			uw9iB3Hx6Go(mongDonShopScene_0, num, num7 - 2.2 * double_4, $"{mongDonRebarScheduleRow_0.SegB:0}", double_5, "HT_text", 1);
			break;
		case "04":
		{
			e4DiBTEmAJO(mongDonShopScene_0, new List<(double, double)>
			{
				(num4, num7),
				(num4, num6),
				(num5, num6),
				(num5, num7)
			}, bool_0: false, "HT_thep chu", 1.5);
			double double_6 = 0.5 * (num6 + num7);
			uw9iB3Hx6Go(mongDonShopScene_0, num4 - 2.2 * double_4, double_6, $"{mongDonRebarScheduleRow_0.SegA:0}", double_5, "HT_text", 1, 90.0);
			uw9iB3Hx6Go(mongDonShopScene_0, num, num6 + 2.0 * double_4, $"{mongDonRebarScheduleRow_0.SegB:0}", double_5, "HT_text", 1);
			uw9iB3Hx6Go(mongDonShopScene_0, num5 + 2.2 * double_4, double_6, $"{mongDonRebarScheduleRow_0.SegC:0}", double_5, "HT_text", 1, 90.0);
			break;
		}
		}
	}

	public static DrawingScene vcKiBmObmem(MongDonFootingItem mongDonFootingItem_0, string string_0 = null)
	{
		return RvkiBjoXQVk(mongDonFootingItem_0, 25, string_0);
	}

	public static DrawingScene RvkiBjoXQVk(MongDonFootingItem mongDonFootingItem_0, int int_0, string string_0 = null)
	{
		MongDonShopScene mongDonShopScene = new MongDonShopScene();
		if (mongDonFootingItem_0 != null)
		{
			int num = Math.Max(10, int_0);
			umiiB9V63kP(mongDonShopScene, mongDonFootingItem_0, 0.0, 0.0, num, string_0);
			ifGiBN5ymM2(mongDonShopScene, out var double_, out var double_2, out var _, out var _);
			double dx = 0.0 - double_;
			double dy = 0.0 - double_2;
			return MongDonDraftSceneBuilder.ToDraftScene(mongDonShopScene, num, dx, dy);
		}
		return new DrawingScene();
	}

	private static void ifGiBN5ymM2(MongDonShopScene mongDonShopScene_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double gt3R6ENFDj5 = double.MaxValue;
		double NWvR6438Eqt = double.MaxValue;
		double o12R6op5cag = double.MinValue;
		double P4ZR6kL04Re = double.MinValue;
		foreach (MongDonShopPrimitive primitive in mongDonShopScene_0.Primitives)
		{
			switch (primitive.Kind)
			{
			case MongDonShopPrimKind.Text:
				rfTiBPlXoOm(primitive.X1, primitive.Y1 - 0.5 * primitive.TextHeight);
				rfTiBPlXoOm(primitive.X1, primitive.Y1 + 0.5 * primitive.TextHeight);
				break;
			case MongDonShopPrimKind.Polyline:
				if (primitive.Points == null)
				{
					break;
				}
				foreach (var point in primitive.Points)
				{
					rfTiBPlXoOm(point.X, point.Y);
				}
				break;
			case MongDonShopPrimKind.Line:
				rfTiBPlXoOm(primitive.X1, primitive.Y1);
				rfTiBPlXoOm(primitive.X2, primitive.Y2);
				break;
			}
		}
		if (gt3R6ENFDj5 <= o12R6op5cag)
		{
			double_0 = gt3R6ENFDj5;
			double_1 = NWvR6438Eqt;
			double_2 = o12R6op5cag;
			double_3 = P4ZR6kL04Re;
		}
		else
		{
			double_0 = 0.0;
			double_1 = 0.0;
			double_2 = 100.0;
			double_3 = 100.0;
		}
		void rfTiBPlXoOm(double num, double num2)
		{
			if (!double.IsNaN(num) && !double.IsInfinity(num) && !double.IsNaN(num2) && !double.IsInfinity(num2))
			{
				if (num < gt3R6ENFDj5)
				{
					gt3R6ENFDj5 = num;
				}
				if (!(num2 >= NWvR6438Eqt))
				{
					NWvR6438Eqt = num2;
				}
				if (num > o12R6op5cag)
				{
					o12R6op5cag = num;
				}
				if (num2 > P4ZR6kL04Re)
				{
					P4ZR6kL04Re = num2;
				}
			}
		}
	}

	private static void lshiBcq0v5x(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, double double_3, string string_0, double double_4)
	{
		mongDonShopScene_0.Primitives.Add(new MongDonShopPrimitive
		{
			Kind = MongDonShopPrimKind.Line,
			Layer = string_0,
			X1 = double_0,
			Y1 = double_1,
			X2 = double_2,
			Y2 = double_3,
			IsSymbol = true,
			StrokeThickness = double_4
		});
	}

	private static void e4DiBTEmAJO(MongDonShopScene mongDonShopScene_0, List<(double, double)> list_0, bool bool_0, string string_0, double double_0)
	{
		mongDonShopScene_0.Primitives.Add(new MongDonShopPrimitive
		{
			Kind = MongDonShopPrimKind.Polyline,
			Layer = string_0,
			Closed = bool_0,
			IsSymbol = true,
			StrokeThickness = double_0,
			Points = list_0
		});
	}

	private static void uw9iB3Hx6Go(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, string string_0, double double_2, string string_1, int int_0, double double_3 = 0.0, bool bool_0 = false)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			mongDonShopScene_0.Primitives.Add(new MongDonShopPrimitive
			{
				Kind = MongDonShopPrimKind.Text,
				Layer = string_1,
				X1 = double_0,
				Y1 = double_1,
				Text = string_0,
				TextHeight = double_2,
				Justify = int_0,
				RotationDeg = double_3,
				Underline = bool_0,
				IsSymbol = true
			});
		}
	}

	internal static bool Dsl4BcQnhB1QT1lala28()
	{
		return RXONMGQnGff8e8EDdQnI == null;
	}
}

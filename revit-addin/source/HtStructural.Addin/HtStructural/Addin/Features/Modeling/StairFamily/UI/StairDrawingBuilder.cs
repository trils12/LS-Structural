using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal static class StairDrawingBuilder
{
	private static object xdjvtKrHkCMKLmqCFlGJ;

	public static Stair2DDrawingResult t3XcabZDw6l(StairLayout stairLayout_0, double double_0 = 420.0, double double_1 = 297.0, double double_2 = 20.0, double double_3 = 10.0, double double_4 = 10.0, double double_5 = 10.0, bool bool_0 = true, string string_0 = null)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ede: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_13de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1507: Unknown result type (might be due to invalid IL or missing references)
		//IL_150c: Unknown result type (might be due to invalid IL or missing references)
		//IL_151a: Unknown result type (might be due to invalid IL or missing references)
		//IL_151f: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1404: Unknown result type (might be due to invalid IL or missing references)
		//IL_1409: Unknown result type (might be due to invalid IL or missing references)
		//IL_141c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1421: Unknown result type (might be due to invalid IL or missing references)
		//IL_1430: Unknown result type (might be due to invalid IL or missing references)
		//IL_1435: Unknown result type (might be due to invalid IL or missing references)
		//IL_1478: Unknown result type (might be due to invalid IL or missing references)
		//IL_147d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1496: Unknown result type (might be due to invalid IL or missing references)
		//IL_149b: Unknown result type (might be due to invalid IL or missing references)
		//IL_14aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_14af: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1601: Unknown result type (might be due to invalid IL or missing references)
		//IL_1615: Unknown result type (might be due to invalid IL or missing references)
		//IL_161a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1641: Unknown result type (might be due to invalid IL or missing references)
		//IL_164d: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1705: Unknown result type (might be due to invalid IL or missing references)
		//IL_170a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1731: Unknown result type (might be due to invalid IL or missing references)
		//IL_173d: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1207: Unknown result type (might be due to invalid IL or missing references)
		//IL_121e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1223: Unknown result type (might be due to invalid IL or missing references)
		//IL_124d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1259: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_08df: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_0931: Unknown result type (might be due to invalid IL or missing references)
		//IL_0954: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0add: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fea: Unknown result type (might be due to invalid IL or missing references)
		//IL_103b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1040: Unknown result type (might be due to invalid IL or missing references)
		//IL_1059: Unknown result type (might be due to invalid IL or missing references)
		//IL_105e: Unknown result type (might be due to invalid IL or missing references)
		//IL_107f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1096: Unknown result type (might be due to invalid IL or missing references)
		//IL_109b: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_1282: Unknown result type (might be due to invalid IL or missing references)
		//IL_1287: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_1309: Unknown result type (might be due to invalid IL or missing references)
		//IL_130e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1335: Unknown result type (might be due to invalid IL or missing references)
		//IL_134c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1351: Unknown result type (might be due to invalid IL or missing references)
		//IL_137e: Unknown result type (might be due to invalid IL or missing references)
		//IL_138a: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5d: Unknown result type (might be due to invalid IL or missing references)
		if (stairLayout_0 == null)
		{
			stairLayout_0 = new StairLayout();
		}
		Stair2DRebarConfig stair2DRebarConfig = stairLayout_0.Rebar2D ?? new Stair2DRebarConfig();
		int num = Math.Max(5, (stair2DRebarConfig.SectionScale <= 0) ? 25 : stair2DRebarConfig.SectionScale);
		int num2 = Math.Max(5, (stair2DRebarConfig.PlanScale <= 0) ? 50 : stair2DRebarConfig.PlanScale);
		double num3 = num;
		double outerWidthMm = Math.Max(297.0, double_0) * num3;
		double outerHeightMm = Math.Max(210.0, double_1) * num3;
		Stair2DDrawingResult vn0f4JcztE4H64RSLZQ3 = new Stair2DDrawingResult
		{
			BaseScale = num,
			OuterWidthMm = outerWidthMm,
			OuterHeightMm = outerHeightMm
		};
		List<StairSectionData> list = StairSectionBuilder.BkMcq1dCxeS(stairLayout_0);
		StairRebarLayoutBuilder.sOmcaUvnjme(stairLayout_0, list, out var list_);
		vn0f4JcztE4H64RSLZQ3.Sections = list;
		vn0f4JcztE4H64RSLZQ3.ScheduleRows = list_;
		vn0f4JcztE4H64RSLZQ3.TotalWeightKg = Math.Round(list_.Sum((StairRebarScheduleRow r) => r.TotalWeightKg), 2);
		if (!string.IsNullOrWhiteSpace(string_0) && !string.Equals(string_0, "SHEET", StringComparison.OrdinalIgnoreCase))
		{
			Stair2DDrawingResult vn0f4JcztE4H64RSLZQ4 = j7IcaBCEHIN(vn0f4JcztE4H64RSLZQ3);
			Rect rect_ = Rect.Empty;
			string text = string_0.Trim().ToUpperInvariant();
			if (text == "PLAN")
			{
				rect_ = m9EcawdJcd7(vn0f4JcztE4H64RSLZQ4, stairLayout_0, stair2DRebarConfig, 0.0, 0.0, num3, num2);
			}
			else if (text == "DCN")
			{
				rect_ = CSgcauodxxy(vn0f4JcztE4H64RSLZQ4, stairLayout_0, stair2DRebarConfig, 0.0, 0.0, num3);
			}
			else if (text.StartsWith("MC_", StringComparison.OrdinalIgnoreCase))
			{
				int uULhilWiO8s = 1;
				int.TryParse(text.Substring(3), NumberStyles.Integer, CultureInfo.InvariantCulture, out uULhilWiO8s);
				StairSectionData stairSectionData2 = list.FirstOrDefault((StairSectionData s) => s.SectionIndex == uULhilWiO8s) ?? ((list.Count <= 0) ? null : list[Math.Max(0, Math.Min(list.Count - 1, uULhilWiO8s - 1))]);
				if (stairSectionData2 != null)
				{
					rect_ = TyxcaSZDw5A(vn0f4JcztE4H64RSLZQ4, stairSectionData2, stair2DRebarConfig, 0.0, 0.0, num3);
				}
			}
			if (!rect_.IsEmpty && rect_.Width > 10.0 && rect_.Height > 10.0)
			{
				double num4 = 16.0 * num3;
				vn0f4JcztE4H64RSLZQ3.OuterWidthMm = Math.Round(rect_.Width + 2.0 * num4);
				vn0f4JcztE4H64RSLZQ3.OuterHeightMm = Math.Round(rect_.Height + 2.0 * num4);
				double num5 = num4 - rect_.Left;
				double num6 = vn0f4JcztE4H64RSLZQ3.OuterHeightMm - num4 - rect_.Bottom;
				Rect boundsMm = KtycaG3lhLA(vn0f4JcztE4H64RSLZQ3, vn0f4JcztE4H64RSLZQ4, rect_, num4, vn0f4JcztE4H64RSLZQ3.OuterHeightMm - num4, 0.0, 0.0);
				vn0f4JcztE4H64RSLZQ3.BlockHandles.Add(new DrawingBlockFrame
				{
					BlockKey = text,
					DisplayTitle = text,
					BoundsMm = boundsMm,
					OriginScene = new Point(num5, num6),
					LinearScale = ((!(text == "PLAN")) ? 1.0 : ((double)num2 / Math.Max(1.0, num3)))
				});
				double num7 = Math.Max(18.0, 2.2 * num3);
				double double_6 = Math.Max(2.0 * num3, boundsMm.Left - num7);
				double double_7 = Math.Max(2.0 * num3, boundsMm.Top - num7);
				double double_8 = Math.Min(vn0f4JcztE4H64RSLZQ3.OuterWidthMm - 2.0 * num3, boundsMm.Right + num7);
				double double_9 = Math.Min(vn0f4JcztE4H64RSLZQ3.OuterHeightMm - 2.0 * num3, boundsMm.Bottom + num7);
				IwLcavBRk3I(vn0f4JcztE4H64RSLZQ3.Scene, double_6, double_7, double_8, double_9);
				return vn0f4JcztE4H64RSLZQ3;
			}
		}
		Stair2DDrawingResult vn0f4JcztE4H64RSLZQ5 = null;
		Rect rect_2 = Rect.Empty;
		if (stair2DRebarConfig.ShowPlanView)
		{
			vn0f4JcztE4H64RSLZQ5 = j7IcaBCEHIN(vn0f4JcztE4H64RSLZQ3);
			rect_2 = m9EcawdJcd7(vn0f4JcztE4H64RSLZQ5, stairLayout_0, stair2DRebarConfig, 0.0, 0.0, num3, num2);
		}
		Stair2DDrawingResult vn0f4JcztE4H64RSLZQ6 = null;
		Rect rect_3 = Rect.Empty;
		if (stair2DRebarConfig.ShowBeamSection)
		{
			vn0f4JcztE4H64RSLZQ6 = j7IcaBCEHIN(vn0f4JcztE4H64RSLZQ3);
			rect_3 = CSgcauodxxy(vn0f4JcztE4H64RSLZQ6, stairLayout_0, stair2DRebarConfig, 0.0, 0.0, num3);
		}
		List<Stair2DDrawingResult> list2 = new List<Stair2DDrawingResult>();
		List<Rect> list3 = new List<Rect>();
		for (int num8 = 0; num8 < list.Count; num8++)
		{
			Stair2DDrawingResult vn0f4JcztE4H64RSLZQ7 = j7IcaBCEHIN(vn0f4JcztE4H64RSLZQ3);
			Rect item = TyxcaSZDw5A(vn0f4JcztE4H64RSLZQ7, list[num8], stair2DRebarConfig, 0.0, 0.0, num3);
			list2.Add(vn0f4JcztE4H64RSLZQ7);
			list3.Add(item);
		}
		Stair2DDrawingResult vn0f4JcztE4H64RSLZQ8 = null;
		Rect rect_4 = Rect.Empty;
		if (stair2DRebarConfig.ShowScheduleTable && list_.Count > 0)
		{
			vn0f4JcztE4H64RSLZQ8 = j7IcaBCEHIN(vn0f4JcztE4H64RSLZQ3);
			rect_4 = n3ocKs2cnu7(vn0f4JcztE4H64RSLZQ8, stair2DRebarConfig, list_, 0.0, 0.0, num3);
		}
		double num9 = 12.0 * num3;
		double num10 = 10.0 * num3;
		double num11 = 0.0;
		double num12 = 0.0;
		if (vn0f4JcztE4H64RSLZQ5 != null)
		{
			num11 = Math.Max(num11, rect_2.Width);
			num12 += rect_2.Height;
		}
		if (vn0f4JcztE4H64RSLZQ6 != null)
		{
			num11 = Math.Max(num11, rect_3.Width);
			if (!(num12 <= 0.0))
			{
				num12 += num10;
			}
			num12 += rect_3.Height;
		}
		double num13 = 0.0;
		double num14 = 0.0;
		Rect val;
		if (list3.Count != 1)
		{
			if (list3.Count != 2)
			{
				if (list3.Count != 3)
				{
					if (list3.Count >= 4)
					{
						for (int num15 = 0; num15 < list3.Count; num15 += 2)
						{
							val = list3[num15];
							double num16 = val.Width;
							val = list3[num15];
							double num17 = val.Height;
							if (num15 + 1 < list3.Count)
							{
								double num18 = num16;
								double num19 = num9 * 0.8;
								val = list3[num15 + 1];
								num16 = num18 + (num19 + val.Width);
								double val2 = num17;
								val = list3[num15 + 1];
								num17 = Math.Max(val2, val.Height);
							}
							num13 = Math.Max(num13, num16);
							if (num15 > 0)
							{
								num14 += num10;
							}
							num14 += num17;
						}
					}
				}
				else
				{
					val = list3[0];
					double num20 = val.Width + num9 * 0.8;
					val = list3[2];
					double val3 = num20 + val.Width;
					val = list3[0];
					double height = val.Height;
					val = list3[2];
					double num21 = Math.Max(height, val.Height);
					val = list3[1];
					num13 = Math.Max(val3, val.Width);
					double num22 = num21 + num10;
					val = list3[1];
					num14 = num22 + val.Height;
				}
			}
			else
			{
				val = list3[0];
				double width = val.Width;
				val = list3[1];
				num13 = Math.Max(width, val.Width);
				val = list3[0];
				double num23 = val.Height + num10;
				val = list3[1];
				num14 = num23 + val.Height;
			}
		}
		else
		{
			val = list3[0];
			num13 = val.Width;
			val = list3[0];
			num14 = val.Height;
		}
		double num24 = ((vn0f4JcztE4H64RSLZQ8 == null) ? 0.0 : rect_4.Width);
		if (vn0f4JcztE4H64RSLZQ8 != null)
		{
			_ = rect_4.Height;
		}
		double num25 = num3;
		double num26 = Math.Round(Math.Max(297.0, double_0) * num25);
		double num27 = Math.Round(Math.Max(210.0, double_1) * num25);
		vn0f4JcztE4H64RSLZQ3.BaseScale = num;
		vn0f4JcztE4H64RSLZQ3.OuterWidthMm = num26;
		vn0f4JcztE4H64RSLZQ3.OuterHeightMm = num27;
		if (bool_0)
		{
			hsXcahoiukO(vn0f4JcztE4H64RSLZQ3.Scene, num26, num27, num25);
		}
		double num28 = Math.Max(5.0, double_2) * num25;
		double num29 = Math.Max(5.0, double_3) * num25;
		double num30 = Math.Max(num28 + 100.0 * num25, num26 - Math.Max(5.0, double_4) * num25);
		double num31 = Math.Max(num29 + 80.0 * num25, num27 - Math.Max(5.0, double_5) * num25);
		double num32 = num31 - 5.0 * num25;
		double num33 = num28 + 5.0 * num3;
		double num34 = num32;
		if (vn0f4JcztE4H64RSLZQ5 != null)
		{
			StairPlanPoint blockOffset = stair2DRebarConfig.GetBlockOffset("PLAN");
			double num35 = num33 - rect_2.Left + blockOffset.X;
			double num36 = num34 - rect_2.Bottom + blockOffset.Y;
			Rect boundsMm2 = KtycaG3lhLA(vn0f4JcztE4H64RSLZQ3, vn0f4JcztE4H64RSLZQ5, rect_2, num33, num34, blockOffset.X, blockOffset.Y);
			vn0f4JcztE4H64RSLZQ3.BlockHandles.Add(new DrawingBlockFrame
			{
				BlockKey = "PLAN",
				DisplayTitle = "Mặt bằng cầu thang",
				BoundsMm = boundsMm2,
				OriginScene = new Point(num35, num36),
				LinearScale = (double)num2 / Math.Max(1.0, num3)
			});
			num34 = num34 - rect_2.Height - num10;
		}
		if (vn0f4JcztE4H64RSLZQ6 != null)
		{
			StairPlanPoint blockOffset2 = stair2DRebarConfig.GetBlockOffset("DCN");
			double num37 = num33 + Math.Max(0.0, (num11 - rect_3.Width) * 0.15);
			double num38 = num37 - rect_3.Left + blockOffset2.X;
			double num39 = num34 - rect_3.Bottom + blockOffset2.Y;
			Rect boundsMm3 = KtycaG3lhLA(vn0f4JcztE4H64RSLZQ3, vn0f4JcztE4H64RSLZQ6, rect_3, num37, num34, blockOffset2.X, blockOffset2.Y);
			vn0f4JcztE4H64RSLZQ3.BlockHandles.Add(new DrawingBlockFrame
			{
				BlockKey = "DCN",
				DisplayTitle = "Mặt cắt " + stair2DRebarConfig.BeamName,
				BoundsMm = boundsMm3,
				OriginScene = new Point(num38, num39),
				LinearScale = 1.0
			});
		}
		double num40 = ((vn0f4JcztE4H64RSLZQ8 != null) ? (num30 - num24 - 4.0 * num3) : num30);
		if (vn0f4JcztE4H64RSLZQ8 != null)
		{
			StairPlanPoint blockOffset3 = stair2DRebarConfig.GetBlockOffset("BOM");
			double num41 = num40 - rect_4.Left + blockOffset3.X;
			double num42 = num31 - 4.0 * num3 - rect_4.Bottom + blockOffset3.Y;
			Rect boundsMm4 = KtycaG3lhLA(vn0f4JcztE4H64RSLZQ3, vn0f4JcztE4H64RSLZQ8, rect_4, num40, num31 - 4.0 * num3, blockOffset3.X, blockOffset3.Y);
			vn0f4JcztE4H64RSLZQ3.BlockHandles.Add(new DrawingBlockFrame
			{
				BlockKey = "BOM",
				DisplayTitle = "Bảng thống kê cốt thép",
				BoundsMm = boundsMm4,
				OriginScene = new Point(num41, num42),
				LinearScale = 1.0
			});
		}
		double num43 = num33 + ((num11 <= 0.0) ? 0.0 : (num11 + num9));
		double num44 = ((vn0f4JcztE4H64RSLZQ8 == null) ? (num30 - 5.0 * num3) : (num40 - num9));
		double num45 = num43 + Math.Max(0.0, (num44 - num43 - num13) * 0.5);
		double num46 = num31 - 5.0 * num3 - (num29 + 5.0 * num3);
		double num47 = num32 - Math.Max(0.0, (num46 - num14) * 0.3);
		if (list2.Count != 1)
		{
			if (list2.Count != 2)
			{
				if (list2.Count != 3)
				{
					if (list2.Count >= 4)
					{
						double num48 = num47;
						for (int num49 = 0; num49 < list2.Count; num49 += 2)
						{
							string blockKey = $"MC_{list[num49].SectionIndex}";
							StairPlanPoint blockOffset4 = stair2DRebarConfig.GetBlockOffset(blockKey);
							val = list3[num49];
							double num50 = num45 - val.Left + blockOffset4.X;
							double num51 = num48;
							val = list3[num49];
							double num52 = num51 - val.Bottom + blockOffset4.Y;
							Rect boundsMm5 = KtycaG3lhLA(vn0f4JcztE4H64RSLZQ3, list2[num49], list3[num49], num45, num48, blockOffset4.X, blockOffset4.Y);
							vn0f4JcztE4H64RSLZQ3.BlockHandles.Add(new DrawingBlockFrame
							{
								BlockKey = blockKey,
								DisplayTitle = list[num49].SectionTitle,
								BoundsMm = boundsMm5,
								OriginScene = new Point(num50, num52),
								LinearScale = 1.0
							});
							val = list3[num49];
							double num53 = val.Height;
							if (num49 + 1 < list2.Count)
							{
								val = list3[num49];
								double num54 = num45 + val.Width + num9 * 0.8;
								string blockKey2 = $"MC_{list[num49 + 1].SectionIndex}";
								StairPlanPoint blockOffset5 = stair2DRebarConfig.GetBlockOffset(blockKey2);
								val = list3[num49 + 1];
								double num55 = num54 - val.Left + blockOffset5.X;
								double num56 = num48;
								val = list3[num49 + 1];
								double num57 = num56 - val.Bottom + blockOffset5.Y;
								Rect boundsMm6 = KtycaG3lhLA(vn0f4JcztE4H64RSLZQ3, list2[num49 + 1], list3[num49 + 1], num54, num48, blockOffset5.X, blockOffset5.Y);
								vn0f4JcztE4H64RSLZQ3.BlockHandles.Add(new DrawingBlockFrame
								{
									BlockKey = blockKey2,
									DisplayTitle = list[num49 + 1].SectionTitle,
									BoundsMm = boundsMm6,
									OriginScene = new Point(num55, num57),
									LinearScale = 1.0
								});
								double val4 = num53;
								val = list3[num49 + 1];
								num53 = Math.Max(val4, val.Height);
							}
							num48 = num48 - num53 - num10;
						}
					}
				}
				else
				{
					string blockKey3 = $"MC_{list[0].SectionIndex}";
					StairPlanPoint blockOffset6 = stair2DRebarConfig.GetBlockOffset(blockKey3);
					val = list3[0];
					double num58 = num45 - val.Left + blockOffset6.X;
					val = list3[0];
					double num59 = num47 - val.Bottom + blockOffset6.Y;
					Rect boundsMm7 = KtycaG3lhLA(vn0f4JcztE4H64RSLZQ3, list2[0], list3[0], num45, num47, blockOffset6.X, blockOffset6.Y);
					vn0f4JcztE4H64RSLZQ3.BlockHandles.Add(new DrawingBlockFrame
					{
						BlockKey = blockKey3,
						DisplayTitle = list[0].SectionTitle,
						BoundsMm = boundsMm7,
						OriginScene = new Point(num58, num59),
						LinearScale = 1.0
					});
					val = list3[0];
					double num60 = num45 + val.Width + num9 * 0.8;
					string blockKey4 = $"MC_{list[2].SectionIndex}";
					StairPlanPoint blockOffset7 = stair2DRebarConfig.GetBlockOffset(blockKey4);
					val = list3[2];
					double num61 = num60 - val.Left + blockOffset7.X;
					val = list3[2];
					double num62 = num47 - val.Bottom + blockOffset7.Y;
					Rect boundsMm8 = KtycaG3lhLA(vn0f4JcztE4H64RSLZQ3, list2[2], list3[2], num60, num47, blockOffset7.X, blockOffset7.Y);
					vn0f4JcztE4H64RSLZQ3.BlockHandles.Add(new DrawingBlockFrame
					{
						BlockKey = blockKey4,
						DisplayTitle = list[2].SectionTitle,
						BoundsMm = boundsMm8,
						OriginScene = new Point(num61, num62),
						LinearScale = 1.0
					});
					val = list3[0];
					double height2 = val.Height;
					val = list3[2];
					double num63 = Math.Max(height2, val.Height);
					double num64 = num47 - num63 - num10;
					string blockKey5 = $"MC_{list[1].SectionIndex}";
					StairPlanPoint blockOffset8 = stair2DRebarConfig.GetBlockOffset(blockKey5);
					val = list3[1];
					double num65 = num45 - val.Left + blockOffset8.X;
					val = list3[1];
					double num66 = num64 - val.Bottom + blockOffset8.Y;
					Rect boundsMm9 = KtycaG3lhLA(vn0f4JcztE4H64RSLZQ3, list2[1], list3[1], num45, num64, blockOffset8.X, blockOffset8.Y);
					vn0f4JcztE4H64RSLZQ3.BlockHandles.Add(new DrawingBlockFrame
					{
						BlockKey = blockKey5,
						DisplayTitle = list[1].SectionTitle,
						BoundsMm = boundsMm9,
						OriginScene = new Point(num65, num66),
						LinearScale = 1.0
					});
				}
			}
			else
			{
				string blockKey6 = $"MC_{list[0].SectionIndex}";
				StairPlanPoint blockOffset9 = stair2DRebarConfig.GetBlockOffset(blockKey6);
				val = list3[0];
				double num67 = num45 - val.Left + blockOffset9.X;
				val = list3[0];
				double num68 = num47 - val.Bottom + blockOffset9.Y;
				Rect boundsMm10 = KtycaG3lhLA(vn0f4JcztE4H64RSLZQ3, list2[0], list3[0], num45, num47, blockOffset9.X, blockOffset9.Y);
				vn0f4JcztE4H64RSLZQ3.BlockHandles.Add(new DrawingBlockFrame
				{
					BlockKey = blockKey6,
					DisplayTitle = list[0].SectionTitle,
					BoundsMm = boundsMm10,
					OriginScene = new Point(num67, num68),
					LinearScale = 1.0
				});
				val = list3[0];
				double num69 = num47 - val.Height - num10;
				string blockKey7 = $"MC_{list[1].SectionIndex}";
				StairPlanPoint blockOffset10 = stair2DRebarConfig.GetBlockOffset(blockKey7);
				val = list3[1];
				double num70 = num45 - val.Left + blockOffset10.X;
				val = list3[1];
				double num71 = num69 - val.Bottom + blockOffset10.Y;
				Rect boundsMm11 = KtycaG3lhLA(vn0f4JcztE4H64RSLZQ3, list2[1], list3[1], num45, num69, blockOffset10.X, blockOffset10.Y);
				vn0f4JcztE4H64RSLZQ3.BlockHandles.Add(new DrawingBlockFrame
				{
					BlockKey = blockKey7,
					DisplayTitle = list[1].SectionTitle,
					BoundsMm = boundsMm11,
					OriginScene = new Point(num70, num71),
					LinearScale = 1.0
				});
			}
		}
		else
		{
			string blockKey8 = $"MC_{list[0].SectionIndex}";
			StairPlanPoint blockOffset11 = stair2DRebarConfig.GetBlockOffset(blockKey8);
			val = list3[0];
			double num72 = num45 - val.Left + blockOffset11.X;
			val = list3[0];
			double num73 = num47 - val.Bottom + blockOffset11.Y;
			Rect boundsMm12 = KtycaG3lhLA(vn0f4JcztE4H64RSLZQ3, list2[0], list3[0], num45, num47, blockOffset11.X, blockOffset11.Y);
			vn0f4JcztE4H64RSLZQ3.BlockHandles.Add(new DrawingBlockFrame
			{
				BlockKey = blockKey8,
				DisplayTitle = list[0].SectionTitle,
				BoundsMm = boundsMm12,
				OriginScene = new Point(num72, num73),
				LinearScale = 1.0
			});
		}
		Rect val5 = Rect.Empty;
		DrawingBlockFrame cMh7dkctSC5QkWpAI127 = null;
		foreach (DrawingBlockFrame blockHandle in vn0f4JcztE4H64RSLZQ3.BlockHandles)
		{
			if (blockHandle == null)
			{
				continue;
			}
			val = blockHandle.BoundsMm;
			if (!val.IsEmpty)
			{
				if (!string.Equals(blockHandle.BlockKey, "BOM", StringComparison.OrdinalIgnoreCase))
				{
					val5 = ((!val5.IsEmpty) ? Rect.Union(val5, blockHandle.BoundsMm) : blockHandle.BoundsMm);
				}
				else
				{
					cMh7dkctSC5QkWpAI127 = blockHandle;
				}
			}
		}
		if (!val5.IsEmpty && val5.Width > 10.0 && val5.Height > 10.0)
		{
			double num74 = Math.Max(18.0, 2.2 * num3);
			double double_10 = Math.Max(num28 + 1.2 * num25, val5.Left - num74);
			double double_11 = Math.Max(num29 + 1.2 * num25, val5.Top - num74);
			double val6;
			if (cMh7dkctSC5QkWpAI127 != null)
			{
				val = cMh7dkctSC5QkWpAI127.BoundsMm;
				val6 = val.Left - 1.5 * num3;
			}
			else
			{
				val6 = num30 - 1.2 * num25;
			}
			double double_12 = Math.Min(val6, val5.Right + num74);
			double double_13 = Math.Min(num31 - 1.2 * num25, val5.Bottom + num74);
			IwLcavBRk3I(vn0f4JcztE4H64RSLZQ3.Scene, double_10, double_11, double_12, double_13);
		}
		return vn0f4JcztE4H64RSLZQ3;
	}

	private static void IwLcavBRk3I(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (drawingScene_0 != null && !(double_2 <= double_0) && !(double_3 <= double_1))
		{
			drawingScene_0.Polys.Add(new ScenePolyline
			{
				Layer = "HT_net manh",
				JSxsmINC5fp = "DASHED",
				kjdsmf7ri0R = true,
				Symbol = true,
				gl8sm2foyLO = new List<Point>
				{
					new Point(double_0, double_1),
					new Point(double_2, double_1),
					new Point(double_2, double_3),
					new Point(double_0, double_3)
				}
			});
		}
	}

	private static Stair2DDrawingResult j7IcaBCEHIN(Stair2DDrawingResult stair2DDrawingResult_0)
	{
		return new Stair2DDrawingResult
		{
			BaseScale = stair2DDrawingResult_0.BaseScale,
			Sections = stair2DDrawingResult_0.Sections,
			ScheduleRows = stair2DDrawingResult_0.ScheduleRows,
			TotalWeightKg = stair2DDrawingResult_0.TotalWeightKg
		};
	}

	private static Rect KtycaG3lhLA(Stair2DDrawingResult stair2DDrawingResult_0, Stair2DDrawingResult stair2DDrawingResult_1, Rect rect_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0856: Unknown result type (might be due to invalid IL or missing references)
		//IL_085b: Unknown result type (might be due to invalid IL or missing references)
		//IL_086d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0872: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08df: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_091d: Unknown result type (might be due to invalid IL or missing references)
		//IL_092d: Unknown result type (might be due to invalid IL or missing references)
		//IL_093a: Unknown result type (might be due to invalid IL or missing references)
		//IL_093f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0951: Unknown result type (might be due to invalid IL or missing references)
		//IL_0956: Unknown result type (might be due to invalid IL or missing references)
		//IL_0968: Unknown result type (might be due to invalid IL or missing references)
		//IL_096d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_097d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f76: Unknown result type (might be due to invalid IL or missing references)
		double dx = double_0 - rect_0.Left + double_2;
		double dy = double_1 - rect_0.Bottom + double_3;
		DrawingScene scene = stair2DDrawingResult_1.Scene;
		DrawingScene scene2 = stair2DDrawingResult_0.Scene;
		foreach (SceneLine line in scene.Lines)
		{
			scene2.Lines.Add(new SceneLine
			{
				X1 = line.X1 + dx,
				Y1 = line.Y1 + dy,
				X2 = line.X2 + dx,
				Y2 = line.Y2 + dy,
				Layer = line.Layer,
				fswsmQdDQEI = line.fswsmQdDQEI,
				Symbol = line.Symbol,
				PLesm6YV1ye = line.PLesm6YV1ye
			});
		}
		foreach (ScenePolyline poly in scene.Polys)
		{
			scene2.Polys.Add(new ScenePolyline
			{
				gl8sm2foyLO = ((IEnumerable<Point>)poly.gl8sm2foyLO).Select((Func<Point, Point>)((Point p) =>
				{
					//IL_001c: Unknown result type (might be due to invalid IL or missing references)
					return new Point(p.X + dx, p.Y + dy);
				})).ToList(),
				kjdsmf7ri0R = poly.kjdsmf7ri0R,
				PeIsmy7IOYS = ((poly.PeIsmy7IOYS == null) ? null : new List<KeyValuePair<int, double>>(poly.PeIsmy7IOYS)),
				Layer = poly.Layer,
				JSxsmINC5fp = poly.JSxsmINC5fp,
				Fill = poly.Fill,
				Symbol = poly.Symbol,
				uVismWraRWF = poly.uVismWraRWF
			});
		}
		foreach (SceneCircle circle in scene.Circles)
		{
			scene2.Circles.Add(new SceneCircle
			{
				CX = circle.CX + dx,
				CY = circle.CY + dy,
				R = circle.R,
				Fill = circle.Fill,
				Layer = circle.Layer,
				Symbol = circle.Symbol,
				DcPsm7lB4LY = circle.DcPsm7lB4LY
			});
		}
		foreach (SceneText text in scene.Texts)
		{
			scene2.Texts.Add(new SceneText
			{
				X = text.X + dx,
				Y = text.Y + dy,
				Text = text.Text,
				Height = text.Height,
				Layer = text.Layer,
				Align = text.Align,
				omusmaMeFcL = text.omusmaMeFcL,
				Underline = text.Underline,
				IbssmKhcXGS = text.IbssmKhcXGS
			});
		}
		foreach (SceneDimension dim in scene.Dims)
		{
			bool flag = string.Equals(dim.Orientation, "A", StringComparison.OrdinalIgnoreCase);
			bool flag2 = string.Equals(dim.Orientation, "V", StringComparison.OrdinalIgnoreCase);
			scene2.Dims.Add(new SceneDimension
			{
				X1 = dim.X1 + dx,
				Y1 = dim.Y1 + dy,
				X2 = dim.X2 + dx,
				Y2 = dim.Y2 + dy,
				N0AsmoeEyRh = ((!flag) ? (flag2 ? (dim.N0AsmoeEyRh + dx) : (dim.N0AsmoeEyRh + dy)) : dim.N0AsmoeEyRh),
				Orientation = dim.Orientation,
				Layer = dim.Layer,
				XYSsmklBOOc = dim.XYSsmklBOOc,
				Text = dim.Text
			});
		}
		foreach (SceneLeader leader in scene.Leaders)
		{
			scene2.Leaders.Add(new SceneLeader
			{
				gY6smd5Z7uL = ((IEnumerable<Point>)leader.gY6smd5Z7uL).Select((Func<Point, Point>)((Point p) =>
				{
					//IL_001c: Unknown result type (might be due to invalid IL or missing references)
					return new Point(p.X + dx, p.Y + dy);
				})).ToList(),
				Layer = leader.Layer,
				zvmsmpKLeg6 = leader.zvmsmpKLeg6
			});
		}
		foreach (CadBlockInsertData cadBlock in stair2DDrawingResult_1.CadBlocks)
		{
			stair2DDrawingResult_0.CadBlocks.Add(new CadBlockInsertData
			{
				BlockName = cadBlock.BlockName,
				X = cadBlock.X + dx,
				Y = cadBlock.Y + dy,
				Scale = cadBlock.Scale,
				RotationDeg = cadBlock.RotationDeg,
				Layer = cadBlock.Layer,
				Attributes = ((cadBlock.Attributes != null) ? new Dictionary<string, string>(cadBlock.Attributes, StringComparer.Ordinal) : new Dictionary<string, string>(StringComparer.Ordinal))
			});
		}
		Point val;
		Rect hitBoundsMm;
		foreach (RebarTagPlacement tagHandle in stair2DDrawingResult_1.TagHandles)
		{
			List<RebarTagPlacement> tagHandles = stair2DDrawingResult_0.TagHandles;
			RebarTagPlacement rebarTagPlacement2 = new RebarTagPlacement
			{
				TagKey = tagHandle.TagKey,
				BlockKey = tagHandle.BlockKey,
				Mark = tagHandle.Mark,
				SpecText = tagHandle.SpecText,
				IsCustom = tagHandle.IsCustom,
				IsDotTag = tagHandle.IsDotTag,
				CircleOnRight = tagHandle.CircleOnRight
			};
			val = tagHandle.BlockOriginScene;
			double num = val.X + dx;
			val = tagHandle.BlockOriginScene;
			rebarTagPlacement2.BlockOriginScene = new Point(num, val.Y + dy);
			val = tagHandle.BaseShelfPointScene;
			double num2 = val.X + dx;
			val = tagHandle.BaseShelfPointScene;
			rebarTagPlacement2.BaseShelfPointScene = new Point(num2, val.Y + dy);
			val = tagHandle.CurrentShelfPointScene;
			double num3 = val.X + dx;
			val = tagHandle.CurrentShelfPointScene;
			rebarTagPlacement2.CurrentShelfPointScene = new Point(num3, val.Y + dy);
			rebarTagPlacement2.PickPointsScene = ((IEnumerable<Point>)tagHandle.PickPointsScene).Select((Func<Point, Point>)((Point p) =>
			{
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				return new Point(p.X + dx, p.Y + dy);
			})).ToList();
			hitBoundsMm = tagHandle.HitBoundsMm;
			double num4 = hitBoundsMm.Left + dx;
			hitBoundsMm = tagHandle.HitBoundsMm;
			double num5 = hitBoundsMm.Top + dy;
			hitBoundsMm = tagHandle.HitBoundsMm;
			double width = hitBoundsMm.Width;
			hitBoundsMm = tagHandle.HitBoundsMm;
			rebarTagPlacement2.HitBoundsMm = new Rect(num4, num5, width, hitBoundsMm.Height);
			tagHandles.Add(rebarTagPlacement2);
		}
		foreach (DimensionHandle dimHandle in stair2DDrawingResult_1.DimHandles)
		{
			List<DimensionHandle> dimHandles = stair2DDrawingResult_0.DimHandles;
			DimensionHandle dimensionHandle2 = new DimensionHandle
			{
				DimKey = dimHandle.DimKey,
				BlockKey = dimHandle.BlockKey,
				DisplayText = dimHandle.DisplayText,
				IsCustom = dimHandle.IsCustom,
				Orientation = dimHandle.Orientation,
				LinearScale = dimHandle.LinearScale
			};
			val = dimHandle.P1Scene;
			double num6 = val.X + dx;
			val = dimHandle.P1Scene;
			dimensionHandle2.P1Scene = new Point(num6, val.Y + dy);
			val = dimHandle.P2Scene;
			double num7 = val.X + dx;
			val = dimHandle.P2Scene;
			dimensionHandle2.P2Scene = new Point(num7, val.Y + dy);
			val = dimHandle.DimLineStartScene;
			double num8 = val.X + dx;
			val = dimHandle.DimLineStartScene;
			dimensionHandle2.DimLineStartScene = new Point(num8, val.Y + dy);
			val = dimHandle.DimLineEndScene;
			double num9 = val.X + dx;
			val = dimHandle.DimLineEndScene;
			dimensionHandle2.DimLineEndScene = new Point(num9, val.Y + dy);
			hitBoundsMm = dimHandle.HitBoundsMm;
			double num10 = hitBoundsMm.Left + dx;
			hitBoundsMm = dimHandle.HitBoundsMm;
			double num11 = hitBoundsMm.Top + dy;
			hitBoundsMm = dimHandle.HitBoundsMm;
			double width2 = hitBoundsMm.Width;
			hitBoundsMm = dimHandle.HitBoundsMm;
			dimensionHandle2.HitBoundsMm = new Rect(num10, num11, width2, hitBoundsMm.Height);
			dimHandles.Add(dimensionHandle2);
		}
		foreach (StairRebarTagAnchor rebarTarget in stair2DDrawingResult_1.RebarTargets)
		{
			List<StairRebarTagAnchor> rebarTargets = stair2DDrawingResult_0.RebarTargets;
			StairRebarTagAnchor stairRebarTagAnchor = new StairRebarTagAnchor
			{
				RebarKey = rebarTarget.RebarKey,
				BlockKey = rebarTarget.BlockKey,
				Mark = rebarTarget.Mark,
				SpecText = rebarTarget.SpecText,
				IsDot = rebarTarget.IsDot
			};
			val = rebarTarget.DotCenterScene;
			double num12 = val.X + dx;
			val = rebarTarget.DotCenterScene;
			stairRebarTagAnchor.DotCenterScene = new Point(num12, val.Y + dy);
			val = rebarTarget.SegStartScene;
			double num13 = val.X + dx;
			val = rebarTarget.SegStartScene;
			stairRebarTagAnchor.SegStartScene = new Point(num13, val.Y + dy);
			val = rebarTarget.SegEndScene;
			double num14 = val.X + dx;
			val = rebarTarget.SegEndScene;
			stairRebarTagAnchor.SegEndScene = new Point(num14, val.Y + dy);
			val = rebarTarget.BlockOriginScene;
			double num15 = val.X + dx;
			val = rebarTarget.BlockOriginScene;
			stairRebarTagAnchor.BlockOriginScene = new Point(num15, val.Y + dy);
			stairRebarTagAnchor.DefaultCircleOnRight = rebarTarget.DefaultCircleOnRight;
			rebarTargets.Add(stairRebarTagAnchor);
		}
		foreach (StairRebarDefinition selectableRebar in stair2DDrawingResult_1.SelectableRebars)
		{
			List<StairRebarDefinition> selectableRebars = stair2DDrawingResult_0.SelectableRebars;
			StairRebarDefinition stairRebarDefinition2 = new StairRebarDefinition
			{
				RebarKey = selectableRebar.RebarKey,
				BlockKey = selectableRebar.BlockKey,
				OverrideKey = selectableRebar.OverrideKey,
				Mark = selectableRebar.Mark,
				DiameterMm = selectableRebar.DiameterMm,
				SpacingMm = selectableRebar.SpacingMm,
				SpecText = selectableRebar.SpecText,
				Role = selectableRebar.Role,
				Note = selectableRebar.Note,
				IsDotGroup = selectableRebar.IsDotGroup,
				LayerSide = selectableRebar.LayerSide,
				SubLayerOrder = selectableRebar.SubLayerOrder,
				LandingZone = selectableRebar.LandingZone,
				LandingSlabWorldZMm = selectableRebar.LandingSlabWorldZMm
			};
			val = selectableRebar.BlockOriginScene;
			double num16 = val.X + dx;
			val = selectableRebar.BlockOriginScene;
			stairRebarDefinition2.BlockOriginScene = new Point(num16, val.Y + dy);
			stairRebarDefinition2.SectionTotalLenMm = selectableRebar.SectionTotalLenMm;
			stairRebarDefinition2.SectionRightToLeft = selectableRebar.SectionRightToLeft;
			stairRebarDefinition2.LocalPointsUz = ((selectableRebar.LocalPointsUz == null) ? new List<StairPlanPoint>() : selectableRebar.LocalPointsUz.Select((StairPlanPoint p) => new StairPlanPoint(p.X, p.Y)).ToList());
			stairRebarDefinition2.SnapElevationsZ = ((selectableRebar.SnapElevationsZ != null) ? new List<double>(selectableRebar.SnapElevationsZ) : new List<double>());
			stairRebarDefinition2.PointsScene = ((selectableRebar.PointsScene == null) ? new List<Point>() : ((IEnumerable<Point>)selectableRebar.PointsScene).Select((Func<Point, Point>)((Point p) =>
			{
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				return new Point(p.X + dx, p.Y + dy);
			})).ToList());
			stairRebarDefinition2.DotCentersScene = ((selectableRebar.DotCentersScene == null) ? new List<Point>() : ((IEnumerable<Point>)selectableRebar.DotCentersScene).Select((Func<Point, Point>)((Point p) =>
			{
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				return new Point(p.X + dx, p.Y + dy);
			})).ToList());
			stairRebarDefinition2.SegmentLengthsMm = ((selectableRebar.SegmentLengthsMm == null) ? new List<int>() : new List<int>(selectableRebar.SegmentLengthsMm));
			stairRebarDefinition2.TotalLengthMm = selectableRebar.TotalLengthMm;
			selectableRebars.Add(stairRebarDefinition2);
		}
		if (stair2DDrawingResult_1.ScheduleRowBoundsByMark != null && stair2DDrawingResult_1.ScheduleRowBoundsByMark.Count > 0)
		{
			foreach (KeyValuePair<int, Rect> item in stair2DDrawingResult_1.ScheduleRowBoundsByMark)
			{
				Rect value = item.Value;
				stair2DDrawingResult_0.ScheduleRowBoundsByMark[item.Key] = new Rect(value.Left + dx, value.Top + dy, value.Width, value.Height);
			}
		}
		foreach (PlanElementHandle planElementHandle in stair2DDrawingResult_1.PlanElementHandles)
		{
			List<PlanElementHandle> planElementHandles = stair2DDrawingResult_0.PlanElementHandles;
			PlanElementHandle planElementHandle2 = new PlanElementHandle
			{
				ElementKey = planElementHandle.ElementKey,
				DisplayTitle = planElementHandle.DisplayTitle,
				ConstrainAxis = planElementHandle.ConstrainAxis,
				PlanScaleRatio = planElementHandle.PlanScaleRatio
			};
			val = planElementHandle.SegStartScene;
			double num17 = val.X + dx;
			val = planElementHandle.SegStartScene;
			planElementHandle2.SegStartScene = new Point(num17, val.Y + dy);
			val = planElementHandle.SegEndScene;
			double num18 = val.X + dx;
			val = planElementHandle.SegEndScene;
			planElementHandle2.SegEndScene = new Point(num18, val.Y + dy);
			hitBoundsMm = planElementHandle.HitBoundsMm;
			double num19 = hitBoundsMm.Left + dx;
			hitBoundsMm = planElementHandle.HitBoundsMm;
			double num20 = hitBoundsMm.Top + dy;
			hitBoundsMm = planElementHandle.HitBoundsMm;
			double width3 = hitBoundsMm.Width;
			hitBoundsMm = planElementHandle.HitBoundsMm;
			planElementHandle2.HitBoundsMm = new Rect(num19, num20, width3, hitBoundsMm.Height);
			planElementHandles.Add(planElementHandle2);
		}
		return new Rect(rect_0.Left + dx, rect_0.Top + dy, rect_0.Width, rect_0.Height);
	}

	private static void hsXcahoiukO(DrawingScene drawingScene_0, double double_0, double double_1, double double_2)
	{
		lZ7cKcKsdRm(drawingScene_0, 0.0, 0.0, double_0, double_1, "HT_net khung", bool_0: true, bool_1: false);
		double num = 20.0 * double_2;
		double num2 = 10.0 * double_2;
		double num3 = double_0 - 10.0 * double_2;
		double num4 = double_1 - 10.0 * double_2;
		lZ7cKcKsdRm(drawingScene_0, num, num2, num3 - num, num4 - num2, "HT_net khung", bool_0: true, bool_1: false);
	}

	private static Rect m9EcawdJcd7(Stair2DDrawingResult stair2DDrawingResult_0, StairLayout stairLayout_0, Stair2DRebarConfig stair2DRebarConfig_0, double double_0, double double_1, double double_2, int int_0)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1992: Unknown result type (might be due to invalid IL or missing references)
		//IL_1997: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_32b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_32be: Unknown result type (might be due to invalid IL or missing references)
		//IL_32c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_261c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2621: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2678: Unknown result type (might be due to invalid IL or missing references)
		//IL_267d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2682: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0def: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1028: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d13: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d18: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_2207: Unknown result type (might be due to invalid IL or missing references)
		//IL_220c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2211: Unknown result type (might be due to invalid IL or missing references)
		//IL_2247: Unknown result type (might be due to invalid IL or missing references)
		//IL_224c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2251: Unknown result type (might be due to invalid IL or missing references)
		//IL_226f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2284: Unknown result type (might be due to invalid IL or missing references)
		//IL_2286: Unknown result type (might be due to invalid IL or missing references)
		//IL_2288: Unknown result type (might be due to invalid IL or missing references)
		//IL_22c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2323: Unknown result type (might be due to invalid IL or missing references)
		//IL_2328: Unknown result type (might be due to invalid IL or missing references)
		//IL_232d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2363: Unknown result type (might be due to invalid IL or missing references)
		//IL_2368: Unknown result type (might be due to invalid IL or missing references)
		//IL_236d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2389: Unknown result type (might be due to invalid IL or missing references)
		//IL_239e: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a11: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b07: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b48: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c86: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_295e: Unknown result type (might be due to invalid IL or missing references)
		//IL_29e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_29e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_29ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_3039: Unknown result type (might be due to invalid IL or missing references)
		//IL_3062: Unknown result type (might be due to invalid IL or missing references)
		//IL_307e: Unknown result type (might be due to invalid IL or missing references)
		//IL_30b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_136e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff0: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_282a: Unknown result type (might be due to invalid IL or missing references)
		//IL_282f: Unknown result type (might be due to invalid IL or missing references)
		//IL_286e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2873: Unknown result type (might be due to invalid IL or missing references)
		//IL_28b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_28b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_28f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_28fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_290b: Unknown result type (might be due to invalid IL or missing references)
		//IL_140b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1410: Unknown result type (might be due to invalid IL or missing references)
		//IL_152d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1532: Unknown result type (might be due to invalid IL or missing references)
		//IL_1650: Unknown result type (might be due to invalid IL or missing references)
		//IL_1655: Unknown result type (might be due to invalid IL or missing references)
		//IL_369d: Unknown result type (might be due to invalid IL or missing references)
		//IL_36ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_36e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3735: Unknown result type (might be due to invalid IL or missing references)
		//IL_3744: Unknown result type (might be due to invalid IL or missing references)
		//IL_377e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3822: Unknown result type (might be due to invalid IL or missing references)
		//IL_3831: Unknown result type (might be due to invalid IL or missing references)
		//IL_3878: Unknown result type (might be due to invalid IL or missing references)
		//IL_38d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_38e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_392a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_181b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1820: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c2e: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		double arkhiSXb81f = double_2 / Math.Max(1.0, int_0);
		double num = 1.85 * double_2;
		double height = 2.6 * double_2;
		double num2 = stairLayout_0.PlanRotationDeg * Math.PI / 180.0;
		double Pt6hiX2DAD3 = Math.Cos(num2);
		double qv1hi0tNEl1 = Math.Sin(num2);
		bool gbhhirvoKDU = stairLayout_0.PlanMirrored;
		Func<Point, Point> WWqhifinKO4 = (Point p) =>
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			double num73 = (gbhhirvoKDU ? (0.0 - p.X) : p.X);
			double y = p.Y;
			return new Point(num73 * Pt6hiX2DAD3 - y * qv1hi0tNEl1, num73 * qv1hi0tNEl1 + y * Pt6hiX2DAD3);
		};
		List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> list = StairFootprintHelper.nmgcFznFOfo(stairLayout_0);
		double Q4whiySX4Io = double.MaxValue;
		double sYphi8Mf6j1 = double.MaxValue;
		double maxX = double.MinValue;
		double maxY = double.MinValue;
		if (!stairLayout_0.HasImportedPlan || stairLayout_0.ImportedPlan == null)
		{
			foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item in list)
			{
				Point[] array = StairFootprintHelper.Corners(item);
				foreach (Point arg in array)
				{
					Point val = WWqhifinKO4(arg);
					Q4whiySX4Io = Math.Min(Q4whiySX4Io, val.X);
					sYphi8Mf6j1 = Math.Min(sYphi8Mf6j1, val.Y);
					maxX = Math.Max(maxX, val.X);
					maxY = Math.Max(maxY, val.Y);
				}
			}
		}
		else
		{
			stairLayout_0.ImportedPlan.GetBounds(out Q4whiySX4Io, out sYphi8Mf6j1, out maxX, out maxY);
		}
		if (!(Q4whiySX4Io <= maxX))
		{
			Q4whiySX4Io = 0.0;
			maxX = 1200.0;
			sYphi8Mf6j1 = 0.0;
			maxY = 3000.0;
		}
		Func<Point, Point> y7bhi5miYaX = (Point raw) =>
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			Point val25 = (stairLayout_0.HasImportedPlan ? raw : WWqhifinKO4(raw));
			return new Point(double_0 + (val25.X - Q4whiySX4Io) * arkhiSXb81f, double_1 + (val25.Y - sYphi8Mf6j1) * arkhiSXb81f);
		};
		double num4 = (maxX - Q4whiySX4Io) * arkhiSXb81f;
		double num5 = (maxY - sYphi8Mf6j1) * arkhiSXb81f;
		int count = scene.Polys.Count;
		int count2 = scene.Lines.Count;
		if (!stairLayout_0.HasImportedPlan || stairLayout_0.ImportedPlan == null)
		{
			int num6 = 1;
			foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item2 in list)
			{
				List<Point> gl8sm2foyLO = StairFootprintHelper.Corners(item2).Select(y7bhi5miYaX).ToList();
				scene.Polys.Add(new ScenePolyline
				{
					gl8sm2foyLO = gl8sm2foyLO,
					kjdsmf7ri0R = true,
					Layer = "HT_net thay"
				});
				if (!item2.l87hx6lLV7q)
				{
					Point val2 = new Point(0.0 - item2.Direction.Y, item2.Direction.X);
					for (int num7 = 1; num7 <= item2.W9chxQ7Wo2v; num7++)
					{
						Point arg2 = new Point(item2.N2Hhxw1E94J.X + item2.Direction.X * ((double)num7 * stairLayout_0.TreadMm) - val2.X * (item2.Width / 2.0), item2.N2Hhxw1E94J.Y + item2.Direction.Y * ((double)num7 * stairLayout_0.TreadMm) - val2.Y * (item2.Width / 2.0));
						Point arg3 = new Point(arg2.X + val2.X * item2.Width, arg2.Y + val2.Y * item2.Width);
						if (num7 < item2.W9chxQ7Wo2v)
						{
							Point val3 = y7bhi5miYaX(arg2);
							Point val4 = y7bhi5miYaX(arg3);
							scene.Lines.Add(new SceneLine
							{
								X1 = val3.X,
								Y1 = val3.Y,
								X2 = val4.X,
								Y2 = val4.Y,
								Layer = "HT_manh"
							});
							double num8 = Math.Max(15.0, stairLayout_0.NosingLengthMm);
							Point arg4 = new Point(arg2.X - item2.Direction.X * num8, arg2.Y - item2.Direction.Y * num8);
							Point arg5 = new Point(arg3.X - item2.Direction.X * num8, arg3.Y - item2.Direction.Y * num8);
							Point val5 = y7bhi5miYaX(arg4);
							Point val6 = y7bhi5miYaX(arg5);
							scene.Lines.Add(new SceneLine
							{
								X1 = val5.X,
								Y1 = val5.Y,
								X2 = val6.X,
								Y2 = val6.Y,
								Layer = "HT_net khuat",
								fswsmQdDQEI = "DASH"
							});
						}
						if (stairLayout_0.Preset != StairPreset.LShapeWinder && stairLayout_0.Preset != StairPreset.ThreeFlightUWinder)
						{
							Point arg6 = new Point(item2.N2Hhxw1E94J.X + item2.Direction.X * (((double)num7 - 0.5) * stairLayout_0.TreadMm) - val2.X * (item2.Width * 0.25), item2.N2Hhxw1E94J.Y + item2.Direction.Y * (((double)num7 - 0.5) * stairLayout_0.TreadMm) - val2.Y * (item2.Width * 0.25));
							Point val7 = y7bhi5miYaX(arg6);
							scene.Texts.Add(new SceneText
							{
								X = val7.X,
								Y = val7.Y,
								Text = num6.ToString(CultureInfo.InvariantCulture),
								Height = num * 0.78,
								Layer = "HT_text",
								Align = "CENTER"
							});
						}
						num6++;
					}
				}
				else if (item2.yCJhxrXVbJg && item2.mPohxXm5Q8r > 1)
				{
					num6 += item2.mPohxXm5Q8r - 1;
				}
			}
			if (stairLayout_0.Preset != StairPreset.LShapeWinder)
			{
				if (stairLayout_0.Preset != StairPreset.ThreeFlightUWinder)
				{
					foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item3 in list.Where((StairFootprintHelper.XTEcbDhxh0e12LTdepbK it) => !it.l87hx6lLV7q))
					{
						Point val8 = y7bhi5miYaX(new Point(item3.N2Hhxw1E94J.X + item3.Direction.X * (stairLayout_0.TreadMm * 0.35), item3.N2Hhxw1E94J.Y + item3.Direction.Y * (stairLayout_0.TreadMm * 0.35)));
						Point val9 = y7bhi5miYaX(new Point(item3.N2Hhxw1E94J.X + item3.Direction.X * (item3.Depth - stairLayout_0.TreadMm * 0.25), item3.N2Hhxw1E94J.Y + item3.Direction.Y * (item3.Depth - stairLayout_0.TreadMm * 0.25)));
						tu2cKNXQ7ci(scene, val8.X, val8.Y, val9.X, val9.Y, double_2 * 1.4, "HT_manh");
					}
				}
				else
				{
					ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0);
					foreach (StairStepGeometry item4 in threeFlightWinderStairGeometry2.FirstWinderSteps.Concat(threeFlightWinderStairGeometry2.SecondWinderSteps))
					{
						if (item4.PlanPolygon != null && item4.PlanPolygon.Count >= 3)
						{
							scene.Polys.Add(new ScenePolyline
							{
								gl8sm2foyLO = item4.PlanPolygon.Select((StairPoint3 pt) =>
								{
									//IL_0014: Unknown result type (might be due to invalid IL or missing references)
									//IL_0019: Unknown result type (might be due to invalid IL or missing references)
									return y7bhi5miYaX(new Point(pt.X, pt.Y));
								}).ToList(),
								kjdsmf7ri0R = true,
								Layer = "HT_manh"
							});
						}
						Point val10 = y7bhi5miYaX(new Point(item4.LabelPoint.X, item4.LabelPoint.Y));
						scene.Texts.Add(new SceneText
						{
							X = val10.X,
							Y = val10.Y,
							Text = item4.StepNumber.ToString(CultureInfo.InvariantCulture),
							Height = num * 0.75,
							Layer = "HT_text",
							Align = "CENTER"
						});
					}
					if (threeFlightWinderStairGeometry2.FirstConnectorBoundary != null && threeFlightWinderStairGeometry2.FirstConnectorBoundary.Count >= 3)
					{
						scene.Polys.Add(new ScenePolyline
						{
							gl8sm2foyLO = threeFlightWinderStairGeometry2.FirstConnectorBoundary.Select((StairPoint3 pt) =>
							{
								//IL_0014: Unknown result type (might be due to invalid IL or missing references)
								//IL_0019: Unknown result type (might be due to invalid IL or missing references)
								return y7bhi5miYaX(new Point(pt.X, pt.Y));
							}).ToList(),
							kjdsmf7ri0R = true,
							Layer = "HT_net thay"
						});
					}
					if (threeFlightWinderStairGeometry2.SecondConnectorBoundary != null && threeFlightWinderStairGeometry2.SecondConnectorBoundary.Count >= 3)
					{
						scene.Polys.Add(new ScenePolyline
						{
							gl8sm2foyLO = threeFlightWinderStairGeometry2.SecondConnectorBoundary.Select((StairPoint3 pt) =>
							{
								//IL_0014: Unknown result type (might be due to invalid IL or missing references)
								//IL_0019: Unknown result type (might be due to invalid IL or missing references)
								return y7bhi5miYaX(new Point(pt.X, pt.Y));
							}).ToList(),
							kjdsmf7ri0R = true,
							Layer = "HT_net thay"
						});
					}
					KKpcafuGYPH(scene, threeFlightWinderStairGeometry2.WalkLine.Select((StairPoint3 pt) =>
					{
						//IL_0014: Unknown result type (might be due to invalid IL or missing references)
						//IL_0019: Unknown result type (might be due to invalid IL or missing references)
						return y7bhi5miYaX(new Point(pt.X, pt.Y));
					}).ToList(), double_2);
				}
			}
			else
			{
				TwoFlightStairGeometry twoFlightStairGeometry2 = StairPresetGeometryBuilder.iU6cFeeZVkJ(stairLayout_0);
				foreach (StairStepGeometry winderStep in twoFlightStairGeometry2.WinderSteps)
				{
					if (winderStep.PlanPolygon != null && winderStep.PlanPolygon.Count >= 3)
					{
						scene.Polys.Add(new ScenePolyline
						{
							gl8sm2foyLO = winderStep.PlanPolygon.Select((StairPoint3 pt) =>
							{
								//IL_0014: Unknown result type (might be due to invalid IL or missing references)
								//IL_0019: Unknown result type (might be due to invalid IL or missing references)
								return y7bhi5miYaX(new Point(pt.X, pt.Y));
							}).ToList(),
							kjdsmf7ri0R = true,
							Layer = "HT_manh"
						});
					}
					Point val11 = y7bhi5miYaX(new Point(winderStep.LabelPoint.X, winderStep.LabelPoint.Y));
					scene.Texts.Add(new SceneText
					{
						X = val11.X,
						Y = val11.Y,
						Text = winderStep.StepNumber.ToString(CultureInfo.InvariantCulture),
						Height = num * 0.75,
						Layer = "HT_text",
						Align = "CENTER"
					});
				}
				if (twoFlightStairGeometry2.VerticalConnectorBoundary != null && twoFlightStairGeometry2.VerticalConnectorBoundary.Count >= 3)
				{
					scene.Polys.Add(new ScenePolyline
					{
						gl8sm2foyLO = twoFlightStairGeometry2.VerticalConnectorBoundary.Select((StairPoint3 pt) =>
						{
							//IL_0014: Unknown result type (might be due to invalid IL or missing references)
							//IL_0019: Unknown result type (might be due to invalid IL or missing references)
							return y7bhi5miYaX(new Point(pt.X, pt.Y));
						}).ToList(),
						kjdsmf7ri0R = true,
						Layer = "HT_net thay"
					});
				}
				KKpcafuGYPH(scene, twoFlightStairGeometry2.WalkLine.Select((StairPoint3 pt) =>
				{
					//IL_0014: Unknown result type (might be due to invalid IL or missing references)
					//IL_0019: Unknown result type (might be due to invalid IL or missing references)
					return y7bhi5miYaX(new Point(pt.X, pt.Y));
				}).ToList(), double_2);
			}
		}
		else
		{
			StairImportedPlan importedPlan = stairLayout_0.ImportedPlan;
			List<Point> list2 = new List<Point>();
			int num9 = 0;
			for (int num10 = 0; num10 < importedPlan.IntervalCount; num10++)
			{
				IReadOnlyList<StairPlanPoint> intervalPolygon = importedPlan.GetIntervalPolygon(num10);
				if (intervalPolygon != null && intervalPolygon.Count >= 3)
				{
					List<Point> gl8sm2foyLO2 = intervalPolygon.Select((StairPlanPoint pt) =>
					{
						//IL_0012: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						return y7bhi5miYaX(new Point(pt.X, pt.Y));
					}).ToList();
					scene.Polys.Add(new ScenePolyline
					{
						gl8sm2foyLO = gl8sm2foyLO2,
						kjdsmf7ri0R = true,
						Layer = ((!importedPlan.IsLandingInterval(num10)) ? "HT_manh" : "HT_net thay")
					});
				}
				StairPlanPoint midPoint = importedPlan.Divisions[num10].MidPoint;
				StairPlanPoint midPoint2 = importedPlan.Divisions[num10 + 1].MidPoint;
				if (num10 == 0)
				{
					list2.Add(y7bhi5miYaX(new Point(midPoint.X, midPoint.Y)));
				}
				list2.Add(y7bhi5miYaX(new Point(midPoint2.X, midPoint2.Y)));
				if (importedPlan.IntervalHasRise(num10))
				{
					num9++;
					Point val12 = y7bhi5miYaX(new Point(midPoint.X * 0.38 + midPoint2.X * 0.62, midPoint.Y * 0.38 + midPoint2.Y * 0.62));
					scene.Texts.Add(new SceneText
					{
						X = val12.X,
						Y = val12.Y,
						Text = num9.ToString(CultureInfo.InvariantCulture),
						Height = num * 0.75,
						Layer = "HT_text",
						Align = "CENTER"
					});
				}
			}
			KKpcafuGYPH(scene, list2, double_2);
		}
		double num11 = Math.Max(150.0, (stairLayout_0.LandingBeamWidthMm <= 0.0) ? 200.0 : stairLayout_0.LandingBeamWidthMm);
		double a = Math.Max(200.0, (stairLayout_0.LandingBeamHeightMm <= 0.0) ? 300.0 : stairLayout_0.LandingBeamHeightMm);
		double num12 = num11 * arkhiSXb81f;
		double num13 = Math.Max(num11, 220.0) * arkhiSXb81f;
		double num14 = Math.Max(num11 + 80.0, 300.0) * arkhiSXb81f;
		double double_3 = 180.0 * arkhiSXb81f;
		string value = (string.IsNullOrWhiteSpace(stair2DRebarConfig_0.BeamName) ? "DCN" : stair2DRebarConfig_0.BeamName.Trim());
		StairPlanPoint planElementOffset = stair2DRebarConfig_0.GetPlanElementOffset("BEAM_DCN");
		StairPlanPoint planElementOffset2 = stair2DRebarConfig_0.GetPlanElementOffset("COL_A");
		StairPlanPoint planElementOffset3 = stair2DRebarConfig_0.GetPlanElementOffset("COL_B");
		double num15 = double_1 + num5 + planElementOffset.Y * arkhiSXb81f;
		double num16 = double_0 + planElementOffset2.X * arkhiSXb81f;
		double num17 = double_1 + num5 + num12 * 0.5 + planElementOffset2.Y * arkhiSXb81f;
		double num18 = double_0 + num4 + planElementOffset3.X * arkhiSXb81f;
		double num19 = double_1 + num5 + num12 * 0.5 + planElementOffset3.Y * arkhiSXb81f;
		double num20 = Math.Min(num16, num18) + planElementOffset.X * arkhiSXb81f;
		double num21 = Math.Max(num16, num18) + planElementOffset.X * arkhiSXb81f;
		double num22 = Math.Max(num12 * 2.0, num21 - num20);
		lZ7cKcKsdRm(scene, num20, num15, num22, num12, "HT_net thay", bool_0: false, bool_1: false);
		scene.Lines.Add(new SceneLine
		{
			X1 = num20,
			Y1 = num15 + num12 * 0.25,
			X2 = num20 + num22,
			Y2 = num15 + num12 * 0.25,
			Layer = "HT_net khuat",
			fswsmQdDQEI = "DASHED"
		});
		uNbcaXPeHdm(scene, num16, num17, num13, num14);
		uNbcaXPeHdm(scene, num18, num19, num13, num14);
		scene.Texts.Add(new SceneText
		{
			X = num20 + num22 * 0.5,
			Y = num15 + num12 + num * 0.85,
			Text = $"{value} ({(int)Math.Round(num11)}x{(int)Math.Round(a)})",
			Height = num * 0.82,
			Layer = "HT_text",
			Align = "CENTER"
		});
		stair2DDrawingResult_0.PlanElementHandles.Add(new PlanElementHandle
		{
			ElementKey = "COL_A",
			DisplayTitle = "Cột đỡ Trục A",
			ConstrainAxis = "XY",
			PlanScaleRatio = arkhiSXb81f,
			IsStructuralMember = true,
			CenterPointScene = new Point(num16, num17),
			OutlinePointsScene = new List<Point>
			{
				new Point(num16 - num13 * 0.5, num17 - num14 * 0.5),
				new Point(num16 + num13 * 0.5, num17 - num14 * 0.5),
				new Point(num16 + num13 * 0.5, num17 + num14 * 0.5),
				new Point(num16 - num13 * 0.5, num17 + num14 * 0.5)
			},
			SegStartScene = new Point(num16 - num13 * 0.5, num17),
			SegEndScene = new Point(num16 + num13 * 0.5, num17),
			HitBoundsMm = new Rect(num16 - num13 * 0.65, num17 - num14 * 0.65, num13 * 1.3, num14 * 1.3)
		});
		stair2DDrawingResult_0.PlanElementHandles.Add(new PlanElementHandle
		{
			ElementKey = "COL_B",
			DisplayTitle = "Cột đỡ Trục B",
			ConstrainAxis = "XY",
			PlanScaleRatio = arkhiSXb81f,
			IsStructuralMember = true,
			CenterPointScene = new Point(num18, num19),
			OutlinePointsScene = new List<Point>
			{
				new Point(num18 - num13 * 0.5, num19 - num14 * 0.5),
				new Point(num18 + num13 * 0.5, num19 - num14 * 0.5),
				new Point(num18 + num13 * 0.5, num19 + num14 * 0.5),
				new Point(num18 - num13 * 0.5, num19 + num14 * 0.5)
			},
			SegStartScene = new Point(num18 - num13 * 0.5, num19),
			SegEndScene = new Point(num18 + num13 * 0.5, num19),
			HitBoundsMm = new Rect(num18 - num13 * 0.65, num19 - num14 * 0.65, num13 * 1.3, num14 * 1.3)
		});
		stair2DDrawingResult_0.PlanElementHandles.Add(new PlanElementHandle
		{
			ElementKey = "BEAM_DCN",
			DisplayTitle = $"Dầm chiếu nghỉ {value} ({(int)Math.Round(num11)}x{(int)Math.Round(a)})",
			ConstrainAxis = "XY",
			PlanScaleRatio = arkhiSXb81f,
			IsStructuralMember = true,
			CenterPointScene = new Point(num20 + num22 * 0.5, num15 + num12 * 0.5),
			OutlinePointsScene = new List<Point>
			{
				new Point(num20, num15),
				new Point(num20 + num22, num15),
				new Point(num20 + num22, num15 + num12),
				new Point(num20, num15 + num12)
			},
			SegStartScene = new Point(num20, num15 + num12 * 0.5),
			SegEndScene = new Point(num20 + num22, num15 + num12 * 0.5),
			HitBoundsMm = new Rect(num20 - 1.5 * double_2, num15 - 1.5 * double_2, Math.Max(10.0 * double_2, num22 + 3.0 * double_2), num12 + num * 1.3)
		});
		string string_ = $"DCT ({(int)Math.Round(num11)}x{(int)Math.Round(a)})";
		string string_2 = $"DDT ({(int)Math.Round(num11)}x{(int)Math.Round(a)})";
		if (!stairLayout_0.HasImportedPlan || stairLayout_0.ImportedPlan == null)
		{
			List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> list3 = list.Where((StairFootprintHelper.XTEcbDhxh0e12LTdepbK it) => !it.l87hx6lLV7q).ToList();
			if (list3.Count > 0)
			{
				StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK = list3[0];
				Point val13 = new Point(0.0 - xTEcbDhxh0e12LTdepbK.Direction.Y, xTEcbDhxh0e12LTdepbK.Direction.X);
				Point point_ = y7bhi5miYaX(new Point(xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J.X - val13.X * (xTEcbDhxh0e12LTdepbK.Width * 0.5), xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J.Y - val13.Y * (xTEcbDhxh0e12LTdepbK.Width * 0.5)));
				Point point_2 = y7bhi5miYaX(new Point(xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J.X + val13.X * (xTEcbDhxh0e12LTdepbK.Width * 0.5), xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J.Y + val13.Y * (xTEcbDhxh0e12LTdepbK.Width * 0.5)));
				Vector vector_ = new Vector(0.0 - xTEcbDhxh0e12LTdepbK.Direction.X, 0.0 - xTEcbDhxh0e12LTdepbK.Direction.Y);
				Cqcca08RriL(stair2DDrawingResult_0, stair2DRebarConfig_0, "BEAM_DCT", string_, "Dầm chân thang DCT tại Bậc 1 (Kéo để dịch X, Y)", point_, point_2, vector_, num12, double_3, num, double_2, arkhiSXb81f);
				StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK2 = list3[list3.Count - 1];
				Point val14 = new Point(0.0 - xTEcbDhxh0e12LTdepbK2.Direction.Y, xTEcbDhxh0e12LTdepbK2.Direction.X);
				Point val15 = new Point(xTEcbDhxh0e12LTdepbK2.N2Hhxw1E94J.X + xTEcbDhxh0e12LTdepbK2.Direction.X * xTEcbDhxh0e12LTdepbK2.Depth, xTEcbDhxh0e12LTdepbK2.N2Hhxw1E94J.Y + xTEcbDhxh0e12LTdepbK2.Direction.Y * xTEcbDhxh0e12LTdepbK2.Depth);
				Point point_3 = y7bhi5miYaX(new Point(val15.X - val14.X * (xTEcbDhxh0e12LTdepbK2.Width * 0.5), val15.Y - val14.Y * (xTEcbDhxh0e12LTdepbK2.Width * 0.5)));
				Point point_4 = y7bhi5miYaX(new Point(val15.X + val14.X * (xTEcbDhxh0e12LTdepbK2.Width * 0.5), val15.Y + val14.Y * (xTEcbDhxh0e12LTdepbK2.Width * 0.5)));
				Vector vector_2 = new Vector(xTEcbDhxh0e12LTdepbK2.Direction.X, xTEcbDhxh0e12LTdepbK2.Direction.Y);
				if (list3.Count != 1 || !(Math.Abs(0.5 * (point_3.Y + point_4.Y) - num15) < num12 * 1.5))
				{
					Cqcca08RriL(stair2DDrawingResult_0, stair2DRebarConfig_0, "BEAM_DDT", string_2, "Dầm đỉnh thang DDT tại Bậc cuối (Kéo để dịch X, Y)", point_3, point_4, vector_2, num12, double_3, num, double_2, arkhiSXb81f);
				}
			}
		}
		else
		{
			List<StairSectionBuilder.NajRTRhL3NXQFKk4gihb> list4 = StairSectionBuilder.UX7cqOR1NtI(stairLayout_0.ImportedPlan, stairLayout_0.ActualRiserMm, stairLayout_0.TreadFinishMm);
			if (list4.Count > 0)
			{
				StairSectionBuilder.NajRTRhL3NXQFKk4gihb najRTRhL3NXQFKk4gihb = list4[0];
				Point val16 = new Point(0.0 - najRTRhL3NXQFKk4gihb.Direction.Y, najRTRhL3NXQFKk4gihb.Direction.X);
				double num23 = Math.Max(400.0, najRTRhL3NXQFKk4gihb.WidthMm * 0.5);
				Point point_5 = y7bhi5miYaX(new Point(najRTRhL3NXQFKk4gihb.StartMid.X - val16.X * num23, najRTRhL3NXQFKk4gihb.StartMid.Y - val16.Y * num23));
				Point point_6 = y7bhi5miYaX(new Point(najRTRhL3NXQFKk4gihb.StartMid.X + val16.X * num23, najRTRhL3NXQFKk4gihb.StartMid.Y + val16.Y * num23));
				Vector vector_3 = new Vector(0.0 - najRTRhL3NXQFKk4gihb.Direction.X, 0.0 - najRTRhL3NXQFKk4gihb.Direction.Y);
				Cqcca08RriL(stair2DDrawingResult_0, stair2DRebarConfig_0, "BEAM_DCT", string_, "Dầm chân thang DCT tại Bậc 1 (Kéo để dịch X, Y)", point_5, point_6, vector_3, num12, double_3, num, double_2, arkhiSXb81f);
				StairSectionBuilder.NajRTRhL3NXQFKk4gihb najRTRhL3NXQFKk4gihb2 = list4[list4.Count - 1];
				Point val17 = new Point(0.0 - najRTRhL3NXQFKk4gihb2.Direction.Y, najRTRhL3NXQFKk4gihb2.Direction.X);
				double num24 = Math.Max(400.0, najRTRhL3NXQFKk4gihb2.WidthMm * 0.5);
				Point point_7 = y7bhi5miYaX(new Point(najRTRhL3NXQFKk4gihb2.EndMid.X - val17.X * num24, najRTRhL3NXQFKk4gihb2.EndMid.Y - val17.Y * num24));
				Point point_8 = y7bhi5miYaX(new Point(najRTRhL3NXQFKk4gihb2.EndMid.X + val17.X * num24, najRTRhL3NXQFKk4gihb2.EndMid.Y + val17.Y * num24));
				Vector vector_4 = new Vector(najRTRhL3NXQFKk4gihb2.Direction.X, najRTRhL3NXQFKk4gihb2.Direction.Y);
				Cqcca08RriL(stair2DDrawingResult_0, stair2DRebarConfig_0, "BEAM_DDT", string_2, "Dầm đỉnh thang DDT tại Bậc cuối (Kéo để dịch X, Y)", point_7, point_8, vector_4, num12, double_3, num, double_2, arkhiSXb81f);
			}
		}
		double num25 = double_1 - num12;
		if (stairLayout_0.LandingBeams != null && stairLayout_0.LandingBeams.Count > 0)
		{
			for (int num26 = 0; num26 < stairLayout_0.LandingBeams.Count; num26++)
			{
				StairLandingBeam stairLandingBeam = stairLayout_0.LandingBeams[num26];
				if (stairLandingBeam == null || !stairLandingBeam.IsValid)
				{
					continue;
				}
				string text = $"BEAM_CUSTOM_{num26}";
				StairPlanPoint MWyhia3WOeS = stair2DRebarConfig_0.GetPlanElementOffset(text);
				List<Point> list5 = stairLandingBeam.BuildPlanSection().Select((StairPlanPoint pt) =>
				{
					//IL_002f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0034: Unknown result type (might be due to invalid IL or missing references)
					return y7bhi5miYaX(new Point(pt.X + MWyhia3WOeS.X, pt.Y + MWyhia3WOeS.Y));
				}).ToList();
				if (list5.Count >= 3)
				{
					scene.Polys.Add(new ScenePolyline
					{
						gl8sm2foyLO = list5,
						kjdsmf7ri0R = true,
						Layer = "HT_net thay"
					});
					double num27 = list5.Min((Point p) => p.X);
					double num28 = list5.Max((Point p) => p.X);
					double num29 = list5.Min((Point p) => p.Y);
					double num30 = list5.Max((Point p) => p.Y);
					stair2DDrawingResult_0.PlanElementHandles.Add(new PlanElementHandle
					{
						ElementKey = text,
						DisplayTitle = $"Dầm phụ #{num26 + 1}",
						ConstrainAxis = "XY",
						PlanScaleRatio = arkhiSXb81f,
						IsStructuralMember = true,
						CenterPointScene = new Point(0.5 * (num27 + num28), 0.5 * (num29 + num30)),
						OutlinePointsScene = new List<Point>(list5),
						SegStartScene = new Point(num27, 0.5 * (num29 + num30)),
						SegEndScene = new Point(num28, 0.5 * (num29 + num30)),
						HitBoundsMm = new Rect(num27, num29, Math.Max(4.0 * double_2, num28 - num27), Math.Max(4.0 * double_2, num30 - num29))
					});
				}
			}
		}
		int count3 = scene.Polys.Count;
		int count4 = scene.Lines.Count;
		if (!stairLayout_0.HasImportedPlan || stairLayout_0.ImportedPlan == null)
		{
			dXecaILsXWj(stair2DDrawingResult_0, stairLayout_0, stair2DRebarConfig_0, list, y7bhi5miYaX, num, double_2, arkhiSXb81f, count, count3, count2, count4);
		}
		else
		{
			foreach (StairSectionBuilder.NajRTRhL3NXQFKk4gihb item5 in StairSectionBuilder.UX7cqOR1NtI(stairLayout_0.ImportedPlan, stairLayout_0.ActualRiserMm, stairLayout_0.TreadFinishMm))
			{
				Point val18 = new Point(0.0 - item5.Direction.Y, item5.Direction.X);
				Point point_9 = y7bhi5miYaX(new Point(item5.StartMid.X - item5.Direction.X * 160.0 + val18.X * (item5.WidthMm * 0.18), item5.StartMid.Y - item5.Direction.Y * 160.0 + val18.Y * (item5.WidthMm * 0.18)));
				Point point_10 = y7bhi5miYaX(new Point(item5.EndMid.X + item5.Direction.X * 160.0 + val18.X * (item5.WidthMm * 0.18), item5.EndMid.Y + item5.Direction.Y * 160.0 + val18.Y * (item5.WidthMm * 0.18)));
				eJWcay7biAj(stair2DDrawingResult_0, stair2DRebarConfig_0, item5.FlightIndex, point_9, point_10, num, double_2, arkhiSXb81f, count, count3, count2, count4);
			}
		}
		PlanElementHandle wDKjBjczgjb8E8WfZRDO_ = stair2DDrawingResult_0.PlanElementHandles.FirstOrDefault((PlanElementHandle h) => h != null && h.ElementKey == "BEAM_DCT");
		PlanElementHandle? planElementHandle_2 = stair2DDrawingResult_0.PlanElementHandles.FirstOrDefault((PlanElementHandle h) => h != null && h.ElementKey == "BEAM_DDT");
		Rect val19 = BlvcaQUEAgB(wDKjBjczgjb8E8WfZRDO_);
		Rect val20 = BlvcaQUEAgB(planElementHandle_2);
		double num31 = double_0 + stair2DRebarConfig_0.GetPlanElementOffset("GRID_V_A").X * arkhiSXb81f;
		double num32 = double_0 + num4 + stair2DRebarConfig_0.GetPlanElementOffset("GRID_V_B").X * arkhiSXb81f;
		double num33 = ((val19.IsEmpty || val19.Height > num12 * 1.5) ? (num25 + num12 * 0.5) : (val19.Top + val19.Height * 0.5)) + stair2DRebarConfig_0.GetPlanElementOffset("GRID_H_1").Y * arkhiSXb81f;
		double num34 = num15 + num12 * 0.5 + stair2DRebarConfig_0.GetPlanElementOffset("GRID_H_2").Y * arkhiSXb81f;
		string text2 = ((stair2DDrawingResult_0.Sections != null && stair2DDrawingResult_0.Sections.Count > 0 && !string.IsNullOrWhiteSpace(stair2DDrawingResult_0.Sections[0].GridBotLabel)) ? stair2DDrawingResult_0.Sections[0].GridBotLabel.Trim() : "1");
		string text3 = ((stair2DDrawingResult_0.Sections != null && stair2DDrawingResult_0.Sections.Count > 0 && !string.IsNullOrWhiteSpace(stair2DDrawingResult_0.Sections[0].GridTopLabel)) ? stair2DDrawingResult_0.Sections[0].GridTopLabel.Trim() : "2");
		string text4 = ((!string.Equals(text2, "A", StringComparison.OrdinalIgnoreCase) && !string.Equals(text2, "B", StringComparison.OrdinalIgnoreCase)) ? text2 : "1");
		string text5 = ((!string.Equals(text3, "A", StringComparison.OrdinalIgnoreCase) && !string.Equals(text3, "B", StringComparison.OrdinalIgnoreCase) && !string.Equals(text3, text4, StringComparison.OrdinalIgnoreCase)) ? text3 : "2");
		List<Rect> list6 = new List<Rect>();
		if (!stairLayout_0.HasImportedPlan || stairLayout_0.ImportedPlan == null)
		{
			foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item6 in list)
			{
				List<Point> list7 = StairFootprintHelper.Corners(item6).Select(y7bhi5miYaX).ToList();
				if (list7.Count >= 3)
				{
					list6.Add(GfDca6XGOsI(list7));
				}
			}
		}
		else
		{
			StairImportedPlan importedPlan2 = stairLayout_0.ImportedPlan;
			for (int num35 = 0; num35 < importedPlan2.IntervalCount; num35++)
			{
				if (!importedPlan2.IsLandingInterval(num35))
				{
					continue;
				}
				IReadOnlyList<StairPlanPoint> intervalPolygon2 = importedPlan2.GetIntervalPolygon(num35);
				if (intervalPolygon2 != null && intervalPolygon2.Count >= 3)
				{
					List<Point> ilist_ = intervalPolygon2.Select((StairPlanPoint pt) =>
					{
						//IL_0012: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						return y7bhi5miYaX(new Point(pt.X, pt.Y));
					}).ToList();
					list6.Add(GfDca6XGOsI(ilist_));
				}
			}
			foreach (StairSectionBuilder.NajRTRhL3NXQFKk4gihb item7 in StairSectionBuilder.UX7cqOR1NtI(importedPlan2, stairLayout_0.ActualRiserMm, stairLayout_0.TreadFinishMm))
			{
				Point val21 = new Point(0.0 - item7.Direction.Y, item7.Direction.X);
				double num36 = Math.Max(400.0, item7.WidthMm * 0.5);
				List<Point> ilist_2 = new List<Point>
				{
					y7bhi5miYaX(new Point(item7.StartMid.X - val21.X * num36, item7.StartMid.Y - val21.Y * num36)),
					y7bhi5miYaX(new Point(item7.StartMid.X + val21.X * num36, item7.StartMid.Y + val21.Y * num36)),
					y7bhi5miYaX(new Point(item7.EndMid.X + val21.X * num36, item7.EndMid.Y + val21.Y * num36)),
					y7bhi5miYaX(new Point(item7.EndMid.X - val21.X * num36, item7.EndMid.Y - val21.Y * num36))
				};
				list6.Add(GfDca6XGOsI(ilist_2));
			}
		}
		double hpRhiuOo3FH = double_0 + num4 * 0.5;
		double num37 = 5.8 * double_2;
		List<double> list8 = new List<double>
		{
			num31,
			num32,
			double_0,
			double_0 + num4,
			num20,
			num20 + num22
		};
		foreach (Rect item8 in list6)
		{
			Rect current7 = item8;
			list8.Add(current7.Left);
			list8.Add(current7.Right);
		}
		if (!val19.IsEmpty && val19.Width <= num12 * 1.5)
		{
			list8.Add(val19.Left);
			list8.Add(val19.Right);
		}
		if (!val20.IsEmpty && !(val20.Width > num12 * 1.5))
		{
			list8.Add(val20.Left);
			list8.Add(val20.Right);
		}
		double num38 = Math.Max(double_1 + num5, Math.Max(num15 + num12, Math.Max(num17 + num14 * 0.5, num19 + num14 * 0.5)));
		double num39 = num38 + 6.8 * double_2;
		int num40 = wXscarH4uvX(scene, list8, num38, num39, "H", arkhiSXb81f);
		double num41 = num39;
		if (num40 >= 2)
		{
			num41 = num39 + num37;
			double num42 = list8.Min();
			double num43 = list8.Max();
			int num44 = (int)Math.Round(Math.Abs(num43 - num42) / Math.Max(1E-06, arkhiSXb81f));
			if (num44 >= 100)
			{
				scene.Dims.Add(new SceneDimension
				{
					X1 = num42,
					Y1 = num38,
					X2 = num43,
					Y2 = num38,
					N0AsmoeEyRh = num41,
					Orientation = "H",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / arkhiSXb81f,
					Text = num44.ToString(CultureInfo.InvariantCulture)
				});
			}
		}
		List<double> list9 = new List<double>
		{
			num31,
			num32,
			double_0,
			double_0 + num4
		};
		foreach (Rect item9 in list6)
		{
			Rect current8 = item9;
			list9.Add(current8.Left);
			list9.Add(current8.Right);
		}
		if (!val19.IsEmpty && !(val19.Width > num12 * 1.5))
		{
			list9.Add(val19.Left);
			list9.Add(val19.Right);
		}
		if (!val20.IsEmpty && !(val20.Width > num12 * 1.5))
		{
			list9.Add(val20.Left);
			list9.Add(val20.Right);
		}
		double num45 = Math.Min(double_1, num25);
		if (!val19.IsEmpty)
		{
			num45 = Math.Min(num45, val19.Top);
		}
		if (!val20.IsEmpty)
		{
			num45 = Math.Min(num45, val20.Top);
		}
		double num46 = num45 - 7.2 * double_2;
		int num47 = wXscarH4uvX(scene, list9, num45, num46, "H", arkhiSXb81f);
		double num48 = num46;
		if (num47 >= 2)
		{
			num48 = num46 - num37;
			double num49 = Math.Min(num31, list9.Min());
			double num50 = Math.Max(num32, list9.Max());
			int num51 = (int)Math.Round(Math.Abs(num50 - num49) / Math.Max(1E-06, arkhiSXb81f));
			if (num51 >= 100)
			{
				scene.Dims.Add(new SceneDimension
				{
					X1 = num49,
					Y1 = num45,
					X2 = num50,
					Y2 = num45,
					N0AsmoeEyRh = num48,
					Orientation = "H",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / arkhiSXb81f,
					Text = num51.ToString(CultureInfo.InvariantCulture)
				});
			}
		}
		List<double> list10 = new List<double>
		{
			num15,
			num15 + num12
		};
		foreach (Rect item10 in list6)
		{
			Rect current9 = item10;
			if (!(current9.Left > hpRhiuOo3FH + 0.001) || list6.Count <= 2)
			{
				list10.Add(current9.Top);
				list10.Add(current9.Bottom);
			}
		}
		if (!val19.IsEmpty && !(val19.Height > num12 * 1.5) && (val19.Left <= hpRhiuOo3FH + 0.001 || list6.Count <= 2))
		{
			list10.Add(val19.Top);
			list10.Add(val19.Bottom);
		}
		if (!val20.IsEmpty && !(val20.Height > num12 * 1.5) && val20.Left <= double_0 + num12 * 2.0)
		{
			list10.Add(val20.Top);
			list10.Add(val20.Bottom);
		}
		if (!(Math.Abs(stair2DRebarConfig_0.GetPlanElementOffset("GRID_H_1").Y) <= 1.0))
		{
			list10.Add(num33);
		}
		if (!(Math.Abs(stair2DRebarConfig_0.GetPlanElementOffset("GRID_H_2").Y) <= 1.0))
		{
			list10.Add(num34);
		}
		double num52 = Math.Min(double_0, Math.Min(num31, num16 - num13 * 0.5)) - 1.8 * double_2;
		double num53 = num52 - 6.5 * double_2;
		int num54 = wXscarH4uvX(scene, list10, num52, num53, "V", arkhiSXb81f);
		double num55 = num53;
		if (num54 >= 2)
		{
			num55 = num53 - num37;
			double num56 = list10.Min();
			double num57 = list10.Max();
			int num58 = (int)Math.Round(Math.Abs(num57 - num56) / Math.Max(1E-06, arkhiSXb81f));
			if (num58 >= 100)
			{
				scene.Dims.Add(new SceneDimension
				{
					X1 = num52,
					Y1 = num56,
					X2 = num52,
					Y2 = num57,
					N0AsmoeEyRh = num55,
					Orientation = "V",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / arkhiSXb81f,
					Text = num58.ToString(CultureInfo.InvariantCulture)
				});
			}
		}
		double num59 = Math.Max(double_0 + num4, Math.Max(num32, num18 + num13 * 0.5)) + 1.8 * double_2;
		double num60 = num59;
		if (list6.Count >= 2 && list6.Any((Rect r) => r.Right >= hpRhiuOo3FH - 0.001))
		{
			List<double> list11 = new List<double>
			{
				num15,
				num15 + num12
			};
			foreach (Rect item11 in list6)
			{
				Rect current10 = item11;
				if (current10.Right >= hpRhiuOo3FH - 0.001)
				{
					list11.Add(current10.Top);
					list11.Add(current10.Bottom);
				}
			}
			if (!val20.IsEmpty && val20.Height <= num12 * 1.5 && val20.Right >= hpRhiuOo3FH - 0.001)
			{
				list11.Add(val20.Top);
				list11.Add(val20.Bottom);
			}
			if (!val19.IsEmpty && !(val19.Height > num12 * 1.5) && val19.Right >= double_0 + num4 - num12 * 2.0)
			{
				list11.Add(val19.Top);
				list11.Add(val19.Bottom);
			}
			double num61 = num59 + 6.5 * double_2;
			int num62 = wXscarH4uvX(scene, list11, num59, num61, "V", arkhiSXb81f);
			if (num62 > 0)
			{
				num60 = num61;
				if (num62 >= 2)
				{
					num60 = num61 + num37;
					double num63 = list11.Min();
					double num64 = list11.Max();
					int num65 = (int)Math.Round(Math.Abs(num64 - num63) / Math.Max(1E-06, arkhiSXb81f));
					if (num65 >= 100)
					{
						scene.Dims.Add(new SceneDimension
						{
							X1 = num59,
							Y1 = num63,
							X2 = num59,
							Y2 = num64,
							N0AsmoeEyRh = num60,
							Orientation = "V",
							Layer = "HT_dim",
							XYSsmklBOOc = 1.0 / arkhiSXb81f,
							Text = num65.ToString(CultureInfo.InvariantCulture)
						});
					}
				}
			}
		}
		if (!stairLayout_0.HasImportedPlan && stairLayout_0.TreadMm >= 150.0)
		{
			List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> list12 = list.Where((StairFootprintHelper.XTEcbDhxh0e12LTdepbK it) => !it.l87hx6lLV7q && it.W9chxQ7Wo2v >= 2).ToList();
			for (int num66 = 0; num66 < list12.Count; num66++)
			{
				StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK3 = list12[num66];
				Rect val22 = GfDca6XGOsI(StairFootprintHelper.Corners(xTEcbDhxh0e12LTdepbK3).Select(y7bhi5miYaX).ToList());
				if (val22.IsEmpty)
				{
					continue;
				}
				Point val23 = y7bhi5miYaX(xTEcbDhxh0e12LTdepbK3.N2Hhxw1E94J);
				Point val24 = y7bhi5miYaX(new Point(xTEcbDhxh0e12LTdepbK3.N2Hhxw1E94J.X + xTEcbDhxh0e12LTdepbK3.Direction.X * stairLayout_0.TreadMm, xTEcbDhxh0e12LTdepbK3.N2Hhxw1E94J.Y + xTEcbDhxh0e12LTdepbK3.Direction.Y * stairLayout_0.TreadMm));
				int num67 = (int)Math.Round(stairLayout_0.TreadMm);
				if (Math.Abs(val24.Y - val23.Y) < Math.Abs(val24.X - val23.X) * 1.2)
				{
					if (Math.Abs(val24.X - val23.X) > Math.Abs(val24.Y - val23.Y) * 1.2)
					{
						double top = val22.Top;
						if (top > double_1 + 500.0 * arkhiSXb81f)
						{
							scene.Dims.Add(new SceneDimension
							{
								X1 = Math.Min(val23.X, val24.X),
								Y1 = top,
								X2 = Math.Max(val23.X, val24.X),
								Y2 = top,
								N0AsmoeEyRh = top - 4.8 * double_2,
								Orientation = "H",
								Layer = "HT_dim",
								XYSsmklBOOc = 1.0 / arkhiSXb81f,
								Text = num67.ToString(CultureInfo.InvariantCulture)
							});
						}
					}
				}
				else if (num66 == 0 && num4 >= (xTEcbDhxh0e12LTdepbK3.Width * 2.0 + 500.0) * arkhiSXb81f)
				{
					double right = val22.Right;
					scene.Dims.Add(new SceneDimension
					{
						X1 = right,
						Y1 = Math.Min(val23.Y, val24.Y),
						X2 = right,
						Y2 = Math.Max(val23.Y, val24.Y),
						N0AsmoeEyRh = right + 4.8 * double_2,
						Orientation = "V",
						Layer = "HT_dim",
						XYSsmklBOOc = 1.0 / arkhiSXb81f,
						Text = num67.ToString(CultureInfo.InvariantCulture)
					});
				}
			}
		}
		double num68 = Math.Min(num48, num33) - 4.0 * double_2;
		double num69 = Math.Max(num41, num34) + 8.5 * double_2;
		zdIcK9nDPJ6(stair2DDrawingResult_0, num31, num68, num31, num69, "A", bool_0: true, double_2);
		zdIcK9nDPJ6(stair2DDrawingResult_0, num32, num68, num32, num69, "B", bool_0: true, double_2);
		stair2DDrawingResult_0.PlanElementHandles.Add(new PlanElementHandle
		{
			ElementKey = "GRID_V_A",
			DisplayTitle = "Trục A (Kéo ngang để dịch trục)",
			ConstrainAxis = "X",
			PlanScaleRatio = arkhiSXb81f,
			SegStartScene = new Point(num31, num68),
			SegEndScene = new Point(num31, num69),
			HitBoundsMm = new Rect(num31 - 4.5 * double_2, num68, 9.0 * double_2, num69 - num68 + 4.5 * double_2)
		});
		stair2DDrawingResult_0.PlanElementHandles.Add(new PlanElementHandle
		{
			ElementKey = "GRID_V_B",
			DisplayTitle = "Trục B (Kéo ngang để dịch trục)",
			ConstrainAxis = "X",
			PlanScaleRatio = arkhiSXb81f,
			SegStartScene = new Point(num32, num68),
			SegEndScene = new Point(num32, num69),
			HitBoundsMm = new Rect(num32 - 4.5 * double_2, num68, 9.0 * double_2, num69 - num68 + 4.5 * double_2)
		});
		double num70 = num55 - 8.5 * double_2;
		double num71 = num60 + 4.5 * double_2;
		xsGcKxyvUeI(stair2DDrawingResult_0, num70, num33, num71, num33, text4, bool_0: true, double_2);
		xsGcKxyvUeI(stair2DDrawingResult_0, num70, num34, num71, num34, text5, bool_0: true, double_2);
		stair2DDrawingResult_0.PlanElementHandles.Add(new PlanElementHandle
		{
			ElementKey = "GRID_H_1",
			DisplayTitle = "Trục " + text4 + " (Kéo dọc để dịch trục)",
			ConstrainAxis = "Y",
			PlanScaleRatio = arkhiSXb81f,
			SegStartScene = new Point(num70, num33),
			SegEndScene = new Point(num71, num33),
			HitBoundsMm = new Rect(num70 - 4.5 * double_2, num33 - 4.5 * double_2, num71 - num70 + 6.0 * double_2, 9.0 * double_2)
		});
		stair2DDrawingResult_0.PlanElementHandles.Add(new PlanElementHandle
		{
			ElementKey = "GRID_H_2",
			DisplayTitle = "Trục " + text5 + " (Kéo dọc để dịch trục)",
			ConstrainAxis = "Y",
			PlanScaleRatio = arkhiSXb81f,
			SegStartScene = new Point(num70, num34),
			SegEndScene = new Point(num71, num34),
			HitBoundsMm = new Rect(num70 - 4.5 * double_2, num34 - 4.5 * double_2, num71 - num70 + 6.0 * double_2, 9.0 * double_2)
		});
		double num72 = num48 - 8.5 * double_2;
		scene.Texts.Add(new SceneText
		{
			X = double_0 + num4 * 0.5,
			Y = num72,
			Text = $"MẶT BẰNG CẦU THANG {stair2DRebarConfig_0.StairName} (TL 1:{int_0})",
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER",
			Underline = true
		});
		S1ocKHipjNg(stair2DDrawingResult_0, stair2DRebarConfig_0, "PLAN", double_0, double_1, 1.0 / arkhiSXb81f, double_2);
		return new Rect(num70 - 6.0 * double_2, num72 - 5.0 * double_2, num71 - num70 + 14.0 * double_2, num69 - num72 + 12.0 * double_2);
	}

	private static Rect BlvcaQUEAgB(PlanElementHandle planElementHandle_0)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (planElementHandle_0?.OutlinePointsScene != null && planElementHandle_0.OutlinePointsScene.Count >= 2)
		{
			return GfDca6XGOsI(planElementHandle_0.OutlinePointsScene);
		}
		return Rect.Empty;
	}

	private static Rect GfDca6XGOsI(IList<Point> ilist_0)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return Rect.Empty;
		}
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MinValue;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			Point val = ilist_0[i];
			if (!(val.X >= num))
			{
				num = val.X;
			}
			if (!(val.Y >= num2))
			{
				num2 = val.Y;
			}
			if (!(val.X <= num3))
			{
				num3 = val.X;
			}
			if (!(val.Y <= num4))
			{
				num4 = val.Y;
			}
		}
		if (num > num3 || num2 > num4)
		{
			return Rect.Empty;
		}
		return new Rect(num, num2, num3 - num, num4 - num2);
	}

	private static int wXscarH4uvX(DrawingScene drawingScene_0, IEnumerable<double> ienumerable_0, double double_0, double double_1, string string_0, double double_2, double double_3 = 45.0)
	{
		if (drawingScene_0?.Dims == null || ienumerable_0 == null)
		{
			return 0;
		}
		List<double> list = (from v in ienumerable_0
			where !double.IsNaN(v) && !double.IsInfinity(v)
			orderby v
			select v).ToList();
		if (list.Count >= 2)
		{
			double num = Math.Max(0.001, double_3 * double_2);
			List<double> list2 = new List<double> { list[0] };
			for (int num2 = 1; num2 < list.Count; num2++)
			{
				if (!(list[num2] - list2[list2.Count - 1] < num))
				{
					list2.Add(list[num2]);
				}
			}
			if (list2.Count >= 2)
			{
				int num3 = 0;
				bool flag = string.Equals(string_0, "V", StringComparison.OrdinalIgnoreCase);
				double num4 = 1.0 / Math.Max(1E-06, double_2);
				for (int num5 = 0; num5 + 1 < list2.Count; num5++)
				{
					double num6 = list2[num5];
					double num7 = list2[num5 + 1];
					int num8 = (int)Math.Round(Math.Abs(num7 - num6) * num4);
					if (num8 >= (int)Math.Round(double_3))
					{
						if (!flag)
						{
							drawingScene_0.Dims.Add(new SceneDimension
							{
								X1 = num6,
								Y1 = double_0,
								X2 = num7,
								Y2 = double_0,
								N0AsmoeEyRh = double_1,
								Orientation = "H",
								Layer = "HT_dim",
								XYSsmklBOOc = num4,
								Text = num8.ToString(CultureInfo.InvariantCulture)
							});
						}
						else
						{
							drawingScene_0.Dims.Add(new SceneDimension
							{
								X1 = double_0,
								Y1 = num6,
								X2 = double_0,
								Y2 = num7,
								N0AsmoeEyRh = double_1,
								Orientation = "V",
								Layer = "HT_dim",
								XYSsmklBOOc = num4,
								Text = num8.ToString(CultureInfo.InvariantCulture)
							});
						}
						num3++;
					}
				}
				return num3;
			}
			return 0;
		}
		return 0;
	}

	private static void uNbcaXPeHdm(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		double num = double_0 - double_2 * 0.5;
		double num2 = double_1 - double_3 * 0.5;
		List<Point> gl8sm2foyLO = new List<Point>
		{
			new Point(num, num2),
			new Point(num + double_2, num2),
			new Point(num + double_2, num2 + double_3),
			new Point(num, num2 + double_3)
		};
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			gl8sm2foyLO = gl8sm2foyLO,
			kjdsmf7ri0R = true,
			Fill = "HATCH_BRICK",
			Layer = "HT_net thay",
			Symbol = false,
			uVismWraRWF = false
		});
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = num,
			Y1 = num2,
			X2 = num + double_2,
			Y2 = num2 + double_3,
			Layer = "HT_manh",
			Symbol = true
		});
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = num,
			Y1 = num2 + double_3,
			X2 = num + double_2,
			Y2 = num2,
			Layer = "HT_manh",
			Symbol = true
		});
	}

	private static void Cqcca08RriL(Stair2DDrawingResult stair2DDrawingResult_0, Stair2DRebarConfig stair2DRebarConfig_0, string string_0, string string_1, string string_2, Point point_0, Point point_1, Vector vector_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		Vector val = point_1 - point_0;
		if (val.Length >= 0.001)
		{
			val.Normalize();
		}
		else
		{
			val = new Vector(1.0, 0.0);
		}
		if (vector_0.Length >= 0.001)
		{
			vector_0.Normalize();
		}
		else
		{
			vector_0 = new Vector(0.0, -1.0);
		}
		StairPlanPoint planElementOffset = stair2DRebarConfig_0.GetPlanElementOffset(string_0);
		Vector val2 = new Vector(planElementOffset.X * double_4, planElementOffset.Y * double_4);
		Point val3 = point_0 + val2 - val * double_1;
		Point val4 = point_1 + val2 + val * double_1;
		Point val5 = val3 + vector_0 * double_0;
		Point val6 = val4 + vector_0 * double_0;
		Point val7 = val3 + vector_0 * (0.28 * double_0);
		Point val8 = val4 + vector_0 * (0.28 * double_0);
		scene.Lines.Add(new SceneLine
		{
			X1 = val3.X,
			Y1 = val3.Y,
			X2 = val4.X,
			Y2 = val4.Y,
			Layer = "HT_net thay"
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = val5.X,
			Y1 = val5.Y,
			X2 = val6.X,
			Y2 = val6.Y,
			Layer = "HT_net thay"
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = val7.X,
			Y1 = val7.Y,
			X2 = val8.X,
			Y2 = val8.Y,
			Layer = "HT_net khuat",
			fswsmQdDQEI = "DASHED"
		});
		double num = Math.Max(0.45 * double_3, double_0 * 0.15);
		Point point_2 = val3 - vector_0 * num;
		Point point_3 = val5 + vector_0 * num;
		Point point_4 = val4 - vector_0 * num;
		Point point_5 = val6 + vector_0 * num;
		UNmca2ddVSH(scene, point_2, point_3, double_3 * 0.42);
		UNmca2ddVSH(scene, point_4, point_5, double_3 * 0.42);
		Point val9 = new Point(0.5 * (val5.X + val6.X), 0.5 * (val5.Y + val6.Y)) + vector_0 * (double_2 * 0.92);
		bool flag = Math.Abs(val.Y) > Math.Abs(val.X) * 1.15;
		scene.Texts.Add(new SceneText
		{
			X = val9.X,
			Y = val9.Y,
			Text = string_1,
			Height = double_2 * 0.78,
			Layer = "HT_text",
			Align = "CENTER",
			omusmaMeFcL = (flag ? 90.0 : 0.0)
		});
		double num2 = Math.Min(Math.Min(val3.X, val4.X), Math.Min(val5.X, val6.X)) - 2.0 * double_3;
		double num3 = Math.Max(Math.Max(val3.X, val4.X), Math.Max(val5.X, val6.X)) + 2.0 * double_3;
		double num4 = Math.Min(Math.Min(val3.Y, val4.Y), Math.Min(val5.Y, val6.Y)) - 2.0 * double_3;
		double num5 = Math.Max(Math.Max(val3.Y, val4.Y), Math.Max(val5.Y, val6.Y)) + 2.0 * double_3;
		Point segStartScene = new Point(0.5 * (val3.X + val5.X), 0.5 * (val3.Y + val5.Y));
		Point segEndScene = new Point(0.5 * (val4.X + val6.X), 0.5 * (val4.Y + val6.Y));
		stair2DDrawingResult_0.PlanElementHandles.Add(new PlanElementHandle
		{
			ElementKey = string_0,
			DisplayTitle = string_2,
			ConstrainAxis = "XY",
			PlanScaleRatio = double_4,
			IsStructuralMember = true,
			CenterPointScene = new Point(0.5 * (segStartScene.X + segEndScene.X), 0.5 * (segStartScene.Y + segEndScene.Y)),
			OutlinePointsScene = new List<Point> { val3, val4, val6, val5 },
			SegStartScene = segStartScene,
			SegEndScene = segEndScene,
			HitBoundsMm = new Rect(num2, num4, Math.Max(4.0 * double_3, num3 - num2), Math.Max(4.0 * double_3, num5 - num4))
		});
	}

	private static void UNmca2ddVSH(DrawingScene drawingScene_0, Point point_0, Point point_1, double double_0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		Vector val = point_1 - point_0;
		double length = val.Length;
		if (length >= 0.001)
		{
			Vector val2 = val / length;
			Vector val3 = new Vector(0.0 - val2.Y, val2.X);
			Point val4 = new Point(0.5 * (point_0.X + point_1.X), 0.5 * (point_0.Y + point_1.Y));
			double num = Math.Min(length * 0.16, 1.8 * double_0);
			double num2 = Math.Min(length * 0.13, 1.4 * double_0);
			drawingScene_0.Polys.Add(new ScenePolyline
			{
				gl8sm2foyLO = new List<Point>
				{
					point_0,
					val4 - val2 * num2,
					val4 - val2 * (num2 * 0.35) + val3 * num,
					val4 + val2 * (num2 * 0.35) - val3 * num,
					val4 + val2 * num2,
					point_1
				},
				kjdsmf7ri0R = false,
				Layer = "HT_manh",
				Symbol = true
			});
		}
	}

	private static void KKpcafuGYPH(DrawingScene drawingScene_0, List<Point> list_0, double double_0)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if (list_0 == null || list_0.Count < 2)
		{
			return;
		}
		List<SceneCircle> circles = drawingScene_0.Circles;
		SceneCircle sceneCircle = new SceneCircle();
		Point val = list_0[0];
		sceneCircle.CX = val.X;
		val = list_0[0];
		sceneCircle.CY = val.Y;
		sceneCircle.R = 0.8 * double_0;
		sceneCircle.Layer = "HT_manh";
		sceneCircle.Symbol = true;
		circles.Add(sceneCircle);
		for (int i = 0; i + 1 < list_0.Count; i++)
		{
			if (i != list_0.Count - 2)
			{
				List<SceneLine> lines = drawingScene_0.Lines;
				SceneLine sceneLine = new SceneLine();
				val = list_0[i];
				sceneLine.X1 = val.X;
				val = list_0[i];
				sceneLine.Y1 = val.Y;
				val = list_0[i + 1];
				sceneLine.X2 = val.X;
				val = list_0[i + 1];
				sceneLine.Y2 = val.Y;
				sceneLine.Layer = "HT_manh";
				lines.Add(sceneLine);
			}
			else
			{
				val = list_0[i];
				double x = val.X;
				val = list_0[i];
				double y = val.Y;
				val = list_0[i + 1];
				double x2 = val.X;
				val = list_0[i + 1];
				tu2cKNXQ7ci(drawingScene_0, x, y, x2, val.Y, double_0 * 1.4, "HT_manh");
			}
		}
	}

	private static void dXecaILsXWj(Stair2DDrawingResult stair2DDrawingResult_0, object object_1, Stair2DRebarConfig stair2DRebarConfig_0, List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> list_0, Func<Point, Point> func_0, double double_0, double double_1, double double_2, int int_0, int int_1, int int_2, int int_3)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item in list_0.Where((StairFootprintHelper.XTEcbDhxh0e12LTdepbK it) => !it.l87hx6lLV7q))
		{
			Point val = new Point(0.0 - item.Direction.Y, item.Direction.X);
			Point point_ = func_0(new Point(item.N2Hhxw1E94J.X - item.Direction.X * 160.0 + val.X * (item.Width * 0.18), item.N2Hhxw1E94J.Y - item.Direction.Y * 160.0 + val.Y * (item.Width * 0.18)));
			Point point_2 = func_0(new Point(item.N2Hhxw1E94J.X + item.Direction.X * (item.Depth + 160.0) + val.X * (item.Width * 0.18), item.N2Hhxw1E94J.Y + item.Direction.Y * (item.Depth + 160.0) + val.Y * (item.Width * 0.18)));
			eJWcay7biAj(stair2DDrawingResult_0, stair2DRebarConfig_0, num, point_, point_2, double_0, double_1, double_2, int_0, int_1, int_2, int_3);
			num++;
		}
	}

	private static void eJWcay7biAj(Stair2DDrawingResult stair2DDrawingResult_0, Stair2DRebarConfig stair2DRebarConfig_0, int int_0, Point point_0, Point point_1, double double_0, double double_1, double double_2, int int_1, int int_2, int int_3, int int_4)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_078d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		string text = $"SEC_CUT_{int_0}";
		StairPlanPoint planElementOffset = stair2DRebarConfig_0.GetPlanElementOffset(text);
		double num = planElementOffset.X * double_2;
		double num2 = planElementOffset.Y * double_2;
		Point segStartScene = new Point(point_0.X + num, point_0.Y + num2);
		Point segEndScene = new Point(point_1.X + num, point_1.Y + num2);
		double num3 = segEndScene.X - segStartScene.X;
		double num4 = segEndScene.Y - segStartScene.Y;
		double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
		double XjihioED3p3 = ((num5 <= 0.001) ? 1.0 : (num3 / num5));
		double ypphik9nMkr = ((num5 <= 0.001) ? 0.0 : (num4 / num5));
		double nx = 0.0 - ypphik9nMkr;
		double ny = XjihioED3p3;
		Point swXhi4q07VE = new Point(0.5 * (segStartScene.X + segEndScene.X), 0.5 * (segStartScene.Y + segEndScene.Y));
		double OJvhiF9Wars = -0.5 * num5;
		double F6QhiYGM5Hg = 0.5 * num5;
		double MTGhiAh9l9G = 0.35 * double_1;
		Action<Point, Point> action = (Point p1, Point p2) =>
		{
			double num19 = (p1.X - swXhi4q07VE.X) * nx + (p1.Y - swXhi4q07VE.Y) * ny;
			double num20 = (p2.X - swXhi4q07VE.X) * nx + (p2.Y - swXhi4q07VE.Y) * ny;
			double num21 = (p1.X - swXhi4q07VE.X) * XjihioED3p3 + (p1.Y - swXhi4q07VE.Y) * ypphik9nMkr;
			double num22 = (p2.X - swXhi4q07VE.X) * XjihioED3p3 + (p2.Y - swXhi4q07VE.Y) * ypphik9nMkr;
			if (!(Math.Abs(num19) > MTGhiAh9l9G))
			{
				if (num21 < OJvhiF9Wars)
				{
					OJvhiF9Wars = num21;
				}
				if (num21 > F6QhiYGM5Hg)
				{
					F6QhiYGM5Hg = num21;
				}
			}
			if (!(Math.Abs(num20) > MTGhiAh9l9G))
			{
				if (num22 < OJvhiF9Wars)
				{
					OJvhiF9Wars = num22;
				}
				if (num22 > F6QhiYGM5Hg)
				{
					F6QhiYGM5Hg = num22;
				}
			}
			if ((!(num19 >= 0.0) && !(num20 <= 0.0)) || (num19 > 0.0 && num20 < 0.0))
			{
				double num23 = (0.0 - num19) / (num20 - num19);
				double num24 = num21 + num23 * (num22 - num21);
				if (num24 < OJvhiF9Wars)
				{
					OJvhiF9Wars = num24;
				}
				if (num24 > F6QhiYGM5Hg)
				{
					F6QhiYGM5Hg = num24;
				}
			}
		};
		int num6 = Math.Min(int_2, scene.Polys.Count);
		for (int num7 = Math.Max(0, int_1); num7 < num6; num7++)
		{
			ScenePolyline scenePolyline = scene.Polys[num7];
			if (scenePolyline != null && !scenePolyline.Symbol && scenePolyline.gl8sm2foyLO != null && scenePolyline.gl8sm2foyLO.Count >= 2 && (!(scenePolyline.Layer != "HT_net thay") || !(scenePolyline.Layer != "HT_manh")))
			{
				int count = scenePolyline.gl8sm2foyLO.Count;
				for (int num8 = 0; num8 < count - 1; num8++)
				{
					action(scenePolyline.gl8sm2foyLO[num8], scenePolyline.gl8sm2foyLO[num8 + 1]);
				}
				if (scenePolyline.kjdsmf7ri0R && count >= 3)
				{
					action(scenePolyline.gl8sm2foyLO[count - 1], scenePolyline.gl8sm2foyLO[0]);
				}
			}
		}
		int num9 = Math.Min(int_4, scene.Lines.Count);
		for (int num10 = Math.Max(0, int_3); num10 < num9; num10++)
		{
			SceneLine sceneLine = scene.Lines[num10];
			if (sceneLine != null && !sceneLine.Symbol && (!(sceneLine.Layer != "HT_net thay") || !(sceneLine.Layer != "HT_manh")))
			{
				action(new Point(sceneLine.X1, sceneLine.Y1), new Point(sceneLine.X2, sceneLine.Y2));
			}
		}
		double num11 = 4.2 * double_1;
		OJvhiF9Wars -= num11;
		F6QhiYGM5Hg += num11;
		segStartScene = new Point(swXhi4q07VE.X + XjihioED3p3 * OJvhiF9Wars, swXhi4q07VE.Y + ypphik9nMkr * OJvhiF9Wars);
		segEndScene = new Point(swXhi4q07VE.X + XjihioED3p3 * F6QhiYGM5Hg, swXhi4q07VE.Y + ypphik9nMkr * F6QhiYGM5Hg);
		double num12 = 3.2 * double_1;
		scene.Lines.Add(new SceneLine
		{
			X1 = segStartScene.X,
			Y1 = segStartScene.Y,
			X2 = segEndScene.X,
			Y2 = segEndScene.Y,
			Layer = "HT_grid",
			fswsmQdDQEI = "CENTER",
			Symbol = true
		});
		tu2cKNXQ7ci(scene, segStartScene.X, segStartScene.Y, segStartScene.X + nx * num12, segStartScene.Y + ny * num12, double_1 * 1.15, "HT_Name");
		tu2cKNXQ7ci(scene, segEndScene.X, segEndScene.Y, segEndScene.X + nx * num12, segEndScene.Y + ny * num12, double_1 * 1.15, "HT_Name");
		double num13 = nx * (num12 + 1.4 * double_1 + Math.Abs(nx) * double_0 * 1.05);
		double num14 = ny * (num12 + 1.4 * double_1 + Math.Abs(ny) * double_0 * 0.25);
		scene.Texts.Add(new SceneText
		{
			X = segStartScene.X + num13,
			Y = segStartScene.Y + num14,
			Text = $"{int_0}-{int_0}",
			Height = double_0 * 0.9,
			Layer = "HT_Name",
			Align = "CENTER"
		});
		scene.Texts.Add(new SceneText
		{
			X = segEndScene.X + num13,
			Y = segEndScene.Y + num14,
			Text = $"{int_0}-{int_0}",
			Height = double_0 * 0.9,
			Layer = "HT_Name",
			Align = "CENTER"
		});
		double num15 = Math.Min(segStartScene.X, segEndScene.X) - 3.5 * double_1;
		double num16 = Math.Max(segStartScene.X, segEndScene.X) + 3.5 * double_1;
		double num17 = Math.Min(segStartScene.Y, segEndScene.Y) - 3.5 * double_1;
		double num18 = Math.Max(segStartScene.Y, segEndScene.Y) + 3.5 * double_1;
		stair2DDrawingResult_0.PlanElementHandles.Add(new PlanElementHandle
		{
			ElementKey = text,
			DisplayTitle = $"Vết mặt cắt {int_0}-{int_0} (Kéo để dịch vị trí)",
			ConstrainAxis = "XY",
			PlanScaleRatio = double_2,
			SegStartScene = segStartScene,
			SegEndScene = segEndScene,
			HitBoundsMm = new Rect(num15, num17, Math.Max(6.0 * double_1, num16 - num15), Math.Max(6.0 * double_1, num18 - num17))
		});
	}

	private static Rect TyxcaSZDw5A(Stair2DDrawingResult stair2DDrawingResult_0, StairSectionData stairSectionData_0, Stair2DRebarConfig stair2DRebarConfig_0, double double_0, double double_1, double double_2)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c15: Unknown result type (might be due to invalid IL or missing references)
		//IL_1090: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d17: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_182a: Unknown result type (might be due to invalid IL or missing references)
		//IL_164f: Unknown result type (might be due to invalid IL or missing references)
		//IL_185c: Unknown result type (might be due to invalid IL or missing references)
		//IL_182f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1654: Unknown result type (might be due to invalid IL or missing references)
		//IL_1680: Unknown result type (might be due to invalid IL or missing references)
		//IL_1686: Unknown result type (might be due to invalid IL or missing references)
		//IL_1688: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_129b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1305: Unknown result type (might be due to invalid IL or missing references)
		//IL_1307: Unknown result type (might be due to invalid IL or missing references)
		//IL_1325: Unknown result type (might be due to invalid IL or missing references)
		//IL_133a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef1: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		double height = 2.6 * double_2;
		bool S9ZheVBOj9P = string.Equals(stairSectionData_0.Direction, "R_TO_L", StringComparison.OrdinalIgnoreCase);
		StairFlightStations c = StairRebarLayoutBuilder.gAncaHi6UZZ(stairSectionData_0);
		Func<double, double> z0vhesjWOus = (double u) => c.kxAcgwBuBeo(double_0, u, S9ZheVBOj9P);
		Func<double, double> ICpheHSVxGN = (double z) => double_1 + z;
		Func<StairPlanPoint, Point> func = (StairPlanPoint pt) =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			return new Point(z0vhesjWOus(pt.X), ICpheHSVxGN(pt.Y));
		};
		if (c.ConcreteOutline.Count >= 3)
		{
			scene.Polys.Add(new ScenePolyline
			{
				gl8sm2foyLO = c.ConcreteOutline.Select(func).ToList(),
				kjdsmf7ri0R = true,
				Layer = "HT_net thay"
			});
		}
		foreach (Tuple<StairPlanPoint, StairPlanPoint> extraConcreteLine in c.ExtraConcreteLines)
		{
			Point val = func(extraConcreteLine.Item1);
			Point val2 = func(extraConcreteLine.Item2);
			scene.Lines.Add(new SceneLine
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Layer = "HT_net thay"
			});
		}
		foreach (Tuple<double, double, double> breakLine in c.BreakLines)
		{
			zaFcKjQiolD(scene, z0vhesjWOus(breakLine.Item1), ICpheHSVxGN(breakLine.Item2), ICpheHSVxGN(breakLine.Item3), double_2);
		}
		foreach (List<StairPlanPoint> brickHatchPolygon in c.BrickHatchPolygons)
		{
			if (brickHatchPolygon != null && brickHatchPolygon.Count >= 3)
			{
				scene.Polys.Add(new ScenePolyline
				{
					gl8sm2foyLO = brickHatchPolygon.Select(func).ToList(),
					kjdsmf7ri0R = true,
					Fill = "HATCH_BRICK",
					Layer = "HT_manh"
				});
			}
		}
		foreach (Tuple<StairPlanPoint, StairPlanPoint> brickLine in c.BrickLines)
		{
			Point val3 = func(brickLine.Item1);
			Point val4 = func(brickLine.Item2);
			scene.Lines.Add(new SceneLine
			{
				X1 = val3.X,
				Y1 = val3.Y,
				X2 = val4.X,
				Y2 = val4.Y,
				Layer = "HT_manh"
			});
		}
		foreach (Tuple<StairPlanPoint, StairPlanPoint> finishLine in c.FinishLines)
		{
			Point val5 = func(finishLine.Item1);
			Point val6 = func(finishLine.Item2);
			scene.Lines.Add(new SceneLine
			{
				X1 = val5.X,
				Y1 = val5.Y,
				X2 = val6.X,
				Y2 = val6.Y,
				Layer = "HT_manh"
			});
		}
		foreach (List<StairPlanPoint> finishPolygon in c.FinishPolygons)
		{
			scene.Polys.Add(new ScenePolyline
			{
				gl8sm2foyLO = finishPolygon.Select(func).ToList(),
				kjdsmf7ri0R = true,
				Layer = "HT_manh"
			});
		}
		string text = $"MC_{stairSectionData_0.SectionIndex}";
		if (stair2DRebarConfig_0 != null && string.Equals(stair2DRebarConfig_0.DcnProfileMode, "CUSTOM", StringComparison.OrdinalIgnoreCase) && stair2DRebarConfig_0.CustomDcnSectionPointsLocal != null && stair2DRebarConfig_0.CustomDcnSectionPointsLocal.Count >= 2 && (string.IsNullOrWhiteSpace(stair2DRebarConfig_0.DcnPickedSectionBlockKey) || string.Equals(stair2DRebarConfig_0.DcnPickedSectionBlockKey, text, StringComparison.OrdinalIgnoreCase)))
		{
			uaWcaWD9wEg(scene, stair2DRebarConfig_0, double_0, double_1);
		}
		double num = Math.Max(16.0, Math.Min(50.0, stair2DRebarConfig_0.CoverMm));
		int int_ = ((stair2DDrawingResult_0.Sections == null || stair2DDrawingResult_0.Sections.Count <= 0) ? 1 : stair2DDrawingResult_0.Sections.Count);
		List<double> collection = new List<double>
		{
			0.0 - c.DwBotMm - c.HLd + num,
			0.0 - c.DwBotMm - c.HLd + num + 9.0,
			0.0 - c.DwBotMm - num - 9.0,
			0.0 - c.DwBotMm - num,
			c.Rise - c.HLd + num,
			c.Rise - c.HLd + num + 9.0,
			c.Rise - num - 9.0,
			c.Rise - num
		};
		HashSet<int> hashSet = new HashSet<int>();
		for (int num2 = 0; num2 < stairSectionData_0.LongitudinalBars.Count; num2++)
		{
			StairPlanRebarOverride hFwTolcpKwU6BPGhtu55 = stairSectionData_0.LongitudinalBars[num2];
			if (hFwTolcpKwU6BPGhtu55.Points == null || hFwTolcpKwU6BPGhtu55.Points.Count < 2)
			{
				continue;
			}
			List<Point> list = hFwTolcpKwU6BPGhtu55.Points.Select(func).ToList();
			bool flag = string.Equals(hFwTolcpKwU6BPGhtu55.Role, "BOT_BEAM_STIRRUP", StringComparison.OrdinalIgnoreCase) || string.Equals(hFwTolcpKwU6BPGhtu55.Role, "TOP_BEAM_STIRRUP", StringComparison.OrdinalIgnoreCase);
			bool flag2 = string.Equals(hFwTolcpKwU6BPGhtu55.Role, "ZIGZAG_STIRRUP", StringComparison.OrdinalIgnoreCase) | flag;
			scene.Polys.Add(new ScenePolyline
			{
				gl8sm2foyLO = list,
				kjdsmf7ri0R = false,
				Layer = ((!flag2) ? "HT_thep chu" : "HT_thep dai")
			});
			string rebarKey = $"{text}_BAR_{hFwTolcpKwU6BPGhtu55.Role}_{num2}";
			string overrideKey = ((!string.IsNullOrWhiteSpace(hFwTolcpKwU6BPGhtu55.OverrideKey)) ? hFwTolcpKwU6BPGhtu55.OverrideKey : (text + ":" + hFwTolcpKwU6BPGhtu55.Role));
			StairRebarLayoutBuilder.Giecaxgcmp2(hFwTolcpKwU6BPGhtu55.Points, out var _, out var list_, out var _, out var int_3);
			StairRebarLayoutBuilder.aKBcaNBeyeu(stairSectionData_0, int_, hFwTolcpKwU6BPGhtu55.Role ?? string.Empty, bool_0: false, num, out var string_2, out var string_3, out var string_4, out var double_3);
			stair2DDrawingResult_0.SelectableRebars.Add(new StairRebarDefinition
			{
				RebarKey = rebarKey,
				BlockKey = text,
				OverrideKey = overrideKey,
				Mark = hFwTolcpKwU6BPGhtu55.Mark,
				DiameterMm = hFwTolcpKwU6BPGhtu55.DiameterMm,
				SpacingMm = hFwTolcpKwU6BPGhtu55.SpacingMm,
				SpecText = hFwTolcpKwU6BPGhtu55.SpecLabel,
				Role = (hFwTolcpKwU6BPGhtu55.Role ?? string.Empty),
				Note = (string.IsNullOrWhiteSpace(hFwTolcpKwU6BPGhtu55.Note) ? $"Thép #{hFwTolcpKwU6BPGhtu55.Mark} ({stairSectionData_0.SectionTitle})" : hFwTolcpKwU6BPGhtu55.Note),
				IsDotGroup = false,
				LayerSide = string_2,
				SubLayerOrder = string_3,
				LandingZone = string_4,
				LandingSlabWorldZMm = double_3,
				BlockOriginScene = new Point(double_0, double_1),
				SectionTotalLenMm = c.TotalLen,
				SectionRightToLeft = S9ZheVBOj9P,
				LocalPointsUz = hFwTolcpKwU6BPGhtu55.Points.Select((StairPlanPoint p) => new StairPlanPoint(p.X, p.Y)).ToList(),
				SnapElevationsZ = new List<double>(collection),
				PointsScene = list.ToList(),
				SegmentLengthsMm = list_,
				TotalLengthMm = int_3
			});
			for (int num3 = 0; num3 + 1 < list.Count; num3++)
			{
				stair2DDrawingResult_0.RebarTargets.Add(new StairRebarTagAnchor
				{
					RebarKey = rebarKey,
					BlockKey = text,
					Mark = hFwTolcpKwU6BPGhtu55.Mark,
					SpecText = hFwTolcpKwU6BPGhtu55.SpecLabel,
					IsDot = false,
					SegStartScene = list[num3],
					SegEndScene = list[num3 + 1],
					BlockOriginScene = new Point(double_0, double_1),
					DefaultCircleOnRight = hFwTolcpKwU6BPGhtu55.CircleOnRight
				});
			}
			if (flag || hashSet.Contains(hFwTolcpKwU6BPGhtu55.Mark))
			{
				continue;
			}
			hashSet.Add(hFwTolcpKwU6BPGhtu55.Mark);
			string text2 = text + "_BAR_" + hFwTolcpKwU6BPGhtu55.Role;
			if (!stair2DRebarConfig_0.IsTagHidden(text2))
			{
				Point point_ = ((hFwTolcpKwU6BPGhtu55.PickPoint == null) ? ElbcKTAMgOp(list) : func(hFwTolcpKwU6BPGhtu55.PickPoint));
				StairPlanPoint tagPickOverride = stair2DRebarConfig_0.GetTagPickOverride(text2);
				if (tagPickOverride != null)
				{
					point_ = new Point(double_0 + tagPickOverride.X, double_1 + tagPickOverride.Y);
				}
				Point value = (Point)((hFwTolcpKwU6BPGhtu55.ShelfPoint != null) ? func(hFwTolcpKwU6BPGhtu55.ShelfPoint) : new Point(point_.X - 180.0, point_.Y + 180.0));
				StairPlanPoint tagOffset = stair2DRebarConfig_0.GetTagOffset(text2);
				tZ9cKlRyBiR(point_1: new Point(value.X + tagOffset.X, value.Y + tagOffset.Y), stair2DDrawingResult_0: stair2DDrawingResult_0, point_0: point_, string_0: hFwTolcpKwU6BPGhtu55.SpecLabel, int_0: hFwTolcpKwU6BPGhtu55.Mark, bool_0: hFwTolcpKwU6BPGhtu55.CircleOnRight, list_0: null, double_0: double_2, string_1: text2, string_2: text, nullable_0: value, bool_1: false, bool_2: false, nullable_1: new Point(double_0, double_1));
			}
		}
		for (int num4 = 0; num4 < stairSectionData_0.DistributionGroups.Count; num4++)
		{
			StairSectionRebarOverride stairSectionRebarOverride2 = stairSectionData_0.DistributionGroups[num4];
			double r = Math.Max(7.0, (double)stairSectionRebarOverride2.DiameterMm * 0.9);
			string text3 = ((!string.IsNullOrWhiteSpace(stairSectionRebarOverride2.ZoneRole)) ? stairSectionRebarOverride2.ZoneRole : $"DIST_{num4}");
			string rebarKey2 = $"{text}_DOTS_{text3}_{num4}";
			string overrideKey2 = (string.IsNullOrWhiteSpace(stairSectionRebarOverride2.OverrideKey) ? (text + ":" + text3) : stairSectionRebarOverride2.OverrideKey);
			List<Point> list2 = new List<Point>();
			foreach (StairPlanPoint dotCenter in stairSectionRebarOverride2.DotCenters)
			{
				Point val7 = func(dotCenter);
				list2.Add(val7);
				scene.Circles.Add(new SceneCircle
				{
					CX = val7.X,
					CY = val7.Y,
					R = r,
					Fill = "#FF5252",
					Layer = "HT_thep chu",
					Symbol = true,
					DcPsm7lB4LY = true
				});
				stair2DDrawingResult_0.CadBlocks.Add(new CadBlockInsertData
				{
					BlockName = "HT_block_THEP",
					X = val7.X,
					Y = val7.Y,
					Scale = 11.5,
					Layer = "HT_thep chu"
				});
				stair2DDrawingResult_0.RebarTargets.Add(new StairRebarTagAnchor
				{
					RebarKey = rebarKey2,
					BlockKey = text,
					Mark = stairSectionRebarOverride2.Mark,
					SpecText = stairSectionRebarOverride2.SpecLabel,
					IsDot = true,
					DotCenterScene = val7,
					BlockOriginScene = new Point(double_0, double_1),
					DefaultCircleOnRight = stairSectionRebarOverride2.CircleOnRight
				});
			}
			if (list2.Count > 0)
			{
				int num5 = Math.Max(400, (int)Math.Round(stairSectionRebarOverride2.BarLengthMm));
				StairRebarLayoutBuilder.aKBcaNBeyeu(stairSectionData_0, int_, text3, bool_0: true, num, out var string_5, out var string_6, out var string_7, out var double_4);
				stair2DDrawingResult_0.SelectableRebars.Add(new StairRebarDefinition
				{
					RebarKey = rebarKey2,
					BlockKey = text,
					OverrideKey = overrideKey2,
					Mark = stairSectionRebarOverride2.Mark,
					DiameterMm = stairSectionRebarOverride2.DiameterMm,
					SpacingMm = stairSectionRebarOverride2.SpacingMm,
					SpecText = stairSectionRebarOverride2.SpecLabel,
					Role = text3,
					Note = (string.IsNullOrWhiteSpace(stairSectionRebarOverride2.Note) ? ("Thép phân bố ngang (" + stairSectionData_0.SectionTitle + ")") : stairSectionRebarOverride2.Note),
					IsDotGroup = true,
					LayerSide = string_5,
					SubLayerOrder = string_6,
					LandingZone = string_7,
					LandingSlabWorldZMm = double_4,
					BlockOriginScene = new Point(double_0, double_1),
					SectionTotalLenMm = c.TotalLen,
					SectionRightToLeft = S9ZheVBOj9P,
					DotCentersScene = list2,
					SegmentLengthsMm = new List<int> { num5 },
					TotalLengthMm = num5
				});
			}
			if (!stairSectionRebarOverride2.ShowAutoTag || stairSectionRebarOverride2.PickPoints == null || stairSectionRebarOverride2.PickPoints.Count < 1)
			{
				continue;
			}
			string text4 = text + "_DIST_" + text3;
			if (stair2DRebarConfig_0.IsTagHidden(text4))
			{
				continue;
			}
			Point point_2 = func(stairSectionRebarOverride2.PickPoints[0]);
			StairPlanPoint tagPickOverride2 = stair2DRebarConfig_0.GetTagPickOverride(text4);
			if (tagPickOverride2 != null)
			{
				point_2 = new Point(double_0 + tagPickOverride2.X, double_1 + tagPickOverride2.Y);
			}
			List<Point> list3 = new List<Point>();
			for (int num6 = 1; num6 < stairSectionRebarOverride2.PickPoints.Count; num6++)
			{
				StairPlanPoint tagPickOverride3 = stair2DRebarConfig_0.GetTagPickOverride(text4, num6);
				if (tagPickOverride3 == null)
				{
					list3.Add(func(stairSectionRebarOverride2.PickPoints[num6]));
				}
				else
				{
					list3.Add(new Point(double_0 + tagPickOverride3.X, double_1 + tagPickOverride3.Y));
				}
			}
			Point value2 = (Point)((stairSectionRebarOverride2.ShelfPoint != null) ? func(stairSectionRebarOverride2.ShelfPoint) : new Point(point_2.X + 200.0, point_2.Y - 160.0));
			StairPlanPoint tagOffset2 = stair2DRebarConfig_0.GetTagOffset(text4);
			tZ9cKlRyBiR(point_1: new Point(value2.X + tagOffset2.X, value2.Y + tagOffset2.Y), stair2DDrawingResult_0: stair2DDrawingResult_0, point_0: point_2, string_0: stairSectionRebarOverride2.SpecLabel, int_0: stairSectionRebarOverride2.Mark, bool_0: stairSectionRebarOverride2.CircleOnRight, list_0: list3, double_0: double_2, string_1: text4, string_2: text, nullable_0: value2, bool_1: false, bool_2: true, nullable_1: new Point(double_0, double_1));
		}
		z4KcKLEu1Yf(stair2DDrawingResult_0, stair2DRebarConfig_0, text, double_0, double_1, double_2);
		if (!stairSectionData_0.IsZigzag)
		{
			double num7 = c.UKneeBot + 0.5 * (c.UKneeTop - c.UKneeBot);
			double double_5 = z0vhesjWOus(num7);
			double double_6 = ICpheHSVxGN(c.t56cg6EbxgS(num7));
			double double_7 = (S9ZheVBOj9P ? c.SinA : (0.0 - c.SinA));
			double cosA = c.CosA;
			DCxca8A4oPa(scene, double_5, double_6, double_7, cosA, c.Hs, double_2);
		}
		double num8 = Math.Min(z0vhesjWOus(0.0), z0vhesjWOus(c.TotalLen));
		double num9 = Math.Max(z0vhesjWOus(0.0), z0vhesjWOus(c.TotalLen));
		double num10 = c.UKneeBot - c.UBotBeamIn;
		double num11 = c.UTopBeamIn - c.UKneeTop;
		double num12 = c.Rise + c.DwTopMm;
		double num13 = 0.0 - c.DwBotMm - ((num10 > 20.0 && !stairSectionData_0.BotHasBeam) ? c.HLd : c.BhBot);
		double n0AsmoeEyRh = ICpheHSVxGN(num12 + 420.0);
		double num14 = ICpheHSVxGN(num12 + 580.0);
		double num15 = ICpheHSVxGN(num13 - 240.0);
		List<double> list4 = new List<double> { c.U0 };
		if (c.UBotBeamIn > 10.0)
		{
			list4.Add(c.UBotBeamIn);
		}
		if (!(num10 <= 10.0))
		{
			list4.Add(c.UKneeBot);
		}
		list4.Add(c.UKneeTop);
		if (!(num11 <= 10.0) && c.UTopBeamIn > c.UKneeTop + 10.0)
		{
			list4.Add(c.UTopBeamIn);
		}
		if (!(c.UEnd <= list4[list4.Count - 1] + 10.0))
		{
			list4.Add(c.UEnd);
		}
		for (int num16 = 0; num16 + 1 < list4.Count; num16++)
		{
			double num17 = list4[num16];
			double num18 = list4[num16 + 1];
			int num19 = (int)Math.Round(Math.Abs(num18 - num17));
			if (num19 >= 50)
			{
				double val8 = z0vhesjWOus(num17);
				double val9 = z0vhesjWOus(num18);
				scene.Dims.Add(new SceneDimension
				{
					X1 = Math.Min(val8, val9),
					Y1 = ICpheHSVxGN(num12),
					X2 = Math.Max(val8, val9),
					Y2 = ICpheHSVxGN(num12),
					N0AsmoeEyRh = n0AsmoeEyRh,
					Orientation = "H",
					Layer = "HT_dim",
					Text = num19.ToString(CultureInfo.InvariantCulture)
				});
			}
		}
		scene.Dims.Add(new SceneDimension
		{
			X1 = num8,
			Y1 = ICpheHSVxGN(num12),
			X2 = num9,
			Y2 = ICpheHSVxGN(num12),
			N0AsmoeEyRh = num14,
			Orientation = "H",
			Layer = "HT_dim",
			Text = ((int)Math.Round(c.TotalLen)).ToString(CultureInfo.InvariantCulture)
		});
		List<double> list5 = new List<double> { c.U0 };
		if (c.UBotBeamIn > 10.0)
		{
			list5.Add(c.UBotBeamIn);
		}
		if (!(num10 <= 20.0) && !stairSectionData_0.IsZigzag)
		{
			list5.Add(c.HasWinderBot ? c.UVStepOut : c.USoffitBot);
		}
		if (num11 > 20.0 && !stairSectionData_0.IsZigzag)
		{
			list5.Add(c.USoffitTop);
		}
		if (!(c.UTopBeamIn <= list5[list5.Count - 1] + 20.0))
		{
			list5.Add(c.UTopBeamIn);
		}
		if (c.UEnd > list5[list5.Count - 1] + 20.0)
		{
			list5.Add(c.UEnd);
		}
		for (int num20 = 0; num20 + 1 < list5.Count; num20++)
		{
			double num21 = list5[num20];
			double num22 = list5[num20 + 1];
			int num23 = (int)Math.Round(Math.Abs(num22 - num21));
			if (num23 >= 50)
			{
				double val10 = z0vhesjWOus(num21);
				double val11 = z0vhesjWOus(num22);
				scene.Dims.Add(new SceneDimension
				{
					X1 = Math.Min(val10, val11),
					Y1 = ICpheHSVxGN(0.0 - c.DwBotMm - c.HLd),
					X2 = Math.Max(val10, val11),
					Y2 = ICpheHSVxGN(0.0 - c.DwBotMm - c.HLd),
					N0AsmoeEyRh = num15,
					Orientation = "H",
					Layer = "HT_dim",
					Text = num23.ToString(CultureInfo.InvariantCulture)
				});
			}
		}
		double num24 = num14 + 210.0;
		if (!string.IsNullOrWhiteSpace(stairSectionData_0.GridBotLabel))
		{
			double num25 = ((stairSectionData_0.BotHasBeam && c.UBotBeamIn > 10.0) ? z0vhesjWOus(0.5 * c.UBotBeamIn) : z0vhesjWOus(c.UBotBeamIn));
			zdIcK9nDPJ6(stair2DDrawingResult_0, num25, num15 - 40.0, num25, num24, stairSectionData_0.GridBotLabel, bool_0: true, double_2);
		}
		if (!string.IsNullOrWhiteSpace(stairSectionData_0.GridTopLabel))
		{
			double num26 = c.UEnd - c.UTopBeamIn;
			double num27 = ((stairSectionData_0.TopHasBeam && num26 > 10.0) ? z0vhesjWOus(c.UEnd - 0.5 * num26) : z0vhesjWOus(c.UTopBeamIn));
			zdIcK9nDPJ6(stair2DDrawingResult_0, num27, num15 - 40.0, num27, num24, stairSectionData_0.GridTopLabel, bool_0: true, double_2);
		}
		double n0AsmoeEyRh2 = num8 - 210.0;
		double n0AsmoeEyRh3 = num8 - 350.0;
		double num28 = ((!c.HasWinderBot) ? 0.0 : (0.0 - c.DwBotMm));
		scene.Dims.Add(new SceneDimension
		{
			X1 = num8,
			Y1 = ICpheHSVxGN(num28),
			X2 = num8,
			Y2 = ICpheHSVxGN(num12),
			N0AsmoeEyRh = n0AsmoeEyRh3,
			Orientation = "V",
			Layer = "HT_dim",
			Text = ((int)Math.Round(num12 - num28)).ToString(CultureInfo.InvariantCulture)
		});
		if (c.HasWinderBot && !(c.DwBotMm <= 10.0))
		{
			scene.Dims.Add(new SceneDimension
			{
				X1 = num8,
				Y1 = ICpheHSVxGN(0.0 - c.DwBotMm),
				X2 = num8,
				Y2 = ICpheHSVxGN(0.0),
				N0AsmoeEyRh = n0AsmoeEyRh2,
				Orientation = "V",
				Layer = "HT_dim",
				Text = ((int)Math.Round(c.DwBotMm)).ToString(CultureInfo.InvariantCulture)
			});
		}
		scene.Dims.Add(new SceneDimension
		{
			X1 = num8,
			Y1 = ICpheHSVxGN(0.0),
			X2 = num8,
			Y2 = ICpheHSVxGN(c.Rise),
			N0AsmoeEyRh = n0AsmoeEyRh2,
			Orientation = "V",
			Layer = "HT_dim",
			Text = ((int)Math.Round(c.Rise)).ToString(CultureInfo.InvariantCulture)
		});
		if (!(c.DwTopMm <= 10.0))
		{
			scene.Dims.Add(new SceneDimension
			{
				X1 = num8,
				Y1 = ICpheHSVxGN(c.Rise),
				X2 = num8,
				Y2 = ICpheHSVxGN(num12),
				N0AsmoeEyRh = n0AsmoeEyRh2,
				Orientation = "V",
				Layer = "HT_dim",
				Text = ((int)Math.Round(c.DwTopMm)).ToString(CultureInfo.InvariantCulture)
			});
		}
		double double_8 = num8 - 540.0;
		if (!c.HasWinderBot || c.DwBotMm <= 10.0)
		{
			xoQcKMwt6wU(stair2DDrawingResult_0, double_8, ICpheHSVxGN(0.0), stairSectionData_0.ElevStartMm, stairSectionData_0.BotFloorLabel, double_2);
		}
		else
		{
			xoQcKMwt6wU(stair2DDrawingResult_0, double_8, ICpheHSVxGN(0.0 - c.DwBotMm), stairSectionData_0.ElevStartMm - c.DwBotMm, stairSectionData_0.BotFloorLabel, double_2);
			xoQcKMwt6wU(stair2DDrawingResult_0, double_8, ICpheHSVxGN(0.0), stairSectionData_0.ElevStartMm, string.Empty, double_2);
		}
		xoQcKMwt6wU(stair2DDrawingResult_0, double_8, ICpheHSVxGN(c.Rise), stairSectionData_0.ElevEndMm, (c.DwTopMm > 10.0) ? string.Empty : stairSectionData_0.TopFloorLabel, double_2);
		if (c.DwTopMm > 10.0)
		{
			xoQcKMwt6wU(stair2DDrawingResult_0, double_8, ICpheHSVxGN(num12), stairSectionData_0.ElevEndMm + c.DwTopMm, stairSectionData_0.TopFloorLabel, double_2);
		}
		double num29 = num15 - 180.0;
		scene.Texts.Add(new SceneText
		{
			X = 0.5 * (num8 + num9),
			Y = num29,
			Text = $"{stairSectionData_0.SectionTitle} (TL 1:{stair2DDrawingResult_0.BaseScale})",
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER",
			Underline = true
		});
		S1ocKHipjNg(stair2DDrawingResult_0, stair2DRebarConfig_0, text, double_0, double_1, 1.0, double_2);
		return new Rect(num8 - 620.0, num29 - 90.0, num9 - num8 + 840.0, num24 - num29 + 220.0);
	}

	private static void uaWcaWD9wEg(DrawingScene drawingScene_0, Stair2DRebarConfig stair2DRebarConfig_0, double double_0, double double_1)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		if (drawingScene_0 == null || stair2DRebarConfig_0?.CustomDcnSectionPointsLocal == null || stair2DRebarConfig_0.CustomDcnSectionPointsLocal.Count < 2)
		{
			return;
		}
		List<Point> list = stair2DRebarConfig_0.CustomDcnSectionPointsLocal.Where((StairPlanPoint p) => p != null).Select((Func<StairPlanPoint, Point>)((StairPlanPoint p) =>
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(double_0 + p.X, double_1 + p.Y);
		})).ToList();
		if (list.Count < 2)
		{
			return;
		}
		double num = 300.0;
		if (stair2DRebarConfig_0.CustomDcnSegments != null && stair2DRebarConfig_0.CustomDcnSegments.Count > 0 && stair2DRebarConfig_0.CustomDcnSegments[0].HeightMm > 50.0)
		{
			num = stair2DRebarConfig_0.CustomDcnSegments[0].HeightMm;
		}
		int num2 = list.Count - 1;
		Vector[] array = new Vector[num2];
		Vector[] array2 = new Vector[num2];
		Point val = list[num2];
		double x = val.X;
		val = list[0];
		bool flag = x >= val.X;
		for (int num3 = 0; num3 < num2; num3++)
		{
			val = list[num3 + 1];
			double x2 = val.X;
			val = list[num3];
			double num4 = x2 - val.X;
			val = list[num3 + 1];
			double y = val.Y;
			val = list[num3];
			double num5 = y - val.Y;
			double num6 = Math.Max(1.0, Math.Sqrt(num4 * num4 + num5 * num5));
			Vector val2 = (array[num3] = new Vector(num4 / num6, num5 / num6));
			Vector val3 = ((!flag) ? new Vector(0.0 - val2.Y, val2.X) : new Vector(val2.Y, 0.0 - val2.X));
			if (!(val3.Y <= 0.0))
			{
				val3 = -val3;
			}
			array2[num3] = val3;
		}
		Point[] array3 = new Point[num2 + 1];
		if (Math.Abs(array[0].X) <= 0.25)
		{
			val = list[0];
			double num7 = val.X + num * array2[0].X;
			val = list[0];
			array3[0] = new Point(num7, val.Y + num * array2[0].Y);
		}
		else
		{
			double num8 = num / Math.Abs(array[0].X);
			val = list[0];
			double x3 = val.X;
			val = list[0];
			array3[0] = new Point(x3, val.Y - num8);
		}
		if (!(Math.Abs(array[num2 - 1].X) > 0.25))
		{
			val = list[num2];
			double num9 = val.X + num * array2[num2 - 1].X;
			val = list[num2];
			array3[num2] = new Point(num9, val.Y + num * array2[num2 - 1].Y);
		}
		else
		{
			double num10 = num / Math.Abs(array[num2 - 1].X);
			val = list[num2];
			double x4 = val.X;
			val = list[num2];
			array3[num2] = new Point(x4, val.Y - num10);
		}
		for (int num11 = 1; num11 < num2; num11++)
		{
			val = list[num11];
			double num12 = val.X + num * array2[num11 - 1].X;
			val = list[num11];
			Point val4 = new Point(num12, val.Y + num * array2[num11 - 1].Y);
			val = list[num11];
			double num13 = val.X + num * array2[num11].X;
			val = list[num11];
			Point val5 = new Point(num13, val.Y + num * array2[num11].Y);
			double num14 = array[num11 - 1].X * array[num11].Y - array[num11 - 1].Y * array[num11].X;
			if (!(Math.Abs(num14) <= 0.0001))
			{
				double val6 = ((val5.X - val4.X) * array[num11].Y - (val5.Y - val4.Y) * array[num11].X) / num14;
				val6 = Math.Max((0.0 - num) * 2.5, Math.Min(num * 2.5, val6));
				array3[num11] = new Point(val4.X + val6 * array[num11 - 1].X, val4.Y + val6 * array[num11 - 1].Y);
			}
			else
			{
				array3[num11] = val4;
			}
		}
		for (int num15 = 0; num15 < num2; num15++)
		{
			List<SceneLine> lines = drawingScene_0.Lines;
			SceneLine sceneLine = new SceneLine();
			val = list[num15];
			sceneLine.X1 = val.X;
			val = list[num15];
			sceneLine.Y1 = val.Y;
			val = list[num15 + 1];
			sceneLine.X2 = val.X;
			val = list[num15 + 1];
			sceneLine.Y2 = val.Y;
			sceneLine.Layer = "HT_net khuat";
			sceneLine.fswsmQdDQEI = "DASHED";
			lines.Add(sceneLine);
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = array3[num15].X,
				Y1 = array3[num15].Y,
				X2 = array3[num15 + 1].X,
				Y2 = array3[num15 + 1].Y,
				Layer = "HT_net khuat",
				fswsmQdDQEI = "DASHED"
			});
		}
		for (int num16 = 0; num16 <= num2; num16++)
		{
			List<SceneLine> lines2 = drawingScene_0.Lines;
			SceneLine sceneLine2 = new SceneLine();
			val = list[num16];
			sceneLine2.X1 = val.X;
			val = list[num16];
			sceneLine2.Y1 = val.Y;
			sceneLine2.X2 = array3[num16].X;
			sceneLine2.Y2 = array3[num16].Y;
			sceneLine2.Layer = "HT_net khuat";
			sceneLine2.fswsmQdDQEI = "DASHED";
			lines2.Add(sceneLine2);
		}
	}

	private static void DCxca8A4oPa(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		double num = double_0 + double_2 * double_4;
		double num2 = double_1 + double_3 * double_4;
		double num3 = 0.0 - double_3;
		double num4 = 65.0;
		double num5 = double_0 - num3 * num4;
		double num6 = double_1 - double_2 * num4;
		double num7 = num - num3 * num4;
		double num8 = num2 - double_2 * num4;
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = num5,
			Y2 = num6,
			Layer = "HT_dim"
		});
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = num,
			Y1 = num2,
			X2 = num7,
			Y2 = num8,
			Layer = "HT_dim"
		});
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = num5 - double_2 * 25.0,
			Y1 = num6 - double_3 * 25.0,
			X2 = num7 + double_2 * 25.0,
			Y2 = num8 + double_3 * 25.0,
			Layer = "HT_dim"
		});
		Point[] array = new Point[2]
		{
			new Point(num5, num6),
			new Point(num7, num8)
		};
		for (int i = 0; i < array.Length; i++)
		{
			Point val = array[i];
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = val.X - (num3 + double_2) * 14.0,
				Y1 = val.Y - (double_2 + double_3) * 14.0,
				X2 = val.X + (num3 + double_2) * 14.0,
				Y2 = val.Y + (double_2 + double_3) * 14.0,
				Layer = "HT_dim"
			});
		}
		double x = 0.5 * (num5 + num7) - num3 * 28.0;
		double y = 0.5 * (num6 + num8) - double_2 * 28.0;
		drawingScene_0.Texts.Add(new SceneText
		{
			X = x,
			Y = y,
			Text = ((int)Math.Round(double_4)).ToString(CultureInfo.InvariantCulture),
			Height = 1.85 * double_5 * 0.9,
			Layer = "HT_dim",
			Align = "CENTER"
		});
	}

	internal static void HdDca5Ydg7m(StairLayout stairLayout_0, Stair2DRebarConfig stair2DRebarConfig_0, int int_0, out PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, out PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0)
	{
		if (stair2DRebarConfig_0 == null)
		{
			stair2DRebarConfig_0 = new Stair2DRebarConfig();
		}
		double num = Math.Max(150.0, stairLayout_0?.LandingBeamWidthMm ?? 200.0);
		double num2 = Math.Max(200.0, stairLayout_0?.LandingBeamHeightMm ?? 300.0);
		double coverMm = Math.Max(15.0, stair2DRebarConfig_0.CoverMm);
		string beamName = (string.IsNullOrWhiteSpace(stair2DRebarConfig_0.BeamName) ? "DCN" : stair2DRebarConfig_0.BeamName.Trim());
		Stair2DRebarConfig.ParseCountSpec(stair2DRebarConfig_0.BeamTopSpec, 2, 16, out var count, out var diaMm);
		Stair2DRebarConfig.ParseCountSpec(stair2DRebarConfig_0.BeamBotSpec, 2, 16, out var count2, out var diaMm2);
		Stair2DRebarConfig.ParseSpacingSpec(stair2DRebarConfig_0.BeamStirrupSpec, 8, 150.0, out var diaMm3, out var spacingMm);
		Stair2DRebarConfig.ParseCountSpec(stair2DRebarConfig_0.DcnTopAddSpec, 2, diaMm, out var count3, out var diaMm4);
		Stair2DRebarConfig.ParseCountSpec(stair2DRebarConfig_0.DcnBotAddSpec, 2, diaMm2, out var count4, out var diaMm5);
		bool enableDcnTopAddRebar = stair2DRebarConfig_0.EnableDcnTopAddRebar;
		bool enableDcnBotAddRebar = stair2DRebarConfig_0.EnableDcnBotAddRebar;
		PolylineBeamSupportKind polylineBeamSupportKind = PolylineBeamSupportKind.Beam;
		if (string.Equals(stair2DRebarConfig_0.DcnSupportKind, "COLUMN_THROUGH", StringComparison.OrdinalIgnoreCase))
		{
			polylineBeamSupportKind = PolylineBeamSupportKind.ColumnThrough;
		}
		else if (string.Equals(stair2DRebarConfig_0.DcnSupportKind, "COLUMN_BELOW", StringComparison.OrdinalIgnoreCase))
		{
			polylineBeamSupportKind = PolylineBeamSupportKind.Column;
		}
		double num3 = Math.Max(100.0, (stair2DRebarConfig_0.DcnSupportWidthMm <= 0.0) ? Math.Max(200.0, num) : stair2DRebarConfig_0.DcnSupportWidthMm);
		double num4 = Math.Max(150.0, (stair2DRebarConfig_0.DcnSupportHeightMm <= 0.0) ? 350.0 : stair2DRebarConfig_0.DcnSupportHeightMm);
		double anchorageFactorD = Math.Max(25.0, (stair2DRebarConfig_0.AnchorageFactor <= 0.0) ? 35.0 : stair2DRebarConfig_0.AnchorageFactor);
		double num5 = Math.Max(800.0, stairLayout_0?.StairWidthMm ?? 1200.0);
		double num6 = Math.Max(0.0, stairLayout_0?.FlightGapMm ?? 100.0);
		double num7 = ((stairLayout_0 != null && (stairLayout_0.Preset == StairPreset.UShape || stairLayout_0.Preset == StairPreset.ThreeFlightU || stairLayout_0.Preset == StairPreset.ThreeFlightUWinder)) ? (2.0 * num5 + num6) : Math.Max(1200.0, num5));
		List<Stair2DDcnSegment> list = fVTcKnftcDe(stairLayout_0, stair2DRebarConfig_0, num, num2, num7);
		if (list == null || list.Count == 0)
		{
			list = new List<Stair2DDcnSegment>
			{
				new Stair2DDcnSegment
				{
					HorizontalLengthMm = num7,
					ElevationDeltaMm = 0.0,
					WidthMm = num,
					HeightMm = num2
				}
			};
		}
		int count5 = list.Count;
		double num8 = Math.Min(100.0, Math.Max(50.0, spacingMm));
		double num9 = Math.Max(80.0, spacingMm);
		ilfscAebLjMWyAgdBfn7_0 = new PolylineBeamModel
		{
			BeamName = beamName,
			BeamCount = 1,
			StartElevationMm = 0.0,
			CoverMm = coverMm,
			AnchorageFactorD = anchorageFactorD,
			EndHookFactorD = 12.0,
			TopMainCount = Math.Max(2, count),
			TopMainDiameter = diaMm,
			BotMainCount = Math.Max(2, count2),
			BotMainDiameter = diaMm2,
			EnableTopAddRebar = enableDcnTopAddRebar,
			DefaultTopAddCount = Math.Max(2, count3),
			DefaultTopAddDiameter = diaMm4,
			DefaultTopAddReachRatio = 0.25,
			EnableBotAddRebar = enableDcnBotAddRebar,
			DefaultBotAddCount = Math.Max(2, count4),
			DefaultBotAddDiameter = diaMm5,
			DefaultBotAddTrimRatio = 0.15,
			EnableSideRebar = false,
			SectionCutMode = PolylineBeamSectionCutMode.OnePerSegment
		};
		for (int i = 0; i < count5; i++)
		{
			Stair2DDcnSegment stair2DDcnSegment = list[i];
			double widthMm = ((stair2DDcnSegment.WidthMm <= 50.0) ? num : stair2DDcnSegment.WidthMm);
			double heightMm = ((stair2DDcnSegment.HeightMm <= 50.0) ? num2 : stair2DDcnSegment.HeightMm);
			double num10 = ((!(stair2DDcnSegment.HorizontalLengthMm >= 5.0) && !(Math.Abs(stair2DDcnSegment.ElevationDeltaMm) < 25.0)) ? 0.0 : Math.Max(50.0, stair2DDcnSegment.HorizontalLengthMm));
			bool flag2;
			bool flag = !(flag2 = !(num10 >= 25.0) && Math.Abs(stair2DDcnSegment.ElevationDeltaMm) >= 25.0) && (!(Math.Abs(stair2DDcnSegment.ElevationDeltaMm) <= 1.0) || count5 == 1 || (i > 0 && i < count5 - 1));
			ilfscAebLjMWyAgdBfn7_0.Segments.Add(new PolylineBeamSegment
			{
				Index = i + 1,
				HorizontalLengthMm = num10,
				ElevationDeltaMm = stair2DDcnSegment.ElevationDeltaMm,
				WidthMm = widthMm,
				HeightMm = heightMm,
				StirrupDiameter = diaMm3,
				StirrupLegs = 2,
				StirrupMode = ((!flag || num10 < 900.0 || Math.Abs(num8 - num9) <= 5.0) ? PolylineBeamStirrupMode.Uniform : PolylineBeamStirrupMode.ThreeZone),
				SpacingSupportMm = (flag ? num8 : num9),
				SpacingMidMm = num9,
				BotAddCount = ((!flag2 & enableDcnBotAddRebar & flag) ? Math.Max(2, count4) : 0),
				BotAddDiameter = diaMm5,
				BotAddTrimRatio = 0.15
			});
		}
		string text = (string.IsNullOrWhiteSpace(stair2DRebarConfig_0.BottomFloorName) ? "A" : "A");
		int num11 = 0;
		for (int j = 0; j <= count5; j++)
		{
			bool flag3 = j == 0 || j == count5;
			bool flag4 = j > 0 && list[j - 1].HorizontalLengthMm < 25.0;
			if (!flag3 && !flag4)
			{
				num11++;
			}
			string nodeName;
			if (j != 0)
			{
				nodeName = ((j != count5) ? $"N{Math.Max(1, num11)}" : "B");
			}
			else
			{
				nodeName = text;
			}
			ilfscAebLjMWyAgdBfn7_0.Nodes.Add(new PolylineBeamNode
			{
				NodeIndex = j,
				NodeName = nodeName,
				SupportKind = ((!flag3) ? PolylineBeamSupportKind.FreeKnee : polylineBeamSupportKind),
				SupportWidthMm = ((!flag3) ? 0.0 : num3),
				SupportHeightBelowMm = ((!flag3) ? 350.0 : num4),
				SupportHeightAboveMm = (flag3 ? num4 : 350.0),
				TopNodeRule = KinkNodeRule.AutoTcvn,
				BottomNodeRule = KinkNodeRule.AutoTcvn,
				TopAddCount = ((flag3 & enableDcnTopAddRebar) ? Math.Max(2, count3) : 0),
				TopAddDiameter = diaMm4,
				TopAddReachRatio = 0.25
			});
		}
		mkMtV9eDO7Y2053Mysc3_0 = PolylineBeamGeometryBuilder.YHIePPVXiLl(ilfscAebLjMWyAgdBfn7_0);
		List<PolylineBeamBarPath> list2 = mkMtV9eDO7Y2053Mysc3_0.PulloutBars.Where((PolylineBeamBarPath b) => b.IsStirrup).ToList();
		if (list2.Count > 1)
		{
			PolylineBeamBarPath F5PheeEa2mg = list2[0];
			if (list2.All((PolylineBeamBarPath b) => b.DiameterMm == F5PheeEa2mg.DiameterMm && Math.Abs(b.StirrupWidthMm - F5PheeEa2mg.StirrupWidthMm) < 2.0 && Math.Abs(b.StirrupHeightMm - F5PheeEa2mg.StirrupHeightMm) < 2.0))
			{
				int countPerBeam = list2.Sum((PolylineBeamBarPath b) => b.CountPerBeam);
				List<string> values = (from z in mkMtV9eDO7Y2053Mysc3_0.SegmentStirrups.SelectMany((PolylineBeamStirrupZone st) => st.SubZones)
					select z.Label).Distinct().ToList();
				F5PheeEa2mg.CountPerBeam = countPerBeam;
				F5PheeEa2mg.RoleLabel = "Thép đai (" + string.Join(" / ", values) + ")";
				for (int num12 = 1; num12 < list2.Count; num12++)
				{
					mkMtV9eDO7Y2053Mysc3_0.PulloutBars.Remove(list2[num12]);
				}
			}
		}
		int num13 = Math.Max(1, int_0);
		mkMtV9eDO7Y2053Mysc3_0.ScheduleRows.Clear();
		for (int num14 = 0; num14 < mkMtV9eDO7Y2053Mysc3_0.PulloutBars.Count; num14++)
		{
			PolylineBeamBarPath polylineBeamBarPath = mkMtV9eDO7Y2053Mysc3_0.PulloutBars[num14];
			polylineBeamBarPath.BarMark = num13 + num14;
			mkMtV9eDO7Y2053Mysc3_0.ScheduleRows.Add(new PolylineBeamBarScheduleItem
			{
				BarMark = polylineBeamBarPath.BarMark,
				DiameterMm = polylineBeamBarPath.DiameterMm,
				RoleLabel = polylineBeamBarPath.RoleLabel,
				IsStirrup = polylineBeamBarPath.IsStirrup,
				ShapePoints = polylineBeamBarPath.Points2D.ToList(),
				SegmentLengthsMm = polylineBeamBarPath.SegmentLengthsMm.ToList(),
				StirrupWidthMm = polylineBeamBarPath.StirrupWidthMm,
				StirrupHeightMm = polylineBeamBarPath.StirrupHeightMm,
				LengthOneBarMm = polylineBeamBarPath.TotalLengthMm,
				CountPerBeam = polylineBeamBarPath.CountPerBeam,
				BeamQuantity = ilfscAebLjMWyAgdBfn7_0.BeamCount
			});
		}
		Olkca1YTafU(ilfscAebLjMWyAgdBfn7_0, mkMtV9eDO7Y2053Mysc3_0, stair2DRebarConfig_0);
	}

	private static Rect CSgcauodxxy(Stair2DDrawingResult stair2DDrawingResult_0, StairLayout stairLayout_0, Stair2DRebarConfig stair2DRebarConfig_0, double double_0, double double_1, double double_2)
	{
		//IL_1eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_2112: Unknown result type (might be due to invalid IL or missing references)
		//IL_212b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2139: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c12: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		double num = Math.Max(5.0, double_2);
		double k = 1.0;
		double num2 = 2.6 * num;
		string AhnhemgC7h3 = ((!string.IsNullOrWhiteSpace(stair2DRebarConfig_0?.BeamName)) ? stair2DRebarConfig_0.BeamName.Trim() : "DCN");
		string text = "DCN";
		int num3 = 19;
		if (stair2DDrawingResult_0.ScheduleRows != null && stair2DDrawingResult_0.ScheduleRows.Count > 0)
		{
			num3 = stair2DDrawingResult_0.ScheduleRows.FirstOrDefault((StairRebarScheduleRow r) => r != null && string.Equals(r.ComponentName, AhnhemgC7h3, StringComparison.OrdinalIgnoreCase))?.Mark ?? (stair2DDrawingResult_0.ScheduleRows.Max((StairRebarScheduleRow r) => r.Mark) + 1);
		}
		HdDca5Ydg7m(stairLayout_0, stair2DRebarConfig_0, num3, out var ilfscAebLjMWyAgdBfn7_, out var mkMtV9eDO7Y2053Mysc3_);
		int count = ilfscAebLjMWyAgdBfn7_.Segments.Count;
		int num4 = count + 1;
		double num5 = Math.Max(80.0, stairLayout_0?.WaistThicknessMm ?? 120.0);
		double CpqhejFOHPX = double_0 - mkMtV9eDO7Y2053Mysc3_.MinX * k;
		double wBoheNqlXDY = double_1 - mkMtV9eDO7Y2053Mysc3_.MinY * k;
		Func<double, double> zCWhecKwOB4 = (double num78) => CpqhejFOHPX + num78 * k;
		Func<double, double> qGnheTOVvix = (double num78) => wBoheNqlXDY + num78 * k;
		Func<DamGayKhuc2DVec2, DamGayKhuc2DVec2> func = (DamGayKhuc2DVec2 p) => new DamGayKhuc2DVec2(zCWhecKwOB4(p.X), qGnheTOVvix(p.Y));
		double num6 = qGnheTOVvix(mkMtV9eDO7Y2053Mysc3_.MaxY) + 15.0 * num;
		double num7 = qGnheTOVvix(mkMtV9eDO7Y2053Mysc3_.BotContourPts.Min((DamGayKhuc2DVec2 p) => p.Y));
		for (int num8 = 0; num8 < num4; num8++)
		{
			PolylineBeamNode polylineBeamNode2 = ilfscAebLjMWyAgdBfn7_.Nodes[num8];
			if (polylineBeamNode2.HasSupport && !(polylineBeamNode2.EffectiveSupportWidthMm <= 1.0))
			{
				double y = mkMtV9eDO7Y2053Mysc3_.TopContourPts[num8].Y;
				double y2 = mkMtV9eDO7Y2053Mysc3_.BotContourPts[num8].Y;
				if (polylineBeamNode2.SupportKind == PolylineBeamSupportKind.Beam)
				{
					int index = Math.Max(0, Math.Min(count - 1, num8));
					double num9 = Math.Max(ilfscAebLjMWyAgdBfn7_.Segments[index].HeightMm, polylineBeamNode2.SupportHeightBelowMm);
					num7 = Math.Min(num7, qGnheTOVvix(y - num9));
				}
				else
				{
					num7 = Math.Min(num7, qGnheTOVvix(y2 - Math.Max(200.0, polylineBeamNode2.SupportHeightBelowMm)));
				}
			}
		}
		double num10 = num7 - 3.5 * num;
		double num11 = 3.5 * num;
		for (int num12 = 0; num12 < num4; num12++)
		{
			PolylineBeamNode polylineBeamNode3 = ilfscAebLjMWyAgdBfn7_.Nodes[num12];
			double num13 = zCWhecKwOB4(mkMtV9eDO7Y2053Mysc3_.SpineNodes[num12].X);
			if (num12 == 0 || num12 == num4 - 1 || Math.Abs(mkMtV9eDO7Y2053Mysc3_.SpineNodes[num12].X - mkMtV9eDO7Y2053Mysc3_.SpineNodes[num12 - 1].X) >= 25.0)
			{
				string string_ = (polylineBeamNode3.NodeName ?? $"N{num12 + 1}").Split(' ')[0];
				zdIcK9nDPJ6(stair2DDrawingResult_0, num13, num10 - 12.0 * num, num13, num6 + num11, string_, bool_0: true, num);
			}
			if (num12 == 0 || Math.Abs(mkMtV9eDO7Y2053Mysc3_.SpineNodes[num12].Y - mkMtV9eDO7Y2053Mysc3_.SpineNodes[num12 - 1].Y) > 1.0)
			{
				double value = mkMtV9eDO7Y2053Mysc3_.SpineNodes[num12].Y / 1000.0;
				string string_2 = ((Math.Abs(value) < 0.0001) ? "±0.000" : value.ToString("+0.000;-0.000", CultureInfo.InvariantCulture));
				DamGayKhuc2DVec2 damGayKhuc2DVec22 = func(mkMtV9eDO7Y2053Mysc3_.TopContourPts[num12]);
				bool flag = ((num12 < count && ilfscAebLjMWyAgdBfn7_.Segments[num12].ElevationDeltaMm > 1.0) & (num12 > 0 && ilfscAebLjMWyAgdBfn7_.Segments[num12 - 1].ElevationDeltaMm <= 1.0)) || (num12 == num4 - 1 && polylineBeamNode3.HasSupport);
				double num14 = (polylineBeamNode3.HasUpperSupport ? (0.5 * polylineBeamNode3.EffectiveSupportWidthMm * k) : 0.0);
				double num15 = (flag ? (damGayKhuc2DVec22.X - num14) : (damGayKhuc2DVec22.X + num14));
				double double_3 = (flag ? (num15 - 2.2 * num) : (num15 + 2.2 * num));
				zfjcatUly1m(stair2DDrawingResult_0, num15, double_3, damGayKhuc2DVec22.Y, string_2, num, !flag);
			}
		}
		for (int num16 = 0; num16 < count; num16++)
		{
			DamGayKhuc2DVec2 damGayKhuc2DVec23 = mkMtV9eDO7Y2053Mysc3_.TopContourPts[num16];
			DamGayKhuc2DVec2 damGayKhuc2DVec24 = mkMtV9eDO7Y2053Mysc3_.TopContourPts[num16 + 1];
			DamGayKhuc2DVec2 damGayKhuc2DVec25 = mkMtV9eDO7Y2053Mysc3_.BotContourPts[num16];
			DamGayKhuc2DVec2 damGayKhuc2DVec26 = mkMtV9eDO7Y2053Mysc3_.BotContourPts[num16 + 1];
			PolylineBeamNode polylineBeamNode4 = ilfscAebLjMWyAgdBfn7_.Nodes[num16];
			PolylineBeamNode polylineBeamNode5 = ilfscAebLjMWyAgdBfn7_.Nodes[num16 + 1];
			double effectiveSupportWidthMm = polylineBeamNode4.EffectiveSupportWidthMm;
			double effectiveSupportWidthMm2 = polylineBeamNode5.EffectiveSupportWidthMm;
			DamGayKhuc2DVec2 pkroWreJN4ddHaeVfuwU_ = mkMtV9eDO7Y2053Mysc3_.SegmentDirVectors[num16];
			DamGayKhuc2DVec2 damGayKhuc2DVec27 = mkMtV9eDO7Y2053Mysc3_.SegmentDownNormals[num16];
			DamGayKhuc2DVec2 damGayKhuc2DVec2_2 = mkMtV9eDO7Y2053Mysc3_.SpineNodes[num16];
			DamGayKhuc2DVec2 damGayKhuc2DVec2_3 = mkMtV9eDO7Y2053Mysc3_.SpineNodes[num16] + ilfscAebLjMWyAgdBfn7_.Segments[num16].HeightMm * damGayKhuc2DVec27;
			bool flag2 = Math.Abs(pkroWreJN4ddHaeVfuwU_.X) < 0.15;
			double double_4 = ((!polylineBeamNode4.HasUpperSupport || effectiveSupportWidthMm <= 0.0) ? damGayKhuc2DVec23.X : (mkMtV9eDO7Y2053Mysc3_.SpineNodes[num16].X + 0.5 * effectiveSupportWidthMm));
			double double_5 = ((polylineBeamNode5.HasUpperSupport && !(effectiveSupportWidthMm2 <= 0.0)) ? (mkMtV9eDO7Y2053Mysc3_.SpineNodes[num16 + 1].X - 0.5 * effectiveSupportWidthMm2) : damGayKhuc2DVec24.X);
			DamGayKhuc2DVec2 arg = ((flag2 || !polylineBeamNode4.HasUpperSupport || !(effectiveSupportWidthMm > 0.0)) ? damGayKhuc2DVec23 : PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_2, pkroWreJN4ddHaeVfuwU_, double_4));
			DamGayKhuc2DVec2 damGayKhuc2DVec28 = ((!flag2 && polylineBeamNode5.HasUpperSupport && effectiveSupportWidthMm2 > 0.0) ? PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_2, pkroWreJN4ddHaeVfuwU_, double_5) : damGayKhuc2DVec24);
			if (!(arg.QXyeJ3dOjwH(damGayKhuc2DVec28) <= 5.0))
			{
				PxbcadslyIw(scene, func(arg), func(damGayKhuc2DVec28), "HT_net thay");
			}
			double double_6 = ((polylineBeamNode4.HasLowerSupport && !(effectiveSupportWidthMm <= 0.0)) ? (mkMtV9eDO7Y2053Mysc3_.SpineNodes[num16].X + 0.5 * effectiveSupportWidthMm) : damGayKhuc2DVec25.X);
			double double_7 = ((polylineBeamNode5.HasLowerSupport && !(effectiveSupportWidthMm2 <= 0.0)) ? (mkMtV9eDO7Y2053Mysc3_.SpineNodes[num16 + 1].X - 0.5 * effectiveSupportWidthMm2) : damGayKhuc2DVec26.X);
			DamGayKhuc2DVec2 arg2 = ((!flag2 && polylineBeamNode4.HasLowerSupport && effectiveSupportWidthMm > 0.0) ? PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_3, pkroWreJN4ddHaeVfuwU_, double_6) : damGayKhuc2DVec25);
			DamGayKhuc2DVec2 damGayKhuc2DVec29 = ((!flag2 && polylineBeamNode5.HasLowerSupport && effectiveSupportWidthMm2 > 0.0) ? PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_3, pkroWreJN4ddHaeVfuwU_, double_7) : damGayKhuc2DVec26);
			if (!(arg2.QXyeJ3dOjwH(damGayKhuc2DVec29) <= 5.0))
			{
				PxbcadslyIw(scene, func(arg2), func(damGayKhuc2DVec29), "HT_net thay");
			}
			if (!flag2)
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec2_4 = mkMtV9eDO7Y2053Mysc3_.SpineNodes[num16] + num5 * damGayKhuc2DVec27;
				DamGayKhuc2DVec2 arg3 = PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_4, pkroWreJN4ddHaeVfuwU_, double_6);
				DamGayKhuc2DVec2 arg4 = PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_4, pkroWreJN4ddHaeVfuwU_, double_7);
				if (arg4.X > arg3.X + 5.0)
				{
					PxbcadslyIw(scene, func(arg3), func(arg4), "HT_net khuat", "DASHED");
				}
			}
		}
		for (int num17 = 0; num17 < num4; num17++)
		{
			PolylineBeamNode polylineBeamNode6 = ilfscAebLjMWyAgdBfn7_.Nodes[num17];
			double x = mkMtV9eDO7Y2053Mysc3_.SpineNodes[num17].X;
			double effectiveSupportWidthMm3 = polylineBeamNode6.EffectiveSupportWidthMm;
			if (polylineBeamNode6.HasSupport && effectiveSupportWidthMm3 > 1.0)
			{
				double num18 = x - 0.5 * effectiveSupportWidthMm3;
				double num19 = x + 0.5 * effectiveSupportWidthMm3;
				int index2 = Math.Max(0, num17 - 1);
				int index3 = Math.Min(count - 1, num17);
				DamGayKhuc2DVec2 damGayKhuc2DVec2_5 = mkMtV9eDO7Y2053Mysc3_.SpineNodes[index2];
				DamGayKhuc2DVec2 damGayKhuc2DVec2_6 = mkMtV9eDO7Y2053Mysc3_.SpineNodes[index2] + ilfscAebLjMWyAgdBfn7_.Segments[index2].HeightMm * mkMtV9eDO7Y2053Mysc3_.SegmentDownNormals[index2];
				DamGayKhuc2DVec2 damGayKhuc2DVec2_7 = mkMtV9eDO7Y2053Mysc3_.SpineNodes[index3];
				DamGayKhuc2DVec2 damGayKhuc2DVec2_8 = mkMtV9eDO7Y2053Mysc3_.SpineNodes[index3] + ilfscAebLjMWyAgdBfn7_.Segments[index3].HeightMm * mkMtV9eDO7Y2053Mysc3_.SegmentDownNormals[index3];
				DamGayKhuc2DVec2 damGayKhuc2DVec210 = ((num17 == 0) ? PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_7, mkMtV9eDO7Y2053Mysc3_.SegmentDirVectors[index3], num18) : PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_5, mkMtV9eDO7Y2053Mysc3_.SegmentDirVectors[index2], num18));
				DamGayKhuc2DVec2 damGayKhuc2DVec211 = ((num17 != 0) ? PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_6, mkMtV9eDO7Y2053Mysc3_.SegmentDirVectors[index2], num18) : PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_8, mkMtV9eDO7Y2053Mysc3_.SegmentDirVectors[index3], num18));
				DamGayKhuc2DVec2 damGayKhuc2DVec212 = ((num17 != num4 - 1) ? PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_7, mkMtV9eDO7Y2053Mysc3_.SegmentDirVectors[index3], num19) : PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_5, mkMtV9eDO7Y2053Mysc3_.SegmentDirVectors[index2], num19));
				DamGayKhuc2DVec2 damGayKhuc2DVec213 = ((num17 != num4 - 1) ? PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_8, mkMtV9eDO7Y2053Mysc3_.SegmentDirVectors[index3], num19) : PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_6, mkMtV9eDO7Y2053Mysc3_.SegmentDirVectors[index2], num19));
				if (polylineBeamNode6.SupportKind != PolylineBeamSupportKind.Beam)
				{
					bool hasLowerSupport = polylineBeamNode6.HasLowerSupport;
					bool hasUpperSupport = polylineBeamNode6.HasUpperSupport;
					double num20 = Math.Min(damGayKhuc2DVec211.Y, damGayKhuc2DVec213.Y) - Math.Max(200.0, polylineBeamNode6.SupportHeightBelowMm);
					double num21 = Math.Max(damGayKhuc2DVec210.Y, damGayKhuc2DVec212.Y) + Math.Max(200.0, polylineBeamNode6.SupportHeightAboveMm);
					if (!(hasLowerSupport & hasUpperSupport))
					{
						DamGayKhuc2DVec2 arg5 = ((num17 == 0) ? damGayKhuc2DVec210 : damGayKhuc2DVec211);
						DamGayKhuc2DVec2 arg6 = ((num17 != num4 - 1) ? damGayKhuc2DVec213 : damGayKhuc2DVec212);
						PxbcadslyIw(scene, func(arg5), func(new DamGayKhuc2DVec2(num18, num20)), "HT_net thay");
						PxbcadslyIw(scene, func(arg6), func(new DamGayKhuc2DVec2(num19, num20)), "HT_net thay");
						zT9cKVwfk8Z(scene, zCWhecKwOB4(num18) - 1.2 * num, zCWhecKwOB4(num19) + 1.2 * num, qGnheTOVvix(num20), num);
						continue;
					}
					if (num17 == 0)
					{
						PxbcadslyIw(scene, func(new DamGayKhuc2DVec2(num18, num20)), func(new DamGayKhuc2DVec2(num18, num21)), "HT_net thay");
						PxbcadslyIw(scene, func(damGayKhuc2DVec213), func(new DamGayKhuc2DVec2(num19, num20)), "HT_net thay");
						PxbcadslyIw(scene, func(damGayKhuc2DVec212), func(new DamGayKhuc2DVec2(num19, num21)), "HT_net thay");
					}
					else if (num17 != num4 - 1)
					{
						PxbcadslyIw(scene, func(damGayKhuc2DVec211), func(new DamGayKhuc2DVec2(num18, num20)), "HT_net thay");
						PxbcadslyIw(scene, func(damGayKhuc2DVec213), func(new DamGayKhuc2DVec2(num19, num20)), "HT_net thay");
						PxbcadslyIw(scene, func(damGayKhuc2DVec210), func(new DamGayKhuc2DVec2(num18, num21)), "HT_net thay");
						PxbcadslyIw(scene, func(damGayKhuc2DVec212), func(new DamGayKhuc2DVec2(num19, num21)), "HT_net thay");
					}
					else
					{
						PxbcadslyIw(scene, func(damGayKhuc2DVec211), func(new DamGayKhuc2DVec2(num18, num20)), "HT_net thay");
						PxbcadslyIw(scene, func(damGayKhuc2DVec210), func(new DamGayKhuc2DVec2(num18, num21)), "HT_net thay");
						PxbcadslyIw(scene, func(new DamGayKhuc2DVec2(num19, num20)), func(new DamGayKhuc2DVec2(num19, num21)), "HT_net thay");
					}
					zT9cKVwfk8Z(scene, zCWhecKwOB4(num18) - 1.2 * num, zCWhecKwOB4(num19) + 1.2 * num, qGnheTOVvix(num20), num);
					zT9cKVwfk8Z(scene, zCWhecKwOB4(num18) - 1.2 * num, zCWhecKwOB4(num19) + 1.2 * num, qGnheTOVvix(num21), num);
				}
				else
				{
					double num22 = ((num17 != 0 && num17 != num4 - 1) ? Math.Max(damGayKhuc2DVec211.Y, damGayKhuc2DVec213.Y) : Math.Max(damGayKhuc2DVec210.Y, damGayKhuc2DVec212.Y));
					double num23 = Math.Max(ilfscAebLjMWyAgdBfn7_.Segments[index2].HeightMm, polylineBeamNode6.SupportHeightBelowMm);
					double double_8 = num22 - num23;
					DamGayKhuc2DVec2 damGayKhuc2DVec214 = func(new DamGayKhuc2DVec2(num18, num22));
					DamGayKhuc2DVec2 damGayKhuc2DVec215 = func(new DamGayKhuc2DVec2(num19, num22));
					DamGayKhuc2DVec2 damGayKhuc2DVec216 = func(new DamGayKhuc2DVec2(num19, double_8));
					DamGayKhuc2DVec2 damGayKhuc2DVec217 = func(new DamGayKhuc2DVec2(num18, double_8));
					PxbcadslyIw(scene, damGayKhuc2DVec214, damGayKhuc2DVec215, "HT_net thay");
					PxbcadslyIw(scene, damGayKhuc2DVec215, damGayKhuc2DVec216, "HT_net thay");
					PxbcadslyIw(scene, damGayKhuc2DVec216, damGayKhuc2DVec217, "HT_net thay");
					PxbcadslyIw(scene, damGayKhuc2DVec217, damGayKhuc2DVec214, "HT_net thay");
					PxbcadslyIw(scene, damGayKhuc2DVec214, damGayKhuc2DVec216, "HT_manh", "SOLID", bool_0: true);
					PxbcadslyIw(scene, damGayKhuc2DVec215, damGayKhuc2DVec217, "HT_manh", "SOLID", bool_0: true);
				}
			}
			else if (num17 == 0 || num17 == num4 - 1)
			{
				PxbcadslyIw(scene, func(mkMtV9eDO7Y2053Mysc3_.TopContourPts[num17]), func(mkMtV9eDO7Y2053Mysc3_.BotContourPts[num17]), "HT_net thay");
			}
		}
		for (int num24 = 0; num24 < count; num24++)
		{
			PolylineBeamSegment polylineBeamSegment2 = ilfscAebLjMWyAgdBfn7_.Segments[num24];
			PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q8 = mkMtV9eDO7Y2053Mysc3_.SegmentStirrups[num24];
			foreach (Tuple<DamGayKhuc2DVec2, DamGayKhuc2DVec2> stirrupLine in yjKXnyeDDjuqmu4HZ1Q8.StirrupLines)
			{
				PxbcadslyIw(scene, func(stirrupLine.Item1), func(stirrupLine.Item2), "HT_thep dai");
			}
			foreach (PolylineBeamStirrupSubZone subZone in yjKXnyeDDjuqmu4HZ1Q8.SubZones)
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec218 = func(subZone.ZoneStartBot);
				DamGayKhuc2DVec2 damGayKhuc2DVec2_9 = func(subZone.ZoneEndBot);
				if (damGayKhuc2DVec218.QXyeJ3dOjwH(damGayKhuc2DVec2_9) > 4.0 * num)
				{
					double value2 = Math.Round(subZone.EndDistAlongSpanMm - subZone.StartDistAlongSpanMm);
					scene.Dims.Add(new SceneDimension
					{
						X1 = damGayKhuc2DVec218.X,
						Y1 = damGayKhuc2DVec218.Y,
						X2 = damGayKhuc2DVec2_9.X,
						Y2 = damGayKhuc2DVec2_9.Y,
						N0AsmoeEyRh = -5.2 * num,
						Orientation = "A",
						Layer = "HT_dim",
						XYSsmklBOOc = 1.0 / k,
						Text = $"{subZone.Label} ({value2:0})"
					});
				}
			}
			if (polylineBeamSegment2.HorizontalLengthMm >= 25.0)
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec219 = func(mkMtV9eDO7Y2053Mysc3_.SpineNodes[num24]);
				DamGayKhuc2DVec2 damGayKhuc2DVec220 = func(mkMtV9eDO7Y2053Mysc3_.SpineNodes[num24 + 1]);
				string text2 = ((Math.Abs(polylineBeamSegment2.ElevationDeltaMm) <= 1.0) ? $"{polylineBeamSegment2.SlopeLengthMm:0}" : $"L={polylineBeamSegment2.SlopeLengthMm:0} ({polylineBeamSegment2.SlopeAngleDeg:0.0}°)");
				scene.Dims.Add(new SceneDimension
				{
					X1 = damGayKhuc2DVec219.X,
					Y1 = damGayKhuc2DVec219.Y,
					X2 = damGayKhuc2DVec220.X,
					Y2 = damGayKhuc2DVec220.Y,
					N0AsmoeEyRh = 11.8 * num,
					Orientation = "A",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / k,
					Text = text2
				});
			}
		}
		foreach (PolylineBeamSectionCut sectionCut in ilfscAebLjMWyAgdBfn7_.SectionCuts)
		{
			if (!sectionCut.SuppressedOnMcd)
			{
				int index4 = Math.Max(0, Math.Min(count - 1, sectionCut.SegmentIndex));
				PolylineBeamSegment polylineBeamSegment3 = ilfscAebLjMWyAgdBfn7_.Segments[index4];
				if (!(polylineBeamSegment3.HorizontalLengthMm < 50.0))
				{
					DamGayKhuc2DVec2 damGayKhuc2DVec221 = mkMtV9eDO7Y2053Mysc3_.SegmentDirVectors[index4];
					DamGayKhuc2DVec2 damGayKhuc2DVec222 = mkMtV9eDO7Y2053Mysc3_.SegmentDownNormals[index4];
					double num25 = Math.Max(0.08, Math.Min(0.92, sectionCut.RatioAlongSegment));
					DamGayKhuc2DVec2 damGayKhuc2DVec223 = mkMtV9eDO7Y2053Mysc3_.SpineNodes[index4] + num25 * polylineBeamSegment3.SlopeLengthMm * damGayKhuc2DVec221;
					DamGayKhuc2DVec2 arg7 = damGayKhuc2DVec223 + polylineBeamSegment3.HeightMm * damGayKhuc2DVec222;
					DamGayKhuc2DVec2 damGayKhuc2DVec2_10 = func(damGayKhuc2DVec223);
					DamGayKhuc2DVec2 damGayKhuc2DVec2_11 = func(arg7);
					DamGayKhuc2DVec2 damGayKhuc2DVec2_12 = func(mkMtV9eDO7Y2053Mysc3_.SpineNodes[index4] + damGayKhuc2DVec221 * 100.0) - func(mkMtV9eDO7Y2053Mysc3_.SpineNodes[index4]);
					FQScaFp4sWP(scene, damGayKhuc2DVec2_10, damGayKhuc2DVec2_11, damGayKhuc2DVec2_12, sectionCut.CutLabel, num);
				}
			}
		}
		int num26 = 0;
		foreach (PolylineBeamBarPath item in mkMtV9eDO7Y2053Mysc3_.PulloutBars.Where((PolylineBeamBarPath b) => !b.IsStirrup))
		{
			string layer = ((item.LayerGroup == "SIDE") ? "HT_thep dai" : "HT_thep chu");
			string rebarKey = $"{text}_BAR_{item.BarMark}_{num26++}";
			ScenePolyline scenePolyline = new ScenePolyline
			{
				kjdsmf7ri0R = false,
				Layer = layer,
				JSxsmINC5fp = ((item.LayerGroup == "SIDE") ? "DASHED" : "SOLID")
			};
			for (int num27 = 0; num27 < item.Points2D.Count; num27++)
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec224 = func(item.Points2D[num27]);
				scenePolyline.gl8sm2foyLO.Add(new Point(damGayKhuc2DVec224.X, damGayKhuc2DVec224.Y));
				if (num27 + 1 < item.Points2D.Count)
				{
					DamGayKhuc2DVec2 damGayKhuc2DVec225 = func(item.Points2D[num27 + 1]);
					stair2DDrawingResult_0.RebarTargets.Add(new StairRebarTagAnchor
					{
						RebarKey = rebarKey,
						BlockKey = text,
						Mark = item.BarMark,
						SpecText = $"{item.CountPerBeam}Ø{item.DiameterMm}",
						IsDot = false,
						SegStartScene = new Point(damGayKhuc2DVec224.X, damGayKhuc2DVec224.Y),
						SegEndScene = new Point(damGayKhuc2DVec225.X, damGayKhuc2DVec225.Y),
						BlockOriginScene = new Point(double_0, double_1),
						DefaultCircleOnRight = true
					});
				}
			}
			scene.Polys.Add(scenePolyline);
			StairRebarLayoutBuilder.Giecaxgcmp2(StairRebarLayoutBuilder.F5hca9RdJqJ((item.Points2D ?? new List<DamGayKhuc2DVec2>()).Select((DamGayKhuc2DVec2 p) => new StairPlanPoint(p.X, p.Y)).ToList()), out var _, out var list_, out var _, out var _);
			if (item.SegmentLengthsMm != null && item.SegmentLengthsMm.Count == list_.Count)
			{
				list_ = item.SegmentLengthsMm.Select((double a) => Math.Max(10, (int)Math.Round(a))).ToList();
			}
			string layerSide = ((item.LayerGroup == "TOP_MAIN" || item.LayerGroup == "TOP_ADD") ? "TOP" : "BOT");
			string subLayerOrder = ((!(item.LayerGroup == "TOP_ADD") && !(item.LayerGroup == "BOT_ADD")) ? "L1_OUTER" : "L2_INNER");
			stair2DDrawingResult_0.SelectableRebars.Add(new StairRebarDefinition
			{
				RebarKey = rebarKey,
				BlockKey = text,
				OverrideKey = "DCN:" + item.LayerGroup,
				Mark = item.BarMark,
				DiameterMm = item.DiameterMm,
				SpecText = $"{item.CountPerBeam}Ø{item.DiameterMm}",
				Role = (item.LayerGroup ?? string.Empty),
				Note = item.RoleLabel + " (" + ilfscAebLjMWyAgdBfn7_.BeamName + ")",
				IsDotGroup = false,
				LayerSide = layerSide,
				SubLayerOrder = subLayerOrder,
				LandingZone = "DCN_MCD",
				PointsScene = scenePolyline.gl8sm2foyLO.ToList(),
				SegmentLengthsMm = list_,
				TotalLengthMm = ((list_ != null && list_.Count > 0) ? list_.Sum() : Math.Max(50, (int)Math.Round(item.TotalLengthMm)))
			});
			if (item.LayerGroup == "TOP_ADD" || item.LayerGroup == "BOT_ADD")
			{
				NudcaENm91u(scene, item, func, num);
			}
			zgNcaOqJAtN(stair2DDrawingResult_0, stair2DRebarConfig_0, text, item, func, num);
		}
		double num28 = ((!ilfscAebLjMWyAgdBfn7_.Nodes[0].HasSupport) ? 0.0 : ilfscAebLjMWyAgdBfn7_.Nodes[0].EffectiveSupportWidthMm);
		double num29 = (ilfscAebLjMWyAgdBfn7_.Nodes[num4 - 1].HasSupport ? ilfscAebLjMWyAgdBfn7_.Nodes[num4 - 1].EffectiveSupportWidthMm : 0.0);
		if (!(num28 <= 1.0))
		{
			double x2 = mkMtV9eDO7Y2053Mysc3_.SpineNodes[0].X;
			scene.Dims.Add(new SceneDimension
			{
				X1 = zCWhecKwOB4(x2 - 0.5 * num28),
				Y1 = num10 + 2.5 * num,
				X2 = zCWhecKwOB4(x2 + 0.5 * num28),
				Y2 = num10 + 2.5 * num,
				N0AsmoeEyRh = num10 - 1.2 * num,
				Orientation = "H",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / k,
				Text = $"{num28:0}"
			});
		}
		if (num29 > 1.0 && num4 > 1)
		{
			double x3 = mkMtV9eDO7Y2053Mysc3_.SpineNodes[num4 - 1].X;
			scene.Dims.Add(new SceneDimension
			{
				X1 = zCWhecKwOB4(x3 - 0.5 * num29),
				Y1 = num10 + 2.5 * num,
				X2 = zCWhecKwOB4(x3 + 0.5 * num29),
				Y2 = num10 + 2.5 * num,
				N0AsmoeEyRh = num10 - 1.2 * num,
				Orientation = "H",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / k,
				Text = $"{num29:0}"
			});
		}
		double num30 = num10 - 6.0 * num;
		double num31 = num30 - 5.5 * num;
		for (int num32 = 0; num32 < count; num32++)
		{
			if (!(ilfscAebLjMWyAgdBfn7_.Segments[num32].HorizontalLengthMm < 25.0))
			{
				double x4 = zCWhecKwOB4(mkMtV9eDO7Y2053Mysc3_.SpineNodes[num32].X);
				double x5 = zCWhecKwOB4(mkMtV9eDO7Y2053Mysc3_.SpineNodes[num32 + 1].X);
				scene.Dims.Add(new SceneDimension
				{
					X1 = x4,
					Y1 = num10,
					X2 = x5,
					Y2 = num10,
					N0AsmoeEyRh = num30,
					Orientation = "H",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / k,
					Text = $"{ilfscAebLjMWyAgdBfn7_.Segments[num32].HorizontalLengthMm:0}"
				});
			}
		}
		if (count > 1)
		{
			double x6 = zCWhecKwOB4(mkMtV9eDO7Y2053Mysc3_.SpineNodes[0].X);
			double x7 = zCWhecKwOB4(mkMtV9eDO7Y2053Mysc3_.SpineNodes[num4 - 1].X);
			double value3 = ilfscAebLjMWyAgdBfn7_.Segments.Sum((PolylineBeamSegment s) => s.HorizontalLengthMm);
			scene.Dims.Add(new SceneDimension
			{
				X1 = x6,
				Y1 = num10,
				X2 = x7,
				Y2 = num10,
				N0AsmoeEyRh = num31,
				Orientation = "H",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / k,
				Text = $"{value3:0}"
			});
		}
		List<double> list = (from p in mkMtV9eDO7Y2053Mysc3_.SpineNodes
			select p.Y into result
			orderby result
			select result).ToList();
		List<double> list2 = new List<double>();
		foreach (double item2 in list)
		{
			if (list2.Count == 0 || Math.Abs(item2 - list2[list2.Count - 1]) >= 10.0)
			{
				list2.Add(item2);
			}
		}
		double num33 = zCWhecKwOB4(mkMtV9eDO7Y2053Mysc3_.MinX) - 1.5 * num;
		double num34 = zCWhecKwOB4(mkMtV9eDO7Y2053Mysc3_.MinX) - 6.5 * num;
		double num35 = num34 - 5.5 * num;
		if (list2.Count < 2)
		{
			if (mkMtV9eDO7Y2053Mysc3_.TopContourPts.Count > 0 && mkMtV9eDO7Y2053Mysc3_.BotContourPts.Count > 0)
			{
				double y3 = qGnheTOVvix(mkMtV9eDO7Y2053Mysc3_.TopContourPts[0].Y);
				double y4 = qGnheTOVvix(mkMtV9eDO7Y2053Mysc3_.BotContourPts[0].Y);
				double value4 = Math.Abs(mkMtV9eDO7Y2053Mysc3_.TopContourPts[0].Y - mkMtV9eDO7Y2053Mysc3_.BotContourPts[0].Y);
				scene.Dims.Add(new SceneDimension
				{
					X1 = num33,
					Y1 = y4,
					X2 = num33,
					Y2 = y3,
					N0AsmoeEyRh = num34,
					Orientation = "V",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / k,
					Text = $"{value4:0}"
				});
			}
		}
		else
		{
			for (int num36 = 0; num36 + 1 < list2.Count; num36++)
			{
				double num37 = list2[num36];
				double num38 = list2[num36 + 1];
				double value5 = Math.Abs(num38 - num37);
				scene.Dims.Add(new SceneDimension
				{
					X1 = num33,
					Y1 = qGnheTOVvix(num37),
					X2 = num33,
					Y2 = qGnheTOVvix(num38),
					N0AsmoeEyRh = num34,
					Orientation = "V",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / k,
					Text = $"{value5:0}"
				});
			}
			if (list2.Count >= 3)
			{
				double num39 = list2[0];
				double num40 = list2[list2.Count - 1];
				double value6 = Math.Abs(num40 - num39);
				scene.Dims.Add(new SceneDimension
				{
					X1 = num33,
					Y1 = qGnheTOVvix(num39),
					X2 = num33,
					Y2 = qGnheTOVvix(num40),
					N0AsmoeEyRh = num35,
					Orientation = "V",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / k,
					Text = $"{value6:0}"
				});
			}
		}
		double value7 = Math.Round(num / Math.Max(0.1, k));
		double num41 = ((count <= 1) ? num30 : num31) - 5.5 * num;
		double x8 = 0.5 * (zCWhecKwOB4(mkMtV9eDO7Y2053Mysc3_.MinX) + zCWhecKwOB4(mkMtV9eDO7Y2053Mysc3_.MaxX));
		scene.Texts.Add(new SceneText
		{
			X = x8,
			Y = num41,
			Text = $"MẶT CẮT DỌC DẦM {ilfscAebLjMWyAgdBfn7_.BeamName} (SL: {ilfscAebLjMWyAgdBfn7_.BeamCount} CK)",
			Height = num2,
			Layer = "HT_Name",
			Align = "CENTER",
			Underline = true
		});
		scene.Texts.Add(new SceneText
		{
			X = x8,
			Y = num41 - 3.2 * num,
			Text = $"TL 1 : {value7:0}",
			Height = num2 * 0.78,
			Layer = "HT_text",
			Align = "CENTER",
			Underline = false
		});
		List<PolylineBeamSectionCut> list3 = ilfscAebLjMWyAgdBfn7_.SectionCuts.Where((PolylineBeamSectionCut c) => c.IsUniqueRepresentative).Take(2).ToList();
		double num42 = Math.Max(5.0, stair2DDrawingResult_0.BaseScale);
		double num43 = num / num42;
		double num44 = zCWhecKwOB4(mkMtV9eDO7Y2053Mysc3_.MaxX) + 14.0 * num;
		double num45 = 34.0 * num;
		double num46 = zCWhecKwOB4(mkMtV9eDO7Y2053Mysc3_.MaxX) + 12.0 * num;
		double num47 = num41 - 5.5 * num;
		for (int num48 = 0; num48 < list3.Count; num48++)
		{
			PolylineBeamSectionCut polylineBeamSectionCut2 = list3[num48];
			int kdRhewpSoYD = Math.Max(0, Math.Min(ilfscAebLjMWyAgdBfn7_.Segments.Count - 1, polylineBeamSectionCut2.SegmentIndex));
			PolylineBeamSegment polylineBeamSegment4 = ilfscAebLjMWyAgdBfn7_.Segments[kdRhewpSoYD];
			double num49 = polylineBeamSegment4.WidthMm * num43;
			double num50 = polylineBeamSegment4.HeightMm * num43;
			double num51 = num44 + (double)num48 * num45;
			double x9 = num51 + 0.5 * num49;
			double num52 = qGnheTOVvix(mkMtV9eDO7Y2053Mysc3_.MinY) + 4.0 * num;
			double num53 = Math.Max(0.08, Math.Min(0.92, polylineBeamSectionCut2.RatioAlongSegment));
			double DaFhebPcw5o = num53 * polylineBeamSegment4.SlopeLengthMm;
			List<PolylineBeamBarPath> source = gA3ca7yHZmb(mkMtV9eDO7Y2053Mysc3_, kdRhewpSoYD, DaFhebPcw5o);
			PolylineBeamBarPath polylineBeamBarPath = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "TOP_MAIN");
			PolylineBeamBarPath polylineBeamBarPath2 = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "BOT_MAIN");
			PolylineBeamBarPath polylineBeamBarPath3 = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "TOP_ADD");
			PolylineBeamBarPath polylineBeamBarPath4 = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "BOT_ADD");
			PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q9 = mkMtV9eDO7Y2053Mysc3_.SegmentStirrups[kdRhewpSoYD];
			PolylineBeamStirrupSubZone polylineBeamStirrupSubZone = yjKXnyeDDjuqmu4HZ1Q9.SubZones.FirstOrDefault((PolylineBeamStirrupSubZone z) => !(DaFhebPcw5o < z.StartDistAlongSpanMm - 40.0) && DaFhebPcw5o <= z.EndDistAlongSpanMm + 40.0) ?? yjKXnyeDDjuqmu4HZ1Q9.SubZones.FirstOrDefault();
			string string_4 = ((polylineBeamStirrupSubZone != null) ? $"Ø{polylineBeamSegment4.StirrupDiameter}a{polylineBeamStirrupSubZone.SpacingMm:0}" : $"Ø{polylineBeamSegment4.StirrupDiameter}a{polylineBeamSegment4.SpacingSupportMm:0}/{polylineBeamSegment4.SpacingMidMm:0}");
			lZ7cKcKsdRm(scene, num51, num52, num49, num50, "HT_net thay", bool_0: false, bool_1: false);
			int num54 = polylineBeamBarPath?.CountPerBeam ?? ilfscAebLjMWyAgdBfn7_.TopMainCount;
			int num55 = polylineBeamBarPath?.DiameterMm ?? ilfscAebLjMWyAgdBfn7_.TopMainDiameter;
			int num56 = polylineBeamBarPath2?.CountPerBeam ?? ilfscAebLjMWyAgdBfn7_.BotMainCount;
			int num57 = polylineBeamBarPath2?.DiameterMm ?? ilfscAebLjMWyAgdBfn7_.BotMainDiameter;
			double num58 = Math.Max(0.32 * num, Math.Min(0.46 * num, 0.5 * (double)num55 * num43));
			double num59 = Math.Max(0.32 * num, Math.Min(0.46 * num, 0.5 * (double)num57 * num43));
			double num60 = Math.Max(num58, num59);
			double num61 = ilfscAebLjMWyAgdBfn7_.CoverMm * num43;
			double num62 = (double)polylineBeamSegment4.StirrupDiameter * num43;
			double num63 = num51 + num61;
			double num64 = num52 + num61;
			double num65 = Math.Max(10.0, num49 - 2.0 * num61);
			double num66 = Math.Max(10.0, num50 - 2.0 * num61);
			double val = Math.Max(0.78 * num, num62 + num60);
			val = Math.Min(val, 0.25 * Math.Min(num65, num66));
			RDMcaa2fJ8N(scene, num63, num64, num65, num66, val, num);
			double U3Chevdh5gE = num64 + num66 - val;
			double JoQheBJbtF3 = num64 + val;
			double double_9 = num63 + val;
			double double_10 = num63 + num65 - val;
			List<double> list4 = D8ZcaqBMdJt(double_9, double_10, num54);
			List<double> list5 = D8ZcaqBMdJt(double_9, double_10, num56);
			int num67 = polylineBeamBarPath?.BarMark ?? num3;
			int num68 = polylineBeamBarPath2?.BarMark ?? (num3 + 1);
			foreach (double item3 in list4)
			{
				u0UcapacUjF(stair2DDrawingResult_0, item3, U3Chevdh5gE, num58, text, num67, $"{num54}Ø{num55}", double_0, double_1);
			}
			foreach (double item4 in list5)
			{
				u0UcapacUjF(stair2DDrawingResult_0, item4, JoQheBJbtF3, num59, text, num68, $"{num56}Ø{num57}", double_0, double_1);
			}
			if (list4.Count > 0)
			{
				stair2DDrawingResult_0.SelectableRebars.Add(new StairRebarDefinition
				{
					RebarKey = $"{text}_MCN_{num48}_TOP_MAIN",
					BlockKey = text,
					OverrideKey = "DCN:TOP_MAIN",
					Mark = num67,
					DiameterMm = num55,
					SpecText = $"{num54}Ø{num55}",
					Role = "TOP_MAIN",
					Note = $"Thép chủ trên {ilfscAebLjMWyAgdBfn7_.BeamName} (MCN {polylineBeamSectionCut2.CutLabel})",
					IsDotGroup = true,
					LayerSide = "TOP",
					SubLayerOrder = "L1_OUTER",
					LandingZone = "DCN_MCN_" + polylineBeamSectionCut2.CutLabel,
					DotCentersScene = ((IEnumerable<double>)list4).Select((Func<double, Point>)((double bx) =>
					{
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						return new Point(bx, U3Chevdh5gE);
					})).ToList()
				});
			}
			if (list5.Count > 0)
			{
				stair2DDrawingResult_0.SelectableRebars.Add(new StairRebarDefinition
				{
					RebarKey = $"{text}_MCN_{num48}_BOT_MAIN",
					BlockKey = text,
					OverrideKey = "DCN:BOT_MAIN",
					Mark = num68,
					DiameterMm = num57,
					SpecText = $"{num56}Ø{num57}",
					Role = "BOT_MAIN",
					Note = $"Thép chủ dưới {ilfscAebLjMWyAgdBfn7_.BeamName} (MCN {polylineBeamSectionCut2.CutLabel})",
					IsDotGroup = true,
					LayerSide = "BOT",
					SubLayerOrder = "L1_OUTER",
					LandingZone = "DCN_MCN_" + polylineBeamSectionCut2.CutLabel,
					DotCentersScene = ((IEnumerable<double>)list5).Select((Func<double, Point>)((double bx) =>
					{
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						return new Point(bx, JoQheBJbtF3);
					})).ToList()
				});
			}
			bool flag3;
			double double_11 = ((flag3 = polylineBeamBarPath3 != null && polylineBeamBarPath3.CountPerBeam > 0) ? Math.Max(0.3 * num, Math.Min(0.44 * num, 0.5 * (double)polylineBeamBarPath3.DiameterMm * num43)) : num58);
			double NJQheGQ3ikk = U3Chevdh5gE - Math.Max(2.8 * num58, 26.0 * num43);
			List<double> list6 = null;
			if (flag3)
			{
				list6 = iIKcagKTAMd(double_9, double_10, polylineBeamBarPath3.CountPerBeam);
				foreach (double item5 in list6)
				{
					u0UcapacUjF(stair2DDrawingResult_0, item5, NJQheGQ3ikk, double_11, text, polylineBeamBarPath3.BarMark, $"{polylineBeamBarPath3.CountPerBeam}Ø{polylineBeamBarPath3.DiameterMm}", double_0, double_1);
				}
				if (list6.Count > 0)
				{
					stair2DDrawingResult_0.SelectableRebars.Add(new StairRebarDefinition
					{
						RebarKey = $"{text}_MCN_{num48}_TOP_ADD",
						BlockKey = text,
						OverrideKey = "DCN:TOP_ADD",
						Mark = polylineBeamBarPath3.BarMark,
						DiameterMm = polylineBeamBarPath3.DiameterMm,
						SpecText = $"{polylineBeamBarPath3.CountPerBeam}Ø{polylineBeamBarPath3.DiameterMm}",
						Role = "TOP_ADD",
						Note = $"Gia cường gối trên {ilfscAebLjMWyAgdBfn7_.BeamName} (MCN {polylineBeamSectionCut2.CutLabel})",
						IsDotGroup = true,
						LayerSide = "TOP",
						SubLayerOrder = "L2_INNER",
						LandingZone = "DCN_MCN_" + polylineBeamSectionCut2.CutLabel,
						DotCentersScene = ((IEnumerable<double>)list6).Select((Func<double, Point>)((double bx) =>
						{
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							return new Point(bx, NJQheGQ3ikk);
						})).ToList()
					});
				}
				double num69 = 0.5 * (U3Chevdh5gE + NJQheGQ3ikk);
				scene.Lines.Add(new SceneLine
				{
					X1 = num63 + num62,
					Y1 = num69,
					X2 = num63 + num65 - num62,
					Y2 = num69,
					Layer = "HT_net khuat",
					fswsmQdDQEI = "DASHED"
				});
			}
			bool flag4;
			double double_12 = ((!(flag4 = polylineBeamBarPath4 != null && polylineBeamBarPath4.CountPerBeam > 0)) ? num59 : Math.Max(0.3 * num, Math.Min(0.44 * num, 0.5 * (double)polylineBeamBarPath4.DiameterMm * num43)));
			double yVmhehhs4WP = JoQheBJbtF3 + Math.Max(2.8 * num59, 26.0 * num43);
			List<double> list7 = null;
			if (flag4)
			{
				list7 = iIKcagKTAMd(double_9, double_10, polylineBeamBarPath4.CountPerBeam);
				foreach (double item6 in list7)
				{
					u0UcapacUjF(stair2DDrawingResult_0, item6, yVmhehhs4WP, double_12, text, polylineBeamBarPath4.BarMark, $"{polylineBeamBarPath4.CountPerBeam}Ø{polylineBeamBarPath4.DiameterMm}", double_0, double_1);
				}
				if (list7.Count > 0)
				{
					stair2DDrawingResult_0.SelectableRebars.Add(new StairRebarDefinition
					{
						RebarKey = $"{text}_MCN_{num48}_BOT_ADD",
						BlockKey = text,
						OverrideKey = "DCN:BOT_ADD",
						Mark = polylineBeamBarPath4.BarMark,
						DiameterMm = polylineBeamBarPath4.DiameterMm,
						SpecText = $"{polylineBeamBarPath4.CountPerBeam}Ø{polylineBeamBarPath4.DiameterMm}",
						Role = "BOT_ADD",
						Note = $"Gia cường bụng dưới {ilfscAebLjMWyAgdBfn7_.BeamName} (MCN {polylineBeamSectionCut2.CutLabel})",
						IsDotGroup = true,
						LayerSide = "BOT",
						SubLayerOrder = "L2_INNER",
						LandingZone = "DCN_MCN_" + polylineBeamSectionCut2.CutLabel,
						DotCentersScene = ((IEnumerable<double>)list7).Select((Func<double, Point>)((double bx) =>
						{
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							return new Point(bx, yVmhehhs4WP);
						})).ToList()
					});
				}
				double num70 = 0.5 * (JoQheBJbtF3 + yVmhehhs4WP);
				scene.Lines.Add(new SceneLine
				{
					X1 = num63 + num62,
					Y1 = num70,
					X2 = num63 + num65 - num62,
					Y2 = num70,
					Layer = "HT_net khuat",
					fswsmQdDQEI = "DASHED"
				});
			}
			double num71 = num51 + num49 + 4.5 * num;
			double num72 = 10.0 * num;
			double double_13 = num52 + num50 + 3.8 * num;
			Vd3caoAxNPk(scene, list4, U3Chevdh5gE, double_13, num71, num72, $"{num54}Ø{num55}", polylineBeamBarPath?.BarMark ?? num3, num);
			double num73 = num52 - 3.6 * num;
			Vd3caoAxNPk(scene, list5, JoQheBJbtF3, num73, num71, num72, $"{num56}Ø{num57}", polylineBeamBarPath2?.BarMark ?? (num3 + 1), num);
			if (flag3 && list6 != null && list6.Count > 0)
			{
				e5tcakki5iZ(scene, list6, NJQheGQ3ikk, num71, num72, $"{polylineBeamBarPath3.CountPerBeam}Ø{polylineBeamBarPath3.DiameterMm}", polylineBeamBarPath3.BarMark, num);
			}
			int int_3 = mkMtV9eDO7Y2053Mysc3_.PulloutBars.FirstOrDefault((PolylineBeamBarPath b) => b.IsStirrup && b.SegmentIndex == kdRhewpSoYD)?.BarMark ?? mkMtV9eDO7Y2053Mysc3_.PulloutBars.LastOrDefault((PolylineBeamBarPath b) => b.IsStirrup)?.BarMark ?? 0;
			double double_14 = num52 + 0.5 * num50;
			wCIcaA1f5W5(scene, num63 + num65, double_14, num71, num72, string_4, int_3, num);
			if (flag4 && list7 != null && list7.Count > 0)
			{
				e5tcakki5iZ(scene, list7, yVmhehhs4WP, num71, num72, $"{polylineBeamBarPath4.CountPerBeam}Ø{polylineBeamBarPath4.DiameterMm}", polylineBeamBarPath4.BarMark, num);
			}
			double num74 = num73 - 4.0 * num;
			scene.Dims.Add(new SceneDimension
			{
				X1 = num51,
				Y1 = num52,
				X2 = num51 + num49,
				Y2 = num52,
				N0AsmoeEyRh = num74,
				Orientation = "H",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / num43,
				Text = $"{polylineBeamSegment4.WidthMm:0}"
			});
			scene.Dims.Add(new SceneDimension
			{
				X1 = num51,
				Y1 = num52,
				X2 = num51,
				Y2 = num52 + num50,
				N0AsmoeEyRh = num51 - 4.6 * num,
				Orientation = "V",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / num43,
				Text = $"{polylineBeamSegment4.HeightMm:0}"
			});
			double num75 = num74 - 4.2 * num;
			scene.Texts.Add(new SceneText
			{
				X = x9,
				Y = num75,
				Text = $"MC: {polylineBeamSectionCut2.CutLabel}-{polylineBeamSectionCut2.CutLabel} ({polylineBeamSegment4.WidthMm:0}×{polylineBeamSegment4.HeightMm:0})",
				Height = num2,
				Layer = "HT_Name",
				Align = "CENTER",
				Underline = true
			});
			scene.Texts.Add(new SceneText
			{
				X = x9,
				Y = num75 - 3.0 * num,
				Text = $"TL 1 : {num42:0}",
				Height = num2 * 0.78,
				Layer = "HT_text",
				Align = "CENTER",
				Underline = false
			});
			num46 = Math.Max(num46, num71 + num72 + 4.5 * num);
			num47 = Math.Min(num47, num75 - 5.2 * num);
		}
		z4KcKLEu1Yf(stair2DDrawingResult_0, stair2DRebarConfig_0, text, double_0, double_1, double_2);
		S1ocKHipjNg(stair2DDrawingResult_0, stair2DRebarConfig_0, text, double_0, double_1, 1.0, double_2);
		double num76 = ((list2.Count < 3) ? num34 : num35) - 4.0 * num;
		double num77 = num6 + 8.0 * num;
		return new Rect(num76, num47, Math.Max(400.0, num46 - num76), Math.Max(300.0, num77 - num47));
	}

	private static void Olkca1YTafU(PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, object object_1, Stair2DRebarConfig stair2DRebarConfig_0)
	{
		if (ilfscAebLjMWyAgdBfn7_0?.SectionCuts == null || ilfscAebLjMWyAgdBfn7_0.Segments == null || ilfscAebLjMWyAgdBfn7_0.Segments.Count == 0)
		{
			return;
		}
		int count = ilfscAebLjMWyAgdBfn7_0.Segments.Count;
		int num = 0;
		double num2 = -1.0;
		for (int i = 0; i < count; i++)
		{
			PolylineBeamSegment polylineBeamSegment2 = ilfscAebLjMWyAgdBfn7_0.Segments[i];
			double num3 = polylineBeamSegment2.SlopeLengthMm + ((Math.Abs(polylineBeamSegment2.ElevationDeltaMm) <= 1.0) ? 0.0 : 5000.0);
			if (!(num3 <= num2))
			{
				num2 = num3;
				num = i;
			}
		}
		string a = ((!string.IsNullOrWhiteSpace(stair2DRebarConfig_0?.DcnMcnCountMode)) ? stair2DRebarConfig_0.DcnMcnCountMode.Trim() : "AUTO");
		bool flag = (stair2DRebarConfig_0 != null && stair2DRebarConfig_0.EnableDcnTopAddRebar) || (stair2DRebarConfig_0?.EnableDcnBotAddRebar ?? false);
		bool num4 = string.Equals(a, "TWO", StringComparison.OrdinalIgnoreCase) || (string.Equals(a, "AUTO", StringComparison.OrdinalIgnoreCase) & flag);
		ilfscAebLjMWyAgdBfn7_0.SectionCuts.Clear();
		if (num4)
		{
			ilfscAebLjMWyAgdBfn7_0.SectionCuts.Add(new PolylineBeamSectionCut
			{
				CutIndex = 0,
				DisplayLabel = "1",
				IsUniqueRepresentative = true,
				SuppressedOnMcd = false,
				SegmentIndex = 0,
				RatioAlongSegment = 0.22,
				ZoneHint = "SUPPORT"
			});
			ilfscAebLjMWyAgdBfn7_0.SectionCuts.Add(new PolylineBeamSectionCut
			{
				CutIndex = 1,
				DisplayLabel = "2",
				IsUniqueRepresentative = true,
				SuppressedOnMcd = false,
				SegmentIndex = num,
				RatioAlongSegment = ((num == 0) ? 0.58 : 0.5),
				ZoneHint = "MID"
			});
		}
		else
		{
			ilfscAebLjMWyAgdBfn7_0.SectionCuts.Add(new PolylineBeamSectionCut
			{
				CutIndex = 0,
				DisplayLabel = "1",
				IsUniqueRepresentative = true,
				SuppressedOnMcd = false,
				SegmentIndex = num,
				RatioAlongSegment = 0.5,
				ZoneHint = "MID"
			});
		}
	}

	private static List<PolylineBeamBarPath> gA3ca7yHZmb(PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0, int int_0, double double_0)
	{
		List<PolylineBeamBarPath> list = new List<PolylineBeamBarPath>();
		if (mkMtV9eDO7Y2053Mysc3_0 == null || int_0 < 0 || int_0 >= mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors.Count)
		{
			return list;
		}
		DamGayKhuc2DVec2 damGayKhuc2DVec22 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[int_0];
		DamGayKhuc2DVec2 damGayKhuc2DVec23 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[int_0 + 1];
		DamGayKhuc2DVec2 b = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[int_0];
		double num = Math.Min(damGayKhuc2DVec22.X, damGayKhuc2DVec23.X) - 20.0;
		double num2 = Math.Max(damGayKhuc2DVec22.X, damGayKhuc2DVec23.X) + 20.0;
		foreach (PolylineBeamBarPath pulloutBar in mkMtV9eDO7Y2053Mysc3_0.PulloutBars)
		{
			if (pulloutBar.IsStirrup || pulloutBar.Points2D == null || pulloutBar.Points2D.Count < 2)
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i + 1 < pulloutBar.Points2D.Count; i++)
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec24 = pulloutBar.Points2D[i];
				DamGayKhuc2DVec2 damGayKhuc2DVec25 = pulloutBar.Points2D[i + 1];
				if (!(Math.Abs(damGayKhuc2DVec25.X - damGayKhuc2DVec24.X) >= 20.0))
				{
					continue;
				}
				double num3 = Math.Min(damGayKhuc2DVec24.X, damGayKhuc2DVec25.X);
				if (!(Math.Max(damGayKhuc2DVec24.X, damGayKhuc2DVec25.X) < num) && !(num3 > num2) && !(Math.Abs(DamGayKhuc2DVec2.Dot((damGayKhuc2DVec25 - damGayKhuc2DVec24).V10eJTTfZ6g(), b)) < 0.8))
				{
					double val = DamGayKhuc2DVec2.Dot(damGayKhuc2DVec24 - damGayKhuc2DVec22, b);
					double val2 = DamGayKhuc2DVec2.Dot(damGayKhuc2DVec25 - damGayKhuc2DVec22, b);
					double num4 = Math.Min(val, val2) - 15.0;
					double num5 = Math.Max(val, val2) + 15.0;
					if (double_0 >= num4 && double_0 <= num5)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				list.Add(pulloutBar);
			}
		}
		return list;
	}

	private static void zgNcaOqJAtN(Stair2DDrawingResult stair2DDrawingResult_0, Stair2DRebarConfig stair2DRebarConfig_0, string string_0, PolylineBeamBarPath polylineBeamBarPath_0, Func<DamGayKhuc2DVec2, DamGayKhuc2DVec2> func_0, double double_0)
	{
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		if (polylineBeamBarPath_0?.Points2D == null || polylineBeamBarPath_0.Points2D.Count < 2)
		{
			return;
		}
		string tagKey = $"DCN_BAR_{polylineBeamBarPath_0.BarMark}";
		if (stair2DRebarConfig_0 != null && stair2DRebarConfig_0.IsTagHidden(tagKey))
		{
			return;
		}
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		int num = 0;
		double num2 = -1.0;
		for (int i = 0; i + 1 < polylineBeamBarPath_0.Points2D.Count; i++)
		{
			double num3 = Math.Abs(polylineBeamBarPath_0.Points2D[i + 1].X - polylineBeamBarPath_0.Points2D[i].X);
			double num4 = polylineBeamBarPath_0.Points2D[i].QXyeJ3dOjwH(polylineBeamBarPath_0.Points2D[i + 1]);
			double num5 = ((num3 <= 50.0) ? (num4 * 0.1) : num4);
			if (!(num5 <= num2))
			{
				num2 = num5;
				num = i;
			}
		}
		DamGayKhuc2DVec2 damGayKhuc2DVec22 = func_0(polylineBeamBarPath_0.Points2D[num]);
		DamGayKhuc2DVec2 damGayKhuc2DVec23 = func_0(polylineBeamBarPath_0.Points2D[num + 1]);
		if (!(damGayKhuc2DVec23.X >= damGayKhuc2DVec22.X))
		{
			DamGayKhuc2DVec2 damGayKhuc2DVec24 = damGayKhuc2DVec22;
			damGayKhuc2DVec22 = damGayKhuc2DVec23;
			damGayKhuc2DVec23 = damGayKhuc2DVec24;
		}
		DamGayKhuc2DVec2 damGayKhuc2DVec25 = (damGayKhuc2DVec23 - damGayKhuc2DVec22).V10eJTTfZ6g();
		DamGayKhuc2DVec2 damGayKhuc2DVec26 = new DamGayKhuc2DVec2(0.0 - damGayKhuc2DVec25.Y, damGayKhuc2DVec25.X);
		if (!(damGayKhuc2DVec26.Y >= 0.0))
		{
			damGayKhuc2DVec26 = -1.0 * damGayKhuc2DVec26;
		}
		double num6 = 0.3;
		double num7 = 5.8 * double_0;
		if (!(polylineBeamBarPath_0.LayerGroup == "TOP_MAIN"))
		{
			if (!(polylineBeamBarPath_0.LayerGroup == "TOP_ADD"))
			{
				if (!(polylineBeamBarPath_0.LayerGroup == "BOT_MAIN"))
				{
					if (!(polylineBeamBarPath_0.LayerGroup == "BOT_ADD"))
					{
						num6 = 0.38;
						num7 = 3.2 * double_0;
					}
					else
					{
						num6 = 0.72;
						num7 = -13.5 * double_0;
					}
				}
				else
				{
					num6 = 0.32;
					num7 = -10.8 * double_0;
				}
			}
			else
			{
				num6 = 0.72;
				num7 = 4.2 * double_0;
			}
		}
		else
		{
			num6 = 0.3;
			num7 = 5.8 * double_0;
		}
		DamGayKhuc2DVec2 damGayKhuc2DVec27 = damGayKhuc2DVec22 + (damGayKhuc2DVec23 - damGayKhuc2DVec22) * num6;
		StairPlanPoint stairPlanPoint = stair2DRebarConfig_0?.GetTagPickOverride(tagKey);
		if (stairPlanPoint != null)
		{
			damGayKhuc2DVec27 = new DamGayKhuc2DVec2(stairPlanPoint.X, stairPlanPoint.Y);
		}
		Yotca4iMC2k(scene, damGayKhuc2DVec27.X, damGayKhuc2DVec27.Y, 0.38 * double_0);
		double num8 = ((num7 < 0.0) ? (-1.0) : 1.0);
		DamGayKhuc2DVec2 damGayKhuc2DVec28 = damGayKhuc2DVec27 + num7 * damGayKhuc2DVec26 + 1.2 * double_0 * damGayKhuc2DVec25;
		StairPlanPoint stairPlanPoint2 = ((stair2DRebarConfig_0 == null) ? new StairPlanPoint(0.0, 0.0) : stair2DRebarConfig_0.GetTagOffset(tagKey));
		DamGayKhuc2DVec2 damGayKhuc2DVec29 = new DamGayKhuc2DVec2(damGayKhuc2DVec28.X + stairPlanPoint2.X, damGayKhuc2DVec28.Y + stairPlanPoint2.Y);
		string text = $"{polylineBeamBarPath_0.CountPerBeam}Ø{polylineBeamBarPath_0.DiameterMm}";
		double num9 = Math.Max(8.5 * double_0, ((double)text.Length * 1.45 + 2.0) * double_0);
		DamGayKhuc2DVec2 damGayKhuc2DVec210 = damGayKhuc2DVec29 + num9 * damGayKhuc2DVec25;
		PxbcadslyIw(scene, damGayKhuc2DVec27, damGayKhuc2DVec29, "HT_dim", "SOLID", bool_0: true);
		PxbcadslyIw(scene, damGayKhuc2DVec29, damGayKhuc2DVec210, "HT_dim", "SOLID", bool_0: true);
		double num10 = Math.Atan2(damGayKhuc2DVec25.Y, damGayKhuc2DVec25.X) * 180.0 / Math.PI;
		if (!(num10 <= 90.0))
		{
			num10 -= 180.0;
		}
		if (num10 < -90.0)
		{
			num10 += 180.0;
		}
		double height = 1.85 * double_0;
		DamGayKhuc2DVec2 damGayKhuc2DVec211 = 0.5 * (damGayKhuc2DVec29 + damGayKhuc2DVec210) + 1.25 * double_0 * damGayKhuc2DVec26;
		scene.Texts.Add(new SceneText
		{
			X = damGayKhuc2DVec211.X,
			Y = damGayKhuc2DVec211.Y,
			Text = text,
			Height = height,
			Layer = "HT_text",
			Align = "CENTER",
			omusmaMeFcL = num10
		});
		double num11 = 1.65 * double_0;
		DamGayKhuc2DVec2 damGayKhuc2DVec212 = damGayKhuc2DVec210 + num11 * damGayKhuc2DVec25 + 0.2 * double_0 * num8 * damGayKhuc2DVec26;
		k2PcazehdjG(scene, damGayKhuc2DVec212.X, damGayKhuc2DVec212.Y, polylineBeamBarPath_0.BarMark, double_0);
		double num12 = Math.Min(damGayKhuc2DVec29.X, damGayKhuc2DVec212.X) - num11 - 0.3 * double_0;
		double num13 = Math.Max(damGayKhuc2DVec29.X, damGayKhuc2DVec212.X) + num11 + 0.3 * double_0;
		double num14 = Math.Min(damGayKhuc2DVec29.Y, damGayKhuc2DVec212.Y) - num11 - 0.3 * double_0;
		double num15 = Math.Max(damGayKhuc2DVec29.Y, damGayKhuc2DVec212.Y) + num11 + 0.8 * double_0;
		stair2DDrawingResult_0.TagHandles.Add(new RebarTagPlacement
		{
			TagKey = tagKey,
			BlockKey = string_0,
			Mark = polylineBeamBarPath_0.BarMark,
			SpecText = text,
			IsCustom = false,
			IsDotTag = false,
			CircleOnRight = true,
			BlockOriginScene = new Point(0.0, 0.0),
			BaseShelfPointScene = new Point(damGayKhuc2DVec28.X, damGayKhuc2DVec28.Y),
			CurrentShelfPointScene = new Point(damGayKhuc2DVec29.X, damGayKhuc2DVec29.Y),
			PickPointsScene = new List<Point>
			{
				new Point(damGayKhuc2DVec27.X, damGayKhuc2DVec27.Y)
			},
			HitBoundsMm = new Rect(new Point(num12, num14), new Point(num13, num15))
		});
	}

	private static List<double> D8ZcaqBMdJt(double double_0, double double_1, int int_0)
	{
		int num = Math.Max(1, int_0);
		List<double> list = new List<double>(num);
		if (num != 1)
		{
			for (int i = 0; i < num; i++)
			{
				list.Add(double_0 + (double_1 - double_0) * (double)i / ((double)num - 1.0));
			}
			return list;
		}
		list.Add(0.5 * (double_0 + double_1));
		return list;
	}

	private static List<double> iIKcagKTAMd(double double_0, double double_1, int int_0)
	{
		int num = Math.Max(1, int_0);
		return num switch
		{
			1 => new List<double> { 0.5 * (double_0 + double_1) }, 
			2 => new List<double> { double_0, double_1 }, 
			_ => D8ZcaqBMdJt(double_0, double_1, num), 
		};
	}

	private static void RDMcaa2fJ8N(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		double num = double_0 + double_2;
		double num2 = double_1 + double_3;
		double item = Math.Tan(Math.PI / 8.0);
		double item2 = Math.Tan(Math.PI * 3.0 / 16.0);
		double num3 = Math.Sqrt(0.5);
		double num4 = Math.Max(1.65 * double_5, Math.Min(double_2, double_3) * 0.22);
		double num5 = num - double_4;
		double num6 = num2 - double_4;
		Point item3 = new Point(num5 + double_4 * num3, num6 - double_4 * num3);
		Point item4 = new Point(item3.X - num4 * num3, item3.Y - num4 * num3);
		Point item5 = new Point(num5, num2);
		Point item6 = new Point(num, num6);
		Point item7 = new Point(num5 - double_4 * num3, num6 + double_4 * num3);
		Point item8 = new Point(item7.X - num4 * num3, item7.Y - num4 * num3);
		List<Point> list_ = new List<Point>
		{
			item4,
			item3,
			item5,
			new Point(double_0 + double_4, num2),
			new Point(double_0, num2 - double_4),
			new Point(double_0, double_1 + double_4),
			new Point(double_0 + double_4, double_1),
			new Point(num - double_4, double_1),
			new Point(num, double_1 + double_4),
			item6,
			item7,
			item8
		};
		List<double> list_2 = new List<double>
		{
			0.0, item2, 0.0, item, 0.0, item, 0.0, item, 0.0, item2,
			0.0, 0.0
		};
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = "HT_thep dai",
			gl8sm2foyLO = uTJcaK5uw1V(list_, list_2, bool_0: false)
		});
	}

	private static List<Point> uTJcaK5uw1V(List<Point> list_0, List<double> list_1, bool bool_0, int int_0 = 8)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		if (list_0 == null || list_0.Count < 2 || list_1 == null || list_1.Count != list_0.Count)
		{
			if (list_0 != null)
			{
				return new List<Point>(list_0);
			}
			return new List<Point>();
		}
		List<Point> list = new List<Point>(list_0.Count * 3);
		int count = list_0.Count;
		int num = ((!bool_0) ? (count - 1) : count);
		for (int i = 0; i < num; i++)
		{
			Point item = list_0[i];
			Point val = list_0[(i + 1) % count];
			list.Add(item);
			double num2 = list_1[i];
			if (Math.Abs(num2) <= 0.0001)
			{
				continue;
			}
			double num3 = val.X - item.X;
			double num4 = val.Y - item.Y;
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 > 1E-06)
			{
				double num6 = 4.0 * Math.Atan(num2);
				double num7 = num5 / (2.0 * Math.Sin(Math.Abs(num6) * 0.5));
				double num8 = num7 * Math.Cos(num6 * 0.5);
				double num9 = 0.5 * (item.X + val.X);
				double num10 = 0.5 * (item.Y + val.Y);
				double num11 = ((num2 < 0.0) ? (-1.0) : 1.0);
				double num12 = (0.0 - num4) / num5 * num11;
				double num13 = num3 / num5 * num11;
				double num14 = num9 + num12 * num8;
				double num15 = num10 + num13 * num8;
				double num16 = Math.Atan2(item.Y - num15, item.X - num14);
				for (int j = 1; j < int_0; j++)
				{
					double num17 = num16 + num6 * (double)j / (double)int_0;
					list.Add(new Point(num14 + num7 * Math.Cos(num17), num15 + num7 * Math.Sin(num17)));
				}
			}
		}
		if (!bool_0 && count > 0)
		{
			list.Add(list_0[count - 1]);
		}
		return list;
	}

	private static void NudcaENm91u(DrawingScene drawingScene_0, PolylineBeamBarPath polylineBeamBarPath_0, Func<DamGayKhuc2DVec2, DamGayKhuc2DVec2> func_0, double double_0)
	{
		if (polylineBeamBarPath_0.Points2D != null && polylineBeamBarPath_0.Points2D.Count >= 2)
		{
			double num = 1.05 * double_0;
			double num2 = Math.Sqrt(0.5);
			DamGayKhuc2DVec2 damGayKhuc2DVec22 = func_0(polylineBeamBarPath_0.Points2D[0]);
			DamGayKhuc2DVec2 damGayKhuc2DVec23 = func_0(polylineBeamBarPath_0.Points2D[1]);
			if (!(Math.Abs(damGayKhuc2DVec23.X - damGayKhuc2DVec22.X) <= 1.5 * double_0))
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec24 = (damGayKhuc2DVec23 - damGayKhuc2DVec22).V10eJTTfZ6g();
				DamGayKhuc2DVec2 damGayKhuc2DVec25 = ((!polylineBeamBarPath_0.IsTop) ? new DamGayKhuc2DVec2(0.0 - damGayKhuc2DVec24.Y, damGayKhuc2DVec24.X) : new DamGayKhuc2DVec2(damGayKhuc2DVec24.Y, 0.0 - damGayKhuc2DVec24.X));
				DamGayKhuc2DVec2 pkroWreJN4ddHaeVfuwU_ = damGayKhuc2DVec22 + num * (num2 * damGayKhuc2DVec24 + num2 * damGayKhuc2DVec25);
				PxbcadslyIw(drawingScene_0, damGayKhuc2DVec22, pkroWreJN4ddHaeVfuwU_, "HT_thep chu", "SOLID", bool_0: true);
			}
			int num3 = polylineBeamBarPath_0.Points2D.Count - 1;
			DamGayKhuc2DVec2 damGayKhuc2DVec26 = func_0(polylineBeamBarPath_0.Points2D[num3 - 1]);
			DamGayKhuc2DVec2 damGayKhuc2DVec27 = func_0(polylineBeamBarPath_0.Points2D[num3]);
			if (Math.Abs(damGayKhuc2DVec27.X - damGayKhuc2DVec26.X) > 1.5 * double_0)
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec28 = (damGayKhuc2DVec27 - damGayKhuc2DVec26).V10eJTTfZ6g();
				DamGayKhuc2DVec2 damGayKhuc2DVec29 = ((!polylineBeamBarPath_0.IsTop) ? new DamGayKhuc2DVec2(0.0 - damGayKhuc2DVec28.Y, damGayKhuc2DVec28.X) : new DamGayKhuc2DVec2(damGayKhuc2DVec28.Y, 0.0 - damGayKhuc2DVec28.X));
				DamGayKhuc2DVec2 damGayKhuc2DVec2_2 = damGayKhuc2DVec27 + num * ((0.0 - num2) * damGayKhuc2DVec28 + num2 * damGayKhuc2DVec29);
				PxbcadslyIw(drawingScene_0, damGayKhuc2DVec27, damGayKhuc2DVec2_2, "HT_thep chu", "SOLID", bool_0: true);
			}
		}
	}

	private static void Yotca4iMC2k(DrawingScene drawingScene_0, double double_0, double double_1, double double_2)
	{
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_0 - double_2,
			Y1 = double_1 - double_2,
			X2 = double_0 + double_2,
			Y2 = double_1 + double_2,
			Layer = "HT_dim",
			Symbol = true
		});
	}

	private static void Vd3caoAxNPk(DrawingScene drawingScene_0, List<double> list_0, double double_0, double double_1, double double_2, double double_3, string string_0, int int_0, double double_4)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		double double_5 = 0.34 * double_4;
		foreach (double item in list_0)
		{
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = item,
				Y1 = double_0,
				X2 = item,
				Y2 = double_1,
				Layer = "HT_dim",
				Symbol = true
			});
			Yotca4iMC2k(drawingScene_0, item, double_0, double_5);
		}
		double x = list_0.Min();
		double height = 1.85 * double_4;
		double num = double_2 + double_3;
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = x,
			Y1 = double_1,
			X2 = num,
			Y2 = double_1,
			Layer = "HT_dim",
			Symbol = true
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_2 + 0.5 * double_3,
			Y = double_1 + 1.25 * double_4,
			Text = string_0,
			Height = height,
			Layer = "HT_text",
			Align = "CENTER"
		});
		if (int_0 > 0)
		{
			double num2 = 1.65 * double_4;
			k2PcazehdjG(drawingScene_0, num + num2, double_1, int_0, double_4);
		}
	}

	private static void e5tcakki5iZ(DrawingScene drawingScene_0, List<double> list_0, double double_0, double double_1, double double_2, string string_0, int int_0, double double_3)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		double double_4 = 0.34 * double_3;
		foreach (double item in list_0)
		{
			Yotca4iMC2k(drawingScene_0, item, double_0, double_4);
		}
		double x = list_0.Min();
		double height = 1.85 * double_3;
		double num = double_1 + double_2;
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = x,
			Y1 = double_0,
			X2 = num,
			Y2 = double_0,
			Layer = "HT_dim",
			Symbol = true
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * double_2,
			Y = double_0 + 1.25 * double_3,
			Text = string_0,
			Height = height,
			Layer = "HT_text",
			Align = "CENTER"
		});
		if (int_0 > 0)
		{
			double num2 = 1.65 * double_3;
			k2PcazehdjG(drawingScene_0, num + num2, double_0, int_0, double_3);
		}
	}

	private static void wCIcaA1f5W5(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, string string_0, int int_0, double double_4)
	{
		Yotca4iMC2k(drawingScene_0, double_0, double_1, 0.34 * double_4);
		double height = 1.85 * double_4;
		double num = double_2 + double_3;
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = num,
			Y2 = double_1,
			Layer = "HT_dim",
			Symbol = true
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_2 + 0.5 * double_3,
			Y = double_1 + 1.25 * double_4,
			Text = string_0,
			Height = height,
			Layer = "HT_text",
			Align = "CENTER"
		});
		if (int_0 > 0)
		{
			double num2 = 1.65 * double_4;
			k2PcazehdjG(drawingScene_0, num + num2, double_1, int_0, double_4);
		}
	}

	private static void FQScaFp4sWP(DrawingScene drawingScene_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_1, DamGayKhuc2DVec2 damGayKhuc2DVec2_2, string string_0, double double_0)
	{
		DamGayKhuc2DVec2 damGayKhuc2DVec22 = (damGayKhuc2DVec2_0 - damGayKhuc2DVec2_1).V10eJTTfZ6g();
		DamGayKhuc2DVec2 damGayKhuc2DVec23 = damGayKhuc2DVec2_2.V10eJTTfZ6g();
		DamGayKhuc2DVec2 damGayKhuc2DVec24 = damGayKhuc2DVec2_0 + 8.0 * double_0 * damGayKhuc2DVec22;
		DamGayKhuc2DVec2 damGayKhuc2DVec25 = damGayKhuc2DVec2_1 - 8.8 * double_0 * damGayKhuc2DVec22;
		PxbcadslyIw(drawingScene_0, damGayKhuc2DVec25, damGayKhuc2DVec24, "HT_manh", "DASHED", bool_0: true);
		DamGayKhuc2DVec2 damGayKhuc2DVec26 = -1.0 * damGayKhuc2DVec23;
		double num = 2.6 * double_0;
		DamGayKhuc2DVec2 damGayKhuc2DVec27 = damGayKhuc2DVec24 + num * damGayKhuc2DVec26;
		DamGayKhuc2DVec2 damGayKhuc2DVec28 = damGayKhuc2DVec25 + num * damGayKhuc2DVec26;
		PxbcadslyIw(drawingScene_0, damGayKhuc2DVec24, damGayKhuc2DVec27, "HT_Name", "SOLID", bool_0: true);
		PxbcadslyIw(drawingScene_0, damGayKhuc2DVec25, damGayKhuc2DVec28, "HT_Name", "SOLID", bool_0: true);
		YcpcaYCnb3f(drawingScene_0, damGayKhuc2DVec27, damGayKhuc2DVec26, damGayKhuc2DVec22, double_0);
		YcpcaYCnb3f(drawingScene_0, damGayKhuc2DVec28, damGayKhuc2DVec26, damGayKhuc2DVec22, double_0);
		double num2 = Math.Atan2(damGayKhuc2DVec23.Y, damGayKhuc2DVec23.X) * 180.0 / Math.PI;
		if (!(num2 <= 90.0))
		{
			num2 -= 180.0;
		}
		if (num2 < -90.0)
		{
			num2 += 180.0;
		}
		double height = 2.2 * double_0;
		DamGayKhuc2DVec2 damGayKhuc2DVec29 = damGayKhuc2DVec24 + 1.6 * double_0 * damGayKhuc2DVec22 - 1.2 * double_0 * damGayKhuc2DVec26;
		DamGayKhuc2DVec2 damGayKhuc2DVec210 = damGayKhuc2DVec25 - 1.6 * double_0 * damGayKhuc2DVec22 - 1.2 * double_0 * damGayKhuc2DVec26;
		drawingScene_0.Texts.Add(new SceneText
		{
			X = damGayKhuc2DVec29.X,
			Y = damGayKhuc2DVec29.Y,
			Text = string_0,
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER",
			omusmaMeFcL = num2
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = damGayKhuc2DVec210.X,
			Y = damGayKhuc2DVec210.Y,
			Text = string_0,
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER",
			omusmaMeFcL = num2
		});
	}

	private static void YcpcaYCnb3f(DrawingScene drawingScene_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_1, DamGayKhuc2DVec2 damGayKhuc2DVec2_2, double double_0)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		double num = 1.25 * double_0;
		double num2 = 0.45 * double_0;
		DamGayKhuc2DVec2 damGayKhuc2DVec22 = damGayKhuc2DVec2_0 - num * damGayKhuc2DVec2_1;
		DamGayKhuc2DVec2 damGayKhuc2DVec23 = damGayKhuc2DVec22 + num2 * damGayKhuc2DVec2_2;
		DamGayKhuc2DVec2 damGayKhuc2DVec24 = damGayKhuc2DVec22 - num2 * damGayKhuc2DVec2_2;
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_Name",
			Symbol = true
		};
		scenePolyline.gl8sm2foyLO.Add(new Point(damGayKhuc2DVec2_0.X, damGayKhuc2DVec2_0.Y));
		scenePolyline.gl8sm2foyLO.Add(new Point(damGayKhuc2DVec23.X, damGayKhuc2DVec23.Y));
		scenePolyline.gl8sm2foyLO.Add(new Point(damGayKhuc2DVec24.X, damGayKhuc2DVec24.Y));
		drawingScene_0.Polys.Add(scenePolyline);
	}

	private static void PxbcadslyIw(DrawingScene drawingScene_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_1, string string_0, string string_1 = "SOLID", bool bool_0 = false)
	{
		if (damGayKhuc2DVec2_0.QXyeJ3dOjwH(damGayKhuc2DVec2_1) >= 0.001)
		{
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = damGayKhuc2DVec2_0.X,
				Y1 = damGayKhuc2DVec2_0.Y,
				X2 = damGayKhuc2DVec2_1.X,
				Y2 = damGayKhuc2DVec2_1.Y,
				Layer = string_0,
				fswsmQdDQEI = string_1,
				Symbol = bool_0
			});
		}
	}

	private static void u0UcapacUjF(Stair2DDrawingResult stair2DDrawingResult_0, double double_0, double double_1, double double_2, string string_0 = "DCN", int int_0 = 0, string string_1 = "", double double_3 = 0.0, double double_4 = 0.0)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		stair2DDrawingResult_0.Scene.Circles.Add(new SceneCircle
		{
			CX = double_0,
			CY = double_1,
			R = double_2,
			Fill = "#FF453A",
			Layer = "HT_thep chu",
			Symbol = true,
			DcPsm7lB4LY = true
		});
		stair2DDrawingResult_0.CadBlocks.Add(new CadBlockInsertData
		{
			BlockName = "HT_block_THEP",
			X = double_0,
			Y = double_1,
			Scale = 15.0,
			Layer = "HT_thep chu"
		});
		if (int_0 > 0)
		{
			stair2DDrawingResult_0.RebarTargets.Add(new StairRebarTagAnchor
			{
				RebarKey = $"{string_0}_MCN_DOT_{int_0}",
				BlockKey = string_0,
				Mark = int_0,
				SpecText = ((!string.IsNullOrWhiteSpace(string_1)) ? string_1 : $"#{int_0}"),
				IsDot = true,
				DotCenterScene = new Point(double_0, double_1),
				BlockOriginScene = new Point(double_3, double_4),
				DefaultCircleOnRight = true
			});
		}
	}

	private static void zfjcatUly1m(Stair2DDrawingResult stair2DDrawingResult_0, double double_0, double double_1, double double_2, string string_0, double double_3, bool bool_0 = true)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		double num = 1.45 * double_3;
		double num2 = 0.85 * double_3;
		double num3 = 5.6 * double_3;
		double x = Math.Min(double_0, double_1 - 1.1 * double_3);
		double x2 = Math.Max(double_0, double_1 + 1.1 * double_3);
		scene.Lines.Add(new SceneLine
		{
			X1 = x,
			Y1 = double_2,
			X2 = x2,
			Y2 = double_2,
			Layer = "HT_dim",
			Symbol = true,
			PLesm6YV1ye = true
		});
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_dim",
			Symbol = true,
			uVismWraRWF = true
		};
		scenePolyline.gl8sm2foyLO.Add(new Point(double_1, double_2));
		scenePolyline.gl8sm2foyLO.Add(new Point(double_1 - num2, double_2 + num));
		scenePolyline.gl8sm2foyLO.Add(new Point(double_1 + num2, double_2 + num));
		scene.Polys.Add(scenePolyline);
		double x3 = (bool_0 ? (double_1 - num2) : (double_1 - num3));
		double x4 = (bool_0 ? (double_1 + num3) : (double_1 + num2));
		scene.Lines.Add(new SceneLine
		{
			X1 = x3,
			Y1 = double_2 + num,
			X2 = x4,
			Y2 = double_2 + num,
			Layer = "HT_dim",
			Symbol = true,
			PLesm6YV1ye = true
		});
		double x5 = (bool_0 ? (double_1 + 0.52 * num3) : (double_1 - 0.52 * num3));
		scene.Texts.Add(new SceneText
		{
			X = x5,
			Y = double_2 + num + 0.95 * double_3,
			Text = string_0,
			Height = 1.65 * double_3,
			Layer = "HT_text",
			Align = "CENTER",
			IbssmKhcXGS = true
		});
		string value = ((!(string_0 == "±0.000")) ? string_0 : "%%p0.000");
		stair2DDrawingResult_0.CadBlocks.Add(new CadBlockInsertData
		{
			BlockName = "HT_block_CT",
			X = double_1,
			Y = double_2,
			Scale = 0.74 * double_3,
			Layer = "HT_dim",
			Attributes = new Dictionary<string, string>(StringComparer.Ordinal) { ["CT"] = value }
		});
	}

	private static void k2PcazehdjG(DrawingScene drawingScene_0, double double_0, double double_1, int int_0, double double_2)
	{
		double r = 1.65 * double_2;
		drawingScene_0.Circles.Add(new SceneCircle
		{
			CX = double_0,
			CY = double_1,
			R = r,
			Layer = "HT_dim",
			Symbol = true
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_0,
			Y = double_1,
			Text = int_0.ToString(CultureInfo.InvariantCulture),
			Height = 1.8 * double_2,
			Layer = "HT_Name",
			Align = "CENTER"
		});
	}

	private static void zT9cKVwfk8Z(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.5 * (double_0 + double_1);
		double num2 = 2.0 * double_3;
		double num3 = 2.6 * double_3;
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_0, double_2),
				new Point(num - num2, double_2),
				new Point(num - num2 * 0.35, double_2 - num3),
				new Point(num + num2 * 0.35, double_2 + num3),
				new Point(num + num2, double_2),
				new Point(double_1, double_2)
			},
			kjdsmf7ri0R = false,
			Layer = "HT_manh",
			Symbol = true
		});
	}

	private static List<Stair2DDcnSegment> fVTcKnftcDe(StairLayout stairLayout_0, Stair2DRebarConfig stair2DRebarConfig_0, double double_0, double double_1, double double_2)
	{
		object obj;
		if (stair2DRebarConfig_0 != null)
		{
			obj = stair2DRebarConfig_0.DcnProfileMode;
			if (obj != null)
			{
				goto IL_0012;
			}
		}
		else
		{
			obj = null;
		}
		obj = "AUTO";
		goto IL_0012;
		IL_0012:
		string text = ((string)obj).Trim().ToUpperInvariant();
		if (!(text == "CUSTOM") || stair2DRebarConfig_0?.CustomDcnSegments == null || stair2DRebarConfig_0.CustomDcnSegments.Count <= 0)
		{
			if (!(text == "FLAT"))
			{
				double num = Math.Max(100.0, stairLayout_0?.ActualRiserMm ?? 160.0);
				double num2 = Math.Max(180.0, stairLayout_0?.TreadMm ?? 280.0);
				double num3 = Math.Max(800.0, stairLayout_0?.StairWidthMm ?? 1200.0);
				if (stairLayout_0 == null || stairLayout_0.Preset != StairPreset.CustomDetailPlan || stairLayout_0.ImportedPlan == null || !stairLayout_0.ImportedPlan.IsValid)
				{
					if (stairLayout_0 != null && (stairLayout_0.Preset == StairPreset.ThreeFlightU || stairLayout_0.Preset == StairPreset.ThreeFlightUWinder))
					{
						double num4 = Math.Max(600.0, (stairLayout_0.FlightGapMm <= 300.0) ? (4.0 * num2) : stairLayout_0.FlightGapMm);
						int num5 = Math.Max(2, (int)Math.Round(num4 / num2));
						return new List<Stair2DDcnSegment>
						{
							new Stair2DDcnSegment
							{
								HorizontalLengthMm = num3,
								ElevationDeltaMm = 0.0,
								WidthMm = double_0,
								HeightMm = double_1
							},
							new Stair2DDcnSegment
							{
								HorizontalLengthMm = (double)num5 * num2,
								ElevationDeltaMm = (double)num5 * num,
								WidthMm = double_0,
								HeightMm = double_1
							},
							new Stair2DDcnSegment
							{
								HorizontalLengthMm = num3,
								ElevationDeltaMm = 0.0,
								WidthMm = double_0,
								HeightMm = double_1
							}
						};
					}
					if (stairLayout_0 != null && stairLayout_0.Preset == StairPreset.LShapeWinder)
					{
						int num6 = Math.Max(1, stairLayout_0.FirstWinderStepCount - 1);
						return new List<Stair2DDcnSegment>
						{
							new Stair2DDcnSegment
							{
								HorizontalLengthMm = num3 * 0.5,
								ElevationDeltaMm = 0.0,
								WidthMm = double_0,
								HeightMm = double_1
							},
							new Stair2DDcnSegment
							{
								HorizontalLengthMm = num3 * 0.5,
								ElevationDeltaMm = (double)num6 * num,
								WidthMm = double_0,
								HeightMm = double_1
							}
						};
					}
				}
				else
				{
					List<StairSectionBuilder.NajRTRhL3NXQFKk4gihb> list = StairSectionBuilder.UX7cqOR1NtI(stairLayout_0.ImportedPlan, num, stairLayout_0.TreadFinishMm);
					if (list != null && list.Count >= 3)
					{
						StairSectionBuilder.NajRTRhL3NXQFKk4gihb najRTRhL3NXQFKk4gihb = list[0];
						StairSectionBuilder.NajRTRhL3NXQFKk4gihb najRTRhL3NXQFKk4gihb2 = list[1];
						StairSectionBuilder.NajRTRhL3NXQFKk4gihb najRTRhL3NXQFKk4gihb3 = list[2];
						double horizontalLengthMm = Math.Max(700.0, najRTRhL3NXQFKk4gihb.WidthMm);
						double horizontalLengthMm2 = Math.Max(400.0, najRTRhL3NXQFKk4gihb2.RunLengthMm);
						double elevationDeltaMm = (double)Math.Max(1, najRTRhL3NXQFKk4gihb2.TreadCount) * num;
						double horizontalLengthMm3 = Math.Max(700.0, najRTRhL3NXQFKk4gihb3.WidthMm);
						return new List<Stair2DDcnSegment>
						{
							new Stair2DDcnSegment
							{
								HorizontalLengthMm = horizontalLengthMm,
								ElevationDeltaMm = 0.0,
								WidthMm = double_0,
								HeightMm = double_1
							},
							new Stair2DDcnSegment
							{
								HorizontalLengthMm = horizontalLengthMm2,
								ElevationDeltaMm = elevationDeltaMm,
								WidthMm = double_0,
								HeightMm = double_1
							},
							new Stair2DDcnSegment
							{
								HorizontalLengthMm = horizontalLengthMm3,
								ElevationDeltaMm = 0.0,
								WidthMm = double_0,
								HeightMm = double_1
							}
						};
					}
					bool flag = false;
					for (int i = 0; i < stairLayout_0.ImportedPlan.IntervalCount; i++)
					{
						if (stairLayout_0.ImportedPlan.IsWinderInterval(i))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						double num7 = Math.Max(700.0, num3);
						double horizontalLengthMm4 = Math.Max(300.0, double_2 - 2.0 * num7);
						return new List<Stair2DDcnSegment>
						{
							new Stair2DDcnSegment
							{
								HorizontalLengthMm = num7,
								ElevationDeltaMm = 0.0,
								WidthMm = double_0,
								HeightMm = double_1
							},
							new Stair2DDcnSegment
							{
								HorizontalLengthMm = horizontalLengthMm4,
								ElevationDeltaMm = 2.0 * num,
								WidthMm = double_0,
								HeightMm = double_1
							},
							new Stair2DDcnSegment
							{
								HorizontalLengthMm = num7,
								ElevationDeltaMm = 0.0,
								WidthMm = double_0,
								HeightMm = double_1
							}
						};
					}
				}
				return new List<Stair2DDcnSegment>
				{
					new Stair2DDcnSegment
					{
						HorizontalLengthMm = double_2,
						ElevationDeltaMm = 0.0,
						WidthMm = double_0,
						HeightMm = double_1
					}
				};
			}
			return new List<Stair2DDcnSegment>
			{
				new Stair2DDcnSegment
				{
					HorizontalLengthMm = double_2,
					ElevationDeltaMm = 0.0,
					WidthMm = double_0,
					HeightMm = double_1
				}
			};
		}
		return (from s in stair2DRebarConfig_0.CustomDcnSegments
			where s != null && (!(s.HorizontalLengthMm < 25.0) || Math.Abs(s.ElevationDeltaMm) >= 25.0)
			select s.Clone()).ToList();
	}

	private static Rect n3ocKs2cnu7(Stair2DDrawingResult stair2DDrawingResult_0, object object_1, List<StairRebarScheduleRow> list_0, double double_0, double double_1, double double_2)
	{
		//IL_0b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		double num = 0.008181818181818182 * double_2;
		double num2 = 1.8 * double_2 * 0.88;
		double num3 = 1.8 * double_2 * 0.95;
		double height = 2.6 * double_2 * 0.9;
		double[] array = new double[11]
		{
			0.0,
			1405.292 * num,
			2405.292 * num,
			7405.292 * num,
			8405.292 * num,
			10405.292 * num,
			11405.292 * num,
			12405.292 * num,
			13405.292 * num,
			15405.292 * num,
			17405.292 * num
		};
		double num4 = array[10];
		double num5 = 2000.0 * num;
		stair2DDrawingResult_0.CadBlocks.Add(new CadBlockInsertData
		{
			BlockName = "HT_Tieude",
			X = double_0,
			Y = double_1 - num5,
			Scale = num,
			Layer = "HT_net khung"
		});
		lZ7cKcKsdRm(scene, double_0, double_1 - num5, num4, num5, "HT_net khung", bool_0: true, bool_1: true);
		scene.Texts.Add(new SceneText
		{
			X = double_0 + num4 * 0.5,
			Y = double_1 - num5 * 0.25,
			Text = "BẢNG THỐNG KÊ CỐT THÉP",
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER",
			IbssmKhcXGS = true
		});
		string[] array2 = new string[10] { "CK", "SH", "HÌNH DẠNG", "Ø", "DÀI", "SL/CK", "CK", "TỔNG", "DÀI (m)", "KL (kg)" };
		double num6 = double_1 - num5 * 0.46;
		scene.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = num6,
			X2 = double_0 + num4,
			Y2 = num6,
			Layer = "HT_manh",
			Symbol = true,
			PLesm6YV1ye = true
		});
		for (int i = 0; i < 10; i++)
		{
			if (i > 0)
			{
				scene.Lines.Add(new SceneLine
				{
					X1 = double_0 + array[i],
					Y1 = double_1 - num5,
					X2 = double_0 + array[i],
					Y2 = num6,
					Layer = "HT_manh",
					Symbol = true,
					PLesm6YV1ye = true
				});
			}
			scene.Texts.Add(new SceneText
			{
				X = double_0 + 0.5 * (array[i] + array[i + 1]),
				Y = double_1 - num5 * 0.74,
				Text = array2[i],
				Height = num3 * 0.78,
				Layer = "HT_text",
				Align = "CENTER",
				IbssmKhcXGS = true
			});
		}
		double num7 = double_1 - num5;
		foreach (StairRebarScheduleRow item in list_0)
		{
			double num8 = (string.Equals(item.ShapeBlockName, "HT_KXD", StringComparison.OrdinalIgnoreCase) ? 1600.0 : ((!(item.ShapeBlockName == "HT_07") && !(item.ShapeBlockName == "HT_12")) ? 950.0 : 1250.0)) * num;
			double num9 = num7 - num8;
			double num10 = num7 - num8 * 0.5;
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal)
			{
				["SHT"] = item.Mark.ToString(CultureInfo.InvariantCulture),
				["DK"] = item.DiameterMm.ToString(CultureInfo.InvariantCulture),
				["CDT"] = item.LengthPerBarMm.ToString(CultureInfo.InvariantCulture),
				["SCK"] = item.CountPerComponent.ToString(CultureInfo.InvariantCulture),
				["MCK"] = item.ComponentCount.ToString(CultureInfo.InvariantCulture),
				["ALL_CK"] = item.TotalCount.ToString(CultureInfo.InvariantCulture),
				["Length"] = item.TotalLengthM.ToString("0.00", CultureInfo.InvariantCulture),
				["Lenght"] = item.TotalLengthM.ToString("0.00", CultureInfo.InvariantCulture),
				["KL"] = item.TotalWeightKg.ToString("0.00", CultureInfo.InvariantCulture)
			};
			for (int j = 0; j < item.SegmentLengthsMm.Count && j < 7; j++)
			{
				dictionary[$"L{j + 1}"] = item.SegmentLengthsMm[j].ToString(CultureInfo.InvariantCulture);
			}
			if (item.AngleDeg > 0)
			{
				dictionary["Goc"] = $"{item.AngleDeg}°";
			}
			stair2DDrawingResult_0.CadBlocks.Add(new CadBlockInsertData
			{
				BlockName = item.ShapeBlockName,
				X = double_0,
				Y = num7,
				Scale = num,
				Layer = "HT_manh",
				Attributes = dictionary
			});
			lZ7cKcKsdRm(scene, double_0, num9, num4, num8, "HT_manh", bool_0: true, bool_1: true);
			stair2DDrawingResult_0.ScheduleRowBoundsByMark[item.Mark] = new Rect(double_0, num9, num4, num8);
			for (int k = 1; k < 10; k++)
			{
				scene.Lines.Add(new SceneLine
				{
					X1 = double_0 + array[k],
					Y1 = num9,
					X2 = double_0 + array[k],
					Y2 = num7,
					Layer = "HT_manh",
					Symbol = true,
					PLesm6YV1ye = true
				});
			}
			double num11 = 6.13 * num;
			double cX = double_0 + 0.5 * (array[1] + array[2]);
			scene.Circles.Add(new SceneCircle
			{
				CX = cX,
				CY = num10,
				R = 30.0 * num11,
				Layer = "HT_manh",
				Symbol = true,
				DcPsm7lB4LY = true
			});
			pYAcKmaioh6(scene, item, double_0 + array[2], double_0 + array[3], num7, num10, num11, num2 * 0.76, !string.Equals(item.ShapeBlockName, "HT_KXD", StringComparison.OrdinalIgnoreCase));
			string[] array3 = new string[10]
			{
				item.ComponentName,
				item.Mark.ToString(CultureInfo.InvariantCulture),
				string.Empty,
				item.DiameterMm.ToString(CultureInfo.InvariantCulture),
				item.LengthPerBarMm.ToString(CultureInfo.InvariantCulture),
				item.CountPerComponent.ToString(CultureInfo.InvariantCulture),
				item.ComponentCount.ToString(CultureInfo.InvariantCulture),
				item.TotalCount.ToString(CultureInfo.InvariantCulture),
				item.TotalLengthM.ToString("0.00", CultureInfo.InvariantCulture),
				item.TotalWeightKg.ToString("0.00", CultureInfo.InvariantCulture)
			};
			for (int l = 0; l < 10; l++)
			{
				if (l != 2 && !string.IsNullOrEmpty(array3[l]))
				{
					scene.Texts.Add(new SceneText
					{
						X = double_0 + 0.5 * (array[l] + array[l + 1]),
						Y = num10,
						Text = array3[l],
						Height = num2 * 0.9,
						Layer = "HT_text",
						Align = "CENTER",
						IbssmKhcXGS = (l > 0)
					});
				}
			}
			num7 = num9;
		}
		double num12 = 900.0 * num;
		double num13 = num7 - num12;
		string text = stair2DDrawingResult_0.TotalWeightKg.ToString("0.00", CultureInfo.InvariantCulture);
		stair2DDrawingResult_0.CadBlocks.Add(new CadBlockInsertData
		{
			BlockName = "HT_Tong",
			X = double_0,
			Y = num7,
			Scale = num,
			Layer = "HT_net khung",
			Attributes = new Dictionary<string, string>(StringComparer.Ordinal)
			{
				["KL"] = text,
				["TONG"] = text
			}
		});
		lZ7cKcKsdRm(scene, double_0, num13, num4, num12, "HT_net khung", bool_0: true, bool_1: true);
		scene.Texts.Add(new SceneText
		{
			X = double_0 + 0.5 * (array[0] + array[9]),
			Y = num13 + num12 * 0.5,
			Text = "TỔNG KHỐI LƯỢNG CỐT THÉP (kg)",
			Height = num3 * 0.9,
			Layer = "HT_Name",
			Align = "CENTER",
			IbssmKhcXGS = true
		});
		scene.Texts.Add(new SceneText
		{
			X = double_0 + 0.5 * (array[9] + array[10]),
			Y = num13 + num12 * 0.5,
			Text = text,
			Height = num3 * 0.9,
			Layer = "HT_Name",
			Align = "CENTER",
			IbssmKhcXGS = true
		});
		double num14 = double_1 - num13;
		return new Rect(double_0, num13, num4, num14);
	}

	private static void S1ocKHipjNg(Stair2DDrawingResult stair2DDrawingResult_0, Stair2DRebarConfig stair2DRebarConfig_0, string string_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		if (stair2DDrawingResult_0?.Scene?.Dims == null)
		{
			return;
		}
		List<SceneDimension> list = new List<SceneDimension>();
		for (int i = 0; i < stair2DDrawingResult_0.Scene.Dims.Count; i++)
		{
			SceneDimension iwGfUosmEKvn1UoNYvB9 = stair2DDrawingResult_0.Scene.Dims[i];
			if (iwGfUosmEKvn1UoNYvB9 == null)
			{
				continue;
			}
			string text = $"{string_0}_AUTO_DIM_{i}";
			if (stair2DRebarConfig_0 == null || !stair2DRebarConfig_0.IsDimHidden(text))
			{
				double num = stair2DRebarConfig_0?.GetDimOffset(text) ?? 0.0;
				if (!(Math.Abs(num) <= 0.01))
				{
					iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh += num;
				}
				list.Add(iwGfUosmEKvn1UoNYvB9);
				stair2DDrawingResult_0.DimHandles.Add(fdncKUf13hs((string)(object)iwGfUosmEKvn1UoNYvB9, text, string_0, bool_0: false, double_3));
			}
		}
		stair2DDrawingResult_0.Scene.Dims.Clear();
		stair2DDrawingResult_0.Scene.Dims.AddRange(list);
		if (stair2DRebarConfig_0?.CustomDims == null || stair2DRebarConfig_0.CustomDims.Count == 0)
		{
			return;
		}
		foreach (Stair2DCustomDimItem customDim in stair2DRebarConfig_0.CustomDims)
		{
			if (customDim == null || !string.Equals(customDim.BlockKey, string_0, StringComparison.OrdinalIgnoreCase) || stair2DRebarConfig_0.IsDimHidden(customDim.DimKey))
			{
				continue;
			}
			Point val = new Point(double_0 + (customDim.P1Local?.X ?? 0.0), double_1 + (customDim.P1Local?.Y ?? 0.0));
			Point val2 = new Point(double_0 + (customDim.P2Local?.X ?? 0.0), double_1 + (customDim.P2Local?.Y ?? 0.0));
			string text2 = (string.IsNullOrWhiteSpace(customDim.Orientation) ? "H" : customDim.Orientation.Trim().ToUpperInvariant());
			double dimOffset = stair2DRebarConfig_0.GetDimOffset(customDim.DimKey);
			double n0AsmoeEyRh;
			if (customDim.DimLinePointLocal == null || (Math.Abs(customDim.DimLinePointLocal.X) <= 0.0001 && !(Math.Abs(customDim.DimLinePointLocal.Y) > 0.0001)))
			{
				n0AsmoeEyRh = ((!(text2 == "A")) ? (((!(text2 == "V")) ? double_1 : double_0) + customDim.DimPosLocal + dimOffset) : (customDim.DimPosLocal + dimOffset));
			}
			else
			{
				Point val3 = new Point(double_0 + customDim.DimLinePointLocal.X, double_1 + customDim.DimLinePointLocal.Y);
				if (!(text2 == "V"))
				{
					if (!(text2 == "A"))
					{
						n0AsmoeEyRh = val3.Y + dimOffset;
					}
					else
					{
						double num2 = val2.X - val.X;
						double num3 = val2.Y - val.Y;
						double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
						double num5 = ((!(num4 <= 1E-06)) ? ((0.0 - num3) / num4) : 0.0);
						double num6 = ((num4 <= 1E-06) ? 1.0 : (num2 / num4));
						n0AsmoeEyRh = (val3.X - val.X) * num5 + (val3.Y - val.Y) * num6 + dimOffset;
					}
				}
				else
				{
					n0AsmoeEyRh = val3.X + dimOffset;
				}
			}
			double num7;
			if (text2 == "V")
			{
				num7 = Math.Abs(val2.Y - val.Y);
			}
			else
			{
				num7 = ((text2 == "A") ? Math.Sqrt((val2.X - val.X) * (val2.X - val.X) + (val2.Y - val.Y) * (val2.Y - val.Y)) : Math.Abs(val2.X - val.X));
			}
			double num8 = ((customDim.LinearScale <= 1E-06) ? double_2 : customDim.LinearScale);
			int num9 = Math.Max(1, (int)Math.Round(num7 * num8));
			SceneDimension iwGfUosmEKvn1UoNYvB10 = new SceneDimension
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				N0AsmoeEyRh = n0AsmoeEyRh,
				Orientation = text2,
				Layer = "HT_dim",
				XYSsmklBOOc = num8,
				Text = num9.ToString(CultureInfo.InvariantCulture)
			};
			stair2DDrawingResult_0.Scene.Dims.Add(iwGfUosmEKvn1UoNYvB10);
			stair2DDrawingResult_0.DimHandles.Add(fdncKUf13hs((string)(object)iwGfUosmEKvn1UoNYvB10, customDim.DimKey, string_0, bool_0: true, double_3));
		}
	}

	private static DimensionHandle fdncKUf13hs(string string_0, string string_1, string string_2, bool bool_0, double double_0)
	{
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		string text = ((!string.IsNullOrWhiteSpace(((SceneDimension)(object)string_0).Orientation)) ? ((SceneDimension)(object)string_0).Orientation.Trim().ToUpperInvariant() : "H");
		double num = Math.Max(35.0, 2.2 * double_0);
		Point dimLineStartScene;
		Point dimLineEndScene;
		Rect hitBoundsMm;
		if (!(text == "V"))
		{
			if (!(text == "A"))
			{
				dimLineStartScene = new Point(Math.Min(((SceneDimension)(object)string_0).X1, ((SceneDimension)(object)string_0).X2), ((SceneDimension)(object)string_0).N0AsmoeEyRh);
				dimLineEndScene = new Point(Math.Max(((SceneDimension)(object)string_0).X1, ((SceneDimension)(object)string_0).X2), ((SceneDimension)(object)string_0).N0AsmoeEyRh);
				hitBoundsMm = new Rect(dimLineStartScene.X, ((SceneDimension)(object)string_0).N0AsmoeEyRh - num, Math.Max(20.0, dimLineEndScene.X - dimLineStartScene.X), 2.0 * num);
			}
			else
			{
				double num2 = ((SceneDimension)(object)string_0).X2 - ((SceneDimension)(object)string_0).X1;
				double num3 = ((SceneDimension)(object)string_0).Y2 - ((SceneDimension)(object)string_0).Y1;
				double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
				double num5 = ((num4 <= 1E-06) ? 0.0 : ((0.0 - num3) / num4));
				double num6 = ((num4 <= 1E-06) ? 1.0 : (num2 / num4));
				dimLineStartScene = new Point(((SceneDimension)(object)string_0).X1 + num5 * ((SceneDimension)(object)string_0).N0AsmoeEyRh, ((SceneDimension)(object)string_0).Y1 + num6 * ((SceneDimension)(object)string_0).N0AsmoeEyRh);
				dimLineEndScene = new Point(((SceneDimension)(object)string_0).X2 + num5 * ((SceneDimension)(object)string_0).N0AsmoeEyRh, ((SceneDimension)(object)string_0).Y2 + num6 * ((SceneDimension)(object)string_0).N0AsmoeEyRh);
				double num7 = Math.Min(dimLineStartScene.X, dimLineEndScene.X) - num;
				double num8 = Math.Max(dimLineStartScene.X, dimLineEndScene.X) + num;
				double num9 = Math.Min(dimLineStartScene.Y, dimLineEndScene.Y) - num;
				double num10 = Math.Max(dimLineStartScene.Y, dimLineEndScene.Y) + num;
				hitBoundsMm = new Rect(num7, num9, Math.Max(20.0, num8 - num7), Math.Max(20.0, num10 - num9));
			}
		}
		else
		{
			dimLineStartScene = new Point(((SceneDimension)(object)string_0).N0AsmoeEyRh, Math.Min(((SceneDimension)(object)string_0).Y1, ((SceneDimension)(object)string_0).Y2));
			dimLineEndScene = new Point(((SceneDimension)(object)string_0).N0AsmoeEyRh, Math.Max(((SceneDimension)(object)string_0).Y1, ((SceneDimension)(object)string_0).Y2));
			hitBoundsMm = new Rect(((SceneDimension)(object)string_0).N0AsmoeEyRh - num, dimLineStartScene.Y, 2.0 * num, Math.Max(20.0, dimLineEndScene.Y - dimLineStartScene.Y));
		}
		return new DimensionHandle
		{
			DimKey = string_1,
			BlockKey = string_2,
			DisplayText = (((SceneDimension)(object)string_0).Text ?? string.Empty),
			IsCustom = bool_0,
			Orientation = text,
			LinearScale = ((((SceneDimension)(object)string_0).XYSsmklBOOc <= 1E-06) ? 1.0 : ((SceneDimension)(object)string_0).XYSsmklBOOc),
			P1Scene = new Point(((SceneDimension)(object)string_0).X1, ((SceneDimension)(object)string_0).Y1),
			P2Scene = new Point(((SceneDimension)(object)string_0).X2, ((SceneDimension)(object)string_0).Y2),
			DimLineStartScene = dimLineStartScene,
			DimLineEndScene = dimLineEndScene,
			HitBoundsMm = hitBoundsMm
		};
	}

	private static void z4KcKLEu1Yf(Stair2DDrawingResult stair2DDrawingResult_0, Stair2DRebarConfig stair2DRebarConfig_0, string string_0, double double_0, double double_1, double double_2)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		if (stair2DRebarConfig_0?.CustomTags == null || stair2DRebarConfig_0.CustomTags.Count == 0)
		{
			return;
		}
		foreach (Stair2DCustomTagItem customTag in stair2DRebarConfig_0.CustomTags)
		{
			if (customTag != null && string.Equals(customTag.BlockKey, string_0, StringComparison.OrdinalIgnoreCase) && !stair2DRebarConfig_0.IsTagHidden(customTag.TagKey))
			{
				Point point_ = new Point(double_0 + (customTag.PickPointLocal?.X ?? 0.0), double_1 + (customTag.PickPointLocal?.Y ?? 0.0));
				StairPlanPoint tagPickOverride = stair2DRebarConfig_0.GetTagPickOverride(customTag.TagKey);
				if (tagPickOverride != null)
				{
					point_ = new Point(double_0 + tagPickOverride.X, double_1 + tagPickOverride.Y);
				}
				List<Point> list_ = null;
				Point value = new Point(double_0 + (customTag.ShelfPointLocal?.X ?? (point_.X + 220.0)), double_1 + (customTag.ShelfPointLocal?.Y ?? (point_.Y + 160.0)));
				StairPlanPoint tagOffset = stair2DRebarConfig_0.GetTagOffset(customTag.TagKey);
				Point point_2 = new Point(value.X + tagOffset.X, value.Y + tagOffset.Y);
				string string_1 = nrfcKCpReNX(stair2DDrawingResult_0, string_0, customTag, point_);
				tZ9cKlRyBiR(stair2DDrawingResult_0, point_, point_2, string_1, customTag.Mark, customTag.CircleOnRight, list_, double_2, customTag.TagKey, string_0, value, bool_1: true, customTag.IsDotTag, new Point(double_0, double_1));
			}
		}
	}

	private static string nrfcKCpReNX(Stair2DDrawingResult stair2DDrawingResult_0, string string_0, Stair2DCustomTagItem stair2DCustomTagItem_0, Point point_0)
	{
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		if (stair2DCustomTagItem_0 == null)
		{
			return string.Empty;
		}
		string result = (string.IsNullOrWhiteSpace(stair2DCustomTagItem_0.SpecText) ? $"#{stair2DCustomTagItem_0.Mark}" : stair2DCustomTagItem_0.SpecText);
		if (stair2DDrawingResult_0 == null)
		{
			return result;
		}
		if (stair2DDrawingResult_0.SelectableRebars != null && stair2DDrawingResult_0.SelectableRebars.Count > 0)
		{
			StairRebarDefinition stairRebarDefinition2 = null;
			if (!stair2DCustomTagItem_0.IsDotTag)
			{
				double num = double.MaxValue;
				StairRebarDefinition stairRebarDefinition3 = null;
				double num2 = double.MaxValue;
				StairRebarDefinition stairRebarDefinition4 = null;
				foreach (StairRebarDefinition selectableRebar in stair2DDrawingResult_0.SelectableRebars)
				{
					if (selectableRebar != null && !selectableRebar.IsDotGroup && string.Equals(selectableRebar.BlockKey, string_0, StringComparison.OrdinalIgnoreCase))
					{
						double num3 = ilIcKeBN6L0(point_0, selectableRebar.PointsScene);
						if (!(num3 >= num2))
						{
							num2 = num3;
							stairRebarDefinition4 = selectableRebar;
						}
						if (selectableRebar.Mark == stair2DCustomTagItem_0.Mark && num3 < num)
						{
							num = num3;
							stairRebarDefinition3 = selectableRebar;
						}
					}
				}
				if (stairRebarDefinition4 == null || !(num2 <= 25.0) || !(num > 80.0))
				{
					if (stairRebarDefinition3 != null)
					{
						stairRebarDefinition2 = stairRebarDefinition3;
					}
					else if (stairRebarDefinition4 != null && num2 <= 140.0)
					{
						stairRebarDefinition2 = stairRebarDefinition4;
					}
				}
				else
				{
					stairRebarDefinition2 = stairRebarDefinition4;
				}
			}
			else
			{
				double num4 = double.MaxValue;
				StairRebarDefinition stairRebarDefinition5 = null;
				StairRebarDefinition stairRebarDefinition6 = null;
				foreach (StairRebarDefinition selectableRebar2 in stair2DDrawingResult_0.SelectableRebars)
				{
					if (selectableRebar2 == null || !selectableRebar2.IsDotGroup || !string.Equals(selectableRebar2.BlockKey, string_0, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					if (selectableRebar2.Mark == stair2DCustomTagItem_0.Mark && stairRebarDefinition6 == null)
					{
						stairRebarDefinition6 = selectableRebar2;
					}
					if (selectableRebar2.DotCentersScene == null)
					{
						continue;
					}
					foreach (Point item in selectableRebar2.DotCentersScene)
					{
						Point current3 = item;
						double num5 = Math.Sqrt((point_0.X - current3.X) * (point_0.X - current3.X) + (point_0.Y - current3.Y) * (point_0.Y - current3.Y));
						if (num5 < num4)
						{
							num4 = num5;
							stairRebarDefinition5 = selectableRebar2;
						}
					}
				}
				if (stairRebarDefinition5 == null || num4 > 140.0)
				{
					if (stairRebarDefinition6 == null)
					{
						if (stairRebarDefinition5 != null)
						{
							stairRebarDefinition2 = stairRebarDefinition5;
						}
					}
					else
					{
						stairRebarDefinition2 = stairRebarDefinition6;
					}
				}
				else
				{
					stairRebarDefinition2 = stairRebarDefinition5;
				}
			}
			if (stairRebarDefinition2 != null && !string.IsNullOrWhiteSpace(stairRebarDefinition2.SpecText))
			{
				stair2DCustomTagItem_0.Mark = stairRebarDefinition2.Mark;
				stair2DCustomTagItem_0.SpecText = stairRebarDefinition2.SpecText;
				return stairRebarDefinition2.SpecText;
			}
		}
		if (stair2DDrawingResult_0.RebarTargets != null && stair2DDrawingResult_0.RebarTargets.Count > 0)
		{
			StairRebarTagAnchor stairRebarTagAnchor = null;
			double num6 = double.MaxValue;
			foreach (StairRebarTagAnchor rebarTarget in stair2DDrawingResult_0.RebarTargets)
			{
				if (rebarTarget != null && string.Equals(rebarTarget.BlockKey, string_0, StringComparison.OrdinalIgnoreCase) && rebarTarget.Mark == stair2DCustomTagItem_0.Mark)
				{
					double num10;
					if (rebarTarget.IsDot)
					{
						double x = point_0.X;
						Point dotCenterScene = rebarTarget.DotCenterScene;
						double num7 = x - dotCenterScene.X;
						double x2 = point_0.X;
						dotCenterScene = rebarTarget.DotCenterScene;
						double num8 = num7 * (x2 - dotCenterScene.X);
						double y = point_0.Y;
						dotCenterScene = rebarTarget.DotCenterScene;
						double num9 = y - dotCenterScene.Y;
						double y2 = point_0.Y;
						dotCenterScene = rebarTarget.DotCenterScene;
						num10 = Math.Sqrt(num8 + num9 * (y2 - dotCenterScene.Y));
					}
					else
					{
						num10 = AFXcKibRp1f(point_0, rebarTarget.SegStartScene, rebarTarget.SegEndScene);
					}
					double num11 = num10;
					if (num11 < num6)
					{
						num6 = num11;
						stairRebarTagAnchor = rebarTarget;
					}
				}
			}
			if (stairRebarTagAnchor != null && !string.IsNullOrWhiteSpace(stairRebarTagAnchor.SpecText))
			{
				stair2DCustomTagItem_0.Mark = stairRebarTagAnchor.Mark;
				stair2DCustomTagItem_0.SpecText = stairRebarTagAnchor.SpecText;
				return stairRebarTagAnchor.SpecText;
			}
		}
		return result;
	}

	private static double AFXcKibRp1f(Point point_0, Point point_1, Point point_2)
	{
		double num = point_2.X - point_1.X;
		double num2 = point_2.Y - point_1.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-08)
		{
			double num4 = ((point_0.X - point_1.X) * num + (point_0.Y - point_1.Y) * num2) / num3;
			if (num4 >= 0.0)
			{
				if (!(num4 <= 1.0))
				{
					num4 = 1.0;
				}
			}
			else
			{
				num4 = 0.0;
			}
			double num5 = point_1.X + num4 * num;
			double num6 = point_1.Y + num4 * num2;
			double num7 = point_0.X - num5;
			double num8 = point_0.Y - num6;
			return Math.Sqrt(num7 * num7 + num8 * num8);
		}
		double num9 = point_0.X - point_1.X;
		double num10 = point_0.Y - point_1.Y;
		return Math.Sqrt(num9 * num9 + num10 * num10);
	}

	private static double ilIcKeBN6L0(Point point_0, IReadOnlyList<Point> ireadOnlyList_0)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			return double.MaxValue;
		}
		if (ireadOnlyList_0.Count != 1)
		{
			double num = double.MaxValue;
			for (int i = 0; i + 1 < ireadOnlyList_0.Count; i++)
			{
				double num2 = AFXcKibRp1f(point_0, ireadOnlyList_0[i], ireadOnlyList_0[i + 1]);
				if (!(num2 >= num))
				{
					num = num2;
				}
			}
			return num;
		}
		double x = point_0.X;
		Point val = ireadOnlyList_0[0];
		double num3 = x - val.X;
		double y = point_0.Y;
		val = ireadOnlyList_0[0];
		double num4 = y - val.Y;
		return Math.Sqrt(num3 * num3 + num4 * num4);
	}

	private static void tZ9cKlRyBiR(Stair2DDrawingResult stair2DDrawingResult_0, Point point_0, Point point_1, string string_0, int int_0, bool bool_0, List<Point> list_0, double double_0, string string_1 = "", string string_2 = "", System.Windows.Point? nullable_0 = null, bool bool_1 = false, bool bool_2 = false, System.Windows.Point? nullable_1 = null)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_0850: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_086d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		double num = 0.74 * double_0;
		double num2 = Math.Max(4.2 * num, (double)(string_0?.Length ?? 4) * 1.08 * num);
		double num3 = num2 + 1.1 * num;
		double num4 = 2.4 * num;
		List<Point> list = new List<Point> { point_0 };
		if (list_0 != null && list_0.Count > 0)
		{
			list.AddRange(list_0);
		}
		double num5 = list.Min((Point p) => p.X);
		double num6 = list.Max((Point p) => p.X);
		double num7 = 0.5 * (num5 + num6);
		double y = point_1.Y;
		Point val;
		double num8;
		if (nullable_0.HasValue)
		{
			double x = point_1.X;
			val = nullable_0.Value;
			num8 = x - val.X;
		}
		else
		{
			num8 = 0.0;
		}
		double num9 = num8;
		double num10;
		if (!bool_1)
		{
			num10 = ((!bool_0) ? (num5 - num3) : (num6 + num3));
		}
		else if (nullable_0.HasValue)
		{
			val = nullable_0.GetValueOrDefault();
			num10 = val.X;
		}
		else
		{
			num10 = point_1.X;
		}
		double num11 = num10 + num9;
		bool flag;
		if (!(flag = ((Math.Abs(num9) <= 5.0) ? bool_0 : (num11 >= num7))))
		{
			list.Sort((Point a, Point b) => b.X.CompareTo(a.X));
		}
		else
		{
			list.Sort((Point a, Point b) => a.X.CompareTo(b.X));
		}
		double val2 = ((!flag) ? (num11 + num3) : (num11 - num3));
		double num12 = ((!flag) ? Math.Max(num6, val2) : Math.Min(num5, val2));
		double num13 = 20.0 * (double_0 / 25.0);
		string zvmsmpKLeg = ((!bool_2) ? $"HT_dim_{(int)Math.Round(double_0)}_R" : "NONE");
		for (int num14 = 0; num14 < list.Count; num14++)
		{
			Point val3 = list[num14];
			Point item = val3;
			if (!bool_2)
			{
				scene.Lines.Add(new SceneLine
				{
					X1 = val3.X - 16.0,
					Y1 = val3.Y - 16.0,
					X2 = val3.X + 16.0,
					Y2 = val3.Y + 16.0,
					Layer = "HT_manh",
					Symbol = true,
					PLesm6YV1ye = true
				});
			}
			else
			{
				scene.Circles.Add(new SceneCircle
				{
					CX = val3.X,
					CY = val3.Y,
					R = num13,
					Layer = "HT_manh",
					Symbol = true,
					DcPsm7lB4LY = false
				});
				if (Math.Abs(val3.Y - y) > num13)
				{
					item = new Point(val3.X, (y < val3.Y) ? (val3.Y - num13) : (val3.Y + num13));
				}
			}
			if (Math.Abs(item.Y - y) <= 1.0)
			{
				if (num14 == 0)
				{
					scene.Leaders.Add(new SceneLeader
					{
						gY6smd5Z7uL = new List<Point>
						{
							new Point(num12, y),
							new Point(num11, y)
						},
						Layer = "HT_manh",
						zvmsmpKLeg6 = zvmsmpKLeg
					});
				}
				continue;
			}
			if (num14 != 0)
			{
				scene.Leaders.Add(new SceneLeader
				{
					gY6smd5Z7uL = new List<Point>
					{
						item,
						new Point(val3.X, y)
					},
					Layer = "HT_manh",
					zvmsmpKLeg6 = zvmsmpKLeg
				});
				continue;
			}
			List<Point> list2 = new List<Point>
			{
				item,
				new Point(val3.X, y)
			};
			if (!(Math.Abs(num12 - val3.X) <= 1.0))
			{
				list2.Add(new Point(num12, y));
			}
			list2.Add(new Point(num11, y));
			scene.Leaders.Add(new SceneLeader
			{
				gY6smd5Z7uL = list2,
				Layer = "HT_manh",
				zvmsmpKLeg6 = zvmsmpKLeg
			});
		}
		double num15 = ((!flag) ? (num11 - num4) : (num11 + num4));
		double x2 = ((!flag) ? (num11 + num2 * 0.5 + 0.35 * num) : (num11 - num2 * 0.5 - 0.35 * num));
		scene.Circles.Add(new SceneCircle
		{
			CX = num15,
			CY = y,
			R = num4,
			Layer = "HT_manh",
			Symbol = true,
			DcPsm7lB4LY = true
		});
		scene.Texts.Add(new SceneText
		{
			X = num15,
			Y = y,
			Text = int_0.ToString(CultureInfo.InvariantCulture),
			Height = 1.85 * double_0 * 0.85,
			Layer = "HT_Name",
			Align = "CENTER",
			IbssmKhcXGS = true
		});
		scene.Texts.Add(new SceneText
		{
			X = x2,
			Y = y + 1.35 * num,
			Text = (string_0 ?? string.Empty),
			Height = 1.85 * double_0 * 0.85,
			Layer = "HT_text",
			Align = "CENTER",
			IbssmKhcXGS = true
		});
		stair2DDrawingResult_0.CadBlocks.Add(new CadBlockInsertData
		{
			BlockName = ((!flag) ? "HT_T2" : "HT_T6"),
			X = num11,
			Y = y,
			Scale = num,
			Layer = "HT_text",
			Attributes = new Dictionary<string, string>(StringComparer.Ordinal)
			{
				["DK2"] = (string_0 ?? string.Empty).Replace("Ø", "%%c"),
				["SH3"] = int_0.ToString(CultureInfo.InvariantCulture)
			}
		});
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			double num16 = ((!flag) ? (num15 - num4) : (num11 - num3));
			double num17 = ((!flag) ? (num11 + num3) : (num15 + num4));
			double num18 = y - num4 - 4.0;
			double num19 = y + Math.Max(num4, 1.35 * num + 1.85 * double_0 * 0.55) + 4.0;
			stair2DDrawingResult_0.TagHandles.Add(new RebarTagPlacement
			{
				TagKey = string_1,
				BlockKey = string_2,
				Mark = int_0,
				SpecText = (string_0 ?? string.Empty),
				IsCustom = bool_1,
				IsDotTag = bool_2,
				CircleOnRight = flag,
				BlockOriginScene = (nullable_1 ?? new Point(0.0, 0.0)),
				BaseShelfPointScene = (nullable_0 ?? point_1),
				CurrentShelfPointScene = new Point(num11, y),
				PickPointsScene = new List<Point>(list),
				HitBoundsMm = new Rect(num16 - 4.0, num18, Math.Max(24.0, num17 - num16 + 8.0), Math.Max(20.0, num19 - num18))
			});
		}
	}

	private static void xoQcKMwt6wU(Stair2DDrawingResult stair2DDrawingResult_0, double double_0, double double_1, double double_2, string string_0, double double_3)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		double num = 0.74 * double_3;
		double num2 = double_2 / 1000.0;
		string text;
		if (Math.Abs(num2) >= 0.0001)
		{
			text = ((num2 > 0.0) ? $"+{num2:0.000}" : $"{num2:0.000}");
		}
		else
		{
			text = "±0.000";
		}
		string value = ((Math.Abs(num2) >= 0.0001) ? text : "%%p0.000");
		double num3 = 2.2 * num;
		double num4 = 1.8 * num;
		scene.Lines.Add(new SceneLine
		{
			X1 = double_0 - 2.8 * num,
			Y1 = double_1,
			X2 = double_0 + 6.0 * num,
			Y2 = double_1,
			Layer = "HT_dim",
			Symbol = true,
			PLesm6YV1ye = true
		});
		scene.Polys.Add(new ScenePolyline
		{
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_0, double_1),
				new Point(double_0 - num4, double_1 + num3),
				new Point(double_0 + num4, double_1 + num3)
			},
			kjdsmf7ri0R = true,
			Layer = "HT_dim",
			Symbol = true,
			uVismWraRWF = true
		});
		scene.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = double_1 + num3,
			X2 = double_0 + 10.5 * num,
			Y2 = double_1 + num3,
			Layer = "HT_dim",
			Symbol = true,
			PLesm6YV1ye = true
		});
		scene.Texts.Add(new SceneText
		{
			X = double_0 + 5.2 * num,
			Y = double_1 + num3 + 1.5 * num,
			Text = text,
			Height = 1.85 * double_3 * 0.85,
			Layer = "HT_text",
			Align = "CENTER",
			IbssmKhcXGS = true
		});
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			scene.Texts.Add(new SceneText
			{
				X = double_0 + 5.2 * num,
				Y = double_1 + num3 + 4.2 * num,
				Text = string_0,
				Height = 1.85 * double_3 * 0.9,
				Layer = "HT_Name",
				Align = "CENTER"
			});
		}
		stair2DDrawingResult_0.CadBlocks.Add(new CadBlockInsertData
		{
			BlockName = "HT_block_CT",
			X = double_0,
			Y = double_1,
			Scale = num,
			Layer = "HT_dim",
			Attributes = new Dictionary<string, string>(StringComparer.Ordinal) { ["CT"] = value }
		});
	}

	private static void zdIcK9nDPJ6(Stair2DDrawingResult stair2DDrawingResult_0, double double_0, double double_1, double double_2, double double_3, string string_0, bool bool_0, double double_4)
	{
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		double num = 0.74 * double_4;
		double num2 = 4.6 * num;
		double num3 = (bool_0 ? double_2 : double_0);
		double num4 = (bool_0 ? double_3 : (double_1 - num2));
		double y = (bool_0 ? (double_3 - num2) : double_3);
		scene.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = double_2,
			Y2 = y,
			Layer = "HT_grid",
			fswsmQdDQEI = "CENTER",
			Symbol = true
		});
		scene.Circles.Add(new SceneCircle
		{
			CX = num3,
			CY = num4,
			R = num2,
			Layer = "HT_grid",
			Symbol = true,
			DcPsm7lB4LY = true
		});
		scene.Texts.Add(new SceneText
		{
			X = num3,
			Y = num4,
			Text = string_0,
			Height = 2.6 * double_4 * 0.95,
			Layer = "HT_Name",
			Align = "CENTER",
			IbssmKhcXGS = true
		});
		stair2DDrawingResult_0.CadBlocks.Add(new CadBlockInsertData
		{
			BlockName = "HT_block_GRID1",
			X = num3,
			Y = num4,
			Scale = num,
			Layer = "HT_grid",
			Attributes = new Dictionary<string, string>(StringComparer.Ordinal) { ["GRID"] = string_0 }
		});
	}

	private static void xsGcKxyvUeI(Stair2DDrawingResult stair2DDrawingResult_0, double double_0, double double_1, double double_2, double double_3, string string_0, bool bool_0, double double_4)
	{
		DrawingScene scene = stair2DDrawingResult_0.Scene;
		double num = 0.74 * double_4;
		double num2 = 4.6 * num;
		double num3 = ((!bool_0) ? double_2 : double_0);
		double num4 = ((!bool_0) ? double_3 : double_1);
		double x = ((!bool_0) ? double_0 : (double_0 + num2));
		double x2 = (bool_0 ? double_2 : (double_2 - num2));
		scene.Lines.Add(new SceneLine
		{
			X1 = x,
			Y1 = double_1,
			X2 = x2,
			Y2 = double_3,
			Layer = "HT_grid",
			fswsmQdDQEI = "CENTER",
			Symbol = true
		});
		scene.Circles.Add(new SceneCircle
		{
			CX = num3,
			CY = num4,
			R = num2,
			Layer = "HT_grid",
			Symbol = true,
			DcPsm7lB4LY = true
		});
		scene.Texts.Add(new SceneText
		{
			X = num3,
			Y = num4,
			Text = string_0,
			Height = 2.6 * double_4 * 0.95,
			Layer = "HT_Name",
			Align = "CENTER",
			IbssmKhcXGS = true
		});
		stair2DDrawingResult_0.CadBlocks.Add(new CadBlockInsertData
		{
			BlockName = "HT_block_GRID1",
			X = num3,
			Y = num4,
			Scale = num,
			Layer = "HT_grid",
			Attributes = new Dictionary<string, string>(StringComparer.Ordinal) { ["GRID"] = string_0 }
		});
	}

	private static void pYAcKmaioh6(DrawingScene drawingScene_0, StairRebarScheduleRow stairRebarScheduleRow_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, bool bool_0)
	{
		//IL_0c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_1506: Unknown result type (might be due to invalid IL or missing references)
		//IL_1525: Unknown result type (might be due to invalid IL or missing references)
		//IL_1544: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_130d: Unknown result type (might be due to invalid IL or missing references)
		//IL_132c: Unknown result type (might be due to invalid IL or missing references)
		//IL_134c: Unknown result type (might be due to invalid IL or missing references)
		//IL_136b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_126f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Unknown result type (might be due to invalid IL or missing references)
		double num = double_0 + 195.0 * double_4;
		double num2 = double_1 - 195.0 * double_4;
		double num3 = Math.Max(60.0 * double_4, num2 - num);
		int num4 = ((stairRebarScheduleRow_0.SegmentLengthsMm.Count <= 0) ? stairRebarScheduleRow_0.LengthPerBarMm : stairRebarScheduleRow_0.SegmentLengthsMm[0]);
		int num5 = ((stairRebarScheduleRow_0.SegmentLengthsMm.Count > 1) ? stairRebarScheduleRow_0.SegmentLengthsMm[1] : 0);
		int num6 = ((stairRebarScheduleRow_0.SegmentLengthsMm.Count > 2) ? stairRebarScheduleRow_0.SegmentLengthsMm[2] : 0);
		int num7 = ((stairRebarScheduleRow_0.SegmentLengthsMm.Count > 3) ? stairRebarScheduleRow_0.SegmentLengthsMm[3] : 0);
		int angleDeg = stairRebarScheduleRow_0.AngleDeg;
		string zbHheXWhaql = stairRebarScheduleRow_0.ShapeBlockName ?? "HT_01";
		Action<List<Point>, bool> action = (List<Point> pts, bool closed) =>
		{
			drawingScene_0.Polys.Add(new ScenePolyline
			{
				gl8sm2foyLO = pts,
				kjdsmf7ri0R = closed,
				Layer = ((!(zbHheXWhaql == "HT_22")) ? "HT_thep chu" : "HT_thep dai"),
				Symbol = true,
				uVismWraRWF = bool_0
			});
		};
		Action<double, double, string, double> action2 = (double tx, double ty, string txt, double scaleH) =>
		{
			if (!string.IsNullOrWhiteSpace(txt) && !(txt == "0"))
			{
				drawingScene_0.Texts.Add(new SceneText
				{
					X = tx,
					Y = ty,
					Text = txt,
					Height = double_5 * scaleH,
					Layer = "HT_text",
					Align = "CENTER",
					IbssmKhcXGS = bool_0
				});
			}
		};
		if (!(zbHheXWhaql == "HT_04"))
		{
			if (zbHheXWhaql == "HT_05")
			{
				action(new List<Point>
				{
					new Point(num, double_3 + 50.0 * double_4),
					new Point(num, double_3),
					new Point(num2, double_3),
					new Point(num2, double_3 - 50.0 * double_4)
				}, arg2: false);
				action2(0.5 * (num + num2), double_3 + 22.0 * double_4, num5.ToString(CultureInfo.InvariantCulture), 0.92);
				action2(num - 52.0 * double_4, double_3 + 26.0 * double_4, num4.ToString(CultureInfo.InvariantCulture), 0.86);
				action2(num2 + 52.0 * double_4, double_3 - 26.0 * double_4, num6.ToString(CultureInfo.InvariantCulture), 0.86);
			}
			else if (!(zbHheXWhaql == "HT_02"))
			{
				if (!(zbHheXWhaql == "HT_03"))
				{
					if (!(zbHheXWhaql == "HT_06") && !(zbHheXWhaql == "HT_07"))
					{
						if (zbHheXWhaql == "HT_09")
						{
							double num8 = num + 0.34 * num3;
							double num9 = num + 0.66 * num3;
							action(new List<Point>
							{
								new Point(num, double_3 + 34.0 * double_4),
								new Point(num8, double_3 + 34.0 * double_4),
								new Point(num9, double_3 - 36.0 * double_4),
								new Point(num2, double_3 - 36.0 * double_4)
							}, arg2: false);
							action2(0.5 * (num + num8), double_3 + 12.0 * double_4, num4.ToString(CultureInfo.InvariantCulture), 0.88);
							action2(0.5 * (num8 + num9) + 24.0 * double_4, double_3 + 12.0 * double_4, num5.ToString(CultureInfo.InvariantCulture), 0.9);
							action2(0.5 * (num9 + num2), double_3 - 12.0 * double_4, num6.ToString(CultureInfo.InvariantCulture), 0.88);
							if (angleDeg > 0)
							{
								action2(num8 + 34.0 * double_4, double_3 + 36.0 * double_4, $"{angleDeg}°", 0.78);
							}
						}
						else if (!(zbHheXWhaql == "HT_10") && !(zbHheXWhaql == "HT_11") && !(zbHheXWhaql == "HT_12"))
						{
							if (!(zbHheXWhaql == "HT_22"))
							{
								if (!string.Equals(zbHheXWhaql, "HT_KXD", StringComparison.OrdinalIgnoreCase) || stairRebarScheduleRow_0.PreviewPoints == null || stairRebarScheduleRow_0.PreviewPoints.Count < 2)
								{
									drawingScene_0.Lines.Add(new SceneLine
									{
										X1 = num,
										Y1 = double_3 - 14.0 * double_4,
										X2 = num2,
										Y2 = double_3 - 14.0 * double_4,
										Layer = "HT_thep chu",
										Symbol = true,
										PLesm6YV1ye = bool_0
									});
									action2(0.5 * (num + num2), double_3 + 18.0 * double_4, num4.ToString(CultureInfo.InvariantCulture), 0.95);
									return;
								}
								List<StairPlanPoint> list = StairRebarLayoutBuilder.F5hca9RdJqJ(stairRebarScheduleRow_0.PreviewPoints);
								if (list.Count < 2)
								{
									list = stairRebarScheduleRow_0.PreviewPoints.ToList();
								}
								double num10 = 100.0;
								for (int num11 = 0; num11 + 1 < list.Count; num11++)
								{
									double num12 = list[num11 + 1].X - list[num11].X;
									double num13 = list[num11 + 1].Y - list[num11].Y;
									double num14 = Math.Sqrt(num12 * num12 + num13 * num13);
									if (!(num14 <= num10))
									{
										num10 = num14;
									}
								}
								List<Point> list2 = new List<Point>
								{
									new Point(0.0, 0.0)
								};
								for (int num15 = 0; num15 + 1 < list.Count; num15++)
								{
									double num16 = list[num15 + 1].X - list[num15].X;
									double num17 = list[num15 + 1].Y - list[num15].Y;
									double num18 = Math.Sqrt(num16 * num16 + num17 * num17);
									Point item = list2[list2.Count - 1];
									if (num18 >= 5.0)
									{
										double value = num17 / num18;
										double val = Math.Sqrt(Math.Max(0.05, num18 / num10));
										double num20;
										double num21;
										if (Math.Abs(value) <= 0.85)
										{
											if (Math.Abs(value) > 0.18)
											{
												double num19 = Math.Max(0.46, Math.Min(0.88, val));
												num20 = ((!(num16 < 0.0)) ? 1.0 : (-1.0)) * num19;
												num21 = ((num17 < 0.0) ? (-1.0) : 1.0) * 0.62;
											}
											else
											{
												double num22 = Math.Max(0.34, Math.Min(0.75, val));
												num20 = ((!(num16 < 0.0)) ? 1.0 : (-1.0)) * num22;
												num21 = 0.0;
											}
										}
										else
										{
											num20 = 0.0;
											num21 = ((!(num17 < 0.0)) ? 1.0 : (-1.0)) * 0.4;
										}
										list2.Add(new Point(item.X + num20, item.Y + num21));
									}
									else
									{
										list2.Add(item);
									}
								}
								double num23 = list2.Min((Point p) => p.X);
								double num24 = list2.Max((Point p) => p.X);
								double num25 = list2.Min((Point p) => p.Y);
								double num26 = list2.Max((Point p) => p.Y);
								double num27 = Math.Max(0.1, num24 - num23);
								double num28 = Math.Max(0.1, num26 - num25);
								double T27heWIAAn5 = (num3 - 44.0 * double_4) / num27;
								double EoBhe5ZrIhl = 72.0 * double_4 / num28;
								double opaheShttkA = 0.5 * (num23 + num24);
								double AJuhe8jF1A9 = 0.5 * (num25 + num26);
								double N6DheyLTjGf = 0.5 * (num + num2);
								List<Point> list3 = ((IEnumerable<Point>)list2).Select((Func<Point, Point>)((Point p) =>
								{
									//IL_003d: Unknown result type (might be due to invalid IL or missing references)
									return new Point(N6DheyLTjGf + (p.X - opaheShttkA) * T27heWIAAn5, double_3 + (p.Y - AJuhe8jF1A9) * EoBhe5ZrIhl);
								})).ToList();
								action(list3, arg2: false);
								int num29 = 0;
								for (int num30 = 0; num30 + 1 < list.Count; num30++)
								{
									StairPlanPoint stairPlanPoint = list[num30];
									StairPlanPoint stairPlanPoint2 = list[num30 + 1];
									double num31 = stairPlanPoint2.X - stairPlanPoint.X;
									double num32 = stairPlanPoint2.Y - stairPlanPoint.Y;
									double num33 = Math.Sqrt(num31 * num31 + num32 * num32);
									if (num33 < 5.0)
									{
										continue;
									}
									int num34 = ((stairRebarScheduleRow_0.SegmentLengthsMm != null && num29 < stairRebarScheduleRow_0.SegmentLengthsMm.Count && stairRebarScheduleRow_0.SegmentLengthsMm[num29] > 0) ? stairRebarScheduleRow_0.SegmentLengthsMm[num29] : ((int)(Math.Round(num33 / 5.0) * 5.0)));
									num29++;
									if (num34 <= 0)
									{
										continue;
									}
									Point val2 = list3[num30];
									Point val3 = list3[num30 + 1];
									double num35 = val3.X - val2.X;
									double num36 = val3.Y - val2.Y;
									double num37 = Math.Sqrt(num35 * num35 + num36 * num36);
									if (num37 < 0.001)
									{
										continue;
									}
									double num38 = 0.5 * (val2.X + val3.X);
									double num39 = 0.5 * (val2.Y + val3.Y);
									string text = num34.ToString(CultureInfo.InvariantCulture);
									if (Math.Abs(num36) <= Math.Abs(num35) * 1.55)
									{
										if (Math.Abs(num36) > Math.Abs(num35) * 0.2)
										{
											double num40 = num35 / num37;
											double num41 = num36 / num37;
											if (!(num40 >= 0.0))
											{
												num40 = 0.0 - num40;
												num41 = 0.0 - num41;
											}
											double num42 = 0.0 - num41;
											double num43 = num40;
											double num44 = 16.5 * double_4;
											double x = num38 + num42 * num44;
											double y = num39 + num43 * num44;
											double num45 = Math.Atan2(num41, num40) * 180.0 / Math.PI;
											drawingScene_0.Texts.Add(new SceneText
											{
												X = x,
												Y = y,
												Text = text,
												Height = double_5 * 0.82,
												Layer = "HT_text",
												Align = "CENTER",
												omusmaMeFcL = ((Math.Abs(num45) < 3.0) ? 0.0 : num45),
												IbssmKhcXGS = bool_0
											});
										}
										else
										{
											double num46 = ((num39 <= double_3 + 4.0 * double_4) ? (16.5 * double_4) : (-17.5 * double_4));
											action2(num38, num39 + num46, text, 0.82);
										}
										continue;
									}
									double arg;
									double arg2;
									if (num30 != 0)
									{
										if (num30 != list.Count - 2)
										{
											arg = num38 + 36.0 * double_4;
											arg2 = num39 - 4.0 * double_4;
										}
										else
										{
											arg = num38 + 36.0 * double_4;
											arg2 = num39;
										}
									}
									else
									{
										arg = num38 - 38.0 * double_4;
										arg2 = num39;
									}
									action2(arg, arg2, text, 0.8);
								}
							}
							else
							{
								action(new List<Point>
								{
									new Point(num, double_3 - 46.0 * double_4),
									new Point(num2, double_3 - 46.0 * double_4),
									new Point(num2, double_3 + 46.0 * double_4),
									new Point(num, double_3 + 46.0 * double_4)
								}, arg2: true);
								drawingScene_0.Lines.Add(new SceneLine
								{
									X1 = num2,
									Y1 = double_3 + 46.0 * double_4,
									X2 = num2 - 34.0 * double_4,
									Y2 = double_3 + 16.0 * double_4,
									Layer = "HT_thep dai",
									Symbol = true,
									PLesm6YV1ye = bool_0
								});
								drawingScene_0.Lines.Add(new SceneLine
								{
									X1 = num2 - 12.0 * double_4,
									Y1 = double_3 + 46.0 * double_4,
									X2 = num2 - 44.0 * double_4,
									Y2 = double_3 + 16.0 * double_4,
									Layer = "HT_thep dai",
									Symbol = true,
									PLesm6YV1ye = bool_0
								});
								action2(0.5 * (num + num2), double_3 - 18.0 * double_4, num4.ToString(CultureInfo.InvariantCulture), 0.92);
								action2(num - 52.0 * double_4, double_3, num5.ToString(CultureInfo.InvariantCulture), 0.88);
								action2(num2 + 46.0 * double_4, double_3 + 34.0 * double_4, num6.ToString(CultureInfo.InvariantCulture), 0.8);
							}
						}
						else
						{
							double num47 = num + 0.34 * num3;
							double num48 = num + 0.72 * num3;
							action(new List<Point>
							{
								new Point(num, double_3 - 18.0 * double_4),
								new Point(num, double_3 + 40.0 * double_4),
								new Point(num47, double_3 + 40.0 * double_4),
								new Point(num48, double_3 - 40.0 * double_4),
								new Point(num2, double_3 - 40.0 * double_4)
							}, arg2: false);
							action2(num - 48.0 * double_4, double_3 + 12.0 * double_4, num4.ToString(CultureInfo.InvariantCulture), 0.84);
							action2(0.5 * (num + num47), double_3 + 16.0 * double_4, num5.ToString(CultureInfo.InvariantCulture), 0.88);
							action2(0.5 * (num47 + num48) + 24.0 * double_4, double_3 + 8.0 * double_4, num6.ToString(CultureInfo.InvariantCulture), 0.88);
							action2(0.5 * (num48 + num2), double_3 - 16.0 * double_4, num7.ToString(CultureInfo.InvariantCulture), 0.86);
							if (angleDeg > 0)
							{
								action2(num47 + 38.0 * double_4, double_3 + 42.0 * double_4, $"{angleDeg}°", 0.76);
							}
						}
					}
					else
					{
						double num49 = num + 0.56 * num3;
						action(new List<Point>
						{
							new Point(num, double_3 - 40.0 * double_4),
							new Point(num, double_3 + 34.0 * double_4),
							new Point(num49, double_3 + 34.0 * double_4),
							new Point(num2, double_3 - 40.0 * double_4)
						}, arg2: false);
						action2(num - 52.0 * double_4, double_3 - 4.0 * double_4, num4.ToString(CultureInfo.InvariantCulture), 0.86);
						action2(0.5 * (num + num49), double_3 + 12.0 * double_4, num5.ToString(CultureInfo.InvariantCulture), 0.9);
						action2(0.5 * (num49 + num2) + 26.0 * double_4, double_3 + 10.0 * double_4, num6.ToString(CultureInfo.InvariantCulture), 0.88);
						if (angleDeg > 0)
						{
							action2(num49 + 46.0 * double_4, double_3 + 36.0 * double_4, $"{angleDeg}°", 0.78);
						}
					}
				}
				else
				{
					double num50 = num + 0.36 * num3;
					action(new List<Point>
					{
						new Point(num, double_3 + 46.0 * double_4),
						new Point(num50, double_3 - 36.0 * double_4),
						new Point(num2, double_3 - 36.0 * double_4)
					}, arg2: false);
					action2(0.5 * (num + num50) + 28.0 * double_4, double_3 + 18.0 * double_4, num4.ToString(CultureInfo.InvariantCulture), 0.88);
					action2(0.5 * (num50 + num2), double_3 - 12.0 * double_4, num5.ToString(CultureInfo.InvariantCulture), 0.92);
					if (angleDeg > 0)
					{
						action2(num50 - 40.0 * double_4, double_3 - 34.0 * double_4, $"{angleDeg}°", 0.8);
					}
				}
			}
			else
			{
				action(new List<Point>
				{
					new Point(num, double_3 + 46.0 * double_4),
					new Point(num, double_3 - 34.0 * double_4),
					new Point(num2, double_3 - 34.0 * double_4)
				}, arg2: false);
				action2(0.5 * (num + num2), double_3 - 10.0 * double_4, num5.ToString(CultureInfo.InvariantCulture), 0.95);
				action2(num - 52.0 * double_4, double_3 + 12.0 * double_4, num4.ToString(CultureInfo.InvariantCulture), 0.88);
			}
		}
		else
		{
			action(new List<Point>
			{
				new Point(num, double_3 + 46.0 * double_4),
				new Point(num, double_3 - 34.0 * double_4),
				new Point(num2, double_3 - 34.0 * double_4),
				new Point(num2, double_3 + 46.0 * double_4)
			}, arg2: false);
			action2(0.5 * (num + num2), double_3 - 10.0 * double_4, num5.ToString(CultureInfo.InvariantCulture), 0.95);
			action2(num - 52.0 * double_4, double_3 + 12.0 * double_4, num4.ToString(CultureInfo.InvariantCulture), 0.88);
			action2(num2 + 52.0 * double_4, double_3 + 12.0 * double_4, num6.ToString(CultureInfo.InvariantCulture), 0.88);
		}
	}

	private static void zaFcKjQiolD(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.5 * (double_1 + double_2);
		double num2 = 2.6 * double_3;
		double num3 = 2.0 * double_3;
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_0, double_1),
				new Point(double_0, num - num3),
				new Point(double_0 - num2, num - num3 * 0.35),
				new Point(double_0 + num2, num + num3 * 0.35),
				new Point(double_0, num + num3),
				new Point(double_0, double_2)
			},
			kjdsmf7ri0R = false,
			Layer = "HT_manh",
			Symbol = true
		});
	}

	private static void tu2cKNXQ7ci(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, string string_0)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = double_2,
			Y2 = double_3,
			Layer = string_0,
			Symbol = true
		});
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.001)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = 0.0 - num5;
			double num7 = num4;
			drawingScene_0.Polys.Add(new ScenePolyline
			{
				gl8sm2foyLO = new List<Point>
				{
					new Point(double_2, double_3),
					new Point(double_2 - num4 * double_4 + num6 * double_4 * 0.45, double_3 - num5 * double_4 + num7 * double_4 * 0.45),
					new Point(double_2 - num4 * double_4 - num6 * double_4 * 0.45, double_3 - num5 * double_4 - num7 * double_4 * 0.45)
				},
				kjdsmf7ri0R = true,
				Layer = string_0,
				Symbol = true
			});
		}
	}

	private static void lZ7cKcKsdRm(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, string string_0, bool bool_0, bool bool_1)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		drawingScene_0.Polys.Add(new ScenePolyline
		{
			gl8sm2foyLO = new List<Point>
			{
				new Point(double_0, double_1),
				new Point(double_0 + double_2, double_1),
				new Point(double_0 + double_2, double_1 + double_3),
				new Point(double_0, double_1 + double_3)
			},
			kjdsmf7ri0R = true,
			Layer = string_0,
			Symbol = bool_0,
			uVismWraRWF = bool_1
		});
	}

	private static Point ElbcKTAMgOp(IReadOnlyList<Point> ireadOnlyList_0)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		Point result;
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			result = default;
			return result;
		}
		if (ireadOnlyList_0.Count != 1)
		{
			int num = ireadOnlyList_0.Count / 2;
			result = ireadOnlyList_0[num - 1];
			double x = result.X;
			result = ireadOnlyList_0[num];
			double num2 = 0.5 * (x + result.X);
			result = ireadOnlyList_0[num - 1];
			double y = result.Y;
			result = ireadOnlyList_0[num];
			return new Point(num2, 0.5 * (y + result.Y));
		}
		return ireadOnlyList_0[0];
	}

	private static List<Point> zMscK3bpQOt(double double_0, double double_1, double double_2, int int_0)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		int num = Math.Max(2, int_0);
		for (int i = 0; i < num; i++)
		{
			double num2 = ((num != 1) ? ((double)i / (double)(num - 1)) : 0.5);
			list.Add(new Point(double_0 + num2 * (double_1 - double_0), double_2));
		}
		return list;
	}

	internal static bool koFbJirHAIpqu9D2YDpf()
	{
		return xdjvtKrHkCMKLmqCFlGJ == null;
	}
}

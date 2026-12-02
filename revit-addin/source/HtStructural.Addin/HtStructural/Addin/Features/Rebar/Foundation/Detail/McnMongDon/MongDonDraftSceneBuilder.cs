using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

public static class MongDonDraftSceneBuilder
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public double W;

		public bool kBXR6hEUX7x;

		public double eFKR6wL0p0M;

		public double SQQR6Q8euSj;

		public double pUoR66tSWKE;

		public double icfR6rtZWVk;

		public double uuWR6XKWw34;

		public McnMongDonSettings s;

		public double AlPR609m84i;

		public double piwR62oKeb1;

		public double mppR6fUt3uv;

		public double JIDR6IWJi8M;

		public double uUCR6ypB1Ir;

		public double qycR6Sd1TsF;

		internal static _003C_003Ec__DisplayClass14_0 e3lKB92jpvjIQdtYqn9D;

		internal dynamic IVfR6RGYv02(MongDonColumnInfo col)
		{
			double num = Math.Min(W - 80.0, Math.Max(100.0, (!kBXR6hEUX7x) ? col.LengthHc : col.WidthBc));
			double num2 = ((!kBXR6hEUX7x) ? col.OffsetYMm : col.OffsetXMm);
			double num3 = ((!kBXR6hEUX7x) ? col.OffsetXMm : col.OffsetYMm);
			double num4 = Math.Max(eFKR6wL0p0M + num * 0.5, Math.Min(SQQR6Q8euSj - num * 0.5, pUoR66tSWKE + icfR6rtZWVk * num2));
			return new
			{
				Col = col,
				Bc = num,
				RawOff = num2,
				PerpDist = Math.Abs(num3 - uuWR6XKWw34),
				cCx = num4,
				cMin = num4 - num * 0.5,
				cMax = num4 + num * 0.5
			};
		}

		internal bool rI3R6JZNLik(double sy, double ky)
		{
			if (!s.ShowSectionAA)
			{
				return true;
			}
			if (!(ky > AlPR609m84i - 45.0))
			{
				return true;
			}
			return sy >= piwR62oKeb1 + 25.0;
		}

		internal bool nWLR6D5ivYO(double sy)
		{
			if (sy + mppR6fUt3uv > JIDR6IWJi8M)
			{
				return false;
			}
			return rI3R6JZNLik(sy, sy + mppR6fUt3uv);
		}

		internal bool vPUR6bL6cfQ(double sy)
		{
			if (sy + mppR6fUt3uv > uUCR6ypB1Ir - 85.0)
			{
				return false;
			}
			return rI3R6JZNLik(sy, sy + mppR6fUt3uv);
		}

		internal bool S7tR6vSPirU(double sy)
		{
			if (sy + mppR6fUt3uv > uUCR6ypB1Ir - 85.0)
			{
				return false;
			}
			return rI3R6JZNLik(sy, sy + mppR6fUt3uv);
		}

		internal bool DXTR6B7fkXV(double sy)
		{
			return sy + mppR6fUt3uv <= uUCR6ypB1Ir - 75.0;
		}

		internal double s38R6G1puvt(double sy)
		{
			return Math.Abs(sy - (qycR6Sd1TsF + 100.0));
		}

		internal static bool f2kOnn2jtY7ZujW59OGr()
		{
			return e3lKB92jpvjIQdtYqn9D == null;
		}
	}

	internal static object b0iJchQn3OTGxfmscysy;

	public static MongDonShopScene EELivTtCkqK(MongDonFootingItem mongDonFootingItem_0, McnMongDonSettings mcnMongDonSettings_0, MongDonPreviewMode mongDonPreviewMode_0 = MongDonPreviewMode.All)
	{
		MongDonShopScene mongDonShopScene = new MongDonShopScene();
		if (mongDonFootingItem_0 == null)
		{
			mongDonFootingItem_0 = new MongDonFootingItem();
		}
		if (mcnMongDonSettings_0 == null)
		{
			mcnMongDonSettings_0 = new McnMongDonSettings();
		}
		int num = Math.Max(10, (mcnMongDonSettings_0.DrawingScale <= 0) ? 25 : mcnMongDonSettings_0.DrawingScale);
		double double_ = 2.2 * (double)num;
		double double_2 = 3.6 * (double)num;
		double double_3 = 0.8800000000000001 * (double)num;
		double double_4 = 0.44000000000000006 * (double)num;
		string string_ = $"HT_dim_{num}";
		double num2 = Math.Max(400.0, mongDonFootingItem_0.WidthB);
		double num3 = Math.Max(400.0, mongDonFootingItem_0.LengthL);
		double num4 = Math.Max(0.0, mongDonFootingItem_0.LeanConcreteOffsetMm);
		mongDonShopScene.PlanCenterX = 0.0;
		mongDonShopScene.PlanCenterY = 0.0;
		mongDonShopScene.PlanWidthB = num2;
		mongDonShopScene.PlanLengthL = num3;
		MongDonShopScene mongDonShopScene2 = mongDonShopScene;
		double section11FarClipMm;
		if (mongDonFootingItem_0.Section11FarClipMm <= 10.0)
		{
			section11FarClipMm = ((mcnMongDonSettings_0.Section11FarClipMm <= 10.0) ? 1500.0 : mcnMongDonSettings_0.Section11FarClipMm);
		}
		else
		{
			section11FarClipMm = mongDonFootingItem_0.Section11FarClipMm;
		}
		mongDonShopScene2.Section11FarClipMm = section11FarClipMm;
		MongDonShopScene mongDonShopScene3 = mongDonShopScene;
		double section22FarClipMm;
		if (mongDonFootingItem_0.Section22FarClipMm <= 10.0)
		{
			section22FarClipMm = ((mcnMongDonSettings_0.Section22FarClipMm <= 10.0) ? 1500.0 : mcnMongDonSettings_0.Section22FarClipMm);
		}
		else
		{
			section22FarClipMm = mongDonFootingItem_0.Section22FarClipMm;
		}
		mongDonShopScene3.Section22FarClipMm = section22FarClipMm;
		mongDonShopScene.Section11LookUp = !mcnMongDonSettings_0.FlipSectionDirection;
		mongDonShopScene.Section22LookLeft = !mcnMongDonSettings_0.FlipSection22Direction;
		mongDonShopScene.HasSectionAAOn11 = false;
		mongDonShopScene.HasSectionAAOn22 = false;
		if (mongDonPreviewMode_0 != MongDonPreviewMode.ScheduleOnly)
		{
			if (mongDonPreviewMode_0 == MongDonPreviewMode.All || mongDonPreviewMode_0 == MongDonPreviewMode.PlanOnly)
			{
				h6tiv3xFsXg(mongDonShopScene, mongDonFootingItem_0, mcnMongDonSettings_0, 0.0, 0.0, num, double_, double_2, double_3, double_4, string_);
			}
			if (mongDonPreviewMode_0 == MongDonPreviewMode.All || mongDonPreviewMode_0 == MongDonPreviewMode.SectionOnly)
			{
				bool flag = mcnMongDonSettings_0.ShowSection11;
				bool showSection = mcnMongDonSettings_0.ShowSection22;
				if (!flag && !showSection)
				{
					flag = true;
				}
				double num5 = (flag ? num2 : num3);
				double num6 = ((mongDonPreviewMode_0 != MongDonPreviewMode.SectionOnly) ? (num2 * 0.5 + num4 + mcnMongDonSettings_0.PlanDimOffsetMm + 3.0 * mcnMongDonSettings_0.PlanDimRowStepMm + 950.0 + num5 * 0.5 + num4) : 0.0);
				double num7 = (0.0 - num3) * 0.5;
				double double_5 = num6;
				if (flag)
				{
					XpsivZENXYA(mongDonShopScene, mongDonFootingItem_0, mcnMongDonSettings_0, num6, num7, num, double_, double_2, double_3, double_4, string_, bool_0: true, "1", out double_5);
					num6 = double_5 + 950.0 + num3 * 0.5 + num4;
				}
				if (showSection)
				{
					XpsivZENXYA(mongDonShopScene, mongDonFootingItem_0, mcnMongDonSettings_0, num6, num7, num, double_, double_2, double_3, double_4, string_, bool_0: false, "2", out double_5);
				}
				if (mcnMongDonSettings_0.ShowSectionAA)
				{
					double double_6 = double_5 + 550.0;
					double double_7 = num7 + mongDonFootingItem_0.BaseRectH1 + mongDonFootingItem_0.ChamferH2 + mongDonFootingItem_0.NeckHeightMm * 0.5;
					bJrivPl6fT7(mongDonShopScene, mongDonFootingItem_0, mcnMongDonSettings_0, double_6, double_7, num, double_, double_2, double_3, double_4, string_);
				}
			}
			if (mongDonPreviewMode_0 != MongDonPreviewMode.ScheduleOnly && mongDonShopScene.Primitives.Count > 0)
			{
				mongDonShopScene.FRhiJpx5cMH();
				double num8 = mongDonShopScene.MinX + 180.0;
				double num9 = mongDonShopScene.MinY + 180.0;
				double num10 = mongDonShopScene.MaxX - 180.0;
				double num11 = mongDonShopScene.MaxY - 180.0;
				if (num10 > num8 && num11 > num9)
				{
					double num12 = Math.Max(22.0, 2.2 * Math.Max(10.0, num));
					double item = num8 - num12;
					double item2 = num9 - num12;
					double item3 = num10 + num12;
					double item4 = num11 + num12;
					mongDonShopScene.Primitives.Add(new MongDonShopPrimitive
					{
						Kind = MongDonShopPrimKind.Polyline,
						Layer = "HT_net manh",
						Closed = true,
						IsDashed = true,
						IsSymbol = true,
						StrokeThickness = 0.85,
						Points = new List<(double, double)>
						{
							(item, item2),
							(item3, item2),
							(item3, item4),
							(item, item4)
						}
					});
				}
			}
			if (mongDonPreviewMode_0 == MongDonPreviewMode.All && mcnMongDonSettings_0.IncludeRebarSchedule)
			{
				mongDonShopScene.FRhiJpx5cMH();
				double double_8 = mongDonShopScene.MaxX - 180.0 + 500.0;
				double double_9 = mongDonShopScene.MaxY - 180.0 - 5.5 * (double)num;
				MongDonRebarScheduleBuilder.umiiB9V63kP(mongDonShopScene, mongDonFootingItem_0, double_8, double_9, num);
			}
			mongDonShopScene.FRhiJpx5cMH();
			return mongDonShopScene;
		}
		MongDonRebarScheduleBuilder.umiiB9V63kP(mongDonShopScene, mongDonFootingItem_0, 0.0, 0.0, num);
		mongDonShopScene.FRhiJpx5cMH();
		return mongDonShopScene;
	}

	private static void h6tiv3xFsXg(MongDonShopScene mongDonShopScene_0, MongDonFootingItem mongDonFootingItem_0, McnMongDonSettings mcnMongDonSettings_0, double double_0, double double_1, int int_0, double double_2, double double_3, double double_4, double double_5, string string_0)
	{
		double num = Math.Max(400.0, mongDonFootingItem_0.WidthB);
		double num2 = Math.Max(400.0, mongDonFootingItem_0.LengthL);
		Math.Min(num - 100.0, Math.Max(100.0, mongDonFootingItem_0.ColumnWidthBc));
		Math.Min(num2 - 100.0, Math.Max(100.0, mongDonFootingItem_0.ColumnLengthHc));
		double num3 = Math.Max(0.0, mongDonFootingItem_0.NeckStepOffsetMm);
		double num4 = Math.Max(0.0, mongDonFootingItem_0.LeanConcreteOffsetMm);
		double num5 = Math.Max(25.0, mongDonFootingItem_0.CoverMm);
		double num6 = double_0 - num * 0.5;
		double num7 = double_0 + num * 0.5;
		double num8 = double_1 - num2 * 0.5;
		double num9 = double_1 + num2 * 0.5;
		double num10 = num6 - num4;
		double num11 = num7 + num4;
		double num12 = num8 - num4;
		double num13 = num9 + num4;
		List<MongDonColumnInfo> list = mongDonFootingItem_0.QamiD1imN7e();
		List<(double, double, double, double, double, double, MongDonColumnInfo)> list2 = new List<(double, double, double, double, double, double, MongDonColumnInfo)>();
		foreach (MongDonColumnInfo item3 in list)
		{
			double num14 = Math.Min(num - 80.0, Math.Max(100.0, item3.WidthBc));
			double num15 = Math.Min(num2 - 80.0, Math.Max(100.0, item3.LengthHc));
			double num16 = Math.Max(num6 + num14 * 0.5, Math.Min(num7 - num14 * 0.5, double_0 + item3.OffsetXMm));
			double num17 = Math.Max(num8 + num15 * 0.5, Math.Min(num9 - num15 * 0.5, double_1 + item3.OffsetYMm));
			list2.Add((num16 - num14 * 0.5, num16 + num14 * 0.5, num17 - num15 * 0.5, num17 + num15 * 0.5, num16, num17, item3));
		}
		double item = list2[0].Item5;
		double item2 = list2[0].Item6;
		double num18 = list2.Min(((double cMinX, double cMaxX, double cMinY, double cMaxY, double cCx, double cCy, MongDonColumnInfo col) r) => r.cMinX);
		double num19 = list2.Max(((double cMinX, double cMaxX, double cMinY, double cMaxY, double cCx, double cCy, MongDonColumnInfo col) r) => r.cMaxX);
		double num20 = list2.Min(((double cMinX, double cMaxX, double cMinY, double cMaxY, double cCx, double cCy, MongDonColumnInfo col) r) => r.cMinY);
		double num21 = list2.Max(((double cMinX, double cMaxX, double cMinY, double cMaxY, double cCx, double cCy, MongDonColumnInfo col) r) => r.cMaxY);
		mongDonShopScene_0.PlanColCenterX = item;
		mongDonShopScene_0.PlanColCenterY = item2;
		double num22 = ((!mongDonFootingItem_0.HasRealGridOffsets) ? item : Math.Max(num6, Math.Min(num7, double_0 + mongDonFootingItem_0.GridOffsetXMm)));
		double num23 = (mongDonFootingItem_0.HasRealGridOffsets ? Math.Max(num8, Math.Min(num9, double_1 + mongDonFootingItem_0.GridOffsetYMm)) : item2);
		double num24;
		double num25;
		double num26;
		double num27;
		if (mongDonFootingItem_0.HasRealTopNeckBounds)
		{
			num24 = Math.Max(num6, Math.Min(num18, double_0 + mongDonFootingItem_0.TopNeckMinXMm));
			num25 = Math.Min(num7, Math.Max(num19, double_0 + mongDonFootingItem_0.TopNeckMaxXMm));
			num26 = Math.Max(num8, Math.Min(num20, double_1 + mongDonFootingItem_0.TopNeckMinYMm));
			num27 = Math.Min(num9, Math.Max(num21, double_1 + mongDonFootingItem_0.TopNeckMaxYMm));
		}
		else
		{
			num24 = Math.Max(num6, num18 - num3);
			num25 = Math.Min(num7, num19 + num3);
			num26 = Math.Max(num8, num20 - num3);
			num27 = Math.Min(num9, num21 + num3);
		}
		if (!(num18 - num6 > num3 + 15.0) || num24 - num6 <= 15.0)
		{
			num24 = num6;
		}
		if (!(num7 - num19 > num3 + 15.0) || num7 - num25 <= 15.0)
		{
			num25 = num7;
		}
		if (!(num20 - num8 > num3 + 15.0) || num26 - num8 <= 15.0)
		{
			num26 = num8;
		}
		if (!(num9 - num21 > num3 + 15.0) || num9 - num27 <= 15.0)
		{
			num27 = num9;
		}
		if (!(num4 <= 1.0))
		{
			gliivJ0E4Ol(mongDonShopScene_0, num10, num12, num11, num13, "HT_manh", 1.0);
			if (mcnMongDonSettings_0.ShowPlanLeanConcreteHatch)
			{
				fr7ivr0FQBp(mongDonShopScene_0, num10, num9, num11, num13, int_0);
				fr7ivr0FQBp(mongDonShopScene_0, num10, num12, num11, num8, int_0);
				fr7ivr0FQBp(mongDonShopScene_0, num10, num8, num6, num9, int_0);
				fr7ivr0FQBp(mongDonShopScene_0, num7, num8, num11, num9, int_0);
			}
		}
		gliivJ0E4Ol(mongDonShopScene_0, num6, num8, num7, num9, "HT_net thay", 1.8);
		if (!(num3 <= 1.0) || mongDonFootingItem_0.HasRealTopNeckBounds)
		{
			if (!(num26 - num8 <= 5.0))
			{
				AddLine(mongDonShopScene_0, num24, num26, num25, num26, "HT_manh", 1.0);
			}
			if (!(num9 - num27 <= 5.0))
			{
				AddLine(mongDonShopScene_0, num24, num27, num25, num27, "HT_manh", 1.0);
			}
			if (!(num24 - num6 <= 5.0))
			{
				AddLine(mongDonShopScene_0, num24, num26, num24, num27, "HT_manh", 1.0);
			}
			if (!(num7 - num25 <= 5.0))
			{
				AddLine(mongDonShopScene_0, num25, num26, num25, num27, "HT_manh", 1.0);
			}
		}
		if (mcnMongDonSettings_0.ShowPlanChamferLines)
		{
			if (Math.Abs(num24 - num6) > 5.0 || !(Math.Abs(num26 - num8) <= 5.0))
			{
				AddLine(mongDonShopScene_0, num6, num8, num24, num26, "HT_manh", 1.0);
			}
			if (!(Math.Abs(num7 - num25) <= 5.0) || Math.Abs(num26 - num8) > 5.0)
			{
				AddLine(mongDonShopScene_0, num7, num8, num25, num26, "HT_manh", 1.0);
			}
			if (!(Math.Abs(num7 - num25) <= 5.0) || Math.Abs(num9 - num27) > 5.0)
			{
				AddLine(mongDonShopScene_0, num7, num9, num25, num27, "HT_manh", 1.0);
			}
			if (!(Math.Abs(num24 - num6) <= 5.0) || Math.Abs(num9 - num27) > 5.0)
			{
				AddLine(mongDonShopScene_0, num6, num9, num24, num27, "HT_manh", 1.0);
			}
		}
		double num28 = 25.0;
		foreach (var item4 in list2)
		{
			gliivJ0E4Ol(mongDonShopScene_0, item4.Item1, item4.Item3, item4.Item2, item4.Item4, "HT_net thay", 1.6);
			if (mcnMongDonSettings_0.ShowPlanColumnHatch)
			{
				uXeiv6XiWeA(mongDonShopScene_0, item4.Item1, item4.Item3, item4.Item2, item4.Item4, 32.0, int_0);
			}
			v1iivvSxZbb(mongDonShopScene_0, item4.Item1 + num28, item4.Item3 + num28, item4.Item2 - num28, item4.Item4 - num28, int_0, bool_0: false);
			jLDivQCM7i8(mongDonShopScene_0, item4.Item1 + num28 + 10.0, item4.Item3 + num28 + 10.0, item4.Item2 - num28 - 10.0, item4.Item4 - num28 - 10.0, Math.Max(2, item4.Item7.BarsCountB), Math.Max(2, item4.Item7.BarsCountH), int_0);
		}
		double val;
		int num38;
		double num39;
		if (mcnMongDonSettings_0.ShowPlanRebarCallouts)
		{
			double num29 = num9 - num27;
			double num30 = num26 - num8;
			bool flag = num29 >= num30;
			val = (flag ? Math.Max(num27 + 55.0, num9 - num5 - Math.Min(110.0, Math.Max(55.0, num29 * 0.28))) : Math.Min(num26 - 55.0, num8 + num5 + Math.Min(110.0, Math.Max(55.0, num30 * 0.28))));
			val = Math.Max(num8 + num5 + 35.0, Math.Min(num9 - num5 - 35.0, val));
			double num31 = num6 + num5;
			double num32 = num7 - num5;
			double num33 = ((mongDonFootingItem_0.BottomXHookMm <= 1.0) ? 0.0 : Math.Min(mongDonFootingItem_0.BottomXHookMm, Math.Max(55.0, num2 * 0.11)));
			double num34 = (flag ? (-1.0) : 1.0);
			if (num33 <= 1.0)
			{
				AddLine(mongDonShopScene_0, num31, val, num32, val, "HT_thep chu", 1.8);
			}
			else
			{
				aF6ivDqGNEU(mongDonShopScene_0, new List<(double, double)>
				{
					(num31, val + num34 * num33),
					(num31, val),
					(num32, val),
					(num32, val + num34 * num33)
				}, bool_0: false, "HT_thep chu", 1.8);
			}
			double num35 = num7 - Math.Max(150.0, num * 0.18);
			if (!(Math.Abs(num35 - num22) >= 110.0))
			{
				num35 = num6 + Math.Max(150.0, num * 0.18);
			}
			double double_6 = val;
			double double_7 = num13 + 105.0;
			thkivfWCRSr(mongDonShopScene_0, num35, double_6, num35, double_7, bool_0: true, "1", mongDonFootingItem_0.BottomXSpec, double_4, double_2);
			double num36 = num24 - num6;
			double num37 = num7 - num25;
			if (!(num36 < 110.0))
			{
				num38 = 1;
			}
			else
			{
				num38 = ((num36 >= num37) ? 1 : 0);
				if (num38 == 0)
				{
					num39 = Math.Max(num25 + 50.0, num7 - num5 - Math.Min(110.0, Math.Max(55.0, num37 * 0.28)));
					goto IL_07c5;
				}
			}
			num39 = Math.Min(num24 - 50.0, num6 + num5 + Math.Min(110.0, Math.Max(55.0, num36 * 0.28)));
			goto IL_07c5;
		}
		goto IL_08eb;
		IL_08eb:
		bool flag2 = mcnMongDonSettings_0.ShowSection11;
		bool showSection = mcnMongDonSettings_0.ShowSection22;
		if (!flag2 && !showSection)
		{
			flag2 = true;
		}
		double num40 = num2 * 0.45;
		double num41 = Math.Max(0.0 - num40, Math.Min(num40, mcnMongDonSettings_0.SectionCutOffsetMm));
		double double_8 = (mongDonShopScene_0.PlanSection11Y = Math.Max(num8 + 60.0, Math.Min(num9 - 60.0, item2 + num41)));
		double num43 = num * 0.45;
		double num44 = Math.Max(0.0 - num43, Math.Min(num43, mcnMongDonSettings_0.Section22CutOffsetMm));
		double double_9 = (mongDonShopScene_0.PlanSection22X = Math.Max(num6 + 60.0, Math.Min(num7 - 60.0, item + num44)));
		if (mcnMongDonSettings_0.ShowPlanSectionSymbol)
		{
			if (flag2)
			{
				uN7ivWD4ZlD(mongDonShopScene_0, num10 - 135.0, num11 + 135.0, double_8, !mcnMongDonSettings_0.FlipSectionDirection, "1", int_0, double_2);
			}
			if (showSection)
			{
				JL7iv8GKXNd(mongDonShopScene_0, double_9, num12 - 135.0, num13 + 135.0, !mcnMongDonSettings_0.FlipSection22Direction, "2", int_0, double_2);
			}
		}
		double num46 = Math.Max(140.0, mcnMongDonSettings_0.PlanDimOffsetMm);
		double num47 = Math.Max(100.0, mcnMongDonSettings_0.PlanDimRowStepMm);
		double num48 = num12 - num46;
		double num49 = num48 - num47;
		double num50 = num49 - num47;
		bool flag3 = !(Math.Abs(mongDonFootingItem_0.ColOffsetXMm) <= 15.0) || list2.Count > 1;
		bool flag4 = !(Math.Abs(mongDonFootingItem_0.ColOffsetYMm) <= 15.0) || list2.Count > 1;
		if (mcnMongDonSettings_0.ShowPlanDimLayer1)
		{
			List<double> list3 = new List<double>();
			if (!(num4 <= 1.0))
			{
				list3.Add(num10);
			}
			list3.Add(num6);
			foreach (var item5 in list2.OrderBy(((double cMinX, double cMaxX, double cMinY, double cMaxY, double cCx, double cCy, MongDonColumnInfo col) r) => r.cMinX))
			{
				list3.Add(item5.Item1);
				if (!flag3)
				{
					list3.Add(item5.Item5);
				}
				list3.Add(item5.Item2);
			}
			list3.Add(num7);
			if (!(num4 <= 1.0))
			{
				list3.Add(num11);
			}
			jqrivhhAcaX(mongDonShopScene_0, list3, num12, num48, string_0);
		}
		if (mcnMongDonSettings_0.ShowPlanDimLayer2)
		{
			List<double> list_ = ((!(num22 <= num6 + 15.0) && !(num22 >= num7 - 15.0)) ? new List<double> { num6, num22, num7 } : new List<double> { num6, item, num7 });
			jqrivhhAcaX(mongDonShopScene_0, list_, num8, num49, string_0);
		}
		if (mcnMongDonSettings_0.ShowPlanDimLayer3)
		{
			jqrivhhAcaX(mongDonShopScene_0, new List<double> { num6, num7 }, num8, num50, string_0);
		}
		double num51 = num11 + num46;
		double num52 = num51 + num47;
		double num53 = num52 + num47;
		if (mcnMongDonSettings_0.ShowPlanDimLayer1)
		{
			List<double> list4 = new List<double>();
			if (num4 > 1.0)
			{
				list4.Add(num12);
			}
			list4.Add(num8);
			foreach (var item6 in list2.OrderBy(((double cMinX, double cMaxX, double cMinY, double cMaxY, double cCx, double cCy, MongDonColumnInfo col) r) => r.cMinY))
			{
				list4.Add(item6.Item3);
				if (!flag4)
				{
					list4.Add(item6.Item6);
				}
				list4.Add(item6.Item4);
			}
			list4.Add(num9);
			if (!(num4 <= 1.0))
			{
				list4.Add(num13);
			}
			bckivwLkpye(mongDonShopScene_0, list4, num11, num51, string_0);
		}
		if (mcnMongDonSettings_0.ShowPlanDimLayer2)
		{
			List<double> list_2 = ((!(num23 <= num8 + 15.0) && !(num23 >= num9 - 15.0)) ? new List<double> { num8, num23, num9 } : new List<double> { num8, item2, num9 });
			bckivwLkpye(mongDonShopScene_0, list_2, num7, num52, string_0);
		}
		if (mcnMongDonSettings_0.ShowPlanDimLayer3)
		{
			bckivwLkpye(mongDonShopScene_0, new List<double> { num8, num9 }, num7, num53, string_0);
		}
		if (mcnMongDonSettings_0.ShowPlanGrids)
		{
			double num54 = num53 + 170.0;
			double num55 = num50 - 170.0;
			rQBivRfenKD(mongDonShopScene_0, num10 - 65.0, num23, num11 + 25.0, num23);
			rQBivRfenKD(mongDonShopScene_0, num53 + 25.0, num23, num54, num23);
			HiNivylamJm(mongDonShopScene_0, num54 + 5.0 * double_5, num23, mongDonFootingItem_0.GridYName, double_5, double_2);
			rQBivRfenKD(mongDonShopScene_0, num22, num13 + 65.0, num22, num12 - 25.0);
			rQBivRfenKD(mongDonShopScene_0, num22, num50 - 25.0, num22, num55);
			HiNivylamJm(mongDonShopScene_0, num22, num55 - 5.0 * double_5, mongDonFootingItem_0.GridXName, double_5, double_2);
		}
		double double_10 = num50 - (mcnMongDonSettings_0.ShowPlanGrids ? 360.0 : 210.0);
		SW9ivBHTPMg(mongDonShopScene_0, double_0, double_10, mongDonFootingItem_0.PlanTitleText, double_3, int_0, mongDonFootingItem_0.FootingSizeSubtitle);
		return;
		IL_07c5:
		double val2 = num39;
		val2 = Math.Max(num6 + num5 + 35.0, Math.Min(num7 - num5 - 35.0, val2));
		double num56 = num8 + num5;
		double num57 = num9 - num5;
		double num58 = ((mongDonFootingItem_0.BottomYHookMm <= 1.0) ? 0.0 : Math.Min(mongDonFootingItem_0.BottomYHookMm, Math.Max(55.0, num * 0.11)));
		double num59 = ((num38 == 0) ? (-1.0) : 1.0);
		if (num58 <= 1.0)
		{
			AddLine(mongDonShopScene_0, val2, num56, val2, num57, "HT_thep chu", 1.8);
		}
		else
		{
			aF6ivDqGNEU(mongDonShopScene_0, new List<(double, double)>
			{
				(val2 + num59 * num58, num56),
				(val2, num56),
				(val2, num57),
				(val2 + num59 * num58, num57)
			}, bool_0: false, "HT_thep chu", 1.8);
		}
		double double_11 = val2;
		double num60 = ((num23 > double_1) ? (num8 + Math.Max(160.0, num2 * 0.2)) : (num9 - Math.Max(160.0, num2 * 0.2)));
		if (!(Math.Abs(num60 - val) >= 85.0))
		{
			num60 = ((val < double_1) ? (num9 - Math.Max(160.0, num2 * 0.22)) : (num8 + Math.Max(160.0, num2 * 0.22)));
		}
		double double_12 = num10 - 85.0;
		thkivfWCRSr(mongDonShopScene_0, double_11, num60, double_12, num60, bool_0: false, "2", mongDonFootingItem_0.BottomYSpec, double_4, double_2);
		goto IL_08eb;
	}

	private static void XpsivZENXYA(MongDonShopScene mongDonShopScene_0, MongDonFootingItem mongDonFootingItem_0, McnMongDonSettings mcnMongDonSettings_0, double double_0, double double_1, int int_0, double double_2, double double_3, double double_4, double double_5, string string_0, bool bool_0, string string_1, out double double_6)
	{
		_003C_003Ec__DisplayClass14_0 CS_0024_003C_003E8__locals200 = new _003C_003Ec__DisplayClass14_0();
		CS_0024_003C_003E8__locals200.pUoR66tSWKE = double_0;
		CS_0024_003C_003E8__locals200.s = mcnMongDonSettings_0;
		CS_0024_003C_003E8__locals200.kBXR6hEUX7x = bool_0;
		CS_0024_003C_003E8__locals200.W = Math.Max(400.0, CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.WidthB : mongDonFootingItem_0.LengthL);
		Math.Min(CS_0024_003C_003E8__locals200.W - 100.0, Math.Max(100.0, (!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? mongDonFootingItem_0.ColumnLengthHc : mongDonFootingItem_0.ColumnWidthBc));
		double num = Math.Max(0.0, mongDonFootingItem_0.NeckStepOffsetMm);
		double num2 = Math.Max(0.0, mongDonFootingItem_0.LeanConcreteOffsetMm);
		double num3 = Math.Max(50.0, mongDonFootingItem_0.LeanConcreteThickMm);
		double num4 = Math.Max(100.0, mongDonFootingItem_0.BaseRectH1);
		double num5 = Math.Max(0.0, mongDonFootingItem_0.ChamferH2);
		double num6 = Math.Max(0.0, mongDonFootingItem_0.NeckHeightMm);
		double num7 = Math.Max(25.0, mongDonFootingItem_0.CoverMm);
		string text = ((!string.IsNullOrWhiteSpace(mongDonFootingItem_0.ElevationZeroText)) ? mongDonFootingItem_0.ElevationZeroText : CS_0024_003C_003E8__locals200.s.ElevationZeroText);
		string text2 = (string.IsNullOrWhiteSpace(mongDonFootingItem_0.ElevationGroundText) ? CS_0024_003C_003E8__locals200.s.ElevationGroundText : mongDonFootingItem_0.ElevationGroundText);
		string text3 = (string.IsNullOrWhiteSpace(mongDonFootingItem_0.ElevationNeckTopText) ? CS_0024_003C_003E8__locals200.s.ElevationNeckTopText : mongDonFootingItem_0.ElevationNeckTopText);
		string item = (string.IsNullOrWhiteSpace(mongDonFootingItem_0.ElevationFootingBottomText) ? CS_0024_003C_003E8__locals200.s.ElevationFootingBottomText : mongDonFootingItem_0.ElevationFootingBottomText);
		CS_0024_003C_003E8__locals200.eFKR6wL0p0M = CS_0024_003C_003E8__locals200.pUoR66tSWKE - CS_0024_003C_003E8__locals200.W * 0.5;
		CS_0024_003C_003E8__locals200.SQQR6Q8euSj = CS_0024_003C_003E8__locals200.pUoR66tSWKE + CS_0024_003C_003E8__locals200.W * 0.5;
		double num8 = CS_0024_003C_003E8__locals200.eFKR6wL0p0M - num2;
		double num9 = CS_0024_003C_003E8__locals200.SQQR6Q8euSj + num2;
		bool flag = (CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? CS_0024_003C_003E8__locals200.s.FlipSectionDirection : CS_0024_003C_003E8__locals200.s.FlipSection22Direction);
		CS_0024_003C_003E8__locals200.icfR6rtZWVk = ((!flag) ? 1.0 : (-1.0));
		List<MongDonColumnInfo> list = mongDonFootingItem_0.QamiD1imN7e();
		double num10 = (CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? list[0].OffsetXMm : list[0].OffsetYMm);
		double num11 = (CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? list[0].OffsetYMm : list[0].OffsetXMm);
		CS_0024_003C_003E8__locals200.uuWR6XKWw34 = num11 + ((!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? CS_0024_003C_003E8__locals200.s.Section22CutOffsetMm : CS_0024_003C_003E8__locals200.s.SectionCutOffsetMm);
		double num12;
		if (CS_0024_003C_003E8__locals200.kBXR6hEUX7x)
		{
			num12 = ((!CS_0024_003C_003E8__locals200.s.FlipSectionDirection) ? 1.0 : (-1.0));
		}
		else
		{
			num12 = ((!CS_0024_003C_003E8__locals200.s.FlipSection22Direction) ? (-1.0) : 1.0);
		}
		double num13 = Math.Max(50.0, (!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? mongDonShopScene_0.Section22FarClipMm : mongDonShopScene_0.Section11FarClipMm);
		double val = CS_0024_003C_003E8__locals200.uuWR6XKWw34 + num12 * num13;
		double val2 = Math.Min(CS_0024_003C_003E8__locals200.uuWR6XKWw34, val) - 1.0;
		double val3 = Math.Max(CS_0024_003C_003E8__locals200.uuWR6XKWw34, val) + 1.0;
		bool flag2;
		bool hasRealGroundBeamData;
		double num14 = ((!(flag2 = (hasRealGroundBeamData = mongDonFootingItem_0.HasRealGroundBeamData) && (CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.HasBeamAlongX : mongDonFootingItem_0.HasBeamAlongY))) ? 0.0 : Math.Max(0.0, CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.BeamXWidthMm : mongDonFootingItem_0.BeamYWidthMm));
		double num15 = (flag2 ? Math.Max(0.0, CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.BeamXHeightMm : mongDonFootingItem_0.BeamYHeightMm) : 0.0);
		double num16;
		if (flag2)
		{
			num16 = (CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.BeamXBotOffsetFromFootTopMm : mongDonFootingItem_0.BeamYBotOffsetFromFootTopMm);
		}
		else
		{
			num16 = 0.0;
		}
		double num17;
		if (flag2)
		{
			num17 = ((!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? mongDonFootingItem_0.BeamYCenterOffsetXMm : mongDonFootingItem_0.BeamXCenterOffsetYMm);
		}
		else
		{
			num17 = 0.0;
		}
		double num18 = ((!flag2) ? 0.0 : Math.Max(0.0, CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.BeamXExtendNegMm : mongDonFootingItem_0.BeamYExtendNegMm));
		double num19 = ((!flag2) ? 0.0 : Math.Max(0.0, CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.BeamXExtendPosMm : mongDonFootingItem_0.BeamYExtendPosMm));
		int num20;
		if (!hasRealGroundBeamData)
		{
			num20 = 0;
			goto IL_03aa;
		}
		if (CS_0024_003C_003E8__locals200.kBXR6hEUX7x)
		{
			num20 = (mongDonFootingItem_0.HasBeamAlongY ? 1 : 0);
			if (num20 == 0)
			{
				goto IL_03aa;
			}
		}
		else
		{
			num20 = (mongDonFootingItem_0.HasBeamAlongX ? 1 : 0);
			if (num20 == 0)
			{
				goto IL_03aa;
			}
		}
		double num21 = Math.Max(0.0, CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.BeamYWidthMm : mongDonFootingItem_0.BeamXWidthMm);
		goto IL_03b3;
		IL_03b3:
		double num22 = num21;
		double num23 = ((num20 == 0) ? 0.0 : Math.Max(0.0, (!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? mongDonFootingItem_0.BeamXHeightMm : mongDonFootingItem_0.BeamYHeightMm));
		double num24;
		if (num20 != 0)
		{
			num24 = ((!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? mongDonFootingItem_0.BeamXBotOffsetFromFootTopMm : mongDonFootingItem_0.BeamYBotOffsetFromFootTopMm);
		}
		else
		{
			num24 = 0.0;
		}
		double num25;
		if (num20 != 0)
		{
			num25 = (CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.BeamYCenterOffsetXMm : mongDonFootingItem_0.BeamXCenterOffsetYMm);
		}
		else
		{
			num25 = 0.0;
		}
		double num26 = ((num20 != 0) ? Math.Max(0.0, (!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? mongDonFootingItem_0.BeamXExtendNegMm : mongDonFootingItem_0.BeamYExtendNegMm) : 0.0);
		double num27 = ((num20 == 0) ? 0.0 : Math.Max(0.0, (!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? mongDonFootingItem_0.BeamXExtendPosMm : mongDonFootingItem_0.BeamYExtendPosMm));
		double num28 = num11 + num17;
		bool flag3 = flag2 && !(num15 <= 10.0) && num14 > 10.0 && Math.Min(num28 + num14 * 0.5, val3) - Math.Max(num28 - num14 * 0.5, val2) > 1.0;
		double val4 = num11 - num26;
		double val5 = num11 + num27;
		if (!(num26 > 1.0) && num27 <= 1.0)
		{
			double num29 = Math.Max(100.0, (CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? list[0].LengthHc : list[0].WidthBc) * 0.5);
			val4 = num11 - num29;
			val5 = num11 + num29;
		}
		bool flag4 = num20 != 0 && num23 > 10.0 && num22 > 10.0 && Math.Min(val5, val3) - Math.Max(val4, val2) > 1.0;
		string text4 = mongDonFootingItem_0.UVHiD7499C9(CS_0024_003C_003E8__locals200.kBXR6hEUX7x);
		string text5 = mongDonFootingItem_0.Lg7iDOBuUnS(CS_0024_003C_003E8__locals200.kBXR6hEUX7x);
		double num30 = double_1 - num3;
		double num31 = double_1 + num4;
		double num32 = num31 + num5;
		double double_7 = 0.0;
		double double_8 = 0.0;
		bool flag5;
		double num33 = ((flag5 = MongDonFootingItem.Im7iDANR5sN(text, out double_7) && MongDonFootingItem.Im7iDANR5sN(text3, out double_8) && !((double_7 - double_8) * 1000.0 < 0.0) && (double_7 - double_8) * 1000.0 <= 8000.0) ? Math.Round((double_7 - double_8) * 1000.0) : 0.0);
		double num34 = num32;
		double num35 = num32;
		double num36 = num32;
		double num37 = num32;
		double num38;
		double num40;
		double num41;
		if (!hasRealGroundBeamData)
		{
			num38 = MongDonFootingItem.LRciDYLHXJm(text5, mongDonFootingItem_0.GroundBeamBelowGradeMm + mongDonFootingItem_0.GroundBeamAboveGradeMm);
			if (!flag5)
			{
				num6 = Math.Max(100.0, mongDonFootingItem_0.NeckHeightMm);
			}
			else
			{
				double num39 = num33 - num38;
				if (num39 >= 0.0 && num39 <= 6000.0)
				{
					num6 = num39;
				}
			}
			num40 = num32 + num6;
			num41 = num40 + num38;
			num34 = num40;
			num35 = num41;
			num36 = num40;
			num37 = num41;
		}
		else
		{
			if (flag3)
			{
				num34 = num32 + num16;
				num35 = num34 + num15;
			}
			if (flag4)
			{
				num36 = num32 + num24;
				num37 = num36 + num23;
			}
			if (flag3 | flag4)
			{
				num38 = (flag3 ? num15 : num23);
				num40 = ((!flag3) ? num36 : num34);
				double val6 = Math.Max(flag3 ? num35 : num32, flag4 ? num37 : num32);
				num41 = ((!flag5) ? Math.Max(num32 + num6, val6) : (num32 + num33));
				num6 = Math.Max(0.0, num40 - num32);
			}
			else
			{
				num38 = 0.0;
				if (flag5)
				{
					num6 = num33;
				}
				num40 = num32 + num6;
				num41 = num40;
			}
		}
		double num42 = Math.Max(15.0, mongDonFootingItem_0.ColLapFactorD);
		double num43 = Math.Max(200.0, Math.Round(num42 * mongDonFootingItem_0.ColBarDiameterMm));
		double num44 = num41 + num43;
		double num45 = (mongDonFootingItem_0.IsStaggeredColStarter ? (num41 + 2.0 * num43) : num44);
		double num46;
		if (hasRealGroundBeamData)
		{
			num46 = (flag3 ? num35 : num41);
		}
		else
		{
			num46 = num41;
		}
		double val7 = num46;
		double val8;
		if (hasRealGroundBeamData)
		{
			val8 = (flag4 ? num37 : num41);
		}
		else
		{
			val8 = num41;
		}
		double val9 = Math.Max(val7, val8);
		CS_0024_003C_003E8__locals200.qycR6Sd1TsF = Math.Max(num41, val9);
		double val10 = Math.Max(180.0, num44 - CS_0024_003C_003E8__locals200.qycR6Sd1TsF - 95.0);
		double num47 = ((list.Count <= 0) ? 0.0 : Math.Min(val10, Math.Max(340.0, CS_0024_003C_003E8__locals200.s.BreakLineColumnOffset + 150.0)));
		double num48 = CS_0024_003C_003E8__locals200.qycR6Sd1TsF + num47;
		double num49 = mongDonFootingItem_0.GroundBeamAboveGradeMm;
		if (MongDonFootingItem.Im7iDANR5sN(text, out var double_9) && MongDonFootingItem.Im7iDANR5sN(text2, out var double_10))
		{
			num49 = Math.Round((double_9 - double_10) * 1000.0);
		}
		double num50 = num41 - num49;
		var list2 = (from c in list.Select((MongDonColumnInfo col) =>
			{
				double num167 = Math.Min(CS_0024_003C_003E8__locals200.W - 80.0, Math.Max(100.0, (!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? col.LengthHc : col.WidthBc));
				double num168 = ((!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? col.OffsetYMm : col.OffsetXMm);
				double num169 = ((!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? col.OffsetXMm : col.OffsetYMm);
				double num170 = Math.Max(CS_0024_003C_003E8__locals200.eFKR6wL0p0M + num167 * 0.5, Math.Min(CS_0024_003C_003E8__locals200.SQQR6Q8euSj - num167 * 0.5, CS_0024_003C_003E8__locals200.pUoR66tSWKE + CS_0024_003C_003E8__locals200.icfR6rtZWVk * num168));
				return new
				{
					Col = col,
					Bc = num167,
					RawOff = num168,
					PerpDist = Math.Abs(num169 - CS_0024_003C_003E8__locals200.uuWR6XKWw34),
					cCx = num170,
					cMin = num170 - num167 * 0.5,
					cMax = num170 + num167 * 0.5
				};
			})
			orderby c.PerpDist
			select c).ToList();
		List<(MongDonColumnInfo, double, double, double, double, double)> list3 = new List<(MongDonColumnInfo, double, double, double, double, double)>();
		foreach (var IM3R68Fr9dN in list2)
		{
			if (!list3.Any(((MongDonColumnInfo Col, double Bc, double RawOff, double cCx, double cMin, double cMax) existing) => Math.Abs(existing.cCx - IM3R68Fr9dN.cCx) < 60.0))
			{
				list3.Add((IM3R68Fr9dN.Col, IM3R68Fr9dN.Bc, IM3R68Fr9dN.RawOff, IM3R68Fr9dN.cCx, IM3R68Fr9dN.cMin, IM3R68Fr9dN.cMax));
			}
		}
		list3 = list3.OrderBy(((MongDonColumnInfo Col, double Bc, double RawOff, double cCx, double cMin, double cMax) c) => c.cMin).ToList();
		double value = CS_0024_003C_003E8__locals200.icfR6rtZWVk * (CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.ColOffsetXMm : mongDonFootingItem_0.ColOffsetYMm);
		double item2 = list3[0].Item4;
		double item3 = list3.First().Item5;
		double item4 = list3.Last().Item6;
		double num51 = ((!mongDonFootingItem_0.HasRealGridOffsets) ? item2 : Math.Max(CS_0024_003C_003E8__locals200.eFKR6wL0p0M, Math.Min(CS_0024_003C_003E8__locals200.SQQR6Q8euSj, CS_0024_003C_003E8__locals200.pUoR66tSWKE + CS_0024_003C_003E8__locals200.icfR6rtZWVk * ((!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? mongDonFootingItem_0.GridOffsetYMm : mongDonFootingItem_0.GridOffsetXMm))));
		double num52;
		double num53;
		if (!mongDonFootingItem_0.HasRealTopNeckBounds)
		{
			num52 = Math.Max(CS_0024_003C_003E8__locals200.eFKR6wL0p0M, item3 - num);
			num53 = Math.Min(CS_0024_003C_003E8__locals200.SQQR6Q8euSj, item4 + num);
		}
		else
		{
			double num54 = (CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.TopNeckMinXMm : mongDonFootingItem_0.TopNeckMinYMm);
			double num55 = (CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.TopNeckMaxXMm : mongDonFootingItem_0.TopNeckMaxYMm);
			double num56 = (flag ? (0.0 - num55) : num54);
			double num57 = (flag ? (0.0 - num54) : num55);
			num52 = Math.Max(CS_0024_003C_003E8__locals200.eFKR6wL0p0M, Math.Min(item3, CS_0024_003C_003E8__locals200.pUoR66tSWKE + num56));
			num53 = Math.Min(CS_0024_003C_003E8__locals200.SQQR6Q8euSj, Math.Max(item4, CS_0024_003C_003E8__locals200.pUoR66tSWKE + num57));
		}
		if (!(item3 - CS_0024_003C_003E8__locals200.eFKR6wL0p0M > num + 15.0) || num52 - CS_0024_003C_003E8__locals200.eFKR6wL0p0M <= 15.0)
		{
			num52 = CS_0024_003C_003E8__locals200.eFKR6wL0p0M;
		}
		if (!(CS_0024_003C_003E8__locals200.SQQR6Q8euSj - item4 > num + 15.0) || CS_0024_003C_003E8__locals200.SQQR6Q8euSj - num53 <= 15.0)
		{
			num53 = CS_0024_003C_003E8__locals200.SQQR6Q8euSj;
		}
		gliivJ0E4Ol(mongDonShopScene_0, num8, num30, num9, double_1, "HT_manh", 1.1);
		fr7ivr0FQBp(mongDonShopScene_0, num8, num30, num9, double_1, int_0);
		if (!string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals200.s.LeanConcreteNoteLabel))
		{
			double num58 = num9 - Math.Max(40.0, num2 * 0.5);
			double item5 = num30 + num3 * 0.45;
			double num59 = num30 - 95.0;
			double num60 = Math.Max(220.0, (double)CS_0024_003C_003E8__locals200.s.LeanConcreteNoteLabel.Length * double_2 * 0.65);
			AddLeader(mongDonShopScene_0, new List<(double, double)>
			{
				(num58, item5),
				(num58, num59),
				(num58 + num60, num59)
			});
			AddText(mongDonShopScene_0, num58 + num60 * 0.5, num59 + double_2 * 0.72, CS_0024_003C_003E8__locals200.s.LeanConcreteNoteLabel, double_2 * 0.9, "HT_text");
		}
		bool flag6 = num52 - CS_0024_003C_003E8__locals200.eFKR6wL0p0M <= 5.0;
		bool flag7 = CS_0024_003C_003E8__locals200.SQQR6Q8euSj - num53 <= 5.0;
		List<(double, double)> list4 = new List<(double, double)>
		{
			(item3, num48),
			(item3, num32)
		};
		if (!flag6)
		{
			if (Math.Abs(num52 - item3) > 2.0)
			{
				list4.Add((num52, num32));
			}
			list4.Add((CS_0024_003C_003E8__locals200.eFKR6wL0p0M, num31));
		}
		list4.Add((CS_0024_003C_003E8__locals200.eFKR6wL0p0M, double_1));
		list4.Add((CS_0024_003C_003E8__locals200.SQQR6Q8euSj, double_1));
		if (!flag7)
		{
			list4.Add((CS_0024_003C_003E8__locals200.SQQR6Q8euSj, num31));
			if (Math.Abs(num53 - item4) > 2.0)
			{
				list4.Add((num53, num32));
			}
		}
		list4.Add((item4, num32));
		list4.Add((item4, num48));
		aF6ivDqGNEU(mongDonShopScene_0, list4, bool_0: false, "HT_net thay", 1.8);
		for (int num61 = 0; num61 < list3.Count; num61++)
		{
			(MongDonColumnInfo, double, double, double, double, double) tuple = list3[num61];
			if (num61 > 0)
			{
				AddLine(mongDonShopScene_0, tuple.Item5, num32, tuple.Item5, num48, "HT_net thay", 1.8);
			}
			if (num61 < list3.Count - 1)
			{
				AddLine(mongDonShopScene_0, tuple.Item6, num32, tuple.Item6, num48, "HT_net thay", 1.8);
			}
		}
		AddLine(mongDonShopScene_0, CS_0024_003C_003E8__locals200.eFKR6wL0p0M, num31, CS_0024_003C_003E8__locals200.SQQR6Q8euSj, num31, "HT_manh", 1.0);
		AddLine(mongDonShopScene_0, num52, num32, num53, num32, "HT_manh", 1.0);
		double num62 = num38;
		bool flag8 = !hasRealGroundBeamData && num62 > 50.0;
		bool flag9 = ((!hasRealGroundBeamData) ? flag8 : flag3);
		bool flag10 = ((!hasRealGroundBeamData) ? flag8 : flag4);
		double num63 = Math.Max(num2 + 120.0, Math.Max(200.0, CS_0024_003C_003E8__locals200.s.BreakLineBeamOffset + 120.0));
		double val11 = num8;
		double num64 = num9;
		bool flag11 = false;
		bool flag12 = false;
		double num65 = num9;
		int num69;
		double num70;
		double num83;
		int num84;
		double num85;
		int num86;
		double num87;
		if (flag9)
		{
			if (!hasRealGroundBeamData)
			{
				flag11 = true;
				double num66 = Math.Min(CS_0024_003C_003E8__locals200.eFKR6wL0p0M - num63, item3 - 260.0);
				AddLine(mongDonShopScene_0, num66, num41, item3, num41, "HT_net thay", 1.5);
				AddLine(mongDonShopScene_0, num66, num40, item3, num40, "HT_net thay", 1.5);
				dXLiv0TK1Gl(mongDonShopScene_0, num66, num40 - 40.0, num66, num41 + 40.0);
				val11 = Math.Min(val11, num66 - 45.0);
				double num67 = item3 - num66;
				double num68 = num41 - num40;
				if (!(num67 < 180.0))
				{
					num69 = ((num68 >= 160.0) ? 1 : 0);
					if (num69 != 0)
					{
						num70 = (num66 + item3) * 0.5;
						goto IL_1d36;
					}
				}
				else
				{
					num69 = 0;
				}
				num70 = num66 - 35.0;
				goto IL_1d36;
			}
			double val12 = CS_0024_003C_003E8__locals200.pUoR66tSWKE + CS_0024_003C_003E8__locals200.icfR6rtZWVk * (num10 - num18);
			double val13 = CS_0024_003C_003E8__locals200.pUoR66tSWKE + CS_0024_003C_003E8__locals200.icfR6rtZWVk * (num10 + num19);
			double num71 = Math.Min(val12, val13);
			double num72 = Math.Max(val12, val13);
			double num73 = item3 - num71;
			double num74 = num72 - item4;
			double num75 = Math.Min(CS_0024_003C_003E8__locals200.eFKR6wL0p0M - num63, item3 - 260.0);
			double num76 = Math.Max(CS_0024_003C_003E8__locals200.SQQR6Q8euSj + num63, item4 + 260.0);
			flag11 = num73 > 50.0;
			flag12 = num74 > 50.0;
			double num77 = (flag11 ? Math.Max(num71, num75) : item3);
			bool flag13 = flag11 && num71 < num75 - 10.0;
			double num78 = (flag12 ? Math.Min(num72, num76) : item4);
			bool flag14 = flag12 && num72 > num76 + 10.0;
			if (flag11)
			{
				AddLine(mongDonShopScene_0, num77, num35, item3, num35, "HT_net thay", 1.5);
				AddLine(mongDonShopScene_0, num77, num34, item3, num34, "HT_net thay", 1.5);
				if (flag13)
				{
					dXLiv0TK1Gl(mongDonShopScene_0, num77, num34 - 40.0, num77, num35 + 40.0);
				}
				else
				{
					AddLine(mongDonShopScene_0, num77, num34, num77, num35, "HT_net thay", 1.5);
				}
				val11 = Math.Min(val11, num77 - 45.0);
			}
			if (flag12)
			{
				AddLine(mongDonShopScene_0, item4, num35, num78, num35, "HT_net thay", 1.5);
				AddLine(mongDonShopScene_0, item4, num34, num78, num34, "HT_net thay", 1.5);
				if (!flag14)
				{
					AddLine(mongDonShopScene_0, num78, num34, num78, num35, "HT_net thay", 1.5);
				}
				else
				{
					dXLiv0TK1Gl(mongDonShopScene_0, num78, num34 - 40.0, num78, num35 + 40.0);
				}
				num64 = Math.Max(num64, num78 + 45.0);
			}
			for (int num79 = 0; num79 < list3.Count - 1; num79++)
			{
				double item6 = list3[num79].Item6;
				double item7 = list3[num79 + 1].Item5;
				if (!(item7 - item6 <= 20.0) && num71 < item7 - 10.0 && num72 > item6 + 10.0)
				{
					double num80 = Math.Max(item6, num71);
					double num81 = Math.Min(item7, num72);
					if (num81 - num80 > 20.0)
					{
						AddLine(mongDonShopScene_0, num80, num35, num81, num35, "HT_net thay", 1.5);
						AddLine(mongDonShopScene_0, num80, num34, num81, num34, "HT_net thay", 1.5);
					}
				}
			}
			double num82 = num35 - num34;
			num83 = (num34 + num35) * 0.5;
			if (flag11)
			{
				if (item3 - num77 < 180.0)
				{
					num84 = 0;
				}
				else
				{
					num84 = ((num82 >= 160.0) ? 1 : 0);
					if (num84 != 0)
					{
						num85 = (num77 + item3) * 0.5;
						goto IL_1609;
					}
				}
				num85 = Math.Min(num77 - 30.0, CS_0024_003C_003E8__locals200.eFKR6wL0p0M - num63 - 30.0);
				goto IL_1609;
			}
			if (flag12)
			{
				if (num78 - item4 < 180.0)
				{
					num86 = 0;
				}
				else
				{
					num86 = ((num82 >= 160.0) ? 1 : 0);
					if (num86 != 0)
					{
						num87 = (item4 + num78) * 0.5;
						goto IL_1b71;
					}
				}
				num87 = ((num78 <= CS_0024_003C_003E8__locals200.SQQR6Q8euSj + 150.0) ? ((item4 + num78) * 0.5) : Math.Max((CS_0024_003C_003E8__locals200.SQQR6Q8euSj + num78) * 0.5, CS_0024_003C_003E8__locals200.SQQR6Q8euSj + 95.0));
				goto IL_1b71;
			}
		}
		goto IL_1693;
		IL_1693:
		if (flag10)
		{
			if (hasRealGroundBeamData)
			{
				double num88 = CS_0024_003C_003E8__locals200.pUoR66tSWKE + CS_0024_003C_003E8__locals200.icfR6rtZWVk * (num10 + num25);
				double double_11 = num88 - num22 * 0.5;
				double double_12 = num88 + num22 * 0.5;
				gliivJ0E4Ol(mongDonShopScene_0, double_11, num36, double_12, num37, "HT_net thay", 1.4);
				uXeiv6XiWeA(mongDonShopScene_0, double_11, num36, double_12, num37, 28.0, int_0);
			}
			else
			{
				foreach (var item15 in list3)
				{
					gliivJ0E4Ol(mongDonShopScene_0, item15.Item5, num40, item15.Item6, num41, "HT_net thay", 1.4);
					uXeiv6XiWeA(mongDonShopScene_0, item15.Item5, num40, item15.Item6, num41, 28.0, int_0);
				}
			}
		}
		if (CS_0024_003C_003E8__locals200.s.ShowNaturalGroundLine)
		{
			double num89;
			if (flag12 && num50 >= num34 - 5.0 && num50 <= num35 + 5.0)
			{
				num89 = num64 - 10.0;
			}
			else if (num50 >= num32 - 2.0)
			{
				num89 = item4;
			}
			else if (!(num50 >= num31 - 2.0) || !(num32 > num31 + 1.0))
			{
				num89 = ((!(num50 < double_1 - 2.0)) ? CS_0024_003C_003E8__locals200.SQQR6Q8euSj : num9);
			}
			else
			{
				double num90 = (num32 - num50) / (num32 - num31);
				num89 = item4 + num90 * (CS_0024_003C_003E8__locals200.SQQR6Q8euSj - item4);
			}
			double num91 = Math.Max(num89 + 180.0, Math.Max(num9 + 110.0, num64 + 45.0));
			AddLine(mongDonShopScene_0, num89, num50, num91, num50, "HT_manh", 1.1);
			cPRivX2wEZS(mongDonShopScene_0, num89 + 20.0, num91 - 25.0, num50);
			num65 = num91;
		}
		foreach (var item16 in list3)
		{
			dXLiv0TK1Gl(mongDonShopScene_0, item16.Item5 - 45.0, num48, item16.Item6 + 45.0, num48);
			MEiivGsLaAE(mongDonShopScene_0, item16.Item5, num45, item16.Item6, num45, item16.Item4, num45 + 125.0, string_0, $"{item16.Item2:F0}");
		}
		double num92 = double_1 + num7;
		double num93 = CS_0024_003C_003E8__locals200.eFKR6wL0p0M + num7;
		double num94 = CS_0024_003C_003E8__locals200.SQQR6Q8euSj - num7;
		double num95 = (CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.BottomXHookMm : mongDonFootingItem_0.BottomYHookMm);
		if (num95 <= 1.0)
		{
			AddLine(mongDonShopScene_0, num93, num92, num94, num92, "HT_thep chu", 2.0);
		}
		else
		{
			double item8 = Math.Min(num31 - 25.0, num92 + Math.Max(80.0, num95));
			aF6ivDqGNEU(mongDonShopScene_0, new List<(double, double)>
			{
				(num93, item8),
				(num93, num92),
				(num94, num92),
				(num94, item8)
			}, bool_0: false, "HT_thep chu", 2.0);
		}
		double num96 = Math.Max(60.0, CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.BottomYSpacing : mongDonFootingItem_0.BottomXSpacing);
		double num97 = 8.5 * ((double)int_0 / 25.0);
		double num98 = num92 + num97 + 6.0;
		List<double> list5 = new List<double>();
		double num99 = num94 - 25.0 - (num93 + 25.0);
		int num100 = Math.Max(2, (int)Math.Round(num99 / num96));
		double num101 = num99 / (double)num100;
		for (int num102 = 0; num102 <= num100; num102++)
		{
			double num103 = num93 + 25.0 + (double)num102 * num101;
			list5.Add(num103);
			iasivbRSIwS(mongDonShopScene_0, num103, num98, int_0);
		}
		if (CS_0024_003C_003E8__locals200.s.ShowSectionCombLeader)
		{
			double num104 = num30 - 115.0;
			double num105 = num30 - 235.0;
			List<double> list6 = list5.Take(2).ToList();
			if (list6.Count == 0 && list5.Count > 0)
			{
				list6.Add(list5[0]);
			}
			double x = ((list6.Count <= 0) ? (CS_0024_003C_003E8__locals200.eFKR6wL0p0M + num7 + 80.0) : list6.Last());
			foreach (double item17 in list6)
			{
				AddLeader(mongDonShopScene_0, new List<(double, double)>
				{
					(item17, num98),
					(item17, num104)
				});
			}
			double num106 = CS_0024_003C_003E8__locals200.eFKR6wL0p0M - 10.0;
			AddLine(mongDonShopScene_0, x, num104, num106, num104, "HT_Link", 1.0);
			swIivIa1OJq(mongDonShopScene_0, num106, num104, bool_0: false, "2", CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.BottomYSpec : mongDonFootingItem_0.BottomXSpec, double_4, double_2);
			double item9 = ((list6.Count >= 2) ? ((list6[0] + list6[1]) * 0.5) : (CS_0024_003C_003E8__locals200.eFKR6wL0p0M + num7 + 45.0));
			AddLeader(mongDonShopScene_0, new List<(double, double)>
			{
				(item9, num92),
				(item9, num105),
				(num106, num105)
			});
			swIivIa1OJq(mongDonShopScene_0, num106, num105, bool_0: false, "1", (!CS_0024_003C_003E8__locals200.kBXR6hEUX7x) ? mongDonFootingItem_0.BottomYSpec : mongDonFootingItem_0.BottomXSpec, double_4, double_2);
		}
		double num107 = 25.0;
		double num108 = num98 + num97 + 4.0;
		double num109 = Math.Max(80.0, mongDonFootingItem_0.ColHookLengthMm);
		double num110 = 26.0;
		double num111 = Math.Max(60.0, mongDonFootingItem_0.ColStirrupSpacing);
		List<double> list7 = new List<double>();
		double num112 = num108 + 50.0;
		double num113 = Math.Max(num112 + 60.0, (num108 + num32) * 0.5);
		if (!(num112 >= num32 - 30.0))
		{
			list7.Add(num112);
		}
		if (!(num113 >= num32 - 20.0) && Math.Abs(num113 - num112) >= 40.0)
		{
			list7.Add(num113);
		}
		List<double> list8 = new List<double>();
		double num114 = num32 + 50.0;
		double num115 = ((flag9 | flag10) ? (num40 - 50.0) : (num48 - 50.0));
		if (!(num115 < num114))
		{
			for (double num116 = num114; num116 <= num115 + 1.0; num116 += num111)
			{
				list8.Add(num116);
				list7.Add(num116);
			}
			if (list8.Count > 0 && num115 - list8.Last() >= 35.0)
			{
				list8.Add(num115);
				list7.Add(num115);
			}
		}
		List<double> list9 = new List<double>();
		if (flag9 | flag10)
		{
			double num117 = Math.Max(flag9 ? num35 : num32, flag10 ? num37 : num32);
			double num118 = Math.Max(num32 + 50.0, num117 + 50.0);
			double num119 = num48 - 50.0;
			if (!(num119 < num118))
			{
				double num120 = double.NegativeInfinity;
				for (double num121 = num118; num121 <= num119 + 1.0; num121 += num111)
				{
					list9.Add(num121);
					list7.Add(num121);
					num120 = num121;
				}
				if (!double.IsNegativeInfinity(num120) && num119 - num120 >= 35.0)
				{
					list9.Add(num119);
					list7.Add(num119);
				}
			}
		}
		List<double> list10 = new List<double>();
		for (int num122 = 0; num122 < list3.Count; num122++)
		{
			(MongDonColumnInfo, double, double, double, double, double) tuple2 = list3[num122];
			double num123 = tuple2.Item5 + num107;
			double num124 = tuple2.Item6 - num107;
			if (!(num124 > num123 + 20.0))
			{
				num123 = tuple2.Item5 + 18.0;
				num124 = tuple2.Item6 - 18.0;
			}
			int num125 = (CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? Math.Max(2, tuple2.Item1.BarsCountB) : Math.Max(2, tuple2.Item1.BarsCountH));
			List<double> list11 = new List<double>();
			for (int num126 = 0; num126 < num125; num126++)
			{
				double num127 = ((num125 != 1) ? ((double)num126 / ((double)num125 - 1.0)) : 0.5);
				double num128 = num123 + num127 * (num124 - num123);
				list11.Add(num128);
				if (mongDonFootingItem_0.IsStaggeredColStarter)
				{
					bool num129;
					if (num125 >= 3)
					{
						if (num126 == 0)
						{
							goto IL_3771;
						}
						num129 = num126 == num125 - 1;
					}
					else
					{
						num129 = num126 == 1;
					}
					if (num129)
					{
						goto IL_3771;
					}
				}
				double num130 = num44;
				goto IL_13f0;
				IL_3771:
				num130 = num45;
				goto IL_13f0;
				IL_13f0:
				double num131 = num130;
				double num132 = ((num126 == num125 - 1 && num125 >= 2) ? (-1.0) : 1.0);
				if (num126 == 0 || num126 == num125 - 1)
				{
					double num133;
					if (num126 != 0)
					{
						num133 = ((num128 + num109 > CS_0024_003C_003E8__locals200.SQQR6Q8euSj - num7) ? (-1.0) : 1.0);
					}
					else
					{
						num133 = ((num128 - num109 < CS_0024_003C_003E8__locals200.eFKR6wL0p0M + num7) ? 1.0 : (-1.0));
					}
					aF6ivDqGNEU(mongDonShopScene_0, new List<(double, double)>
					{
						(num128 + num133 * num109, num108),
						(num128, num108),
						(num128, num131),
						(num128 - num132 * num110, num131 - num110)
					}, bool_0: false, "HT_thep chu", 1.9);
				}
				else
				{
					aF6ivDqGNEU(mongDonShopScene_0, new List<(double, double)>
					{
						(num128, num108),
						(num128, num131),
						(num128 - num132 * num110, num131 - num110)
					}, bool_0: false, "HT_thep chu", 1.75);
				}
			}
			if (num122 == 0)
			{
				list10 = list11;
			}
			foreach (double item18 in list7)
			{
				AddLine(mongDonShopScene_0, num123 - 6.0, item18, num124 + 6.0, item18, "HT_thep dai", 1.15);
			}
		}
		string text6 = ((!string.IsNullOrWhiteSpace(mongDonFootingItem_0.ColBarSpec)) ? mongDonFootingItem_0.ColBarSpec.Trim() : $"{Math.Max(4, mongDonFootingItem_0.ColBarCount)}Ø{mongDonFootingItem_0.ColBarDiameterMm:0.#}");
		string text7 = "Thép chờ Cột " + text6;
		string text8 = "ĐAI " + mongDonFootingItem_0.ColStirrupSpec;
		double value2 = CFoiv2VdnAm(text7, double_2);
		double value3 = CFoiv2VdnAm(text8, double_2);
		bool flag15 = ((flag9 | flag10) ? (num40 - num32 >= 150.0) : (num48 - num32 >= 150.0));
		double num134 = ((list3.Count <= 0) ? item3 : list3[0].Item5);
		double num135 = ((list3.Count <= 0) ? item4 : list3[0].Item6);
		double item10 = 0.5 * (num134 + num135);
		double num136 = num134 - 16.0;
		CS_0024_003C_003E8__locals200.AlPR609m84i = 0.0;
		double num137 = num134 - 165.0;
		double num138 = num135 + 165.0;
		CS_0024_003C_003E8__locals200.piwR62oKeb1 = double.NegativeInfinity;
		if (CS_0024_003C_003E8__locals200.s.ShowSectionAA)
		{
			double num139 = ((mongDonFootingItem_0.ColumnSectionAACutOffsetMm <= 1.0) ? Math.Max(50.0, CS_0024_003C_003E8__locals200.s.ColumnSectionAACutOffsetMm) : mongDonFootingItem_0.ColumnSectionAACutOffsetMm);
			double num140 = ((!flag15) ? (CS_0024_003C_003E8__locals200.qycR6Sd1TsF + 150.0) : (num32 + 50.0));
			double val14 = Math.Max(num140 + 15.0, num48 - 55.0);
			CS_0024_003C_003E8__locals200.AlPR609m84i = Math.Max(num140, Math.Min(val14, num32 + num139));
			CS_0024_003C_003E8__locals200.piwR62oKeb1 = CS_0024_003C_003E8__locals200.AlPR609m84i + 4.2 * (double)int_0 + double_2 * 0.4;
		}
		double num141 = num48 + 55.0;
		if (CS_0024_003C_003E8__locals200.s.ShowSectionAA)
		{
			num141 = Math.Max(num141, CS_0024_003C_003E8__locals200.piwR62oKeb1 + 45.0);
		}
		CS_0024_003C_003E8__locals200.uUCR6ypB1Ir = Math.Max(CS_0024_003C_003E8__locals200.qycR6Sd1TsF + 60.0, Math.Min(num44 - 26.0, num141));
		double num142 = num136;
		if (CS_0024_003C_003E8__locals200.s.ShowSectionAA && !(CS_0024_003C_003E8__locals200.uUCR6ypB1Ir < CS_0024_003C_003E8__locals200.AlPR609m84i - double_2 * 1.4) && CS_0024_003C_003E8__locals200.uUCR6ypB1Ir <= CS_0024_003C_003E8__locals200.piwR62oKeb1 + 30.0)
		{
			num142 = Math.Min(num142, num137 - 2.8 * (double)int_0 - 18.0);
		}
		if (list10.Count > 0)
		{
			AddLine(mongDonShopScene_0, list10.Last() + 16.0, CS_0024_003C_003E8__locals200.uUCR6ypB1Ir, num142, CS_0024_003C_003E8__locals200.uUCR6ypB1Ir, "HT_Link", 0.95, isSymbol: true);
			foreach (double item19 in list10)
			{
				AddLine(mongDonShopScene_0, item19 - 12.0, CS_0024_003C_003E8__locals200.uUCR6ypB1Ir - 12.0, item19 + 12.0, CS_0024_003C_003E8__locals200.uUCR6ypB1Ir + 12.0, "HT_Link", 0.95, isSymbol: true);
			}
			swIivIa1OJq(mongDonShopScene_0, num142, CS_0024_003C_003E8__locals200.uUCR6ypB1Ir, bool_0: false, "3", text7, double_4, double_2, value2);
		}
		CS_0024_003C_003E8__locals200.mppR6fUt3uv = Math.Min(80.0, Math.Max(52.0, num111 * 0.68));
		CS_0024_003C_003E8__locals200.JIDR6IWJi8M = (flag11 ? (num34 - 35.0) : double.PositiveInfinity);
		double num143;
		if (!flag15 || list8.Count <= 0)
		{
			if (list9.Count <= 0)
			{
				if (list8.Count > 0)
				{
					num143 = list8.OrderBy((double sy) => Math.Abs(sy - (CS_0024_003C_003E8__locals200.qycR6Sd1TsF + 100.0))).First();
				}
				else
				{
					num143 = ((list7.Count <= 0) ? 0.0 : list7.Last());
				}
			}
			else
			{
				List<double> list12 = (from sy in list9
					where !(sy + CS_0024_003C_003E8__locals200.mppR6fUt3uv > CS_0024_003C_003E8__locals200.uUCR6ypB1Ir - 85.0) && CS_0024_003C_003E8__locals200.rI3R6JZNLik(sy, sy + CS_0024_003C_003E8__locals200.mppR6fUt3uv)
					orderby sy
					select sy).ToList();
				if (list12.Count > 0)
				{
					num143 = list12.First();
				}
				else
				{
					List<double> list13 = (from sy in list9
						where sy + CS_0024_003C_003E8__locals200.mppR6fUt3uv <= CS_0024_003C_003E8__locals200.uUCR6ypB1Ir - 75.0
						orderby sy
						select sy).ToList();
					num143 = ((list13.Count > 0) ? list13.First() : list9.First());
				}
			}
		}
		else
		{
			List<double> list14 = (from sy in list8
				where !(sy + CS_0024_003C_003E8__locals200.mppR6fUt3uv > CS_0024_003C_003E8__locals200.JIDR6IWJi8M) && CS_0024_003C_003E8__locals200.rI3R6JZNLik(sy, sy + CS_0024_003C_003E8__locals200.mppR6fUt3uv)
				orderby sy descending
				select sy).ToList();
			if (list14.Count > 0)
			{
				num143 = list14.First();
			}
			else if (list9.Count > 0)
			{
				List<double> list15 = (from sy in list9
					where !(sy + CS_0024_003C_003E8__locals200.mppR6fUt3uv > CS_0024_003C_003E8__locals200.uUCR6ypB1Ir - 85.0) && CS_0024_003C_003E8__locals200.rI3R6JZNLik(sy, sy + CS_0024_003C_003E8__locals200.mppR6fUt3uv)
					orderby sy
					select sy).ToList();
				num143 = ((list15.Count > 0) ? list15.First() : list9.First());
			}
			else
			{
				double HHmR6uqBjX3 = Math.Min(CS_0024_003C_003E8__locals200.JIDR6IWJi8M - CS_0024_003C_003E8__locals200.mppR6fUt3uv, num32 + Math.Max(60.0, (num115 - num32) * 0.5));
				num143 = list8.OrderBy((double sy) => Math.Abs(sy - HHmR6uqBjX3)).First();
			}
		}
		if (list7.Count > 0 && list10.Count > 0)
		{
			double num144 = num143 + CS_0024_003C_003E8__locals200.mppR6fUt3uv;
			if (!(CS_0024_003C_003E8__locals200.uUCR6ypB1Ir <= num143 + 95.0) && num144 > CS_0024_003C_003E8__locals200.uUCR6ypB1Ir - 75.0)
			{
				num144 = Math.Max(num143 + 38.0, CS_0024_003C_003E8__locals200.uUCR6ypB1Ir - 75.0);
			}
			double num145 = num136;
			if (CS_0024_003C_003E8__locals200.s.ShowSectionAA && !(num144 < CS_0024_003C_003E8__locals200.AlPR609m84i - double_2 * 1.4) && num144 <= CS_0024_003C_003E8__locals200.piwR62oKeb1 + 30.0)
			{
				num145 = Math.Min(num145, num137 - 2.8 * (double)int_0 - 18.0);
			}
			aF6ivDqGNEU(mongDonShopScene_0, new List<(double, double)>
			{
				(item10, num143),
				(item10, num144),
				(num145, num144)
			}, bool_0: false, "HT_Link", 0.95, bool_1: true);
			swIivIa1OJq(mongDonShopScene_0, num145, num144, bool_0: false, "4", text8, double_4, double_2, value3);
		}
		if (!CS_0024_003C_003E8__locals200.kBXR6hEUX7x)
		{
			mongDonShopScene_0.Sec22FootTopY = num32;
			mongDonShopScene_0.Sec22NeckTopY = num40;
			mongDonShopScene_0.Sec22ColTopY = num48;
		}
		else
		{
			mongDonShopScene_0.Sec11FootTopY = num32;
			mongDonShopScene_0.Sec11NeckTopY = num40;
			mongDonShopScene_0.Sec11ColTopY = num48;
		}
		if (CS_0024_003C_003E8__locals200.s.ShowSectionAA)
		{
			if (!CS_0024_003C_003E8__locals200.kBXR6hEUX7x)
			{
				mongDonShopScene_0.HasSectionAAOn22 = true;
				mongDonShopScene_0.Sec22AACutX1 = num137;
				mongDonShopScene_0.Sec22AACutX2 = num138;
				mongDonShopScene_0.Sec22AACutY = CS_0024_003C_003E8__locals200.AlPR609m84i;
			}
			else
			{
				mongDonShopScene_0.HasSectionAAOn11 = true;
				mongDonShopScene_0.Sec11AACutX1 = num137;
				mongDonShopScene_0.Sec11AACutX2 = num138;
				mongDonShopScene_0.Sec11AACutY = CS_0024_003C_003E8__locals200.AlPR609m84i;
			}
			uN7ivWD4ZlD(mongDonShopScene_0, num137, num138, CS_0024_003C_003E8__locals200.AlPR609m84i, bool_0: true, "A", int_0, double_2, bool_1: true);
		}
		double num146 = Math.Max(140.0, CS_0024_003C_003E8__locals200.s.SectionDimOffsetMm);
		double num147 = Math.Max(100.0, CS_0024_003C_003E8__locals200.s.SectionDimRowStepMm);
		double num148 = Math.Max(num9, num64);
		double num149 = Math.Max(num148 + num146, num65 + 45.0);
		double num150 = num149 + num147;
		double num151 = num150 + num147;
		List<double> list16 = new List<double> { num30, double_1, num31, num32, num40, num41 };
		if ((flag9 & hasRealGroundBeamData) && Math.Abs(num35 - num41) > 20.0 && num35 > num32)
		{
			list16.Add(num35);
		}
		if (!(Math.Abs(CS_0024_003C_003E8__locals200.qycR6Sd1TsF - num41) <= 20.0))
		{
			list16.Add(CS_0024_003C_003E8__locals200.qycR6Sd1TsF);
		}
		if (CS_0024_003C_003E8__locals200.s.ShowNaturalGroundLine && num50 > double_1 + 10.0 && num50 < CS_0024_003C_003E8__locals200.qycR6Sd1TsF - 10.0)
		{
			list16.Add(num50);
		}
		List<double> list_ = UhXiv5DbkKA(list16, 20.0);
		bckivwLkpye(mongDonShopScene_0, list_, num148, num149, string_0);
		string string_2 = $"{num42:F0}d";
		MEiivGsLaAE(mongDonShopScene_0, num148, num41, num148, num44, num149, (num41 + num44) * 0.5, string_0, string_2);
		if (mongDonFootingItem_0.IsStaggeredColStarter && num45 > num44 + 10.0)
		{
			MEiivGsLaAE(mongDonShopScene_0, num148, num44, num148, num45, num149, (num44 + num45) * 0.5, string_0, string_2);
		}
		List<double> list17 = UhXiv5DbkKA(new List<double> { double_1, num32, num41 }, 20.0);
		if (list17.Count >= 2)
		{
			bckivwLkpye(mongDonShopScene_0, list17, CS_0024_003C_003E8__locals200.SQQR6Q8euSj, num150, string_0);
		}
		bool flag16 = list17.Count >= 3;
		if (flag16)
		{
			List<double> list18 = UhXiv5DbkKA(new List<double> { double_1, num41 }, 20.0);
			if (list18.Count >= 2)
			{
				bckivwLkpye(mongDonShopScene_0, list18, CS_0024_003C_003E8__locals200.SQQR6Q8euSj, num151, string_0);
			}
		}
		double num152 = (flag16 ? num151 : num150);
		double_6 = num152 + 120.0;
		if (CS_0024_003C_003E8__locals200.s.ShowSectionElevations)
		{
			double num153 = num152 + 145.0;
			double double_13 = num152 + 35.0;
			List<(double, string, string)> list19 = new List<(double, string, string)> { (num41, text, "") };
			if (CS_0024_003C_003E8__locals200.s.ShowNaturalGroundLine)
			{
				list19.Add((num50, text2, CS_0024_003C_003E8__locals200.s.NaturalGroundLabel));
			}
			list19.Add((num32, text3, ""));
			list19.Add((double_1, item, ""));
			List<(double, string, string)> list20 = new List<(double, string, string)>();
			foreach (var item20 in list19)
			{
				int num154 = -1;
				for (int num155 = 0; num155 < list20.Count; num155++)
				{
					if (!(Math.Abs(list20[num155].Item1 - item20.Item1) > 20.0))
					{
						num154 = num155;
						break;
					}
				}
				if (num154 < 0)
				{
					list20.Add(item20);
					continue;
				}
				(double, string, string) tuple3 = list20[num154];
				string item11 = ((!string.IsNullOrWhiteSpace(tuple3.Item3)) ? tuple3.Item3 : item20.Item3);
				string item12 = ((!string.IsNullOrWhiteSpace(tuple3.Item2)) ? tuple3.Item2 : item20.Item2);
				list20[num154] = (tuple3.Item1, item12, item11);
			}
			List<(double, string, string)> list21 = list20.OrderBy(((double Y, string ElevText, string ExtraLabel) e) => e.Y).ToList();
			double num156 = double.NegativeInfinity;
			double num157 = 360.0;
			for (int num158 = 0; num158 < list21.Count; num158++)
			{
				(double, string, string) tuple4 = list21[num158];
				double num159 = ((num158 <= 0) ? 9999.0 : (tuple4.Item1 - list21[num158 - 1].Item1));
				bool flag17 = !string.IsNullOrWhiteSpace(tuple4.Item3) && num159 < 220.0;
				double num160 = 0.0;
				if (!(tuple4.Item1 - num156 >= 155.0))
				{
					num160 = 155.0 - (tuple4.Item1 - num156);
				}
				bZRivSobj9x(mongDonShopScene_0, double_13, num153, tuple4.Item1, tuple4.Item2, tuple4.Item3, double_4, double_2, num160, flag17);
				num156 = tuple4.Item1 + num160;
				if (flag17)
				{
					num157 = Math.Max(num157, 560.0);
				}
			}
			double_6 = num153 + num157;
		}
		double num161 = ((!CS_0024_003C_003E8__locals200.s.ShowSectionCombLeader) ? (num30 - 40.0) : (num30 - 310.0));
		double num162 = num161 - 115.0;
		double num163 = num162 - num147;
		List<double> list22 = new List<double>();
		if (num2 > 1.0)
		{
			list22.Add(num8);
		}
		list22.Add(CS_0024_003C_003E8__locals200.eFKR6wL0p0M);
		foreach (var item21 in list3)
		{
			list22.Add(item21.Item5);
			if (list3.Count == 1 && Math.Abs(value) <= 15.0)
			{
				list22.Add(item21.Item4);
			}
			list22.Add(item21.Item6);
		}
		list22.Add(CS_0024_003C_003E8__locals200.SQQR6Q8euSj);
		if (!(num2 <= 1.0))
		{
			list22.Add(num9);
		}
		jqrivhhAcaX(mongDonShopScene_0, list22, num161, num162, string_0);
		jqrivhhAcaX(mongDonShopScene_0, new List<double> { CS_0024_003C_003E8__locals200.eFKR6wL0p0M, CS_0024_003C_003E8__locals200.SQQR6Q8euSj }, num161, num163, string_0);
		double num164 = num163 - 170.0;
		rQBivRfenKD(mongDonShopScene_0, num51, num45 + 80.0, num51, double_1);
		rQBivRfenKD(mongDonShopScene_0, num51, num163 - 25.0, num51, num164);
		HiNivylamJm(mongDonShopScene_0, num51, num164 - 5.0 * double_5, CS_0024_003C_003E8__locals200.kBXR6hEUX7x ? mongDonFootingItem_0.GridXName : mongDonFootingItem_0.GridYName, double_5, double_2);
		double double_14 = num164 - 210.0;
		SW9ivBHTPMg(mongDonShopScene_0, CS_0024_003C_003E8__locals200.pUoR66tSWKE, double_14, "MẶT CẮT " + string_1 + "-" + string_1, double_3, int_0);
		return;
		IL_1b71:
		double x2 = num87;
		double num165 = ((num86 != 0) ? num83 : (num35 + double_2 * 0.9));
		if (!string.IsNullOrWhiteSpace(text4))
		{
			AddText(mongDonShopScene_0, x2, num165 + double_2 * 0.58, text4, double_2 * 1.0, "HT_Name");
		}
		if (!string.IsNullOrWhiteSpace(text5))
		{
			AddText(mongDonShopScene_0, x2, num165 - double_2 * 0.62, text5, double_2 * 0.88, "HT_text");
		}
		goto IL_1693;
		IL_1609:
		double x3 = num85;
		int justify = ((num84 != 0) ? 1 : 2);
		if (!string.IsNullOrWhiteSpace(text4))
		{
			AddText(mongDonShopScene_0, x3, num83 + double_2 * 0.58, text4, double_2 * 1.0, "HT_Name", justify);
		}
		if (!string.IsNullOrWhiteSpace(text5))
		{
			AddText(mongDonShopScene_0, x3, num83 - double_2 * 0.62, text5, double_2 * 0.88, "HT_text", justify);
		}
		goto IL_1693;
		IL_1d36:
		double x4 = num70;
		int justify2 = ((num69 != 0) ? 1 : 2);
		if (!string.IsNullOrWhiteSpace(text4))
		{
			AddText(mongDonShopScene_0, x4, (num40 + num41) * 0.5 + double_2 * 0.58, text4, double_2 * 1.0, "HT_Name", justify2);
		}
		if (!string.IsNullOrWhiteSpace(text5))
		{
			AddText(mongDonShopScene_0, x4, (num40 + num41) * 0.5 - double_2 * 0.62, text5, double_2 * 0.88, "HT_text", justify2);
		}
		for (int num166 = 0; num166 < list3.Count - 1; num166++)
		{
			double item13 = list3[num166].Item6;
			double item14 = list3[num166 + 1].Item5;
			if (!(item14 - item13 <= 20.0))
			{
				AddLine(mongDonShopScene_0, item13, num41, item14, num41, "HT_net thay", 1.5);
				AddLine(mongDonShopScene_0, item13, num40, item14, num40, "HT_net thay", 1.5);
			}
		}
		goto IL_1693;
		IL_03aa:
		num21 = 0.0;
		goto IL_03b3;
	}

	private static void bJrivPl6fT7(MongDonShopScene mongDonShopScene_0, MongDonFootingItem mongDonFootingItem_0, object object_1, double double_0, double double_1, int int_0, double double_2, double double_3, double double_4, double double_5, string string_0)
	{
		double num = Math.Max(150.0, mongDonFootingItem_0.ColumnWidthBc);
		double num2 = Math.Max(150.0, mongDonFootingItem_0.ColumnLengthHc);
		double num3 = Math.Max(0.0, mongDonFootingItem_0.NeckStepOffsetMm);
		double num4 = 25.0;
		double num5 = double_0 - num * 0.5;
		double num6 = double_0 + num * 0.5;
		double num7 = double_1 - num2 * 0.5;
		double num8 = double_1 + num2 * 0.5;
		double num9 = num5 - num3;
		double num10 = num6 + num3;
		double num11 = num7 - num3;
		double num12 = num8 + num3;
		if (num3 > 1.0)
		{
			gliivJ0E4Ol(mongDonShopScene_0, num9, num11, num10, num12, "HT_manh", 1.0);
		}
		gliivJ0E4Ol(mongDonShopScene_0, num5, num7, num6, num8, "HT_net thay", 1.8);
		double num13 = num5 + num4;
		double num14 = num6 - num4;
		double num15 = num7 + num4;
		double num16 = num8 - num4;
		v1iivvSxZbb(mongDonShopScene_0, num13, num15, num14, num16, int_0, bool_0: true);
		double num17 = 12.0;
		double num18 = num13 + num17;
		double num19 = num14 - num17;
		double double_6 = num15 + num17;
		double num20 = num16 - num17;
		jLDivQCM7i8(mongDonShopScene_0, num18, double_6, num19, num20, mongDonFootingItem_0.ColBarsCountB, mongDonFootingItem_0.ColBarsCountH, int_0);
		double num21 = num12 + 65.0;
		double num22 = num10 + 24.0;
		AddLeader(mongDonShopScene_0, new List<(double, double)>
		{
			(num18, num20),
			(num18, num21)
		});
		AddLeader(mongDonShopScene_0, new List<(double, double)>
		{
			(num19, num20),
			(num19, num21)
		});
		AddLine(mongDonShopScene_0, num18, num21, num22, num21, "HT_Link", 1.0);
		swIivIa1OJq(mongDonShopScene_0, num22, num21, bool_0: true, "3", mongDonFootingItem_0.ColBarSpec, double_4, double_2);
		double num23 = double_1 + num2 * 0.14;
		double double_7 = num9 - 24.0;
		thkivfWCRSr(mongDonShopScene_0, num13, num23, double_7, num23, bool_0: false, "4", mongDonFootingItem_0.ColStirrupSpec, double_4, double_2);
		double num24 = num11 - 150.0;
		jqrivhhAcaX(mongDonShopScene_0, new List<double> { num5, num6 }, num7, num24, string_0);
		double num25 = num10 + 150.0;
		bckivwLkpye(mongDonShopScene_0, new List<double> { num7, num8 }, num6, num25, string_0);
		double num26 = num25 + 160.0;
		double num27 = num24 - 160.0;
		rQBivRfenKD(mongDonShopScene_0, num9 - 50.0, double_1, num10 + 20.0, double_1);
		rQBivRfenKD(mongDonShopScene_0, num25 + 25.0, double_1, num26, double_1);
		HiNivylamJm(mongDonShopScene_0, num26 + 5.0 * double_5, double_1, mongDonFootingItem_0.GridYName, double_5, double_2);
		rQBivRfenKD(mongDonShopScene_0, double_0, num12 + 50.0, double_0, num11 - 20.0);
		rQBivRfenKD(mongDonShopScene_0, double_0, num24 - 25.0, double_0, num27);
		HiNivylamJm(mongDonShopScene_0, double_0, num27 - 5.0 * double_5, mongDonFootingItem_0.GridXName, double_5, double_2);
		double double_8 = num27 - 210.0;
		SW9ivBHTPMg(mongDonShopScene_0, double_0, double_8, "MẶT CẮT A-A", double_3, int_0);
	}

	public static DrawingScene ToDraftScene(MongDonShopScene src, int scale, double dx = 0.0, double dy = 0.0)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene drawingScene = new DrawingScene();
		if (src != null)
		{
			foreach (MongDonShopPrimitive primitive in src.Primitives)
			{
				if (!primitive.DraftSkip)
				{
					string layer = NUVivuBaulN(primitive.Layer);
					string text;
					if (primitive.IsCenterLine)
					{
						text = "CENTER";
					}
					else
					{
						text = (primitive.IsDashed ? "DASHED" : "SOLID");
					}
					switch (primitive.Kind)
					{
					case MongDonShopPrimKind.Leader:
						if (primitive.Points != null && primitive.Points.Count >= 2)
						{
							List<Point> list = ((IEnumerable<(double, double)>)primitive.Points).Select((Func<(double, double), Point>)(((double X, double Y) pt) =>
							{
								//IL_001a: Unknown result type (might be due to invalid IL or missing references)
								return new Point(pt.X + dx, pt.Y + dy);
							})).ToList();
							drawingScene.Leaders.Add(new SceneLeader
							{
								gY6smd5Z7uL = list,
								Layer = layer
							});
							Point val = list[0];
							double num2 = 0.75 * (double)scale;
							drawingScene.Lines.Add(new SceneLine
							{
								X1 = val.X - num2,
								Y1 = val.Y - num2,
								X2 = val.X + num2,
								Y2 = val.Y + num2,
								Layer = "HT_dim",
								Symbol = true
							});
						}
						break;
					case MongDonShopPrimKind.DimLinear:
					{
						bool flag;
						double num = ((flag = Math.Abs(primitive.Y1 - primitive.Y2) <= Math.Abs(primitive.X1 - primitive.X2)) ? Math.Abs(primitive.X2 - primitive.X1) : Math.Abs(primitive.Y2 - primitive.Y1));
						if (num >= 5.0)
						{
							drawingScene.Dims.Add(new SceneDimension
							{
								Orientation = ((!flag) ? "V" : "H"),
								X1 = primitive.X1 + dx,
								Y1 = primitive.Y1 + dy,
								X2 = primitive.X2 + dx,
								Y2 = primitive.Y2 + dy,
								N0AsmoeEyRh = ((!flag) ? (primitive.X3 + dx) : (primitive.Y3 + dy)),
								Text = ((!string.IsNullOrWhiteSpace(primitive.Text)) ? primitive.Text : $"{num:F0}"),
								Layer = "HT_dim"
							});
						}
						break;
					}
					case MongDonShopPrimKind.Polyline:
						if (primitive.Points != null && primitive.Points.Count >= 2)
						{
							ScenePolyline scenePolyline = new ScenePolyline
							{
								kjdsmf7ri0R = primitive.Closed,
								Layer = layer,
								JSxsmINC5fp = text,
								Fill = (primitive.FillColor ?? ""),
								Symbol = primitive.IsSymbol,
								gl8sm2foyLO = ((IEnumerable<(double, double)>)primitive.Points).Select((Func<(double, double), Point>)(((double X, double Y) pt) =>
								{
									//IL_001a: Unknown result type (might be due to invalid IL or missing references)
									return new Point(pt.X + dx, pt.Y + dy);
								})).ToList()
							};
							if (primitive.Bulges != null && primitive.Bulges.Count > 0)
							{
								foreach (var bulge in primitive.Bulges)
								{
									scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(bulge.Index, bulge.Bulge));
								}
							}
							drawingScene.Polys.Add(scenePolyline);
						}
						break;
					case MongDonShopPrimKind.Circle:
						if (primitive.Radius > 0.1)
						{
							drawingScene.Circles.Add(new SceneCircle
							{
								CX = primitive.X1 + dx,
								CY = primitive.Y1 + dy,
								R = primitive.Radius,
								Layer = layer,
								FYQsm1I9AK3 = text,
								Fill = (primitive.FillColor ?? ""),
								Symbol = primitive.IsSymbol
							});
						}
						break;
					case MongDonShopPrimKind.Line:
						drawingScene.Lines.Add(new SceneLine
						{
							X1 = primitive.X1 + dx,
							Y1 = primitive.Y1 + dy,
							X2 = primitive.X2 + dx,
							Y2 = primitive.Y2 + dy,
							Layer = layer,
							fswsmQdDQEI = text,
							Symbol = primitive.IsSymbol
						});
						break;
					case MongDonShopPrimKind.Hatch:
						if (primitive.Points != null && primitive.Points.Count >= 3)
						{
							string text2 = (primitive.HatchPattern ?? "").Trim().ToUpperInvariant();
							if (text2 == "ANSI31" || text2 == "ANSI37")
							{
								drawingScene.Polys.Add(new ScenePolyline
								{
									kjdsmf7ri0R = true,
									Layer = "HT_hatch",
									JSxsmINC5fp = "SOLID",
									Fill = "HATCH_BRICK",
									Symbol = true,
									gl8sm2foyLO = ((IEnumerable<(double, double)>)primitive.Points).Select((Func<(double, double), Point>)(((double X, double Y) pt) =>
									{
										//IL_001a: Unknown result type (might be due to invalid IL or missing references)
										return new Point(pt.X + dx, pt.Y + dy);
									})).ToList()
								});
							}
						}
						break;
					case MongDonShopPrimKind.Text:
						if (!string.IsNullOrWhiteSpace(primitive.Text))
						{
							drawingScene.Texts.Add(new SceneText
							{
								X = primitive.X1 + dx,
								Y = primitive.Y1 + dy,
								Text = primitive.Text,
								Height = Math.Max(1.4 * (double)scale, primitive.TextHeight),
								omusmaMeFcL = primitive.RotationDeg,
								Align = ((primitive.Justify == 1) ? "CENTER" : ((primitive.Justify != 2) ? "LEFT" : "RIGHT")),
								Layer = layer,
								Underline = primitive.Underline
							});
						}
						break;
					}
				}
			}
			return drawingScene;
		}
		return drawingScene;
	}

	private static void AddLine(MongDonShopScene scene, double x1, double y1, double x2, double y2, string layer, double thk = 1.2, bool isSymbol = false, bool cadSkip = false, bool draftSkip = false)
	{
		scene.Primitives.Add(new MongDonShopPrimitive
		{
			Kind = MongDonShopPrimKind.Line,
			X1 = x1,
			Y1 = y1,
			X2 = x2,
			Y2 = y2,
			Layer = layer,
			StrokeThickness = thk,
			IsSymbol = isSymbol,
			CadSkip = cadSkip,
			DraftSkip = draftSkip
		});
	}

	private static void rQBivRfenKD(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, double double_3)
	{
		mongDonShopScene_0.Primitives.Add(new MongDonShopPrimitive
		{
			Kind = MongDonShopPrimKind.Line,
			X1 = double_0,
			Y1 = double_1,
			X2 = double_2,
			Y2 = double_3,
			Layer = "HT_grid",
			IsCenterLine = true,
			StrokeThickness = 0.9,
			IsSymbol = false
		});
	}

	private static void gliivJ0E4Ol(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, double double_3, string string_0, double double_4 = 1.2)
	{
		AddLine(mongDonShopScene_0, double_0, double_1, double_2, double_1, string_0, double_4);
		AddLine(mongDonShopScene_0, double_2, double_1, double_2, double_3, string_0, double_4);
		AddLine(mongDonShopScene_0, double_2, double_3, double_0, double_3, string_0, double_4);
		AddLine(mongDonShopScene_0, double_0, double_3, double_0, double_1, string_0, double_4);
	}

	private static void aF6ivDqGNEU(MongDonShopScene mongDonShopScene_0, List<(double, double)> list_0, bool bool_0, string string_0, double double_0 = 1.2, bool bool_1 = false, bool bool_2 = false, bool bool_3 = false)
	{
		mongDonShopScene_0.Primitives.Add(new MongDonShopPrimitive
		{
			Kind = MongDonShopPrimKind.Polyline,
			Points = list_0,
			Closed = bool_0,
			Layer = string_0,
			StrokeThickness = double_0,
			IsSymbol = bool_1,
			CadSkip = bool_2,
			DraftSkip = bool_3
		});
	}

	private static void AddCircle(MongDonShopScene scene, double cx, double cy, double r, string layer, string fill = "", bool isSymbol = true, bool cadSkip = false)
	{
		scene.Primitives.Add(new MongDonShopPrimitive
		{
			Kind = MongDonShopPrimKind.Circle,
			X1 = cx,
			Y1 = cy,
			Radius = r,
			Layer = layer,
			FillColor = fill,
			IsSymbol = isSymbol,
			CadSkip = cadSkip
		});
	}

	private static void iasivbRSIwS(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, int int_0)
	{
		double num = Math.Max(0.4, (double)int_0 / 25.0);
		double blockScale = 15.0 * num;
		double r = 8.5 * num;
		mongDonShopScene_0.Primitives.Add(new MongDonShopPrimitive
		{
			Kind = MongDonShopPrimKind.Block,
			BlockName = "HT_block_THEP",
			X1 = double_0,
			Y1 = double_1,
			BlockScale = blockScale,
			Layer = "HT_thep chu",
			IsSymbol = true
		});
		AddCircle(mongDonShopScene_0, double_0, double_1, r, "HT_thep chu", "#FF3B30", isSymbol: true, cadSkip: true);
	}

	private static void v1iivvSxZbb(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, double double_3, int int_0, bool bool_0)
	{
		double num = Math.Max(0.4, (double)int_0 / 25.0);
		double num2 = Math.Min(15.0 * num, Math.Min(double_2 - double_0, double_3 - double_1) * 0.16);
		double item = 0.41421356;
		MongDonShopPrimitive item2 = new MongDonShopPrimitive
		{
			Kind = MongDonShopPrimKind.Polyline,
			Closed = true,
			Layer = "HT_thep dai",
			StrokeThickness = 1.3,
			IsSymbol = true,
			Points = new List<(double, double)>
			{
				(double_0 + num2, double_1),
				(double_2 - num2, double_1),
				(double_2, double_1 + num2),
				(double_2, double_3 - num2),
				(double_2 - num2, double_3),
				(double_0 + num2, double_3),
				(double_0, double_3 - num2),
				(double_0, double_1 + num2)
			},
			Bulges = new List<(int, double)>
			{
				(1, item),
				(3, item),
				(5, item),
				(7, item)
			}
		};
		mongDonShopScene_0.Primitives.Add(item2);
		if (bool_0)
		{
			double num3 = Math.Min(32.0 * num, (double_2 - double_0) * 0.22);
			AddLine(mongDonShopScene_0, double_2 - num2, double_3, double_2 - num2 - num3, double_3 - num3, "HT_thep dai", 1.2, isSymbol: true);
			AddLine(mongDonShopScene_0, double_2, double_3 - num2, double_2 - num3, double_3 - num2 - num3, "HT_thep dai", 1.2, isSymbol: true);
		}
	}

	private static void AddText(MongDonShopScene scene, double x, double y, string text, double height, string layer, int justify = 1, double rotDeg = 0.0, bool underline = false)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			scene.Primitives.Add(new MongDonShopPrimitive
			{
				Kind = MongDonShopPrimKind.Text,
				X1 = x,
				Y1 = y,
				Text = text,
				TextHeight = height,
				Layer = layer,
				Justify = justify,
				RotationDeg = rotDeg,
				Underline = underline
			});
		}
	}

	private static void SW9ivBHTPMg(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, string string_0, double double_2, int int_0, string string_1 = null)
	{
		AddText(mongDonShopScene_0, double_0, double_1, string_0, double_2, "HT_Name", 1, 0.0, underline: true);
		double height = double_2 * 0.64;
		string text = (string.IsNullOrWhiteSpace(string_1) ? $"TL 1:{int_0}" : $"{string_1} - TL 1:{int_0}");
		AddText(mongDonShopScene_0, double_0, double_1 - double_2 * 1.22, text, height, "HT_text");
	}

	private static void AddLeader(MongDonShopScene scene, List<(double X, double Y)> pts, string layer = "HT_Link")
	{
		scene.Primitives.Add(new MongDonShopPrimitive
		{
			Kind = MongDonShopPrimKind.Leader,
			Points = pts,
			Layer = layer,
			IsSymbol = true
		});
	}

	private static void MEiivGsLaAE(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, string string_0, string string_1 = "")
	{
		mongDonShopScene_0.Primitives.Add(new MongDonShopPrimitive
		{
			Kind = MongDonShopPrimKind.DimLinear,
			X1 = double_0,
			Y1 = double_1,
			X2 = double_2,
			Y2 = double_3,
			X3 = double_4,
			Y3 = double_5,
			DimStyle = string_0,
			Text = string_1,
			Layer = "HT_dim"
		});
	}

	private static void jqrivhhAcaX(MongDonShopScene mongDonShopScene_0, List<double> list_0, double double_0, double double_1, string string_0)
	{
		if (list_0 == null || list_0.Count < 2)
		{
			return;
		}
		List<double> list = list_0.OrderBy((double v) => v).ToList();
		for (int num = 0; num < list.Count - 1; num++)
		{
			double num2 = list[num];
			double num3 = list[num + 1];
			double num4 = Math.Abs(num3 - num2);
			if (num4 >= 5.0)
			{
				MEiivGsLaAE(mongDonShopScene_0, num2, double_0, num3, double_0, (num2 + num3) * 0.5, double_1, string_0, $"{num4:F0}");
			}
		}
	}

	private static void bckivwLkpye(MongDonShopScene mongDonShopScene_0, List<double> list_0, double double_0, double double_1, string string_0)
	{
		if (list_0 == null || list_0.Count < 2)
		{
			return;
		}
		List<double> list = list_0.OrderBy((double v) => v).ToList();
		for (int num = 0; num < list.Count - 1; num++)
		{
			double num2 = list[num];
			double num3 = list[num + 1];
			double num4 = Math.Abs(num3 - num2);
			if (num4 >= 5.0)
			{
				MEiivGsLaAE(mongDonShopScene_0, double_0, num2, double_0, num3, double_1, (num2 + num3) * 0.5, string_0, $"{num4:F0}");
			}
		}
	}

	private static void jLDivQCM7i8(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, double double_3, int int_0, int int_1, int int_2)
	{
		int num = Math.Max(2, int_0);
		int num2 = Math.Max(2, int_1);
		for (int i = 0; i < num; i++)
		{
			double double_4 = double_0 + (double_2 - double_0) * (double)i / ((double)num - 1.0);
			iasivbRSIwS(mongDonShopScene_0, double_4, double_1, int_2);
			iasivbRSIwS(mongDonShopScene_0, double_4, double_3, int_2);
		}
		for (int j = 1; j < num2 - 1; j++)
		{
			double double_5 = double_1 + (double_3 - double_1) * (double)j / ((double)num2 - 1.0);
			iasivbRSIwS(mongDonShopScene_0, double_0, double_5, int_2);
			iasivbRSIwS(mongDonShopScene_0, double_2, double_5, int_2);
		}
	}

	private static void uXeiv6XiWeA(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, int int_0)
	{
		double num = Math.Min(double_0, double_2);
		double num2 = Math.Max(double_0, double_2);
		double num3 = Math.Min(double_1, double_3);
		double num4 = Math.Max(double_1, double_3);
		double_4 = Math.Max(15.0, double_4);
		mongDonShopScene_0.Primitives.Add(new MongDonShopPrimitive
		{
			Kind = MongDonShopPrimKind.Hatch,
			Layer = "HT_hatch",
			HatchPattern = "ANSI31",
			HatchScale = 18.0 * ((double)int_0 / 25.0),
			Points = new List<(double, double)>
			{
				(num, num3),
				(num2, num3),
				(num2, num4),
				(num, num4)
			},
			IsSymbol = true
		});
		for (double num5 = num3 - num2 + double_4 * 0.5; num5 < num4 - num; num5 += double_4)
		{
			double num6 = Math.Max(num, num3 - num5);
			double num7 = Math.Min(num2, num4 - num5);
			if (num7 - num6 >= 4.0)
			{
				AddLine(mongDonShopScene_0, num6, num6 + num5, num7, num7 + num5, "HT_hatch", 0.7, isSymbol: true, cadSkip: true, draftSkip: true);
			}
		}
	}

	private static void fr7ivr0FQBp(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, double double_3, int int_0)
	{
		double num = Math.Min(double_0, double_2);
		double num2 = Math.Max(double_0, double_2);
		double num3 = Math.Min(double_1, double_3);
		double num4 = Math.Max(double_1, double_3);
		double num5 = num2 - num;
		double num6 = num4 - num3;
		if (!(num5 >= 10.0) || !(num6 >= 10.0))
		{
			return;
		}
		mongDonShopScene_0.Primitives.Add(new MongDonShopPrimitive
		{
			Kind = MongDonShopPrimKind.Hatch,
			Layer = "HT_hatch",
			HatchPattern = "AR-CONC",
			HatchScale = Math.Max(0.4, 1.5 * ((double)int_0 / 25.0)),
			Points = new List<(double, double)>
			{
				(num, num3),
				(num2, num3),
				(num2, num4),
				(num, num4)
			},
			IsSymbol = true
		});
		bool flag = num5 >= num6;
		double num7 = 85.0;
		double num8 = (flag ? num5 : num6);
		int num9 = Math.Max(2, (int)Math.Floor((num8 - 30.0) / num7));
		double num10 = (num8 - 30.0) / (double)num9;
		for (int i = 0; i <= num9; i++)
		{
			double num11 = 18.0 + (double)i * num10;
			double num12 = ((i % 2 == 0) ? (-0.14) : 0.14) * ((!flag) ? num5 : num6);
			double val = (flag ? (num + num11) : (num + num5 * 0.5 + num12));
			double val2 = (flag ? (num3 + num6 * 0.5 + num12) : (num3 + num11));
			val = Math.Max(num + 16.0, Math.Min(num2 - 16.0, val));
			val2 = Math.Max(num3 + 16.0, Math.Min(num4 - 16.0, val2));
			double num13 = 14.0;
			if (i % 2 == 0)
			{
				aF6ivDqGNEU(mongDonShopScene_0, new List<(double, double)>
				{
					(val - num13, val2 - num13 * 0.55),
					(val + num13 * 0.95, val2 - num13 * 0.15),
					(val - num13 * 0.15, val2 + num13 * 0.85)
				}, bool_0: true, "HT_hatch", 0.65, bool_1: true, bool_2: true, bool_3: true);
			}
			else
			{
				aF6ivDqGNEU(mongDonShopScene_0, new List<(double, double)>
				{
					(val - num13 * 0.85, val2 + num13 * 0.55),
					(val + num13, val2 + num13 * 0.2),
					(val + num13 * 0.1, val2 - num13 * 0.85)
				}, bool_0: true, "HT_hatch", 0.65, bool_1: true, bool_2: true, bool_3: true);
			}
			double num14 = Math.Max(num + 8.0, Math.Min(num2 - 8.0, val + (flag ? 26.0 : 12.0)));
			double num15 = Math.Max(num3 + 8.0, Math.Min(num4 - 8.0, val2 + ((!flag) ? 24.0 : 10.0)));
			AddLine(mongDonShopScene_0, num14, num15, num14 + 3.5, num15 + 2.0, "HT_hatch", 0.8, isSymbol: true, cadSkip: true, draftSkip: true);
			double num16 = Math.Max(num + 8.0, Math.Min(num2 - 8.0, val - (flag ? 22.0 : 14.0)));
			double num17 = Math.Max(num3 + 8.0, Math.Min(num4 - 8.0, val2 - ((!flag) ? 22.0 : 12.0)));
			AddLine(mongDonShopScene_0, num16, num17, num16 + 3.5, num17 - 2.0, "HT_hatch", 0.8, isSymbol: true, cadSkip: true, draftSkip: true);
		}
	}

	private static void cPRivX2wEZS(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2)
	{
		double num = 160.0;
		double num2 = 42.0;
		for (double num3 = double_0; !(num3 > double_1 - 60.0); num3 += num)
		{
			for (int i = 0; i < 3; i++)
			{
				double num4 = num3 + (double)i * 18.0;
				AddLine(mongDonShopScene_0, num4, double_2, num4 - num2 * 0.7, double_2 - num2, "HT_hatch", 0.75, isSymbol: true);
			}
			for (int j = 0; j < 3; j++)
			{
				double num5 = num3 + 36.0 + (double)j * 14.0;
				AddLine(mongDonShopScene_0, num5 - num2 * 0.4, double_2 - num2 + (double)j * 8.0, num5 + num2 * 0.4, double_2 - (double)j * 8.0, "HT_hatch", 0.75, isSymbol: true);
			}
		}
	}

	private static void dXLiv0TK1Gl(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, double double_3)
	{
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 10.0)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = 0.0 - num5;
			double num7 = num4;
			double num8 = (double_0 + double_2) * 0.5;
			double num9 = (double_1 + double_3) * 0.5;
			double num10 = Math.Min(32.0, num3 * 0.14);
			double num11 = 38.0;
			aF6ivDqGNEU(mongDonShopScene_0, new List<(double, double)>
			{
				(double_0, double_1),
				(num8 - num4 * num10, num9 - num5 * num10),
				(num8 - num4 * num10 * 0.35 + num6 * num11, num9 - num5 * num10 * 0.35 + num7 * num11),
				(num8 + num4 * num10 * 0.35 - num6 * num11, num9 + num5 * num10 * 0.35 - num7 * num11),
				(num8 + num4 * num10, num9 + num5 * num10),
				(double_2, double_3)
			}, bool_0: false, "HT_manh", 1.0, bool_1: true);
		}
	}

	private static double CFoiv2VdnAm(string string_0, double double_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return 120.0;
		}
		double num = 0.0;
		foreach (char c in string_0)
		{
			switch (c)
			{
			case '(':
			case ')':
			case '1':
			case 'I':
			case 'i':
			case 'l':
			case 't':
				num += 0.38;
				break;
			case 'M':
			case 'W':
			case 'Ø':
			case 'Φ':
				num += 0.68;
				break;
			default:
				num = ((!char.IsUpper(c)) ? (num + 0.52) : (num + 0.6));
				break;
			case ' ':
				num += 0.28;
				break;
			}
		}
		return Math.Max(115.0, num * double_0 * 1.02 + 22.0);
	}

	private static void thkivfWCRSr(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, double double_3, bool bool_0, string string_0, string string_1, double double_4, double double_5)
	{
		double num = (bool_0 ? 1.0 : (-1.0));
		double num2 = CFoiv2VdnAm(string_1, double_5);
		double num3 = double_2 + num * num2;
		List<(double, double)> list = new List<(double, double)> { (double_0, double_1) };
		if (!(Math.Abs(double_0 - double_2) <= 1.0) && Math.Abs(double_1 - double_3) > 1.0)
		{
			list.Add((double_0, double_3));
		}
		if (!(Math.Abs(list.Last().Item1 - double_2) <= 1.0) || Math.Abs(list.Last().Item2 - double_3) > 1.0)
		{
			list.Add((double_2, double_3));
		}
		list.Add((num3, double_3));
		AddLeader(mongDonShopScene_0, list);
		double num4 = 2.6 * double_4;
		double num5 = num3 + num * num4;
		AddCircle(mongDonShopScene_0, num5, double_3, num4, "HT_text");
		AddText(mongDonShopScene_0, num5, double_3, string_0, double_5 * 0.95, "HT_Name");
		AddText(mongDonShopScene_0, (double_2 + num3) * 0.5, double_3 + double_5 * 0.72, string_1, double_5 * 0.92, "HT_text");
	}

	private static void swIivIa1OJq(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, bool bool_0, string string_0, string string_1, double double_2, double double_3, double? nullable_0 = null)
	{
		double num = ((!bool_0) ? (-1.0) : 1.0);
		double num2 = ((nullable_0.HasValue && !(nullable_0.Value <= 50.0)) ? nullable_0.Value : CFoiv2VdnAm(string_1, double_3));
		double num3 = double_0 + num * num2;
		AddLine(mongDonShopScene_0, double_0, double_1, num3, double_1, "HT_Link", 1.0, isSymbol: true);
		double num4 = 2.6 * double_2;
		double num5 = num3 + num * num4;
		AddCircle(mongDonShopScene_0, num5, double_1, num4, "HT_text");
		AddText(mongDonShopScene_0, num5, double_1, string_0, double_3 * 0.95, "HT_Name");
		AddText(mongDonShopScene_0, (double_0 + num3) * 0.5, double_1 + double_3 * 0.72, string_1, double_3 * 0.92, "HT_text");
	}

	private static void HiNivylamJm(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, string string_0, double double_2, double double_3)
	{
		double r = 5.0 * double_2;
		AddCircle(mongDonShopScene_0, double_0, double_1, r, "HT_grid");
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			AddText(mongDonShopScene_0, double_0, double_1, string_0, double_3 * 1.05, "HT_Name");
		}
	}

	private static void bZRivSobj9x(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, string string_0, string string_1, double double_3, double double_4, double double_5 = 0.0, bool bool_0 = false)
	{
		AddLine(mongDonShopScene_0, double_0 + 25.0, double_2, double_1 + 40.0, double_2, "HT_manh", 0.75, isSymbol: true);
		double num = 38.0;
		double num2 = 30.0;
		double num3 = double_2 + num + Math.Max(0.0, double_5);
		string text = ((bool_0 && !string.IsNullOrWhiteSpace(string_1)) ? (string_0 + "  (" + string_1 + ")") : string_0);
		double x = double_1 + ((bool_0 && !string.IsNullOrWhiteSpace(string_1)) ? Math.Max(260.0, (double)text.Length * double_4 * 0.72) : 240.0);
		aF6ivDqGNEU(mongDonShopScene_0, new List<(double, double)>
		{
			(double_1, double_2),
			(double_1 - num2 * 0.5, double_2 + num),
			(double_1 + num2 * 0.5, double_2 + num)
		}, bool_0: true, "HT_dim", 1.0, bool_1: true);
		if (!(double_5 <= 1.0))
		{
			AddLine(mongDonShopScene_0, double_1 - num2 * 0.5, double_2 + num, double_1 - num2 * 0.5, num3, "HT_dim", 1.0, isSymbol: true);
		}
		AddLine(mongDonShopScene_0, double_1 - num2 * 0.5, num3, x, num3, "HT_dim", 1.0, isSymbol: true);
		AddText(mongDonShopScene_0, double_1 + num2 * 0.7, num3 + double_4 * 0.68, text, double_4 * 0.92, "HT_text", 0);
		if (!bool_0 && !string.IsNullOrWhiteSpace(string_1))
		{
			AddText(mongDonShopScene_0, double_1 + num2 * 0.7, double_2 - double_4 * 0.85, string_1, double_4 * 0.82, "HT_text", 0);
		}
	}

	private static void uN7ivWD4ZlD(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, bool bool_0, string string_0, int int_0, double double_3, bool bool_1 = false)
	{
		double num = ((!bool_0) ? (-1.0) : 1.0);
		double num2 = 4.2 * (double)int_0;
		double num3 = 1.3 * (double)int_0;
		double num4 = 2.8 * (double)int_0;
		AddLine(mongDonShopScene_0, double_0 - num4, double_2, double_0 + num4 * 0.4, double_2, "HT_net thay", 2.2, isSymbol: true);
		AddLine(mongDonShopScene_0, double_0, double_2, double_0, double_2 + num * num2, "HT_net thay", 1.3, isSymbol: true);
		AddLine(mongDonShopScene_0, double_0, double_2 + num * num2, double_0 - num3 * 0.55, double_2 + num * (num2 - num3), "HT_net thay", 1.3, isSymbol: true);
		AddLine(mongDonShopScene_0, double_0, double_2 + num * num2, double_0 + num3 * 0.55, double_2 + num * (num2 - num3), "HT_net thay", 1.3, isSymbol: true);
		AddText(mongDonShopScene_0, double_0 - num4 * 0.65, double_2 + num * num2 * 0.55, string_0, double_3 * 1.15, "HT_Name");
		AddLine(mongDonShopScene_0, double_1 - num4 * 0.4, double_2, double_1 + num4, double_2, "HT_net thay", 2.2, isSymbol: true);
		AddLine(mongDonShopScene_0, double_1, double_2, double_1, double_2 + num * num2, "HT_net thay", 1.3, isSymbol: true);
		AddLine(mongDonShopScene_0, double_1, double_2 + num * num2, double_1 - num3 * 0.55, double_2 + num * (num2 - num3), "HT_net thay", 1.3, isSymbol: true);
		AddLine(mongDonShopScene_0, double_1, double_2 + num * num2, double_1 + num3 * 0.55, double_2 + num * (num2 - num3), "HT_net thay", 1.3, isSymbol: true);
		AddText(mongDonShopScene_0, double_1 + num4 * 0.65, double_2 + num * num2 * 0.55, string_0, double_3 * 1.15, "HT_Name");
		if (bool_1)
		{
			mongDonShopScene_0.Primitives.Add(new MongDonShopPrimitive
			{
				Kind = MongDonShopPrimKind.Line,
				X1 = double_0,
				Y1 = double_2,
				X2 = double_1,
				Y2 = double_2,
				Layer = "HT_grid",
				IsCenterLine = true,
				StrokeThickness = 0.85,
				IsSymbol = true
			});
		}
	}

	private static void JL7iv8GKXNd(MongDonShopScene mongDonShopScene_0, double double_0, double double_1, double double_2, bool bool_0, string string_0, int int_0, double double_3, bool bool_1 = false)
	{
		double num = (bool_0 ? (-1.0) : 1.0);
		double num2 = 4.2 * (double)int_0;
		double num3 = 1.3 * (double)int_0;
		double num4 = 2.8 * (double)int_0;
		AddLine(mongDonShopScene_0, double_0, double_1 - num4, double_0, double_1 + num4 * 0.4, "HT_net thay", 2.2, isSymbol: true);
		AddLine(mongDonShopScene_0, double_0, double_1, double_0 + num * num2, double_1, "HT_net thay", 1.3, isSymbol: true);
		AddLine(mongDonShopScene_0, double_0 + num * num2, double_1, double_0 + num * (num2 - num3), double_1 - num3 * 0.55, "HT_net thay", 1.3, isSymbol: true);
		AddLine(mongDonShopScene_0, double_0 + num * num2, double_1, double_0 + num * (num2 - num3), double_1 + num3 * 0.55, "HT_net thay", 1.3, isSymbol: true);
		AddText(mongDonShopScene_0, double_0 + num * num2 * 0.55, double_1 - num4 * 0.65, string_0, double_3 * 1.15, "HT_Name");
		AddLine(mongDonShopScene_0, double_0, double_2 - num4 * 0.4, double_0, double_2 + num4, "HT_net thay", 2.2, isSymbol: true);
		AddLine(mongDonShopScene_0, double_0, double_2, double_0 + num * num2, double_2, "HT_net thay", 1.3, isSymbol: true);
		AddLine(mongDonShopScene_0, double_0 + num * num2, double_2, double_0 + num * (num2 - num3), double_2 - num3 * 0.55, "HT_net thay", 1.3, isSymbol: true);
		AddLine(mongDonShopScene_0, double_0 + num * num2, double_2, double_0 + num * (num2 - num3), double_2 + num3 * 0.55, "HT_net thay", 1.3, isSymbol: true);
		AddText(mongDonShopScene_0, double_0 + num * num2 * 0.55, double_2 + num4 * 0.65, string_0, double_3 * 1.15, "HT_Name");
		if (bool_1)
		{
			mongDonShopScene_0.Primitives.Add(new MongDonShopPrimitive
			{
				Kind = MongDonShopPrimKind.Line,
				X1 = double_0,
				Y1 = double_1,
				X2 = double_0,
				Y2 = double_2,
				Layer = "HT_grid",
				IsCenterLine = true,
				StrokeThickness = 0.85,
				IsSymbol = true
			});
		}
	}

	private static List<double> UhXiv5DbkKA(IEnumerable<double> ienumerable_0, double double_0)
	{
		List<double> list = new List<double>();
		if (ienumerable_0 != null)
		{
			foreach (double item in ienumerable_0.OrderBy((double v) => v).ToList())
			{
				if (!double.IsNaN(item) && !double.IsInfinity(item) && (list.Count == 0 || item - list[list.Count - 1] > double_0))
				{
					list.Add(item);
				}
			}
			return list;
		}
		return list;
	}

	private static string NUVivuBaulN(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "HT_net thay";
		}
		string text = string_0.Trim();
		if (!text.Equals("TEXT", StringComparison.OrdinalIgnoreCase))
		{
			if (!text.Equals("NAME", StringComparison.OrdinalIgnoreCase))
			{
				if (text.Equals("NETMANH", StringComparison.OrdinalIgnoreCase) || text.Equals("MANH", StringComparison.OrdinalIgnoreCase) || text.Equals("HT_MANH", StringComparison.OrdinalIgnoreCase) || text.Equals("HT_NET MANH", StringComparison.OrdinalIgnoreCase))
				{
					return "HT_net manh";
				}
				if (text.Equals("THEP", StringComparison.OrdinalIgnoreCase))
				{
					return "HT_thep chu";
				}
				if (!text.Equals("KHUNG", StringComparison.OrdinalIgnoreCase))
				{
					if (!text.Equals("DIM", StringComparison.OrdinalIgnoreCase))
					{
						if (!text.Equals("HATCH", StringComparison.OrdinalIgnoreCase))
						{
							return text;
						}
						return "HT_hatch";
					}
					return "HT_dim";
				}
				return "HT_net khung";
			}
			return "HT_Name";
		}
		return "HT_text";
	}

	internal static bool NGI677QnZxlZ7SSYBMkv()
	{
		return b0iJchQn3OTGxfmscysy == null;
	}
}

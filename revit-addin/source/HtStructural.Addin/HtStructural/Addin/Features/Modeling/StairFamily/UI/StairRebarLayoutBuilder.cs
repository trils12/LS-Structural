using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal static class StairRebarLayoutBuilder
{
	private static object tKBqsGrHExwENnqRphZ6;

	public static StairFlightStations gAncaHi6UZZ(StairSectionData stairSectionData_0)
	{
		StairFlightStations stairFlightStations2 = new StairFlightStations();
		double num = ((!stairSectionData_0.IsZigzag) ? Math.Max(80.0, stairSectionData_0.WaistThicknessMm) : Math.Max(80.0, stairSectionData_0.ZigzagThicknessMm));
		double num2 = Math.Max(80.0, stairSectionData_0.BotLandingThicknessMm);
		double num3 = Math.Max(18.0, stairSectionData_0.MortarThicknessMm + stairSectionData_0.TreadFinishMm);
		double num4 = Math.Max(12.0, (stairSectionData_0.NosingLengthMm <= 0.5) ? 18.0 : stairSectionData_0.NosingLengthMm);
		int num5 = Math.Max(1, stairSectionData_0.RiserCount);
		bool topStepAtFloorLevel = stairSectionData_0.TopStepAtFloorLevel;
		int val;
		if (stairSectionData_0.TreadCount > 0)
		{
			val = stairSectionData_0.TreadCount;
		}
		else
		{
			val = ((!topStepAtFloorLevel) ? (num5 - 1) : num5);
		}
		int num6 = Math.Max(1, val);
		double num7 = Math.Max(150.0, stairSectionData_0.TreadMm);
		double num8 = Math.Max(100.0, stairSectionData_0.ActualRiserMm);
		double num9 = (double)num6 * num7;
		double num10 = (double)num5 * num8;
		double num11 = Math.Max(0.0, stairSectionData_0.BotLandingLengthMm);
		double num12 = Math.Max(0.0, stairSectionData_0.TopLandingLengthMm);
		double num13 = (stairSectionData_0.BotHasBeam ? Math.Max(0.0, stairSectionData_0.BotBeamWidthMm) : 0.0);
		double num14 = ((num13 <= 10.0) ? num2 : Math.Max(num + 80.0, stairSectionData_0.BotBeamHeightMm));
		double num15 = ((!stairSectionData_0.TopHasBeam) ? 0.0 : Math.Max(0.0, stairSectionData_0.TopBeamWidthMm));
		double num16 = ((num15 <= 10.0) ? num2 : Math.Max(num2 + 80.0, stairSectionData_0.TopBeamHeightMm));
		double num17 = 0.0;
		double num18;
		if (num11 <= 20.0)
		{
			num18 = num13;
		}
		else
		{
			num18 = ((num13 <= 10.0) ? 0.0 : Math.Min(num13, Math.Max(0.0, num11 - 100.0)));
		}
		double num19 = ((num11 <= 20.0) ? num18 : num11);
		double num20 = num19 + num9;
		double num21 = ((num12 <= 20.0) ? (num20 + num15) : (num20 + num12));
		double num22;
		if (num12 <= 20.0)
		{
			num22 = num20;
		}
		else
		{
			num22 = ((num15 <= 10.0) ? num21 : (num21 - Math.Min(num15, Math.Max(0.0, num12 - 100.0))));
		}
		double num23 = (double)num6 * num8;
		double num24 = num23 / Math.Max(1.0, num9);
		double num25 = 1.0 / Math.Sqrt(1.0 + num24 * num24);
		double sinA = num24 * num25;
		double num26 = num / num25;
		double num27 = num19 + (0.0 - num2 + num26) / num24;
		double num28 = num19 + (num10 - num2 + num26) / num24;
		bool flag = stairSectionData_0.HasWinderBot && !(num11 <= 20.0) && !stairSectionData_0.IsZigzag;
		bool flag2 = stairSectionData_0.HasWinderTop && num12 > 20.0 && !stairSectionData_0.IsZigzag;
		int num29 = Math.Max(2, stairSectionData_0.WinderStepsCount);
		int num30 = (flag ? (num29 - 1) : 0);
		double num31;
		if (flag)
		{
			num31 = ((!(stairSectionData_0.WinderDropBotMm <= 1.0)) ? stairSectionData_0.WinderDropBotMm : ((double)num30 * num8));
		}
		else
		{
			num31 = 0.0;
		}
		int num32 = (flag2 ? (num29 - 1) : 0);
		double num33;
		if (flag2)
		{
			num33 = ((stairSectionData_0.WinderRiseTopMm <= 1.0) ? ((double)num32 * num8) : stairSectionData_0.WinderRiseTopMm);
		}
		else
		{
			num33 = 0.0;
		}
		double num34 = Math.Max(num19 + num, num27);
		stairFlightStations2.U0 = num17;
		stairFlightStations2.UBotBeamIn = num18;
		stairFlightStations2.UKneeBot = num19;
		stairFlightStations2.UKneeTop = num20;
		stairFlightStations2.UTopBeamIn = num22;
		stairFlightStations2.UEnd = num21;
		stairFlightStations2.TotalLen = num21;
		stairFlightStations2.USoffitBot = num27;
		stairFlightStations2.USoffitTop = num28;
		stairFlightStations2.UVStepOut = num34;
		stairFlightStations2.Rise = num10;
		stairFlightStations2.ZTopFlight = num23;
		stairFlightStations2.Hs = num;
		stairFlightStations2.HLd = num2;
		stairFlightStations2.BhBot = num14;
		stairFlightStations2.BhTop = num16;
		stairFlightStations2.DwBotMm = num31;
		stairFlightStations2.DwTopMm = num33;
		stairFlightStations2.Slope = num24;
		stairFlightStations2.CosA = num25;
		stairFlightStations2.SinA = sinA;
		stairFlightStations2.HsVert = num26;
		stairFlightStations2.HasWinderBot = flag;
		stairFlightStations2.HasWinderTop = flag2;
		if (stairSectionData_0.IsZigzag)
		{
			List<StairPlanPoint> list = new List<StairPlanPoint>
			{
				new StairPlanPoint(num17, 0.0),
				new StairPlanPoint(num19, 0.0)
			};
			for (int i = 0; i < num6; i++)
			{
				double x = num19 + (double)i * num7;
				double x2 = num19 + (double)(i + 1) * num7;
				double y = (double)(i + 1) * num8;
				list.Add(new StairPlanPoint(x, y));
				list.Add(new StairPlanPoint(x2, y));
			}
			list.Add(new StairPlanPoint(num20, num10));
			list.Add(new StairPlanPoint(num21, num10));
			List<StairPlanPoint> list2 = new List<StairPlanPoint>
			{
				new StairPlanPoint(num21, num10 - num16),
				new StairPlanPoint(num22, num10 - num16),
				new StairPlanPoint(num22, num10 - num2),
				new StairPlanPoint(num20 + num, num10 - num2)
			};
			for (int num35 = num6 - 1; num35 >= 0; num35--)
			{
				double num36 = num19 + (double)num35 * num7;
				double num37 = num19 + (double)(num35 + 1) * num7;
				double num38 = (double)(num35 + 1) * num8;
				list2.Add(new StairPlanPoint(num37 + num, num38 - num));
				list2.Add(new StairPlanPoint(num36 + num, num38 - num));
			}
			list2.Add(new StairPlanPoint(num19 + num, 0.0 - num2));
			list2.Add(new StairPlanPoint(num18, 0.0 - num2));
			list2.Add(new StairPlanPoint(num18, 0.0 - num14));
			list2.Add(new StairPlanPoint(num17, 0.0 - num14));
			stairFlightStations2.ConcreteOutline.AddRange(list);
			stairFlightStations2.ConcreteOutline.AddRange(list2);
		}
		else
		{
			List<StairPlanPoint> list3 = new List<StairPlanPoint>();
			if (num11 <= 20.0)
			{
				double y2 = stairFlightStations2.t56cg6EbxgS(num18);
				list3.Add(new StairPlanPoint(num17, 0.0 - num14));
				list3.Add(new StairPlanPoint(num18, 0.0 - num14));
				list3.Add(new StairPlanPoint(num18, y2));
			}
			else if (flag)
			{
				double y3 = stairFlightStations2.t56cg6EbxgS(num34);
				if (stairSectionData_0.BotHasBeam && num13 > 10.0)
				{
					list3.Add(new StairPlanPoint(num17, 0.0 - num31 - num14));
					list3.Add(new StairPlanPoint(num18, 0.0 - num31 - num14));
					list3.Add(new StairPlanPoint(num18, 0.0 - num31 - num2));
					list3.Add(new StairPlanPoint(num34, 0.0 - num31 - num2));
					list3.Add(new StairPlanPoint(num34, y3));
				}
				else
				{
					list3.Add(new StairPlanPoint(num17, 0.0 - num31 - num2));
					list3.Add(new StairPlanPoint(num34, 0.0 - num31 - num2));
					list3.Add(new StairPlanPoint(num34, y3));
				}
			}
			else if (!stairSectionData_0.BotHasBeam || !(num13 > 10.0))
			{
				list3.Add(new StairPlanPoint(num17, 0.0 - num2));
				list3.Add(new StairPlanPoint(num27, 0.0 - num2));
			}
			else
			{
				list3.Add(new StairPlanPoint(num17, 0.0 - num14));
				list3.Add(new StairPlanPoint(num18, 0.0 - num14));
				list3.Add(new StairPlanPoint(num18, 0.0 - num2));
				list3.Add(new StairPlanPoint(num27, 0.0 - num2));
			}
			if (num12 <= 20.0)
			{
				double num39 = stairFlightStations2.t56cg6EbxgS(num22);
				double y4 = Math.Min(num10 - num16, num39 - 25.0);
				list3.Add(new StairPlanPoint(num22, num39));
				list3.Add(new StairPlanPoint(num22, y4));
				list3.Add(new StairPlanPoint(num21, y4));
				list3.Add(new StairPlanPoint(num21, num10));
				list3.Add(new StairPlanPoint(num20, num10));
			}
			else
			{
				list3.Add(new StairPlanPoint(num28, num10 - num2));
				if (!stairSectionData_0.TopHasBeam || num15 <= 10.0)
				{
					list3.Add(new StairPlanPoint(num21, num10 - num2));
					list3.Add(new StairPlanPoint(num21, num10));
					list3.Add(new StairPlanPoint(num20, num10));
				}
				else
				{
					list3.Add(new StairPlanPoint(num22, num10 - num2));
					list3.Add(new StairPlanPoint(num22, num10 - num16));
					list3.Add(new StairPlanPoint(num21, num10 - num16));
					list3.Add(new StairPlanPoint(num21, num10));
					list3.Add(new StairPlanPoint(num20, num10));
				}
			}
			if (!topStepAtFloorLevel && Math.Abs(num10 - num23) > 5.0)
			{
				list3.Add(new StairPlanPoint(num20, num23));
			}
			if (flag)
			{
				list3.Add(new StairPlanPoint(num19, 0.0));
				list3.Add(new StairPlanPoint(num19, 0.0 - num31));
				list3.Add(new StairPlanPoint(num17, 0.0 - num31));
			}
			else
			{
				list3.Add(new StairPlanPoint(num19, 0.0));
				list3.Add(new StairPlanPoint(num17, 0.0));
			}
			stairFlightStations2.ConcreteOutline = list3;
			if (!(num11 > 20.0))
			{
				double num40 = num17 - 120.0;
				stairFlightStations2.ExtraConcreteLines.Add(Tuple.Create(new StairPlanPoint(num40, 0.0), new StairPlanPoint(num17, 0.0)));
				stairFlightStations2.ExtraConcreteLines.Add(Tuple.Create(new StairPlanPoint(num40, 0.0 - num2), new StairPlanPoint(num17, 0.0 - num2)));
				stairFlightStations2.BreakLines.Add(Tuple.Create(num40, 0.0 - num2 - 25.0, 25.0));
			}
			if (!(num12 > 20.0))
			{
				double num41 = num21 + 120.0;
				stairFlightStations2.ExtraConcreteLines.Add(Tuple.Create(new StairPlanPoint(num21, num10), new StairPlanPoint(num41, num10)));
				stairFlightStations2.ExtraConcreteLines.Add(Tuple.Create(new StairPlanPoint(num21, num10 - num2), new StairPlanPoint(num41, num10 - num2)));
				stairFlightStations2.BreakLines.Add(Tuple.Create(num41, num10 - num2 - 25.0, num10 + 25.0));
			}
		}
		if (flag && num30 > 0)
		{
			double num42 = Math.Max(100.0, num19 - num18) / (double)num29;
			double x3 = num18 + num42 - 16.0;
			stairFlightStations2.FinishPolygons.Add(new List<StairPlanPoint>
			{
				new StairPlanPoint(num17, 0.0 - num31),
				new StairPlanPoint(x3, 0.0 - num31),
				new StairPlanPoint(x3, 0.0 - num31 + num3),
				new StairPlanPoint(num17, 0.0 - num31 + num3)
			});
			for (int j = 1; j <= num30; j++)
			{
				double num43 = num18 + (double)j * num42;
				double num44 = num18 + (double)(j + 1) * num42;
				double num45 = 0.0 - num31 + (double)(j - 1) * num8;
				double num46 = 0.0 - num31 + (double)j * num8;
				stairFlightStations2.BrickLines.Add(Tuple.Create(new StairPlanPoint(num43, 0.0 - num31), new StairPlanPoint(num43, num46)));
				stairFlightStations2.BrickLines.Add(Tuple.Create(new StairPlanPoint(num43, num46), new StairPlanPoint(num44, num46)));
				stairFlightStations2.BrickHatchPolygons.Add(new List<StairPlanPoint>
				{
					new StairPlanPoint(num43, 0.0 - num31),
					new StairPlanPoint(num43, num46),
					new StairPlanPoint(num44, num46),
					new StairPlanPoint(num44, 0.0 - num31)
				});
				for (int k = 1; k < j; k++)
				{
					double y5 = 0.0 - num31 + (double)k * num8;
					stairFlightStations2.BrickLines.Add(Tuple.Create(new StairPlanPoint(num43, y5), new StairPlanPoint(num44, y5)));
				}
				double x4 = 0.5 * (num43 + num44);
				stairFlightStations2.BrickLines.Add(Tuple.Create(new StairPlanPoint(x4, 0.0 - num31), new StairPlanPoint(x4, num46)));
				double num47 = num43 - 16.0;
				double x5 = num47 - num4;
				double x6 = num44 - 16.0;
				stairFlightStations2.FinishLines.Add(Tuple.Create(new StairPlanPoint(num47, num45 + num3), new StairPlanPoint(num47, num46)));
				stairFlightStations2.FinishPolygons.Add(new List<StairPlanPoint>
				{
					new StairPlanPoint(x5, num46),
					new StairPlanPoint(x6, num46),
					new StairPlanPoint(x6, num46 + num3),
					new StairPlanPoint(x5, num46 + num3)
				});
			}
		}
		for (int l = 0; l < num6; l++)
		{
			double num48 = num19 + (double)l * num7;
			double num49 = num19 + (double)(l + 1) * num7;
			double num50 = (double)l * num8;
			double num51 = (double)(l + 1) * num8;
			if (!stairSectionData_0.IsZigzag)
			{
				stairFlightStations2.BrickLines.Add(Tuple.Create(new StairPlanPoint(num48, num50), new StairPlanPoint(num48, num51)));
				if ((l < num6 - 1 || num12 <= 20.0 || !topStepAtFloorLevel) | flag2)
				{
					stairFlightStations2.BrickLines.Add(Tuple.Create(new StairPlanPoint(num48, num51), new StairPlanPoint(num49, num51)));
					stairFlightStations2.BrickHatchPolygons.Add(new List<StairPlanPoint>
					{
						new StairPlanPoint(num48, num50),
						new StairPlanPoint(num48, num51),
						new StairPlanPoint(num49, num51)
					});
				}
			}
			double x7 = num48 - 16.0;
			double x8 = num48 - 16.0 - num4;
			double y6 = ((l <= 0 && !(num11 > 20.0)) ? num50 : (num50 + num3));
			stairFlightStations2.FinishLines.Add(Tuple.Create(new StairPlanPoint(x7, y6), new StairPlanPoint(x7, num51)));
			if (l < num6 - 1 || !topStepAtFloorLevel)
			{
				stairFlightStations2.FinishPolygons.Add(new List<StairPlanPoint>
				{
					new StairPlanPoint(x8, num51),
					new StairPlanPoint(num49 - 16.0, num51),
					new StairPlanPoint(num49 - 16.0, num51 + num3),
					new StairPlanPoint(x8, num51 + num3)
				});
			}
			else
			{
				double num52 = ((!flag2) ? (num21 - num20) : (Math.Max(100.0, num22 - num20) / (double)num29));
				double x9 = (flag2 ? (num20 + num52 - 16.0) : num21);
				stairFlightStations2.FinishPolygons.Add(new List<StairPlanPoint>
				{
					new StairPlanPoint(x8, num51),
					new StairPlanPoint(x9, num51),
					new StairPlanPoint(x9, num51 + num3),
					new StairPlanPoint(x8, num51 + num3)
				});
			}
		}
		if (!topStepAtFloorLevel)
		{
			double num53 = num20 - 16.0;
			double x10 = num53 - num4;
			stairFlightStations2.FinishLines.Add(Tuple.Create(new StairPlanPoint(num53, num23 + num3), new StairPlanPoint(num53, num10)));
			double num54 = ((!flag2) ? (num21 - num20) : (Math.Max(100.0, num22 - num20) / (double)num29));
			double x11 = ((!flag2) ? num21 : (num20 + num54 - 16.0));
			stairFlightStations2.FinishPolygons.Add(new List<StairPlanPoint>
			{
				new StairPlanPoint(x10, num10),
				new StairPlanPoint(x11, num10),
				new StairPlanPoint(x11, num10 + num3),
				new StairPlanPoint(x10, num10 + num3)
			});
		}
		if (flag2 && num32 > 0)
		{
			double num55 = Math.Max(100.0, num22 - num20) / (double)num29;
			for (int m = 1; m <= num32; m++)
			{
				double num56 = num20 + (double)m * num55;
				double num57 = num20 + (double)(m + 1) * num55;
				double num58 = num10 + (double)(m - 1) * num8;
				double num59 = num10 + (double)m * num8;
				stairFlightStations2.BrickLines.Add(Tuple.Create(new StairPlanPoint(num56, num10), new StairPlanPoint(num56, num59)));
				stairFlightStations2.BrickLines.Add(Tuple.Create(new StairPlanPoint(num56, num59), new StairPlanPoint(num57, num59)));
				stairFlightStations2.BrickHatchPolygons.Add(new List<StairPlanPoint>
				{
					new StairPlanPoint(num56, num10),
					new StairPlanPoint(num56, num59),
					new StairPlanPoint(num57, num59),
					new StairPlanPoint(num57, num10)
				});
				for (int n = 1; n < m; n++)
				{
					double y7 = num10 + (double)n * num8;
					stairFlightStations2.BrickLines.Add(Tuple.Create(new StairPlanPoint(num56, y7), new StairPlanPoint(num57, y7)));
				}
				double x12 = 0.5 * (num56 + num57);
				stairFlightStations2.BrickLines.Add(Tuple.Create(new StairPlanPoint(x12, num10), new StairPlanPoint(x12, num59)));
				double num60 = num56 - 16.0;
				double x13 = num60 - num4;
				double x14 = ((m >= num32) ? num57 : (num57 - 16.0));
				stairFlightStations2.FinishLines.Add(Tuple.Create(new StairPlanPoint(num60, num58 + num3), new StairPlanPoint(num60, num59)));
				stairFlightStations2.FinishPolygons.Add(new List<StairPlanPoint>
				{
					new StairPlanPoint(x13, num59),
					new StairPlanPoint(x14, num59),
					new StairPlanPoint(x14, num59 + num3),
					new StairPlanPoint(x13, num59 + num3)
				});
			}
			stairFlightStations2.BrickLines.Add(Tuple.Create(new StairPlanPoint(num22, num10), new StairPlanPoint(num22, num10 + num33)));
		}
		if (num11 > 20.0 && !flag)
		{
			double x15 = num19 - 16.0;
			stairFlightStations2.FinishPolygons.Add(new List<StairPlanPoint>
			{
				new StairPlanPoint(num17, 0.0),
				new StairPlanPoint(x15, 0.0),
				new StairPlanPoint(x15, num3),
				new StairPlanPoint(num17, num3)
			});
		}
		return stairFlightStations2;
	}

	public static void sOmcaUvnjme(StairLayout stairLayout_0, List<StairSectionData> list_0, out List<StairRebarScheduleRow> list_1)
	{
		list_1 = new List<StairRebarScheduleRow>();
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		object obj;
		if (stairLayout_0 != null)
		{
			obj = stairLayout_0.Rebar2D;
			if (obj != null)
			{
				goto IL_0025;
			}
		}
		else
		{
			obj = null;
		}
		obj = new Stair2DRebarConfig();
		goto IL_0025;
		IL_0025:
		Stair2DRebarConfig stair2DRebarConfig = (Stair2DRebarConfig)obj;
		Stair2DRebarConfig.ParseSpacingSpec(stair2DRebarConfig.MainBotSpec, 10, 150.0, out var diaMm, out var spacingMm);
		Stair2DRebarConfig.ParseSpacingSpec(stair2DRebarConfig.MainTopSpec, 10, 150.0, out var diaMm2, out var spacingMm2);
		Stair2DRebarConfig.ParseSpacingSpec(stair2DRebarConfig.DistFlightSpec, 8, 200.0, out var diaMm3, out var spacingMm3);
		double double_ = Math.Max(16.0, Math.Min(50.0, stair2DRebarConfig.CoverMm));
		double double_2 = ((stair2DRebarConfig.SupportRatio <= 10.0) ? Math.Max(0.12, Math.Min(0.48, stair2DRebarConfig.SupportRatio)) : Math.Min(3000.0, stair2DRebarConfig.SupportRatio));
		string text = ((!string.IsNullOrWhiteSpace(stair2DRebarConfig.StairName)) ? stair2DRebarConfig.StairName.Trim() : "CT1");
		int int_ = 1;
		int count = list_0.Count;
		foreach (StairSectionData item in list_0)
		{
			item.LongitudinalBars.Clear();
			item.DistributionGroups.Clear();
			StairFlightStations k0NW8IcgGbVmW6wqfvdC_ = gAncaHi6UZZ(item);
			if (!item.IsZigzag)
			{
				VmVcaLMNDRp(item, count, k0NW8IcgGbVmW6wqfvdC_, stair2DRebarConfig, text, diaMm, spacingMm, diaMm2, spacingMm2, diaMm3, spacingMm3, double_, double_2, ref int_, list_1);
			}
			else
			{
				MPpcaeGcCcB(item, k0NW8IcgGbVmW6wqfvdC_, stair2DRebarConfig, text, diaMm, spacingMm, diaMm2, spacingMm2, diaMm3, spacingMm3, double_, ref int_, list_1);
			}
		}
		TIgcaiQbTNY(list_0, text, ref int_, list_1);
		if (stair2DRebarConfig.ShowBeamSection && list_0.Count > 0)
		{
			HQtcali4jQ4(stairLayout_0, list_0[0], stair2DRebarConfig, text, ref int_, list_1);
		}
	}

	private static void VmVcaLMNDRp(StairSectionData stairSectionData_0, int int_0, StairFlightStations stairFlightStations_0, Stair2DRebarConfig stair2DRebarConfig_0, string string_0, int int_1, double double_0, int int_2, double double_1, int int_3, double double_2, double double_3, double double_4, ref int int_4, List<StairRebarScheduleRow> list_0)
	{
		double num = Math.Max(600.0, stairSectionData_0.FlightWidthMm);
		double hs = stairFlightStations_0.Hs;
		double hLd = stairFlightStations_0.HLd;
		double num2 = stairFlightStations_0.UKneeTop - stairFlightStations_0.UKneeBot;
		double rise = stairFlightStations_0.Rise;
		double num3 = ((stairSectionData_0.BotLandingLengthMm <= 20.0) ? 0.0 : (stairFlightStations_0.UKneeBot - stairFlightStations_0.U0));
		double num4 = ((stairSectionData_0.TopLandingLengthMm <= 20.0) ? 0.0 : (stairFlightStations_0.UEnd - stairFlightStations_0.UKneeTop));
		_ = stairFlightStations_0.UBotBeamIn;
		double bhBot = stairFlightStations_0.BhBot;
		_ = stairFlightStations_0.UEnd;
		_ = stairFlightStations_0.UTopBeamIn;
		double bhTop = stairFlightStations_0.BhTop;
		_ = stairFlightStations_0.U0;
		double uBotBeamIn = stairFlightStations_0.UBotBeamIn;
		double ryohiVmLAfg = stairFlightStations_0.UKneeBot;
		double uKneeTop = stairFlightStations_0.UKneeTop;
		double uTopBeamIn = stairFlightStations_0.UTopBeamIn;
		double uEnd = stairFlightStations_0.UEnd;
		int val;
		if (stairSectionData_0.TreadCount > 0)
		{
			val = stairSectionData_0.TreadCount;
		}
		else
		{
			val = ((!stairSectionData_0.TopStepAtFloorLevel) ? (stairSectionData_0.RiserCount - 1) : stairSectionData_0.RiserCount);
		}
		Math.Max(1, val);
		double actualRiserMm = stairSectionData_0.ActualRiserMm;
		double zTopFlight = stairFlightStations_0.ZTopFlight;
		double ADRhin9CJ0V = stairFlightStations_0.Slope;
		double cosA = stairFlightStations_0.CosA;
		double sinA = stairFlightStations_0.SinA;
		double Ml5hiHZbvk1 = stairFlightStations_0.HsVert;
		double t2dhiLJdsf0 = double_3 / cosA;
		double num5 = 0.0 - sinA;
		double num6 = cosA;
		Func<double, double> w4nhisCmCJi = (double u) => (u - ryohiVmLAfg) * ADRhin9CJ0V;
		Func<double, double> uP5hiUs6tsj = (double u) => w4nhisCmCJi(u) - Ml5hiHZbvk1;
		Func<double, double> func = (double u) => uP5hiUs6tsj(u) + t2dhiLJdsf0;
		Func<double, double> func2 = (double u) => w4nhisCmCJi(u) - t2dhiLJdsf0;
		Func<double, double> func3 = (double z) => ryohiVmLAfg + (z + Ml5hiHZbvk1 - t2dhiLJdsf0) / ADRhin9CJ0V;
		Func<double, double> func4 = (double z) => ryohiVmLAfg + (z + t2dhiLJdsf0) / ADRhin9CJ0V;
		bool flag = string.Equals(stairSectionData_0.Direction, "R_TO_L", StringComparison.OrdinalIgnoreCase);
		bool hasWinderBot = stairFlightStations_0.HasWinderBot;
		double dwBotMm = stairFlightStations_0.DwBotMm;
		double num7 = 0.0 - dwBotMm - hLd + double_3;
		double num8 = 0.0 - dwBotMm - double_3;
		double num9 = rise - hLd + double_3;
		double num10 = rise - double_3;
		double num11 = 9.0;
		int num12;
		double num13;
		if (stairSectionData_0.SectionIndex <= 1)
		{
			num12 = 0;
		}
		else
		{
			num12 = ((int_0 > 1) ? 1 : 0);
			if (num12 != 0)
			{
				num13 = num7 + num11;
				goto IL_0235;
			}
		}
		num13 = num7;
		goto IL_0235;
		IL_0235:
		double num14 = num13;
		double num15 = ((num12 == 0) ? (num7 + num11) : num7);
		double num16 = ((num12 == 0) ? num8 : (num8 - num11));
		double num17 = ((num12 == 0) ? (num8 - num11) : num8);
		double num18 = func4(num8);
		double num19 = func3(num16);
		double num20 = func3(num14);
		double num21 = func4(num7);
		double num22 = ryohiVmLAfg + double_3;
		double num23 = ryohiVmLAfg + hs - double_3;
		double num24 = func4(num10);
		double num25 = func3(num10);
		double num26 = func3(num9);
		double num27 = func4(num9);
		if (!(num3 <= 50.0))
		{
			double x = double_3 + 0.5 * double_3;
			List<StairPlanPoint> points;
			if (!hasWinderBot)
			{
				double num28 = Math.Min(uKneeTop - 80.0, num19 + 340.0 * cosA);
				points = new List<StairPlanPoint>
				{
					new StairPlanPoint(x, num7 + (double)int_1),
					new StairPlanPoint(x, num16),
					new StairPlanPoint(num19, num16),
					new StairPlanPoint(num28, func(num28))
				};
			}
			else
			{
				double num29 = Math.Min(uKneeTop - 80.0, num23 + 320.0 * cosA);
				List<StairPlanPoint> points2 = new List<StairPlanPoint>
				{
					new StairPlanPoint(double_3, num8 - (double)int_2),
					new StairPlanPoint(double_3, num14),
					new StairPlanPoint(num23, num14),
					new StairPlanPoint(num23, func2(num23)),
					new StairPlanPoint(num29, func2(num29))
				};
				double num30 = uBotBeamIn + 0.45 * num3;
				StairPlanRebarOverride hFwTolcpKwU6BPGhtu55 = new StairPlanRebarOverride
				{
					Mark = int_4++,
					DiameterMm = int_1,
					SpacingMm = double_0,
					Role = "BOT_LANDING_BOT",
					DistributionWidthMm = num,
					Note = "Thép dưới chiếu nghỉ dưới (" + stairSectionData_0.SectionTitle + ")",
					Points = points2,
					PickPoint = new StairPlanPoint(num30, num14),
					ShelfPoint = new StairPlanPoint(num30 - 160.0, 0.0 - dwBotMm - hLd - 145.0),
					CircleOnRight = flag
				};
				Trrcacf3lcM(stair2DRebarConfig_0, stairSectionData_0, int_0, hFwTolcpKwU6BPGhtu55);
				stairSectionData_0.LongitudinalBars.Add(hFwTolcpKwU6BPGhtu55);
				list_0.Add(NZYcaMX5uvj(string_0, hFwTolcpKwU6BPGhtu55));
				double y = Math.Min(func2(num22) - 30.0, num8 + Math.Max(220.0, dwBotMm + 80.0));
				points = new List<StairPlanPoint>
				{
					new StairPlanPoint(x, num7 + (double)int_1),
					new StairPlanPoint(x, num16),
					new StairPlanPoint(num22, num16),
					new StairPlanPoint(num22, y)
				};
			}
			double num31 = uBotBeamIn + 0.28 * num3;
			StairPlanRebarOverride hFwTolcpKwU6BPGhtu56 = new StairPlanRebarOverride
			{
				Mark = int_4++,
				DiameterMm = int_2,
				SpacingMm = double_1,
				Role = "TOP_LANDING_BOT",
				DistributionWidthMm = num,
				Note = "Thép trên chiếu nghỉ dưới (" + stairSectionData_0.SectionTitle + ")",
				Points = points,
				PickPoint = new StairPlanPoint(num31, num16),
				ShelfPoint = new StairPlanPoint(num31 - 160.0, 155.0),
				CircleOnRight = flag
			};
			Trrcacf3lcM(stair2DRebarConfig_0, stairSectionData_0, int_0, hFwTolcpKwU6BPGhtu56);
			stairSectionData_0.LongitudinalBars.Add(hFwTolcpKwU6BPGhtu56);
			list_0.Add(NZYcaMX5uvj(string_0, hFwTolcpKwU6BPGhtu56));
		}
		List<StairPlanPoint> list = new List<StairPlanPoint>();
		if (num3 <= 50.0)
		{
			double num32 = double_3 + 65.0;
			double num33 = func(num32);
			list.Add(new StairPlanPoint(num32, Math.Max(0.0 - bhBot + double_3, num33 - 115.0)));
			list.Add(new StairPlanPoint(num32, num33));
		}
		else if (!hasWinderBot)
		{
			list.Add(new StairPlanPoint(double_3, num8 - (double)int_2));
			list.Add(new StairPlanPoint(double_3, num14));
			list.Add(new StairPlanPoint(num20, num14));
		}
		else
		{
			double num34 = num22 + (double)int_1 + 4.0;
			double y2 = num14 + (double)int_1;
			double x2 = Math.Max(double_3 + 40.0, num34 - 360.0);
			list.Add(new StairPlanPoint(x2, y2));
			list.Add(new StairPlanPoint(num34, y2));
			list.Add(new StairPlanPoint(num34, func(num34)));
		}
		if (num4 <= 50.0)
		{
			double num35 = num10 - (double)int_2;
			double num36 = Math.Min(uEnd - double_3 - 90.0, func3(num35));
			double num37 = Math.Min(num35, func(num36));
			double x3 = Math.Max(num36 + 45.0, uEnd - double_3 - 45.0);
			double num38 = Math.Min(rise - bhTop, uP5hiUs6tsj(uTopBeamIn) - 20.0);
			list.Add(new StairPlanPoint(num36, num37));
			list.Add(new StairPlanPoint(x3, num37));
			list.Add(new StairPlanPoint(x3, Math.Max(num38 + double_3, num37 - 125.0)));
		}
		else
		{
			double num39 = num10 - (double)int_2;
			double num40 = Math.Min(uEnd - double_3 - 60.0, func3(num39));
			double y3 = Math.Min(num39, func(num40));
			list.Add(new StairPlanPoint(num40, y3));
			list.Add(new StairPlanPoint(Math.Min(uEnd - double_3 - 25.0, num40 + 360.0), y3));
		}
		double num41 = ryohiVmLAfg + 0.36 * num2;
		double num42 = 0.36 * zTopFlight + actualRiserMm;
		StairPlanRebarOverride hFwTolcpKwU6BPGhtu57 = new StairPlanRebarOverride
		{
			Mark = int_4++,
			DiameterMm = int_1,
			SpacingMm = double_0,
			Role = "BOT_FLIGHT",
			DistributionWidthMm = num,
			Note = "Thép chịu lực dưới bản nghiêng (" + stairSectionData_0.SectionTitle + ")",
			Points = list,
			PickPoint = new StairPlanPoint(num41, func(num41)),
			ShelfPoint = new StairPlanPoint(num41 - 190.0, num42 + 135.0),
			CircleOnRight = flag
		};
		Trrcacf3lcM(stair2DRebarConfig_0, stairSectionData_0, int_0, hFwTolcpKwU6BPGhtu57);
		stairSectionData_0.LongitudinalBars.Add(hFwTolcpKwU6BPGhtu57);
		list_0.Add(NZYcaMX5uvj(string_0, hFwTolcpKwU6BPGhtu57));
		List<StairPlanPoint> list2 = new List<StairPlanPoint>();
		if (num3 <= 50.0)
		{
			double num43 = double_3 + 25.0;
			double num44 = func2(num43);
			list2.Add(new StairPlanPoint(num43, Math.Max(0.0 - bhBot + double_3, num44 - 125.0)));
			list2.Add(new StairPlanPoint(num43, num44));
		}
		else if (!hasWinderBot)
		{
			list2.Add(new StairPlanPoint(Math.Max(double_3 + 40.0, num21 - 340.0), num7));
			list2.Add(new StairPlanPoint(num21, num7));
		}
		else
		{
			double y4 = num8 - (double)int_2;
			double x4 = Math.Max(double_3 + 40.0, num22 - 350.0);
			list2.Add(new StairPlanPoint(x4, y4));
			list2.Add(new StairPlanPoint(num22, y4));
			list2.Add(new StairPlanPoint(num22, func2(num22)));
		}
		List<StairPlanPoint> list3 = new List<StairPlanPoint>();
		if (num4 <= 50.0)
		{
			double num45 = uEnd - double_3;
			double num46 = Math.Min(num45 - 60.0, num24);
			double num47 = Math.Min(num10, func2(num46));
			double num48 = Math.Min(rise - bhTop, uP5hiUs6tsj(uTopBeamIn) - 20.0);
			list3.Add(new StairPlanPoint(num46, num47));
			list3.Add(new StairPlanPoint(num45, num47));
			list3.Add(new StairPlanPoint(num45, Math.Max(num48 + double_3 + 20.0, num47 - 135.0)));
		}
		else
		{
			double num49 = uEnd - double_3;
			double num50 = Math.Min(num49 - 60.0, num24);
			double y5 = Math.Min(num10, func2(num50));
			list3.Add(new StairPlanPoint(num50, y5));
			list3.Add(new StairPlanPoint(num49, y5));
			list3.Add(new StairPlanPoint(num49, num9 + (double)int_1));
		}
		double num51 = ((double_4 <= 10.0) ? EyLcaRBh1h4(Math.Max(num2 * double_4, 550.0)) : EyLcaRBh1h4(Math.Max(350.0, Math.Min(num2 * 0.48, double_4))));
		bool flag2 = stair2DRebarConfig_0.ContinuousTwoLayer || num2 <= 2.1 * num51;
		double num52 = ryohiVmLAfg + num51;
		double num53 = uKneeTop - num51;
		if (!flag2)
		{
			double num54 = Math.Max(60.0, hs - 2.0 * double_3);
			double num55 = ryohiVmLAfg + num51;
			double num56 = func2(num55);
			List<StairPlanPoint> points3 = new List<StairPlanPoint>(list2)
			{
				new StairPlanPoint(num55, num56),
				new StairPlanPoint(num55 + sinA * num54, num56 - cosA * num54)
			};
			double num57 = ryohiVmLAfg + 0.5 * num51;
			StairPlanRebarOverride hFwTolcpKwU6BPGhtu58 = new StairPlanRebarOverride
			{
				Mark = int_4++,
				DiameterMm = int_2,
				SpacingMm = double_1,
				Role = "TOP_LEFT",
				DistributionWidthMm = num,
				Note = "Thép mũ gối dưới (" + stairSectionData_0.SectionTitle + ")",
				Points = points3,
				PickPoint = new StairPlanPoint(num57, func2(num57)),
				ShelfPoint = new StairPlanPoint(num57 - 160.0, w4nhisCmCJi(num57) + actualRiserMm + 140.0),
				CircleOnRight = flag
			};
			Trrcacf3lcM(stair2DRebarConfig_0, stairSectionData_0, int_0, hFwTolcpKwU6BPGhtu58);
			if (hFwTolcpKwU6BPGhtu58.Points != null && hFwTolcpKwU6BPGhtu58.Points.Count >= 2)
			{
				num52 = hFwTolcpKwU6BPGhtu58.Points[hFwTolcpKwU6BPGhtu58.Points.Count - 2].X;
			}
			stairSectionData_0.LongitudinalBars.Add(hFwTolcpKwU6BPGhtu58);
			list_0.Add(NZYcaMX5uvj(string_0, hFwTolcpKwU6BPGhtu58));
			double num58 = uKneeTop - num51;
			double num59 = func2(num58);
			List<StairPlanPoint> list4 = new List<StairPlanPoint>
			{
				new StairPlanPoint(num58 + sinA * num54, num59 - cosA * num54),
				new StairPlanPoint(num58, num59)
			};
			list4.AddRange(list3);
			double num60 = uKneeTop - 0.5 * num51;
			StairPlanRebarOverride hFwTolcpKwU6BPGhtu59 = new StairPlanRebarOverride
			{
				Mark = int_4++,
				DiameterMm = int_2,
				SpacingMm = double_1,
				Role = "TOP_RIGHT",
				DistributionWidthMm = num,
				Note = "Thép mũ gối trên (" + stairSectionData_0.SectionTitle + ")",
				Points = list4,
				PickPoint = new StairPlanPoint(num60, func2(num60)),
				ShelfPoint = new StairPlanPoint(num60 - 160.0, w4nhisCmCJi(num60) + actualRiserMm + 140.0),
				CircleOnRight = flag
			};
			Trrcacf3lcM(stair2DRebarConfig_0, stairSectionData_0, int_0, hFwTolcpKwU6BPGhtu59);
			if (hFwTolcpKwU6BPGhtu59.Points != null && hFwTolcpKwU6BPGhtu59.Points.Count >= 2)
			{
				num53 = hFwTolcpKwU6BPGhtu59.Points[1].X;
			}
			stairSectionData_0.LongitudinalBars.Add(hFwTolcpKwU6BPGhtu59);
			list_0.Add(NZYcaMX5uvj(string_0, hFwTolcpKwU6BPGhtu59));
		}
		else
		{
			List<StairPlanPoint> list5 = new List<StairPlanPoint>();
			list5.AddRange(list2);
			list5.AddRange(list3);
			double num61 = ryohiVmLAfg + 0.62 * num2;
			double num62 = 0.62 * zTopFlight + actualRiserMm;
			StairPlanRebarOverride hFwTolcpKwU6BPGhtu60 = new StairPlanRebarOverride
			{
				Mark = int_4++,
				DiameterMm = int_2,
				SpacingMm = double_1,
				Role = "TOP_FLIGHT",
				DistributionWidthMm = num,
				Note = "Thép chịu lực trên bản nghiêng (" + stairSectionData_0.SectionTitle + ")",
				Points = list5,
				PickPoint = new StairPlanPoint(num61, func2(num61)),
				ShelfPoint = new StairPlanPoint(num61 - 190.0, num62 + 150.0),
				CircleOnRight = flag
			};
			Trrcacf3lcM(stair2DRebarConfig_0, stairSectionData_0, int_0, hFwTolcpKwU6BPGhtu60);
			stairSectionData_0.LongitudinalBars.Add(hFwTolcpKwU6BPGhtu60);
			list_0.Add(NZYcaMX5uvj(string_0, hFwTolcpKwU6BPGhtu60));
		}
		if (!(num4 <= 50.0))
		{
			double x5 = uEnd - double_3 - 0.5 * double_3;
			double num63 = Math.Max(ryohiVmLAfg + 80.0, num27 - 360.0 * cosA);
			List<StairPlanPoint> points4 = new List<StairPlanPoint>
			{
				new StairPlanPoint(x5, num10 - (double)int_2),
				new StairPlanPoint(x5, num9),
				new StairPlanPoint(num27, num9),
				new StairPlanPoint(num63, func2(num63))
			};
			double num64 = uKneeTop + 0.45 * num4;
			StairPlanRebarOverride hFwTolcpKwU6BPGhtu61 = new StairPlanRebarOverride
			{
				Mark = int_4++,
				DiameterMm = int_1,
				SpacingMm = double_0,
				Role = "BOT_LANDING_TOP",
				DistributionWidthMm = num,
				Note = "Thép dưới chiếu nghỉ trên (" + stairSectionData_0.SectionTitle + ")",
				Points = points4,
				PickPoint = new StairPlanPoint(num64, num9),
				ShelfPoint = new StairPlanPoint(num64 - 150.0, rise - hLd - 140.0),
				CircleOnRight = flag
			};
			Trrcacf3lcM(stair2DRebarConfig_0, stairSectionData_0, int_0, hFwTolcpKwU6BPGhtu61);
			stairSectionData_0.LongitudinalBars.Add(hFwTolcpKwU6BPGhtu61);
			list_0.Add(NZYcaMX5uvj(string_0, hFwTolcpKwU6BPGhtu61));
		}
		int num65 = Math.Max(400, (int)(Math.Round((num - 2.0 * double_3) / 5.0) * 5.0));
		if (!(num3 <= 50.0))
		{
			x64caT1lPKw(stair2DRebarConfig_0, stairSectionData_0, int_0, "DIST_LD1_BOT", int_1, double_0, out var string_1, out var int_5, out var double_5);
			x64caT1lPKw(stair2DRebarConfig_0, stairSectionData_0, int_0, "DIST_LD1_TOP", int_2, double_1, out var string_2, out var int_6, out var double_6);
			double num66 = Math.Max(70.0, Math.Min(300.0, double_5));
			double num67 = Math.Max(70.0, Math.Min(300.0, double_6));
			List<StairPlanPoint> list6 = new List<StairPlanPoint>();
			List<StairPlanPoint> list7 = new List<StairPlanPoint>();
			double num68;
			double num69;
			if (!hasWinderBot)
			{
				list6.Add(new StairPlanPoint(num21 + 12.0, num15));
				list6.Add(new StairPlanPoint(num20 - 12.0, num15));
				if (!(num18 - num21 <= 45.0))
				{
					list7.Add(new StairPlanPoint(num21 + 12.0, num17));
				}
				list7.Add(new StairPlanPoint(num18 + 12.0, num17));
				list7.Add(new StairPlanPoint(num19 - 12.0, num17));
				num68 = num21 - 0.55 * num66;
				num69 = num21 - 0.55 * num67;
			}
			else
			{
				double num70 = num17;
				double num71 = func2(num22) - num11;
				int num72 = Math.Max(2, (int)Math.Round(Math.Max(60.0, num71 - num70) / num67) + 1);
				for (int num73 = 0; num73 < num72; num73++)
				{
					double y6 = num70 + (double)num73 / (double)Math.Max(1, num72 - 1) * (num71 - num70);
					list7.Add(new StairPlanPoint(num22 + num11, y6));
				}
				list7.Add(new StairPlanPoint(num23 - num11, num17));
				list7.Add(new StairPlanPoint(num23 - num11, func2(num23) - num11));
				double num74 = num15;
				double num75 = func(num23) + num11;
				int num76 = Math.Max(2, (int)Math.Round(Math.Max(60.0, num75 - num74) / num66) + 1);
				for (int num77 = 0; num77 < num76; num77++)
				{
					double y7 = num74 + (double)num77 / (double)Math.Max(1, num76 - 1) * (num75 - num74);
					list6.Add(new StairPlanPoint(num23 - num11, y7));
				}
				list6.Add(new StairPlanPoint(num22 + num11, num15));
				list6.Add(new StairPlanPoint(num22 + num11, func(num22) + num11));
				num68 = ryohiVmLAfg - 50.0;
				num69 = ryohiVmLAfg - 50.0;
			}
			int count = list6.Count;
			int count2 = list7.Count;
			double num78 = uBotBeamIn + 40.0;
			if (!(num68 <= num78 + 50.0))
			{
				int num79 = Math.Max(2, (int)Math.Round((num68 - num78) / num66) + 1);
				for (int num80 = 0; num80 < num79; num80++)
				{
					double x6 = num78 + (double)num80 / (double)Math.Max(1, num79 - 1) * (num68 - num78);
					list6.Add(new StairPlanPoint(x6, num15));
				}
			}
			if (!(num69 <= num78 + 50.0))
			{
				int num81 = Math.Max(2, (int)Math.Round((num69 - num78) / num67) + 1);
				for (int num82 = 0; num82 < num81; num82++)
				{
					double x7 = num78 + (double)num82 / (double)Math.Max(1, num81 - 1) * (num69 - num78);
					list7.Add(new StairPlanPoint(x7, num17));
				}
			}
			if (list6.Count > 0)
			{
				int val2 = ((list6.Count <= count) ? (list6.Count / 2) : (count + (list6.Count - count) / 2));
				StairPlanPoint stairPlanPoint = list6[Math.Min(list6.Count - 1, Math.Max(0, val2))];
				stairSectionData_0.DistributionGroups.Add(new StairSectionRebarOverride
				{
					OverrideKey = string_1,
					DiameterMm = int_5,
					SpacingMm = double_5,
					BarLengthMm = num65,
					LayerSide = "BOT",
					ZoneRole = "DIST_LD1_BOT",
					Note = "Thép phân bố dưới chiếu nghỉ dưới (" + stairSectionData_0.SectionTitle + ")",
					DotCenters = list6,
					PickPoints = new List<StairPlanPoint> { stairPlanPoint },
					ShelfPoint = new StairPlanPoint(stairPlanPoint.X + 200.0, num7 - 220.0),
					CircleOnRight = !flag,
					ShowAutoTag = true
				});
			}
			if (list7.Count > 0)
			{
				int val3 = ((list7.Count <= count2) ? (list7.Count / 2) : (count2 + (list7.Count - count2) / 2));
				StairPlanPoint stairPlanPoint2 = list7[Math.Min(list7.Count - 1, Math.Max(0, val3))];
				bool showAutoTag = int_6 != int_5 || Math.Abs(double_6 - double_5) > 0.5;
				stairSectionData_0.DistributionGroups.Add(new StairSectionRebarOverride
				{
					OverrideKey = string_2,
					DiameterMm = int_6,
					SpacingMm = double_6,
					BarLengthMm = num65,
					LayerSide = "TOP",
					ZoneRole = "DIST_LD1_TOP",
					Note = "Thép phân bố trên chiếu nghỉ dưới (" + stairSectionData_0.SectionTitle + ")",
					DotCenters = list7,
					PickPoints = new List<StairPlanPoint> { stairPlanPoint2 },
					ShelfPoint = new StairPlanPoint(stairPlanPoint2.X + 180.0, num8 + 210.0),
					CircleOnRight = !flag,
					ShowAutoTag = showAutoTag
				});
			}
		}
		x64caT1lPKw(stair2DRebarConfig_0, stairSectionData_0, int_0, "DIST_FL_BOT", int_3, double_2, out var string_3, out var int_7, out var double_7);
		double num83 = Math.Max(70.0, double_7 * cosA);
		double num84;
		if (num3 <= 50.0)
		{
			num84 = ryohiVmLAfg + 0.45 * num83;
		}
		else
		{
			num84 = ((!hasWinderBot) ? Math.Max(ryohiVmLAfg + 0.45 * num83, num20 + 0.45 * num83) : (num23 + 0.5 * num83));
		}
		double val4 = ((num4 <= 50.0) ? (Math.Min(uKneeTop, func4(rise - double_3)) - 0.45 * num83) : (Math.Min(num24, num26) - 0.5 * num83));
		double num85 = ((num4 <= 50.0) ? Math.Min(uKneeTop - 0.35 * num83, Math.Max(uKneeTop - 0.85 * num83, val4)) : Math.Max(uKneeTop - 0.4 * num83, val4));
		if (!(num85 >= num84 + 60.0))
		{
			num84 = ryohiVmLAfg + 0.35 * num2;
			num85 = ryohiVmLAfg + 0.75 * num2;
		}
		List<StairPlanPoint> list8 = new List<StairPlanPoint>();
		int num86 = Math.Max(3, (int)Math.Round(Math.Max(120.0, num85 - num84) / num83) + 1);
		for (int num87 = 0; num87 < num86; num87++)
		{
			double num88 = num84 + (double)num87 / (double)Math.Max(1, num86 - 1) * Math.Max(80.0, num85 - num84);
			double num89 = func(num88);
			list8.Add(new StairPlanPoint(num88 + num5 * num11, num89 + num6 * num11));
		}
		int num90 = Math.Max(1, (int)((double)list8.Count * 0.56));
		StairPlanPoint stairPlanPoint3 = list8[num90 - 1];
		stairSectionData_0.DistributionGroups.Add(new StairSectionRebarOverride
		{
			OverrideKey = string_3,
			DiameterMm = int_7,
			SpacingMm = double_7,
			BarLengthMm = num65,
			LayerSide = "BOT",
			ZoneRole = "DIST_FL_BOT",
			Note = "Thép phân bố dưới bản nghiêng (" + stairSectionData_0.SectionTitle + ")",
			DotCenters = list8,
			PickPoints = new List<StairPlanPoint> { stairPlanPoint3 },
			ShelfPoint = new StairPlanPoint(stairPlanPoint3.X + 210.0, stairPlanPoint3.Y - 155.0),
			CircleOnRight = !flag,
			ShowAutoTag = true
		});
		if (!flag2)
		{
			x64caT1lPKw(stair2DRebarConfig_0, stairSectionData_0, int_0, "DIST_FL_TOP_LEFT", int_3, double_2, out var string_4, out var int_8, out var double_8);
			double num91 = Math.Max(70.0, double_8 * cosA);
			double num92 = Math.Max(num84 + 80.0, Math.Min(num85 - 80.0, num52 - 15.0));
			int num93 = Math.Max(2, (int)Math.Round(Math.Max(70.0, num92 - num84) / num91) + 1);
			List<StairPlanPoint> list9 = new List<StairPlanPoint>();
			for (int num94 = 0; num94 < num93; num94++)
			{
				double num95 = num84 + (double)num94 / (double)Math.Max(1, num93 - 1) * Math.Max(60.0, num92 - num84);
				double num96 = func2(num95);
				list9.Add(new StairPlanPoint(num95 - num5 * num11, num96 - num6 * num11));
			}
			if (list9.Count > 0)
			{
				StairPlanPoint stairPlanPoint4 = list9[Math.Min(list9.Count - 1, Math.Max(0, list9.Count / 2))];
				double num97 = w4nhisCmCJi(stairPlanPoint4.X) + actualRiserMm;
				stairSectionData_0.DistributionGroups.Add(new StairSectionRebarOverride
				{
					OverrideKey = string_4,
					DiameterMm = int_8,
					SpacingMm = double_8,
					BarLengthMm = num65,
					LayerSide = "TOP",
					ZoneRole = "DIST_FL_TOP_LEFT",
					Note = "Thép cấu tạo mũ gối dưới (" + stairSectionData_0.SectionTitle + ")",
					DotCenters = list9,
					PickPoints = new List<StairPlanPoint> { stairPlanPoint4 },
					ShelfPoint = new StairPlanPoint(stairPlanPoint4.X - 180.0, num97 + 155.0),
					CircleOnRight = flag,
					ShowAutoTag = true
				});
			}
			x64caT1lPKw(stair2DRebarConfig_0, stairSectionData_0, int_0, "DIST_FL_TOP_RIGHT", int_3, double_2, out var string_5, out var int_9, out var double_9);
			double num98 = Math.Max(70.0, double_9 * cosA);
			double num99 = Math.Min(num85 - 80.0, Math.Max(num84 + 80.0, num53 + 15.0));
			int num100 = Math.Max(2, (int)Math.Round(Math.Max(70.0, num85 - num99) / num98) + 1);
			List<StairPlanPoint> list10 = new List<StairPlanPoint>();
			for (int num101 = 0; num101 < num100; num101++)
			{
				double num102 = num99 + (double)num101 / (double)Math.Max(1, num100 - 1) * Math.Max(60.0, num85 - num99);
				double num103 = func2(num102);
				list10.Add(new StairPlanPoint(num102 - num5 * num11, num103 - num6 * num11));
			}
			if (list10.Count > 0)
			{
				StairPlanPoint stairPlanPoint5 = list10[Math.Min(list10.Count - 1, Math.Max(0, list10.Count / 2))];
				double num104 = w4nhisCmCJi(stairPlanPoint5.X) + actualRiserMm;
				bool showAutoTag2 = int_9 != int_8 || Math.Abs(double_9 - double_8) > 0.5;
				stairSectionData_0.DistributionGroups.Add(new StairSectionRebarOverride
				{
					OverrideKey = string_5,
					DiameterMm = int_9,
					SpacingMm = double_9,
					BarLengthMm = num65,
					LayerSide = "TOP",
					ZoneRole = "DIST_FL_TOP_RIGHT",
					Note = "Thép cấu tạo mũ gối trên (" + stairSectionData_0.SectionTitle + ")",
					DotCenters = list10,
					PickPoints = new List<StairPlanPoint> { stairPlanPoint5 },
					ShelfPoint = new StairPlanPoint(stairPlanPoint5.X - 180.0, num104 + 155.0),
					CircleOnRight = flag,
					ShowAutoTag = showAutoTag2
				});
			}
		}
		else
		{
			x64caT1lPKw(stair2DRebarConfig_0, stairSectionData_0, int_0, "DIST_FL_TOP", int_3, double_2, out var string_6, out var int_10, out var double_10);
			double num105 = Math.Max(70.0, double_10 * cosA);
			int num106 = Math.Max(3, (int)Math.Round(Math.Max(120.0, num85 - num84) / num105) + 1);
			List<StairPlanPoint> list11 = new List<StairPlanPoint>();
			for (int num107 = 0; num107 < num106; num107++)
			{
				double num108 = num84 + (double)num107 / (double)Math.Max(1, num106 - 1) * Math.Max(80.0, num85 - num84);
				double num109 = func2(num108);
				list11.Add(new StairPlanPoint(num108 - num5 * num11, num109 - num6 * num11));
			}
			int num110 = Math.Max(1, (int)((double)list11.Count * 0.35));
			StairPlanPoint stairPlanPoint6 = list11[num110 - 1];
			double num111 = w4nhisCmCJi(stairPlanPoint6.X) + actualRiserMm;
			stairSectionData_0.DistributionGroups.Add(new StairSectionRebarOverride
			{
				OverrideKey = string_6,
				DiameterMm = int_10,
				SpacingMm = double_10,
				BarLengthMm = num65,
				LayerSide = "TOP",
				ZoneRole = "DIST_FL_TOP",
				Note = "Thép phân bố trên bản nghiêng (" + stairSectionData_0.SectionTitle + ")",
				DotCenters = list11,
				PickPoints = new List<StairPlanPoint> { stairPlanPoint6 },
				ShelfPoint = new StairPlanPoint(stairPlanPoint6.X - 180.0, num111 + 155.0),
				CircleOnRight = flag,
				ShowAutoTag = true
			});
		}
		if (!(num4 <= 50.0))
		{
			x64caT1lPKw(stair2DRebarConfig_0, stairSectionData_0, int_0, "DIST_LD2_BOT", int_1, double_0, out var string_7, out var int_11, out var double_11);
			x64caT1lPKw(stair2DRebarConfig_0, stairSectionData_0, int_0, "DIST_LD2_TOP", int_2, double_1, out var string_8, out var int_12, out var double_12);
			double num112 = Math.Max(70.0, Math.Min(300.0, double_11));
			double num113 = Math.Max(70.0, Math.Min(300.0, double_12));
			List<StairPlanPoint> list12 = new List<StairPlanPoint>
			{
				new StairPlanPoint(num27 + 12.0, num9 + num11),
				new StairPlanPoint(num26 - 12.0, num9 + num11)
			};
			if (!(num25 - num26 <= 45.0))
			{
				list12.Add(new StairPlanPoint(num25 - 12.0, num9 + num11));
			}
			List<StairPlanPoint> list13 = new List<StairPlanPoint>
			{
				new StairPlanPoint(num24 + 12.0, num10 - num11),
				new StairPlanPoint(num25 - 12.0, num10 - num11)
			};
			double num114 = num25 + 0.55 * num112;
			double num115 = num25 + 0.55 * num113;
			double num116 = uTopBeamIn - 40.0;
			if (!(num116 <= num114 + 50.0))
			{
				int num117 = Math.Max(2, (int)Math.Round((num116 - num114) / num112) + 1);
				for (int num118 = 0; num118 < num117; num118++)
				{
					double x8 = num114 + (double)num118 / (double)Math.Max(1, num117 - 1) * (num116 - num114);
					list12.Add(new StairPlanPoint(x8, num9 + num11));
				}
			}
			if (!(num116 <= num115 + 50.0))
			{
				int num119 = Math.Max(2, (int)Math.Round((num116 - num115) / num113) + 1);
				for (int num120 = 0; num120 < num119; num120++)
				{
					double x9 = num115 + (double)num120 / (double)Math.Max(1, num119 - 1) * (num116 - num115);
					list13.Add(new StairPlanPoint(x9, num10 - num11));
				}
			}
			if (list12.Count > 0)
			{
				StairPlanPoint stairPlanPoint7 = list12[Math.Min(list12.Count - 1, Math.Max(0, list12.Count / 2))];
				stairSectionData_0.DistributionGroups.Add(new StairSectionRebarOverride
				{
					OverrideKey = string_7,
					DiameterMm = int_11,
					SpacingMm = double_11,
					BarLengthMm = num65,
					LayerSide = "BOT",
					ZoneRole = "DIST_LD2_BOT",
					Note = "Thép phân bố dưới chiếu nghỉ trên (" + stairSectionData_0.SectionTitle + ")",
					DotCenters = list12,
					PickPoints = new List<StairPlanPoint> { stairPlanPoint7 },
					ShelfPoint = new StairPlanPoint(stairPlanPoint7.X + 200.0, num9 - 220.0),
					CircleOnRight = !flag,
					ShowAutoTag = true
				});
			}
			if (list13.Count > 0)
			{
				StairPlanPoint stairPlanPoint8 = list13[Math.Min(list13.Count - 1, Math.Max(0, list13.Count / 2))];
				bool showAutoTag3 = int_12 != int_11 || Math.Abs(double_12 - double_11) > 0.5;
				stairSectionData_0.DistributionGroups.Add(new StairSectionRebarOverride
				{
					OverrideKey = string_8,
					DiameterMm = int_12,
					SpacingMm = double_12,
					BarLengthMm = num65,
					LayerSide = "TOP",
					ZoneRole = "DIST_LD2_TOP",
					Note = "Thép phân bố trên chiếu nghỉ trên (" + stairSectionData_0.SectionTitle + ")",
					DotCenters = list13,
					PickPoints = new List<StairPlanPoint> { stairPlanPoint8 },
					ShelfPoint = new StairPlanPoint(stairPlanPoint8.X + 180.0, num10 + 210.0),
					CircleOnRight = !flag,
					ShowAutoTag = showAutoTag3
				});
			}
		}
		foreach (IGrouping<Tuple<int, int, int, double>, StairSectionRebarOverride> item in (from g in stairSectionData_0.DistributionGroups
			where g.DotCenters != null && g.DotCenters.Count > 0 && !hcLcaCdZ55O(g, stairSectionData_0.SectionIndex, int_0)
			group g by Tuple.Create((g.ZoneRole != null && g.ZoneRole.StartsWith("DIST_LD", StringComparison.OrdinalIgnoreCase)) ? 1 : 0, g.DiameterMm, (int)Math.Round(g.SpacingMm), g.BarLengthMm)).ToList())
		{
			int mark = int_4++;
			int num121 = 0;
			foreach (StairSectionRebarOverride item2 in item)
			{
				item2.Mark = mark;
				num121 += item2.DotCenters.Count;
			}
			bool flag3 = item.Key.Item1 == 1;
			string note;
			if (item.Count() <= 1)
			{
				note = item.First().Note;
			}
			else
			{
				note = ((!flag3) ? ("Thép phân bố ngang bản nghiêng (" + stairSectionData_0.SectionTitle + ")") : ("Thép chiếu nghỉ phương ngang (" + stairSectionData_0.SectionTitle + ")"));
			}
			int num122 = Math.Max(100, (int)Math.Round(item.Key.Item4));
			list_0.Add(new StairRebarScheduleRow
			{
				ComponentName = string_0,
				Mark = mark,
				ShapeBlockName = "HT_01",
				SegmentLengthsMm = new List<int> { num122 },
				DiameterMm = item.Key.Item2,
				LengthPerBarMm = num122,
				CountPerComponent = Math.Max(2, num121),
				ComponentCount = 1,
				Note = note,
				PreviewPoints = new List<StairPlanPoint>
				{
					new StairPlanPoint(0.0, 0.0),
					new StairPlanPoint(num122, 0.0)
				}
			});
		}
	}

	private static bool hcLcaCdZ55O(StairSectionRebarOverride stairSectionRebarOverride_0, int int_0, int int_1)
	{
		if (stairSectionRebarOverride_0 == null || string.IsNullOrWhiteSpace(stairSectionRebarOverride_0.ZoneRole) || int_1 <= 1)
		{
			return false;
		}
		if (!stairSectionRebarOverride_0.ZoneRole.StartsWith("DIST_LD1", StringComparison.OrdinalIgnoreCase) || int_0 <= 1)
		{
			if (stairSectionRebarOverride_0.ZoneRole.StartsWith("DIST_LD2", StringComparison.OrdinalIgnoreCase) && int_0 < int_1)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private static void TIgcaiQbTNY(List<StairSectionData> list_0, string string_0, ref int int_0, List<StairRebarScheduleRow> list_1)
	{
		if (list_0 == null || list_0.Count <= 1)
		{
			return;
		}
		for (int i = 0; i + 1 < list_0.Count; i++)
		{
			StairSectionData stairSectionData2 = list_0[i];
			StairSectionData stairSectionData3 = list_0[i + 1];
			if (stairSectionData2 == null || stairSectionData3 == null)
			{
				continue;
			}
			StairPlanRebarOverride hFwTolcpKwU6BPGhtu55 = stairSectionData3.LongitudinalBars.FirstOrDefault((StairPlanRebarOverride b) => string.Equals(b.Role, "BOT_LANDING_BOT", StringComparison.OrdinalIgnoreCase)) ?? stairSectionData3.LongitudinalBars.FirstOrDefault((StairPlanRebarOverride b) => string.Equals(b.Role, "BOT_FLIGHT", StringComparison.OrdinalIgnoreCase));
			StairPlanRebarOverride hFwTolcpKwU6BPGhtu56 = stairSectionData3.LongitudinalBars.FirstOrDefault((StairPlanRebarOverride b) => string.Equals(b.Role, "TOP_LANDING_BOT", StringComparison.OrdinalIgnoreCase)) ?? stairSectionData3.LongitudinalBars.FirstOrDefault((StairPlanRebarOverride b) => string.Equals(b.Role, "TOP_LEFT", StringComparison.OrdinalIgnoreCase)) ?? stairSectionData3.LongitudinalBars.FirstOrDefault((StairPlanRebarOverride b) => string.Equals(b.Role, "TOP_FLIGHT", StringComparison.OrdinalIgnoreCase));
			foreach (StairSectionRebarOverride distributionGroup in stairSectionData2.DistributionGroups)
			{
				if (distributionGroup == null)
				{
					continue;
				}
				if (!string.Equals(distributionGroup.ZoneRole, "DIST_LD2_BOT", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(distributionGroup.ZoneRole, "DIST_LD2_TOP", StringComparison.OrdinalIgnoreCase))
					{
						StairPlanRebarOverride hFwTolcpKwU6BPGhtu57 = hFwTolcpKwU6BPGhtu56 ?? hFwTolcpKwU6BPGhtu55;
						if (hFwTolcpKwU6BPGhtu57 != null)
						{
							distributionGroup.Mark = hFwTolcpKwU6BPGhtu57.Mark;
							distributionGroup.Note = $"Thép trên chiếu nghỉ (đồng bộ #{hFwTolcpKwU6BPGhtu57.Mark} - {stairSectionData3.SectionTitle})";
						}
					}
				}
				else
				{
					StairPlanRebarOverride hFwTolcpKwU6BPGhtu58 = hFwTolcpKwU6BPGhtu55 ?? hFwTolcpKwU6BPGhtu56;
					if (hFwTolcpKwU6BPGhtu58 != null)
					{
						distributionGroup.Mark = hFwTolcpKwU6BPGhtu58.Mark;
						distributionGroup.Note = $"Thép dưới chiếu nghỉ (đồng bộ #{hFwTolcpKwU6BPGhtu58.Mark} - {stairSectionData3.SectionTitle})";
					}
				}
			}
			StairPlanRebarOverride hFwTolcpKwU6BPGhtu59 = stairSectionData2.LongitudinalBars.FirstOrDefault((StairPlanRebarOverride b) => string.Equals(b.Role, "BOT_LANDING_TOP", StringComparison.OrdinalIgnoreCase)) ?? stairSectionData2.LongitudinalBars.FirstOrDefault((StairPlanRebarOverride b) => string.Equals(b.Role, "BOT_FLIGHT", StringComparison.OrdinalIgnoreCase));
			StairPlanRebarOverride hFwTolcpKwU6BPGhtu60 = stairSectionData2.LongitudinalBars.FirstOrDefault((StairPlanRebarOverride b) => string.Equals(b.Role, "TOP_RIGHT", StringComparison.OrdinalIgnoreCase)) ?? stairSectionData2.LongitudinalBars.FirstOrDefault((StairPlanRebarOverride b) => string.Equals(b.Role, "TOP_FLIGHT", StringComparison.OrdinalIgnoreCase));
			foreach (StairSectionRebarOverride distributionGroup2 in stairSectionData3.DistributionGroups)
			{
				if (distributionGroup2 == null)
				{
					continue;
				}
				if (!string.Equals(distributionGroup2.ZoneRole, "DIST_LD1_BOT", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(distributionGroup2.ZoneRole, "DIST_LD1_TOP", StringComparison.OrdinalIgnoreCase))
					{
						StairPlanRebarOverride hFwTolcpKwU6BPGhtu61 = hFwTolcpKwU6BPGhtu60 ?? hFwTolcpKwU6BPGhtu59;
						if (hFwTolcpKwU6BPGhtu61 != null)
						{
							distributionGroup2.Mark = hFwTolcpKwU6BPGhtu61.Mark;
							distributionGroup2.Note = $"Thép trên chiếu nghỉ (đồng bộ #{hFwTolcpKwU6BPGhtu61.Mark} - {stairSectionData2.SectionTitle})";
						}
					}
				}
				else
				{
					StairPlanRebarOverride hFwTolcpKwU6BPGhtu62 = hFwTolcpKwU6BPGhtu59 ?? hFwTolcpKwU6BPGhtu60;
					if (hFwTolcpKwU6BPGhtu62 != null)
					{
						distributionGroup2.Mark = hFwTolcpKwU6BPGhtu62.Mark;
						distributionGroup2.Note = $"Thép dưới chiếu nghỉ (đồng bộ #{hFwTolcpKwU6BPGhtu62.Mark} - {stairSectionData2.SectionTitle})";
					}
				}
			}
		}
		foreach (StairSectionData item in list_0)
		{
			if (item?.DistributionGroups == null)
			{
				continue;
			}
			foreach (IGrouping<Tuple<int, int, double>, StairSectionRebarOverride> item2 in (from g in item.DistributionGroups
				where g != null && g.Mark <= 0 && g.DotCenters != null && g.DotCenters.Count > 0
				group g by Tuple.Create(g.DiameterMm, (int)Math.Round(g.SpacingMm), g.BarLengthMm)).ToList())
			{
				int mark = int_0++;
				int num = 0;
				foreach (StairSectionRebarOverride item3 in item2)
				{
					item3.Mark = mark;
					num += item3.DotCenters.Count;
				}
				int num2 = Math.Max(100, (int)Math.Round(item2.Key.Item3));
				list_1.Add(new StairRebarScheduleRow
				{
					ComponentName = string_0,
					Mark = mark,
					ShapeBlockName = "HT_01",
					SegmentLengthsMm = new List<int> { num2 },
					DiameterMm = item2.Key.Item1,
					LengthPerBarMm = num2,
					CountPerComponent = Math.Max(2, num),
					ComponentCount = 1,
					Note = item2.First().Note,
					PreviewPoints = new List<StairPlanPoint>
					{
						new StairPlanPoint(0.0, 0.0),
						new StairPlanPoint(num2, 0.0)
					}
				});
			}
		}
	}

	private static void MPpcaeGcCcB(StairSectionData stairSectionData_0, StairFlightStations stairFlightStations_0, object object_1, string string_0, int int_0, double double_0, int int_1, double double_1, int int_2, double double_2, double double_3, ref int int_3, List<StairRebarScheduleRow> list_0)
	{
		double num = Math.Max(600.0, stairSectionData_0.FlightWidthMm);
		double hs = stairFlightStations_0.Hs;
		double hLd = stairFlightStations_0.HLd;
		double num2 = Math.Max(16.0, double_3);
		double num3 = num2 + 3.5;
		double num4 = 8.0;
		bool flag = string.Equals(stairSectionData_0.Direction, "R_TO_L", StringComparison.OrdinalIgnoreCase);
		double u = stairFlightStations_0.U0;
		_ = stairFlightStations_0.UBotBeamIn;
		double uKneeBot = stairFlightStations_0.UKneeBot;
		double uKneeTop = stairFlightStations_0.UKneeTop;
		_ = stairFlightStations_0.UTopBeamIn;
		double uEnd = stairFlightStations_0.UEnd;
		_ = stairSectionData_0.BotLandingLengthMm;
		_ = stairSectionData_0.TopLandingLengthMm;
		double rise = stairFlightStations_0.Rise;
		double zTopFlight = stairFlightStations_0.ZTopFlight;
		int val;
		if (stairSectionData_0.TreadCount > 0)
		{
			val = stairSectionData_0.TreadCount;
		}
		else
		{
			val = ((!stairSectionData_0.TopStepAtFloorLevel) ? (stairSectionData_0.RiserCount - 1) : stairSectionData_0.RiserCount);
		}
		int num5 = Math.Max(1, val);
		double treadMm = stairSectionData_0.TreadMm;
		double actualRiserMm = stairSectionData_0.ActualRiserMm;
		int mark = int_3++;
		int mark2 = int_3++;
		int mark3 = int_3++;
		List<StairPlanPoint> list = new List<StairPlanPoint>();
		List<StairPlanPoint> list2 = new List<StairPlanPoint>();
		double num6 = u + num2;
		double num7 = uKneeBot + hs - num2;
		double num8 = 0.0 - hLd + num2;
		double num9 = 0.0 - num2;
		stairSectionData_0.LongitudinalBars.Add(new StairPlanRebarOverride
		{
			Mark = mark,
			DiameterMm = int_0,
			SpacingMm = double_0,
			Role = "ZIGZAG_STIRRUP",
			DistributionWidthMm = num,
			Points = new List<StairPlanPoint>
			{
				new StairPlanPoint(num6, num8),
				new StairPlanPoint(num7, num8),
				new StairPlanPoint(num7, num9),
				new StairPlanPoint(num6, num9),
				new StairPlanPoint(num6, num8)
			},
			PickPoint = new StairPlanPoint(0.5 * (num6 + num7), num8),
			ShelfPoint = new StairPlanPoint(0.5 * (num6 + num7) - 160.0, 0.0 - hLd - 140.0),
			CircleOnRight = flag
		});
		double num10 = uKneeBot + num3;
		double num11 = uKneeBot + hs - num3;
		list.Add(new StairPlanPoint(num10 + num4, num9 - num4));
		list.Add(new StairPlanPoint(num11 - num4, num9 - num4));
		list.Add(new StairPlanPoint(num10 + num4, num8 + num4));
		list.Add(new StairPlanPoint(num11 - num4, num8 + num4));
		int num12 = num5 / 2;
		for (int i = 0; i < num5; i++)
		{
			double num13 = uKneeBot + (double)i * treadMm;
			double num14 = uKneeBot + (double)(i + 1) * treadMm;
			double num15 = (double)i * actualRiserMm;
			double num16 = (double)(i + 1) * actualRiserMm;
			double num17 = num13 + num3;
			double num18 = num13 + hs - num3;
			double num19 = ((i <= 0) ? (0.0 - hLd + num3) : (num15 - hs + num3));
			double num20 = num16 - num3;
			stairSectionData_0.LongitudinalBars.Add(new StairPlanRebarOverride
			{
				Mark = mark2,
				DiameterMm = int_1,
				SpacingMm = double_1,
				Role = "ZIGZAG_STIRRUP",
				DistributionWidthMm = num,
				Points = new List<StairPlanPoint>
				{
					new StairPlanPoint(num17, num19),
					new StairPlanPoint(num18, num19),
					new StairPlanPoint(num18, num20),
					new StairPlanPoint(num17, num20),
					new StairPlanPoint(num17, num19)
				},
				PickPoint = new StairPlanPoint(num17, 0.5 * (num19 + num20)),
				ShelfPoint = new StairPlanPoint(num13 - 210.0, num16 + 175.0),
				CircleOnRight = flag
			});
			double num21 = num13 + num2;
			double num22 = num14 + hs - num2;
			double num23 = num16 - hs + num2;
			double num24 = num16 - num2;
			stairSectionData_0.LongitudinalBars.Add(new StairPlanRebarOverride
			{
				Mark = mark,
				DiameterMm = int_0,
				SpacingMm = double_0,
				Role = "ZIGZAG_STIRRUP",
				DistributionWidthMm = num,
				Points = new List<StairPlanPoint>
				{
					new StairPlanPoint(num21, num23),
					new StairPlanPoint(num22, num23),
					new StairPlanPoint(num22, num24),
					new StairPlanPoint(num21, num24),
					new StairPlanPoint(num21, num23)
				},
				PickPoint = new StairPlanPoint(0.5 * (num21 + num22), num24),
				ShelfPoint = new StairPlanPoint(num13 - 150.0, num16 + 85.0),
				CircleOnRight = flag
			});
			StairPlanPoint stairPlanPoint = new StairPlanPoint(num17 + num4, num20 - num4);
			StairPlanPoint stairPlanPoint2 = new StairPlanPoint(num18 - num4, num20 - num4);
			StairPlanPoint stairPlanPoint3 = new StairPlanPoint(num17 + num4, num23 + num4);
			StairPlanPoint stairPlanPoint4 = new StairPlanPoint(num18 - num4, num23 + num4);
			double num25 = num14 + num3;
			double num26 = num14 + hs - num3;
			StairPlanPoint stairPlanPoint5 = new StairPlanPoint(num25 + num4, num24 - num4);
			StairPlanPoint stairPlanPoint6 = new StairPlanPoint(num26 - num4, num24 - num4);
			StairPlanPoint stairPlanPoint7 = new StairPlanPoint(num25 + num4, num23 + num4);
			StairPlanPoint stairPlanPoint8 = new StairPlanPoint(num26 - num4, num23 + num4);
			list.AddRange(new StairPlanPoint[8] { stairPlanPoint, stairPlanPoint2, stairPlanPoint3, stairPlanPoint4, stairPlanPoint5, stairPlanPoint6, stairPlanPoint7, stairPlanPoint8 });
			if (i == num12)
			{
				list2.Add(stairPlanPoint5);
				list2.Add(stairPlanPoint7);
			}
		}
		if (!stairSectionData_0.TopStepAtFloorLevel)
		{
			double x = uKneeTop + num3;
			double x2 = uKneeTop + hs - num3;
			double num27 = zTopFlight - hs + num3;
			double num28 = rise - num3;
			stairSectionData_0.LongitudinalBars.Add(new StairPlanRebarOverride
			{
				Mark = mark2,
				DiameterMm = int_1,
				SpacingMm = double_1,
				Role = "ZIGZAG_STIRRUP",
				DistributionWidthMm = num,
				Points = new List<StairPlanPoint>
				{
					new StairPlanPoint(x, num27),
					new StairPlanPoint(x2, num27),
					new StairPlanPoint(x2, num28),
					new StairPlanPoint(x, num28),
					new StairPlanPoint(x, num27)
				},
				PickPoint = new StairPlanPoint(x, 0.5 * (num27 + num28)),
				ShelfPoint = new StairPlanPoint(uKneeTop - 180.0, rise + 120.0),
				CircleOnRight = flag
			});
		}
		double num29 = uKneeTop + num2;
		double num30 = uEnd - num2;
		double y = rise - hLd + num2;
		double y2 = rise - num2;
		stairSectionData_0.LongitudinalBars.Add(new StairPlanRebarOverride
		{
			Mark = mark,
			DiameterMm = int_0,
			SpacingMm = double_0,
			Role = "ZIGZAG_STIRRUP",
			DistributionWidthMm = num,
			Points = new List<StairPlanPoint>
			{
				new StairPlanPoint(num29, y),
				new StairPlanPoint(num30, y),
				new StairPlanPoint(num30, y2),
				new StairPlanPoint(num29, y2),
				new StairPlanPoint(num29, y)
			},
			PickPoint = new StairPlanPoint(0.5 * (num29 + num30), y2),
			ShelfPoint = new StairPlanPoint(0.5 * (num29 + num30) - 140.0, rise + 165.0),
			CircleOnRight = flag
		});
		int num31 = Math.Max(150, CKDcaZhpOPT(treadMm + hs - 2.0 * num2));
		int num32 = Math.Max(60, CKDcaZhpOPT(hs - 2.0 * num2));
		int num33 = Math.Max(60, CKDcaZhpOPT(hs - 2.0 * num3));
		int num34 = Math.Max(120, CKDcaZhpOPT(actualRiserMm + hs - 2.0 * num3));
		int num35 = Math.Max(2, (int)Math.Floor((num - 2.0 * num2) / Math.Max(50.0, double_0)) + 1);
		list_0.Add(new StairRebarScheduleRow
		{
			ComponentName = string_0,
			Mark = mark,
			ShapeBlockName = "HT_22",
			SegmentLengthsMm = new List<int> { num31, num32, 50 },
			DiameterMm = int_0,
			LengthPerBarMm = 2 * (num31 + num32) + 100,
			CountPerComponent = num35 * (num5 + 2),
			ComponentCount = 1,
			Note = "Đai ngang mặt bậc Ziczac (" + stairSectionData_0.SectionTitle + ")",
			PreviewPoints = new List<StairPlanPoint>
			{
				new StairPlanPoint(0.0, 0.0),
				new StairPlanPoint(num31, 0.0),
				new StairPlanPoint(num31, num32),
				new StairPlanPoint(0.0, num32),
				new StairPlanPoint(0.0, 0.0)
			}
		});
		list_0.Add(new StairRebarScheduleRow
		{
			ComponentName = string_0,
			Mark = mark2,
			ShapeBlockName = "HT_22",
			SegmentLengthsMm = new List<int> { num34, num33, 50 },
			DiameterMm = int_1,
			LengthPerBarMm = 2 * (num34 + num33) + 100,
			CountPerComponent = num35 * (num5 + 1),
			ComponentCount = 1,
			Note = "Đai đứng cổ bậc Ziczac (" + stairSectionData_0.SectionTitle + ")",
			PreviewPoints = new List<StairPlanPoint>
			{
				new StairPlanPoint(0.0, 0.0),
				new StairPlanPoint(num34, 0.0),
				new StairPlanPoint(num34, num33),
				new StairPlanPoint(0.0, num33),
				new StairPlanPoint(0.0, 0.0)
			}
		});
		List<StairPlanPoint> list3 = ((list2.Count < 1) ? list.Take(1).ToList() : new List<StairPlanPoint> { list2[0] });
		int num36 = Math.Max(400, CKDcaZhpOPT(num - 2.0 * num2));
		stairSectionData_0.DistributionGroups.Add(new StairSectionRebarOverride
		{
			Mark = mark3,
			DiameterMm = int_2,
			SpacingMm = double_2,
			BarLengthMm = num36,
			LayerSide = "ZIGZAG",
			ZoneRole = "FLIGHT",
			Note = "Thép góc bậc Ziczac (" + stairSectionData_0.SectionTitle + ")",
			DotCenters = list,
			PickPoints = list3,
			ShelfPoint = new StairPlanPoint(list3[0].X + 190.0, list3[0].Y - 150.0),
			CircleOnRight = !flag
		});
		list_0.Add(new StairRebarScheduleRow
		{
			ComponentName = string_0,
			Mark = mark3,
			ShapeBlockName = "HT_01",
			SegmentLengthsMm = new List<int> { num36 },
			DiameterMm = int_2,
			LengthPerBarMm = num36,
			CountPerComponent = Math.Max(4, list.Count),
			ComponentCount = 1,
			Note = "Thép phân bố góc bậc Ziczac (" + stairSectionData_0.SectionTitle + ")",
			PreviewPoints = new List<StairPlanPoint>
			{
				new StairPlanPoint(0.0, 0.0),
				new StairPlanPoint(num36, 0.0)
			}
		});
	}

	private static void HQtcali4jQ4(StairLayout stairLayout_0, object object_1, Stair2DRebarConfig stair2DRebarConfig_0, object object_2, ref int int_0, List<StairRebarScheduleRow> list_0)
	{
		StairDrawingBuilder.HdDca5Ydg7m(stairLayout_0, stair2DRebarConfig_0, int_0, out var ilfscAebLjMWyAgdBfn7_, out var mkMtV9eDO7Y2053Mysc3_);
		if (ilfscAebLjMWyAgdBfn7_ == null || mkMtV9eDO7Y2053Mysc3_ == null || mkMtV9eDO7Y2053Mysc3_.PulloutBars == null)
		{
			return;
		}
		string text = ((!string.IsNullOrWhiteSpace(ilfscAebLjMWyAgdBfn7_.BeamName)) ? ilfscAebLjMWyAgdBfn7_.BeamName.Trim() : "DCN");
		int componentCount = Math.Max(1, ilfscAebLjMWyAgdBfn7_.BeamCount);
		foreach (PolylineBeamBarPath pulloutBar in mkMtV9eDO7Y2053Mysc3_.PulloutBars)
		{
			if (pulloutBar == null)
			{
				continue;
			}
			int barMark = pulloutBar.BarMark;
			if (barMark >= int_0)
			{
				int_0 = barMark + 1;
			}
			if (!pulloutBar.IsStirrup)
			{
				List<StairPlanPoint> list = F5hca9RdJqJ((pulloutBar.Points2D ?? new List<DamGayKhuc2DVec2>()).Select((DamGayKhuc2DVec2 p) => new StairPlanPoint(p.X, p.Y)).ToList());
				Giecaxgcmp2(list, out var string_, out var list_1, out var int_1, out var int_2);
				if (pulloutBar.SegmentLengthsMm != null && pulloutBar.SegmentLengthsMm.Count == list_1.Count)
				{
					list_1 = pulloutBar.SegmentLengthsMm.Select((double x) => Math.Max(10, (int)Math.Round(x))).ToList();
				}
				int lengthPerBarMm;
				if (list_1 != null && list_1.Count > 0)
				{
					lengthPerBarMm = list_1.Sum();
				}
				else
				{
					lengthPerBarMm = ((pulloutBar.TotalLengthMm <= 10.0) ? int_2 : ((int)Math.Round(pulloutBar.TotalLengthMm)));
				}
				list_0.Add(new StairRebarScheduleRow
				{
					ComponentName = text,
					Mark = barMark,
					ShapeBlockName = string_,
					SegmentLengthsMm = list_1,
					AngleDeg = int_1,
					DiameterMm = pulloutBar.DiameterMm,
					LengthPerBarMm = lengthPerBarMm,
					CountPerComponent = Math.Max(1, pulloutBar.CountPerBeam),
					ComponentCount = componentCount,
					Note = pulloutBar.RoleLabel + " (" + text + ")",
					PreviewPoints = list
				});
			}
			else
			{
				int num = Math.Max(80, (int)Math.Round(pulloutBar.StirrupWidthMm));
				int num2 = Math.Max(100, (int)Math.Round(pulloutBar.StirrupHeightMm));
				int item = ((pulloutBar.SegmentLengthsMm != null && pulloutBar.SegmentLengthsMm.Count >= 3) ? ((int)Math.Round(pulloutBar.SegmentLengthsMm[2])) : Math.Max(75, 10 * pulloutBar.DiameterMm));
				list_0.Add(new StairRebarScheduleRow
				{
					ComponentName = text,
					Mark = barMark,
					ShapeBlockName = "HT_22",
					SegmentLengthsMm = new List<int> { num, num2, item },
					DiameterMm = pulloutBar.DiameterMm,
					LengthPerBarMm = Math.Max(200, (int)Math.Round(pulloutBar.TotalLengthMm)),
					CountPerComponent = Math.Max(1, pulloutBar.CountPerBeam),
					ComponentCount = componentCount,
					Note = pulloutBar.RoleLabel + " (" + text + ")",
					PreviewPoints = new List<StairPlanPoint>
					{
						new StairPlanPoint(0.0, 0.0),
						new StairPlanPoint(num, 0.0),
						new StairPlanPoint(num, num2),
						new StairPlanPoint(0.0, num2),
						new StairPlanPoint(0.0, 0.0)
					}
				});
			}
		}
	}

	private static StairRebarScheduleRow NZYcaMX5uvj(string string_0, StairPlanRebarOverride stairPlanRebarOverride_0)
	{
		List<StairPlanPoint> list = F5hca9RdJqJ(stairPlanRebarOverride_0.Points);
		Giecaxgcmp2(list, out var string_1, out var list_, out var int_, out var int_2);
		int countPerComponent = ((stairPlanRebarOverride_0.OverrideCount <= 0) ? Math.Max(2, (int)Math.Floor((stairPlanRebarOverride_0.DistributionWidthMm - 40.0) / Math.Max(50.0, stairPlanRebarOverride_0.SpacingMm)) + 1) : stairPlanRebarOverride_0.OverrideCount);
		return new StairRebarScheduleRow
		{
			ComponentName = string_0,
			Mark = stairPlanRebarOverride_0.Mark,
			ShapeBlockName = string_1,
			SegmentLengthsMm = list_,
			AngleDeg = int_,
			DiameterMm = stairPlanRebarOverride_0.DiameterMm,
			LengthPerBarMm = int_2,
			CountPerComponent = countPerComponent,
			ComponentCount = 1,
			Note = stairPlanRebarOverride_0.Note,
			PreviewPoints = list
		};
	}

	public static List<StairPlanPoint> F5hca9RdJqJ(IReadOnlyList<StairPlanPoint> ireadOnlyList_0, double double_0 = 2.5)
	{
		List<StairPlanPoint> list = new List<StairPlanPoint>();
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			return list;
		}
		List<StairPlanPoint> list2 = new List<StairPlanPoint>
		{
			new StairPlanPoint(ireadOnlyList_0[0].X, ireadOnlyList_0[0].Y)
		};
		for (int i = 1; i < ireadOnlyList_0.Count; i++)
		{
			double num = ireadOnlyList_0[i].X - list2[list2.Count - 1].X;
			double num2 = ireadOnlyList_0[i].Y - list2[list2.Count - 1].Y;
			if (!(Math.Sqrt(num * num + num2 * num2) < 5.0))
			{
				list2.Add(new StairPlanPoint(ireadOnlyList_0[i].X, ireadOnlyList_0[i].Y));
			}
		}
		if (list2.Count > 2)
		{
			double num3 = Math.Cos(double_0 * Math.PI / 180.0);
			list.Add(list2[0]);
			for (int j = 1; j + 1 < list2.Count; j++)
			{
				StairPlanPoint stairPlanPoint = list[list.Count - 1];
				StairPlanPoint stairPlanPoint2 = list2[j];
				StairPlanPoint stairPlanPoint3 = list2[j + 1];
				double num4 = stairPlanPoint2.X - stairPlanPoint.X;
				double num5 = stairPlanPoint2.Y - stairPlanPoint.Y;
				double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
				double num7 = stairPlanPoint3.X - stairPlanPoint2.X;
				double num8 = stairPlanPoint3.Y - stairPlanPoint2.Y;
				double num9 = Math.Sqrt(num7 * num7 + num8 * num8);
				if (!(num6 >= 5.0) || !(num9 >= 5.0) || !((num4 * num7 + num5 * num8) / (num6 * num9) >= num3))
				{
					list.Add(stairPlanPoint2);
				}
			}
			list.Add(list2[list2.Count - 1]);
			return list;
		}
		return list2;
	}

	public static void Giecaxgcmp2(IReadOnlyList<StairPlanPoint> ireadOnlyList_0, out string string_0, out List<int> list_0, out int int_0, out int int_1)
	{
		list_0 = new List<int>();
		int_0 = 0;
		int_1 = 0;
		string_0 = "HT_01";
		List<StairPlanPoint> list = F5hca9RdJqJ(ireadOnlyList_0);
		if (list == null || list.Count < 2)
		{
			list_0.Add(1000);
			int_1 = 1000;
			return;
		}
		double num = 0.0;
		List<double> list2 = new List<double>();
		for (int i = 0; i + 1 < list.Count; i++)
		{
			double num2 = list[i + 1].X - list[i].X;
			double num3 = list[i + 1].Y - list[i].Y;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (num4 >= 5.0)
			{
				int num5 = CKDcaZhpOPT(num4);
				list_0.Add(num5);
				num += (double)num5;
				double num6 = Math.Atan2(Math.Abs(num3), Math.Abs(num2)) * 180.0 / Math.PI;
				if (!(num6 <= 8.0) && num6 < 82.0 && int_0 == 0)
				{
					int_0 = (int)Math.Round(num6);
				}
				list2.Add(num6);
			}
		}
		int_1 = hlmcaPYGWXv(num);
		int count = list_0.Count;
		if (count > 1)
		{
			switch (count)
			{
			default:
				string_0 = "HT_KXD";
				break;
			case 2:
				string_0 = ((int_0 <= 0) ? "HT_02" : "HT_03");
				break;
			case 3:
			{
				bool flag2 = !(list2[0] <= 82.0) && list2[2] <= 82.0;
				bool flag3 = list2.Any((double a) => a > 82.0);
				if (int_0 <= 0)
				{
					string_0 = "HT_04";
				}
				else
				{
					ref string reference = ref string_0;
					string text;
					if (flag2)
					{
						text = "HT_06";
					}
					else
					{
						text = ((!flag3) ? "HT_09" : "HT_KXD");
					}
					reference = text;
				}
				break;
			}
			case 4:
			{
				bool flag = !(list2[0] <= 82.0) && list2[3] <= 82.0;
				if (int_0 <= 0)
				{
					string_0 = ((!flag) ? "HT_KXD" : "HT_10");
				}
				else
				{
					string_0 = ((!flag) ? "HT_KXD" : "HT_11");
				}
				break;
			}
			}
		}
		else
		{
			string_0 = "HT_01";
		}
	}

	public static List<string> pNFcamQa6xt(string string_0, int int_0)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrWhiteSpace(string_0) || int_0 <= 1)
		{
			return list;
		}
		int num = string_0.IndexOf(':');
		if (num <= 3 || num + 1 >= string_0.Length)
		{
			return list;
		}
		string text = string_0.Substring(0, num).Trim();
		string a = string_0.Substring(num + 1).Trim();
		if (text.StartsWith("MC_", StringComparison.OrdinalIgnoreCase))
		{
			if (!int.TryParse(text.Substring(3), out var result) || result < 1 || result > int_0)
			{
				return list;
			}
			if (result < int_0)
			{
				int value = result + 1;
				if (!string.Equals(a, "BOT_LANDING_TOP", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(a, "TOP_RIGHT", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "TOP_FLIGHT", StringComparison.OrdinalIgnoreCase))
					{
						list.Add($"MC_{value}:DIST_LD1_TOP");
					}
					else if (!string.Equals(a, "DIST_LD2_BOT", StringComparison.OrdinalIgnoreCase))
					{
						if (string.Equals(a, "DIST_LD2_TOP", StringComparison.OrdinalIgnoreCase))
						{
							list.Add($"MC_{value}:TOP_LANDING_BOT");
						}
					}
					else
					{
						list.Add($"MC_{value}:BOT_LANDING_BOT");
						list.Add($"MC_{value}:BOT_FLIGHT");
					}
				}
				else
				{
					list.Add($"MC_{value}:DIST_LD1_BOT");
				}
			}
			if (result > 1)
			{
				int value2 = result - 1;
				if (!string.Equals(a, "DIST_LD1_BOT", StringComparison.OrdinalIgnoreCase))
				{
					if (!string.Equals(a, "DIST_LD1_TOP", StringComparison.OrdinalIgnoreCase))
					{
						if (!string.Equals(a, "BOT_LANDING_BOT", StringComparison.OrdinalIgnoreCase))
						{
							if (string.Equals(a, "TOP_LANDING_BOT", StringComparison.OrdinalIgnoreCase))
							{
								list.Add($"MC_{value2}:DIST_LD2_TOP");
							}
						}
						else
						{
							list.Add($"MC_{value2}:DIST_LD2_BOT");
						}
					}
					else
					{
						list.Add($"MC_{value2}:TOP_RIGHT");
						list.Add($"MC_{value2}:TOP_FLIGHT");
					}
				}
				else
				{
					list.Add($"MC_{value2}:BOT_LANDING_TOP");
				}
			}
			return list;
		}
		return list;
	}

	public static List<string> hVFcajMrPOh(string string_0, IList<StairSectionData> ilist_0)
	{
		List<string> list = new List<string>();
		int num = ilist_0?.Count ?? 0;
		if (string.IsNullOrWhiteSpace(string_0) || num <= 1)
		{
			return list;
		}
		int num2 = string_0.IndexOf(':');
		if (num2 <= 3 || num2 + 1 >= string_0.Length)
		{
			return list;
		}
		string text = string_0.Substring(0, num2).Trim();
		string a = string_0.Substring(num2 + 1).Trim();
		if (text.StartsWith("MC_", StringComparison.OrdinalIgnoreCase))
		{
			if (!int.TryParse(text.Substring(3), out var xryhCKs34Qe) || xryhCKs34Qe < 1 || xryhCKs34Qe > num)
			{
				return list;
			}
			StairSectionData stairSectionData2 = ilist_0.FirstOrDefault((StairSectionData s) => s != null && s.SectionIndex == xryhCKs34Qe);
			if (xryhCKs34Qe < num)
			{
				int tM5hC4NB6wR = xryhCKs34Qe + 1;
				StairSectionData stairSectionData3 = ilist_0.FirstOrDefault((StairSectionData s) => s != null && s.SectionIndex == tM5hC4NB6wR);
				bool flag = stairSectionData3?.LongitudinalBars != null && stairSectionData3.LongitudinalBars.Any((StairPlanRebarOverride b) => b != null && string.Equals(b.Role, "BOT_LANDING_BOT", StringComparison.OrdinalIgnoreCase));
				if (!string.Equals(a, "BOT_LANDING_TOP", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(a, "TOP_RIGHT", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "TOP_FLIGHT", StringComparison.OrdinalIgnoreCase))
					{
						list.Add($"MC_{tM5hC4NB6wR}:DIST_LD1_TOP");
					}
					else if (!string.Equals(a, "DIST_LD2_BOT", StringComparison.OrdinalIgnoreCase))
					{
						if (string.Equals(a, "DIST_LD2_TOP", StringComparison.OrdinalIgnoreCase))
						{
							list.Add($"MC_{tM5hC4NB6wR}:TOP_LANDING_BOT");
						}
					}
					else if (!flag)
					{
						list.Add($"MC_{tM5hC4NB6wR}:BOT_FLIGHT");
					}
					else
					{
						list.Add($"MC_{tM5hC4NB6wR}:BOT_LANDING_BOT");
					}
				}
				else
				{
					list.Add($"MC_{tM5hC4NB6wR}:DIST_LD1_BOT");
				}
			}
			if (xryhCKs34Qe > 1)
			{
				int YSohCkqnRmA = xryhCKs34Qe - 1;
				StairSectionData stairSectionData4 = ilist_0.FirstOrDefault((StairSectionData s) => s != null && s.SectionIndex == YSohCkqnRmA);
				bool flag2 = stairSectionData4?.LongitudinalBars != null && stairSectionData4.LongitudinalBars.Any((StairPlanRebarOverride b) => b != null && string.Equals(b.Role, "TOP_RIGHT", StringComparison.OrdinalIgnoreCase));
				bool flag3 = stairSectionData2?.LongitudinalBars != null && stairSectionData2.LongitudinalBars.Any((StairPlanRebarOverride b) => b != null && string.Equals(b.Role, "BOT_LANDING_BOT", StringComparison.OrdinalIgnoreCase));
				if (!string.Equals(a, "DIST_LD1_BOT", StringComparison.OrdinalIgnoreCase))
				{
					if (!string.Equals(a, "DIST_LD1_TOP", StringComparison.OrdinalIgnoreCase))
					{
						if (!string.Equals(a, "BOT_LANDING_BOT", StringComparison.OrdinalIgnoreCase))
						{
							if (!string.Equals(a, "BOT_FLIGHT", StringComparison.OrdinalIgnoreCase) || flag3 || !((stairSectionData2?.BotLandingLengthMm ?? 0.0) > 50.0))
							{
								if (string.Equals(a, "TOP_LANDING_BOT", StringComparison.OrdinalIgnoreCase))
								{
									list.Add($"MC_{YSohCkqnRmA}:DIST_LD2_TOP");
								}
							}
							else
							{
								list.Add($"MC_{YSohCkqnRmA}:DIST_LD2_BOT");
							}
						}
						else
						{
							list.Add($"MC_{YSohCkqnRmA}:DIST_LD2_BOT");
						}
					}
					else
					{
						list.Add((!flag2) ? $"MC_{YSohCkqnRmA}:TOP_FLIGHT" : $"MC_{YSohCkqnRmA}:TOP_RIGHT");
					}
				}
				else
				{
					list.Add($"MC_{YSohCkqnRmA}:BOT_LANDING_TOP");
				}
			}
			return list;
		}
		return list;
	}

	public static void aKBcaNBeyeu(StairSectionData stairSectionData_0, int int_0, string string_0, bool bool_0, double double_0, out string string_1, out string string_2, out string string_3, out double double_1)
	{
		string_1 = "BOT";
		string_2 = ((!bool_0) ? "L1_OUTER" : "L2_INNER");
		string_3 = "FLIGHT";
		double_1 = stairSectionData_0?.ElevStartMm ?? 0.0;
		if (stairSectionData_0 != null && !string.IsNullOrWhiteSpace(string_0))
		{
			double num = Math.Max(15.0, Math.Min(50.0, double_0));
			double num2 = ((stairSectionData_0.BotLandingThicknessMm <= 50.0) ? Math.Max(100.0, stairSectionData_0.WaistThicknessMm) : stairSectionData_0.BotLandingThicknessMm);
			double num3 = ((!(stairSectionData_0.ActualRiserMm <= 50.0)) ? stairSectionData_0.ActualRiserMm : 165.0);
			bool flag = stairSectionData_0.HasWinderBot && stairSectionData_0.BotLandingLengthMm > 20.0 && !stairSectionData_0.IsZigzag;
			int num4 = Math.Max(2, stairSectionData_0.WinderStepsCount);
			double num5;
			if (flag)
			{
				num5 = ((!(stairSectionData_0.WinderDropBotMm <= 1.0)) ? stairSectionData_0.WinderDropBotMm : ((double)(num4 - 1) * num3));
			}
			else
			{
				num5 = 0.0;
			}
			double num6 = 9.0;
			bool flag2 = stairSectionData_0.SectionIndex > 1 && int_0 > 1;
			double num7 = stairSectionData_0.ElevStartMm - num5;
			double num8 = num7 - num2;
			double elevEndMm = stairSectionData_0.ElevEndMm;
			double num9 = elevEndMm - num2;
			string text = string_0.Trim().ToUpperInvariant();
			switch (text)
			{
			case "DIST_LD2_TOP":
				string_3 = "LD2";
				string_1 = "TOP";
				string_2 = "L2_INNER";
				double_1 = elevEndMm - num - num6;
				break;
			case "DIST_LD2_BOT":
				string_3 = "LD2";
				string_1 = "BOT";
				string_2 = "L2_INNER";
				double_1 = num9 + num + num6;
				break;
			case "DIST_FL_TOP_RIGHT":
			case "DIST_FL_TOP":
			case "DIST_FL_TOP_LEFT":
			case "TOP_LEFT":
				string_3 = "FLIGHT";
				string_1 = "TOP";
				string_2 = (text.StartsWith("DIST_", StringComparison.OrdinalIgnoreCase) ? "L2_INNER" : "L1_OUTER");
				double_1 = 0.5 * (stairSectionData_0.ElevStartMm + stairSectionData_0.ElevEndMm);
				break;
			default:
				string_3 = "FLIGHT";
				string_1 = ((text.IndexOf("TOP", StringComparison.OrdinalIgnoreCase) < 0) ? "BOT" : "TOP");
				string_2 = "L1_OUTER";
				double_1 = stairSectionData_0.ElevStartMm;
				break;
			case "TOP_LANDING_BOT":
				string_3 = "LD1";
				string_1 = "TOP";
				string_2 = (flag2 ? "L2_INNER" : "L1_OUTER");
				double_1 = num7 - num - ((!flag2) ? 0.0 : num6);
				break;
			case "TOP_RIGHT":
			case "TOP_FLIGHT":
				string_3 = "LD2";
				string_1 = "TOP";
				string_2 = "L1_OUTER";
				double_1 = elevEndMm - num;
				break;
			case "BOT_LANDING_BOT":
				string_3 = "LD1";
				string_1 = "BOT";
				string_2 = (flag2 ? "L2_INNER" : "L1_OUTER");
				double_1 = num8 + num + (flag2 ? num6 : 0.0);
				break;
			case "DIST_FL_BOT":
				string_3 = "FLIGHT";
				string_1 = "BOT";
				string_2 = "L2_INNER";
				double_1 = 0.5 * (stairSectionData_0.ElevStartMm + stairSectionData_0.ElevEndMm);
				break;
			case "DIST_LD1_BOT":
				string_3 = "LD1";
				string_1 = "BOT";
				string_2 = ((!flag2) ? "L2_INNER" : "L1_OUTER");
				double_1 = num8 + num + ((!flag2) ? num6 : 0.0);
				break;
			case "BOT_LANDING_TOP":
				string_3 = "LD2";
				string_1 = "BOT";
				string_2 = "L1_OUTER";
				double_1 = num9 + num;
				break;
			case "BOT_FLIGHT":
			{
				bool flag3 = flag2 && !flag && stairSectionData_0.BotLandingLengthMm > 50.0;
				string_3 = ((!flag3) ? "FLIGHT" : "LD1");
				string_1 = "BOT";
				string_2 = ((!flag3) ? "L1_OUTER" : "L2_INNER");
				double_1 = ((!flag3) ? (0.5 * (stairSectionData_0.ElevStartMm + stairSectionData_0.ElevEndMm)) : (num8 + num + num6));
				break;
			}
			case "DIST_LD1_TOP":
				string_3 = "LD1";
				string_1 = "TOP";
				string_2 = (flag2 ? "L1_OUTER" : "L2_INNER");
				double_1 = num7 - num - ((!flag2) ? num6 : 0.0);
				break;
			}
		}
	}

	private static void Trrcacf3lcM(Stair2DRebarConfig stair2DRebarConfig_0, StairSectionData stairSectionData_0, int int_0, StairPlanRebarOverride stairPlanRebarOverride_0)
	{
		if (stairSectionData_0 == null || stairPlanRebarOverride_0 == null)
		{
			return;
		}
		stairPlanRebarOverride_0.OverrideKey = $"MC_{stairSectionData_0.SectionIndex}:{stairPlanRebarOverride_0.Role}";
		Stair2DRebarItemOverride stair2DRebarItemOverride = stair2DRebarConfig_0?.GetRebarItemOverride(stairPlanRebarOverride_0.OverrideKey);
		bool flag = false;
		bool flag2 = false;
		if (stair2DRebarItemOverride != null)
		{
			if (stair2DRebarItemOverride.DiameterMm >= 6)
			{
				stairPlanRebarOverride_0.DiameterMm = stair2DRebarItemOverride.DiameterMm;
				flag = true;
			}
			if (!(stair2DRebarItemOverride.SpacingMm < 50.0))
			{
				stairPlanRebarOverride_0.SpacingMm = stair2DRebarItemOverride.SpacingMm;
				flag2 = true;
			}
			if (stair2DRebarItemOverride.CustomPoints != null && stairPlanRebarOverride_0.Points != null && stair2DRebarItemOverride.CustomPoints.Count == stairPlanRebarOverride_0.Points.Count)
			{
				stairPlanRebarOverride_0.Points = stair2DRebarItemOverride.CustomPoints.Select((StairPlanPoint p) => new StairPlanPoint(p.X, p.Y)).ToList();
				stairPlanRebarOverride_0.PickPoint = pbnca3XvDF1(stairPlanRebarOverride_0.PickPoint, stairPlanRebarOverride_0.Points);
			}
		}
		if ((flag && flag2) || stair2DRebarConfig_0 == null || int_0 <= 1 || string.Equals(stairPlanRebarOverride_0.Role, "BOT_FLIGHT", StringComparison.OrdinalIgnoreCase) || string.Equals(stairPlanRebarOverride_0.Role, "TOP_FLIGHT", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		List<string> list = pNFcamQa6xt(stairPlanRebarOverride_0.OverrideKey, int_0);
		for (int num = 0; num < list.Count; num++)
		{
			Stair2DRebarItemOverride rebarItemOverride = stair2DRebarConfig_0.GetRebarItemOverride(list[num]);
			if (rebarItemOverride != null)
			{
				if (!flag && rebarItemOverride.DiameterMm >= 6)
				{
					stairPlanRebarOverride_0.DiameterMm = rebarItemOverride.DiameterMm;
					flag = true;
				}
				if (!flag2 && !(rebarItemOverride.SpacingMm < 50.0))
				{
					stairPlanRebarOverride_0.SpacingMm = rebarItemOverride.SpacingMm;
					flag2 = true;
				}
				if (flag & flag2)
				{
					break;
				}
			}
		}
	}

	private static void x64caT1lPKw(Stair2DRebarConfig stair2DRebarConfig_0, StairSectionData stairSectionData_0, int int_0, string string_0, int int_1, double double_0, out string string_1, out int int_2, out double double_1)
	{
		string_1 = $"MC_{stairSectionData_0?.SectionIndex ?? 1}:{string_0}";
		int_2 = int_1;
		double_1 = double_0;
		Stair2DRebarItemOverride stair2DRebarItemOverride = stair2DRebarConfig_0?.GetRebarItemOverride(string_1);
		bool flag = false;
		bool flag2 = false;
		if (stair2DRebarItemOverride != null)
		{
			if (stair2DRebarItemOverride.DiameterMm >= 6)
			{
				int_2 = stair2DRebarItemOverride.DiameterMm;
				flag = true;
			}
			if (stair2DRebarItemOverride.SpacingMm >= 50.0)
			{
				double_1 = stair2DRebarItemOverride.SpacingMm;
				flag2 = true;
			}
		}
		if ((flag && flag2) || stair2DRebarConfig_0 == null || int_0 <= 1 || string_0 == null || !string_0.StartsWith("DIST_LD", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		List<string> list = pNFcamQa6xt(string_1, int_0);
		for (int i = 0; i < list.Count; i++)
		{
			Stair2DRebarItemOverride rebarItemOverride = stair2DRebarConfig_0.GetRebarItemOverride(list[i]);
			if (rebarItemOverride != null)
			{
				if (!flag && rebarItemOverride.DiameterMm >= 6)
				{
					int_2 = rebarItemOverride.DiameterMm;
					flag = true;
				}
				if (!flag2 && rebarItemOverride.SpacingMm >= 50.0)
				{
					double_1 = rebarItemOverride.SpacingMm;
					flag2 = true;
				}
				if (flag & flag2)
				{
					break;
				}
			}
		}
	}

	private static StairPlanPoint pbnca3XvDF1(StairPlanPoint stairPlanPoint_0, IReadOnlyList<StairPlanPoint> ireadOnlyList_0)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			return stairPlanPoint_0;
		}
		if (ireadOnlyList_0.Count != 1)
		{
			double num = double.MaxValue;
			StairPlanPoint result = stairPlanPoint_0;
			for (int i = 0; i + 1 < ireadOnlyList_0.Count; i++)
			{
				double x = ireadOnlyList_0[i].X;
				double y = ireadOnlyList_0[i].Y;
				double x2 = ireadOnlyList_0[i + 1].X;
				double y2 = ireadOnlyList_0[i + 1].Y;
				double num2 = x2 - x;
				double num3 = y2 - y;
				double num4 = num2 * num2 + num3 * num3;
				double num5 = ((num4 <= 1E-06) ? 0.0 : Math.Max(0.0, Math.Min(1.0, ((stairPlanPoint_0.X - x) * num2 + (stairPlanPoint_0.Y - y) * num3) / num4)));
				double num6 = x + num5 * num2;
				double num7 = y + num5 * num3;
				double num8 = (stairPlanPoint_0.X - num6) * (stairPlanPoint_0.X - num6) + (stairPlanPoint_0.Y - num7) * (stairPlanPoint_0.Y - num7);
				if (!(num8 >= num))
				{
					num = num8;
					result = new StairPlanPoint(num6, num7);
				}
			}
			return result;
		}
		return new StairPlanPoint(ireadOnlyList_0[0].X, ireadOnlyList_0[0].Y);
	}

	private static int CKDcaZhpOPT(double double_0)
	{
		return Math.Max(10, (int)(Math.Round(double_0 / 5.0) * 5.0));
	}

	private static int hlmcaPYGWXv(double double_0)
	{
		return Math.Max(50, (int)(Math.Round(double_0 / 10.0) * 10.0));
	}

	private static double EyLcaRBh1h4(double double_0)
	{
		return Math.Round(double_0 / 50.0) * 50.0;
	}

	internal static bool GGnqutrH4InPCIm9JN32()
	{
		return tKBqsGrHExwENnqRphZ6 == null;
	}
}

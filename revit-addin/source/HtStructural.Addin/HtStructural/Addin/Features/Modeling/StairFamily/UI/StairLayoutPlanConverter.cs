using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal static class StairLayoutPlanConverter
{
	internal static object kiXsVVrU4IXNDnvmb00B;

	public static StairImportedPlan fL9cYU3EBmA(StairLayout stairLayout_0)
	{
		if (stairLayout_0 == null || stairLayout_0.HasImportedPlan)
		{
			return null;
		}
		try
		{
			List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> list = StairFootprintHelper.nmgcFznFOfo(stairLayout_0);
			if (list == null || list.Count == 0)
			{
				return null;
			}
			List<StairPlanDivision> list2 = new List<StairPlanDivision>();
			List<int> list3 = new List<int>();
			List<int> list4 = new List<int>();
			double actualRiserMm = stairLayout_0.ActualRiserMm;
			int num = 0;
			List<IReadOnlyList<StairStepGeometry>> list5 = pYtcYLFTdSi(stairLayout_0);
			int num2 = 0;
			foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item in list)
			{
				if (!item.l87hx6lLV7q || !item.yCJhxrXVbJg || num2 >= list5.Count)
				{
					int num3 = (item.l87hx6lLV7q ? 1 : Math.Max(1, item.W9chxQ7Wo2v));
					double num4 = item.Depth / (double)num3;
					for (int i = 0; i < num3; i++)
					{
						double double_ = num4 * (double)i;
						tP6cYC6a9Qp(list2, item, double_, (double)num * actualRiserMm);
						if (item.l87hx6lLV7q)
						{
							list3.Add(list2.Count - 1);
						}
						num++;
					}
					continue;
				}
				foreach (StairStepGeometry item2 in list5[num2++])
				{
					if (item2?.PlanPolygon != null && item2.PlanPolygon.Count >= 2)
					{
						list2.Add(new StairPlanDivision
						{
							Start = new StairPlanPoint(item2.PlanPolygon[0].X, item2.PlanPolygon[0].Y),
							End = new StairPlanPoint(item2.PlanPolygon[1].X, item2.PlanPolygon[1].Y),
							ElevationMm = (double)num * actualRiserMm
						});
						list4.Add(list2.Count - 1);
						num++;
					}
				}
			}
			StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK = list[list.Count - 1];
			tP6cYC6a9Qp(list2, xTEcbDhxh0e12LTdepbK, xTEcbDhxh0e12LTdepbK.Depth, (double)num * actualRiserMm);
			if (list2.Count >= 2)
			{
				StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "[PRESET PLAN] {0} o -> {1} duong chia | chieu nghi: [{2}] | re quat: [{3}] | tong co bac {4}", list.Count, list2.Count, string.Join(",", list3), string.Join(",", list4), num));
				return new StairImportedPlan
				{
					SourceKind = StairImportedPlanSource.DetailLine,
					Divisions = list2,
					LandingIntervalIndices = list3,
					WinderIntervalIndices = list4,
					SourceActualRiserMm = actualRiserMm,
					SourceActualTreadMm = stairLayout_0.TreadMm,
					SourceStructuralDepthMm = stairLayout_0.WaistThicknessMm,
					SourceStairWidthMm = stairLayout_0.StairWidthMm,
					SourceFlightCount = stairLayout_0.FlightCount
				};
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private static List<IReadOnlyList<StairStepGeometry>> pYtcYLFTdSi(StairLayout stairLayout_0)
	{
		List<IReadOnlyList<StairStepGeometry>> list = new List<IReadOnlyList<StairStepGeometry>>();
		try
		{
			if (stairLayout_0.Preset != StairPreset.LShapeWinder)
			{
				if (stairLayout_0.Preset == StairPreset.ThreeFlightUWinder)
				{
					ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0);
					if (threeFlightWinderStairGeometry2?.FirstWinderSteps != null)
					{
						list.Add(threeFlightWinderStairGeometry2.FirstWinderSteps);
					}
					if (threeFlightWinderStairGeometry2?.SecondWinderSteps != null)
					{
						list.Add(threeFlightWinderStairGeometry2.SecondWinderSteps);
					}
				}
			}
			else
			{
				TwoFlightStairGeometry twoFlightStairGeometry2 = StairPresetGeometryBuilder.iU6cFeeZVkJ(stairLayout_0);
				if (twoFlightStairGeometry2?.WinderSteps != null)
				{
					list.Add(twoFlightStairGeometry2.WinderSteps);
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static void tP6cYC6a9Qp(List<StairPlanDivision> list_0, object object_1, double double_0, double double_1)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Point point_ = new Point(0.0 - ((StairFootprintHelper.XTEcbDhxh0e12LTdepbK)object_1).Direction.Y, ((StairFootprintHelper.XTEcbDhxh0e12LTdepbK)object_1).Direction.X);
		Point val = StairFootprintHelper.Add(((StairFootprintHelper.XTEcbDhxh0e12LTdepbK)object_1).N2Hhxw1E94J, StairFootprintHelper.wOLcYnsZlWG(((StairFootprintHelper.XTEcbDhxh0e12LTdepbK)object_1).Direction, double_0));
		Point val2 = StairFootprintHelper.gd3cYV9n3Kf(val, StairFootprintHelper.wOLcYnsZlWG(point_, ((StairFootprintHelper.XTEcbDhxh0e12LTdepbK)object_1).Width / 2.0));
		Point val3 = StairFootprintHelper.Add(val, StairFootprintHelper.wOLcYnsZlWG(point_, ((StairFootprintHelper.XTEcbDhxh0e12LTdepbK)object_1).Width / 2.0));
		list_0.Add(new StairPlanDivision
		{
			Start = new StairPlanPoint(val2.X, val2.Y),
			End = new StairPlanPoint(val3.X, val3.Y),
			ElevationMm = double_1
		});
	}

	internal static bool GDxRkErUoYuRDGVTEvj3()
	{
		return kiXsVVrU4IXNDnvmb00B == null;
	}
}

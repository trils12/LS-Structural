using System;
using System.Collections.Generic;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal static class NativeStairGeometryBuilder
{
	private static object C0OYc1rUdQ1f9yMs9xyR;

	public static bool mKDcYjS5ghf(StairPreset stairPreset_0)
	{
		if (stairPreset_0 == StairPreset.Straight || stairPreset_0 == StairPreset.LShape || stairPreset_0 == StairPreset.UShape || stairPreset_0 == StairPreset.ThreeFlightU || stairPreset_0 == StairPreset.LShapeWinder)
		{
			return true;
		}
		return stairPreset_0 == StairPreset.ThreeFlightUWinder;
	}

	public static NativeStairGeometry Pl4cYNrh12y(StairLayout stairLayout_0)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (stairLayout_0 == null)
		{
			throw new ArgumentNullException("layout");
		}
		if (!mKDcYjS5ghf(stairLayout_0.Preset))
		{
			throw new InvalidOperationException("Mẫu này chưa được hỗ trợ ở đợt tạo thang Revit hiện tại.");
		}
		string text = stairLayout_0.Validate();
		if (string.IsNullOrWhiteSpace(text))
		{
			if (stairLayout_0.IsWinder)
			{
				return whpcYca1wna(stairLayout_0);
			}
			List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> list = StairFootprintHelper.nmgcFznFOfo(stairLayout_0);
			IReadOnlyList<int> readOnlyList = stairLayout_0.RuATVT3QXrT();
			NativeStairGeometry nativeStairGeometry = new NativeStairGeometry();
			int num = 0;
			int num2 = 0;
			foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item in list)
			{
				if (item.yCJhxrXVbJg)
				{
					throw new InvalidOperationException("Bậc chẻ chưa được hỗ trợ ở đợt tạo thang Revit hiện tại.");
				}
				if (item.l87hx6lLV7q)
				{
					Point[] array = StairFootprintHelper.Corners(item);
					NativeStairLanding nativeStairLanding2 = new NativeStairLanding
					{
						BaseElevationMm = (double)num2 * stairLayout_0.ActualRiserMm
					};
					Point[] array2 = array;
					foreach (Point point_ in array2)
					{
						nativeStairLanding2.Boundary.Add(OjRcYTNQd9C(point_));
					}
					nativeStairGeometry.Landings.Add(nativeStairLanding2);
					continue;
				}
				if (num < readOnlyList.Count)
				{
					int num3 = Math.Max(1, readOnlyList[num]);
					nativeStairGeometry.Runs.Add(new NativeStairRun
					{
						Start = OjRcYTNQd9C(item.N2Hhxw1E94J),
						Direction = OjRcYTNQd9C(item.Direction),
						WidthMm = item.Width,
						DepthMm = item.Depth,
						RiserCount = num3,
						BaseElevationMm = (double)num2 * stairLayout_0.ActualRiserMm,
						EndsWithRiser = (num < readOnlyList.Count - 1)
					});
					num2 += num3;
					num++;
					continue;
				}
				throw new InvalidOperationException("Số vế trong mẫu không khớp dữ liệu cổ bậc.");
			}
			int num4 = ((!stairLayout_0.TopStepAtFloorLevel) ? 1 : 0);
			int num5 = Math.Max(1, stairLayout_0.TotalRisers - num4);
			if (num != readOnlyList.Count || (num2 != stairLayout_0.TotalRisers && num2 != num5))
			{
				throw new InvalidOperationException("Tổng số vế hoặc cổ bậc native không khớp mẫu thiết kế.");
			}
			if (nativeStairGeometry.Runs.Count == 0)
			{
				throw new InvalidOperationException("Không dựng được vế thang từ mẫu đã chọn.");
			}
			return nativeStairGeometry;
		}
		throw new InvalidOperationException(text);
	}

	private static NativeStairGeometry whpcYca1wna(StairLayout stairLayout_0)
	{
		string text = ((stairLayout_0.Preset == StairPreset.LShapeWinder) ? StairPresetGeometryBuilder.iU6cFeeZVkJ(stairLayout_0).ValidationError : StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0).ValidationError);
		if (string.IsNullOrWhiteSpace(text))
		{
			StairImportedPlan stairImportedPlan = StairLayoutPlanConverter.fL9cYU3EBmA(stairLayout_0);
			if (stairImportedPlan == null || !stairImportedPlan.IsValid)
			{
				throw new InvalidOperationException("Không dựng được mặt bằng bậc rẻ quạt từ mẫu đã chọn.");
			}
			int num = ((stairImportedPlan.RiserCount > 0) ? stairImportedPlan.RiserCount : Math.Max(1, stairLayout_0.TotalRisers - ((!stairLayout_0.TopStepAtFloorLevel) ? 1 : 0)));
			StairSketchData sketch = WinderSketchRecognizer.G8ecYrmlLPB(stairImportedPlan, num);
			return new NativeStairGeometry
			{
				Runs = 
				{
					new NativeStairRun
					{
						RiserCount = num,
						BaseElevationMm = 0.0,
						Sketch = sketch
					}
				}
			};
		}
		throw new InvalidOperationException(text);
	}

	private static StairPlanPoint OjRcYTNQd9C(Point point_0)
	{
		return new StairPlanPoint(point_0.X, point_0.Y);
	}

	internal static bool GNqQG3rUpec7HkTU5jnl()
	{
		return C0OYc1rUdQ1f9yMs9xyR == null;
	}
}

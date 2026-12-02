using System;
using System.Collections.Generic;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal static class StairFootprintHelper
{
	internal sealed class XTEcbDhxh0e12LTdepbK
	{
		public Point N2Hhxw1E94J;

		public Point Direction;

		public double Width;

		public double Depth;

		public int W9chxQ7Wo2v;

		public bool l87hx6lLV7q;

		public bool yCJhxrXVbJg;

		public int mPohxXm5Q8r = 1;

		public int KTxhx06ce8D;

		public int yTAhx2JyFBW;

		private static object sJ3dJGywj5OrHBb7jZWP;

		internal static bool IKDbixywNj7Ks94c0R7O()
		{
			return sJ3dJGywj5OrHBb7jZWP == null;
		}
	}

	internal static object Aoek7drUaX6lNGCZH7Hv;

	internal static List<XTEcbDhxh0e12LTdepbK> nmgcFznFOfo(StairLayout stairLayout_0)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		List<XTEcbDhxh0e12LTdepbK> list = new List<XTEcbDhxh0e12LTdepbK>();
		double stairWidthMm = stairLayout_0.StairWidthMm;
		double treadMm = stairLayout_0.TreadMm;
		double landingDepthMm = stairLayout_0.LandingDepthMm;
		double flightGapMm = stairLayout_0.FlightGapMm;
		IReadOnlyList<int> readOnlyList = stairLayout_0.RuATVT3QXrT();
		IReadOnlyList<int> readOnlyList2 = stairLayout_0.UWLTV370J76();
		int num = readOnlyList[0];
		int num2 = readOnlyList2[0];
		double num3 = (double)num2 * treadMm;
		list.Add(new XTEcbDhxh0e12LTdepbK
		{
			N2Hhxw1E94J = new Point(stairWidthMm / 2.0, 0.0),
			Direction = new Point(0.0, 1.0),
			Width = stairWidthMm,
			Depth = num3,
			W9chxQ7Wo2v = num2,
			l87hx6lLV7q = false,
			KTxhx06ce8D = 1
		});
		if (readOnlyList.Count > 1)
		{
			if (stairLayout_0.Preset != StairPreset.LShapeWinder)
			{
				if (stairLayout_0.Preset != StairPreset.LShape)
				{
					if (stairLayout_0.Preset != StairPreset.UShape)
					{
						if (stairLayout_0.Preset != StairPreset.ThreeFlightUWinder)
						{
							if (stairLayout_0.Preset != StairPreset.ThreeFlightU)
							{
								list.Add(new XTEcbDhxh0e12LTdepbK
								{
									N2Hhxw1E94J = new Point(stairWidthMm / 2.0, num3),
									Direction = new Point(0.0, 1.0),
									Width = stairWidthMm,
									Depth = landingDepthMm,
									l87hx6lLV7q = true,
									yTAhx2JyFBW = num
								});
								_ = readOnlyList[1];
								int num4 = readOnlyList2[1];
								double depth = (double)num4 * treadMm;
								list.Add(new XTEcbDhxh0e12LTdepbK
								{
									N2Hhxw1E94J = new Point(stairWidthMm / 2.0, num3 + landingDepthMm),
									Direction = new Point(0.0, 1.0),
									Width = stairWidthMm,
									Depth = depth,
									W9chxQ7Wo2v = num4,
									l87hx6lLV7q = false,
									KTxhx06ce8D = num + 1
								});
							}
							else
							{
								ThreeFlightStairGeometry threeFlightStairGeometry2 = StairPresetGeometryBuilder.RCwcFMDoaBH(stairLayout_0);
								list.Add(new XTEcbDhxh0e12LTdepbK
								{
									N2Hhxw1E94J = new Point(threeFlightStairGeometry2.LandingSizeMm / 2.0, num3),
									Direction = new Point(0.0, 1.0),
									Width = threeFlightStairGeometry2.LandingSizeMm,
									Depth = stairWidthMm,
									l87hx6lLV7q = true,
									yTAhx2JyFBW = threeFlightStairGeometry2.Flight1Risers
								});
								list.Add(new XTEcbDhxh0e12LTdepbK
								{
									N2Hhxw1E94J = new Point(threeFlightStairGeometry2.Flight2StartCenter.X, threeFlightStairGeometry2.Flight2StartCenter.Y),
									Direction = new Point(1.0, 0.0),
									Width = stairWidthMm,
									Depth = threeFlightStairGeometry2.Flight2LengthMm,
									W9chxQ7Wo2v = readOnlyList2[1],
									l87hx6lLV7q = false,
									KTxhx06ce8D = threeFlightStairGeometry2.Flight1Risers + 1
								});
								list.Add(new XTEcbDhxh0e12LTdepbK
								{
									N2Hhxw1E94J = new Point(threeFlightStairGeometry2.LandingSizeMm + threeFlightStairGeometry2.Flight2LengthMm, num3 + stairWidthMm / 2.0),
									Direction = new Point(1.0, 0.0),
									Width = stairWidthMm,
									Depth = threeFlightStairGeometry2.LandingSizeMm,
									l87hx6lLV7q = true,
									yTAhx2JyFBW = threeFlightStairGeometry2.Flight1Risers + threeFlightStairGeometry2.Flight2Risers
								});
								list.Add(new XTEcbDhxh0e12LTdepbK
								{
									N2Hhxw1E94J = new Point(threeFlightStairGeometry2.Flight3StartCenter.X, threeFlightStairGeometry2.Flight3StartCenter.Y),
									Direction = new Point(0.0, -1.0),
									Width = stairWidthMm,
									Depth = threeFlightStairGeometry2.Flight3LengthMm,
									W9chxQ7Wo2v = readOnlyList2[2],
									l87hx6lLV7q = false,
									KTxhx06ce8D = threeFlightStairGeometry2.Flight1Risers + threeFlightStairGeometry2.Flight2Risers + 1
								});
							}
						}
						else
						{
							ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0);
							list.Add(new XTEcbDhxh0e12LTdepbK
							{
								N2Hhxw1E94J = new Point(stairWidthMm / 2.0, num3),
								Direction = new Point(0.0, 1.0),
								Width = stairWidthMm,
								Depth = stairWidthMm,
								l87hx6lLV7q = true,
								yCJhxrXVbJg = true,
								mPohxXm5Q8r = threeFlightWinderStairGeometry2.FirstWinderRisers
							});
							list.Add(new XTEcbDhxh0e12LTdepbK
							{
								N2Hhxw1E94J = new Point(threeFlightWinderStairGeometry2.Flight2StartCenter.X, threeFlightWinderStairGeometry2.Flight2StartCenter.Y),
								Direction = new Point(1.0, 0.0),
								Width = stairWidthMm,
								Depth = threeFlightWinderStairGeometry2.Flight2LengthMm,
								W9chxQ7Wo2v = readOnlyList2[1],
								l87hx6lLV7q = false,
								KTxhx06ce8D = threeFlightWinderStairGeometry2.Flight1Risers + threeFlightWinderStairGeometry2.FirstWinderRisers
							});
							list.Add(new XTEcbDhxh0e12LTdepbK
							{
								N2Hhxw1E94J = new Point(stairWidthMm + threeFlightWinderStairGeometry2.Flight2LengthMm, num3 + stairWidthMm / 2.0),
								Direction = new Point(1.0, 0.0),
								Width = stairWidthMm,
								Depth = stairWidthMm,
								l87hx6lLV7q = true,
								yCJhxrXVbJg = true,
								mPohxXm5Q8r = threeFlightWinderStairGeometry2.SecondWinderRisers
							});
							list.Add(new XTEcbDhxh0e12LTdepbK
							{
								N2Hhxw1E94J = new Point(threeFlightWinderStairGeometry2.Flight3StartCenter.X, threeFlightWinderStairGeometry2.Flight3StartCenter.Y),
								Direction = new Point(0.0, -1.0),
								Width = stairWidthMm,
								Depth = threeFlightWinderStairGeometry2.Flight3LengthMm,
								W9chxQ7Wo2v = threeFlightWinderStairGeometry2.Flight3Risers,
								l87hx6lLV7q = false,
								KTxhx06ce8D = threeFlightWinderStairGeometry2.Flight1Risers + threeFlightWinderStairGeometry2.FirstWinderRisers + threeFlightWinderStairGeometry2.Flight2Risers + threeFlightWinderStairGeometry2.SecondWinderRisers - 1
							});
						}
					}
					else
					{
						double num5 = 2.0 * stairWidthMm + flightGapMm;
						list.Add(new XTEcbDhxh0e12LTdepbK
						{
							N2Hhxw1E94J = new Point(num5 / 2.0, num3),
							Direction = new Point(0.0, 1.0),
							Width = num5,
							Depth = landingDepthMm,
							l87hx6lLV7q = true,
							yTAhx2JyFBW = num
						});
						_ = readOnlyList[1];
						int num6 = readOnlyList2[1];
						double depth2 = (double)num6 * treadMm;
						list.Add(new XTEcbDhxh0e12LTdepbK
						{
							N2Hhxw1E94J = new Point(stairWidthMm + flightGapMm + stairWidthMm / 2.0, num3),
							Direction = new Point(0.0, -1.0),
							Width = stairWidthMm,
							Depth = depth2,
							W9chxQ7Wo2v = num6,
							l87hx6lLV7q = false,
							KTxhx06ce8D = num + 1
						});
					}
				}
				else
				{
					double depth3 = Math.Max(stairWidthMm, landingDepthMm);
					list.Add(new XTEcbDhxh0e12LTdepbK
					{
						N2Hhxw1E94J = new Point(stairWidthMm / 2.0, num3),
						Direction = new Point(0.0, 1.0),
						Width = stairWidthMm,
						Depth = depth3,
						l87hx6lLV7q = true,
						yTAhx2JyFBW = num
					});
					_ = readOnlyList[1];
					int num7 = readOnlyList2[1];
					double depth4 = (double)num7 * treadMm;
					list.Add(new XTEcbDhxh0e12LTdepbK
					{
						N2Hhxw1E94J = new Point(stairWidthMm, num3 + stairWidthMm / 2.0),
						Direction = new Point(1.0, 0.0),
						Width = stairWidthMm,
						Depth = depth4,
						W9chxQ7Wo2v = num7,
						l87hx6lLV7q = false,
						KTxhx06ce8D = num + 1
					});
				}
			}
			else
			{
				TwoFlightStairGeometry twoFlightStairGeometry2 = StairPresetGeometryBuilder.iU6cFeeZVkJ(stairLayout_0);
				list.Add(new XTEcbDhxh0e12LTdepbK
				{
					N2Hhxw1E94J = new Point(stairWidthMm / 2.0, num3),
					Direction = new Point(0.0, 1.0),
					Width = stairWidthMm,
					Depth = stairWidthMm,
					l87hx6lLV7q = true,
					yCJhxrXVbJg = true,
					mPohxXm5Q8r = Math.Max(2, stairLayout_0.WinderStepCount)
				});
				list.Add(new XTEcbDhxh0e12LTdepbK
				{
					N2Hhxw1E94J = new Point(twoFlightStairGeometry2.Flight2StartCenter.X, twoFlightStairGeometry2.Flight2StartCenter.Y),
					Direction = new Point(1.0, 0.0),
					Width = stairWidthMm,
					Depth = twoFlightStairGeometry2.Flight2LengthMm,
					W9chxQ7Wo2v = twoFlightStairGeometry2.Flight2Risers,
					l87hx6lLV7q = false,
					KTxhx06ce8D = twoFlightStairGeometry2.Flight1Risers + stairLayout_0.WinderStepCount
				});
			}
		}
		return list;
	}

	internal static Point Add(Point a, Point b)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(a.X + b.X, a.Y + b.Y);
	}

	internal static Point gd3cYV9n3Kf(Point point_0, Point point_1)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(point_0.X - point_1.X, point_0.Y - point_1.Y);
	}

	internal static Point wOLcYnsZlWG(Point point_0, double double_0)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return new Point(point_0.X * double_0, point_0.Y * double_0);
	}

	internal static Point[] Corners(object item)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		Point point_ = new Point(0.0 - ((XTEcbDhxh0e12LTdepbK)item).Direction.Y, ((XTEcbDhxh0e12LTdepbK)item).Direction.X);
		Point val = gd3cYV9n3Kf(((XTEcbDhxh0e12LTdepbK)item).N2Hhxw1E94J, wOLcYnsZlWG(point_, ((XTEcbDhxh0e12LTdepbK)item).Width / 2.0));
		Point val2 = Add(((XTEcbDhxh0e12LTdepbK)item).N2Hhxw1E94J, wOLcYnsZlWG(point_, ((XTEcbDhxh0e12LTdepbK)item).Width / 2.0));
		Point val3 = Add(val2, wOLcYnsZlWG(((XTEcbDhxh0e12LTdepbK)item).Direction, ((XTEcbDhxh0e12LTdepbK)item).Depth));
		Point val4 = Add(val, wOLcYnsZlWG(((XTEcbDhxh0e12LTdepbK)item).Direction, ((XTEcbDhxh0e12LTdepbK)item).Depth));
		return new Point[4] { val, val2, val3, val4 };
	}

	internal static bool x1hLv4rUKmbNjaRyLq3L()
	{
		return Aoek7drUaX6lNGCZH7Hv == null;
	}
}

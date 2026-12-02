using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal static class StairSectionBuilder
{
	public sealed class NajRTRhL3NXQFKk4gihb
	{
		[CompilerGenerated]
		private int RN0hLZYro2F;

		[CompilerGenerated]
		private int NjYhLPM773q;

		[CompilerGenerated]
		private int DVihLRoSHrm;

		[CompilerGenerated]
		private StairPlanPoint gNxhLJMjLPR = new StairPlanPoint();

		[CompilerGenerated]
		private StairPlanPoint TdGhLDm5MqO = new StairPlanPoint();

		[CompilerGenerated]
		private StairPlanPoint sNbhLbq6ldn = new StairPlanPoint(1.0, 0.0);

		[CompilerGenerated]
		private double wFWhLvEVsdK = 1200.0;

		[CompilerGenerated]
		private double ajxhLBfJLTe;

		[CompilerGenerated]
		private int sD1hLGbl7Gp;

		[CompilerGenerated]
		private int AOnhLh8aPsJ;

		[CompilerGenerated]
		private StairFamilyBuilder.hRrNpwheo5JIujDZ56OR aPhhLwwWUvO;

		[CompilerGenerated]
		private int kMmhLQO5rMC;

		[CompilerGenerated]
		private int WdthL6l56tJ;

		internal static object DE8qgyyDKF5VT1yWuvD7;

		public int FlightIndex
		{
			[CompilerGenerated]
			get
			{
				return RN0hLZYro2F;
			}
			[CompilerGenerated]
			set
			{
				RN0hLZYro2F = value;
			}
		}

		public int FirstInterval
		{
			[CompilerGenerated]
			get
			{
				return NjYhLPM773q;
			}
			[CompilerGenerated]
			set
			{
				NjYhLPM773q = value;
			}
		}

		public int LastInterval
		{
			[CompilerGenerated]
			get
			{
				return DVihLRoSHrm;
			}
			[CompilerGenerated]
			set
			{
				DVihLRoSHrm = value;
			}
		}

		public StairPlanPoint StartMid
		{
			[CompilerGenerated]
			get
			{
				return gNxhLJMjLPR;
			}
			[CompilerGenerated]
			set
			{
				gNxhLJMjLPR = value;
			}
		}

		public StairPlanPoint EndMid
		{
			[CompilerGenerated]
			get
			{
				return TdGhLDm5MqO;
			}
			[CompilerGenerated]
			set
			{
				TdGhLDm5MqO = value;
			}
		}

		public StairPlanPoint Direction
		{
			[CompilerGenerated]
			get
			{
				return sNbhLbq6ldn;
			}
			[CompilerGenerated]
			set
			{
				sNbhLbq6ldn = value;
			}
		}

		public double WidthMm
		{
			[CompilerGenerated]
			get
			{
				return wFWhLvEVsdK;
			}
			[CompilerGenerated]
			set
			{
				wFWhLvEVsdK = value;
			}
		}

		public double RunLengthMm
		{
			[CompilerGenerated]
			get
			{
				return ajxhLBfJLTe;
			}
			[CompilerGenerated]
			set
			{
				ajxhLBfJLTe = value;
			}
		}

		public int TreadCount
		{
			[CompilerGenerated]
			get
			{
				return sD1hLGbl7Gp;
			}
			[CompilerGenerated]
			set
			{
				sD1hLGbl7Gp = value;
			}
		}

		public int RiserCount
		{
			[CompilerGenerated]
			get
			{
				return AOnhLh8aPsJ;
			}
			[CompilerGenerated]
			set
			{
				AOnhLh8aPsJ = value;
			}
		}

		internal StairFamilyBuilder.hRrNpwheo5JIujDZ56OR PrismFrame
		{
			[CompilerGenerated]
			get
			{
				return aPhhLwwWUvO;
			}
			[CompilerGenerated]
			set
			{
				aPhhLwwWUvO = value;
			}
		}

		public int PrismGroupStartIndex
		{
			[CompilerGenerated]
			get
			{
				return kMmhLQO5rMC;
			}
			[CompilerGenerated]
			set
			{
				kMmhLQO5rMC = value;
			}
		}

		public int PrismGroupEndIndex
		{
			[CompilerGenerated]
			get
			{
				return WdthL6l56tJ;
			}
			[CompilerGenerated]
			set
			{
				WdthL6l56tJ = value;
			}
		}

		internal static bool XZggi7yDEm048VLVJwU7()
		{
			return DE8qgyyDKF5VT1yWuvD7 == null;
		}
	}

	private static object ooZ30KrH5O47JavWE7uV;

	public static List<StairSectionData> BkMcq1dCxeS(StairLayout stairLayout_0)
	{
		if (stairLayout_0 != null)
		{
			if (!stairLayout_0.HasImportedPlan)
			{
				return oM7cq7mlflU(stairLayout_0);
			}
			return IlIcqql8eIe(stairLayout_0);
		}
		return new List<StairSectionData>();
	}

	private static List<StairSectionData> oM7cq7mlflU(StairLayout stairLayout_0)
	{
		List<StairSectionData> list = new List<StairSectionData>();
		Stair2DRebarConfig stair2DRebarConfig = stairLayout_0.Rebar2D ?? new Stair2DRebarConfig();
		double num = stair2DRebarConfig.BottomElevM * 1000.0;
		double num2 = Math.Max(50.0, stairLayout_0.ActualRiserMm);
		double double_ = Math.Max(100.0, stairLayout_0.TreadMm);
		double num3 = Math.Max(300.0, stairLayout_0.StairWidthMm);
		double double_2 = Math.Max(60.0, stairLayout_0.WaistThicknessMm);
		double num4 = Math.Max(300.0, stairLayout_0.LandingDepthMm);
		double double_3 = Math.Max(150.0, stairLayout_0.LandingBeamWidthMm);
		double double_4 = Math.Max(200.0, stairLayout_0.LandingBeamHeightMm);
		string object_ = ((!string.IsNullOrWhiteSpace(stair2DRebarConfig.BottomFloorName)) ? stair2DRebarConfig.BottomFloorName : "TẦNG 1");
		string string_ = ((!string.IsNullOrWhiteSpace(stair2DRebarConfig.TopFloorName)) ? stair2DRebarConfig.TopFloorName : "TẦNG 2");
		IReadOnlyList<int> readOnlyList = stairLayout_0.RuATVT3QXrT();
		IReadOnlyList<int> readOnlyList2 = stairLayout_0.UWLTV370J76();
		if (stairLayout_0.Preset == StairPreset.Straight || readOnlyList.Count <= 1)
		{
			int num5 = ((readOnlyList.Count <= 0) ? Math.Max(2, stairLayout_0.BaseStairStepCount) : Math.Max(2, readOnlyList[0]));
			int num6 = ((readOnlyList2.Count <= 0) ? num5 : Math.Max(1, readOnlyList2[0]));
			int num7 = ((!stairLayout_0.TopStepAtFloorLevel) ? (num6 + 1) : num6);
			list.Add(Wcrcq4ZMb7n(stairLayout_0, 1, "L_TO_R", num7, num6, num2, double_, num3, double_2, 0.0, 0.0, bool_0: false, 0.0, bool_1: false, 0.0, 1, bool_2: true, bool_3: true, double_3, double_4, num, num + (double)num7 * num2, 1, "1", "2", object_, string_, stairLayout_0.TopStepAtFloorLevel));
			jOlcqgMw3EM(stairLayout_0, list);
			return list;
		}
		if (stairLayout_0.Preset == StairPreset.LShape || stairLayout_0.Preset == StairPreset.UShape)
		{
			int num8 = Math.Max(2, readOnlyList[0]);
			int int_ = ((readOnlyList2.Count <= 0) ? Math.Max(1, num8 - 1) : Math.Max(1, readOnlyList2[0]));
			int num9 = Math.Max(2, readOnlyList[1]);
			int num10 = ((readOnlyList2.Count <= 1) ? num9 : Math.Max(1, readOnlyList2[1]));
			int num11 = ((!stairLayout_0.TopStepAtFloorLevel) ? (num10 + 1) : num10);
			double num12 = ((stairLayout_0.Preset != StairPreset.LShape) ? num4 : Math.Max(num3, num4));
			double num13 = num + (double)num8 * num2;
			double double_5 = num13 + (double)num11 * num2;
			list.Add(Wcrcq4ZMb7n(stairLayout_0, 1, "L_TO_R", num8, int_, num2, double_, num3, double_2, 0.0, num12, bool_0: false, 0.0, bool_1: false, 0.0, 1, bool_2: true, bool_3: false, double_3, double_4, num, num13, 1, "1", "2", object_, string.Empty));
			list.Add(Wcrcq4ZMb7n(stairLayout_0, 2, "R_TO_L", num11, num10, num2, double_, num3, double_2, num12, 0.0, bool_0: false, 0.0, bool_1: false, 0.0, 1, bool_2: false, bool_3: true, double_3, double_4, num13, double_5, num8 + 1, (stairLayout_0.Preset != StairPreset.UShape) ? "A" : "2", (stairLayout_0.Preset != StairPreset.UShape) ? "B" : "1", string.Empty, string_, stairLayout_0.TopStepAtFloorLevel));
			jOlcqgMw3EM(stairLayout_0, list);
			return list;
		}
		if (stairLayout_0.Preset != StairPreset.LShapeWinder)
		{
			if (stairLayout_0.Preset != StairPreset.ThreeFlightU)
			{
				if (stairLayout_0.Preset != StairPreset.ThreeFlightUWinder)
				{
					return list;
				}
				ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0);
				int num14 = Math.Max(2, threeFlightWinderStairGeometry2.FirstWinderRisers);
				int num15 = num14 - 1;
				int num16 = Math.Max(2, threeFlightWinderStairGeometry2.SecondWinderRisers);
				int num17 = num16 - 1;
				int num18 = Math.Max(2, threeFlightWinderStairGeometry2.Flight1Risers);
				int int_2 = ((readOnlyList2.Count <= 0) ? Math.Max(1, num18 - 1) : Math.Max(1, readOnlyList2[0]));
				int num19 = Math.Max(2, threeFlightWinderStairGeometry2.Flight2Risers);
				int int_3 = ((readOnlyList2.Count <= 1) ? Math.Max(1, num19 - 1) : Math.Max(1, readOnlyList2[1]));
				int num20 = Math.Max(2, threeFlightWinderStairGeometry2.Flight3Risers);
				int num21 = ((readOnlyList2.Count <= 2) ? num20 : Math.Max(1, readOnlyList2[2]));
				int num22 = ((!stairLayout_0.TopStepAtFloorLevel) ? (num21 + 1) : num21);
				double num23 = num + (double)num18 * num2;
				double num24 = num23 + (double)num15 * num2;
				double num25 = num24 + (double)num19 * num2;
				double num26 = num25 + (double)num17 * num2;
				double double_6 = num26 + (double)num22 * num2;
				list.Add(Wcrcq4ZMb7n(stairLayout_0, 1, "L_TO_R", num18, int_2, num2, double_, num3, double_2, 0.0, num3, bool_0: false, 0.0, bool_1: true, (double)num15 * num2, num14, bool_2: true, bool_3: false, double_3, double_4, num, num23, 1, "B", "A", object_, string.Empty));
				list.Add(Wcrcq4ZMb7n(stairLayout_0, 2, "R_TO_L", num19, int_3, num2, double_, num3, double_2, num3, num3, bool_0: true, (double)num15 * num2, bool_1: true, (double)num17 * num2, num14, bool_2: false, bool_3: false, 0.0, 0.0, num24, num25, num18 + num14, "2", "3", string.Empty, string.Empty));
				list.Add(Wcrcq4ZMb7n(stairLayout_0, 3, "R_TO_L", num22, num21, num2, double_, num3, double_2, num3, 0.0, bool_0: true, (double)num17 * num2, bool_1: false, 0.0, num16, bool_2: false, bool_3: true, double_3, double_4, num26, double_6, num18 + num14 + num19 + num16 - 1, "A", "B", string.Empty, string_, stairLayout_0.TopStepAtFloorLevel));
				jOlcqgMw3EM(stairLayout_0, list);
				return list;
			}
			ThreeFlightStairGeometry threeFlightStairGeometry2 = StairPresetGeometryBuilder.RCwcFMDoaBH(stairLayout_0);
			int num27 = Math.Max(2, threeFlightStairGeometry2.Flight1Risers);
			int int_4 = ((readOnlyList2.Count <= 0) ? Math.Max(1, num27 - 1) : Math.Max(1, readOnlyList2[0]));
			int num28 = Math.Max(2, threeFlightStairGeometry2.Flight2Risers);
			int int_5 = ((readOnlyList2.Count <= 1) ? Math.Max(1, num28 - 1) : Math.Max(1, readOnlyList2[1]));
			int num29 = Math.Max(2, threeFlightStairGeometry2.Flight3Risers);
			int num30 = ((readOnlyList2.Count <= 2) ? num29 : Math.Max(1, readOnlyList2[2]));
			int num31 = ((!stairLayout_0.TopStepAtFloorLevel) ? (num30 + 1) : num30);
			double num32 = Math.Max(num3, threeFlightStairGeometry2.LandingSizeMm);
			double num33 = num + (double)num27 * num2;
			double num34 = num33 + (double)num28 * num2;
			double double_7 = num34 + (double)num31 * num2;
			list.Add(Wcrcq4ZMb7n(stairLayout_0, 1, "L_TO_R", num27, int_4, num2, double_, num3, double_2, 0.0, num32, bool_0: false, 0.0, bool_1: false, 0.0, 1, bool_2: true, bool_3: false, double_3, double_4, num, num33, 1, "B", "A", object_, string.Empty));
			list.Add(Wcrcq4ZMb7n(stairLayout_0, 2, "R_TO_L", num28, int_5, num2, double_, num3, double_2, num32, num32, bool_0: false, 0.0, bool_1: false, 0.0, 1, bool_2: false, bool_3: false, 0.0, 0.0, num33, num34, num27 + 1, "2", "3", string.Empty, string.Empty));
			list.Add(Wcrcq4ZMb7n(stairLayout_0, 3, "R_TO_L", num31, num30, num2, double_, num3, double_2, num32, 0.0, bool_0: false, 0.0, bool_1: false, 0.0, 1, bool_2: false, bool_3: true, double_3, double_4, num34, double_7, num27 + num28 + 1, "A", "B", string.Empty, string_, stairLayout_0.TopStepAtFloorLevel));
			jOlcqgMw3EM(stairLayout_0, list);
			return list;
		}
		TwoFlightStairGeometry twoFlightStairGeometry2 = StairPresetGeometryBuilder.iU6cFeeZVkJ(stairLayout_0);
		int num35 = Math.Max(2, stairLayout_0.WinderStepCount);
		int num36 = num35 - 1;
		int num37 = Math.Max(2, twoFlightStairGeometry2.Flight1Risers);
		int int_6 = ((readOnlyList2.Count <= 0) ? Math.Max(1, num37 - 1) : Math.Max(1, readOnlyList2[0]));
		int num38 = Math.Max(2, twoFlightStairGeometry2.Flight2Risers);
		int num39 = ((readOnlyList2.Count <= 1) ? num38 : Math.Max(1, readOnlyList2[1]));
		int num40 = ((!stairLayout_0.TopStepAtFloorLevel) ? (num39 + 1) : num39);
		double num41 = num + (double)num37 * num2;
		double num42 = num41 + (double)num36 * num2;
		double double_8 = num42 + (double)num40 * num2;
		list.Add(Wcrcq4ZMb7n(stairLayout_0, 1, "L_TO_R", num37, int_6, num2, double_, num3, double_2, 0.0, num3, bool_0: false, 0.0, bool_1: true, (double)num36 * num2, num35, bool_2: true, bool_3: false, double_3, double_4, num, num41, 1, "1", "2", object_, string.Empty));
		list.Add(Wcrcq4ZMb7n(stairLayout_0, 2, "R_TO_L", num40, num39, num2, double_, num3, double_2, num3, 0.0, bool_0: true, (double)num36 * num2, bool_1: false, 0.0, num35, bool_2: false, bool_3: true, double_3, double_4, num42, double_8, num37 + num35, "A", "B", string.Empty, string_, stairLayout_0.TopStepAtFloorLevel));
		jOlcqgMw3EM(stairLayout_0, list);
		return list;
	}

	public static List<NajRTRhL3NXQFKk4gihb> UX7cqOR1NtI(StairImportedPlan stairImportedPlan_0, double double_0 = 160.0, double double_1 = 0.0)
	{
		List<NajRTRhL3NXQFKk4gihb> list = new List<NajRTRhL3NXQFKk4gihb>();
		if (stairImportedPlan_0 == null || !stairImportedPlan_0.IsValid || stairImportedPlan_0.IntervalCount <= 0)
		{
			return list;
		}
		double num = Math.Max(300.0, stairImportedPlan_0.TypicalWidthMm());
		bool[] array = new bool[stairImportedPlan_0.IntervalCount];
		for (int i = 0; i < stairImportedPlan_0.IntervalCount; i++)
		{
			if (stairImportedPlan_0.IsLandingInterval(i) || stairImportedPlan_0.IsWinderInterval(i))
			{
				array[i] = true;
			}
		}
		List<StairFamilyBuilder.hRrNpwheo5JIujDZ56OR> list2 = StairFlightProfileFacade.hlTcFFqXJiF(stairImportedPlan_0, double_0, double_1, out var _, out var _, out var _);
		if (list2 != null)
		{
			foreach (StairFamilyBuilder.hRrNpwheo5JIujDZ56OR item in list2)
			{
				if (item == null || item.StepCount <= 0)
				{
					continue;
				}
				for (int j = 0; j < item.StepCount; j++)
				{
					int num2 = item.FirstInterval + j;
					if (num2 >= 0 && num2 < array.Length)
					{
						array[num2] = true;
					}
				}
				int num3 = 0;
				while (num3 < item.StepCount)
				{
					if (num3 >= item.IsLanding.Count || !item.IsLanding[num3])
					{
						int num4 = num3;
						int k;
						for (k = num3; k + 1 < item.StepCount && (k + 1 >= item.IsLanding.Count || !item.IsLanding[k + 1]); k++)
						{
						}
						int num5 = Math.Max(0, item.FirstInterval + num4);
						int num6 = Math.Min(stairImportedPlan_0.IntervalCount - 1, item.FirstInterval + k);
						if (num6 >= num5 && k + 1 < item.Stations.Count)
						{
							double num7 = item.Stations[num4];
							double num8 = item.Stations[k + 1];
							double runLengthMm = Math.Max(100.0, (num8 - num7) * 304.8);
							double widthMm = Math.Max(300.0, item.WidthInternal * 304.8);
							XYZ xYZ = item.Origin + item.WidthVector * (0.5 * item.WidthInternal);
							XYZ xYZ2 = xYZ + item.Direction * num7;
							XYZ xYZ3 = xYZ + item.Direction * num8;
							int num9 = Math.Max(1, k - num4 + 1);
							list.Add(new NajRTRhL3NXQFKk4gihb
							{
								FirstInterval = num5,
								LastInterval = num6,
								StartMid = new StairPlanPoint(xYZ2.X * 304.8, xYZ2.Y * 304.8),
								EndMid = new StairPlanPoint(xYZ3.X * 304.8, xYZ3.Y * 304.8),
								Direction = new StairPlanPoint(item.Direction.X, item.Direction.Y),
								WidthMm = widthMm,
								RunLengthMm = runLengthMm,
								TreadCount = num9,
								RiserCount = num9 + 1,
								PrismFrame = item,
								PrismGroupStartIndex = num4,
								PrismGroupEndIndex = k
							});
						}
						num3 = k + 1;
					}
					else
					{
						num3++;
					}
				}
			}
		}
		List<Tuple<int, int>> list3 = new List<Tuple<int, int>>();
		int num10 = -1;
		double num11 = 0.0;
		bool flag = false;
		for (int l = 0; l < stairImportedPlan_0.IntervalCount; l++)
		{
			if (!array[l])
			{
				StairPlanPoint midPoint = stairImportedPlan_0.Divisions[l].MidPoint;
				StairPlanPoint midPoint2 = stairImportedPlan_0.Divisions[l + 1].MidPoint;
				double num12 = midPoint2.X - midPoint.X;
				double num13 = midPoint2.Y - midPoint.Y;
				double num14 = Math.Sqrt(num12 * num12 + num13 * num13);
				double num15 = ((num14 <= 0.001) ? num11 : Math.Atan2(num13, num12));
				if (num10 >= 0)
				{
					if (flag && num14 > 0.001)
					{
						double num16 = Math.Abs(num15 - num11) % (Math.PI * 2.0);
						if (!(num16 <= Math.PI))
						{
							num16 = Math.PI * 2.0 - num16;
						}
						if (num16 > Math.PI / 6.0)
						{
							list3.Add(Tuple.Create(num10, l - 1));
							num10 = l;
						}
					}
					if (!(num14 <= 0.001))
					{
						num11 = num15;
						flag = true;
					}
				}
				else
				{
					num10 = l;
					num11 = num15;
					flag = num14 > 0.001;
				}
			}
			else if (num10 >= 0)
			{
				list3.Add(Tuple.Create(num10, l - 1));
				num10 = -1;
				flag = false;
			}
		}
		if (num10 >= 0)
		{
			list3.Add(Tuple.Create(num10, stairImportedPlan_0.IntervalCount - 1));
		}
		foreach (Tuple<int, int> item2 in list3)
		{
			int num17 = Math.Max(0, item2.Item1);
			int num18 = Math.Min(stairImportedPlan_0.IntervalCount - 1, item2.Item2);
			if (num18 < num17)
			{
				continue;
			}
			StairPlanPoint midPoint3 = stairImportedPlan_0.Divisions[num17].MidPoint;
			StairPlanPoint midPoint4 = stairImportedPlan_0.Divisions[num18 + 1].MidPoint;
			double num19 = midPoint4.X - midPoint3.X;
			double num20 = midPoint4.Y - midPoint3.Y;
			double num21 = Math.Sqrt(num19 * num19 + num20 * num20);
			if (!(num21 >= 1.0) && num17 < num18)
			{
				num19 = stairImportedPlan_0.Divisions[num17 + 1].MidPoint.X - midPoint3.X;
				num20 = stairImportedPlan_0.Divisions[num17 + 1].MidPoint.Y - midPoint3.Y;
				num21 = Math.Sqrt(num19 * num19 + num20 * num20);
			}
			StairPlanPoint direction = ((num21 <= 0.001) ? new StairPlanPoint(1.0, 0.0) : new StairPlanPoint(num19 / num21, num20 / num21));
			double num22 = 0.0;
			int num23 = 0;
			double num24 = 0.0;
			int num25 = 0;
			for (int m = num17; m <= num18; m++)
			{
				if (!stairImportedPlan_0.IsLandingInterval(m))
				{
					num22 += stairImportedPlan_0.GetIntervalRunMm(m);
					if (stairImportedPlan_0.IntervalHasRise(m))
					{
						num23++;
					}
				}
				double lengthMm = stairImportedPlan_0.Divisions[m].LengthMm;
				if (lengthMm > 100.0)
				{
					num24 += lengthMm;
					num25++;
				}
			}
			if (num18 + 1 < stairImportedPlan_0.Divisions.Count && stairImportedPlan_0.Divisions[num18 + 1].LengthMm > 100.0)
			{
				num24 += stairImportedPlan_0.Divisions[num18 + 1].LengthMm;
				num25++;
			}
			int num26 = Math.Max(1, (num23 <= 0) ? (num18 - num17 + 1) : num23);
			int riserCount = num26 + 1;
			double val = ((num25 <= 0) ? num : (num24 / (double)num25));
			double val2 = ((num21 <= 100.0) ? num22 : num21);
			list.Add(new NajRTRhL3NXQFKk4gihb
			{
				FirstInterval = num17,
				LastInterval = num18,
				StartMid = new StairPlanPoint(midPoint3.X, midPoint3.Y),
				EndMid = new StairPlanPoint(midPoint4.X, midPoint4.Y),
				Direction = direction,
				WidthMm = Math.Max(300.0, val),
				RunLengthMm = Math.Max(100.0, val2),
				TreadCount = num26,
				RiserCount = riserCount
			});
		}
		list.Sort((NajRTRhL3NXQFKk4gihb a, NajRTRhL3NXQFKk4gihb b) => a.FirstInterval.CompareTo(b.FirstInterval));
		for (int num27 = 0; num27 < list.Count; num27++)
		{
			list[num27].FlightIndex = num27 + 1;
		}
		return list;
	}

	private static List<StairSectionData> IlIcqql8eIe(StairLayout stairLayout_0)
	{
		List<StairSectionData> list = new List<StairSectionData>();
		StairImportedPlan importedPlan = stairLayout_0.ImportedPlan;
		if (importedPlan == null || !importedPlan.IsValid)
		{
			return oM7cq7mlflU(stairLayout_0);
		}
		Stair2DRebarConfig stair2DRebarConfig = stairLayout_0.Rebar2D ?? new Stair2DRebarConfig();
		double num = stair2DRebarConfig.BottomElevM * 1000.0;
		double num2 = Math.Max(50.0, stairLayout_0.ActualRiserMm);
		double num3 = Math.Max(150.0, stairLayout_0.TreadMm);
		double num4 = Math.Max(300.0, stairLayout_0.StairWidthMm);
		double double_ = Math.Max(60.0, stairLayout_0.WaistThicknessMm);
		double double_2 = Math.Max(150.0, stairLayout_0.LandingBeamWidthMm);
		double double_3 = Math.Max(200.0, stairLayout_0.LandingBeamHeightMm);
		List<NajRTRhL3NXQFKk4gihb> list2 = UX7cqOR1NtI(importedPlan, num2, stairLayout_0.TreadFinishMm);
		if (list2 != null && list2.Count > 0)
		{
			int num5 = 1;
			for (int i = 0; i < list2.Count; i++)
			{
				NajRTRhL3NXQFKk4gihb najRTRhL3NXQFKk4gihb = list2[i];
				int flightIndex = najRTRhL3NXQFKk4gihb.FlightIndex;
				int num6 = Math.Max(1, najRTRhL3NXQFKk4gihb.TreadCount);
				double double_4 = ((najRTRhL3NXQFKk4gihb.RunLengthMm <= 100.0) ? num3 : (najRTRhL3NXQFKk4gihb.RunLengthMm / (double)num6));
				double num7 = ((najRTRhL3NXQFKk4gihb.WidthMm < 300.0) ? num4 : najRTRhL3NXQFKk4gihb.WidthMm);
				double num8 = num2;
				bool flag = false;
				if (najRTRhL3NXQFKk4gihb.PrismFrame != null && najRTRhL3NXQFKk4gihb.PrismGroupEndIndex + 1 < najRTRhL3NXQFKk4gihb.PrismFrame.Stations.Count)
				{
					StairFlightProfile stairFlightProfile = StairFlightProfileFacade.QqtcFdoyG1e(stairLayout_0, najRTRhL3NXQFKk4gihb.PrismFrame, importedPlan, num2, stairLayout_0.TreadFinishMm);
					if (stairFlightProfile != null && stairFlightProfile.IsValid)
					{
						double double_5 = najRTRhL3NXQFKk4gihb.PrismFrame.Stations[najRTRhL3NXQFKk4gihb.PrismGroupStartIndex];
						double double_6 = najRTRhL3NXQFKk4gihb.PrismFrame.Stations[najRTRhL3NXQFKk4gihb.PrismGroupEndIndex + 1];
						double num9 = stairFlightProfile.QaHcF7YsAB8(double_5) * 304.8;
						double num10 = stairFlightProfile.QaHcF7YsAB8(double_6) * 304.8 - num9;
						if (!(num10 <= 50.0))
						{
							num8 = num10 / (double)num6;
						}
						if (najRTRhL3NXQFKk4gihb.LastInterval + 1 < importedPlan.IntervalCount && importedPlan.IsFlatInterval(najRTRhL3NXQFKk4gihb.LastInterval + 1))
						{
							double num11 = importedPlan.GetFlatIntervalStructureTopMm(najRTRhL3NXQFKk4gihb.LastInterval + 1, num2) - stairLayout_0.TreadFinishMm;
							double num12 = stairFlightProfile.SimcFqt6kbQ(double_6) * 304.8;
							if (num11 - num12 <= 0.35 * num8)
							{
								flag = true;
							}
						}
					}
				}
				int num13 = ((i > 0) ? (list2[i - 1].LastInterval + 1) : 0);
				int num14 = najRTRhL3NXQFKk4gihb.FirstInterval - 1;
				double double_7 = ((i <= 0) ? num7 : Math.Max(300.0, list2[i - 1].WidthMm));
				double num15 = ((num13 > num14) ? 0.0 : RevcqEb9WSp(importedPlan, num13, num14, najRTRhL3NXQFKk4gihb.StartMid, new StairPlanPoint(0.0 - najRTRhL3NXQFKk4gihb.Direction.X, 0.0 - najRTRhL3NXQFKk4gihb.Direction.Y), double_7));
				int num16 = najRTRhL3NXQFKk4gihb.LastInterval + 1;
				int num17 = ((i + 1 >= list2.Count) ? (importedPlan.IntervalCount - 1) : (list2[i + 1].FirstInterval - 1));
				double double_8 = ((i + 1 >= list2.Count) ? num7 : Math.Max(300.0, list2[i + 1].WidthMm));
				double num18 = ((num16 > num17) ? 0.0 : RevcqEb9WSp(importedPlan, num16, num17, najRTRhL3NXQFKk4gihb.EndMid, najRTRhL3NXQFKk4gihb.Direction, double_8));
				bool flag2 = najRTRhL3NXQFKk4gihb.FirstInterval > 0 && importedPlan.IsWinderInterval(najRTRhL3NXQFKk4gihb.FirstInterval - 1);
				bool flag3 = najRTRhL3NXQFKk4gihb.LastInterval + 1 < importedPlan.IntervalCount && importedPlan.IsWinderInterval(najRTRhL3NXQFKk4gihb.LastInterval + 1);
				double double_9 = 0.0;
				int val = 1;
				if (flag2)
				{
					int num19 = najRTRhL3NXQFKk4gihb.FirstInterval - 1;
					while (num19 - 1 >= 0 && importedPlan.IsWinderInterval(num19 - 1))
					{
						num19--;
					}
					int num20 = najRTRhL3NXQFKk4gihb.FirstInterval - num19;
					double flatIntervalStructureTopMm = importedPlan.GetFlatIntervalStructureTopMm(najRTRhL3NXQFKk4gihb.FirstInterval - 1, num2);
					double divisionElevationMm = importedPlan.GetDivisionElevationMm(najRTRhL3NXQFKk4gihb.FirstInterval, num2);
					double num21 = Math.Max(0.0, divisionElevationMm - flatIntervalStructureTopMm);
					if (num20 < 2 || !(num21 > 0.5))
					{
						flag2 = false;
					}
					else
					{
						val = num20;
						double_9 = num21;
					}
				}
				double double_10 = 0.0;
				int num22 = 1;
				if (flag3)
				{
					int num23 = najRTRhL3NXQFKk4gihb.LastInterval + 1;
					int j;
					for (j = num23; j + 1 < importedPlan.IntervalCount && importedPlan.IsWinderInterval(j + 1); j++)
					{
					}
					int num24 = j - num23 + 1;
					double flatIntervalStructureTopMm2 = importedPlan.GetFlatIntervalStructureTopMm(num23, num2);
					double divisionElevationMm2 = importedPlan.GetDivisionElevationMm(Math.Min(importedPlan.Divisions.Count - 1, j + 1), num2);
					double num25 = Math.Max(0.0, divisionElevationMm2 - flatIntervalStructureTopMm2);
					if (num24 < 2 || !(num25 > 0.5))
					{
						flag3 = false;
					}
					else
					{
						num22 = num24;
						double_10 = num25;
					}
				}
				int int_ = Math.Max(val, num22);
				bool flag4 = i == list2.Count - 1 && num18 <= 20.0;
				bool flag5;
				int num26 = ((!(flag5 = flag || (flag4 && importedPlan.SourceKind != StairImportedPlanSource.RevitStair && stairLayout_0.TopStepAtFloorLevel))) ? (num6 + 1) : Math.Max(1, num6));
				double num27 = num + importedPlan.GetDivisionElevationMm(najRTRhL3NXQFKk4gihb.FirstInterval, num2);
				double divisionElevationMm3 = importedPlan.GetDivisionElevationMm(Math.Min(importedPlan.Divisions.Count - 1, najRTRhL3NXQFKk4gihb.LastInterval + 1), num2);
				double num28 = ((!flag4) ? (num + importedPlan.GetFlatIntervalStructureTopMm(Math.Min(importedPlan.IntervalCount - 1, najRTRhL3NXQFKk4gihb.LastInterval + 1), num2)) : (num + ((!flag5) ? (divisionElevationMm3 + num8) : divisionElevationMm3)));
				if (!(num28 > num27 + 10.0))
				{
					num28 = num27 + (double)num26 * num8;
				}
				StairSectionData stairSectionData2 = Wcrcq4ZMb7n(stairLayout_0, flightIndex, (flightIndex % 2 != 1) ? "R_TO_L" : "L_TO_R", num26, num6, num8, double_4, num7, double_, num15, num18, flag2, double_9, flag3, double_10, int_, i == 0 && num15 <= 20.0, flag4, double_2, double_3, num27, num28, num5, flightIndex.ToString(CultureInfo.InvariantCulture), (flightIndex + 1).ToString(CultureInfo.InvariantCulture), (flightIndex != 1) ? string.Empty : stair2DRebarConfig.BottomFloorName, (flightIndex != list2.Count) ? string.Empty : stair2DRebarConfig.TopFloorName, flag5);
				lAVcqab0JKl(stairLayout_0, stairSectionData2, najRTRhL3NXQFKk4gihb.StartMid, najRTRhL3NXQFKk4gihb.EndMid, najRTRhL3NXQFKk4gihb.Direction, num15, num18);
				list.Add(stairSectionData2);
				num5 += num6 + Math.Max(0, num22 - 1);
			}
		}
		if (list.Count == 0)
		{
			bool flag6 = importedPlan.SourceKind != StairImportedPlanSource.RevitStair && stairLayout_0.TopStepAtFloorLevel;
			int num29 = Math.Max(1, importedPlan.TreadCount);
			int num30 = ((!flag6) ? Math.Max(2, num29 + 1) : Math.Max(2, num29));
			list.Add(Wcrcq4ZMb7n(stairLayout_0, 1, "L_TO_R", num30, num29, num2, num3, num4, double_, stairLayout_0.LandingDepthMm, stairLayout_0.LandingDepthMm, bool_0: false, 0.0, bool_1: false, 0.0, 1, bool_2: true, bool_3: true, double_2, double_3, num, num + (double)num30 * num2, 1, "1", "2", stair2DRebarConfig.BottomFloorName, stair2DRebarConfig.TopFloorName, flag6));
		}
		return list;
	}

	private static void jOlcqgMw3EM(StairLayout stairLayout_0, List<StairSectionData> list_0)
	{
		if (stairLayout_0 == null || list_0 == null || list_0.Count == 0 || stairLayout_0.LandingBeams == null || stairLayout_0.LandingBeams.Count == 0)
		{
			return;
		}
		List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> list = StairFootprintHelper.nmgcFznFOfo(stairLayout_0);
		if (list == null || list.Count == 0)
		{
			return;
		}
		List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK> list2 = new List<StairFootprintHelper.XTEcbDhxh0e12LTdepbK>();
		foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item in list)
		{
			if (item != null && !item.l87hx6lLV7q)
			{
				list2.Add(item);
			}
		}
		for (int i = 0; i < list_0.Count && i < list2.Count; i++)
		{
			StairSectionData stairSectionData2 = list_0[i];
			StairFootprintHelper.XTEcbDhxh0e12LTdepbK xTEcbDhxh0e12LTdepbK = list2[i];
			if (stairSectionData2 != null && xTEcbDhxh0e12LTdepbK != null)
			{
				StairPlanPoint stairPlanPoint_ = new StairPlanPoint(xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J.X, xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J.Y);
				StairPlanPoint stairPlanPoint_2 = new StairPlanPoint(xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J.X + xTEcbDhxh0e12LTdepbK.Direction.X * xTEcbDhxh0e12LTdepbK.Depth, xTEcbDhxh0e12LTdepbK.N2Hhxw1E94J.Y + xTEcbDhxh0e12LTdepbK.Direction.Y * xTEcbDhxh0e12LTdepbK.Depth);
				StairPlanPoint stairPlanPoint_3 = new StairPlanPoint(xTEcbDhxh0e12LTdepbK.Direction.X, xTEcbDhxh0e12LTdepbK.Direction.Y);
				lAVcqab0JKl(stairLayout_0, stairSectionData2, stairPlanPoint_, stairPlanPoint_2, stairPlanPoint_3, stairSectionData2.BotLandingLengthMm, stairSectionData2.TopLandingLengthMm);
			}
		}
	}

	private static void lAVcqab0JKl(StairLayout stairLayout_0, StairSectionData stairSectionData_0, StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, StairPlanPoint stairPlanPoint_2, double double_0, double double_1)
	{
		if (stairLayout_0 == null || stairSectionData_0 == null || stairPlanPoint_0 == null || stairPlanPoint_1 == null || stairPlanPoint_2 == null || stairLayout_0.LandingBeams == null || stairLayout_0.LandingBeams.Count == 0)
		{
			return;
		}
		double double_2 = Math.Max(300.0, stairSectionData_0.FlightWidthMm);
		StairPlanPoint stairPlanPoint_3 = new StairPlanPoint(0.0 - stairPlanPoint_2.X, 0.0 - stairPlanPoint_2.Y);
		if (tiTcqKxIuiU(stairLayout_0, stairPlanPoint_0, stairPlanPoint_3, double_0, double_2, out var stairLandingBeam_))
		{
			double num = Math.Max(150.0, stairLandingBeam_.WidthMm);
			double botBeamHeightMm = Math.Max(200.0, stairLandingBeam_.HeightMm);
			stairSectionData_0.BotHasBeam = true;
			stairSectionData_0.BotBeamWidthMm = num;
			stairSectionData_0.BotBeamHeightMm = botBeamHeightMm;
			if (double_0 > 20.0)
			{
				stairSectionData_0.BotLandingLengthMm = double_0 + num;
			}
		}
		if (tiTcqKxIuiU(stairLayout_0, stairPlanPoint_1, stairPlanPoint_2, double_1, double_2, out var stairLandingBeam_2))
		{
			double num2 = Math.Max(150.0, stairLandingBeam_2.WidthMm);
			double topBeamHeightMm = Math.Max(200.0, stairLandingBeam_2.HeightMm);
			stairSectionData_0.TopHasBeam = true;
			stairSectionData_0.TopBeamWidthMm = num2;
			stairSectionData_0.TopBeamHeightMm = topBeamHeightMm;
			if (double_1 > 20.0)
			{
				stairSectionData_0.TopLandingLengthMm = double_1 + num2;
			}
		}
	}

	private static bool tiTcqKxIuiU(StairLayout stairLayout_0, StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, double double_0, double double_1, out StairLandingBeam stairLandingBeam_0)
	{
		stairLandingBeam_0 = null;
		if (stairLayout_0?.LandingBeams == null || stairLayout_0.LandingBeams.Count == 0 || stairPlanPoint_0 == null || stairPlanPoint_1 == null)
		{
			return false;
		}
		double num = Math.Sqrt(stairPlanPoint_1.X * stairPlanPoint_1.X + stairPlanPoint_1.Y * stairPlanPoint_1.Y);
		if (!(num < 1E-06))
		{
			double num2 = stairPlanPoint_1.X / num;
			double num3 = stairPlanPoint_1.Y / num;
			double num4 = 0.0 - num3;
			double num5 = num2;
			double num6 = Math.Max(150.0, 0.5 * double_1);
			double num7 = double.MaxValue;
			foreach (StairLandingBeam landingBeam in stairLayout_0.LandingBeams)
			{
				if (landingBeam == null || !landingBeam.IsValid || landingBeam.OutwardX * num2 + landingBeam.OutwardY * num3 < 0.6)
				{
					continue;
				}
				double num8 = (landingBeam.Start.X - stairPlanPoint_0.X) * num2 + (landingBeam.Start.Y - stairPlanPoint_0.Y) * num3;
				double num9 = (landingBeam.Start.X - stairPlanPoint_0.X) * num4 + (landingBeam.Start.Y - stairPlanPoint_0.Y) * num5;
				double num10 = (landingBeam.End.X - stairPlanPoint_0.X) * num2 + (landingBeam.End.Y - stairPlanPoint_0.Y) * num3;
				double num11 = (landingBeam.End.X - stairPlanPoint_0.X) * num4 + (landingBeam.End.Y - stairPlanPoint_0.Y) * num5;
				double val = Math.Min(num9, num11);
				double val2 = Math.Max(num9, num11);
				if (!(Math.Min(num6, val2) - Math.Max(0.0 - num6, val) < Math.Min(150.0, double_1 * 0.25)))
				{
					double num12 = 0.5 * (Math.Max(0.0 - num6, val) + Math.Min(num6, val2));
					double num13 = num11 - num9;
					double num14 = ((Math.Abs(num13) <= 0.001) ? 0.5 : Math.Max(0.0, Math.Min(1.0, (num12 - num9) / num13)));
					double num15 = Math.Abs(num8 + num14 * (num10 - num8) - double_0);
					if (num15 <= Math.Max(250.0, landingBeam.WidthMm + 120.0) && num15 < num7)
					{
						num7 = num15;
						stairLandingBeam_0 = landingBeam;
					}
				}
			}
			return stairLandingBeam_0 != null;
		}
		return false;
	}

	private static double RevcqEb9WSp(StairImportedPlan stairImportedPlan_0, int int_0, int int_1, StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, double double_0)
	{
		if (stairImportedPlan_0 == null || int_0 > int_1)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = Math.Max(0, int_0); i <= Math.Min(stairImportedPlan_0.IntervalCount - 1, int_1); i++)
		{
			IReadOnlyList<StairPlanPoint> intervalPolygon = stairImportedPlan_0.GetIntervalPolygon(i);
			if (intervalPolygon == null)
			{
				continue;
			}
			foreach (StairPlanPoint item in intervalPolygon)
			{
				if (item != null)
				{
					double num2 = (item.X - stairPlanPoint_0.X) * stairPlanPoint_1.X + (item.Y - stairPlanPoint_0.Y) * stairPlanPoint_1.Y;
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
		}
		if (!(num <= 150.0))
		{
			return num;
		}
		return Math.Max(300.0, double_0);
	}

	private static StairSectionData Wcrcq4ZMb7n(StairLayout stairLayout_0, int int_0, string string_0, int int_1, int int_2, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, bool bool_0, double double_6, bool bool_1, double double_7, int int_3, bool bool_2, bool bool_3, double double_8, double double_9, double double_10, double double_11, int int_4, string string_1, string string_2, object object_1, string string_3, bool bool_4 = false)
	{
		return new StairSectionData
		{
			SectionIndex = int_0,
			Direction = string_0,
			RiserCount = Math.Max(1, int_1),
			TreadCount = Math.Max(1, int_2),
			ActualRiserMm = double_0,
			TreadMm = double_1,
			WinderStepsCount = Math.Max(1, int_3),
			TopStepAtFloorLevel = bool_4,
			FlightWidthMm = double_2,
			WaistThicknessMm = double_3,
			IsZigzag = stairLayout_0.IsZigzag,
			ZigzagThicknessMm = Math.Max(60.0, stairLayout_0.ZigzagThicknessMm),
			BotLandingLengthMm = Math.Max(0.0, double_4),
			BotLandingThicknessMm = double_3,
			HasWinderBot = bool_0,
			WinderDropBotMm = double_6,
			BotHasBeam = bool_2,
			BotBeamWidthMm = ((!bool_2) ? 0.0 : double_8),
			BotBeamHeightMm = (bool_2 ? double_9 : 0.0),
			BotFloorLabel = (string)(object_1 ?? string.Empty),
			TopLandingLengthMm = Math.Max(0.0, double_5),
			TopLandingThicknessMm = double_3,
			HasWinderTop = bool_1,
			WinderRiseTopMm = double_7,
			TopHasBeam = bool_3,
			TopBeamWidthMm = (bool_3 ? double_8 : 0.0),
			TopBeamHeightMm = (bool_3 ? double_9 : 0.0),
			TopFloorLabel = (string_3 ?? string.Empty),
			ElevStartMm = double_10,
			ElevEndMm = double_11,
			StartStepNumber = int_4,
			MortarThicknessMm = Math.Max(0.0, stairLayout_0.MortarThicknessMm),
			TreadFinishMm = Math.Max(0.0, stairLayout_0.TreadFinishMm),
			RiserFinishMm = Math.Max(0.0, stairLayout_0.RiserFinishMm),
			NosingLengthMm = Math.Max(0.0, stairLayout_0.NosingLengthMm),
			GridBotLabel = string_1,
			GridTopLabel = string_2
		};
	}

	internal static bool DvT9wOrHuAl5mmZCARtt()
	{
		return ooZ30KrH5O47JavWE7uV == null;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public static class StairPresetGeometryBuilder
{
	private sealed class mZo2qxhxDWa09XBFbG02
	{
		[CompilerGenerated]
		private readonly StairPoint3 XfnhxbmXmfu;

		[CompilerGenerated]
		private readonly bool qLHhxvAGHCA;

		private static object QOxJodywLdckq1TwnOA9;

		public StairPoint3 Point
		{
			[CompilerGenerated]
			get
			{
				return XfnhxbmXmfu;
			}
		}

		public bool HitsLeft
		{
			[CompilerGenerated]
			get
			{
				return qLHhxvAGHCA;
			}
		}

		public mZo2qxhxDWa09XBFbG02(StairPoint3 stairPoint3_0, bool bool_1)
		{
			XfnhxbmXmfu = stairPoint3_0;
			qLHhxvAGHCA = bool_1;
		}

		internal static bool tvX3ZnywCw2YqTdMd5nw()
		{
			return QOxJodywLdckq1TwnOA9 == null;
		}
	}

	private const double ToleranceMm = 0.01;

	internal static object uH2iW8rU08VkPMn3V9UA;

	public static TwoFlightStairGeometry iU6cFeeZVkJ(StairLayout stairLayout_0)
	{
		if (stairLayout_0 == null)
		{
			throw new ArgumentNullException("layout");
		}
		IReadOnlyList<int> readOnlyList = stairLayout_0.RuATVT3QXrT();
		IReadOnlyList<int> readOnlyList2 = stairLayout_0.UWLTV370J76();
		if (readOnlyList.Count >= 2)
		{
			double stairWidthMm = stairLayout_0.StairWidthMm;
			double num = (double)readOnlyList2[0] * stairLayout_0.TreadMm;
			double num2 = (double)readOnlyList2[1] * stairLayout_0.TreadMm;
			double actualRiserMm = stairLayout_0.ActualRiserMm;
			double waistThicknessMm = stairLayout_0.WaistThicknessMm;
			int num3 = Math.Max(2, stairLayout_0.WinderStepCount);
			StairPoint3 qHWt8fcAVU9nBwoytym3 = new StairPoint3(stairWidthMm, num);
			StairPoint3 qHWt8fcAVU9nBwoytym4 = new StairPoint3(0.0, num + stairWidthMm);
			List<mZo2qxhxDWa09XBFbG02> list = new List<mZo2qxhxDWa09XBFbG02>(num3 + 1);
			for (int i = 0; i <= num3; i++)
			{
				double num4 = Math.PI - (double)i * (Math.PI / 2.0) / (double)num3;
				double num5 = Math.Cos(num4);
				double num6 = Math.Sin(num4);
				double num7 = stairWidthMm / Math.Max(Math.Abs(num5), Math.Abs(num6));
				StairPoint3 qHWt8fcAVU9nBwoytym2_ = new StairPoint3(qHWt8fcAVU9nBwoytym3.X + num5 * num7, qHWt8fcAVU9nBwoytym3.Y + num6 * num7);
				bool bool_ = Math.Abs(qHWt8fcAVU9nBwoytym2_.X) <= 0.01;
				list.Add(new mZo2qxhxDWa09XBFbG02(qHWt8fcAVU9nBwoytym2_, bool_));
			}
			List<StairStepGeometry> list2 = new List<StairStepGeometry>(num3);
			for (int j = 0; j < num3; j++)
			{
				List<StairPoint3> list3 = new List<StairPoint3>
				{
					qHWt8fcAVU9nBwoytym3,
					list[j].Point
				};
				if (list[j].HitsLeft && !list[j + 1].HitsLeft && !C3ScF32K32h(list[j].Point, qHWt8fcAVU9nBwoytym4) && !C3ScF32K32h(list[j + 1].Point, qHWt8fcAVU9nBwoytym4))
				{
					list3.Add(qHWt8fcAVU9nBwoytym4);
				}
				list3.Add(list[j + 1].Point);
				double num8 = Math.PI - ((double)j + 0.5) * (Math.PI / 2.0) / (double)num3;
				double num9 = stairWidthMm * 0.62 / Math.Max(Math.Abs(Math.Cos(num8)), Math.Abs(Math.Sin(num8)));
				int num10 = readOnlyList[0] + j;
				double num11 = (double)num10 * actualRiserMm;
				list2.Add(new StairStepGeometry
				{
					StepNumber = num10,
					BottomElevationMm = ((j == 0) ? num11 : (num11 - actualRiserMm)),
					TopElevationMm = num11,
					PlanPolygon = list3,
					LabelPoint = new StairPoint3(qHWt8fcAVU9nBwoytym3.X + Math.Cos(num8) * num9, qHWt8fcAVU9nBwoytym3.Y + Math.Sin(num8) * num9)
				});
			}
			double num12 = (double)(readOnlyList[0] + num3 - 1) * actualRiserMm;
			double num13 = Math.Sqrt(1.0 + Math.Pow(actualRiserMm / stairLayout_0.TreadMm, 2.0));
			StairPoint3[] verticalConnectorBoundary = new StairPoint3[4]
			{
				new StairPoint3(stairWidthMm, num),
				new StairPoint3(stairWidthMm + waistThicknessMm, num),
				new StairPoint3(stairWidthMm + waistThicknessMm, num + stairWidthMm),
				new StairPoint3(stairWidthMm, num + stairWidthMm)
			};
			TwoFlightStairGeometry twoFlightStairGeometry2 = new TwoFlightStairGeometry();
			twoFlightStairGeometry2.Flight1Risers = readOnlyList[0];
			twoFlightStairGeometry2.Flight2Risers = readOnlyList[1];
			twoFlightStairGeometry2.Flight1LengthMm = num;
			twoFlightStairGeometry2.Flight2LengthMm = num2;
			twoFlightStairGeometry2.Flight1StartCenter = new StairPoint3(stairWidthMm / 2.0, 0.0);
			twoFlightStairGeometry2.Flight2StartCenter = new StairPoint3(stairWidthMm, num + stairWidthMm / 2.0, num12);
			twoFlightStairGeometry2.Pivot = qHWt8fcAVU9nBwoytym3;
			twoFlightStairGeometry2.TurnBoundary = new StairPoint3[4]
			{
				new StairPoint3(0.0, num),
				qHWt8fcAVU9nBwoytym3,
				new StairPoint3(stairWidthMm, num + stairWidthMm),
				qHWt8fcAVU9nBwoytym4
			};
			twoFlightStairGeometry2.Flight2ConcreteOffsetMm = waistThicknessMm;
			twoFlightStairGeometry2.VerticalConnectorBottomElevationMm = (double)readOnlyList[0] * actualRiserMm - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm;
			twoFlightStairGeometry2.VerticalConnectorTopElevationMm = num12 - stairLayout_0.MortarThicknessMm * num13;
			twoFlightStairGeometry2.VerticalConnectorBoundary = verticalConnectorBoundary;
			twoFlightStairGeometry2.WinderSteps = list2;
			twoFlightStairGeometry2.WalkLine = R24cFNVPEtt(stairWidthMm, num, num2);
			twoFlightStairGeometry2.ValidationError = string.Empty;
			twoFlightStairGeometry2.ValidationError = Validate(twoFlightStairGeometry2, stairWidthMm, actualRiserMm);
			return twoFlightStairGeometry2;
		}
		throw new InvalidOperationException("Thang chu L re quat phai co hai ve.");
	}

	public static ThreeFlightWinderStairGeometry eNGcFlGicui(StairLayout stairLayout_0)
	{
		if (stairLayout_0 != null)
		{
			IReadOnlyList<int> readOnlyList = stairLayout_0.RuATVT3QXrT();
			IReadOnlyList<int> readOnlyList2 = stairLayout_0.UWLTV370J76();
			if (readOnlyList.Count < 3)
			{
				throw new InvalidOperationException("Thang U ba ve re quat phai co ba ve.");
			}
			double stairWidthMm = stairLayout_0.StairWidthMm;
			double actualRiserMm = stairLayout_0.ActualRiserMm;
			double num = (double)readOnlyList2[0] * stairLayout_0.TreadMm;
			double num2 = (double)readOnlyList2[1] * stairLayout_0.TreadMm;
			double num3 = (double)readOnlyList2[2] * stairLayout_0.TreadMm;
			int num4 = Math.Max(1, stairLayout_0.FirstWinderStepCount);
			int num5 = Math.Max(1, stairLayout_0.SecondWinderStepCount);
			StairPoint3[] firstTurnBoundary = new StairPoint3[4]
			{
				new StairPoint3(0.0, num),
				new StairPoint3(stairWidthMm, num),
				new StairPoint3(stairWidthMm, num + stairWidthMm),
				new StairPoint3(0.0, num + stairWidthMm)
			};
			double num6 = stairWidthMm + num2;
			StairPoint3[] secondTurnBoundary = new StairPoint3[4]
			{
				new StairPoint3(num6, num),
				new StairPoint3(num6 + stairWidthMm, num),
				new StairPoint3(num6 + stairWidthMm, num + stairWidthMm),
				new StairPoint3(num6, num + stairWidthMm)
			};
			List<StairStepGeometry> firstWinderSteps = wGNcF9fPun8(0.0, num, stairWidthMm, num4, Math.PI, Math.PI / 2.0, bool_0: true, readOnlyList[0], actualRiserMm);
			int int_ = readOnlyList[0] + num4 - 1 + readOnlyList[1];
			List<StairStepGeometry> secondWinderSteps = wGNcF9fPun8(num6, num, stairWidthMm, num5, Math.PI / 2.0, 0.0, bool_0: false, int_, actualRiserMm);
			double num7 = Math.Sqrt(1.0 + Math.Pow(actualRiserMm / stairLayout_0.TreadMm, 2.0));
			double num8 = (double)readOnlyList[0] * actualRiserMm;
			double num9 = (double)(readOnlyList[0] + num4 - 1) * actualRiserMm;
			double num10 = (double)(readOnlyList[0] + num4 - 1 + readOnlyList[1]) * actualRiserMm;
			double num11 = (double)(readOnlyList[0] + num4 - 1 + readOnlyList[1] + num5 - 1) * actualRiserMm;
			StairPoint3[] firstConnectorBoundary = new StairPoint3[4]
			{
				new StairPoint3(stairWidthMm, num),
				new StairPoint3(stairWidthMm + stairLayout_0.WaistThicknessMm, num),
				new StairPoint3(stairWidthMm + stairLayout_0.WaistThicknessMm, num + stairWidthMm),
				new StairPoint3(stairWidthMm, num + stairWidthMm)
			};
			StairPoint3[] secondConnectorBoundary = new StairPoint3[4]
			{
				new StairPoint3(num6, num),
				new StairPoint3(num6 + stairWidthMm, num),
				new StairPoint3(num6 + stairWidthMm, num - stairLayout_0.WaistThicknessMm),
				new StairPoint3(num6, num - stairLayout_0.WaistThicknessMm)
			};
			ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = new ThreeFlightWinderStairGeometry
			{
				Flight1Risers = readOnlyList[0],
				Flight2Risers = readOnlyList[1],
				Flight3Risers = readOnlyList[2],
				FirstWinderRisers = num4,
				SecondWinderRisers = num5,
				Flight1LengthMm = num,
				Flight2LengthMm = num2,
				Flight3LengthMm = num3,
				Flight2StartCenter = new StairPoint3(stairWidthMm, num + stairWidthMm / 2.0, num9),
				Flight3StartCenter = new StairPoint3(num6 + stairWidthMm / 2.0, num, num11),
				FirstTurnBoundary = firstTurnBoundary,
				SecondTurnBoundary = secondTurnBoundary,
				FirstConnectorBoundary = firstConnectorBoundary,
				SecondConnectorBoundary = secondConnectorBoundary,
				FirstConnectorBottomElevationMm = num8 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm,
				FirstConnectorTopElevationMm = num9 - stairLayout_0.MortarThicknessMm * num7,
				SecondConnectorBottomElevationMm = num10 - stairLayout_0.MortarThicknessMm - stairLayout_0.WaistThicknessMm,
				SecondConnectorTopElevationMm = num11 - stairLayout_0.MortarThicknessMm * num7,
				FirstWinderSteps = firstWinderSteps,
				SecondWinderSteps = secondWinderSteps,
				WalkLine = LIYcFx945tI(stairWidthMm, num, num2, num3),
				ValidationError = string.Empty
			};
			threeFlightWinderStairGeometry2.ValidationError = eMVcFmojDfd(threeFlightWinderStairGeometry2, stairWidthMm, stairLayout_0.WaistThicknessMm, actualRiserMm);
			return threeFlightWinderStairGeometry2;
		}
		throw new ArgumentNullException("layout");
	}

	public static ThreeFlightStairGeometry RCwcFMDoaBH(StairLayout stairLayout_0)
	{
		if (stairLayout_0 != null)
		{
			IReadOnlyList<int> readOnlyList = stairLayout_0.RuATVT3QXrT();
			IReadOnlyList<int> readOnlyList2 = stairLayout_0.UWLTV370J76();
			if (readOnlyList.Count >= 3)
			{
				double stairWidthMm = stairLayout_0.StairWidthMm;
				double num = Math.Max(stairWidthMm, stairLayout_0.LandingDepthMm);
				double actualRiserMm = stairLayout_0.ActualRiserMm;
				double num2 = (double)readOnlyList2[0] * stairLayout_0.TreadMm;
				double num3 = (double)readOnlyList2[1] * stairLayout_0.TreadMm;
				double num4 = (double)readOnlyList2[2] * stairLayout_0.TreadMm;
				double num5 = num + num3;
				StairPoint3[] firstLandingBoundary = new StairPoint3[4]
				{
					new StairPoint3(0.0, num2),
					new StairPoint3(num, num2),
					new StairPoint3(num, num2 + stairWidthMm),
					new StairPoint3(0.0, num2 + stairWidthMm)
				};
				StairPoint3[] secondLandingBoundary = new StairPoint3[4]
				{
					new StairPoint3(num5, num2),
					new StairPoint3(num5 + num, num2),
					new StairPoint3(num5 + num, num2 + stairWidthMm),
					new StairPoint3(num5, num2 + stairWidthMm)
				};
				StairPoint3[] walkLine = new StairPoint3[6]
				{
					new StairPoint3(stairWidthMm / 2.0, num2 * 0.1),
					new StairPoint3(stairWidthMm / 2.0, num2 + stairWidthMm / 2.0),
					new StairPoint3(num, num2 + stairWidthMm / 2.0),
					new StairPoint3(num5, num2 + stairWidthMm / 2.0),
					new StairPoint3(num5 + num - stairWidthMm / 2.0, num2 + stairWidthMm / 2.0),
					new StairPoint3(num5 + num - stairWidthMm / 2.0, num2 - num4 * 0.9)
				};
				return new ThreeFlightStairGeometry
				{
					Flight1Risers = readOnlyList[0],
					Flight2Risers = readOnlyList[1],
					Flight3Risers = readOnlyList[2],
					Flight1LengthMm = num2,
					Flight2LengthMm = num3,
					Flight3LengthMm = num4,
					LandingSizeMm = num,
					Flight2StartCenter = new StairPoint3(num, num2 + stairWidthMm / 2.0, (double)readOnlyList[0] * actualRiserMm),
					Flight3StartCenter = new StairPoint3(num5 + num - stairWidthMm / 2.0, num2, (double)(readOnlyList[0] + readOnlyList[1]) * actualRiserMm),
					FirstLandingBoundary = firstLandingBoundary,
					SecondLandingBoundary = secondLandingBoundary,
					WalkLine = walkLine,
					ValidationError = ((num + 0.01 >= stairWidthMm) ? string.Empty : "Chieu nghi nho hon rong ve thang.")
				};
			}
			throw new InvalidOperationException("Thang U ba ve phai co ba ve.");
		}
		throw new ArgumentNullException("layout");
	}

	private static List<StairStepGeometry> wGNcF9fPun8(double double_0, double double_1, double double_2, int int_0, double double_3, double double_4, bool bool_0, int int_1, double double_5)
	{
		StairPoint3 item = ((!bool_0) ? new StairPoint3(double_0, double_1) : new StairPoint3(double_0 + double_2, double_1));
		StairPoint3 qHWt8fcAVU9nBwoytym3 = new StairPoint3((!bool_0) ? (double_0 + double_2) : double_0, double_1 + double_2);
		List<mZo2qxhxDWa09XBFbG02> list = new List<mZo2qxhxDWa09XBFbG02>(int_0 + 1);
		for (int i = 0; i <= int_0; i++)
		{
			double num = double_3 + (double_4 - double_3) * (double)i / (double)int_0;
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num);
			double num4 = double_2 / Math.Max(Math.Abs(num2), Math.Abs(num3));
			StairPoint3 qHWt8fcAVU9nBwoytym2_ = new StairPoint3(item.X + num2 * num4, item.Y + num3 * num4);
			bool bool_1 = ((!bool_0) ? (Math.Abs(qHWt8fcAVU9nBwoytym2_.Y - (double_1 + double_2)) <= 0.01) : (Math.Abs(qHWt8fcAVU9nBwoytym2_.X - double_0) <= 0.01));
			list.Add(new mZo2qxhxDWa09XBFbG02(qHWt8fcAVU9nBwoytym2_, bool_1));
		}
		List<StairStepGeometry> list2 = new List<StairStepGeometry>(int_0);
		for (int j = 0; j < int_0; j++)
		{
			List<StairPoint3> list3 = new List<StairPoint3>
			{
				item,
				list[j].Point
			};
			if (list[j].HitsLeft && !list[j + 1].HitsLeft && !C3ScF32K32h(list[j].Point, qHWt8fcAVU9nBwoytym3) && !C3ScF32K32h(list[j + 1].Point, qHWt8fcAVU9nBwoytym3))
			{
				list3.Add(qHWt8fcAVU9nBwoytym3);
			}
			list3.Add(list[j + 1].Point);
			double num5 = double_3 + (double_4 - double_3) * ((double)j + 0.5) / (double)int_0;
			double num6 = double_2 * 0.62 / Math.Max(Math.Abs(Math.Cos(num5)), Math.Abs(Math.Sin(num5)));
			int num7 = int_1 + j;
			double num8 = (double)num7 * double_5;
			list2.Add(new StairStepGeometry
			{
				StepNumber = num7,
				BottomElevationMm = ((j != 0) ? (num8 - double_5) : num8),
				TopElevationMm = num8,
				PlanPolygon = list3,
				LabelPoint = new StairPoint3(item.X + Math.Cos(num5) * num6, item.Y + Math.Sin(num5) * num6)
			});
		}
		return list2;
	}

	private static IReadOnlyList<StairPoint3> LIYcFx945tI(double double_0, double double_1, double double_2, double double_3)
	{
		List<StairPoint3> list = new List<StairPoint3>
		{
			new StairPoint3(double_0 / 2.0, double_1 * 0.1)
		};
		for (int i = 0; i <= 8; i++)
		{
			double num = Math.PI - (double)i * (Math.PI / 2.0) / 8.0;
			list.Add(new StairPoint3(double_0 + Math.Cos(num) * double_0 / 2.0, double_1 + Math.Sin(num) * double_0 / 2.0));
		}
		double num2 = double_0 + double_2;
		list.Add(new StairPoint3(num2 - double_2 * 0.1, double_1 + double_0 / 2.0));
		for (int j = 0; j <= 8; j++)
		{
			double num3 = Math.PI / 2.0 - (double)j * (Math.PI / 2.0) / 8.0;
			list.Add(new StairPoint3(num2 + Math.Cos(num3) * double_0 / 2.0, double_1 + Math.Sin(num3) * double_0 / 2.0));
		}
		list.Add(new StairPoint3(num2 + double_0 / 2.0, double_1 - double_3 * 0.9));
		return list;
	}

	private static string eMVcFmojDfd(ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry_0, double double_0, double double_1, double double_2)
	{
		if (threeFlightWinderStairGeometry_0.FirstConnectorBoundary == null || threeFlightWinderStairGeometry_0.FirstConnectorBoundary.Count != 4 || threeFlightWinderStairGeometry_0.SecondConnectorBoundary == null || threeFlightWinderStairGeometry_0.SecondConnectorBoundary.Count != 4)
		{
			return "Ban dung chuyen tiep thang U ba ve khong hop le.";
		}
		if (!C3ScF32K32h(threeFlightWinderStairGeometry_0.FirstConnectorBoundary[0], threeFlightWinderStairGeometry_0.FirstTurnBoundary[1]) || !C3ScF32K32h(threeFlightWinderStairGeometry_0.FirstConnectorBoundary[3], threeFlightWinderStairGeometry_0.FirstTurnBoundary[2]))
		{
			return "Ban dung thu nhat khong trung mep ra re quat.";
		}
		if (!C3ScF32K32h(threeFlightWinderStairGeometry_0.SecondConnectorBoundary[0], threeFlightWinderStairGeometry_0.SecondTurnBoundary[0]) || !C3ScF32K32h(threeFlightWinderStairGeometry_0.SecondConnectorBoundary[1], threeFlightWinderStairGeometry_0.SecondTurnBoundary[1]))
		{
			return "Ban dung thu hai khong trung mep ra re quat.";
		}
		if (!(Math.Abs(threeFlightWinderStairGeometry_0.FirstConnectorBoundary[1].X - threeFlightWinderStairGeometry_0.FirstConnectorBoundary[0].X - double_1) <= 0.01) || Math.Abs(threeFlightWinderStairGeometry_0.SecondConnectorBoundary[1].Y - threeFlightWinderStairGeometry_0.SecondConnectorBoundary[2].Y - double_1) > 0.01)
		{
			return "Chieu day ban dung khong bang chieu day ban thang.";
		}
		if (!(threeFlightWinderStairGeometry_0.FirstConnectorTopElevationMm > threeFlightWinderStairGeometry_0.FirstConnectorBottomElevationMm) || !(threeFlightWinderStairGeometry_0.SecondConnectorTopElevationMm > threeFlightWinderStairGeometry_0.SecondConnectorBottomElevationMm))
		{
			return "Chieu cao ban dung chuyen tiep khong hop le.";
		}
		double num = 0.0;
		foreach (StairStepGeometry firstWinderStep in threeFlightWinderStairGeometry_0.FirstWinderSteps)
		{
			if (pYccFTnNc8b(firstWinderStep.PlanPolygon))
			{
				return "Goc re quat thu nhat co canh qua ngan.";
			}
			if (kNucFjtyVyn(firstWinderStep.PlanPolygon, threeFlightWinderStairGeometry_0.FirstTurnBoundary))
			{
				if (Math.Abs(firstWinderStep.TopElevationMm - (double)firstWinderStep.StepNumber * double_2) <= 0.01)
				{
					num += B6LcFcAN0U5(firstWinderStep.PlanPolygon);
					continue;
				}
				return "Cao do bac re quat thu nhat chua danh bac dau cho mat ban BTCT phang.";
			}
			return "Goc re quat thu nhat vuot ra ngoai o chuyen tiep.";
		}
		if (threeFlightWinderStairGeometry_0.FirstWinderSteps.Count == 0 || Math.Abs(threeFlightWinderStairGeometry_0.FirstWinderSteps[threeFlightWinderStairGeometry_0.FirstWinderSteps.Count - 1].TopElevationMm - threeFlightWinderStairGeometry_0.Flight2StartCenter.Z) > 0.01)
		{
			return "Bac re quat cuoi goc thu nhat khong lien ke cao do ve thang tiep theo.";
		}
		double num2 = 0.0;
		foreach (StairStepGeometry secondWinderStep in threeFlightWinderStairGeometry_0.SecondWinderSteps)
		{
			if (!pYccFTnNc8b(secondWinderStep.PlanPolygon))
			{
				if (!kNucFjtyVyn(secondWinderStep.PlanPolygon, threeFlightWinderStairGeometry_0.SecondTurnBoundary))
				{
					return "Goc re quat thu hai vuot ra ngoai o chuyen tiep.";
				}
				if (Math.Abs(secondWinderStep.TopElevationMm - (double)secondWinderStep.StepNumber * double_2) > 0.01)
				{
					return "Cao do bac re quat thu hai chua danh bac dau cho mat ban BTCT phang.";
				}
				num2 += B6LcFcAN0U5(secondWinderStep.PlanPolygon);
				continue;
			}
			return "Goc re quat thu hai co canh qua ngan.";
		}
		if (threeFlightWinderStairGeometry_0.SecondWinderSteps.Count != 0 && Math.Abs(threeFlightWinderStairGeometry_0.SecondWinderSteps[threeFlightWinderStairGeometry_0.SecondWinderSteps.Count - 1].TopElevationMm - threeFlightWinderStairGeometry_0.Flight3StartCenter.Z) <= 0.01)
		{
			double num3 = Math.Max(1.0, double_0 * double_0 * 1E-06);
			if (Math.Abs(num - double_0 * double_0) <= num3)
			{
				if (!(Math.Abs(num2 - double_0 * double_0) > num3))
				{
					return string.Empty;
				}
				return "Goc re quat thu hai khong phu kin vung chuyen tiep.";
			}
			return "Goc re quat thu nhat khong phu kin vung chuyen tiep.";
		}
		return "Bac re quat cuoi goc thu hai khong lien ke cao do ve thang tiep theo.";
	}

	private static bool kNucFjtyVyn(IReadOnlyList<StairPoint3> ireadOnlyList_0, IReadOnlyList<StairPoint3> ireadOnlyList_1)
	{
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MinValue;
		foreach (StairPoint3 item in ireadOnlyList_1)
		{
			num = Math.Min(num, item.X);
			num2 = Math.Min(num2, item.Y);
			num3 = Math.Max(num3, item.X);
			num4 = Math.Max(num4, item.Y);
		}
		foreach (StairPoint3 item2 in ireadOnlyList_0)
		{
			if (!(item2.X >= num - 0.01) || item2.X > num3 + 0.01 || item2.Y < num2 - 0.01 || item2.Y > num4 + 0.01)
			{
				return false;
			}
		}
		return true;
	}

	private static IReadOnlyList<StairPoint3> R24cFNVPEtt(double double_0, double double_1, double double_2)
	{
		double num = double_0 * 0.5;
		List<StairPoint3> list = new List<StairPoint3>
		{
			new StairPoint3(double_0 / 2.0, double_1 * 0.1)
		};
		StairPoint3 qHWt8fcAVU9nBwoytym3 = new StairPoint3(double_0, double_1);
		for (int i = 0; i <= 8; i++)
		{
			double num2 = Math.PI - (double)i * (Math.PI / 2.0) / 8.0;
			list.Add(new StairPoint3(qHWt8fcAVU9nBwoytym3.X + Math.Cos(num2) * num, qHWt8fcAVU9nBwoytym3.Y + Math.Sin(num2) * num));
		}
		list.Add(new StairPoint3(double_0 + double_2 * 0.9, double_1 + double_0 / 2.0));
		return list;
	}

	private static string Validate(TwoFlightStairGeometry geometry, double width, double riserHeight)
	{
		StairPoint3 qHWt8fcAVU9nBwoytym2_ = new StairPoint3(0.0, geometry.Flight1LengthMm);
		StairPoint3 pivot = geometry.Pivot;
		StairPoint3 pivot2 = geometry.Pivot;
		StairPoint3 stairPoint3_2 = new StairPoint3(width, geometry.Flight1LengthMm + width);
		if (!C3ScF32K32h(qHWt8fcAVU9nBwoytym2_, geometry.TurnBoundary[0]) || !C3ScF32K32h(pivot, geometry.TurnBoundary[1]))
		{
			return "Canh cuoi ve 1 khong trung canh vao re quat.";
		}
		if (!C3ScF32K32h(pivot2, geometry.TurnBoundary[1]) || !C3ScF32K32h(stairPoint3_2, geometry.TurnBoundary[2]))
		{
			return "Canh dau ve 2 khong trung canh ra re quat.";
		}
		if (geometry.VerticalConnectorBoundary == null || geometry.VerticalConnectorBoundary.Count != 4)
		{
			return "Ban dung chuyen tiep ve 2 khong hop le.";
		}
		if (!C3ScF32K32h(geometry.VerticalConnectorBoundary[0], geometry.TurnBoundary[1]) || !C3ScF32K32h(geometry.VerticalConnectorBoundary[3], geometry.TurnBoundary[2]))
		{
			return "Ban dung khong trung mep ra re quat.";
		}
		if (Math.Abs(geometry.VerticalConnectorBoundary[1].X - geometry.VerticalConnectorBoundary[0].X - geometry.Flight2ConcreteOffsetMm) <= 0.01)
		{
			if (geometry.VerticalConnectorTopElevationMm > geometry.VerticalConnectorBottomElevationMm)
			{
				double num = 0.0;
				foreach (StairStepGeometry winderStep in geometry.WinderSteps)
				{
					if (pYccFTnNc8b(winderStep.PlanPolygon))
					{
						return "Mui re quat co diem trung hoac canh qua ngan.";
					}
					if (Math.Abs(winderStep.TopElevationMm - (double)winderStep.StepNumber * riserHeight) <= 0.01)
					{
						num += B6LcFcAN0U5(winderStep.PlanPolygon);
						continue;
					}
					return "Cao do bac re quat chua danh bac dau cho mat ban BTCT phang.";
				}
				if (geometry.WinderSteps.Count != 0 && Math.Abs(geometry.WinderSteps[geometry.WinderSteps.Count - 1].TopElevationMm - geometry.Flight2StartCenter.Z) <= 0.01)
				{
					if (Math.Abs(num - width * width) <= Math.Max(1.0, width * width * 1E-06))
					{
						return string.Empty;
					}
					return "Cac mui re quat khong phu kin vung chuyen tiep.";
				}
				return "Bac re quat cuoi khong lien ke cao do ve thang thu hai.";
			}
			return "Chieu cao ban dung chuyen tiep ve 2 khong hop le.";
		}
		return "Chieu day ban dung khong bang chieu day ban thang.";
	}

	private static double B6LcFcAN0U5(IReadOnlyList<StairPoint3> ireadOnlyList_0)
	{
		double num = 0.0;
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			StairPoint3 qHWt8fcAVU9nBwoytym3 = ireadOnlyList_0[i];
			StairPoint3 qHWt8fcAVU9nBwoytym4 = ireadOnlyList_0[(i + 1) % ireadOnlyList_0.Count];
			num += qHWt8fcAVU9nBwoytym3.X * qHWt8fcAVU9nBwoytym4.Y - qHWt8fcAVU9nBwoytym4.X * qHWt8fcAVU9nBwoytym3.Y;
		}
		return Math.Abs(num) * 0.5;
	}

	private static bool pYccFTnNc8b(IReadOnlyList<StairPoint3> ireadOnlyList_0)
	{
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			StairPoint3 qHWt8fcAVU9nBwoytym3 = ireadOnlyList_0[i];
			StairPoint3 qHWt8fcAVU9nBwoytym4 = ireadOnlyList_0[(i + 1) % ireadOnlyList_0.Count];
			double num = qHWt8fcAVU9nBwoytym3.X - qHWt8fcAVU9nBwoytym4.X;
			double num2 = qHWt8fcAVU9nBwoytym3.Y - qHWt8fcAVU9nBwoytym4.Y;
			if (!(Math.Sqrt(num * num + num2 * num2) > 0.01))
			{
				return true;
			}
		}
		return false;
	}

	private static bool C3ScF32K32h(StairPoint3 stairPoint3_0, StairPoint3 stairPoint3_1)
	{
		if (Math.Abs(stairPoint3_0.X - stairPoint3_1.X) > 0.01)
		{
			return false;
		}
		return Math.Abs(stairPoint3_0.Y - stairPoint3_1.Y) <= 0.01;
	}

	internal static bool KuYBW2rU2MdGii2RCMWI()
	{
		return uH2iW8rU08VkPMn3V9UA == null;
	}
}

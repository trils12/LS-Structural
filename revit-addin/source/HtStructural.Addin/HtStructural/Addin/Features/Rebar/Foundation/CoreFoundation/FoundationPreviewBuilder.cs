using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Foundation.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public static class FoundationPreviewBuilder
{
	private static object rytrbawz0UYsOREb26uL;

	public static FoundationPreviewData c5pijHpvwe7(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationSlabModel foundationSlabModel_0, FoundationGroupModel foundationGroupModel_0)
	{
		FoundationPreviewData foundationPreviewData = new FoundationPreviewData();
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null || foundationSlabModel_0 == null || foundationGroupModel_0 == null)
		{
			return foundationPreviewData;
		}
		XYZ xyz_ = efj1Pjn2Mp6NNsuaeNp6_0.DirectionX ?? XYZ.BasisX;
		XYZ xYZ = efj1Pjn2Mp6NNsuaeNp6_0.DirectionY ?? XYZ.BasisY;
		FoundationStepAnchorSettings coreRebarSettings = foundationGroupModel_0.CoreRebarSettings;
		if (coreRebarSettings != null && coreRebarSettings.IsEnabled && efj1Pjn2Mp6NNsuaeNp6_0.CoreBoundaryVertices != null && efj1Pjn2Mp6NNsuaeNp6_0.CoreBoundaryVertices.Count >= 3)
		{
			TlpijUvGSwu(foundationPreviewData, efj1Pjn2Mp6NNsuaeNp6_0, foundationSlabModel_0, foundationGroupModel_0.CoreRebarSettings);
			iqiijLyOhP0(foundationPreviewData, efj1Pjn2Mp6NNsuaeNp6_0, foundationSlabModel_0, foundationGroupModel_0.CoreRebarSettings);
		}
		DQZijCSg8kJ(foundationPreviewData, efj1Pjn2Mp6NNsuaeNp6_0, foundationSlabModel_0, foundationGroupModel_0, xyz_, xYZ);
		iDbijiRBS8w(foundationPreviewData, efj1Pjn2Mp6NNsuaeNp6_0, foundationSlabModel_0, foundationGroupModel_0, xyz_, xYZ);
		qRWije5QOt3(foundationPreviewData, efj1Pjn2Mp6NNsuaeNp6_0, foundationSlabModel_0, foundationGroupModel_0, xyz_, xYZ);
		QVMijMNW0Yc(foundationPreviewData, efj1Pjn2Mp6NNsuaeNp6_0, foundationSlabModel_0, foundationGroupModel_0, xyz_, xYZ);
		PL4ijmjf7aa(foundationPreviewData, efj1Pjn2Mp6NNsuaeNp6_0, foundationSlabModel_0, foundationGroupModel_0, xyz_, xYZ);
		return foundationPreviewData;
	}

	private static void TlpijUvGSwu(FoundationPreviewData foundationPreviewData_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationSlabModel foundationSlabModel_0, FoundationStepAnchorSettings foundationStepAnchorSettings_0)
	{
		List<(double, double)> list = N5QijRT3XRM(efj1Pjn2Mp6NNsuaeNp6_0.CoreBoundaryVertices, foundationSlabModel_0.CoverSide);
		if (list.Count < 3)
		{
			return;
		}
		double thickness = efj1Pjn2Mp6NNsuaeNp6_0.Thickness;
		double num = efj1Pjn2Mp6NNsuaeNp6_0.CoreTopElevationMm - foundationSlabModel_0.CoverTop;
		double num2 = Math.Max(foundationSlabModel_0.CoverBottom, thickness - Math.Max(0.0, foundationStepAnchorSettings_0.VerticalAnchorLength));
		if (!(num > num2))
		{
			return;
		}
		double num3 = Math.Max(50.0, foundationStepAnchorSettings_0.VerticalSpacing);
		for (int i = 0; i < list.Count; i++)
		{
			(double, double) tuple = list[i];
			(double, double) tuple2 = list[(i + 1) % list.Count];
			double num4 = tuple2.Item1 - tuple.Item1;
			double num5 = tuple2.Item2 - tuple.Item2;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (num6 >= 1.0)
			{
				int num7 = Math.Max(1, (int)Math.Floor(num6 / num3));
				for (int j = 0; j < num7; j++)
				{
					double num8 = ((num7 != 1) ? ((double)j / (double)num7) : 0.5);
					double x = tuple.Item1 + num4 * num8;
					double y = tuple.Item2 + num5 * num8;
					FoundationPreviewBar foundationPreviewBar = new FoundationPreviewBar
					{
						Kind = FoundationPreviewBarKind.CoreVertical,
						Diameter = foundationStepAnchorSettings_0.VerticalDiameter,
						Color = "#66BB6A",
						IsCoreBar = true,
						IsClosed = false
					};
					foundationPreviewBar.Points.Add(new FoundationPoint3
					{
						X = x,
						Y = y,
						Z = num2
					});
					foundationPreviewBar.Points.Add(new FoundationPoint3
					{
						X = x,
						Y = y,
						Z = num
					});
					foundationPreviewData_0.Bars.Add(foundationPreviewBar);
				}
			}
		}
	}

	private static void iqiijLyOhP0(FoundationPreviewData foundationPreviewData_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationSlabModel foundationSlabModel_0, FoundationStepAnchorSettings foundationStepAnchorSettings_0)
	{
		List<(double, double)> list = N5QijRT3XRM(efj1Pjn2Mp6NNsuaeNp6_0.CoreBoundaryVertices, foundationSlabModel_0.CoverSide);
		if (list.Count < 3)
		{
			return;
		}
		double num = efj1Pjn2Mp6NNsuaeNp6_0.Thickness + foundationSlabModel_0.CoverTop;
		double num2 = efj1Pjn2Mp6NNsuaeNp6_0.CoreTopElevationMm - foundationSlabModel_0.CoverTop;
		if (!(num2 > num))
		{
			return;
		}
		double num3 = Math.Max(50.0, foundationStepAnchorSettings_0.HorizontalSpacing);
		int num4 = Math.Max(1, (int)Math.Floor((num2 - num) / num3) + 1);
		double num5 = ((num4 <= 1) ? 0.0 : ((num2 - num) / (double)(num4 - 1)));
		for (int i = 0; i < num4; i++)
		{
			double z = ((num4 != 1) ? (num + (double)i * num5) : ((num + num2) / 2.0));
			FoundationPreviewBar foundationPreviewBar = new FoundationPreviewBar
			{
				Kind = FoundationPreviewBarKind.CoreHorizontal,
				Diameter = foundationStepAnchorSettings_0.HorizontalDiameter,
				Color = "#FFEE58",
				IsCoreBar = true,
				IsClosed = true
			};
			foreach (var item in list)
			{
				foundationPreviewBar.Points.Add(new FoundationPoint3
				{
					X = item.Item1,
					Y = item.Item2,
					Z = z
				});
			}
			if (list.Count > 0)
			{
				foundationPreviewBar.Points.Add(new FoundationPoint3
				{
					X = list[0].Item1,
					Y = list[0].Item2,
					Z = z
				});
			}
			foundationPreviewData_0.Bars.Add(foundationPreviewBar);
		}
	}

	private static void DQZijCSg8kJ(FoundationPreviewData foundationPreviewData_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationSlabModel foundationSlabModel_0, FoundationGroupModel foundationGroupModel_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices == null || efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices.Count < 3)
		{
			return;
		}
		List<(double, double)> list_ = CClij3Rt2xI(efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices, xyz_0, xyz_1);
		List<List<(double, double)>> list_2 = (from h in efj1Pjn2Mp6NNsuaeNp6_0.BoundaryHoles ?? new List<List<(double, double)>>()
			where h != null && h.Count >= 3
			select CClij3Rt2xI(h, xyz_0, xyz_1)).ToList();
		foreach (FoundationRebarSetting item in foundationGroupModel_0.BottomRebarList.Where((FoundationRebarSetting x) => x.IsEnabled))
		{
			bool flag = item.Direction == "X";
			if (!efj1Pjn2Mp6NNsuaeNp6_0.HasSlopedChamferBottom)
			{
				double num = jq7ijPmCnsY(item.Diameter);
				double double_ = foundationSlabModel_0.CoverBottom + num / 2.0 + (flag ? 0.0 : num);
				double double_2 = (item.BendEnabled ? item.BendLength : Math.Max(150.0, efj1Pjn2Mp6NNsuaeNp6_0.Thickness - foundationSlabModel_0.CoverTop - foundationSlabModel_0.CoverBottom));
				R0AijNVIcGD(foundationPreviewData_0, list_, null, (!flag) ? FoundationPreviewBarKind.BottomY : FoundationPreviewBarKind.BottomX, item.Diameter, "#42A5F5", item.Spacing, flag, double_, foundationSlabModel_0.CoverSide, double_2, bool_1: true, 0.0, xyz_0, xyz_1);
			}
			else
			{
				NWPijDQWk1x(foundationPreviewData_0, efj1Pjn2Mp6NNsuaeNp6_0, foundationSlabModel_0, foundationGroupModel_0, item, flag, xyz_0, xyz_1);
			}
		}
		foreach (FoundationRebarSetting item2 in foundationGroupModel_0.TopRebarList.Where((FoundationRebarSetting x) => x.IsEnabled))
		{
			bool flag2 = item2.Direction == "X";
			double num2 = jq7ijPmCnsY(item2.Diameter);
			double double_3 = efj1Pjn2Mp6NNsuaeNp6_0.Thickness - foundationSlabModel_0.CoverTop - num2 / 2.0 - (flag2 ? 0.0 : num2);
			double double_4 = (item2.BendEnabled ? item2.BendLength : 0.0);
			R0AijNVIcGD(foundationPreviewData_0, list_, list_2, (!flag2) ? FoundationPreviewBarKind.TopY : FoundationPreviewBarKind.TopX, item2.Diameter, "#EF5350", item2.Spacing, flag2, double_3, foundationSlabModel_0.CoverSide, double_4, bool_1: false, 0.0, xyz_0, xyz_1);
		}
		if (!efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep || efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation == null)
		{
			return;
		}
		FoundationItemModel compositeInnerFoundation = efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation;
		List<(double, double)> list_3 = CClij3Rt2xI(efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices, xyz_0, xyz_1);
		double thickness = compositeInnerFoundation.Thickness;
		foreach (FoundationRebarSetting item3 in foundationGroupModel_0.TopRebarList.Where((FoundationRebarSetting x) => x.IsEnabled))
		{
			bool flag3 = item3.Direction == "X";
			double num3 = jq7ijPmCnsY(item3.Diameter);
			double double_5 = thickness - foundationSlabModel_0.CoverTop - num3 / 2.0 - ((!flag3) ? num3 : 0.0);
			double double_6 = (foundationGroupModel_0.CoreRebarSettings?.StepTopDevelopmentMultiplier ?? 40.0) * num3;
			R0AijNVIcGD(foundationPreviewData_0, list_3, null, (!flag3) ? FoundationPreviewBarKind.TopY : FoundationPreviewBarKind.TopX, item3.Diameter, "#FFA726", item3.Spacing, flag3, double_5, foundationSlabModel_0.CoverSide, 0.0, bool_1: false, double_6, xyz_0, xyz_1);
		}
	}

	private static void iDbijiRBS8w(FoundationPreviewData foundationPreviewData_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationSlabModel foundationSlabModel_0, FoundationGroupModel foundationGroupModel_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (foundationGroupModel_0.BottomReinforceList == null)
		{
			return;
		}
		foreach (FoundationReinforceZone item in foundationGroupModel_0.BottomReinforceList.Where((FoundationReinforceZone x) => x.IsEnabled))
		{
			double num = ((item.ZoneLength <= 0.0) ? efj1Pjn2Mp6NNsuaeNp6_0.Length : item.ZoneLength);
			double num2 = ((item.ZoneWidth <= 0.0) ? efj1Pjn2Mp6NNsuaeNp6_0.Width : item.ZoneWidth);
			double num3 = efj1Pjn2Mp6NNsuaeNp6_0.Length / 2.0;
			double num4 = efj1Pjn2Mp6NNsuaeNp6_0.Width / 2.0;
			List<(double, double)> list_ = CClij3Rt2xI(new List<(double, double)>
			{
				(num3 - num / 2.0, num4 - num2 / 2.0),
				(num3 + num / 2.0, num4 - num2 / 2.0),
				(num3 + num / 2.0, num4 + num2 / 2.0),
				(num3 - num / 2.0, num4 + num2 / 2.0)
			}, xyz_0, xyz_1);
			if (item.IsXEnabled)
			{
				double num5 = jq7ijPmCnsY(item.DiameterX);
				double double_ = foundationSlabModel_0.CoverBottom + num5 * 2.0;
				R0AijNVIcGD(foundationPreviewData_0, list_, null, FoundationPreviewBarKind.ReinforceX, item.DiameterX, "#AB47BC", item.Spacing, bool_0: true, double_, foundationSlabModel_0.CoverSide, 0.0, bool_1: false, 0.0, xyz_0, xyz_1);
			}
			if (item.IsYEnabled)
			{
				double num6 = jq7ijPmCnsY(item.DiameterY);
				double double_2 = foundationSlabModel_0.CoverBottom + num6 * 3.0;
				R0AijNVIcGD(foundationPreviewData_0, list_, null, FoundationPreviewBarKind.ReinforceY, item.DiameterY, "#26C6DA", item.Spacing, bool_0: false, double_2, foundationSlabModel_0.CoverSide, 0.0, bool_1: false, 0.0, xyz_0, xyz_1);
			}
		}
	}

	private static void qRWije5QOt3(FoundationPreviewData foundationPreviewData_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationSlabModel foundationSlabModel_0, FoundationGroupModel foundationGroupModel_0, XYZ xyz_0, object object_1)
	{
		List<(double, double)> boundaryVertices = efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices;
		if (boundaryVertices == null || boundaryVertices.Count < 3)
		{
			return;
		}
		FoundationRebarSetting foundationRebarSetting2 = foundationGroupModel_0.TopRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting foundationRebarSetting3 = foundationGroupModel_0.TopRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		FoundationRebarSetting foundationRebarSetting4 = foundationGroupModel_0.BottomRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting? obj = foundationGroupModel_0.BottomRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		double num = jq7ijPmCnsY(foundationRebarSetting2?.Diameter);
		double num2 = jq7ijPmCnsY(foundationRebarSetting3?.Diameter);
		double num3 = jq7ijPmCnsY(foundationRebarSetting4?.Diameter);
		double num4 = jq7ijPmCnsY(obj?.Diameter);
		bool isTopSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsTopSwap;
		double num5 = (isTopSwap ? num2 : num);
		double num6 = (isTopSwap ? num : num2);
		double num7 = efj1Pjn2Mp6NNsuaeNp6_0.Thickness - foundationSlabModel_0.CoverTop - num5 - num6 / 2.0;
		bool isBottomSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsBottomSwap;
		double num8 = ((!isBottomSwap) ? num3 : num4);
		double num9 = (isBottomSwap ? num3 : num4);
		double num10 = ((!efj1Pjn2Mp6NNsuaeNp6_0.HasSlopedChamferBottom) ? 0.0 : (efj1Pjn2Mp6NNsuaeNp6_0.Thickness - efj1Pjn2Mp6NNsuaeNp6_0.WingThickness)) + foundationSlabModel_0.CoverBottom + num8 + num9 / 2.0;
		double num11 = num7 - num10;
		if (foundationGroupModel_0.SideVerticalRebarList != null)
		{
			List<(double, double)> list = N5QijRT3XRM(boundaryVertices, foundationSlabModel_0.CoverSide);
			foreach (FoundationRebarSetting item in foundationGroupModel_0.SideVerticalRebarList.Where((FoundationRebarSetting s) => s.IsEnabled))
			{
				double num12 = Math.Max(50.0, item.Spacing);
				jq7ijPmCnsY(item.Diameter);
				double z = num10;
				double z2 = num7;
				double num13 = ((item.BendLength <= 0.0) ? ((double)(item.BendEnabled ? 150 : 0)) : item.BendLength);
				for (int num14 = 0; num14 < list.Count; num14++)
				{
					(double, double) tuple = list[num14];
					(double, double) tuple2 = list[(num14 + 1) % list.Count];
					double num15 = tuple2.Item1 - tuple.Item1;
					double num16 = tuple2.Item2 - tuple.Item2;
					double num17 = Math.Sqrt(num15 * num15 + num16 * num16);
					if (!(num17 >= 1.0))
					{
						continue;
					}
					bool flag = Math.Abs((num15 * xyz_0.X + num16 * xyz_0.Y) / num17) > 0.7;
					if ((item.Direction == "X" && !flag) || ((item.Direction == "Y") & flag))
					{
						continue;
					}
					int num18 = Math.Max(1, (int)Math.Floor(num17 / num12));
					for (int num19 = 0; num19 <= num18; num19++)
					{
						double num20 = ((num18 == 0) ? 0.5 : ((double)num19 / (double)num18));
						double num21 = tuple.Item1 + num15 * num20;
						double num22 = tuple.Item2 + num16 * num20;
						double num23 = (0.0 - num16) / num17;
						double num24 = num15 / num17;
						FoundationPreviewBar foundationPreviewBar = new FoundationPreviewBar
						{
							Kind = FoundationPreviewBarKind.SideVertical,
							Diameter = item.Diameter,
							Color = "#EC407A",
							IsCoreBar = false,
							IsClosed = false
						};
						if (!(num13 <= 0.0))
						{
							foundationPreviewBar.Points.Add(new FoundationPoint3
							{
								X = num21 + num23 * num13,
								Y = num22 + num24 * num13,
								Z = z
							});
						}
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = num21,
							Y = num22,
							Z = z
						});
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = num21,
							Y = num22,
							Z = z2
						});
						if (!(num13 <= 0.0))
						{
							foundationPreviewBar.Points.Add(new FoundationPoint3
							{
								X = num21 + num23 * num13,
								Y = num22 + num24 * num13,
								Z = z2
							});
						}
						foundationPreviewData_0.Bars.Add(foundationPreviewBar);
					}
				}
				if (!efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep || efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices == null || efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices.Count < 3)
				{
					continue;
				}
				double num25 = ((efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation != null) ? efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation.Thickness : 0.0) + foundationSlabModel_0.CoverSide;
				double num26 = efj1Pjn2Mp6NNsuaeNp6_0.Thickness - foundationSlabModel_0.CoverTop;
				if (!(num26 > num25))
				{
					continue;
				}
				double num27 = jq7ijPmCnsY(item.Diameter) / 2.0;
				List<(double, double)> list2 = N5QijRT3XRM(efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices, 0.0 - (foundationSlabModel_0.CoverSide + num27));
				for (int num28 = 0; num28 < list2.Count; num28++)
				{
					(double, double) tuple3 = list2[num28];
					(double, double) tuple4 = list2[(num28 + 1) % list2.Count];
					double num29 = tuple4.Item1 - tuple3.Item1;
					double num30 = tuple4.Item2 - tuple3.Item2;
					double num31 = Math.Sqrt(num29 * num29 + num30 * num30);
					if (!(num31 >= 1.0))
					{
						continue;
					}
					bool flag2 = Math.Abs((num29 * xyz_0.X + num30 * xyz_0.Y) / num31) > 0.7;
					if ((item.Direction == "X" && !flag2) || ((item.Direction == "Y") & flag2))
					{
						continue;
					}
					int num32 = Math.Max(1, (int)Math.Floor(num31 / num12));
					for (int num33 = 0; num33 <= num32; num33++)
					{
						double num34 = ((num32 != 0) ? ((double)num33 / (double)num32) : 0.5);
						double num35 = tuple3.Item1 + num29 * num34;
						double num36 = tuple3.Item2 + num30 * num34;
						double num37 = num30 / num31;
						double num38 = (0.0 - num29) / num31;
						FoundationPreviewBar foundationPreviewBar2 = new FoundationPreviewBar
						{
							Kind = FoundationPreviewBarKind.SideVertical,
							Diameter = item.Diameter,
							Color = "#EC407A",
							IsCoreBar = false,
							IsClosed = false
						};
						if (num13 > 0.0)
						{
							foundationPreviewBar2.Points.Add(new FoundationPoint3
							{
								X = num35 + num37 * num13,
								Y = num36 + num38 * num13,
								Z = num25
							});
						}
						foundationPreviewBar2.Points.Add(new FoundationPoint3
						{
							X = num35,
							Y = num36,
							Z = num25
						});
						foundationPreviewBar2.Points.Add(new FoundationPoint3
						{
							X = num35,
							Y = num36,
							Z = num26
						});
						if (!(num13 <= 0.0))
						{
							foundationPreviewBar2.Points.Add(new FoundationPoint3
							{
								X = num35 + num37 * num13,
								Y = num36 + num38 * num13,
								Z = num26
							});
						}
						foundationPreviewData_0.Bars.Add(foundationPreviewBar2);
					}
				}
			}
		}
		if (foundationGroupModel_0.SideHorizontalRebarList == null)
		{
			return;
		}
		foreach (FoundationRebarSetting item2 in foundationGroupModel_0.SideHorizontalRebarList.Where((FoundationRebarSetting s) => s.IsEnabled))
		{
			int num39 = ((item2.WingQuantity <= 0) ? item2.Quantity : item2.WingQuantity);
			if (num39 <= 0)
			{
				continue;
			}
			double num40 = ((foundationGroupModel_0.SideVerticalRebarList == null || !foundationGroupModel_0.SideVerticalRebarList.Any((FoundationRebarSetting s) => s.IsEnabled)) ? 0.0 : jq7ijPmCnsY(foundationGroupModel_0.SideVerticalRebarList.FirstOrDefault((FoundationRebarSetting s) => s.IsEnabled)?.Diameter));
			double num41 = jq7ijPmCnsY(item2.Diameter) / 2.0;
			double num42 = foundationSlabModel_0.CoverSide + num40 + num41;
			if (num11 <= 0.0)
			{
				continue;
			}
			double num43 = num11 / (double)(num39 + 1);
			List<(double, double)> list3 = N5QijRT3XRM(boundaryVertices, num42);
			List<(double, double)> list4 = null;
			double num44 = 0.0;
			double num45 = 0.0;
			if (efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices != null && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices.Count >= 3)
			{
				num44 = ((efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation != null) ? efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation.Thickness : 0.0) + foundationSlabModel_0.CoverSide;
				num45 = efj1Pjn2Mp6NNsuaeNp6_0.Thickness - foundationSlabModel_0.CoverTop;
				list4 = N5QijRT3XRM(efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices, 0.0 - num42);
			}
			for (int num46 = 0; num46 < num39; num46++)
			{
				double num47 = num7 - (double)(num46 + 1) * num43;
				FoundationPreviewBar foundationPreviewBar3 = new FoundationPreviewBar
				{
					Kind = FoundationPreviewBarKind.SideHorizontal,
					Diameter = item2.Diameter,
					Color = "#26A69A",
					IsCoreBar = false,
					IsClosed = true
				};
				foreach (var item3 in list3)
				{
					foundationPreviewBar3.Points.Add(new FoundationPoint3
					{
						X = item3.Item1,
						Y = item3.Item2,
						Z = num47
					});
				}
				if (list3.Count > 0)
				{
					foundationPreviewBar3.Points.Add(new FoundationPoint3
					{
						X = list3[0].Item1,
						Y = list3[0].Item2,
						Z = num47
					});
				}
				foundationPreviewData_0.Bars.Add(foundationPreviewBar3);
				if (list4 == null || !(num47 >= num44 - 0.0001) || !(num47 <= num45 + 0.0001))
				{
					continue;
				}
				FoundationPreviewBar foundationPreviewBar4 = new FoundationPreviewBar
				{
					Kind = FoundationPreviewBarKind.SideHorizontal,
					Diameter = item2.Diameter,
					Color = "#26A69A",
					IsCoreBar = false,
					IsClosed = true
				};
				foreach (var item4 in list4)
				{
					foundationPreviewBar4.Points.Add(new FoundationPoint3
					{
						X = item4.Item1,
						Y = item4.Item2,
						Z = num47
					});
				}
				if (list4.Count > 0)
				{
					foundationPreviewBar4.Points.Add(new FoundationPoint3
					{
						X = list4[0].Item1,
						Y = list4[0].Item2,
						Z = num47
					});
				}
				foundationPreviewData_0.Bars.Add(foundationPreviewBar4);
			}
		}
	}

	public static void kIgijlgZ8K6(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, double double_0, double double_1, XYZ xyz_0, object object_1, out double double_2, out double double_3)
	{
		double_2 = 0.0;
		double_3 = efj1Pjn2Mp6NNsuaeNp6_0?.Thickness ?? 0.0;
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null)
		{
			return;
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.HasSlopedChamferBottom && efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices != null && efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices.Count >= 3)
		{
			XYZ dX = xyz_0 ?? XYZ.BasisX;
			XYZ dY = (XYZ)(object_1 ?? XYZ.BasisY);
			double num = double_0 * dX.X + double_1 * dX.Y;
			double num2 = double_0 * dY.X + double_1 * dY.Y;
			List<(double, double)> source = efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices.Select(((double X, double Y) p) => (p.X * dX.X + p.Y * dX.Y, p.X * dY.X + p.Y * dY.Y)).ToList();
			double num3 = source.Min(((double U, double V) p) => p.U);
			double num4 = source.Max(((double U, double V) p) => p.U);
			double num5 = source.Min(((double U, double V) p) => p.V);
			double num6 = source.Max(((double U, double V) p) => p.V);
			double thickness = efj1Pjn2Mp6NNsuaeNp6_0.Thickness;
			double wingThickness = efj1Pjn2Mp6NNsuaeNp6_0.WingThickness;
			double num7 = thickness - wingThickness;
			double wingLeftLengthX = efj1Pjn2Mp6NNsuaeNp6_0.WingLeftLengthX;
			double chamferRunLeftX = efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunLeftX;
			double wingRightLengthX = efj1Pjn2Mp6NNsuaeNp6_0.WingRightLengthX;
			double chamferRunRightX = efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunRightX;
			double wingBottomLengthY = efj1Pjn2Mp6NNsuaeNp6_0.WingBottomLengthY;
			double chamferRunBottomY = efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunBottomY;
			double wingTopLengthY = efj1Pjn2Mp6NNsuaeNp6_0.WingTopLengthY;
			double chamferRunTopY = efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunTopY;
			double val = 1.0;
			if (!(num <= num3 + wingLeftLengthX))
			{
				if (!(num >= num4 - wingRightLengthX))
				{
					if (chamferRunLeftX <= 10.0 || !(num < num3 + wingLeftLengthX + chamferRunLeftX))
					{
						if (!(chamferRunRightX <= 10.0) && num > num4 - wingRightLengthX - chamferRunRightX)
						{
							val = (num4 - wingRightLengthX - num) / chamferRunRightX;
						}
					}
					else
					{
						val = (num - (num3 + wingLeftLengthX)) / chamferRunLeftX;
					}
				}
				else
				{
					val = 0.0;
				}
			}
			else
			{
				val = 0.0;
			}
			double val2 = 1.0;
			if (num2 > num5 + wingBottomLengthY)
			{
				if (num2 < num6 - wingTopLengthY)
				{
					if (chamferRunBottomY <= 10.0 || !(num2 < num5 + wingBottomLengthY + chamferRunBottomY))
					{
						if (!(chamferRunTopY <= 10.0) && num2 > num6 - wingTopLengthY - chamferRunTopY)
						{
							val2 = (num6 - wingTopLengthY - num2) / chamferRunTopY;
						}
					}
					else
					{
						val2 = (num2 - (num5 + wingBottomLengthY)) / chamferRunBottomY;
					}
				}
				else
				{
					val2 = 0.0;
				}
			}
			else
			{
				val2 = 0.0;
			}
			val = Math.Max(0.0, Math.Min(1.0, val));
			val2 = Math.Max(0.0, Math.Min(1.0, val2));
			double num8 = Math.Min(val, val2);
			double_2 = (1.0 - num8) * num7;
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices != null && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices.Count >= 3 && GkOijjyIRXu((double_0, double_1), efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices))
		{
			double_3 = ((efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation == null) ? (efj1Pjn2Mp6NNsuaeNp6_0.Thickness - 1200.0) : efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation.Thickness);
		}
	}

	private static void QVMijMNW0Yc(FoundationPreviewData foundationPreviewData_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationSlabModel foundationSlabModel_0, FoundationGroupModel foundationGroupModel_0, XYZ xyz_0, object object_1)
	{
		if (foundationGroupModel_0.ConstructionRebarList == null)
		{
			return;
		}
		FoundationRebarSetting foundationRebarSetting2 = foundationGroupModel_0.TopRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting foundationRebarSetting3 = foundationGroupModel_0.TopRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		FoundationRebarSetting foundationRebarSetting4 = foundationGroupModel_0.BottomRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting? obj = foundationGroupModel_0.BottomRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		double num = jq7ijPmCnsY(foundationRebarSetting2?.Diameter);
		double num2 = jq7ijPmCnsY(foundationRebarSetting3?.Diameter);
		double num3 = jq7ijPmCnsY(foundationRebarSetting4?.Diameter);
		double num4 = jq7ijPmCnsY(obj?.Diameter);
		bool isTopSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsTopSwap;
		double num5 = ((!isTopSwap) ? num : num2);
		double num6 = ((!isTopSwap) ? num2 : num);
		bool isBottomSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsBottomSwap;
		double num7 = ((!isBottomSwap) ? num3 : num4);
		double num8 = ((!isBottomSwap) ? num4 : num3);
		foreach (FoundationChairSetting item in foundationGroupModel_0.ConstructionRebarList.Where((FoundationChairSetting c) => c.IsEnabled))
		{
			double num9 = ((item.SpacingX <= 0.0) ? 1000.0 : item.SpacingX);
			double num10 = ((item.SpacingY <= 0.0) ? 1000.0 : item.SpacingY);
			double num11 = ((item.Width <= 0.0) ? 300.0 : item.Width);
			double num12 = ((item.BendLength <= 0.0) ? 150.0 : item.BendLength);
			double num13 = jq7ijPmCnsY(item.Diameter);
			List<(double, double)> boundaryVertices = efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices;
			if (boundaryVertices == null || boundaryVertices.Count < 3)
			{
				continue;
			}
			double num14 = boundaryVertices.Min(((double X, double Y) p) => p.X) + 150.0;
			double num15 = boundaryVertices.Max(((double X, double Y) p) => p.X) - 150.0;
			double num16 = boundaryVertices.Min(((double X, double Y) p) => p.Y) + 150.0;
			double num17 = boundaryVertices.Max(((double X, double Y) p) => p.Y) - 150.0;
			if (num15 <= num14 || !(num17 > num16))
			{
				continue;
			}
			int num18 = Math.Max(1, (int)Math.Floor((num15 - num14) / num9));
			int num19 = Math.Max(1, (int)Math.Floor((num17 - num16) / num10));
			double num20 = num14 + (num15 - num14 - (double)(num18 - 1) * num9) / 2.0;
			double num21 = num16 + (num17 - num16 - (double)(num19 - 1) * num10) / 2.0;
			for (int num22 = 0; num22 < num18; num22++)
			{
				double num23 = num20 + (double)num22 * num9;
				for (int num24 = 0; num24 < num19; num24++)
				{
					double num25 = num21 + (double)num24 * num10;
					if (!GkOijjyIRXu((num23, num25), boundaryVertices) || (efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices != null && GkOijjyIRXu((num23, num25), efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices) && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation == null))
					{
						continue;
					}
					double num26 = ((!(item.Shape == "U")) ? num23 : (num23 - num11 / 2.0));
					kIgijlgZ8K6(efj1Pjn2Mp6NNsuaeNp6_0, num26, num25, xyz_0, object_1, out var double_, out var double_2);
					double num27 = foundationSlabModel_0.CoverTop + num5 + num6 + num13 / 2.0;
					double num28 = foundationSlabModel_0.CoverBottom + num7 + num8 + num13 / 2.0;
					double num29 = double_ + num28;
					double num30 = double_2 - num27 - num29;
					if (!(num30 > 50.0))
					{
						continue;
					}
					double num31 = ((item.Height <= 0.0) ? num30 : Math.Min(item.Height, num30));
					double z = num29 + num31;
					FoundationPreviewBar foundationPreviewBar = new FoundationPreviewBar
					{
						Kind = FoundationPreviewBarKind.Construction,
						Diameter = item.Diameter,
						Color = "#FF7043",
						IsCoreBar = false,
						IsClosed = false
					};
					if (!(item.Shape == "Chair"))
					{
						double num32 = num12;
						kIgijlgZ8K6(efj1Pjn2Mp6NNsuaeNp6_0, num26 + num32, num25, xyz_0, object_1, out var double_3, out var _);
						if (double_3 > double_ + 5.0)
						{
							num32 = Math.Max(100.0, Math.Min(num12, 200.0));
						}
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = num26 + num32,
							Y = num25,
							Z = z
						});
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = num26,
							Y = num25,
							Z = z
						});
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = num26,
							Y = num25,
							Z = num29
						});
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = num26 + num32,
							Y = num25,
							Z = num29
						});
					}
					else
					{
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = num23 - num11 / 2.0 - num12,
							Y = num25,
							Z = num29
						});
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = num23 - num11 / 2.0,
							Y = num25,
							Z = num29
						});
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = num23 - num11 / 2.0,
							Y = num25,
							Z = z
						});
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = num23 + num11 / 2.0,
							Y = num25,
							Z = z
						});
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = num23 + num11 / 2.0,
							Y = num25,
							Z = num29
						});
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = num23 + num11 / 2.0 + num12,
							Y = num25,
							Z = num29
						});
					}
					foundationPreviewData_0.Bars.Add(foundationPreviewBar);
				}
			}
		}
	}

	private static List<(double, double)> rnjij9P01HF(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, double double_0, XYZ xyz_0, XYZ xyz_1)
	{
		List<(double, double)> list = CClij3Rt2xI(efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices, xyz_0, xyz_1);
		if (list == null || list.Count < 3)
		{
			return list;
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.HasSlopedChamferBottom)
		{
			double num = efj1Pjn2Mp6NNsuaeNp6_0.Thickness - efj1Pjn2Mp6NNsuaeNp6_0.WingThickness;
			if (num > 10.0)
			{
				double num2 = num + 80.0;
				if (double_0 < num2)
				{
					double num3 = Math.Max(0.0, Math.Min(1.0, (num2 - double_0) / num));
					double num4 = list.Min(((double U, double V) p) => p.U);
					double num5 = list.Max(((double U, double V) p) => p.U);
					double num6 = list.Min(((double U, double V) p) => p.V);
					double num7 = list.Max(((double U, double V) p) => p.V);
					double num8 = num4 + efj1Pjn2Mp6NNsuaeNp6_0.WingLeftLengthX + efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunLeftX * num3;
					double num9 = num5 - efj1Pjn2Mp6NNsuaeNp6_0.WingRightLengthX - efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunRightX * num3;
					double num10 = num6 + efj1Pjn2Mp6NNsuaeNp6_0.WingBottomLengthY + efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunBottomY * num3;
					double num11 = num7 - efj1Pjn2Mp6NNsuaeNp6_0.WingTopLengthY - efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunTopY * num3;
					if (!(num9 > num8) || !(num11 > num10))
					{
						return new List<(double, double)>();
					}
					return new List<(double, double)>
					{
						(num8, num10),
						(num9, num10),
						(num9, num11),
						(num8, num11)
					};
				}
				return list;
			}
			return list;
		}
		return list;
	}

	private static List<List<(double, double)>> QteijxXn5wR(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, double double_0, XYZ xyz_0, XYZ xyz_1)
	{
		List<List<(double, double)>> list = new List<List<(double, double)>>();
		if (efj1Pjn2Mp6NNsuaeNp6_0 != null)
		{
			if (efj1Pjn2Mp6NNsuaeNp6_0.BoundaryHoles != null && efj1Pjn2Mp6NNsuaeNp6_0.BoundaryHoles.Count > 0)
			{
				list.AddRange(efj1Pjn2Mp6NNsuaeNp6_0.BoundaryHoles.Select((List<(double X, double Y)> h) => CClij3Rt2xI(h, xyz_0, xyz_1)));
			}
			if (efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices != null && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices.Count >= 3)
			{
				double num = ((efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation == null) ? (efj1Pjn2Mp6NNsuaeNp6_0.Thickness - 1200.0) : (efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation.TopPoint.Z - efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Z).swCnd3aqcXu());
				bool flag = num > 900.0;
				if (!(double_0 <= num + 0.001) || !flag)
				{
					list.Add(CClij3Rt2xI(efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices, xyz_0, xyz_1));
				}
			}
			return list;
		}
		return list;
	}

	private static void PL4ijmjf7aa(FoundationPreviewData foundationPreviewData_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationSlabModel foundationSlabModel_0, FoundationGroupModel foundationGroupModel_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (foundationGroupModel_0.OtherConstructionRebarList == null)
		{
			return;
		}
		FoundationRebarSetting foundationRebarSetting2 = foundationGroupModel_0.TopRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting foundationRebarSetting3 = foundationGroupModel_0.TopRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		FoundationRebarSetting foundationRebarSetting4 = foundationGroupModel_0.BottomRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting? obj = foundationGroupModel_0.BottomRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		double num = jq7ijPmCnsY(foundationRebarSetting2?.Diameter);
		double num2 = jq7ijPmCnsY(foundationRebarSetting3?.Diameter);
		double num3 = jq7ijPmCnsY(foundationRebarSetting4?.Diameter);
		double num4 = jq7ijPmCnsY(obj?.Diameter);
		bool isTopSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsTopSwap;
		double num5 = ((!isTopSwap) ? num : num2);
		double num6 = ((!isTopSwap) ? num2 : num);
		double num7 = efj1Pjn2Mp6NNsuaeNp6_0.Thickness - foundationSlabModel_0.CoverTop - num5 - num6 / 2.0;
		bool isBottomSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsBottomSwap;
		double num8 = ((!isBottomSwap) ? num3 : num4);
		double num9 = (isBottomSwap ? num3 : num4);
		double num10 = foundationSlabModel_0.CoverBottom + num8 + num9 / 2.0;
		double num11 = num7 - num10;
		if (!(num11 > 50.0))
		{
			return;
		}
		foreach (FoundationMeshLayerSetting item in foundationGroupModel_0.OtherConstructionRebarList.Where((FoundationMeshLayerSetting o) => o.IsEnabled))
		{
			double num12 = Math.Max(50.0, item.Spacing);
			double num13 = jq7ijPmCnsY(item.DiameterX);
			double num14 = jq7ijPmCnsY(item.DiameterY);
			List<double> list = new List<double>();
			if (string.IsNullOrWhiteSpace(item.SpacingZ))
			{
				int wingLayerQuantity = item.WingLayerQuantity;
				int deepLayerQuantity = item.DeepLayerQuantity;
				double num15 = ((efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation != null) ? (efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation.TopPoint.Z - efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Z).swCnd3aqcXu() : (efj1Pjn2Mp6NNsuaeNp6_0.Thickness - 1200.0));
				double num16 = num7 - num15;
				if (wingLayerQuantity > 0 && num16 > 10.0)
				{
					double num17 = num16 / (double)(wingLayerQuantity + 1);
					for (int num18 = 1; num18 <= wingLayerQuantity; num18++)
					{
						list.Add(num7 - (double)num18 * num17);
					}
				}
				double num19 = num15 - num10;
				if (deepLayerQuantity > 0 && num19 > 10.0)
				{
					double num20 = num19 / (double)(deepLayerQuantity + 1);
					for (int num21 = 1; num21 <= deepLayerQuantity; num21++)
					{
						list.Add(num15 - (double)num21 * num20);
					}
				}
			}
			else
			{
				foreach (double item2 in item.Gs8nyZy5NwE(num11))
				{
					list.Add(num7 - item2);
				}
			}
			if (list.Count == 0)
			{
				int num22;
				if (item.LayerQuantity <= 0)
				{
					num22 = ((num12 > 0.0) ? ((int)(num11 / num12)) : 2);
				}
				else
				{
					num22 = item.LayerQuantity;
				}
				if (num22 > 0)
				{
					double num23 = num11 / (double)(num22 + 1);
					for (int num24 = 1; num24 <= num22; num24++)
					{
						list.Add(num7 - (double)num24 * num23);
					}
				}
			}
			foreach (double item3 in list)
			{
				double double_ = item3 - num14 / 2.0;
				double double_2 = item3 + num13 / 2.0;
				List<(double, double)> list2 = rnjij9P01HF(efj1Pjn2Mp6NNsuaeNp6_0, item3, xyz_0, xyz_1);
				if (list2 != null && list2.Count >= 3)
				{
					List<List<(double, double)>> list_ = QteijxXn5wR(efj1Pjn2Mp6NNsuaeNp6_0, item3, xyz_0, xyz_1);
					R0AijNVIcGD(foundationPreviewData_0, list2, list_, FoundationPreviewBarKind.OtherX, item.DiameterX, "#7E57C2", num12, bool_0: true, double_, foundationSlabModel_0.CoverSide, (!item.BendEnabled) ? 0.0 : item.BendLength, bool_1: true, 0.0, xyz_0, xyz_1);
					R0AijNVIcGD(foundationPreviewData_0, list2, list_, FoundationPreviewBarKind.OtherY, item.DiameterY, "#AB47BC", num12, bool_0: false, double_2, foundationSlabModel_0.CoverSide, (!item.BendEnabled) ? 0.0 : item.BendLength, bool_1: true, 0.0, xyz_0, xyz_1);
				}
			}
		}
	}

	private static bool GkOijjyIRXu((double, double) valueTuple_0, IList<(double, double)> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return false;
		}
		bool flag = false;
		int count = ilist_0.Count;
		int num = 0;
		int index = count - 1;
		while (num < count)
		{
			if (ilist_0[num].Item2 > valueTuple_0.Item2 != ilist_0[index].Item2 > valueTuple_0.Item2 && valueTuple_0.Item1 < (ilist_0[index].Item1 - ilist_0[num].Item1) * (valueTuple_0.Item2 - ilist_0[num].Item2) / (ilist_0[index].Item2 - ilist_0[num].Item2) + ilist_0[num].Item1)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	private static void R0AijNVIcGD(FoundationPreviewData foundationPreviewData_0, List<(double, double)> list_0, List<List<(double, double)>> list_1, FoundationPreviewBarKind foundationPreviewBarKind_0, string string_0, string string_1, double double_0, bool bool_0, double double_1, double double_2, double double_3, bool bool_1, double double_4, XYZ xyz_0, XYZ xyz_1)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return;
		}
		double_0 = Math.Max(50.0, double_0);
		double num = ((!bool_0) ? list_0.Min(((double U, double V) p) => p.U) : list_0.Min(((double U, double V) p) => p.V));
		double num2 = ((!bool_0) ? list_0.Max(((double U, double V) p) => p.U) : list_0.Max(((double U, double V) p) => p.V));
		num += double_2;
		num2 -= double_2;
		if (!(num < num2))
		{
			return;
		}
		for (double num3 = num; num3 <= num2; num3 += double_0)
		{
			List<double> list = GlCijceMyAa(list_0, num3, bool_0);
			if (list.Count < 2)
			{
				continue;
			}
			if (list_1 != null && list_1.Count > 0)
			{
				List<double> list2 = new List<double>();
				foreach (List<(double, double)> item in list_1)
				{
					List<double> collection = GlCijceMyAa(item, num3, bool_0);
					list2.AddRange(collection);
				}
				list = x7OijTowT1g(list, list2);
			}
			if (!(double_4 <= 0.0))
			{
				for (int num4 = 0; num4 + 1 < list.Count; num4 += 2)
				{
					list[num4] -= double_4;
					list[num4 + 1] += double_4;
				}
			}
			for (int num5 = 0; num5 + 1 < list.Count; num5 += 2)
			{
				double num6 = list[num5] + ((double_4 > 0.0) ? 0.0 : double_2);
				double num7 = list[num5 + 1] - ((double_4 > 0.0) ? 0.0 : double_2);
				if (num7 > num6)
				{
					(double, double) tuple = ((!bool_0) ? fOTijZOl8C1(num3, num6, xyz_0, xyz_1) : fOTijZOl8C1(num6, num3, xyz_0, xyz_1));
					(double, double) tuple2 = ((!bool_0) ? fOTijZOl8C1(num3, num7, xyz_0, xyz_1) : fOTijZOl8C1(num7, num3, xyz_0, xyz_1));
					FoundationPreviewBar foundationPreviewBar = new FoundationPreviewBar
					{
						Kind = foundationPreviewBarKind_0,
						Diameter = string_0,
						Color = string_1,
						IsCoreBar = false,
						IsClosed = false
					};
					double z = ((!bool_1) ? (double_1 - double_3) : (double_1 + double_3));
					if (!(double_3 <= 0.0))
					{
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = tuple.Item1,
							Y = tuple.Item2,
							Z = z
						});
					}
					foundationPreviewBar.Points.Add(new FoundationPoint3
					{
						X = tuple.Item1,
						Y = tuple.Item2,
						Z = double_1
					});
					foundationPreviewBar.Points.Add(new FoundationPoint3
					{
						X = tuple2.Item1,
						Y = tuple2.Item2,
						Z = double_1
					});
					if (!(double_3 <= 0.0))
					{
						foundationPreviewBar.Points.Add(new FoundationPoint3
						{
							X = tuple2.Item1,
							Y = tuple2.Item2,
							Z = z
						});
					}
					foundationPreviewData_0.Bars.Add(foundationPreviewBar);
				}
			}
		}
	}

	private static List<double> GlCijceMyAa(List<(double, double)> list_0, double double_0, bool bool_0)
	{
		List<double> list = new List<double>();
		if (list_0 == null || list_0.Count < 3)
		{
			return list;
		}
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			(double, double) tuple = list_0[i];
			(double, double) tuple2 = list_0[(i + 1) % count];
			double num;
			if (!bool_0)
			{
				(num, _) = tuple;
			}
			else
			{
				num = tuple.Item2;
			}
			double num2 = num;
			double num3;
			if (!bool_0)
			{
				(num3, _) = tuple2;
			}
			else
			{
				num3 = tuple2.Item2;
			}
			double num4 = num3;
			double num5;
			if (bool_0)
			{
				(num5, _) = tuple;
			}
			else
			{
				num5 = tuple.Item2;
			}
			double num6 = num5;
			double num7;
			if (bool_0)
			{
				(num7, _) = tuple2;
			}
			else
			{
				num7 = tuple2.Item2;
			}
			double num8 = num7;
			if (Math.Abs(num2 - num4) >= 1E-06 && double_0 >= Math.Min(num2, num4) && double_0 <= Math.Max(num2, num4))
			{
				double num9 = (double_0 - num2) / (num4 - num2);
				double item = num6 + num9 * (num8 - num6);
				list.Add(item);
			}
		}
		list.Sort();
		return list;
	}

	private static List<double> x7OijTowT1g(List<double> list_0, List<double> list_1)
	{
		List<(double, double)> list = new List<(double, double)>();
		for (int i = 0; i + 1 < list_0.Count; i += 2)
		{
			list.Add((list_0[i], list_0[i + 1]));
		}
		for (int j = 0; j + 1 < list_1.Count; j += 2)
		{
			double num = list_1[j];
			double num2 = list_1[j + 1];
			List<(double, double)> list2 = new List<(double, double)>();
			foreach (var item in list)
			{
				if (!(num2 > item.Item1) || !(num < item.Item2))
				{
					list2.Add(item);
					continue;
				}
				if (!(num <= item.Item1))
				{
					list2.Add((item.Item1, Math.Min(num, item.Item2)));
				}
				if (num2 < item.Item2)
				{
					list2.Add((Math.Max(num2, item.Item1), item.Item2));
				}
			}
			list = list2;
		}
		List<double> list3 = new List<double>();
		foreach (var item2 in list.Where(((double Start, double End) x) => x.End > x.Start))
		{
			list3.Add(item2.Item1);
			list3.Add(item2.Item2);
		}
		return list3;
	}

	public static List<(double, double)> CClij3Rt2xI(IEnumerable<(double, double)> ienumerable_0, XYZ xyz_0, XYZ xyz_1)
	{
		return ienumerable_0.Select(((double X, double Y) p) => (p.X * xyz_0.X + p.Y * xyz_0.Y, p.X * xyz_1.X + p.Y * xyz_1.Y)).ToList();
	}

	public static (double, double) fOTijZOl8C1(double double_0, double double_1, XYZ xyz_0, XYZ xyz_1)
	{
		return (double_0 * xyz_0.X + double_1 * xyz_1.X, double_0 * xyz_0.Y + double_1 * xyz_1.Y);
	}

	public static double jq7ijPmCnsY(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return 16.0;
		}
		if (!double.TryParse(new string(string_0.Where(char.IsDigit).ToArray()), out var result) || !(result > 0.0))
		{
			return 16.0;
		}
		return result;
	}

	public static List<(double, double)> N5QijRT3XRM(IList<(double, double)> ilist_0, double double_0)
	{
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return new List<(double, double)>();
		}
		if (Math.Abs(double_0) >= 0.0001)
		{
			List<(double, double)> list = new List<(double, double)>();
			for (int i = 0; i < ilist_0.Count; i++)
			{
				(double, double) item = ilist_0[i];
				if (list.Count != 0)
				{
					(double, double) tuple = list[list.Count - 1];
					if (!(Math.Sqrt((item.Item1 - tuple.Item1) * (item.Item1 - tuple.Item1) + (item.Item2 - tuple.Item2) * (item.Item2 - tuple.Item2)) <= 1.0))
					{
						list.Add(item);
					}
				}
				else
				{
					list.Add(item);
				}
			}
			if (list.Count > 2)
			{
				(double, double) tuple2 = list[0];
				(double, double) tuple3 = list[list.Count - 1];
				if (Math.Sqrt((tuple2.Item1 - tuple3.Item1) * (tuple2.Item1 - tuple3.Item1) + (tuple2.Item2 - tuple3.Item2) * (tuple2.Item2 - tuple3.Item2)) <= 1.0)
				{
					list.RemoveAt(list.Count - 1);
				}
			}
			if (list.Count >= 3)
			{
				double num = 0.0;
				int count = list.Count;
				for (int j = 0; j < count; j++)
				{
					(double, double) tuple4 = list[j];
					(double, double) tuple5 = list[(j + 1) % count];
					num += tuple4.Item1 * tuple5.Item2 - tuple5.Item1 * tuple4.Item2;
				}
				num *= 0.5;
				List<(double, double)> list2 = new List<(double, double)>(list);
				if (!(num >= 0.0))
				{
					list2.Reverse();
				}
				List<(double, double)> list3 = new List<(double, double)>();
				for (int k = 0; k < count; k++)
				{
					(double, double) tuple6 = list2[k];
					(double, double) tuple7 = list2[(k + 1) % count];
					double num2 = tuple7.Item1 - tuple6.Item1;
					double num3 = tuple7.Item2 - tuple6.Item2;
					double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
					if (num4 >= 1E-06)
					{
						list3.Add(((0.0 - num3) / num4, num2 / num4));
					}
					else
					{
						list3.Add((0.0, 0.0));
					}
				}
				List<(double, double)> list4 = new List<(double, double)>();
				for (int l = 0; l < count; l++)
				{
					int index = (l + count - 1) % count;
					(double, double) tuple8 = list2[l];
					double num5 = list3[index].Item1 * list3[l].Item2 - list3[index].Item2 * list3[l].Item1;
					double num6 = double_0 * list3[l].Item2 - double_0 * list3[index].Item2;
					double num7 = list3[index].Item1 * double_0 - list3[l].Item1 * double_0;
					if (Math.Abs(num5) >= 1E-06)
					{
						list4.Add((tuple8.Item1 + num6 / num5, tuple8.Item2 + num7 / num5));
					}
					else
					{
						list4.Add((tuple8.Item1 + list3[l].Item1 * double_0, tuple8.Item2 + list3[l].Item2 * double_0));
					}
				}
				return list4;
			}
			return new List<(double, double)>(ilist_0);
		}
		return new List<(double, double)>(ilist_0);
	}

	public static List<(double, double)> YCyijJYEAvv(IList<(double, double)> ilist_0, double double_0)
	{
		return N5QijRT3XRM(ilist_0, double_0);
	}

	private static void NWPijDQWk1x(FoundationPreviewData foundationPreviewData_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationSlabModel foundationSlabModel_0, FoundationGroupModel foundationGroupModel_0, FoundationRebarSetting foundationRebarSetting_0, bool bool_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices == null || efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices.Count < 3)
		{
			return;
		}
		List<(double, double)> source = CClij3Rt2xI(efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices, xyz_0, xyz_1);
		double num = source.Min(((double U, double V) p) => p.U);
		double num2 = source.Max(((double U, double V) p) => p.U);
		double num3 = source.Min(((double U, double V) p) => p.V);
		double num4 = source.Max(((double U, double V) p) => p.V);
		double num5 = ((!bool_0) ? num3 : num);
		double num6 = ((!bool_0) ? num4 : num2);
		double num7 = (bool_0 ? num3 : num);
		double num8 = (bool_0 ? num4 : num2);
		double num9 = num6 - num5;
		double num10 = num8 - num7;
		double thickness = efj1Pjn2Mp6NNsuaeNp6_0.Thickness;
		double wingThickness = efj1Pjn2Mp6NNsuaeNp6_0.WingThickness;
		double num11 = (bool_0 ? efj1Pjn2Mp6NNsuaeNp6_0.WingLeftLengthX : efj1Pjn2Mp6NNsuaeNp6_0.WingBottomLengthY);
		double num12 = ((!bool_0) ? efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunBottomY : efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunLeftX);
		double num13 = (bool_0 ? efj1Pjn2Mp6NNsuaeNp6_0.WingRightLengthX : efj1Pjn2Mp6NNsuaeNp6_0.WingTopLengthY);
		double num14 = (bool_0 ? efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunRightX : efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunTopY);
		double num15 = (bool_0 ? efj1Pjn2Mp6NNsuaeNp6_0.WingBottomLengthY : efj1Pjn2Mp6NNsuaeNp6_0.WingLeftLengthX);
		double num16 = ((!bool_0) ? efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunLeftX : efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunBottomY);
		double num17 = ((!bool_0) ? efj1Pjn2Mp6NNsuaeNp6_0.WingRightLengthX : efj1Pjn2Mp6NNsuaeNp6_0.WingTopLengthY);
		double num18 = ((!bool_0) ? efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunRightX : efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunTopY);
		double num19 = num7 + num15;
		double num20 = num7 + num15 + num16;
		double num21 = num8 - num17 - num18;
		double num22 = num8 - num17;
		double num23 = jq7ijPmCnsY(foundationRebarSetting_0.Diameter);
		double num24 = thickness - wingThickness + foundationSlabModel_0.CoverBottom + num23 / 2.0 + (bool_0 ? 0.0 : num23);
		double num25 = foundationSlabModel_0.CoverBottom + num23 / 2.0 + (bool_0 ? 0.0 : num23);
		double num26 = Math.Max(50.0, foundationRebarSetting_0.Spacing);
		int num27 = Math.Max(2, (int)Math.Floor((num10 - 2.0 * foundationSlabModel_0.CoverSide) / num26) + 1);
		double num28 = (num10 - 2.0 * foundationSlabModel_0.CoverSide) / (double)Math.Max(1, num27 - 1);
		double num29 = (foundationGroupModel_0.CoreRebarSettings?.StepTopDevelopmentMultiplier ?? 40.0) * num23;
		if (!(num29 >= 300.0))
		{
			num29 = 1500.0;
		}
		double num30 = ((!foundationRebarSetting_0.BendEnabled || foundationRebarSetting_0.BendLength <= 0.0) ? Math.Max(120.0, Math.Min(350.0, wingThickness - foundationSlabModel_0.CoverTop - foundationSlabModel_0.CoverBottom)) : foundationRebarSetting_0.BendLength);
		for (int num31 = 0; num31 < num27; num31++)
		{
			double num32 = num7 + foundationSlabModel_0.CoverSide + (double)num31 * num28;
			if ((num32 < num19 - 0.0001) | (num32 > num22 + 0.0001))
			{
				FoundationPreviewBar foundationPreviewBar = new FoundationPreviewBar
				{
					Kind = ((!bool_0) ? FoundationPreviewBarKind.BottomY : FoundationPreviewBarKind.BottomX),
					Diameter = foundationRebarSetting_0.Diameter,
					Color = "#42A5F5",
					IsCoreBar = false,
					IsClosed = false
				};
				if (foundationRebarSetting_0.BendEnabled && !(num30 <= 0.0))
				{
					foundationPreviewBar.Points.Add(aoTijbLxXtD(bool_0, num5 + foundationSlabModel_0.CoverSide, num32, num24 + num30, xyz_0, xyz_1));
				}
				foundationPreviewBar.Points.Add(aoTijbLxXtD(bool_0, num5 + foundationSlabModel_0.CoverSide, num32, num24, xyz_0, xyz_1));
				foundationPreviewBar.Points.Add(aoTijbLxXtD(bool_0, num5 + num9 - foundationSlabModel_0.CoverSide, num32, num24, xyz_0, xyz_1));
				if (foundationRebarSetting_0.BendEnabled && num30 > 0.0)
				{
					foundationPreviewBar.Points.Add(aoTijbLxXtD(bool_0, num5 + num9 - foundationSlabModel_0.CoverSide, num32, num24 + num30, xyz_0, xyz_1));
				}
				foundationPreviewData_0.Bars.Add(foundationPreviewBar);
				continue;
			}
			double double_ = num25;
			if (num32 <= num20)
			{
				double val = ((num16 <= 0.0001) ? 0.5 : ((num32 - num19) / num16));
				val = Math.Max(0.0, Math.Min(1.0, val));
				double_ = num24 - val * (num24 - num25);
			}
			else if (num32 >= num21)
			{
				double val2 = ((num18 <= 0.0001) ? 0.5 : ((num32 - num21) / num18));
				val2 = Math.Max(0.0, Math.Min(1.0, val2));
				double_ = num25 + val2 * (num24 - num25);
			}
			FoundationPreviewBar foundationPreviewBar2 = new FoundationPreviewBar
			{
				Kind = ((!bool_0) ? FoundationPreviewBarKind.BottomY : FoundationPreviewBarKind.BottomX),
				Diameter = foundationRebarSetting_0.Diameter,
				Color = "#42A5F5",
				IsCoreBar = false,
				IsClosed = false
			};
			if (foundationRebarSetting_0.BendEnabled && num30 > 0.0)
			{
				foundationPreviewBar2.Points.Add(aoTijbLxXtD(bool_0, num5 + foundationSlabModel_0.CoverSide, num32, num24 + num30, xyz_0, xyz_1));
			}
			foundationPreviewBar2.Points.Add(aoTijbLxXtD(bool_0, num5 + foundationSlabModel_0.CoverSide, num32, num24, xyz_0, xyz_1));
			foundationPreviewBar2.Points.Add(aoTijbLxXtD(bool_0, num5 + Math.Min(num9 - foundationSlabModel_0.CoverSide, num11 + num29), num32, num24, xyz_0, xyz_1));
			foundationPreviewData_0.Bars.Add(foundationPreviewBar2);
			FoundationPreviewBar foundationPreviewBar3 = new FoundationPreviewBar
			{
				Kind = ((!bool_0) ? FoundationPreviewBarKind.BottomY : FoundationPreviewBarKind.BottomX),
				Diameter = foundationRebarSetting_0.Diameter,
				Color = "#42A5F5",
				IsCoreBar = false,
				IsClosed = false
			};
			foundationPreviewBar3.Points.Add(aoTijbLxXtD(bool_0, num5 + num9 - foundationSlabModel_0.CoverSide, num32, num24, xyz_0, xyz_1));
			foundationPreviewBar3.Points.Add(aoTijbLxXtD(bool_0, num5 + Math.Max(foundationSlabModel_0.CoverSide, num9 - num13 - num29), num32, num24, xyz_0, xyz_1));
			if (foundationRebarSetting_0.BendEnabled && num30 > 0.0)
			{
				foundationPreviewBar3.Points.Add(aoTijbLxXtD(bool_0, num5 + num9 - foundationSlabModel_0.CoverSide, num32, num24 + num30, xyz_0, xyz_1));
			}
			foundationPreviewData_0.Bars.Add(foundationPreviewBar3);
			FoundationPreviewBar foundationPreviewBar4 = new FoundationPreviewBar
			{
				Kind = ((!bool_0) ? FoundationPreviewBarKind.BottomY : FoundationPreviewBarKind.BottomX),
				Diameter = foundationRebarSetting_0.Diameter,
				Color = "#00E676",
				IsCoreBar = false,
				IsClosed = false
			};
			double num33 = num29 / 1.4142;
			double double_2 = num5 + num11 - num33;
			double double_3 = num24 + num33;
			double double_4 = num5 + num11 + num12;
			double double_5 = num5 + num9 - num13 - num14;
			double double_6 = num5 + num9 - num13 + num33;
			double double_7 = num24 + num33;
			foundationPreviewBar4.Points.Add(aoTijbLxXtD(bool_0, double_2, num32, double_3, xyz_0, xyz_1));
			foundationPreviewBar4.Points.Add(aoTijbLxXtD(bool_0, double_4, num32, double_, xyz_0, xyz_1));
			foundationPreviewBar4.Points.Add(aoTijbLxXtD(bool_0, double_5, num32, double_, xyz_0, xyz_1));
			foundationPreviewBar4.Points.Add(aoTijbLxXtD(bool_0, double_6, num32, double_7, xyz_0, xyz_1));
			foundationPreviewData_0.Bars.Add(foundationPreviewBar4);
		}
	}

	private static FoundationPoint3 aoTijbLxXtD(bool bool_0, double double_0, double double_1, double double_2, XYZ xyz_0, XYZ xyz_1)
	{
		double double_3 = ((!bool_0) ? double_1 : double_0);
		double double_4 = (bool_0 ? double_1 : double_0);
		(double, double) tuple = fOTijZOl8C1(double_3, double_4, xyz_0, xyz_1);
		return new FoundationPoint3
		{
			X = tuple.Item1,
			Y = tuple.Item2,
			Z = double_2
		};
	}

	internal static bool OF8xKDwz2Ty7GNF3gscY()
	{
		return rytrbawz0UYsOREb26uL == null;
	}
}

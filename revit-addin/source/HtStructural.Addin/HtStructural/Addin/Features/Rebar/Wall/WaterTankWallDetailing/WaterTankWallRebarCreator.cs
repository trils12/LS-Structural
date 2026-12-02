using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using Wall = Autodesk.Revit.DB.Wall;

public static class WaterTankWallRebarCreator
{
	internal static object V8N0C2wYQGcJ7oB6epaD;

	public static int dwrCutqIJiP(Document document_0, WaterTankWallDetailModel waterTankWallDetailModel_0, List<WaterTankWallItem> list_0)
	{
		if (document_0 == null || waterTankWallDetailModel_0 == null || list_0 == null || !list_0.Any())
		{
			return 0;
		}
		int num = 0;
		using TransactionGroup transactionGroup = new TransactionGroup(document_0, "Bố Trí Thép Vách Bể Nước");
		transactionGroup.Start();
		using (Transaction transaction = new Transaction(document_0, "Tạo Cốt Thép Vách Bể Nước"))
		{
			transaction.Start();
			double num2 = ((waterTankWallDetailModel_0.CoverLeftRight <= 0.0) ? 25.0 : waterTankWallDetailModel_0.CoverLeftRight).UkxndTOb2wG();
			double num3 = ((waterTankWallDetailModel_0.CoverTopBottom <= 0.0) ? 25.0 : waterTankWallDetailModel_0.CoverTopBottom).UkxndTOb2wG();
			double num4 = ((waterTankWallDetailModel_0.CoverStartEnd <= 0.0) ? 25.0 : waterTankWallDetailModel_0.CoverStartEnd).UkxndTOb2wG();
			double num5 = list_0.Min((WaterTankWallItem waterTankWallItem2) => Math.Min(waterTankWallItem2.StartPoint.X, waterTankWallItem2.EndPoint.X));
			double num6 = list_0.Max((WaterTankWallItem waterTankWallItem2) => Math.Max(waterTankWallItem2.StartPoint.X, waterTankWallItem2.EndPoint.X));
			double num7 = list_0.Min((WaterTankWallItem waterTankWallItem2) => Math.Min(waterTankWallItem2.StartPoint.Y, waterTankWallItem2.EndPoint.Y));
			double num8 = list_0.Max((WaterTankWallItem waterTankWallItem2) => Math.Max(waterTankWallItem2.StartPoint.Y, waterTankWallItem2.EndPoint.Y));
			XYZ xYZ = new XYZ((num5 + num6) * 0.5, (num7 + num8) * 0.5, 0.0);
			IList<Element> list = new FilteredElementCollector(document_0).OfClass(typeof(Floor)).WhereElementIsNotElementType().ToElements();
			foreach (WaterTankWallItem item in list_0)
			{
				if (!(item.WallElement is Wall host) || item.StartPoint == null || item.EndPoint == null)
				{
					continue;
				}
				XYZ startPoint = item.StartPoint;
				XYZ endPoint = item.EndPoint;
				XYZ xYZ2 = (endPoint - startPoint).Normalize();
				XYZ xYZ3 = ((item.Normal == null) ? XYZ.BasisZ.CrossProduct(xYZ2).Normalize() : item.Normal);
				XYZ xYZ4 = (startPoint + endPoint) * 0.5;
				XYZ source = new XYZ(xYZ.X - xYZ4.X, xYZ.Y - xYZ4.Y, 0.0);
				XYZ xYZ5 = ((xYZ3.DotProduct(source) < 0.0) ? (-xYZ3) : xYZ3);
				XYZ xYZ6 = -xYZ5;
				double num9 = startPoint.DistanceTo(endPoint);
				double num10 = ((item.Thickness <= 0.0) ? 300.0 : item.Thickness).UkxndTOb2wG();
				double baseZ = item.BaseZ;
				double topZ = item.TopZ;
				Math.Abs(topZ - baseZ);
				RebarBarType rebarBarType = L1eC1VZx5L8(document_0, item.VerticalDiameter);
				RebarBarType rebarBarType2 = L1eC1VZx5L8(document_0, item.HorizontalDiameter);
				RebarBarType rebarBarType3 = L1eC1VZx5L8(document_0, item.CLinkDiameter);
				RebarBarType rebarBarType4 = L1eC1VZx5L8(document_0, waterTankWallDetailModel_0.BottomHaunchDiameter);
				double num11 = ((rebarBarType == null) ? 0.02 : (rebarBarType.BarNominalDiameter * 0.5));
				double num12 = ((rebarBarType2 == null) ? 0.016 : (rebarBarType2.BarNominalDiameter * 0.5));
				if (rebarBarType != null)
				{
					double num13 = ((item.VerticalSpacing <= 0.0) ? 200.0 : item.VerticalSpacing).UkxndTOb2wG();
					double num14 = num9 - 2.0 * num4;
					if (num14 > 0.5)
					{
						double num15 = item.TopOffset.UkxndTOb2wG();
						double num16 = item.BottomOffset.UkxndTOb2wG();
						for (int num17 = 0; num17 < 2; num17++)
						{
							double num18 = ((!item.FlipHorizontalLayer) ? (num2 + num11) : (num2 + num12 * 2.0 + num11));
							double num19 = num10 / 2.0 - num18;
							XYZ xYZ7 = ((num17 != 0) ? xYZ6 : xYZ5);
							XYZ xYZ8 = xYZ7 * num19;
							bool flag = ((num17 != 0) ? item.HasTopHookOuter : item.HasTopHookInner);
							double num20 = ((num17 != 0) ? item.TopHookLengthOuter : item.TopHookLengthInner).UkxndTOb2wG();
							bool flag2 = ((num17 != 0) ? item.FlipTopHookOuter : item.FlipTopHookInner);
							bool flag3 = ((num17 != 0) ? item.HasBottomHookOuter : item.HasBottomHookInner);
							double num21 = ((num17 != 0) ? item.BottomHookLengthOuter : item.BottomHookLengthInner).UkxndTOb2wG();
							bool flag4 = ((num17 != 0) ? item.FlipBottomHookOuter : item.FlipBottomHookInner);
							XYZ xYZ9 = ((!flag2) ? (-xYZ7) : xYZ7);
							XYZ xYZ10 = ((!flag4) ? (-xYZ7) : xYZ7);
							XYZ xYZ11 = startPoint + xYZ2 * num4 + xYZ8 + new XYZ(0.0, 0.0, baseZ - num16);
							XYZ xYZ12 = startPoint + xYZ2 * num4 + xYZ8 + new XYZ(0.0, 0.0, topZ + num15);
							List<XYZ> list2 = new List<XYZ>();
							if (flag3 && num21 > 0.01)
							{
								list2.Add(xYZ11 + xYZ10 * num21);
							}
							list2.Add(xYZ11);
							list2.Add(xYZ12);
							if (flag && num20 > 0.01)
							{
								list2.Add(xYZ12 + xYZ9 * num20);
							}
							if (list2.Count > 2)
							{
								XYZ xYZ13 = list2[1] - list2[0];
								XYZ source2 = list2[2] - list2[1];
								if (xYZ13.CrossProduct(source2).DotProduct(xYZ2) < 0.0)
								{
									list2.Reverse();
								}
							}
							List<Curve> list3 = new List<Curve>();
							for (int num22 = 0; num22 < list2.Count - 1; num22++)
							{
								if (!(list2[num22].DistanceTo(list2[num22 + 1]) <= 0.01))
								{
									list3.Add(Line.CreateBound(list2[num22], list2[num22 + 1]));
								}
							}
							if (list3.Count <= 0)
							{
								continue;
							}
							try
							{
								Rebar rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType, null, null, host, xYZ2, list3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar != null)
								{
									RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
									if (!item.UseNumberWithSpacing)
									{
										shapeDrivenAccessor.SetLayoutAsMaximumSpacing(num13, num14, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									}
									else
									{
										int numberOfBarPositions = Math.Max(2, (int)Math.Floor(num14 / num13) + 1);
										shapeDrivenAccessor.SetLayoutAsNumberWithSpacing(numberOfBarPositions, num13, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									}
									num++;
								}
							}
							catch
							{
							}
						}
					}
				}
				double num23 = ((item.HorizontalSpacing <= 0.0) ? 200.0 : item.HorizontalSpacing).UkxndTOb2wG();
				double num24 = 50.0.UkxndTOb2wG();
				double num25 = baseZ + num24;
				double num26 = topZ - num3 - num25;
				int num28;
				double num29;
				if (!item.UseNumberWithSpacing)
				{
					int num27 = Math.Max(1, (int)Math.Ceiling(num26 / num23));
					num28 = num27 + 1;
					num29 = num26 / (double)num27;
				}
				else
				{
					int num27 = Math.Max(1, (int)Math.Floor(num26 / num23));
					num28 = num27 + 1;
					num29 = num23;
				}
				if (rebarBarType2 != null)
				{
					double num30 = 0.0;
					double num31 = 0.0;
					foreach (WaterTankWallItem item2 in list_0)
					{
						if (item2 == item || item2.StartPoint == null || item2.EndPoint == null)
						{
							continue;
						}
						if (aAWCuzoPm9f(startPoint, item2.StartPoint, item2.EndPoint) < 1.0)
						{
							double num32 = item2.Thickness.UkxndTOb2wG() * 0.5 - num4;
							if (num32 > num30)
							{
								num30 = num32;
							}
						}
						if (aAWCuzoPm9f(endPoint, item2.StartPoint, item2.EndPoint) < 1.0)
						{
							double num33 = item2.Thickness.UkxndTOb2wG() * 0.5 - num4;
							if (num33 > num31)
							{
								num31 = num33;
							}
						}
					}
					if (num26 > 0.5)
					{
						for (int num34 = 0; num34 < 2; num34++)
						{
							double num35 = ((!item.FlipHorizontalLayer) ? (num2 + num11 * 2.0 + num12) : (num2 + num12));
							double num36 = num10 / 2.0 - num35;
							XYZ xYZ14 = ((num34 != 0) ? xYZ6 : xYZ5);
							XYZ xYZ15 = xYZ14 * num36;
							XYZ xYZ16 = ((num30 <= 0.0) ? (startPoint + xYZ2 * num4 + xYZ15 + new XYZ(0.0, 0.0, num25)) : (startPoint - xYZ2 * num30 + xYZ15 + new XYZ(0.0, 0.0, num25)));
							XYZ xYZ17 = ((num31 <= 0.0) ? (endPoint - xYZ2 * num4 + xYZ15 + new XYZ(0.0, 0.0, num25)) : (endPoint + xYZ2 * num31 + xYZ15 + new XYZ(0.0, 0.0, num25)));
							List<XYZ> list4 = new List<XYZ>();
							bool flag5 = ((num34 != 0) ? item.HasHorizontalHookOuter : item.HasHorizontalHookInner);
							bool flag6 = ((num34 != 0) ? item.FlipHorizontalHookOuter : item.FlipHorizontalHookInner);
							if (!flag5)
							{
								list4.Add(xYZ16);
								list4.Add(xYZ17);
							}
							else
							{
								double num37 = ((item.HorizontalHookLength <= 0.0) ? 250.0 : item.HorizontalHookLength).UkxndTOb2wG();
								XYZ xYZ18 = -xYZ14;
								XYZ xYZ19 = ((!flag6) ? xYZ18 : (-xYZ18));
								list4.Add(xYZ16 + xYZ19 * num37);
								list4.Add(xYZ16);
								list4.Add(xYZ17);
								list4.Add(xYZ17 + xYZ19 * num37);
							}
							List<Curve> list5 = new List<Curve>();
							for (int num38 = 0; num38 < list4.Count - 1; num38++)
							{
								if (!(list4[num38].DistanceTo(list4[num38 + 1]) <= 0.01))
								{
									list5.Add(Line.CreateBound(list4[num38], list4[num38 + 1]));
								}
							}
							if (list5.Count <= 0)
							{
								continue;
							}
							try
							{
								Rebar rebar2 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType2, null, null, host, XYZ.BasisZ, list5, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar2 != null)
								{
									rebar2.GetShapeDrivenAccessor().SetLayoutAsNumberWithSpacing(num28, num29, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									num++;
								}
							}
							catch
							{
							}
						}
					}
				}
				if (item.HasCLink && rebarBarType3 != null)
				{
					double num39 = ((item.CLinkVerticalSpacing <= 0.0) ? 400.0 : item.CLinkVerticalSpacing).UkxndTOb2wG();
					double num40 = ((item.CLinkHorizontalSpacing <= 0.0) ? 400.0 : item.CLinkHorizontalSpacing).UkxndTOb2wG();
					double num41 = num9 - 2.0 * num4;
					if (num41 > 0.5 && num28 > 1)
					{
						int num42 = Math.Max(1, (int)Math.Round(num39 / num29));
						int num43 = Math.Max(0, item.CLinkStartRow - 1);
						double num44 = num10 / 2.0 - num2;
						RebarHookType rebarHookType = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Style == RebarStyle.Standard && (h.Name.Contains("135") || h.Name.Contains("180"))) ?? new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault();
						double num45 = (rebarBarType3?.BarModelDiameter ?? 8.0.UkxndTOb2wG()) * 0.5;
						double num46 = (rebarBarType2?.BarModelDiameter ?? 10.0.UkxndTOb2wG()) * 0.5;
						double num47 = ((!item.FlipCLinkHook) ? (0.0 - (num46 + num45)) : (num46 + num45));
						for (int num48 = num43; num48 < num28; num48 += num42)
						{
							if (item.CLinkSkipTopRow && num48 == num28 - 1)
							{
								continue;
							}
							double z = num25 + (double)num48 * num29 + num47;
							XYZ xYZ20 = startPoint + xYZ2 * num4;
							XYZ endpoint = xYZ20 + xYZ6 * num44 + new XYZ(0.0, 0.0, z);
							XYZ endpoint2 = xYZ20 + xYZ5 * num44 + new XYZ(0.0, 0.0, z);
							try
							{
								Rebar rebar3 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType3, null, null, host, xYZ2, new List<Curve> { Line.CreateBound(endpoint, endpoint2) }, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: false, createNewShape: true);
								if (rebar3 != null)
								{
									if (rebarHookType != null)
									{
										rebar3.SetHookTypeId(0, rebarHookType.Id);
										rebar3.SetHookTypeId(1, rebarHookType.Id);
									}
									RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar3.GetShapeDrivenAccessor();
									if (!item.UseNumberWithSpacing)
									{
										shapeDrivenAccessor2.SetLayoutAsMaximumSpacing(num40, num41, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									}
									else
									{
										int numberOfBarPositions2 = Math.Max(2, (int)Math.Floor(num41 / num40) + 1);
										shapeDrivenAccessor2.SetLayoutAsNumberWithSpacing(numberOfBarPositions2, num40, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									}
									num++;
								}
							}
							catch
							{
							}
						}
					}
				}
				if (!waterTankWallDetailModel_0.EnableBottomHaunch || rebarBarType4 == null)
				{
					continue;
				}
				double num49 = ((waterTankWallDetailModel_0.BottomHaunchSpacing <= 0.0) ? 200.0 : waterTankWallDetailModel_0.BottomHaunchSpacing).UkxndTOb2wG();
				double z2 = ((waterTankWallDetailModel_0.BottomHaunchL1 <= 0.0) ? 510.0 : waterTankWallDetailModel_0.BottomHaunchL1).UkxndTOb2wG();
				double num50 = ((waterTankWallDetailModel_0.BottomHaunchL3 <= 0.0) ? 500.0 : waterTankWallDetailModel_0.BottomHaunchL3).UkxndTOb2wG();
				double num51 = ((waterTankWallDetailModel_0.BottomChamferX <= 0.0) ? 200.0 : waterTankWallDetailModel_0.BottomChamferX).UkxndTOb2wG();
				double num52 = ((waterTankWallDetailModel_0.BottomChamferX <= 0.0) ? 200.0 : waterTankWallDetailModel_0.BottomChamferX).UkxndTOb2wG();
				350.0.UkxndTOb2wG();
				object obj5;
				if (list != null && list.Any())
				{
					Element element = list.FirstOrDefault((Element s) => s is Floor);
					if (element != null)
					{
						ElementType obj4 = document_0.GetElement(element.GetTypeId()) as ElementType;
						if (obj4 != null)
						{
							obj5 = ((Element)obj4).get_Parameter(BuiltInParameter.STRUCTURAL_FLOOR_CORE_THICKNESS);
							if (obj5 != null)
							{
								goto IL_139d;
							}
						}
						else
						{
							obj5 = null;
						}
						obj5 = element.get_Parameter(BuiltInParameter.STRUCTURAL_FLOOR_CORE_THICKNESS);
						goto IL_139d;
					}
				}
				goto IL_064d;
				IL_139d:
				Parameter parameter = (Parameter)obj5;
				if (parameter != null && parameter.AsDouble() > 0.1)
				{
					parameter.AsDouble();
				}
				goto IL_064d;
				IL_064d:
				double num53 = num4;
				double num54 = num4;
				foreach (WaterTankWallItem item3 in list_0)
				{
					if (item3 != item && item3.StartPoint != null && item3.EndPoint != null)
					{
						if (!(aAWCuzoPm9f(startPoint, item3.StartPoint, item3.EndPoint) >= 1.0))
						{
							num53 = Math.Max(num53, item3.Thickness.UkxndTOb2wG() * 0.5 + num4);
						}
						if (aAWCuzoPm9f(endPoint, item3.StartPoint, item3.EndPoint) < 1.0)
						{
							num54 = Math.Max(num54, item3.Thickness.UkxndTOb2wG() * 0.5 + num4);
						}
					}
				}
				double num55 = num9 - num53 - num54;
				if (!(num55 > 0.3))
				{
					continue;
				}
				XYZ xYZ21 = startPoint + xYZ2 * num53;
				double num56 = rebarBarType4.BarNominalDiameter * 0.5;
				double num57 = num10 - num2 - num11 * 2.0 - num12 * 2.0 - num56;
				double num58 = item.BottomOffset.UkxndTOb2wG();
				double num59 = baseZ;
				double num60 = baseZ - 350.0.UkxndTOb2wG();
				if (list == null || !list.Any())
				{
					if (!(num58 <= 0.05))
					{
						num59 = baseZ;
						num60 = baseZ - num58;
					}
				}
				else if (list.FirstOrDefault((Element s) => s is Floor) is Floor floor)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)floor).get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						num59 = boundingBoxXYZ.Max.Z;
						num60 = boundingBoxXYZ.Min.Z;
					}
				}
				double num61 = ((waterTankWallDetailModel_0.BottomSlabCoverBottom <= 0.0) ? 25.0 : waterTankWallDetailModel_0.BottomSlabCoverBottom).UkxndTOb2wG();
				double num62 = L1eC1VZx5L8(document_0, waterTankWallDetailModel_0.BottomSlabBottomDiaX)?.BarNominalDiameter ?? 12.0.UkxndTOb2wG();
				double num63 = num60 + num61 + num62 * 2.0 + num56;
				double num64 = Math.Max(0.1, num59 - num63);
				double num65 = ((num51 <= 0.0) ? 1.0 : (num52 / num51));
				double num66 = ((num52 <= 0.0) ? 1.0 : (num51 / num52));
				if (item.HasHaunchSide1)
				{
					XYZ xYZ22 = new XYZ(xYZ21.X, xYZ21.Y, num59) + xYZ5 * (num10 * 0.5);
					XYZ xYZ23 = xYZ22 - xYZ5 * num57 + new XYZ(0.0, 0.0, num52 + num57 * num65);
					XYZ xYZ24 = xYZ23 + new XYZ(0.0, 0.0, z2);
					XYZ xYZ25 = xYZ22 + xYZ5 * (num51 + num64 * num66) - new XYZ(0.0, 0.0, num64);
					XYZ xYZ26 = xYZ25 + xYZ5 * num50;
					List<XYZ> list6 = new List<XYZ> { xYZ24, xYZ23, xYZ25, xYZ26 };
					if (list6.Count > 2)
					{
						XYZ xYZ27 = list6[1] - list6[0];
						XYZ source3 = list6[2] - list6[1];
						if (xYZ27.CrossProduct(source3).DotProduct(xYZ2) < 0.0)
						{
							list6.Reverse();
						}
					}
					List<Curve> list7 = new List<Curve>();
					for (int num67 = 0; num67 < list6.Count - 1; num67++)
					{
						if (!(list6[num67].DistanceTo(list6[num67 + 1]) <= 0.01))
						{
							list7.Add(Line.CreateBound(list6[num67], list6[num67 + 1]));
						}
					}
					try
					{
						string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "WaterTankWallDetailing", "rebar_debug.log");
						string contents = $"[Wall: {item.Mark}] slabTopZ={num59.swCnd3aqcXu():F1}, slabBotZ={num60.swCnd3aqcXu():F1}, cx={num51.swCnd3aqcXu():F1}, cy={num52.swCnd3aqcXu():F1}, dWall={num57.swCnd3aqcXu():F1}, dSlab={num64.swCnd3aqcXu():F1}\n  P1_Top: ({xYZ24.X.swCnd3aqcXu():F1}, {xYZ24.Y.swCnd3aqcXu():F1}, {xYZ24.Z.swCnd3aqcXu():F1})\n  P1:     ({xYZ23.X.swCnd3aqcXu():F1}, {xYZ23.Y.swCnd3aqcXu():F1}, {xYZ23.Z.swCnd3aqcXu():F1})\n  P2:     ({xYZ25.X.swCnd3aqcXu():F1}, {xYZ25.Y.swCnd3aqcXu():F1}, {xYZ25.Z.swCnd3aqcXu():F1})\n  P2_Ext: ({xYZ26.X.swCnd3aqcXu():F1}, {xYZ26.Y.swCnd3aqcXu():F1}, {xYZ26.Z.swCnd3aqcXu():F1})\n";
						File.AppendAllText(path, contents);
					}
					catch
					{
					}
					try
					{
						Rebar rebar4 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType4, null, null, host, xYZ2, list7, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
						if (rebar4 != null)
						{
							RebarShapeDrivenAccessor shapeDrivenAccessor3 = rebar4.GetShapeDrivenAccessor();
							if (!item.UseNumberWithSpacing)
							{
								shapeDrivenAccessor3.SetLayoutAsMaximumSpacing(num49, num55, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
							}
							else
							{
								int numberOfBarPositions3 = Math.Max(2, (int)Math.Floor(num55 / num49) + 1);
								shapeDrivenAccessor3.SetLayoutAsNumberWithSpacing(numberOfBarPositions3, num49, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
							}
							num++;
						}
					}
					catch
					{
					}
				}
				if (!item.HasHaunchSide2)
				{
					continue;
				}
				XYZ xYZ28 = new XYZ(xYZ21.X, xYZ21.Y, num59) + xYZ6 * (num10 * 0.5);
				XYZ xYZ29 = xYZ28 - xYZ6 * num57 + new XYZ(0.0, 0.0, num52 + num57 * num65);
				XYZ xYZ30 = xYZ29 + new XYZ(0.0, 0.0, z2);
				XYZ xYZ31 = xYZ28 + xYZ6 * (num51 + num64 * num66) - new XYZ(0.0, 0.0, num64);
				XYZ xYZ32 = xYZ31 + xYZ6 * num50;
				List<XYZ> list8 = new List<XYZ> { xYZ30, xYZ29, xYZ31, xYZ32 };
				if (list8.Count > 2)
				{
					XYZ xYZ33 = list8[1] - list8[0];
					XYZ source4 = list8[2] - list8[1];
					if (xYZ33.CrossProduct(source4).DotProduct(xYZ2) < 0.0)
					{
						list8.Reverse();
					}
				}
				List<Curve> list9 = new List<Curve>();
				for (int num68 = 0; num68 < list8.Count - 1; num68++)
				{
					if (!(list8[num68].DistanceTo(list8[num68 + 1]) <= 0.01))
					{
						list9.Add(Line.CreateBound(list8[num68], list8[num68 + 1]));
					}
				}
				try
				{
					string path2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "WaterTankWallDetailing", "rebar_debug.log");
					string contents2 = $"[Wall: {item.Mark} (Side2)] slabTopZ={num59.swCnd3aqcXu():F1}, slabBotZ={num60.swCnd3aqcXu():F1}, cx={num51.swCnd3aqcXu():F1}, cy={num52.swCnd3aqcXu():F1}\n  P1_Top: ({xYZ30.X.swCnd3aqcXu():F1}, {xYZ30.Y.swCnd3aqcXu():F1}, {xYZ30.Z.swCnd3aqcXu():F1})\n  P1:     ({xYZ29.X.swCnd3aqcXu():F1}, {xYZ29.Y.swCnd3aqcXu():F1}, {xYZ29.Z.swCnd3aqcXu():F1})\n  P2:     ({xYZ31.X.swCnd3aqcXu():F1}, {xYZ31.Y.swCnd3aqcXu():F1}, {xYZ31.Z.swCnd3aqcXu():F1})\n  P2_Ext: ({xYZ32.X.swCnd3aqcXu():F1}, {xYZ32.Y.swCnd3aqcXu():F1}, {xYZ32.Z.swCnd3aqcXu():F1})\n";
					File.AppendAllText(path2, contents2);
				}
				catch
				{
				}
				try
				{
					Rebar rebar5 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType4, null, null, host, xYZ2, list9, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar5 != null)
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor4 = rebar5.GetShapeDrivenAccessor();
						if (!item.UseNumberWithSpacing)
						{
							shapeDrivenAccessor4.SetLayoutAsMaximumSpacing(num49, num55, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						}
						else
						{
							int numberOfBarPositions4 = Math.Max(2, (int)Math.Floor(num55 / num49) + 1);
							shapeDrivenAccessor4.SetLayoutAsNumberWithSpacing(numberOfBarPositions4, num49, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						}
						num++;
					}
				}
				catch
				{
				}
			}
			if (waterTankWallDetailModel_0.EnableCornerHaunch)
			{
				RebarBarType rebarBarType5 = L1eC1VZx5L8(document_0, waterTankWallDetailModel_0.CornerHaunchDiameter);
				if (rebarBarType5 != null)
				{
					List<WaterTankIntersectionNode> list10 = list_0.SelectMany((WaterTankWallItem waterTankWallItem2) => waterTankWallItem2.CornerNodes).Distinct().ToList();
					double num69 = ((waterTankWallDetailModel_0.CornerHaunchSpacing <= 0.0) ? 200.0 : waterTankWallDetailModel_0.CornerHaunchSpacing).UkxndTOb2wG();
					double double_ = ((waterTankWallDetailModel_0.CornerChamferX <= 0.0) ? 200.0 : waterTankWallDetailModel_0.CornerChamferX).UkxndTOb2wG();
					double double_2 = ((waterTankWallDetailModel_0.CornerChamferY <= 0.0) ? 200.0 : waterTankWallDetailModel_0.CornerChamferY).UkxndTOb2wG();
					double double_3 = ((waterTankWallDetailModel_0.CornerHaunchL1 <= 0.0) ? 500.0 : waterTankWallDetailModel_0.CornerHaunchL1).UkxndTOb2wG();
					double double_4 = ((waterTankWallDetailModel_0.CornerHaunchL3 <= 0.0) ? 500.0 : waterTankWallDetailModel_0.CornerHaunchL3).UkxndTOb2wG();
					foreach (WaterTankIntersectionNode yeaRmbRKgSO in list10)
					{
						if (!yeaRmbRKgSO.IsEnabled || yeaRmbRKgSO.IntersectionPoint == null)
						{
							continue;
						}
						WaterTankWallItem w1 = yeaRmbRKgSO.Wall1 ?? list_0.FirstOrDefault((WaterTankWallItem waterTankWallItem2) => waterTankWallItem2.CornerNodes.Contains(yeaRmbRKgSO));
						WaterTankWallItem waterTankWallItem = yeaRmbRKgSO.Wall2 ?? list_0.FirstOrDefault((WaterTankWallItem waterTankWallItem2) => waterTankWallItem2 != w1 && waterTankWallItem2.CornerNodes.Contains(yeaRmbRKgSO));
						if (w1 == null || waterTankWallItem == null)
						{
							continue;
						}
						Element element2 = w1.WallElement ?? waterTankWallItem.WallElement;
						if (element2 == null)
						{
							continue;
						}
						double num70 = Math.Max(w1.BaseZ, waterTankWallItem.BaseZ) + 50.0.UkxndTOb2wG();
						double num71 = Math.Min(w1.TopZ, waterTankWallItem.TopZ) - 50.0.UkxndTOb2wG() - num70;
						if (num71 <= 0.5)
						{
							continue;
						}
						foreach (WaterTankHaunchCorner item4 in WaterTankHaunchCalculator.XuBCuZ7s6aT(yeaRmbRKgSO, list_0, double_, double_2, double_3, double_4, xYZ, num70))
						{
							List<XYZ> list11 = new List<XYZ> { item4.PtA_Ext, item4.PtA, item4.PtB, item4.PtB_Ext };
							List<Curve> list12 = new List<Curve>();
							for (int num72 = 0; num72 < list11.Count - 1; num72++)
							{
								if (!(list11[num72].DistanceTo(list11[num72 + 1]) <= 0.01))
								{
									list12.Add(Line.CreateBound(list11[num72], list11[num72 + 1]));
								}
							}
							if (list12.Count <= 0)
							{
								continue;
							}
							try
							{
								Rebar rebar6 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType5, null, null, element2, XYZ.BasisZ, list12, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar6 != null)
								{
									RebarShapeDrivenAccessor shapeDrivenAccessor5 = rebar6.GetShapeDrivenAccessor();
									int numberOfBarPositions5 = Math.Max(2, (int)Math.Floor(num71 / num69) + 1);
									shapeDrivenAccessor5.SetLayoutAsNumberWithSpacing(numberOfBarPositions5, num69, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									num++;
								}
							}
							catch
							{
							}
						}
					}
				}
			}
			if (waterTankWallDetailModel_0.EnableBottomSlabRebar && list != null && list.Any() && list.FirstOrDefault((Element s) => s is Floor) is Floor floor2)
			{
				RebarBarType rebarBarType6 = L1eC1VZx5L8(document_0, waterTankWallDetailModel_0.BottomSlabBottomDiaX);
				RebarBarType rebarBarType7 = L1eC1VZx5L8(document_0, waterTankWallDetailModel_0.BottomSlabBottomDiaY);
				RebarBarType rebarBarType8 = L1eC1VZx5L8(document_0, waterTankWallDetailModel_0.BottomSlabTopDiaX);
				RebarBarType rebarBarType9 = L1eC1VZx5L8(document_0, waterTankWallDetailModel_0.BottomSlabTopDiaY);
				double spacing = ((waterTankWallDetailModel_0.BottomSlabBottomSpacingX <= 0.0) ? 150.0 : waterTankWallDetailModel_0.BottomSlabBottomSpacingX).UkxndTOb2wG();
				double spacing2 = ((waterTankWallDetailModel_0.BottomSlabBottomSpacingY <= 0.0) ? 150.0 : waterTankWallDetailModel_0.BottomSlabBottomSpacingY).UkxndTOb2wG();
				double spacing3 = ((waterTankWallDetailModel_0.BottomSlabTopSpacingX <= 0.0) ? 150.0 : waterTankWallDetailModel_0.BottomSlabTopSpacingX).UkxndTOb2wG();
				double spacing4 = ((waterTankWallDetailModel_0.BottomSlabTopSpacingY <= 0.0) ? 150.0 : waterTankWallDetailModel_0.BottomSlabTopSpacingY).UkxndTOb2wG();
				double num73 = ((waterTankWallDetailModel_0.BottomSlabBottomHookX <= 0.0) ? 200.0 : waterTankWallDetailModel_0.BottomSlabBottomHookX).UkxndTOb2wG();
				double num74 = ((waterTankWallDetailModel_0.BottomSlabBottomHookY <= 0.0) ? 200.0 : waterTankWallDetailModel_0.BottomSlabBottomHookY).UkxndTOb2wG();
				double num75 = ((waterTankWallDetailModel_0.BottomSlabTopHookX <= 0.0) ? 200.0 : waterTankWallDetailModel_0.BottomSlabTopHookX).UkxndTOb2wG();
				double num76 = ((waterTankWallDetailModel_0.BottomSlabTopHookY <= 0.0) ? 200.0 : waterTankWallDetailModel_0.BottomSlabTopHookY).UkxndTOb2wG();
				double num77 = ((waterTankWallDetailModel_0.BottomSlabCoverBottom <= 0.0) ? 25.0 : waterTankWallDetailModel_0.BottomSlabCoverBottom).UkxndTOb2wG();
				double num78 = ((waterTankWallDetailModel_0.BottomSlabCoverTop <= 0.0) ? 25.0 : waterTankWallDetailModel_0.BottomSlabCoverTop).UkxndTOb2wG();
				double num79 = ((waterTankWallDetailModel_0.BottomSlabCoverSide <= 0.0) ? 25.0 : waterTankWallDetailModel_0.BottomSlabCoverSide).UkxndTOb2wG();
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)floor2).get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					double num80 = boundingBoxXYZ2.Min.X + num79;
					double num81 = boundingBoxXYZ2.Max.X - num79;
					double num82 = boundingBoxXYZ2.Min.Y + num79;
					double num83 = boundingBoxXYZ2.Max.Y - num79;
					double num84 = boundingBoxXYZ2.Min.Z + num77;
					double num85 = boundingBoxXYZ2.Max.Z - num78;
					double num86 = num81 - num80;
					double num87 = num83 - num82;
					if (num86 > 1.0 && num87 > 1.0)
					{
						double num88 = rebarBarType6?.BarNominalDiameter ?? 12.0.UkxndTOb2wG();
						double num89 = rebarBarType7?.BarNominalDiameter ?? 12.0.UkxndTOb2wG();
						double num90 = num84 + num88 * 0.5;
						double num91 = num90 + num88 * 0.5 + num89 * 0.5 + 0.005;
						if (rebarBarType6 != null)
						{
							XYZ endpoint3 = new XYZ(num80, num82, num90 + num73);
							XYZ xYZ34 = new XYZ(num80, num82, num90);
							XYZ xYZ35 = new XYZ(num81, num82, num90);
							XYZ endpoint4 = new XYZ(num81, num82, num90 + num73);
							List<Curve> curves = new List<Curve>
							{
								Line.CreateBound(endpoint3, xYZ34),
								Line.CreateBound(xYZ34, xYZ35),
								Line.CreateBound(xYZ35, endpoint4)
							};
							try
							{
								Rebar rebar7 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType6, null, null, floor2, XYZ.BasisY, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar7 != null)
								{
									rebar7.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num87, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									num++;
								}
							}
							catch
							{
							}
						}
						if (rebarBarType7 != null)
						{
							XYZ endpoint5 = new XYZ(num80, num82, num91 + num74);
							XYZ xYZ36 = new XYZ(num80, num82, num91);
							XYZ xYZ37 = new XYZ(num80, num83, num91);
							XYZ endpoint6 = new XYZ(num80, num83, num91 + num74);
							List<Curve> curves2 = new List<Curve>
							{
								Line.CreateBound(endpoint5, xYZ36),
								Line.CreateBound(xYZ36, xYZ37),
								Line.CreateBound(xYZ37, endpoint6)
							};
							try
							{
								Rebar rebar8 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType7, null, null, floor2, XYZ.BasisX, curves2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar8 != null)
								{
									rebar8.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing2, num86, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									num++;
								}
							}
							catch
							{
							}
						}
						double num92 = rebarBarType8?.BarNominalDiameter ?? 12.0.UkxndTOb2wG();
						double num93 = rebarBarType9?.BarNominalDiameter ?? 12.0.UkxndTOb2wG();
						double num94 = num85 - num92 * 0.5;
						double num95 = num94 - num92 * 0.5 - num93 * 0.5 - 0.005;
						if (waterTankWallDetailModel_0.EnableBottomSlabTopMesh)
						{
							if (rebarBarType8 != null)
							{
								XYZ endpoint7 = new XYZ(num80, num82, num94 - num75);
								XYZ xYZ38 = new XYZ(num80, num82, num94);
								XYZ xYZ39 = new XYZ(num81, num82, num94);
								XYZ endpoint8 = new XYZ(num81, num82, num94 - num75);
								List<Curve> curves3 = new List<Curve>
								{
									Line.CreateBound(endpoint7, xYZ38),
									Line.CreateBound(xYZ38, xYZ39),
									Line.CreateBound(xYZ39, endpoint8)
								};
								try
								{
									Rebar rebar9 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType8, null, null, floor2, XYZ.BasisY, curves3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar9 != null)
									{
										rebar9.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing3, num87, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
										num++;
									}
								}
								catch
								{
								}
							}
							if (rebarBarType9 != null)
							{
								XYZ endpoint9 = new XYZ(num80, num82, num95 - num76);
								XYZ xYZ40 = new XYZ(num80, num82, num95);
								XYZ xYZ41 = new XYZ(num80, num83, num95);
								XYZ endpoint10 = new XYZ(num80, num83, num95 - num76);
								List<Curve> curves4 = new List<Curve>
								{
									Line.CreateBound(endpoint9, xYZ40),
									Line.CreateBound(xYZ40, xYZ41),
									Line.CreateBound(xYZ41, endpoint10)
								};
								try
								{
									Rebar rebar10 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType9, null, null, floor2, XYZ.BasisX, curves4, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar10 != null)
									{
										rebar10.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing4, num86, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
										num++;
									}
								}
								catch
								{
								}
							}
						}
						if (waterTankWallDetailModel_0.EnableBottomSlabChairs)
						{
							RebarBarType rebarBarType10 = L1eC1VZx5L8(document_0, waterTankWallDetailModel_0.BottomSlabChairDia) ?? rebarBarType6 ?? rebarBarType8 ?? new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
							if (rebarBarType10 != null)
							{
								double num96 = ((waterTankWallDetailModel_0.BottomSlabChairSpacing <= 0.0) ? 1000.0 : waterTankWallDetailModel_0.BottomSlabChairSpacing).UkxndTOb2wG();
								double num97 = ((waterTankWallDetailModel_0.BottomSlabChairSpacing <= 0.0) ? 1000.0 : waterTankWallDetailModel_0.BottomSlabChairSpacing).UkxndTOb2wG();
								double num98 = 70.0.UkxndTOb2wG();
								double num99 = 100.0.UkxndTOb2wG();
								double num100 = 300.0.UkxndTOb2wG();
								double num101 = (rebarBarType10?.BarModelDiameter ?? 10.0.UkxndTOb2wG()) * 0.5;
								double num102 = num89 * 0.5;
								double num103 = num93 * 0.5;
								double z3 = num91 + num102 + num101;
								double z4 = num95 - num103 - num101;
								for (double num104 = num80 + num96 * 0.5; !(num104 >= num81 - num96 * 0.2); num104 += num96)
								{
									for (double num105 = num82 + num97 * 0.5; !(num105 >= num83 - num97 * 0.2); num105 += num97)
									{
										XYZ endpoint11 = new XYZ(num104, num105 - num98 - num99, z3);
										XYZ xYZ42 = new XYZ(num104, num105 - num98, z3);
										XYZ xYZ43 = new XYZ(num104, num105 - num98, z4);
										XYZ xYZ44 = new XYZ(num104, num105 + num98, z4);
										XYZ xYZ45 = new XYZ(num104, num105 + num98, z3);
										XYZ endpoint12 = new XYZ(num104, num105 + num98 + num99, z3);
										List<Curve> curves5 = new List<Curve>
										{
											Line.CreateBound(endpoint11, xYZ42),
											Line.CreateBound(xYZ42, xYZ43),
											Line.CreateBound(xYZ43, xYZ44),
											Line.CreateBound(xYZ44, xYZ45),
											Line.CreateBound(xYZ45, endpoint12)
										};
										try
										{
											if (RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType10, null, null, floor2, XYZ.BasisX, curves5, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true) != null)
											{
												num++;
											}
										}
										catch
										{
										}
									}
								}
								try
								{
									List<Curve> curves6 = new List<Curve>
									{
										Line.CreateBound(new XYZ(num80 + num100, num82, num91), new XYZ(num80, num82, num91)),
										Line.CreateBound(new XYZ(num80, num82, num91), new XYZ(num80, num82, num95)),
										Line.CreateBound(new XYZ(num80, num82, num95), new XYZ(num80 + num100, num82, num95))
									};
									Rebar rebar11 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType10, null, null, floor2, XYZ.BasisY, curves6, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar11 != null)
									{
										rebar11.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(num97, num87, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
										num++;
									}
								}
								catch
								{
								}
								try
								{
									List<Curve> curves7 = new List<Curve>
									{
										Line.CreateBound(new XYZ(num81 - num100, num82, num91), new XYZ(num81, num82, num91)),
										Line.CreateBound(new XYZ(num81, num82, num91), new XYZ(num81, num82, num95)),
										Line.CreateBound(new XYZ(num81, num82, num95), new XYZ(num81 - num100, num82, num95))
									};
									Rebar rebar12 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType10, null, null, floor2, XYZ.BasisY, curves7, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar12 != null)
									{
										rebar12.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(num97, num87, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
										num++;
									}
								}
								catch
								{
								}
								try
								{
									List<Curve> curves8 = new List<Curve>
									{
										Line.CreateBound(new XYZ(num80, num82 + num100, num90), new XYZ(num80, num82, num90)),
										Line.CreateBound(new XYZ(num80, num82, num90), new XYZ(num80, num82, num94)),
										Line.CreateBound(new XYZ(num80, num82, num94), new XYZ(num80, num82 + num100, num94))
									};
									Rebar rebar13 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType10, null, null, floor2, XYZ.BasisX, curves8, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar13 != null)
									{
										rebar13.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(num96, num86, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
										num++;
									}
								}
								catch
								{
								}
								try
								{
									List<Curve> curves9 = new List<Curve>
									{
										Line.CreateBound(new XYZ(num80, num83 - num100, num90), new XYZ(num80, num83, num90)),
										Line.CreateBound(new XYZ(num80, num83, num90), new XYZ(num80, num83, num94)),
										Line.CreateBound(new XYZ(num80, num83, num94), new XYZ(num80, num83 - num100, num94))
									};
									Rebar rebar14 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType10, null, null, floor2, XYZ.BasisX, curves9, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar14 != null)
									{
										rebar14.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(num96, num86, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
										num++;
									}
								}
								catch
								{
								}
							}
						}
					}
				}
			}
			transaction.Commit();
		}
		transactionGroup.Assimilate();
		return num;
	}

	private static double aAWCuzoPm9f(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
		XYZ xYZ2 = new XYZ(xyz_1.X, xyz_1.Y, 0.0);
		XYZ xYZ3 = new XYZ(xyz_2.X, xyz_2.Y, 0.0) - xYZ2;
		double num = xYZ3.DotProduct(xYZ3);
		if (num >= 1E-06)
		{
			double num2 = Math.Max(0.0, Math.Min(1.0, (xYZ - xYZ2).DotProduct(xYZ3) / num));
			XYZ source = xYZ2 + num2 * xYZ3;
			return xYZ.DistanceTo(source);
		}
		return xYZ.DistanceTo(xYZ2);
	}

	private static RebarBarType L1eC1VZx5L8(Document document_0, string string_0)
	{
		List<RebarBarType> source = new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		if (!source.Any())
		{
			return null;
		}
		if (!string.IsNullOrEmpty(string_0))
		{
			RebarBarType rebarBarType = source.FirstOrDefault((RebarBarType bt) => string.Equals(bt.Name, string_0, StringComparison.OrdinalIgnoreCase));
			if (rebarBarType == null)
			{
				string npbRmXkuRBG = new string(string_0.Where(char.IsDigit).ToArray());
				if (double.TryParse(npbRmXkuRBG, out var M2gRmrPNXvt) && M2gRmrPNXvt > 0.0)
				{
					RebarBarType rebarBarType2 = source.FirstOrDefault((RebarBarType bt) => Math.Abs(bt.BarNominalDiameter.swCnd3aqcXu() - M2gRmrPNXvt) < 0.35);
					if (rebarBarType2 != null)
					{
						return rebarBarType2;
					}
					RebarBarType rebarBarType3 = source.FirstOrDefault((RebarBarType bt) => new string(bt.Name.Where(char.IsDigit).ToArray()) == npbRmXkuRBG);
					if (rebarBarType3 != null)
					{
						return rebarBarType3;
					}
				}
				return source.FirstOrDefault((RebarBarType bt) => bt.Name.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0) ?? source.First();
			}
			return rebarBarType;
		}
		return source.First();
	}

	internal static bool immGiKwY6paEHsqPse65()
	{
		return V8N0C2wYQGcJ7oB6epaD == null;
	}
}

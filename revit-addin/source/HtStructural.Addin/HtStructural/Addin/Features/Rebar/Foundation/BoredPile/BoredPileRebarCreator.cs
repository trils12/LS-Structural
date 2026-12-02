using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Features.Rebar.Beam;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal static class BoredPileRebarCreator
{
	internal static object YgPDiCwdvL1C5kZ927nJ;

	public static (int, int, int, int, int, int, int) qauCgmx2Hqw(Document document_0, BoredPileDetailModel boredPileDetailModel_0, Element element_0)
	{
		if (document_0 != null)
		{
			if (boredPileDetailModel_0 != null)
			{
				if (element_0 != null)
				{
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					(XYZ, double, double, double, double, double) tuple = lNpCghnDdr3(document_0, element_0);
					XYZ item = tuple.Item1;
					double item2 = tuple.Item2;
					double item3 = tuple.Item3;
					double num4 = Math.Max(300.0, boredPileDetailModel_0.DiameterMm);
					double num5 = Math.Max(0.0, boredPileDetailModel_0.CoverMm);
					double num6 = Math.Max(0.0, boredPileDetailModel_0.LengthMm - boredPileDetailModel_0.CageBottomClearanceMm);
					double num7 = boredPileDetailModel_0.SpiralZones.FirstOrDefault()?.DiameterMm ?? 10.0;
					double num8 = boredPileDetailModel_0.MainBarLayers.FirstOrDefault((BoredPileMainBarLayer boredPileMainBarLayer) => boredPileMainBarLayer.IsBase)?.DiameterMm ?? 16.0;
					IReadOnlyList<BoredPileCageSegment> readOnlyList = BoredPileCageCalculator.KrEC7Ij4fn9(boredPileDetailModel_0);
					foreach (BoredPileMainBarLayer mainBarLayer in boredPileDetailModel_0.MainBarLayers)
					{
						RebarBarType rebarBarType = ViFCgw3JHnI(document_0, mainBarLayer.DiameterMm);
						if (rebarBarType == null)
						{
							continue;
						}
						IReadOnlyList<BoredPileCageSegment> readOnlyList2 = ((!mainBarLayer.IsBase) ? BoredPileCageCalculator.vjPC72eJ1p1(mainBarLayer, boredPileDetailModel_0.StockLengthMm, boredPileDetailModel_0.LapMultiplier) : readOnlyList);
						double val = num4 / 2.0 - num5 - num7 - mainBarLayer.DiameterMm / 2.0;
						double num9 = UnitUtils.ConvertToInternalUnits(Math.Max(50.0, val), UnitTypeId.Millimeters);
						foreach (BoredPileCageSegment item9 in readOnlyList2)
						{
							double z = item2 - UnitUtils.ConvertToInternalUnits(item9.StartMm, UnitTypeId.Millimeters);
							double z2 = item2 - UnitUtils.ConvertToInternalUnits(item9.EndMm, UnitTypeId.Millimeters);
							bool flag = mainBarLayer.IsBase && item9.Number == readOnlyList2.Count;
							for (int num10 = 0; num10 < mainBarLayer.Quantity; num10++)
							{
								double num11 = (mainBarLayer.AngleOffsetDeg + (double)num10 * 360.0 / (double)mainBarLayer.Quantity) * Math.PI / 180.0 - Math.PI / 2.0;
								double num12 = item.X + num9 * Math.Cos(num11);
								double num13 = item.Y + num9 * Math.Sin(num11);
								XYZ endpoint = new XYZ(num12, num13, z);
								XYZ xYZ = new XYZ(num12, num13, z2);
								XYZ norm = new XYZ(0.0 - Math.Sin(num11), Math.Cos(num11), 0.0);
								IList<Curve> curves;
								if (!flag)
								{
									curves = new List<Curve> { Line.CreateBound(endpoint, xYZ) };
								}
								else
								{
									double num14 = UnitUtils.ConvertToInternalUnits(150.0, UnitTypeId.Millimeters);
									XYZ endpoint2 = new XYZ(num12 - num14 * Math.Cos(num11), num13 - num14 * Math.Sin(num11), z2);
									curves = new List<Curve>
									{
										Line.CreateBound(endpoint, xYZ),
										Line.CreateBound(xYZ, endpoint2)
									};
								}
								try
								{
									Rebar rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar != null)
									{
										((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set($"ThepChu_{mainBarLayer.Name}_Long{item9.Number}");
										sqpCgGGPdwe(document_0, rebar);
										num++;
									}
								}
								catch (Exception exception_)
								{
									afoCg6vp8iS("Loi tao thep chu coc khoan nhoi", exception_);
								}
							}
						}
					}
					RebarShape rebarShape = dQPCgbn1bXn(document_0);
					RebarShape rebarShape2 = IWqCgvaFFfR(document_0);
					foreach (BoredPileSpiralZone spiralZone in boredPileDetailModel_0.SpiralZones)
					{
						if (spiralZone.EndMm <= spiralZone.StartMm)
						{
							continue;
						}
						RebarBarType rebarBarType2 = ViFCgw3JHnI(document_0, spiralZone.DiameterMm);
						if (rebarBarType2 == null)
						{
							continue;
						}
						double num15 = num4 / 2.0 - num5;
						double val2 = num4 - 2.0 * num5;
						double double_ = UnitUtils.ConvertToInternalUnits(Math.Max(50.0, num15), UnitTypeId.Millimeters);
						double double_2 = UnitUtils.ConvertToInternalUnits(Math.Max(100.0, val2), UnitTypeId.Millimeters);
						double val3 = num15 - spiralZone.DiameterMm / 2.0;
						double radius = UnitUtils.ConvertToInternalUnits(Math.Max(50.0, val3), UnitTypeId.Millimeters);
						double value = Math.Max(num5, spiralZone.StartMm);
						double num16 = item2 - UnitUtils.ConvertToInternalUnits(value, UnitTypeId.Millimeters);
						double num17 = item2 - UnitUtils.ConvertToInternalUnits(spiralZone.EndMm, UnitTypeId.Millimeters);
						if (num17 >= num16 - 0.005)
						{
							continue;
						}
						double num18 = Math.Abs(num16 - num17);
						double num19 = UnitUtils.ConvertToInternalUnits(spiralZone.SpacingMm, UnitTypeId.Millimeters);
						double z3 = Math.Min(num16, num17);
						Rebar rebar2 = null;
						if (rebarShape != null)
						{
							try
							{
								XYZ origin = new XYZ(item.X, item.Y, z3);
								rebar2 = Rebar.CreateFromRebarShape(document_0, rebarShape, rebarBarType2, element_0, origin, XYZ.BasisX, XYZ.BasisY);
								if (rebar2 != null)
								{
									int num20 = Math.Max(0, spiralZone.BaseFinishingTurns);
									int num21 = Math.Max(0, spiralZone.TopFinishingTurns);
									qOlCgBM2fMw(rebar2, double_, double_2, num18, num19);
									using (RebarShapeDrivenAccessor rebarShapeDrivenAccessor = rebar2.GetShapeDrivenAccessor())
									{
										if (rebarShapeDrivenAccessor != null)
										{
											rebarShapeDrivenAccessor.Pitch = num19;
											rebarShapeDrivenAccessor.Height = num18;
											rebarShapeDrivenAccessor.BaseFinishingTurns = num20;
											rebarShapeDrivenAccessor.TopFinishingTurns = num21;
										}
									}
									kKlCgRyNKQV(rebar2, num20, num21);
									qOlCgBM2fMw(rebar2, double_, double_2, num18, num19);
									xm2CgJkETpK(document_0, rebar2, item);
								}
							}
							catch (Exception exception_2)
							{
								afoCg6vp8iS("Tao Spiral RebarShape that bai cho " + spiralZone.Name, exception_2);
								rebar2 = null;
							}
						}
						if (rebar2 == null)
						{
							XYZ center = new XYZ(item.X, item.Y, z3);
							Curve item4 = Arc.Create(center, radius, 0.0, Math.PI, XYZ.BasisX, XYZ.BasisY);
							Curve item5 = Arc.Create(center, radius, Math.PI, Math.PI * 2.0, XYZ.BasisX, XYZ.BasisY);
							IList<Curve> curves2 = new List<Curve> { item4, item5 };
							try
							{
								rebar2 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.StirrupTie, rebarBarType2, null, null, element_0, XYZ.BasisZ, curves2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
							}
							catch
							{
							}
							if (rebar2 == null)
							{
								try
								{
									rebar2 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType2, null, null, element_0, XYZ.BasisZ, curves2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								}
								catch
								{
								}
							}
							if (rebar2 != null)
							{
								try
								{
									using (RebarShapeDrivenAccessor rebarShapeDrivenAccessor2 = rebar2.GetShapeDrivenAccessor())
									{
										if (rebarShapeDrivenAccessor2 != null && num18 > num19)
										{
											rebarShapeDrivenAccessor2.SetLayoutAsMaximumSpacing(num19, num18, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
										}
									}
									qOlCgBM2fMw(rebar2, double_, double_2, num18, num19);
									xm2CgJkETpK(document_0, rebar2, item);
								}
								catch (Exception exception_3)
								{
									afoCg6vp8iS("Loi set layout cho dai " + spiralZone.Name, exception_3);
								}
							}
						}
						if (rebar2 != null)
						{
							kKlCgRyNKQV(rebar2);
							qOlCgBM2fMw(rebar2, double_, double_2, num18, num19);
							xm2CgJkETpK(document_0, rebar2, item);
							((Element)rebar2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("Dai_" + spiralZone.Name);
							sqpCgGGPdwe(document_0, rebar2);
							num2++;
						}
					}
					if (!(boredPileDetailModel_0.StiffenerRingSpacingMm <= 0.0))
					{
						RebarBarType rebarBarType3 = ViFCgw3JHnI(document_0, boredPileDetailModel_0.StiffenerRingDiameterMm);
						if (rebarBarType3 != null)
						{
							double val4 = num4 / 2.0 - num5 - num7 - num8;
							double num22 = Math.Max(30.0, val4);
							double value2 = 2.0 * num22;
							double double_3 = UnitUtils.ConvertToInternalUnits(Math.Max(30.0, num22 - boredPileDetailModel_0.StiffenerRingDiameterMm / 2.0), UnitTypeId.Millimeters);
							double double_4 = UnitUtils.ConvertToInternalUnits(num22, UnitTypeId.Millimeters);
							double double_5 = UnitUtils.ConvertToInternalUnits(value2, UnitTypeId.Millimeters);
							double stiffenerRingSpacingMm = boredPileDetailModel_0.StiffenerRingSpacingMm;
							double double_6 = item2 - UnitUtils.ConvertToInternalUnits(stiffenerRingSpacingMm, UnitTypeId.Millimeters);
							double double_7 = item2 - UnitUtils.ConvertToInternalUnits(num6, UnitTypeId.Millimeters);
							double double_8 = UnitUtils.ConvertToInternalUnits(stiffenerRingSpacingMm, UnitTypeId.Millimeters);
							Rebar rebar3 = dipCg3q9tCP(document_0, rebarBarType3, element_0, item, double_3, double_4, double_5, double_6, double_7, double_8, "ThepGia", rebarShape2);
							if (rebar3 == null)
							{
								for (double num23 = stiffenerRingSpacingMm; num23 < num6; num23 += stiffenerRingSpacingMm)
								{
									double double_9 = item2 - UnitUtils.ConvertToInternalUnits(num23, UnitTypeId.Millimeters);
									Rebar rebar4 = NhECgZuwPPK(document_0, rebarBarType3, element_0, item, double_3, double_4, double_5, double_9, "ThepGia", rebarShape2);
									if (rebar4 != null)
									{
										sqpCgGGPdwe(document_0, rebar4);
										num3++;
									}
								}
							}
							else
							{
								sqpCgGGPdwe(document_0, rebar3);
								num3 += rebar3.NumberOfBarPositions;
							}
							double double_10 = item2 - UnitUtils.ConvertToInternalUnits(num6, UnitTypeId.Millimeters);
							Rebar rebar5 = NhECgZuwPPK(document_0, rebarBarType3, element_0, item, double_3, double_4, double_5, double_10, "VanhKhoaMui", rebarShape2);
							if (rebar5 != null)
							{
								sqpCgGGPdwe(document_0, rebar5);
								num3++;
							}
						}
					}
					int num24 = 0;
					if (boredPileDetailModel_0.HasHangingBars && boredPileDetailModel_0.HangingBarLengthMm > 0.0)
					{
						RebarBarType rebarBarType4 = ViFCgw3JHnI(document_0, boredPileDetailModel_0.HangingBarDiameterMm);
						RebarHookType rebarHookType = D7uCgQ2Rvlw(document_0);
						if (rebarBarType4 != null)
						{
							int num25 = Math.Max(1, boredPileDetailModel_0.HangingBarQuantity);
							double val5 = num4 / 2.0 - num5 - num7 - num8 - boredPileDetailModel_0.HangingBarDiameterMm / 2.0;
							double num26 = UnitUtils.ConvertToInternalUnits(Math.Max(30.0, val5), UnitTypeId.Millimeters);
							double num27 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.HangingBarLengthMm, UnitTypeId.Millimeters);
							double num28 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.HangingBarWeldLengthMm, UnitTypeId.Millimeters);
							double z4 = item2 + num27;
							double z5 = item2 - num28;
							for (int num29 = 0; num29 < num25; num29++)
							{
								double num30 = (double)num29 * 360.0 / (double)num25 * Math.PI / 180.0;
								double x = item.X + num26 * Math.Cos(num30);
								double y = item.Y + num26 * Math.Sin(num30);
								XYZ norm2 = new XYZ(0.0 - Math.Sin(num30), Math.Cos(num30), 0.0);
								XYZ endpoint3 = new XYZ(x, y, z5);
								XYZ endpoint4 = new XYZ(x, y, z4);
								IList<Curve> curves3 = new List<Curve> { Line.CreateBound(endpoint3, endpoint4) };
								Rebar rebar6 = null;
								try
								{
									rebar6 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType4, null, rebarHookType, element_0, norm2, curves3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								}
								catch (Exception exception_4)
								{
									afoCg6vp8iS("CreateFromCurves error for hanging bar, retrying", exception_4);
									try
									{
										rebar6 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType4, null, null, element_0, norm2, curves3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
										if (rebar6 != null && rebarHookType != null)
										{
											try
											{
												rebar6.SetHookTypeId(1, rebarHookType.Id);
											}
											catch
											{
											}
										}
									}
									catch (Exception exception_5)
									{
										afoCg6vp8iS("Loi tao thep treo long", exception_5);
									}
								}
								if (rebar6 != null)
								{
									((Element)rebar6).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set($"ThepTreoLong_{num29 + 1}");
									sqpCgGGPdwe(document_0, rebar6);
									num24++;
								}
							}
						}
					}
					int num31 = 0;
					if (boredPileDetailModel_0.HasUltrasonicTubes)
					{
						double num32 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.UltrasonicTubeTopOffsetMm, UnitTypeId.Millimeters);
						double num33 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.UltrasonicTubeBottomOffsetMm, UnitTypeId.Millimeters);
						double num34 = item2 + num32;
						double num35 = item3 + num33;
						double num36 = Math.Max(1.0, num34 - num35);
						double num37 = num4 / 2.0 - num5 - num7 - num8;
						double num38 = UnitUtils.ConvertToInternalUnits(Math.Max(30.0, num37 - boredPileDetailModel_0.StiffenerRingDiameterMm), UnitTypeId.Millimeters);
						if (boredPileDetailModel_0.HasTipTube && boredPileDetailModel_0.TipTubeCount > 0)
						{
							double num39 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.TipTubeDiameterMm / 2.0, UnitTypeId.Millimeters);
							double double_11 = UnitUtils.ConvertToInternalUnits(1.8, UnitTypeId.Millimeters);
							double num40 = Math.Max(0.1, num38 - num39);
							double num41 = -Math.PI / 2.0;
							double value3 = UnitUtils.ConvertFromInternalUnits(num36, UnitTypeId.Millimeters);
							XYZ xyz_ = new XYZ(item.X + num40 * Math.Cos(num41), item.Y + num40 * Math.Sin(num41), num34);
							string string_ = $"OngKiemTraMui_D{boredPileDetailModel_0.TipTubeDiameterMm:0.0}_L{value3:0}";
							string string_2 = $"Ống D{boredPileDetailModel_0.TipTubeDiameterMm:0.0}x1.8";
							string string_3 = $"Ống thép kiểm tra mũi cọc Ø{boredPileDetailModel_0.TipTubeDiameterMm:0.0}x1.8mm (L={value3:0}mm) - Cọc {boredPileDetailModel_0.HostMark}";
							if (fHuCgNu85jx(document_0, element_0, xyz_, num39, double_11, num36, string_, string_2, string_3) != null)
							{
								num31++;
							}
						}
						if (boredPileDetailModel_0.UltrasonicTubeCount > 0)
						{
							double num42 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.UltrasonicTubeDiameterMm / 2.0, UnitTypeId.Millimeters);
							double double_12 = UnitUtils.ConvertToInternalUnits(1.8, UnitTypeId.Millimeters);
							double num43 = Math.Max(0.1, num38 - num42);
							int ultrasonicTubeCount = boredPileDetailModel_0.UltrasonicTubeCount;
							double value4 = UnitUtils.ConvertFromInternalUnits(num36, UnitTypeId.Millimeters);
							for (int num44 = 0; num44 < ultrasonicTubeCount; num44++)
							{
								double num45 = (boredPileDetailModel_0.HasTipTube ? (-Math.PI / 2.0 + (double)(num44 + 1) * (Math.PI * 2.0 / (double)(ultrasonicTubeCount + 1))) : ((double)num44 * Math.PI * 2.0 / (double)ultrasonicTubeCount - Math.PI / 2.0));
								XYZ xyz_2 = new XYZ(item.X + num43 * Math.Cos(num45), item.Y + num43 * Math.Sin(num45), num34);
								string string_4 = $"OngSieuAm_D{boredPileDetailModel_0.UltrasonicTubeDiameterMm:0.0}_{num44 + 1}_L{value4:0}";
								string string_5 = $"Ống D{boredPileDetailModel_0.UltrasonicTubeDiameterMm:0.0}x1.8";
								string string_6 = $"Ống siêu âm Ø{boredPileDetailModel_0.UltrasonicTubeDiameterMm:0.0}x1.8mm (Ống {num44 + 1}/{ultrasonicTubeCount}, L={value4:0}mm) - Cọc {boredPileDetailModel_0.HostMark}";
								if (fHuCgNu85jx(document_0, element_0, xyz_2, num42, double_12, num36, string_4, string_5, string_6) != null)
								{
									num31++;
								}
							}
						}
					}
					int num46 = 0;
					if (boredPileDetailModel_0.HasUltrasonicTubes && boredPileDetailModel_0.HasTubeRetainingBars && boredPileDetailModel_0.StiffenerRingSpacingMm > 0.0)
					{
						RebarBarType rebarBarType5 = ViFCgw3JHnI(document_0, boredPileDetailModel_0.TubeRetainingBarDiameterMm);
						if (rebarBarType5 != null)
						{
							double val6 = num4 / 2.0 - num5 - num7 - num8;
							double num47 = Math.Max(30.0, val6);
							double num48 = UnitUtils.ConvertToInternalUnits(Math.Max(20.0, num47 - boredPileDetailModel_0.StiffenerRingDiameterMm), UnitTypeId.Millimeters);
							double double_13 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.TubeRetainingBarDiameterMm / 2.0, UnitTypeId.Millimeters);
							double double_14 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.TubeRetainingBarWeldLengthMm, UnitTypeId.Millimeters);
							List<(double, double, double, string)> list = new List<(double, double, double, string)>();
							if (boredPileDetailModel_0.HasTipTube && boredPileDetailModel_0.TipTubeCount > 0)
							{
								double num49 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.TipTubeDiameterMm / 2.0, UnitTypeId.Millimeters);
								double item6 = Math.Max(0.1, num48 - num49);
								list.Add((-Math.PI / 2.0, num49, item6, "OngMui"));
							}
							if (boredPileDetailModel_0.UltrasonicTubeCount > 0)
							{
								double num50 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.UltrasonicTubeDiameterMm / 2.0, UnitTypeId.Millimeters);
								double item7 = Math.Max(0.1, num48 - num50);
								int ultrasonicTubeCount2 = boredPileDetailModel_0.UltrasonicTubeCount;
								for (int num51 = 0; num51 < ultrasonicTubeCount2; num51++)
								{
									double item8 = ((!boredPileDetailModel_0.HasTipTube) ? ((double)num51 * Math.PI * 2.0 / (double)ultrasonicTubeCount2 - Math.PI / 2.0) : (-Math.PI / 2.0 + (double)(num51 + 1) * (Math.PI * 2.0 / (double)(ultrasonicTubeCount2 + 1))));
									list.Add((item8, num50, item7, $"Ong{num51 + 1}"));
								}
							}
							double stiffenerRingSpacingMm2 = boredPileDetailModel_0.StiffenerRingSpacingMm;
							for (double num52 = stiffenerRingSpacingMm2; num52 < num6; num52 += stiffenerRingSpacingMm2)
							{
								double double_15 = item2 - UnitUtils.ConvertToInternalUnits(num52, UnitTypeId.Millimeters);
								foreach (var item10 in list)
								{
									try
									{
										Rebar rebar7 = jXBCgjRTCWs(document_0, element_0, rebarBarType5, item, double_15, num48, item10.Item1, item10.Item2, item10.Item3, double_13, double_14, boredPileDetailModel_0.TubeRetainingBarDiameterMm, num52, item10.Item4, boredPileDetailModel_0.HostMark);
										if (rebar7 != null)
										{
											sqpCgGGPdwe(document_0, rebar7);
											num46++;
										}
									}
									catch (Exception exception_6)
									{
										afoCg6vp8iS($"Loi tao thanh giu ong {item10.Item4} tai Z={num52}", exception_6);
									}
								}
							}
						}
					}
					int num53 = 0;
					if (boredPileDetailModel_0.HasConcreteSpacers && boredPileDetailModel_0.SpacerSpacingMm > 0.0)
					{
						double double_16 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.ConcreteSpacerDiameterMm / 2.0, UnitTypeId.Millimeters);
						double double_17 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.ConcreteSpacerHoleDiameterMm / 2.0, UnitTypeId.Millimeters);
						double double_18 = UnitUtils.ConvertToInternalUnits(boredPileDetailModel_0.ConcreteSpacerThicknessMm, UnitTypeId.Millimeters);
						double val7 = num4 / 2.0 - num5 - num7 / 2.0;
						double num54 = UnitUtils.ConvertToInternalUnits(Math.Max(30.0, val7), UnitTypeId.Millimeters);
						int num55 = Math.Max(1, boredPileDetailModel_0.ConcreteSpacerCountPerLevel);
						double spacerSpacingMm = boredPileDetailModel_0.SpacerSpacingMm;
						double bEkRjCD7fyJ = spacerSpacingMm;
						while (!(bEkRjCD7fyJ >= num6))
						{
							BoredPileSpiralZone? boredPileSpiralZone = boredPileDetailModel_0.SpiralZones.FirstOrDefault((BoredPileSpiralZone boredPileSpiralZone2) => !(bEkRjCD7fyJ < boredPileSpiralZone2.StartMm) && bEkRjCD7fyJ <= boredPileSpiralZone2.EndMm);
							if (boredPileSpiralZone != null)
							{
								if (boredPileSpiralZone != null)
								{
									goto IL_14e5;
								}
							}
							else
							{
								boredPileSpiralZone = boredPileDetailModel_0.SpiralZones.FirstOrDefault();
								if (boredPileSpiralZone != null)
								{
									goto IL_14e5;
								}
							}
							double value5 = 150.0;
							goto IL_14ea;
							IL_14ea:
							double num56 = UnitUtils.ConvertToInternalUnits(value5, UnitTypeId.Millimeters);
							double num57 = item2 - UnitUtils.ConvertToInternalUnits(bEkRjCD7fyJ, UnitTypeId.Millimeters);
							for (int num58 = 0; num58 < num55; num58++)
							{
								double num59 = (double)num58 * (Math.PI * 2.0 / (double)num55);
								double num60 = (double)num58 / (double)num55;
								double z6 = num57 + num60 * num56;
								XYZ xyz_3 = new XYZ(Math.Cos(num59), Math.Sin(num59), 0.0);
								double z7 = ((Math.PI * 2.0 * num54 <= 0.0) ? 0.0 : (num56 / (Math.PI * 2.0 * num54)));
								XYZ xyz_4 = new XYZ(0.0 - Math.Sin(num59), Math.Cos(num59), z7).Normalize();
								XYZ xyz_5 = new XYZ(item.X + num54 * Math.Cos(num59), item.Y + num54 * Math.Sin(num59), z6);
								string string_7 = $"ConKeBeTong_Z{bEkRjCD7fyJ:0}_{num58 + 1}";
								string string_8 = $"CK Ø{boredPileDetailModel_0.ConcreteSpacerDiameterMm:0}x{boredPileDetailModel_0.ConcreteSpacerThicknessMm:0}";
								string string_9 = $"Con kê bê tông bánh xe Ø{boredPileDetailModel_0.ConcreteSpacerDiameterMm:0}mm (lỗ xỏ Ø{boredPileDetailModel_0.ConcreteSpacerHoleDiameterMm:0}mm, dày {boredPileDetailModel_0.ConcreteSpacerThicknessMm:0}mm) - Cọc {boredPileDetailModel_0.HostMark}";
								if (IexCgcAs7jH(document_0, element_0, xyz_5, double_16, double_17, double_18, xyz_4, xyz_3, string_7, string_8, string_9) != null)
								{
									num53++;
								}
							}
							bEkRjCD7fyJ += spacerSpacingMm;
							continue;
							IL_14e5:
							value5 = boredPileSpiralZone.SpacingMm;
							goto IL_14ea;
						}
					}
					return (num, num2, num3, num24, num31, num53, num46);
				}
				throw new ArgumentNullException("hostElement");
			}
			throw new ArgumentNullException("model");
		}
		throw new ArgumentNullException("doc");
	}

	private static Rebar jXBCgjRTCWs(object object_1, object object_2, object object_3, XYZ xyz_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, string string_0, object object_4)
	{
		double num = Math.Cos(double_2);
		double num2 = Math.Sin(double_2);
		XYZ xYZ = new XYZ(num, num2, 0.0);
		XYZ xYZ2 = new XYZ(0.0 - num2, num, 0.0);
		XYZ xYZ3 = new XYZ(xyz_0.X + double_4 * num, xyz_0.Y + double_4 * num2, double_0);
		double num3 = double_3 + double_5;
		double num4 = 1.309;
		XYZ xYZ4 = xYZ3 - num3 * Math.Cos(num4) * xYZ - num3 * Math.Sin(num4) * xYZ2;
		XYZ xYZ5 = xYZ3 - num3 * xYZ;
		XYZ xYZ6 = xYZ3 - num3 * Math.Cos(num4) * xYZ + num3 * Math.Sin(num4) * xYZ2;
		double num5 = Math.Max(0.1, double_1 - double_5);
		double num6 = (double_3 + 2.0 * double_5 + 0.015) / num5;
		double num7 = Math.Max(0.05, double_6 / num5);
		double num8 = double_2 - num6;
		XYZ xYZ7 = new XYZ(xyz_0.X + num5 * Math.Cos(num8), xyz_0.Y + num5 * Math.Sin(num8), double_0);
		double num9 = double_2 + num6;
		XYZ xYZ8 = new XYZ(xyz_0.X + num5 * Math.Cos(num9), xyz_0.Y + num5 * Math.Sin(num9), double_0);
		double num10 = num8 - num7;
		XYZ xYZ9 = new XYZ(xyz_0.X + num5 * Math.Cos(num10), xyz_0.Y + num5 * Math.Sin(num10), double_0);
		double num11 = num8 - num7 / 2.0;
		XYZ pointOnArc = new XYZ(xyz_0.X + num5 * Math.Cos(num11), xyz_0.Y + num5 * Math.Sin(num11), double_0);
		double num12 = num9 + num7;
		XYZ xYZ10 = new XYZ(xyz_0.X + num5 * Math.Cos(num12), xyz_0.Y + num5 * Math.Sin(num12), double_0);
		double num13 = num9 + num7 / 2.0;
		XYZ pointOnArc2 = new XYZ(xyz_0.X + num5 * Math.Cos(num13), xyz_0.Y + num5 * Math.Sin(num13), double_0);
		Rebar rebar = null;
		try
		{
			IList<Curve> singleBarCurves = new List<Curve>
			{
				Arc.Create(xYZ9, xYZ7, pointOnArc),
				Line.CreateBound(xYZ7, xYZ4),
				Arc.Create(xYZ4, xYZ6, xYZ5),
				Line.CreateBound(xYZ6, xYZ8),
				Arc.Create(xYZ8, xYZ10, pointOnArc2)
			};
			rebar = RebarApiCompat.CreateFreeForm(object_1, object_3, object_2, singleBarCurves);
		}
		catch (Exception exception_)
		{
			afoCg6vp8iS("CreateFreeForm error for tube retaining bar, trying CreateFromCurves fallback", exception_);
		}
		if (rebar == null)
		{
			try
			{
				List<XYZ> list = new List<XYZ> { xYZ9, xYZ7, xYZ4, xYZ5, xYZ6, xYZ8, xYZ10 };
				IList<Curve> list2 = new List<Curve>();
				for (int i = 0; i < list.Count - 1; i++)
				{
					if (!(list[i].DistanceTo(list[i + 1]) <= 0.005))
					{
						list2.Add(Line.CreateBound(list[i], list[i + 1]));
					}
				}
				rebar = RebarApiCompat.CreateFromCurves(object_1, RebarStyle.Standard, object_3, null, null, object_2, XYZ.BasisZ, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			}
			catch (Exception exception_2)
			{
				afoCg6vp8iS("CreateFromCurves fallback error for tube retaining bar", exception_2);
			}
		}
		if (rebar != null)
		{
			((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set($"ThanhGiuOng_Z{double_8:0}_{string_0}");
			((Element)rebar).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.Set("5a");
			rebar.LookupParameter("Schedule Mark")?.Set("5a");
		}
		return rebar;
	}

	private static DirectShape fHuCgNu85jx(Document document_0, object object_1, XYZ xyz_0, double double_0, double double_1, double double_2, string string_0, string string_1 = null, string string_2 = null)
	{
		try
		{
			double radius = Math.Max(0.005, double_0 - double_1);
			CurveLoop curveLoop = new CurveLoop();
			curveLoop.Append(Arc.Create(xyz_0, double_0, 0.0, Math.PI, XYZ.BasisX, XYZ.BasisY));
			curveLoop.Append(Arc.Create(xyz_0, double_0, Math.PI, Math.PI * 2.0, XYZ.BasisX, XYZ.BasisY));
			CurveLoop curveLoop2 = new CurveLoop();
			curveLoop2.Append(Arc.Create(xyz_0, radius, 0.0, Math.PI, XYZ.BasisX, XYZ.BasisY));
			curveLoop2.Append(Arc.Create(xyz_0, radius, Math.PI, Math.PI * 2.0, XYZ.BasisX, XYZ.BasisY));
			curveLoop2 = CurveLoop.CreateViaCopy(curveLoop2);
			curveLoop2.Flip();
			Solid solid = null;
			try
			{
				solid = GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { curveLoop, curveLoop2 }, -XYZ.BasisZ, double_2);
			}
			catch
			{
				solid = GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { curveLoop }, -XYZ.BasisZ, double_2);
			}
			if (solid != null)
			{
				DirectShape directShape = DirectShape.CreateElement(document_0, new ElementId(BuiltInCategory.OST_GenericModel));
				directShape.SetShape(new List<GeometryObject> { solid });
				directShape.Name = string_0;
				egrCgTVPqYr(directShape, string_1, string_2 ?? string_0);
				return directShape;
			}
		}
		catch (Exception exception_)
		{
			afoCg6vp8iS("Loi tao DirectShape " + string_0, exception_);
		}
		return null;
	}

	private static DirectShape IexCgcAs7jH(Document document_0, object object_1, XYZ xyz_0, double double_0, double double_1, double double_2, XYZ xyz_1, XYZ xyz_2, string string_0, string string_1 = null, string string_2 = null)
	{
		try
		{
			XYZ xYZ = xyz_1.Normalize();
			XYZ xYZ2 = xyz_2.Normalize();
			XYZ yAxis = xYZ.CrossProduct(xYZ2).Normalize();
			XYZ center = xyz_0 - xYZ * (double_2 / 2.0);
			CurveLoop curveLoop = new CurveLoop();
			curveLoop.Append(Arc.Create(center, double_0, 0.0, Math.PI, xYZ2, yAxis));
			curveLoop.Append(Arc.Create(center, double_0, Math.PI, Math.PI * 2.0, xYZ2, yAxis));
			CurveLoop curveLoop2 = new CurveLoop();
			curveLoop2.Append(Arc.Create(center, double_1, 0.0, Math.PI, xYZ2, yAxis));
			curveLoop2.Append(Arc.Create(center, double_1, Math.PI, Math.PI * 2.0, xYZ2, yAxis));
			curveLoop2 = CurveLoop.CreateViaCopy(curveLoop2);
			curveLoop2.Flip();
			Solid solid = null;
			try
			{
				solid = GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { curveLoop, curveLoop2 }, xYZ, double_2);
			}
			catch
			{
				solid = GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { curveLoop }, xYZ, double_2);
			}
			if (solid != null)
			{
				DirectShape directShape = DirectShape.CreateElement(document_0, new ElementId(BuiltInCategory.OST_GenericModel));
				directShape.SetShape(new List<GeometryObject> { solid });
				directShape.Name = string_0;
				egrCgTVPqYr(directShape, string_1, string_2 ?? string_0);
				return directShape;
			}
		}
		catch (Exception exception_)
		{
			afoCg6vp8iS("Loi tao Con Ke " + string_0, exception_);
		}
		return null;
	}

	private static void egrCgTVPqYr(Element element_0, string string_0, string string_1)
	{
		if (element_0 == null)
		{
			return;
		}
		try
		{
			if (!string.IsNullOrEmpty(string_0))
			{
				element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.Set(string_0);
				element_0.LookupParameter("HT_MARK")?.Set(string_0);
			}
			if (!string.IsNullOrEmpty(string_1))
			{
				element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_1);
				element_0.LookupParameter("HT_COMMENTS")?.Set(string_1);
			}
		}
		catch
		{
		}
	}

	private static Rebar dipCg3q9tCP(Document document_0, object object_1, object object_2, XYZ xyz_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, string string_0, object object_3)
	{
		double num = Math.Max(double_3, double_4);
		double num2 = Math.Min(double_3, double_4);
		double num3 = num - num2;
		if (num3 > 0.01)
		{
			XYZ center = new XYZ(xyz_0.X, xyz_0.Y, num);
			Rebar rebar = null;
			Curve item = Arc.Create(center, double_0, 0.0, Math.PI, XYZ.BasisX, XYZ.BasisY);
			Curve item2 = Arc.Create(center, double_0, Math.PI, Math.PI * 2.0, XYZ.BasisX, XYZ.BasisY);
			IList<Curve> curves = new List<Curve> { item, item2 };
			try
			{
				rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.StirrupTie, object_1, null, null, object_2, -XYZ.BasisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			}
			catch
			{
			}
			if (rebar == null)
			{
				try
				{
					rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, object_1, null, null, object_2, -XYZ.BasisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				}
				catch
				{
				}
			}
			if (rebar != null)
			{
				xm2CgJkETpK(document_0, rebar, xyz_0);
				QqvCgPSXtEb(rebar, double_1, double_2);
				xm2CgJkETpK(document_0, rebar, xyz_0);
				try
				{
					using RebarShapeDrivenAccessor rebarShapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
					if (rebarShapeDrivenAccessor != null && num3 > double_5 * 0.5)
					{
						rebarShapeDrivenAccessor.SetLayoutAsMaximumSpacing(double_5, num3, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
				}
				catch
				{
				}
				if (!string.IsNullOrEmpty(string_0))
				{
					try
					{
						((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_0);
					}
					catch
					{
					}
				}
			}
			return rebar;
		}
		return null;
	}

	private static Rebar NhECgZuwPPK(Document document_0, RebarBarType rebarBarType_0, Element element_0, XYZ xyz_0, double double_0, double double_1, double double_2, double double_3, string string_0, RebarShape rebarShape_0)
	{
		XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, double_3);
		Rebar rebar = null;
		Curve item = Arc.Create(xYZ, double_0, 0.0, Math.PI, XYZ.BasisX, XYZ.BasisY);
		Curve item2 = Arc.Create(xYZ, double_0, Math.PI, Math.PI * 2.0, XYZ.BasisX, XYZ.BasisY);
		IList<Curve> curves = new List<Curve> { item, item2 };
		try
		{
			rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.StirrupTie, rebarBarType_0, null, null, element_0, XYZ.BasisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
		}
		catch
		{
		}
		if (rebar == null)
		{
			try
			{
				rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.StirrupTie, rebarBarType_0, null, null, element_0, XYZ.BasisZ, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
			}
			catch
			{
			}
		}
		if (rebar == null)
		{
			try
			{
				rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType_0, null, null, element_0, XYZ.BasisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			}
			catch
			{
			}
		}
		if (rebar == null && rebarShape_0 != null)
		{
			try
			{
				rebar = Rebar.CreateFromRebarShape(document_0, rebarShape_0, rebarBarType_0, element_0, xYZ, XYZ.BasisX, XYZ.BasisY);
			}
			catch
			{
			}
		}
		if (rebar != null)
		{
			xm2CgJkETpK(document_0, rebar, xyz_0);
			QqvCgPSXtEb(rebar, double_1, double_2);
			xm2CgJkETpK(document_0, rebar, xyz_0);
			if (!string.IsNullOrEmpty(string_0))
			{
				try
				{
					((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_0);
				}
				catch
				{
				}
			}
		}
		return rebar;
	}

	private static void QqvCgPSXtEb(Element element_0, double double_0, double double_1)
	{
		if (element_0 == null)
		{
			return;
		}
		try
		{
			string[] array = new string[10] { "A", "D", "d", "O", "o", "Diameter", "Bar Diameter", "DuongKinh", "Outside Diameter", "Outer Diameter" };
			foreach (string name in array)
			{
				Parameter parameter = element_0.LookupParameter(name);
				if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
				{
					parameter.Set(double_1);
				}
			}
			array = new string[6] { "R", "r", "Radius", "BanKinh", "Outside Radius", "Outer Radius" };
			foreach (string name2 in array)
			{
				Parameter parameter2 = element_0.LookupParameter(name2);
				if (parameter2 != null && !parameter2.IsReadOnly && parameter2.StorageType == StorageType.Double)
				{
					parameter2.Set(double_0);
				}
			}
			foreach (Parameter parameter3 in element_0.Parameters)
			{
				if (parameter3 == null || parameter3.IsReadOnly || parameter3.StorageType != StorageType.Double)
				{
					continue;
				}
				Definition definition = parameter3.Definition;
				object obj;
				if (definition == null)
				{
					obj = null;
				}
				else
				{
					string name3 = definition.Name;
					if (name3 == null)
					{
						obj = null;
					}
					else
					{
						obj = name3.Trim();
						if (obj != null)
						{
							goto IL_0154;
						}
					}
				}
				obj = "";
				goto IL_0154;
				IL_0154:
				string text = (string)obj;
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (!text.Equals("A", StringComparison.OrdinalIgnoreCase) && !text.Equals("D", StringComparison.OrdinalIgnoreCase) && !text.Equals("O", StringComparison.OrdinalIgnoreCase) && !text.Equals("Diameter", StringComparison.OrdinalIgnoreCase))
				{
					if (text.Equals("R", StringComparison.OrdinalIgnoreCase) || text.Equals("Radius", StringComparison.OrdinalIgnoreCase))
					{
						parameter3.Set(double_0);
					}
				}
				else
				{
					parameter3.Set(double_1);
				}
			}
		}
		catch (Exception exception_)
		{
			afoCg6vp8iS("ApplyRingSizing error", exception_);
		}
	}

	private static void kKlCgRyNKQV(object object_1, int int_0 = 1, int int_1 = 1)
	{
		if (object_1 == null)
		{
			return;
		}
		try
		{
			using RebarShapeDrivenAccessor rebarShapeDrivenAccessor = ((Rebar)object_1).GetShapeDrivenAccessor();
			if (rebarShapeDrivenAccessor != null)
			{
				rebarShapeDrivenAccessor.BaseFinishingTurns = int_0;
				rebarShapeDrivenAccessor.TopFinishingTurns = int_1;
			}
		}
		catch
		{
		}
		try
		{
			Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.REBAR_SHAPE_SPIRAL_BASE_FINISHING_TURNS);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(int_0);
			}
		}
		catch
		{
		}
		try
		{
			Parameter parameter2 = ((Element)object_1).get_Parameter(BuiltInParameter.REBAR_SHAPE_SPIRAL_TOP_FINISHING_TURNS);
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(int_1);
			}
		}
		catch
		{
		}
		try
		{
			string[] array = new string[5] { "Base Finishing Turns", "BaseFinishingTurns", "Base Turns", "VongDauDay", "VongDay" };
			foreach (string name in array)
			{
				Parameter parameter3 = ((Element)object_1).LookupParameter(name);
				if (parameter3 == null || parameter3.IsReadOnly)
				{
					continue;
				}
				if (parameter3.StorageType != StorageType.Integer)
				{
					if (parameter3.StorageType == StorageType.Double)
					{
						parameter3.Set((double)int_0);
					}
				}
				else
				{
					parameter3.Set(int_0);
				}
			}
			array = new string[5] { "Top Finishing Turns", "TopFinishingTurns", "Top Turns", "VongDauDinh", "VongDinh" };
			foreach (string name2 in array)
			{
				Parameter parameter4 = ((Element)object_1).LookupParameter(name2);
				if (parameter4 == null || parameter4.IsReadOnly)
				{
					continue;
				}
				if (parameter4.StorageType != StorageType.Integer)
				{
					if (parameter4.StorageType == StorageType.Double)
					{
						parameter4.Set((double)int_1);
					}
				}
				else
				{
					parameter4.Set(int_1);
				}
			}
		}
		catch
		{
		}
	}

	private static void xm2CgJkETpK(Document document_0, object object_1, XYZ xyz_0)
	{
		if (object_1 == null || document_0 == null)
		{
			return;
		}
		try
		{
			IList<Curve> list = ((Rebar)object_1).GetShapeDrivenAccessor()?.ComputeDrivingCurves();
			if (list == null || list.Count <= 0)
			{
				return;
			}
			BoundingBoxXYZ boundingBoxXYZ = null;
			foreach (Curve item in list)
			{
				foreach (XYZ item2 in item.Tessellate())
				{
					if (boundingBoxXYZ == null)
					{
						boundingBoxXYZ = new BoundingBoxXYZ
						{
							Min = item2,
							Max = item2
						};
						continue;
					}
					double x = Math.Min(boundingBoxXYZ.Min.X, item2.X);
					double y = Math.Min(boundingBoxXYZ.Min.Y, item2.Y);
					double z = Math.Min(boundingBoxXYZ.Min.Z, item2.Z);
					double x2 = Math.Max(boundingBoxXYZ.Max.X, item2.X);
					double y2 = Math.Max(boundingBoxXYZ.Max.Y, item2.Y);
					double z2 = Math.Max(boundingBoxXYZ.Max.Z, item2.Z);
					boundingBoxXYZ.Min = new XYZ(x, y, z);
					boundingBoxXYZ.Max = new XYZ(x2, y2, z2);
				}
			}
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				XYZ xYZ2 = new XYZ(xyz_0.X - xYZ.X, xyz_0.Y - xYZ.Y, 0.0);
				if (xYZ2.GetLength() > 0.001)
				{
					ElementTransformUtils.MoveElement(document_0, ((Element)object_1).Id, xYZ2);
				}
			}
		}
		catch (Exception exception_)
		{
			afoCg6vp8iS("ReCenterRebarToTarget failed", exception_);
		}
	}

	private static bool fIDCgDfE3eG(object object_1)
	{
		if (object_1 != null)
		{
			try
			{
				using RebarShapeDefinition rebarShapeDefinition = ((RebarShape)object_1).GetRebarShapeDefinition();
				return rebarShapeDefinition is RebarShapeDefinitionByArc rebarShapeDefinitionByArc && rebarShapeDefinitionByArc.Type == RebarShapeDefinitionByArcType.Spiral;
			}
			catch
			{
				return ((Element)object_1).Name.IndexOf("Spiral", StringComparison.OrdinalIgnoreCase) >= 0 || ((Element)object_1).Name.IndexOf("Xoan", StringComparison.OrdinalIgnoreCase) >= 0 || ((Element)object_1).Name.IndexOf("M_SP", StringComparison.OrdinalIgnoreCase) >= 0;
			}
		}
		return false;
	}

	private static RebarShape dQPCgbn1bXn(Document document_0)
	{
		List<RebarShape> source = new FilteredElementCollector(document_0).OfClass(typeof(RebarShape)).Cast<RebarShape>().ToList();
		return source.FirstOrDefault(fIDCgDfE3eG) ?? source.FirstOrDefault((RebarShape x) => x.Name.IndexOf("Spiral", StringComparison.OrdinalIgnoreCase) >= 0 || x.Name.IndexOf("Xoan", StringComparison.OrdinalIgnoreCase) >= 0 || x.Name.IndexOf("M_SP", StringComparison.OrdinalIgnoreCase) >= 0 || x.Name.IndexOf("SP", StringComparison.OrdinalIgnoreCase) >= 0);
	}

	private static RebarShape IWqCgvaFFfR(Document document_0)
	{
		return new FilteredElementCollector(document_0).OfClass(typeof(RebarShape)).Cast<RebarShape>().ToList()
			.FirstOrDefault((RebarShape x) => x.Name.IndexOf("M_T3", StringComparison.OrdinalIgnoreCase) >= 0 || x.Name.IndexOf("Tron", StringComparison.OrdinalIgnoreCase) >= 0 || x.Name.IndexOf("Circle", StringComparison.OrdinalIgnoreCase) >= 0 || x.Name.StartsWith("O") || x.Name.IndexOf("Ring", StringComparison.OrdinalIgnoreCase) >= 0);
	}

	private static void qOlCgBM2fMw(Element element_0, double double_0, double double_1, double double_2 = 0.0, double double_3 = 0.0)
	{
		if (element_0 == null)
		{
			return;
		}
		try
		{
			string[] array = new string[11]
			{
				"A", "O", "o", "D", "d", "Diameter", "Bar Diameter", "Outside Diameter", "Outer Diameter", "DuongKinhNgoai",
				"DuongKinh"
			};
			foreach (string name in array)
			{
				Parameter parameter = element_0.LookupParameter(name);
				if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
				{
					parameter.Set(double_1);
				}
			}
			array = new string[4] { "R", "r", "Radius", "BanKinh" };
			foreach (string name2 in array)
			{
				Parameter parameter2 = element_0.LookupParameter(name2);
				if (parameter2 != null && !parameter2.IsReadOnly && parameter2.StorageType == StorageType.Double)
				{
					parameter2.Set(double_0);
				}
			}
			if (double_2 > 0.0)
			{
				array = new string[4] { "H", "h", "Height", "ChieuCao" };
				foreach (string name3 in array)
				{
					Parameter parameter3 = element_0.LookupParameter(name3);
					if (parameter3 != null && !parameter3.IsReadOnly && parameter3.StorageType == StorageType.Double)
					{
						parameter3.Set(double_2);
					}
				}
			}
			if (!(double_3 <= 0.0))
			{
				array = new string[5] { "K", "k", "Pitch", "Spacing", "Buoc" };
				foreach (string name4 in array)
				{
					Parameter parameter4 = element_0.LookupParameter(name4);
					if (parameter4 != null && !parameter4.IsReadOnly && parameter4.StorageType == StorageType.Double)
					{
						parameter4.Set(double_3);
					}
				}
			}
			foreach (Parameter parameter5 in element_0.Parameters)
			{
				if (parameter5 == null || parameter5.IsReadOnly || parameter5.StorageType != StorageType.Double)
				{
					continue;
				}
				Definition definition = parameter5.Definition;
				object obj;
				if (definition == null)
				{
					obj = null;
				}
				else
				{
					string name5 = definition.Name;
					if (name5 != null)
					{
						obj = name5.Trim();
						if (obj != null)
						{
							goto IL_017d;
						}
					}
					else
					{
						obj = null;
					}
				}
				obj = "";
				goto IL_017d;
				IL_017d:
				string text = (string)obj;
				if (!string.IsNullOrEmpty(text))
				{
					if (text.Equals("A", StringComparison.OrdinalIgnoreCase) || text.Equals("O", StringComparison.OrdinalIgnoreCase) || text.Equals("D", StringComparison.OrdinalIgnoreCase))
					{
						parameter5.Set(double_1);
					}
					else if (text.Equals("R", StringComparison.OrdinalIgnoreCase))
					{
						parameter5.Set(double_0);
					}
				}
			}
		}
		catch (Exception exception_)
		{
			afoCg6vp8iS("ApplySizing error", exception_);
		}
	}

	private static void sqpCgGGPdwe(Document document_0, Rebar rebar_0)
	{
		if (rebar_0 == null || document_0 == null)
		{
			return;
		}
		try
		{
			if (document_0.ActiveView != null)
			{
				rebar_0.SetUnobscuredInView(document_0.ActiveView, unobscured: true);
			}
		}
		catch
		{
		}
	}

	public static (XYZ, double, double, double, double, double) lNpCghnDdr3(Document document_0, Element element_0)
	{
		if (element_0 != null)
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			XYZ xYZ = null;
			double num4 = 0.0;
			double num5 = 0.0;
			bool flag = false;
			Element element = ((document_0 != null && element_0.GetTypeId() != null && element_0.GetTypeId() != ElementId.InvalidElementId) ? document_0.GetElement(element_0.GetTypeId()) : null);
			Element[] array = ((element != null) ? new Element[2] { element_0, element } : new Element[1] { element_0 });
			string[] array2 = new string[10] { "Diameter", "D", "d", "Duong kinh", "Đường kính", "DuongKinh", "Pile Diameter", "Duong kinh coc", "Đường kính cọc", "DuongKinhCoc" };
			string[] array3 = new string[7] { "Radius", "R", "r", "Ban kinh", "Bán kính", "BanKinh", "Pile Radius" };
			string[] array4 = new string[12]
			{
				"Depth", "Length", "L", "l", "Chieu dai", "Chiều dài", "ChieuDai", "Chieu sau", "Chiều sâu", "ChieuSau",
				"Pile Length", "Pile Depth"
			};
			Element[] array5 = array;
			foreach (Element element2 in array5)
			{
				string[] array6;
				if (num <= 0.0)
				{
					array6 = array2;
					foreach (string name in array6)
					{
						Parameter parameter = element2.LookupParameter(name);
						if (parameter != null && parameter.StorageType == StorageType.Double && parameter.AsDouble() > 0.001)
						{
							num = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
							break;
						}
					}
				}
				if (num <= 0.0)
				{
					array6 = array3;
					foreach (string name2 in array6)
					{
						Parameter parameter2 = element2.LookupParameter(name2);
						if (parameter2 != null && parameter2.StorageType == StorageType.Double && parameter2.AsDouble() > 0.001)
						{
							num = 2.0 * UnitUtils.ConvertFromInternalUnits(parameter2.AsDouble(), UnitTypeId.Millimeters);
							break;
						}
					}
				}
				if (num2 > 0.0)
				{
					continue;
				}
				array6 = array4;
				foreach (string name3 in array6)
				{
					Parameter parameter3 = element2.LookupParameter(name3);
					if (parameter3 != null && parameter3.StorageType == StorageType.Double && parameter3.AsDouble() > 0.001)
					{
						num2 = UnitUtils.ConvertFromInternalUnits(parameter3.AsDouble(), UnitTypeId.Millimeters);
						break;
					}
				}
			}
			Parameter parameter4 = element_0.get_Parameter(BuiltInParameter.CLEAR_COVER_OTHER) ?? element_0.get_Parameter(BuiltInParameter.CLEAR_COVER_TOP) ?? element_0.LookupParameter("Rebar Cover - Other Faces") ?? element_0.LookupParameter("Rebar Cover") ?? element_0.LookupParameter("Lop bao ve") ?? element_0.LookupParameter("Lớp bảo vệ");
			if (parameter4 != null)
			{
				if (parameter4.StorageType != StorageType.ElementId || !(parameter4.AsElementId() != ElementId.InvalidElementId) || document_0 == null)
				{
					if (parameter4.StorageType == StorageType.Double && parameter4.AsDouble() > 0.0)
					{
						num3 = UnitUtils.ConvertFromInternalUnits(parameter4.AsDouble(), UnitTypeId.Millimeters);
					}
				}
				else if (document_0.GetElement(parameter4.AsElementId()) is RebarCoverType rebarCoverType)
				{
					num3 = UnitUtils.ConvertFromInternalUnits(rebarCoverType.CoverDistance, UnitTypeId.Millimeters);
				}
			}
			try
			{
				Options options = new Options
				{
					DetailLevel = ViewDetailLevel.Fine,
					ComputeReferences = true
				};
				GeometryElement geometryElement = element_0.get_Geometry(options);
				if (geometryElement != null)
				{
					List<Solid> list = new List<Solid>();
					foreach (GeometryObject item in geometryElement)
					{
						if (!(item is Solid { Volume: >0.0001 } solid))
						{
							if (!(item is GeometryInstance geometryInstance))
							{
								continue;
							}
							GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
							if (!(instanceGeometry != null))
							{
								continue;
							}
							foreach (GeometryObject item2 in instanceGeometry)
							{
								if (item2 is Solid { Volume: >0.0001 } solid2)
								{
									list.Add(solid2);
								}
							}
						}
						else
						{
							list.Add(solid);
						}
					}
					Solid solid3 = list.OrderByDescending((Solid s) => s.Volume).FirstOrDefault();
					if (solid3 != null)
					{
						double num6 = 0.0;
						XYZ xYZ2 = null;
						foreach (Face face in solid3.Faces)
						{
							if (!(face is CylindricalFace cylindricalFace))
							{
								if (!(face is PlanarFace planarFace))
								{
									continue;
								}
								if (!planarFace.FaceNormal.IsAlmostEqualTo(XYZ.BasisZ))
								{
									if (planarFace.FaceNormal.IsAlmostEqualTo(-XYZ.BasisZ))
									{
										num5 = planarFace.Origin.Z;
										flag = true;
									}
									continue;
								}
								num4 = planarFace.Origin.Z;
								flag = true;
								foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
								{
									foreach (Edge item3 in edgeLoop)
									{
										if (item3.AsCurve() is Arc arc && arc.Radius > num6)
										{
											num6 = arc.Radius;
											xYZ2 = arc.Center;
										}
									}
								}
							}
							else
							{
								double num7 = cylindricalFace.get_Radius(0)?.GetLength() ?? 0.0;
								if (num7 > num6)
								{
									num6 = num7;
									xYZ2 = cylindricalFace.Origin;
								}
							}
						}
						if (!(num6 <= 0.01))
						{
							double num8 = 2.0 * UnitUtils.ConvertFromInternalUnits(num6, UnitTypeId.Millimeters);
							if (num <= 0.0)
							{
								num = num8;
							}
						}
						if (xYZ2 != null)
						{
							xYZ = new XYZ(xYZ2.X, xYZ2.Y, 0.0);
						}
					}
				}
			}
			catch
			{
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (xYZ == null)
			{
				if (element_0.Location is LocationPoint locationPoint)
				{
					xYZ = new XYZ(locationPoint.Point.X, locationPoint.Point.Y, 0.0);
				}
				else
				{
					xYZ = ((boundingBoxXYZ != null) ? new XYZ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0, (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0, 0.0) : XYZ.Zero);
				}
			}
			if (!flag && boundingBoxXYZ != null)
			{
				num4 = boundingBoxXYZ.Max.Z;
				num5 = boundingBoxXYZ.Min.Z;
			}
			if (!(num > 0.0) && boundingBoxXYZ != null)
			{
				double val = UnitUtils.ConvertFromInternalUnits(Math.Abs(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X), UnitTypeId.Millimeters);
				double val2 = UnitUtils.ConvertFromInternalUnits(Math.Abs(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y), UnitTypeId.Millimeters);
				num = Math.Min(val, val2);
			}
			if (!(num2 > 0.0))
			{
				num2 = UnitUtils.ConvertFromInternalUnits(Math.Abs(num4 - num5), UnitTypeId.Millimeters);
			}
			if (!(num3 > 0.0))
			{
				num3 = 70.0;
			}
			if (!(num > 0.0))
			{
				num = 1000.0;
			}
			if (num2 <= 0.0)
			{
				num2 = 40000.0;
			}
			return (xYZ, num4, num5, num, num2, num3);
		}
		return (XYZ.Zero, 0.0, 0.0, 1000.0, 40000.0, 70.0);
	}

	private static RebarBarType ViFCgw3JHnI(Document document_0, double double_0)
	{
		List<RebarBarType> source = new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		RebarBarType rebarBarType = source.FirstOrDefault((RebarBarType t) => Math.Abs(UnitUtils.ConvertFromInternalUnits(t.BarNominalDiameter, UnitTypeId.Millimeters) - double_0) < 0.5);
		if (rebarBarType != null)
		{
			return rebarBarType;
		}
		return source.OrderBy((RebarBarType t) => Math.Abs(UnitUtils.ConvertFromInternalUnits(t.BarNominalDiameter, UnitTypeId.Millimeters) - double_0)).FirstOrDefault();
	}

	private static RebarHookType D7uCgQ2Rvlw(Document document_0)
	{
		if (document_0 == null)
		{
			return null;
		}
		List<RebarHookType> source = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList();
		RebarHookType rebarHookType = source.FirstOrDefault((RebarHookType h) =>
		{
			try
			{
				return Math.Abs(h.HookAngle * 180.0 / Math.PI - 180.0) < 1.0;
			}
			catch
			{
				return false;
			}
		});
		if (rebarHookType == null)
		{
			rebarHookType = source.FirstOrDefault((RebarHookType h) => h.Name.IndexOf("180", StringComparison.OrdinalIgnoreCase) >= 0 || h.Name.IndexOf("Standard - 180", StringComparison.OrdinalIgnoreCase) >= 0);
			if (rebarHookType == null)
			{
				return source.FirstOrDefault();
			}
			return rebarHookType;
		}
		return rebarHookType;
	}

	private static void afoCg6vp8iS(object object_1, Exception exception_0 = null)
	{
	}

	internal static bool bIW44lwdBlAF3rmGI4UR()
	{
		return YgPDiCwdvL1C5kZ927nJ == null;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Features.Rebar.Beam;

namespace HtStructural.Addin.Features.Rebar.Foundation.CocVuong;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class SquarePileRebarHelper
{
	private static object EDPWnRQLcOoJjPSHmkSQ;

	public static (int, int, int, int, int) B9AigQeUkBT(Document document_0, SquarePileDetailModel squarePileDetailModel_0, Element element_0)
	{
		if (document_0 != null)
		{
			if (squarePileDetailModel_0 != null)
			{
				if (element_0 != null)
				{
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					(XYZ, XYZ, XYZ, double, double, double, double, double, double, double, bool) tuple = igZigrEqmWN(document_0, element_0);
					XYZ item = tuple.Item1;
					XYZ item2 = tuple.Item2;
					XYZ item3 = tuple.Item3;
					double item4 = tuple.Item4;
					double item5 = tuple.Item5;
					double num6 = Math.Max(1.0, item4 - item5);
					double num7 = UnitUtils.ConvertToInternalUnits(squarePileDetailModel_0.WidthMm, UnitTypeId.Millimeters);
					double num8 = UnitUtils.ConvertToInternalUnits(squarePileDetailModel_0.HeightMm, UnitTypeId.Millimeters);
					double num9 = UnitUtils.ConvertToInternalUnits(squarePileDetailModel_0.CoverMm, UnitTypeId.Millimeters);
					double num10 = squarePileDetailModel_0.StirrupZones.FirstOrDefault()?.DiameterMm ?? 6.0;
					double num11 = UnitUtils.ConvertToInternalUnits(num10, UnitTypeId.Millimeters);
					double num12 = UnitUtils.ConvertToInternalUnits(squarePileDetailModel_0.MainBarDiameterMm, UnitTypeId.Millimeters);
					RebarBarType rebarBarType = NF9igfltFv4(document_0, squarePileDetailModel_0.MainBarDiameterMm);
					RebarBarType rebarBarType2 = NF9igfltFv4(document_0, num10);
					RebarBarType rebarBarType3 = NF9igfltFv4(document_0, squarePileDetailModel_0.EndMeshBarDiameterMm);
					RebarBarType rebarBarType4 = NF9igfltFv4(document_0, squarePileDetailModel_0.CenterTipBarDiameterMm);
					RebarBarType rebarBarType5 = NF9igfltFv4(document_0, squarePileDetailModel_0.LiftingLugDiameterMm);
					RebarHookType rebarHookType = YP8ig2l7e6w(document_0, 135.0);
					double num13 = item4 - num9;
					double num14 = item5 + num9;
					double num15 = ((tuple.Item10 <= 50.0) ? squarePileDetailModel_0.TipLengthMm : tuple.Item10);
					if (!(num15 > 50.0))
					{
						num15 = 180.0;
					}
					double num16 = UnitUtils.ConvertToInternalUnits(num15, UnitTypeId.Millimeters);
					double num17 = item5 + num16;
					double num18 = item5 + num9;
					double num19 = UnitUtils.ConvertToInternalUnits(squarePileDetailModel_0.TopHookLengthMm, UnitTypeId.Millimeters);
					double val = num7 / 2.0 - num9 - num11 - num12 / 2.0;
					double val2 = num8 / 2.0 - num9 - num11 - num12 / 2.0;
					val = Math.Max(0.01, val);
					val2 = Math.Max(0.01, val2);
					double[] array = new double[4] { 1.0, -1.0, -1.0, 1.0 };
					double[] array2 = new double[4] { 1.0, 1.0, -1.0, -1.0 };
					double num20 = UnitUtils.ConvertToInternalUnits(55.0, UnitTypeId.Millimeters);
					double num21 = Math.Max(0.02, num20 / 2.0 - num11 - num12 / 2.0);
					double num22 = Math.Max(0.02, num20 / 2.0 - num11 - num12 / 2.0);
					for (int i = 0; i < 4; i++)
					{
						double num23 = array[i];
						double num24 = array2[i];
						XYZ xYZ = (item2 * num23 + item3 * num24).Normalize();
						XYZ norm = (item2 * (0.0 - num24) + item3 * num23).Normalize();
						XYZ xYZ2 = item2 * (num23 * val) + item3 * (num24 * val2);
						XYZ xYZ3 = item + xYZ2 + new XYZ(0.0, 0.0, num13);
						IList<Curve> list = new List<Curve>();
						if (squarePileDetailModel_0.IsTipSegment || tuple.Item11)
						{
							XYZ xYZ4 = item + xYZ2 + new XYZ(0.0, 0.0, num17);
							XYZ endpoint = item + item2 * (num23 * num21) + item3 * (num24 * num22) + new XYZ(0.0, 0.0, num18);
							if (squarePileDetailModel_0.HasTopHook90)
							{
								XYZ endpoint2 = xYZ3 - xYZ * num19;
								list.Add(Line.CreateBound(endpoint2, xYZ3));
							}
							list.Add(Line.CreateBound(xYZ3, xYZ4));
							list.Add(Line.CreateBound(xYZ4, endpoint));
						}
						else
						{
							XYZ xYZ5 = item + xYZ2 + new XYZ(0.0, 0.0, num14);
							if (squarePileDetailModel_0.HasTopHook90)
							{
								XYZ endpoint3 = xYZ3 - xYZ * num19;
								list.Add(Line.CreateBound(endpoint3, xYZ3));
							}
							list.Add(Line.CreateBound(xYZ3, xYZ5));
							if (squarePileDetailModel_0.HasTopHook90)
							{
								XYZ endpoint4 = xYZ5 - xYZ * num19;
								list.Add(Line.CreateBound(xYZ5, endpoint4));
							}
						}
						if (list.Count <= 0 || rebarBarType == null)
						{
							continue;
						}
						try
						{
							Rebar rebar = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
							if (rebar != null)
							{
								q0ligIbAwWt(document_0, rebar, "1", $"Thép chủ góc Ø{squarePileDetailModel_0.MainBarDiameterMm:0}");
								num++;
							}
						}
						catch
						{
						}
					}
					double val3 = num7 / 2.0 - num9 - num11 / 2.0;
					double val4 = num8 / 2.0 - num9 - num11 / 2.0;
					val3 = Math.Max(0.02, val3);
					val4 = Math.Max(0.02, val4);
					if (rebarBarType2 != null)
					{
						double num25 = ((squarePileDetailModel_0.HasTopEndMesh && squarePileDetailModel_0.EndMeshLayerCount > 0) ? ((double)squarePileDetailModel_0.EndMeshLayerCount * UnitUtils.ConvertToInternalUnits((squarePileDetailModel_0.EndMeshSpacingMm <= 10.0) ? 50.0 : squarePileDetailModel_0.EndMeshSpacingMm, UnitTypeId.Millimeters)) : 0.0);
						if (squarePileDetailModel_0.HasSteelPlates)
						{
							double val5 = UnitUtils.ConvertToInternalUnits((squarePileDetailModel_0.PlateLengthMm <= 0.0) ? 100.0 : squarePileDetailModel_0.PlateLengthMm, UnitTypeId.Millimeters);
							num25 = Math.Max(num25, val5);
						}
						double val6 = num13 - num25;
						double num26 = ((squarePileDetailModel_0.IsBodySegment && squarePileDetailModel_0.HasBottomEndMesh && squarePileDetailModel_0.EndMeshLayerCount > 0) ? ((double)squarePileDetailModel_0.EndMeshLayerCount * UnitUtils.ConvertToInternalUnits((squarePileDetailModel_0.EndMeshSpacingMm <= 10.0) ? 50.0 : squarePileDetailModel_0.EndMeshSpacingMm, UnitTypeId.Millimeters)) : 0.0);
						if (squarePileDetailModel_0.IsBodySegment && squarePileDetailModel_0.HasSteelPlates)
						{
							double val7 = UnitUtils.ConvertToInternalUnits((squarePileDetailModel_0.PlateLengthMm <= 0.0) ? 100.0 : squarePileDetailModel_0.PlateLengthMm, UnitTypeId.Millimeters);
							num26 = Math.Max(num26, val7);
						}
						double val8 = ((!squarePileDetailModel_0.IsTipSegment && !tuple.Item11) ? (num14 + num26) : num17);
						foreach (SquarePileStirrupZone stirrupZone in squarePileDetailModel_0.StirrupZones)
						{
							double val9 = num13 - UnitUtils.ConvertToInternalUnits(stirrupZone.StartMm, UnitTypeId.Millimeters);
							double val10 = num13 - UnitUtils.ConvertToInternalUnits(stirrupZone.EndMm, UnitTypeId.Millimeters);
							double spacing = Math.Max(UnitUtils.ConvertToInternalUnits(30.0, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(stirrupZone.SpacingMm, UnitTypeId.Millimeters));
							val9 = Math.Min(val6, Math.Max(val8, val9));
							val10 = Math.Min(val6, Math.Max(val8, val10));
							double num27 = Math.Abs(val9 - val10);
							if (num27 < 0.05)
							{
								continue;
							}
							XYZ xYZ6 = item + new XYZ(0.0, 0.0, val10);
							XYZ xYZ7 = xYZ6 - item2 * val3 + item3 * val4;
							XYZ xYZ8 = xYZ6 + item2 * val3 + item3 * val4;
							XYZ xYZ9 = xYZ6 + item2 * val3 - item3 * val4;
							XYZ xYZ10 = xYZ6 - item2 * val3 - item3 * val4;
							List<Curve> curves = new List<Curve>
							{
								Line.CreateBound(xYZ7, xYZ8),
								Line.CreateBound(xYZ8, xYZ9),
								Line.CreateBound(xYZ9, xYZ10),
								Line.CreateBound(xYZ10, xYZ7)
							};
							try
							{
								Rebar rebar2 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.StirrupTie, rebarBarType2, rebarHookType, rebarHookType, element_0, XYZ.BasisZ, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar2 != null)
								{
									try
									{
										rebar2.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(spacing, num27, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									}
									catch
									{
									}
									q0ligIbAwWt(document_0, rebar2, "2", $"Đai Ø{stirrupZone.DiameterMm:0}a{stirrupZone.SpacingMm:0}");
									num2++;
								}
							}
							catch
							{
							}
						}
					}
					if (squarePileDetailModel_0.IsTipSegment || tuple.Item11)
					{
						RebarBarType rebarBarType6 = NF9igfltFv4(document_0, (squarePileDetailModel_0.TipSpiralDiameterMm <= 0.0) ? 6.0 : squarePileDetailModel_0.TipSpiralDiameterMm);
						if (rebarBarType6 != null)
						{
							double num28 = Math.Abs(num17 - num18);
							if (num28 > 0.1)
							{
								double num29 = val3;
								double num30 = val4;
								double num31 = num21 + num12 / 2.0 + num11 / 2.0;
								double num32 = num22 + num12 / 2.0 + num11 / 2.0;
								int num33 = 20;
								double[] array3 = new double[4] { -1.0, 1.0, 1.0, -1.0 };
								double[] array4 = new double[4] { 1.0, 1.0, -1.0, -1.0 };
								List<Curve> list2 = new List<Curve>();
								XYZ xYZ11 = null;
								for (int j = 0; j <= num33; j++)
								{
									double num34 = (double)j / (double)num33;
									int num35 = j % 4;
									double num36 = num29 * (1.0 - num34) + num31 * num34;
									double num37 = num30 * (1.0 - num34) + num32 * num34;
									double z = num17 - num34 * num28;
									XYZ xYZ12 = item + item2 * (array3[num35] * num36) + item3 * (array4[num35] * num37) + new XYZ(0.0, 0.0, z);
									if (xYZ11 != null && xYZ11.DistanceTo(xYZ12) > 0.001)
									{
										list2.Add(Line.CreateBound(xYZ11, xYZ12));
									}
									xYZ11 = xYZ12;
								}
								if (list2.Count > 0)
								{
									try
									{
										Rebar rebar3 = RebarApiCompat.CreateFreeForm(document_0, rebarBarType6, element_0, list2);
										if (rebar3 != null)
										{
											q0ligIbAwWt(document_0, rebar3, "5", $"Đai xoắn mũi 4 cạnh Ø{squarePileDetailModel_0.TipSpiralDiameterMm:0}");
											num2++;
										}
									}
									catch
									{
										int num38 = 5;
										for (int k = 0; k <= num38; k++)
										{
											double num39 = (double)k / (double)num38;
											double num40 = num29 * (1.0 - num39) + num31 * num39;
											double num41 = num30 * (1.0 - num39) + num32 * num39;
											double z2 = num17 - num39 * num28;
											XYZ xYZ13 = item + new XYZ(0.0, 0.0, z2);
											XYZ xYZ14 = xYZ13 - item2 * num40 + item3 * num41;
											XYZ xYZ15 = xYZ13 + item2 * num40 + item3 * num41;
											XYZ xYZ16 = xYZ13 + item2 * num40 - item3 * num41;
											XYZ xYZ17 = xYZ13 - item2 * num40 - item3 * num41;
											List<Curve> curves2 = new List<Curve>
											{
												Line.CreateBound(xYZ14, xYZ15),
												Line.CreateBound(xYZ15, xYZ16),
												Line.CreateBound(xYZ16, xYZ17),
												Line.CreateBound(xYZ17, xYZ14)
											};
											try
											{
												Rebar rebar4 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.StirrupTie, rebarBarType6, null, null, element_0, XYZ.BasisZ, curves2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
												if (rebar4 != null)
												{
													q0ligIbAwWt(document_0, rebar4, "5", $"Đai xoắn mũi 4 cạnh Ø{squarePileDetailModel_0.TipSpiralDiameterMm:0}");
													num2++;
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
					}
					if (rebarBarType3 != null && squarePileDetailModel_0.HasTopEndMesh && squarePileDetailModel_0.EndMeshLayerCount > 0)
					{
						double num42 = num7 / 2.0 - num9 - num11;
						double num43 = num8 / 2.0 - num9 - num11;
						double num44 = UnitUtils.ConvertToInternalUnits((squarePileDetailModel_0.EndMeshSpacingMm <= 10.0) ? 50.0 : squarePileDetailModel_0.EndMeshSpacingMm, UnitTypeId.Millimeters);
						double num45 = UnitUtils.ConvertToInternalUnits((squarePileDetailModel_0.EndMeshGridSpacingMm <= 10.0) ? 50.0 : squarePileDetailModel_0.EndMeshGridSpacingMm, UnitTypeId.Millimeters);
						for (int l = 1; l <= squarePileDetailModel_0.EndMeshLayerCount; l++)
						{
							double z3 = num13 - (double)l * num44;
							XYZ xYZ18 = item + new XYZ(0.0, 0.0, z3);
							int num46 = Math.Max(2, (int)Math.Round(2.0 * num43 / num45));
							for (int m = 0; m <= num46; m++)
							{
								double num47 = 0.0 - num43 + (double)m * (2.0 * num43) / (double)num46;
								XYZ endpoint5 = xYZ18 - item2 * num42 + item3 * num47;
								XYZ endpoint6 = xYZ18 + item2 * num42 + item3 * num47;
								try
								{
									Rebar rebar5 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType3, null, null, element_0, XYZ.BasisZ, new List<Curve> { Line.CreateBound(endpoint5, endpoint6) }, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar5 != null)
									{
										q0ligIbAwWt(document_0, rebar5, "4", $"Lưới đầu cọc Lớp {l} (phương X)");
										num3++;
									}
								}
								catch
								{
								}
							}
							int num48 = Math.Max(2, (int)Math.Round(2.0 * num42 / num45));
							for (int n = 0; n <= num48; n++)
							{
								double num49 = 0.0 - num42 + (double)n * (2.0 * num42) / (double)num48;
								XYZ endpoint7 = xYZ18 + item2 * num49 - item3 * num43;
								XYZ endpoint8 = xYZ18 + item2 * num49 + item3 * num43;
								try
								{
									Rebar rebar6 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType3, null, null, element_0, XYZ.BasisZ, new List<Curve> { Line.CreateBound(endpoint7, endpoint8) }, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar6 != null)
									{
										q0ligIbAwWt(document_0, rebar6, "4", $"Lưới đầu cọc Lớp {l} (phương Y)");
										num3++;
									}
								}
								catch
								{
								}
							}
						}
					}
					if (rebarBarType3 != null && squarePileDetailModel_0.IsBodySegment && (squarePileDetailModel_0.HasBottomEndMesh || squarePileDetailModel_0.HasTopEndMesh) && squarePileDetailModel_0.EndMeshLayerCount > 0)
					{
						double num50 = num7 / 2.0 - num9 - num11;
						double num51 = num8 / 2.0 - num9 - num11;
						double num52 = UnitUtils.ConvertToInternalUnits((squarePileDetailModel_0.EndMeshSpacingMm <= 10.0) ? 50.0 : squarePileDetailModel_0.EndMeshSpacingMm, UnitTypeId.Millimeters);
						double num53 = UnitUtils.ConvertToInternalUnits((squarePileDetailModel_0.EndMeshGridSpacingMm <= 10.0) ? 50.0 : squarePileDetailModel_0.EndMeshGridSpacingMm, UnitTypeId.Millimeters);
						for (int num54 = 1; num54 <= squarePileDetailModel_0.EndMeshLayerCount; num54++)
						{
							double z4 = num14 + (double)num54 * num52;
							XYZ xYZ19 = item + new XYZ(0.0, 0.0, z4);
							int num55 = Math.Max(2, (int)Math.Round(2.0 * num51 / num53));
							for (int num56 = 0; num56 <= num55; num56++)
							{
								double num57 = 0.0 - num51 + (double)num56 * (2.0 * num51) / (double)num55;
								XYZ endpoint9 = xYZ19 - item2 * num50 + item3 * num57;
								XYZ endpoint10 = xYZ19 + item2 * num50 + item3 * num57;
								try
								{
									Rebar rebar7 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType3, null, null, element_0, XYZ.BasisZ, new List<Curve> { Line.CreateBound(endpoint9, endpoint10) }, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar7 != null)
									{
										q0ligIbAwWt(document_0, rebar7, "4", $"Lưới đuôi cọc Lớp {num54} (phương X)");
										num3++;
									}
								}
								catch
								{
								}
							}
							int num58 = Math.Max(2, (int)Math.Round(2.0 * num50 / num53));
							for (int num59 = 0; num59 <= num58; num59++)
							{
								double num60 = 0.0 - num50 + (double)num59 * (2.0 * num50) / (double)num58;
								XYZ endpoint11 = xYZ19 + item2 * num60 - item3 * num51;
								XYZ endpoint12 = xYZ19 + item2 * num60 + item3 * num51;
								try
								{
									Rebar rebar8 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType3, null, null, element_0, XYZ.BasisZ, new List<Curve> { Line.CreateBound(endpoint11, endpoint12) }, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar8 != null)
									{
										q0ligIbAwWt(document_0, rebar8, "4", $"Lưới đuôi cọc Lớp {num54} (phương Y)");
										num3++;
									}
								}
								catch
								{
								}
							}
						}
					}
					if ((squarePileDetailModel_0.IsTipSegment || tuple.Item11) && squarePileDetailModel_0.HasCenterTipBar && rebarBarType4 != null)
					{
						double num61 = UnitUtils.ConvertToInternalUnits(squarePileDetailModel_0.CenterTipBarLengthMm, UnitTypeId.Millimeters);
						double num62 = UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters);
						XYZ endpoint13 = item + new XYZ(0.0, 0.0, item5 - num62);
						XYZ endpoint14 = item + new XYZ(0.0, 0.0, item5 - num62 + num61);
						try
						{
							Rebar rebar9 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType4, null, null, element_0, item2, new List<Curve> { Line.CreateBound(endpoint14, endpoint13) }, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
							if (rebar9 != null)
							{
								q0ligIbAwWt(document_0, rebar9, "6", $"Thép mũi tim Ø{squarePileDetailModel_0.CenterTipBarDiameterMm:0}");
								num4++;
							}
						}
						catch
						{
						}
					}
					if (squarePileDetailModel_0.HasLiftingLugs && rebarBarType5 != null)
					{
						double num63 = ((squarePileDetailModel_0.LiftingLugLocationRatio <= 0.05) ? 0.207 : squarePileDetailModel_0.LiftingLugLocationRatio);
						double num64 = num6 * num63;
						double num65 = UnitUtils.ConvertToInternalUnits((squarePileDetailModel_0.LiftingLugProtrusionHeightMm <= 0.0) ? 70.0 : squarePileDetailModel_0.LiftingLugProtrusionHeightMm, UnitTypeId.Millimeters);
						double z5 = UnitUtils.ConvertToInternalUnits((squarePileDetailModel_0.LiftingLugLegExtensionMm <= 0.0) ? 100.0 : squarePileDetailModel_0.LiftingLugLegExtensionMm, UnitTypeId.Millimeters);
						double num66 = UnitUtils.ConvertToInternalUnits(25.0, UnitTypeId.Millimeters);
						double num68;
						double num67 = 0.0 - (num68 = num8 / 2.0) + num9;
						double num69 = num68 + num65 - num66;
						double[] array5 = new double[2]
						{
							item4 - num64,
							item5 + num64
						};
						foreach (double z6 in array5)
						{
							XYZ xYZ20 = item + new XYZ(0.0, 0.0, z6);
							XYZ endpoint15 = xYZ20 + item3 * num67 + new XYZ(0.0, 0.0, z5);
							XYZ xYZ21 = xYZ20 + item3 * num67 + new XYZ(0.0, 0.0, num66);
							XYZ xYZ22 = xYZ20 + item3 * num69 + new XYZ(0.0, 0.0, num66);
							XYZ pointOnArc = xYZ20 + item3 * (num68 + num65) + new XYZ(0.0, 0.0, 0.0);
							XYZ xYZ23 = xYZ20 + item3 * num69 - new XYZ(0.0, 0.0, num66);
							XYZ xYZ24 = xYZ20 + item3 * num67 - new XYZ(0.0, 0.0, num66);
							XYZ endpoint16 = xYZ20 + item3 * num67 - new XYZ(0.0, 0.0, z5);
							List<Curve> curves3 = new List<Curve>
							{
								Line.CreateBound(endpoint15, xYZ21),
								Line.CreateBound(xYZ21, xYZ22),
								Arc.Create(xYZ22, xYZ23, pointOnArc),
								Line.CreateBound(xYZ23, xYZ24),
								Line.CreateBound(xYZ24, endpoint16)
							};
							try
							{
								Rebar rebar10 = RebarApiCompat.CreateFromCurves(document_0, RebarStyle.Standard, rebarBarType5, null, null, element_0, item2, curves3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar10 != null)
								{
									q0ligIbAwWt(document_0, rebar10, "3", $"Móc cẩu Ø{squarePileDetailModel_0.LiftingLugDiameterMm:0}");
									num5++;
								}
							}
							catch
							{
							}
						}
					}
					if (squarePileDetailModel_0.HasSteelPlates)
					{
						double num71 = UnitUtils.ConvertToInternalUnits((squarePileDetailModel_0.EndMeshSpacingMm <= 10.0) ? 50.0 : squarePileDetailModel_0.EndMeshSpacingMm, UnitTypeId.Millimeters);
						double num72 = (double)((squarePileDetailModel_0.EndMeshLayerCount <= 0) ? 4 : squarePileDetailModel_0.EndMeshLayerCount) * num71;
						double num73 = UnitUtils.ConvertToInternalUnits((squarePileDetailModel_0.PlateThicknessMm <= 0.0) ? 6.0 : squarePileDetailModel_0.PlateThicknessMm, UnitTypeId.Millimeters);
						double num74 = num7 / 2.0 - num9;
						double num75 = num8 / 2.0 - num9;
						double num76 = num74 + num73;
						List<(double, double)> list3 = new List<(double, double)>();
						list3.Add((num13, num13 - num72));
						if (squarePileDetailModel_0.IsBodySegment)
						{
							list3.Add((num14 + num72, num14));
						}
						foreach (var item7 in list3)
						{
							double item6 = item7.Item2;
							List<GeometryObject> list4 = new List<GeometryObject>();
							Solid solid = Qvcig6gSn03(item - item2 * num76 + item3 * num75 + new XYZ(0.0, 0.0, item6), item2, item3, XYZ.BasisZ, 2.0 * num76, num73, num72);
							if (solid != null)
							{
								list4.Add(solid);
							}
							Solid solid2 = Qvcig6gSn03(item - item2 * num76 - item3 * (num75 + num73) + new XYZ(0.0, 0.0, item6), item2, item3, XYZ.BasisZ, 2.0 * num76, num73, num72);
							if (solid2 != null)
							{
								list4.Add(solid2);
							}
							Solid solid3 = Qvcig6gSn03(item + item2 * num74 - item3 * num75 + new XYZ(0.0, 0.0, item6), item2, item3, XYZ.BasisZ, num73, 2.0 * num75, num72);
							if (solid3 != null)
							{
								list4.Add(solid3);
							}
							Solid solid4 = Qvcig6gSn03(item - item2 * (num74 + num73) - item3 * num75 + new XYZ(0.0, 0.0, item6), item2, item3, XYZ.BasisZ, num73, 2.0 * num75, num72);
							if (solid4 != null)
							{
								list4.Add(solid4);
							}
							if (list4.Count <= 0)
							{
								continue;
							}
							try
							{
								DirectShape directShape = DirectShape.CreateElement(document_0, new ElementId(BuiltInCategory.OST_StructConnections));
								directShape.SetShape(list4);
								directShape.Name = "Hộp bản mã cọc -154x100x6";
								Parameter parameter = ((Element)directShape).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
								if (parameter != null && !parameter.IsReadOnly)
								{
									parameter.Set("Hộp bản mã góc -154x100x6");
								}
								Parameter parameter2 = ((Element)directShape).get_Parameter(BuiltInParameter.DOOR_NUMBER);
								if (parameter2 != null && !parameter2.IsReadOnly)
								{
									parameter2.Set("7");
								}
								Parameter parameter3 = directShape.LookupParameter("HT_CATEGORY");
								if (parameter3 != null && !parameter3.IsReadOnly)
								{
									parameter3.Set("Thép cọc vuông");
								}
							}
							catch
							{
							}
						}
					}
					return (num, num2, num3, num4, num5);
				}
				throw new ArgumentNullException("hostElement");
			}
			throw new ArgumentNullException("model");
		}
		throw new ArgumentNullException("doc");
	}

	private static Solid Qvcig6gSn03(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_0, double double_1, double double_2)
	{
		try
		{
			XYZ xYZ = xyz_0 + xyz_1 * double_0;
			XYZ xYZ2 = xyz_0 + xyz_1 * double_0 + xyz_2 * double_1;
			XYZ xYZ3 = xyz_0 + xyz_2 * double_1;
			CurveLoop curveLoop = new CurveLoop();
			curveLoop.Append(Line.CreateBound(xyz_0, xYZ));
			curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
			curveLoop.Append(Line.CreateBound(xYZ2, xYZ3));
			curveLoop.Append(Line.CreateBound(xYZ3, xyz_0));
			return GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { curveLoop }, xyz_3, double_2);
		}
		catch
		{
			return null;
		}
	}

	public static (XYZ, XYZ, XYZ, double, double, double, double, double, double, double, bool) igZigrEqmWN(object object_1, Element element_0)
	{
		XYZ v7aROCBF3mT = XYZ.Zero;
		XYZ OZJROiRYU7u = XYZ.BasisX;
		XYZ OWrROejPlEJ = XYZ.BasisY;
		double num = 0.0;
		double num2 = -10.0;
		double item = 250.0;
		double item2 = 250.0;
		double item3 = 7000.0;
		double item4 = 25.0;
		double item5 = 0.0;
		bool item6 = true;
		if (element_0 != null)
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				v7aROCBF3mT = new XYZ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0, (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0, 0.0);
				num = boundingBoxXYZ.Max.Z;
				num2 = boundingBoxXYZ.Min.Z;
				double num3 = UnitUtils.ConvertFromInternalUnits(num - num2, UnitTypeId.Millimeters);
				if (num3 >= 500.0)
				{
					item3 = Math.Round(num3);
				}
			}
			if (element_0 is FamilyInstance familyInstance)
			{
				XYZ xYZ = (familyInstance.Location as LocationPoint)?.Point;
				if (xYZ != null)
				{
					v7aROCBF3mT = new XYZ(xYZ.X, xYZ.Y, 0.0);
				}
				OZJROiRYU7u = familyInstance.HandOrientation.Normalize();
				OWrROejPlEJ = familyInstance.FacingOrientation.Normalize();
				FamilySymbol symbol = familyInstance.Symbol;
				if (symbol != null)
				{
					double num4 = cP9ig03KMoc(symbol, "Diameter", "Đường kính", "d", "D", "D_coc", "Tiết diện", "Kích thước");
					if (!(num4 <= 100.0))
					{
						item = num4;
						item2 = num4;
					}
					double num5 = cP9ig03KMoc(symbol, "Radius", "Bán kính", "R");
					if (!(num5 <= 50.0))
					{
						item = num5 * 2.0;
						item2 = num5 * 2.0;
					}
					double num6 = cP9ig03KMoc(symbol, "b", "B", "Width", "Rộng", "b_coc", "B_coc", "Side");
					if (!(num6 <= 100.0))
					{
						item = num6;
					}
					double num7 = cP9ig03KMoc(symbol, "h", "H", "Height", "Dài", "h_coc", "H_coc");
					if (!(num7 <= 100.0))
					{
						item2 = num7;
					}
					double num8 = cP9ig03KMoc(symbol, "H_MuiCoc", "H_Mui", "TipLength", "L_Mui", "VatMui", "Chiều cao mũi");
					if (num8 > 50.0)
					{
						item5 = num8;
					}
				}
				double num9 = cP9ig03KMoc(familyInstance, "Diameter", "Đường kính", "d", "D", "Radius");
				if (num9 <= 100.0)
				{
					if (!(num9 <= 50.0))
					{
						item = num9 * 2.0;
						item2 = num9 * 2.0;
					}
				}
				else
				{
					item = num9;
					item2 = num9;
				}
				double num10 = cP9ig03KMoc(familyInstance, "H_MuiCoc", "H_Mui", "TipLength", "L_Mui", "VatMui");
				if (!(num10 <= 50.0))
				{
					item5 = num10;
				}
				Parameter parameter = familyInstance.LookupParameter("MuiCoc") ?? familyInstance.LookupParameter("Mui") ?? symbol?.LookupParameter("MuiCoc");
				if (parameter != null && parameter.StorageType == StorageType.Integer)
				{
					item6 = parameter.AsInteger() == 1;
				}
			}
			try
			{
				using Options options = new Options
				{
					DetailLevel = ViewDetailLevel.Fine,
					ComputeReferences = false
				};
				GeometryElement geometryElement = element_0.get_Geometry(options);
				if (geometryElement != null)
				{
					List<XYZ> list = new List<XYZ>();
					A6AigXN0pjJ(geometryElement, list);
					if (list.Count > 0)
					{
						num = list.Max((XYZ v) => v.Z);
						num2 = list.Min((XYZ v) => v.Z);
						double num11 = UnitUtils.ConvertFromInternalUnits(num - num2, UnitTypeId.Millimeters);
						if (!(num11 < 500.0))
						{
							item3 = Math.Round(num11);
						}
						double num12 = list.Min((XYZ v) => (v - v7aROCBF3mT).DotProduct(OZJROiRYU7u));
						double num13 = list.Max((XYZ v) => (v - v7aROCBF3mT).DotProduct(OZJROiRYU7u));
						double num14 = list.Min((XYZ v) => (v - v7aROCBF3mT).DotProduct(OWrROejPlEJ));
						double num15 = list.Max((XYZ v) => (v - v7aROCBF3mT).DotProduct(OWrROejPlEJ));
						double num16 = Math.Round(UnitUtils.ConvertFromInternalUnits(num13 - num12, UnitTypeId.Millimeters));
						double num17 = Math.Round(UnitUtils.ConvertFromInternalUnits(num15 - num14, UnitTypeId.Millimeters));
						if (!(num16 < 100.0))
						{
							item = num16;
						}
						if (num17 >= 100.0)
						{
							item2 = num17;
						}
					}
				}
			}
			catch
			{
			}
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.CLEAR_COVER_OTHER) ?? element_0.get_Parameter(BuiltInParameter.CLEAR_COVER_BOTTOM);
			if (parameter2 != null && parameter2.HasValue)
			{
				double num18 = UnitUtils.ConvertFromInternalUnits(parameter2.AsDouble(), UnitTypeId.Millimeters);
				if (num18 >= 10.0 && num18 <= 100.0)
				{
					item4 = Math.Round(num18);
				}
			}
			return (v7aROCBF3mT, OZJROiRYU7u, OWrROejPlEJ, num, num2, item, item2, item3, item4, item5, item6);
		}
		return (v7aROCBF3mT, OZJROiRYU7u, OWrROejPlEJ, num, num2, item, item2, item3, item4, item5, item6);
	}

	private static void A6AigXN0pjJ(object object_1, List<XYZ> list_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Solid { Volume: >0.0001 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					A6AigXN0pjJ(geometryInstance.GetInstanceGeometry(), list_0);
				}
				continue;
			}
			foreach (Edge edge in solid.Edges)
			{
				Curve curve = edge.AsCurve();
				if (curve != null)
				{
					list_0.Add(curve.GetEndPoint(0));
					list_0.Add(curve.GetEndPoint(1));
				}
			}
		}
	}

	private static double cP9ig03KMoc(Element element_0, params string[] names)
	{
		if (element_0 != null)
		{
			int num = 0;
			Parameter parameter;
			while (true)
			{
				if (num < names.Length)
				{
					string name = names[num];
					parameter = element_0.LookupParameter(name);
					if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
					{
						break;
					}
					num++;
					continue;
				}
				return 0.0;
			}
			return Math.Round(UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters));
		}
		return 0.0;
	}

	private static RebarHookType YP8ig2l7e6w(Document document_0, double double_0)
	{
		if (document_0 != null)
		{
			try
			{
				foreach (RebarHookType item in new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList())
				{
					if (!(Math.Abs(item.HookAngle * 180.0 / Math.PI - double_0) >= 1.0) || item.Name.Contains($"{double_0:0}"))
					{
						return item;
					}
				}
			}
			catch
			{
			}
			return null;
		}
		return null;
	}

	private static RebarBarType NF9igfltFv4(Document document_0, double double_0)
	{
		List<RebarBarType> list = new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		RebarBarType result = null;
		double num = double.MaxValue;
		foreach (RebarBarType item in list)
		{
			double num2 = Math.Abs(UnitUtils.ConvertFromInternalUnits(item.BarNominalDiameter, UnitTypeId.Millimeters) - double_0);
			if (num2 < num)
			{
				num = num2;
				result = item;
			}
		}
		return result;
	}

	private static void q0ligIbAwWt(Document document_0, object object_1, string string_0, string string_1)
	{
		if (object_1 == null || document_0 == null)
		{
			return;
		}
		try
		{
			if (document_0.ActiveView != null)
			{
				((Rebar)object_1).SetUnobscuredInView(document_0.ActiveView, true);
			}
			Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter != null && !parameter.IsReadOnly && !string.IsNullOrWhiteSpace(string_0))
			{
				parameter.Set(string_0);
			}
			Parameter parameter2 = ((Element)object_1).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter2 != null && !parameter2.IsReadOnly && !string.IsNullOrWhiteSpace(string_1))
			{
				parameter2.Set(string_1);
			}
			Parameter parameter3 = ((Element)object_1).LookupParameter("HT_MARK");
			if (parameter3 != null && !parameter3.IsReadOnly)
			{
				parameter3.Set(string_0);
			}
			Parameter parameter4 = ((Element)object_1).LookupParameter("HT_CATEGORY");
			if (parameter4 != null && !parameter4.IsReadOnly)
			{
				parameter4.Set("Thép cọc vuông");
			}
		}
		catch
		{
		}
	}

	internal static bool n7CtwhQLTKubnIWIYejv()
	{
		return EDPWnRQLcOoJjPSHmkSQ == null;
	}
}

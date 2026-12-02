using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

using Parameter = Autodesk.Revit.DB.Parameter;

public class ColumnDesignApplyHandler : IExternalEventHandler
{
	public enum ApplyAction
	{
		DrawText,
		PickPoints,
		UpdateColumnType,
		ClearDesign
	}

	private readonly TinhCotTCVNViewModel FAXmZD7sPKG;

	private readonly Document hJXmZbJAKJ4;

	[CompilerGenerated]
	private ApplyAction Ml0mZvGLHku;

	internal static object Yln9gU6bn1HHGLfhD17G;

	public ApplyAction CurrentAction
	{
		[CompilerGenerated]
		get
		{
			return Ml0mZvGLHku;
		}
		[CompilerGenerated]
		set
		{
			Ml0mZvGLHku = value;
		}
	}

	public ColumnDesignApplyHandler(TinhCotTCVNViewModel tinhCotTCVNViewModel_1, Document document_1)
	{
		FAXmZD7sPKG = tinhCotTCVNViewModel_1;
		hJXmZbJAKJ4 = document_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument == null || uIDocument.Document == null)
		{
			return;
		}
		Document document = uIDocument.Document;
		if (CurrentAction != ApplyAction.PickPoints)
		{
			if (CurrentAction != ApplyAction.ClearDesign)
			{
				if (CurrentAction == ApplyAction.UpdateColumnType)
				{
					IReadOnlyList<EtabsColumnForce> readOnlyList;
					if (FAXmZD7sPKG.AllForces != null && FAXmZD7sPKG.AllForces.Count > 0)
					{
						readOnlyList = FAXmZD7sPKG.AllForces;
					}
					else
					{
						IReadOnlyList<EtabsColumnForce> readOnlyList2 = FAXmZD7sPKG.ColumnForces.ToList();
						readOnlyList = readOnlyList2;
					}
					IReadOnlyList<EtabsColumnForce> readOnlyList3 = readOnlyList;
					using Transaction transaction = new Transaction(document, "Gán Thiết Kế Cột");
					transaction.Start();
					string[] array = new string[11]
					{
						"HT_Cot_ThepChu_B", "HT_Cot_ThepChu_H", "HT_Cot_ThepDai_Chinh", "HT_Cot_ThepDai_CT", "HT_Cot_NoiLuc_N", "HT_Cot_NoiLuc_Mx", "HT_Cot_NoiLuc_My", "HT_Cot_NoiLuc_Combo", "HT_Cot_HeSo_FS", "HT_Cot_HamLuong",
						"HT_Cot_Nhan_Etabs"
					};
					foreach (string string_ in array)
					{
						SharedParameterHelper.yxWnptTeJ3m(document, string_, BuiltInCategory.OST_StructuralColumns);
					}
					List<FamilyInstance> list = new FilteredElementCollector(document).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralColumns).Cast<FamilyInstance>()
						.ToList();
					double num = FAXmZD7sPKG.RotationAngle * Math.PI / 180.0;
					double num2 = Math.Cos(num);
					double num3 = Math.Sin(num);
					double num4 = ((FAXmZD7sPKG.RevitPt1 == null) ? 0.0 : UnitUtils.ConvertFromInternalUnits(FAXmZD7sPKG.RevitPt1.X, UnitTypeId.Meters));
					double num5 = ((FAXmZD7sPKG.RevitPt1 != null) ? UnitUtils.ConvertFromInternalUnits(FAXmZD7sPKG.RevitPt1.Y, UnitTypeId.Meters) : 0.0);
					double etabsPt1X = FAXmZD7sPKG.EtabsPt1X;
					double etabsPt1Y = FAXmZD7sPKG.EtabsPt1Y;
					int num6 = 0;
					HashSet<ElementId> hashSet = new HashSet<ElementId>();
					foreach (FamilyInstance item2 in list)
					{
						if (!(item2.Location is LocationPoint { Point: var point }))
						{
							continue;
						}
						double num7 = UnitUtils.ConvertFromInternalUnits(point.X, UnitTypeId.Meters);
						double num8 = UnitUtils.ConvertFromInternalUnits(point.Y, UnitTypeId.Meters);
						double num9 = num7 - num4;
						double num10 = num8 - num5;
						double num11 = num9 * num2 - num10 * num3 + etabsPt1X;
						double num12 = num9 * num3 + num10 * num2 + etabsPt1Y;
						double num13 = UnitUtils.ConvertFromInternalUnits(GOZmZ34fqVd(item2), UnitTypeId.Meters);
						double num14 = UnitUtils.ConvertFromInternalUnits(KKLmZZv2tZd(item2), UnitTypeId.Meters);
						EtabsColumnForce eDwvDOkbEJp = null;
						double num15 = double.MaxValue;
						foreach (EtabsColumnForce item3 in readOnlyList3)
						{
							double num16 = item3.ZBase + item3.Height / 2000.0;
							if (!(num16 < num13 - 0.2) && !(num16 > num14 + 0.2))
							{
								double num17 = num11 - item3.X;
								double num18 = num12 - item3.Y;
								double num19 = Math.Sqrt(num17 * num17 + num18 * num18);
								if (num19 < num15 && num19 < 0.3)
								{
									num15 = num19;
									eDwvDOkbEJp = item3;
								}
							}
						}
						if (eDwvDOkbEJp == null)
						{
							continue;
						}
						ColumnCheckResult columnCheckResult = (from r in FAXmZD7sPKG.AllCheckResults
							where r.Group == eDwvDOkbEJp.Group && r.Story == eDwvDOkbEJp.Story
							orderby r.FS
							select r).FirstOrDefault();
						if (columnCheckResult == null)
						{
							continue;
						}
						int nx = columnCheckResult.Nx;
						int ny = columnCheckResult.Ny;
						double num20 = 0.0;
						double num21 = 0.0;
						if (document.GetElement(item2.GetTypeId()) is ElementType elementType)
						{
							Parameter parameter = ((Element)elementType).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
							Parameter parameter2 = ((Element)elementType).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
							if (parameter != null && parameter.StorageType == StorageType.Double)
							{
								num20 = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
							}
							if (parameter2 != null && parameter2.StorageType == StorageType.Double)
							{
								num21 = UnitUtils.ConvertFromInternalUnits(parameter2.AsDouble(), UnitTypeId.Millimeters);
							}
							if (!(num20 > 0.0) || num21 <= 0.0)
							{
								foreach (Parameter parameter7 in elementType.Parameters)
								{
									if (parameter7.StorageType != StorageType.Double)
									{
										continue;
									}
									string text = parameter7.Definition.Name.ToLowerInvariant();
									if (!(num20 > 0.0))
									{
										switch (text)
										{
										case "b":
										case "width":
										case "rong":
										case "b be rong":
											num20 = UnitUtils.ConvertFromInternalUnits(parameter7.AsDouble(), UnitTypeId.Millimeters);
											break;
										}
									}
									if (num21 <= 0.0)
									{
										switch (text)
										{
										case "h":
										case "depth":
										case "sau":
										case "length":
										case "h chieu cao":
											num21 = UnitUtils.ConvertFromInternalUnits(parameter7.AsDouble(), UnitTypeId.Millimeters);
											break;
										}
									}
								}
							}
						}
						if (!(num20 > 0.0) || num21 <= 0.0)
						{
							foreach (Parameter parameter8 in item2.Parameters)
							{
								if (parameter8.StorageType != StorageType.Double)
								{
									continue;
								}
								string text2 = parameter8.Definition.Name.ToLowerInvariant();
								if (!(num20 > 0.0))
								{
									switch (text2)
									{
									case "b":
									case "width":
									case "rong":
									case "b be rong":
										num20 = UnitUtils.ConvertFromInternalUnits(parameter8.AsDouble(), UnitTypeId.Millimeters);
										break;
									}
								}
								if (num21 <= 0.0)
								{
									switch (text2)
									{
									case "h":
									case "depth":
									case "sau":
									case "length":
									case "h chieu cao":
										num21 = UnitUtils.ConvertFromInternalUnits(parameter8.AsDouble(), UnitTypeId.Millimeters);
										break;
									}
								}
							}
						}
						double result = 0.0;
						double result2 = 0.0;
						Match match = Regex.Match(columnCheckResult.SectionDisplay ?? "", "^\\s*([\\d.,]+)\\s*[xX*]\\s*([\\d.,]+)\\s*$");
						if (match.Success)
						{
							double.TryParse(match.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out result);
							double.TryParse(match.Groups[2].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out result2);
						}
						if (!(num20 > 0.0) || !(num21 > 0.0) || !(result > 0.0) || !(result2 > 0.0) || !(Math.Abs(result - result2) > 10.0) || !(Math.Abs(num20 - num21) > 10.0))
						{
							double num22 = (columnCheckResult.Angle - FAXmZD7sPKG.RotationAngle) * Math.PI / 180.0;
							XYZ xYZ = new XYZ(Math.Cos(num22), Math.Sin(num22), 0.0);
							XYZ handOrientation = item2.HandOrientation;
							if (!(Math.Abs(xYZ.DotProduct(handOrientation)) > 0.707))
							{
								nx = columnCheckResult.Ny;
								ny = columnCheckResult.Nx;
							}
							else
							{
								nx = columnCheckResult.Nx;
								ny = columnCheckResult.Ny;
							}
						}
						else
						{
							double num23 = Math.Abs(result - num20) + Math.Abs(result2 - num21);
							double num24 = Math.Abs(result2 - num20) + Math.Abs(result - num21);
							if (num23 > num24)
							{
								nx = columnCheckResult.Ny;
								ny = columnCheckResult.Nx;
							}
							else
							{
								nx = columnCheckResult.Nx;
								ny = columnCheckResult.Ny;
							}
						}
						item2.LookupParameter("HT_Cot_ThepChu_B")?.Set($"{nx}d{columnCheckResult.BarDiameter:F0}");
						item2.LookupParameter("HT_Cot_ThepChu_H")?.Set($"{ny}d{columnCheckResult.BarDiameter:F0}");
						double value = ((columnCheckResult.StirrupDiameter <= 0.0) ? 6.0 : columnCheckResult.StirrupDiameter);
						double num25 = ((columnCheckResult.StirrupSpacingSupport <= 0) ? 100 : columnCheckResult.StirrupSpacingSupport);
						double num26 = ((columnCheckResult.StirrupSpacingSpan <= 0) ? 200 : columnCheckResult.StirrupSpacingSpan);
						string text3 = $"d{value:F0}";
						string value2 = ((columnCheckResult.StirrupBranches <= 2) ? "" : $"({columnCheckResult.StirrupBranches}n)");
						string value3 = ((Math.Abs(num25 - num26) <= 1.0) ? $"{text3}a{num25:F0}{value2}" : $"{text3}a{num25:F0}{value2}-{text3}a{num26:F0}-{text3}a{num25:F0}{value2}");
						item2.LookupParameter("HT_Cot_ThepDai_Chinh")?.Set(value3);
						string value4 = ((!FAXmZD7sPKG.IsConstructiveStirrupEnabled) ? "" : (text3 + "a300"));
						item2.LookupParameter("HT_Cot_ThepDai_CT")?.Set(value4);
						item2.LookupParameter("HT_Cot_NoiLuc_Combo")?.Set(columnCheckResult.Combo ?? "");
						item2.LookupParameter("HT_Cot_NoiLuc_N")?.Set(columnCheckResult.Nz.ToString("F1", CultureInfo.InvariantCulture) + " kN");
						item2.LookupParameter("HT_Cot_NoiLuc_Mx")?.Set(columnCheckResult.Mx_star.ToString("F1", CultureInfo.InvariantCulture) + " kNm");
						item2.LookupParameter("HT_Cot_NoiLuc_My")?.Set(columnCheckResult.My_star.ToString("F1", CultureInfo.InvariantCulture) + " kNm");
						item2.LookupParameter("HT_Cot_HeSo_FS")?.Set(columnCheckResult.FS.ToString("F2", CultureInfo.InvariantCulture));
						double num27 = columnCheckResult.SteelRatio;
						if (!(num27 > 0.0) && result > 0.0 && result2 > 0.0)
						{
							num27 = columnCheckResult.AsProvided / (result * result2 / 100.0) * 100.0;
						}
						item2.LookupParameter("HT_Cot_HamLuong")?.Set(num27.ToString("F2", CultureInfo.InvariantCulture) + "%");
						string value5 = $"HM={columnCheckResult.FoundationHeight:F0},KM={columnCheckResult.DowelHorizontalBend:F0},KD={columnCheckResult.TopAnchorLength:F0},SL={columnCheckResult.SpliceGap:F0}";
						string value6 = $"{columnCheckResult.Group} ({columnCheckResult.TotalBarsComputed}d{columnCheckResult.BarDiameter:F0}) | {value5}";
						item2.LookupParameter("HT_Cot_Nhan_Etabs")?.Set(value6);
						try
						{
							HtStorageService.Column.b1c3hgb5CE6(item2, new HtStorageService.SKWoba3hhk9OdlQQaYOD
							{
								EtabsStory = (eDwvDOkbEJp.Story ?? string.Empty),
								EtabsLabel = (eDwvDOkbEJp.Group ?? string.Empty),
								QuantityB = nx,
								QuantityH = ny,
								RebarDiameter = $"D{columnCheckResult.BarDiameter:F0}",
								StirrupDiameter = text3,
								StirrupSpacing = num26,
								StirrupSupportA = num25,
								ForceN = columnCheckResult.Nz,
								ForceMx = columnCheckResult.Mx_star,
								ForceMy = columnCheckResult.My_star,
								SafetyFactor = columnCheckResult.FS,
								Status = "Designed"
							});
						}
						catch (Exception ex)
						{
							LogHelper.dJPnYzDI6v1("Loi luu Column Design vao HTStorage: ", ex);
						}
						if (FAXmZD7sPKG.AssignGroupToMark)
						{
							Parameter parameter5 = ((Element)item2).get_Parameter(BuiltInParameter.DOOR_NUMBER);
							if (parameter5 != null && !parameter5.IsReadOnly)
							{
								parameter5.Set(columnCheckResult.Group ?? "");
							}
						}
						hashSet.Add(item2.Id);
						num6++;
					}
					int num28 = 0;
					foreach (FamilyInstance item4 in list)
					{
						if (hashSet.Contains(item4.Id) || !(item4.Location is LocationPoint { Point: var point2 }))
						{
							continue;
						}
						double num29 = KKLmZZv2tZd(item4);
						FamilyInstance familyInstance = null;
						double num30 = double.MaxValue;
						foreach (FamilyInstance item5 in list)
						{
							if (hashSet.Contains(item5.Id) && item5.Location is LocationPoint { Point: var point3 } && !(Math.Sqrt(Math.Pow(point2.X - point3.X, 2.0) + Math.Pow(point2.Y - point3.Y, 2.0)) > 1.5))
							{
								double num31 = GOZmZ34fqVd(item5) - num29;
								if (num31 >= -0.2 && num31 < num30)
								{
									num30 = num31;
									familyInstance = item5;
								}
							}
						}
						if (familyInstance != null)
						{
							eRmmZRTFbH9(familyInstance, item4);
							num28++;
						}
					}
					transaction.Commit();
					FAXmZD7sPKG.StatusText = $"Đã ghi thông tin thép vào Shared Parameters của {num6} cột Revit (và sao chép cho {num28} cột cổ móng/tầng dưới).";
					return;
				}
				if (document.ActiveView != null && (document.ActiveView.ViewType == ViewType.FloorPlan || document.ActiveView.ViewType == ViewType.EngineeringPlan))
				{
					IReadOnlyList<ColumnCheckResult> source;
					if (FAXmZD7sPKG.AllCheckResults != null && FAXmZD7sPKG.AllCheckResults.Count > 0)
					{
						source = FAXmZD7sPKG.AllCheckResults;
					}
					else
					{
						IReadOnlyList<ColumnCheckResult> readOnlyList4 = FAXmZD7sPKG.CheckResults.ToList();
						source = readOnlyList4;
					}
					IReadOnlyList<EtabsColumnForce> readOnlyList5;
					if (FAXmZD7sPKG.AllForces != null && FAXmZD7sPKG.AllForces.Count > 0)
					{
						readOnlyList5 = FAXmZD7sPKG.AllForces;
					}
					else
					{
						IReadOnlyList<EtabsColumnForce> readOnlyList2 = FAXmZD7sPKG.ColumnForces.ToList();
						readOnlyList5 = readOnlyList2;
					}
					IReadOnlyList<EtabsColumnForce> source2 = readOnlyList5;
					List<ColumnCheckResult> list2 = (from r in source
						where r.Story == FAXmZD7sPKG.SelectedStoryToDraw
						group r by (!string.IsNullOrEmpty(r.Group)) ? r.Group : r.Label into g
						select g.OrderBy((ColumnCheckResult r) => r.FS).First()).ToList();
					if (list2.Count != 0)
					{
						XYZ xYZ2 = XYZ.Zero;
						if (FAXmZD7sPKG.UseManualPick)
						{
							try
							{
								if (FAXmZD7sPKG.RequestHideUI != null)
								{
									FAXmZD7sPKG.RequestHideUI();
								}
								SelectionPromptBanner.Show("CHỌN GỐC TOẠ ĐỘ", "Chọn điểm tương ứng gốc (0,0) trong ETABS để định vị Text", "Nhấn ESC để huỷ");
								xYZ2 = uIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections | ObjectSnapTypes.Centers, "Pick điểm gốc toạ độ (tương ứng gốc 0,0 ETABS). Nhấn ESC để huỷ.");
							}
							catch (Autodesk.Revit.Exceptions.OperationCanceledException)
							{
								FAXmZD7sPKG.StatusText = "Đã huỷ lệnh ghi Text.";
								return;
							}
							finally
							{
								SelectionPromptBanner.kgo9bEPQU1();
								if (FAXmZD7sPKG.RequestShowUI != null)
								{
									FAXmZD7sPKG.RequestShowUI();
								}
							}
						}
						double num32 = FAXmZD7sPKG.RotationAngle * Math.PI / 180.0;
						double num33 = Math.Cos(num32);
						double num34 = Math.Sin(num32);
						double num35 = ((FAXmZD7sPKG.RevitPt1 != null) ? UnitUtils.ConvertFromInternalUnits(FAXmZD7sPKG.RevitPt1.X, UnitTypeId.Meters) : 0.0);
						double num36 = ((FAXmZD7sPKG.RevitPt1 != null) ? UnitUtils.ConvertFromInternalUnits(FAXmZD7sPKG.RevitPt1.Y, UnitTypeId.Meters) : 0.0);
						double etabsPt1X2 = FAXmZD7sPKG.EtabsPt1X;
						double etabsPt1Y2 = FAXmZD7sPKG.EtabsPt1Y;
						using Transaction transaction2 = new Transaction(document, "Ghi Text Thép Cột");
						transaction2.Start();
						TextNoteType textNoteType = LtMmZT7nsTD(document, FAXmZD7sPKG.TextHeightMm, FAXmZD7sPKG.SelectedTextColor);
						if (textNoteType == null || textNoteType.Id == ElementId.InvalidElementId)
						{
							transaction2.RollBack();
							TaskDialog.Show("Lỗi", "Không tìm thấy hoặc không thể tạo TextNoteType trong dự án Revit.");
							return;
						}
						double num37 = UnitUtils.ConvertToInternalUnits(FAXmZD7sPKG.TextOffsetMm, UnitTypeId.Millimeters);
						foreach (ColumnCheckResult R1HvDgDdlcd in list2)
						{
							string GUhvDaxRbgP = ((!string.IsNullOrEmpty(R1HvDgDdlcd.Group)) ? R1HvDgDdlcd.Group : R1HvDgDdlcd.Label);
							List<EtabsColumnForce> list3 = (from f in source2
								where f.Story == R1HvDgDdlcd.Story && ((!string.IsNullOrEmpty(f.Group)) ? f.Group : f.Label) == GUhvDaxRbgP
								group f by string.IsNullOrEmpty(f.UniqueName) ? $"{f.Label}_{f.X:F3}_{f.Y:F3}" : f.UniqueName into g
								select g.First()).ToList();
							if (list3.Count == 0)
							{
								list3.Add(new EtabsColumnForce
								{
									Story = R1HvDgDdlcd.Story,
									Group = R1HvDgDdlcd.Group,
									Label = R1HvDgDdlcd.Label,
									UniqueName = R1HvDgDdlcd.UniqueName,
									X = R1HvDgDdlcd.X,
									Y = R1HvDgDdlcd.Y
								});
							}
							foreach (EtabsColumnForce item6 in list3)
							{
								XYZ xYZ3;
								if (FAXmZD7sPKG.UseManualPick)
								{
									double value7 = item6.X * num33 + item6.Y * num34;
									double value8 = (0.0 - item6.X) * num34 + item6.Y * num33;
									xYZ3 = new XYZ(UnitUtils.ConvertToInternalUnits(value7, UnitTypeId.Meters), UnitUtils.ConvertToInternalUnits(value8, UnitTypeId.Meters), 0.0) + xYZ2;
								}
								else
								{
									double num38 = item6.X - etabsPt1X2;
									double num39 = item6.Y - etabsPt1Y2;
									double value7 = num38 * num33 + num39 * num34 + num35;
									double value8 = (0.0 - num38) * num34 + num39 * num33 + num36;
									xYZ3 = new XYZ(UnitUtils.ConvertToInternalUnits(value7, UnitTypeId.Meters), UnitUtils.ConvertToInternalUnits(value8, UnitTypeId.Meters), 0.0);
								}
								XYZ position = new XYZ(xYZ3.X + num37, xYZ3.Y + num37, 0.0);
								List<string> list4 = new List<string>();
								if (FAXmZD7sPKG.ShowLabel)
								{
									string item = ((!string.IsNullOrEmpty(item6.Group) && item6.Group != item6.Label) ? (item6.Group + " (" + item6.Label + ")") : item6.Label);
									list4.Add(item);
								}
								if (FAXmZD7sPKG.ShowUniqueName && !string.IsNullOrEmpty(item6.UniqueName))
								{
									list4.Add(item6.UniqueName);
								}
								if (FAXmZD7sPKG.ShowTotalRebar)
								{
									list4.Add(R1HvDgDdlcd.RebarDisplay);
								}
								if (FAXmZD7sPKG.ShowSteelRatio)
								{
									list4.Add($"μ={R1HvDgDdlcd.SteelRatio:F2}%");
								}
								if (list4.Count != 0)
								{
									string text4 = string.Join("\n", list4);
									TextNoteOptions options = new TextNoteOptions(textNoteType.Id)
									{
										HorizontalAlignment = HorizontalTextAlignment.Left,
										TypeId = textNoteType.Id
									};
									TextNote.Create(document, document.ActiveView.Id, position, text4, options);
								}
							}
						}
						transaction2.Commit();
						return;
					}
					TaskDialog.Show("Thông báo", "Không tìm thấy dữ liệu cột nào ở tầng " + FAXmZD7sPKG.SelectedStoryToDraw + ".");
				}
				else
				{
					TaskDialog.Show("Lỗi", "Vui lòng chuyển sang khung nhìn Mặt bằng (Floor Plan / Structural Plan) để vẽ Text.");
				}
			}
			else
			{
				if (document.ActiveView == null)
				{
					return;
				}
				List<Element> list5 = new FilteredElementCollector(document, document.ActiveView.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToList();
				if (list5.Count != 0)
				{
					using (Transaction transaction3 = new Transaction(document, "Xoa thong tin thiet ke cot"))
					{
						transaction3.Start();
						int num40 = 0;
						string[] array2 = new string[11]
						{
							"HT_Cot_ThepChu_B", "HT_Cot_ThepChu_H", "HT_Cot_ThepDai_Chinh", "HT_Cot_ThepDai_CT", "HT_Cot_NoiLuc_N", "HT_Cot_NoiLuc_Mx", "HT_Cot_NoiLuc_My", "HT_Cot_NoiLuc_Combo", "HT_Cot_HeSo_FS", "HT_Cot_HamLuong",
							"HT_Cot_Nhan_Etabs"
						};
						foreach (Element item7 in list5)
						{
							bool flag = false;
							string[] array = array2;
							foreach (string name in array)
							{
								Parameter parameter6 = item7.LookupParameter(name);
								if (parameter6 != null && !parameter6.IsReadOnly && !string.IsNullOrEmpty(parameter6.AsString()))
								{
									parameter6.Set("");
									flag = true;
								}
							}
							if (HtStorageService.Column.FUt3haBFfdS(item7, out var skwoba3hhk9OdlQQaYOD_) && skwoba3hhk9OdlQQaYOD_ != null && skwoba3hhk9OdlQQaYOD_.Status != "Cleared")
							{
								HtStorageService.Column.b1c3hgb5CE6(item7, new HtStorageService.SKWoba3hhk9OdlQQaYOD
								{
									EtabsStory = string.Empty,
									EtabsLabel = string.Empty,
									QuantityB = 0,
									QuantityH = 0,
									RebarDiameter = string.Empty,
									StirrupDiameter = string.Empty,
									StirrupSpacing = 0.0,
									StirrupSupportA = 0.0,
									ForceN = 0.0,
									ForceMx = 0.0,
									ForceMy = 0.0,
									SafetyFactor = 0.0,
									Status = "Cleared"
								});
								flag = true;
							}
							if (flag)
							{
								num40++;
							}
						}
						transaction3.Commit();
						FAXmZD7sPKG.StatusText = $"Da xoa thong tin thiet ke cua {num40} cot trong view.";
						return;
					}
				}
				FAXmZD7sPKG.StatusText = "Khong tim thay cot nao trong view hien hanh de xoa.";
			}
			return;
		}
		try
		{
			if (FAXmZD7sPKG.RequestHideUI != null)
			{
				FAXmZD7sPKG.RequestHideUI();
			}
			SelectionPromptBanner.Show("CHỌN MỐC TOẠ ĐỘ", "Chọn Mốc 1 và Mốc 2 trong Revit để tính góc xoay", "Nhấn ESC để huỷ");
			XYZ revitPt = uIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections | ObjectSnapTypes.Centers, "Pick Điểm Mốc 1 trong Revit. Nhấn ESC để huỷ.");
			XYZ revitPt2 = uIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections | ObjectSnapTypes.Centers, "Pick Điểm Mốc 2 trong Revit (để tính góc xoay). Nhấn ESC để huỷ.");
			FAXmZD7sPKG.RevitPt1 = revitPt;
			FAXmZD7sPKG.RevitPt2 = revitPt2;
			FAXmZD7sPKG.jLTmPfIaH4x();
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			FAXmZD7sPKG.StatusText = "Đã huỷ lệnh chọn mốc tọa độ.";
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			if (FAXmZD7sPKG.RequestShowUI != null)
			{
				FAXmZD7sPKG.RequestShowUI();
			}
		}
	}

	private TextNoteType LtMmZT7nsTD(Document document_1, double double_0, string string_0)
	{
		double value = UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
		string Bp0vDEZJIF8 = $"HT_ColumnText_{double_0}mm_{string_0}";
		TextNoteType textNoteType = new FilteredElementCollector(document_1).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault((TextNoteType t) => t.Name == Bp0vDEZJIF8);
		if (textNoteType == null)
		{
			TextNoteType textNoteType2 = new FilteredElementCollector(document_1).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault();
			if (textNoteType2 != null)
			{
				TextNoteType textNoteType3 = textNoteType2.Duplicate(Bp0vDEZJIF8) as TextNoteType;
				if (textNoteType3 != null)
				{
					((Element)textNoteType3).get_Parameter(BuiltInParameter.TEXT_SIZE)?.Set(value);
					int value2 = 0;
					if (!string.IsNullOrEmpty(string_0))
					{
						if (string_0.Contains("Red"))
						{
							value2 = 255;
						}
						else if (!string_0.Contains("Blue"))
						{
							if (string_0.Contains("Magenta"))
							{
								value2 = 16711935;
							}
						}
						else
						{
							value2 = 16711680;
						}
					}
					((Element)textNoteType3).get_Parameter(BuiltInParameter.LINE_COLOR)?.Set(value2);
					((Element)textNoteType3).get_Parameter(BuiltInParameter.TEXT_BACKGROUND)?.Set(1);
				}
				return textNoteType3;
			}
			return null;
		}
		return textNoteType;
	}

	private double GOZmZ34fqVd(FamilyInstance familyInstance_0)
	{
		ElementId elementId = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM)?.AsElementId();
		double num = ((elementId != null && elementId != ElementId.InvalidElementId) ? (familyInstance_0.Document.GetElement(elementId) as Level) : null)?.Elevation ?? 0.0;
		double num2 = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0.0;
		return num + num2;
	}

	private double KKLmZZv2tZd(FamilyInstance familyInstance_0)
	{
		ElementId elementId = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM)?.AsElementId();
		double num = ((!(elementId != null) || !(elementId != ElementId.InvalidElementId)) ? null : (familyInstance_0.Document.GetElement(elementId) as Level))?.Elevation ?? 0.0;
		double num2 = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0.0;
		return num + num2;
	}

	private bool AIHmZPTHaAx(Element element_0)
	{
		Parameter parameter = element_0.LookupParameter("HT_Cot_ThepChu_B");
		if (parameter == null)
		{
			return false;
		}
		return !string.IsNullOrEmpty(parameter.AsString());
	}

	private void eRmmZRTFbH9(Element element_0, Element element_1)
	{
		string[] array = new string[11]
		{
			"HT_Cot_ThepChu_B", "HT_Cot_ThepChu_H", "HT_Cot_ThepDai_Chinh", "HT_Cot_ThepDai_CT", "HT_Cot_NoiLuc_N", "HT_Cot_NoiLuc_Mx", "HT_Cot_NoiLuc_My", "HT_Cot_NoiLuc_Combo", "HT_Cot_HeSo_FS", "HT_Cot_HamLuong",
			"HT_Cot_Nhan_Etabs"
		};
		foreach (string text in array)
		{
			Parameter parameter = element_0.LookupParameter(text);
			Parameter parameter2 = element_1.LookupParameter(text);
			if (parameter == null || parameter2 == null || parameter2.IsReadOnly)
			{
				continue;
			}
			string text2 = parameter.AsString() ?? "";
			if (text == "HT_Cot_ThepDai_Chinh" && text2.Contains("-"))
			{
				string[] array2 = text2.Split(new char[1] { '-' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length != 0)
				{
					text2 = array2[0].Trim();
				}
			}
			parameter2.Set(text2);
		}
		if (HtStorageService.Column.FUt3haBFfdS(element_0, out var skwoba3hhk9OdlQQaYOD_) && skwoba3hhk9OdlQQaYOD_ != null && skwoba3hhk9OdlQQaYOD_.Status != "Cleared")
		{
			HtStorageService.Column.b1c3hgb5CE6(element_1, new HtStorageService.SKWoba3hhk9OdlQQaYOD
			{
				EtabsStory = skwoba3hhk9OdlQQaYOD_.EtabsStory,
				EtabsLabel = skwoba3hhk9OdlQQaYOD_.EtabsLabel,
				QuantityB = skwoba3hhk9OdlQQaYOD_.QuantityB,
				QuantityH = skwoba3hhk9OdlQQaYOD_.QuantityH,
				RebarDiameter = skwoba3hhk9OdlQQaYOD_.RebarDiameter,
				StirrupDiameter = skwoba3hhk9OdlQQaYOD_.StirrupDiameter,
				StirrupSpacing = ((skwoba3hhk9OdlQQaYOD_.StirrupSupportA <= 0.0) ? skwoba3hhk9OdlQQaYOD_.StirrupSpacing : skwoba3hhk9OdlQQaYOD_.StirrupSupportA),
				StirrupSupportA = skwoba3hhk9OdlQQaYOD_.StirrupSupportA,
				ForceN = skwoba3hhk9OdlQQaYOD_.ForceN,
				ForceMx = skwoba3hhk9OdlQQaYOD_.ForceMx,
				ForceMy = skwoba3hhk9OdlQQaYOD_.ForceMy,
				SafetyFactor = skwoba3hhk9OdlQQaYOD_.SafetyFactor,
				Status = skwoba3hhk9OdlQQaYOD_.Status
			});
		}
		if (FAXmZD7sPKG.AssignGroupToMark)
		{
			Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			Parameter parameter4 = element_1.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter3 != null && parameter4 != null && !parameter4.IsReadOnly)
			{
				parameter4.Set(parameter3.AsString() ?? "");
			}
		}
	}

	public string GetName()
	{
		return "TinhCotTCVNApplyHandler";
	}

	[CompilerGenerated]
	private bool oGcmZJ60nFy(ColumnCheckResult columnCheckResult_0)
	{
		return columnCheckResult_0.Story == FAXmZD7sPKG.SelectedStoryToDraw;
	}

	internal static bool FAgQBy6bssY9LJZv84AN()
	{
		return Yln9gU6bn1HHGLfhD17G == null;
	}
}

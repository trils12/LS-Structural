using System;
using System.Collections.Generic;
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

public class RobotColumnApplyHandler : IExternalEventHandler
{
	public enum ApplyAction
	{
		DrawText,
		UpdateColumnType
	}

	private readonly TinhCotRobotTCVNViewModel HACmGEegV3G;

	private readonly Document tiRmG4MMfDG;

	[CompilerGenerated]
	private ApplyAction ghLmGovxs7o;

	private static object oLsUgC6ba9fnKpyOfUDy;

	public ApplyAction CurrentAction
	{
		[CompilerGenerated]
		get
		{
			return ghLmGovxs7o;
		}
		[CompilerGenerated]
		set
		{
			ghLmGovxs7o = value;
		}
	}

	public RobotColumnApplyHandler(TinhCotRobotTCVNViewModel tinhCotRobotTCVNViewModel_1, Document document_1)
	{
		HACmGEegV3G = tinhCotRobotTCVNViewModel_1;
		tiRmG4MMfDG = document_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		if (CurrentAction != ApplyAction.UpdateColumnType)
		{
			if (document.ActiveView.ViewType == ViewType.FloorPlan || document.ActiveView.ViewType == ViewType.EngineeringPlan)
			{
				List<ColumnCheckResult> list = (from r in HACmGEegV3G.CheckResults
					where r.Story == HACmGEegV3G.SelectedStoryToDraw
					group r by r.Label into g
					select g.First()).ToList();
				if (list.Count != 0)
				{
					XYZ xYZ = XYZ.Zero;
					if (HACmGEegV3G.UseManualPick)
					{
						try
						{
							if (HACmGEegV3G.RequestHideUI != null)
							{
								HACmGEegV3G.RequestHideUI();
							}
							SelectionPromptBanner.Show("CHỌN GỐC TOẠ ĐỘ", "Chọn điểm tương ứng gốc (0,0) trong Robot để định vị Text", "Nhấn ESC để huỷ");
							xYZ = activeUIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections | ObjectSnapTypes.Centers, "Pick điểm gốc toạ độ (tương ứng gốc 0,0 Robot). Nhấn ESC để huỷ.");
						}
						catch (Autodesk.Revit.Exceptions.OperationCanceledException)
						{
							SelectionPromptBanner.kgo9bEPQU1();
							if (HACmGEegV3G.RequestShowUI != null)
							{
								HACmGEegV3G.RequestShowUI();
							}
							return;
						}
						finally
						{
							SelectionPromptBanner.kgo9bEPQU1();
							if (HACmGEegV3G.RequestShowUI != null)
							{
								HACmGEegV3G.RequestShowUI();
							}
						}
					}
					using Transaction transaction = new Transaction(document, "Ghi Text Thép Cột");
					transaction.Start();
					TextNoteType textNoteType = oKPmGOcSPvp(document, HACmGEegV3G.TextHeightMm, HACmGEegV3G.SelectedTextColor);
					foreach (ColumnCheckResult item in list)
					{
						double x = UnitUtils.ConvertToInternalUnits(item.X, UnitTypeId.Meters);
						double y = UnitUtils.ConvertToInternalUnits(item.Y, UnitTypeId.Meters);
						XYZ xYZ2 = new XYZ(x, y, 0.0) + xYZ;
						double num = UnitUtils.ConvertToInternalUnits(HACmGEegV3G.TextOffsetMm, UnitTypeId.Millimeters);
						XYZ position = new XYZ(xYZ2.X + num, xYZ2.Y + num, 0.0);
						List<string> list2 = new List<string>();
						if (HACmGEegV3G.ShowLabel)
						{
							list2.Add(item.Label);
						}
						if (HACmGEegV3G.ShowUniqueName)
						{
							list2.Add(item.UniqueName);
						}
						if (HACmGEegV3G.ShowTotalRebar)
						{
							list2.Add(item.RebarDisplay);
						}
						if (HACmGEegV3G.ShowSteelRatio)
						{
							list2.Add($"μ={item.SteelRatio:F2}%");
						}
						if (list2.Count != 0)
						{
							string text = string.Join("\n", list2);
							TextNoteOptions options = new TextNoteOptions(textNoteType.Id)
							{
								HorizontalAlignment = HorizontalTextAlignment.Left,
								TypeId = textNoteType.Id
							};
							TextNote.Create(document, document.ActiveView.Id, position, text, options);
						}
					}
					transaction.Commit();
					return;
				}
				TaskDialog.Show("Thông báo", "Không tìm thấy dữ liệu cột nào ở tầng " + HACmGEegV3G.SelectedStoryToDraw + ".");
			}
			else
			{
				TaskDialog.Show("Lỗi", "Vui lòng chuyển sang khung nhìn Mặt bằng (Floor Plan / Structural Plan) để vẽ Text.");
			}
			return;
		}
		using Transaction transaction2 = new Transaction(document, "Gán Thiết Kế Cột Robot");
		transaction2.Start();
		string[] array = new string[11]
		{
			"HT_Cot_ThepChu_B", "HT_Cot_ThepChu_H", "HT_Cot_ThepDai_Chinh", "HT_Cot_ThepDai_CT", "HT_Cot_NoiLuc_N", "HT_Cot_NoiLuc_Mx", "HT_Cot_NoiLuc_My", "HT_Cot_NoiLuc_Combo", "HT_Cot_HeSo_FS", "HT_Cot_HamLuong",
			"HT_Cot_Nhan_Etabs"
		};
		foreach (string string_ in array)
		{
			SharedParameterHelper.yxWnptTeJ3m(document, string_, BuiltInCategory.OST_StructuralColumns);
		}
		List<FamilyInstance> list3 = new FilteredElementCollector(document).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralColumns).Cast<FamilyInstance>()
			.ToList();
		int num3 = 0;
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (FamilyInstance item2 in list3)
		{
			if (!(item2.Location is LocationPoint { Point: var point }))
			{
				continue;
			}
			double num4 = UnitUtils.ConvertFromInternalUnits(point.X, UnitTypeId.Meters);
			double num5 = UnitUtils.ConvertFromInternalUnits(point.Y, UnitTypeId.Meters);
			double num6 = uqsmGqMEgwC(item2) * 0.3048;
			double num7 = ygvmGgtWIJh(item2) * 0.3048;
			RobotColumnForce qJUvgfI3vWY = null;
			double num8 = double.MaxValue;
			foreach (RobotColumnForce columnForce in HACmGEegV3G.ColumnForces)
			{
				double num9 = columnForce.ZBase + columnForce.Height / 2000.0;
				if (!(num9 < num6 - 0.2) && !(num9 > num7 + 0.2))
				{
					double num10 = num4 - columnForce.X;
					double num11 = num5 - columnForce.Y;
					double num12 = Math.Sqrt(num10 * num10 + num11 * num11);
					if (num12 < num8 && num12 < 0.3)
					{
						num8 = num12;
						qJUvgfI3vWY = columnForce;
					}
				}
			}
			if (qJUvgfI3vWY == null)
			{
				continue;
			}
			ColumnCheckResult columnCheckResult = (from r in HACmGEegV3G.AllCheckResults
				where r.Label == qJUvgfI3vWY.Label && r.Story == qJUvgfI3vWY.Story
				orderby r.FS
				select r).FirstOrDefault();
			if (columnCheckResult == null)
			{
				continue;
			}
			int num13 = columnCheckResult.Ny;
			int num14 = columnCheckResult.Nx;
			double num15 = 0.0;
			double num16 = 0.0;
			if (document.GetElement(item2.GetTypeId()) is ElementType elementType)
			{
				foreach (Parameter parameter3 in elementType.Parameters)
				{
					string text2 = parameter3.Definition.Name.ToLower();
					switch (text2)
					{
					case "b":
					case "width":
					case "rong":
					case "b be rong":
						num15 = parameter3.AsDouble() * 304.8;
						break;
					}
					switch (text2)
					{
					case "h":
					case "depth":
					case "sau":
					case "length":
					case "h chieu cao":
						num16 = parameter3.AsDouble() * 304.8;
						break;
					}
				}
			}
			if (num15 == 0.0 || num16 == 0.0)
			{
				foreach (Parameter parameter4 in item2.Parameters)
				{
					string text3 = parameter4.Definition.Name.ToLower();
					if (num15 == 0.0)
					{
						switch (text3)
						{
						case "b":
						case "width":
						case "rong":
							num15 = parameter4.AsDouble() * 304.8;
							break;
						}
					}
					if (num16 == 0.0)
					{
						switch (text3)
						{
						case "h":
						case "depth":
						case "sau":
						case "length":
							num16 = parameter4.AsDouble() * 304.8;
							break;
						}
					}
				}
			}
			if (!(num15 <= 0.0) && num16 > 0.0)
			{
				double num17 = 0.0;
				double num18 = 0.0;
				Match match = Regex.Match(columnCheckResult.SectionDisplay ?? "", "^\\s*(\\d+)\\s*[xX*]\\s*(\\d+)\\s*$");
				if (match.Success)
				{
					num17 = double.Parse(match.Groups[1].Value);
					num18 = double.Parse(match.Groups[2].Value);
				}
				if (num17 > 0.0 && num18 > 0.0 && Math.Abs(num17 - num18) > 10.0)
				{
					if (Math.Abs(num17 - num15) >= Math.Abs(num18 - num15))
					{
						num13 = columnCheckResult.Ny;
						num14 = columnCheckResult.Nx;
					}
					else
					{
						num13 = columnCheckResult.Nx;
						num14 = columnCheckResult.Ny;
					}
				}
			}
			item2.LookupParameter("HT_Cot_ThepChu_B")?.Set($"{num13}d{columnCheckResult.BarDiameter:F0}");
			item2.LookupParameter("HT_Cot_ThepChu_H")?.Set($"{num14}d{columnCheckResult.BarDiameter:F0}");
			string value = ((columnCheckResult.HeightDisplay <= 2000.0) ? "d6a100" : "d6a100-d6a200-d6a100");
			item2.LookupParameter("HT_Cot_ThepDai_Chinh")?.Set(value);
			item2.LookupParameter("HT_Cot_ThepDai_CT")?.Set("d6a300");
			item2.LookupParameter("HT_Cot_NoiLuc_Combo")?.Set(columnCheckResult.Combo ?? "");
			item2.LookupParameter("HT_Cot_NoiLuc_N")?.Set($"{columnCheckResult.Nz:F1} kN");
			item2.LookupParameter("HT_Cot_NoiLuc_Mx")?.Set($"{columnCheckResult.Mx_star:F1} kNm");
			item2.LookupParameter("HT_Cot_NoiLuc_My")?.Set($"{columnCheckResult.My_star:F1} kNm");
			item2.LookupParameter("HT_Cot_HeSo_FS")?.Set(columnCheckResult.FS.ToString("F2"));
			item2.LookupParameter("HT_Cot_HamLuong")?.Set($"{columnCheckResult.SteelRatio:F2}%");
			string value2 = $"HM={columnCheckResult.FoundationHeight:F0},KM={columnCheckResult.DowelHorizontalBend:F0},KD={columnCheckResult.TopAnchorLength:F0},SL={columnCheckResult.SpliceGap:F0}";
			string value3 = $"{columnCheckResult.Label} ({columnCheckResult.TotalBarsComputed}d{columnCheckResult.BarDiameter:F0}) | {value2}";
			item2.LookupParameter("HT_Cot_Nhan_Etabs")?.Set(value3);
			try
			{
				HtStorageService.Column.b1c3hgb5CE6(item2, new HtStorageService.SKWoba3hhk9OdlQQaYOD
				{
					EtabsStory = (qJUvgfI3vWY.Story ?? string.Empty),
					EtabsLabel = (qJUvgfI3vWY.Label ?? string.Empty),
					QuantityB = num13,
					QuantityH = num14,
					RebarDiameter = $"D{columnCheckResult.BarDiameter:F0}",
					StirrupDiameter = "d6",
					StirrupSpacing = ((columnCheckResult.HeightDisplay <= 2000.0) ? 100 : 200),
					StirrupSupportA = 100.0,
					ForceN = columnCheckResult.Nz,
					ForceMx = columnCheckResult.Mx_star,
					ForceMy = columnCheckResult.My_star,
					SafetyFactor = columnCheckResult.FS,
					Status = "Designed"
				});
			}
			catch (Exception ex2)
			{
				LogHelper.dJPnYzDI6v1("Loi luu Column Design vao Extensible Storage: ", ex2);
			}
			hashSet.Add(item2.Id);
			num3++;
		}
		int num19 = 0;
		foreach (FamilyInstance item3 in list3)
		{
			if (hashSet.Contains(item3.Id) || !(item3.Location is LocationPoint { Point: var point2 }))
			{
				continue;
			}
			double num20 = ygvmGgtWIJh(item3);
			FamilyInstance familyInstance = null;
			double num21 = double.MaxValue;
			foreach (FamilyInstance item4 in list3)
			{
				if (hashSet.Contains(item4.Id) && item4.Location is LocationPoint { Point: var point3 } && !(Math.Sqrt(Math.Pow(point2.X - point3.X, 2.0) + Math.Pow(point2.Y - point3.Y, 2.0)) > 1.5))
				{
					double num22 = uqsmGqMEgwC(item4) - num20;
					if (num22 >= -0.2 && num22 < num21)
					{
						num21 = num22;
						familyInstance = item4;
					}
				}
			}
			if (familyInstance != null)
			{
				SAEmGapS8wS(familyInstance, item3);
				num19++;
			}
		}
		transaction2.Commit();
		HACmGEegV3G.StatusText = $"Đã ghi thông tin thép vào Shared Parameters của {num3} cột Revit (và sao chép cho {num19} cột cổ móng/tầng dưới).";
	}

	private TextNoteType oKPmGOcSPvp(Document document_1, double double_0, string string_0)
	{
		double value = UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
		string rtUvgywQn3M = $"HT_ColumnText_{double_0}mm_{string_0}";
		TextNoteType textNoteType = new FilteredElementCollector(document_1).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault((TextNoteType t) => t.Name == rtUvgywQn3M);
		if (textNoteType != null)
		{
			return textNoteType;
		}
		TextNoteType textNoteType2 = new FilteredElementCollector(document_1).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault();
		if (textNoteType2 != null)
		{
			TextNoteType textNoteType3 = textNoteType2.Duplicate(rtUvgywQn3M) as TextNoteType;
			if (textNoteType3 != null)
			{
				((Element)textNoteType3).get_Parameter(BuiltInParameter.TEXT_SIZE).Set(value);
				int value2 = 0;
				if (!string_0.Contains("Red"))
				{
					if (!string_0.Contains("Blue"))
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
				else
				{
					value2 = 255;
				}
				((Element)textNoteType3).get_Parameter(BuiltInParameter.LINE_COLOR).Set(value2);
				((Element)textNoteType3).get_Parameter(BuiltInParameter.TEXT_BACKGROUND).Set(1);
			}
			return textNoteType3;
		}
		return null;
	}

	private double uqsmGqMEgwC(FamilyInstance familyInstance_0)
	{
		double num = ((!(familyInstance_0.Document.GetElement(((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM)?.AsElementId()) is Level level)) ? 0.0 : level.Elevation);
		double num2 = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0.0;
		return num + num2;
	}

	private double ygvmGgtWIJh(FamilyInstance familyInstance_0)
	{
		double num = ((familyInstance_0.Document.GetElement(((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM)?.AsElementId()) is Level level) ? level.Elevation : 0.0);
		double num2 = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0.0;
		return num + num2;
	}

	private void SAEmGapS8wS(Element element_0, Element element_1)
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
			if (parameter != null && parameter2 != null && !parameter2.IsReadOnly)
			{
				string text2 = parameter.AsString() ?? "";
				if (text == "HT_Cot_ThepDai_Chinh" && text2.Contains("-"))
				{
					text2 = text2.Split('-')[0].Trim();
				}
				parameter2.Set(text2);
			}
		}
	}

	public string GetName()
	{
		return "TinhCotRobotTCVNApplyHandler";
	}

	[CompilerGenerated]
	private bool tKYmGKGgsqn(ColumnCheckResult columnCheckResult_0)
	{
		return columnCheckResult_0.Story == HACmGEegV3G.SelectedStoryToDraw;
	}

	internal static bool mv8jl36bKdANKHxDGuMe()
	{
		return oLsUgC6ba9fnKpyOfUDy == null;
	}
}

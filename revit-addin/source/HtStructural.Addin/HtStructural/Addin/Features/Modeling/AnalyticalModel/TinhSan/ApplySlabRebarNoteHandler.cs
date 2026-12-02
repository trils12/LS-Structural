using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

public class ApplySlabRebarNoteHandler : IExternalEventHandler
{
	private readonly TinhSanViewModel G0u9wFddtHq;

	internal static object hXkKiuQtes9veWOO7eZ9;

	public ApplySlabRebarNoteHandler(TinhSanViewModel tinhSanViewModel_1)
	{
		G0u9wFddtHq = tinhSanViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		Document document = uiapplication_0.ActiveUIDocument.Document;
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		View activeView = activeUIDocument.ActiveView;
		if (activeView is ViewPlan)
		{
			try
			{
				int num = 0;
				XYZ xYZ = XYZ.Zero;
				if (G0u9wFddtHq.UseManualPick)
				{
					try
					{
						xYZ = activeUIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections, "Pick điểm gốc toạ độ (tương ứng gốc 0,0 ETABS). Nhấn ESC để huỷ.");
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						return;
					}
				}
				using (Transaction transaction = new Transaction(document, "Áp dụng thép Sàn từ ETABS"))
				{
					transaction.Start();
					Color color = dQ09woyMa4N(G0u9wFddtHq.SelectedTextColor);
					Color color_ = dQ09woyMa4N(G0u9wFddtHq.SelectedTopTextColor);
					Color color_2 = dQ09woyMa4N(G0u9wFddtHq.SelectedBotTextColor);
					Color color_3 = dQ09woyMa4N(G0u9wFddtHq.SelectedAddTextColor);
					ElementId elementId_ = wSt9wA0n4kh(document, G0u9wFddtHq.TextHeightMm, color, "HT_RebarNote_Base");
					ElementId elementId_2 = wSt9wA0n4kh(document, G0u9wFddtHq.TextHeightMm, color_, "HT_RebarNote_Top");
					ElementId elementId_3 = wSt9wA0n4kh(document, G0u9wFddtHq.TextHeightMm, color_2, "HT_RebarNote_Bot");
					ElementId elementId_4 = wSt9wA0n4kh(document, G0u9wFddtHq.TextHeightMm, color_3, "HT_RebarNote_Add");
					GraphicsStyle graphicsStyle = OMk9wkfDaKP(document);
					foreach (Element item in new FilteredElementCollector(document, activeView.Id).WhereElementIsNotElementType().ToElements())
					{
						if (!(item is TextNote { TextNoteType: not null } textNote) || !textNote.TextNoteType.Name.StartsWith("HT_RebarNote"))
						{
							if (item is CurveElement { LineStyle: not null } curveElement && curveElement.LineStyle.Name == "HT_SlabStrip")
							{
								document.Delete(curveElement.Id);
							}
						}
						else
						{
							document.Delete(textNote.Id);
						}
					}
					HashSet<string> hashSet = new HashSet<string>();
					foreach (var item2 in (from r in G0u9wFddtHq.SummaryResults
						group r by new
						{
							StoryName = r.StoryName,
							StripName = r.StripName,
							Station = Math.Round(r.Station, 3)
						}).Select(g =>
					{
						SlabSummaryRow slabSummaryRow = g.First();
						SlabSummaryRow slabSummaryRow2 = g.OrderBy((SlabSummaryRow slabSummaryRow4) => slabSummaryRow4.M_Top).First();
						SlabSummaryRow slabSummaryRow3 = g.OrderByDescending((SlabSummaryRow slabSummaryRow4) => slabSummaryRow4.M_Bot).First();
						return new { slabSummaryRow.StartX, slabSummaryRow.StartY, slabSummaryRow.EndX, slabSummaryRow.EndY, slabSummaryRow.StationX, slabSummaryRow.StationY, slabSummaryRow.StripName, slabSummaryRow2.RebarLayout_Top, slabSummaryRow3.RebarLayout_Bot };
					}).ToList())
					{
						XYZ xYZ2 = new XYZ(item2.StartX * 3.28084, item2.StartY * 3.28084, 0.0) + xYZ;
						XYZ xYZ3 = new XYZ(item2.EndX * 3.28084, item2.EndY * 3.28084, 0.0) + xYZ;
						XYZ xyz_ = new XYZ(item2.StationX * 3.28084, item2.StationY * 3.28084, 0.0) + xYZ;
						if (!hashSet.Contains(item2.StripName))
						{
							hashSet.Add(item2.StripName);
							try
							{
								Line geometryCurve = Line.CreateBound(xYZ2, xYZ3);
								DetailCurve detailCurve = document.Create.NewDetailCurve(activeView, geometryCurve);
								if (detailCurve != null)
								{
									if (graphicsStyle != null)
									{
										detailCurve.LineStyle = graphicsStyle;
									}
									OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
									overrideGraphicSettings.SetProjectionLineColor(color);
									activeView.SetElementOverrides(detailCurve.Id, overrideGraphicSettings);
								}
							}
							catch
							{
							}
						}
						double x = xYZ3.X - xYZ2.X;
						double double_ = Math.Atan2(xYZ3.Y - xYZ2.Y, x);
						VvX9w4GZl8B(document, activeView, xyz_, double_, item2.StripName, item2.RebarLayout_Top, item2.RebarLayout_Bot, bool_0: true, bool_1: true, elementId_, elementId_2, elementId_3, elementId_4);
						num++;
					}
					transaction.Commit();
				}
				TaskDialog.Show("Hoàn Thành", $"Đã vẽ {num} ghi chú thép sàn lên mặt bằng hiện tại.");
				return;
			}
			catch (Exception ex2)
			{
				TaskDialog.Show("Lỗi Áp Dụng", ex2.Message);
				return;
			}
		}
		TaskDialog.Show("Lỗi", "Vui lòng mở một View Mặt Bằng (Plan View) để đặt nhãn Thép Sàn.");
	}

	private void VvX9w4GZl8B(Document document_0, View view_0, XYZ xyz_0, double double_0, string string_0, string string_1, string string_2, bool bool_0, bool bool_1, ElementId elementId_0, ElementId elementId_1, ElementId elementId_2, ElementId elementId_3)
	{
		List<(string, ElementId)> list = new List<(string, ElementId)>();
		if (G0u9wFddtHq.ShowStripName && !string.IsNullOrWhiteSpace(string_0))
		{
			list.Add(("[" + string_0 + "]", elementId_0));
		}
		bool flag = bool_0 && G0u9wFddtHq.ShowTopRebar && !string.IsNullOrWhiteSpace(string_1) && string_1 != "Không";
		bool flag2 = bool_1 && G0u9wFddtHq.ShowBotRebar && !string.IsNullOrWhiteSpace(string_2) && string_2 != "Không";
		if (!(flag & flag2) || !(string_1 == "-") || !(string_2 == "-"))
		{
			if (flag)
			{
				if (!(string_1 == "-"))
				{
					list.Add(("T: " + string_1, elementId_1));
				}
				else
				{
					list.Add(("-", elementId_1));
				}
			}
			if (flag2)
			{
				if (string_2 == "-")
				{
					list.Add(("-", elementId_2));
				}
				else
				{
					list.Add(("B: " + string_2, elementId_2));
				}
			}
		}
		else
		{
			list.Add(("-", elementId_1));
		}
		if (bool_0)
		{
			_ = G0u9wFddtHq.ShowAddRebar;
		}
		if (bool_1)
		{
			_ = G0u9wFddtHq.ShowAddRebar;
		}
		if (list.Count == 0)
		{
			return;
		}
		double num = G0u9wFddtHq.TextHeightMm / 304.8;
		double num2 = 1.5 * num * (double)view_0.Scale;
		double num3 = double_0 - Math.PI / 2.0;
		XYZ xYZ = new XYZ(Math.Cos(num3), Math.Sin(num3), 0.0);
		XYZ position = xyz_0;
		foreach (var item in list)
		{
			TextNoteOptions options = new TextNoteOptions(item.Item2)
			{
				HorizontalAlignment = HorizontalTextAlignment.Center,
				TypeId = item.Item2,
				Rotation = double_0
			};
			TextNote.Create(document_0, view_0.Id, position, item.Item1, options);
			position += xYZ * num2;
		}
	}

	private Color dQ09woyMa4N(string string_0)
	{
		return string_0 switch
		{
			"Tím (Magenta)" => new Color(byte.MaxValue, 0, byte.MaxValue), 
			"Đỏ (Red)" => new Color(byte.MaxValue, 0, 0), 
			"Xanh lam (Blue)" => new Color(0, 0, byte.MaxValue), 
			_ => new Color(0, 0, 0), 
		};
	}

	private GraphicsStyle OMk9wkfDaKP(Document document_0)
	{
		try
		{
			Category category = Category.GetCategory(document_0, BuiltInCategory.OST_Lines);
			if (category == null)
			{
				return null;
			}
			foreach (Category subCategory in category.SubCategories)
			{
				if (subCategory.Name == "HT_SlabStrip")
				{
					return subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
				}
			}
			return document_0.Settings.Categories.NewSubcategory(category, "HT_SlabStrip").GetGraphicsStyle(GraphicsStyleType.Projection);
		}
		catch
		{
			return null;
		}
	}

	private ElementId wSt9wA0n4kh(Document document_0, double double_0, Color color_0, string string_0)
	{
		FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0).OfClass(typeof(TextNoteType));
		TextNoteType textNoteType = null;
		foreach (TextNoteType item in filteredElementCollector)
		{
			if (item.Name == string_0)
			{
				textNoteType = item;
				break;
			}
		}
		TextNoteType textNoteType3 = textNoteType;
		if (textNoteType3 == null)
		{
			if (!(document_0.GetElement(new FilteredElementCollector(document_0).OfClass(typeof(TextNoteType)).FirstElementId()) is TextNoteType textNoteType4))
			{
				return new FilteredElementCollector(document_0).OfClass(typeof(TextNoteType)).FirstElementId();
			}
			textNoteType3 = textNoteType4.Duplicate(string_0) as TextNoteType;
		}
		double value = double_0 / 304.8;
		((Element)textNoteType3).get_Parameter(BuiltInParameter.TEXT_SIZE)?.Set(value);
		int value2 = color_0.Red + (color_0.Green << 8) + (color_0.Blue << 16);
		((Element)textNoteType3).get_Parameter(BuiltInParameter.LINE_COLOR)?.Set(value2);
		((Element)textNoteType3).get_Parameter(BuiltInParameter.TEXT_BACKGROUND)?.Set(1);
		return textNoteType3.Id;
	}

	public string GetName()
	{
		return "TinhSanApplyHandler";
	}

	internal static bool OXE4c8Qtlyy4C4fVSCPJ()
	{
		return hXkKiuQtes9veWOO7eZ9 == null;
	}
}

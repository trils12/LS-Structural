using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class DocumentInfoMcpTools
{
	internal static object xHllV7wq9V6IGqXUZXYQ;

	[McpToolAttribute("revit_get_materials", "Lay danh sach tat ca cac vat lieu (Materials) trong du an", "{\"type\":\"object\",\"properties\":{}}")]
	private void t80LFAhf7WK(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		List<Material> list = (from Material m in new FilteredElementCollector(document_0).OfClass(typeof(Material))
			orderby m.Name
			select m).ToList();
		JArray jArray = new JArray();
		foreach (Material item2 in list)
		{
			JObject item = new JObject
			{
				["name"] = item2.Name,
				["id"] = item2.Id.Value
			};
			jArray.Add(item);
		}
		mcpToolResult_0.Data["materials"] = jArray;
		mcpToolResult_0.Success = true;
	}

	[McpToolAttribute("revit_get_view_sheets", "Lay danh sach toan bo ban ve (Sheets) trong du an", "{\"type\":\"object\",\"properties\":{}}")]
	private void cS6LFFjDLZA(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		List<ViewSheet> list = (from ViewSheet s in new FilteredElementCollector(document_0).OfClass(typeof(ViewSheet))
			orderby s.SheetNumber
			select s).ToList();
		JArray jArray = new JArray();
		foreach (ViewSheet item2 in list)
		{
			JObject item = new JObject
			{
				["number"] = item2.SheetNumber,
				["name"] = item2.Name,
				["id"] = item2.Id.Value
			};
			jArray.Add(item);
		}
		mcpToolResult_0.Data["sheets"] = jArray;
		mcpToolResult_0.Success = true;
	}

	[McpToolAttribute("revit_get_document_info", "Lay cac thong tin chung va so luong cau kien cua Document hien tai", "{\"type\":\"object\",\"properties\":{}}")]
	private void F02LFYTW61e(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int elementCount = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().GetElementCount();
			int elementCount2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().GetElementCount();
			int elementCount3 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().GetElementCount();
			int elementCount4 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsNotElementType().GetElementCount();
			int elementCount5 = new FilteredElementCollector(document_0).OfClass(typeof(Level)).GetElementCount();
			string text = $"Mô hình Revit '{document_0.Title}' đang có:\n• Cột kết cấu (Columns): {elementCount} cột\n• Dầm kết cấu (Framing): {elementCount2} dầm\n• Sàn (Floors): {elementCount3} sàn\n• Tường (Walls): {elementCount4} tường\n• Cao trình (Levels): {elementCount5} tầng\n• View hiện tại: {document_0.ActiveView?.Name}";
			JObject data = new JObject
			{
				["title"] = document_0.Title,
				["pathName"] = document_0.PathName,
				["isFamilyDocument"] = document_0.IsFamilyDocument,
				["projectLocation"] = document_0.ActiveProjectLocation?.Name,
				["columns_count"] = elementCount,
				["beams_count"] = elementCount2,
				["floors_count"] = elementCount3,
				["walls_count"] = elementCount4,
				["levels_count"] = elementCount5,
				["active_view"] = document_0.ActiveView?.Name,
				["message"] = text
			};
			mcpToolResult_0.Data = data;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = ex.Message;
		}
	}

	[McpToolAttribute("revit_get_concrete_volume", "Thong ke chi tiet khoi luong be tong (m3), so luong va phan loai tiet dien/tang cua cau kien trong mo hinh Revit (Cot, Dam, San, Vach, Mong hoac Toan bo)", "{\"type\":\"object\",\"properties\":{\"category\":{\"type\":\"string\",\"description\":\"Loai cau kien: 'column' (cot), 'beam' (dam), 'floor' (san), 'wall' (vach), 'foundation' (mong), hoac 'all' (toan bo)\"}}}")]
	private void nVMLFdh5wPS(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				JToken? jToken = jobject_0["category"];
				if (jToken == null)
				{
					obj = null;
				}
				else
				{
					string text = jToken.ToString();
					if (text != null)
					{
						obj = text.ToLowerInvariant();
						if (obj != null)
						{
							goto IL_000f;
						}
					}
					else
					{
						obj = null;
					}
				}
			}
			obj = "column";
			goto IL_000f;
			IL_000f:
			string text2 = (string)obj;
			List<(BuiltInCategory, string)> list = new List<(BuiltInCategory, string)>();
			if (!text2.Contains("col") && !text2.Contains("cot"))
			{
				if (text2.Contains("beam") || text2.Contains("dam") || text2.Contains("fram"))
				{
					list.Add((BuiltInCategory.OST_StructuralFraming, "Dầm kết cấu (Beams)"));
				}
				else if (text2.Contains("floor") || text2.Contains("san"))
				{
					list.Add((BuiltInCategory.OST_Floors, "Sàn kết cấu (Floors)"));
				}
				else if (text2.Contains("wall") || text2.Contains("vach") || text2.Contains("tuong"))
				{
					list.Add((BuiltInCategory.OST_Walls, "Tường/Vách (Walls)"));
				}
				else if (text2.Contains("found") || text2.Contains("mong"))
				{
					list.Add((BuiltInCategory.OST_StructuralFoundation, "Móng (Foundations)"));
				}
				else
				{
					list.Add((BuiltInCategory.OST_StructuralColumns, "Cột kết cấu (Columns)"));
					list.Add((BuiltInCategory.OST_StructuralFraming, "Dầm kết cấu (Beams)"));
					list.Add((BuiltInCategory.OST_Floors, "Sàn kết cấu (Floors)"));
					list.Add((BuiltInCategory.OST_Walls, "Tường/Vách (Walls)"));
					list.Add((BuiltInCategory.OST_StructuralFoundation, "Móng (Foundations)"));
				}
			}
			else
			{
				list.Add((BuiltInCategory.OST_StructuralColumns, "Cột kết cấu (Columns)"));
			}
			StringBuilder stringBuilder = new StringBuilder();
			double num = 0.0;
			int num2 = 0;
			stringBuilder.AppendLine("\ud83d\udcca **BÁO CÁO THỐNG KÊ KHỐI LƯỢNG BÊ TÔNG**");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("• Mô hình: `");
			handler.AppendFormatted(document_0.Title);
			handler.AppendLiteral("`");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
			handler.AppendLiteral("• View hiện tại: `");
			handler.AppendFormatted(document_0.ActiveView?.Name);
			handler.AppendLiteral("`\n");
			stringBuilder4.AppendLine(ref handler);
			JArray jArray = new JArray();
			foreach (var item2 in list)
			{
				List<Element> list2 = new FilteredElementCollector(document_0).OfCategory(item2.Item1).WhereElementIsNotElementType().ToList();
				if (list2.Count == 0)
				{
					continue;
				}
				double num3 = 0.0;
				Dictionary<string, (int, double)> dictionary = new Dictionary<string, (int, double)>();
				Dictionary<string, (int, double)> dictionary2 = new Dictionary<string, (int, double)>();
				foreach (Element item3 in list2)
				{
					double num4 = item3.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED)?.AsDouble() ?? 0.0;
					if (!(num4 > 0.0001))
					{
						num4 = item3.LookupParameter("Volume")?.AsDouble() ?? 0.0;
					}
					if (num4 <= 0.0001)
					{
						Options options = new Options
						{
							DetailLevel = ViewDetailLevel.Fine,
							ComputeReferences = false
						};
						GeometryElement geometryElement = item3.get_Geometry(options);
						if (geometryElement != null)
						{
							num4 = vlYLFtIPexa(geometryElement);
						}
					}
					double num5 = num4 * 0.028316846592;
					num3 += num5;
					string name = item3.Name;
					Element element = document_0.GetElement(item3.GetTypeId());
					if (element != null && !string.IsNullOrWhiteSpace(element.Name))
					{
						name = element.Name;
					}
					if (!dictionary.ContainsKey(name))
					{
						dictionary[name] = (0, 0.0);
					}
					dictionary[name] = (dictionary[name].Item1 + 1, dictionary[name].Item2 + num5);
					string key = "Không xác định";
					ElementId elementId = item3.LevelId;
					object obj2;
					if (elementId == null || elementId == ElementId.InvalidElementId)
					{
						Parameter parameter = item3.get_Parameter(BuiltInParameter.SCHEDULE_BASE_LEVEL_PARAM);
						if (parameter != null)
						{
							obj2 = parameter.AsElementId();
							if (obj2 != null)
							{
								goto IL_02b5;
							}
						}
						else
						{
							obj2 = null;
						}
						Parameter parameter2 = item3.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
						if (parameter2 == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = parameter2.AsElementId();
							if (obj2 != null)
							{
								goto IL_02b5;
							}
						}
						Parameter parameter3 = item3.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
						if (parameter3 != null)
						{
							obj2 = parameter3.AsElementId();
							if (obj2 != null)
							{
								goto IL_02b5;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = ElementId.InvalidElementId;
						goto IL_02b5;
					}
					goto IL_02b7;
					IL_02b5:
					elementId = (ElementId)obj2;
					goto IL_02b7;
					IL_02b7:
					if (elementId != null && elementId != ElementId.InvalidElementId && document_0.GetElement(elementId) is Level level && !string.IsNullOrWhiteSpace(level.Name))
					{
						key = level.Name;
					}
					if (!dictionary2.ContainsKey(key))
					{
						dictionary2[key] = (0, 0.0);
					}
					dictionary2[key] = (dictionary2[key].Item1 + 1, dictionary2[key].Item2 + num5);
				}
				num += num3;
				num2 += list2.Count;
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
				handler.AppendLiteral("### \ud83d\udd39 ");
				handler.AppendFormatted(item2.Item2);
				stringBuilder5.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
				handler.AppendLiteral("- **Số lượng:** ");
				handler.AppendFormatted(list2.Count);
				handler.AppendLiteral(" cấu kiện");
				stringBuilder6.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
				handler.AppendLiteral("- **Tổng khối lượng:** **");
				handler.AppendFormatted(num3, "F2");
				handler.AppendLiteral(" m³**");
				stringBuilder7.AppendLine(ref handler);
				if (dictionary.Count > 0)
				{
					stringBuilder.AppendLine("\n**Bóc tách theo Tiết diện:**");
					stringBuilder.AppendLine("| Tiết diện | Số lượng | Khối lượng (m³) | Tỷ lệ |");
					stringBuilder.AppendLine("| :--- | :---: | :---: | :---: |");
					foreach (KeyValuePair<string, (int, double)> item4 in dictionary.OrderByDescending((KeyValuePair<string, (int Count, double Volume)> x) => x.Value.Volume))
					{
						double value = ((num3 <= 0.0) ? 0.0 : (item4.Value.Item2 / num3 * 100.0));
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder8 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(17, 4, stringBuilder2);
						handler.AppendLiteral("| ");
						handler.AppendFormatted(item4.Key);
						handler.AppendLiteral(" | ");
						handler.AppendFormatted(item4.Value.Item1);
						handler.AppendLiteral(" | ");
						handler.AppendFormatted(item4.Value.Item2, "F2");
						handler.AppendLiteral(" m³ | ");
						handler.AppendFormatted(value, "F1");
						handler.AppendLiteral("% |");
						stringBuilder8.AppendLine(ref handler);
					}
				}
				if (dictionary2.Count > 1)
				{
					stringBuilder.AppendLine("\n**Bóc tách theo Tầng:**");
					stringBuilder.AppendLine("| Tầng / Cao trình | Số lượng | Khối lượng (m³) |");
					stringBuilder.AppendLine("| :--- | :---: | :---: |");
					foreach (KeyValuePair<string, (int, double)> item5 in dictionary2.OrderBy((KeyValuePair<string, (int Count, double Volume)> x) => x.Key))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder9 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(13, 3, stringBuilder2);
						handler.AppendLiteral("| ");
						handler.AppendFormatted(item5.Key);
						handler.AppendLiteral(" | ");
						handler.AppendFormatted(item5.Value.Item1);
						handler.AppendLiteral(" | ");
						handler.AppendFormatted(item5.Value.Item2, "F2");
						handler.AppendLiteral(" m³ |");
						stringBuilder9.AppendLine(ref handler);
					}
				}
				stringBuilder.AppendLine();
				JObject item = new JObject
				{
					["category"] = item2.Item2,
					["count"] = list2.Count,
					["volume_m3"] = Math.Round(num3, 2)
				};
				jArray.Add(item);
			}
			if (list.Count > 1)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder10 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(54, 2, stringBuilder2);
				handler.AppendLiteral("---\n**TỔNG CỘNG TOÀN BỘ MÔ HÌNH:** **");
				handler.AppendFormatted(num, "F2");
				handler.AppendLiteral(" m³** (");
				handler.AppendFormatted(num2);
				handler.AppendLiteral(" cấu kiện)");
				stringBuilder10.AppendLine(ref handler);
			}
			mcpToolResult_0.Data["total_volume_m3"] = Math.Round(num, 2);
			mcpToolResult_0.Data["total_elements"] = num2;
			mcpToolResult_0.Data["categories"] = jArray;
			mcpToolResult_0.Data["message"] = stringBuilder.ToString().TrimEnd();
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Loi khi thong ke the tich be tong: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_elements_detail", "Lay chi tiet thong tin hinh hoc (tiet dien b x h, chieu dai, the tich, tang) cua cac cau kien Dam, Cot, San trong Revit", "{\"type\":\"object\",\"properties\":{\"category\":{\"type\":\"string\",\"description\":\"Loai cau kien: 'beam' (dam), 'column' (cot), 'floor' (san), hoac 'selected' (cau kien dang chon)\"}}}")]
	private void prxLFpmciey(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				JToken? jToken = jobject_0["category"];
				if (jToken == null)
				{
					obj = null;
				}
				else
				{
					string text = jToken.ToString();
					if (text != null)
					{
						obj = text.ToLowerInvariant();
						if (obj != null)
						{
							goto IL_001b;
						}
					}
					else
					{
						obj = null;
					}
				}
			}
			obj = "beam";
			goto IL_001b;
			IL_001b:
			string text2 = (string)obj;
			List<Element> list = new List<Element>();
			string text3 = "Dầm kết cấu (Beams)";
			if (!text2.Contains("select") && !text2.Contains("chon"))
			{
				if (text2.Contains("col") || text2.Contains("cot"))
				{
					text3 = "Cột kết cấu (Columns)";
					list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToList();
				}
				else if (!text2.Contains("floor") && !text2.Contains("san"))
				{
					text3 = "Dầm kết cấu (Beams)";
					list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToList();
				}
				else
				{
					text3 = "Sàn kết cấu (Floors)";
					list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToList();
				}
			}
			else
			{
				text3 = "Cấu kiện đang chọn trên màn hình";
				ICollection<ElementId> collection = uiapplication_0.ActiveUIDocument?.Selection?.GetElementIds();
				if (collection != null)
				{
					foreach (ElementId item in collection)
					{
						Element element = document_0.GetElement(item);
						if (element != null && element.Category != null)
						{
							list.Add(element);
						}
					}
				}
			}
			if (list.Count != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
				handler.AppendLiteral("\ud83d\udccb **DANH SÁCH CHI TIẾT ");
				handler.AppendFormatted(text3.ToUpperInvariant());
				handler.AppendLiteral("**");
				stringBuilder3.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
				handler.AppendLiteral("• Tổng số lượng: **");
				handler.AppendFormatted(list.Count);
				handler.AppendLiteral("** cấu kiện");
				stringBuilder4.AppendLine(ref handler);
				IOrderedEnumerable<IGrouping<string, Element>> orderedEnumerable = from g in list.GroupBy((Element e) =>
					{
						Element element2 = document_0.GetElement(e.GetTypeId());
						return (element2 != null && !string.IsNullOrWhiteSpace(element2.Name)) ? element2.Name : e.Name;
					})
					orderby g.Count() descending
					select g;
				stringBuilder.AppendLine("\n| Tiết diện | Số lượng | Chiều dài TB / Kích thước | Tầng phân bổ |");
				stringBuilder.AppendLine("| :--- | :---: | :---: | :--- |");
				foreach (IGrouping<string, Element> item2 in orderedEnumerable)
				{
					int value = item2.Count();
					string key = item2.Key;
					double num = 0.0;
					int num2 = 0;
					HashSet<string> hashSet = new HashSet<string>();
					foreach (Element item3 in item2)
					{
						double num3 = item3.get_Parameter(BuiltInParameter.STRUCTURAL_FRAME_CUT_LENGTH)?.AsDouble() ?? item3.get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM)?.AsDouble() ?? 0.0;
						if (num3 > 0.01)
						{
							num += num3 * 0.3048;
							num2++;
						}
						ElementId elementId = item3.LevelId;
						if (!(elementId == null) && !(elementId == ElementId.InvalidElementId))
						{
							goto IL_020a;
						}
						Parameter parameter = item3.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
						object obj2;
						if (parameter != null)
						{
							obj2 = parameter.AsElementId();
							if (obj2 != null)
							{
								goto IL_02d8;
							}
						}
						else
						{
							obj2 = null;
						}
						Parameter parameter2 = item3.get_Parameter(BuiltInParameter.SCHEDULE_BASE_LEVEL_PARAM);
						if (parameter2 == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = parameter2.AsElementId();
							if (obj2 != null)
							{
								goto IL_02d8;
							}
						}
						obj2 = ElementId.InvalidElementId;
						goto IL_02d8;
						IL_02d8:
						elementId = (ElementId)obj2;
						goto IL_020a;
						IL_020a:
						if (elementId != null && elementId != ElementId.InvalidElementId && document_0.GetElement(elementId) is Level level && !string.IsNullOrEmpty(level.Name))
						{
							hashSet.Add(level.Name);
						}
					}
					string value2 = ((num2 <= 0) ? "-" : $"L = {num / (double)num2:F2} m");
					string text4 = ((hashSet.Count <= 0) ? "Toàn nhà" : string.Join(", ", hashSet.Take(3)));
					if (hashSet.Count > 3)
					{
						text4 += $" (+{hashSet.Count - 3} tầng)";
					}
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(17, 4, stringBuilder2);
					handler.AppendLiteral("| **");
					handler.AppendFormatted(key);
					handler.AppendLiteral("** | ");
					handler.AppendFormatted(value);
					handler.AppendLiteral(" | ");
					handler.AppendFormatted(value2);
					handler.AppendLiteral(" | ");
					handler.AppendFormatted(text4);
					handler.AppendLiteral(" |");
					stringBuilder5.AppendLine(ref handler);
				}
				stringBuilder.AppendLine("\n\ud83d\udca1 *Gợi ý: Bạn có thể yêu cầu 'thống kê khối lượng bê tông' hoặc 'bố trí thép' cho từng loại cấu kiện trên.*");
				mcpToolResult_0.Data["total_count"] = list.Count;
				mcpToolResult_0.Data["category"] = text3;
				mcpToolResult_0.Data["message"] = stringBuilder.ToString().TrimEnd();
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = "Không tìm thấy cấu kiện nào thuộc nhóm '" + text3 + "' trong mô hình.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Loi khi trich xuat chi tiet cau kien: " + ex.Message;
		}
	}

	private static double vlYLFtIPexa(object object_1)
	{
		double num = 0.0;
		if ((GeometryObject)object_1 == null)
		{
			return num;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Solid { Volume: >0.0001 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						num += vlYLFtIPexa(instanceGeometry);
					}
				}
			}
			else
			{
				num += solid.Volume;
			}
		}
		return num;
	}

	[McpToolAttribute("revit_get_titleblock_types", "Lay danh sach tat ca cac TitleBlock FamilySymbol (Metric)", "{\"type\":\"object\",\"properties\":{}}")]
	private void Mw4LFz39Ogp(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<FamilySymbol> list = (from FamilySymbol s in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol))
				orderby s.FamilyName, s.Name
				select s).ToList();
			JArray jArray = new JArray();
			foreach (FamilySymbol item2 in list)
			{
				JObject item = new JObject
				{
					["name"] = item2.Name,
					["familyName"] = item2.FamilyName,
					["id"] = item2.Id.Value
				};
				jArray.Add(item);
			}
			mcpToolResult_0.Data["titleblocks"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay TitleBlock types: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_view_sheet", "Tao mot Sheet moi tu TitleBlock (Metric)", "{\"type\":\"object\",\"properties\":{\"titleBlockTypeId\":{\"type\":\"integer\"},\"sheetNumber\":{\"type\":\"string\"},\"sheetName\":{\"type\":\"string\"}},\"required\":[\"titleBlockTypeId\"]}", RequiresTransaction = true)]
	private void fDhLYVb0VjC(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId titleBlockTypeId = ElementIdCompat.KSInAEUoaV8(jobject_0["titleBlockTypeId"].Value<int>());
			ViewSheet viewSheet = ViewSheet.Create(document_0, titleBlockTypeId);
			if (viewSheet != null)
			{
				if (jobject_0["sheetNumber"] != null)
				{
					viewSheet.SheetNumber = jobject_0["sheetNumber"].Value<string>();
				}
				if (jobject_0["sheetName"] != null)
				{
					viewSheet.Name = jobject_0["sheetName"].Value<string>();
				}
				mcpToolResult_0.Data["id"] = viewSheet.Id.Value;
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = "Da tao Sheet: " + viewSheet.SheetNumber + " - " + viewSheet.Name;
			}
			else
			{
				mcpToolResult_0.Error = "Khong the tao ViewSheet.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao ViewSheet: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_place_view_on_sheet", "Dat mot View (vi du Section, Plan) len Sheet (vi tri Center toa do Metric)", "{\"type\":\"object\",\"properties\":{\"sheetId\":{\"type\":\"integer\"},\"viewId\":{\"type\":\"integer\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"}},\"required\":[\"sheetId\",\"viewId\",\"x\",\"y\"]}", RequiresTransaction = true)]
	private void z3kLYnijWXO(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int int_ = jobject_0["sheetId"].Value<int>();
			int int_2 = jobject_0["viewId"].Value<int>();
			double x = McpUnitHelper.oMPLKCxaIFv(jobject_0["x"].Value<double>());
			double y = McpUnitHelper.oMPLKCxaIFv(jobject_0["y"].Value<double>());
			ElementId viewSheetId = ElementIdCompat.KSInAEUoaV8(int_);
			ElementId viewId = ElementIdCompat.KSInAEUoaV8(int_2);
			XYZ point = new XYZ(x, y, 0.0);
			if (Viewport.CanAddViewToSheet(document_0, viewSheetId, viewId))
			{
				Viewport viewport = Viewport.Create(document_0, viewSheetId, viewId, point);
				if (viewport == null)
				{
					mcpToolResult_0.Error = "Khong the tao Viewport.";
					return;
				}
				mcpToolResult_0.Data["id"] = viewport.Id.Value;
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = "Dat View len Sheet thanh cong.";
			}
			else
			{
				mcpToolResult_0.Error = "Khong the add View nay vao Sheet (View co the da duoc add vao sheet khac hoac view type khong hop le).";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi dat View len Sheet: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_viewport_info", "Lay thong tin toa do vi tri va bao outline cua Viewport tren Sheet (Metric)", "{\"type\":\"object\",\"properties\":{\"viewportId\":{\"type\":\"integer\"}},\"required\":[\"viewportId\"]}")]
	private void IZjLYs4swPx(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["viewportId"].Value<int>());
			if (!(document_0.GetElement(id) is Viewport viewport))
			{
				mcpToolResult_0.Error = "Khong tim thay Viewport.";
				return;
			}
			XYZ boxCenter = viewport.GetBoxCenter();
			Outline boxOutline = viewport.GetBoxOutline();
			JObject value = new JObject
			{
				["x"] = McpUnitHelper.NaILKiM0nmS(boxCenter.X),
				["y"] = McpUnitHelper.NaILKiM0nmS(boxCenter.Y),
				["z"] = McpUnitHelper.NaILKiM0nmS(boxCenter.Z)
			};
			JObject value2 = new JObject
			{
				["min_x"] = McpUnitHelper.NaILKiM0nmS(boxOutline.MinimumPoint.X),
				["min_y"] = McpUnitHelper.NaILKiM0nmS(boxOutline.MinimumPoint.Y),
				["max_x"] = McpUnitHelper.NaILKiM0nmS(boxOutline.MaximumPoint.X),
				["max_y"] = McpUnitHelper.NaILKiM0nmS(boxOutline.MaximumPoint.Y)
			};
			mcpToolResult_0.Data["sheetId"] = viewport.SheetId.bqynAg4Pog4();
			mcpToolResult_0.Data["viewId"] = viewport.ViewId.bqynAg4Pog4();
			mcpToolResult_0.Data["boxCenter"] = value;
			mcpToolResult_0.Data["outline"] = value2;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay thong tin Viewport: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_move_viewport", "Di chuyen BoxCenter cua Viewport tren Sheet den toa do moi (Metric)", "{\"type\":\"object\",\"properties\":{\"viewportId\":{\"type\":\"integer\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"}},\"required\":[\"viewportId\",\"x\",\"y\"]}", RequiresTransaction = true)]
	private void TKLLYH36rEN(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int int_ = jobject_0["viewportId"].Value<int>();
			double x = McpUnitHelper.oMPLKCxaIFv(jobject_0["x"].Value<double>());
			double y = McpUnitHelper.oMPLKCxaIFv(jobject_0["y"].Value<double>());
			ElementId id = ElementIdCompat.KSInAEUoaV8(int_);
			if (!(document_0.GetElement(id) is Viewport viewport))
			{
				mcpToolResult_0.Error = "Khong tim thay Viewport.";
				return;
			}
			viewport.SetBoxCenter(new XYZ(x, y, viewport.GetBoxCenter().Z));
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["message"] = "Di chuyen Viewport thanh cong.";
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi di chuyen Viewport: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_selected_elements", "Lay danh sach toan bo cac cau kien dang duoc chon trong Revit", "{\"type\":\"object\",\"properties\":{}}")]
	public void AqoLYU9N2e8(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
			if (uIDocument != null)
			{
				ICollection<ElementId> elementIds = uIDocument.Selection.GetElementIds();
				if (elementIds != null && elementIds.Count != 0)
				{
					JArray jArray = new JArray();
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder2);
					handler.AppendLiteral("\ud83d\udccc **DANH SACH CAU KIEN DANG CHON (");
					handler.AppendFormatted(elementIds.Count);
					handler.AppendLiteral(" phan tu):**\n");
					stringBuilder3.AppendLine(ref handler);
					stringBuilder.AppendLine("| ID | Category | Ten Cau Kien | Type / Tiet Dien | Tang / Level |");
					stringBuilder.AppendLine("| :--- | :--- | :--- | :--- | :--- |");
					foreach (ElementId item in elementIds)
					{
						Element element = document_0.GetElement(item);
						if (element == null)
						{
							continue;
						}
						Category category = element.Category;
						object obj;
						if (category == null)
						{
							obj = null;
						}
						else
						{
							obj = category.Name;
							if (obj != null)
							{
								goto IL_00d8;
							}
						}
						obj = "None";
						goto IL_00d8;
						IL_00d8:
						string text = (string)obj;
						string name = element.Name;
						Element element2 = document_0.GetElement(element.GetTypeId());
						object obj2;
						if (element2 == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = element2.Name;
							if (obj2 != null)
							{
								goto IL_00fb;
							}
						}
						obj2 = name;
						goto IL_00fb;
						IL_00fb:
						string text2 = (string)obj2;
						string text3 = "N/A";
						if (!(element.LevelId != null) || !(element.LevelId != ElementId.InvalidElementId))
						{
							Parameter parameter = element.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM) ?? element.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
							if (parameter != null && !string.IsNullOrWhiteSpace(parameter.AsString()))
							{
								text3 = parameter.AsString();
							}
						}
						else
						{
							Element element3 = document_0.GetElement(element.LevelId);
							if (element3 != null)
							{
								text3 = element3.Name;
							}
						}
						int num = element.Id.bqynAg4Pog4();
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder4 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(16, 5, stringBuilder2);
						handler.AppendLiteral("| ");
						handler.AppendFormatted(num);
						handler.AppendLiteral(" | ");
						handler.AppendFormatted(text);
						handler.AppendLiteral(" | ");
						handler.AppendFormatted(name);
						handler.AppendLiteral(" | ");
						handler.AppendFormatted(text2);
						handler.AppendLiteral(" | ");
						handler.AppendFormatted(text3);
						handler.AppendLiteral(" |");
						stringBuilder4.AppendLine(ref handler);
						JObject jObject = new JObject
						{
							["id"] = num,
							["category"] = text,
							["name"] = name,
							["typeName"] = text2,
							["level"] = text3
						};
						BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
						if (boundingBoxXYZ != null)
						{
							XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
							jObject["center_x"] = Math.Round(xYZ.X * 304.8, 1);
							jObject["center_y"] = Math.Round(xYZ.Y * 304.8, 1);
							jObject["center_z"] = Math.Round(xYZ.Z * 304.8, 1);
						}
						jArray.Add(jObject);
					}
					mcpToolResult_0.Data["count"] = elementIds.Count;
					mcpToolResult_0.Data["elements"] = jArray;
					mcpToolResult_0.Data["message"] = stringBuilder.ToString();
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["count"] = 0;
					mcpToolResult_0.Data["message"] = "Hien tai chua co cau kien nao duoc chon tren man hinh Revit.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay ActiveUIDocument.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay cau kien dang chon: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_query_elements", "Truy van tim kiem cau kien trong du an theo category, level, type, mark", "{\"type\":\"object\",\"properties\":{\"category\":{\"type\":\"string\",\"description\":\"columns, framing, floors, walls, foundations, rebar, all\"},\"level_name\":{\"type\":\"string\"},\"type_name\":{\"type\":\"string\"},\"mark\":{\"type\":\"string\"},\"limit\":{\"type\":\"integer\"}},\"required\":[\"category\"]}")]
	public void srKLYLsyQ6J(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			string text = (jobject_0.Value<string>("category") ?? "all").ToLowerInvariant();
			string value = jobject_0.Value<string>("level_name")?.ToLowerInvariant();
			string value2 = jobject_0.Value<string>("type_name")?.ToLowerInvariant();
			string value3 = jobject_0.Value<string>("mark")?.ToLowerInvariant();
			int num = jobject_0.Value<int?>("limit") ?? 50;
			FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0).WhereElementIsNotElementType();
			if (!text.Contains("col"))
			{
				if (!text.Contains("beam") && !text.Contains("framing"))
				{
					if (text.Contains("floor") || text.Contains("san"))
					{
						filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_Floors);
					}
					else if (text.Contains("wall") || text.Contains("vach"))
					{
						filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_Walls);
					}
					else if (!text.Contains("found") && !text.Contains("mong"))
					{
						if (text.Contains("rebar") || text.Contains("thep"))
						{
							filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_Rebar);
						}
					}
					else
					{
						filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralFoundation);
					}
				}
				else
				{
					filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralFraming);
				}
			}
			else
			{
				filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralColumns);
			}
			IList<Element> list = filteredElementCollector.ToElements();
			List<Element> list2 = new List<Element>();
			foreach (Element item in list)
			{
				if (item == null)
				{
					continue;
				}
				if (!string.IsNullOrEmpty(value))
				{
					string text2 = "";
					if (item.LevelId != null && item.LevelId != ElementId.InvalidElementId)
					{
						Element element = document_0.GetElement(item.LevelId);
						if (element != null)
						{
							text2 = element.Name;
						}
					}
					if (string.IsNullOrEmpty(text2))
					{
						Parameter parameter = item.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
						if (parameter != null)
						{
							text2 = parameter.AsString() ?? "";
						}
					}
					if (!text2.ToLowerInvariant().Contains(value))
					{
						continue;
					}
				}
				if (string.IsNullOrEmpty(value2))
				{
					goto IL_010d;
				}
				Element element2 = document_0.GetElement(item.GetTypeId());
				object obj;
				if (element2 == null)
				{
					obj = null;
				}
				else
				{
					obj = element2.Name;
					if (obj != null)
					{
						goto IL_017a;
					}
				}
				obj = "";
				goto IL_017a;
				IL_0210:
				object obj2;
				if (!((string)obj2).ToLowerInvariant().Contains(value3))
				{
					continue;
				}
				goto IL_0119;
				IL_0119:
				list2.Add(item);
				if (list2.Count >= num)
				{
					break;
				}
				continue;
				IL_017a:
				if (!((string)obj).ToLowerInvariant().Contains(value2))
				{
					continue;
				}
				goto IL_010d;
				IL_010d:
				if (string.IsNullOrEmpty(value3))
				{
					goto IL_0119;
				}
				Parameter parameter2 = item.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter2 != null)
				{
					obj2 = parameter2.AsString();
					if (obj2 != null)
					{
						goto IL_0210;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "";
				goto IL_0210;
			}
			JArray jArray = new JArray();
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder2);
			handler.AppendLiteral("\ud83d\udd0d **KET QUA TIM KIEM (");
			handler.AppendFormatted(list2.Count);
			handler.AppendLiteral(" cau kien phu hop):**\n");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder.AppendLine("| ID | Ten Cau Kien | Type / Tiet Dien | Mark | Tang / Level |");
			stringBuilder.AppendLine("| :--- | :--- | :--- | :--- | :--- |");
			foreach (Element item2 in list2)
			{
				int num2 = item2.Id.bqynAg4Pog4();
				Element element3 = document_0.GetElement(item2.GetTypeId());
				object obj3;
				if (element3 != null)
				{
					obj3 = element3.Name;
					if (obj3 != null)
					{
						goto IL_0310;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = item2.Name;
				goto IL_0310;
				IL_0331:
				object obj4;
				string text3 = (string)obj4;
				string text4 = "-";
				if (item2.LevelId != null && item2.LevelId != ElementId.InvalidElementId)
				{
					Element element4 = document_0.GetElement(item2.LevelId);
					if (element4 != null)
					{
						text4 = element4.Name;
					}
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 5, stringBuilder2);
				handler.AppendLiteral("| ");
				handler.AppendFormatted(num2);
				handler.AppendLiteral(" | ");
				handler.AppendFormatted(item2.Name);
				handler.AppendLiteral(" | ");
				string text5;
				handler.AppendFormatted(text5);
				handler.AppendLiteral(" | ");
				handler.AppendFormatted(text3);
				handler.AppendLiteral(" | ");
				handler.AppendFormatted(text4);
				handler.AppendLiteral(" |");
				stringBuilder4.AppendLine(ref handler);
				jArray.Add(new JObject
				{
					["id"] = num2,
					["name"] = item2.Name,
					["typeName"] = text5,
					["mark"] = text3,
					["level"] = text4
				});
				continue;
				IL_0310:
				text5 = (string)obj3;
				Parameter parameter3 = item2.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter3 == null)
				{
					obj4 = null;
				}
				else
				{
					obj4 = parameter3.AsString();
					if (obj4 != null)
					{
						goto IL_0331;
					}
				}
				obj4 = "-";
				goto IL_0331;
			}
			mcpToolResult_0.Data["count"] = list2.Count;
			mcpToolResult_0.Data["elements"] = jArray;
			mcpToolResult_0.Data["message"] = stringBuilder.ToString();
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi truy van cau kien: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_rebar_quantities", "Thong ke khoi luong thep (Rebar) chi tiet theo duong kinh phi (D6-D32), tong chieu dai va khoi luong (kg, tan)", "{\"type\":\"object\",\"properties\":{\"scope\":{\"type\":\"string\",\"description\":\"active_view hoac all (mac dinh: all)\"}}}")]
	public void nbILYCL0TPU(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			FilteredElementCollector filteredElementCollector = (((jobject_0.Value<string>("scope") ?? "all").ToLowerInvariant() == "active_view" && document_0.ActiveView != null) ? new FilteredElementCollector(document_0, document_0.ActiveView.Id) : new FilteredElementCollector(document_0));
			List<Rebar> list = filteredElementCollector.OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().Cast<Rebar>()
				.ToList();
			if (list.Count != 0)
			{
				IOrderedEnumerable<IGrouping<int, Rebar>> orderedEnumerable = from g in list.GroupBy((Rebar r) =>
					{
						RebarBarType rebarBarType = document_0.GetElement(r.GetTypeId()) as RebarBarType;
						double num9 = 10.0;
						if (rebarBarType != null)
						{
							num9 = Math.Round(rebarBarType.BarModelDiameter * 304.8, 0);
						}
						return (int)num9;
					})
					orderby g.Key
					select g;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("\ud83d\udcca **BANG THONG KE KHOI LUONG COT THEP (REBAR SCHEDULE)**\n");
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(43, 1, stringBuilder2);
				handler.AppendLiteral("• Tong so thanh thep mo hinh: **");
				handler.AppendFormatted(list.Count);
				handler.AppendLiteral("** elements");
				stringBuilder3.AppendLine(ref handler);
				stringBuilder.AppendLine("\n| Duong kinh | So thanh / tap hop | Tong chieu dai (m) | Dm (kg/m) | Khoi luong (kg) | Khoi luong (Tan) |");
				stringBuilder.AppendLine("| :--- | :---: | :---: | :---: | :---: | :---: |");
				double num = 0.0;
				double num2 = 0.0;
				JArray jArray = new JArray();
				foreach (IGrouping<int, Rebar> item in orderedEnumerable)
				{
					int key = item.Key;
					double num3 = (double)(key * key) / 162.0;
					double num4 = 0.0;
					int num5 = 0;
					foreach (Rebar item2 in item)
					{
						int num6 = ((item2.Quantity <= 0) ? 1 : item2.Quantity);
						num5 += num6;
						double num7 = item2.TotalLength;
						if (!(num7 >= 0.001))
						{
							num7 = ((Element)item2).get_Parameter(BuiltInParameter.REBAR_ELEM_TOTAL_LENGTH)?.AsDouble() ?? ((((Element)item2).get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM)?.AsDouble() ?? 0.0) * (double)num6);
						}
						num4 += num7 * 0.3048;
					}
					double num8 = num4 * num3;
					double value = num8 / 1000.0;
					num += num8;
					num2 += num4;
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(35, 7, stringBuilder2);
					handler.AppendLiteral("| **D");
					handler.AppendFormatted(key);
					handler.AppendLiteral("** (Phi ");
					handler.AppendFormatted(key);
					handler.AppendLiteral(") | ");
					handler.AppendFormatted(num5);
					handler.AppendLiteral(" | ");
					handler.AppendFormatted(num4, "F2");
					handler.AppendLiteral(" | ");
					handler.AppendFormatted(num3, "F3");
					handler.AppendLiteral(" | ");
					handler.AppendFormatted(num8, "F1");
					handler.AppendLiteral(" | **");
					handler.AppendFormatted(value, "F3");
					handler.AppendLiteral("** |");
					stringBuilder4.AppendLine(ref handler);
					jArray.Add(new JObject
					{
						["diameter"] = key,
						["count"] = num5,
						["length_m"] = Math.Round(num4, 2),
						["unit_weight_kg_m"] = Math.Round(num3, 3),
						["weight_kg"] = Math.Round(num8, 1),
						["weight_ton"] = Math.Round(value, 3)
					});
				}
				double value2 = num / 1000.0;
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(46, 3, stringBuilder2);
				handler.AppendLiteral("| **TONG CONG** | - | **");
				handler.AppendFormatted(num2, "F2");
				handler.AppendLiteral("** | - | **");
				handler.AppendFormatted(num, "F1");
				handler.AppendLiteral("** | **");
				handler.AppendFormatted(value2, "F3");
				handler.AppendLiteral("** |");
				stringBuilder5.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(40, 2, stringBuilder2);
				handler.AppendLiteral("\n\ud83d\udc49 **Tong khoi luong thep: ");
				handler.AppendFormatted(value2, "F3");
				handler.AppendLiteral(" Tan (");
				handler.AppendFormatted(num, "F1");
				handler.AppendLiteral(" kg)**");
				stringBuilder6.AppendLine(ref handler);
				mcpToolResult_0.Data["total_rebars"] = list.Count;
				mcpToolResult_0.Data["total_length_m"] = Math.Round(num2, 2);
				mcpToolResult_0.Data["total_weight_kg"] = Math.Round(num, 1);
				mcpToolResult_0.Data["total_weight_ton"] = Math.Round(value2, 3);
				mcpToolResult_0.Data["diameters"] = jArray;
				mcpToolResult_0.Data["message"] = stringBuilder.ToString();
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["count"] = 0;
				mcpToolResult_0.Data["message"] = "Khong tim thay thanh cot thep (Rebar) nao trong pham vi chi dinh.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi thong ke khoi luong thep: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_beam_supports", "Nhan dien cac goi do (Cot hoac Dam do) o 2 dau cua mot Dam va tinh nhip thong thuy L0", "{\"type\":\"object\",\"properties\":{\"beam_id\":{\"type\":\"integer\"}},\"required\":[\"beam_id\"]}")]
	public void TG2LYiDN3wd(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int num = jobject_0["beam_id"].Value<int>();
			if (!(document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num)) is FamilyInstance { Category: not null } familyInstance) || familyInstance.Category.Id.bqynAg4Pog4() != -2001320)
			{
				mcpToolResult_0.Error = "Khong tim thay Dam (Structural Framing) hop le voi ID: " + num;
			}
			else if (familyInstance.Location is LocationCurve locationCurve)
			{
				XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
				XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
				double num2 = locationCurve.Curve.Length * 304.8;
				(endPoint2 - endPoint).Normalize();
				Element element = caMLYe7C7pI(document_0, endPoint, familyInstance.Id);
				Element element2 = caMLYe7C7pI(document_0, endPoint2, familyInstance.Id);
				JObject jObject = UaNLYlA0HH1(element);
				JObject jObject2 = UaNLYlA0HH1(element2);
				double num3 = num2;
				if (element != null)
				{
					num3 -= 150.0;
				}
				if (element2 != null)
				{
					num3 -= 150.0;
				}
				if (num3 < 100.0)
				{
					num3 = num2;
				}
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(37, 2, stringBuilder2);
				handler.AppendLiteral("\ud83c\udf09 **PHAN TICH GOI DO DAM ");
				handler.AppendFormatted(familyInstance.Name);
				handler.AppendLiteral(" (ID: ");
				handler.AppendFormatted(num);
				handler.AppendLiteral("):**\n");
				stringBuilder3.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
				handler.AppendLiteral("• Chieu dai truc dam (L): **");
				handler.AppendFormatted(num2, "F0");
				handler.AppendLiteral(" mm**");
				stringBuilder4.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder2);
				handler.AppendLiteral("• Nhip thong thuy uoc tinh (L0): **");
				handler.AppendFormatted(num3, "F0");
				handler.AppendLiteral(" mm**");
				stringBuilder5.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("• Goi trai (Dau 1): **");
				handler.AppendFormatted(jObject["description"]);
				handler.AppendLiteral("**");
				stringBuilder6.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
				handler.AppendLiteral("• Goi phai (Dau 2): **");
				handler.AppendFormatted(jObject2["description"]);
				handler.AppendLiteral("**");
				stringBuilder7.AppendLine(ref handler);
				mcpToolResult_0.Data["beam_id"] = num;
				mcpToolResult_0.Data["length_mm"] = Math.Round(num2, 1);
				mcpToolResult_0.Data["clear_span_mm"] = Math.Round(num3, 1);
				mcpToolResult_0.Data["start_support"] = jObject;
				mcpToolResult_0.Data["end_support"] = jObject2;
				mcpToolResult_0.Data["message"] = stringBuilder.ToString();
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Dam khong co LocationCurve.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi nhan dien goi do dam: " + ex.Message;
		}
	}

	private Element caMLYe7C7pI(Document document_0, XYZ xyz_0, ElementId elementId_0)
	{
		double num = 1.6404199475065617;
		BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(xyz_0 - new XYZ(num, num, num), xyz_0 + new XYZ(num, num, num)));
		IList<Element> list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().WherePasses(filter)
			.ToElements();
		if (list.Count <= 0)
		{
			foreach (Element item in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().WherePasses(filter)
				.ToElements())
			{
				if (item.Id != elementId_0)
				{
					return item;
				}
			}
			IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsNotElementType().WherePasses(filter)
				.ToElements();
			if (list2.Count <= 0)
			{
				return null;
			}
			return list2[0];
		}
		return list[0];
	}

	private JObject UaNLYlA0HH1(Element element_0)
	{
		JObject jObject = new JObject();
		int num;
		object obj;
		if (element_0 != null)
		{
			num = element_0.Id.bqynAg4Pog4();
			Category category = element_0.Category;
			if (category != null)
			{
				obj = category.Name;
				if (obj != null)
				{
					goto IL_0033;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Cau kien";
			goto IL_0033;
		}
		jObject["type"] = "Console / Tu do";
		jObject["id"] = -1;
		jObject["description"] = "Khong tim thay goi (Dau Mut / Console)";
		return jObject;
		IL_0033:
		string text = (string)obj;
		string name = element_0.Name;
		jObject["type"] = text;
		jObject["id"] = num;
		jObject["name"] = name;
		jObject["description"] = $"{text}: {name} (ID: {num})";
		return jObject;
	}

	[McpToolAttribute("revit_get_schedule_table", "Doc toan bo du lieu bang thong ke (Schedule) trong Revit thanh Markdown table va JSON", "{\"type\":\"object\",\"properties\":{\"schedule_name\":{\"type\":\"string\"},\"schedule_id\":{\"type\":\"integer\"}}}")]
	public void hKSLYMMu0eH(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ViewSchedule viewSchedule = null;
			if (jobject_0["schedule_id"] != null)
			{
				int int_ = jobject_0["schedule_id"].Value<int>();
				viewSchedule = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as ViewSchedule;
			}
			else if (jobject_0["schedule_name"] != null)
			{
				string S7iPQmp7o84 = jobject_0["schedule_name"].Value<string>().ToLowerInvariant();
				viewSchedule = new FilteredElementCollector(document_0).OfClass(typeof(ViewSchedule)).Cast<ViewSchedule>().FirstOrDefault((ViewSchedule s) => !s.IsTemplate && s.Name.ToLowerInvariant().Contains(S7iPQmp7o84));
			}
			if (viewSchedule != null)
			{
				TableSectionData sectionData = viewSchedule.GetTableData().GetSectionData(SectionType.Body);
				int numberOfRows = sectionData.NumberOfRows;
				int numberOfColumns = sectionData.NumberOfColumns;
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(37, 3, stringBuilder2);
				handler.AppendLiteral("\ud83d\udcca **BANG THONG KE: ");
				handler.AppendFormatted(viewSchedule.Name);
				handler.AppendLiteral("** (");
				handler.AppendFormatted(numberOfRows);
				handler.AppendLiteral(" dong, ");
				handler.AppendFormatted(numberOfColumns);
				handler.AppendLiteral(" cot)\n");
				stringBuilder3.AppendLine(ref handler);
				JArray jArray = new JArray();
				for (int num = 0; num < numberOfRows; num++)
				{
					List<string> list = new List<string>();
					JArray jArray2 = new JArray();
					for (int num2 = 0; num2 < numberOfColumns; num2++)
					{
						string text = sectionData.GetCellText(num, num2) ?? "";
						text = text.Replace("|", "\\|").Trim();
						list.Add(text);
						jArray2.Add(text);
					}
					jArray.Add(jArray2);
					stringBuilder.AppendLine("| " + string.Join(" | ", list) + " |");
					if (num == 0)
					{
						stringBuilder.AppendLine("| " + string.Join(" | ", list.Select((string _) => ":---")) + " |");
					}
				}
				mcpToolResult_0.Data["schedule_name"] = viewSchedule.Name;
				mcpToolResult_0.Data["rows_count"] = numberOfRows;
				mcpToolResult_0.Data["columns_count"] = numberOfColumns;
				mcpToolResult_0.Data["table_data"] = jArray;
				mcpToolResult_0.Data["message"] = stringBuilder.ToString();
				mcpToolResult_0.Success = true;
				return;
			}
			var list2 = (from ViewSchedule s in new FilteredElementCollector(document_0).OfClass(typeof(ViewSchedule))
				where !s.IsTemplate
				select new
				{
					Name = s.Name,
					Id = s.Id.bqynAg4Pog4()
				}).ToList();
			JArray jArray3 = new JArray();
			StringBuilder stringBuilder4 = new StringBuilder();
			stringBuilder4.AppendLine("\ud83d\udccb **DANH SACH CAC BANG THONG KE (SCHEDULES) TRONG DU AN:**\n");
			foreach (var item in list2)
			{
				StringBuilder stringBuilder2 = stringBuilder4;
				StringBuilder stringBuilder5 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(15, 2, stringBuilder2);
				handler.AppendLiteral("• **");
				handler.AppendFormatted(item.Name);
				handler.AppendLiteral("** (ID: `");
				handler.AppendFormatted(item.Id);
				handler.AppendLiteral("`)");
				stringBuilder5.AppendLine(ref handler);
				jArray3.Add(new JObject
				{
					["id"] = item.Id,
					["name"] = item.Name
				});
			}
			stringBuilder4.AppendLine("\n\ud83d\udc49 *Vui long truyen 'schedule_id' hoac 'schedule_name' de trich xuat du lieu.*");
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["available_schedules"] = jArray3;
			mcpToolResult_0.Data["message"] = stringBuilder4.ToString();
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi doc bang Schedule: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_levels_and_grids", "Lay toan bo he Level (cao do) va Grid (luoi truc) kem khoang cach nhip giua cac truc lien tiep", "{\"type\":\"object\",\"properties\":{}}")]
	public void B6DLY9d3rTw(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<Level> list = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList();
			List<Grid> list2 = (from Grid g in new FilteredElementCollector(document_0).OfClass(typeof(Grid))
				orderby g.Name
				select g).ToList();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("\ud83d\udcd0 **HE LEVEL VA LUOI TRUC KET CAU DU AN**\n");
			stringBuilder.AppendLine("### \ud83c\udfe2 Cao do cac tang (Levels):");
			stringBuilder.AppendLine("| ID | Ten Tang | Cao do (m) | Cao do (mm) |");
			stringBuilder.AppendLine("| :--- | :--- | :---: | :---: |");
			JArray jArray = new JArray();
			foreach (Level item in list)
			{
				double num = item.Elevation * 0.3048;
				double value = num * 1000.0;
				int num2 = item.Id.bqynAg4Pog4();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(19, 4, stringBuilder2);
				handler.AppendLiteral("| ");
				handler.AppendFormatted(num2);
				handler.AppendLiteral(" | **");
				handler.AppendFormatted(item.Name);
				handler.AppendLiteral("** | ");
				handler.AppendFormatted(num, "+0.000;-0.000;0.000");
				handler.AppendLiteral(" m | ");
				handler.AppendFormatted(value, "F0");
				handler.AppendLiteral(" |");
				stringBuilder3.AppendLine(ref handler);
				jArray.Add(new JObject
				{
					["id"] = num2,
					["name"] = item.Name,
					["elevation_m"] = Math.Round(num, 3),
					["elevation_mm"] = Math.Round(value, 1)
				});
			}
			stringBuilder.AppendLine("\n### \ud83d\udccf Luoi truc (Grids):");
			stringBuilder.AppendLine("| ID | Ten Truc | Toa do Tim (X, Y) | Huong Truc |");
			stringBuilder.AppendLine("| :--- | :--- | :--- | :--- |");
			JArray jArray2 = new JArray();
			foreach (Grid item2 in list2)
			{
				int num3 = item2.Id.bqynAg4Pog4();
				string text = "Xien";
				string value2 = "-";
				if (item2.Curve is Line line)
				{
					XYZ xYZ = (line.GetEndPoint(0) + line.GetEndPoint(1)) * 0.5;
					value2 = $"({xYZ.X * 304.8:F0}, {xYZ.Y * 304.8:F0})";
					XYZ xYZ2 = (line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize();
					if (Math.Abs(xYZ2.X) < 0.05)
					{
						text = "Doc (Y)";
					}
					else if (Math.Abs(xYZ2.Y) < 0.05)
					{
						text = "Ngang (X)";
					}
				}
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(17, 4, stringBuilder2);
				handler.AppendLiteral("| ");
				handler.AppendFormatted(num3);
				handler.AppendLiteral(" | **");
				handler.AppendFormatted(item2.Name);
				handler.AppendLiteral("** | ");
				handler.AppendFormatted(value2);
				handler.AppendLiteral(" | ");
				handler.AppendFormatted(text);
				handler.AppendLiteral(" |");
				stringBuilder4.AppendLine(ref handler);
				jArray2.Add(new JObject
				{
					["id"] = num3,
					["name"] = item2.Name,
					["direction"] = text
				});
			}
			mcpToolResult_0.Data["levels"] = jArray;
			mcpToolResult_0.Data["grids"] = jArray2;
			mcpToolResult_0.Data["message"] = stringBuilder.ToString();
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay Level va Grid: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_model_warnings", "Kiem tra va liet ke tat ca cac canh bao (Warnings) trong mo hinh Revit, phan loai kiem soat chat luong BIM", "{\"type\":\"object\",\"properties\":{}}")]
	public void wNmLYxZyWnp(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			IList<FailureMessage> warnings = document_0.GetWarnings();
			if (warnings != null && warnings.Count != 0)
			{
				IOrderedEnumerable<IGrouping<string, FailureMessage>> orderedEnumerable = from w in warnings
					group w by w.GetDescriptionText() ?? "Loi khong xac dinh" into g
					orderby g.Count() descending
					select g;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("⚠\ufe0f **KIEM TOAN CANH BAO MO HINH (WARNINGS AUDIT)**\n");
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(44, 1, stringBuilder2);
				handler.AppendLiteral("• Tong so luong Warnings: **");
				handler.AppendFormatted(warnings.Count);
				handler.AppendLiteral("** loi phat hien");
				stringBuilder3.AppendLine(ref handler);
				stringBuilder.AppendLine("\n| Loai Canh Bao | So Luong | Element IDs dai dien |");
				stringBuilder.AppendLine("| :--- | :---: | :--- |");
				JArray jArray = new JArray();
				foreach (IGrouping<string, FailureMessage> item in orderedEnumerable)
				{
					int num = item.Count();
					string key = item.Key;
					IEnumerable<string> enumerable = from id in item.SelectMany((FailureMessage w) => w.GetFailingElements()).Take(5)
						select id.bqynAg4Pog4().ToString();
					string value = string.Join(", ", enumerable);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(14, 3, stringBuilder2);
					handler.AppendLiteral("| ");
					handler.AppendFormatted(key);
					handler.AppendLiteral(" | **");
					handler.AppendFormatted(num);
					handler.AppendLiteral("** | ");
					handler.AppendFormatted(value);
					handler.AppendLiteral(" |");
					stringBuilder4.AppendLine(ref handler);
					jArray.Add(new JObject
					{
						["description"] = key,
						["count"] = num,
						["sample_failing_ids"] = JArray.FromObject(enumerable)
					});
				}
				mcpToolResult_0.Data["total_warnings"] = warnings.Count;
				mcpToolResult_0.Data["warning_groups"] = jArray;
				mcpToolResult_0.Data["message"] = stringBuilder.ToString();
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["count"] = 0;
				mcpToolResult_0.Data["message"] = "\ud83c\udf89 Mo hinh hoan hao! Khong co bat ky Warning nao trong du an.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi kiem tra Warnings: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_drafting_view", "Tao mot 2D Drafting View moi voi ten va ti le scale chi dinh", "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"},\"scale\":{\"type\":\"integer\",\"description\":\"Ti le ban ve (vi du 20, 50, 100), mac dinh 50\"}},\"required\":[\"name\"]}", RequiresTransaction = true)]
	public void iJ5LYmvK1Hu(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			string text = jobject_0["name"].Value<string>();
			int num = jobject_0.Value<int?>("scale") ?? 50;
			ViewFamilyType viewFamilyType = new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Drafting);
			if (viewFamilyType == null)
			{
				mcpToolResult_0.Error = "Khong tim thay ViewFamilyType cho Drafting View.";
				return;
			}
			ViewDrafting viewDrafting = ViewDrafting.Create(document_0, viewFamilyType.Id);
			viewDrafting.Name = text;
			viewDrafting.Scale = num;
			int num2 = viewDrafting.Id.bqynAg4Pog4();
			mcpToolResult_0.Data["view_id"] = num2;
			mcpToolResult_0.Data["name"] = text;
			mcpToolResult_0.Data["scale"] = num;
			mcpToolResult_0.Data["message"] = $"Tao thanh cong Drafting View: '{text}' (Scale 1:{num}, ID: {num2}).";
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Drafting View: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_duplicate_view", "Nhan ban (Duplicate) mot View: sao chep doc lap, kem ghi chu 2D hoac phu thuoc", "{\"type\":\"object\",\"properties\":{\"view_id\":{\"type\":\"integer\"},\"new_name\":{\"type\":\"string\"},\"duplicate_option\":{\"type\":\"string\",\"description\":\"simple, with_detailing, dependent (mac dinh: with_detailing)\"}}}", RequiresTransaction = true)]
	public void B93LYjIIKT8(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View view = document_0.ActiveView;
			if (jobject_0["view_id"] != null)
			{
				int int_ = jobject_0["view_id"].Value<int>();
				view = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as View;
			}
			if (view == null)
			{
				mcpToolResult_0.Error = "Khong tim thay View can duplicate.";
				return;
			}
			string text = (jobject_0.Value<string>("duplicate_option") ?? "with_detailing").ToLowerInvariant();
			ViewDuplicateOption duplicateOption = ViewDuplicateOption.WithDetailing;
			if (text.Contains("simple") || text.Contains("duplicate_only"))
			{
				duplicateOption = ViewDuplicateOption.Duplicate;
			}
			else if (text.Contains("dep"))
			{
				duplicateOption = ViewDuplicateOption.AsDependent;
			}
			ElementId elementId = view.Duplicate(duplicateOption);
			View view2 = document_0.GetElement(elementId) as View;
			string text2 = jobject_0.Value<string>("new_name");
			if (!string.IsNullOrWhiteSpace(text2) && view2 != null)
			{
				try
				{
					view2.Name = text2;
				}
				catch
				{
				}
			}
			int num = elementId.bqynAg4Pog4();
			mcpToolResult_0.Data["new_view_id"] = num;
			JObject data = mcpToolResult_0.Data;
			object obj2;
			if (view2 != null)
			{
				obj2 = view2.Name;
				if (obj2 != null)
				{
					goto IL_00ca;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_00ca;
			IL_00ca:
			data["name"] = (string?)obj2;
			mcpToolResult_0.Data["message"] = $"Nhan ban thanh cong View '{view.Name}' -> '{view2?.Name}' (ID: {num}).";
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi duplicate View: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_export_view_image", "Xuat anh chup View hoac Sheet ra file hinh anh PNG/JPG chat luong cao", "{\"type\":\"object\",\"properties\":{\"view_id\":{\"type\":\"integer\"},\"output_path\":{\"type\":\"string\"},\"pixel_size\":{\"type\":\"integer\",\"description\":\"Do phan giai pixel chieu rong (mac dinh: 1920)\"}}}")]
	public void GpMLYNTQ7lZ(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View view = document_0.ActiveView;
			if (jobject_0["view_id"] != null)
			{
				int int_ = jobject_0["view_id"].Value<int>();
				view = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as View;
			}
			if (view == null)
			{
				mcpToolResult_0.Error = "Khong tim thay View de xuat anh.";
				return;
			}
			string text = jobject_0.Value<string>("output_path");
			if (string.IsNullOrWhiteSpace(text))
			{
				string text2 = Path.Combine(Path.GetTempPath(), "HtStructural_Exports");
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				string value = string.Join("_", view.Name.Split(Path.GetInvalidFileNameChars()));
				text = Path.Combine(text2, $"{value}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
			}
			int pixelSize = jobject_0.Value<int?>("pixel_size") ?? 1920;
			ImageExportOptions imageExportOptions = new ImageExportOptions
			{
				ExportRange = ExportRange.SetOfViews,
				FilePath = text,
				FitDirection = FitDirectionType.Horizontal,
				HLRandWFViewsFileType = ImageFileType.PNG,
				ImageResolution = ImageResolution.DPI_150,
				PixelSize = pixelSize,
				ShadowViewsFileType = ImageFileType.PNG,
				ZoomType = ZoomFitType.FitToPage
			};
			imageExportOptions.SetViewsAndSheets(new List<ElementId> { view.Id });
			document_0.ExportImage(imageExportOptions);
			mcpToolResult_0.Data["file_path"] = text;
			mcpToolResult_0.Data["view_name"] = view.Name;
			mcpToolResult_0.Data["message"] = "Da xuat anh View '" + view.Name + "' thanh cong: " + text;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi xuat anh View: " + ex.Message;
		}
	}

	internal static bool KCGVZIwqxMZB4SWBIs8Q()
	{
		return xHllV7wq9V6IGqXUZXYQ == null;
	}
}

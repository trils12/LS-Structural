using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class ViewTitleOnSheetMcpTools
{
	private static object DEwPBuwq1XkAHrZN4HoG;

	[McpToolAttribute("revit_set_view_title_on_sheet", "Dat tieu de hien thi tren Sheet (Title on Sheet) cho nhieu View, tuy chon doi ten View. Dung khi ten MC trung nhau giua cac to (VD ten view 'SC25_MC 1-1', title 'MC: 1-1'). items: [{view_id, title, new_name?}]", "{\"type\":\"object\",\"properties\":{\"items\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"view_id\":{\"type\":\"integer\"},\"title\":{\"type\":\"string\"},\"new_name\":{\"type\":\"string\"}}}}},\"required\":[\"items\"]}", RequiresTransaction = true)]
	public static void jwDLpAKAk8o(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (!(jobject_0?["items"] is JArray { Count: not 0 } jArray))
			{
				mcpToolResult_0.Error = "Thieu items [{view_id, title, new_name?}].";
				return;
			}
			JArray jArray2 = new JArray();
			JArray jArray3 = new JArray();
			foreach (JObject item in jArray.OfType<JObject>())
			{
				long valueOrDefault = item.Value<long?>("view_id").GetValueOrDefault();
				View view = ((valueOrDefault <= 0L) ? null : (document_0.GetElement(new ElementId(valueOrDefault)) as View));
				if (view != null)
				{
					JObject jObject = new JObject { ["view_id"] = valueOrDefault };
					try
					{
						string text = item.Value<string>("title");
						if (text != null)
						{
							Parameter parameter = ((Element)view).get_Parameter(BuiltInParameter.VIEW_DESCRIPTION);
							if (parameter == null || parameter.IsReadOnly)
							{
								throw new InvalidOperationException("Title on Sheet read-only");
							}
							parameter.Set(text);
							jObject["title"] = text;
						}
						string text2 = item.Value<string>("new_name");
						if (!string.IsNullOrWhiteSpace(text2) && view.Name != text2)
						{
							view.Name = text2;
							jObject["name"] = view.Name;
						}
						jArray2.Add(jObject);
					}
					catch (Exception ex)
					{
						jArray3.Add(new JObject
						{
							["view_id"] = valueOrDefault,
							["error"] = ex.Message
						});
					}
				}
				else
				{
					jArray3.Add(new JObject
					{
						["view_id"] = valueOrDefault,
						["error"] = "Khong tim thay View"
					});
				}
			}
			mcpToolResult_0.Data["done"] = jArray2;
			mcpToolResult_0.Data["failed"] = jArray3;
			mcpToolResult_0.Data["message"] = "Cap nhat " + jArray2.Count + " view, loi " + jArray3.Count + ".";
			mcpToolResult_0.Success = jArray2.Count > 0;
			if (!mcpToolResult_0.Success)
			{
				mcpToolResult_0.Error = "Khong cap nhat duoc view nao.";
			}
		}
		catch (Exception ex2)
		{
			mcpToolResult_0.Error = "Loi set title on sheet: " + ex2.Message;
		}
	}

	[McpToolAttribute("revit_create_schedule", "Tao bang thong ke (Schedule) theo category voi danh sach truong, loc, sap xep/nhom, tong. category: beam|column|foundation|floor|wall|rebar|stair|OST_xxx. fields: ten tham so hien thi (Mark, Type, Volume...) hoac {name, header, total}. filters: [{field, op: equal|not_equal|contains|not_contains|begins_with|greater|less|has_value, value}]. sort: [{field, descending, group_header, group_footer}]. Neu thieu truong se tra ve danh sach truong kha dung.", "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"},\"category\":{\"type\":\"string\"},\"fields\":{\"type\":\"array\"},\"filters\":{\"type\":\"array\"},\"sort\":{\"type\":\"array\"},\"itemize\":{\"type\":\"boolean\"},\"grand_total\":{\"type\":\"boolean\"},\"grand_total_title\":{\"type\":\"string\"}},\"required\":[\"name\",\"category\",\"fields\"]}", RequiresTransaction = true)]
	public static void Oo5LpFWB7rM(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			string text = ((JToken)object_1).Value<string>((object)"name");
			string text2 = ((JToken)object_1).Value<string>((object)"category");
			BuiltInCategory builtInCategory_;
			if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2))
			{
				mcpToolResult_0.Error = "Thieu name/category.";
			}
			else if (hTILtnhuO9t(text2, out builtInCategory_))
			{
				if (!(((JObject)object_1)["fields"] is JArray { Count: not 0 } jArray))
				{
					mcpToolResult_0.Error = "Thieu fields.";
					return;
				}
				ViewSchedule viewSchedule = ViewSchedule.CreateSchedule(document_0, new ElementId(builtInCategory_));
				viewSchedule.Name = wRtLpzCEs2T(document_0, text);
				ScheduleDefinition definition = viewSchedule.Definition;
				IList<SchedulableField> schedulableFields = definition.GetSchedulableFields();
				Dictionary<string, SchedulableField> dictionary = new Dictionary<string, SchedulableField>(StringComparer.OrdinalIgnoreCase);
				Dictionary<string, SchedulableField> dictionary2 = new Dictionary<string, SchedulableField>();
				foreach (SchedulableField item in schedulableFields)
				{
					string name = item.GetName(document_0);
					if (!string.IsNullOrEmpty(name))
					{
						if (!dictionary.ContainsKey(name))
						{
							dictionary[name] = item;
						}
						string key = ui5LtVYMjfM(name);
						if (!dictionary2.ContainsKey(key))
						{
							dictionary2[key] = item;
						}
					}
				}
				Dictionary<string, ScheduleFieldId> dictionary3 = new Dictionary<string, ScheduleFieldId>(StringComparer.OrdinalIgnoreCase);
				JArray jArray2 = new JArray();
				foreach (JToken item2 in jArray)
				{
					string text3 = null;
					bool flag = false;
					string text4;
					if (item2.Type != JTokenType.Object)
					{
						text4 = item2.ToString();
					}
					else
					{
						text4 = item2.Value<string>("name");
						text3 = item2.Value<string>("header");
						flag = item2.Value<bool?>("total") == true;
					}
					if (string.IsNullOrWhiteSpace(text4))
					{
						continue;
					}
					if (!dictionary.TryGetValue(text4, out var value))
					{
						dictionary2.TryGetValue(ui5LtVYMjfM(text4), out value);
					}
					if (value == null)
					{
						jArray2.Add(text4);
						continue;
					}
					ScheduleField scheduleField = definition.AddField(value);
					if (!string.IsNullOrEmpty(text3))
					{
						scheduleField.ColumnHeading = text3;
					}
					if (flag)
					{
						try
						{
							scheduleField.DisplayType = ScheduleFieldDisplayType.Totals;
						}
						catch
						{
						}
					}
					dictionary3[text4] = scheduleField.FieldId;
				}
				if (dictionary3.Count == 0)
				{
					document_0.Delete(viewSchedule.Id);
					mcpToolResult_0.Error = "Khong them duoc truong nao. Truong kha dung: " + string.Join(", ", dictionary.Keys.Take(80));
					return;
				}
				JArray jArray3 = new JArray();
				if (((JObject)object_1)["filters"] is JArray source)
				{
					foreach (JObject item3 in source.OfType<JObject>())
					{
						try
						{
							string text5 = item3.Value<string>("field");
							if (dictionary3.TryGetValue(text5 ?? "", out var value2))
							{
								ScheduleFilterType scheduleFilterType = PStLtsjbsEV(item3.Value<string>("op"));
								string text6 = item3["value"]?.ToString();
								ScheduleFilter filter;
								if (scheduleFilterType != ScheduleFilterType.HasValue && scheduleFilterType != ScheduleFilterType.HasNoValue)
								{
									filter = ((item3["value"] == null || (item3["value"].Type != JTokenType.Integer && item3["value"].Type != JTokenType.Float)) ? new ScheduleFilter(value2, scheduleFilterType, text6 ?? string.Empty) : new ScheduleFilter(value2, scheduleFilterType, item3.Value<double>("value")));
								}
								else
								{
									filter = new ScheduleFilter(value2, scheduleFilterType);
								}
								definition.AddFilter(filter);
							}
							else
							{
								jArray3.Add("Truong loc chua co trong fields: " + text5);
							}
						}
						catch (Exception ex)
						{
							jArray3.Add(ex.Message);
						}
					}
				}
				if (((JObject)object_1)["sort"] is JArray jArray4)
				{
					foreach (JToken item4 in jArray4)
					{
						try
						{
							string text7 = ((item4.Type != JTokenType.Object) ? item4.ToString() : item4.Value<string>("field"));
							if (!dictionary3.TryGetValue(text7 ?? "", out var value3))
							{
								jArray3.Add("Truong sort chua co trong fields: " + text7);
								continue;
							}
							bool flag2 = item4.Type == JTokenType.Object && item4.Value<bool?>("descending") == true;
							ScheduleSortGroupField scheduleSortGroupField = new ScheduleSortGroupField(value3, flag2 ? ScheduleSortOrder.Descending : ScheduleSortOrder.Ascending);
							if (item4.Type == JTokenType.Object)
							{
								scheduleSortGroupField.ShowHeader = item4.Value<bool?>("group_header") == true;
								scheduleSortGroupField.ShowFooter = item4.Value<bool?>("group_footer") == true;
							}
							definition.AddSortGroupField(scheduleSortGroupField);
						}
						catch (Exception ex2)
						{
							jArray3.Add(ex2.Message);
						}
					}
				}
				definition.IsItemized = ((JToken)object_1).Value<bool?>((object)"itemize") ?? true;
				if (definition.ShowGrandTotal = ((JToken)object_1).Value<bool?>((object)"grand_total") == true)
				{
					try
					{
						definition.ShowGrandTotalTitle = true;
						definition.GrandTotalTitle = ((JToken)object_1).Value<string>((object)"grand_total_title") ?? "TỔNG";
					}
					catch
					{
					}
				}
				mcpToolResult_0.Data["schedule_id"] = viewSchedule.Id.bqynAg4Pog4();
				mcpToolResult_0.Data["name"] = viewSchedule.Name;
				mcpToolResult_0.Data["fields_added"] = new JArray(dictionary3.Keys);
				mcpToolResult_0.Data["fields_missing"] = jArray2;
				if (jArray3.Count > 0)
				{
					mcpToolResult_0.Data["warnings"] = jArray3;
				}
				if (jArray2.Count > 0)
				{
					mcpToolResult_0.Data["available_fields"] = new JArray(dictionary.Keys.Take(120));
				}
				mcpToolResult_0.Data["message"] = "Da tao Schedule '" + viewSchedule.Name + "' voi " + dictionary3.Count + " truong" + ((jArray2.Count <= 0) ? "" : (", thieu " + jArray2.Count)) + ".";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Category khong hop le: " + text2 + ". Dung beam|column|foundation|floor|wall|rebar|stair hoac OST_xxx.";
			}
		}
		catch (Exception ex3)
		{
			mcpToolResult_0.Error = "Loi tao Schedule: " + ex3.Message;
		}
	}

	[McpToolAttribute("revit_place_schedule_on_sheet", "Dat bang thong ke (Schedule) len Sheet tai diem goc TREN-TRAI (x_mm, y_mm toa do giay). Nhan schedule_id hoac schedule_name. Tra ve bao bbox tren sheet (mm).", "{\"type\":\"object\",\"properties\":{\"sheet_id\":{\"type\":\"integer\"},\"schedule_id\":{\"type\":\"integer\"},\"schedule_name\":{\"type\":\"string\"},\"x_mm\":{\"type\":\"number\"},\"y_mm\":{\"type\":\"number\"}},\"required\":[\"sheet_id\",\"x_mm\",\"y_mm\"]}", RequiresTransaction = true)]
	public static void e55LpYGhRwy(JToken jtoken_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (!(document_0.GetElement(new ElementId(jtoken_0.Value<long?>("sheet_id").GetValueOrDefault())) is ViewSheet viewSheet))
			{
				mcpToolResult_0.Error = "Khong tim thay Sheet.";
				return;
			}
			ViewSchedule viewSchedule = null;
			long valueOrDefault = jtoken_0.Value<long?>("schedule_id").GetValueOrDefault();
			if (valueOrDefault > 0L)
			{
				viewSchedule = document_0.GetElement(new ElementId(valueOrDefault)) as ViewSchedule;
			}
			if (viewSchedule == null)
			{
				string q3LP6odN54s = jtoken_0.Value<string>("schedule_name");
				if (!string.IsNullOrWhiteSpace(q3LP6odN54s))
				{
					viewSchedule = new FilteredElementCollector(document_0).OfClass(typeof(ViewSchedule)).Cast<ViewSchedule>().FirstOrDefault((ViewSchedule s) => !s.IsTemplate && string.Equals(s.Name, q3LP6odN54s, StringComparison.OrdinalIgnoreCase));
				}
			}
			if (viewSchedule == null)
			{
				mcpToolResult_0.Error = "Khong tim thay Schedule.";
				return;
			}
			XYZ origin = new XYZ(jtoken_0.Value<double?>("x_mm").GetValueOrDefault() / 304.8, jtoken_0.Value<double?>("y_mm").GetValueOrDefault() / 304.8, 0.0);
			ScheduleSheetInstance scheduleSheetInstance = ScheduleSheetInstance.Create(document_0, viewSheet.Id, viewSchedule.Id, origin);
			document_0.Regenerate();
			mcpToolResult_0.Data["instance_id"] = scheduleSheetInstance.Id.bqynAg4Pog4();
			mcpToolResult_0.Data["schedule"] = viewSchedule.Name;
			BoundingBoxXYZ boundingBoxXYZ = ((Element)scheduleSheetInstance).get_BoundingBox((View)viewSheet);
			if (boundingBoxXYZ != null)
			{
				mcpToolResult_0.Data["bbox_mm"] = OMALptAIBFY(boundingBoxXYZ.Min, boundingBoxXYZ.Max);
			}
			mcpToolResult_0.Data["message"] = "Da dat Schedule '" + viewSchedule.Name + "' len Sheet " + viewSheet.SheetNumber + ".";
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi dat Schedule len Sheet: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_auto_arrange_viewports", "Tu dong xep cac Viewport tren Sheet theo hang (shelf packing) trong vung ve = khung ten tru le va dai khung ten ben phai. order: size (cao truoc, mac dinh) | given. align: left|center. Cho phep reserve_top_mm / reserve_left_mm de chua cho bang thong ke. Tra ve vi tri moi va danh sach tran (khong du cho).", "{\"type\":\"object\",\"properties\":{\"sheet_id\":{\"type\":\"integer\"},\"viewport_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"margin_mm\":{\"type\":\"number\"},\"title_strip_mm\":{\"type\":\"number\"},\"gap_mm\":{\"type\":\"number\"},\"label_allowance_mm\":{\"type\":\"number\"},\"reserve_top_mm\":{\"type\":\"number\"},\"reserve_left_mm\":{\"type\":\"number\"},\"order\":{\"type\":\"string\"},\"align\":{\"type\":\"string\"},\"area\":{\"type\":\"object\",\"description\":\"{min_x,min_y,max_x,max_y} mm, ghi de vung tu dong\"}},\"required\":[\"sheet_id\"]}", RequiresTransaction = true)]
	public static void TpQLpdYIe2m(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (!(document_0.GetElement(new ElementId(((JToken)object_1).Value<long?>((object)"sheet_id").GetValueOrDefault())) is ViewSheet viewSheet))
			{
				mcpToolResult_0.Error = "Khong tim thay Sheet.";
				return;
			}
			double num = ((JToken)object_1).Value<double?>((object)"margin_mm") ?? 10.0;
			double num2 = ((JToken)object_1).Value<double?>((object)"title_strip_mm") ?? 65.0;
			double num3 = ((JToken)object_1).Value<double?>((object)"gap_mm") ?? 8.0;
			double num4 = ((JToken)object_1).Value<double?>((object)"label_allowance_mm") ?? 12.0;
			double valueOrDefault = ((JToken)object_1).Value<double?>((object)"reserve_top_mm").GetValueOrDefault();
			double valueOrDefault2 = ((JToken)object_1).Value<double?>((object)"reserve_left_mm").GetValueOrDefault();
			string text = (((JToken)object_1).Value<string>((object)"order") ?? "size").ToLowerInvariant();
			string text2 = (((JToken)object_1).Value<string>((object)"align") ?? "center").ToLowerInvariant();
			double num5;
			double num6;
			double num7;
			double num8;
			if (((JObject)object_1)["area"] is JObject jObject)
			{
				num5 = jObject.Value<double>("min_x");
				num6 = jObject.Value<double>("min_y");
				num7 = jObject.Value<double>("max_x");
				num8 = jObject.Value<double>("max_y");
			}
			else
			{
				double num9 = 0.0;
				double num10 = 0.0;
				double num11 = 420.0;
				double num12 = 297.0;
				BoundingBoxXYZ boundingBoxXYZ = new FilteredElementCollector(document_0, viewSheet.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).FirstElement()?.get_BoundingBox((View)viewSheet);
				if (boundingBoxXYZ != null)
				{
					num9 = boundingBoxXYZ.Min.X * 304.8;
					num10 = boundingBoxXYZ.Min.Y * 304.8;
					num11 = boundingBoxXYZ.Max.X * 304.8;
					num12 = boundingBoxXYZ.Max.Y * 304.8;
				}
				num5 = num9 + num + valueOrDefault2;
				num6 = num10 + num;
				num7 = num11 - num2 - num;
				num8 = num12 - num - valueOrDefault;
			}
			if (!(num7 - num5 >= 20.0) || num8 - num6 < 20.0)
			{
				mcpToolResult_0.Error = "Vung ve qua nho, kiem tra margin/title_strip/reserve.";
				return;
			}
			List<ElementId> list = new List<ElementId>();
			if (((JObject)object_1)["viewport_ids"] is JArray { Count: >0 } jArray)
			{
				list.AddRange(jArray.Select((JToken t) => R8jLppLULCO((long)t)));
			}
			else
			{
				list.AddRange(viewSheet.GetAllViewports());
			}
			List<(Viewport, double, double)> list2 = new List<(Viewport, double, double)>();
			foreach (ElementId item3 in list)
			{
				if (document_0.GetElement(item3) is Viewport viewport)
				{
					Outline boxOutline = viewport.GetBoxOutline();
					double item = (boxOutline.MaximumPoint.X - boxOutline.MinimumPoint.X) * 304.8;
					double item2 = (boxOutline.MaximumPoint.Y - boxOutline.MinimumPoint.Y) * 304.8;
					list2.Add((viewport, item, item2));
				}
			}
			if (list2.Count == 0)
			{
				mcpToolResult_0.Error = "Sheet khong co Viewport nao.";
				return;
			}
			if (text == "size")
			{
				list2 = list2.OrderByDescending(((Viewport vp, double w, double h) i) => i.h).ThenByDescending(((Viewport vp, double w, double h) i) => i.w).ToList();
			}
			double num13 = num7 - num5;
			List<List<(Viewport, double, double)>> list3 = new List<List<(Viewport, double, double)>>();
			List<(Viewport, double, double)> list4 = new List<(Viewport, double, double)>();
			double num14 = 0.0;
			foreach (var item4 in list2)
			{
				double num15 = ((list4.Count == 0) ? 0.0 : num3) + item4.Item2;
				if (list4.Count > 0 && num14 + num15 > num13)
				{
					list3.Add(list4);
					list4 = new List<(Viewport, double, double)>();
					num14 = 0.0;
					num15 = item4.Item2;
				}
				list4.Add(item4);
				num14 += num15;
			}
			if (list4.Count > 0)
			{
				list3.Add(list4);
			}
			JArray jArray2 = new JArray();
			JArray jArray3 = new JArray();
			double num16 = num8;
			foreach (List<(Viewport, double, double)> item5 in list3)
			{
				double num17 = item5.Max(((Viewport vp, double w, double h) r) => r.h) + num4;
				double num18 = item5.Sum(((Viewport vp, double w, double h) r) => r.w) + num3 * (double)(item5.Count - 1);
				if (num16 - num17 >= num6 - 0.5)
				{
					double num19 = ((text2 == "left") ? num5 : (num5 + (num13 - num18) / 2.0));
					foreach (var item6 in item5)
					{
						double num20 = num19 + item6.Item2 / 2.0;
						double num21 = num16 - item6.Item3 / 2.0;
						item6.Item1.SetBoxCenter(new XYZ(num20 / 304.8, num21 / 304.8, 0.0));
						jArray2.Add(new JObject
						{
							["viewport_id"] = item6.Item1.Id.bqynAg4Pog4(),
							["view"] = (document_0.GetElement(item6.Item1.ViewId) as View)?.Name,
							["center_mm"] = new JObject
							{
								["x"] = Math.Round(num20, 1),
								["y"] = Math.Round(num21, 1)
							},
							["size_mm"] = new JObject
							{
								["w"] = Math.Round(item6.Item2, 1),
								["h"] = Math.Round(item6.Item3, 1)
							}
						});
						num19 += item6.Item2 + num3;
					}
					num16 -= num17 + num3;
					continue;
				}
				foreach (var item7 in item5)
				{
					jArray3.Add(new JObject
					{
						["viewport_id"] = item7.Item1.Id.bqynAg4Pog4(),
						["w"] = Math.Round(item7.Item2, 1),
						["h"] = Math.Round(item7.Item3, 1)
					});
				}
			}
			if (jArray2.Count == 0 && list3.Count > 0)
			{
				List<(Viewport, double, double)> list5 = list3[0];
				double num22 = list5.Sum(((Viewport vp, double w, double h) r) => r.w) + num3 * (double)(list5.Count - 1);
				double num23 = num5 + (num13 - num22) / 2.0;
				double num24 = (num6 + num8) / 2.0;
				foreach (var item8 in list5)
				{
					double num25 = num23 + item8.Item2 / 2.0;
					item8.Item1.SetBoxCenter(new XYZ(num25 / 304.8, num24 / 304.8, 0.0));
					jArray2.Add(new JObject
					{
						["viewport_id"] = item8.Item1.Id.bqynAg4Pog4(),
						["view"] = (document_0.GetElement(item8.Item1.ViewId) as View)?.Name,
						["center_mm"] = new JObject
						{
							["x"] = Math.Round(num25, 1),
							["y"] = Math.Round(num24, 1)
						},
						["size_mm"] = new JObject
						{
							["w"] = Math.Round(item8.Item2, 1),
							["h"] = Math.Round(item8.Item3, 1)
						},
						["oversize"] = true
					});
					num23 += item8.Item2 + num3;
				}
			}
			mcpToolResult_0.Data["area_mm"] = new JObject
			{
				["min_x"] = Math.Round(num5, 1),
				["min_y"] = Math.Round(num6, 1),
				["max_x"] = Math.Round(num7, 1),
				["max_y"] = Math.Round(num8, 1)
			};
			mcpToolResult_0.Data["rows"] = list3.Count;
			mcpToolResult_0.Data["placed"] = jArray2;
			mcpToolResult_0.Data["overflow"] = jArray3;
			mcpToolResult_0.Data["message"] = "Da xep " + jArray2.Count + " viewport thanh " + list3.Count + " hang" + ((jArray3.Count <= 0) ? "" : (", TRAN " + jArray3.Count + " (can giam ty le hoac tach to)")) + ".";
			mcpToolResult_0.Success = jArray2.Count > 0;
			if (!mcpToolResult_0.Success)
			{
				mcpToolResult_0.Error = "Khong xep duoc viewport nao (vung ve qua nho).";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi xep viewport: " + ex.Message;
		}
	}

	private static ElementId R8jLppLULCO(long long_0)
	{
		return new ElementId(long_0);
	}

	private static JObject OMALptAIBFY(XYZ xyz_0, XYZ xyz_1)
	{
		return new JObject
		{
			["min_x"] = Math.Round(xyz_0.X * 304.8, 1),
			["min_y"] = Math.Round(xyz_0.Y * 304.8, 1),
			["max_x"] = Math.Round(xyz_1.X * 304.8, 1),
			["max_y"] = Math.Round(xyz_1.Y * 304.8, 1),
			["width"] = Math.Round((xyz_1.X - xyz_0.X) * 304.8, 1),
			["height"] = Math.Round((xyz_1.Y - xyz_0.Y) * 304.8, 1)
		};
	}

	private static string wRtLpzCEs2T(Document document_0, string string_0)
	{
		HashSet<string> hashSet = new HashSet<string>(from View v in new FilteredElementCollector(document_0).OfClass(typeof(View))
			select v.Name, StringComparer.OrdinalIgnoreCase);
		if (hashSet.Contains(string_0))
		{
			int num = 2;
			while (hashSet.Contains(string_0 + " (" + num + ")"))
			{
				num++;
			}
			return string_0 + " (" + num + ")";
		}
		return string_0;
	}

	private static string ui5LtVYMjfM(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		string text = string_0.ToLowerInvariant().Replace('đ', 'd').Normalize(NormalizationForm.FormD);
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = text;
		foreach (char c in text2)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private static bool hTILtnhuO9t(string string_0, out BuiltInCategory builtInCategory_0)
	{
		string key = (string_0 ?? string.Empty).Trim().ToLowerInvariant();
		if (new Dictionary<string, BuiltInCategory>
		{
			["beam"] = BuiltInCategory.OST_StructuralFraming,
			["dam"] = BuiltInCategory.OST_StructuralFraming,
			["framing"] = BuiltInCategory.OST_StructuralFraming,
			["column"] = BuiltInCategory.OST_StructuralColumns,
			["cot"] = BuiltInCategory.OST_StructuralColumns,
			["foundation"] = BuiltInCategory.OST_StructuralFoundation,
			["mong"] = BuiltInCategory.OST_StructuralFoundation,
			["floor"] = BuiltInCategory.OST_Floors,
			["slab"] = BuiltInCategory.OST_Floors,
			["san"] = BuiltInCategory.OST_Floors,
			["wall"] = BuiltInCategory.OST_Walls,
			["vach"] = BuiltInCategory.OST_Walls,
			["rebar"] = BuiltInCategory.OST_Rebar,
			["thep"] = BuiltInCategory.OST_Rebar,
			["stair"] = BuiltInCategory.OST_Stairs,
			["thang"] = BuiltInCategory.OST_Stairs,
			["sheet"] = BuiltInCategory.OST_Sheets
		}.TryGetValue(key, out builtInCategory_0))
		{
			return true;
		}
		string text = string_0.Trim();
		if (!text.StartsWith("OST_", StringComparison.OrdinalIgnoreCase))
		{
			text = "OST_" + text;
		}
		return Enum.TryParse<BuiltInCategory>(text, ignoreCase: true, out builtInCategory_0);
	}

	private static ScheduleFilterType PStLtsjbsEV(string string_0)
	{
		string text = (string_0 ?? "equal").Trim().ToLowerInvariant();
		if (text != null)
		{
			switch (text.Length)
			{
			case 11:
				if (text == "begins_with")
				{
					return ScheduleFilterType.BeginsWith;
				}
				break;
			case 8:
				if (text == "contains")
				{
					return ScheduleFilterType.Contains;
				}
				break;
			case 13:
				if (!(text == "less_or_equal"))
				{
					break;
				}
				goto IL_005b;
			case 1:
			{
				char c = text[0];
				if (c == '<')
				{
					goto IL_00fb;
				}
				if (c != '>')
				{
					break;
				}
				goto IL_0208;
			}
			case 2:
			{
				char c = text[0];
				if (c != '!')
				{
					if (c == '<')
					{
						if (!(text == "<="))
						{
							break;
						}
						goto IL_005b;
					}
					if (c != '>' || !(text == ">="))
					{
						break;
					}
					goto IL_0077;
				}
				if (!(text == "!="))
				{
					break;
				}
				goto IL_008a;
			}
			case 16:
				if (!(text == "greater_or_equal"))
				{
					break;
				}
				goto IL_0077;
			case 4:
				if (!(text == "less"))
				{
					break;
				}
				goto IL_00fb;
			case 7:
				if (!(text == "greater"))
				{
					break;
				}
				goto IL_0208;
			case 9:
			{
				char c = text[0];
				if (c == 'e')
				{
					if (text == "ends_with")
					{
						return ScheduleFilterType.EndsWith;
					}
					break;
				}
				if (c == 'h')
				{
					if (text == "has_value")
					{
						return ScheduleFilterType.HasValue;
					}
					break;
				}
				if (c != 'n' || !(text == "not_equal"))
				{
					break;
				}
				goto IL_008a;
			}
			case 12:
				{
					char c = text[0];
					if (c == 'h')
					{
						if (text == "has_no_value")
						{
							return ScheduleFilterType.HasNoValue;
						}
					}
					else if (c == 'n' && text == "not_contains")
					{
						return ScheduleFilterType.NotContains;
					}
					break;
				}
				IL_0208:
				return ScheduleFilterType.GreaterThan;
				IL_005b:
				return ScheduleFilterType.LessThanOrEqual;
				IL_008a:
				return ScheduleFilterType.NotEqual;
				IL_00fb:
				return ScheduleFilterType.LessThan;
				IL_0077:
				return ScheduleFilterType.GreaterThanOrEqual;
			}
		}
		return ScheduleFilterType.Equal;
	}

	internal static bool YCe0fswq7veRj7hEW4kq()
	{
		return DEwPBuwq1XkAHrZN4HoG == null;
	}
}

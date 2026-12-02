using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Column.McdCot;
using HtStructural.Addin.Features.Rebar.Column.McnCot;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class ColumnSectionMcpTools
{
	internal static object zkn7uFwa4c70OlEO4FG6;

	[McpToolAttribute("revit_column_mcd_detail", "Auto Dim/Tag mat cat doc (MCD) cot tren cac view mat cat co san: dim vung dai, dim level, dim lien tuc, tag dai, bending detail + tag thep chu, net dam/san. Goi AutoDimRebarMcdColumnService (tool Ribbon MCD Cot). Tra ve view_ids da xu ly", "{\"type\":\"object\",\"properties\":{\\\"view_ids\\\":{\\\"type\\\":\\\"array\\\",\\\"items\\\":{\\\"type\\\":\\\"integer\\\"},\\\"description\\\":\\\"ID view mat cat (Section/Detail) hoac Viewport can ghi chu. Uu tien cao nhat\\\"},\\\"column_ids\\\":{\\\"type\\\":\\\"array\\\",\\\"items\\\":{\\\"type\\\":\\\"integer\\\"},\\\"description\\\":\\\"ID cot; tool tu tim cac view mat cat co chua cot nay\\\"},\\\"column_marks\\\":{\\\"type\\\":\\\"array\\\",\\\"items\\\":{\\\"type\\\":\\\"string\\\"},\\\"description\\\":\\\"Mark cot (ALL_MODEL_MARK); tool tu tim view chua cot\\\"},\\\"config_name\\\":{\\\"type\\\":\\\"string\\\",\\\"description\\\":\\\"Ten template cau hinh da luu tu UI (mac dinh Default)\\\"},\\\"settings\\\":{\\\"type\\\":\\\"object\\\",\\\"description\\\":\\\"Ghi de thuoc tinh Settings (ten property C#, don vi mm), vd {IsCreateBendingDetail:false}\\\"},\\\"orientation_filter\\\":{\\\"type\\\":\\\"boolean\\\",\\\"description\\\":\\\"Loc view theo huong (MCD: view dung, MCN: view nhin theo truc Z). Mac dinh true\\\"},\\\"allow_activate_view\\\":{\\\"type\\\":\\\"boolean\\\",\\\"description\\\":\\\"Cho phep chuyen ActiveView neu khong the dat Selection la view. Mac dinh true\\\"},\\\"dry_run\\\":{\\\"type\\\":\\\"boolean\\\",\\\"description\\\":\\\"Chi liet ke view se xu ly, khong ghi chu\\\"}}}", RequiresTransaction = false)]
	public static void Vn6CeHykHo4(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		tmDCeLAIwwt(object_1, uiapplication_0, document_0, mcpToolResult_0, bool_0: true);
	}

	[McpToolAttribute("revit_column_mcn_detail", "Auto Dim/Tag mat cat ngang (MCN) cot tren cac view mat cat co san: dim tiet dien, tag thep chu, tag dai/dai moc, bending detail, bang ghi chu tiet dien. Goi AutoDimRebarMcnColumnService (tool Ribbon MCN Cot). Tra ve view_ids da xu ly", "{\"type\":\"object\",\"properties\":{\\\"view_ids\\\":{\\\"type\\\":\\\"array\\\",\\\"items\\\":{\\\"type\\\":\\\"integer\\\"},\\\"description\\\":\\\"ID view mat cat (Section/Detail) hoac Viewport can ghi chu. Uu tien cao nhat\\\"},\\\"column_ids\\\":{\\\"type\\\":\\\"array\\\",\\\"items\\\":{\\\"type\\\":\\\"integer\\\"},\\\"description\\\":\\\"ID cot; tool tu tim cac view mat cat co chua cot nay\\\"},\\\"column_marks\\\":{\\\"type\\\":\\\"array\\\",\\\"items\\\":{\\\"type\\\":\\\"string\\\"},\\\"description\\\":\\\"Mark cot (ALL_MODEL_MARK); tool tu tim view chua cot\\\"},\\\"config_name\\\":{\\\"type\\\":\\\"string\\\",\\\"description\\\":\\\"Ten template cau hinh da luu tu UI (mac dinh Default)\\\"},\\\"settings\\\":{\\\"type\\\":\\\"object\\\",\\\"description\\\":\\\"Ghi de thuoc tinh Settings (ten property C#, don vi mm), vd {IsCreateBendingDetail:false}\\\"},\\\"orientation_filter\\\":{\\\"type\\\":\\\"boolean\\\",\\\"description\\\":\\\"Loc view theo huong (MCD: view dung, MCN: view nhin theo truc Z). Mac dinh true\\\"},\\\"allow_activate_view\\\":{\\\"type\\\":\\\"boolean\\\",\\\"description\\\":\\\"Cho phep chuyen ActiveView neu khong the dat Selection la view. Mac dinh true\\\"},\\\"dry_run\\\":{\\\"type\\\":\\\"boolean\\\",\\\"description\\\":\\\"Chi liet ke view se xu ly, khong ghi chu\\\"}}}", RequiresTransaction = false)]
	public static void S9ACeU7p2st(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		tmDCeLAIwwt(object_1, uiapplication_0, document_0, mcpToolResult_0, bool_0: false);
	}

	private static void tmDCeLAIwwt(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0, bool bool_0)
	{
		string text = (bool_0 ? "MCD" : "MCN");
		UIDocument uIDocument = null;
		ICollection<ElementId> collection = null;
		View view = null;
		try
		{
			if (mcpToolResult_0.Data == null)
			{
				mcpToolResult_0.Data = new JObject();
			}
			if (document_0 != null)
			{
				if (object_1 == null)
				{
					object_1 = new JObject();
				}
				uIDocument = uiapplication_0?.ActiveUIDocument;
				if (uIDocument == null || !uIDocument.Document.Equals(document_0))
				{
					mcpToolResult_0.Error = "Tai lieu dich phai la tai lieu dang active (service can UIDocument).";
				}
				else if (!document_0.IsModifiable)
				{
					bool bool_1 = ((JToken)object_1).Value<bool?>((object)"orientation_filter") ?? true;
					bool flag = ((JToken)object_1).Value<bool?>((object)"allow_activate_view") ?? true;
					bool valueOrDefault = ((JToken)object_1).Value<bool?>((object)"dry_run") == true;
					collection = uIDocument.Selection.GetElementIds();
					view = uIDocument.ActiveView;
					JArray jArray = new JArray();
					List<ViewSection> list = ntjCelgJnfu(document_0, uIDocument, object_1, bool_0, bool_1, jArray);
					if (list.Count == 0)
					{
						mcpToolResult_0.Error = "Khong tim thay view mat cat " + text + " nao phu hop (Section/Detail, khong phai template)." + ((jArray.Count > 0) ? (" Canh bao: " + string.Join("; ", jArray.Select((JToken w) => w.ToString()))) : "");
						return;
					}
					string text2 = ((JToken)object_1).Value<string>((object)"config_name");
					object obj = (bool_0 ? ((object)lBJCeNhd0ed(text2, out var string_)) : ((object)VJ3Ceck9bX7(uiapplication_0, text2, out string_)));
					if (!string.IsNullOrWhiteSpace(text2) && string_ == null)
					{
						jArray.Add("Khong tim thay template '" + text2 + "', dung cau hinh mac dinh.");
					}
					if (((JObject)object_1)["settings"] is JObject { HasValues: not false } jObject)
					{
						try
						{
							JsonConvert.PopulateObject(jObject.ToString(), obj);
						}
						catch (Exception ex)
						{
							mcpToolResult_0.Error = "Tham so 'settings' khong hop le: " + ex.Message;
							return;
						}
					}
					n3fCei5mGiX(document_0, obj, bool_0);
					JArray jArray2 = new JArray();
					if (valueOrDefault)
					{
						foreach (ViewSection item in list)
						{
							jArray2.Add(new JObject
							{
								["id"] = item.Id.bqynAg4Pog4(),
								["name"] = item.Name
							});
						}
						mcpToolResult_0.Data["views"] = jArray2;
						mcpToolResult_0.Data["view_ids"] = new JArray(list.Select((ViewSection v) => v.Id.bqynAg4Pog4()));
						mcpToolResult_0.Data["config_path"] = string_;
						mcpToolResult_0.Data["warnings"] = jArray;
						mcpToolResult_0.Data["message"] = "Dry run: se xu ly " + list.Count + " view " + text + ".";
						mcpToolResult_0.Success = true;
						return;
					}
					Dictionary<long, int> dictionary = new Dictionary<long, int>();
					foreach (ViewSection item2 in list)
					{
						dictionary[item2.Id.bqynAg4Pog4()] = j1qCejSnwf6(document_0, item2);
					}
					List<ElementId> list_ = list.Select((ViewSection v) => v.Id).ToList();
					string text3;
					if (xgZCeekKcTb(uIDocument, list_))
					{
						text3 = "selection";
						gbFCeCVQE3O(uIDocument, obj, bool_0);
					}
					else
					{
						if (!flag)
						{
							mcpToolResult_0.Error = "Khong the dat Selection la view va allow_activate_view=false.";
							return;
						}
						text3 = "activate_view";
						foreach (ViewSection item3 in list)
						{
							try
							{
								if (uIDocument.ActiveView == null || !uIDocument.ActiveView.Id.Equals(item3.Id))
								{
									uIDocument.ActiveView = item3;
								}
								uIDocument.Selection.SetElementIds(new List<ElementId>());
								gbFCeCVQE3O(uIDocument, obj, bool_0);
							}
							catch (Exception ex2)
							{
								jArray.Add("View " + item3.Id.bqynAg4Pog4() + ": " + ex2.Message);
							}
						}
					}
					int num = 0;
					foreach (ViewSection item4 in list)
					{
						if (item4.IsValidObject)
						{
							long num2 = item4.Id.bqynAg4Pog4();
							int num3 = j1qCejSnwf6(document_0, item4);
							dictionary.TryGetValue(num2, out var value);
							num += Math.Max(0, num3 - value);
							jArray2.Add(new JObject
							{
								["id"] = num2,
								["name"] = item4.Name,
								["annotations_before"] = value,
								["annotations_after"] = num3
							});
						}
					}
					mcpToolResult_0.Data["views"] = jArray2;
					mcpToolResult_0.Data["view_ids"] = new JArray(list.Select((ViewSection v) => v.Id.bqynAg4Pog4()));
					mcpToolResult_0.Data["mode"] = text3;
					mcpToolResult_0.Data["config_path"] = string_;
					mcpToolResult_0.Data["warnings"] = jArray;
					mcpToolResult_0.Data["log_folder"] = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
					mcpToolResult_0.Data["message"] = "Da chay Auto Dim/Tag " + text + " cot tren " + list.Count + " view (tong annotation sau - truoc ~ " + num + "). Xem log de biet chi tiet.";
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Error = "Dang co Transaction mo san. Tool can goi voi RequiresTransaction=false.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong co tai lieu Revit nao dang mo.";
			}
		}
		catch (Exception ex3)
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = "Loi khi chay Auto Dim/Tag " + text + " cot: " + ex3.Message;
		}
		finally
		{
			try
			{
				if (uIDocument != null && view != null && view.IsValidObject && (uIDocument.ActiveView == null || !uIDocument.ActiveView.Id.Equals(view.Id)))
				{
					uIDocument.ActiveView = view;
				}
			}
			catch
			{
			}
			try
			{
				if (uIDocument != null && collection != null)
				{
					uIDocument.Selection.SetElementIds(collection.Where((ElementId id) => document_0.GetElement(id) != null).ToList());
				}
			}
			catch
			{
			}
		}
	}

	private static void gbFCeCVQE3O(UIDocument uidocument_0, object object_1, bool bool_0)
	{
		if (!bool_0)
		{
			new AutoDimMcnColumnProcessor(uidocument_0, (AutoDimRebarMcnColumnSettings)object_1).A89Ch0s0gG1();
		}
		else
		{
			new AutoDimMcdColumnProcessor(uidocument_0, (AutoDimRebarMcdColumnSettings)object_1).rEBCQ2LbqTP();
		}
	}

	private static void n3fCei5mGiX(Document document_0, object object_1, bool bool_0)
	{
		if (document_0 == null || object_1 == null)
		{
			return;
		}
		List<DimensionType> tNTPEZfRHsx = (from DimensionType d in new FilteredElementCollector(document_0).OfClass(typeof(DimensionType))
			where d.StyleType == DimensionStyleType.Linear || d.StyleType == DimensionStyleType.LinearFixed
			select d).ToList();
		List<FamilySymbol> MO0PEP80qal = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_RebarTags).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
			.ToList();
		Func<string, string> func = (string cur) =>
		{
			if (tNTPEZfRHsx.Count == 0)
			{
				return cur;
			}
			return (string.IsNullOrWhiteSpace(cur) || !tNTPEZfRHsx.Any((DimensionType d) => d.Name == cur)) ? (tNTPEZfRHsx.FirstOrDefault((DimensionType d) => d.Name.IndexOf("HT", StringComparison.OrdinalIgnoreCase) >= 0) ?? tNTPEZfRHsx.FirstOrDefault((DimensionType d) => d.Name.IndexOf("Linear", StringComparison.OrdinalIgnoreCase) >= 0) ?? tNTPEZfRHsx[0]).Name : cur;
		};
		Func<string, string> func2 = (string cur) =>
		{
			if (MO0PEP80qal.Count == 0)
			{
				return cur;
			}
			return (string.IsNullOrWhiteSpace(cur) || !MO0PEP80qal.Any((FamilySymbol t) => t.Name == cur || t.FamilyName + ": " + t.Name == cur || t.FamilyName + ":" + t.Name == cur)) ? MO0PEP80qal[0].Name : cur;
		};
		if (bool_0 && object_1 is AutoDimRebarMcdColumnSettings autoDimRebarMcdColumnSettings)
		{
			autoDimRebarMcdColumnSettings.SelectedDimensionTypeName = func(autoDimRebarMcdColumnSettings.SelectedDimensionTypeName);
			autoDimRebarMcdColumnSettings.SelectedStirrupTagTypeName = func2(autoDimRebarMcdColumnSettings.SelectedStirrupTagTypeName);
			autoDimRebarMcdColumnSettings.SelectedMainBarTagTypeName = func2(autoDimRebarMcdColumnSettings.SelectedMainBarTagTypeName);
		}
		else if (!bool_0 && object_1 is AutoDimRebarMcnColumnSettings autoDimRebarMcnColumnSettings)
		{
			autoDimRebarMcnColumnSettings.SelectedDimensionTypeName = func(autoDimRebarMcnColumnSettings.SelectedDimensionTypeName);
			autoDimRebarMcnColumnSettings.SelectedTagTypeName = func2(autoDimRebarMcnColumnSettings.SelectedTagTypeName);
			autoDimRebarMcnColumnSettings.SelectedStirrupTagTypeName = func2(autoDimRebarMcnColumnSettings.SelectedStirrupTagTypeName);
			autoDimRebarMcnColumnSettings.SelectedHookTagTypeName = func2(autoDimRebarMcnColumnSettings.SelectedHookTagTypeName);
		}
	}

	private static bool xgZCeekKcTb(UIDocument uidocument_0, List<ElementId> list_0)
	{
		try
		{
			uidocument_0.Selection.SetElementIds(list_0);
			ICollection<ElementId> elementIds = uidocument_0.Selection.GetElementIds();
			if (elementIds == null || elementIds.Count == 0)
			{
				return false;
			}
			HashSet<long> KgNPEBpX5Ka = new HashSet<long>(((IEnumerable<ElementId>)elementIds).Select((Func<ElementId, long>)((ElementId x) => x.bqynAg4Pog4())));
			return list_0.All((ElementId x) => KgNPEBpX5Ka.Contains(x.bqynAg4Pog4()));
		}
		catch
		{
			return false;
		}
	}

	private static List<ViewSection> ntjCelgJnfu(Document document_0, UIDocument uidocument_0, object object_1, bool bool_0, bool bool_1, JArray jarray_0)
	{
		List<ViewSection> MH6PEQ06T99 = new List<ViewSection>();
		HashSet<long> gJePEw1QhU0 = new HashSet<long>();
		Action<ViewSection> action = (ViewSection vs) =>
		{
			if (vs != null && !vs.IsTemplate && (vs.ViewType == ViewType.Section || vs.ViewType == ViewType.Detail) && gJePEw1QhU0.Add(vs.Id.bqynAg4Pog4()))
			{
				MH6PEQ06T99.Add(vs);
			}
		};
		if (!(((JObject)object_1)["view_ids"] is JArray { Count: >0 } jArray))
		{
			HashSet<long> ldCPE6JTOv3 = new HashSet<long>();
			JArray jArray2 = ((JObject)object_1)["column_ids"] as JArray;
			if (jArray2 != null)
			{
				foreach (JToken item in jArray2)
				{
					FamilyInstance familyInstance = TqDCemuVWmw(document_0, item) as FamilyInstance;
					if (!IsColumn(familyInstance))
					{
						jarray_0.Add("Id " + item?.ToString() + " khong phai cot ket cau.");
					}
					else
					{
						ldCPE6JTOv3.Add(familyInstance.Id.bqynAg4Pog4());
					}
				}
			}
			JArray jArray3 = ((JObject)object_1)["column_marks"] as JArray;
			if (jArray3 != null && jArray3.Count > 0)
			{
				HashSet<string> hashSet = new HashSet<string>(from m in jArray3
					select (m.ToString() ?? "").Trim() into m
					where m.Length > 0
					select m, StringComparer.OrdinalIgnoreCase);
				IList<Element> list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).OfClass(typeof(FamilyInstance)).ToElements();
				int num = 0;
				foreach (Element item2 in list)
				{
					string text = item2.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
					if (!string.IsNullOrEmpty(text) && hashSet.Contains(text.Trim()))
					{
						ldCPE6JTOv3.Add(item2.Id.bqynAg4Pog4());
						num++;
					}
				}
				if (num == 0)
				{
					jarray_0.Add("Khong tim thay cot nao co Mark trong danh sach column_marks.");
				}
			}
			if ((jArray2 == null || jArray2.Count <= 0) && (jArray3 == null || jArray3.Count <= 0))
			{
				foreach (ElementId elementId in uidocument_0.Selection.GetElementIds())
				{
					Element element = document_0.GetElement(elementId);
					ViewSection viewSection = p1RCexpqhXs(document_0, element);
					if (viewSection == null)
					{
						FamilyInstance familyInstance2 = element as FamilyInstance;
						if (IsColumn(familyInstance2))
						{
							ldCPE6JTOv3.Add(familyInstance2.Id.bqynAg4Pog4());
						}
					}
					else
					{
						action(viewSection);
					}
				}
				if (MH6PEQ06T99.Count > 0)
				{
					return MH6PEQ06T99;
				}
				if (ldCPE6JTOv3.Count == 0)
				{
					action(uidocument_0.ActiveView as ViewSection);
					return MH6PEQ06T99;
				}
			}
			if (ldCPE6JTOv3.Count != 0)
			{
				if (((JToken)object_1).Value<bool?>((object)"create_views") != true)
				{
					foreach (ViewSection item3 in new FilteredElementCollector(document_0).OfClass(typeof(ViewSection)).Cast<ViewSection>().Where((ViewSection v) =>
					{
						if (v.IsTemplate)
						{
							return false;
						}
						return v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail;
					})
						.ToList())
					{
						if (bool_1 && !ODhCe9pR85f(item3, bool_0))
						{
							continue;
						}
						string text2 = (item3.Name ?? "").ToUpperInvariant();
						if (text2.Contains("DẦM") || text2.Contains("DAM"))
						{
							continue;
						}
						try
						{
							if (new FilteredElementCollector(document_0, item3.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElementIds()
								.Any((ElementId id) => ldCPE6JTOv3.Contains(id.bqynAg4Pog4())))
							{
								action(item3);
							}
						}
						catch
						{
						}
					}
				}
				if (MH6PEQ06T99.Count == 0 && ldCPE6JTOv3.Count > 0)
				{
					ViewFamilyType viewFamilyType = new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType t) => t.ViewFamily == ViewFamily.Detail || t.ViewFamily == ViewFamily.Section);
					if (viewFamilyType != null)
					{
						int int_ = ((JToken)object_1).Value<int?>((object)"scale") ?? ((!bool_0) ? 20 : 25);
						using Transaction transaction = new Transaction(document_0, "MCP: Tao View " + ((!bool_0) ? "MCN" : "MCD") + " Cot");
						transaction.Start();
						foreach (long item4 in ldCPE6JTOv3)
						{
							if (document_0.GetElement(new ElementId(item4)) is FamilyInstance element_)
							{
								ViewSection viewSection2 = pmOCeMO1A7l(document_0, element_, viewFamilyType, bool_0, int_);
								if (viewSection2 != null)
								{
									action(viewSection2);
								}
							}
						}
						transaction.Commit();
					}
				}
				return MH6PEQ06T99;
			}
			return MH6PEQ06T99;
		}
		foreach (JToken item5 in jArray)
		{
			Element object_2 = TqDCemuVWmw(document_0, item5);
			ViewSection viewSection3 = p1RCexpqhXs(document_0, object_2);
			if (viewSection3 != null)
			{
				action(viewSection3);
			}
			else
			{
				jarray_0.Add("Id " + item5?.ToString() + " khong phai view Section/Detail hoac Viewport.");
			}
		}
		return MH6PEQ06T99;
	}

	private static ViewSection pmOCeMO1A7l(Document document_0, Element element_0, object object_1, bool bool_0, int int_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ min = boundingBoxXYZ.Min;
				XYZ max = boundingBoxXYZ.Max;
				XYZ origin = (min + max) * 0.5;
				double num = Math.Max(max.X - min.X, 0.5);
				double num2 = Math.Max(max.Y - min.Y, 0.5);
				double num3 = Math.Max(max.Z - min.Z, 1.0);
				double num4 = 1.1482939632545932;
				Transform identity = Transform.Identity;
				BoundingBoxXYZ sectionBox;
				if (bool_0)
				{
					identity.Origin = origin;
					identity.BasisX = XYZ.BasisX;
					identity.BasisY = XYZ.BasisZ;
					identity.BasisZ = XYZ.BasisY;
					sectionBox = new BoundingBoxXYZ
					{
						Transform = identity,
						Min = new XYZ((0.0 - num) * 0.5 - num4 * 2.0, (0.0 - num3) * 0.5 - num4, (0.0 - num2) * 0.5 - num4),
						Max = new XYZ(num * 0.5 + num4 * 2.0, num3 * 0.5 + num4, num2 * 0.5 + num4)
					};
				}
				else
				{
					identity.Origin = origin;
					identity.BasisX = XYZ.BasisX;
					identity.BasisY = XYZ.BasisY;
					identity.BasisZ = -XYZ.BasisZ;
					sectionBox = new BoundingBoxXYZ
					{
						Transform = identity,
						Min = new XYZ((0.0 - num) * 0.5 - num4 * 2.0, (0.0 - num2) * 0.5 - num4 * 2.0, -0.5),
						Max = new XYZ(num * 0.5 + num4 * 2.0, num2 * 0.5 + num4 * 2.0, 1.5)
					};
				}
				ViewSection viewSection = ((((ViewFamilyType)object_1).ViewFamily != ViewFamily.Detail) ? ViewSection.CreateSection(document_0, ((Element)object_1).Id, sectionBox) : ViewSection.CreateDetail(document_0, ((Element)object_1).Id, sectionBox));
				if (viewSection != null)
				{
					try
					{
						viewSection.Scale = int_0;
					}
					catch
					{
					}
					try
					{
						viewSection.DetailLevel = ViewDetailLevel.Fine;
					}
					catch
					{
					}
					try
					{
						foreach (Rebar item in new FilteredElementCollector(document_0).OfClass(typeof(Rebar)).Cast<Rebar>())
						{
							if (item.GetHostId() == element_0.Id)
							{
								item.SetUnobscuredInView(viewSection, unobscured: true);
							}
						}
					}
					catch
					{
					}
					string text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
					if (string.IsNullOrWhiteSpace(text))
					{
						text = "ID_" + element_0.Id.bqynAg4Pog4();
					}
					string text2 = ((!bool_0) ? "MCN COT " : "MCD COT ") + text.Trim();
					for (int i = 1; i <= 50; i++)
					{
						string name = ((i != 1) ? (text2 + " (" + i + ")") : text2);
						try
						{
							viewSection.Name = name;
						}
						catch
						{
							continue;
						}
						break;
					}
				}
				return viewSection;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private static bool ODhCe9pR85f(View view_0, bool bool_0)
	{
		try
		{
			double num = Math.Abs(view_0.ViewDirection.Z);
			return (!bool_0) ? (num > 0.9) : (num < 0.1);
		}
		catch
		{
			return true;
		}
	}

	private static ViewSection p1RCexpqhXs(Document document_0, object object_1)
	{
		if (object_1 == null)
		{
			return null;
		}
		if (!(object_1 is Viewport viewport))
		{
			if (object_1 is ViewSection { IsTemplate: false } viewSection)
			{
				if (viewSection.ViewType == ViewType.Section || viewSection.ViewType == ViewType.Detail)
				{
					return viewSection;
				}
				return null;
			}
			return null;
		}
		return document_0.GetElement(viewport.ViewId) as ViewSection;
	}

	private static bool IsColumn(Element fi)
	{
		if (fi == null || fi.Category == null)
		{
			return false;
		}
		return fi.Category.Id.bqynAg4Pog4() == -2001330L;
	}

	private static Element TqDCemuVWmw(Document document_0, IEnumerable<JToken> ienumerable_0)
	{
		try
		{
			long id = ienumerable_0.Value<long>();
			return document_0.GetElement(new ElementId(id));
		}
		catch
		{
			return null;
		}
	}

	private static int j1qCejSnwf6(Document document_0, Element element_0)
	{
		try
		{
			int elementCount = new FilteredElementCollector(document_0, element_0.Id).OfClass(typeof(Dimension)).GetElementCount();
			int elementCount2 = new FilteredElementCollector(document_0, element_0.Id).OfClass(typeof(IndependentTag)).GetElementCount();
			return elementCount + elementCount2;
		}
		catch
		{
			return -1;
		}
	}

	private static AutoDimRebarMcdColumnSettings lBJCeNhd0ed(string string_0, out string string_1)
	{
		string_1 = null;
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "AutoDimMcdColumn");
		text = TWZCeTEwPSF(text) ?? text;
		string text2 = (string.IsNullOrWhiteSpace(string_0) ? "Default" : string_0.Trim());
		string text3 = Path.Combine(text, text2 + ".json");
		AutoDimRebarMcdColumnSettings autoDimRebarMcdColumnSettings = Pu5Ce3Jn946<AutoDimRebarMcdColumnSettings>(text3);
		if (autoDimRebarMcdColumnSettings != null)
		{
			string_1 = text3;
			return autoDimRebarMcdColumnSettings;
		}
		return new AutoDimRebarMcdColumnSettings();
	}

	private static AutoDimRebarMcnColumnSettings VJ3Ceck9bX7(UIApplication uiapplication_0, string string_0, out string string_1)
	{
		string_1 = null;
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
		string text = "Unknown";
		try
		{
			object obj;
			if (uiapplication_0 == null)
			{
				obj = null;
			}
			else
			{
				Application application = uiapplication_0.Application;
				if (application == null)
				{
					obj = null;
				}
				else
				{
					obj = application.VersionNumber;
					if (obj != null)
					{
						goto IL_0034;
					}
				}
			}
			obj = "Unknown";
			goto IL_0034;
			IL_0034:
			text = (string)obj;
		}
		catch
		{
		}
		string text2 = Path.Combine(folderPath, "HtStructural", "Configs", text, "AutoDimMcnCot");
		string text3 = TWZCeTEwPSF(text2);
		string text4 = Path.Combine(folderPath, "HtStructural", "AutoDimMcnCot");
		string text5 = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "Default");
		string[] array = new string[3] { text3, text2, text4 };
		int num = 0;
		string text7;
		AutoDimRebarMcnColumnSettings autoDimRebarMcnColumnSettings;
		while (true)
		{
			if (num < array.Length)
			{
				string text6 = array[num];
				if (!string.IsNullOrEmpty(text6))
				{
					text7 = Path.Combine(text6, text5 + ".json");
					autoDimRebarMcnColumnSettings = Pu5Ce3Jn946<AutoDimRebarMcnColumnSettings>(text7);
					if (autoDimRebarMcnColumnSettings != null)
					{
						break;
					}
				}
				num++;
				continue;
			}
			return new AutoDimRebarMcnColumnSettings();
		}
		string_1 = text7;
		return autoDimRebarMcnColumnSettings;
	}

	private static string TWZCeTEwPSF(string string_0)
	{
		try
		{
			string path = Path.Combine(string_0, "machine.json");
			if (!File.Exists(path))
			{
				return null;
			}
			string text = JObject.Parse(File.ReadAllText(path, Encoding.UTF8)).Value<string>("ConfigFolderPath");
			if (!string.IsNullOrEmpty(text) && Directory.Exists(text))
			{
				return text;
			}
		}
		catch
		{
		}
		return null;
	}

	private static T Pu5Ce3Jn946<T>(string string_0) where T : class
	{
		try
		{
			if (File.Exists(string_0))
			{
				return JsonConvert.DeserializeObject<T>(File.ReadAllText(string_0, Encoding.UTF8));
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	internal static bool elpdZdwaoJLnYscOtlNA()
	{
		return zkn7uFwa4c70OlEO4FG6 == null;
	}
}

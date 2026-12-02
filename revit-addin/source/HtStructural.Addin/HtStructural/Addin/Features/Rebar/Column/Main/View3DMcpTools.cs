using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class View3DMcpTools
{
	private class EhcPfcP6kLZf0AyX5ujv : IDuplicateTypeNamesHandler
	{
		private static object KyqrR70w7ScuCyviT9RO;

		public DuplicateTypeAction OnDuplicateTypeNamesFound(DuplicateTypeNamesHandlerArgs duplicateTypeNamesHandlerArgs_0)
		{
			return DuplicateTypeAction.UseDestinationTypes;
		}

		internal static bool i3WkRi0wO4MjIGUlIj6r()
		{
			return KyqrR70w7ScuCyviT9RO == null;
		}
	}

	private static object g8Xnyvwqqgm6xnKyZGwA;

	[McpToolAttribute("revit_create_3d_view", "Tao view 3D isometric (phoi canh / 3D thang). Section box theo element_ids, level_names (tu cao do thap nhat den cao nhat) hoac bbox_mm; padding_mm. direction: southwest|southeast|northwest|northeast (mac dinh southeast). display: shaded|shaded_edges|hidden|realistic. scale tuy chon.", "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"},\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"level_names\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"bbox_mm\":{\"type\":\"object\"},\"padding_mm\":{\"type\":\"number\"},\"direction\":{\"type\":\"string\"},\"display\":{\"type\":\"string\"},\"scale\":{\"type\":\"integer\"}},\"required\":[\"name\"]}", RequiresTransaction = true)]
	public static void dEDLtLFSNUO(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			string text = ((JToken)object_1).Value<string>((object)"name");
			if (!string.IsNullOrWhiteSpace(text))
			{
				ViewFamilyType viewFamilyType = new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType t) => t.ViewFamily == ViewFamily.ThreeDimensional);
				if (viewFamilyType == null)
				{
					mcpToolResult_0.Error = "Khong tim thay ViewFamilyType 3D.";
					return;
				}
				View3D view3D = View3D.CreateIsometric(document_0, viewFamilyType.Id);
				view3D.Name = IXILt9eeZG9(document_0, text);
				string text2 = (((JToken)object_1).Value<string>((object)"direction") ?? "southeast").ToLowerInvariant();
				double num = ((!text2.Contains("west")) ? 1 : (-1));
				double num2 = (text2.StartsWith("north") ? 1 : (-1));
				XYZ xYZ = new XYZ(0.0 - num, 0.0 - num2, -1.0).Normalize();
				XYZ xYZ2 = new XYZ((0.0 - num) * 0.5, (0.0 - num2) * 0.5, 1.0).Normalize();
				xYZ2 = xYZ.CrossProduct(xYZ2.CrossProduct(xYZ)).Normalize();
				double num3 = (((JToken)object_1).Value<double?>((object)"padding_mm") ?? 300.0) / 304.8;
				BoundingBoxXYZ boundingBoxXYZ = null;
				JArray jArray = new JArray();
				if (!(((JObject)object_1)["element_ids"] is JArray { Count: >0 } jArray2))
				{
					if (!(((JObject)object_1)["level_names"] is JArray { Count: >0 } jArray3))
					{
						if (((JObject)object_1)["bbox_mm"] is JObject jObject)
						{
							boundingBoxXYZ = new BoundingBoxXYZ
							{
								Min = new XYZ(jObject.Value<double>("min_x") / 304.8, jObject.Value<double>("min_y") / 304.8, jObject.Value<double>("min_z") / 304.8),
								Max = new XYZ(jObject.Value<double>("max_x") / 304.8, jObject.Value<double>("max_y") / 304.8, jObject.Value<double>("max_z") / 304.8)
							};
						}
					}
					else
					{
						HashSet<string> CxBP6FbGdBo = new HashSet<string>(jArray3.Select((JToken x) => x.ToString()), StringComparer.OrdinalIgnoreCase);
						List<Level> list = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
							where CxBP6FbGdBo.Contains(l.Name)
							orderby l.Elevation
							select l).ToList();
						if (list.Count != 0)
						{
							double elevation = list.First().Elevation;
							double num4 = list.Last().Elevation;
							if (!(Math.Abs(num4 - elevation) >= 1E-06))
							{
								num4 = elevation + 11.482939632545932;
							}
							ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
							{
								BuiltInCategory.OST_StructuralColumns,
								BuiltInCategory.OST_StructuralFraming,
								BuiltInCategory.OST_Floors,
								BuiltInCategory.OST_StructuralFoundation,
								BuiltInCategory.OST_Walls,
								BuiltInCategory.OST_Stairs
							});
							foreach (Element item in new FilteredElementCollector(document_0).WherePasses(filter).WhereElementIsNotElementType())
							{
								BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox((View)null);
								if (boundingBoxXYZ2 != null && !(boundingBoxXYZ2.Max.Z < elevation - 1.0) && !(boundingBoxXYZ2.Min.Z > num4 + 1.0))
								{
									boundingBoxXYZ = IOuLtlBrDc7(boundingBoxXYZ, boundingBoxXYZ2.Min, boundingBoxXYZ2.Max);
								}
							}
							if (boundingBoxXYZ != null)
							{
								boundingBoxXYZ.Min = new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, Math.Max(boundingBoxXYZ.Min.Z, elevation - 1.0));
								boundingBoxXYZ.Max = new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, Math.Min(boundingBoxXYZ.Max.Z, num4 + 1.0));
							}
						}
						else
						{
							jArray.Add("Khong tim thay Level nao trong level_names");
						}
					}
				}
				else
				{
					foreach (JToken item2 in jArray2)
					{
						BoundingBoxXYZ boundingBoxXYZ3 = document_0.GetElement(new ElementId((long)item2))?.get_BoundingBox((View)null);
						if (boundingBoxXYZ3 != null)
						{
							boundingBoxXYZ = IOuLtlBrDc7(boundingBoxXYZ, boundingBoxXYZ3.Min, boundingBoxXYZ3.Max);
						}
						else
						{
							jArray.Add("Khong co bbox: " + item2);
						}
					}
				}
				if (boundingBoxXYZ == null)
				{
					view3D.SetOrientation(new ViewOrientation3D(XYZ.Zero - xYZ * 100.0, xYZ2, xYZ));
				}
				else
				{
					boundingBoxXYZ.Min -= new XYZ(num3, num3, num3);
					boundingBoxXYZ.Max += new XYZ(num3, num3, num3);
					view3D.IsSectionBoxActive = true;
					view3D.SetSectionBox(boundingBoxXYZ);
					XYZ xYZ3 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					view3D.SetOrientation(new ViewOrientation3D(xYZ3 - xYZ * 100.0, xYZ2, xYZ));
				}
				switch ((((JToken)object_1).Value<string>((object)"display") ?? "shaded_edges").ToLowerInvariant())
				{
				case "shaded":
					view3D.DisplayStyle = DisplayStyle.Shading;
					break;
				default:
					view3D.DisplayStyle = DisplayStyle.ShadingWithEdges;
					break;
				case "hidden":
					view3D.DisplayStyle = DisplayStyle.HLR;
					break;
				case "realistic":
					view3D.DisplayStyle = DisplayStyle.Realistic;
					break;
				}
				view3D.DetailLevel = ViewDetailLevel.Fine;
				int? num5 = ((JToken)object_1).Value<int?>((object)"scale");
				if (num5.HasValue && num5.Value > 0)
				{
					view3D.Scale = num5.Value;
				}
				mcpToolResult_0.Data["view_id"] = view3D.Id.bqynAg4Pog4();
				mcpToolResult_0.Data["name"] = view3D.Name;
				mcpToolResult_0.Data["section_box"] = boundingBoxXYZ != null;
				if (jArray.Count > 0)
				{
					mcpToolResult_0.Data["notes"] = jArray;
				}
				mcpToolResult_0.Data["message"] = "Da tao view 3D '" + view3D.Name + "'" + ((boundingBoxXYZ != null) ? " co section box." : " (khong section box).");
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Thieu name.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi tao view 3D: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_copy_views_from_document", "Copy tu file Revit mau (source_path .rvt/.rte hoac source_title neu dang mo) sang du an hien hanh: drafting_views, schedules, view_templates (theo ten), titleblocks (ten Family), legends (copy NOI DUNG vao legend moi duoc nhan ban tu legend co san trong du an). Trung ten type: dung type cua du an dich.", "{\"type\":\"object\",\"properties\":{\"source_path\":{\"type\":\"string\"},\"source_title\":{\"type\":\"string\"},\"drafting_views\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"schedules\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"view_templates\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"titleblocks\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"legends\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"list_only\":{\"type\":\"boolean\",\"description\":\"Chi liet ke ten co trong file mau, khong copy\"}}}", RequiresTransaction = false)]
	public static void xQvLtCh9ZK1(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		Document document = null;
		bool flag = false;
		try
		{
			string text = jobject_0.Value<string>("source_path");
			string text2 = jobject_0.Value<string>("source_title");
			bool valueOrDefault = jobject_0.Value<bool?>("list_only") == true;
			foreach (Document document2 in uiapplication_0.Application.Documents)
			{
				if ((!document2.Equals(document_0) || valueOrDefault) && ((!string.IsNullOrEmpty(text) && string.Equals(Path.GetFullPath(document2.PathName ?? "x"), qqILte1Qnq8(text), StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(text2) && string.Equals(document2.Title, text2, StringComparison.OrdinalIgnoreCase))))
				{
					document = document2;
					break;
				}
			}
			if (((document == null) & valueOrDefault) && string.IsNullOrEmpty(text))
			{
				document = document_0;
			}
			if (document == null)
			{
				if (string.IsNullOrEmpty(text) || !File.Exists(text))
				{
					mcpToolResult_0.Error = "Khong tim thay file mau (source_path) hoac tai lieu dang mo (source_title).";
					return;
				}
				document = uiapplication_0.Application.OpenDocumentFile(text);
				flag = true;
			}
			List<View> LMgP6YNrqrm = new FilteredElementCollector(document).OfClass(typeof(View)).Cast<View>().ToList();
			if (jobject_0.Value<bool?>("list_only") == true)
			{
				mcpToolResult_0.Data["drafting_views"] = new JArray(from v in LMgP6YNrqrm
					where !v.IsTemplate && v.ViewType == ViewType.DraftingView
					select v.Name);
				mcpToolResult_0.Data["legends"] = new JArray(from v in LMgP6YNrqrm
					where !v.IsTemplate && v.ViewType == ViewType.Legend
					select v.Name);
				mcpToolResult_0.Data["schedules"] = new JArray(from v in LMgP6YNrqrm.OfType<ViewSchedule>()
					where !v.IsTemplate && !v.IsTitleblockRevisionSchedule
					select v.Name);
				mcpToolResult_0.Data["view_templates"] = new JArray(from v in LMgP6YNrqrm
					where v.IsTemplate
					select v.Name);
				mcpToolResult_0.Data["titleblocks"] = new JArray((from FamilySymbol s in new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol))
					select s.FamilyName + " : " + s.Name).Distinct());
				mcpToolResult_0.Data["message"] = "Da liet ke noi dung file mau '" + document.Title + "'.";
				mcpToolResult_0.Success = true;
				return;
			}
			CopyPasteOptions copyPasteOptions = new CopyPasteOptions();
			copyPasteOptions.SetDuplicateTypeNamesHandler(new EhcPfcP6kLZf0AyX5ujv());
			JArray jArray = new JArray();
			JArray vUiP6dvCPHA = new JArray();
			List<ElementId> list = new List<ElementId>();
			list.AddRange(HyxLtx74NUs("drafting_views", (View v) => !v.IsTemplate && v.ViewType == ViewType.DraftingView));
			list.AddRange(HyxLtx74NUs("schedules", (View v) => !v.IsTemplate && v is ViewSchedule));
			list.AddRange(HyxLtx74NUs("view_templates", (View v) => v.IsTemplate));
			if (jobject_0["titleblocks"] is JArray jArray2)
			{
				List<FamilySymbol> source = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
					.ToList();
				foreach (JToken item in jArray2)
				{
					string n = item.ToString();
					List<ElementId> list2 = (from s in source
						where string.Equals(s.FamilyName, n, StringComparison.OrdinalIgnoreCase) || string.Equals(s.Name, n, StringComparison.OrdinalIgnoreCase)
						select s.Id).ToList();
					if (list2.Count == 0)
					{
						vUiP6dvCPHA.Add("titleblocks: khong co '" + n + "'");
					}
					list.AddRange(list2);
				}
			}
			using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "MCP: Copy tu file mau"))
			{
				transactionGroup.Start();
				if (list.Count > 0)
				{
					using Transaction transaction = new Transaction(document_0, "MCP: Copy views/types");
					transaction.Start();
					ICollection<ElementId> collection = ElementTransformUtils.CopyElements(document, list, document_0, Transform.Identity, copyPasteOptions);
					transaction.Commit();
					foreach (ElementId item2 in collection)
					{
						Element element = document_0.GetElement(item2);
						jArray.Add(new JObject
						{
							["id"] = item2.bqynAg4Pog4(),
							["name"] = element?.Name,
							["kind"] = element?.GetType().Name
						});
					}
				}
				if (jobject_0["legends"] is JArray { Count: >0 } jArray3)
				{
					View view = new FilteredElementCollector(document_0).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View v) => !v.IsTemplate && v.ViewType == ViewType.Legend);
					foreach (JToken item3 in jArray3)
					{
						string n2 = item3.ToString();
						View wUuPrHqxk1F = LMgP6YNrqrm.FirstOrDefault((View v) => !v.IsTemplate && v.ViewType == ViewType.Legend && string.Equals(v.Name, n2, StringComparison.OrdinalIgnoreCase));
						if (wUuPrHqxk1F == null)
						{
							vUiP6dvCPHA.Add("legends: khong co '" + n2 + "' trong file mau");
							continue;
						}
						if (view != null)
						{
							using (Transaction transaction2 = new Transaction(document_0, "MCP: Copy legend " + n2))
							{
								transaction2.Start();
								View view2 = document_0.GetElement(view.Duplicate(ViewDuplicateOption.Duplicate)) as View;
								view2.Name = IXILt9eeZG9(document_0, wUuPrHqxk1F.Name);
								view2.Scale = wUuPrHqxk1F.Scale;
								List<ElementId> list3 = (from e in new FilteredElementCollector(document, wUuPrHqxk1F.Id).WhereElementIsNotElementType()
									where e.Category != null && e.ViewSpecific && e.OwnerViewId == wUuPrHqxk1F.Id
									select e.Id).ToList();
								if (list3.Count > 0)
								{
									ElementTransformUtils.CopyElements(wUuPrHqxk1F, list3, view2, Transform.Identity, copyPasteOptions);
								}
								transaction2.Commit();
								jArray.Add(new JObject
								{
									["id"] = view2.Id.bqynAg4Pog4(),
									["name"] = view2.Name,
									["kind"] = "Legend",
									["elements"] = list3.Count
								});
							}
							continue;
						}
						vUiP6dvCPHA.Add("legends: du an dich chua co Legend nao de nhan ban (tao 1 Legend trong Revit truoc)");
						break;
					}
				}
				transactionGroup.Assimilate();
			}
			mcpToolResult_0.Data["source"] = document.Title;
			mcpToolResult_0.Data["copied"] = jArray;
			mcpToolResult_0.Data["errors"] = vUiP6dvCPHA;
			mcpToolResult_0.Data["message"] = "Da copy " + jArray.Count + " muc tu '" + document.Title + "'" + ((vUiP6dvCPHA.Count <= 0) ? "" : (", " + vUiP6dvCPHA.Count + " loi")) + ".";
			mcpToolResult_0.Success = jArray.Count > 0;
			if (!mcpToolResult_0.Success)
			{
				mcpToolResult_0.Error = "Khong copy duoc muc nao. " + string.Join("; ", vUiP6dvCPHA.Select((JToken e) => e.ToString()));
			}
			List<ElementId> HyxLtx74NUs(string string_0, Func<View, bool> func_0)
			{
				List<ElementId> list4 = new List<ElementId>();
				if (jobject_0[string_0] is JArray jArray4)
				{
					{
						foreach (JToken item4 in jArray4)
						{
							string n3 = item4.ToString();
							View view3 = LMgP6YNrqrm.FirstOrDefault((View x) => func_0(x) && string.Equals(x.Name, n3, StringComparison.OrdinalIgnoreCase));
							if (view3 != null)
							{
								list4.Add(view3.Id);
							}
							else
							{
								vUiP6dvCPHA.Add(string_0 + ": khong co '" + n3 + "' trong file mau");
							}
						}
						return list4;
					}
				}
				return list4;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi copy tu file mau: " + ex.Message;
		}
		finally
		{
			if (flag && document != null)
			{
				try
				{
					document.Close(saveModified: false);
				}
				catch
				{
				}
			}
		}
	}

	[McpToolAttribute("revit_create_sheet_list", "Tao bang danh muc ban ve (Sheet List) gom So hieu + Ten ban ve, loc theo tien to so hieu (number_prefix, VD 'SC-'), sap xep theo so hieu. Tuy chon dat len sheet_id tai x_mm, y_mm (goc tren-trai).", "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"},\"number_prefix\":{\"type\":\"string\"},\"number_header\":{\"type\":\"string\"},\"name_header\":{\"type\":\"string\"},\"sheet_id\":{\"type\":\"integer\"},\"x_mm\":{\"type\":\"number\"},\"y_mm\":{\"type\":\"number\"}}}", RequiresTransaction = true)]
	public static void gbWLtiL8Hio(JToken jtoken_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ViewSchedule viewSchedule = ViewSchedule.CreateSheetList(document_0);
			viewSchedule.Name = IXILt9eeZG9(document_0, jtoken_0.Value<string>("name") ?? "DANH MỤC BẢN VẼ");
			ScheduleDefinition definition = viewSchedule.Definition;
			SchedulableField schedulableField = null;
			SchedulableField schedulableField2 = null;
			foreach (SchedulableField schedulableField3 in definition.GetSchedulableFields())
			{
				if (!(schedulableField3.ParameterId == new ElementId(BuiltInParameter.SHEET_NUMBER)))
				{
					if (schedulableField3.ParameterId == new ElementId(BuiltInParameter.SHEET_NAME))
					{
						schedulableField2 = schedulableField3;
					}
				}
				else
				{
					schedulableField = schedulableField3;
				}
			}
			if (schedulableField == null || schedulableField2 == null)
			{
				mcpToolResult_0.Error = "Khong tim thay truong Sheet Number/Sheet Name.";
				return;
			}
			ScheduleField scheduleField = definition.AddField(schedulableField);
			ScheduleField scheduleField2 = definition.AddField(schedulableField2);
			scheduleField.ColumnHeading = jtoken_0.Value<string>("number_header") ?? "SỐ HIỆU";
			scheduleField2.ColumnHeading = jtoken_0.Value<string>("name_header") ?? "TÊN BẢN VẼ";
			string value = jtoken_0.Value<string>("number_prefix");
			if (!string.IsNullOrEmpty(value))
			{
				definition.AddFilter(new ScheduleFilter(scheduleField.FieldId, ScheduleFilterType.BeginsWith, value));
			}
			definition.AddSortGroupField(new ScheduleSortGroupField(scheduleField.FieldId, ScheduleSortOrder.Ascending));
			mcpToolResult_0.Data["schedule_id"] = viewSchedule.Id.bqynAg4Pog4();
			mcpToolResult_0.Data["name"] = viewSchedule.Name;
			long valueOrDefault = jtoken_0.Value<long?>("sheet_id").GetValueOrDefault();
			if (valueOrDefault > 0L)
			{
				if (document_0.GetElement(new ElementId(valueOrDefault)) is ViewSheet viewSheet)
				{
					XYZ origin = new XYZ((jtoken_0.Value<double?>("x_mm") ?? 20.0) / 304.8, (jtoken_0.Value<double?>("y_mm") ?? 280.0) / 304.8, 0.0);
					ScheduleSheetInstance scheduleSheetInstance = ScheduleSheetInstance.Create(document_0, viewSheet.Id, viewSchedule.Id, origin);
					mcpToolResult_0.Data["instance_id"] = scheduleSheetInstance.Id.bqynAg4Pog4();
				}
				else
				{
					mcpToolResult_0.Data["warning"] = "Khong tim thay sheet_id, chua dat len sheet.";
				}
			}
			mcpToolResult_0.Data["message"] = "Da tao Sheet List '" + viewSchedule.Name + "'.";
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi tao Sheet List: " + ex.Message;
		}
	}

	private static string qqILte1Qnq8(string string_0)
	{
		try
		{
			return Path.GetFullPath(string_0);
		}
		catch
		{
			return string_0 ?? string.Empty;
		}
	}

	private static BoundingBoxXYZ IOuLtlBrDc7(BoundingBoxXYZ boundingBoxXYZ_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (boundingBoxXYZ_0 == null)
		{
			return new BoundingBoxXYZ
			{
				Min = xyz_0,
				Max = xyz_1
			};
		}
		boundingBoxXYZ_0.Min = new XYZ(Math.Min(boundingBoxXYZ_0.Min.X, xyz_0.X), Math.Min(boundingBoxXYZ_0.Min.Y, xyz_0.Y), Math.Min(boundingBoxXYZ_0.Min.Z, xyz_0.Z));
		boundingBoxXYZ_0.Max = new XYZ(Math.Max(boundingBoxXYZ_0.Max.X, xyz_1.X), Math.Max(boundingBoxXYZ_0.Max.Y, xyz_1.Y), Math.Max(boundingBoxXYZ_0.Max.Z, xyz_1.Z));
		return boundingBoxXYZ_0;
	}

	private static string IXILt9eeZG9(Document document_0, string string_0)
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

	internal static bool pK20FxwqgkKagBYgrGx6()
	{
		return g8Xnyvwqqgm6xnKyZGwA == null;
	}
}

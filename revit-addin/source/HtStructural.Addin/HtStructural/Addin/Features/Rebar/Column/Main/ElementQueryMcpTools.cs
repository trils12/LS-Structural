using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class ElementQueryMcpTools
{
	private static object CyqhHcwqjW30yB2PqhOL;

	[McpToolAttribute("revit_delete_element", "Xoa mot Element khoi mo hinh", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}", RequiresTransaction = true)]
	private void TfSLY3ygXdp(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId elementId = ElementIdCompat.KSInAEUoaV8((jobject_0["elementId"] ?? jobject_0["element_id"]).Value<int>());
			if (document_0.GetElement(elementId) == null)
			{
				mcpToolResult_0.Error = "Khong tim thay Element hoac Element da bi xoa.";
				return;
			}
			ICollection<ElementId> collection = document_0.Delete(elementId);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data["message"] = $"Xoa thanh cong {collection?.Count ?? 0} doi tuong lien quan.";
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi xoa Element (co the do bi Pin hoac khoa): " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_elements_by_category", "Lay tat ca ElementId thuoc mot BuiltInCategory (vi du: OST_StructuralColumns, OST_StructuralFraming)", "{\"type\":\"object\",\"properties\":{\"categoryName\":{\"type\":\"string\"}},\"required\":[\"categoryName\"]}")]
	private void YAILYZueQKZ(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		string text = jobject_0["categoryName"].Value<string>();
		if (Enum.TryParse<BuiltInCategory>(text, ignoreCase: true, out var result))
		{
			ICollection<ElementId> collection = new FilteredElementCollector(document_0).WhereElementIsNotElementType().OfCategory(result).ToElementIds();
			JArray jArray = new JArray();
			foreach (ElementId item in collection)
			{
				jArray.Add(item.Value);
			}
			mcpToolResult_0.Data["elementIds"] = jArray;
			mcpToolResult_0.Success = true;
		}
		else
		{
			mcpToolResult_0.Error = "Khong tim thay BuiltInCategory: " + text;
		}
	}

	[McpToolAttribute("revit_delete_beam_dimensions", "Xoa tat ca cac duong Dim trong View hien tai lien quan den Host Beam", "{\"type\":\"object\",\"properties\":{\"hostId\":{\"type\":\"integer\"}},\"required\":[\"hostId\"]}", RequiresTransaction = true)]
	private void RtXLYPuQcR4(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId elementId = ElementIdCompat.KSInAEUoaV8(jobject_0["hostId"].Value<int>());
			View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
			if (view != null)
			{
				List<Dimension> list = new FilteredElementCollector(document_0, view.Id).OfCategory(BuiltInCategory.OST_Dimensions).WhereElementIsNotElementType().Cast<Dimension>()
					.ToList();
				int num = 0;
				foreach (Dimension item in list)
				{
					bool flag = false;
					try
					{
						if (item.References != null)
						{
							foreach (Reference reference in item.References)
							{
								if (reference.ElementId == elementId)
								{
									flag = true;
									break;
								}
							}
						}
					}
					catch
					{
					}
					if (flag)
					{
						document_0.Delete(item.Id);
						num++;
					}
				}
				mcpToolResult_0.Data["deletedCount"] = num;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi xoa Dim cu: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_family_instances", "Lay danh sach ElementId cua cac FamilyInstance theo ten Family hoac Type", "{\"type\":\"object\",\"properties\":{\"familyName\":{\"type\":\"string\"}},\"required\":[\"familyName\"]}")]
	private void gvPLYREjElX(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		string OqnPQT4QRFX = jobject_0["familyName"].Value<string>();
		List<FamilyInstance> list = new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>().Where((FamilyInstance x) =>
		{
			FamilySymbol symbol = x.Symbol;
			if (symbol == null || !(symbol.FamilyName?.IndexOf(OqnPQT4QRFX, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				FamilySymbol symbol2 = x.Symbol;
				if (symbol2 != null)
				{
					return symbol2.Name?.IndexOf(OqnPQT4QRFX, StringComparison.OrdinalIgnoreCase) >= 0;
				}
				return false;
			}
			return true;
		})
			.ToList();
		JArray jArray = new JArray();
		foreach (FamilyInstance item in list)
		{
			jArray.Add(item.Id.Value);
		}
		mcpToolResult_0.Data["elementIds"] = jArray;
		mcpToolResult_0.Success = true;
	}

	[McpToolAttribute("revit_get_element_host", "Lay ElementId cua Host (Vat chu) cua mot doi tuong (vi du: lay Host cua Rebar)", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}")]
	private void pvqLYJ9Z52k(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["elementId"].Value<int>());
			Element element = document_0.GetElement(id);
			ElementId elementId;
			object obj;
			if (element != null)
			{
				elementId = ElementId.InvalidElementId;
				if (element is Rebar rebar)
				{
					elementId = rebar.GetHostId();
				}
				else if (element is FamilyInstance { Host: var host })
				{
					if (host != null)
					{
						obj = host.Id;
						if (obj != null)
						{
							goto IL_009b;
						}
					}
					else
					{
						obj = null;
					}
					obj = ElementId.InvalidElementId;
					goto IL_009b;
				}
				goto IL_0040;
			}
			mcpToolResult_0.Error = "Khong tim thay Element.";
			return;
			IL_009b:
			elementId = (ElementId)obj;
			goto IL_0040;
			IL_0040:
			if (elementId != null && elementId != ElementId.InvalidElementId)
			{
				mcpToolResult_0.Data["hostId"] = elementId.Value;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Data["message"] = "Element khong co Host hop le.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay Host: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_views_from_selection", "Lay tat ca ElementId cua cac View (MCN) tu danh sach doi tuong dang chon hoac tu active view", "{\"type\":\"object\",\"properties\":{}}")]
	private void uCrLYDlrtu3(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				mcpToolResult_0.Error = "Khong co Active UIDocument.";
				return;
			}
			ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
			HashSet<ElementId> hashSet = new HashSet<ElementId>();
			JArray jArray = new JArray();
			foreach (ElementId item in elementIds)
			{
				Element element = document_0.GetElement(item);
				if (element == null)
				{
					continue;
				}
				JObject jObject = new JObject();
				jObject["id"] = item.Value;
				jObject["class"] = element.GetType().FullName;
				jObject["name"] = element.Name;
				Category category = element.Category;
				object obj;
				if (category != null)
				{
					obj = category.Name;
					if (obj != null)
					{
						goto IL_017b;
					}
				}
				else
				{
					obj = null;
				}
				obj = "NoCategory";
				goto IL_017b;
				IL_017b:
				jObject["category"] = (string?)obj;
				jObject["isView"] = element is View;
				jObject["isViewport"] = element is Viewport;
				if (element is Viewport viewport)
				{
					jObject["vp_viewId"] = viewport.ViewId.Value;
					View view = document_0.GetElement(viewport.ViewId) as View;
					jObject["iv_null"] = view == null;
					if (view != null)
					{
						jObject["iv_name"] = view.Name;
						jObject["iv_isTemplate"] = view.IsTemplate;
						jObject["iv_is3D"] = view is View3D;
						jObject["iv_isSheet"] = view is ViewSheet;
					}
				}
				jArray.Add(jObject);
			}
			mcpToolResult_0.Data["debugSelection"] = jArray;
			foreach (ElementId item2 in elementIds)
			{
				Element element2 = document_0.GetElement(item2);
				if (element2 == null)
				{
					continue;
				}
				ElementId elementId = ElementId.InvalidElementId;
				if (element2 is Viewport viewport2)
				{
					elementId = viewport2.ViewId;
				}
				else if (element2 is View)
				{
					elementId = element2.Id;
				}
				else
				{
					Parameter parameter = element2.get_Parameter(BuiltInParameter.VIEWPORT_SCALE);
					if (parameter != null && parameter.HasValue)
					{
						elementId = parameter.AsElementId();
					}
				}
				if (elementId != null && elementId != ElementId.InvalidElementId && document_0.GetElement(elementId) is View { IsTemplate: false } view2 && !(view2 is View3D) && !(view2 is ViewSheet))
				{
					hashSet.Add(elementId);
				}
			}
			if (hashSet.Count == 0)
			{
				View activeView = document_0.ActiveView;
				if (activeView != null && !activeView.IsTemplate && !(activeView is View3D) && !(activeView is ViewSheet))
				{
					hashSet.Add(activeView.Id);
				}
			}
			JArray jArray2 = new JArray();
			foreach (ElementId item3 in hashSet)
			{
				if (document_0.GetElement(item3) is View view3)
				{
					JObject jObject2 = new JObject();
					jObject2["id"] = item3.Value;
					jObject2["name"] = view3.Name;
					jArray2.Add(jObject2);
				}
			}
			mcpToolResult_0.Data["views"] = jArray2;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay danh sach View: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_set_active_view", "Set active view hien tai trong Revit", "{\"type\":\"object\",\"properties\":{\"viewId\":{\"type\":\"integer\"},\"view_id\":{\"type\":\"integer\"}}}")]
	private void xnBLYb0Nbp7(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0["viewId"];
				if (obj != null)
				{
					goto IL_0013;
				}
			}
			else
			{
				obj = null;
			}
			obj = jobject_0?["view_id"];
			goto IL_0013;
			IL_0013:
			JToken jToken = (JToken)obj;
			if (jToken == null)
			{
				mcpToolResult_0.Error = "Vui long truyen viewId hoac view_id.";
				return;
			}
			ElementId id = ElementIdCompat.KSInAEUoaV8(jToken.Value<int>());
			if (document_0.GetElement(id) is View view)
			{
				UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
				if (activeUIDocument == null)
				{
					mcpToolResult_0.Error = "ActiveUIDocument is null.";
					return;
				}
				activeUIDocument.ActiveView = view;
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = "Set active view thanh cong: " + view.Name;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi set active view: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_view_dimensions", "Lay danh sach tat ca cac duong Dim trong View (mac dinh la Active View)", "{\"type\":\"object\",\"properties\":{\"viewId\":{\"type\":\"integer\"}}}")]
	private void FU7LYv5LHZT(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
			if (view == null)
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
				return;
			}
			List<Dimension> list = new FilteredElementCollector(document_0, view.Id).OfCategory(BuiltInCategory.OST_Dimensions).WhereElementIsNotElementType().Cast<Dimension>()
				.ToList();
			JArray jArray = new JArray();
			foreach (Dimension item in list)
			{
				JObject jObject = new JObject();
				jObject["id"] = item.Id.Value;
				jObject["typeId"] = item.GetTypeId().Value;
				jObject["typeName"] = item.Name;
				if (!item.Value.HasValue)
				{
					jObject["value"] = null;
				}
				else
				{
					jObject["value"] = McpUnitHelper.NaILKiM0nmS(item.Value.Value);
				}
				jObject["valueString"] = item.ValueString;
				try
				{
					if (item.Curve is Line line)
					{
						XYZ endPoint = line.GetEndPoint(0);
						XYZ endPoint2 = line.GetEndPoint(1);
						jObject["line_start_x"] = McpUnitHelper.NaILKiM0nmS(endPoint.X);
						jObject["line_start_y"] = McpUnitHelper.NaILKiM0nmS(endPoint.Y);
						jObject["line_start_z"] = McpUnitHelper.NaILKiM0nmS(endPoint.Z);
						jObject["line_end_x"] = McpUnitHelper.NaILKiM0nmS(endPoint2.X);
						jObject["line_end_y"] = McpUnitHelper.NaILKiM0nmS(endPoint2.Y);
						jObject["line_end_z"] = McpUnitHelper.NaILKiM0nmS(endPoint2.Z);
					}
				}
				catch
				{
				}
				JArray jArray2 = new JArray();
				try
				{
					if (item.References != null)
					{
						foreach (Reference reference in item.References)
						{
							if (reference != null)
							{
								jArray2.Add(reference.ConvertToStableRepresentation(document_0));
							}
						}
					}
				}
				catch
				{
				}
				jObject["references"] = jArray2;
				jArray.Add(jObject);
			}
			mcpToolResult_0.Data["dimensions"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay danh sach Dim: " + ex.Message;
		}
	}

	internal static bool uSpmnuwqNm0RV2q9nWoX()
	{
		return CyqhHcwqjW30yB2PqhOL == null;
	}
}

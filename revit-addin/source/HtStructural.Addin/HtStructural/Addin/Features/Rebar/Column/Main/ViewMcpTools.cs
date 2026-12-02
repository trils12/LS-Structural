using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Setup.HtMCP.UI;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class ViewMcpTools
{
	internal static object SSonygwq8yKVV7WEadCc;

	[McpToolAttribute("revit_get_views", "Lay danh sach tat ca cac View trong du an (nhu FloorPlan, Section, 3D)", "{\"type\":\"object\",\"properties\":{}}")]
	public static void ucXLp2ejsGt(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		List<View> list = (from View v in new FilteredElementCollector(document_0).OfClass(typeof(View))
			where !v.IsTemplate
			orderby v.Name
			select v).ToList();
		JArray jArray = new JArray();
		foreach (View item2 in list)
		{
			JObject item = new JObject
			{
				["name"] = item2.Name,
				["type"] = item2.ViewType.ToString(),
				["id"] = item2.Id.bqynAg4Pog4()
			};
			jArray.Add(item);
		}
		mcpToolResult_0.Data["views"] = jArray;
		mcpToolResult_0.Success = true;
	}

	[McpToolAttribute("revit_create_section_view", "Tao mat cat (Section View) theo duong thang tren mat bang", "{\"type\":\"object\",\"properties\":{\"start_x\":{\"type\":\"number\"},\"start_y\":{\"type\":\"number\"},\"end_x\":{\"type\":\"number\"},\"end_y\":{\"type\":\"number\"},\"bottom_z\":{\"type\":\"number\"},\"height\":{\"type\":\"number\"},\"depth\":{\"type\":\"number\"},\"viewName\":{\"type\":\"string\"},\"name\":{\"type\":\"string\"},\"sectionTypeName\":{\"type\":\"string\"},\"hostId\":{\"type\":\"integer\"}},\"required\":[\"start_x\",\"start_y\",\"end_x\",\"end_y\",\"height\",\"depth\"]}", RequiresTransaction = true)]
	public static void CreateSectionView(JObject p, object app, Document doc, McpToolResult result)
	{
		try
		{
			XYZ xYZ = new XYZ(McpUnitHelper.oMPLKCxaIFv(p["start_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(p["start_y"].Value<double>()), 0.0);
			XYZ xYZ2 = new XYZ(McpUnitHelper.oMPLKCxaIFv(p["end_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(p["end_y"].Value<double>()), 0.0);
			double double_ = ((p["bottom_z"] != null && p["bottom_z"].Type != JTokenType.Null) ? p["bottom_z"].Value<double>() : ((doc.ActiveView?.Origin.Z ?? 0.0) * 304.8));
			double double_2 = ((p["height"] == null || p["height"].Type == JTokenType.Null) ? 3000.0 : p["height"].Value<double>());
			double double_3 = ((p["depth"] == null || p["depth"].Type == JTokenType.Null) ? 1500.0 : p["depth"].Value<double>());
			double num = McpUnitHelper.oMPLKCxaIFv(double_);
			double num2 = McpUnitHelper.oMPLKCxaIFv(double_2);
			double z = McpUnitHelper.oMPLKCxaIFv(double_3);
			JToken? jToken = p["viewName"];
			object obj;
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_016f;
				}
			}
			else
			{
				obj = null;
			}
			JToken? jToken2 = p["name"];
			obj = ((jToken2 == null) ? null : jToken2.Value<string>());
			goto IL_016f;
			IL_016f:
			string text = (string)obj;
			JToken? jToken3 = p["sectionTypeName"];
			string text2 = ((jToken3 == null) ? null : jToken3.Value<string>());
			ElementId elementId = null;
			if (p["hostId"] != null)
			{
				elementId = ElementIdCompat.KSInAEUoaV8(p["hostId"].Value<int>());
			}
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			XYZ basisZ = XYZ.BasisZ;
			XYZ xYZ4 = xYZ3.CrossProduct(basisZ);
			Transform identity = Transform.Identity;
			XYZ origin = (xYZ + xYZ2) / 2.0 + new XYZ(0.0, 0.0, num + num2 / 2.0);
			double num3 = num2;
			double num4 = num2;
			double num5 = xYZ.DistanceTo(xYZ2) / 2.0;
			double num6 = num2 / 2.0;
			if (elementId != null)
			{
				Element element = doc.GetElement(elementId);
				if (element != null)
				{
					if (element is FamilyInstance familyInstance)
					{
						num3 = familyInstance.Symbol.LookupParameter("b")?.AsDouble() ?? familyInstance.Symbol.LookupParameter("Width")?.AsDouble() ?? num3;
						num4 = familyInstance.Symbol.LookupParameter("h")?.AsDouble() ?? familyInstance.Symbol.LookupParameter("Height")?.AsDouble() ?? num4;
					}
					num5 = num3 / 2.0 + 0.49212598425196846;
					num6 = num4 / 2.0 + 0.49212598425196846;
					BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						XYZ xYZ5 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
						XYZ xYZ6 = (xYZ + xYZ2) / 2.0;
						double num7 = (xYZ5 - xYZ6).DotProduct(xYZ4);
						origin = xYZ6 + new XYZ(0.0, 0.0, xYZ5.Z) + xYZ4 * num7;
					}
				}
			}
			identity.Origin = origin;
			identity.BasisX = xYZ3;
			identity.BasisY = basisZ;
			identity.BasisZ = xYZ4;
			BoundingBoxXYZ boundingBoxXYZ2 = new BoundingBoxXYZ();
			boundingBoxXYZ2.Transform = identity;
			boundingBoxXYZ2.Min = new XYZ(0.0 - num5, 0.0 - num6, 0.0);
			boundingBoxXYZ2.Max = new XYZ(num5, num6, z);
			ViewFamilyType viewFamilyType = null;
			if (!string.IsNullOrEmpty(text2))
			{
				string toaP6EYlYGl = ((text2 == "PX") ? "BS-12-MCN-CT-Dầm PX" : "BS-13-MCN-CT-Dầm PY");
				viewFamilyType = new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => (x.ViewFamily == ViewFamily.Section || x.ViewFamily == ViewFamily.Detail) && x.Name.Equals(toaP6EYlYGl, StringComparison.OrdinalIgnoreCase));
				if (viewFamilyType == null)
				{
					List<string> values = (from ViewFamilyType x in new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType))
						where x.ViewFamily == ViewFamily.Section || x.ViewFamily == ViewFamily.Detail
						select x.Name).ToList();
					result.Error = "Khong tim thay ViewFamilyType '" + toaP6EYlYGl + "'. Cac kieu hien co: " + string.Join(", ", values);
					return;
				}
			}
			else
			{
				viewFamilyType = new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Section);
			}
			if (viewFamilyType == null)
			{
				result.Error = "Khong tim thay ViewFamilyType cho Section.";
				return;
			}
			ViewSection viewSection = null;
			viewSection = ((viewFamilyType.ViewFamily == ViewFamily.Detail) ? ViewSection.CreateDetail(doc, viewFamilyType.Id, boundingBoxXYZ2) : ViewSection.CreateSection(doc, viewFamilyType.Id, boundingBoxXYZ2));
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					viewSection.Name = text;
				}
				catch
				{
					viewSection.Name = $"{text}_{viewSection.Id.bqynAg4Pog4()}";
				}
			}
			int num8 = viewSection.Id.bqynAg4Pog4();
			result.Data["id"] = num8;
			result.Data["section_id"] = num8;
			result.Data["view_name"] = viewSection.Name;
			result.Success = true;
		}
		catch (Exception ex)
		{
			result.Error = "Loi khi tao Section View: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_reference_section", "Tao mat cat tham chieu (Reference Section) den mot view khac", "{\"type\":\"object\",\"properties\":{\"start_x\":{\"type\":\"number\"},\"start_y\":{\"type\":\"number\"},\"start_z\":{\"type\":\"number\"},\"end_x\":{\"type\":\"number\"},\"end_y\":{\"type\":\"number\"},\"end_z\":{\"type\":\"number\"},\"viewIdToReference\":{\"type\":\"integer\"},\"viewId\":{\"type\":\"integer\"}},\"required\":[\"start_x\",\"start_y\",\"end_x\",\"end_y\",\"viewIdToReference\"]}", RequiresTransaction = true)]
	public static void DURLpf9ucwl(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			double z = ((jobject_0["start_z"] != null) ? McpUnitHelper.oMPLKCxaIFv(jobject_0["start_z"].Value<double>()) : 0.0);
			double z2 = ((jobject_0["end_z"] == null) ? 0.0 : McpUnitHelper.oMPLKCxaIFv(jobject_0["end_z"].Value<double>()));
			bool flag = jobject_0["start_z"] != null && jobject_0["end_z"] != null;
			XYZ xYZ = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["start_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["start_y"].Value<double>()), z);
			XYZ xYZ2 = new XYZ(McpUnitHelper.oMPLKCxaIFv(jobject_0["end_x"].Value<double>()), McpUnitHelper.oMPLKCxaIFv(jobject_0["end_y"].Value<double>()), z2);
			ElementId viewIdToReference = ElementIdCompat.KSInAEUoaV8(jobject_0["viewIdToReference"].Value<int>());
			ElementId elementId = document_0.ActiveView.Id;
			if (jobject_0["viewId"] != null)
			{
				elementId = ElementIdCompat.KSInAEUoaV8(jobject_0["viewId"].Value<int>());
			}
			if (document_0.GetElement(elementId) is View view && !flag)
			{
				double z3 = view.Origin.Z;
				xYZ = new XYZ(xYZ.X, xYZ.Y, z3);
				xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, z3);
			}
			ViewSection.CreateReferenceSection(document_0, elementId, viewIdToReference, xYZ, xYZ2);
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Reference Section: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_view_crop_bounds", "Lay gioi han Hop cat (CropBox) cua View hien hanh theo he toa do local (Metric)", "{\"type\":\"object\",\"properties\":{}}")]
	public static void IHYLpIntdAp(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
			if (view == null)
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
				return;
			}
			if (!view.CropBoxActive)
			{
				mcpToolResult_0.Data["min_x"] = -1000000.0;
				mcpToolResult_0.Data["max_x"] = 1000000.0;
				mcpToolResult_0.Data["min_y"] = -1000000.0;
				mcpToolResult_0.Data["max_y"] = 1000000.0;
				mcpToolResult_0.Success = true;
				return;
			}
			BoundingBoxXYZ cropBox = view.CropBox;
			if (cropBox != null)
			{
				mcpToolResult_0.Data["min_x"] = McpUnitHelper.NaILKiM0nmS(cropBox.Min.X);
				mcpToolResult_0.Data["max_x"] = McpUnitHelper.NaILKiM0nmS(cropBox.Max.X);
				mcpToolResult_0.Data["min_y"] = McpUnitHelper.NaILKiM0nmS(cropBox.Min.Y);
				mcpToolResult_0.Data["max_y"] = McpUnitHelper.NaILKiM0nmS(cropBox.Max.Y);
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Data["min_x"] = -1000000.0;
				mcpToolResult_0.Data["max_x"] = 1000000.0;
				mcpToolResult_0.Data["min_y"] = -1000000.0;
				mcpToolResult_0.Data["max_y"] = 1000000.0;
				mcpToolResult_0.Success = true;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi lay crop bounds: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_set_view_crop_bounds", "Dat gioi han Hop cat (CropBox) cua View theo he toa do local (Metric)", "{\"type\":\"object\",\"properties\":{\"viewId\":{\"type\":\"integer\"},\"min_x\":{\"type\":\"number\"},\"min_y\":{\"type\":\"number\"},\"max_x\":{\"type\":\"number\"},\"max_y\":{\"type\":\"number\"}},\"required\":[\"viewId\",\"min_x\",\"min_y\",\"max_x\",\"max_y\"]}", RequiresTransaction = true)]
	public static void W5qLpyWp02d(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["viewId"].Value<int>());
			if (document_0.GetElement(id) is View view)
			{
				double x = McpUnitHelper.oMPLKCxaIFv(jobject_0["min_x"].Value<double>());
				double y = McpUnitHelper.oMPLKCxaIFv(jobject_0["min_y"].Value<double>());
				double x2 = McpUnitHelper.oMPLKCxaIFv(jobject_0["max_x"].Value<double>());
				double y2 = McpUnitHelper.oMPLKCxaIFv(jobject_0["max_y"].Value<double>());
				BoundingBoxXYZ cropBox = view.CropBox;
				cropBox.Min = new XYZ(x, y, cropBox.Min.Z);
				cropBox.Max = new XYZ(x2, y2, cropBox.Max.Z);
				view.CropBox = cropBox;
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = "Set View Crop Bounds thanh cong.";
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi dat Crop Bounds: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_set_view_crop_active", "Bat/Tat che do CropBox va hien thi CropBox cua View", "{\"type\":\"object\",\"properties\":{\"viewId\":{\"type\":\"integer\"},\"cropBoxActive\":{\"type\":\"boolean\"},\"cropBoxVisible\":{\"type\":\"boolean\"}},\"required\":[\"viewId\",\"cropBoxActive\"]}", RequiresTransaction = true)]
	public static void VCVLpS9hdap(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["viewId"].Value<int>());
			if (document_0.GetElement(id) is View view)
			{
				bool value = (view.CropBoxActive = jobject_0["cropBoxActive"].Value<bool>());
				if (jobject_0["cropBoxVisible"] != null)
				{
					view.CropBoxVisible = jobject_0["cropBoxVisible"].Value<bool>();
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = $"Set CropBoxActive: {value}";
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay View.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi set Crop Active: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_view_templates", "Lay danh sach tat ca cac View Template trong du an", "{\"type\":\"object\",\"properties\":{}}")]
	public static void Q8fLpWrTIol(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<View> list = (from View v in new FilteredElementCollector(document_0).OfClass(typeof(View))
				where v.IsTemplate
				orderby v.Name
				select v).ToList();
			JArray jArray = new JArray();
			foreach (View item2 in list)
			{
				JObject item = new JObject
				{
					["name"] = item2.Name,
					["viewType"] = item2.ViewType.ToString(),
					["id"] = item2.Id.bqynAg4Pog4()
				};
				jArray.Add(item);
			}
			mcpToolResult_0.Data["templates"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay View Templates: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_apply_view_template", "Ap dung View Template cho mot View", "{\"type\":\"object\",\"properties\":{\"viewId\":{\"type\":\"integer\"},\"templateId\":{\"type\":\"integer\"}},\"required\":[\"viewId\",\"templateId\"]}", RequiresTransaction = true)]
	public static void AYVLp84pCl1(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int int_ = jobject_0["viewId"].Value<int>();
			int int_2 = jobject_0["templateId"].Value<int>();
			ElementId id = ElementIdCompat.KSInAEUoaV8(int_);
			ElementId id2 = ElementIdCompat.KSInAEUoaV8(int_2);
			View view = document_0.GetElement(id) as View;
			View view2 = document_0.GetElement(id2) as View;
			if (view != null)
			{
				if (view2 == null || !view2.IsTemplate)
				{
					mcpToolResult_0.Error = "Khong tim thay View Template hoac Element khong phai la template.";
					return;
				}
				view.ViewTemplateId = view2.Id;
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data["message"] = "Da gan View Template " + view2.Name + " cho View " + view.Name;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay View target.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi gan View Template: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_section_view_coords", "Lay toa do va thong tin cua ViewSection", "{\"type\":\"object\",\"properties\":{\"viewId\":{\"type\":\"integer\"}},\"required\":[\"viewId\"]}")]
	public static void vL2Lp51s8dI(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["viewId"].Value<int>());
			if (!(document_0.GetElement(id) is ViewSection viewSection))
			{
				mcpToolResult_0.Error = "Khong tim thay ViewSection.";
				return;
			}
			mcpToolResult_0.Data["origin_x"] = McpUnitHelper.NaILKiM0nmS(viewSection.Origin.X);
			mcpToolResult_0.Data["origin_y"] = McpUnitHelper.NaILKiM0nmS(viewSection.Origin.Y);
			mcpToolResult_0.Data["origin_z"] = McpUnitHelper.NaILKiM0nmS(viewSection.Origin.Z);
			mcpToolResult_0.Data["viewDirection_x"] = viewSection.ViewDirection.X;
			mcpToolResult_0.Data["viewDirection_y"] = viewSection.ViewDirection.Y;
			mcpToolResult_0.Data["viewDirection_z"] = viewSection.ViewDirection.Z;
			mcpToolResult_0.Data["rightDirection_x"] = viewSection.RightDirection.X;
			mcpToolResult_0.Data["rightDirection_y"] = viewSection.RightDirection.Y;
			mcpToolResult_0.Data["rightDirection_z"] = viewSection.RightDirection.Z;
			mcpToolResult_0.Data["upDirection_x"] = viewSection.UpDirection.X;
			mcpToolResult_0.Data["upDirection_y"] = viewSection.UpDirection.Y;
			mcpToolResult_0.Data["upDirection_z"] = viewSection.UpDirection.Z;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay toa do view: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_center_viewport_label", "Can giua tieu de (Viewport Label) cua cac Viewport cho nam dung giua dam. Do RIENG phan CHU (tam thoi dua LabelLineLength=0 de loai duong giong) bang GetLabelOutline, roi dich TUONG DOI nen khong bi lech va khong phu thuoc do dai chu. 'mode': 'crop' = theo tam CROP REGION THAT (GetCropShape) - dung khi crop cach deu 2 mep dam (mac dinh); 'beam' = theo duong tim location cua dam; 'beam_bbox' = theo tam bounding-box cau kien (gom ca tai san); 'section_origin' = theo goc toa do view U=0. 'inspect'=true: chi tra ve so lieu de kiem tra, KHONG dich tieu de. Neu khong truyen 'viewportIds' se lay cac Viewport dang chon.", "{\"type\":\"object\",\"properties\":{\"viewportIds\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"mode\":{\"type\":\"string\",\"enum\":[\"beam\",\"beam_bbox\",\"section_origin\",\"crop\"]},\"inspect\":{\"type\":\"boolean\"}}}", RequiresTransaction = true)]
	public static void UvNLpu1fL0C(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			JToken? jToken = jobject_0["mode"];
			object obj;
			if (jToken == null)
			{
				obj = null;
			}
			else
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			obj = "crop";
			goto IL_001c;
			IL_001c:
			string text = (string)obj;
			JToken? jToken2 = jobject_0["inspect"];
			bool flag = jToken2 != null && jToken2.Value<bool>();
			List<ElementId> list = new List<ElementId>();
			if (!(jobject_0["viewportIds"] is JArray { Count: >0 } jArray))
			{
				if (uiapplication_0?.ActiveUIDocument != null)
				{
					foreach (ElementId elementId in uiapplication_0.ActiveUIDocument.Selection.GetElementIds())
					{
						list.Add(elementId);
					}
				}
			}
			else
			{
				foreach (JToken item2 in jArray)
				{
					list.Add(ElementIdCompat.KSInAEUoaV8(item2.Value<int>()));
				}
			}
			JArray jArray2 = new JArray();
			int num = 0;
			foreach (ElementId item3 in list)
			{
				if (!(document_0.GetElement(item3) is Viewport viewport) || !(document_0.GetElement(viewport.ViewId) is View view))
				{
					continue;
				}
				double num2 = ((view.Scale <= 0) ? 1 : view.Scale);
				Outline labelOutline;
				try
				{
					labelOutline = viewport.GetLabelOutline();
				}
				catch
				{
					continue;
				}
				if (labelOutline == null)
				{
					continue;
				}
				double double_ = (labelOutline.MinimumPoint.X + labelOutline.MaximumPoint.X) / 2.0;
				double num3 = McpUnitHelper.NaILKiM0nmS(labelOutline.MaximumPoint.X - labelOutline.MinimumPoint.X);
				ElementId viewTemplateId = ElementId.InvalidElementId;
				bool flag2 = false;
				try
				{
					if (view.ViewTemplateId != ElementId.InvalidElementId)
					{
						viewTemplateId = view.ViewTemplateId;
						view.ViewTemplateId = ElementId.InvalidElementId;
						flag2 = true;
					}
				}
				catch
				{
				}
				bool areAnnotationCategoriesHidden = false;
				bool flag3 = false;
				try
				{
					if (!(areAnnotationCategoriesHidden = view.AreAnnotationCategoriesHidden))
					{
						view.AreAnnotationCategoriesHidden = true;
						document_0.Regenerate();
						flag3 = true;
					}
				}
				catch
				{
				}
				double num4 = 0.0;
				bool flag4 = false;
				try
				{
					num4 = viewport.LabelLineLength;
				}
				catch
				{
				}
				if (!(num4 <= 1E-09))
				{
					try
					{
						viewport.LabelLineLength = 0.0;
						document_0.Regenerate();
						flag4 = true;
					}
					catch
					{
					}
				}
				Outline outline;
				try
				{
					outline = viewport.GetLabelOutline();
				}
				catch
				{
					outline = labelOutline;
				}
				if (outline == null)
				{
					outline = labelOutline;
				}
				double num5 = (outline.MinimumPoint.X + outline.MaximumPoint.X) / 2.0;
				double num6 = McpUnitHelper.NaILKiM0nmS(outline.MaximumPoint.X - outline.MinimumPoint.X);
				Outline boxOutline = viewport.GetBoxOutline();
				double num7 = 0.0;
				BoundingBoxXYZ cropBox = view.CropBox;
				if (cropBox != null)
				{
					num7 = (cropBox.Min.X + cropBox.Max.X) / 2.0;
				}
				double num8 = viewport.GetBoxCenter().X - num7 / num2;
				double num9 = num8;
				double num10 = num9;
				bool flag5;
				if (flag5 = OEeLp7q5Ioo(view, out var double_2))
				{
					num10 = num8 + double_2 / num2;
				}
				double num11 = num9;
				bool flag6;
				if (flag6 = v2xLp1LLsmU(document_0, view, out var double_3))
				{
					num11 = num8 + double_3 / num2;
				}
				double num12 = num9;
				bool flag7;
				if (flag7 = aBnLpO5pPfK(document_0, view, out var double_4))
				{
					num12 = num8 + double_4 / num2;
				}
				double num13 = num9;
				string text2 = "section_origin";
				if ((text == "crop") & flag5)
				{
					num13 = num10;
					text2 = "crop";
				}
				else if (!((text == "beam") & flag7))
				{
					if ((text == "beam_bbox") & flag6)
					{
						num13 = num11;
						text2 = "beam_bbox";
					}
				}
				else
				{
					num13 = num12;
					text2 = "beam";
				}
				double num14 = num13 - num5;
				if (!flag)
				{
					XYZ labelOffset = viewport.LabelOffset;
					viewport.LabelOffset = new XYZ(labelOffset.X + num14, labelOffset.Y, 0.0);
				}
				if (flag4)
				{
					try
					{
						viewport.LabelLineLength = num4;
					}
					catch
					{
					}
				}
				if (flag3)
				{
					try
					{
						view.AreAnnotationCategoriesHidden = areAnnotationCategoriesHidden;
					}
					catch
					{
					}
				}
				if (flag2)
				{
					try
					{
						view.ViewTemplateId = viewTemplateId;
					}
					catch
					{
					}
				}
				try
				{
					document_0.Regenerate();
				}
				catch
				{
				}
				num++;
				JObject item = new JObject
				{
					["viewportId"] = viewport.Id.bqynAg4Pog4(),
					["view"] = view.Name,
					["mode"] = text2,
					["shiftX_mm"] = McpUnitHelper.NaILKiM0nmS(num14),
					["textWidth_mm"] = num6,
					["fullWidth_mm"] = num3,
					["lineLength_mm"] = McpUnitHelper.NaILKiM0nmS(num4),
					["textCenterX_mm"] = McpUnitHelper.NaILKiM0nmS(num5),
					["fullCenterX_mm"] = McpUnitHelper.NaILKiM0nmS(double_),
					["sectionOriginX_mm"] = McpUnitHelper.NaILKiM0nmS(num9),
					["cropCenterX_mm"] = McpUnitHelper.NaILKiM0nmS(num10),
					["beamAxisX_mm"] = ((!flag7) ? null : ((JToken)McpUnitHelper.NaILKiM0nmS(num12))),
					["beamBboxX_mm"] = (flag6 ? ((JToken)McpUnitHelper.NaILKiM0nmS(num11)) : null),
					["boxMinX_mm"] = McpUnitHelper.NaILKiM0nmS(boxOutline.MinimumPoint.X),
					["boxMaxX_mm"] = McpUnitHelper.NaILKiM0nmS(boxOutline.MaximumPoint.X)
				};
				jArray2.Add(item);
			}
			mcpToolResult_0.Data["processed"] = jArray2;
			mcpToolResult_0.Data["count"] = num;
			mcpToolResult_0.Data["inspect"] = flag;
			mcpToolResult_0.Success = num > 0;
			if (num == 0)
			{
				mcpToolResult_0.Error = "Khong co Viewport hop le. Hay chon Viewport (co tieu de) tren Sheet roi chay lai.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi can giua tieu de: " + ex.Message;
		}
	}

	private static bool v2xLp1LLsmU(Document document_0, object object_1, out double double_0)
	{
		double_0 = 0.0;
		try
		{
			Transform inverse = ((View)object_1).CropBox.Transform.Inverse;
			HashSet<int> hashSet = new HashSet<int> { -2001320, -2001330, -2001300 };
			double num = double.MaxValue;
			double num2 = double.MinValue;
			bool flag = false;
			foreach (Element item in new FilteredElementCollector(document_0, ((Element)object_1).Id).WhereElementIsNotElementType())
			{
				if (item.Category == null || !hashSet.Contains(item.Category.Id.bqynAg4Pog4()))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)object_1);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				for (int i = 0; i < 2; i++)
				{
					for (int j = 0; j < 2; j++)
					{
						for (int k = 0; k < 2; k++)
						{
							XYZ xYZ = new XYZ((i != 0) ? boundingBoxXYZ.Max.X : boundingBoxXYZ.Min.X, (j != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y, (k == 0) ? boundingBoxXYZ.Min.Z : boundingBoxXYZ.Max.Z);
							XYZ point = ((boundingBoxXYZ.Transform == null) ? xYZ : boundingBoxXYZ.Transform.OfPoint(xYZ));
							double x = inverse.OfPoint(point).X;
							if (!(x >= num))
							{
								num = x;
							}
							if (!(x <= num2))
							{
								num2 = x;
							}
							flag = true;
						}
					}
				}
			}
			if (flag)
			{
				double_0 = (num + num2) / 2.0;
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool OEeLp7q5Ioo(View view_0, out double double_0)
	{
		double_0 = 0.0;
		try
		{
			if (view_0.CropBoxActive)
			{
				IList<CurveLoop> list = view_0.GetCropRegionShapeManager()?.GetCropShape();
				if (list != null && list.Count > 0)
				{
					Transform inverse = view_0.CropBox.Transform.Inverse;
					double num = double.MaxValue;
					double num2 = double.MinValue;
					foreach (CurveLoop item in list)
					{
						foreach (Curve item2 in item)
						{
							for (int i = 0; i < 2; i++)
							{
								double x = inverse.OfPoint(item2.GetEndPoint(i)).X;
								if (!(x >= num))
								{
									num = x;
								}
								if (!(x <= num2))
								{
									num2 = x;
								}
							}
						}
					}
					if (num <= num2)
					{
						double_0 = (num + num2) / 2.0;
						return true;
					}
				}
			}
			BoundingBoxXYZ cropBox = view_0.CropBox;
			if (cropBox != null)
			{
				double_0 = (cropBox.Min.X + cropBox.Max.X) / 2.0;
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool aBnLpO5pPfK(Document document_0, object object_1, out double double_0)
	{
		double_0 = 0.0;
		try
		{
			Transform inverse = ((View)object_1).CropBox.Transform.Inverse;
			HashSet<int> hashSet = new HashSet<int> { -2001320, -2001330, -2001300 };
			Element element = null;
			double num = -1.0;
			foreach (Element item in new FilteredElementCollector(document_0, ((Element)object_1).Id).WhereElementIsNotElementType())
			{
				if (item.Category == null || !hashSet.Contains(item.Category.Id.bqynAg4Pog4()))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)object_1);
				if (boundingBoxXYZ != null)
				{
					double num2 = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X + (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) + (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z);
					if (num2 > num)
					{
						num = num2;
						element = item;
					}
				}
			}
			if (element == null)
			{
				return false;
			}
			XYZ xYZ = null;
			Location location = element.Location;
			if (!(location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
			{
				if (location is LocationPoint locationPoint)
				{
					xYZ = locationPoint.Point;
				}
			}
			else
			{
				xYZ = locationCurve.Curve.Evaluate(0.5, normalized: true);
			}
			if (xYZ == null)
			{
				return false;
			}
			double_0 = inverse.OfPoint(xYZ).X;
			return true;
		}
		catch
		{
		}
		return false;
	}

	[McpToolAttribute("revit_set_view_annotation_crop", "Bat Annotation Crop va dat 4 le (mm tren giay, mac dinh 3) cho View de khung Viewport co sat Crop that, tieu de view nam sat duoi view. Nhan sheet_id (tat ca viewport tren sheet), viewport_ids hoac view_ids. Tuy chon label_offset_x_mm/label_offset_y_mm de dich tieu de (Viewport.LabelOffset).", "{\"type\":\"object\",\"properties\":{\"sheet_id\":{\"type\":\"integer\"},\"viewport_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"view_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"offset_mm\":{\"type\":\"number\",\"description\":\"Le annotation crop tren giay (mm), mac dinh 3\"},\"annotation_crop\":{\"type\":\"boolean\",\"description\":\"Bat/tat annotation crop, mac dinh true\"},\"label_offset_x_mm\":{\"type\":\"number\"},\"label_offset_y_mm\":{\"type\":\"number\"}}}", RequiresTransaction = true)]
	public static void EFxLpqkfDik(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			object_1 = object_1 ?? new JObject();
			double num = ((JToken)object_1).Value<double?>((object)"offset_mm") ?? 3.0;
			if (!(num >= 0.0))
			{
				num = 0.0;
			}
			bool flag = ((JToken)object_1).Value<bool?>((object)"annotation_crop") ?? true;
			double? num2 = ((JToken)object_1).Value<double?>((object)"label_offset_x_mm");
			double? num3 = ((JToken)object_1).Value<double?>((object)"label_offset_y_mm");
			List<KeyValuePair<View, Viewport>> ICsP6auFqT4 = new List<KeyValuePair<View, Viewport>>();
			HashSet<long> ljBP6gO1cbl = new HashSet<long>();
			long valueOrDefault = ((JToken)object_1).Value<long?>((object)"sheet_id").GetValueOrDefault();
			if (valueOrDefault > 0L)
			{
				if (!(document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(valueOrDefault)) is ViewSheet viewSheet))
				{
					mcpToolResult_0.Error = "Khong tim thay Sheet id=" + valueOrDefault;
					return;
				}
				foreach (ElementId allViewport in viewSheet.GetAllViewports())
				{
					KJnLp4fIBHg(document_0.GetElement(allViewport) as Viewport);
				}
			}
			if (((JObject)object_1)["viewport_ids"] is JArray jArray)
			{
				foreach (JToken item in jArray)
				{
					KJnLp4fIBHg(document_0.GetElement(ElementIdCompat.pgWnAK5KghJ((long)item)) as Viewport);
				}
			}
			if (((JObject)object_1)["view_ids"] is JArray jArray2)
			{
				Dictionary<long, Viewport> dictionary = new Dictionary<long, Viewport>();
				foreach (Viewport item2 in new FilteredElementCollector(document_0).OfClass(typeof(Viewport)).Cast<Viewport>())
				{
					dictionary[item2.ViewId.bqynAg4Pog4()] = item2;
				}
				foreach (JToken item3 in jArray2)
				{
					if (document_0.GetElement(ElementIdCompat.pgWnAK5KghJ((long)item3)) is View view && ljBP6gO1cbl.Add(view.Id.bqynAg4Pog4()))
					{
						dictionary.TryGetValue(view.Id.bqynAg4Pog4(), out var value);
						ICsP6auFqT4.Add(new KeyValuePair<View, Viewport>(view, value));
					}
				}
			}
			if (ICsP6auFqT4.Count == 0)
			{
				mcpToolResult_0.Error = "Can truyen sheet_id, viewport_ids hoac view_ids hop le.";
				return;
			}
			Dictionary<long, JObject> dictionary2 = new Dictionary<long, JObject>();
			foreach (KeyValuePair<View, Viewport> item4 in ICsP6auFqT4)
			{
				if (item4.Value != null)
				{
					dictionary2[item4.Value.Id.bqynAg4Pog4()] = PMuLpaorNfW(item4.Value);
				}
			}
			double num4 = num / 304.8;
			JArray jArray3 = new JArray();
			JArray jArray4 = new JArray();
			foreach (KeyValuePair<View, Viewport> item5 in ICsP6auFqT4)
			{
				View key = item5.Key;
				Viewport value2 = item5.Value;
				JObject jObject = new JObject
				{
					["view_id"] = key.Id.bqynAg4Pog4(),
					["view"] = key.Name
				};
				if (key.IsTemplate || key is ViewSheet || key is ViewSchedule || key.ViewType == ViewType.Legend || key.ViewType == ViewType.DraftingView)
				{
					jObject["reason"] = "Loai view khong co Crop (" + key.ViewType.ToString() + ")";
					jArray4.Add(jObject);
					continue;
				}
				JArray jArray5 = new JArray();
				try
				{
					if (!key.CropBoxActive)
					{
						key.CropBoxActive = true;
					}
				}
				catch (Exception ex)
				{
					jArray5.Add("CropBoxActive: " + ex.Message);
				}
				try
				{
					Parameter parameter = ((Element)key).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
					if (parameter == null || parameter.IsReadOnly)
					{
						jArray5.Add("Annotation Crop read-only (co the do View Template)");
					}
					else
					{
						parameter.Set(flag ? 1 : 0);
					}
				}
				catch (Exception ex2)
				{
					jArray5.Add("AnnotationCrop: " + ex2.Message);
				}
				if (flag)
				{
					try
					{
						ViewCropRegionShapeManager cropRegionShapeManager = key.GetCropRegionShapeManager();
						if (cropRegionShapeManager == null || !cropRegionShapeManager.CanHaveAnnotationCrop)
						{
							jArray5.Add("View khong ho tro Annotation Crop");
						}
						else
						{
							try
							{
								cropRegionShapeManager.LeftAnnotationCropOffset = num4;
							}
							catch (Exception ex3)
							{
								jArray5.Add("Left: " + ex3.Message);
							}
							try
							{
								cropRegionShapeManager.RightAnnotationCropOffset = num4;
							}
							catch (Exception ex4)
							{
								jArray5.Add("Right: " + ex4.Message);
							}
							try
							{
								cropRegionShapeManager.TopAnnotationCropOffset = num4;
							}
							catch (Exception ex5)
							{
								jArray5.Add("Top: " + ex5.Message);
							}
							try
							{
								cropRegionShapeManager.BottomAnnotationCropOffset = num4;
							}
							catch (Exception ex6)
							{
								jArray5.Add("Bottom: " + ex6.Message);
							}
							jObject["applied_offset_mm"] = new JObject
							{
								["left"] = Math.Round(cropRegionShapeManager.LeftAnnotationCropOffset * 304.8, 2),
								["right"] = Math.Round(cropRegionShapeManager.RightAnnotationCropOffset * 304.8, 2),
								["top"] = Math.Round(cropRegionShapeManager.TopAnnotationCropOffset * 304.8, 2),
								["bottom"] = Math.Round(cropRegionShapeManager.BottomAnnotationCropOffset * 304.8, 2)
							};
						}
					}
					catch (Exception ex7)
					{
						jArray5.Add("CropShapeManager: " + ex7.Message);
					}
				}
				if (value2 != null && (num2.HasValue || num3.HasValue))
				{
					try
					{
						XYZ labelOffset = value2.LabelOffset;
						double x = (num2.HasValue ? (num2.Value / 304.8) : labelOffset.X);
						double y = (num3.HasValue ? (num3.Value / 304.8) : labelOffset.Y);
						value2.LabelOffset = new XYZ(x, y, 0.0);
					}
					catch (Exception ex8)
					{
						jArray5.Add("LabelOffset: " + ex8.Message);
					}
				}
				if (value2 != null)
				{
					jObject["viewport_id"] = value2.Id.bqynAg4Pog4();
				}
				if (jArray5.Count > 0)
				{
					jObject["notes"] = jArray5;
				}
				jArray3.Add(jObject);
			}
			document_0.Regenerate();
			foreach (JObject item6 in jArray3)
			{
				if (item6["viewport_id"] == null)
				{
					continue;
				}
				long num5 = item6.Value<long>("viewport_id");
				if (document_0.GetElement(ElementIdCompat.pgWnAK5KghJ(num5)) is Viewport viewport)
				{
					if (dictionary2.TryGetValue(num5, out var value3))
					{
						item6["outline_before_mm"] = value3;
					}
					item6["outline_after_mm"] = PMuLpaorNfW(viewport);
					try
					{
						XYZ labelOffset2 = viewport.LabelOffset;
						item6["label_offset_mm"] = new JObject
						{
							["x"] = Math.Round(labelOffset2.X * 304.8, 2),
							["y"] = Math.Round(labelOffset2.Y * 304.8, 2)
						};
					}
					catch
					{
					}
				}
			}
			mcpToolResult_0.Data["processed"] = jArray3;
			mcpToolResult_0.Data["skipped"] = jArray4;
			mcpToolResult_0.Data["count"] = jArray3.Count;
			mcpToolResult_0.Data["message"] = "Da cap nhat Annotation Crop cho " + jArray3.Count + " view, bo qua " + jArray4.Count + ".";
			mcpToolResult_0.Success = jArray3.Count > 0;
			if (!mcpToolResult_0.Success)
			{
				mcpToolResult_0.Error = "Khong co view nao hop le de cap nhat.";
			}
			void KJnLp4fIBHg(Viewport viewport_0)
			{
				if (viewport_0 != null && document_0.GetElement(viewport_0.ViewId) is View view2 && ljBP6gO1cbl.Add(view2.Id.bqynAg4Pog4()))
				{
					ICsP6auFqT4.Add(new KeyValuePair<View, Viewport>(view2, viewport_0));
				}
			}
		}
		catch (Exception ex9)
		{
			mcpToolResult_0.Error = "Loi khi dat Annotation Crop: " + ex9.Message;
		}
	}

	private static JObject PMuLpaorNfW(Viewport viewport_0)
	{
		try
		{
			Outline boxOutline = viewport_0.GetBoxOutline();
			double num = boxOutline.MinimumPoint.X * 304.8;
			double num2 = boxOutline.MinimumPoint.Y * 304.8;
			double num3 = boxOutline.MaximumPoint.X * 304.8;
			double num4 = boxOutline.MaximumPoint.Y * 304.8;
			return new JObject
			{
				["min_x"] = Math.Round(num, 1),
				["min_y"] = Math.Round(num2, 1),
				["max_x"] = Math.Round(num3, 1),
				["max_y"] = Math.Round(num4, 1),
				["width"] = Math.Round(num3 - num, 1),
				["height"] = Math.Round(num4 - num2, 1)
			};
		}
		catch
		{
			return new JObject();
		}
	}

	[McpToolAttribute("revit_open_and_tile_views", "Mo nhieu View (2D/3D/Section/Elevation) cung luc tren man hinh Revit, ZoomToFit va tu dong chia o cua so (Tile Views - WT) de quan sat doi quan AI Agent chay song song.", "{\"type\":\"object\",\"properties\":{\"view_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ID cac View can mo va chia man hinh\"},\"include_3d\":{\"type\":\"boolean\",\"description\":\"Tu dong mo kem View 3D mac dinh (mac dinh true)\"},\"close_other_views\":{\"type\":\"boolean\",\"description\":\"Dong cac UIView khac khong nam trong danh sach (mac dinh false)\"},\"tile_windows\":{\"type\":\"boolean\",\"description\":\"Tu dong goi lenh Tile Views WT (mac dinh true)\"},\"show_agent_hud\":{\"type\":\"boolean\",\"description\":\"Bat bang dieu khien AI Agent Swarm HUD (mac dinh true)\"}}}", RequiresTransaction = false)]
	public static void qQ7LpKEMfy5(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
			if (uIDocument == null || document_0 == null)
			{
				mcpToolResult_0.Error = "Khong tim thay ActiveUIDocument.";
				return;
			}
			bool? flag;
			if (jobject_0 == null)
			{
				flag = null;
			}
			else
			{
				JToken? jToken = jobject_0["include_3d"];
				flag = ((jToken != null) ? new bool?(jToken.Value<bool>()) : ((bool?)null));
			}
			bool flag2 = flag ?? true;
			bool? flag3;
			if (jobject_0 != null)
			{
				JToken? jToken2 = jobject_0["close_other_views"];
				flag3 = ((jToken2 == null) ? ((bool?)null) : new bool?(jToken2.Value<bool>()));
			}
			else
			{
				flag3 = null;
			}
			bool? flag4 = flag3;
			bool valueOrDefault = flag4 == true;
			bool? flag5;
			if (jobject_0 == null)
			{
				flag5 = null;
			}
			else
			{
				JToken? jToken3 = jobject_0["tile_windows"];
				flag5 = ((jToken3 == null) ? ((bool?)null) : new bool?(jToken3.Value<bool>()));
			}
			bool flag6 = flag5 ?? true;
			bool? flag7;
			if (jobject_0 == null)
			{
				flag7 = null;
			}
			else
			{
				JToken? jToken4 = jobject_0["show_agent_hud"];
				flag7 = ((jToken4 != null) ? new bool?(jToken4.Value<bool>()) : ((bool?)null));
			}
			bool flag8 = flag7 ?? true;
			List<View> list = new List<View>();
			HashSet<int> hashSet = new HashSet<int>();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0["view_ids"];
				if (obj != null)
				{
					goto IL_0177;
				}
			}
			else
			{
				obj = null;
			}
			obj = jobject_0?["viewIds"];
			goto IL_0177;
			IL_0177:
			if (obj is JArray jArray)
			{
				foreach (JToken item in jArray)
				{
					if (item != null && item.Type != JTokenType.Null)
					{
						int int_ = item.Value<int>();
						if (document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) is View { IsTemplate: false } view && hashSet.Add(view.Id.bqynAg4Pog4()))
						{
							list.Add(view);
						}
					}
				}
			}
			if (flag2)
			{
				List<View3D> source = (from View3D v in new FilteredElementCollector(document_0).OfClass(typeof(View3D))
					where !v.IsTemplate
					select v).ToList();
				View3D view3D = source.FirstOrDefault((View3D v) => string.Equals(v.Name, "{3D}", StringComparison.OrdinalIgnoreCase)) ?? source.FirstOrDefault();
				if (view3D != null && hashSet.Add(view3D.Id.bqynAg4Pog4()))
				{
					list.Add(view3D);
				}
			}
			if (list.Count == 0 && document_0.ActiveView != null && !document_0.ActiveView.IsTemplate)
			{
				list.Add(document_0.ActiveView);
				hashSet.Add(document_0.ActiveView.Id.bqynAg4Pog4());
			}
			JArray jArray2 = new JArray();
			foreach (View item2 in list)
			{
				try
				{
					uIDocument.ActiveView = item2;
					jArray2.Add(new JObject
					{
						["id"] = item2.Id.bqynAg4Pog4(),
						["name"] = item2.Name,
						["type"] = item2.ViewType.ToString()
					});
				}
				catch
				{
				}
			}
			IList<UIView> openUIViews = uIDocument.GetOpenUIViews();
			if (valueOrDefault && openUIViews != null && openUIViews.Count > 1)
			{
				int num = openUIViews.Count;
				foreach (UIView item3 in openUIViews.ToList())
				{
					if (num <= 1)
					{
						break;
					}
					if (!hashSet.Contains(item3.ViewId.bqynAg4Pog4()))
					{
						try
						{
							item3.Close();
							num--;
						}
						catch
						{
						}
					}
				}
				openUIViews = uIDocument.GetOpenUIViews();
			}
			if (openUIViews != null)
			{
				foreach (UIView item4 in openUIViews)
				{
					try
					{
						item4.ZoomToFit();
					}
					catch
					{
					}
				}
			}
			bool flag9 = false;
			if (flag6)
			{
				try
				{
					RevitCommandId revitCommandId = RevitCommandId.LookupPostableCommandId(PostableCommand.TileViews);
					if (revitCommandId != null && uiapplication_0.CanPostCommand(revitCommandId))
					{
						uiapplication_0.PostCommand(revitCommandId);
						flag9 = true;
					}
				}
				catch
				{
				}
			}
			if (flag8)
			{
				AgentSwarmHudWindow.R93Lo3WGZ5s(bool_1: true);
			}
			mcpToolResult_0.Data["opened_views"] = jArray2;
			mcpToolResult_0.Data["open_uiview_count"] = openUIViews?.Count ?? 0;
			mcpToolResult_0.Data["tiled"] = flag9;
			mcpToolResult_0.Data["hud_visible"] = flag8;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi mo va chia cua so View: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_agent_overlay_control", "Dieu khien bang hien thi truc quan AI Agent Swarm HUD tren man hinh Revit (show, hide, clear, report).", "{\"type\":\"object\",\"properties\":{\"action\":{\"type\":\"string\",\"enum\":[\"show\",\"hide\",\"clear\",\"report\"],\"description\":\"Hanh dong dieu khien HUD\"},\"agent_id\":{\"type\":\"string\"},\"agent_label\":{\"type\":\"string\"},\"tool_name\":{\"type\":\"string\"},\"status\":{\"type\":\"string\"}},\"required\":[\"action\"]}", RequiresTransaction = false)]
	public static void uxpLpEsKmAU(JObject jobject_0, object object_1, object object_2, McpToolResult mcpToolResult_0)
	{
		try
		{
			object obj;
			if (jobject_0 != null)
			{
				JToken? jToken = jobject_0["action"];
				if (jToken == null)
				{
					obj = null;
				}
				else
				{
					obj = jToken.Value<string>();
					if (obj != null)
					{
						goto IL_0022;
					}
				}
			}
			else
			{
				obj = null;
			}
			obj = "show";
			goto IL_0022;
			IL_0022:
			string text = ((string)obj).Trim().ToLowerInvariant();
			object obj2;
			string string_;
			object obj3;
			object obj4;
			string string_2;
			string text2;
			string string_3;
			object obj5;
			switch (text)
			{
			default:
				mcpToolResult_0.Error = "Action khong hop le. Chi ho tro: show, hide, clear, report.";
				return;
			case "report":
				if (jobject_0 == null)
				{
					obj2 = null;
				}
				else
				{
					JToken? jToken2 = jobject_0["agent_id"];
					if (jToken2 != null)
					{
						obj2 = jToken2.Value<string>();
						if (obj2 != null)
						{
							goto IL_0167;
						}
					}
					else
					{
						obj2 = null;
					}
				}
				if (jobject_0 != null)
				{
					JToken? jToken3 = jobject_0["agentId"];
					if (jToken3 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = jToken3.Value<string>();
						if (obj2 != null)
						{
							goto IL_0167;
						}
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "default";
				goto IL_0167;
			case "hide":
				AgentSwarmHudWindow.R93Lo3WGZ5s(bool_1: false);
				mcpToolResult_0.Data["message"] = "Da an AI Agent Swarm HUD.";
				break;
			case "clear":
				AgentSwarmHudWindow.eQrLoZetMPQ();
				mcpToolResult_0.Data["message"] = "Da xoa danh sach Agent tren HUD.";
				break;
			case "show":
				{
					AgentSwarmHudWindow.R93Lo3WGZ5s(bool_1: true);
					mcpToolResult_0.Data["message"] = "Da bat AI Agent Swarm HUD.";
					break;
				}
				IL_00c8:
				string_ = (string)obj3;
				if (jobject_0 == null)
				{
					obj4 = null;
				}
				else
				{
					JToken? jToken4 = jobject_0["status"];
					if (jToken4 != null)
					{
						obj4 = jToken4.Value<string>();
						if (obj4 != null)
						{
							goto IL_00d4;
						}
					}
					else
					{
						obj4 = null;
					}
				}
				obj4 = "WORKING";
				goto IL_00d4;
				IL_00d4:
				string_2 = (string)obj4;
				AgentSwarmHudWindow.R93Lo3WGZ5s(bool_1: true);
				AgentSwarmHudWindow.jbQLoTyT5RJ(text2, string_3, string_, string_2);
				mcpToolResult_0.Data["message"] = "Da cap nhat trang thai Agent tren HUD.";
				break;
				IL_0167:
				text2 = (string)obj2;
				if (jobject_0 != null)
				{
					JToken? jToken5 = jobject_0["agent_label"];
					if (jToken5 == null)
					{
						obj5 = null;
					}
					else
					{
						obj5 = jToken5.Value<string>();
						if (obj5 != null)
						{
							goto IL_009e;
						}
					}
				}
				else
				{
					obj5 = null;
				}
				if (jobject_0 != null)
				{
					JToken? jToken6 = jobject_0["agentLabel"];
					if (jToken6 == null)
					{
						obj5 = null;
					}
					else
					{
						obj5 = jToken6.Value<string>();
						if (obj5 != null)
						{
							goto IL_009e;
						}
					}
				}
				else
				{
					obj5 = null;
				}
				obj5 = text2;
				goto IL_009e;
				IL_009e:
				string_3 = (string)obj5;
				if (jobject_0 == null)
				{
					obj3 = null;
				}
				else
				{
					JToken? jToken7 = jobject_0["tool_name"];
					if (jToken7 == null)
					{
						obj3 = null;
					}
					else
					{
						obj3 = jToken7.Value<string>();
						if (obj3 != null)
						{
							goto IL_00c8;
						}
					}
				}
				if (jobject_0 != null)
				{
					JToken? jToken8 = jobject_0["action_name"];
					if (jToken8 == null)
					{
						obj3 = null;
					}
					else
					{
						obj3 = jToken8.Value<string>();
						if (obj3 != null)
						{
							goto IL_00c8;
						}
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "manual_report";
				goto IL_00c8;
			}
			mcpToolResult_0.Data["action"] = text;
			mcpToolResult_0.Data["hud_enabled"] = AgentSwarmHudWindow.IsOverlayEnabled;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi dieu khien Agent Overlay HUD: " + ex.Message;
		}
	}

	internal static bool qtyVpowq5ZckHqr1Qw3o()
	{
		return SSonygwq8yKVV7WEadCc == null;
	}
}

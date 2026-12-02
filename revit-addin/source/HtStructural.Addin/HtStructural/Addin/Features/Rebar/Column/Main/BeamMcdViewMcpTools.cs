using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;

public class BeamMcdViewMcpTools
{
	private static object M2qsWowgVmt70Vjk7ndc;

	[McpToolAttribute("revit_create_beam_mcd_views", "Tao view mat cat doc dam (MCD) theo thuat toan gom nhom dong truc cua tool MCD, phan biet phuong X/Y, dat ten theo quy tac CHI TIET DAM {Mark}", "{\"type\":\"object\",\"properties\":{\"beam_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"ID dam chi dinh, bo trong de dung dam dang chon hoac toan bo dam\"},\"level_name\":{\"type\":\"string\"},\"direction\":{\"type\":\"string\",\"description\":\"X, Y hoac both (mac dinh both)\"},\"group_coaxial\":{\"type\":\"boolean\",\"description\":\"Gom dam dong truc (mac dinh true)\"},\"naming_rule\":{\"type\":\"string\"},\"scale_mcd\":{\"type\":\"integer\"},\"offset_top_mm\":{\"type\":\"number\"},\"offset_bottom_mm\":{\"type\":\"number\"},\"offset_side_mm\":{\"type\":\"number\"},\"view_type_x\":{\"type\":\"string\"},\"view_type_y\":{\"type\":\"string\"}}}", RequiresTransaction = true)]
	public static void Ro9LzJxuEjf(JToken jtoken_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (document_0 == null)
			{
				throw new InvalidOperationException("Khong co tai lieu Revit nao dang mo.");
			}
			if (jtoken_0 == null)
			{
				jtoken_0 = new JObject();
			}
			string text = (jtoken_0.Value<string>("direction") ?? "both").Trim().ToLowerInvariant();
			bool VbcPrgkq6wk = text.Contains("both") || text == "x";
			bool eCvPraJlpiX = text.Contains("both") || text == "y";
			if (!VbcPrgkq6wk && !eCvPraJlpiX)
			{
				VbcPrgkq6wk = true;
				eCvPraJlpiX = true;
			}
			string string_ = jtoken_0.Value<string>("level_name");
			bool bool_ = jtoken_0.Value<bool?>("group_coaxial") ?? true;
			List<FamilyInstance> list = zuLLzvIi803(document_0, uiapplication_0, (JObject)jtoken_0, string_);
			if (list.Count == 0)
			{
				throw new InvalidOperationException("Khong tim thay dam nao phu hop.");
			}
			List<CachedBeamInfo> list2 = new List<CachedBeamInfo>();
			foreach (FamilyInstance item in list)
			{
				try
				{
					list2.Add(BeamSectionHelper.QWgUS9vYtqO(document_0, item));
				}
				catch
				{
				}
			}
			list2 = list2.Where((CachedBeamInfo c) => (VbcPrgkq6wk & eCvPraJlpiX) || geSLzDWGMKy(c, VbcPrgkq6wk)).ToList();
			if (list2.Count != 0)
			{
				List<List<CachedBeamInfo>> list3 = BeamSectionHelper.dWOUSmSuvPp(list2, bool_);
				List<ViewFamilyType> list4 = (from ViewFamilyType x in new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType))
					where x.ViewFamily == ViewFamily.Section
					orderby x.Name
					select x).ToList();
				if (list4.Count != 0)
				{
					BeamShopViewOptions iqbqu5UyqBgfZyrupEeg_ = new BeamShopViewOptions
					{
						McdOffsetTop = (jtoken_0.Value<double?>("offset_top_mm") ?? 200.0),
						McdOffsetBottom = (jtoken_0.Value<double?>("offset_bottom_mm") ?? 200.0),
						McdOffsetSide = (jtoken_0.Value<double?>("offset_side_mm") ?? 200.0),
						ScaleMCD = (jtoken_0.Value<int?>("scale_mcd") ?? 50),
						NamingRule = (jtoken_0.Value<string>("naming_rule") ?? "CHI TIẾT DẦM {Mark}"),
						SelectedViewTypeX = b9XLzbkbys1(list4, jtoken_0.Value<string>("view_type_x")),
						SelectedViewTypeY = b9XLzbkbys1(list4, jtoken_0.Value<string>("view_type_y"))
					};
					JArray jArray = new JArray();
					foreach (List<CachedBeamInfo> item2 in list3)
					{
						if (item2 == null || item2.Count == 0)
						{
							continue;
						}
						ElementId elementId = BeamSectionHelper.JKLUS3CRSSJ(document_0, item2.Select((CachedBeamInfo c) => c.Id).ToList(), iqbqu5UyqBgfZyrupEeg_);
						if (elementId != null && elementId != ElementId.InvalidElementId)
						{
							View view = document_0.GetElement(elementId) as View;
							jArray.Add(new JObject
							{
								["id"] = elementId.bqynAg4Pog4(),
								["name"] = ((view != null) ? view.Name : string.Empty),
								["marks"] = string.Join(", ", from m in (from c in item2
										select c.DoorNumber into m
										where !string.IsNullOrEmpty(m)
										select m).Distinct()
									orderby m
									select m)
							});
						}
					}
					mcpToolResult_0.Data["views"] = jArray;
					mcpToolResult_0.Data["group_count"] = list3.Count;
					mcpToolResult_0.Data["message"] = "Da tao " + jArray.Count + " view MCD tu " + list3.Count + " nhom dam (" + list2.Count + " dam).";
					mcpToolResult_0.Success = true;
					return;
				}
				throw new InvalidOperationException("Khong tim thay ViewFamilyType Section.");
			}
			throw new InvalidOperationException("Khong co dam nao thuoc phuong yeu cau.");
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao view MCD dam: " + ex.Message;
		}
	}

	private static bool geSLzDWGMKy(CachedBeamInfo cachedBeamInfo_0, bool bool_0)
	{
		if (bool_0)
		{
			if (cachedBeamInfo_0.Direction == BeamDirection.X)
			{
				return true;
			}
			if (cachedBeamInfo_0.Direction != BeamDirection.Other)
			{
				return false;
			}
			return cachedBeamInfo_0.IsXDirection;
		}
		if (cachedBeamInfo_0.Direction != BeamDirection.Y)
		{
			if (cachedBeamInfo_0.Direction != BeamDirection.Other)
			{
				return false;
			}
			return !cachedBeamInfo_0.IsXDirection;
		}
		return true;
	}

	private static ViewFamilyType b9XLzbkbys1(List<ViewFamilyType> list_0, string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			ViewFamilyType viewFamilyType = list_0.FirstOrDefault((ViewFamilyType x) => x.Name.Equals(string_0.Trim(), StringComparison.OrdinalIgnoreCase));
			if (viewFamilyType != null)
			{
				return viewFamilyType;
			}
		}
		return list_0.FirstOrDefault();
	}

	private static List<FamilyInstance> zuLLzvIi803(Document document_0, UIApplication uiapplication_0, JObject jobject_0, string string_0)
	{
		if (!(jobject_0["beam_ids"] is JArray { Count: >0 } jArray))
		{
			ICollection<ElementId> collection = uiapplication_0?.ActiveUIDocument?.Selection?.GetElementIds();
			if (collection != null && collection.Count > 0)
			{
				List<FamilyInstance> list = new List<FamilyInstance>();
				foreach (ElementId item in collection)
				{
					FamilyInstance familyInstance = document_0.GetElement(item) as FamilyInstance;
					if (IsBeam(familyInstance))
					{
						list.Add(familyInstance);
					}
				}
				if (list.Count > 0)
				{
					return d6pLzBI0U4m(document_0, list, string_0);
				}
			}
			List<FamilyInstance> list_ = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
				.ToList();
			return d6pLzBI0U4m(document_0, list_, string_0);
		}
		List<FamilyInstance> list2 = new List<FamilyInstance>();
		foreach (JToken item2 in jArray)
		{
			try
			{
				FamilyInstance familyInstance2 = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(item2.Value<int>())) as FamilyInstance;
				if (IsBeam(familyInstance2))
				{
					list2.Add(familyInstance2);
				}
			}
			catch
			{
			}
		}
		return d6pLzBI0U4m(document_0, list2, string_0);
	}

	private static bool IsBeam(object fi)
	{
		if (fi == null || ((Element)fi).Category == null)
		{
			return false;
		}
		try
		{
			ElementId elementId_ = new ElementId(BuiltInCategory.OST_StructuralFraming);
			if (((Element)fi).Category.Id.bqynAg4Pog4() == elementId_.bqynAg4Pog4())
			{
				return true;
			}
		}
		catch
		{
		}
		return ((FamilyInstance)fi).StructuralType == StructuralType.Beam;
	}

	private static List<FamilyInstance> d6pLzBI0U4m(Document document_0, List<FamilyInstance> list_0, string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string eKWPrkLsokZ = string_0.Trim();
			return list_0.Where((FamilyInstance b) =>
			{
				try
				{
					Parameter parameter = ((Element)b).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
					ElementId id = ((parameter == null || !parameter.HasValue) ? b.LevelId : parameter.AsElementId());
					return document_0.GetElement(id) is Level level && level.Name.Equals(eKWPrkLsokZ, StringComparison.OrdinalIgnoreCase);
				}
				catch
				{
					return false;
				}
			}).ToList();
		}
		return list_0;
	}

	internal static bool vILBULwgnRvK8dIk9v6Z()
	{
		return M2qsWowgVmt70Vjk7ndc == null;
	}
}

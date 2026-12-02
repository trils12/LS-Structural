using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarNumber;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarRoleResolver
{
	private static object lOcQUnQMQnnHXZTrNafP;

	public static string ryxeCwgMexh(Element element_0)
	{
		if (element_0 != null)
		{
			Parameter parameter = element_0.LookupParameter("@HT_RebarTag");
			if (parameter != null && parameter.HasValue)
			{
				string text = parameter.AsString();
				if (!string.IsNullOrEmpty(text))
				{
					return text.Trim();
				}
			}
			Parameter parameter2 = element_0.LookupParameter("HT_RebarRole");
			if (parameter2 != null && parameter2.HasValue)
			{
				string text2 = parameter2.AsString();
				if (!string.IsNullOrEmpty(text2))
				{
					return text2.Trim();
				}
			}
			Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter3 != null && parameter3.HasValue)
			{
				string text3 = parameter3.AsString();
				if (!string.IsNullOrEmpty(text3))
				{
					return text3.Trim();
				}
			}
			return null;
		}
		return null;
	}

	public static int P8MeCQvcIy7(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string text = string_0.ToLower();
			if (!text.Contains("chutren") && !text.Contains("maintop") && !text.Contains("chủ trên"))
			{
				if (text.Contains("chuduoi") || text.Contains("mainbottom") || text.Contains("chủ dưới"))
				{
					return 20;
				}
				if (text.Contains("giacuongtren") || text.Contains("gia cường trên"))
				{
					return 30;
				}
				if (text.Contains("giacuongduoi") || text.Contains("gia cường dưới"))
				{
					return 40;
				}
				if (text.Contains("lopduoi") || text.Contains("lớp dưới") || text.Contains("botx") || text.Contains("boty"))
				{
					return 50;
				}
				if (text.Contains("loptren") || text.Contains("lớp trên") || text.Contains("topx") || text.Contains("topy"))
				{
					return 60;
				}
				if (text.Contains("thepmu") || text.Contains("thép mũ") || text.Contains("cautiaomu") || text.Contains("cấu tạo mũ"))
				{
					return 70;
				}
				if (text.Contains("thepgia") || text.Contains("sidebar") || text.Contains("thép giá") || text.Contains("dọc hông"))
				{
					return 80;
				}
				if (!text.Contains("daichinh") && !text.Contains("stirrup") && !text.Contains("đai chính") && !text.Contains("daichomong"))
				{
					if (!text.Contains("daigo") && !text.Contains("daimid") && !text.Contains("đai đứng"))
					{
						return 500;
					}
					return 100;
				}
				return 90;
			}
			return 10;
		}
		return 999;
	}

	public static string l5DeC6V1Sic(Element element_0, Element element_1)
	{
		string text = ryxeCwgMexh(element_0);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (element_1 != null)
		{
			string text2 = element_1.Category.Name.ToLower();
			if (text2.Contains("beam") || text2.Contains("dầm") || text2.Contains("framing"))
			{
				return UgdeCr4Q87j(element_0, element_1);
			}
			if (text2.Contains("column") || text2.Contains("cột"))
			{
				return s0deCXh3Z0o(element_0);
			}
		}
		return "ChuaXacDinh";
	}

	public static string UgdeCr4Q87j(object object_1, Element element_0)
	{
		string text = ryxeCwgMexh((Element)object_1);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		bool flag = false;
		ElementId shapeId = ((Rebar)object_1).GetShapeId();
		if (shapeId != ElementId.InvalidElementId && ((Element)object_1).Document.GetElement(shapeId) is RebarShape { RebarStyle: RebarStyle.StirrupTie })
		{
			flag = true;
		}
		if (!flag)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
			if (element_0 == null)
			{
				return "ChuaXacDinh";
			}
			BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null || boundingBoxXYZ2 == null)
			{
				return "ThepChuDuoi";
			}
			double num = (boundingBoxXYZ.Max.Z + boundingBoxXYZ.Min.Z) / 2.0;
			double num2 = (boundingBoxXYZ2.Max.Z + boundingBoxXYZ2.Min.Z) / 2.0;
			double num3 = ((Element)object_1).get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH)?.AsDouble() ?? 1.0;
			double num4 = element_0.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH)?.AsDouble() ?? 1.0;
			bool flag2 = num > num2;
			bool flag3 = num3 > num4 * 0.75;
			if (!flag2)
			{
				if (!flag3)
				{
					return "GiaCuongDuoiL1";
				}
				return "ThepChuDuoi";
			}
			if (!flag3)
			{
				return "GiaCuongTrenL1";
			}
			return "ThepChuTren";
		}
		return "DaiChinh";
	}

	public static string s0deCXh3Z0o(object object_1)
	{
		string text = ryxeCwgMexh((Element)object_1);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		bool flag = false;
		ElementId shapeId = ((Rebar)object_1).GetShapeId();
		if (shapeId != ElementId.InvalidElementId && ((Element)object_1).Document.GetElement(shapeId) is RebarShape { RebarStyle: RebarStyle.StirrupTie })
		{
			flag = true;
		}
		if (flag)
		{
			return "DaiChinh";
		}
		return "ThepChu";
	}

	internal static bool MFYeeQQM6LhCmNBmet6s()
	{
		return lOcQUnQMQnnHXZTrNafP == null;
	}
}

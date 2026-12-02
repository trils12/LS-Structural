using System.Text.RegularExpressions;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Estimation.Quantity;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class ElementDimensionHelper
{
	internal static object AE0HN8wLeEZ0QDitMoGd;

	public static double tgcseLGj8pb(Element element_0, Options options_0 = null)
	{
		if (element_0 != null)
		{
			try
			{
				Parameter parameter = element_0.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED);
				if (parameter != null && parameter.HasValue)
				{
					return parameter.AsDouble() * 0.0283168;
				}
				Parameter parameter2 = element_0.LookupParameter("Volume");
				if (parameter2 == null || !parameter2.HasValue)
				{
					parameter2 = element_0.LookupParameter("Thể tích");
				}
				if (parameter2 != null && parameter2.HasValue)
				{
					return parameter2.AsDouble() * 0.0283168;
				}
				if (options_0 == null)
				{
					options_0 = new Options
					{
						ComputeReferences = true,
						DetailLevel = ViewDetailLevel.Fine
					};
				}
				GeometryElement geometryElement = element_0.get_Geometry(options_0);
				if (!(geometryElement == null))
				{
					return tXwseCBgUw1(geometryElement) * 0.0283168;
				}
				return 0.0;
			}
			catch
			{
				return 0.0;
			}
		}
		return 0.0;
	}

	private static double tXwseCBgUw1(object object_1)
	{
		double num = 0.0;
		if ((GeometryObject)object_1 == null)
		{
			return 0.0;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (item is Solid { Volume: not (<=0.0) } solid)
			{
				num += solid.Volume;
			}
			else
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry != null)
				{
					num += tXwseCBgUw1(instanceGeometry);
					continue;
				}
				GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
				if (symbolGeometry != null)
				{
					num += tXwseCBgUw1(symbolGeometry);
				}
			}
		}
		return num;
	}

	public static bool vTXseiSJnIg(string string_0, out double double_0, out double double_1, out double double_2)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		string pattern = "(\\d+(?:\\.\\d+)?)\\s*x\\s*(\\d+(?:\\.\\d+)?)\\s*x\\s*(\\d+(?:\\.\\d+)?)";
		Match match = Regex.Match(string_0, pattern, RegexOptions.IgnoreCase);
		if (!match.Success || match.Groups.Count != 4 || !double.TryParse(match.Groups[1].Value, out double_0) || !double.TryParse(match.Groups[2].Value, out double_1) || !double.TryParse(match.Groups[3].Value, out double_2))
		{
			return false;
		}
		double_0 /= 1000.0;
		double_1 /= 1000.0;
		double_2 /= 1000.0;
		return true;
	}

	public static double w0pseeIBoy9(string string_0)
	{
		return K9BselFAnuh(string_0, "m3");
	}

	public static double K9BselFAnuh(string string_0, string string_1)
	{
		if (vTXseiSJnIg(string_0, out var double_, out var double_2, out var double_3))
		{
			if (string.IsNullOrEmpty(string_1))
			{
				return double_ * double_2 * double_3;
			}
			string text = string_1.ToLower();
			if (text.Contains("m3"))
			{
				return double_ * double_2 * double_3;
			}
			if (!text.Contains("m2"))
			{
				if (text.Contains("m") || text.Contains("md"))
				{
					return double_3;
				}
				return double_ * double_2 * double_3;
			}
			return double_ * double_3;
		}
		return 0.0;
	}

	public static double tqVseMRIxdG(double double_0, int int_0)
	{
		return double_0 * (double)int_0;
	}

	public static string xfqse9vYrgu(Element element_0)
	{
		if (element_0 == null)
		{
			return string.Empty;
		}
		Document document = element_0.Document;
		Element WGN3CPkcTkg = null;
		if (element_0.GetTypeId() != ElementId.InvalidElementId)
		{
			WGN3CPkcTkg = document.GetElement(element_0.GetTypeId());
		}
		string[] string_ = new string[5] { "Width", "b", "B", "Bề rộng", "Rộng" };
		string[] string_2 = new string[6] { "Height", "Depth", "h", "H", "Chiều cao", "Cao" };
		if (element_0.Category != null && element_0.Category.Id.Value == -2001330L)
		{
			double num = F4esexKFAWm(string_);
			double num2 = F4esexKFAWm(new string[4] { "Depth", "h", "H", "Length" });
			if (num2 == 0.0)
			{
				num2 = F4esexKFAWm(string_2);
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			double num3 = 0.0;
			if (boundingBoxXYZ != null)
			{
				num3 = (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
			}
			if (num3 == 0.0)
			{
				num3 = F4esexKFAWm(new string[3] { "Length", "L", "Chiều dài" }, BuiltInParameter.INSTANCE_LENGTH_PARAM);
			}
			if (num == 0.0 && boundingBoxXYZ != null)
			{
				num = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * 304.8;
			}
			if (num2 == 0.0 && boundingBoxXYZ != null)
			{
				num2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8;
			}
			if (!(num <= 0.0) && num3 > 0.0 && num2 > 0.0)
			{
				return $"{(int)num}x{(int)num2}x{(int)num3}";
			}
		}
		if (element_0.Category != null && element_0.Category.Id.Value == -2001320L)
		{
			double num4 = F4esexKFAWm(string_);
			double num5 = F4esexKFAWm(string_2);
			double num6 = F4esexKFAWm(new string[1] { "Cut Length" }, BuiltInParameter.STRUCTURAL_FRAME_CUT_LENGTH);
			if (num6 == 0.0)
			{
				num6 = F4esexKFAWm(new string[2] { "Length", "L" }, BuiltInParameter.INSTANCE_LENGTH_PARAM);
			}
			if (num6 == 0.0)
			{
				num6 = F4esexKFAWm(new string[1] { "Length" }, BuiltInParameter.CURVE_ELEM_LENGTH);
			}
			if (num4 > 0.0 && num5 > 0.0 && num6 > 0.0)
			{
				return $"{(int)num4}x{(int)num5}x{(int)num6}";
			}
		}
		double num7 = F4esexKFAWm(string_);
		double num8 = F4esexKFAWm(string_2);
		double num9 = F4esexKFAWm(new string[3] { "Length", "L", "Depth" });
		if ((num7 == 0.0 || num8 == 0.0 || num9 == 0.0) && element_0.get_BoundingBox((View)null) != null)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox((View)null);
			if (num7 == 0.0)
			{
				num7 = (boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X) * 304.8;
			}
			if (num9 == 0.0)
			{
				num9 = (boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y) * 304.8;
			}
			if (num8 == 0.0)
			{
				num8 = (boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z) * 304.8;
			}
		}
		if (!(num7 <= 0.0) && num8 > 0.0 && num9 > 0.0)
		{
			return $"{(int)num7}x{(int)num8}x{(int)num9}";
		}
		return string.Empty;
		double F4esexKFAWm(string[] array2, BuiltInParameter? nullable_0 = null)
		{
			if (nullable_0.HasValue)
			{
				Parameter parameter = element_0.get_Parameter(nullable_0.Value);
				if (parameter != null && parameter.HasValue)
				{
					return parameter.AsDouble() * 304.8;
				}
			}
			string[] array = array2;
			foreach (string name in array)
			{
				Parameter parameter2 = element_0.LookupParameter(name);
				if (parameter2 != null && parameter2.HasValue)
				{
					return parameter2.AsDouble() * 304.8;
				}
			}
			if (WGN3CPkcTkg != null)
			{
				if (nullable_0.HasValue)
				{
					Parameter parameter3 = WGN3CPkcTkg.get_Parameter(nullable_0.Value);
					if (parameter3 != null && parameter3.HasValue)
					{
						return parameter3.AsDouble() * 304.8;
					}
				}
				array = array2;
				foreach (string name2 in array)
				{
					Parameter parameter4 = WGN3CPkcTkg.LookupParameter(name2);
					if (parameter4 != null && parameter4.HasValue)
					{
						return parameter4.AsDouble() * 304.8;
					}
				}
			}
			return 0.0;
		}
	}

	internal static bool rpQMWOwLliqwjAWPyIE3()
	{
		return AE0HN8wLeEZ0QDitMoGd == null;
	}
}

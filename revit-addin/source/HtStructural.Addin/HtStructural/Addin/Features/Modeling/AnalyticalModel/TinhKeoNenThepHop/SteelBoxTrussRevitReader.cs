using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class SteelBoxTrussRevitReader
{
	private static object pgqFLGQkqMGdZecAFyf0;

	public static List<SteelBoxTrussItem> ztT9USRAJp7(UIDocument uidocument_0)
	{
		List<SteelBoxTrussItem> list = new List<SteelBoxTrussItem>();
		if (uidocument_0?.Document != null)
		{
			Document document = uidocument_0.Document;
			ICollection<ElementId> elementIds = uidocument_0.Selection.GetElementIds();
			if (elementIds == null || elementIds.Count == 0)
			{
				return list;
			}
			{
				foreach (ElementId item in elementIds)
				{
					if (!(document.GetElement(item) is FamilyInstance { Category: { } category } familyInstance))
					{
						continue;
					}
					long num = category.Id.bqynAg4Pog4();
					bool flag = num == -2001320L;
					bool flag2 = num == -2001330L;
					if (flag || flag2)
					{
						SteelBoxTrussItem steelBoxTrussItem2 = YY09UWcJgtI(familyInstance, document);
						if (steelBoxTrussItem2 != null)
						{
							list.Add(steelBoxTrussItem2);
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private static SteelBoxTrussItem YY09UWcJgtI(object object_1, object object_2)
	{
		FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
		object obj;
		if (symbol != null)
		{
			obj = symbol.Name;
			if (obj != null)
			{
				goto IL_0019;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0019;
		IL_0019:
		string text = (string)obj;
		if (string.IsNullOrWhiteSpace(((Element)object_1).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()))
		{
			_ = ((Element)object_1).Name;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		num = yEF9U8oIYTH(symbol, "B", "b", "Width", "ChieuRong", "FlangeWidth", "bf");
		num2 = yEF9U8oIYTH(symbol, "H", "h", "Height", "ChieuCao", "Depth", "d");
		num3 = yEF9U8oIYTH(symbol, "t", "Thickness", "WallThickness", "ChieuDay", "DayThanh", "tf", "tw");
		if (!(num > 0.0) || num2 <= 0.0 || num3 <= 0.0)
		{
			VVZ9U50kNyE(text, out var double_, out var double_2, out var double_3);
			if (!(num > 0.0))
			{
				num = double_;
			}
			if (!(num2 > 0.0))
			{
				num2 = double_2;
			}
			if (!(num3 > 0.0))
			{
				num3 = double_3;
			}
		}
		if (!(num > 0.0))
		{
			num = 50.0;
		}
		if (!(num2 > 0.0))
		{
			num2 = 50.0;
		}
		if (!(num3 > 0.0))
		{
			num3 = 2.0;
		}
		double num4 = 3.0;
		Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM) ?? ((Element)object_1).LookupParameter("Length") ?? ((Element)object_1).LookupParameter("Height");
		if (parameter == null || !parameter.HasValue)
		{
			LocationCurve locationCurve = ((Element)object_1).Location as LocationCurve;
			if (locationCurve?.Curve != null)
			{
				num4 = UnitUtils.ConvertFromInternalUnits(locationCurve.Curve.Length, UnitTypeId.Meters);
			}
		}
		else
		{
			num4 = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Meters);
		}
		if (!(num4 >= 0.05))
		{
			num4 = 1.0;
		}
		return new SteelBoxTrussItem
		{
			Input = 
			{
				SectionName = (string.IsNullOrWhiteSpace(text) ? $"BOX {num:F0}x{num2:F0}x{num3:F1}" : text),
				MemberLabel = ((Element)object_1).Id.bqynAg4Pog4().ToString(),
				StationM = 0.0,
				LengthM = Math.Round(num4, 2),
				WidthBMm = Math.Round(num, 1),
				HeightHMm = Math.Round(num2, 1),
				ThicknessTMm = Math.Round(num3, 1),
				ComboName = "ULS_MAX",
				AxialForceNKn = -50.0,
				MuX = 0.8,
				MuY = 0.9,
				LamLimitComp = 200.0,
				LamLimitTens = 400.0
			}
		};
	}

	private static double yEF9U8oIYTH(Element element_0, params string[] paramNames)
	{
		if (element_0 == null)
		{
			return 0.0;
		}
		foreach (string name in paramNames)
		{
			Parameter parameter = element_0.LookupParameter(name);
			if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
			{
				return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
			}
		}
		return 0.0;
	}

	public static void VVZ9U50kNyE(string string_0, out double double_0, out double double_1, out double double_2)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		Match match = Regex.Match(string_0, "(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)");
		if (match.Success)
		{
			double.TryParse(match.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
			double.TryParse(match.Groups[2].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result2);
			double.TryParse(match.Groups[3].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result3);
			double_1 = result;
			double_0 = result2;
			double_2 = result3;
			return;
		}
		Match match2 = Regex.Match(string_0, "(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)");
		if (match2.Success)
		{
			double.TryParse(match2.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result4);
			double.TryParse(match2.Groups[2].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result5);
			double_1 = result4;
			double_0 = result4;
			double_2 = result5;
		}
	}

	internal static bool R4YiTVQkgJISkhWcfK9t()
	{
		return pgqFLGQkqMGdZecAFyf0 == null;
	}
}

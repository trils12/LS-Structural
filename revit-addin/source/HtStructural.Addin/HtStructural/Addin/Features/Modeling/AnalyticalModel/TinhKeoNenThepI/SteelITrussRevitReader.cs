using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class SteelITrussRevitReader
{
	private static object wbNLEEQEekttDVnvmjTr;

	public static List<SteelITrussItem> Fe1M47K9H8N(UIDocument uidocument_0)
	{
		List<SteelITrussItem> list = new List<SteelITrussItem>();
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
						SteelITrussItem steelITrussItem2 = qcoM4OOjjBO(familyInstance, document);
						if (steelITrussItem2 != null)
						{
							list.Add(steelITrussItem2);
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private static SteelITrussItem qcoM4OOjjBO(object object_1, object object_2)
	{
		FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
		object obj;
		if (symbol != null)
		{
			obj = symbol.Name;
			if (obj != null)
			{
				goto IL_001c;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_001c;
		IL_001c:
		string text = (string)obj;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		num = GHFM4qRUraY(symbol, "h", "H", "Height", "d", "ChieuCao");
		num2 = GHFM4qRUraY(symbol, "b", "B", "Width", "bf", "ChieuRong", "RongCanh");
		num3 = GHFM4qRUraY(symbol, "tw", "WebThickness", "t_w", "DayBung");
		num4 = GHFM4qRUraY(symbol, "tf", "FlangeThickness", "t_f", "DayCanh");
		if (!(num > 0.0) || num2 <= 0.0 || num3 <= 0.0 || num4 <= 0.0)
		{
			tf7M4gHrn8N(text, out var double_, out var double_2, out var double_3, out var double_4);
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
			if (!(num4 > 0.0))
			{
				num4 = double_4;
			}
		}
		if (!(num > 0.0))
		{
			num = 268.0;
		}
		if (!(num2 > 0.0))
		{
			num2 = 212.0;
		}
		if (!(num3 > 0.0))
		{
			num3 = 5.0;
		}
		if (!(num4 > 0.0))
		{
			num4 = 10.0;
		}
		double num5 = 5.72;
		Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM) ?? ((Element)object_1).LookupParameter("Length") ?? ((Element)object_1).LookupParameter("Height");
		if (parameter == null || !parameter.HasValue)
		{
			LocationCurve locationCurve = ((Element)object_1).Location as LocationCurve;
			if (locationCurve?.Curve != null)
			{
				num5 = UnitUtils.ConvertFromInternalUnits(locationCurve.Curve.Length, UnitTypeId.Meters);
			}
		}
		else
		{
			num5 = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Meters);
		}
		if (!(num5 >= 0.05))
		{
			num5 = 1.0;
		}
		SteelITrussItem steelITrussItem2 = new SteelITrussItem
		{
			Input = 
			{
				SectionName = ((!string.IsNullOrWhiteSpace(text)) ? text : $"Welded I {num:F0}x{num2:F0}x{num3:F1}x{num4:F1}"),
				MemberLabel = ((Element)object_1).Id.bqynAg4Pog4().ToString(),
				StationM = 0.0,
				LengthM = Math.Round(num5, 2),
				HeightHMm = Math.Round(num, 1),
				FlangeWidthBMm = Math.Round(num2, 1),
				WebThicknessTwMm = Math.Round(num3, 1),
				FlangeThicknessTfMm = Math.Round(num4, 1),
				ComboName = "ULS_MAX",
				AxialForceNKn = -114.0,
				MuX = 0.9,
				MuY = 0.9,
				LamLimitComp = 200.0,
				LamLimitTens = 400.0,
				FyMpa = 245.0,
				FuMpa = 400.0,
				GammaM = 1.05,
				GammaC = 0.9
			}
		};
		steelITrussItem2.Result = SteelITrussCalculator.Calculate(steelITrussItem2.Input);
		return steelITrussItem2;
	}

	private static double GHFM4qRUraY(Element element_0, params string[] paramNames)
	{
		if (element_0 != null)
		{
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
		return 0.0;
	}

	public static void tf7M4gHrn8N(string string_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		double_3 = 0.0;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		Match match = Regex.Match(string_0, "(?:I|H|Welded\\s*I|UB|UC|W)?\\s*(\\d+(?:\\.\\d+)?)\\s*[xX*]\\s*(\\d+(?:\\.\\d+)?)\\s*[xX*]\\s*(\\d+(?:\\.\\d+)?)\\s*[xX*]\\s*(\\d+(?:\\.\\d+)?)", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			double.TryParse(match.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_0);
			double.TryParse(match.Groups[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_1);
			double.TryParse(match.Groups[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_2);
			double.TryParse(match.Groups[4].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_3);
			return;
		}
		Match match2 = Regex.Match(string_0, "(?:I|H)?\\s*(\\d+(?:\\.\\d+)?)\\s*[xX*]\\s*(\\d+(?:\\.\\d+)?)\\s*[xX*]\\s*(\\d+(?:\\.\\d+)?)", RegexOptions.IgnoreCase);
		if (match2.Success)
		{
			double.TryParse(match2.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_0);
			double.TryParse(match2.Groups[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_1);
			double.TryParse(match2.Groups[3].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_3);
			double_2 = Math.Round(double_3 * 0.7, 1);
			if (double_2 < 4.0)
			{
				double_2 = 4.0;
			}
		}
	}

	internal static bool z9lumIQElSQscJSCABe6()
	{
		return wbNLEEQEekttDVnvmjTr == null;
	}
}

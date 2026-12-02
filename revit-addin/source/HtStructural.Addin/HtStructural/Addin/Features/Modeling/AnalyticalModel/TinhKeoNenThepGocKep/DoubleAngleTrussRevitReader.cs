using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class DoubleAngleTrussRevitReader
{
	internal static object NjsTfDQ4tDP90ch3qugM;

	public static List<DoubleAngleTrussItem> EFZMpWtVr5W(UIDocument uidocument_0)
	{
		List<DoubleAngleTrussItem> list = new List<DoubleAngleTrussItem>();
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
						DoubleAngleTrussItem doubleAngleTrussItem2 = jppMp83ZYEj(familyInstance, document);
						if (doubleAngleTrussItem2 != null)
						{
							list.Add(doubleAngleTrussItem2);
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private static DoubleAngleTrussItem jppMp83ZYEj(object object_1, object object_2)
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
		double value = 10.0;
		num = jNUMp5CH0vp(symbol, "B", "b", "Width", "ChieuRongCanh", "CanhNgang");
		num2 = jNUMp5CH0vp(symbol, "H", "h", "Height", "ChieuCaoCanh", "CanhDung");
		num3 = jNUMp5CH0vp(symbol, "t", "Thickness", "ChieuDay", "DayCanh");
		double num4 = jNUMp5CH0vp(symbol, "Delta", "delta", "Gusset", "BanMa", "KhoangCach");
		if (!(num4 <= 0.0))
		{
			value = num4;
		}
		if (!(num > 0.0) || num3 <= 0.0)
		{
			zmsMpuKyuRX(text, out var double_, out var double_2, out var double_3, out var double_4);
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
			if (!(double_4 <= 0.0))
			{
				value = double_4;
			}
		}
		if (!(num > 0.0))
		{
			num = 120.0;
		}
		if (!(num2 > 0.0))
		{
			num2 = 80.0;
		}
		if (!(num3 > 0.0))
		{
			num3 = 8.0;
		}
		double num5 = 2.2;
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
		return new DoubleAngleTrussItem
		{
			Input = 
			{
				SectionName = (string.IsNullOrWhiteSpace(text) ? $"2L {num:F0}x{num2:F0}x{num3:F1}x{value:F0}" : text),
				MemberLabel = ((Element)object_1).Id.bqynAg4Pog4().ToString(),
				StationM = 0.0,
				LengthM = Math.Round(num5, 2),
				LegBMm = Math.Round(num, 1),
				LegHMm = Math.Round(num2, 1),
				ThicknessTMm = Math.Round(num3, 1),
				GussetDeltaMm = Math.Round(value, 1),
				ComboName = "ULS_MAX",
				AxialForceNKn = -41.0,
				MuX = 1.0,
				MuY = 0.8636,
				LamLimitComp = 200.0,
				LamLimitTens = 400.0
			}
		};
	}

	private static double jNUMp5CH0vp(Element element_0, params string[] paramNames)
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

	public static void zmsMpuKyuRX(string string_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		double_3 = 10.0;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		Match match = Regex.Match(string_0, "(?:2[lLvV]?\\s*)(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)");
		if (!match.Success)
		{
			Match match2 = Regex.Match(string_0, "(?:2[lLvV]?\\s*)(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)");
			if (match2.Success)
			{
				double.TryParse(match2.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_0);
				double.TryParse(match2.Groups[2].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_1);
				double.TryParse(match2.Groups[3].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_2);
				return;
			}
			Match match3 = Regex.Match(string_0, "(?:2[lLvV]?\\s*)(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)");
			if (match3.Success)
			{
				double.TryParse(match3.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_0);
				double_1 = double_0;
				double.TryParse(match3.Groups[2].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_2);
			}
		}
		else
		{
			double.TryParse(match.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_0);
			double.TryParse(match.Groups[2].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_1);
			double.TryParse(match.Groups[3].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_2);
			double.TryParse(match.Groups[4].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_3);
		}
	}

	internal static bool r7bEhcQ4zTk4F7kd6EjB()
	{
		return NjsTfDQ4tDP90ch3qugM == null;
	}
}

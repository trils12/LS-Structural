using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class SingleAngleTrussRevitReader
{
	internal static object rvpRH4Q4Hx9M3f1fNkZl;

	public static List<SingleAngleTrussItem> rN0MFeI9L76(UIDocument uidocument_0)
	{
		List<SingleAngleTrussItem> list = new List<SingleAngleTrussItem>();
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
						SingleAngleTrussItem singleAngleTrussItem = uHTMFlGUGt0(familyInstance, document);
						if (singleAngleTrussItem != null)
						{
							list.Add(singleAngleTrussItem);
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private static SingleAngleTrussItem uHTMFlGUGt0(object object_1, object object_2)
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
		double num = 0.0;
		double num2 = 0.0;
		num = SDsMFMli6AW(symbol, "b", "B", "Width", "ChieuRong", "Canh");
		num2 = SDsMFMli6AW(symbol, "t", "Thickness", "ChieuDay", "DayCanh");
		if (!(num > 0.0) || num2 <= 0.0)
		{
			h0HMF913I6d(text, out var double_, out var double_2);
			if (!(num > 0.0))
			{
				num = double_;
			}
			if (!(num2 > 0.0))
			{
				num2 = double_2;
			}
		}
		if (!(num > 0.0))
		{
			num = 100.0;
		}
		if (!(num2 > 0.0))
		{
			num2 = 8.0;
		}
		double num3 = 3.0;
		Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM) ?? ((Element)object_1).LookupParameter("Length") ?? ((Element)object_1).LookupParameter("Height");
		if (parameter == null || !parameter.HasValue)
		{
			LocationCurve locationCurve = ((Element)object_1).Location as LocationCurve;
			if (locationCurve?.Curve != null)
			{
				num3 = UnitUtils.ConvertFromInternalUnits(locationCurve.Curve.Length, UnitTypeId.Meters);
			}
		}
		else
		{
			num3 = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Meters);
		}
		if (!(num3 >= 0.05))
		{
			num3 = 1.0;
		}
		return new SingleAngleTrussItem
		{
			Input = 
			{
				SectionName = (string.IsNullOrWhiteSpace(text) ? $"L {num:F0}x{num:F0}x{num2:F1}" : text),
				MemberLabel = ((Element)object_1).Id.bqynAg4Pog4().ToString(),
				StationM = 0.0,
				LengthM = Math.Round(num3, 2),
				LegBMm = Math.Round(num, 1),
				ThicknessTMm = Math.Round(num2, 1),
				ComboName = "ULS_MAX",
				AxialForceNKn = -45.0,
				Mu = 1.0,
				LamLimitComp = 150.0,
				LamLimitTens = 400.0
			}
		};
	}

	private static double SDsMFMli6AW(Element element_0, params string[] paramNames)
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

	public static void h0HMF913I6d(string string_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		Match match = Regex.Match(string_0, "(?:[lLvV]?\\s*)(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)");
		if (match.Success)
		{
			double.TryParse(match.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_0);
			double.TryParse(match.Groups[3].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_1);
			return;
		}
		Match match2 = Regex.Match(string_0, "(?:[lLvV]?\\s*)(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)");
		if (match2.Success)
		{
			double.TryParse(match2.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_0);
			double.TryParse(match2.Groups[2].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double_1);
		}
	}

	internal static bool gx4Au5Q4UtkoBYNdCfRm()
	{
		return rvpRH4Q4Hx9M3f1fNkZl == null;
	}
}

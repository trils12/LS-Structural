using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class SteelPipeTrussRevitReader
{
	internal static object zFqBEyQo4ZF7xZnfFSxh;

	public static List<SteelPipeTrussItem> EP19nUTaS95(UIDocument uidocument_0)
	{
		List<SteelPipeTrussItem> list = new List<SteelPipeTrussItem>();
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
						SteelPipeTrussItem steelPipeTrussItem = umb9nLbPMG2(familyInstance, document);
						if (steelPipeTrussItem != null)
						{
							list.Add(steelPipeTrussItem);
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private static SteelPipeTrussItem umb9nLbPMG2(object object_1, object object_2)
	{
		FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
		object obj;
		if (symbol == null)
		{
			obj = null;
		}
		else
		{
			obj = symbol.Name;
			if (obj != null)
			{
				goto IL_0014;
			}
		}
		obj = string.Empty;
		goto IL_0014;
		IL_0014:
		string text = (string)obj;
		if (string.IsNullOrWhiteSpace(((Element)object_1).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()))
		{
			_ = ((Element)object_1).Name;
		}
		double num = 0.0;
		double num2 = 0.0;
		num = Lbs9nC0ZlsF(symbol, "D", "d", "Diameter", "OuterDiameter", "DuongKinh", "DuongKinhNgoai", "OD");
		num2 = Lbs9nC0ZlsF(symbol, "t", "Thickness", "WallThickness", "ChieuDay", "DayThanh", "WT");
		if (!(num > 0.0))
		{
			double num3 = Lbs9nC0ZlsF(symbol, "Radius", "BanKinh", "R");
			if (num3 > 0.0)
			{
				num = num3 * 2.0;
			}
		}
		if (!(num > 0.0) || num2 <= 0.0)
		{
			GZ59niXYsnC(text, out var double_, out var double_2);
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
			num = 60.0;
		}
		if (!(num2 > 0.0))
		{
			num2 = 3.0;
		}
		double num4 = 2.0;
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
		return new SteelPipeTrussItem
		{
			Input = 
			{
				SectionName = ((!string.IsNullOrWhiteSpace(text)) ? text : $"Pipe {num:F0}x{num2:F1}"),
				MemberLabel = ((Element)object_1).Id.bqynAg4Pog4().ToString(),
				StationM = 0.0,
				LengthM = Math.Round(num4, 2),
				OuterDiameterDMm = Math.Round(num, 1),
				ThicknessTMm = Math.Round(num2, 1),
				ComboName = "ULS_MAX",
				AxialForceNKn = 20.0,
				MuX = 0.8,
				MuY = 0.9,
				LamLimitComp = 200.0,
				LamLimitTens = 400.0,
				GammaCt = 1.0
			}
		};
	}

	private static double Lbs9nC0ZlsF(Element element_0, params string[] paramNames)
	{
		if (element_0 == null)
		{
			return 0.0;
		}
		int num = 0;
		Parameter parameter;
		while (true)
		{
			if (num < paramNames.Length)
			{
				string name = paramNames[num];
				parameter = element_0.LookupParameter(name);
				if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
				{
					break;
				}
				num++;
				continue;
			}
			return 0.0;
		}
		return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
	}

	public static void GZ59niXYsnC(string string_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Match match = Regex.Match(string_0, "(?:[dDØO]?\\s*)(\\d+[\\.,]?\\d*)\\s*[xX*]\\s*(\\d+[\\.,]?\\d*)");
			if (match.Success)
			{
				double.TryParse(match.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
				double.TryParse(match.Groups[2].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result2);
				double_0 = result;
				double_1 = result2;
			}
		}
	}

	internal static bool P1PklGQoovgYvjx6tmqW()
	{
		return zFqBEyQo4ZF7xZnfFSxh == null;
	}
}

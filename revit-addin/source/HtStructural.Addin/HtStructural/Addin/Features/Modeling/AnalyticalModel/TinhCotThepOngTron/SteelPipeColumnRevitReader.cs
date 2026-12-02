using System;
using System.Collections.Generic;
using System.Globalization;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class SteelPipeColumnRevitReader
{
	internal static object hverOuQA5VJ3KXaBugaL;

	public static List<SteelPipeColumnInput> yGx9e9liuif(UIDocument uidocument_0)
	{
		List<SteelPipeColumnInput> list = new List<SteelPipeColumnInput>();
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
					if (document.GetElement(item) is FamilyInstance { Category: { } category } familyInstance && category.Id.bqynAg4Pog4() == -2001330L)
					{
						SteelPipeColumnInput steelPipeColumnInput2 = mxF9exjswLh(familyInstance, document);
						if (steelPipeColumnInput2 != null)
						{
							list.Add(steelPipeColumnInput2);
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private static SteelPipeColumnInput mxF9exjswLh(object object_1, Document document_0)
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
		string string_ = (string)obj;
		string text = ((Element)object_1).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = ((Element)object_1).Name;
		}
		double num = 0.0;
		double num2 = 0.0;
		num = GHb9emo88RQ(symbol, "D", "d", "Diameter", "OuterDiameter", "DuongKinh", "DuongKinhNgoai", "OD");
		num2 = GHb9emo88RQ(symbol, "t", "Thickness", "WallThickness", "ChieuDay", "DayThanh", "WT");
		if (!(num > 0.0))
		{
			double num3 = GHb9emo88RQ(symbol, "Radius", "BanKinh", "R");
			if (num3 > 0.0)
			{
				num = num3 * 2.0;
			}
		}
		if (!(num > 0.0) || num2 <= 0.0)
		{
			h3N9ej9HWYS(string_, out var double_, out var double_2);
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
			num = 273.0;
		}
		if (!(num2 > 0.0))
		{
			num2 = 6.35;
		}
		double num4 = 3.0;
		Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM) ?? ((Element)object_1).LookupParameter("Length") ?? ((Element)object_1).LookupParameter("Height");
		if (parameter != null && parameter.HasValue)
		{
			num4 = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Meters);
		}
		string story = "Level 1";
		Parameter parameter2 = ((Element)object_1).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM) ?? ((Element)object_1).get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM);
		if (parameter2 != null && parameter2.HasValue && document_0.GetElement(parameter2.AsElementId()) is Level level)
		{
			story = level.Name;
		}
		return new SteelPipeColumnInput
		{
			ColumnName = text,
			Story = story,
			ComboName = "ULS_MAX",
			StationM = num4,
			ColumnHeightM = num4,
			MuX = 1.0,
			MuY = 2.0,
			EffectiveLengthX_M = num4 * 1.0,
			EffectiveLengthY_M = num4 * 2.0,
			SectionPresetName = $"CHS Ø{num:F0}x{num2:F2}",
			OuterDiameterMm = num,
			WallThicknessMm = num2,
			AxialForceKn = -88.97,
			ShearForceXKn = 10.03,
			ShearForceYKn = 4.11,
			MajorMomentKnm = -22.5,
			MinorMomentKnm = -54.99,
			TorsionKnm = 0.23,
			MaterialPresetName = "SS400",
			FyMpa = 245.0,
			ElasticModulusMpa = 206000.0,
			ShearModulusMpa = 79000.0,
			GammaM = 1.05,
			GammaC = 0.95
		};
	}

	private static double GHb9emo88RQ(Element element_0, params string[] names)
	{
		if (element_0 != null)
		{
			foreach (string name in names)
			{
				Parameter parameter = element_0.LookupParameter(name);
				if (parameter != null && parameter.HasValue)
				{
					return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
				}
			}
			return 0.0;
		}
		return 0.0;
	}

	public static void h3N9ej9HWYS(string string_0, out double double_0, out double double_1)
	{
		double_0 = 273.0;
		double_1 = 6.35;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		try
		{
			string[] array = string_0.ToUpper().Replace("CHS", "").Replace("PIPE", "")
				.Replace("ROUND", "")
				.Replace("HSS", "")
				.Replace("TUBE", "")
				.Replace("PHI", "")
				.Replace("Ø", "")
				.Replace("D", "")
				.Trim()
				.Split(new char[3] { 'X', '*', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length < 2)
			{
				if (array.Length == 1 && double.TryParse(array[0].Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
				{
					double_0 = result;
				}
				return;
			}
			if (double.TryParse(array[0].Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
			{
				double_0 = result2;
			}
			if (double.TryParse(array[1].Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result3))
			{
				double_1 = result3;
			}
		}
		catch
		{
		}
	}

	internal static bool Q4nTemQAuamv18L7K7OL()
	{
		return hverOuQA5VJ3KXaBugaL == null;
	}
}

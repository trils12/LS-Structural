using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class SteelBoxColumnRevitReader
{
	internal static object trGrI9QFIKo9kS6EmhV4;

	public static List<SteelBoxColumnInput> HNj997UbymB(UIDocument uidocument_0)
	{
		List<SteelBoxColumnInput> list = new List<SteelBoxColumnInput>();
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
						SteelBoxColumnInput steelBoxColumnInput2 = XCF99O6mLCe(familyInstance, document);
						if (steelBoxColumnInput2 != null)
						{
							list.Add(steelBoxColumnInput2);
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private static SteelBoxColumnInput XCF99O6mLCe(object object_1, Document document_0)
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
		string string_ = (string)obj;
		string text = ((Element)object_1).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = ((Element)object_1).Name;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		num = sMF99q4Craa(symbol, "h", "H", "Height", "ChieuCao", "d", "Depth");
		num2 = sMF99q4Craa(symbol, "b", "B", "Width", "ChieuRong", "bf");
		num3 = sMF99q4Craa(symbol, "tw", "t_w", "WebThickness", "DayBung", "WallThickness", "t", "Thickness");
		num4 = sMF99q4Craa(symbol, "tf", "t_f", "FlangeThickness", "DayCanh", "WallThickness", "t", "Thickness");
		if (!(num > 0.0) || num2 <= 0.0 || num3 <= 0.0 || num4 <= 0.0)
		{
			M8T99gpssOm(string_, out var double_, out var double_2, out var double_3, out var double_4);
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
			num = 200.0;
		}
		if (!(num2 > 0.0))
		{
			num2 = 200.0;
		}
		if (!(num3 > 0.0))
		{
			num3 = 8.0;
		}
		if (!(num4 > 0.0))
		{
			num4 = 7.0;
		}
		double num5 = 3.0;
		Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM) ?? ((Element)object_1).LookupParameter("Length") ?? ((Element)object_1).LookupParameter("Height");
		if (parameter != null && parameter.HasValue)
		{
			num5 = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Meters);
		}
		string story = "Level 1";
		Parameter parameter2 = ((Element)object_1).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM) ?? ((Element)object_1).get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM);
		if (parameter2 != null && parameter2.HasValue && document_0.GetElement(parameter2.AsElementId()) is Level level)
		{
			story = level.Name;
		}
		return new SteelBoxColumnInput
		{
			ColumnName = text,
			Story = story,
			ComboName = "ULS_MAX",
			StationM = num5,
			ColumnHeightM = num5,
			MuX = 1.0,
			MuY = 2.0,
			EffectiveLengthX_M = num5 * 1.0,
			EffectiveLengthY_M = num5 * 2.0,
			SectionPresetName = $"Box {num:F0}x{num2:F0}x{num3:F1}x{num4:F1}",
			HeightMm = num,
			WidthMm = num2,
			WebThicknessMm = num3,
			FlangeThicknessMm = num4,
			AxialForceKn = -219.0,
			ShearForceXKn = 0.0,
			ShearForceYKn = 0.0,
			MajorMomentKnm = 11.25,
			MinorMomentKnm = 5.0,
			MaterialPresetName = "CCT38",
			FyMpa = 240.0,
			ElasticModulusMpa = 206000.0,
			ShearModulusMpa = 79000.0,
			GammaM = 1.05,
			GammaC = 0.9
		};
	}

	private static double sMF99q4Craa(Element element_0, params string[] names)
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

	private static void M8T99gpssOm(string string_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = 200.0;
		double_1 = 200.0;
		double_2 = 8.0;
		double_3 = 7.0;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		try
		{
			string[] array = string_0.ToUpper().Replace("BOX", "").Replace("SHS", "")
				.Replace("RHS", "")
				.Replace("HHS", "")
				.Trim()
				.Split(new char[3] { 'X', '*', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 4)
			{
				if (array.Length != 3)
				{
					if (array.Length == 2)
					{
						if (double.TryParse(array[0], out var result))
						{
							double_0 = result;
							double_1 = result;
						}
						if (double.TryParse(array[1], out var result2))
						{
							double_2 = result2;
							double_3 = result2;
						}
					}
				}
				else
				{
					if (double.TryParse(array[0], out var result3))
					{
						double_0 = result3;
					}
					if (double.TryParse(array[1], out var result4))
					{
						double_1 = result4;
					}
					if (double.TryParse(array[2], out var result5))
					{
						double_2 = result5;
						double_3 = result5;
					}
				}
			}
			else
			{
				if (double.TryParse(array[0], out var result6))
				{
					double_0 = result6;
				}
				if (double.TryParse(array[1], out var result7))
				{
					double_1 = result7;
				}
				if (double.TryParse(array[2], out var result8))
				{
					double_2 = result8;
				}
				if (double.TryParse(array[3], out var result9))
				{
					double_3 = result9;
				}
			}
		}
		catch
		{
		}
	}

	internal static bool eKVNw2QFyqSrVWDFrj5r()
	{
		return trGrI9QFIKo9kS6EmhV4 == null;
	}
}

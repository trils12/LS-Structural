using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThep;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class SteelColumnRevitReader
{
	private static object rpftyp6ekl0Uq7OdYlHF;

	public static List<SteelColumnInput> GXLx34jlmuh(UIDocument uidocument_0)
	{
		List<SteelColumnInput> list = new List<SteelColumnInput>();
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
						SteelColumnInput riey5ixNGhe67hhPi7S9 = SMEx3oPELPa(familyInstance, document);
						if (riey5ixNGhe67hhPi7S9 != null)
						{
							list.Add(riey5ixNGhe67hhPi7S9);
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private static SteelColumnInput SMEx3oPELPa(object object_1, Document document_0)
	{
		FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
		object obj;
		if (symbol != null)
		{
			obj = symbol.FamilyName;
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
		IL_0030:
		object obj2;
		string text = (string)obj2;
		string text2 = ((Element)object_1).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		if (string.IsNullOrWhiteSpace(text2))
		{
			text2 = ((Element)object_1).Name;
		}
		SteelColumnShapeType steelColumnShapeType = SteelColumnShapeType.IShape;
		string text4;
		string text3 = (text4 + " " + text).ToUpperInvariant();
		if (text3.Contains("PIPE") || text3.Contains("CHS") || text3.Contains("TRON") || text3.Contains("ỐNG") || text3.Contains("ONG") || text3.Contains("Ø"))
		{
			steelColumnShapeType = SteelColumnShapeType.PipeShape;
		}
		else if (text3.Contains("BOX") || text3.Contains("RHS") || text3.Contains("SHS") || text3.Contains("HỘP") || text3.Contains("HOP") || text3.Contains("TUBE"))
		{
			steelColumnShapeType = SteelColumnShapeType.BoxShape;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		bool bool_ = false;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		if (steelColumnShapeType != SteelColumnShapeType.PipeShape)
		{
			if (steelColumnShapeType != SteelColumnShapeType.BoxShape)
			{
				num = yS3x3k55yNO(symbol, "h", "H", "Height", "ChieuCao", "d", "Depth");
				num2 = yS3x3k55yNO(symbol, "b", "B", "bf", "Width", "ChieuRong", "FlangeWidth");
				num3 = yS3x3k55yNO(symbol, "tw", "t_w", "WebThickness", "DayBung");
				num4 = yS3x3k55yNO(symbol, "tf", "t_f", "FlangeThickness", "DayCanh");
				if (!(num > 0.0) || num2 <= 0.0)
				{
					MsYx3YpTUTf(text, out double_, out double_2, out double_3, out num2, out num3, out num4, out bool_);
				}
				else
				{
					double_ = num;
					double_2 = num;
					double_3 = num;
				}
			}
			else
			{
				num = yS3x3k55yNO(symbol, "h", "H", "Height", "ChieuCao", "d", "Depth");
				num2 = yS3x3k55yNO(symbol, "b", "B", "Width", "ChieuRong");
				num3 = yS3x3k55yNO(symbol, "tw", "t_w", "WebThickness", "DayBung", "t", "Thickness");
				num4 = yS3x3k55yNO(symbol, "tf", "t_f", "FlangeThickness", "DayCanh", "t", "Thickness");
				if (!(num > 0.0) || num2 <= 0.0 || num3 <= 0.0)
				{
					gYTx3FR4WSI(text, out num, out num2, out num3, out num4);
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
					num4 = num3;
				}
				double_ = (double_2 = (double_3 = num));
			}
		}
		else
		{
			double double_4 = yS3x3k55yNO(symbol, "D", "Diameter", "OD", "OuterDiameter", "DuongKinh", "d");
			double double_5 = yS3x3k55yNO(symbol, "t", "Thickness", "WallThickness", "DayThanh", "tw");
			if (!(double_4 > 0.0) || double_5 <= 0.0)
			{
				l3ox3ANECeK(text, out double_4, out double_5);
			}
			if (!(double_4 > 0.0))
			{
				double_4 = 219.1;
			}
			if (!(double_5 > 0.0))
			{
				double_5 = 8.0;
			}
			double_ = (double_2 = (double_3 = (num2 = double_4)));
			num3 = (num4 = double_5);
		}
		double num5 = 4.0;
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
		return new SteelColumnInput
		{
			ColumnName = text2,
			Story = story,
			ComboName = "ULS_MAX",
			StationM = num5,
			ColumnHeightM = num5,
			ShapeType = steelColumnShapeType,
			IsTapered = bool_,
			HeightBaseMm = ((double_ <= 0.0) ? 400.0 : double_),
			HeightTopMm = ((!(double_2 <= 0.0)) ? double_2 : ((double_ <= 0.0) ? 400.0 : double_)),
			HeightCheckMm = ((!(double_3 <= 0.0)) ? double_3 : ((double_2 <= 0.0) ? 400.0 : double_2)),
			FlangeWidthMm = ((num2 <= 0.0) ? 250.0 : num2),
			WebThicknessMm = ((num3 <= 0.0) ? 8.0 : num3),
			FlangeThicknessMm = ((num4 <= 0.0) ? 12.0 : num4),
			EffectiveLengthInPlaneM = num5 * 1.5,
			EffectiveLengthOutOfPlaneM = 2.0,
			AxialForceKn = 150.0,
			ShearForceKn = 50.0,
			MajorMomentKnm = 120.0,
			MinorMomentKnm = 0.0,
			BimomentKnm2 = 0.0,
			MaterialPresetName = "CCT38",
			FyMpa = 240.0,
			ElasticModulusMpa = 206000.0,
			GammaM = 1.05,
			GammaC = 0.95
		};
		IL_001c:
		text4 = (string)obj;
		if (symbol != null)
		{
			obj2 = symbol.Name;
			if (obj2 != null)
			{
				goto IL_0030;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = string.Empty;
		goto IL_0030;
	}

	private static double yS3x3k55yNO(Element element_0, params string[] names)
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

	private static void l3ox3ANECeK(string string_0, out double double_0, out double double_1)
	{
		double_0 = 219.1;
		double_1 = 8.0;
		try
		{
			string[] array = string_0.Replace("PIPE", "").Replace("CHS", "").Replace("Ø", "")
				.Replace("D", "")
				.Trim()
				.Split(new char[3] { 'x', 'X', '*' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= 2)
			{
				if (double.TryParse(array[0], out var result))
				{
					double_0 = result;
				}
				if (double.TryParse(array[1], out var result2))
				{
					double_1 = result2;
				}
			}
		}
		catch
		{
		}
	}

	private static void gYTx3FR4WSI(string string_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = 200.0;
		double_1 = 200.0;
		double_2 = 8.0;
		double_3 = 8.0;
		try
		{
			string[] array = string_0.Replace("BOX", "").Replace("RHS", "").Replace("SHS", "")
				.Trim()
				.Split(new char[3] { 'x', 'X', '*' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 3)
			{
				if (array.Length < 4)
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
					return;
				}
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
				}
				if (double.TryParse(array[3], out var result6))
				{
					double_3 = result6;
				}
			}
			else
			{
				if (double.TryParse(array[0], out var result7))
				{
					double_0 = result7;
				}
				if (double.TryParse(array[1], out var result8))
				{
					double_1 = result8;
				}
				if (double.TryParse(array[2], out var result9))
				{
					double_2 = result9;
					double_3 = result9;
				}
			}
		}
		catch
		{
		}
	}

	private static void MsYx3YpTUTf(string string_0, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5, out bool bool_0)
	{
		double_0 = 400.0;
		double_1 = 400.0;
		double_2 = 400.0;
		double_3 = 250.0;
		double_4 = 8.0;
		double_5 = 12.0;
		bool_0 = false;
		try
		{
			string[] array = string_0.Replace("H", "").Replace("I", "").Replace("PEB", "")
				.Trim()
				.Split(new char[3] { 'x', 'X', '*' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length < 4)
			{
				return;
			}
			string text = array[0].Trim();
			if (!text.Contains("~") && !text.Contains("-"))
			{
				if (double.TryParse(text, out var result))
				{
					double_0 = result;
					double_1 = result;
					double_2 = result;
				}
			}
			else
			{
				string[] array2 = text.Split(new char[2] { '~', '-' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length >= 2 && double.TryParse(array2[0], out var result2) && double.TryParse(array2[1], out var result3))
				{
					double_0 = result2;
					double_1 = result3;
					double_2 = Math.Max(result2, result3);
					bool_0 = true;
				}
			}
			if (double.TryParse(array[1], out var result4))
			{
				double_3 = result4;
			}
			if (double.TryParse(array[2], out var result5))
			{
				double_4 = result5;
			}
			if (double.TryParse(array[3], out var result6))
			{
				double_5 = result6;
			}
		}
		catch
		{
		}
	}

	internal static bool ReRsxw6eAADR4ouc4kUI()
	{
		return rpftyp6ekl0Uq7OdYlHF == null;
	}
}

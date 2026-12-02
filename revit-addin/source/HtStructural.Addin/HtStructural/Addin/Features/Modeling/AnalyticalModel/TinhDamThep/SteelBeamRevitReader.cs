using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class SteelBeamRevitReader
{
	internal static object k4Rofi6PCN9WHPBddhHG;

	public static List<SteelBeamInput> BT0xdaKyhKx(UIDocument uidocument_0)
	{
		if (uidocument_0?.Document != null)
		{
			Document document = uidocument_0.Document;
			List<SteelBeamInput> list = new List<SteelBeamInput>();
			foreach (ElementId elementId in uidocument_0.Selection.GetElementIds())
			{
				if (document.GetElement(elementId) is FamilyInstance { Category: not null } familyInstance && familyInstance.Category.Id.bqynAg4Pog4() == -2001320 && dQmxdKmZecI(familyInstance, out var swytZ4xA18xBKOrHK8jd_))
				{
					list.Add(swytZ4xA18xBKOrHK8jd_);
				}
			}
			return (from x in list
				orderby x.BeamName, x.ElementId
				select x).ToList();
		}
		return new List<SteelBeamInput>();
	}

	private static bool dQmxdKmZecI(object object_1, out SteelBeamInput steelBeamInput_0)
	{
		steelBeamInput_0 = null;
		FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
		if (symbol != null)
		{
			double num = EEMxdoOLROW(symbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
			double num2 = EEMxdoOLROW(symbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
			double num3 = EEMxdoOLROW(symbol, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS);
			double num4 = EEMxdoOLROW(symbol, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_FLANGETHICKNESS);
			num = ((num <= 0.0) ? AwYxdkQrgIZ(symbol, "h", "H", "Height", "Depth") : num);
			num2 = ((num2 <= 0.0) ? AwYxdkQrgIZ(symbol, "b", "B", "Width", "bf", "Bf") : num2);
			num3 = ((num3 <= 0.0) ? AwYxdkQrgIZ(symbol, "tw", "Tw", "Web Thickness", "Web Thickness at Mid") : num3);
			num4 = ((num4 <= 0.0) ? AwYxdkQrgIZ(symbol, "tf", "Tf", "Flange Thickness") : num4);
			if (!(num > 0.0) || num2 <= 0.0 || num3 <= 0.0 || num4 <= 0.0)
			{
				return false;
			}
			if (!(num <= 2.0 * num4) && !(num2 <= num3))
			{
				double num5 = 0.0;
				if (((Element)object_1).Location is LocationCurve locationCurve && locationCurve.Curve != null)
				{
					num5 = UnitUtils.ConvertFromInternalUnits(locationCurve.Curve.Length, UnitTypeId.Meters);
				}
				if (!(num5 > 0.0))
				{
					Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH);
					if (parameter != null && parameter.StorageType == StorageType.Double)
					{
						num5 = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Meters);
					}
				}
				num5 = ((num5 <= 0.0) ? 6.0 : num5);
				string text = ((symbol.FamilyName ?? string.Empty) + " " + (symbol.Name ?? string.Empty)).ToUpperInvariant();
				bool flag = text.Contains("WELD") || text.Contains("HAN") || text.Contains("TỔ HỢP") || text.Contains("TO HOP");
				steelBeamInput_0 = new SteelBeamInput
				{
					BeamName = $"{symbol.FamilyName} : {symbol.Name} [ID {((Element)object_1).Id.bqynAg4Pog4()}]",
					ElementId = ((Element)object_1).Id.bqynAg4Pog4(),
					HeightMm = num,
					FlangeWidthMm = num2,
					WebThicknessMm = num3,
					FlangeThicknessMm = num4,
					SpanM = num5,
					EffectiveLengthM = num5,
					SectionKind = ((!flag) ? SteelBeamSectionKind.Rolled : SteelBeamSectionKind.Welded),
					DoubleSidedFlangeWeld = true
				};
				cDSxdEd77Mf((Element)object_1, symbol, steelBeamInput_0);
				return true;
			}
			return false;
		}
		return false;
	}

	private static void cDSxdEd77Mf(Element element_0, Element element_1, SteelBeamInput steelBeamInput_0)
	{
		Document document = element_0.Document;
		ElementId elementId = drbxd4hNUeV(element_0) ?? drbxd4hNUeV(element_1);
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			elementId = element_1.GetMaterialIds(returnPaintMaterials: false).FirstOrDefault();
		}
		if (elementId == null || elementId == ElementId.InvalidElementId || !(document.GetElement(elementId) is Material material) || material.StructuralAssetId == ElementId.InvalidElementId || !(document.GetElement(material.StructuralAssetId) is PropertySetElement propertySetElement))
		{
			return;
		}
		StructuralAsset structuralAsset = propertySetElement.GetStructuralAsset();
		if (structuralAsset != null && structuralAsset.StructuralAssetClass == StructuralAssetClass.Metal)
		{
			if (!(structuralAsset.MinimumYieldStress <= 0.0))
			{
				steelBeamInput_0.FyMpa = structuralAsset.MinimumYieldStress / 1000000.0;
			}
			if (structuralAsset.YoungModulus != null && structuralAsset.YoungModulus.X > 0.0)
			{
				steelBeamInput_0.ElasticModulusMpa = structuralAsset.YoungModulus.X / 1000000.0;
			}
		}
	}

	private static ElementId drbxd4hNUeV(Element element_0)
	{
		Parameter parameter = element_0?.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
		if (parameter == null || parameter.StorageType != StorageType.ElementId)
		{
			return null;
		}
		return parameter.AsElementId();
	}

	private static double EEMxdoOLROW(Element element_0, BuiltInParameter builtInParameter_0)
	{
		Parameter parameter = element_0?.get_Parameter(builtInParameter_0);
		if (parameter == null || parameter.StorageType != StorageType.Double || !(parameter.AsDouble() > 1E-09))
		{
			return 0.0;
		}
		return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
	}

	private static double AwYxdkQrgIZ(Element element_0, params string[] names)
	{
		int num = 0;
		Parameter parameter;
		while (true)
		{
			if (num < names.Length)
			{
				string name = names[num];
				parameter = element_0.LookupParameter(name);
				if (parameter != null && parameter.StorageType == StorageType.Double && !(parameter.AsDouble() <= 1E-09))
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

	internal static bool Cahh3C6PieXQFvUc1ql5()
	{
		return k4Rofi6PCN9WHPBddhHG == null;
	}
}

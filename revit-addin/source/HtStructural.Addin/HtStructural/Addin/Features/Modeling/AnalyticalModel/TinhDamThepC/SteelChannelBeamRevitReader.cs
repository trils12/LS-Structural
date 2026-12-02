using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class SteelChannelBeamRevitReader
{
	private static object hpJeTP6TNYCP0mMwgpmM;

	public static List<SteelChannelBeamInput> ab5xgmWpGpV(UIDocument uidocument_0)
	{
		if (uidocument_0?.Document != null)
		{
			Document document = uidocument_0.Document;
			List<SteelChannelBeamInput> list = new List<SteelChannelBeamInput>();
			foreach (ElementId elementId in uidocument_0.Selection.GetElementIds())
			{
				if (document.GetElement(elementId) is FamilyInstance { Category: not null } familyInstance && familyInstance.Category.Id.bqynAg4Pog4() == -2001320 && Xesxgjo7TQ1(familyInstance, out var ksiyf1x1tf6ciTmjFwGW_))
				{
					list.Add(ksiyf1x1tf6ciTmjFwGW_);
				}
			}
			return (from x in list
				orderby x.BeamName, x.ElementId
				select x).ToList();
		}
		return new List<SteelChannelBeamInput>();
	}

	private static bool Xesxgjo7TQ1(object object_1, out SteelChannelBeamInput steelChannelBeamInput_0)
	{
		steelChannelBeamInput_0 = null;
		FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
		if (symbol == null)
		{
			return false;
		}
		double h = VJFxgTxYfJe(symbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
		double b = VJFxgTxYfJe(symbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
		double tw = VJFxgTxYfJe(symbol, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS);
		double num = VJFxgTxYfJe(symbol, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_FLANGETHICKNESS);
		h = ((h <= 0.0) ? tE8xg3UkvWW(symbol, "h", "H", "Height", "Depth", "d", "D") : h);
		b = ((b <= 0.0) ? tE8xg3UkvWW(symbol, "b", "B", "Width", "bf", "Bf") : b);
		tw = ((tw <= 0.0) ? tE8xg3UkvWW(symbol, "tw", "Tw", "t1", "T1", "Web Thickness") : tw);
		num = ((num <= 0.0) ? tE8xg3UkvWW(symbol, "tf", "Tf", "t2", "T2", "Flange Thickness") : num);
		if (h <= 0.0 || b <= 0.0 || tw <= 0.0 || num <= 0.0)
		{
			return false;
		}
		if (!(h > 2.0 * num) || !(b > tw))
		{
			return false;
		}
		double num2 = 0.0;
		if (((Element)object_1).Location is LocationCurve locationCurve && locationCurve.Curve != null)
		{
			num2 = UnitUtils.ConvertFromInternalUnits(locationCurve.Curve.Length, UnitTypeId.Meters);
		}
		if (!(num2 > 0.0))
		{
			Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH);
			if (parameter != null && parameter.StorageType == StorageType.Double)
			{
				num2 = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Meters);
			}
		}
		num2 = ((num2 <= 0.0) ? 4.0 : num2);
		string F2QbBvsUuR4 = symbol.Name ?? string.Empty;
		string sectionPresetName = "-- Tùy chỉnh (nhập tay) --";
		ChannelSectionPreset channelSectionPreset = SteelChannelPresetCatalog.Sections.FirstOrDefault((ChannelSectionPreset s) =>
		{
			if (s.Name.StartsWith("--"))
			{
				return false;
			}
			if (F2QbBvsUuR4.IndexOf(s.Name, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			return Math.Abs(s.HeightMm - h) < 1.0 && Math.Abs(s.FlangeWidthMm - b) < 1.0 && Math.Abs(s.WebThicknessMm - tw) < 0.5;
		});
		if (channelSectionPreset != null)
		{
			sectionPresetName = channelSectionPreset.Name;
		}
		steelChannelBeamInput_0 = new SteelChannelBeamInput
		{
			BeamName = $"{symbol.FamilyName} : {symbol.Name} [ID {((Element)object_1).Id.bqynAg4Pog4()}]",
			ElementId = ((Element)object_1).Id.bqynAg4Pog4(),
			HeightMm = h,
			FlangeWidthMm = b,
			WebThicknessMm = tw,
			FlangeThicknessMm = num,
			SpanM = num2,
			EffectiveLengthM = Math.Min(num2, 1.0),
			SectionPresetName = sectionPresetName,
			SectionKind = SteelChannelBeamSectionKind.Rolled
		};
		N6CxgNcJuom((Element)object_1, symbol, steelChannelBeamInput_0);
		return true;
	}

	private static void N6CxgNcJuom(Element element_0, Element element_1, SteelChannelBeamInput steelChannelBeamInput_0)
	{
		Document document = element_0.Document;
		ElementId elementId = sbQxgcYH6G0(element_0) ?? sbQxgcYH6G0(element_1);
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			elementId = element_1.GetMaterialIds(returnPaintMaterials: false).FirstOrDefault();
		}
		if (!(elementId == null) && !(elementId == ElementId.InvalidElementId) && document.GetElement(elementId) is Material material)
		{
			string DLqbBGHnT0f = material.Name ?? string.Empty;
			SteelChannelMaterialPreset steelChannelMaterialPreset2 = SteelChannelPresetCatalog.Materials.FirstOrDefault((SteelChannelMaterialPreset m) => !m.Name.StartsWith("--") && DLqbBGHnT0f.IndexOf(m.Name, StringComparison.OrdinalIgnoreCase) >= 0);
			if (steelChannelMaterialPreset2 != null)
			{
				steelChannelBeamInput_0.MaterialPresetName = steelChannelMaterialPreset2.Name;
				steelChannelBeamInput_0.FyMpa = steelChannelMaterialPreset2.FyMpa;
				steelChannelBeamInput_0.ElasticModulusMpa = steelChannelMaterialPreset2.ElasticModulusMpa;
				steelChannelBeamInput_0.GammaM = steelChannelMaterialPreset2.GammaM;
				steelChannelBeamInput_0.GammaC = steelChannelMaterialPreset2.GammaC;
			}
		}
	}

	private static ElementId sbQxgcYH6G0(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
		if (parameter == null || parameter.StorageType != StorageType.ElementId)
		{
			return null;
		}
		return parameter.AsElementId();
	}

	private static double VJFxgTxYfJe(Element element_0, BuiltInParameter builtInParameter_0)
	{
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		if (parameter == null || parameter.StorageType != StorageType.Double)
		{
			return 0.0;
		}
		return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
	}

	private static double tE8xg3UkvWW(Element element_0, params string[] parameterNames)
	{
		foreach (string name in parameterNames)
		{
			Parameter parameter = element_0.LookupParameter(name);
			if (parameter != null && parameter.StorageType == StorageType.Double)
			{
				return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
			}
		}
		return 0.0;
	}

	internal static bool FFjJL66TcP9clspMMC0e()
	{
		return hpJeTP6TNYCP0mMwgpmM == null;
	}
}

using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class SteelBoxBeamRevitReader
{
	public static List<SteelBoxBeamInput> cq8xEDB5gUf(UIDocument uidocument_0)
	{
		List<SteelBoxBeamInput> list = new List<SteelBoxBeamInput>();
		if (uidocument_0 == null || uidocument_0.Document == null)
		{
			return list;
		}
		Document document = uidocument_0.Document;
		foreach (ElementId elementId in uidocument_0.Selection.GetElementIds())
		{
			if (!(document.GetElement(elementId) is FamilyInstance { Category: not null } familyInstance) || !(familyInstance.Category.Id == new ElementId(BuiltInCategory.OST_StructuralFraming)))
			{
				continue;
			}
			FamilySymbol symbol = familyInstance.Symbol;
			if (symbol == null)
			{
				continue;
			}
			double val = 100.0;
			double val2 = 100.0;
			double val3 = 6.0;
			double val4 = 6.0;
			Parameter parameter = ((Element)symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT) ?? symbol.LookupParameter("h") ?? symbol.LookupParameter("H") ?? symbol.LookupParameter("Height") ?? symbol.LookupParameter("d");
			Parameter parameter2 = ((Element)symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH) ?? symbol.LookupParameter("b") ?? symbol.LookupParameter("B") ?? symbol.LookupParameter("Width");
			Parameter parameter3 = symbol.LookupParameter("t") ?? symbol.LookupParameter("T") ?? symbol.LookupParameter("Thickness");
			Parameter parameter4 = symbol.LookupParameter("tw") ?? symbol.LookupParameter("Tw") ?? symbol.LookupParameter("Web Thickness") ?? parameter3;
			Parameter parameter5 = symbol.LookupParameter("tf") ?? symbol.LookupParameter("Tf") ?? symbol.LookupParameter("Flange Thickness") ?? parameter3;
			if (parameter != null && parameter.HasValue)
			{
				val = parameter.AsDouble() * 304.8;
			}
			if (parameter2 != null && parameter2.HasValue)
			{
				val2 = parameter2.AsDouble() * 304.8;
			}
			if (parameter4 != null && parameter4.HasValue)
			{
				val3 = parameter4.AsDouble() * 304.8;
			}
			if (parameter5 != null && parameter5.HasValue)
			{
				val4 = parameter5.AsDouble() * 304.8;
			}
			double val5 = 3.0;
			Parameter parameter6 = familyInstance.LookupParameter("Length") ?? familyInstance.LookupParameter("Chiều dài");
			if (parameter6 != null && parameter6.HasValue)
			{
				val5 = parameter6.AsDouble() * 0.3048;
			}
			string beamName = familyInstance.Name + " [" + symbol.Name + "]";
			string story = "---";
			Parameter parameter7 = ((Element)familyInstance).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
			if (parameter7 != null && parameter7.HasValue)
			{
				Element element = document.GetElement(parameter7.AsElementId());
				if (element != null)
				{
					story = element.Name;
				}
			}
			SteelBoxBeamInput item = new SteelBoxBeamInput
			{
				BeamName = beamName,
				Story = story,
				ComboName = "ULS_01",
				SpanM = Math.Max(0.5, val5),
				EffectiveLengthM = Math.Max(0.5, val5),
				HeightMm = Math.Max(10.0, val),
				WidthMm = Math.Max(10.0, val2),
				WebThicknessMm = Math.Max(1.0, val3),
				FlangeThicknessMm = Math.Max(1.0, val4),
				AxialForceKn = 5.0,
				ShearForceKn = 7.0,
				MajorMomentKnm = 20.0,
				MinorMomentKnm = 3.0,
				MaterialPresetName = "CCT38",
				FyMpa = 240.0,
				GammaM = 1.05,
				GammaC = 0.95
			};
			list.Add(item);
		}
		return list;
	}
}

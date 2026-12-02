using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class BeamColumnMomentRevitReader
{
	private static object CovrhJ6xa36gbU8P1sJ2;

	public static void QXUxrZv3avW(UIDocument uidocument_0, BeamColumnMomentDesignInput beamColumnMomentDesignInput_0)
	{
		if (uidocument_0 == null || beamColumnMomentDesignInput_0 == null)
		{
			return;
		}
		Document document = uidocument_0.Document;
		ICollection<ElementId> elementIds = uidocument_0.Selection.GetElementIds();
		if (elementIds == null || elementIds.Count == 0)
		{
			throw new InvalidOperationException("Hay chon it nhat mot Dam thep hoac Cot thep trong mo hinh Revit.");
		}
		FamilyInstance familyInstance = null;
		FamilyInstance familyInstance2 = null;
		foreach (ElementId item in elementIds)
		{
			if (!(document.GetElement(item) is FamilyInstance { Category: { } category } familyInstance3))
			{
				continue;
			}
			if (category.Id.bqynAg4Pog4() != -2001320 || familyInstance != null)
			{
				if (category.Id.bqynAg4Pog4() == -2001330 && familyInstance2 == null)
				{
					familyInstance2 = familyInstance3;
				}
			}
			else
			{
				familyInstance = familyInstance3;
			}
		}
		if (familyInstance != null)
		{
			ea1xrPqx0wH(familyInstance, beamColumnMomentDesignInput_0);
		}
		if (familyInstance2 != null)
		{
			wCvxrRWaFBP(familyInstance2, beamColumnMomentDesignInput_0);
		}
	}

	private static void ea1xrPqx0wH(object object_1, BeamColumnMomentDesignInput beamColumnMomentDesignInput_0)
	{
		FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
		object obj;
		if (symbol != null)
		{
			obj = symbol.Name;
			if (obj != null)
			{
				goto IL_0018;
			}
		}
		else
		{
			obj = null;
		}
		obj = ((Element)object_1).Name;
		goto IL_0018;
		IL_0018:
		beamColumnMomentDesignInput_0.BeamName = (string)obj;
		FamilySymbol symbol2 = ((FamilyInstance)object_1).Symbol;
		if (symbol2 != null)
		{
			double num = EbrxrJgDRY8(symbol2, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, "h", "Height", "d", "Depth");
			double num2 = EbrxrJgDRY8(symbol2, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, "b", "Width", "bf");
			double num3 = EbrxrJgDRY8(symbol2, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS, "tw", "Web Thickness", "t", "WebThickness");
			double num4 = EbrxrJgDRY8(symbol2, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_FLANGETHICKNESS, "tf", "Flange Thickness", "FlangeThickness");
			if (!(num <= 0.0))
			{
				beamColumnMomentDesignInput_0.BeamHeightMm = Math.Round(num, 1);
			}
			if (!(num2 <= 0.0))
			{
				beamColumnMomentDesignInput_0.BeamFlangeWidthMm = Math.Round(num2, 1);
			}
			if (!(num3 <= 0.0))
			{
				beamColumnMomentDesignInput_0.BeamWebThicknessMm = Math.Round(num3, 1);
			}
			if (!(num4 <= 0.0))
			{
				beamColumnMomentDesignInput_0.BeamFlangeThicknessMm = Math.Round(num4, 1);
			}
		}
	}

	private static void wCvxrRWaFBP(object object_1, BeamColumnMomentDesignInput beamColumnMomentDesignInput_0)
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
				goto IL_0016;
			}
		}
		obj = ((Element)object_1).Name;
		goto IL_0016;
		IL_0016:
		beamColumnMomentDesignInput_0.ColumnName = (string)obj;
		FamilySymbol symbol2 = ((FamilyInstance)object_1).Symbol;
		if (symbol2 != null)
		{
			double num = EbrxrJgDRY8(symbol2, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, "h", "Height", "d", "Depth");
			double num2 = EbrxrJgDRY8(symbol2, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, "b", "Width", "bf");
			double num3 = EbrxrJgDRY8(symbol2, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS, "tw", "Web Thickness", "t", "WebThickness");
			double num4 = EbrxrJgDRY8(symbol2, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_FLANGETHICKNESS, "tf", "Flange Thickness", "FlangeThickness");
			if (!(num <= 0.0))
			{
				beamColumnMomentDesignInput_0.ColHeightMm = Math.Round(num, 1);
			}
			if (!(num2 <= 0.0))
			{
				beamColumnMomentDesignInput_0.ColFlangeWidthMm = Math.Round(num2, 1);
			}
			if (!(num3 <= 0.0))
			{
				beamColumnMomentDesignInput_0.ColWebThicknessMm = Math.Round(num3, 1);
			}
			if (!(num4 <= 0.0))
			{
				beamColumnMomentDesignInput_0.ColFlangeThicknessMm = Math.Round(num4, 1);
			}
		}
	}

	private static double EbrxrJgDRY8(Element element_0, BuiltInParameter builtInParameter_0, params string[] paramNames)
	{
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		if (parameter == null || !parameter.HasValue || parameter.StorageType != StorageType.Double)
		{
			foreach (string name in paramNames)
			{
				parameter = element_0.LookupParameter(name);
				if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
				{
					return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
				}
			}
			return 0.0;
		}
		return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
	}

	internal static bool mkV5oh6xKdKEDqCLYQx5()
	{
		return CovrhJ6xa36gbU8P1sJ2 == null;
	}
}

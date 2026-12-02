using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class BeamSpliceRevitReader
{
	internal static object LOcfL26MLSeP7Q8f2CnB;

	public static void Iy3xJwxVAaJ(UIDocument uidocument_0, BeamSplicePlateDesignInput beamSplicePlateDesignInput_0)
	{
		if (uidocument_0 == null || beamSplicePlateDesignInput_0 == null)
		{
			return;
		}
		Document document = uidocument_0.Document;
		ICollection<ElementId> elementIds = uidocument_0.Selection.GetElementIds();
		if (elementIds == null || elementIds.Count == 0)
		{
			throw new InvalidOperationException("Hay chon it nhat mot Dam thep hoac Keo thep trong mo hinh Revit.");
		}
		FamilyInstance familyInstance = null;
		foreach (ElementId item in elementIds)
		{
			if (document.GetElement(item) is FamilyInstance { Category: { } category } familyInstance2 && category.Id.bqynAg4Pog4() == -2001320)
			{
				familyInstance = familyInstance2;
				break;
			}
		}
		if (familyInstance != null)
		{
			AhwxJQYrEgs(familyInstance, beamSplicePlateDesignInput_0);
			RskxJ6eYC5m(familyInstance, beamSplicePlateDesignInput_0);
		}
	}

	private static void AhwxJQYrEgs(object object_1, BeamSplicePlateDesignInput beamSplicePlateDesignInput_0)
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
		beamSplicePlateDesignInput_0.BeamName = (string)obj;
		FamilySymbol symbol2 = ((FamilyInstance)object_1).Symbol;
		if (symbol2 != null)
		{
			double num = U7vxJrJCSLa(symbol2, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, "h", "Height", "d", "Depth");
			double num2 = U7vxJrJCSLa(symbol2, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, "b", "Width", "bf");
			double num3 = U7vxJrJCSLa(symbol2, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS, "tw", "Web Thickness", "t", "WebThickness");
			double num4 = U7vxJrJCSLa(symbol2, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_FLANGETHICKNESS, "tf", "Flange Thickness", "FlangeThickness");
			if (num > 0.0)
			{
				beamSplicePlateDesignInput_0.BeamHeightMm = Math.Round(num, 1);
			}
			if (num2 > 0.0)
			{
				beamSplicePlateDesignInput_0.BeamFlangeWidthMm = Math.Round(num2, 1);
			}
			if (!(num3 <= 0.0))
			{
				beamSplicePlateDesignInput_0.BeamWebThicknessMm = Math.Round(num3, 1);
			}
			if (num4 > 0.0)
			{
				beamSplicePlateDesignInput_0.BeamFlangeThicknessMm = Math.Round(num4, 1);
			}
		}
	}

	private static void RskxJ6eYC5m(Element element_0, BeamSplicePlateDesignInput beamSplicePlateDesignInput_0)
	{
		if (element_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
		{
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
			double num = endPoint2.X - endPoint.X;
			double num2 = endPoint2.Y - endPoint.Y;
			double value = endPoint2.Z - endPoint.Z;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (num3 > 0.0001)
			{
				double num4 = Math.Abs(value) / num3;
				beamSplicePlateDesignInput_0.BeamSlopePercent = Math.Round(num4 * 100.0, 1);
			}
		}
	}

	private static double U7vxJrJCSLa(Element element_0, BuiltInParameter builtInParameter_0, params string[] paramNames)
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

	internal static bool dxD64i6MCyy4WuB19jd1()
	{
		return LOcfL26MLSeP7Q8f2CnB == null;
	}
}

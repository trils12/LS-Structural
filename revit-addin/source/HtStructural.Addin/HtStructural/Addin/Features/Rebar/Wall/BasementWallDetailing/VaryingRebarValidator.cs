using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal static class VaryingRebarValidator
{
	internal static object FGbrP4QlBl03K2EuYE0I;

	public static string Y5ZeH1atavL(object object_1, RebarShapeDrivenAccessor rebarShapeDrivenAccessor_0)
	{
		if (object_1 == null)
		{
			throw new ArgumentNullException("rebar");
		}
		if (rebarShapeDrivenAccessor_0 == null)
		{
			throw new ArgumentNullException("accessor");
		}
		rebarShapeDrivenAccessor_0.UseRebarConstraintsToProduceVaryingBars = true;
		return "UseRebarConstraintsToProduceVaryingBars";
	}

	public static bool Validate(Document document, Rebar rebar, out string message)
	{
		if (document != null)
		{
			if (rebar == null)
			{
				throw new ArgumentNullException("rebar");
			}
			document.Regenerate();
			bool flag = X8geH7Ir3Jt(rebar);
			bool hasVariableLengthBars = rebar.HasVariableLengthBars;
			message = $"HasVariableLengthBars={hasVariableLengthBars}; geometryVaries={flag}";
			return hasVariableLengthBars & flag;
		}
		throw new ArgumentNullException("document");
	}

	private static bool X8geH7Ir3Jt(Rebar rebar_0)
	{
		List<double> list = new List<double>();
		for (int i = 0; i < rebar_0.NumberOfBarPositions; i++)
		{
			if (!rebar_0.DoesBarExistAtPosition(i))
			{
				continue;
			}
			IList<Curve> transformedCenterlineCurves = rebar_0.GetTransformedCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, i);
			if (transformedCenterlineCurves != null && transformedCenterlineCurves.Count != 0)
			{
				list.Add(transformedCenterlineCurves.Sum((Curve c) => c.Length));
			}
		}
		if (list.Count >= 2)
		{
			return list.Max() - list.Min() > 0.0032808398950131233;
		}
		return false;
	}

	internal static bool aTsZXrQlGOet6ePVHx0P()
	{
		return FGbrP4QlBl03K2EuYE0I == null;
	}
}

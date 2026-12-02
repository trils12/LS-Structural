using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

internal sealed class FloorStationRangeCalculator
{
	private static object i5A1rlQlPdcb8Kxx0CWc;

	public void E7eeHrquX6h(IList<Curve> ilist_0, XYZ xyz_0, XYZ xyz_1, out double double_0, out double double_1)
	{
		List<double> list = (from p in FloorBoundaryAnalyzer.jEaesDY7GQZ(ilist_0)
			select (p - xyz_0).DotProduct(xyz_1)).ToList();
		if (list.Count == 0)
		{
			throw new InvalidOperationException("Khong tinh duoc station range cua Floor.");
		}
		double_0 = list.Min();
		double_1 = list.Max();
	}

	public FloorChord DsOeHXxZS5m(IList<Curve> ilist_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1)
	{
		XYZ PiERFAPie98 = new XYZ(xyz_0.X, xyz_0.Y, double_1) + double_0 * xyz_2;
		Line geometryObject_ = Line.CreateUnbound(PiERFAPie98, xyz_1);
		List<XYZ> list = new List<XYZ>();
		foreach (Curve item in ilist_0)
		{
			List<XYZ> list2 = item.nHrnp71Eh1Q(geometryObject_);
			if (list2 == null || list2.Count == 0)
			{
				continue;
			}
			foreach (XYZ SKrRFdUZtvX in list2)
			{
				if (SKrRFdUZtvX != null && list.All((XYZ existing) => existing.DistanceTo(SKrRFdUZtvX) > 1E-06))
				{
					list.Add(SKrRFdUZtvX);
				}
			}
		}
		if (list.Count >= 2)
		{
			List<XYZ> source = list.OrderBy((XYZ p) => (p - PiERFAPie98).DotProduct(xyz_1)).ToList();
			return new FloorChord
			{
				Start = source.First(),
				End = source.Last(),
				Station = double_0
			};
		}
		return null;
	}

	internal static bool iGRSgCQlRTUE39iZ954g()
	{
		return i5A1rlQlPdcb8Kxx0CWc == null;
	}
}

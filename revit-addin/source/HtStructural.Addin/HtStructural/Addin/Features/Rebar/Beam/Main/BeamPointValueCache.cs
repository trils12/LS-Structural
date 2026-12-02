using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

internal static class BeamPointValueCache
{
	private static readonly Dictionary<BeamPointCacheKey, double> iIvntvUfOwH;

	internal static object JXo47DwsjLnoxbcvKEPm;

	public static void Clear()
	{
		iIvntvUfOwH.Clear();
	}

	public static double qV5ntb4a1ZD(ElementId elementId_0, XYZ xyz_0, bool bool_0, Func<double> func_0)
	{
		if (!(elementId_0 == null))
		{
			BeamPointCacheKey key = new BeamPointCacheKey(elementId_0, xyz_0, bool_0);
			if (!iIvntvUfOwH.TryGetValue(key, out var value))
			{
				double num = func_0();
				iIvntvUfOwH[key] = num;
				return num;
			}
			return value;
		}
		return func_0();
	}

	static BeamPointValueCache()
	{
		iIvntvUfOwH = new Dictionary<BeamPointCacheKey, double>();
	}

	internal static bool YwTLIOwsNdPAGTyIxjG1()
	{
		return JXo47DwsjLnoxbcvKEPm == null;
	}
}

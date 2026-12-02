using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.Management;

public class LicenseCommandAvailability : IExternalCommandAvailability
{
	private static bool? sNUn3IcXhYB;

	private static DateTime wm0n3yETRm6;

	private static readonly TimeSpan rcPn3S9RA25;

	private static readonly object X3Hn3WfUL7B;

	internal static object GALIKthE6JoxTXsf2sHN;

	public bool IsCommandAvailable(UIApplication uiapplication_0, CategorySet categorySet_0)
	{
#if DEBUG
		// Debug build: skip the license gate so every ribbon button is always enabled for testing.
		return true;
#else
		lock (X3Hn3WfUL7B)
		{
			if (!sNUn3IcXhYB.HasValue || !(DateTime.Now - wm0n3yETRm6 < rcPn3S9RA25))
			{
				bool result;
				sNUn3IcXhYB = (result = LicenseGuard.BjWnYDo19to(bool_1: false, bool_2: true, out var _));
				wm0n3yETRm6 = DateTime.Now;
				return result;
			}
			return sNUn3IcXhYB.Value;
		}
#endif
	}

	public static void zQcn3fGe0is()
	{
		lock (X3Hn3WfUL7B)
		{
			sNUn3IcXhYB = null;
			wm0n3yETRm6 = DateTime.MinValue;
		}
	}

	static LicenseCommandAvailability()
	{
		wm0n3yETRm6 = DateTime.MinValue;
		rcPn3S9RA25 = TimeSpan.FromSeconds(1.0);
		X3Hn3WfUL7B = new object();
	}

	internal static bool hJ2hIEhEr0xrJrrPtZJ6()
	{
		return GALIKthE6JoxTXsf2sHN == null;
	}
}

using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public class StairFamilyLoadOptions : IFamilyLoadOptions
{
	internal static object S8T5norLBtGLZJpqFdOS;

	public bool OnFamilyFound(bool bool_0, out bool bool_1)
	{
		bool_1 = true;
		return true;
	}

	public bool OnSharedFamilyFound(Family family_0, bool bool_0, out FamilySource familySource_0, out bool bool_1)
	{
		familySource_0 = FamilySource.Family;
		bool_1 = true;
		return true;
	}

	internal static bool v1qX8prLGUbbKaqIiUX9()
	{
		return S8T5norLBtGLZJpqFdOS == null;
	}
}

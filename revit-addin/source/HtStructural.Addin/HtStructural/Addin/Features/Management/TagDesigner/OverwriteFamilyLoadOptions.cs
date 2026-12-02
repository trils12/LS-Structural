using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.TagDesigner;

using Family = Autodesk.Revit.DB.Family;

public class OverwriteFamilyLoadOptions : IFamilyLoadOptions
{
	private static object sLh2imwyoaDLHbYuLy1t;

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

	internal static bool m5SgLNwykhuTTG8wUHrd()
	{
		return sLh2imwyoaDLHbYuLy1t == null;
	}
}

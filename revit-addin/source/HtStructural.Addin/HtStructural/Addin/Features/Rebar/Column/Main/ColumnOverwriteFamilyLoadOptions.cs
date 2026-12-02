using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnOverwriteFamilyLoadOptions : IFamilyLoadOptions
{
	internal static object jMe4JtwOiOYh7rAwDi0y;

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

	internal static bool GEhZPvwOe5Elsne5dTZJ()
	{
		return jMe4JtwOiOYh7rAwDi0y == null;
	}
}

using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Unsorted;

public class ProjectDocumentAvailability : IExternalCommandAvailability
{
	internal static object bDZR2xhEiko88ZjESPeU;

	public bool IsCommandAvailable(UIApplication uiapplication_0, CategorySet categorySet_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		if (activeUIDocument != null)
		{
			return !activeUIDocument.Document.IsFamilyDocument;
		}
		return false;
	}

	internal static bool leHWWdhEeqmB2rRRXcLu()
	{
		return bDZR2xhEiko88ZjESPeU == null;
	}
}

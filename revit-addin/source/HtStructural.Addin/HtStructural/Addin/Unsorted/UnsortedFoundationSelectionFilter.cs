using System.Reflection;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Unsorted;

public class UnsortedFoundationSelectionFilter : ISelectionFilter
{
	private static object zGXx9BQnk1IPhiOLlNqe;

	public bool AllowElement(Element element_0)
	{
		if (element_0.Category != null)
		{
			return bIaiwY9nC7u(element_0.Category.Id) == -2001300L;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	private long bIaiwY9nC7u(ElementId elementId_0)
	{
		try
		{
			PropertyInfo property = elementId_0.GetType().GetProperty("Value");
			if (property != null)
			{
				return (long)property.GetValue(elementId_0);
			}
			PropertyInfo property2 = elementId_0.GetType().GetProperty("IntegerValue");
			if (property2 != null)
			{
				return (int)property2.GetValue(elementId_0);
			}
		}
		catch
		{
		}
		return -1L;
	}

	internal static bool y2njsnQnAhMerQQ0idgD()
	{
		return zGXx9BQnk1IPhiOLlNqe == null;
	}
}

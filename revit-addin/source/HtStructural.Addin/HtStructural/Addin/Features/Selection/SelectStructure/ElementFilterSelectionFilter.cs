using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Selection.SelectStructure;

public class ElementFilterSelectionFilter : ISelectionFilter
{
	private readonly ElementMulticategoryFilter VB8npHST0wZ;

	internal static object QAgm9Mwnhl3KleivunCs;

	public ElementFilterSelectionFilter(ICollection<ElementId> icollection_0)
	{
		if (icollection_0 == null || icollection_0.Count == 0)
		{
			VB8npHST0wZ = null;
		}
		else
		{
			VB8npHST0wZ = new ElementMulticategoryFilter(icollection_0);
		}
	}

	public bool AllowElement(Element element_0)
	{
		if (VB8npHST0wZ != null)
		{
			return VB8npHST0wZ.PassesFilter(element_0);
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool Nh22plwnwWYaVdI06GMA()
	{
		return QAgm9Mwnhl3KleivunCs == null;
	}
}

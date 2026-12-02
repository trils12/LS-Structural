using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Selection.SelectElement2D;

public class MatchFunctionSelectionFilter : ISelectionFilter
{
	private readonly Func<Element, bool> VfLnd4kNMBv;

	private static object buCB0HwnM8N9wYTAQ1Od;

	public MatchFunctionSelectionFilter(Func<Element, bool> func_1)
	{
		VfLnd4kNMBv = func_1 ?? throw new ArgumentNullException("matchFunction");
	}

	public bool AllowElement(Element element_0)
	{
		if (element_0 == null)
		{
			return false;
		}
		return VfLnd4kNMBv(element_0);
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return true;
	}

	internal static bool SE8ycFwn9EHh2PVYpWog()
	{
		return buCB0HwnM8N9wYTAQ1Od == null;
	}
}

using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public class Section2DElementSelectionFilter : ISelectionFilter
{
	private readonly Section2DCategory? o5gCJBGnlp4;

	internal static object gSwYWxwEYCWbFLbgIkC6;

	public Section2DElementSelectionFilter(Section2DCategory? nullable_1 = null)
	{
		o5gCJBGnlp4 = nullable_1;
	}

	public bool AllowElement(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		long num = element_0.Category.Id.bqynAg4Pog4();
		if (o5gCJBGnlp4.HasValue)
		{
			switch (o5gCJBGnlp4.Value)
			{
			case Section2DCategory.Beam:
				return num == -2001320L;
			case Section2DCategory.Column:
				return num == -2001330L;
			case Section2DCategory.Wall:
				return num == -2000011L;
			case Section2DCategory.Foundation:
				return Section2DElementCollector.iPaCJ6ChkR9(element_0);
			}
		}
		if (num == -2001320L || num == -2001330L || num == -2000011L)
		{
			return true;
		}
		return Section2DElementCollector.iPaCJ6ChkR9(element_0);
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool fd1ohtwEdBrDj8uMckfU()
	{
		return gSwYWxwEYCWbFLbgIkC6 == null;
	}
}

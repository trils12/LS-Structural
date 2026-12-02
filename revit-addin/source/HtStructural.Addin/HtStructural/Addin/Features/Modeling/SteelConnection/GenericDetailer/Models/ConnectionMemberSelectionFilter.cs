using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal class ConnectionMemberSelectionFilter : ISelectionFilter
{
	internal static object U7JT91rMnVrV8OD5MVAj;

	public bool AllowElement(Element element_0)
	{
		if (element_0?.Category != null)
		{
			long num = element_0.Category.Id.bqynAg4Pog4();
			if (num == -2001330L)
			{
				return true;
			}
			return num == -2001320L;
		}
		return false;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		return false;
	}

	internal static bool B1c6c7rMs4C0T0n2svTB()
	{
		return U7JT91rMnVrV8OD5MVAj == null;
	}
}

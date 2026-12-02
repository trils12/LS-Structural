using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreatePanel.UI;

public class PanelFaceSelectionFilter : ISelectionFilter
{
	private Document b86jdKhAxHo;

	private static object CWaC3g67vgg5dW8TlWfb;

	public PanelFaceSelectionFilter(Document document_1)
	{
		b86jdKhAxHo = document_1;
	}

	public bool AllowElement(Element element_0)
	{
		return true;
	}

	public bool AllowReference(Reference reference_0, XYZ xyz_0)
	{
		Element element = b86jdKhAxHo.GetElement(reference_0);
		if (element == null || !(element.GetGeometryObjectFromReference(reference_0) is PlanarFace))
		{
			return false;
		}
		return true;
	}

	internal static bool KJfREr67B8Pe5RdlQMbt()
	{
		return CWaC3g67vgg5dW8TlWfb == null;
	}
}

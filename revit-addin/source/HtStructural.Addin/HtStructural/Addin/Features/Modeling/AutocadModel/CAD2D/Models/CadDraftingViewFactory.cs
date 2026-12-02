using System;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;

internal static class CadDraftingViewFactory
{
	internal static object QjiprCrs8jKdmM5U68cS;

	public static ViewDrafting Create(Document doc, CadFrame frame, CadSettings settings)
	{
		ViewFamilyType viewFamilyType = (string.IsNullOrEmpty(settings.DraftingTypeUniqueId) ? new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType t) => t.ViewFamily == ViewFamily.Drafting) : (doc.GetElement(settings.DraftingTypeUniqueId) as ViewFamilyType));
		if (viewFamilyType == null || viewFamilyType.ViewFamily != ViewFamily.Drafting)
		{
			throw new InvalidOperationException("Khong co Drafting View Type hop le.");
		}
		ViewDrafting viewDrafting = ViewDrafting.Create(doc, viewFamilyType.Id);
		viewDrafting.Name = "CAD - " + frame.ViewName;
		viewDrafting.Scale = (settings.AutoFit ? CadScaleFitter.AutoFit(frame.WidthMm, frame.HeightMm, settings) : frame.RequestedScale);
		return viewDrafting;
	}

	internal static bool YcWv83rs5poe3xDi3KjT()
	{
		return QjiprCrs8jKdmM5U68cS == null;
	}
}

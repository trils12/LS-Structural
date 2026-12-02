using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.ViewModels;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "FoundationGridDim", Text = "Dim Móng", Tooltip = "Tạo kích thước định vị móng với hệ lưới trục X, Y", Panel = "Dimension", Order = 12)]
public class FoundationGridDimCommand : IExternalCommand
{
	private static object mwXtHPw3l7UoZqZfHIJm;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				Document document = activeUIDocument.Document;
				ViewType viewType = document.ActiveView.ViewType;
				if (viewType == ViewType.EngineeringPlan || viewType == ViewType.FloorPlan)
				{
					FoundationDimViewModel foundationDimViewModel = new FoundationDimViewModel(activeUIDocument, document);
					while (foundationDimViewModel.g7tHlqvuTl2())
					{
						switch (foundationDimViewModel.PendingAction)
						{
						case FoundationDimAction.DimAll:
							foundationDimViewModel.LrkHl7d1lFb();
							break;
						case FoundationDimAction.PickAndDim:
							foundationDimViewModel.VP0HlOgINcC();
							break;
						default:
							return Result.Succeeded;
						}
					}
					return Result.Succeeded;
				}
				TaskDialog.Show(Strings.Common_Msg_DimFoundationGrid, Strings.Common_Msg_OnlyFloorPlanView);
				return Result.Cancelled;
			}
			string_0 = Strings.Common_Msg_NoDocOpen;
			return Result.Cancelled;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool PhyNLOw3MIRtNDwUA67O()
	{
		return mwXtHPw3l7UoZqZfHIJm == null;
	}
}

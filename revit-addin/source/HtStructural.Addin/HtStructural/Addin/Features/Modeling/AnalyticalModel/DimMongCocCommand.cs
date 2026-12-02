using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Annotation.Dimension.Foundation;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "DimMongCoc", Text = "Dim Cọc", Tooltip = "Tạo kích thước móng cọc", Panel = "Dimension", Order = 17)]
public class DimMongCocCommand : IExternalCommand
{
	private static object riuDqxw3CmDxj2sgVEIK;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
				if (activeUIDocument == null)
				{
					string_0 = Strings.Common_Msg_NoDocOpen;
					return Result.Cancelled;
				}
				Document document = activeUIDocument.Document;
				ViewType viewType = document.ActiveView.ViewType;
				if (viewType != ViewType.EngineeringPlan && viewType != ViewType.FloorPlan)
				{
					TaskDialog.Show(Strings.Common_Msg_DimFoundation, Strings.Common_Msg_OnlyFloorPlanView);
					return Result.Cancelled;
				}
				new FoundationDimensionViewModel(activeUIDocument, document).mwFHeIX13Eu();
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool GY82Zrw3iTKKRgMWjTGH()
	{
		return riuDqxw3CmDxj2sgVEIK == null;
	}
}

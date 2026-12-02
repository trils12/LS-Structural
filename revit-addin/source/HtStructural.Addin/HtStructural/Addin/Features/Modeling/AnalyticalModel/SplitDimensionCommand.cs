using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "SplitDimension", Text = "Cat Dim", Tooltip = "Cat cac chuoi dim lien tuc thanh nhieu doan roi rac", Panel = "Dimension", Order = 20)]
[Transaction(TransactionMode.Manual)]
public class SplitDimensionCommand : IExternalCommand
{
	private static object pcD5MewTpMFd1tZsQI5y;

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
				new SplitDimensionViewModel(activeUIDocument, document);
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

	internal static bool LQGK1pwTtjNHXFV9HjRy()
	{
		return pcD5MewTpMFd1tZsQI5y == null;
	}
}

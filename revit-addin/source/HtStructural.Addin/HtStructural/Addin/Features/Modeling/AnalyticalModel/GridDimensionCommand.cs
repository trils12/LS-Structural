using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "GridDimension", Text = "Dim Lưới", Tooltip = "Tạo kích thước lưới", Panel = "Dimension", Order = 10)]
public class GridDimensionCommand : IExternalCommand
{
	internal static object tbqwkfw3xJebJXXbliuI;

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
				string text = new GridDimensionService(activeUIDocument).BwfTg1WVl7();
				if (!string.IsNullOrEmpty(text))
				{
					string_0 = text;
					return Result.Failed;
				}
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

	internal static bool Rg7L2Ow3mrLRa4tOSNQJ()
	{
		return tbqwkfw3xJebJXXbliuI == null;
	}
}

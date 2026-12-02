using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Annotation.Dimension.Column;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Text = "Dim Dãy Cột", Tooltip = "Tạo kích thước định vị liên tục cho 1 dãy cột với hệ lưới", Panel = "Dimension", Order = 12)]
public class ColumnGridDimensionCommand : IExternalCommand
{
	internal static object oid0b5wTql6okayO42Dq;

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
				string text = new ColumnGridDimensionService(activeUIDocument).XCETSa74Hy();
				if (string.IsNullOrEmpty(text))
				{
					return Result.Succeeded;
				}
				string_0 = text;
				return Result.Failed;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	internal static bool D26ui0wTg9ulpcZapmwf()
	{
		return oid0b5wTql6okayO42Dq == null;
	}
}

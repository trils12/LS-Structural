using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "JoinDimension", Text = "Noi Dim", Tooltip = "Noi cac doan dim roi rac thanh mot chuoi dim lien tuc", Panel = "Dimension", Order = 21)]
[Transaction(TransactionMode.Manual)]
public class JoinDimensionCommand : IExternalCommand
{
	private static object tMa70Lw3VN7qbSUSqySu;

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
				new JoinDimensionViewModel(activeUIDocument, document);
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

	internal static bool dJZfvxw3nKTBIwi1wCc3()
	{
		return tMa70Lw3VN7qbSUSqySu == null;
	}
}

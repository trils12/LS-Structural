using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Annotation.Dimension.Beam;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "DimBeam", Text = "Dim MB Dầm Sàn", Tooltip = "Tạo kích thước dầm", Panel = "Dimension", Order = 14)]
[Transaction(TransactionMode.Manual)]
public class DimBeamCommand : IExternalCommand
{
	private static object xckZ2MwT1B6jGDnDNDhw;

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
				new DimBeamViewModel(activeUIDocument, document).z7NHLSS6Vxd();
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

	internal static bool a6EGxwwT7rlLc1Mfnl6t()
	{
		return xckZ2MwT1B6jGDnDNDhw == null;
	}
}

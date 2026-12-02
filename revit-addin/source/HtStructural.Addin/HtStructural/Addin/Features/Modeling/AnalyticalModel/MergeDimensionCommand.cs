using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[RibbonCommandAttribute(Name = "MergeDimension", Text = "Gộp Dim", Tooltip = "Gộp các dim", Panel = "Dimension", Order = 19)]
[Transaction(TransactionMode.Manual)]
public class MergeDimensionCommand : IExternalCommand
{
	internal static object u7r0jgwToiEybOIr9YtK;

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
				new MergeDimensionViewModel(activeUIDocument, document);
				return Result.Succeeded;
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

	internal static bool RQJhpvwTkbJiRnDvdBOV()
	{
		return u7r0jgwToiEybOIr9YtK == null;
	}
}

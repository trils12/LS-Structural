using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Parameter.CopyViewFromLink;

[RibbonCommandAttribute(Name = "CopyViewFromLink", Text = "Copy View\ntừ Link", Tooltip = "Sao chép Legends, Drafting Views, Schedules từ file Revit Link", Panel = "Parameter", Order = 50)]
[Transaction(TransactionMode.Manual)]
public class CopyViewFromLinkCommand : IExternalCommand
{
	internal static object rdIE1xwZWVjWt53X1gps;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			if (activeUIDocument == null || activeUIDocument.Document == null)
			{
				string_0 = "No active document.";
				return Result.Cancelled;
			}
			CopyViewFromLinkHandler p61TuKc0IjcTI8L8Wa7 = new CopyViewFromLinkHandler();
			ExternalEvent externalEvent_ = ExternalEvent.Create(p61TuKc0IjcTI8L8Wa7);
			CopyViewFromLinkWindow copyViewFromLinkWindow = new CopyViewFromLinkWindow(new CopyViewFromLinkViewModel(activeUIDocument, externalEvent_, p61TuKc0IjcTI8L8Wa7));
			WindowOwnerHelper.SetRevitOwner(copyViewFromLinkWindow, externalCommandData_0.Application);
			copyViewFromLinkWindow.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool WUNAbgwZ88RFVTlZoTgc()
	{
		return rdIE1xwZWVjWt53X1gps == null;
	}
}

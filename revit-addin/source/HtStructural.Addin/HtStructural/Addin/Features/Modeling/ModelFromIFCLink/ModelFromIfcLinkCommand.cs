using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.ModelFromIFCLink;

[RibbonCommandAttribute(Name = "ModelFromIfcLink", Text = "Dung tu IFC", Tooltip = "Dung lai cau kien Cot, Dam, San tu file Link IFC.", Panel = "Model", Order = 11)]
[Transaction(TransactionMode.Manual)]
public class ModelFromIfcLinkCommand : IExternalCommand
{
	internal static object ftCBrAwZiDqbfUmcmyvX;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				UIDocument uIDocument = externalCommandData_0?.Application?.ActiveUIDocument;
				if (uIDocument == null)
				{
					string_0 = Strings.Common_Msg_NoDocOpen;
					return Result.Cancelled;
				}
				ModelFromIFCLinkWindow modelFromIFCLinkWindow = new ModelFromIFCLinkWindow(new ModelFromIfcLinkViewModel(uIDocument));
				modelFromIFCLinkWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				new WindowInteropHelper(modelFromIFCLinkWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
				modelFromIFCLinkWindow.ShowDialog();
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

	internal static bool dVNYt6wZeRcsAHYvDPPg()
	{
		return ftCBrAwZiDqbfUmcmyvX == null;
	}
}

using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Parameter.CopyElementsFromLink;

[RibbonCommandAttribute(Name = "CopyElementsFromLink", Text = "Copy từ Link", Tooltip = "Sao chép đối tượng từ file Revit Link")]
[Transaction(TransactionMode.Manual)]
public class CopyElementsFromLinkCommand : IExternalCommand
{
	internal static object QvY8KfwZ0ctCoxMdo20E;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			CopyElementsHandler copyElementsHandler = new CopyElementsHandler();
			ExternalEvent externalEvent_ = ExternalEvent.Create(copyElementsHandler);
			CopyElementsFromLinkWindow copyElementsFromLinkWindow2 = new CopyElementsFromLinkWindow(new CopyElementsFromLinkViewModel(activeUIDocument, externalEvent_, copyElementsHandler));
			new WindowInteropHelper(copyElementsFromLinkWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
			copyElementsFromLinkWindow2.Show();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool qaIUAqwZ2TlriSDdW1iq()
	{
		return QvY8KfwZ0ctCoxMdo20E == null;
	}
}

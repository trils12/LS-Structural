using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.ViewSheet.RenameBeamViews;

[Transaction(TransactionMode.Manual)]
public class RenameBeamViewsCommand : IExternalCommand
{
	private static RenameBeamViewsWindow SGDLlVGC7uI;

	internal static object xlfQE7w2PHhKrYn67HsH;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		if (application.ActiveUIDocument != null)
		{
			try
			{
				if (SGDLlVGC7uI == null || !SGDLlVGC7uI.IsLoaded)
				{
					RenameBeamViewsHandler renameBeamViewsHandler2 = new RenameBeamViewsHandler();
					ExternalEvent externalEvent_ = ExternalEvent.Create(renameBeamViewsHandler2);
					SGDLlVGC7uI = new RenameBeamViewsWindow(application, externalEvent_, renameBeamViewsHandler2);
					renameBeamViewsHandler2.Window = SGDLlVGC7uI;
					new WindowInteropHelper(SGDLlVGC7uI).Owner = Process.GetCurrentProcess().MainWindowHandle;
					SGDLlVGC7uI.Show();
					return Result.Succeeded;
				}
				SGDLlVGC7uI.Focus();
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				return Result.Failed;
			}
		}
		string_0 = "Khong tim thay Document Revit hien hanh.";
		return Result.Cancelled;
	}

	internal static bool iHMHbCw2RQHx5UjpVrkb()
	{
		return xlfQE7w2PHhKrYn67HsH == null;
	}
}

using System;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

[Transaction(TransactionMode.Manual)]
public class IFCExportCommand : IExternalCommand
{
	private static IFCExportWindow gDhLwKFEScH;

	private static object GGjQWPwWWYNh2EuqhXrI;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		IFCExportHandler n3ka25LwE0IrIBkRBIQ1 = null;
		try
		{
			if (!LicenseGuard.tOJnY6IkaNh())
			{
				return Result.Cancelled;
			}
			Document document = externalCommandData_0.Application.ActiveUIDocument?.Document;
			if (document == null || document.IsFamilyDocument)
			{
				TaskDialog.Show("HT IFC Export", "Hãy mở project Revit trước khi chạy tool.");
				return Result.Cancelled;
			}
			if (gDhLwKFEScH == null || !gDhLwKFEScH.IsLoaded)
			{
				n3ka25LwE0IrIBkRBIQ1 = new IFCExportHandler(document);
				IFCExportViewModel eiqPb3i1bUo = new IFCExportViewModel(n3ka25LwE0IrIBkRBIQ1);
				gDhLwKFEScH = new IFCExportWindow(eiqPb3i1bUo);
				new WindowInteropHelper(gDhLwKFEScH).Owner = externalCommandData_0.Application.MainWindowHandle;
				gDhLwKFEScH.Closed += (object? sender, EventArgs e) =>
				{
					eiqPb3i1bUo.Dispose();
					gDhLwKFEScH = null;
				};
				gDhLwKFEScH.Show();
				eiqPb3i1bUo.ScanCommand.Execute(null);
				return Result.Succeeded;
			}
			gDhLwKFEScH.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			n3ka25LwE0IrIBkRBIQ1?.Dispose();
			gDhLwKFEScH?.Close();
			gDhLwKFEScH = null;
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool EOgmTcwW8hZUl5xQF5hC()
	{
		return GGjQWPwWWYNh2EuqhXrI == null;
	}
}

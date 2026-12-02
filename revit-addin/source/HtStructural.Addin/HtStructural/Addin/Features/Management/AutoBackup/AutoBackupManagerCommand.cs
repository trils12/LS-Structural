using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Management.AutoBackup;

[Transaction(TransactionMode.Manual)]
public class AutoBackupManagerCommand : IExternalCommand
{
	internal static object oiHM28wfbyr95QElY2Fo;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			new AutoBackupManagerWindow(externalCommandData_0?.Application?.ActiveUIDocument?.Document).ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool Lawj9EwfvrAHWNGU3EO5()
	{
		return oiHM28wfbyr95QElY2Fo == null;
	}
}

using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Management.FolderManager;

[Transaction(TransactionMode.Manual)]
public class FolderManagerCommand : IExternalCommand
{
	private static FolderManagerWindow NT2Lxkx3xDa;

	private static object zoeIM9wfXf81DsR97ai9;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (NT2Lxkx3xDa == null || !NT2Lxkx3xDa.IsLoaded)
			{
				NT2Lxkx3xDa = new FolderManagerWindow(externalCommandData_0.Application);
				NT2Lxkx3xDa.Closed += (object? sender, EventArgs e) =>
				{
					NT2Lxkx3xDa = null;
				};
				NT2Lxkx3xDa.Show();
			}
			else
			{
				NT2Lxkx3xDa.Activate();
			}
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool EiBJRPwf0qgY7ianaybk()
	{
		return zoeIM9wfXf81DsR97ai9 == null;
	}
}

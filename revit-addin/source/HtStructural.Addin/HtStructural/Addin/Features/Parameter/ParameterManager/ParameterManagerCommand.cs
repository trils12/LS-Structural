using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Parameter.ParameterManager;

[Transaction(TransactionMode.Manual)]
public class ParameterManagerCommand : IExternalCommand
{
	internal static object T97kqXwbSmmMSCrxwiye;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			new ProjectParameterManagerWindow(externalCommandData_0.Application).ShowDialog();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool oAohXMwbWNwRFTkJI5SU()
	{
		return T97kqXwbSmmMSCrxwiye == null;
	}
}

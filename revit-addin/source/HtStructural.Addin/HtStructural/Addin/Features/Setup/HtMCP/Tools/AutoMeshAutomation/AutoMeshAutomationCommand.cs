using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Setup.HtMCP;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools.AutoMeshAutomation;

[Transaction(TransactionMode.Manual)]
public class AutoMeshAutomationCommand : IExternalCommand
{
	private static object bjMaqPwaJjKhJBuZTjiM;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (new AutoMeshAutomationWindow().ShowDialog() != true || McpScriptLoader.d2vCLTj9omA("auto_divide_analytical_panels.js"))
			{
				return Result.Succeeded;
			}
			return Result.Failed;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	internal static bool hTT043waDZpXepJlFZxe()
	{
		return bjMaqPwaJjKhJBuZTjiM == null;
	}
}

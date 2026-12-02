using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Setup.HtMCP;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

public abstract class McpScriptCommandBase : IExternalCommand
{
	private static object cYZdaTwgSnlH8oSxMKfS;

	protected abstract McpToolViewModel GetViewModel();

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			McpToolViewModel viewModel = GetViewModel();
			if (new GenericMcpToolWindow(viewModel).ShowDialog() != true || McpScriptLoader.d2vCLTj9omA(viewModel.ScriptName))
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

	internal static bool JZHsgQwgWZafv5TVgnG6()
	{
		return cYZdaTwgSnlH8oSxMKfS == null;
	}
}

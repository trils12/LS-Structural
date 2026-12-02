using System;
using System.IO;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Setup.HtMCP;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools.BeamAutomation;

[Transaction(TransactionMode.Manual)]
public class BeamAutomationCommand : IExternalCommand
{
	internal static object JbgDgJwaOSnkioTCt1YR;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			BeamAutomationWindow HH7PgsmBuJv = new BeamAutomationWindow();
			if (HH7PgsmBuJv.ShowDialog() != true || McpScriptLoader.d2vCLTj9omA("draw_beam_chain_rebar.js", (string configDir) =>
			{
				string string_1 = Path.Combine(configDir, "beam_config.json");
				HH7PgsmBuJv.ViewModel.WxUCiCZj0vN(string_1);
			}))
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

	internal static bool jk0Akuwaq3vRbnG4KMLO()
	{
		return JbgDgJwaOSnkioTCt1YR == null;
	}
}

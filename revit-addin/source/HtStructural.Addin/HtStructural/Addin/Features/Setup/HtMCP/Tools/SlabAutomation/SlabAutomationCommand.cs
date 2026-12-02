using System;
using System.IO;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Setup.HtMCP;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools.SlabAutomation;

[Transaction(TransactionMode.Manual)]
public class SlabAutomationCommand : IExternalCommand
{
	internal static object MMffppwa0Q0fEsciL5KY;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			SlabAutomationWindow XKRPgVMyUUD = new SlabAutomationWindow();
			if (XKRPgVMyUUD.ShowDialog() != true || McpScriptLoader.d2vCLTj9omA("draw_slab_master.js", (string configDir) =>
			{
				string string_1 = Path.Combine(configDir, "slab_config.json");
				XKRPgVMyUUD.ViewModel.syvCCjPUOPc(string_1);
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

	internal static bool oXSnk6wa2Ygot1XkJynr()
	{
		return MMffppwa0Q0fEsciL5KY == null;
	}
}

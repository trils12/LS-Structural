#define TRACE
using System;
using System.Diagnostics;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.HtSteel.UI;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.Manual)]
public sealed class HtSteelWorkspaceCommand : IExternalCommand
{
	private static HtSteelWorkspaceWindow? cH2MHUnaqPF;

	private static readonly HtSteelRevitBridge VS4MHLkT4c6;

	internal static object On8uHnQSKD3EKY8bOfPc;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (LicenseGuard.tOJnY6IkaNh())
		{
			try
			{
				VS4MHLkT4c6.Initialize(externalCommandData_0.Application);
				if (cH2MHUnaqPF != null && cH2MHUnaqPF.IsLoaded)
				{
					cH2MHUnaqPF.Activate();
					return Result.Succeeded;
				}
				HtSteelWorkspaceWindow? htSteelWorkspaceWindow = (cH2MHUnaqPF = new HtSteelWorkspaceWindow(new HtSteelWorkspaceViewModel(VS4MHLkT4c6)));
				WindowOwnerHelper.SetRevitOwner(htSteelWorkspaceWindow, externalCommandData_0.Application);
				htSteelWorkspaceWindow.Closed += (object? sender, EventArgs e) =>
				{
					cH2MHUnaqPF = null;
				};
				htSteelWorkspaceWindow.Show();
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string text = ((ex.InnerException == null) ? ex.Message : (ex.Message + " -> " + ex.InnerException.GetType().Name + ": " + ex.InnerException.Message));
				Trace.WriteLine("[HtSteel] Workspace error: " + ex);
				string_0 = text;
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	static HtSteelWorkspaceCommand()
	{
		VS4MHLkT4c6 = new HtSteelRevitBridge();
	}

	internal static bool nHMEqxQSEnvCp6fx9Jkd()
	{
		return On8uHnQSKD3EKY8bOfPc == null;
	}
}

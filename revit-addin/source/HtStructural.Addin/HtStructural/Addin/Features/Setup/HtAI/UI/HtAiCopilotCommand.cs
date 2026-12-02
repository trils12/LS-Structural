using System;
using System.Diagnostics;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

[RibbonCommandAttribute(Name = "HT_AiCopilot", Text = "AI\nCopilot", Tooltip = "Mo Tro ly AI Ket cau HtStructural ho tro da module (Cot thep, FEM 3D, Ban ve, CAD2D, TCVN) ket noi offline LM Studio / Ollama.")]
[Transaction(TransactionMode.Manual)]
public class HtAiCopilotCommand : IExternalCommand
{
	private static HtAICopilotWindow? rr6LS6Dahmn;

	internal static object Wjlpa0wuI5E3wKffp1ZM;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		if (application.ActiveUIDocument?.Document == null)
		{
			string_0 = "Khong tim thay Document Revit hien hanh.";
			return Result.Cancelled;
		}
		try
		{
			DockablePaneId aiCopilotPaneId = ExternalApp.AiCopilotPaneId;
			DockablePane dockablePane = application.GetDockablePane(aiCopilotPaneId);
			if (dockablePane != null)
			{
				if (!dockablePane.IsShown())
				{
					dockablePane.Show();
				}
				else
				{
					dockablePane.Hide();
				}
				return Result.Succeeded;
			}
		}
		catch
		{
		}
		try
		{
			if (rr6LS6Dahmn == null || !rr6LS6Dahmn.IsLoaded)
			{
				HtAiExternalHandler htAiExternalHandler = new HtAiExternalHandler();
				ExternalEvent externalEvent_ = ExternalEvent.Create(htAiExternalHandler);
				rr6LS6Dahmn = new HtAICopilotWindow(new HtAiCopilotViewModel(application, externalEvent_, htAiExternalHandler));
				htAiExternalHandler.Window = rr6LS6Dahmn;
				new WindowInteropHelper(rr6LS6Dahmn).Owner = Process.GetCurrentProcess().MainWindowHandle;
				rr6LS6Dahmn.Closed += (object? sender, EventArgs e) =>
				{
					rr6LS6Dahmn = null;
				};
				rr6LS6Dahmn.Show();
				return Result.Succeeded;
			}
			rr6LS6Dahmn.Focus();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = "Loi khi khoi chay AI Copilot: " + ex.Message;
			return Result.Failed;
		}
	}

	internal static bool iiewRtwuy6S17YDeFCsq()
	{
		return Wjlpa0wuI5E3wKffp1ZM == null;
	}
}

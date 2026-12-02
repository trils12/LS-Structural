using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

[RibbonCommandAttribute(Name = "HT_McpServer", Text = "MCP Server", Tooltip = "Khởi chạy máy chủ giao tiếp Model Context Protocol cho AI")]
[Transaction(TransactionMode.Manual)]
public class McpServerCommand : IExternalCommand
{
	private static object Jg7rNUw7E3Emc5x2iEQe;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (McpWebSocketServer.Instance.ExternalEvent == null)
		{
			McpExternalEventHandler handler = new McpExternalEventHandler();
			McpWebSocketServer.Instance.ExternalEvent = ExternalEvent.Create(handler);
		}
		new McpServerWindow().Show();
		return Result.Succeeded;
	}

	internal static bool Jsk4bIw74eZmryLEpifU()
	{
		return Jg7rNUw7E3Emc5x2iEQe == null;
	}
}

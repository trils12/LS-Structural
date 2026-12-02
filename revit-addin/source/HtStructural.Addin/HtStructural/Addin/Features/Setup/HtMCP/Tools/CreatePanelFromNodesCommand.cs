using Autodesk.Revit.Attributes;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

[Transaction(TransactionMode.Manual)]
public class CreatePanelFromNodesCommand : McpScriptCommandBase
{
	internal static object oGCn4KwgYrEMiwgBniLZ;

	protected override McpToolViewModel GetViewModel()
	{
		return new McpToolViewModel
		{
			WindowTitle = "Create Panel From Nodes",
			ToolName = "TẠO SÀN TỪ CÁC NÚT",
			Description = "Dựng Sàn Phân Tích (Analytical Panel) tự động dựa trên tọa độ của các Node đang chọn.",
			ButtonText = "Tạo Sàn",
			ScriptName = "create_panel_from_nodes.js"
		};
	}

	internal static bool O5R434wgdmYrNZH2Z0ba()
	{
		return oGCn4KwgYrEMiwgBniLZ == null;
	}
}

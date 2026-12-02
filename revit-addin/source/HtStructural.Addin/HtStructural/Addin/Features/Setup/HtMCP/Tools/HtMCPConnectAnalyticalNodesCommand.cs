using Autodesk.Revit.Attributes;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

[Transaction(TransactionMode.Manual)]
public class HtMCPConnectAnalyticalNodesCommand : McpScriptCommandBase
{
	private static object HH5fFjwg5jCQcd3qwbhE;

	protected override McpToolViewModel GetViewModel()
	{
		return new McpToolViewModel
		{
			WindowTitle = "Auto Connect Analytical Nodes",
			ToolName = "NỐI NÚT PHÂN TÍCH TỰ ĐỘNG",
			Description = "Quét và tự động nối các Node phân tích (Analytical Nodes) rời rạc trong phạm vi dung sai cho phép để đảm bảo tính toàn vẹn của mô hình.",
			ButtonText = "Chạy Nối Nút",
			ScriptName = "auto_connect_analytical_nodes.js"
		};
	}

	internal static bool WootOdwguwi0vJxEc9Jg()
	{
		return HH5fFjwg5jCQcd3qwbhE == null;
	}
}

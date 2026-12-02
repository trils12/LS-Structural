using Autodesk.Revit.Attributes;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

[Transaction(TransactionMode.Manual)]
public class HtMCPExtendTrimAnalyticalMembersCommand : McpScriptCommandBase
{
	private static object eBvfo3wg7sPSJy1RXlWS;

	protected override McpToolViewModel GetViewModel()
	{
		return new McpToolViewModel
		{
			WindowTitle = "Extend / Trim Analytical Members",
			ToolName = "EXTEND / TRIM DẦM PHÂN TÍCH",
			Description = "Tự động Extend hoặc Trim các điểm mút của Dầm phân tích (Analytical Member) vào các nút giao cắt gần nhất, đảm bảo sơ đồ tính liên tục.",
			ButtonText = "Chạy Extend/Trim",
			ScriptName = "auto_extend_trim_analytical_members.js"
		};
	}

	internal static bool l5jrR6wgOtivYuCoD7rd()
	{
		return eBvfo3wg7sPSJy1RXlWS == null;
	}
}

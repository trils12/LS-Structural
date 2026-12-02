using Autodesk.Revit.Attributes;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

[Transaction(TransactionMode.Manual)]
public class CleanupDuplicateAnalyticalCommand : McpScriptCommandBase
{
	private static object ehsT5AwggB3AGV2UNmCD;

	protected override McpToolViewModel GetViewModel()
	{
		return new McpToolViewModel
		{
			WindowTitle = "Cleanup Duplicate Analytical Models",
			ToolName = "XÓA MÔ HÌNH TRÙNG LẶP",
			Description = "Dọn dẹp và xóa các đối tượng Analytical Model bị tạo đè hoặc trùng lặp vị trí do quá trình dựng hình tự động tạo ra.",
			ButtonText = "Chạy Dọn Dẹp",
			ScriptName = "cleanup_duplicate_analytical_models.js"
		};
	}

	internal static bool b5jnl4wgan7NR4wdudxX()
	{
		return ehsT5AwggB3AGV2UNmCD == null;
	}
}

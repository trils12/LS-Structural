using Autodesk.Revit.Attributes;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

[Transaction(TransactionMode.Manual)]
public class DimAllColumnsCommand : McpScriptCommandBase
{
	internal static object ffMX78waUVR7YYoAGdbf;

	protected override McpToolViewModel GetViewModel()
	{
		return new McpToolViewModel
		{
			WindowTitle = "Auto Dim All Columns",
			ToolName = "AUTO DIM CỘT",
			Description = "Tự động đo kích thước (Dimension) hàng loạt cho các cấu kiện cột đang chọn trên View hiện tại.",
			ButtonText = "Chạy Dim Cột",
			ScriptName = "dim_all_columns.js"
		};
	}

	internal static bool ee5S6RwaLL7uh4FYvJRk()
	{
		return ffMX78waUVR7YYoAGdbf == null;
	}
}

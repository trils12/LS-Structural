using Autodesk.Revit.Attributes;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

[Transaction(TransactionMode.Manual)]
public class DimAllFoundationsCommand : McpScriptCommandBase
{
	internal static object LPh1O3waiDhRKje1va8D;

	protected override McpToolViewModel GetViewModel()
	{
		return new McpToolViewModel
		{
			WindowTitle = "Auto Dim All Foundations",
			ToolName = "AUTO DIM MÓNG",
			Description = "Tự động đo kích thước (Dimension) hàng loạt cho các cấu kiện móng đang chọn trên View hiện tại.",
			ButtonText = "Chạy Dim Móng",
			ScriptName = "dim_all_foundations.js"
		};
	}

	internal static bool VPQN1Swaecs0dda0GBox()
	{
		return LPh1O3waiDhRKje1va8D == null;
	}
}

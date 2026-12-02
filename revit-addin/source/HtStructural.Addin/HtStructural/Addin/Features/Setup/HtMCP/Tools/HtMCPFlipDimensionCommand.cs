using Autodesk.Revit.Attributes;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

[Transaction(TransactionMode.Manual)]
public class HtMCPFlipDimensionCommand : McpScriptCommandBase
{
	internal static object xGAQ2MwgkqFrbi5WtcZr;

	protected override McpToolViewModel GetViewModel()
	{
		return new McpToolViewModel
		{
			WindowTitle = "Flip Dimension Direction",
			ToolName = "ĐẢO CHIỀU DIMENSION",
			Description = "Đảo chiều nhanh các đường kích thước (Dimension) đang được chọn trên bản vẽ.",
			ButtonText = "Đảo Chiều Dim",
			ScriptName = "flip_dim.js"
		};
	}

	internal static bool WYWAwJwgAwpURvyGKHDZ()
	{
		return xGAQ2MwgkqFrbi5WtcZr == null;
	}
}

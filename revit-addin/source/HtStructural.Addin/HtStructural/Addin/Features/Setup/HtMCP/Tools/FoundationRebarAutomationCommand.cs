using Autodesk.Revit.Attributes;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

[Transaction(TransactionMode.Manual)]
public class FoundationRebarAutomationCommand : McpScriptCommandBase
{
	internal static object g5tZI5wanfovPpDtFsc9;

	protected override McpToolViewModel GetViewModel()
	{
		return new McpToolViewModel
		{
			WindowTitle = "Foundation Rebar Automation",
			ToolName = "THÉP MÓNG TỰ ĐỘNG",
			Description = "Khởi chạy kịch bản rải thép móng (lớp trên, lớp dưới, thép đai) cho các móng đang được chọn.",
			ButtonText = "Vẽ Thép Móng",
			ScriptName = "draw_foundation_rebar.js"
		};
	}

	internal static bool brEVEewassO2PoD4Qf89()
	{
		return g5tZI5wanfovPpDtFsc9 == null;
	}
}

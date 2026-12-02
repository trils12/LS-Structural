using Autodesk.Revit.Attributes;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

[Transaction(TransactionMode.Manual)]
public class AlignAnalyticalPanelCommand : McpScriptCommandBase
{
	private static object TZGqFwwgEFZr1Et1kQeQ;

	protected override McpToolViewModel GetViewModel()
	{
		return new McpToolViewModel
		{
			WindowTitle = "Align Analytical Panel",
			ToolName = "GIÓNG MẶT BẰNG SÀN PHÂN TÍCH",
			Description = "Tự động gióng (Align) các mặt phẳng của tấm sàn phân tích (Analytical Panel) cho khớp với hình học thực tế hoặc cao độ chuẩn.",
			ButtonText = "Chạy Gióng Panel",
			ScriptName = "align_analytical_panel.js"
		};
	}

	internal static bool fRsMNQwg47oGWf2IVMNg()
	{
		return TZGqFwwgEFZr1Et1kQeQ == null;
	}
}

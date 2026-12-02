using Autodesk.Revit.Attributes;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

[Transaction(TransactionMode.Manual)]
public class SplitDimensionBySelectionCommand : McpScriptCommandBase
{
	internal static object p80MpswaMnyXYQWckNIE;

	protected override McpToolViewModel GetViewModel()
	{
		return new McpToolViewModel
		{
			WindowTitle = "Split Dimension by Selection",
			ToolName = "TÁCH NHÓM DIMENSION",
			Description = "Tách các đường Dimension liên tục thành các nhóm nhỏ hơn dựa trên các đối tượng được quét chọn cùng.",
			ButtonText = "Tách Nhóm Dim",
			ScriptName = "split_dim_by_selection.js"
		};
	}

	internal static bool rB959Kwa9XTKWtRjMjTY()
	{
		return p80MpswaMnyXYQWckNIE == null;
	}
}

using Autodesk.Revit.Attributes;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

[Transaction(TransactionMode.Manual)]
public class MultiSpanBeamRebarCommand : McpScriptCommandBase
{
	private static object C5W1dmwgtDht0006PXrE;

	protected override McpToolViewModel GetViewModel()
	{
		return new McpToolViewModel
		{
			WindowTitle = "Multi-span Beam Rebar",
			ToolName = "THÉP DẦM NHIỀU NHỊP",
			Description = "Vẽ cốt thép liên tục cho dầm đi qua nhiều nhịp (Multi-span Beam). Tự động nhận diện gối tựa và ngàm.",
			ButtonText = "Vẽ Thép",
			ScriptName = "draw_multispan_beam_rebar.js"
		};
	}

	internal static bool R3qkSpwgzbJRrZE0mhPM()
	{
		return C5W1dmwgtDht0006PXrE == null;
	}
}

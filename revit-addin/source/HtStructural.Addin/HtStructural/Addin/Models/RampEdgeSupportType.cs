using System.ComponentModel;

namespace HtStructural.Addin.Models;

public enum RampEdgeSupportType
{
	[Description("Vach BTCT (Neo moc Lan)")]
	WallHook,
	[Description("Dam bien DD (Neo ke U/L)")]
	BeamHook,
	[Description("Bien tu do (Dai U bo mep)")]
	FreeEdgeHairpin
}

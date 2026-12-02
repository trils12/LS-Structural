using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

namespace HtStructural.Addin.Features.Modeling.HtSteel.Core;

internal sealed class HtWarehouseParameters
{
	private static object aXOP2HQ5o1uULEvrwvOC;

	public string Preset { get; set; } = FramePresetType.K01PortalHaiMai.ToString();

	public double SpanMm { get; set; } = 33000.0;

	public double EaveHeightMm { get; set; } = 8000.0;

	public double RoofPitchPercent { get; set; } = 10.0;

	public double FrameSpacingMm { get; set; } = 8500.0;

	public int FrameCount { get; set; } = 5;

	public bool IncludeSecondary { get; set; } = true;

	public bool IncludeCrane { get; set; }

	public bool IncludeMezzanine { get; set; }

	public bool IncludeLeanTo { get; set; }

	public bool IncludeSkylight { get; set; }

	public string EaveVariant { get; set; } = "VerticalInner";

	internal static bool NQupZpQ5kNQiK2lsY86J()
	{
		return aXOP2HQ5o1uULEvrwvOC == null;
	}
}

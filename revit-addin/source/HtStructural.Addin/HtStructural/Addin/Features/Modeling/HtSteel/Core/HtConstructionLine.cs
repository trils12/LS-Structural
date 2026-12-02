namespace HtStructural.Addin.Features.Modeling.HtSteel.Core;

public sealed class HtConstructionLine
{
	internal static object SS3I56Q59loaJ8UXV1XL;

	public string Id { get; set; } = string.Empty;

	public string Kind { get; set; } = "Line";

	public HtPoint3 Start { get; set; } = new HtPoint3();

	public HtPoint3 End { get; set; } = new HtPoint3();

	public double RadiusMm { get; set; }

	public HtPoint3 Normal { get; set; } = new HtPoint3(0.0, 0.0, 1.0);

	public string Label { get; set; } = string.Empty;

	internal static bool ObA8cyQ5xK9bD8Axle9U()
	{
		return SS3I56Q59loaJ8UXV1XL == null;
	}
}

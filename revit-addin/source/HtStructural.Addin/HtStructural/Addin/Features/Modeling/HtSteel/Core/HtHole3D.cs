namespace HtStructural.Addin.Features.Modeling.HtSteel.Core;

public sealed class HtHole3D
{
	private static object vJgZpXQ8AyrCxraZh1Va;

	public HtPoint3 Center { get; set; } = new HtPoint3();

	public HtPoint3 Axis { get; set; } = new HtPoint3(0.0, 0.0, 1.0);

	public double DiameterMm { get; set; } = 18.0;

	public string? SourceComponentId { get; set; }

	public HtHole3D()
	{
	}

	public HtHole3D(HtPoint3 center, HtPoint3 axis, double diameterMm, string? sourceComponentId = null)
	{
		Center = center;
		Axis = axis;
		DiameterMm = diameterMm;
		SourceComponentId = sourceComponentId;
	}

	internal static bool yINvXHQ8FaZqcKv6dkGA()
	{
		return vJgZpXQ8AyrCxraZh1Va == null;
	}
}

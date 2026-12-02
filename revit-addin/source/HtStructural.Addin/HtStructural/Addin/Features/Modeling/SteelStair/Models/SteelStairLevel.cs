namespace HtStructural.Addin.Features.Modeling.SteelStair.Models;

public sealed class SteelStairLevel
{
	internal static object xIpk8bQR82IV1OaGy30l;

	public string UniqueId { get; set; } = string.Empty;

	public string Name { get; set; } = string.Empty;

	public double ElevationMm { get; set; }

	public override string ToString()
	{
		return $"{Name} ({ElevationMm:N0} mm)";
	}

	internal static bool bOsr1xQR50rD44IJrSjT()
	{
		return xIpk8bQR82IV1OaGy30l == null;
	}
}

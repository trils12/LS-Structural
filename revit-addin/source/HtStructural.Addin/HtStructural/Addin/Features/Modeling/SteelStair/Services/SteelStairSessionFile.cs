using System;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.Services;

public sealed class SteelStairSessionFile
{
	public const string FormatName = "HtStructural.SteelStair.Session";

	private static object HXXH4PQP4KfaWwMWZA7G;

	public string Format { get; set; } = "HtStructural.SteelStair.Session";

	public int Version { get; set; } = 1;

	public DateTime SavedAtUtc { get; set; } = DateTime.UtcNow;

	public SteelStairDesign Design { get; set; }

	internal static bool YWFMyWQPowas43tFOm5c()
	{
		return HXXH4PQP4KfaWwMWZA7G == null;
	}
}

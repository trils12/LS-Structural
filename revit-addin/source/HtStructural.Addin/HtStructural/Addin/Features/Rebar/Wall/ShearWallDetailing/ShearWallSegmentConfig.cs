using System.Collections.Generic;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public class ShearWallSegmentConfig
{
	private static object CS98rgwAA8xokfgSEeLF;

	public int ElementId { get; set; }

	public string Name { get; set; }

	public double? CustomLcStart { get; set; }

	public double? CustomLcEnd { get; set; }

	public double? CustomLcMidLeft { get; set; }

	public double? CustomLcMidRight { get; set; }

	public int? CustomBdVertCountStart { get; set; }

	public int? CustomBdVertCountEnd { get; set; }

	public int? CustomBdVertCountMid { get; set; }

	public Dictionary<string, int> ZoneQuantities { get; set; } = new Dictionary<string, int>();

	internal static bool H4kCcQwAFGPqncAa2eCb()
	{
		return CS98rgwAA8xokfgSEeLF == null;
	}
}

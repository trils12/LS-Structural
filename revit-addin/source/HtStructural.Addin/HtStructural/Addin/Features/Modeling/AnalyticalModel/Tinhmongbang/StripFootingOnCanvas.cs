using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;

public class StripFootingOnCanvas
{
	private static object aQMDP46LQtneLacqDPxR;

	public string GridName { get; set; }

	public int SegmentIndex { get; set; }

	public ContinuousFootingProfile Profile { get; set; }

	public double CenterX { get; set; }

	public double CenterY { get; set; }

	public double StartX { get; set; }

	public double StartY { get; set; }

	public double EndX { get; set; }

	public double EndY { get; set; }

	public List<List<StripCoordinate>> SlabProfiles { get; set; } = new List<List<StripCoordinate>>();

	public List<StripCoordinate> BeamLine { get; set; } = new List<StripCoordinate>();

	public List<StripCoordinate> FrameLine { get; set; } = new List<StripCoordinate>();

	internal static bool qL4ipI6L6PcTFGWmMDYu()
	{
		return aQMDP46LQtneLacqDPxR == null;
	}
}

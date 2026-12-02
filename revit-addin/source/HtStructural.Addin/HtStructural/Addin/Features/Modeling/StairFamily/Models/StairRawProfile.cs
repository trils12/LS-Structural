using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.StairFamily.Models;

public sealed class StairRawProfile
{
	internal static object d0uuk8rCgP0jRlsi8RJh;

	public double SourceOriginXInternal { get; set; }

	public double SourceOriginYInternal { get; set; }

	public double SourceOriginZInternal { get; set; }

	public List<StairRawProfileSegment> Segments { get; set; } = new List<StairRawProfileSegment>();

	public bool IsValid
	{
		get
		{
			if (Segments != null)
			{
				return Segments.Count > 0;
			}
			return false;
		}
	}

	public int Count(StairRawProfileKind kind)
	{
		List<StairRawProfileSegment> segments = Segments;
		if (segments != null)
		{
			return Enumerable.Count(segments, (StairRawProfileSegment segment) => segment.Kind == kind);
		}
		return 0;
	}

	public void ResetClassification()
	{
		if (Segments == null)
		{
			return;
		}
		foreach (StairRawProfileSegment segment in Segments)
		{
			segment.Kind = segment.OriginalKind;
		}
	}

	public void GetBounds(out double minX, out double minY, out double maxX, out double maxY)
	{
		IEnumerable<StairPlanPoint> source = Segments.SelectMany((StairRawProfileSegment segment) => new StairPlanPoint[2] { segment.Start, segment.End });
		minX = source.Min((StairPlanPoint point) => point.X);
		minY = source.Min((StairPlanPoint point) => point.Y);
		maxX = source.Max((StairPlanPoint point) => point.X);
		maxY = source.Max((StairPlanPoint point) => point.Y);
	}

	internal static bool J1tF4FrCaCDkDCd3mvka()
	{
		return d0uuk8rCgP0jRlsi8RJh == null;
	}
}

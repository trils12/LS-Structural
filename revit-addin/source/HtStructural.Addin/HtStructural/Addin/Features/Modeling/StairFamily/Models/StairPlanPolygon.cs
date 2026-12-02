using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.StairFamily.Models;

public sealed class StairPlanPolygon
{
	internal static object VpPVCvrCSpvOmiZBgwFs;

	public List<StairPlanPoint> Points { get; set; } = new List<StairPlanPoint>();

	public bool IsValid
	{
		get
		{
			if (Points != null)
			{
				return Points.Count >= 3;
			}
			return false;
		}
	}

	internal static bool ml4ji9rCWM2OPvW2531Q()
	{
		return VpPVCvrCSpvOmiZBgwFs == null;
	}
}

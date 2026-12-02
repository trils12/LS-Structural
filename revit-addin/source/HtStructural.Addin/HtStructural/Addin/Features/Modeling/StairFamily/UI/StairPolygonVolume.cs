using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class StairPolygonVolume
{
	[CompilerGenerated]
	private List<StairPlanPoint> zAfTVdnJ2uo = new List<StairPlanPoint>();

	[CompilerGenerated]
	private double qaKTVpFUcQV;

	[CompilerGenerated]
	private double eNKTVtDt0PR;

	private static object cZs3xFrCEoE4EkdncE5P;

	public List<StairPlanPoint> Polygon
	{
		[CompilerGenerated]
		get
		{
			return zAfTVdnJ2uo;
		}
		[CompilerGenerated]
		set
		{
			zAfTVdnJ2uo = value;
		}
	}

	public double BottomMm
	{
		[CompilerGenerated]
		get
		{
			return qaKTVpFUcQV;
		}
		[CompilerGenerated]
		set
		{
			qaKTVpFUcQV = value;
		}
	}

	public double TopMm
	{
		[CompilerGenerated]
		get
		{
			return eNKTVtDt0PR;
		}
		[CompilerGenerated]
		set
		{
			eNKTVtDt0PR = value;
		}
	}

	public bool IsValid
	{
		get
		{
			if (Polygon == null || Polygon.Count < 3 || !(Math.Abs(StairImportedPlan.SignedArea(Polygon)) > 1.0))
			{
				return false;
			}
			return TopMm - BottomMm > 0.01;
		}
	}

	internal static bool i20qYurC4I22KxmakGN6()
	{
		return cZs3xFrCEoE4EkdncE5P == null;
	}
}

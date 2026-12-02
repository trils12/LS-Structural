using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtFrameLoadAssignment
{
	private static object iBQrtS6obVhSClxWnbTA;

	public string Id { get; set; } = Guid.NewGuid().ToString("N");

	public string LoadCase { get; set; } = string.Empty;

	public HtFrameLoadKind Kind { get; set; }

	public HtFrameLoadCoordSys CoordSys { get; set; }

	public double Q1 { get; set; }

	public double Q2 { get; set; }

	public double P { get; set; }

	public double Dist1 { get; set; }

	public double Dist2 { get; set; }

	public bool IsRelative { get; set; }

	public string SourceTag { get; set; } = string.Empty;

	internal static bool zNNa256ovSCckO1252iM()
	{
		return iBQrtS6obVhSClxWnbTA == null;
	}
}

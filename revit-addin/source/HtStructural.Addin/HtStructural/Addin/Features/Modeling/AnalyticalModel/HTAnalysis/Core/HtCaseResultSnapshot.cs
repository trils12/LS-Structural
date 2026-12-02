using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtCaseResultSnapshot
{
	internal static object w7X7H06YMLqU7EBFVyCU;

	public List<(int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter)> Beams { get; set; } = new List<(int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double)>();

	public List<(int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot)> Columns { get; set; } = new List<(int, double, double, double, double, double, double, double, double)>();

	public Dictionary<int, (double NTop, double NBot, double V2, double V3)> ColumnEndForces { get; set; } = new Dictionary<int, (double, double, double, double)>();

	public Dictionary<int, List<HtStationForce>> ColumnStations { get; set; } = new Dictionary<int, List<HtStationForce>>();

	public List<HtShellQuad> ShellMesh { get; set; } = new List<HtShellQuad>();

	public List<(int NodeId, double[] U, double[] Reaction)> Nodes { get; set; } = new List<(int, double[], double[])>();

	public Dictionary<int, List<(HtVec P, HtVec U)>> BeamDeformedPoints { get; set; } = new Dictionary<int, List<(HtVec, HtVec)>>();

	public Dictionary<int, List<(HtVec P, HtVec U)>> ColumnDeformedPoints { get; set; } = new Dictionary<int, List<(HtVec, HtVec)>>();

	public List<HtPierForceResult> PierForces { get; set; } = new List<HtPierForceResult>();

	public double Residual { get; set; }

	public HtVec TotalForce { get; set; }

	public HtVec TotalReaction { get; set; }

	internal static bool opPtZE6Y9VwI7SgMULhr()
	{
		return w7X7H06YMLqU7EBFVyCU == null;
	}
}

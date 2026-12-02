using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtSlab
{
	internal static object ux1nPq6o71yiJIU3AxKA;

	public int Id { get; set; }

	public int RevitId { get; set; }

	public string Name { get; set; } = string.Empty;

	public int Story { get; set; }

	public int Bay { get; set; }

	public double X1 { get; set; }

	public double X2 { get; set; }

	public double Y1 { get; set; }

	public double Y2 { get; set; }

	public bool HasOpening { get; set; }

	public bool IsPureOpening { get; set; }

	public double Thickness { get; set; } = 0.1;

	public List<HtVec> Boundary { get; set; } = new List<HtVec>();

	public List<List<HtVec>> Holes { get; set; } = new List<List<HtVec>>();

	public double SelfWeight => Thickness * 25.0;

	public double E { get; set; } = 27500000.0;

	public string SectionName { get; set; } = string.Empty;

	public HtSectionCatalogItem? SectionItem { get; set; }

	public Dictionary<string, double> CaseLoads { get; } = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, HtFrameLoadCoordSys> CaseLoadDirections { get; } = new Dictionary<string, HtFrameLoadCoordSys>(StringComparer.OrdinalIgnoreCase);

	public double QDead { get; set; }

	public double QLive { get; set; }

	internal static bool KnDhpc6oOv1dNx1uAZeb()
	{
		return ux1nPq6o71yiJIU3AxKA == null;
	}
}

using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.Truss.Models;

public class TrussAnalysisDto
{
	private static object EEh9JgQhHklH3jExau8O;

	public int Version { get; set; } = 1;

	public List<TrussLoadPattern> Patterns { get; set; } = new List<TrussLoadPattern>();

	public List<TrussLoadCombo> Combos { get; set; } = new List<TrussLoadCombo>();

	public List<TrussNodalLoad> NodalLoads { get; set; } = new List<TrussNodalLoad>();

	public List<TrussMemberLoad> MemberLoads { get; set; } = new List<TrussMemberLoad>();

	public List<TrussSupport> Supports { get; set; } = new List<TrussSupport>();

	public bool IncludeSelfWeight { get; set; } = true;

	public bool ApplyPlanarRestraint { get; set; } = true;

	public bool ReleaseWebEnds { get; set; } = true;

	public bool ReleaseChordEnds { get; set; }

	public string MaterialGrade { get; set; } = "CCT34";

	internal static bool xJeKC8QhUR7DVC0PNnNH()
	{
		return EEh9JgQhHklH3jExau8O == null;
	}
}

using System.Collections.Generic;

namespace HtStructural.Addin.Models;

public class FoundationGridDimSettings
{
	internal static object hLGpvVh48Dp20Fy7WR4w;

	public string DimensionTypeName { get; set; }

	public double OffsetToFoundation { get; set; } = 500.0;

	public bool CreateOverallDimension { get; set; }

	public bool DimTop { get; set; } = true;

	public bool DimBottom { get; set; }

	public bool DimLeft { get; set; } = true;

	public bool DimRight { get; set; }

	public List<string> SelectedSubcategories { get; set; } = new List<string>();

	public List<string> KnownSubcategories { get; set; } = new List<string>();

	public Dictionary<string, string> FamilyKindMap { get; set; } = new Dictionary<string, string>();

	public List<string> IsolatedSelectedSubcategories { get; set; }

	public List<string> IsolatedKnownSubcategories { get; set; }

	public List<string> PileSelectedSubcategories { get; set; }

	public List<string> PileKnownSubcategories { get; set; }

	internal static bool AHiot5h45KCQYVx4R6PA()
	{
		return hLGpvVh48Dp20Fy7WR4w == null;
	}
}

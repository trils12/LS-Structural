using System.Collections.Generic;

namespace HtStructural.Addin.Windows;

public class TagAlignmentTabSettings
{
	internal static object Tmxc9Nh5hjrlM4nQOtTQ;

	public string AlignmentPattern { get; set; } = "UpperRight";

	public double Angle { get; set; } = 45.0;

	public double DiagonalLength { get; set; } = 700.0;

	public double ElbowToTag { get; set; } = 500.0;

	public double LandingDistance { get; set; } = 500.0;

	public double VerticalSpacing { get; set; } = 600.0;

	public double HorizontalSpacing { get; set; } = 1000.0;

	public bool AttachedLeader { get; set; } = true;

	public bool KeepSelection { get; set; }

	public bool DeleteOldTags { get; set; }

	public bool HideLeader { get; set; }

	public string LeaderSide { get; set; } = "auto";

	public string SelectedTagName { get; set; }

	public string SelectedCategoryName { get; set; }

	public string BeamSide { get; set; } = "Top";

	public double BeamEdgeOffset { get; set; } = 200.0;

	public bool UseShortSpanTag { get; set; }

	public double ShortSpanThreshold { get; set; } = 1000.0;

	public string ShortSpanTagName { get; set; }

	public string FloorOrientation { get; set; } = "Horizontal";

	public double FloorOffsetX { get; set; }

	public double FloorOffsetY { get; set; }

	public bool UseTypeFilter { get; set; }

	public List<string> FilterTypes { get; set; } = new List<string>();

	internal static bool kZg4lnh5wBj5lQkFGhRB()
	{
		return Tmxc9Nh5hjrlM4nQOtTQ == null;
	}
}

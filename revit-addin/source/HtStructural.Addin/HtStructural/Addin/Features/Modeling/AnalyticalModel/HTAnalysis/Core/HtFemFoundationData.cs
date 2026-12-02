using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtFemFoundationData
{
	private static object Gxs7OI6oCAsByRsa1KHO;

	public double DefaultStripBeamWidth { get; set; } = 0.5;

	public double DefaultStripBeamHeight { get; set; } = 0.7;

	public double DefaultStripFlangeWidth { get; set; } = 1.2;

	public double DefaultStripFlangeThickness { get; set; } = 0.3;

	public double DefaultStripRtc { get; set; } = 180.0;

	public double DefaultSoilCz { get; set; } = 30000.0;

	public string StripDirectionMode { get; set; } = "both";

	public bool StripOuterWingMode { get; set; } = true;

	public bool ShowStripMiters { get; set; } = true;

	public bool ShowStripHatch { get; set; } = true;

	public bool ShowStripFlanges { get; set; } = true;

	public bool ShowStripBeamWebs { get; set; }

	public double DefaultCapHeight { get; set; } = 0.7;

	public double DefaultPileKz { get; set; } = 25000.0;

	public double DefaultRallow { get; set; } = 400.0;

	public double DefaultPileDiameter { get; set; } = 0.3;

	public string DefaultPileShape { get; set; } = "Round";

	public double DefaultEdgeDistanceC0 { get; set; } = 0.25;

	public double DefaultPileSpacing { get; set; } = 0.9;

	public double DefaultBeamWidth { get; set; } = 0.3;

	public double DefaultBeamHeight { get; set; } = 0.6;

	public List<HtStripFootingModel> StripFootings { get; set; } = new List<HtStripFootingModel>();

	public List<HtSoilBay> SoilBays { get; set; } = new List<HtSoilBay>();

	public List<HtOuterVertex> OuterPolygon { get; set; } = new List<HtOuterVertex>();

	public List<HtTieBeamModel> TieBeams { get; set; } = new List<HtTieBeamModel>();

	public List<HtPileCapModel> PileCaps { get; set; } = new List<HtPileCapModel>();

	public List<HtPileModel> AllPiles { get; set; } = new List<HtPileModel>();

	public List<HtColumnBaseReaction> AllBaseReactions { get; set; } = new List<HtColumnBaseReaction>();

	public List<HtFoundationComboItem> FoundationCombos { get; set; } = new List<HtFoundationComboItem>();

	public bool IsSolved { get; set; }

	internal static bool JjNGgr6oil41vjjcDiSt()
	{
		return Gxs7OI6oCAsByRsa1KHO == null;
	}
}

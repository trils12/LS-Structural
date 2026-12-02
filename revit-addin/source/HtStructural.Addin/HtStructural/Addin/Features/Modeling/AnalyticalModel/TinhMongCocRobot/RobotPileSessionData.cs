using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongCocRobot;

[Serializable]
public class RobotPileSessionData
{
	private static RobotPileSessionData JiHXlp6sVGt0Q5wxnnoC;

	public PileInfo Pile { get; set; }

	public DesignParameters DesignParams { get; set; }

	public double CustomRk { get; set; }

	public List<SoilLayer> SoilLayers { get; set; } = new List<SoilLayer>();

	public List<SptDataPoint> SptDataPoints { get; set; } = new List<SptDataPoint>();

	public string SelectedSpringProperty { get; set; }

	public string SelectedSlabSection { get; set; }

	public string SelectedConcreteMat { get; set; }

	public string SelectedBeamMat { get; set; }

	public string SelectedFrameSection { get; set; }

	public string SelectedModelStory { get; set; }

	public string SelectedCheckStory { get; set; }

	public List<WindComboFilterItem> ComboFilters { get; set; } = new List<WindComboFilterItem>();

	public List<FilterItem> StoryFilters { get; set; } = new List<FilterItem>();

	public List<EtabsColumnReaction> RobotReactions { get; set; } = new List<EtabsColumnReaction>();

	public List<FoundationBeamItem> GradeBeams { get; set; } = new List<FoundationBeamItem>();

	public List<FoundationOverrideDto> Overrides { get; set; } = new List<FoundationOverrideDto>();

	public bool ShowGrid { get; set; } = true;

	public bool ShowColumns { get; set; } = true;

	public bool ShowBeams { get; set; } = true;

	public bool ShowSlabs { get; set; } = true;

	public bool ShowRobotSlabs { get; set; } = true;

	public bool ShowCheckText { get; set; } = true;

	public bool ShowFoundationMark { get; set; } = true;

	public bool ShowFoundationSize { get; set; }

	public bool ShowPunchingStatus { get; set; }

	public bool ShowFs { get; set; }

	public bool ShowBeamMark { get; set; } = true;

	public bool ShowBeamSize { get; set; }

	internal static bool uVvHPx6sneeRmRibZc2D()
	{
		return JiHXlp6sVGt0Q5wxnnoC == null;
	}
}

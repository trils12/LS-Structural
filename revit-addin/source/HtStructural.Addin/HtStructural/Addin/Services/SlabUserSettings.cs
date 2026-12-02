using HtStructural.Addin.Models;
using HtStructural.Addin.Windows;

namespace HtStructural.Addin.Services;

public class SlabUserSettings
{
	internal static object DyZkV8wU6Dnl7yUixDn2;

	public RebarInfoSettings InfoSettings { get; set; } = new RebarInfoSettings();

	public double Cover { get; set; } = 20.0;

	public string HatLengthFactor { get; set; } = "L/4";

	public double L4Rounding { get; set; } = 50.0;

	public double MinHatSpan { get; set; } = 800.0;

	public double BendLengthA { get; set; } = 150.0;

	public double BendLengthB { get; set; } = 100.0;

	public bool IsCreateBottom { get; set; } = true;

	public bool IsCreateTop { get; set; }

	public bool IsInvertBottom { get; set; }

	public bool IsInvertTop { get; set; }

	public bool IsCreateBottomHook { get; set; }

	public bool UseVaryingConstraints { get; set; }

	public string BottomHookType { get; set; } = "None";

	public double BottomHookLengthX { get; set; }

	public double BottomHookLengthY { get; set; }

	public bool IsCreateTopHook { get; set; }

	public string TopHookType { get; set; } = "None";

	public bool IsCreateTopAdd { get; set; } = true;

	public bool ExtendTopAddToCantileverBoundary { get; set; }

	public bool IsCreateTopAddDistribution { get; set; } = true;

	public bool IsCreate2DPresentation { get; set; } = true;

	public SlabDrawingMode DrawingMode { get; set; }

	public string TopAddDistributionDiameter { get; set; } = "D6";

	public double TopAddDistributionSpacing { get; set; } = 300.0;

	public bool IsCreateSpacer { get; set; }

	public string SpacerDiameter { get; set; } = "D10";

	public double SpacerSpacingX { get; set; } = 1000.0;

	public double SpacerSpacingY { get; set; } = 1000.0;

	public double SpacerHookLength { get; set; } = 200.0;

	public bool IgnoreSmallHoles { get; set; }

	public double SmallHoleThreshold { get; set; } = 1000.0;

	public double SplitThreshold { get; set; } = 100.0;

	public double CoverTop { get; set; } = 15.0;

	public double CoverBottom { get; set; } = 15.0;

	public double CoverAnchor { get; set; } = 15.0;

	public double BeamTolerance { get; set; } = 500.0;

	public double EdgeBeamWidth { get; set; } = 300.0;

	public double InternalBeamWidth { get; set; } = 300.0;

	internal static bool TUJrPRwUr3RIG34lcBmP()
	{
		return DyZkV8wU6Dnl7yUixDn2 == null;
	}
}

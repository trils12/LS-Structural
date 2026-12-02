namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;

public class LongitudinalBeamSectionSettings
{
	private static object foslfewhMTwZLkdGXcoG;

	public int ScaleMCD { get; set; } = 50;

	public int ScaleMCN { get; set; } = 25;

	public double OffsetTop { get; set; }

	public double OffsetBottom { get; set; }

	public double OffsetSide { get; set; }

	public double FarClipOffset { get; set; }

	public double McdOffsetTop { get; set; } = 200.0;

	public double McdOffsetBottom { get; set; } = 200.0;

	public double McdOffsetSide { get; set; } = 200.0;

	public double McdFarClipOffset { get; set; } = 300.0;

	public double McnOffsetTop { get; set; } = 200.0;

	public double McnOffsetBottom { get; set; } = 200.0;

	public double McnOffsetSide { get; set; } = 200.0;

	public double McnFarClipOffset { get; set; } = 300.0;

	public string NamingRule { get; set; } = "CHI TIẾT DẦM {Mark}";

	public string McnNamingRule { get; set; } = "MCN DẦM {Mark}";

	public bool DeduplicateMcnBySection { get; set; } = true;

	public bool AutoHighlightRevit { get; set; } = true;

	public bool CloseAfterCreate { get; set; }

	public bool GroupCoaxial { get; set; } = true;

	public bool PlaceOnSheet { get; set; }

	public string SelectedSheetName { get; set; } = "";

	public double ViewSpacing { get; set; } = 150.0;

	public bool IsCreateLongitudinal { get; set; } = true;

	public bool IsCreateCrossSection { get; set; }

	public double MaxSpanLength { get; set; } = 2000.0;

	public bool UniqueMarkOnly { get; set; }

	public bool IgnoreHeightDifference { get; set; }

	public int MaxHeightDifference { get; set; } = 500;

	public string SelectedViewTypeXName { get; set; } = "";

	public string SelectedViewTypeYName { get; set; } = "";

	public string SelectedDetailTypeXName { get; set; } = "";

	public string SelectedDetailTypeYName { get; set; } = "";

	public bool ReverseMcdX { get; set; }

	public bool ReverseMcdY { get; set; }

	public bool ReverseMcnX { get; set; }

	public bool ReverseMcnY { get; set; }

	public string SelectedDirectionFilter { get; set; } = "Tất cả";

	public string SelectedLevelFilter { get; set; } = "Tất cả";

	internal static bool ScMiXawh9ym0HPVmqlUT()
	{
		return foslfewhMTwZLkdGXcoG == null;
	}
}

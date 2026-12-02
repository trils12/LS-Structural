using System.Collections.Generic;
using HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Services;

public class Section2DElementStateDto
{
	internal static object Ht1C8cw4mSRCCj2p0lrp;

	public Section2DCategory Category { get; set; }

	public FoundationSubType FoundationSubType { get; set; }

	public string Mark { get; set; } = "";

	public string LevelName { get; set; } = "";

	public double WidthMm { get; set; }

	public double HeightMm { get; set; }

	public double LengthMm { get; set; }

	public double SlabLeftThickMm { get; set; }

	public double SlabRightThickMm { get; set; }

	public double BaseHeightH1Mm { get; set; }

	public double ChamferHeightH2Mm { get; set; }

	public double ColWidthMm { get; set; }

	public double ColDepthMm { get; set; }

	public string GridAxisName { get; set; } = "1";

	public double SupportLeftMm { get; set; } = -1.0;

	public double SupportRightMm { get; set; } = -1.0;

	public Section2DRebarSpec RebarSpec { get; set; } = new Section2DRebarSpec();

	public List<long> CreatedViewIdValues { get; set; } = new List<long>();

	public string StatusText { get; set; } = "";

	public string UpdatedAtIso { get; set; } = "";

	internal static bool Poe9t3w4jSbM09ijPyv1()
	{
		return Ht1C8cw4mSRCCj2p0lrp == null;
	}
}

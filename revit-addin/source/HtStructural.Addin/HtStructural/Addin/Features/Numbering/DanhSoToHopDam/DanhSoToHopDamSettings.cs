namespace HtStructural.Addin.Features.Numbering.DanhSoToHopDam;

public class DanhSoToHopDamSettings
{
	internal static object bcqG3PwB2AviiDMdXrST;

	public string NameFormat { get; set; } = "";

	public string LevelPrefix { get; set; } = "";

	public bool SeparateByDirection { get; set; }

	public bool GroupContinuousBeams { get; set; }

	public bool UniqueNamePerBeam { get; set; }

	public bool OnlyIndexIfMultiSpan { get; set; }

	public bool GroupSegmentsByOldMark { get; set; }

	public string SelectedParameter { get; set; } = "Mark";

	public int StartNumber { get; set; }

	public bool GroupIdenticalBeams { get; set; }

	public double GeometryTolerance { get; set; }

	public bool CheckBaseLength { get; set; }

	public bool CheckCutLength { get; set; }

	public bool CheckVolume { get; set; }

	public bool CheckSupportConditions { get; set; }

	public bool ColorizeBeamsByMark { get; set; }

	public bool FilterDirectionX { get; set; } = true;

	public bool FilterDirectionY { get; set; } = true;

	public bool FilterDirectionSkew { get; set; } = true;

	public bool EnableLengthFilter { get; set; }

	public double MinLengthFilter { get; set; }

	public double MaxLengthFilter { get; set; } = 15000.0;

	internal static bool IUDx31wBfDWek1Ghelc1()
	{
		return bcqG3PwB2AviiDMdXrST == null;
	}
}

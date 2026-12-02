using System.IO;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.mbCtMongCoc;

public class MbCtMongCocSettings
{
	private static object oxO6OOQUGk8yAsWAHtik;

	public string SelectedDimTypeName { get; set; } = "BS - Linear 2.0mm F-0.8 Arial";

	public bool IsCreateGridDim { get; set; } = true;

	public double GridDimOffsetBottom { get; set; } = 200.0;

	public double GridDimOffsetLeft { get; set; } = 200.0;

	public bool IsCreatePileDim { get; set; } = true;

	public double PileDimOffsetTop { get; set; } = 200.0;

	public double PileDimOffsetRight { get; set; } = 200.0;

	public bool IsCreateOuterDim { get; set; } = true;

	public double OuterDimOffset { get; set; } = 300.0;

	public bool IsCreateDetailDim { get; set; } = true;

	public double DetailDimOffsetTop { get; set; } = 100.0;

	public double DetailDimOffsetLeft { get; set; } = 100.0;

	public double OuterDimOffsetTop { get; set; } = 300.0;

	public double OuterDimOffsetLeft { get; set; } = 300.0;

	public double GridDimOffsetTop { get; set; } = 200.0;

	public double GridDimOffsetRight { get; set; } = 200.0;

	public bool IsCreateGridDimTopRight { get; set; } = true;

	public bool IsAutoRotateDim { get; set; }

	public double ManualDirectionX { get; set; } = 1.0;

	public double ManualDirectionY { get; set; }

	public bool IsTagBottomXRebar { get; set; } = true;

	public bool IsTagBottomYRebar { get; set; } = true;

	public bool IsTagTopXRebar { get; set; } = true;

	public bool IsTagTopYRebar { get; set; } = true;

	public string SelectedMainTagTypeName { get; set; } = "A3_P_RT_DK&KC_BOT";

	public string SelectedSecondaryTagTypeName { get; set; } = "A3_P_RT_SL&DK_BOT";

	public double TagOffsetFromEdge { get; set; } = 250.0;

	public double TagShiftAlongX { get; set; }

	public double TagShiftAlongY { get; set; }

	public bool IsCreateBendingDetail { get; set; } = true;

	public double BdOffsetFromEdge { get; set; } = 150.0;

	public double BdShiftAlongX { get; set; }

	public double BdShiftAlongY { get; set; }

	public double BdOffsetTopX { get; set; }

	public double BdOffsetBottomX { get; set; }

	public double BdOffsetTopY { get; set; }

	public double BdOffsetBottomY { get; set; }

	public string BdLineStyleName { get; set; } = "Thin Lines";

	public string SelectedBdTypeName { get; set; } = "";

	public bool IsBdOverrideEnabled { get; set; }

	public string BdTopPatternName { get; set; } = "";

	public byte BdTopColorR { get; set; } = byte.MaxValue;

	public byte BdTopColorG { get; set; }

	public byte BdTopColorB { get; set; }

	public int BdTopWeight { get; set; } = -1;

	public string BdBottomPatternName { get; set; } = "";

	public byte BdBottomColorR { get; set; }

	public byte BdBottomColorG { get; set; }

	public byte BdBottomColorB { get; set; } = byte.MaxValue;

	public int BdBottomWeight { get; set; } = -1;

	public string BottomXComment { get; set; } = "Thép lớp dưới PX";

	public string BottomYComment { get; set; } = "Thép lớp dưới PY";

	public string TopXComment { get; set; } = "Thép lớp trên PX";

	public string TopYComment { get; set; } = "Thép lớp trên PY";

	public string StirrupComment { get; set; } = "Đai";

	public bool IsCreateBreakLine { get; set; } = true;

	public string BreakLineFamilyName { get; set; } = "@BS-Break Line _Nhieu ty le";

	public string BreakLineFamilyTypeName { get; set; }

	public double BreakLineOffset { get; set; } = 100.0;

	public string SelectedFoundationTypeName { get; set; }

	public string SelectedPlanViewFamilyTypeName { get; set; } = "";

	public bool IsSplitTopBottomPlanViews { get; set; } = true;

	public string SelectedBottomViewTemplateName { get; set; } = "";

	public string SelectedTopViewTemplateName { get; set; } = "";

	public bool CleanupTags { get; set; } = true;

	public bool CleanupDimensions { get; set; } = true;

	public bool CleanupDetailLines { get; set; } = true;

	public bool CleanupDetailComponents { get; set; } = true;

	public static MbCtMongCocSettings Load(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<MbCtMongCocSettings>(File.ReadAllText(path)) ?? new MbCtMongCocSettings();
			}
		}
		catch
		{
		}
		return new MbCtMongCocSettings();
	}

	public void Save(string path)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(this);
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	internal static bool nofxZYQUhPL3EsT6wWtk()
	{
		return oxO6OOQUGk8yAsWAHtik == null;
	}
}

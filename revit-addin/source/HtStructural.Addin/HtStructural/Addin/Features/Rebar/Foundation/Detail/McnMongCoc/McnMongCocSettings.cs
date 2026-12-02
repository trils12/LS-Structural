using System.IO;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongCoc;

public class McnMongCocSettings
{
	private static object jupZMQQngnUWgliec5gS;

	public string SelectedDimTypeName { get; set; } = "BS - Linear 2.0mm F-0.8 Arial";

	public double DimOffsetHeight { get; set; } = 250.0;

	public double DimOffsetBottom { get; set; } = 300.0;

	public bool IsCreateDimHeight { get; set; } = true;

	public bool IsCreateDimBottom { get; set; } = true;

	public bool IsCreateSpotElevation { get; set; } = true;

	public string SelectedSpotElevationTypeName { get; set; } = "BS-2-Cao độ mặt đứng";

	public double ElevationOffsetX { get; set; } = 300.0;

	public int TagOptionMode { get; set; }

	public bool IsTagTopRebar { get; set; } = true;

	public bool IsTagBottomRebar { get; set; } = true;

	public bool IsTagSideRebar { get; set; } = true;

	public bool IsTagVerticalRebar { get; set; } = true;

	public string SelectedMainTagTypeName { get; set; } = "A3_P_RT_DK&KC_BOT";

	public string SelectedLeftTagTypeName { get; set; } = "A3_P_RT_DK&KC_BOT";

	public string SelectedRightTagTypeName { get; set; } = "A3_P_RT_DK&KC_BOT";

	public string SelectedSideTagTypeName { get; set; } = "A3_P_RT_SL&DK_BOT";

	public string SelectedVerticalTagTypeName { get; set; } = "A3_P_RT_SL&DK_BOT";

	public double TagOffsetX { get; set; } = 250.0;

	public double TagStepY { get; set; } = 100.0;

	public double TagTopParallelOffsetY { get; set; } = 100.0;

	public double TagTopDotOffsetY { get; set; } = -80.0;

	public double TagBotParallelOffsetY { get; set; } = 100.0;

	public double TagBotDotOffsetY { get; set; } = -80.0;

	public double TagSideOffsetY { get; set; }

	public double TagVerticalOffsetY { get; set; }

	public double TagVerticalOffsetX { get; set; } = 200.0;

	public double TopTagOffsetMM { get; set; } = 150.0;

	public double BottomTagOffsetMM { get; set; } = 200.0;

	public double ShoulderLengthMM { get; set; } = 8.0;

	public double LongitudinalTagShiftMM { get; set; } = 150.0;

	public string TopLayerComment { get; set; } = "Thép lớp trên";

	public string BottomLayerComment { get; set; } = "Thép lớp dưới";

	public string SideHorizontalLayerComment { get; set; } = "Thép hông ngang";

	public string SideVerticalLayerComment { get; set; } = "Thép hông đứng";

	public string ConstructionLayerComment { get; set; } = "Thép cấu tạo";

	public bool IsCreateBreakLine { get; set; } = true;

	public string BreakLineFamilyName { get; set; } = "@BS-Break Line _Nhieu ty le";

	public string BreakLineFamilyTypeName { get; set; }

	public double BreakLineColumnOffset { get; set; } = 100.0;

	public double BreakLineBeamOffset { get; set; } = 100.0;

	public bool IsCreateBreakLineSlab { get; set; } = true;

	public double BreakLineSlabOffset { get; set; } = 150.0;

	public bool IsPlace2DPile { get; set; } = true;

	public string PileFamilyName { get; set; } = "02-Family Cọc 2D v2";

	public string PileFamilyTypeName { get; set; } = "D250";

	public double PileMaxWidth { get; set; } = 1500.0;

	public string SelectedFoundationTypeName { get; set; }

	public string SelectedSectionViewFamilyTypeName { get; set; } = "";

	public string SelectedSectionViewTemplateName { get; set; } = "";

	public bool CleanupTags { get; set; } = true;

	public bool CleanupDimensions { get; set; } = true;

	public bool CleanupDetailLines { get; set; } = true;

	public bool CleanupDetailComponents { get; set; } = true;

	public static McnMongCocSettings Load(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<McnMongCocSettings>(File.ReadAllText(path)) ?? new McnMongCocSettings();
			}
		}
		catch
		{
		}
		return new McnMongCocSettings();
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

	internal static bool w0pPZAQnaBFk8MyQ4Jl0()
	{
		return jupZMQQngnUWgliec5gS == null;
	}
}

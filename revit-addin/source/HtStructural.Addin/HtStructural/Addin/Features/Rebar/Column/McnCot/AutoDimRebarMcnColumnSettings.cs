using System.IO;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Column.McnCot;

public class AutoDimRebarMcnColumnSettings
{
	private static object lfVSZgwkROQwVWWa88y7;

	public string SelectedDimensionTypeName { get; set; } = "BS - Linear 2.0mm F-0.8 Arial";

	public double DimOffsetX { get; set; } = 150.0;

	public double DimOffsetY { get; set; } = 200.0;

	public bool IsTagMainBar { get; set; } = true;

	public string SelectedTagTypeName { get; set; } = "A3_P_Host_SL&DK_BOT";

	public string SelectedTagTypeName_Detail { get; set; }

	public double TagLeaderLength { get; set; } = 300.0;

	public double TagOffsetX { get; set; } = 250.0;

	public double TagOffsetY { get; set; } = 100.0;

	public bool IsTagStirrup { get; set; } = true;

	public string SelectedStirrupTagTypeName { get; set; } = "A3_P_RT_DK&KC_BOT";

	public double StirrupTagOffsetX { get; set; } = 250.0;

	public double StirrupTagOffsetY { get; set; } = -180.0;

	public double StirrupLeaderOffsetX { get; set; }

	public bool IsTagHook { get; set; } = true;

	public string SelectedHookTagTypeName { get; set; } = "A3_P_RT_DK&KC_BOT";

	public double HookTagOffsetX { get; set; } = 250.0;

	public double HookTagOffsetY { get; set; }

	public bool IsCreateBendingDetail { get; set; } = true;

	public bool IsBendingDetailAbove { get; set; } = true;

	public double BendingDetailOffsetX { get; set; } = 400.0;

	public double BendingDetailOffsetY { get; set; } = 400.0;

	public double BendingDetailScale { get; set; } = 1.0;

	public string SelectedBendingDetailTypeName { get; set; } = "BS_2D_1.8mm";

	public string SelectedDetailLineStyleName { get; set; }

	public string SelectedTextTypeName { get; set; }

	public bool IsCreateAnnotationTable { get; set; }

	public double TableOffsetX { get; set; }

	public double TableOffsetY { get; set; } = 300.0;

	public double TableRowHeight { get; set; } = 150.0;

	public double TableColWidth1 { get; set; } = 600.0;

	public double TableColWidth2 { get; set; } = 400.0;

	public string TableLabel1 { get; set; } = "THÉP CHỦ";

	public string TableLabel2 { get; set; } = "ĐAI TRÊN & DƯỚI";

	public string TableLabel3 { get; set; } = "ĐAI GIỮA";

	public bool IsShowDiameterLabels { get; set; }

	public double DiameterLabelOffset { get; set; } = 50.0;

	public string SelectedDiameterLabelTextTypeName { get; set; }

	public bool IsSeparateStructuralStirrup { get; set; }

	public double TableColWidth3 { get; set; } = 350.0;

	public string TableLabelStructural { get; set; } = "C.TẠO";

	public bool CleanupTags { get; set; } = true;

	public bool CleanupDimensions { get; set; } = true;

	public bool CleanupBendingDetails { get; set; } = true;

	public bool CleanupTextNotes { get; set; }

	public bool CleanupDetailLines { get; set; }

	public static AutoDimRebarMcnColumnSettings Load(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<AutoDimRebarMcnColumnSettings>(File.ReadAllText(path)) ?? new AutoDimRebarMcnColumnSettings();
			}
		}
		catch
		{
		}
		return new AutoDimRebarMcnColumnSettings();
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

	internal static bool P0Tip6wkJsXmAke72C0s()
	{
		return lfVSZgwkROQwVWWa88y7 == null;
	}
}

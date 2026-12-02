using System.IO;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Column.McdCot;

public class AutoDimRebarMcdColumnSettings
{
	internal static object nLbUGdwk7VJ2VTe8GyDB;

	public string SelectedDimensionTypeName { get; set; } = "BS - Linear 2.0mm F-0.8 Arial";

	public bool IsDimStirrupZone { get; set; } = true;

	public double DimStirrupZoneOffsetX { get; set; } = 200.0;

	public bool IsDimFoundationHeight { get; set; } = true;

	public bool IsDimLevelToLevel { get; set; } = true;

	public double DimLevelOffsetX { get; set; } = 400.0;

	public bool IsDimContinuousHeight { get; set; } = true;

	public double DimContinuousOffsetX { get; set; } = 200.0;

	public bool IsTagStirrupZone { get; set; } = true;

	public string SelectedStirrupTagTypeName { get; set; } = "A3_P_RT_DK&KC_BOT";

	public double StirrupTagOffsetX { get; set; } = 350.0;

	public double StirrupTagOffsetY { get; set; }

	public bool IsCreateBendingDetail { get; set; } = true;

	public string SelectedBendingDetailTypeName { get; set; } = "BS_2D_1.8mm";

	public double BendingDetailOffsetX { get; set; } = 500.0;

	public double BendingDetailSpacingX { get; set; } = 300.0;

	public double BendingDetailSpacingY { get; set; } = 200.0;

	public string SelectedMainBarTagTypeName { get; set; } = "A3_P_Host_SL&DK_BOT";

	public double MainBarTagOffsetX { get; set; }

	public double MainBarTagOffsetY { get; set; }

	public bool IsDrawBeamSlabLines { get; set; } = true;

	public string SelectedBreakLineFamilyName { get; set; } = "";

	public double BreakLineOffset { get; set; } = 50.0;

	public bool IsDrawRebarEndSymbol { get; set; } = true;

	public double RebarEndSymbolSize { get; set; } = 30.0;

	public bool CleanupTags { get; set; } = true;

	public bool CleanupDimensions { get; set; } = true;

	public bool CleanupBendingDetails { get; set; } = true;

	public bool CleanupTextNotes { get; set; }

	public bool CleanupBreakLines { get; set; } = true;

	public static AutoDimRebarMcdColumnSettings Load(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<AutoDimRebarMcdColumnSettings>(File.ReadAllText(path)) ?? new AutoDimRebarMcdColumnSettings();
			}
		}
		catch
		{
		}
		return new AutoDimRebarMcdColumnSettings();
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

	internal static bool sKx3lrwkOkcYQEimjtrS()
	{
		return nLbUGdwk7VJ2VTe8GyDB == null;
	}
}

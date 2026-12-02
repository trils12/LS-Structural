namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;

public sealed class CadSettings
{
	internal static object Ka9ET2rHlI8gUxCEXuPS;

	public string CoreConsolePath { get; set; } = "C:\\Program Files\\Autodesk\\AutoCAD 2024\\accoreconsole.exe";

	public string BackendPath { get; set; } = "";

	public string CacheFolder { get; set; } = "";

	public string FrameBlock { get; set; } = "HT_VIEW_FRAME";

	public string FrameLayer { get; set; } = "HT_RVT_FRAME";

	public bool ContainerMode { get; set; }

	public bool DetectRectangles { get; set; }

	public double UnitlessToMillimeters { get; set; } = 1.0;

	public double ContentScale { get; set; } = 1.0;

	public bool AutoRename { get; set; } = true;

	public bool AutoCreateSheet { get; set; }

	public bool ApplyChangedScale { get; set; } = true;

	public string TargetSheetUniqueId { get; set; } = "";

	public string TitleBlockUniqueId { get; set; } = "";

	public string DraftingTypeUniqueId { get; set; } = "";

	public string AllowedScales { get; set; } = "5,10,20,25,50,75,100,150,200";

	public int DefaultScale { get; set; } = 100;

	public bool AutoFit { get; set; }

	public double SlotWidthMm { get; set; } = 350.0;

	public double SlotHeightMm { get; set; } = 240.0;

	public int TimeoutSeconds { get; set; } = 300;

	internal static bool uF3Z7ArHMZHdqlY15hCP()
	{
		return Ka9ET2rHlI8gUxCEXuPS == null;
	}
}

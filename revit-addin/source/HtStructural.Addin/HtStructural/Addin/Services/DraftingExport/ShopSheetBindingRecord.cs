using System.Collections.Generic;

namespace HtStructural.Addin.Services.DraftingExport;

public class ShopSheetBindingRecord
{
	private static object v0eRxUwCY7RCW1VEIHcT;

	public string Domain { get; set; } = "";

	public bool IsPerComponentView { get; set; }

	public bool IsScheduleSheet { get; set; }

	public string ScheduleScope { get; set; } = "";

	public string ScheduleComponentKey { get; set; } = "";

	public string ScheduleComponentName { get; set; } = "";

	public string LastAutoViewName { get; set; } = "";

	public int PageOrder { get; set; }

	public string ViewName { get; set; } = "";

	public string ViewUniqueId { get; set; } = "";

	public string SheetUniqueId { get; set; } = "";

	public string ViewportUniqueId { get; set; } = "";

	public string SheetNumber { get; set; } = "";

	public string SheetName { get; set; } = "";

	public string TitleBlockSymbolUniqueId { get; set; } = "";

	public double FrameScale { get; set; } = 25.0;

	public double InnerWidthMm { get; set; }

	public double InnerHeightMm { get; set; }

	public double PadLeftMm { get; set; }

	public double PadBottomMm { get; set; }

	public List<ShopSlotBindingRecord> Slots { get; set; } = new List<ShopSlotBindingRecord>();

	internal static bool t6nnjxwCdUEdCKFIwjGq()
	{
		return v0eRxUwCY7RCW1VEIHcT == null;
	}
}

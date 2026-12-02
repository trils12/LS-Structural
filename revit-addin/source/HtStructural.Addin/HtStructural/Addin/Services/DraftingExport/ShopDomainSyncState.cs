using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Services.DraftingExport;

public class ShopDomainSyncState
{
	private static object N47ylSwiMed5Nt1QxusP;

	public string Domain { get; set; } = "";

	public List<string> ExportedComponentNames { get; set; } = new List<string>();

	public List<ShopSheetBindingRecord> RevitSheets { get; set; } = new List<ShopSheetBindingRecord>();

	public List<ShopCadSlotRecord> CadSlots { get; set; } = new List<ShopCadSlotRecord>();

	public List<ShopScheduleRowOverride> ScheduleOverrides { get; set; } = new List<ShopScheduleRowOverride>();

	public List<ShopComponentScheduleCacheRecord> ComponentScheduleCache { get; set; } = new List<ShopComponentScheduleCacheRecord>();

	public DateTime LastUpdatedUtc { get; set; }

	internal static bool p7FMZpwi9pKnesrq23IX()
	{
		return N47ylSwiMed5Nt1QxusP == null;
	}
}

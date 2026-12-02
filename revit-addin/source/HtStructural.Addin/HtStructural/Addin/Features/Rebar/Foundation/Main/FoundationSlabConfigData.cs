using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Rebar.Foundation.Main;

public class FoundationSlabConfigData
{
	private static object ti8Qu3wzORLJIho0LtOD;

	public string Mark { get; set; }

	public DateTime LastSaved { get; set; }

	public double CoverTop { get; set; }

	public double CoverBottom { get; set; }

	public double CoverSide { get; set; }

	public string TopLayerName { get; set; }

	public string BottomLayerName { get; set; }

	public string ReinforceLayerName { get; set; }

	public string SideVerticalLayerName { get; set; }

	public string SideHorizontalLayerName { get; set; }

	public string ConstructionLayerName { get; set; }

	public List<FoundationRebarSetConfig> TopRebarList { get; set; }

	public List<FoundationRebarSetConfig> BottomRebarList { get; set; }

	public List<FoundationReinforceConfig> BottomReinforceList { get; set; }

	public List<FoundationRebarSetConfig> SideVerticalRebarList { get; set; }

	public List<FoundationRebarSetConfig> SideHorizontalRebarList { get; set; }

	public List<FoundationConstructionConfig> ConstructionRebarList { get; set; }

	public List<FoundationOtherConstructionConfig> OtherConstructionRebarList { get; set; }

	public bool IsTopSwap { get; set; }

	public bool IsBottomSwap { get; set; }

	public FoundationCoreRebarSettingsConfig CoreRebarSettings { get; set; }

	internal static bool p4EF3NwzqPUCyQbc4ZEZ()
	{
		return ti8Qu3wzORLJIho0LtOD == null;
	}
}

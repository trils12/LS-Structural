using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

public class EtabsExportData
{
	private static object F0hWBl6IeueR18v4405q;

	public List<EtabsGridInfo> Grids { get; set; } = new List<EtabsGridInfo>();

	public List<EtabsStoryInfo> Stories { get; set; } = new List<EtabsStoryInfo>();

	public List<EtabsMaterialInfo> Materials { get; set; } = new List<EtabsMaterialInfo>();

	public List<EtabsSectionInfo> FrameSections { get; set; } = new List<EtabsSectionInfo>();

	public List<EtabsAreaSectionInfo> AreaSections { get; set; } = new List<EtabsAreaSectionInfo>();

	public List<EtabsFrameInfo> Frames { get; set; } = new List<EtabsFrameInfo>();

	public List<EtabsAreaInfo> Areas { get; set; } = new List<EtabsAreaInfo>();

	public List<EtabsLoadCaseInfo> LoadCases { get; set; } = new List<EtabsLoadCaseInfo>();

	public List<EtabsLoadComboInfo> LoadCombos { get; set; } = new List<EtabsLoadComboInfo>();

	public List<EtabsLoadAssignment> LoadAssignments { get; set; } = new List<EtabsLoadAssignment>();

	internal static bool dUDTrQ6Il73NjUH2AWIM()
	{
		return F0hWBl6IeueR18v4405q == null;
	}
}

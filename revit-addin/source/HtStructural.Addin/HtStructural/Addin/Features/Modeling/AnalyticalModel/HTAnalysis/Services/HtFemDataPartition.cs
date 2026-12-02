using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Services;

[Flags]
public enum HtFemDataPartition
{
	None = 0,
	ProjectInfo = 1,
	Geometry = 2,
	Loads = 4,
	AnalysisResults = 8,
	DesignRebar = 0x10,
	Foundation = 0x20,
	All = ProjectInfo | Geometry | Loads | AnalysisResults | DesignRebar | Foundation
}

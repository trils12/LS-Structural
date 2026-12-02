using System.Collections.Generic;
using System.Collections.ObjectModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public interface ILoadCaseDisplayHost
{
	HtFemEngine Engine { get; }

	ObservableCollection<HtRevitLoadCase> DisplayLoadCases { get; }

	HtRevitLoadCase? SelectedDisplayLoadCase { get; set; }

	IList<string> AvailableCaseItems { get; }

	void tCqhw5ShKHH();

	void RHThwuH2nq0();

	void CkThwIcNTNH();

	void lxfhwSHmRO6();

	void y1dhwPJkOZZ(string string_0);
}

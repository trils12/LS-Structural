using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public interface ILoadComboHost
{
	HtFemEngine Engine { get; }

	ObservableCollection<HtRevitLoadCombination> DisplayLoadCombos { get; }

	HtRevitLoadCombination? SelectedCombo { get; }

	IList<string> AvailableCaseItems { get; }

	string ActiveCase { get; set; }

	void rUShwOQA65r(HtRevitLoadCombination? htRevitLoadCombination_0);

	void mlVhwXq74Hw();

	void lxfhwSHmRO6();

	void y1dhwPJkOZZ(string string_0);

	void h31hwyQkiks();
}

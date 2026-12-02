using System.Collections.Generic;

namespace HtStructural.Addin.Unsorted;

public interface IEtabsAnalysisProvider
{
	bool RunAnalysis(out string error);

	bool cgdhGhBKIDf(IEnumerable<string> ienumerable_0, out List<EtabsMemberForce> list_0, out string string_0);

	bool LErhGwd1Q3K(IEnumerable<string> ienumerable_0, out List<EtabsNodeDisplacement> list_0, out string string_0);
}

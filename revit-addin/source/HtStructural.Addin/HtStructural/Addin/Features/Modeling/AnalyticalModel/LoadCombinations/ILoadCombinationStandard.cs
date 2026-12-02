using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public interface ILoadCombinationStandard
{
	string Code { get; }

	string DisplayName { get; }

	IReadOnlyList<LoadCategoryDefinition> Categories { get; }

	IReadOnlyList<ConsequenceClass> ConsequenceClasses { get; }

	IReadOnlyList<ComboGroupDefinition> ComboGroups { get; }

	string TvThhuZ2Us5(string string_0, string string_1 = null);

	IEnumerable<LoadCombinationDefinition> Generate(IEnumerable<LoadCaseMapping> mappings, string consequenceClassKey, ComboGroupSelection options);
}

using System.Collections.Generic;
using System.Collections.ObjectModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public interface IMaterialDefinitionHost
{
	ObservableCollection<HtMaterialDefinition> DefinedMaterials { get; }

	ObservableCollection<HtMaterialDefinition> ConcreteMaterials { get; }

	ObservableCollection<HtMaterialDefinition> SteelMaterials { get; }

	ObservableCollection<HtMaterialDefinition> RebarMaterials { get; }

	ObservableCollection<HtMaterialDefinition> AllStructuralMaterials { get; }

	IEnumerable<HtSectionCatalogItem> CatalogSections { get; }

	HtMaterialDefinition? SelectedBeamMaterial { get; }

	HtMaterialDefinition? SelectedColumnMaterial { get; }

	HtMaterialDefinition? SelectedSlabMaterial { get; }

	HtMaterialDefinition? SelectedRebarMaterial { get; }

	void y1dhwPJkOZZ(string string_0);

	void VoshwQOq6hx();
}

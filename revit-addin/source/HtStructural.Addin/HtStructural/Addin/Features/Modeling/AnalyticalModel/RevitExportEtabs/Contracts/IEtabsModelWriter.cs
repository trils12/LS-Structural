using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public interface IEtabsModelWriter
{
	Task<EtabsModelInfo> IRBhhpJSGQr(CancellationToken cancellationToken_0 = default(CancellationToken));

	Task<IReadOnlyList<EtabsStoryDef>> WpmhhtjQVL3(CancellationToken cancellationToken_0 = default(CancellationToken));

	Task<IReadOnlyList<EtabsGridLineDef>> Q59hhz9rRZo(CancellationToken cancellationToken_0 = default(CancellationToken));

	Task<IReadOnlyList<EtabsMaterialDef>> u5XhwVWe7HF(CancellationToken cancellationToken_0 = default(CancellationToken));

	Task<bool> xN6hwnvR7ej(string string_0, CancellationToken cancellationToken_0 = default(CancellationToken));

	Task<bool> BFShwsL24r8(IReadOnlyList<EtabsGridLineDef> ireadOnlyList_0, IReadOnlyList<EtabsStoryDef> ireadOnlyList_1, IReadOnlyList<EtabsMaterialDef> ireadOnlyList_2, IReadOnlyList<EtabsFrameSectionDef> ireadOnlyList_3, IReadOnlyList<EtabsShellSectionDef> ireadOnlyList_4, IReadOnlyList<EtabsFrameObjectDef> ireadOnlyList_5, IReadOnlyList<EtabsAreaObjectDef> ireadOnlyList_6, IReadOnlyList<EtabsLoadPatternDef> ireadOnlyList_7, IReadOnlyList<EtabsLoadComboDef> ireadOnlyList_8, CancellationToken cancellationToken_0 = default(CancellationToken));

	Task<bool> CaUhwHX4y8N(string string_0, CancellationToken cancellationToken_0 = default(CancellationToken));
}

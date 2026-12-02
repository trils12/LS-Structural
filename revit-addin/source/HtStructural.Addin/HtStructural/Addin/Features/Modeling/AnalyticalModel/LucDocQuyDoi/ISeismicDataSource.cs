using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public interface ISeismicDataSource : IDisposable
{
	string ModelName { get; }

	List<SeismicLoadCaseItem> Cases { get; }

	List<SeismicMemberItem> Members { get; }

	void Connect();

	void a85hwMPG0eA();

	List<MemberAxialForceRecord> DI5hw9GkRXJ(List<SeismicMemberItem> list_0, List<SeismicLoadCaseItem> list_1);

	List<StoryDeltaInput> B7QhwxWSg7d(SeismicLoadCaseItem seismicLoadCaseItem_0, SeismicLoadCaseItem seismicLoadCaseItem_1, SeismicLoadCaseItem seismicLoadCaseItem_2);

	List<SeismicComboItem> kjvhwmncZmu();
}

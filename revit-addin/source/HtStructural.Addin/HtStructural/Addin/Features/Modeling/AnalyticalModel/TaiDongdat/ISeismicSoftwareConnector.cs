using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

internal interface ISeismicSoftwareConnector
{
	bool IsConnected { get; }

	string CrthhRp9b5u();

	List<SeismicStoryItem> TOyhhJZZlB8();

	Dictionary<string, double> jBXhhD50ChS();

	List<ModalModeItem> ELrhhbZ2d4B();

	Dictionary<(string, int), (double, double)> M4VhhvhHJHk();

	(double, double) L25hhBy9eu3(string string_0);

	List<(string, string, double, double)> IN5hhGSLrEm();

	List<(string, int)> I1Rhhho3W6F();

	List<string> lZMhhwv819Y();

	bool VtLhhQ1sZwT();

	bool qnghh68d05Q();

	bool UhLhhrJjvI0();

	(bool, string) DirhhXGXGYc(string string_0);

	(bool, string) GIfhh0JRCm9(string string_0, List<StoryLateralLoad> list_0);

	(bool, string) ERFhh2ohPff(ResponseSpectrumCaseDefinition responseSpectrumCaseDefinition_0);

	void Close();
}

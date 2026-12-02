using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

internal interface ISplitByLevelStrategy
{
	BuiltInCategory Category { get; }

	string TabHeader { get; }

	string PickButtonText { get; }

	string AllInViewButtonText { get; }

	string SelectedCountFormat { get; }

	string GuideTitle { get; }

	string GuideInstruction { get; }

	ISelectionFilter Ho7hG6ZPRAX();

	SplitEligibility AhlhGy9B6Kd(Document document_0, Element element_0);

	bool Apply(Document doc, Element e, LevelSegment seg, out string? error);

	string nRRhGS1fNVT(Element element_0);

	int HwOhGWMZLq2(Element element_0);

	bool LLBhG8j7Dx1(Element element_0);
}

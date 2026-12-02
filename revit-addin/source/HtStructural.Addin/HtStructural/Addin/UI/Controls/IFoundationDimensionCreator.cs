using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.UI.Controls;

public interface IFoundationDimensionCreator
{
	void RhThBFILoGD(Document document_0, View view_0, List<FamilyInstance> list_0, List<DimensionAnchorPoint> list_1, IFoundationRebarClassifier iFoundationRebarClassifier_0, FoundationDimensionSettings foundationDimensionSettings_0);
}

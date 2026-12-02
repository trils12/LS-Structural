using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.UI.Controls;

public interface IFoundationRebarTagCreator
{
	void daZhGsfCIAY(Document document_0, View view_0, List<FamilyInstance> list_0, List<DimensionAnchorPoint> list_1, IFoundationRebarClassifier iFoundationRebarClassifier_0, FoundationRebarTagSettings foundationRebarTagSettings_0);
}

using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

public interface IMcdDimensionCreator
{
	void RhThBFILoGD(Document document_0, View view_0, List<FamilyInstance> list_0, List<SupportAnchorPoint> list_1, IMcdRebarAnalyzer iMcdRebarAnalyzer_0, McdDimensionSettings mcdDimensionSettings_0);
}

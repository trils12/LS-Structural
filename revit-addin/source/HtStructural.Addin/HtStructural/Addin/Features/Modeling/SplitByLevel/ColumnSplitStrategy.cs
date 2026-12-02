using System.Globalization;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

using Parameter = Autodesk.Revit.DB.Parameter;

internal sealed class ColumnSplitStrategy : ISplitByLevelStrategy
{
	internal static object UmBijgQwJ058Ga5beQsw;

	public BuiltInCategory Category => BuiltInCategory.OST_StructuralColumns;

	public string TabHeader => ModelingStrings.SplitColumnByLevel_TabColumn;

	public string PickButtonText => ModelingStrings.SplitColumnByLevel_BtnPickColumns;

	public string AllInViewButtonText => ModelingStrings.SplitColumnByLevel_BtnAllInView;

	public string SelectedCountFormat => ModelingStrings.SplitColumnByLevel_LblSelectedColumns;

	public string GuideTitle => ModelingStrings.SplitColumnByLevel_GuideTitle;

	public string GuideInstruction => ModelingStrings.SplitColumnByLevel_GuideInstruction;

	public ISelectionFilter Ho7hG6ZPRAX()
	{
		return new CategorySelectionFilter(Category);
	}

	public SplitEligibility AhlhGy9B6Kd(Document document_0, Element element_0)
	{
		if (element_0 is FamilyInstance familyInstance)
		{
			Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.SLANTED_COLUMN_TYPE_PARAM);
			if ((parameter != null && parameter.HasValue && parameter.AsInteger() != 0) || familyInstance.Location is LocationCurve)
			{
				return SplitEligibility.lc3lbD1aatA(SplitSkipReason.Slanted);
			}
			Parameter parameter2 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
			Parameter parameter3 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM);
			Level level = ((parameter2 == null) ? null : (document_0.GetElement(parameter2.AsElementId()) as Level));
			if (level == null)
			{
				return SplitEligibility.lc3lbD1aatA(SplitSkipReason.NoBaseLevel);
			}
			double num = parameter3?.AsDouble() ?? 0.0;
			Parameter parameter4 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM);
			Parameter parameter5 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM);
			Level level2 = ((parameter4 == null) ? null : (document_0.GetElement(parameter4.AsElementId()) as Level));
			double topOffset;
			if (level2 == null)
			{
				Parameter parameter6 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM);
				if (parameter6 == null || !parameter6.HasValue)
				{
					return SplitEligibility.lc3lbD1aatA(SplitSkipReason.NoTopConstraint);
				}
				level2 = level;
				topOffset = num + parameter6.AsDouble();
			}
			else
			{
				topOffset = parameter5?.AsDouble() ?? 0.0;
			}
			if (parameter4 == null || parameter4.IsReadOnly || parameter2.IsReadOnly || familyInstance.Pinned || familyInstance.GroupId != ElementId.InvalidElementId)
			{
				return SplitEligibility.lc3lbD1aatA(SplitSkipReason.ReadOnlyParameters);
			}
			return new SplitEligibility
			{
				OxjlbbxX5cf = level,
				BaseOffset = num,
				CN1lbvdL1LQ = level2,
				TopOffset = topOffset
			};
		}
		return SplitEligibility.lc3lbD1aatA(SplitSkipReason.NoBaseLevel);
	}

	public bool Apply(Document doc, Element e, LevelSegment seg, out string? error)
	{
		return SplitByLevelEngine.wXSlbAGHs5a(e, seg, BuiltInParameter.FAMILY_BASE_LEVEL_PARAM, BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM, BuiltInParameter.FAMILY_TOP_LEVEL_PARAM, BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM, out error);
	}

	public string nRRhGS1fNVT(Element element_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		if (element_0.Location is LocationPoint locationPoint)
		{
			num = locationPoint.Point.X;
			num2 = locationPoint.Point.Y;
			num3 = locationPoint.Rotation;
		}
		return string.Format(CultureInfo.InvariantCulture, "P{0:F6},{1:F6},{2:F6}", num, num2, num3);
	}

	public int HwOhGWMZLq2(Element element_0)
	{
		return 0;
	}

	public bool LLBhG8j7Dx1(Element element_0)
	{
		return false;
	}

	internal static bool Wu5UjLQwDwOvE5ODtVPu()
	{
		return UmBijgQwJ058Ga5beQsw == null;
	}
}

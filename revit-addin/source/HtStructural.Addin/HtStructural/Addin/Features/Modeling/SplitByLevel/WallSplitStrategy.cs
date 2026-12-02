using System.Globalization;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

internal sealed class WallSplitStrategy : ISplitByLevelStrategy
{
	private static object tPHrcpQwvHFSHmeC1GqJ;

	public BuiltInCategory Category => BuiltInCategory.OST_Walls;

	public string TabHeader => ModelingStrings.SplitColumnByLevel_TabWall;

	public string PickButtonText => ModelingStrings.SplitColumnByLevel_BtnPickWalls;

	public string AllInViewButtonText => ModelingStrings.SplitColumnByLevel_BtnAllWallsInView;

	public string SelectedCountFormat => ModelingStrings.SplitColumnByLevel_LblSelectedWalls;

	public string GuideTitle => ModelingStrings.SplitColumnByLevel_GuideTitleWall;

	public string GuideInstruction => ModelingStrings.SplitColumnByLevel_GuideInstructionWall;

	public ISelectionFilter Ho7hG6ZPRAX()
	{
		return new CategorySelectionFilter(Category);
	}

	public SplitEligibility AhlhGy9B6Kd(Document document_0, Element element_0)
	{
		if (!(element_0 is Wall wall))
		{
			return SplitEligibility.lc3lbD1aatA(SplitSkipReason.NoBaseLevel);
		}
		if (wall.CurtainGrid == null)
		{
			if (!wall.IsStackedWall && !wall.IsStackedWallMember)
			{
				Parameter parameter = ((Element)wall).get_Parameter(BuiltInParameter.WALL_TOP_IS_ATTACHED);
				if (parameter == null || parameter.AsInteger() == 0)
				{
					Parameter parameter2 = ((Element)wall).get_Parameter(BuiltInParameter.WALL_BOTTOM_IS_ATTACHED);
					if (parameter2 == null || parameter2.AsInteger() == 0)
					{
						if (!(wall.Location is LocationCurve))
						{
							return SplitEligibility.lc3lbD1aatA(SplitSkipReason.NoBaseLevel);
						}
						Parameter parameter3 = ((Element)wall).get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT);
						Parameter parameter4 = ((Element)wall).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
						Level level = ((parameter3 == null) ? null : (document_0.GetElement(parameter3.AsElementId()) as Level));
						if (level != null)
						{
							double num = parameter4?.AsDouble() ?? 0.0;
							Parameter parameter5 = ((Element)wall).get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE);
							Parameter parameter6 = ((Element)wall).get_Parameter(BuiltInParameter.WALL_TOP_OFFSET);
							Level level2 = ((parameter5 != null) ? (document_0.GetElement(parameter5.AsElementId()) as Level) : null);
							double topOffset;
							if (level2 != null)
							{
								topOffset = parameter6?.AsDouble() ?? 0.0;
							}
							else
							{
								Parameter parameter7 = ((Element)wall).get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM);
								if (parameter7 == null || !parameter7.HasValue)
								{
									return SplitEligibility.lc3lbD1aatA(SplitSkipReason.NoTopConstraint);
								}
								level2 = level;
								topOffset = num + parameter7.AsDouble();
							}
							if (parameter5 == null || parameter5.IsReadOnly || parameter3.IsReadOnly || wall.Pinned || wall.GroupId != ElementId.InvalidElementId)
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
				}
				return SplitEligibility.lc3lbD1aatA(SplitSkipReason.Attached);
			}
			return SplitEligibility.lc3lbD1aatA(SplitSkipReason.StackedWall);
		}
		return SplitEligibility.lc3lbD1aatA(SplitSkipReason.CurtainWall);
	}

	public bool Apply(Document doc, Element e, LevelSegment seg, out string? error)
	{
		return SplitByLevelEngine.wXSlbAGHs5a(e, seg, BuiltInParameter.WALL_BASE_CONSTRAINT, BuiltInParameter.WALL_BASE_OFFSET, BuiltInParameter.WALL_HEIGHT_TYPE, BuiltInParameter.WALL_TOP_OFFSET, out error);
	}

	public string nRRhGS1fNVT(Element element_0)
	{
		if (!(element_0.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
		{
			return "C?";
		}
		XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
		XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
		return string.Format(CultureInfo.InvariantCulture, "C{0:F6},{1:F6},{2:F6},{3:F6}", endPoint.X, endPoint.Y, endPoint2.X, endPoint2.Y);
	}

	public int HwOhGWMZLq2(Element element_0)
	{
		if (element_0 is Wall wall)
		{
			try
			{
				return wall.FindInserts(addRectOpenings: true, includeShadows: true, includeEmbeddedWalls: true, includeSharedEmbeddedInserts: true)?.Count ?? 0;
			}
			catch
			{
				return 0;
			}
		}
		return 0;
	}

	public bool LLBhG8j7Dx1(Element element_0)
	{
		return WallProfileSplitter.xFKlbyIgsfk(element_0);
	}

	internal static bool oydU7RQwBwjO7X7QuOUI()
	{
		return tPHrcpQwvHFSHmeC1GqJ == null;
	}
}

#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

using Wall = Autodesk.Revit.DB.Wall;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;

public sealed class TownhouseRevitBuilder
{
	internal static object cXYSi7Qr6lriQytD7crL;

	public TownhouseBuildResult xR1l70Z9B8h(Document document_0, TownhouseCommitSnapshot townhouseCommitSnapshot_0)
	{
		if (document_0 == null)
		{
			throw new ArgumentNullException("document");
		}
		if (townhouseCommitSnapshot_0 != null)
		{
			TownhouseBuildResult townhouseBuildResult = new TownhouseBuildResult();
			using TransactionGroup transactionGroup = new TransactionGroup(document_0, "HT: Dựng nhanh kết cấu nhà phố");
			transactionGroup.Start();
			try
			{
				Dictionary<DraftLevelId, Level> ireadOnlyDictionary_ = lPJl72Ambdt(document_0, townhouseCommitSnapshot_0, townhouseBuildResult);
				Xrgl7fI3cQc(document_0, townhouseCommitSnapshot_0, townhouseBuildResult);
				IReadOnlyList<Element> ireadOnlyList_ = KVRl7IuRX7M(document_0, townhouseCommitSnapshot_0, ireadOnlyDictionary_, townhouseBuildResult);
				IFTl7y6Ma9R(document_0, ireadOnlyList_, townhouseBuildResult);
				transactionGroup.Assimilate();
				return townhouseBuildResult;
			}
			catch
			{
				transactionGroup.RollBack();
				throw;
			}
		}
		throw new ArgumentNullException("snapshot");
	}

	private static Dictionary<DraftLevelId, Level> lPJl72Ambdt(Document document_0, TownhouseCommitSnapshot townhouseCommitSnapshot_0, TownhouseBuildResult townhouseBuildResult_0)
	{
		Dictionary<string, Level> dictionary = new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().ToDictionary((Level item) => item.Name, StringComparer.OrdinalIgnoreCase);
		Dictionary<DraftLevelId, Level> dictionary2 = new Dictionary<DraftLevelId, Level>();
		using Transaction transaction = new Transaction(document_0, "HT: Level nhà phố");
		FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
		failureHandlingOptions.SetFailuresPreprocessor(new TownhouseFailuresPreprocessor());
		failureHandlingOptions.SetClearAfterRollback(bFlag: true);
		transaction.SetFailureHandlingOptions(failureHandlingOptions);
		transaction.Start();
		foreach (DraftLevel level in townhouseCommitSnapshot_0.Levels)
		{
			if (dictionary.TryGetValue(level.Name, out var value))
			{
				if (!(Math.Abs(value.Elevation - k1wl7aNZWCV(level.ElevationMm)) <= k1wl7aNZWCV(0.1)))
				{
					value.Elevation = k1wl7aNZWCV(level.ElevationMm);
					townhouseBuildResult_0.Updated++;
				}
			}
			else
			{
				value = Level.Create(document_0, k1wl7aNZWCV(level.ElevationMm));
				value.Name = level.Name;
				townhouseBuildResult_0.Created++;
			}
			dictionary2[level.Id] = value;
		}
		transaction.Commit();
		return dictionary2;
	}

	private static void Xrgl7fI3cQc(Document document_0, TownhouseCommitSnapshot townhouseCommitSnapshot_0, TownhouseBuildResult townhouseBuildResult_0)
	{
		using Transaction transaction = new Transaction(document_0, "HT: Grid nhà phố");
		FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
		failureHandlingOptions.SetFailuresPreprocessor(new TownhouseFailuresPreprocessor());
		failureHandlingOptions.SetClearAfterRollback(bFlag: true);
		transaction.SetFailureHandlingOptions(failureHandlingOptions);
		transaction.Start();
		foreach (DraftGrid grid2 in townhouseCommitSnapshot_0.Grids)
		{
			Element element = CanvasSourceStorage.Find(document_0, grid2.Id.ToString());
			bool flag = element != null;
			if (element != null)
			{
				document_0.Delete(element.Id);
			}
			double num = k1wl7aNZWCV(100000.0);
			double num2 = k1wl7aNZWCV(grid2.PositionMm);
			Line line = ((grid2.Axis != GridAxis.X) ? Line.CreateBound(new XYZ(0.0 - num, num2, 0.0), new XYZ(num, num2, 0.0)) : Line.CreateBound(new XYZ(num2, 0.0 - num, 0.0), new XYZ(num2, num, 0.0)));
			Grid grid = Grid.Create(document_0, line);
			grid.Name = j5Xl74Y18aN(document_0, grid2.Name, grid.Id);
			CanvasSourceStorage.d44l7Fm7ApK(grid, townhouseCommitSnapshot_0.ProjectId, grid2.Id);
			if (!flag)
			{
				townhouseBuildResult_0.Created++;
			}
			else
			{
				townhouseBuildResult_0.Updated++;
			}
		}
		transaction.Commit();
	}

	private static IReadOnlyList<Element> KVRl7IuRX7M(Document document_0, TownhouseCommitSnapshot townhouseCommitSnapshot_0, IReadOnlyDictionary<DraftLevelId, Level> ireadOnlyDictionary_0, TownhouseBuildResult townhouseBuildResult_0)
	{
		Dictionary<DraftSectionId, SectionProfile> dictionary = townhouseCommitSnapshot_0.Sections.ToDictionary((SectionProfile item) => item.Id);
		Dictionary<DraftEntityId, Element> dictionary2 = new Dictionary<DraftEntityId, Element>();
		List<DraftLevel> ireadOnlyList_ = townhouseCommitSnapshot_0.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
		using (Transaction transaction = new Transaction(document_0, "HT: Cấu kiện nhà phố"))
		{
			FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
			failureHandlingOptions.SetFailuresPreprocessor(new TownhouseFailuresPreprocessor());
			failureHandlingOptions.SetClearAfterRollback(bFlag: true);
			transaction.SetFailureHandlingOptions(failureHandlingOptions);
			transaction.Start();
			foreach (StructuralElement item in townhouseCommitSnapshot_0.Elements.OrderBy((StructuralElement item) => (item is SlabOpeningElement) ? 1 : 0))
			{
				try
				{
					Element element = CanvasSourceStorage.Find(document_0, item.Id.ToString());
					bool flag = element != null;
					if (element != null && element.IsValidObject)
					{
						document_0.Delete(element.Id);
					}
					Element element2 = Sjcl780HBfF(document_0, townhouseCommitSnapshot_0, item, ireadOnlyDictionary_0[item.LevelId], dictionary, dictionary2, ireadOnlyList_, ireadOnlyDictionary_0);
					if (element2 != null)
					{
						if (item.SectionProfileId.HasValue && dictionary.TryGetValue(item.SectionProfileId.Value, out var value))
						{
							R51l7ov93J0(document_0, element2, value);
						}
						CanvasSourceStorage.d44l7Fm7ApK(element2, townhouseCommitSnapshot_0.ProjectId, item.Id);
						dictionary2[item.Id] = element2;
						if (!flag)
						{
							townhouseBuildResult_0.Created++;
						}
						else
						{
							townhouseBuildResult_0.Updated++;
						}
					}
					else
					{
						townhouseBuildResult_0.Skipped++;
						townhouseBuildResult_0.Messages.Add($"Bỏ qua {item.Category} {item.Id} do thiếu type/host hoặc hình học quá ngắn.");
					}
				}
				catch (Exception ex)
				{
					townhouseBuildResult_0.Skipped++;
					townhouseBuildResult_0.Messages.Add($"Lỗi khi dựng {item.Category} {item.Id}: {ex.Message}");
					Trace.WriteLine($"[TownhouseRevitBridge] Error creating {item.Category}: {ex}");
				}
			}
			transaction.Commit();
		}
		return dictionary2.Values.Where((Element e) => e?.IsValidObject ?? false).ToList();
	}

	private static void IFTl7y6Ma9R(Document document_0, IReadOnlyList<Element> ireadOnlyList_0, TownhouseBuildResult townhouseBuildResult_0)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			return;
		}
		List<Element> list = new List<Element>();
		List<Element> list2 = new List<Element>();
		List<Element> list3 = new List<Element>();
		List<Element> list4 = new List<Element>();
		foreach (Element item in ireadOnlyList_0)
		{
			if (item != null && item.IsValidObject)
			{
				switch ((long)(item.Category?.Id?.bqynAg4Pog4()).GetValueOrDefault())
				{
				case -2001300L:
					list4.Add(item);
					break;
				case -2001330L:
					list.Add(item);
					break;
				case -2001320L:
					list2.Add(item);
					break;
				case -2000011L:
					list3.Add(item);
					break;
				}
			}
		}
		using Transaction transaction = new Transaction(document_0, "HT: Tự động Join hình học kết cấu");
		FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
		failureHandlingOptions.SetFailuresPreprocessor(new TownhouseFailuresPreprocessor());
		failureHandlingOptions.SetClearAfterRollback(bFlag: true);
		transaction.SetFailureHandlingOptions(failureHandlingOptions);
		transaction.Start();
		document_0.Regenerate();
		int int_ = 0;
		int int_2 = 0;
		if (list.Count > 0)
		{
			ElementMulticategoryFilter elementFilter_ = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_Floors,
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_Walls
			});
			foreach (Element item2 in list)
			{
				txvl7SK5oPN(document_0, item2, elementFilter_, ref int_, ref int_2);
			}
		}
		if (list2.Count > 0)
		{
			ElementMulticategoryFilter elementFilter_2 = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_Floors,
				BuiltInCategory.OST_Walls
			});
			foreach (Element item3 in list2)
			{
				txvl7SK5oPN(document_0, item3, elementFilter_2, ref int_, ref int_2);
			}
		}
		if (list3.Count > 0)
		{
			ElementMulticategoryFilter elementFilter_3 = new ElementMulticategoryFilter(new List<BuiltInCategory> { BuiltInCategory.OST_Floors });
			foreach (Element item4 in list3)
			{
				txvl7SK5oPN(document_0, item4, elementFilter_3, ref int_, ref int_2);
			}
		}
		if (list4.Count > 0)
		{
			ElementMulticategoryFilter elementFilter_4 = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_Floors
			});
			foreach (Element item5 in list4)
			{
				txvl7SK5oPN(document_0, item5, elementFilter_4, ref int_, ref int_2);
			}
		}
		transaction.Commit();
		townhouseBuildResult_0.Joined = int_;
		townhouseBuildResult_0.Switched = int_2;
		if (int_ > 0 || int_2 > 0)
		{
			townhouseBuildResult_0.Messages.Add($"Da tu dong Join {int_} giao cat va chuan hoa {int_2} thu tu uu tien hinh hoc.");
		}
	}

	private static void txvl7SK5oPN(Document document_0, Element element_0, ElementFilter elementFilter_0, ref int int_0, ref int int_1)
	{
		if (element_0 == null || !element_0.IsValidObject)
		{
			return;
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		double num = 0.005;
		BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(new XYZ(boundingBoxXYZ.Min.X - num, boundingBoxXYZ.Min.Y - num, boundingBoxXYZ.Min.Z - num), new XYZ(boundingBoxXYZ.Max.X + num, boundingBoxXYZ.Max.Y + num, boundingBoxXYZ.Max.Z + num)));
		foreach (Element item in new FilteredElementCollector(document_0).WherePasses(filter).WherePasses(elementFilter_0).WhereElementIsNotElementType()
			.ToElements())
		{
			if (item != null && item.IsValidObject && !(item.Id == element_0.Id))
			{
				Q0pl7WtGWC0(document_0, element_0, item, ref int_0, ref int_1);
			}
		}
	}

	private static void Q0pl7WtGWC0(Document document_0, Element element_0, Element element_1, ref int int_0, ref int int_1)
	{
		try
		{
			if (element_0 != null && element_1 != null && element_0.IsValidObject && element_1.IsValidObject && !(element_0.Id == element_1.Id))
			{
				bool flag;
				if (!(flag = JoinGeometryUtils.AreElementsJoined(document_0, element_0, element_1)))
				{
					JoinGeometryUtils.JoinGeometry(document_0, element_0, element_1);
					int_0++;
					flag = true;
				}
				if (flag && !JoinGeometryUtils.IsCuttingElementInJoin(document_0, element_0, element_1))
				{
					JoinGeometryUtils.SwitchJoinOrder(document_0, element_0, element_1);
					int_1++;
				}
			}
		}
		catch
		{
		}
	}

	private static Element? Sjcl780HBfF(Document document_0, TownhouseCommitSnapshot townhouseCommitSnapshot_0, StructuralElement structuralElement_0, object object_1, IReadOnlyDictionary<DraftSectionId, SectionProfile> ireadOnlyDictionary_0, IReadOnlyDictionary<DraftEntityId, Element> ireadOnlyDictionary_1, IReadOnlyList<DraftLevel> ireadOnlyList_0, IReadOnlyDictionary<DraftLevelId, Level> ireadOnlyDictionary_2)
	{
		SectionProfile sectionProfile2 = ((structuralElement_0.SectionProfileId.HasValue && ireadOnlyDictionary_0.TryGetValue(structuralElement_0.SectionProfileId.Value, out SectionProfile value)) ? value : null);
		double num = ((!townhouseCommitSnapshot_0.EnableStructuralOffset) ? 0.0 : townhouseCommitSnapshot_0.StructuralOffsetMm);
		ColumnElement LpPJ6JxYS9d = structuralElement_0 as ColumnElement;
		if (LpPJ6JxYS9d != null)
		{
			FamilySymbol familySymbol = BKNl75XDIDF(document_0, BuiltInCategory.OST_StructuralColumns, sectionProfile2, townhouseCommitSnapshot_0.DefaultColumnFamily);
			if (familySymbol != null)
			{
				Activate(familySymbol);
				Level level = (Level)object_1;
				if (ireadOnlyDictionary_2.TryGetValue(LpPJ6JxYS9d.LevelId, out Level value2))
				{
					level = value2;
				}
				double double_ = LpPJ6JxYS9d.BaseOffsetMm - num;
				double num2 = LpPJ6JxYS9d.TopOffsetMm - num;
				FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(Y0Ml7gBiTuy(LpPJ6JxYS9d.Location, double_), familySymbol, level, StructuralType.Column);
				Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(level.Id);
				}
				Parameter parameter2 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(k1wl7aNZWCV(double_));
				}
				Level level2 = null;
				if (!LpPJ6JxYS9d.TopLevelId.HasValue || !ireadOnlyDictionary_2.TryGetValue(LpPJ6JxYS9d.TopLevelId.Value, out Level value3))
				{
					int num3 = ireadOnlyList_0.ToList().FindIndex((DraftLevel l) => l.Id == LpPJ6JxYS9d.LevelId);
					DraftLevel draftLevel2 = ((num3 >= 0 && num3 < ireadOnlyList_0.Count - 1) ? ireadOnlyList_0[num3 + 1] : null);
					if (draftLevel2 != null && ireadOnlyDictionary_2.TryGetValue(draftLevel2.Id, out Level value4))
					{
						level2 = value4;
					}
				}
				else
				{
					level2 = value3;
				}
				Parameter parameter3 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM);
				Parameter parameter4 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM);
				if (level2 == null)
				{
					if (parameter3 != null && !parameter3.IsReadOnly)
					{
						parameter3.Set(level.Id);
					}
					if (parameter4 != null && !parameter4.IsReadOnly)
					{
						parameter4.Set(k1wl7aNZWCV(3300.0 + num2));
					}
				}
				else
				{
					if (parameter3 != null && !parameter3.IsReadOnly)
					{
						parameter3.Set(level2.Id);
					}
					if (parameter4 != null && !parameter4.IsReadOnly)
					{
						parameter4.Set(k1wl7aNZWCV(num2));
					}
				}
				xBWl7EhEbUs(document_0, familyInstance, LpPJ6JxYS9d.Location, LpPJ6JxYS9d.RotationDegrees);
				return familyInstance;
			}
			return null;
		}
		if (structuralElement_0 is BeamElement beamElement)
		{
			FamilySymbol familySymbol2 = BKNl75XDIDF(document_0, BuiltInCategory.OST_StructuralFraming, sectionProfile2, townhouseCommitSnapshot_0.DefaultBeamFamily);
			if (familySymbol2 != null)
			{
				Activate(familySymbol2);
				double double_2 = beamElement.BaseOffsetMm - num + ((Level)object_1).Elevation / k1wl7aNZWCV(1.0);
				if (!beamElement.IsArc || !beamElement.Arc.HasValue)
				{
					DraftSegment draftSegment = beamElement.CenterLine;
					double num4 = ((sectionProfile2 != null && !(sectionProfile2.WidthMm <= 0.0)) ? sectionProfile2.WidthMm : 200.0);
					if (beamElement.Alignment != ElementAlignment.Center)
					{
						DraftVector2 draftVector2 = beamElement.CenterLine.Direction.Mt9lgurumdG();
						DraftVector2 draftVector22 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X);
						double num5 = 0.0;
						if (beamElement.Alignment == ElementAlignment.LeftFace || beamElement.Alignment == ElementAlignment.TopFace)
						{
							num5 = num4 * 0.5;
						}
						else if (beamElement.Alignment == ElementAlignment.RightFace || beamElement.Alignment == ElementAlignment.BottomFace)
						{
							num5 = (0.0 - num4) * 0.5;
						}
						draftSegment = new DraftSegment(beamElement.CenterLine.Start + new DraftVector2(draftVector22.X * num5, draftVector22.Y * num5), beamElement.CenterLine.End + new DraftVector2(draftVector22.X * num5, draftVector22.Y * num5));
					}
					XYZ xYZ = Y0Ml7gBiTuy(draftSegment.Start, double_2);
					XYZ xYZ2 = Y0Ml7gBiTuy(draftSegment.End, double_2);
					if (xYZ.DistanceTo(xYZ2) >= 0.05)
					{
						return document_0.Create.NewFamilyInstance(Line.CreateBound(xYZ, xYZ2), familySymbol2, (Level)object_1, StructuralType.Beam);
					}
					return null;
				}
				DraftArc draftArc = beamElement.Arc.Value;
				double num6 = ((sectionProfile2 != null && !(sectionProfile2.WidthMm <= 0.0)) ? sectionProfile2.WidthMm : 200.0);
				if (beamElement.Alignment != ElementAlignment.Center)
				{
					double distance = 0.0;
					if (beamElement.Alignment == ElementAlignment.LeftFace || beamElement.Alignment == ElementAlignment.TopFace)
					{
						distance = num6 * 0.5;
					}
					else if (beamElement.Alignment == ElementAlignment.RightFace || beamElement.Alignment == ElementAlignment.BottomFace)
					{
						distance = (0.0 - num6) * 0.5;
					}
					draftArc = draftArc.Offset(distance);
				}
				XYZ end = Y0Ml7gBiTuy(draftArc.Start, double_2);
				XYZ end2 = Y0Ml7gBiTuy(draftArc.End, double_2);
				XYZ pointOnArc = Y0Ml7gBiTuy(draftArc.Mid, double_2);
				Arc curve = Arc.Create(end, end2, pointOnArc);
				return document_0.Create.NewFamilyInstance(curve, familySymbol2, (Level)object_1, StructuralType.Beam);
			}
			return null;
		}
		if (structuralElement_0 is WallElement wallElement)
		{
			WallType wallType = XMKl77CbJ3V<WallType>(document_0, sectionProfile2, townhouseCommitSnapshot_0.DefaultWallType);
			if (wallType != null)
			{
				DraftSegment draftSegment2 = wallElement.CenterLine;
				double num7;
				if (sectionProfile2 != null && !(sectionProfile2.ThicknessMm <= 0.0))
				{
					num7 = sectionProfile2.ThicknessMm;
				}
				else
				{
					num7 = ((sectionProfile2 != null && !(sectionProfile2.WidthMm <= 0.0)) ? sectionProfile2.WidthMm : 200.0);
				}
				if (wallElement.Alignment != ElementAlignment.Center)
				{
					DraftVector2 draftVector23 = wallElement.CenterLine.Direction.Mt9lgurumdG();
					DraftVector2 draftVector24 = new DraftVector2(0.0 - draftVector23.Y, draftVector23.X);
					double num8 = 0.0;
					if (wallElement.Alignment == ElementAlignment.LeftFace || wallElement.Alignment == ElementAlignment.TopFace)
					{
						num8 = num7 * 0.5;
					}
					else if (wallElement.Alignment == ElementAlignment.RightFace || wallElement.Alignment == ElementAlignment.BottomFace)
					{
						num8 = (0.0 - num7) * 0.5;
					}
					draftSegment2 = new DraftSegment(wallElement.CenterLine.Start + new DraftVector2(draftVector24.X * num8, draftVector24.Y * num8), wallElement.CenterLine.End + new DraftVector2(draftVector24.X * num8, draftVector24.Y * num8));
				}
				double double_3 = wallElement.BaseOffsetMm - num;
				return Wall.Create(document_0, Line.CreateBound(Y0Ml7gBiTuy(draftSegment2.Start, 0.0), Y0Ml7gBiTuy(draftSegment2.End, 0.0)), wallType.Id, ((Element)object_1).Id, k1wl7aNZWCV(wallElement.UnconnectedHeightMm), k1wl7aNZWCV(double_3), flip: false, structural: false);
			}
			return null;
		}
		if (structuralElement_0 is SlabElement slabElement)
		{
			FloorType floorType = XMKl77CbJ3V<FloorType>(document_0, sectionProfile2, townhouseCommitSnapshot_0.DefaultFloorType);
			if (floorType != null)
			{
				double num9 = slabElement.BaseOffsetMm - num;
				List<CurveLoop> profile = new List<CurveLoop> { n49l7K9JBHa(slabElement.Boundary, ((Level)object_1).Elevation + k1wl7aNZWCV(num9)) };
				Floor floor = Floor.Create(document_0, profile, floorType.Id, ((Element)object_1).Id);
				if (floor != null)
				{
					Parameter parameter5 = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL);
					if (parameter5 != null && !parameter5.IsReadOnly)
					{
						parameter5.Set(1);
					}
					if (Math.Abs(num9) > 0.001)
					{
						Parameter parameter6 = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM);
						if (parameter6 != null && !parameter6.IsReadOnly)
						{
							parameter6.Set(k1wl7aNZWCV(num9));
						}
					}
				}
				return floor;
			}
			return null;
		}
		SlabOpeningElement WQMJ6DLwff3 = structuralElement_0 as SlabOpeningElement;
		if (WQMJ6DLwff3 != null)
		{
			if (WQMJ6DLwff3.Boundary.Vertices.Count >= 3)
			{
				Level level3 = (Level)object_1;
				if (ireadOnlyDictionary_2.TryGetValue(WQMJ6DLwff3.LevelId, out Level value5))
				{
					level3 = value5;
				}
				Level level4 = null;
				if (!WQMJ6DLwff3.TopLevelId.HasValue || !ireadOnlyDictionary_2.TryGetValue(WQMJ6DLwff3.TopLevelId.Value, out Level value6))
				{
					int num10 = ireadOnlyList_0.ToList().FindIndex((DraftLevel l) => l.Id == WQMJ6DLwff3.LevelId);
					DraftLevel draftLevel3 = ((num10 >= 0 && num10 < ireadOnlyList_0.Count - 1) ? ireadOnlyList_0[num10 + 1] : null);
					if (draftLevel3 != null && ireadOnlyDictionary_2.TryGetValue(draftLevel3.Id, out Level value7))
					{
						level4 = value7;
					}
				}
				else
				{
					level4 = value6;
				}
				if (level4 == null)
				{
					level4 = level3;
				}
				double double_4 = WQMJ6DLwff3.BaseOffsetMm - num;
				double double_5 = WQMJ6DLwff3.TopOffsetMm - num;
				CurveArray curveArray = new CurveArray();
				int count = WQMJ6DLwff3.Boundary.Vertices.Count;
				for (int num11 = 0; num11 < count; num11++)
				{
					DraftPoint draftPoint2 = WQMJ6DLwff3.Boundary.Vertices[num11];
					DraftPoint draftPoint3 = WQMJ6DLwff3.Boundary.Vertices[(num11 + 1) % count];
					curveArray.Append(Line.CreateBound(new XYZ(k1wl7aNZWCV(draftPoint2.X), k1wl7aNZWCV(draftPoint2.Y), level3.Elevation - k1wl7aNZWCV(num)), new XYZ(k1wl7aNZWCV(draftPoint3.X), k1wl7aNZWCV(draftPoint3.Y), level3.Elevation - k1wl7aNZWCV(num))));
				}
				try
				{
					Opening opening = document_0.Create.NewOpening(level3, level4, curveArray);
					if (opening != null)
					{
						((Element)opening).get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT)?.Set(level3.Id);
						((Element)opening).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.Set(k1wl7aNZWCV(double_4));
						if (level4.Id != level3.Id)
						{
							((Element)opening).get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE)?.Set(level4.Id);
							((Element)opening).get_Parameter(BuiltInParameter.WALL_TOP_OFFSET)?.Set(k1wl7aNZWCV(double_5));
						}
					}
					return opening;
				}
				catch (Exception)
				{
					return null;
				}
			}
			return null;
		}
		if (structuralElement_0 is FoundationElement qUqIEFlaWSHBMmuC8lt3)
		{
			FamilySymbol familySymbol3 = BKNl75XDIDF(document_0, BuiltInCategory.OST_StructuralFoundation, sectionProfile2, townhouseCommitSnapshot_0.DefaultFoundationFamily);
			if (familySymbol3 != null)
			{
				Activate(familySymbol3);
				double double_6 = qUqIEFlaWSHBMmuC8lt3.BaseOffsetMm - num;
				FamilyInstance familyInstance2 = document_0.Create.NewFamilyInstance(Y0Ml7gBiTuy(qUqIEFlaWSHBMmuC8lt3.Location, double_6), familySymbol3, (Level)object_1, StructuralType.Footing);
				xBWl7EhEbUs(document_0, familyInstance2, qUqIEFlaWSHBMmuC8lt3.Location, qUqIEFlaWSHBMmuC8lt3.RotationDegrees);
				return familyInstance2;
			}
			return null;
		}
		return null;
	}

	private static FamilySymbol? BKNl75XDIDF(Document document, BuiltInCategory builtInCategory_0, SectionProfile? sectionProfile_0, string? string_0 = null)
	{
		if (sectionProfile_0 == null)
		{
			return null;
		}
		List<FamilySymbol> list = new FilteredElementCollector(document).OfCategory(builtInCategory_0).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
			.ToList();
		if (list.Count == 0)
		{
			return null;
		}
		string Q5PJ6woB8h7 = (string.IsNullOrWhiteSpace(sectionProfile_0.FamilyName) ? (string_0 ?? string.Empty) : sectionProfile_0.FamilyName);
		FamilySymbol familySymbol = null;
		if (!string.IsNullOrWhiteSpace(Q5PJ6woB8h7))
		{
			familySymbol = list.FirstOrDefault((FamilySymbol item) => item.Name.Equals(sectionProfile_0.Name, StringComparison.OrdinalIgnoreCase) && item.FamilyName.Equals(Q5PJ6woB8h7, StringComparison.OrdinalIgnoreCase));
		}
		if (familySymbol == null)
		{
			familySymbol = list.FirstOrDefault((FamilySymbol item) => item.Name.Equals(sectionProfile_0.Name, StringComparison.OrdinalIgnoreCase));
		}
		if (familySymbol == null)
		{
			FamilySymbol familySymbol2 = null;
			if (!string.IsNullOrWhiteSpace(Q5PJ6woB8h7))
			{
				familySymbol2 = list.FirstOrDefault((FamilySymbol item) => item.FamilyName.Equals(Q5PJ6woB8h7, StringComparison.OrdinalIgnoreCase));
			}
			if (familySymbol2 == null)
			{
				familySymbol2 = list.FirstOrDefault((FamilySymbol item) =>
				{
					string text = item.FamilyName.ToLowerInvariant();
					return text.Contains("concrete") || text.Contains("bê tông") || text.Contains("be tong") || text.Contains("rectangular") || text.Contains("chữ nhật");
				});
			}
			if (familySymbol2 == null)
			{
				familySymbol2 = list.FirstOrDefault((FamilySymbol item) =>
				{
					string text = item.FamilyName.ToLowerInvariant();
					return !text.Contains("ub") && !text.Contains("uc") && !text.Contains("universal") && !text.Contains("hss") && !text.Contains("pipe") && !text.Contains("wide flange") && !text.Contains("angle") && !text.Contains("channel") && !text.Contains("joist");
				});
			}
			if (familySymbol2 == null)
			{
				familySymbol2 = list[0];
			}
			FamilySymbol familySymbol3 = null;
			try
			{
				familySymbol3 = familySymbol2.Duplicate(sectionProfile_0.Name) as FamilySymbol;
			}
			catch
			{
				familySymbol3 = list.FirstOrDefault((FamilySymbol s) => s.Name.Equals(sectionProfile_0.Name, StringComparison.OrdinalIgnoreCase));
				if (familySymbol3 == null)
				{
					try
					{
						familySymbol3 = familySymbol2.Duplicate(sectionProfile_0.Name + "_" + familySymbol2.FamilyName) as FamilySymbol;
					}
					catch
					{
					}
				}
			}
			if (familySymbol3 != null)
			{
				Spnl7uJIUfJ(familySymbol3, sectionProfile_0.WidthMm, sectionProfile_0.DepthMm, sectionProfile_0.ThicknessMm);
			}
			return familySymbol3 ?? familySymbol2;
		}
		return familySymbol;
	}

	private static void Spnl7uJIUfJ(Element element_0, double double_0, double double_1, double double_2)
	{
		if (double_0 > 0.0 || !(double_1 <= 0.0))
		{
			string[] string_ = new string[7] { "b", "Width", "b1", "B", "Rộng", "Chiều rộng", "WidthMm" };
			string[] string_2 = new string[9] { "h", "Height", "Depth", "d", "H", "Cao", "Chiều cao", "DepthMm", "Length" };
			d3hl71yuked(element_0, string_, k1wl7aNZWCV(double_0));
			d3hl71yuked(element_0, string_2, k1wl7aNZWCV(double_1));
			if (!(double_2 <= 0.0))
			{
				string[] string_3 = new string[5] { "t", "Thickness", "ThicknessMm", "Dày", "Chiều dày" };
				d3hl71yuked(element_0, string_3, k1wl7aNZWCV(double_2));
			}
		}
	}

	private static void d3hl71yuked(Element element_0, string[] string_0, double double_0)
	{
		int num = 0;
		Parameter parameter;
		while (true)
		{
			if (num < string_0.Length)
			{
				string name = string_0[num];
				parameter = element_0.LookupParameter(name);
				if (parameter == null || parameter.IsReadOnly || parameter.StorageType != StorageType.Double)
				{
					num++;
					continue;
				}
				break;
			}
			return;
		}
		parameter.Set(double_0);
	}

	private static T? XMKl77CbJ3V<T>(Document document, SectionProfile? sectionProfile_0, string? string_0 = null) where T : ElementType
	{
		if (sectionProfile_0 != null)
		{
			List<T> list = new FilteredElementCollector(document).OfClass(typeof(T)).Cast<T>().ToList();
			if (typeof(T) == typeof(FloorType))
			{
				List<T> list2 = list.Where((T t) => t.Category == null || t.Category.Id.bqynAg4Pog4() == -2000032L).ToList();
				if (list2.Count > 0)
				{
					list = list2;
				}
			}
			if (list.Count != 0)
			{
				T val = list.FirstOrDefault((T item) => item.Name.Equals(sectionProfile_0.Name, StringComparison.OrdinalIgnoreCase));
				if (val == null)
				{
					if (!string.IsNullOrWhiteSpace(string_0))
					{
						T val2 = list.FirstOrDefault((T item) => item.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
						if (val2 != null)
						{
							T val3 = val2.Duplicate(sectionProfile_0.Name) as T;
							if (val3 != null && sectionProfile_0.ThicknessMm > 0.0)
							{
								QL4l7qtvTjO(val3, sectionProfile_0.ThicknessMm);
							}
							return val3 ?? val2;
						}
					}
					T val4 = list.FirstOrDefault((T t) => t.Name.ToLowerInvariant().Contains("concrete") || t.Name.ToLowerInvariant().Contains("bê tông") || t.Name.ToLowerInvariant().Contains("generic")) ?? list[0];
					T val5 = val4.Duplicate(sectionProfile_0.Name) as T;
					if (val5 != null && sectionProfile_0.ThicknessMm > 0.0)
					{
						QL4l7qtvTjO(val5, sectionProfile_0.ThicknessMm);
					}
					return val5 ?? val4;
				}
				return val;
			}
			return null;
		}
		return null;
	}

	private static void QL4l7qtvTjO(object object_1, double double_0)
	{
		if (!(object_1 is FloorType floorType))
		{
			if (!(object_1 is WallType wallType))
			{
				return;
			}
			CompoundStructure compoundStructure = wallType.GetCompoundStructure();
			if (compoundStructure != null)
			{
				int firstCoreLayerIndex = compoundStructure.GetFirstCoreLayerIndex();
				if (firstCoreLayerIndex >= 0 && firstCoreLayerIndex < compoundStructure.LayerCount)
				{
					compoundStructure.SetLayerWidth(firstCoreLayerIndex, k1wl7aNZWCV(double_0));
					wallType.SetCompoundStructure(compoundStructure);
				}
			}
			return;
		}
		CompoundStructure compoundStructure2 = floorType.GetCompoundStructure();
		if (compoundStructure2 != null)
		{
			int firstCoreLayerIndex2 = compoundStructure2.GetFirstCoreLayerIndex();
			if (firstCoreLayerIndex2 >= 0 && firstCoreLayerIndex2 < compoundStructure2.LayerCount)
			{
				compoundStructure2.SetLayerWidth(firstCoreLayerIndex2, k1wl7aNZWCV(double_0));
				floorType.SetCompoundStructure(compoundStructure2);
			}
		}
	}

	private static void Activate(FamilySymbol symbol)
	{
		if (!symbol.IsActive)
		{
			symbol.Activate();
		}
	}

	private static XYZ Y0Ml7gBiTuy(DraftPoint draftPoint_0, double double_0)
	{
		return new XYZ(k1wl7aNZWCV(draftPoint_0.X), k1wl7aNZWCV(draftPoint_0.Y), k1wl7aNZWCV(double_0));
	}

	private static double k1wl7aNZWCV(double double_0)
	{
		return UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	private static CurveLoop n49l7K9JBHa(DraftPolygon draftPolygon_0, double double_0)
	{
		CurveLoop curveLoop = new CurveLoop();
		for (int i = 0; i < draftPolygon_0.Vertices.Count; i++)
		{
			curveLoop.Append(Line.CreateBound(new XYZ(k1wl7aNZWCV(draftPolygon_0.Vertices[i].X), k1wl7aNZWCV(draftPolygon_0.Vertices[i].Y), double_0), new XYZ(k1wl7aNZWCV(draftPolygon_0.Vertices[(i + 1) % draftPolygon_0.Vertices.Count].X), k1wl7aNZWCV(draftPolygon_0.Vertices[(i + 1) % draftPolygon_0.Vertices.Count].Y), double_0)));
		}
		return curveLoop;
	}

	private static void xBWl7EhEbUs(Document document_0, Element element_0, DraftPoint draftPoint_0, double double_0)
	{
		if (Math.Abs(double_0) > 0.0001)
		{
			ElementTransformUtils.RotateElement(document_0, element_0.Id, Line.CreateUnbound(Y0Ml7gBiTuy(draftPoint_0, 0.0), XYZ.BasisZ), double_0 * Math.PI / 180.0);
		}
	}

	private static string j5Xl74Y18aN(Document document_0, string string_0, ElementId elementId_0)
	{
		HashSet<string> hashSet = new HashSet<string>(from Grid item in new FilteredElementCollector(document_0).OfClass(typeof(Grid))
			where item.Id != elementId_0
			select item.Name, StringComparer.OrdinalIgnoreCase);
		if (hashSet.Contains(string_0))
		{
			int num = 2;
			while (hashSet.Contains(string_0 + "-" + num))
			{
				num++;
			}
			return string_0 + "-" + num;
		}
		return string_0;
	}

	private static void R51l7ov93J0(Document document_0, Element element_0, SectionProfile sectionProfile_0)
	{
		if (string.IsNullOrWhiteSpace(sectionProfile_0.MaterialKey))
		{
			return;
		}
		Material material = new FilteredElementCollector(document_0).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material item) => item.Name.Equals(sectionProfile_0.MaterialKey, StringComparison.OrdinalIgnoreCase));
		if (material == null)
		{
			return;
		}
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
		if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.ElementId)
		{
			parameter.Set(material.Id);
		}
		if (!(document_0.GetElement(element_0.GetTypeId()) as ElementType is HostObjAttributes hostObjAttributes))
		{
			return;
		}
		CompoundStructure compoundStructure = hostObjAttributes.GetCompoundStructure();
		if (compoundStructure == null)
		{
			return;
		}
		IList<CompoundStructureLayer> layers = compoundStructure.GetLayers();
		int num = -1;
		for (int num2 = 0; num2 < layers.Count; num2++)
		{
			if (layers[num2].Function == MaterialFunctionAssignment.Structure)
			{
				num = num2;
				break;
			}
		}
		if (num < 0 && layers.Count > 0)
		{
			num = 0;
		}
		if (num >= 0)
		{
			compoundStructure.SetMaterialId(num, material.Id);
			hostObjAttributes.SetCompoundStructure(compoundStructure);
		}
	}

	internal static bool EYp7BsQrrX31LIYjm4WW()
	{
		return cXYSi7Qr6lriQytD7crL == null;
	}
}

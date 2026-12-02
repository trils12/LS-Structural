using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public static class ElementEditOperations
{
	internal static object HwOwJ1QfwqpvF5nBgV3C;

	public static StructuralElement GxpldnHXvYQ(StructuralElement structuralElement_0, DraftVector2 draftVector2_0, DraftEntityId? nullable_0 = null)
	{
		if (structuralElement_0 != null)
		{
			DraftEntityId draftEntityId = nullable_0 ?? structuralElement_0.Id;
			if (structuralElement_0 is ColumnElement columnElement)
			{
				return new ColumnElement(draftEntityId, columnElement.LevelId, columnElement.SectionProfileId.Value, columnElement.Location + draftVector2_0, columnElement.RotationDegrees, columnElement.Alignment, columnElement.BaseOffsetMm, columnElement.TopLevelId, columnElement.TopOffsetMm);
			}
			if (structuralElement_0 is FoundationElement qUqIEFlaWSHBMmuC8lt3)
			{
				return new FoundationElement(draftEntityId, qUqIEFlaWSHBMmuC8lt3.LevelId, qUqIEFlaWSHBMmuC8lt3.SectionProfileId.Value, qUqIEFlaWSHBMmuC8lt3.Location + draftVector2_0, qUqIEFlaWSHBMmuC8lt3.RotationDegrees, qUqIEFlaWSHBMmuC8lt3.Alignment, qUqIEFlaWSHBMmuC8lt3.BaseOffsetMm);
			}
			if (structuralElement_0 is BeamElement beamElement)
			{
				if (!beamElement.IsArc || !beamElement.Arc.HasValue)
				{
					return new BeamElement(draftEntityId, beamElement.LevelId, beamElement.SectionProfileId.Value, l2SldZqOSqR(beamElement.CenterLine, draftVector2_0), beamElement.Alignment, beamElement.BaseOffsetMm);
				}
				DraftArc value = beamElement.Arc.Value;
				return new BeamElement(draftArc_0: new DraftArc(value.Start + draftVector2_0, value.Mid + draftVector2_0, value.End + draftVector2_0), draftEntityId_1: draftEntityId, cg7MEClqRoP1PRRXRqF0_1: beamElement.LevelId, draftSectionId_0: beamElement.SectionProfileId.Value, elementAlignment_1: beamElement.Alignment, double_1: beamElement.BaseOffsetMm);
			}
			if (structuralElement_0 is WallElement wallElement)
			{
				return new WallElement(draftEntityId, wallElement.LevelId, wallElement.SectionProfileId.Value, l2SldZqOSqR(wallElement.CenterLine, draftVector2_0), wallElement.UnconnectedHeightMm, wallElement.Alignment, wallElement.BaseOffsetMm);
			}
			if (structuralElement_0 is SlabElement slabElement)
			{
				return new SlabElement(draftEntityId, slabElement.LevelId, slabElement.SectionProfileId.Value, RXTldPPj8H5(slabElement.Boundary, draftVector2_0), slabElement.BaseOffsetMm);
			}
			if (structuralElement_0 is SlabOpeningElement slabOpeningElement)
			{
				return new SlabOpeningElement(draftEntityId, slabOpeningElement.LevelId, slabOpeningElement.HostSlabId, RXTldPPj8H5(slabOpeningElement.Boundary, draftVector2_0), slabOpeningElement.BaseOffsetMm, slabOpeningElement.TopLevelId, slabOpeningElement.TopOffsetMm);
			}
			throw new NotSupportedException("Element type " + structuralElement_0.GetType().Name + " chua duoc ho tro.");
		}
		throw new ArgumentNullException("source");
	}

	public static IDraftCommand NaOldsVFfqt(DraftDocument draftDocument_0, IEnumerable<DraftEntityId> ienumerable_0)
	{
		if (draftDocument_0 != null)
		{
			object obj;
			if (ienumerable_0 != null)
			{
				obj = ienumerable_0.Distinct().ToList();
				if (obj != null)
				{
					HashSet<DraftEntityId> hashSet = new HashSet<DraftEntityId>((IEnumerable<DraftEntityId>)obj);
					foreach (SlabOpeningElement item in draftDocument_0.Elements.OfType<SlabOpeningElement>())
					{
						if (hashSet.Contains(item.HostSlabId))
						{
							hashSet.Add(item.Id);
						}
					}
					List<IDraftCommand> ienumerable_1 = hashSet.Where((DraftEntityId id) => draftDocument_0.boXlgCnG9Rl(id, out var _)).Select((Func<DraftEntityId, IDraftCommand>)((DraftEntityId id) => new DeleteElementCommand(id))).ToList();
					return new CompositeDraftCommand("Xóa cấu kiện", ienumerable_1);
				}
			}
			else
			{
				obj = null;
			}
			throw new ArgumentNullException("ids");
		}
		throw new ArgumentNullException("document");
	}

	public static StructuralElement AhFldHHg2Vd(object object_1, int int_0, DraftPoint draftPoint_0)
	{
		return xDeldUdyFK0(object_1, int_0, draftPoint_0);
	}

	public static StructuralElement xDeldUdyFK0(object object_1, int int_0, DraftPoint draftPoint_0)
	{
		if (object_1 != null)
		{
			if (object_1 is ColumnElement { Id: var id, LevelId: var levelId, SectionProfileId: var sectionProfileId } columnElement)
			{
				return new ColumnElement(id, levelId, sectionProfileId.Value, draftPoint_0, columnElement.RotationDegrees, columnElement.Alignment, columnElement.BaseOffsetMm, columnElement.TopLevelId, columnElement.TopOffsetMm);
			}
			if (object_1 is FoundationElement { Id: var id2, LevelId: var levelId2, SectionProfileId: var sectionProfileId2 } qUqIEFlaWSHBMmuC8lt3)
			{
				return new FoundationElement(id2, levelId2, sectionProfileId2.Value, draftPoint_0, qUqIEFlaWSHBMmuC8lt3.RotationDegrees, qUqIEFlaWSHBMmuC8lt3.Alignment, qUqIEFlaWSHBMmuC8lt3.BaseOffsetMm);
			}
			if (object_1 is BeamElement beamElement)
			{
				if (beamElement.IsArc && beamElement.Arc.HasValue)
				{
					DraftArc value = beamElement.Arc.Value;
					DraftArc draftArc;
					if (int_0 != 0)
					{
						draftArc = ((int_0 != 1) ? new DraftArc(value.Start, value.Mid, draftPoint_0) : new DraftArc(value.Start, draftPoint_0, value.End));
					}
					else
					{
						draftArc = new DraftArc(draftPoint_0, value.Mid, value.End);
					}
					DraftArc okgdcalgkBTE8HKCjEmY_ = draftArc;
					return new BeamElement(beamElement.Id, beamElement.LevelId, beamElement.SectionProfileId.Value, okgdcalgkBTE8HKCjEmY_, beamElement.Alignment, beamElement.BaseOffsetMm);
				}
				return new BeamElement(beamElement.Id, beamElement.LevelId, beamElement.SectionProfileId.Value, new DraftSegment((int_0 == 0) ? draftPoint_0 : beamElement.CenterLine.Start, (int_0 != 1) ? beamElement.CenterLine.End : draftPoint_0), beamElement.Alignment, beamElement.BaseOffsetMm);
			}
			if (!(object_1 is WallElement { Id: var id3, LevelId: var levelId3, SectionProfileId: var sectionProfileId3 } wallElement))
			{
				if (!(object_1 is SlabElement { Id: var id4, LevelId: var levelId4, SectionProfileId: var sectionProfileId4 } slabElement))
				{
					if (!(object_1 is SlabOpeningElement slabOpeningElement))
					{
						throw new NotSupportedException("Element type " + object_1.GetType().Name + " chua ho tro grip.");
					}
					return new SlabOpeningElement(slabOpeningElement.Id, slabOpeningElement.LevelId, slabOpeningElement.HostSlabId, EZZldR3toIw(slabOpeningElement.Boundary, int_0, draftPoint_0), slabOpeningElement.BaseOffsetMm, slabOpeningElement.TopLevelId, slabOpeningElement.TopOffsetMm);
				}
				return new SlabElement(id4, levelId4, sectionProfileId4.Value, EZZldR3toIw(slabElement.Boundary, int_0, draftPoint_0), slabElement.BaseOffsetMm);
			}
			return new WallElement(id3, levelId3, sectionProfileId3.Value, new DraftSegment((int_0 == 0) ? draftPoint_0 : wallElement.CenterLine.Start, (int_0 != 1) ? wallElement.CenterLine.End : draftPoint_0), wallElement.UnconnectedHeightMm, wallElement.Alignment, wallElement.BaseOffsetMm);
		}
		throw new ArgumentNullException("source");
	}

	public static StructuralElement gnEldLo5NC9(object object_1, DraftSectionId draftSectionId_0)
	{
		if (object_1 != null)
		{
			if (object_1 is ColumnElement columnElement)
			{
				return new ColumnElement(columnElement.Id, columnElement.LevelId, draftSectionId_0, columnElement.Location, columnElement.RotationDegrees, columnElement.Alignment, columnElement.BaseOffsetMm, columnElement.TopLevelId, columnElement.TopOffsetMm);
			}
			if (!(object_1 is FoundationElement qUqIEFlaWSHBMmuC8lt3))
			{
				if (object_1 is BeamElement beamElement)
				{
					if (beamElement.IsArc && beamElement.Arc.HasValue)
					{
						return new BeamElement(beamElement.Id, beamElement.LevelId, draftSectionId_0, beamElement.Arc.Value, beamElement.Alignment, beamElement.BaseOffsetMm);
					}
					return new BeamElement(beamElement.Id, beamElement.LevelId, draftSectionId_0, beamElement.CenterLine, beamElement.Alignment, beamElement.BaseOffsetMm);
				}
				if (object_1 is WallElement wallElement)
				{
					return new WallElement(wallElement.Id, wallElement.LevelId, draftSectionId_0, wallElement.CenterLine, wallElement.UnconnectedHeightMm, wallElement.Alignment, wallElement.BaseOffsetMm);
				}
				if (!(object_1 is SlabElement slabElement))
				{
					return (StructuralElement)object_1;
				}
				return new SlabElement(slabElement.Id, slabElement.LevelId, draftSectionId_0, slabElement.Boundary, slabElement.BaseOffsetMm);
			}
			return new FoundationElement(qUqIEFlaWSHBMmuC8lt3.Id, qUqIEFlaWSHBMmuC8lt3.LevelId, draftSectionId_0, qUqIEFlaWSHBMmuC8lt3.Location, qUqIEFlaWSHBMmuC8lt3.RotationDegrees, qUqIEFlaWSHBMmuC8lt3.Alignment, qUqIEFlaWSHBMmuC8lt3.BaseOffsetMm);
		}
		throw new ArgumentNullException("source");
	}

	public static StructuralElement dWvldCYQPvP(object object_1, ElementAlignment elementAlignment_0)
	{
		if (object_1 != null)
		{
			if (object_1 is ColumnElement { Id: var id, LevelId: var levelId, SectionProfileId: var sectionProfileId } columnElement)
			{
				return new ColumnElement(id, levelId, sectionProfileId.Value, columnElement.Location, columnElement.RotationDegrees, elementAlignment_0, columnElement.BaseOffsetMm, columnElement.TopLevelId, columnElement.TopOffsetMm);
			}
			if (!(object_1 is FoundationElement { Id: var id2, LevelId: var levelId2, SectionProfileId: var sectionProfileId2 } qUqIEFlaWSHBMmuC8lt3))
			{
				if (object_1 is BeamElement beamElement)
				{
					if (!beamElement.IsArc || !beamElement.Arc.HasValue)
					{
						return new BeamElement(beamElement.Id, beamElement.LevelId, beamElement.SectionProfileId.Value, beamElement.CenterLine, elementAlignment_0, beamElement.BaseOffsetMm);
					}
					return new BeamElement(beamElement.Id, beamElement.LevelId, beamElement.SectionProfileId.Value, beamElement.Arc.Value, elementAlignment_0, beamElement.BaseOffsetMm);
				}
				if (object_1 is WallElement { Id: var id3, LevelId: var levelId3, SectionProfileId: var sectionProfileId3 } wallElement)
				{
					return new WallElement(id3, levelId3, sectionProfileId3.Value, wallElement.CenterLine, wallElement.UnconnectedHeightMm, elementAlignment_0, wallElement.BaseOffsetMm);
				}
				return (StructuralElement)object_1;
			}
			return new FoundationElement(id2, levelId2, sectionProfileId2.Value, qUqIEFlaWSHBMmuC8lt3.Location, qUqIEFlaWSHBMmuC8lt3.RotationDegrees, elementAlignment_0, qUqIEFlaWSHBMmuC8lt3.BaseOffsetMm);
		}
		throw new ArgumentNullException("source");
	}

	public static StructuralElement Q9PldiRNXrg(object object_1, double double_0)
	{
		if (object_1 == null)
		{
			throw new ArgumentNullException("source");
		}
		if (object_1 is ColumnElement { Id: var id, LevelId: var levelId, SectionProfileId: var sectionProfileId } columnElement)
		{
			return new ColumnElement(id, levelId, sectionProfileId.Value, columnElement.Location, columnElement.RotationDegrees, columnElement.Alignment, double_0, columnElement.TopLevelId, columnElement.TopOffsetMm);
		}
		if (object_1 is FoundationElement { Id: var id2, LevelId: var levelId2, SectionProfileId: var sectionProfileId2 } qUqIEFlaWSHBMmuC8lt3)
		{
			return new FoundationElement(id2, levelId2, sectionProfileId2.Value, qUqIEFlaWSHBMmuC8lt3.Location, qUqIEFlaWSHBMmuC8lt3.RotationDegrees, qUqIEFlaWSHBMmuC8lt3.Alignment, double_0);
		}
		if (object_1 is BeamElement beamElement)
		{
			if (!beamElement.IsArc || !beamElement.Arc.HasValue)
			{
				return new BeamElement(beamElement.Id, beamElement.LevelId, beamElement.SectionProfileId.Value, beamElement.CenterLine, beamElement.Alignment, double_0);
			}
			return new BeamElement(beamElement.Id, beamElement.LevelId, beamElement.SectionProfileId.Value, beamElement.Arc.Value, beamElement.Alignment, double_0);
		}
		if (object_1 is WallElement { Id: var id3, LevelId: var levelId3, SectionProfileId: var sectionProfileId3 } wallElement)
		{
			return new WallElement(id3, levelId3, sectionProfileId3.Value, wallElement.CenterLine, wallElement.UnconnectedHeightMm, wallElement.Alignment, double_0);
		}
		if (!(object_1 is SlabElement { Id: var id4, LevelId: var levelId4, SectionProfileId: var sectionProfileId4 } slabElement))
		{
			if (object_1 is SlabOpeningElement slabOpeningElement)
			{
				return new SlabOpeningElement(slabOpeningElement.Id, slabOpeningElement.LevelId, slabOpeningElement.HostSlabId, slabOpeningElement.Boundary, double_0, slabOpeningElement.TopLevelId, slabOpeningElement.TopOffsetMm);
			}
			return (StructuralElement)object_1;
		}
		return new SlabElement(id4, levelId4, sectionProfileId4.Value, slabElement.Boundary, double_0);
	}

	public static StructuralElement jVhldewcNdV(object object_1, double double_0)
	{
		if (object_1 == null)
		{
			throw new ArgumentNullException("source");
		}
		if (object_1 is ColumnElement { Id: var id, LevelId: var levelId, SectionProfileId: var sectionProfileId } columnElement)
		{
			return new ColumnElement(id, levelId, sectionProfileId.Value, columnElement.Location, double_0, columnElement.Alignment, columnElement.BaseOffsetMm, columnElement.TopLevelId, columnElement.TopOffsetMm);
		}
		if (object_1 is FoundationElement { Id: var id2, LevelId: var levelId2, SectionProfileId: var sectionProfileId2 } qUqIEFlaWSHBMmuC8lt3)
		{
			return new FoundationElement(id2, levelId2, sectionProfileId2.Value, qUqIEFlaWSHBMmuC8lt3.Location, double_0, qUqIEFlaWSHBMmuC8lt3.Alignment, qUqIEFlaWSHBMmuC8lt3.BaseOffsetMm);
		}
		return (StructuralElement)object_1;
	}

	public static StructuralElement EHvldlmEnes(object object_1, double double_0)
	{
		if (object_1 == null)
		{
			throw new ArgumentNullException("source");
		}
		if (!(object_1 is WallElement { Id: var id, LevelId: var levelId, SectionProfileId: var sectionProfileId } wallElement))
		{
			return (StructuralElement)object_1;
		}
		return new WallElement(id, levelId, sectionProfileId.Value, wallElement.CenterLine, double_0, wallElement.Alignment, wallElement.BaseOffsetMm);
	}

	public static StructuralElement uvVldMofyAb(object object_1, DraftLevelId? nullable_0, double double_0, DraftLevelId? nullable_1, double double_1)
	{
		if (object_1 != null)
		{
			if (object_1 is ColumnElement columnElement)
			{
				DraftLevelId cg7MEClqRoP1PRRXRqF0_ = nullable_0 ?? columnElement.LevelId;
				return new ColumnElement(columnElement.Id, cg7MEClqRoP1PRRXRqF0_, columnElement.SectionProfileId.Value, columnElement.Location, columnElement.RotationDegrees, columnElement.Alignment, double_0, nullable_1 ?? columnElement.TopLevelId, double_1);
			}
			if (object_1 is SlabOpeningElement slabOpeningElement)
			{
				DraftLevelId cg7MEClqRoP1PRRXRqF0_2 = nullable_0 ?? slabOpeningElement.LevelId;
				return new SlabOpeningElement(slabOpeningElement.Id, cg7MEClqRoP1PRRXRqF0_2, slabOpeningElement.HostSlabId, slabOpeningElement.Boundary, double_0, nullable_1 ?? slabOpeningElement.TopLevelId, double_1);
			}
			return (StructuralElement)object_1;
		}
		throw new ArgumentNullException("source");
	}

	public static StructuralElement Wtgld98JbiQ(StructuralElement structuralElement_0, DraftSectionId? nullable_0, ElementAlignment elementAlignment_0, double double_0, double double_1, double double_2, DraftLevelId? nullable_1 = null, double double_3 = 0.0, DraftLevelId? nullable_2 = null)
	{
		if (structuralElement_0 != null)
		{
			DraftSectionId qycvoDlqBv7EOOJOOu3k_ = nullable_0 ?? structuralElement_0.SectionProfileId.GetValueOrDefault();
			DraftLevelId cg7MEClqRoP1PRRXRqF0_ = nullable_2 ?? structuralElement_0.LevelId;
			if (structuralElement_0 is ColumnElement { Id: var id } columnElement)
			{
				return new ColumnElement(id, cg7MEClqRoP1PRRXRqF0_, qycvoDlqBv7EOOJOOu3k_, columnElement.Location, double_1, elementAlignment_0, double_0, nullable_1 ?? columnElement.TopLevelId, double_3);
			}
			if (structuralElement_0 is FoundationElement qUqIEFlaWSHBMmuC8lt3)
			{
				return new FoundationElement(qUqIEFlaWSHBMmuC8lt3.Id, cg7MEClqRoP1PRRXRqF0_, qycvoDlqBv7EOOJOOu3k_, qUqIEFlaWSHBMmuC8lt3.Location, double_1, elementAlignment_0, double_0);
			}
			if (structuralElement_0 is BeamElement beamElement)
			{
				if (!beamElement.IsArc || !beamElement.Arc.HasValue)
				{
					return new BeamElement(beamElement.Id, cg7MEClqRoP1PRRXRqF0_, qycvoDlqBv7EOOJOOu3k_, beamElement.CenterLine, elementAlignment_0, double_0);
				}
				return new BeamElement(beamElement.Id, cg7MEClqRoP1PRRXRqF0_, qycvoDlqBv7EOOJOOu3k_, beamElement.Arc.Value, elementAlignment_0, double_0);
			}
			if (structuralElement_0 is WallElement wallElement)
			{
				return new WallElement(wallElement.Id, cg7MEClqRoP1PRRXRqF0_, qycvoDlqBv7EOOJOOu3k_, wallElement.CenterLine, double_2, elementAlignment_0, double_0);
			}
			if (structuralElement_0 is SlabElement slabElement)
			{
				return new SlabElement(slabElement.Id, cg7MEClqRoP1PRRXRqF0_, qycvoDlqBv7EOOJOOu3k_, slabElement.Boundary, double_0);
			}
			if (structuralElement_0 is SlabOpeningElement { Id: var id2 } slabOpeningElement)
			{
				return new SlabOpeningElement(id2, cg7MEClqRoP1PRRXRqF0_, slabOpeningElement.HostSlabId, slabOpeningElement.Boundary, double_0, nullable_1 ?? slabOpeningElement.TopLevelId, double_3);
			}
			throw new NotSupportedException("Element type " + structuralElement_0.GetType().Name + " chua ho tro property edit.");
		}
		throw new ArgumentNullException("source");
	}

	public static StructuralElement DtIldxyjPSX(StructuralElement structuralElement_0, DraftLevelId cg7MEClqRoP1PRRXRqF0_0, DraftEntityId? nullable_0 = null, DraftEntityId? nullable_1 = null)
	{
		if (structuralElement_0 != null)
		{
			DraftEntityId draftEntityId = nullable_0 ?? structuralElement_0.Id;
			if (structuralElement_0 is ColumnElement columnElement)
			{
				return new ColumnElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_0, columnElement.SectionProfileId.Value, columnElement.Location, columnElement.RotationDegrees, columnElement.Alignment, columnElement.BaseOffsetMm, columnElement.TopLevelId, columnElement.TopOffsetMm);
			}
			if (structuralElement_0 is FoundationElement qUqIEFlaWSHBMmuC8lt3)
			{
				return new FoundationElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_0, qUqIEFlaWSHBMmuC8lt3.SectionProfileId.Value, qUqIEFlaWSHBMmuC8lt3.Location, qUqIEFlaWSHBMmuC8lt3.RotationDegrees, qUqIEFlaWSHBMmuC8lt3.Alignment, qUqIEFlaWSHBMmuC8lt3.BaseOffsetMm);
			}
			if (structuralElement_0 is BeamElement beamElement)
			{
				if (!beamElement.IsArc || !beamElement.Arc.HasValue)
				{
					return new BeamElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_0, beamElement.SectionProfileId.Value, beamElement.CenterLine, beamElement.Alignment, beamElement.BaseOffsetMm);
				}
				return new BeamElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_0, beamElement.SectionProfileId.Value, beamElement.Arc.Value, beamElement.Alignment, beamElement.BaseOffsetMm);
			}
			if (structuralElement_0 is WallElement wallElement)
			{
				return new WallElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_0, wallElement.SectionProfileId.Value, wallElement.CenterLine, wallElement.UnconnectedHeightMm, wallElement.Alignment, wallElement.BaseOffsetMm);
			}
			if (structuralElement_0 is SlabElement slabElement)
			{
				return new SlabElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_0, slabElement.SectionProfileId.Value, slabElement.Boundary, slabElement.BaseOffsetMm);
			}
			if (structuralElement_0 is SlabOpeningElement slabOpeningElement)
			{
				DraftEntityId w2HOiolqcYGhlF7kiwDO_ = nullable_1 ?? slabOpeningElement.HostSlabId;
				return new SlabOpeningElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_0, w2HOiolqcYGhlF7kiwDO_, slabOpeningElement.Boundary, slabOpeningElement.BaseOffsetMm, slabOpeningElement.TopLevelId, slabOpeningElement.TopOffsetMm);
			}
			throw new NotSupportedException("Element type " + structuralElement_0.GetType().Name + " chua ho tro copy level.");
		}
		throw new ArgumentNullException("source");
	}

	public static IDraftCommand uuMldmqFsYL(DraftDocument draftDocument_0, IEnumerable<DraftEntityId> ienumerable_0, IEnumerable<DraftLevelId> ienumerable_1, out IReadOnlyList<DraftEntityId> ireadOnlyList_0)
	{
		if (draftDocument_0 != null)
		{
			List<StructuralElement> list = (from id in ienumerable_0.Distinct()
				select draftDocument_0.boXlgCnG9Rl(id, out var yt13eglalaLmuXREb6Na_) ? yt13eglalaLmuXREb6Na_ : null into item
				where item != null
				select item).Cast<StructuralElement>().ToList();
			if (list.Count != 0)
			{
				List<DraftEntityId> list2 = new List<DraftEntityId>();
				List<IDraftCommand> list3 = new List<IDraftCommand>();
				List<DraftLevel> source = draftDocument_0.Levels.OrderBy((DraftLevel l) => l.ElevationMm).ToList();
				foreach (DraftLevelId tXPJ8olIqia in ienumerable_1.Distinct())
				{
					if (!draftDocument_0.CJqlgHN2OXp(tXPJ8olIqia, out var sCkJ8AH0ubN) || sCkJ8AH0ubN == null)
					{
						continue;
					}
					DraftLevel draftLevel2 = source.FirstOrDefault((DraftLevel l) => l.ElevationMm > sCkJ8AH0ubN.ElevationMm);
					Dictionary<DraftEntityId, DraftEntityId> dictionary = list.ToDictionary((StructuralElement item) => item.Id, (StructuralElement _) => DraftEntityId.tUjlq3yy5Z6());
					List<SlabElement> source2 = (from s in draftDocument_0.Elements.OfType<SlabElement>()
						where s.LevelId == tXPJ8olIqia
						select s).ToList();
					foreach (StructuralElement item in list.OrderBy((StructuralElement item) => (item is SlabOpeningElement) ? 1 : 0))
					{
						DraftEntityId draftEntityId = dictionary[item.Id];
						StructuralElement structuralElement2;
						if (!(item is ColumnElement columnElement))
						{
							SlabOpeningElement EUjJ8YM18PC = item as SlabOpeningElement;
							if (EUjJ8YM18PC == null)
							{
								if (!(item is FoundationElement qUqIEFlaWSHBMmuC8lt3))
								{
									if (item is BeamElement beamElement)
									{
										structuralElement2 = ((beamElement.IsArc && beamElement.Arc.HasValue) ? new BeamElement(draftEntityId, tXPJ8olIqia, beamElement.SectionProfileId.GetValueOrDefault(), beamElement.Arc.Value, beamElement.Alignment, beamElement.BaseOffsetMm) : new BeamElement(draftEntityId, tXPJ8olIqia, beamElement.SectionProfileId.GetValueOrDefault(), beamElement.CenterLine, beamElement.Alignment, beamElement.BaseOffsetMm));
									}
									else if (!(item is WallElement wallElement))
									{
										if (!(item is SlabElement slabElement))
										{
											continue;
										}
										structuralElement2 = new SlabElement(draftEntityId, tXPJ8olIqia, slabElement.SectionProfileId.GetValueOrDefault(), slabElement.Boundary, slabElement.BaseOffsetMm);
									}
									else
									{
										structuralElement2 = new WallElement(draftEntityId, tXPJ8olIqia, wallElement.SectionProfileId.GetValueOrDefault(), wallElement.CenterLine, wallElement.UnconnectedHeightMm, wallElement.Alignment, wallElement.BaseOffsetMm);
									}
								}
								else
								{
									structuralElement2 = new FoundationElement(draftEntityId, tXPJ8olIqia, qUqIEFlaWSHBMmuC8lt3.SectionProfileId.GetValueOrDefault(), qUqIEFlaWSHBMmuC8lt3.Location, qUqIEFlaWSHBMmuC8lt3.RotationDegrees, qUqIEFlaWSHBMmuC8lt3.Alignment, qUqIEFlaWSHBMmuC8lt3.BaseOffsetMm);
								}
							}
							else
							{
								DraftEntityId w2HOiolqcYGhlF7kiwDO_;
								if (!dictionary.TryGetValue(EUjJ8YM18PC.HostSlabId, out var value))
								{
									DraftPoint jisJ8d5UDKP = new DraftPoint(EUjJ8YM18PC.Boundary.Vertices.Average((DraftPoint v) => v.X), EUjJ8YM18PC.Boundary.Vertices.Average((DraftPoint v) => v.Y));
									w2HOiolqcYGhlF7kiwDO_ = source2.FirstOrDefault((SlabElement s) => s.Boundary.Contains(jisJ8d5UDKP) || EUjJ8YM18PC.Boundary.Vertices.Any((DraftPoint v) => s.Boundary.Contains(v)))?.Id ?? EUjJ8YM18PC.HostSlabId;
								}
								else
								{
									w2HOiolqcYGhlF7kiwDO_ = value;
								}
								DraftLevelId? nullable_ = draftLevel2?.Id;
								structuralElement2 = new SlabOpeningElement(draftEntityId, tXPJ8olIqia, w2HOiolqcYGhlF7kiwDO_, EUjJ8YM18PC.Boundary, EUjJ8YM18PC.BaseOffsetMm, nullable_, EUjJ8YM18PC.TopOffsetMm);
							}
						}
						else
						{
							DraftLevelId? nullable_2 = draftLevel2?.Id;
							structuralElement2 = new ColumnElement(draftEntityId, tXPJ8olIqia, columnElement.SectionProfileId.GetValueOrDefault(), columnElement.Location, columnElement.RotationDegrees, columnElement.Alignment, columnElement.BaseOffsetMm, nullable_2, columnElement.TopOffsetMm);
						}
						list3.Add(new AddElementCommand(structuralElement2, "Copy cấu kiện sang tầng"));
						list2.Add(structuralElement2.Id);
					}
				}
				ireadOnlyList_0 = list2;
				if (list3.Count == 0)
				{
					throw new InvalidOperationException("Không có level đích hợp lệ để copy.");
				}
				return new CompositeDraftCommand("Copy cấu kiện sang tầng", list3);
			}
			ireadOnlyList_0 = Array.Empty<DraftEntityId>();
			throw new InvalidOperationException("Không có cấu kiện nào được chọn để copy.");
		}
		throw new ArgumentNullException("document");
	}

	public static IDraftCommand RjEldjmvm0P(DraftDocument draftDocument_0, IEnumerable<DraftEntityId> ienumerable_0, DraftVector2 draftVector2_0, out IReadOnlyList<DraftEntityId> ireadOnlyList_0)
	{
		if (draftDocument_0 != null)
		{
			List<DraftEntityId> list = new List<DraftEntityId>();
			List<IDraftCommand> list2 = new List<IDraftCommand>();
			foreach (DraftEntityId item in ienumerable_0.Distinct())
			{
				if (!draftDocument_0.boXlgCnG9Rl(item, out var yt13eglalaLmuXREb6Na_) || yt13eglalaLmuXREb6Na_ == null)
				{
					if (draftDocument_0.imglgUvROSb(item, out var qctkcFlqWSLUZOg3NJGY_) && qctkcFlqWSLUZOg3NJGY_ != null)
					{
						DraftEntityId draftEntityId = DraftEntityId.tUjlq3yy5Z6();
						list.Add(draftEntityId);
						double double_ = ((qctkcFlqWSLUZOg3NJGY_.Axis != GridAxis.X) ? (qctkcFlqWSLUZOg3NJGY_.PositionMm + draftVector2_0.Y) : (qctkcFlqWSLUZOg3NJGY_.PositionMm + draftVector2_0.X));
						string string_ = qctkcFlqWSLUZOg3NJGY_.Name + "'";
						list2.Add(new AddGridCommand(new DraftGrid(draftEntityId, string_, qctkcFlqWSLUZOg3NJGY_.Axis, double_)));
					}
				}
				else
				{
					DraftEntityId draftEntityId2 = DraftEntityId.tUjlq3yy5Z6();
					list.Add(draftEntityId2);
					list2.Add(new AddElementCommand(GxpldnHXvYQ(yt13eglalaLmuXREb6Na_, draftVector2_0, draftEntityId2), "Sao chép cấu kiện"));
				}
			}
			ireadOnlyList_0 = list;
			return new CompositeDraftCommand("Sao chép đối tượng", list2);
		}
		throw new ArgumentNullException("document");
	}

	public static IDraftCommand DjuldNdRs8M(DraftDocument draftDocument_0, IEnumerable<DraftEntityId> ienumerable_0, DraftVector2 draftVector2_0)
	{
		if (draftDocument_0 != null)
		{
			List<IDraftCommand> list = new List<IDraftCommand>();
			foreach (DraftEntityId item in ienumerable_0.Distinct())
			{
				if (!draftDocument_0.boXlgCnG9Rl(item, out var yt13eglalaLmuXREb6Na_) || yt13eglalaLmuXREb6Na_ == null)
				{
					if (!draftDocument_0.imglgUvROSb(item, out var qctkcFlqWSLUZOg3NJGY_) || qctkcFlqWSLUZOg3NJGY_ == null)
					{
						if (draftDocument_0.SiteBoundary != null && draftDocument_0.SiteBoundary.Id == item)
						{
							DraftPolygon f6nL0hlane3tVpcOMv3j_ = RXTldPPj8H5(draftDocument_0.SiteBoundary.Polygon, draftVector2_0);
							list.Add(new EditSiteBoundaryCommand(new DraftBoundary(draftDocument_0.SiteBoundary.Id, draftDocument_0.SiteBoundary.Kind, f6nL0hlane3tVpcOMv3j_)));
						}
					}
					else
					{
						double double_ = ((qctkcFlqWSLUZOg3NJGY_.Axis != GridAxis.X) ? (qctkcFlqWSLUZOg3NJGY_.PositionMm + draftVector2_0.Y) : (qctkcFlqWSLUZOg3NJGY_.PositionMm + draftVector2_0.X));
						list.Add(new EditGridCommand(new DraftGrid(qctkcFlqWSLUZOg3NJGY_.Id, qctkcFlqWSLUZOg3NJGY_.Name, qctkcFlqWSLUZOg3NJGY_.Axis, double_)));
					}
				}
				else
				{
					list.Add(new EditElementCommand(GxpldnHXvYQ(yt13eglalaLmuXREb6Na_, draftVector2_0), "Di chuyển cấu kiện"));
				}
			}
			return new CompositeDraftCommand("Di chuyển đối tượng", list);
		}
		throw new ArgumentNullException("document");
	}

	public static IDraftCommand iAcldcmWbPp(DraftDocument draftDocument_0, DraftEntityId draftEntityId_0, DraftSegment draftSegment_0, DraftPoint draftPoint_0)
	{
		if (draftDocument_0 != null)
		{
			if (!draftDocument_0.boXlgCnG9Rl(draftEntityId_0, out var yt13eglalaLmuXREb6Na_) || yt13eglalaLmuXREb6Na_ == null)
			{
				throw new InvalidOperationException("Không tìm thấy cấu kiện cần căn chỉnh.");
			}
			DraftVector2 draftVector2 = draftSegment_0.Direction.Mt9lgurumdG().SV0lg1UGYiP();
			double num = (draftPoint_0 - draftSegment_0.Start).Dot(draftVector2);
			DraftVector2 gn3RsClg81XuXEWYix6y_ = -draftVector2 * num;
			return new EditElementCommand(GxpldnHXvYQ(yt13eglalaLmuXREb6Na_, gn3RsClg81XuXEWYix6y_), "Căn chỉnh mép cấu kiện (Align)");
		}
		throw new ArgumentNullException("document");
	}

	public static IDraftCommand xKtldTlJN06(DraftDocument draftDocument_0, DraftEntityId draftEntityId_0, DraftPoint draftPoint_0, DraftEntityId draftEntityId_1, DraftPoint draftPoint_1)
	{
		if (draftDocument_0 == null)
		{
			throw new ArgumentNullException("document");
		}
		if (draftDocument_0.boXlgCnG9Rl(draftEntityId_0, out var yt13eglalaLmuXREb6Na_) && yt13eglalaLmuXREb6Na_ != null)
		{
			DraftSegment centerLine;
			if (yt13eglalaLmuXREb6Na_ is BeamElement beamElement)
			{
				centerLine = beamElement.CenterLine;
			}
			else
			{
				if (!(yt13eglalaLmuXREb6Na_ is WallElement wallElement))
				{
					throw new InvalidOperationException("Cấu kiện 1 phải là Dầm hoặc Vách để thực hiện Trim/Extend.");
				}
				centerLine = wallElement.CenterLine;
			}
			if (!draftDocument_0.boXlgCnG9Rl(draftEntityId_1, out var structuralElement_2) || structuralElement_2 == null)
			{
				if (draftDocument_0.imglgUvROSb(draftEntityId_1, out var qctkcFlqWSLUZOg3NJGY_) && qctkcFlqWSLUZOg3NJGY_ != null)
				{
					DraftVector2 direction = centerLine.Direction;
					DraftPoint draftPoint2;
					if (qctkcFlqWSLUZOg3NJGY_.Axis != GridAxis.X)
					{
						if (!(Math.Abs(direction.Y) >= 1E-06))
						{
							throw new InvalidOperationException("Cấu kiện song song với trục Y.");
						}
						double num = (qctkcFlqWSLUZOg3NJGY_.PositionMm - centerLine.Start.Y) / direction.Y;
						draftPoint2 = centerLine.Start + direction * num;
					}
					else
					{
						if (Math.Abs(direction.X) < 1E-06)
						{
							throw new InvalidOperationException("Cấu kiện song song với trục X.");
						}
						double num2 = (qctkcFlqWSLUZOg3NJGY_.PositionMm - centerLine.Start.X) / direction.X;
						draftPoint2 = centerLine.Start + direction * num2;
					}
					double num3 = direction.X * direction.X + direction.Y * direction.Y;
					double num4 = ((draftPoint2.X - centerLine.Start.X) * direction.X + (draftPoint2.Y - centerLine.Start.Y) * direction.Y) / num3;
					DraftSegment noge7elgqlsPUyYRUQcm_ = ((((draftPoint_0.X - centerLine.Start.X) * direction.X + (draftPoint_0.Y - centerLine.Start.Y) * direction.Y) / num3 >= num4) ? new DraftSegment(draftPoint2, centerLine.End) : new DraftSegment(centerLine.Start, draftPoint2));
					if (yt13eglalaLmuXREb6Na_ is BeamElement { Id: var id, LevelId: var levelId, SectionProfileId: var sectionProfileId } beamElement2)
					{
						return new EditElementCommand(new BeamElement(id, levelId, sectionProfileId.Value, noge7elgqlsPUyYRUQcm_, beamElement2.Alignment, beamElement2.BaseOffsetMm), "Trim/Extend vào trục");
					}
					if (yt13eglalaLmuXREb6Na_ is WallElement { Id: var id2, LevelId: var levelId2, SectionProfileId: var sectionProfileId2 } wallElement2)
					{
						return new EditElementCommand(new WallElement(id2, levelId2, sectionProfileId2.Value, noge7elgqlsPUyYRUQcm_, wallElement2.UnconnectedHeightMm, wallElement2.Alignment, wallElement2.BaseOffsetMm), "Trim/Extend vào trục");
					}
				}
			}
			else
			{
				if (structuralElement_2 is BeamElement || structuralElement_2 is WallElement)
				{
					DraftSegment draftSegment = ((structuralElement_2 is BeamElement beamElement3) ? beamElement3.CenterLine : ((WallElement)structuralElement_2).CenterLine);
					DraftVector2 direction2 = centerLine.Direction;
					DraftVector2 direction3 = draftSegment.Direction;
					double num5 = direction2.X * direction3.Y - direction2.Y * direction3.X;
					if (Math.Abs(num5) >= 1E-06)
					{
						DraftVector2 draftVector2 = draftSegment.Start - centerLine.Start;
						double num6 = (draftVector2.X * direction3.Y - draftVector2.Y * direction3.X) / num5;
						double num7 = (draftVector2.X * direction2.Y - draftVector2.Y * direction2.X) / num5;
						DraftPoint draftPoint3 = centerLine.Start + direction2 * num6;
						double num8 = direction2.X * direction2.X + direction2.Y * direction2.Y;
						double num9 = ((draftPoint_0.X - centerLine.Start.X) * direction2.X + (draftPoint_0.Y - centerLine.Start.Y) * direction2.Y) / num8;
						DraftSegment draftSegment_2 = ((num9 >= num6) ? new DraftSegment(draftPoint3, centerLine.End) : new DraftSegment(centerLine.Start, draftPoint3));
						if (!(draftSegment_2.Length >= 10.0))
						{
							draftSegment_2 = ((!(num9 >= num6)) ? new DraftSegment(centerLine.Start - direction2.Mt9lgurumdG() * 500.0, draftPoint3) : new DraftSegment(draftPoint3, centerLine.End + direction2.Mt9lgurumdG() * 500.0));
						}
						double num10 = direction3.X * direction3.X + direction3.Y * direction3.Y;
						double num11 = ((draftPoint_1.X - draftSegment.Start.X) * direction3.X + (draftPoint_1.Y - draftSegment.Start.Y) * direction3.Y) / num10;
						DraftSegment draftSegment_3 = ((num11 >= num7) ? new DraftSegment(draftPoint3, draftSegment.End) : new DraftSegment(draftSegment.Start, draftPoint3));
						if (!(draftSegment_3.Length >= 10.0))
						{
							draftSegment_3 = ((!(num11 >= num7)) ? new DraftSegment(draftSegment.Start - direction3.Mt9lgurumdG() * 500.0, draftPoint3) : new DraftSegment(draftPoint3, draftSegment.End + direction3.Mt9lgurumdG() * 500.0));
						}
						List<IDraftCommand> list = new List<IDraftCommand>();
						if (yt13eglalaLmuXREb6Na_ is BeamElement beamElement4)
						{
							list.Add(new EditElementCommand(new BeamElement(beamElement4.Id, beamElement4.LevelId, beamElement4.SectionProfileId.Value, draftSegment_2, beamElement4.Alignment, beamElement4.BaseOffsetMm)));
						}
						else if (yt13eglalaLmuXREb6Na_ is WallElement wallElement3)
						{
							list.Add(new EditElementCommand(new WallElement(wallElement3.Id, wallElement3.LevelId, wallElement3.SectionProfileId.Value, draftSegment_2, wallElement3.UnconnectedHeightMm, wallElement3.Alignment, wallElement3.BaseOffsetMm)));
						}
						if (!(structuralElement_2 is BeamElement beamElement5))
						{
							if (structuralElement_2 is WallElement wallElement4)
							{
								list.Add(new EditElementCommand(new WallElement(wallElement4.Id, wallElement4.LevelId, wallElement4.SectionProfileId.Value, draftSegment_3, wallElement4.UnconnectedHeightMm, wallElement4.Alignment, wallElement4.BaseOffsetMm)));
							}
						}
						else
						{
							list.Add(new EditElementCommand(new BeamElement(beamElement5.Id, beamElement5.LevelId, beamElement5.SectionProfileId.Value, draftSegment_3, beamElement5.Alignment, beamElement5.BaseOffsetMm)));
						}
						return new CompositeDraftCommand("Trim/Extend góc (TR)", list);
					}
					throw new InvalidOperationException("Hai cấu kiện song song, không thể Trim/Extend góc.");
				}
				if (structuralElement_2 is ColumnElement { Location: var location })
				{
					DraftVector2 direction4 = centerLine.Direction;
					double num12 = direction4.X * direction4.X + direction4.Y * direction4.Y;
					double num13 = ((location.X - centerLine.Start.X) * direction4.X + (location.Y - centerLine.Start.Y) * direction4.Y) / num12;
					DraftSegment draftSegment_4 = ((((draftPoint_0.X - centerLine.Start.X) * direction4.X + (draftPoint_0.Y - centerLine.Start.Y) * direction4.Y) / num12 >= num13) ? new DraftSegment(location, centerLine.End) : new DraftSegment(centerLine.Start, location));
					if (yt13eglalaLmuXREb6Na_ is BeamElement { Id: var id3, LevelId: var levelId3, SectionProfileId: var sectionProfileId3 } beamElement6)
					{
						return new EditElementCommand(new BeamElement(id3, levelId3, sectionProfileId3.Value, draftSegment_4, beamElement6.Alignment, beamElement6.BaseOffsetMm), "Trim/Extend vào cột");
					}
					if (yt13eglalaLmuXREb6Na_ is WallElement { Id: var id4, LevelId: var levelId4, SectionProfileId: var sectionProfileId4 } wallElement5)
					{
						return new EditElementCommand(new WallElement(id4, levelId4, sectionProfileId4.Value, draftSegment_4, wallElement5.UnconnectedHeightMm, wallElement5.Alignment, wallElement5.BaseOffsetMm), "Trim/Extend vào cột");
					}
				}
			}
			throw new InvalidOperationException("Không thể thực hiện Trim/Extend với đối tượng đã chọn.");
		}
		throw new InvalidOperationException("Không tìm thấy cấu kiện thứ 1.");
	}

	public static IDraftCommand InLld3yCsKM(DraftDocument draftDocument_0, DraftEntityId draftEntityId_0, DraftPoint draftPoint_0, DraftSegment draftSegment_0)
	{
		if (draftDocument_0 != null)
		{
			if (draftDocument_0.boXlgCnG9Rl(draftEntityId_0, out var yt13eglalaLmuXREb6Na_) && yt13eglalaLmuXREb6Na_ != null)
			{
				DraftSegment centerLine;
				if (!(yt13eglalaLmuXREb6Na_ is BeamElement beamElement))
				{
					if (!(yt13eglalaLmuXREb6Na_ is WallElement wallElement))
					{
						throw new InvalidOperationException("Cấu kiện phải là Dầm hoặc Vách để thực hiện Extend.");
					}
					centerLine = wallElement.CenterLine;
				}
				else
				{
					centerLine = beamElement.CenterLine;
				}
				DraftVector2 direction = centerLine.Direction;
				DraftVector2 direction2 = draftSegment_0.Direction;
				double num = direction.X * direction2.Y - direction.Y * direction2.X;
				if (Math.Abs(num) >= 1E-06)
				{
					DraftVector2 draftVector2 = draftSegment_0.Start - centerLine.Start;
					double num2 = (draftVector2.X * direction2.Y - draftVector2.Y * direction2.X) / num;
					DraftPoint draftPoint2 = centerLine.Start + direction * num2;
					double num3 = direction.X * direction.X + direction.Y * direction.Y;
					double num4 = ((draftPoint_0.X - centerLine.Start.X) * direction.X + (draftPoint_0.Y - centerLine.Start.Y) * direction.Y) / num3;
					DraftSegment draftSegment_1 = ((num4 >= num2) ? new DraftSegment(draftPoint2, centerLine.End) : new DraftSegment(centerLine.Start, draftPoint2));
					if (!(draftSegment_1.Length >= 10.0))
					{
						draftSegment_1 = ((num4 >= num2) ? new DraftSegment(draftPoint2, centerLine.End + direction.Mt9lgurumdG() * 500.0) : new DraftSegment(centerLine.Start - direction.Mt9lgurumdG() * 500.0, draftPoint2));
					}
					if (!(yt13eglalaLmuXREb6Na_ is BeamElement { Id: var id, LevelId: var levelId, SectionProfileId: var sectionProfileId } beamElement2))
					{
						if (!(yt13eglalaLmuXREb6Na_ is WallElement { Id: var id2, LevelId: var levelId2, SectionProfileId: var sectionProfileId2 } wallElement2))
						{
							throw new InvalidOperationException("Không thể thực hiện Extend với cấu kiện đã chọn.");
						}
						return new EditElementCommand(new WallElement(id2, levelId2, sectionProfileId2.Value, draftSegment_1, wallElement2.UnconnectedHeightMm, wallElement2.Alignment, wallElement2.BaseOffsetMm), "Kéo dài cấu kiện (Extend)");
					}
					return new EditElementCommand(new BeamElement(id, levelId, sectionProfileId.Value, draftSegment_1, beamElement2.Alignment, beamElement2.BaseOffsetMm), "Kéo dài cấu kiện (Extend)");
				}
				throw new InvalidOperationException("Cấu kiện song song với đường biên mốc, không thể Extend.");
			}
			throw new InvalidOperationException("Không tìm thấy cấu kiện cần kéo dài.");
		}
		throw new ArgumentNullException("document");
	}

	private static DraftSegment l2SldZqOSqR(DraftSegment draftSegment_0, DraftVector2 draftVector2_0)
	{
		return new DraftSegment(draftSegment_0.Start + draftVector2_0, draftSegment_0.End + draftVector2_0);
	}

	private static DraftPolygon RXTldPPj8H5(DraftPolygon draftPolygon_0, DraftVector2 draftVector2_0)
	{
		return new DraftPolygon(draftPolygon_0.Vertices.Select((DraftPoint point) => point + draftVector2_0));
	}

	private static DraftPolygon EZZldR3toIw(DraftPolygon draftPolygon_0, int int_0, DraftPoint draftPoint_0)
	{
		if (int_0 < 0 || int_0 >= draftPolygon_0.Vertices.Count)
		{
			throw new ArgumentOutOfRangeException("vertexIndex");
		}
		List<DraftPoint> list = draftPolygon_0.Vertices.ToList();
		list[int_0] = draftPoint_0;
		return new DraftPolygon(list);
	}

	internal static bool uaFD4QQfQU9IGOu2BfKC()
	{
		return HwOwJ1QfwqpvF5nBgV3C == null;
	}
}

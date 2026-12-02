using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Persistence;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

internal static class DraftDocumentMapper
{
	internal static object oSm3BHQfyERj0UyCertE;

	public static DraftDocumentDto Sx4ldIDZD5c(DraftDocument draftDocument_0, DateTime dateTime_0)
	{
		if (draftDocument_0 != null)
		{
			DraftDocumentDto draftDocumentDto = new DraftDocumentDto();
			draftDocumentDto.ProjectId = draftDocument_0.Id.Value;
			draftDocumentDto.Name = draftDocument_0.Name;
			draftDocumentDto.SavedAtUtc = dateTime_0.ToUniversalTime();
			draftDocumentDto.SiteBoundary = ((draftDocument_0.SiteBoundary != null) ? p9qldSomQ38(draftDocument_0.SiteBoundary) : null);
			draftDocumentDto.Levels.AddRange(draftDocument_0.Levels.Select((DraftLevel level) => new DraftLevelDto
			{
				Id = level.Id.Value,
				Name = level.Name,
				ElevationMm = level.ElevationMm
			}));
			draftDocumentDto.Grids.AddRange(draftDocument_0.Grids.Select((DraftGrid grid) => new DraftGridDto
			{
				Id = grid.Id.Value,
				Name = grid.Name,
				Axis = grid.Axis,
				PositionMm = grid.PositionMm
			}));
			draftDocumentDto.Sections.AddRange(draftDocument_0.Sections.Select((SectionProfile section) => new DraftSectionDto
			{
				Id = section.Id.Value,
				Name = section.Name,
				Shape = section.Shape,
				Usage = section.Usage,
				WidthMm = section.WidthMm,
				DepthMm = section.DepthMm,
				ThicknessMm = section.ThicknessMm,
				MaterialKey = section.MaterialKey,
				FamilyName = section.FamilyName
			}));
			draftDocumentDto.Elements.AddRange(draftDocument_0.Elements.Select(YYQld8Ayecd));
			draftDocumentDto.TypicalFloorGroups.AddRange(draftDocument_0.TypicalFloorGroups.Select((TypicalFloorGroup group) => new DraftTypicalFloorGroupDto
			{
				Id = group.Id.Value,
				Name = group.Name,
				TemplateLevelId = group.TemplateLevelId.Value,
				MemberLevelIds = group.MemberLevelIds.Select((DraftLevelId id) => id.Value).ToList()
			}));
			return draftDocumentDto;
		}
		throw new ArgumentNullException("document");
	}

	public static DraftDocument aT6ldyx0yXP(DraftDocumentDto draftDocumentDto_0)
	{
		if (draftDocumentDto_0 == null)
		{
			throw new ArgumentNullException("dto");
		}
		if (draftDocumentDto_0.SchemaVersion == 1)
		{
			DraftDocument draftDocument2 = new DraftDocument(new DraftProjectId(draftDocumentDto_0.ProjectId), draftDocumentDto_0.Name);
			List<DraftLevelDto> levels = draftDocumentDto_0.Levels;
			if (levels != null)
			{
				foreach (DraftLevelDto item in levels)
				{
					draftDocument2.Deelqp7y8N8(new DraftLevel(new DraftLevelId(item.Id), item.Name, item.ElevationMm));
				}
				List<DraftGridDto> grids = draftDocumentDto_0.Grids;
				if (grids != null)
				{
					foreach (DraftGridDto item2 in grids)
					{
						draftDocument2.uBqlqtuHwcc(new DraftGrid(new DraftEntityId(item2.Id), item2.Name, item2.Axis, item2.PositionMm));
					}
					foreach (DraftSectionDto item3 in draftDocumentDto_0.Sections ?? throw DKhldarUvaH("Sections"))
					{
						draftDocument2.RROlqzT9USG(new SectionProfile(new DraftSectionId(item3.Id), item3.Name, item3.Shape, item3.Usage, item3.WidthMm, item3.DepthMm, item3.ThicknessMm, item3.MaterialKey, item3.FamilyName));
					}
					if (draftDocumentDto_0.SiteBoundary != null)
					{
						draftDocument2.jsAlgsFDq3n(LRCldWGd6Sl(draftDocumentDto_0.SiteBoundary));
					}
					List<DraftElementDto> elements = draftDocumentDto_0.Elements;
					if (elements != null)
					{
						foreach (DraftElementDto item4 in elements)
						{
							draftDocument2.asClgnOdu63(xBild5Qdb3n(item4));
						}
						{
							foreach (DraftTypicalFloorGroupDto item5 in draftDocumentDto_0.TypicalFloorGroups ?? new List<DraftTypicalFloorGroupDto>())
							{
								draftDocument2.Q7qlgltgSsq(new TypicalFloorGroup(new TypicalGroupId(item5.Id), item5.Name, new DraftLevelId(item5.TemplateLevelId), item5.MemberLevelIds.Select((Guid id) => new DraftLevelId(id))));
							}
							return draftDocument2;
						}
					}
					throw DKhldarUvaH("Elements");
				}
				throw DKhldarUvaH("Grids");
			}
			throw DKhldarUvaH("Levels");
		}
		throw new NotSupportedException($"Schema version {draftDocumentDto_0.SchemaVersion} chua duoc ho tro.");
	}

	private static DraftBoundaryDto p9qldSomQ38(DraftBoundary njT0WZlqOmatJyYnDuQ3_0)
	{
		return new DraftBoundaryDto
		{
			Id = njT0WZlqOmatJyYnDuQ3_0.Id.Value,
			Kind = njT0WZlqOmatJyYnDuQ3_0.Kind,
			Vertices = ElJldqu8XIr(njT0WZlqOmatJyYnDuQ3_0.Polygon.Vertices)
		};
	}

	private static DraftBoundary LRCldWGd6Sl(DraftBoundaryDto draftBoundaryDto_0)
	{
		return new DraftBoundary(new DraftEntityId(draftBoundaryDto_0.Id), draftBoundaryDto_0.Kind, xiEldO2wujT(draftBoundaryDto_0.Vertices, "siteBoundary.vertices"));
	}

	private static DraftElementDto YYQld8Ayecd(StructuralElement structuralElement_0)
	{
		DraftElementDto draftElementDto = new DraftElementDto
		{
			Id = structuralElement_0.Id.Value,
			LevelId = structuralElement_0.LevelId.Value,
			Category = structuralElement_0.Category,
			SectionProfileId = structuralElement_0.SectionProfileId?.Value,
			BaseOffsetMm = structuralElement_0.BaseOffsetMm
		};
		if (!(structuralElement_0 is ColumnElement columnElement))
		{
			if (!(structuralElement_0 is BeamElement beamElement))
			{
				if (structuralElement_0 is WallElement wallElement)
				{
					draftElementDto.Start = bySldgfGTOa(wallElement.CenterLine.Start);
					draftElementDto.End = bySldgfGTOa(wallElement.CenterLine.End);
					draftElementDto.Alignment = wallElement.Alignment;
					draftElementDto.UnconnectedHeightMm = wallElement.UnconnectedHeightMm;
				}
				else if (structuralElement_0 is SlabElement slabElement)
				{
					draftElementDto.Boundary = ElJldqu8XIr(slabElement.Boundary.Vertices);
				}
				else if (structuralElement_0 is SlabOpeningElement slabOpeningElement)
				{
					draftElementDto.Boundary = ElJldqu8XIr(slabOpeningElement.Boundary.Vertices);
					draftElementDto.HostSlabId = (slabOpeningElement.HostSlabId.IsEmpty ? ((Guid?)null) : new Guid?(slabOpeningElement.HostSlabId.Value));
					draftElementDto.TopLevelId = slabOpeningElement.TopLevelId?.Value;
					draftElementDto.TopOffsetMm = slabOpeningElement.TopOffsetMm;
				}
				else
				{
					if (!(structuralElement_0 is FoundationElement qUqIEFlaWSHBMmuC8lt3))
					{
						throw new NotSupportedException("Element type " + structuralElement_0.GetType().Name + " chua duoc ho tro.");
					}
					draftElementDto.Location = bySldgfGTOa(qUqIEFlaWSHBMmuC8lt3.Location);
					draftElementDto.RotationDegrees = qUqIEFlaWSHBMmuC8lt3.RotationDegrees;
					draftElementDto.Alignment = qUqIEFlaWSHBMmuC8lt3.Alignment;
				}
			}
			else
			{
				draftElementDto.Start = bySldgfGTOa(beamElement.CenterLine.Start);
				draftElementDto.End = bySldgfGTOa(beamElement.CenterLine.End);
				draftElementDto.Alignment = beamElement.Alignment;
				if (beamElement.IsArc && beamElement.Arc.HasValue)
				{
					draftElementDto.IsArc = true;
					draftElementDto.Mid = bySldgfGTOa(beamElement.Arc.Value.Mid);
				}
			}
		}
		else
		{
			draftElementDto.Location = bySldgfGTOa(columnElement.Location);
			draftElementDto.RotationDegrees = columnElement.RotationDegrees;
			draftElementDto.Alignment = columnElement.Alignment;
			draftElementDto.TopLevelId = columnElement.TopLevelId?.Value;
			draftElementDto.TopOffsetMm = columnElement.TopOffsetMm;
		}
		return draftElementDto;
	}

	private static StructuralElement xBild5Qdb3n(DraftElementDto draftElementDto_0)
	{
		DraftEntityId draftEntityId = new DraftEntityId(draftElementDto_0.Id);
		DraftLevelId cg7MEClqRoP1PRRXRqF0_ = new DraftLevelId(draftElementDto_0.LevelId);
		switch (draftElementDto_0.Category)
		{
		case StructuralElementCategory.Foundation:
			return new FoundationElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_, K8vldusHR6a(draftElementDto_0), c80ld7eLRhx(draftElementDto_0.Location, "location"), draftElementDto_0.RotationDegrees, draftElementDto_0.Alignment, draftElementDto_0.BaseOffsetMm);
		case StructuralElementCategory.Wall:
			return new WallElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_, K8vldusHR6a(draftElementDto_0), XuHld1qucDL(draftElementDto_0), draftElementDto_0.UnconnectedHeightMm, draftElementDto_0.Alignment, draftElementDto_0.BaseOffsetMm);
		case StructuralElementCategory.Opening:
		{
			DraftLevelId? nullable_2 = ((!draftElementDto_0.TopLevelId.HasValue) ? ((DraftLevelId?)null) : new DraftLevelId?(new DraftLevelId(draftElementDto_0.TopLevelId.Value)));
			DraftEntityId w2HOiolqcYGhlF7kiwDO_ = (draftElementDto_0.HostSlabId.HasValue ? new DraftEntityId(draftElementDto_0.HostSlabId.Value) : DraftEntityId.JrTlqZKFeFQ);
			return new SlabOpeningElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_, w2HOiolqcYGhlF7kiwDO_, xiEldO2wujT(draftElementDto_0.Boundary, "boundary"), draftElementDto_0.BaseOffsetMm, nullable_2, draftElementDto_0.TopOffsetMm);
		}
		case StructuralElementCategory.Column:
		{
			DraftLevelId? nullable_ = ((!draftElementDto_0.TopLevelId.HasValue) ? ((DraftLevelId?)null) : new DraftLevelId?(new DraftLevelId(draftElementDto_0.TopLevelId.Value)));
			return new ColumnElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_, K8vldusHR6a(draftElementDto_0), c80ld7eLRhx(draftElementDto_0.Location, "location"), draftElementDto_0.RotationDegrees, draftElementDto_0.Alignment, draftElementDto_0.BaseOffsetMm, nullable_, draftElementDto_0.TopOffsetMm);
		}
		case StructuralElementCategory.Beam:
			if (draftElementDto_0.IsArc && draftElementDto_0.Mid != null && draftElementDto_0.Start != null && draftElementDto_0.End != null)
			{
				return new BeamElement(draftArc_0: new DraftArc(c80ld7eLRhx(draftElementDto_0.Start, "start"), c80ld7eLRhx(draftElementDto_0.Mid, "mid"), c80ld7eLRhx(draftElementDto_0.End, "end")), draftEntityId_1: draftEntityId, cg7MEClqRoP1PRRXRqF0_1: cg7MEClqRoP1PRRXRqF0_, draftSectionId_0: K8vldusHR6a(draftElementDto_0), elementAlignment_1: draftElementDto_0.Alignment, double_1: draftElementDto_0.BaseOffsetMm);
			}
			return new BeamElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_, K8vldusHR6a(draftElementDto_0), XuHld1qucDL(draftElementDto_0), draftElementDto_0.Alignment, draftElementDto_0.BaseOffsetMm);
		default:
			throw new NotSupportedException($"Element category {draftElementDto_0.Category} chua duoc ho tro.");
		case StructuralElementCategory.Slab:
			return new SlabElement(draftEntityId, cg7MEClqRoP1PRRXRqF0_, K8vldusHR6a(draftElementDto_0), xiEldO2wujT(draftElementDto_0.Boundary, "boundary"), draftElementDto_0.BaseOffsetMm);
		}
	}

	private static DraftSectionId K8vldusHR6a(DraftElementDto draftElementDto_0)
	{
		if (!draftElementDto_0.SectionProfileId.HasValue)
		{
			throw DKhldarUvaH("sectionProfileId");
		}
		return new DraftSectionId(draftElementDto_0.SectionProfileId.Value);
	}

	private static DraftSegment XuHld1qucDL(DraftElementDto draftElementDto_0)
	{
		return new DraftSegment(c80ld7eLRhx(draftElementDto_0.Start, "start"), c80ld7eLRhx(draftElementDto_0.End, "end"));
	}

	private static DraftPoint c80ld7eLRhx(DraftPointDto? point, string string_0)
	{
		if (point == null)
		{
			throw DKhldarUvaH(string_0);
		}
		return new DraftPoint(point.X, point.Y);
	}

	private static DraftPolygon xiEldO2wujT(IEnumerable<DraftPointDto>? points, string string_0)
	{
		if (points == null)
		{
			throw DKhldarUvaH(string_0);
		}
		return new DraftPolygon(points.Select((DraftPointDto point) => new DraftPoint(point.X, point.Y)));
	}

	private static List<DraftPointDto> ElJldqu8XIr(IEnumerable<DraftPoint> ienumerable_0)
	{
		return ienumerable_0.Select(bySldgfGTOa).ToList();
	}

	private static DraftPointDto bySldgfGTOa(DraftPoint draftPoint_0)
	{
		return new DraftPointDto
		{
			X = draftPoint_0.X,
			Y = draftPoint_0.Y
		};
	}

	private static InvalidOperationException DKhldarUvaH(string string_0)
	{
		return new InvalidOperationException("Draft thieu du lieu bat buoc: " + string_0 + ".");
	}

	internal static bool ND5vCWQfSUAfsaGa88NU()
	{
		return oSm3BHQfyERj0UyCertE == null;
	}
}

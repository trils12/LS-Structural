using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Validation;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftDocumentValidator
{
	private static object Q7htbHQrObITBekar40C;

	public IReadOnlyList<DraftValidationMessage> Validate(DraftDocument document)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		List<DraftValidationMessage> list = new List<DraftValidationMessage>();
		v61lO7NFqJW(document, list);
		lkTlOOve1OL(document, list);
		wyAlOq8diKZ(document, list);
		zOllOgok3YC(document, list);
		UMLlOaermRH(document, list);
		KOtlOuFxy4F(document, list);
		return list.AsReadOnly();
	}

	private static void KOtlOuFxy4F(DraftDocument draftDocument_0, ICollection<DraftValidationMessage> icollection_0)
	{
		foreach (IGrouping<string, StructuralElement> item in draftDocument_0.Elements.GroupBy(gTalO1mNsD1))
		{
			foreach (StructuralElement item2 in item.Skip(1))
			{
				icollection_0.Add(Error("ELEMENT_DUPLICATE", "Cau kien bi trung hinh hoc va level.", item2.Id, item2.LevelId));
			}
		}
		foreach (IGrouping<DraftLevelId, ColumnElement> item3 in from c in draftDocument_0.Elements.OfType<ColumnElement>()
			group c by c.LevelId)
		{
			List<ColumnElement> list = item3.ToList();
			for (int num = 0; num < list.Count; num++)
			{
				ColumnElement columnElement = list[num];
				draftDocument_0.CKklgLXWDhO(columnElement.SectionProfileId ?? DraftSectionId.GHxlqw7aN2Z, out var pRHT0GlqVLOP9ZMEH8dQ_);
				double num2 = ((pRHT0GlqVLOP9ZMEH8dQ_ != null && !(pRHT0GlqVLOP9ZMEH8dQ_.WidthMm <= 0.0)) ? pRHT0GlqVLOP9ZMEH8dQ_.WidthMm : 220.0);
				double num3 = ((pRHT0GlqVLOP9ZMEH8dQ_ != null && !(pRHT0GlqVLOP9ZMEH8dQ_.DepthMm <= 0.0)) ? pRHT0GlqVLOP9ZMEH8dQ_.DepthMm : 220.0);
				for (int num4 = num + 1; num4 < list.Count; num4++)
				{
					ColumnElement columnElement2 = list[num4];
					draftDocument_0.CKklgLXWDhO(columnElement2.SectionProfileId ?? DraftSectionId.GHxlqw7aN2Z, out var sectionProfile_2);
					double num5 = ((sectionProfile_2 != null && !(sectionProfile_2.WidthMm <= 0.0)) ? sectionProfile_2.WidthMm : 220.0);
					double num6 = ((sectionProfile_2 != null && !(sectionProfile_2.DepthMm <= 0.0)) ? sectionProfile_2.DepthMm : 220.0);
					double num7 = columnElement.Location.ED3lgIV0hQa(columnElement2.Location);
					double num8 = Math.Max(0.0, Math.Min(columnElement.Location.X + num2 * 0.5, columnElement2.Location.X + num5 * 0.5) - Math.Max(columnElement.Location.X - num2 * 0.5, columnElement2.Location.X - num5 * 0.5));
					double num9 = Math.Max(0.0, Math.Min(columnElement.Location.Y + num3 * 0.5, columnElement2.Location.Y + num6 * 0.5) - Math.Max(columnElement.Location.Y - num3 * 0.5, columnElement2.Location.Y - num6 * 0.5));
					if (!(num7 > 150.0) || (!(num8 < 60.0) && num9 >= 60.0 && num8 * num9 >= 0.2 * Math.Min(num2 * num3, num5 * num6)))
					{
						icollection_0.Add(Warning("COLUMN_OVERLAP", "Hai cot bi overlap vi tri voi nhau tren cung mot tang.", columnElement2.Id, columnElement2.LevelId));
					}
				}
			}
		}
	}

	private static string gTalO1mNsD1(StructuralElement structuralElement_0)
	{
		string value;
		if (structuralElement_0 is ColumnElement columnElement)
		{
			value = QpYlOkLPsQp(columnElement.Location);
		}
		else if (structuralElement_0 is FoundationElement qUqIEFlaWSHBMmuC8lt3)
		{
			value = QpYlOkLPsQp(qUqIEFlaWSHBMmuC8lt3.Location);
		}
		else if (structuralElement_0 is BeamElement beamElement)
		{
			if (beamElement.IsArc && beamElement.Arc.HasValue)
			{
				value = $"{QpYlOkLPsQp(beamElement.Arc.Value.Start)};{QpYlOkLPsQp(beamElement.Arc.Value.Mid)};{QpYlOkLPsQp(beamElement.Arc.Value.End)}";
			}
			else
			{
				value = ((string.CompareOrdinal(QpYlOkLPsQp(beamElement.CenterLine.Start), QpYlOkLPsQp(beamElement.CenterLine.End)) <= 0) ? (QpYlOkLPsQp(beamElement.CenterLine.Start) + ";" + QpYlOkLPsQp(beamElement.CenterLine.End)) : (QpYlOkLPsQp(beamElement.CenterLine.End) + ";" + QpYlOkLPsQp(beamElement.CenterLine.Start)));
			}
		}
		else if (structuralElement_0 is WallElement { CenterLine: var centerLine } wallElement)
		{
			value = ((string.CompareOrdinal(QpYlOkLPsQp(centerLine.Start), QpYlOkLPsQp(wallElement.CenterLine.End)) > 0) ? (QpYlOkLPsQp(wallElement.CenterLine.End) + ";" + QpYlOkLPsQp(wallElement.CenterLine.Start)) : (QpYlOkLPsQp(wallElement.CenterLine.Start) + ";" + QpYlOkLPsQp(wallElement.CenterLine.End)));
		}
		else if (structuralElement_0 is SlabElement slabElement)
		{
			value = string.Join(";", slabElement.Boundary.Vertices.Select((DraftPoint draftPoint_0) => Math.Round(draftPoint_0.X, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(draftPoint_0.Y, 1).ToString(CultureInfo.InvariantCulture)));
		}
		else
		{
			value = ((structuralElement_0 is SlabOpeningElement slabOpeningElement) ? string.Join(";", slabOpeningElement.Boundary.Vertices.Select((DraftPoint draftPoint_0) => Math.Round(draftPoint_0.X, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(draftPoint_0.Y, 1).ToString(CultureInfo.InvariantCulture))) : structuralElement_0.Id.ToString());
		}
		return $"{structuralElement_0.LevelId}|{structuralElement_0.Category}|{value}";
	}

	private static void v61lO7NFqJW(DraftDocument draftDocument_0, ICollection<DraftValidationMessage> icollection_0)
	{
		if (draftDocument_0.Levels.Count != 0)
		{
			foreach (IGrouping<string, DraftLevel> item in draftDocument_0.Levels.GroupBy((DraftLevel level) => level.Name, StringComparer.OrdinalIgnoreCase))
			{
				if (item.Count() > 1)
				{
					icollection_0.Add(Error("LEVEL_NAME_DUPLICATE", "Ten level '" + item.Key + "' bi trung."));
				}
			}
			List<DraftLevel> list = draftDocument_0.Levels.OrderBy((DraftLevel level) => level.ElevationMm).ToList();
			for (int num = 1; num < list.Count; num++)
			{
				if (!(Math.Abs(list[num].ElevationMm - list[num - 1].ElevationMm) > 1.0))
				{
					icollection_0.Add(Error("LEVEL_ELEVATION_DUPLICATE", $"Level '{list[num - 1].Name}' va '{list[num].Name}' co cao do trung nhau."));
				}
			}
		}
		else
		{
			icollection_0.Add(Error("LEVEL_REQUIRED", "Project phai co it nhat mot level."));
		}
	}

	private static void lkTlOOve1OL(DraftDocument draftDocument_0, ICollection<DraftValidationMessage> icollection_0)
	{
		foreach (IGrouping<string, DraftGrid> item in draftDocument_0.Grids.GroupBy((DraftGrid grid) => grid.Name, StringComparer.OrdinalIgnoreCase))
		{
			if (item.Count() > 1)
			{
				icollection_0.Add(Error("GRID_NAME_DUPLICATE", "Ten grid '" + item.Key + "' bi trung."));
			}
		}
		foreach (GridAxis L5nJrW1fcB5 in Enum.GetValues(typeof(GridAxis)))
		{
			List<DraftGrid> list = (from grid in draftDocument_0.Grids
				where grid.Axis == L5nJrW1fcB5
				orderby grid.PositionMm
				select grid).ToList();
			for (int num = 1; num < list.Count; num++)
			{
				if (GeometryTolerance.Ht7lg0XntfD(list[num].PositionMm, list[num - 1].PositionMm))
				{
					icollection_0.Add(Error("GRID_POSITION_DUPLICATE", $"Grid '{list[num - 1].Name}' va '{list[num].Name}' trung vi tri.", list[num].Id));
				}
			}
		}
	}

	private static void wyAlOq8diKZ(DraftDocument draftDocument_0, ICollection<DraftValidationMessage> icollection_0)
	{
		DraftBoundary siteBoundary = draftDocument_0.SiteBoundary;
		if (siteBoundary != null)
		{
			if (!(siteBoundary.Polygon.AreaSquareMm > 1.0))
			{
				icollection_0.Add(Error("BOUNDARY_AREA_INVALID", "Ranh dat co dien tich bang khong.", siteBoundary.Id));
			}
			if (siteBoundary.Polygon.CoWlaUhVXPP())
			{
				icollection_0.Add(Error("BOUNDARY_SELF_INTERSECTION", "Ranh dat tu cat.", siteBoundary.Id));
			}
		}
	}

	private static void zOllOgok3YC(DraftDocument draftDocument_0, ICollection<DraftValidationMessage> icollection_0)
	{
		foreach (IGrouping<string, SectionProfile> item in draftDocument_0.Sections.GroupBy((SectionProfile section) => section.Name, StringComparer.OrdinalIgnoreCase))
		{
			if (item.Count() > 1)
			{
				icollection_0.Add(Warning("SECTION_NAME_DUPLICATE", "Ten tiet dien '" + item.Key + "' bi trung."));
			}
		}
		HashSet<DraftSectionId> hashSet = new HashSet<DraftSectionId>(from e in draftDocument_0.Elements
			where e.SectionProfileId.HasValue
			select e.SectionProfileId.Value);
		foreach (SectionProfile section in draftDocument_0.Sections)
		{
			if (!((section.Usage != SectionProfileUsage.Slab && section.Shape != SectionShape.Layered) ? ((section.Usage == SectionProfileUsage.Wall) ? (!(section.WidthMm <= 0.0) || section.ThicknessMm > 0.0) : (!(section.WidthMm <= 0.0) && section.DepthMm > 0.0)) : (!(section.ThicknessMm <= 0.0) || (!(section.WidthMm <= 0.0) && section.DepthMm > 0.0))))
			{
				if (!hashSet.Contains(section.Id))
				{
					icollection_0.Add(Warning("SECTION_DIMENSION_UNUSED_INVALID", "Tiet dien chua su dung '" + section.Name + "' co kich thuoc bang 0."));
					continue;
				}
				icollection_0.Add(Error("SECTION_DIMENSION_INVALID", $"Tiet dien '{section.Name}' ({section.Usage}) co kich thuoc bang 0 khong hop le."));
			}
		}
	}

	private static void UMLlOaermRH(DraftDocument draftDocument_0, ICollection<DraftValidationMessage> icollection_0)
	{
		foreach (StructuralElement element in draftDocument_0.Elements)
		{
			if (!draftDocument_0.CJqlgHN2OXp(element.LevelId, out var _))
			{
				icollection_0.Add(Error("ELEMENT_LEVEL_MISSING", "Cau kien tham chieu level khong ton tai.", element.Id, element.LevelId));
			}
			eu0lOKvaysL(draftDocument_0, element, icollection_0);
			if (element is BeamElement beamElement)
			{
				if (!beamElement.IsArc || !beamElement.Arc.HasValue)
				{
					QYdlOEgPHY2(beamElement.CenterLine, beamElement.Id, beamElement.LevelId, "Dam", icollection_0);
				}
				else if (beamElement.Arc.Value.Start.hGHlgybdGhL(beamElement.Arc.Value.End) || beamElement.Arc.Value.Start.hGHlgybdGhL(beamElement.Arc.Value.Mid))
				{
					icollection_0.Add(Error("BEAM_LENGTH_TOO_SHORT", "Dam cong co do dai qua ngan.", beamElement.Id, beamElement.LevelId));
				}
			}
			else if (element is WallElement wallElement)
			{
				QYdlOEgPHY2(wallElement.CenterLine, wallElement.Id, wallElement.LevelId, "Vach", icollection_0);
				if (wallElement.UnconnectedHeightMm <= 0.0)
				{
					icollection_0.Add(Error("WALL_HEIGHT_INVALID", "Chieu cao vach phai lon hon 0.", wallElement.Id, wallElement.LevelId));
				}
			}
			else if (element is SlabElement slabElement)
			{
				FATlO4gIEYF(slabElement.Boundary, slabElement.Id, slabElement.LevelId, "San", icollection_0);
			}
			else if (element is SlabOpeningElement slabOpeningElement)
			{
				FATlO4gIEYF(slabOpeningElement.Boundary, slabOpeningElement.Id, slabOpeningElement.LevelId, "Lo mo", icollection_0);
				eArlOoxLCQH(draftDocument_0, slabOpeningElement, icollection_0);
			}
		}
	}

	private static void eu0lOKvaysL(DraftDocument draftDocument_0, StructuralElement structuralElement_0, ICollection<DraftValidationMessage> icollection_0)
	{
		if (structuralElement_0.Category != StructuralElementCategory.Opening)
		{
			string value = ((!draftDocument_0.CJqlgHN2OXp(structuralElement_0.LevelId, out var a1pAeylq2gKgmJQGorCV_)) ? "chua gan level" : a1pAeylq2gKgmJQGorCV_.Name);
			if (!structuralElement_0.SectionProfileId.HasValue || !draftDocument_0.CKklgLXWDhO(structuralElement_0.SectionProfileId.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
			{
				icollection_0.Add(Error("ELEMENT_SECTION_MISSING", $"Cau kien {structuralElement_0.Category} tai tang {value} chua duoc gan tiet dien.", structuralElement_0.Id, structuralElement_0.LevelId));
			}
			else if (!pRHT0GlqVLOP9ZMEH8dQ_.Supports(structuralElement_0.Category))
			{
				icollection_0.Add(Error("ELEMENT_SECTION_USAGE_INVALID", $"Tiet dien '{pRHT0GlqVLOP9ZMEH8dQ_.Name}' khong phu hop cho {structuralElement_0.Category} tai tang {value}.", structuralElement_0.Id, structuralElement_0.LevelId));
			}
		}
	}

	private static void QYdlOEgPHY2(DraftSegment draftSegment_0, DraftEntityId draftEntityId_0, DraftLevelId cg7MEClqRoP1PRRXRqF0_0, string string_0, ICollection<DraftValidationMessage> icollection_0)
	{
		if (draftSegment_0.Length <= 1.0)
		{
			icollection_0.Add(Error("LINEAR_ELEMENT_TOO_SHORT", string_0 + " co do dai bang khong hoac qua ngan.", draftEntityId_0, cg7MEClqRoP1PRRXRqF0_0));
		}
	}

	private static void FATlO4gIEYF(DraftPolygon draftPolygon_0, DraftEntityId draftEntityId_0, DraftLevelId cg7MEClqRoP1PRRXRqF0_0, string string_0, ICollection<DraftValidationMessage> icollection_0)
	{
		if (!(draftPolygon_0.AreaSquareMm > 1.0))
		{
			icollection_0.Add(Error("REGION_AREA_INVALID", string_0 + " co dien tich bang khong.", draftEntityId_0, cg7MEClqRoP1PRRXRqF0_0));
		}
		if (draftPolygon_0.CoWlaUhVXPP())
		{
			icollection_0.Add(Error("REGION_SELF_INTERSECTION", "Bien " + string_0.ToLowerInvariant() + " tu cat.", draftEntityId_0, cg7MEClqRoP1PRRXRqF0_0));
		}
	}

	private static void eArlOoxLCQH(DraftDocument draftDocument_0, SlabOpeningElement slabOpeningElement_0, ICollection<DraftValidationMessage> icollection_0)
	{
		string text = ((!draftDocument_0.CJqlgHN2OXp(slabOpeningElement_0.LevelId, out var a1pAeylq2gKgmJQGorCV_)) ? "chua gan level" : a1pAeylq2gKgmJQGorCV_.Name);
		if (draftDocument_0.boXlgCnG9Rl(slabOpeningElement_0.HostSlabId, out var yt13eglalaLmuXREb6Na_))
		{
			SlabElement GLAJrf7VGOP = yt13eglalaLmuXREb6Na_ as SlabElement;
			if (GLAJrf7VGOP != null)
			{
				if (yt13eglalaLmuXREb6Na_.LevelId != slabOpeningElement_0.LevelId)
				{
					icollection_0.Add(Warning("OPENING_LEVEL_MISMATCH", "Lo mo tai " + text + " va san host khong cung level.", slabOpeningElement_0.Id, slabOpeningElement_0.LevelId));
				}
				if (slabOpeningElement_0.Boundary.Vertices.Any((DraftPoint vertex) => !GLAJrf7VGOP.Boundary.Contains(vertex) && GLAJrf7VGOP.Boundary.W92laLokIW0(vertex) > 50.0))
				{
					icollection_0.Add(Warning("OPENING_OUTSIDE_HOST", "Bien lo mo tai " + text + " vuot ra ngoai san host.", slabOpeningElement_0.Id, slabOpeningElement_0.LevelId));
				}
				return;
			}
		}
		if (draftDocument_0.Elements.OfType<SlabElement>().FirstOrDefault((SlabElement s) => s.LevelId == slabOpeningElement_0.LevelId && slabOpeningElement_0.Boundary.Vertices.All((DraftPoint v) => s.Boundary.Contains(v) || s.Boundary.W92laLokIW0(v) <= 50.0)) == null && draftDocument_0.Elements.OfType<SlabElement>().Any((SlabElement s) => s.LevelId == slabOpeningElement_0.LevelId))
		{
			icollection_0.Add(Warning("OPENING_HOST_MISSING", "Lo mo tai " + text + " chua duoc gan san host (Revit se tu dong cat theo toa do).", slabOpeningElement_0.Id, slabOpeningElement_0.LevelId));
		}
	}

	private static DraftValidationMessage Error(string code, string message, DraftEntityId? entityId = null, DraftLevelId? levelId = null)
	{
		return new DraftValidationMessage(ValidationSeverity.Error, code, message, entityId, levelId);
	}

	private static DraftValidationMessage Warning(string code, string message, DraftEntityId? entityId = null, DraftLevelId? levelId = null)
	{
		return new DraftValidationMessage(ValidationSeverity.Warning, code, message, entityId, levelId);
	}

	[CompilerGenerated]
	internal static string QpYlOkLPsQp(DraftPoint draftPoint_0)
	{
		return Math.Round(draftPoint_0.X, 1).ToString(CultureInfo.InvariantCulture) + "," + Math.Round(draftPoint_0.Y, 1).ToString(CultureInfo.InvariantCulture);
	}

	internal static bool LIr29kQrq3hWhAjBpp4s()
	{
		return Q7htbHQrObITBekar40C == null;
	}
}

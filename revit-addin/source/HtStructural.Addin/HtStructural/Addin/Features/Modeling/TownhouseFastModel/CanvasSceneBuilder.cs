using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Import;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Canvas.Rendering;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CanvasSceneBuilder
{
	private static object QZDRIPQ2ZZGraEBOvI3Z;

	public CanvasScene ltnloq0DW8H(DraftDocument document, DraftLevelId? nullable_0 = null, CanvasVisibilityOptions? canvasVisibilityOptions_0 = null, LinkUnderlayData? linkUnderlayData_0 = null, UnderlayVisibilityOptions? underlayVisibilityOptions_0 = null, CadUnderlayData? cadUnderlayData_0 = null, CadUnderlayOptions? cadUnderlayOptions_0 = null, bool bool_0 = false)
	{
		if (document != null)
		{
			Dictionary<DraftSectionId, SectionProfile> ireadOnlyDictionary_ = document.Sections.ToDictionary((SectionProfile section) => section.Id);
			List<CanvasPrimitive> list = new List<CanvasPrimitive>();
			if (document.SiteBoundary != null)
			{
				DraftPolygon polygon = document.SiteBoundary.Polygon;
				list.Add(new CanvasPrimitive(document.SiteBoundary.Id, CanvasPrimitiveKind.SiteBoundary, polygon.Vertices, DraftBounds.YdjlAfD0uBM(polygon.Vertices)));
			}
			foreach (StructuralElement element in document.Elements)
			{
				if (!nullable_0.HasValue || XAOlog7quDS(document, element, nullable_0.Value))
				{
					list.Add(wiFloKSyI8d(element, ireadOnlyDictionary_));
				}
			}
			if (nullable_0.HasValue && canvasVisibilityOptions_0 != null && canvasVisibilityOptions_0.ShowColumnsBelow)
			{
				if (document.CJqlgHN2OXp(nullable_0.Value, out var HRXJXQhCQBX))
				{
					DraftLevel Sc3JXrgWkDh = (from l in document.Levels
						where l.ElevationMm < HRXJXQhCQBX.ElevationMm
						orderby l.ElevationMm descending
						select l).FirstOrDefault();
					if (Sc3JXrgWkDh != null)
					{
						foreach (ColumnElement tEeJX0yXA9i in from col in document.Elements.OfType<ColumnElement>()
							where col.LevelId == Sc3JXrgWkDh.Id
							select col)
						{
							if (!list.Any((CanvasPrimitive p) => p.Id == tEeJX0yXA9i.Id))
							{
								CanvasPrimitive fRVXxBlohO0Cdyh8Xaw9 = wiFloKSyI8d(tEeJX0yXA9i, ireadOnlyDictionary_);
								string string_ = ((!string.IsNullOrWhiteSpace(fRVXxBlohO0Cdyh8Xaw9.Label)) ? (fRVXxBlohO0Cdyh8Xaw9.Label + " (dưới)") : "Cột (dưới)");
								list.Add(new CanvasPrimitive(tEeJX0yXA9i.Id, CanvasPrimitiveKind.Column, fRVXxBlohO0Cdyh8Xaw9.Points, fRVXxBlohO0Cdyh8Xaw9.Bounds, fRVXxBlohO0Cdyh8Xaw9.DisplayPoints, string_, tEeJX0yXA9i.BaseOffsetMm));
							}
						}
					}
				}
			}
			List<DraftBounds> list2 = new List<DraftBounds>();
			if (list.Count > 0)
			{
				list2.AddRange(list.Select((CanvasPrimitive item) => item.Bounds));
			}
			List<DraftGrid> list3 = document.Grids.Where((DraftGrid g) => g.Axis == GridAxis.X).ToList();
			List<DraftGrid> list4 = document.Grids.Where((DraftGrid g) => g.Axis == GridAxis.Y).ToList();
			double num = ((list3.Count <= 0) ? (-2000.0) : list3.Min((DraftGrid g) => g.PositionMm));
			double num2 = ((list3.Count <= 0) ? 6000.0 : list3.Max((DraftGrid g) => g.PositionMm));
			double num3 = ((list4.Count <= 0) ? (-2000.0) : list4.Min((DraftGrid g) => g.PositionMm));
			double num4 = ((list4.Count <= 0) ? 16000.0 : list4.Max((DraftGrid g) => g.PositionMm));
			if (!(Math.Abs(num - num2) >= 1.0))
			{
				num -= 2000.0;
				num2 += 2000.0;
			}
			if (!(Math.Abs(num3 - num4) >= 1.0))
			{
				num3 -= 2000.0;
				num4 += 2000.0;
			}
			list2.Add(new DraftBounds(num, num3, num2, num4));
			DraftBounds draftBounds = Merge(list2).c1ulA0NWyau(1500.0);
			foreach (DraftGrid grid in document.Grids)
			{
				DraftPoint draftPoint2;
				DraftPoint draftPoint3;
				if (grid.Axis != GridAxis.X)
				{
					draftPoint2 = new DraftPoint(draftBounds.MinX, grid.PositionMm);
					draftPoint3 = new DraftPoint(draftBounds.MaxX, grid.PositionMm);
				}
				else
				{
					draftPoint2 = new DraftPoint(grid.PositionMm, draftBounds.MinY);
					draftPoint3 = new DraftPoint(grid.PositionMm, draftBounds.MaxY);
				}
				list.Add(new CanvasPrimitive(grid.Id, CanvasPrimitiveKind.Grid, new DraftPoint[2] { draftPoint2, draftPoint3 }, DraftBounds.YdjlAfD0uBM(new DraftPoint[2] { draftPoint2, draftPoint3 }), null, grid.Name));
			}
			DraftBounds draftBounds2 = ((list.Count != 0) ? Merge(list.Select((CanvasPrimitive item) => item.Bounds)) : draftBounds);
			DraftBounds? draftBounds3 = QVSloaZp4ei(linkUnderlayData_0);
			if (draftBounds3.HasValue)
			{
				draftBounds2 = Merge(new DraftBounds[2] { draftBounds2, draftBounds3.Value });
			}
			if ((cadUnderlayData_0?.HasContent ?? false) & bool_0)
			{
				draftBounds2 = Merge(new DraftBounds[2]
				{
					draftBounds2,
					new DraftBounds(cadUnderlayData_0.MinX, cadUnderlayData_0.MinY, cadUnderlayData_0.MaxX, cadUnderlayData_0.MaxY)
				});
			}
			return new CanvasScene(list, draftBounds2, linkUnderlayData_0, underlayVisibilityOptions_0, cadUnderlayData_0, cadUnderlayOptions_0);
		}
		throw new ArgumentNullException("document");
	}

	public static bool XAOlog7quDS(DraftDocument draftDocument_0, StructuralElement structuralElement_0, DraftLevelId cg7MEClqRoP1PRRXRqF0_0)
	{
		if (!(structuralElement_0.LevelId == cg7MEClqRoP1PRRXRqF0_0))
		{
			if (!(structuralElement_0 is ColumnElement { TopLevelId: not null } columnElement))
			{
				if (!(structuralElement_0 is SlabOpeningElement { TopLevelId: not null } slabOpeningElement))
				{
					return false;
				}
				if (!draftDocument_0.CJqlgHN2OXp(cg7MEClqRoP1PRRXRqF0_0, out var a1pAeylq2gKgmJQGorCV_))
				{
					return false;
				}
				if (draftDocument_0.CJqlgHN2OXp(slabOpeningElement.LevelId, out var draftLevel_2))
				{
					if (!draftDocument_0.CJqlgHN2OXp(slabOpeningElement.TopLevelId.Value, out var draftLevel_3))
					{
						return false;
					}
					double num = Math.Min(draftLevel_2.ElevationMm + slabOpeningElement.BaseOffsetMm, draftLevel_3.ElevationMm + slabOpeningElement.TopOffsetMm);
					double num2 = Math.Max(draftLevel_2.ElevationMm + slabOpeningElement.BaseOffsetMm, draftLevel_3.ElevationMm + slabOpeningElement.TopOffsetMm);
					if (!(num2 <= num))
					{
						if (!(a1pAeylq2gKgmJQGorCV_.ElevationMm >= num - 1.0))
						{
							return false;
						}
						return a1pAeylq2gKgmJQGorCV_.ElevationMm <= num2 + 1.0;
					}
					return false;
				}
				return false;
			}
			if (draftDocument_0.CJqlgHN2OXp(cg7MEClqRoP1PRRXRqF0_0, out var draftLevel_4))
			{
				if (!draftDocument_0.CJqlgHN2OXp(columnElement.LevelId, out var draftLevel_5))
				{
					return false;
				}
				if (draftDocument_0.CJqlgHN2OXp(columnElement.TopLevelId.Value, out var draftLevel_6))
				{
					double num3 = Math.Min(draftLevel_5.ElevationMm + columnElement.BaseOffsetMm, draftLevel_6.ElevationMm + columnElement.TopOffsetMm);
					double num4 = Math.Max(draftLevel_5.ElevationMm + columnElement.BaseOffsetMm, draftLevel_6.ElevationMm + columnElement.TopOffsetMm);
					if (num4 > num3)
					{
						if (draftLevel_4.ElevationMm < num3 - 1.0)
						{
							return false;
						}
						return draftLevel_4.ElevationMm < num4 - 1.0;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return true;
	}

	private static DraftBounds? QVSloaZp4ei(LinkUnderlayData? linkUnderlayData_0)
	{
		if (linkUnderlayData_0 != null)
		{
			List<DraftPoint> list = new List<DraftPoint>();
			foreach (UnderlayOutline outline in linkUnderlayData_0.Outlines)
			{
				list.AddRange(outline.Points);
			}
			foreach (UnderlayWall wall in linkUnderlayData_0.Walls)
			{
				list.AddRange(wall.Polygon);
				list.Add(wall.CenterLine.Start);
				list.Add(wall.CenterLine.End);
			}
			foreach (UnderlayColumn column in linkUnderlayData_0.Columns)
			{
				list.AddRange(column.Polygon);
			}
			foreach (UnderlayDoor door in linkUnderlayData_0.Doors)
			{
				list.Add(door.Location);
			}
			foreach (UnderlayWindow window in linkUnderlayData_0.Windows)
			{
				list.Add(window.Location);
			}
			foreach (UnderlayStair stair in linkUnderlayData_0.Stairs)
			{
				list.AddRange(stair.Boundary);
			}
			if (list.Count != 0)
			{
				return DraftBounds.YdjlAfD0uBM(list);
			}
			return null;
		}
		return null;
	}

	public static CanvasPrimitive wiFloKSyI8d(object object_1, IReadOnlyDictionary<DraftSectionId, SectionProfile> ireadOnlyDictionary_0)
	{
		if (object_1 is ColumnElement columnElement)
		{
			return x6uloE6GPAV(columnElement.Id, CanvasPrimitiveKind.Column, columnElement.Location, columnElement.RotationDegrees, GetSection(columnElement, ireadOnlyDictionary_0));
		}
		if (object_1 is FoundationElement qUqIEFlaWSHBMmuC8lt3)
		{
			return x6uloE6GPAV(qUqIEFlaWSHBMmuC8lt3.Id, CanvasPrimitiveKind.Foundation, qUqIEFlaWSHBMmuC8lt3.Location, qUqIEFlaWSHBMmuC8lt3.RotationDegrees, GetSection(qUqIEFlaWSHBMmuC8lt3, ireadOnlyDictionary_0));
		}
		if (object_1 is BeamElement beamElement)
		{
			if (!beamElement.IsArc || !beamElement.Arc.HasValue)
			{
				return rANlo4a83AU(beamElement.Id, CanvasPrimitiveKind.Beam, beamElement.CenterLine, beamElement.Alignment, GetSection(beamElement, ireadOnlyDictionary_0));
			}
			SectionProfile section = GetSection(beamElement, ireadOnlyDictionary_0);
			double double_ = section?.WidthMm ?? 200.0;
			IReadOnlyList<DraftPoint> ienumerable_ = beamElement.Arc.Value.dHslgpLvOwG(double_, beamElement.Alignment);
			IReadOnlyList<DraftPoint> points = beamElement.Arc.Value.KkClgdJC6Lt();
			return new CanvasPrimitive(beamElement.Id, CanvasPrimitiveKind.Beam, points, DraftBounds.YdjlAfD0uBM(ienumerable_), ienumerable_, section?.Name);
		}
		if (object_1 is WallElement wallElement)
		{
			return rANlo4a83AU(wallElement.Id, CanvasPrimitiveKind.Wall, wallElement.CenterLine, wallElement.Alignment, GetSection(wallElement, ireadOnlyDictionary_0));
		}
		if (object_1 is SlabElement slabElement)
		{
			SectionProfile section2 = GetSection(slabElement, ireadOnlyDictionary_0);
			double value = ((section2 != null && !(section2.ThicknessMm <= 0.0)) ? section2.ThicknessMm : 100.0);
			string text;
			if (section2 == null || string.IsNullOrWhiteSpace(section2.Name) || section2.Name.StartsWith("@"))
			{
				text = $"S{value:0} (t={value:0})";
			}
			else
			{
				string text2 = section2.Name.Trim();
				text = ((!text2.Contains("t=") && !text2.Contains("t =") && !text2.Contains("h=") && !text2.Contains("h =")) ? $"{text2} (t={value:0})" : text2);
			}
			if (!(Math.Abs(slabElement.BaseOffsetMm) <= 0.01))
			{
				text += $" [{slabElement.BaseOffsetMm:+0;-0}]";
			}
			return new CanvasPrimitive(slabElement.Id, CanvasPrimitiveKind.Slab, slabElement.Boundary.Vertices, DraftBounds.YdjlAfD0uBM(slabElement.Boundary.Vertices), null, text, slabElement.BaseOffsetMm);
		}
		if (object_1 is SlabOpeningElement slabOpeningElement)
		{
			return OVDlooixATk(slabOpeningElement.Id, CanvasPrimitiveKind.Opening, slabOpeningElement.Boundary);
		}
		throw new NotSupportedException("Element type " + object_1.GetType().Name + " chua duoc ho tro tren canvas.");
	}

	private static CanvasPrimitive x6uloE6GPAV(DraftEntityId draftEntityId_0, CanvasPrimitiveKind canvasPrimitiveKind_0, DraftPoint draftPoint_0, double double_0, SectionProfile? section)
	{
		double num = ((section == null || section.WidthMm <= 0.0) ? 300.0 : section.WidthMm);
		double double_1 = ((section == null || section.DepthMm <= 0.0) ? num : section.DepthMm);
		IReadOnlyList<DraftPoint> ienumerable_ = z8FlokOtnBs(draftPoint_0, num, double_1, double_0);
		return new CanvasPrimitive(draftEntityId_0, canvasPrimitiveKind_0, new DraftPoint[1] { draftPoint_0 }, DraftBounds.YdjlAfD0uBM(ienumerable_), ienumerable_, section?.Name);
	}

	private static CanvasPrimitive rANlo4a83AU(DraftEntityId draftEntityId_0, CanvasPrimitiveKind canvasPrimitiveKind_0, DraftSegment draftSegment_0, ElementAlignment elementAlignment_0, SectionProfile? section)
	{
		double double_ = ((section != null && !(section.WidthMm <= 0.0)) ? section.WidthMm : 200.0);
		IReadOnlyList<DraftPoint> ienumerable_ = r1xloAG90rX(draftSegment_0, double_, elementAlignment_0);
		return new CanvasPrimitive(draftEntityId_0, canvasPrimitiveKind_0, new DraftPoint[2] { draftSegment_0.Start, draftSegment_0.End }, DraftBounds.YdjlAfD0uBM(ienumerable_), ienumerable_, section?.Name);
	}

	private static CanvasPrimitive OVDlooixATk(DraftEntityId draftEntityId_0, CanvasPrimitiveKind canvasPrimitiveKind_0, DraftPolygon draftPolygon_0, SectionProfile? section = null)
	{
		return new CanvasPrimitive(draftEntityId_0, canvasPrimitiveKind_0, draftPolygon_0.Vertices, DraftBounds.YdjlAfD0uBM(draftPolygon_0.Vertices), null, section?.Name);
	}

	private static SectionProfile? GetSection(StructuralElement element, IReadOnlyDictionary<DraftSectionId, SectionProfile> sections)
	{
		if (!element.SectionProfileId.HasValue || !sections.TryGetValue(element.SectionProfileId.Value, out SectionProfile value))
		{
			return null;
		}
		return value;
	}

	private static IReadOnlyList<DraftPoint> z8FlokOtnBs(DraftPoint draftPoint_0, double double_0, double double_1, double double_2)
	{
		double num = double_2 * Math.PI / 180.0;
		double BpyJXIJXkn7 = Math.Cos(num);
		double awRJXyhvY7b = Math.Sin(num);
		double num2 = double_0 * 0.5;
		double num3 = double_1 * 0.5;
		return new DraftPoint[4]
		{
			new DraftPoint(0.0 - num2, 0.0 - num3),
			new DraftPoint(num2, 0.0 - num3),
			new DraftPoint(num2, num3),
			new DraftPoint(0.0 - num2, num3)
		}.Select((DraftPoint point) => new DraftPoint(draftPoint_0.X + point.X * BpyJXIJXkn7 - point.Y * awRJXyhvY7b, draftPoint_0.Y + point.X * awRJXyhvY7b + point.Y * BpyJXIJXkn7)).ToList();
	}

	private static IReadOnlyList<DraftPoint> r1xloAG90rX(DraftSegment draftSegment_0, double double_0, ElementAlignment elementAlignment_0)
	{
		DraftVector2 draftVector2 = draftSegment_0.Direction.Mt9lgurumdG();
		DraftVector2 vector = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X);
		double factor = (0.0 - double_0) * 0.5;
		double factor2 = double_0 * 0.5;
		switch (elementAlignment_0)
		{
		case ElementAlignment.LeftFace:
		case ElementAlignment.TopFace:
			factor = 0.0;
			factor2 = double_0;
			break;
		case ElementAlignment.RightFace:
		case ElementAlignment.BottomFace:
			factor = 0.0 - double_0;
			factor2 = 0.0;
			break;
		}
		return new DraftPoint[4]
		{
			draftSegment_0.Start + Scale(vector, factor),
			draftSegment_0.End + Scale(vector, factor),
			draftSegment_0.End + Scale(vector, factor2),
			draftSegment_0.Start + Scale(vector, factor2)
		};
	}

	private static DraftVector2 Scale(DraftVector2 vector, double factor)
	{
		return new DraftVector2(vector.X * factor, vector.Y * factor);
	}

	private static DraftBounds Merge(IEnumerable<DraftBounds> bounds)
	{
		List<DraftBounds> source = bounds.ToList();
		return new DraftBounds(source.Min((DraftBounds item) => item.MinX), source.Min((DraftBounds item) => item.MinY), source.Max((DraftBounds item) => item.MaxX), source.Max((DraftBounds item) => item.MaxY));
	}

	internal static bool sweBR0Q2PG8UJoZaArIY()
	{
		return QZDRIPQ2ZZGraEBOvI3Z == null;
	}
}

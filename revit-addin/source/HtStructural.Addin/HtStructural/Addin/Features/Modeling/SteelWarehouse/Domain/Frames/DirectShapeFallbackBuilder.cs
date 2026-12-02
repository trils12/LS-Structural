using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

using Parameter = Autodesk.Revit.DB.Parameter;

internal sealed class DirectShapeFallbackBuilder
{
	private readonly Document wrbMfdj0KLX;

	internal static object bhBrH0Q1cp5mLpBviBoo;

	public DirectShapeFallbackBuilder(Document document_1)
	{
		wrbMfdj0KLX = document_1 ?? throw new ArgumentNullException("document");
	}

	public DirectShapeFallbackResult Create(string mark, FrameMemberRole role, WeldedSectionDefinition section, FramePoint3 start, FramePoint3 end, SectionAnchor anchor, double rotationDegrees, bool mirrorSection, ElementId materialId)
	{
		if (!wrbMfdj0KLX.IsModifiable)
		{
			throw new InvalidOperationException("DirectShape fallback phai chay trong Transaction cua caller.");
		}
		if (section == null)
		{
			throw new ArgumentNullException("section");
		}
		MemberPlacementFrame memberPlacementFrame2 = MemberPlacementHelper.Create(start, end, anchor, section.Start.DepthMm, section.End.DepthMm, rotationDegrees, mirrorSection);
		BuiltInCategory builtInCategory = ((role != FrameMemberRole.Column && role != FrameMemberRole.MezzanineColumn) ? BuiltInCategory.OST_StructuralFraming : BuiltInCategory.OST_StructuralColumns);
		using CurveLoop item = BfCMfFnBRAL(memberPlacementFrame2.StartCenter, memberPlacementFrame2.WidthAxis, memberPlacementFrame2.DepthAxis, section.Start, section);
		using CurveLoop item2 = BfCMfFnBRAL(memberPlacementFrame2.EndCenter, memberPlacementFrame2.WidthAxis, memberPlacementFrame2.DepthAxis, section.End, section);
		using Solid solid = GeometryCreationUtilities.CreateLoftGeometry(new List<CurveLoop> { item, item2 }, new SolidOptions(materialId ?? ElementId.InvalidElementId, ElementId.InvalidElementId));
		DirectShape directShape = DirectShape.CreateElement(wrbMfdj0KLX, ElementIdCompat.KSInAEUoaV8((int)builtInCategory));
		directShape.ApplicationId = "HtStructural.SteelWarehouse";
		directShape.ApplicationDataId = mark;
		directShape.SetShape(new GeometryObject[1] { solid });
		Parameter parameter = ((Element)directShape).get_Parameter(BuiltInParameter.DOOR_NUMBER);
		if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.String)
		{
			parameter.Set(mark);
		}
		string string_ = "Da dung DirectShape fallback cho " + mark + ". Element nay khong thay the native Structural Family cho tag, schedule va steel connection.";
		return new DirectShapeFallbackResult(directShape, string_);
	}

	private static CurveLoop BfCMfFnBRAL(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, SectionEndDimensions sectionEndDimensions_0, WeldedSectionDefinition weldedSectionDefinition_0)
	{
		double num = QPuMfYuOWWa(sectionEndDimensions_0.TopFlangeWidthMm * 0.5);
		double num2 = QPuMfYuOWWa(sectionEndDimensions_0.BottomFlangeWidthMm * 0.5);
		double num3 = QPuMfYuOWWa(weldedSectionDefinition_0.WebThicknessMm * 0.5);
		double num4 = QPuMfYuOWWa(sectionEndDimensions_0.DepthMm * 0.5);
		double depth = num4 - QPuMfYuOWWa(weldedSectionDefinition_0.TopFlangeThicknessMm);
		double depth2 = 0.0 - num4 + QPuMfYuOWWa(weldedSectionDefinition_0.BottomFlangeThicknessMm);
		IList<XYZ> list = new List<XYZ>
		{
			Point(xyz_0, xyz_1, xyz_2, 0.0 - num, num4),
			Point(xyz_0, xyz_1, xyz_2, num, num4),
			Point(xyz_0, xyz_1, xyz_2, num, depth),
			Point(xyz_0, xyz_1, xyz_2, num3, depth),
			Point(xyz_0, xyz_1, xyz_2, num3, depth2),
			Point(xyz_0, xyz_1, xyz_2, num2, depth2),
			Point(xyz_0, xyz_1, xyz_2, num2, 0.0 - num4),
			Point(xyz_0, xyz_1, xyz_2, 0.0 - num2, 0.0 - num4),
			Point(xyz_0, xyz_1, xyz_2, 0.0 - num2, depth2),
			Point(xyz_0, xyz_1, xyz_2, 0.0 - num3, depth2),
			Point(xyz_0, xyz_1, xyz_2, 0.0 - num3, depth),
			Point(xyz_0, xyz_1, xyz_2, 0.0 - num, depth)
		};
		CurveLoop curveLoop = new CurveLoop();
		for (int i = 0; i < list.Count; i++)
		{
			curveLoop.Append(Line.CreateBound(list[i], list[(i + 1) % list.Count]));
		}
		return curveLoop;
	}

	private static XYZ Point(XYZ center, XYZ widthAxis, XYZ depthAxis, double width, double depth)
	{
		return center + widthAxis * width + depthAxis * depth;
	}

	private static double QPuMfYuOWWa(double double_0)
	{
		return UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	internal static bool HE0tsFQ1T2GTYTDFDhpK()
	{
		return bhBrH0Q1cp5mLpBviBoo == null;
	}
}

using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal sealed class StairSketchDetailLineCreator
{
	private readonly Document D4ycYwe91dI;

	internal static object VMnifbrLsDmgbUK4q5Ux;

	public StairSketchDetailLineCreator(Document document_1)
	{
		D4ycYwe91dI = document_1 ?? throw new ArgumentNullException("document");
	}

	public StairSketchResult Create(ViewPlan view, StairLayout layout, XYZ placementPoint)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		if (layout == null)
		{
			throw new ArgumentNullException("layout");
		}
		if (placementPoint != null)
		{
			NativeStairGeometry nativeStairGeometry = NativeStairGeometryBuilder.Pl4cYNrh12y(layout);
			StairSketchData stairSketchData = ((nativeStairGeometry.Runs.Count <= 0) ? null : nativeStairGeometry.Runs[0].Sketch);
			if (stairSketchData != null)
			{
				using (Transaction transaction = new Transaction(D4ycYwe91dI, "HT Structural - Ve sketch thang bang Detail Line"))
				{
					transaction.Start();
					GraphicsStyle graphicsStyle_ = jAdcYhXOuxW("HT_Stair_Boundary", new Color(0, 170, 200), 5);
					GraphicsStyle graphicsStyle_2 = jAdcYhXOuxW("HT_Stair_Riser", new Color(byte.MaxValue, 155, 0), 3);
					GraphicsStyle graphicsStyle_3 = jAdcYhXOuxW("HT_Stair_Path", new Color(160, 90, 220), 4);
					int boundaryCount = DlxcYv0BG2n(view, layout, placementPoint, stairSketchData.Boundaries, graphicsStyle_);
					int riserCount = DlxcYv0BG2n(view, layout, placementPoint, stairSketchData.Risers, graphicsStyle_2);
					int pathCount = DlxcYv0BG2n(view, layout, placementPoint, stairSketchData.Paths, graphicsStyle_3);
					transaction.Commit();
					return new StairSketchResult
					{
						BoundaryCount = boundaryCount,
						RiserCount = riserCount,
						PathCount = pathCount
					};
				}
			}
			throw new InvalidOperationException("Mẫu hiện tại không có sketch native để vẽ Detail Line kiểm tra.");
		}
		throw new ArgumentNullException("placementPoint");
	}

	private int DlxcYv0BG2n(ViewPlan viewPlan_0, StairLayout stairLayout_0, XYZ xyz_0, IEnumerable<StairSketchCurve> ienumerable_0, GraphicsStyle graphicsStyle_0)
	{
		int num = 0;
		foreach (StairSketchCurve item in ienumerable_0)
		{
			Curve geometryCurve = y0ucYBxUrpJ(stairLayout_0, item, xyz_0);
			DetailCurve detailCurve = D4ycYwe91dI.Create.NewDetailCurve(viewPlan_0, geometryCurve);
			if (detailCurve != null)
			{
				if (graphicsStyle_0 != null)
				{
					detailCurve.LineStyle = graphicsStyle_0;
				}
				num++;
				continue;
			}
			throw new InvalidOperationException("Revit không tạo được một Detail Line của sketch thang.");
		}
		return num;
	}

	private static Curve y0ucYBxUrpJ(StairLayout stairLayout_0, StairSketchCurve stairSketchCurve_0, XYZ xyz_0)
	{
		XYZ xYZ = oH5cYG11Tnf(stairLayout_0, stairSketchCurve_0.Start, xyz_0);
		XYZ xYZ2 = oH5cYG11Tnf(stairLayout_0, stairSketchCurve_0.End, xyz_0);
		if (stairSketchCurve_0.IsArc)
		{
			if (stairSketchCurve_0.ArcPoint != null)
			{
				return Arc.Create(xYZ, xYZ2, oH5cYG11Tnf(stairLayout_0, stairSketchCurve_0.ArcPoint, xyz_0));
			}
			throw new InvalidOperationException("Cung sketch thang thiếu điểm giữa.");
		}
		return Line.CreateBound(xYZ, xYZ2);
	}

	private static XYZ oH5cYG11Tnf(StairLayout stairLayout_0, StairPlanPoint stairPlanPoint_0, XYZ xyz_0)
	{
		XYZ point = new XYZ(UnitUtils.ConvertToInternalUnits(stairPlanPoint_0.X, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(stairPlanPoint_0.Y, UnitTypeId.Millimeters), 0.0);
		XYZ xYZ = StairFamilyBuilder.qXscEYrdIQA(stairLayout_0).OfPoint(point);
		return new XYZ(xyz_0.X + xYZ.X, xyz_0.Y + xYZ.Y, xyz_0.Z);
	}

	private GraphicsStyle jAdcYhXOuxW(string string_0, Color color_0, int int_0)
	{
		Category category = D4ycYwe91dI.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		foreach (Category subCategory in category.SubCategories)
		{
			if (string.Equals(subCategory.Name, string_0, StringComparison.Ordinal))
			{
				return subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
			}
		}
		Category category3 = D4ycYwe91dI.Settings.Categories.NewSubcategory(category, string_0);
		category3.LineColor = color_0;
		category3.SetLineWeight(int_0, GraphicsStyleType.Projection);
		return category3.GetGraphicsStyle(GraphicsStyleType.Projection);
	}

	internal static bool sxca7LrLHYtoE53OUm1I()
	{
		return VMnifbrLsDmgbUK4q5Ux == null;
	}
}

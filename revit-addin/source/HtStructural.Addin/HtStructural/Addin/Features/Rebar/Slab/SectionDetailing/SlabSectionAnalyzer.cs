using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Slab.SectionDetailing;

public class SlabSectionAnalyzer
{
	private readonly Document D0hiK8b7sdW;

	private readonly object vJtiK5vOQDX;

	private static object PleVDtQLObqtn1wIYhmQ;

	public SlabSectionAnalyzer(Document document_1, ViewSection viewSection_0)
	{
		D0hiK8b7sdW = document_1;
		vJtiK5vOQDX = viewSection_0;
	}

	public double oW0iKfxnDC9(XYZ xyz_0)
	{
		return (xyz_0 - ((View)vJtiK5vOQDX).Origin).DotProduct(((View)vJtiK5vOQDX).RightDirection);
	}

	public double EXCiKIXlZcw(XYZ xyz_0)
	{
		return (xyz_0 - ((View)vJtiK5vOQDX).Origin).DotProduct(((View)vJtiK5vOQDX).UpDirection);
	}

	public XYZ tCRiKyttpUl(double double_0, double double_1)
	{
		return ((View)vJtiK5vOQDX).Origin + ((View)vJtiK5vOQDX).RightDirection * double_0 + ((View)vJtiK5vOQDX).UpDirection * double_1;
	}

	public List<SlabSectionSupport> dZpiKS61gDr()
	{
		List<SlabSectionSupport> list = new List<SlabSectionSupport>();
		try
		{
			foreach (FamilyInstance item2 in new FilteredElementCollector(D0hiK8b7sdW, ((Element)vJtiK5vOQDX).Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().Cast<FamilyInstance>()
				.ToList())
			{
				if (!(item2.Location is LocationCurve locationCurve))
				{
					continue;
				}
				XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
				if (!(Math.Abs((locationCurve.Curve.GetEndPoint(1) - endPoint).Normalize().DotProduct(((View)vJtiK5vOQDX).RightDirection)) > 0.5))
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item2).get_BoundingBox((View)vJtiK5vOQDX);
					if (boundingBoxXYZ != null)
					{
						double val = oW0iKfxnDC9(boundingBoxXYZ.Min);
						double val2 = oW0iKfxnDC9(boundingBoxXYZ.Max);
						double val3 = EXCiKIXlZcw(boundingBoxXYZ.Min);
						double val4 = EXCiKIXlZcw(boundingBoxXYZ.Max);
						SlabSectionSupport item = new SlabSectionSupport
						{
							ElementId = item2.Id,
							MinU = Math.Min(val, val2),
							MaxU = Math.Max(val, val2),
							TopV = Math.Max(val3, val4),
							BottomV = Math.Min(val3, val4)
						};
						list.Add(item);
					}
				}
			}
			list = list.OrderBy((SlabSectionSupport s) => s.CenterU).ToList();
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[Analyzer] Loi khi detect goi do: " + ex.Message);
		}
		return list;
	}

	public List<SlabSectionGridRef> M0NiKW4GiFb()
	{
		List<SlabSectionGridRef> list = new List<SlabSectionGridRef>();
		try
		{
			foreach (Grid item in new FilteredElementCollector(D0hiK8b7sdW, ((Element)vJtiK5vOQDX).Id).OfCategory(BuiltInCategory.OST_Grids).WhereElementIsNotElementType().Cast<Grid>()
				.ToList())
			{
				IList<Curve> curvesInView = item.GetCurvesInView(DatumExtentType.ViewSpecific, (View)vJtiK5vOQDX);
				if (curvesInView == null || curvesInView.Count == 0)
				{
					curvesInView = item.GetCurvesInView(DatumExtentType.Model, (View)vJtiK5vOQDX);
				}
				if (curvesInView != null && curvesInView.Count != 0)
				{
					XYZ endPoint = curvesInView[0].GetEndPoint(0);
					double u = oW0iKfxnDC9(endPoint);
					list.Add(new SlabSectionGridRef
					{
						Name = item.Name,
						U = u,
						Reference = new Reference(item)
					});
				}
			}
			list = list.OrderBy((SlabSectionGridRef g) => g.U).ToList();
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[Analyzer] Loi khi lay luoi truc: " + ex.Message);
		}
		return list;
	}

	internal static bool Yje8mfQLq2o0rZRpUC1Y()
	{
		return PleVDtQLObqtn1wIYhmQ == null;
	}
}

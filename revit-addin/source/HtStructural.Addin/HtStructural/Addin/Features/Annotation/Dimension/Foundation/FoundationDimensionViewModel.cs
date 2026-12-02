using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.ViewModels;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.Features.Annotation.Dimension.Beam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Annotation.Dimension.Foundation;

using Dimension = Autodesk.Revit.DB.Dimension;

public class FoundationDimensionViewModel : ObservableObject
{
	public class OLmaCnZC2oGIaGnmix2L : ISelectionFilter
	{
		internal static object kvLSHoXNDxfw8VILPjyd;

		public bool AllowElement(Element element_0)
		{
			return scyHe3ucGRc(element_0);
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool WVWnbeXNbZB4Qj735A6a()
		{
			return kvLSHoXNDxfw8VILPjyd == null;
		}
	}

	private readonly UIDocument FowHeWHqAap;

	private readonly Document fE8He8P2ZLM;

	private readonly object DBcHe5aYxOd;

	[CompilerGenerated]
	private List<Element> tffHeuVSjWV = new List<Element>();

	[CompilerGenerated]
	private List<PileCurveItem> hJ1He1FWxN5 = new List<PileCurveItem>();

	[CompilerGenerated]
	private List<PileCapGroup> BvnHe768D22 = new List<PileCapGroup>();

	[CompilerGenerated]
	private List<Grid> qwDHeORbR6c = new List<Grid>();

	[CompilerGenerated]
	private List<DimensionTypeItem> mORHeqtUTsk;

	[CompilerGenerated]
	private DimensionTypeItem IoOHegjP0u1;

	private ViewTemplateItem GTNHeapqnFw;

	[CompilerGenerated]
	private BeamRelayCommand PmSHeKj01Yu;

	[CompilerGenerated]
	private BeamRelayCommand PElHeE3I7Xw;

	[CompilerGenerated]
	private BeamRelayCommand RUYHe43Gb8u;

	[CompilerGenerated]
	private double wPnHeopOXla = 800.0.UkxndTOb2wG();

	[CompilerGenerated]
	private bool jqhHekpFlC9 = true;

	[CompilerGenerated]
	private bool xguHeAOgC0j;

	[CompilerGenerated]
	private bool fjYHeF1i0td = true;

	[CompilerGenerated]
	private bool vb2HeYunJar;

	[CompilerGenerated]
	private List<ViewTemplateItem> Vx4HedKy0hc = new List<ViewTemplateItem>();

	private static object tKHViqwxgtrEj6FRktcr;

	public List<Element> listDaiCoc
	{
		[CompilerGenerated]
		get
		{
			return tffHeuVSjWV;
		}
		[CompilerGenerated]
		set
		{
			tffHeuVSjWV = value;
		}
	}

	public List<PileCurveItem> listCoc
	{
		[CompilerGenerated]
		get
		{
			return hJ1He1FWxN5;
		}
		[CompilerGenerated]
		set
		{
			hJ1He1FWxN5 = value;
		}
	}

	public List<PileCapGroup> GroupCocMongs
	{
		[CompilerGenerated]
		get
		{
			return BvnHe768D22;
		}
		[CompilerGenerated]
		set
		{
			BvnHe768D22 = value;
		}
	}

	public List<Grid> listGrid
	{
		[CompilerGenerated]
		get
		{
			return qwDHeORbR6c;
		}
		[CompilerGenerated]
		set
		{
			qwDHeORbR6c = value;
		}
	}

	public List<DimensionTypeItem> listDimType
	{
		[CompilerGenerated]
		get
		{
			return mORHeqtUTsk;
		}
		[CompilerGenerated]
		set
		{
			mORHeqtUTsk = value;
		}
	}

	public DimensionTypeItem SelecDimensionType
	{
		[CompilerGenerated]
		get
		{
			return IoOHegjP0u1;
		}
		[CompilerGenerated]
		set
		{
			IoOHegjP0u1 = value;
		}
	}

	public ViewTemplateItem selectViewTemplate
	{
		get
		{
			return GTNHeapqnFw;
		}
		set
		{
			GTNHeapqnFw = value;
			OnPropertyChanged("selectViewTemplate");
		}
	}

	public BeamRelayCommand AllFoudation
	{
		[CompilerGenerated]
		get
		{
			return PmSHeKj01Yu;
		}
		[CompilerGenerated]
		set
		{
			PmSHeKj01Yu = value;
		}
	}

	public BeamRelayCommand SelectFoudationSlab
	{
		[CompilerGenerated]
		get
		{
			return PElHeE3I7Xw;
		}
		[CompilerGenerated]
		set
		{
			PElHeE3I7Xw = value;
		}
	}

	public BeamRelayCommand SelectPileRow
	{
		[CompilerGenerated]
		get
		{
			return RUYHe43Gb8u;
		}
		[CompilerGenerated]
		set
		{
			RUYHe43Gb8u = value;
		}
	}

	public double Offset
	{
		[CompilerGenerated]
		get
		{
			return wPnHeopOXla;
		}
		[CompilerGenerated]
		set
		{
			wPnHeopOXla = value;
		}
	}

	public bool Top
	{
		[CompilerGenerated]
		get
		{
			return jqhHekpFlC9;
		}
		[CompilerGenerated]
		set
		{
			jqhHekpFlC9 = value;
		}
	}

	public bool Bot
	{
		[CompilerGenerated]
		get
		{
			return xguHeAOgC0j;
		}
		[CompilerGenerated]
		set
		{
			xguHeAOgC0j = value;
		}
	}

	public bool Left
	{
		[CompilerGenerated]
		get
		{
			return fjYHeF1i0td;
		}
		[CompilerGenerated]
		set
		{
			fjYHeF1i0td = value;
		}
	}

	public bool Right
	{
		[CompilerGenerated]
		get
		{
			return vb2HeYunJar;
		}
		[CompilerGenerated]
		set
		{
			vb2HeYunJar = value;
		}
	}

	public List<ViewTemplateItem> ViewTemplates
	{
		[CompilerGenerated]
		get
		{
			return Vx4HedKy0hc;
		}
		[CompilerGenerated]
		set
		{
			Vx4HedKy0hc = value;
		}
	}

	public FoundationDimensionViewModel(UIDocument uidocument_1, Document document_1)
	{
		FowHeWHqAap = uidocument_1;
		fE8He8P2ZLM = document_1;
		DBcHe5aYxOd = document_1.ActiveView;
		HFvHecRgfvU();
		PXrHefam1ZN();
		AllFoudation = new BeamRelayCommand(QIEHeQNplis);
		SelectFoudationSlab = new BeamRelayCommand(fxiHeroflA6);
		SelectPileRow = new BeamRelayCommand(QyGHeXTGABX);
	}

	private void HFvHecRgfvU()
	{
		listDimType = (from DimensionType x in new FilteredElementCollector(fE8He8P2ZLM).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear || x.StyleType == DimensionStyleType.LinearFixed
			select new DimensionTypeItem(x)).eJknA5rUl9i((DimensionTypeItem x) => x.Dim.Name).ToList();
		listDimType.Insert(0, new DimensionTypeItem(null));
		listGrid = mvZHeTmnWot();
		ViewTemplates = (from ViewPlan x in new FilteredElementCollector(fE8He8P2ZLM).OfClass(typeof(ViewPlan))
			where x.IsTemplate
			orderby x.Name
			select new ViewTemplateItem(x)).ToList();
		ViewTemplates.Insert(0, new ViewTemplateItem(null));
		SelecDimensionType = listDimType.FirstOrDefault();
		selectViewTemplate = ViewTemplates.FirstOrDefault();
	}

	private List<Grid> mvZHeTmnWot()
	{
		List<Grid> list = (from g in new FilteredElementCollector(fE8He8P2ZLM, ((Element)DBcHe5aYxOd).Id).OfCategory(BuiltInCategory.OST_Grids).WhereElementIsNotElementType().OfType<Grid>()
			where !g.IsCurved && g.Curve is Line
			select g).ToList();
		if (list.Count == 0)
		{
			list = (from g in new FilteredElementCollector(fE8He8P2ZLM).OfCategory(BuiltInCategory.OST_Grids).WhereElementIsNotElementType().OfType<Grid>()
				where !g.IsCurved && g.Curve is Line
				select g).ToList();
		}
		return list;
	}

	internal static bool scyHe3ucGRc(object object_3)
	{
		if (object_3 is FamilyInstance familyInstance)
		{
			if (familyInstance.Category == null || familyInstance.Category.Id.bqynAg4Pog4() != -2001300)
			{
				return false;
			}
			if (familyInstance.Location is LocationPoint)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					double val = Math.Abs(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X);
					double val2 = Math.Abs(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
					double num = Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z);
					double num2 = Math.Max(val, val2);
					if (!(num2 <= 0.0001))
					{
						if (!(num < num2 * 1.35))
						{
							return true;
						}
						if (num >= 0.3 && num < num2 * 1.2)
						{
							return false;
						}
					}
				}
				if (familyInstance.SuperComponent != null)
				{
					return true;
				}
				string text = ((familyInstance.Symbol == null) ? "" : (familyInstance.Symbol.FamilyName ?? ""));
				string text2 = ((familyInstance.Symbol == null) ? (familyInstance.Name ?? "") : (familyInstance.Symbol.Name ?? ""));
				string text3 = text + " " + text2;
				bool num3 = text3.IndexOf("coc", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("cọc", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("pile", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("phc", StringComparison.OrdinalIgnoreCase) >= 0;
				bool flag = text3.IndexOf("dai", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("đài", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("cap", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("footing", StringComparison.OrdinalIgnoreCase) >= 0;
				if (num3)
				{
					return !flag;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static bool AuVHeZd0DPg(object object_3, BoundingBoxXYZ boundingBoxXYZ_0, object object_4, XYZ xyz_0)
	{
		double num = 50.0.UkxndTOb2wG();
		if (!(xyz_0.X >= boundingBoxXYZ_0.Min.X - num) || xyz_0.X > boundingBoxXYZ_0.Max.X + num || xyz_0.Y < boundingBoxXYZ_0.Min.Y - num || !(xyz_0.Y <= boundingBoxXYZ_0.Max.Y + num))
		{
			return false;
		}
		if ((GeometryObject)object_4 != null && !(((Solid)object_4).Volume <= 1E-06))
		{
			try
			{
				double num2 = boundingBoxXYZ_0.Min.Z - 1.0;
				double num3 = boundingBoxXYZ_0.Max.Z + 1.0;
				if (!(num3 - num2 >= 0.5))
				{
					num2 = xyz_0.Z - 5.0;
					num3 = xyz_0.Z + 5.0;
				}
				Line curve = Line.CreateBound(new XYZ(xyz_0.X, xyz_0.Y, num2), new XYZ(xyz_0.X, xyz_0.Y, num3));
				SolidCurveIntersectionOptions options = new SolidCurveIntersectionOptions
				{
					ResultType = SolidCurveIntersectionMode.CurveSegmentsInside
				};
				using (SolidCurveIntersection solidCurveIntersection = ((Solid)object_4).IntersectWithCurve((Curve)curve, options))
				{
					if (solidCurveIntersection != null && solidCurveIntersection.SegmentCount > 0)
					{
						return true;
					}
				}
				return false;
			}
			catch
			{
				return true;
			}
		}
		return true;
	}

	private static double oBpHePEp8Ar(List<FamilyInstance> list_6)
	{
		List<double> list = new List<double>();
		foreach (FamilyInstance item in list_6)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double val = Math.Abs(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X);
				double val2 = Math.Abs(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
				double num = Math.Max(val, val2);
				if (num > 100.0.UkxndTOb2wG() && num < 2500.0.UkxndTOb2wG())
				{
					list.Add(num);
				}
			}
		}
		if (list.Count != 0)
		{
			list.Sort();
			return list[list.Count / 2];
		}
		return 400.0.UkxndTOb2wG();
	}

	private static List<List<FamilyInstance>> DmHHeREAGOp(List<FamilyInstance> list_6, double double_1)
	{
		List<List<FamilyInstance>> list = new List<List<FamilyInstance>>();
		if (list_6 == null || list_6.Count == 0)
		{
			return list;
		}
		List<XYZ> list2 = new List<XYZ>(list_6.Count);
		foreach (FamilyInstance item in list_6)
		{
			LocationPoint locationPoint = item.Location as LocationPoint;
			list2.Add((locationPoint == null) ? XYZ.Zero : locationPoint.Point);
		}
		bool[] array = new bool[list_6.Count];
		double num = double_1 * double_1;
		for (int i = 0; i < list_6.Count; i++)
		{
			if (array[i])
			{
				continue;
			}
			List<FamilyInstance> list3 = new List<FamilyInstance>();
			Queue<int> queue = new Queue<int>();
			array[i] = true;
			queue.Enqueue(i);
			while (queue.Count > 0)
			{
				int index = queue.Dequeue();
				list3.Add(list_6[index]);
				XYZ xYZ = list2[index];
				for (int j = 0; j < list_6.Count; j++)
				{
					if (!array[j])
					{
						double num2 = list2[j].X - xYZ.X;
						double num3 = list2[j].Y - xYZ.Y;
						if (num2 * num2 + num3 * num3 <= num)
						{
							array[j] = true;
							queue.Enqueue(j);
						}
					}
				}
			}
			list.Add(list3);
		}
		return list;
	}

	private void GetInfo()
	{
		listDaiCoc.Clear();
		listCoc.Clear();
		GroupCocMongs.Clear();
		List<FamilyInstance> list = new FilteredElementCollector(fE8He8P2ZLM, ((Element)DBcHe5aYxOd).Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType()
			.Cast<FamilyInstance>()
			.Where(scyHe3ucGRc)
			.ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (FamilyInstance item in list)
		{
			listCoc.Add(new PileCurveItem
			{
				Coc = item
			});
		}
		List<Element> list2 = new FilteredElementCollector(fE8He8P2ZLM).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList();
		double num = 12000.0.UkxndTOb2wG();
		List<(Element, BoundingBoxXYZ, double)> list3 = new List<(Element, BoundingBoxXYZ, double)>();
		foreach (Element item2 in list2)
		{
			if (scyHe3ucGRc(item2))
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ = item2.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double num2 = Math.Abs(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X);
				double num3 = Math.Abs(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
				if (!(num2 < 0.001) && !(num3 < 0.001) && !(num2 > num) && !(num3 > num))
				{
					listDaiCoc.Add(item2);
					list3.Add((item2, boundingBoxXYZ, num2 * num3));
				}
			}
		}
		list3 = list3.OrderBy(((Element Cap, BoundingBoxXYZ Bb, double Area) c) => c.Area).ToList();
		HashSet<ElementId> rPoZCyKbD41 = new HashSet<ElementId>();
		foreach (var item3 in list3)
		{
			Solid object_ = null;
			try
			{
				object_ = item3.Item1.HdZnA6MPPMa();
			}
			catch
			{
			}
			List<FamilyInstance> list4 = new List<FamilyInstance>();
			foreach (FamilyInstance item4 in list)
			{
				if (!rPoZCyKbD41.Contains(item4.Id) && item4.Location is LocationPoint locationPoint && AuVHeZd0DPg(item3.Item1, item3.Item2, object_, locationPoint.Point))
				{
					list4.Add(item4);
				}
			}
			if (list4.Count <= 0 || (list.Count > 12 && (double)list4.Count > (double)list.Count * 0.6))
			{
				continue;
			}
			foreach (FamilyInstance item5 in list4)
			{
				rPoZCyKbD41.Add(item5.Id);
			}
			GroupCocMongs.Add(new PileCapGroup
			{
				DaiMong = item3.Item1,
				ListInstances = list4
			});
		}
		List<FamilyInstance> list5 = list.Where((FamilyInstance p) => !rPoZCyKbD41.Contains(p.Id)).ToList();
		if (list5.Count <= 0)
		{
			return;
		}
		double val = Math.Max(oBpHePEp8Ar(list5) * 3.8, 1600.0.UkxndTOb2wG());
		val = Math.Min(val, 2600.0.UkxndTOb2wG());
		foreach (List<FamilyInstance> item6 in DmHHeREAGOp(list5, val))
		{
			GroupCocMongs.Add(new PileCapGroup
			{
				DaiMong = null,
				ListInstances = item6
			});
		}
	}

	private static Reference eeEHeJwlhgm(FamilyInstance familyInstance_0, FamilyInstanceReferenceType familyInstanceReferenceType_0)
	{
		try
		{
			IList<Reference> references = familyInstance_0.GetReferences(familyInstanceReferenceType_0);
			if (references != null && references.Count > 0)
			{
				return references[0];
			}
		}
		catch
		{
		}
		return null;
	}

	private Reference uWuHeDqCYnv(FamilyInstance familyInstance_0)
	{
		if (!(familyInstance_0.Location is LocationPoint { Point: var point }))
		{
			return null;
		}
		double num = 10.0.UkxndTOb2wG();
		try
		{
			using Options options = new Options();
			options.ComputeReferences = true;
			options.IncludeNonVisibleObjects = true;
			options.View = (View)DBcHe5aYxOd;
			GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
			if (geometryElement == null)
			{
				return null;
			}
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Line { Reference: not null } line))
				{
					if (!(item is GeometryInstance { Transform: var transform } geometryInstance))
					{
						continue;
					}
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (!(symbolGeometry != null))
					{
						continue;
					}
					foreach (GeometryObject item2 in symbolGeometry)
					{
						if (item2 is Line { Reference: not null } line2 && transform.OfVector(line2.Direction).qRLndZvBxFg(XYZ.BasisZ))
						{
							XYZ xYZ = transform.OfPoint(line2.GetEndPoint(0));
							if (!(Math.Sqrt(Math.Pow(xYZ.X - point.X, 2.0) + Math.Pow(xYZ.Y - point.Y, 2.0)) > num))
							{
								return line2.Reference;
							}
						}
					}
				}
				else if (line.Direction.qRLndZvBxFg(XYZ.BasisZ))
				{
					XYZ endPoint = line.GetEndPoint(0);
					if (Math.Sqrt(Math.Pow(endPoint.X - point.X, 2.0) + Math.Pow(endPoint.Y - point.Y, 2.0)) <= num)
					{
						return line.Reference;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private Reference Ii9HebD67yq(FamilyInstance familyInstance_0, XYZ xyz_0)
	{
		Transform transform = familyInstance_0.GetTransform();
		XYZ xYZ = new XYZ(transform.BasisX.X, transform.BasisX.Y, 0.0);
		XYZ xYZ2 = new XYZ(transform.BasisY.X, transform.BasisY.Y, 0.0);
		if (!(xYZ.GetLength() <= 1E-06))
		{
			xYZ = xYZ.Normalize();
		}
		if (!(xYZ2.GetLength() <= 1E-06))
		{
			xYZ2 = xYZ2.Normalize();
		}
		double num = Math.Abs(xYZ.DotProduct(xyz_0));
		double num2 = Math.Abs(xYZ2.DotProduct(xyz_0));
		if (!(num < 0.999) || num2 >= 0.999)
		{
			FamilyInstanceReferenceType familyInstanceReferenceType_ = ((!(num < num2)) ? FamilyInstanceReferenceType.CenterLeftRight : FamilyInstanceReferenceType.CenterFrontBack);
			Reference reference = eeEHeJwlhgm(familyInstance_0, familyInstanceReferenceType_);
			if (reference != null)
			{
				return reference;
			}
		}
		Reference reference2 = uWuHeDqCYnv(familyInstance_0);
		if (reference2 == null)
		{
			if (!(num < 0.999) || num2 >= 0.999)
			{
				Reference reference3 = eeEHeJwlhgm(familyInstance_0, FamilyInstanceReferenceType.StrongReference);
				if (reference3 != null)
				{
					return reference3;
				}
			}
			return null;
		}
		return reference2;
	}

	private List<Grid> SGyHevrH8Ek(List<XYZ> list_6, Element element_0, List<Grid> list_7, XYZ xyz_0, XYZ xyz_1, bool bool_4)
	{
		List<Grid> list = new List<Grid>();
		if (list_7 == null || list_7.Count == 0 || list_6 == null || list_6.Count == 0)
		{
			return list;
		}
		List<(Grid, double)> list2 = new List<(Grid, double)>();
		foreach (Grid item2 in list_7)
		{
			Line line = item2.Curve as Line;
			if (line == null)
			{
				continue;
			}
			XYZ xYZ = new XYZ(line.Direction.X, line.Direction.Y, 0.0);
			if (!(xYZ.GetLength() < 1E-06))
			{
				xYZ = xYZ.Normalize();
				if (!(Math.Abs(xYZ.DotProduct(xyz_1)) < 0.999))
				{
					double item = line.GetEndPoint(0).DotProduct(xyz_0);
					list2.Add((item2, item));
				}
			}
		}
		if (list2.Count != 0)
		{
			double grWZC7WhuYv = list_6.Min((XYZ p) => p.DotProduct(xyz_0));
			double lGvZCq13bCk = list_6.Max((XYZ p) => p.DotProduct(xyz_0));
			if (element_0 != null && !bool_4)
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					tCLHeBa3cOK(boundingBoxXYZ, xyz_0, out var double_, out var double_2);
					if (!(double_ >= grWZC7WhuYv))
					{
						grWZC7WhuYv = double_;
					}
					if (double_2 > lGvZCq13bCk)
					{
						lGvZCq13bCk = double_2;
					}
				}
			}
			double x7BZCOSDhen = 50.0.UkxndTOb2wG();
			List<Grid> list3 = list2.Where(((Grid Grid, double Proj) g) => !(g.Proj < grWZC7WhuYv - x7BZCOSDhen) && g.Proj <= lGvZCq13bCk + x7BZCOSDhen).OrderBy(((Grid Grid, double Proj) g) => g.Proj).Select(((Grid Grid, double Proj) g) => g.Grid)
				.ToList();
			if (list3.Count <= 0)
			{
				double SmZZCg4WPAM = (grWZC7WhuYv + lGvZCq13bCk) / 2.0;
				list.Add(list2.OrderBy(((Grid Grid, double Proj) g) =>
				{
					if (!(g.Proj >= grWZC7WhuYv))
					{
						return grWZC7WhuYv - g.Proj;
					}
					return (g.Proj <= lGvZCq13bCk) ? 0.0 : (g.Proj - lGvZCq13bCk);
				}).ThenBy(((Grid Grid, double Proj) g) => Math.Abs(g.Proj - SmZZCg4WPAM)).First()
					.Item1);
					return list;
				}
				return list3;
			}
			return list;
		}

		private static void tCLHeBa3cOK(BoundingBoxXYZ boundingBoxXYZ_0, XYZ xyz_0, out double double_1, out double double_2)
		{
			double_1 = double.MaxValue;
			double_2 = double.MinValue;
			Transform transform = boundingBoxXYZ_0.Transform ?? Transform.Identity;
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					for (int k = 0; k < 2; k++)
					{
						XYZ point = new XYZ((i == 0) ? boundingBoxXYZ_0.Min.X : boundingBoxXYZ_0.Max.X, (j == 0) ? boundingBoxXYZ_0.Min.Y : boundingBoxXYZ_0.Max.Y, (k == 0) ? boundingBoxXYZ_0.Min.Z : boundingBoxXYZ_0.Max.Z);
						double num = transform.OfPoint(point).DotProduct(xyz_0);
						if (!(num >= double_1))
						{
							double_1 = num;
						}
						if (!(num <= double_2))
						{
							double_2 = num;
						}
					}
				}
			}
		}

		private bool IppHeGYEqeb(List<FamilyInstance> list_6, Element element_0, List<Grid> list_7, List<Grid> list_8, int int_0, bool bool_4, ref int int_1)
		{
			if (list_6 == null || list_6.Count == 0)
			{
				return false;
			}
			bool flag = int_0 == 1 || int_0 == 2;
			double num = ((int_0 != 1 && int_0 != 4) ? (-1.0) : 1.0);
			XYZ xYZ = new XYZ(((View)DBcHe5aYxOd).RightDirection.X, ((View)DBcHe5aYxOd).RightDirection.Y, 0.0).Normalize();
			XYZ xYZ2 = new XYZ(((View)DBcHe5aYxOd).UpDirection.X, ((View)DBcHe5aYxOd).UpDirection.Y, 0.0).Normalize();
			XYZ xYZ3 = ((!flag) ? xYZ2 : xYZ);
			XYZ K1vZCEO7nyH = ((!flag) ? xYZ : xYZ2);
			List<XYZ> list = new List<XYZ>();
			List<(double, int, Reference)> list2 = new List<(double, int, Reference)>();
			foreach (FamilyInstance item5 in list_6)
			{
				if (item5.Location is LocationPoint locationPoint)
				{
					list.Add(locationPoint.Point);
					Reference reference = Ii9HebD67yq(item5, xYZ3);
					if (reference != null)
					{
						double item = locationPoint.Point.DotProduct(xYZ3);
						list2.Add((item, 1, reference));
					}
				}
			}
			if (list.Count != 0)
			{
				List<Grid> list3 = null;
				if (list_7 != null && list_7.Count > 0)
				{
					list3 = new List<Grid>();
					foreach (Grid item6 in list_7)
					{
						Line line = item6.Curve as Line;
						if (!(line == null))
						{
							XYZ xYZ4 = new XYZ(line.Direction.X, line.Direction.Y, 0.0);
							if (!(xYZ4.GetLength() < 1E-06) && Math.Abs(xYZ4.Normalize().DotProduct(K1vZCEO7nyH)) >= 0.999)
							{
								list3.Add(item6);
							}
						}
					}
				}
				if (list3 == null || list3.Count == 0)
				{
					list3 = SGyHevrH8Ek(list, element_0, list_8, xYZ3, K1vZCEO7nyH, bool_4);
				}
				foreach (Grid item7 in list3)
				{
					Line line2 = item7.Curve as Line;
					if (!(line2 == null))
					{
						Reference reference2 = null;
						try
						{
							reference2 = new Reference(item7);
						}
						catch
						{
						}
						if (reference2 != null)
						{
							double item2 = line2.GetEndPoint(0).DotProduct(xYZ3);
							list2.Add((item2, 0, reference2));
						}
					}
				}
				double num2 = 2.0.UkxndTOb2wG();
				List<(double, int, Reference)> list4 = list2.OrderBy(((double Pos, int Priority, Reference Ref) r) => r.Pos).ThenBy(((double Pos, int Priority, Reference Ref) r) => r.Priority).ToList();
				List<(double, int, Reference)> list5 = new List<(double, int, Reference)>();
				foreach (var item8 in list4)
				{
					if (list5.Count <= 0 || !(Math.Abs(item8.Item1 - list5[list5.Count - 1].Item1) < num2))
					{
						list5.Add(item8);
					}
					else if (item8.Item2 < list5[list5.Count - 1].Item2)
					{
						list5[list5.Count - 1] = item8;
					}
				}
				if (list5.Count >= 2)
				{
					double item3 = list5[0].Item1;
					double item4 = list5[list5.Count - 1].Item1;
					if (item4 - item3 >= num2)
					{
						double double_ = double.MaxValue;
						double double_2 = double.MinValue;
						bool flag2 = false;
						if (element_0 != null)
						{
							BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)DBcHe5aYxOd);
							if (boundingBoxXYZ != null)
							{
								tCLHeBa3cOK(boundingBoxXYZ, K1vZCEO7nyH, out double_, out double_2);
								flag2 = true;
							}
						}
						foreach (FamilyInstance item9 in list_6)
						{
							BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item9).get_BoundingBox((View)null);
							if (boundingBoxXYZ2 == null)
							{
								if (item9.Location is LocationPoint locationPoint2)
								{
									double num3 = locationPoint2.Point.DotProduct(K1vZCEO7nyH);
									if (!(num3 >= double_))
									{
										double_ = num3;
									}
									if (num3 > double_2)
									{
										double_2 = num3;
									}
								}
							}
							else
							{
								tCLHeBa3cOK(boundingBoxXYZ2, K1vZCEO7nyH, out var double_3, out var double_4);
								if (!(double_3 >= double_))
								{
									double_ = double_3;
								}
								if (double_4 > double_2)
								{
									double_2 = double_4;
								}
							}
						}
						if (double_ == double.MaxValue || double_2 == double.MinValue)
						{
							double_ = list.Min((XYZ p) => p.DotProduct(K1vZCEO7nyH));
							double_2 = list.Max((XYZ p) => p.DotProduct(K1vZCEO7nyH));
						}
						double num4 = Math.Max(Offset, 0.0);
						if (!flag2 && num4 < 0.0001)
						{
							num4 = 300.0.UkxndTOb2wG();
						}
						double num5 = ((num <= 0.0) ? double_ : double_2) + num * num4;
						double z = ((((View)DBcHe5aYxOd).GenLevel == null) ? ((View)DBcHe5aYxOd).Origin.Z : ((View)DBcHe5aYxOd).GenLevel.Elevation);
						double num6 = (item3 + item4) / 2.0;
						double num7 = Math.Max((item4 - item3) / 2.0 + 2.0, 3.0);
						XYZ xYZ5 = new XYZ(xYZ3.X * num6 + K1vZCEO7nyH.X * num5, xYZ3.Y * num6 + K1vZCEO7nyH.Y * num5, z);
						Line line3 = Line.CreateBound(xYZ5 - xYZ3 * num7, xYZ5 + xYZ3 * num7);
						ReferenceArray referenceArray = new ReferenceArray();
						foreach (var item10 in list5)
						{
							referenceArray.Append(item10.Item3);
						}
						using Transaction transaction = new Transaction(fE8He8P2ZLM, "Create Pile Dim");
						try
						{
							transaction.Start();
							Dimension dimension = ((SelecDimensionType != null && SelecDimensionType.Dim != null && !(SelecDimensionType.Name == "<None>")) ? fE8He8P2ZLM.Create.NewDimension((View)DBcHe5aYxOd, line3, referenceArray, SelecDimensionType.Dim) : fE8He8P2ZLM.Create.NewDimension((View)DBcHe5aYxOd, line3, referenceArray));
							if (dimension == null)
							{
								transaction.RollBack();
								int_1++;
								return false;
							}
							try
							{
								ElementTransformUtils.MoveElement(fE8He8P2ZLM, dimension.Id, new XYZ(0.001, 0.0, 0.0));
								ElementTransformUtils.MoveElement(fE8He8P2ZLM, dimension.Id, new XYZ(-0.001, 0.0, 0.0));
							}
							catch
							{
							}
							transaction.Commit();
							return true;
						}
						catch (Exception)
						{
							if (transaction.GetStatus() == TransactionStatus.Started)
							{
								transaction.RollBack();
							}
							int_1++;
							return false;
						}
					}
					return false;
				}
				return false;
			}
			return false;
		}

		private bool goVHehD2JvI()
		{
			if (Top || Bot || Left)
			{
				return true;
			}
			return Right;
		}

		private int BY9Hew89qw6(List<FamilyInstance> list_6, Element element_0, List<Grid> list_7, List<Grid> list_8, ref int int_0)
		{
			int num = 0;
			if (Top && IppHeGYEqeb(list_6, element_0, list_7, list_8, 1, bool_4: false, ref int_0))
			{
				num++;
			}
			if (Bot && IppHeGYEqeb(list_6, element_0, list_7, list_8, 2, bool_4: false, ref int_0))
			{
				num++;
			}
			if (Left && IppHeGYEqeb(list_6, element_0, list_7, list_8, 3, bool_4: false, ref int_0))
			{
				num++;
			}
			if (Right && IppHeGYEqeb(list_6, element_0, list_7, list_8, 4, bool_4: false, ref int_0))
			{
				num++;
			}
			return num;
		}

		private void QIEHeQNplis(object object_3)
		{
			AUNHe2RiXp7();
			if (object_3 is Window window)
			{
				window.Close();
			}
			if (goVHehD2JvI())
			{
				listGrid = mvZHeTmnWot();
				GetInfo();
				if (GroupCocMongs.Count == 0)
				{
					TaskDialog.Show("Dim Định Vị Cọc", "Không tìm thấy cọc nào đang hiển thị trong View hiện hành.");
					return;
				}
				int num = 0;
				int int_ = 0;
				using (TransactionGroup transactionGroup = new TransactionGroup(fE8He8P2ZLM, "Dim Tất Cả Nhóm Cọc"))
				{
					transactionGroup.Start();
					foreach (PileCapGroup groupCocMong in GroupCocMongs)
					{
						if (groupCocMong.ListInstances != null && groupCocMong.ListInstances.Count != 0)
						{
							num += BY9Hew89qw6(groupCocMong.ListInstances, groupCocMong.DaiMong, null, listGrid, ref int_);
						}
					}
					transactionGroup.Assimilate();
				}
				if (num == 0)
				{
					TaskDialog.Show("Dim Định Vị Cọc", $"Không tạo được đường Dim nào (số nhóm cọc: {GroupCocMongs.Count}, lỗi: {int_}).\n" + "Kiểm tra lại trục lưới trên View và Reference của Family cọc.");
				}
			}
			else
			{
				TaskDialog.Show("Dim Định Vị Cọc", "Vui lòng chọn ít nhất một vị trí Dim (Trên / Dưới / Trái / Phải).");
			}
		}

		private List<FamilyInstance> at8He6m99fh(List<Element> list_6)
		{
			List<FamilyInstance> list = new List<FamilyInstance>();
			if (list_6 == null || list_6.Count == 0)
			{
				return list;
			}
			List<FamilyInstance> list2 = new FilteredElementCollector(fE8He8P2ZLM, ((Element)DBcHe5aYxOd).Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType()
				.Cast<FamilyInstance>()
				.Where(scyHe3ucGRc)
				.ToList();
			HashSet<ElementId> hashSet = new HashSet<ElementId>();
			foreach (Element item in list_6)
			{
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				Solid object_ = null;
				try
				{
					object_ = item.HdZnA6MPPMa();
				}
				catch
				{
				}
				foreach (FamilyInstance item2 in list2)
				{
					if (!hashSet.Contains(item2.Id) && item2.Location is LocationPoint locationPoint && AuVHeZd0DPg(item, boundingBoxXYZ, object_, locationPoint.Point))
					{
						hashSet.Add(item2.Id);
						list.Add(item2);
					}
				}
			}
			return list;
		}

		private void fxiHeroflA6(object object_3)
		{
			AUNHe2RiXp7();
			if (object_3 is Window window)
			{
				window.Close();
			}
			if (goVHehD2JvI())
			{
				listGrid = mvZHeTmnWot();
				try
				{
					SelectionPromptBanner.Show("Dim Định Vị Cọc — Chọn Móng và Lưới", "Quét chọn nhóm cọc (có thể chọn kèm đài móng hoặc trục lưới; nếu không chọn lưới sẽ tự bắt trục gần nhất).", "Nhấn Finish để tạo Dim • Nhấn ESC để thoát");
					while (true)
					{
						try
						{
							List<Element> source = (from reference_0 in FowHeWHqAap.Selection.PickObjects(ObjectType.Element, new FoundationSelectionFilter(), "Chọn nhóm cọc / móng và lưới (ESC để thoát)")
								select fE8He8P2ZLM.GetElement(reference_0) into e
								where e != null
								select e).ToList();
							List<Grid> list_ = (from g in source.OfType<Grid>()
								where !g.IsCurved && g.Curve is Line
								select g).ToList();
							List<Element> source2 = source.Where((Element e) => e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001300).ToList();
							List<FamilyInstance> list = source2.OfType<FamilyInstance>().Where(scyHe3ucGRc).ToList();
							List<Element> list2 = source2.Where((Element e) => !scyHe3ucGRc(e)).ToList();
							if (list.Count == 0 && list2.Count > 0)
							{
								list = at8He6m99fh(list2);
							}
							if (list.Count != 0)
							{
								Element element_ = ((list2.Count != 1) ? null : list2[0]);
								int int_ = 0;
								using TransactionGroup transactionGroup = new TransactionGroup(fE8He8P2ZLM, "Dim Nhóm Cọc Đã Chọn");
								transactionGroup.Start();
								BY9Hew89qw6(list, element_, list_, listGrid, ref int_);
								transactionGroup.Assimilate();
							}
						}
						catch (Autodesk.Revit.Exceptions.OperationCanceledException)
						{
							break;
						}
					}
					return;
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
			}
			TaskDialog.Show("Dim Định Vị Cọc", "Vui lòng chọn ít nhất một vị trí Dim (Trên / Dưới / Trái / Phải).");
		}

		private void QyGHeXTGABX(object object_3)
		{
			AUNHe2RiXp7();
			if (object_3 is Window window)
			{
				window.Close();
			}
			listGrid = mvZHeTmnWot();
			try
			{
				SelectionPromptBanner.Show("Dim Định Vị Cọc — Chọn Dãy Cọc", "Quét chọn dãy cọc cần tạo chuỗi Dim liên tục (tự động bắt trục lưới đi qua hoặc trục lưới gần nhất).", "Nhấn Finish để tạo Dim • Nhấn ESC để thoát");
				while (true)
				{
					try
					{
						List<FamilyInstance> list = (from reference_0 in FowHeWHqAap.Selection.PickObjects(ObjectType.Element, new OLmaCnZC2oGIaGnmix2L(), "Chọn dãy cọc để dim (Nhấn ESC để thoát)")
							select fE8He8P2ZLM.GetElement(reference_0)).OfType<FamilyInstance>().Where(scyHe3ucGRc).ToList();
						if (list.Count != 0)
						{
							byZHe07qA10(list, listGrid);
						}
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						break;
					}
				}
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
		}

		private bool byZHe07qA10(List<FamilyInstance> list_6, List<Grid> list_7)
		{
			if (list_6 == null || list_6.Count == 0)
			{
				return false;
			}
			List<XYZ> list = (from p in list_6
				select (p.Location as LocationPoint)?.Point into pt
				where pt != null
				select pt).ToList();
			if (list.Count != 0)
			{
				XYZ WtWZCkYUr1J = new XYZ(((View)DBcHe5aYxOd).RightDirection.X, ((View)DBcHe5aYxOd).RightDirection.Y, 0.0).Normalize();
				XYZ xy8ZCA7FvQM = new XYZ(((View)DBcHe5aYxOd).UpDirection.X, ((View)DBcHe5aYxOd).UpDirection.Y, 0.0).Normalize();
				List<double> source = list.Select((XYZ p) => p.DotProduct(WtWZCkYUr1J)).ToList();
				List<double> source2 = list.Select((XYZ p) => p.DotProduct(xy8ZCA7FvQM)).ToList();
				double num = source.Max() - source.Min();
				double num2 = source2.Max() - source2.Min();
				int num3 = 0;
				int int_ = 0;
				using (TransactionGroup transactionGroup = new TransactionGroup(fE8He8P2ZLM, "Dim Dãy Cọc Liên Tục"))
				{
					transactionGroup.Start();
					if (num >= 1.0.UkxndTOb2wG() || !(num2 < 1.0.UkxndTOb2wG()))
					{
						if (!(num >= num2))
						{
							if (Left || Right)
							{
								if (Left && IppHeGYEqeb(list_6, null, null, list_7, 3, bool_4: true, ref int_))
								{
									num3++;
								}
								if (Right && IppHeGYEqeb(list_6, null, null, list_7, 4, bool_4: true, ref int_))
								{
									num3++;
								}
							}
							else if (IppHeGYEqeb(list_6, null, null, list_7, 4, bool_4: true, ref int_))
							{
								num3++;
							}
						}
						else if (Top || Bot)
						{
							if (Top && IppHeGYEqeb(list_6, null, null, list_7, 1, bool_4: true, ref int_))
							{
								num3++;
							}
							if (Bot && IppHeGYEqeb(list_6, null, null, list_7, 2, bool_4: true, ref int_))
							{
								num3++;
							}
						}
						else if (IppHeGYEqeb(list_6, null, null, list_7, 1, bool_4: true, ref int_))
						{
							num3++;
						}
					}
					else if (!goVHehD2JvI())
					{
						if (IppHeGYEqeb(list_6, null, null, list_7, 1, bool_4: true, ref int_))
						{
							num3++;
						}
						if (IppHeGYEqeb(list_6, null, null, list_7, 4, bool_4: true, ref int_))
						{
							num3++;
						}
					}
					else
					{
						num3 += BY9Hew89qw6(list_6, null, null, list_7, ref int_);
					}
					transactionGroup.Assimilate();
				}
				return num3 > 0;
			}
			return false;
		}

		private void AUNHe2RiXp7()
		{
			DimCocSettings dimCocSettings = new DimCocSettings();
			DimensionTypeItem selecDimensionType = SelecDimensionType;
			object obj;
			if (selecDimensionType != null)
			{
				obj = selecDimensionType.Name;
				if (obj != null)
				{
					goto IL_001d;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_001d;
			IL_0083:
			object obj2;
			dimCocSettings.SelectedViewTemplateName = (string)obj2;
			DimCocConfigStorage.fh2HllU4Isi(dimCocSettings);
			return;
			IL_001d:
			dimCocSettings.SelectedDimensionTypeName = (string)obj;
			dimCocSettings.Offset = Offset.swCnd3aqcXu();
			dimCocSettings.Top = Top;
			dimCocSettings.Bot = Bot;
			dimCocSettings.Left = Left;
			dimCocSettings.Right = Right;
			ViewTemplateItem viewTemplateItem = selectViewTemplate;
			if (viewTemplateItem != null)
			{
				obj2 = viewTemplateItem.Name;
				if (obj2 != null)
				{
					goto IL_0083;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_0083;
		}

		private void PXrHefam1ZN()
		{
			DimCocSettings wc1ZCdLhK7r = DimCocConfigStorage.F9tHlMmZGAK();
			Offset = wc1ZCdLhK7r.Offset.UkxndTOb2wG();
			Top = wc1ZCdLhK7r.Top;
			Bot = wc1ZCdLhK7r.Bot;
			Left = wc1ZCdLhK7r.Left;
			Right = wc1ZCdLhK7r.Right;
			if (listDimType != null && !string.IsNullOrEmpty(wc1ZCdLhK7r.SelectedDimensionTypeName))
			{
				DimensionTypeItem zPZfQ2nP0xgCvVR3ZA15 = listDimType.FirstOrDefault((DimensionTypeItem x) => x.Name == wc1ZCdLhK7r.SelectedDimensionTypeName);
				if (zPZfQ2nP0xgCvVR3ZA15 != null)
				{
					SelecDimensionType = zPZfQ2nP0xgCvVR3ZA15;
				}
			}
			if (ViewTemplates != null && !string.IsNullOrEmpty(wc1ZCdLhK7r.SelectedViewTemplateName))
			{
				ViewTemplateItem viewTemplateItem = ViewTemplates.FirstOrDefault((ViewTemplateItem x) => x.Name == wc1ZCdLhK7r.SelectedViewTemplateName);
				if (viewTemplateItem != null)
				{
					selectViewTemplate = viewTemplateItem;
				}
			}
		}

		public void mwFHeIX13Eu()
		{
			DimCocMongWindow dimCocMongWindow2 = new DimCocMongWindow();
			dimCocMongWindow2.DataContext = this;
			dimCocMongWindow2.ShowDialog();
		}

		[CompilerGenerated]
		private Element DRaHeyhlYxr(Reference reference_0)
		{
			return fE8He8P2ZLM.GetElement(reference_0);
		}

		[CompilerGenerated]
		private Element vmOHeSwv0QD(Reference reference_0)
		{
			return fE8He8P2ZLM.GetElement(reference_0);
		}

		internal static bool dfMRUawxa1fqoEfk0MBk()
		{
			return tKHViqwxgtrEj6FRktcr == null;
		}
	}

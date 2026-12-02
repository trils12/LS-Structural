using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Beam.Secondary;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "SecondaryBeamDetailing", Text = "Thép Dầm Phụ", Tooltip = "Bố trí thép cho dầm phụ đơn giản (chọn nhiều dầm, tự động nhận gối)", Panel = "Rebar", Order = 14)]
public class SecondaryBeamDetailingCommand : IExternalCommand
{
	private class J5P5P7ZdmhuBdLFiu4sF : ISelectionFilter
	{
		internal static object vP9TTuX4SOf9HILJh5fW;

		public bool AllowElement(Element element_0)
		{
			if (element_0.Category != null)
			{
				return element_0.Category.Id.bqynAg4Pog4() == -2001320;
			}
			return false;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool e8f5KxX4WjOvVy652e95()
		{
			return vP9TTuX4SOf9HILJh5fW == null;
		}
	}

	private static object Ki9URhwPsY2o6mvyYxcr;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		Document FWBZdN8vEZ6 = activeUIDocument.Document;
		try
		{
			List<Reference> list = (from id in activeUIDocument.Selection.GetElementIds()
				select FWBZdN8vEZ6.GetElement(id) into e
				where e != null && e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001320
				select new Reference(e)).ToList();
			IList<Reference> list4;
			try
			{
				IList<Reference> list2;
				if (list.Count <= 0)
				{
					list2 = activeUIDocument.Selection.PickObjects(ObjectType.Element, new J5P5P7ZdmhuBdLFiu4sF(), "Chọn các dầm phụ cần bố trí thép (ESC để kết thúc)");
				}
				else
				{
					IList<Reference> list3 = list;
					list2 = list3;
				}
				list4 = list2;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			if (list4.Count != 0)
			{
				List<SecondaryAltSecondaryBeamDetailingViewModel> list5 = new List<SecondaryAltSecondaryBeamDetailingViewModel>();
				foreach (Reference item in list4)
				{
					if (FWBZdN8vEZ6.GetElement(item) is FamilyInstance familyInstance_)
					{
						SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel = ERPUZWkBvvw(FWBZdN8vEZ6, familyInstance_);
						if (secondaryAltSecondaryBeamDetailingViewModel != null)
						{
							list5.Add(secondaryAltSecondaryBeamDetailingViewModel);
						}
					}
				}
				if (list5.Count != 0)
				{
					SecondaryBeamDetailingViewModel dataContext = new SecondaryBeamDetailingViewModel(FWBZdN8vEZ6, list5);
					SecondaryBeamDetailingWindow secondaryBeamDetailingWindow2 = new SecondaryBeamDetailingWindow
					{
						DataContext = dataContext
					};
					WindowOwnerHelper.SetRevitOwner(secondaryBeamDetailingWindow2, application);
					secondaryBeamDetailingWindow2.ShowDialog();
					return Result.Succeeded;
				}
				TaskDialog.Show(Strings.Common_Dialog_Error, "Không phân tích được thông tin dầm.");
				return Result.Failed;
			}
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Không có dầm nào được chọn.");
			return Result.Cancelled;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	private SecondaryAltSecondaryBeamDetailingViewModel ERPUZWkBvvw(Document document_0, FamilyInstance familyInstance_0)
	{
		SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel = new SecondaryAltSecondaryBeamDetailingViewModel();
		secondaryAltSecondaryBeamDetailingViewModel.BeamElement = familyInstance_0;
		Parameter parameter = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0033;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0033;
		IL_005a:
		object obj2;
		secondaryAltSecondaryBeamDetailingViewModel.TypeName = (string)obj2;
		ElementType elementType;
		if (familyInstance_0.Location is LocationCurve { Curve: var curve })
		{
			secondaryAltSecondaryBeamDetailingViewModel.StartPoint = curve.GetEndPoint(0);
			secondaryAltSecondaryBeamDetailingViewModel.EndPoint = curve.GetEndPoint(1);
			secondaryAltSecondaryBeamDetailingViewModel.Length = curve.Length.swCnd3aqcXu();
			XYZ xyz_ = 0.5 * (secondaryAltSecondaryBeamDetailingViewModel.StartPoint + secondaryAltSecondaryBeamDetailingViewModel.EndPoint);
			secondaryAltSecondaryBeamDetailingViewModel.TopElevationM = Math.Round(mIRUZkoB1wf(familyInstance_0, xyz_) * 0.3048, 3);
			if (elementType != null)
			{
				Parameter parameter2 = elementType.LookupParameter("b") ?? elementType.LookupParameter("Width");
				Parameter parameter3 = elementType.LookupParameter("h") ?? elementType.LookupParameter("Height");
				if (parameter2 != null)
				{
					secondaryAltSecondaryBeamDetailingViewModel.Width = parameter2.AsDouble().swCnd3aqcXu();
				}
				if (parameter3 != null)
				{
					secondaryAltSecondaryBeamDetailingViewModel.Height = parameter3.AsDouble().swCnd3aqcXu();
				}
			}
			if (!(secondaryAltSecondaryBeamDetailingViewModel.Width > 0.0))
			{
				secondaryAltSecondaryBeamDetailingViewModel.Width = 220.0;
			}
			if (!(secondaryAltSecondaryBeamDetailingViewModel.Height > 0.0))
			{
				secondaryAltSecondaryBeamDetailingViewModel.Height = 300.0;
			}
			if (secondaryAltSecondaryBeamDetailingViewModel.Height >= 150.0)
			{
				if (!(secondaryAltSecondaryBeamDetailingViewModel.Width >= 150.0))
				{
					secondaryAltSecondaryBeamDetailingViewModel.IsShallowBeam = false;
					secondaryAltSecondaryBeamDetailingViewModel.TopQuantity = 1;
					secondaryAltSecondaryBeamDetailingViewModel.BottomQuantity = 1;
				}
			}
			else
			{
				secondaryAltSecondaryBeamDetailingViewModel.IsShallowBeam = true;
				secondaryAltSecondaryBeamDetailingViewModel.TopQuantity = 0;
				secondaryAltSecondaryBeamDetailingViewModel.BottomQuantity = 2;
			}
			secondaryAltSecondaryBeamDetailingViewModel.LeftSupport = DeLUZ8uDZR7(document_0, secondaryAltSecondaryBeamDetailingViewModel.StartPoint, familyInstance_0);
			secondaryAltSecondaryBeamDetailingViewModel.RightSupport = DeLUZ8uDZR7(document_0, secondaryAltSecondaryBeamDetailingViewModel.EndPoint, familyInstance_0);
			if (secondaryAltSecondaryBeamDetailingViewModel.LeftSupport != null)
			{
				secondaryAltSecondaryBeamDetailingViewModel.LeftSupportWidth = nleUZKSUg4b(document_0, secondaryAltSecondaryBeamDetailingViewModel.LeftSupport, secondaryAltSecondaryBeamDetailingViewModel.StartPoint, secondaryAltSecondaryBeamDetailingViewModel.EndPoint);
				secondaryAltSecondaryBeamDetailingViewModel.LeftSupportName = MbcUZofxhJ0(secondaryAltSecondaryBeamDetailingViewModel.LeftSupport);
				secondaryAltSecondaryBeamDetailingViewModel.LeftOverlap = f8vUZEWrstP(document_0, secondaryAltSecondaryBeamDetailingViewModel.LeftSupport, secondaryAltSecondaryBeamDetailingViewModel.StartPoint, secondaryAltSecondaryBeamDetailingViewModel.StartPoint, secondaryAltSecondaryBeamDetailingViewModel.EndPoint);
				double leftSupportWidth = secondaryAltSecondaryBeamDetailingViewModel.LeftSupportWidth;
				if (secondaryAltSecondaryBeamDetailingViewModel.LeftOverlap <= leftSupportWidth)
				{
					if (!(secondaryAltSecondaryBeamDetailingViewModel.LeftOverlap >= 0.0))
					{
						secondaryAltSecondaryBeamDetailingViewModel.LeftOverlap = 0.0;
					}
				}
				else
				{
					secondaryAltSecondaryBeamDetailingViewModel.LeftOverlap = secondaryAltSecondaryBeamDetailingViewModel.LeftSupportWidth / 2.0;
				}
			}
			if (secondaryAltSecondaryBeamDetailingViewModel.RightSupport != null)
			{
				secondaryAltSecondaryBeamDetailingViewModel.RightSupportWidth = nleUZKSUg4b(document_0, secondaryAltSecondaryBeamDetailingViewModel.RightSupport, secondaryAltSecondaryBeamDetailingViewModel.StartPoint, secondaryAltSecondaryBeamDetailingViewModel.EndPoint);
				secondaryAltSecondaryBeamDetailingViewModel.RightSupportName = MbcUZofxhJ0(secondaryAltSecondaryBeamDetailingViewModel.RightSupport);
				secondaryAltSecondaryBeamDetailingViewModel.RightOverlap = f8vUZEWrstP(document_0, secondaryAltSecondaryBeamDetailingViewModel.RightSupport, secondaryAltSecondaryBeamDetailingViewModel.EndPoint, secondaryAltSecondaryBeamDetailingViewModel.StartPoint, secondaryAltSecondaryBeamDetailingViewModel.EndPoint);
				double rightSupportWidth = secondaryAltSecondaryBeamDetailingViewModel.RightSupportWidth;
				if (secondaryAltSecondaryBeamDetailingViewModel.RightOverlap > rightSupportWidth)
				{
					secondaryAltSecondaryBeamDetailingViewModel.RightOverlap = secondaryAltSecondaryBeamDetailingViewModel.RightSupportWidth / 2.0;
				}
				else if (secondaryAltSecondaryBeamDetailingViewModel.RightOverlap < 0.0)
				{
					secondaryAltSecondaryBeamDetailingViewModel.RightOverlap = 0.0;
				}
			}
			double num = curve.Length.swCnd3aqcXu();
			secondaryAltSecondaryBeamDetailingViewModel.ClearSpan = num - secondaryAltSecondaryBeamDetailingViewModel.LeftOverlap - secondaryAltSecondaryBeamDetailingViewModel.RightOverlap;
			if (!(secondaryAltSecondaryBeamDetailingViewModel.ClearSpan >= 0.0))
			{
				secondaryAltSecondaryBeamDetailingViewModel.ClearSpan = num;
			}
			return secondaryAltSecondaryBeamDetailingViewModel;
		}
		return null;
		IL_0033:
		secondaryAltSecondaryBeamDetailingViewModel.Mark = (string)obj;
		elementType = document_0.GetElement(familyInstance_0.GetTypeId()) as ElementType;
		if (elementType == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = elementType.Name;
			if (obj2 != null)
			{
				goto IL_005a;
			}
		}
		obj2 = "";
		goto IL_005a;
	}

	private Element DeLUZ8uDZR7(Document document_0, XYZ xyz_0, Element element_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			LocationCurve locationCurve = (element_0 as FamilyInstance)?.Location as LocationCurve;
			XYZ oExZdZQbPjM = null;
			if (locationCurve?.Curve != null)
			{
				Curve curve = locationCurve.Curve;
				oExZdZQbPjM = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
			}
			ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns,
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_Walls
			});
			XYZ xYZ = new XYZ(0.25, 0.25, 0.25);
			BoundingBoxIntersectsFilter filter2 = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min - xYZ, boundingBoxXYZ.Max + xYZ));
			List<Element> list = (from e in new FilteredElementCollector(document_0).WherePasses(new LogicalAndFilter(filter2, filter)).WhereElementIsNotElementType()
				where e.Id != element_0.Id
				select e).ToList();
			if (list.Count != 0)
			{
				List<Element> list2 = list.Where((Element e) =>
				{
					if (oExZdZQbPjM != null && e.Category != null)
					{
						long num3 = e.Category.Id.bqynAg4Pog4();
						if (num3 == -2001320L || num3 == -2000011L)
						{
							LocationCurve locationCurve2 = e.Location as LocationCurve;
							if (locationCurve2?.Curve != null)
							{
								XYZ source = (locationCurve2.Curve.GetEndPoint(1) - locationCurve2.Curve.GetEndPoint(0)).Normalize();
								if (Math.Abs(oExZdZQbPjM.DotProduct(source)) > 0.8)
								{
									return false;
								}
							}
						}
					}
					return true;
				}).ToList();
				if (list2.Count == 0)
				{
					return null;
				}
				Element result = null;
				double num = double.MaxValue;
				foreach (Element item in list2)
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null)
					{
						double num2 = HrxUZ58smDm(xyz_0, boundingBoxXYZ2);
						if (num2 < num)
						{
							num = num2;
							result = item;
						}
					}
				}
				if (num >= 1.5)
				{
					return null;
				}
				return result;
			}
			return null;
		}
		return null;
	}

	private double HrxUZ58smDm(XYZ xyz_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		double num = Math.Max(0.0, Math.Max(boundingBoxXYZ_0.Min.X - xyz_0.X, xyz_0.X - boundingBoxXYZ_0.Max.X));
		double num2 = Math.Max(0.0, Math.Max(boundingBoxXYZ_0.Min.Y - xyz_0.Y, xyz_0.Y - boundingBoxXYZ_0.Max.Y));
		double num3 = Math.Max(0.0, Math.Max(boundingBoxXYZ_0.Min.Z - xyz_0.Z, xyz_0.Z - boundingBoxXYZ_0.Max.Z));
		return Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	private List<Element> RZrUZupLgFh(Document document_0, XYZ xyz_0, Element element_0)
	{
		try
		{
			double double_ = 0.1;
			Solid solid = dulUZ7mx3vb(xyz_0, double_);
			if (!(solid == null))
			{
				ElementIntersectsSolidFilter filter = new ElementIntersectsSolidFilter(solid);
				ElementMulticategoryFilter filter2 = new ElementMulticategoryFilter(new List<BuiltInCategory>
				{
					BuiltInCategory.OST_StructuralColumns,
					BuiltInCategory.OST_Columns,
					BuiltInCategory.OST_StructuralFraming
				});
				return (from e in new FilteredElementCollector(document_0).WherePasses(new LogicalAndFilter(filter, filter2))
					where e.Id != element_0.Id
					select e).ToList();
			}
			return new List<Element>();
		}
		catch
		{
			return new List<Element>();
		}
	}

	private List<Element> BlAUZ1sSw49(Document document_0, XYZ xyz_0, Element element_0)
	{
		double num = 1.5;
		double num2 = 6.0;
		XYZ minimumPoint = new XYZ(xyz_0.X - num, xyz_0.Y - num, xyz_0.Z - num2);
		XYZ maximumPoint = new XYZ(xyz_0.X + num, xyz_0.Y + num, xyz_0.Z + num2);
		BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(minimumPoint, maximumPoint));
		ElementMulticategoryFilter filter2 = new ElementMulticategoryFilter(new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_Columns,
			BuiltInCategory.OST_StructuralFraming
		});
		return (from e in new FilteredElementCollector(document_0).WherePasses(new LogicalAndFilter(filter, filter2))
			where e.Id != element_0.Id
			select e).ToList();
	}

	private Solid dulUZ7mx3vb(XYZ xyz_0, double double_0)
	{
		try
		{
			XYZ xYZ = new XYZ(xyz_0.X - double_0, xyz_0.Y - double_0, xyz_0.Z - double_0);
			XYZ xYZ2 = new XYZ(xyz_0.X + double_0, xyz_0.Y + double_0, xyz_0.Z + double_0);
			CurveLoop item = CurveLoop.Create(new List<Curve>
			{
				Line.CreateBound(new XYZ(xYZ.X, xYZ.Y, xYZ.Z), new XYZ(xYZ2.X, xYZ.Y, xYZ.Z)),
				Line.CreateBound(new XYZ(xYZ2.X, xYZ.Y, xYZ.Z), new XYZ(xYZ2.X, xYZ2.Y, xYZ.Z)),
				Line.CreateBound(new XYZ(xYZ2.X, xYZ2.Y, xYZ.Z), new XYZ(xYZ.X, xYZ2.Y, xYZ.Z)),
				Line.CreateBound(new XYZ(xYZ.X, xYZ2.Y, xYZ.Z), new XYZ(xYZ.X, xYZ.Y, xYZ.Z))
			});
			SolidOptions solidOptions = new SolidOptions(ElementId.InvalidElementId, ElementId.InvalidElementId);
			return GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { item }, XYZ.BasisZ, xYZ2.Z - xYZ.Z, solidOptions);
		}
		catch
		{
			return null;
		}
	}

	private bool u7vUZOlCFyh(Element element_0, XYZ xyz_0)
	{
		try
		{
			Options options = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Coarse
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (!(geometryElement == null))
			{
				foreach (GeometryObject item in geometryElement)
				{
					Solid solid = item as Solid;
					if (solid == null)
					{
						GeometryInstance geometryInstance = item as GeometryInstance;
						if (!(geometryInstance != null))
						{
							continue;
						}
						foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
						{
							solid = item2 as Solid;
							if (solid != null && !(solid.Volume <= 0.0) && orTUZq6tEEF(solid, xyz_0))
							{
								return true;
							}
						}
					}
					else if (solid.Volume > 0.0 && orTUZq6tEEF(solid, xyz_0))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private bool orTUZq6tEEF(Solid solid_0, XYZ xyz_0)
	{
		try
		{
			BoundingBoxXYZ boundingBox = solid_0.GetBoundingBox();
			if (boundingBox == null)
			{
				return false;
			}
			XYZ xYZ = boundingBox.Transform.Inverse.OfPoint(xyz_0);
			XYZ min = boundingBox.Min;
			XYZ max = boundingBox.Max;
			return xYZ.X >= min.X && xYZ.X <= max.X && xYZ.Y >= min.Y && !(xYZ.Y > max.Y) && xYZ.Z >= min.Z && xYZ.Z <= max.Z;
		}
		catch
		{
			return false;
		}
	}

	private double nJSUZgE6Yn5(Element element_0, XYZ xyz_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return double.MaxValue;
		}
		XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		return Math.Sqrt(Math.Pow(xyz_0.X - xYZ.X, 2.0) + Math.Pow(xyz_0.Y - xYZ.Y, 2.0));
	}

	private double eL3UZaLRWoP(Element element_0, XYZ xyz_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			XYZ source = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
			return xyz_0.DistanceTo(source);
		}
		return double.MaxValue;
	}

	private double nleUZKSUg4b(Document document_0, Element element_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (element_0 != null)
		{
			if (element_0 is Wall wall)
			{
				double num = wall.Width.swCnd3aqcXu();
				if (num > 0.0)
				{
					return num;
				}
			}
			if (element_0.Category != null && element_0.Category.Id.bqynAg4Pog4() == -2001320)
			{
				if (document_0.GetElement(element_0.GetTypeId()) is ElementType elementType)
				{
					Parameter parameter = elementType.LookupParameter("b") ?? elementType.LookupParameter("B") ?? elementType.LookupParameter("Width") ?? elementType.LookupParameter("width") ?? elementType.LookupParameter("Width_section") ?? elementType.LookupParameter("Cut Width");
					if (parameter != null)
					{
						double num2 = parameter.AsDouble().swCnd3aqcXu();
						if (!(num2 <= 0.0))
						{
							return num2;
						}
					}
				}
				Parameter parameter2 = element_0.LookupParameter("b") ?? element_0.LookupParameter("B") ?? element_0.LookupParameter("Width") ?? element_0.LookupParameter("width") ?? element_0.LookupParameter("Width_section") ?? element_0.LookupParameter("Cut Width");
				if (parameter2 != null && parameter2.AsDouble() > 0.0)
				{
					return parameter2.AsDouble().swCnd3aqcXu();
				}
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ source = (xyz_1 - xyz_0).Normalize();
				List<XYZ> list = WG5UZ4xibxX(boundingBoxXYZ);
				double num3 = double.MaxValue;
				double num4 = double.MinValue;
				foreach (XYZ item in list)
				{
					double num5 = (item - xyz_0).DotProduct(source);
					if (!(num5 >= num3))
					{
						num3 = num5;
					}
					if (num5 > num4)
					{
						num4 = num5;
					}
				}
				double num6 = (num4 - num3) * 304.8;
				if (element_0.Category == null || element_0.Category.Id.bqynAg4Pog4() != -2001320)
				{
					if (element_0.Category != null && (element_0.Category.Id.bqynAg4Pog4() == -2001330 || element_0.Category.Id.bqynAg4Pog4() == -2000100) && num6 > 1200.0)
					{
						return 400.0;
					}
				}
				else if (num6 > 1000.0)
				{
					return 300.0;
				}
				return Math.Max(num6, 100.0);
			}
			return 300.0;
		}
		return 300.0;
	}

	private double f8vUZEWrstP(Document document_0, Element element_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		if (element_0 == null)
		{
			return 0.0;
		}
		double num = nleUZKSUg4b(document_0, element_0, xyz_1, xyz_2);
		XYZ source = (xyz_2 - xyz_1).Normalize();
		bool flag = xyz_0.DistanceTo(xyz_1) < xyz_0.DistanceTo(xyz_2);
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			double num2 = ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - xyz_1).DotProduct(source);
			double num3 = (xyz_0 - xyz_1).DotProduct(source);
			double num4 = 0.0;
			double num5 = num / 304.8;
			if (flag)
			{
				num4 = (num2 + num5 / 2.0 - num3) * 304.8;
			}
			else
			{
				double num6 = num2 - num5 / 2.0;
				num4 = (num3 - num6) * 304.8;
			}
			if (!(num4 >= 0.0))
			{
				num4 = 0.0;
			}
			if (num4 > num)
			{
				num4 = num;
			}
			return num4;
		}
		return num / 2.0;
	}

	private List<XYZ> WG5UZ4xibxX(BoundingBoxXYZ boundingBoxXYZ_0)
	{
		return new List<XYZ>
		{
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Min.Z),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Min.Z),
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Min.Z),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Min.Z),
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Max.Z),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Max.Z),
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Max.Z),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Max.Z)
		};
	}

	private string MbcUZofxhJ0(Element element_0)
	{
		if (element_0 != null)
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter == null || string.IsNullOrEmpty(parameter.AsString()))
			{
				if (element_0.Category != null)
				{
					switch ((long)element_0.Category.Id.bqynAg4Pog4())
					{
					case -2001330L:
					case -2000100L:
						return "Cột";
					case -2000011L:
						return "Tường";
					case -2001320L:
						return "Dầm";
					}
				}
				return "Gối";
			}
			return parameter.AsString();
		}
		return "N/A";
	}

	private double mIRUZkoB1wf(Element element_0, XYZ xyz_0)
	{
		if (element_0 == null)
		{
			return xyz_0?.Z ?? 0.0;
		}
		double num = double.NaN;
		try
		{
			using Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine,
				ComputeReferences = false
			};
			using GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					Solid solid = item as Solid;
					if (solid == null)
					{
						GeometryInstance geometryInstance = item as GeometryInstance;
						if (!(geometryInstance != null))
						{
							continue;
						}
						foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
						{
							Solid solid2 = item2 as Solid;
							if (solid2 != null && solid2.Faces.Size > 0)
							{
								double num2 = Th7UZATJcuA(solid2, xyz_0);
								if (!double.IsNaN(num2) && (double.IsNaN(num) || num2 > num))
								{
									num = num2;
								}
							}
						}
					}
					else if (solid.Faces.Size > 0)
					{
						double num3 = Th7UZATJcuA(solid, xyz_0);
						if (!double.IsNaN(num3) && (double.IsNaN(num) || num3 > num))
						{
							num = num3;
						}
					}
				}
			}
		}
		catch
		{
		}
		if (double.IsNaN(num))
		{
			return element_0.get_BoundingBox((View)null)?.Max.Z ?? xyz_0?.Z ?? 0.0;
		}
		return num;
	}

	private static double Th7UZATJcuA(Solid solid_0, XYZ xyz_0)
	{
		double num = double.NaN;
		foreach (Face face in solid_0.Faces)
		{
			PlanarFace planarFace = face as PlanarFace;
			if (!(planarFace == null) && !(planarFace.FaceNormal.Z <= 0.7))
			{
				double num2 = ((xyz_0 != null) ? (planarFace.Origin.Z - (planarFace.FaceNormal.X * (xyz_0.X - planarFace.Origin.X) + planarFace.FaceNormal.Y * (xyz_0.Y - planarFace.Origin.Y)) / planarFace.FaceNormal.Z) : planarFace.Origin.Z);
				if (double.IsNaN(num) || num2 > num)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	internal static bool Mb7FibwPH1f2vQEStNlJ()
	{
		return Ki9URhwPsY2o6mvyYxcr == null;
	}
}

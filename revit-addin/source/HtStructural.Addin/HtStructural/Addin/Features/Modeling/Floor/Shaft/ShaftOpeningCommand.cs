using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Slab;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.Floor.Shaft;

using Parameter = Autodesk.Revit.DB.Parameter;

using Floor = Autodesk.Revit.DB.Floor;

[Transaction(TransactionMode.Manual)]
public class ShaftOpeningCommand : IExternalCommand
{
	public class q4wvSeZAsmbZk0OdKDU9 : IEqualityComparer<XYZ>
	{
		internal static object vjQduhXKn5O2kLmRMpxJ;

		public bool Equals(XYZ x, XYZ y)
		{
			if (x == null || y == null)
			{
				return false;
			}
			return x.IsAlmostEqualTo(y);
		}

		public int GetHashCode(XYZ obj)
		{
			return 0;
		}

		internal static bool vnMILeXKsv7WNKYXYgvq()
		{
			return vjQduhXKn5O2kLmRMpxJ == null;
		}
	}

	public class wgiQ2uZAHcjLQF6ogaRV : ISelectionFilter
	{
		private static object Uw00HuXKUuru3jmxOfOs;

		public bool AllowElement(Element element_0)
		{
			int? num = element_0.Category?.Id?.bqynAg4Pog4();
			if (num == -2001320 || num == -2000032)
			{
				return true;
			}
			return num == -2001330;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool TJXVfDXKLriSF70KR9PM()
		{
			return Uw00HuXKUuru3jmxOfOs == null;
		}
	}

	private static object h9jBxUwZvDbnmW8PtbaH;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		UIApplication application = externalCommandData_0.Application;
		Document document = application.ActiveUIDocument.Document;
		UIDocument activeUIDocument = application.ActiveUIDocument;
		try
		{
			ShaftOpeningViewModel shaftOpeningViewModel2 = new ShaftOpeningViewModel(activeUIDocument);
			ShaftOpeningWindow shaftOpeningWindow = new ShaftOpeningWindow(shaftOpeningViewModel2);
			WindowOwnerHelper.SetRevitOwner(shaftOpeningWindow, application);
			shaftOpeningWindow.ShowDialog();
			if (!shaftOpeningViewModel2.IsCreateClicked)
			{
				return Result.Cancelled;
			}
			if (shaftOpeningViewModel2.SelectedBottomLevel == null || shaftOpeningViewModel2.SelectedTopLevel == null)
			{
				TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_SelectTopAndBaseLevel);
				return Result.Failed;
			}
			if (shaftOpeningViewModel2.IsScanElementsClicked)
			{
				return L90U3mFpu6m(document, activeUIDocument, shaftOpeningViewModel2);
			}
			return qrmU3iNG6qp(document, activeUIDocument, shaftOpeningViewModel2);
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	private Result qrmU3iNG6qp(Document document_0, UIDocument uidocument_0, ShaftOpeningViewModel shaftOpeningViewModel_0)
	{
		int num = 0;
		View activeView = document_0.ActiveView;
		using TransactionGroup transactionGroup = new TransactionGroup(document_0, "Tao cac lo mo Shaft Opening");
		transactionGroup.Start();
		try
		{
			while (true)
			{
				XYZ xyz_;
				try
				{
					SelectionPromptBanner.Show("TAO SHAFT OPENING", "Click chon diem goc thu 1 cua lo mo...");
					xyz_ = uidocument_0.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections, "Chon diem goc thu 1 cua lo mo");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
				XYZ xyz_2;
				try
				{
					SelectionPromptBanner.Show("TAO SHAFT OPENING", "Click chon diem goc doi dien (goc 2)...", "Nhan ESC de huy lo nay");
					xyz_2 = uidocument_0.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections, "Chon diem goc doi dien cua lo mo");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					continue;
				}
				if ((!shaftOpeningViewModel_0.IsFamilyMode) ? Q8CU3eM8HkQ(document_0, activeView, xyz_, xyz_2, shaftOpeningViewModel_0) : R8VU3loOufS(document_0, activeView, xyz_, xyz_2, shaftOpeningViewModel_0))
				{
					num++;
				}
			}
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
		if (num > 0)
		{
			transactionGroup.Assimilate();
			TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(Strings.Common_Msg_CreatedShaftOpening, num));
			return Result.Succeeded;
		}
		transactionGroup.RollBack();
		return Result.Cancelled;
	}

	private bool Q8CU3eM8HkQ(Document document_0, View view_0, XYZ xyz_0, XYZ xyz_1, ShaftOpeningViewModel shaftOpeningViewModel_0)
	{
		try
		{
			XYZ xYZ = view_0.RightDirection.Normalize();
			XYZ xYZ2 = view_0.UpDirection.Normalize();
			XYZ xYZ3 = xyz_1 - xyz_0;
			double num = xYZ3.DotProduct(xYZ);
			double num2 = xYZ3.DotProduct(xYZ2);
			double num3 = UnitUtils.ConvertToInternalUnits(10.0, UnitTypeId.Millimeters);
			if (!(Math.Abs(num) >= num3) || Math.Abs(num2) < num3)
			{
				return false;
			}
			double elevation = shaftOpeningViewModel_0.SelectedBottomLevel.Elevation;
			XYZ xYZ4 = new XYZ(xyz_0.X, xyz_0.Y, elevation);
			XYZ xYZ5 = xYZ4 + xYZ * num;
			XYZ xYZ6 = xYZ5 + xYZ2 * num2;
			XYZ xYZ7 = xYZ4 + xYZ2 * num2;
			CurveArray curveArray = new CurveArray();
			curveArray.Append(Line.CreateBound(xYZ4, xYZ5));
			curveArray.Append(Line.CreateBound(xYZ5, xYZ6));
			curveArray.Append(Line.CreateBound(xYZ6, xYZ7));
			curveArray.Append(Line.CreateBound(xYZ7, xYZ4));
			double value = UnitUtils.ConvertToInternalUnits(shaftOpeningViewModel_0.BottomOffset, UnitTypeId.Millimeters);
			double value2 = UnitUtils.ConvertToInternalUnits(shaftOpeningViewModel_0.TopOffset, UnitTypeId.Millimeters);
			GraphicsStyle graphicsStyle = null;
			if (shaftOpeningViewModel_0.SelectedSymbolicLine != null)
			{
				graphicsStyle = shaftOpeningViewModel_0.SelectedSymbolicLine.Category.GetGraphicsStyle(GraphicsStyleType.Projection);
			}
			if (graphicsStyle == null)
			{
				graphicsStyle = qnDU3Td2jrF(document_0, "Thin Lines");
			}
			using (Transaction transaction = new Transaction(document_0, "Tao lo mo Shaft"))
			{
				transaction.Start();
				Opening opening = document_0.Create.NewOpening(shaftOpeningViewModel_0.SelectedBottomLevel, shaftOpeningViewModel_0.SelectedTopLevel, curveArray);
				((Element)opening).get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT)?.Set(shaftOpeningViewModel_0.SelectedBottomLevel.Id);
				((Element)opening).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.Set(value);
				((Element)opening).get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE)?.Set(shaftOpeningViewModel_0.SelectedTopLevel.Id);
				((Element)opening).get_Parameter(BuiltInParameter.WALL_TOP_OFFSET)?.Set(value2);
				if (shaftOpeningViewModel_0.DrawDiagonals)
				{
					double z = ((view_0.GenLevel != null) ? view_0.GenLevel.Elevation : xyz_0.Z);
					if (shaftOpeningViewModel_0.UseDetailLines && view_0 is ViewPlan view)
					{
						XYZ endpoint = new XYZ(xYZ4.X, xYZ4.Y, z);
						XYZ endpoint2 = new XYZ(xYZ6.X, xYZ6.Y, z);
						XYZ endpoint3 = new XYZ(xYZ5.X, xYZ5.Y, z);
						XYZ endpoint4 = new XYZ(xYZ7.X, xYZ7.Y, z);
						DetailCurve detailCurve = document_0.Create.NewDetailCurve(view, Line.CreateBound(endpoint, endpoint2));
						DetailCurve detailCurve2 = document_0.Create.NewDetailCurve(view, Line.CreateBound(endpoint3, endpoint4));
						if (graphicsStyle != null)
						{
							detailCurve.LineStyle = graphicsStyle;
							detailCurve2.LineStyle = graphicsStyle;
						}
					}
					else
					{
						Plane plane = Plane.CreateByNormalAndOrigin(XYZ.BasisZ, new XYZ(0.0, 0.0, z));
						SketchPlane sketchPlane = SketchPlane.Create(document_0, plane);
						XYZ endpoint5 = new XYZ(xYZ4.X, xYZ4.Y, z);
						XYZ endpoint6 = new XYZ(xYZ6.X, xYZ6.Y, z);
						XYZ endpoint7 = new XYZ(xYZ5.X, xYZ5.Y, z);
						XYZ endpoint8 = new XYZ(xYZ7.X, xYZ7.Y, z);
						ModelCurve modelCurve = document_0.Create.NewModelCurve(Line.CreateBound(endpoint5, endpoint6), sketchPlane);
						ModelCurve modelCurve2 = document_0.Create.NewModelCurve(Line.CreateBound(endpoint7, endpoint8), sketchPlane);
						if (graphicsStyle != null)
						{
							modelCurve.LineStyle = graphicsStyle;
							modelCurve2.LineStyle = graphicsStyle;
						}
					}
				}
				transaction.Commit();
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private bool R8VU3loOufS(Document document_0, View view_0, XYZ xyz_0, XYZ xyz_1, ShaftOpeningViewModel shaftOpeningViewModel_0)
	{
		try
		{
			XYZ xYZ = view_0.RightDirection.Normalize();
			XYZ xYZ2 = view_0.UpDirection.Normalize();
			XYZ xYZ3 = xyz_1 - xyz_0;
			double num = xYZ3.DotProduct(xYZ);
			double num2 = xYZ3.DotProduct(xYZ2);
			double num3 = UnitUtils.ConvertToInternalUnits(10.0, UnitTypeId.Millimeters);
			if (!(Math.Abs(num) >= num3) || !(Math.Abs(num2) >= num3))
			{
				return false;
			}
			double z = ((shaftOpeningViewModel_0.SelectedBottomLevel != null) ? shaftOpeningViewModel_0.SelectedBottomLevel.Elevation : xyz_0.Z);
			XYZ xYZ4 = new XYZ(xyz_0.X, xyz_0.Y, z);
			XYZ xYZ5 = xYZ4 + xYZ * num;
			XYZ xYZ6 = xYZ5 + xYZ2 * num2;
			XYZ xYZ7 = xYZ4 + xYZ2 * num2;
			XYZ xYZ8 = (xYZ4 + xYZ6) / 2.0;
			double double_ = Math.Abs(num);
			double double_2 = Math.Abs(num2);
			double num4 = UnitUtils.ConvertToInternalUnits(shaftOpeningViewModel_0.CutDepth, UnitTypeId.Millimeters);
			using (Transaction transaction = new Transaction(document_0, "Tao lo mo san (Family)"))
			{
				transaction.Start();
				FamilySymbol familySymbol = shaftOpeningViewModel_0.SelectedOpeningFamily?.Symbol;
				if (familySymbol == null)
				{
					Floor floor = zZnU3xsZeVM(document_0, xYZ8, shaftOpeningViewModel_0.SelectedBottomLevel);
					CurveArray curveArray = new CurveArray();
					curveArray.Append(Line.CreateBound(xYZ4, xYZ5));
					curveArray.Append(Line.CreateBound(xYZ5, xYZ6));
					curveArray.Append(Line.CreateBound(xYZ6, xYZ7));
					curveArray.Append(Line.CreateBound(xYZ7, xYZ4));
					if (floor == null)
					{
						((Element)document_0.Create.NewOpening(shaftOpeningViewModel_0.SelectedBottomLevel, shaftOpeningViewModel_0.SelectedBottomLevel, curveArray)).get_Parameter(BuiltInParameter.WALL_TOP_OFFSET)?.Set(num4);
					}
					else
					{
						document_0.Create.NewOpening(floor, curveArray, bPerpendicularFace: true);
					}
					if (view_0 is ViewPlan view)
					{
						double z2 = ((view_0.GenLevel != null) ? view_0.GenLevel.Elevation : xyz_0.Z);
						XYZ endpoint = new XYZ(xYZ4.X, xYZ4.Y, z2);
						XYZ endpoint2 = new XYZ(xYZ6.X, xYZ6.Y, z2);
						XYZ endpoint3 = new XYZ(xYZ5.X, xYZ5.Y, z2);
						XYZ endpoint4 = new XYZ(xYZ7.X, xYZ7.Y, z2);
						DetailCurve detailCurve = document_0.Create.NewDetailCurve(view, Line.CreateBound(endpoint, endpoint2));
						DetailCurve detailCurve2 = document_0.Create.NewDetailCurve(view, Line.CreateBound(endpoint3, endpoint4));
						GraphicsStyle graphicsStyle = null;
						if (shaftOpeningViewModel_0.SelectedSymbolicLine != null)
						{
							graphicsStyle = shaftOpeningViewModel_0.SelectedSymbolicLine.Category.GetGraphicsStyle(GraphicsStyleType.Projection);
						}
						if (graphicsStyle == null)
						{
							graphicsStyle = qnDU3Td2jrF(document_0, "Thin Lines");
						}
						if (graphicsStyle != null)
						{
							detailCurve.LineStyle = graphicsStyle;
							detailCurve2.LineStyle = graphicsStyle;
						}
					}
					else
					{
						Plane plane = Plane.CreateByNormalAndOrigin(XYZ.BasisZ, new XYZ(0.0, 0.0, z));
						SketchPlane sketchPlane = SketchPlane.Create(document_0, plane);
						ModelCurve modelCurve = document_0.Create.NewModelCurve(Line.CreateBound(xYZ4, xYZ6), sketchPlane);
						ModelCurve modelCurve2 = document_0.Create.NewModelCurve(Line.CreateBound(xYZ5, xYZ7), sketchPlane);
						GraphicsStyle graphicsStyle2 = null;
						if (shaftOpeningViewModel_0.SelectedSymbolicLine != null)
						{
							graphicsStyle2 = shaftOpeningViewModel_0.SelectedSymbolicLine.Category.GetGraphicsStyle(GraphicsStyleType.Projection);
						}
						if (graphicsStyle2 == null)
						{
							graphicsStyle2 = qnDU3Td2jrF(document_0, "Thin Lines");
						}
						if (graphicsStyle2 != null)
						{
							modelCurve.LineStyle = graphicsStyle2;
							modelCurve2.LineStyle = graphicsStyle2;
						}
					}
				}
				else
				{
					if (!familySymbol.IsActive)
					{
						familySymbol.Activate();
						document_0.Regenerate();
					}
					FamilyInstance element_ = document_0.Create.NewFamilyInstance(xYZ8, familySymbol, shaftOpeningViewModel_0.SelectedBottomLevel, StructuralType.NonStructural);
					aFkU3MBFotY(element_, "Width", double_);
					aFkU3MBFotY(element_, "Length", double_2);
					aFkU3MBFotY(element_, "B", double_);
					aFkU3MBFotY(element_, "L", double_2);
					aFkU3MBFotY(element_, "Rộng", double_);
					aFkU3MBFotY(element_, "Dài", double_2);
					aFkU3MBFotY(element_, "Depth", num4);
					aFkU3MBFotY(element_, "Height", num4);
					aFkU3MBFotY(element_, "H", num4);
					aBqU39JSeKT(document_0, element_, xYZ8, shaftOpeningViewModel_0.SelectedBottomLevel);
				}
				transaction.Commit();
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static void aFkU3MBFotY(Element element_0, string string_0, double double_0)
	{
		try
		{
			Parameter parameter = element_0.LookupParameter(string_0);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(double_0);
			}
		}
		catch
		{
		}
	}

	private static void aBqU39JSeKT(Document document_0, Element element_0, XYZ xyz_0, Level level_0)
	{
		try
		{
			Floor floor = zZnU3xsZeVM(document_0, xyz_0, level_0);
			if (floor != null && SolidSolidCutUtils.CanElementCutElement(element_0, floor, out var _))
			{
				SolidSolidCutUtils.AddCutBetweenSolids(document_0, floor, element_0);
			}
		}
		catch
		{
		}
	}

	private static Floor zZnU3xsZeVM(Document document_0, XYZ xyz_0, Level level_0)
	{
		try
		{
			IEnumerable<Floor> source = new FilteredElementCollector(document_0).OfClass(typeof(Floor)).Cast<Floor>();
			if (level_0 != null)
			{
				source = source.Where((Floor f) => f.LevelId == level_0.Id);
			}
			foreach (Floor item in source.ToList())
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null && xyz_0.X >= boundingBoxXYZ.Min.X && xyz_0.X <= boundingBoxXYZ.Max.X && xyz_0.Y >= boundingBoxXYZ.Min.Y && !(xyz_0.Y > boundingBoxXYZ.Max.Y))
				{
					return item;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private Result L90U3mFpu6m(Document document_0, UIDocument uidocument_0, ShaftOpeningViewModel shaftOpeningViewModel_0)
	{
		wgiQ2uZAHcjLQF6ogaRV selectionFilter = new wgiQ2uZAHcjLQF6ogaRV();
		IList<Element> list;
		try
		{
			SelectionPromptBanner.Show("QUET CHON CAU KIEN", "Quet chon dam va san de tao lo mo tu dong", "Nhan ESC de huy");
			list = uidocument_0.Selection.PickElementsByRectangle(selectionFilter, "Quet chon dam va san de tao lo mo");
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			return Result.Cancelled;
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
		if (list == null || !list.Any())
		{
			return Result.Cancelled;
		}
		List<Element> list2 = list.Where((Element e) => e.Category.Id.bqynAg4Pog4() == -2001320 || e.Category.Id.bqynAg4Pog4() == -2001330).ToList();
		List<CurveLoop> list3 = new List<CurveLoop>();
		if (list2.Any())
		{
			list3 = SlabGeometryHelper.WQcnFeh6vSK(document_0, shaftOpeningViewModel_0.SelectedBottomLevel, list2);
		}
		List<CurveLoop> list4 = SlabGeometryHelper.WPxnFh1xK0x(document_0, list.ToList());
		if (list4 != null && list4.Count > 0)
		{
			list3.AddRange(list4);
		}
		if (list3.Count != 0)
		{
			double value = UnitUtils.ConvertToInternalUnits(shaftOpeningViewModel_0.BottomOffset, UnitTypeId.Millimeters);
			double value2 = UnitUtils.ConvertToInternalUnits(shaftOpeningViewModel_0.TopOffset, UnitTypeId.Millimeters);
			int num = 0;
			List<Tuple<Opening, CurveLoop>> list5 = new List<Tuple<Opening, CurveLoop>>();
			using (Transaction transaction = new Transaction(document_0, "Create Shaft Openings"))
			{
				transaction.Start();
				foreach (CurveLoop item3 in list3)
				{
					try
					{
						CurveArray curveArray = new CurveArray();
						foreach (Curve item4 in item3)
						{
							curveArray.Append(item4);
						}
						Opening opening = document_0.Create.NewOpening(shaftOpeningViewModel_0.SelectedBottomLevel, shaftOpeningViewModel_0.SelectedTopLevel, curveArray);
						((Element)opening).get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT)?.Set(shaftOpeningViewModel_0.SelectedBottomLevel.Id);
						((Element)opening).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.Set(value);
						((Element)opening).get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE)?.Set(shaftOpeningViewModel_0.SelectedTopLevel.Id);
						((Element)opening).get_Parameter(BuiltInParameter.WALL_TOP_OFFSET)?.Set(value2);
						list5.Add(new Tuple<Opening, CurveLoop>(opening, item3));
						num++;
					}
					catch (Exception)
					{
					}
				}
				transaction.Commit();
			}
			if (list5.Any() && shaftOpeningViewModel_0.DrawDiagonals)
			{
				GraphicsStyle graphicsStyle = null;
				if (shaftOpeningViewModel_0.SelectedSymbolicLine != null)
				{
					graphicsStyle = shaftOpeningViewModel_0.SelectedSymbolicLine.Category.GetGraphicsStyle(GraphicsStyleType.Projection);
				}
				if (graphicsStyle == null)
				{
					graphicsStyle = qnDU3Td2jrF(document_0, "Thin Lines");
				}
				using Transaction transaction2 = new Transaction(document_0, "Add Model Lines");
				transaction2.Start();
				foreach (Tuple<Opening, CurveLoop> item5 in list5)
				{
					Opening item = item5.Item1;
					CurveLoop item2 = item5.Item2;
					if (item != null)
					{
						po3U3NKf2Hp(document_0, item2, graphicsStyle);
					}
				}
				transaction2.Commit();
			}
			TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(Strings.Common_Msg_CreatedShaftOpening, num));
			return Result.Succeeded;
		}
		TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoClosedProfile);
		return Result.Cancelled;
	}

	private BoundingBoxXYZ GH2U3jCDOyW(CurveLoop curveLoop_0)
	{
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MinValue;
		foreach (Curve item in curveLoop_0)
		{
			foreach (XYZ item2 in item.Tessellate())
			{
				num = Math.Min(num, item2.X);
				num2 = Math.Min(num2, item2.Y);
				num3 = Math.Max(num3, item2.X);
				num4 = Math.Max(num4, item2.Y);
			}
		}
		return new BoundingBoxXYZ
		{
			Min = new XYZ(num, num2, 0.0),
			Max = new XYZ(num3, num4, 0.0)
		};
	}

	private void po3U3NKf2Hp(Document document_0, CurveLoop curveLoop_0, GraphicsStyle graphicsStyle_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = GH2U3jCDOyW(curveLoop_0);
			XYZ min = boundingBoxXYZ.Min;
			XYZ max = boundingBoxXYZ.Max;
			double z = curveLoop_0.First().GetEndPoint(0).Z;
			Plane plane = Plane.CreateByNormalAndOrigin(XYZ.BasisZ, new XYZ(0.0, 0.0, z));
			SketchPlane sketchPlane = SketchPlane.Create(document_0, plane);
			XYZ endpoint = new XYZ(min.X, min.Y, z);
			XYZ endpoint2 = new XYZ(max.X, max.Y, z);
			XYZ endpoint3 = new XYZ(min.X, max.Y, z);
			XYZ endpoint4 = new XYZ(max.X, min.Y, z);
			Line line_ = Line.CreateBound(endpoint, endpoint2);
			Line line_2 = Line.CreateBound(endpoint3, endpoint4);
			Line line = etRU3cfoVxu(line_, curveLoop_0);
			Line line2 = etRU3cfoVxu(line_2, curveLoop_0);
			List<ElementId> list = new List<ElementId>();
			if (line != null)
			{
				ModelCurve modelCurve = document_0.Create.NewModelCurve(line, sketchPlane);
				if (graphicsStyle_0 != null)
				{
					modelCurve.LineStyle = graphicsStyle_0;
				}
				list.Add(modelCurve.Id);
			}
			if (line2 != null)
			{
				ModelCurve modelCurve2 = document_0.Create.NewModelCurve(line2, sketchPlane);
				if (graphicsStyle_0 != null)
				{
					modelCurve2.LineStyle = graphicsStyle_0;
				}
				list.Add(modelCurve2.Id);
			}
			if (list.Count > 0)
			{
				document_0.Create.NewGroup(list);
			}
		}
		catch (Exception)
		{
		}
	}

	private Line etRU3cfoVxu(Line line_0, CurveLoop curveLoop_0)
	{
		try
		{
			List<XYZ> list = new List<XYZ>();
			foreach (Curve item in curveLoop_0)
			{
				List<XYZ> list2 = item.nHrnp71Eh1Q(line_0);
				if (list2.Count > 0)
				{
					list.AddRange(list2);
				}
			}
			list = list.Distinct(new q4wvSeZAsmbZk0OdKDU9()).ToList();
			if (list.Count >= 2)
			{
				XYZ fWFZAL6a0Mx = line_0.GetEndPoint(0);
				List<XYZ> source = list.OrderBy((XYZ p) => p.DistanceTo(fWFZAL6a0Mx)).ToList();
				return Line.CreateBound(source.First(), source.Last());
			}
		}
		catch
		{
		}
		return line_0;
	}

	private GraphicsStyle qnDU3Td2jrF(Document document_0, string string_0)
	{
		Category category = document_0.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		if (category != null)
		{
			foreach (Category subCategory in category.SubCategories)
			{
				if (subCategory.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase))
				{
					return subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
				}
			}
		}
		return null;
	}

	internal static bool QmMO0FwZB5eOsAnjRF4H()
	{
		return h9jBxUwZvDbnmW8PtbaH == null;
	}
}

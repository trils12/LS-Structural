using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Annotation.Dimension.Offset;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Annotation.Dimension.Column;

using Dimension = Autodesk.Revit.DB.Dimension;

public class ColumnGridDimensionService
{
	private class nZNaXpTvvpUlLpfsLWi8
	{
		[CompilerGenerated]
		private FamilyInstance adDTvBqYSNm;

		[CompilerGenerated]
		private XYZ nY9TvGbvo6M;

		[CompilerGenerated]
		private List<(Reference, XYZ)> dFVTvh9JpEL;

		[CompilerGenerated]
		private List<(Reference, XYZ)> nmYTvwItD1G;

		private static object R4To2hrNVyY1n3ZS4WKL;

		public FamilyInstance Column
		{
			[CompilerGenerated]
			get
			{
				return adDTvBqYSNm;
			}
			[CompilerGenerated]
			set
			{
				adDTvBqYSNm = value;
			}
		}

		public XYZ Center
		{
			[CompilerGenerated]
			get
			{
				return nY9TvGbvo6M;
			}
			[CompilerGenerated]
			set
			{
				nY9TvGbvo6M = value;
			}
		}

		public List<(Reference Ref, XYZ Pt)> HFaces
		{
			[CompilerGenerated]
			get
			{
				return dFVTvh9JpEL;
			}
			[CompilerGenerated]
			set
			{
				dFVTvh9JpEL = value;
			}
		}

		public List<(Reference Ref, XYZ Pt)> VFaces
		{
			[CompilerGenerated]
			get
			{
				return nmYTvwItD1G;
			}
			[CompilerGenerated]
			set
			{
				nmYTvwItD1G = value;
			}
		}

		internal static bool cpDxFarNnHtRUuCvEC6h()
		{
			return R4To2hrNVyY1n3ZS4WKL == null;
		}
	}

	private readonly UIDocument L9pT8Z9Tt6;

	private readonly Document sxwT5hXmRS;

	private readonly object pkmTudX3Pp;

	internal static object hX3FvLh8NDmJS2D0PWV1;

	public ColumnGridDimensionService(UIDocument uidocument_1)
	{
		L9pT8Z9Tt6 = uidocument_1;
		sxwT5hXmRS = uidocument_1.Document;
		pkmTudX3Pp = sxwT5hXmRS.ActiveView;
	}

	private void Log(string message)
	{
		try
		{
			File.AppendAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "ColumnGridDimensionDebug.txt"), $"{DateTime.Now}: {message}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	public string FaGTQsYdDC()
	{
		try
		{
			Log($"=== Clean Rewrite: Started Command in View: {((Element)pkmTudX3Pp).Name} (Id: {((Element)pkmTudX3Pp).Id}) ===");
			ColumnGridDimensionViewModel nH3s1RHCZqPmbThsxJl4 = new ColumnGridDimensionViewModel(sxwT5hXmRS);
			if (!nH3s1RHCZqPmbThsxJl4.HnKHCRs3DkE() || !nH3s1RHCZqPmbThsxJl4.fNIHCJPuSor())
			{
				return "";
			}
			if (nH3s1RHCZqPmbThsxJl4.SelectedDimensionType == null)
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_NoDimTypeFound);
				return "";
			}
			nH3s1RHCZqPmbThsxJl4.CxZHCDys5t6();
			while (true)
			{
				IList<Reference> list;
				try
				{
					list = L9pT8Z9Tt6.Selection.PickObjects(ObjectType.Element, new ColumnSelectionFilter(), "Chọn các cột để dim (Nhấn ESC để thoát)");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
				if (list == null || list.Count == 0)
				{
					continue;
				}
				List<FamilyInstance> list2 = new List<FamilyInstance>();
				foreach (Reference item in list)
				{
					if (sxwT5hXmRS.GetElement(item) is FamilyInstance { Category: { } category } familyInstance && category.Id.bqynAg4Pog4() == -2001330)
					{
						list2.Add(familyInstance);
					}
				}
				if (list2.Count == 0)
				{
					TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_NoStructuralColumn);
					continue;
				}
				using Transaction transaction = new Transaction(sxwT5hXmRS, "Dimension Columns to Grid");
				transaction.Start();
				try
				{
					int num = 0;
					List<Grid> list3 = (from Grid x in new FilteredElementCollector(sxwT5hXmRS, ((Element)pkmTudX3Pp).Id).OfClass(typeof(Grid))
						where !x.IsCurved
						select x).ToList();
					if (list3.Count == 0)
					{
						list3 = (from Grid x in new FilteredElementCollector(sxwT5hXmRS).OfClass(typeof(Grid))
							where !x.IsCurved
							select x).ToList();
					}
					foreach (FamilyInstance item2 in list2)
					{
						num += K7vT6wCq9V(item2, list3, nH3s1RHCZqPmbThsxJl4);
					}
					transaction.Commit();
					if (num > 0)
					{
						TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedDimForColumns, num, list2.Count));
					}
					else
					{
						TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_NoDimCreatedCheckCol);
					}
				}
				catch (Exception ex2)
				{
					transaction.RollBack();
					TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_CannotCreateDim, ex2.Message));
				}
			}
		}
		catch (Exception ex3)
		{
			if (!(ex3 is Autodesk.Revit.Exceptions.OperationCanceledException))
			{
				return ex3.Message;
			}
		}
		return "";
	}

	private int K7vT6wCq9V(FamilyInstance familyInstance_0, List<Grid> list_0, ColumnGridDimensionViewModel columnGridDimensionViewModel_0)
	{
		int num = 0;
		XYZ xYZ = ((View)pkmTudX3Pp).RightDirection.Normalize();
		XYZ xYZ2 = ((View)pkmTudX3Pp).UpDirection.Normalize();
		ColumnGridDimensionViewModel.DimensionDirection selectedDirection = columnGridDimensionViewModel_0.SelectedDirection;
		double double_ = columnGridDimensionViewModel_0.DistanceToColumn.UkxndTOb2wG();
		double double_2 = columnGridDimensionViewModel_0.DistanceBetweenRows.UkxndTOb2wG();
		BoundingBoxXYZ boundingBoxXYZ_ = ((Element)familyInstance_0).get_BoundingBox((View)pkmTudX3Pp);
		BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
		double num2 = boundingBoxXYZ.Min.Z + (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) / 2.0;
		Log($"Processing Column {familyInstance_0.Id} at {uyDTfc1QwF(boundingBoxXYZ_)} (3D Z: {num2})");
		if (selectedDirection == ColumnGridDimensionViewModel.DimensionDirection.TopLeft || selectedDirection == ColumnGridDimensionViewModel.DimensionDirection.TopRight || selectedDirection == ColumnGridDimensionViewModel.DimensionDirection.All)
		{
			Log("  -> Executing Top Placement (X-axis measurement)");
			num += I14Tr3QuDm(familyInstance_0, list_0, xYZ, xYZ2, 1, double_, double_2, columnGridDimensionViewModel_0, num2);
		}
		if (selectedDirection == ColumnGridDimensionViewModel.DimensionDirection.LeftBottom || selectedDirection == ColumnGridDimensionViewModel.DimensionDirection.All)
		{
			Log("  -> Executing Bottom Placement (X-axis measurement)");
			num += I14Tr3QuDm(familyInstance_0, list_0, xYZ, xYZ2, -1, double_, double_2, columnGridDimensionViewModel_0, num2);
		}
		if (selectedDirection == ColumnGridDimensionViewModel.DimensionDirection.TopRight || selectedDirection == ColumnGridDimensionViewModel.DimensionDirection.LeftRight || selectedDirection == ColumnGridDimensionViewModel.DimensionDirection.All)
		{
			Log("  -> Executing Right Placement (Y-axis measurement)");
			num += I14Tr3QuDm(familyInstance_0, list_0, xYZ2, xYZ, 1, double_, double_2, columnGridDimensionViewModel_0, num2);
		}
		if (selectedDirection == ColumnGridDimensionViewModel.DimensionDirection.TopLeft || selectedDirection == ColumnGridDimensionViewModel.DimensionDirection.LeftBottom || selectedDirection == ColumnGridDimensionViewModel.DimensionDirection.LeftRight || selectedDirection == ColumnGridDimensionViewModel.DimensionDirection.All)
		{
			Log("  -> Executing Left Placement (Y-axis measurement)");
			num += I14Tr3QuDm(familyInstance_0, list_0, xYZ2, xYZ, -1, double_, double_2, columnGridDimensionViewModel_0, num2);
		}
		return num;
	}

	private int I14Tr3QuDm(FamilyInstance familyInstance_0, List<Grid> list_0, XYZ xyz_0, XYZ xyz_1, int int_0, double double_0, double double_1, ColumnGridDimensionViewModel columnGridDimensionViewModel_0, double double_2)
	{
		List<(Reference, XYZ)> list = Y9GTX6lHb2(familyInstance_0, xyz_0);
		Log($"     - Found column face refs: {list.Count}");
		(Grid, Line) tuple = skRT2xvN4Z(familyInstance_0, list_0, xyz_1);
		if (tuple.Item1 == null)
		{
			Log("     - Warning: No intersecting grid found!");
		}
		else
		{
			XYZ endPoint = tuple.Item2.GetEndPoint(0);
			list.Add((new Reference(tuple.Item1), endPoint));
			Log("     - Found nearest intersecting grid: " + tuple.Item1.Name);
		}
		if (list.Count >= 2)
		{
			var list2 = (from r in list
				select new
				{
					Ref = r.Item1,
					Pos = r.Item2.DotProduct(xyz_0)
				} into x
				orderby x.Pos
				select x).ToList();
			List<Reference> list3 = new List<Reference>();
			double num = double.MinValue;
			foreach (var item in list2)
			{
				if (Math.Abs(item.Pos - num) > 0.001)
				{
					list3.Add(item.Ref);
					num = item.Pos;
				}
			}
			Log($"     - Cleaned unique references: {list3.Count}");
			if (list3.Count >= 2)
			{
				ReferenceArray referenceArray = new ReferenceArray();
				foreach (Reference item2 in list3)
				{
					referenceArray.Append(item2);
				}
				BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)pkmTudX3Pp);
				if (boundingBoxXYZ != null)
				{
					pi6TIOmVhB(boundingBoxXYZ, xyz_1, out var double_3, out var double_4);
					double num2 = ((int_0 <= 0) ? double_3 : double_4) + (double)int_0 * double_0;
					XYZ xYZ = uyDTfc1QwF(boundingBoxXYZ);
					XYZ xYZ2 = new XYZ(xYZ.X - xYZ.DotProduct(xyz_1) * xyz_1.X + num2 * xyz_1.X, xYZ.Y - xYZ.DotProduct(xyz_1) * xyz_1.Y + num2 * xyz_1.Y, double_2);
					double num3 = Math.Abs(list2.Last().Pos - list2.First().Pos) + 5.0;
					if (!(num3 <= 500.0))
					{
						num3 = 10.0;
					}
					Line line = Line.CreateBound(xYZ2 - xyz_0 * num3, xYZ2 + xyz_0 * num3);
					Log($"     - Evaluating DimLine. Origin: {xYZ2}, Dir: {xyz_0}, Z: {double_2}");
					int num4 = 0;
					try
					{
						Dimension dimension = sxwT5hXmRS.Create.NewDimension((View)pkmTudX3Pp, line, referenceArray, columnGridDimensionViewModel_0.SelectedDimensionType);
						if (dimension != null)
						{
							Log($"     - Successfully created standard dimension {dimension.Id}. Checking visibility...");
							if (dimension.AreReferencesAvailable)
							{
								Log($"     - Dimension {dimension.Id} reports references are available.");
							}
							else
							{
								Log($"     - WARNING: Dimension {dimension.Id} reports AreReferencesAvailable = FALSE. Revit will hide it!");
							}
							try
							{
								ElementTransformUtils.MoveElement(sxwT5hXmRS, dimension.Id, new XYZ(0.001, 0.0, 0.0));
								ElementTransformUtils.MoveElement(sxwT5hXmRS, dimension.Id, new XYZ(-0.001, 0.0, 0.0));
							}
							catch
							{
							}
							num4++;
							if (columnGridDimensionViewModel_0.AutoMoveSmallDimText)
							{
								try
								{
									new DimensionTextOffsetHelper(dimension, columnGridDimensionViewModel_0.TextOffsetFactor).B1Bsn6xX9ev(columnGridDimensionViewModel_0.TextMoveThreshold);
								}
								catch
								{
								}
							}
						}
					}
					catch (Exception ex)
					{
						Log("     - Failed to create dim: " + ex.Message);
					}
					if (columnGridDimensionViewModel_0.CreateTotalDimension && list3.Count >= 3)
					{
						ReferenceArray referenceArray2 = new ReferenceArray();
						referenceArray2.Append(list3.First());
						referenceArray2.Append(list3.Last());
						double num5 = num2 + (double)int_0 * double_1;
						XYZ xYZ3 = new XYZ(xYZ.X - xYZ.DotProduct(xyz_1) * xyz_1.X + num5 * xyz_1.X, xYZ.Y - xYZ.DotProduct(xyz_1) * xyz_1.Y + num5 * xyz_1.Y, double_2);
						Line line2 = Line.CreateBound(xYZ3 - xyz_0 * num3, xYZ3 + xyz_0 * num3);
						try
						{
							Dimension dimension2 = sxwT5hXmRS.Create.NewDimension((View)pkmTudX3Pp, line2, referenceArray2, columnGridDimensionViewModel_0.SelectedDimensionType);
							if (dimension2 != null)
							{
								num4++;
								Log($"     - Successfully created Total dimension {dimension2.Id}");
							}
						}
						catch (Exception ex2)
						{
							Log("     - Failed to create total dim: " + ex2.Message);
						}
					}
					return num4;
				}
				return 0;
			}
			return 0;
		}
		Log("     - Aborting: Less than 2 total references.");
		return 0;
	}

	private List<(Reference, XYZ)> Y9GTX6lHb2(FamilyInstance familyInstance_0, XYZ xyz_0)
	{
		List<(Reference, XYZ)> list = new List<(Reference, XYZ)>();
		Options options = new Options
		{
			ComputeReferences = true,
			IncludeNonVisibleObjects = false
		};
		GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
		if (!(geometryElement == null))
		{
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid solid) || solid.Faces.Size <= 0)
				{
					if (!(item is GeometryInstance geometryInstance))
					{
						continue;
					}
					foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
					{
						if (item2 is Solid solid2 && solid2.Faces.Size > 0)
						{
							XBUT0MlA9r(solid2, xyz_0, list);
						}
					}
				}
				else
				{
					XBUT0MlA9r(solid, xyz_0, list);
				}
			}
			if (list.Count == 0)
			{
				Log("     - INFO: No visible faces found. Falling back to IncludeNonVisibleObjects = true");
				Options options2 = new Options
				{
					ComputeReferences = true,
					IncludeNonVisibleObjects = true
				};
				GeometryElement geometryElement2 = ((Element)familyInstance_0).get_Geometry(options2);
				if (geometryElement2 != null)
				{
					foreach (GeometryObject item3 in geometryElement2)
					{
						if (!(item3 is GeometryInstance geometryInstance2))
						{
							continue;
						}
						foreach (GeometryObject item4 in geometryInstance2.GetInstanceGeometry())
						{
							if (item4 is Solid solid3 && solid3.Faces.Size > 0)
							{
								XBUT0MlA9r(solid3, xyz_0, list);
							}
						}
					}
				}
			}
			return list;
		}
		Log($"     - Column geometry is NULL for {familyInstance_0.Id}");
		return list;
	}

	private void XBUT0MlA9r(Solid solid_0, XYZ xyz_0, List<(Reference, XYZ)> list_0)
	{
		foreach (Face face in solid_0.Faces)
		{
			if (face is PlanarFace { Reference: not null } planarFace)
			{
				XYZ xYZ = planarFace.FaceNormal.Normalize();
				if (!(Math.Abs(xYZ.Z) > 0.0001) && Math.Abs(xYZ.DotProduct(xyz_0)) > 0.9999)
				{
					list_0.Add((planarFace.Reference, planarFace.Origin));
				}
			}
		}
	}

	private (Grid, Line) skRT2xvN4Z(FamilyInstance familyInstance_0, List<Grid> list_0, XYZ xyz_0)
	{
		BoundingBoxXYZ boundingBoxXYZ_ = ((Element)familyInstance_0).get_BoundingBox((View)pkmTudX3Pp);
		XYZ xYZ = uyDTfc1QwF(boundingBoxXYZ_);
		Grid item = null;
		Line item2 = null;
		double num = double.MaxValue;
		foreach (Grid item3 in list_0)
		{
			IList<Curve> curvesInView = item3.GetCurvesInView(DatumExtentType.ViewSpecific, (View)pkmTudX3Pp);
			if (curvesInView == null || curvesInView.Count == 0)
			{
				curvesInView = item3.GetCurvesInView(DatumExtentType.Model, (View)pkmTudX3Pp);
			}
			if (curvesInView == null || curvesInView.Count == 0)
			{
				continue;
			}
			Line line = curvesInView.OfType<Line>().FirstOrDefault();
			if (line == null)
			{
				continue;
			}
			XYZ xYZ2 = line.Direction.Normalize();
			if (!(Math.Abs(xYZ2.DotProduct(xyz_0)) < 0.95))
			{
				XYZ endPoint = line.GetEndPoint(0);
				double length = (xYZ - endPoint).CrossProduct(xYZ2).GetLength();
				if (length < num)
				{
					num = length;
					item = item3;
					item2 = line;
				}
			}
		}
		return (item, item2);
	}

	private XYZ uyDTfc1QwF(BoundingBoxXYZ boundingBoxXYZ_0)
	{
		if (boundingBoxXYZ_0 == null)
		{
			return XYZ.Zero;
		}
		XYZ xYZ = boundingBoxXYZ_0.Transform.OfPoint(boundingBoxXYZ_0.Min);
		XYZ xYZ2 = boundingBoxXYZ_0.Transform.OfPoint(boundingBoxXYZ_0.Max);
		return (xYZ + xYZ2) / 2.0;
	}

	private void pi6TIOmVhB(BoundingBoxXYZ boundingBoxXYZ_0, XYZ xyz_0, out double double_0, out double double_1)
	{
		double_1 = double.MinValue;
		double_0 = double.MaxValue;
		if (boundingBoxXYZ_0 == null)
		{
			return;
		}
		Transform transform = boundingBoxXYZ_0.Transform;
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				for (int k = 0; k < 2; k++)
				{
					XYZ point = new XYZ((i == 0) ? boundingBoxXYZ_0.Min.X : boundingBoxXYZ_0.Max.X, (j != 0) ? boundingBoxXYZ_0.Max.Y : boundingBoxXYZ_0.Min.Y, (k == 0) ? boundingBoxXYZ_0.Min.Z : boundingBoxXYZ_0.Max.Z);
					double num = transform.OfPoint(point).DotProduct(xyz_0);
					if (!(num <= double_1))
					{
						double_1 = num;
					}
					if (!(num >= double_0))
					{
						double_0 = num;
					}
				}
			}
		}
	}

	private double BSvTyECCF7(BoundingBoxXYZ boundingBoxXYZ_0)
	{
		double num = ((View)pkmTudX3Pp).Origin.Z;
		if (((View)pkmTudX3Pp).SketchPlane == null)
		{
			if (((View)pkmTudX3Pp).GenLevel != null)
			{
				num = ((View)pkmTudX3Pp).GenLevel.Elevation;
			}
		}
		else
		{
			num = ((View)pkmTudX3Pp).SketchPlane.GetPlane().Origin.Z;
		}
		if (boundingBoxXYZ_0 != null)
		{
			XYZ xYZ = boundingBoxXYZ_0.Transform.OfPoint(boundingBoxXYZ_0.Min);
			XYZ xYZ2 = boundingBoxXYZ_0.Transform.OfPoint(boundingBoxXYZ_0.Max);
			double num2 = (xYZ.Z + xYZ2.Z) / 2.0;
			if (!(Math.Abs(num2 - num) <= 1.0))
			{
				num = num2;
			}
		}
		return num;
	}

	public string XCETSa74Hy()
	{
		try
		{
			Log("=== Started RunRowDimension ===");
			ColumnGridDimensionViewModel nH3s1RHCZqPmbThsxJl4 = new ColumnGridDimensionViewModel(sxwT5hXmRS);
			if (!nH3s1RHCZqPmbThsxJl4.HnKHCRs3DkE() || !nH3s1RHCZqPmbThsxJl4.fNIHCJPuSor())
			{
				return "";
			}
			if (nH3s1RHCZqPmbThsxJl4.SelectedDimensionType == null)
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_NoDimTypeFound);
				return "";
			}
			nH3s1RHCZqPmbThsxJl4.CxZHCDys5t6();
			while (true)
			{
				IList<Reference> list;
				try
				{
					list = L9pT8Z9Tt6.Selection.PickObjects(ObjectType.Element, new ColumnSelectionFilter(), "Chon day cot de dim (Nhan ESC de thoat)");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
				if (list == null || list.Count == 0)
				{
					continue;
				}
				List<FamilyInstance> list2 = new List<FamilyInstance>();
				foreach (Reference item in list)
				{
					if (sxwT5hXmRS.GetElement(item) is FamilyInstance { Category: { } category } familyInstance && category.Id.bqynAg4Pog4() == -2001330)
					{
						list2.Add(familyInstance);
					}
				}
				if (list2.Count != 0)
				{
					using Transaction transaction = new Transaction(sxwT5hXmRS, "Dim Continuous Columns");
					transaction.Start();
					try
					{
						if (!g3LTWs3mXU(list2, nH3s1RHCZqPmbThsxJl4))
						{
							transaction.RollBack();
						}
						else
						{
							transaction.Commit();
						}
					}
					catch (Exception ex2)
					{
						transaction.RollBack();
						TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_CannotCreateDim, ex2.Message));
					}
				}
				else
				{
					TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_NoStructuralColumn);
				}
			}
		}
		catch (Exception ex3)
		{
			if (!(ex3 is Autodesk.Revit.Exceptions.OperationCanceledException))
			{
				return ex3.Message;
			}
		}
		return "";
	}

	private bool g3LTWs3mXU(List<FamilyInstance> list_0, ColumnGridDimensionViewModel columnGridDimensionViewModel_0)
	{
		List<Grid> list = (from Grid grid in new FilteredElementCollector(sxwT5hXmRS, ((Element)pkmTudX3Pp).Id).OfClass(typeof(Grid))
			where !grid.IsCurved
			select grid).ToList();
		if (list.Count == 0)
		{
			list = (from Grid grid in new FilteredElementCollector(sxwT5hXmRS).OfClass(typeof(Grid))
				where !grid.IsCurved
				select grid).ToList();
		}
		List<(Grid, Line, double)> list2 = new List<(Grid, Line, double)>();
		List<(Grid, Line, double)> list3 = new List<(Grid, Line, double)>();
		foreach (Grid item3 in list)
		{
			Line line = item3.Curve as Line;
			if (!(line == null))
			{
				XYZ xYZ = line.Direction.Normalize();
				if (!(Math.Abs(xYZ.X) < Math.Abs(xYZ.Y)))
				{
					list3.Add((item3, line, line.GetEndPoint(0).Y));
				}
				else
				{
					list2.Add((item3, line, line.GetEndPoint(0).X));
				}
			}
		}
		List<nZNaXpTvvpUlLpfsLWi8> list4 = new List<nZNaXpTvvpUlLpfsLWi8>();
		foreach (FamilyInstance item4 in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ_ = ((Element)item4).get_BoundingBox((View)pkmTudX3Pp);
			XYZ center = uyDTfc1QwF(boundingBoxXYZ_);
			List<(Reference, XYZ)> hFaces = Y9GTX6lHb2(item4, ((View)pkmTudX3Pp).RightDirection.Normalize());
			List<(Reference, XYZ)> vFaces = Y9GTX6lHb2(item4, ((View)pkmTudX3Pp).UpDirection.Normalize());
			list4.Add(new nZNaXpTvvpUlLpfsLWi8
			{
				Column = item4,
				Center = center,
				HFaces = hFaces,
				VFaces = vFaces
			});
		}
		double num = list4.Min((nZNaXpTvvpUlLpfsLWi8 c) => c.Center.X);
		double num2 = list4.Max((nZNaXpTvvpUlLpfsLWi8 c) => c.Center.X);
		double num3 = list4.Min((nZNaXpTvvpUlLpfsLWi8 c) => c.Center.Y);
		double num4 = list4.Max((nZNaXpTvvpUlLpfsLWi8 c) => c.Center.Y);
		bool flag = num2 - num > num4 - num3;
		List<Reference> list5 = new List<Reference>();
		XYZ basisX = XYZ.BasisX;
		XYZ basisY = XYZ.BasisY;
		double num5 = 0.0;
		XYZ zero = XYZ.Zero;
		if (!flag)
		{
			Dictionary<ElementId, Grid> dictionary = new Dictionary<ElementId, Grid>();
			List<(double, Reference)> list6 = new List<(double, Reference)>();
			double x = list4.Average((nZNaXpTvvpUlLpfsLWi8 c) => c.Center.X);
			double num6 = 6.561679790026247;
			foreach (nZNaXpTvvpUlLpfsLWi8 hk1TvXVRGad in list4)
			{
				if (list3.Count > 0)
				{
					(Grid, Line, double) tuple = list3.OrderBy(((Grid grid, Line line, double y) g) => Math.Abs(g.y - hk1TvXVRGad.Center.Y)).First();
					if (Math.Abs(tuple.Item3 - hk1TvXVRGad.Center.Y) < num6)
					{
						dictionary[tuple.Item1.Id] = tuple.Item1;
					}
				}
				foreach (var vFace in hk1TvXVRGad.VFaces)
				{
					list6.Add((vFace.Pt.Y, vFace.Ref));
				}
			}
			List<(double, string, Reference)> list7 = new List<(double, string, Reference)>();
			foreach (KeyValuePair<ElementId, Grid> item5 in dictionary)
			{
				Grid value = item5.Value;
				Line line2 = value.Curve as Line;
				double item = ((!(line2 != null)) ? 0.0 : line2.GetEndPoint(0).Y);
				list7.Add((item, "grid", new Reference(value)));
			}
			foreach (var item6 in list6)
			{
				bool flag2 = false;
				foreach (KeyValuePair<ElementId, Grid> item7 in dictionary)
				{
					Line line3 = item7.Value.Curve as Line;
					if (line3 != null)
					{
						double y = line3.GetEndPoint(0).Y;
						if (!(Math.Abs(item6.Item1 - y) >= 5.0 / 762.0))
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					list7.Add((item6.Item1, "face", item6.Item2));
				}
			}
			list7 = list7.OrderBy(((double Pos, string Type, Reference Ref) r) => r.Pos).ToList();
			double num7 = double.MinValue;
			foreach (var item8 in list7)
			{
				if (num7 == double.MinValue || !(Math.Abs(item8.Item1 - num7) < 5.0 / 762.0))
				{
					list5.Add(item8.Item3);
					(num7, _, _) = item8;
				}
			}
			if (list5.Count < 2)
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, "Khong du diem tham chieu de Dim.");
				return false;
			}
			XYZ xYZ2 = XYZ.BasisX;
			if (dictionary.Count > 0)
			{
				Line line4 = dictionary.Values.First().Curve as Line;
				if (line4 != null)
				{
					xYZ2 = line4.Direction.Normalize();
				}
			}
			basisX = new XYZ(0.0 - xYZ2.Y, xYZ2.X, 0.0).Normalize();
			basisY = xYZ2.Normalize();
			num5 = num4 - num3 + 13.123359580052494;
			zero = new XYZ(x, (num3 + num4) / 2.0, BSvTyECCF7(null));
		}
		else
		{
			Dictionary<ElementId, Grid> dictionary2 = new Dictionary<ElementId, Grid>();
			List<(double, Reference)> list8 = new List<(double, Reference)>();
			double y2 = list4.Average((nZNaXpTvvpUlLpfsLWi8 c) => c.Center.Y);
			double num8 = 6.561679790026247;
			foreach (nZNaXpTvvpUlLpfsLWi8 ajUTv6NJeFS in list4)
			{
				if (list2.Count > 0)
				{
					(Grid, Line, double) tuple3 = list2.OrderBy(((Grid grid, Line line, double x) g) => Math.Abs(g.x - ajUTv6NJeFS.Center.X)).First();
					if (Math.Abs(tuple3.Item3 - ajUTv6NJeFS.Center.X) < num8)
					{
						dictionary2[tuple3.Item1.Id] = tuple3.Item1;
					}
				}
				foreach (var hFace in ajUTv6NJeFS.HFaces)
				{
					list8.Add((hFace.Pt.X, hFace.Ref));
				}
			}
			List<(double, string, Reference)> list9 = new List<(double, string, Reference)>();
			foreach (KeyValuePair<ElementId, Grid> item9 in dictionary2)
			{
				Grid value2 = item9.Value;
				Line line5 = value2.Curve as Line;
				double item2 = ((!(line5 != null)) ? 0.0 : line5.GetEndPoint(0).X);
				list9.Add((item2, "grid", new Reference(value2)));
			}
			foreach (var item10 in list8)
			{
				bool flag3 = false;
				foreach (KeyValuePair<ElementId, Grid> item11 in dictionary2)
				{
					Line line6 = item11.Value.Curve as Line;
					if (line6 != null)
					{
						double x2 = line6.GetEndPoint(0).X;
						if (!(Math.Abs(item10.Item1 - x2) >= 5.0 / 762.0))
						{
							flag3 = true;
							break;
						}
					}
				}
				if (!flag3)
				{
					list9.Add((item10.Item1, "face", item10.Item2));
				}
			}
			list9 = list9.OrderBy(((double Pos, string Type, Reference Ref) r) => r.Pos).ToList();
			double num9 = double.MinValue;
			foreach (var item12 in list9)
			{
				if (num9 == double.MinValue || !(Math.Abs(item12.Item1 - num9) < 5.0 / 762.0))
				{
					list5.Add(item12.Item3);
					(num9, _, _) = item12;
				}
			}
			if (list5.Count < 2)
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, "Khong du diem tham chieu de Dim.");
				return false;
			}
			XYZ xYZ3 = XYZ.BasisY;
			if (dictionary2.Count > 0)
			{
				Line line7 = dictionary2.Values.First().Curve as Line;
				if (line7 != null)
				{
					xYZ3 = line7.Direction.Normalize();
				}
			}
			basisX = new XYZ(xYZ3.Y, 0.0 - xYZ3.X, 0.0).Normalize();
			basisY = xYZ3.Normalize();
			num5 = num2 - num + 13.123359580052494;
			zero = new XYZ((num + num2) / 2.0, y2, BSvTyECCF7(null));
		}
		double num10 = columnGridDimensionViewModel_0.DistanceToColumn.UkxndTOb2wG();
		XYZ xYZ4 = zero + basisY * num10;
		Line line8 = Line.CreateBound(xYZ4 - basisX * (num5 / 2.0), xYZ4 + basisX * (num5 / 2.0));
		ReferenceArray referenceArray = new ReferenceArray();
		foreach (Reference item13 in list5)
		{
			referenceArray.Append(item13);
		}
		Dimension dimension = sxwT5hXmRS.Create.NewDimension((View)pkmTudX3Pp, line8, referenceArray, columnGridDimensionViewModel_0.SelectedDimensionType);
		if (dimension != null)
		{
			try
			{
				ElementTransformUtils.MoveElement(sxwT5hXmRS, dimension.Id, new XYZ(0.001, 0.0, 0.0));
				ElementTransformUtils.MoveElement(sxwT5hXmRS, dimension.Id, new XYZ(-0.001, 0.0, 0.0));
			}
			catch
			{
			}
			if (columnGridDimensionViewModel_0.AutoMoveSmallDimText)
			{
				try
				{
					new DimensionTextOffsetHelper(dimension, columnGridDimensionViewModel_0.TextOffsetFactor).B1Bsn6xX9ev(columnGridDimensionViewModel_0.TextMoveThreshold);
				}
				catch
				{
				}
			}
		}
		if (columnGridDimensionViewModel_0.CreateTotalDimension && list5.Count >= 3)
		{
			ReferenceArray referenceArray2 = new ReferenceArray();
			referenceArray2.Append(list5.First());
			referenceArray2.Append(list5.Last());
			double num11 = columnGridDimensionViewModel_0.DistanceBetweenRows.UkxndTOb2wG();
			XYZ xYZ5 = xYZ4 + basisY * num11;
			Line line9 = Line.CreateBound(xYZ5 - basisX * (num5 / 2.0), xYZ5 + basisX * (num5 / 2.0));
			try
			{
				sxwT5hXmRS.Create.NewDimension((View)pkmTudX3Pp, line9, referenceArray2, columnGridDimensionViewModel_0.SelectedDimensionType);
			}
			catch
			{
			}
		}
		return true;
	}

	internal static bool oFnPXyh8cdCVV3rDibH9()
	{
		return hX3FvLh8NDmJS2D0PWV1 == null;
	}
}

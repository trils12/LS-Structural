using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class MergeDimensionViewModel : ObservableObject
{
	private readonly UIDocument ncYHiG1ZTDK;

	private readonly Document wJ7HihpqHRK;

	internal static object fArDq9wxXShI0XFerRFk;

	public MergeDimensionViewModel(UIDocument uidocument_1, Document document_1)
	{
		ncYHiG1ZTDK = uidocument_1;
		wJ7HihpqHRK = document_1;
		l1wHiPII9NG();
	}

	private void l1wHiPII9NG()
	{
		SelectionPromptBanner.Show("GOP DIM LIEN TUC", "Keo chuot quet chon vung chua cac Dimension can gop...", "Nhan ESC de ket thuc");
		try
		{
			while (true)
			{
				try
				{
					PickedBox pickedBox = ncYHiG1ZTDK.Selection.PickBox(PickBoxStyle.Enclosing, "Keo de chon cac Dimension can gop (ESC de thoat)");
					if (pickedBox == null)
					{
						break;
					}
					Autodesk.Revit.DB.View activeView = wJ7HihpqHRK.ActiveView;
					Plane plane;
					object obj;
					if (activeView != null)
					{
						plane = activeView.SketchPlane?.GetPlane();
						if (plane == null)
						{
							obj = null;
						}
						else
						{
							obj = plane.XVec;
							if (obj != null)
							{
								goto IL_0076;
							}
						}
						obj = activeView.RightDirection ?? XYZ.BasisX;
						goto IL_0076;
					}
					MessageBox.Show(Strings.Common_Msg_CannotDetermineCurrentView, Strings.Common_Dialog_Notice, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					continue;
					IL_0094:
					object obj2;
					XYZ xYZ = (XYZ)obj2;
					XYZ xYZ2;
					(double, double) tuple = ktuHiBnHFEK(pickedBox.Min, xYZ2, xYZ);
					double item = tuple.Item1;
					double item2 = tuple.Item2;
					(double, double) tuple2 = ktuHiBnHFEK(pickedBox.Max, xYZ2, xYZ);
					double item3 = tuple2.Item1;
					double item4 = tuple2.Item2;
					double num = Math.Min(item, item3);
					double num2 = Math.Max(item, item3);
					double num3 = Math.Min(item2, item4);
					double num4 = Math.Max(item2, item4);
					List<Dimension> list = (from Dimension d in new FilteredElementCollector(wJ7HihpqHRK, activeView.Id).OfClass(typeof(Dimension))
						where !(d is SpotDimension) && d.NumberOfSegments > 0
						select d).ToList();
					List<(Dimension, int, int)> list2 = new List<(Dimension, int, int)>();
					foreach (Dimension item7 in list)
					{
						List<int> list3 = new List<int>();
						for (int num5 = 0; num5 < item7.NumberOfSegments; num5++)
						{
							DimensionSegment dimensionSegment = item7.Segments.get_Item(num5);
							if (dimensionSegment != null)
							{
								var (num6, num7) = ktuHiBnHFEK(dimensionSegment.Origin, xYZ2, xYZ);
								if (!(num6 < num - 1E-06) && num6 <= num2 + 1E-06 && num7 >= num3 - 1E-06 && num7 <= num4 + 1E-06)
								{
									list3.Add(num5);
								}
							}
						}
						if (list3.Count != 0)
						{
							int item5 = list3.Min();
							int item6 = list3.Max();
							list2.Add((item7, item5, item6));
						}
					}
					List<Dimension> list4 = (from Dimension d in new FilteredElementCollector(wJ7HihpqHRK, activeView.Id).OfClass(typeof(Dimension))
						where !(d is SpotDimension) && d.NumberOfSegments == 0
						select d).ToList();
					List<Dimension> list5 = new List<Dimension>();
					foreach (Dimension item8 in list4)
					{
						var (num8, num9) = ktuHiBnHFEK(item8.Origin, xYZ2, xYZ);
						if (num8 >= num - 1E-06 && num8 <= num2 + 1E-06 && num9 >= num3 - 1E-06 && num9 <= num4 + 1E-06)
						{
							list5.Add(item8);
						}
					}
					if (list2.Count != 0 || list5.Count >= 2)
					{
						using Transaction transaction = new Transaction(wJ7HihpqHRK, Strings.Common_Msg_MergeDimension);
						transaction.Start();
						foreach (var item9 in list2)
						{
							wNVHiRwmRJH(activeView, item9.Item1, item9.Item2, item9.Item3);
						}
						if (list5.Count >= 2)
						{
							OTlHivQMoT1(activeView, list5, xYZ2, xYZ);
						}
						transaction.Commit();
					}
					else
					{
						MessageBox.Show(Strings.Common_Msg_NoDimInScanArea, Strings.Common_Dialog_Notice, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					continue;
					IL_0076:
					xYZ2 = (XYZ)obj;
					if (plane != null)
					{
						obj2 = plane.YVec;
						if (obj2 != null)
						{
							goto IL_0094;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = activeView.UpDirection ?? XYZ.BasisY;
					goto IL_0094;
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
				catch (Exception ex2)
				{
					MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message), Strings.Common_Dialog_Notice, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	private void wNVHiRwmRJH(Autodesk.Revit.DB.View view_0, Dimension dimension_0, int int_0, int int_1)
	{
		ReferenceArray references = dimension_0.References;
		if (references == null || references.Size < 2)
		{
			return;
		}
		Line line = dimension_0.Curve as Line;
		if (line == null)
		{
			return;
		}
		DimensionType dimensionType = dimension_0.DimensionType;
		int size = references.Size;
		if (int_0 < 0 || int_1 >= size - 1 || int_0 > int_1)
		{
			return;
		}
		ReferenceArray referenceArray = new ReferenceArray();
		for (int i = 0; i <= int_0 && i < size; i++)
		{
			Reference reference = RbwHiJQBJXF(references.get_Item(i));
			if (reference != null)
			{
				referenceArray.Append(reference);
			}
		}
		if (int_1 + 1 < size)
		{
			Reference reference2 = RbwHiJQBJXF(references.get_Item(int_1 + 1));
			if (reference2 != null)
			{
				referenceArray.Append(reference2);
			}
		}
		for (int j = int_1 + 2; j < size; j++)
		{
			Reference reference3 = RbwHiJQBJXF(references.get_Item(j));
			if (reference3 != null)
			{
				referenceArray.Append(reference3);
			}
		}
		if (referenceArray.Size >= 2)
		{
			VilHibqhryy(view_0, line, referenceArray, dimensionType);
		}
		wJ7HihpqHRK.Delete(dimension_0.Id);
	}

	private Reference RbwHiJQBJXF(Reference reference_0)
	{
		if (reference_0 != null)
		{
			try
			{
				Element element = wJ7HihpqHRK.GetElement(reference_0);
				if (element != null && element.IsValidObject)
				{
					if (element is Grid || element is Level || element is ReferencePlane)
					{
						return new Reference(element);
					}
					return reference_0;
				}
				return null;
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private ReferenceArray xiLHiDrmtGs(Autodesk.Revit.DB.View view_0, ReferenceArray referenceArray_0, int int_0, int int_1)
	{
		ReferenceArray referenceArray = new ReferenceArray();
		for (int i = int_0; i < int_1 && i < referenceArray_0.Size; i++)
		{
			Reference reference = RbwHiJQBJXF(referenceArray_0.get_Item(i));
			if (reference != null)
			{
				referenceArray.Append(reference);
			}
		}
		return referenceArray;
	}

	private void VilHibqhryy(Autodesk.Revit.DB.View view_0, Line line_0, ReferenceArray referenceArray_0, DimensionType dimensionType_0)
	{
		if (referenceArray_0 == null || referenceArray_0.Size < 2 || line_0 == null)
		{
			return;
		}
		try
		{
			Dimension dimension = wJ7HihpqHRK.Create.NewDimension(view_0, line_0, referenceArray_0);
			if (dimension != null && dimension.IsValidObject && dimensionType_0 != null)
			{
				dimension.DimensionType = dimensionType_0;
			}
		}
		catch
		{
		}
	}

	private void OTlHivQMoT1(Autodesk.Revit.DB.View view_0, List<Dimension> list_0, XYZ xyz_0, XYZ xyz_1)
	{
		List<Dimension> list = list_0.OrderBy((Dimension d) => ktuHiBnHFEK(d.Origin, xyz_0, xyz_1).Item1).ToList();
		if (list.Count < 2)
		{
			return;
		}
		Dimension dimension = list.First();
		Dimension dimension2 = list.Last();
		Reference reference = RbwHiJQBJXF(dimension.References.get_Item(0));
		Reference reference2 = RbwHiJQBJXF(dimension2.References.get_Item(dimension2.References.Size - 1));
		Line line = dimension.Curve as Line;
		DimensionType dimensionType = dimension.DimensionType;
		if (!(line != null) || reference == null || reference2 == null)
		{
			return;
		}
		ReferenceArray referenceArray = new ReferenceArray();
		referenceArray.Append(reference);
		referenceArray.Append(reference2);
		VilHibqhryy(view_0, line, referenceArray, dimensionType);
		foreach (Dimension item in list)
		{
			wJ7HihpqHRK.Delete(item.Id);
		}
	}

	private static (double, double) ktuHiBnHFEK(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double item = xyz_0.DotProduct(xyz_1);
		double item2 = xyz_0.DotProduct(xyz_2);
		return (item, item2);
	}

	internal static bool NZho4owx0LC7HAOYW70W()
	{
		return fArDq9wxXShI0XFerRFk == null;
	}
}

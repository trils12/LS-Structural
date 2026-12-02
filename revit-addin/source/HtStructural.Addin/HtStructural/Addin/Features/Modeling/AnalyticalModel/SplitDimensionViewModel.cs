using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class SplitDimensionViewModel : ObservableObject
{
	private class rG9JVTZCDmLDNNgNhClj
	{
		[CompilerGenerated]
		private Reference TEVZCbd3HDX;

		[CompilerGenerated]
		private XYZ feMZCvkiO7Z;

		private static object AFUnqQXjz92PwqljJM03;

		public Reference Ref
		{
			[CompilerGenerated]
			get
			{
				return TEVZCbd3HDX;
			}
			[CompilerGenerated]
			set
			{
				TEVZCbd3HDX = value;
			}
		}

		public XYZ Pt
		{
			[CompilerGenerated]
			get
			{
				return feMZCvkiO7Z;
			}
			[CompilerGenerated]
			set
			{
				feMZCvkiO7Z = value;
			}
		}

		internal static bool VAZi54XNVW40o40Nl3wQ()
		{
			return AFUnqQXjz92PwqljJM03 == null;
		}
	}

	private readonly UIDocument sGXHiS1oNxZ;

	private readonly Document b7hHiW3PLTh;

	private static object lolVxOwxf3nC6WIjN12c;

	public SplitDimensionViewModel(UIDocument uidocument_1, Document document_1)
	{
		sGXHiS1oNxZ = uidocument_1;
		b7hHiW3PLTh = document_1;
		XYYHi6qeaHZ();
	}

	private void XYYHi6qeaHZ()
	{
		SelectionPromptBanner.Show("CẮT DIM THÀNH ĐOẠN RỜI", "Kéo chuột quét chọn vùng chứa các chuỗi Dimension cần cắt...", "Nhấn ESC để kết thúc");
		try
		{
			while (true)
			{
				try
				{
					PickedBox pickedBox = sGXHiS1oNxZ.Selection.PickBox(PickBoxStyle.Enclosing, "Kéo để chọn các Dimension cần cắt (ESC để thoát)");
					if (pickedBox == null)
					{
						break;
					}
					Autodesk.Revit.DB.View activeView = b7hHiW3PLTh.ActiveView;
					if (activeView == null)
					{
						MessageBox.Show(Strings.Common_Msg_CannotDetermineCurrentView, Strings.Common_Dialog_Notice, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						continue;
					}
					Plane plane = activeView.SketchPlane?.GetPlane();
					object obj;
					if (plane != null)
					{
						obj = plane.XVec;
						if (obj != null)
						{
							goto IL_007d;
						}
					}
					else
					{
						obj = null;
					}
					obj = activeView.RightDirection ?? XYZ.BasisX;
					goto IL_007d;
					IL_007d:
					XYZ xyz_ = (XYZ)obj;
					object obj2;
					if (plane != null)
					{
						obj2 = plane.YVec;
						if (obj2 != null)
						{
							goto IL_009d;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = activeView.UpDirection ?? XYZ.BasisY;
					goto IL_009d;
					IL_009d:
					XYZ xyz_2 = (XYZ)obj2;
					(double, double) tuple = slFHifZSAJI(pickedBox.Min, xyz_, xyz_2);
					double item = tuple.Item1;
					double item2 = tuple.Item2;
					(double, double) tuple2 = slFHifZSAJI(pickedBox.Max, xyz_, xyz_2);
					double item3 = tuple2.Item1;
					double item4 = tuple2.Item2;
					double num = Math.Min(item, item3);
					double num2 = Math.Max(item, item3);
					double num3 = Math.Min(item2, item4);
					double num4 = Math.Max(item2, item4);
					List<Dimension> list = (from Dimension dimension_0 in new FilteredElementCollector(b7hHiW3PLTh, activeView.Id).OfClass(typeof(Dimension))
						where eEdHiILl0w5(dimension_0) && dimension_0.NumberOfSegments > 0
						select dimension_0).ToList();
					List<Dimension> list2 = new List<Dimension>();
					foreach (Dimension item5 in list)
					{
						List<rG9JVTZCDmLDNNgNhClj> list3 = icsHiXrnaib(item5);
						bool flag = false;
						foreach (rG9JVTZCDmLDNNgNhClj item6 in list3)
						{
							var (num5, num6) = slFHifZSAJI(item6.Pt, xyz_, xyz_2);
							if (num5 >= num - 1E-06 && num5 <= num2 + 1E-06 && num6 >= num3 - 1E-06 && !(num6 > num4 + 1E-06))
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							list2.Add(item5);
						}
					}
					if (list2.Count == 0)
					{
						MessageBox.Show("Không tìm thấy chuỗi Dimension nào trong vùng quét.", Strings.Common_Dialog_Notice, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						continue;
					}
					using Transaction transaction = new Transaction(b7hHiW3PLTh, "Cat Chuoi Dim");
					transaction.Start();
					foreach (Dimension item7 in list2)
					{
						Line line = item7.Curve as Line;
						if (line == null)
						{
							continue;
						}
						int numberOfSegments = item7.NumberOfSegments;
						List<rG9JVTZCDmLDNNgNhClj> list4 = icsHiXrnaib(item7);
						if (list4.Count < 2)
						{
							continue;
						}
						List<int> list5 = new List<int>();
						for (int num7 = 0; num7 < list4.Count; num7++)
						{
							var (num8, num9) = slFHifZSAJI(list4[num7].Pt, xyz_, xyz_2);
							if (!(num8 < num - 1E-06) && num8 <= num2 + 1E-06 && num9 >= num3 - 1E-06 && num9 <= num4 + 1E-06)
							{
								list5.Add(num7);
							}
						}
						HashSet<int> hashSet = new HashSet<int> { 0, numberOfSegments };
						foreach (int item8 in list5)
						{
							if (item8 > 0 && item8 < numberOfSegments)
							{
								hashSet.Add(item8);
							}
						}
						if (hashSet.Count <= 2)
						{
							continue;
						}
						List<int> list6 = hashSet.OrderBy((int x) => x).ToList();
						for (int num10 = 0; num10 < list6.Count - 1; num10++)
						{
							int num11 = list6[num10];
							int num12 = list6[num10 + 1];
							ReferenceArray referenceArray = new ReferenceArray();
							for (int num13 = num11; num13 <= num12; num13++)
							{
								Reference reference = IyuHi0mh7lX(list4[num13].Ref);
								if (reference != null)
								{
									referenceArray.Append(reference);
								}
							}
							if (referenceArray.Size >= 2)
							{
								XYZ pt = list4[num11].Pt;
								XYZ pt2 = list4[num12].Pt;
								XYZ xYZ = ddLHircMFAW(pt, line);
								XYZ xYZ2 = ddLHircMFAW(pt2, line);
								Line line2 = null;
								line2 = ((!(xYZ.DistanceTo(xYZ2) > 0.001)) ? line : Line.CreateBound(xYZ, xYZ2));
								MqYHi2tE6Ck(activeView, line2, referenceArray, item7.DimensionType);
							}
						}
						try
						{
							b7hHiW3PLTh.Delete(item7.Id);
						}
						catch
						{
						}
					}
					transaction.Commit();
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

	private static XYZ ddLHircMFAW(XYZ xyz_0, Line line_0)
	{
		XYZ origin = line_0.Origin;
		XYZ xYZ = line_0.Direction.Normalize();
		double num = (xyz_0 - origin).DotProduct(xYZ);
		return origin + num * xYZ;
	}

	private List<rG9JVTZCDmLDNNgNhClj> icsHiXrnaib(Dimension dimension_0)
	{
		List<rG9JVTZCDmLDNNgNhClj> list = new List<rG9JVTZCDmLDNNgNhClj>();
		ReferenceArray references = dimension_0.References;
		if (references == null || references.Size < 2)
		{
			return list;
		}
		Line line = dimension_0.Curve as Line;
		if (!(line == null))
		{
			XYZ xYZ = line.Direction.Normalize();
			if (dimension_0.NumberOfSegments != 0)
			{
				int numberOfSegments = dimension_0.NumberOfSegments;
				double[] array = new double[numberOfSegments];
				for (int i = 0; i < numberOfSegments; i++)
				{
					DimensionSegment dimensionSegment = dimension_0.Segments.get_Item(i);
					array[i] = dimensionSegment.Value.GetValueOrDefault();
				}
				double[] array2 = new double[numberOfSegments + 1];
				array2[0] = 0.0;
				for (int j = 0; j < numberOfSegments; j++)
				{
					array2[j + 1] = array2[j] + array[j];
				}
				XYZ zero = XYZ.Zero;
				int num = 0;
				for (int k = 0; k < numberOfSegments; k++)
				{
					XYZ xYZ2 = ddLHircMFAW(dimension_0.Segments.get_Item(k).Origin, line);
					double num2 = array2[k] + 0.5 * array[k];
					XYZ xYZ3 = xYZ2 - num2 * xYZ;
					zero += xYZ3;
					num++;
				}
				XYZ xYZ4 = zero / num;
				for (int l = 0; l <= numberOfSegments; l++)
				{
					XYZ pt = xYZ4 + array2[l] * xYZ;
					list.Add(new rG9JVTZCDmLDNNgNhClj
					{
						Ref = references.get_Item(l),
						Pt = pt
					});
				}
			}
			else
			{
				double valueOrDefault = dimension_0.Value.GetValueOrDefault();
				XYZ xYZ5 = ddLHircMFAW(dimension_0.Origin, line);
				XYZ pt2 = xYZ5 - 0.5 * valueOrDefault * xYZ;
				XYZ pt3 = xYZ5 + 0.5 * valueOrDefault * xYZ;
				list.Add(new rG9JVTZCDmLDNNgNhClj
				{
					Ref = references.get_Item(0),
					Pt = pt2
				});
				list.Add(new rG9JVTZCDmLDNNgNhClj
				{
					Ref = references.get_Item(1),
					Pt = pt3
				});
			}
			return list;
		}
		return list;
	}

	private Reference IyuHi0mh7lX(Reference reference_0)
	{
		if (reference_0 == null)
		{
			return null;
		}
		try
		{
			Element element = b7hHiW3PLTh.GetElement(reference_0);
			if (element != null && element.IsValidObject)
			{
				if (!(element is Grid) && !(element is Level) && !(element is ReferencePlane))
				{
					return reference_0;
				}
				return new Reference(element);
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private void MqYHi2tE6Ck(Autodesk.Revit.DB.View view_0, Line line_0, ReferenceArray referenceArray_0, DimensionType dimensionType_0)
	{
		if (referenceArray_0 == null || referenceArray_0.Size < 2 || line_0 == null)
		{
			return;
		}
		try
		{
			Dimension dimension = b7hHiW3PLTh.Create.NewDimension(view_0, line_0, referenceArray_0);
			if (dimension != null && dimension.IsValidObject && dimensionType_0 != null)
			{
				dimension.DimensionType = dimensionType_0;
			}
		}
		catch
		{
		}
	}

	private static (double, double) slFHifZSAJI(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double item = xyz_0.DotProduct(xyz_1);
		double item2 = xyz_0.DotProduct(xyz_2);
		return (item, item2);
	}

	private bool eEdHiILl0w5(Dimension dimension_0)
	{
		try
		{
			if (!(dimension_0.Curve == null))
			{
				if (dimension_0.DimensionShape == DimensionShape.Linear)
				{
					_ = dimension_0.NumberOfSegments;
					ReferenceArray references = dimension_0.References;
					if (references == null || references.Size < 2)
					{
						return false;
					}
					return true;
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

	[CompilerGenerated]
	private bool vrkHiyUBfdj(Dimension dimension_0)
	{
		if (eEdHiILl0w5(dimension_0))
		{
			return dimension_0.NumberOfSegments > 0;
		}
		return false;
	}

	internal static bool lHC1O7wxIvW6cEBBkBsq()
	{
		return lolVxOwxf3nC6WIjN12c == null;
	}
}

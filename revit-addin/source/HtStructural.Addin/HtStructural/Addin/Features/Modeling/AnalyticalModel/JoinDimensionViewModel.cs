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

public class JoinDimensionViewModel : ObservableObject
{
	private class hsO3JFZCBNaPoPtD1oqd
	{
		[CompilerGenerated]
		private Reference k8kZCGofXC3;

		[CompilerGenerated]
		private XYZ zcKZChFYZBb;

		private static object jkqL4lXNLrnuU7hrKXQD;

		public Reference Ref
		{
			[CompilerGenerated]
			get
			{
				return k8kZCGofXC3;
			}
			[CompilerGenerated]
			set
			{
				k8kZCGofXC3 = value;
			}
		}

		public XYZ Pt
		{
			[CompilerGenerated]
			get
			{
				return zcKZChFYZBb;
			}
			[CompilerGenerated]
			set
			{
				zcKZChFYZBb = value;
			}
		}

		internal static bool QGEmqwXNCNhCrSoKuGbR()
		{
			return jkqL4lXNLrnuU7hrKXQD == null;
		}
	}

	private readonly UIDocument qZ0Hi4aspaw;

	private readonly Document WimHio3D9yI;

	internal static object XciJZIwxSgW19X9Vl0Oh;

	public JoinDimensionViewModel(UIDocument uidocument_1, Document document_1)
	{
		qZ0Hi4aspaw = uidocument_1;
		WimHio3D9yI = document_1;
		aJHHiu1ZySN();
	}

	private void aJHHiu1ZySN()
	{
		SelectionPromptBanner.Show("NỐI DIM LIÊN TỤC", "Kéo chuột quét chọn vùng chứa các Dimension rời rạc cần nối...", "Nhấn ESC để kết thúc");
		try
		{
			while (true)
			{
				try
				{
					PickedBox pickedBox = qZ0Hi4aspaw.Selection.PickBox(PickBoxStyle.Enclosing, "Kéo để chọn các Dimension cần nối (ESC để thoát)");
					if (pickedBox == null)
					{
						break;
					}
					Autodesk.Revit.DB.View activeView = WimHio3D9yI.ActiveView;
					if (activeView == null)
					{
						MessageBox.Show(Strings.Common_Msg_CannotDetermineCurrentView, Strings.Common_Dialog_Notice, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						continue;
					}
					Plane plane = activeView.SketchPlane?.GetPlane();
					object obj;
					if (plane == null)
					{
						obj = null;
					}
					else
					{
						obj = plane.XVec;
						if (obj != null)
						{
							goto IL_0369;
						}
					}
					obj = activeView.RightDirection ?? XYZ.BasisX;
					goto IL_0369;
					IL_0369:
					XYZ xyz_ = (XYZ)obj;
					object obj2;
					if (plane == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = plane.YVec;
						if (obj2 != null)
						{
							goto IL_0384;
						}
					}
					obj2 = activeView.UpDirection ?? XYZ.BasisY;
					goto IL_0384;
					IL_0384:
					XYZ xyz_2 = (XYZ)obj2;
					(double, double) tuple = cHQHiaTnM9W(pickedBox.Min, xyz_, xyz_2);
					double item = tuple.Item1;
					double item2 = tuple.Item2;
					(double, double) tuple2 = cHQHiaTnM9W(pickedBox.Max, xyz_, xyz_2);
					double item3 = tuple2.Item1;
					double item4 = tuple2.Item2;
					double num = Math.Min(item, item3);
					double num2 = Math.Max(item, item3);
					double num3 = Math.Min(item2, item4);
					double num4 = Math.Max(item2, item4);
					List<Dimension> list = (from Dimension dimension_0 in new FilteredElementCollector(WimHio3D9yI, activeView.Id).OfClass(typeof(Dimension))
						where ugVHiKyEtvU(dimension_0)
						select dimension_0).ToList();
					List<Dimension> list2 = new List<Dimension>();
					foreach (Dimension item5 in list)
					{
						List<hsO3JFZCBNaPoPtD1oqd> list3 = McyHi7LftpF(item5);
						bool flag = false;
						foreach (hsO3JFZCBNaPoPtD1oqd item6 in list3)
						{
							var (num5, num6) = cHQHiaTnM9W(item6.Pt, xyz_, xyz_2);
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
					if (list2.Count >= 2)
					{
						List<List<Dimension>> list4 = txRHi1kq01d(list2);
						using Transaction transaction = new Transaction(WimHio3D9yI, "Noi Dim Lien Tuc");
						transaction.Start();
						foreach (List<Dimension> item7 in list4)
						{
							if (item7.Count < 2)
							{
								continue;
							}
							List<hsO3JFZCBNaPoPtD1oqd> list5 = new List<hsO3JFZCBNaPoPtD1oqd>();
							DimensionType dimensionType = item7[0].DimensionType;
							foreach (Dimension item8 in item7)
							{
								List<hsO3JFZCBNaPoPtD1oqd> collection = McyHi7LftpF(item8);
								list5.AddRange(collection);
							}
							List<hsO3JFZCBNaPoPtD1oqd> list6 = new List<hsO3JFZCBNaPoPtD1oqd>();
							foreach (hsO3JFZCBNaPoPtD1oqd item9 in list5)
							{
								if (item9.Ref == null)
								{
									continue;
								}
								bool flag2 = false;
								foreach (hsO3JFZCBNaPoPtD1oqd item10 in list6)
								{
									if (!(item9.Pt.DistanceTo(item10.Pt) >= 0.01))
									{
										flag2 = true;
										break;
									}
								}
								if (!flag2)
								{
									list6.Add(item9);
								}
							}
							if (list6.Count < 2)
							{
								continue;
							}
							XYZ Gx2ZCQ8jhuW = ((Line)item7[0].Curve).Direction.Normalize();
							list6 = list6.OrderBy((hsO3JFZCBNaPoPtD1oqd p) => p.Pt.DotProduct(Gx2ZCQ8jhuW)).ToList();
							ReferenceArray referenceArray = new ReferenceArray();
							foreach (hsO3JFZCBNaPoPtD1oqd item11 in list6)
							{
								Reference reference = ItaHiq3lP4v(item11.Ref);
								if (reference != null)
								{
									referenceArray.Append(reference);
								}
							}
							if (referenceArray.Size < 2)
							{
								continue;
							}
							Line line = (Line)item7[0].Curve;
							XYZ pt = list6.First().Pt;
							XYZ pt2 = list6.Last().Pt;
							XYZ xYZ = p9lHiOG28VF(pt, line);
							XYZ xYZ2 = p9lHiOG28VF(pt2, line);
							Line line2 = null;
							line2 = ((!(xYZ.DistanceTo(xYZ2) <= 0.001)) ? Line.CreateBound(xYZ, xYZ2) : line);
							jblHigjCy8o(activeView, line2, referenceArray, dimensionType);
							foreach (Dimension item12 in item7)
							{
								try
								{
									WimHio3D9yI.Delete(item12.Id);
								}
								catch
								{
								}
							}
						}
						transaction.Commit();
					}
					else
					{
						MessageBox.Show("Vui lòng chọn từ 2 Dimension trở lên để thực hiện nối.", Strings.Common_Dialog_Notice, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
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

	private List<List<Dimension>> txRHi1kq01d(List<Dimension> list_0)
	{
		List<List<Dimension>> list = new List<List<Dimension>>();
		foreach (Dimension item in list_0)
		{
			Line line = item.Curve as Line;
			if (line == null)
			{
				continue;
			}
			XYZ xYZ = line.Direction.Normalize();
			XYZ origin = line.Origin;
			bool flag = false;
			foreach (List<Dimension> item2 in list)
			{
				Line line2 = item2[0].Curve as Line;
				if (line2 == null)
				{
					continue;
				}
				XYZ xYZ2 = line2.Direction.Normalize();
				XYZ origin2 = line2.Origin;
				if (Math.Abs(xYZ.DotProduct(xYZ2)) > 0.999)
				{
					XYZ xYZ3 = origin - origin2;
					XYZ source = origin2 + xYZ3.DotProduct(xYZ2) * xYZ2;
					if (!(origin.DistanceTo(source) >= 0.5))
					{
						item2.Add(item);
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				list.Add(new List<Dimension> { item });
			}
		}
		return list;
	}

	private List<hsO3JFZCBNaPoPtD1oqd> McyHi7LftpF(Dimension dimension_0)
	{
		List<hsO3JFZCBNaPoPtD1oqd> list = new List<hsO3JFZCBNaPoPtD1oqd>();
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
					XYZ xYZ2 = p9lHiOG28VF(dimension_0.Segments.get_Item(k).Origin, line);
					double num2 = array2[k] + 0.5 * array[k];
					XYZ xYZ3 = xYZ2 - num2 * xYZ;
					zero += xYZ3;
					num++;
				}
				XYZ xYZ4 = zero / num;
				for (int l = 0; l <= numberOfSegments; l++)
				{
					XYZ pt = xYZ4 + array2[l] * xYZ;
					list.Add(new hsO3JFZCBNaPoPtD1oqd
					{
						Ref = references.get_Item(l),
						Pt = pt
					});
				}
			}
			else
			{
				double valueOrDefault = dimension_0.Value.GetValueOrDefault();
				XYZ xYZ5 = p9lHiOG28VF(dimension_0.Origin, line);
				XYZ pt2 = xYZ5 - 0.5 * valueOrDefault * xYZ;
				XYZ pt3 = xYZ5 + 0.5 * valueOrDefault * xYZ;
				list.Add(new hsO3JFZCBNaPoPtD1oqd
				{
					Ref = references.get_Item(0),
					Pt = pt2
				});
				list.Add(new hsO3JFZCBNaPoPtD1oqd
				{
					Ref = references.get_Item(1),
					Pt = pt3
				});
			}
			return list;
		}
		return list;
	}

	private static XYZ p9lHiOG28VF(XYZ xyz_0, Line line_0)
	{
		XYZ origin = line_0.Origin;
		XYZ xYZ = line_0.Direction.Normalize();
		double num = (xyz_0 - origin).DotProduct(xYZ);
		return origin + num * xYZ;
	}

	private Reference ItaHiq3lP4v(Reference reference_0)
	{
		if (reference_0 == null)
		{
			return null;
		}
		try
		{
			Element element = WimHio3D9yI.GetElement(reference_0);
			if (element == null || !element.IsValidObject)
			{
				return null;
			}
			if (!(element is Grid) && !(element is Level) && !(element is ReferencePlane))
			{
				return reference_0;
			}
			return new Reference(element);
		}
		catch
		{
			return null;
		}
	}

	private void jblHigjCy8o(Autodesk.Revit.DB.View view_0, Line line_0, ReferenceArray referenceArray_0, DimensionType dimensionType_0)
	{
		if (referenceArray_0 == null || referenceArray_0.Size < 2 || line_0 == null)
		{
			return;
		}
		try
		{
			Dimension dimension = WimHio3D9yI.Create.NewDimension(view_0, line_0, referenceArray_0);
			if (dimension != null && dimension.IsValidObject && dimensionType_0 != null)
			{
				dimension.DimensionType = dimensionType_0;
			}
		}
		catch
		{
		}
	}

	private static (double, double) cHQHiaTnM9W(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double item = xyz_0.DotProduct(xyz_1);
		double item2 = xyz_0.DotProduct(xyz_2);
		return (item, item2);
	}

	private bool ugVHiKyEtvU(Dimension dimension_0)
	{
		try
		{
			if (!(dimension_0.Curve == null))
			{
				if (dimension_0.DimensionShape != DimensionShape.Linear)
				{
					return false;
				}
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
		catch
		{
			return false;
		}
	}

	[CompilerGenerated]
	private bool pwdHiEatDub(Dimension dimension_0)
	{
		return ugVHiKyEtvU(dimension_0);
	}

	internal static bool jCqhm4wxWk4othFNniGJ()
	{
		return XciJZIwxSgW19X9Vl0Oh == null;
	}
}

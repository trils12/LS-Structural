#define TRACE
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.GridLevel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.GridLevel;

public partial class GridLevelUtilsWindow : BaseWindow, IComponentConnector
{
	private UIDocument nDMU2ISMIjr;

	private Document huSU2yMGOae;

	private List<GridLevelViewItem> QvkU2ST1QUL = new List<GridLevelViewItem>();

	private bool N30U2WBxu90 = true;

	private bool wvyU283qV4U;

	internal static object SER9dZwGQvReOkUEI4BM;

	public GridLevelUtilsWindow(UIDocument uidocument_1)
	{
		InitializeComponent();
		nDMU2ISMIjr = uidocument_1;
		huSU2yMGOae = uidocument_1.Document;
		GHoU2eOcnkS();
		aXIU2DwyfG5();
	}

	private void GHoU2eOcnkS()
	{
		List<RevitLinkInstance> list = new FilteredElementCollector(huSU2yMGOae).OfClass(typeof(RevitLinkInstance)).Cast<RevitLinkInstance>().ToList();
		((ItemsControl)CmbRevitLinks).ItemsSource = list;
		if (list.Count > 0)
		{
			((Selector)CmbRevitLinks).SelectedIndex = 0;
		}
	}

	private void eovU2lPM0yF(object sender, SelectionChangedEventArgs e)
	{
		eYeU29qZXrS();
	}

	private void fIGU2MNgDnn(object sender, RoutedEventArgs e)
	{
		eYeU29qZXrS();
	}

	private void eYeU29qZXrS()
	{
		if (DgLinkElementsPreview == null)
		{
			return;
		}
		List<GridLevelTypeItem> list = new List<GridLevelTypeItem>();
		if (((Selector)CmbRevitLinks).SelectedItem is RevitLinkInstance revitLinkInstance)
		{
			Document linkDocument = revitLinkInstance.GetLinkDocument();
			if (linkDocument != null)
			{
				bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)ChkCopyLinkGrid).IsChecked == true;
				bool valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)ChkCopyLinkLevel).IsChecked == true;
				if (valueOrDefault)
				{
					foreach (Autodesk.Revit.DB.Grid item in new FilteredElementCollector(linkDocument).OfClass(typeof(Autodesk.Revit.DB.Grid)).Cast<Autodesk.Revit.DB.Grid>().ToList())
					{
						list.Add(new GridLevelTypeItem
						{
							ElementType = "Lưới (Grid)",
							Name = item.Name
						});
					}
				}
				if (valueOrDefault2)
				{
					foreach (Level item2 in new FilteredElementCollector(linkDocument).OfClass(typeof(Level)).Cast<Level>().ToList())
					{
						list.Add(new GridLevelTypeItem
						{
							ElementType = "Cao độ (Level)",
							Name = item2.Name
						});
					}
				}
			}
		}
		((ItemsControl)DgLinkElementsPreview).ItemsSource = list;
	}

	private void W6nU2xZQymR(object sender, RoutedEventArgs e)
	{
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)ChkBubbleGrid).IsChecked == true;
		bool valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)ChkBubbleLevel).IsChecked == true;
		bool yLpPHV7nY9Z = ((System.Windows.Controls.Primitives.ToggleButton)ChkBubbleLeft).IsChecked == true;
		bool tXePHnqBJEU = ((System.Windows.Controls.Primitives.ToggleButton)ChkBubbleRight).IsChecked == true;
		bool FnEPHsirUcA = ((System.Windows.Controls.Primitives.ToggleButton)ChkBubbleTop).IsChecked == true;
		bool Qk8PHHmxvQx = ((System.Windows.Controls.Primitives.ToggleButton)ChkBubbleBottom).IsChecked == true;
		int int_ = ((((System.Windows.Controls.Primitives.ToggleButton)RadBubbleAllInProject).IsChecked == true) ? 1 : ((((System.Windows.Controls.Primitives.ToggleButton)RadBubbleAllInView).IsChecked != true) ? 2 : 0));
		yvtU2jm63Lx("Hien thi dau Grid/Level", int_, valueOrDefault, valueOrDefault2, (DatumPlane datum, View view) =>
		{
			IList<Curve> list = null;
			try
			{
				list = datum.GetCurvesInView(DatumExtentType.ViewSpecific, view);
			}
			catch
			{
			}
			if (list == null || list.Count == 0)
			{
				try
				{
					list = datum.GetCurvesInView(DatumExtentType.Model, view);
				}
				catch
				{
				}
			}
			if (list != null && list.Count != 0 && list[0] is Line line)
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				XYZ rightDirection = view.RightDirection;
				XYZ upDirection = view.UpDirection;
				XYZ origin = view.Origin;
				double num = (endPoint - origin).DotProduct(rightDirection);
				double num2 = (endPoint - origin).DotProduct(upDirection);
				double num3 = (endPoint2 - origin).DotProduct(rightDirection);
				double num4 = (endPoint2 - origin).DotProduct(upDirection);
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				bool flag5 = false;
				bool flag6 = false;
				bool flag7 = false;
				bool flag8 = false;
				if (Math.Abs(num - num3) <= Math.Abs(num2 - num4))
				{
					if (num2 >= num4)
					{
						flag3 = true;
						flag8 = true;
					}
					else
					{
						flag4 = true;
						flag7 = true;
					}
				}
				else if (num >= num3)
				{
					flag2 = true;
					flag5 = true;
				}
				else
				{
					flag = true;
					flag6 = true;
				}
				bool num5 = (flag & yLpPHV7nY9Z) || (flag2 & tXePHnqBJEU) || (flag3 & FnEPHsirUcA) || (flag4 & Qk8PHHmxvQx);
				bool flag9 = (flag5 & yLpPHV7nY9Z) || (flag6 & tXePHnqBJEU) || (flag7 & FnEPHsirUcA) || (flag8 & Qk8PHHmxvQx);
				if (!num5)
				{
					datum.HideBubbleInView(DatumEnds.End0, view);
				}
				else
				{
					datum.ShowBubbleInView(DatumEnds.End0, view);
				}
				if (flag9)
				{
					datum.ShowBubbleInView(DatumEnds.End1, view);
				}
				else
				{
					datum.HideBubbleInView(DatumEnds.End1, view);
				}
			}
		});
	}

	private void IGYU2mfIG9p(object sender, RoutedEventArgs e)
	{
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)ChkExtentGrid).IsChecked == true;
		bool valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)ChkExtentLevel).IsChecked == true;
		DatumExtentType MMpPHLhnBip = ((((System.Windows.Controls.Primitives.ToggleButton)RadExtent2D).IsChecked == true) ? DatumExtentType.ViewSpecific : DatumExtentType.Model);
		int int_ = ((((System.Windows.Controls.Primitives.ToggleButton)RadExtentAllInProject).IsChecked == true) ? 1 : ((((System.Windows.Controls.Primitives.ToggleButton)RadExtentAllInView).IsChecked != true) ? 2 : 0));
		yvtU2jm63Lx("Chuyển đổi 2D/3D Grid/Level", int_, valueOrDefault, valueOrDefault2, (DatumPlane datum, View view) =>
		{
			datum.SetDatumExtentType(DatumEnds.End0, view, MMpPHLhnBip);
			datum.SetDatumExtentType(DatumEnds.End1, view, MMpPHLhnBip);
		});
	}

	private void yvtU2jm63Lx(string string_0, int int_0, bool bool_3, bool bool_4, Action<DatumPlane, View> action_1)
	{
		Hide();
		try
		{
			using Transaction transaction = new Transaction(huSU2yMGOae, string_0);
			transaction.Start();
			int num = 0;
			if (int_0 != 1)
			{
				List<DatumPlane> list = new List<DatumPlane>();
				if (int_0 != 0)
				{
					foreach (Autodesk.Revit.DB.Reference item3 in nDMU2ISMIjr.Selection.PickObjects(ObjectType.Element, "Chọn các Grid/Level cần xử lý, nhấn Finish (ESC để hủy)"))
					{
						Element element = huSU2yMGOae.GetElement(item3);
						if (bool_3 && element is Autodesk.Revit.DB.Grid item)
						{
							list.Add(item);
						}
						if (bool_4 && element is Level item2)
						{
							list.Add(item2);
						}
					}
				}
				else
				{
					if (bool_3)
					{
						IEnumerable<Autodesk.Revit.DB.Grid> collection = new FilteredElementCollector(huSU2yMGOae, huSU2yMGOae.ActiveView.Id).OfClass(typeof(Autodesk.Revit.DB.Grid)).Cast<Autodesk.Revit.DB.Grid>();
						list.AddRange(collection);
					}
					if (bool_4)
					{
						IEnumerable<Level> collection2 = new FilteredElementCollector(huSU2yMGOae, huSU2yMGOae.ActiveView.Id).OfClass(typeof(Level)).Cast<Level>();
						list.AddRange(collection2);
					}
				}
				foreach (DatumPlane item4 in list)
				{
					try
					{
						action_1(item4, huSU2yMGOae.ActiveView);
						num++;
					}
					catch
					{
					}
				}
			}
			else
			{
				foreach (View item5 in new FilteredElementCollector(huSU2yMGOae).OfClass(typeof(View)).Cast<View>().Where((View v) =>
				{
					if (v.IsTemplate)
					{
						return false;
					}
					return v.ViewType == ViewType.FloorPlan || v.ViewType == ViewType.CeilingPlan || v.ViewType == ViewType.EngineeringPlan || v.ViewType == ViewType.Section || v.ViewType == ViewType.Elevation;
				})
					.ToList())
				{
					foreach (DatumPlane item6 in new FilteredElementCollector(huSU2yMGOae, item5.Id).WherePasses(new ElementMulticlassFilter(new List<Type>
					{
						typeof(Autodesk.Revit.DB.Grid),
						typeof(Level)
					})).Cast<DatumPlane>())
					{
						if ((!(item6 is Autodesk.Revit.DB.Grid) || bool_3) && (!(item6 is Level) || bool_4))
						{
							try
							{
								action_1(item6, item5);
								num++;
							}
							catch
							{
							}
						}
					}
				}
			}
			transaction.Commit();
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Lỗi", "Đã xảy ra lỗi: " + ex2.Message);
		}
		finally
		{
			ShowDialog();
		}
	}

	private void X3GU2Nhv2y9(object sender, RoutedEventArgs e)
	{
		Hide();
		try
		{
			bool valueOrDefault;
			DatumExtentType extentMode = ((!(valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)RadTrim3D).IsChecked == true)) ? DatumExtentType.ViewSpecific : DatumExtentType.Model);
			bool valueOrDefault2;
			Autodesk.Revit.DB.Reference reference = ((valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)RadTrimByGrid).IsChecked == true) ? nDMU2ISMIjr.Selection.PickObject(ObjectType.Element, "Bước 1: Chọn Grid/Level MẪU chuẩn") : nDMU2ISMIjr.Selection.PickObject(ObjectType.Element, "Bước 1: Chọn đường thẳng tham chiếu (Detail Line, Model Line, Grid, Level)"));
			Element element = huSU2yMGOae.GetElement(reference);
			Curve curve = PcAU2cFgFai(element);
			if (curve == null || !(curve is Line))
			{
				TaskDialog.Show("Lỗi", "Đối tượng được chọn không phải là đường thẳng hợp lệ.");
				return;
			}
			IList<Autodesk.Revit.DB.Reference> list = nDMU2ISMIjr.Selection.PickObjects(ObjectType.Element, "Bước 2: Chọn các Grid/Level cần Căn chỉnh");
			using Transaction transaction = new Transaction(huSU2yMGOae, "Trim/Align Grid/Level");
			transaction.Start();
			Line obj = curve as Line;
			XYZ viewDirection = huSU2yMGOae.ActiveView.ViewDirection;
			XYZ endPoint = obj.GetEndPoint(0);
			XYZ endPoint2 = obj.GetEndPoint(1);
			XYZ direction = obj.Direction;
			Plane plane_ = Plane.CreateByNormalAndOrigin(viewDirection, endPoint);
			int num = 0;
			foreach (Autodesk.Revit.DB.Reference item in list)
			{
				if (!(huSU2yMGOae.GetElement(item) is DatumPlane datumPlane))
				{
					continue;
				}
				try
				{
					IList<Curve> curvesInView = datumPlane.GetCurvesInView(extentMode, huSU2yMGOae.ActiveView);
					if (curvesInView == null || curvesInView.Count == 0)
					{
						curvesInView = datumPlane.GetCurvesInView(DatumExtentType.Model, huSU2yMGOae.ActiveView);
					}
					if (curvesInView == null || curvesInView.Count == 0 || !(curvesInView[0] is Line line))
					{
						continue;
					}
					XYZ endPoint3 = line.GetEndPoint(0);
					XYZ endPoint4 = line.GetEndPoint(1);
					if (!valueOrDefault2)
					{
						Line geometryObject_ = Line.CreateUnbound(NP6U2Tfgbto(plane_, endPoint), direction);
						Line line2 = Line.CreateUnbound(NP6U2Tfgbto(plane_, endPoint3), line.Direction);
						List<XYZ> list2 = geometryObject_.nHrnp71Eh1Q(line2);
						if (list2 != null && list2.Count > 0)
						{
							XYZ xYZ = list2[0];
							XYZ xYZ2 = NP6U2Tfgbto(plane_, endPoint3);
							double num2 = (xYZ - xYZ2).DotProduct(line2.Direction);
							XYZ xYZ3 = endPoint3 + line.Direction * num2;
							double num3 = xYZ3.DistanceTo(endPoint3);
							double num4 = xYZ3.DistanceTo(endPoint4);
							Line curve2 = ((!(num3 < num4)) ? Line.CreateBound(endPoint3, xYZ3) : Line.CreateBound(xYZ3, endPoint4));
							if (!valueOrDefault)
							{
								datumPlane.SetDatumExtentType(DatumEnds.End0, huSU2yMGOae.ActiveView, DatumExtentType.ViewSpecific);
								datumPlane.SetDatumExtentType(DatumEnds.End1, huSU2yMGOae.ActiveView, DatumExtentType.ViewSpecific);
							}
							datumPlane.SetCurveInView(extentMode, huSU2yMGOae.ActiveView, curve2);
							num++;
						}
						continue;
					}
					Line line3 = Line.CreateUnbound(endPoint3, line.Direction);
					XYZ xYZ4 = QyfU23NNR8u(endPoint, line3.Origin, line3.Direction);
					XYZ xYZ5 = QyfU23NNR8u(endPoint2, line3.Origin, line3.Direction);
					if ((xYZ5 - xYZ4).DotProduct(endPoint4 - endPoint3) < 0.0)
					{
						XYZ xYZ6 = xYZ4;
						xYZ4 = xYZ5;
						xYZ5 = xYZ6;
					}
					if (xYZ4.DistanceTo(xYZ5) > huSU2yMGOae.Application.ShortCurveTolerance)
					{
						Line curve3 = Line.CreateBound(xYZ4, xYZ5);
						if (!valueOrDefault)
						{
							datumPlane.SetDatumExtentType(DatumEnds.End0, huSU2yMGOae.ActiveView, DatumExtentType.ViewSpecific);
							datumPlane.SetDatumExtentType(DatumEnds.End1, huSU2yMGOae.ActiveView, DatumExtentType.ViewSpecific);
						}
						datumPlane.SetCurveInView(extentMode, huSU2yMGOae.ActiveView, curve3);
						num++;
					}
				}
				catch
				{
				}
			}
			transaction.Commit();
			if (num > 0)
			{
				TaskDialog.Show("Hoàn tất", $"Đã Căn chỉnh/Trim thành công {num} đối tượng.");
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Lỗi", "Đã xảy ra lỗi: " + ex2.Message);
		}
		finally
		{
			ShowDialog();
		}
	}

	private Curve PcAU2cFgFai(Element element_0)
	{
		if (!(element_0 is CurveElement curveElement))
		{
			if (element_0 is Autodesk.Revit.DB.Grid grid)
			{
				return grid.Curve;
			}
			if (element_0 is Level level)
			{
				IList<Curve> curvesInView = level.GetCurvesInView(DatumExtentType.ViewSpecific, huSU2yMGOae.ActiveView);
				if (curvesInView != null && curvesInView.Count > 0)
				{
					return curvesInView[0];
				}
			}
			Options options = new Options
			{
				ComputeReferences = true
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					if (item is Curve result)
					{
						return result;
					}
				}
			}
			return null;
		}
		return curveElement.GeometryCurve;
	}

	private XYZ NP6U2Tfgbto(Plane plane_0, XYZ xyz_0)
	{
		plane_0.Project(xyz_0, out var uv, out var _);
		return plane_0.Origin + uv.U * plane_0.XVec + uv.V * plane_0.YVec;
	}

	private XYZ QyfU23NNR8u(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		xyz_2 = xyz_2.Normalize();
		double num = (xyz_0 - xyz_1).DotProduct(xyz_2);
		return xyz_1 + xyz_2 * num;
	}

	private void GmSU2ZF7edU(object sender, RoutedEventArgs e)
	{
		Hide();
		try
		{
			Dictionary<Autodesk.Revit.DB.Grid, string> dictionary = new Dictionary<Autodesk.Revit.DB.Grid, string>();
			if (((System.Windows.Controls.Primitives.ToggleButton)RadNumAutoAll).IsChecked != true)
			{
				if (((System.Windows.Controls.Primitives.ToggleButton)RadNumPick).IsChecked != true)
				{
					if (((System.Windows.Controls.Primitives.ToggleButton)RadNumLine).IsChecked == true)
					{
						Autodesk.Revit.DB.Reference reference = nDMU2ISMIjr.Selection.PickObject(ObjectType.Element, "Chọn đường thẳng tham chiếu (Detail/Model Line, Grid, Level)");
						Element element = huSU2yMGOae.GetElement(reference);
						Curve curve = PcAU2cFgFai(element);
						if (curve == null || !(curve is Line line))
						{
							TaskDialog.Show("Lỗi", "Đường tham chiếu không hợp lệ.");
							return;
						}
						XYZ endPoint = line.GetEndPoint(0);
						XYZ direction = line.Direction;
						Plane plane_ = Plane.CreateByNormalAndOrigin(huSU2yMGOae.ActiveView.ViewDirection, endPoint);
						Line line2 = Line.CreateUnbound(NP6U2Tfgbto(plane_, endPoint), direction);
						IList<Autodesk.Revit.DB.Reference> list = nDMU2ISMIjr.Selection.PickObjects(ObjectType.Element, "Chọn các Grid cần đánh số");
						List<Tuple<Autodesk.Revit.DB.Grid, double>> list2 = new List<Tuple<Autodesk.Revit.DB.Grid, double>>();
						foreach (Autodesk.Revit.DB.Reference item3 in list)
						{
							if (huSU2yMGOae.GetElement(item3) is Autodesk.Revit.DB.Grid { Curve: Line curve2 } grid)
							{
								Line geometryObject_ = Line.CreateUnbound(NP6U2Tfgbto(plane_, curve2.GetEndPoint(0)), curve2.Direction);
								List<XYZ> list3 = line2.nHrnp71Eh1Q(geometryObject_);
								if (list3 != null && list3.Count > 0)
								{
									double item = (list3[0] - line2.GetEndPoint(0)).DotProduct(line2.Direction);
									list2.Add(new Tuple<Autodesk.Revit.DB.Grid, double>(grid, item));
								}
							}
						}
						List<Autodesk.Revit.DB.Grid> list4 = (from x in list2
							orderby x.Item2
							select x.Item1).ToList();
						if (((System.Windows.Controls.Primitives.ToggleButton)ChkNumXReverse).IsChecked == true)
						{
							list4.Reverse();
						}
						vV2U2R6bhDh(list4, TxtNumXPrefix.Text, TxtNumXSuffix.Text, TxtNumXStart.Text, dictionary);
					}
				}
				else
				{
					List<Autodesk.Revit.DB.Grid> list5 = new List<Autodesk.Revit.DB.Grid>();
					while (true)
					{
						try
						{
							Autodesk.Revit.DB.Reference reference2 = nDMU2ISMIjr.Selection.PickObject(ObjectType.Element, "Pick Grid theo thứ tự để đánh số (Nhấn ESC để kết thúc)");
							if (huSU2yMGOae.GetElement(reference2) is Autodesk.Revit.DB.Grid item2 && !list5.Contains(item2))
							{
								list5.Add(item2);
							}
						}
						catch (Autodesk.Revit.Exceptions.OperationCanceledException)
						{
							break;
						}
					}
					if (((System.Windows.Controls.Primitives.ToggleButton)ChkNumXReverse).IsChecked == true)
					{
						list5.Reverse();
					}
					vV2U2R6bhDh(list5, TxtNumXPrefix.Text, TxtNumXSuffix.Text, TxtNumXStart.Text, dictionary);
				}
			}
			else
			{
				List<Autodesk.Revit.DB.Grid> list6 = new FilteredElementCollector(huSU2yMGOae, huSU2yMGOae.ActiveView.Id).OfClass(typeof(Autodesk.Revit.DB.Grid)).Cast<Autodesk.Revit.DB.Grid>().ToList();
				List<Autodesk.Revit.DB.Grid> list7 = new List<Autodesk.Revit.DB.Grid>();
				List<Autodesk.Revit.DB.Grid> list8 = new List<Autodesk.Revit.DB.Grid>();
				foreach (Autodesk.Revit.DB.Grid item4 in list6)
				{
					if (item4.Curve is Line { Direction: var direction2 })
					{
						direction2.AngleTo(XYZ.BasisY);
						double num = direction2.AngleTo(XYZ.BasisX);
						if (!(num <= Math.PI / 2.0))
						{
							num = Math.PI - num;
						}
						if (num >= Math.PI / 4.0)
						{
							list7.Add(item4);
						}
						else
						{
							list8.Add(item4);
						}
					}
				}
				list7 = list7.OrderBy((Autodesk.Revit.DB.Grid grid_0) => d2SU2PyO87Y(grid_0).X).ToList();
				list8 = list8.OrderBy((Autodesk.Revit.DB.Grid grid_0) => d2SU2PyO87Y(grid_0).Y).ToList();
				if (((System.Windows.Controls.Primitives.ToggleButton)ChkNumXReverse).IsChecked == true)
				{
					list7.Reverse();
				}
				if (((System.Windows.Controls.Primitives.ToggleButton)ChkNumYReverse).IsChecked == true)
				{
					list8.Reverse();
				}
				vV2U2R6bhDh(list7, TxtNumXPrefix.Text, TxtNumXSuffix.Text, TxtNumXStart.Text, dictionary);
				vV2U2R6bhDh(list8, TxtNumYPrefix.Text, TxtNumYSuffix.Text, TxtNumYStart.Text, dictionary);
			}
			if (dictionary.Count <= 0)
			{
				return;
			}
			using (Transaction transaction = new Transaction(huSU2yMGOae, "Đánh số Grid tự động"))
			{
				transaction.Start();
				foreach (KeyValuePair<Autodesk.Revit.DB.Grid, string> item5 in dictionary)
				{
					item5.Key.Name = "_TEMP_" + Guid.NewGuid().ToString().Substring(0, 8);
				}
				foreach (KeyValuePair<Autodesk.Revit.DB.Grid, string> item6 in dictionary)
				{
					item6.Key.Name = item6.Value;
				}
				transaction.Commit();
			}
			TaskDialog.Show("Hoàn tất", $"Đã đánh số thành công {dictionary.Count} Lưới.");
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex3)
		{
			TaskDialog.Show("Lỗi", "Đã xảy ra lỗi: " + ex3.Message);
		}
		finally
		{
			ShowDialog();
		}
	}

	private XYZ d2SU2PyO87Y(Autodesk.Revit.DB.Grid grid_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)grid_0).get_BoundingBox(huSU2yMGOae.ActiveView);
		if (boundingBoxXYZ != null)
		{
			return boundingBoxXYZ.Min;
		}
		if (!(grid_0.Curve != null))
		{
			return XYZ.Zero;
		}
		return grid_0.Curve.GetEndPoint(0);
	}

	private void vV2U2R6bhDh(List<Autodesk.Revit.DB.Grid> list_1, string string_0, string string_1, string string_2, Dictionary<Autodesk.Revit.DB.Grid, string> dictionary_0)
	{
		GridNamingScheme gridNamingScheme = new GridNamingScheme();
		gridNamingScheme.Prefix = string_0 ?? "";
		gridNamingScheme.Suffix = string_1 ?? "";
		string_2 = (string_2 ?? "").Trim();
		if (!int.TryParse(string_2, out var result))
		{
			if (string_2.Length <= 0)
			{
				gridNamingScheme.UseLetters = false;
				gridNamingScheme.StartNumber = 1;
			}
			else
			{
				gridNamingScheme.UseLetters = true;
				char c = char.ToUpper(string_2[0]);
				gridNamingScheme.StartNumber = c - 65 + 1;
			}
		}
		else
		{
			gridNamingScheme.UseLetters = false;
			gridNamingScheme.StartNumber = result;
		}
		for (int i = 0; i < list_1.Count; i++)
		{
			dictionary_0[list_1[i]] = gridNamingScheme.h0xnRfHkqCr(i);
		}
	}

	private void achU2JLxG6o(object sender, RoutedEventArgs e)
	{
		try
		{
			bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)ChkCopyLinkGrid).IsChecked == true;
			bool valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)ChkCopyLinkLevel).IsChecked == true;
			if (valueOrDefault || valueOrDefault2)
			{
				if (((Selector)CmbRevitLinks).SelectedItem is RevitLinkInstance revitLinkInstance)
				{
					Hide();
					Document linkDocument = revitLinkInstance.GetLinkDocument();
					if (linkDocument != null)
					{
						List<ElementId> list = new List<ElementId>();
						List<Autodesk.Revit.DB.Grid> source = new FilteredElementCollector(linkDocument).OfClass(typeof(Autodesk.Revit.DB.Grid)).Cast<Autodesk.Revit.DB.Grid>().ToList();
						List<Level> source2 = new FilteredElementCollector(linkDocument).OfClass(typeof(Level)).Cast<Level>().ToList();
						if (valueOrDefault)
						{
							list.AddRange(source.Select((Autodesk.Revit.DB.Grid g) => g.Id));
						}
						if (valueOrDefault2)
						{
							list.AddRange(source2.Select((Level l) => l.Id));
						}
						if (list.Count == 0)
						{
							TaskDialog.Show("Thông báo", "Không tìm thấy Lưới/Level nào trong file Link đã chọn.");
							return;
						}
						using (Transaction transaction = new Transaction(huSU2yMGOae, "Copy Grid/Level từ Link"))
						{
							transaction.Start();
							List<Autodesk.Revit.DB.Grid> list2 = new FilteredElementCollector(huSU2yMGOae).OfClass(typeof(Autodesk.Revit.DB.Grid)).Cast<Autodesk.Revit.DB.Grid>().ToList();
							List<Level> list3 = new FilteredElementCollector(huSU2yMGOae).OfClass(typeof(Level)).Cast<Level>().ToList();
							HashSet<string> hashSet = source.Select((Autodesk.Revit.DB.Grid g) => g.Name).ToHashSet();
							HashSet<string> hashSet2 = source2.Select((Level l) => l.Name).ToHashSet();
							if (valueOrDefault)
							{
								HashSet<string> hashSet3 = list2.Select((Autodesk.Revit.DB.Grid g) => g.Name).ToHashSet();
								foreach (Autodesk.Revit.DB.Grid item in list2)
								{
									if (hashSet.Contains(item.Name))
									{
										string text = item.Name + "_Goc";
										int num = 1;
										while (hashSet3.Contains(text) || hashSet.Contains(text))
										{
											text = item.Name + "_Goc" + num;
											num++;
										}
										item.Name = text;
										hashSet3.Add(text);
									}
								}
							}
							if (valueOrDefault2)
							{
								HashSet<string> hashSet4 = list3.Select((Level l) => l.Name).ToHashSet();
								foreach (Level item2 in list3)
								{
									if (hashSet2.Contains(item2.Name))
									{
										string text2 = item2.Name + "_Goc";
										int num2 = 1;
										while (hashSet4.Contains(text2) || hashSet2.Contains(text2))
										{
											text2 = item2.Name + "_Goc" + num2;
											num2++;
										}
										item2.Name = text2;
										hashSet4.Add(text2);
									}
								}
							}
							CopyPasteOptions options = new CopyPasteOptions();
							ElementTransformUtils.CopyElements(linkDocument, list, huSU2yMGOae, revitLinkInstance.GetTransform(), options);
							transaction.Commit();
						}
						TaskDialog.Show("Thành công", $"Đã copy thành công {list.Count} đối tượng (Lưới/Level) từ file Link.");
					}
					else
					{
						TaskDialog.Show("Lỗi", "Không thể lấy dữ liệu từ file Link. File Link có thể đã bị Unload hoặc không hợp lệ.");
					}
				}
				else
				{
					TaskDialog.Show("Thông báo", "Vui lòng chọn một file Revit Link từ danh sách.");
				}
			}
			else
			{
				TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất một đối tượng (Lưới hoặc Cao độ) để copy.");
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Lỗi", "Đã xảy ra lỗi: " + ex2.Message);
		}
		finally
		{
			ShowDialog();
		}
	}

	private void aXIU2DwyfG5()
	{
		try
		{
			List<View> list = (from v in new FilteredElementCollector(huSU2yMGOae).OfClass(typeof(View)).Cast<View>().Where((View v) =>
				{
					if (v.IsTemplate)
					{
						return false;
					}
					return v.ViewType == ViewType.FloorPlan || v.ViewType == ViewType.CeilingPlan || v.ViewType == ViewType.EngineeringPlan || v.ViewType == ViewType.Elevation || v.ViewType == ViewType.Section;
				})
				orderby v.Name
				select v).ToList();
			((ItemsControl)CmbSourceView).ItemsSource = list;
			View rHZPsoQRy8M = huSU2yMGOae.ActiveView;
			if (rHZPsoQRy8M == null)
			{
				if (list.Count > 0)
				{
					((Selector)CmbSourceView).SelectedIndex = 0;
				}
			}
			else
			{
				View view = list.FirstOrDefault((View v) => v.Id.bqynAg4Pog4() == rHZPsoQRy8M.Id.bqynAg4Pog4());
				if (view == null)
				{
					if (list.Count > 0)
					{
						((Selector)CmbSourceView).SelectedIndex = 0;
					}
				}
				else
				{
					((Selector)CmbSourceView).SelectedItem = view;
				}
			}
			xJvU2BkAKxl();
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[LoadSyncViews] Error: " + ex.Message);
		}
	}

	private void sDpU2b6oe16(object sender, SelectionChangedEventArgs e)
	{
		xJvU2BkAKxl();
	}

	private string H54U2vP7kVG(View view_0)
	{
		if (view_0.ViewType == ViewType.FloorPlan || view_0.ViewType == ViewType.CeilingPlan || view_0.ViewType == ViewType.EngineeringPlan)
		{
			return "Mặt bằng";
		}
		if (view_0.ViewType != ViewType.Elevation)
		{
			if (view_0.ViewType != ViewType.Section)
			{
				return "Khác";
			}
			return "Mặt cắt";
		}
		return "Mặt đứng";
	}

	private bool IsPlanView(View v)
	{
		if (v.ViewType == ViewType.FloorPlan || v.ViewType == ViewType.CeilingPlan)
		{
			return true;
		}
		return v.ViewType == ViewType.EngineeringPlan;
	}

	private void xJvU2BkAKxl()
	{
		if (CmbSourceView == null || DgTargetViews == null)
		{
			return;
		}
		View RejPsFBTHE3 = ((Selector)CmbSourceView).SelectedItem as View;
		if (RejPsFBTHE3 != null)
		{
			string MCUPsdLFPGl = H54U2vP7kVG(RejPsFBTHE3);
			List<View> source = (from v in new FilteredElementCollector(huSU2yMGOae).OfClass(typeof(View)).Cast<View>().Where((View v) =>
				{
					if (v.IsTemplate || v.Id.bqynAg4Pog4() == RejPsFBTHE3.Id.bqynAg4Pog4())
					{
						return false;
					}
					return v.ViewType == ViewType.FloorPlan || v.ViewType == ViewType.CeilingPlan || v.ViewType == ViewType.EngineeringPlan || v.ViewType == ViewType.Elevation || v.ViewType == ViewType.Section;
				})
					.ToList()
				where H54U2vP7kVG(v) == MCUPsdLFPGl
				select v).ToList();
			QvkU2ST1QUL = (from v in source
				select new GridLevelViewItem
				{
					IsSelected = false,
					TargetView = v
				} into v
				orderby v.ViewName
				select v).ToList();
			G55U2GasODv();
		}
		else
		{
			QvkU2ST1QUL = new List<GridLevelViewItem>();
			((ItemsControl)DgTargetViews).ItemsSource = null;
		}
	}

	private void G55U2GasODv()
	{
		if (DgTargetViews == null)
		{
			return;
		}
		string jHYPstLf6tq = ((!N30U2WBxu90) ? ((System.Windows.Controls.TextBox)TxtSearchTargetViews).Text.Trim() : "");
		List<GridLevelViewItem> itemsSource = QvkU2ST1QUL;
		if (!string.IsNullOrEmpty(jHYPstLf6tq))
		{
			itemsSource = QvkU2ST1QUL.Where((GridLevelViewItem v) => v.ViewName.IndexOf(jHYPstLf6tq, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
		}
		((ItemsControl)DgTargetViews).ItemsSource = null;
		((ItemsControl)DgTargetViews).ItemsSource = itemsSource;
	}

	private void M3xU2hfIH4b(object sender, RoutedEventArgs e)
	{
		if (N30U2WBxu90)
		{
			((System.Windows.Controls.TextBox)TxtSearchTargetViews).Text = "";
			((System.Windows.Controls.Control)TxtSearchTargetViews).Foreground = Brushes.Black;
			N30U2WBxu90 = false;
		}
	}

	private void GcxU2wfoQWQ(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrWhiteSpace(((System.Windows.Controls.TextBox)TxtSearchTargetViews).Text))
		{
			((System.Windows.Controls.TextBox)TxtSearchTargetViews).Text = "Tìm kiếm view...";
			((System.Windows.Controls.Control)TxtSearchTargetViews).Foreground = Brushes.Gray;
			N30U2WBxu90 = true;
		}
	}

	private void Lc7U2QTan9e(object sender, TextChangedEventArgs e)
	{
		G55U2GasODv();
	}

	private void qe2U26drUh8(object sender, RoutedEventArgs e)
	{
		if (!(((ItemsControl)DgTargetViews).ItemsSource is List<GridLevelViewItem> list))
		{
			return;
		}
		foreach (GridLevelViewItem item in list)
		{
			item.IsSelected = true;
		}
		((ItemsControl)DgTargetViews).Items.Refresh();
	}

	private void oypU2rjCf3g(object sender, RoutedEventArgs e)
	{
		if (!(((ItemsControl)DgTargetViews).ItemsSource is List<GridLevelViewItem> list))
		{
			return;
		}
		foreach (GridLevelViewItem item in list)
		{
			item.IsSelected = false;
		}
		((ItemsControl)DgTargetViews).Items.Refresh();
	}

	private double tUuU2XpcwTq(Autodesk.Revit.DB.Grid grid_0, View view_0)
	{
		try
		{
			IList<Curve> curvesInView = grid_0.GetCurvesInView(DatumExtentType.ViewSpecific, view_0);
			if (curvesInView == null || curvesInView.Count == 0)
			{
				curvesInView = grid_0.GetCurvesInView(DatumExtentType.Model, view_0);
			}
			if (curvesInView != null && curvesInView.Count > 0)
			{
				return curvesInView[0].GetEndPoint(0).Z;
			}
		}
		catch
		{
		}
		if (!(view_0 is ViewPlan { GenLevel: not null } viewPlan))
		{
			return view_0.Origin.Z;
		}
		return viewPlan.GenLevel.Elevation;
	}

	private void kRRU20pPZlq(object sender, RoutedEventArgs e)
	{
		if (((Selector)CmbSourceView).SelectedItem is View view)
		{
			List<View> list = (from v in QvkU2ST1QUL
				where v.IsSelected
				select v.TargetView).ToList();
			if (list.Count != 0)
			{
				string text = H54U2vP7kVG(view);
				Hide();
				try
				{
					List<Autodesk.Revit.DB.Grid> list2 = new FilteredElementCollector(huSU2yMGOae).OfClass(typeof(Autodesk.Revit.DB.Grid)).Cast<Autodesk.Revit.DB.Grid>().ToList();
					int num = 0;
					int num2 = 0;
					List<string> list3 = new List<string>();
					using (Transaction transaction = new Transaction(huSU2yMGOae, "Dong bo vi tri Grid 2D"))
					{
						transaction.Start();
						foreach (View item in list)
						{
							int num3 = 0;
							foreach (Autodesk.Revit.DB.Grid item2 in list2)
							{
								IList<Curve> list4 = null;
								try
								{
									list4 = item2.GetCurvesInView(DatumExtentType.ViewSpecific, view);
									if (list4 == null || list4.Count == 0)
									{
										list4 = item2.GetCurvesInView(DatumExtentType.Model, view);
									}
								}
								catch
								{
								}
								if (list4 == null || list4.Count == 0)
								{
									continue;
								}
								Curve curve = list4[0];
								Curve curve2 = null;
								if (!(text == "Mặt bằng"))
								{
									IList<Curve> list5 = null;
									try
									{
										list5 = item2.GetCurvesInView(DatumExtentType.ViewSpecific, item);
										if (list5 == null || list5.Count == 0)
										{
											list5 = item2.GetCurvesInView(DatumExtentType.Model, item);
										}
									}
									catch
									{
									}
									if (list5 != null && list5.Count > 0)
									{
										Curve curve3 = list5[0];
										if (curve is Line line && curve3 is Line line2)
										{
											XYZ endPoint = line.GetEndPoint(0);
											XYZ endPoint2 = line.GetEndPoint(1);
											XYZ endPoint3 = line2.GetEndPoint(0);
											XYZ endPoint4 = line2.GetEndPoint(1);
											XYZ endpoint = new XYZ(endPoint3.X, endPoint3.Y, endPoint.Z);
											XYZ endpoint2 = new XYZ(endPoint4.X, endPoint4.Y, endPoint2.Z);
											curve2 = Line.CreateBound(endpoint, endpoint2);
										}
									}
								}
								else
								{
									double z = tUuU2XpcwTq(item2, item);
									if (!(curve is Line line3))
									{
										if (curve is Arc arc)
										{
											XYZ endPoint5 = arc.GetEndPoint(0);
											XYZ endPoint6 = arc.GetEndPoint(1);
											XYZ xYZ = arc.Evaluate(0.5, normalized: true);
											XYZ end = new XYZ(endPoint5.X, endPoint5.Y, z);
											XYZ end2 = new XYZ(endPoint6.X, endPoint6.Y, z);
											XYZ pointOnArc = new XYZ(xYZ.X, xYZ.Y, z);
											curve2 = Arc.Create(end, end2, pointOnArc);
										}
									}
									else
									{
										XYZ endPoint7 = line3.GetEndPoint(0);
										XYZ endPoint8 = line3.GetEndPoint(1);
										XYZ endpoint3 = new XYZ(endPoint7.X, endPoint7.Y, z);
										XYZ endpoint4 = new XYZ(endPoint8.X, endPoint8.Y, z);
										curve2 = Line.CreateBound(endpoint3, endpoint4);
									}
								}
								if (curve2 == null)
								{
									continue;
								}
								try
								{
									try
									{
										item2.SetDatumExtentType(DatumEnds.End0, item, DatumExtentType.ViewSpecific);
										item2.SetDatumExtentType(DatumEnds.End1, item, DatumExtentType.ViewSpecific);
									}
									catch
									{
									}
									item2.SetCurveInView(DatumExtentType.ViewSpecific, item, curve2);
									try
									{
										if (item2.IsBubbleVisibleInView(DatumEnds.End0, view))
										{
											item2.ShowBubbleInView(DatumEnds.End0, item);
										}
										else
										{
											item2.HideBubbleInView(DatumEnds.End0, item);
										}
										if (!item2.IsBubbleVisibleInView(DatumEnds.End1, view))
										{
											item2.HideBubbleInView(DatumEnds.End1, item);
										}
										else
										{
											item2.ShowBubbleInView(DatumEnds.End1, item);
										}
									}
									catch
									{
									}
									if (text == "Mặt bằng")
									{
										try
										{
											double z2 = tUuU2XpcwTq(item2, item);
											Leader leader = item2.GetLeader(DatumEnds.End0, view);
											if (leader != null)
											{
												Leader leader2 = item2.GetLeader(DatumEnds.End0, item);
												if (leader2 == null)
												{
													leader2 = item2.AddLeader(DatumEnds.End0, item);
												}
												if (leader2 != null)
												{
													leader2.Elbow = new XYZ(leader.Elbow.X, leader.Elbow.Y, z2);
													leader2.End = new XYZ(leader.End.X, leader.End.Y, z2);
													item2.SetLeader(DatumEnds.End0, item, leader2);
												}
											}
											leader = item2.GetLeader(DatumEnds.End1, view);
											if (leader != null)
											{
												Leader leader3 = item2.GetLeader(DatumEnds.End1, item);
												if (leader3 == null)
												{
													leader3 = item2.AddLeader(DatumEnds.End1, item);
												}
												if (leader3 != null)
												{
													leader3.Elbow = new XYZ(leader.Elbow.X, leader.Elbow.Y, z2);
													leader3.End = new XYZ(leader.End.X, leader.End.Y, z2);
													item2.SetLeader(DatumEnds.End1, item, leader3);
												}
											}
										}
										catch
										{
										}
									}
									num3++;
									num2++;
								}
								catch (Exception ex)
								{
									list3.Add("- Luoi " + item2.Name + ": " + ex.Message);
								}
							}
							if (num3 > 0)
							{
								num++;
							}
						}
						transaction.Commit();
					}
					string text2 = $"Đã đồng bộ thành công trên {num}/{list.Count} View (Tổng cộng {num2} Lưới).";
					if (list3.Count > 0)
					{
						text2 = text2 + "\n\nMột số lỗi xảy ra:\n" + string.Join("\n", list3.Distinct().Take(10));
						if (list3.Distinct().Count() > 10)
						{
							text2 += $"\n... và {list3.Distinct().Count() - 10} lỗi khác.";
						}
					}
					TaskDialog.Show("Hoàn tất", text2);
					return;
				}
				catch (Exception ex2)
				{
					TaskDialog.Show("Lỗi", "Đã xảy ra lỗi: " + ex2.Message);
					return;
				}
				finally
				{
					ShowDialog();
				}
			}
			TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất một View đích để đồng bộ.");
		}
		else
		{
			TaskDialog.Show("Thông báo", "Vui lòng chọn View nguồn.");
		}
	}


	[CompilerGenerated]
	private double RFIU22F3b7N(Autodesk.Revit.DB.Grid grid_0)
	{
		return d2SU2PyO87Y(grid_0).X;
	}

	[CompilerGenerated]
	private double ydhU2fwacyp(Autodesk.Revit.DB.Grid grid_0)
	{
		return d2SU2PyO87Y(grid_0).Y;
	}

	internal static bool kRl4wDwG6hEwRuDR66Oy()
	{
		return SER9dZwGQvReOkUEI4BM == null;
	}
}

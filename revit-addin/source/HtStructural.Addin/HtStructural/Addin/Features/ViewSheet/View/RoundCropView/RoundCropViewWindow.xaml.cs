using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.ViewSheet.View.RoundCropView;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

using View = Autodesk.Revit.DB.View;

public partial class RoundCropViewWindow : BaseWindow, IComponentConnector
{
	public class eEKpDsT4wkwD2YTmcQ6p
	{
		[CompilerGenerated]
		private string LPuT4Q3QbNV = string.Empty;

		[CompilerGenerated]
		private ElementId j4BT46pdsBp = ElementId.InvalidElementId;

		internal static object sZoGwBrw8yMA44VCU9IJ;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return LPuT4Q3QbNV;
			}
			[CompilerGenerated]
			set
			{
				LPuT4Q3QbNV = value;
			}
		}

		public ElementId ElementId
		{
			[CompilerGenerated]
			get
			{
				return j4BT46pdsBp;
			}
			[CompilerGenerated]
			set
			{
				j4BT46pdsBp = value;
			}
		}

		internal static bool NPMZLArw53vKjtZj6mTB()
		{
			return sZoGwBrw8yMA44VCU9IJ == null;
		}
	}

	public class MGQt6UT4rvPLDKOJ99es
	{
		[CompilerGenerated]
		private string VdpT4XQ9N4q = string.Empty;

		[CompilerGenerated]
		private string qFKT40BQA4s = string.Empty;

		private static object WwgDZgrw1f5eN66ckleE;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return VdpT4XQ9N4q;
			}
			[CompilerGenerated]
			set
			{
				VdpT4XQ9N4q = value;
			}
		}

		public string Hex
		{
			[CompilerGenerated]
			get
			{
				return qFKT40BQA4s;
			}
			[CompilerGenerated]
			set
			{
				qFKT40BQA4s = value;
			}
		}

		internal static bool L8h4Y6rw779OjHdmhwHB()
		{
			return WwgDZgrw1f5eN66ckleE == null;
		}
	}

	public class V9ucY3T42tknQOBdoYtZ
	{
		[CompilerGenerated]
		private bool vEbT4fLAGuX;

		[CompilerGenerated]
		private string v7MT4I2X7i0 = string.Empty;

		[CompilerGenerated]
		private string gRNT4yp1vxt = string.Empty;

		[CompilerGenerated]
		private ElementId g5PT4SAcplP = ElementId.InvalidElementId;

		internal static object WWgIhJrwqrJst3lG9c0B;

		public bool IsSelected
		{
			[CompilerGenerated]
			get
			{
				return vEbT4fLAGuX;
			}
			[CompilerGenerated]
			set
			{
				vEbT4fLAGuX = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return v7MT4I2X7i0;
			}
			[CompilerGenerated]
			set
			{
				v7MT4I2X7i0 = value;
			}
		}

		public string Type
		{
			[CompilerGenerated]
			get
			{
				return gRNT4yp1vxt;
			}
			[CompilerGenerated]
			set
			{
				gRNT4yp1vxt = value;
			}
		}

		public ElementId ViewId
		{
			[CompilerGenerated]
			get
			{
				return g5PT4SAcplP;
			}
			[CompilerGenerated]
			set
			{
				g5PT4SAcplP = value;
			}
		}

		internal static bool d8P94brwgObDBwlXfYfX()
		{
			return WWgIhJrwqrJst3lG9c0B == null;
		}
	}

	private readonly UIApplication iwIoebMGIN;

	private readonly Document? Q2BolgO7yv;

	private RoundCropViewSettings HXeoMUL62w;

	private List<V9ucY3T42tknQOBdoYtZ> q2Xo9cFuQf = new List<V9ucY3T42tknQOBdoYtZ>();

	private List<V9ucY3T42tknQOBdoYtZ> w23oxilth2 = new List<V9ucY3T42tknQOBdoYtZ>();

	private bool aHFomQwPJk;

	internal static object bJhN8ChqfPv72xZBgVNe;

	public RoundCropViewWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		iwIoebMGIN = uiapplication_1;
		Q2BolgO7yv = uiapplication_1.ActiveUIDocument?.Document;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			HXeoMUL62w = RoundCropViewSettings.Load();
			if (Q2BolgO7yv == null)
			{
				TaskDialog.Show(Strings.Common_Dialog_Error, "Không có document đang mở.");
				Close();
				return;
			}
			yXV4gGAXmv();
			q084aHEe3N();
			Ol34KQbrWE();
			KcD4q023gq();
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
			Close();
		}
	}

	private void KcD4q023gq()
	{
		try
		{
			((System.Windows.Controls.Primitives.ToggleButton)chkTopLeft).IsChecked = HXeoMUL62w.CornerTopLeft;
			((System.Windows.Controls.Primitives.ToggleButton)chkTopRight).IsChecked = HXeoMUL62w.CornerTopRight;
			((System.Windows.Controls.Primitives.ToggleButton)chkBottomLeft).IsChecked = HXeoMUL62w.CornerBottomLeft;
			((System.Windows.Controls.Primitives.ToggleButton)chkBottomRight).IsChecked = HXeoMUL62w.CornerBottomRight;
			txtRadius.Text = HXeoMUL62w.RadiusMillimeters.ToString("F1");
			txtSegments.Text = HXeoMUL62w.Segments.ToString();
			if (((ItemsControl)cmbColor).Items.Count > 0)
			{
				MGQt6UT4rvPLDKOJ99es mGQt6UT4rvPLDKOJ99es = ((ItemsControl)cmbColor).Items.Cast<MGQt6UT4rvPLDKOJ99es>().FirstOrDefault((MGQt6UT4rvPLDKOJ99es mgqt6UT4rvPLDKOJ99es_0) => mgqt6UT4rvPLDKOJ99es_0.Hex.Equals(HXeoMUL62w.ColorHex, StringComparison.OrdinalIgnoreCase));
				if (mGQt6UT4rvPLDKOJ99es != null)
				{
					((Selector)cmbColor).SelectedItem = mGQt6UT4rvPLDKOJ99es;
				}
				else
				{
					((Selector)cmbColor).SelectedIndex = 0;
				}
			}
			((Selector)cmbWeight).SelectedIndex = Math.Max(0, Math.Min(9, HXeoMUL62w.LineWeight - 1));
			string executionScope = HXeoMUL62w.ExecutionScope;
			if (!(executionScope == "CurrentSheet"))
			{
				if (executionScope == "SelectViews")
				{
					((System.Windows.Controls.Primitives.ToggleButton)rbSelectViews).IsChecked = true;
				}
				else
				{
					((System.Windows.Controls.Primitives.ToggleButton)rbCurrentView).IsChecked = true;
				}
			}
			else
			{
				((System.Windows.Controls.Primitives.ToggleButton)rbCurrentSheet).IsChecked = true;
			}
		}
		catch (Exception)
		{
		}
	}

	private void yXV4gGAXmv()
	{
		List<eEKpDsT4wkwD2YTmcQ6p> list = new List<eEKpDsT4wkwD2YTmcQ6p>();
		foreach (LinePatternElement item in new FilteredElementCollector(Q2BolgO7yv).OfClass(typeof(LinePatternElement)))
		{
			list.Add(new eEKpDsT4wkwD2YTmcQ6p
			{
				Name = item.Name,
				ElementId = item.Id
			});
		}
		list = list.OrderBy((eEKpDsT4wkwD2YTmcQ6p p) => p.Name).ToList();
		((ItemsControl)cmbPattern).ItemsSource = list;
		eEKpDsT4wkwD2YTmcQ6p eEKpDsT4wkwD2YTmcQ6p2 = list.FirstOrDefault((eEKpDsT4wkwD2YTmcQ6p eEKpDsT4wkwD2YTmcQ6p_0) => eEKpDsT4wkwD2YTmcQ6p_0.Name == HXeoMUL62w.LinePatternName);
		if (eEKpDsT4wkwD2YTmcQ6p2 == null)
		{
			if (list.Any())
			{
				((Selector)cmbPattern).SelectedIndex = 0;
			}
		}
		else
		{
			((Selector)cmbPattern).SelectedItem = eEKpDsT4wkwD2YTmcQ6p2;
		}
	}

	private void q084aHEe3N()
	{
		List<MGQt6UT4rvPLDKOJ99es> itemsSource = new List<MGQt6UT4rvPLDKOJ99es>
		{
			new MGQt6UT4rvPLDKOJ99es
			{
				Name = "Đen",
				Hex = "#000000"
			},
			new MGQt6UT4rvPLDKOJ99es
			{
				Name = "Trắng",
				Hex = "#FFFFFF"
			},
			new MGQt6UT4rvPLDKOJ99es
			{
				Name = "Đỏ",
				Hex = "#FF0000"
			},
			new MGQt6UT4rvPLDKOJ99es
			{
				Name = "Xanh lá",
				Hex = "#00FF00"
			},
			new MGQt6UT4rvPLDKOJ99es
			{
				Name = "Xanh dương",
				Hex = "#0000FF"
			},
			new MGQt6UT4rvPLDKOJ99es
			{
				Name = "Vàng",
				Hex = "#FFFF00"
			},
			new MGQt6UT4rvPLDKOJ99es
			{
				Name = "Cam",
				Hex = "#FF8000"
			},
			new MGQt6UT4rvPLDKOJ99es
			{
				Name = "Tím",
				Hex = "#800080"
			},
			new MGQt6UT4rvPLDKOJ99es
			{
				Name = "Hồng",
				Hex = "#FF00FF"
			},
			new MGQt6UT4rvPLDKOJ99es
			{
				Name = "Xám",
				Hex = "#808080"
			},
			new MGQt6UT4rvPLDKOJ99es
			{
				Name = "Nâu",
				Hex = "#A52A2A"
			}
		};
		((ItemsControl)cmbColor).ItemsSource = itemsSource;
		((Selector)cmbColor).SelectedIndex = 0;
	}

	private void Ol34KQbrWE()
	{
		q2Xo9cFuQf.Clear();
		foreach (View item in from View v in new FilteredElementCollector(Q2BolgO7yv).OfClass(typeof(View))
			where !v.IsTemplate && v.CanBePrinted
			where v.ViewType == ViewType.FloorPlan || v.ViewType == ViewType.CeilingPlan || v.ViewType == ViewType.Section || v.ViewType == ViewType.Elevation
			select v)
		{
			q2Xo9cFuQf.Add(new V9ucY3T42tknQOBdoYtZ
			{
				Name = item.Name,
				Type = item.ViewType.ToString(),
				ViewId = item.Id
			});
		}
		w23oxilth2 = new List<V9ucY3T42tknQOBdoYtZ>(q2Xo9cFuQf);
		((ItemsControl)dgViews).ItemsSource = w23oxilth2;
	}

	private void S034EM9KRO(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)cmbColor)?.SelectedItem is MGQt6UT4rvPLDKOJ99es mGQt6UT4rvPLDKOJ99es)
		{
			try
			{
				System.Windows.Media.Color color = (System.Windows.Media.Color)ColorConverter.ConvertFromString(mGQt6UT4rvPLDKOJ99es.Hex);
				((Shape)colorPreview).Fill = new SolidColorBrush(color);
			}
			catch
			{
				((Shape)colorPreview).Fill = new SolidColorBrush(Colors.Black);
			}
		}
	}

	private void q4V44MwGVy(object sender, RoutedEventArgs e)
	{
		if (grpViewList == null || dgViews == null)
		{
			return;
		}
		bool flag = ((System.Windows.Controls.Primitives.ToggleButton)rbCurrentSheet).IsChecked == true || ((System.Windows.Controls.Primitives.ToggleButton)rbSelectViews).IsChecked == true;
		((UIElement)grpViewList).Visibility = ((!flag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		if (!flag)
		{
			return;
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)rbCurrentSheet).IsChecked != true)
		{
			if (((System.Windows.Controls.Primitives.ToggleButton)rbSelectViews).IsChecked == true)
			{
				Ol34KQbrWE();
			}
		}
		else
		{
			t994oekPeu();
		}
	}

	private void t994oekPeu()
	{
		q2Xo9cFuQf.Clear();
		if (iwIoebMGIN.ActiveUIDocument?.ActiveView is ViewSheet viewSheet && Q2BolgO7yv != null)
		{
			foreach (ElementId allPlacedView in viewSheet.GetAllPlacedViews())
			{
				if (Q2BolgO7yv.GetElement(allPlacedView) is View { IsTemplate: false } view)
				{
					q2Xo9cFuQf.Add(new V9ucY3T42tknQOBdoYtZ
					{
						Name = view.Name,
						Type = view.ViewType.ToString(),
						ViewId = view.Id,
						IsSelected = true
					});
				}
			}
		}
		w23oxilth2 = new List<V9ucY3T42tknQOBdoYtZ>(q2Xo9cFuQf);
		((ItemsControl)dgViews).ItemsSource = null;
		((ItemsControl)dgViews).ItemsSource = w23oxilth2;
	}

	private void l9M4kJvsK5(object sender, TextChangedEventArgs e)
	{
		if (dgViews == null || q2Xo9cFuQf == null)
		{
			return;
		}
		string qtCT48bkxH8 = ((System.Windows.Controls.TextBox)txtViewSearch)?.Text?.Trim().ToLower();
		if (!string.IsNullOrEmpty(qtCT48bkxH8) && !(qtCT48bkxH8 == "tìm kiếm view..."))
		{
			w23oxilth2 = q2Xo9cFuQf.Where((V9ucY3T42tknQOBdoYtZ v) => v.Name.ToLower().Contains(qtCT48bkxH8)).ToList();
		}
		else
		{
			w23oxilth2 = new List<V9ucY3T42tknQOBdoYtZ>(q2Xo9cFuQf);
		}
		((ItemsControl)dgViews).ItemsSource = null;
		((ItemsControl)dgViews).ItemsSource = w23oxilth2;
	}

	private void t474AFBe0D(object sender, RoutedEventArgs e)
	{
		if (txtViewSearch != null && ((System.Windows.Controls.TextBox)txtViewSearch).Text == "Tìm kiếm view...")
		{
			((System.Windows.Controls.TextBox)txtViewSearch).Text = "";
			((System.Windows.Controls.Control)txtViewSearch).Foreground = new SolidColorBrush(Colors.Black);
		}
	}

	private void JlA4FRr7gL(object sender, RoutedEventArgs e)
	{
		if (txtViewSearch != null && string.IsNullOrWhiteSpace(((System.Windows.Controls.TextBox)txtViewSearch).Text))
		{
			((System.Windows.Controls.TextBox)txtViewSearch).Text = "Tìm kiếm view...";
			((System.Windows.Controls.Control)txtViewSearch).Foreground = new SolidColorBrush(Colors.Gray);
		}
	}

	private void LTK4Y2Jn1D(object sender, RoutedEventArgs e)
	{
		if (qXj4pedCGE(out var string_))
		{
			Xed4tZ01MR();
			HXeoMUL62w.Save();
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_SavedSuccessfully);
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string_);
		}
	}

	private void Ql34dnWWqi(object sender, RoutedEventArgs e)
	{
		if (qXj4pedCGE(out var string_))
		{
			Xed4tZ01MR();
			HXeoMUL62w.Save();
			List<View> list = uJI4z3jt9m();
			if (list.Count == 0)
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, "Không có view nào để xử lý.");
				return;
			}
			int num = 0;
			int num2 = 0;
			List<string> list2 = new List<string>();
			using (Transaction transaction = new Transaction(Q2BolgO7yv, "Round Crop View"))
			{
				transaction.Start();
				foreach (View item in list)
				{
					try
					{
						ProcessView(item);
						num++;
					}
					catch (Exception ex)
					{
						num2++;
						list2.Add(item.Name + ": " + ex.Message);
					}
				}
				transaction.Commit();
			}
			string text = $"Đã xử lý {num} view thành công.";
			if (num2 > 0)
			{
				text = text + $"\nLỗi: {num2} view.\n\n" + string.Join("\n", list2.Take(5));
				if (list2.Count > 5)
				{
					text += $"\n... và {list2.Count - 5} lỗi khác.";
				}
			}
			TaskDialog.Show(Strings.Common_Dialog_Result, text);
			DialogResult = true;
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string_);
		}
	}

	private bool qXj4pedCGE(out string string_0)
	{
		string_0 = string.Empty;
		if (double.TryParse(txtRadius.Text, out var result) && result > 0.0)
		{
			if (!int.TryParse(txtSegments.Text, out var result2) || result2 < 3)
			{
				string_0 = "Số đoạn phải là số nguyên >= 3.";
				return false;
			}
			if (((Selector)cmbPattern).SelectedItem != null)
			{
				if (((Selector)cmbColor).SelectedItem != null)
				{
					return true;
				}
				string_0 = "Vui lòng chọn màu.";
				return false;
			}
			string_0 = "Vui lòng chọn Pattern.";
			return false;
		}
		string_0 = "Bán kính bo phải là số dương.";
		return false;
	}

	private void Xed4tZ01MR()
	{
		HXeoMUL62w.CornerTopLeft = ((System.Windows.Controls.Primitives.ToggleButton)chkTopLeft).IsChecked == true;
		HXeoMUL62w.CornerTopRight = ((System.Windows.Controls.Primitives.ToggleButton)chkTopRight).IsChecked == true;
		HXeoMUL62w.CornerBottomLeft = ((System.Windows.Controls.Primitives.ToggleButton)chkBottomLeft).IsChecked == true;
		HXeoMUL62w.CornerBottomRight = ((System.Windows.Controls.Primitives.ToggleButton)chkBottomRight).IsChecked == true;
		HXeoMUL62w.RadiusMillimeters = double.Parse(txtRadius.Text);
		HXeoMUL62w.Segments = int.Parse(txtSegments.Text);
		if (((Selector)cmbColor).SelectedItem is MGQt6UT4rvPLDKOJ99es mGQt6UT4rvPLDKOJ99es)
		{
			HXeoMUL62w.ColorHex = mGQt6UT4rvPLDKOJ99es.Hex;
		}
		HXeoMUL62w.LineWeight = ((Selector)cmbWeight).SelectedIndex + 1;
		if (((Selector)cmbPattern).SelectedItem is eEKpDsT4wkwD2YTmcQ6p eEKpDsT4wkwD2YTmcQ6p2)
		{
			HXeoMUL62w.LinePatternName = eEKpDsT4wkwD2YTmcQ6p2.Name;
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)rbCurrentSheet).IsChecked != true)
		{
			if (((System.Windows.Controls.Primitives.ToggleButton)rbSelectViews).IsChecked == true)
			{
				HXeoMUL62w.ExecutionScope = "SelectViews";
			}
			else
			{
				HXeoMUL62w.ExecutionScope = "CurrentView";
			}
		}
		else
		{
			HXeoMUL62w.ExecutionScope = "CurrentSheet";
		}
	}

	private List<View> uJI4z3jt9m()
	{
		List<View> list = new List<View>();
		if (((System.Windows.Controls.Primitives.ToggleButton)rbCurrentView).IsChecked != true)
		{
			if (((System.Windows.Controls.Primitives.ToggleButton)rbCurrentSheet).IsChecked != true)
			{
				if (((System.Windows.Controls.Primitives.ToggleButton)rbSelectViews).IsChecked == true)
				{
					List<V9ucY3T42tknQOBdoYtZ> list2 = w23oxilth2.Where((V9ucY3T42tknQOBdoYtZ v) => v.IsSelected).ToList();
					if (Q2BolgO7yv != null)
					{
						foreach (V9ucY3T42tknQOBdoYtZ item3 in list2)
						{
							if (Q2BolgO7yv.GetElement(item3.ViewId) is View item)
							{
								list.Add(item);
							}
						}
					}
				}
			}
			else
			{
				List<V9ucY3T42tknQOBdoYtZ> list3 = w23oxilth2.Where((V9ucY3T42tknQOBdoYtZ v) => v.IsSelected).ToList();
				if (Q2BolgO7yv != null)
				{
					foreach (V9ucY3T42tknQOBdoYtZ item4 in list3)
					{
						if (Q2BolgO7yv.GetElement(item4.ViewId) is View item2)
						{
							list.Add(item2);
						}
					}
				}
			}
		}
		else
		{
			View view = iwIoebMGIN.ActiveUIDocument?.ActiveView;
			if (view != null && !view.IsTemplate)
			{
				list.Add(view);
			}
		}
		return list;
	}

	private void ProcessView(View view)
	{
		if (!view.CropBoxActive)
		{
			view.CropBoxActive = true;
		}
		try
		{
			view.CropBoxVisible = true;
		}
		catch
		{
		}
		ViewCropRegionShapeManager cropRegionShapeManager = view.GetCropRegionShapeManager();
		if (cropRegionShapeManager == null)
		{
			throw new InvalidOperationException("View không hỗ trợ CropRegionShapeManager.");
		}
		try
		{
			cropRegionShapeManager.RemoveCropRegionShape();
		}
		catch
		{
		}
		IList<CurveLoop> cropShape = cropRegionShapeManager.GetCropShape();
		if (cropShape == null || cropShape.Count == 0)
		{
			throw new InvalidOperationException("Không lấy được CropShape.");
		}
		CurveLoop curveLoop = cropShape[0];
		List<Curve> list = new List<Curve>();
		foreach (Curve item in curveLoop)
		{
			list.Add(item);
		}
		List<Autodesk.Revit.DB.Line> list2 = list.OfType<Autodesk.Revit.DB.Line>().ToList();
		if (list2.Count < 4)
		{
			throw new InvalidOperationException($"CropView phải có ít nhất 4 cạnh. Hiện tại có {list2.Count} line và {list.Count - list2.Count} arc.");
		}
		List<XYZ> list_ = ((list2.Count == 4 && list.Count == 4) ? fJDonZQyW3(list2) : K0soVbTeJP(list));
		double double_ = HXeoMUL62w.RadiusMillimeters / 304.8;
		List<Curve> list3 = sQ5osUYw9q(list_, double_);
		CurveLoop curveLoop2 = new CurveLoop();
		foreach (Curve item2 in list3)
		{
			curveLoop2.Append(item2);
		}
		cropRegionShapeManager.SetCropShape(curveLoop2);
		vNOoUS6biu(view, cropRegionShapeManager);
	}

	private List<XYZ> K0soVbTeJP(List<Curve> list_2)
	{
		List<XYZ> list = new List<XYZ>();
		foreach (Curve item in list_2)
		{
			list.Add(item.GetEndPoint(0));
			list.Add(item.GetEndPoint(1));
		}
		if (list.Count != 0)
		{
			Curve curve = list_2[0];
			XYZ endPoint = curve.GetEndPoint(0);
			(curve.GetEndPoint(1) - endPoint).Normalize();
			double num = 0.001;
			bool flag = list.Max((XYZ p) => p.X) - list.Min((XYZ p) => p.X) > num;
			bool flag2 = list.Max((XYZ p) => p.Y) - list.Min((XYZ p) => p.Y) > num;
			if (list.Max((XYZ p) => p.Z) - list.Min((XYZ p) => p.Z) > num)
			{
				if (flag)
				{
					if (flag2)
					{
						double x = list.Min((XYZ p) => p.X);
						double x2 = list.Max((XYZ p) => p.X);
						double y = list.Min((XYZ p) => p.Y);
						double y2 = list.Max((XYZ p) => p.Y);
						double z = list.Average((XYZ p) => p.Z);
						return new List<XYZ>
						{
							new XYZ(x, y, z),
							new XYZ(x2, y, z),
							new XYZ(x2, y2, z),
							new XYZ(x, y2, z)
						};
					}
					double x3 = list.Min((XYZ p) => p.X);
					double x4 = list.Max((XYZ p) => p.X);
					double y3 = list[0].Y;
					double z2 = list.Min((XYZ p) => p.Z);
					double z3 = list.Max((XYZ p) => p.Z);
					return new List<XYZ>
					{
						new XYZ(x3, y3, z2),
						new XYZ(x4, y3, z2),
						new XYZ(x4, y3, z3),
						new XYZ(x3, y3, z3)
					};
				}
				double x5 = list[0].X;
				double y4 = list.Min((XYZ p) => p.Y);
				double y5 = list.Max((XYZ p) => p.Y);
				double z4 = list.Min((XYZ p) => p.Z);
				double z5 = list.Max((XYZ p) => p.Z);
				return new List<XYZ>
				{
					new XYZ(x5, y4, z4),
					new XYZ(x5, y5, z4),
					new XYZ(x5, y5, z5),
					new XYZ(x5, y4, z5)
				};
			}
			double x6 = list.Min((XYZ p) => p.X);
			double x7 = list.Max((XYZ p) => p.X);
			double y6 = list.Min((XYZ p) => p.Y);
			double y7 = list.Max((XYZ p) => p.Y);
			double z6 = list[0].Z;
			return new List<XYZ>
			{
				new XYZ(x6, y6, z6),
				new XYZ(x7, y6, z6),
				new XYZ(x7, y7, z6),
				new XYZ(x6, y7, z6)
			};
		}
		throw new InvalidOperationException("Không có điểm nào trong crop region.");
	}

	private List<XYZ> fJDonZQyW3(List<Autodesk.Revit.DB.Line> list_2)
	{
		List<XYZ> list = new List<XYZ>();
		foreach (Autodesk.Revit.DB.Line item17 in list_2)
		{
			list.Add(item17.GetEndPoint(0));
			list.Add(item17.GetEndPoint(1));
		}
		List<XYZ> list2 = new List<XYZ>();
		foreach (XYZ item18 in list)
		{
			bool flag = false;
			foreach (XYZ item19 in list2)
			{
				if (!(item18.DistanceTo(item19) >= 0.001))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list2.Add(item18);
			}
		}
		if (list2.Count == 4)
		{
			double num = 0.001;
			bool flag2 = list2.Max((XYZ p) => p.X) - list2.Min((XYZ p) => p.X) > num;
			bool flag3 = list2.Max((XYZ p) => p.Y) - list2.Min((XYZ p) => p.Y) > num;
			List<XYZ> list3;
			if (list2.Max((XYZ p) => p.Z) - list2.Min((XYZ p) => p.Z) > num)
			{
				if (flag2)
				{
					if (flag3)
					{
						list3 = (from p in list2
							orderby p.Y, p.X
							select p).ToList();
						XYZ item = ((list3[0].X >= list3[1].X) ? list3[1] : list3[0]);
						XYZ item2 = ((list3[0].X <= list3[1].X) ? list3[1] : list3[0]);
						XYZ item3 = ((list3[2].X >= list3[3].X) ? list3[3] : list3[2]);
						XYZ item4 = ((list3[2].X <= list3[3].X) ? list3[3] : list3[2]);
						return new List<XYZ> { item, item2, item4, item3 };
					}
					list3 = (from p in list2
						orderby p.Z, p.X
						select p).ToList();
					XYZ item5 = ((list3[0].X >= list3[1].X) ? list3[1] : list3[0]);
					XYZ item6 = ((list3[0].X <= list3[1].X) ? list3[1] : list3[0]);
					XYZ item7 = ((list3[2].X >= list3[3].X) ? list3[3] : list3[2]);
					XYZ item8 = ((list3[2].X <= list3[3].X) ? list3[3] : list3[2]);
					return new List<XYZ> { item5, item6, item8, item7 };
				}
				list3 = (from p in list2
					orderby p.Z, p.Y
					select p).ToList();
				XYZ item9 = ((list3[0].Y >= list3[1].Y) ? list3[1] : list3[0]);
				XYZ item10 = ((list3[0].Y <= list3[1].Y) ? list3[1] : list3[0]);
				XYZ item11 = ((list3[2].Y >= list3[3].Y) ? list3[3] : list3[2]);
				XYZ item12 = ((list3[2].Y <= list3[3].Y) ? list3[3] : list3[2]);
				return new List<XYZ> { item9, item10, item12, item11 };
			}
			list3 = (from p in list2
				orderby p.Y, p.X
				select p).ToList();
			XYZ item13 = ((list3[0].X >= list3[1].X) ? list3[1] : list3[0]);
			XYZ item14 = ((list3[0].X <= list3[1].X) ? list3[1] : list3[0]);
			XYZ item15 = ((list3[2].X >= list3[3].X) ? list3[3] : list3[2]);
			XYZ item16 = ((list3[2].X <= list3[3].X) ? list3[3] : list3[2]);
			return new List<XYZ> { item13, item14, item16, item15 };
		}
		throw new InvalidOperationException("Không tìm thấy 4 góc của hình chữ nhật.");
	}

	private List<Curve> sQ5osUYw9q(List<XYZ> list_2, double double_0)
	{
		List<Curve> list = new List<Curve>();
		bool[] array = new bool[4] { HXeoMUL62w.CornerBottomLeft, HXeoMUL62w.CornerBottomRight, HXeoMUL62w.CornerTopRight, HXeoMUL62w.CornerTopLeft };
		for (int i = 0; i < 4; i++)
		{
			XYZ xYZ = list_2[i];
			XYZ source = list_2[(i + 1) % 4];
			double num = xYZ.DistanceTo(source);
			if (!(double_0 * 2.0 <= num))
			{
				throw new InvalidOperationException($"Bán kính bo ({double_0 * 304.8:F0}mm) quá lớn so với độ dài cạnh ({num * 304.8:F0}mm). Giảm bán kính xuống.");
			}
		}
		XYZ xYZ2 = null;
		XYZ xYZ3 = null;
		for (int j = 0; j < 4; j++)
		{
			XYZ xYZ4 = list_2[j];
			XYZ xYZ5 = list_2[(j + 1) % 4];
			XYZ xYZ6 = (list_2[(j + 3) % 4] - xYZ4).Normalize();
			XYZ xYZ7 = (xYZ5 - xYZ4).Normalize();
			XYZ xYZ8 = xYZ4 + xYZ6 * double_0;
			XYZ xYZ9 = xYZ4 + xYZ7 * double_0;
			if (j == 0)
			{
				if (!array[0])
				{
					xYZ2 = xYZ4;
					xYZ3 = xYZ4;
				}
				else
				{
					xYZ2 = xYZ8;
					xYZ3 = xYZ8;
				}
			}
			if (!array[j])
			{
				if (xYZ3 != null && xYZ3.DistanceTo(xYZ4) > 0.001)
				{
					list.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ3, xYZ4));
				}
				xYZ3 = xYZ4;
				continue;
			}
			List<Curve> collection = DYUoHlDCyT(xYZ4, xYZ8, xYZ9, HXeoMUL62w.Segments);
			if (xYZ3 != null && xYZ3.DistanceTo(xYZ8) > 0.001)
			{
				list.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ3, xYZ8));
			}
			list.AddRange(collection);
			xYZ3 = xYZ9;
		}
		if (xYZ3 != null && xYZ2 != null && xYZ3.DistanceTo(xYZ2) > 0.001)
		{
			list.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ3, xYZ2));
		}
		return list;
	}

	private List<Curve> DYUoHlDCyT(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, int int_0)
	{
		List<Curve> list = new List<Curve>();
		XYZ xYZ = (xyz_1 - xyz_0).Normalize();
		XYZ xYZ2 = (xyz_2 - xyz_0).Normalize();
		double num = Math.Acos(Math.Max(-1.0, Math.Min(1.0, xYZ.DotProduct(xYZ2))));
		double a = num / 2.0;
		if (!(Math.Abs(num) >= 0.001) || !(Math.Abs(Math.PI - num) >= 0.001))
		{
			list.Add(Autodesk.Revit.DB.Line.CreateBound(xyz_1, xyz_2));
			return list;
		}
		XYZ xYZ3 = (xYZ + xYZ2).Normalize();
		double num2 = (xyz_1 - xyz_0).GetLength() / Math.Tan(a) / Math.Sin(a);
		XYZ xYZ4 = xyz_0 + xYZ3 * num2;
		double length = (xyz_1 - xYZ4).GetLength();
		XYZ xYZ5 = (xyz_1 - xYZ4).Normalize();
		XYZ xYZ6 = (xyz_2 - xYZ4).Normalize();
		double num3 = Math.Acos(Math.Max(-1.0, Math.Min(1.0, xYZ5.DotProduct(xYZ6))));
		XYZ xYZ7 = xyz_1;
		for (int i = 1; i <= int_0; i++)
		{
			double num4 = (double)i / (double)int_0;
			double num5 = Math.Sin(num3);
			if (Math.Abs(num5) >= 0.0001)
			{
				double num6 = Math.Sin((1.0 - num4) * num3) / num5;
				double num7 = Math.Sin(num4 * num3) / num5;
				XYZ xYZ8 = (xYZ5 * num6 + xYZ6 * num7).Normalize();
				XYZ xYZ9 = xYZ4 + xYZ8 * length;
				if (!(xYZ7.DistanceTo(xYZ9) <= 0.0001))
				{
					list.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ7, xYZ9));
				}
				xYZ7 = xYZ9;
			}
			else
			{
				XYZ xYZ10 = (xYZ5 * (1.0 - num4) + xYZ6 * num4).Normalize();
				XYZ xYZ11 = xYZ4 + xYZ10 * length;
				if (!(xYZ7.DistanceTo(xYZ11) <= 0.0001))
				{
					list.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ7, xYZ11));
				}
				xYZ7 = xYZ11;
			}
		}
		return list;
	}

	private void vNOoUS6biu(View view_0, ViewCropRegionShapeManager viewCropRegionShapeManager_0)
	{
		try
		{
			string text = HXeoMUL62w.ColorHex.TrimStart('#');
			byte red = byte.Parse(text.Substring(0, 2), NumberStyles.HexNumber);
			byte green = byte.Parse(text.Substring(2, 2), NumberStyles.HexNumber);
			byte blue = byte.Parse(text.Substring(4, 2), NumberStyles.HexNumber);
			Autodesk.Revit.DB.Color projectionLineColor = new Autodesk.Revit.DB.Color(red, green, blue);
			ElementId elementId = ElementId.InvalidElementId;
			if (((Selector)cmbPattern)?.SelectedItem is eEKpDsT4wkwD2YTmcQ6p eEKpDsT4wkwD2YTmcQ6p2)
			{
				elementId = eEKpDsT4wkwD2YTmcQ6p2.ElementId;
			}
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			overrideGraphicSettings.SetProjectionLineColor(projectionLineColor);
			overrideGraphicSettings.SetProjectionLineWeight(HXeoMUL62w.LineWeight);
			if (elementId != ElementId.InvalidElementId)
			{
				overrideGraphicSettings.SetProjectionLinePatternId(elementId);
			}
			ElementId elementId2 = ECgoLeemuE(view_0);
			if (elementId2 != null && elementId2 != ElementId.InvalidElementId)
			{
				view_0.SetElementOverrides(elementId2, overrideGraphicSettings);
			}
		}
		catch (Exception)
		{
		}
	}

	private ElementId ECgoLeemuE(View view_0)
	{
		try
		{
			ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
			MethodInfo method = cropRegionShapeManager.GetType().GetMethod("GetCropRegionShapeId");
			if (method != null)
			{
				ElementId elementId = method.Invoke(cropRegionShapeManager, null) as ElementId;
				if (elementId != null && elementId != ElementId.InvalidElementId)
				{
					return elementId;
				}
			}
			BuiltInCategory[] array = new BuiltInCategory[2]
			{
				BuiltInCategory.OST_Viewers,
				BuiltInCategory.OST_SectionBox
			};
			foreach (BuiltInCategory category in array)
			{
				try
				{
					foreach (Element item in new FilteredElementCollector(Q2BolgO7yv, view_0.Id).OfCategory(category).WhereElementIsNotElementType())
					{
						if (item != null)
						{
							return item.Id;
						}
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception)
		{
		}
		return ElementId.InvalidElementId;
	}


	[CompilerGenerated]
	private bool SyJoCvaWRi(MGQt6UT4rvPLDKOJ99es mgqt6UT4rvPLDKOJ99es_0)
	{
		return mgqt6UT4rvPLDKOJ99es_0.Hex.Equals(HXeoMUL62w.ColorHex, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool CkMoijPq96(eEKpDsT4wkwD2YTmcQ6p eEKpDsT4wkwD2YTmcQ6p_0)
	{
		return eEKpDsT4wkwD2YTmcQ6p_0.Name == HXeoMUL62w.LinePatternName;
	}

	internal static bool h6qHw6hqIBWS8xA45jOY()
	{
		return bJhN8ChqfPv72xZBgVNe == null;
	}
}

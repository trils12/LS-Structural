using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Controls;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

using Geometry = System.Windows.Media.Geometry;

public partial class BeamQuickLayoutWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private struct mbGUrt3wGyq7oayZNbFI
	{
		public string TargetType;

		public int IWM3whVE8j2;

		public int jn23wwCqVCN;

		public double X;

		public double Y;

		public double Radius;

		public double dBl3wQXR5ta;

		public double Cl33w6C0YYN;

		public double uDB3wruetn1;

		public double jxH3wXIATfR;
	}

	private bool QaTsBkrIsp1 = true;

	private bool xvwsBARFj8m;

	private double ekMsBFhviwr = 690.0;

	private double frYsBYTEa2X = 560.0;

	private bool LF8sBdjeEFU;

	private object TemsBpPPP01;

	private Border jiMsBtQtSO7;

	private TextBlock Ml5sBz7wasA;

	private Button LZXsGVjyqT7;

	private TextBlock fOTsGna7LPD;

	private Button glesGsxO2qM;

	private TextBlock Ca0sGHZ8R4K;

	private Path pThsGUdqrKs;

	private string IqdsGLJ4rmN = "clink";

	private int? wBesGCvUyB9;

	private readonly List<mbGUrt3wGyq7oayZNbFI> o6UsGivyYBy = new List<mbGUrt3wGyq7oayZNbFI>();

	private int? vBjsGe1aPQP;

	private int? wp4sGlFforc;

	private bool TTnsGMdyXcX;

	private static object Ik4yFbwlGfNTYDM4ZeBf;

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtr", SetLastError = true)]
	private static extern nint HDCsBVCUqtH(nint intptr_0, int int_0, nint intptr_1);

	[DllImport("user32.dll", EntryPoint = "SetWindowLong", SetLastError = true)]
	private static extern nint JUpsBnJIPmY(nint intptr_0, int int_0, nint intptr_1);

	private static void sWhsBsraKoV(nint intptr_0, nint intptr_1)
	{
		if (intptr_0 == IntPtr.Zero || intptr_1 == IntPtr.Zero)
		{
			return;
		}
		try
		{
			if (IntPtr.Size != 8)
			{
				JUpsBnJIPmY(intptr_0, -8, intptr_1);
			}
			else
			{
				HDCsBVCUqtH(intptr_0, -8, intptr_1);
			}
		}
		catch
		{
		}
	}

	public BeamQuickLayoutWindow()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		InitializeComponent();
		Loaded += WhGsBLKAG8E;
		DataContextChanged += OdOsBH4a5lg;
	}

	private void OdOsBH4a5lg(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			beamQuickLayoutViewModel.OnSectionPreviewInvalidated = () =>
			{
				((DispatcherObject)this).Dispatcher.InvokeAsync((Action)icAsBOV8xRM);
			};
		}
		icAsBOV8xRM();
	}

	protected override void TrySetRevitOwner()
	{
		try
		{
			Window window = UNOsBUio5xH();
			if (window != null && QaTsBkrIsp1)
			{
				nint handle = new WindowInteropHelper(window).Handle;
				if (handle != IntPtr.Zero)
				{
					new WindowInteropHelper(this).Owner = handle;
					return;
				}
			}
		}
		catch
		{
		}
		base.TrySetRevitOwner();
	}

	private Window UNOsBUio5xH()
	{
		try
		{
			if (Application.Current?.Windows == null)
			{
				return null;
			}
			foreach (Window window in Application.Current.Windows)
			{
				if (window != null && window != this && window.IsVisible && ((object)window).GetType().Name == "BeamDetailingWindow")
				{
					return window;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private void WhGsBLKAG8E(object sender, RoutedEventArgs e)
	{
		IqisBCfcX39();
		anBsBlugyQO();
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			beamQuickLayoutViewModel.OnSectionPreviewInvalidated = () =>
			{
				((DispatcherObject)this).Dispatcher.InvokeAsync((Action)icAsBOV8xRM);
			};
			smlsBZPTVAX(beamQuickLayoutViewModel.DrawModeFilter);
		}
		JhusBDVLoK7();
		icAsBOV8xRM();
	}

	private void IqisBCfcX39()
	{
		if (LF8sBdjeEFU)
		{
			return;
		}
		try
		{
			TemsBpPPP01 = Content as Border;
			if (!(((Decorator)TemsBpPPP01)?.Child is DockPanel dockPanel))
			{
				return;
			}
			foreach (StatusFooter item in dockPanel.Children.OfType<StatusFooter>().ToList())
			{
				item.Visibility = Visibility.Collapsed;
			}
			if (!(dockPanel.Children.OfType<Border>().FirstOrDefault()?.Child is Grid grid) || grid.Children.Count < 2)
			{
				return;
			}
			TextBlock textBlock = grid.Children[0] as TextBlock;
			StackPanel stackPanel = grid.Children[1] as StackPanel;
			if (textBlock != null && stackPanel != null)
			{
				grid.Children.Remove(textBlock);
				StackPanel stackPanel2 = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					VerticalAlignment = VerticalAlignment.Center
				};
				stackPanel2.Children.Add(textBlock);
				Ml5sBz7wasA = new TextBlock
				{
					Text = "Luôn nằm trên UI Vẽ thép dầm",
					FontSize = 10.5,
					FontWeight = FontWeights.Medium,
					Foreground = new SolidColorBrush(Color.FromRgb(148, 154, 177)),
					VerticalAlignment = VerticalAlignment.Center
				};
				jiMsBtQtSO7 = new Border
				{
					Background = new SolidColorBrush(Color.FromRgb(20, 21, 27)),
					BorderBrush = new SolidColorBrush(Color.FromRgb(50, 53, 68)),
					BorderThickness = new Thickness(1.0),
					CornerRadius = new CornerRadius(2.0),
					Padding = new Thickness(7.0, 1.0, 7.0, 1.0),
					Margin = new Thickness(8.0, 0.0, 0.0, 0.0),
					VerticalAlignment = VerticalAlignment.Center,
					Child = Ml5sBz7wasA
				};
				stackPanel2.Children.Add(jiMsBtQtSO7);
				Grid.SetColumn(stackPanel2, 0);
				grid.Children.Insert(0, stackPanel2);
				Path path = new Path
				{
					Data = Geometry.Parse("M12,17 L12,22 M5,17 H19 V15.2 L17,14 V6 H18 V3 H6 V6 H7 V14 L5,15.2 Z"),
					StrokeThickness = 1.6,
					Width = 11.0,
					Height = 11.0,
					Stretch = Stretch.Uniform,
					VerticalAlignment = VerticalAlignment.Center,
					Margin = new Thickness(0.0, 0.0, 5.0, 0.0)
				};
				path.SetBinding(Shape.StrokeProperty, new Binding("Foreground")
				{
					RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(Button), 1)
				});
				fOTsGna7LPD = new TextBlock
				{
					Text = "Đã ghim nổi",
					FontSize = 11.0,
					FontWeight = FontWeights.SemiBold,
					VerticalAlignment = VerticalAlignment.Center
				};
				StackPanel stackPanel3 = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					VerticalAlignment = VerticalAlignment.Center
				};
				stackPanel3.Children.Add(path);
				stackPanel3.Children.Add(fOTsGna7LPD);
				LZXsGVjyqT7 = new Button
				{
					Content = stackPanel3,
					Height = 22.0,
					Padding = new Thickness(8.0, 0.0, 8.0, 0.0),
					Margin = new Thickness(0.0, 0.0, 5.0, 0.0),
					Cursor = Cursors.Hand,
					VerticalAlignment = VerticalAlignment.Center,
					ToolTip = "Ghim cửa sổ luôn nổi phía trên giao diện Vẽ thép dầm"
				};
				LZXsGVjyqT7.Click += (object sender, RoutedEventArgs e) =>
				{
					Py6sBM4uy0M();
				};
				pThsGUdqrKs = new Path
				{
					Data = Geometry.Parse("M18,15 L12,9 L6,15"),
					StrokeThickness = 1.8,
					Width = 10.0,
					Height = 10.0,
					Stretch = Stretch.Uniform,
					VerticalAlignment = VerticalAlignment.Center,
					Margin = new Thickness(0.0, 0.0, 5.0, 0.0)
				};
				pThsGUdqrKs.SetBinding(Shape.StrokeProperty, new Binding("Foreground")
				{
					RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(Button), 1)
				});
				Ca0sGHZ8R4K = new TextBlock
				{
					Text = "Thu gọn",
					FontSize = 11.0,
					FontWeight = FontWeights.SemiBold,
					VerticalAlignment = VerticalAlignment.Center
				};
				StackPanel stackPanel4 = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					VerticalAlignment = VerticalAlignment.Center
				};
				stackPanel4.Children.Add(pThsGUdqrKs);
				stackPanel4.Children.Add(Ca0sGHZ8R4K);
				glesGsxO2qM = new Button
				{
					Content = stackPanel4,
					Height = 22.0,
					Padding = new Thickness(8.0, 0.0, 8.0, 0.0),
					Margin = new Thickness(0.0, 0.0, 5.0, 0.0),
					Cursor = Cursors.Hand,
					VerticalAlignment = VerticalAlignment.Center,
					ToolTip = "Thu gọn cửa sổ thành thanh mỏng để xem và thao tác với giao diện Vẽ thép dầm bên dưới"
				};
				glesGsxO2qM.Click += (object sender, RoutedEventArgs e) =>
				{
					eBKsBxnA7oN();
				};
				stackPanel.Children.Insert(0, LZXsGVjyqT7);
				stackPanel.Children.Insert(1, glesGsxO2qM);
				SAEsBenaqwT();
				LF8sBdjeEFU = true;
			}
		}
		catch (Exception)
		{
		}
	}

	private void B0fsBiasRhK(Button button_2, bool bool_4)
	{
		if (button_2 != null)
		{
			if (!bool_4)
			{
				button_2.Background = new SolidColorBrush(Color.FromRgb(20, 21, 27));
				button_2.BorderBrush = new SolidColorBrush(Color.FromRgb(50, 53, 68));
				button_2.Foreground = new SolidColorBrush(Color.FromRgb(148, 154, 177));
			}
			else
			{
				button_2.Background = new SolidColorBrush(Color.FromRgb(74, 82, 104));
				button_2.BorderBrush = new SolidColorBrush(Color.FromRgb(100, 110, 133));
				button_2.Foreground = Brushes.White;
			}
			button_2.BorderThickness = new Thickness(1.0);
		}
	}

	private void SAEsBenaqwT()
	{
		B0fsBiasRhK(LZXsGVjyqT7, QaTsBkrIsp1);
		B0fsBiasRhK(glesGsxO2qM, xvwsBARFj8m);
		if (fOTsGna7LPD != null)
		{
			fOTsGna7LPD.Text = (QaTsBkrIsp1 ? "Đã ghim nổi" : "Ghim nổi");
		}
		if (Ml5sBz7wasA != null)
		{
			Ml5sBz7wasA.Text = (QaTsBkrIsp1 ? "Luôn nằm trên UI Vẽ thép dầm" : "Chế độ cửa sổ thường");
		}
		if (TemsBpPPP01 != null)
		{
			((Border)TemsBpPPP01).BorderBrush = ((!QaTsBkrIsp1) ? new SolidColorBrush(Color.FromRgb(50, 53, 68)) : new SolidColorBrush(Color.FromRgb(100, 110, 133)));
		}
		if (Ca0sGHZ8R4K != null)
		{
			Ca0sGHZ8R4K.Text = (xvwsBARFj8m ? "Mở rộng" : "Thu gọn");
		}
		if (pThsGUdqrKs != null)
		{
			pThsGUdqrKs.Data = Geometry.Parse((!xvwsBARFj8m) ? "M18,15 L12,9 L6,15" : "M6,9 L12,15 L18,9");
		}
	}

	private void anBsBlugyQO()
	{
		try
		{
			nint handle = new WindowInteropHelper(this).Handle;
			if (handle == IntPtr.Zero)
			{
				return;
			}
			Window window = UNOsBUio5xH();
			if (QaTsBkrIsp1 && window != null)
			{
				nint handle2 = new WindowInteropHelper(window).Handle;
				if (handle2 != IntPtr.Zero)
				{
					sWhsBsraKoV(handle, handle2);
				}
			}
			else
			{
				nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
				if (mainWindowHandle != IntPtr.Zero)
				{
					sWhsBsraKoV(handle, mainWindowHandle);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void Py6sBM4uy0M()
	{
		QaTsBkrIsp1 = !QaTsBkrIsp1;
		anBsBlugyQO();
		SAEsBenaqwT();
	}

	private void A8esB9KxFvC(object sender, RoutedEventArgs e)
	{
		eBKsBxnA7oN();
	}

	private void eBKsBxnA7oN()
	{
		xvwsBARFj8m = !xvwsBARFj8m;
		if (xvwsBARFj8m)
		{
			if (WindowState == WindowState.Maximized)
			{
				WindowState = WindowState.Normal;
			}
			if (!(ActualHeight <= 200.0))
			{
				ekMsBFhviwr = ActualHeight;
			}
			if (!(MinHeight <= 200.0))
			{
				frYsBYTEa2X = MinHeight;
			}
			((UIElement)ExpandedWorkspaceGrid).Visibility = Visibility.Collapsed;
			((UIElement)CollapsedMiniBar).Visibility = Visibility.Visible;
			MinHeight = 72.0;
			Height = 72.0;
		}
		else
		{
			((UIElement)CollapsedMiniBar).Visibility = Visibility.Collapsed;
			((UIElement)ExpandedWorkspaceGrid).Visibility = Visibility.Visible;
			MinHeight = ((frYsBYTEa2X <= 400.0) ? 560.0 : frYsBYTEa2X);
			Height = ((ekMsBFhviwr <= 400.0) ? 690.0 : ekMsBFhviwr);
		}
		SAEsBenaqwT();
	}

	private void zwJsBm1re6O(object sender, RoutedEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if (Keyboard.FocusedElement is UIElement uIElement)
		{
			uIElement.MoveFocus(new TraversalRequest((FocusNavigationDirection)0));
		}
	}

	private void Uj8sBjNHygL(object sender, MouseButtonEventArgs e)
	{
		object originalSource = e.OriginalSource;
		DependencyObject val = (DependencyObject)((originalSource is DependencyObject) ? originalSource : null);
		while (val != null && val != sender)
		{
			if (val is CheckBox || val is Button)
			{
				return;
			}
			val = VisualTreeHelper.GetParent(val);
		}
		if (sender is FrameworkElement frameworkElement && frameworkElement.DataContext is BeamQuickLayoutGroupItem qbkLqnvXVwPLQX6p2J)
		{
			if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
			{
				beamQuickLayoutViewModel.ActiveSelectedItem = qbkLqnvXVwPLQX6p2J;
			}
			qbkLqnvXVwPLQX6p2J.IsSelected = !qbkLqnvXVwPLQX6p2J.IsSelected;
			e.Handled = true;
		}
	}

	private void NYdsBNIHihC(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			beamQuickLayoutViewModel.ActiveSelectedItem = e.NewValue;
		}
	}

	private void WKqsBcsa73u(Button button_2, bool bool_4)
	{
		if (button_2 != null)
		{
			string resourceKey = (bool_4 ? "CadPrimaryBtn26" : "CadDefaultBtn26");
			if (TryFindResource(resourceKey) is Style style)
			{
				button_2.Style = style;
			}
		}
	}

	private void i1VsBTfpO7P(object sender, RoutedEventArgs e)
	{
		if (CfgTab1Grid != null)
		{
			((UIElement)CfgTab1Grid).Visibility = Visibility.Visible;
		}
		if (CfgTab2Grid != null)
		{
			((UIElement)CfgTab2Grid).Visibility = Visibility.Collapsed;
		}
		WKqsBcsa73u((Button)BtnCfgTab1, bool_4: true);
		WKqsBcsa73u((Button)BtnCfgTab2, bool_4: false);
	}

	private void HhFsB3I7QDY(object sender, RoutedEventArgs e)
	{
		if (CfgTab1Grid != null)
		{
			((UIElement)CfgTab1Grid).Visibility = Visibility.Collapsed;
		}
		if (CfgTab2Grid != null)
		{
			((UIElement)CfgTab2Grid).Visibility = Visibility.Visible;
		}
		WKqsBcsa73u((Button)BtnCfgTab1, bool_4: false);
		WKqsBcsa73u((Button)BtnCfgTab2, bool_4: true);
	}

	private void smlsBZPTVAX(string string_1)
	{
		string a = string_1 ?? "All";
		WKqsBcsa73u((Button)BtnFilterDrawAll, string.Equals(a, "All", StringComparison.OrdinalIgnoreCase));
		WKqsBcsa73u((Button)BtnFilterDrawMcd, string.Equals(a, "McdMcn", StringComparison.OrdinalIgnoreCase));
		WKqsBcsa73u((Button)BtnFilterDrawMcn, string.Equals(a, "McnOnly", StringComparison.OrdinalIgnoreCase));
	}

	private void myPsBPX2RKR(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			beamQuickLayoutViewModel.DrawModeFilter = "All";
			smlsBZPTVAX("All");
		}
	}

	private void JJOsBRZG2kQ(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			beamQuickLayoutViewModel.DrawModeFilter = "McdMcn";
			smlsBZPTVAX("McdMcn");
		}
	}

	private void mNIsBJBafvr(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			beamQuickLayoutViewModel.DrawModeFilter = "McnOnly";
			smlsBZPTVAX("McnOnly");
		}
	}

	private void JhusBDVLoK7()
	{
		WKqsBcsa73u((Button)BtnPickModeCLink, IqdsGLJ4rmN == "clink");
		WKqsBcsa73u((Button)BtnPickModeClosed, IqdsGLJ4rmN == "closed");
		WKqsBcsa73u((Button)BtnPickModeHoriz, IqdsGLJ4rmN == "horiz");
		if (TxtQuickPickHint != null)
		{
			if (IqdsGLJ4rmN == "clink")
			{
				TxtQuickPickHint.Text = "Đai C đứng — Bấm [1..N] hoặc chấm thép";
				TxtQuickPickHint.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 128, 171));
				return;
			}
			if (!(IqdsGLJ4rmN == "closed"))
			{
				TxtQuickPickHint.Text = "Đai ngang — Bấm [H1..H4] hoặc chấm thép";
				TxtQuickPickHint.Foreground = new SolidColorBrush(Color.FromRgb(79, 195, 247));
				return;
			}
			TxtQuickPickHint.Text = (wBesGCvUyB9.HasValue ? $"Đã chọn cột [{wBesGCvUyB9.Value}] → Bấm cột thứ 2" : "Đai lồng kín — Bấm 2 cột (VD: 2 rồi 3)");
			TxtQuickPickHint.Foreground = new SolidColorBrush(Color.FromRgb(100, 181, 246));
		}
	}

	private void eiRsBbMdgiu(object sender, RoutedEventArgs e)
	{
		IqdsGLJ4rmN = "clink";
		wBesGCvUyB9 = null;
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			beamQuickLayoutViewModel.UseClosedStirrup = false;
		}
		JhusBDVLoK7();
		icAsBOV8xRM();
	}

	private void j9GsBvHPKrK(object sender, RoutedEventArgs e)
	{
		IqdsGLJ4rmN = "closed";
		wBesGCvUyB9 = null;
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			beamQuickLayoutViewModel.UseClosedStirrup = true;
		}
		JhusBDVLoK7();
		icAsBOV8xRM();
	}

	private void ICjsBBgY6Gs(object sender, RoutedEventArgs e)
	{
		IqdsGLJ4rmN = "horiz";
		wBesGCvUyB9 = null;
		JhusBDVLoK7();
		icAsBOV8xRM();
	}

	private void V27sBGCEiSJ(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			if (beamQuickLayoutViewModel.ApplySideBar)
			{
				beamQuickLayoutViewModel.SideBarLayers = beamQuickLayoutViewModel.SideBarLayers % 3 + 1;
				return;
			}
			beamQuickLayoutViewModel.ApplySideBar = true;
			beamQuickLayoutViewModel.SideBarLayers = 1;
		}
	}

	private void UlDsBhfjyUx(object sender, RoutedEventArgs e)
	{
		if (!(DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel))
		{
			return;
		}
		iU2sBreXd1K(beamQuickLayoutViewModel.VerticalStirrupIndices, out var list_, out var list_2);
		if (beamQuickLayoutViewModel.UseClosedStirrup)
		{
			IqdsGLJ4rmN = "closed";
			if (list_.Count >= 2 && list_2.Count == 0)
			{
				int item = list_.Min();
				int item2 = list_.Max();
				list_.Clear();
				list_2.Add(Tuple.Create(item, item2));
				beamQuickLayoutViewModel.VerticalStirrupIndices = CYosBX21TZ0(list_, list_2);
			}
		}
		else
		{
			IqdsGLJ4rmN = "clink";
			if (list_2.Count > 0 && list_.Count == 0)
			{
				foreach (Tuple<int, int> item3 in list_2)
				{
					if (!list_.Contains(item3.Item1))
					{
						list_.Add(item3.Item1);
					}
					if (!list_.Contains(item3.Item2))
					{
						list_.Add(item3.Item2);
					}
				}
				list_2.Clear();
				list_.Sort();
				beamQuickLayoutViewModel.VerticalStirrupIndices = CYosBX21TZ0(list_, list_2);
			}
		}
		JhusBDVLoK7();
		icAsBOV8xRM();
	}

	private void oOgsBwhIrMh(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			int num = Math.Max(2, Math.Min(8, beamQuickLayoutViewModel.TopMainL1Quantity));
			List<int> list = new List<int>();
			for (int i = 2; i < num; i++)
			{
				list.Add(i);
			}
			IqdsGLJ4rmN = "clink";
			wBesGCvUyB9 = null;
			beamQuickLayoutViewModel.ApplyStructuralStirrup = true;
			beamQuickLayoutViewModel.UseClosedStirrup = false;
			beamQuickLayoutViewModel.VerticalStirrupIndices = string.Join(",", list);
			JhusBDVLoK7();
			icAsBOV8xRM();
		}
	}

	private void t8KsBQjiMhE(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			int num = Math.Max(2, Math.Min(8, beamQuickLayoutViewModel.TopMainL1Quantity));
			IqdsGLJ4rmN = "closed";
			wBesGCvUyB9 = null;
			beamQuickLayoutViewModel.ApplyStructuralStirrup = true;
			beamQuickLayoutViewModel.UseClosedStirrup = true;
			BeamQuickLayoutViewModel beamQuickLayoutViewModel2 = beamQuickLayoutViewModel;
			string verticalStirrupIndices;
			if (num >= 4)
			{
				verticalStirrupIndices = $"2-{num - 1}";
			}
			else
			{
				verticalStirrupIndices = ((num != 3) ? "" : "1-2");
			}
			beamQuickLayoutViewModel2.VerticalStirrupIndices = verticalStirrupIndices;
			JhusBDVLoK7();
			icAsBOV8xRM();
		}
	}

	private void pZpsB6xMPX4(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			wBesGCvUyB9 = null;
			beamQuickLayoutViewModel.VerticalStirrupIndices = "";
			beamQuickLayoutViewModel.HorizontalStirrupIndices = "";
			beamQuickLayoutViewModel.ApplyHorizontalStirrup = false;
			JhusBDVLoK7();
			icAsBOV8xRM();
		}
	}

	private static void iU2sBreXd1K(string string_1, out List<int> list_1, out List<Tuple<int, int>> list_2)
	{
		list_1 = new List<int>();
		list_2 = new List<Tuple<int, int>>();
		if (string.IsNullOrWhiteSpace(string_1))
		{
			return;
		}
		string[] array = string_1.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			int num = text.IndexOf('-');
			int result2;
			int result3;
			if (num <= 0 || num >= text.Length - 1)
			{
				if (int.TryParse(text, out var result) && result > 0 && !list_1.Contains(result))
				{
					list_1.Add(result);
				}
			}
			else if (int.TryParse(text.Substring(0, num).Trim(), out result2) && int.TryParse(text.Substring(num + 1).Trim(), out result3) && result2 > 0 && result3 > 0 && result2 != result3)
			{
				int FOx3w2iCP3B = Math.Min(result2, result3);
				int vpo3wfZtxB8 = Math.Max(result2, result3);
				if (!list_2.Any((Tuple<int, int> x) => x.Item1 == FOx3w2iCP3B && x.Item2 == vpo3wfZtxB8))
				{
					list_2.Add(Tuple.Create(FOx3w2iCP3B, vpo3wfZtxB8));
				}
			}
		}
	}

	private static string CYosBX21TZ0(List<int> list_1, List<Tuple<int, int>> list_2)
	{
		List<string> list = new List<string>();
		if (list_1 != null)
		{
			foreach (int item in list_1.OrderBy((int x) => x))
			{
				list.Add(item.ToString());
			}
		}
		if (list_2 != null)
		{
			foreach (Tuple<int, int> item2 in from x in list_2
				orderby x.Item1, x.Item2
				select x)
			{
				list.Add($"{item2.Item1}-{item2.Item2}");
			}
		}
		return string.Join(",", list);
	}

	private static List<int> MFGsB0oJVmc(string string_1)
	{
		List<int> list = new List<int>();
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			string[] array = string_1.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i].Trim(), out var result) && result > 0 && !list.Contains(result))
				{
					list.Add(result);
				}
			}
			list.Sort();
			return list;
		}
		return list;
	}

	private void heksB29RrEB(BeamQuickLayoutViewModel beamQuickLayoutViewModel_0, int int_0)
	{
		beamQuickLayoutViewModel_0.ApplyStructuralStirrup = true;
		iU2sBreXd1K(beamQuickLayoutViewModel_0.VerticalStirrupIndices, out var list_, out var list_2);
		if (IqdsGLJ4rmN == "closed")
		{
			if (wBesGCvUyB9.HasValue)
			{
				if (wBesGCvUyB9.Value == int_0)
				{
					wBesGCvUyB9 = null;
				}
				else
				{
					int JVS3w8Qnkty = Math.Min(wBesGCvUyB9.Value, int_0);
					int AAL3w58ulc4 = Math.Max(wBesGCvUyB9.Value, int_0);
					list_.RemoveAll((int c) => c == JVS3w8Qnkty || c == AAL3w58ulc4);
					int num = list_2.FindIndex((Tuple<int, int> x) => x.Item1 == JVS3w8Qnkty && x.Item2 == AAL3w58ulc4);
					if (num >= 0)
					{
						list_2.RemoveAt(num);
					}
					else
					{
						list_2.Add(Tuple.Create(JVS3w8Qnkty, AAL3w58ulc4));
					}
					wBesGCvUyB9 = null;
					beamQuickLayoutViewModel_0.UseClosedStirrup = true;
					beamQuickLayoutViewModel_0.VerticalStirrupIndices = CYosBX21TZ0(list_, list_2);
				}
			}
			else
			{
				wBesGCvUyB9 = int_0;
			}
		}
		else
		{
			if (IqdsGLJ4rmN == "horiz")
			{
				IqdsGLJ4rmN = "clink";
			}
			list_2.RemoveAll((Tuple<int, int> x) => x.Item1 == int_0 || x.Item2 == int_0);
			if (list_.Contains(int_0))
			{
				list_.Remove(int_0);
			}
			else
			{
				list_.Add(int_0);
			}
			list_.Sort();
			beamQuickLayoutViewModel_0.UseClosedStirrup = false;
			beamQuickLayoutViewModel_0.VerticalStirrupIndices = CYosBX21TZ0(list_, list_2);
		}
		JhusBDVLoK7();
		icAsBOV8xRM();
	}

	private void T6KsBfNQZ9C(BeamQuickLayoutViewModel beamQuickLayoutViewModel_0, int int_0)
	{
		if (int_0 <= 0)
		{
			return;
		}
		beamQuickLayoutViewModel_0.ApplyStructuralStirrup = true;
		List<int> list = MFGsB0oJVmc(beamQuickLayoutViewModel_0.HorizontalStirrupIndices);
		if (beamQuickLayoutViewModel_0.ApplyHorizontalStirrup && list.Contains(int_0))
		{
			list.Remove(int_0);
		}
		else
		{
			beamQuickLayoutViewModel_0.ApplyHorizontalStirrup = true;
			if (!list.Contains(int_0))
			{
				list.Add(int_0);
			}
		}
		list.Sort();
		beamQuickLayoutViewModel_0.HorizontalStirrupIndices = string.Join(",", list);
		if (list.Count == 0)
		{
			beamQuickLayoutViewModel_0.ApplyHorizontalStirrup = false;
		}
		JhusBDVLoK7();
		icAsBOV8xRM();
	}

	private void DktsBIrZwam(object sender, MouseButtonEventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!(DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel) || QuickSectionCanvas == null)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)QuickSectionCanvas);
		foreach (mbGUrt3wGyq7oayZNbFI item in o6UsGivyYBy)
		{
			bool flag = false;
			if (!((!(item.TargetType == "row_band")) ? (Math.Sqrt(Math.Pow(position.X - item.X, 2.0) + Math.Pow(position.Y - item.Y, 2.0)) <= item.Radius) : (!(position.X < item.dBl3wQXR5ta) && position.X <= item.uDB3wruetn1 && position.Y >= item.Cl33w6C0YYN && position.Y <= item.jxH3wXIATfR)))
			{
				continue;
			}
			if (!(item.TargetType == "row") && !(item.TargetType == "row_band"))
			{
				if (!(item.TargetType == "side"))
				{
					if (item.TargetType == "dot_l2")
					{
						int val = ((!beamQuickLayoutViewModel.ApplyTopMain || !beamQuickLayoutViewModel.IsTopMainL1) ? 2 : Math.Max(2, beamQuickLayoutViewModel.TopMainL1Quantity));
						int val2 = ((beamQuickLayoutViewModel.ApplyTopAdd && beamQuickLayoutViewModel.IsTopAddL1) ? Math.Max(0, beamQuickLayoutViewModel.TopAddL1Quantity) : 0);
						int val3 = ((beamQuickLayoutViewModel.ApplyBottomMain && beamQuickLayoutViewModel.IsBottomMainL1) ? Math.Max(2, beamQuickLayoutViewModel.BottomMainL1Quantity) : 2);
						int val4 = ((beamQuickLayoutViewModel.ApplyBottomAdd && beamQuickLayoutViewModel.IsBottomAddL1) ? Math.Max(0, beamQuickLayoutViewModel.BottomAddL1Quantity) : 0);
						int int_ = Math.Max(Math.Max(2, Math.Min(8, Math.Max(val, val2))), Math.Max(2, Math.Min(8, Math.Max(val3, val4))));
						UCDsBW2RSoQ(beamQuickLayoutViewModel, item.jn23wwCqVCN, item.IWM3whVE8j2, int_);
						e.Handled = true;
						break;
					}
					if (item.TargetType == "dot")
					{
						if (!(IqdsGLJ4rmN == "horiz"))
						{
							heksB29RrEB(beamQuickLayoutViewModel, item.IWM3whVE8j2);
						}
						else
						{
							T6KsBfNQZ9C(beamQuickLayoutViewModel, item.jn23wwCqVCN);
						}
						e.Handled = true;
						break;
					}
					if (item.TargetType == "col")
					{
						heksB29RrEB(beamQuickLayoutViewModel, item.IWM3whVE8j2);
						e.Handled = true;
						break;
					}
					continue;
				}
				V27sBGCEiSJ(sender, new RoutedEventArgs());
				e.Handled = true;
				break;
			}
			T6KsBfNQZ9C(beamQuickLayoutViewModel, (item.jn23wwCqVCN <= 0) ? item.IWM3whVE8j2 : item.jn23wwCqVCN);
			e.Handled = true;
			break;
		}
	}

	private void QYZsBydOpgL(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			vBjsGe1aPQP = null;
			beamQuickLayoutViewModel.RxpHD6kxnlO();
			icAsBOV8xRM();
		}
	}

	private void wtBsBSJSFPn(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel)
		{
			wp4sGlFforc = null;
			beamQuickLayoutViewModel.lxMHDri3ImT();
			icAsBOV8xRM();
		}
	}

	private void UCDsBW2RSoQ(BeamQuickLayoutViewModel beamQuickLayoutViewModel_0, int int_0, int int_1, int int_2)
	{
		bool flag;
		int val;
		if (flag = int_0 == 2)
		{
			if (beamQuickLayoutViewModel_0.ApplyTopMain && beamQuickLayoutViewModel_0.IsTopMainL2)
			{
				val = beamQuickLayoutViewModel_0.TopMainL2Quantity;
			}
			else
			{
				val = ((!beamQuickLayoutViewModel_0.ApplyTopAdd || !beamQuickLayoutViewModel_0.IsTopAddL2) ? beamQuickLayoutViewModel_0.TopMainL2Quantity : beamQuickLayoutViewModel_0.TopAddL2Quantity);
			}
		}
		else if (beamQuickLayoutViewModel_0.ApplyBottomMain && beamQuickLayoutViewModel_0.IsBottomMainL2)
		{
			val = beamQuickLayoutViewModel_0.BottomMainL2Quantity;
		}
		else
		{
			val = ((beamQuickLayoutViewModel_0.ApplyBottomAdd && beamQuickLayoutViewModel_0.IsBottomAddL2) ? beamQuickLayoutViewModel_0.BottomAddL2Quantity : beamQuickLayoutViewModel_0.BottomMainL2Quantity);
		}
		val = Math.Max(1, Math.Min(int_2, val));
		string string_ = (flag ? beamQuickLayoutViewModel_0.TopLayer2CustomCols : beamQuickLayoutViewModel_0.BottomLayer2CustomCols);
		LayerBarDistributionMode layerBarDistributionMode_ = (flag ? beamQuickLayoutViewModel_0.TopLayer2DistributionMode : beamQuickLayoutViewModel_0.BottomLayer2DistributionMode);
		List<int> list = LayerBarDistributionHelper.C6NnDWvBwBM(int_2, val, layerBarDistributionMode_, string_);
		int umS3wOE62iu = int_1 - 1;
		if (umS3wOE62iu < 0 || umS3wOE62iu >= int_2 || (val >= 2 && (umS3wOE62iu == 0 || umS3wOE62iu == int_2 - 1)))
		{
			return;
		}
		int? num = ((!flag) ? wp4sGlFforc : vBjsGe1aPQP);
		if (list.Contains(umS3wOE62iu))
		{
			num = ((num.HasValue && num.Value == umS3wOE62iu) ? ((int?)null) : new int?(umS3wOE62iu));
			if (!flag)
			{
				wp4sGlFforc = num;
			}
			else
			{
				vBjsGe1aPQP = num;
			}
			icAsBOV8xRM();
			return;
		}
		if (list.Count >= val)
		{
			if (!num.HasValue || !list.Contains(num.Value))
			{
				List<int> list2 = list.Where((int c) => c > 0 && c < int_2 - 1).ToList();
				int item = ((list2.Count <= 0) ? list : list2).OrderBy((int c) => Math.Abs(c - umS3wOE62iu)).First();
				list.Remove(item);
				list.Add(umS3wOE62iu);
			}
			else
			{
				list.Remove(num.Value);
				list.Add(umS3wOE62iu);
			}
		}
		else
		{
			list.Add(umS3wOE62iu);
		}
		if (!flag)
		{
			wp4sGlFforc = null;
		}
		else
		{
			vBjsGe1aPQP = null;
		}
		if (val >= 2 && int_2 >= 2)
		{
			if (!list.Contains(0))
			{
				list.Add(0);
			}
			if (!list.Contains(int_2 - 1))
			{
				list.Add(int_2 - 1);
			}
		}
		list.Sort();
		string text = LayerBarDistributionHelper.ushnD5Q2iyc(list);
		if (!flag)
		{
			beamQuickLayoutViewModel_0.BottomLayer2CustomCols = text;
			beamQuickLayoutViewModel_0.BottomLayer2DistributionMode = LayerBarDistributionMode.CustomPick;
		}
		else
		{
			beamQuickLayoutViewModel_0.TopLayer2CustomCols = text;
			beamQuickLayoutViewModel_0.TopLayer2DistributionMode = LayerBarDistributionMode.CustomPick;
		}
		icAsBOV8xRM();
	}

	private static bool GyrsB8CWHkU(int int_0, int int_1, int int_2)
	{
		if (int_2 > 0 && int_1 > 0)
		{
			switch (int_2)
			{
			default:
				if (int_2 < int_1)
				{
					int num = (int_2 + 1) / 2;
					int num2 = int_2 / 2;
					if (int_0 >= num)
					{
						return int_0 >= int_1 - num2;
					}
					return true;
				}
				return true;
			case 1:
				return int_0 == 0;
			case 2:
				if (int_0 != 0)
				{
					return int_0 == int_1 - 1;
				}
				return true;
			}
		}
		return false;
	}

	private void NyosB5GQVMA(PointCollection pointCollection_0, double double_2, double double_3, double double_4, double double_5, double double_6, int int_0)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i <= int_0; i++)
		{
			double num = (double_5 + (double_6 - double_5) * ((double)i / (double)int_0)) * Math.PI / 180.0;
			pointCollection_0.Add(new Point(double_2 + double_4 * Math.Cos(num), double_3 + double_4 * Math.Sin(num)));
		}
	}

	private void q39sBu75rPC(double double_2, double double_3, double double_4, double double_5, double double_6, Brush brush_0, double double_7, Brush brush_1 = null)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		double num = double_4 - double_2;
		double num2 = double_5 - double_3;
		if (num > 4.0 && num2 > 4.0)
		{
			double num3 = Math.Max(4.0, Math.Min(double_6, 0.22 * Math.Min(num, num2)));
			if (brush_1 != null)
			{
				Rectangle element = new Rectangle
				{
					Width = num,
					Height = num2,
					RadiusX = num3,
					RadiusY = num3,
					Fill = brush_1,
					Stroke = Brushes.Transparent
				};
				Canvas.SetLeft(element, double_2);
				Canvas.SetTop(element, double_3);
				((Panel)QuickSectionCanvas).Children.Add(element);
			}
			double double_8 = double_2 + num3;
			double double_9 = double_3 + num3;
			double double_10 = double_2 + num3;
			double double_11 = double_5 - num3;
			double double_12 = double_4 - num3;
			double double_13 = double_5 - num3;
			double num4 = double_4 - num3;
			double num5 = double_3 + num3;
			double num6 = Math.Sqrt(0.5);
			double num7 = Math.Max(12.0, num3 * 1.65);
			PointCollection pointCollection = new PointCollection();
			double num8 = num4 - num3 * num6;
			double num9 = num5 - num3 * num6;
			pointCollection.Add(new Point(num8 - num7 * num6, num9 + num7 * num6));
			NyosB5GQVMA(pointCollection, num4, num5, num3, -135.0, 0.0, 5);
			NyosB5GQVMA(pointCollection, double_12, double_13, num3, 0.0, 90.0, 5);
			NyosB5GQVMA(pointCollection, double_10, double_11, num3, 90.0, 180.0, 5);
			NyosB5GQVMA(pointCollection, double_8, double_9, num3, 180.0, 270.0, 5);
			NyosB5GQVMA(pointCollection, num4, num5, num3, -90.0, 45.0, 5);
			double num10 = num4 + num3 * num6;
			double num11 = num5 + num3 * num6;
			pointCollection.Add(new Point(num10 - num7 * num6, num11 + num7 * num6));
			Polyline element2 = new Polyline
			{
				Stroke = brush_0,
				StrokeThickness = double_7,
				StrokeLineJoin = PenLineJoin.Round,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				Points = pointCollection
			};
			((Panel)QuickSectionCanvas).Children.Add(element2);
		}
	}

	private void PiRsB1k8G5Z(double double_2, double double_3, double double_4, double double_5, Brush brush_0, double double_6)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(10.0, double_5 * 1.25);
		PointCollection pointCollection = new PointCollection();
		pointCollection.Add(new Point(double_2 + double_5, double_3 + num));
		NyosB5GQVMA(pointCollection, double_2, double_3, double_5, 0.0, -180.0, 8);
		NyosB5GQVMA(pointCollection, double_2, double_4, double_5, 180.0, 0.0, 8);
		pointCollection.Add(new Point(double_2 + double_5, double_4 - num));
		Polyline element = new Polyline
		{
			Stroke = brush_0,
			StrokeThickness = double_6,
			StrokeLineJoin = PenLineJoin.Round,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			Points = pointCollection
		};
		((Panel)QuickSectionCanvas).Children.Add(element);
	}

	private void C3ssB7rqT0X(double double_2, double double_3, double double_4, double double_5, Brush brush_0, double double_6)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(14.0, double_5 * 1.65);
		PointCollection pointCollection = new PointCollection();
		pointCollection.Add(new Point(double_2 + num, double_4 + double_5));
		NyosB5GQVMA(pointCollection, double_2, double_4, double_5, 90.0, 270.0, 8);
		NyosB5GQVMA(pointCollection, double_3, double_4, double_5, -90.0, 90.0, 8);
		pointCollection.Add(new Point(double_3 - num, double_4 + double_5));
		Polyline element = new Polyline
		{
			Stroke = brush_0,
			StrokeThickness = double_6,
			StrokeLineJoin = PenLineJoin.Round,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			Points = pointCollection
		};
		((Panel)QuickSectionCanvas).Children.Add(element);
	}

	private void icAsBOV8xRM()
	{
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddd: Unknown result type (might be due to invalid IL or missing references)
		if (QuickSectionCanvas == null)
		{
			return;
		}
		((Panel)QuickSectionCanvas).Children.Clear();
		o6UsGivyYBy.Clear();
		if (!(DataContext is BeamQuickLayoutViewModel beamQuickLayoutViewModel))
		{
			return;
		}
		int val = ((beamQuickLayoutViewModel.ApplyTopMain && beamQuickLayoutViewModel.IsTopMainL1) ? Math.Max(2, beamQuickLayoutViewModel.TopMainL1Quantity) : 2);
		int val2 = ((beamQuickLayoutViewModel.ApplyTopAdd && beamQuickLayoutViewModel.IsTopAddL1) ? Math.Max(0, beamQuickLayoutViewModel.TopAddL1Quantity) : 0);
		int num = Math.Max(2, Math.Min(8, Math.Max(val, val2)));
		int val3 = ((beamQuickLayoutViewModel.ApplyTopMain && beamQuickLayoutViewModel.IsTopMainL2) ? Math.Max(0, beamQuickLayoutViewModel.TopMainL2Quantity) : 0);
		int val4 = ((beamQuickLayoutViewModel.ApplyTopAdd && beamQuickLayoutViewModel.IsTopAddL2) ? Math.Max(0, beamQuickLayoutViewModel.TopAddL2Quantity) : 0);
		int num2 = Math.Min(8, Math.Max(val3, val4));
		int val5 = ((beamQuickLayoutViewModel.ApplyBottomMain && beamQuickLayoutViewModel.IsBottomMainL1) ? Math.Max(2, beamQuickLayoutViewModel.BottomMainL1Quantity) : 2);
		int val6 = ((beamQuickLayoutViewModel.ApplyBottomAdd && beamQuickLayoutViewModel.IsBottomAddL1) ? Math.Max(0, beamQuickLayoutViewModel.BottomAddL1Quantity) : 0);
		int num3 = Math.Max(2, Math.Min(8, Math.Max(val5, val6)));
		int val7 = ((beamQuickLayoutViewModel.ApplyBottomMain && beamQuickLayoutViewModel.IsBottomMainL2) ? Math.Max(0, beamQuickLayoutViewModel.BottomMainL2Quantity) : 0);
		int val8 = ((beamQuickLayoutViewModel.ApplyBottomAdd && beamQuickLayoutViewModel.IsBottomAddL2) ? Math.Max(0, beamQuickLayoutViewModel.BottomAddL2Quantity) : 0);
		int num4 = Math.Min(8, Math.Max(val7, val8));
		double num5 = 82.0;
		double num6 = 80.0;
		double num7 = 160.0;
		double num8 = 324.0;
		Rectangle element = new Rectangle
		{
			Width = 192.0,
			Height = 356.0,
			Fill = new SolidColorBrush(Color.FromRgb(20, 22, 30)),
			Stroke = new SolidColorBrush(Color.FromRgb(208, 212, 220)),
			StrokeThickness = 2.0,
			RadiusX = 1.5,
			RadiusY = 1.5
		};
		Canvas.SetLeft(element, 66.0);
		Canvas.SetTop(element, 64.0);
		((Panel)QuickSectionCanvas).Children.Add(element);
		if (beamQuickLayoutViewModel.ApplyStirrup)
		{
			SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(129, 199, 132));
			q39sBu75rPC(num5, num6, num5 + num7, num6 + num8, 8.4, brush_, 2.0);
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 183, 77));
		Rectangle element2 = new Rectangle
		{
			Width = num7,
			Height = num8,
			Stroke = solidColorBrush,
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element2, num5);
		Canvas.SetTop(element2, num6);
		((Panel)QuickSectionCanvas).Children.Add(element2);
		TextBlock textBlock = new TextBlock
		{
			Text = "a = " + beamQuickLayoutViewModel.ConcreteCover.ToString("0.#", CultureInfo.InvariantCulture) + " mm",
			Foreground = solidColorBrush,
			FontSize = 11.0,
			IsHitTestVisible = false
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Canvas.SetLeft(textBlock, 264.0);
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, 72.0 - desiredSize.Height * 0.5);
		((Panel)QuickSectionCanvas).Children.Add(textBlock);
		double num9 = num5 + 8.4;
		double num10 = num5 + num7 - 8.4;
		double num11 = num6 + 8.4;
		double num12 = num11 + 28.0;
		double num13 = num6 + num8 - 8.4;
		double num14 = num13 - 28.0;
		int num15 = Math.Max(num, num3);
		List<double> list = new List<double>();
		for (int i = 0; i < num15; i++)
		{
			list.Add((num15 <= 1) ? ((num9 + num10) * 0.5) : (num9 + (num10 - num9) * ((double)i / (double)(num15 - 1))));
		}
		List<int> list2 = MFGsB0oJVmc(beamQuickLayoutViewModel.HorizontalStirrupIndices);
		List<Tuple<int, double, int>> list3 = new List<Tuple<int, double, int>>();
		list3.Add(Tuple.Create(1, num11, num));
		if (num2 > 0 || list2.Contains(2) || IqdsGLJ4rmN == "horiz")
		{
			list3.Add(Tuple.Create(2, num12, (num2 <= 0) ? 2 : num2));
		}
		if (num4 > 0 || list2.Contains(3))
		{
			list3.Add(Tuple.Create(3, num14, (num4 <= 0) ? 2 : num4));
		}
		list3.Add(Tuple.Create(4, num13, num3));
		foreach (Tuple<int, double, int> item7 in list3)
		{
			int item = item7.Item1;
			double item2 = item7.Item2;
			bool flag;
			if ((flag = beamQuickLayoutViewModel.ApplyStructuralStirrup && beamQuickLayoutViewModel.ApplyHorizontalStirrup && list2.Contains(item)) || IqdsGLJ4rmN == "horiz")
			{
				Rectangle element3 = new Rectangle
				{
					Width = num7 - 4.0,
					Height = 22.0,
					RadiusX = 4.0,
					RadiusY = 4.0,
					Fill = new SolidColorBrush((!flag) ? Color.FromArgb(14, 77, 208, 225) : Color.FromArgb(28, 77, 208, 225)),
					Stroke = new SolidColorBrush(flag ? Color.FromArgb(90, 77, 208, 225) : Color.FromArgb(55, 77, 208, 225)),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element3, num5 + 2.0);
				Canvas.SetTop(element3, item2 - 11.0);
				((Panel)QuickSectionCanvas).Children.Add(element3);
			}
			if (flag)
			{
				SolidColorBrush brush_2 = new SolidColorBrush(Color.FromRgb(77, 208, 225));
				C3ssB7rqT0X(num9, num10, item2, 8.4, brush_2, 2.2);
			}
		}
		iU2sBreXd1K(beamQuickLayoutViewModel.VerticalStirrupIndices, out var list_, out var list_2);
		if (beamQuickLayoutViewModel.UseClosedStirrup && list_.Count >= 2 && list_2.Count == 0)
		{
			list_2.Add(Tuple.Create(list_.Min(), list_.Max()));
			list_.Clear();
		}
		if (beamQuickLayoutViewModel.ApplyStructuralStirrup)
		{
			SolidColorBrush brush_3 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 0, byte.MaxValue));
			foreach (int item8 in list_)
			{
				if (item8 >= 1 && item8 <= list.Count)
				{
					double double_ = list[item8 - 1];
					PiRsB1k8G5Z(double_, num11, num13, 8.4, brush_3, 2.2);
				}
			}
			SolidColorBrush brush_4 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 0, byte.MaxValue));
			SolidColorBrush brush_5 = new SolidColorBrush(Color.FromArgb(16, byte.MaxValue, 0, byte.MaxValue));
			foreach (Tuple<int, int> item9 in list_2)
			{
				if (item9.Item1 >= 1 && item9.Item2 <= list.Count && item9.Item1 < item9.Item2)
				{
					double double_2 = list[item9.Item1 - 1] - 8.4;
					double double_3 = list[item9.Item2 - 1] + 8.4;
					q39sBu75rPC(double_2, num11 - 8.4, double_3, num13 + 8.4, 8.4, brush_4, 2.1, brush_5);
				}
			}
		}
		if (beamQuickLayoutViewModel.ApplySideBar && beamQuickLayoutViewModel.SideBarLayers > 0)
		{
			double num16 = num8;
			SolidColorBrush brush_6 = new SolidColorBrush(Color.FromRgb(176, 190, 197));
			SolidColorBrush brush_7 = new SolidColorBrush(Color.FromRgb(100, 181, 246));
			for (int j = 1; j <= beamQuickLayoutViewModel.SideBarLayers; j++)
			{
				double num17 = num6 + num16 * ((double)j / (double)(beamQuickLayoutViewModel.SideBarLayers + 1));
				if (beamQuickLayoutViewModel.ApplySideBarTie)
				{
					C3ssB7rqT0X(num9, num10, num17, 8.4, brush_7, 1.8);
				}
				WucsBqn9IML(num9, num17, 5.4, brush_6);
				WucsBqn9IML(num10, num17, 5.4, brush_6);
				huksBaBvMg5(286.0, num17, 36.0, 20.0, $"G{j}", bool_4: true, Color.FromRgb(19, 51, 70), Color.FromRgb(0, 176, byte.MaxValue));
				o6UsGivyYBy.Add(new mbGUrt3wGyq7oayZNbFI
				{
					TargetType = "side",
					IWM3whVE8j2 = j,
					X = 286.0,
					Y = num17,
					Radius = 18.0
				});
			}
		}
		foreach (Tuple<int, double, int> item10 in list3)
		{
			int item3 = item10.Item1;
			double item4 = item10.Item2;
			bool flag2;
			Color color_ = ((!(flag2 = beamQuickLayoutViewModel.ApplyStructuralStirrup && beamQuickLayoutViewModel.ApplyHorizontalStirrup && list2.Contains(item3))) ? Color.FromRgb(37, 40, 52) : Color.FromRgb(22, 56, 76));
			Color color_2;
			if (flag2)
			{
				color_2 = Color.FromRgb(77, 208, 225);
			}
			else
			{
				color_2 = ((!(IqdsGLJ4rmN == "horiz")) ? Color.FromRgb(69, 74, 94) : Color.FromRgb(79, 195, 247));
			}
			huksBaBvMg5(34.0, item4, 34.0, 20.0, $"H{item3}", flag2, color_, color_2);
			o6UsGivyYBy.Add(new mbGUrt3wGyq7oayZNbFI
			{
				TargetType = "row",
				IWM3whVE8j2 = item3,
				jn23wwCqVCN = item3,
				X = 34.0,
				Y = item4,
				Radius = 16.0
			});
		}
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(229, 115, 115));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromRgb(100, 181, 246));
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 183, 77));
		SolidColorBrush solidColorBrush5 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 213, 79));
		int num18 = ((num2 > 0) ? num2 : ((list2.Contains(2) || IqdsGLJ4rmN == "horiz") ? 2 : 0));
		List<int> list4 = LayerBarDistributionHelper.C6NnDWvBwBM(list.Count, num18, beamQuickLayoutViewModel.TopLayer2DistributionMode, beamQuickLayoutViewModel.TopLayer2CustomCols);
		int num19 = ((num4 > 0) ? num4 : (list2.Contains(3) ? 2 : 0));
		List<int> list5 = LayerBarDistributionHelper.C6NnDWvBwBM(list.Count, num19, beamQuickLayoutViewModel.BottomLayer2DistributionMode, beamQuickLayoutViewModel.BottomLayer2CustomCols);
		for (int k = 0; k < list.Count; k++)
		{
			int Ykk3wgd0CD4 = k + 1;
			double num20 = list[k];
			bool num21 = beamQuickLayoutViewModel.ApplyStructuralStirrup && list_.Contains(Ykk3wgd0CD4);
			bool flag3 = beamQuickLayoutViewModel.ApplyStructuralStirrup && list_2.Any((Tuple<int, int> x) => Ykk3wgd0CD4 >= x.Item1 && Ykk3wgd0CD4 <= x.Item2);
			bool flag4 = wBesGCvUyB9.HasValue && wBesGCvUyB9.Value == Ykk3wgd0CD4;
			bool flag5 = num21 | flag3 | flag4;
			Color color_3;
			if (flag4)
			{
				color_3 = Color.FromRgb(74, 59, 24);
			}
			else if (flag5)
			{
				color_3 = ((!flag3) ? Color.FromRgb(68, 27, 48) : Color.FromRgb(22, 56, 76));
			}
			else
			{
				color_3 = Color.FromRgb(37, 40, 52);
			}
			Color color_4;
			if (flag4)
			{
				color_4 = Color.FromRgb(byte.MaxValue, 183, 77);
			}
			else if (flag5)
			{
				color_4 = (flag3 ? Color.FromRgb(41, 182, 246) : Color.FromRgb(byte.MaxValue, 64, 129));
			}
			else
			{
				color_4 = Color.FromRgb(69, 74, 94);
			}
			huksBaBvMg5(num20, 43.0, 28.0, 22.0, Ykk3wgd0CD4.ToString(), flag5, color_3, color_4);
			o6UsGivyYBy.Add(new mbGUrt3wGyq7oayZNbFI
			{
				TargetType = "col",
				IWM3whVE8j2 = Ykk3wgd0CD4,
				X = num20,
				Y = 43.0,
				Radius = 15.0
			});
			WucsBqn9IML(num20, num11, 6.0, flag4 ? solidColorBrush5 : solidColorBrush2);
			o6UsGivyYBy.Add(new mbGUrt3wGyq7oayZNbFI
			{
				TargetType = "dot",
				IWM3whVE8j2 = Ykk3wgd0CD4,
				jn23wwCqVCN = 1,
				X = num20,
				Y = num11,
				Radius = 12.0
			});
			WucsBqn9IML(num20, num13, 6.0, (!flag4) ? solidColorBrush3 : solidColorBrush5);
			o6UsGivyYBy.Add(new mbGUrt3wGyq7oayZNbFI
			{
				TargetType = "dot",
				IWM3whVE8j2 = Ykk3wgd0CD4,
				jn23wwCqVCN = 4,
				X = num20,
				Y = num13,
				Radius = 12.0
			});
			bool num22 = num18 > 0 && list4.Contains(k);
			bool flag6 = num18 > 0 && num18 < list.Count && IqdsGLJ4rmN != "horiz";
			bool flag7 = vBjsGe1aPQP.HasValue && vBjsGe1aPQP.Value == k;
			if (num22)
			{
				WucsBqn9IML(num20, num12, 6.0, (!flag7) ? solidColorBrush4 : solidColorBrush5);
				o6UsGivyYBy.Add(new mbGUrt3wGyq7oayZNbFI
				{
					TargetType = ((!flag6) ? "dot" : "dot_l2"),
					IWM3whVE8j2 = Ykk3wgd0CD4,
					jn23wwCqVCN = 2,
					X = num20,
					Y = num12,
					Radius = 12.0
				});
			}
			else if (flag6)
			{
				EjFsBgKdvaZ(num20, num12, 5.5);
				o6UsGivyYBy.Add(new mbGUrt3wGyq7oayZNbFI
				{
					TargetType = "dot_l2",
					IWM3whVE8j2 = Ykk3wgd0CD4,
					jn23wwCqVCN = 2,
					X = num20,
					Y = num12,
					Radius = 12.0
				});
			}
			bool num23 = num19 > 0 && list5.Contains(k);
			bool flag8 = num19 > 0 && num19 < list.Count && IqdsGLJ4rmN != "horiz";
			bool flag9 = wp4sGlFforc.HasValue && wp4sGlFforc.Value == k;
			if (num23)
			{
				WucsBqn9IML(num20, num14, 6.0, flag9 ? solidColorBrush5 : solidColorBrush4);
				o6UsGivyYBy.Add(new mbGUrt3wGyq7oayZNbFI
				{
					TargetType = (flag8 ? "dot_l2" : "dot"),
					IWM3whVE8j2 = Ykk3wgd0CD4,
					jn23wwCqVCN = 3,
					X = num20,
					Y = num14,
					Radius = 12.0
				});
			}
			else if (flag8)
			{
				EjFsBgKdvaZ(num20, num14, 5.5);
				o6UsGivyYBy.Add(new mbGUrt3wGyq7oayZNbFI
				{
					TargetType = "dot_l2",
					IWM3whVE8j2 = Ykk3wgd0CD4,
					jn23wwCqVCN = 3,
					X = num20,
					Y = num14,
					Radius = 12.0
				});
			}
		}
		foreach (Tuple<int, double, int> item11 in list3)
		{
			int item5 = item11.Item1;
			double item6 = item11.Item2;
			bool flag10 = beamQuickLayoutViewModel.ApplyStructuralStirrup && beamQuickLayoutViewModel.ApplyHorizontalStirrup && list2.Contains(item5);
			if ((IqdsGLJ4rmN == "horiz") | flag10)
			{
				o6UsGivyYBy.Add(new mbGUrt3wGyq7oayZNbFI
				{
					TargetType = "row_band",
					IWM3whVE8j2 = item5,
					jn23wwCqVCN = item5,
					dBl3wQXR5ta = num5 + 2.0,
					uDB3wruetn1 = num5 + num7 - 2.0,
					Cl33w6C0YYN = item6 - 11.0,
					jxH3wXIATfR = item6 + 11.0
				});
			}
		}
		TextBlock element4 = new TextBlock
		{
			Text = $"Click trực tiếp vào [1..{num15}], [H1..H4] hoặc chấm thép",
			Foreground = new SolidColorBrush(Color.FromRgb(154, 160, 172)),
			FontSize = 11.0,
			Width = 310.0,
			TextAlignment = TextAlignment.Center
		};
		Canvas.SetLeft(element4, 7.0);
		Canvas.SetTop(element4, 442.0);
		((Panel)QuickSectionCanvas).Children.Add(element4);
		TextBlock element5 = new TextBlock
		{
			Text = "Đỏ: Chủ trên · Xanh: Chủ dưới · Cam: Lớp 2 · Sườn: Giá G",
			Foreground = new SolidColorBrush(Color.FromRgb(108, 114, 127)),
			FontSize = 10.5,
			Width = 310.0,
			TextAlignment = TextAlignment.Center
		};
		Canvas.SetLeft(element5, 7.0);
		Canvas.SetTop(element5, 462.0);
		((Panel)QuickSectionCanvas).Children.Add(element5);
		if (TxtQuickPickVertSummary != null)
		{
			List<string> list6 = new List<string>();
			foreach (int item12 in list_)
			{
				list6.Add($"Cột {item12} (C)");
			}
			foreach (Tuple<int, int> item13 in list_2)
			{
				list6.Add($"Lồng {item13.Item1}-{item13.Item2}");
			}
			TxtQuickPickVertSummary.Text = ((beamQuickLayoutViewModel.ApplyStructuralStirrup && list6.Count > 0) ? ("Đai đứng: " + string.Join(", ", list6)) : "Đai đứng: Chưa chọn");
		}
		if (TxtQuickPickHorizSummary != null)
		{
			TxtQuickPickHorizSummary.Text = ((beamQuickLayoutViewModel.ApplyStructuralStirrup && beamQuickLayoutViewModel.ApplyHorizontalStirrup && list2.Count > 0) ? ("Đai ngang: " + string.Join(", ", list2.Select((int r) => $"H{r}"))) : "Đai ngang: Tắt");
		}
	}

	private void WucsBqn9IML(double double_2, double double_3, double double_4, Brush brush_0)
	{
		Ellipse element = new Ellipse
		{
			Width = double_4 * 2.0,
			Height = double_4 * 2.0,
			Fill = brush_0,
			Stroke = new SolidColorBrush(Color.FromRgb(16, 18, 24)),
			StrokeThickness = 1.4
		};
		Canvas.SetLeft(element, double_2 - double_4);
		Canvas.SetTop(element, double_3 - double_4);
		((Panel)QuickSectionCanvas).Children.Add(element);
	}

	private void EjFsBgKdvaZ(double double_2, double double_3, double double_4)
	{
		Ellipse element = new Ellipse
		{
			Width = double_4 * 2.0,
			Height = double_4 * 2.0,
			Fill = new SolidColorBrush(Color.FromArgb(25, byte.MaxValue, 183, 77)),
			Stroke = new SolidColorBrush(Color.FromArgb(140, byte.MaxValue, 183, 77)),
			StrokeThickness = 1.2,
			StrokeDashArray = new DoubleCollection { 2.0, 1.5 }
		};
		Canvas.SetLeft(element, double_2 - double_4);
		Canvas.SetTop(element, double_3 - double_4);
		((Panel)QuickSectionCanvas).Children.Add(element);
	}

	private void huksBaBvMg5(double double_2, double double_3, double double_4, double double_5, string string_1, bool bool_4, Color color_0, Color color_1)
	{
		Border element = new Border
		{
			Width = double_4,
			Height = double_5,
			Background = new SolidColorBrush(color_0),
			BorderBrush = new SolidColorBrush(color_1),
			BorderThickness = new Thickness(bool_4 ? 1.5 : 1.1),
			CornerRadius = new CornerRadius(4.0),
			Child = new TextBlock
			{
				Text = string_1,
				Foreground = new SolidColorBrush((!bool_4) ? Color.FromRgb(184, 190, 204) : Colors.White),
				FontSize = 11.0,
				FontWeight = FontWeights.Bold,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			}
		};
		Canvas.SetLeft(element, double_2 - double_4 / 2.0);
		Canvas.SetTop(element, double_3 - double_5 / 2.0);
		((Panel)QuickSectionCanvas).Children.Add(element);
	}


	[CompilerGenerated]
	private void TXksBKXiBDn()
	{
		((DispatcherObject)this).Dispatcher.InvokeAsync((Action)icAsBOV8xRM);
	}

	[CompilerGenerated]
	private void tbCsBEcPKJR()
	{
		((DispatcherObject)this).Dispatcher.InvokeAsync((Action)icAsBOV8xRM);
	}

	[CompilerGenerated]
	private void HwgsB48XFib(object sender, RoutedEventArgs e)
	{
		Py6sBM4uy0M();
	}

	[CompilerGenerated]
	private void Rn4sBoKnYNb(object sender, RoutedEventArgs e)
	{
		eBKsBxnA7oN();
	}

	internal static bool JbhZjowlhmrmXhfIBKvR()
	{
		return Ik4yFbwlGfNTYDM4ZeBf == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D;

public partial class QuickBeam2DWindow : BaseWindow, IComponentConnector
{
	private readonly DrawingVisualHost Nksj4yrvggJ;

	private string nRyj4SecaTF = "moment";

	private string NMXj4WuQAga = "select";

	private double fJ0j4835aD7 = 45.0;

	private double PZKj45slDl8 = 120.0;

	private double VwMj4uw925F = 220.0;

	private bool iX5j418tRdg;

	private Point XZqj47w6j6y;

	private FrameNode JfPj4O18lSx;

	private Point kl1j4qpeSfr;

	private FrameNode sT7j4ghG5UG;

	private FrameElement2D J2Fj4aCaDhn;

	private bool Jlnj4K2uU0C;

	private FrameElement2D BiJj4EycQVm;

	private GridLength BiSj44m9w9T = new GridLength(240.0);

	private bool a6pj4o37FL3;

	private static object lSRmtC6u2XfgJXne6iZq;

	private QuickBeam2DViewModel ViewModel => DataContext as QuickBeam2DViewModel;

	public QuickBeam2DWindow()
	{
		InitializeComponent();
		Nksj4yrvggJ = new DrawingVisualHost();
		((Panel)mainCanvas).Children.Add(Nksj4yrvggJ);
		Loaded += lMFjEI8XF0b;
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			ZoomFit();
		};
		PreviewKeyDown += zOnjEyo12gS;
	}

	private void lMFjEI8XF0b(object sender, RoutedEventArgs e)
	{
		if (DataContext is QuickBeam2DViewModel quickBeam2DViewModel2)
		{
			quickBeam2DViewModel2.OnAnalysisUpdated = () =>
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					Redraw();
				}));
			};
		}
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			ZoomFit();
		}), (DispatcherPriority)6, Array.Empty<object>());
	}

	private void zOnjEyo12gS(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key != 13)
		{
			return;
		}
		if (((UIElement)miniLoadPopover).Visibility != Visibility.Visible)
		{
			if (JfPj4O18lSx != null)
			{
				JfPj4O18lSx = null;
				Redraw();
			}
			else if (NMXj4WuQAga != "select")
			{
				qmSjE8xQsUA("select");
			}
		}
		else
		{
			uOYjEOPinfy();
		}
	}

	private void EfTjES6dhUm(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: string tag } button)
		{
			nRyj4SecaTF = tag;
			((Control)btnTabModel).Background = Brushes.Transparent;
			((Control)btnTabModel).Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139));
			((Control)btnTabMoment).Background = Brushes.Transparent;
			((Control)btnTabMoment).Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139));
			((Control)btnTabShear).Background = Brushes.Transparent;
			((Control)btnTabShear).Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139));
			((Control)btnTabAxial).Background = Brushes.Transparent;
			((Control)btnTabAxial).Foreground = new SolidColorBrush(Color.FromRgb(168, 85, 247));
			((Control)btnTabDefl).Background = Brushes.Transparent;
			((Control)btnTabDefl).Foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248));
			((Control)btnTabReport).Background = Brushes.Transparent;
			((Control)btnTabReport).Foreground = new SolidColorBrush(Color.FromRgb(16, 185, 129));
			button.Background = new SolidColorBrush(Color.FromRgb(59, 130, 246));
			button.Foreground = Brushes.White;
			if (!(tag == "report"))
			{
				rowCanvas.Height = new GridLength(1.0, GridUnitType.Star);
				rowRebar.Height = GridLength.Auto;
				((UIElement)mainCanvas).Visibility = Visibility.Visible;
				((UIElement)cadToolbar).Visibility = Visibility.Visible;
				((UIElement)canvasToolbar).Visibility = Visibility.Visible;
				((UIElement)probeHud).Visibility = Visibility.Visible;
				((UIElement)reportScrollViewer).Visibility = Visibility.Collapsed;
				((UIElement)rebarCard).Visibility = Visibility.Visible;
				Redraw();
			}
			else
			{
				rowCanvas.Height = new GridLength(1.0, GridUnitType.Star);
				rowRebar.Height = new GridLength(0.0);
				((UIElement)mainCanvas).Visibility = Visibility.Collapsed;
				((UIElement)cadToolbar).Visibility = Visibility.Collapsed;
				((UIElement)canvasToolbar).Visibility = Visibility.Collapsed;
				((UIElement)probeHud).Visibility = Visibility.Collapsed;
				((UIElement)reportScrollViewer).Visibility = Visibility.Visible;
				((UIElement)rebarCard).Visibility = Visibility.Collapsed;
				vBLj43SwiLb();
			}
		}
	}

	private void JhQjEWXHDx4(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: string tag })
		{
			qmSjE8xQsUA(tag);
		}
	}

	private void qmSjE8xQsUA(string string_2)
	{
		NMXj4WuQAga = string_2;
		JfPj4O18lSx = null;
		if (ViewModel != null)
		{
			ViewModel.CadToolMode = string_2;
		}
		Color color = (Jlnj4K2uU0C ? Color.FromRgb(241, 245, 249) : Color.FromRgb(28, 31, 46));
		((Control)btnCadSelect).Background = new SolidColorBrush(color);
		((Control)btnCadSelect).Foreground = new SolidColorBrush(Jlnj4K2uU0C ? Color.FromRgb(51, 65, 85) : Color.FromRgb(203, 213, 225));
		((Control)btnCadDraw).Background = new SolidColorBrush(color);
		((Control)btnCadDraw).Foreground = new SolidColorBrush(Jlnj4K2uU0C ? Color.FromRgb(2, 132, 199) : Color.FromRgb(56, 189, 248));
		((Control)btnCadSupport).Background = new SolidColorBrush(color);
		((Control)btnCadSupport).Foreground = new SolidColorBrush((!Jlnj4K2uU0C) ? Color.FromRgb(245, 158, 11) : Color.FromRgb(217, 119, 6));
		((Control)btnCadLoad).Background = new SolidColorBrush(color);
		((Control)btnCadLoad).Foreground = new SolidColorBrush((!Jlnj4K2uU0C) ? Color.FromRgb(16, 185, 129) : Color.FromRgb(5, 150, 105));
		((Control)btnCadDelete).Background = new SolidColorBrush(color);
		((Control)btnCadDelete).Foreground = new SolidColorBrush((!Jlnj4K2uU0C) ? Color.FromRgb(244, 63, 94) : Color.FromRgb(225, 29, 72));
		switch (string_2)
		{
		case "select":
			((Control)btnCadSelect).Background = new SolidColorBrush(Color.FromRgb(59, 130, 246));
			((Control)btnCadSelect).Foreground = Brushes.White;
			((FrameworkElement)viewportBox).Cursor = Cursors.Arrow;
			break;
		case "delete":
			((Control)btnCadDelete).Background = new SolidColorBrush(Color.FromRgb(244, 63, 94));
			((Control)btnCadDelete).Foreground = Brushes.White;
			((FrameworkElement)viewportBox).Cursor = Cursors.Hand;
			break;
		case "load":
			((Control)btnCadLoad).Background = new SolidColorBrush(Color.FromRgb(16, 185, 129));
			((Control)btnCadLoad).Foreground = Brushes.White;
			((FrameworkElement)viewportBox).Cursor = Cursors.Cross;
			break;
		case "support":
			((Control)btnCadSupport).Background = new SolidColorBrush(Color.FromRgb(245, 158, 11));
			((Control)btnCadSupport).Foreground = Brushes.Black;
			((FrameworkElement)viewportBox).Cursor = Cursors.Hand;
			break;
		case "draw":
			((Control)btnCadDraw).Background = new SolidColorBrush(Color.FromRgb(59, 130, 246));
			((Control)btnCadDraw).Foreground = Brushes.White;
			((FrameworkElement)viewportBox).Cursor = Cursors.Cross;
			break;
		}
		Redraw();
	}

	private void p6djE5Wi7yn(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)cboSupportType).SelectedItem is ComboBoxItem { Tag: string tag } && Enum.TryParse<FrameSupportType>(tag, out var result) && ViewModel != null)
		{
			ViewModel.SelectedSupportTypeToAssign = result;
		}
	}

	private void nmLjEu9bvBH(object sender, SelectionChangedEventArgs e)
	{
		double result2;
		if (((Selector)cboQuickLoad).SelectedItem is ComboBoxItem { Tag: string tag })
		{
			if (double.TryParse(tag, out var result) && ViewModel != null)
			{
				ViewModel.SelectedLoadValueToAssign = result;
			}
		}
		else if (((ComboBox)cboQuickLoad).Text != null && double.TryParse(((ComboBox)cboQuickLoad).Text.Replace("kN/m", "").Trim(), out result2) && ViewModel != null)
		{
			ViewModel.SelectedLoadValueToAssign = result2;
		}
	}

	private void XeCjE1MiZ1W(object sender, SelectionChangedEventArgs e)
	{
		if (cboPresets == null || ((Selector)cboPresets).SelectedIndex <= 0)
		{
			return;
		}
		if (DataContext is QuickBeam2DViewModel quickBeam2DViewModel2)
		{
			switch (((Selector)cboPresets).SelectedIndex)
			{
			case 4:
				quickBeam2DViewModel2.ClearCadModelCommand?.Execute(null);
				break;
			case 3:
				quickBeam2DViewModel2.LoadPresetPortalFrameCommand?.Execute(null);
				break;
			case 1:
				quickBeam2DViewModel2.LoadPresetSlopedBeamCommand?.Execute(null);
				break;
			case 2:
				quickBeam2DViewModel2.LoadPresetContinuousBeamCommand?.Execute(null);
				break;
			}
		}
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			if (cboPresets != null)
			{
				((Selector)cboPresets).SelectedIndex = 0;
			}
		}), (DispatcherPriority)4, Array.Empty<object>());
	}

	private void XwRjE705i2I(FrameElement2D frameElement2D_2, Point point_2)
	{
		BiJj4EycQVm = frameElement2D_2;
		if (frameElement2D_2 != null)
		{
			txtMiniPopoverTitle.Text = $"Thanh #{frameElement2D_2.Id} (L = {frameElement2D_2.Length:F2}m)";
			((TextBox)txtMiniQVal).Text = ((frameElement2D_2.Q <= 0.0) ? "15.0" : frameElement2D_2.Q.ToString("F1"));
			double num = ((((FrameworkElement)miniLoadPopover).Width <= 0.0) ? 220.0 : ((FrameworkElement)miniLoadPopover).Width);
			double num2 = 150.0;
			double num3 = point_2.X - num / 2.0;
			double num4 = point_2.Y - num2 - 12.0;
			double actualWidth = ((FrameworkElement)viewportBox).ActualWidth;
			double actualHeight = ((FrameworkElement)viewportBox).ActualHeight;
			if (num3 < 10.0)
			{
				num3 = 10.0;
			}
			if (!(num3 + num <= actualWidth - 10.0))
			{
				num3 = actualWidth - num - 10.0;
			}
			if (!(num4 >= 10.0))
			{
				num4 = point_2.Y + 20.0;
			}
			if (num4 + num2 > actualHeight - 10.0)
			{
				num4 = actualHeight - num2 - 10.0;
			}
			((FrameworkElement)miniLoadPopover).Margin = new Thickness(num3, num4, 0.0, 0.0);
			((UIElement)miniLoadPopover).Visibility = Visibility.Visible;
			((UIElement)txtMiniQVal).Focus();
			((TextBoxBase)txtMiniQVal).SelectAll();
		}
	}

	private void uOYjEOPinfy()
	{
		((UIElement)miniLoadPopover).Visibility = Visibility.Collapsed;
		BiJj4EycQVm = null;
	}

	private void hHRjEqtClr0(object sender, RoutedEventArgs e)
	{
		uOYjEOPinfy();
	}

	private void oodjEgO4Qhc(object sender, RoutedEventArgs e)
	{
		vrPjEKgqqEr();
	}

	private void cFFjEaguAPF(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if ((int)e.Key != 6)
		{
			if ((int)e.Key == 13)
			{
				uOYjEOPinfy();
			}
		}
		else
		{
			vrPjEKgqqEr();
		}
	}

	private void vrPjEKgqqEr()
	{
		if (BiJj4EycQVm != null && double.TryParse(((TextBox)txtMiniQVal).Text.Trim(), out var result))
		{
			ViewModel?.LVjjaXIhcQc(BiJj4EycQVm.Id, result);
			Redraw();
		}
		uOYjEOPinfy();
	}

	private void c2bjEEWp93A(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: string tag } && double.TryParse(tag, out var result))
		{
			if (BiJj4EycQVm != null)
			{
				ViewModel?.LVjjaXIhcQc(BiJj4EycQVm.Id, result);
				Redraw();
			}
			uOYjEOPinfy();
		}
	}

	private void L32jE4YtLJu(object sender, RoutedEventArgs e)
	{
		if (BiJj4EycQVm != null)
		{
			ViewModel?.JQwja0lypyn(BiJj4EycQVm.Id);
			Redraw();
		}
		uOYjEOPinfy();
	}

	private Point LhEjEoiGvHq(double double_3, double double_4)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(PZKj45slDl8 + double_3 * fJ0j4835aD7, VwMj4uw925F - double_4 * fJ0j4835aD7);
	}

	private Point joejEkD78fZ(Point point_2)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		double num = (point_2.X - PZKj45slDl8) / fJ0j4835aD7;
		double num2 = (VwMj4uw925F - point_2.Y) / fJ0j4835aD7;
		return new Point(num, num2);
	}

	private void AxhjEABeK2l(object sender, MouseButtonEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)viewportBox);
		Point point_ = joejEkD78fZ(position);
		point_ = aJ9j4nj6S6J(point_, position);
		if (e.ClickCount != 2)
		{
			if (((UIElement)miniLoadPopover).Visibility == Visibility.Visible)
			{
				uOYjEOPinfy();
			}
			if (e.RightButton == MouseButtonState.Pressed)
			{
				if (JfPj4O18lSx != null)
				{
					JfPj4O18lSx = null;
					Redraw();
					return;
				}
				if (NMXj4WuQAga == "load")
				{
					FrameElement2D frameElement2D2 = eIRjEzgavQl(position, 18.0);
					if (frameElement2D2 != null)
					{
						ViewModel?.JQwja0lypyn(frameElement2D2.Id);
						Redraw();
						return;
					}
				}
			}
			if (e.LeftButton != MouseButtonState.Pressed)
			{
				return;
			}
			if (!(NMXj4WuQAga == "draw"))
			{
				if (!(NMXj4WuQAga == "support"))
				{
					if (NMXj4WuQAga == "load")
					{
						FUpjEdYaBNr(position);
						return;
					}
					if (NMXj4WuQAga == "delete")
					{
						d5qjEpIsajs(position);
						return;
					}
					iX5j418tRdg = true;
					XZqj47w6j6y = position;
					((UIElement)viewportBox).CaptureMouse();
				}
				else
				{
					mKijEYU7IBq(position);
				}
			}
			else
			{
				OA4jEF0wHba(point_);
			}
		}
		else
		{
			FrameElement2D frameElement2D3 = eIRjEzgavQl(position, 18.0);
			if (frameElement2D3 == null)
			{
				uOYjEOPinfy();
				ZoomFit();
			}
			else
			{
				XwRjE705i2I(frameElement2D3, position);
			}
		}
	}

	private void OA4jEF0wHba(Point point_2)
	{
		if (ViewModel == null)
		{
			return;
		}
		double double_ = Math.Round(point_2.X * 20.0) / 20.0;
		double double_2 = Math.Round(point_2.Y * 20.0) / 20.0;
		if (JfPj4O18lSx != null)
		{
			FrameNode frameNode = ViewModel.fUsjah7Wa4j(double_, double_2, FrameSupportType.RollerY);
			if (frameNode.Id != JfPj4O18lSx.Id)
			{
				ViewModel.SGljawXIDh4(JfPj4O18lSx, frameNode);
				JfPj4O18lSx = frameNode;
			}
			Redraw();
		}
		else
		{
			JfPj4O18lSx = ViewModel.fUsjah7Wa4j(double_, double_2, FrameSupportType.Pin);
			Redraw();
		}
	}

	private void mKijEYU7IBq(Point point_2)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null)
		{
			FrameNode frameNode = CBpjEtqbg0u(point_2, 22.0);
			if (frameNode != null)
			{
				ViewModel.nujjaQ8FE88(frameNode.Id, ViewModel.SelectedSupportTypeToAssign);
				Redraw();
			}
		}
	}

	private void FUpjEdYaBNr(Point point_2)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null)
		{
			FrameElement2D frameElement2D2 = eIRjEzgavQl(point_2, 18.0);
			if (frameElement2D2 != null)
			{
				ViewModel.LVjjaXIhcQc(frameElement2D2.Id, ViewModel.SelectedLoadValueToAssign);
				Redraw();
			}
		}
	}

	private void d5qjEpIsajs(Point point_2)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		FrameNode frameNode = CBpjEtqbg0u(point_2, 18.0);
		if (frameNode == null)
		{
			FrameElement2D frameElement2D2 = eIRjEzgavQl(point_2, 16.0);
			if (frameElement2D2 != null)
			{
				if (!(frameElement2D2.Q <= 0.0) || frameElement2D2.PointLoadP.HasValue)
				{
					ViewModel.JQwja0lypyn(frameElement2D2.Id);
				}
				else
				{
					ViewModel.hoGja6cnPDE(frameElement2D2.Id);
				}
				Redraw();
			}
		}
		else
		{
			ViewModel.iJEjar5fKog(frameNode.Id);
			Redraw();
		}
	}

	private FrameNode CBpjEtqbg0u(Point point_2, double double_3)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.FrameNodes != null)
		{
			foreach (FrameNode frameNode in ViewModel.FrameNodes)
			{
				Point val = LhEjEoiGvHq(frameNode.X, frameNode.Y);
				if (!(Math.Pow(val.X - point_2.X, 2.0) + Math.Pow(val.Y - point_2.Y, 2.0) > double_3 * double_3))
				{
					return frameNode;
				}
			}
			return null;
		}
		return null;
	}

	private FrameElement2D eIRjEzgavQl(Point point_2, double double_3)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.FrameElements == null || ViewModel?.FrameNodes == null)
		{
			return null;
		}
		Dictionary<int, FrameNode> dictionary = ViewModel.FrameNodes.ToDictionary((FrameNode n) => n.Id);
		foreach (FrameElement2D frameElement in ViewModel.FrameElements)
		{
			if (dictionary.ContainsKey(frameElement.NodeIId) && dictionary.ContainsKey(frameElement.NodeJId))
			{
				Point point_3 = LhEjEoiGvHq(dictionary[frameElement.NodeIId].X, dictionary[frameElement.NodeIId].Y);
				Point point_4 = LhEjEoiGvHq(dictionary[frameElement.NodeJId].X, dictionary[frameElement.NodeJId].Y);
				if (!(hBqj4VfXSCR(point_2, point_3, point_4) > double_3))
				{
					return frameElement;
				}
			}
		}
		return null;
	}

	private double hBqj4VfXSCR(Point point_2, Point point_3, Point point_4)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		double num = point_4.X - point_3.X;
		double num2 = point_4.Y - point_3.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double num4 = Math.Max(0.0, Math.Min(1.0, ((point_2.X - point_3.X) * num + (point_2.Y - point_3.Y) * num2) / num3));
			Point val = new Point(point_3.X + num4 * num, point_3.Y + num4 * num2);
			return Math.Sqrt(Math.Pow(point_2.X - val.X, 2.0) + Math.Pow(point_2.Y - val.Y, 2.0));
		}
		return Math.Sqrt(Math.Pow(point_2.X - point_3.X, 2.0) + Math.Pow(point_2.Y - point_3.Y, 2.0));
	}

	private Point aJ9j4nj6S6J(Point point_2, Point point_3)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null && ViewModel.IsSnapEnabled)
		{
			FrameNode frameNode = CBpjEtqbg0u(point_3, 16.0);
			if (frameNode != null)
			{
				return new Point(frameNode.X, frameNode.Y);
			}
		}
		if (((ViewModel == null || !ViewModel.IsOrthoEnabled) && (Keyboard.Modifiers & (ModifierKeys)4) != (ModifierKeys)4) || JfPj4O18lSx == null)
		{
			return point_2;
		}
		double num = Math.Abs(point_2.X - JfPj4O18lSx.X);
		double num2 = Math.Abs(point_2.Y - JfPj4O18lSx.Y);
		if (num >= num2)
		{
			return new Point(point_2.X, JfPj4O18lSx.Y);
		}
		return new Point(JfPj4O18lSx.X, point_2.Y);
	}

	private void DeCj4srGOJc(object sender, MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)viewportBox);
		if (iX5j418tRdg)
		{
			double num = position.X - XZqj47w6j6y.X;
			double num2 = position.Y - XZqj47w6j6y.Y;
			PZKj45slDl8 += num;
			VwMj4uw925F += num2;
			XZqj47w6j6y = position;
			Redraw();
		}
		else
		{
			Point point_ = joejEkD78fZ(position);
			kl1j4qpeSfr = aJ9j4nj6S6J(point_, position);
			sT7j4ghG5UG = CBpjEtqbg0u(position, 16.0);
			J2Fj4aCaDhn = eIRjEzgavQl(position, 12.0);
			jjSj4xC3JMo(position);
		}
	}

	private void wLTj4Hdlhso(object sender, MouseButtonEventArgs e)
	{
		if (iX5j418tRdg)
		{
			iX5j418tRdg = false;
			((UIElement)viewportBox).ReleaseMouseCapture();
		}
	}

	private void BEXj4UxYrP7(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)viewportBox);
		double double_ = ((e.Delta <= 0) ? 0.85 : 1.15);
		XBUj49j1t2S(position, double_);
	}

	private void NLpj4LBH0Yt(object sender, RoutedEventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		XBUj49j1t2S(new Point(((FrameworkElement)viewportBox).ActualWidth / 2.0, ((FrameworkElement)viewportBox).ActualHeight / 2.0), 1.2);
	}

	private void dqij4C63T62(object sender, RoutedEventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		XBUj49j1t2S(new Point(((FrameworkElement)viewportBox).ActualWidth / 2.0, ((FrameworkElement)viewportBox).ActualHeight / 2.0), 0.8);
	}

	private void zLDj4iwCEuO(object sender, RoutedEventArgs e)
	{
		ZoomFit();
	}

	private void Llsj4eMFFy9(object sender, RoutedEventArgs e)
	{
		Jlnj4K2uU0C = !Jlnj4K2uU0C;
		h4Kj4lLQt2G();
		Redraw();
	}

	private void h4Kj4lLQt2G()
	{
		if (!Jlnj4K2uU0C)
		{
			((Border)viewportBox).Background = new SolidColorBrush(Color.FromRgb(7, 8, 12));
			((Border)viewportBox).BorderBrush = new SolidColorBrush(Color.FromRgb(37, 40, 56));
			((Border)cadToolbar).Background = new SolidColorBrush(Color.FromArgb(234, 14, 16, 23));
			((Border)cadToolbar).BorderBrush = new SolidColorBrush(Color.FromRgb(43, 48, 69));
			((Border)canvasToolbar).Background = new SolidColorBrush(Color.FromArgb(217, 14, 16, 23));
			((Border)canvasToolbar).BorderBrush = new SolidColorBrush(Color.FromRgb(43, 48, 69));
			((Border)probeHud).Background = new SolidColorBrush(Color.FromArgb(234, 15, 17, 26));
			((Border)probeHud).BorderBrush = new SolidColorBrush(Color.FromRgb(43, 48, 69));
			txtProbeInfo.Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184));
			((ContentControl)btnToggleBg).Content = "☀\ufe0f Nền trắng";
			((Control)btnToggleBg).Foreground = new SolidColorBrush(Color.FromRgb(245, 158, 11));
			((FrameworkElement)btnToggleBg).ToolTip = "Chuyển đổi giữa Nền tối (CAD) và Nền trắng (In ấn/Báo cáo)";
		}
		else
		{
			((Border)viewportBox).Background = new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue));
			((Border)viewportBox).BorderBrush = new SolidColorBrush(Color.FromRgb(203, 213, 225));
			((Border)cadToolbar).Background = new SolidColorBrush(Color.FromArgb(240, 248, 250, 252));
			((Border)cadToolbar).BorderBrush = new SolidColorBrush(Color.FromRgb(203, 213, 225));
			((Border)canvasToolbar).Background = new SolidColorBrush(Color.FromArgb(240, 248, 250, 252));
			((Border)canvasToolbar).BorderBrush = new SolidColorBrush(Color.FromRgb(203, 213, 225));
			((Border)probeHud).Background = new SolidColorBrush(Color.FromArgb(240, 248, 250, 252));
			((Border)probeHud).BorderBrush = new SolidColorBrush(Color.FromRgb(203, 213, 225));
			txtProbeInfo.Foreground = new SolidColorBrush(Color.FromRgb(51, 65, 85));
			((ContentControl)btnToggleBg).Content = "\ud83c\udf19 Nền tối";
			((Control)btnToggleBg).Foreground = new SolidColorBrush(Color.FromRgb(2, 132, 199));
			((FrameworkElement)btnToggleBg).ToolTip = "Chuyển về nền đen kỹ thuật (CAD Dark)";
		}
		qmSjE8xQsUA(NMXj4WuQAga);
	}

	private Color wwVj4MaBtNP(Color color_0)
	{
		if (!Jlnj4K2uU0C)
		{
			return color_0;
		}
		if ((0.299 * (double)(int)color_0.R + 0.587 * (double)(int)color_0.G + 0.114 * (double)(int)color_0.B) / 255.0 <= 0.55)
		{
			return color_0;
		}
		byte r = (byte)Math.Max(0, (int)((double)(int)color_0.R * 0.65));
		byte g = (byte)Math.Max(0, (int)((double)(int)color_0.G * 0.65));
		byte b = (byte)Math.Max(0, (int)((double)(int)color_0.B * 0.65));
		return Color.FromRgb(r, g, b);
	}

	private void XBUj49j1t2S(Point point_2, double double_3)
	{
		double num = Math.Min(Math.Max(fJ0j4835aD7 * double_3, 5.0), 300.0);
		PZKj45slDl8 = point_2.X - (point_2.X - PZKj45slDl8) * (num / fJ0j4835aD7);
		VwMj4uw925F = point_2.Y - (point_2.Y - VwMj4uw925F) * (num / fJ0j4835aD7);
		fJ0j4835aD7 = num;
		Redraw();
	}

	private void ZoomFit()
	{
		if (!(((FrameworkElement)viewportBox).ActualWidth >= 20.0) || ((FrameworkElement)viewportBox).ActualHeight < 20.0)
		{
			return;
		}
		ObservableCollection<FrameNode> observableCollection = ViewModel?.FrameNodes;
		if (observableCollection != null && observableCollection.Count != 0)
		{
			double num = observableCollection.Min((FrameNode n) => n.X);
			double num2 = observableCollection.Max((FrameNode n) => n.X);
			double num3 = observableCollection.Min((FrameNode n) => n.Y);
			double num4 = observableCollection.Max((FrameNode n) => n.Y);
			double num5 = Math.Max(num2 - num, 1.5);
			double num6 = Math.Max(num4 - num3, 1.5);
			double num7 = Math.Max(150.0, ((FrameworkElement)viewportBox).ActualWidth - 140.0);
			double num8 = Math.Max(120.0, ((FrameworkElement)viewportBox).ActualHeight - 110.0);
			double val = num7 / num5;
			double val2 = num8 / num6;
			fJ0j4835aD7 = Math.Min(val, val2);
			fJ0j4835aD7 = Math.Max(10.0, Math.Min(fJ0j4835aD7, 200.0));
			double num9 = (num + num2) / 2.0;
			double num10 = (num3 + num4) / 2.0;
			PZKj45slDl8 = ((FrameworkElement)viewportBox).ActualWidth / 2.0 - num9 * fJ0j4835aD7;
			VwMj4uw925F = ((FrameworkElement)viewportBox).ActualHeight / 2.0 + num10 * fJ0j4835aD7;
			Redraw();
		}
		else
		{
			fJ0j4835aD7 = 45.0;
			PZKj45slDl8 = ((FrameworkElement)viewportBox).ActualWidth / 3.0;
			VwMj4uw925F = ((FrameworkElement)viewportBox).ActualHeight / 2.0;
			Redraw();
		}
	}

	private void jjSj4xC3JMo(Point point_2)
	{
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		if (NMXj4WuQAga == "draw")
		{
			if (JfPj4O18lSx != null)
			{
				double num = kl1j4qpeSfr.X - JfPj4O18lSx.X;
				double num2 = kl1j4qpeSfr.Y - JfPj4O18lSx.Y;
				double value = Math.Sqrt(num * num + num2 * num2);
				double value2 = Math.Atan2(num2, num) * 180.0 / Math.PI;
				txtProbeInfo.Text = $"Đang vẽ: L = {value:F2}m • Góc nghiêng: {value2:F1}° • Điểm cuối: ({kl1j4qpeSfr.X:F2}, {kl1j4qpeSfr.Y:F2})";
			}
			else
			{
				txtProbeInfo.Text = $"Click chuột trái để đặt điểm bắt đầu • Tọa độ: ({kl1j4qpeSfr.X:F2}, {kl1j4qpeSfr.Y:F2})";
			}
			Redraw();
		}
		else if (!(NMXj4WuQAga == "support"))
		{
			if (NMXj4WuQAga == "delete")
			{
				if (sT7j4ghG5UG != null)
				{
					txtProbeInfo.Text = $"Click chuột để XÓA Nút {sT7j4ghG5UG.Id} (và các thanh liên kết)";
				}
				else if (J2Fj4aCaDhn != null)
				{
					txtProbeInfo.Text = $"Click chuột để XÓA Thanh #{J2Fj4aCaDhn.Id}";
				}
				else
				{
					txtProbeInfo.Text = "Click chuột lên Nút hoặc Thanh bất kỳ để xóa";
				}
				Redraw();
				return;
			}
			if (NMXj4WuQAga == "load")
			{
				if (J2Fj4aCaDhn != null)
				{
					txtProbeInfo.Text = $"Click chuột để GÁN TẢI q = {ViewModel?.SelectedLoadValueToAssign:F1} kN/m vào Thanh #{J2Fj4aCaDhn.Id} (L = {J2Fj4aCaDhn.Length:F2}m) • Chuột phải để XÓA tải";
				}
				else
				{
					txtProbeInfo.Text = $"Rê và click lên Thanh bất kỳ để gán tải [q = {ViewModel?.SelectedLoadValueToAssign:F1} kN/m] • Chuột phải để xóa tải";
				}
				Redraw();
				return;
			}
			FrameAnalysisResult frameAnalysisResult = ViewModel?.FrameResult;
			if (frameAnalysisResult != null && frameAnalysisResult.MemberDiagrams != null && frameAnalysisResult.MemberDiagrams.Count != 0)
			{
				FrameElement2D EiiBgWaS0sm = eIRjEzgavQl(point_2, 18.0);
				if (EiiBgWaS0sm != null)
				{
					FrameMemberDiagram frameMemberDiagram = frameAnalysisResult.MemberDiagrams.FirstOrDefault((FrameMemberDiagram m) => m.ElementId == EiiBgWaS0sm.Id);
					if (frameMemberDiagram != null)
					{
						Point val = LhEjEoiGvHq(frameMemberDiagram.Xi, frameMemberDiagram.Yi);
						Point val2 = LhEjEoiGvHq(frameMemberDiagram.Xj, frameMemberDiagram.Yj);
						double num3 = Math.Sqrt(Math.Pow(val2.X - val.X, 2.0) + Math.Pow(val2.Y - val.Y, 2.0));
						double num4 = 0.5;
						if (!(num3 <= 0.001))
						{
							num4 = Math.Max(0.0, Math.Min(1.0, ((point_2.X - val.X) * (val2.X - val.X) + (point_2.Y - val.Y) * (val2.Y - val.Y)) / (num3 * num3)));
						}
						int num5 = Math.Min((int)(num4 * (double)frameMemberDiagram.Xs.Count), frameMemberDiagram.Xs.Count - 1);
						double value3 = frameMemberDiagram.Xs[num5];
						double value4 = frameMemberDiagram.Ms[num5];
						double value5 = frameMemberDiagram.Vs[num5];
						double value6 = frameMemberDiagram.Ns[num5];
						double value7 = ((num5 >= frameMemberDiagram.Us_defl.Count) ? 0.0 : frameMemberDiagram.Us_defl[num5]);
						txtProbeInfo.Text = $"Thanh #{frameMemberDiagram.ElementId} (x = {value3:F2}/{frameMemberDiagram.L:F2}m) • M: {value4:F1} kNm • V: {value5:F1} kN • N: {value6:F1} kN • Võng: {value7:F2} mm";
						Redraw();
						return;
					}
				}
				txtProbeInfo.Text = $"Tọa độ con trỏ: ({kl1j4qpeSfr.X:F2}m, {kl1j4qpeSfr.Y:F2}m)";
				Redraw();
			}
			else
			{
				txtProbeInfo.Text = "Rê chuột lên sơ đồ để xem tọa độ & nội lực chi tiết";
				Redraw();
			}
		}
		else
		{
			if (sT7j4ghG5UG != null)
			{
				txtProbeInfo.Text = $"Click chuột để gán gối [{ViewModel?.SelectedSupportTypeToAssign}] vào Nút {sT7j4ghG5UG.Id} ({sT7j4ghG5UG.X:F2}m, {sT7j4ghG5UG.Y:F2}m)";
			}
			else
			{
				txtProbeInfo.Text = $"Rê và click lên Nút bất kỳ để gán gối [{ViewModel?.SelectedSupportTypeToAssign}] • Tọa độ: ({kl1j4qpeSfr.X:F2}, {kl1j4qpeSfr.Y:F2})";
			}
			Redraw();
		}
	}

	private void XFaj4mhcAlg(object sender, DataGridCellEditEndingEventArgs e)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			ViewModel?.gm7ja5vbwVn();
		}), Array.Empty<object>());
	}

	private void FL3j4jmfNXr(object sender, RoutedEventArgs e)
	{
		if (((UIElement)rebarContentPanel).Visibility != Visibility.Visible)
		{
			((UIElement)rebarContentPanel).Visibility = Visibility.Visible;
			((UIElement)rebarSplitter).Visibility = Visibility.Visible;
			rowRebar.Height = ((BiSj44m9w9T.Value <= 100.0) ? new GridLength(240.0) : BiSj44m9w9T);
			((ContentControl)btnToggleRebar).Content = "▼ Thu gọn bảng thép";
		}
		else
		{
			BiSj44m9w9T = rowRebar.Height;
			((UIElement)rebarContentPanel).Visibility = Visibility.Collapsed;
			((UIElement)rebarSplitter).Visibility = Visibility.Collapsed;
			rowRebar.Height = GridLength.Auto;
			((ContentControl)btnToggleRebar).Content = "▲ Mở rộng bảng thép";
		}
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(ZoomFit), (DispatcherPriority)4, Array.Empty<object>());
	}

	private void uQkj4NYWk49(object sender, RoutedEventArgs e)
	{
		PrintDialog printDialog = new PrintDialog();
		if (printDialog.ShowDialog() != true)
		{
			return;
		}
		QuickBeam2DViewModel viewModel = ViewModel;
		object obj;
		if (viewModel != null)
		{
			obj = viewModel.CalculationReport;
			if (obj != null)
			{
				goto IL_002d;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_002d;
		IL_002d:
		FlowDocument flowDocument = new FlowDocument(new Paragraph(new Run((string)obj)))
		{
			FontFamily = new FontFamily("Consolas, Segoe UI"),
			FontSize = 11.0,
			PagePadding = new Thickness(40.0)
		};
		printDialog.PrintDocument(((IDocumentPaginatorSource)flowDocument).DocumentPaginator, "Thuyết Minh Dầm / Khung 2D - TCVN 5574:2018");
	}

	private BitmapSource CTCj4caLRTW(string string_2, int int_0, int int_1)
	{
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		ObservableCollection<FrameNode> observableCollection = ViewModel?.FrameNodes;
		if (observableCollection == null || observableCollection.Count == 0)
		{
			return null;
		}
		double num = fJ0j4835aD7;
		double pZKj45slDl = PZKj45slDl8;
		double vwMj4uw925F = VwMj4uw925F;
		bool jlnj4K2uU0C = Jlnj4K2uU0C;
		try
		{
			double num2 = observableCollection.Min((FrameNode n) => n.X);
			double num3 = observableCollection.Max((FrameNode n) => n.X);
			double num4 = observableCollection.Min((FrameNode n) => n.Y);
			double num5 = observableCollection.Max((FrameNode n) => n.Y);
			double num6 = Math.Max(num3 - num2, 1.5);
			double num7 = Math.Max(num5 - num4, 1.5);
			double num8 = Math.Max(80.0, (double)int_0 - 140.0);
			double num9 = Math.Max(60.0, (double)int_1 - 170.0);
			double val = num8 / num6;
			double val2 = num9 / num7;
			fJ0j4835aD7 = Math.Min(val, val2);
			fJ0j4835aD7 = Math.Max(8.0, Math.Min(fJ0j4835aD7, 220.0));
			double num10 = (num2 + num3) / 2.0;
			double num11 = (num4 + num5) / 2.0;
			PZKj45slDl8 = (double)int_0 / 2.0 - num10 * fJ0j4835aD7;
			VwMj4uw925F = (double)int_1 / 2.0 + num11 * fJ0j4835aD7;
			Jlnj4K2uU0C = true;
			DrawingVisual drawingVisual = new DrawingVisual();
			using (DrawingContext drawingContext = drawingVisual.RenderOpen())
			{
				drawingContext.DrawRectangle(Brushes.White, null, new Rect(0.0, 0.0, (double)int_0, (double)int_1));
				Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(226, 232, 240)), 1.0);
				((Freezable)pen).Freeze();
				drawingContext.DrawRectangle(null, pen, new Rect(0.5, 0.5, (double)(int_0 - 1), (double)(int_1 - 1)));
				SZuj4Rs7qs9(drawingContext, int_0, int_1);
				switch (string_2)
				{
				case "model":
					qsZj4DaiGqN(drawingContext);
					break;
				case "moment":
					iEbj4B6LhwE(drawingContext);
					break;
				case "deflection":
					XHij4Qkn5Bd(drawingContext);
					break;
				case "shear":
					cTyj4hnKU9P(drawingContext);
					break;
				}
				WM7j4vi8CYN(drawingContext);
			}
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(int_0, int_1, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			((Freezable)renderTargetBitmap).Freeze();
			return renderTargetBitmap;
		}
		finally
		{
			fJ0j4835aD7 = num;
			PZKj45slDl8 = pZKj45slDl;
			VwMj4uw925F = vwMj4uw925F;
			Jlnj4K2uU0C = jlnj4K2uU0C;
		}
	}

	private string qkRj4TF0rrI(BitmapSource bitmapSource_0)
	{
		if (bitmapSource_0 == null)
		{
			return string.Empty;
		}
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapSource_0));
		using MemoryStream memoryStream = new MemoryStream();
		pngBitmapEncoder.Save(memoryStream);
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	private void vBLj43SwiLb()
	{
		try
		{
			BitmapSource source = CTCj4caLRTW("model", 1000, 280);
			BitmapSource source2 = CTCj4caLRTW("moment", 1000, 280);
			BitmapSource source3 = CTCj4caLRTW("shear", 1000, 280);
			BitmapSource source4 = CTCj4caLRTW("deflection", 1000, 280);
			if (imgReportModel != null)
			{
				imgReportModel.Source = source;
			}
			if (imgReportMoment != null)
			{
				imgReportMoment.Source = source2;
			}
			if (imgReportShear != null)
			{
				imgReportShear.Source = source3;
			}
			if (imgReportDefl != null)
			{
				imgReportDefl.Source = source4;
			}
		}
		catch (Exception)
		{
		}
	}

	private void XcJj4Z9wv1b(object sender, RoutedEventArgs e)
	{
		try
		{
			BitmapSource bitmapSource_ = CTCj4caLRTW("model", 1040, 320);
			BitmapSource bitmapSource_2 = CTCj4caLRTW("moment", 1040, 320);
			BitmapSource bitmapSource_3 = CTCj4caLRTW("shear", 1040, 320);
			BitmapSource bitmapSource_4 = CTCj4caLRTW("deflection", 1040, 320);
			string string_ = qkRj4TF0rrI(bitmapSource_);
			string string_2 = qkRj4TF0rrI(bitmapSource_2);
			string string_3 = qkRj4TF0rrI(bitmapSource_3);
			string string_4 = qkRj4TF0rrI(bitmapSource_4);
			string contents = If6j4PISlw3(string_, string_2, string_3, string_4);
			string text = Path.Combine(Path.GetTempPath(), $"ThuyetMinh_Dam2D_{DateTime.Now:yyyyMMdd_HHmmss}.html");
			File.WriteAllText(text, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			MessageBox.Show("Có lỗi khi xuất thuyết minh HTML:\n" + ex.Message, "Xuất Thuyết Minh", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private string If6j4PISlw3(string string_2, string string_3, string string_4, string string_5)
	{
		QuickBeam2DViewModel viewModel = ViewModel;
		ConcreteGrade grade = viewModel?.SelectedConcrete ?? ConcreteGrade.B25;
		RebarGrade rebarGrade_ = viewModel?.SelectedRebar ?? RebarGrade.CB400V;
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(grade);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
		double value = b05F6bjIu0jYBC0XB7u3.XiR * (1.0 - 0.5 * b05F6bjIu0jYBC0XB7u3.XiR);
		FrameAnalysisResult frameAnalysisResult = viewModel?.FrameResult;
		double value2 = frameAnalysisResult?.M_Max ?? 0.0;
		double value3 = frameAnalysisResult?.M_Min ?? 0.0;
		double value4 = frameAnalysisResult?.V_Max ?? 0.0;
		double value5 = frameAnalysisResult?.U_Max ?? 0.0;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html lang=\"vi\">");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("  <meta charset=\"UTF-8\">");
		stringBuilder.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
		stringBuilder.AppendLine("  <title>Thuyết Minh Tính Toán Dầm BTCT 2D - TCVN 5574:2018</title>");
		stringBuilder.AppendLine("  <style>");
		stringBuilder.AppendLine("    * { box-sizing: border-box; margin: 0; padding: 0; }");
		stringBuilder.AppendLine("    body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif; background-color: #f1f5f9; color: #1e293b; line-height: 1.5; padding: 24px; }");
		stringBuilder.AppendLine("    .container { max-width: 1060px; margin: 0 auto; background: #ffffff; border-radius: 10px; box-shadow: 0 4px 20px rgba(0,0,0,0.08); overflow: hidden; padding: 36px 40px; }");
		stringBuilder.AppendLine("    .header { border-bottom: 2px solid #3b82f6; padding-bottom: 18px; margin-bottom: 24px; position: relative; }");
		stringBuilder.AppendLine("    .brand-tag { display: inline-block; background: #eff6ff; color: #2563eb; font-size: 11px; font-weight: 700; padding: 4px 10px; border-radius: 4px; text-transform: uppercase; letter-spacing: 0.5px; margin-bottom: 8px; }");
		stringBuilder.AppendLine("    .title { font-size: 22px; font-weight: 800; color: #0f172a; margin-bottom: 4px; text-transform: uppercase; }");
		stringBuilder.AppendLine("    .subtitle { font-size: 13px; color: #64748b; font-weight: 500; }");
		stringBuilder.AppendLine("    .header-actions { position: absolute; right: 0; top: 0; }");
		stringBuilder.AppendLine("    .btn-print { background: #3b82f6; color: #ffffff; border: none; border-radius: 6px; padding: 8px 16px; font-size: 12.5px; font-weight: 600; cursor: pointer; display: inline-flex; align-items: center; gap: 6px; box-shadow: 0 2px 6px rgba(59,130,246,0.3); transition: background 0.15s; }");
		stringBuilder.AppendLine("    .btn-print:hover { background: #2563eb; }");
		stringBuilder.AppendLine("    .section { margin-bottom: 30px; }");
		stringBuilder.AppendLine("    .section-title { font-size: 14.5px; font-weight: 700; color: #1e3a8a; border-left: 4px solid #3b82f6; padding-left: 10px; margin-bottom: 14px; text-transform: uppercase; letter-spacing: 0.3px; }");
		stringBuilder.AppendLine("    .info-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 14px; margin-bottom: 16px; }");
		stringBuilder.AppendLine("    .info-card { background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 8px; padding: 14px 16px; }");
		stringBuilder.AppendLine("    .info-card h4 { font-size: 12.5px; font-weight: 700; color: #334155; margin-bottom: 8px; display: flex; align-items: center; gap: 6px; }");
		stringBuilder.AppendLine("    .info-list { list-style: none; font-size: 12px; color: #475569; }");
		stringBuilder.AppendLine("    .info-list li { padding: 3px 0; display: flex; justify-content: space-between; border-bottom: 1px dashed #e2e8f0; }");
		stringBuilder.AppendLine("    .info-list li:last-child { border-bottom: none; }");
		stringBuilder.AppendLine("    .info-val { font-weight: 600; color: #0f172a; }");
		stringBuilder.AppendLine("    .diagram-grid { display: flex; flex-direction: column; gap: 20px; }");
		stringBuilder.AppendLine("    .diagram-card { border: 1px solid #e2e8f0; border-radius: 8px; overflow: hidden; background: #ffffff; box-shadow: 0 1px 4px rgba(0,0,0,0.04); page-break-inside: avoid; width: 100%; }");
		stringBuilder.AppendLine("    .diagram-header { padding: 9px 14px; font-size: 12.5px; font-weight: 700; border-bottom: 1px solid #e2e8f0; display: flex; justify-content: space-between; align-items: center; }");
		stringBuilder.AppendLine("    .diagram-header.model { background: #eff6ff; color: #1d4ed8; }");
		stringBuilder.AppendLine("    .diagram-header.moment { background: #fff1f2; color: #be123c; }");
		stringBuilder.AppendLine("    .diagram-header.shear { background: #f0fdf4; color: #15803d; }");
		stringBuilder.AppendLine("    .diagram-header.defl { background: #f0fdfa; color: #0f766e; }");
		stringBuilder.AppendLine("    .diagram-body { padding: 10px; text-align: center; background: #ffffff; }");
		stringBuilder.AppendLine("    .diagram-body img { width: 100%; max-height: 340px; object-fit: contain; display: block; border-radius: 4px; margin: 0 auto; }");
		stringBuilder.AppendLine("    .diagram-footer { padding: 7px 14px; font-size: 11.5px; background: #f8fafc; border-top: 1px solid #f1f5f9; color: #475569; }");
		stringBuilder.AppendLine("    table.tbl-report { width: 100%; border-collapse: collapse; font-size: 11.5px; text-align: center; page-break-inside: avoid; }");
		stringBuilder.AppendLine("    table.tbl-report th { background: #1e3a8a; color: #ffffff; font-weight: 600; padding: 8px 6px; border: 1px solid #1d4ed8; }");
		stringBuilder.AppendLine("    table.tbl-report td { padding: 7px 6px; border: 1px solid #cbd5e1; }");
		stringBuilder.AppendLine("    table.tbl-report tr:nth-child(even) { background: #f8fafc; }");
		stringBuilder.AppendLine("    .badge { display: inline-block; padding: 2px 7px; font-size: 10.5px; font-weight: 700; border-radius: 3px; }");
		stringBuilder.AppendLine("    .badge-ok { background: #dcfce7; color: #15803d; border: 1px solid #86efac; }");
		stringBuilder.AppendLine("    .badge-warn { background: #fee2e2; color: #b91c1c; border: 1px solid #fca5a5; }");
		stringBuilder.AppendLine("    .calc-code { background: #ffffff; color: #0f172a; font-family: 'Consolas', 'Cascadia Code', 'Courier New', monospace; font-size: 11.5px; line-height: 1.6; padding: 18px 22px; border: 1px solid #cbd5e1; border-left: 4px solid #1e40af; border-radius: 6px; overflow-x: auto; white-space: pre-wrap; word-wrap: break-word; box-shadow: 0 1px 3px rgba(0,0,0,0.04); }");
		stringBuilder.AppendLine("    .signature-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 20px; text-align: center; margin-top: 40px; page-break-inside: avoid; }");
		stringBuilder.AppendLine("    .sig-title { font-weight: 700; font-size: 12px; color: #334155; margin-bottom: 60px; text-transform: uppercase; }");
		stringBuilder.AppendLine("    .sig-name { font-size: 12px; font-weight: 600; color: #0f172a; border-top: 1px dotted #94a3b8; display: inline-block; padding-top: 6px; width: 80%; }");
		stringBuilder.AppendLine("    @media print {");
		stringBuilder.AppendLine("      body { background: #ffffff !important; padding: 0 !important; color: #000000 !important; }");
		stringBuilder.AppendLine("      .container { box-shadow: none !important; padding: 0 !important; max-width: 100% !important; border: none !important; }");
		stringBuilder.AppendLine("      .btn-print { display: none !important; }");
		stringBuilder.AppendLine("      .diagram-card, table.tbl-report, .signature-grid { page-break-inside: avoid; }");
		stringBuilder.AppendLine("      .calc-code { background: #ffffff !important; color: #000000 !important; border: 1px solid #94a3b8 !important; border-left: 3px solid #1e3a8a !important; font-size: 10.5px !important; line-height: 1.5 !important; padding: 10px 14px !important; }");
		stringBuilder.AppendLine("      table.tbl-report th { background: #f1f5f9 !important; color: #000000 !important; border: 1px solid #94a3b8 !important; }");
		stringBuilder.AppendLine("      table.tbl-report td { border: 1px solid #cbd5e1 !important; color: #000000 !important; }");
		stringBuilder.AppendLine("      @page { size: A4; margin: 12mm 15mm; }");
		stringBuilder.AppendLine("    }");
		stringBuilder.AppendLine("  </style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("  <div class=\"container\">");
		stringBuilder.AppendLine("    <div class=\"header\">");
		stringBuilder.AppendLine("      <div class=\"header-actions\">");
		stringBuilder.AppendLine("        <button class=\"btn-print\" onclick=\"window.print()\">\ud83d\udda8 In Thuyết Minh A4 / Lưu PDF</button>");
		stringBuilder.AppendLine("      </div>");
		stringBuilder.AppendLine("      <span class=\"brand-tag\">HT Structural • BIM Automation</span>");
		stringBuilder.AppendLine("      <h1 class=\"title\">THUYẾT MINH TÍNH TOÁN KẾT CẤU DẦM BTCT 2D</h1>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(121, 1, stringBuilder2);
		handler.AppendLiteral("      <p class=\"subtitle\">Tiêu chuẩn áp dụng: <b>TCVN 5574:2018</b> &amp; <b>TCVN 2737:2023</b> • Ngày xuất báo cáo: ");
		handler.AppendFormatted(DateTime.Now, "dd/MM/yyyy HH:mm");
		handler.AppendLiteral("</p>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("    </div>");
		stringBuilder.AppendLine("    <div class=\"section\">");
		stringBuilder.AppendLine("      <h3 class=\"section-title\">1. Thông số vật liệu</h3>");
		stringBuilder.AppendLine("      <div class=\"info-grid\">");
		stringBuilder.AppendLine("        <div class=\"info-card\">");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(31, 1, stringBuilder2);
		handler.AppendLiteral("          <h4>\ud83e\uddf1 Bê tông: ");
		handler.AppendFormatted(viewModel?.SelectedConcrete);
		handler.AppendLiteral("</h4>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder.AppendLine("          <ul class=\"info-list\">");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(100, 1, stringBuilder2);
		handler.AppendLiteral("            <li><span>Cường độ chịu nén tính toán Rb:</span> <span class=\"info-val\">");
		handler.AppendFormatted(concrete.Rb, "F1");
		handler.AppendLiteral(" MPa</span></li>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(101, 1, stringBuilder2);
		handler.AppendLiteral("            <li><span>Cường độ chịu kéo tính toán Rbt:</span> <span class=\"info-val\">");
		handler.AppendFormatted(concrete.Rbt, "F2");
		handler.AppendLiteral(" MPa</span></li>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(87, 1, stringBuilder2);
		handler.AppendLiteral("            <li><span>Mô đun đàn hồi Eb:</span> <span class=\"info-val\">");
		handler.AppendFormatted(concrete.Eb, "N0");
		handler.AppendLiteral(" MPa</span></li>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(86, 1, stringBuilder2);
		handler.AppendLiteral("            <li><span>Hệ số từ biến φ_b,cr:</span> <span class=\"info-val\">");
		handler.AppendFormatted(concrete.PhiCreep, "F1");
		handler.AppendLiteral("</span></li>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder.AppendLine("          </ul>");
		stringBuilder.AppendLine("        </div>");
		stringBuilder.AppendLine("        <div class=\"info-card\">");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
		handler.AppendLiteral("          <h4>\ud83d\udd29 Cốt thép: ");
		handler.AppendFormatted(viewModel?.SelectedRebar);
		handler.AppendLiteral("</h4>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder.AppendLine("          <ul class=\"info-list\">");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(100, 1, stringBuilder2);
		handler.AppendLiteral("            <li><span>Cường độ chịu kéo tính toán Rs:</span> <span class=\"info-val\">");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rs, "F0");
		handler.AppendLiteral(" MPa</span></li>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(101, 1, stringBuilder2);
		handler.AppendLiteral("            <li><span>Cường độ chịu nén tính toán Rsc:</span> <span class=\"info-val\">");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rsc, "F0");
		handler.AppendLiteral(" MPa</span></li>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(99, 1, stringBuilder2);
		handler.AppendLiteral("            <li><span>Cường độ chịu cắt cốt đai Rsw:</span> <span class=\"info-val\">");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rsw, "F0");
		handler.AppendLiteral(" MPa</span></li>");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(94, 2, stringBuilder2);
		handler.AppendLiteral("            <li><span>Giới hạn vùng nén ξR / αR:</span> <span class=\"info-val\">");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.XiR, "F3");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(value, "F3");
		handler.AppendLiteral("</span></li>");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder.AppendLine("          </ul>");
		stringBuilder.AppendLine("        </div>");
		stringBuilder.AppendLine("      </div>");
		stringBuilder.AppendLine("    </div>");
		stringBuilder.AppendLine("    <div class=\"section\">");
		stringBuilder.AppendLine("      <h3 class=\"section-title\">2. Hệ thống 4 biểu đồ phân tích kết cấu</h3>");
		stringBuilder.AppendLine("      <div class=\"diagram-grid\">");
		stringBuilder.AppendLine("        <div class=\"diagram-card\">");
		stringBuilder.AppendLine("          <div class=\"diagram-header model\"><span>1. Sơ đồ hình học &amp; Tải trọng tác dụng</span></div>");
		stringBuilder.AppendLine("          <div class=\"diagram-body\">");
		if (!string.IsNullOrEmpty(string_2))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder14 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(84, 1, stringBuilder2);
			handler.AppendLiteral("            <img src=\"data:image/png;base64,");
			handler.AppendFormatted(string_2);
			handler.AppendLiteral("\" alt=\"Sơ đồ hình học &amp; Tải trọng\"/>");
			stringBuilder14.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("          </div>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(79, 3, stringBuilder2);
		handler.AppendLiteral("          <div class=\"diagram-footer\">Số nhịp: ");
		handler.AppendFormatted((viewModel?.Spans?.Count).GetValueOrDefault());
		handler.AppendLiteral(" • Số phần tử: ");
		handler.AppendFormatted((viewModel?.FrameElements?.Count).GetValueOrDefault());
		handler.AppendLiteral(" • Số nút: ");
		handler.AppendFormatted((viewModel?.FrameNodes?.Count).GetValueOrDefault());
		handler.AppendLiteral("</div>");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder.AppendLine("        </div>");
		stringBuilder.AppendLine("        <div class=\"diagram-card\">");
		stringBuilder.AppendLine("          <div class=\"diagram-header moment\"><span>2. Biểu đồ Mô men uốn M (kNm)</span></div>");
		stringBuilder.AppendLine("          <div class=\"diagram-body\">");
		if (!string.IsNullOrEmpty(string_3))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder16 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(70, 1, stringBuilder2);
			handler.AppendLiteral("            <img src=\"data:image/png;base64,");
			handler.AppendFormatted(string_3);
			handler.AppendLiteral("\" alt=\"Biểu đồ Mô men M\"/>");
			stringBuilder16.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("          </div>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(88, 2, stringBuilder2);
		handler.AppendLiteral("          <div class=\"diagram-footer\">M+ max = <b>+");
		handler.AppendFormatted(value2, "F1");
		handler.AppendLiteral(" kNm</b> • M- max = <b>");
		handler.AppendFormatted(value3, "F1");
		handler.AppendLiteral(" kNm</b></div>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder.AppendLine("        </div>");
		stringBuilder.AppendLine("        <div class=\"diagram-card\">");
		stringBuilder.AppendLine("          <div class=\"diagram-header shear\"><span>3. Biểu đồ Lực cắt V (kN)</span></div>");
		stringBuilder.AppendLine("          <div class=\"diagram-body\">");
		if (!string.IsNullOrEmpty(string_4))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(71, 1, stringBuilder2);
			handler.AppendLiteral("            <img src=\"data:image/png;base64,");
			handler.AppendFormatted(string_4);
			handler.AppendLiteral("\" alt=\"Biểu đồ Lực cắt V\"/>");
			stringBuilder18.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("          </div>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(79, 1, stringBuilder2);
		handler.AppendLiteral("          <div class=\"diagram-footer\">Lực cắt lớn nhất: Vmax = <b>");
		handler.AppendFormatted(value4, "F1");
		handler.AppendLiteral(" kN</b></div>");
		stringBuilder19.AppendLine(ref handler);
		stringBuilder.AppendLine("        </div>");
		stringBuilder.AppendLine("        <div class=\"diagram-card\">");
		stringBuilder.AppendLine("          <div class=\"diagram-header defl\"><span>4. Biểu đồ Biến dạng chuyển vị võng u (mm)</span></div>");
		stringBuilder.AppendLine("          <div class=\"diagram-body\">");
		if (!string.IsNullOrEmpty(string_5))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder20 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(68, 1, stringBuilder2);
			handler.AppendLiteral("            <img src=\"data:image/png;base64,");
			handler.AppendFormatted(string_5);
			handler.AppendLiteral("\" alt=\"Biểu đồ Võng u\"/>");
			stringBuilder20.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("          </div>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(79, 1, stringBuilder2);
		handler.AppendLiteral("          <div class=\"diagram-footer\">Độ võng lớn nhất: umax = <b>");
		handler.AppendFormatted(value5, "F2");
		handler.AppendLiteral(" mm</b></div>");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder.AppendLine("        </div>");
		stringBuilder.AppendLine("      </div>");
		stringBuilder.AppendLine("    </div>");
		stringBuilder.AppendLine("    <div class=\"section\">");
		stringBuilder.AppendLine("      <h3 class=\"section-title\">3. Bảng tổng hợp kiểm toán cốt thép theo TCVN 5574:2018</h3>");
		stringBuilder.AppendLine("      <table class=\"tbl-report\">");
		stringBuilder.AppendLine("        <thead>");
		stringBuilder.AppendLine("          <tr>");
		stringBuilder.AppendLine("            <th>Vị trí</th>");
		stringBuilder.AppendLine("            <th>Kích thước (mm)</th>");
		stringBuilder.AppendLine("            <th>M tính toán (kNm)</th>");
		stringBuilder.AppendLine("            <th>As yc (cm²)</th>");
		stringBuilder.AppendLine("            <th>Thép lớp trên</th>");
		stringBuilder.AppendLine("            <th>Thép lớp dưới</th>");
		stringBuilder.AppendLine("            <th>Cốt đai</th>");
		stringBuilder.AppendLine("            <th>αm / μ%</th>");
		stringBuilder.AppendLine("            <th>Kiểm toán</th>");
		stringBuilder.AppendLine("          </tr>");
		stringBuilder.AppendLine("        </thead>");
		stringBuilder.AppendLine("        <tbody>");
		if (viewModel?.ScheduleColumns == null || viewModel.ScheduleColumns.Count <= 0)
		{
			stringBuilder.AppendLine("          <tr><td colspan=\"9\">Chưa có dữ liệu tính toán</td></tr>");
		}
		else
		{
			foreach (QuickBeamSpanResult scheduleColumn in viewModel.ScheduleColumns)
			{
				string value6 = ((!scheduleColumn.IsOverAlphaR) ? "<span class=\"badge badge-ok\">✓ ĐẠT (An toàn)</span>" : "<span class=\"badge badge-warn\">⚠ QUÁ TẢI (αm > αR)</span>");
				string value7 = ((!string.IsNullOrWhiteSpace(scheduleColumn.TopRebar)) ? (scheduleColumn.TopRebar + " (" + scheduleColumn.AsTopChosenText + " cm²)") : "-");
				string value8 = (string.IsNullOrWhiteSpace(scheduleColumn.BotRebar) ? "-" : (scheduleColumn.BotRebar + " (" + scheduleColumn.AsBotChosenText + " cm²)"));
				string value9 = (string.IsNullOrWhiteSpace(scheduleColumn.StirrupText) ? "-" : scheduleColumn.StirrupText);
				stringBuilder.AppendLine("          <tr>");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder22 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(102, 2, stringBuilder2);
				handler.AppendLiteral("            <td style=\"font-weight:600;\">");
				handler.AppendFormatted(scheduleColumn.HeaderTitle);
				handler.AppendLiteral("<br/><span style=\"font-size:10px;color:#64748b;\">");
				handler.AppendFormatted(scheduleColumn.SpanTitle);
				handler.AppendLiteral("</span></td>");
				stringBuilder22.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder23 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(22, 2, stringBuilder2);
				handler.AppendLiteral("            <td>");
				handler.AppendFormatted(scheduleColumn.BeamWidth, "F0");
				handler.AppendLiteral("×");
				handler.AppendFormatted(scheduleColumn.BeamHeight, "F0");
				handler.AppendLiteral("</td>");
				stringBuilder23.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder24 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder2);
				handler.AppendLiteral("            <td style=\"font-weight:600;\">");
				handler.AppendFormatted(scheduleColumn.MomentText);
				handler.AppendLiteral("</td>");
				stringBuilder24.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder25 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(60, 1, stringBuilder2);
				handler.AppendLiteral("            <td style=\"color:#2563eb;font-weight:700;\">");
				handler.AppendFormatted(scheduleColumn.AsText);
				handler.AppendLiteral("</td>");
				stringBuilder25.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder26 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder2);
				handler.AppendLiteral("            <td>");
				handler.AppendFormatted(value7);
				handler.AppendLiteral("</td>");
				stringBuilder26.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder27 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder2);
				handler.AppendLiteral("            <td>");
				handler.AppendFormatted(value8);
				handler.AppendLiteral("</td>");
				stringBuilder27.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder28 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder2);
				handler.AppendLiteral("            <td>");
				handler.AppendFormatted(value9);
				handler.AppendLiteral("</td>");
				stringBuilder28.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder29 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(25, 2, stringBuilder2);
				handler.AppendLiteral("            <td>");
				handler.AppendFormatted(scheduleColumn.AlphaM, "F3");
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(scheduleColumn.Mu, "F2");
				handler.AppendLiteral("%</td>");
				stringBuilder29.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder30 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder2);
				handler.AppendLiteral("            <td>");
				handler.AppendFormatted(value6);
				handler.AppendLiteral("</td>");
				stringBuilder30.AppendLine(ref handler);
				stringBuilder.AppendLine("          </tr>");
			}
		}
		stringBuilder.AppendLine("        </tbody>");
		stringBuilder.AppendLine("      </table>");
		stringBuilder.AppendLine("    </div>");
		stringBuilder.AppendLine("    <div class=\"section\">");
		stringBuilder.AppendLine("      <h3 class=\"section-title\">4. Thuyết minh chi tiết từng bước tính toán</h3>");
		object obj;
		if (viewModel == null)
		{
			obj = null;
		}
		else
		{
			obj = viewModel.CalculationReport;
			if (obj != null)
			{
				goto IL_1197;
			}
		}
		obj = "Chưa có nội dung thuyết minh chi tiết.";
		goto IL_1197;
		IL_1197:
		string value10 = WebUtility.HtmlEncode((string?)obj);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder31 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("      <pre class=\"calc-code\">");
		handler.AppendFormatted(value10);
		handler.AppendLiteral("</pre>");
		stringBuilder31.AppendLine(ref handler);
		stringBuilder.AppendLine("    </div>");
		stringBuilder.AppendLine("  </div>");
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		return stringBuilder.ToString();
	}

	private void Redraw()
	{
		if (nRyj4SecaTF == "report")
		{
			return;
		}
		using DrawingContext drawingContext_ = Nksj4yrvggJ.Visual.RenderOpen();
		SZuj4Rs7qs9(drawingContext_);
		if (!(nRyj4SecaTF == "model"))
		{
			if (nRyj4SecaTF == "moment")
			{
				iEbj4B6LhwE(drawingContext_);
			}
			else if (!(nRyj4SecaTF == "shear"))
			{
				if (nRyj4SecaTF == "axial")
				{
					Y7fj4w1kjYj(drawingContext_);
				}
				else if (nRyj4SecaTF == "deflection")
				{
					XHij4Qkn5Bd(drawingContext_);
				}
			}
			else
			{
				cTyj4hnKU9P(drawingContext_);
			}
		}
		else
		{
			qsZj4DaiGqN(drawingContext_);
		}
		WM7j4vi8CYN(drawingContext_);
		QFxj4JPjO1L(drawingContext_);
	}

	private void SZuj4Rs7qs9(DrawingContext drawingContext_0, double? nullable_0 = null, double? nullable_1 = null)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		double num = nullable_0 ?? ((FrameworkElement)viewportBox).ActualWidth;
		double num2 = nullable_1 ?? ((FrameworkElement)viewportBox).ActualHeight;
		if (num >= 10.0 && num2 >= 10.0)
		{
			Color color = ((!Jlnj4K2uU0C) ? Color.FromArgb(12, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(28, 0, 0, 0));
			Color color2 = ((!Jlnj4K2uU0C) ? Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(85, 0, 0, 0));
			Pen pen = new Pen(new SolidColorBrush(color), 1.0);
			((Freezable)pen).Freeze();
			Pen pen2 = new Pen(new SolidColorBrush(color2), 1.2);
			((Freezable)pen2).Freeze();
			Point val = LhEjEoiGvHq(0.0, 0.0);
			if (!(val.Y < 0.0) && val.Y <= num2)
			{
				drawingContext_0.DrawLine(pen2, new Point(0.0, val.Y), new Point(num, val.Y));
			}
			if (!(val.X < 0.0) && val.X <= num)
			{
				drawingContext_0.DrawLine(pen2, new Point(val.X, 0.0), new Point(val.X, num2));
			}
			double num3;
			if (fJ0j4835aD7 <= 60.0)
			{
				num3 = ((fJ0j4835aD7 <= 25.0) ? 2.0 : 1.0);
			}
			else
			{
				num3 = 0.5;
			}
			Point val2 = joejEkD78fZ(new Point(0.0, 0.0));
			Point val3 = joejEkD78fZ(new Point(num, num2));
			double num4 = Math.Floor(val2.X / num3) * num3;
			double num5 = Math.Ceiling(val3.X / num3) * num3;
			double num6 = Math.Floor(val3.Y / num3) * num3;
			double num7 = Math.Ceiling(val2.Y / num3) * num3;
			Point val4;
			for (double num8 = num4; num8 <= num5; num8 += num3)
			{
				val4 = LhEjEoiGvHq(num8, 0.0);
				double x = val4.X;
				drawingContext_0.DrawLine(pen, new Point(x, 0.0), new Point(x, num2));
			}
			for (double num9 = num6; num9 <= num7; num9 += num3)
			{
				val4 = LhEjEoiGvHq(0.0, num9);
				double y = val4.Y;
				drawingContext_0.DrawLine(pen, new Point(0.0, y), new Point(num, y));
			}
		}
	}

	private void QFxj4JPjO1L(DrawingContext drawingContext_0)
	{
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (NMXj4WuQAga == "draw" && JfPj4O18lSx != null)
		{
			Point val = LhEjEoiGvHq(JfPj4O18lSx.X, JfPj4O18lSx.Y);
			Point point = LhEjEoiGvHq(kl1j4qpeSfr.X, kl1j4qpeSfr.Y);
			Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 2.0);
			pen.DashStyle = new DashStyle(new double[2] { 4.0, 3.0 }, 0.0);
			Pen pen2 = pen;
			((Freezable)pen2).Freeze();
			drawingContext_0.DrawLine(pen2, val, point);
			drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(59, 130, 246)), null, val, 5.0, 5.0);
			double double_ = (val.X + point.X) / 2.0;
			double num = (val.Y + point.Y) / 2.0;
			double value = Math.Sqrt(Math.Pow(kl1j4qpeSfr.X - JfPj4O18lSx.X, 2.0) + Math.Pow(kl1j4qpeSfr.Y - JfPj4O18lSx.Y, 2.0));
			YFXj46LaIMi(drawingContext_0, double_, num - 14.0, $"{value:F2}m", Color.FromRgb(56, 189, 248), Color.FromRgb(10, 15, 26));
		}
		if (sT7j4ghG5UG != null)
		{
			Point center = LhEjEoiGvHq(sT7j4ghG5UG.X, sT7j4ghG5UG.Y);
			Color color;
			if (NMXj4WuQAga == "support")
			{
				color = Color.FromRgb(245, 158, 11);
			}
			else
			{
				color = ((!(NMXj4WuQAga == "delete")) ? Color.FromRgb(16, 185, 129) : Color.FromRgb(244, 63, 94));
			}
			Pen pen3 = new Pen(new SolidColorBrush(color), 2.2);
			((Freezable)pen3).Freeze();
			drawingContext_0.DrawEllipse(null, pen3, center, 11.0, 11.0);
		}
		if (J2Fj4aCaDhn == null)
		{
			return;
		}
		Dictionary<int, FrameNode> dictionary = ViewModel?.FrameNodes?.ToDictionary((FrameNode n) => n.Id);
		if (dictionary == null || !dictionary.ContainsKey(J2Fj4aCaDhn.NodeIId) || !dictionary.ContainsKey(J2Fj4aCaDhn.NodeJId))
		{
			return;
		}
		Point point2 = LhEjEoiGvHq(dictionary[J2Fj4aCaDhn.NodeIId].X, dictionary[J2Fj4aCaDhn.NodeIId].Y);
		Point point3 = LhEjEoiGvHq(dictionary[J2Fj4aCaDhn.NodeJId].X, dictionary[J2Fj4aCaDhn.NodeJId].Y);
		if (!(NMXj4WuQAga == "load"))
		{
			if (!(NMXj4WuQAga == "delete"))
			{
				if (NMXj4WuQAga == "select")
				{
					Pen pen4 = new Pen(new SolidColorBrush(Color.FromArgb(90, 56, 189, 248)), 8.0)
					{
						StartLineCap = PenLineCap.Round,
						EndLineCap = PenLineCap.Round
					};
					((Freezable)pen4).Freeze();
					drawingContext_0.DrawLine(pen4, point2, point3);
				}
			}
			else
			{
				Pen pen5 = new Pen(new SolidColorBrush(Color.FromArgb(180, 244, 63, 94)), 7.0)
				{
					StartLineCap = PenLineCap.Round,
					EndLineCap = PenLineCap.Round
				};
				((Freezable)pen5).Freeze();
				drawingContext_0.DrawLine(pen5, point2, point3);
			}
		}
		else
		{
			Pen pen6 = new Pen(new SolidColorBrush(Color.FromArgb(160, 16, 185, 129)), 11.0)
			{
				StartLineCap = PenLineCap.Round,
				EndLineCap = PenLineCap.Round
			};
			((Freezable)pen6).Freeze();
			drawingContext_0.DrawLine(pen6, point2, point3);
		}
	}

	private void qsZj4DaiGqN(DrawingContext drawingContext_0)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		ObservableCollection<FrameNode> observableCollection = ViewModel?.FrameNodes;
		ObservableCollection<FrameElement2D> observableCollection2 = ViewModel?.FrameElements;
		if (observableCollection == null || observableCollection2 == null)
		{
			return;
		}
		Dictionary<int, FrameNode> dictionary = observableCollection.ToDictionary((FrameNode n) => n.Id);
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(59, 130, 246)), 5.5)
		{
			StartLineCap = PenLineCap.Round,
			EndLineCap = PenLineCap.Round
		};
		((Freezable)pen).Freeze();
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(16, 185, 129)), 1.5);
		((Freezable)pen2).Freeze();
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.8);
		((Freezable)pen3).Freeze();
		foreach (FrameElement2D item in observableCollection2)
		{
			if (!dictionary.ContainsKey(item.NodeIId) || !dictionary.ContainsKey(item.NodeJId))
			{
				continue;
			}
			FrameNode frameNode = dictionary[item.NodeIId];
			FrameNode frameNode2 = dictionary[item.NodeJId];
			Point point = LhEjEoiGvHq(frameNode.X, frameNode.Y);
			Point point2 = LhEjEoiGvHq(frameNode2.X, frameNode2.Y);
			drawingContext_0.DrawLine(pen, point, point2);
			double num = (point.X + point2.X) / 2.0;
			double num2 = (point.Y + point2.Y) / 2.0;
			double num3 = Math.Sqrt(Math.Pow(frameNode2.X - frameNode.X, 2.0) + Math.Pow(frameNode2.Y - frameNode.Y, 2.0));
			YFXj46LaIMi(drawingContext_0, num, num2 + 16.0, $"#{item.Id}: L={num3:F1}m ({item.Width * 1000.0:F0}x{item.Height * 1000.0:F0})", Color.FromRgb(148, 163, 184), Color.FromRgb(15, 23, 42));
			if (!(item.Q <= 0.0))
			{
				double num4 = Math.Max(3, (int)(num3 * 3.0));
				for (int num5 = 1; (double)num5 < num4; num5++)
				{
					double num6 = (double)num5 / num4;
					Point val = new Point(point.X + num6 * (point2.X - point.X), point.Y + num6 * (point2.Y - point.Y));
					Point point3 = new Point(val.X, val.Y - 26.0);
					drawingContext_0.DrawLine(pen2, point3, val);
					drawingContext_0.DrawLine(pen2, val, new Point(val.X - 3.0, val.Y - 5.0));
					drawingContext_0.DrawLine(pen2, val, new Point(val.X + 3.0, val.Y - 5.0));
				}
				DrawText(drawingContext_0, $"q = {item.Q:F1} kN/m", num, num2 - 38.0, 10.5, Color.FromRgb(16, 185, 129), TextAlignment.Center);
			}
			if (item.PointLoadP.HasValue && item.PointLoadPos.HasValue && item.PointLoadP.Value > 0.0)
			{
				double num7 = item.PointLoadPos.Value / num3;
				Point val2 = new Point(point.X + num7 * (point2.X - point.X), point.Y + num7 * (point2.Y - point.Y));
				Point point4 = new Point(val2.X, val2.Y - 45.0);
				drawingContext_0.DrawLine(pen3, point4, val2);
				drawingContext_0.DrawLine(pen3, val2, new Point(val2.X - 4.0, val2.Y - 7.0));
				drawingContext_0.DrawLine(pen3, val2, new Point(val2.X + 4.0, val2.Y - 7.0));
				DrawText(drawingContext_0, $"P = {item.PointLoadP.Value:F1} kN", val2.X, val2.Y - 58.0, 11.0, Color.FromRgb(245, 158, 11), TextAlignment.Center, isBold: true);
			}
		}
	}

	private void DBbj4b5y3eD(DrawingContext drawingContext_0, double double_3, double double_4, FrameSupportType frameSupportType_0)
	{
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (frameSupportType_0 == FrameSupportType.Free)
		{
			return;
		}
		Color color = (Jlnj4K2uU0C ? Color.FromRgb(30, 41, 59) : Color.FromRgb(226, 232, 240));
		Color color2 = ((!Jlnj4K2uU0C) ? Color.FromRgb(22, 24, 34) : Color.FromRgb(241, 245, 249));
		Pen pen = new Pen(new SolidColorBrush(color), 1.8);
		((Freezable)pen).Freeze();
		SolidColorBrush solidColorBrush = new SolidColorBrush(color2);
		((Freezable)solidColorBrush).Freeze();
		switch (frameSupportType_0)
		{
		case FrameSupportType.RollerX:
		{
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(new Point(double_3 - 3.0, double_4), isFilled: true, isClosed: true);
				streamGeometryContext2.LineTo(new Point(double_3 - 15.0, double_4 - 8.0), isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(new Point(double_3 - 15.0, double_4 + 8.0), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry2).Freeze();
			drawingContext_0.DrawGeometry(solidColorBrush, pen, streamGeometry2);
			drawingContext_0.DrawEllipse(null, pen, new Point(double_3 - 18.0, double_4 - 4.5), 2.2, 2.2);
			drawingContext_0.DrawEllipse(null, pen, new Point(double_3 - 18.0, double_4 + 4.5), 2.2, 2.2);
			drawingContext_0.DrawLine(pen, new Point(double_3 - 21.0, double_4 - 10.0), new Point(double_3 - 21.0, double_4 + 10.0));
			break;
		}
		case FrameSupportType.Fixed:
		{
			drawingContext_0.DrawLine(pen, new Point(double_3 - 14.0, double_4 + 2.0), new Point(double_3 + 14.0, double_4 + 2.0));
			for (int j = -12; j <= 12; j += 4)
			{
				drawingContext_0.DrawLine(pen, new Point(double_3 + (double)j, double_4 + 2.0), new Point(double_3 + (double)j - 4.0, double_4 + 8.0));
			}
			break;
		}
		case FrameSupportType.RollerY:
		{
			StreamGeometry streamGeometry3 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
			{
				streamGeometryContext3.BeginFigure(new Point(double_3, double_4 + 3.0), isFilled: true, isClosed: true);
				streamGeometryContext3.LineTo(new Point(double_3 - 8.0, double_4 + 15.0), isStroked: true, isSmoothJoin: false);
				streamGeometryContext3.LineTo(new Point(double_3 + 8.0, double_4 + 15.0), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry3).Freeze();
			drawingContext_0.DrawGeometry(solidColorBrush, pen, streamGeometry3);
			drawingContext_0.DrawEllipse(null, pen, new Point(double_3 - 4.5, double_4 + 18.0), 2.2, 2.2);
			drawingContext_0.DrawEllipse(null, pen, new Point(double_3 + 4.5, double_4 + 18.0), 2.2, 2.2);
			drawingContext_0.DrawLine(pen, new Point(double_3 - 12.0, double_4 + 21.0), new Point(double_3 + 12.0, double_4 + 21.0));
			for (int k = -10; k <= 10; k += 5)
			{
				drawingContext_0.DrawLine(pen, new Point(double_3 + (double)k, double_4 + 21.0), new Point(double_3 + (double)k - 3.0, double_4 + 26.0));
			}
			break;
		}
		case FrameSupportType.Pin:
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(new Point(double_3, double_4 + 3.0), isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(new Point(double_3 - 8.0, double_4 + 18.0), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(new Point(double_3 + 8.0, double_4 + 18.0), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(solidColorBrush, pen, streamGeometry);
			drawingContext_0.DrawLine(pen, new Point(double_3 - 12.0, double_4 + 18.0), new Point(double_3 + 12.0, double_4 + 18.0));
			for (int i = -10; i <= 10; i += 5)
			{
				drawingContext_0.DrawLine(pen, new Point(double_3 + (double)i, double_4 + 18.0), new Point(double_3 + (double)i - 3.0, double_4 + 23.0));
			}
			break;
		}
		}
	}

	private void WM7j4vi8CYN(DrawingContext drawingContext_0)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		ObservableCollection<FrameNode> observableCollection = ViewModel?.FrameNodes;
		if (observableCollection == null || observableCollection.Count == 0)
		{
			return;
		}
		Color color = ((!Jlnj4K2uU0C) ? Color.FromRgb(56, 189, 248) : Color.FromRgb(2, 132, 199));
		Color color2 = (Jlnj4K2uU0C ? Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromRgb(15, 23, 42));
		SolidColorBrush solidColorBrush = new SolidColorBrush(color);
		((Freezable)solidColorBrush).Freeze();
		Pen pen = new Pen(new SolidColorBrush(color2), 1.8);
		((Freezable)pen).Freeze();
		foreach (FrameNode item in observableCollection)
		{
			Point center = LhEjEoiGvHq(item.X, item.Y);
			DBbj4b5y3eD(drawingContext_0, center.X, center.Y, item.SupportType);
			drawingContext_0.DrawEllipse(solidColorBrush, pen, center, 4.5, 4.5);
			string value = "";
			switch (item.SupportType)
			{
			case FrameSupportType.RollerX:
				value = " [Lăn đứng]";
				break;
			case FrameSupportType.Fixed:
				value = " [Ngàm]";
				break;
			case FrameSupportType.Pin:
				value = " [Khớp]";
				break;
			case FrameSupportType.RollerY:
				value = " [Lăn]";
				break;
			}
			Color color3 = ((!Jlnj4K2uU0C) ? Color.FromRgb(148, 163, 184) : Color.FromRgb(51, 65, 85));
			DrawText(drawingContext_0, $"{item.Id}{value}", center.X + 7.0, center.Y - 14.0, 10.0, color3, TextAlignment.Left, isBold: true);
		}
	}

	private void iEbj4B6LhwE(DrawingContext drawingContext_0)
	{
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		FrameAnalysisResult frameAnalysisResult = ViewModel?.FrameResult;
		if (frameAnalysisResult?.MemberDiagrams == null || frameAnalysisResult.MemberDiagrams.Count == 0)
		{
			return;
		}
		double num = Math.Max(Math.Max(Math.Abs(frameAnalysisResult.M_Max), Math.Abs(frameAnalysisResult.M_Min)), 1.0);
		double num2 = 40.0 / num;
		Color color = ((!Jlnj4K2uU0C) ? Color.FromRgb(244, 63, 94) : Color.FromRgb(225, 29, 72));
		Color color2 = (Jlnj4K2uU0C ? Color.FromRgb(5, 150, 105) : Color.FromRgb(16, 185, 129));
		Color color3 = (Jlnj4K2uU0C ? Color.FromArgb(140, 100, 116, 139) : Color.FromArgb(80, 71, 85, 105));
		Pen pen = new Pen(new SolidColorBrush(color), 2.2);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(45, color.R, color.G, color.B)), 1.0);
		Pen pen3 = new Pen(new SolidColorBrush(color2), 2.2);
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromArgb(45, color2.R, color2.G, color2.B)), 1.0);
		Pen pen5 = new Pen(new SolidColorBrush(color3), 1.5);
		((Freezable)pen).Freeze();
		((Freezable)pen2).Freeze();
		((Freezable)pen3).Freeze();
		((Freezable)pen4).Freeze();
		((Freezable)pen5).Freeze();
		foreach (FrameMemberDiagram memberDiagram in frameAnalysisResult.MemberDiagrams)
		{
			Point val = LhEjEoiGvHq(memberDiagram.Xi, memberDiagram.Yi);
			Point val2 = LhEjEoiGvHq(memberDiagram.Xj, memberDiagram.Yj);
			drawingContext_0.DrawLine(pen5, val, val2);
			double num3 = val2.X - val.X;
			double num4 = val2.Y - val.Y;
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 >= 0.0001)
			{
				double num6 = (0.0 - num4) / num5;
				double num7 = num3 / num5;
				double num8;
				for (num8 = Math.Atan2(num4, num3) * 180.0 / Math.PI - 90.0; num8 > 90.0; num8 -= 180.0)
				{
				}
				for (; num8 < -90.0; num8 += 180.0)
				{
				}
				for (int i = 0; i < memberDiagram.Xs.Count; i += 2)
				{
					double num9 = memberDiagram.Xs[i] / memberDiagram.L;
					Point point = new Point(val.X + num9 * num3, val.Y + num9 * num4);
					double num10 = memberDiagram.Ms[i];
					double num11 = num10 * num2;
					Point point2 = new Point(point.X + num6 * num11, point.Y + num7 * num11);
					Pen pen6 = ((!(num10 >= 0.0)) ? pen2 : pen4);
					drawingContext_0.DrawLine(pen6, point, point2);
				}
				for (int j = 0; j < memberDiagram.Xs.Count - 1; j++)
				{
					double num12 = memberDiagram.Xs[j] / memberDiagram.L;
					double num13 = memberDiagram.Xs[j + 1] / memberDiagram.L;
					Point val3 = new Point(val.X + num12 * num3, val.Y + num12 * num4);
					Point val4 = new Point(val.X + num13 * num3, val.Y + num13 * num4);
					double num14 = memberDiagram.Ms[j];
					double num15 = memberDiagram.Ms[j + 1];
					Point point3 = new Point(val3.X + num6 * (num14 * num2), val3.Y + num7 * (num14 * num2));
					Point point4 = new Point(val4.X + num6 * (num15 * num2), val4.Y + num7 * (num15 * num2));
					Pen pen7 = ((num14 + num15 >= 0.0) ? pen3 : pen);
					drawingContext_0.DrawLine(pen7, point3, point4);
				}
				bcij4GYlX71(drawingContext_0, val, num6, num7, memberDiagram.M_Left, num2, num8, bool_4: true);
				bcij4GYlX71(drawingContext_0, val2, num6, num7, memberDiagram.M_Right, num2, num8, bool_4: true);
				double num16 = memberDiagram.M_MidX / memberDiagram.L;
				Point point_ = new Point(val.X + num16 * num3, val.Y + num16 * num4);
				bcij4GYlX71(drawingContext_0, point_, num6, num7, memberDiagram.M_MidMax, num2, num8);
			}
		}
	}

	private void bcij4GYlX71(DrawingContext drawingContext_0, Point point_2, double double_3, double double_4, double double_5, double double_6, double double_7, bool bool_4 = false)
	{
		if (Math.Abs(double_5) >= 0.05)
		{
			double num = double_5 * double_6;
			double num2 = point_2.X + double_3 * num;
			double num3 = point_2.Y + double_4 * num;
			double num4 = ((double_5 >= 0.0) ? 1.0 : (-1.0));
			double double_8 = num2 + double_3 * (num4 * 18.0);
			double double_9 = num3 + double_4 * (num4 * 18.0);
			string string_ = ((double_5 <= 0.0) ? $"{double_5:F1}" : $"+{double_5:F1}");
			Color color_ = ((double_5 >= 0.0) ? Color.FromRgb(52, 211, 153) : Color.FromRgb(251, 113, 133));
			Color color_2 = ((double_5 >= 0.0) ? Color.FromRgb(12, 38, 28) : Color.FromRgb(38, 14, 22));
			YFXj46LaIMi(drawingContext_0, double_8, double_9, string_, color_, color_2, double_7);
		}
		else if (bool_4)
		{
			double double_10 = point_2.X - double_3 * 16.0;
			double double_11 = point_2.Y - double_4 * 16.0;
			YFXj46LaIMi(drawingContext_0, double_10, double_11, "0.0", Color.FromRgb(148, 163, 184), Color.FromRgb(30, 41, 59), double_7);
		}
	}

	private void cTyj4hnKU9P(DrawingContext drawingContext_0)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		FrameAnalysisResult frameAnalysisResult = ViewModel?.FrameResult;
		if (frameAnalysisResult?.MemberDiagrams == null || frameAnalysisResult.MemberDiagrams.Count == 0)
		{
			return;
		}
		double num = Math.Max(frameAnalysisResult.V_Max, 1.0);
		double num2 = 35.0 / num;
		Color color = (Jlnj4K2uU0C ? Color.FromRgb(2, 132, 199) : Color.FromRgb(56, 189, 248));
		Color color2 = ((!Jlnj4K2uU0C) ? Color.FromRgb(251, 146, 60) : Color.FromRgb(217, 119, 6));
		Color color3 = (Jlnj4K2uU0C ? Color.FromArgb(140, 100, 116, 139) : Color.FromArgb(80, 71, 85, 105));
		Pen pen = new Pen(new SolidColorBrush(color), 2.2);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(45, color.R, color.G, color.B)), 1.0);
		Pen pen3 = new Pen(new SolidColorBrush(color2), 2.2);
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromArgb(45, color2.R, color2.G, color2.B)), 1.0);
		Pen pen5 = new Pen(new SolidColorBrush(color3), 1.5);
		((Freezable)pen).Freeze();
		((Freezable)pen2).Freeze();
		((Freezable)pen3).Freeze();
		((Freezable)pen4).Freeze();
		((Freezable)pen5).Freeze();
		foreach (FrameMemberDiagram memberDiagram in frameAnalysisResult.MemberDiagrams)
		{
			Point point = LhEjEoiGvHq(memberDiagram.Xi, memberDiagram.Yi);
			Point point2 = LhEjEoiGvHq(memberDiagram.Xj, memberDiagram.Yj);
			drawingContext_0.DrawLine(pen5, point, point2);
			double num3 = point2.X - point.X;
			double num4 = point2.Y - point.Y;
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 >= 0.0001)
			{
				double num6 = (0.0 - num4) / num5;
				double num7 = num3 / num5;
				double num8;
				for (num8 = Math.Atan2(num4, num3) * 180.0 / Math.PI - 90.0; num8 > 90.0; num8 -= 180.0)
				{
				}
				for (; num8 < -90.0; num8 += 180.0)
				{
				}
				for (int i = 0; i < memberDiagram.Xs.Count; i += 2)
				{
					double num9 = memberDiagram.Xs[i] / memberDiagram.L;
					Point point3 = new Point(point.X + num9 * num3, point.Y + num9 * num4);
					double num10 = memberDiagram.Vs[i];
					Point point4 = new Point(point3.X + num6 * (num10 * num2), point3.Y + num7 * (num10 * num2));
					Pen pen6 = ((!(num10 < 0.0)) ? pen2 : pen4);
					drawingContext_0.DrawLine(pen6, point3, point4);
				}
				for (int j = 0; j < memberDiagram.Xs.Count - 1; j++)
				{
					double num11 = memberDiagram.Xs[j] / memberDiagram.L;
					double num12 = memberDiagram.Xs[j + 1] / memberDiagram.L;
					Point val = new Point(point.X + num11 * num3, point.Y + num11 * num4);
					Point val2 = new Point(point.X + num12 * num3, point.Y + num12 * num4);
					double num13 = memberDiagram.Vs[j];
					double num14 = memberDiagram.Vs[j + 1];
					Point point5 = new Point(val.X + num6 * (num13 * num2), val.Y + num7 * (num13 * num2));
					Point point6 = new Point(val2.X + num6 * (num14 * num2), val2.Y + num7 * (num14 * num2));
					Pen pen7 = ((num13 + num14 < 0.0) ? pen3 : pen);
					drawingContext_0.DrawLine(pen7, point5, point6);
				}
				if (!(Math.Abs(memberDiagram.V_Left) <= 0.05))
				{
					double num15 = ((memberDiagram.V_Left >= 0.0) ? 1.0 : (-1.0));
					double num16 = point.X + num6 * (memberDiagram.V_Left * num2);
					double num17 = point.Y + num7 * (memberDiagram.V_Left * num2);
					double double_ = num16 + num6 * (num15 * 18.0);
					double double_2 = num17 + num7 * (num15 * 18.0);
					string string_ = ((!(memberDiagram.V_Left <= 0.0)) ? $"+{memberDiagram.V_Left:F1}" : $"{memberDiagram.V_Left:F1}");
					YFXj46LaIMi(drawingContext_0, double_, double_2, string_, Color.FromRgb(56, 189, 248), Color.FromRgb(12, 35, 56), num8);
				}
				if (Math.Abs(memberDiagram.V_Right) > 0.05)
				{
					double num18 = ((!(memberDiagram.V_Right >= 0.0)) ? (-1.0) : 1.0);
					double num19 = point2.X + num6 * (memberDiagram.V_Right * num2);
					double num20 = point2.Y + num7 * (memberDiagram.V_Right * num2);
					double double_3 = num19 + num6 * (num18 * 18.0);
					double double_4 = num20 + num7 * (num18 * 18.0);
					string string_2 = ((memberDiagram.V_Right <= 0.0) ? $"{memberDiagram.V_Right:F1}" : $"+{memberDiagram.V_Right:F1}");
					YFXj46LaIMi(drawingContext_0, double_3, double_4, string_2, Color.FromRgb(251, 146, 60), Color.FromRgb(46, 21, 16), num8);
				}
			}
		}
	}

	private void Y7fj4w1kjYj(DrawingContext drawingContext_0)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		FrameAnalysisResult frameAnalysisResult = ViewModel?.FrameResult;
		if (frameAnalysisResult?.MemberDiagrams == null || frameAnalysisResult.MemberDiagrams.Count == 0)
		{
			return;
		}
		double num = Math.Max(Math.Max(Math.Abs(frameAnalysisResult.N_Max), Math.Abs(frameAnalysisResult.N_Min)), 1.0);
		double num2 = 35.0 / num;
		Color color = (Jlnj4K2uU0C ? Color.FromRgb(147, 51, 234) : Color.FromRgb(168, 85, 247));
		Color color2 = (Jlnj4K2uU0C ? Color.FromRgb(234, 88, 12) : Color.FromRgb(249, 115, 22));
		Color color3 = (Jlnj4K2uU0C ? Color.FromArgb(140, 100, 116, 139) : Color.FromArgb(80, 71, 85, 105));
		Pen pen = new Pen(new SolidColorBrush(color), 2.2);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(45, color.R, color.G, color.B)), 1.0);
		Pen pen3 = new Pen(new SolidColorBrush(color2), 2.2);
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromArgb(45, color2.R, color2.G, color2.B)), 1.0);
		Pen pen5 = new Pen(new SolidColorBrush(color3), 1.5);
		((Freezable)pen).Freeze();
		((Freezable)pen2).Freeze();
		((Freezable)pen3).Freeze();
		((Freezable)pen4).Freeze();
		((Freezable)pen5).Freeze();
		foreach (FrameMemberDiagram memberDiagram in frameAnalysisResult.MemberDiagrams)
		{
			Point point = LhEjEoiGvHq(memberDiagram.Xi, memberDiagram.Yi);
			Point point2 = LhEjEoiGvHq(memberDiagram.Xj, memberDiagram.Yj);
			drawingContext_0.DrawLine(pen5, point, point2);
			double num3 = point2.X - point.X;
			double num4 = point2.Y - point.Y;
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 >= 0.0001)
			{
				double num6 = (0.0 - num4) / num5;
				double num7 = num3 / num5;
				double num8;
				for (num8 = Math.Atan2(num4, num3) * 180.0 / Math.PI - 90.0; num8 > 90.0; num8 -= 180.0)
				{
				}
				for (; num8 < -90.0; num8 += 180.0)
				{
				}
				for (int i = 0; i < memberDiagram.Xs.Count; i += 2)
				{
					double num9 = memberDiagram.Xs[i] / memberDiagram.L;
					Point point3 = new Point(point.X + num9 * num3, point.Y + num9 * num4);
					double num10 = memberDiagram.Ns[i];
					Point point4 = new Point(point3.X + num6 * (num10 * num2), point3.Y + num7 * (num10 * num2));
					Pen pen6 = ((num10 < 0.0) ? pen4 : pen2);
					drawingContext_0.DrawLine(pen6, point3, point4);
				}
				for (int j = 0; j < memberDiagram.Xs.Count - 1; j++)
				{
					double num11 = memberDiagram.Xs[j] / memberDiagram.L;
					double num12 = memberDiagram.Xs[j + 1] / memberDiagram.L;
					Point val = new Point(point.X + num11 * num3, point.Y + num11 * num4);
					Point val2 = new Point(point.X + num12 * num3, point.Y + num12 * num4);
					double num13 = memberDiagram.Ns[j];
					double num14 = memberDiagram.Ns[j + 1];
					Point point5 = new Point(val.X + num6 * (num13 * num2), val.Y + num7 * (num13 * num2));
					Point point6 = new Point(val2.X + num6 * (num14 * num2), val2.Y + num7 * (num14 * num2));
					Pen pen7 = ((!(num13 + num14 < 0.0)) ? pen : pen3);
					drawingContext_0.DrawLine(pen7, point5, point6);
				}
				double num15 = (memberDiagram.N_Left + memberDiagram.N_Right) / 2.0;
				if (Math.Abs(num15) > 0.05)
				{
					string string_ = ((!(num15 <= 0.0)) ? $"Kéo +{num15:F1} kN" : $"Nén {num15:F1} kN");
					Color color_ = ((num15 <= 0.0) ? Color.FromRgb(251, 146, 60) : Color.FromRgb(192, 132, 252));
					Color color_2 = ((num15 <= 0.0) ? Color.FromRgb(46, 21, 16) : Color.FromRgb(36, 17, 56));
					double num16 = ((num15 >= 0.0) ? 1.0 : (-1.0));
					double num17 = (point.X + point2.X) / 2.0 + num6 * (num15 * num2);
					double num18 = (point.Y + point2.Y) / 2.0 + num7 * (num15 * num2);
					double double_ = num17 + num6 * (num16 * 36.0);
					double double_2 = num18 + num7 * (num16 * 36.0);
					YFXj46LaIMi(drawingContext_0, double_, double_2, string_, color_, color_2, num8);
				}
			}
		}
	}

	private void XHij4Qkn5Bd(DrawingContext drawingContext_0)
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		FrameAnalysisResult frameAnalysisResult = ViewModel?.FrameResult;
		if (frameAnalysisResult?.MemberDiagrams == null || frameAnalysisResult.MemberDiagrams.Count == 0)
		{
			return;
		}
		double num = Math.Max(frameAnalysisResult.U_Max, 0.5);
		double num2 = 25.0 / num;
		Color color = ((!Jlnj4K2uU0C) ? Color.FromArgb(50, 71, 85, 105) : Color.FromArgb(120, 100, 116, 139));
		Color color2 = ((!Jlnj4K2uU0C) ? Color.FromRgb(56, 189, 248) : Color.FromRgb(2, 132, 199));
		Pen pen = new Pen(new SolidColorBrush(color), 1.5);
		pen.DashStyle = new DashStyle(new double[2] { 3.0, 3.0 }, 0.0);
		Pen pen2 = pen;
		Pen pen3 = new Pen(new SolidColorBrush(color2), 3.0);
		((Freezable)pen2).Freeze();
		((Freezable)pen3).Freeze();
		foreach (FrameMemberDiagram memberDiagram in frameAnalysisResult.MemberDiagrams)
		{
			Point point = LhEjEoiGvHq(memberDiagram.Xi, memberDiagram.Yi);
			Point point2 = LhEjEoiGvHq(memberDiagram.Xj, memberDiagram.Yj);
			drawingContext_0.DrawLine(pen2, point, point2);
			double num3 = point2.X - point.X;
			double num4 = point2.Y - point.Y;
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			double num6 = ((num5 <= 0.0001) ? 0.0 : ((0.0 - num4) / num5));
			double num7 = ((num5 <= 0.0001) ? 1.0 : (num3 / num5));
			double num8;
			for (num8 = Math.Atan2(num4, num3) * 180.0 / Math.PI - 90.0; num8 > 90.0; num8 -= 180.0)
			{
			}
			for (; num8 < -90.0; num8 += 180.0)
			{
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				for (int i = 0; i < memberDiagram.Xs.Count; i++)
				{
					double num9 = memberDiagram.Xs[i] / memberDiagram.L;
					double num10 = memberDiagram.Xi + num9 * (memberDiagram.Xj - memberDiagram.Xi);
					double num11 = memberDiagram.Yi + num9 * (memberDiagram.Yj - memberDiagram.Yi);
					double num12 = ((i >= memberDiagram.DeflX_global.Count) ? 0.0 : (memberDiagram.DeflX_global[i] * num2 / fJ0j4835aD7));
					double num13 = ((i >= memberDiagram.DeflY_global.Count) ? 0.0 : (memberDiagram.DeflY_global[i] * num2 / fJ0j4835aD7));
					Point val = LhEjEoiGvHq(num10 + num12, num11 + num13);
					if (i == 0)
					{
						streamGeometryContext.BeginFigure(val, isFilled: false, isClosed: false);
					}
					else
					{
						streamGeometryContext.LineTo(val, isStroked: true, isSmoothJoin: false);
					}
				}
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(null, pen3, streamGeometry);
			if (Math.Abs(memberDiagram.U_MaxSpan) > 0.01)
			{
				double num14 = memberDiagram.U_MaxX / memberDiagram.L;
				double num15 = memberDiagram.Xi + num14 * (memberDiagram.Xj - memberDiagram.Xi);
				double num16 = memberDiagram.Yi + num14 * (memberDiagram.Yj - memberDiagram.Yi);
				int val2 = (int)Math.Round(num14 * (double)(memberDiagram.Xs.Count - 1));
				val2 = Math.Max(0, Math.Min(val2, memberDiagram.Xs.Count - 1));
				double num17 = ((val2 >= memberDiagram.DeflX_global.Count) ? 0.0 : (memberDiagram.DeflX_global[val2] * num2 / fJ0j4835aD7));
				double num18 = ((val2 >= memberDiagram.DeflY_global.Count) ? 0.0 : (memberDiagram.DeflY_global[val2] * num2 / fJ0j4835aD7));
				Point val3 = LhEjEoiGvHq(num15 + num17, num16 + num18);
				double num19 = ((!(num7 < 0.0)) ? 1.0 : (-1.0));
				double double_ = val3.X + num6 * (num19 * 34.0);
				double double_2 = val3.Y + num7 * (num19 * 34.0);
				YFXj46LaIMi(drawingContext_0, double_, double_2, $"u = {memberDiagram.U_MaxSpan:F2} mm", Color.FromRgb(56, 189, 248), Color.FromRgb(10, 20, 36), num8);
			}
		}
	}

	private void YFXj46LaIMi(DrawingContext drawingContext_0, double double_3, double double_4, string string_2, Color color_0, Color color_1, double double_5 = 0.0)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		Color color = ((!Jlnj4K2uU0C) ? color_0 : wwVj4MaBtNP(color_0));
		Color color2 = ((!Jlnj4K2uU0C) ? color_1 : Color.FromArgb(245, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		Color color3 = (Jlnj4K2uU0C ? color : color_0);
		FormattedText formattedText = new FormattedText(string_2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal), 10.0, new SolidColorBrush(color), VisualTreeHelper.GetDpi(this).PixelsPerDip);
		double num = formattedText.Width + 10.0;
		double num2 = 17.0;
		Rect rectangle = new Rect(double_3 - num / 2.0, double_4 - 8.5, num, num2);
		SolidColorBrush solidColorBrush = new SolidColorBrush(color3)
		{
			Opacity = (Jlnj4K2uU0C ? 0.85 : 0.45)
		};
		((Freezable)solidColorBrush).Freeze();
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(color2);
		((Freezable)solidColorBrush2).Freeze();
		bool flag = Math.Abs(double_5) > 0.01;
		if (flag)
		{
			drawingContext_0.PushTransform(new RotateTransform(double_5, double_3, double_4));
		}
		drawingContext_0.DrawRoundedRectangle(solidColorBrush2, new Pen(solidColorBrush, 1.0), rectangle, 3.0, 3.0);
		drawingContext_0.DrawText(formattedText, new Point(double_3 - formattedText.Width / 2.0, double_4 - formattedText.Height / 2.0));
		if (flag)
		{
			drawingContext_0.Pop();
		}
	}

	private void DrawText(DrawingContext dc, string text, double x, double y, double size, Color color, TextAlignment align, bool isBold = false)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush solidColorBrush = new SolidColorBrush(Jlnj4K2uU0C ? wwVj4MaBtNP(color) : color);
		((Freezable)solidColorBrush).Freeze();
		FormattedText formattedText = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, (!isBold) ? FontWeights.Normal : FontWeights.Bold, FontStretches.Normal), size, solidColorBrush, VisualTreeHelper.GetDpi(this).PixelsPerDip)
		{
			TextAlignment = align
		};
		dc.DrawText(formattedText, new Point(x, y));
	}


	[CompilerGenerated]
	private void jFfj4ra3nqn(object sender, SizeChangedEventArgs e)
	{
		ZoomFit();
	}

	[CompilerGenerated]
	private void kO2j4XPoYYk()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			Redraw();
		}));
	}

	[CompilerGenerated]
	private void lRZj40ePLu0()
	{
		Redraw();
	}

	[CompilerGenerated]
	private void UR5j425Oai7()
	{
		ZoomFit();
	}

	[CompilerGenerated]
	private void KLej4fMfuVM()
	{
		if (cboPresets != null)
		{
			((Selector)cboPresets).SelectedIndex = 0;
		}
	}

	[CompilerGenerated]
	private void gd1j4IHoNix()
	{
		ViewModel?.gm7ja5vbwVn();
	}

	internal static bool sCRLPq6uf3pdnUaGZDw6()
	{
		return lSRmtC6u2XfgJXne6iZq == null;
	}
}

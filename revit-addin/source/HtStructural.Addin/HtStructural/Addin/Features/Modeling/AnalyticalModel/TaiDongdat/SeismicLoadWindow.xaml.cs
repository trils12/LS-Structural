using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

public partial class SeismicLoadWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public double skvbPu50khS;

		public double sYlbP17COhO;

		public double dZZbP72fRel;

		public double YpXbPO0Wj8g;

		internal static _003C_003Ec__DisplayClass8_0 wXx6cKfETvvNxebCkVUd;

		internal double EvZbP8IPYNS(double t)
		{
			return 44.0 + t / skvbPu50khS * sYlbP17COhO;
		}

		internal double HlFbP5WhYvO(double v)
		{
			return 10.0 + dZZbP72fRel - v / YpXbPO0Wj8g * dZZbP72fRel;
		}

		internal static bool P8ibSjfE3kZD8PSfdq9m()
		{
			return wXx6cKfETvvNxebCkVUd == null;
		}
	}

	private SeismicLoadViewModel? EN2xmgmtTn9;

	private bool uuAxma04KOZ;

	private static object AeeWGC6i2MJlEqO4bJ6M;

	public SeismicLoadWindow()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)ThuyetMinhTab).GotFocus += (object sender, RoutedEventArgs e) =>
		{
			if (EN2xmgmtTn9 != null)
			{
				if (string.IsNullOrEmpty(EN2xmgmtTn9.ThuyetMinhHtml))
				{
					EN2xmgmtTn9.MfMxM4tIwfP();
				}
				else if (ThuyetMinhViewer.Document == null)
				{
					sutxmSjEsVX();
				}
			}
		};
		DataContextChanged += (object sender, DependencyPropertyChangedEventArgs e) =>
		{
			if (EN2xmgmtTn9 != null)
			{
				EN2xmgmtTn9.PropertyChanged -= MRjxmyXuVLg;
			}
			EN2xmgmtTn9 = e.NewValue as SeismicLoadViewModel;
			if (EN2xmgmtTn9 != null)
			{
				EN2xmgmtTn9.PropertyChanged += MRjxmyXuVLg;
			}
			uWUxm1wQncX();
			EN2xmgmtTn9?.MfMxM4tIwfP();
		};
	}

	private void MRjxmyXuVLg(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SpectrumPoints" || e.PropertyName == "T1X" || e.PropertyName == "T1Y")
		{
			goto IL_0016;
		}
		if (e.PropertyName == "SelectedRightView")
		{
			SeismicLoadViewModel? eN2xmgmtTn = EN2xmgmtTn9;
			if (eN2xmgmtTn != null && eN2xmgmtTn.IsViewSpectrum)
			{
				goto IL_0016;
			}
		}
		goto IL_0033;
		IL_0033:
		if (e.PropertyName == "ThuyetMinhHtml")
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(sutxmSjEsVX), Array.Empty<object>());
		}
		return;
		IL_0016:
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(uWUxm1wQncX), Array.Empty<object>());
		goto IL_0033;
	}

	private void sutxmSjEsVX()
	{
		try
		{
			ThuyetMinhViewer.Document = HtmlFlowDocumentBuilder.cdUxmll6w4m(EN2xmgmtTn9?.ThuyetMinhHtml);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Không hiển thị được thuyết minh: " + ex.Message, "Lỗi hiển thị báo cáo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void qy1xmWT8KOL(object sender, RoutedEventArgs e)
	{
		EN2xmgmtTn9?.MfMxM4tIwfP();
	}

	private void KY1xm8GpMlm(object sender, RoutedEventArgs e)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (EN2xmgmtTn9 != null && !string.IsNullOrWhiteSpace(EN2xmgmtTn9.ThuyetMinhHtml))
			{
				PrintDialog printDialog = new PrintDialog();
				if (printDialog.ShowDialog() == true)
				{
					FlowDocument flowDocument = HtmlFlowDocumentBuilder.cdUxmll6w4m(EN2xmgmtTn9.ThuyetMinhHtml);
					flowDocument.PageHeight = printDialog.PrintableAreaHeight;
					flowDocument.PageWidth = printDialog.PrintableAreaWidth;
					flowDocument.PagePadding = new Thickness(48.0, 40.0, 48.0, 40.0);
					flowDocument.ColumnWidth = double.PositiveInfinity;
					DocumentPaginator documentPaginator = ((IDocumentPaginatorSource)flowDocument).DocumentPaginator;
					documentPaginator.PageSize = new Size(printDialog.PrintableAreaWidth, printDialog.PrintableAreaHeight);
					printDialog.PrintDocument(documentPaginator, "Thuyet minh tai trong dong dat TCVN 9386");
				}
			}
			else
			{
				MessageBox.Show("Chưa có nội dung thuyết minh. Nhấn 'Tính toán' trước.", "In thuyết minh", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Không in được: " + ex.Message + "\nHãy dùng 'Xuất HTML' rồi in từ trình duyệt.", "In thuyết minh", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void P13xm5KKf8I(object sender, SizeChangedEventArgs e)
	{
		uWUxm1wQncX();
	}

	private Brush dJJxmu83txO(string string_0, Brush brush_0)
	{
		return (TryFindResource(string_0) as Brush) ?? brush_0;
	}

	private void uWUxm1wQncX()
	{
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals37 = new _003C_003Ec__DisplayClass8_0();
		Canvas spectrumCanvas = (Canvas)SpectrumCanvas;
		spectrumCanvas.Children.Clear();
		List<SpectrumPoint> list = EN2xmgmtTn9?.SpectrumPoints;
		double actualWidth = spectrumCanvas.ActualWidth;
		double actualHeight = spectrumCanvas.ActualHeight;
		if (list == null || list.Count < 2 || actualWidth < 40.0 || !(actualHeight >= 40.0))
		{
			return;
		}
		Brush brush = dJJxmu83txO("TextSecondaryBrush", Brushes.Gray);
		Brush brush2 = dJJxmu83txO("AccentBrush", Brushes.SteelBlue);
		Brush brush3 = dJJxmu83txO("TextPrimaryBrush", Brushes.LightGray);
		CS_0024_003C_003E8__locals37.sYlbP17COhO = actualWidth - 44.0 - 12.0;
		CS_0024_003C_003E8__locals37.dZZbP72fRel = actualHeight - 10.0 - 24.0;
		if (!(CS_0024_003C_003E8__locals37.sYlbP17COhO > 0.0) || !(CS_0024_003C_003E8__locals37.dZZbP72fRel > 0.0))
		{
			return;
		}
		CS_0024_003C_003E8__locals37.skvbPu50khS = list.Max((SpectrumPoint p) => p.T);
		CS_0024_003C_003E8__locals37.YpXbPO0Wj8g = Math.Max(list.Max((SpectrumPoint p) => p.Se), list.Max((SpectrumPoint p) => p.Sd)) * 1.1;
		if (CS_0024_003C_003E8__locals37.skvbPu50khS <= 0.0 || !(CS_0024_003C_003E8__locals37.YpXbPO0Wj8g > 0.0))
		{
			return;
		}
		for (int num = 0; num <= 4; num++)
		{
			double t = CS_0024_003C_003E8__locals37.skvbPu50khS * (double)num / 4.0;
			double v = CS_0024_003C_003E8__locals37.YpXbPO0Wj8g * (double)num / 4.0;
			spectrumCanvas.Children.Add(new Line
			{
				X1 = CS_0024_003C_003E8__locals37.EvZbP8IPYNS(t),
				Y1 = 10.0,
				X2 = CS_0024_003C_003E8__locals37.EvZbP8IPYNS(t),
				Y2 = 10.0 + CS_0024_003C_003E8__locals37.dZZbP72fRel,
				Stroke = brush,
				StrokeThickness = 0.5,
				Opacity = 0.35
			});
			spectrumCanvas.Children.Add(new Line
			{
				X1 = 44.0,
				Y1 = CS_0024_003C_003E8__locals37.HlFbP5WhYvO(v),
				X2 = 44.0 + CS_0024_003C_003E8__locals37.sYlbP17COhO,
				Y2 = CS_0024_003C_003E8__locals37.HlFbP5WhYvO(v),
				Stroke = brush,
				StrokeThickness = 0.5,
				Opacity = 0.35
			});
			AddText(spectrumCanvas, t.ToString("0.0"), CS_0024_003C_003E8__locals37.EvZbP8IPYNS(t) - 10.0, 10.0 + CS_0024_003C_003E8__locals37.dZZbP72fRel + 4.0, brush3, 10.0);
			AddText(spectrumCanvas, v.ToString("0.00"), 2.0, CS_0024_003C_003E8__locals37.HlFbP5WhYvO(v) - 7.0, brush3, 10.0);
		}
		spectrumCanvas.Children.Add(new Line
		{
			X1 = 44.0,
			Y1 = 10.0,
			X2 = 44.0,
			Y2 = 10.0 + CS_0024_003C_003E8__locals37.dZZbP72fRel,
			Stroke = brush,
			StrokeThickness = 1.0
		});
		spectrumCanvas.Children.Add(new Line
		{
			X1 = 44.0,
			Y1 = 10.0 + CS_0024_003C_003E8__locals37.dZZbP72fRel,
			X2 = 44.0 + CS_0024_003C_003E8__locals37.sYlbP17COhO,
			Y2 = 10.0 + CS_0024_003C_003E8__locals37.dZZbP72fRel,
			Stroke = brush,
			StrokeThickness = 1.0
		});
		AddText(spectrumCanvas, "T (s)", 44.0 + CS_0024_003C_003E8__locals37.sYlbP17COhO - 30.0, 10.0 + CS_0024_003C_003E8__locals37.dZZbP72fRel - 14.0, brush3, 10.0);
		Polyline polyline = new Polyline
		{
			Stroke = brush,
			StrokeThickness = 1.5,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
		};
		Polyline polyline2 = new Polyline
		{
			Stroke = brush2,
			StrokeThickness = 2.0
		};
		foreach (SpectrumPoint item in list.OrderBy((SpectrumPoint p) => p.T))
		{
			polyline.Points.Add(new Point(CS_0024_003C_003E8__locals37.EvZbP8IPYNS(item.T), CS_0024_003C_003E8__locals37.HlFbP5WhYvO(item.Se)));
			polyline2.Points.Add(new Point(CS_0024_003C_003E8__locals37.EvZbP8IPYNS(item.T), CS_0024_003C_003E8__locals37.HlFbP5WhYvO(item.Sd)));
		}
		spectrumCanvas.Children.Add(polyline);
		spectrumCanvas.Children.Add(polyline2);
		AddText(spectrumCanvas, "— Sd(T)", 52.0, 12.0, brush2, 11.0);
		AddText(spectrumCanvas, "- - Se(T)", 114.0, 12.0, brush, 11.0);
		if (EN2xmgmtTn9 != null)
		{
			v9Jxm7b6BY2(spectrumCanvas, EN2xmgmtTn9.T1X, "T₁ₓ", CS_0024_003C_003E8__locals37.skvbPu50khS, (double num2) => 44.0 + num2 / CS_0024_003C_003E8__locals37.skvbPu50khS * CS_0024_003C_003E8__locals37.sYlbP17COhO, 10.0, CS_0024_003C_003E8__locals37.dZZbP72fRel, brush2, brush3);
			v9Jxm7b6BY2(spectrumCanvas, EN2xmgmtTn9.T1Y, "T₁ᵧ", CS_0024_003C_003E8__locals37.skvbPu50khS, (double num2) => 44.0 + num2 / CS_0024_003C_003E8__locals37.skvbPu50khS * CS_0024_003C_003E8__locals37.sYlbP17COhO, 10.0, CS_0024_003C_003E8__locals37.dZZbP72fRel, brush2, brush3);
		}
	}

	private static void v9Jxm7b6BY2(Panel panel_0, double double_0, string string_0, double double_1, Func<double, double> func_0, double double_2, double double_3, Brush brush_0, Brush brush_1)
	{
		if (double_0 > 0.0 && double_0 <= double_1)
		{
			panel_0.Children.Add(new Line
			{
				X1 = func_0(double_0),
				Y1 = double_2,
				X2 = func_0(double_0),
				Y2 = double_2 + double_3,
				Stroke = brush_0,
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 2.0, 2.0 },
				Opacity = 0.8
			});
			AddText(panel_0, $"{string_0}={double_0:0.00}s", func_0(double_0) + 3.0, double_2 + 14.0, brush_1, 10.0);
		}
	}

	private static void AddText(Panel cv, string s, double x, double y, Brush brush, double size)
	{
		TextBlock element = new TextBlock
		{
			Text = s,
			Foreground = brush,
			FontSize = size
		};
		Canvas.SetLeft(element, x);
		Canvas.SetTop(element, y);
		cv.Children.Add(element);
	}


	[CompilerGenerated]
	private void CVIxmOmoTg6(object sender, RoutedEventArgs e)
	{
		if (EN2xmgmtTn9 != null)
		{
			if (string.IsNullOrEmpty(EN2xmgmtTn9.ThuyetMinhHtml))
			{
				EN2xmgmtTn9.MfMxM4tIwfP();
			}
			else if (ThuyetMinhViewer.Document == null)
			{
				sutxmSjEsVX();
			}
		}
	}

	[CompilerGenerated]
	private void qO0xmqhQJVj(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (EN2xmgmtTn9 != null)
		{
			EN2xmgmtTn9.PropertyChanged -= MRjxmyXuVLg;
		}
		EN2xmgmtTn9 = e.NewValue as SeismicLoadViewModel;
		if (EN2xmgmtTn9 != null)
		{
			EN2xmgmtTn9.PropertyChanged += MRjxmyXuVLg;
		}
		uWUxm1wQncX();
		EN2xmgmtTn9?.MfMxM4tIwfP();
	}

	internal static bool lTcA916ifxoC1VsYmadv()
	{
		return AeeWGC6i2MJlEqO4bJ6M == null;
	}
}

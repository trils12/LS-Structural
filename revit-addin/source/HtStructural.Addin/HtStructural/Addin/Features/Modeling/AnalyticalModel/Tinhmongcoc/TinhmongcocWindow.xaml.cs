using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongCocRobot;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public partial class TinhmongcocWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private struct Pk9LHXDpWdy3lvlworRo
	{
		public double Depth;

		public double Rk;

		public double kaVDp8Qeaom;

		public double xNHDp5lTKVs;
	}

	private class dW6M9iDpupADAbRQLo8J
	{
		[CompilerGenerated]
		private double NIVDp1pRy0p;

		[CompilerGenerated]
		private double jBHDp7uGSvY;

		[CompilerGenerated]
		private int HfnDpOLCmP4;

		[CompilerGenerated]
		private int tYXDpqymh2f;

		private static object xFWWsufOgQxSY8gVCi1C;

		public double ScreenX
		{
			[CompilerGenerated]
			get
			{
				return NIVDp1pRy0p;
			}
			[CompilerGenerated]
			set
			{
				NIVDp1pRy0p = value;
			}
		}

		public double ScreenY
		{
			[CompilerGenerated]
			get
			{
				return jBHDp7uGSvY;
			}
			[CompilerGenerated]
			set
			{
				jBHDp7uGSvY = value;
			}
		}

		public int EdgeIndex
		{
			[CompilerGenerated]
			get
			{
				return HfnDpOLCmP4;
			}
			[CompilerGenerated]
			set
			{
				HfnDpOLCmP4 = value;
			}
		}

		public int PositionIndex
		{
			[CompilerGenerated]
			get
			{
				return tYXDpqymh2f;
			}
			[CompilerGenerated]
			set
			{
				tYXDpqymh2f = value;
			}
		}

		internal static bool ClMTJJfOaRfbw0x7jjsR()
		{
			return xFWWsufOgQxSY8gVCi1C == null;
		}
	}

	private object iMg9ztKLXSR;

	private bool EMs9zzlscTi;

	private double WSvxVVo4YNs;

	private double EbExVnkNWUL;

	private double rCExVsh0Idw;

	private double F16xVHZwAN8;

	private double zH3xVUf37w2;

	private double owLxVL8r5IR;

	private double zKUxVCtkYcy = 1.0;

	private Func<double, double> B2RxVi3FHo9;

	private Func<double, double> O3kxVep4ykD;

	private Func<double, double> KG6xVlGLo0J;

	private Func<double, double> kS1xVMkT2CR;

	private bool sYMxV9jhjt4;

	private Point VcfxVxoDwPQ;

	private bool sVcxVm12ED3;

	private Point vwqxVjBvVIY;

	private Rectangle ijMxVNe5IRO;

	private List<dW6M9iDpupADAbRQLo8J> kwcxVcRN8Ue = new List<dW6M9iDpupADAbRQLo8J>();

	private FoundationCheckResult I5YxVTLLeHW;

	private bool QY2xV3A9kfL;

	private double Cr7xVZQcRGG;

	private double TDdxVPj1rDR;

	private double U7UxVRGmSJr;

	private double DYbxVJ3YywW;

	private double QmBxVDpNF1S;

	private double P0pxVbWZtpy;

	private double MfLxVvl7Phr = 1.0;

	private Func<double, double> j3exVB8S35d;

	private Func<double, double> TUUxVGnXgkW;

	private bool calxVhRdILf;

	private Point MWdxVwWnUKB;

	private bool eYFxVQ5sEXD;

	private static object zHQPC26LHuc6vunKKwXI;

	public TinhmongcocWindow(TinhmongcocViewModel tinhmongcocViewModel_0)
	{
		InitializeComponent();
		iMg9ztKLXSR = tinhmongcocViewModel_0;
		DataContext = iMg9ztKLXSR;
		((TinhmongcocViewModel)iMg9ztKLXSR).SegmentResults.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			G379zbQV7It();
		};
		((MongCocBindableBase)iMg9ztKLXSR).PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "SelectedCheckResult")
			{
				htD9z04fQ78();
				ADB9zu5B95N();
			}
			if (e.PropertyName == "ShowGrid" || e.PropertyName == "ShowBeams" || e.PropertyName == "ShowBeamMark" || e.PropertyName == "ShowBeamSize" || e.PropertyName == "ShowBeamRebar" || e.PropertyName == "ShowBeamRebarLong" || e.PropertyName == "ShowBeamRebarStir" || e.PropertyName == "GradeBeamsUpdated" || e.PropertyName == "ShowColumns" || e.PropertyName == "ShowSlabs" || e.PropertyName == "ShowFoundationMark" || e.PropertyName == "ShowCapRebar" || e.PropertyName == "ShowCapRebarTop" || e.PropertyName == "ShowCapRebarBot" || e.PropertyName == "IsGroupSelectionMode" || e.PropertyName == "ShowCheckText")
			{
				ADB9zu5B95N();
				B939zEUURgg();
			}
			if (e.PropertyName == "PileCheckResults")
			{
				QY2xV3A9kfL = false;
				B939zEUURgg();
			}
		};
		Closed += (object? sender, EventArgs e) =>
		{
			TinhmongcocCommand.qWn9Yj5kBDC();
		};
	}

	private void bfm9zZ8Zy49(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((DispatcherPriority)6, (Delegate)(Action)(() =>
			{
				G379zbQV7It();
				htD9z04fQ78();
				ADB9zu5B95N();
				B939zEUURgg();
			}));
		}
	}

	private void pVa9zP5G6iw(object sender, RoutedEventArgs e)
	{
		if (((TinhmongcocViewModel)iMg9ztKLXSR).SelectedCheckResult != null)
		{
			double userRotation = ((TinhmongcocViewModel)iMg9ztKLXSR).SelectedCheckResult.UserRotation;
			List<FoundationCheckResult> list = ((MultiSelector)FoundationsDataGrid).SelectedItems.Cast<FoundationCheckResult>().ToList();
			if (list.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn ít nhất 1 móng trên danh sách để áp dụng góc xoay.\n(Ctrl+Click để chọn nhiều)", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			((TinhmongcocViewModel)iMg9ztKLXSR).bym9YwG2we7((IEnumerable<FoundationCheckResult>)list, userRotation);
			ADB9zu5B95N();
		}
	}

	private void iki9zRe63c0(object sender, RoutedEventArgs e)
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			FoundationCheckResult selectedCheckResult = ((TinhmongcocViewModel)iMg9ztKLXSR).SelectedCheckResult;
			object obj;
			if (selectedCheckResult != null)
			{
				obj = selectedCheckResult.Label;
				if (obj != null)
				{
					goto IL_0021;
				}
			}
			else
			{
				obj = null;
			}
			obj = "M1";
			goto IL_0021;
			IL_0099:
			object obj2;
			string text = (string)obj2;
			SaveFileDialog saveFileDialog;
			if (text == ".html" || text == ".htm")
			{
				PileCapHtmlReportBuilder.PF7xVXDwdMl(saveFileDialog.FileName, (TinhmongcocViewModel)iMg9ztKLXSR);
				((TinhmongcocViewModel)iMg9ztKLXSR).StatusMessage = "Đã xuất thuyết minh HTML thành công: " + System.IO.Path.GetFileName(saveFileDialog.FileName);
				try
				{
					Process.Start(new ProcessStartInfo
					{
						FileName = saveFileDialog.FileName,
						UseShellExecute = true
					});
					return;
				}
				catch
				{
					return;
				}
			}
			Border checkPlanContainer = CheckPlanContainer;
			string text2 = null;
			if (checkPlanContainer != null && !(checkPlanContainer.ActualWidth <= 10.0) && checkPlanContainer.ActualHeight > 10.0)
			{
				checkPlanContainer.Measure(new Size(checkPlanContainer.ActualWidth, checkPlanContainer.ActualHeight));
				checkPlanContainer.Arrange(new Rect(new Size(checkPlanContainer.ActualWidth, checkPlanContainer.ActualHeight)));
				RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)Math.Max(100.0, checkPlanContainer.ActualWidth), (int)Math.Max(100.0, checkPlanContainer.ActualHeight), 96.0, 96.0, PixelFormats.Pbgra32);
				renderTargetBitmap.Render(checkPlanContainer);
				PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
				pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
				text2 = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "check_plan_export_" + Guid.NewGuid().ToString() + ".png");
				using FileStream stream = File.Create(text2);
				pngBitmapEncoder.Save(stream);
			}
			((TinhmongcocViewModel)iMg9ztKLXSR).iy09deFYl9a(saveFileDialog.FileName, text2);
			return;
			IL_0021:
			string text3 = (string)obj;
			saveFileDialog = new SaveFileDialog
			{
				Filter = "Thuyết minh HTML (*.html)|*.html|Bảng tính Excel (*.xlsx)|*.xlsx",
				FileName = "ThuyetMinh_MongCoc_" + text3 + ".html",
				Title = "Lưu Báo Cáo Thuyết Minh Móng Cọc",
				DefaultExt = ".html"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			string? extension = System.IO.Path.GetExtension(saveFileDialog.FileName);
			if (extension == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = extension.ToLower();
				if (obj2 != null)
				{
					goto IL_0099;
				}
			}
			obj2 = "";
			goto IL_0099;
		}
		catch (Exception ex)
		{
			((TinhmongcocViewModel)iMg9ztKLXSR).StatusMessage = "Lỗi xuất báo cáo: " + ex.Message;
		}
	}

	private void IbQ9zJMBSnQ(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void N8E9zDLeNf7(object sender, SizeChangedEventArgs e)
	{
		G379zbQV7It();
	}

	private void G379zbQV7It()
	{
		Canvas sctChartCanvas = (Canvas)SctChartCanvas;
		if (sctChartCanvas == null)
		{
			return;
		}
		sctChartCanvas.Children.Clear();
		if (((TinhmongcocViewModel)iMg9ztKLXSR)?.Pile == null || ((TinhmongcocViewModel)iMg9ztKLXSR)?.SptDataPoints == null || ((TinhmongcocViewModel)iMg9ztKLXSR).SptDataPoints.Count < 2)
		{
			return;
		}
		double actualWidth = sctChartCanvas.ActualWidth;
		double actualHeight = sctChartCanvas.ActualHeight;
		if (!(actualWidth >= 80.0) || !(actualHeight >= 80.0))
		{
			return;
		}
		List<Pk9LHXDpWdy3lvlworRo> list = Eif9zv2fReU();
		if (list.Count < 2)
		{
			return;
		}
		double aQLDtjmYOUg = 50.0;
		double num = 50.0;
		double HLKDtT0b2gj = 20.0;
		double num2 = 25.0;
		double pI5DtcfUI9t = actualWidth - aQLDtjmYOUg - num;
		double eu6DtZ1I4u7 = actualHeight - HLKDtT0b2gj - num2;
		double dYlDtNJLEED = list.Max((Pk9LHXDpWdy3lvlworRo p) => p.Rk);
		double kK7Dt3n1TeO = list.Max((Pk9LHXDpWdy3lvlworRo p) => p.Depth);
		if (dYlDtNJLEED >= 1.0)
		{
			dYlDtNJLEED = Math.Ceiling(dYlDtNJLEED / 1000.0) * 1000.0;
			Func<double, double> func = (double val) => aQLDtjmYOUg + val / dYlDtNJLEED * pI5DtcfUI9t;
			Func<double, double> func2 = (double depth) => HLKDtT0b2gj + depth / kK7Dt3n1TeO * eu6DtZ1I4u7;
			for (int num3 = 0; num3 <= (int)kK7Dt3n1TeO; num3 += 5)
			{
				double num4 = func2(num3);
				sctChartCanvas.Children.Add(new Line
				{
					X1 = aQLDtjmYOUg,
					Y1 = num4,
					X2 = aQLDtjmYOUg + pI5DtcfUI9t,
					Y2 = num4,
					Stroke = new SolidColorBrush(Color.FromArgb(30, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
					StrokeThickness = 0.5
				});
				TextBlock element = new TextBlock
				{
					Text = $"{num3:F1}",
					FontSize = 8.0,
					Foreground = new SolidColorBrush(Color.FromRgb(160, 160, 160))
				};
				Canvas.SetLeft(element, 2.0);
				Canvas.SetTop(element, num4 - 6.0);
				sctChartCanvas.Children.Add(element);
			}
			int num5 = 5;
			for (int num6 = 0; num6 <= num5; num6++)
			{
				double num7 = dYlDtNJLEED / (double)num5 * (double)num6;
				double num8 = func(num7);
				sctChartCanvas.Children.Add(new Line
				{
					X1 = num8,
					Y1 = HLKDtT0b2gj,
					X2 = num8,
					Y2 = HLKDtT0b2gj + eu6DtZ1I4u7,
					Stroke = new SolidColorBrush(Color.FromArgb(20, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
					StrokeThickness = 0.5
				});
				TextBlock element2 = new TextBlock
				{
					Text = $"{num7:F0}",
					FontSize = 7.0,
					Foreground = new SolidColorBrush(Color.FromRgb(140, 140, 140))
				};
				Canvas.SetLeft(element2, num8 - 10.0);
				Canvas.SetTop(element2, HLKDtT0b2gj - 14.0);
				sctChartCanvas.Children.Add(element2);
			}
			Color color_ = Color.FromRgb(220, 60, 60);
			Color color_2 = Color.FromRgb(80, 140, 220);
			Color color_3 = Color.FromRgb(80, 180, 80);
			h1e9zBvsrjm(sctChartCanvas, list, (Pk9LHXDpWdy3lvlworRo p) => p.xNHDp5lTKVs, func, func2, color_3, 1.5, bool_7: true);
			h1e9zBvsrjm(sctChartCanvas, list, (Pk9LHXDpWdy3lvlworRo p) => p.kaVDp8Qeaom, func, func2, color_2, 1.5, bool_7: true);
			h1e9zBvsrjm(sctChartCanvas, list, (Pk9LHXDpWdy3lvlworRo p) => p.Rk, func, func2, color_, 2.0, bool_7: true);
			double double_ = aQLDtjmYOUg + 4.0;
			double num9 = HLKDtT0b2gj + 2.0;
			r6o9zGF3GbQ(sctChartCanvas, double_, num9, color_, "Sức chịu tải giới hạn");
			r6o9zGF3GbQ(sctChartCanvas, double_, num9 + 14.0, color_2, "Sức kháng mũi");
			r6o9zGF3GbQ(sctChartCanvas, double_, num9 + 28.0, color_3, "Sức kháng thân cọc");
			int num10 = (int)Math.Round(((TinhmongcocViewModel)iMg9ztKLXSR).Pile.TopElevation);
			double num11 = func2(num10);
			sctChartCanvas.Children.Add(new Line
			{
				X1 = aQLDtjmYOUg,
				Y1 = num11,
				X2 = aQLDtjmYOUg + pI5DtcfUI9t,
				Y2 = num11,
				Stroke = new SolidColorBrush(Color.FromArgb(60, byte.MaxValue, 200, 0)),
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
			});
			TextBlock element3 = new TextBlock
			{
				Text = $"▼ Đỉnh cọc ({num10}m)",
				FontSize = 8.0,
				Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 200, 0))
			};
			Canvas.SetLeft(element3, aQLDtjmYOUg + pI5DtcfUI9t - 85.0);
			Canvas.SetTop(element3, num11 - 12.0);
			sctChartCanvas.Children.Add(element3);
			int num12 = (int)Math.Round(((TinhmongcocViewModel)iMg9ztKLXSR).Pile.TipElevation);
			double num13 = func2(num12);
			sctChartCanvas.Children.Add(new Line
			{
				X1 = aQLDtjmYOUg,
				Y1 = num13,
				X2 = aQLDtjmYOUg + pI5DtcfUI9t,
				Y2 = num13,
				Stroke = new SolidColorBrush(Color.FromArgb(80, byte.MaxValue, 100, 50)),
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
			});
			TextBlock element4 = new TextBlock
			{
				Text = $"▲ Mũi cọc ({num12}m)",
				FontSize = 8.0,
				Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 120, 50))
			};
			Canvas.SetLeft(element4, aQLDtjmYOUg + pI5DtcfUI9t - 82.0);
			Canvas.SetTop(element4, num13 + 2.0);
			sctChartCanvas.Children.Add(element4);
		}
	}

	private List<Pk9LHXDpWdy3lvlworRo> Eif9zv2fReU()
	{
		PileInfo pile = ((TinhmongcocViewModel)iMg9ztKLXSR).Pile;
		List<SoilLayer> list = ((TinhmongcocViewModel)iMg9ztKLXSR).SoilLayers.ToList();
		List<SptDataPoint> list2 = ((TinhmongcocViewModel)iMg9ztKLXSR).SptDataPoints.ToList();
		int num = (int)Math.Round(pile.TopElevation);
		int num2 = (int)Math.Max(list2.Max((SptDataPoint s) => s.Depth), (double)num + pile.Length + 5.0);
		double area = pile.Area;
		double perimeter = pile.Perimeter;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int num3 = 0; num3 <= num2; num3++)
		{
			dictionary[num3] = (int)Math.Round(PileDesignCalculator.cGZ9AvTVn8Q(list2, num3));
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		for (int num4 = 0; num4 <= num2; num4++)
		{
			int num5 = ((!dictionary.ContainsKey(num4 - 1)) ? dictionary[num4] : dictionary[num4 - 1]);
			int num6 = ((!dictionary.ContainsKey(num4 + 1)) ? dictionary[num4] : dictionary[num4 + 1]);
			dictionary2[num4] = (int)Math.Round((double)(num5 + dictionary[num4] + num6) / 3.0);
		}
		List<Pk9LHXDpWdy3lvlworRo> list3 = new List<Pk9LHXDpWdy3lvlworRo>();
		double num7 = 0.0;
		for (int num8 = 0; num8 <= num2; num8++)
		{
			if (num8 >= num)
			{
				double num9 = 0.0;
				bool flag = false;
				double num10 = 0.0;
				foreach (SoilLayer item in list)
				{
					double num11 = num9 + item.Thickness;
					if ((double)num8 < num9 || !((double)num8 < num11 + 0.01))
					{
						num9 += item.Thickness;
						continue;
					}
					flag = item.IsCohesive;
					num10 = item.Cu;
					break;
				}
				int num12 = (dictionary.ContainsKey(num8) ? dictionary[num8] : 0);
				int num13 = ((!dictionary2.ContainsKey(num8)) ? num12 : dictionary2[num8]);
				double num14 = ((!flag) ? Math.Round(Math.Min(3.3 * (double)num12, 165.0)) : Math.Round(Math.Min((num10 <= 0.0) ? ((double)num12 * 6.25) : num10, 100.0)));
				if (num8 > num)
				{
					num7 += num14 * 1.0 * perimeter;
				}
				double num15 = Math.Min((!flag) ? (120.0 * (double)num13) : (6.0 * ((num10 <= 0.0) ? ((double)num13 * 6.25) : num10)), 7500.0) * area;
				list3.Add(new Pk9LHXDpWdy3lvlworRo
				{
					Depth = num8,
					Rk = num15 + num7,
					kaVDp8Qeaom = num15,
					xNHDp5lTKVs = num7
				});
			}
			else
			{
				list3.Add(new Pk9LHXDpWdy3lvlworRo
				{
					Depth = num8,
					Rk = 0.0,
					kaVDp8Qeaom = 0.0,
					xNHDp5lTKVs = 0.0
				});
			}
		}
		return list3;
	}

	private void h1e9zBvsrjm(Canvas canvas_0, List<Pk9LHXDpWdy3lvlworRo> list_1, Func<Pk9LHXDpWdy3lvlworRo, double> func_6, Func<double, double> func_7, Func<double, double> func_8, Color color_0, double double_14, bool bool_7)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		Polyline polyline = new Polyline
		{
			Stroke = solidColorBrush,
			StrokeThickness = double_14,
			StrokeLineJoin = PenLineJoin.Round
		};
		int num = (int)Math.Round(((TinhmongcocViewModel)iMg9ztKLXSR).Pile.TopElevation);
		for (int i = 0; i < list_1.Count; i++)
		{
			double num2 = func_6(list_1[i]);
			double num3 = func_7(num2);
			double num4 = func_8(list_1[i].Depth);
			polyline.Points.Add(new Point(num3, num4));
			if (!(list_1[i].Depth < (double)num) && num2 > 0.0)
			{
				Ellipse element = new Ellipse
				{
					Width = 5.0,
					Height = 5.0,
					Fill = solidColorBrush
				};
				Canvas.SetLeft(element, num3 - 2.5);
				Canvas.SetTop(element, num4 - 2.5);
				canvas_0.Children.Add(element);
				if (bool_7 && (int)list_1[i].Depth % 2 == 0)
				{
					TextBlock element2 = new TextBlock
					{
						Text = $"{num2:F0}",
						FontSize = 7.0,
						Foreground = solidColorBrush
					};
					Canvas.SetLeft(element2, num3 + 4.0);
					Canvas.SetTop(element2, num4 - 5.0);
					canvas_0.Children.Add(element2);
				}
			}
		}
		canvas_0.Children.Add(polyline);
	}

	private void r6o9zGF3GbQ(Canvas canvas_0, double double_14, double double_15, Color color_0, string string_0)
	{
		canvas_0.Children.Add(new Line
		{
			X1 = double_14,
			Y1 = double_15 + 5.0,
			X2 = double_14 + 16.0,
			Y2 = double_15 + 5.0,
			Stroke = new SolidColorBrush(color_0),
			StrokeThickness = 2.0
		});
		canvas_0.Children.Add(new Ellipse
		{
			Width = 5.0,
			Height = 5.0,
			Fill = new SolidColorBrush(color_0)
		});
		Canvas.SetLeft(canvas_0.Children[canvas_0.Children.Count - 1], double_14 + 5.5);
		Canvas.SetTop(canvas_0.Children[canvas_0.Children.Count - 1], double_15 + 2.5);
		TextBlock element = new TextBlock
		{
			Text = string_0,
			FontSize = 8.0,
			Foreground = new SolidColorBrush(Color.FromRgb(200, 200, 200))
		};
		Canvas.SetLeft(element, double_14 + 20.0);
		Canvas.SetTop(element, double_15);
		canvas_0.Children.Add(element);
	}

	private T wdb9zhyIjr6<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		T val;
		while (true)
		{
			val = (T)(object)((dependencyObject_0 is T) ? dependencyObject_0 : null);
			if (val == null)
			{
				dependencyObject_0 = VisualTreeHelper.GetParent(dependencyObject_0);
				if (dependencyObject_0 == null)
				{
					return default;
				}
				continue;
			}
			break;
		}
		return val;
	}

	private void k149zQJHcaK(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox checkBox))
		{
			return;
		}
		DataGrid dataGrid = wdb9zhyIjr6<DataGrid>((DependencyObject)(object)checkBox);
		if (dataGrid == null)
		{
			return;
		}
		bool valueOrDefault = checkBox.IsChecked == true;
		foreach (object item in (IEnumerable)dataGrid.Items)
		{
			if (item is FilterItem filterItem)
			{
				filterItem.IsChecked = valueOrDefault;
			}
		}
	}

	private void NZc9z636XTL(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: not null, DataContext: FilterItem dataContext, IsChecked: var isChecked } checkBox))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		DataGrid dataGrid = wdb9zhyIjr6<DataGrid>((DependencyObject)(object)checkBox);
		if (dataGrid == null || !dataGrid.SelectedItems.Contains(dataContext))
		{
			return;
		}
		foreach (object selectedItem in dataGrid.SelectedItems)
		{
			if (selectedItem is FilterItem filterItem)
			{
				filterItem.IsChecked = valueOrDefault;
			}
		}
	}

	private void FGL9zrCXZnB(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key != 18 || !(sender is DataGrid dataGrid) || dataGrid.SelectedItems.Count <= 0)
		{
			return;
		}
		bool isChecked = true;
		if (dataGrid.SelectedItems[0] is FilterItem filterItem)
		{
			isChecked = !filterItem.IsChecked;
		}
		foreach (object selectedItem in dataGrid.SelectedItems)
		{
			if (selectedItem is FilterItem filterItem2)
			{
				filterItem2.IsChecked = isChecked;
			}
		}
		e.Handled = true;
	}

	private void mvC9zXJNjul(object sender, SizeChangedEventArgs e)
	{
		htD9z04fQ78();
	}

	private void htD9z04fQ78()
	{
		//IL_091b: Unknown result type (might be due to invalid IL or missing references)
		Canvas pileLayoutCanvas = (Canvas)PileLayoutCanvas;
		if (pileLayoutCanvas == null)
		{
			return;
		}
		pileLayoutCanvas.Children.Clear();
		FoundationCheckResult foundationCheckResult = ((TinhmongcocViewModel)iMg9ztKLXSR)?.SelectedCheckResult;
		if (foundationCheckResult?.FoundationLayout?.PileCoordinates != null && foundationCheckResult.FoundationLayout.PileCoordinates.Count != 0)
		{
			FoundationLayout foundationLayout = foundationCheckResult.FoundationLayout;
			List<(double, double)> pileCoordinates = foundationLayout.PileCoordinates;
			double actualWidth = pileLayoutCanvas.ActualWidth;
			double actualHeight = pileLayoutCanvas.ActualHeight;
			if (!(actualWidth >= 100.0) || !(actualHeight >= 100.0))
			{
				return;
			}
			double ld = foundationCheckResult.Ld;
			double bd = foundationCheckResult.Bd;
			if (ld < 0.01 || !(bd >= 0.01))
			{
				return;
			}
			double num = actualWidth - 90.0;
			double num2 = actualHeight - 90.0;
			double num3 = Math.Min(num / ld, num2 / bd);
			double num4 = ld * num3;
			double num5 = bd * num3;
			double num6 = actualWidth / 2.0;
			double num7 = actualHeight / 2.0;
			SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(0, 151, 167));
			SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(20, 0, 151, 167));
			SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(198, 40, 40));
			SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromArgb(35, 198, 40, 40));
			SolidColorBrush solidColorBrush4 = new SolidColorBrush(Color.FromRgb(245, 127, 23));
			SolidColorBrush solidColorBrush5 = new SolidColorBrush(Color.FromRgb(136, 136, 136));
			SolidColorBrush solidColorBrush6 = new SolidColorBrush(Color.FromRgb(170, 170, 170));
			if (foundationLayout.SlabProfile == null || foundationLayout.SlabProfile.Count < 3)
			{
				Rectangle element = new Rectangle
				{
					Width = num4,
					Height = num5,
					Stroke = solidColorBrush,
					StrokeThickness = 2.0,
					Fill = fill,
					RadiusX = 2.0,
					RadiusY = 2.0
				};
				Canvas.SetLeft(element, num6 - num4 / 2.0);
				Canvas.SetTop(element, num7 - num5 / 2.0);
				pileLayoutCanvas.Children.Add(element);
			}
			else
			{
				Polygon polygon = new Polygon
				{
					Stroke = solidColorBrush,
					StrokeThickness = 2.0,
					Fill = fill
				};
				PointCollection pointCollection = new PointCollection();
				foreach (var item in foundationLayout.SlabProfile)
				{
					pointCollection.Add(new Point(num6 + item.X * num3, num7 + item.Y * num3));
				}
				polygon.Points = pointCollection;
				pileLayoutCanvas.Children.Add(polygon);
			}
			TextBlock element2 = new TextBlock
			{
				Text = $"Đài {ld * 1000.0:F0}×{bd * 1000.0:F0}",
				FontSize = 9.0,
				Foreground = solidColorBrush
			};
			Canvas.SetLeft(element2, num6 - 35.0);
			double num8 = num7 - num5 / 2.0;
			if (foundationLayout.SlabProfile != null && foundationLayout.SlabProfile.Count >= 3)
			{
				double num9 = foundationLayout.SlabProfile.Min(((double X, double Y) p) => p.Y);
				num8 = num7 + num9 * num3;
			}
			Canvas.SetTop(element2, num8 + 2.0);
			pileLayoutCanvas.Children.Add(element2);
			double num10 = foundationCheckResult.ColWidth / 1000.0;
			double num11 = foundationCheckResult.ColHeight / 1000.0;
			double num12 = Math.Max(10.0, num10 * num3);
			double num13 = Math.Max(10.0, num11 * num3);
			Rectangle element3 = new Rectangle
			{
				Width = num12,
				Height = num13,
				Stroke = solidColorBrush4,
				StrokeThickness = 1.5,
				StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
			};
			double num14 = num6 - foundationCheckResult.UserOffsetX * num3;
			double num15 = num7 - foundationCheckResult.UserOffsetY * num3;
			Canvas.SetLeft(element3, num14 - num12 / 2.0);
			Canvas.SetTop(element3, num15 - num13 / 2.0);
			pileLayoutCanvas.Children.Add(element3);
			TextBlock element4 = new TextBlock
			{
				Text = $"Cột {foundationCheckResult.ColHeight:F0}x{foundationCheckResult.ColWidth:F0}",
				FontSize = 8.0,
				Foreground = solidColorBrush4
			};
			Canvas.SetLeft(element4, num14 - 15.0);
			Canvas.SetTop(element4, num15 + num13 / 2.0 + 1.0);
			pileLayoutCanvas.Children.Add(element4);
			double num16 = ((((TinhmongcocViewModel)iMg9ztKLXSR).Pile != null && !(((TinhmongcocViewModel)iMg9ztKLXSR).Pile.Diameter <= 0.0)) ? (((TinhmongcocViewModel)iMg9ztKLXSR).Pile.Diameter / 1000.0) : 0.3);
			double num17 = Math.Max(3.0, num16 * num3 / 2.0);
			for (int num18 = 0; num18 < pileCoordinates.Count; num18++)
			{
				(double, double) tuple = pileCoordinates[num18];
				double num19 = num6 + tuple.Item1 * num3;
				double num20 = num7 + tuple.Item2 * num3;
				bool flag;
				SolidColorBrush stroke = ((!(flag = !(Math.Abs(tuple.Item1) >= 0.001) && Math.Abs(tuple.Item2) < 0.001 && pileCoordinates.Count > foundationLayout.Nx * foundationLayout.Ny)) ? solidColorBrush2 : solidColorBrush4);
				SolidColorBrush fill2 = (flag ? new SolidColorBrush(Color.FromArgb(35, 245, 127, 23)) : solidColorBrush3);
				Ellipse element5 = new Ellipse
				{
					Width = num17 * 2.0,
					Height = num17 * 2.0,
					Stroke = stroke,
					StrokeThickness = 1.5,
					Fill = fill2
				};
				Canvas.SetLeft(element5, num19 - num17);
				Canvas.SetTop(element5, num20 - num17);
				pileLayoutCanvas.Children.Add(element5);
				string text = (flag ? $"C{num18 + 1}(TM)" : $"C{num18 + 1}");
				TextBlock element6 = new TextBlock
				{
					Text = text,
					FontSize = 8.0,
					Foreground = ((!flag) ? solidColorBrush6 : solidColorBrush4)
				};
				Canvas.SetLeft(element6, num19 - (double)text.Length * 2.5);
				Canvas.SetTop(element6, num20 + num17 + 1.0);
				pileLayoutCanvas.Children.Add(element6);
			}
			double num21 = num7 + num5 / 2.0 + 18.0;
			if (pileCoordinates.Count >= 2)
			{
				double num22 = pileCoordinates.Min(((double X, double Y) p) => p.X) * num3;
				double num23 = pileCoordinates.Max(((double X, double Y) p) => p.X) * num3;
				if (num23 - num22 > 1.0)
				{
					pileLayoutCanvas.Children.Add(new Line
					{
						X1 = num6 + num22,
						Y1 = num21,
						X2 = num6 + num23,
						Y2 = num21,
						Stroke = solidColorBrush5,
						StrokeThickness = 0.8
					});
					TextBlock element7 = new TextBlock
					{
						Text = $"← {foundationLayout.SpacingA:F0} →",
						FontSize = 8.0,
						Foreground = solidColorBrush5
					};
					Canvas.SetLeft(element7, num6 + (num22 + num23) / 2.0 - 18.0);
					Canvas.SetTop(element7, num21 - 11.0);
					pileLayoutCanvas.Children.Add(element7);
				}
			}
			double num24 = num6 + num4 / 2.0 + 12.0;
			if (pileCoordinates.Count >= 2)
			{
				double num25 = pileCoordinates.Min(((double X, double Y) p) => p.Y) * num3;
				double num26 = pileCoordinates.Max(((double X, double Y) p) => p.Y) * num3;
				if (num26 - num25 > 1.0)
				{
					pileLayoutCanvas.Children.Add(new Line
					{
						X1 = num24,
						Y1 = num7 + num25,
						X2 = num24,
						Y2 = num7 + num26,
						Stroke = solidColorBrush5,
						StrokeThickness = 0.8
					});
					TextBlock element8 = new TextBlock
					{
						Text = $"{foundationLayout.SpacingA:F0}",
						FontSize = 8.0,
						Foreground = solidColorBrush5,
						LayoutTransform = new RotateTransform(90.0)
					};
					Canvas.SetLeft(element8, num24 + 2.0);
					Canvas.SetTop(element8, num7 + (num25 + num26) / 2.0 - 8.0);
					pileLayoutCanvas.Children.Add(element8);
				}
			}
			if (PileLayoutSummary != null)
			{
				double num27 = ((TinhmongcocViewModel)iMg9ztKLXSR).Pile?.Diameter ?? 350.0;
				double spacingA = foundationLayout.SpacingA;
				double value = ((num27 <= 0.0) ? 0.0 : (spacingA / num27));
				double edgeMarginC = foundationLayout.EdgeMarginC;
				double value2 = (((TinhmongcocViewModel)iMg9ztKLXSR).DesignParams?.PileCapHeight ?? 0.8) * 1000.0;
				PileLayoutSummary.Text = $"{pileCoordinates.Count} cọc {num27:F0}×{num27:F0} | a={spacingA:F0}mm ({value:F2}d) | c={edgeMarginC:F0}mm | Đài {ld * 1000.0:F0}×{bd * 1000.0:F0}×{value2:F0}";
			}
			SolidColorBrush solidColorBrush7 = new SolidColorBrush(Color.FromRgb(0, 151, 167));
			double num28 = 30.0;
			double num29 = actualHeight - 30.0;
			pileLayoutCanvas.Children.Add(new Line
			{
				X1 = num28,
				Y1 = num29,
				X2 = 60.0,
				Y2 = num29,
				Stroke = solidColorBrush7,
				StrokeThickness = 1.5
			});
			pileLayoutCanvas.Children.Add(new Line
			{
				X1 = 55.0,
				Y1 = num29 - 3.0,
				X2 = 60.0,
				Y2 = num29,
				Stroke = solidColorBrush7,
				StrokeThickness = 1.5
			});
			pileLayoutCanvas.Children.Add(new Line
			{
				X1 = 55.0,
				Y1 = num29 + 3.0,
				X2 = 60.0,
				Y2 = num29,
				Stroke = solidColorBrush7,
				StrokeThickness = 1.5
			});
			TextBlock element9 = new TextBlock
			{
				Text = "Thép X",
				FontSize = 9.0,
				Foreground = solidColorBrush7
			};
			Canvas.SetLeft(element9, 65.0);
			Canvas.SetTop(element9, num29 - 6.0);
			pileLayoutCanvas.Children.Add(element9);
			pileLayoutCanvas.Children.Add(new Line
			{
				X1 = num28,
				Y1 = num29,
				X2 = num28,
				Y2 = num29 - 30.0,
				Stroke = solidColorBrush7,
				StrokeThickness = 1.5
			});
			pileLayoutCanvas.Children.Add(new Line
			{
				X1 = 27.0,
				Y1 = num29 - 25.0,
				X2 = num28,
				Y2 = num29 - 30.0,
				Stroke = solidColorBrush7,
				StrokeThickness = 1.5
			});
			pileLayoutCanvas.Children.Add(new Line
			{
				X1 = 33.0,
				Y1 = num29 - 25.0,
				X2 = num28,
				Y2 = num29 - 30.0,
				Stroke = solidColorBrush7,
				StrokeThickness = 1.5
			});
			TextBlock element10 = new TextBlock
			{
				Text = "Thép Y",
				FontSize = 9.0,
				Foreground = solidColorBrush7
			};
			Canvas.SetLeft(element10, 18.0);
			Canvas.SetTop(element10, num29 - 45.0);
			pileLayoutCanvas.Children.Add(element10);
		}
		else if (PileLayoutSummary != null)
		{
			PileLayoutSummary.Text = "Chọn 1 dòng trong bảng kết quả để xem sơ đồ";
		}
	}

	private void FLg9z2rj4Tp(object sender, SizeChangedEventArgs e)
	{
		ADB9zu5B95N();
	}

	private void OOv9zfmEq1e(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)PlanCanvas);
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = (position.X - zH3xVUf37w2) / zKUxVCtkYcy;
		double num3 = (position.Y - owLxVL8r5IR) / zKUxVCtkYcy;
		zKUxVCtkYcy *= num;
		zH3xVUf37w2 = position.X - num2 * zKUxVCtkYcy;
		owLxVL8r5IR = position.Y - num3 * zKUxVCtkYcy;
		ADB9zu5B95N();
	}

	private void IYO9zIhVY2I(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		sYMxV9jhjt4 = true;
		VcfxVxoDwPQ = e.GetPosition((IInputElement)PlanCanvas);
		((UIElement)PlanCanvas).CaptureMouse();
	}

	private void UBp9zyUs0GZ(object sender, MouseButtonEventArgs e)
	{
		sYMxV9jhjt4 = false;
		((UIElement)PlanCanvas).ReleaseMouseCapture();
	}

	private void KTG9zSKoBAK(object sender, MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)PlanCanvas);
		if (!sYMxV9jhjt4)
		{
			if (sVcxVm12ED3 && ijMxVNe5IRO != null)
			{
				double length = Math.Min(vwqxVjBvVIY.X, position.X);
				double length2 = Math.Min(vwqxVjBvVIY.Y, position.Y);
				double width = Math.Abs(vwqxVjBvVIY.X - position.X);
				double height = Math.Abs(vwqxVjBvVIY.Y - position.Y);
				Canvas.SetLeft(ijMxVNe5IRO, length);
				Canvas.SetTop(ijMxVNe5IRO, length2);
				ijMxVNe5IRO.Width = width;
				ijMxVNe5IRO.Height = height;
			}
		}
		else
		{
			zH3xVUf37w2 += position.X - VcfxVxoDwPQ.X;
			owLxVL8r5IR += position.Y - VcfxVxoDwPQ.Y;
			VcfxVxoDwPQ = position;
			ADB9zu5B95N();
		}
	}

	private void ro79zWAuDa0(Point point_3)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		if (KG6xVlGLo0J == null || kS1xVMkT2CR == null)
		{
			return;
		}
		double e12DpaMN3Rh = KG6xVlGLo0J(point_3.X);
		double dvbDpKAUmy5 = kS1xVMkT2CR(point_3.Y);
		FoundationCheckResult foundationCheckResult = null;
		double num = double.MaxValue;
		foreach (FoundationCheckResult modelFoundation in ((TinhmongcocViewModel)iMg9ztKLXSR).ModelFoundations)
		{
			double num2 = modelFoundation.ColWidth / 1000.0;
			double num3 = modelFoundation.ColHeight / 1000.0;
			double num4 = e12DpaMN3Rh - modelFoundation.X;
			double num5 = dvbDpKAUmy5 - modelFoundation.Y;
			double num6 = (0.0 - modelFoundation.UserRotation) * Math.PI / 180.0;
			double value = num4 * Math.Cos(num6) - num5 * Math.Sin(num6);
			double value2 = num4 * Math.Sin(num6) + num5 * Math.Cos(num6);
			double num7 = 0.2;
			if (Math.Abs(value) <= num2 / 2.0 + num7 && Math.Abs(value2) <= num3 / 2.0 + num7)
			{
				double num8 = Math.Sqrt(num4 * num4 + num5 * num5);
				if (num8 < num)
				{
					num = num8;
					foundationCheckResult = modelFoundation;
				}
			}
		}
		if (foundationCheckResult == null)
		{
			foundationCheckResult = ((TinhmongcocViewModel)iMg9ztKLXSR).ModelFoundations.OrderBy((FoundationCheckResult f) => Math.Sqrt(Math.Pow(f.X - e12DpaMN3Rh, 2.0) + Math.Pow(f.Y - dvbDpKAUmy5, 2.0))).FirstOrDefault();
			if (foundationCheckResult != null && Math.Sqrt(Math.Pow(foundationCheckResult.X - e12DpaMN3Rh, 2.0) + Math.Pow(foundationCheckResult.Y - dvbDpKAUmy5, 2.0)) > 2.0 / zKUxVCtkYcy)
			{
				foundationCheckResult = null;
			}
		}
		if (foundationCheckResult == null)
		{
			if (!((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)2))
			{
				foreach (FoundationCheckResult modelFoundation2 in ((TinhmongcocViewModel)iMg9ztKLXSR).ModelFoundations)
				{
					modelFoundation2.IsSelected = false;
				}
			}
			I5YxVTLLeHW = null;
			ADB9zu5B95N();
		}
		else if (tglDrawBeam.IsChecked != true)
		{
			if (((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)2))
			{
				foundationCheckResult.IsSelected = !foundationCheckResult.IsSelected;
			}
			else
			{
				foreach (FoundationCheckResult modelFoundation3 in ((TinhmongcocViewModel)iMg9ztKLXSR).ModelFoundations)
				{
					modelFoundation3.IsSelected = false;
				}
				foundationCheckResult.IsSelected = true;
			}
			((TinhmongcocViewModel)iMg9ztKLXSR).SelectedCheckResult = foundationCheckResult;
			I5YxVTLLeHW = null;
			ADB9zu5B95N();
		}
		else if (I5YxVTLLeHW != null)
		{
			if (I5YxVTLLeHW != foundationCheckResult)
			{
				int value3 = ((TinhmongcocViewModel)iMg9ztKLXSR).GradeBeams.Count + 1;
				FoundationBeamItem item = new FoundationBeamItem
				{
					Id = $"DM{value3}",
					StartNodeLabel = I5YxVTLLeHW.Label,
					EndNodeLabel = foundationCheckResult.Label,
					StartX = I5YxVTLLeHW.X,
					StartY = I5YxVTLLeHW.Y,
					EndX = foundationCheckResult.X,
					EndY = foundationCheckResult.Y,
					SectionName = ((TinhmongcocViewModel)iMg9ztKLXSR).BeamSectionDisplay
				};
				((TinhmongcocViewModel)iMg9ztKLXSR).GradeBeams.Add(item);
			}
			I5YxVTLLeHW = null;
			((TinhmongcocViewModel)iMg9ztKLXSR).StatusMessage = "Ve dam hoan tat.";
			ADB9zu5B95N();
		}
		else
		{
			I5YxVTLLeHW = foundationCheckResult;
			((TinhmongcocViewModel)iMg9ztKLXSR).StatusMessage = "Da chon cot " + I5YxVTLLeHW.Label + "... Keo dam toi cot tiep theo.";
		}
	}

	private void QDj9z8EuNBI(object sender, MouseButtonEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)PlanCanvas);
		if (((TinhmongcocViewModel)iMg9ztKLXSR).SelectedCheckResult != null && ((TinhmongcocViewModel)iMg9ztKLXSR).SelectedCheckResult.IsOffsetMode)
		{
			foreach (dW6M9iDpupADAbRQLo8J item in kwcxVcRN8Ue)
			{
				if (Math.Abs(position.X - item.ScreenX) <= 6.0 && !(Math.Abs(position.Y - item.ScreenY) > 6.0))
				{
					FoundationCheckResult selectedCheckResult = ((TinhmongcocViewModel)iMg9ztKLXSR).SelectedCheckResult;
					selectedCheckResult.SelectedEdgeIndex = item.EdgeIndex;
					selectedCheckResult.SelectedPositionIndex = item.PositionIndex;
					return;
				}
			}
		}
		if (KG6xVlGLo0J != null && kS1xVMkT2CR != null)
		{
			sVcxVm12ED3 = true;
			vwqxVjBvVIY = position;
			((UIElement)PlanCanvas).CaptureMouse();
			ijMxVNe5IRO = new Rectangle
			{
				Stroke = Brushes.LightSkyBlue,
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 3.0, 3.0 },
				Fill = new SolidColorBrush(Color.FromArgb(30, 135, 206, 250))
			};
			Canvas.SetLeft(ijMxVNe5IRO, vwqxVjBvVIY.X);
			Canvas.SetTop(ijMxVNe5IRO, vwqxVjBvVIY.Y);
			((Panel)PlanCanvas).Children.Add(ijMxVNe5IRO);
		}
	}

	private void lxW9z57uSBQ(object sender, MouseButtonEventArgs e)
	{
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		if (!sVcxVm12ED3)
		{
			return;
		}
		sVcxVm12ED3 = false;
		((UIElement)PlanCanvas).ReleaseMouseCapture();
		if (ijMxVNe5IRO == null)
		{
			return;
		}
		((Panel)PlanCanvas).Children.Remove(ijMxVNe5IRO);
		Point position = e.GetPosition((IInputElement)PlanCanvas);
		if (Math.Sqrt(Math.Pow(position.X - vwqxVjBvVIY.X, 2.0) + Math.Pow(position.Y - vwqxVjBvVIY.Y, 2.0)) >= 5.0)
		{
			ijMxVNe5IRO = null;
			if (KG6xVlGLo0J == null || kS1xVMkT2CR == null)
			{
				return;
			}
			double val = KG6xVlGLo0J(Math.Min(vwqxVjBvVIY.X, position.X));
			double val2 = KG6xVlGLo0J(Math.Max(vwqxVjBvVIY.X, position.X));
			double val3 = kS1xVMkT2CR(Math.Max(vwqxVjBvVIY.Y, position.Y));
			double val4 = kS1xVMkT2CR(Math.Min(vwqxVjBvVIY.Y, position.Y));
			double num = Math.Min(val, val2);
			double num2 = Math.Max(val, val2);
			double num3 = Math.Min(val3, val4);
			double num4 = Math.Max(val3, val4);
			if (!((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)2))
			{
				foreach (FoundationCheckResult modelFoundation in ((TinhmongcocViewModel)iMg9ztKLXSR).ModelFoundations)
				{
					modelFoundation.IsSelected = false;
				}
			}
			bool flag = false;
			foreach (FoundationCheckResult modelFoundation2 in ((TinhmongcocViewModel)iMg9ztKLXSR).ModelFoundations)
			{
				if (modelFoundation2.X >= num && modelFoundation2.X <= num2 && modelFoundation2.Y >= num3 && modelFoundation2.Y <= num4)
				{
					modelFoundation2.IsSelected = true;
					flag = true;
				}
			}
			if (flag)
			{
				FoundationCheckResult foundationCheckResult = ((TinhmongcocViewModel)iMg9ztKLXSR).ModelFoundations.LastOrDefault((FoundationCheckResult f) => f.IsSelected);
				if (foundationCheckResult != null)
				{
					((TinhmongcocViewModel)iMg9ztKLXSR).SelectedCheckResult = foundationCheckResult;
				}
			}
			ADB9zu5B95N();
		}
		else
		{
			ijMxVNe5IRO = null;
			ro79zWAuDa0(vwqxVjBvVIY);
		}
	}

	private void ADB9zu5B95N()
	{
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		if (PlanCanvas == null)
		{
			return;
		}
		((Panel)PlanCanvas).Children.Clear();
		kwcxVcRN8Ue.Clear();
		if (iMg9ztKLXSR == null || ((TinhmongcocViewModel)iMg9ztKLXSR).ModelFoundations == null)
		{
			return;
		}
		List<FoundationCheckResult> list = ((TinhmongcocViewModel)iMg9ztKLXSR).ModelFoundations.ToList();
		if (list.Count == 0)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)PlanCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PlanCanvas).ActualHeight;
		List<double> list2 = new List<double>();
		List<double> list3 = new List<double>();
		foreach (FoundationCheckResult item in list)
		{
			list2.Add(item.X);
			list3.Add(item.Y);
			List<(double, double)> list4 = item.FoundationLayout?.SlabProfile;
			if (list4 == null)
			{
				continue;
			}
			foreach (var item2 in list4)
			{
				list2.Add(item.X + item2.Item1);
				list3.Add(item.Y + item2.Item2);
			}
		}
		if (!list2.Any() || !list3.Any())
		{
			return;
		}
		double CQlDpYaHaKr = list2.Min();
		double num = list2.Max();
		double num2 = list3.Min();
		double px7DptTlDJH = list3.Max();
		double num3 = num - CQlDpYaHaKr;
		double num4 = px7DptTlDJH - num2;
		if (num3 < 0.001)
		{
			num3 = 1.0;
		}
		if (!(num4 >= 0.001))
		{
			num4 = 1.0;
		}
		if (!EMs9zzlscTi)
		{
			WSvxVVo4YNs = CQlDpYaHaKr;
			EbExVnkNWUL = num;
			rCExVsh0Idw = num2;
			F16xVHZwAN8 = px7DptTlDJH;
			zH3xVUf37w2 = 0.0;
			owLxVL8r5IR = 0.0;
			zKUxVCtkYcy = 1.0;
			EMs9zzlscTi = true;
		}
		double ohYDpFqByjr = 80.0;
		double num5 = 40.0;
		double s8TDppRvgNm = 60.0;
		double num6 = 40.0;
		double num7 = actualWidth - ohYDpFqByjr - num5;
		double num8 = actualHeight - s8TDppRvgNm - num6;
		if (!(num7 >= 50.0) || !(num8 >= 50.0))
		{
			return;
		}
		double EIbDpdmHVGU = Math.Min(num7 / num3, num8 / num4);
		B2RxVi3FHo9 = (double num50) => zH3xVUf37w2 + (ohYDpFqByjr + (num50 - CQlDpYaHaKr) * EIbDpdmHVGU) * zKUxVCtkYcy;
		O3kxVep4ykD = (double y) => owLxVL8r5IR + (s8TDppRvgNm + (px7DptTlDJH - y) * EIbDpdmHVGU) * zKUxVCtkYcy;
		KG6xVlGLo0J = (double sx) => (sx / zKUxVCtkYcy - zH3xVUf37w2 / zKUxVCtkYcy - ohYDpFqByjr) / EIbDpdmHVGU + CQlDpYaHaKr;
		kS1xVMkT2CR = (double sy) => px7DptTlDJH - (sy / zKUxVCtkYcy - owLxVL8r5IR / zKUxVCtkYcy - s8TDppRvgNm) / EIbDpdmHVGU;
		List<double> list5 = new List<double>();
		List<string> list6 = new List<string>();
		if (((TinhmongcocViewModel)iMg9ztKLXSR).GridLinesX != null)
		{
			foreach (dynamic item3 in ((TinhmongcocViewModel)iMg9ztKLXSR).GridLinesX)
			{
				list5.Add((double)item3.Value);
				list6.Add((string)item3.Name);
			}
		}
		List<double> list7 = new List<double>();
		List<string> list8 = new List<string>();
		if (((TinhmongcocViewModel)iMg9ztKLXSR).GridLinesY != null)
		{
			foreach (dynamic item4 in ((TinhmongcocViewModel)iMg9ztKLXSR).GridLinesY)
			{
				list7.Add((double)item4.Value);
				list8.Add((string)item4.Name);
			}
		}
		Color color = Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		Color color2 = Color.FromArgb(180, 200, 200, 200);
		double num9 = 14.0;
		if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowGrid && list5.Count > 0 && list7.Count > 0)
		{
			for (int num10 = 0; num10 < list5.Count; num10++)
			{
				double arg = list5[num10];
				string string_ = ((list6.Count <= num10) ? (num10 + 1).ToString() : list6[num10]);
				double num11 = B2RxVi3FHo9(arg);
				double num12 = O3kxVep4ykD(px7DptTlDJH) - 30.0;
				double double_ = O3kxVep4ykD(num2) + 20.0;
				double num13 = num12 - 55.0;
				Bw49z1u75kk(num11, num13, num11, double_, new SolidColorBrush(color), 0.5);
				Ellipse element = new Ellipse
				{
					Width = num9 * 2.0,
					Height = num9 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element, num11 - num9);
				Canvas.SetTop(element, num13 - num9);
				((Panel)PlanCanvas).Children.Add(element);
				SM99z7aS5yr(num11, num13, string_, 10.0, Colors.White, bool_7: true);
			}
			for (int num14 = 0; num14 < list7.Count; num14++)
			{
				double arg2 = list7[num14];
				string string_2 = ((list8.Count > num14) ? list8[num14] : ((char)(65 + num14)).ToString());
				double num15 = O3kxVep4ykD(arg2);
				double num16 = B2RxVi3FHo9(CQlDpYaHaKr) - 30.0;
				double double_2 = B2RxVi3FHo9(num) + 20.0;
				double num17 = num16 - 50.0;
				Bw49z1u75kk(num17, num15, double_2, num15, new SolidColorBrush(color), 0.5);
				Ellipse element2 = new Ellipse
				{
					Width = num9 * 2.0,
					Height = num9 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element2, num17 - num9);
				Canvas.SetTop(element2, num15 - num9);
				((Panel)PlanCanvas).Children.Add(element2);
				SM99z7aS5yr(num17, num15, string_2, 10.0, Colors.White, bool_7: true);
			}
			if (list5.Count > 1)
			{
				double num18 = O3kxVep4ykD(px7DptTlDJH) - 50.0;
				for (int num19 = 1; num19 < list5.Count; num19++)
				{
					double num20 = B2RxVi3FHo9(list5[num19 - 1]);
					double num21 = B2RxVi3FHo9(list5[num19]);
					double value = Math.Abs(list5[num19] - list5[num19 - 1]);
					if (!(Math.Abs(num21 - num20) < 20.0))
					{
						Bw49z1u75kk(num20, num18, num21, num18, new SolidColorBrush(color2), 0.8);
						Bw49z1u75kk(num20, num18 - 4.0, num20, num18 + 4.0, new SolidColorBrush(color2), 0.8);
						Bw49z1u75kk(num21, num18 - 4.0, num21, num18 + 4.0, new SolidColorBrush(color2), 0.8);
						SM99z7aS5yr((num20 + num21) / 2.0, num18 - 12.0, $"{value:F2}m", 9.0, color2, bool_7: true);
					}
				}
			}
			List<double> list9 = list7.OrderBy((double v) => v).ToList();
			if (list9.Count > 1)
			{
				double num22 = B2RxVi3FHo9(CQlDpYaHaKr) - 50.0;
				for (int num23 = 1; num23 < list9.Count; num23++)
				{
					double num24 = O3kxVep4ykD(list9[num23 - 1]);
					double num25 = O3kxVep4ykD(list9[num23]);
					double value2 = Math.Abs(list9[num23] - list9[num23 - 1]);
					if (!(Math.Abs(num24 - num25) < 20.0))
					{
						Bw49z1u75kk(num22, num25, num22, num24, new SolidColorBrush(color2), 0.8);
						Bw49z1u75kk(num22 - 4.0, num24, num22 + 4.0, num24, new SolidColorBrush(color2), 0.8);
						Bw49z1u75kk(num22 - 4.0, num25, num22 + 4.0, num25, new SolidColorBrush(color2), 0.8);
						SM99z7aS5yr(num22 - 8.0, (num24 + num25) / 2.0, $"{value2:F2}m", 9.0, color2, bool_7: true, 90.0);
					}
				}
			}
		}
		if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeams)
		{
			SolidColorBrush stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 183, 77));
			foreach (FoundationBeamItem gradeBeam in ((TinhmongcocViewModel)iMg9ztKLXSR).GradeBeams)
			{
				Line line = new Line
				{
					X1 = B2RxVi3FHo9(gradeBeam.StartX),
					Y1 = O3kxVep4ykD(gradeBeam.StartY),
					X2 = B2RxVi3FHo9(gradeBeam.EndX),
					Y2 = O3kxVep4ykD(gradeBeam.EndY),
					Stroke = stroke,
					StrokeThickness = 3.0
				};
				((Panel)PlanCanvas).Children.Add(line);
				if (!((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamMark && !((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamSize)
				{
					continue;
				}
				double num26 = (line.X1 + line.X2) / 2.0;
				double num27 = (line.Y1 + line.Y2) / 2.0;
				double x = line.X2 - line.X1;
				double num28 = Math.Atan2(line.Y2 - line.Y1, x) * 180.0 / Math.PI;
				if (!(num28 <= 90.0) || num28 < -90.0)
				{
					num28 += 180.0;
					if (num28 > 180.0)
					{
						num28 -= 360.0;
					}
				}
				double num29 = num28 * Math.PI / 180.0;
				num26 += 6.0 * Math.Sin(num29);
				num27 -= 6.0 * Math.Cos(num29);
				string text = "";
				if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamMark && !string.IsNullOrEmpty(gradeBeam.Id))
				{
					text = text + gradeBeam.Id + " ";
				}
				if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamSize && !string.IsNullOrEmpty(gradeBeam.SectionName))
				{
					text = text + "(" + gradeBeam.SectionName + ")";
				}
				text = text.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					SM99z7aS5yr(num26, num27, text, 9.0, Colors.White, bool_7: true, num28, (Canvas)PlanCanvas);
				}
			}
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(0, 151, 167));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromArgb(20, 0, 151, 167));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromArgb(50, byte.MaxValue, byte.MaxValue, 0));
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, 0));
		SolidColorBrush stroke2 = new SolidColorBrush(Color.FromRgb(198, 40, 40));
		SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(35, 198, 40, 40));
		SolidColorBrush solidColorBrush5 = new SolidColorBrush(Color.FromRgb(245, 127, 23));
		new SolidColorBrush(Color.FromRgb(170, 170, 170));
		for (int num30 = 0; num30 < list.Count; num30++)
		{
			FoundationCheckResult foundationCheckResult = list[num30];
			bool isSelected = foundationCheckResult.IsSelected;
			double num31 = B2RxVi3FHo9(foundationCheckResult.X);
			double num32 = O3kxVep4ykD(foundationCheckResult.Y);
			if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowSlabs && !((TinhmongcocViewModel)iMg9ztKLXSR).IsGroupSelectionMode)
			{
				List<(double, double)> list10 = foundationCheckResult.FoundationLayout?.SlabProfile;
				if (list10 != null && list10.Count >= 3)
				{
					Polygon polygon = new Polygon
					{
						Stroke = ((!isSelected) ? solidColorBrush : solidColorBrush4),
						StrokeThickness = ((!isSelected) ? 1.5 : 2.5),
						Fill = ((!isSelected) ? solidColorBrush2 : solidColorBrush3)
					};
					if (foundationCheckResult.IsGrouped)
					{
						polygon.StrokeDashArray = new DoubleCollection { 4.0, 2.0 };
					}
					foreach (var item5 in list10)
					{
						double arg3 = foundationCheckResult.X + foundationCheckResult.UserOffsetX + item5.Item1;
						double arg4 = foundationCheckResult.Y + foundationCheckResult.UserOffsetY + item5.Item2;
						polygon.Points.Add(new Point(B2RxVi3FHo9(arg3), O3kxVep4ykD(arg4)));
					}
					((Panel)PlanCanvas).Children.Add(polygon);
				}
			}
			if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowSlabs && !((TinhmongcocViewModel)iMg9ztKLXSR).IsGroupSelectionMode)
			{
				List<(double, double)> list11 = foundationCheckResult.FoundationLayout?.PileCoordinates;
				if (list11 != null)
				{
					double num33 = Math.Max((((TinhmongcocViewModel)iMg9ztKLXSR).Pile?.Diameter ?? 300.0) / 1000.0 * EIbDpdmHVGU * zKUxVCtkYcy / 2.0, 4.0);
					foreach (var item6 in list11)
					{
						double num34 = B2RxVi3FHo9(foundationCheckResult.X + foundationCheckResult.UserOffsetX + item6.Item1);
						double num35 = O3kxVep4ykD(foundationCheckResult.Y + foundationCheckResult.UserOffsetY + item6.Item2);
						Ellipse element3 = new Ellipse
						{
							Width = num33 * 2.0,
							Height = num33 * 2.0,
							Stroke = stroke2,
							StrokeThickness = 1.2,
							Fill = fill
						};
						Canvas.SetLeft(element3, num34 - num33);
						Canvas.SetTop(element3, num35 - num33);
						((Panel)PlanCanvas).Children.Add(element3);
					}
				}
			}
			if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowColumns)
			{
				List<EtabsColumnReaction> list12 = new List<EtabsColumnReaction>();
				bool flag = foundationCheckResult.EtabsUniqueName != null && foundationCheckResult.EtabsUniqueName.StartsWith("W") && (foundationCheckResult.EtabsLabel == null || !foundationCheckResult.EtabsLabel.StartsWith("MG"));
				if (foundationCheckResult.SubColumns == null || foundationCheckResult.SubColumns.Count <= 0 || flag)
				{
					list12.Add(new EtabsColumnReaction
					{
						Label = foundationCheckResult.Label,
						X = foundationCheckResult.X,
						Y = foundationCheckResult.Y,
						ColWidth = foundationCheckResult.ColWidth,
						ColHeight = foundationCheckResult.ColHeight,
						Angle = foundationCheckResult.UserRotation
					});
				}
				else
				{
					list12.AddRange(foundationCheckResult.SubColumns);
				}
				foreach (EtabsColumnReaction item7 in list12)
				{
					double num36 = B2RxVi3FHo9(item7.X);
					double num37 = O3kxVep4ykD(item7.Y);
					double num38 = ((item7.ColWidth <= 0.0) ? 300.0 : item7.ColWidth);
					double num39 = ((item7.ColHeight <= 0.0) ? 300.0 : item7.ColHeight);
					double num40 = num38 / 1000.0;
					double num41 = num39 / 1000.0;
					double num42 = Math.Max(num40 * EIbDpdmHVGU * zKUxVCtkYcy, 6.0);
					double num43 = Math.Max(num41 * EIbDpdmHVGU * zKUxVCtkYcy, 6.0);
					Rectangle rectangle = new Rectangle
					{
						Width = num42,
						Height = num43,
						Stroke = (isSelected ? new SolidColorBrush(Color.FromRgb(244, 67, 54)) : solidColorBrush5),
						StrokeThickness = (isSelected ? 2.5 : 1.2),
						StrokeDashArray = (isSelected ? null : new DoubleCollection { 3.0, 2.0 }),
						Fill = ((!isSelected) ? null : new SolidColorBrush(Color.FromArgb(60, 244, 67, 54)))
					};
					Canvas.SetLeft(rectangle, num36 - num42 / 2.0);
					Canvas.SetTop(rectangle, num37 - num43 / 2.0);
					double angle = item7.Angle;
					if (!(Math.Abs(angle) <= 0.01))
					{
						rectangle.RenderTransform = new RotateTransform(angle, num42 / 2.0, num43 / 2.0);
					}
					((Panel)PlanCanvas).Children.Add(rectangle);
					if (!string.IsNullOrEmpty(item7.Label))
					{
						SM99z7aS5yr(num36 + num42 / 2.0 + 3.0, num37 - 6.0, $"{item7.Label} ({num38:F0}x{num39:F0})", 9.0, Color.FromRgb(170, 170, 170));
					}
				}
				if (I5YxVTLLeHW == foundationCheckResult)
				{
					double num44 = Math.Max(((foundationCheckResult.ColWidth <= 0.0) ? 300.0 : foundationCheckResult.ColWidth) / 1000.0 * EIbDpdmHVGU * zKUxVCtkYcy, 6.0);
					Ellipse element4 = new Ellipse
					{
						Width = num44 * 2.5,
						Height = num44 * 2.5,
						Stroke = Brushes.Yellow,
						StrokeThickness = 2.0
					};
					Canvas.SetLeft(element4, num31 - num44 * 1.25);
					Canvas.SetTop(element4, num32 - num44 * 1.25);
					((Panel)PlanCanvas).Children.Add(element4);
				}
			}
			double num45 = O3kxVep4ykD(foundationCheckResult.Y + foundationCheckResult.UserOffsetY) + 15.0;
			double double_3 = B2RxVi3FHo9(foundationCheckResult.X + foundationCheckResult.UserOffsetX) + 15.0;
			if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowFoundationMark && !string.IsNullOrEmpty(foundationCheckResult.Label))
			{
				SM99z7aS5yr(double_3, num45, foundationCheckResult.Label, 10.0, Colors.Cyan, bool_7: true);
				num45 += 12.0;
			}
			if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowFoundationSize && !(foundationCheckResult.Ld <= 0.0))
			{
				SM99z7aS5yr(double_3, num45, $"{foundationCheckResult.Ld * 1000.0:F0}x{foundationCheckResult.Bd * 1000.0:F0}", 9.0, Colors.LightGray);
				num45 += 12.0;
			}
			if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowPunchingStatus && !string.IsNullOrEmpty(foundationCheckResult.PunchingStatus))
			{
				Color color_ = ((!(foundationCheckResult.PunchingStatus == "ĐẠT")) ? Colors.Red : Colors.LimeGreen);
				SM99z7aS5yr(double_3, num45, "CT: " + foundationCheckResult.PunchingStatus, 9.0, color_);
				num45 += 12.0;
			}
			if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowFs && foundationCheckResult.Fs > 0.0)
			{
				SM99z7aS5yr(double_3, num45, $"Fs: {foundationCheckResult.Fs:F2}", 9.0, Colors.Gold);
				num45 += 12.0;
			}
			if (!isSelected || !foundationCheckResult.IsOffsetMode || foundationCheckResult.FoundationLayout?.SlabProfile == null || foundationCheckResult.FoundationLayout.SlabProfile.Count < 3)
			{
				continue;
			}
			string[] array = new string[4] { "Bottom", "Top", "Left", "Right" };
			for (int num46 = 0; num46 < 4; num46++)
			{
				((double, double), (double, double), (double, double)) tuple = PileGroupGeometryHelper.Pk3mo4oMk5E(array[num46], foundationCheckResult.FoundationLayout.SlabProfile);
				(double, double)[] array2 = new (double, double)[3] { tuple.Item1, tuple.Item2, tuple.Item3 };
				for (int num47 = 0; num47 < 3; num47++)
				{
					double num48 = B2RxVi3FHo9(foundationCheckResult.X + foundationCheckResult.UserOffsetX + array2[num47].Item1);
					double num49 = O3kxVep4ykD(foundationCheckResult.Y + foundationCheckResult.UserOffsetY + array2[num47].Item2);
					bool flag2 = foundationCheckResult.SelectedEdgeIndex == num46 && foundationCheckResult.SelectedPositionIndex == num47;
					Rectangle element5 = new Rectangle
					{
						Width = 10.0,
						Height = 10.0,
						Fill = ((!flag2) ? Brushes.White : solidColorBrush5),
						Stroke = Brushes.Black,
						StrokeThickness = 1.0,
						Cursor = Cursors.Hand
					};
					Canvas.SetLeft(element5, num48 - 5.0);
					Canvas.SetTop(element5, num49 - 5.0);
					((Panel)PlanCanvas).Children.Add(element5);
					kwcxVcRN8Ue.Add(new dW6M9iDpupADAbRQLo8J
					{
						ScreenX = num48,
						ScreenY = num49,
						EdgeIndex = num46,
						PositionIndex = num47
					});
				}
			}
		}
	}

	private void Bw49z1u75kk(double double_14, double double_15, double double_16, double double_17, Brush brush_0, double double_18, Canvas canvas_0 = null)
	{
		((Panel)(canvas_0 ?? PlanCanvas)).Children.Add(new Line
		{
			X1 = double_14,
			Y1 = double_15,
			X2 = double_16,
			Y2 = double_17,
			Stroke = brush_0,
			StrokeThickness = double_18
		});
	}

	private void SM99z7aS5yr(double double_14, double double_15, string string_0, double double_16, Color color_0, bool bool_7 = false, double double_17 = 0.0, Canvas canvas_0 = null)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		object obj = canvas_0 ?? PlanCanvas;
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_16,
			Foreground = new SolidColorBrush(color_0)
		};
		if (double_17 != 0.0)
		{
			textBlock.LayoutTransform = new RotateTransform(double_17);
		}
		if (!bool_7)
		{
			Canvas.SetLeft(textBlock, double_14);
			Canvas.SetTop(textBlock, double_15);
		}
		else
		{
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, double_14 - desiredSize.Width / 2.0);
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, double_15 - desiredSize.Height / 2.0);
		}
		((Panel)obj).Children.Add(textBlock);
	}

	private void kmg9zOVXvCs(object sender, SizeChangedEventArgs e)
	{
		B939zEUURgg();
	}

	private void d089zqIPqKM(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)CheckPlanCanvas);
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = (position.X - QmBxVDpNF1S) / MfLxVvl7Phr;
		double num3 = (position.Y - P0pxVbWZtpy) / MfLxVvl7Phr;
		MfLxVvl7Phr *= num;
		if (!(MfLxVvl7Phr >= 0.1))
		{
			MfLxVvl7Phr = 0.1;
		}
		if (MfLxVvl7Phr > 50.0)
		{
			MfLxVvl7Phr = 50.0;
		}
		QmBxVDpNF1S = position.X - num2 * MfLxVvl7Phr;
		P0pxVbWZtpy = position.Y - num3 * MfLxVvl7Phr;
		B939zEUURgg();
		e.Handled = true;
	}

	private void WKY9zgj23D6(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		calxVhRdILf = true;
		MWdxVwWnUKB = e.GetPosition((IInputElement)CheckPlanCanvas);
		((UIElement)CheckPlanCanvas).CaptureMouse();
		e.Handled = true;
	}

	private void Olw9za63pxg(object sender, MouseButtonEventArgs e)
	{
		calxVhRdILf = false;
		((UIElement)CheckPlanCanvas).ReleaseMouseCapture();
		e.Handled = true;
	}

	private void jZL9zKUCxxH(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (calxVhRdILf)
		{
			Point position = e.GetPosition((IInputElement)CheckPlanCanvas);
			QmBxVDpNF1S += position.X - MWdxVwWnUKB.X;
			P0pxVbWZtpy += position.Y - MWdxVwWnUKB.Y;
			MWdxVwWnUKB = position;
			B939zEUURgg();
		}
	}

	private void B939zEUURgg()
	{
		//IL_2b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0939: Unknown result type (might be due to invalid IL or missing references)
		Canvas checkPlanCanvas = (Canvas)CheckPlanCanvas;
		if (checkPlanCanvas == null)
		{
			return;
		}
		checkPlanCanvas.Children.Clear();
		if (iMg9ztKLXSR == null)
		{
			return;
		}
		ObservableCollection<PileFootingPointResult> pileCheckResults = ((TinhmongcocViewModel)iMg9ztKLXSR).PileCheckResults;
		object obj;
		if (pileCheckResults == null)
		{
			obj = null;
		}
		else
		{
			obj = pileCheckResults.ToList();
			if (obj != null)
			{
				goto IL_2da6;
			}
		}
		obj = new List<PileFootingPointResult>();
		goto IL_2da6;
		IL_2dc1:
		object obj2;
		List<FoundationCheckResult> list = (List<FoundationCheckResult>)obj2;
		List<double> list2 = new List<double>();
		List<double> list3 = new List<double>();
		foreach (dynamic item5 in ((TinhmongcocViewModel)iMg9ztKLXSR).GridLinesX)
		{
			list2.Add((double)item5.Value);
		}
		foreach (dynamic item6 in ((TinhmongcocViewModel)iMg9ztKLXSR).GridLinesY)
		{
			list3.Add((double)item6.Value);
		}
		foreach (FoundationCheckResult item7 in list)
		{
			list2.Add(item7.X);
			list3.Add(item7.Y);
			List<(double, double)> list4 = item7.FoundationLayout?.SlabProfile;
			if (list4 == null)
			{
				continue;
			}
			foreach (var item8 in list4)
			{
				list2.Add(item7.X + item7.UserOffsetX + item8.Item1);
				list3.Add(item7.Y + item7.UserOffsetY + item8.Item2);
			}
		}
		List<PileFootingPointResult> list5;
		foreach (PileFootingPointResult item9 in list5)
		{
			list2.Add(item9.X);
			list3.Add(item9.Y);
		}
		foreach (dynamic etabsColumn in ((TinhmongcocViewModel)iMg9ztKLXSR).EtabsColumns)
		{
			list2.Add((double)etabsColumn.X);
			list3.Add((double)etabsColumn.Y);
		}
		if (((TinhmongcocViewModel)iMg9ztKLXSR).EtabsSlabs != null)
		{
			foreach (dynamic etabsSlab in ((TinhmongcocViewModel)iMg9ztKLXSR).EtabsSlabs)
			{
				try
				{
					List<(double, double)> list6 = (List<(double, double)>)etabsSlab.BoundaryPoints;
					if (list6 == null)
					{
						continue;
					}
					foreach (var item10 in list6)
					{
						list2.Add(item10.Item1);
						list3.Add(item10.Item2);
					}
				}
				catch
				{
				}
			}
		}
		if (!list2.Any() || !list3.Any())
		{
			return;
		}
		double actualWidth = checkPlanCanvas.ActualWidth;
		double actualHeight = checkPlanCanvas.ActualHeight;
		double wqTDtHhlob6 = 100.0;
		double num = 40.0;
		double nsqDtCklTTJ = 80.0;
		double num2 = 40.0;
		double num3 = actualWidth - wqTDtHhlob6 - num;
		double num4 = actualHeight - nsqDtCklTTJ - num2;
		if (!(num3 >= 50.0) || num4 < 50.0)
		{
			return;
		}
		double XCqDtUDtKAs = list2.Min();
		double num5 = list2.Max();
		double num6 = list3.Min();
		double esLDtiHsIJh = list3.Max();
		double num7 = num5 - XCqDtUDtKAs;
		double num8 = esLDtiHsIJh - num6;
		if (num7 < 0.001)
		{
			num7 = 1.0;
		}
		if (!(num8 >= 0.001))
		{
			num8 = 1.0;
		}
		if (!QY2xV3A9kfL)
		{
			Cr7xVZQcRGG = XCqDtUDtKAs;
			TDdxVPj1rDR = num5;
			U7UxVRGmSJr = num6;
			DYbxVJ3YywW = esLDtiHsIJh;
			QmBxVDpNF1S = 0.0;
			P0pxVbWZtpy = 0.0;
			MfLxVvl7Phr = 1.0;
			QY2xV3A9kfL = true;
		}
		double mjwDtL39VEL = Math.Min(num3 / num7, num4 / num8);
		j3exVB8S35d = (double num89) => QmBxVDpNF1S + (wqTDtHhlob6 + (num89 - XCqDtUDtKAs) * mjwDtL39VEL) * MfLxVvl7Phr;
		TUUxVGnXgkW = (double y) => P0pxVbWZtpy + (nsqDtCklTTJ + (esLDtiHsIJh - y) * mjwDtL39VEL) * MfLxVvl7Phr;
		Color color = Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		Color color2 = Color.FromArgb(180, 200, 200, 200);
		double num9 = 14.0;
		List<double> list7 = new List<double>();
		List<string> list8 = new List<string>();
		foreach (dynamic item11 in ((TinhmongcocViewModel)iMg9ztKLXSR).GridLinesX)
		{
			list7.Add((double)item11.Value);
			list8.Add((string)item11.Name);
		}
		List<double> list9 = new List<double>();
		List<string> jZTDteVaqF7 = new List<string>();
		foreach (dynamic item12 in ((TinhmongcocViewModel)iMg9ztKLXSR).GridLinesY)
		{
			list9.Add((double)item12.Value);
			jZTDteVaqF7.Add((string)item12.Name);
		}
		if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowGrid && list7.Count > 0 && list9.Count > 0)
		{
			double arg = list7.Min();
			double arg2 = list7.Max();
			double arg3 = list9.Min();
			double arg4 = list9.Max();
			for (int num10 = 0; num10 < list7.Count; num10++)
			{
				double num11 = j3exVB8S35d(list7[num10]);
				double num12 = TUUxVGnXgkW(arg4) - 30.0;
				double double_ = TUUxVGnXgkW(arg3) + 20.0;
				double num13 = num12 - 55.0;
				Bw49z1u75kk(num11, num13, num11, double_, new SolidColorBrush(color), 0.5, checkPlanCanvas);
				Ellipse element = new Ellipse
				{
					Width = num9 * 2.0,
					Height = num9 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element, num11 - num9);
				Canvas.SetTop(element, num13 - num9);
				checkPlanCanvas.Children.Add(element);
				SM99z7aS5yr(num11, num13, list8[num10], 10.0, Colors.White, bool_7: true, 0.0, checkPlanCanvas);
			}
			for (int num14 = 0; num14 < list9.Count; num14++)
			{
				double num15 = TUUxVGnXgkW(list9[num14]);
				double num16 = j3exVB8S35d(arg) - 30.0;
				double double_2 = j3exVB8S35d(arg2) + 20.0;
				double num17 = num16 - 50.0;
				Bw49z1u75kk(num17, num15, double_2, num15, new SolidColorBrush(color), 0.5, checkPlanCanvas);
				Ellipse element2 = new Ellipse
				{
					Width = num9 * 2.0,
					Height = num9 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element2, num17 - num9);
				Canvas.SetTop(element2, num15 - num9);
				checkPlanCanvas.Children.Add(element2);
				SM99z7aS5yr(num17, num15, jZTDteVaqF7[num14], 10.0, Colors.White, bool_7: true, 0.0, checkPlanCanvas);
			}
			if (list7.Count > 1)
			{
				double num18 = TUUxVGnXgkW(arg4) - 50.0;
				for (int num19 = 1; num19 < list7.Count; num19++)
				{
					double num20 = j3exVB8S35d(list7[num19 - 1]);
					double num21 = j3exVB8S35d(list7[num19]);
					double value = Math.Abs(list7[num19] - list7[num19 - 1]);
					if (Math.Abs(num21 - num20) >= 20.0)
					{
						Bw49z1u75kk(num20, num18, num21, num18, new SolidColorBrush(color2), 0.8, checkPlanCanvas);
						Bw49z1u75kk(num20, num18 - 4.0, num20, num18 + 4.0, new SolidColorBrush(color2), 0.8, checkPlanCanvas);
						Bw49z1u75kk(num21, num18 - 4.0, num21, num18 + 4.0, new SolidColorBrush(color2), 0.8, checkPlanCanvas);
						SM99z7aS5yr((num20 + num21) / 2.0, num18 - 12.0, $"{value:F2}m", 9.0, color2, bool_7: true, 0.0, checkPlanCanvas);
					}
				}
			}
			var list10 = (from a in list9.Select((double v, int idx) => new
				{
					V = v,
					N = jZTDteVaqF7[idx]
				})
				orderby a.V
				select a).ToList();
			if (list10.Count > 1)
			{
				double num22 = j3exVB8S35d(arg) - 50.0;
				for (int num23 = 1; num23 < list10.Count; num23++)
				{
					double num24 = TUUxVGnXgkW(list10[num23 - 1].V);
					double num25 = TUUxVGnXgkW(list10[num23].V);
					double value2 = Math.Abs(list10[num23].V - list10[num23 - 1].V);
					if (!(Math.Abs(num25 - num24) < 20.0))
					{
						Bw49z1u75kk(num22, num24, num22, num25, new SolidColorBrush(color2), 0.8, checkPlanCanvas);
						Bw49z1u75kk(num22 - 4.0, num24, num22 + 4.0, num24, new SolidColorBrush(color2), 0.8, checkPlanCanvas);
						Bw49z1u75kk(num22 - 4.0, num25, num22 + 4.0, num25, new SolidColorBrush(color2), 0.8, checkPlanCanvas);
						SM99z7aS5yr(num22 - 15.0, (num24 + num25) / 2.0, $"{value2:F2}m", 9.0, color2, bool_7: true, -90.0, checkPlanCanvas);
					}
				}
			}
		}
		if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowSlabs && ((TinhmongcocViewModel)iMg9ztKLXSR).EtabsSlabs != null)
		{
			SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(30, 100, 181, 246));
			SolidColorBrush stroke = new SolidColorBrush(Color.FromArgb(80, 100, 181, 246));
			foreach (dynamic etabsSlab2 in ((TinhmongcocViewModel)iMg9ztKLXSR).EtabsSlabs)
			{
				try
				{
					List<(double, double)> list11 = (List<(double, double)>)etabsSlab2.BoundaryPoints;
					if (list11 == null || list11.Count < 3)
					{
						continue;
					}
					Polygon polygon = new Polygon
					{
						Stroke = stroke,
						StrokeThickness = 1.0,
						Fill = fill
					};
					foreach (var item13 in list11)
					{
						polygon.Points.Add(new Point(j3exVB8S35d(item13.Item1), TUUxVGnXgkW(item13.Item2)));
					}
					checkPlanCanvas.Children.Add(polygon);
				}
				catch
				{
				}
			}
		}
		if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeams && ((TinhmongcocViewModel)iMg9ztKLXSR).EtabsBeams != null)
		{
			SolidColorBrush stroke2 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 183, 77));
			foreach (dynamic etabsBeam in ((TinhmongcocViewModel)iMg9ztKLXSR).EtabsBeams)
			{
				try
				{
					double arg5 = (double)etabsBeam.StartX;
					double arg6 = (double)etabsBeam.StartY;
					double arg7 = (double)etabsBeam.EndX;
					double arg8 = (double)etabsBeam.EndY;
					Line element3 = new Line
					{
						X1 = j3exVB8S35d(arg5),
						Y1 = TUUxVGnXgkW(arg6),
						X2 = j3exVB8S35d(arg7),
						Y2 = TUUxVGnXgkW(arg8),
						Stroke = stroke2,
						StrokeThickness = 3.0
					};
					checkPlanCanvas.Children.Add(element3);
				}
				catch
				{
				}
			}
		}
		if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeams && ((TinhmongcocViewModel)iMg9ztKLXSR).GradeBeams != null)
		{
			SolidColorBrush stroke3 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 152, 0));
			foreach (FoundationBeamItem b in ((TinhmongcocViewModel)iMg9ztKLXSR).GradeBeams)
			{
				double num26 = j3exVB8S35d(b.StartX);
				double num27 = TUUxVGnXgkW(b.StartY);
				double num28 = j3exVB8S35d(b.EndX);
				double num29 = TUUxVGnXgkW(b.EndY);
				Line element4 = new Line
				{
					X1 = num26,
					Y1 = num27,
					X2 = num28,
					Y2 = num29,
					Stroke = stroke3,
					StrokeThickness = 2.0,
					StrokeDashArray = new DoubleCollection { 4.0, 2.0 }
				};
				checkPlanCanvas.Children.Add(element4);
				if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamMark || ((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamSize)
				{
					double x = num28 - num26;
					double num30 = Math.Atan2(num29 - num27, x) * 180.0 / Math.PI;
					if (num30 > 90.0 || !(num30 >= -90.0))
					{
						num30 += 180.0;
						if (num30 > 180.0)
						{
							num30 -= 360.0;
						}
					}
					double num31 = num30 * Math.PI / 180.0;
					double double_3 = (num26 + num28) / 2.0 + 6.0 * Math.Sin(num31);
					double double_4 = (num27 + num29) / 2.0 - 6.0 * Math.Cos(num31);
					string text = "";
					if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamMark && !string.IsNullOrEmpty(b.Id))
					{
						text = text + b.Id + " ";
					}
					if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamSize && !string.IsNullOrEmpty(b.SectionName))
					{
						text = text + "(" + b.SectionName + ")";
					}
					text = text.Trim();
					if (!string.IsNullOrEmpty(text))
					{
						SM99z7aS5yr(double_3, double_4, text, 9.0, Colors.White, bool_7: true, num30, checkPlanCanvas);
					}
				}
				if (!((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamRebarLong && !((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamRebarStir)
				{
					continue;
				}
				FoundationBeamDesignRow foundationBeamDesignRow = ((TinhmongcocViewModel)iMg9ztKLXSR).GradeBeamDesignResults.FirstOrDefault((FoundationBeamDesignRow r) => r.Id == b.Id);
				if (foundationBeamDesignRow == null)
				{
					continue;
				}
				double x2 = num28 - num26;
				double num32 = Math.Atan2(num29 - num27, x2) * 180.0 / Math.PI;
				if (!(num32 <= 90.0) || num32 < -90.0)
				{
					num32 += 180.0;
					if (!(num32 <= 180.0))
					{
						num32 -= 360.0;
					}
				}
				double num33;
				double num34;
				if (!(Math.Abs(num32) <= 45.0) && Math.Abs(num32) < 135.0)
				{
					num33 = -1.0;
					num34 = 0.0;
				}
				else
				{
					num33 = 0.0;
					num34 = -1.0;
				}
				double num35 = 10.0;
				double num36 = 10.0;
				double num37 = 0.2;
				double num38 = num26 + (num28 - num26) * num37;
				double num39 = num27 + (num29 - num27) * num37;
				string text2 = Jhc9zkbIwb1(foundationBeamDesignRow.TopLeftRebar);
				if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamRebarLong && !string.IsNullOrEmpty(text2))
				{
					double double_5 = num38 - num33 * num36;
					double double_6 = num39 - num34 * num36;
					SM99z7aS5yr(double_5, double_6, text2, 8.5, wwE9zAEKRAr(text2), bool_7: true, num32, checkPlanCanvas);
				}
				string stirrupSupportRebar = foundationBeamDesignRow.StirrupSupportRebar;
				if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamRebarStir && !string.IsNullOrEmpty(stirrupSupportRebar))
				{
					double double_7 = num38 + num33 * num35;
					double double_8 = num39 + num34 * num35;
					SM99z7aS5yr(double_7, double_8, stirrupSupportRebar, 8.0, XAk9zFVHy1c(stirrupSupportRebar), bool_7: true, num32, checkPlanCanvas);
				}
				double num40 = 0.5;
				double num41 = num26 + (num28 - num26) * num40;
				double num42 = num27 + (num29 - num27) * num40;
				string text3 = Jhc9zkbIwb1(foundationBeamDesignRow.BottomRebar);
				if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamRebarLong && !string.IsNullOrEmpty(text3))
				{
					double double_9 = num41 + num33 * num35;
					double double_10 = num42 + num34 * num35;
					SM99z7aS5yr(double_9, double_10, text3, 8.5, wwE9zAEKRAr(text3), bool_7: true, num32, checkPlanCanvas);
				}
				string stirrupMidRebar = foundationBeamDesignRow.StirrupMidRebar;
				if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamRebarStir && !string.IsNullOrEmpty(stirrupMidRebar))
				{
					double double_11 = num41 - num33 * num36;
					double double_12 = num42 - num34 * num36;
					SM99z7aS5yr(double_11, double_12, stirrupMidRebar, 8.0, XAk9zFVHy1c(stirrupMidRebar), bool_7: true, num32, checkPlanCanvas);
				}
				double num43 = 0.8;
				double num44 = num26 + (num28 - num26) * num43;
				double num45 = num27 + (num29 - num27) * num43;
				string text4 = Jhc9zkbIwb1(foundationBeamDesignRow.TopRightRebar);
				if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamRebarLong && !string.IsNullOrEmpty(text4))
				{
					double double_13 = num44 - num33 * num36;
					double double_14 = num45 - num34 * num36;
					SM99z7aS5yr(double_13, double_14, text4, 8.5, wwE9zAEKRAr(text4), bool_7: true, num32, checkPlanCanvas);
				}
				string stirrupSupportRebar2 = foundationBeamDesignRow.StirrupSupportRebar;
				if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowBeamRebarStir && !string.IsNullOrEmpty(stirrupSupportRebar2))
				{
					double double_15 = num44 + num33 * num35;
					double double_16 = num45 + num34 * num35;
					SM99z7aS5yr(double_15, double_16, stirrupSupportRebar2, 8.0, XAk9zFVHy1c(stirrupSupportRebar2), bool_7: true, num32, checkPlanCanvas);
				}
			}
		}
		if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowColumns && ((TinhmongcocViewModel)iMg9ztKLXSR).EtabsColumns != null)
		{
			SolidColorBrush stroke4 = new SolidColorBrush(Color.FromRgb(245, 127, 23));
			SolidColorBrush fill2 = new SolidColorBrush(Color.FromArgb(40, 245, 127, 23));
			foreach (dynamic etabsColumn2 in ((TinhmongcocViewModel)iMg9ztKLXSR).EtabsColumns)
			{
				try
				{
					double num46 = j3exVB8S35d((double)etabsColumn2.X);
					double num47 = TUUxVGnXgkW((double)etabsColumn2.Y);
					double num48 = Math.Max((double)etabsColumn2.Width * mjwDtL39VEL * MfLxVvl7Phr, 6.0);
					double num49 = Math.Max((double)etabsColumn2.Height * mjwDtL39VEL * MfLxVvl7Phr, 6.0);
					double num50 = (double)etabsColumn2.Angle;
					Rectangle rectangle = new Rectangle
					{
						Width = num48,
						Height = num49,
						Stroke = stroke4,
						StrokeThickness = 1.2,
						Fill = fill2
					};
					Canvas.SetLeft(rectangle, num46 - num48 / 2.0);
					Canvas.SetTop(rectangle, num47 - num49 / 2.0);
					if (Math.Abs(num50) > 0.01)
					{
						rectangle.RenderTransform = new RotateTransform(num50, num48 / 2.0, num49 / 2.0);
					}
					checkPlanCanvas.Children.Add(rectangle);
				}
				catch
				{
				}
			}
		}
		SolidColorBrush stroke5 = new SolidColorBrush(Color.FromRgb(0, 151, 167));
		SolidColorBrush fill3 = new SolidColorBrush(Color.FromArgb(20, 0, 151, 167));
		SolidColorBrush stroke6 = new SolidColorBrush(Color.FromRgb(245, 127, 23));
		foreach (FoundationCheckResult item14 in list)
		{
			double double_17 = j3exVB8S35d(item14.X);
			double num51 = TUUxVGnXgkW(item14.Y);
			if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowColumns)
			{
				List<EtabsColumnReaction> list12 = new List<EtabsColumnReaction>();
				bool flag = item14.EtabsUniqueName != null && item14.EtabsUniqueName.StartsWith("W") && (item14.EtabsLabel == null || !item14.EtabsLabel.StartsWith("MG"));
				if (item14.SubColumns != null && item14.SubColumns.Count > 0 && !flag)
				{
					list12.AddRange(item14.SubColumns);
				}
				else
				{
					list12.Add(new EtabsColumnReaction
					{
						Label = item14.Label,
						X = item14.X,
						Y = item14.Y,
						ColWidth = item14.ColWidth,
						ColHeight = item14.ColHeight,
						Angle = item14.UserRotation
					});
				}
				foreach (EtabsColumnReaction item15 in list12)
				{
					double num52 = j3exVB8S35d(item15.X);
					double num53 = TUUxVGnXgkW(item15.Y);
					double num54 = ((item15.ColWidth <= 0.0) ? 300.0 : item15.ColWidth) / 1000.0;
					double num55 = ((item15.ColHeight <= 0.0) ? 300.0 : item15.ColHeight) / 1000.0;
					double num56 = Math.Max(num54 * mjwDtL39VEL * MfLxVvl7Phr, 6.0);
					double num57 = Math.Max(num55 * mjwDtL39VEL * MfLxVvl7Phr, 6.0);
					Rectangle rectangle2 = new Rectangle
					{
						Width = num56,
						Height = num57,
						Stroke = stroke6,
						StrokeThickness = 1.0,
						StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
					};
					Canvas.SetLeft(rectangle2, num52 - num56 / 2.0);
					Canvas.SetTop(rectangle2, num53 - num57 / 2.0);
					double angle = item15.Angle;
					if (!(Math.Abs(angle) <= 0.01))
					{
						rectangle2.RenderTransform = new RotateTransform(angle, num56 / 2.0, num57 / 2.0);
					}
					checkPlanCanvas.Children.Add(rectangle2);
				}
			}
			if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowSlabs && !((TinhmongcocViewModel)iMg9ztKLXSR).IsGroupSelectionMode && item14.FoundationLayout?.SlabProfile != null && item14.FoundationLayout.SlabProfile.Count >= 3)
			{
				Polygon polygon2 = new Polygon
				{
					Stroke = stroke5,
					StrokeThickness = 1.5,
					Fill = fill3
				};
				if (item14.IsGrouped)
				{
					polygon2.StrokeDashArray = new DoubleCollection { 4.0, 2.0 };
				}
				foreach (var item16 in item14.FoundationLayout.SlabProfile)
				{
					polygon2.Points.Add(new Point(j3exVB8S35d(item14.X + item14.UserOffsetX + item16.X), TUUxVGnXgkW(item14.Y + item14.UserOffsetY + item16.Y)));
				}
				checkPlanCanvas.Children.Add(polygon2);
			}
			if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowFoundationMark)
			{
				SM99z7aS5yr(double_17, num51 + 5.0, item14.Label, 10.0, Colors.Cyan, bool_7: true, 0.0, checkPlanCanvas);
			}
			if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowFoundationSize && item14.FoundationLayout != null && !(item14.FoundationLayout.LengthLd <= 0.0) && item14.FoundationLayout.WidthBd > 0.0)
			{
				SM99z7aS5yr(double_17, num51 + 18.0, $"{item14.FoundationLayout.LengthLd:F0}x{item14.FoundationLayout.WidthBd:F0}", 9.0, Colors.LightGray, bool_7: false, 0.0, checkPlanCanvas);
			}
			if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowCapRebarBot && (((TinhmongcocViewModel)iMg9ztKLXSR).CapStripDesignResults == null || ((TinhmongcocViewModel)iMg9ztKLXSR).CapStripDesignResults.Count == 0) && (!string.IsNullOrEmpty(item14.RebarX) || !string.IsNullOrEmpty(item14.RebarY)))
			{
				double num58 = num51 + 18.0;
				if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowFoundationSize && item14.FoundationLayout != null && !(item14.FoundationLayout.LengthLd <= 0.0) && item14.FoundationLayout.WidthBd > 0.0)
				{
					num58 += 12.0;
				}
				Color color_ = wwE9zAEKRAr(item14.RebarX);
				SM99z7aS5yr(double_17, num58, "B.X: " + item14.RebarX + " | B.Y: " + item14.RebarY, 9.0, color_, bool_7: true, 0.0, checkPlanCanvas);
			}
		}
		if ((((TinhmongcocViewModel)iMg9ztKLXSR).ShowCapRebarTop || ((TinhmongcocViewModel)iMg9ztKLXSR).ShowCapRebarBot) && ((TinhmongcocViewModel)iMg9ztKLXSR).CapStripDesignResults != null && ((TinhmongcocViewModel)iMg9ztKLXSR).CapStripDesignResults.Count > 0)
		{
			string gEfDt9Mg6tM = ((TinhmongcocViewModel)iMg9ztKLXSR).SelectedCheckStory;
			List<SlabDesignResult> list13 = ((TinhmongcocViewModel)iMg9ztKLXSR).CapStripDesignResults.Where((SlabDesignResult r) => r.StripData != null && (string.IsNullOrEmpty(gEfDt9Mg6tM) || r.StripData.Story == gEfDt9Mg6tM) && Math.Abs(r.StripData.StartX) + Math.Abs(r.StripData.StartY) + Math.Abs(r.StripData.EndX) + Math.Abs(r.StripData.EndY) > 0.001).ToList();
			if (list13.Count > 0)
			{
				List<IGrouping<string, SlabDesignResult>> list14 = (from r in list13
					group r by r.StripData.StripName).ToList();
				Color color3 = Color.FromArgb(120, 76, 175, 80);
				DoubleCollection strokeDashArray = new DoubleCollection { 4.0, 3.0 };
				foreach (IGrouping<string, SlabDesignResult> item17 in list14)
				{
					EtabsForceResult stripData = item17.First().StripData;
					double num59 = j3exVB8S35d(stripData.StartX);
					double num60 = TUUxVGnXgkW(stripData.StartY);
					double num61 = j3exVB8S35d(stripData.EndX);
					double num62 = TUUxVGnXgkW(stripData.EndY);
					Line element5 = new Line
					{
						X1 = num59,
						Y1 = num60,
						X2 = num61,
						Y2 = num62,
						Stroke = new SolidColorBrush(color3),
						StrokeThickness = 1.5,
						StrokeDashArray = strokeDashArray
					};
					checkPlanCanvas.Children.Add(element5);
					double x3 = num61 - num59;
					double num63 = Math.Atan2(num62 - num60, x3) * 180.0 / Math.PI;
					if (!(num63 <= 90.0) || num63 < -90.0)
					{
						num63 += 180.0;
						if (!(num63 <= 180.0))
						{
							num63 -= 360.0;
						}
					}
					int num64;
					double num65;
					if (Math.Abs(num63) <= 45.0)
					{
						num64 = 0;
					}
					else
					{
						num64 = ((Math.Abs(num63) < 135.0) ? 1 : 0);
						if (num64 != 0)
						{
							num65 = num63;
							goto IL_2343;
						}
					}
					num65 = num63;
					goto IL_2343;
					IL_2343:
					double double_18 = num65;
					double num66 = num63 * Math.PI / 180.0;
					double num67 = 0.0 - Math.Sin(num66);
					double num68 = Math.Cos(num66);
					double num69 = (num59 + num61) / 2.0;
					double num70 = (num60 + num62) / 2.0;
					if (num64 == 0)
					{
						num69 -= 28.0;
					}
					else
					{
						num70 -= 22.0;
					}
					SlabDesignResult slabDesignResult = (from r in item17
						where r.Location.Contains("Trên") || r.Location.Contains("Top")
						orderby r.As_req descending
						select r).FirstOrDefault();
					SlabDesignResult slabDesignResult2 = (from r in item17
						where r.Location.Contains("Dưới") || r.Location.Contains("Bot")
						orderby r.As_req descending
						select r).FirstOrDefault();
					double num71 = 10.0;
					double num72 = 10.0;
					string text5 = ((num64 != 0) ? "T.Y" : "T.X");
					string text6 = ((num64 == 0) ? "B.X" : "B.Y");
					if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowCapRebarTop && slabDesignResult != null && !string.IsNullOrEmpty(slabDesignResult.RebarLayout) && slabDesignResult.RebarLayout != "-")
					{
						double double_19 = num69 + num67 * num71;
						double double_20 = num70 + num68 * num71;
						string string_ = text5 + ": " + slabDesignResult.RebarLayout;
						SM99z7aS5yr(double_19, double_20, string_, 8.5, wwE9zAEKRAr(slabDesignResult.RebarLayout), bool_7: true, double_18, checkPlanCanvas);
					}
					if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowCapRebarBot && slabDesignResult2 != null && !string.IsNullOrEmpty(slabDesignResult2.RebarLayout) && slabDesignResult2.RebarLayout != "-")
					{
						double double_21 = num69 - num67 * num72;
						double double_22 = num70 - num68 * num72;
						string string_2 = text6 + ": " + slabDesignResult2.RebarLayout;
						SM99z7aS5yr(double_21, double_22, string_2, 8.5, wwE9zAEKRAr(slabDesignResult2.RebarLayout), bool_7: true, double_18, checkPlanCanvas);
					}
				}
			}
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(231, 76, 60));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(243, 156, 18));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromRgb(39, 174, 96));
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(Color.FromRgb(52, 152, 219));
		SolidColorBrush solidColorBrush5 = new SolidColorBrush(Color.FromRgb(149, 165, 166));
		SolidColorBrush solidColorBrush6 = new SolidColorBrush(Color.FromRgb(192, 57, 43));
		double num73 = ((((TinhmongcocViewModel)iMg9ztKLXSR).Pile != null && !(((TinhmongcocViewModel)iMg9ztKLXSR).Pile.Diameter <= 0.0)) ? (((TinhmongcocViewModel)iMg9ztKLXSR).Pile.Diameter / 1000.0) : 0.3);
		double num74 = Math.Max(4.0, num73 * mjwDtL39VEL * MfLxVvl7Phr / 2.0);
		if (((TinhmongcocViewModel)iMg9ztKLXSR).ShowCheckText)
		{
			foreach (PileFootingPointResult item18 in list5)
			{
				double num75 = j3exVB8S35d(item18.X);
				double num76 = TUUxVGnXgkW(item18.Y);
				bool flag2 = item18.StatusNho == "BỊ NHỔ";
				bool flag3 = item18.StatusCat == "KHÔNG ĐẠT";
				SolidColorBrush solidColorBrush7;
				SolidColorBrush fill4;
				if (flag2)
				{
					solidColorBrush7 = solidColorBrush6;
					fill4 = new SolidColorBrush(Color.FromArgb(120, 192, 57, 43));
				}
				else if (item18.RatioNen <= 1.0)
				{
					if (item18.RatioNen < 0.85)
					{
						if (item18.RatioNen < 0.7)
						{
							if (item18.RatioNen < 0.5)
							{
								solidColorBrush7 = solidColorBrush5;
								fill4 = new SolidColorBrush(Color.FromArgb(40, 149, 165, 166));
							}
							else
							{
								solidColorBrush7 = solidColorBrush4;
								fill4 = new SolidColorBrush(Color.FromArgb(60, 52, 152, 219));
							}
						}
						else
						{
							solidColorBrush7 = solidColorBrush3;
							fill4 = new SolidColorBrush(Color.FromArgb(80, 39, 174, 96));
						}
					}
					else
					{
						solidColorBrush7 = solidColorBrush2;
						fill4 = new SolidColorBrush(Color.FromArgb(100, 243, 156, 18));
					}
				}
				else
				{
					solidColorBrush7 = solidColorBrush;
					fill4 = new SolidColorBrush(Color.FromArgb(140, 231, 76, 60));
				}
				Ellipse element6 = new Ellipse
				{
					Width = num74 * 2.0,
					Height = num74 * 2.0,
					Stroke = solidColorBrush7,
					StrokeThickness = 1.5,
					Fill = fill4,
					ToolTip = (item18.Details ?? item18.DrawingText)
				};
				Canvas.SetLeft(element6, num75 - num74);
				Canvas.SetTop(element6, num76 - num74);
				checkPlanCanvas.Children.Add(element6);
				if (flag3 && !flag2)
				{
					Ellipse element7 = new Ellipse
					{
						Width = num74 * 2.0 + 6.0,
						Height = num74 * 2.0 + 6.0,
						Stroke = solidColorBrush,
						StrokeThickness = 1.5,
						StrokeDashArray = new DoubleCollection { 3.0, 2.0 },
						Fill = Brushes.Transparent
					};
					Canvas.SetLeft(element7, num75 - num74 - 3.0);
					Canvas.SetTop(element7, num76 - num74 - 3.0);
					checkPlanCanvas.Children.Add(element7);
					SM99z7aS5yr(num75 + num74, num76 + num74 - 4.0, "Q!", 8.0, Color.FromRgb(231, 76, 60), bool_7: false, 0.0, checkPlanCanvas);
				}
				string value3 = $"{item18.RatioNen * 100.0:F0}%";
				string text7 = $"{item18.PointName}\n{item18.NdMax + ((TinhmongcocViewModel)iMg9ztKLXSR).CheckWPile:F0}kN\n{value3}";
				TextBlock element8 = new TextBlock
				{
					Text = text7,
					FontSize = 9.0,
					Foreground = solidColorBrush7,
					TextAlignment = TextAlignment.Center,
					LineHeight = 12.0
				};
				Canvas.SetLeft(element8, num75 + num74 + 2.0);
				Canvas.SetTop(element8, num76 - num74);
				checkPlanCanvas.Children.Add(element8);
			}
		}
		int num77 = 0;
		int num78 = 0;
		int num79 = 0;
		int num80 = 0;
		int num81 = 0;
		int num82 = 0;
		int num83 = 0;
		foreach (PileFootingPointResult item19 in list5)
		{
			if (!(item19.StatusNho == "BỊ NHỔ"))
			{
				if (item19.RatioNen <= 1.0)
				{
					if (item19.RatioNen < 0.85)
					{
						if (item19.RatioNen < 0.7)
						{
							if (item19.RatioNen < 0.5)
							{
								num81++;
							}
							else
							{
								num80++;
							}
						}
						else
						{
							num79++;
						}
					}
					else
					{
						num78++;
					}
				}
				else
				{
					num77++;
				}
				if (item19.StatusCat == "KHÔNG ĐẠT")
				{
					num83++;
				}
			}
			else
			{
				num82++;
			}
		}
		int count = list5.Count;
		double num84 = actualWidth - 220.0;
		double num85 = 10.0;
		double num86 = 210.0;
		double height = 220.0;
		Rectangle element9 = new Rectangle
		{
			Width = num86,
			Height = height,
			Fill = new SolidColorBrush(Color.FromArgb(210, 30, 39, 50)),
			Stroke = new SolidColorBrush(Color.FromArgb(150, 100, 100, 100)),
			StrokeThickness = 1.0,
			RadiusX = 6.0,
			RadiusY = 6.0
		};
		Canvas.SetLeft(element9, num84);
		Canvas.SetTop(element9, num85);
		checkPlanCanvas.Children.Add(element9);
		TextBlock element10 = new TextBlock
		{
			Text = $"Hiệu suất ({count} cọc)",
			FontSize = 11.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = new SolidColorBrush(Colors.White)
		};
		Canvas.SetLeft(element10, num84 + 10.0);
		Canvas.SetTop(element10, 18.0);
		checkPlanCanvas.Children.Add(element10);
		(SolidColorBrush, string, string, int)[] array = new (SolidColorBrush, string, string, int)[7]
		{
			(solidColorBrush, "> 100%", "Vượt tải", num77),
			(solidColorBrush2, "85-100%", "Gần giới hạn", num78),
			(solidColorBrush3, "70-85%", "Tối ưu", num79),
			(solidColorBrush4, "50-70%", "Dư nhiều", num80),
			(solidColorBrush5, "< 50%", "Lãng phí", num81),
			(solidColorBrush6, "—", "Bị nhổ", num82),
			(solidColorBrush, "Q!", "Lỗi cắt", num83)
		};
		for (int num87 = 0; num87 < array.Length; num87++)
		{
			double num88 = num85 + 30.0 + (double)(num87 * 25);
			(SolidColorBrush, string, string, int) tuple = array[num87];
			SolidColorBrush item = tuple.Item1;
			string item2 = tuple.Item2;
			string item3 = tuple.Item3;
			int item4 = tuple.Item4;
			Ellipse element11 = new Ellipse
			{
				Width = 10.0,
				Height = 10.0,
				Fill = item
			};
			Canvas.SetLeft(element11, num84 + 10.0);
			Canvas.SetTop(element11, num88 + 2.0);
			checkPlanCanvas.Children.Add(element11);
			TextBlock element12 = new TextBlock
			{
				Text = item2,
				FontSize = 10.0,
				Foreground = item,
				FontWeight = FontWeights.SemiBold
			};
			Canvas.SetLeft(element12, num84 + 26.0);
			Canvas.SetTop(element12, num88);
			checkPlanCanvas.Children.Add(element12);
			TextBlock element13 = new TextBlock
			{
				Text = item3,
				FontSize = 10.0,
				Foreground = new SolidColorBrush(Color.FromRgb(180, 180, 180))
			};
			Canvas.SetLeft(element13, num84 + 86.0);
			Canvas.SetTop(element13, num88);
			checkPlanCanvas.Children.Add(element13);
			SolidColorBrush foreground = ((item4 <= 0) ? new SolidColorBrush(Color.FromRgb(80, 80, 80)) : item);
			TextBlock element14 = new TextBlock
			{
				Text = item4.ToString(),
				FontSize = 10.0,
				Foreground = foreground,
				FontWeight = FontWeights.Bold,
				TextAlignment = TextAlignment.Right,
				Width = 24.0
			};
			Canvas.SetLeft(element14, num84 + num86 - 36.0);
			Canvas.SetTop(element14, num88);
			checkPlanCanvas.Children.Add(element14);
		}
		return;
		IL_2da6:
		list5 = (List<PileFootingPointResult>)obj;
		ObservableCollection<FoundationCheckResult> modelFoundations = ((TinhmongcocViewModel)iMg9ztKLXSR).ModelFoundations;
		if (modelFoundations == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = modelFoundations.ToList();
			if (obj2 != null)
			{
				goto IL_2dc1;
			}
		}
		obj2 = new List<FoundationCheckResult>();
		goto IL_2dc1;
	}

	private void MEN9z4D7Fg2(object sender, SelectionChangedEventArgs e)
	{
		if (iMg9ztKLXSR != null && (sender as ComboBox)?.SelectedItem is string text && !string.IsNullOrEmpty(text))
		{
			((TinhmongcocViewModel)iMg9ztKLXSR).UEL9Y44QBuc(text);
			B939zEUURgg();
		}
	}

	private void ty29zo7BVPS(object sender, RoutedEventArgs e)
	{
		RebarConfigWindow rebarConfigWindow2 = new RebarConfigWindow();
		rebarConfigWindow2.Owner = this;
		rebarConfigWindow2.ShowDialog();
	}

	private string Jhc9zkbIwb1(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "";
		}
		int num = string_0.IndexOf('(');
		if (num <= 0)
		{
			return string_0;
		}
		return string_0.Substring(0, num).Trim();
	}

	private Color wwE9zAEKRAr(string string_0)
	{
		Match match = Regex.Match(string_0 ?? "", "d(\\d+)");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
		{
			return Color.FromRgb(0, 229, byte.MaxValue);
		}
		if (result <= 12)
		{
			return Color.FromRgb(64, 196, byte.MaxValue);
		}
		if (result > 14)
		{
			if (result > 16)
			{
				if (result <= 18)
				{
					return Color.FromRgb(160, 215, 50);
				}
				if (result > 20)
				{
					if (result <= 22)
					{
						return Color.FromRgb(byte.MaxValue, 165, 0);
					}
					if (result <= 25)
					{
						return Color.FromRgb(byte.MaxValue, 110, 0);
					}
					if (result <= 28)
					{
						return Color.FromRgb(byte.MaxValue, 70, 30);
					}
					return Color.FromRgb(220, 40, 40);
				}
				return Color.FromRgb(byte.MaxValue, 215, 0);
			}
			return Color.FromRgb(80, 200, 80);
		}
		return Color.FromRgb(0, 210, 180);
	}

	private Color XAk9zFVHy1c(string string_0)
	{
		Match match = Regex.Match(string_0 ?? "", "a(\\d+)");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
		{
			return Color.FromRgb(0, 229, byte.MaxValue);
		}
		if (result <= 60)
		{
			return Color.FromRgb(220, 40, 80);
		}
		if (result <= 80)
		{
			return Color.FromRgb(byte.MaxValue, 120, 0);
		}
		if (result > 100)
		{
			if (result <= 130)
			{
				return Color.FromRgb(160, 215, 50);
			}
			if (result > 160)
			{
				if (result <= 200)
				{
					return Color.FromRgb(0, 210, 180);
				}
				return Color.FromRgb(64, 196, byte.MaxValue);
			}
			return Color.FromRgb(80, 200, 80);
		}
		return Color.FromRgb(byte.MaxValue, 210, 0);
	}


	[CompilerGenerated]
	private void vXy9zYEivPi(object? sender, NotifyCollectionChangedEventArgs e)
	{
		G379zbQV7It();
	}

	[CompilerGenerated]
	private void Oif9zdfF1fy(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedCheckResult")
		{
			htD9z04fQ78();
			ADB9zu5B95N();
		}
		if (e.PropertyName == "ShowGrid" || e.PropertyName == "ShowBeams" || e.PropertyName == "ShowBeamMark" || e.PropertyName == "ShowBeamSize" || e.PropertyName == "ShowBeamRebar" || e.PropertyName == "ShowBeamRebarLong" || e.PropertyName == "ShowBeamRebarStir" || e.PropertyName == "GradeBeamsUpdated" || e.PropertyName == "ShowColumns" || e.PropertyName == "ShowSlabs" || e.PropertyName == "ShowFoundationMark" || e.PropertyName == "ShowCapRebar" || e.PropertyName == "ShowCapRebarTop" || e.PropertyName == "ShowCapRebarBot" || e.PropertyName == "IsGroupSelectionMode" || e.PropertyName == "ShowCheckText")
		{
			ADB9zu5B95N();
			B939zEUURgg();
		}
		if (e.PropertyName == "PileCheckResults")
		{
			QY2xV3A9kfL = false;
			B939zEUURgg();
		}
	}

	[CompilerGenerated]
	private void zqH9zpCVpLD()
	{
		G379zbQV7It();
		htD9z04fQ78();
		ADB9zu5B95N();
		B939zEUURgg();
	}

	internal static bool TMbP5A6LUAcLaZwBquxR()
	{
		return zHQPC26LHuc6vunKKwXI == null;
	}
}

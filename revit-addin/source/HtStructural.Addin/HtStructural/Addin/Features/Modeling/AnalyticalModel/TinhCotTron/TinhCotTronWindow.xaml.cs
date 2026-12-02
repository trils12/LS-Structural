using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTron;

public partial class TinhCotTronWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass52_0
	{
		public TinhCotTronWindow xGxvnt6oTu1;

		public double f9pvnz7LEQW;

		public double B0DvsVo6vRM;

		public double cNQvsnxdJfj;

		public double kn5vssvthf8;

		public double unfvsHRbryd;

		public CircularColumnPlanItem JDvvsUQuejI;

		private static _003C_003Ec__DisplayClass52_0 IUq6wqfztsWaa8siTthh;

		internal double HHdvnYjy7qw(double ex)
		{
			return f9pvnz7LEQW + (ex - B0DvsVo6vRM) * cNQvsnxdJfj;
		}

		internal double Rxvvnd5R72U(double ey)
		{
			return kn5vssvthf8 - (ey - unfvsHRbryd) * cNQvsnxdJfj;
		}

		internal bool EhOvnpvksc3(CircularColumnCheckItem r)
		{
			if (!(r.UniqueName == JDvvsUQuejI.UniqueName))
			{
				return false;
			}
			return r.Story == xGxvnt6oTu1.dxqmMhWZSC4.PlanViewStory;
		}

		internal static bool UvnP4xfzzhQhr9EDGroC()
		{
			return IUq6wqfztsWaa8siTthh == null;
		}
	}

	private readonly TinhCotTronViewModel dxqmMhWZSC4;

	private double wxXmMwPg4Na = 1.0;

	private double x98mMQvkK9r;

	private double qlpmM645Hgv;

	private Point bKnmMrxt3t0;

	private bool ENamMX9ow4j;

	private double LqamM0poH5r = -45.0;

	private double igwmM28SFa3 = 30.0;

	private double IDDmMfqHYf5 = 1.0;

	private double G4nmMInoKHj;

	private double nX6mMyIP67H;

	private Point TcGmMS3f7su;

	private bool aQSmMWWYOd7;

	private bool B6SmM83MiQ1;

	private PlanPoint3D TlxmM5I51dG = new PlanPoint3D(0.0, 0.0, 0.0);

	private double sPumMu81TU8 = 1.0;

	private double tfHmM1w2jej = -10.0;

	private double qbomM7tHLlT = 10.0;

	private double Co4mMO073lp = -10.0;

	private double nh6mMqehS4V = 10.0;

	private double iH2mMgBXgBH;

	private double c1rmMaT6jGs = 10.0;

	public static readonly DependencyProperty DjbmMK1fPiM;

	private bool vsJmMEOc6Jv;

	internal static object VAxneZ6Ruy9ZUqJLp5IM;

	public string PitchText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(DjbmMK1fPiM);
		}
		set
		{
			((DependencyObject)this).SetValue(DjbmMK1fPiM, (object)value);
		}
	}

	public static ConcreteGrade[] ConcreteGrades => (ConcreteGrade[])Enum.GetValues(typeof(ConcreteGrade));

	public static RebarGrade[] RebarGrades => (RebarGrade[])Enum.GetValues(typeof(RebarGrade));

	public TinhCotTronWindow(TinhCotTronViewModel tinhCotTronViewModel_1)
	{
		TinhCotTronWindow XqIvnOpLDr5 = this;
		dxqmMhWZSC4 = tinhCotTronViewModel_1;
		DataContext = tinhCotTronViewModel_1;
		InitializeComponent();
		dxqmMhWZSC4.OnPlanDetailItemSelected += cvvmMnAfO9v;
		dxqmMhWZSC4.On3DDetailItemSelected += nQ4mMsW4PAL;
		InputBindings.Add(new KeyBinding(tinhCotTronViewModel_1.CalculateCommand, new KeyGesture((Key)94)));
		tinhCotTronViewModel_1.RequestHideUI = () =>
		{
			((DispatcherObject)XqIvnOpLDr5).Dispatcher.Invoke((Action)(() =>
			{
				XqIvnOpLDr5.Hide();
			}));
		};
		tinhCotTronViewModel_1.RequestShowUI = () =>
		{
			((DispatcherObject)XqIvnOpLDr5).Dispatcher.BeginInvoke((DispatcherPriority)3, (Delegate)(Action)(() =>
			{
				XqIvnOpLDr5.Show();
				XqIvnOpLDr5.Topmost = true;
				XqIvnOpLDr5.Topmost = false;
				XqIvnOpLDr5.Activate();
				XqIvnOpLDr5.Focus();
				Keyboard.Focus(XqIvnOpLDr5);
			}));
		};
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			XqIvnOpLDr5.o9RmlyA8oW5();
			XqIvnOpLDr5.ngQmMxDhvLe();
		};
		tinhCotTronViewModel_1.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "DiagramPoints" || e.PropertyName == "CheckResults" || e.PropertyName == "SelectedCheckResult")
			{
				XqIvnOpLDr5.LfLmlWpw3WD();
				XqIvnOpLDr5.o9RmlyA8oW5();
				if (e.PropertyName == "SelectedCheckResult")
				{
					tinhCotTronViewModel_1.Selected3DColumn = tinhCotTronViewModel_1.SelectedCheckResult;
				}
				XqIvnOpLDr5.ngQmMxDhvLe();
			}
			if (e.PropertyName == "PlanColumnItems")
			{
				XqIvnOpLDr5.UZemltPtNZ9();
				XqIvnOpLDr5.ngQmMxDhvLe();
			}
			if (e.PropertyName == "Etabs3DModelData" || e.PropertyName == "Show3DSlabs" || e.PropertyName == "Show3DBeams" || e.PropertyName == "Show3DColumns" || e.PropertyName == "Show3DGrids" || e.PropertyName == "Show3DColorByFS" || e.PropertyName == "Show3DColumnAsLine" || e.PropertyName == "Selected3DColumn" || e.PropertyName == "Show3DLabel" || e.PropertyName == "Show3DSection" || e.PropertyName == "Show3DRebar" || e.PropertyName == "Show3DFS" || e.PropertyName == "Show3DSteelRatio")
			{
				if (e.PropertyName == "Etabs3DModelData")
				{
					XqIvnOpLDr5.TlxmM5I51dG = new PlanPoint3D(0.0, 0.0, 0.0);
				}
				XqIvnOpLDr5.ngQmMxDhvLe();
			}
			if (e.PropertyName == "Active3DGridName")
			{
				if (!string.IsNullOrEmpty(tinhCotTronViewModel_1.Active3DGridName))
				{
					XqIvnOpLDr5.igwmM28SFa3 = 0.0;
					if (!(tinhCotTronViewModel_1.Active3DGridDir == "X"))
					{
						XqIvnOpLDr5.LqamM0poH5r = 0.0;
					}
					else
					{
						XqIvnOpLDr5.LqamM0poH5r = -90.0;
					}
					((FrameworkElement)XqIvnOpLDr5.Canvas3D).Tag = XqIvnOpLDr5.LqamM0poH5r.ToString("F0");
					XqIvnOpLDr5.PitchText = XqIvnOpLDr5.igwmM28SFa3.ToString("F0");
				}
				XqIvnOpLDr5.ngQmMxDhvLe();
			}
		};
	}

	private void fr9mlILWYch(object sender, SizeChangedEventArgs e)
	{
		o9RmlyA8oW5();
	}

	private void o9RmlyA8oW5()
	{
		if (SectionCanvas == null)
		{
			return;
		}
		((Panel)SectionCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)SectionCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)SectionCanvas).ActualHeight;
		if (!(actualWidth >= 80.0) || !(actualHeight >= 80.0))
		{
			return;
		}
		double diameter = dxqmMhWZSC4.Diameter;
		double cover = dxqmMhWZSC4.Cover;
		double barDiameter = dxqmMhWZSC4.BarDiameter;
		int barCount = dxqmMhWZSC4.BarCount;
		if (diameter > 0.0 && barCount >= 6)
		{
			double num = diameter / 2.0;
			double num2 = num - cover - barDiameter / 2.0;
			double num3 = Math.Min((actualWidth - 60.0) / diameter, (actualHeight - 60.0) / diameter);
			double num4 = actualWidth / 2.0;
			double num5 = actualHeight / 2.0;
			SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(120, 120, 120));
			double num6 = num * num3 + 15.0;
			LIBml5coSCX((Canvas)SectionCanvas, num4, num5 + num6, num4, num5 - num6, brush_, 0.8, bool_5: true);
			KWHmlu6ZC06((Canvas)SectionCanvas, num4 + 3.0, num5 - num6 - 2.0, "Y", 8.0, Colors.Gray, HorizontalAlignment.Left);
			LIBml5coSCX((Canvas)SectionCanvas, num4 - num6, num5, num4 + num6, num5, brush_, 0.8, bool_5: true);
			KWHmlu6ZC06((Canvas)SectionCanvas, num4 + num6 + 2.0, num5 - 6.0, "X", 8.0, Colors.Gray, HorizontalAlignment.Left);
			Ellipse element = new Ellipse
			{
				Width = diameter * num3,
				Height = diameter * num3,
				Stroke = new SolidColorBrush(Color.FromRgb(0, 151, 167)),
				StrokeThickness = 2.5,
				Fill = new SolidColorBrush(Color.FromArgb(25, 0, 151, 167))
			};
			Canvas.SetLeft(element, num4 - num * num3);
			Canvas.SetTop(element, num5 - num * num3);
			((Panel)SectionCanvas).Children.Add(element);
			Ellipse ellipse = new Ellipse();
			ellipse.Width = num2 * 2.0 * num3;
			ellipse.Height = num2 * 2.0 * num3;
			ellipse.Stroke = new SolidColorBrush(Color.FromRgb(96, 125, 139));
			ellipse.StrokeThickness = 1.0;
			ellipse.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
			Ellipse element2 = ellipse;
			Canvas.SetLeft(element2, num4 - num2 * num3);
			Canvas.SetTop(element2, num5 - num2 * num3);
			((Panel)SectionCanvas).Children.Add(element2);
			double num7 = Math.Max(barDiameter * num3 / 2.0, 4.0);
			for (int i = 0; i < barCount; i++)
			{
				double num8 = Math.PI * 2.0 * (double)i / (double)barCount;
				double num9 = num4 + num2 * num3 * Math.Sin(num8);
				double num10 = num5 - num2 * num3 * Math.Cos(num8);
				Ellipse element3 = new Ellipse
				{
					Width = num7 * 2.0,
					Height = num7 * 2.0,
					Fill = new SolidColorBrush(Color.FromRgb(198, 40, 40)),
					Stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element3, num9 - num7);
				Canvas.SetTop(element3, num10 - num7);
				((Panel)SectionCanvas).Children.Add(element3);
			}
			KWHmlu6ZC06((Canvas)SectionCanvas, num4, num5 - num * num3 - 16.0, $"D={diameter:F0}", 10.0, Colors.White, HorizontalAlignment.Center);
			KWHmlu6ZC06((Canvas)SectionCanvas, num4, num5 + 4.0, $"{barCount}d{barDiameter:F0}", 9.0, Colors.LightGray, HorizontalAlignment.Center);
			KWHmlu6ZC06((Canvas)SectionCanvas, num4, num5 + 16.0, $"μ={dxqmMhWZSC4.SteelRatio:F2}%", 8.0, Colors.Gray, HorizontalAlignment.Center);
		}
	}

	private void hDxmlSudC6P(object sender, SizeChangedEventArgs e)
	{
		LfLmlWpw3WD();
	}

	private void LfLmlWpw3WD()
	{
		//IL_086d: Unknown result type (might be due to invalid IL or missing references)
		if (DiagramCanvas == null)
		{
			return;
		}
		((Panel)DiagramCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)DiagramCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)DiagramCanvas).ActualHeight;
		if (actualWidth < 100.0 || actualHeight < 100.0)
		{
			return;
		}
		List<InteractionCurvePoint> diagramPoints = dxqmMhWZSC4.DiagramPoints;
		ObservableCollection<CircularColumnCheckItem> checkResults = dxqmMhWZSC4.CheckResults;
		double WiZvnKYFgeI = 60.0;
		double num = 20.0;
		double p7bvno1jGAg = 20.0;
		double num2 = 40.0;
		double z9xvn4PHkOZ = actualWidth - WiZvnKYFgeI - num;
		double KxevnFSI3V0 = actualHeight - p7bvno1jGAg - num2;
		double mOFvnE94bsl = 1.0;
		double XoEvnkZfTN3 = 1.0;
		double num3 = 0.0;
		if (diagramPoints != null && diagramPoints.Count > 0)
		{
			mOFvnE94bsl = diagramPoints.Max((InteractionCurvePoint p) => p.M_kNm) * 1.15;
			XoEvnkZfTN3 = diagramPoints.Max((InteractionCurvePoint p) => p.N_kN) * 1.15;
			num3 = diagramPoints.Min((InteractionCurvePoint p) => p.N_kN) * 1.15;
		}
		if (checkResults != null && checkResults.Count > 0)
		{
			mOFvnE94bsl = Math.Max(mOFvnE94bsl, checkResults.Max((CircularColumnCheckItem r) => r.Mxy_star) * 1.15);
			XoEvnkZfTN3 = Math.Max(XoEvnkZfTN3, checkResults.Max((CircularColumnCheckItem r) => r.Nz) * 1.15);
			num3 = Math.Min(num3, checkResults.Min((CircularColumnCheckItem r) => r.Nz) * 1.15);
		}
		if (!(mOFvnE94bsl >= 10.0))
		{
			mOFvnE94bsl = 200.0;
		}
		if (!(XoEvnkZfTN3 >= 10.0))
		{
			XoEvnkZfTN3 = 2000.0;
		}
		double Ov1vnACPQfa = XoEvnkZfTN3 - num3;
		if (!(Ov1vnACPQfa >= 10.0))
		{
			Ov1vnACPQfa = XoEvnkZfTN3;
		}
		SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(96, 125, 139));
		LIBml5coSCX((Canvas)DiagramCanvas, WiZvnKYFgeI, p7bvno1jGAg, WiZvnKYFgeI, actualHeight - num2, brush_, 1.5);
		LIBml5coSCX((Canvas)DiagramCanvas, WiZvnKYFgeI, actualHeight - num2, actualWidth - num, actualHeight - num2, brush_, 1.5);
		double num4 = sQsmMJdbR9p(0.0);
		if (num4 > p7bvno1jGAg && !(num4 >= actualHeight - num2))
		{
			SolidColorBrush brush_2 = new SolidColorBrush(Color.FromRgb(66, 66, 66));
			LIBml5coSCX((Canvas)DiagramCanvas, WiZvnKYFgeI, num4, actualWidth - num, num4, brush_2, 1.0, bool_5: true);
			KWHmlu6ZC06((Canvas)DiagramCanvas, WiZvnKYFgeI - 5.0, num4, "0", 8.0, Colors.Gray, HorizontalAlignment.Right);
		}
		SolidColorBrush brush_3 = new SolidColorBrush(Color.FromRgb(55, 71, 79));
		for (int num5 = 1; num5 <= 4; num5++)
		{
			double num6 = num3 + Ov1vnACPQfa * (double)num5 / 5.0;
			double num7 = sQsmMJdbR9p(num6);
			if (num7 > p7bvno1jGAg && !(num7 >= actualHeight - num2))
			{
				LIBml5coSCX((Canvas)DiagramCanvas, WiZvnKYFgeI, num7, actualWidth - num, num7, brush_3, 0.5, bool_5: true);
				KWHmlu6ZC06((Canvas)DiagramCanvas, WiZvnKYFgeI - 5.0, num7, $"{num6:F0}", 8.0, Colors.Gray, HorizontalAlignment.Right);
			}
			double num8 = mOFvnE94bsl * (double)num5 / 5.0;
			double num9 = UMCmMR2dDkQ(num8);
			LIBml5coSCX((Canvas)DiagramCanvas, num9, p7bvno1jGAg, num9, actualHeight - num2, brush_3, 0.5, bool_5: true);
			KWHmlu6ZC06((Canvas)DiagramCanvas, num9, actualHeight - num2 + 5.0, $"{num8:F0}", 8.0, Colors.Gray, HorizontalAlignment.Center);


		}
		KWHmlu6ZC06((Canvas)DiagramCanvas, WiZvnKYFgeI + 5.0, p7bvno1jGAg - 5.0, "N (kN)", 9.0, Colors.Gray, HorizontalAlignment.Left);
		KWHmlu6ZC06((Canvas)DiagramCanvas, actualWidth - num, actualHeight - num2 + 22.0, "M (kNm)", 9.0, Colors.Gray, HorizontalAlignment.Right);
		if (diagramPoints != null && diagramPoints.Count > 1)
		{
			PointCollection pointCollection = new PointCollection();
			foreach (InteractionCurvePoint item in diagramPoints)
			{
				double num10 = UMCmMR2dDkQ(item.M_kNm);
				double num11 = sQsmMJdbR9p(item.N_kN);
				pointCollection.Add(new Point(num10, num11));
			}
			Polygon element = new Polygon
			{
				Points = pointCollection,
				Fill = new SolidColorBrush(Color.FromArgb(25, 0, 151, 167)),
				Stroke = Brushes.Transparent
			};
			((Panel)DiagramCanvas).Children.Add(element);
			Polyline element2 = new Polyline
			{
				Points = pointCollection,
				Stroke = new SolidColorBrush(Color.FromRgb(0, 151, 167)),
				StrokeThickness = 2.5,
				StrokeLineJoin = PenLineJoin.Round
			};
			((Panel)DiagramCanvas).Children.Add(element2);
		}
		if (checkResults != null && checkResults.Count > 0)
		{
			foreach (CircularColumnCheckItem item2 in checkResults)
			{
				double num12 = UMCmMR2dDkQ(item2.Mxy_star);
				double num13 = sQsmMJdbR9p(item2.Nz);
				bool num14 = dxqmMhWZSC4.SelectedCheckResult != null && item2.UniqueName == dxqmMhWZSC4.SelectedCheckResult.UniqueName && item2.Combo == dxqmMhWZSC4.SelectedCheckResult.Combo && item2.Station == dxqmMhWZSC4.SelectedCheckResult.Station;
				Color color = ((!item2.IsPass) ? Color.FromRgb(198, 40, 40) : Color.FromRgb(46, 125, 50));
				double num15 = (num14 ? 10 : 6);
				double opacity = ((!num14) ? 0.5 : 1.0);
				Ellipse ellipse = new Ellipse
				{
					Width = num15,
					Height = num15,
					Fill = new SolidColorBrush(color),
					Opacity = opacity
				};
				if (num14)
				{
					ellipse.Stroke = Brushes.White;
					ellipse.StrokeThickness = 2.0;
				}
				Canvas.SetLeft(ellipse, num12 - num15 / 2.0);
				Canvas.SetTop(ellipse, num13 - num15 / 2.0);
				((Panel)DiagramCanvas).Children.Add(ellipse);
				if (num14)
				{
					KWHmlu6ZC06((Canvas)DiagramCanvas, num12 + 8.0, num13 - 8.0, $"({item2.Mxy_star:F1}, {item2.Nz:F0})", 8.0, Colors.White, HorizontalAlignment.Left);
				}
			}
		}
		lXhml8jeuX9(UMCmMR2dDkQ(dxqmMhWZSC4.M0_kNm), sQsmMJdbR9p(0.0), $"M₀={dxqmMhWZSC4.M0_kNm:F1}", Colors.Cyan);
		lXhml8jeuX9(UMCmMR2dDkQ(dxqmMhWZSC4.Mb_kNm), sQsmMJdbR9p(dxqmMhWZSC4.Nb_kN), "Balanced", Color.FromRgb(byte.MaxValue, 193, 7));
		lXhml8jeuX9(UMCmMR2dDkQ(0.0), sQsmMJdbR9p(dxqmMhWZSC4.N0_kN), $"N₀={dxqmMhWZSC4.N0_kN:F0}", Colors.LightGreen);
		lXhml8jeuX9(UMCmMR2dDkQ(0.0), sQsmMJdbR9p(dxqmMhWZSC4.Nt_kN), $"Nt={dxqmMhWZSC4.Nt_kN:F0}", Colors.OrangeRed);
	
		double sQsmMJdbR9p(double double_15)
			{
				return p7bvno1jGAg + (XoEvnkZfTN3 - double_15) / Ov1vnACPQfa * KxevnFSI3V0;
			}
	
		double UMCmMR2dDkQ(double double_15)
			{
				return WiZvnKYFgeI + double_15 / mOFvnE94bsl * z9xvn4PHkOZ;
			}
	}

	private void lXhml8jeuX9(double double_15, double double_16, string string_0, Color color_0)
	{
		Ellipse element = new Ellipse
		{
			Width = 8.0,
			Height = 8.0,
			Fill = new SolidColorBrush(color_0),
			Stroke = Brushes.White,
			StrokeThickness = 1.5
		};
		Canvas.SetLeft(element, double_15 - 4.0);
		Canvas.SetTop(element, double_16 - 4.0);
		((Panel)DiagramCanvas).Children.Add(element);
		KWHmlu6ZC06((Canvas)DiagramCanvas, double_15 + 6.0, double_16 - 6.0, string_0, 8.0, color_0, HorizontalAlignment.Left);
	}

	private void LIBml5coSCX(Canvas canvas_0, double double_15, double double_16, double double_17, double double_18, Brush brush_0, double double_19, bool bool_5 = false)
	{
		Line line = new Line
		{
			X1 = double_15,
			Y1 = double_16,
			X2 = double_17,
			Y2 = double_18,
			Stroke = brush_0,
			StrokeThickness = double_19
		};
		if (bool_5)
		{
			line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
		}
		canvas_0.Children.Add(line);
	}

	private void KWHmlu6ZC06(Canvas canvas_0, double double_15, double double_16, string string_0, double double_17, Color color_0, HorizontalAlignment horizontalAlignment_0, double double_18 = 0.0)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_17,
			Foreground = new SolidColorBrush(color_0)
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		double height = desiredSize.Height;
		double length = double_15;
		if (horizontalAlignment_0 != HorizontalAlignment.Right)
		{
			if (horizontalAlignment_0 == HorizontalAlignment.Center)
			{
				length = double_15 - width / 2.0;
			}
		}
		else
		{
			length = double_15 - width;
		}
		if (double_18 != 0.0)
		{
			textBlock.RenderTransform = new RotateTransform(double_18, width / 2.0, height / 2.0);
		}
		Canvas.SetLeft(textBlock, length);
		Canvas.SetTop(textBlock, double_16);
		canvas_0.Children.Add(textBlock);
	}

	private void Wj1ml1cReJ8(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: FilterOptionItem dataContext } checkBox))
		{
			return;
		}
		DataGrid dataGrid = gp2ml74i7XC<DataGrid>((DependencyObject)(object)checkBox);
		if (dataGrid == null || !dataGrid.SelectedItems.Contains(dataContext))
		{
			return;
		}
		bool valueOrDefault = checkBox.IsChecked == true;
		foreach (FilterOptionItem selectedItem in dataGrid.SelectedItems)
		{
			selectedItem.IsSelected = valueOrDefault;
		}
	}

	private static T gp2ml74i7XC<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		DependencyObject parent = VisualTreeHelper.GetParent(dependencyObject_0);
		if (parent != null)
		{
			T val = (T)(object)((parent is T) ? parent : null);
			if (val == null)
			{
				return gp2ml74i7XC<T>(parent);
			}
			return val;
		}
		return default;
	}

	private void QqAmlqB1pcE(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		TcGmMS3f7su = e.GetPosition((IInputElement)Canvas3D);
		aQSmMWWYOd7 = true;
		((UIElement)Canvas3D).CaptureMouse();
	}

	private void nljmlgd4f5y(object sender, MouseButtonEventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (aQSmMWWYOd7)
		{
			aQSmMWWYOd7 = false;
			((UIElement)Canvas3D).ReleaseMouseCapture();
			Point position = e.GetPosition((IInputElement)Canvas3D);
			if (!(Math.Sqrt(Math.Pow(position.X - TcGmMS3f7su.X, 2.0) + Math.Pow(position.Y - TcGmMS3f7su.Y, 2.0)) >= 3.0))
			{
				sB7mMeT5uTZ(position);
			}
		}
	}

	private void fXKmla2Jh9W(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (aQSmMWWYOd7)
		{
			Point position = e.GetPosition((IInputElement)Canvas3D);
			double num = position.X - TcGmMS3f7su.X;
			double num2 = position.Y - TcGmMS3f7su.Y;
			LqamM0poH5r += num * 0.5;
			igwmM28SFa3 -= num2 * 0.5;
			if (!(igwmM28SFa3 <= 85.0))
			{
				igwmM28SFa3 = 85.0;
			}
			if (!(igwmM28SFa3 >= -85.0))
			{
				igwmM28SFa3 = -85.0;
			}
			TcGmMS3f7su = position;
			((FrameworkElement)Canvas3D).Tag = LqamM0poH5r.ToString("F0");
			PitchText = igwmM28SFa3.ToString("F0");
			ngQmMxDhvLe();
		}
		else if (B6SmM83MiQ1)
		{
			Point position2 = e.GetPosition((IInputElement)Canvas3D);
			double num3 = position2.X - TcGmMS3f7su.X;
			double num4 = position2.Y - TcGmMS3f7su.Y;
			G4nmMInoKHj += num3;
			nX6mMyIP67H += num4;
			TcGmMS3f7su = position2;
			ngQmMxDhvLe();
		}
	}

	private void oLcmlKP8ijY(object sender, MouseWheelEventArgs e)
	{
		double num = ((e.Delta <= 0) ? 0.85 : 1.15);
		IDDmMfqHYf5 *= num;
		if (!(IDDmMfqHYf5 >= 0.1))
		{
			IDDmMfqHYf5 = 0.1;
		}
		if (IDDmMfqHYf5 > 20.0)
		{
			IDDmMfqHYf5 = 20.0;
		}
		ngQmMxDhvLe();
	}

	private void AGrmlEmpysy(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		TcGmMS3f7su = e.GetPosition((IInputElement)Canvas3D);
		B6SmM83MiQ1 = true;
		((UIElement)Canvas3D).CaptureMouse();
	}

	private void vbOml4CHHZj(object sender, MouseButtonEventArgs e)
	{
		if (B6SmM83MiQ1)
		{
			B6SmM83MiQ1 = false;
			((UIElement)Canvas3D).ReleaseMouseCapture();
		}
	}

	private void rxTmloKKPeu(object sender, SizeChangedEventArgs e)
	{
		if (dxqmMhWZSC4.Etabs3DModelData != null)
		{
			E3MmMlCm51c(dxqmMhWZSC4.Etabs3DModelData);
		}
		ngQmMxDhvLe();
	}

	private void H6KmlkvofXA(object sender, SizeChangedEventArgs e)
	{
		UZemltPtNZ9();
	}

	private void UjDmlA6cAim(object sender, MouseWheelEventArgs e)
	{
		double num = ((e.Delta <= 0) ? 0.85 : 1.15);
		wxXmMwPg4Na *= num;
		if (!(wxXmMwPg4Na >= 0.1))
		{
			wxXmMwPg4Na = 0.1;
		}
		if (wxXmMwPg4Na > 30.0)
		{
			wxXmMwPg4Na = 30.0;
		}
		UZemltPtNZ9();
	}

	private void nEBmlFNLaxM(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		bKnmMrxt3t0 = e.GetPosition((IInputElement)PlanCanvas);
		ENamMX9ow4j = true;
		((UIElement)PlanCanvas).CaptureMouse();
	}

	private void c1xmlYcMA0n(object sender, MouseButtonEventArgs e)
	{
		if (ENamMX9ow4j)
		{
			ENamMX9ow4j = false;
			((UIElement)PlanCanvas).ReleaseMouseCapture();
		}
	}

	private void fpAmldktUhX(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (ENamMX9ow4j)
		{
			Point position = e.GetPosition((IInputElement)PlanCanvas);
			double num = position.X - bKnmMrxt3t0.X;
			double num2 = position.Y - bKnmMrxt3t0.Y;
			x98mMQvkK9r += num;
			qlpmM645Hgv += num2;
			bKnmMrxt3t0 = position;
			UZemltPtNZ9();
		}
	}

	private void tN9mlpBpqwR(object sender, MouseButtonEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass52_0 CS_0024_003C_003E8__locals15 = new _003C_003Ec__DisplayClass52_0();
		CS_0024_003C_003E8__locals15.xGxvnt6oTu1 = this;
		try
		{
			Point position = e.GetPosition((IInputElement)PlanCanvas);
			List<CircularColumnPlanItem> planColumnItems = dxqmMhWZSC4.PlanColumnItems;
			if (planColumnItems == null || planColumnItems.Count == 0)
			{
				return;
			}
			double actualWidth = ((FrameworkElement)PlanCanvas).ActualWidth;
			double actualHeight = ((FrameworkElement)PlanCanvas).ActualHeight;
			if (actualWidth < 100.0 || actualHeight < 100.0)
			{
				return;
			}
			double num = 80.0;
			double num2 = 40.0;
			double num3 = 60.0;
			double num4 = 40.0;
			double num5 = actualWidth - num - num2;
			double num6 = actualHeight - num3 - num4;
			double num7 = planColumnItems.Min((CircularColumnPlanItem c) => c.X);
			double num8 = planColumnItems.Max((CircularColumnPlanItem c) => c.X);
			double num9 = planColumnItems.Min((CircularColumnPlanItem c) => c.Y);
			double num10 = planColumnItems.Max((CircularColumnPlanItem c) => c.Y);
			double num11 = num8 - num7;
			double num12 = num10 - num9;
			if (!(num11 >= 0.1))
			{
				num11 = 1.0;
			}
			if (num12 < 0.1)
			{
				num12 = 1.0;
			}
			double val = num5 / num11;
			double val2 = num6 / num12;
			double num13 = Math.Min(val, val2) * 0.85;
			CS_0024_003C_003E8__locals15.cNQvsnxdJfj = num13 * wxXmMwPg4Na;
			double num14 = CS_0024_003C_003E8__locals15.cNQvsnxdJfj / 1000.0;
			CS_0024_003C_003E8__locals15.f9pvnz7LEQW = num + num5 / 2.0 + x98mMQvkK9r;
			CS_0024_003C_003E8__locals15.kn5vssvthf8 = num3 + num6 / 2.0 + qlpmM645Hgv;
			CS_0024_003C_003E8__locals15.B0DvsVo6vRM = (num7 + num8) / 2.0;
			CS_0024_003C_003E8__locals15.unfvsHRbryd = (num9 + num10) / 2.0;
			CS_0024_003C_003E8__locals15.JDvvsUQuejI = null;
			double num15 = 20.0;
			foreach (CircularColumnPlanItem item in planColumnItems)
			{
				double num16 = CS_0024_003C_003E8__locals15.HHdvnYjy7qw(item.X);
				double num17 = CS_0024_003C_003E8__locals15.Rxvvnd5R72U(item.Y);
				double num18 = Math.Max(item.D * num14, 12.0);
				double num19 = Math.Sqrt(Math.Pow(position.X - num16, 2.0) + Math.Pow(position.Y - num17, 2.0));
				if (num19 < num18 / 2.0 + 5.0 && num19 < num15)
				{
					num15 = num19;
					CS_0024_003C_003E8__locals15.JDvvsUQuejI = item;
				}
			}
			if (CS_0024_003C_003E8__locals15.JDvvsUQuejI == null)
			{
				dxqmMhWZSC4.SelectedCheckResult = null;
				dxqmMhWZSC4.ShowPlanDetailPanel = false;
			}
			else
			{
				CircularColumnCheckItem circularColumnCheckItem2 = dxqmMhWZSC4.CheckResults.FirstOrDefault((CircularColumnCheckItem r) => r.UniqueName == CS_0024_003C_003E8__locals15.JDvvsUQuejI.UniqueName && r.Story == CS_0024_003C_003E8__locals15.xGxvnt6oTu1.dxqmMhWZSC4.PlanViewStory);
				if (circularColumnCheckItem2 != null)
				{
					dxqmMhWZSC4.SelectedCheckResult = circularColumnCheckItem2;
				}
				else
				{
					dxqmMhWZSC4.SelectedCheckResult = null;
				}
				dxqmMhWZSC4.O9PmiU4FiRi(CS_0024_003C_003E8__locals15.JDvvsUQuejI.UniqueName);
				dxqmMhWZSC4.ShowPlanDetailPanel = true;
			}
			UZemltPtNZ9();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi chọn cột: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void UZemltPtNZ9()
	{
		if (PlanCanvas == null)
		{
			return;
		}
		((Panel)PlanCanvas).Children.Clear();
		List<CircularColumnPlanItem> planColumnItems = dxqmMhWZSC4.PlanColumnItems;
		if (planColumnItems == null || planColumnItems.Count == 0)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)PlanCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PlanCanvas).ActualHeight;
		if (!(actualWidth >= 100.0) || !(actualHeight >= 100.0))
		{
			return;
		}
		double num = 80.0;
		double num2 = 40.0;
		double num3 = 60.0;
		double num4 = 40.0;
		double num5 = actualWidth - num - num2;
		double num6 = actualHeight - num3 - num4;
		double num7 = planColumnItems.Min((CircularColumnPlanItem c) => c.X);
		double num8 = planColumnItems.Max((CircularColumnPlanItem c) => c.X);
		double num9 = planColumnItems.Min((CircularColumnPlanItem c) => c.Y);
		double num10 = planColumnItems.Max((CircularColumnPlanItem c) => c.Y);
		double num11 = num8 - num7;
		double num12 = num10 - num9;
		if (num11 < 0.1)
		{
			num11 = 1.0;
		}
		if (!(num12 >= 0.1))
		{
			num12 = 1.0;
		}
		double val = num5 / num11;
		double val2 = num6 / num12;
		double num13 = Math.Min(val, val2) * 0.85;
		double nhAvsifWiuS = num13 * wxXmMwPg4Na;
		double GP7vsL9JKJK = num + num5 / 2.0 + x98mMQvkK9r;
		double FGSvseG8Zel = num3 + num6 / 2.0 + qlpmM645Hgv;
		double mb3vsCGnqUe = (num7 + num8) / 2.0;
		double AdVvslCfU9T = (num9 + num10) / 2.0;
		SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(55, 65, 75));
		Color color_ = Color.FromRgb(120, 140, 160);
		Color color = Color.FromRgb(180, 200, 220);
		double num14 = 12.0;
		List<double> list_ = (from v in planColumnItems.Select((CircularColumnPlanItem c) => c.X).Distinct()
			orderby v
			select v).ToList();
		List<double> list_2 = (from v in planColumnItems.Select((CircularColumnPlanItem c) => c.Y).Distinct()
			orderby v
			select v).ToList();
		List<double> list = ((dxqmMhWZSC4.GridXs == null || dxqmMhWZSC4.GridXs.Count <= 0) ? bN7mMUmO4ng(list_, 0.05) : dxqmMhWZSC4.GridXs);
		List<double> list2 = ((dxqmMhWZSC4.GridYs == null || dxqmMhWZSC4.GridYs.Count <= 0) ? bN7mMUmO4ng(list_2, 0.05) : dxqmMhWZSC4.GridYs);
		double num15 = num3 - 35.0;
		double num16 = num - 40.0;
		if (dxqmMhWZSC4.ShowPlanGrid)
		{
			for (int num17 = 0; num17 < list.Count; num17++)
			{
				double num18 = udImMDkEYnV(list[num17]);
				string string_ = ((dxqmMhWZSC4.GridXNames != null && num17 < dxqmMhWZSC4.GridXNames.Count) ? dxqmMhWZSC4.GridXNames[num17] : (num17 + 1).ToString());
				MjimMLK2n3L(num18, num15, string_, color_);
				double double_ = num15 + num14;
				Na5mMiSi93f((Canvas)PlanCanvas, num18, double_, num18, actualHeight - num4 + 10.0, brush_, 0.5, bool_5: true);
			}
			for (int num19 = 0; num19 < list2.Count; num19++)
			{
				double num20 = uPcmMbuIPCE(list2[num19]);
				string string_2 = ((dxqmMhWZSC4.GridYNames != null && num19 < dxqmMhWZSC4.GridYNames.Count) ? dxqmMhWZSC4.GridYNames[num19] : ((char)(65 + num19)).ToString());
				MjimMLK2n3L(num16, num20, string_2, color_);
				double double_2 = num16 + num14;
				Na5mMiSi93f((Canvas)PlanCanvas, double_2, num20, actualWidth - num2 + 10.0, num20, brush_, 0.5, bool_5: true);


			}
		}
		if (dxqmMhWZSC4.ShowPlanDim && list.Count > 1)
		{
			double num21 = num15 + num14 + 10.0;
			for (int num22 = 1; num22 < list.Count; num22++)
			{
				double num23 = udImMDkEYnV(list[num22 - 1]);
				double num24 = udImMDkEYnV(list[num22]);
				double value = Math.Abs(list[num22] - list[num22 - 1]);
				if (!(Math.Abs(num24 - num23) < 20.0))
				{
					Na5mMiSi93f((Canvas)PlanCanvas, num23, num21, num24, num21, new SolidColorBrush(color), 0.8);
					Na5mMiSi93f((Canvas)PlanCanvas, num23, num21 - 4.0, num23, num21 + 4.0, new SolidColorBrush(color), 0.8);
					Na5mMiSi93f((Canvas)PlanCanvas, num24, num21 - 4.0, num24, num21 + 4.0, new SolidColorBrush(color), 0.8);
					c86mMC7pptS((num23 + num24) / 2.0, num21 - 12.0, $"{value:F2}m", 9.0, color, bool_5: true);
				}
			}
		}
		if (dxqmMhWZSC4.ShowPlanDim && list2.Count > 1)
		{
			double num25 = num16 + num14 + 10.0;
			for (int num26 = 1; num26 < list2.Count; num26++)
			{
				double num27 = uPcmMbuIPCE(list2[num26 - 1]);
				double num28 = uPcmMbuIPCE(list2[num26]);
				double value2 = Math.Abs(list2[num26] - list2[num26 - 1]);
				if (!(Math.Abs(num27 - num28) < 20.0))
				{
					Na5mMiSi93f((Canvas)PlanCanvas, num25, num28, num25, num27, new SolidColorBrush(color), 0.8);
					Na5mMiSi93f((Canvas)PlanCanvas, num25 - 4.0, num27, num25 + 4.0, num27, new SolidColorBrush(color), 0.8);
					Na5mMiSi93f((Canvas)PlanCanvas, num25 - 4.0, num28, num25 + 4.0, num28, new SolidColorBrush(color), 0.8);
					c86mMC7pptS(num25 - 8.0, (num27 + num28) / 2.0, $"{value2:F2}m", 9.0, color, bool_5: true, 90.0);
				}
			}
		}
		double num29 = nhAvsifWiuS / 1000.0;
		double val3 = 12.0;
		foreach (CircularColumnPlanItem item in planColumnItems)
		{
			double num30 = udImMDkEYnV(item.X);
			double num31 = uPcmMbuIPCE(item.Y);
			double num32 = Math.Max(item.D * num29, val3);
			Color color2;
			if (item.IsPass)
			{
				color2 = ((!item.IsOverSteelRatio) ? Color.FromArgb(180, 46, 125, 50) : Color.FromArgb(180, byte.MaxValue, 152, 0));
			}
			else
			{
				color2 = Color.FromArgb(180, 198, 40, 40);
			}
			bool flag = dxqmMhWZSC4.SelectedCheckResult != null && item.UniqueName == dxqmMhWZSC4.SelectedCheckResult.UniqueName;
			Ellipse element = new Ellipse
			{
				Width = num32,
				Height = num32,
				Fill = new SolidColorBrush(color2),
				Stroke = (flag ? new SolidColorBrush(Color.FromRgb(byte.MaxValue, 152, 0)) : new SolidColorBrush(Color.FromRgb(180, 200, 220))),
				StrokeThickness = (flag ? 3.0 : 1.2)
			};
			Canvas.SetLeft(element, num30 - num32 / 2.0);
			Canvas.SetTop(element, num31 - num32 / 2.0);
			((Panel)PlanCanvas).Children.Add(element);
			double num33 = num31 + num32 / 2.0 + dxqmMhWZSC4.PlanTextOffset;
			List<string> list3 = new List<string>();
			if (dxqmMhWZSC4.ShowPlanGroup)
			{
				list3.Add(item.UniqueName);
			}
			if (dxqmMhWZSC4.ShowPlanLabel)
			{
				list3.Add(item.Label);
			}
			if (dxqmMhWZSC4.ShowPlanSection)
			{
				list3.Add(item.SectionDisplay);
			}
			if (dxqmMhWZSC4.ShowPlanRebar)
			{
				list3.Add(item.RebarDisplay);
			}
			if (dxqmMhWZSC4.ShowPlanFS)
			{
				list3.Add($"FS={item.FS:F2}");
			}
			if (dxqmMhWZSC4.ShowPlanSteelRatio)
			{
				list3.Add($"μ={item.SteelRatio:F2}%");
			}
			Color color3 = (item.IsPass ? Color.FromRgb(160, 210, 160) : Color.FromRgb(byte.MaxValue, 130, 130));
			for (int num34 = 0; num34 < list3.Count; num34++)
			{
				c86mMC7pptS(num30, num33 + (double)(num34 * 12), list3[num34], 8.5, (num34 == 0) ? Colors.White : color3, num34 == 0);
			}
		}
		c86mMC7pptS(actualWidth - 50.0, actualHeight - 15.0, $"×{wxXmMwPg4Na:F1}", 8.0, Color.FromRgb(100, 120, 140));
	
		double udImMDkEYnV(double num35)
				{
					return GP7vsL9JKJK + (num35 - mb3vsCGnqUe) * nhAvsifWiuS;
				}
	
		double uPcmMbuIPCE(double num35)
				{
					return FGSvseG8Zel - (num35 - AdVvslCfU9T) * nhAvsifWiuS;
				}
	}

	private void AKGmlzR7XVy(object sender, SizeChangedEventArgs e)
	{
		cvvmMnAfO9v();
	}

	private void ai5mMVqZq6H(object sender, SizeChangedEventArgs e)
	{
		nQ4mMsW4PAL();
	}

	private void cvvmMnAfO9v()
	{
		dbGmMHxEqiM((Canvas)PlanDetailSectionCanvas, dxqmMhWZSC4.SelectedPlanDetailItem);
	}

	private void nQ4mMsW4PAL()
	{
		dbGmMHxEqiM((Canvas)Plan3DDetailSectionCanvas, dxqmMhWZSC4.Selected3DPlanDetailItem);
	}

	private void dbGmMHxEqiM(Canvas canvas_0, CircularColumnCheckItem circularColumnCheckItem_0)
	{
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		if (canvas_0 == null)
		{
			return;
		}
		canvas_0.Children.Clear();
		if (circularColumnCheckItem_0 == null)
		{
			return;
		}
		double actualWidth = canvas_0.ActualWidth;
		double actualHeight = canvas_0.ActualHeight;
		if (!(actualWidth >= 50.0) || actualHeight < 50.0)
		{
			return;
		}
		double result = 600.0;
		if (circularColumnCheckItem_0.SectionDisplay.StartsWith("D"))
		{
			double.TryParse(circularColumnCheckItem_0.SectionDisplay.Replace("D", ""), out result);
		}
		double cover = dxqmMhWZSC4.Cover;
		double barDiameter = circularColumnCheckItem_0.BarDiameter;
		int barCount = circularColumnCheckItem_0.BarCount;
		if (result > 0.0 && barCount >= 6)
		{
			double num = result / 2.0;
			double num2 = num - cover - barDiameter / 2.0;
			double num3 = Math.Min((actualWidth - 40.0) / result, (actualHeight - 40.0) / result);
			double num4 = actualWidth / 2.0;
			double num5 = actualHeight / 2.0;
			Ellipse element = new Ellipse
			{
				Width = result * num3,
				Height = result * num3,
				Stroke = new SolidColorBrush(Color.FromRgb(0, 151, 167)),
				StrokeThickness = 2.0,
				Fill = new SolidColorBrush(Color.FromArgb(20, 0, 151, 167))
			};
			Canvas.SetLeft(element, num4 - num * num3);
			Canvas.SetTop(element, num5 - num * num3);
			canvas_0.Children.Add(element);
			Ellipse ellipse = new Ellipse();
			ellipse.Width = num2 * 2.0 * num3;
			ellipse.Height = num2 * 2.0 * num3;
			ellipse.Stroke = new SolidColorBrush(Color.FromRgb(96, 125, 139));
			ellipse.StrokeThickness = 0.8;
			ellipse.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
			Ellipse element2 = ellipse;
			Canvas.SetLeft(element2, num4 - num2 * num3);
			Canvas.SetTop(element2, num5 - num2 * num3);
			canvas_0.Children.Add(element2);
			double num6 = Math.Max(barDiameter * num3 / 2.0, 3.5);
			for (int i = 0; i < barCount; i++)
			{
				double num7 = Math.PI * 2.0 * (double)i / (double)barCount;
				double num8 = num4 + num2 * num3 * Math.Sin(num7);
				double num9 = num5 - num2 * num3 * Math.Cos(num7);
				Ellipse element3 = new Ellipse
				{
					Width = num6 * 2.0,
					Height = num6 * 2.0,
					Fill = new SolidColorBrush(Color.FromRgb(198, 40, 40)),
					Stroke = Brushes.White,
					StrokeThickness = 0.8
				};
				Canvas.SetLeft(element3, num8 - num6);
				Canvas.SetTop(element3, num9 - num6);
				canvas_0.Children.Add(element3);
			}
			TextBlock textBlock = new TextBlock
			{
				Text = $"{barCount}d{barDiameter:F0} (As={circularColumnCheckItem_0.AsProvided:F1}cm²)",
				FontSize = 9.5,
				Foreground = Brushes.White,
				FontWeight = FontWeights.SemiBold
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, (actualWidth - desiredSize.Width) / 2.0);
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, actualHeight - desiredSize.Height - 5.0);
			canvas_0.Children.Add(textBlock);
		}
	}

	private List<double> bN7mMUmO4ng(List<double> list_0, double double_15)
	{
		List<double> list = new List<double>();
		foreach (double item in list_0)
		{
			if (list.Count == 0 || Math.Abs(item - list.Last()) > double_15)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void MjimMLK2n3L(double double_15, double double_16, string string_0, Color color_0)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		double num = 12.0;
		Ellipse element = new Ellipse
		{
			Width = 24.0,
			Height = 24.0,
			Stroke = new SolidColorBrush(color_0),
			StrokeThickness = 1.5,
			Fill = Brushes.Transparent
		};
		Canvas.SetLeft(element, double_15 - num);
		Canvas.SetTop(element, double_16 - num);
		((Panel)PlanCanvas).Children.Add(element);
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = 10.0,
			Foreground = new SolidColorBrush(color_0),
			FontWeight = FontWeights.Bold
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, double_15 - desiredSize.Width / 2.0);
		desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, double_16 - desiredSize.Height / 2.0);
		((Panel)PlanCanvas).Children.Add(textBlock);
	}

	private void c86mMC7pptS(double double_15, double double_16, string string_0, double double_17, Color color_0, bool bool_5 = false, double double_18 = 0.0)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_17,
			Foreground = new SolidColorBrush(color_0),
			FontWeight = ((!bool_5) ? FontWeights.Normal : FontWeights.SemiBold)
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		double height = desiredSize.Height;
		if (double_18 != 0.0)
		{
			textBlock.RenderTransform = new RotateTransform(double_18, width / 2.0, height / 2.0);
		}
		Canvas.SetLeft(textBlock, double_15 - width / 2.0);
		Canvas.SetTop(textBlock, double_16 - height / 2.0);
		((Panel)PlanCanvas).Children.Add(textBlock);
	}

	private void Na5mMiSi93f(Canvas canvas_0, double double_15, double double_16, double double_17, double double_18, Brush brush_0, double double_19, bool bool_5 = false)
	{
		Line line = new Line
		{
			X1 = double_15,
			Y1 = double_16,
			X2 = double_17,
			Y2 = double_18,
			Stroke = brush_0,
			StrokeThickness = double_19
		};
		if (bool_5)
		{
			line.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 3.0 });
		}
		canvas_0.Children.Add(line);
	}

	private void sB7mMeT5uTZ(Point point_2)
	{
		try
		{
			_ = (from p in ((Panel)Canvas3D).Children.OfType<Polygon>()
				where p.Cursor == Cursors.Hand && p.IsMouseOver
				select p).ToList().Count;
		}
		catch
		{
		}
	}

	private void E3MmMlCm51c(EtabsExportData etabsExportData_0)
	{
		if (etabsExportData_0 == null || etabsExportData_0.Frames == null || etabsExportData_0.Frames.Count == 0)
		{
			return;
		}
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		List<double> list3 = new List<double>();
		foreach (EtabsFrameInfo frame in etabsExportData_0.Frames)
		{
			list.Add(frame.X1);
			list.Add(frame.X2);
			list2.Add(frame.Y1);
			list2.Add(frame.Y2);
			list3.Add(frame.Z1);
			list3.Add(frame.Z2);
		}
		if (list.Count != 0)
		{
			tfHmM1w2jej = list.Min();
			qbomM7tHLlT = list.Max();
			Co4mMO073lp = list2.Min();
			nh6mMqehS4V = list2.Max();
			iH2mMgBXgBH = list3.Min();
			c1rmMaT6jGs = list3.Max();
			TlxmM5I51dG = new PlanPoint3D((tfHmM1w2jej + qbomM7tHLlT) / 2.0, (Co4mMO073lp + nh6mMqehS4V) / 2.0, (iH2mMgBXgBH + c1rmMaT6jGs) / 2.0);
			double val = qbomM7tHLlT - tfHmM1w2jej;
			double val2 = nh6mMqehS4V - Co4mMO073lp;
			double val3 = c1rmMaT6jGs - iH2mMgBXgBH;
			double num = Math.Max(val, Math.Max(val2, val3));
			if (!(num >= 0.001))
			{
				num = 1.0;
			}
			double num2 = ((FrameworkElement)Canvas3D).ActualWidth;
			double num3 = ((FrameworkElement)Canvas3D).ActualHeight;
			if (!(num2 >= 50.0))
			{
				num2 = 500.0;
			}
			if (!(num3 >= 50.0))
			{
				num3 = 500.0;
			}
			sPumMu81TU8 = Math.Min(num2, num3) / num * 0.65;
		}
	}

	private PlanPoint3D usYmMMKOoWg(PlanPoint3D planPoint3D_1, double double_15, double double_16, PlanPoint3D planPoint3D_2)
	{
		double num = planPoint3D_1.X - planPoint3D_2.X;
		double num2 = planPoint3D_1.Y - planPoint3D_2.Y;
		double num3 = planPoint3D_1.Z - planPoint3D_2.Z;
		double num4 = double_15 * Math.PI / 180.0;
		double num5 = Math.Cos(num4);
		double num6 = Math.Sin(num4);
		double num7 = num * num5 - num2 * num6;
		double num8 = num * num6 + num2 * num5;
		double num9 = num3;
		double num10 = double_16 * Math.PI / 180.0;
		double num11 = Math.Cos(num10);
		double num12 = Math.Sin(num10);
		double num13 = num8 * num11 - num9 * num12;
		double num14 = num8 * num12 + num9 * num11;
		return new PlanPoint3D(num7 + planPoint3D_2.X, num13 + planPoint3D_2.Y, num14 + planPoint3D_2.Z);
	}

	private Point sF3mM9OHJGA(PlanPoint3D planPoint3D_1, double double_15, double double_16, double double_17, double double_18, double double_19)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		double num = double_15 / 2.0 + (planPoint3D_1.X - TlxmM5I51dG.X) * double_17 + double_18;
		double num2 = double_16 / 2.0 - (planPoint3D_1.Z - TlxmM5I51dG.Z) * double_17 + double_19;
		return new Point(num, num2);
	}

	private void ngQmMxDhvLe()
	{
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		if (Canvas3D == null)
		{
			return;
		}
		((Panel)Canvas3D).Children.Clear();
		if (dxqmMhWZSC4.Etabs3DModelData == null)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)Canvas3D).ActualWidth;
		double actualHeight = ((FrameworkElement)Canvas3D).ActualHeight;
		if (actualWidth < 50.0 || actualHeight < 50.0)
		{
			return;
		}
		if (TlxmM5I51dG.X == 0.0 && TlxmM5I51dG.Y == 0.0 && TlxmM5I51dG.Z == 0.0)
		{
			E3MmMlCm51c(dxqmMhWZSC4.Etabs3DModelData);
		}
		double double_ = sPumMu81TU8 * IDDmMfqHYf5;
		List<PlanDrawingShape> list = new List<PlanDrawingShape>();
		EtabsExportData etabs3DModelData = dxqmMhWZSC4.Etabs3DModelData;
		Dictionary<string, List<CircularColumnCheckItem>> dictionary = new Dictionary<string, List<CircularColumnCheckItem>>(StringComparer.OrdinalIgnoreCase);
		if (dxqmMhWZSC4.AllCheckResults != null)
		{
			foreach (CircularColumnCheckItem allCheckResult in dxqmMhWZSC4.AllCheckResults)
			{
				if (string.IsNullOrWhiteSpace(allCheckResult.UniqueName))
				{
					continue;
				}
				foreach (string item2 in from name in allCheckResult.UniqueName.Split(',')
					select name.Trim() into name
					where !string.IsNullOrEmpty(name)
					select name)
				{
					if (!dictionary.TryGetValue(item2, out var value))
					{
						value = (dictionary[item2] = new List<CircularColumnCheckItem>());
					}
					value.Add(allCheckResult);
				}
			}
		}
		double double_2 = iH2mMgBXgBH;
		if (dxqmMhWZSC4.Show3DGrids && dxqmMhWZSC4.GridXs != null && dxqmMhWZSC4.GridYs != null)
		{
			SolidColorBrush strokeBrush = new SolidColorBrush(Color.FromRgb(40, 50, 60));
			double num = 4.0;
			double double_3 = tfHmM1w2jej - num;
			double double_4 = qbomM7tHLlT + num;
			double double_5 = Co4mMO073lp - num;
			double double_6 = nh6mMqehS4V + num;
			foreach (double gridX in dxqmMhWZSC4.GridXs)
			{
				list.Add(new PlanDrawingShape
				{
					Type = "Grid",
					Points = new List<PlanPoint3D>
					{
						new PlanPoint3D(gridX, double_5, double_2),
						new PlanPoint3D(gridX, double_6, double_2)
					},
					StrokeBrush = strokeBrush,
					StrokeThickness = 0.5
				});
			}
			foreach (double gridY in dxqmMhWZSC4.GridYs)
			{
				list.Add(new PlanDrawingShape
				{
					Type = "Grid",
					Points = new List<PlanPoint3D>
					{
						new PlanPoint3D(double_3, gridY, double_2),
						new PlanPoint3D(double_4, gridY, double_2)
					},
					StrokeBrush = strokeBrush,
					StrokeThickness = 0.5
				});
			}
		}
		bool flag = !string.IsNullOrEmpty(dxqmMhWZSC4.PlanViewStory) && dxqmMhWZSC4.PlanViewStory != "<Tất cả>";
		double num2 = 0.0;
		double num3 = 0.15;
		if (flag && etabs3DModelData.Stories != null)
		{
			EtabsStoryInfo etabsStoryInfo = etabs3DModelData.Stories.FirstOrDefault((EtabsStoryInfo etabsStoryInfo_0) => etabsStoryInfo_0.Name == dxqmMhWZSC4.PlanViewStory);
			if (etabsStoryInfo != null)
			{
				num2 = etabsStoryInfo.Elevation;
			}
		}
		if (dxqmMhWZSC4.Show3DSlabs && etabs3DModelData.Areas != null)
		{
			SolidColorBrush fillBrush = new SolidColorBrush(Color.FromArgb(30, 3, 169, 244));
			SolidColorBrush strokeBrush2 = new SolidColorBrush(Color.FromArgb(60, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			foreach (EtabsAreaInfo area in etabs3DModelData.Areas)
			{
				if (area.X != null && area.NumPoints >= 3)
				{
					double num4 = 0.0;
					double num5 = 0.0;
					List<PlanPoint3D> list3 = new List<PlanPoint3D>();
					for (int num6 = 0; num6 < area.NumPoints; num6++)
					{
						num4 += area.X[num6];
						num5 += area.Y[num6];
						list3.Add(new PlanPoint3D(area.X[num6], area.Y[num6], area.Z[num6]));
					}
					double double_7 = num4 / (double)area.NumPoints;
					double double_8 = num5 / (double)area.NumPoints;
					if (t6KmMBT499W(double_7, double_8) && (!flag || list3.Count <= 0 || !(Math.Abs(list3[0].Z - num2) > num3)))
					{
						list.Add(new PlanDrawingShape
						{
							Type = "Slab",
							Points = list3,
							FillBrush = fillBrush,
							StrokeBrush = strokeBrush2,
							StrokeThickness = 0.5
						});
					}
				}
			}
		}
		if (dxqmMhWZSC4.Show3DBeams && etabs3DModelData.Frames != null)
		{
			SolidColorBrush strokeBrush3 = new SolidColorBrush(Color.FromRgb(100, 110, 120));
			foreach (EtabsFrameInfo frame in etabs3DModelData.Frames)
			{
				if (!(frame.FrameType != "Beam"))
				{
					string text = frame.Name?.Trim();
					if ((string.IsNullOrEmpty(text) || !dictionary.ContainsKey(text)) && (!flag || !(Math.Abs(frame.Z1 - num2) > num3)) && (t6KmMBT499W(frame.X1, frame.Y1) || t6KmMBT499W(frame.X2, frame.Y2)))
					{
						list.Add(new PlanDrawingShape
						{
							Type = "Beam",
							Points = new List<PlanPoint3D>
							{
								new PlanPoint3D(frame.X1, frame.Y1, frame.Z1),
								new PlanPoint3D(frame.X2, frame.Y2, frame.Z2)
							},
							StrokeBrush = strokeBrush3,
							StrokeThickness = 1.0
						});
					}
				}
			}
		}
		if (dxqmMhWZSC4.Show3DColumns && etabs3DModelData.Frames != null)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromArgb(200, 46, 125, 50));
			SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromArgb(200, 198, 40, 40));
			SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromArgb(200, byte.MaxValue, 152, 0));
			SolidColorBrush solidColorBrush4 = new SolidColorBrush(Color.FromArgb(120, 158, 158, 158));
			SolidColorBrush solidColorBrush5 = new SolidColorBrush(Color.FromArgb(200, 46, 125, 50));
			SolidColorBrush solidColorBrush6 = new SolidColorBrush(Color.FromArgb(200, 198, 40, 40));
			SolidColorBrush solidColorBrush7 = new SolidColorBrush(Color.FromArgb(200, 245, 124, 0));
			SolidColorBrush solidColorBrush8 = new SolidColorBrush(Color.FromArgb(200, 21, 101, 192));
			foreach (EtabsFrameInfo Oa6vs9o100f in etabs3DModelData.Frames)
			{
				string text2 = Oa6vs9o100f.Name?.Trim();
				if (string.IsNullOrEmpty(text2) || !dictionary.TryGetValue(text2, out var value2))
				{
					continue;
				}
				if (flag)
				{
					if (Math.Abs(Math.Max(Oa6vs9o100f.Z1, Oa6vs9o100f.Z2) - num2) > num3)
					{
						continue;
					}
					value2 = value2.Where((CircularColumnCheckItem circularColumnCheckItem_0) => string.Equals(circularColumnCheckItem_0.Story, dxqmMhWZSC4.PlanViewStory, StringComparison.OrdinalIgnoreCase)).ToList();
				}
				if (value2.Count == 0)
				{
					continue;
				}
				double num7 = 0.4;
				EtabsSectionInfo etabsSectionInfo = etabs3DModelData.FrameSections?.FirstOrDefault((EtabsSectionInfo s) => s.Name == Oa6vs9o100f.SectionName);
				if (etabsSectionInfo != null)
				{
					num7 = ((etabsSectionInfo.ShapeType == "Circular") ? etabsSectionInfo.Diameter : Math.Min(etabsSectionInfo.Width, etabsSectionInfo.Height));
				}
				CircularColumnCheckItem circularColumnCheckItem2 = value2.FirstOrDefault((CircularColumnCheckItem r) => !r.IsPass);
				CircularColumnCheckItem circularColumnCheckItem3;
				if (circularColumnCheckItem2 != null)
				{
					circularColumnCheckItem3 = circularColumnCheckItem2;
				}
				else
				{
					CircularColumnCheckItem circularColumnCheckItem4 = value2.FirstOrDefault((CircularColumnCheckItem r) => r.IsOverSteelRatio);
					circularColumnCheckItem3 = ((circularColumnCheckItem4 == null) ? value2.OrderBy((CircularColumnCheckItem r) => r.FS).First() : circularColumnCheckItem4);
				}
				double x = circularColumnCheckItem3.X;
				double y = circularColumnCheckItem3.Y;
				double num8 = Math.Min(Oa6vs9o100f.Z1, Oa6vs9o100f.Z2);
				double num9 = Math.Max(Oa6vs9o100f.Z1, Oa6vs9o100f.Z2);
				if (!t6KmMBT499W(x, y))
				{
					continue;
				}
				Brush brush = solidColorBrush4;
				if (circularColumnCheckItem3 != null)
				{
					if (!dxqmMhWZSC4.Show3DColorByFS)
					{
						if (circularColumnCheckItem3.IsPass)
						{
							brush = ((!circularColumnCheckItem3.IsOverSteelRatio) ? solidColorBrush : solidColorBrush3);
						}
						else
						{
							brush = solidColorBrush2;
						}
					}
					else
					{
						double fS = circularColumnCheckItem3.FS;
						if (fS >= 1.0)
						{
							if (fS >= 1.2)
							{
								brush = ((!(fS >= 2.0)) ? solidColorBrush5 : solidColorBrush8);
							}
							else
							{
								brush = solidColorBrush7;
							}
						}
						else
						{
							brush = solidColorBrush6;
						}
					}
				}
				Brush strokeBrush4 = new SolidColorBrush(Color.FromRgb(33, 33, 33));
				double strokeThickness = 0.5;
				bool flag2;
				if (flag2 = circularColumnCheckItem3 != null && (dxqmMhWZSC4.Selected3DColumn == circularColumnCheckItem3 || dxqmMhWZSC4.SelectedCheckResult == circularColumnCheckItem3))
				{
					strokeBrush4 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 235, 59));
					strokeThickness = 2.0;
				}
				if (dxqmMhWZSC4.Show3DColumnAsLine)
				{
					list.Add(new PlanDrawingShape
					{
						Type = "ColumnLine",
						Points = new List<PlanPoint3D>
						{
							new PlanPoint3D(x, y, num8),
							new PlanPoint3D(x, y, num9)
						},
						StrokeBrush = brush,
						StrokeThickness = (flag2 ? 7.0 : 4.5),
						AssociatedData = circularColumnCheckItem3
					});
				}
				else
				{
					double num10 = Oa6vs9o100f.Rotation * Math.PI / 180.0;
					double num11 = num7 / 2.0;
					int num12 = 8;
					List<PlanPoint3D> list4 = new List<PlanPoint3D>();
					List<PlanPoint3D> list5 = new List<PlanPoint3D>();
					for (int num13 = 0; num13 < num12; num13++)
					{
						double num14 = Math.PI * 2.0 * (double)num13 / (double)num12 + num10;
						double num15 = num11 * Math.Cos(num14);
						double num16 = num11 * Math.Sin(num14);
						list4.Add(new PlanPoint3D(x + num15, y + num16, num8));
						list5.Add(new PlanPoint3D(x + num15, y + num16, num9));
					}
					List<List<PlanPoint3D>> list6 = new List<List<PlanPoint3D>>();
					List<PlanPoint3D> list7 = new List<PlanPoint3D>(list4);
					list7.Reverse();
					list6.Add(list7);
					list6.Add(new List<PlanPoint3D>(list5));
					for (int num17 = 0; num17 < num12; num17++)
					{
						int index = (num17 + 1) % num12;
						list6.Add(new List<PlanPoint3D>
						{
							list4[num17],
							list4[index],
							list5[index],
							list5[num17]
						});
					}
					foreach (List<PlanPoint3D> item3 in list6)
					{
						list.Add(new PlanDrawingShape
						{
							Type = "ColumnFace",
							Points = item3,
							FillBrush = brush,
							StrokeBrush = strokeBrush4,
							StrokeThickness = strokeThickness,
							AssociatedData = circularColumnCheckItem3
						});
					}
				}
				if (circularColumnCheckItem3 != null)
				{
					List<string> list8 = new List<string>();
					if (dxqmMhWZSC4.Show3DLabel)
					{
						list8.Add(circularColumnCheckItem3.UniqueName ?? circularColumnCheckItem3.Label);
					}
					if (dxqmMhWZSC4.Show3DSection)
					{
						list8.Add(circularColumnCheckItem3.SectionDisplay);
					}
					if (dxqmMhWZSC4.Show3DRebar)
					{
						list8.Add(circularColumnCheckItem3.RebarDisplay);
					}
					if (dxqmMhWZSC4.Show3DFS)
					{
						list8.Add($"FS={circularColumnCheckItem3.FS:F2}");
					}
					if (dxqmMhWZSC4.Show3DSteelRatio)
					{
						list8.Add($"μ={circularColumnCheckItem3.SteelRatio:F2}%");
					}
					if (list8.Count > 0)
					{
						string labelText = string.Join(" | ", list8);
						list.Add(new PlanDrawingShape
						{
							Type = "ColumnLabel",
							Points = new List<PlanPoint3D>
							{
								new PlanPoint3D(x + 0.35, y + 0.35, (num8 + num9) / 2.0)
							},
							FillBrush = ((!flag2) ? Brushes.White : Brushes.Yellow),
							LabelText = labelText
						});
					}
				}
			}
		}
		PlanPoint3D t5FCWHmBD3jALN1AWjjp_ = new PlanPoint3D(TlxmM5I51dG.X, TlxmM5I51dG.Y, TlxmM5I51dG.Z);
		foreach (PlanDrawingShape item4 in list)
		{
			double num18 = 0.0;
			List<PlanPoint3D> list9 = new List<PlanPoint3D>();
			foreach (PlanPoint3D point in item4.Points)
			{
				PlanPoint3D item = usYmMMKOoWg(point, LqamM0poH5r, igwmM28SFa3, t5FCWHmBD3jALN1AWjjp_);
				list9.Add(item);
				num18 += item.Z;
			}
			item4.Depth = ((list9.Count <= 0) ? 0.0 : (num18 / (double)list9.Count));
			item4.Points = list9;
		}
		list = list.OrderBy((PlanDrawingShape p) => p.Depth).ToList();
		foreach (PlanDrawingShape item5 in list)
		{
			if (item5.Type == "Label")
			{
				Point val = sF3mM9OHJGA(item5.Points[0], actualWidth, actualHeight, double_, G4nmMInoKHj, nX6mMyIP67H);
				rZImMjkBJTU(val.X, val.Y, item5.LabelText, item5.FillBrush, bool_5: false);
			}
			else if (!(item5.Type == "ColumnLabel"))
			{
				if (item5.Type == "Grid" || item5.Type == "Beam")
				{
					if (item5.Points.Count >= 2)
					{
						Point val2 = sF3mM9OHJGA(item5.Points[0], actualWidth, actualHeight, double_, G4nmMInoKHj, nX6mMyIP67H);
						Point val3 = sF3mM9OHJGA(item5.Points[1], actualWidth, actualHeight, double_, G4nmMInoKHj, nX6mMyIP67H);
						uxYmMmdtTSj(val2.X, val2.Y, val3.X, val3.Y, item5.StrokeBrush, item5.StrokeThickness, item5.Type == "Grid");
					}
				}
				else if (item5.Type == "ColumnLine")
				{
					if (item5.Points.Count < 2)
					{
						continue;
					}
					Point val4 = sF3mM9OHJGA(item5.Points[0], actualWidth, actualHeight, double_, G4nmMInoKHj, nX6mMyIP67H);
					Point val5 = sF3mM9OHJGA(item5.Points[1], actualWidth, actualHeight, double_, G4nmMInoKHj, nX6mMyIP67H);
					Line tZEvsNrtDeX = new Line
					{
						X1 = val4.X,
						Y1 = val4.Y,
						X2 = val5.X,
						Y2 = val5.Y,
						Stroke = item5.StrokeBrush,
						StrokeThickness = item5.StrokeThickness
					};
					object associatedData = item5.AssociatedData;
					CircularColumnCheckItem fwSvscqgKtv = associatedData as CircularColumnCheckItem;
					if (fwSvscqgKtv != null)
					{
						tZEvsNrtDeX.Cursor = Cursors.Hand;
						tZEvsNrtDeX.MouseEnter += (object sender, MouseEventArgs e) =>
						{
							tZEvsNrtDeX.Opacity = 0.8;
						};
						tZEvsNrtDeX.MouseLeave += (object sender, MouseEventArgs e) =>
						{
							tZEvsNrtDeX.Opacity = 1.0;
						};
						tZEvsNrtDeX.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
						{
							dxqmMhWZSC4.Selected3DColumn = fwSvscqgKtv;
							dxqmMhWZSC4.SelectedCheckResult = fwSvscqgKtv;
							e.Handled = true;
						};
					}
					((Panel)Canvas3D).Children.Add(tZEvsNrtDeX);
				}
				else
				{
					if (item5.Points.Count < 3)
					{
						continue;
					}
					PointCollection pointCollection = new PointCollection();
					foreach (PlanPoint3D point2 in item5.Points)
					{
						pointCollection.Add(sF3mM9OHJGA(point2, actualWidth, actualHeight, double_, G4nmMInoKHj, nX6mMyIP67H));
					}
					Polygon UO7vsR3FeWT = new Polygon
					{
						Points = pointCollection,
						Fill = item5.FillBrush,
						Stroke = item5.StrokeBrush,
						StrokeThickness = item5.StrokeThickness
					};
					if (item5.Type == "ColumnFace")
					{
						object associatedData = item5.AssociatedData;
						CircularColumnCheckItem iV0vsJE6lY6 = associatedData as CircularColumnCheckItem;
						if (iV0vsJE6lY6 != null)
						{
							UO7vsR3FeWT.Cursor = Cursors.Hand;
							UO7vsR3FeWT.MouseEnter += (object sender, MouseEventArgs e) =>
							{
								UO7vsR3FeWT.Opacity = 0.85;
							};
							UO7vsR3FeWT.MouseLeave += (object sender, MouseEventArgs e) =>
							{
								UO7vsR3FeWT.Opacity = 1.0;
							};
							UO7vsR3FeWT.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
							{
								dxqmMhWZSC4.Selected3DColumn = iV0vsJE6lY6;
								dxqmMhWZSC4.SelectedCheckResult = iV0vsJE6lY6;
								e.Handled = true;
							};
						}
					}
					((Panel)Canvas3D).Children.Add(UO7vsR3FeWT);
				}
			}
			else
			{
				Point val6 = sF3mM9OHJGA(item5.Points[0], actualWidth, actualHeight, double_, G4nmMInoKHj, nX6mMyIP67H);
				rZImMjkBJTU(val6.X, val6.Y, item5.LabelText, item5.FillBrush, bool_5: true);
			}
		}
	}

	private void uxYmMmdtTSj(double double_15, double double_16, double double_17, double double_18, Brush brush_0, double double_19, bool bool_5)
	{
		Line line = new Line
		{
			X1 = double_15,
			Y1 = double_16,
			X2 = double_17,
			Y2 = double_18,
			Stroke = brush_0,
			StrokeThickness = double_19
		};
		if (bool_5)
		{
			line.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 3.0 });
		}
		((Panel)Canvas3D).Children.Add(line);
	}

	private void rZImMjkBJTU(double double_15, double double_16, string string_0, Brush brush_0, bool bool_5)
	{
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = ((!bool_5) ? 9.5 : 9.0),
			Foreground = brush_0,
			FontWeight = ((!bool_5) ? FontWeights.Normal : FontWeights.Medium)
		};
		Size desiredSize;
		if (bool_5)
		{
			textBlock.Margin = new Thickness(3.0, 1.0, 3.0, 1.0);
			textBlock.LayoutTransform = new RotateTransform(-90.0);
			Border border = new Border
			{
				Child = textBlock,
				Background = new SolidColorBrush(Color.FromArgb(160, 15, 18, 25)),
				CornerRadius = new CornerRadius(2.0),
				BorderBrush = new SolidColorBrush(Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
				BorderThickness = new Thickness(0.5)
			};
			border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			desiredSize = border.DesiredSize;
			Canvas.SetLeft(border, double_15 - desiredSize.Width / 2.0);
			desiredSize = border.DesiredSize;
			Canvas.SetTop(border, double_16 - desiredSize.Height / 2.0);
			((Panel)Canvas3D).Children.Add(border);
		}
		else
		{
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, double_15 - desiredSize.Width / 2.0);
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, double_16 - desiredSize.Height / 2.0);
			((Panel)Canvas3D).Children.Add(textBlock);
		}
	}

	private void RovmMN0alRC(object sender, RoutedEventArgs e)
	{
		LqamM0poH5r = -45.0;
		igwmM28SFa3 = 30.0;
		G4nmMInoKHj = 0.0;
		nX6mMyIP67H = 0.0;
		((FrameworkElement)Canvas3D).Tag = LqamM0poH5r.ToString("F0");
		PitchText = igwmM28SFa3.ToString("F0");
		dxqmMhWZSC4.Active3DGridName = null;
		ngQmMxDhvLe();
	}

	private void jIXmMcvn997(object sender, RoutedEventArgs e)
	{
		LqamM0poH5r = -90.0;
		igwmM28SFa3 = 90.0;
		G4nmMInoKHj = 0.0;
		nX6mMyIP67H = 0.0;
		((FrameworkElement)Canvas3D).Tag = LqamM0poH5r.ToString("F0");
		PitchText = igwmM28SFa3.ToString("F0");
		dxqmMhWZSC4.Active3DGridName = null;
		ngQmMxDhvLe();
	}

	private void mdxmMTVSux3(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)CboAxisX).SelectedItem is ColumnGridLine columnGridLine2)
		{
			dxqmMhWZSC4.Active3DGridName = columnGridLine2.Name;
			dxqmMhWZSC4.Active3DGridDir = columnGridLine2.Direction;
			dxqmMhWZSC4.Active3DGridCoord = columnGridLine2.Coordinate;
		}
	}

	private void b6GmM3FpfLN(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)CboAxisY).SelectedItem is ColumnGridLine columnGridLine2)
		{
			dxqmMhWZSC4.Active3DGridName = columnGridLine2.Name;
			dxqmMhWZSC4.Active3DGridDir = columnGridLine2.Direction;
			dxqmMhWZSC4.Active3DGridCoord = columnGridLine2.Coordinate;
		}
	}

	private void nqimMZVJ4Wu(object sender, SelectionChangedEventArgs e)
	{
		ngQmMxDhvLe();
	}

	private void ktPmMPoE6ff(object sender, RoutedEventArgs e)
	{
		TabControl tabControl = gp2ml74i7XC<TabControl>((DependencyObject)Canvas3D);
		if (tabControl != null)
		{
			tabControl.SelectedIndex = 1;
		}
	}


	static TinhCotTronWindow()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		DjbmMK1fPiM = DependencyProperty.Register("PitchText", typeof(string), typeof(TinhCotTronWindow), new PropertyMetadata((object)"30"));
	}

	[CompilerGenerated]
	private bool erdmMvyLi5w(EtabsStoryInfo etabsStoryInfo_0)
	{
		return etabsStoryInfo_0.Name == dxqmMhWZSC4.PlanViewStory;
	}

	[CompilerGenerated]
	private bool t6KmMBT499W(double double_15, double double_16)
	{
		if (!string.IsNullOrEmpty(dxqmMhWZSC4.Active3DGridName))
		{
			double active3DGridCoord = dxqmMhWZSC4.Active3DGridCoord;
			double num = 0.2;
			if (!(dxqmMhWZSC4.Active3DGridDir == "X"))
			{
				if (dxqmMhWZSC4.Active3DGridDir == "Y")
				{
					return Math.Abs(double_16 - active3DGridCoord) < num;
				}
				return true;
			}
			return Math.Abs(double_15 - active3DGridCoord) < num;
		}
		return true;
	}

	[CompilerGenerated]
	private bool S3FmMGZqPgQ(CircularColumnCheckItem circularColumnCheckItem_0)
	{
		return string.Equals(circularColumnCheckItem_0.Story, dxqmMhWZSC4.PlanViewStory, StringComparison.OrdinalIgnoreCase);
	}

	internal static bool qjFAhN6R1xpcV0y7OMPu()
	{
		return VAxneZ6Ruy9ZUqJLp5IM == null;
	}
}

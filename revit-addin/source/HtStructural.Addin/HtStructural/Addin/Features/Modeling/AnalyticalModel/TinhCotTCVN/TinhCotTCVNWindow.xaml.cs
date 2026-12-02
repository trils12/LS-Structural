using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTron;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public partial class TinhCotTCVNWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private sealed class OnuK6UvBLXWAII4de2pR
	{
		[CompilerGenerated]
		private double bJjvBCRATum;

		[CompilerGenerated]
		private double vdPvBixhCJu;

		[CompilerGenerated]
		private double eTOvBesTJmE;

		[CompilerGenerated]
		private double mO8vBlKI6Zj;

		[CompilerGenerated]
		private int TpCvBMtdKhQ;

		[CompilerGenerated]
		private int kMMvB9lhmmf;

		[CompilerGenerated]
		private int Q6QvBxF4q3Q;

		[CompilerGenerated]
		private double aeOvBmiWdUe;

		[CompilerGenerated]
		private bool aQrvBjNjASJ = true;

		[CompilerGenerated]
		private bool fuYvBNVh63p = true;

		[CompilerGenerated]
		private string XLdvBchM1eD;

		[CompilerGenerated]
		private string SKuvBTQC0X3;

		[CompilerGenerated]
		private bool? dMFvB3bx1BA;

		private static object N8VUO5IULuICa5a0XE1h;

		public double Cx
		{
			[CompilerGenerated]
			get
			{
				return bJjvBCRATum;
			}
			[CompilerGenerated]
			set
			{
				bJjvBCRATum = value;
			}
		}

		public double Cy
		{
			[CompilerGenerated]
			get
			{
				return vdPvBixhCJu;
			}
			[CompilerGenerated]
			set
			{
				vdPvBixhCJu = value;
			}
		}

		public double Cover
		{
			[CompilerGenerated]
			get
			{
				return eTOvBesTJmE;
			}
			[CompilerGenerated]
			set
			{
				eTOvBesTJmE = value;
			}
		}

		public double BarDiameter
		{
			[CompilerGenerated]
			get
			{
				return mO8vBlKI6Zj;
			}
			[CompilerGenerated]
			set
			{
				mO8vBlKI6Zj = value;
			}
		}

		public int Nx
		{
			[CompilerGenerated]
			get
			{
				return TpCvBMtdKhQ;
			}
			[CompilerGenerated]
			set
			{
				TpCvBMtdKhQ = value;
			}
		}

		public int Ny
		{
			[CompilerGenerated]
			get
			{
				return kMMvB9lhmmf;
			}
			[CompilerGenerated]
			set
			{
				kMMvB9lhmmf = value;
			}
		}

		public int TotalBars
		{
			[CompilerGenerated]
			get
			{
				return Q6QvBxF4q3Q;
			}
			[CompilerGenerated]
			set
			{
				Q6QvBxF4q3Q = value;
			}
		}

		public double SteelRatio
		{
			[CompilerGenerated]
			get
			{
				return aeOvBmiWdUe;
			}
			[CompilerGenerated]
			set
			{
				aeOvBmiWdUe = value;
			}
		}

		public bool ShowSectionDim
		{
			[CompilerGenerated]
			get
			{
				return aQrvBjNjASJ;
			}
			[CompilerGenerated]
			set
			{
				aQrvBjNjASJ = value;
			}
		}

		public bool ShowAxes
		{
			[CompilerGenerated]
			get
			{
				return fuYvBNVh63p;
			}
			[CompilerGenerated]
			set
			{
				fuYvBNVh63p = value;
			}
		}

		public string HeaderTitle
		{
			[CompilerGenerated]
			get
			{
				return XLdvBchM1eD;
			}
			[CompilerGenerated]
			set
			{
				XLdvBchM1eD = value;
			}
		}

		public string SafetyFactorBadge
		{
			[CompilerGenerated]
			get
			{
				return SKuvBTQC0X3;
			}
			[CompilerGenerated]
			set
			{
				SKuvBTQC0X3 = value;
			}
		}

		public bool? IsPassBadge
		{
			[CompilerGenerated]
			get
			{
				return dMFvB3bx1BA;
			}
			[CompilerGenerated]
			set
			{
				dMFvB3bx1BA = value;
			}
		}

		internal static bool mty3spIUC4Zq959680xx()
		{
			return N8VUO5IULuICa5a0XE1h == null;
		}
	}

	private sealed class PlanViewport
	{
		public bool zS9vBRtS32f;

		public double Width;

		public double Height;

		public double uBVvBJ7LL1a;

		public double V3SvBDV57tQ;

		public double LUOvBbeFp7q;

		public double iyavBvYRZ6N;

		public double OSlvBBuQYSx;

		public double GiSvBG0vAtU;

		public double Scale;

		public double vnjvBhNOHnL;

		public double CenterX;

		public double CenterY;

		public double DBgvBwqq4k5;

		public double nlsvBQt0ieI;

		public List<double> AKYvB6bJpRj = new List<double>();

		public List<double> YnmvBrZ7Uo9 = new List<double>();

		private static object v3pWBNIUeIbuiQKsMQJD;

		public double wGKvBZFSPJC(double double_9)
		{
			return CenterX + (double_9 - DBgvBwqq4k5) * Scale;
		}

		public double kIWvBP1YB8E(double double_9)
		{
			return CenterY - (double_9 - nlsvBQt0ieI) * Scale;
		}

		internal static bool hRmWOQIUlIwKXIVXbFkr()
		{
			return v3pWBNIUeIbuiQKsMQJD == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass112_0
	{
		public bool HolvByXXPOE;

		public double u4FvBSEYpIm;

		public string ry4vBWNBBss;

		public double f8hvB89bkgQ;

		public double cqcvB5RmABa;

		public double ckyvBufJcQm;

		public double pQevB1wAYe6;

		public double jYEvB7k86TA;

		internal static _003C_003Ec__DisplayClass112_0 l6KdSVIUjP7FPv34QKZE;

		internal bool I8SvBXv0wdg(EtabsFrameInfo f)
		{
			if (f.FrameType == "Column")
			{
				if (!HolvByXXPOE)
				{
					return Math.Abs(f.Y1 - u4FvBSEYpIm) <= 0.5;
				}
				return Math.Abs(f.X1 - u4FvBSEYpIm) <= 0.5;
			}
			return false;
		}

		internal bool fifvB0jZ1EB(EtabsFrameInfo f)
		{
			if (!(f.FrameType == "Beam") && Math.Abs(f.Z1 - f.Z2) >= 0.05)
			{
				return false;
			}
			if (HolvByXXPOE)
			{
				if (!(Math.Abs(f.X1 - u4FvBSEYpIm) <= 0.5))
				{
					return false;
				}
				return Math.Abs(f.X2 - u4FvBSEYpIm) <= 0.5;
			}
			if (!(Math.Abs(f.Y1 - u4FvBSEYpIm) > 0.5))
			{
				return Math.Abs(f.Y2 - u4FvBSEYpIm) <= 0.5;
			}
			return false;
		}

		internal bool wEHvB2nGth6(EtabsGridInfo g)
		{
			return g.Direction == ry4vBWNBBss;
		}

		internal double o9svBfdGWdi(double s)
		{
			return f8hvB89bkgQ + (s - cqcvB5RmABa) * ckyvBufJcQm;
		}

		internal double wljvBIj337f(double z)
		{
			return pQevB1wAYe6 - (z - jYEvB7k86TA) * ckyvBufJcQm;
		}

		internal static bool Fj5HiGIUNemNortxlMEh()
		{
			return l6KdSVIUjP7FPv34QKZE == null;
		}
	}

	private readonly TinhCotTCVNViewModel P4Imvo2pEnU;

	private double s0mmvkZXJuX = 1.0;

	private double uSymvAUTUA9;

	private double kiImvFDV8Sm;

	private Point iQ8mvYikCAp;

	private bool vXDmvdQGqM7;

	private double QV8mvpabovm = 1.0;

	private double O81mvtmvHCV;

	private double J6smvzP7vpQ;

	private Point rh9mBVsupZF;

	private bool JNrmBn2n7ym;

	private readonly List<(Rect, ColumnCheckResult)> eYLmBsWr4EY = new List<(Rect, ColumnCheckResult)>();

	private double jc6mBHwM0GM = -45.0;

	private double pS9mBUDDVXr = 30.0;

	private double CS2mBL74kwf = 1.0;

	private double av2mBCW16dC;

	private double nlAmBiPBETc;

	private Point GtZmBe2Kyhv;

	private bool rgDmBlW8co2;

	private bool iS9mBMkvYvb;

	private PlanPoint3D rLRmB9Lx5Cs = new PlanPoint3D(0.0, 0.0, 0.0);

	private PlanPoint3D mxHmBxIx5Ic = new PlanPoint3D(0.0, 0.0, 0.0);

	private double RMGmBmMEsE9 = 1.0;

	private bool UjWmBjDR4QY;

	private double gflmBNyEZJ9 = -10.0;

	private double lXymBcLsJ5p = 10.0;

	private double y4GmBTjEqGQ = -10.0;

	private double wCBmB3nM7Bn = 10.0;

	private double xUFmBZKmKFG;

	private double sJemBPa48SZ = 10.0;

	public static readonly DependencyProperty K11mBRch6Xr;

	private bool kSUmBJeTEJk;

	private static object ONhDl26bZorLckQ3Dlq6;

	protected override bool UseNonLayeredCustomChrome => true;

	public string PitchText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(K11mBRch6Xr);
		}
		set
		{
			((DependencyObject)this).SetValue(K11mBRch6Xr, (object)value);
		}
	}

	public static ConcreteGrade[] ConcreteGrades => (ConcreteGrade[])Enum.GetValues(typeof(ConcreteGrade));

	public static RebarGrade[] RebarGrades => (RebarGrade[])Enum.GetValues(typeof(RebarGrade));

	public TinhCotTCVNWindow(TinhCotTCVNViewModel tinhCotTCVNViewModel_1)
	{
		TinhCotTCVNWindow liGvGSgi9IY = this;
		P4Imvo2pEnU = tinhCotTCVNViewModel_1;
		DataContext = tinhCotTCVNViewModel_1;
		InitializeComponent();
		P4Imvo2pEnU.GetOwnerWindow = () => liGvGSgi9IY;
		P4Imvo2pEnU.OnPlanDetailItemSelected += DhDmboogNV2;
		P4Imvo2pEnU.On3DDetailItemSelected += R2lmbko3CLN;
		P4Imvo2pEnU.OnDisplayThemeChanged += g1FmbbPc6Qx;
		P4Imvo2pEnU.ExportActiveViewPngHandler = kK4mv1Y4WWE;
		P4Imvo2pEnU.CopyActiveViewPngHandler = tD5mv7CfjJ0;
		P4Imvo2pEnU.ExportBatchImagesHandler = jAymvOpyyJ2;
		P4Imvo2pEnU.CaptureOverviewImagesHandler = XKZmvqfTZrY;
		InputBindings.Add(new KeyBinding(tinhCotTCVNViewModel_1.CalculateCommand, new KeyGesture((Key)94)));
		PreviewKeyDown += Window_PreviewKeyDown;
		tinhCotTCVNViewModel_1.RequestHideUI = () =>
		{
			((DispatcherObject)liGvGSgi9IY).Dispatcher.Invoke((Action)(() =>
			{
				liGvGSgi9IY.Hide();
			}));
		};
		tinhCotTCVNViewModel_1.RequestShowUI = () =>
		{
			((DispatcherObject)liGvGSgi9IY).Dispatcher.BeginInvoke((DispatcherPriority)3, (Delegate)(Action)(() =>
			{
				liGvGSgi9IY.Show();
				liGvGSgi9IY.Topmost = true;
				liGvGSgi9IY.Topmost = false;
				liGvGSgi9IY.Activate();
				liGvGSgi9IY.Focus();
				Keyboard.Focus(liGvGSgi9IY);
			}));
		};
		P4Imvo2pEnU.OnElevationGridChanged = () =>
		{
			((DispatcherObject)liGvGSgi9IY).Dispatcher.Invoke((Action)liGvGSgi9IY.A1mmvGvg5Ej);
		};
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			liGvGSgi9IY.P4Imvo2pEnU.Active3DGridName = null;
			liGvGSgi9IY.g1FmbbPc6Qx();
		};
		Closed += (object? sender, EventArgs e) =>
		{
			liGvGSgi9IY.PreviewKeyDown -= liGvGSgi9IY.Window_PreviewKeyDown;
			liGvGSgi9IY.P4Imvo2pEnU.OnPlanDetailItemSelected -= liGvGSgi9IY.DhDmboogNV2;
			liGvGSgi9IY.P4Imvo2pEnU.On3DDetailItemSelected -= liGvGSgi9IY.R2lmbko3CLN;
			liGvGSgi9IY.P4Imvo2pEnU.OnDisplayThemeChanged -= liGvGSgi9IY.g1FmbbPc6Qx;
			liGvGSgi9IY.P4Imvo2pEnU.ExportActiveViewPngHandler = null;
			liGvGSgi9IY.P4Imvo2pEnU.CopyActiveViewPngHandler = null;
			liGvGSgi9IY.P4Imvo2pEnU.ExportBatchImagesHandler = null;
			liGvGSgi9IY.P4Imvo2pEnU.CaptureOverviewImagesHandler = null;
			liGvGSgi9IY.P4Imvo2pEnU.GetOwnerWindow = null;
		};
		tinhCotTCVNViewModel_1.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "Cx" || e.PropertyName == "Cy" || e.PropertyName == "Cover" || e.PropertyName == "BarDiameter" || e.PropertyName == "Nx" || e.PropertyName == "Ny" || e.PropertyName == "ShowSection" || e.PropertyName == "ShowSafetyFactor")
			{
				liGvGSgi9IY.t8LmbGS8ufd();
				if (e.PropertyName == "ShowSafetyFactor" || e.PropertyName == "ShowSection")
				{
					liGvGSgi9IY.QoXmbX9aKxp();
				}
			}
			if (e.PropertyName == "DiagramPoints" || e.PropertyName == "CheckResults" || e.PropertyName == "SelectedCheckResult" || e.PropertyName == "FsThreshold")
			{
				if (e.PropertyName == "SelectedCheckResult")
				{
					tinhCotTCVNViewModel_1.Selected3DColumn = tinhCotTCVNViewModel_1.SelectedCheckResult;
				}
				liGvGSgi9IY.QoXmbX9aKxp();
				liGvGSgi9IY.j32mbaM1DfS();
				liGvGSgi9IY.R2lmbko3CLN();
				liGvGSgi9IY.vm4mv03OVpn();
				liGvGSgi9IY.A1mmvGvg5Ej();
			}
			if (e.PropertyName == "PlanColumnItems" || e.PropertyName == "ShowPlanGrid" || e.PropertyName == "ShowPlanDim" || e.PropertyName == "ShowPlanGroup" || e.PropertyName == "ShowPlanLabel" || e.PropertyName == "ShowPlanSection" || e.PropertyName == "ShowPlanRebar" || e.PropertyName == "ShowPlanFS" || e.PropertyName == "ShowPlanSteelRatio" || e.PropertyName == "PlanTextOffset")
			{
				liGvGSgi9IY.j32mbaM1DfS();
				if (e.PropertyName == "PlanColumnItems" && Math.Abs(liGvGSgi9IY.pS9mBUDDVXr - 90.0) < 0.1)
				{
					liGvGSgi9IY.vm4mv03OVpn();
				}
			}
			if (e.PropertyName == "Etabs3DModelData" || e.PropertyName == "Show3DSlabs" || e.PropertyName == "Show3DBeams" || e.PropertyName == "Show3DColumns" || e.PropertyName == "Show3DGrids" || e.PropertyName == "SelectedColorMode" || e.PropertyName == "Show3DColumnAsLine" || e.PropertyName == "Selected3DColumn" || e.PropertyName == "Show3DLabel" || e.PropertyName == "Show3DSection" || e.PropertyName == "Show3DRebar" || e.PropertyName == "Show3DFS" || e.PropertyName == "Show3DSteelRatio")
			{
				if (e.PropertyName == "Etabs3DModelData")
				{
					liGvGSgi9IY.rLRmB9Lx5Cs = new PlanPoint3D(0.0, 0.0, 0.0);
					liGvGSgi9IY.UjWmBjDR4QY = false;
					liGvGSgi9IY.A1mmvGvg5Ej();
				}
				liGvGSgi9IY.vm4mv03OVpn();
				if (e.PropertyName == "SelectedColorMode")
				{
					liGvGSgi9IY.j32mbaM1DfS();
					liGvGSgi9IY.A1mmvGvg5Ej();
				}
			}
			if (e.PropertyName == "SelectedElevationGrid" || e.PropertyName == "ShowElevSection" || e.PropertyName == "ShowElevRebar" || e.PropertyName == "ShowElevFS" || e.PropertyName == "ShowElevSteelRatio" || e.PropertyName == "ShowElevStoryHeight")
			{
				liGvGSgi9IY.A1mmvGvg5Ej();
			}
			if (e.PropertyName == "View3DStory")
			{
				liGvGSgi9IY.vm4mv03OVpn();
			}
			if (e.PropertyName == "Active3DGridName")
			{
				if (!string.IsNullOrEmpty(tinhCotTCVNViewModel_1.Active3DGridName))
				{
					liGvGSgi9IY.pS9mBUDDVXr = 0.0;
					if (tinhCotTCVNViewModel_1.Active3DGridDir == "X")
					{
						liGvGSgi9IY.jc6mBHwM0GM = -90.0;
					}
					else
					{
						liGvGSgi9IY.jc6mBHwM0GM = 0.0;
					}
					((FrameworkElement)liGvGSgi9IY.Canvas3D).Tag = liGvGSgi9IY.jc6mBHwM0GM.ToString("F0");
					liGvGSgi9IY.PitchText = liGvGSgi9IY.pS9mBUDDVXr.ToString("F0");
				}
				liGvGSgi9IY.vm4mv03OVpn();
			}
		};
	}

	private ColumnThemePalette yBEmbRl2dZP()
	{
		TinhCotTCVNViewModel p4Imvo2pEnU = P4Imvo2pEnU;
		object obj;
		if (p4Imvo2pEnU == null)
		{
			obj = null;
		}
		else
		{
			obj = p4Imvo2pEnU.CurrentPalette;
			if (obj != null)
			{
				goto IL_001d;
			}
		}
		obj = ColumnThemePalette.YMXmm2YcRFS(null);
		goto IL_001d;
		IL_001d:
		return (ColumnThemePalette)obj;
	}

	private ColumnThemePalette Fu1mbJTqIZF()
	{
		return ColumnThemePalette.YMXmm2YcRFS(P4Imvo2pEnU?.DisplayTheme, bool_1: true);
	}

	private int Y1embDvSZlL()
	{
		return P4Imvo2pEnU?.DisplayTheme?.ExportDpi ?? 240;
	}

	private void g1FmbbPc6Qx()
	{
		t8LmbGS8ufd();
		QoXmbX9aKxp();
		j32mbaM1DfS();
		A1mmvGvg5Ej();
		R2lmbko3CLN();
		vm4mv03OVpn();
	}

	private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 22 && !(Keyboard.FocusedElement is TextBoxBase) && MainTabControl != null && ((Selector)MainTabControl).SelectedIndex == 2 && ViewTabControl != null)
		{
			switch (((Selector)ViewTabControl).SelectedIndex)
			{
			case 2:
				G6LmvsZPG8e(bool_7: true);
				e.Handled = true;
				break;
			case 0:
				UabmbSCYIqv();
				e.Handled = true;
				break;
			case 1:
				kLSmvcD2RHF();
				e.Handled = true;
				break;
			}
		}
	}

	private void dVUmbv8A7tA(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { Tag: string tag } && Enum.TryParse<EtabsTableView>(tag, out var result))
		{
			P4Imvo2pEnU.ActiveTableView = result;
		}
	}

	private void tuqmbBH7Dbp(object sender, SizeChangedEventArgs e)
	{
		t8LmbGS8ufd();
	}

	private void t8LmbGS8ufd()
	{
		if (SectionCanvas != null)
		{
			double actualWidth = ((FrameworkElement)SectionCanvas).ActualWidth;
			double actualHeight = ((FrameworkElement)SectionCanvas).ActualHeight;
			if (actualWidth >= 50.0 && actualHeight >= 50.0)
			{
				ColumnCheckResult selectedCheckResult = P4Imvo2pEnU.SelectedCheckResult;
				OnuK6UvBLXWAII4de2pR onuK6UvBLXWAII4de2pR_ = new OnuK6UvBLXWAII4de2pR
				{
					Cx = P4Imvo2pEnU.Cx,
					Cy = P4Imvo2pEnU.Cy,
					Cover = P4Imvo2pEnU.Cover,
					BarDiameter = P4Imvo2pEnU.BarDiameter,
					Nx = P4Imvo2pEnU.Nx,
					Ny = P4Imvo2pEnU.Ny,
					TotalBars = P4Imvo2pEnU.TotalBars,
					SteelRatio = P4Imvo2pEnU.SteelRatio,
					ShowSectionDim = P4Imvo2pEnU.ShowSection,
					ShowAxes = true,
					SafetyFactorBadge = ((P4Imvo2pEnU.ShowSafetyFactor && selectedCheckResult != null) ? $"FS = {selectedCheckResult.FS:F2}" : null),
					IsPassBadge = selectedCheckResult?.IsPass
				};
				Db8mbhxjiZp((Panel)SectionCanvas, actualWidth, actualHeight, yBEmbRl2dZP(), onuK6UvBLXWAII4de2pR_, bool_7: false);
			}
		}
	}

	private static void Db8mbhxjiZp(Panel panel_0, double double_18, double double_19, ColumnThemePalette columnThemePalette_0, OnuK6UvBLXWAII4de2pR onuK6UvBLXWAII4de2pR_0, bool bool_7)
	{
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b01: Unknown result type (might be due to invalid IL or missing references)
		if (panel_0 == null || columnThemePalette_0 == null || onuK6UvBLXWAII4de2pR_0 == null)
		{
			return;
		}
		panel_0.Children.Clear();
		if (double_18 < 20.0 || !(double_19 >= 20.0))
		{
			return;
		}
		double num = ((onuK6UvBLXWAII4de2pR_0.Cx <= 10.0) ? 300.0 : onuK6UvBLXWAII4de2pR_0.Cx);
		double num2 = ((!(onuK6UvBLXWAII4de2pR_0.Cy <= 10.0)) ? onuK6UvBLXWAII4de2pR_0.Cy : 300.0);
		double num3 = Math.Max(10.0, onuK6UvBLXWAII4de2pR_0.Cover);
		double num4 = ((onuK6UvBLXWAII4de2pR_0.BarDiameter <= 4.0) ? 18.0 : onuK6UvBLXWAII4de2pR_0.BarDiameter);
		int num5 = Math.Max(2, onuK6UvBLXWAII4de2pR_0.Nx);
		int num6 = Math.Max(2, onuK6UvBLXWAII4de2pR_0.Ny);
		int value = ((onuK6UvBLXWAII4de2pR_0.TotalBars <= 0) ? (2 * (num5 + num6 - 2)) : onuK6UvBLXWAII4de2pR_0.TotalBars);
		double num7 = ((!bool_7) ? 48.0 : 16.0);
		double num8;
		if (bool_7)
		{
			num8 = 16.0;
		}
		else
		{
			num8 = (string.IsNullOrEmpty(onuK6UvBLXWAII4de2pR_0.HeaderTitle) ? 34.0 : 46.0);
		}
		double num9 = ((!bool_7) ? 42.0 : 16.0);
		double num10 = Math.Max(20.0, double_18 - 2.0 * num7);
		double num11 = Math.Max(20.0, double_19 - num8 - num9);
		double val = num10 / num;
		double val2 = num11 / num2;
		double num12 = Math.Max(0.02, Math.Min(val, val2) * 0.86);
		double num13 = num * num12;
		double num14 = num2 * num12;
		double num15 = (double_18 - num13) / 2.0;
		double num16 = num8 + (num11 - num14) / 2.0;
		if (!bool_7 && !string.IsNullOrEmpty(onuK6UvBLXWAII4de2pR_0.HeaderTitle))
		{
			jIdmbfMImID(panel_0, 14.0, 14.0, onuK6UvBLXWAII4de2pR_0.HeaderTitle, 11.0, columnThemePalette_0.LabelPrimaryText, HorizontalAlignment.Left, VerticalAlignment.Top, bool_7: true);
		}
		if (!bool_7 && !string.IsNullOrEmpty(onuK6UvBLXWAII4de2pR_0.SafetyFactorBadge))
		{
			Brush brush;
			if (onuK6UvBLXWAII4de2pR_0.IsPassBadge.HasValue)
			{
				brush = (onuK6UvBLXWAII4de2pR_0.IsPassBadge.Value ? columnThemePalette_0.ChartDemandPass : columnThemePalette_0.ChartDemandFail);
			}
			else
			{
				brush = columnThemePalette_0.LabelPrimaryText;
			}
			Border border = new Border
			{
				Background = columnThemePalette_0.LabelBoxBackground,
				BorderBrush = brush,
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(2.0),
				Padding = new Thickness(7.0, 3.0, 7.0, 3.0),
				Child = new TextBlock
				{
					Text = onuK6UvBLXWAII4de2pR_0.SafetyFactorBadge,
					FontSize = 10.0,
					FontWeight = FontWeights.Bold,
					Foreground = brush
				}
			};
			border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Size desiredSize = border.DesiredSize;
			Canvas.SetLeft(border, Math.Max(8.0, double_18 - desiredSize.Width - 12.0));
			Canvas.SetTop(border, 10.0);
			panel_0.Children.Add(border);
		}
		Rectangle element = new Rectangle
		{
			Width = num13,
			Height = num14,
			Fill = columnThemePalette_0.SectionConcreteFill,
			Stroke = columnThemePalette_0.SectionConcreteStroke,
			StrokeThickness = (bool_7 ? 1.8 : 2.2)
		};
		Canvas.SetLeft(element, num15);
		Canvas.SetTop(element, num16);
		panel_0.Children.Add(element);
		double num17 = Math.Max(num4 * num12 / 2.0, bool_7 ? 2.8 : 3.8);
		double num18 = (num3 + num4 / 2.0) * num12;
		double num19 = Math.Min(num13, num14) * 0.42;
		if (!(num18 <= num19))
		{
			num18 = num19;
		}
		double num20 = Math.Max(2.0, num18 - num17 - ((!bool_7) ? 1.4 : 0.8));
		if (!(num13 <= 2.0 * num20 + 4.0) && num14 > 2.0 * num20 + 4.0)
		{
			double num21 = Math.Max(2.5, num17 * 1.15);
			Rectangle element2 = new Rectangle
			{
				Width = num13 - 2.0 * num20,
				Height = num14 - 2.0 * num20,
				RadiusX = num21,
				RadiusY = num21,
				Stroke = columnThemePalette_0.StirrupStroke,
				StrokeThickness = ((!bool_7) ? 1.7 : 1.3),
				Fill = Brushes.Transparent
			};
			Canvas.SetLeft(element2, num15 + num20);
			Canvas.SetTop(element2, num16 + num20);
			panel_0.Children.Add(element2);
		}
		double num22 = num15 + num18;
		double num23 = num16 + num18;
		double num24 = Math.Max(2.0, num13 - 2.0 * num18);
		double num25 = Math.Max(2.0, num14 - 2.0 * num18);
		for (int i = 0; i < num6; i++)
		{
			double double_20 = ((num6 > 1) ? (num23 + (double)i * num25 / (double)(num6 - 1)) : (num23 + num25 / 2.0));
			if (i != 0 && i != num6 - 1)
			{
				yvGmbwINdul(panel_0, num22, double_20, num17, columnThemePalette_0.MainRebarFill, columnThemePalette_0.SectionConcreteFill);
				yvGmbwINdul(panel_0, num22 + num24, double_20, num17, columnThemePalette_0.MainRebarFill, columnThemePalette_0.SectionConcreteFill);
				continue;
			}
			for (int j = 0; j < num5; j++)
			{
				double double_21 = ((num5 > 1) ? (num22 + (double)j * num24 / (double)(num5 - 1)) : (num22 + num24 / 2.0));
				bool flag = j == 0 || j == num5 - 1;
				yvGmbwINdul(panel_0, double_21, double_20, num17, (!flag) ? columnThemePalette_0.MainRebarFill : columnThemePalette_0.CornerRebarFill, columnThemePalette_0.SectionConcreteFill);
			}
		}
		double double_22 = num15 + num13 / 2.0;
		double num26 = num16 + num14 / 2.0;
		if (bool_7)
		{
			jIdmbfMImID(panel_0, double_22, num26 - 8.0, $"{num:F0}x{num2:F0}", 9.5, columnThemePalette_0.LabelPrimaryText, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true);
			jIdmbfMImID(panel_0, double_22, num26 + 7.0, $"{value}Φ{num4:F0}", 9.0, columnThemePalette_0.LabelRebarText, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true);
		}
		else
		{
			double num27 = ((!onuK6UvBLXWAII4de2pR_0.ShowSectionDim) ? (num26 - 7.0) : (num26 - 13.0));
			if (onuK6UvBLXWAII4de2pR_0.ShowSectionDim)
			{
				jIdmbfMImID(panel_0, double_22, num27, $"{num:F0}×{num2:F0}", 11.0, columnThemePalette_0.LabelPrimaryText, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true);
				num27 += 15.0;
			}
			jIdmbfMImID(panel_0, double_22, num27, $"{value}Φ{num4:F0}", 10.0, columnThemePalette_0.LabelRebarText, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true);
			jIdmbfMImID(panel_0, double_22, num27 + 14.0, $"μ={onuK6UvBLXWAII4de2pR_0.SteelRatio:F2}%", 9.0, columnThemePalette_0.TextMuted);
		}
		if (!bool_7 && onuK6UvBLXWAII4de2pR_0.ShowAxes)
		{
			double num28 = double_19 - 18.0;
			double num29 = 24.0;
			vdAmb2hIYYm(panel_0, 14.0, num28, double_18 - 22.0, num28, columnThemePalette_0.TextMuted, 1.0);
			jIdmbfMImID(panel_0, double_18 - 14.0, num28, "X", 10.5, columnThemePalette_0.ColumnPassStroke, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true);
			vdAmb2hIYYm(panel_0, num29, double_19 - 12.0, num29, 14.0, columnThemePalette_0.TextMuted, 1.0);
			jIdmbfMImID(panel_0, num29, 8.0, "Y", 10.5, columnThemePalette_0.BeamLevelStroke, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true);
		}
		if (!bool_7 && onuK6UvBLXWAII4de2pR_0.ShowSectionDim)
		{
			double double_23 = num16 - 14.0;
			YbPmbQDmrDC(panel_0, num15, num15 + num13, double_23, num16 - 4.0, $"Cx = {num:F0}", columnThemePalette_0.DimensionLine, columnThemePalette_0.LabelDimensionText);
			double double_24 = num15 + num13 + 16.0;
			a8Wmb6bQSLn(panel_0, num16, num16 + num14, double_24, num15 + num13 + 4.0, $"Cy = {num2:F0}", columnThemePalette_0.DimensionLine, columnThemePalette_0.LabelDimensionText);
		}
	}

	private static void yvGmbwINdul(Panel panel_0, double double_18, double double_19, double double_20, Brush brush_0, Brush brush_1)
	{
		Ellipse element = new Ellipse
		{
			Width = double_20 * 2.0,
			Height = double_20 * 2.0,
			Fill = brush_0,
			Stroke = brush_1,
			StrokeThickness = 0.6
		};
		Canvas.SetLeft(element, double_18 - double_20);
		Canvas.SetTop(element, double_19 - double_20);
		panel_0.Children.Add(element);
	}

	private static void YbPmbQDmrDC(Panel panel_0, double double_18, double double_19, double double_20, double double_21, string string_0, Brush brush_0, Brush brush_1)
	{
		vdAmb2hIYYm(panel_0, double_18, double_21, double_18, double_20 - 4.0, brush_0, 0.7);
		vdAmb2hIYYm(panel_0, double_19, double_21, double_19, double_20 - 4.0, brush_0, 0.7);
		vdAmb2hIYYm(panel_0, double_18 - 4.0, double_20, double_19 + 4.0, double_20, brush_0, 0.9);
		vdAmb2hIYYm(panel_0, double_18 - 3.0, double_20 + 3.0, double_18 + 3.0, double_20 - 3.0, brush_0, 1.2);
		vdAmb2hIYYm(panel_0, double_19 - 3.0, double_20 + 3.0, double_19 + 3.0, double_20 - 3.0, brush_0, 1.2);
		jIdmbfMImID(panel_0, (double_18 + double_19) / 2.0, double_20 - 9.0, string_0, 9.5, brush_1, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true);
	}

	private static void a8Wmb6bQSLn(Panel panel_0, double double_18, double double_19, double double_20, double double_21, string string_0, Brush brush_0, Brush brush_1)
	{
		vdAmb2hIYYm(panel_0, double_21, double_18, double_20 + 4.0, double_18, brush_0, 0.7);
		vdAmb2hIYYm(panel_0, double_21, double_19, double_20 + 4.0, double_19, brush_0, 0.7);
		vdAmb2hIYYm(panel_0, double_20, double_18 - 4.0, double_20, double_19 + 4.0, brush_0, 0.9);
		vdAmb2hIYYm(panel_0, double_20 - 3.0, double_18 + 3.0, double_20 + 3.0, double_18 - 3.0, brush_0, 1.2);
		vdAmb2hIYYm(panel_0, double_20 - 3.0, double_19 + 3.0, double_20 + 3.0, double_19 - 3.0, brush_0, 1.2);
		jIdmbfMImID(panel_0, double_20 + 10.0, (double_18 + double_19) / 2.0, string_0, 9.5, brush_1, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true, 90.0);
	}

	private void KlGmbrKCScm(object sender, SizeChangedEventArgs e)
	{
		QoXmbX9aKxp();
	}

	private void QoXmbX9aKxp()
	{
		if (DiagramCanvas != null)
		{
			double actualWidth = ((FrameworkElement)DiagramCanvas).ActualWidth;
			double actualHeight = ((FrameworkElement)DiagramCanvas).ActualHeight;
			if (!(actualWidth < 100.0) && actualHeight >= 100.0)
			{
				C69mb0jM1Ik((Panel)DiagramCanvas, actualWidth, actualHeight, yBEmbRl2dZP(), P4Imvo2pEnU.DiagramPoints, P4Imvo2pEnU.CheckResults, P4Imvo2pEnU.SelectedCheckResult, P4Imvo2pEnU.ShowSafetyFactor, null);
			}
		}
	}

	private static void C69mb0jM1Ik(Panel panel_0, double double_18, double double_19, ColumnThemePalette columnThemePalette_0, IList<InteractionCurvePoint> ilist_0, IReadOnlyList<ColumnCheckResult> ireadOnlyList_0, ColumnCheckResult columnCheckResult_0, bool bool_7, string string_0)
	{
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_1115: Unknown result type (might be due to invalid IL or missing references)
		//IL_1131: Unknown result type (might be due to invalid IL or missing references)
		//IL_1136: Unknown result type (might be due to invalid IL or missing references)
		if (panel_0 == null || columnThemePalette_0 == null)
		{
			return;
		}
		panel_0.Children.Clear();
		if (!(double_18 >= 100.0) || !(double_19 >= 100.0))
		{
			return;
		}
		double num = 56.0;
		double num2 = 24.0;
		double num3 = (string.IsNullOrEmpty(string_0) ? 22 : 36);
		double num4 = 42.0;
		double num5 = double_18 - num - num2;
		double num6 = double_19 - num3 - num4;
		if (!(num5 >= 30.0) || !(num6 >= 30.0))
		{
			return;
		}
		if (!string.IsNullOrEmpty(string_0))
		{
			jIdmbfMImID(panel_0, 14.0, 12.0, string_0, 11.0, columnThemePalette_0.LabelPrimaryText, HorizontalAlignment.Left, VerticalAlignment.Top, bool_7: true);
		}
		double num7 = 1.0;
		double num8 = 1.0;
		if (ilist_0 != null && ilist_0.Count > 0)
		{
			num7 = ilist_0.Max((InteractionCurvePoint p) => p.M_kNm) * 1.15;
			num8 = ilist_0.Max((InteractionCurvePoint p) => p.N_kN) * 1.15;
		}
		if (columnCheckResult_0 == null || ireadOnlyList_0 == null || ireadOnlyList_0.Count <= 0)
		{
			if (ireadOnlyList_0 != null && ireadOnlyList_0.Count > 0)
			{
				num7 = Math.Max(num7, ireadOnlyList_0.Max((ColumnCheckResult r) => r.Mxy_star) * 1.15);
				num8 = Math.Max(num8, ireadOnlyList_0.Max((ColumnCheckResult r) => r.Nz) * 1.15);
			}
		}
		else
		{
			List<ColumnCheckResult> list = ireadOnlyList_0.Where((ColumnCheckResult r) => r.Group == columnCheckResult_0.Group).ToList();
			if (list.Count > 0)
			{
				num7 = Math.Max(num7, list.Max((ColumnCheckResult r) => r.Mxy_star) * 1.15);
				num8 = Math.Max(num8, list.Max((ColumnCheckResult r) => r.Nz) * 1.15);
			}
		}
		if (!(num7 >= 10.0) || double.IsNaN(num7) || double.IsInfinity(num7))
		{
			num7 = 200.0;
		}
		if (!(num8 >= 10.0) || double.IsNaN(num8) || double.IsInfinity(num8))
		{
			num8 = 2000.0;
		}
		vdAmb2hIYYm(panel_0, num, num3, num, double_19 - num4, columnThemePalette_0.ChartAxes, 1.5);
		vdAmb2hIYYm(panel_0, num, double_19 - num4, double_18 - num2, double_19 - num4, columnThemePalette_0.ChartAxes, 1.5);
		for (int num9 = 1; num9 <= 4; num9++)
		{
			double num10 = double_19 - num4 - num6 * (double)num9 / 4.0;
			vdAmb2hIYYm(panel_0, num, num10, double_18 - num2, num10, columnThemePalette_0.ChartGrid, 0.7, bool_7: true);
			double value = num8 * (double)num9 / 4.0;
			jIdmbfMImID(panel_0, num - 6.0, num10, $"{value:F0}", 8.5, columnThemePalette_0.TextMuted, HorizontalAlignment.Right);
			double num11 = num + num5 * (double)num9 / 4.0;
			vdAmb2hIYYm(panel_0, num11, num3, num11, double_19 - num4, columnThemePalette_0.ChartGrid, 0.7, bool_7: true);
			double value2 = num7 * (double)num9 / 4.0;
			jIdmbfMImID(panel_0, num11, double_19 - num4 + 6.0, $"{value2:F0}", 8.5, columnThemePalette_0.TextMuted, HorizontalAlignment.Center, VerticalAlignment.Top);
		}
		if (columnCheckResult_0 != null)
		{
			double num12 = double_19 - num4 - columnCheckResult_0.Nz / num8 * num6;
			double num13 = num + columnCheckResult_0.Mxy_star / num7 * num5;
			if (!(num12 < num3) && num12 <= double_19 - num4 && !double.IsNaN(num13))
			{
				vdAmb2hIYYm(panel_0, num, num12, Math.Max(num, Math.Min(double_18 - num2, num13)), num12, columnThemePalette_0.ChartCurveFsThreshold, 0.9, bool_7: true);
				jIdmbfMImID(panel_0, num - 6.0, num12, $"{columnCheckResult_0.Nz:F0}", 8.5, columnThemePalette_0.ChartCurveFsThreshold, HorizontalAlignment.Right, VerticalAlignment.Center, bool_7: true);
			}
			if (num13 >= num && num13 <= double_18 - num2 && !double.IsNaN(num12))
			{
				vdAmb2hIYYm(panel_0, num13, Math.Max(num3, Math.Min(double_19 - num4, num12)), num13, double_19 - num4, columnThemePalette_0.ChartCurveFsThreshold, 0.9, bool_7: true);
				jIdmbfMImID(panel_0, num13, double_19 - num4 + 6.0, $"{columnCheckResult_0.Mxy_star:F1}", 8.5, columnThemePalette_0.ChartCurveFsThreshold, HorizontalAlignment.Center, VerticalAlignment.Top, bool_7: true);
			}
		}
		jIdmbfMImID(panel_0, num + 6.0, num3 - 4.0, "Nz (kN)", 9.5, columnThemePalette_0.TextMuted, HorizontalAlignment.Left, VerticalAlignment.Bottom, bool_7: true);
		jIdmbfMImID(panel_0, double_18 - num2, double_19 - num4 + 22.0, "Mxy* (kNm)", 9.5, columnThemePalette_0.TextMuted, HorizontalAlignment.Right, VerticalAlignment.Top, bool_7: true);
		if (ilist_0 != null && ilist_0.Count > 1)
		{
			PointCollection pointCollection = new PointCollection();
			foreach (InteractionCurvePoint item in ilist_0)
			{
				double num14 = num + item.M_kNm / num7 * num5;
				double num15 = double_19 - num4 - item.N_kN / num8 * num6;
				if (!double.IsNaN(num14) && !double.IsNaN(num15) && !double.IsInfinity(num14) && !double.IsInfinity(num15))
				{
					pointCollection.Add(new Point(num14, num15));
				}
			}
			if (pointCollection.Count > 2)
			{
				Polygon element = new Polygon
				{
					Points = pointCollection,
					Fill = columnThemePalette_0.ChartCurveDesignFill,
					Stroke = Brushes.Transparent
				};
				panel_0.Children.Add(element);
				Polyline element2 = new Polyline
				{
					Points = pointCollection,
					Stroke = columnThemePalette_0.ChartCurveDesign,
					StrokeThickness = 2.4,
					StrokeLineJoin = PenLineJoin.Round
				};
				panel_0.Children.Add(element2);
			}
		}
		if (columnCheckResult_0 == null)
		{
			if (ireadOnlyList_0 == null || ireadOnlyList_0.Count <= 0)
			{
				return;
			}
			{
				foreach (ColumnCheckResult item2 in ireadOnlyList_0)
				{
					double num16 = num + item2.Mxy_star / num7 * num5;
					double num17 = double_19 - num4 - item2.Nz / num8 * num6;
					if (!double.IsNaN(num16) && !double.IsNaN(num17) && !double.IsInfinity(num16) && !double.IsInfinity(num17))
					{
						Ellipse element3 = new Ellipse
						{
							Width = 5.5,
							Height = 5.5,
							Fill = ((!item2.IsPass) ? columnThemePalette_0.ChartDemandFail : columnThemePalette_0.ChartDemandPass),
							Opacity = 0.55
						};
						Canvas.SetLeft(element3, num16 - 2.75);
						Canvas.SetTop(element3, num17 - 2.75);
						panel_0.Children.Add(element3);
					}
				}
				return;
			}
		}
		double num18 = num + columnCheckResult_0.Mxy_star / num7 * num5;
		double num19 = double_19 - num4 - columnCheckResult_0.Nz / num8 * num6;
		Brush brush = ((!columnCheckResult_0.IsPass) ? columnThemePalette_0.ChartDemandFail : columnThemePalette_0.ChartDemandPass);
		double double_20 = num;
		double double_21 = double_19 - num4;
		double fS = columnCheckResult_0.FS;
		if (!(fS <= 0.0) && fS < 50.0 && !double.IsNaN(fS))
		{
			double num20 = columnCheckResult_0.Mxy_star * fS;
			double num21 = columnCheckResult_0.Nz * fS;
			if (ilist_0 != null && ilist_0.Count > 1)
			{
				double num22 = Math.Sqrt(columnCheckResult_0.Nz * columnCheckResult_0.Nz + columnCheckResult_0.Mxy_star * columnCheckResult_0.Mxy_star);
				if (num22 > 1E-06)
				{
					double num23 = columnCheckResult_0.Mxy_star / num22;
					double num24 = columnCheckResult_0.Nz / num22;
					double num25 = 0.0;
					for (int num26 = 0; num26 < ilist_0.Count - 1; num26++)
					{
						double m_kNm = ilist_0[num26].M_kNm;
						double n_kN = ilist_0[num26].N_kN;
						double m_kNm2 = ilist_0[num26 + 1].M_kNm;
						double n_kN2 = ilist_0[num26 + 1].N_kN;
						double num27 = m_kNm2 - m_kNm;
						double num28 = n_kN2 - n_kN;
						double num29 = num27 * num24 - num28 * num23;
						if (Math.Abs(num29) >= 1E-12)
						{
							double num30 = (n_kN * num23 - m_kNm * num24) / num29;
							double num31 = ((Math.Abs(num23) <= 1E-06) ? ((n_kN + num30 * num28) / num24) : ((m_kNm + num30 * num27) / num23));
							if (num31 > 1E-06 && num30 >= -1E-06 && num30 <= 1.000001 && (num25 == 0.0 || Math.Abs(num31 - num22 * fS) < Math.Abs(num25 - num22 * fS)))
							{
								num25 = num31;
							}
						}
					}
					InteractionCurvePoint interactionCurvePoint2 = ilist_0.Last();
					InteractionCurvePoint interactionCurvePoint3 = ilist_0.First();
					double num32 = interactionCurvePoint3.M_kNm - interactionCurvePoint2.M_kNm;
					double num33 = interactionCurvePoint3.N_kN - interactionCurvePoint2.N_kN;
					double num34 = num32 * num24 - num33 * num23;
					if (!(Math.Abs(num34) <= 1E-12))
					{
						double num35 = (interactionCurvePoint2.N_kN * num23 - interactionCurvePoint2.M_kNm * num24) / num34;
						double num36 = ((Math.Abs(num23) <= 1E-06) ? ((interactionCurvePoint2.N_kN + num35 * num33) / num24) : ((interactionCurvePoint2.M_kNm + num35 * num32) / num23));
						if (num36 > 1E-06 && num35 >= -1E-06 && num35 <= 1.000001 && (num25 == 0.0 || Math.Abs(num36 - num22 * fS) < Math.Abs(num25 - num22 * fS)))
						{
							num25 = num36;
						}
					}
					if (num25 > 0.0)
					{
						num20 = num25 * num23;
						num21 = num25 * num24;
					}
				}
			}
			double num37 = num + num20 / num7 * num5;
			double num38 = double_19 - num4 - num21 / num8 * num6;
			if (!double.IsNaN(num37) && !double.IsNaN(num38) && !double.IsInfinity(num37) && !double.IsInfinity(num38))
			{
				vdAmb2hIYYm(panel_0, double_20, double_21, num37, num38, columnThemePalette_0.ChartNeutralAxis, 1.1, bool_7: true);
				Ellipse element4 = new Ellipse
				{
					Width = 8.0,
					Height = 8.0,
					Fill = columnThemePalette_0.CanvasBackground,
					Stroke = columnThemePalette_0.ChartNeutralAxis,
					StrokeThickness = 1.6
				};
				Canvas.SetLeft(element4, num37 - 4.0);
				Canvas.SetTop(element4, num38 - 4.0);
				panel_0.Children.Add(element4);
			}
		}
		if (!double.IsNaN(num18) && !double.IsNaN(num19) && !double.IsInfinity(num18) && !double.IsInfinity(num19))
		{
			Ellipse element5 = new Ellipse
			{
				Width = 11.0,
				Height = 11.0,
				Fill = brush,
				Stroke = columnThemePalette_0.LabelPrimaryText,
				StrokeThickness = 1.5
			};
			Canvas.SetLeft(element5, num18 - 5.5);
			Canvas.SetTop(element5, num19 - 5.5);
			panel_0.Children.Add(element5);
			HorizontalAlignment horizontalAlignment = ((!(num18 <= double_18 - num2 - 90.0)) ? HorizontalAlignment.Right : HorizontalAlignment.Left);
			double double_22 = ((horizontalAlignment != HorizontalAlignment.Right) ? (num18 + 9.0) : (num18 - 9.0));
			jIdmbfMImID(panel_0, double_22, num19 - 8.0, $"({columnCheckResult_0.Mxy_star:F1}, {columnCheckResult_0.Nz:F0})", 8.5, brush, horizontalAlignment, VerticalAlignment.Center, bool_7: true);
		}
		if (bool_7)
		{
			StackPanel stackPanel = new StackPanel();
			stackPanel.Children.Add(new TextBlock
			{
				Text = (columnCheckResult_0.Group ?? columnCheckResult_0.Label) + " | " + columnCheckResult_0.Story,
				FontSize = 9.0,
				FontWeight = FontWeights.Bold,
				Foreground = columnThemePalette_0.LabelPrimaryText
			});
			stackPanel.Children.Add(new TextBlock
			{
				Text = (columnCheckResult_0.Combo ?? ""),
				FontSize = 8.5,
				Foreground = columnThemePalette_0.TextMuted
			});
			stackPanel.Children.Add(new TextBlock
			{
				Text = $"FS = {columnCheckResult_0.FS:F2} ({((!columnCheckResult_0.IsPass) ? "KHONG DAT" : "DAT")})",
				FontSize = 9.0,
				FontWeight = FontWeights.Bold,
				Foreground = brush
			});
			Border border = new Border
			{
				Child = stackPanel,
				Background = columnThemePalette_0.LabelBoxBackground,
				BorderBrush = columnThemePalette_0.LabelBoxBorder,
				BorderThickness = new Thickness(0.9),
				CornerRadius = new CornerRadius(2.0),
				Padding = new Thickness(7.0, 4.0, 7.0, 4.0)
			};
			border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double val = num + 6.0;
			double num39 = double_18 - num2;
			Size desiredSize = border.DesiredSize;
			Canvas.SetLeft(border, Math.Max(val, num39 - desiredSize.Width - 4.0));
			Canvas.SetTop(border, num3 + 4.0);
			panel_0.Children.Add(border);
		}
	}

	private static void vdAmb2hIYYm(Panel panel_0, double double_18, double double_19, double double_20, double double_21, Brush brush_0, double double_22, bool bool_7 = false)
	{
		Line line = new Line
		{
			X1 = double_18,
			Y1 = double_19,
			X2 = double_20,
			Y2 = double_21,
			Stroke = brush_0,
			StrokeThickness = double_22,
			IsHitTestVisible = false
		};
		if (bool_7)
		{
			line.StrokeDashArray = new DoubleCollection(new double[2] { 3.5, 3.0 });
		}
		panel_0.Children.Add(line);
	}

	private static void jIdmbfMImID(Panel panel_0, double double_18, double double_19, string string_0, double double_20, Brush brush_0, HorizontalAlignment horizontalAlignment_0 = HorizontalAlignment.Center, VerticalAlignment verticalAlignment_0 = VerticalAlignment.Center, bool bool_7 = false, double double_21 = 0.0)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(string_0))
		{
			TextBlock textBlock = new TextBlock
			{
				Text = string_0,
				FontSize = double_20,
				Foreground = brush_0,
				FontWeight = ((!bool_7) ? FontWeights.Normal : FontWeights.SemiBold),
				IsHitTestVisible = false
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Size desiredSize = textBlock.DesiredSize;
			double width = desiredSize.Width;
			desiredSize = textBlock.DesiredSize;
			double height = desiredSize.Height;
			double length = double_18;
			if (horizontalAlignment_0 == HorizontalAlignment.Right)
			{
				length = double_18 - width;
			}
			else if (horizontalAlignment_0 == HorizontalAlignment.Center)
			{
				length = double_18 - width / 2.0;
			}
			double length2 = double_19;
			if (verticalAlignment_0 == VerticalAlignment.Bottom)
			{
				length2 = double_19 - height;
			}
			else if (verticalAlignment_0 == VerticalAlignment.Center)
			{
				length2 = double_19 - height / 2.0;
			}
			if (Math.Abs(double_21) > 0.01)
			{
				textBlock.RenderTransform = new RotateTransform(double_21, width / 2.0, height / 2.0);
			}
			Canvas.SetLeft(textBlock, length);
			Canvas.SetTop(textBlock, length2);
			panel_0.Children.Add(textBlock);
		}
	}

	private void B1NmbIduRYT(object sender, SizeChangedEventArgs e)
	{
		j32mbaM1DfS();
	}

	private void z5hmbyv1gEy(object sender, MouseWheelEventArgs e)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ((FrameworkElement)PlanCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PlanCanvas).ActualHeight;
		if (actualWidth >= 100.0 && !(actualHeight < 100.0))
		{
			double num = 82.0 + Math.Max(40.0, actualWidth - 82.0 - 44.0) / 2.0;
			double num2 = 62.0 + Math.Max(40.0, actualHeight - 62.0 - 46.0) / 2.0;
			Point position = e.GetPosition((IInputElement)PlanCanvas);
			double num3 = s0mmvkZXJuX;
			double num4 = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
			double num5 = Math.Max(0.2, Math.Min(15.0, num3 * num4));
			double num6 = num5 / num3;
			s0mmvkZXJuX = num5;
			uSymvAUTUA9 = position.X - num - (position.X - num - uSymvAUTUA9) * num6;
			kiImvFDV8Sm = position.Y - num2 - (position.Y - num2 - kiImvFDV8Sm) * num6;
			j32mbaM1DfS();
			e.Handled = true;
		}
	}

	private void UabmbSCYIqv()
	{
		s0mmvkZXJuX = 1.0;
		uSymvAUTUA9 = 0.0;
		kiImvFDV8Sm = 0.0;
		j32mbaM1DfS();
	}

	private void lGfmbWmuHf5(Point point_3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		iQ8mvYikCAp = point_3;
		vXDmvdQGqM7 = true;
		((FrameworkElement)PlanCanvas).Cursor = Cursors.SizeAll;
		((UIElement)PlanCanvas).CaptureMouse();
	}

	private void xV9mb8n1W64()
	{
		if (vXDmvdQGqM7)
		{
			vXDmvdQGqM7 = false;
			if (((UIElement)PlanCanvas).IsMouseCaptured)
			{
				((UIElement)PlanCanvas).ReleaseMouseCapture();
			}
			((FrameworkElement)PlanCanvas).Cursor = Cursors.Arrow;
		}
	}

	private void ghHmb5fZQ50(object sender, MouseButtonEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle)
		{
			if (e.ClickCount != 2)
			{
				lGfmbWmuHf5(e.GetPosition((IInputElement)PlanCanvas));
				e.Handled = true;
			}
			else
			{
				xV9mb8n1W64();
				UabmbSCYIqv();
				e.Handled = true;
			}
		}
	}

	private void znFmbu4Fjhr(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Middle)
		{
			xV9mb8n1W64();
			e.Handled = true;
		}
	}

	private void LTQmb1RS1Ge(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		lGfmbWmuHf5(e.GetPosition((IInputElement)PlanCanvas));
		e.Handled = true;
	}

	private void bcamb7veZTF(object sender, MouseButtonEventArgs e)
	{
		xV9mb8n1W64();
		e.Handled = true;
	}

	private void XtLmbOdvtcN(object sender, MouseEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (vXDmvdQGqM7)
		{
			if (e.MiddleButton == MouseButtonState.Pressed || e.RightButton == MouseButtonState.Pressed)
			{
				Point position = e.GetPosition((IInputElement)PlanCanvas);
				uSymvAUTUA9 += position.X - iQ8mvYikCAp.X;
				kiImvFDV8Sm += position.Y - iQ8mvYikCAp.Y;
				iQ8mvYikCAp = position;
				j32mbaM1DfS();
			}
			else
			{
				xV9mb8n1W64();
			}
		}
	}

	private PlanViewport wXBmbq7S9xA(double double_18, double double_19, IList<ColumnPlanItem> ilist_0, double double_20, double double_21, double double_22, bool bool_7)
	{
		PlanViewport planViewport = new PlanViewport
		{
			zS9vBRtS32f = false,
			Width = double_18,
			Height = double_19
		};
		if (ilist_0 == null || ilist_0.Count == 0 || double_18 < 100.0 || !(double_19 >= 100.0))
		{
			return planViewport;
		}
		List<double> list_ = (from v in ilist_0.Select((ColumnPlanItem c) => c.X).Distinct()
			orderby v
			select v).ToList();
		List<double> list_2 = (from v in ilist_0.Select((ColumnPlanItem c) => c.Y).Distinct()
			orderby v
			select v).ToList();
		planViewport.AKYvB6bJpRj = ((P4Imvo2pEnU.GridXs != null && P4Imvo2pEnU.GridXs.Count > 0) ? P4Imvo2pEnU.GridXs.ToList() : LFImbADEugw(list_, 0.05));
		planViewport.YnmvBrZ7Uo9 = ((P4Imvo2pEnU.GridYs != null && P4Imvo2pEnU.GridYs.Count > 0) ? P4Imvo2pEnU.GridYs.ToList() : LFImbADEugw(list_2, 0.05));
		planViewport.uBVvBJ7LL1a = 82.0;
		planViewport.V3SvBDV57tQ = 44.0;
		planViewport.LUOvBbeFp7q = ((!bool_7) ? 62 : 74);
		planViewport.iyavBvYRZ6N = 46.0;
		planViewport.OSlvBBuQYSx = Math.Max(40.0, double_18 - planViewport.uBVvBJ7LL1a - planViewport.V3SvBDV57tQ);
		planViewport.GiSvBG0vAtU = Math.Max(40.0, double_19 - planViewport.LUOvBbeFp7q - planViewport.iyavBvYRZ6N);
		double num = ilist_0.Min((ColumnPlanItem c) => c.X);
		double num2 = ilist_0.Max((ColumnPlanItem c) => c.X);
		double num3 = ilist_0.Min((ColumnPlanItem c) => c.Y);
		double num4 = ilist_0.Max((ColumnPlanItem c) => c.Y);
		if (planViewport.AKYvB6bJpRj.Count > 0)
		{
			num = Math.Min(num, planViewport.AKYvB6bJpRj.Min());
			num2 = Math.Max(num2, planViewport.AKYvB6bJpRj.Max());
		}
		if (planViewport.YnmvBrZ7Uo9.Count > 0)
		{
			num3 = Math.Min(num3, planViewport.YnmvBrZ7Uo9.Min());
			num4 = Math.Max(num4, planViewport.YnmvBrZ7Uo9.Max());
		}
		double num5 = num2 - num;
		double num6 = num4 - num3;
		if (!(num5 >= 0.1))
		{
			num5 = 1.0;
		}
		if (num6 < 0.1)
		{
			num6 = 1.0;
		}
		double val = planViewport.OSlvBBuQYSx / num5;
		double val2 = planViewport.GiSvBG0vAtU / num6;
		double num7 = Math.Min(val, val2) * 0.85;
		planViewport.Scale = Math.Max(0.001, num7 * double_20);
		planViewport.vnjvBhNOHnL = planViewport.Scale / 1000.0;
		planViewport.CenterX = planViewport.uBVvBJ7LL1a + planViewport.OSlvBBuQYSx / 2.0 + double_21;
		planViewport.CenterY = planViewport.LUOvBbeFp7q + planViewport.GiSvBG0vAtU / 2.0 + double_22;
		planViewport.DBgvBwqq4k5 = (num + num2) / 2.0;
		planViewport.nlsvBQt0ieI = (num3 + num4) / 2.0;
		planViewport.zS9vBRtS32f = true;
		return planViewport;
	}

	private void Df4mbg62TyR(object sender, MouseButtonEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Point position = e.GetPosition((IInputElement)PlanCanvas);
			List<ColumnPlanItem> planColumnItems = P4Imvo2pEnU.PlanColumnItems;
			PlanViewport planViewport = wXBmbq7S9xA(((FrameworkElement)PlanCanvas).ActualWidth, ((FrameworkElement)PlanCanvas).ActualHeight, planColumnItems, s0mmvkZXJuX, uSymvAUTUA9, kiImvFDV8Sm, bool_7: false);
			if (!planViewport.zS9vBRtS32f)
			{
				return;
			}
			ColumnPlanItem eCYvGgJhJDX = null;
			double num = 24.0;
			foreach (ColumnPlanItem item in planColumnItems)
			{
				double num2 = planViewport.wGKvBZFSPJC(item.X);
				double num3 = planViewport.kIWvBP1YB8E(item.Y);
				double num4 = Math.Max(item.Cx * planViewport.vnjvBhNOHnL, 12.0);
				double num5 = Math.Max(item.Cy * planViewport.vnjvBhNOHnL, 12.0);
				double num6 = position.X - num2;
				double num7 = position.Y - num3;
				if (!(Math.Abs(item.Angle) <= 0.01))
				{
					double num8 = item.Angle * Math.PI / 180.0;
					double num9 = Math.Cos(num8);
					double num10 = Math.Sin(num8);
					double num11 = num6 * num9 - num7 * num10;
					double num12 = num6 * num10 + num7 * num9;
					num6 = num11;
					num7 = num12;
				}
				if (Math.Abs(num6) <= num4 / 2.0 + 6.0 && Math.Abs(num7) <= num5 / 2.0 + 6.0)
				{
					double num13 = Math.Sqrt(num6 * num6 + num7 * num7);
					if (num13 < num)
					{
						num = num13;
						eCYvGgJhJDX = item;
					}
				}
			}
			if (eCYvGgJhJDX != null)
			{
				ColumnCheckResult columnCheckResult = null;
				if (!string.IsNullOrEmpty(eCYvGgJhJDX.UniqueName))
				{
					columnCheckResult = P4Imvo2pEnU.CheckResults.FirstOrDefault((ColumnCheckResult r) => r.Story == P4Imvo2pEnU.PlanViewStory && A03mvyP0Dtp(r.UniqueName, eCYvGgJhJDX.UniqueName));
				}
				if (columnCheckResult == null)
				{
					columnCheckResult = P4Imvo2pEnU.CheckResults.FirstOrDefault((ColumnCheckResult r) => r.Group == eCYvGgJhJDX.Group && r.Story == P4Imvo2pEnU.PlanViewStory);
				}
				P4Imvo2pEnU.SelectedCheckResult = columnCheckResult;
				P4Imvo2pEnU.SCKmZ4ANF9E(eCYvGgJhJDX.Group);
				P4Imvo2pEnU.fB9mZoNJMQL(eCYvGgJhJDX.Group);
				P4Imvo2pEnU.ShowPlanDetailPanel = true;
			}
			else
			{
				P4Imvo2pEnU.SelectedCheckResult = null;
				P4Imvo2pEnU.ShowPlanDetailPanel = false;
			}
			j32mbaM1DfS();
		}
		catch (Exception ex)
		{
			P4Imvo2pEnU.StatusText = "Loi chon cot mat bang: " + ex.Message;
		}
	}

	private void j32mbaM1DfS()
	{
		if (PlanCanvas != null)
		{
			qR7mbKokySO((Canvas)PlanCanvas, ((FrameworkElement)PlanCanvas).ActualWidth, ((FrameworkElement)PlanCanvas).ActualHeight, yBEmbRl2dZP(), P4Imvo2pEnU.PlanColumnItems, s0mmvkZXJuX, uSymvAUTUA9, kiImvFDV8Sm, bool_7: false);
		}
	}

	private void qR7mbKokySO(Canvas canvas_0, double double_18, double double_19, ColumnThemePalette columnThemePalette_0, IList<ColumnPlanItem> ilist_0, double double_20, double double_21, double double_22, bool bool_7)
	{
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0861: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		if (canvas_0 == null || columnThemePalette_0 == null)
		{
			return;
		}
		canvas_0.Children.Clear();
		PlanViewport planViewport = wXBmbq7S9xA(double_18, double_19, ilist_0, double_20, double_21, double_22, bool_7);
		if (!planViewport.zS9vBRtS32f)
		{
			return;
		}
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		if (planViewport.AKYvB6bJpRj != null)
		{
			foreach (double item in planViewport.AKYvB6bJpRj)
			{
				double val = planViewport.wGKvBZFSPJC(item);
				num = Math.Min(num, val);
				num2 = Math.Max(num2, val);
			}
		}
		if (planViewport.YnmvBrZ7Uo9 != null)
		{
			foreach (double item2 in planViewport.YnmvBrZ7Uo9)
			{
				double val2 = planViewport.kIWvBP1YB8E(item2);
				num3 = Math.Min(num3, val2);
				num4 = Math.Max(num4, val2);
			}
		}
		double num5 = double.MaxValue;
		double num6 = double.MinValue;
		double num7 = double.MinValue;
		List<(Rectangle, double, double, Border, double, double)> list = new List<(Rectangle, double, double, Border, double, double)>();
		foreach (ColumnPlanItem item3 in ilist_0)
		{
			double num8 = planViewport.wGKvBZFSPJC(item3.X);
			double num9 = planViewport.kIWvBP1YB8E(item3.Y);
			double num10 = Math.Max(item3.Cx * planViewport.vnjvBhNOHnL, 12.0);
			double num11 = Math.Max(item3.Cy * planViewport.vnjvBhNOHnL, 12.0);
			double num12 = Math.Max(num10, num11) / 2.0;
			num = Math.Min(num, num8 - num12);
			num2 = Math.Max(num2, num8 + num12);
			num3 = Math.Min(num3, num9 - num12);
			num4 = Math.Max(num4, num9 + num12);
			Brush fill;
			Brush brush;
			if (P4Imvo2pEnU.SelectedColorMode != ColorMode3D.Group)
			{
				if (P4Imvo2pEnU.SelectedColorMode != ColorMode3D.Section)
				{
					if (P4Imvo2pEnU.SelectedColorMode != ColorMode3D.FS)
					{
						if (item3.IsPass)
						{
							if (!item3.IsOverSteelRatio)
							{
								fill = columnThemePalette_0.ColumnPassFill;
								brush = columnThemePalette_0.ColumnPassStroke;
							}
							else
							{
								fill = ColumnThemePalette.pqImmy2jFRD(columnThemePalette_0.WarningBrush, 125);
								brush = columnThemePalette_0.WarningBrush;
							}
						}
						else
						{
							fill = columnThemePalette_0.ColumnFailFill;
							brush = columnThemePalette_0.ColumnFailStroke;
						}
					}
					else
					{
						if (item3.FS >= 1.0)
						{
							if (item3.FS >= 1.2)
							{
								brush = ((!(item3.FS >= 2.0)) ? columnThemePalette_0.HeatNormalBrush : columnThemePalette_0.HeatLowBrush);
							}
							else
							{
								brush = columnThemePalette_0.HeatHighBrush;
							}
						}
						else
						{
							brush = columnThemePalette_0.HeatCriticalBrush;
						}
						fill = ColumnThemePalette.pqImmy2jFRD(brush, 130);
					}
				}
				else
				{
					brush = columnThemePalette_0.FNvmmIHLIlw(item3.SectionDisplay);
					fill = ColumnThemePalette.pqImmy2jFRD(brush, 120);
				}
			}
			else
			{
				brush = columnThemePalette_0.FNvmmIHLIlw(item3.Group ?? item3.Label);
				fill = ColumnThemePalette.pqImmy2jFRD(brush, 120);
			}
			bool flag = !bool_7 && P4Imvo2pEnU.SelectedCheckResult != null && (item3.Label == P4Imvo2pEnU.SelectedCheckResult.Label || (!string.IsNullOrEmpty(item3.UniqueName) && A03mvyP0Dtp(P4Imvo2pEnU.SelectedCheckResult.UniqueName, item3.UniqueName)));
			Rectangle rectangle = new Rectangle
			{
				Width = num10,
				Height = num11,
				Fill = fill,
				Stroke = ((!flag) ? brush : columnThemePalette_0.ColumnSelectedStroke),
				StrokeThickness = ((!flag) ? 1.3 : 2.8),
				IsHitTestVisible = false
			};
			if (!(Math.Abs(item3.Angle) <= 0.01))
			{
				rectangle.RenderTransform = new RotateTransform(0.0 - item3.Angle, num10 / 2.0, num11 / 2.0);
			}
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Vertical
			};
			if (P4Imvo2pEnU.ShowPlanGroup && !string.IsNullOrEmpty(item3.Group))
			{
				stackPanel.Children.Add(new TextBlock
				{
					Text = item3.Group,
					FontSize = 8.5,
					FontWeight = FontWeights.Bold,
					Foreground = columnThemePalette_0.LabelPrimaryText,
					HorizontalAlignment = HorizontalAlignment.Center
				});
			}
			if (P4Imvo2pEnU.ShowPlanLabel && !string.IsNullOrEmpty(item3.Label) && item3.Label != item3.Group)
			{
				stackPanel.Children.Add(new TextBlock
				{
					Text = item3.Label,
					FontSize = 8.0,
					Foreground = columnThemePalette_0.LabelPrimaryText,
					HorizontalAlignment = HorizontalAlignment.Center
				});
			}
			if (P4Imvo2pEnU.ShowPlanSection && !string.IsNullOrEmpty(item3.SectionDisplay))
			{
				stackPanel.Children.Add(new TextBlock
				{
					Text = item3.SectionDisplay,
					FontSize = 8.0,
					Foreground = columnThemePalette_0.LabelDimensionText,
					HorizontalAlignment = HorizontalAlignment.Center
				});
			}
			if (P4Imvo2pEnU.ShowPlanRebar && !string.IsNullOrEmpty(item3.RebarDisplay))
			{
				stackPanel.Children.Add(new TextBlock
				{
					Text = item3.RebarDisplay,
					FontSize = 8.0,
					FontWeight = FontWeights.SemiBold,
					Foreground = columnThemePalette_0.LabelRebarText,
					HorizontalAlignment = HorizontalAlignment.Center
				});
			}
			if (P4Imvo2pEnU.ShowPlanFS)
			{
				stackPanel.Children.Add(new TextBlock
				{
					Text = $"FS={item3.FS:F2}",
					FontSize = 8.0,
					FontWeight = FontWeights.Bold,
					Foreground = ((!item3.IsPass) ? columnThemePalette_0.ChartDemandFail : columnThemePalette_0.ChartDemandPass),
					HorizontalAlignment = HorizontalAlignment.Center
				});
			}
			if (P4Imvo2pEnU.ShowPlanSteelRatio)
			{
				stackPanel.Children.Add(new TextBlock
				{
					Text = $"μ={item3.SteelRatio:F2}%",
					FontSize = 8.0,
					Foreground = ((!item3.IsOverSteelRatio) ? columnThemePalette_0.LabelDimensionText : columnThemePalette_0.WarningBrush),
					HorizontalAlignment = HorizontalAlignment.Center
				});
			}
			Border border = null;
			double num13 = 0.0;
			double num14 = 0.0;
			if (stackPanel.Children.Count > 0)
			{
				border = new Border
				{
					Child = stackPanel,
					Background = columnThemePalette_0.LabelBoxBackground,
					BorderBrush = ((!flag) ? columnThemePalette_0.LabelBoxBorder : columnThemePalette_0.ColumnSelectedStroke),
					BorderThickness = new Thickness((!flag) ? 0.6 : 1.0),
					CornerRadius = new CornerRadius(2.0),
					Padding = new Thickness(4.0, 2.0, 4.0, 2.0),
					IsHitTestVisible = false
				};
				border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				num14 = num9 + num11 / 2.0 + Math.Max(2.0, P4Imvo2pEnU.PlanTextOffset);
				Size desiredSize = border.DesiredSize;
				num13 = num8 - desiredSize.Width / 2.0;
				num5 = Math.Min(num5, num13);
				double val3 = num6;
				double num15 = num13;
				desiredSize = border.DesiredSize;
				num6 = Math.Max(val3, num15 + desiredSize.Width);
				double val4 = num7;
				double num16 = num14;
				desiredSize = border.DesiredSize;
				num7 = Math.Max(val4, num16 + desiredSize.Height);
			}
			list.Add((rectangle, num8 - num10 / 2.0, num9 - num11 / 2.0, border, num13, num14));
		}
		if (num == double.MaxValue)
		{
			num = planViewport.uBVvBJ7LL1a;
		}
		if (num2 == double.MinValue)
		{
			num2 = double_18 - planViewport.V3SvBDV57tQ;
		}
		if (num3 == double.MaxValue)
		{
			num3 = planViewport.LUOvBbeFp7q;
		}
		if (num4 == double.MinValue)
		{
			num4 = double_19 - planViewport.iyavBvYRZ6N;
		}
		double num17 = ((num5 >= double.MaxValue) ? num : Math.Min(num, num5));
		double double_23 = ((num6 <= double.MinValue) ? (num2 + 28.0) : Math.Max(num2 + 28.0, num6 + 18.0));
		double double_24 = ((num7 <= double.MinValue) ? (num4 + 28.0) : Math.Max(num4 + 28.0, num7 + 18.0));
		double num18 = ((P4Imvo2pEnU.ShowPlanDim && planViewport.AKYvB6bJpRj.Count > 1) ? 54.0 : 38.0);
		double num19 = ((P4Imvo2pEnU.ShowPlanDim && planViewport.YnmvBrZ7Uo9.Count > 1) ? 54.0 : 38.0);
		double num20 = Math.Max((!bool_7) ? 22.0 : 44.0, num3 - num18);
		double num21 = Math.Max(26.0, num17 - num19);
		if (bool_7)
		{
			string string_ = ((!string.IsNullOrWhiteSpace(P4Imvo2pEnU.PlanViewStory)) ? ("MẶT BẰNG BỐ TRÍ CỘT - TẦNG " + P4Imvo2pEnU.PlanViewStory) : "MAT BANG BO TRI COT");
			double double_25 = Math.Max(14.0, (!P4Imvo2pEnU.ShowPlanGrid) ? num17 : (num21 - 12.0));
			double double_26 = Math.Max(8.0, ((!P4Imvo2pEnU.ShowPlanGrid) ? num3 : (num20 - 12.0)) - 24.0);
			jIdmbfMImID(canvas_0, double_25, double_26, string_, 11.5, columnThemePalette_0.LabelPrimaryText, HorizontalAlignment.Left, VerticalAlignment.Top, bool_7: true);
		}
		if (P4Imvo2pEnU.ShowPlanGrid)
		{
			for (int i = 0; i < planViewport.AKYvB6bJpRj.Count; i++)
			{
				double num22 = planViewport.wGKvBZFSPJC(planViewport.AKYvB6bJpRj[i]);
				string string_2 = ((P4Imvo2pEnU.GridXNames != null && i < P4Imvo2pEnU.GridXNames.Count) ? P4Imvo2pEnU.GridXNames[i] : (i + 1).ToString(CultureInfo.InvariantCulture));
				VRQmbFtgL9Y(canvas_0, num22, num20, string_2, columnThemePalette_0);
				double double_27 = num20 + 12.0;
				vdAmb2hIYYm(canvas_0, num22, double_27, num22, double_24, columnThemePalette_0.GridLine, 0.7, bool_7: true);
			}
			for (int j = 0; j < planViewport.YnmvBrZ7Uo9.Count; j++)
			{
				double num23 = planViewport.kIWvBP1YB8E(planViewport.YnmvBrZ7Uo9[j]);
				string string_3 = ((P4Imvo2pEnU.GridYNames != null && j < P4Imvo2pEnU.GridYNames.Count) ? P4Imvo2pEnU.GridYNames[j] : ((char)(65 + j)).ToString());
				VRQmbFtgL9Y(canvas_0, num21, num23, string_3, columnThemePalette_0);
				double double_28 = num21 + 12.0;
				vdAmb2hIYYm(canvas_0, double_28, num23, double_23, num23, columnThemePalette_0.GridLine, 0.7, bool_7: true);
			}
		}
		if (P4Imvo2pEnU.ShowPlanDim && planViewport.AKYvB6bJpRj.Count > 1)
		{
			double num24 = num20 + 12.0 + 10.0;
			for (int k = 1; k < planViewport.AKYvB6bJpRj.Count; k++)
			{
				double num25 = planViewport.wGKvBZFSPJC(planViewport.AKYvB6bJpRj[k - 1]);
				double num26 = planViewport.wGKvBZFSPJC(planViewport.AKYvB6bJpRj[k]);
				double value = Math.Abs(planViewport.AKYvB6bJpRj[k] - planViewport.AKYvB6bJpRj[k - 1]);
				if (Math.Abs(num26 - num25) >= 20.0)
				{
					vdAmb2hIYYm(canvas_0, num25, num24, num26, num24, columnThemePalette_0.DimensionLine, 0.85);
					vdAmb2hIYYm(canvas_0, num25, num24 - 4.0, num25, num24 + 4.0, columnThemePalette_0.DimensionLine, 0.85);
					vdAmb2hIYYm(canvas_0, num26, num24 - 4.0, num26, num24 + 4.0, columnThemePalette_0.DimensionLine, 0.85);
					jIdmbfMImID(canvas_0, (num25 + num26) / 2.0, num24 - 10.0, $"{value:F2}m", 9.0, columnThemePalette_0.LabelDimensionText, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true);
				}
			}
		}
		if (P4Imvo2pEnU.ShowPlanDim && planViewport.YnmvBrZ7Uo9.Count > 1)
		{
			double num27 = num21 + 12.0 + 10.0;
			for (int l = 1; l < planViewport.YnmvBrZ7Uo9.Count; l++)
			{
				double num28 = planViewport.kIWvBP1YB8E(planViewport.YnmvBrZ7Uo9[l - 1]);
				double num29 = planViewport.kIWvBP1YB8E(planViewport.YnmvBrZ7Uo9[l]);
				double value2 = Math.Abs(planViewport.YnmvBrZ7Uo9[l] - planViewport.YnmvBrZ7Uo9[l - 1]);
				if (Math.Abs(num28 - num29) >= 20.0)
				{
					vdAmb2hIYYm(canvas_0, num27, num29, num27, num28, columnThemePalette_0.DimensionLine, 0.85);
					vdAmb2hIYYm(canvas_0, num27 - 4.0, num28, num27 + 4.0, num28, columnThemePalette_0.DimensionLine, 0.85);
					vdAmb2hIYYm(canvas_0, num27 - 4.0, num29, num27 + 4.0, num29, columnThemePalette_0.DimensionLine, 0.85);
					jIdmbfMImID(canvas_0, num27 - 9.0, (num28 + num29) / 2.0, $"{value2:F2}m", 9.0, columnThemePalette_0.LabelDimensionText, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true, 90.0);
				}
			}
		}
		foreach (var item4 in list)
		{
			Canvas.SetLeft(item4.Item1, item4.Item2);
			Canvas.SetTop(item4.Item1, item4.Item3);
			canvas_0.Children.Add(item4.Item1);
			if (item4.Item4 != null)
			{
				Canvas.SetLeft(item4.Item4, item4.Item5);
				Canvas.SetTop(item4.Item4, item4.Item6);
				canvas_0.Children.Add(item4.Item4);
			}
		}
		if (!bool_7)
		{
			jIdmbfMImID(canvas_0, 12.0, double_19 - 14.0, "Click trái: Chọn cột  •  Cuộn: Zoom tại trỏ  •  Giữ chuột giữa: Pan  •  Nháy đúp giữa: Fit", 8.5, columnThemePalette_0.TextMuted, HorizontalAlignment.Left);
			jIdmbfMImID(canvas_0, double_18 - 16.0, double_19 - 14.0, $"{double_20 * 100.0:F0}%", 8.5, columnThemePalette_0.TextMuted, HorizontalAlignment.Right);
		}
	}

	private void UIpmbEybMtI(object sender, SizeChangedEventArgs e)
	{
		R2lmbko3CLN();
	}

	private void zsXmb4TGd0H(object sender, SizeChangedEventArgs e)
	{
		R2lmbko3CLN();
	}

	private void DhDmboogNV2()
	{
		R2lmbko3CLN();
	}

	private void R2lmbko3CLN()
	{
		if (Plan3DDetailSectionCanvas == null)
		{
			return;
		}
		((Panel)Plan3DDetailSectionCanvas).Children.Clear();
		ColumnCheckResult columnCheckResult = P4Imvo2pEnU.Selected3DPlanDetailItem ?? P4Imvo2pEnU.SelectedPlanDetailItem ?? P4Imvo2pEnU.SelectedCheckResult;
		if (columnCheckResult == null)
		{
			return;
		}
		double cx = ((!(P4Imvo2pEnU.Cx <= 10.0)) ? P4Imvo2pEnU.Cx : 300.0);
		double cy = ((P4Imvo2pEnU.Cy <= 10.0) ? 300.0 : P4Imvo2pEnU.Cy);
		if (!string.IsNullOrEmpty(columnCheckResult.SectionDisplay) && columnCheckResult.SectionDisplay.Contains("x"))
		{
			string[] array = columnCheckResult.SectionDisplay.Split('x');
			if (array.Length == 2)
			{
				if (double.TryParse(array[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && result > 10.0)
				{
					cx = result;
				}
				if (double.TryParse(array[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && !(result2 <= 10.0))
				{
					cy = result2;
				}
			}
		}
		double actualWidth = ((FrameworkElement)Plan3DDetailSectionCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)Plan3DDetailSectionCanvas).ActualHeight;
		if (actualWidth >= 20.0 && actualHeight >= 20.0)
		{
			OnuK6UvBLXWAII4de2pR onuK6UvBLXWAII4de2pR_ = new OnuK6UvBLXWAII4de2pR
			{
				Cx = cx,
				Cy = cy,
				Cover = (columnCheckResult.HasCalcSnapshot ? columnCheckResult.CalcCover : P4Imvo2pEnU.Cover),
				BarDiameter = ((columnCheckResult.BarDiameter <= 4.0) ? P4Imvo2pEnU.BarDiameter : columnCheckResult.BarDiameter),
				Nx = ((columnCheckResult.Nx < 2) ? P4Imvo2pEnU.Nx : columnCheckResult.Nx),
				Ny = ((columnCheckResult.Ny < 2) ? P4Imvo2pEnU.Ny : columnCheckResult.Ny),
				TotalBars = columnCheckResult.TotalBarsComputed,
				SteelRatio = columnCheckResult.SteelRatio,
				ShowSectionDim = true,
				ShowAxes = false
			};
			Db8mbhxjiZp((Panel)Plan3DDetailSectionCanvas, actualWidth, actualHeight, yBEmbRl2dZP(), onuK6UvBLXWAII4de2pR_, bool_7: true);
		}
	}

	private List<double> LFImbADEugw(List<double> list_1, double double_18)
	{
		List<double> list = new List<double>();
		foreach (double item in list_1)
		{
			if (list.Count == 0 || Math.Abs(item - list.Last()) > double_18)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static void VRQmbFtgL9Y(Panel panel_0, double double_18, double double_19, string string_0, ColumnThemePalette columnThemePalette_0)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		Ellipse element = new Ellipse
		{
			Width = 24.0,
			Height = 24.0,
			Fill = columnThemePalette_0.GridBubbleFill,
			Stroke = columnThemePalette_0.GridBubbleBorder,
			StrokeThickness = 1.4,
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element, double_18 - 12.0);
		Canvas.SetTop(element, double_19 - 12.0);
		panel_0.Children.Add(element);
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = 10.0,
			Foreground = columnThemePalette_0.GridBubbleText,
			FontWeight = FontWeights.Bold,
			IsHitTestVisible = false
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, double_18 - desiredSize.Width / 2.0);
		desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, double_19 - desiredSize.Height / 2.0);
		panel_0.Children.Add(textBlock);
	}

	private void tDtmbYR1oPN(Canvas canvas_0, double double_18, double double_19, double double_20, double double_21, Brush brush_0, double double_22, bool bool_7 = false)
	{
		vdAmb2hIYYm(canvas_0, double_18, double_19, double_20, double_21, brush_0, double_22, bool_7);
	}

	private void KcgmbdWBFpX(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: FilterOptionItem dataContext } checkBox))
		{
			return;
		}
		DataGrid dataGrid = uf8mbpaFBgJ<DataGrid>((DependencyObject)(object)checkBox);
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

	private static T uf8mbpaFBgJ<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		DependencyObject parent = VisualTreeHelper.GetParent(dependencyObject_0);
		if (parent != null)
		{
			T val = (T)(object)((parent is T) ? parent : null);
			if (val == null)
			{
				return uf8mbpaFBgJ<T>(parent);
			}
			return val;
		}
		return default;
	}

	private void al5mbz9MKdW(object sender, SizeChangedEventArgs e)
	{
		if (P4Imvo2pEnU.Etabs3DModelData != null)
		{
			xdymvXPecUN(P4Imvo2pEnU.Etabs3DModelData);
		}
		vm4mv03OVpn();
	}

	private void YWKmvViIrag(object sender, MouseButtonEventArgs e)
	{
		if (P4Imvo2pEnU.Selected3DColumn != null || P4Imvo2pEnU.SelectedCheckResult != null)
		{
			P4Imvo2pEnU.Selected3DColumn = null;
			P4Imvo2pEnU.SelectedCheckResult = null;
			vm4mv03OVpn();
		}
	}

	private void YUHmvnbnsCw(object sender, MouseButtonEventArgs e)
	{
	}

	private void G6LmvsZPG8e(bool bool_7)
	{
		CS2mBL74kwf = 1.0;
		av2mBCW16dC = 0.0;
		nlAmBiPBETc = 0.0;
		if (bool_7)
		{
			jc6mBHwM0GM = -45.0;
			pS9mBUDDVXr = 30.0;
			((FrameworkElement)Canvas3D).Tag = jc6mBHwM0GM.ToString("F0");
			PitchText = pS9mBUDDVXr.ToString("F0");
		}
		vm4mv03OVpn();
	}

	private PlanPoint3D epemvHZHHSt()
	{
		ColumnCheckResult columnCheckResult = P4Imvo2pEnU.Selected3DColumn ?? P4Imvo2pEnU.SelectedCheckResult;
		if (columnCheckResult == null)
		{
			double num = jc6mBHwM0GM * Math.PI / 180.0;
			double num2 = pS9mBUDDVXr * Math.PI / 180.0;
			double num3 = 0.0 - av2mBCW16dC;
			double num4 = (0.0 - nlAmBiPBETc) * Math.Sin(num2);
			double num5 = (0.0 - nlAmBiPBETc) * Math.Cos(num2);
			double num6 = num3 * Math.Cos(num) + num4 * Math.Sin(num);
			double num7 = (0.0 - num3) * Math.Sin(num) + num4 * Math.Cos(num);
			double num8 = num5;
			double double_ = Math.Max(gflmBNyEZJ9, Math.Min(lXymBcLsJ5p, rLRmB9Lx5Cs.X + num6));
			double double_2 = Math.Max(y4GmBTjEqGQ, Math.Min(wCBmB3nM7Bn, rLRmB9Lx5Cs.Y + num7));
			double double_3 = Math.Max(xUFmBZKmKFG, Math.Min(sJemBPa48SZ, rLRmB9Lx5Cs.Z + num8));
			return new PlanPoint3D(double_, double_2, double_3);
		}
		List<EtabsFrameInfo> list = P4Imvo2pEnU.Etabs3DModelData?.Frames;
		if (list != null)
		{
			foreach (EtabsFrameInfo item in list)
			{
				if (item.FrameType == "Column" && A03mvyP0Dtp(columnCheckResult.UniqueName, item.Name) && !(Math.Abs(Math.Min(item.Z1, item.Z2) - columnCheckResult.ZBase) >= 0.6))
				{
					return new PlanPoint3D((item.X1 + item.X2) * 0.5, (item.Y1 + item.Y2) * 0.5, (item.Z1 + item.Z2) * 0.5);
				}
			}
		}
		double num9 = ((columnCheckResult.HeightDisplay <= 0.0) ? 3.5 : (columnCheckResult.HeightDisplay / 1000.0));
		return new PlanPoint3D(columnCheckResult.X, columnCheckResult.Y, columnCheckResult.ZBase + num9 * 0.5);
	}

	private void xllmvUc8CNk(Point point_3, bool bool_7)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		GtZmBe2Kyhv = point_3;
		if (bool_7)
		{
			rgDmBlW8co2 = true;
			iS9mBMkvYvb = false;
			mxHmBxIx5Ic = epemvHZHHSt();
			((FrameworkElement)Canvas3D).Cursor = Cursors.Cross;
		}
		else
		{
			iS9mBMkvYvb = true;
			rgDmBlW8co2 = false;
			((FrameworkElement)Canvas3D).Cursor = Cursors.SizeAll;
		}
		((UIElement)Canvas3D).CaptureMouse();
	}

	private void XfXmvLw7RYa()
	{
		bool flag = rgDmBlW8co2;
		if (rgDmBlW8co2 || iS9mBMkvYvb)
		{
			rgDmBlW8co2 = false;
			iS9mBMkvYvb = false;
			if (((UIElement)Canvas3D).IsMouseCaptured)
			{
				((UIElement)Canvas3D).ReleaseMouseCapture();
			}
			((FrameworkElement)Canvas3D).Cursor = Cursors.Arrow;
			if (flag)
			{
				vm4mv03OVpn();
			}
		}
	}

	private void RBemvCJ17Aa(object sender, MouseButtonEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		if (e.ChangedButton == MouseButton.Middle)
		{
			if (e.ClickCount != 2)
			{
				bool bool_ = (Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)4;
				xllmvUc8CNk(e.GetPosition((IInputElement)Canvas3D), bool_);
				e.Handled = true;
			}
			else
			{
				XfXmvLw7RYa();
				bool bool_2 = (Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)4;
				G6LmvsZPG8e(bool_2);
				e.Handled = true;
			}
		}
	}

	private void mGBmvil9HoY(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Middle)
		{
			XfXmvLw7RYa();
			e.Handled = true;
		}
	}

	private void ASdmveAJUTF(object sender, MouseEventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		if (!rgDmBlW8co2 && !iS9mBMkvYvb)
		{
			return;
		}
		if (e.MiddleButton == MouseButtonState.Pressed || e.RightButton == MouseButtonState.Pressed)
		{
			bool flag;
			if (!(flag = (Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)4) || rgDmBlW8co2)
			{
				if (!flag && !iS9mBMkvYvb)
				{
					rgDmBlW8co2 = false;
					iS9mBMkvYvb = true;
					((FrameworkElement)Canvas3D).Cursor = Cursors.SizeAll;
				}
			}
			else
			{
				iS9mBMkvYvb = false;
				rgDmBlW8co2 = true;
				mxHmBxIx5Ic = epemvHZHHSt();
				((FrameworkElement)Canvas3D).Cursor = Cursors.Cross;
			}
			Point position = e.GetPosition((IInputElement)Canvas3D);
			double num = position.X - GtZmBe2Kyhv.X;
			double num2 = position.Y - GtZmBe2Kyhv.Y;
			if (rgDmBlW8co2)
			{
				PlanPoint3D planPoint3D2 = Ct8mv6Ejr7Y(mxHmBxIx5Ic, jc6mBHwM0GM, pS9mBUDDVXr, rLRmB9Lx5Cs);
				jc6mBHwM0GM += num * 0.45;
				pS9mBUDDVXr = Math.Max(-89.0, Math.Min(89.0, pS9mBUDDVXr + num2 * 0.45));
				PlanPoint3D planPoint3D3 = Ct8mv6Ejr7Y(mxHmBxIx5Ic, jc6mBHwM0GM, pS9mBUDDVXr, rLRmB9Lx5Cs);
				av2mBCW16dC += planPoint3D2.X - planPoint3D3.X;
				nlAmBiPBETc += planPoint3D2.Y - planPoint3D3.Y;
				GtZmBe2Kyhv = position;
				((FrameworkElement)Canvas3D).Tag = jc6mBHwM0GM.ToString("F0");
				PitchText = pS9mBUDDVXr.ToString("F0");
				vm4mv03OVpn();
			}
			else if (iS9mBMkvYvb)
			{
				double num3 = RMGmBmMEsE9 * CS2mBL74kwf;
				if (num3 < 0.1)
				{
					num3 = 1.0;
				}
				av2mBCW16dC += num / num3;
				nlAmBiPBETc -= num2 / num3;
				GtZmBe2Kyhv = position;
				vm4mv03OVpn();
			}
		}
		else
		{
			XfXmvLw7RYa();
		}
	}

	private void btamvlc0ZGG(object sender, MouseWheelEventArgs e)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ((FrameworkElement)Canvas3D).ActualWidth;
		double actualHeight = ((FrameworkElement)Canvas3D).ActualHeight;
		if (actualWidth >= 50.0 && actualHeight >= 50.0)
		{
			if (!UjWmBjDR4QY && P4Imvo2pEnU.Etabs3DModelData != null)
			{
				xdymvXPecUN(P4Imvo2pEnU.Etabs3DModelData, actualWidth, actualHeight);
			}
			Point position = e.GetPosition((IInputElement)Canvas3D);
			double cS2mBL74kwf = CS2mBL74kwf;
			double num = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
			double num2 = Math.Max(0.1, Math.Min(20.0, cS2mBL74kwf * num));
			if (Math.Abs(num2 - cS2mBL74kwf) >= 1E-06)
			{
				double num3 = ((RMGmBmMEsE9 <= 0.0001) ? 1.0 : RMGmBmMEsE9);
				double num4 = num3 * cS2mBL74kwf;
				double num5 = num3 * num2;
				double num6 = 1.0 / num5 - 1.0 / num4;
				av2mBCW16dC += (position.X - actualWidth / 2.0) * num6;
				nlAmBiPBETc -= (position.Y - actualHeight / 2.0) * num6;
				CS2mBL74kwf = num2;
				vm4mv03OVpn();
				e.Handled = true;
			}
		}
	}

	private void MPtmvMbdMcb(object sender, MouseButtonEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		bool bool_ = (Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)4;
		xllmvUc8CNk(e.GetPosition((IInputElement)Canvas3D), bool_);
		e.Handled = true;
	}

	private void b9Imv9TIAXx(object sender, MouseButtonEventArgs e)
	{
		XfXmvLw7RYa();
		e.Handled = true;
	}

	private void nAwmvxq0a4M(object sender, RoutedEventArgs e)
	{
		if (P4Imvo2pEnU != null)
		{
			ColumnCheckResult columnCheckResult = P4Imvo2pEnU.Selected3DPlanDetailItem ?? P4Imvo2pEnU.SelectedPlanDetailItem;
			if (columnCheckResult != null)
			{
				P4Imvo2pEnU.SelectedCheckResult = columnCheckResult;
			}
			((Selector)MainTabControl).SelectedIndex = 1;
			if (columnCheckResult != null)
			{
				((UIElement)MainCalculationGrid).UpdateLayout();
				((DataGrid)MainCalculationGrid).ScrollIntoView((object)columnCheckResult);
			}
		}
	}

	private void qH4mvmmd5FP(object sender, SelectionChangedEventArgs e)
	{
		if (!(sender is ComboBox { SelectedIndex: >0, SelectedIndex: var selectedIndex } comboBox))
		{
			return;
		}
		comboBox.SelectedIndex = 0;
		switch (selectedIndex)
		{
		case 4:
			if (P4Imvo2pEnU.ExportExcelCommand != null && P4Imvo2pEnU.ExportExcelCommand.CanExecute(null))
			{
				P4Imvo2pEnU.ExportExcelCommand.Execute(null);
			}
			break;
		case 3:
			if (P4Imvo2pEnU.ExportHtmlCommand != null && P4Imvo2pEnU.ExportHtmlCommand.CanExecute(null))
			{
				P4Imvo2pEnU.ExportHtmlCommand.Execute(null);
			}
			break;
		case 1:
			if (P4Imvo2pEnU.WriteUniqueNameCommand != null && P4Imvo2pEnU.WriteUniqueNameCommand.CanExecute(null))
			{
				P4Imvo2pEnU.WriteUniqueNameCommand.Execute(null);
			}
			break;
		case 2:
			if (P4Imvo2pEnU.ApplyToRevitCommand != null && P4Imvo2pEnU.ApplyToRevitCommand.CanExecute(null))
			{
				P4Imvo2pEnU.ApplyToRevitCommand.Execute(null);
			}
			break;
		}
	}

	private void exQmvjgaZA3(object sender, SizeChangedEventArgs e)
	{
		A1mmvGvg5Ej();
	}

	private void b7gmvNwa9jW(object sender, MouseWheelEventArgs e)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ((FrameworkElement)ElevCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)ElevCanvas).ActualHeight;
		if (actualWidth >= 50.0 && !(actualHeight < 50.0))
		{
			double num = 90.0 + Math.Max(50.0, actualWidth - 90.0 - 185.0) / 2.0;
			double num2 = 78.0 + Math.Max(50.0, actualHeight - 78.0 - 68.0) / 2.0;
			Point position = e.GetPosition((IInputElement)ElevCanvas);
			double qV8mvpabovm = QV8mvpabovm;
			double num3 = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
			double num4 = Math.Max(0.2, Math.Min(15.0, qV8mvpabovm * num3));
			double num5 = num4 / qV8mvpabovm;
			QV8mvpabovm = num4;
			O81mvtmvHCV = position.X - num - (position.X - num - O81mvtmvHCV) * num5;
			J6smvzP7vpQ = position.Y - num2 - (position.Y - num2 - J6smvzP7vpQ) * num5;
			A1mmvGvg5Ej();
			e.Handled = true;
		}
	}

	private void kLSmvcD2RHF()
	{
		QV8mvpabovm = 1.0;
		O81mvtmvHCV = 0.0;
		J6smvzP7vpQ = 0.0;
		A1mmvGvg5Ej();
	}

	private void uDwmvTss2HX(Point point_3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		rh9mBVsupZF = point_3;
		JNrmBn2n7ym = true;
		((FrameworkElement)ElevCanvas).Cursor = Cursors.SizeAll;
		((UIElement)ElevCanvas).CaptureMouse();
	}

	private void JFDmv3yVLcF()
	{
		if (JNrmBn2n7ym)
		{
			JNrmBn2n7ym = false;
			if (((UIElement)ElevCanvas).IsMouseCaptured)
			{
				((UIElement)ElevCanvas).ReleaseMouseCapture();
			}
			((FrameworkElement)ElevCanvas).Cursor = Cursors.Arrow;
		}
	}

	private void lPDmvZi12QZ(object sender, MouseButtonEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle)
		{
			if (e.ClickCount != 2)
			{
				uDwmvTss2HX(e.GetPosition((IInputElement)ElevCanvas));
				e.Handled = true;
			}
			else
			{
				JFDmv3yVLcF();
				kLSmvcD2RHF();
				e.Handled = true;
			}
		}
	}

	private void kuEmvPWUMIs(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Middle)
		{
			JFDmv3yVLcF();
			e.Handled = true;
		}
	}

	private void U4GmvRxC5GD(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		uDwmvTss2HX(e.GetPosition((IInputElement)ElevCanvas));
		e.Handled = true;
	}

	private void gq0mvJCtoWO(object sender, MouseButtonEventArgs e)
	{
		JFDmv3yVLcF();
		e.Handled = true;
	}

	private void NsKmvDBq5lN(object sender, MouseEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (JNrmBn2n7ym)
		{
			if (e.MiddleButton == MouseButtonState.Pressed || e.RightButton == MouseButtonState.Pressed)
			{
				Point position = e.GetPosition((IInputElement)ElevCanvas);
				O81mvtmvHCV += position.X - rh9mBVsupZF.X;
				J6smvzP7vpQ += position.Y - rh9mBVsupZF.Y;
				rh9mBVsupZF = position;
				A1mmvGvg5Ej();
			}
			else
			{
				JFDmv3yVLcF();
			}
		}
	}

	private void QatmvbgEmCf(object sender, MouseButtonEventArgs e)
	{
	}

	private void wFUmvvFjGS0(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Point position = e.GetPosition((IInputElement)ElevCanvas);
			ColumnCheckResult columnCheckResult = OpkmvBJ3Qn7(position);
			if (columnCheckResult != null)
			{
				P4Imvo2pEnU.SelectedCheckResult = columnCheckResult;
				P4Imvo2pEnU.Selected3DColumn = columnCheckResult;
				P4Imvo2pEnU.SCKmZ4ANF9E(columnCheckResult.Group);
				P4Imvo2pEnU.fB9mZoNJMQL(columnCheckResult.Group);
				P4Imvo2pEnU.ShowPlanDetailPanel = true;
			}
			else
			{
				P4Imvo2pEnU.SelectedCheckResult = null;
			}
			A1mmvGvg5Ej();
		}
		catch (Exception)
		{
		}
	}

	private ColumnCheckResult OpkmvBJ3Qn7(Point point_3)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if (eYLmBsWr4EY.Count == 0)
		{
			return null;
		}
		Rect val;
		foreach (var item in eYLmBsWr4EY)
		{
			(val, _) = item;
			if (val.Contains(point_3))
			{
				return item.Item2;
			}
		}
		double num = 25.0;
		ColumnCheckResult result = null;
		foreach (var item2 in eYLmBsWr4EY)
		{
			val = item2.Item1;
			double x = val.X;
			val = item2.Item1;
			double num2 = x + val.Width / 2.0;
			val = item2.Item1;
			double y = val.Y;
			val = item2.Item1;
			double num3 = y + val.Height / 2.0;
			double num4 = Math.Sqrt(Math.Pow(point_3.X - num2, 2.0) + Math.Pow(point_3.Y - num3, 2.0));
			if (num4 < num)
			{
				num = num4;
				result = item2.Item2;
			}
		}
		return result;
	}

	private void A1mmvGvg5Ej()
	{
		if (ElevCanvas != null)
		{
			eYLmBsWr4EY.Clear();
			pAbmvhJSF07((Canvas)ElevCanvas, ((FrameworkElement)ElevCanvas).ActualWidth, ((FrameworkElement)ElevCanvas).ActualHeight, yBEmbRl2dZP(), P4Imvo2pEnU.SelectedElevationGrid, QV8mvpabovm, O81mvtmvHCV, J6smvzP7vpQ, bool_7: false, eYLmBsWr4EY);
		}
	}

	private void pAbmvhJSF07(Canvas canvas_0, double double_18, double double_19, ColumnThemePalette columnThemePalette_0, ColumnGridLine columnGridLine_0, double double_20, double double_21, double double_22, bool bool_7, List<(Rect, ColumnCheckResult)> list_1)
	{
		//IL_1a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Unknown result type (might be due to invalid IL or missing references)
		//IL_1384: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass112_0 CS_0024_003C_003E8__locals46 = new _003C_003Ec__DisplayClass112_0();
		if (canvas_0 == null || columnThemePalette_0 == null)
		{
			return;
		}
		canvas_0.Children.Clear();
		if (!(double_18 >= 50.0) || !(double_19 >= 50.0))
		{
			return;
		}
		EtabsExportData etabs3DModelData;
		object obj;
		if (columnGridLine_0 != null)
		{
			etabs3DModelData = P4Imvo2pEnU.Etabs3DModelData;
			CS_0024_003C_003E8__locals46.HolvByXXPOE = columnGridLine_0.Direction == "X";
			CS_0024_003C_003E8__locals46.u4FvBSEYpIm = columnGridLine_0.Coordinate;
			if (etabs3DModelData != null)
			{
				List<EtabsFrameInfo> frames = etabs3DModelData.Frames;
				if (frames != null)
				{
					obj = frames.Where((EtabsFrameInfo f) => f.FrameType == "Column" && ((!CS_0024_003C_003E8__locals46.HolvByXXPOE) ? (Math.Abs(f.Y1 - CS_0024_003C_003E8__locals46.u4FvBSEYpIm) <= 0.5) : (Math.Abs(f.X1 - CS_0024_003C_003E8__locals46.u4FvBSEYpIm) <= 0.5))).ToList();
					if (obj != null)
					{
						goto IL_0098;
					}
				}
				else
				{
					obj = null;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<EtabsFrameInfo>();
			goto IL_0098;
		}
		jIdmbfMImID(canvas_0, double_18 / 2.0, double_19 / 2.0, "Chon mot khung truc tren thanh cong cu de xem mat dung.", 12.0, columnThemePalette_0.TextMuted, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true);
		return;
		IL_0098:
		List<EtabsFrameInfo> list = (List<EtabsFrameInfo>)obj;
		if (list.Count == 0 && (etabs3DModelData?.Frames == null || etabs3DModelData.Frames.Count == 0) && P4Imvo2pEnU.CheckResults != null)
		{
			foreach (ColumnCheckResult checkResult in P4Imvo2pEnU.CheckResults)
			{
				if (((!CS_0024_003C_003E8__locals46.HolvByXXPOE) ? Math.Abs(checkResult.Y - CS_0024_003C_003E8__locals46.u4FvBSEYpIm) : Math.Abs(checkResult.X - CS_0024_003C_003E8__locals46.u4FvBSEYpIm)) <= 0.5)
				{
					double num = ((checkResult.HeightDisplay <= 0.0) ? 3.5 : (checkResult.HeightDisplay / 1000.0));
					list.Add(new EtabsFrameInfo
					{
						Name = (checkResult.UniqueName ?? checkResult.Group ?? checkResult.Label),
						FrameType = "Column",
						X1 = checkResult.X,
						Y1 = checkResult.Y,
						Z1 = checkResult.ZBase,
						X2 = checkResult.X,
						Y2 = checkResult.Y,
						Z2 = checkResult.ZBase + num,
						SectionName = checkResult.SectionDisplay
					});
				}
			}
		}
		object obj2;
		if (etabs3DModelData != null)
		{
			List<EtabsFrameInfo> frames2 = etabs3DModelData.Frames;
			if (frames2 != null)
			{
				obj2 = frames2.Where((EtabsFrameInfo f) =>
				{
					if (!(f.FrameType == "Beam") && Math.Abs(f.Z1 - f.Z2) >= 0.05)
					{
						return false;
					}
					if (CS_0024_003C_003E8__locals46.HolvByXXPOE)
					{
						if (!(Math.Abs(f.X1 - CS_0024_003C_003E8__locals46.u4FvBSEYpIm) <= 0.5))
						{
							return false;
						}
						return Math.Abs(f.X2 - CS_0024_003C_003E8__locals46.u4FvBSEYpIm) <= 0.5;
					}
					return !(Math.Abs(f.Y1 - CS_0024_003C_003E8__locals46.u4FvBSEYpIm) > 0.5) && Math.Abs(f.Y2 - CS_0024_003C_003E8__locals46.u4FvBSEYpIm) <= 0.5;
				}).ToList();
				if (obj2 != null)
				{
					goto IL_00d2;
				}
			}
			else
			{
				obj2 = null;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = new List<EtabsFrameInfo>();
		goto IL_00d2;
		IL_00d2:
		List<EtabsFrameInfo> list2 = (List<EtabsFrameInfo>)obj2;
		List<EtabsStoryInfo> list3 = ((etabs3DModelData?.Stories != null && etabs3DModelData.Stories.Count > 0) ? etabs3DModelData.Stories.OrderBy((EtabsStoryInfo etabsStoryInfo) => etabsStoryInfo.Elevation).ToList() : null);
		CS_0024_003C_003E8__locals46.ry4vBWNBBss = ((!CS_0024_003C_003E8__locals46.HolvByXXPOE) ? "X" : "Y");
		List<EtabsGridInfo> list4 = ((etabs3DModelData?.Grids == null) ? new List<EtabsGridInfo>() : (from g in etabs3DModelData.Grids
			where g.Direction == CS_0024_003C_003E8__locals46.ry4vBWNBBss
			orderby g.Coordinate
			select g).ToList());
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MaxValue;
		double num5 = double.MinValue;
		foreach (EtabsFrameInfo item6 in list)
		{
			double val = ((!CS_0024_003C_003E8__locals46.HolvByXXPOE) ? item6.X1 : item6.Y1);
			num2 = Math.Min(num2, val);
			num3 = Math.Max(num3, val);
			num4 = Math.Min(num4, Math.Min(item6.Z1, item6.Z2));
			num5 = Math.Max(num5, Math.Max(item6.Z1, item6.Z2));
		}
		foreach (EtabsFrameInfo item7 in list2)
		{
			double val2 = ((!CS_0024_003C_003E8__locals46.HolvByXXPOE) ? item7.X1 : item7.Y1);
			double val3 = ((!CS_0024_003C_003E8__locals46.HolvByXXPOE) ? item7.X2 : item7.Y2);
			num2 = Math.Min(num2, Math.Min(val2, val3));
			num3 = Math.Max(num3, Math.Max(val2, val3));
			num4 = Math.Min(num4, Math.Min(item7.Z1, item7.Z2));
			num5 = Math.Max(num5, Math.Max(item7.Z1, item7.Z2));
		}
		foreach (EtabsGridInfo item8 in list4)
		{
			num2 = Math.Min(num2, item8.Coordinate);
			num3 = Math.Max(num3, item8.Coordinate);
		}
		if (list3 != null)
		{
			foreach (EtabsStoryInfo item9 in list3)
			{
				num4 = Math.Min(num4, item9.Elevation);
				num5 = Math.Max(num5, item9.Elevation);
			}
		}
		if (!(num2 <= num3) || Math.Abs(num3 - num2) < 0.1)
		{
			num2 = -5.0;
			num3 = 20.0;
		}
		if (!(num4 <= num5) || Math.Abs(num5 - num4) < 0.1)
		{
			num4 = 0.0;
			num5 = 15.0;
		}
		double num6 = Math.Max(1.0, num3 - num2);
		double num7 = Math.Max(1.0, num5 - num4);
		double num8 = 90.0;
		double num9 = ((!bool_7) ? 185 : 205);
		double num10 = ((!bool_7) ? 78 : 100);
		double num11 = 68.0;
		double num12 = Math.Max(50.0, double_18 - num8 - num9);
		double num13 = Math.Max(50.0, double_19 - num10 - num11);
		double val4 = num12 / num6;
		double val5 = num13 / num7;
		double num14 = Math.Min(val4, val5) * 0.85;
		CS_0024_003C_003E8__locals46.ckyvBufJcQm = Math.Max(0.5, num14 * double_20);
		CS_0024_003C_003E8__locals46.cqcvB5RmABa = (num2 + num3) / 2.0;
		CS_0024_003C_003E8__locals46.jYEvB7k86TA = (num4 + num5) / 2.0;
		CS_0024_003C_003E8__locals46.f8hvB89bkgQ = num8 + num12 / 2.0 + double_21;
		CS_0024_003C_003E8__locals46.pQevB1wAYe6 = num10 + num13 / 2.0 + double_22;
		List<(double, double, double, double)> list5 = new List<(double, double, double, double)>();
		double num15 = double.MaxValue;
		double num16 = double.MinValue;
		foreach (EtabsFrameInfo item10 in list2)
		{
			double s = ((!CS_0024_003C_003E8__locals46.HolvByXXPOE) ? item10.X1 : item10.Y1);
			double s2 = ((!CS_0024_003C_003E8__locals46.HolvByXXPOE) ? item10.X2 : item10.Y2);
			double num17 = CS_0024_003C_003E8__locals46.o9svBfdGWdi(s);
			double item = CS_0024_003C_003E8__locals46.wljvBIj337f(item10.Z1);
			double num18 = CS_0024_003C_003E8__locals46.o9svBfdGWdi(s2);
			double item2 = CS_0024_003C_003E8__locals46.wljvBIj337f(item10.Z2);
			list5.Add((num17, item, num18, item2));
			num15 = Math.Min(num15, Math.Min(num17, num18));
			num16 = Math.Max(num16, Math.Max(num17, num18));
		}
		Brush stroke = ColumnThemePalette.pqImmy2jFRD(columnThemePalette_0.ColumnSelectedStroke, 130);
		IReadOnlyList<ColumnCheckResult> readOnlyList;
		if (P4Imvo2pEnU.AllCheckResults == null || P4Imvo2pEnU.AllCheckResults.Count <= 0)
		{
			IReadOnlyList<ColumnCheckResult> checkResults = P4Imvo2pEnU.CheckResults;
			readOnlyList = checkResults;
		}
		else
		{
			readOnlyList = P4Imvo2pEnU.AllCheckResults;
		}
		IReadOnlyList<ColumnCheckResult> readOnlyList2 = readOnlyList;
		double num19 = double.MinValue;
		double num20 = double.MaxValue;
		List<(Line, Line, Border, double, double, Rect, ColumnCheckResult)> list6 = new List<(Line, Line, Border, double, double, Rect, ColumnCheckResult)>();
		foreach (EtabsFrameInfo IievBq5Rfm7 in list)
		{
			double num21 = ((!CS_0024_003C_003E8__locals46.HolvByXXPOE) ? IievBq5Rfm7.X1 : IievBq5Rfm7.Y1);
			double num22 = Math.Min(IievBq5Rfm7.Z1, IievBq5Rfm7.Z2);
			double num23 = Math.Max(IievBq5Rfm7.Z1, IievBq5Rfm7.Z2);
			double num24 = CS_0024_003C_003E8__locals46.o9svBfdGWdi(num21);
			double num25 = CS_0024_003C_003E8__locals46.wljvBIj337f(num22);
			double num26 = CS_0024_003C_003E8__locals46.wljvBIj337f(num23);
			double num27 = Math.Min(num26, num25);
			double num28 = Math.Max(num26, num25);
			double num29 = Math.Abs(num25 - num26);
			if (!(num29 >= 4.0))
			{
				num29 = 10.0;
			}
			List<double> list7 = new List<double>();
			foreach (var item11 in list5)
			{
				double num30 = Math.Min(item11.Item1, item11.Item3) - 6.0;
				double num31 = Math.Max(item11.Item1, item11.Item3) + 6.0;
				if (num24 >= num30 && num24 <= num31)
				{
					double val6 = ((Math.Abs(item11.Item3 - item11.Item1) <= 0.001) ? 0.5 : ((num24 - item11.Item1) / (item11.Item3 - item11.Item1)));
					val6 = Math.Max(0.0, Math.Min(1.0, val6));
					double num32 = item11.Item2 + (item11.Item4 - item11.Item2) * val6;
					if (num32 > num27 + 8.0 && num32 < num28 - 8.0)
					{
						list7.Add(num32);
					}
				}
			}
			double num33 = num27;
			double num34 = num28;
			if (list7.Count > 0)
			{
				List<double> list8 = new List<double> { num27, num28 };
				list8.AddRange(list7);
				list8.Sort();
				double num35 = -1.0;
				for (int num36 = 0; num36 < list8.Count - 1; num36++)
				{
					double num37 = list8[num36 + 1] - list8[num36];
					if (!(num37 <= num35))
					{
						num35 = num37;
						num33 = list8[num36];
						num34 = list8[num36 + 1];
					}
				}
			}
			double num38 = Math.Max(8.0, num34 - num33);
			ColumnCheckResult columnCheckResult = null;
			if (readOnlyList2 != null)
			{
				List<ColumnCheckResult> list9 = readOnlyList2.Where((ColumnCheckResult r) => A03mvyP0Dtp(r.UniqueName, IievBq5Rfm7.Name)).ToList();
				if (list9.Count > 0)
				{
					columnCheckResult = list9.FirstOrDefault((ColumnCheckResult r) => !r.IsPass) ?? list9.FirstOrDefault((ColumnCheckResult r) => r.IsOverSteelRatio) ?? list9.OrderBy((ColumnCheckResult r) => r.FS).First();
				}
			}
			bool flag = !bool_7 && columnCheckResult != null && ((P4Imvo2pEnU.SelectedCheckResult != null && P4Imvo2pEnU.SelectedCheckResult == columnCheckResult) || (P4Imvo2pEnU.Selected3DColumn != null && P4Imvo2pEnU.Selected3DColumn == columnCheckResult));
			Brush stroke2 = columnThemePalette_0.BeamLevelStroke;
			if (columnCheckResult != null)
			{
				if (P4Imvo2pEnU.SelectedColorMode != ColorMode3D.Group)
				{
					if (P4Imvo2pEnU.SelectedColorMode != ColorMode3D.Section)
					{
						if (P4Imvo2pEnU.SelectedColorMode == ColorMode3D.FS)
						{
							if (columnCheckResult.FS >= 1.0)
							{
								if (columnCheckResult.FS >= 1.2)
								{
									stroke2 = ((!(columnCheckResult.FS >= 2.0)) ? columnThemePalette_0.HeatNormalBrush : columnThemePalette_0.HeatLowBrush);
								}
								else
								{
									stroke2 = columnThemePalette_0.HeatHighBrush;
								}
							}
							else
							{
								stroke2 = columnThemePalette_0.HeatCriticalBrush;
							}
						}
						else if (P4Imvo2pEnU.ShowElevFS)
						{
							if (columnCheckResult.IsPass)
							{
								stroke2 = (columnCheckResult.IsOverSteelRatio ? columnThemePalette_0.WarningBrush : columnThemePalette_0.ColumnPassStroke);
							}
							else
							{
								stroke2 = columnThemePalette_0.ColumnFailStroke;
							}
						}
					}
					else
					{
						stroke2 = columnThemePalette_0.FNvmmIHLIlw(columnCheckResult.SectionDisplay);
					}
				}
				else
				{
					stroke2 = columnThemePalette_0.FNvmmIHLIlw(columnCheckResult.Group ?? columnCheckResult.Label);
				}
			}
			Line item3 = null;
			if (flag)
			{
				item3 = new Line
				{
					X1 = num24,
					Y1 = num25,
					X2 = num24,
					Y2 = num26,
					Stroke = stroke,
					StrokeThickness = 11.0,
					StrokeStartLineCap = PenLineCap.Round,
					StrokeEndLineCap = PenLineCap.Round,
					IsHitTestVisible = false
				};
			}
			Line item4 = new Line
			{
				X1 = num24,
				Y1 = num25,
				X2 = num24,
				Y2 = num26,
				Stroke = stroke2,
				StrokeThickness = ((!flag) ? 3.4 : 5.2),
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				IsHitTestVisible = false
			};
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Vertical,
				Margin = new Thickness(4.0, 2.0, 4.0, 2.0),
				IsHitTestVisible = false
			};
			object obj3;
			if (columnCheckResult != null)
			{
				obj3 = columnCheckResult.Group;
				if (obj3 != null)
				{
					goto IL_08da;
				}
			}
			else
			{
				obj3 = null;
			}
			if (columnCheckResult != null)
			{
				obj3 = columnCheckResult.Label;
				if (obj3 != null)
				{
					goto IL_08da;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = IievBq5Rfm7.Name;
			goto IL_08da;
			IL_08da:
			string text = (string)obj3;
			stackPanel.Children.Add(new TextBlock
			{
				Text = text,
				FontSize = 9.0,
				FontWeight = FontWeights.Bold,
				Foreground = ((!flag) ? columnThemePalette_0.LabelPrimaryText : columnThemePalette_0.ColumnSelectedStroke),
				HorizontalAlignment = HorizontalAlignment.Left
			});
			object obj4;
			if (columnCheckResult != null)
			{
				obj4 = columnCheckResult.SectionDisplay;
				if (obj4 != null)
				{
					goto IL_093f;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = IievBq5Rfm7.SectionName;
			goto IL_093f;
			IL_093f:
			string text2 = (string)obj4;
			if (P4Imvo2pEnU.ShowElevSection && !string.IsNullOrEmpty(text2))
			{
				stackPanel.Children.Add(new TextBlock
				{
					Text = text2,
					FontSize = 8.5,
					Foreground = columnThemePalette_0.LabelDimensionText,
					HorizontalAlignment = HorizontalAlignment.Left
				});
			}
			if (P4Imvo2pEnU.ShowElevRebar && columnCheckResult != null && columnCheckResult.TotalBarsComputed > 0)
			{
				string text3 = $"{columnCheckResult.TotalBarsComputed}Φ{columnCheckResult.BarDiameter:F0}";
				stackPanel.Children.Add(new TextBlock
				{
					Text = text3,
					FontSize = 8.5,
					FontWeight = FontWeights.SemiBold,
					Foreground = columnThemePalette_0.LabelRebarText,
					HorizontalAlignment = HorizontalAlignment.Left
				});
			}
			if (P4Imvo2pEnU.ShowElevFS && columnCheckResult != null)
			{
				stackPanel.Children.Add(new TextBlock
				{
					Text = $"FS={columnCheckResult.FS:F2}",
					FontSize = 8.5,
					FontWeight = FontWeights.Bold,
					Foreground = ((!columnCheckResult.IsPass) ? columnThemePalette_0.ChartDemandFail : columnThemePalette_0.ChartDemandPass),
					HorizontalAlignment = HorizontalAlignment.Left
				});
			}
			if (P4Imvo2pEnU.ShowElevSteelRatio && columnCheckResult != null)
			{
				stackPanel.Children.Add(new TextBlock
				{
					Text = $"μ={columnCheckResult.SteelRatio:F2}%",
					FontSize = 8.5,
					FontWeight = FontWeights.SemiBold,
					Foreground = ((!columnCheckResult.IsOverSteelRatio) ? columnThemePalette_0.LabelDimensionText : columnThemePalette_0.WarningBrush),
					HorizontalAlignment = HorizontalAlignment.Left
				});
			}
			Border border = new Border
			{
				Child = stackPanel,
				Background = columnThemePalette_0.LabelBoxBackground,
				BorderBrush = ((!flag) ? columnThemePalette_0.LabelBoxBorder : columnThemePalette_0.ColumnSelectedStroke),
				BorderThickness = new Thickness((!flag) ? 0.65 : 1.1),
				CornerRadius = new CornerRadius(2.0),
				IsHitTestVisible = false
			};
			border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Size desiredSize = border.DesiredSize;
			if (!(num38 >= desiredSize.Height + 8.0))
			{
				double fontSize = ((num38 >= 34.0) ? 8.5 : 7.8);
				double fontSize2 = ((num38 >= 34.0) ? 8.0 : 7.4);
				Thickness margin = ((num38 >= 34.0) ? new Thickness(4.0, 1.5, 4.0, 1.5) : new Thickness(3.0, 1.0, 3.0, 1.0));
				StackPanel stackPanel2 = new StackPanel
				{
					Orientation = Orientation.Vertical,
					Margin = margin,
					IsHitTestVisible = false
				};
				StackPanel stackPanel3 = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					IsHitTestVisible = false
				};
				stackPanel3.Children.Add(new TextBlock
				{
					Text = text,
					FontSize = fontSize,
					FontWeight = FontWeights.Bold,
					Foreground = ((!flag) ? columnThemePalette_0.LabelPrimaryText : columnThemePalette_0.ColumnSelectedStroke)
				});
				if (P4Imvo2pEnU.ShowElevSection && !string.IsNullOrEmpty(text2))
				{
					stackPanel3.Children.Add(new TextBlock
					{
						Text = " · " + text2,
						FontSize = fontSize2,
						Foreground = columnThemePalette_0.LabelDimensionText,
						VerticalAlignment = VerticalAlignment.Center
					});
				}
				stackPanel2.Children.Add(stackPanel3);
				StackPanel stackPanel4 = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					IsHitTestVisible = false
				};
				if (P4Imvo2pEnU.ShowElevRebar && columnCheckResult != null && columnCheckResult.TotalBarsComputed > 0)
				{
					stackPanel4.Children.Add(new TextBlock
					{
						Text = $"{columnCheckResult.TotalBarsComputed}Φ{columnCheckResult.BarDiameter:F0}",
						FontSize = fontSize2,
						FontWeight = FontWeights.SemiBold,
						Foreground = columnThemePalette_0.LabelRebarText
					});
				}
				if (P4Imvo2pEnU.ShowElevFS && columnCheckResult != null)
				{
					if (stackPanel4.Children.Count > 0)
					{
						stackPanel4.Children.Add(new TextBlock
						{
							Text = "  ",
							FontSize = fontSize2
						});
					}
					stackPanel4.Children.Add(new TextBlock
					{
						Text = $"FS={columnCheckResult.FS:F2}",
						FontSize = fontSize2,
						FontWeight = FontWeights.Bold,
						Foreground = ((!columnCheckResult.IsPass) ? columnThemePalette_0.ChartDemandFail : columnThemePalette_0.ChartDemandPass)
					});
				}
				if (P4Imvo2pEnU.ShowElevSteelRatio && columnCheckResult != null)
				{
					if (stackPanel4.Children.Count > 0)
					{
						stackPanel4.Children.Add(new TextBlock
						{
							Text = "  ",
							FontSize = fontSize2
						});
					}
					stackPanel4.Children.Add(new TextBlock
					{
						Text = $"μ={columnCheckResult.SteelRatio:F2}%",
						FontSize = fontSize2,
						FontWeight = FontWeights.SemiBold,
						Foreground = ((!columnCheckResult.IsOverSteelRatio) ? columnThemePalette_0.LabelDimensionText : columnThemePalette_0.WarningBrush)
					});
				}
				if (stackPanel4.Children.Count > 0)
				{
					stackPanel2.Children.Add(stackPanel4);
				}
				border.Child = stackPanel2;
				border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			}
			desiredSize = border.DesiredSize;
			double width = desiredSize.Width;
			desiredSize = border.DesiredSize;
			double height = desiredSize.Height;
			double num39 = double.MaxValue;
			double num40 = double.MaxValue;
			foreach (EtabsFrameInfo item12 in list)
			{
				if (item12 == IievBq5Rfm7)
				{
					continue;
				}
				double num41 = ((!CS_0024_003C_003E8__locals46.HolvByXXPOE) ? item12.X1 : item12.Y1);
				double val7 = Math.Min(item12.Z1, item12.Z2);
				double val8 = Math.Max(item12.Z1, item12.Z2);
				if (Math.Min(num23, val8) <= Math.Max(num22, val7) + 0.05)
				{
					continue;
				}
				double num42 = num41 - num21;
				if (num42 <= 0.05)
				{
					if (num42 < -0.05)
					{
						double num43 = Math.Abs(num24 - CS_0024_003C_003E8__locals46.o9svBfdGWdi(num41));
						if (num43 < num40)
						{
							num40 = num43;
						}
					}
				}
				else
				{
					double num44 = Math.Abs(CS_0024_003C_003E8__locals46.o9svBfdGWdi(num41) - num24);
					if (num44 < num39)
					{
						num39 = num44;
					}
				}
			}
			double num45 = num24 + 9.0;
			if (!(num39 >= width + 15.0) && num40 > num39 && (bool_7 || num24 - 9.0 - width >= 6.0))
			{
				num45 = num24 - 9.0 - width;
			}
			double num46 = (num33 + num34) / 2.0 - height / 2.0;
			if (!(num46 >= num33 + 3.0))
			{
				num46 = num33 + 3.0;
			}
			num19 = Math.Max(num19, num45 + width);
			num20 = Math.Min(num20, Math.Min(num24, num45));
			double num47 = Math.Min(num24 - 16.0, num45);
			double num48 = Math.Max(num24 + 16.0, num45 + width);
			Rect item5 = new Rect(num47, num27, num48 - num47, num29);
			list6.Add((item3, item4, border, num45, num46, item5, columnCheckResult));
		}
		double num49 = CS_0024_003C_003E8__locals46.o9svBfdGWdi(num2);
		if (!(num15 >= double.MaxValue))
		{
			num49 = Math.Min(num49, num15);
		}
		if (!(num20 >= double.MaxValue))
		{
			num49 = Math.Min(num49, num20);
		}
		double num50 = num49 - 28.0;
		double num51 = CS_0024_003C_003E8__locals46.o9svBfdGWdi(num3);
		if (!(num16 <= double.MinValue))
		{
			num51 = Math.Max(num51, num16);
		}
		double num52 = Math.Max(num51 + 28.0, (num19 <= double.MinValue) ? double.MinValue : (num19 + 18.0));
		DoubleCollection doubleCollection = new DoubleCollection(new double[2] { 4.0, 3.0 });
		((Freezable)doubleCollection).Freeze();
		if (list3 != null)
		{
			foreach (EtabsStoryInfo item13 in list3)
			{
				double num53 = CS_0024_003C_003E8__locals46.wljvBIj337f(item13.Elevation);
				Line element = new Line
				{
					X1 = num50,
					Y1 = num53,
					X2 = num52,
					Y2 = num53,
					Stroke = columnThemePalette_0.GridLine,
					StrokeThickness = 0.85,
					StrokeDashArray = doubleCollection,
					IsHitTestVisible = false
				};
				canvas_0.Children.Add(element);
				if (P4Imvo2pEnU.ShowElevStoryHeight)
				{
					TextBlock element2 = new TextBlock
					{
						Text = $"{item13.Name} ({((item13.Elevation < 0.0) ? "" : "+")}{item13.Elevation:F2}m)",
						FontSize = 9.5,
						FontWeight = FontWeights.SemiBold,
						Foreground = columnThemePalette_0.LabelDimensionText,
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element2, num52 + 8.0);
					Canvas.SetTop(element2, num53 - 7.0);
					canvas_0.Children.Add(element2);
				}
			}
		}
		double num54 = CS_0024_003C_003E8__locals46.wljvBIj337f(num5) - ((list4.Count <= 1) ? 35.0 : 48.0);
		double num55 = CS_0024_003C_003E8__locals46.wljvBIj337f(num4) + 35.0;
		foreach (EtabsGridInfo item14 in list4)
		{
			double num56 = CS_0024_003C_003E8__locals46.o9svBfdGWdi(item14.Coordinate);
			Line element3 = new Line
			{
				X1 = num56,
				Y1 = num54,
				X2 = num56,
				Y2 = num55,
				Stroke = columnThemePalette_0.GridLine,
				StrokeThickness = 0.8,
				StrokeDashArray = doubleCollection,
				IsHitTestVisible = false
			};
			canvas_0.Children.Add(element3);
			fmvmvwERi32(canvas_0, item14.Name, num56, num54 - 11.5, columnThemePalette_0);
			fmvmvwERi32(canvas_0, item14.Name, num56, num55 + 11.5, columnThemePalette_0);
		}
		if (list4.Count > 1)
		{
			double num57 = num54 + 15.0;
			for (int num58 = 1; num58 < list4.Count; num58++)
			{
				double num59 = CS_0024_003C_003E8__locals46.o9svBfdGWdi(list4[num58 - 1].Coordinate);
				double num60 = CS_0024_003C_003E8__locals46.o9svBfdGWdi(list4[num58].Coordinate);
				double value = Math.Abs(list4[num58].Coordinate - list4[num58 - 1].Coordinate);
				if (Math.Abs(num60 - num59) >= 22.0)
				{
					vdAmb2hIYYm(canvas_0, num59, num57, num60, num57, columnThemePalette_0.DimensionLine, 0.85);
					vdAmb2hIYYm(canvas_0, num59, num57 - 4.0, num59, num57 + 4.0, columnThemePalette_0.DimensionLine, 0.85);
					vdAmb2hIYYm(canvas_0, num60, num57 - 4.0, num60, num57 + 4.0, columnThemePalette_0.DimensionLine, 0.85);
					jIdmbfMImID(canvas_0, (num59 + num60) / 2.0, num57 - 9.0, $"{value:F2}m", 8.8, columnThemePalette_0.LabelDimensionText, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true);
				}
			}
		}
		if (bool_7)
		{
			double num61 = ((list4.Count <= 0) ? CS_0024_003C_003E8__locals46.wljvBIj337f(num5) : (num54 - 22.0));
			double double_23 = Math.Max(14.0, num50);
			double double_24 = Math.Max(8.0, num61 - 26.0);
			jIdmbfMImID(canvas_0, double_23, double_24, "MẶT ĐỨNG KHUNG TRỤC " + columnGridLine_0.Name, 11.5, columnThemePalette_0.LabelPrimaryText, HorizontalAlignment.Left, VerticalAlignment.Top, bool_7: true);
		}
		foreach (var item15 in list5)
		{
			Line element4 = new Line
			{
				X1 = item15.Item1,
				Y1 = item15.Item2,
				X2 = item15.Item3,
				Y2 = item15.Item4,
				Stroke = columnThemePalette_0.BeamLevelStroke,
				StrokeThickness = 2.8,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				IsHitTestVisible = false
			};
			canvas_0.Children.Add(element4);
		}
		foreach (var item16 in list6)
		{
			if (item16.Item1 != null)
			{
				canvas_0.Children.Add(item16.Item1);
			}
			canvas_0.Children.Add(item16.Item2);
		}
		foreach (var item17 in list6)
		{
			Canvas.SetLeft(item17.Item3, item17.Item4);
			Canvas.SetTop(item17.Item3, item17.Item5);
			canvas_0.Children.Add(item17.Item3);
			if (list_1 != null && item17.Item7 != null)
			{
				list_1.Add((item17.Item6, item17.Item7));
			}
		}
		if (!bool_7)
		{
			jIdmbfMImID(canvas_0, 12.0, double_19 - 16.0, $"Khung trục {columnGridLine_0.Name} ({list.Count} cột)  •  Click trái: Chọn cột  •  Cuộn: Zoom tại trỏ  •  Giữ chuột giữa: Pan  •  Nháy đúp giữa: Fit", 8.8, columnThemePalette_0.TextMuted, HorizontalAlignment.Left);
			jIdmbfMImID(canvas_0, double_18 - 16.0, double_19 - 16.0, $"{double_20 * 100.0:F0}%", 8.5, columnThemePalette_0.TextMuted, HorizontalAlignment.Right);
		}
	}

	private static void fmvmvwERi32(Panel panel_0, string string_0, double double_18, double double_19, ColumnThemePalette columnThemePalette_0)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		Ellipse element = new Ellipse
		{
			Width = 21.0,
			Height = 21.0,
			Stroke = columnThemePalette_0.GridBubbleBorder,
			StrokeThickness = 1.3,
			Fill = columnThemePalette_0.GridBubbleFill,
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element, double_18 - 10.5);
		Canvas.SetTop(element, double_19 - 10.5);
		panel_0.Children.Add(element);
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = 9.0,
			FontWeight = FontWeights.Bold,
			Foreground = columnThemePalette_0.GridBubbleText,
			IsHitTestVisible = false
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, double_18 - desiredSize.Width / 2.0);
		desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, double_19 - desiredSize.Height / 2.0);
		panel_0.Children.Add(textBlock);
	}

	private void kI2mvQV8wNL(object sender, SelectionChangedEventArgs e)
	{
		Keyboard.ClearFocus();
	}

	private PlanPoint3D Ct8mv6Ejr7Y(PlanPoint3D planPoint3D_2, double double_18, double double_19, PlanPoint3D planPoint3D_3)
	{
		double num = planPoint3D_2.X - planPoint3D_3.X;
		double num2 = planPoint3D_2.Y - planPoint3D_3.Y;
		double num3 = planPoint3D_2.Z - planPoint3D_3.Z;
		double num4 = double_18 * Math.PI / 180.0;
		double num5 = double_19 * Math.PI / 180.0;
		double num6 = num * Math.Cos(num4) - num2 * Math.Sin(num4);
		double num7 = num * Math.Sin(num4) + num2 * Math.Cos(num4);
		double num8 = num3;
		double double_20 = num6;
		double double_21 = num7 * Math.Sin(num5) + num8 * Math.Cos(num5);
		double double_22 = (0.0 - num7) * Math.Cos(num5) + num8 * Math.Sin(num5);
		return new PlanPoint3D(double_20, double_21, double_22);
	}

	private Point GCOmvrS6iNx(PlanPoint3D planPoint3D_2, double double_18, double double_19, double double_20, double double_21, double double_22)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		double num = double_18 / 2.0 + (planPoint3D_2.X + double_21) * double_20;
		double num2 = double_19 / 2.0 - (planPoint3D_2.Y + double_22) * double_20;
		return new Point(num, num2);
	}

	private void xdymvXPecUN(EtabsExportData etabsExportData_0, double double_18 = 0.0, double double_19 = 0.0)
	{
		gflmBNyEZJ9 = double.MaxValue;
		lXymBcLsJ5p = double.MinValue;
		y4GmBTjEqGQ = double.MaxValue;
		wCBmB3nM7Bn = double.MinValue;
		xUFmBZKmKFG = double.MaxValue;
		sJemBPa48SZ = double.MinValue;
		bool flag = false;
		if (etabsExportData_0.Frames != null)
		{
			foreach (EtabsFrameInfo frame in etabsExportData_0.Frames)
			{
				gflmBNyEZJ9 = Math.Min(gflmBNyEZJ9, Math.Min(frame.X1, frame.X2));
				lXymBcLsJ5p = Math.Max(lXymBcLsJ5p, Math.Max(frame.X1, frame.X2));
				y4GmBTjEqGQ = Math.Min(y4GmBTjEqGQ, Math.Min(frame.Y1, frame.Y2));
				wCBmB3nM7Bn = Math.Max(wCBmB3nM7Bn, Math.Max(frame.Y1, frame.Y2));
				xUFmBZKmKFG = Math.Min(xUFmBZKmKFG, Math.Min(frame.Z1, frame.Z2));
				sJemBPa48SZ = Math.Max(sJemBPa48SZ, Math.Max(frame.Z1, frame.Z2));
				flag = true;
			}
		}
		if (etabsExportData_0.Areas != null)
		{
			foreach (EtabsAreaInfo area in etabsExportData_0.Areas)
			{
				if (area.X != null)
				{
					for (int i = 0; i < area.NumPoints; i++)
					{
						gflmBNyEZJ9 = Math.Min(gflmBNyEZJ9, area.X[i]);
						lXymBcLsJ5p = Math.Max(lXymBcLsJ5p, area.X[i]);
						y4GmBTjEqGQ = Math.Min(y4GmBTjEqGQ, area.Y[i]);
						wCBmB3nM7Bn = Math.Max(wCBmB3nM7Bn, area.Y[i]);
						xUFmBZKmKFG = Math.Min(xUFmBZKmKFG, area.Z[i]);
						sJemBPa48SZ = Math.Max(sJemBPa48SZ, area.Z[i]);
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			rLRmB9Lx5Cs = new PlanPoint3D((gflmBNyEZJ9 + lXymBcLsJ5p) / 2.0, (y4GmBTjEqGQ + wCBmB3nM7Bn) / 2.0, (xUFmBZKmKFG + sJemBPa48SZ) / 2.0);
			double val = lXymBcLsJ5p - gflmBNyEZJ9;
			double val2 = wCBmB3nM7Bn - y4GmBTjEqGQ;
			double val3 = sJemBPa48SZ - xUFmBZKmKFG;
			double num = Math.Max(val, Math.Max(val2, val3));
			if (!(num >= 0.1))
			{
				num = 10.0;
			}
			double val4 = ((double_18 <= 50.0) ? ((FrameworkElement)Canvas3D).ActualWidth : double_18);
			double val5 = ((double_19 <= 50.0) ? ((FrameworkElement)Canvas3D).ActualHeight : double_19);
			double num2 = Math.Min(val4, val5);
			if (!(num2 >= 50.0))
			{
				num2 = 400.0;
			}
			RMGmBmMEsE9 = 0.6 * num2 / num;
			UjWmBjDR4QY = true;
		}
		else
		{
			rLRmB9Lx5Cs = new PlanPoint3D(0.0, 0.0, 0.0);
			RMGmBmMEsE9 = 10.0;
			gflmBNyEZJ9 = -10.0;
			lXymBcLsJ5p = 10.0;
			y4GmBTjEqGQ = -10.0;
			wCBmB3nM7Bn = 10.0;
			xUFmBZKmKFG = 0.0;
			sJemBPa48SZ = 10.0;
			UjWmBjDR4QY = true;
		}
	}

	private void vm4mv03OVpn()
	{
		if (Canvas3D != null)
		{
			t7Hmv2UnmWQ((Canvas)Canvas3D, ((FrameworkElement)Canvas3D).ActualWidth, ((FrameworkElement)Canvas3D).ActualHeight, yBEmbRl2dZP(), bool_7: true);
		}
	}

	private void t7Hmv2UnmWQ(Canvas canvas_0, double double_18, double double_19, ColumnThemePalette columnThemePalette_0, bool bool_7)
	{
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		if (canvas_0 == null || columnThemePalette_0 == null)
		{
			return;
		}
		canvas_0.Children.Clear();
		if (!(double_18 >= 50.0) || double_19 < 50.0)
		{
			return;
		}
		EtabsExportData etabs3DModelData = P4Imvo2pEnU.Etabs3DModelData;
		if (etabs3DModelData != null)
		{
			if (!bool_7)
			{
				xdymvXPecUN(etabs3DModelData, double_18, double_19);
			}
			else if (!UjWmBjDR4QY)
			{
				xdymvXPecUN(etabs3DModelData, double_18, double_19);
			}
			double double_20 = RMGmBmMEsE9 * ((!bool_7) ? 1.0 : CS2mBL74kwf);
			double double_21 = (bool_7 ? av2mBCW16dC : 0.0);
			double double_22 = ((!bool_7) ? 0.0 : nlAmBiPBETc);
			List<PlanDrawingShape> list = new List<PlanDrawingShape>();
			if (!bool_7)
			{
				jIdmbfMImID(canvas_0, 14.0, 10.0, "MÔ HÌNH TỔNG THỂ 3D", 11.5, columnThemePalette_0.LabelPrimaryText, HorizontalAlignment.Left, VerticalAlignment.Top, bool_7: true);
			}
			bool flag = Math.Abs(pS9mBUDDVXr - 90.0) < 0.1;
			bool flag2 = !string.IsNullOrEmpty(P4Imvo2pEnU.View3DStory) && P4Imvo2pEnU.View3DStory != "<Tất cả>";
			double num = 0.0;
			if (flag2 && etabs3DModelData.Stories != null)
			{
				EtabsStoryInfo etabsStoryInfo = etabs3DModelData.Stories.FirstOrDefault((EtabsStoryInfo etabsStoryInfo_0) => etabsStoryInfo_0.Name == P4Imvo2pEnU.View3DStory);
				if (etabsStoryInfo == null)
				{
					flag2 = false;
				}
				else
				{
					num = etabsStoryInfo.Elevation;
				}
			}
			if (P4Imvo2pEnU.Show3DGrids && etabs3DModelData.Grids != null)
			{
				double num2 = ((etabs3DModelData.Stories == null || etabs3DModelData.Stories.Count <= 0) ? xUFmBZKmKFG : etabs3DModelData.Stories.Min((EtabsStoryInfo s) => s.Elevation));
				double double_23 = (flag2 ? num : num2);
				foreach (EtabsGridInfo grid in etabs3DModelData.Grids)
				{
					if (!(grid.Direction == "X"))
					{
						double coordinate = grid.Coordinate;
						list.Add(new PlanDrawingShape
						{
							Type = "Grid",
							Points = new List<PlanPoint3D>
							{
								new PlanPoint3D(gflmBNyEZJ9, coordinate, double_23),
								new PlanPoint3D(lXymBcLsJ5p, coordinate, double_23)
							},
							StrokeBrush = columnThemePalette_0.GridLine,
							StrokeThickness = 0.85
						});
						list.Add(new PlanDrawingShape
						{
							Type = "Label",
							Points = new List<PlanPoint3D>
							{
								new PlanPoint3D(gflmBNyEZJ9 - 1.0, coordinate, double_23)
							},
							FillBrush = columnThemePalette_0.TextMuted,
							LabelText = grid.Name
						});
					}
					else
					{
						double coordinate2 = grid.Coordinate;
						list.Add(new PlanDrawingShape
						{
							Type = "Grid",
							Points = new List<PlanPoint3D>
							{
								new PlanPoint3D(coordinate2, y4GmBTjEqGQ, double_23),
								new PlanPoint3D(coordinate2, wCBmB3nM7Bn, double_23)
							},
							StrokeBrush = columnThemePalette_0.GridLine,
							StrokeThickness = 0.85
						});
						list.Add(new PlanDrawingShape
						{
							Type = "Label",
							Points = new List<PlanPoint3D>
							{
								new PlanPoint3D(coordinate2, y4GmBTjEqGQ - 1.0, double_23)
							},
							FillBrush = columnThemePalette_0.TextMuted,
							LabelText = grid.Name
						});
					}
				}
			}
			if (P4Imvo2pEnU.Show3DGrids && etabs3DModelData.Stories != null && !flag)
			{
				double double_24 = (y4GmBTjEqGQ + wCBmB3nM7Bn) / 2.0;
				foreach (EtabsStoryInfo story in etabs3DModelData.Stories)
				{
					list.Add(new PlanDrawingShape
					{
						Type = "Grid",
						Points = new List<PlanPoint3D>
						{
							new PlanPoint3D(gflmBNyEZJ9, double_24, story.Elevation),
							new PlanPoint3D(lXymBcLsJ5p, double_24, story.Elevation)
						},
						StrokeBrush = columnThemePalette_0.GridLine,
						StrokeThickness = 0.6
					});
					list.Add(new PlanDrawingShape
					{
						Type = "Label",
						Points = new List<PlanPoint3D>
						{
							new PlanPoint3D(gflmBNyEZJ9 - 1.8, double_24, story.Elevation)
						},
						FillBrush = columnThemePalette_0.LabelDimensionText,
						LabelText = $"{story.Name} ({story.Elevation:F2}m)"
					});
				}
			}
			if (P4Imvo2pEnU.Show3DSlabs && (!bool_7 || !rgDmBlW8co2) && etabs3DModelData.Areas != null)
			{
				Brush fillBrush = ColumnThemePalette.U2Wmm81tytl(columnThemePalette_0.Viewport3DFloorColor);
				Brush strokeBrush = ColumnThemePalette.U2Wmm81tytl(columnThemePalette_0.Viewport3DFloorLineColor);
				foreach (EtabsAreaInfo area in etabs3DModelData.Areas)
				{
					if (area.X != null && area.NumPoints >= 3)
					{
						List<PlanPoint3D> list2 = new List<PlanPoint3D>(area.NumPoints);
						for (int num3 = 0; num3 < area.NumPoints; num3++)
						{
							list2.Add(new PlanPoint3D(area.X[num3], area.Y[num3], area.Z[num3]));
						}
						if (!flag2 || list2.Count <= 0 || !(Math.Abs(list2[0].Z - num) > 0.1))
						{
							list.Add(new PlanDrawingShape
							{
								Type = "Slab",
								Points = list2,
								FillBrush = fillBrush,
								StrokeBrush = strokeBrush,
								StrokeThickness = 0.6
							});
						}
					}
				}
			}
			if (P4Imvo2pEnU.Show3DBeams && etabs3DModelData.Frames != null)
			{
				foreach (EtabsFrameInfo frame in etabs3DModelData.Frames)
				{
					if (!(frame.FrameType != "Beam") && (!flag2 || !(Math.Abs(frame.Z1 - num) > 0.1)))
					{
						list.Add(new PlanDrawingShape
						{
							Type = "Beam",
							Points = new List<PlanPoint3D>
							{
								new PlanPoint3D(frame.X1, frame.Y1, frame.Z1),
								new PlanPoint3D(frame.X2, frame.Y2, frame.Z2)
							},
							StrokeBrush = columnThemePalette_0.BeamLevelStroke,
							StrokeThickness = 1.8
						});
					}
				}
			}
			if (P4Imvo2pEnU.Show3DColumns && etabs3DModelData.Frames != null)
			{
				Brush brush = ColumnThemePalette.pqImmy2jFRD(ColumnThemePalette.U2Wmm81tytl(columnThemePalette_0.ElevationConcreteColor), 200);
				Brush brush2 = ColumnThemePalette.U2Wmm81tytl(columnThemePalette_0.IsWhiteMode ? Color.FromArgb(215, 147, 51, 234) : Color.FromArgb(205, 168, 85, 247));
				Brush brush3 = ColumnThemePalette.pqImmy2jFRD(columnThemePalette_0.WarningBrush, 215);
				Brush brush4 = ColumnThemePalette.U2Wmm81tytl((!columnThemePalette_0.IsWhiteMode) ? Color.FromArgb(205, 0, 172, 193) : Color.FromArgb(215, 8, 145, 178));
				Brush brush5 = ColumnThemePalette.U2Wmm81tytl((!columnThemePalette_0.IsWhiteMode) ? Color.FromRgb(30, 41, 59) : Color.FromRgb(51, 65, 85));
				IReadOnlyList<ColumnCheckResult> readOnlyList;
				if (P4Imvo2pEnU.AllCheckResults == null || P4Imvo2pEnU.AllCheckResults.Count <= 0)
				{
					IReadOnlyList<ColumnCheckResult> checkResults = P4Imvo2pEnU.CheckResults;
					readOnlyList = checkResults;
				}
				else
				{
					readOnlyList = P4Imvo2pEnU.AllCheckResults;
				}
				IReadOnlyList<ColumnCheckResult> readOnlyList2 = readOnlyList;
				foreach (EtabsFrameInfo KU8vBKncPQB in etabs3DModelData.Frames)
				{
					if (KU8vBKncPQB.FrameType != "Column" || (flag2 && Math.Abs(Math.Max(KU8vBKncPQB.Z1, KU8vBKncPQB.Z2) - num) > 0.1))
					{
						continue;
					}
					double num4 = 0.4;
					double num5 = 0.4;
					EtabsSectionInfo etabsSectionInfo = etabs3DModelData.FrameSections?.FirstOrDefault((EtabsSectionInfo s) => s.Name == KU8vBKncPQB.SectionName);
					if (etabsSectionInfo != null)
					{
						if (etabsSectionInfo.ShapeType == "Circular")
						{
							num4 = etabsSectionInfo.Diameter;
							num5 = etabsSectionInfo.Diameter;
						}
						else
						{
							num4 = etabsSectionInfo.Width;
							num5 = etabsSectionInfo.Height;
						}
					}
					ColumnCheckResult columnCheckResult = null;
					if (readOnlyList2 != null)
					{
						List<ColumnCheckResult> list3 = readOnlyList2.Where((ColumnCheckResult r) => A03mvyP0Dtp(r.UniqueName, KU8vBKncPQB.Name)).ToList();
						if (list3.Count > 0)
						{
							columnCheckResult = list3.FirstOrDefault((ColumnCheckResult r) => !r.IsPass) ?? list3.FirstOrDefault((ColumnCheckResult r) => r.IsOverSteelRatio) ?? list3.OrderBy((ColumnCheckResult r) => r.FS).First();
						}
					}
					Brush brush6 = brush;
					if (columnCheckResult != null)
					{
						switch (P4Imvo2pEnU.SelectedColorMode)
						{
						case ColorMode3D.Section:
							brush6 = columnThemePalette_0.FNvmmIHLIlw(columnCheckResult.SectionDisplay);
							break;
						default:
							if (columnCheckResult.IsPass)
							{
								brush6 = ((!columnCheckResult.IsOverSteelRatio) ? ColumnThemePalette.pqImmy2jFRD(columnThemePalette_0.ColumnPassStroke, 195) : ColumnThemePalette.pqImmy2jFRD(columnThemePalette_0.WarningBrush, 200));
							}
							else
							{
								brush6 = ColumnThemePalette.pqImmy2jFRD(columnThemePalette_0.ColumnFailStroke, 210);
							}
							break;
						case ColorMode3D.FS:
						{
							double fS = columnCheckResult.FS;
							if (fS < 1.0)
							{
								brush6 = columnThemePalette_0.HeatCriticalBrush;
							}
							else if (fS < 1.2)
							{
								brush6 = columnThemePalette_0.HeatHighBrush;
							}
							else
							{
								brush6 = ((!(fS >= 2.0)) ? columnThemePalette_0.HeatNormalBrush : columnThemePalette_0.HeatLowBrush);
							}
							break;
						}
						case ColorMode3D.RevitSync:
							if (columnCheckResult.IsMapped)
							{
								brush6 = (columnCheckResult.IsSizeMatched ? brush4 : brush3);
							}
							else
							{
								brush6 = brush2;
							}
							break;
						case ColorMode3D.Group:
							brush6 = columnThemePalette_0.FNvmmIHLIlw(columnCheckResult.Group ?? columnCheckResult.Label);
							break;
						}
					}
					Brush strokeBrush2 = brush5;
					double strokeThickness = 0.6;
					bool flag3 = false;
					if (bool_7 && columnCheckResult != null)
					{
						ColumnCheckResult selected3DColumn = P4Imvo2pEnU.Selected3DColumn;
						ColumnCheckResult selectedCheckResult = P4Imvo2pEnU.SelectedCheckResult;
						if (selected3DColumn != null && selected3DColumn.Story == columnCheckResult.Story && selected3DColumn.UniqueName == columnCheckResult.UniqueName)
						{
							flag3 = true;
						}
						else if (selectedCheckResult != null && selectedCheckResult.Story == columnCheckResult.Story && selectedCheckResult.UniqueName == columnCheckResult.UniqueName)
						{
							flag3 = true;
						}
					}
					if (flag3)
					{
						strokeBrush2 = columnThemePalette_0.ColumnSelectedStroke;
						strokeThickness = 2.2;
					}
					if (P4Imvo2pEnU.Show3DColumnAsLine)
					{
						list.Add(new PlanDrawingShape
						{
							Type = "ColumnLine",
							Points = new List<PlanPoint3D>
							{
								new PlanPoint3D(KU8vBKncPQB.X1, KU8vBKncPQB.Y1, KU8vBKncPQB.Z1),
								new PlanPoint3D(KU8vBKncPQB.X2, KU8vBKncPQB.Y2, KU8vBKncPQB.Z2)
							},
							StrokeBrush = brush6,
							StrokeThickness = (flag3 ? 7.0 : 4.5),
							AssociatedData = columnCheckResult
						});
					}
					else
					{
						double num6 = KU8vBKncPQB.Rotation * Math.PI / 180.0;
						double num7 = Math.Cos(num6);
						double num8 = Math.Sin(num6);
						double num9 = 0.0 - num8;
						double num10 = num7;
						double num11 = num7;
						double num12 = num8;
						PlanPoint3D item = new PlanPoint3D(KU8vBKncPQB.X1 - num4 / 2.0 * num9 - num5 / 2.0 * num11, KU8vBKncPQB.Y1 - num4 / 2.0 * num10 - num5 / 2.0 * num12, KU8vBKncPQB.Z1);
						PlanPoint3D item2 = new PlanPoint3D(KU8vBKncPQB.X1 + num4 / 2.0 * num9 - num5 / 2.0 * num11, KU8vBKncPQB.Y1 + num4 / 2.0 * num10 - num5 / 2.0 * num12, KU8vBKncPQB.Z1);
						PlanPoint3D item3 = new PlanPoint3D(KU8vBKncPQB.X1 + num4 / 2.0 * num9 + num5 / 2.0 * num11, KU8vBKncPQB.Y1 + num4 / 2.0 * num10 + num5 / 2.0 * num12, KU8vBKncPQB.Z1);
						PlanPoint3D item4 = new PlanPoint3D(KU8vBKncPQB.X1 - num4 / 2.0 * num9 + num5 / 2.0 * num11, KU8vBKncPQB.Y1 - num4 / 2.0 * num10 + num5 / 2.0 * num12, KU8vBKncPQB.Z1);
						PlanPoint3D item5 = new PlanPoint3D(KU8vBKncPQB.X2 - num4 / 2.0 * num9 - num5 / 2.0 * num11, KU8vBKncPQB.Y2 - num4 / 2.0 * num10 - num5 / 2.0 * num12, KU8vBKncPQB.Z2);
						PlanPoint3D item6 = new PlanPoint3D(KU8vBKncPQB.X2 + num4 / 2.0 * num9 - num5 / 2.0 * num11, KU8vBKncPQB.Y2 + num4 / 2.0 * num10 - num5 / 2.0 * num12, KU8vBKncPQB.Z2);
						PlanPoint3D item7 = new PlanPoint3D(KU8vBKncPQB.X2 + num4 / 2.0 * num9 + num5 / 2.0 * num11, KU8vBKncPQB.Y2 + num4 / 2.0 * num10 + num5 / 2.0 * num12, KU8vBKncPQB.Z2);
						PlanPoint3D item8 = new PlanPoint3D(KU8vBKncPQB.X2 - num4 / 2.0 * num9 + num5 / 2.0 * num11, KU8vBKncPQB.Y2 - num4 / 2.0 * num10 + num5 / 2.0 * num12, KU8vBKncPQB.Z2);
						foreach (List<PlanPoint3D> item10 in new List<List<PlanPoint3D>>
						{
							new List<PlanPoint3D> { item4, item3, item2, item },
							new List<PlanPoint3D> { item5, item6, item7, item8 },
							new List<PlanPoint3D> { item, item2, item6, item5 },
							new List<PlanPoint3D> { item2, item3, item7, item6 },
							new List<PlanPoint3D> { item3, item4, item8, item7 },
							new List<PlanPoint3D> { item4, item, item5, item8 }
						})
						{
							list.Add(new PlanDrawingShape
							{
								Type = "ColumnFace",
								Points = item10,
								FillBrush = brush6,
								StrokeBrush = strokeBrush2,
								StrokeThickness = strokeThickness,
								AssociatedData = columnCheckResult
							});
						}
					}
					if (columnCheckResult != null)
					{
						List<string> list4 = new List<string>();
						if (P4Imvo2pEnU.Show3DLabel)
						{
							list4.Add(columnCheckResult.Group ?? columnCheckResult.Label);
						}
						if (P4Imvo2pEnU.Show3DSection)
						{
							list4.Add(columnCheckResult.SectionDisplay);
						}
						if (P4Imvo2pEnU.Show3DRebar)
						{
							list4.Add(columnCheckResult.RebarDisplay);
						}
						if (P4Imvo2pEnU.Show3DFS)
						{
							list4.Add($"FS={columnCheckResult.FS:F2}");
						}
						if (P4Imvo2pEnU.Show3DSteelRatio)
						{
							list4.Add($"μ={columnCheckResult.SteelRatio:F2}%");
						}
						if (list4.Count > 0)
						{
							list.Add(new PlanDrawingShape
							{
								Type = "ColumnLabel",
								Points = new List<PlanPoint3D>
								{
									new PlanPoint3D((KU8vBKncPQB.X1 + KU8vBKncPQB.X2) / 2.0 + 0.35, (KU8vBKncPQB.Y1 + KU8vBKncPQB.Y2) / 2.0 + 0.35, (KU8vBKncPQB.Z1 + KU8vBKncPQB.Z2) / 2.0)
								},
								FillBrush = columnThemePalette_0.LabelPrimaryText,
								LabelText = string.Join(" | ", list4)
							});
						}
					}
				}
			}
			PlanPoint3D t5FCWHmBD3jALN1AWjjp_ = new PlanPoint3D(rLRmB9Lx5Cs.X, rLRmB9Lx5Cs.Y, rLRmB9Lx5Cs.Z);
			foreach (PlanDrawingShape item11 in list)
			{
				double num13 = 0.0;
				List<PlanPoint3D> list5 = new List<PlanPoint3D>();
				foreach (PlanPoint3D point in item11.Points)
				{
					PlanPoint3D item9 = Ct8mv6Ejr7Y(point, jc6mBHwM0GM, pS9mBUDDVXr, t5FCWHmBD3jALN1AWjjp_);
					list5.Add(item9);
					num13 += item9.Z;
				}
				item11.Depth = ((list5.Count <= 0) ? 0.0 : (num13 / (double)list5.Count));
				item11.Points = list5;
			}
			list = list.OrderBy((PlanDrawingShape p) => p.Depth).ToList();
			{
				foreach (PlanDrawingShape item12 in list)
				{
					if (item12.Type == "Label")
					{
						Point val = GCOmvrS6iNx(item12.Points[0], double_18, double_19, double_20, double_21, double_22);
						rclmvIS2RBq(canvas_0, val.X, val.Y, item12.LabelText, item12.FillBrush, bool_7: false, columnThemePalette_0);
					}
					else if (!(item12.Type == "ColumnLabel"))
					{
						if (!(item12.Type == "Grid") && !(item12.Type == "Beam"))
						{
							if (!(item12.Type == "ColumnLine"))
							{
								if (item12.Points.Count < 3)
								{
									continue;
								}
								PointCollection pointCollection = new PointCollection();
								foreach (PlanPoint3D point2 in item12.Points)
								{
									pointCollection.Add(GCOmvrS6iNx(point2, double_18, double_19, double_20, double_21, double_22));
								}
								Polygon GBPvBt7Yk65 = new Polygon
								{
									Points = pointCollection,
									Fill = item12.FillBrush,
									Stroke = item12.StrokeBrush,
									StrokeThickness = item12.StrokeThickness
								};
								if (bool_7 && item12.Type == "ColumnFace")
								{
									object associatedData = item12.AssociatedData;
									ColumnCheckResult Pw6vBzBZL0V = associatedData as ColumnCheckResult;
									if (Pw6vBzBZL0V != null)
									{
										GBPvBt7Yk65.Cursor = Cursors.Hand;
										GBPvBt7Yk65.MouseEnter += (object sender, MouseEventArgs e) =>
										{
											GBPvBt7Yk65.Opacity = 0.85;
										};
										GBPvBt7Yk65.MouseLeave += (object sender, MouseEventArgs e) =>
										{
											GBPvBt7Yk65.Opacity = 1.0;
										};
										GBPvBt7Yk65.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
										{
											bool num14 = P4Imvo2pEnU.Selected3DColumn == Pw6vBzBZL0V && P4Imvo2pEnU.SelectedCheckResult == Pw6vBzBZL0V;
											P4Imvo2pEnU.Selected3DColumn = Pw6vBzBZL0V;
											P4Imvo2pEnU.SelectedCheckResult = Pw6vBzBZL0V;
											if (num14)
											{
												vm4mv03OVpn();
											}
											e.Handled = true;
										};
									}
								}
								canvas_0.Children.Add(GBPvBt7Yk65);
							}
							else
							{
								if (item12.Points.Count < 2)
								{
									continue;
								}
								Point val2 = GCOmvrS6iNx(item12.Points[0], double_18, double_19, double_20, double_21, double_22);
								Point val3 = GCOmvrS6iNx(item12.Points[1], double_18, double_19, double_20, double_21, double_22);
								if (item12.StrokeThickness > 5.0)
								{
									Line element = new Line
									{
										X1 = val2.X,
										Y1 = val2.Y,
										X2 = val3.X,
										Y2 = val3.Y,
										Stroke = columnThemePalette_0.ColumnSelectedStroke,
										StrokeThickness = 10.0,
										Opacity = 0.55
									};
									canvas_0.Children.Add(element);
								}
								Line A2OvBkwbPf1 = new Line
								{
									X1 = val2.X,
									Y1 = val2.Y,
									X2 = val3.X,
									Y2 = val3.Y,
									Stroke = item12.StrokeBrush,
									StrokeThickness = item12.StrokeThickness
								};
								if (bool_7)
								{
									object associatedData = item12.AssociatedData;
									ColumnCheckResult Cr2vBAA6jo8 = associatedData as ColumnCheckResult;
									if (Cr2vBAA6jo8 != null)
									{
										A2OvBkwbPf1.Cursor = Cursors.Hand;
										A2OvBkwbPf1.MouseEnter += (object sender, MouseEventArgs e) =>
										{
											A2OvBkwbPf1.Opacity = 0.8;
										};
										A2OvBkwbPf1.MouseLeave += (object sender, MouseEventArgs e) =>
										{
											A2OvBkwbPf1.Opacity = 1.0;
										};
										A2OvBkwbPf1.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
										{
											bool num14 = P4Imvo2pEnU.Selected3DColumn == Cr2vBAA6jo8 && P4Imvo2pEnU.SelectedCheckResult == Cr2vBAA6jo8;
											P4Imvo2pEnU.Selected3DColumn = Cr2vBAA6jo8;
											P4Imvo2pEnU.SelectedCheckResult = Cr2vBAA6jo8;
											if (num14)
											{
												vm4mv03OVpn();
											}
											e.Handled = true;
										};
									}
								}
								canvas_0.Children.Add(A2OvBkwbPf1);
							}
						}
						else if (item12.Points.Count >= 2)
						{
							Point val4 = GCOmvrS6iNx(item12.Points[0], double_18, double_19, double_20, double_21, double_22);
							Point val5 = GCOmvrS6iNx(item12.Points[1], double_18, double_19, double_20, double_21, double_22);
							zDqmvfKmQ2L(canvas_0, val4.X, val4.Y, val5.X, val5.Y, item12.StrokeBrush, item12.StrokeThickness, item12.Type == "Grid");
						}
					}
					else
					{
						Point val6 = GCOmvrS6iNx(item12.Points[0], double_18, double_19, double_20, double_21, double_22);
						rclmvIS2RBq(canvas_0, val6.X, val6.Y, item12.LabelText, item12.FillBrush, bool_7: true, columnThemePalette_0);
					}
				}
				return;
			}
		}
		jIdmbfMImID(canvas_0, double_18 / 2.0, double_19 / 2.0, "Khong co du lieu 3D. Chay lenh 'Doc Noi Luc' tu ETABS de hien thi.", 12.5, columnThemePalette_0.TextMuted, HorizontalAlignment.Center, VerticalAlignment.Center, bool_7: true);
	}

	private static void zDqmvfKmQ2L(Panel panel_0, double double_18, double double_19, double double_20, double double_21, Brush brush_0, double double_22, bool bool_7)
	{
		Line line = new Line
		{
			X1 = double_18,
			Y1 = double_19,
			X2 = double_20,
			Y2 = double_21,
			Stroke = brush_0,
			StrokeThickness = double_22,
			IsHitTestVisible = false
		};
		if (bool_7)
		{
			line.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 3.0 });
		}
		panel_0.Children.Add(line);
	}

	private static void rclmvIS2RBq(Panel panel_0, double double_18, double double_19, string string_0, Brush brush_0, bool bool_7, ColumnThemePalette columnThemePalette_0)
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = ((!bool_7) ? 9.5 : 9.0),
			Foreground = brush_0,
			FontWeight = ((!bool_7) ? FontWeights.Normal : FontWeights.Medium),
			IsHitTestVisible = false
		};
		Size desiredSize;
		if (!bool_7)
		{
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, double_18 - desiredSize.Width / 2.0);
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, double_19 - desiredSize.Height / 2.0);
			panel_0.Children.Add(textBlock);
			return;
		}
		textBlock.Margin = new Thickness(3.0, 1.0, 3.0, 1.0);
		textBlock.LayoutTransform = new RotateTransform(-90.0);
		Border border = new Border
		{
			Child = textBlock,
			Background = columnThemePalette_0.LabelBoxBackground,
			CornerRadius = new CornerRadius(2.0),
			BorderBrush = columnThemePalette_0.LabelBoxBorder,
			BorderThickness = new Thickness(0.6),
			IsHitTestVisible = false
		};
		border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		desiredSize = border.DesiredSize;
		Canvas.SetLeft(border, double_18 - desiredSize.Width / 2.0);
		desiredSize = border.DesiredSize;
		Canvas.SetTop(border, double_19 - desiredSize.Height / 2.0);
		panel_0.Children.Add(border);
	}

	private static bool A03mvyP0Dtp(string string_0, string string_1)
	{
		if (string.IsNullOrWhiteSpace(string_0) || string.IsNullOrWhiteSpace(string_1))
		{
			return false;
		}
		string b = string_1.Trim();
		string[] array = string_0.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		int num = 0;
		while (true)
		{
			if (num >= array.Length)
			{
				return false;
			}
			if (string.Equals(array[num].Trim(), b, StringComparison.OrdinalIgnoreCase))
			{
				break;
			}
			num++;
		}
		return true;
	}

	private static string aJHmvSNXUOS(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "Item";
		}
		string text = string_0.Trim();
		char[] invalidFileNameChars = System.IO.Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		text = text.Replace(' ', '_').Replace('/', '_').Replace('\\', '_');
		if (string.IsNullOrEmpty(text))
		{
			return "Item";
		}
		return text;
	}

	private RectColumnSection qI1mvW2i94O(ColumnCheckResult columnCheckResult_0)
	{
		double cx = ((P4Imvo2pEnU.Cx <= 10.0) ? 300.0 : P4Imvo2pEnU.Cx);
		double cy = ((P4Imvo2pEnU.Cy <= 10.0) ? 300.0 : P4Imvo2pEnU.Cy);
		if (columnCheckResult_0 != null && !string.IsNullOrEmpty(columnCheckResult_0.SectionDisplay) && columnCheckResult_0.SectionDisplay.Contains("x"))
		{
			string[] array = columnCheckResult_0.SectionDisplay.Split('x');
			if (array.Length == 2)
			{
				if (double.TryParse(array[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && !(result <= 10.0))
				{
					cx = result;
				}
				if (double.TryParse(array[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && result2 > 10.0)
				{
					cy = result2;
				}
			}
		}
		if (columnCheckResult_0 == null)
		{
			return new RectColumnSection
			{
				Cx = cx,
				Cy = cy,
				Cover = P4Imvo2pEnU.Cover,
				BarDiameter = P4Imvo2pEnU.BarDiameter,
				Nx = P4Imvo2pEnU.Nx,
				Ny = P4Imvo2pEnU.Ny,
				ColumnHeight = P4Imvo2pEnU.ColumnHeight,
				PsiX = P4Imvo2pEnU.PsiX,
				PsiY = P4Imvo2pEnU.PsiY,
				ConcreteGrade = P4Imvo2pEnU.ConcreteGrade,
				RebarGrade = P4Imvo2pEnU.RebarGrade,
				StirrupGrade = P4Imvo2pEnU.StirrupGrade,
				GammaB = P4Imvo2pEnU.GammaB,
				UseCustomPhiL = P4Imvo2pEnU.UseCustomPhiL,
				CustomPhiLValue = P4Imvo2pEnU.CustomPhiLValue
			};
		}
		return new RectColumnSection
		{
			Cx = cx,
			Cy = cy,
			Cover = (columnCheckResult_0.HasCalcSnapshot ? columnCheckResult_0.CalcCover : P4Imvo2pEnU.Cover),
			BarDiameter = ((columnCheckResult_0.BarDiameter <= 4.0) ? P4Imvo2pEnU.BarDiameter : columnCheckResult_0.BarDiameter),
			Nx = ((columnCheckResult_0.Nx < 2) ? P4Imvo2pEnU.Nx : columnCheckResult_0.Nx),
			Ny = ((columnCheckResult_0.Ny < 2) ? P4Imvo2pEnU.Ny : columnCheckResult_0.Ny),
			ColumnHeight = ((columnCheckResult_0.HeightDisplay <= 0.0) ? P4Imvo2pEnU.ColumnHeight : columnCheckResult_0.HeightDisplay),
			PsiX = ((!columnCheckResult_0.HasCalcSnapshot) ? P4Imvo2pEnU.PsiX : columnCheckResult_0.CalcPsiX),
			PsiY = (columnCheckResult_0.HasCalcSnapshot ? columnCheckResult_0.CalcPsiY : P4Imvo2pEnU.PsiY),
			ConcreteGrade = (columnCheckResult_0.HasCalcSnapshot ? columnCheckResult_0.CalcConcreteGrade : P4Imvo2pEnU.ConcreteGrade),
			RebarGrade = (columnCheckResult_0.HasCalcSnapshot ? columnCheckResult_0.CalcRebarGrade : P4Imvo2pEnU.RebarGrade),
			StirrupGrade = (columnCheckResult_0.HasCalcSnapshot ? columnCheckResult_0.CalcStirrupGrade : P4Imvo2pEnU.StirrupGrade),
			GammaB = ((!columnCheckResult_0.HasCalcSnapshot) ? P4Imvo2pEnU.GammaB : columnCheckResult_0.CalcGammaB),
			UseCustomPhiL = ((!columnCheckResult_0.HasCalcSnapshot) ? P4Imvo2pEnU.UseCustomPhiL : columnCheckResult_0.CalcUseCustomPhiL),
			CustomPhiLValue = P4Imvo2pEnU.CustomPhiLValue
		};
	}

	private List<InteractionCurvePoint> kBFmv8PtCGA(ColumnCheckResult columnCheckResult_0)
	{
		RectColumnSection lH0bRJmNir0TehZsfJSF_ = qI1mvW2i94O(columnCheckResult_0);
		List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: true);
		List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: false);
		double double_ = columnCheckResult_0?.Mx_star ?? 0.0;
		double double_2 = columnCheckResult_0?.My_star ?? 0.0;
		double double_3 = columnCheckResult_0?.Mxy_star ?? 0.0;
		return ColumnCapacityCalculator.fwOmjyPP9iy(list_, list_2, double_, double_2, double_3);
	}

	private void gICmv5yAoJY(Canvas canvas_0, double double_18, double double_19, ColumnThemePalette columnThemePalette_0, ColumnCheckResult columnCheckResult_0, IList<InteractionCurvePoint> ilist_0, IReadOnlyList<ColumnCheckResult> ireadOnlyList_0)
	{
		canvas_0.Children.Clear();
		double num = Math.Round(double_18 * 0.36);
		double num2 = double_18 - num - 30.0;
		Canvas canvas = new Canvas
		{
			Width = num,
			Height = double_19 - 20.0
		};
		Canvas.SetLeft(canvas, 10.0);
		Canvas.SetTop(canvas, 10.0);
		canvas_0.Children.Add(canvas);
		RectColumnSection rectColumnSection2 = qI1mvW2i94O(columnCheckResult_0);
		OnuK6UvBLXWAII4de2pR onuK6UvBLXWAII4de2pR_ = new OnuK6UvBLXWAII4de2pR
		{
			Cx = rectColumnSection2.Cx,
			Cy = rectColumnSection2.Cy,
			Cover = rectColumnSection2.Cover,
			BarDiameter = rectColumnSection2.BarDiameter,
			Nx = rectColumnSection2.Nx,
			Ny = rectColumnSection2.Ny,
			TotalBars = ((columnCheckResult_0 != null && columnCheckResult_0.TotalBarsComputed > 0) ? columnCheckResult_0.TotalBarsComputed : rectColumnSection2.TotalBars),
			SteelRatio = (columnCheckResult_0?.SteelRatio ?? rectColumnSection2.SteelRatio),
			ShowSectionDim = P4Imvo2pEnU.ShowSection,
			ShowAxes = true,
			HeaderTitle = ((columnCheckResult_0 == null) ? "MẶT CẮT NGANG CỘT" : $"MẶT CẮT CỘT: {columnCheckResult_0.Group ?? columnCheckResult_0.Label} ({columnCheckResult_0.Story})"),
			SafetyFactorBadge = ((P4Imvo2pEnU.ShowSafetyFactor && columnCheckResult_0 != null) ? $"FS = {columnCheckResult_0.FS:F2}" : null),
			IsPassBadge = columnCheckResult_0?.IsPass
		};
		Db8mbhxjiZp(canvas, num, double_19 - 20.0, columnThemePalette_0, onuK6UvBLXWAII4de2pR_, bool_7: false);
		vdAmb2hIYYm(canvas_0, num + 16.0, 18.0, num + 16.0, double_19 - 18.0, columnThemePalette_0.GridLine, 1.0);
		Canvas canvas2 = new Canvas
		{
			Width = num2,
			Height = double_19 - 20.0
		};
		Canvas.SetLeft(canvas2, num + 22.0);
		Canvas.SetTop(canvas2, 10.0);
		canvas_0.Children.Add(canvas2);
		string string_ = ((columnCheckResult_0 == null) ? "BIỂU ĐỒ TƯƠNG TÁC N–M (TCVN 5574:2018)" : ("BIỂU ĐỒ TƯƠNG TÁC N–M (" + columnCheckResult_0.Combo + ")"));
		C69mb0jM1Ik(canvas2, num2, double_19 - 20.0, columnThemePalette_0, ilist_0, ireadOnlyList_0, columnCheckResult_0, P4Imvo2pEnU.ShowSafetyFactor, string_);
	}

	private bool DR4mvuUA6fo(out BitmapSource bitmapSource_0, out string string_0, out string string_1)
	{
		bitmapSource_0 = null;
		string_0 = "ThuyetMinh_Cot.png";
		string_1 = "";
		ColumnThemePalette lmnE0JmmXSYBDa520NAT_ = Fu1mbJTqIZF();
		int int_ = Y1embDvSZlL();
		int num = ((MainTabControl == null) ? 1 : ((Selector)MainTabControl).SelectedIndex);
		int num2 = ((ViewTabControl != null) ? ((Selector)ViewTabControl).SelectedIndex : 0);
		if (num != 2)
		{
			if (num != 0 || P4Imvo2pEnU.PlanColumnItems == null || P4Imvo2pEnU.PlanColumnItems.Count <= 0 || P4Imvo2pEnU.SelectedCheckResult != null)
			{
				ColumnCheckResult oxTvGCubRVG = P4Imvo2pEnU.SelectedCheckResult;
				List<InteractionCurvePoint> oIVvGiGQyPj = P4Imvo2pEnU.DiagramPoints;
				if ((oIVvGiGQyPj == null || oIVvGiGQyPj.Count < 2) && oxTvGCubRVG != null)
				{
					oIVvGiGQyPj = kBFmv8PtCGA(oxTvGCubRVG);
				}
				string text = ((oxTvGCubRVG != null) ? aJHmvSNXUOS(oxTvGCubRVG.Group ?? oxTvGCubRVG.Label) : "DienHinh");
				string_0 = "MatCat_BieuDoNM_" + text + ".png";
				string_1 = "Tiet dien & Bieu do N-M";
				bitmapSource_0 = PlanImageExportHelper.evHmx0c8LCU(1220.0, 560.0, lmnE0JmmXSYBDa520NAT_, (Canvas c, ColumnThemePalette pal) =>
				{
					gICmv5yAoJY(c, 1220.0, 560.0, pal, oxTvGCubRVG, oIVvGiGQyPj, P4Imvo2pEnU.CheckResults);
				}, int_);
				return bitmapSource_0 != null;
			}
			string_0 = "MatBang_Cot_" + aJHmvSNXUOS(P4Imvo2pEnU.PlanViewStory) + ".png";
			string_1 = "Mat bang 2D";
			bitmapSource_0 = PlanImageExportHelper.evHmx0c8LCU(1400.0, 960.0, lmnE0JmmXSYBDa520NAT_, (Canvas c, ColumnThemePalette pal) =>
			{
				qR7mbKokySO(c, 1400.0, 960.0, pal, P4Imvo2pEnU.PlanColumnItems, 1.0, 0.0, 0.0, bool_7: true);
			}, int_);
			return bitmapSource_0 != null;
		}
		switch (num2)
		{
		default:
			if (P4Imvo2pEnU.Etabs3DModelData != null)
			{
				string_0 = "MoHinh_3D_Cot.png";
				string_1 = "Mo hinh 3D";
				bitmapSource_0 = PlanImageExportHelper.evHmx0c8LCU(1400.0, 920.0, lmnE0JmmXSYBDa520NAT_, (Canvas c, ColumnThemePalette pal) =>
				{
					t7Hmv2UnmWQ(c, 1400.0, 920.0, pal, bool_7: false);
				}, int_);
				return bitmapSource_0 != null;
			}
			P4Imvo2pEnU.StatusText = "Chua co du lieu mo hinh 3D de xuat anh.";
			return false;
		case 1:
		{
			ColumnGridLine NqivGlv3QWq = P4Imvo2pEnU.SelectedElevationGrid;
			if (NqivGlv3QWq != null)
			{
				string_0 = "MatDung_Truc_" + aJHmvSNXUOS(NqivGlv3QWq.Name) + ".png";
				string_1 = "Mat dung truc " + NqivGlv3QWq.Name;
				bitmapSource_0 = PlanImageExportHelper.evHmx0c8LCU(1500.0, 940.0, lmnE0JmmXSYBDa520NAT_, (Canvas c, ColumnThemePalette pal) =>
				{
					pAbmvhJSF07(c, 1500.0, 940.0, pal, NqivGlv3QWq, 1.0, 0.0, 0.0, bool_7: true, null);
				}, int_);
				return bitmapSource_0 != null;
			}
			P4Imvo2pEnU.StatusText = "Hay chon mot khung truc o tab Mat dung truoc khi xuat hinh.";
			return false;
		}
		case 0:
			if (P4Imvo2pEnU.PlanColumnItems == null || P4Imvo2pEnU.PlanColumnItems.Count == 0)
			{
				P4Imvo2pEnU.StatusText = "Chua co du lieu Mat bang cot de xuat anh.";
				return false;
			}
			string_0 = "MatBang_Cot_" + aJHmvSNXUOS(P4Imvo2pEnU.PlanViewStory) + ".png";
			string_1 = "Mat bang 2D";
			bitmapSource_0 = PlanImageExportHelper.evHmx0c8LCU(1400.0, 960.0, lmnE0JmmXSYBDa520NAT_, (Canvas c, ColumnThemePalette pal) =>
			{
				qR7mbKokySO(c, 1400.0, 960.0, pal, P4Imvo2pEnU.PlanColumnItems, 1.0, 0.0, 0.0, bool_7: true);
			}, int_);
			return bitmapSource_0 != null;
		}
	}

	private void kK4mv1Y4WWE()
	{
		try
		{
			if (DR4mvuUA6fo(out var bitmapSource_, out var string_, out var string_2))
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "PNG Image|*.png",
					Title = "Lưu hình thuyết minh",
					FileName = string_
				};
				if (saveFileDialog.ShowDialog(this) == true)
				{
					PlanImageExportHelper.KKMmxWN5a2A(bitmapSource_, saveFileDialog.FileName);
					P4Imvo2pEnU.StatusText = "Da luu anh (" + string_2 + "): " + System.IO.Path.GetFileName(saveFileDialog.FileName);
				}
				else
				{
					P4Imvo2pEnU.StatusText = "Da huy luu anh thuyet minh.";
				}
			}
		}
		catch (Exception ex)
		{
			P4Imvo2pEnU.StatusText = "Loi luu anh thuyet minh: " + ex.Message;
		}
	}

	private void tD5mv7CfjJ0()
	{
		try
		{
			if (DR4mvuUA6fo(out var bitmapSource_, out var _, out var string_2))
			{
				PlanImageExportHelper.lsQmx8M83dB(bitmapSource_);
				P4Imvo2pEnU.StatusText = "Da chep anh (" + string_2 + ") vao Clipboard.";
			}
		}
		catch (Exception ex)
		{
			P4Imvo2pEnU.StatusText = "Loi copy anh vao Clipboard: " + ex.Message;
		}
	}

	private void jAymvOpyyJ2()
	{
		try
		{
			bool flag = P4Imvo2pEnU.PlanColumnItems != null && P4Imvo2pEnU.PlanColumnItems.Count > 0;
			bool flag2 = P4Imvo2pEnU.Etabs3DModelData != null;
			IReadOnlyList<ColumnCheckResult> readOnlyList;
			if (P4Imvo2pEnU.AllCheckResults != null && P4Imvo2pEnU.AllCheckResults.Count > 0)
			{
				readOnlyList = P4Imvo2pEnU.AllCheckResults;
			}
			else
			{
				IReadOnlyList<ColumnCheckResult> checkResults = P4Imvo2pEnU.CheckResults;
				readOnlyList = checkResults;
			}
			IReadOnlyList<ColumnCheckResult> readOnlyList2 = readOnlyList;
			bool flag3 = readOnlyList2 != null && readOnlyList2.Count > 0;
			if (!flag && !flag2 && !flag3)
			{
				P4Imvo2pEnU.StatusText = "Chua co du lieu mat bang, 3D hoac ket qua tinh toan de xuat bo hinh.";
				return;
			}
			List<string> list = new List<string>();
			if (flag3)
			{
				List<string> list2 = (from r in readOnlyList2
					select (!string.IsNullOrEmpty(r.Group)) ? r.Group : r.Label into s
					where !string.IsNullOrWhiteSpace(s)
					select s).Distinct().OrderBy((string x) => x, new TinhCotTCVNNaturalStringComparer()).ToList();
				if (list2.Count > 0)
				{
					ExportSelectionWindow exportSelectionWindow2 = new ExportSelectionWindow(list2)
					{
						Owner = this
					};
					if (exportSelectionWindow2.ShowDialog() != true)
					{
						P4Imvo2pEnU.StatusText = "Da huy xuat bo hinh thuyet minh.";
						return;
					}
					list = exportSelectionWindow2.SelectedLabels ?? new List<string>();
				}
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Thư mục xuất|*.folder",
				Title = "Chọn thư mục lưu trọn bộ hình thuyết minh PNG",
				FileName = "Chon_Thu_Muc_Xuat_Hinh",
				CheckFileExists = false,
				ValidateNames = false
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				string directoryName = System.IO.Path.GetDirectoryName(saveFileDialog.FileName);
				if (string.IsNullOrEmpty(directoryName))
				{
					return;
				}
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				ColumnThemePalette lmnE0JmmXSYBDa520NAT_ = Fu1mbJTqIZF();
				int int_ = Y1embDvSZlL();
				int num = 0;
				if (flag)
				{
					BitmapSource bitmapSource = PlanImageExportHelper.evHmx0c8LCU(1400.0, 960.0, lmnE0JmmXSYBDa520NAT_, (Canvas canvas_0, ColumnThemePalette columnThemePalette_2) =>
					{
						qR7mbKokySO(canvas_0, 1400.0, 960.0, columnThemePalette_2, P4Imvo2pEnU.PlanColumnItems, 1.0, 0.0, 0.0, bool_7: true);
					}, int_);
					if (bitmapSource != null)
					{
						PlanImageExportHelper.KKMmxWN5a2A(bitmapSource, System.IO.Path.Combine(directoryName, "01_MatBang_Cot_" + aJHmvSNXUOS(P4Imvo2pEnU.PlanViewStory) + ".png"));
						num++;
					}
				}
				if (flag2 && P4Imvo2pEnU.AvailableGrids != null && P4Imvo2pEnU.AvailableGrids.Count > 0)
				{
					int num2 = 1;
					foreach (ColumnGridLine P0WvGxYUHbt in P4Imvo2pEnU.AvailableGrids)
					{
						BitmapSource bitmapSource2 = PlanImageExportHelper.evHmx0c8LCU(1500.0, 940.0, lmnE0JmmXSYBDa520NAT_, (Canvas c, ColumnThemePalette pal) =>
						{
							pAbmvhJSF07(c, 1500.0, 940.0, pal, P0WvGxYUHbt, 1.0, 0.0, 0.0, bool_7: true, null);
						}, int_);
						if (bitmapSource2 != null)
						{
							PlanImageExportHelper.KKMmxWN5a2A(bitmapSource2, System.IO.Path.Combine(directoryName, $"02_MatDung_{num2:D2}_Truc_{aJHmvSNXUOS(P0WvGxYUHbt.Name)}.png"));
							num++;
							num2++;
						}
					}
				}
				if (flag2)
				{
					BitmapSource bitmapSource3 = PlanImageExportHelper.evHmx0c8LCU(1400.0, 920.0, lmnE0JmmXSYBDa520NAT_, (Canvas canvas_0, ColumnThemePalette columnThemePalette_2) =>
					{
						t7Hmv2UnmWQ(canvas_0, 1400.0, 920.0, columnThemePalette_2, bool_7: false);
					}, int_);
					if (bitmapSource3 != null)
					{
						PlanImageExportHelper.KKMmxWN5a2A(bitmapSource3, System.IO.Path.Combine(directoryName, "03_MoHinh_3D.png"));
						num++;
					}
				}
				if (flag3 && list.Count > 0)
				{
					foreach (string QOYvGNs1t06 in list)
					{
						List<ColumnCheckResult> rqIvGPmhGWx = readOnlyList2.Where((ColumnCheckResult r) => (string.IsNullOrEmpty(r.Group) ? r.Label : r.Group) == QOYvGNs1t06).ToList();
						ColumnCheckResult duovG33pRD9 = rqIvGPmhGWx.OrderBy((ColumnCheckResult r) => r.FS).FirstOrDefault();
						if (duovG33pRD9 != null)
						{
							List<InteractionCurvePoint> A45vGZWVWSp = kBFmv8PtCGA(duovG33pRD9);
							BitmapSource bitmapSource4 = PlanImageExportHelper.evHmx0c8LCU(1220.0, 560.0, lmnE0JmmXSYBDa520NAT_, (Canvas c, ColumnThemePalette pal) =>
							{
								gICmv5yAoJY(c, 1220.0, 560.0, pal, duovG33pRD9, A45vGZWVWSp, rqIvGPmhGWx);
							}, int_);
							if (bitmapSource4 != null)
							{
								PlanImageExportHelper.KKMmxWN5a2A(bitmapSource4, System.IO.Path.Combine(directoryName, $"04_ChiTiet_{aJHmvSNXUOS(QOYvGNs1t06)}_{aJHmvSNXUOS(duovG33pRD9.Story)}.png"));
								num++;
							}
						}
					}
				}
				P4Imvo2pEnU.StatusText = $"Da xuat {num} hinh thuyet minh vao thu muc: {directoryName}";
				if (num > 0)
				{
					Process.Start(new ProcessStartInfo
					{
						FileName = directoryName,
						UseShellExecute = true
					});
				}
			}
			else
			{
				P4Imvo2pEnU.StatusText = "Da huy xuat bo hinh thuyet minh.";
			}
		}
		catch (Exception ex)
		{
			P4Imvo2pEnU.StatusText = "Loi xuat bo hinh thuyet minh: " + ex.Message;
		}
	}

	private Dictionary<string, string> XKZmvqfTZrY()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		try
		{
			ColumnThemePalette lmnE0JmmXSYBDa520NAT_ = Fu1mbJTqIZF();
			int int_ = Math.Min(Y1embDvSZlL(), 240);
			if (P4Imvo2pEnU.PlanColumnItems != null && P4Imvo2pEnU.PlanColumnItems.Count > 0)
			{
				string value = PlanImageExportHelper.Xo6mxS9cs1e(PlanImageExportHelper.evHmx0c8LCU(1360.0, 900.0, lmnE0JmmXSYBDa520NAT_, (Canvas canvas_0, ColumnThemePalette columnThemePalette_2) =>
				{
					qR7mbKokySO(canvas_0, 1360.0, 900.0, columnThemePalette_2, P4Imvo2pEnU.PlanColumnItems, 1.0, 0.0, 0.0, bool_7: true);
				}, int_));
				if (!string.IsNullOrEmpty(value))
				{
					dictionary["Mặt bằng bố trí cột (" + P4Imvo2pEnU.PlanViewStory + ")"] = value;
				}
			}
			ColumnGridLine QuRvGDKu5ST = P4Imvo2pEnU.SelectedElevationGrid ?? P4Imvo2pEnU.AvailableGrids?.FirstOrDefault();
			if (P4Imvo2pEnU.Etabs3DModelData != null && QuRvGDKu5ST != null)
			{
				string value2 = PlanImageExportHelper.Xo6mxS9cs1e(PlanImageExportHelper.evHmx0c8LCU(1440.0, 880.0, lmnE0JmmXSYBDa520NAT_, (Canvas c, ColumnThemePalette pal) =>
				{
					pAbmvhJSF07(c, 1440.0, 880.0, pal, QuRvGDKu5ST, 1.0, 0.0, 0.0, bool_7: true, null);
				}, int_));
				if (!string.IsNullOrEmpty(value2))
				{
					dictionary["Mặt đứng khung trục " + QuRvGDKu5ST.Name] = value2;
				}
			}
			if (P4Imvo2pEnU.Etabs3DModelData != null)
			{
				string value3 = PlanImageExportHelper.Xo6mxS9cs1e(PlanImageExportHelper.evHmx0c8LCU(1360.0, 880.0, lmnE0JmmXSYBDa520NAT_, (Canvas canvas_0, ColumnThemePalette columnThemePalette_2) =>
				{
					t7Hmv2UnmWQ(canvas_0, 1360.0, 880.0, columnThemePalette_2, bool_7: false);
				}, int_));
				if (!string.IsNullOrEmpty(value3))
				{
					dictionary["Mô hình tổng thể 3D (N–M–My TCVN 5574:2018)"] = value3;
				}
			}
			IReadOnlyList<ColumnCheckResult> readOnlyList;
			if (P4Imvo2pEnU.CheckResults == null || P4Imvo2pEnU.CheckResults.Count <= 0)
			{
				readOnlyList = P4Imvo2pEnU.AllCheckResults;
			}
			else
			{
				IReadOnlyList<ColumnCheckResult> checkResults = P4Imvo2pEnU.CheckResults;
				readOnlyList = checkResults;
			}
			IReadOnlyList<ColumnCheckResult> ViUvGbCBVrr = readOnlyList;
			if (ViUvGbCBVrr != null && ViUvGbCBVrr.Count > 0)
			{
				ColumnCheckResult kUYvGGYsHlv = ViUvGbCBVrr.OrderBy((ColumnCheckResult r) => r.FS).FirstOrDefault();
				if (kUYvGGYsHlv != null)
				{
					List<InteractionCurvePoint> lKvvGhAFO1E = kBFmv8PtCGA(kUYvGGYsHlv);
					string value4 = PlanImageExportHelper.Xo6mxS9cs1e(PlanImageExportHelper.evHmx0c8LCU(1180.0, 520.0, lmnE0JmmXSYBDa520NAT_, (Canvas c, ColumnThemePalette pal) =>
					{
						gICmv5yAoJY(c, 1180.0, 520.0, pal, kUYvGGYsHlv, lKvvGhAFO1E, ViUvGbCBVrr);
					}, int_));
					if (!string.IsNullOrEmpty(value4))
					{
						dictionary[$"Mặt cắt & Biểu đồ tương tác trường hợp bất lợi nhất ({kUYvGGYsHlv.Group ?? kUYvGGYsHlv.Label} - {kUYvGGYsHlv.Story})"] = value4;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}


	static TinhCotTCVNWindow()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		K11mBRch6Xr = DependencyProperty.Register("PitchText", typeof(string), typeof(TinhCotTCVNWindow), new PropertyMetadata((object)"30"));
	}

	[CompilerGenerated]
	private bool C6NmvglTsyX(EtabsStoryInfo etabsStoryInfo_0)
	{
		return etabsStoryInfo_0.Name == P4Imvo2pEnU.View3DStory;
	}

	[CompilerGenerated]
	private void FDqmvaEZSUT(Canvas canvas_0, ColumnThemePalette columnThemePalette_0)
	{
		qR7mbKokySO(canvas_0, 1400.0, 960.0, columnThemePalette_0, P4Imvo2pEnU.PlanColumnItems, 1.0, 0.0, 0.0, bool_7: true);
	}

	[CompilerGenerated]
	private void Af0mvKr3lBQ(Canvas canvas_0, ColumnThemePalette columnThemePalette_0)
	{
		t7Hmv2UnmWQ(canvas_0, 1400.0, 920.0, columnThemePalette_0, bool_7: false);
	}

	[CompilerGenerated]
	private void tJimvE0MgZ2(Canvas canvas_0, ColumnThemePalette columnThemePalette_0)
	{
		qR7mbKokySO(canvas_0, 1360.0, 900.0, columnThemePalette_0, P4Imvo2pEnU.PlanColumnItems, 1.0, 0.0, 0.0, bool_7: true);
	}

	[CompilerGenerated]
	private void e7mmv4wiyli(Canvas canvas_0, ColumnThemePalette columnThemePalette_0)
	{
		t7Hmv2UnmWQ(canvas_0, 1360.0, 880.0, columnThemePalette_0, bool_7: false);
	}

	internal static bool vQcvHn6bPESfsvqYy7FQ()
	{
		return ONhDl26bZorLckQ3Dlq6 == null;
	}
}

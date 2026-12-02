using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public partial class ModelEtabsWindow : BaseWindow, IComponentConnector
{
	public enum SnapType
	{
		None,
		Grid,
		Endpoint,
		Midpoint,
		Intersection,
		Center,
		Perpendicular,
		Nearest,
		Ortho
	}

	public class ncGTC5v4cmuR8pyoW44l
	{
		[CompilerGenerated]
		private Point3DData OgMv4TpfvuX;

		[CompilerGenerated]
		private Point dtkv43uwpsW;

		[CompilerGenerated]
		private SnapType hhZv4ZR5vpD;

		[CompilerGenerated]
		private string ow8v4PMKghL;

		internal static object lOUeEbIlzG2SupNrdvUF;

		public Point3DData Point3D
		{
			[CompilerGenerated]
			get
			{
				return OgMv4TpfvuX;
			}
			[CompilerGenerated]
			set
			{
				OgMv4TpfvuX = value;
			}
		}

		public Point ScreenPoint
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return dtkv43uwpsW;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				dtkv43uwpsW = value;
			}
		}

		public SnapType Type
		{
			[CompilerGenerated]
			get
			{
				return hhZv4ZR5vpD;
			}
			[CompilerGenerated]
			set
			{
				hhZv4ZR5vpD = value;
			}
		}

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return ow8v4PMKghL;
			}
			[CompilerGenerated]
			set
			{
				ow8v4PMKghL = value;
			}
		}

		internal static bool M4NshuIMVvSkDZxvJYHp()
		{
			return lOUeEbIlzG2SupNrdvUF == null;
		}
	}

	private double W4vm4YP2jeZ = -45.0;

	private double tj2m4dMeWrg = 30.0;

	private double T9om4pVYmP1 = 15.0;

	private Point bk9m4t3cKBg = new Point(0.0, 0.0);

	private Point zlem4zpGtu6;

	private bool skLmoVBDSWy;

	private bool xiimongfKsT;

	private ModelEtabsRevitBuilderHandler YiImos20gKx;

	private ExternalEvent LjJmoHHIrcp;

	private bool FXVmoUtqQ01;

	private Point fyYmoLcyeVM;

	private System.Windows.Shapes.Rectangle YtrmoCGZfM2;

	private List<Point3DData> j6MmoidlijC = new List<Point3DData>();

	private Point3DData BCWmoe25ehx;

	private bool ejtmolvPNV8;

	private Point3DData RnOmoMID48R;

	private bool sfpmo9pfCBs;

	private ncGTC5v4cmuR8pyoW44l zXmmox4MwRU;

	private bool GSumomeoCsS;

	private static object Sj16Rc6QndwEKm4jMHra;

	private ModelEtabsViewModel ViewModel => DataContext as ModelEtabsViewModel;

	public ModelEtabsWindow(Document document_0)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		YiImos20gKx = new ModelEtabsRevitBuilderHandler();
		LjJmoHHIrcp = ExternalEvent.Create(YiImos20gKx);
		((ModelEtabsViewModel)(DataContext = new ModelEtabsViewModel(document_0, LjJmoHHIrcp, YiImos20gKx))).OnCanvasRedrawRequested += mpUm4DXb1bF;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			mpUm4DXb1bF();
		};
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			mpUm4DXb1bF();
		};
		((UIElement)Viewport3DCanvas).PreviewMouseDown += Y6gm46uZPKc;
		((UIElement)Viewport3DCanvas).MouseMove += XKOm4rd5iY8;
		((UIElement)Viewport3DCanvas).MouseUp += lvSm4XiYfrV;
		((UIElement)Viewport3DCanvas).MouseWheel += dsAm413BRpB;
		KeyDown += (object sender, KeyEventArgs e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Invalid comparison between Unknown and I4
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Invalid comparison between Unknown and I4
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Invalid comparison between Unknown and I4
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Invalid comparison between Unknown and I4
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Invalid comparison between Unknown and I4
			if ((int)e.Key != 32)
			{
				if ((int)e.Key == 13 || (int)e.Key == 6 || (int)e.Key == 18)
				{
					OPcm4Kx4UHf();
				}
				else if ((Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2)
				{
					if ((int)e.Key != 69)
					{
						if ((int)e.Key == 68)
						{
							ViewModel?.Yo6mghl60IZ();
						}
					}
					else
					{
						ViewModel?.sXPmgGT9vx2();
					}
				}
			}
			else
			{
				ViewModel?.pLqmguqfZC8();
			}
		};
	}

	private void T5qm4JfVLa8()
	{
	}

	private void mpUm4DXb1bF()
	{
		//IL_3677: Unknown result type (might be due to invalid IL or missing references)
		//IL_367c: Unknown result type (might be due to invalid IL or missing references)
		//IL_234d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2352: Unknown result type (might be due to invalid IL or missing references)
		//IL_236d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2372: Unknown result type (might be due to invalid IL or missing references)
		//IL_237b: Unknown result type (might be due to invalid IL or missing references)
		//IL_237d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b20: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_17cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_18db: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e39: Unknown result type (might be due to invalid IL or missing references)
		//IL_193d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1942: Unknown result type (might be due to invalid IL or missing references)
		//IL_196d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1972: Unknown result type (might be due to invalid IL or missing references)
		//IL_1447: Unknown result type (might be due to invalid IL or missing references)
		//IL_144c: Unknown result type (might be due to invalid IL or missing references)
		//IL_147c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1481: Unknown result type (might be due to invalid IL or missing references)
		//IL_3578: Unknown result type (might be due to invalid IL or missing references)
		//IL_357d: Unknown result type (might be due to invalid IL or missing references)
		//IL_35b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_35bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_091b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_094b: Unknown result type (might be due to invalid IL or missing references)
		//IL_37b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_37b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_37f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_37f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3360: Unknown result type (might be due to invalid IL or missing references)
		//IL_3365: Unknown result type (might be due to invalid IL or missing references)
		//IL_336e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3377: Unknown result type (might be due to invalid IL or missing references)
		//IL_33be: Unknown result type (might be due to invalid IL or missing references)
		//IL_33c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_33e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_242e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2433: Unknown result type (might be due to invalid IL or missing references)
		//IL_243e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2443: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1daa: Unknown result type (might be due to invalid IL or missing references)
		//IL_149b: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2faa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e53: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e41: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3095: Unknown result type (might be due to invalid IL or missing references)
		//IL_30b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_30bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1086: Unknown result type (might be due to invalid IL or missing references)
		//IL_108b: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2121: Unknown result type (might be due to invalid IL or missing references)
		//IL_2126: Unknown result type (might be due to invalid IL or missing references)
		//IL_1276: Unknown result type (might be due to invalid IL or missing references)
		//IL_128b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1290: Unknown result type (might be due to invalid IL or missing references)
		//IL_151e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1523: Unknown result type (might be due to invalid IL or missing references)
		//IL_1555: Unknown result type (might be due to invalid IL or missing references)
		//IL_155a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1563: Unknown result type (might be due to invalid IL or missing references)
		//IL_1565: Unknown result type (might be due to invalid IL or missing references)
		//IL_157f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1581: Unknown result type (might be due to invalid IL or missing references)
		//IL_159b: Unknown result type (might be due to invalid IL or missing references)
		//IL_159d: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_34bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_34c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_3752: Unknown result type (might be due to invalid IL or missing references)
		//IL_3757: Unknown result type (might be due to invalid IL or missing references)
		//IL_1175: Unknown result type (might be due to invalid IL or missing references)
		//IL_118a: Unknown result type (might be due to invalid IL or missing references)
		//IL_118f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c50: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c70: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_25ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_25fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_260e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2613: Unknown result type (might be due to invalid IL or missing references)
		//IL_2635: Unknown result type (might be due to invalid IL or missing references)
		//IL_263a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1729: Unknown result type (might be due to invalid IL or missing references)
		//IL_1739: Unknown result type (might be due to invalid IL or missing references)
		//IL_173e: Unknown result type (might be due to invalid IL or missing references)
		//IL_175d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1762: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cce: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1375: Unknown result type (might be due to invalid IL or missing references)
		//IL_137a: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_280a: Unknown result type (might be due to invalid IL or missing references)
		//IL_280f: Unknown result type (might be due to invalid IL or missing references)
		//IL_281a: Unknown result type (might be due to invalid IL or missing references)
		//IL_281f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ce7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_2af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c10: Unknown result type (might be due to invalid IL or missing references)
		//IL_29d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_29e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_29e8: Unknown result type (might be due to invalid IL or missing references)
		if (Viewport3DCanvas == null || ViewModel?.Model == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)Viewport3DCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)Viewport3DCanvas).ActualHeight;
		if (actualWidth <= 10.0 || actualHeight <= 10.0)
		{
			return;
		}
		StructuralModel3D model = ViewModel.Model;
		double K9xv4GjU9mg = actualWidth / 2.0 + bk9m4t3cKBg.X;
		double fGrv4hXPbTu = actualHeight / 2.0 + bk9m4t3cKBg.Y;
		Func<Point3DData, Point> func = (Point3DData pt) =>
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			if (ViewModel.IsPlanViewMode)
			{
				double num42 = K9xv4GjU9mg + pt.X * T9om4pVYmP1;
				double num43 = fGrv4hXPbTu - pt.Y * T9om4pVYmP1;
				return new Point(num42, num43);
			}
			if (!ViewModel.IsElevationViewMode)
			{
				double num44 = W4vm4YP2jeZ * Math.PI / 180.0;
				double num45 = tj2m4dMeWrg * Math.PI / 180.0;
				double num46 = pt.X * Math.Cos(num44) - pt.Y * Math.Sin(num44);
				double num47 = pt.X * Math.Sin(num44) + pt.Y * Math.Cos(num44);
				double z3 = pt.Z;
				double num48 = num46;
				Math.Cos(num45);
				Math.Sin(num45);
				double num49 = num47 * Math.Sin(num45) + z3 * Math.Cos(num45);
				double num50 = K9xv4GjU9mg + num48 * T9om4pVYmP1;
				double num51 = fGrv4hXPbTu - num49 * T9om4pVYmP1;
				return new Point(num50, num51);
			}
			string text20 = ViewModel.SelectedElevationGrid ?? "";
			string Hbuv4r0BCFH = text20.Replace("Trục ", "").Trim();
			double num52 = ((!model.XGrids.Any((GridAxisData g) => g.Name == Hbuv4r0BCFH)) ? pt.X : pt.Y);
			return new Point(K9xv4GjU9mg + num52 * T9om4pVYmP1, fGrv4hXPbTu - pt.Z * T9om4pVYmP1);
		};
		if (ViewModel.ShowGrids)
		{
			Brush brush_ = new SolidColorBrush(System.Windows.Media.Color.FromRgb(90, 90, 90));
			Brush brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(204, 204, 204));
			double num = model.XGrids.Min((GridAxisData g) => g.Position);
			double num2 = model.XGrids.Max((GridAxisData g) => g.Position);
			double num3 = model.YGrids.Min((GridAxisData g) => g.Position);
			double num4 = model.YGrids.Max((GridAxisData g) => g.Position);
			double num5 = 3.2;
			double x = num - num5;
			double x2 = num2 + num5;
			double y = num3 - num5;
			double y2 = num4 + num5;
			foreach (GridAxisData xGrid in model.XGrids)
			{
				Point point_ = func(new Point3DData(xGrid.Position, y, 0.0));
				Point point_2 = func(new Point3DData(xGrid.Position, y2, 0.0));
				CQim4wXdmDR((Canvas)Viewport3DCanvas, point_, point_2, brush_, 1.0, bool_6: true);
				if (ViewModel.ShowDimensions)
				{
					EWTm4QarmQM((Canvas)Viewport3DCanvas, point_.X, point_.Y, xGrid.Name, Brushes.DarkSlateGray, brush);
				}
			}
			foreach (GridAxisData yGrid in model.YGrids)
			{
				Point point_3 = func(new Point3DData(x, yGrid.Position, 0.0));
				Point point_4 = func(new Point3DData(x2, yGrid.Position, 0.0));
				CQim4wXdmDR((Canvas)Viewport3DCanvas, point_3, point_4, brush_, 1.0, bool_6: true);
				if (ViewModel.ShowDimensions)
				{
					EWTm4QarmQM((Canvas)Viewport3DCanvas, point_3.X, point_3.Y, yGrid.Name, Brushes.DarkSlateGray, brush);
				}
			}
			Point val;
			if (ViewModel.ShowDimensions && ViewModel.IsPlanViewMode)
			{
				val = func(new Point3DData(0.0, num3 - 1.2, 0.0));
				double y3 = val.Y;
				val = func(new Point3DData(0.0, num3 - 2.2, 0.0));
				double y4 = val.Y;
				for (int num6 = 0; num6 < model.XGrids.Count - 1; num6++)
				{
					GridAxisData gridAxisData = model.XGrids[num6];
					GridAxisData gridAxisData2 = model.XGrids[num6 + 1];
					val = func(new Point3DData(gridAxisData.Position, 0.0, 0.0));
					double x3 = val.X;
					val = func(new Point3DData(gridAxisData2.Position, 0.0, 0.0));
					double x4 = val.X;
					double value = Math.Round(gridAxisData2.Position - gridAxisData.Position, 3);
					aeQm475P2FD((Canvas)Viewport3DCanvas, x3, x4, y3, $"{value}m", brush);
				}
				if (model.XGrids.Count > 1)
				{
					val = func(new Point3DData(model.XGrids.First().Position, 0.0, 0.0));
					double x5 = val.X;
					val = func(new Point3DData(model.XGrids.Last().Position, 0.0, 0.0));
					double x6 = val.X;
					double value2 = Math.Round(model.XGrids.Last().Position - model.XGrids.First().Position, 3);
					aeQm475P2FD((Canvas)Viewport3DCanvas, x5, x6, y4, $"{value2}m", brush);
				}
				val = func(new Point3DData(num - 1.2, 0.0, 0.0));
				double x7 = val.X;
				val = func(new Point3DData(num - 2.2, 0.0, 0.0));
				double x8 = val.X;
				for (int num7 = 0; num7 < model.YGrids.Count - 1; num7++)
				{
					GridAxisData gridAxisData3 = model.YGrids[num7];
					GridAxisData gridAxisData4 = model.YGrids[num7 + 1];
					val = func(new Point3DData(0.0, gridAxisData3.Position, 0.0));
					double y5 = val.Y;
					val = func(new Point3DData(0.0, gridAxisData4.Position, 0.0));
					double y6 = val.Y;
					double value3 = Math.Round(gridAxisData4.Position - gridAxisData3.Position, 3);
					yaJm4gJTZfq((Canvas)Viewport3DCanvas, y5, y6, x7, $"{value3}m", brush);
				}
				if (model.YGrids.Count > 1)
				{
					val = func(new Point3DData(0.0, model.YGrids.First().Position, 0.0));
					double y7 = val.Y;
					val = func(new Point3DData(0.0, model.YGrids.Last().Position, 0.0));
					double y8 = val.Y;
					double value4 = Math.Round(model.YGrids.Last().Position - model.YGrids.First().Position, 3);
					yaJm4gJTZfq((Canvas)Viewport3DCanvas, y7, y8, x8, $"{value4}m", brush);
				}
			}
			if (ViewModel.IsElevationViewMode)
			{
				string text = ViewModel.SelectedElevationGrid ?? "";
				string S9mv40UoaQi = text.Replace("Trục ", "").Trim();
				bool flag;
				double num8 = ((flag = model.XGrids.Any((GridAxisData g) => g.Name == S9mv40UoaQi)) ? (model.YGrids.Min((GridAxisData g) => g.Position) - num5) : (model.XGrids.Min((GridAxisData g) => g.Position) - num5));
				double num9 = ((!flag) ? (model.XGrids.Max((GridAxisData g) => g.Position) + num5) : (model.YGrids.Max((GridAxisData g) => g.Position) + num5));
				foreach (StoryLevelData story in model.Stories)
				{
					Point point_5 = func(new Point3DData(flag ? 0.0 : num8, (!flag) ? 0.0 : num8, story.Elevation));
					Point point_6 = func(new Point3DData((!flag) ? num9 : 0.0, flag ? num9 : 0.0, story.Elevation));
					CQim4wXdmDR((Canvas)Viewport3DCanvas, point_5, point_6, brush_, 1.0, bool_6: true);
					if (ViewModel.ShowDimensions)
					{
						EWTm4QarmQM((Canvas)Viewport3DCanvas, point_6.X + 65.0, point_6.Y, $"{story.Name} (+{story.Elevation}m)", Brushes.DarkSlateGray, brush);
					}
				}
				if (ViewModel.ShowDimensions && model.Stories.Count > 1)
				{
					val = func(new Point3DData((!flag) ? (num9 - 1.2) : 0.0, flag ? (num9 - 1.2) : 0.0, 0.0));
					double x9 = val.X;
					for (int num10 = 0; num10 < model.Stories.Count - 1; num10++)
					{
						StoryLevelData storyLevelData = model.Stories[num10];
						StoryLevelData storyLevelData2 = model.Stories[num10 + 1];
						val = func(new Point3DData(0.0, 0.0, storyLevelData.Elevation));
						double y9 = val.Y;
						val = func(new Point3DData(0.0, 0.0, storyLevelData2.Elevation));
						double y10 = val.Y;
						double value5 = Math.Round(storyLevelData2.Height, 3);
						yaJm4gJTZfq((Canvas)Viewport3DCanvas, y9, y10, x9, $"{value5}m", brush);
					}
				}
			}
		}
		if (ViewModel.ShowFootings)
		{
			Brush fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(139, 69, 19));
			foreach (FootingMember3D footing in model.Footings)
			{
				Point val2 = func(footing.CenterPoint);
				System.Windows.Shapes.Rectangle element = new System.Windows.Shapes.Rectangle
				{
					Width = 8.0,
					Height = 8.0,
					Fill = fill,
					Stroke = Brushes.Orange
				};
				Canvas.SetLeft(element, val2.X - 4.0);
				Canvas.SetTop(element, val2.Y - 4.0);
				((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(element);
			}
		}
		Func<string, bool> yJVv4w8dUV4 = (string elemStory) => string.IsNullOrEmpty(elemStory) || string.IsNullOrEmpty(ViewModel.SelectedPlanStoryName) || string.Equals(elemStory.Trim(), ViewModel.SelectedPlanStoryName.Trim(), StringComparison.OrdinalIgnoreCase);
		Func<ColumnMember3D, bool> func2 = (ColumnMember3D col) =>
		{
			if (col != null)
			{
				if (!ViewModel.IsPlanViewMode)
				{
					return true;
				}
				if (!yJVv4w8dUV4(col.StoryName))
				{
					StoryLevelData storyLevelData3 = ViewModel.Model.Stories?.FirstOrDefault((StoryLevelData s) => string.Equals(s.Name?.Trim(), ViewModel.SelectedPlanStoryName?.Trim(), StringComparison.OrdinalIgnoreCase));
					if (storyLevelData3 != null)
					{
						double elevation = storyLevelData3.Elevation;
						double num42 = Math.Min(col.BottomPoint.Z, col.TopPoint.Z) - 0.15;
						double num43 = Math.Max(col.BottomPoint.Z, col.TopPoint.Z) + 0.15;
						if (elevation >= num42 && !(elevation > num43))
						{
							return true;
						}
					}
					return false;
				}
				return true;
			}
			return false;
		};
		if (ViewModel.ShowColumns)
		{
			Brush brush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(230, 81, 0));
			Brush cyan = Brushes.Cyan;
			foreach (ColumnMember3D column in model.Columns)
			{
				if (ViewModel.IsPlanViewMode && !func2(column))
				{
					continue;
				}
				if (ViewModel.IsElevationViewMode)
				{
					string text2 = ViewModel.SelectedElevationGrid ?? "";
					string TIpv4IpLn5g = text2.Replace("Trục ", "").Trim();
					GridAxisData gridAxisData5 = model.XGrids.FirstOrDefault((GridAxisData g) => g.Name == TIpv4IpLn5g);
					GridAxisData gridAxisData6 = model.YGrids.FirstOrDefault((GridAxisData g) => g.Name == TIpv4IpLn5g);
					if ((gridAxisData5 != null && Math.Abs(column.BottomPoint.X - gridAxisData5.Position) > 0.05) || (gridAxisData6 != null && Math.Abs(column.BottomPoint.Y - gridAxisData6.Position) > 0.05))
					{
						continue;
					}
				}
				bool flag2 = ViewModel.SelectedElements != null && ViewModel.SelectedElements.Contains(column);
				Point point_7 = func(column.BottomPoint);
				Point point_8 = func(column.TopPoint);
				if (ViewModel.IsPlanViewMode)
				{
					double num11 = Math.Max(6.0, column.B / 1000.0 * T9om4pVYmP1);
					double num12 = Math.Max(6.0, column.H / 1000.0 * T9om4pVYmP1);
					System.Windows.Shapes.Rectangle element2 = new System.Windows.Shapes.Rectangle
					{
						Width = num11,
						Height = num12,
						Fill = (flag2 ? cyan : brush2),
						Stroke = (flag2 ? Brushes.Yellow : Brushes.White),
						StrokeThickness = ((!flag2) ? 1 : 2),
						RenderTransformOrigin = new Point(0.5, 0.5),
						RenderTransform = new RotateTransform(column.Rotation)
					};
					Canvas.SetLeft(element2, point_8.X - num11 / 2.0);
					Canvas.SetTop(element2, point_8.Y - num12 / 2.0);
					((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(element2);
				}
				else
				{
					CQim4wXdmDR((Canvas)Viewport3DCanvas, point_7, point_8, flag2 ? cyan : brush2, flag2 ? 5 : 3, bool_6: false);
				}
			}
		}
		if (ViewModel.ShowBeams)
		{
			Brush brush3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(33, 150, 243));
			Brush brush4 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 193, 7));
			Brush cyan2 = Brushes.Cyan;
			foreach (BeamMember3D beam in model.Beams)
			{
				if (ViewModel.IsPlanViewMode && !yJVv4w8dUV4(beam.StoryName))
				{
					continue;
				}
				if (ViewModel.IsElevationViewMode)
				{
					string text3 = ViewModel.SelectedElevationGrid ?? "";
					string eSGv4WKkK9Z = text3.Replace("Trục ", "").Trim();
					GridAxisData gridAxisData7 = model.XGrids.FirstOrDefault((GridAxisData g) => g.Name == eSGv4WKkK9Z);
					GridAxisData gridAxisData8 = model.YGrids.FirstOrDefault((GridAxisData g) => g.Name == eSGv4WKkK9Z);
					if ((gridAxisData7 != null && (Math.Abs(beam.StartPoint.X - gridAxisData7.Position) > 0.05 || Math.Abs(beam.EndPoint.X - gridAxisData7.Position) > 0.05)) || (gridAxisData8 != null && (Math.Abs(beam.StartPoint.Y - gridAxisData8.Position) > 0.05 || Math.Abs(beam.EndPoint.Y - gridAxisData8.Position) > 0.05)))
					{
						continue;
					}
				}
				bool flag3 = ViewModel.SelectedElements != null && ViewModel.SelectedElements.Contains(beam);
				Point val3 = func(beam.StartPoint);
				Point val4 = func(beam.EndPoint);
				ModelEtabsWindow modelEtabsWindow2 = this;
				object viewport3DCanvas = Viewport3DCanvas;
				Point point_9 = val3;
				Point point_10 = val4;
				Brush brush_2;
				if (flag3)
				{
					brush_2 = cyan2;
				}
				else
				{
					brush_2 = (beam.IsEdgeBeam ? brush4 : brush3);
				}
				modelEtabsWindow2.CQim4wXdmDR((Canvas)viewport3DCanvas, point_9, point_10, brush_2, (!flag3) ? 2.0 : 4.5, bool_6: false);
			}
		}
		if (ViewModel.ShowSlabs)
		{
			foreach (SlabPanel3D slab in model.Slabs)
			{
				if (ViewModel.IsPlanViewMode && !yJVv4w8dUV4(slab.StoryName))
				{
					continue;
				}
				bool flag4;
				Brush fill2 = ((!(flag4 = ViewModel.SelectedElements != null && ViewModel.SelectedElements.Contains(slab))) ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, 74, 159, 229)) : new SolidColorBrush(System.Windows.Media.Color.FromArgb(90, byte.MaxValue, 215, 0)));
				Brush stroke = ((!flag4) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229)) : Brushes.Yellow);
				if (slab.BoundaryPoints.Count < 3)
				{
					continue;
				}
				Polygon polygon = new Polygon
				{
					Fill = fill2,
					Stroke = stroke,
					StrokeThickness = ((!flag4) ? 1.0 : 2.5)
				};
				foreach (Point3DData boundaryPoint in slab.BoundaryPoints)
				{
					polygon.Points.Add(func(boundaryPoint));
				}
				((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(polygon);
			}
		}
		if (ViewModel.ShowOpenings && model.Openings != null)
		{
			foreach (OpeningPanel3D opening in model.Openings)
			{
				if (ViewModel.IsPlanViewMode && !yJVv4w8dUV4(opening.StoryName))
				{
					continue;
				}
				bool flag5;
				Brush fill3 = ((!(flag5 = ViewModel.SelectedElements != null && ViewModel.SelectedElements.Contains(opening))) ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(35, byte.MaxValue, 167, 38)) : new SolidColorBrush(System.Windows.Media.Color.FromArgb(90, byte.MaxValue, 167, 38)));
				Brush brush5 = (flag5 ? Brushes.Yellow : new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 167, 38)));
				if (opening.BoundaryPoints == null || opening.BoundaryPoints.Count < 3)
				{
					continue;
				}
				Polygon polygon2 = new Polygon
				{
					Fill = fill3,
					Stroke = brush5,
					StrokeThickness = ((!flag5) ? 1.2 : 2.5),
					StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
				};
				List<Point> list = new List<Point>();
				foreach (Point3DData boundaryPoint2 in opening.BoundaryPoints)
				{
					Point val5 = func(boundaryPoint2);
					polygon2.Points.Add(val5);
					list.Add(val5);
				}
				((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(polygon2);
				if (list.Count == 4)
				{
					CQim4wXdmDR((Canvas)Viewport3DCanvas, list[0], list[2], brush5, 1.0, bool_6: true);
					CQim4wXdmDR((Canvas)Viewport3DCanvas, list[1], list[3], brush5, 1.0, bool_6: true);
				}
			}
		}
		bool flag6 = ViewModel.ShowSlabLabels || ViewModel.ShowLabels;
		bool flag7 = ViewModel.ShowSlabSections || ViewModel.ShowSections;
		bool flag8 = ViewModel.ShowBeamLabels || ViewModel.ShowLabels;
		bool flag9 = ViewModel.ShowBeamSections || ViewModel.ShowSections;
		bool flag10 = ViewModel.ShowColumnLabels || ViewModel.ShowLabels;
		bool flag11 = ViewModel.ShowColumnSections || ViewModel.ShowSections;
		Brush background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 20, 20, 25));
		Size desiredSize;
		if (!ViewModel.IsPlanViewMode)
		{
			if (ViewModel.IsElevationViewMode)
			{
				string text4 = ViewModel.SelectedElevationGrid ?? "";
				string vHLv4u2F4Gj = text4.Replace("Trục ", "").Trim();
				GridAxisData gridAxisData9 = model.XGrids.FirstOrDefault((GridAxisData g) => g.Name == vHLv4u2F4Gj);
				GridAxisData gridAxisData10 = model.YGrids.FirstOrDefault((GridAxisData g) => g.Name == vHLv4u2F4Gj);
				if (ViewModel.ShowColumns && (flag10 | flag11))
				{
					foreach (ColumnMember3D column2 in model.Columns)
					{
						if ((gridAxisData9 == null || !(Math.Abs(column2.BottomPoint.X - gridAxisData9.Position) > 0.05)) && (gridAxisData10 == null || !(Math.Abs(column2.BottomPoint.Y - gridAxisData10.Position) > 0.05)))
						{
							Point val6 = func(column2.BottomPoint);
							Point val7 = func(column2.TopPoint);
							double num13 = (val6.X + val7.X) / 2.0;
							double num14 = (val6.Y + val7.Y) / 2.0;
							string text5 = Nfdm4hAgkVf(column2.Name);
							string text6 = $"{column2.B}x{column2.H}";
							string text7;
							if (flag10 & flag11)
							{
								text7 = text5 + " (" + text6 + ")";
							}
							else
							{
								text7 = (flag10 ? text5 : ("(" + text6 + ")"));
							}
							TextBlock textBlock = new TextBlock
							{
								Text = text7,
								Foreground = Brushes.Coral,
								FontSize = 9.5,
								FontWeight = FontWeights.Bold
							};
							textBlock.Measure(new Size(300.0, 100.0));
							Canvas.SetLeft(textBlock, num13 + 8.0);
							desiredSize = textBlock.DesiredSize;
							Canvas.SetTop(textBlock, num14 - desiredSize.Height / 2.0);
							((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(textBlock);
						}
					}
				}
				if (ViewModel.ShowBeams && (flag8 | flag9))
				{
					foreach (BeamMember3D beam2 in model.Beams)
					{
						if ((gridAxisData9 == null || (!(Math.Abs(beam2.StartPoint.X - gridAxisData9.Position) > 0.05) && !(Math.Abs(beam2.EndPoint.X - gridAxisData9.Position) > 0.05))) && (gridAxisData10 == null || (!(Math.Abs(beam2.StartPoint.Y - gridAxisData10.Position) > 0.05) && !(Math.Abs(beam2.EndPoint.Y - gridAxisData10.Position) > 0.05))))
						{
							Point val8 = func(beam2.StartPoint);
							Point val9 = func(beam2.EndPoint);
							double num15 = (val8.X + val9.X) / 2.0;
							double num16 = (val8.Y + val9.Y) / 2.0;
							string text8 = Nfdm4hAgkVf(beam2.Name);
							string text9 = $"{beam2.B}x{beam2.H}";
							string text10;
							if (flag8 & flag9)
							{
								text10 = text8 + " (" + text9 + ")";
							}
							else
							{
								text10 = ((!flag8) ? ("(" + text9 + ")") : text8);
							}
							TextBlock textBlock2 = new TextBlock
							{
								Text = text10,
								Foreground = (beam2.IsEdgeBeam ? Brushes.Gold : Brushes.LightCyan),
								FontSize = 9.5,
								FontWeight = FontWeights.SemiBold
							};
							textBlock2.Measure(new Size(300.0, 100.0));
							desiredSize = textBlock2.DesiredSize;
							Canvas.SetLeft(textBlock2, num15 - desiredSize.Width / 2.0);
							Canvas.SetTop(textBlock2, num16 - 14.0);
							((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(textBlock2);
						}
					}
				}
			}
		}
		else
		{
			if (ViewModel.ShowSlabs && (flag6 | flag7))
			{
				foreach (SlabPanel3D slab2 in model.Slabs)
				{
					if (!(slab2.StoryName != ViewModel.SelectedPlanStoryName) && slab2.BoundaryPoints != null && slab2.BoundaryPoints.Count != 0)
					{
						double x10 = slab2.BoundaryPoints.Average((Point3DData pt) => pt.X);
						double y11 = slab2.BoundaryPoints.Average((Point3DData pt) => pt.Y);
						double z = slab2.BoundaryPoints.Average((Point3DData pt) => pt.Z);
						Point val10 = func(new Point3DData(x10, y11, z));
						string text11 = Nfdm4hAgkVf(slab2.Name);
						string text12 = $"h={slab2.Thickness}mm";
						string text13;
						if (flag6 & flag7)
						{
							text13 = text11 + " (" + text12 + ")";
						}
						else
						{
							text13 = (flag6 ? text11 : ("(" + text12 + ")"));
						}
						Border border = new Border
						{
							Background = background,
							BorderBrush = Brushes.DodgerBlue,
							BorderThickness = new Thickness(0.5),
							CornerRadius = new CornerRadius(2.0),
							Padding = new Thickness(4.0, 2.0, 4.0, 2.0),
							Child = new TextBlock
							{
								Text = text13,
								Foreground = Brushes.Yellow,
								FontSize = 9.5,
								FontWeight = FontWeights.SemiBold,
								TextAlignment = TextAlignment.Center
							}
						};
						border.Measure(new Size(200.0, 200.0));
						double x11 = val10.X;
						desiredSize = border.DesiredSize;
						Canvas.SetLeft(border, x11 - desiredSize.Width / 2.0);
						double y12 = val10.Y;
						desiredSize = border.DesiredSize;
						Canvas.SetTop(border, y12 - desiredSize.Height / 2.0);
						((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(border);
					}
				}
			}
			if (ViewModel.ShowBeams && (flag8 | flag9))
			{
				foreach (BeamMember3D beam3 in model.Beams)
				{
					if (beam3.StoryName != ViewModel.SelectedPlanStoryName)
					{
						continue;
					}
					Point val11 = func(beam3.StartPoint);
					Point val12 = func(beam3.EndPoint);
					double num17 = (val11.X + val12.X) / 2.0;
					double num18 = (val11.Y + val12.Y) / 2.0;
					double x12 = val12.X - val11.X;
					double num19 = Math.Atan2(val12.Y - val11.Y, x12);
					double num20 = num19 * 180.0 / Math.PI;
					if (num20 <= 90.0)
					{
						if (num20 < -90.0)
						{
							num20 += 180.0;
						}
					}
					else
					{
						num20 -= 180.0;
					}
					double num21 = ((!(num20 > 0.0)) ? (num19 + Math.PI / 2.0) : (num19 - Math.PI / 2.0));
					double num22 = 10.0;
					double num23 = Math.Cos(num21) * num22;
					double num24 = Math.Sin(num21) * num22;
					string text14 = Nfdm4hAgkVf(beam3.Name);
					string text15 = $"{beam3.B}x{beam3.H}";
					string text16;
					if (flag8 & flag9)
					{
						text16 = text14 + " (" + text15 + ")";
					}
					else
					{
						text16 = (flag8 ? text14 : ("(" + text15 + ")"));
					}
					TextBlock textBlock3 = new TextBlock
					{
						Text = text16,
						Foreground = (beam3.IsEdgeBeam ? Brushes.Gold : Brushes.LightCyan),
						FontSize = 9.5,
						FontWeight = FontWeights.SemiBold,
						RenderTransformOrigin = new Point(0.5, 0.5),
						RenderTransform = new RotateTransform(num20)
					};
					textBlock3.Measure(new Size(300.0, 100.0));
					double num25 = num17 + num23;
					desiredSize = textBlock3.DesiredSize;
					Canvas.SetLeft(textBlock3, num25 - desiredSize.Width / 2.0);
					double num26 = num18 + num24;
					desiredSize = textBlock3.DesiredSize;
					Canvas.SetTop(textBlock3, num26 - desiredSize.Height / 2.0);
					((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(textBlock3);
				}
			}
			if (ViewModel.ShowColumns && (flag10 | flag11))
			{
				foreach (ColumnMember3D column3 in model.Columns)
				{
					if (!(column3.StoryName != ViewModel.SelectedPlanStoryName))
					{
						Point val13 = func(column3.TopPoint);
						string text17 = Nfdm4hAgkVf(column3.Name);
						string text18 = $"{column3.B}x{column3.H}";
						string text19;
						if (flag10 & flag11)
						{
							text19 = text17 + " (" + text18 + ")";
						}
						else
						{
							text19 = ((!flag10) ? ("(" + text18 + ")") : text17);
						}
						TextBlock textBlock4 = new TextBlock
						{
							Text = text19,
							Foreground = Brushes.Coral,
							FontSize = 9.5,
							FontWeight = FontWeights.Bold
						};
						textBlock4.Measure(new Size(300.0, 100.0));
						Canvas.SetLeft(textBlock4, val13.X + 10.0);
						Canvas.SetTop(textBlock4, val13.Y - 16.0);
						((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(textBlock4);
					}
				}
			}
		}
		if (ViewModel.ShowSlabs && (ViewModel.ShowLoadSDL || ViewModel.ShowLoadLIVE))
		{
			foreach (SlabPanel3D slab3 in model.Slabs)
			{
				if ((!ViewModel.IsPlanViewMode || !(slab3.StoryName != ViewModel.SelectedPlanStoryName)) && slab3.BoundaryPoints != null && slab3.BoundaryPoints.Count != 0)
				{
					double x13 = slab3.BoundaryPoints.Average((Point3DData pt) => pt.X);
					double y13 = slab3.BoundaryPoints.Average((Point3DData pt) => pt.Y);
					double z2 = slab3.BoundaryPoints.Average((Point3DData pt) => pt.Z);
					Point val14 = func(new Point3DData(x13, y13, z2));
					double num27 = 14.0;
					if (ViewModel.ShowLoadSDL && !(slab3.DeadLoad <= 0.0))
					{
						TextBlock textBlock5 = new TextBlock
						{
							Text = $"• SDL: {slab3.DeadLoad:0.##} kN/m²",
							Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(129, 199, 132)),
							FontSize = 9.0,
							FontWeight = FontWeights.Bold
						};
						textBlock5.Measure(new Size(200.0, 50.0));
						double x14 = val14.X;
						desiredSize = textBlock5.DesiredSize;
						Canvas.SetLeft(textBlock5, x14 - desiredSize.Width / 2.0);
						Canvas.SetTop(textBlock5, val14.Y + num27);
						((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(textBlock5);
						num27 += 12.0;
					}
					if (ViewModel.ShowLoadLIVE && slab3.LiveLoad > 0.0)
					{
						TextBlock textBlock6 = new TextBlock
						{
							Text = $"• LIVE: {slab3.LiveLoad:0.##} kN/m²",
							Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(186, 104, 200)),
							FontSize = 9.0,
							FontWeight = FontWeights.Bold
						};
						textBlock6.Measure(new Size(200.0, 50.0));
						double x15 = val14.X;
						desiredSize = textBlock6.DesiredSize;
						Canvas.SetLeft(textBlock6, x15 - desiredSize.Width / 2.0);
						Canvas.SetTop(textBlock6, val14.Y + num27);
						((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(textBlock6);
					}
				}
			}
		}
		if (ViewModel.ShowBeams && ViewModel.ShowLoadWALL)
		{
			foreach (BeamMember3D beam4 in model.Beams)
			{
				if ((!ViewModel.IsPlanViewMode || !(beam4.StoryName != ViewModel.SelectedPlanStoryName)) && !(beam4.WallLoad <= 0.0))
				{
					Point val15 = func(beam4.StartPoint);
					Point val16 = func(beam4.EndPoint);
					double num28 = (val15.X + val16.X) / 2.0;
					double num29 = (val15.Y + val16.Y) / 2.0;
					TextBlock textBlock7 = new TextBlock
					{
						Text = $"g_wall={beam4.WallLoad:0.##}kN/m",
						Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 183, 77)),
						FontSize = 8.5,
						FontWeight = FontWeights.SemiBold
					};
					textBlock7.Measure(new Size(200.0, 50.0));
					desiredSize = textBlock7.DesiredSize;
					Canvas.SetLeft(textBlock7, num28 - desiredSize.Width / 2.0);
					Canvas.SetTop(textBlock7, num29 + 4.0);
					((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(textBlock7);
				}
			}
		}
		if (ViewModel.ShowBeams && (ViewModel.ShowWindXDon || ViewModel.ShowWindXHut || ViewModel.ShowWindYDon || ViewModel.ShowWindYHut || ViewModel.ShowLoadWIND))
		{
			WindStoryLoad windStoryLoad = model.WindStoryLoads.FirstOrDefault((WindStoryLoad w) => w.StoryName == ViewModel.SelectedPlanStoryName);
			if (windStoryLoad != null)
			{
				double num30 = ((model.XGrids.Count <= 0) ? 0.0 : model.XGrids.Min((GridAxisData g) => g.Position));
				double num31 = ((model.XGrids.Count > 0) ? model.XGrids.Max((GridAxisData g) => g.Position) : 0.0);
				double num32 = ((model.YGrids.Count <= 0) ? 0.0 : model.YGrids.Min((GridAxisData g) => g.Position));
				double num33 = ((model.YGrids.Count <= 0) ? 0.0 : model.YGrids.Max((GridAxisData g) => g.Position));
				foreach (BeamMember3D beam5 in model.Beams)
				{
					if (beam5.IsEdgeBeam && (!ViewModel.IsPlanViewMode || !(beam5.StoryName != ViewModel.SelectedPlanStoryName)))
					{
						Point val17 = func(beam5.StartPoint);
						Point val18 = func(beam5.EndPoint);
						double num34 = (val17.X + val18.X) / 2.0;
						double num35 = (val17.Y + val18.Y) / 2.0;
						if ((ViewModel.ShowWindXDon || ViewModel.ShowLoadWIND) && Math.Abs(beam5.StartPoint.X - num30) < 0.05 && Math.Abs(beam5.EndPoint.X - num30) < 0.05)
						{
							TextBlock textBlock8 = new TextBlock
							{
								Text = $"➔ WINX+ (Đón): {windStoryLoad.LineLoadWxDon:0.##}kN/m",
								Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(79, 195, 247)),
								FontSize = 9.0,
								FontWeight = FontWeights.Bold
							};
							textBlock8.Measure(new Size(250.0, 50.0));
							desiredSize = textBlock8.DesiredSize;
							Canvas.SetLeft(textBlock8, num34 - desiredSize.Width - 10.0);
							desiredSize = textBlock8.DesiredSize;
							Canvas.SetTop(textBlock8, num35 - desiredSize.Height / 2.0);
							((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(textBlock8);
						}
						if ((ViewModel.ShowWindXHut || ViewModel.ShowLoadWIND) && Math.Abs(beam5.StartPoint.X - num31) < 0.05 && Math.Abs(beam5.EndPoint.X - num31) < 0.05)
						{
							TextBlock textBlock9 = new TextBlock
							{
								Text = $"➔ WINX- (Hút): {windStoryLoad.LineLoadWxHut:0.##}kN/m",
								Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(41, 182, 246)),
								FontSize = 9.0,
								FontWeight = FontWeights.Bold
							};
							textBlock9.Measure(new Size(250.0, 50.0));
							Canvas.SetLeft(textBlock9, num34 + 10.0);
							desiredSize = textBlock9.DesiredSize;
							Canvas.SetTop(textBlock9, num35 - desiredSize.Height / 2.0);
							((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(textBlock9);
						}
						if ((ViewModel.ShowWindYDon || ViewModel.ShowLoadWIND) && !(Math.Abs(beam5.StartPoint.Y - num32) >= 0.05) && Math.Abs(beam5.EndPoint.Y - num32) < 0.05)
						{
							TextBlock textBlock10 = new TextBlock
							{
								Text = $"⬆ WINY+ (Đón): {windStoryLoad.LineLoadWyDon:0.##}kN/m",
								Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 230, 118)),
								FontSize = 9.0,
								FontWeight = FontWeights.Bold
							};
							textBlock10.Measure(new Size(250.0, 50.0));
							desiredSize = textBlock10.DesiredSize;
							Canvas.SetLeft(textBlock10, num34 - desiredSize.Width / 2.0);
							Canvas.SetTop(textBlock10, num35 + 12.0);
							((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(textBlock10);
						}
						if ((ViewModel.ShowWindYHut || ViewModel.ShowLoadWIND) && Math.Abs(beam5.StartPoint.Y - num33) < 0.05 && Math.Abs(beam5.EndPoint.Y - num33) < 0.05)
						{
							TextBlock textBlock11 = new TextBlock
							{
								Text = $"⬆ WINY- (Hút): {windStoryLoad.LineLoadWyHut:0.##}kN/m",
								Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 200, 83)),
								FontSize = 9.0,
								FontWeight = FontWeights.Bold
							};
							textBlock11.Measure(new Size(250.0, 50.0));
							desiredSize = textBlock11.DesiredSize;
							Canvas.SetLeft(textBlock11, num34 - desiredSize.Width / 2.0);
							Canvas.SetTop(textBlock11, num35 - 22.0);
							((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(textBlock11);
						}
					}
				}
			}
		}
		if (ViewModel != null && ViewModel.ReferenceLines != null)
		{
			Brush brush_3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 229, byte.MaxValue));
			foreach (LineSegment3DData referenceLine in ViewModel.ReferenceLines)
			{
				Point point_11 = func(referenceLine.StartPoint);
				Point point_12 = func(referenceLine.EndPoint);
				CQim4wXdmDR((Canvas)Viewport3DCanvas, point_11, point_12, brush_3, 1.2, bool_6: true);
			}
		}
		if (ViewModel != null && ViewModel.ReferencePoints != null)
		{
			Brush yellow = Brushes.Yellow;
			foreach (NamedPoint3D referencePoint in ViewModel.ReferencePoints)
			{
				Point val19 = func(referencePoint.Point);
				System.Windows.Shapes.Ellipse element3 = new System.Windows.Shapes.Ellipse
				{
					Width = 6.0,
					Height = 6.0,
					Fill = yellow,
					Stroke = Brushes.Black,
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element3, val19.X - 3.0);
				Canvas.SetTop(element3, val19.Y - 3.0);
				((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(element3);
			}
		}
		if (ejtmolvPNV8 && zXmmox4MwRU != null)
		{
			Point val20 = R74m4agriWN(BCWmoe25ehx);
			Point screenPoint = zXmmox4MwRU.ScreenPoint;
			DrawingToolMode? drawingToolMode = ViewModel?.CurrentDrawingTool;
			if (drawingToolMode == DrawingToolMode.DrawSlab2Corner || drawingToolMode == DrawingToolMode.DrawOpening2Corner)
			{
				Brush brush_4 = ((drawingToolMode != DrawingToolMode.DrawOpening2Corner) ? Brushes.LightSkyBlue : Brushes.Orange);
				Point val21 = R74m4agriWN(new Point3DData(zXmmox4MwRU.Point3D.X, BCWmoe25ehx.Y, BCWmoe25ehx.Z));
				Point val22 = R74m4agriWN(new Point3DData(BCWmoe25ehx.X, zXmmox4MwRU.Point3D.Y, BCWmoe25ehx.Z));
				CQim4wXdmDR((Canvas)Viewport3DCanvas, val20, val21, brush_4, 1.5, bool_6: true);
				CQim4wXdmDR((Canvas)Viewport3DCanvas, val21, screenPoint, brush_4, 1.5, bool_6: true);
				CQim4wXdmDR((Canvas)Viewport3DCanvas, screenPoint, val22, brush_4, 1.5, bool_6: true);
				CQim4wXdmDR((Canvas)Viewport3DCanvas, val22, val20, brush_4, 1.5, bool_6: true);
			}
			else
			{
				CQim4wXdmDR((Canvas)Viewport3DCanvas, val20, screenPoint, Brushes.Yellow, 1.8, bool_6: true);
			}
			double num36 = zXmmox4MwRU.Point3D.X - BCWmoe25ehx.X;
			double num37 = zXmmox4MwRU.Point3D.Y - BCWmoe25ehx.Y;
			double num38 = Math.Sqrt(num36 * num36 + num37 * num37);
			if (num38 > 0.01)
			{
				double num39 = (val20.X + screenPoint.X) / 2.0;
				double num40 = (val20.Y + screenPoint.Y) / 2.0;
				TextBlock textBlock12 = new TextBlock
				{
					Text = $"L = {num38:0.###} m",
					Foreground = Brushes.Cyan,
					Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 0, 0, 0)),
					FontSize = 10.0,
					FontWeight = FontWeights.Bold,
					Padding = new Thickness(4.0, 2.0, 4.0, 2.0)
				};
				textBlock12.Measure(new Size(200.0, 50.0));
				desiredSize = textBlock12.DesiredSize;
				Canvas.SetLeft(textBlock12, num39 - desiredSize.Width / 2.0);
				desiredSize = textBlock12.DesiredSize;
				Canvas.SetTop(textBlock12, num40 - desiredSize.Height - 6.0);
				((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(textBlock12);
			}
		}
		if (j6MmoidlijC != null && j6MmoidlijC.Count > 0)
		{
			Brush brush_5 = ((ViewModel?.CurrentDrawingTool != DrawingToolMode.DrawOpeningPolygon) ? Brushes.Yellow : Brushes.Orange);
			for (int num41 = 0; num41 < j6MmoidlijC.Count - 1; num41++)
			{
				Point point_13 = R74m4agriWN(j6MmoidlijC[num41]);
				Point point_14 = R74m4agriWN(j6MmoidlijC[num41 + 1]);
				CQim4wXdmDR((Canvas)Viewport3DCanvas, point_13, point_14, brush_5, 1.8, bool_6: false);
			}
			if (zXmmox4MwRU != null)
			{
				Point point_15 = R74m4agriWN(j6MmoidlijC.Last());
				Point screenPoint2 = zXmmox4MwRU.ScreenPoint;
				CQim4wXdmDR((Canvas)Viewport3DCanvas, point_15, screenPoint2, brush_5, 1.5, bool_6: true);
			}
		}
		id1m4bIb7qw();
		if (zXmmox4MwRU != null)
		{
			xjgm44j8kv7(zXmmox4MwRU);
		}
		Cawm4Gtlv9G();
	}

	private void id1m4bIb7qw()
	{
		if (ViewModel?.Model == null || ViewModel.SelectedElements == null || ViewModel.SelectedElements.Count != 1 || !(ViewModel.SelectedElements[0] is BeamMember3D beamMember3D) || (ViewModel.IsPlanViewMode && !string.Equals(beamMember3D.StoryName, ViewModel.SelectedPlanStoryName, StringComparison.OrdinalIgnoreCase)))
		{
			return;
		}
		double x = beamMember3D.StartPoint.X;
		double y = beamMember3D.StartPoint.Y;
		double x2 = beamMember3D.EndPoint.X;
		double y2 = beamMember3D.EndPoint.Y;
		bool flag = Math.Abs(y - y2) < 0.01;
		bool flag2 = Math.Abs(x - x2) < 0.01;
		if (!flag && !flag2)
		{
			return;
		}
		StructuralModel3D model = ViewModel.Model;
		double num = (y + y2) / 2.0;
		double num2 = (x + x2) / 2.0;
		if (flag)
		{
			double? num3 = null;
			double? num4 = null;
			if (model.YGrids != null)
			{
				foreach (GridAxisData yGrid in model.YGrids)
				{
					if (yGrid.Position <= num + 0.01)
					{
						if (yGrid.Position < num - 0.01 && (!num4.HasValue || yGrid.Position > num4.Value))
						{
							num4 = yGrid.Position;
						}
					}
					else if (!num3.HasValue || yGrid.Position < num3.Value)
					{
						num3 = yGrid.Position;
					}
				}
			}
			if (model.Beams != null)
			{
				foreach (BeamMember3D beam in model.Beams)
				{
					if (beam == beamMember3D || (ViewModel.IsPlanViewMode && !string.Equals(beam.StoryName, ViewModel.SelectedPlanStoryName, StringComparison.OrdinalIgnoreCase)) || !(Math.Abs(beam.StartPoint.Y - beam.EndPoint.Y) < 0.01))
					{
						continue;
					}
					double num5 = (beam.StartPoint.Y + beam.EndPoint.Y) / 2.0;
					if (num5 <= num + 0.01)
					{
						if (num5 < num - 0.01 && (!num4.HasValue || num5 > num4.Value))
						{
							num4 = num5;
						}
					}
					else if (!num3.HasValue || num5 < num3.Value)
					{
						num3 = num5;
					}
				}
			}
			double num6 = Math.Min(x, x2);
			double num7 = Math.Max(x, x2);
			double double_ = (num6 + num7) / 2.0;
			if (num4.HasValue)
			{
				double double_2 = num - num4.Value;
				JnLm4vmrMYr(beamMember3D, num, num4.Value, double_, double_2, bool_6: false);
			}
			if (num3.HasValue)
			{
				double double_3 = num3.Value - num;
				JnLm4vmrMYr(beamMember3D, num3.Value, num, double_, double_3, bool_6: true);
			}
		}
		else
		{
			if (!flag2)
			{
				return;
			}
			double? num8 = null;
			double? num9 = null;
			if (model.XGrids != null)
			{
				foreach (GridAxisData xGrid in model.XGrids)
				{
					if (xGrid.Position >= num2 - 0.01)
					{
						if (xGrid.Position > num2 + 0.01 && (!num9.HasValue || xGrid.Position < num9.Value))
						{
							num9 = xGrid.Position;
						}
					}
					else if (!num8.HasValue || xGrid.Position > num8.Value)
					{
						num8 = xGrid.Position;
					}
				}
			}
			if (model.Beams != null)
			{
				foreach (BeamMember3D beam2 in model.Beams)
				{
					if (beam2 == beamMember3D || (ViewModel.IsPlanViewMode && !string.Equals(beam2.StoryName, ViewModel.SelectedPlanStoryName, StringComparison.OrdinalIgnoreCase)) || !(Math.Abs(beam2.StartPoint.X - beam2.EndPoint.X) < 0.01))
					{
						continue;
					}
					double num10 = (beam2.StartPoint.X + beam2.EndPoint.X) / 2.0;
					if (num10 >= num2 - 0.01)
					{
						if (num10 > num2 + 0.01 && (!num9.HasValue || num10 < num9.Value))
						{
							num9 = num10;
						}
					}
					else if (!num8.HasValue || num10 > num8.Value)
					{
						num8 = num10;
					}
				}
			}
			double num11 = Math.Min(y, y2);
			double num12 = Math.Max(y, y2);
			double double_4 = (num11 + num12) / 2.0;
			if (num8.HasValue)
			{
				double double_5 = num2 - num8.Value;
				Hxam4BCsFFk(beamMember3D, num2, num8.Value, double_4, double_5, bool_6: false);
			}
			if (num9.HasValue)
			{
				double double_6 = num9.Value - num2;
				Hxam4BCsFFk(beamMember3D, num9.Value, num2, double_4, double_6, bool_6: true);
			}
		}
	}

	private void JnLm4vmrMYr(BeamMember3D beamMember3D_0, double double_3, double double_4, double double_5, double double_6, bool bool_6)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Point val = R74m4agriWN(new Point3DData(double_5, double_3, beamMember3D_0.StartPoint.Z));
		Point val2 = R74m4agriWN(new Point3DData(double_5, double_4, beamMember3D_0.StartPoint.Z));
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = val.X,
			Y1 = val.Y,
			X2 = val2.X,
			Y2 = val2.Y,
			Stroke = Brushes.Cyan,
			StrokeThickness = 1.2,
			StrokeDashArray = new DoubleCollection { 3.0, 3.0 }
		};
		((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(element);
		System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
		{
			X1 = val.X - 4.0,
			Y1 = val.Y,
			X2 = val.X + 4.0,
			Y2 = val.Y,
			Stroke = Brushes.Cyan,
			StrokeThickness = 1.5
		};
		System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
		{
			X1 = val2.X - 4.0,
			Y1 = val2.Y,
			X2 = val2.X + 4.0,
			Y2 = val2.Y,
			Stroke = Brushes.Cyan,
			StrokeThickness = 1.5
		};
		((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(element2);
		((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(element3);
		System.Windows.Controls.TextBox lDDv47p7fWq = new System.Windows.Controls.TextBox
		{
			Text = $"{double_6:0.###}",
			Width = 54.0,
			Height = 22.0,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(18, 22, 26)),
			Foreground = Brushes.Cyan,
			BorderBrush = Brushes.Cyan,
			BorderThickness = new Thickness(1.5),
			FontSize = 11.0,
			FontWeight = FontWeights.Bold,
			HorizontalContentAlignment = HorizontalAlignment.Center,
			VerticalContentAlignment = VerticalAlignment.Center,
			ToolTip = "Nhập khoảng cách mới (m) rồi bấm ENTER để dịch chuyển dầm"
		};
		lDDv47p7fWq.KeyDown += (object sender, KeyEventArgs e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)e.Key == 6 && double.TryParse(lDDv47p7fWq.Text, out var result) && result > 0.0)
			{
				double num2 = (bool_6 ? (double_6 - result) : (result - double_6));
				beamMember3D_0.StartPoint = new Point3DData(beamMember3D_0.StartPoint.X, beamMember3D_0.StartPoint.Y + num2, beamMember3D_0.StartPoint.Z);
				beamMember3D_0.EndPoint = new Point3DData(beamMember3D_0.EndPoint.X, beamMember3D_0.EndPoint.Y + num2, beamMember3D_0.EndPoint.Z);
				mpUm4DXb1bF();
			}
		};
		double num = (val.Y + val2.Y) / 2.0;
		Canvas.SetLeft(lDDv47p7fWq, val.X - 27.0);
		Canvas.SetTop(lDDv47p7fWq, num - 11.0);
		((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(lDDv47p7fWq);
	}

	private void Hxam4BCsFFk(BeamMember3D beamMember3D_0, double double_3, double double_4, double double_5, double double_6, bool bool_6)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Point val = R74m4agriWN(new Point3DData(double_3, double_5, beamMember3D_0.StartPoint.Z));
		Point val2 = R74m4agriWN(new Point3DData(double_4, double_5, beamMember3D_0.StartPoint.Z));
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = val.X,
			Y1 = val.Y,
			X2 = val2.X,
			Y2 = val2.Y,
			Stroke = Brushes.Cyan,
			StrokeThickness = 1.2,
			StrokeDashArray = new DoubleCollection { 3.0, 3.0 }
		};
		((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(element);
		System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
		{
			X1 = val.X,
			Y1 = val.Y - 4.0,
			X2 = val.X,
			Y2 = val.Y + 4.0,
			Stroke = Brushes.Cyan,
			StrokeThickness = 1.5
		};
		System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
		{
			X1 = val2.X,
			Y1 = val2.Y - 4.0,
			X2 = val2.X,
			Y2 = val2.Y + 4.0,
			Stroke = Brushes.Cyan,
			StrokeThickness = 1.5
		};
		((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(element2);
		((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(element3);
		System.Windows.Controls.TextBox kYqv4KRoIvV = new System.Windows.Controls.TextBox
		{
			Text = $"{double_6:0.###}",
			Width = 54.0,
			Height = 22.0,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(18, 22, 26)),
			Foreground = Brushes.Cyan,
			BorderBrush = Brushes.Cyan,
			BorderThickness = new Thickness(1.5),
			FontSize = 11.0,
			FontWeight = FontWeights.Bold,
			HorizontalContentAlignment = HorizontalAlignment.Center,
			VerticalContentAlignment = VerticalAlignment.Center,
			ToolTip = "Nhập khoảng cách mới (m) rồi bấm ENTER để dịch chuyển dầm"
		};
		kYqv4KRoIvV.KeyDown += (object sender, KeyEventArgs e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)e.Key == 6 && double.TryParse(kYqv4KRoIvV.Text, out var result) && result > 0.0)
			{
				double num2 = (bool_6 ? (double_6 - result) : (result - double_6));
				beamMember3D_0.StartPoint = new Point3DData(beamMember3D_0.StartPoint.X + num2, beamMember3D_0.StartPoint.Y, beamMember3D_0.StartPoint.Z);
				beamMember3D_0.EndPoint = new Point3DData(beamMember3D_0.EndPoint.X + num2, beamMember3D_0.EndPoint.Y, beamMember3D_0.EndPoint.Z);
				mpUm4DXb1bF();
			}
		};
		double num = (val.X + val2.X) / 2.0;
		Canvas.SetLeft(kYqv4KRoIvV, num - 27.0);
		Canvas.SetTop(kYqv4KRoIvV, val.Y - 11.0);
		((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(kYqv4KRoIvV);
	}

	private void Cawm4Gtlv9G()
	{
		if (InstructionPromptText == null || ViewModel == null)
		{
			return;
		}
		DrawingToolMode currentDrawingTool = ViewModel.CurrentDrawingTool;
		string text = ((zXmmox4MwRU != null && zXmmox4MwRU.Type != SnapType.None) ? (" -> \ud83c\udfaf Hút: " + zXmmox4MwRU.Description) : "");
		switch (currentDrawingTool)
		{
		case DrawingToolMode.DrawSlabFill:
			InstructionPromptText.Text = $"[VẼ SÀN 1-CLICK] Click 1 phát vào lòng ô dầm/lưới để lót tấm sàn... [Dày: h={ViewModel.SlabThickness}mm]" + text;
			break;
		case DrawingToolMode.DrawRefLine:
			InstructionPromptText.Text = "[MỐC PHỤ] Click tạo đường mốc phụ gióng vị trí..." + text;
			break;
		case DrawingToolMode.DrawBeamShiftDim:
			InstructionPromptText.Text = "[DỊCH DẦM PHỤ] Click chọn dầm phụ cần chỉnh vị trí..." + text;
			break;
		case DrawingToolMode.DrawBeamContinuous:
			if (ejtmolvPNV8)
			{
				InstructionPromptText.Text = "[VẼ DẦM NỐI TIẾP] Click điểm TIẾP THEO (P2)... (Esc / Click trùng điểm để chốt dầm)" + text;
				break;
			}
			InstructionPromptText.Text = $"[VẼ DẦM NỐI TIẾP] Click điểm ĐẦU TIÊN (P1)... [Tiết diện: {ViewModel.BeamB}x{ViewModel.BeamH} mm]" + text;
			break;
		case DrawingToolMode.Select:
			InstructionPromptText.Text = "[CHẾ ĐỘ CHỌN] Click chọn đối tượng hoặc quét chuột trái-phải để chọn..." + text;
			break;
		case DrawingToolMode.DrawSlab2Corner:
			if (!ejtmolvPNV8)
			{
				InstructionPromptText.Text = $"[VẼ SÀN 2 GÓC] Click chọn GÓC THỨ NHẤT của ô sàn (P1)... [Dày: h={ViewModel.SlabThickness}mm]" + text;
			}
			else
			{
				InstructionPromptText.Text = "[VẼ SÀN 2 GÓC] Click chọn GÓC ĐỐI DIỆN của ô sàn (P2)..." + text;
			}
			break;
		case DrawingToolMode.DrawOpening2Corner:
			if (ejtmolvPNV8)
			{
				InstructionPromptText.Text = "[VẼ LỖ MỞ 2 GÓC] Click chọn GÓC ĐỐI DIỆN của lỗ mở (P2)..." + text;
			}
			else
			{
				InstructionPromptText.Text = "[VẼ LỖ MỞ 2 GÓC] Click chọn GÓC THỨ NHẤT của lỗ mở (P1)..." + text;
			}
			break;
		default:
			InstructionPromptText.Text = "Sẵn sàng." + text;
			break;
		case DrawingToolMode.DrawOpeningPolygon:
			if (j6MmoidlijC.Count != 0)
			{
				InstructionPromptText.Text = $"[VẼ LỖ MỞ ĐA GIÁC] Đã chọn {j6MmoidlijC.Count} điểm. Click điểm tiếp theo... (Nhấn ENTER / SPACEBAR / R-Click để CHỐT LỖ MỞ)" + text;
			}
			else
			{
				InstructionPromptText.Text = "[VẼ LỖ MỞ ĐA GIÁC] Click chọn điểm ĐẦU TIÊN (P1)..." + text;
			}
			break;
		case DrawingToolMode.DrawColumnPoint:
			InstructionPromptText.Text = $"[VẼ CỘT] Click chọn vị trí đặt Cột trên mặt bằng... [Tiết diện: {ViewModel.ColumnB}x{ViewModel.ColumnH} mm]" + text;
			break;
		case DrawingToolMode.DrawSlabPolygon:
			if (j6MmoidlijC.Count != 0)
			{
				InstructionPromptText.Text = $"[VẼ SÀN ĐA GIÁC] Đã chọn {j6MmoidlijC.Count} điểm. Click điểm tiếp theo... (Nhấn ENTER / SPACEBAR / R-Click để CHỐT SÀN)" + text;
			}
			else
			{
				InstructionPromptText.Text = $"[VẼ SÀN ĐA GIÁC] Click chọn điểm ĐẦU TIÊN (P1)... [Dày: h={ViewModel.SlabThickness}mm]" + text;
			}
			break;
		case DrawingToolMode.DrawBeamArc3Point:
			if (!ejtmolvPNV8)
			{
				InstructionPromptText.Text = $"[DẦM CONG 3P] Click điểm ĐẦU dầm cong (P1)... [Tiết diện: {ViewModel.BeamB}x{ViewModel.BeamH} mm]" + text;
			}
			else if (!sfpmo9pfCBs)
			{
				InstructionPromptText.Text = "[DẦM CONG 3P] Click điểm CUỐI dầm cong (P2)..." + text;
			}
			else
			{
				InstructionPromptText.Text = "[DẦM CONG 3P] Click điểm BỤNG UỐN CONG (P3)..." + text;
			}
			break;
		case DrawingToolMode.DrawBeamOffset:
			InstructionPromptText.Text = $"[DẦM OFFSET] Click chọn dầm cần Offset [Khoảng offset: {ViewModel.BeamOffsetDistance}m]..." + text;
			break;
		case DrawingToolMode.DrawBeam2Point:
			if (ejtmolvPNV8)
			{
				InstructionPromptText.Text = "[VẼ DẦM 2 ĐIỂM] Click điểm CUỐI dầm (P2)... (Esc để hủy)" + text;
				break;
			}
			InstructionPromptText.Text = $"[VẼ DẦM 2 ĐIỂM] Click điểm ĐẦU dầm (P1)... [Tiết diện: {ViewModel.BeamB}x{ViewModel.BeamH} mm]" + text;
			break;
		}
	}

	private string Nfdm4hAgkVf(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "";
		}
		int num = string_0.LastIndexOf('_');
		if (num > 0 && (string_0.Substring(num).Contains("Tầng") || string_0.Substring(num).Contains("Base")))
		{
			string_0 = string_0.Substring(0, num);
		}
		return string_0.Replace('_', ' ');
	}

	private void CQim4wXdmDR(Canvas canvas_0, Point point_2, Point point_3, Brush brush_0, double double_3, bool bool_6)
	{
		System.Windows.Shapes.Line line = new System.Windows.Shapes.Line
		{
			X1 = point_2.X,
			Y1 = point_2.Y,
			X2 = point_3.X,
			Y2 = point_3.Y,
			Stroke = brush_0,
			StrokeThickness = double_3
		};
		if (bool_6)
		{
			line.StrokeDashArray = new DoubleCollection { 4.0, 4.0 };
		}
		canvas_0.Children.Add(line);
	}

	private void EWTm4QarmQM(Canvas canvas_0, double double_3, double double_4, string string_0, Brush brush_0, Brush brush_1)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		double num = 12.0;
		System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
		{
			Width = 24.0,
			Height = 24.0,
			Fill = brush_0,
			Stroke = Brushes.White,
			StrokeThickness = 1.0
		};
		Canvas.SetLeft(element, double_3 - num);
		Canvas.SetTop(element, double_4 - num);
		canvas_0.Children.Add(element);
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			Foreground = brush_1,
			FontSize = 10.0,
			FontWeight = FontWeights.Bold,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		textBlock.Measure(new Size(100.0, 100.0));
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, double_3 - desiredSize.Width / 2.0);
		desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, double_4 - desiredSize.Height / 2.0);
		canvas_0.Children.Add(textBlock);
	}

	private void Y6gm46uZPKc(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		zlem4zpGtu6 = e.GetPosition((IInputElement)Viewport3DCanvas);
		bool flag = ViewModel != null && (ViewModel.IsPlanViewMode || ViewModel.IsElevationViewMode);
		if (e.MiddleButton != MouseButtonState.Pressed)
		{
			if (e.RightButton != MouseButtonState.Pressed)
			{
				if (e.LeftButton != MouseButtonState.Pressed)
				{
					return;
				}
				if (ViewModel == null || ViewModel.CurrentDrawingTool == DrawingToolMode.Select)
				{
					if (flag || Keyboard.IsKeyDown((Key)116) || Keyboard.IsKeyDown((Key)117))
					{
						FXVmoUtqQ01 = true;
						fyYmoLcyeVM = zlem4zpGtu6;
						if (YtrmoCGZfM2 == null)
						{
							YtrmoCGZfM2 = new System.Windows.Shapes.Rectangle
							{
								Stroke = Brushes.DodgerBlue,
								StrokeThickness = 1.5,
								Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, 33, 150, 243)),
								IsHitTestVisible = false
							};
						}
						if (!((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Contains(YtrmoCGZfM2))
						{
							((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(YtrmoCGZfM2);
						}
						Canvas.SetLeft(YtrmoCGZfM2, fyYmoLcyeVM.X);
						Canvas.SetTop(YtrmoCGZfM2, fyYmoLcyeVM.Y);
						YtrmoCGZfM2.Width = 0.0;
						YtrmoCGZfM2.Height = 0.0;
						YtrmoCGZfM2.Visibility = System.Windows.Visibility.Visible;
						((UIElement)Viewport3DCanvas).CaptureMouse();
					}
					else
					{
						skLmoVBDSWy = true;
						((UIElement)Viewport3DCanvas).CaptureMouse();
					}
				}
				else
				{
					AuHm4OnbnCc(zlem4zpGtu6);
				}
			}
			else if (ViewModel != null && ViewModel.CurrentDrawingTool != DrawingToolMode.Select)
			{
				OPcm4Kx4UHf();
			}
			else if (flag)
			{
				xiimongfKsT = true;
				((UIElement)Viewport3DCanvas).CaptureMouse();
			}
			else
			{
				skLmoVBDSWy = true;
				((UIElement)Viewport3DCanvas).CaptureMouse();
			}
		}
		else
		{
			xiimongfKsT = true;
			((UIElement)Viewport3DCanvas).CaptureMouse();
		}
	}

	private void XKOm4rd5iY8(object sender, MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)Viewport3DCanvas);
		if (!FXVmoUtqQ01 || YtrmoCGZfM2 == null)
		{
			if (skLmoVBDSWy || xiimongfKsT)
			{
				Vector val = position - zlem4zpGtu6;
				bool flag = ViewModel != null && (ViewModel.IsPlanViewMode || ViewModel.IsElevationViewMode);
				if (skLmoVBDSWy && !flag)
				{
					W4vm4YP2jeZ += val.X * 0.5;
					tj2m4dMeWrg += val.Y * 0.5;
					tj2m4dMeWrg = Math.Max(-85.0, Math.Min(85.0, tj2m4dMeWrg));
					mpUm4DXb1bF();
				}
				else if (xiimongfKsT || (skLmoVBDSWy & flag))
				{
					ref Point reference = ref bk9m4t3cKBg;
					reference.X += val.X;
					ref Point reference2 = ref bk9m4t3cKBg;
					reference2.Y += val.Y;
					mpUm4DXb1bF();
				}
				zlem4zpGtu6 = position;
			}
			else if (ViewModel == null || ViewModel.CurrentDrawingTool == DrawingToolMode.Select)
			{
				if (zXmmox4MwRU != null)
				{
					zXmmox4MwRU = null;
					mpUm4DXb1bF();
				}
			}
			else
			{
				zXmmox4MwRU = b8gm4E0mWGw(position);
				mpUm4DXb1bF();
			}
		}
		else
		{
			double length = Math.Min(fyYmoLcyeVM.X, position.X);
			double length2 = Math.Min(fyYmoLcyeVM.Y, position.Y);
			double width = Math.Abs(position.X - fyYmoLcyeVM.X);
			double height = Math.Abs(position.Y - fyYmoLcyeVM.Y);
			Canvas.SetLeft(YtrmoCGZfM2, length);
			Canvas.SetTop(YtrmoCGZfM2, length2);
			YtrmoCGZfM2.Width = width;
			YtrmoCGZfM2.Height = height;
			if (position.X < fyYmoLcyeVM.X)
			{
				YtrmoCGZfM2.Stroke = Brushes.MediumSpringGreen;
				YtrmoCGZfM2.StrokeDashArray = new DoubleCollection { 3.0, 3.0 };
				YtrmoCGZfM2.Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, 76, 175, 80));
			}
			else
			{
				YtrmoCGZfM2.Stroke = Brushes.DodgerBlue;
				YtrmoCGZfM2.StrokeDashArray = null;
				YtrmoCGZfM2.Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, 33, 150, 243));
			}
		}
	}

	private void lvSm4XiYfrV(object sender, MouseButtonEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)Viewport3DCanvas);
		if (!FXVmoUtqQ01)
		{
			skLmoVBDSWy = false;
			xiimongfKsT = false;
			((UIElement)Viewport3DCanvas).ReleaseMouseCapture();
			return;
		}
		FXVmoUtqQ01 = false;
		bool bool_ = fyYmoLcyeVM.X > position.X;
		if (YtrmoCGZfM2 != null)
		{
			YtrmoCGZfM2.Visibility = System.Windows.Visibility.Collapsed;
		}
		((UIElement)Viewport3DCanvas).ReleaseMouseCapture();
		double double_ = Math.Min(fyYmoLcyeVM.X, position.X);
		double double_2 = Math.Max(fyYmoLcyeVM.X, position.X);
		double double_3 = Math.Min(fyYmoLcyeVM.Y, position.Y);
		double double_4 = Math.Max(fyYmoLcyeVM.Y, position.Y);
		Vector val = position - fyYmoLcyeVM;
		if (val.Length < 6.0)
		{
			diGm40LuoT0(position);
		}
		else
		{
			wCNm42wqP1y(double_, double_3, double_2, double_4, bool_);
		}
		mpUm4DXb1bF();
	}

	private void diGm40LuoT0(Point point_2)
	{
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Invalid comparison between Unknown and I4
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.Model == null)
		{
			return;
		}
		bool flag;
		List<object> list = (((flag = (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)0 || (Keyboard.Modifiers & (ModifierKeys)4) > 0) && ViewModel.SelectedElements != null) ? new List<object>(ViewModel.SelectedElements) : new List<object>());
		Func<Point3DData, Point> kP6v4pcFJIv = (Point3DData pt) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return R74m4agriWN(pt);
		};
		object obj = null;
		foreach (ColumnMember3D column in ViewModel.Model.Columns)
		{
			if (!ViewModel.IsPlanViewMode || !(column.StoryName != ViewModel.SelectedPlanStoryName))
			{
				Point point_3 = kP6v4pcFJIv(column.BottomPoint);
				Point point_4 = kP6v4pcFJIv(column.TopPoint);
				double num = Math.Max(18.0, Math.Max(column.B, column.H) / 1000.0 * T9om4pVYmP1 / 2.0 + 8.0);
				if (!(kyNm4SANVex(point_2, point_3, point_4) > num))
				{
					obj = column;
					break;
				}
			}
		}
		if (obj == null)
		{
			foreach (BeamMember3D beam in ViewModel.Model.Beams)
			{
				if (!ViewModel.IsPlanViewMode || !(beam.StoryName != ViewModel.SelectedPlanStoryName))
				{
					Point point_5 = kP6v4pcFJIv(beam.StartPoint);
					Point point_6 = kP6v4pcFJIv(beam.EndPoint);
					double num2 = Math.Max(18.0, beam.B / 1000.0 * T9om4pVYmP1 / 2.0 + 8.0);
					if (!(kyNm4SANVex(point_2, point_5, point_6) > num2))
					{
						obj = beam;
						break;
					}
				}
			}
		}
		if (obj == null && ViewModel.Model.Walls != null)
		{
			foreach (WallPanel3D wall in ViewModel.Model.Walls)
			{
				if ((!ViewModel.IsPlanViewMode || !(wall.StoryName != ViewModel.SelectedPlanStoryName)) && wall.CornerPoints != null && wall.CornerPoints.Count >= 3)
				{
					List<Point> list_ = wall.CornerPoints.Select((Point3DData pt) =>
					{
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						return kP6v4pcFJIv(pt);
					}).ToList();
					if (OeCm4yBtlFJ(point_2, list_))
					{
						obj = wall;
						break;
					}
				}
			}
		}
		if (obj == null && ViewModel.Model.Slabs != null)
		{
			foreach (SlabPanel3D slab in ViewModel.Model.Slabs)
			{
				if ((!ViewModel.IsPlanViewMode || !(slab.StoryName != ViewModel.SelectedPlanStoryName)) && slab.BoundaryPoints != null && slab.BoundaryPoints.Count >= 3)
				{
					List<Point> list_2 = slab.BoundaryPoints.Select((Point3DData pt) =>
					{
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						return kP6v4pcFJIv(pt);
					}).ToList();
					if (OeCm4yBtlFJ(point_2, list_2))
					{
						obj = slab;
						break;
					}
				}
			}
		}
		if (obj == null && ViewModel.Model.Openings != null && ViewModel.ShowOpenings)
		{
			foreach (OpeningPanel3D opening in ViewModel.Model.Openings)
			{
				if ((!ViewModel.IsPlanViewMode || !(opening.StoryName != ViewModel.SelectedPlanStoryName)) && opening.BoundaryPoints != null && opening.BoundaryPoints.Count >= 3)
				{
					List<Point> list_3 = opening.BoundaryPoints.Select((Point3DData pt) =>
					{
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						return kP6v4pcFJIv(pt);
					}).ToList();
					if (OeCm4yBtlFJ(point_2, list_3))
					{
						obj = opening;
						break;
					}
				}
			}
		}
		if (obj == null && ViewModel.Model.RefLines != null)
		{
			foreach (ReferenceLine3D refLine in ViewModel.Model.RefLines)
			{
				Point point_7 = kP6v4pcFJIv(refLine.StartPoint);
				Point point_8 = kP6v4pcFJIv(refLine.EndPoint);
				if (!(kyNm4SANVex(point_2, point_7, point_8) > 14.0))
				{
					obj = refLine;
					break;
				}
			}
		}
		if (obj == null)
		{
			if (!flag)
			{
				list.Clear();
			}
		}
		else if (flag && list.Contains(obj))
		{
			list.Remove(obj);
		}
		else if (!list.Contains(obj))
		{
			list.Add(obj);
		}
		ViewModel.SelectedElements = list;
		if (QuickPopupPanel != null)
		{
			((UIElement)QuickPopupPanel).Visibility = ((list.Count <= 0) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
	}

	private void wCNm42wqP1y(double double_3, double double_4, double double_5, double double_6, bool bool_6)
	{
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Invalid comparison between Unknown and I4
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.Model == null)
		{
			return;
		}
		List<object> list = ((((Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)0 || (Keyboard.Modifiers & (ModifierKeys)4) > 0) && ViewModel.SelectedElements != null) ? new List<object>(ViewModel.SelectedElements) : new List<object>());
		Func<Point3DData, Point> t3gvo3ItFXV = (Point3DData pt) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return R74m4agriWN(pt);
		};
		Func<string, bool> lXmvomtdHPk = (string elemStory) => string.IsNullOrEmpty(elemStory) || string.IsNullOrEmpty(ViewModel.SelectedPlanStoryName) || string.Equals(elemStory.Trim(), ViewModel.SelectedPlanStoryName.Trim(), StringComparison.OrdinalIgnoreCase);
		Func<ColumnMember3D, bool> func = (ColumnMember3D col) =>
		{
			if (col == null)
			{
				return false;
			}
			if (ViewModel.IsPlanViewMode)
			{
				if (lXmvomtdHPk(col.StoryName))
				{
					return true;
				}
				StoryLevelData storyLevelData = ViewModel.Model.Stories?.FirstOrDefault((StoryLevelData s) => string.Equals(s.Name?.Trim(), ViewModel.SelectedPlanStoryName?.Trim(), StringComparison.OrdinalIgnoreCase));
				if (storyLevelData != null)
				{
					double elevation = storyLevelData.Elevation;
					double num3 = Math.Min(col.BottomPoint.Z, col.TopPoint.Z) - 0.15;
					double num4 = Math.Max(col.BottomPoint.Z, col.TopPoint.Z) + 0.15;
					if (!(elevation < num3) && elevation <= num4)
					{
						return true;
					}
				}
				return false;
			}
			return true;
		};
		Func<Point, bool> OqBvoZnqRJA = (Point p) => !(p.X < double_3) && p.X <= double_5 && p.Y >= double_4 && p.Y <= double_6;
		if (ViewModel.Model.Beams != null)
		{
			foreach (BeamMember3D beam in ViewModel.Model.Beams)
			{
				if (ViewModel.IsPlanViewMode && !lXmvomtdHPk(beam.StoryName))
				{
					continue;
				}
				Point val = t3gvo3ItFXV(beam.StartPoint);
				Point val2 = t3gvo3ItFXV(beam.EndPoint);
				bool flag = OqBvoZnqRJA(val);
				bool flag2 = OqBvoZnqRJA(val2);
				if (bool_6)
				{
					if (((flag | flag2) || rRAm4fq185h(val, val2, double_3, double_4, double_5, double_6)) && !list.Contains(beam))
					{
						list.Add(beam);
					}
				}
				else if ((flag & flag2) && !list.Contains(beam))
				{
					list.Add(beam);
				}
			}
		}
		if (ViewModel.Model.Columns != null)
		{
			foreach (ColumnMember3D column in ViewModel.Model.Columns)
			{
				if (!ViewModel.IsPlanViewMode || func(column))
				{
					Point arg = t3gvo3ItFXV(column.BottomPoint);
					if (OqBvoZnqRJA(arg) && !list.Contains(column))
					{
						list.Add(column);
					}
				}
			}
		}
		if (ViewModel.Model.Slabs != null)
		{
			foreach (SlabPanel3D slab in ViewModel.Model.Slabs)
			{
				if ((ViewModel.IsPlanViewMode && !lXmvomtdHPk(slab.StoryName)) || slab.BoundaryPoints == null || slab.BoundaryPoints.Count == 0)
				{
					continue;
				}
				List<Point> list2 = slab.BoundaryPoints.Select((Point3DData pt) =>
				{
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					return t3gvo3ItFXV(pt);
				}).ToList();
				if (!bool_6)
				{
					if (list2.All((Point p) =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						return OqBvoZnqRJA(p);
					}) && !list.Contains(slab))
					{
						list.Add(slab);
					}
					continue;
				}
				bool flag3 = list2.Any((Point p) =>
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					return OqBvoZnqRJA(p);
				});
				bool flag4 = false;
				if (!flag3)
				{
					for (int num = 0; num < list2.Count; num++)
					{
						Point point_ = list2[(num + 1) % list2.Count];
						if (rRAm4fq185h(list2[num], point_, double_3, double_4, double_5, double_6))
						{
							flag4 = true;
							break;
						}
					}
				}
				if ((flag3 | flag4) && !list.Contains(slab))
				{
					list.Add(slab);
				}
			}
		}
		if (ViewModel.Model.Openings != null && ViewModel.ShowOpenings)
		{
			foreach (OpeningPanel3D opening in ViewModel.Model.Openings)
			{
				if ((ViewModel.IsPlanViewMode && !lXmvomtdHPk(opening.StoryName)) || opening.BoundaryPoints == null || opening.BoundaryPoints.Count == 0)
				{
					continue;
				}
				List<Point> list3 = opening.BoundaryPoints.Select((Point3DData pt) =>
				{
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					return t3gvo3ItFXV(pt);
				}).ToList();
				if (bool_6)
				{
					bool flag5 = list3.Any((Point p) =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						return OqBvoZnqRJA(p);
					});
					bool flag6 = false;
					if (!flag5)
					{
						for (int num2 = 0; num2 < list3.Count; num2++)
						{
							Point point_2 = list3[(num2 + 1) % list3.Count];
							if (rRAm4fq185h(list3[num2], point_2, double_3, double_4, double_5, double_6))
							{
								flag6 = true;
								break;
							}
						}
					}
					if ((flag5 | flag6) && !list.Contains(opening))
					{
						list.Add(opening);
					}
				}
				else if (list3.All((Point p) =>
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					return OqBvoZnqRJA(p);
				}) && !list.Contains(opening))
				{
					list.Add(opening);
				}
			}
		}
		if (ViewModel.Model.RefLines != null)
		{
			foreach (ReferenceLine3D refLine in ViewModel.Model.RefLines)
			{
				Point val3 = t3gvo3ItFXV(refLine.StartPoint);
				Point val4 = t3gvo3ItFXV(refLine.EndPoint);
				bool flag7 = OqBvoZnqRJA(val3);
				bool flag8 = OqBvoZnqRJA(val4);
				if (!bool_6)
				{
					if ((flag7 & flag8) && !list.Contains(refLine))
					{
						list.Add(refLine);
					}
				}
				else if (((flag7 | flag8) || rRAm4fq185h(val3, val4, double_3, double_4, double_5, double_6)) && !list.Contains(refLine))
				{
					list.Add(refLine);
				}
			}
		}
		ViewModel.SelectedElements = list;
		if (QuickPopupPanel != null)
		{
			((UIElement)QuickPopupPanel).Visibility = ((list.Count <= 0) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
	}

	private bool rRAm4fq185h(Point point_2, Point point_3, double double_3, double double_4, double double_5, double double_6)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (point_2.X >= double_3 || !(point_3.X < double_3))
		{
			if (point_2.X <= double_5 || !(point_3.X > double_5))
			{
				if (point_2.Y >= double_4 || !(point_3.Y < double_4))
				{
					if (point_2.Y <= double_6 || !(point_3.Y > double_6))
					{
						if (point_2.X < double_3 || !(point_2.X <= double_5) || !(point_2.Y >= double_4) || !(point_2.Y <= double_6))
						{
							if (point_3.X < double_3 || !(point_3.X <= double_5) || !(point_3.Y >= double_4) || !(point_3.Y <= double_6))
							{
								Point val = new Point(double_3, double_4);
								Point val2 = new Point(double_5, double_4);
								Point val3 = new Point(double_5, double_6);
								Point val4 = new Point(double_3, double_6);
								if (Rrrm4ISlSCR(point_2, point_3, val, val2) || Rrrm4ISlSCR(point_2, point_3, val2, val3) || Rrrm4ISlSCR(point_2, point_3, val3, val4))
								{
									return true;
								}
								return Rrrm4ISlSCR(point_2, point_3, val4, val);
							}
							return true;
						}
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private bool Rrrm4ISlSCR(Point point_2, Point point_3, Point point_4, Point point_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (pWEm4FUZhXh(point_2, point_3, point_4) * pWEm4FUZhXh(point_2, point_3, point_5) > 0.0)
		{
			return false;
		}
		return pWEm4FUZhXh(point_4, point_5, point_2) * pWEm4FUZhXh(point_4, point_5, point_3) <= 0.0;
	}

	private bool OeCm4yBtlFJ(Point point_2, List<Point> list_1)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (list_1 == null || list_1.Count < 3)
		{
			return false;
		}
		int num = 0;
		int index = list_1.Count - 1;
		while (num < list_1.Count)
		{
			Point val = list_1[num];
			bool flag2 = val.Y > point_2.Y;
			val = list_1[index];
			if (flag2 != val.Y > point_2.Y)
			{
				double x = point_2.X;
				val = list_1[index];
				double x2 = val.X;
				val = list_1[num];
				double num2 = x2 - val.X;
				double y = point_2.Y;
				val = list_1[num];
				double num3 = num2 * (y - val.Y);
				val = list_1[index];
				double y2 = val.Y;
				val = list_1[num];
				double num4 = num3 / (y2 - val.Y);
				val = list_1[num];
				if (x < num4 + val.X)
				{
					flag = !flag;
				}
			}
			index = num++;
		}
		return flag;
	}

	private double kyNm4SANVex(Point point_2, Point point_3, Point point_4)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		double num = (point_4.X - point_3.X) * (point_4.X - point_3.X) + (point_4.Y - point_3.Y) * (point_4.Y - point_3.Y);
		Vector val3;
		if (num != 0.0)
		{
			double val = ((point_2.X - point_3.X) * (point_4.X - point_3.X) + (point_2.Y - point_3.Y) * (point_4.Y - point_3.Y)) / num;
			val = Math.Max(0.0, Math.Min(1.0, val));
			Point val2 = new Point(point_3.X + val * (point_4.X - point_3.X), point_3.Y + val * (point_4.Y - point_3.Y));
			val3 = point_2 - val2;
			return val3.Length;
		}
		val3 = point_2 - point_3;
		return val3.Length;
	}

	private void nXWm4Wl9crN(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.IsOpen = true;
		}
	}

	private void OV2m48V7x6x(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.IsOpen = true;
		}
	}

	private void Ovsm45LPfac(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.IsOpen = true;
		}
	}

	private void YApm4u8eTGM(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.IsOpen = true;
		}
	}

	private void dsAm413BRpB(object sender, MouseWheelEventArgs e)
	{
		double num = ((e.Delta <= 0) ? 0.85 : 1.15);
		T9om4pVYmP1 *= num;
		T9om4pVYmP1 = Math.Max(2.0, Math.Min(200.0, T9om4pVYmP1));
		mpUm4DXb1bF();
	}

	private void aeQm475P2FD(Canvas canvas_0, double double_3, double double_4, double double_5, string string_0, Brush brush_0)
	{
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Min(double_3, double_4);
		double num2 = Math.Max(double_3, double_4);
		if (num2 - num >= 2.0)
		{
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = num,
				Y1 = double_5,
				X2 = num2,
				Y2 = double_5,
				Stroke = brush_0,
				StrokeThickness = 1.0
			};
			canvas_0.Children.Add(element);
			System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
			{
				X1 = num - 3.0,
				Y1 = double_5 + 3.0,
				X2 = num + 3.0,
				Y2 = double_5 - 3.0,
				Stroke = brush_0,
				StrokeThickness = 1.2
			};
			System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
			{
				X1 = num2 - 3.0,
				Y1 = double_5 + 3.0,
				X2 = num2 + 3.0,
				Y2 = double_5 - 3.0,
				Stroke = brush_0,
				StrokeThickness = 1.2
			};
			canvas_0.Children.Add(element2);
			canvas_0.Children.Add(element3);
			TextBlock textBlock = new TextBlock
			{
				Text = string_0,
				Foreground = brush_0,
				FontSize = 9.0,
				FontWeight = FontWeights.SemiBold
			};
			textBlock.Measure(new Size(200.0, 50.0));
			double num3 = (num + num2) / 2.0;
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, num3 - desiredSize.Width / 2.0);
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, double_5 - desiredSize.Height - 1.0);
			canvas_0.Children.Add(textBlock);
		}
	}

	private void AuHm4OnbnCc(Point point_2)
	{
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_0807: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		ncGTC5v4cmuR8pyoW44l ncGTC5v4cmuR8pyoW44l2 = null;
		if (zXmmox4MwRU != null && zXmmox4MwRU.Type != SnapType.None)
		{
			Vector val = point_2 - zXmmox4MwRU.ScreenPoint;
			if (val.Length <= 35.0)
			{
				ncGTC5v4cmuR8pyoW44l2 = zXmmox4MwRU;
			}
		}
		if (ncGTC5v4cmuR8pyoW44l2 == null)
		{
			ncGTC5v4cmuR8pyoW44l2 = b8gm4E0mWGw(point_2);
		}
		if (ncGTC5v4cmuR8pyoW44l2 == null)
		{
			return;
		}
		DrawingToolMode currentDrawingTool = ViewModel.CurrentDrawingTool;
		if (currentDrawingTool != DrawingToolMode.DrawBeam2Point)
		{
			if (currentDrawingTool != DrawingToolMode.DrawBeamContinuous)
			{
				if (currentDrawingTool != DrawingToolMode.DrawBeamArc3Point)
				{
					if (currentDrawingTool != DrawingToolMode.DrawBeamOffset)
					{
						if (currentDrawingTool != DrawingToolMode.DrawBeamShiftDim)
						{
							if (currentDrawingTool != DrawingToolMode.DrawSlab2Corner)
							{
								if (currentDrawingTool != DrawingToolMode.DrawSlabFill)
								{
									if (currentDrawingTool != DrawingToolMode.DrawSlabPolygon)
									{
										if (currentDrawingTool != DrawingToolMode.DrawOpening2Corner)
										{
											if (currentDrawingTool != DrawingToolMode.DrawOpeningPolygon)
											{
												if (currentDrawingTool != DrawingToolMode.DrawColumnPoint)
												{
													if (currentDrawingTool != DrawingToolMode.DrawRefLine)
													{
														if (currentDrawingTool == DrawingToolMode.DrawRefPoint)
														{
															ViewModel.ReferencePoints.Add(new NamedPoint3D
															{
																Point = ncGTC5v4cmuR8pyoW44l2.Point3D,
																Name = $"P{ViewModel.ReferencePoints.Count + 1}"
															});
															mpUm4DXb1bF();
														}
													}
													else if (ejtmolvPNV8)
													{
														ViewModel.ReferenceLines.Add(new LineSegment3DData
														{
															StartPoint = BCWmoe25ehx,
															EndPoint = ncGTC5v4cmuR8pyoW44l2.Point3D
														});
														ejtmolvPNV8 = false;
														mpUm4DXb1bF();
													}
													else
													{
														BCWmoe25ehx = ncGTC5v4cmuR8pyoW44l2.Point3D;
														ejtmolvPNV8 = true;
													}
												}
												else
												{
													ViewModel.XKemgqSPtok(ncGTC5v4cmuR8pyoW44l2.Point3D, 0.0, 0.0, 0.0);
												}
											}
											else
											{
												j6MmoidlijC.Add(ncGTC5v4cmuR8pyoW44l2.Point3D);
											}
										}
										else if (ejtmolvPNV8)
										{
											double x = BCWmoe25ehx.X;
											double y = BCWmoe25ehx.Y;
											double x2 = ncGTC5v4cmuR8pyoW44l2.Point3D.X;
											double y2 = ncGTC5v4cmuR8pyoW44l2.Point3D.Y;
											List<Point3DData> list_ = new List<Point3DData>
											{
												new Point3DData(Math.Min(x, x2), Math.Min(y, y2), 0.0),
												new Point3DData(Math.Max(x, x2), Math.Min(y, y2), 0.0),
												new Point3DData(Math.Max(x, x2), Math.Max(y, y2), 0.0),
												new Point3DData(Math.Min(x, x2), Math.Max(y, y2), 0.0)
											};
											ViewModel.SFVmgOg0TLk(list_);
											ejtmolvPNV8 = false;
										}
										else
										{
											BCWmoe25ehx = ncGTC5v4cmuR8pyoW44l2.Point3D;
											ejtmolvPNV8 = true;
										}
									}
									else
									{
										j6MmoidlijC.Add(ncGTC5v4cmuR8pyoW44l2.Point3D);
									}
								}
								else
								{
									List<Point3DData> list = QxMm4qKu4cw(ncGTC5v4cmuR8pyoW44l2.Point3D);
									if (list != null && list.Count >= 3)
									{
										ViewModel.l1Emg77xcI5(list, 0.0);
									}
								}
							}
							else if (ejtmolvPNV8)
							{
								double x3 = BCWmoe25ehx.X;
								double y3 = BCWmoe25ehx.Y;
								double x4 = ncGTC5v4cmuR8pyoW44l2.Point3D.X;
								double y4 = ncGTC5v4cmuR8pyoW44l2.Point3D.Y;
								List<Point3DData> list_2 = new List<Point3DData>
								{
									new Point3DData(Math.Min(x3, x4), Math.Min(y3, y4), 0.0),
									new Point3DData(Math.Max(x3, x4), Math.Min(y3, y4), 0.0),
									new Point3DData(Math.Max(x3, x4), Math.Max(y3, y4), 0.0),
									new Point3DData(Math.Min(x3, x4), Math.Max(y3, y4), 0.0)
								};
								ViewModel.l1Emg77xcI5(list_2, 0.0);
								ejtmolvPNV8 = false;
							}
							else
							{
								BCWmoe25ehx = ncGTC5v4cmuR8pyoW44l2.Point3D;
								ejtmolvPNV8 = true;
							}
						}
						else
						{
							double num = 24.0;
							BeamMember3D beamMember3D = null;
							foreach (BeamMember3D beam in ViewModel.Model.Beams)
							{
								if (!ViewModel.IsPlanViewMode || string.Equals(beam.StoryName, ViewModel.SelectedPlanStoryName, StringComparison.OrdinalIgnoreCase))
								{
									Point point_3 = R74m4agriWN(beam.StartPoint);
									Point point_4 = R74m4agriWN(beam.EndPoint);
									if (!(kyNm4SANVex(point_2, point_3, point_4) > num))
									{
										beamMember3D = beam;
										break;
									}
								}
							}
							if (beamMember3D != null)
							{
								ViewModel.SelectedElements = new List<object> { beamMember3D };
								if (QuickPopupPanel != null)
								{
									((UIElement)QuickPopupPanel).Visibility = System.Windows.Visibility.Visible;
								}
							}
						}
					}
					else
					{
						double num2 = ((ViewModel.BeamOffsetDistance <= 0.0) ? 1.0 : ViewModel.BeamOffsetDistance);
						double num3 = 24.0;
						BeamMember3D beamMember3D2 = null;
						foreach (BeamMember3D beam2 in ViewModel.Model.Beams)
						{
							if (!ViewModel.IsPlanViewMode || string.Equals(beam2.StoryName, ViewModel.SelectedPlanStoryName, StringComparison.OrdinalIgnoreCase))
							{
								Point point_5 = R74m4agriWN(beam2.StartPoint);
								Point point_6 = R74m4agriWN(beam2.EndPoint);
								if (!(kyNm4SANVex(point_2, point_5, point_6) > num3))
								{
									beamMember3D2 = beam2;
									break;
								}
							}
						}
						if (beamMember3D2 != null)
						{
							double num4 = beamMember3D2.EndPoint.X - beamMember3D2.StartPoint.X;
							double num5 = beamMember3D2.EndPoint.Y - beamMember3D2.StartPoint.Y;
							double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
							if (num6 > 0.001)
							{
								double num7 = (0.0 - num5) / num6;
								double num8 = num4 / num6;
								double num9 = (beamMember3D2.StartPoint.X + beamMember3D2.EndPoint.X) / 2.0;
								double num10 = (beamMember3D2.StartPoint.Y + beamMember3D2.EndPoint.Y) / 2.0;
								if (!((ncGTC5v4cmuR8pyoW44l2.Point3D.X - num9) * num7 + (ncGTC5v4cmuR8pyoW44l2.Point3D.Y - num10) * num8 >= 0.0))
								{
									num7 = 0.0 - num7;
									num8 = 0.0 - num8;
								}
								Point3DData p = new Point3DData(beamMember3D2.StartPoint.X + num7 * num2, beamMember3D2.StartPoint.Y + num8 * num2, beamMember3D2.StartPoint.Z);
								Point3DData p2 = new Point3DData(beamMember3D2.EndPoint.X + num7 * num2, beamMember3D2.EndPoint.Y + num8 * num2, beamMember3D2.EndPoint.Z);
								ViewModel.AddBeam(p, p2, beamMember3D2.B, beamMember3D2.H);
							}
						}
					}
				}
				else if (!ejtmolvPNV8)
				{
					BCWmoe25ehx = ncGTC5v4cmuR8pyoW44l2.Point3D;
					ejtmolvPNV8 = true;
					sfpmo9pfCBs = false;
				}
				else if (!sfpmo9pfCBs)
				{
					RnOmoMID48R = ncGTC5v4cmuR8pyoW44l2.Point3D;
					sfpmo9pfCBs = true;
				}
				else
				{
					ViewModel.KSWmg10K3Mj(BCWmoe25ehx, RnOmoMID48R, ncGTC5v4cmuR8pyoW44l2.Point3D, 0.0, 0.0);
					ejtmolvPNV8 = false;
					sfpmo9pfCBs = false;
				}
			}
			else if (ejtmolvPNV8)
			{
				if (!(Math.Sqrt(Math.Pow(ncGTC5v4cmuR8pyoW44l2.Point3D.X - BCWmoe25ehx.X, 2.0) + Math.Pow(ncGTC5v4cmuR8pyoW44l2.Point3D.Y - BCWmoe25ehx.Y, 2.0)) <= 0.05))
				{
					ViewModel.AddBeam(BCWmoe25ehx, ncGTC5v4cmuR8pyoW44l2.Point3D, 0.0, 0.0);
					BCWmoe25ehx = ncGTC5v4cmuR8pyoW44l2.Point3D;
					ejtmolvPNV8 = true;
				}
				else
				{
					ejtmolvPNV8 = false;
				}
			}
			else
			{
				BCWmoe25ehx = ncGTC5v4cmuR8pyoW44l2.Point3D;
				ejtmolvPNV8 = true;
			}
		}
		else if (ejtmolvPNV8)
		{
			if (!(Math.Sqrt(Math.Pow(ncGTC5v4cmuR8pyoW44l2.Point3D.X - BCWmoe25ehx.X, 2.0) + Math.Pow(ncGTC5v4cmuR8pyoW44l2.Point3D.Y - BCWmoe25ehx.Y, 2.0)) <= 0.05))
			{
				ViewModel.AddBeam(BCWmoe25ehx, ncGTC5v4cmuR8pyoW44l2.Point3D, 0.0, 0.0);
			}
			ejtmolvPNV8 = false;
		}
		else
		{
			BCWmoe25ehx = ncGTC5v4cmuR8pyoW44l2.Point3D;
			ejtmolvPNV8 = true;
		}
		mpUm4DXb1bF();
	}

	private List<Point3DData> QxMm4qKu4cw(Point3DData point3DData_2)
	{
		if (ViewModel?.Model != null)
		{
			double lCwvo6igYE6 = point3DData_2.X;
			double jK5vorZMXS0 = point3DData_2.Y;
			HashSet<double> hashSet = new HashSet<double>();
			HashSet<double> hashSet2 = new HashSet<double>();
			if (ViewModel.Model.XGrids != null)
			{
				foreach (GridAxisData xGrid in ViewModel.Model.XGrids)
				{
					hashSet.Add(Math.Round(xGrid.Position, 3));
				}
			}
			if (ViewModel.Model.YGrids != null)
			{
				foreach (GridAxisData yGrid in ViewModel.Model.YGrids)
				{
					hashSet2.Add(Math.Round(yGrid.Position, 3));
				}
			}
			if (ViewModel.Model.Beams != null)
			{
				foreach (BeamMember3D beam in ViewModel.Model.Beams)
				{
					if (!ViewModel.IsPlanViewMode || string.Equals(beam.StoryName, ViewModel.SelectedPlanStoryName, StringComparison.OrdinalIgnoreCase))
					{
						hashSet.Add(Math.Round(beam.StartPoint.X, 3));
						hashSet.Add(Math.Round(beam.EndPoint.X, 3));
						hashSet2.Add(Math.Round(beam.StartPoint.Y, 3));
						hashSet2.Add(Math.Round(beam.EndPoint.Y, 3));
					}
				}
			}
			List<double> source = hashSet.OrderBy((double x) => x).ToList();
			List<double> source2 = hashSet2.OrderBy((double y) => y).ToList();
			double? num = source.LastOrDefault((double x) => x < lCwvo6igYE6 - 0.01);
			double? num2 = source.FirstOrDefault((double x) => x > lCwvo6igYE6 + 0.01);
			double? num3 = source2.LastOrDefault((double y) => y < jK5vorZMXS0 - 0.01);
			double? num4 = source2.FirstOrDefault((double y) => y > jK5vorZMXS0 + 0.01);
			if (!num.HasValue || !num2.HasValue || !num3.HasValue || !num4.HasValue)
			{
				return null;
			}
			return new List<Point3DData>
			{
				new Point3DData(num.Value, num3.Value, point3DData_2.Z),
				new Point3DData(num2.Value, num3.Value, point3DData_2.Z),
				new Point3DData(num2.Value, num4.Value, point3DData_2.Z),
				new Point3DData(num.Value, num4.Value, point3DData_2.Z)
			};
		}
		return null;
	}

	private void yaJm4gJTZfq(Canvas canvas_0, double double_3, double double_4, double double_5, string string_0, Brush brush_0)
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Min(double_3, double_4);
		double num2 = Math.Max(double_3, double_4);
		if (num2 - num >= 2.0)
		{
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = double_5,
				Y1 = num,
				X2 = double_5,
				Y2 = num2,
				Stroke = brush_0,
				StrokeThickness = 1.0
			};
			canvas_0.Children.Add(element);
			new System.Windows.Shapes.Line
			{
				X1 = double_5 - 3.0,
				Y1 = num + 3.0,
				X2 = double_5 + 3.0,
				Y2 = num - 3.0,
				Stroke = brush_0,
				StrokeThickness = 1.2
			};
			new System.Windows.Shapes.Line
			{
				X1 = double_5 - 3.0,
				Y1 = num2 + 3.0,
				X2 = double_5 + 3.0,
				Y2 = num2 - 3.0,
				Stroke = brush_0,
				StrokeThickness = 1.2
			};
			TextBlock textBlock = new TextBlock
			{
				Text = string_0,
				Foreground = brush_0,
				FontSize = 9.0,
				FontWeight = FontWeights.SemiBold,
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = new RotateTransform(-90.0)
			};
			textBlock.Measure(new Size(200.0, 50.0));
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, double_5 - desiredSize.Width / 2.0 - 6.0);
			double num3 = (num + num2) / 2.0;
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, num3 - desiredSize.Height / 2.0);
			canvas_0.Children.Add(textBlock);
		}
	}

	private Point R74m4agriWN(Point3DData point3DData_2)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		double num = ((FrameworkElement)Viewport3DCanvas).ActualWidth / 2.0 + bk9m4t3cKBg.X;
		double num2 = ((FrameworkElement)Viewport3DCanvas).ActualHeight / 2.0 + bk9m4t3cKBg.Y;
		if (ViewModel == null || !ViewModel.IsPlanViewMode)
		{
			double num3 = W4vm4YP2jeZ * Math.PI / 180.0;
			double num4 = tj2m4dMeWrg * Math.PI / 180.0;
			double num5 = point3DData_2.X * Math.Cos(num3) - point3DData_2.Y * Math.Sin(num3);
			double num6 = point3DData_2.X * Math.Sin(num3) + point3DData_2.Y * Math.Cos(num3);
			double z = point3DData_2.Z;
			double num7 = num5;
			Math.Cos(num4);
			Math.Sin(num4);
			double num8 = num6 * Math.Sin(num4) + z * Math.Cos(num4);
			return new Point(num + num7 * T9om4pVYmP1, num2 - num8 * T9om4pVYmP1);
		}
		return new Point(num + point3DData_2.X * T9om4pVYmP1, num2 - point3DData_2.Y * T9om4pVYmP1);
	}

	private void OPcm4Kx4UHf()
	{
		if (j6MmoidlijC == null || j6MmoidlijC.Count < 3)
		{
			if (ejtmolvPNV8)
			{
				ejtmolvPNV8 = false;
				sfpmo9pfCBs = false;
				if (j6MmoidlijC != null)
				{
					j6MmoidlijC.Clear();
				}
			}
			else
			{
				if (ViewModel != null)
				{
					ViewModel.CurrentDrawingTool = DrawingToolMode.Select;
				}
				ejtmolvPNV8 = false;
				sfpmo9pfCBs = false;
				if (j6MmoidlijC != null)
				{
					j6MmoidlijC.Clear();
				}
			}
		}
		else
		{
			ModelEtabsViewModel viewModel = ViewModel;
			if (viewModel == null || viewModel.CurrentDrawingTool != DrawingToolMode.DrawOpeningPolygon)
			{
				ViewModel?.l1Emg77xcI5(j6MmoidlijC.ToList(), 0.0);
			}
			else
			{
				ViewModel?.SFVmgOg0TLk(j6MmoidlijC.ToList());
			}
			j6MmoidlijC.Clear();
		}
		mpUm4DXb1bF();
	}

	private ncGTC5v4cmuR8pyoW44l b8gm4E0mWGw(Point point_2)
	{
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_13bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_092d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_0935: Unknown result type (might be due to invalid IL or missing references)
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1496: Unknown result type (might be due to invalid IL or missing references)
		//IL_149b: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c45: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1245: Unknown result type (might be due to invalid IL or missing references)
		//IL_124a: Unknown result type (might be due to invalid IL or missing references)
		//IL_124c: Unknown result type (might be due to invalid IL or missing references)
		//IL_124d: Unknown result type (might be due to invalid IL or missing references)
		//IL_124f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_127d: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null || ViewModel.Model == null)
		{
			return null;
		}
		double num = ((FrameworkElement)Viewport3DCanvas).ActualWidth / 2.0 + bk9m4t3cKBg.X;
		double num2 = ((FrameworkElement)Viewport3DCanvas).ActualHeight / 2.0 + bk9m4t3cKBg.Y;
		double num3 = (point_2.X - num) / T9om4pVYmP1;
		double num4 = (num2 - point_2.Y) / T9om4pVYmP1;
		double z = 0.0;
		if (ViewModel.IsPlanViewMode && !string.IsNullOrEmpty(ViewModel.SelectedPlanStoryName))
		{
			StoryLevelData storyLevelData = ViewModel.Model.Stories.FirstOrDefault((StoryLevelData s) => string.Equals(s.Name, ViewModel.SelectedPlanStoryName, StringComparison.OrdinalIgnoreCase));
			if (storyLevelData != null)
			{
				z = storyLevelData.Elevation;
			}
		}
		Func<string, bool> cB4voSrlstQ = (string elemStory) => string.IsNullOrEmpty(elemStory) || string.IsNullOrEmpty(ViewModel.SelectedPlanStoryName) || string.Equals(elemStory.Trim(), ViewModel.SelectedPlanStoryName.Trim(), StringComparison.OrdinalIgnoreCase);
		Func<ColumnMember3D, bool> func = (ColumnMember3D col) =>
		{
			if (col == null)
			{
				return false;
			}
			if (!ViewModel.IsPlanViewMode)
			{
				return true;
			}
			if (!cB4voSrlstQ(col.StoryName))
			{
				StoryLevelData storyLevelData2 = ViewModel.Model.Stories?.FirstOrDefault((StoryLevelData s) => string.Equals(s.Name?.Trim(), ViewModel.SelectedPlanStoryName?.Trim(), StringComparison.OrdinalIgnoreCase));
				if (storyLevelData2 != null)
				{
					double elevation = storyLevelData2.Elevation;
					double num38 = Math.Min(col.BottomPoint.Z, col.TopPoint.Z) - 0.15;
					double num39 = Math.Max(col.BottomPoint.Z, col.TopPoint.Z) + 0.15;
					if (!(elevation < num38) && elevation <= num39)
					{
						return true;
					}
				}
				return false;
			}
			return true;
		};
		double num5 = 26.0;
		Vector val2;
		if ((ViewModel.EnableSnapGrid || ViewModel.EnableSnapIntersection) && ViewModel.Model.XGrids != null && ViewModel.Model.YGrids != null)
		{
			foreach (GridAxisData xGrid in ViewModel.Model.XGrids)
			{
				foreach (GridAxisData yGrid in ViewModel.Model.YGrids)
				{
					Point3DData point3DData = new Point3DData(xGrid.Position, yGrid.Position, z);
					Point val = R74m4agriWN(point3DData);
					val2 = point_2 - val;
					if (!(val2.Length > num5))
					{
						return new ncGTC5v4cmuR8pyoW44l
						{
							Point3D = point3DData,
							ScreenPoint = val,
							Type = SnapType.Intersection,
							Description = "Giao Lưới " + xGrid.Name + "-" + yGrid.Name
						};
					}
				}
			}
		}
		if (ViewModel.EnableSnapIntersection && ViewModel.ShowBeams && ViewModel.Model.Beams != null)
		{
			List<BeamMember3D> list = ViewModel.Model.Beams.Where((BeamMember3D b) => !ViewModel.IsPlanViewMode || cB4voSrlstQ(b.StoryName)).ToList();
			if (ViewModel.Model.XGrids != null)
			{
				foreach (BeamMember3D item in list)
				{
					foreach (GridAxisData xGrid2 in ViewModel.Model.XGrids)
					{
						double num6 = Math.Min(item.StartPoint.X, item.EndPoint.X) - 0.001;
						double num7 = Math.Max(item.StartPoint.X, item.EndPoint.X) + 0.001;
						if (!(xGrid2.Position >= num6) || !(xGrid2.Position <= num7))
						{
							continue;
						}
						double num8 = item.EndPoint.X - item.StartPoint.X;
						double num9 = item.EndPoint.Y - item.StartPoint.Y;
						if (!(Math.Abs(num8) > 0.0001))
						{
							continue;
						}
						double num10 = (xGrid2.Position - item.StartPoint.X) / num8;
						if (num10 >= 0.0 && num10 <= 1.0)
						{
							double y = item.StartPoint.Y + num10 * num9;
							Point3DData point3DData2 = new Point3DData(xGrid2.Position, y, z);
							Point val3 = R74m4agriWN(point3DData2);
							val2 = point_2 - val3;
							if (!(val2.Length > num5))
							{
								return new ncGTC5v4cmuR8pyoW44l
								{
									Point3D = point3DData2,
									ScreenPoint = val3,
									Type = SnapType.Intersection,
									Description = "Giao Dầm-Lưới " + xGrid2.Name
								};
							}
						}
					}
				}
			}
			if (ViewModel.Model.YGrids != null)
			{
				foreach (BeamMember3D item2 in list)
				{
					foreach (GridAxisData yGrid2 in ViewModel.Model.YGrids)
					{
						double num11 = Math.Min(item2.StartPoint.Y, item2.EndPoint.Y) - 0.001;
						double num12 = Math.Max(item2.StartPoint.Y, item2.EndPoint.Y) + 0.001;
						if (!(yGrid2.Position >= num11) || !(yGrid2.Position <= num12))
						{
							continue;
						}
						double num13 = item2.EndPoint.X - item2.StartPoint.X;
						double num14 = item2.EndPoint.Y - item2.StartPoint.Y;
						if (!(Math.Abs(num14) > 0.0001))
						{
							continue;
						}
						double num15 = (yGrid2.Position - item2.StartPoint.Y) / num14;
						if (num15 >= 0.0 && num15 <= 1.0)
						{
							double x = item2.StartPoint.X + num15 * num13;
							Point3DData point3DData3 = new Point3DData(x, yGrid2.Position, z);
							Point val4 = R74m4agriWN(point3DData3);
							val2 = point_2 - val4;
							if (!(val2.Length > num5))
							{
								return new ncGTC5v4cmuR8pyoW44l
								{
									Point3D = point3DData3,
									ScreenPoint = val4,
									Type = SnapType.Intersection,
									Description = "Giao Dầm-Lưới " + yGrid2.Name
								};
							}
						}
					}
				}
			}
			for (int num16 = 0; num16 < list.Count; num16++)
			{
				for (int num17 = num16 + 1; num17 < list.Count; num17++)
				{
					BeamMember3D beamMember3D = list[num16];
					BeamMember3D beamMember3D2 = list[num17];
					double x2 = beamMember3D.StartPoint.X;
					double y2 = beamMember3D.StartPoint.Y;
					double x3 = beamMember3D.EndPoint.X;
					double y3 = beamMember3D.EndPoint.Y;
					double x4 = beamMember3D2.StartPoint.X;
					double y4 = beamMember3D2.StartPoint.Y;
					double x5 = beamMember3D2.EndPoint.X;
					double y5 = beamMember3D2.EndPoint.Y;
					double num18 = x3 - x2;
					double num19 = y3 - y2;
					double num20 = x5 - x4;
					double num21 = y5 - y4;
					double num22 = (0.0 - num20) * num19 + num18 * num21;
					if (Math.Abs(num22) <= 0.0001)
					{
						continue;
					}
					double num23 = ((0.0 - num19) * (x2 - x4) + num18 * (y2 - y4)) / num22;
					double num24 = (num20 * (y2 - y4) - num21 * (x2 - x4)) / num22;
					if (num23 >= 0.0 && num23 <= 1.0 && num24 >= 0.0 && num24 <= 1.0)
					{
						double x6 = x2 + num24 * num18;
						double y6 = y2 + num24 * num19;
						Point3DData point3DData4 = new Point3DData(x6, y6, z);
						Point val5 = R74m4agriWN(point3DData4);
						val2 = point_2 - val5;
						if (val2.Length <= num5)
						{
							return new ncGTC5v4cmuR8pyoW44l
							{
								Point3D = point3DData4,
								ScreenPoint = val5,
								Type = SnapType.Intersection,
								Description = "Giao Dầm " + beamMember3D.Name + "-" + beamMember3D2.Name
							};
						}
					}
				}
			}
		}
		if (ViewModel.EnableSnapEndpoint && ViewModel.ShowBeams && ViewModel.Model.Beams != null)
		{
			foreach (BeamMember3D beam in ViewModel.Model.Beams)
			{
				if (!ViewModel.IsPlanViewMode || cB4voSrlstQ(beam.StoryName))
				{
					Point val6 = R74m4agriWN(beam.StartPoint);
					val2 = point_2 - val6;
					if (!(val2.Length > num5))
					{
						return new ncGTC5v4cmuR8pyoW44l
						{
							Point3D = beam.StartPoint,
							ScreenPoint = val6,
							Type = SnapType.Endpoint,
							Description = "Đầu Dầm " + beam.Name
						};
					}
					Point val7 = R74m4agriWN(beam.EndPoint);
					val2 = point_2 - val7;
					if (!(val2.Length > num5))
					{
						return new ncGTC5v4cmuR8pyoW44l
						{
							Point3D = beam.EndPoint,
							ScreenPoint = val7,
							Type = SnapType.Endpoint,
							Description = "Cuối Dầm " + beam.Name
						};
					}
				}
			}
		}
		if (ViewModel.EnableSnapCenter && ViewModel.ShowColumns && ViewModel.Model.Columns != null)
		{
			foreach (ColumnMember3D column in ViewModel.Model.Columns)
			{
				if (!ViewModel.IsPlanViewMode || func(column))
				{
					Point3DData point3DData5 = new Point3DData(column.BottomPoint.X, column.BottomPoint.Y, z);
					Point val8 = R74m4agriWN(point3DData5);
					val2 = point_2 - val8;
					if (!(val2.Length > num5))
					{
						return new ncGTC5v4cmuR8pyoW44l
						{
							Point3D = point3DData5,
							ScreenPoint = val8,
							Type = SnapType.Center,
							Description = "Tâm Cột " + column.Name
						};
					}
				}
			}
		}
		if (ViewModel.EnableSnapEndpoint && ViewModel.Model.RefLines != null)
		{
			foreach (ReferenceLine3D refLine in ViewModel.Model.RefLines)
			{
				Point val9 = R74m4agriWN(refLine.StartPoint);
				val2 = point_2 - val9;
				if (val2.Length > num5)
				{
					Point val10 = R74m4agriWN(refLine.EndPoint);
					val2 = point_2 - val10;
					if (!(val2.Length > num5))
					{
						return new ncGTC5v4cmuR8pyoW44l
						{
							Point3D = refLine.EndPoint,
							ScreenPoint = val10,
							Type = SnapType.Endpoint,
							Description = "Mốc Phụ (P2)"
						};
					}
					continue;
				}
				return new ncGTC5v4cmuR8pyoW44l
				{
					Point3D = refLine.StartPoint,
					ScreenPoint = val9,
					Type = SnapType.Endpoint,
					Description = "Mốc Phụ (P1)"
				};
			}
		}
		double num25 = 22.0;
		if (ViewModel.EnableSnapMidpoint && ViewModel.ShowBeams && ViewModel.Model.Beams != null)
		{
			foreach (BeamMember3D beam2 in ViewModel.Model.Beams)
			{
				if (!ViewModel.IsPlanViewMode || cB4voSrlstQ(beam2.StoryName))
				{
					Point3DData point3DData6 = new Point3DData((beam2.StartPoint.X + beam2.EndPoint.X) / 2.0, (beam2.StartPoint.Y + beam2.EndPoint.Y) / 2.0, z);
					Point val11 = R74m4agriWN(point3DData6);
					val2 = point_2 - val11;
					if (!(val2.Length > num25))
					{
						return new ncGTC5v4cmuR8pyoW44l
						{
							Point3D = point3DData6,
							ScreenPoint = val11,
							Type = SnapType.Midpoint,
							Description = "Trung Điểm Dầm " + beam2.Name
						};
					}
				}
			}
		}
		double num26 = 18.0;
		if (ViewModel.EnableSnapPerpendicular && ejtmolvPNV8 && ViewModel.ShowBeams && ViewModel.Model.Beams != null)
		{
			foreach (BeamMember3D beam3 in ViewModel.Model.Beams)
			{
				if (ViewModel.IsPlanViewMode && !cB4voSrlstQ(beam3.StoryName))
				{
					continue;
				}
				double num27 = beam3.EndPoint.X - beam3.StartPoint.X;
				double num28 = beam3.EndPoint.Y - beam3.StartPoint.Y;
				double num29 = num27 * num27 + num28 * num28;
				if (!(num29 > 0.001))
				{
					continue;
				}
				double num30 = ((BCWmoe25ehx.X - beam3.StartPoint.X) * num27 + (BCWmoe25ehx.Y - beam3.StartPoint.Y) * num28) / num29;
				if (num30 >= 0.0 && num30 <= 1.0)
				{
					Point3DData point3DData7 = new Point3DData(beam3.StartPoint.X + num30 * num27, beam3.StartPoint.Y + num30 * num28, z);
					Point val12 = R74m4agriWN(point3DData7);
					val2 = point_2 - val12;
					if (!(val2.Length > num26))
					{
						return new ncGTC5v4cmuR8pyoW44l
						{
							Point3D = point3DData7,
							ScreenPoint = val12,
							Type = SnapType.Perpendicular,
							Description = "Vuông Góc Dầm " + beam3.Name
						};
					}
				}
			}
		}
		double num31 = 16.0;
		if (ViewModel.EnableSnapNearest)
		{
			if (ViewModel.ShowBeams && ViewModel.Model.Beams != null)
			{
				foreach (BeamMember3D beam4 in ViewModel.Model.Beams)
				{
					if (ViewModel.IsPlanViewMode && !cB4voSrlstQ(beam4.StoryName))
					{
						continue;
					}
					double num32 = beam4.EndPoint.X - beam4.StartPoint.X;
					double num33 = beam4.EndPoint.Y - beam4.StartPoint.Y;
					double num34 = num32 * num32 + num33 * num33;
					if (!(num34 > 0.001))
					{
						continue;
					}
					double num35 = ((num3 - beam4.StartPoint.X) * num32 + (num4 - beam4.StartPoint.Y) * num33) / num34;
					if (num35 >= 0.0 && num35 <= 1.0)
					{
						Point3DData point3DData8 = new Point3DData(beam4.StartPoint.X + num35 * num32, beam4.StartPoint.Y + num35 * num33, z);
						Point val13 = R74m4agriWN(point3DData8);
						val2 = point_2 - val13;
						if (!(val2.Length > num31))
						{
							return new ncGTC5v4cmuR8pyoW44l
							{
								Point3D = point3DData8,
								ScreenPoint = val13,
								Type = SnapType.Nearest,
								Description = "Trên Dầm " + beam4.Name
							};
						}
					}
				}
			}
			if (ViewModel.Model.XGrids != null)
			{
				foreach (GridAxisData xGrid3 in ViewModel.Model.XGrids)
				{
					Point screenPoint = R74m4agriWN(new Point3DData(xGrid3.Position, num4, z));
					if (!(Math.Abs(point_2.X - screenPoint.X) > num31))
					{
						Point3DData point3D = new Point3DData(xGrid3.Position, num4, z);
						return new ncGTC5v4cmuR8pyoW44l
						{
							Point3D = point3D,
							ScreenPoint = screenPoint,
							Type = SnapType.Nearest,
							Description = "Trục " + xGrid3.Name
						};
					}
				}
			}
			if (ViewModel.Model.YGrids != null)
			{
				foreach (GridAxisData yGrid3 in ViewModel.Model.YGrids)
				{
					Point screenPoint2 = R74m4agriWN(new Point3DData(num3, yGrid3.Position, z));
					if (!(Math.Abs(point_2.Y - screenPoint2.Y) > num31))
					{
						Point3DData point3D2 = new Point3DData(num3, yGrid3.Position, z);
						return new ncGTC5v4cmuR8pyoW44l
						{
							Point3D = point3D2,
							ScreenPoint = screenPoint2,
							Type = SnapType.Nearest,
							Description = "Trục " + yGrid3.Name
						};
					}
				}
			}
		}
		bool flag = Keyboard.IsKeyDown((Key)116) || Keyboard.IsKeyDown((Key)117);
		if (!(ViewModel.EnableSnapOrtho | flag) || !ejtmolvPNV8)
		{
			Point3DData point3D3 = new Point3DData(Math.Round(num3, 3), Math.Round(num4, 3), z);
			return new ncGTC5v4cmuR8pyoW44l
			{
				Point3D = point3D3,
				ScreenPoint = point_2,
				Type = SnapType.None,
				Description = ""
			};
		}
		double num36 = Math.Abs(num3 - BCWmoe25ehx.X);
		double num37 = Math.Abs(num4 - BCWmoe25ehx.Y);
		Point3DData point3DData9 = ((!(num36 <= num37)) ? new Point3DData(num3, BCWmoe25ehx.Y, z) : new Point3DData(BCWmoe25ehx.X, num4, z));
		Point screenPoint3 = R74m4agriWN(point3DData9);
		return new ncGTC5v4cmuR8pyoW44l
		{
			Point3D = point3DData9,
			ScreenPoint = screenPoint3,
			Type = SnapType.Ortho,
			Description = "Trực Giao (Ortho)"
		};
	}

	private void xjgm44j8kv7(ncGTC5v4cmuR8pyoW44l ncGTC5v4cmuR8pyoW44l_1)
	{
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		if (ncGTC5v4cmuR8pyoW44l_1 == null || ncGTC5v4cmuR8pyoW44l_1.Type == SnapType.None)
		{
			return;
		}
		Brush springGreen = Brushes.SpringGreen;
		Point screenPoint;
		if (ncGTC5v4cmuR8pyoW44l_1.Type != SnapType.Endpoint)
		{
			if (ncGTC5v4cmuR8pyoW44l_1.Type != SnapType.Midpoint)
			{
				if (ncGTC5v4cmuR8pyoW44l_1.Type == SnapType.Intersection || ncGTC5v4cmuR8pyoW44l_1.Type == SnapType.Center)
				{
					System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
					{
						Width = 10.0,
						Height = 10.0,
						Stroke = springGreen,
						StrokeThickness = 1.8,
						IsHitTestVisible = false
					};
					screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
					Canvas.SetLeft(element, screenPoint.X - 5.0);
					screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
					Canvas.SetTop(element, screenPoint.Y - 5.0);
					((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(element);
				}
				else if (ncGTC5v4cmuR8pyoW44l_1.Type == SnapType.Nearest || ncGTC5v4cmuR8pyoW44l_1.Type == SnapType.Perpendicular)
				{
					Polygon polygon = new Polygon
					{
						Stroke = springGreen,
						StrokeThickness = 1.8,
						IsHitTestVisible = false
					};
					PointCollection points = polygon.Points;
					screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
					double num = screenPoint.X - 4.0;
					screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
					points.Add(new Point(num, screenPoint.Y - 5.0));
					PointCollection points2 = polygon.Points;
					screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
					double num2 = screenPoint.X + 4.0;
					screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
					points2.Add(new Point(num2, screenPoint.Y + 5.0));
					PointCollection points3 = polygon.Points;
					screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
					double num3 = screenPoint.X - 4.0;
					screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
					points3.Add(new Point(num3, screenPoint.Y + 5.0));
					PointCollection points4 = polygon.Points;
					screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
					double num4 = screenPoint.X + 4.0;
					screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
					points4.Add(new Point(num4, screenPoint.Y - 5.0));
					((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(polygon);
				}
			}
			else
			{
				Polygon polygon2 = new Polygon
				{
					Stroke = springGreen,
					StrokeThickness = 1.8,
					IsHitTestVisible = false
				};
				PointCollection points5 = polygon2.Points;
				screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
				double x = screenPoint.X;
				screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
				points5.Add(new Point(x, screenPoint.Y - 6.0));
				PointCollection points6 = polygon2.Points;
				screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
				double num5 = screenPoint.X - 6.0;
				screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
				points6.Add(new Point(num5, screenPoint.Y + 4.0));
				PointCollection points7 = polygon2.Points;
				screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
				double num6 = screenPoint.X + 6.0;
				screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
				points7.Add(new Point(num6, screenPoint.Y + 4.0));
				((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(polygon2);
			}
		}
		else
		{
			System.Windows.Shapes.Rectangle element2 = new System.Windows.Shapes.Rectangle
			{
				Width = 10.0,
				Height = 10.0,
				Stroke = springGreen,
				StrokeThickness = 1.8,
				IsHitTestVisible = false
			};
			screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
			Canvas.SetLeft(element2, screenPoint.X - 5.0);
			screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
			Canvas.SetTop(element2, screenPoint.Y - 5.0);
			((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(element2);
		}
		if (!string.IsNullOrEmpty(ncGTC5v4cmuR8pyoW44l_1.Description))
		{
			TextBlock element3 = new TextBlock
			{
				Text = ncGTC5v4cmuR8pyoW44l_1.Description,
				Foreground = Brushes.Yellow,
				Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(160, 0, 0, 0)),
				FontSize = 9.5,
				Padding = new Thickness(3.0, 1.0, 3.0, 1.0),
				IsHitTestVisible = false
			};
			screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
			Canvas.SetLeft(element3, screenPoint.X + 12.0);
			screenPoint = ncGTC5v4cmuR8pyoW44l_1.ScreenPoint;
			Canvas.SetTop(element3, screenPoint.Y - 10.0);
			((System.Windows.Controls.Panel)Viewport3DCanvas).Children.Add(element3);
		}
	}


	[CompilerGenerated]
	private void stdm4o4b8vk(object sender, RoutedEventArgs e)
	{
		mpUm4DXb1bF();
	}

	[CompilerGenerated]
	private void NWFm4k4nnf9(object sender, SizeChangedEventArgs e)
	{
		mpUm4DXb1bF();
	}

	[CompilerGenerated]
	private void O2ym4Acm8E4(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if ((int)e.Key != 32)
		{
			if ((int)e.Key == 13 || (int)e.Key == 6 || (int)e.Key == 18)
			{
				OPcm4Kx4UHf();
			}
			else
			{
				if ((Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2)
				{
					return;
				}
				if ((int)e.Key != 69)
				{
					if ((int)e.Key == 68)
					{
						ViewModel?.Yo6mghl60IZ();
					}
				}
				else
				{
					ViewModel?.sXPmgGT9vx2();
				}
			}
		}
		else
		{
			ViewModel?.pLqmguqfZC8();
		}
	}

	[CompilerGenerated]
	internal static double pWEm4FUZhXh(Point point_2, Point point_3, Point point_4)
	{
		return (point_4.Y - point_2.Y) * (point_3.X - point_2.X) - (point_3.Y - point_2.Y) * (point_4.X - point_2.X);
	}

	internal static bool jISwB16QsG4PcjmMakad()
	{
		return Sj16Rc6QndwEKm4jMHra == null;
	}
}

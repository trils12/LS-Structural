using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

public partial class BasementWallDetailingWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	internal global::System.Windows.Media.Media3D.PerspectiveCamera xU7sfEqZG2W;
	private Point Jg0sfWDwF7r;

	private bool Jxssf8fJP85;

	private Point HJWsf5G3xjT;

	private bool h5FsfurwbQ0;

	private bool Pgasf1IPXNn;

	private double Pessf7kkAYE = -60.0;

	private double fDAsfOvkfn3 = 28.0;

	private double lqwsfqPtAHY = 25.0;

	private Point3D SI7sfgg97PW = new Point3D(0.0, 0.0, 0.0);

	private Point BlCsfa1TseU;

	private bool Xqbsfo5wBPT;

	private static object a2cpHpwMzHEfv4hikd2J;

	public BasementWallDetailingWindow()
	{
		InitializeComponent();
		Loaded += Window_Loaded;
		SizeChanged += e51sfZoclDq;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		if (!(DataContext is BasementWallDetailingViewModel basementWallDetailingViewModel))
		{
			return;
		}
		basementWallDetailingViewModel.AyhUnUFa4JF((Canvas)SectionCanvas);
		basementWallDetailingViewModel.On3DSceneNeedsUpdate += () =>
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				g7hsfB9Nw4u();
			}), Array.Empty<object>());
		};
		basementWallDetailingViewModel.UpdateCanvas();
		g7hsfB9Nw4u(bool_5: true);
	}

	private void e51sfZoclDq(object sender, SizeChangedEventArgs e)
	{
		if (DataContext is BasementWallDetailingViewModel basementWallDetailingViewModel)
		{
			basementWallDetailingViewModel.UpdateCanvas();
		}
	}

	private void taDsfPpr9cX(object sender, SelectionChangedEventArgs e)
	{
		if (!(e.Source is TabControl { SelectedItem: TabItem { Header: var header } }))
		{
			return;
		}
		object obj;
		if (header != null)
		{
			obj = header.ToString();
			if (obj != null)
			{
				goto IL_0035;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0035;
		IL_0035:
		if (((string)obj).Contains("3D"))
		{
			g7hsfB9Nw4u();
		}
		else if (DataContext is BasementWallDetailingViewModel basementWallDetailingViewModel)
		{
			basementWallDetailingViewModel.UpdateCanvas();
		}
	}

	private void PDGsfRp23Di(object sender, MouseWheelEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (bd3sfKmIlXc != null)
		{
			Point position = e.GetPosition((IInputElement)SectionCanvas);
			Matrix matrix = bd3sfKmIlXc.Matrix;
			double num = ((e.Delta > 0) ? 1.1 : (930.0 / 1023.0));
			matrix.ScaleAt(num, num, position.X, position.Y);
			bd3sfKmIlXc.Matrix = matrix;
			e.Handled = true;
		}
	}

	private void l1xsfJxpSR9(object sender, MouseButtonEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)CanvasBorder).CaptureMouse())
		{
			Jg0sfWDwF7r = e.GetPosition((IInputElement)CanvasBorder);
			Jxssf8fJP85 = true;
			Matrix matrix = bd3sfKmIlXc.Matrix;
			BlCsfa1TseU = new Point(matrix.OffsetX, matrix.OffsetY);
		}
	}

	private void de8sfDwmwib(object sender, MouseButtonEventArgs e)
	{
		Jxssf8fJP85 = false;
		((UIElement)CanvasBorder).ReleaseMouseCapture();
	}

	private void sPWsfbt5J9U(object sender, MouseEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (Jxssf8fJP85 && bd3sfKmIlXc != null)
		{
			Vector val = e.GetPosition((IInputElement)CanvasBorder) - Jg0sfWDwF7r;
			Matrix matrix = bd3sfKmIlXc.Matrix;
			matrix.OffsetX = BlCsfa1TseU.X + val.X;
			matrix.OffsetY = BlCsfa1TseU.Y + val.Y;
			bd3sfKmIlXc.Matrix = matrix;
		}
	}

	private void CDLsfvuMX8Z(object sender, RoutedEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (bd3sfKmIlXc != null)
		{
			bd3sfKmIlXc.Matrix = Matrix.Identity;
		}
		if (DataContext is BasementWallDetailingViewModel basementWallDetailingViewModel)
		{
			basementWallDetailingViewModel.UpdateCanvas();
		}
	}

	public void g7hsfB9Nw4u(bool bool_5 = false)
	{
		if (!(DataContext is BasementWallDetailingViewModel basementWallDetailingViewModel) || wlksf4q5ML5 == null)
		{
			return;
		}
		BasementWallItem basementWallItem = basementWallDetailingViewModel.Model?.CurrentWall;
		if (basementWallItem != null)
		{
			double double_ = ((RangeBase)ConcreteOpacitySlider)?.Value ?? 0.25;
			Model3DGroup content = BasementWall3DPreviewBuilder.geSCSjOVecw(basementWallDetailingViewModel.Model, basementWallItem, double_, basementWallDetailingViewModel.Model.ShowConcrete3D, basementWallDetailingViewModel.Model.ShowWireframe3D, basementWallDetailingViewModel.Model.ShowVerticalRebar3D, basementWallDetailingViewModel.Model.ShowHorizontalRebar3D, basementWallDetailingViewModel.Model.ShowCLinks3D, basementWallDetailingViewModel.Model.ShowColumns3D);
			wlksf4q5ML5.Content = content;
			if (bool_5)
			{
				rcXsfGXH1bK(basementWallItem);
			}
		}
	}

	private void rcXsfGXH1bK(BasementWallItem basementWallItem_0)
	{
		if (basementWallItem_0 != null)
		{
			double val = ((basementWallItem_0.Length <= 0.0) ? 5000.0 : basementWallItem_0.Length).UkxndTOb2wG();
			double val2 = ((basementWallItem_0.Height <= 0.0) ? 3000.0 : basementWallItem_0.Height).UkxndTOb2wG();
			double val3 = ((basementWallItem_0.Thickness <= 0.0) ? 200.0 : basementWallItem_0.Thickness).UkxndTOb2wG();
			double num = Math.Max(val, Math.Max(val2, val3));
			SI7sfgg97PW = new Point3D(0.0, 0.0, 0.0);
			lqwsfqPtAHY = Math.Max(12.0, num * 1.5);
			Pessf7kkAYE = -55.0;
			fDAsfOvkfn3 = 25.0;
			N4esfhIAaso();
		}
	}

	private void N4esfhIAaso()
	{
		if (xU7sfEqZG2W != null)
		{
			double num = Pessf7kkAYE * Math.PI / 180.0;
			double num2 = fDAsfOvkfn3 * Math.PI / 180.0;
			double num3 = lqwsfqPtAHY * Math.Cos(num2) * Math.Cos(num);
			double num4 = lqwsfqPtAHY * Math.Cos(num2) * Math.Sin(num);
			double num5 = lqwsfqPtAHY * Math.Sin(num2);
			Point3D position = new Point3D(SI7sfgg97PW.X + num3, SI7sfgg97PW.Y + num4, SI7sfgg97PW.Z + num5);
			Vector3D lookDirection = new Vector3D(0.0 - num3, 0.0 - num4, 0.0 - num5);
			((ProjectionCamera)xU7sfEqZG2W).Position = position;
			((ProjectionCamera)xU7sfEqZG2W).LookDirection = lookDirection;
			((ProjectionCamera)xU7sfEqZG2W).UpDirection = new Vector3D(0.0, 0.0, 1.0);
		}
	}

	private void bbKsfwhxlGU(object sender, MouseButtonEventArgs e)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (Preview3DHost == null)
		{
			return;
		}
		if (e.LeftButton != MouseButtonState.Pressed || (int)Keyboard.Modifiers != 4)
		{
			if (e.LeftButton != MouseButtonState.Pressed)
			{
				if (e.RightButton == MouseButtonState.Pressed)
				{
					Pgasf1IPXNn = true;
					HJWsf5G3xjT = e.GetPosition((IInputElement)Preview3DHost);
					((UIElement)Preview3DHost).CaptureMouse();
				}
			}
			else
			{
				h5FsfurwbQ0 = true;
				HJWsf5G3xjT = e.GetPosition((IInputElement)Preview3DHost);
				((UIElement)Preview3DHost).CaptureMouse();
			}
		}
		else
		{
			Pgasf1IPXNn = true;
			HJWsf5G3xjT = e.GetPosition((IInputElement)Preview3DHost);
			((UIElement)Preview3DHost).CaptureMouse();
		}
	}

	private void MHSsfQ4lEkk(object sender, MouseButtonEventArgs e)
	{
		h5FsfurwbQ0 = false;
		Pgasf1IPXNn = false;
		((UIElement)Preview3DHost)?.ReleaseMouseCapture();
	}

	private void suDsf6sYSST(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (Preview3DHost != null)
		{
			Point position = e.GetPosition((IInputElement)Preview3DHost);
			Vector val = position - HJWsf5G3xjT;
			HJWsf5G3xjT = position;
			if (h5FsfurwbQ0)
			{
				Pessf7kkAYE += val.X * 0.45;
				fDAsfOvkfn3 += val.Y * 0.35;
				fDAsfOvkfn3 = Math.Max(-85.0, Math.Min(85.0, fDAsfOvkfn3));
				N4esfhIAaso();
			}
			else if (Pgasf1IPXNn)
			{
				double num = lqwsfqPtAHY * 0.0018;
				double num2 = Pessf7kkAYE * Math.PI / 180.0;
				Vector3D vector3D = new Vector3D(0.0 - Math.Sin(num2), Math.Cos(num2), 0.0);
				Vector3D vector3D2 = new Vector3D(0.0, 0.0, 1.0);
				SI7sfgg97PW += vector3D * ((0.0 - val.X) * num) + vector3D2 * (val.Y * num);
				N4esfhIAaso();
			}
		}
	}

	private void EVesfrVVl01(object sender, MouseWheelEventArgs e)
	{
		double num = ((e.Delta <= 0) ? 1.14 : 0.88);
		lqwsfqPtAHY = Math.Max(2.0, Math.Min(200.0, lqwsfqPtAHY * num));
		N4esfhIAaso();
		e.Handled = true;
	}

	private void VMWsfXItjKV(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		g7hsfB9Nw4u();
	}

	private void Qf8sf0mrUhT(object sender, RoutedEventArgs e)
	{
		if (DataContext is BasementWallDetailingViewModel basementWallDetailingViewModel)
		{
			rcXsfGXH1bK(basementWallDetailingViewModel.Model?.CurrentWall);
		}
	}

	private void Fdysf2xWvar(object sender, RoutedEventArgs e)
	{
		g7hsfB9Nw4u();
	}

	private void JNwsffkDf2W(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { Tag: BasementWallItem tag, SelectedItem: BasementWallDetailModel selectedItem } && DataContext is BasementWallDetailingViewModel basementWallDetailingViewModel)
		{
			basementWallDetailingViewModel.wP8Un99CNeb(tag, selectedItem);
			g7hsfB9Nw4u();
		}
	}

	private void pHesfIg0syX(object sender, RoutedEventArgs e)
	{
		if (DataContext is BasementWallDetailingViewModel basementWallDetailingViewModel)
		{
			basementWallDetailingViewModel.UpdateCanvas();
		}
	}


	[CompilerGenerated]
	private void v9Ksfy644Dk()
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			g7hsfB9Nw4u();
		}), Array.Empty<object>());
	}

	[CompilerGenerated]
	private void Fk9sfSaf5xC()
	{
		g7hsfB9Nw4u();
	}

	internal static bool nUiCeFw9V6jIHZ6TVTVT()
	{
		return a2cpHpwMzHEfv4hikd2J == null;
	}
}

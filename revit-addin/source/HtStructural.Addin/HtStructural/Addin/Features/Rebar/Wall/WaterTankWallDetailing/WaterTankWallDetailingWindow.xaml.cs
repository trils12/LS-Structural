using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

public partial class WaterTankWallDetailingWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.PerspectiveCamera VbQC7Qh5NH2;
	private Point S9QC7NEMJQP;

	private Point VfUC7cHQSpx;

	private bool OcnC7TiRpWp;

	private Point RL7C730sU1A;

	private Point IGAC7Zv5hcK;

	private bool Ev1C7PpS3w9;

	private Point tHGC7RvRP20;

	private bool RvdC7JxN3Xc;

	private bool ODpC7DI0dbX;

	private double SjtC7b2FNfn = -55.0;

	private double KCdC7vXYdaS = 28.0;

	private double LtWC7BVZ6jG = 35.0;

	private Point3D rWFC7GRH6nL = new Point3D(0.0, 0.0, 0.0);

	private bool fQHC7rL17BL;

	private static object PB4rlFwYfdCyr0bKJvI5;

	public WaterTankWallDetailingWindow()
	{
		InitializeComponent();
		Loaded += Ws4C1ACEhtd;
		SizeChanged += z4cC1F1BcWO;
	}

	private void Ws4C1ACEhtd(object sender, RoutedEventArgs e)
	{
		if (DataContext is WaterTankWallDetailingViewModel waterTankWallDetailingViewModel2)
		{
			waterTankWallDetailingViewModel2.VwlC1Ugymhd((Canvas)Section2DCanvas);
			waterTankWallDetailingViewModel2.LqDC1L0GScp((Canvas)PlanCanvas);
			waterTankWallDetailingViewModel2.RequestClose += () =>
			{
				Close();
			};
			YnaC7iObnxH();
			KWIC7l9CUVR();
		}
	}

	private void z4cC1F1BcWO(object sender, SizeChangedEventArgs e)
	{
		if (DataContext is WaterTankWallDetailingViewModel waterTankWallDetailingViewModel2)
		{
			waterTankWallDetailingViewModel2.UpdateCanvas();
			waterTankWallDetailingViewModel2.oHvC1jnQydb();
		}
	}

	private void MpdC1Yb8kmG(object sender, SelectionChangedEventArgs e)
	{
		if (!(e.Source is TabControl { SelectedItem: TabItem { Header: var header } }))
		{
			return;
		}
		object obj;
		if (header == null)
		{
			obj = null;
		}
		else
		{
			obj = header.ToString();
			if (obj != null)
			{
				goto IL_002f;
			}
		}
		obj = "";
		goto IL_002f;
		IL_002f:
		string text = (string)obj;
		if (!(DataContext is WaterTankWallDetailingViewModel waterTankWallDetailingViewModel2))
		{
			return;
		}
		if (!text.Contains("3D"))
		{
			if (!text.Contains("Mặt Bằng"))
			{
				if (text.Contains("Mặt Cắt"))
				{
					waterTankWallDetailingViewModel2.Fj0C1NNQwcK();
				}
			}
			else
			{
				waterTankWallDetailingViewModel2.oHvC1jnQydb();
			}
		}
		else if (waterTankWallDetailingViewModel2.Is3DDirty)
		{
			waterTankWallDetailingViewModel2.ky4C1mn0n8T();
			waterTankWallDetailingViewModel2.Is3DDirty = false;
		}
	}

	private void kE6C1d4ylmE(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void oyKC1pFoHTs(object sender, MouseWheelEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (jsLC7wBjLo8 != null)
		{
			Point position = e.GetPosition((IInputElement)Section2DCanvas);
			Matrix matrix = jsLC7wBjLo8.Matrix;
			double num = ((e.Delta <= 0) ? (930.0 / 1023.0) : 1.1);
			matrix.ScaleAt(num, num, position.X, position.Y);
			jsLC7wBjLo8.Matrix = matrix;
			e.Handled = true;
		}
	}

	private void hqjC1tHGCAH(object sender, MouseButtonEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)CanvasBorder).CaptureMouse())
		{
			S9QC7NEMJQP = e.GetPosition((IInputElement)CanvasBorder);
			OcnC7TiRpWp = true;
			Matrix matrix = jsLC7wBjLo8.Matrix;
			VfUC7cHQSpx = new Point(matrix.OffsetX, matrix.OffsetY);
		}
	}

	private void yJ1C1zn9Sdn(object sender, MouseButtonEventArgs e)
	{
		OcnC7TiRpWp = false;
		((UIElement)CanvasBorder).ReleaseMouseCapture();
	}

	private void NLrC7VQh3ON(object sender, MouseEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (OcnC7TiRpWp && jsLC7wBjLo8 != null)
		{
			Vector val = e.GetPosition((IInputElement)CanvasBorder) - S9QC7NEMJQP;
			Matrix matrix = jsLC7wBjLo8.Matrix;
			matrix.OffsetX = VfUC7cHQSpx.X + val.X;
			matrix.OffsetY = VfUC7cHQSpx.Y + val.Y;
			jsLC7wBjLo8.Matrix = matrix;
		}
	}

	private void WhqC7nCBVFI(object sender, RoutedEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (jsLC7wBjLo8 != null)
		{
			jsLC7wBjLo8.Matrix = Matrix.Identity;
		}
		if (DataContext is WaterTankWallDetailingViewModel waterTankWallDetailingViewModel2)
		{
			waterTankWallDetailingViewModel2.UpdateCanvas();
		}
	}

	private void D8PC7sGQX5V(object sender, MouseWheelEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (DopC7hPhaYn != null)
		{
			Point position = e.GetPosition((IInputElement)PlanCanvas);
			Matrix matrix = DopC7hPhaYn.Matrix;
			double num = ((e.Delta <= 0) ? (930.0 / 1023.0) : 1.1);
			matrix.ScaleAt(num, num, position.X, position.Y);
			DopC7hPhaYn.Matrix = matrix;
			e.Handled = true;
		}
	}

	private void PVnC7HYgKUN(object sender, MouseButtonEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)PlanCanvasBorder).CaptureMouse())
		{
			RL7C730sU1A = e.GetPosition((IInputElement)PlanCanvasBorder);
			Ev1C7PpS3w9 = true;
			Matrix matrix = DopC7hPhaYn.Matrix;
			IGAC7Zv5hcK = new Point(matrix.OffsetX, matrix.OffsetY);
		}
	}

	private void O48C7U3vPsK(object sender, MouseButtonEventArgs e)
	{
		Ev1C7PpS3w9 = false;
		((UIElement)PlanCanvasBorder).ReleaseMouseCapture();
	}

	private void qCkC7LJ3kJL(object sender, MouseEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (Ev1C7PpS3w9 && DopC7hPhaYn != null)
		{
			Vector val = e.GetPosition((IInputElement)PlanCanvasBorder) - RL7C730sU1A;
			Matrix matrix = DopC7hPhaYn.Matrix;
			matrix.OffsetX = IGAC7Zv5hcK.X + val.X;
			matrix.OffsetY = IGAC7Zv5hcK.Y + val.Y;
			DopC7hPhaYn.Matrix = matrix;
		}
	}

	private void RVWC7CpCGe5(object sender, RoutedEventArgs e)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (DopC7hPhaYn != null)
		{
			DopC7hPhaYn.Matrix = Matrix.Identity;
		}
		if (DataContext is WaterTankWallDetailingViewModel waterTankWallDetailingViewModel2)
		{
			waterTankWallDetailingViewModel2.oHvC1jnQydb();
		}
	}

	private void YnaC7iObnxH()
	{
		if (!(DataContext is WaterTankWallDetailingViewModel waterTankWallDetailingViewModel2) || !waterTankWallDetailingViewModel2.WallItems.Any())
		{
			return;
		}
		double num = 15.0;
		foreach (WaterTankWallItem wallItem in waterTankWallDetailingViewModel2.WallItems)
		{
			double val = ((wallItem.Length <= 0.0) ? 5000.0 : wallItem.Length).UkxndTOb2wG();
			double val2 = ((wallItem.Height <= 0.0) ? 3000.0 : wallItem.Height).UkxndTOb2wG();
			num = Math.Max(num, Math.Max(val, val2));
		}
		rWFC7GRH6nL = new Point3D(0.0, 0.0, 0.0);
		LtWC7BVZ6jG = Math.Max(18.0, num * 1.6);
		SjtC7b2FNfn = -55.0;
		KCdC7vXYdaS = 28.0;
		KWIC7l9CUVR();
	}

	private void dTLC7efGgM4(object sender, RoutedEventArgs e)
	{
		YnaC7iObnxH();
	}

	private void KWIC7l9CUVR()
	{
		if (VbQC7Qh5NH2 != null)
		{
			double num = SjtC7b2FNfn * Math.PI / 180.0;
			double num2 = KCdC7vXYdaS * Math.PI / 180.0;
			double num3 = LtWC7BVZ6jG * Math.Cos(num2) * Math.Cos(num);
			double num4 = LtWC7BVZ6jG * Math.Cos(num2) * Math.Sin(num);
			double num5 = LtWC7BVZ6jG * Math.Sin(num2);
			Point3D position = new Point3D(rWFC7GRH6nL.X + num3, rWFC7GRH6nL.Y + num4, rWFC7GRH6nL.Z + num5);
			Vector3D lookDirection = new Vector3D(0.0 - num3, 0.0 - num4, 0.0 - num5);
			((ProjectionCamera)VbQC7Qh5NH2).Position = position;
			((ProjectionCamera)VbQC7Qh5NH2).LookDirection = lookDirection;
			((ProjectionCamera)VbQC7Qh5NH2).UpDirection = new Vector3D(0.0, 0.0, 1.0);
		}
	}

	private void AlxC7Mo5yk2(object sender, MouseButtonEventArgs e)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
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
					ODpC7DI0dbX = true;
					tHGC7RvRP20 = e.GetPosition((IInputElement)Preview3DHost);
					((UIElement)Preview3DHost).CaptureMouse();
				}
			}
			else
			{
				RvdC7JxN3Xc = true;
				tHGC7RvRP20 = e.GetPosition((IInputElement)Preview3DHost);
				((UIElement)Preview3DHost).CaptureMouse();
			}
		}
		else
		{
			ODpC7DI0dbX = true;
			tHGC7RvRP20 = e.GetPosition((IInputElement)Preview3DHost);
			((UIElement)Preview3DHost).CaptureMouse();
		}
	}

	private void GwUC79i9u9u(object sender, MouseButtonEventArgs e)
	{
		RvdC7JxN3Xc = false;
		ODpC7DI0dbX = false;
		((UIElement)Preview3DHost)?.ReleaseMouseCapture();
	}

	private void FLwC7xIZd5L(object sender, MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (Preview3DHost == null)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)Preview3DHost);
		Vector val = position - tHGC7RvRP20;
		tHGC7RvRP20 = position;
		if (!RvdC7JxN3Xc)
		{
			if (ODpC7DI0dbX)
			{
				double num = LtWC7BVZ6jG * 0.0018;
				double num2 = SjtC7b2FNfn * Math.PI / 180.0;
				Vector3D vector3D = new Vector3D(0.0 - Math.Sin(num2), Math.Cos(num2), 0.0);
				Vector3D vector3D2 = new Vector3D(0.0, 0.0, 1.0);
				rWFC7GRH6nL += vector3D * ((0.0 - val.X) * num) + vector3D2 * (val.Y * num);
				KWIC7l9CUVR();
			}
		}
		else
		{
			SjtC7b2FNfn += val.X * 0.45;
			KCdC7vXYdaS += val.Y * 0.35;
			KCdC7vXYdaS = Math.Max(-85.0, Math.Min(85.0, KCdC7vXYdaS));
			KWIC7l9CUVR();
		}
	}

	private void lsnC7mpIsuF(object sender, MouseWheelEventArgs e)
	{
		double num = ((e.Delta <= 0) ? 1.14 : 0.88);
		LtWC7BVZ6jG = Math.Max(2.0, Math.Min(300.0, LtWC7BVZ6jG * num));
		KWIC7l9CUVR();
		e.Handled = true;
	}


	[CompilerGenerated]
	private void H32C7jC0T0A()
	{
		Close();
	}

	internal static bool n8hiqrwYIZ391v43Xm8L()
	{
		return PB4rlFwYfdCyr0bKJvI5 == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Slab.RampSlabDetailing;

public partial class RampSlabDetailingWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.PerspectiveCamera Fqos24cuf9t;
	private Point fC7s2Ilip5A;

	private bool XDAs2y4A0vS;

	private Point QLis2SJ1ksj;

	private Point myys2W1rjFE;

	private bool jyVs28ciWOl;

	private Point BOgs25bSrHg;

	private double aFxs2uNhOSg = 45.0;

	private double cqUs21W8M35 = 30.0;

	private double WMhs27KmsoD = 25.0;

	private Point3D egps2O3sIpc = new Point3D(0.0, 0.0, 0.0);

	private Point eIts2qWp14J;

	private bool a8Zs2g9PrP7;

	private bool Dles2aX9aUp;

	private bool QnSs2ksUu3L;

	internal static object VJBAs1wM43lHmjAbaYBG;

	public RampSlabDetailingWindow()
	{
		InitializeComponent();
		Loaded += Window_Loaded;
		SizeChanged += lxQs2mBetCs;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		if (DataContext is RampSlabDetailingViewModel ysmdEeH4oC1CUZlewOb3)
		{
			ysmdEeH4oC1CUZlewOb3.D9aHonLKhqM((Canvas)SectionCanvas, (Canvas)CrossSectionCanvas, this);
			ysmdEeH4oC1CUZlewOb3.UpdateCanvas();
			ysmdEeH4oC1CUZlewOb3.Update3DPreviewRequested += () =>
			{
				QmWs2v3Dgts();
			};
			QmWs2v3Dgts(bool_6: true);
		}
	}

	private void lxQs2mBetCs(object sender, SizeChangedEventArgs e)
	{
		if (DataContext is RampSlabDetailingViewModel ysmdEeH4oC1CUZlewOb3)
		{
			ysmdEeH4oC1CUZlewOb3.UpdateCanvas();
		}
	}

	private void IF1s2jEgbC3(object sender, SelectionChangedEventArgs e)
	{
		if (!(e.Source is TabControl tabControl))
		{
			return;
		}
		if (tabControl.SelectedIndex != 0 || !(DataContext is RampSlabDetailingViewModel ysmdEeH4oC1CUZlewOb3))
		{
			if (tabControl.SelectedIndex != 1 || !(DataContext is RampSlabDetailingViewModel ysmdEeH4oC1CUZlewOb4))
			{
				if (tabControl.SelectedIndex == 2)
				{
					QmWs2v3Dgts();
				}
			}
			else
			{
				ysmdEeH4oC1CUZlewOb4.D3UHoClbcdw();
			}
		}
		else
		{
			ysmdEeH4oC1CUZlewOb3.y1yHoLQuaun();
		}
	}

	private void Vhes2NkpGjD(object sender, MouseWheelEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (yK2s2Kp5de8 != null)
		{
			Point position = e.GetPosition((IInputElement)SectionCanvas);
			Matrix matrix = yK2s2Kp5de8.Matrix;
			double num = ((e.Delta > 0) ? 1.1 : (930.0 / 1023.0));
			matrix.ScaleAt(num, num, position.X, position.Y);
			yK2s2Kp5de8.Matrix = matrix;
			e.Handled = true;
		}
	}

	private void sDos2cgwYYO(object sender, MouseButtonEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)CanvasBorder).CaptureMouse())
		{
			fC7s2Ilip5A = e.GetPosition((IInputElement)CanvasBorder);
			XDAs2y4A0vS = true;
			Matrix matrix = yK2s2Kp5de8.Matrix;
			QLis2SJ1ksj = new Point(matrix.OffsetX, matrix.OffsetY);
		}
	}

	private void qBas2Tai3mN(object sender, MouseButtonEventArgs e)
	{
		XDAs2y4A0vS = false;
		((UIElement)CanvasBorder).ReleaseMouseCapture();
	}

	private void ic0s23aPJed(object sender, MouseEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (XDAs2y4A0vS && yK2s2Kp5de8 != null)
		{
			Vector val = e.GetPosition((IInputElement)CanvasBorder) - fC7s2Ilip5A;
			Matrix matrix = yK2s2Kp5de8.Matrix;
			matrix.OffsetX = QLis2SJ1ksj.X + val.X;
			matrix.OffsetY = QLis2SJ1ksj.Y + val.Y;
			yK2s2Kp5de8.Matrix = matrix;
		}
	}

	private void lr8s2Zaubmd(object sender, MouseWheelEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (oQQs2EOmhtd != null)
		{
			Point position = e.GetPosition((IInputElement)CrossSectionCanvas);
			Matrix matrix = oQQs2EOmhtd.Matrix;
			double num = ((e.Delta > 0) ? 1.1 : (930.0 / 1023.0));
			matrix.ScaleAt(num, num, position.X, position.Y);
			oQQs2EOmhtd.Matrix = matrix;
			e.Handled = true;
		}
	}

	private void QBHs2PhDy3J(object sender, MouseButtonEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)CrossSectionCanvasBorder).CaptureMouse())
		{
			myys2W1rjFE = e.GetPosition((IInputElement)CrossSectionCanvasBorder);
			jyVs28ciWOl = true;
			Matrix matrix = oQQs2EOmhtd.Matrix;
			BOgs25bSrHg = new Point(matrix.OffsetX, matrix.OffsetY);
		}
	}

	private void LOLs2R4NOrk(object sender, MouseButtonEventArgs e)
	{
		jyVs28ciWOl = false;
		((UIElement)CrossSectionCanvasBorder).ReleaseMouseCapture();
	}

	private void Pbis2JdnVNq(object sender, MouseEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (jyVs28ciWOl && oQQs2EOmhtd != null)
		{
			Vector val = e.GetPosition((IInputElement)CrossSectionCanvasBorder) - myys2W1rjFE;
			Matrix matrix = oQQs2EOmhtd.Matrix;
			matrix.OffsetX = BOgs25bSrHg.X + val.X;
			matrix.OffsetY = BOgs25bSrHg.Y + val.Y;
			oQQs2EOmhtd.Matrix = matrix;
		}
	}

	public void bIZs2DPd1sd()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (yK2s2Kp5de8 != null)
		{
			yK2s2Kp5de8.Matrix = Matrix.Identity;
		}
		if (oQQs2EOmhtd != null)
		{
			oQQs2EOmhtd.Matrix = Matrix.Identity;
		}
		if (DataContext is RampSlabDetailingViewModel ysmdEeH4oC1CUZlewOb3)
		{
			ysmdEeH4oC1CUZlewOb3.UpdateCanvas();
		}
	}

	private void MwHs2bhb11f(object sender, RoutedEventArgs e)
	{
		bIZs2DPd1sd();
	}

	public void QmWs2v3Dgts(bool bool_6 = false)
	{
		if (!(DataContext is RampSlabDetailingViewModel ysmdEeH4oC1CUZlewOb3) || eDes2ouEXU6 == null || ysmdEeH4oC1CUZlewOb3.Profile3DPoints == null || ysmdEeH4oC1CUZlewOb3.Profile3DPoints.Count < 2)
		{
			return;
		}
		double double_ = (ysmdEeH4oC1CUZlewOb3.Model.CurrentSlab?.Width ?? 2500.0).UkxndTOb2wG();
		RampSlabGeometryInfo geometryInfo = ysmdEeH4oC1CUZlewOb3.GeometryInfo;
		object obj;
		if (geometryInfo == null)
		{
			obj = null;
		}
		else
		{
			obj = geometryInfo.TransDir;
			if (obj != null)
			{
				goto IL_0063;
			}
		}
		obj = XYZ.BasisY;
		goto IL_0063;
		IL_0063:
		XYZ xyz_ = (XYZ)obj;
		double double_2 = ((RangeBase)ConcreteOpacitySlider)?.Value ?? 0.25;
		Model3DGroup content = RampSlab3DPreviewBuilder.KMqiY7NwSeP(ysmdEeH4oC1CUZlewOb3.Model, ysmdEeH4oC1CUZlewOb3.Profile3DPoints, double_, xyz_, double_2, ysmdEeH4oC1CUZlewOb3.ShowTopRebar, ysmdEeH4oC1CUZlewOb3.ShowBotRebar, ysmdEeH4oC1CUZlewOb3.ShowTransRebar, ysmdEeH4oC1CUZlewOb3.ShowChairs, ysmdEeH4oC1CUZlewOb3.ShowConcrete3D, ysmdEeH4oC1CUZlewOb3.ShowWireframe3D);
		eDes2ouEXU6.Content = content;
		if (bool_6)
		{
			g1ks2Bmgtnn(ysmdEeH4oC1CUZlewOb3);
		}
	}

	private void g1ks2Bmgtnn(RampSlabDetailingViewModel rampSlabDetailingViewModel_0)
	{
		if (rampSlabDetailingViewModel_0?.Profile3DPoints != null && rampSlabDetailingViewModel_0.Profile3DPoints.Count >= 2)
		{
			double val = (rampSlabDetailingViewModel_0.Model.CurrentSlab?.Width ?? 2500.0).UkxndTOb2wG();
			double num = Math.Max(rampSlabDetailingViewModel_0.Profile3DPoints.First().DistanceTo(rampSlabDetailingViewModel_0.Profile3DPoints.Last()), val);
			egps2O3sIpc = new Point3D(0.0, 0.0, 0.0);
			WMhs27KmsoD = Math.Max(10.0, num * 1.35);
			aFxs2uNhOSg = -60.0;
			cqUs21W8M35 = 28.0;
			upAs2GF46VN();
		}
	}

	private void upAs2GF46VN()
	{
		if (Fqos24cuf9t != null)
		{
			double num = aFxs2uNhOSg * Math.PI / 180.0;
			double num2 = cqUs21W8M35 * Math.PI / 180.0;
			double num3 = WMhs27KmsoD * Math.Cos(num2) * Math.Cos(num);
			double num4 = WMhs27KmsoD * Math.Cos(num2) * Math.Sin(num);
			double num5 = WMhs27KmsoD * Math.Sin(num2);
			Point3D position = new Point3D(egps2O3sIpc.X + num3, egps2O3sIpc.Y + num4, egps2O3sIpc.Z + num5);
			Vector3D lookDirection = new Vector3D(0.0 - num3, 0.0 - num4, 0.0 - num5);
			((ProjectionCamera)Fqos24cuf9t).Position = position;
			((ProjectionCamera)Fqos24cuf9t).LookDirection = lookDirection;
			((ProjectionCamera)Fqos24cuf9t).UpDirection = new Vector3D(0.0, 0.0, 1.0);
		}
	}

	private void byVs2hjdkmS(object sender, MouseButtonEventArgs e)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton != MouseButton.Left)
		{
			if (e.ChangedButton == MouseButton.Middle || (e.ChangedButton == MouseButton.Left && ((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)4)))
			{
				Dles2aX9aUp = true;
				eIts2qWp14J = e.GetPosition((IInputElement)Preview3DHost);
				((UIElement)Preview3DHost).CaptureMouse();
			}
		}
		else
		{
			a8Zs2g9PrP7 = true;
			eIts2qWp14J = e.GetPosition((IInputElement)Preview3DHost);
			((UIElement)Preview3DHost).CaptureMouse();
		}
	}

	private void MSys2w0gk55(object sender, MouseButtonEventArgs e)
	{
		a8Zs2g9PrP7 = false;
		Dles2aX9aUp = false;
		((UIElement)Preview3DHost).ReleaseMouseCapture();
	}

	private void Qjxs2Q2UG4u(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (a8Zs2g9PrP7)
		{
			Point position = e.GetPosition((IInputElement)Preview3DHost);
			double num = position.X - eIts2qWp14J.X;
			double num2 = position.Y - eIts2qWp14J.Y;
			eIts2qWp14J = position;
			aFxs2uNhOSg += num * 0.6;
			cqUs21W8M35 = Math.Max(5.0, Math.Min(85.0, cqUs21W8M35 + num2 * 0.6));
			upAs2GF46VN();
		}
		else if (Dles2aX9aUp)
		{
			Point position2 = e.GetPosition((IInputElement)Preview3DHost);
			double num3 = position2.X - eIts2qWp14J.X;
			double num4 = position2.Y - eIts2qWp14J.Y;
			eIts2qWp14J = position2;
			double num5 = WMhs27KmsoD * 0.002;
			double num6 = aFxs2uNhOSg * Math.PI / 180.0;
			Vector3D vector3D = new Vector3D(0.0 - Math.Sin(num6), Math.Cos(num6), 0.0);
			Vector3D vector3D2 = new Vector3D(0.0, 0.0, 1.0);
			egps2O3sIpc += vector3D * ((0.0 - num3) * num5) + vector3D2 * (num4 * num5);
			upAs2GF46VN();
		}
	}

	private void vHZs26YDRi5(object sender, MouseWheelEventArgs e)
	{
		double num = ((e.Delta <= 0) ? 1.1 : 0.9);
		WMhs27KmsoD = Math.Max(2.0, WMhs27KmsoD * num);
		upAs2GF46VN();
		e.Handled = true;
	}

	private void ASos2rPK9rR(object sender, RoutedEventArgs e)
	{
		if (DataContext is RampSlabDetailingViewModel ysmdEeH4oC1CUZlewOb2_)
		{
			g1ks2Bmgtnn(ysmdEeH4oC1CUZlewOb2_);
		}
	}

	private void yjUs2XXTr49(object sender, RoutedEventArgs e)
	{
		QmWs2v3Dgts();
	}

	private void gvWs20eNfYq(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		QmWs2v3Dgts();
	}

	private void H8Ms22R8tng(object sender, RoutedEventArgs e)
	{
		Close();
	}


	[CompilerGenerated]
	private void huos2fMxpB5()
	{
		QmWs2v3Dgts();
	}

	internal static bool CrV6RRwMoqjeloiW9JKC()
	{
		return VJBAs1wM43lHmjAbaYBG == null;
	}
}

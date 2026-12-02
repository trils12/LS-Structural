using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public partial class BeamSplicePlateDesignWindow : BaseWindow, IComponentConnector
{
	private readonly BeamSplicePlateDesignViewModel yCDxDEJRCxc;

	private readonly ExternalEvent huBxD4026EO;

	private readonly BeamSplicePlateDesignExternalEventHandler LqZxDoI5PQI;

	private readonly DispatcherTimer HgkxDk63MEa = new DispatcherTimer
	{
		Interval = TimeSpan.FromMilliseconds(100.0)
	};

	private Point bZgxDAjBDyf;

	private double KK7xDFA4DTw = 40.0;

	private double IaVxDYuJj7c = 28.0;

	private double locxDdoWwfi = 1.0;

	private Vector3D mfgxDpftUZ1 = new Vector3D(0.0, 0.0, 0.0);

	private bool E9SxDtxSe5V;

	private Point bIKxDz0Pl0t;

	private Point G0BxbVcOGOd;

	private bool JuBxbnbrKdw;

	private Point AA7xbsdqoLZ;

	private Point v8bxbHSs1Ph;

	private bool w0mxbMgtCy4;

	private static object uA68QW6MTG7IsMGrBFBm;

	public BeamSplicePlateDesignWindow(BeamSplicePlateDesignViewModel beamSplicePlateDesignViewModel_1 = null, ExternalEvent externalEvent_1 = null, BeamSplicePlateDesignExternalEventHandler beamSplicePlateDesignExternalEventHandler_1 = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		InitializeComponent();
		yCDxDEJRCxc = beamSplicePlateDesignViewModel_1 ?? new BeamSplicePlateDesignViewModel();
		huBxD4026EO = externalEvent_1;
		LqZxDoI5PQI = beamSplicePlateDesignExternalEventHandler_1;
		DataContext = yCDxDEJRCxc;
		HgkxDk63MEa.Tick += (object? sender, EventArgs e) =>
		{
			HgkxDk63MEa.Stop();
			rAyxJkBrWNZ();
		};
		BeamSplicePlateDesignViewModel beamSplicePlateDesignViewModel2 = yCDxDEJRCxc;
		beamSplicePlateDesignViewModel2.PreviewChanged = (Action)Delegate.Combine(beamSplicePlateDesignViewModel2.PreviewChanged, new Action(zH6xJofv1kZ));
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			if (PreviewHost != null)
			{
				((FrameworkElement)PreviewHost).SizeChanged += (object obj, SizeChangedEventArgs e2) =>
				{
					zH6xJofv1kZ();
				};
			}
			rAyxJkBrWNZ();
		};
		Closed += (object? sender, EventArgs e) =>
		{
			HgkxDk63MEa.Stop();
			BeamSplicePlateDesignViewModel beamSplicePlateDesignViewModel3 = yCDxDEJRCxc;
			beamSplicePlateDesignViewModel3.PreviewChanged = (Action)Delegate.Remove(beamSplicePlateDesignViewModel3.PreviewChanged, new Action(zH6xJofv1kZ));
		};
	}

	private void zH6xJofv1kZ()
	{
		HgkxDk63MEa.Stop();
		HgkxDk63MEa.Start();
	}

	private void rAyxJkBrWNZ()
	{
		if (MainViewport3D != null && yCDxDEJRCxc?.Input != null)
		{
			((Panel)DimensionOverlay)?.Children.Clear();
			double num = Math.Max(Math.Max(yCDxDEJRCxc.Input.BeamHeightMm, yCDxDEJRCxc.Input.PlateHeightMm), Math.Max(yCDxDEJRCxc.Input.PlateWidthMm, 600.0));
			double num2 = Math.Max(200.0, num) * 2.8 / locxDdoWwfi;
			double num3 = KK7xDFA4DTw * Math.PI / 180.0;
			double num4 = IaVxDYuJj7c * Math.PI / 180.0;
			Point3D point3D = new Point3D(mfgxDpftUZ1.X, mfgxDpftUZ1.Y, mfgxDpftUZ1.Z);
			Point3D point3D2 = point3D + new Vector3D(num2 * Math.Cos(num4) * Math.Cos(num3), num2 * Math.Cos(num4) * Math.Sin(num3), num2 * Math.Sin(num4));
			PerspectiveCamera perspectiveCamera = new PerspectiveCamera(point3D2, point3D - point3D2, new Vector3D(0.0, 0.0, 1.0), 45.0)
			{
				NearPlaneDistance = 1.0,
				FarPlaneDistance = num2 + num * 10.0
			};
			((Viewport3D)MainViewport3D).Camera = perspectiveCamera;
			Color color_ = Color.FromRgb(45, 62, 80);
			Color color_2 = Color.FromRgb(byte.MaxValue, 107, 74);
			Color color_3 = Color.FromRgb(60, 80, 105);
			Model3DGroup content = BeamSplice3DPreviewBuilder.wsixJcM4qJ8(yCDxDEJRCxc.Input, yCDxDEJRCxc.Result, color_, color_2, color_3);
			kDvxbLwhCtw.Content = content;
			object showDimensions = ShowDimensions;
			if (showDimensions != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensions).IsChecked == true && DimensionOverlay != null && PreviewHost != null)
			{
				double double_ = ((((FrameworkElement)PreviewHost).ActualWidth <= 10.0) ? 500.0 : ((FrameworkElement)PreviewHost).ActualWidth);
				double double_2 = ((((FrameworkElement)PreviewHost).ActualHeight <= 10.0) ? 450.0 : ((FrameworkElement)PreviewHost).ActualHeight);
				Color color_4 = RO6xDNpP8Gm("TextPrimaryBrush");
				BeamSplice3DPreviewBuilder.K69xJ3wTLv0((Canvas)DimensionOverlay, perspectiveCamera, yCDxDEJRCxc.Input, color_4, double_, double_2);
			}
			p0qxJAfAx7y();
			HxMxDUZt1X7();
		}
	}

	private void p0qxJAfAx7y()
	{
		if (SideElevationCanvas != null && yCDxDEJRCxc?.Input != null)
		{
			BeamSplice3DPreviewBuilder.HhDxJPx0cyH((Canvas)SideElevationCanvas, yCDxDEJRCxc.Input, yCDxDEJRCxc.Result, RO6xDNpP8Gm("AccentBrush"), RO6xDNpP8Gm("GoldBrush"));
		}
	}

	private void fMMxJF87SyO(object sender, SizeChangedEventArgs e)
	{
		p0qxJAfAx7y();
	}

	private void zrYxJYSwFQo(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl { SelectedIndex: 1 })
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(p0qxJAfAx7y), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	private void Y67xJdSgiH2(object sender, MouseWheelEventArgs e)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (yw8xbCanYxq != null && rCtxbiAXQd4 != null)
		{
			double scaleX = yw8xbCanYxq.ScaleX;
			double num = ((e.Delta > 0) ? 1.15 : 0.8695652173913044);
			double num2 = Math.Max(0.2, Math.Min(10.0, scaleX * num));
			Point position = e.GetPosition((IInputElement)SideElevationHost);
			double num3 = (position.X - rCtxbiAXQd4.X) / scaleX;
			double num4 = (position.Y - rCtxbiAXQd4.Y) / scaleX;
			yw8xbCanYxq.ScaleX = num2;
			yw8xbCanYxq.ScaleY = num2;
			rCtxbiAXQd4.X = position.X - num3 * num2;
			rCtxbiAXQd4.Y = position.Y - num4 * num2;
			e.Handled = true;
		}
	}

	private void N3lxJpgT9mC(object sender, MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (e.LeftButton == MouseButtonState.Pressed || e.MiddleButton == MouseButtonState.Pressed)
		{
			E9SxDtxSe5V = true;
			bIKxDz0Pl0t = e.GetPosition((IInputElement)SideElevationHost);
			G0BxbVcOGOd = new Point(rCtxbiAXQd4.X, rCtxbiAXQd4.Y);
			((UIElement)SideElevationHost).CaptureMouse();
			((FrameworkElement)SideElevationHost).Cursor = Cursors.Hand;
			e.Handled = true;
		}
	}

	private void JdAxJtHqMUa(object sender, MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (E9SxDtxSe5V)
		{
			Vector val = e.GetPosition((IInputElement)SideElevationHost) - bIKxDz0Pl0t;
			rCtxbiAXQd4.X = G0BxbVcOGOd.X + val.X;
			rCtxbiAXQd4.Y = G0BxbVcOGOd.Y + val.Y;
		}
	}

	private void o4xxJzCDtY2(object sender, MouseButtonEventArgs e)
	{
		if (E9SxDtxSe5V)
		{
			E9SxDtxSe5V = false;
			((UIElement)SideElevationHost).ReleaseMouseCapture();
			((FrameworkElement)SideElevationHost).Cursor = Cursors.Arrow;
			e.Handled = true;
		}
	}

	private void ex4xDVxfuj0(object sender, MouseEventArgs e)
	{
		E9SxDtxSe5V = false;
		((FrameworkElement)SideElevationHost).Cursor = Cursors.Arrow;
	}

	private void i1xxDn34uGl(object sender, RoutedEventArgs e)
	{
		if (yw8xbCanYxq != null && rCtxbiAXQd4 != null)
		{
			double scaleX = yw8xbCanYxq.ScaleX;
			double num = Math.Min(10.0, scaleX * 1.2);
			double num2 = ((FrameworkElement)SideElevationHost).ActualWidth / 2.0;
			double num3 = ((FrameworkElement)SideElevationHost).ActualHeight / 2.0;
			double num4 = (num2 - rCtxbiAXQd4.X) / scaleX;
			double num5 = (num3 - rCtxbiAXQd4.Y) / scaleX;
			yw8xbCanYxq.ScaleX = num;
			yw8xbCanYxq.ScaleY = num;
			rCtxbiAXQd4.X = num2 - num4 * num;
			rCtxbiAXQd4.Y = num3 - num5 * num;
		}
	}

	private void QjaxDsqVwWg(object sender, RoutedEventArgs e)
	{
		if (yw8xbCanYxq != null && rCtxbiAXQd4 != null)
		{
			double scaleX = yw8xbCanYxq.ScaleX;
			double num = Math.Max(0.2, scaleX / 1.2);
			double num2 = ((FrameworkElement)SideElevationHost).ActualWidth / 2.0;
			double num3 = ((FrameworkElement)SideElevationHost).ActualHeight / 2.0;
			double num4 = (num2 - rCtxbiAXQd4.X) / scaleX;
			double num5 = (num3 - rCtxbiAXQd4.Y) / scaleX;
			yw8xbCanYxq.ScaleX = num;
			yw8xbCanYxq.ScaleY = num;
			rCtxbiAXQd4.X = num2 - num4 * num;
			rCtxbiAXQd4.Y = num3 - num5 * num;
		}
	}

	private void QCnxDHapJE5(object sender, RoutedEventArgs e)
	{
		if (yw8xbCanYxq != null && rCtxbiAXQd4 != null)
		{
			yw8xbCanYxq.ScaleX = 1.0;
			yw8xbCanYxq.ScaleY = 1.0;
			rCtxbiAXQd4.X = 0.0;
			rCtxbiAXQd4.Y = 0.0;
		}
		p0qxJAfAx7y();
	}

	private void HxMxDUZt1X7()
	{
		if (PanelCanvas != null && yCDxDEJRCxc?.Input != null)
		{
			BeamSplice3DPreviewBuilder.J4LxJZ4Cl6s((Canvas)PanelCanvas, yCDxDEJRCxc.Input, yCDxDEJRCxc.Result, RO6xDNpP8Gm("AccentBrush"), RO6xDNpP8Gm("GoldBrush"));
		}
	}

	private void lqmxDLVHKwB(object sender, SizeChangedEventArgs e)
	{
		HxMxDUZt1X7();
	}

	private void eyyxDCEakki(object sender, MouseWheelEventArgs e)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (BIKxbe53XX1 != null && evTxblDekBK != null)
		{
			double scaleX = BIKxbe53XX1.ScaleX;
			double num = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
			double num2 = Math.Max(0.2, Math.Min(10.0, scaleX * num));
			Point position = e.GetPosition((IInputElement)PanelCanvasHost);
			double num3 = (position.X - evTxblDekBK.X) / scaleX;
			double num4 = (position.Y - evTxblDekBK.Y) / scaleX;
			BIKxbe53XX1.ScaleX = num2;
			BIKxbe53XX1.ScaleY = num2;
			evTxblDekBK.X = position.X - num3 * num2;
			evTxblDekBK.Y = position.Y - num4 * num2;
			e.Handled = true;
		}
	}

	private void M6dxDi7IsGd(object sender, MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (e.LeftButton == MouseButtonState.Pressed || e.MiddleButton == MouseButtonState.Pressed)
		{
			JuBxbnbrKdw = true;
			AA7xbsdqoLZ = e.GetPosition((IInputElement)PanelCanvasHost);
			v8bxbHSs1Ph = new Point(evTxblDekBK.X, evTxblDekBK.Y);
			((UIElement)PanelCanvasHost).CaptureMouse();
			((FrameworkElement)PanelCanvasHost).Cursor = Cursors.Hand;
			e.Handled = true;
		}
	}

	private void h0yxDeMxKGb(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (JuBxbnbrKdw)
		{
			Vector val = e.GetPosition((IInputElement)PanelCanvasHost) - AA7xbsdqoLZ;
			evTxblDekBK.X = v8bxbHSs1Ph.X + val.X;
			evTxblDekBK.Y = v8bxbHSs1Ph.Y + val.Y;
		}
	}

	private void h6lxDlBP0Kq(object sender, MouseButtonEventArgs e)
	{
		if (JuBxbnbrKdw)
		{
			JuBxbnbrKdw = false;
			((UIElement)PanelCanvasHost).ReleaseMouseCapture();
			((FrameworkElement)PanelCanvasHost).Cursor = Cursors.Arrow;
			e.Handled = true;
		}
	}

	private void xqyxDMJxA1Y(object sender, MouseEventArgs e)
	{
		JuBxbnbrKdw = false;
		((FrameworkElement)PanelCanvasHost).Cursor = Cursors.Arrow;
	}

	private void fI6xD9KvJWD(object sender, RoutedEventArgs e)
	{
		if (BIKxbe53XX1 != null && evTxblDekBK != null)
		{
			double scaleX = BIKxbe53XX1.ScaleX;
			double num = Math.Min(10.0, scaleX * 1.2);
			double num2 = ((FrameworkElement)PanelCanvasHost).ActualWidth / 2.0;
			double num3 = ((FrameworkElement)PanelCanvasHost).ActualHeight / 2.0;
			double num4 = (num2 - evTxblDekBK.X) / scaleX;
			double num5 = (num3 - evTxblDekBK.Y) / scaleX;
			BIKxbe53XX1.ScaleX = num;
			BIKxbe53XX1.ScaleY = num;
			evTxblDekBK.X = num2 - num4 * num;
			evTxblDekBK.Y = num3 - num5 * num;
		}
	}

	private void H8YxDxlcNxt(object sender, RoutedEventArgs e)
	{
		if (BIKxbe53XX1 != null && evTxblDekBK != null)
		{
			double scaleX = BIKxbe53XX1.ScaleX;
			double num = Math.Max(0.2, scaleX / 1.2);
			double num2 = ((FrameworkElement)PanelCanvasHost).ActualWidth / 2.0;
			double num3 = ((FrameworkElement)PanelCanvasHost).ActualHeight / 2.0;
			double num4 = (num2 - evTxblDekBK.X) / scaleX;
			double num5 = (num3 - evTxblDekBK.Y) / scaleX;
			BIKxbe53XX1.ScaleX = num;
			BIKxbe53XX1.ScaleY = num;
			evTxblDekBK.X = num2 - num4 * num;
			evTxblDekBK.Y = num3 - num5 * num;
		}
	}

	private void tSWxDmiDFP4(object sender, RoutedEventArgs e)
	{
		if (BIKxbe53XX1 != null && evTxblDekBK != null)
		{
			BIKxbe53XX1.ScaleX = 1.0;
			BIKxbe53XX1.ScaleY = 1.0;
			evTxblDekBK.X = 0.0;
			evTxblDekBK.Y = 0.0;
		}
		HxMxDUZt1X7();
	}

	private void EltxDjO4eXp(object sender, SelectionChangedEventArgs e)
	{
		if (!(e.Source is TabControl tabControl))
		{
			return;
		}
		if (tabControl.SelectedIndex != 0)
		{
			if (tabControl.SelectedIndex == 2)
			{
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(HxMxDUZt1X7), (DispatcherPriority)6, Array.Empty<object>());
			}
		}
		else
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(p0qxJAfAx7y), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	private Color RO6xDNpP8Gm(string string_0)
	{
		if (!(TryFindResource(string_0) is SolidColorBrush solidColorBrush))
		{
			return Colors.White;
		}
		return solidColorBrush.Color;
	}

	private void sjyxDc1MFba(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		bZgxDAjBDyf = e.GetPosition((IInputElement)PreviewHost);
		((UIElement)PreviewHost).CaptureMouse();
	}

	private void Nr6xDTySYmJ(object sender, MouseButtonEventArgs e)
	{
		((UIElement)PreviewHost).ReleaseMouseCapture();
	}

	private void sjTxD33NCEN(object sender, MouseEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!((UIElement)PreviewHost).IsMouseCaptured)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)PreviewHost);
		Vector val = position - bZgxDAjBDyf;
		bZgxDAjBDyf = position;
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			if (e.RightButton == MouseButtonState.Pressed && ((Viewport3D)MainViewport3D).Camera is PerspectiveCamera perspectiveCamera)
			{
				Vector3D vector3D = Vector3D.CrossProduct(perspectiveCamera.LookDirection, perspectiveCamera.UpDirection);
				vector3D.Normalize();
				Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, perspectiveCamera.LookDirection);
				vector3D2.Normalize();
				mfgxDpftUZ1 += (-vector3D * val.X + vector3D2 * val.Y) * perspectiveCamera.LookDirection.Length / Math.Max(200.0, ((FrameworkElement)PreviewHost).ActualHeight);
				rAyxJkBrWNZ();
			}
		}
		else
		{
			KK7xDFA4DTw -= val.X * 0.5;
			IaVxDYuJj7c = Math.Max(-85.0, Math.Min(85.0, IaVxDYuJj7c + val.Y * 0.5));
			rAyxJkBrWNZ();
		}
	}

	private void uSqxDZsFJO4(object sender, MouseWheelEventArgs e)
	{
		locxDdoWwfi = Math.Max(0.2, Math.Min(6.0, locxDdoWwfi * ((e.Delta <= 0) ? 0.8695652173913044 : 1.15)));
		rAyxJkBrWNZ();
		e.Handled = true;
	}

	private void VfyxDPRoIC2(object sender, RoutedEventArgs e)
	{
		rAyxJkBrWNZ();
	}

	private void aSTxDRmmqQS(object sender, RoutedEventArgs e)
	{
		KK7xDFA4DTw = 40.0;
		IaVxDYuJj7c = 28.0;
		locxDdoWwfi = 1.0;
		mfgxDpftUZ1 = new Vector3D(0.0, 0.0, 0.0);
		rAyxJkBrWNZ();
	}

	private byte[] sSbxDJiXWwl()
	{
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(Math.Max(1, (int)((FrameworkElement)PreviewHost).ActualWidth * 2), Math.Max(1, (int)((FrameworkElement)PreviewHost).ActualHeight * 2), 192.0, 192.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render((Visual)PreviewHost);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using MemoryStream memoryStream = new MemoryStream();
		pngBitmapEncoder.Save(memoryStream);
		return memoryStream.ToArray();
	}

	private void EXkxDDebVGt(object sender, RoutedEventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "PNG Image|*.png"
		};
		BeamSplicePlateDesignInput input = yCDxDEJRCxc.Input;
		object obj;
		if (input == null)
		{
			obj = null;
		}
		else
		{
			obj = input.BeamName;
			if (obj != null)
			{
				goto IL_002f;
			}
		}
		obj = "3D";
		goto IL_002f;
		IL_002f:
		saveFileDialog.FileName = "LienKetBanBich_" + (string?)obj + ".png";
		SaveFileDialog saveFileDialog2 = saveFileDialog;
		if (saveFileDialog2.ShowDialog(this) == true)
		{
			File.WriteAllBytes(saveFileDialog2.FileName, sSbxDJiXWwl());
			MessageBox.Show("Đã lưu ảnh 3D thành công: " + saveFileDialog2.FileName, "Thành Công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void w3vxDbrOMj0(object sender, RoutedEventArgs e)
	{
		yCDxDEJRCxc.dByxRp1kEDp();
	}

	private void TDtxDvSv3Nx(object sender, RoutedEventArgs e)
	{
		yCDxDEJRCxc.uBvxRduLiUV();
	}

	private void sfoxDBqc4OE(object sender, RoutedEventArgs e)
	{
		yCDxDEJRCxc.pjixRkSSSyn();
	}

	private void kvfxDGcJ25k(object sender, RoutedEventArgs e)
	{
		yCDxDEJRCxc.rBlxRFs0KxB();
	}

	private void GAhxDh3ITDE(object sender, RoutedEventArgs e)
	{
		yCDxDEJRCxc.FktxRgtEYLl();
	}

	private void BuVxDwCKgk2(object sender, RoutedEventArgs e)
	{
		yCDxDEJRCxc.LMdxR4IT4Bv();
	}

	private void FqOxDQ8Kb7r(object sender, RoutedEventArgs e)
	{
		yCDxDEJRCxc.YyVxRoD6dI0();
	}

	private void N6dxD6HI24Y(object sender, RoutedEventArgs e)
	{
		if (yCDxDEJRCxc?.Input?.Combos != null)
		{
			int value = yCDxDEJRCxc.Input.Combos.Count + 1;
			yCDxDEJRCxc.Input.Combos.Add(new BeamSpliceForceCombo
			{
				Name = $"ULS_{value}",
				MomentKnm = 80.0,
				AxialKn = 30.0,
				ShearKn = 20.0,
				IsSelected = true
			});
			yCDxDEJRCxc.LMdxR4IT4Bv();
		}
	}

	private void we5xDrq6ggM(object sender, RoutedEventArgs e)
	{
		if (yCDxDEJRCxc?.Input?.Combos != null && yCDxDEJRCxc.Input.Combos.Count > 1)
		{
			yCDxDEJRCxc.Input.Combos.RemoveAt(yCDxDEJRCxc.Input.Combos.Count - 1);
			yCDxDEJRCxc.LMdxR4IT4Bv();
		}
	}

	private void EJLxDXt2Nh2(object sender, RoutedEventArgs e)
	{
		if (yCDxDEJRCxc?.SelectedItem != null)
		{
			BeamSpliceReportBuilder.NYCxJD0Echf(yCDxDEJRCxc.SelectedItem, (FrameworkElement)MainViewport3D);
		}
	}

	private void pp2xD01WZSx(object sender, RoutedEventArgs e)
	{
		if (yCDxDEJRCxc?.Items != null)
		{
			BeamSpliceReportBuilder.SgexJbSRXhS(yCDxDEJRCxc.Items);
		}
	}

	private void lQNxD2Pv4Mw(object sender, RoutedEventArgs e)
	{
		if (yCDxDEJRCxc?.Result != null)
		{
			Clipboard.SetText((!string.IsNullOrEmpty(yCDxDEJRCxc.Result.FullExplanationText)) ? yCDxDEJRCxc.Result.FullExplanationText : Ek3xDfE1vQU());
			yCDxDEJRCxc.Status = "Đã sao chép toàn bộ thuyết minh tính toán vào bộ nhớ đệm (Clipboard).";
		}
	}

	private string Ek3xDfE1vQU()
	{
		if (yCDxDEJRCxc?.Result?.CheckItems == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
		handler.AppendLiteral("THUYẾT MINH KIỂM TOÁN LIÊN KẾT BẢN BÍCH DẦM - DẦM: ");
		handler.AppendFormatted(yCDxDEJRCxc.SelectedItem?.ConnectionId);
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(15, 5, stringBuilder2);
		handler.AppendLiteral("Dầm/Kèo: ");
		handler.AppendFormatted(yCDxDEJRCxc.Input?.BeamName);
		handler.AppendLiteral(" (");
		handler.AppendFormatted(yCDxDEJRCxc.Input?.BeamHeightMm, "F0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(yCDxDEJRCxc.Input?.BeamFlangeWidthMm, "F0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(yCDxDEJRCxc.Input?.BeamWebThicknessMm, "F0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(yCDxDEJRCxc.Input?.BeamFlangeThicknessMm, "F0");
		handler.AppendLiteral(")");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 5, stringBuilder2);
		handler.AppendLiteral("Độ dốc kèo: ");
		handler.AppendFormatted(yCDxDEJRCxc.Input?.BeamSlopePercent, "F1");
		handler.AppendLiteral("% | Mặt bích: ");
		handler.AppendFormatted(yCDxDEJRCxc.Input?.PlateHeightMm, "F0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(yCDxDEJRCxc.Input?.PlateWidthMm, "F0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(yCDxDEJRCxc.Input?.PlateThicknessMm, "F0");
		handler.AppendLiteral(" (Thép ");
		handler.AppendFormatted(yCDxDEJRCxc.Input?.SteelGrade);
		handler.AppendLiteral(")");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(20, 3, stringBuilder2);
		handler.AppendLiteral("Bu lông: ");
		BeamSplicePlateDesignInput input = yCDxDEJRCxc.Input;
		handler.AppendFormatted((input != null) ? new int?(input.BoltRowCount * 2) : ((int?)null));
		handler.AppendLiteral(" x M");
		handler.AppendFormatted(yCDxDEJRCxc.Input?.BoltDiameterMm, "F0");
		handler.AppendLiteral(" (Cấp ");
		handler.AppendFormatted(yCDxDEJRCxc.Input?.BoltGrade);
		handler.AppendLiteral(")");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder.AppendLine("---------------------------------------------------------------------------------");
		foreach (BeamSpliceCheckItem checkItem in yCDxDEJRCxc.Result.CheckItems)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(10, 3, stringBuilder2);
			handler.AppendLiteral("Bước ");
			handler.AppendFormatted(checkItem.Stt);
			handler.AppendLiteral(": ");
			handler.AppendFormatted(checkItem.Title);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(checkItem.StandardClause);
			handler.AppendLiteral(")");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("  Công thức: ");
			handler.AppendFormatted(checkItem.Formula);
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
			handler.AppendLiteral("  Thế số: ");
			handler.AppendFormatted(checkItem.Substitution);
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(25, 3, stringBuilder2);
			handler.AppendLiteral("  Kết quả: ");
			handler.AppendFormatted(checkItem.ResultComparison);
			handler.AppendLiteral(" => Tỷ số: ");
			handler.AppendFormatted(checkItem.RatioText);
			handler.AppendLiteral(" [");
			handler.AppendFormatted(checkItem.StateText);
			handler.AppendLiteral("]");
			stringBuilder10.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("---------------------------------------------------------------------------------");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(44, 3, stringBuilder2);
		handler.AppendLiteral("KẾT LUẬN TỔNG THỂ: ");
		handler.AppendFormatted(yCDxDEJRCxc.SelectedItem?.StatusText);
		handler.AppendLiteral(" (Max Ratio = ");
		handler.AppendFormatted(yCDxDEJRCxc.Result.MaxRatio, "P1");
		handler.AppendLiteral(" - Tổ hợp ");
		handler.AppendFormatted(yCDxDEJRCxc.Result.GovCombo);
		handler.AppendLiteral(")");
		stringBuilder11.AppendLine(ref handler);
		return stringBuilder.ToString();
	}

	private void DhfxDIDqudD(object sender, RoutedEventArgs e)
	{
		if (yCDxDEJRCxc.Input == null)
		{
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Preset JSON|*.json"
		};
		BeamSpliceConnectionItem selectedItem = yCDxDEJRCxc.SelectedItem;
		object obj;
		if (selectedItem == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedItem.ConnectionId;
			if (obj != null)
			{
				goto IL_0083;
			}
		}
		obj = "SP1";
		goto IL_0083;
		IL_0083:
		saveFileDialog.FileName = "LienKetBanBich_" + (string?)obj + ".json";
		SaveFileDialog saveFileDialog2 = saveFileDialog;
		if (saveFileDialog2.ShowDialog(this) == true)
		{
			BeamSplicePlateDesignInput value = yCDxDEJRCxc.Input.Clone();
			File.WriteAllText(saveFileDialog2.FileName, JsonConvert.SerializeObject(value, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			yCDxDEJRCxc.Status = "Đã lưu preset: " + saveFileDialog2.FileName;
		}
	}

	private void Ok7xDyNJte4(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Preset JSON|*.json"
		};
		if (openFileDialog.ShowDialog(this) != true)
		{
			return;
		}
		try
		{
			BeamSplicePlateDesignInput beamSplicePlateDesignInput = JsonConvert.DeserializeObject<BeamSplicePlateDesignInput>(File.ReadAllText(openFileDialog.FileName, Encoding.UTF8));
			if (beamSplicePlateDesignInput == null)
			{
				throw new InvalidOperationException("Preset rỗng.");
			}
			yCDxDEJRCxc.ouYxRAKG2bY(beamSplicePlateDesignInput);
			yCDxDEJRCxc.Status = "Đã nạp preset từ " + openFileDialog.FileName;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi nạp preset: " + ex.Message, "Thông Báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void MjExDSIs93y(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void UlExDWiXDTK(object sender, SelectionChangedEventArgs e)
	{
		if (sender is System.Windows.Controls.ComboBox { SelectedItem: BeamSpliceSectionPreset selectedItem } && yCDxDEJRCxc?.Input != null)
		{
			yCDxDEJRCxc.Input.BeamName = selectedItem.Name;
			yCDxDEJRCxc.Input.BeamHeightMm = selectedItem.HeightMm;
			yCDxDEJRCxc.Input.BeamFlangeWidthMm = selectedItem.FlangeWidthMm;
			yCDxDEJRCxc.Input.BeamWebThicknessMm = selectedItem.WebThicknessMm;
			yCDxDEJRCxc.Input.BeamFlangeThicknessMm = selectedItem.FlangeThicknessMm;
			yCDxDEJRCxc.Input.BeamRootRadiusMm = selectedItem.RootRadiusMm;
		}
	}

	private void JZGxD88c9dC(object sender, SelectionChangedEventArgs e)
	{
		if (sender is System.Windows.Controls.ComboBox { SelectedItem: BeamSpliceSteelPreset selectedItem } && yCDxDEJRCxc?.Input != null)
		{
			yCDxDEJRCxc.Input.SteelGrade = selectedItem.Name;
			yCDxDEJRCxc.Input.SteelFyMpa = selectedItem.FyMpa;
			yCDxDEJRCxc.Input.SteelFuMpa = selectedItem.FuMpa;
			yCDxDEJRCxc.Input.GammaM = selectedItem.GammaM;
		}
	}

	private void w9vxD5MuU8o(object sender, SelectionChangedEventArgs e)
	{
		if (sender is System.Windows.Controls.ComboBox { SelectedItem: BeamSpliceBoltGradePreset selectedItem } && yCDxDEJRCxc?.Input != null)
		{
			yCDxDEJRCxc.Input.BoltGrade = selectedItem.GradeName;
			yCDxDEJRCxc.Input.BoltFvbMpa = selectedItem.FvbMpa;
			yCDxDEJRCxc.Input.BoltFtbMpa = selectedItem.FtbMpa;
		}
	}

	private void qWqxDusQ5mA(object sender, SelectionChangedEventArgs e)
	{
		if (sender is System.Windows.Controls.ComboBox { SelectedItem: BeamSpliceBoltSizePreset selectedItem } && yCDxDEJRCxc?.Input != null)
		{
			yCDxDEJRCxc.Input.BoltDiameterMm = selectedItem.DiameterMm;
			yCDxDEJRCxc.Input.BoltGrossAreaMm2 = selectedItem.GrossAreaMm2;
			yCDxDEJRCxc.Input.BoltNetAreaMm2 = selectedItem.NetAreaMm2;
		}
	}

	private void OylxD1at3Xu(object sender, SelectionChangedEventArgs e)
	{
		if (sender is System.Windows.Controls.ComboBox { SelectedItem: BeamSpliceBoltLayoutPreset selectedItem } && yCDxDEJRCxc?.Input != null && !(selectedItem.Key == "Custom"))
		{
			yCDxDEJRCxc.s5oxRahI0gn(selectedItem.Key);
			zH6xJofv1kZ();
		}
	}

	private void EqcxD7g9kZO(object sender, RoutedEventArgs e)
	{
		if (yCDxDEJRCxc?.Input != null)
		{
			yCDxDEJRCxc.STwxRKYQpJU();
			zH6xJofv1kZ();
		}
	}

	private void xdZxDO1p0r0(object sender, RoutedEventArgs e)
	{
		if (yCDxDEJRCxc?.Input != null)
		{
			yCDxDEJRCxc.ol1xREvF8FA();
			zH6xJofv1kZ();
		}
	}


	[CompilerGenerated]
	private void HwlxDqbfpZ6(object? sender, EventArgs e)
	{
		HgkxDk63MEa.Stop();
		rAyxJkBrWNZ();
	}

	[CompilerGenerated]
	private void wlfxDghdmF3(object sender, RoutedEventArgs e)
	{
		if (PreviewHost != null)
		{
			((FrameworkElement)PreviewHost).SizeChanged += (object obj, SizeChangedEventArgs e2) =>
			{
				zH6xJofv1kZ();
			};
		}
		rAyxJkBrWNZ();
	}

	[CompilerGenerated]
	private void mclxDankkKt(object sender, SizeChangedEventArgs e)
	{
		zH6xJofv1kZ();
	}

	[CompilerGenerated]
	private void CUdxDKbLTtC(object? sender, EventArgs e)
	{
		HgkxDk63MEa.Stop();
		BeamSplicePlateDesignViewModel beamSplicePlateDesignViewModel2 = yCDxDEJRCxc;
		beamSplicePlateDesignViewModel2.PreviewChanged = (Action)Delegate.Remove(beamSplicePlateDesignViewModel2.PreviewChanged, new Action(zH6xJofv1kZ));
	}

	internal static bool IpHD9a6M3gywsMAdZhq5()
	{
		return uA68QW6MTG7IsMGrBFBm == null;
	}
}

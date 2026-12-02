using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public partial class ShearWallDetailingWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.PerspectiveCamera lRnsIIK2IbW;
	private Point sybsIbVrYgi;

	private bool tUjsIv2MpqY;

	private Point mhYsIBaTxpl;

	private bool HB8sIGqYlD2;

	private bool fYdsIhXTgAm;

	private bool QkdsIw3HLXM;

	private Point VtDsIQhUZ1y;

	private Point3D iSFsI67MfOP = new Point3D(0.0, 0.0, 0.0);

	private double OqXsIrK3xHF = 25.0;

	private double ypCsIXvybNs = -55.0;

	private double z3VsI0QfF9T = 28.0;

	private bool zbHsISlxQan;

	private static object TBlKJUw9sb54Q8O3CaHW;

	public ShearWallDetailingWindow()
	{
		InitializeComponent();
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			if (DataContext is ShearWallDetailingViewModel shearWallDetailingViewModel2)
			{
				shearWallDetailingViewModel2.TfYUsLcVZXA(((DispatcherObject)this).Dispatcher);
				shearWallDetailingViewModel2.On3DSceneNeedsUpdate += () =>
				{
					cFTsIedKZ6b();
				};
				if (!(((FrameworkElement)CanvasBorder).ActualWidth <= 100.0) && ((FrameworkElement)CanvasBorder).ActualHeight > 100.0)
				{
					shearWallDetailingViewModel2.tkPUssMephs(((FrameworkElement)CanvasBorder).ActualWidth, ((FrameworkElement)CanvasBorder).ActualHeight);
				}
				shearWallDetailingViewModel2.UpdateCanvas(refreshGridData: true);
				cFTsIedKZ6b(bool_6: true);
			}
		};
		((FrameworkElement)CanvasBorder).SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			if (((FrameworkElement)CanvasBorder).ActualWidth > 100.0 && ((FrameworkElement)CanvasBorder).ActualHeight > 100.0 && DataContext is ShearWallDetailingViewModel shearWallDetailingViewModel2)
			{
				shearWallDetailingViewModel2.tkPUssMephs(((FrameworkElement)CanvasBorder).ActualWidth, ((FrameworkElement)CanvasBorder).ActualHeight);
				shearWallDetailingViewModel2.UpdateCanvas();
			}
		};
		((FrameworkElement)ElevationCanvasBorder).SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			if (((FrameworkElement)ElevationCanvasBorder).ActualWidth > 100.0 && !(((FrameworkElement)ElevationCanvasBorder).ActualHeight <= 100.0) && DataContext is ShearWallDetailingViewModel shearWallDetailingViewModel2)
			{
				shearWallDetailingViewModel2.tkPUssMephs(((FrameworkElement)ElevationCanvasBorder).ActualWidth, ((FrameworkElement)ElevationCanvasBorder).ActualHeight);
				shearWallDetailingViewModel2.bBNUs6XmBHt();
			}
		};
	}

	private void voOsfFpBtDk(object sender, MouseWheelEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		double num = ((e.Delta <= 0) ? 0.9 : 1.1);
		Point position = e.GetPosition((IInputElement)CanvasBorder);
		double scaleX = CanvasScale.ScaleX;
		double num2 = scaleX * num;
		if (!(num2 >= 0.05))
		{
			num2 = 0.05;
		}
		if (num2 > 100.0)
		{
			num2 = 100.0;
		}
		double num3 = num2 / scaleX;
		CanvasScale.ScaleX = num2;
		CanvasScale.ScaleY = num2;
		RBnsI25LYwY.X = position.X - (position.X - RBnsI25LYwY.X) * num3;
		RBnsI25LYwY.Y = position.Y - (position.Y - RBnsI25LYwY.Y) * num3;
		e.Handled = true;
	}

	private void LEpsfYIJ06D(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right)
			{
				sybsIbVrYgi = e.GetPosition(this);
				tUjsIv2MpqY = true;
				((UIElement)CanvasBorder).CaptureMouse();
				e.Handled = true;
			}
			else if (e.ChangedButton == MouseButton.Left && DataContext is ShearWallDetailingViewModel shearWallDetailingViewModel2)
			{
				Point position = e.GetPosition((IInputElement)MainCanvas);
				shearWallDetailingViewModel2.AnWUsTYtfay(position.X, position.Y, CanvasScale.ScaleX);
			}
		}
		catch (Exception)
		{
		}
	}

	private void ttqsfdyQdpS(object sender, MouseEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (tUjsIv2MpqY)
		{
			Point position = e.GetPosition(this);
			Vector val = position - sybsIbVrYgi;
			RBnsI25LYwY.X += val.X;
			RBnsI25LYwY.Y += val.Y;
			sybsIbVrYgi = position;
		}
	}

	private void GeWsfpG58o2(object sender, MouseButtonEventArgs e)
	{
		if (tUjsIv2MpqY)
		{
			tUjsIv2MpqY = false;
			((UIElement)CanvasBorder).ReleaseMouseCapture();
			e.Handled = true;
		}
	}

	private void m5VsftuXGxL(object sender, RoutedEventArgs e)
	{
		CanvasScale.ScaleX = 1.0;
		CanvasScale.ScaleY = 1.0;
		RBnsI25LYwY.X = 0.0;
		RBnsI25LYwY.Y = 0.0;
		if (DataContext is ShearWallDetailingViewModel shearWallDetailingViewModel2)
		{
			if (!(((FrameworkElement)CanvasBorder).ActualWidth <= 100.0) && ((FrameworkElement)CanvasBorder).ActualHeight > 100.0)
			{
				shearWallDetailingViewModel2.tkPUssMephs(((FrameworkElement)CanvasBorder).ActualWidth, ((FrameworkElement)CanvasBorder).ActualHeight);
			}
			shearWallDetailingViewModel2.UpdateCanvas();
		}
	}

	private void Mo2sfzfwduZ(object sender, MouseWheelEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		double num = ((e.Delta <= 0) ? 0.9 : 1.1);
		Point position = e.GetPosition((IInputElement)ElevationCanvasBorder);
		double scaleX = ElevationScale.ScaleX;
		double num2 = scaleX * num;
		if (!(num2 >= 0.05))
		{
			num2 = 0.05;
		}
		if (num2 > 100.0)
		{
			num2 = 100.0;
		}
		double num3 = num2 / scaleX;
		ElevationScale.ScaleX = num2;
		ElevationScale.ScaleY = num2;
		e8csIflA1fA.X = position.X - (position.X - e8csIflA1fA.X) * num3;
		e8csIflA1fA.Y = position.Y - (position.Y - e8csIflA1fA.Y) * num3;
		e.Handled = true;
	}

	private void eFDsIVdxK6a(object sender, MouseButtonEventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right)
		{
			mhYsIBaTxpl = e.GetPosition(this);
			HB8sIGqYlD2 = true;
			((UIElement)ElevationCanvasBorder).CaptureMouse();
			e.Handled = true;
		}
	}

	private void bLNsInmeH9h(object sender, MouseEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (HB8sIGqYlD2)
		{
			Point position = e.GetPosition(this);
			Vector val = position - mhYsIBaTxpl;
			e8csIflA1fA.X += val.X;
			e8csIflA1fA.Y += val.Y;
			mhYsIBaTxpl = position;
		}
	}

	private void yG0sIsAYeBD(object sender, MouseButtonEventArgs e)
	{
		if (HB8sIGqYlD2)
		{
			HB8sIGqYlD2 = false;
			((UIElement)ElevationCanvasBorder).ReleaseMouseCapture();
			e.Handled = true;
		}
	}

	private void giKsIHKQRtT(object sender, RoutedEventArgs e)
	{
		ElevationScale.ScaleX = 1.0;
		ElevationScale.ScaleY = 1.0;
		e8csIflA1fA.X = 0.0;
		e8csIflA1fA.Y = 0.0;
		if (DataContext is ShearWallDetailingViewModel shearWallDetailingViewModel2)
		{
			shearWallDetailingViewModel2.bBNUs6XmBHt();
		}
	}

	private void kcFsIUOJvDg(object sender, RoutedEventArgs e)
	{
		if (DataContext is ShearWallDetailingViewModel shearWallDetailingViewModel2)
		{
			shearWallDetailingViewModel2.bBNUs6XmBHt();
		}
	}

	private void SZ2sIL35mEW(object sender, SelectionChangedEventArgs e)
	{
		if (DataContext is ShearWallDetailingViewModel shearWallDetailingViewModel2)
		{
			shearWallDetailingViewModel2.bBNUs6XmBHt();
		}
	}

	private void WvLsICtt1ie()
	{
		if (!(DataContext is ShearWallDetailingViewModel { Model: var model } shearWallDetailingViewModel2) || model?.Stories == null || !shearWallDetailingViewModel2.Model.Stories.Any())
		{
			return;
		}
		double num = 15.0;
		ShearWallStory shearWallStory2 = shearWallDetailingViewModel2.Model.Stories.FirstOrDefault();
		if (shearWallStory2 != null && shearWallStory2.Segments != null)
		{
			double val = shearWallStory2.Segments.Sum((ShearWallSegment s) => s.Length);
			double val2 = shearWallDetailingViewModel2.Model.Stories.Sum((ShearWallStory s) => (!(s.Height <= 0.0)) ? s.Height : 3600.0.UkxndTOb2wG());
			num = Math.Max(num, Math.Max(val, val2));
		}
		iSFsI67MfOP = new Point3D(0.0, 0.0, shearWallDetailingViewModel2.Model.Stories.Sum((ShearWallStory s) => (!(s.Height <= 0.0)) ? s.Height : 3600.0.UkxndTOb2wG()) * 0.4);
		OqXsIrK3xHF = Math.Max(18.0, num * 1.5);
		ypCsIXvybNs = -55.0;
		z3VsI0QfF9T = 24.0;
		bmpsIiD5mVw();
	}

	private void bmpsIiD5mVw()
	{
		if (lRnsIIK2IbW != null)
		{
			double num = ypCsIXvybNs * Math.PI / 180.0;
			double num2 = z3VsI0QfF9T * Math.PI / 180.0;
			double num3 = OqXsIrK3xHF * Math.Cos(num2) * Math.Cos(num);
			double num4 = OqXsIrK3xHF * Math.Cos(num2) * Math.Sin(num);
			double num5 = OqXsIrK3xHF * Math.Sin(num2);
			Point3D position = new Point3D(iSFsI67MfOP.X + num3, iSFsI67MfOP.Y + num4, iSFsI67MfOP.Z + num5);
			Vector3D lookDirection = new Vector3D(0.0 - num3, 0.0 - num4, 0.0 - num5);
			((ProjectionCamera)lRnsIIK2IbW).Position = position;
			((ProjectionCamera)lRnsIIK2IbW).LookDirection = lookDirection;
			((ProjectionCamera)lRnsIIK2IbW).UpDirection = new Vector3D(0.0, 0.0, 1.0);
		}
	}

	public void cFTsIedKZ6b(bool bool_6 = false)
	{
		try
		{
			if (nS6sIyLWC7u != null && DataContext is ShearWallDetailingViewModel { Model: not null } shearWallDetailingViewModel2)
			{
				Model3DGroup content = ShearWall3DPreviewBuilder.lgICygojBnZ(shearWallDetailingViewModel2.Model, shearWallDetailingViewModel2.Model.ConcreteOpacity, shearWallDetailingViewModel2.Model.ShowConcrete3D, shearWallDetailingViewModel2.Model.ShowWireframe3D, shearWallDetailingViewModel2.Model.ShowVerticalRebar3D, shearWallDetailingViewModel2.Model.ShowHorizontalRebar3D, shearWallDetailingViewModel2.Model.ShowCLinks3D);
				nS6sIyLWC7u.Content = content;
				if (bool_6)
				{
					WvLsICtt1ie();
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void gChsIlCBLeR(object sender, MouseButtonEventArgs e)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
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
					QkdsIw3HLXM = true;
					VtDsIQhUZ1y = e.GetPosition((IInputElement)Preview3DHost);
					((UIElement)Preview3DHost).CaptureMouse();
				}
			}
			else
			{
				fYdsIhXTgAm = true;
				VtDsIQhUZ1y = e.GetPosition((IInputElement)Preview3DHost);
				((UIElement)Preview3DHost).CaptureMouse();
			}
		}
		else
		{
			QkdsIw3HLXM = true;
			VtDsIQhUZ1y = e.GetPosition((IInputElement)Preview3DHost);
			((UIElement)Preview3DHost).CaptureMouse();
		}
	}

	private void DmLsIMHUwpH(object sender, MouseButtonEventArgs e)
	{
		fYdsIhXTgAm = false;
		QkdsIw3HLXM = false;
		((UIElement)Preview3DHost)?.ReleaseMouseCapture();
	}

	private void DYDsI96UHws(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (Preview3DHost != null)
		{
			Point position = e.GetPosition((IInputElement)Preview3DHost);
			Vector val = position - VtDsIQhUZ1y;
			VtDsIQhUZ1y = position;
			if (fYdsIhXTgAm)
			{
				ypCsIXvybNs += val.X * 0.45;
				z3VsI0QfF9T += val.Y * 0.35;
				z3VsI0QfF9T = Math.Max(-85.0, Math.Min(85.0, z3VsI0QfF9T));
				bmpsIiD5mVw();
			}
			else if (QkdsIw3HLXM)
			{
				double num = OqXsIrK3xHF * 0.0018;
				double num2 = ypCsIXvybNs * Math.PI / 180.0;
				Vector3D vector3D = new Vector3D(0.0 - Math.Sin(num2), Math.Cos(num2), 0.0);
				Vector3D vector3D2 = new Vector3D(0.0, 0.0, 1.0);
				iSFsI67MfOP += vector3D * ((0.0 - val.X) * num) + vector3D2 * (val.Y * num);
				bmpsIiD5mVw();
			}
		}
	}

	private void j3QsIxATZwd(object sender, MouseWheelEventArgs e)
	{
		double num = ((e.Delta <= 0) ? 1.14 : 0.88);
		OqXsIrK3xHF = Math.Max(2.0, Math.Min(300.0, OqXsIrK3xHF * num));
		bmpsIiD5mVw();
		e.Handled = true;
	}

	private void TlxsImuLrMI(object sender, RoutedEventArgs e)
	{
		WvLsICtt1ie();
	}

	private void fQlsIjbA5oh(object sender, RoutedEventArgs e)
	{
		cFTsIedKZ6b(bool_6: true);
	}

	private void trQsINekFwO(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		cFTsIedKZ6b();
	}

	private void AvrsIc5f3te(object sender, RoutedEventArgs e)
	{
		cFTsIedKZ6b();
	}

	private void GHBsITxPLpo(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl { SelectedIndex: 2 })
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				cFTsIedKZ6b(bool_6: true);
			}), (DispatcherPriority)6, Array.Empty<object>());
		}
		else if (e.Source is TabControl && ((TabControl)e.Source).SelectedIndex == 1 && DataContext is ShearWallDetailingViewModel shearWallDetailingViewModel2)
		{
			shearWallDetailingViewModel2.bBNUs6XmBHt();
		}
	}

	private void RrBsI3RhJ2W(object sender, SelectedCellsChangedEventArgs e)
	{
		try
		{
			object dataContext = DataContext;
			ShearWallDetailingViewModel Bc736W3DcAL = dataContext as ShearWallDetailingViewModel;
			if (Bc736W3DcAL == null)
			{
				return;
			}
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				try
				{
					if (DetailGrid != null)
					{
						DataGridCellInfo currentCell = DetailGrid.CurrentCell;
						if (!currentCell.IsValid || currentCell.Column == null)
						{
							Bc736W3DcAL.HighlightedZoneId = null;
						}
						else
						{
							string text = currentCell.Column.Header?.ToString();
							string highlightedZoneId = null;
							switch (text)
							{
							case "Nhịp 2":
								highlightedZoneId = "Web_1";
								break;
							case "Nhịp 1":
								highlightedZoneId = "Web_0";
								break;
							case "Nhịp 3":
								highlightedZoneId = "Web_2";
								break;
							case "Biên 3":
								highlightedZoneId = "Bd_Mid_0_Right";
								break;
							case "Biên 1":
								highlightedZoneId = "Bd_Start";
								break;
							case "Biên 4":
								highlightedZoneId = "Bd_End";
								break;
							case "Biên 2":
								highlightedZoneId = "Bd_Mid_0_Left";
								break;
							}
							Bc736W3DcAL.HighlightedZoneId = highlightedZoneId;
						}
					}
				}
				catch (Exception)
				{
				}
			}), (DispatcherPriority)4, Array.Empty<object>());
		}
		catch (Exception)
		{
		}
	}


	[CompilerGenerated]
	private void pCTsIZMUIVh(object sender, RoutedEventArgs e)
	{
		if (DataContext is ShearWallDetailingViewModel shearWallDetailingViewModel2)
		{
			shearWallDetailingViewModel2.TfYUsLcVZXA(((DispatcherObject)this).Dispatcher);
			shearWallDetailingViewModel2.On3DSceneNeedsUpdate += () =>
			{
				cFTsIedKZ6b();
			};
			if (!(((FrameworkElement)CanvasBorder).ActualWidth <= 100.0) && ((FrameworkElement)CanvasBorder).ActualHeight > 100.0)
			{
				shearWallDetailingViewModel2.tkPUssMephs(((FrameworkElement)CanvasBorder).ActualWidth, ((FrameworkElement)CanvasBorder).ActualHeight);
			}
			shearWallDetailingViewModel2.UpdateCanvas(refreshGridData: true);
			cFTsIedKZ6b(bool_6: true);
		}
	}

	[CompilerGenerated]
	private void oAusIP3ewZK()
	{
		cFTsIedKZ6b();
	}

	[CompilerGenerated]
	private void z0LsIRGvRmM(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)CanvasBorder).ActualWidth > 100.0 && ((FrameworkElement)CanvasBorder).ActualHeight > 100.0 && DataContext is ShearWallDetailingViewModel shearWallDetailingViewModel2)
		{
			shearWallDetailingViewModel2.tkPUssMephs(((FrameworkElement)CanvasBorder).ActualWidth, ((FrameworkElement)CanvasBorder).ActualHeight);
			shearWallDetailingViewModel2.UpdateCanvas();
		}
	}

	[CompilerGenerated]
	private void GJ5sIJwBhRA(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)ElevationCanvasBorder).ActualWidth > 100.0 && !(((FrameworkElement)ElevationCanvasBorder).ActualHeight <= 100.0) && DataContext is ShearWallDetailingViewModel shearWallDetailingViewModel2)
		{
			shearWallDetailingViewModel2.tkPUssMephs(((FrameworkElement)ElevationCanvasBorder).ActualWidth, ((FrameworkElement)ElevationCanvasBorder).ActualHeight);
			shearWallDetailingViewModel2.bBNUs6XmBHt();
		}
	}

	[CompilerGenerated]
	private void qYysIDKnuJR()
	{
		cFTsIedKZ6b(bool_6: true);
	}

	internal static bool bHnQ9gw9H2LaLmlBZ80Z()
	{
		return TBlKJUw9sb54Q8O3CaHW == null;
	}
}

using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace HtStructural.Addin.Unsorted;

public class Model3DViewport : Border
{
	private readonly Viewport3D r48iFuVPeDd = new Viewport3D();

	private readonly ModelVisual3D Fo5iF1Tqr5X = new ModelVisual3D();

	private readonly PerspectiveCamera iUsiF7lMjNR = new PerspectiveCamera
	{
		FieldOfView = 40.0
	};

	private Point3D EwoiFOR5Rjf = new Point3D(0.0, 0.0, 0.0);

	private double baBiFq9ElgT = -135.0;

	private double NL3iFgIxZTK = 28.0;

	private double WeFiFavMC7E = 10000.0;

	private Point NDxiFKJqcUd;

	private bool IULiFEtnS7J;

	private bool A1KiF4bSYCh;

	private Rect3D HxXiFowXnUn = Rect3D.Empty;

	private bool IGGiFkAMxfs;

	public static readonly DependencyProperty t3oiFAA1V9J;

	private static object HeMj3SQCFOiqCQl2FyDO;

	public Model3D Scene
	{
		get
		{
			return (Model3D)((DependencyObject)this).GetValue(t3oiFAA1V9J);
		}
		set
		{
			((DependencyObject)this).SetValue(t3oiFAA1V9J, (object)value);
		}
	}

	public Model3DViewport()
	{
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected Obj, but got Unknown
		ClipToBounds = true;
		Focusable = true;
		if (Background == null)
		{
			Background = Brushes.Transparent;
		}
		iUsiF7lMjNR.UpDirection = new Vector3D(0.0, 0.0, 1.0);
		iUsiF7lMjNR.NearPlaneDistance = 10.0;
		iUsiF7lMjNR.FarPlaneDistance = 10000000.0;
		r48iFuVPeDd.Camera = iUsiF7lMjNR;
		Model3DGroup content = new Model3DGroup
		{
			Children = 
			{
				(Model3D)new AmbientLight(Color.FromRgb(112, 112, 112)),
				(Model3D)new DirectionalLight(Color.FromRgb(200, 200, 200), new Vector3D(-1.0, -0.6, -1.4)),
				(Model3D)new DirectionalLight(Color.FromRgb(96, 96, 96), new Vector3D(1.0, 0.8, 0.6))
			}
		};
		r48iFuVPeDd.Children.Add(new ModelVisual3D
		{
			Content = content
		});
		r48iFuVPeDd.Children.Add(Fo5iF1Tqr5X);
		Child = r48iFuVPeDd;
		MouseDown += lkGiFfOt1SE;
		MouseUp += AxpiFI7rbiL;
		MouseMove += kdRiFys5Xc6;
		MouseWheel += BbYiFS5bY6Y;
		LostMouseCapture += (object sender, MouseEventArgs e) =>
		{
			IULiFEtnS7J = false;
			A1KiF4bSYCh = false;
		};
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			if (IGGiFkAMxfs)
			{
				rGSiFX2lXQY();
			}
		};
		IsVisibleChanged += (object sender, DependencyPropertyChangedEventArgs e) =>
		{
			if (IsVisible)
			{
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(rGSiFX2lXQY), (DispatcherPriority)6, Array.Empty<object>());
			}
		};
		Ca6iF2fRLHy();
	}

	private void uT0iFQ4e6R8(Model3D model3D_0)
	{
		Fo5iF1Tqr5X.Content = model3D_0;
		Rect3D rect3D = model3D_0?.Bounds ?? Rect3D.Empty;
		if (!rect3D.IsEmpty)
		{
			if (HxXiFowXnUn.IsEmpty || O0YiF60qipP(HxXiFowXnUn, rect3D))
			{
				rGSiFX2lXQY();
			}
			HxXiFowXnUn = rect3D;
		}
	}

	private static bool O0YiF60qipP(Rect3D rect3D_0, Rect3D rect3D_1)
	{
		double num = qfbiFrbQbT4(rect3D_0);
		double num2 = qfbiFrbQbT4(rect3D_1);
		if (num >= 1E-06)
		{
			return Math.Abs(num - num2) / num > 0.25;
		}
		return true;
	}

	private static double qfbiFrbQbT4(Rect3D rect3D_0)
	{
		return Math.Sqrt(rect3D_0.SizeX * rect3D_0.SizeX + rect3D_0.SizeY * rect3D_0.SizeY + rect3D_0.SizeZ * rect3D_0.SizeZ);
	}

	public void rGSiFX2lXQY()
	{
		Rect3D rect3D_ = Fo5iF1Tqr5X.Content?.Bounds ?? Rect3D.Empty;
		if (!rect3D_.IsEmpty)
		{
			if (!(ActualWidth < 1.0) && !(ActualHeight < 1.0))
			{
				IGGiFkAMxfs = false;
				EwoiFOR5Rjf = new Point3D(rect3D_.X + rect3D_.SizeX / 2.0, rect3D_.Y + rect3D_.SizeY / 2.0, rect3D_.Z + rect3D_.SizeZ / 2.0);
				double num = Math.Max(qfbiFrbQbT4(rect3D_) / 2.0, 100.0);
				double num2 = iUsiF7lMjNR.FieldOfView * Math.PI / 360.0;
				double val = Math.Atan(Math.Tan(num2) * ActualHeight / ActualWidth);
				WeFiFavMC7E = num / Math.Sin(Math.Min(num2, val)) * 0.92;
				Ca6iF2fRLHy();
			}
			else
			{
				IGGiFkAMxfs = true;
			}
		}
	}

	public void K7XiF08GpDe(string string_0)
	{
		switch (string_0)
		{
		case "top":
			baBiFq9ElgT = -90.0;
			NL3iFgIxZTK = 89.0;
			break;
		case "front":
			baBiFq9ElgT = -90.0;
			NL3iFgIxZTK = 0.0;
			break;
		case "side":
			baBiFq9ElgT = 0.0;
			NL3iFgIxZTK = 0.0;
			break;
		default:
			baBiFq9ElgT = -135.0;
			NL3iFgIxZTK = 28.0;
			break;
		}
		rGSiFX2lXQY();
	}

	private void Ca6iF2fRLHy()
	{
		double num = baBiFq9ElgT * Math.PI / 180.0;
		double num2 = NL3iFgIxZTK * Math.PI / 180.0;
		Vector3D vector3D = new Vector3D(Math.Cos(num2) * Math.Cos(num), Math.Cos(num2) * Math.Sin(num), Math.Sin(num2));
		Point3D point3D = EwoiFOR5Rjf + vector3D * WeFiFavMC7E;
		iUsiF7lMjNR.Position = point3D;
		iUsiF7lMjNR.LookDirection = EwoiFOR5Rjf - point3D;
		iUsiF7lMjNR.NearPlaneDistance = Math.Max(1.0, WeFiFavMC7E / 1000.0);
	}

	private void lkGiFfOt1SE(object sender, MouseButtonEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Focus();
		if (e.ChangedButton != MouseButton.Left || e.ClickCount != 2)
		{
			NDxiFKJqcUd = e.GetPosition(this);
			IULiFEtnS7J = e.ChangedButton == MouseButton.Left;
			A1KiF4bSYCh = e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right;
			if (IULiFEtnS7J || A1KiF4bSYCh)
			{
				CaptureMouse();
				e.Handled = true;
			}
		}
		else
		{
			rGSiFX2lXQY();
			e.Handled = true;
		}
	}

	private void AxpiFI7rbiL(object sender, MouseButtonEventArgs e)
	{
		if (IULiFEtnS7J || A1KiF4bSYCh)
		{
			IULiFEtnS7J = false;
			A1KiF4bSYCh = false;
			ReleaseMouseCapture();
			e.Handled = true;
		}
	}

	private void kdRiFys5Xc6(object sender, MouseEventArgs e)
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		if (!IULiFEtnS7J && !A1KiF4bSYCh)
		{
			return;
		}
		Point position = e.GetPosition(this);
		double num = position.X - NDxiFKJqcUd.X;
		double num2 = position.Y - NDxiFKJqcUd.Y;
		NDxiFKJqcUd = position;
		if (!IULiFEtnS7J)
		{
			Vector3D lookDirection = iUsiF7lMjNR.LookDirection;
			lookDirection.Normalize();
			Vector3D vector3D = Vector3D.CrossProduct(lookDirection, new Vector3D(0.0, 0.0, 1.0));
			if (vector3D.Length < 1E-06)
			{
				vector3D = new Vector3D(1.0, 0.0, 0.0);
			}
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, lookDirection);
			double num3 = Math.Max(ActualWidth, 1.0);
			double num4 = 2.0 * WeFiFavMC7E * Math.Tan(iUsiF7lMjNR.FieldOfView * Math.PI / 360.0) / num3;
			EwoiFOR5Rjf += (-vector3D * num + vector3D2 * num2) * num4;
		}
		else
		{
			baBiFq9ElgT -= num * 0.4;
			NL3iFgIxZTK = Math.Max(-89.0, Math.Min(89.0, NL3iFgIxZTK + num2 * 0.4));
		}
		Ca6iF2fRLHy();
		e.Handled = true;
	}

	private void BbYiFS5bY6Y(object sender, MouseWheelEventArgs e)
	{
		WeFiFavMC7E *= ((e.Delta <= 0) ? 1.15 : 0.87);
		WeFiFavMC7E = Math.Max(50.0, Math.Min(5000000.0, WeFiFavMC7E));
		Ca6iF2fRLHy();
		e.Handled = true;
	}

	static Model3DViewport()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		t3oiFAA1V9J = DependencyProperty.Register("Scene", typeof(Model3D), typeof(Model3DViewport), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((Model3DViewport)(object)d).uT0iFQ4e6R8((Model3D)e.NewValue);
		})));
	}

	[CompilerGenerated]
	private void X6IiFWaCp1Q(object sender, MouseEventArgs e)
	{
		IULiFEtnS7J = false;
		A1KiF4bSYCh = false;
	}

	[CompilerGenerated]
	private void nn0iF8hk898(object sender, SizeChangedEventArgs e)
	{
		if (IGGiFkAMxfs)
		{
			rGSiFX2lXQY();
		}
	}

	[CompilerGenerated]
	private void uuniF5q03nW(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (IsVisible)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(rGSiFX2lXQY), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	internal static bool Qva2dBQCYlwdZ45tNgCT()
	{
		return HeMj3SQCFOiqCQl2FyDO == null;
	}
}

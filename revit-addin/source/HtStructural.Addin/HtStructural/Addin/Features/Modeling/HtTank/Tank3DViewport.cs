using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HtStructural.Addin.Features.Modeling.HtTank.Services;

namespace HtStructural.Addin.Features.Modeling.HtTank;

public sealed class Tank3DViewport : Border
{
	private readonly Viewport3D nQ2efsnygr4 = new Viewport3D
	{
		ClipToBounds = true
	};

	private readonly PerspectiveCamera rqdefHCnU0D = new PerspectiveCamera
	{
		FieldOfView = 40.0
	};

	private readonly ModelVisual3D B7kefUMbxrW = new ModelVisual3D();

	private double aANefLHeaov = -40.0;

	private double sjRefCTdeJ1 = 28.0;

	private double hs2efiVvpT3 = 8.0;

	private Point3D CsjefeNpJn7 = new Point3D(0.0, 0.0, 0.0);

	private Point HfTefldXDlm;

	private bool fvZefMnVrw4;

	private bool yI2ef9aK20Z;

	private bool mcUefxJTCgT = true;

	private static object Mrg64LQcHKJFqnyCCQkf;

	public Tank3DViewport()
	{
		Background = new SolidColorBrush(Color.FromRgb(20, 21, 27));
		Model3DGroup content = new Model3DGroup
		{
			Children = 
			{
				(Model3D)new AmbientLight(Color.FromRgb(112, 112, 120)),
				(Model3D)new DirectionalLight(Color.FromRgb(200, 200, 208), new Vector3D(-1.0, -1.2, -1.5)),
				(Model3D)new DirectionalLight(Color.FromRgb(80, 80, 88), new Vector3D(1.0, 1.0, -0.5))
			}
		};
		nQ2efsnygr4.Children.Add(new ModelVisual3D
		{
			Content = content
		});
		nQ2efsnygr4.Children.Add(B7kefUMbxrW);
		nQ2efsnygr4.Camera = rqdefHCnU0D;
		Child = nQ2efsnygr4;
		ClipToBounds = true;
		RLae2pFmJgR();
		MouseWheel += (object sender, MouseWheelEventArgs e) =>
		{
			hs2efiVvpT3 *= ((e.Delta <= 0) ? 1.14 : 0.88);
			RLae2pFmJgR();
		};
		MouseDown += K9qe2txSXjB;
		MouseUp += (object sender, MouseButtonEventArgs e) =>
		{
			yI2ef9aK20Z = false;
			fvZefMnVrw4 = false;
			ReleaseMouseCapture();
		};
		MouseMove += CXBe2zNtQ2d;
	}

	public void qOJe2FdFMLc(IList<TankPartBox> ilist_0)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MinValue;
		double num6 = double.MinValue;
		foreach (TankPartBox item in ilist_0)
		{
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			cqJe2dstJTB(meshGeometry3D, item.X0 / 1000.0, item.Y0 / 1000.0, item.Z0 / 1000.0, item.X1 / 1000.0, item.Y1 / 1000.0, item.Z1 / 1000.0);
			GeometryModel3D value = new GeometryModel3D(meshGeometry3D, xsMe2YjTFNA(item))
			{
				BackMaterial = xsMe2YjTFNA(item)
			};
			model3DGroup.Children.Add(value);
			num = Math.Min(num, item.X0);
			num4 = Math.Max(num4, item.X1);
			num2 = Math.Min(num2, item.Y0);
			num5 = Math.Max(num5, item.Y1);
			num3 = Math.Min(num3, item.Z0);
			num6 = Math.Max(num6, item.Z1);
		}
		((Freezable)model3DGroup).Freeze();
		B7kefUMbxrW.Content = model3DGroup;
		if (ilist_0.Count > 0)
		{
			CsjefeNpJn7 = new Point3D((num + num4) / 2000.0, (num2 + num5) / 2000.0, (num3 + num6) / 2000.0);
			double num7 = Math.Max(num4 - num, Math.Max(num5 - num2, num6 - num3)) / 1000.0;
			hs2efiVvpT3 = Math.Max(2.0, num7 * 2.2);
			mcUefxJTCgT = false;
		}
		RLae2pFmJgR();
	}

	private static Material xsMe2YjTFNA(TankPartBox jray59ef1cbEJvoxesG8_0)
	{
		Color color;
		if (jray59ef1cbEJvoxesG8_0.Kind != TankPartKind.Lean)
		{
			if (jray59ef1cbEJvoxesG8_0.IsBrick)
			{
				color = Color.FromRgb(192, 105, 63);
			}
			else if (jray59ef1cbEJvoxesG8_0.Kind == TankPartKind.Roof || jray59ef1cbEJvoxesG8_0.Kind == TankPartKind.Slab)
			{
				color = Color.FromRgb(154, 168, 188);
			}
			else if (jray59ef1cbEJvoxesG8_0.Kind == TankPartKind.Beam)
			{
				color = Color.FromRgb(210, 214, 222);
			}
			else
			{
				color = ((jray59ef1cbEJvoxesG8_0.Kind == TankPartKind.Base) ? Color.FromRgb(140, 147, 168) : Color.FromRgb(180, 184, 196));
			}
		}
		else
		{
			color = Color.FromRgb(90, 94, 104);
		}
		DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(color));
		((Freezable)diffuseMaterial).Freeze();
		return diffuseMaterial;
	}

	private static void cqJe2dstJTB(MeshGeometry3D meshGeometry3D_0, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		Point3D[] array = new Point3D[8]
		{
			new Point3D(double_3, double_4, double_5),
			new Point3D(double_6, double_4, double_5),
			new Point3D(double_6, double_7, double_5),
			new Point3D(double_3, double_7, double_5),
			new Point3D(double_3, double_4, double_8),
			new Point3D(double_6, double_4, double_8),
			new Point3D(double_6, double_7, double_8),
			new Point3D(double_3, double_7, double_8)
		};
		int[][] array2 = new int[6][]
		{
			new int[4] { 0, 3, 2, 1 },
			new int[4] { 4, 5, 6, 7 },
			new int[4] { 0, 1, 5, 4 },
			new int[4] { 1, 2, 6, 5 },
			new int[4] { 2, 3, 7, 6 },
			new int[4] { 3, 0, 4, 7 }
		};
		foreach (int[] obj in array2)
		{
			int count = meshGeometry3D_0.Positions.Count;
			int[] array3 = obj;
			foreach (int num in array3)
			{
				meshGeometry3D_0.Positions.Add(array[num]);
			}
			meshGeometry3D_0.TriangleIndices.Add(count);
			meshGeometry3D_0.TriangleIndices.Add(count + 1);
			meshGeometry3D_0.TriangleIndices.Add(count + 2);
			meshGeometry3D_0.TriangleIndices.Add(count);
			meshGeometry3D_0.TriangleIndices.Add(count + 2);
			meshGeometry3D_0.TriangleIndices.Add(count + 3);
		}
	}

	private void RLae2pFmJgR()
	{
		double num = aANefLHeaov * Math.PI / 180.0;
		double num2 = sjRefCTdeJ1 * Math.PI / 180.0;
		Vector3D vector3D = new Vector3D(Math.Cos(num2) * Math.Cos(num), Math.Cos(num2) * Math.Sin(num), Math.Sin(num2));
		rqdefHCnU0D.Position = CsjefeNpJn7 + vector3D * hs2efiVvpT3;
		rqdefHCnU0D.LookDirection = -vector3D;
		rqdefHCnU0D.UpDirection = new Vector3D(0.0, 0.0, 1.0);
		rqdefHCnU0D.NearPlaneDistance = 0.05;
		rqdefHCnU0D.FarPlaneDistance = 1000.0;
	}

	private void K9qe2txSXjB(object sender, MouseButtonEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		HfTefldXDlm = e.GetPosition(this);
		if (e.ChangedButton == MouseButton.Left)
		{
			fvZefMnVrw4 = true;
		}
		else if (e.ChangedButton == MouseButton.Right || e.ChangedButton == MouseButton.Middle)
		{
			yI2ef9aK20Z = true;
		}
		if (e.ClickCount == 2)
		{
			mcUefxJTCgT = true;
		}
		CaptureMouse();
	}

	private void CXBe2zNtQ2d(object sender, MouseEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition(this);
		double num = position.X - HfTefldXDlm.X;
		double num2 = position.Y - HfTefldXDlm.Y;
		HfTefldXDlm = position;
		if (fvZefMnVrw4)
		{
			aANefLHeaov -= num * 0.4;
			sjRefCTdeJ1 = Math.Max(-89.0, Math.Min(89.0, sjRefCTdeJ1 + num2 * 0.4));
			RLae2pFmJgR();
		}
		else if (yI2ef9aK20Z)
		{
			double num3 = aANefLHeaov * Math.PI / 180.0;
			Vector3D vector3D = new Vector3D(0.0 - Math.Sin(num3), Math.Cos(num3), 0.0);
			double num4 = hs2efiVvpT3 * 0.0015;
			CsjefeNpJn7 = CsjefeNpJn7 - vector3D * num * num4 + new Vector3D(0.0, 0.0, num2 * num4);
			RLae2pFmJgR();
		}
	}

	[CompilerGenerated]
	private void wCEefV5eTQ9(object sender, MouseWheelEventArgs e)
	{
		hs2efiVvpT3 *= ((e.Delta <= 0) ? 1.14 : 0.88);
		RLae2pFmJgR();
	}

	[CompilerGenerated]
	private void kF8efnRlOxH(object sender, MouseButtonEventArgs e)
	{
		yI2ef9aK20Z = false;
		fvZefMnVrw4 = false;
		ReleaseMouseCapture();
	}

	internal static bool gIotScQcU1S4Asu5VPb1()
	{
		return Mrg64LQcHKJFqnyCCQkf == null;
	}
}

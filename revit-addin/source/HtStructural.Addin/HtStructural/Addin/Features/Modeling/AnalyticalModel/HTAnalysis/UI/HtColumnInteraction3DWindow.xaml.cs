using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtColumnInteraction3DWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.PerspectiveCamera LspNAwmkIZl;
	internal global::System.Windows.Media.Media3D.Model3DGroup paDNArw3svP;
	private readonly HTAnalysisViewModel rk9NA3mSWjP;

	private readonly ColumnInteractionCalculator T31NAZFPYvt = new ColumnInteractionCalculator();

	private Point HsGNAP5Rf6g;

	private bool kRwNARq0EYq;

	private double vu8NAJTd6MN = 240.0;

	private double LLTNAD0Xovm = -38.0;

	private double VMNNAbM6KtP = 24.0;

	private double GIbNAvtEwM1 = 1.0;

	private double dc4NABFrXKB = 0.08;

	private double c0rNAGfitfD;

	private bool SERNAhoECmx = true;

	private bool SnRNAXYuBjm;

	private static object i6E7SK6pSeZJe5llCRkK;

	public HtColumnInteraction3DWindow(HTAnalysisViewModel hTAnalysisViewModel_1)
	{
		InitializeComponent();
		rk9NA3mSWjP = hTAnalysisViewModel_1 ?? throw new ArgumentNullException("viewModel");
		DataContext = rk9NA3mSWjP;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			LmYNk48FAiq();
			mbgNkEVIcVv();
		};
	}

	private void L1VNkqQ4enL(object sender, RoutedEventArgs e)
	{
		SERNAhoECmx = !SERNAhoECmx;
		if (Txt3DMode != null)
		{
			Txt3DMode.Text = ((!SERNAhoECmx) ? "Vỏ mờ" : "Khung dây");
			Txt3DMode.Foreground = ((!SERNAhoECmx) ? new SolidColorBrush(Color.FromRgb(203, 213, 225)) : new SolidColorBrush(Color.FromRgb(56, 189, 248)));
		}
		ypKNkoI7vpx();
	}

	private void icKNkgcjudR(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void vGUNka6iLod(object sender, SelectionChangedEventArgs e)
	{
		mbgNkEVIcVv();
	}

	private void loMNkKikdd8(object sender, SelectionChangedEventArgs e)
	{
		ypKNkoI7vpx();
	}

	public void mbgNkEVIcVv()
	{
		ColumnDesignRow selectedColumnRebarResult = rk9NA3mSWjP.SelectedColumnRebarResult;
		if (selectedColumnRebarResult != null)
		{
			rk9NA3mSWjP.h9bNYu7vebv(out var concreteGrade_, out var rebarGrade_);
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
			RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
			T31NAZFPYvt.ConcreteRbMpa = concrete.Rb;
			T31NAZFPYvt.SteelRsMpa = b05F6bjIu0jYBC0XB7u3.Rs;
			T31NAZFPYvt.GammaB = rk9NA3mSWjP.ColumnGammaB;
			T31NAZFPYvt.ubBNKOhIxjv(selectedColumnRebarResult);
			ColumnCheckReportBuilder.M4kNK5HU9dm(selectedColumnRebarResult, T31NAZFPYvt, concrete.Rb, b05F6bjIu0jYBC0XB7u3.Rs, concrete.Rbt);
			if (SliderP != null && T31NAZFPYvt.N0_CompressionKN > 100.0)
			{
				((RangeBase)SliderP).Maximum = Math.Ceiling(T31NAZFPYvt.N0_CompressionKN);
				((RangeBase)SliderP).Value = Math.Max(0.0, Math.Min(selectedColumnRebarResult.AxialN, ((RangeBase)SliderP).Maximum));
			}
			ypKNkoI7vpx();
			WjcNAieYnCb();
			V6bNA99Zqao();
		}
	}

	private void LmYNk48FAiq()
	{
		if (LspNAwmkIZl != null)
		{
			double num = LLTNAD0Xovm * Math.PI / 180.0;
			double num2 = VMNNAbM6KtP * Math.PI / 180.0;
			double num3 = vu8NAJTd6MN * Math.Cos(num2) * Math.Sin(num);
			double num4 = (0.0 - vu8NAJTd6MN) * Math.Cos(num2) * Math.Cos(num);
			double num5 = vu8NAJTd6MN * Math.Sin(num2);
			((ProjectionCamera)LspNAwmkIZl).Position = new Point3D(num3, num4, num5);
			((ProjectionCamera)LspNAwmkIZl).LookDirection = new Vector3D(0.0 - num3, 0.0 - num4, 0.0 - num5);
			((ProjectionCamera)LspNAwmkIZl).UpDirection = new Vector3D(0.0, 0.0, 1.0);
		}
	}

	private void ypKNkoI7vpx()
	{
		if (rk9NA3mSWjP == null || T31NAZFPYvt == null || aDLNA6Hw5OJ == null || paDNArw3svP == null)
		{
			return;
		}
		ColumnDesignRow selectedColumnRebarResult = rk9NA3mSWjP.SelectedColumnRebarResult;
		if (selectedColumnRebarResult == null)
		{
			return;
		}
		double num = Math.Max(12.0, Math.Max(T31NAZFPYvt.Mu3_MaxKNm, T31NAZFPYvt.Mu2_MaxKNm));
		double num2 = Math.Max(100.0, T31NAZFPYvt.N0_CompressionKN - T31NAZFPYvt.Nt_TensionKN);
		c0rNAGfitfD = (T31NAZFPYvt.N0_CompressionKN + T31NAZFPYvt.Nt_TensionKN) * 0.5;
		GIbNAvtEwM1 = 40.0 / num;
		dc4NABFrXKB = 85.0 / num2;
		if (!SERNAhoECmx)
		{
			MeshGeometry3D geometry = T31NAZFPYvt.RrxNKYsKtaV(22, 32, GIbNAvtEwM1, dc4NABFrXKB, c0rNAGfitfD);
			aDLNA6Hw5OJ.Geometry = geometry;
		}
		else
		{
			aDLNA6Hw5OJ.Geometry = null;
		}
		paDNArw3svP.Children.Clear();
		double num3 = (T31NAZFPYvt.N0_CompressionKN - c0rNAGfitfD) * dc4NABFrXKB;
		double num4 = (T31NAZFPYvt.Nt_TensionKN - c0rNAGfitfD) * dc4NABFrXKB;
		double num5 = num3 * 1.15;
		WXONkkxbW4h(new Point3D(0.0, 0.0, num4 * 1.05), new Point3D(0.0, 0.0, num5), Color.FromRgb(56, 189, 248), 1.8);
		KIcNkpWVwPN(new Point3D(0.0, 0.0, num5 + 3.0), new Vector3D(0.0, 0.0, 1.0), 5.0, 1.8, Color.FromRgb(56, 189, 248));
		double num6 = (0.0 - c0rNAGfitfD) * dc4NABFrXKB;
		double num7 = num * GIbNAvtEwM1 * 1.25;
		WXONkkxbW4h(new Point3D(0.0 - num7, 0.0, num6), new Point3D(num7 * 1.08, 0.0, num6), Color.FromRgb(239, 68, 68), 1.6);
		KIcNkpWVwPN(new Point3D(num7 * 1.08 + 3.0, 0.0, num6), new Vector3D(1.0, 0.0, 0.0), 5.0, 1.8, Color.FromRgb(239, 68, 68));
		double num8 = num * GIbNAvtEwM1 * 1.25;
		WXONkkxbW4h(new Point3D(0.0, 0.0 - num8, num6), new Point3D(0.0, num8 * 1.08, num6), Color.FromRgb(16, 185, 129), 1.6);
		KIcNkpWVwPN(new Point3D(0.0, num8 * 1.08 + 3.0, num6), new Vector3D(0.0, 1.0, 0.0), 5.0, 1.8, Color.FromRgb(16, 185, 129));
		AZdNkFr5U0N(num6, num * GIbNAvtEwM1 * 0.35, Color.FromArgb(80, 148, 163, 184));
		foreach (List<Point3D> item in T31NAZFPYvt.zoONKdkT4YQ(16, 24, GIbNAvtEwM1, dc4NABFrXKB, c0rNAGfitfD))
		{
			fUxNkA7n7k0(item, Color.FromArgb(190, 56, 189, 248), 0.8);
		}
		foreach (List<Point3D> item2 in T31NAZFPYvt.Jq4NKpJ3F77(8, 32, GIbNAvtEwM1, dc4NABFrXKB, c0rNAGfitfD))
		{
			fUxNkA7n7k0(item2, Color.FromArgb(120, 56, 189, 248), 0.7);
		}
		List<Point3D> list_ = T31NAZFPYvt.nBENKzhamF2(T31NAZFPYvt.N_BalanceKN, 48, GIbNAvtEwM1, dc4NABFrXKB, c0rNAGfitfD);
		fUxNkA7n7k0(list_, Color.FromArgb(220, 250, 204, 21), 1.1);
		int num9 = ((Selector)RightTabControl)?.SelectedIndex ?? 0;
		if (num9 != 1)
		{
			if (num9 == 2)
			{
				double num10 = ((RangeBase)SliderP)?.Value ?? Math.Max(0.0, selectedColumnRebarResult.AxialN);
				List<Point3D> list_2 = T31NAZFPYvt.nBENKzhamF2(num10, 48, GIbNAvtEwM1, dc4NABFrXKB, c0rNAGfitfD);
				fUxNkA7n7k0(list_2, Color.FromRgb(52, 211, 153), 1.8);
				double double_ = (num10 - c0rNAGfitfD) * dc4NABFrXKB;
				JDpNkdM9rEN(double_, num7 * 1.05, Color.FromArgb(40, 16, 185, 129));
			}
		}
		else
		{
			double num11 = ((RangeBase)SliderTheta)?.Value ?? 45.0;
			List<Point3D> list_3 = T31NAZFPYvt.w5sNKttQ6C5(num11, 48, GIbNAvtEwM1, dc4NABFrXKB, c0rNAGfitfD);
			fUxNkA7n7k0(list_3, Color.FromRgb(251, 191, 36), 1.8);
			JOuNkYBh6kH(num11, num7 * 1.05, num4, num3, Color.FromArgb(40, 245, 158, 11));
		}
		double x = selectedColumnRebarResult.MomentMx * GIbNAvtEwM1;
		double y = selectedColumnRebarResult.MomentMy * GIbNAvtEwM1;
		double z = (selectedColumnRebarResult.AxialN - c0rNAGfitfD) * dc4NABFrXKB;
		ubbNktkUMnS(new Point3D(x, y, z), 2.2, Color.FromRgb(245, 158, 11));
		WXONkkxbW4h(new Point3D(0.0, 0.0, z), new Point3D(x, y, z), Color.FromArgb(220, 245, 158, 11), 1.1);
		WXONkkxbW4h(new Point3D(x, y, num6), new Point3D(x, y, z), Color.FromArgb(160, 203, 213, 225), 1.0);
	}

	private void WXONkkxbW4h(Point3D point3D_0, Point3D point3D_1, Color color_0, double double_6)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Vector3D vector = point3D_1 - point3D_0;
		if (vector.LengthSquared >= 1E-06)
		{
			Vector3D vector3D = Vector3D.CrossProduct(vector, new Vector3D(0.0, 0.0, 1.0));
			if (!(vector3D.LengthSquared >= 0.0001))
			{
				vector3D = Vector3D.CrossProduct(vector, new Vector3D(0.0, 1.0, 0.0));
			}
			vector3D.Normalize();
			vector3D *= double_6 * 0.35;
			meshGeometry3D.Positions.Add(point3D_0 - vector3D);
			meshGeometry3D.Positions.Add(point3D_0 + vector3D);
			meshGeometry3D.Positions.Add(point3D_1 + vector3D);
			meshGeometry3D.Positions.Add(point3D_1 - vector3D);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(2);
			DiffuseMaterial material = new DiffuseMaterial(new SolidColorBrush(color_0));
			GeometryModel3D value = new GeometryModel3D(meshGeometry3D, material);
			paDNArw3svP.Children.Add(value);
		}
	}

	private void fUxNkA7n7k0(List<Point3D> list_0, Color color_0, double double_6)
	{
		if (list_0 != null && list_0.Count >= 2)
		{
			for (int i = 0; i < list_0.Count - 1; i++)
			{
				WXONkkxbW4h(list_0[i], list_0[i + 1], color_0, double_6);
			}
		}
	}

	private void AZdNkFr5U0N(double double_6, double double_7, Color color_0)
	{
		int num = 32;
		List<Point3D> list = new List<Point3D>();
		for (int i = 0; i <= num; i++)
		{
			double num2 = Math.PI * 2.0 * (double)i / (double)num;
			list.Add(new Point3D(double_7 * Math.Cos(num2), double_7 * Math.Sin(num2), double_6));
		}
		fUxNkA7n7k0(list, color_0, 0.8);
	}

	private void JOuNkYBh6kH(double double_6, double double_7, double double_8, double double_9, Color color_0)
	{
		double num = double_6 * Math.PI / 180.0;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		Point3D value = new Point3D((0.0 - double_7) * num2, (0.0 - double_7) * num3, double_8);
		Point3D value2 = new Point3D(double_7 * num2, double_7 * num3, double_8);
		Point3D value3 = new Point3D(double_7 * num2, double_7 * num3, double_9);
		Point3D value4 = new Point3D((0.0 - double_7) * num2, (0.0 - double_7) * num3, double_9);
		MeshGeometry3D geometry = new MeshGeometry3D
		{
			Positions = { value, value2, value3, value4 },
			TriangleIndices = 
			{
				0, 1, 2, 0, 2, 3, 0, 2, 1, 0,
				3, 2
			}
		};
		DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(color_0));
		GeometryModel3D value5 = new GeometryModel3D(geometry, diffuseMaterial)
		{
			BackMaterial = diffuseMaterial
		};
		paDNArw3svP.Children.Add(value5);
	}

	private void JDpNkdM9rEN(double double_6, double double_7, Color color_0)
	{
		int num = 32;
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		meshGeometry3D.Positions.Add(new Point3D(0.0, 0.0, double_6));
		for (int i = 0; i <= num; i++)
		{
			double num2 = Math.PI * 2.0 * (double)i / (double)num;
			meshGeometry3D.Positions.Add(new Point3D(double_7 * Math.Cos(num2), double_7 * Math.Sin(num2), double_6));
		}
		for (int j = 1; j <= num; j++)
		{
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(j);
			meshGeometry3D.TriangleIndices.Add(j + 1);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(j + 1);
			meshGeometry3D.TriangleIndices.Add(j);
		}
		DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(color_0));
		GeometryModel3D value = new GeometryModel3D(meshGeometry3D, diffuseMaterial)
		{
			BackMaterial = diffuseMaterial
		};
		paDNArw3svP.Children.Add(value);
	}

	private void KIcNkpWVwPN(Point3D point3D_0, Vector3D vector3D_0, double double_6, double double_7, Color color_0)
	{
		if (vector3D_0.LengthSquared >= 1E-06)
		{
			vector3D_0.Normalize();
			Point3D point3D = point3D_0 - vector3D_0 * double_6;
			Vector3D vector3D = Vector3D.CrossProduct(vector3D_0, new Vector3D(0.0, 0.0, 1.0));
			if (!(vector3D.LengthSquared >= 0.0001))
			{
				vector3D = Vector3D.CrossProduct(vector3D_0, new Vector3D(0.0, 1.0, 0.0));
			}
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(vector3D_0, vector3D);
			vector3D2.Normalize();
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			int num = 12;
			int count = meshGeometry3D.Positions.Count;
			meshGeometry3D.Positions.Add(point3D_0);
			int count2 = meshGeometry3D.Positions.Count;
			meshGeometry3D.Positions.Add(point3D);
			int count3 = meshGeometry3D.Positions.Count;
			for (int i = 0; i < num; i++)
			{
				double num2 = Math.PI * 2.0 * (double)i / (double)num;
				Point3D value = point3D + (vector3D * Math.Cos(num2) + vector3D2 * Math.Sin(num2)) * double_7;
				meshGeometry3D.Positions.Add(value);
			}
			for (int j = 0; j < num; j++)
			{
				int num3 = (j + 1) % num;
				meshGeometry3D.TriangleIndices.Add(count);
				meshGeometry3D.TriangleIndices.Add(count3 + j);
				meshGeometry3D.TriangleIndices.Add(count3 + num3);
				meshGeometry3D.TriangleIndices.Add(count2);
				meshGeometry3D.TriangleIndices.Add(count3 + num3);
				meshGeometry3D.TriangleIndices.Add(count3 + j);
			}
			DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(color_0));
			GeometryModel3D value2 = new GeometryModel3D(meshGeometry3D, diffuseMaterial)
			{
				BackMaterial = diffuseMaterial
			};
			paDNArw3svP.Children.Add(value2);
		}
	}

	private void ubbNktkUMnS(Point3D point3D_0, double double_6, Color color_0)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		int num = 12;
		int num2 = 8;
		for (int i = 0; i <= num2; i++)
		{
			double num3 = Math.PI * (double)i / (double)num2;
			for (int j = 0; j <= num; j++)
			{
				double num4 = Math.PI * 2.0 * (double)j / (double)num;
				double x = point3D_0.X + double_6 * Math.Sin(num3) * Math.Cos(num4);
				double y = point3D_0.Y + double_6 * Math.Sin(num3) * Math.Sin(num4);
				double z = point3D_0.Z + double_6 * Math.Cos(num3);
				meshGeometry3D.Positions.Add(new Point3D(x, y, z));
			}
		}
		for (int k = 0; k < num2; k++)
		{
			for (int l = 0; l < num; l++)
			{
				int num5 = k * (num + 1) + l;
				int value = num5 + 1;
				int value2 = (k + 1) * (num + 1) + (l + 1);
				int value3 = (k + 1) * (num + 1) + l;
				meshGeometry3D.TriangleIndices.Add(num5);
				meshGeometry3D.TriangleIndices.Add(value);
				meshGeometry3D.TriangleIndices.Add(value2);
				meshGeometry3D.TriangleIndices.Add(num5);
				meshGeometry3D.TriangleIndices.Add(value2);
				meshGeometry3D.TriangleIndices.Add(value3);
			}
		}
		DiffuseMaterial material = new DiffuseMaterial(new SolidColorBrush(color_0));
		GeometryModel3D value4 = new GeometryModel3D(meshGeometry3D, material);
		paDNArw3svP.Children.Add(value4);
	}

	private void uqdNkz1OSby(object sender, MouseButtonEventArgs e)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (e.LeftButton == MouseButtonState.Pressed || e.RightButton == MouseButtonState.Pressed)
		{
			kRwNARq0EYq = true;
			IInputElement gridHost3D = (IInputElement)GridHost3D;
			IInputElement inputElement = gridHost3D ?? this;
			HsGNAP5Rf6g = e.GetPosition(inputElement);
			inputElement.CaptureMouse();
			Cursor = Cursors.SizeAll;
		}
	}

	private void HVUNAVWgg9w(object sender, MouseEventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (kRwNARq0EYq)
		{
			IInputElement gridHost3D = (IInputElement)GridHost3D;
			IInputElement relativeTo = gridHost3D ?? this;
			Point position = e.GetPosition(relativeTo);
			double num = position.X - HsGNAP5Rf6g.X;
			double num2 = position.Y - HsGNAP5Rf6g.Y;
			LLTNAD0Xovm -= num * 0.7;
			VMNNAbM6KtP += num2 * 0.7;
			VMNNAbM6KtP = Math.Max(-85.0, Math.Min(85.0, VMNNAbM6KtP));
			HsGNAP5Rf6g = position;
			LmYNk48FAiq();
		}
	}

	private void tofNAn6TycB(object sender, MouseButtonEventArgs e)
	{
		if (kRwNARq0EYq)
		{
			kRwNARq0EYq = false;
			IInputElement gridHost3D = (IInputElement)GridHost3D;
			(gridHost3D ?? this).ReleaseMouseCapture();
			Cursor = Cursors.Arrow;
		}
	}

	private void vHKNAssVnQp(object sender, MouseWheelEventArgs e)
	{
		vu8NAJTd6MN -= (double)e.Delta / 120.0 * 20.0;
		vu8NAJTd6MN = Math.Max(60.0, Math.Min(800.0, vu8NAJTd6MN));
		LmYNk48FAiq();
	}

	private void SFRNAHeGUfT(object sender, RoutedEventArgs e)
	{
		LLTNAD0Xovm = -38.0;
		VMNNAbM6KtP = 24.0;
		vu8NAJTd6MN = 240.0;
		LmYNk48FAiq();
	}

	private void EqkNAUF45kV(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (TxtThetaVal != null)
		{
			TxtThetaVal.Text = $"{((RangeBase)SliderTheta).Value:F0}°";
		}
		WjcNAieYnCb();
		object rightTabControl = RightTabControl;
		if (rightTabControl != null && ((Selector)rightTabControl).SelectedIndex == 1)
		{
			ypKNkoI7vpx();
		}
	}

	private void x0JNALsTsNw(object sender, RoutedEventArgs e)
	{
		ColumnDesignRow selectedColumnRebarResult = rk9NA3mSWjP.SelectedColumnRebarResult;
		if (selectedColumnRebarResult != null)
		{
			double x = Math.Abs(selectedColumnRebarResult.MomentMx);
			double value = Math.Atan2(Math.Abs(selectedColumnRebarResult.MomentMy), x) * 180.0 / Math.PI;
			((RangeBase)SliderTheta).Value = Math.Round(value, 0);
		}
	}

	private void Wq1NACdSMTK(object sender, SizeChangedEventArgs e)
	{
		WjcNAieYnCb();
	}

	private void WjcNAieYnCb()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11df: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1111: Unknown result type (might be due to invalid IL or missing references)
		//IL_1116: Unknown result type (might be due to invalid IL or missing references)
		//IL_1126: Unknown result type (might be due to invalid IL or missing references)
		//IL_112b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d58: Unknown result type (might be due to invalid IL or missing references)
		if (CanvasCutPM == null || !(((FrameworkElement)CanvasCutPM).ActualWidth >= 10.0) || ((FrameworkElement)CanvasCutPM).ActualHeight < 10.0)
		{
			return;
		}
		((Panel)CanvasCutPM).Children.Clear();
		ColumnDesignRow selectedColumnRebarResult = rk9NA3mSWjP.SelectedColumnRebarResult;
		if (selectedColumnRebarResult == null)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)CanvasCutPM).ActualWidth;
		double actualHeight = ((FrameworkElement)CanvasCutPM).ActualHeight;
		double jMaGI8rbAUO = 36.0;
		double num = 40.0;
		double num2 = 48.0;
		double JiOGIysUD99 = actualWidth * 0.5;
		double RJuGIWiZtiR = JiOGIysUD99 - num2;
		double LISGI1IhTFf = actualHeight - jMaGI8rbAUO - num;
		double value = ((RangeBase)SliderTheta).Value;
		List<Point> list = T31NAZFPYvt.f3VNKAFAf12(value, 80);
		double GwVGISTnm3h = 15.0;
		double GJUGI5arGRO;
		double sreGIum7J3h;
		foreach (Point item in list)
		{
			Point current = item;
			if (Math.Abs(current.X) > GwVGISTnm3h)
			{
				GwVGISTnm3h = Math.Abs(current.X);
			}

		}
		GwVGISTnm3h *= 1.35;
		GJUGI5arGRO = Math.Max(100.0, T31NAZFPYvt.N0_CompressionKN * 1.08);
		sreGIum7J3h = Math.Min(0.0, T31NAZFPYvt.Nt_TensionKN * 1.15);
		Path path = new Path
		{
			Stroke = new SolidColorBrush(Color.FromRgb(22, 32, 50)),
			StrokeThickness = 0.8
		};
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			double num3 = ((GJUGI5arGRO <= 2000.0) ? 250 : 500);
			for (double num4 = Math.Ceiling(sreGIum7J3h / num3) * num3; num4 <= GJUGI5arGRO; num4 += num3)
			{
				Point startPoint = WPHNAcPxsEu(0.0 - GwVGISTnm3h, num4);
				Point point = WPHNAcPxsEu(GwVGISTnm3h, num4);
				streamGeometryContext.BeginFigure(startPoint, isFilled: false, isClosed: false);
				streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
			}
			double num5 = ((!(GwVGISTnm3h <= 50.0)) ? 20 : 10);
			for (double num6 = num5; num6 < GwVGISTnm3h; num6 += num5)
			{
				Point startPoint2 = WPHNAcPxsEu(num6, GJUGI5arGRO);
				Point point2 = WPHNAcPxsEu(num6, sreGIum7J3h);
				streamGeometryContext.BeginFigure(startPoint2, isFilled: false, isClosed: false);
				streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
				Point startPoint3 = WPHNAcPxsEu(0.0 - num6, GJUGI5arGRO);
				Point point3 = WPHNAcPxsEu(0.0 - num6, sreGIum7J3h);
				streamGeometryContext.BeginFigure(startPoint3, isFilled: false, isClosed: false);
				streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
			}
		}
		path.Data = streamGeometry;
		((Panel)CanvasCutPM).Children.Add(path);
		Path path2 = new Path
		{
			Stroke = new SolidColorBrush(Color.FromRgb(71, 85, 105)),
			StrokeThickness = 1.4
		};
		StreamGeometry streamGeometry2 = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
		{
			Point startPoint4 = WPHNAcPxsEu(0.0, sreGIum7J3h);
			Point point4 = WPHNAcPxsEu(0.0, GJUGI5arGRO);
			streamGeometryContext2.BeginFigure(startPoint4, isFilled: false, isClosed: false);
			streamGeometryContext2.LineTo(point4, isStroked: true, isSmoothJoin: false);
			Point startPoint5 = WPHNAcPxsEu(0.0 - GwVGISTnm3h, 0.0);
			Point point5 = WPHNAcPxsEu(GwVGISTnm3h, 0.0);
			streamGeometryContext2.BeginFigure(startPoint5, isFilled: false, isClosed: false);
			streamGeometryContext2.LineTo(point5, isStroked: true, isSmoothJoin: false);
		}
		path2.Data = streamGeometry2;
		((Panel)CanvasCutPM).Children.Add(path2);
		if (list.Count > 2)
		{
			Polygon polygon = new Polygon
			{
				Stroke = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
				StrokeThickness = 1.3,
				Fill = new SolidColorBrush(Color.FromArgb(20, 56, 189, 248))
			};
			foreach (Point item2 in list)
			{
				Point current2 = item2;
				polygon.Points.Add(WPHNAcPxsEu(current2.X, current2.Y));
			}
			((Panel)CanvasCutPM).Children.Add(polygon);
		}
		Point val = WPHNAcPxsEu(0.0, T31NAZFPYvt.N0_CompressionKN);
		Point val2 = WPHNAcPxsEu(0.0, T31NAZFPYvt.Nt_TensionKN);
		syfNAjmmG8V((Canvas)CanvasCutPM, val.X, val.Y, 6.5, Color.FromRgb(56, 189, 248), Color.FromRgb(14, 165, 233));
		syfNAjmmG8V((Canvas)CanvasCutPM, val2.X, val2.Y, 6.5, Color.FromRgb(248, 113, 113), Color.FromRgb(220, 38, 38));
		qZtNAmPK5Vd((Canvas)CanvasCutPM, $"Nén đều ({T31NAZFPYvt.N0_CompressionKN:F0} kN)", val.X + 8.0, val.Y - 8.0, Brushes.DeepSkyBlue, 10.0, FontWeights.Bold);
		qZtNAmPK5Vd((Canvas)CanvasCutPM, $"Kéo đều ({T31NAZFPYvt.Nt_TensionKN:F0} kN)", val2.X + 8.0, val2.Y + 2.0, Brushes.IndianRed, 10.0, FontWeights.Bold);
		Point val3 = new Point(0.0, 0.0);
		Point val4 = new Point(0.0, 0.0);
		double num7 = 0.0;
		double num8 = 0.0;
		foreach (Point item3 in list)
		{
			Point current3 = item3;
			if (!(current3.X <= num7))
			{
				num7 = current3.X;
				val3 = current3;
			}
			if (current3.X < 0.0 - num8)
			{
				num8 = 0.0 - current3.X;
				val4 = current3;
			}
		}
		if (!(num7 <= 1.0))
		{
			Point val5 = WPHNAcPxsEu(val3.X, val3.Y);
			Point val6 = WPHNAcPxsEu(val4.X, val4.Y);
			Line element = new Line
			{
				X1 = val6.X,
				Y1 = val6.Y,
				X2 = val5.X,
				Y2 = val5.Y,
				Stroke = new SolidColorBrush(Color.FromArgb(80, 250, 204, 21)),
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
			};
			((Panel)CanvasCutPM).Children.Add(element);
			syfNAjmmG8V((Canvas)CanvasCutPM, val5.X, val5.Y, 6.0, Color.FromRgb(250, 204, 21), Color.FromRgb(217, 119, 6));
			qZtNAmPK5Vd((Canvas)CanvasCutPM, $"+Mmax = {val3.X:F1} kNm", val5.X + 8.0, val5.Y - 8.0, Brushes.Gold, 10.0, FontWeights.Bold);
			syfNAjmmG8V((Canvas)CanvasCutPM, val6.X, val6.Y, 6.0, Color.FromRgb(167, 139, 250), Color.FromRgb(139, 92, 246));
			GBONAxIbPR4((Canvas)CanvasCutPM, $"−Mmax = {Math.Abs(val4.X):F1} kNm", val6.X - 105.0, val6.Y - 8.0, Color.FromRgb(196, 181, 253), 10.0, FontWeights.Bold);
		}
		double num9 = T31NAZFPYvt.wItNKoZKfx9(value * Math.PI / 180.0, 0.0);
		if (!(num9 <= 1.0))
		{
			Point val7 = WPHNAcPxsEu(num9, 0.0);
			Point val8 = WPHNAcPxsEu(0.0 - num9, 0.0);
			syfNAjmmG8V((Canvas)CanvasCutPM, val7.X, val7.Y, 5.0, Color.FromRgb(52, 211, 153), Color.FromRgb(16, 185, 129));
			syfNAjmmG8V((Canvas)CanvasCutPM, val8.X, val8.Y, 5.0, Color.FromRgb(52, 211, 153), Color.FromRgb(16, 185, 129));
		}
		double num10 = value * Math.PI / 180.0;
		double num11 = selectedColumnRebarResult.MomentMx * Math.Cos(num10) + selectedColumnRebarResult.MomentMy * Math.Sin(num10);
		double axialN = selectedColumnRebarResult.AxialN;
		double num12 = Math.Abs(num11);
		double num13 = ((num11 < 0.0) ? (-1.0) : 1.0);
		Point val9 = WPHNAcPxsEu(0.0, 0.0);
		Point val10 = WPHNAcPxsEu(num11, axialN);
		double double_ = ((num11 < 0.0) ? (num10 + Math.PI) : num10);
		double num14 = 0.0;
		double num15 = 50.0;
		if (Math.Abs(axialN) >= 0.1)
		{
			num15 = ((!(axialN <= 0.0)) ? Math.Max(0.01, T31NAZFPYvt.N0_CompressionKN / axialN) : Math.Max(0.01, T31NAZFPYvt.Nt_TensionKN / axialN));
		}
		else
		{
			double num16 = T31NAZFPYvt.wItNKoZKfx9(double_, 0.0);
			num15 = ((num12 <= 0.01) ? 1.0 : (num16 / num12));
			num14 = num15;
		}
		if (!(num14 >= num15) && num12 > 0.01)
		{
			for (int i = 0; i < 28; i++)
			{
				double num17 = (num14 + num15) * 0.5;
				double double_2 = num17 * axialN;
				double num18 = T31NAZFPYvt.wItNKoZKfx9(double_, double_2);
				if (num17 * num12 - num18 >= 0.0)
				{
					num15 = num17;
				}
				else
				{
					num14 = num17;
				}
			}
		}
		double num19 = (num14 + num15) * 0.5;
		double num20 = num19 * num12;
		double num21 = num19 * axialN;
		Point val11 = WPHNAcPxsEu(num13 * num20, num21);
		double num22 = Math.Max(num19, 1.0) * 1.02;
		Point val12 = WPHNAcPxsEu(num13 * num22 * num12, num22 * axialN);
		Line element2 = new Line
		{
			X1 = val9.X,
			Y1 = val9.Y,
			X2 = val12.X,
			Y2 = val12.Y,
			Stroke = new SolidColorBrush(Color.FromArgb(235, 245, 158, 11)),
			StrokeThickness = 1.4,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
		};
		((Panel)CanvasCutPM).Children.Add(element2);
		Point val13 = WPHNAcPxsEu(0.0, axialN);
		Line element3 = new Line
		{
			X1 = val13.X,
			Y1 = val13.Y,
			X2 = val10.X,
			Y2 = val10.Y,
			Stroke = new SolidColorBrush(Color.FromArgb(120, 148, 163, 184)),
			StrokeThickness = 0.9,
			StrokeDashArray = new DoubleCollection { 3.0, 3.0 }
		};
		((Panel)CanvasCutPM).Children.Add(element3);
		Point val14 = WPHNAcPxsEu(num11, 0.0);
		Line element4 = new Line
		{
			X1 = val10.X,
			Y1 = val14.Y,
			X2 = val10.X,
			Y2 = val10.Y,
			Stroke = new SolidColorBrush(Color.FromArgb(120, 148, 163, 184)),
			StrokeThickness = 0.9,
			StrokeDashArray = new DoubleCollection { 3.0, 3.0 }
		};
		((Panel)CanvasCutPM).Children.Add(element4);
		syfNAjmmG8V((Canvas)CanvasCutPM, val9.X, val9.Y, 4.0, Color.FromRgb(148, 163, 184), Color.FromRgb(100, 116, 139));
		syfNAjmmG8V((Canvas)CanvasCutPM, val11.X, val11.Y, 4.5, Color.FromRgb(245, 158, 11), Color.FromRgb(217, 119, 6));
		qZtNAmPK5Vd((Canvas)CanvasCutPM, $"Cap (MR={num20:F1}, PR={num21:F0})", (num13 < 0.0) ? (val11.X - 165.0) : (val11.X + 8.0), val11.Y - 12.0, Brushes.Gold, 9.0, FontWeights.Bold);
		syfNAjmmG8V((Canvas)CanvasCutPM, val10.X, val10.Y, 5.5, Brushes.Gold.Color, Brushes.DarkOrange.Color);
		TextBlock element5 = new TextBlock
		{
			Text = $"Demand (M={num11:F1}, P={axialN:F0}) | FS(rad)={num19:F2}",
			Foreground = Brushes.Gold,
			FontSize = 9.5,
			FontWeight = FontWeights.Bold
		};
		Canvas.SetLeft(element5, (num13 < 0.0) ? (val10.X - 150.0) : (val10.X + 8.0));
		Canvas.SetTop(element5, val10.Y - 18.0);
		((Panel)CanvasCutPM).Children.Add(element5);
		object canvasCutPM = CanvasCutPM;
		double double_3 = actualWidth - num2 - 10.0;
		Point val15 = WPHNAcPxsEu(0.0, 0.0);
		qZtNAmPK5Vd((Canvas)canvasCutPM, "+Mφ (hướng θ)", double_3, val15.Y + 8.0, Brushes.DeepSkyBlue, 10.0, FontWeights.Bold);
		object canvasCutPM2 = CanvasCutPM;
		double double_4 = num2 - 35.0;
		val15 = WPHNAcPxsEu(0.0, 0.0);
		GBONAxIbPR4((Canvas)canvasCutPM2, "−Mφ (hướng θ+180°)", double_4, val15.Y + 8.0, Color.FromRgb(167, 139, 250), 10.0, FontWeights.Bold);
		qZtNAmPK5Vd((Canvas)CanvasCutPM, "P (kN)", JiOGIysUD99 + 8.0, jMaGI8rbAUO - 20.0, Brushes.LightSlateGray, 10.0, FontWeights.Bold);
		object canvasCutPM3 = CanvasCutPM;
		double double_5 = JiOGIysUD99 - 26.0;
		val15 = WPHNAcPxsEu(0.0, 0.0);
		qZtNAmPK5Vd((Canvas)canvasCutPM3, "M=0", double_5, val15.Y + 8.0, Brushes.LightSlateGray, 9.5);
	
		Point WPHNAcPxsEu(double num24, double num26)
			{
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				double num23 = JiOGIysUD99 + num24 / GwVGISTnm3h * RJuGIWiZtiR;
				double num25 = jMaGI8rbAUO + (GJUGI5arGRO - num26) / (GJUGI5arGRO - sreGIum7J3h) * LISGI1IhTFf;
				return new Point(num23, num25);
			}
	}

	private void RABNAeadviS(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (TxtPVal != null)
		{
			TxtPVal.Text = $"{((RangeBase)SliderP).Value:F0} kN";
		}
		V6bNA99Zqao();
		object rightTabControl = RightTabControl;
		if (rightTabControl != null && ((Selector)rightTabControl).SelectedIndex == 2)
		{
			ypKNkoI7vpx();
		}
	}

	private void wQtNAlmy6TG(object sender, RoutedEventArgs e)
	{
		ColumnDesignRow selectedColumnRebarResult = rk9NA3mSWjP.SelectedColumnRebarResult;
		if (selectedColumnRebarResult != null)
		{
			((RangeBase)SliderP).Value = Math.Max(0.0, Math.Min(selectedColumnRebarResult.AxialN, ((RangeBase)SliderP).Maximum));
		}
	}

	private void GNdNAMwA0Re(object sender, SizeChangedEventArgs e)
	{
		V6bNA99Zqao();
	}

	private void V6bNA99Zqao()
	{
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_0655: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		if (CanvasCutM2M3 == null || ((FrameworkElement)CanvasCutM2M3).ActualWidth < 10.0 || !(((FrameworkElement)CanvasCutM2M3).ActualHeight >= 10.0))
		{
			return;
		}
		((Panel)CanvasCutM2M3).Children.Clear();
		ColumnDesignRow selectedColumnRebarResult = rk9NA3mSWjP.SelectedColumnRebarResult;
		if (selectedColumnRebarResult == null)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)CanvasCutM2M3).ActualWidth;
		double actualHeight = ((FrameworkElement)CanvasCutM2M3).ActualHeight;
		double GafGI7fUG5b = actualWidth * 0.5;
		double AyTGIqq67kN = actualHeight * 0.5;
		double value = ((RangeBase)SliderP).Value;
		List<Point> list = T31NAZFPYvt.H0cNKFqlVoL(value);
		double num = Math.Max(25.0, T31NAZFPYvt.Mu3_MaxKNm * 1.35);
		double num2 = Math.Max(25.0, T31NAZFPYvt.Mu2_MaxKNm * 1.35);
		double IcOGIOGNLH2 = Math.Min((GafGI7fUG5b - 45.0) / num, (AyTGIqq67kN - 45.0) / num2);
		Path path = new Path
		{
			Stroke = new SolidColorBrush(Color.FromRgb(51, 65, 85)),
			StrokeThickness = 1.2
		};
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(new Point(30.0, AyTGIqq67kN), isFilled: false, isClosed: false);
			streamGeometryContext.LineTo(new Point(actualWidth - 30.0, AyTGIqq67kN), isStroked: true, isSmoothJoin: false);
			streamGeometryContext.BeginFigure(new Point(GafGI7fUG5b, actualHeight - 30.0), isFilled: false, isClosed: false);
			streamGeometryContext.LineTo(new Point(GafGI7fUG5b, 30.0), isStroked: true, isSmoothJoin: false);
		}
		path.Data = streamGeometry;
		((Panel)CanvasCutM2M3).Children.Add(path);
		if (list.Count > 1)
		{
			Polygon polygon = new Polygon
			{
				Stroke = new SolidColorBrush(Color.FromRgb(52, 211, 153)),
				StrokeThickness = 1.3,
				Fill = new SolidColorBrush(Color.FromArgb(28, 16, 185, 129))
			};
			foreach (Point item in list)
			{
				Point current = item;
				polygon.Points.Add(DflNATX4iiB(current.X, current.Y));
			}
			((Panel)CanvasCutM2M3).Children.Add(polygon);
		}
		double momentMx = selectedColumnRebarResult.MomentMx;
		double momentMy = selectedColumnRebarResult.MomentMy;
		Point val = DflNATX4iiB(momentMx, momentMy);
		Line element = new Line
		{
			X1 = GafGI7fUG5b,
			Y1 = val.Y,
			X2 = val.X,
			Y2 = val.Y,
			Stroke = new SolidColorBrush(Color.FromArgb(120, 148, 163, 184)),
			StrokeThickness = 0.9,
			StrokeDashArray = new DoubleCollection { 3.0, 3.0 }
		};
		Line element2 = new Line
		{
			X1 = val.X,
			Y1 = AyTGIqq67kN,
			X2 = val.X,
			Y2 = val.Y,
			Stroke = new SolidColorBrush(Color.FromArgb(120, 148, 163, 184)),
			StrokeThickness = 0.9,
			StrokeDashArray = new DoubleCollection { 3.0, 3.0 }
		};
		((Panel)CanvasCutM2M3).Children.Add(element);
		((Panel)CanvasCutM2M3).Children.Add(element2);
		if (!(Math.Sqrt(momentMx * momentMx + momentMy * momentMy) <= 0.05))
		{
			double num3 = Math.Atan2(momentMy, momentMx);
			double num4 = T31NAZFPYvt.wItNKoZKfx9(num3, value);
			Point val2 = DflNATX4iiB(num4 * Math.Cos(num3), num4 * Math.Sin(num3));
			Line element3 = new Line
			{
				X1 = GafGI7fUG5b,
				Y1 = AyTGIqq67kN,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = new SolidColorBrush(Color.FromArgb(220, 245, 158, 11)),
				StrokeThickness = 1.3,
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
			};
			((Panel)CanvasCutM2M3).Children.Add(element3);
			syfNAjmmG8V((Canvas)CanvasCutM2M3, val2.X, val2.Y, 4.5, Color.FromRgb(245, 158, 11), Color.FromRgb(217, 119, 6));
			qZtNAmPK5Vd((Canvas)CanvasCutM2M3, $"MRd = {num4:F1} kNm", val2.X + 6.0, val2.Y - 14.0, Brushes.Gold, 9.5, FontWeights.Bold);
		}
		syfNAjmmG8V((Canvas)CanvasCutM2M3, val.X, val.Y, 5.5, Brushes.Gold.Color, Brushes.DarkOrange.Color);
		TextBlock element4 = new TextBlock
		{
			Text = $"Demand (M3={momentMx:F1}, M2={momentMy:F1})\ntại P = {selectedColumnRebarResult.AxialN:F0} kN",
			Foreground = Brushes.Gold,
			FontSize = 9.5,
			FontWeight = FontWeights.Bold
		};
		Canvas.SetLeft(element4, val.X + 8.0);
		Canvas.SetTop(element4, val.Y - 18.0);
		((Panel)CanvasCutM2M3).Children.Add(element4);
		qZtNAmPK5Vd((Canvas)CanvasCutM2M3, "+M3 (kNm)", actualWidth - 75.0, AyTGIqq67kN + 6.0, Brushes.Red, 10.0, FontWeights.Bold);
		qZtNAmPK5Vd((Canvas)CanvasCutM2M3, "−M3", 35.0, AyTGIqq67kN + 6.0, Brushes.LightSlateGray, 9.5);
		qZtNAmPK5Vd((Canvas)CanvasCutM2M3, "+M2 (kNm)", GafGI7fUG5b + 6.0, 28.0, Brushes.LimeGreen, 10.0, FontWeights.Bold);
		qZtNAmPK5Vd((Canvas)CanvasCutM2M3, "−M2", GafGI7fUG5b + 6.0, actualHeight - 35.0, Brushes.LightSlateGray, 9.5);
		Point DflNATX4iiB(double double_6, double double_7)
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			return new Point(GafGI7fUG5b + double_6 * IcOGIOGNLH2, AyTGIqq67kN - double_7 * IcOGIOGNLH2);
		}
	}

	private void GBONAxIbPR4(Canvas canvas_0, string string_0, double double_6, double double_7, Color color_0, double double_8 = 10.0, FontWeight? nullable_0 = null)
	{
		qZtNAmPK5Vd(canvas_0, string_0, double_6, double_7, new SolidColorBrush(color_0), double_8, nullable_0);
	}

	private void qZtNAmPK5Vd(Canvas canvas_0, string string_0, double double_6, double double_7, Brush brush_0, double double_8 = 10.0, FontWeight? nullable_0 = null)
	{
		TextBlock element = new TextBlock
		{
			Text = string_0,
			Foreground = brush_0,
			FontSize = double_8,
			FontWeight = (nullable_0 ?? FontWeights.Normal)
		};
		Canvas.SetLeft(element, double_6);
		Canvas.SetTop(element, double_7);
		canvas_0.Children.Add(element);
	}

	private void syfNAjmmG8V(Canvas canvas_0, double double_6, double double_7, double double_8, Color color_0, Color color_1)
	{
		Ellipse element = new Ellipse
		{
			Width = double_8,
			Height = double_8,
			Fill = new SolidColorBrush(color_0),
			Stroke = new SolidColorBrush(color_1),
			StrokeThickness = 1.5
		};
		Canvas.SetLeft(element, double_6 - double_8 * 0.5);
		Canvas.SetTop(element, double_7 - double_8 * 0.5);
		canvas_0.Children.Add(element);
	}


	[CompilerGenerated]
	private void Y4JNANgaXwn(object sender, RoutedEventArgs e)
	{
		LmYNk48FAiq();
		mbgNkEVIcVv();
	}

	internal static bool LX0qDM6pW9wkuopuQt63()
	{
		return i6E7SK6pSeZJe5llCRkK == null;
	}
}

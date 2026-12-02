using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public static class FinPlate3DPreviewBuilder
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public double k51bRt2POfP;

		public double left;

		public double right;

		public double zDnbRz8oDNl;

		public Vector hYSbJVqRKWW;

		public double v9AbJnrAtdp;

		public double mONbJs0jcFy;

		public double top;

		public Canvas snFbJHHMLoX;

		private static _003C_003Ec__DisplayClass7_0 tKprMxf47QLv18dUywkQ;

		internal Point vyXbRAc32R2(double x, double y)
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(k51bRt2POfP / 2.0 + (x - (left + right) / 2.0) * zDnbRz8oDNl + hYSbJVqRKWW.X, v9AbJnrAtdp / 2.0 - (y - (mONbJs0jcFy + top) / 2.0) * zDnbRz8oDNl + hYSbJVqRKWW.Y);
		}

		internal void RYEbRFgCQf0(double x, double y, double xx, double yy, Brush brush, double thick = 1.0, DoubleCollection dash = null)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			Point val = vyXbRAc32R2(x, y);
			Point val2 = vyXbRAc32R2(xx, yy);
			Line line = new Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = brush,
				StrokeThickness = thick
			};
			if (dash != null)
			{
				line.StrokeDashArray = dash;
			}
			snFbJHHMLoX.Children.Add(line);
		}

		internal void Px2bRYiFQAX(double x, double y, string value, Brush brush)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			Point val = vyXbRAc32R2(x, y);
			TextBlock textBlock = new TextBlock
			{
				Text = value,
				Foreground = brush,
				FontSize = 10.5,
				FontWeight = FontWeights.SemiBold
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double x2 = val.X;
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, x2 - desiredSize.Width / 2.0);
			double y2 = val.Y;
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, y2 - desiredSize.Height / 2.0);
			snFbJHHMLoX.Children.Add(textBlock);
		}

		internal void OXQbRdSSQrY(double x, double y, double w, double h, Brush stroke, Brush fill, double op = 0.25)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Point val = vyXbRAc32R2(x, y + h);
			Rectangle element = new Rectangle
			{
				Width = w * zDnbRz8oDNl,
				Height = h * zDnbRz8oDNl,
				Stroke = stroke,
				StrokeThickness = 1.2,
				Fill = fill,
				Opacity = op
			};
			Canvas.SetLeft(element, val.X);
			Canvas.SetTop(element, val.Y);
			snFbJHHMLoX.Children.Add(element);
		}

		internal void U54bRpL2HuS(double x, double y, double vx, double vy, Brush brush)
		{
			RYEbRFgCQf0(x, y, x + vx, y + vy, brush, 2.0);
			double num = Math.Atan2(vy, vx);
			double num2 = 7.0 / zDnbRz8oDNl;
			RYEbRFgCQf0(x + vx, y + vy, x + vx - num2 * Math.Cos(num - 0.5), y + vy - num2 * Math.Sin(num - 0.5), brush, 2.0);
			RYEbRFgCQf0(x + vx, y + vy, x + vx - num2 * Math.Cos(num + 0.5), y + vy - num2 * Math.Sin(num + 0.5), brush, 2.0);
		}

		internal static bool UZyjY2f4OsDjQnRySAKe()
		{
			return tKprMxf47QLv18dUywkQ == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public double CwnbJMh1eVy;

		public double left;

		public double right;

		public double C13bJ98uZT0;

		public Vector dfNbJxbnSDj;

		public double VRNbJmFLm3u;

		public double Qi9bJjs2yXy;

		public double top;

		public Canvas a7PbJNkK58L;

		internal static _003C_003Ec__DisplayClass8_0 aCUjxIf4EJogHs0nuubi;

		internal Point IChbJLnAKJ0(double x, double y)
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(CwnbJMh1eVy / 2.0 + (x - (left + right) / 2.0) * C13bJ98uZT0 + dfNbJxbnSDj.X, VRNbJmFLm3u / 2.0 - (y - (Qi9bJjs2yXy + top) / 2.0) * C13bJ98uZT0 + dfNbJxbnSDj.Y);
		}

		internal void J2kbJCUaJQD(double x, double y, double xx, double yy, Brush brush, double thick = 1.0, DoubleCollection dash = null)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			Point val = IChbJLnAKJ0(x, y);
			Point val2 = IChbJLnAKJ0(xx, yy);
			Line line = new Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = brush,
				StrokeThickness = thick
			};
			if (dash != null)
			{
				line.StrokeDashArray = dash;
			}
			a7PbJNkK58L.Children.Add(line);
		}

		internal void w31bJiHxdO4(double x, double y, string value, Brush brush)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			Point val = IChbJLnAKJ0(x, y);
			TextBlock textBlock = new TextBlock
			{
				Text = value,
				Foreground = brush,
				FontSize = 10.5,
				FontWeight = FontWeights.SemiBold
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double x2 = val.X;
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, x2 - desiredSize.Width / 2.0);
			double y2 = val.Y;
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, y2 - desiredSize.Height / 2.0);
			a7PbJNkK58L.Children.Add(textBlock);
		}

		internal void CpabJe6isLy(double x, double y, double w, double h, Brush brush, double op = 0.25)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Point val = IChbJLnAKJ0(x, y + h);
			Rectangle element = new Rectangle
			{
				Width = w * C13bJ98uZT0,
				Height = h * C13bJ98uZT0,
				Stroke = brush,
				StrokeThickness = 1.5,
				Fill = brush,
				Opacity = op
			};
			Canvas.SetLeft(element, val.X);
			Canvas.SetTop(element, val.Y);
			a7PbJNkK58L.Children.Add(element);
		}

		internal void Fg9bJl5FQcS(double x, double y, double vx, double vy, Brush brush)
		{
			J2kbJCUaJQD(x, y, x + vx, y + vy, brush, 2.0);
			double num = Math.Atan2(vy, vx);
			double num2 = 7.0 / C13bJ98uZT0;
			J2kbJCUaJQD(x + vx, y + vy, x + vx - num2 * Math.Cos(num - 0.5), y + vy - num2 * Math.Sin(num - 0.5), brush, 2.0);
			J2kbJCUaJQD(x + vx, y + vy, x + vx - num2 * Math.Cos(num + 0.5), y + vy - num2 * Math.Sin(num + 0.5), brush, 2.0);
		}

		internal static bool GUhSKkf44sG5hpjyYkrW()
		{
			return aCUjxIf4EJogHs0nuubi == null;
		}
	}

	internal static object VowPgF69RuVxSSSQKcm7;

	private static void Box(Model3DGroup g, double x, double y, double z, double dx, double dy, double dz, Color color)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		int[] array = new int[2] { -1, 1 };
		foreach (int num in array)
		{
			int[] array2 = new int[2] { -1, 1 };
			foreach (int num2 in array2)
			{
				int[] array3 = new int[2] { -1, 1 };
				foreach (int num3 in array3)
				{
					meshGeometry3D.Positions.Add(new Point3D(x + (double)num3 * dx / 2.0, y + (double)num2 * dy / 2.0, z + (double)num * dz / 2.0));
				}
			}
		}
		array = new int[36]
		{
			0, 2, 3, 0, 3, 1, 4, 5, 7, 4,
			7, 6, 0, 1, 5, 0, 5, 4, 2, 6,
			7, 2, 7, 3, 0, 4, 6, 0, 6, 2,
			1, 3, 7, 1, 7, 5
		};
		foreach (int value in array)
		{
			meshGeometry3D.TriangleIndices.Add(value);
		}
		DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(color));
		g.Children.Add(new GeometryModel3D(meshGeometry3D, diffuseMaterial)
		{
			BackMaterial = diffuseMaterial
		});
	}

	private static void LmOxB5DjZN9(Model3DGroup model3DGroup_0, double double_0, double double_1, double double_2, double double_3, double double_4, Color color_0)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		int num = 16;
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				double num2 = Math.PI * 2.0 * (double)j / (double)num;
				meshGeometry3D.Positions.Add(new Point3D(double_0 + double_4 * Math.Cos(num2), double_1 + (double)((i != 0) ? 1 : (-1)) * double_3 / 2.0, double_2 + double_4 * Math.Sin(num2)));
			}
		}
		for (int k = 0; k < num; k++)
		{
			int num3 = (k + 1) % num;
			int[] array = new int[6]
			{
				k,
				num3,
				num3 + num,
				k,
				num3 + num,
				k + num
			};
			foreach (int value in array)
			{
				meshGeometry3D.TriangleIndices.Add(value);
			}
		}
		for (int m = 1; m < num - 1; m++)
		{
			int[] array = new int[6]
			{
				0,
				m + 1,
				m,
				num,
				num + m,
				num + m + 1
			};
			foreach (int value2 in array)
			{
				meshGeometry3D.TriangleIndices.Add(value2);
			}
		}
		DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(color_0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, diffuseMaterial)
		{
			BackMaterial = diffuseMaterial
		});
	}

	public static Model3DGroup YLbxBuRnghE(FinPlateInput finPlateInput_0, Color color_0, Color color_1, Color color_2, Color color_3)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(Color.FromRgb(125, 125, 125)));
		model3DGroup.Children.Add(new DirectionalLight(Colors.White, new Vector3D(-1.0, -2.0, -3.0)));
		if (RpExB1gLJhw(finPlateInput_0))
		{
			double x = (0.0 - finPlateInput_0.PrimaryTw) / 2.0;
			double y = (0.0 - finPlateInput_0.SecondaryTw) / 2.0;
			double num = Math.Max(320.0, finPlateInput_0.PlateB);
			Box(model3DGroup, x, 0.0, 0.0, finPlateInput_0.PrimaryTw, 400.0, finPlateInput_0.PrimaryH - 2.0 * finPlateInput_0.PrimaryTf, color_0);
			int[] array = new int[2] { -1, 1 };
			foreach (int num2 in array)
			{
				Box(model3DGroup, x, 0.0, (double)num2 * (finPlateInput_0.PrimaryH - finPlateInput_0.PrimaryTf) / 2.0, finPlateInput_0.PrimaryB, 400.0, finPlateInput_0.PrimaryTf, color_0);
			}
			double x2 = finPlateInput_0.BeamStart + num / 2.0;
			Box(model3DGroup, x2, y, finPlateInput_0.SecondaryZ, num, finPlateInput_0.SecondaryTw, finPlateInput_0.SecondaryH - 2.0 * finPlateInput_0.SecondaryTf, color_0);
			array = new int[2] { -1, 1 };
			foreach (int num3 in array)
			{
				Box(model3DGroup, x2, y, finPlateInput_0.SecondaryZ + (double)num3 * (finPlateInput_0.SecondaryH - finPlateInput_0.SecondaryTf) / 2.0, num, finPlateInput_0.SecondaryB, finPlateInput_0.SecondaryTf, color_0);
			}
			Box(model3DGroup, finPlateInput_0.PlateB / 2.0, finPlateInput_0.PlateT / 2.0, 0.0, finPlateInput_0.PlateB, finPlateInput_0.PlateT, finPlateInput_0.PlateH, color_1);
			foreach (FinPlateBoltResult item in FinPlateBoltCalculator.At4xvy5EJj0(finPlateInput_0))
			{
				LmOxB5DjZN9(model3DGroup, item.X, (finPlateInput_0.PlateT - finPlateInput_0.SecondaryTw) / 2.0, item.Y, finPlateInput_0.PlateT + finPlateInput_0.SecondaryTw + 12.0, finPlateInput_0.BoltD / 2.0, color_2);
				LmOxB5DjZN9(model3DGroup, item.X, finPlateInput_0.PlateT + 3.0, item.Y, 6.0, finPlateInput_0.BoltD * 0.85, color_2);
				LmOxB5DjZN9(model3DGroup, item.X, 0.0 - finPlateInput_0.SecondaryTw - 3.0, item.Y, 6.0, finPlateInput_0.BoltD * 0.85, color_2);
			}
			Box(model3DGroup, finPlateInput_0.WeldK / 2.0, (0.0 - finPlateInput_0.WeldK) / 2.0, 0.0, finPlateInput_0.WeldK, finPlateInput_0.WeldK, finPlateInput_0.WeldL, color_3);
			Box(model3DGroup, finPlateInput_0.WeldK / 2.0, finPlateInput_0.PlateT + finPlateInput_0.WeldK / 2.0, 0.0, finPlateInput_0.WeldK, finPlateInput_0.WeldK, finPlateInput_0.WeldL, color_3);
			return model3DGroup;
		}
		return model3DGroup;
	}

	public static bool RpExB1gLJhw(FinPlateInput finPlateInput_0)
	{
		if (finPlateInput_0 == null || !new double[14]
		{
			finPlateInput_0.PlateB, finPlateInput_0.PlateH, finPlateInput_0.PlateT, finPlateInput_0.PrimaryH, finPlateInput_0.PrimaryB, finPlateInput_0.PrimaryTw, finPlateInput_0.PrimaryTf, finPlateInput_0.SecondaryH, finPlateInput_0.SecondaryB, finPlateInput_0.SecondaryTw,
			finPlateInput_0.SecondaryTf, finPlateInput_0.WeldK, finPlateInput_0.WeldL, finPlateInput_0.BoltD
		}.All((double x) => FinPlateBoltCalculator.QrGxvI2omEJ(x) && x > 0.0 && x < 10000.0) || !FinPlateBoltCalculator.QrGxvI2omEJ(finPlateInput_0.LoadX) || !FinPlateBoltCalculator.QrGxvI2omEJ(finPlateInput_0.LoadY) || !FinPlateBoltCalculator.QrGxvI2omEJ(finPlateInput_0.SecondaryZ))
		{
			return false;
		}
		return FinPlateBoltCalculator.QrGxvI2omEJ(finPlateInput_0.BeamStart);
	}

	private static void B9txB7yuAV2(Panel panel_0, Point point_0, double double_0, double double_1, Brush brush_0, Brush brush_1)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(4.0, double_0 * 0.95 * double_1 / 2.0);
		Polygon polygon = new Polygon
		{
			Stroke = brush_0,
			StrokeThickness = 1.2,
			Fill = brush_1
		};
		for (int i = 0; i < 6; i++)
		{
			double num2 = (double)i * Math.PI / 3.0 + Math.PI / 6.0;
			polygon.Points.Add(new Point(point_0.X + num * Math.Cos(num2), point_0.Y + num * Math.Sin(num2)));
		}
		panel_0.Children.Add(polygon);
		double num3 = Math.Max(2.0, double_0 / 2.0 * double_1);
		Ellipse element = new Ellipse
		{
			Width = num3 * 2.0,
			Height = num3 * 2.0,
			Stroke = brush_0,
			StrokeThickness = 1.0,
			Fill = new SolidColorBrush(Color.FromArgb(90, 40, 45, 55))
		};
		Canvas.SetLeft(element, point_0.X - num3);
		Canvas.SetTop(element, point_0.Y - num3);
		panel_0.Children.Add(element);
		double num4 = Math.Max(2.5, num * 0.4);
		panel_0.Children.Add(new Line
		{
			X1 = point_0.X - num4,
			Y1 = point_0.Y,
			X2 = point_0.X + num4,
			Y2 = point_0.Y,
			Stroke = brush_0,
			StrokeThickness = 0.8
		});
		panel_0.Children.Add(new Line
		{
			X1 = point_0.X,
			Y1 = point_0.Y - num4,
			X2 = point_0.X,
			Y2 = point_0.Y + num4,
			Stroke = brush_0,
			StrokeThickness = 0.8
		});
	}

	private static void t3NxBOsGqtN(Panel panel_0, Func<double, double, Point> func_0, double double_0, double double_1, double double_2, string string_0, Brush brush_0, double double_3 = 0.0, double double_4 = 0.0, bool bool_0 = true)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		if (Math.Abs(double_2 - double_1) >= 0.0001)
		{
			double arg = Math.Min(double_1, double_2);
			double arg2 = Math.Max(double_1, double_2);
			Point val = func_0(arg, double_0);
			Point val2 = func_0(arg2, double_0);
			panel_0.Children.Add(new Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = brush_0,
				StrokeThickness = 0.8
			});
			double num = 3.5;
			panel_0.Children.Add(new Line
			{
				X1 = val.X - num,
				Y1 = val.Y + num,
				X2 = val.X + num,
				Y2 = val.Y - num,
				Stroke = brush_0,
				StrokeThickness = 1.2
			});
			panel_0.Children.Add(new Line
			{
				X1 = val2.X - num,
				Y1 = val2.Y + num,
				X2 = val2.X + num,
				Y2 = val2.Y - num,
				Stroke = brush_0,
				StrokeThickness = 1.2
			});
			if (bool_0)
			{
				Point val3 = func_0(arg, double_3);
				Point val4 = func_0(arg2, double_4);
				panel_0.Children.Add(new Line
				{
					X1 = val3.X,
					Y1 = val3.Y,
					X2 = val.X,
					Y2 = val.Y + (double)((val.Y <= val3.Y) ? (-3) : 3),
					Stroke = brush_0,
					StrokeThickness = 0.6,
					StrokeDashArray = new DoubleCollection { 2.0, 2.0 }
				});
				panel_0.Children.Add(new Line
				{
					X1 = val4.X,
					Y1 = val4.Y,
					X2 = val2.X,
					Y2 = val2.Y + (double)((val2.Y <= val4.Y) ? (-3) : 3),
					Stroke = brush_0,
					StrokeThickness = 0.6,
					StrokeDashArray = new DoubleCollection { 2.0, 2.0 }
				});
			}
			TextBlock textBlock = new TextBlock
			{
				Text = string_0,
				Foreground = brush_0,
				FontSize = 9.5,
				FontWeight = FontWeights.Medium
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double num2 = (val.X + val2.X) / 2.0;
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, num2 - desiredSize.Width / 2.0);
			double y = val.Y;
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, y - desiredSize.Height - 1.0);
			panel_0.Children.Add(textBlock);
		}
	}

	private static void QVHxBqOaUjE(Panel panel_0, Func<double, double, Point> func_0, double double_0, double double_1, double double_2, string string_0, Brush brush_0, double double_3 = 0.0, double double_4 = 0.0, bool bool_0 = true)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		if (Math.Abs(double_2 - double_1) >= 0.0001)
		{
			double arg = Math.Min(double_1, double_2);
			double arg2 = Math.Max(double_1, double_2);
			Point val = func_0(double_0, arg);
			Point val2 = func_0(double_0, arg2);
			panel_0.Children.Add(new Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = brush_0,
				StrokeThickness = 0.8
			});
			double num = 3.5;
			panel_0.Children.Add(new Line
			{
				X1 = val.X - num,
				Y1 = val.Y + num,
				X2 = val.X + num,
				Y2 = val.Y - num,
				Stroke = brush_0,
				StrokeThickness = 1.2
			});
			panel_0.Children.Add(new Line
			{
				X1 = val2.X - num,
				Y1 = val2.Y + num,
				X2 = val2.X + num,
				Y2 = val2.Y - num,
				Stroke = brush_0,
				StrokeThickness = 1.2
			});
			if (bool_0)
			{
				Point val3 = func_0(double_3, arg);
				Point val4 = func_0(double_4, arg2);
				panel_0.Children.Add(new Line
				{
					X1 = val3.X,
					Y1 = val3.Y,
					X2 = val.X + (double)((val.X <= val3.X) ? (-3) : 3),
					Y2 = val.Y,
					Stroke = brush_0,
					StrokeThickness = 0.6,
					StrokeDashArray = new DoubleCollection { 2.0, 2.0 }
				});
				panel_0.Children.Add(new Line
				{
					X1 = val4.X,
					Y1 = val4.Y,
					X2 = val2.X + (double)((val2.X <= val4.X) ? (-3) : 3),
					Y2 = val2.Y,
					Stroke = brush_0,
					StrokeThickness = 0.6,
					StrokeDashArray = new DoubleCollection { 2.0, 2.0 }
				});
			}
			TextBlock textBlock = new TextBlock
			{
				Text = string_0,
				Foreground = brush_0,
				FontSize = 9.5,
				FontWeight = FontWeights.Medium
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Canvas.SetLeft(textBlock, val.X + 4.0);
			double num2 = (val.Y + val2.Y) / 2.0;
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, num2 - desiredSize.Height / 2.0);
			panel_0.Children.Add(textBlock);
		}
	}

	public static void fVZxBgTf9kk(Canvas canvas_0, FinPlateInput finPlateInput_0, FinPlateComboResult finPlateComboResult_0, double double_0, double double_1, double double_2, Vector vector_0, Brush brush_0, Brush brush_1, Brush brush_2, Brush brush_3)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals172 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals172.k51bRt2POfP = double_0;
		CS_0024_003C_003E8__locals172.hYSbJVqRKWW = vector_0;
		CS_0024_003C_003E8__locals172.v9AbJnrAtdp = double_1;
		CS_0024_003C_003E8__locals172.snFbJHHMLoX = canvas_0;
		CS_0024_003C_003E8__locals172.snFbJHHMLoX.Children.Clear();
		if (!RpExB1gLJhw(finPlateInput_0) || !(CS_0024_003C_003E8__locals172.k51bRt2POfP >= 10.0) || CS_0024_003C_003E8__locals172.v9AbJnrAtdp < 10.0)
		{
			return;
		}
		CS_0024_003C_003E8__locals172.left = Math.Min(0.0 - finPlateInput_0.PrimaryB, -100.0);
		CS_0024_003C_003E8__locals172.right = Math.Max(finPlateInput_0.BeamStart + 260.0, finPlateInput_0.PlateB + 140.0);
		CS_0024_003C_003E8__locals172.mONbJs0jcFy = Math.Min((0.0 - finPlateInput_0.PrimaryH) / 2.0, finPlateInput_0.SecondaryZ - finPlateInput_0.SecondaryH / 2.0) - 90.0;
		CS_0024_003C_003E8__locals172.top = Math.Max(finPlateInput_0.PrimaryH / 2.0, finPlateInput_0.SecondaryZ + finPlateInput_0.SecondaryH / 2.0) + 90.0;
		CS_0024_003C_003E8__locals172.zDnbRz8oDNl = Math.Min(CS_0024_003C_003E8__locals172.k51bRt2POfP / (CS_0024_003C_003E8__locals172.right - CS_0024_003C_003E8__locals172.left + 40.0), CS_0024_003C_003E8__locals172.v9AbJnrAtdp / (CS_0024_003C_003E8__locals172.top - CS_0024_003C_003E8__locals172.mONbJs0jcFy + 40.0)) * double_2;
		CS_0024_003C_003E8__locals172.OXQbRdSSQrY(0.0 - finPlateInput_0.PrimaryTw, (0.0 - finPlateInput_0.PrimaryH) / 2.0 + finPlateInput_0.PrimaryTf, finPlateInput_0.PrimaryTw, finPlateInput_0.PrimaryH - 2.0 * finPlateInput_0.PrimaryTf, brush_0, brush_0);
		double x = (0.0 - finPlateInput_0.PrimaryTw) / 2.0 - finPlateInput_0.PrimaryB / 2.0;
		CS_0024_003C_003E8__locals172.OXQbRdSSQrY(x, finPlateInput_0.PrimaryH / 2.0 - finPlateInput_0.PrimaryTf, finPlateInput_0.PrimaryB, finPlateInput_0.PrimaryTf, brush_0, brush_0, 0.35);
		CS_0024_003C_003E8__locals172.OXQbRdSSQrY(x, (0.0 - finPlateInput_0.PrimaryH) / 2.0, finPlateInput_0.PrimaryB, finPlateInput_0.PrimaryTf, brush_0, brush_0, 0.35);
		CS_0024_003C_003E8__locals172.RYEbRFgCQf0((0.0 - finPlateInput_0.PrimaryTw) / 2.0, (0.0 - finPlateInput_0.PrimaryH) / 2.0 - 12.0, (0.0 - finPlateInput_0.PrimaryTw) / 2.0, finPlateInput_0.PrimaryH / 2.0 + 12.0, brush_0, 0.8, new DoubleCollection { 6.0, 3.0, 2.0, 3.0 });
		CS_0024_003C_003E8__locals172.Px2bRYiFQAX((0.0 - finPlateInput_0.PrimaryTw) / 2.0, finPlateInput_0.PrimaryH / 2.0 + 15.0, "Dầm chính: " + finPlateInput_0.PrimaryName, brush_3);
		double num = finPlateInput_0.SecondaryZ - finPlateInput_0.SecondaryH / 2.0;
		double num2 = finPlateInput_0.SecondaryZ + finPlateInput_0.SecondaryH / 2.0;
		double num3 = 220.0;
		double num4 = (0.0 - finPlateInput_0.PrimaryTw) / 2.0 + finPlateInput_0.PrimaryB / 2.0;
		bool flag;
		double num5 = ((flag = num2 >= finPlateInput_0.PrimaryH / 2.0 - finPlateInput_0.PrimaryTf - 5.0) ? Math.Max(num4 + 12.0, finPlateInput_0.BeamStart + 35.0) : finPlateInput_0.BeamStart);
		double num6 = ((!flag) ? 0.0 : Math.Max(finPlateInput_0.PrimaryTf + 12.0, 30.0));
		double num7 = finPlateInput_0.BeamStart + num3;
		if (!flag)
		{
			CS_0024_003C_003E8__locals172.OXQbRdSSQrY(finPlateInput_0.BeamStart, num2 - finPlateInput_0.SecondaryTf, num3, finPlateInput_0.SecondaryTf, brush_0, brush_0, 0.4);
			CS_0024_003C_003E8__locals172.OXQbRdSSQrY(finPlateInput_0.BeamStart, num + finPlateInput_0.SecondaryTf, num3, finPlateInput_0.SecondaryH - 2.0 * finPlateInput_0.SecondaryTf, brush_0, brush_0, 0.18);
		}
		else
		{
			CS_0024_003C_003E8__locals172.OXQbRdSSQrY(num5, num2 - finPlateInput_0.SecondaryTf, num7 - num5, finPlateInput_0.SecondaryTf, brush_0, brush_0, 0.4);
			CS_0024_003C_003E8__locals172.OXQbRdSSQrY(finPlateInput_0.BeamStart, num + finPlateInput_0.SecondaryTf, num5 - finPlateInput_0.BeamStart, finPlateInput_0.SecondaryH - 2.0 * finPlateInput_0.SecondaryTf - num6, brush_0, brush_0, 0.18);
			CS_0024_003C_003E8__locals172.OXQbRdSSQrY(num5, num + finPlateInput_0.SecondaryTf, num7 - num5, finPlateInput_0.SecondaryH - 2.0 * finPlateInput_0.SecondaryTf, brush_0, brush_0, 0.18);
			CS_0024_003C_003E8__locals172.RYEbRFgCQf0(finPlateInput_0.BeamStart, num2 - num6, num5, num2 - num6, brush_0, 1.2);
			CS_0024_003C_003E8__locals172.RYEbRFgCQf0(num5, num2 - num6, num5, num2, brush_0, 1.2);
		}
		CS_0024_003C_003E8__locals172.OXQbRdSSQrY(finPlateInput_0.BeamStart, num, num3, finPlateInput_0.SecondaryTf, brush_0, brush_0, 0.4);
		CS_0024_003C_003E8__locals172.RYEbRFgCQf0(num7, num - 8.0, num7 - 6.0, (num + num2) / 2.0 - 10.0, brush_0, 1.2);
		CS_0024_003C_003E8__locals172.RYEbRFgCQf0(num7 - 6.0, (num + num2) / 2.0 - 10.0, num7 + 6.0, (num + num2) / 2.0 + 10.0, brush_0, 1.2);
		CS_0024_003C_003E8__locals172.RYEbRFgCQf0(num7 + 6.0, (num + num2) / 2.0 + 10.0, num7, num2 + 8.0, brush_0, 1.2);
		CS_0024_003C_003E8__locals172.Px2bRYiFQAX(finPlateInput_0.BeamStart + num3 / 2.0, ((!flag) ? num2 : (num2 - num6)) + 14.0, "Dầm phụ: " + finPlateInput_0.SecondaryName, brush_3);
		CS_0024_003C_003E8__locals172.OXQbRdSSQrY(0.0, (0.0 - finPlateInput_0.PlateH) / 2.0, finPlateInput_0.PlateB, finPlateInput_0.PlateH, brush_1, brush_1, 0.32);
		CS_0024_003C_003E8__locals172.RYEbRFgCQf0(0.0, (0.0 - finPlateInput_0.WeldL) / 2.0, 0.0, finPlateInput_0.WeldL / 2.0, brush_2, 4.0);
		CS_0024_003C_003E8__locals172.RYEbRFgCQf0(-5.0, finPlateInput_0.WeldL / 2.0, 5.0, finPlateInput_0.WeldL / 2.0, brush_2, 1.5);
		CS_0024_003C_003E8__locals172.RYEbRFgCQf0(-5.0, (0.0 - finPlateInput_0.WeldL) / 2.0, 5.0, (0.0 - finPlateInput_0.WeldL) / 2.0, brush_2, 1.5);
		CS_0024_003C_003E8__locals172.Px2bRYiFQAX(-25.0, 0.0, $"2▲ {finPlateInput_0.WeldK:0.#}", brush_2);
		List<FinPlateBoltResult> list = FinPlateBoltCalculator.At4xvy5EJj0(finPlateInput_0);
		double num8 = finPlateComboResult_0?.Bolts.Select((FinPlateBoltResult finPlateBoltResult3) => finPlateBoltResult3.Force).DefaultIfEmpty(0.0).Max() ?? 0.0;
		Brush brush_4 = new SolidColorBrush(Color.FromArgb(160, 56, 139, 253));
		foreach (FinPlateBoltResult b in list)
		{
			Point point_ = CS_0024_003C_003E8__locals172.vyXbRAc32R2(b.X, b.Y);
			B9txB7yuAV2(CS_0024_003C_003E8__locals172.snFbJHHMLoX, point_, finPlateInput_0.HoleD, CS_0024_003C_003E8__locals172.zDnbRz8oDNl, brush_2, brush_4);
			CS_0024_003C_003E8__locals172.Px2bRYiFQAX(b.X + 16.0, b.Y + 12.0, $"#{b.Id}", brush_3);
			FinPlateBoltResult finPlateBoltResult2 = finPlateComboResult_0?.Bolts.FirstOrDefault((FinPlateBoltResult finPlateBoltResult3) => finPlateBoltResult3.Id == b.Id);
			if (finPlateBoltResult2 != null && num8 > 1E-06)
			{
				CS_0024_003C_003E8__locals172.U54bRpL2HuS(b.X, b.Y, finPlateBoltResult2.Fx / num8 * 35.0, finPlateBoltResult2.Fy / num8 * 35.0, brush_2);
			}
		}
		double num9 = finPlateInput_0.PlateB + 22.0;
		List<IGrouping<double, FinPlateBoltResult>> list2 = (from finPlateBoltResult3 in list
			group finPlateBoltResult3 by Math.Round(finPlateBoltResult3.Y, 2) into g
			orderby g.Key descending
			select g).ToList();
		if (list2.Count > 0)
		{
			double key = list2.First().Key;
			QVHxBqOaUjE(CS_0024_003C_003E8__locals172.snFbJHHMLoX, (double num19, double y) =>
			{
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals172.k51bRt2POfP / 2.0 + (num19 - (CS_0024_003C_003E8__locals172.left + CS_0024_003C_003E8__locals172.right) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.X, CS_0024_003C_003E8__locals172.v9AbJnrAtdp / 2.0 - (y - (CS_0024_003C_003E8__locals172.mONbJs0jcFy + CS_0024_003C_003E8__locals172.top) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.Y);
			}, num9, key, finPlateInput_0.PlateH / 2.0, $"{finPlateInput_0.EdgeTop:0.#}", brush_3, finPlateInput_0.PlateB, finPlateInput_0.PlateB);
			for (int num10 = 0; num10 < list2.Count - 1; num10++)
			{
				double key2 = list2[num10].Key;
				double key3 = list2[num10 + 1].Key;
				QVHxBqOaUjE(CS_0024_003C_003E8__locals172.snFbJHHMLoX, (double num19, double y) =>
				{
					//IL_007a: Unknown result type (might be due to invalid IL or missing references)
					return new Point(CS_0024_003C_003E8__locals172.k51bRt2POfP / 2.0 + (num19 - (CS_0024_003C_003E8__locals172.left + CS_0024_003C_003E8__locals172.right) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.X, CS_0024_003C_003E8__locals172.v9AbJnrAtdp / 2.0 - (y - (CS_0024_003C_003E8__locals172.mONbJs0jcFy + CS_0024_003C_003E8__locals172.top) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.Y);
				}, num9, key3, key2, $"{finPlateInput_0.Pitch:0.#}", brush_3, finPlateInput_0.PlateB, finPlateInput_0.PlateB);
			}
			double key4 = list2.Last().Key;
			QVHxBqOaUjE(CS_0024_003C_003E8__locals172.snFbJHHMLoX, (double num19, double y) =>
			{
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals172.k51bRt2POfP / 2.0 + (num19 - (CS_0024_003C_003E8__locals172.left + CS_0024_003C_003E8__locals172.right) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.X, CS_0024_003C_003E8__locals172.v9AbJnrAtdp / 2.0 - (y - (CS_0024_003C_003E8__locals172.mONbJs0jcFy + CS_0024_003C_003E8__locals172.top) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.Y);
			}, num9, (0.0 - finPlateInput_0.PlateH) / 2.0, key4, $"{finPlateInput_0.EdgeBottom:0.#}", brush_3, finPlateInput_0.PlateB, finPlateInput_0.PlateB);
		}
		double double_3 = num9 + 45.0;
		QVHxBqOaUjE(CS_0024_003C_003E8__locals172.snFbJHHMLoX, (double num19, double y) =>
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(CS_0024_003C_003E8__locals172.k51bRt2POfP / 2.0 + (num19 - (CS_0024_003C_003E8__locals172.left + CS_0024_003C_003E8__locals172.right) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.X, CS_0024_003C_003E8__locals172.v9AbJnrAtdp / 2.0 - (y - (CS_0024_003C_003E8__locals172.mONbJs0jcFy + CS_0024_003C_003E8__locals172.top) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.Y);
		}, double_3, (0.0 - finPlateInput_0.PlateH) / 2.0, finPlateInput_0.PlateH / 2.0, $"h={finPlateInput_0.PlateH:0.#}", brush_3, finPlateInput_0.PlateB, finPlateInput_0.PlateB);
		double double_4 = num7 + 25.0;
		QVHxBqOaUjE(CS_0024_003C_003E8__locals172.snFbJHHMLoX, (double num19, double y) =>
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(CS_0024_003C_003E8__locals172.k51bRt2POfP / 2.0 + (num19 - (CS_0024_003C_003E8__locals172.left + CS_0024_003C_003E8__locals172.right) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.X, CS_0024_003C_003E8__locals172.v9AbJnrAtdp / 2.0 - (y - (CS_0024_003C_003E8__locals172.mONbJs0jcFy + CS_0024_003C_003E8__locals172.top) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.Y);
		}, double_4, num, num2, $"H={finPlateInput_0.SecondaryH:0.#}", brush_3, num7, num7);
		double num11 = (0.0 - finPlateInput_0.PlateH) / 2.0 - 24.0;
		List<IGrouping<double, FinPlateBoltResult>> list3 = (from finPlateBoltResult3 in list
			group finPlateBoltResult3 by Math.Round(finPlateBoltResult3.X, 2) into g
			orderby g.Key
			select g).ToList();
		if (list3.Count > 0)
		{
			double key5 = list3.First().Key;
			t3NxBOsGqtN(CS_0024_003C_003E8__locals172.snFbJHHMLoX, (double num19, double y) =>
			{
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals172.k51bRt2POfP / 2.0 + (num19 - (CS_0024_003C_003E8__locals172.left + CS_0024_003C_003E8__locals172.right) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.X, CS_0024_003C_003E8__locals172.v9AbJnrAtdp / 2.0 - (y - (CS_0024_003C_003E8__locals172.mONbJs0jcFy + CS_0024_003C_003E8__locals172.top) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.Y);
			}, num11, 0.0, key5, $"{key5:0.#}", brush_3, (0.0 - finPlateInput_0.PlateH) / 2.0, (0.0 - finPlateInput_0.PlateH) / 2.0);
			for (int num12 = 0; num12 < list3.Count - 1; num12++)
			{
				double key6 = list3[num12].Key;
				double key7 = list3[num12 + 1].Key;
				t3NxBOsGqtN(CS_0024_003C_003E8__locals172.snFbJHHMLoX, (double num19, double y) =>
				{
					//IL_007a: Unknown result type (might be due to invalid IL or missing references)
					return new Point(CS_0024_003C_003E8__locals172.k51bRt2POfP / 2.0 + (num19 - (CS_0024_003C_003E8__locals172.left + CS_0024_003C_003E8__locals172.right) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.X, CS_0024_003C_003E8__locals172.v9AbJnrAtdp / 2.0 - (y - (CS_0024_003C_003E8__locals172.mONbJs0jcFy + CS_0024_003C_003E8__locals172.top) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.Y);
				}, num11, key6, key7, $"{finPlateInput_0.Gauge:0.#}", brush_3, (0.0 - finPlateInput_0.PlateH) / 2.0, (0.0 - finPlateInput_0.PlateH) / 2.0);
			}
			double key8 = list3.Last().Key;
			t3NxBOsGqtN(CS_0024_003C_003E8__locals172.snFbJHHMLoX, (double num19, double y) =>
			{
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals172.k51bRt2POfP / 2.0 + (num19 - (CS_0024_003C_003E8__locals172.left + CS_0024_003C_003E8__locals172.right) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.X, CS_0024_003C_003E8__locals172.v9AbJnrAtdp / 2.0 - (y - (CS_0024_003C_003E8__locals172.mONbJs0jcFy + CS_0024_003C_003E8__locals172.top) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.Y);
			}, num11, key8, finPlateInput_0.PlateB, $"{finPlateInput_0.EdgeRight:0.#}", brush_3, (0.0 - finPlateInput_0.PlateH) / 2.0, (0.0 - finPlateInput_0.PlateH) / 2.0);
		}
		double num13 = num11 - 24.0;
		t3NxBOsGqtN(CS_0024_003C_003E8__locals172.snFbJHHMLoX, (double num19, double y) =>
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(CS_0024_003C_003E8__locals172.k51bRt2POfP / 2.0 + (num19 - (CS_0024_003C_003E8__locals172.left + CS_0024_003C_003E8__locals172.right) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.X, CS_0024_003C_003E8__locals172.v9AbJnrAtdp / 2.0 - (y - (CS_0024_003C_003E8__locals172.mONbJs0jcFy + CS_0024_003C_003E8__locals172.top) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.Y);
		}, num13, 0.0, finPlateInput_0.PlateB, $"b={finPlateInput_0.PlateB:0.#} (t={finPlateInput_0.PlateT:0.#})", brush_3, (0.0 - finPlateInput_0.PlateH) / 2.0, (0.0 - finPlateInput_0.PlateH) / 2.0);
		double double_5 = num13 - 24.0;
		t3NxBOsGqtN(CS_0024_003C_003E8__locals172.snFbJHHMLoX, (double num19, double y) =>
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(CS_0024_003C_003E8__locals172.k51bRt2POfP / 2.0 + (num19 - (CS_0024_003C_003E8__locals172.left + CS_0024_003C_003E8__locals172.right) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.X, CS_0024_003C_003E8__locals172.v9AbJnrAtdp / 2.0 - (y - (CS_0024_003C_003E8__locals172.mONbJs0jcFy + CS_0024_003C_003E8__locals172.top) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.Y);
		}, double_5, 0.0, finPlateInput_0.BeamStart, $"Khe hở={finPlateInput_0.BeamStart:0.#}", brush_3, (0.0 - finPlateInput_0.PlateH) / 2.0, num);
		if (list.Count > 0)
		{
			double num14 = list.Average((FinPlateBoltResult finPlateBoltResult3) => finPlateBoltResult3.X);
			double num15 = list.Average((FinPlateBoltResult finPlateBoltResult3) => finPlateBoltResult3.Y);
			CS_0024_003C_003E8__locals172.RYEbRFgCQf0(num14 - 10.0, num15, num14 + 10.0, num15, brush_2, 1.2);
			CS_0024_003C_003E8__locals172.RYEbRFgCQf0(num14, num15 - 10.0, num14, num15 + 10.0, brush_2, 1.2);
			CS_0024_003C_003E8__locals172.Px2bRYiFQAX(num14, num15 - 15.0, $"G({num14:0.#}, {num15:0.#})", brush_2);
			double num16 = (0.0 - finPlateInput_0.PrimaryTw) / 2.0;
			double num17 = Math.Max(finPlateInput_0.PrimaryH / 2.0, finPlateInput_0.PlateH / 2.0) + 30.0;
			SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(248, 81, 73));
			CS_0024_003C_003E8__locals172.U54bRpL2HuS(num16, num17 + 45.0, 0.0, -40.0, solidColorBrush);
			string value = ((finPlateComboResult_0 == null || !(Math.Abs(finPlateComboResult_0.V) > 0.0001)) ? "V" : $"V={finPlateComboResult_0.V:0.#}kN");
			CS_0024_003C_003E8__locals172.Px2bRYiFQAX(num16, num17 + 55.0, value, solidColorBrush);
			double num18 = Math.Abs(num14 - num16);
			if (num18 > 5.0)
			{
				t3NxBOsGqtN(CS_0024_003C_003E8__locals172.snFbJHHMLoX, (double num19, double y) =>
				{
					//IL_007a: Unknown result type (might be due to invalid IL or missing references)
					return new Point(CS_0024_003C_003E8__locals172.k51bRt2POfP / 2.0 + (num19 - (CS_0024_003C_003E8__locals172.left + CS_0024_003C_003E8__locals172.right) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.X, CS_0024_003C_003E8__locals172.v9AbJnrAtdp / 2.0 - (y - (CS_0024_003C_003E8__locals172.mONbJs0jcFy + CS_0024_003C_003E8__locals172.top) / 2.0) * CS_0024_003C_003E8__locals172.zDnbRz8oDNl + CS_0024_003C_003E8__locals172.hYSbJVqRKWW.Y);
				}, num17 + 20.0, num16, num14, $"e={num18:0.#}", solidColorBrush, num17 + 45.0, num15);
			}
		}
		if (finPlateComboResult_0 != null && (!(Math.Abs(finPlateComboResult_0.N) <= 0.0001) || Math.Abs(finPlateComboResult_0.V) > 0.0001))
		{
			CS_0024_003C_003E8__locals172.Px2bRYiFQAX(num7 - 50.0, (num + num2) / 2.0 - 25.0, $"N={finPlateComboResult_0.N:F1} kN\nV={finPlateComboResult_0.V:F1} kN", brush_2);
		}
	}

	public static void HkQxBaLPipI(Canvas canvas_0, FinPlateInput finPlateInput_0, FinPlateComboResult finPlateComboResult_0, double double_0, double double_1, double double_2, Vector vector_0, Brush brush_0, object object_1, Brush brush_1, object object_2, Brush brush_2, Brush brush_3)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a03: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals124 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals124.CwnbJMh1eVy = double_0;
		CS_0024_003C_003E8__locals124.dfNbJxbnSDj = vector_0;
		CS_0024_003C_003E8__locals124.VRNbJmFLm3u = double_1;
		CS_0024_003C_003E8__locals124.a7PbJNkK58L = canvas_0;
		CS_0024_003C_003E8__locals124.a7PbJNkK58L.Children.Clear();
		if (!RpExB1gLJhw(finPlateInput_0) || !(CS_0024_003C_003E8__locals124.CwnbJMh1eVy >= 10.0) || CS_0024_003C_003E8__locals124.VRNbJmFLm3u < 10.0)
		{
			return;
		}
		CS_0024_003C_003E8__locals124.left = -60.0;
		CS_0024_003C_003E8__locals124.right = finPlateInput_0.PlateB + 120.0;
		CS_0024_003C_003E8__locals124.Qi9bJjs2yXy = (0.0 - finPlateInput_0.PlateH) / 2.0 - 80.0;
		CS_0024_003C_003E8__locals124.top = finPlateInput_0.PlateH / 2.0 + 80.0;
		CS_0024_003C_003E8__locals124.C13bJ98uZT0 = Math.Min(CS_0024_003C_003E8__locals124.CwnbJMh1eVy / (CS_0024_003C_003E8__locals124.right - CS_0024_003C_003E8__locals124.left + 40.0), CS_0024_003C_003E8__locals124.VRNbJmFLm3u / (CS_0024_003C_003E8__locals124.top - CS_0024_003C_003E8__locals124.Qi9bJjs2yXy + 40.0)) * double_2;
		CS_0024_003C_003E8__locals124.CpabJe6isLy(0.0, (0.0 - finPlateInput_0.PlateH) / 2.0, finPlateInput_0.PlateB, finPlateInput_0.PlateH, brush_0);
		CS_0024_003C_003E8__locals124.J2kbJCUaJQD(0.0, (0.0 - finPlateInput_0.WeldL) / 2.0, 0.0, finPlateInput_0.WeldL / 2.0, brush_2, 4.0);
		CS_0024_003C_003E8__locals124.w31bJiHxdO4(-25.0, 0.0, $"2▲ {finPlateInput_0.WeldK:0.#}\nLh={finPlateInput_0.WeldL:0.#}", brush_2);
		List<FinPlateBoltResult> list = FinPlateBoltCalculator.At4xvy5EJj0(finPlateInput_0);
		if (list.Count == 0)
		{
			return;
		}
		DoubleCollection dash = new DoubleCollection { 6.0, 3.0, 2.0, 3.0 };
		SolidColorBrush brush = new SolidColorBrush(Color.FromArgb(120, 201, 209, 217));
		foreach (IGrouping<double, FinPlateBoltResult> item in from finPlateBoltResult3 in list
			group finPlateBoltResult3 by Math.Round(finPlateBoltResult3.X, 2))
		{
			CS_0024_003C_003E8__locals124.J2kbJCUaJQD(item.Key, (0.0 - finPlateInput_0.PlateH) / 2.0 - 10.0, item.Key, finPlateInput_0.PlateH / 2.0 + 10.0, brush, 0.8, dash);
		}
		foreach (IGrouping<double, FinPlateBoltResult> item2 in from finPlateBoltResult3 in list
			group finPlateBoltResult3 by Math.Round(finPlateBoltResult3.Y, 2))
		{
			CS_0024_003C_003E8__locals124.J2kbJCUaJQD(-10.0, item2.Key, finPlateInput_0.PlateB + 10.0, item2.Key, brush, 0.8, dash);
		}
		double num = list.Average((FinPlateBoltResult finPlateBoltResult3) => finPlateBoltResult3.X);
		double num2 = list.Average((FinPlateBoltResult finPlateBoltResult3) => finPlateBoltResult3.Y);
		CS_0024_003C_003E8__locals124.J2kbJCUaJQD(num - 15.0, num2, num + 15.0, num2, brush_2, 1.2);
		CS_0024_003C_003E8__locals124.J2kbJCUaJQD(num, num2 - 15.0, num, num2 + 15.0, brush_2, 1.2);
		CS_0024_003C_003E8__locals124.w31bJiHxdO4(num, num2 - 18.0, $"G({num:0.#}, {num2:0.#})", brush_2);
		if (finPlateInput_0.CheckBlockShearAisc)
		{
			DoubleCollection dash2 = new DoubleCollection { 4.0, 2.0 };
			double num3 = list.Max((FinPlateBoltResult finPlateBoltResult3) => finPlateBoltResult3.Y);
			double num4 = list.Min((FinPlateBoltResult finPlateBoltResult3) => finPlateBoltResult3.Y);
			double num5 = list.Max((FinPlateBoltResult finPlateBoltResult3) => finPlateBoltResult3.X);
			list.Min((FinPlateBoltResult finPlateBoltResult3) => finPlateBoltResult3.X);
			CS_0024_003C_003E8__locals124.J2kbJCUaJQD(num5, num3, finPlateInput_0.PlateB, num3, brush_3, 1.5, dash2);
			CS_0024_003C_003E8__locals124.J2kbJCUaJQD(num5, num3, num5, num4, brush_3, 1.5, dash2);
			CS_0024_003C_003E8__locals124.J2kbJCUaJQD(num5, num4, finPlateInput_0.PlateB, num4, brush_3, 1.5, dash2);
			CS_0024_003C_003E8__locals124.w31bJiHxdO4(finPlateInput_0.PlateB - 10.0, num3 + 14.0, "Vùng xé khối (AISC)", brush_3);
		}
		double num6 = finPlateComboResult_0?.Bolts.Select((FinPlateBoltResult finPlateBoltResult3) => finPlateBoltResult3.Force).DefaultIfEmpty(0.0).Max() ?? 0.0;
		Brush brush_4 = new SolidColorBrush(Color.FromArgb(180, 56, 139, 253));
		foreach (FinPlateBoltResult b in list)
		{
			Point point_ = CS_0024_003C_003E8__locals124.IChbJLnAKJ0(b.X, b.Y);
			FinPlateBoltResult finPlateBoltResult2 = finPlateComboResult_0?.Bolts.FirstOrDefault((FinPlateBoltResult x) => x.Id == b.Id);
			double num7 = finPlateBoltResult2?.Ratio ?? 0.0;
			Brush brush2;
			if (num7 < 1.0)
			{
				brush2 = (Brush)((num7 < 0.8) ? object_2 : brush_2);
			}
			else
			{
				brush2 = brush_3;
			}
			B9txB7yuAV2(CS_0024_003C_003E8__locals124.a7PbJNkK58L, point_, finPlateInput_0.HoleD, CS_0024_003C_003E8__locals124.C13bJ98uZT0, brush2, brush_4);
			CS_0024_003C_003E8__locals124.w31bJiHxdO4(b.X - 18.0, b.Y, $"#{b.Id}", brush_1);
			if (finPlateBoltResult2 != null && num6 > 1E-09)
			{
				double num8 = Math.Max(15.0, finPlateBoltResult2.Force / num6 * 45.0);
				double num9 = Math.Atan2(finPlateBoltResult2.Fy, finPlateBoltResult2.Fx);
				CS_0024_003C_003E8__locals124.Fg9bJl5FQcS(b.X, b.Y, num8 * Math.Cos(num9), num8 * Math.Sin(num9), brush2);
				CS_0024_003C_003E8__locals124.w31bJiHxdO4(b.X + num8 * Math.Cos(num9) + 15.0, b.Y + num8 * Math.Sin(num9), $"F={finPlateBoltResult2.Force:0.1}kN\n({num7:P0})", brush2);
			}
		}
		double num10 = finPlateInput_0.PlateB + 22.0;
		List<IGrouping<double, FinPlateBoltResult>> list2 = (from finPlateBoltResult3 in list
			group finPlateBoltResult3 by Math.Round(finPlateBoltResult3.Y, 2) into g
			orderby g.Key descending
			select g).ToList();
		if (list2.Count > 0)
		{
			double key = list2.First().Key;
			QVHxBqOaUjE(CS_0024_003C_003E8__locals124.a7PbJNkK58L, (double x, double y) =>
			{
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals124.CwnbJMh1eVy / 2.0 + (x - (CS_0024_003C_003E8__locals124.left + CS_0024_003C_003E8__locals124.right) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.X, CS_0024_003C_003E8__locals124.VRNbJmFLm3u / 2.0 - (y - (CS_0024_003C_003E8__locals124.Qi9bJjs2yXy + CS_0024_003C_003E8__locals124.top) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.Y);
			}, num10, key, finPlateInput_0.PlateH / 2.0, $"{finPlateInput_0.EdgeTop:0.#}", brush_1, finPlateInput_0.PlateB, finPlateInput_0.PlateB);
			for (int num11 = 0; num11 < list2.Count - 1; num11++)
			{
				QVHxBqOaUjE(CS_0024_003C_003E8__locals124.a7PbJNkK58L, (double x, double y) =>
				{
					//IL_007a: Unknown result type (might be due to invalid IL or missing references)
					return new Point(CS_0024_003C_003E8__locals124.CwnbJMh1eVy / 2.0 + (x - (CS_0024_003C_003E8__locals124.left + CS_0024_003C_003E8__locals124.right) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.X, CS_0024_003C_003E8__locals124.VRNbJmFLm3u / 2.0 - (y - (CS_0024_003C_003E8__locals124.Qi9bJjs2yXy + CS_0024_003C_003E8__locals124.top) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.Y);
				}, num10, list2[num11 + 1].Key, list2[num11].Key, $"{finPlateInput_0.Pitch:0.#}", brush_1, finPlateInput_0.PlateB, finPlateInput_0.PlateB);
			}
			double key2 = list2.Last().Key;
			QVHxBqOaUjE(CS_0024_003C_003E8__locals124.a7PbJNkK58L, (double x, double y) =>
			{
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals124.CwnbJMh1eVy / 2.0 + (x - (CS_0024_003C_003E8__locals124.left + CS_0024_003C_003E8__locals124.right) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.X, CS_0024_003C_003E8__locals124.VRNbJmFLm3u / 2.0 - (y - (CS_0024_003C_003E8__locals124.Qi9bJjs2yXy + CS_0024_003C_003E8__locals124.top) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.Y);
			}, num10, (0.0 - finPlateInput_0.PlateH) / 2.0, key2, $"{finPlateInput_0.EdgeBottom:0.#}", brush_1, finPlateInput_0.PlateB, finPlateInput_0.PlateB);
		}
		QVHxBqOaUjE(CS_0024_003C_003E8__locals124.a7PbJNkK58L, (double x, double y) =>
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(CS_0024_003C_003E8__locals124.CwnbJMh1eVy / 2.0 + (x - (CS_0024_003C_003E8__locals124.left + CS_0024_003C_003E8__locals124.right) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.X, CS_0024_003C_003E8__locals124.VRNbJmFLm3u / 2.0 - (y - (CS_0024_003C_003E8__locals124.Qi9bJjs2yXy + CS_0024_003C_003E8__locals124.top) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.Y);
		}, num10 + 28.0, (0.0 - finPlateInput_0.PlateH) / 2.0, finPlateInput_0.PlateH / 2.0, $"h={finPlateInput_0.PlateH:0.#}", brush_1, finPlateInput_0.PlateB, finPlateInput_0.PlateB);
		double num12 = (0.0 - finPlateInput_0.PlateH) / 2.0 - 24.0;
		List<IGrouping<double, FinPlateBoltResult>> list3 = (from finPlateBoltResult3 in list
			group finPlateBoltResult3 by Math.Round(finPlateBoltResult3.X, 2) into g
			orderby g.Key
			select g).ToList();
		if (list3.Count > 0)
		{
			double key3 = list3.First().Key;
			t3NxBOsGqtN(CS_0024_003C_003E8__locals124.a7PbJNkK58L, (double x, double y) =>
			{
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals124.CwnbJMh1eVy / 2.0 + (x - (CS_0024_003C_003E8__locals124.left + CS_0024_003C_003E8__locals124.right) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.X, CS_0024_003C_003E8__locals124.VRNbJmFLm3u / 2.0 - (y - (CS_0024_003C_003E8__locals124.Qi9bJjs2yXy + CS_0024_003C_003E8__locals124.top) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.Y);
			}, num12, 0.0, key3, $"{key3:0.#}", brush_1, (0.0 - finPlateInput_0.PlateH) / 2.0, (0.0 - finPlateInput_0.PlateH) / 2.0);
			for (int num13 = 0; num13 < list3.Count - 1; num13++)
			{
				t3NxBOsGqtN(CS_0024_003C_003E8__locals124.a7PbJNkK58L, (double x, double y) =>
				{
					//IL_007a: Unknown result type (might be due to invalid IL or missing references)
					return new Point(CS_0024_003C_003E8__locals124.CwnbJMh1eVy / 2.0 + (x - (CS_0024_003C_003E8__locals124.left + CS_0024_003C_003E8__locals124.right) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.X, CS_0024_003C_003E8__locals124.VRNbJmFLm3u / 2.0 - (y - (CS_0024_003C_003E8__locals124.Qi9bJjs2yXy + CS_0024_003C_003E8__locals124.top) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.Y);
				}, num12, list3[num13].Key, list3[num13 + 1].Key, $"{finPlateInput_0.Gauge:0.#}", brush_1, (0.0 - finPlateInput_0.PlateH) / 2.0, (0.0 - finPlateInput_0.PlateH) / 2.0);
			}
			double key4 = list3.Last().Key;
			t3NxBOsGqtN(CS_0024_003C_003E8__locals124.a7PbJNkK58L, (double x, double y) =>
			{
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals124.CwnbJMh1eVy / 2.0 + (x - (CS_0024_003C_003E8__locals124.left + CS_0024_003C_003E8__locals124.right) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.X, CS_0024_003C_003E8__locals124.VRNbJmFLm3u / 2.0 - (y - (CS_0024_003C_003E8__locals124.Qi9bJjs2yXy + CS_0024_003C_003E8__locals124.top) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.Y);
			}, num12, key4, finPlateInput_0.PlateB, $"{finPlateInput_0.EdgeRight:0.#}", brush_1, (0.0 - finPlateInput_0.PlateH) / 2.0, (0.0 - finPlateInput_0.PlateH) / 2.0);
		}
		t3NxBOsGqtN(CS_0024_003C_003E8__locals124.a7PbJNkK58L, (double x, double y) =>
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(CS_0024_003C_003E8__locals124.CwnbJMh1eVy / 2.0 + (x - (CS_0024_003C_003E8__locals124.left + CS_0024_003C_003E8__locals124.right) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.X, CS_0024_003C_003E8__locals124.VRNbJmFLm3u / 2.0 - (y - (CS_0024_003C_003E8__locals124.Qi9bJjs2yXy + CS_0024_003C_003E8__locals124.top) / 2.0) * CS_0024_003C_003E8__locals124.C13bJ98uZT0 + CS_0024_003C_003E8__locals124.dfNbJxbnSDj.Y);
		}, num12 - 24.0, 0.0, finPlateInput_0.PlateB, $"b={finPlateInput_0.PlateB:0.#} (t={finPlateInput_0.PlateT:0.#})", brush_1, (0.0 - finPlateInput_0.PlateH) / 2.0, (0.0 - finPlateInput_0.PlateH) / 2.0);
	}

	internal static bool IyvBSA69JOKxEm47Iw1m()
	{
		return VowPgF69RuVxSSSQKcm7 == null;
	}
}

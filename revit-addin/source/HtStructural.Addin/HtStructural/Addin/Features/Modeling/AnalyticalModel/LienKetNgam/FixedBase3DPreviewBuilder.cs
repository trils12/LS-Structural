using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public static class FixedBase3DPreviewBuilder
{
	internal static object d2UZic6jQe9G7P6CLkX2;

	public static Model3DGroup oO8xIz7KbOT(FixedBaseDesignInput fixedBaseDesignInput_0, FixedBaseDesignResult fixedBaseDesignResult_0, Color color_0, Color color_1, Color color_2)
	{
		if (fixedBaseDesignInput_0 == null || fixedBaseDesignInput_0.PlateLengthMm <= 0.0 || fixedBaseDesignInput_0.PlateWidthMm <= 0.0 || fixedBaseDesignInput_0.HeightMm <= 0.0)
		{
			return new Model3DGroup();
		}
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(Color.FromRgb(140, 140, 140)));
		model3DGroup.Children.Add(new DirectionalLight(Colors.White, new Vector3D(-1.0, -2.0, -3.0)));
		model3DGroup.Children.Add(new DirectionalLight(Color.FromRgb(80, 80, 80), new Vector3D(1.0, 2.0, 1.0)));
		double plateThicknessMm = fixedBaseDesignInput_0.PlateThicknessMm;
		double num = fixedBaseDesignInput_0.HeightMm * 1.4;
		Box(model3DGroup, 0.0, 0.0, plateThicknessMm / 2.0, fixedBaseDesignInput_0.PlateWidthMm, fixedBaseDesignInput_0.PlateLengthMm, plateThicknessMm, color_0);
		double l = fixedBaseDesignInput_0.HeightMm - 2.0 * fixedBaseDesignInput_0.FlangeThicknessMm;
		Box(model3DGroup, 0.0, 0.0, plateThicknessMm + num / 2.0, fixedBaseDesignInput_0.WebThicknessMm, l, num, color_0);
		int[] array = new int[2] { -1, 1 };
		for (int i = 0; i < array.Length; i++)
		{
			double y = (double)array[i] * (fixedBaseDesignInput_0.HeightMm - fixedBaseDesignInput_0.FlangeThicknessMm) / 2.0;
			Box(model3DGroup, 0.0, y, plateThicknessMm + num / 2.0, fixedBaseDesignInput_0.FlangeWidthMm, fixedBaseDesignInput_0.FlangeThicknessMm, num, color_0);
		}
		if (fixedBaseDesignInput_0.HasFlangeStiffener && fixedBaseDesignInput_0.FlangeStiffenerCount > 0)
		{
			double flangeStiffenerWidthMm = fixedBaseDesignInput_0.FlangeStiffenerWidthMm;
			double flangeStiffenerThicknessMm = fixedBaseDesignInput_0.FlangeStiffenerThicknessMm;
			double flangeStiffenerHeightMm = fixedBaseDesignInput_0.FlangeStiffenerHeightMm;
			double flangeStiffenerSpacingMm = fixedBaseDesignInput_0.FlangeStiffenerSpacingMm;
			array = new int[2] { -1, 1 };
			foreach (int num2 in array)
			{
				double y2 = (double)num2 * (fixedBaseDesignInput_0.HeightMm / 2.0) + (double)num2 * (flangeStiffenerWidthMm / 2.0);
				if (fixedBaseDesignInput_0.FlangeStiffenerCount != 1)
				{
					int[] array2 = new int[2] { -1, 1 };
					for (int j = 0; j < array2.Length; j++)
					{
						double x = (double)array2[j] * (flangeStiffenerSpacingMm / 2.0);
						Box(model3DGroup, x, y2, plateThicknessMm + flangeStiffenerHeightMm / 2.0, flangeStiffenerThicknessMm, flangeStiffenerWidthMm, flangeStiffenerHeightMm, color_0);
					}
				}
				else
				{
					Box(model3DGroup, 0.0, y2, plateThicknessMm + flangeStiffenerHeightMm / 2.0, flangeStiffenerThicknessMm, flangeStiffenerWidthMm, flangeStiffenerHeightMm, color_0);
				}
			}
		}
		if (fixedBaseDesignInput_0.HasWebStiffener && fixedBaseDesignInput_0.WebStiffenerCount > 0)
		{
			double webStiffenerWidthMm = fixedBaseDesignInput_0.WebStiffenerWidthMm;
			double webStiffenerThicknessMm = fixedBaseDesignInput_0.WebStiffenerThicknessMm;
			double webStiffenerHeightMm = fixedBaseDesignInput_0.WebStiffenerHeightMm;
			array = new int[2] { -1, 1 };
			for (int i = 0; i < array.Length; i++)
			{
				double x2 = (double)array[i] * (fixedBaseDesignInput_0.WebThicknessMm + webStiffenerWidthMm) / 2.0;
				Box(model3DGroup, x2, 0.0, plateThicknessMm + webStiffenerHeightMm / 2.0, webStiffenerWidthMm, webStiffenerThicknessMm, webStiffenerHeightMm, color_0);
			}
		}
		foreach (Tuple<double, double> item3 in t4TxyV120D3(fixedBaseDesignInput_0))
		{
			double item = item3.Item1;
			double item2 = item3.Item2;
			zblxyn5PJdU(model3DGroup, item, item2, 0.0 - fixedBaseDesignInput_0.EmbedmentDepthMm, plateThicknessMm + fixedBaseDesignInput_0.BoltDiameterMm * 2.2, fixedBaseDesignInput_0.BoltDiameterMm / 2.0, color_1, 16);
			zblxyn5PJdU(model3DGroup, item, item2, plateThicknessMm + (fixedBaseDesignInput_0.HasWasherPlate ? fixedBaseDesignInput_0.WasherPlateThicknessMm : 0.0), plateThicknessMm + ((!fixedBaseDesignInput_0.HasWasherPlate) ? 0.0 : fixedBaseDesignInput_0.WasherPlateThicknessMm) + fixedBaseDesignInput_0.BoltDiameterMm * 0.9, fixedBaseDesignInput_0.BoltDiameterMm * 0.95, color_1, 6);
			if (fixedBaseDesignInput_0.HasWasherPlate)
			{
				Box(model3DGroup, item, item2, plateThicknessMm + fixedBaseDesignInput_0.WasherPlateThicknessMm / 2.0, fixedBaseDesignInput_0.BoltDiameterMm * 2.6, fixedBaseDesignInput_0.BoltDiameterMm * 2.6, fixedBaseDesignInput_0.WasherPlateThicknessMm, color_1);
			}
		}
		if (fixedBaseDesignInput_0.HasShearKey)
		{
			if (fixedBaseDesignInput_0.ShearKeyDirection != FixedBaseShearKeyDirection.ResistY)
			{
				Box(model3DGroup, 0.0, 0.0, (0.0 - fixedBaseDesignInput_0.ShearKeyDepthMm) / 2.0, fixedBaseDesignInput_0.ShearKeyThicknessMm, fixedBaseDesignInput_0.ShearKeyWidthMm, fixedBaseDesignInput_0.ShearKeyDepthMm, color_0);
			}
			if (fixedBaseDesignInput_0.ShearKeyDirection != FixedBaseShearKeyDirection.ResistX)
			{
				Box(model3DGroup, 0.0, 0.0, (0.0 - fixedBaseDesignInput_0.ShearKeyDepthMm) / 2.0, fixedBaseDesignInput_0.ShearKeyWidthMm, fixedBaseDesignInput_0.ShearKeyThicknessMm, fixedBaseDesignInput_0.ShearKeyDepthMm, color_0);
			}
		}
		if (fixedBaseDesignResult_0 != null && fixedBaseDesignResult_0.ContactState == FixedBaseContactState.PartialCompression && fixedBaseDesignResult_0.NeutralAxisXMm > 0.0)
		{
			double num3 = Math.Min(fixedBaseDesignResult_0.NeutralAxisXMm, fixedBaseDesignInput_0.PlateLengthMm);
			double y3 = fixedBaseDesignInput_0.PlateLengthMm / 2.0 - num3 / 2.0;
			Color color = Color.FromArgb(160, byte.MaxValue, 107, 74);
			Box(model3DGroup, 0.0, y3, plateThicknessMm + 1.0, fixedBaseDesignInput_0.PlateWidthMm, num3, 2.0, color);
		}
		Color color2 = Color.FromArgb(60, color_2.R, color_2.G, color_2.B);
		Box(model3DGroup, 0.0, 0.0, (0.0 - fixedBaseDesignInput_0.GroutThicknessMm) / 2.0, fixedBaseDesignInput_0.PlateWidthMm + 40.0, fixedBaseDesignInput_0.PlateLengthMm + 40.0, fixedBaseDesignInput_0.GroutThicknessMm, color2);
		double b = Math.Max(fixedBaseDesignInput_0.FoundationWidthMm, fixedBaseDesignInput_0.PlateWidthMm + 200.0);
		double l2 = Math.Max(fixedBaseDesignInput_0.FoundationLengthMm, fixedBaseDesignInput_0.PlateLengthMm + 200.0);
		Color color3 = Color.FromArgb(40, color_2.R, color_2.G, color_2.B);
		Box(model3DGroup, 0.0, 0.0, 0.0 - fixedBaseDesignInput_0.GroutThicknessMm - 25.0, b, l2, 50.0, color3);
		((Freezable)model3DGroup).Freeze();
		return model3DGroup;
	}

	public static List<Tuple<double, double>> t4TxyV120D3(FixedBaseDesignInput fixedBaseDesignInput_0)
	{
		List<Tuple<double, double>> list = new List<Tuple<double, double>>();
		if (fixedBaseDesignInput_0 != null)
		{
			double boltSpacingTransverseMm = fixedBaseDesignInput_0.BoltSpacingTransverseMm;
			double boltRow1OffsetMm = fixedBaseDesignInput_0.BoltRow1OffsetMm;
			double boltRow2OffsetMm = fixedBaseDesignInput_0.BoltRow2OffsetMm;
			list.Add(Tuple.Create((0.0 - boltSpacingTransverseMm) / 2.0, boltRow1OffsetMm));
			list.Add(Tuple.Create(boltSpacingTransverseMm / 2.0, boltRow1OffsetMm));
			if (fixedBaseDesignInput_0.BoltRowCountPerSide >= 2)
			{
				list.Add(Tuple.Create((0.0 - boltSpacingTransverseMm) / 2.0, boltRow2OffsetMm));
				list.Add(Tuple.Create(boltSpacingTransverseMm / 2.0, boltRow2OffsetMm));
			}
			list.Add(Tuple.Create((0.0 - boltSpacingTransverseMm) / 2.0, 0.0 - boltRow1OffsetMm));
			list.Add(Tuple.Create(boltSpacingTransverseMm / 2.0, 0.0 - boltRow1OffsetMm));
			if (fixedBaseDesignInput_0.BoltRowCountPerSide >= 2)
			{
				list.Add(Tuple.Create((0.0 - boltSpacingTransverseMm) / 2.0, 0.0 - boltRow2OffsetMm));
				list.Add(Tuple.Create(boltSpacingTransverseMm / 2.0, 0.0 - boltRow2OffsetMm));
			}
			return list;
		}
		return list;
	}

	private static void Box(Model3DGroup g, double x, double y, double z, double b, double l, double h, Color color)
	{
		if (!(b > 0.0) || l <= 0.0 || !(h > 0.0))
		{
			return;
		}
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
					meshGeometry3D.Positions.Add(new Point3D(x + (double)num3 * b / 2.0, y + (double)num2 * l / 2.0, z + (double)num * h / 2.0));
				}
			}
		}
		array = new int[36]
		{
			0, 2, 1, 1, 2, 3, 4, 5, 6, 5,
			7, 6, 0, 1, 4, 1, 5, 4, 2, 6,
			3, 3, 6, 7, 0, 4, 2, 2, 4, 6,
			1, 3, 5, 3, 7, 5
		};
		foreach (int value in array)
		{
			meshGeometry3D.TriangleIndices.Add(value);
		}
		kSIxysUJ0dF(g, meshGeometry3D, color);
	}

	private static void zblxyn5PJdU(Model3DGroup model3DGroup_0, double double_0, double double_1, double double_2, double double_3, double double_4, Color color_0, int int_0)
	{
		if (!(double_4 > 0.0) || int_0 < 3)
		{
			return;
		}
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < int_0; j++)
			{
				meshGeometry3D.Positions.Add(new Point3D(double_0 + double_4 * Math.Cos(Math.PI * 2.0 * (double)j / (double)int_0), double_1 + double_4 * Math.Sin(Math.PI * 2.0 * (double)j / (double)int_0), (i != 0) ? double_3 : double_2));
			}
		}
		for (int k = 0; k < int_0; k++)
		{
			int num = (k + 1) % int_0;
			int[] array = new int[6]
			{
				k,
				num,
				k + int_0,
				num,
				num + int_0,
				k + int_0
			};
			foreach (int value in array)
			{
				meshGeometry3D.TriangleIndices.Add(value);
			}
			if (k > 0 && k < int_0 - 1)
			{
				array = new int[6]
				{
					0,
					num,
					k,
					int_0,
					int_0 + k,
					int_0 + num
				};
				foreach (int value2 in array)
				{
					meshGeometry3D.TriangleIndices.Add(value2);
				}
			}
		}
		kSIxysUJ0dF(model3DGroup_0, meshGeometry3D, color_0);
	}

	private static void kSIxysUJ0dF(Model3DGroup model3DGroup_0, Geometry3D geometry3D_0, Color color_0)
	{
		DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(color_0));
		model3DGroup_0.Children.Add(new GeometryModel3D(geometry3D_0, diffuseMaterial)
		{
			BackMaterial = diffuseMaterial
		});
	}

	public static void EgAxyHr5FKH(Canvas canvas_0, PerspectiveCamera perspectiveCamera_0, FixedBaseDesignInput fixedBaseDesignInput_0, Color color_0, double double_0, double double_1)
	{
		if (canvas_0 == null || perspectiveCamera_0 == null || !(double_0 > 0.0) || double_1 <= 0.0 || fixedBaseDesignInput_0 == null)
		{
			return;
		}
		canvas_0.Children.Clear();
		double num = fixedBaseDesignInput_0.PlateWidthMm / 2.0;
		double num2 = fixedBaseDesignInput_0.PlateLengthMm / 2.0;
		double plateThicknessMm = fixedBaseDesignInput_0.PlateThicknessMm;
		Action<Point3D, Point3D, string> action = (Point3D a, Point3D b, string label) =>
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			System.Windows.Point? val = Project(a, perspectiveCamera_0, double_0, double_1);
			System.Windows.Point? val2 = Project(b, perspectiveCamera_0, double_0, double_1);
			if (val.HasValue && val2.HasValue)
			{
				SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
				UIElementCollection children = canvas_0.Children;
				Line line = new Line();
				Point value = val.Value;
				line.X1 = value.X;
				value = val.Value;
				line.Y1 = value.Y;
				value = val2.Value;
				line.X2 = value.X;
				value = val2.Value;
				line.Y2 = value.Y;
				line.Stroke = solidColorBrush;
				line.StrokeThickness = 1.0;
				children.Add(line);
				Point[] array = new Point[2] { val.Value, val2.Value };
				for (int i = 0; i < array.Length; i++)
				{
					Point val3 = array[i];
					canvas_0.Children.Add(new Line
					{
						X1 = val3.X - 3.0,
						Y1 = val3.Y - 3.0,
						X2 = val3.X + 3.0,
						Y2 = val3.Y + 3.0,
						Stroke = solidColorBrush
					});
				}
				TextBlock element = new TextBlock
				{
					Text = label,
					Foreground = solidColorBrush,
					FontSize = 11.0
				};
				value = val.Value;
				double x = value.X;
				value = val2.Value;
				Canvas.SetLeft(element, (x + value.X) / 2.0 + 4.0);
				value = val.Value;
				double y = value.Y;
				value = val2.Value;
				Canvas.SetTop(element, (y + value.Y) / 2.0 - 16.0);
				canvas_0.Children.Add(element);
			}
		};
		action(new Point3D(0.0 - num, 0.0 - num2 - 35.0, plateThicknessMm), new Point3D(num, 0.0 - num2 - 35.0, plateThicknessMm), $"Bp {fixedBaseDesignInput_0.PlateWidthMm:0.#}");
		action(new Point3D(num + 35.0, 0.0 - num2, plateThicknessMm), new Point3D(num + 35.0, num2, plateThicknessMm), $"Lp {fixedBaseDesignInput_0.PlateLengthMm:0.#}");
		action(new Point3D(0.0 - num - 20.0, 0.0 - num2, 0.0), new Point3D(0.0 - num - 20.0, 0.0 - num2, plateThicknessMm), $"tp {plateThicknessMm:0.#}");
		action(new Point3D(num, num2, 0.0), new Point3D(num, num2, 0.0 - fixedBaseDesignInput_0.EmbedmentDepthMm), $"Neo {fixedBaseDesignInput_0.EmbedmentDepthMm:0.#}");
		action(new Point3D(0.0 - num, num2, 0.0), new Point3D(0.0 - num, num2, 0.0 - fixedBaseDesignInput_0.GroutThicknessMm), $"Vữa {fixedBaseDesignInput_0.GroutThicknessMm:0.#}");
		action(new Point3D((0.0 - fixedBaseDesignInput_0.BoltSpacingTransverseMm) / 2.0, 0.0, plateThicknessMm + 50.0), new Point3D(fixedBaseDesignInput_0.BoltSpacingTransverseMm / 2.0, 0.0, plateThicknessMm + 50.0), $"sx {fixedBaseDesignInput_0.BoltSpacingTransverseMm:0.#}");
		if (fixedBaseDesignInput_0.HasShearKey)
		{
			action(new Point3D(0.0, 0.0, 0.0), new Point3D(0.0, 0.0, 0.0 - fixedBaseDesignInput_0.ShearKeyDepthMm), $"Then {fixedBaseDesignInput_0.ShearKeyDepthMm:0.#}");
		}
	}

	private static System.Windows.Point? Project(Point3D p, object c, double w, double h)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		Vector3D lookDirection = ((ProjectionCamera)c).LookDirection;
		lookDirection.Normalize();
		Vector3D vector3D = Vector3D.CrossProduct(lookDirection, ((ProjectionCamera)c).UpDirection);
		vector3D.Normalize();
		Vector3D vector = Vector3D.CrossProduct(vector3D, lookDirection);
		Vector3D vector2 = p - ((ProjectionCamera)c).Position;
		double num = Vector3D.DotProduct(vector2, lookDirection);
		if (num > 1.0)
		{
			double num2 = w / (2.0 * Math.Tan(((PerspectiveCamera)c).FieldOfView * Math.PI / 360.0) * num);
			return new Point(w / 2.0 + Vector3D.DotProduct(vector2, vector3D) * num2, h / 2.0 - Vector3D.DotProduct(vector2, vector) * num2);
		}
		return null;
	}

	public static void tWExyUqtmpe(object object_1, FixedBaseDesignInput fixedBaseDesignInput_0, FixedBaseDesignResult fixedBaseDesignResult_0, Color color_0, Color color_1)
	{
		if (object_1 == null)
		{
			return;
		}
		((Panel)object_1).Children.Clear();
		if (fixedBaseDesignInput_0 == null || fixedBaseDesignInput_0.PlateWidthMm <= 0.0 || fixedBaseDesignInput_0.PlateLengthMm <= 0.0)
		{
			return;
		}
		double num = ((FrameworkElement)object_1).ActualWidth;
		double num2 = ((FrameworkElement)object_1).ActualHeight;
		if (!(num >= 80.0))
		{
			num = 500.0;
		}
		if (!(num2 >= 80.0))
		{
			num2 = 450.0;
		}
		double plateWidthMm = fixedBaseDesignInput_0.PlateWidthMm;
		double plateLengthMm = fixedBaseDesignInput_0.PlateLengthMm;
		double Ma7bDY7bgWu = Math.Max(0.01, Math.Min((num - 100.0) / plateWidthMm, (num2 - 100.0) / plateLengthMm));
		double YlBbDFsEyyE = num / 2.0;
		double rYKbDdRqbh0 = num2 / 2.0;
		Func<double, double> func = (double x) => YlBbDFsEyyE + x * Ma7bDY7bgWu;
		Func<double, double> func2 = (double y) => rYKbDdRqbh0 - y * Ma7bDY7bgWu;
		Rectangle element = new Rectangle
		{
			Width = plateWidthMm * Ma7bDY7bgWu,
			Height = plateLengthMm * Ma7bDY7bgWu,
			Stroke = new SolidColorBrush(color_0),
			StrokeThickness = 1.5,
			Fill = new SolidColorBrush(Color.FromArgb(20, color_0.R, color_0.G, color_0.B))
		};
		Canvas.SetLeft(element, func((0.0 - plateWidthMm) / 2.0));
		Canvas.SetTop(element, func2(plateLengthMm / 2.0));
		((Panel)object_1).Children.Add(element);
		if (fixedBaseDesignResult_0 != null && fixedBaseDesignResult_0.ContactState == FixedBaseContactState.PartialCompression && fixedBaseDesignResult_0.NeutralAxisXMm > 0.0)
		{
			double num3 = Math.Min(fixedBaseDesignResult_0.NeutralAxisXMm, plateLengthMm);
			Rectangle element2 = new Rectangle
			{
				Width = plateWidthMm * Ma7bDY7bgWu,
				Height = num3 * Ma7bDY7bgWu,
				Fill = new SolidColorBrush(Color.FromArgb(50, byte.MaxValue, 107, 74)),
				Stroke = new SolidColorBrush(Color.FromArgb(160, byte.MaxValue, 107, 74)),
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
			};
			Canvas.SetLeft(element2, func((0.0 - plateWidthMm) / 2.0));
			Canvas.SetTop(element2, func2(plateLengthMm / 2.0));
			((Panel)object_1).Children.Add(element2);
			TextBlock element3 = new TextBlock
			{
				Text = $"Vùng nén x = {fixedBaseDesignResult_0.NeutralAxisXMm:F1} mm",
				Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 107, 74)),
				FontSize = 9.5,
				FontWeight = FontWeights.Bold
			};
			Canvas.SetLeft(element3, func((0.0 - plateWidthMm) / 2.0) + 6.0);
			Canvas.SetTop(element3, func2(plateLengthMm / 2.0) + 4.0);
			((Panel)object_1).Children.Add(element3);
		}
		if (fixedBaseDesignResult_0 != null && fixedBaseDesignResult_0.Panels != null)
		{
			foreach (FixedBasePlatePanelResult panel in fixedBaseDesignResult_0.Panels)
			{
				double num4 = Math.Max(0.0, (panel.XMax - panel.XMin) * Ma7bDY7bgWu);
				double num5 = Math.Max(0.0, (panel.YMax - panel.YMin) * Ma7bDY7bgWu);
				if (!(num4 <= 0.0) && !(num5 <= 0.0))
				{
					double length = func(panel.XMin);
					double length2 = func2(panel.YMax);
					Color color;
					if (panel.IsGoverning)
					{
						color = Color.FromRgb(byte.MaxValue, 202, 40);
					}
					else if (panel.ShortCode.Contains("1"))
					{
						color = Color.FromRgb(46, 160, 67);
					}
					else if (panel.ShortCode.Contains("2"))
					{
						color = Color.FromRgb(56, 139, 253);
					}
					else
					{
						color = (panel.ShortCode.Contains("3") ? Color.FromRgb(240, 136, 62) : Color.FromRgb(163, 113, 247));
					}
					Rectangle element4 = new Rectangle
					{
						Width = num4,
						Height = num5,
						Fill = new SolidColorBrush(Color.FromArgb((byte)(panel.IsGoverning ? 75 : 40), color.R, color.G, color.B)),
						Stroke = new SolidColorBrush(color),
						StrokeThickness = (panel.IsGoverning ? 2.2 : 1.2),
						StrokeDashArray = ((!panel.IsGoverning) ? new DoubleCollection { 4.0, 2.0 } : null),
						ToolTip = $"{panel.ShortCode}: {panel.TypeName}\n{panel.FormulaText}\nM_max = {panel.MomentM:F3} kNm/m\ntp,req = {panel.ThicknessReq:F1} mm{(panel.IsGoverning ? "\n★ Ô NGUY HIỂM KHỐNG CHẾ" : "")}"
					};
					Canvas.SetLeft(element4, length);
					Canvas.SetTop(element4, length2);
					((Panel)object_1).Children.Add(element4);
				}
			}
		}
		double heightMm = fixedBaseDesignInput_0.HeightMm;
		double flangeWidthMm = fixedBaseDesignInput_0.FlangeWidthMm;
		double flangeThicknessMm = fixedBaseDesignInput_0.FlangeThicknessMm;
		double webThicknessMm = fixedBaseDesignInput_0.WebThicknessMm;
		Rectangle element5 = new Rectangle
		{
			Width = Math.Max(1.0, webThicknessMm * Ma7bDY7bgWu),
			Height = (heightMm - 2.0 * flangeThicknessMm) * Ma7bDY7bgWu,
			Fill = new SolidColorBrush(Color.FromArgb(160, 88, 166, byte.MaxValue)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.0
		};
		Canvas.SetLeft(element5, func((0.0 - webThicknessMm) / 2.0));
		Canvas.SetTop(element5, func2(heightMm / 2.0 - flangeThicknessMm));
		((Panel)object_1).Children.Add(element5);
		int[] array = new int[2] { -1, 1 };
		foreach (int num7 in array)
		{
			Rectangle element6 = new Rectangle
			{
				Width = flangeWidthMm * Ma7bDY7bgWu,
				Height = Math.Max(1.0, flangeThicknessMm * Ma7bDY7bgWu),
				Fill = new SolidColorBrush(Color.FromArgb(200, 88, 166, byte.MaxValue)),
				Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
				StrokeThickness = 1.0
			};
			double arg = ((num7 <= 0) ? ((0.0 - heightMm) / 2.0 + flangeThicknessMm) : (heightMm / 2.0));
			Canvas.SetLeft(element6, func((0.0 - flangeWidthMm) / 2.0));
			Canvas.SetTop(element6, func2(arg));
			((Panel)object_1).Children.Add(element6);
		}
		if (fixedBaseDesignInput_0.HasFlangeStiffener && fixedBaseDesignInput_0.FlangeStiffenerCount > 0)
		{
			double flangeStiffenerWidthMm = fixedBaseDesignInput_0.FlangeStiffenerWidthMm;
			double flangeStiffenerThicknessMm = fixedBaseDesignInput_0.FlangeStiffenerThicknessMm;
			double flangeStiffenerSpacingMm = fixedBaseDesignInput_0.FlangeStiffenerSpacingMm;
			array = new int[2] { -1, 1 };
			for (int num6 = 0; num6 < array.Length; num6++)
			{
				double arg2 = ((array[num6] <= 0) ? ((0.0 - heightMm) / 2.0) : (heightMm / 2.0 + flangeStiffenerWidthMm));
				if (fixedBaseDesignInput_0.FlangeStiffenerCount != 1)
				{
					int[] array2 = new int[2] { -1, 1 };
					foreach (int num9 in array2)
					{
						Rectangle element7 = new Rectangle
						{
							Width = Math.Max(1.0, flangeStiffenerThicknessMm * Ma7bDY7bgWu),
							Height = flangeStiffenerWidthMm * Ma7bDY7bgWu,
							Fill = new SolidColorBrush(Color.FromArgb(200, 227, 179, 65)),
							Stroke = new SolidColorBrush(Color.FromRgb(227, 179, 65)),
							StrokeThickness = 1.0
						};
						Canvas.SetLeft(element7, func((double)num9 * (flangeStiffenerSpacingMm / 2.0) - flangeStiffenerThicknessMm / 2.0));
						Canvas.SetTop(element7, func2(arg2));
						((Panel)object_1).Children.Add(element7);
					}
				}
				else
				{
					Rectangle element8 = new Rectangle
					{
						Width = Math.Max(1.0, flangeStiffenerThicknessMm * Ma7bDY7bgWu),
						Height = flangeStiffenerWidthMm * Ma7bDY7bgWu,
						Fill = new SolidColorBrush(Color.FromArgb(200, 227, 179, 65)),
						Stroke = new SolidColorBrush(Color.FromRgb(227, 179, 65)),
						StrokeThickness = 1.0
					};
					Canvas.SetLeft(element8, func((0.0 - flangeStiffenerThicknessMm) / 2.0));
					Canvas.SetTop(element8, func2(arg2));
					((Panel)object_1).Children.Add(element8);
				}
			}
		}
		foreach (Tuple<double, double> item in t4TxyV120D3(fixedBaseDesignInput_0))
		{
			double num10 = fixedBaseDesignInput_0.BoltDiameterMm / 2.0 * Ma7bDY7bgWu;
			Ellipse element9 = new Ellipse
			{
				Width = Math.Max(6.0, num10 * 2.0),
				Height = Math.Max(6.0, num10 * 2.0),
				Stroke = Brushes.White,
				Fill = new SolidColorBrush(Color.FromRgb(240, 136, 62)),
				StrokeThickness = 1.0
			};
			Canvas.SetLeft(element9, func(item.Item1) - Math.Max(3.0, num10));
			Canvas.SetTop(element9, func2(item.Item2) - Math.Max(3.0, num10));
			((Panel)object_1).Children.Add(element9);
		}
		if (fixedBaseDesignResult_0 != null && fixedBaseDesignResult_0.Panels != null)
		{
			foreach (FixedBasePlatePanelResult panel2 in fixedBaseDesignResult_0.Panels)
			{
				double num11 = Math.Max(0.0, (panel2.XMax - panel2.XMin) * Ma7bDY7bgWu);
				double num12 = Math.Max(0.0, (panel2.YMax - panel2.YMin) * Ma7bDY7bgWu);
				if (!(num11 < 28.0) && !(num12 < 22.0))
				{
					double num13 = func(panel2.XMin);
					double num14 = func2(panel2.YMax);
					Color color2;
					if (panel2.IsGoverning)
					{
						color2 = Color.FromRgb(byte.MaxValue, 202, 40);
					}
					else if (panel2.ShortCode.Contains("1"))
					{
						color2 = Color.FromRgb(46, 160, 67);
					}
					else if (panel2.ShortCode.Contains("2"))
					{
						color2 = Color.FromRgb(56, 139, 253);
					}
					else
					{
						color2 = (panel2.ShortCode.Contains("3") ? Color.FromRgb(240, 136, 62) : Color.FromRgb(163, 113, 247));
					}
					Border border = new Border
					{
						Background = new SolidColorBrush(panel2.IsGoverning ? Color.FromRgb(byte.MaxValue, 202, 40) : Color.FromArgb(220, 22, 27, 34)),
						BorderBrush = new SolidColorBrush((!panel2.IsGoverning) ? Color.FromArgb(140, color2.R, color2.G, color2.B) : Colors.White),
						BorderThickness = new Thickness(1.0),
						CornerRadius = new CornerRadius(3.0),
						Padding = new Thickness(3.0, 1.0, 3.0, 1.0),
						ToolTip = $"{panel2.ShortCode}: {panel2.TypeName}\nM_max = {panel2.MomentM:F3} kNm/m\ntp,req = {panel2.ThicknessReq:F1} mm"
					};
					StackPanel stackPanel = new StackPanel
					{
						Orientation = Orientation.Vertical
					};
					TextBlock element10 = new TextBlock
					{
						Text = ((!panel2.IsGoverning) ? "" : "★ ") + panel2.ShortCode,
						FontWeight = FontWeights.Bold,
						FontSize = 9.5,
						Foreground = (panel2.IsGoverning ? Brushes.Black : Brushes.White),
						HorizontalAlignment = HorizontalAlignment.Center
					};
					TextBlock element11 = new TextBlock
					{
						Text = $"M={panel2.MomentM:F2}",
						FontSize = 8.0,
						Foreground = (panel2.IsGoverning ? Brushes.Black : new SolidColorBrush(Color.FromRgb(201, 209, 217))),
						HorizontalAlignment = HorizontalAlignment.Center
					};
					TextBlock element12 = new TextBlock
					{
						Text = $"t={panel2.ThicknessReq:F1}",
						FontSize = 8.0,
						FontWeight = FontWeights.Bold,
						Foreground = (panel2.IsGoverning ? Brushes.Black : new SolidColorBrush(Color.FromRgb(88, 166, byte.MaxValue))),
						HorizontalAlignment = HorizontalAlignment.Center
					};
					stackPanel.Children.Add(element10);
					stackPanel.Children.Add(element11);
					stackPanel.Children.Add(element12);
					border.Child = stackPanel;
					double num15 = 48.0;
					double num16 = 38.0;
					double val = num13 + (num11 - num15) / 2.0;
					double val2 = num14 + (num12 - num16) / 2.0;
					Canvas.SetLeft(border, Math.Max(num13, val));
					Canvas.SetTop(border, Math.Max(num14, val2));
					((Panel)object_1).Children.Add(border);
				}
			}
		}
		Border border2 = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(220, 13, 17, 23)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(100, 110, 118, 129)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(4.0),
			Padding = new Thickness(6.0, 3.0, 6.0, 3.0)
		};
		StackPanel MW9bDp7lifS = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		Action<string, Color, bool> action = (string lbl, Color clr, bool isGov) =>
		{
			StackPanel stackPanel2 = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Margin = new Thickness(0.0, 0.0, 10.0, 0.0)
			};
			if (!isGov)
			{
				stackPanel2.Children.Add(new Rectangle
				{
					Width = 9.0,
					Height = 9.0,
					Fill = new SolidColorBrush(clr),
					Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
					VerticalAlignment = VerticalAlignment.Center
				});
			}
			else
			{
				stackPanel2.Children.Add(new TextBlock
				{
					Text = "★",
					FontSize = 10.0,
					Foreground = new SolidColorBrush(clr),
					Margin = new Thickness(0.0, 0.0, 3.0, 0.0),
					VerticalAlignment = VerticalAlignment.Center
				});
			}
			stackPanel2.Children.Add(new TextBlock
			{
				Text = lbl,
				FontSize = 9.5,
				Foreground = new SolidColorBrush(Color.FromRgb(201, 209, 217)),
				VerticalAlignment = VerticalAlignment.Center
			});
			MW9bDp7lifS.Children.Add(stackPanel2);
		};
		action("Ô 1: Công-xôn", Color.FromRgb(46, 160, 67), arg3: false);
		action("Ô 2: Kê 3 cạnh", Color.FromRgb(56, 139, 253), arg3: false);
		action("Ô 3: Kê 4 cạnh (bụng)", Color.FromRgb(240, 136, 62), arg3: false);
		action("Khống chế (tp,req)", Color.FromRgb(byte.MaxValue, 202, 40), arg3: true);
		border2.Child = MW9bDp7lifS;
		Canvas.SetLeft(border2, 8.0);
		Canvas.SetBottom(border2, 6.0);
		((Panel)object_1).Children.Add(border2);
	}

	internal static bool RTbQAS6j6PsshyixxdOA()
	{
		return d2UZic6jQe9G7P6CLkX2 == null;
	}
}

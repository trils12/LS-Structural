using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public static class BeamColumnMoment3DPreviewBuilder
{
	private static object crv1Eg6xuFhosMKjorlK;

	public static Model3DGroup YExxrHNmE63(BeamColumnMomentDesignInput beamColumnMomentDesignInput_0, object object_1, Color color_0, Color color_1, Color color_2)
	{
		if (beamColumnMomentDesignInput_0 == null || !(beamColumnMomentDesignInput_0.BeamHeightMm > 0.0) || beamColumnMomentDesignInput_0.PlateThicknessMm <= 0.0)
		{
			return new Model3DGroup();
		}
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(Color.FromRgb(150, 150, 150)));
		model3DGroup.Children.Add(new DirectionalLight(Colors.White, new Vector3D(-1.5, -2.5, -3.0)));
		model3DGroup.Children.Add(new DirectionalLight(Color.FromRgb(90, 90, 90), new Vector3D(2.0, 1.5, 2.0)));
		double num = ((beamColumnMomentDesignInput_0.ColHeightMm <= 0.0) ? 400.0 : beamColumnMomentDesignInput_0.ColHeightMm);
		double num2 = ((beamColumnMomentDesignInput_0.ColFlangeWidthMm <= 0.0) ? 400.0 : beamColumnMomentDesignInput_0.ColFlangeWidthMm);
		double num3 = ((beamColumnMomentDesignInput_0.ColFlangeThicknessMm <= 0.0) ? 20.0 : beamColumnMomentDesignInput_0.ColFlangeThicknessMm);
		double num4 = ((beamColumnMomentDesignInput_0.ColWebThicknessMm <= 0.0) ? 12.0 : beamColumnMomentDesignInput_0.ColWebThicknessMm);
		double beamHeightMm = beamColumnMomentDesignInput_0.BeamHeightMm;
		double beamFlangeWidthMm = beamColumnMomentDesignInput_0.BeamFlangeWidthMm;
		double beamFlangeThicknessMm = beamColumnMomentDesignInput_0.BeamFlangeThicknessMm;
		double beamWebThicknessMm = beamColumnMomentDesignInput_0.BeamWebThicknessMm;
		double plateThicknessMm = beamColumnMomentDesignInput_0.PlateThicknessMm;
		double plateWidthMm = beamColumnMomentDesignInput_0.PlateWidthMm;
		double plateHeightMm = beamColumnMomentDesignInput_0.PlateHeightMm;
		double sizeZ = Math.Max(1000.0, plateHeightMm + 300.0);
		double num5 = 700.0;
		double sizeX = Math.Max(10.0, num - 2.0 * num3);
		Box(model3DGroup, 0.0, 0.0, 0.0, sizeX, num4, sizeZ, color_2);
		Box(model3DGroup, (0.0 - num) / 2.0 + num3 / 2.0, 0.0, 0.0, num3, num2, sizeZ, color_2);
		double x = num / 2.0 - num3 / 2.0;
		Box(model3DGroup, x, 0.0, 0.0, num3, num2, sizeZ, color_2);
		double num6 = num / 2.0;
		double x2 = num6 + plateThicknessMm / 2.0;
		double num7 = beamColumnMomentDesignInput_0.DistFMm + beamColumnMomentDesignInput_0.DistBMm;
		double num8 = beamHeightMm / 2.0 + num7 - plateHeightMm / 2.0;
		if (beamColumnMomentDesignInput_0.EndPlatePattern != MomentEndPlatePattern.ExtendedBothSides)
		{
			if (beamColumnMomentDesignInput_0.EndPlatePattern == MomentEndPlatePattern.Flush)
			{
				num8 = 0.0;
			}
		}
		else
		{
			num8 = 0.0;
		}
		Box(model3DGroup, x2, 0.0, num8, plateThicknessMm, plateWidthMm, plateHeightMm, color_0);
		double x3 = num6 + plateThicknessMm + num5 / 2.0;
		double sizeZ2 = Math.Max(10.0, beamHeightMm - 2.0 * beamFlangeThicknessMm);
		Box(model3DGroup, x3, 0.0, 0.0, num5, beamWebThicknessMm, sizeZ2, color_0);
		Box(model3DGroup, x3, 0.0, beamHeightMm / 2.0 - beamFlangeThicknessMm / 2.0, num5, beamFlangeWidthMm, beamFlangeThicknessMm, color_0);
		Box(model3DGroup, x3, 0.0, (0.0 - beamHeightMm) / 2.0 + beamFlangeThicknessMm / 2.0, num5, beamFlangeWidthMm, beamFlangeThicknessMm, color_0);
		if (beamColumnMomentDesignInput_0.StiffenerPattern != MomentStiffenerPattern.None)
		{
			double double_ = ((beamColumnMomentDesignInput_0.StiffenerThicknessMm <= 0.0) ? 10.0 : beamColumnMomentDesignInput_0.StiffenerThicknessMm);
			double double_2 = ((beamColumnMomentDesignInput_0.StiffenerLengthMm <= 0.0) ? 150.0 : beamColumnMomentDesignInput_0.StiffenerLengthMm);
			double num9 = ((!(beamColumnMomentDesignInput_0.StiffenerHeightMm <= 0.0)) ? beamColumnMomentDesignInput_0.StiffenerHeightMm : 90.0);
			if (beamColumnMomentDesignInput_0.StiffenerPattern == MomentStiffenerPattern.TopFlange || beamColumnMomentDesignInput_0.StiffenerPattern == MomentStiffenerPattern.BothFlanges)
			{
				MSixrC2eqD4(model3DGroup, num6 + plateThicknessMm, 0.0, beamHeightMm / 2.0, double_2, double_, num9, color_1, bool_0: true);
			}
			if (beamColumnMomentDesignInput_0.StiffenerPattern == MomentStiffenerPattern.BothFlanges)
			{
				MSixrC2eqD4(model3DGroup, num6 + plateThicknessMm, 0.0, (0.0 - beamHeightMm) / 2.0, double_2, double_, 0.0 - num9, color_1, bool_0: true);
			}
		}
		if (beamColumnMomentDesignInput_0.HasColumnStiffeners)
		{
			double sizeZ3 = ((!(beamColumnMomentDesignInput_0.ColumnStiffenerThicknessMm <= 0.0)) ? beamColumnMomentDesignInput_0.ColumnStiffenerThicknessMm : 12.0);
			double num10 = (num2 - num4) / 2.0;
			Color color = Color.FromRgb(74, 159, 229);
			int[] array = new int[2] { -1, 1 };
			for (int i = 0; i < array.Length; i++)
			{
				double y = (double)array[i] * (num4 / 2.0 + num10 / 2.0);
				Box(model3DGroup, 0.0, y, beamHeightMm / 2.0 - beamFlangeThicknessMm / 2.0, sizeX, num10, sizeZ3, color);
				Box(model3DGroup, 0.0, y, (0.0 - beamHeightMm) / 2.0 + beamFlangeThicknessMm / 2.0, sizeX, num10, sizeZ3, color);
			}
		}
		double num11 = ((beamColumnMomentDesignInput_0.BoltDiameterMm <= 0.0) ? 24.0 : beamColumnMomentDesignInput_0.BoltDiameterMm);
		double num12 = ((beamColumnMomentDesignInput_0.BoltGaugeGMm <= 0.0) ? 100.0 : beamColumnMomentDesignInput_0.BoltGaugeGMm);
		List<double> list = bfFxrU1nUuK(beamColumnMomentDesignInput_0, beamHeightMm, beamFlangeThicknessMm, num8, plateHeightMm);
		Color color_3 = Color.FromRgb(byte.MaxValue, 202, 40);
		Color color_4 = Color.FromRgb(220, 175, 25);
		foreach (double item in list)
		{
			int[] array = new int[2] { -1, 1 };
			for (int i = 0; i < array.Length; i++)
			{
				double double_3 = (double)array[i] * (num12 / 2.0);
				double num13 = num6 - num3 - 12.0;
				double num14 = num6 + plateThicknessMm + 18.0;
				Nu7xrLTOQ2K(model3DGroup, double_3, item, num13, num14, num11 / 2.0, color_3, 12);
				Nu7xrLTOQ2K(model3DGroup, double_3, item, num13 - num11 * 0.8, num13, num11 * 0.9, color_4, 6);
				Nu7xrLTOQ2K(model3DGroup, double_3, item, num14, num14 + num11 * 0.85, num11 * 0.9, color_4, 6);
			}
		}
		Color color2 = Color.FromArgb(180, byte.MaxValue, 107, 74);
		double num15 = ((beamColumnMomentDesignInput_0.WeldFlangeLegHwfMm <= 0.0) ? 8.0 : beamColumnMomentDesignInput_0.WeldFlangeLegHwfMm);
		if (beamColumnMomentDesignInput_0.WeldWebLegHwwMm > 0.0)
		{
			_ = beamColumnMomentDesignInput_0.WeldWebLegHwwMm;
		}
		Box(model3DGroup, num6 + plateThicknessMm + num15 / 2.0, 0.0, beamHeightMm / 2.0 + num15 / 2.0, num15, beamFlangeWidthMm, num15, color2);
		Box(model3DGroup, num6 + plateThicknessMm + num15 / 2.0, 0.0, (0.0 - beamHeightMm) / 2.0 - num15 / 2.0, num15, beamFlangeWidthMm, num15, color2);
		((Freezable)model3DGroup).Freeze();
		return model3DGroup;
	}

	public static List<double> bfFxrU1nUuK(BeamColumnMomentDesignInput beamColumnMomentDesignInput_0, double double_0, double double_1, double double_2, double double_3)
	{
		List<double> list = new List<double>();
		if (beamColumnMomentDesignInput_0 == null || !(double_0 > 0.0))
		{
			return list;
		}
		List<BeamColumnMomentCalculator.id0dhSbJ5YxaG2HMfrew> list2 = BeamColumnMomentCalculator.gWfx6RY3XDR(beamColumnMomentDesignInput_0);
		if (list2.Count <= 0)
		{
			double item = double_0 / 2.0 + beamColumnMomentDesignInput_0.DistBMm;
			list.Add(item);
			double num = double_0 / 2.0 - double_1 - beamColumnMomentDesignInput_0.DistCMm;
			list.Add(num);
			int num2 = Math.Max(0, beamColumnMomentDesignInput_0.BoltRowCount - 2);
			double num3 = num;
			for (int i = 0; i < num2; i++)
			{
				num3 -= beamColumnMomentDesignInput_0.DistPMm;
				list.Add(num3);
			}
			return list;
		}
		foreach (BeamColumnMomentCalculator.id0dhSbJ5YxaG2HMfrew item2 in list2)
		{
			list.Add(item2.YModel - double_0 / 2.0);
		}
		return list;
	}

	private static void Box(Model3DGroup g, double x, double y, double z, double sizeX, double sizeY, double sizeZ, Color color)
	{
		if (!(sizeX > 0.0) || sizeY <= 0.0 || !(sizeZ > 0.0))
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
					meshGeometry3D.Positions.Add(new Point3D(x + (double)num3 * sizeX / 2.0, y + (double)num2 * sizeY / 2.0, z + (double)num * sizeZ / 2.0));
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
		IywxriNht6S(g, meshGeometry3D, color);
	}

	private static void Nu7xrLTOQ2K(Model3DGroup model3DGroup_0, double double_0, double double_1, double double_2, double double_3, double double_4, Color color_0, int int_0)
	{
		if (!(double_4 > 0.0) || int_0 < 3)
		{
			return;
		}
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		for (int i = 0; i < 2; i++)
		{
			double x = ((i != 0) ? double_3 : double_2);
			for (int j = 0; j < int_0; j++)
			{
				double num = Math.PI * 2.0 * (double)j / (double)int_0;
				meshGeometry3D.Positions.Add(new Point3D(x, double_0 + double_4 * Math.Cos(num), double_1 + double_4 * Math.Sin(num)));
			}
		}
		for (int k = 0; k < int_0; k++)
		{
			int num2 = (k + 1) % int_0;
			int[] array = new int[6]
			{
				k,
				num2,
				k + int_0,
				num2,
				num2 + int_0,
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
					num2,
					k,
					int_0,
					int_0 + k,
					int_0 + num2
				};
				foreach (int value2 in array)
				{
					meshGeometry3D.TriangleIndices.Add(value2);
				}
			}
		}
		IywxriNht6S(model3DGroup_0, meshGeometry3D, color_0);
	}

	private static void MSixrC2eqD4(Model3DGroup model3DGroup_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, Color color_0, bool bool_0)
	{
		if (double_3 > 0.0 && !(double_4 <= 0.0) && Math.Abs(double_5) > 0.0)
		{
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			double num = double_4 / 2.0;
			double[] array = new double[2]
			{
				double_1 - num,
				double_1 + num
			};
			foreach (double y in array)
			{
				meshGeometry3D.Positions.Add(new Point3D(double_0, y, double_2));
				meshGeometry3D.Positions.Add(new Point3D(double_0 + double_3, y, double_2));
				meshGeometry3D.Positions.Add(new Point3D(double_0, y, double_2 + double_5));
			}
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(4);
			meshGeometry3D.TriangleIndices.Add(5);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(4);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(4);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(5);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(5);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(5);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(5);
			meshGeometry3D.TriangleIndices.Add(4);
			IywxriNht6S(model3DGroup_0, meshGeometry3D, color_0);
		}
	}

	private static void IywxriNht6S(Model3DGroup model3DGroup_0, Geometry3D geometry3D_0, Color color_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		DiffuseMaterial diffuseMaterial = new DiffuseMaterial(solidColorBrush);
		((Freezable)diffuseMaterial).Freeze();
		GeometryModel3D geometryModel3D = new GeometryModel3D(geometry3D_0, diffuseMaterial);
		geometryModel3D.BackMaterial = diffuseMaterial;
		((Freezable)geometryModel3D).Freeze();
		model3DGroup_0.Children.Add(geometryModel3D);
	}

	public static void ejSxrexW22V(Canvas canvas_0, PerspectiveCamera perspectiveCamera_0, BeamColumnMomentDesignInput beamColumnMomentDesignInput_0, Color color_0, double double_0, double double_1)
	{
		if (canvas_0 == null || perspectiveCamera_0 == null || double_0 <= 0.0 || double_1 <= 0.0 || beamColumnMomentDesignInput_0 == null)
		{
			return;
		}
		canvas_0.Children.Clear();
		double num = ((beamColumnMomentDesignInput_0.ColHeightMm <= 0.0) ? 400.0 : beamColumnMomentDesignInput_0.ColHeightMm);
		double beamHeightMm = beamColumnMomentDesignInput_0.BeamHeightMm;
		double plateWidthMm = beamColumnMomentDesignInput_0.PlateWidthMm;
		double plateHeightMm = beamColumnMomentDesignInput_0.PlateHeightMm;
		double plateThicknessMm = beamColumnMomentDesignInput_0.PlateThicknessMm;
		double num2 = num / 2.0;
		Action<Point3D, Point3D, string> action = (Point3D a, Point3D b, string label) =>
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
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
		action(new Point3D(num2 + plateThicknessMm + 100.0, (0.0 - beamColumnMomentDesignInput_0.BeamFlangeWidthMm) / 2.0 - 30.0, (0.0 - beamHeightMm) / 2.0), new Point3D(num2 + plateThicknessMm + 100.0, (0.0 - beamColumnMomentDesignInput_0.BeamFlangeWidthMm) / 2.0 - 30.0, beamHeightMm / 2.0), $"Hb {beamHeightMm:0.#}");
		double num3 = beamColumnMomentDesignInput_0.DistFMm + beamColumnMomentDesignInput_0.DistBMm;
		double num4 = beamHeightMm / 2.0 + num3;
		double z = num4 - plateHeightMm;
		action(new Point3D(num2 + plateThicknessMm / 2.0, plateWidthMm / 2.0 + 35.0, z), new Point3D(num2 + plateThicknessMm / 2.0, plateWidthMm / 2.0 + 35.0, num4), $"Hmb {plateHeightMm:0.#}");
		action(new Point3D(num2 + plateThicknessMm / 2.0, (0.0 - plateWidthMm) / 2.0, num4 + 35.0), new Point3D(num2 + plateThicknessMm / 2.0, plateWidthMm / 2.0, num4 + 35.0), $"Bmb {plateWidthMm:0.#}");
		action(new Point3D(num2, plateWidthMm / 2.0 + 15.0, num4), new Point3D(num2 + plateThicknessMm, plateWidthMm / 2.0 + 15.0, num4), $"tmb {plateThicknessMm:0.#}");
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

	public static void NRYxrlChFsS(Canvas canvas_0, BeamColumnMomentDesignInput beamColumnMomentDesignInput_0, BeamColumnMomentDesignResult beamColumnMomentDesignResult_0, Color color_0, Color color_1)
	{
		//IL_1fdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ffa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d6: Unknown result type (might be due to invalid IL or missing references)
		if (canvas_0 == null)
		{
			return;
		}
		canvas_0.Children.Clear();
		if (beamColumnMomentDesignInput_0 == null || !(beamColumnMomentDesignInput_0.PlateWidthMm > 0.0) || beamColumnMomentDesignInput_0.PlateHeightMm <= 0.0 || !(beamColumnMomentDesignInput_0.BeamHeightMm > 0.0))
		{
			return;
		}
		double num = canvas_0.ActualWidth;
		double num2 = canvas_0.ActualHeight;
		if (num < 100.0)
		{
			num = 600.0;
		}
		if (!(num2 >= 100.0))
		{
			num2 = 500.0;
		}
		double plateWidthMm = beamColumnMomentDesignInput_0.PlateWidthMm;
		_ = beamColumnMomentDesignInput_0.PlateHeightMm;
		double SLcbDHvkcgG = beamColumnMomentDesignInput_0.BeamHeightMm;
		double beamFlangeWidthMm = beamColumnMomentDesignInput_0.BeamFlangeWidthMm;
		double beamFlangeThicknessMm = beamColumnMomentDesignInput_0.BeamFlangeThicknessMm;
		double beamWebThicknessMm = beamColumnMomentDesignInput_0.BeamWebThicknessMm;
		double num3 = ((beamColumnMomentDesignInput_0.DistFMm <= 0.0) ? 40.0 : beamColumnMomentDesignInput_0.DistFMm);
		double num4 = 0.0;
		double num5 = SLcbDHvkcgG;
		if (beamColumnMomentDesignResult_0?.BoltRows != null && beamColumnMomentDesignResult_0.BoltRows.Count > 0)
		{
			foreach (BeamColumnMomentBoltRowResult boltRow in beamColumnMomentDesignResult_0.BoltRows)
			{
				if (!(boltRow.YModel <= num5))
				{
					num5 = boltRow.YModel;
				}
				if (boltRow.YModel < num4)
				{
					num4 = boltRow.YModel;
				}
			}
		}
		double num6;
		double num7;
		if (beamColumnMomentDesignInput_0.EndPlatePattern != MomentEndPlatePattern.Flush)
		{
			if (beamColumnMomentDesignInput_0.EndPlatePattern != MomentEndPlatePattern.ExtendedBothSides)
			{
				num6 = Math.Max(SLcbDHvkcgG, num5) + num3;
				if (beamColumnMomentDesignInput_0.StiffenerPattern != MomentStiffenerPattern.None && !(beamColumnMomentDesignInput_0.StiffenerHeightMm <= 0.0))
				{
					num6 = Math.Max(num6, SLcbDHvkcgG + beamColumnMomentDesignInput_0.StiffenerHeightMm);
				}
				num7 = ((num4 >= 0.0) ? 0.0 : (num4 - num3));
				if (!(beamColumnMomentDesignInput_0.PlateHeightMm <= num6 - num7))
				{
					num6 = num7 + beamColumnMomentDesignInput_0.PlateHeightMm;
				}
			}
			else
			{
				num6 = Math.Max(SLcbDHvkcgG, num5) + num3;
				num7 = Math.Min(0.0, num4) - num3;
				if (beamColumnMomentDesignInput_0.PlateHeightMm > num6 - num7)
				{
					double num8 = (beamColumnMomentDesignInput_0.PlateHeightMm - (num6 - num7)) / 2.0;
					num6 += num8;
					num7 -= num8;
				}
			}
		}
		else
		{
			num6 = SLcbDHvkcgG;
			num7 = 0.0;
		}
		double num9 = num6 - num7;
		double zTJbDLLdkeb = (num6 + num7) / 2.0;
		bool flag;
		double num10 = ((flag = Math.Abs(num9 - SLcbDHvkcgG) < 1.0) ? 135.0 : 155.0);
		double num11 = 335.0;
		double num12 = Math.Max(260.0, num - 80.0);
		double num13 = Math.Max(260.0, num2 - 80.0);
		double val = (num12 - (num10 + num11)) / (plateWidthMm + 40.0);
		double val2 = (num13 - 95.0) / Math.Max(100.0, num9);
		double cSgbDnXePri = Math.Max(0.12, Math.Min(val, val2));
		double num14 = plateWidthMm / 2.0 * cSgbDnXePri + num10;
		double num15 = (plateWidthMm / 2.0 + 75.0) * cSgbDnXePri + num11;
		double num16 = num9 / 2.0 * cSgbDnXePri + 60.0;
		double num17 = num9 / 2.0 * cSgbDnXePri + 35.0;
		double jWYbDVMjsex = num / 2.0 + (num14 - num15) / 2.0;
		double ibVbDsmC6yT = num2 / 2.0 + (num16 - num17) / 2.0;
		Func<double, double> ztabDiEJko9 = (double x) => jWYbDVMjsex + x * cSgbDnXePri;
		Func<double, double> OI0bDUnOaEt = (double y) => ibVbDsmC6yT - y * cSgbDnXePri;
		Rectangle element = new Rectangle
		{
			Width = plateWidthMm * cSgbDnXePri,
			Height = num9 * cSgbDnXePri,
			Stroke = new SolidColorBrush(color_0),
			StrokeThickness = 1.6,
			Fill = new SolidColorBrush(Color.FromArgb(28, color_0.R, color_0.G, color_0.B))
		};
		Canvas.SetLeft(element, ztabDiEJko9((0.0 - plateWidthMm) / 2.0));
		Canvas.SetTop(element, OI0bDUnOaEt(num6 - zTJbDLLdkeb));
		canvas_0.Children.Add(element);
		double value = ((beamColumnMomentDesignInput_0.DistBMm <= 0.0) ? 70.0 : beamColumnMomentDesignInput_0.DistBMm);
		double num18 = ((beamColumnMomentDesignInput_0.DistCMm <= 0.0) ? 80.0 : beamColumnMomentDesignInput_0.DistCMm);
		double num19 = ((beamColumnMomentDesignInput_0.DistPMm <= 0.0) ? 110.0 : beamColumnMomentDesignInput_0.DistPMm);
		List<BeamColumnMomentBoltRowResult> obj = ((beamColumnMomentDesignResult_0?.BoltRows != null && beamColumnMomentDesignResult_0.BoltRows.Count > 0) ? beamColumnMomentDesignResult_0.BoltRows.OrderByDescending((BeamColumnMomentBoltRowResult r) => r.YModel).ToList() : null);
		if (obj != null)
		{
			obj.Where((BeamColumnMomentBoltRowResult r) => r.IsOuterFlange || r.YModel > SLcbDHvkcgG).ToList();
			if (obj != null)
			{
				goto IL_0a7b;
			}
		}
		else if (obj != null)
		{
			goto IL_0a7b;
		}
		object obj2 = null;
		goto IL_0a91;
		IL_0a7b:
		obj2 = obj.Where((BeamColumnMomentBoltRowResult r) => !r.IsOuterFlange && r.YModel <= SLcbDHvkcgG).ToList();
		goto IL_0a91;
		IL_0a91:
		object list = obj2;
		BeamColumnMomentBoltRowResult beamColumnMomentBoltRowResult2 = ((list == null) ? null : ((IEnumerable<BeamColumnMomentBoltRowResult>)list).FirstOrDefault());
		List<BeamColumnMomentBoltRowResult> list2 = ((obj2 == null) ? null : ((IEnumerable<BeamColumnMomentBoltRowResult>)obj2).Skip(1).ToList());
		double num20 = 3.0;
		double width = Math.Max(4.0, (plateWidthMm - 6.0) * cSgbDnXePri);
		double num21 = ztabDiEJko9((0.0 - plateWidthMm) / 2.0 + num20);
		if (beamColumnMomentDesignInput_0.EndPlatePattern != MomentEndPlatePattern.Flush && num6 > SLcbDHvkcgG + 1.0)
		{
			double num22 = num6;
			double num23 = SLcbDHvkcgG;
			double num24 = num22 - num23;
			if (num24 > 2.0)
			{
				Rectangle element2 = new Rectangle
				{
					Width = width,
					Height = Math.Max(2.0, num24 * cSgbDnXePri),
					RadiusX = 4.0,
					RadiusY = 4.0,
					Fill = new SolidColorBrush(Color.FromArgb(24, 245, 158, 11)),
					Stroke = new SolidColorBrush(Color.FromRgb(245, 158, 11)),
					StrokeThickness = 1.0,
					StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
				};
				Canvas.SetLeft(element2, num21);
				Canvas.SetTop(element2, OI0bDUnOaEt(num22 - zTJbDLLdkeb));
				canvas_0.Children.Add(element2);
				string text = ((beamColumnMomentDesignInput_0.StiffenerPattern != MomentStiffenerPattern.None && beamColumnMomentDesignInput_0.StiffenerThicknessMm > 0.0) ? $"Ô 1: Nhô ngoài (Có sườn ts={beamColumnMomentDesignInput_0.StiffenerThicknessMm:0})" : $"Ô 1: Nhô ngoài (b={value:0}mm)");
				Border border = new Border
				{
					Background = new SolidColorBrush(Color.FromArgb(190, 20, 25, 35)),
					BorderBrush = new SolidColorBrush(Color.FromRgb(245, 158, 11)),
					BorderThickness = new Thickness(1.0),
					CornerRadius = new CornerRadius(3.0),
					Padding = new Thickness(4.0, 1.0, 4.0, 1.0)
				};
				border.Child = new TextBlock
				{
					Text = text,
					FontSize = 9.0,
					FontWeight = FontWeights.SemiBold,
					Foreground = new SolidColorBrush(Color.FromRgb(251, 191, 36))
				};
				Canvas.SetLeft(border, num21 + 4.0);
				Canvas.SetTop(border, OI0bDUnOaEt(num22 - zTJbDLLdkeb) + 3.0);
				canvas_0.Children.Add(border);
			}
		}
		double num25 = SLcbDHvkcgG - beamFlangeThicknessMm;
		double num26;
		if (beamColumnMomentBoltRowResult2 == null)
		{
			num26 = Math.Max(beamFlangeThicknessMm, num25 - num18);
		}
		else
		{
			num26 = ((list2 != null && list2.Count > 0) ? Math.Max(beamFlangeThicknessMm + 5.0, (beamColumnMomentBoltRowResult2.YModel + list2[0].YModel) / 2.0) : Math.Max(beamFlangeThicknessMm + 5.0, beamColumnMomentBoltRowResult2.YModel - num18 / 2.0));
		}
		double num27 = num25 - num26;
		if (!(num27 <= 2.0))
		{
			Rectangle element3 = new Rectangle
			{
				Width = width,
				Height = Math.Max(2.0, num27 * cSgbDnXePri),
				RadiusX = 4.0,
				RadiusY = 4.0,
				Fill = new SolidColorBrush(Color.FromArgb(22, 56, 139, 253)),
				Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
			};
			Canvas.SetLeft(element3, num21);
			Canvas.SetTop(element3, OI0bDUnOaEt(num25 - zTJbDLLdkeb));
			canvas_0.Children.Add(element3);
			Border border2 = new Border
			{
				Background = new SolidColorBrush(Color.FromArgb(190, 20, 25, 35)),
				BorderBrush = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(3.0),
				Padding = new Thickness(4.0, 1.0, 4.0, 1.0)
			};
			border2.Child = new TextBlock
			{
				Text = $"Ô 2: Trong cánh (c={num18:0}mm)",
				FontSize = 9.0,
				FontWeight = FontWeights.SemiBold,
				Foreground = new SolidColorBrush(Color.FromRgb(121, 192, byte.MaxValue))
			};
			Canvas.SetLeft(border2, num21 + 4.0);
			Canvas.SetTop(border2, OI0bDUnOaEt(num25 - zTJbDLLdkeb) + 3.0);
			canvas_0.Children.Add(border2);
		}
		if (list2 != null && list2.Count > 0)
		{
			double num28 = num26;
			double yModel = list2.Last().YModel;
			double num29 = Math.Max(beamFlangeThicknessMm + 5.0, yModel - num19 / 2.0);
			double num30 = num28 - num29;
			if (num30 > 2.0)
			{
				Rectangle element4 = new Rectangle
				{
					Width = width,
					Height = Math.Max(2.0, num30 * cSgbDnXePri),
					RadiusX = 4.0,
					RadiusY = 4.0,
					Fill = new SolidColorBrush(Color.FromArgb(20, 168, 85, 247)),
					Stroke = new SolidColorBrush(Color.FromRgb(168, 85, 247)),
					StrokeThickness = 1.0,
					StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
				};
				Canvas.SetLeft(element4, num21);
				Canvas.SetTop(element4, OI0bDUnOaEt(num28 - zTJbDLLdkeb));
				canvas_0.Children.Add(element4);
				Border border3 = new Border
				{
					Background = new SolidColorBrush(Color.FromArgb(190, 20, 25, 35)),
					BorderBrush = new SolidColorBrush(Color.FromRgb(168, 85, 247)),
					BorderThickness = new Thickness(1.0),
					CornerRadius = new CornerRadius(3.0),
					Padding = new Thickness(4.0, 1.0, 4.0, 1.0)
				};
				border3.Child = new TextBlock
				{
					Text = $"Ô 3: Vùng bụng ({list2.Count} hàng, p={num19:0}mm)",
					FontSize = 9.0,
					FontWeight = FontWeights.SemiBold,
					Foreground = new SolidColorBrush(Color.FromRgb(216, 180, 254))
				};
				Canvas.SetLeft(border3, num21 + 4.0);
				Canvas.SetTop(border3, OI0bDUnOaEt(num28 - zTJbDLLdkeb) + 3.0);
				canvas_0.Children.Add(border3);
			}
		}
		Rectangle element5 = new Rectangle
		{
			Width = beamFlangeWidthMm * cSgbDnXePri,
			Height = Math.Max(1.5, beamFlangeThicknessMm * cSgbDnXePri),
			Fill = new SolidColorBrush(Color.FromArgb(180, 88, 166, byte.MaxValue)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.0
		};
		Canvas.SetLeft(element5, ztabDiEJko9((0.0 - beamFlangeWidthMm) / 2.0));
		Canvas.SetTop(element5, OI0bDUnOaEt(SLcbDHvkcgG - zTJbDLLdkeb));
		canvas_0.Children.Add(element5);
		Rectangle element6 = new Rectangle
		{
			Width = beamFlangeWidthMm * cSgbDnXePri,
			Height = Math.Max(1.5, beamFlangeThicknessMm * cSgbDnXePri),
			Fill = new SolidColorBrush(Color.FromArgb(180, 88, 166, byte.MaxValue)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.0
		};
		Canvas.SetLeft(element6, ztabDiEJko9((0.0 - beamFlangeWidthMm) / 2.0));
		Canvas.SetTop(element6, OI0bDUnOaEt(beamFlangeThicknessMm - zTJbDLLdkeb));
		canvas_0.Children.Add(element6);
		double num31 = Math.Max(2.0, SLcbDHvkcgG - 2.0 * beamFlangeThicknessMm);
		Rectangle element7 = new Rectangle
		{
			Width = Math.Max(1.2, beamWebThicknessMm * cSgbDnXePri),
			Height = num31 * cSgbDnXePri,
			Fill = new SolidColorBrush(Color.FromArgb(140, 88, 166, byte.MaxValue)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.0
		};
		Canvas.SetLeft(element7, ztabDiEJko9((0.0 - beamWebThicknessMm) / 2.0));
		Canvas.SetTop(element7, OI0bDUnOaEt(SLcbDHvkcgG - beamFlangeThicknessMm - zTJbDLLdkeb));
		canvas_0.Children.Add(element7);
		if (beamColumnMomentDesignInput_0.StiffenerPattern != MomentStiffenerPattern.None)
		{
			double num32 = ((beamColumnMomentDesignInput_0.StiffenerThicknessMm <= 0.0) ? 10.0 : beamColumnMomentDesignInput_0.StiffenerThicknessMm);
			double num33 = ((beamColumnMomentDesignInput_0.StiffenerHeightMm <= 0.0) ? 90.0 : beamColumnMomentDesignInput_0.StiffenerHeightMm);
			double num34 = SLcbDHvkcgG;
			double num35 = Math.Min(num6, SLcbDHvkcgG + num33);
			double num36 = Math.Max(10.0, num35 - num34);
			Rectangle element8 = new Rectangle
			{
				Width = Math.Max(2.0, num32 * cSgbDnXePri),
				Height = Math.Max(4.0, num36 * cSgbDnXePri),
				Fill = new SolidColorBrush(Color.FromArgb(220, 227, 179, 65)),
				Stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 202, 40)),
				StrokeThickness = 1.2
			};
			Canvas.SetLeft(element8, ztabDiEJko9((0.0 - num32) / 2.0));
			Canvas.SetTop(element8, OI0bDUnOaEt(num35 - zTJbDLLdkeb));
			canvas_0.Children.Add(element8);
			TextBlock element9 = new TextBlock
			{
				Text = $"Sườn hs={num33:0}, ts={num32:0}",
				Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 202, 40)),
				FontSize = 9.0,
				FontWeight = FontWeights.SemiBold
			};
			Canvas.SetLeft(element9, ztabDiEJko9(num32 / 2.0) + 6.0);
			Canvas.SetTop(element9, OI0bDUnOaEt((num35 + num34) / 2.0 - zTJbDLLdkeb) - 7.0);
			canvas_0.Children.Add(element9);
		}
		double num37 = beamFlangeThicknessMm / 2.0 - zTJbDLLdkeb;
		Line element10 = new Line
		{
			X1 = ztabDiEJko9((0.0 - plateWidthMm) / 2.0 - 20.0),
			Y1 = OI0bDUnOaEt(num37),
			X2 = ztabDiEJko9(plateWidthMm / 2.0 + 35.0),
			Y2 = OI0bDUnOaEt(num37),
			Stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 107, 74)),
			StrokeThickness = 1.4,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
		};
		canvas_0.Children.Add(element10);
		TextBlock element11 = new TextBlock
		{
			Text = "Trục quay (Tâm nén C)",
			Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 107, 74)),
			FontSize = 10.0,
			FontWeight = FontWeights.Bold
		};
		Canvas.SetLeft(element11, ztabDiEJko9(plateWidthMm / 2.0 + 40.0));
		Canvas.SetTop(element11, OI0bDUnOaEt(num37) - 7.0);
		canvas_0.Children.Add(element11);
		double num38 = ((beamColumnMomentDesignInput_0.BoltGaugeGMm <= 0.0) ? 100.0 : beamColumnMomentDesignInput_0.BoltGaugeGMm);
		double num39 = Math.Max(3.5, beamColumnMomentDesignInput_0.BoltDiameterMm / 2.0 * cSgbDnXePri);
		double num40 = ztabDiEJko9(plateWidthMm / 2.0 + 80.0);
		Line element12 = new Line
		{
			X1 = num40,
			Y1 = OI0bDUnOaEt(num6 - zTJbDLLdkeb + 10.0),
			X2 = num40,
			Y2 = OI0bDUnOaEt(num7 - zTJbDLLdkeb - 10.0),
			Stroke = new SolidColorBrush(Color.FromArgb(120, 150, 160, 175)),
			StrokeThickness = 1.0
		};
		canvas_0.Children.Add(element12);
		double num41 = ((beamColumnMomentDesignResult_0 != null && beamColumnMomentDesignResult_0.BoltRows != null && beamColumnMomentDesignResult_0.BoltRows.Count > 0) ? Math.Max(1.0, beamColumnMomentDesignResult_0.MaxBoltTensionKn) : 100.0);
		double num42 = 120.0;
		System.Windows.Point? val3 = null;
		if (beamColumnMomentDesignResult_0 != null && beamColumnMomentDesignResult_0.BoltRows != null && beamColumnMomentDesignResult_0.BoltRows.Count > 0)
		{
			Point value2;
			for (int num43 = 0; num43 < beamColumnMomentDesignResult_0.BoltRows.Count; num43++)
			{
				BeamColumnMomentBoltRowResult beamColumnMomentBoltRowResult3 = beamColumnMomentDesignResult_0.BoltRows[num43];
				double arg = num37 + beamColumnMomentBoltRowResult3.DistanceYMm;
				double[] array = new double[2] { -1.0, 1.0 };
				foreach (double num45 in array)
				{
					Ellipse element13 = new Ellipse
					{
						Width = num39 * 2.0,
						Height = num39 * 2.0,
						Fill = new SolidColorBrush(Color.FromRgb(240, 136, 62)),
						Stroke = Brushes.White,
						StrokeThickness = 1.0,
						ToolTip = $"Hàng {beamColumnMomentBoltRowResult3.RowIndex}: y={beamColumnMomentBoltRowResult3.DistanceYMm:F0}mm | Nt={beamColumnMomentBoltRowResult3.BoltTensionNtKn:F1} kN (FS={beamColumnMomentBoltRowResult3.RatioPercentText})"
					};
					Canvas.SetLeft(element13, ztabDiEJko9(num45 * num38 / 2.0) - num39);
					Canvas.SetTop(element13, OI0bDUnOaEt(arg) - num39);
					canvas_0.Children.Add(element13);
				}
				Line element14 = new Line
				{
					X1 = ztabDiEJko9(num38 / 2.0 + num39),
					Y1 = OI0bDUnOaEt(arg),
					X2 = num40,
					Y2 = OI0bDUnOaEt(arg),
					Stroke = new SolidColorBrush(Color.FromArgb(70, 200, 210, 220)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 2.0, 2.0 }
				};
				canvas_0.Children.Add(element14);
				double num46 = beamColumnMomentBoltRowResult3.BoltTensionNtKn / num41 * num42;
				double num47 = num40 + num46;
				double num48 = OI0bDUnOaEt(arg);
				Line element15 = new Line
				{
					X1 = num40,
					Y1 = num48,
					X2 = num47,
					Y2 = num48,
					Stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 202, 40)),
					StrokeThickness = 2.4
				};
				canvas_0.Children.Add(element15);
				if (val3.HasValue)
				{
					Line line = new Line();
					value2 = val3.Value;
					line.X1 = value2.X;
					value2 = val3.Value;
					line.Y1 = value2.Y;
					line.X2 = num47;
					line.Y2 = num48;
					line.Stroke = new SolidColorBrush(Color.FromArgb(160, byte.MaxValue, 202, 40));
					line.StrokeThickness = 1.2;
					line.StrokeDashArray = new DoubleCollection { 3.0, 2.0 };
					Line element16 = line;
					canvas_0.Children.Add(element16);
				}
				val3 = new Point(num47, num48);
				TextBlock element17 = new TextBlock
				{
					Text = $"Hàng {beamColumnMomentBoltRowResult3.RowIndex}: Nt = {beamColumnMomentBoltRowResult3.BoltTensionNtKn:F1} kN ({beamColumnMomentBoltRowResult3.RatioPercentText})",
					Foreground = ((beamColumnMomentBoltRowResult3.BoltTensionNtKn <= beamColumnMomentBoltRowResult3.CapacityKn) ? new SolidColorBrush(Color.FromRgb(201, 209, 217)) : new SolidColorBrush(Color.FromRgb(248, 81, 73))),
					FontSize = 9.5,
					FontWeight = FontWeights.SemiBold
				};
				Canvas.SetLeft(element17, num47 + 6.0);
				Canvas.SetTop(element17, num48 - 7.0);
				canvas_0.Children.Add(element17);
			}
			if (val3.HasValue)
			{
				Line line2 = new Line();
				value2 = val3.Value;
				line2.X1 = value2.X;
				value2 = val3.Value;
				line2.Y1 = value2.Y;
				line2.X2 = num40;
				line2.Y2 = OI0bDUnOaEt(num37);
				line2.Stroke = new SolidColorBrush(Color.FromArgb(160, byte.MaxValue, 202, 40));
				line2.StrokeThickness = 1.2;
				line2.StrokeDashArray = new DoubleCollection { 3.0, 2.0 };
				Line element18 = line2;
				canvas_0.Children.Add(element18);
			}
		}
		Action<double, double, double, double, string> action = (double cXDim, double yStart, double yEnd, double cXObj, string label) =>
		{
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0395: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			if (Math.Abs(yEnd - yStart) >= 1.0)
			{
				double num56 = Math.Min(yStart, yEnd);
				double num57 = Math.Max(yStart, yEnd);
				double num58 = OI0bDUnOaEt(num57 - zTJbDLLdkeb);
				double num59 = OI0bDUnOaEt(num56 - zTJbDLLdkeb);
				Line element19 = new Line
				{
					X1 = cXDim,
					Y1 = num58,
					X2 = cXDim,
					Y2 = num59,
					Stroke = new SolidColorBrush(Color.FromArgb(200, 160, 175, 195)),
					StrokeThickness = 1.0
				};
				canvas_0.Children.Add(element19);
				double num60 = ((cXDim >= cXObj) ? 4 : (-4));
				Line element20 = new Line
				{
					X1 = cXObj,
					Y1 = num58,
					X2 = cXDim + num60,
					Y2 = num58,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				canvas_0.Children.Add(element20);
				Line element21 = new Line
				{
					X1 = cXObj,
					Y1 = num59,
					X2 = cXDim + num60,
					Y2 = num59,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				canvas_0.Children.Add(element21);
				double num61 = 3.5;
				Line element22 = new Line
				{
					X1 = cXDim - num61,
					Y1 = num58 + num61,
					X2 = cXDim + num61,
					Y2 = num58 - num61,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				Line element23 = new Line
				{
					X1 = cXDim - num61,
					Y1 = num59 + num61,
					X2 = cXDim + num61,
					Y2 = num59 - num61,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				canvas_0.Children.Add(element22);
				canvas_0.Children.Add(element23);
				TextBlock textBlock = new TextBlock
				{
					Text = label,
					Foreground = new SolidColorBrush(Color.FromArgb(240, 230, 240, 250)),
					FontSize = 9.0,
					FontFamily = new FontFamily("Consolas, Segoe UI"),
					FontWeight = FontWeights.SemiBold
				};
				textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				Size desiredSize = textBlock.DesiredSize;
				Canvas.SetLeft(textBlock, cXDim - desiredSize.Width - 4.0);
				double num62 = (num58 + num59) / 2.0;
				desiredSize = textBlock.DesiredSize;
				Canvas.SetTop(textBlock, num62 - desiredSize.Height / 2.0);
				canvas_0.Children.Add(textBlock);
			}
		};
		Action<double, double, double, double, string> action2 = (double cYDim, double xStart, double xEnd, double cYObj, string label) =>
		{
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0369: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			if (Math.Abs(xEnd - xStart) >= 1.0)
			{
				double arg6 = Math.Min(xStart, xEnd);
				double arg7 = Math.Max(xStart, xEnd);
				double num56 = ztabDiEJko9(arg6);
				double num57 = ztabDiEJko9(arg7);
				Line element19 = new Line
				{
					X1 = num56,
					Y1 = cYDim,
					X2 = num57,
					Y2 = cYDim,
					Stroke = new SolidColorBrush(Color.FromArgb(200, 160, 175, 195)),
					StrokeThickness = 1.0
				};
				canvas_0.Children.Add(element19);
				double num58 = ((cYDim >= cYObj) ? 4 : (-4));
				Line element20 = new Line
				{
					X1 = num56,
					Y1 = cYObj,
					X2 = num56,
					Y2 = cYDim + num58,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				canvas_0.Children.Add(element20);
				Line element21 = new Line
				{
					X1 = num57,
					Y1 = cYObj,
					X2 = num57,
					Y2 = cYDim + num58,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				canvas_0.Children.Add(element21);
				double num59 = 3.5;
				Line element22 = new Line
				{
					X1 = num56 - num59,
					Y1 = cYDim + num59,
					X2 = num56 + num59,
					Y2 = cYDim - num59,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				Line element23 = new Line
				{
					X1 = num57 - num59,
					Y1 = cYDim + num59,
					X2 = num57 + num59,
					Y2 = cYDim - num59,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				canvas_0.Children.Add(element22);
				canvas_0.Children.Add(element23);
				TextBlock textBlock = new TextBlock
				{
					Text = label,
					Foreground = new SolidColorBrush(Color.FromArgb(240, 230, 240, 250)),
					FontSize = 9.0,
					FontFamily = new FontFamily("Consolas, Segoe UI"),
					FontWeight = FontWeights.SemiBold
				};
				textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				double num60 = (num56 + num57) / 2.0;
				Size desiredSize = textBlock.DesiredSize;
				Canvas.SetLeft(textBlock, num60 - desiredSize.Width / 2.0);
				desiredSize = textBlock.DesiredSize;
				Canvas.SetTop(textBlock, cYDim - desiredSize.Height - 3.0);
				canvas_0.Children.Add(textBlock);
			}
		};
		double num49 = ztabDiEJko9((0.0 - plateWidthMm) / 2.0) - 26.0;
		List<double> list3 = new List<double> { num6, SLcbDHvkcgG, 0.0 };
		if (!(num7 >= 0.0))
		{
			list3.Add(num7);
		}
		if (beamColumnMomentDesignResult_0?.BoltRows != null)
		{
			foreach (BeamColumnMomentBoltRowResult boltRow2 in beamColumnMomentDesignResult_0.BoltRows)
			{
				list3.Add(boltRow2.YModel);
			}
		}
		list3 = (from y in list3.Distinct()
			orderby y descending
			select y).ToList();
		for (int num50 = 0; num50 < list3.Count - 1; num50++)
		{
			double num51 = list3[num50];
			double num52 = list3[num50 + 1];
			double num53 = Math.Round(num51 - num52, 0);
			if (!(num53 < 5.0))
			{
				double arg2 = ztabDiEJko9((0.0 - plateWidthMm) / 2.0);
				action(num49, num51, num52, arg2, $"{num53:0}");
			}
		}
		double arg3 = num49 - 32.0;
		if (flag)
		{
			action(arg3, num6, num7, ztabDiEJko9((0.0 - plateWidthMm) / 2.0), $"Hmb=Hb={SLcbDHvkcgG:0}");
		}
		else
		{
			double num54 = num49 - 28.0;
			double arg4 = num54 - 36.0;
			action(num54, SLcbDHvkcgG, 0.0, ztabDiEJko9((0.0 - beamFlangeWidthMm) / 2.0), $"Hb={SLcbDHvkcgG:0}");
			action(arg4, num6, num7, ztabDiEJko9((0.0 - plateWidthMm) / 2.0), $"Hmb={num9:0}");
		}
		double num55 = OI0bDUnOaEt(num6 - zTJbDLLdkeb) - 18.0;
		double value3 = Math.Round((plateWidthMm - num38) / 2.0, 0);
		action2(num55, (0.0 - plateWidthMm) / 2.0, (0.0 - num38) / 2.0, OI0bDUnOaEt(num6 - zTJbDLLdkeb), $"{value3:0}");
		action2(num55, (0.0 - num38) / 2.0, num38 / 2.0, OI0bDUnOaEt(num6 - zTJbDLLdkeb), $"G={num38:0}");
		action2(num55, num38 / 2.0, plateWidthMm / 2.0, OI0bDUnOaEt(num6 - zTJbDLLdkeb), $"{value3:0}");
		double arg5 = num55 - 22.0;
		action2(arg5, (0.0 - plateWidthMm) / 2.0, plateWidthMm / 2.0, OI0bDUnOaEt(num6 - zTJbDLLdkeb), $"Bmb={plateWidthMm:0}");
	}

	public static void ucFxrMTGg61(Canvas canvas_0, BeamColumnMomentDesignInput beamColumnMomentDesignInput_0, BeamColumnMomentDesignResult beamColumnMomentDesignResult_0, Color color_0, Color color_1)
	{
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1061: Unknown result type (might be due to invalid IL or missing references)
		//IL_1096: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0beb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1528: Unknown result type (might be due to invalid IL or missing references)
		//IL_152d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1768: Unknown result type (might be due to invalid IL or missing references)
		//IL_1778: Unknown result type (might be due to invalid IL or missing references)
		//IL_177d: Unknown result type (might be due to invalid IL or missing references)
		//IL_179c: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a1: Unknown result type (might be due to invalid IL or missing references)
		if (canvas_0 == null)
		{
			return;
		}
		canvas_0.Children.Clear();
		if (beamColumnMomentDesignInput_0 == null || beamColumnMomentDesignInput_0.BeamHeightMm <= 0.0 || !(beamColumnMomentDesignInput_0.PlateThicknessMm > 0.0))
		{
			return;
		}
		double num = canvas_0.ActualWidth;
		double num2 = canvas_0.ActualHeight;
		if (num < 100.0)
		{
			num = 600.0;
		}
		if (!(num2 >= 100.0))
		{
			num2 = 450.0;
		}
		double beamHeightMm = beamColumnMomentDesignInput_0.BeamHeightMm;
		double beamFlangeWidthMm = beamColumnMomentDesignInput_0.BeamFlangeWidthMm;
		double beamFlangeThicknessMm = beamColumnMomentDesignInput_0.BeamFlangeThicknessMm;
		double beamWebThicknessMm = beamColumnMomentDesignInput_0.BeamWebThicknessMm;
		double VOLbDRJP2HB = ((beamColumnMomentDesignInput_0.ColHeightMm <= 0.0) ? 300.0 : beamColumnMomentDesignInput_0.ColHeightMm);
		double value = ((!(beamColumnMomentDesignInput_0.ColFlangeWidthMm <= 0.0)) ? beamColumnMomentDesignInput_0.ColFlangeWidthMm : 300.0);
		double num3 = ((beamColumnMomentDesignInput_0.ColFlangeThicknessMm <= 0.0) ? 15.0 : beamColumnMomentDesignInput_0.ColFlangeThicknessMm);
		double value2 = ((beamColumnMomentDesignInput_0.ColWebThicknessMm <= 0.0) ? 10.0 : beamColumnMomentDesignInput_0.ColWebThicknessMm);
		double plateThicknessMm = beamColumnMomentDesignInput_0.PlateThicknessMm;
		double num4 = ((beamColumnMomentDesignInput_0.DistFMm <= 0.0) ? 40.0 : beamColumnMomentDesignInput_0.DistFMm);
		double num5 = ((beamColumnMomentDesignInput_0.BoltDiameterMm <= 0.0) ? 20.0 : beamColumnMomentDesignInput_0.BoltDiameterMm);
		bool flag = beamColumnMomentDesignInput_0.StiffenerPattern != MomentStiffenerPattern.None;
		double num6 = ((beamColumnMomentDesignInput_0.StiffenerLengthMm <= 0.0) ? 150.0 : beamColumnMomentDesignInput_0.StiffenerLengthMm);
		double num7 = ((beamColumnMomentDesignInput_0.StiffenerHeightMm <= 0.0) ? 100.0 : beamColumnMomentDesignInput_0.StiffenerHeightMm);
		double value3 = ((beamColumnMomentDesignInput_0.StiffenerThicknessMm <= 0.0) ? 10.0 : beamColumnMomentDesignInput_0.StiffenerThicknessMm);
		bool hasColumnStiffeners = beamColumnMomentDesignInput_0.HasColumnStiffeners;
		double num8 = ((beamColumnMomentDesignInput_0.ColumnStiffenerThicknessMm <= 0.0) ? beamFlangeThicknessMm : beamColumnMomentDesignInput_0.ColumnStiffenerThicknessMm);
		double num9 = ((beamColumnMomentDesignInput_0.WeldFlangeLegHwfMm <= 0.0) ? 8.0 : beamColumnMomentDesignInput_0.WeldFlangeLegHwfMm);
		double num10 = 0.0;
		double num11 = beamHeightMm;
		if (beamColumnMomentDesignResult_0?.BoltRows != null && beamColumnMomentDesignResult_0.BoltRows.Count > 0)
		{
			foreach (BeamColumnMomentBoltRowResult boltRow in beamColumnMomentDesignResult_0.BoltRows)
			{
				if (!(boltRow.YModel <= num11))
				{
					num11 = boltRow.YModel;
				}
				if (boltRow.YModel < num10)
				{
					num10 = boltRow.YModel;
				}
			}
		}
		double num12;
		double num13;
		if (beamColumnMomentDesignInput_0.EndPlatePattern != MomentEndPlatePattern.Flush)
		{
			if (beamColumnMomentDesignInput_0.EndPlatePattern != MomentEndPlatePattern.ExtendedBothSides)
			{
				num12 = Math.Max(beamHeightMm, num11) + num4;
				if (flag && num7 > 0.0)
				{
					num12 = Math.Max(num12, beamHeightMm + num7);
				}
				num13 = ((num10 >= 0.0) ? 0.0 : (num10 - num4));
				if (!(beamColumnMomentDesignInput_0.PlateHeightMm <= num12 - num13))
				{
					num12 = num13 + beamColumnMomentDesignInput_0.PlateHeightMm;
				}
			}
			else
			{
				num12 = Math.Max(beamHeightMm, num11) + num4;
				num13 = Math.Min(0.0, num10) - num4;
				if (beamColumnMomentDesignInput_0.PlateHeightMm > num12 - num13)
				{
					double num14 = (beamColumnMomentDesignInput_0.PlateHeightMm - (num12 - num13)) / 2.0;
					num12 += num14;
					num13 -= num14;
				}
			}
		}
		else
		{
			num12 = beamHeightMm;
			num13 = 0.0;
		}
		double num15 = num12 - num13;
		Math.Abs(num15 - beamHeightMm);
		double num16 = Math.Max(320.0, flag ? (num6 + 120.0) : 300.0);
		double num17 = 100.0;
		double num18 = Math.Max(num12, beamHeightMm + ((!flag) ? 0.0 : num7)) + num17;
		double num19 = Math.Min(num13, 0.0) - num17;
		double num20 = num18 - num19;
		double num21 = 0.0 - VOLbDRJP2HB - 100.0;
		double num22 = plateThicknessMm + num16 + 75.0;
		double num23 = num19 - 45.0;
		double num24 = num18 + 55.0;
		double num25 = num22 - num21;
		double num26 = num24 - num23;
		double EdKbDcpknrx = Math.Max(0.1, Math.Min((num - 40.0) / num25, (num2 - 40.0) / num26));
		double mj0bDNdOtUo = (num21 + num22) / 2.0;
		double rt1bD3GbixK = (num23 + num24) / 2.0;
		double HGhbDjek4Pc = num / 2.0;
		double HDmbDTrCBdt = num2 / 2.0;
		Func<double, double> tXYbDPI8sgY = (double x) => HGhbDjek4Pc + (x - mj0bDNdOtUo) * EdKbDcpknrx;
		Func<double, double> mjwbDZUwWTu = (double y) => HDmbDTrCBdt - (y - rt1bD3GbixK) * EdKbDcpknrx;
		Rectangle element = new Rectangle
		{
			Width = Math.Max(1.5, num3 * EdKbDcpknrx),
			Height = num20 * EdKbDcpknrx,
			Fill = new SolidColorBrush(Color.FromArgb(160, 56, 139, 253)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.2
		};
		Canvas.SetLeft(element, tXYbDPI8sgY(0.0 - VOLbDRJP2HB));
		Canvas.SetTop(element, mjwbDZUwWTu(num18));
		canvas_0.Children.Add(element);
		Rectangle element2 = new Rectangle
		{
			Width = Math.Max(1.5, num3 * EdKbDcpknrx),
			Height = num20 * EdKbDcpknrx,
			Fill = new SolidColorBrush(Color.FromArgb(180, 56, 139, 253)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.4
		};
		Canvas.SetLeft(element2, tXYbDPI8sgY(0.0 - num3));
		Canvas.SetTop(element2, mjwbDZUwWTu(num18));
		canvas_0.Children.Add(element2);
		double Ng3bDJBVBfZ = Math.Max(1.0, VOLbDRJP2HB - 2.0 * num3);
		Rectangle element3 = new Rectangle
		{
			Width = Ng3bDJBVBfZ * EdKbDcpknrx,
			Height = num20 * EdKbDcpknrx,
			Fill = new SolidColorBrush(Color.FromArgb(35, 56, 139, 253)),
			Stroke = new SolidColorBrush(Color.FromArgb(100, 56, 139, 253)),
			StrokeThickness = 0.8
		};
		Canvas.SetLeft(element3, tXYbDPI8sgY(0.0 - VOLbDRJP2HB + num3));
		Canvas.SetTop(element3, mjwbDZUwWTu(num18));
		canvas_0.Children.Add(element3);
		Action<double> action = (double yBreak) =>
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			Polyline polyline2 = new Polyline
			{
				Stroke = new SolidColorBrush(Color.FromArgb(160, 200, 210, 220)),
				StrokeThickness = 1.2
			};
			double num39 = mjwbDZUwWTu(yBreak);
			double num40 = tXYbDPI8sgY(0.0 - VOLbDRJP2HB - 8.0);
			double num41 = tXYbDPI8sgY(0.0 - VOLbDRJP2HB + Ng3bDJBVBfZ * 0.35);
			double num42 = tXYbDPI8sgY(0.0 - VOLbDRJP2HB + Ng3bDJBVBfZ * 0.5);
			double num43 = tXYbDPI8sgY(0.0 - VOLbDRJP2HB + Ng3bDJBVBfZ * 0.65);
			double num44 = tXYbDPI8sgY(8.0);
			polyline2.Points.Add(new Point(num40, num39));
			polyline2.Points.Add(new Point(num41, num39));
			polyline2.Points.Add(new Point(num42, num39 - 5.0));
			polyline2.Points.Add(new Point(num43, num39 + 5.0));
			polyline2.Points.Add(new Point(num44, num39));
			canvas_0.Children.Add(polyline2);
		};
		action(num18);
		action(num19);
		if (hasColumnStiffeners)
		{
			Rectangle element4 = new Rectangle
			{
				Width = Ng3bDJBVBfZ * EdKbDcpknrx,
				Height = Math.Max(2.0, num8 * EdKbDcpknrx),
				Fill = new SolidColorBrush(Color.FromArgb(200, 240, 136, 62)),
				Stroke = new SolidColorBrush(Color.FromRgb(240, 136, 62)),
				StrokeThickness = 1.2
			};
			Canvas.SetLeft(element4, tXYbDPI8sgY(0.0 - VOLbDRJP2HB + num3));
			Canvas.SetTop(element4, mjwbDZUwWTu(beamHeightMm));
			canvas_0.Children.Add(element4);
			Rectangle element5 = new Rectangle
			{
				Width = Ng3bDJBVBfZ * EdKbDcpknrx,
				Height = Math.Max(2.0, num8 * EdKbDcpknrx),
				Fill = new SolidColorBrush(Color.FromArgb(200, 240, 136, 62)),
				Stroke = new SolidColorBrush(Color.FromRgb(240, 136, 62)),
				StrokeThickness = 1.2
			};
			Canvas.SetLeft(element5, tXYbDPI8sgY(0.0 - VOLbDRJP2HB + num3));
			Canvas.SetTop(element5, mjwbDZUwWTu(num8));
			canvas_0.Children.Add(element5);
		}
		Rectangle element6 = new Rectangle
		{
			Width = Math.Max(2.0, plateThicknessMm * EdKbDcpknrx),
			Height = num15 * EdKbDcpknrx,
			Fill = new SolidColorBrush(Color.FromArgb(200, color_0.R, color_0.G, color_0.B)),
			Stroke = new SolidColorBrush(color_0),
			StrokeThickness = 1.6
		};
		Canvas.SetLeft(element6, tXYbDPI8sgY(0.0));
		Canvas.SetTop(element6, mjwbDZUwWTu(num12));
		canvas_0.Children.Add(element6);
		Rectangle element7 = new Rectangle
		{
			Width = num16 * EdKbDcpknrx,
			Height = Math.Max(1.5, beamFlangeThicknessMm * EdKbDcpknrx),
			Fill = new SolidColorBrush(Color.FromArgb(200, 56, 139, 253)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.2
		};
		Canvas.SetLeft(element7, tXYbDPI8sgY(plateThicknessMm));
		Canvas.SetTop(element7, mjwbDZUwWTu(beamHeightMm));
		canvas_0.Children.Add(element7);
		Rectangle element8 = new Rectangle
		{
			Width = num16 * EdKbDcpknrx,
			Height = Math.Max(1.5, beamFlangeThicknessMm * EdKbDcpknrx),
			Fill = new SolidColorBrush(Color.FromArgb(200, 56, 139, 253)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.2
		};
		Canvas.SetLeft(element8, tXYbDPI8sgY(plateThicknessMm));
		Canvas.SetTop(element8, mjwbDZUwWTu(beamFlangeThicknessMm));
		canvas_0.Children.Add(element8);
		double num27 = Math.Max(1.0, beamHeightMm - 2.0 * beamFlangeThicknessMm);
		Rectangle element9 = new Rectangle
		{
			Width = num16 * EdKbDcpknrx,
			Height = num27 * EdKbDcpknrx,
			Fill = new SolidColorBrush(Color.FromArgb(40, 56, 139, 253)),
			Stroke = new SolidColorBrush(Color.FromArgb(100, 56, 139, 253)),
			StrokeThickness = 0.8
		};
		Canvas.SetLeft(element9, tXYbDPI8sgY(plateThicknessMm));
		Canvas.SetTop(element9, mjwbDZUwWTu(beamHeightMm - beamFlangeThicknessMm));
		canvas_0.Children.Add(element9);
		Polyline polyline = new Polyline
		{
			Stroke = new SolidColorBrush(Color.FromArgb(160, 200, 210, 220)),
			StrokeThickness = 1.2
		};
		double num28 = tXYbDPI8sgY(plateThicknessMm + num16);
		polyline.Points.Add(new Point(num28, mjwbDZUwWTu(beamHeightMm + 8.0)));
		polyline.Points.Add(new Point(num28 - 5.0, mjwbDZUwWTu(beamHeightMm * 0.65)));
		polyline.Points.Add(new Point(num28 + 5.0, mjwbDZUwWTu(beamHeightMm * 0.35)));
		polyline.Points.Add(new Point(num28, mjwbDZUwWTu(-8.0)));
		canvas_0.Children.Add(polyline);
		if (flag)
		{
			Polygon polygon = new Polygon
			{
				Fill = new SolidColorBrush(Color.FromArgb(140, byte.MaxValue, 202, 40)),
				Stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 202, 40)),
				StrokeThickness = 1.4
			};
			polygon.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm), mjwbDZUwWTu(beamHeightMm)));
			polygon.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm), mjwbDZUwWTu(beamHeightMm + num7)));
			polygon.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm + num6), mjwbDZUwWTu(beamHeightMm)));
			canvas_0.Children.Add(polygon);
			TextBlock element10 = new TextBlock
			{
				Text = $"Sườn hs={num7:0}, Ls={num6:0}, ts={value3:0}",
				Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 202, 40)),
				FontSize = 9.5,
				FontFamily = new FontFamily("Consolas, Segoe UI"),
				FontWeight = FontWeights.SemiBold
			};
			Canvas.SetLeft(element10, tXYbDPI8sgY(plateThicknessMm + num6 * 0.35));
			Canvas.SetTop(element10, mjwbDZUwWTu(beamHeightMm + num7 * 0.65) - 14.0);
			canvas_0.Children.Add(element10);
		}
		Polygon polygon2 = new Polygon
		{
			Fill = new SolidColorBrush(Color.FromArgb(200, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			Stroke = Brushes.White,
			StrokeThickness = 0.8
		};
		polygon2.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm), mjwbDZUwWTu(beamHeightMm)));
		polygon2.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm + num9), mjwbDZUwWTu(beamHeightMm)));
		polygon2.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm), mjwbDZUwWTu(beamHeightMm + num9)));
		canvas_0.Children.Add(polygon2);
		Polygon polygon3 = new Polygon
		{
			Fill = new SolidColorBrush(Color.FromArgb(200, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			Stroke = Brushes.White,
			StrokeThickness = 0.8
		};
		polygon3.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm), mjwbDZUwWTu(beamHeightMm - beamFlangeThicknessMm)));
		polygon3.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm + num9), mjwbDZUwWTu(beamHeightMm - beamFlangeThicknessMm)));
		polygon3.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm), mjwbDZUwWTu(beamHeightMm - beamFlangeThicknessMm - num9)));
		canvas_0.Children.Add(polygon3);
		Polygon polygon4 = new Polygon
		{
			Fill = new SolidColorBrush(Color.FromArgb(200, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			Stroke = Brushes.White,
			StrokeThickness = 0.8
		};
		polygon4.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm), mjwbDZUwWTu(beamFlangeThicknessMm)));
		polygon4.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm + num9), mjwbDZUwWTu(beamFlangeThicknessMm)));
		polygon4.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm), mjwbDZUwWTu(beamFlangeThicknessMm + num9)));
		canvas_0.Children.Add(polygon4);
		Polygon polygon5 = new Polygon
		{
			Fill = new SolidColorBrush(Color.FromArgb(200, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			Stroke = Brushes.White,
			StrokeThickness = 0.8
		};
		polygon5.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm), mjwbDZUwWTu(0.0)));
		polygon5.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm + num9), mjwbDZUwWTu(0.0)));
		polygon5.Points.Add(new Point(tXYbDPI8sgY(plateThicknessMm), mjwbDZUwWTu(0.0 - num9)));
		canvas_0.Children.Add(polygon5);
		List<BeamColumnMomentBoltRowResult> list = beamColumnMomentDesignResult_0?.BoltRows;
		if (list != null && list.Count > 0)
		{
			foreach (BeamColumnMomentBoltRowResult item in list)
			{
				double yModel = item.YModel;
				double num29 = Math.Max(2.5, num5 * EdKbDcpknrx);
				double num30 = Math.Max(4.0, num5 * 1.6 * EdKbDcpknrx);
				Line element11 = new Line
				{
					X1 = tXYbDPI8sgY(0.0 - num3 - 18.0),
					Y1 = mjwbDZUwWTu(yModel),
					X2 = tXYbDPI8sgY(plateThicknessMm + 22.0),
					Y2 = mjwbDZUwWTu(yModel),
					Stroke = new SolidColorBrush(Color.FromArgb(140, 240, 136, 62)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 4.0, 2.0, 1.0, 2.0 }
				};
				canvas_0.Children.Add(element11);
				Rectangle element12 = new Rectangle
				{
					Width = (num3 + plateThicknessMm + 4.0) * EdKbDcpknrx,
					Height = num29,
					Fill = new SolidColorBrush(Color.FromRgb(240, 136, 62)),
					Stroke = Brushes.White,
					StrokeThickness = 0.8
				};
				Canvas.SetLeft(element12, tXYbDPI8sgY(0.0 - num3 - 2.0));
				Canvas.SetTop(element12, mjwbDZUwWTu(yModel) - num29 / 2.0);
				canvas_0.Children.Add(element12);
				Rectangle element13 = new Rectangle
				{
					Width = Math.Max(3.0, 10.0 * EdKbDcpknrx),
					Height = num30,
					Fill = new SolidColorBrush(Color.FromRgb(210, 105, 30)),
					Stroke = Brushes.White,
					StrokeThickness = 0.9,
					RadiusX = 1.5,
					RadiusY = 1.5
				};
				Canvas.SetLeft(element13, tXYbDPI8sgY(0.0 - num3 - 10.0));
				Canvas.SetTop(element13, mjwbDZUwWTu(yModel) - num30 / 2.0);
				canvas_0.Children.Add(element13);
				Rectangle element14 = new Rectangle
				{
					Width = Math.Max(3.5, 12.0 * EdKbDcpknrx),
					Height = num30,
					Fill = new SolidColorBrush(Color.FromRgb(240, 136, 62)),
					Stroke = Brushes.White,
					StrokeThickness = 0.9,
					RadiusX = 1.5,
					RadiusY = 1.5,
					ToolTip = $"Hàng {item.RowIndex}: y={item.DistanceYMm:F0}mm | Nt={item.BoltTensionNtKn:F1} kN"
				};
				Canvas.SetLeft(element14, tXYbDPI8sgY(plateThicknessMm + 2.0));
				Canvas.SetTop(element14, mjwbDZUwWTu(yModel) - num30 / 2.0);
				canvas_0.Children.Add(element14);
			}
		}
		Action<double, double, double, double, string> action2 = (double cXDim, double yStart, double yEnd, double cXObj, string label) =>
		{
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_035e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_038d: Unknown result type (might be due to invalid IL or missing references)
			if (Math.Abs(yEnd - yStart) >= 1.0)
			{
				double arg6 = Math.Min(yStart, yEnd);
				double arg7 = Math.Max(yStart, yEnd);
				double num39 = mjwbDZUwWTu(arg7);
				double num40 = mjwbDZUwWTu(arg6);
				Line element15 = new Line
				{
					X1 = cXDim,
					Y1 = num39,
					X2 = cXDim,
					Y2 = num40,
					Stroke = new SolidColorBrush(Color.FromArgb(200, 160, 175, 195)),
					StrokeThickness = 1.0
				};
				canvas_0.Children.Add(element15);
				Line element16 = new Line
				{
					X1 = cXObj,
					Y1 = num39,
					X2 = cXDim - 4.0,
					Y2 = num39,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				Line element17 = new Line
				{
					X1 = cXObj,
					Y1 = num40,
					X2 = cXDim - 4.0,
					Y2 = num40,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				canvas_0.Children.Add(element16);
				canvas_0.Children.Add(element17);
				double num41 = 3.5;
				Line element18 = new Line
				{
					X1 = cXDim - num41,
					Y1 = num39 + num41,
					X2 = cXDim + num41,
					Y2 = num39 - num41,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				Line element19 = new Line
				{
					X1 = cXDim - num41,
					Y1 = num40 + num41,
					X2 = cXDim + num41,
					Y2 = num40 - num41,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				canvas_0.Children.Add(element18);
				canvas_0.Children.Add(element19);
				TextBlock textBlock2 = new TextBlock
				{
					Text = label,
					Foreground = new SolidColorBrush(Color.FromArgb(240, 230, 240, 250)),
					FontSize = 9.0,
					FontFamily = new FontFamily("Consolas, Segoe UI"),
					FontWeight = FontWeights.SemiBold
				};
				textBlock2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				Size desiredSize2 = textBlock2.DesiredSize;
				Canvas.SetLeft(textBlock2, cXDim - desiredSize2.Width - 4.0);
				double num42 = (num39 + num40) / 2.0;
				desiredSize2 = textBlock2.DesiredSize;
				Canvas.SetTop(textBlock2, num42 - desiredSize2.Height / 2.0);
				canvas_0.Children.Add(textBlock2);
			}
		};
		Action<double, double, double, double, string> action3 = (double cXDim, double yStart, double yEnd, double cXObj, string label) =>
		{
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Unknown result type (might be due to invalid IL or missing references)
			if (Math.Abs(yEnd - yStart) >= 1.0)
			{
				double arg6 = Math.Min(yStart, yEnd);
				double arg7 = Math.Max(yStart, yEnd);
				double num39 = mjwbDZUwWTu(arg7);
				double num40 = mjwbDZUwWTu(arg6);
				Line element15 = new Line
				{
					X1 = cXDim,
					Y1 = num39,
					X2 = cXDim,
					Y2 = num40,
					Stroke = new SolidColorBrush(Color.FromArgb(200, 160, 175, 195)),
					StrokeThickness = 1.0
				};
				canvas_0.Children.Add(element15);
				Line element16 = new Line
				{
					X1 = cXObj,
					Y1 = num39,
					X2 = cXDim + 4.0,
					Y2 = num39,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				Line element17 = new Line
				{
					X1 = cXObj,
					Y1 = num40,
					X2 = cXDim + 4.0,
					Y2 = num40,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				canvas_0.Children.Add(element16);
				canvas_0.Children.Add(element17);
				double num41 = 3.5;
				Line element18 = new Line
				{
					X1 = cXDim - num41,
					Y1 = num39 + num41,
					X2 = cXDim + num41,
					Y2 = num39 - num41,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				Line element19 = new Line
				{
					X1 = cXDim - num41,
					Y1 = num40 + num41,
					X2 = cXDim + num41,
					Y2 = num40 - num41,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				canvas_0.Children.Add(element18);
				canvas_0.Children.Add(element19);
				TextBlock textBlock2 = new TextBlock
				{
					Text = label,
					Foreground = new SolidColorBrush(Color.FromArgb(240, 230, 240, 250)),
					FontSize = 9.0,
					FontFamily = new FontFamily("Consolas, Segoe UI"),
					FontWeight = FontWeights.SemiBold
				};
				textBlock2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				Canvas.SetLeft(textBlock2, cXDim + 5.0);
				double num42 = (num39 + num40) / 2.0;
				Size desiredSize2 = textBlock2.DesiredSize;
				Canvas.SetTop(textBlock2, num42 - desiredSize2.Height / 2.0);
				canvas_0.Children.Add(textBlock2);
			}
		};
		Action<double, double, double, double, string> action4 = (double cYDim, double xStart, double xEnd, double cYObj, string label) =>
		{
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0369: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			if (Math.Abs(xEnd - xStart) >= 1.0)
			{
				double arg6 = Math.Min(xStart, xEnd);
				double arg7 = Math.Max(xStart, xEnd);
				double num39 = tXYbDPI8sgY(arg6);
				double num40 = tXYbDPI8sgY(arg7);
				Line element15 = new Line
				{
					X1 = num39,
					Y1 = cYDim,
					X2 = num40,
					Y2 = cYDim,
					Stroke = new SolidColorBrush(Color.FromArgb(200, 160, 175, 195)),
					StrokeThickness = 1.0
				};
				canvas_0.Children.Add(element15);
				double num41 = ((cYDim >= cYObj) ? 4 : (-4));
				Line element16 = new Line
				{
					X1 = num39,
					Y1 = cYObj,
					X2 = num39,
					Y2 = cYDim + num41,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				Line element17 = new Line
				{
					X1 = num40,
					Y1 = cYObj,
					X2 = num40,
					Y2 = cYDim + num41,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				canvas_0.Children.Add(element16);
				canvas_0.Children.Add(element17);
				double num42 = 3.5;
				Line element18 = new Line
				{
					X1 = num39 - num42,
					Y1 = cYDim + num42,
					X2 = num39 + num42,
					Y2 = cYDim - num42,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				Line element19 = new Line
				{
					X1 = num40 - num42,
					Y1 = cYDim + num42,
					X2 = num40 + num42,
					Y2 = cYDim - num42,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				canvas_0.Children.Add(element18);
				canvas_0.Children.Add(element19);
				TextBlock textBlock2 = new TextBlock
				{
					Text = label,
					Foreground = new SolidColorBrush(Color.FromArgb(240, 230, 240, 250)),
					FontSize = 9.0,
					FontFamily = new FontFamily("Consolas, Segoe UI"),
					FontWeight = FontWeights.SemiBold
				};
				textBlock2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				double num43 = (num39 + num40) / 2.0;
				Size desiredSize2 = textBlock2.DesiredSize;
				Canvas.SetLeft(textBlock2, num43 - desiredSize2.Width / 2.0);
				desiredSize2 = textBlock2.DesiredSize;
				Canvas.SetTop(textBlock2, cYDim - desiredSize2.Height - 3.0);
				canvas_0.Children.Add(textBlock2);
			}
		};
		double num31 = tXYbDPI8sgY(0.0 - VOLbDRJP2HB) - 20.0;
		List<double> list2 = new List<double> { num12 };
		if (list != null && list.Count > 0)
		{
			foreach (BeamColumnMomentBoltRowResult item2 in list)
			{
				list2.Add(item2.YModel);
			}
		}
		list2.Add(num13);
		list2 = (from y in list2.Distinct()
			orderby y descending
			select y).ToList();
		for (int num32 = 0; num32 < list2.Count - 1; num32++)
		{
			double num33 = list2[num32];
			double num34 = list2[num32 + 1];
			double num35 = Math.Round(num33 - num34, 0);
			if (!(num35 < 2.0))
			{
				action2(num31, num33, num34, tXYbDPI8sgY(0.0 - VOLbDRJP2HB), $"{num35:0}");
			}
		}
		double arg = num31 - 34.0;
		action2(arg, num12, num13, tXYbDPI8sgY(0.0 - VOLbDRJP2HB), $"Hmb={num15:0}");
		double arg2 = tXYbDPI8sgY(plateThicknessMm + num16) + 20.0;
		action3(arg2, beamHeightMm, 0.0, tXYbDPI8sgY(plateThicknessMm + num16), $"Hb={beamHeightMm:0}");
		double arg3 = mjwbDZUwWTu(Math.Max(num12, beamHeightMm + ((!flag) ? 0.0 : num7))) - 20.0;
		action4(arg3, 0.0 - num3, 0.0, mjwbDZUwWTu(num18), $"tfc={num3:0}");
		action4(arg3, 0.0, plateThicknessMm, mjwbDZUwWTu(num12), $"tmb={plateThicknessMm:0}");
		if (flag)
		{
			action4(arg3, plateThicknessMm, plateThicknessMm + num6, mjwbDZUwWTu(beamHeightMm + num7), $"Ls={num6:0}");
			double arg4 = tXYbDPI8sgY(plateThicknessMm + num6) + 20.0;
			action3(arg4, beamHeightMm + num7, beamHeightMm, tXYbDPI8sgY(plateThicknessMm + num6), $"hs={num7:0}");
		}
		double arg5 = mjwbDZUwWTu(num19) + 24.0;
		action4(arg5, 0.0 - VOLbDRJP2HB, 0.0, mjwbDZUwWTu(num19), $"Hc={VOLbDRJP2HB:0}");
		TextBlock textBlock = new TextBlock
		{
			Text = $"CỘT: {beamColumnMomentDesignInput_0.ColumnName} ({VOLbDRJP2HB:0}x{value:0}x{value2:0}x{num3:0})",
			Foreground = new SolidColorBrush(Color.FromRgb(121, 192, byte.MaxValue)),
			FontSize = 10.0,
			FontWeight = FontWeights.Bold,
			FontFamily = new FontFamily("Consolas, Segoe UI")
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double num36 = (tXYbDPI8sgY(0.0 - VOLbDRJP2HB) + tXYbDPI8sgY(0.0)) / 2.0;
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, num36 - desiredSize.Width / 2.0);
		Canvas.SetTop(textBlock, mjwbDZUwWTu(num18) - 24.0);
		canvas_0.Children.Add(textBlock);
		double num37 = (tXYbDPI8sgY(plateThicknessMm) + tXYbDPI8sgY(plateThicknessMm + num16)) / 2.0;
		double num38 = mjwbDZUwWTu(beamHeightMm / 2.0);
		Border border = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(190, 13, 17, 23)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(140, byte.MaxValue, 202, 40)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(6.0, 2.0, 6.0, 2.0),
			Child = new TextBlock
			{
				Text = $"DẦM: {beamColumnMomentDesignInput_0.BeamName} ({beamHeightMm:0}x{beamFlangeWidthMm:0}x{beamWebThicknessMm:0}x{beamFlangeThicknessMm:0})",
				Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 202, 40)),
				FontSize = 10.0,
				FontWeight = FontWeights.Bold,
				FontFamily = new FontFamily("Consolas, Segoe UI")
			}
		};
		border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		desiredSize = border.DesiredSize;
		Canvas.SetLeft(border, num37 - desiredSize.Width / 2.0);
		desiredSize = border.DesiredSize;
		Canvas.SetTop(border, num38 - desiredSize.Height / 2.0);
		canvas_0.Children.Add(border);
	}

	internal static bool XGEwgV6x1KGTyvCiSkyJ()
	{
		return crv1Eg6xuFhosMKjorlK == null;
	}
}

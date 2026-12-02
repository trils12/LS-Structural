using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public static class BeamSplice3DPreviewBuilder
{
	private static object WlSlel6lzLQwFv8OVAta;

	public static Model3DGroup wsixJcM4qJ8(BeamSplicePlateDesignInput beamSplicePlateDesignInput_0, object object_1, Color color_0, Color color_1, Color color_2)
	{
		if (beamSplicePlateDesignInput_0 == null || beamSplicePlateDesignInput_0.BeamHeightMm <= 0.0 || beamSplicePlateDesignInput_0.PlateThicknessMm <= 0.0)
		{
			return new Model3DGroup();
		}
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(Color.FromRgb(150, 150, 150)));
		model3DGroup.Children.Add(new DirectionalLight(Colors.White, new Vector3D(-1.5, -2.5, -3.0)));
		model3DGroup.Children.Add(new DirectionalLight(Color.FromRgb(90, 90, 90), new Vector3D(2.0, 1.5, 2.0)));
		double beamHeightMm = beamSplicePlateDesignInput_0.BeamHeightMm;
		double beamFlangeWidthMm = beamSplicePlateDesignInput_0.BeamFlangeWidthMm;
		double beamFlangeThicknessMm = beamSplicePlateDesignInput_0.BeamFlangeThicknessMm;
		double beamWebThicknessMm = beamSplicePlateDesignInput_0.BeamWebThicknessMm;
		double plateThicknessMm = beamSplicePlateDesignInput_0.PlateThicknessMm;
		double plateWidthMm = beamSplicePlateDesignInput_0.PlateWidthMm;
		double num = beamSplicePlateDesignInput_0.PlateHeightMm;
		double num2 = Math.Atan(Math.Abs(beamSplicePlateDesignInput_0.BeamSlopePercent) / 100.0);
		double nrybPYxan27 = beamHeightMm / Math.Cos(num2);
		double double_ = 600.0;
		double num3 = 0.0;
		if (beamSplicePlateDesignInput_0.EndPlatePattern != BeamSpliceEndPlatePattern.Flush)
		{
			num3 = ((beamSplicePlateDesignInput_0.EndPlatePattern == BeamSpliceEndPlatePattern.ExtendedOneSide) ? ((0.0 - nrybPYxan27) / 2.0 + num / 2.0) : 0.0);
		}
		else
		{
			num = nrybPYxan27;
			num3 = 0.0;
		}
		Box(model3DGroup, (0.0 - plateThicknessMm) / 2.0, 0.0, num3, plateThicknessMm, plateWidthMm, num, color_2);
		Box(model3DGroup, plateThicknessMm / 2.0, 0.0, num3, plateThicknessMm, plateWidthMm, num, color_2);
		xQnxJTPGd8P(model3DGroup, 0.0 - plateThicknessMm, -1, double_, beamHeightMm, beamFlangeWidthMm, beamWebThicknessMm, beamFlangeThicknessMm, num2, color_0);
		xQnxJTPGd8P(model3DGroup, plateThicknessMm, 1, double_, beamHeightMm, beamFlangeWidthMm, beamWebThicknessMm, beamFlangeThicknessMm, 0.0 - num2, color_0);
		double num4 = ((beamSplicePlateDesignInput_0.BoltDiameterMm <= 0.0) ? 16.0 : beamSplicePlateDesignInput_0.BoltDiameterMm);
		double num5 = ((beamSplicePlateDesignInput_0.BoltGaugeGMm <= 0.0) ? 120.0 : beamSplicePlateDesignInput_0.BoltGaugeGMm);
		double num6 = 14.0;
		double num7 = 16.0;
		List<BeamSpliceCalculator.vnpOvObPaKptGIFg3d3T> list = BeamSpliceCalculator.uTRxRSlj9La(beamSplicePlateDesignInput_0);
		int[] array;
		foreach (double item in (list.Count <= 0) ? BeamSpliceSpacingParser.dIixRhgjomo(beamSplicePlateDesignInput_0.BeamHeightMm, beamSplicePlateDesignInput_0.BeamSlopePercent, beamSplicePlateDesignInput_0.TopLayersStr, beamSplicePlateDesignInput_0.WebLayersStr, beamSplicePlateDesignInput_0.BottomLayersStr) : list.Select((BeamSpliceCalculator.vnpOvObPaKptGIFg3d3T r) => r.YModel - nrybPYxan27 / 2.0).ToList())
		{
			array = new int[2] { -1, 1 };
			for (int num8 = 0; num8 < array.Length; num8++)
			{
				double cy = (double)array[num8] * (num5 / 2.0);
				Box(model3DGroup, 0.0, cy, item, 2.0 * plateThicknessMm + 4.0, num4, num4, Color.FromRgb(220, 220, 220));
				Box(model3DGroup, 0.0 - plateThicknessMm - num6 / 2.0, cy, item, num6, num4 * 1.6, num4 * 1.6, color_1);
				Box(model3DGroup, plateThicknessMm + num7 / 2.0, cy, item, num7, num4 * 1.6, num4 * 1.6, color_1);
			}
		}
		Color color = Color.FromRgb(byte.MaxValue, 170, 50);
		double num9 = ((beamSplicePlateDesignInput_0.WeldFlangeLegHwfMm <= 0.0) ? 8.0 : beamSplicePlateDesignInput_0.WeldFlangeLegHwfMm);
		array = new int[2] { -1, 1 };
		for (int num8 = 0; num8 < array.Length; num8++)
		{
			double cx = (double)array[num8] * (plateThicknessMm + num9 / 2.0);
			Box(model3DGroup, cx, 0.0, nrybPYxan27 / 2.0 + num9 / 2.0, num9, beamFlangeWidthMm, num9, color);
			Box(model3DGroup, cx, 0.0, (0.0 - nrybPYxan27) / 2.0 - num9 / 2.0, num9, beamFlangeWidthMm, num9, color);
		}
		return model3DGroup;
	}

	private static void xQnxJTPGd8P(Model3DGroup model3DGroup_0, double double_0, int int_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, Color color_0)
	{
		double cx = double_0 + (double)int_0 * (double_1 / 2.0);
		double sz = Math.Max(10.0, double_2 - 2.0 * double_5);
		Box(model3DGroup_0, cx, 0.0, 0.0, double_1, double_4, sz, color_0);
		Box(model3DGroup_0, cx, 0.0, double_2 / 2.0 - double_5 / 2.0, double_1, double_3, double_5, color_0);
		Box(model3DGroup_0, cx, 0.0, (0.0 - double_2) / 2.0 + double_5 / 2.0, double_1, double_3, double_5, color_0);
	}

	public static void Box(Model3DGroup group, double cx, double cy, double cz, double sx, double sy, double sz, Color color)
	{
		if (sx > 0.0 && !(sy <= 0.0) && sz > 0.0)
		{
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			double x = cx - sx / 2.0;
			double x2 = cx + sx / 2.0;
			double y = cy - sy / 2.0;
			double y2 = cy + sy / 2.0;
			double z = cz - sz / 2.0;
			double z2 = cz + sz / 2.0;
			Point3D[] array = new Point3D[8]
			{
				new Point3D(x, y, z),
				new Point3D(x2, y, z),
				new Point3D(x2, y2, z),
				new Point3D(x, y2, z),
				new Point3D(x, y, z2),
				new Point3D(x2, y, z2),
				new Point3D(x2, y2, z2),
				new Point3D(x, y2, z2)
			};
			foreach (Point3D value in array)
			{
				meshGeometry3D.Positions.Add(value);
			}
			int[] array2 = new int[36]
			{
				0, 2, 1, 0, 3, 2, 4, 5, 6, 4,
				6, 7, 0, 1, 5, 0, 5, 4, 2, 3,
				7, 2, 7, 6, 0, 4, 7, 0, 7, 3,
				1, 2, 6, 1, 6, 5
			};
			foreach (int value2 in array2)
			{
				meshGeometry3D.TriangleIndices.Add(value2);
			}
			DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(color));
			group.Children.Add(new GeometryModel3D(meshGeometry3D, diffuseMaterial)
			{
				BackMaterial = diffuseMaterial
			});
		}
	}

	public static void K69xJ3wTLv0(Canvas canvas_0, PerspectiveCamera perspectiveCamera_0, BeamSplicePlateDesignInput beamSplicePlateDesignInput_0, Color color_0, double double_0, double double_1)
	{
		if (canvas_0 == null || perspectiveCamera_0 == null || !(double_0 > 0.0) || double_1 <= 0.0 || beamSplicePlateDesignInput_0 == null)
		{
			return;
		}
		canvas_0.Children.Clear();
		double beamHeightMm = beamSplicePlateDesignInput_0.BeamHeightMm;
		double beamFlangeWidthMm = beamSplicePlateDesignInput_0.BeamFlangeWidthMm;
		double plateThicknessMm = beamSplicePlateDesignInput_0.PlateThicknessMm;
		double plateWidthMm = beamSplicePlateDesignInput_0.PlateWidthMm;
		double plateHeightMm = beamSplicePlateDesignInput_0.PlateHeightMm;
		double d = Math.Atan(Math.Abs(beamSplicePlateDesignInput_0.BeamSlopePercent) / 100.0);
		double num = beamHeightMm / Math.Cos(d);
		double num2 = 0.0;
		if (beamSplicePlateDesignInput_0.EndPlatePattern == BeamSpliceEndPlatePattern.ExtendedOneSide)
		{
			double num3 = beamSplicePlateDesignInput_0.DistFMm + beamSplicePlateDesignInput_0.DistBMm;
			num2 = num / 2.0 + num3 - plateHeightMm / 2.0;
		}
		Action<Point3D, Point3D, string> action = (Point3D a, Point3D b, string label) =>
		{
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			System.Windows.Point? val = Project(a, perspectiveCamera_0, double_0, double_1);
			System.Windows.Point? val2 = Project(b, perspectiveCamera_0, double_0, double_1);
			if (val.HasValue && val2.HasValue)
			{
				SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
				UIElementCollection children = canvas_0.Children;
				Line line = new Line();
				Point value3 = val.Value;
				line.X1 = value3.X;
				value3 = val.Value;
				line.Y1 = value3.Y;
				value3 = val2.Value;
				line.X2 = value3.X;
				value3 = val2.Value;
				line.Y2 = value3.Y;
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
				TextBlock element2 = new TextBlock
				{
					Text = label,
					Foreground = solidColorBrush,
					FontSize = 11.0,
					FontWeight = FontWeights.SemiBold
				};
				value3 = val.Value;
				double x = value3.X;
				value3 = val2.Value;
				Canvas.SetLeft(element2, (x + value3.X) / 2.0 + 4.0);
				value3 = val.Value;
				double y = value3.Y;
				value3 = val2.Value;
				Canvas.SetTop(element2, (y + value3.Y) / 2.0 - 16.0);
				canvas_0.Children.Add(element2);
			}
		};
		double num4 = plateWidthMm / 2.0;
		double num5 = num2 - plateHeightMm / 2.0;
		double z = num2 + plateHeightMm / 2.0;
		action(new Point3D(plateThicknessMm + 10.0, 0.0 - num4, num5 - 35.0), new Point3D(plateThicknessMm + 10.0, num4, num5 - 35.0), $"bp = {plateWidthMm:0.#} mm");
		action(new Point3D(plateThicknessMm + 10.0, num4 + 35.0, num5), new Point3D(plateThicknessMm + 10.0, num4 + 35.0, z), $"hp = {plateHeightMm:0.#} mm");
		action(new Point3D(0.0 - plateThicknessMm, 0.0 - num4 - 25.0, num2), new Point3D(plateThicknessMm, 0.0 - num4 - 25.0, num2), $"2 x tp = 2 x {plateThicknessMm:0.#} mm");
		action(new Point3D(-250.0, beamFlangeWidthMm / 2.0 + 20.0, (0.0 - num) / 2.0), new Point3D(-250.0, beamFlangeWidthMm / 2.0 + 20.0, num / 2.0), $"h = {beamHeightMm:0.#} mm");
		action(new Point3D(-350.0, (0.0 - beamFlangeWidthMm) / 2.0, num / 2.0 + 25.0), new Point3D(-350.0, beamFlangeWidthMm / 2.0, num / 2.0 + 25.0), $"bf = {beamFlangeWidthMm:0.#} mm");
		if (!(beamSplicePlateDesignInput_0.DistGMm <= 0.0))
		{
			action(new Point3D(plateThicknessMm + 10.0, (0.0 - beamSplicePlateDesignInput_0.DistGMm) / 2.0, num2), new Point3D(plateThicknessMm + 10.0, beamSplicePlateDesignInput_0.DistGMm / 2.0, num2), $"G = {beamSplicePlateDesignInput_0.DistGMm:0.#} mm");
		}
		List<BeamSpliceCalculator.vnpOvObPaKptGIFg3d3T> list = BeamSpliceCalculator.uTRxRSlj9La(beamSplicePlateDesignInput_0);
		double d2 = Math.Abs(beamSplicePlateDesignInput_0.BeamSlopePercent) / 100.0;
		double jHqbRHQURHp = beamSplicePlateDesignInput_0.BeamHeightMm / Math.Cos(Math.Atan(d2));
		List<double> list2 = ((list.Count <= 0) ? BeamSpliceSpacingParser.dIixRhgjomo(beamSplicePlateDesignInput_0.BeamHeightMm, beamSplicePlateDesignInput_0.BeamSlopePercent, beamSplicePlateDesignInput_0.TopLayersStr, beamSplicePlateDesignInput_0.WebLayersStr, beamSplicePlateDesignInput_0.BottomLayersStr) : list.Select((BeamSpliceCalculator.vnpOvObPaKptGIFg3d3T r) => r.YModel - jHqbRHQURHp / 2.0).ToList());
		if (list2.Count > 1)
		{
			for (int num6 = 0; num6 < list2.Count - 1 && num6 < 3; num6++)
			{
				double num7 = list2[num6];
				double num8 = list2[num6 + 1];
				double value = Math.Abs(num7 - num8);
				action(new Point3D(plateThicknessMm + 10.0, (0.0 - beamSplicePlateDesignInput_0.DistGMm) / 2.0 - 25.0, num8), new Point3D(plateThicknessMm + 10.0, (0.0 - beamSplicePlateDesignInput_0.DistGMm) / 2.0 - 25.0, num7), $"p{num6 + 1} = {value:0.#} mm");
			}
		}
		string value2 = ((beamSplicePlateDesignInput_0.BeamSlopePercent <= 0.0) ? "" : $" | i = {beamSplicePlateDesignInput_0.BeamSlopePercent:0.#}%");
		TextBlock element = new TextBlock
		{
			Text = $"{beamSplicePlateDesignInput_0.BoltRowCount * 2} Bu lông M{beamSplicePlateDesignInput_0.BoltDiameterMm:0.#} ({beamSplicePlateDesignInput_0.BoltGrade}){value2}",
			Foreground = new SolidColorBrush(color_0),
			FontSize = 11.0,
			FontWeight = FontWeights.Bold
		};
		Canvas.SetLeft(element, 10.0);
		Canvas.SetTop(element, 10.0);
		canvas_0.Children.Add(element);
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

	public static void J4LxJZ4Cl6s(Canvas canvas_0, BeamSplicePlateDesignInput beamSplicePlateDesignInput_0, BeamSpliceDesignResult beamSpliceDesignResult_0, Color color_0, Color color_1)
	{
		//IL_1bf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c09: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1732: Unknown result type (might be due to invalid IL or missing references)
		//IL_1685: Unknown result type (might be due to invalid IL or missing references)
		//IL_168a: Unknown result type (might be due to invalid IL or missing references)
		//IL_169b: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a0: Unknown result type (might be due to invalid IL or missing references)
		if (canvas_0 == null)
		{
			return;
		}
		canvas_0.Children.Clear();
		if (beamSplicePlateDesignInput_0 == null || !(beamSplicePlateDesignInput_0.PlateWidthMm > 0.0) || beamSplicePlateDesignInput_0.PlateHeightMm <= 0.0 || !(beamSplicePlateDesignInput_0.BeamHeightMm > 0.0))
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
		double plateWidthMm = beamSplicePlateDesignInput_0.PlateWidthMm;
		double beamHeightMm = beamSplicePlateDesignInput_0.BeamHeightMm;
		double d = Math.Atan(Math.Abs(beamSplicePlateDesignInput_0.BeamSlopePercent) / 100.0);
		double H8ybRjr2u3f = beamHeightMm / Math.Cos(d);
		double beamFlangeWidthMm = beamSplicePlateDesignInput_0.BeamFlangeWidthMm;
		double beamFlangeThicknessMm = beamSplicePlateDesignInput_0.BeamFlangeThicknessMm;
		double beamWebThicknessMm = beamSplicePlateDesignInput_0.BeamWebThicknessMm;
		double num3 = ((beamSplicePlateDesignInput_0.DistFMm <= 0.0) ? 40.0 : beamSplicePlateDesignInput_0.DistFMm);
		double num4 = 0.0;
		double num5 = H8ybRjr2u3f;
		if (beamSpliceDesignResult_0?.BoltRows != null && beamSpliceDesignResult_0.BoltRows.Count > 0)
		{
			foreach (BeamSpliceBoltRowResult boltRow in beamSpliceDesignResult_0.BoltRows)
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
		double num9;
		double num10;
		if (beamSplicePlateDesignInput_0.EndPlatePattern != BeamSpliceEndPlatePattern.Flush)
		{
			if (beamSplicePlateDesignInput_0.EndPlatePattern != BeamSpliceEndPlatePattern.ExtendedBothSides)
			{
				num6 = ((num4 >= 0.0) ? 0.0 : (num4 - num3));
				double num7 = Math.Max(H8ybRjr2u3f, num5 + num3);
				double num8 = Math.Max(beamSplicePlateDesignInput_0.PlateHeightMm, num7 - num6);
				num9 = num6 + num8;
				num10 = num9 - num6;
			}
			else
			{
				double num11 = Math.Max(num3, (beamSplicePlateDesignInput_0.PlateHeightMm - H8ybRjr2u3f) / 2.0);
				num9 = H8ybRjr2u3f + num11;
				num6 = 0.0 - num11;
				num10 = num9 - num6;
			}
		}
		else
		{
			num9 = H8ybRjr2u3f;
			num6 = 0.0;
			num10 = H8ybRjr2u3f;
		}
		double KafbRcBQbPF = (num9 + num6) / 2.0;
		double num12 = 130.0;
		double num13 = (0.0 - plateWidthMm) / 2.0 - 55.0;
		double num14 = plateWidthMm / 2.0 + 80.0 + num12 + 150.0;
		double num15 = num14 - num13;
		double num16 = num10 + 100.0;
		double DNybRx1acuW = Math.Max(0.01, Math.Min((num - 50.0) / num15, (num2 - 50.0) / num16));
		double JrbbR9IyV09 = (num13 + num14) / 2.0;
		double bWabRMh6W0r = num / 2.0;
		double icTbRmCVspq = num2 / 2.0;
		Func<double, double> RRQbR3xdGXy = (double x) => bWabRMh6W0r + (x - JrbbR9IyV09) * DNybRx1acuW;
		Func<double, double> SWfbRNNt8Uv = (double y) => icTbRmCVspq - y * DNybRx1acuW;
		Rectangle element = new Rectangle
		{
			Width = plateWidthMm * DNybRx1acuW,
			Height = num10 * DNybRx1acuW,
			Stroke = new SolidColorBrush(color_0),
			StrokeThickness = 1.6,
			Fill = new SolidColorBrush(Color.FromArgb(28, color_0.R, color_0.G, color_0.B))
		};
		Canvas.SetLeft(element, RRQbR3xdGXy((0.0 - plateWidthMm) / 2.0));
		Canvas.SetTop(element, SWfbRNNt8Uv(num9 - KafbRcBQbPF));
		canvas_0.Children.Add(element);
		double value = ((beamSplicePlateDesignInput_0.DistBMm <= 0.0) ? 50.0 : beamSplicePlateDesignInput_0.DistBMm);
		double num17 = ((beamSplicePlateDesignInput_0.DistCMm <= 0.0) ? 60.0 : beamSplicePlateDesignInput_0.DistCMm);
		double num18 = ((beamSplicePlateDesignInput_0.DistPMm <= 0.0) ? 110.0 : beamSplicePlateDesignInput_0.DistPMm);
		List<BeamSpliceBoltRowResult> obj = ((beamSpliceDesignResult_0?.BoltRows != null && beamSpliceDesignResult_0.BoltRows.Count > 0) ? beamSpliceDesignResult_0.BoltRows.OrderByDescending((BeamSpliceBoltRowResult r) => r.YModel).ToList() : null);
		if (obj != null)
		{
			obj.Where((BeamSpliceBoltRowResult r) => r.IsOuterFlange || r.YModel > H8ybRjr2u3f).ToList();
			if (obj == null)
			{
				goto IL_0c12;
			}
		}
		else if (obj == null)
		{
			goto IL_0c12;
		}
		object obj2 = obj.Where((BeamSpliceBoltRowResult r) => !r.IsOuterFlange && r.YModel <= H8ybRjr2u3f).ToList();
		goto IL_0c14;
		IL_0c14:
		object obj3 = obj2;
		BeamSpliceBoltRowResult beamSpliceBoltRowResult2 = ((obj3 != null) ? ((IEnumerable<BeamSpliceBoltRowResult>)obj3).FirstOrDefault() : null);
		List<BeamSpliceBoltRowResult> list = ((obj2 == null) ? null : ((IEnumerable<BeamSpliceBoltRowResult>)obj2).Skip(1).ToList());
		double num19 = 3.0;
		double width = Math.Max(4.0, (plateWidthMm - 6.0) * DNybRx1acuW);
		double num20 = RRQbR3xdGXy((0.0 - plateWidthMm) / 2.0 + num19);
		if (beamSplicePlateDesignInput_0.EndPlatePattern != BeamSpliceEndPlatePattern.Flush && num9 > H8ybRjr2u3f + 1.0)
		{
			double num21 = num9;
			double num22 = H8ybRjr2u3f;
			double num23 = num21 - num22;
			if (num23 > 2.0)
			{
				Rectangle element2 = new Rectangle
				{
					Width = width,
					Height = Math.Max(2.0, num23 * DNybRx1acuW),
					RadiusX = 4.0,
					RadiusY = 4.0,
					Fill = new SolidColorBrush(Color.FromArgb(24, 245, 158, 11)),
					Stroke = new SolidColorBrush(Color.FromRgb(245, 158, 11)),
					StrokeThickness = 1.0,
					StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
				};
				Canvas.SetLeft(element2, num20);
				Canvas.SetTop(element2, SWfbRNNt8Uv(num21 - KafbRcBQbPF));
				canvas_0.Children.Add(element2);
				string text = $"Ô 1: Nhô ngoài (b={value:0}mm)";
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
				Canvas.SetLeft(border, num20 + 4.0);
				Canvas.SetTop(border, SWfbRNNt8Uv(num21 - KafbRcBQbPF) + 3.0);
				canvas_0.Children.Add(border);
			}
		}
		double num24 = H8ybRjr2u3f - beamFlangeThicknessMm;
		double num25;
		if (beamSpliceBoltRowResult2 != null)
		{
			num25 = ((list != null && list.Count > 0) ? Math.Max(beamFlangeThicknessMm + 5.0, (beamSpliceBoltRowResult2.YModel + list[0].YModel) / 2.0) : Math.Max(beamFlangeThicknessMm + 5.0, beamSpliceBoltRowResult2.YModel - num17 / 2.0));
		}
		else
		{
			num25 = Math.Max(beamFlangeThicknessMm, num24 - num17);
		}
		double num26 = num24 - num25;
		if (!(num26 <= 2.0))
		{
			Rectangle element3 = new Rectangle
			{
				Width = width,
				Height = Math.Max(2.0, num26 * DNybRx1acuW),
				RadiusX = 4.0,
				RadiusY = 4.0,
				Fill = new SolidColorBrush(Color.FromArgb(22, 56, 139, 253)),
				Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
			};
			Canvas.SetLeft(element3, num20);
			Canvas.SetTop(element3, SWfbRNNt8Uv(num24 - KafbRcBQbPF));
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
				Text = $"Ô 2: Trong cánh (c={num17:0}mm)",
				FontSize = 9.0,
				FontWeight = FontWeights.SemiBold,
				Foreground = new SolidColorBrush(Color.FromRgb(121, 192, byte.MaxValue))
			};
			Canvas.SetLeft(border2, num20 + 4.0);
			Canvas.SetTop(border2, SWfbRNNt8Uv(num24 - KafbRcBQbPF) + 3.0);
			canvas_0.Children.Add(border2);
		}
		if (list != null && list.Count > 0)
		{
			double num27 = num25;
			double yModel = list.Last().YModel;
			double num28 = Math.Max(beamFlangeThicknessMm + 5.0, yModel - num18 / 2.0);
			double num29 = num27 - num28;
			if (num29 > 2.0)
			{
				Rectangle element4 = new Rectangle
				{
					Width = width,
					Height = Math.Max(2.0, num29 * DNybRx1acuW),
					RadiusX = 4.0,
					RadiusY = 4.0,
					Fill = new SolidColorBrush(Color.FromArgb(20, 168, 85, 247)),
					Stroke = new SolidColorBrush(Color.FromRgb(168, 85, 247)),
					StrokeThickness = 1.0,
					StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
				};
				Canvas.SetLeft(element4, num20);
				Canvas.SetTop(element4, SWfbRNNt8Uv(num27 - KafbRcBQbPF));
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
					Text = $"Ô 3: Vùng bụng ({list.Count} hàng, p={num18:0}mm)",
					FontSize = 9.0,
					FontWeight = FontWeights.SemiBold,
					Foreground = new SolidColorBrush(Color.FromRgb(216, 180, 254))
				};
				Canvas.SetLeft(border3, num20 + 4.0);
				Canvas.SetTop(border3, SWfbRNNt8Uv(num27 - KafbRcBQbPF) + 3.0);
				canvas_0.Children.Add(border3);
			}
		}
		TextBlock element5 = new TextBlock
		{
			Text = $"{plateWidthMm:0} × {num10:0} × {beamSplicePlateDesignInput_0.PlateThicknessMm:0} mm",
			Foreground = new SolidColorBrush(color_0),
			FontSize = 11.0,
			FontWeight = FontWeights.Bold
		};
		Canvas.SetLeft(element5, RRQbR3xdGXy((0.0 - plateWidthMm) / 2.0));
		Canvas.SetTop(element5, SWfbRNNt8Uv(num9 - KafbRcBQbPF) - 20.0);
		canvas_0.Children.Add(element5);
		double num30 = H8ybRjr2u3f / 2.0 - KafbRcBQbPF;
		Rectangle element6 = new Rectangle
		{
			Width = beamFlangeWidthMm * DNybRx1acuW,
			Height = Math.Max(1.5, beamFlangeThicknessMm * DNybRx1acuW),
			Fill = new SolidColorBrush(Color.FromArgb(180, 88, 166, byte.MaxValue)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.0
		};
		Canvas.SetLeft(element6, RRQbR3xdGXy((0.0 - beamFlangeWidthMm) / 2.0));
		Canvas.SetTop(element6, SWfbRNNt8Uv(num30 + H8ybRjr2u3f / 2.0));
		canvas_0.Children.Add(element6);
		Rectangle element7 = new Rectangle
		{
			Width = beamFlangeWidthMm * DNybRx1acuW,
			Height = Math.Max(1.5, beamFlangeThicknessMm * DNybRx1acuW),
			Fill = new SolidColorBrush(Color.FromArgb(180, 88, 166, byte.MaxValue)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.0
		};
		Canvas.SetLeft(element7, RRQbR3xdGXy((0.0 - beamFlangeWidthMm) / 2.0));
		Canvas.SetTop(element7, SWfbRNNt8Uv(num30 - H8ybRjr2u3f / 2.0 + beamFlangeThicknessMm));
		canvas_0.Children.Add(element7);
		double num31 = Math.Max(2.0, H8ybRjr2u3f - 2.0 * beamFlangeThicknessMm);
		Rectangle element8 = new Rectangle
		{
			Width = Math.Max(1.2, beamWebThicknessMm * DNybRx1acuW),
			Height = num31 * DNybRx1acuW,
			Fill = new SolidColorBrush(Color.FromArgb(140, 88, 166, byte.MaxValue)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.0
		};
		Canvas.SetLeft(element8, RRQbR3xdGXy((0.0 - beamWebThicknessMm) / 2.0));
		Canvas.SetTop(element8, SWfbRNNt8Uv(num30 + H8ybRjr2u3f / 2.0 - beamFlangeThicknessMm));
		canvas_0.Children.Add(element8);
		double arg = beamFlangeThicknessMm / 2.0 - KafbRcBQbPF;
		Line element9 = new Line
		{
			X1 = RRQbR3xdGXy((0.0 - plateWidthMm) / 2.0 - 20.0),
			Y1 = SWfbRNNt8Uv(arg),
			X2 = RRQbR3xdGXy(plateWidthMm / 2.0 + 35.0),
			Y2 = SWfbRNNt8Uv(arg),
			Stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 107, 74)),
			StrokeThickness = 1.4,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
		};
		canvas_0.Children.Add(element9);
		TextBlock element10 = new TextBlock
		{
			Text = "Trục quay (Tâm nén C)",
			Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 107, 74)),
			FontSize = 10.0,
			FontWeight = FontWeights.Bold
		};
		Canvas.SetLeft(element10, RRQbR3xdGXy(plateWidthMm / 2.0 + 40.0));
		Canvas.SetTop(element10, SWfbRNNt8Uv(arg) - 7.0);
		canvas_0.Children.Add(element10);
		double num32 = ((!(beamSplicePlateDesignInput_0.BoltGaugeGMm <= 0.0)) ? beamSplicePlateDesignInput_0.BoltGaugeGMm : 100.0);
		double num33 = Math.Max(3.5, beamSplicePlateDesignInput_0.BoltDiameterMm / 2.0 * DNybRx1acuW);
		double num34 = RRQbR3xdGXy(plateWidthMm / 2.0 + 75.0);
		Line element11 = new Line
		{
			X1 = num34,
			Y1 = SWfbRNNt8Uv(num9 - KafbRcBQbPF + 10.0),
			X2 = num34,
			Y2 = SWfbRNNt8Uv(num6 - KafbRcBQbPF - 10.0),
			Stroke = new SolidColorBrush(Color.FromArgb(120, 150, 160, 175)),
			StrokeThickness = 1.0
		};
		canvas_0.Children.Add(element11);
		TextBlock element12 = new TextBlock
		{
			Text = "Biểu đồ phân bố lực kéo bu lông Nt (kN)",
			Foreground = new SolidColorBrush(Color.FromRgb(201, 209, 217)),
			FontSize = 10.0,
			FontWeight = FontWeights.SemiBold
		};
		Canvas.SetLeft(element12, num34);
		Canvas.SetTop(element12, SWfbRNNt8Uv(num9 - KafbRcBQbPF) - 20.0);
		canvas_0.Children.Add(element12);
		double num35 = ((beamSpliceDesignResult_0 != null && beamSpliceDesignResult_0.BoltRows != null && beamSpliceDesignResult_0.BoltRows.Count > 0) ? Math.Max(1.0, beamSpliceDesignResult_0.BoltRows.Max((BeamSpliceBoltRowResult r) => r.TensionForceKn)) : 100.0);
		System.Windows.Point? val = null;
		if (beamSpliceDesignResult_0 != null && beamSpliceDesignResult_0.BoltRows != null && beamSpliceDesignResult_0.BoltRows.Count > 0)
		{
			Point value2;
			for (int num36 = 0; num36 < beamSpliceDesignResult_0.BoltRows.Count; num36++)
			{
				BeamSpliceBoltRowResult beamSpliceBoltRowResult3 = beamSpliceDesignResult_0.BoltRows[num36];
				double arg2 = ((!(beamSpliceBoltRowResult3.YModel <= 0.0)) ? beamSpliceBoltRowResult3.YModel : (beamFlangeThicknessMm / 2.0 + beamSpliceBoltRowResult3.DistYMm)) - KafbRcBQbPF;
				double[] array = new double[2] { -1.0, 1.0 };
				foreach (double num38 in array)
				{
					Ellipse element13 = new Ellipse
					{
						Width = num33 * 2.0,
						Height = num33 * 2.0,
						Fill = ((beamSpliceBoltRowResult3.State == BeamSpliceCheckState.Pass) ? new SolidColorBrush(Color.FromRgb(34, 197, 94)) : new SolidColorBrush(Color.FromRgb(239, 68, 68))),
						Stroke = Brushes.White,
						StrokeThickness = 1.0,
						ToolTip = $"Hàng {beamSpliceBoltRowResult3.RowIndex} ({beamSpliceBoltRowResult3.PositionName}): y={beamSpliceBoltRowResult3.DistYMm:F0}mm | Nt={beamSpliceBoltRowResult3.TensionForceKn:F1} kN | Nv={beamSpliceBoltRowResult3.ShearForceKn:F1} kN (FS={beamSpliceBoltRowResult3.CombinedRatioText})"
					};
					Canvas.SetLeft(element13, RRQbR3xdGXy(num38 * num32 / 2.0) - num33);
					Canvas.SetTop(element13, SWfbRNNt8Uv(arg2) - num33);
					canvas_0.Children.Add(element13);
				}
				Line element14 = new Line
				{
					X1 = RRQbR3xdGXy(num32 / 2.0 + num33),
					Y1 = SWfbRNNt8Uv(arg2),
					X2 = num34,
					Y2 = SWfbRNNt8Uv(arg2),
					Stroke = new SolidColorBrush(Color.FromArgb(70, 200, 210, 220)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 2.0, 2.0 }
				};
				canvas_0.Children.Add(element14);
				double num39 = beamSpliceBoltRowResult3.TensionForceKn / num35 * num12;
				double num40 = num34 + num39;
				double num41 = SWfbRNNt8Uv(arg2);
				Line element15 = new Line
				{
					X1 = num34,
					Y1 = num41,
					X2 = num40,
					Y2 = num41,
					Stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 202, 40)),
					StrokeThickness = 2.4
				};
				canvas_0.Children.Add(element15);
				if (val.HasValue)
				{
					Line line = new Line();
					value2 = val.Value;
					line.X1 = value2.X;
					value2 = val.Value;
					line.Y1 = value2.Y;
					line.X2 = num40;
					line.Y2 = num41;
					line.Stroke = new SolidColorBrush(Color.FromArgb(160, byte.MaxValue, 202, 40));
					line.StrokeThickness = 1.2;
					line.StrokeDashArray = new DoubleCollection { 3.0, 2.0 };
					Line element16 = line;
					canvas_0.Children.Add(element16);
				}
				val = new Point(num40, num41);
				TextBlock element17 = new TextBlock
				{
					Text = $"Hàng {beamSpliceBoltRowResult3.RowIndex}: Nt = {beamSpliceBoltRowResult3.TensionForceKn:F1} kN (FS = {beamSpliceBoltRowResult3.CombinedRatioText})",
					Foreground = ((beamSpliceBoltRowResult3.State == BeamSpliceCheckState.Pass) ? new SolidColorBrush(Color.FromRgb(201, 209, 217)) : new SolidColorBrush(Color.FromRgb(byte.MaxValue, 107, 74))),
					FontSize = 10.0,
					FontWeight = FontWeights.SemiBold
				};
				Canvas.SetLeft(element17, num40 + 6.0);
				Canvas.SetTop(element17, num41 - 7.0);
				canvas_0.Children.Add(element17);
			}
			if (val.HasValue)
			{
				Line line2 = new Line();
				value2 = val.Value;
				line2.X1 = value2.X;
				value2 = val.Value;
				line2.Y1 = value2.Y;
				line2.X2 = num34;
				line2.Y2 = SWfbRNNt8Uv(arg);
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
				double num44 = Math.Min(yStart, yEnd);
				double num45 = Math.Max(yStart, yEnd);
				double num46 = SWfbRNNt8Uv(num45 - KafbRcBQbPF);
				double num47 = SWfbRNNt8Uv(num44 - KafbRcBQbPF);
				Line element19 = new Line
				{
					X1 = cXDim,
					Y1 = num46,
					X2 = cXDim,
					Y2 = num47,
					Stroke = new SolidColorBrush(Color.FromArgb(200, 160, 175, 195)),
					StrokeThickness = 1.0
				};
				canvas_0.Children.Add(element19);
				double num48 = ((cXDim >= cXObj) ? 4 : (-4));
				Line element20 = new Line
				{
					X1 = cXObj,
					Y1 = num46,
					X2 = cXDim + num48,
					Y2 = num46,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				Line element21 = new Line
				{
					X1 = cXObj,
					Y1 = num47,
					X2 = cXDim + num48,
					Y2 = num47,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				canvas_0.Children.Add(element20);
				canvas_0.Children.Add(element21);
				double num49 = 3.5;
				Line element22 = new Line
				{
					X1 = cXDim - num49,
					Y1 = num46 + num49,
					X2 = cXDim + num49,
					Y2 = num46 - num49,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				Line element23 = new Line
				{
					X1 = cXDim - num49,
					Y1 = num47 + num49,
					X2 = cXDim + num49,
					Y2 = num47 - num49,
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
				double num50 = (num46 + num47) / 2.0;
				desiredSize = textBlock.DesiredSize;
				Canvas.SetTop(textBlock, num50 - desiredSize.Height / 2.0);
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
				double arg3 = Math.Min(xStart, xEnd);
				double arg4 = Math.Max(xStart, xEnd);
				double num44 = RRQbR3xdGXy(arg3);
				double num45 = RRQbR3xdGXy(arg4);
				Line element19 = new Line
				{
					X1 = num44,
					Y1 = cYDim,
					X2 = num45,
					Y2 = cYDim,
					Stroke = new SolidColorBrush(Color.FromArgb(200, 160, 175, 195)),
					StrokeThickness = 1.0
				};
				canvas_0.Children.Add(element19);
				double num46 = ((cYDim >= cYObj) ? 4 : (-4));
				Line element20 = new Line
				{
					X1 = num44,
					Y1 = cYObj,
					X2 = num44,
					Y2 = cYDim + num46,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				Line element21 = new Line
				{
					X1 = num45,
					Y1 = cYObj,
					X2 = num45,
					Y2 = cYDim + num46,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				canvas_0.Children.Add(element20);
				canvas_0.Children.Add(element21);
				double num47 = 3.5;
				Line element22 = new Line
				{
					X1 = num44 - num47,
					Y1 = cYDim + num47,
					X2 = num44 + num47,
					Y2 = cYDim - num47,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				Line element23 = new Line
				{
					X1 = num45 - num47,
					Y1 = cYDim + num47,
					X2 = num45 + num47,
					Y2 = cYDim - num47,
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
				double num48 = (num44 + num45) / 2.0;
				Size desiredSize = textBlock.DesiredSize;
				Canvas.SetLeft(textBlock, num48 - desiredSize.Width / 2.0);
				desiredSize = textBlock.DesiredSize;
				Canvas.SetTop(textBlock, cYDim - desiredSize.Height - 3.0);
				canvas_0.Children.Add(textBlock);
			}
		};
		double num42 = RRQbR3xdGXy((0.0 - plateWidthMm) / 2.0) - 24.0;
		action(num42, num9, num6, RRQbR3xdGXy((0.0 - plateWidthMm) / 2.0), $"Hmb={num10:0}");
		action(num42 - 28.0, H8ybRjr2u3f, 0.0, RRQbR3xdGXy((0.0 - plateWidthMm) / 2.0), $"Hb={H8ybRjr2u3f:0}");
		double num43 = SWfbRNNt8Uv(num9 - KafbRcBQbPF) - 20.0;
		action2(num43, (0.0 - plateWidthMm) / 2.0, plateWidthMm / 2.0, SWfbRNNt8Uv(num9 - KafbRcBQbPF), $"Bmb={plateWidthMm:0}");
		action2(num43 - 20.0, (0.0 - num32) / 2.0, num32 / 2.0, SWfbRNNt8Uv(num9 - KafbRcBQbPF), $"G={num32:0}");
		return;
		IL_0c12:
		obj2 = null;
		goto IL_0c14;
	}

	public static void HhDxJPx0cyH(Canvas canvas_0, BeamSplicePlateDesignInput beamSplicePlateDesignInput_0, BeamSpliceDesignResult beamSpliceDesignResult_0, Color color_0, Color color_1)
	{
		//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ded: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1107: Unknown result type (might be due to invalid IL or missing references)
		//IL_113f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1177: Unknown result type (might be due to invalid IL or missing references)
		//IL_119e: Unknown result type (might be due to invalid IL or missing references)
		//IL_182b: Unknown result type (might be due to invalid IL or missing references)
		//IL_183b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1840: Unknown result type (might be due to invalid IL or missing references)
		//IL_185f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1864: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bdc: Unknown result type (might be due to invalid IL or missing references)
		if (canvas_0 == null)
		{
			return;
		}
		canvas_0.Children.Clear();
		if (beamSplicePlateDesignInput_0 == null || !(beamSplicePlateDesignInput_0.BeamHeightMm > 0.0) || beamSplicePlateDesignInput_0.PlateThicknessMm <= 0.0)
		{
			return;
		}
		double num = canvas_0.ActualWidth;
		double num2 = canvas_0.ActualHeight;
		if (!(num >= 100.0))
		{
			num = 600.0;
		}
		if (num2 < 100.0)
		{
			num2 = 450.0;
		}
		double hJXbRrKOSSi = beamSplicePlateDesignInput_0.BeamHeightMm;
		double beamFlangeWidthMm = beamSplicePlateDesignInput_0.BeamFlangeWidthMm;
		double beamFlangeThicknessMm = beamSplicePlateDesignInput_0.BeamFlangeThicknessMm;
		double beamWebThicknessMm = beamSplicePlateDesignInput_0.BeamWebThicknessMm;
		double plateThicknessMm = beamSplicePlateDesignInput_0.PlateThicknessMm;
		double plateWidthMm = beamSplicePlateDesignInput_0.PlateWidthMm;
		double num3 = ((beamSplicePlateDesignInput_0.DistFMm <= 0.0) ? 40.0 : beamSplicePlateDesignInput_0.DistFMm);
		double num4 = ((beamSplicePlateDesignInput_0.BoltDiameterMm <= 0.0) ? 16.0 : beamSplicePlateDesignInput_0.BoltDiameterMm);
		double arg = ((beamSplicePlateDesignInput_0.WeldFlangeLegHwfMm <= 0.0) ? 8.0 : beamSplicePlateDesignInput_0.WeldFlangeLegHwfMm);
		double num5 = 0.0;
		double num6 = hJXbRrKOSSi;
		if (beamSpliceDesignResult_0?.BoltRows != null && beamSpliceDesignResult_0.BoltRows.Count > 0)
		{
			foreach (BeamSpliceBoltRowResult boltRow in beamSpliceDesignResult_0.BoltRows)
			{
				if (!(boltRow.YModel <= num6))
				{
					num6 = boltRow.YModel;
				}
				if (boltRow.YModel < num5)
				{
					num5 = boltRow.YModel;
				}
			}
		}
		double num7 = ((beamSplicePlateDesignInput_0.PlateHeightMm <= 50.0) ? 500.0 : beamSplicePlateDesignInput_0.PlateHeightMm);
		double num8;
		double num9;
		if (beamSplicePlateDesignInput_0.EndPlatePattern != BeamSpliceEndPlatePattern.Flush)
		{
			if (beamSplicePlateDesignInput_0.EndPlatePattern != BeamSpliceEndPlatePattern.ExtendedBothSides)
			{
				num8 = ((num5 >= 0.0) ? 0.0 : (num5 - num3));
				num9 = num8 + num7;
			}
			else
			{
				double num10 = (num6 + num5) / 2.0;
				num9 = num10 + num7 / 2.0;
				num8 = num10 - num7 / 2.0;
			}
		}
		else
		{
			num9 = hJXbRrKOSSi;
			num8 = 0.0;
			num7 = hJXbRrKOSSi;
		}
		double num11 = num9 - num8;
		Math.Abs(num11 - hJXbRrKOSSi);
		double num12 = 280.0;
		double num13 = 0.0 - plateThicknessMm - num12 - 70.0;
		double num14 = plateThicknessMm + num12 + 75.0;
		double num15 = num8 - 50.0;
		double num16 = num9 + 55.0;
		double num17 = num14 - num13;
		double num18 = num16 - num15;
		double MmObRG7aN6c = Math.Max(0.1, Math.Min((num - 40.0) / num17, (num2 - 40.0) / num18));
		double qVObRBlh46b = (num13 + num14) / 2.0;
		double zL4bRwBV3Ut = (num15 + num16) / 2.0;
		double sfUbRvJJu3r = num / 2.0;
		double RCjbRhA8whw = num2 / 2.0;
		Func<double, double> eQwbRQ3uUgq = (double x) => sfUbRvJJu3r + (x - qVObRBlh46b) * MmObRG7aN6c;
		Func<double, double> UPpbR6VWMAB = (double y) => RCjbRhA8whw - (y - zL4bRwBV3Ut) * MmObRG7aN6c;
		Rectangle element = new Rectangle
		{
			Width = Math.Max(2.0, plateThicknessMm * MmObRG7aN6c),
			Height = num11 * MmObRG7aN6c,
			Fill = new SolidColorBrush(Color.FromArgb(200, color_0.R, color_0.G, color_0.B)),
			Stroke = new SolidColorBrush(color_0),
			StrokeThickness = 1.4
		};
		Canvas.SetLeft(element, eQwbRQ3uUgq(0.0 - plateThicknessMm));
		Canvas.SetTop(element, UPpbR6VWMAB(num9));
		canvas_0.Children.Add(element);
		Rectangle element2 = new Rectangle
		{
			Width = Math.Max(2.0, plateThicknessMm * MmObRG7aN6c),
			Height = num11 * MmObRG7aN6c,
			Fill = new SolidColorBrush(Color.FromArgb(170, color_0.R, color_0.G, color_0.B)),
			Stroke = new SolidColorBrush(color_0),
			StrokeThickness = 1.4
		};
		Canvas.SetLeft(element2, eQwbRQ3uUgq(0.0));
		Canvas.SetTop(element2, UPpbR6VWMAB(num9));
		canvas_0.Children.Add(element2);
		Line element3 = new Line
		{
			X1 = eQwbRQ3uUgq(0.0),
			Y1 = UPpbR6VWMAB(num9),
			X2 = eQwbRQ3uUgq(0.0),
			Y2 = UPpbR6VWMAB(num8),
			Stroke = Brushes.White,
			StrokeThickness = 1.0
		};
		canvas_0.Children.Add(element3);
		Line element4 = new Line
		{
			X1 = eQwbRQ3uUgq(0.0),
			Y1 = UPpbR6VWMAB(num9 + 25.0),
			X2 = eQwbRQ3uUgq(0.0),
			Y2 = UPpbR6VWMAB(num8 - 25.0),
			Stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 107, 74)),
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection { 6.0, 2.0, 1.5, 2.0 }
		};
		canvas_0.Children.Add(element4);
		TextBlock element5 = new TextBlock
		{
			Text = "CL",
			Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 107, 74)),
			FontSize = 10.0,
			FontWeight = FontWeights.Bold,
			FontFamily = new FontFamily("Consolas, Segoe UI")
		};
		Canvas.SetLeft(element5, eQwbRQ3uUgq(0.0) - 7.0);
		Canvas.SetTop(element5, UPpbR6VWMAB(num9 + 25.0) - 14.0);
		canvas_0.Children.Add(element5);
		double arg2 = 0.0 - plateThicknessMm - num12;
		Rectangle element6 = new Rectangle
		{
			Width = num12 * MmObRG7aN6c,
			Height = Math.Max(1.5, beamFlangeThicknessMm * MmObRG7aN6c),
			Fill = new SolidColorBrush(Color.FromArgb(200, 56, 139, 253)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.2
		};
		Canvas.SetLeft(element6, eQwbRQ3uUgq(arg2));
		Canvas.SetTop(element6, UPpbR6VWMAB(hJXbRrKOSSi));
		canvas_0.Children.Add(element6);
		Rectangle element7 = new Rectangle
		{
			Width = num12 * MmObRG7aN6c,
			Height = Math.Max(1.5, beamFlangeThicknessMm * MmObRG7aN6c),
			Fill = new SolidColorBrush(Color.FromArgb(200, 56, 139, 253)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.2
		};
		Canvas.SetLeft(element7, eQwbRQ3uUgq(arg2));
		Canvas.SetTop(element7, UPpbR6VWMAB(beamFlangeThicknessMm));
		canvas_0.Children.Add(element7);
		double num19 = Math.Max(1.0, hJXbRrKOSSi - 2.0 * beamFlangeThicknessMm);
		Rectangle element8 = new Rectangle
		{
			Width = num12 * MmObRG7aN6c,
			Height = num19 * MmObRG7aN6c,
			Fill = new SolidColorBrush(Color.FromArgb(40, 56, 139, 253)),
			Stroke = new SolidColorBrush(Color.FromArgb(100, 56, 139, 253)),
			StrokeThickness = 0.8
		};
		Canvas.SetLeft(element8, eQwbRQ3uUgq(arg2));
		Canvas.SetTop(element8, UPpbR6VWMAB(hJXbRrKOSSi - beamFlangeThicknessMm));
		canvas_0.Children.Add(element8);
		Polyline polyline = new Polyline
		{
			Stroke = new SolidColorBrush(Color.FromArgb(160, 200, 210, 220)),
			StrokeThickness = 1.2
		};
		double num20 = eQwbRQ3uUgq(arg2);
		polyline.Points.Add(new Point(num20, UPpbR6VWMAB(hJXbRrKOSSi + 8.0)));
		polyline.Points.Add(new Point(num20 + 5.0, UPpbR6VWMAB(hJXbRrKOSSi * 0.65)));
		polyline.Points.Add(new Point(num20 - 5.0, UPpbR6VWMAB(hJXbRrKOSSi * 0.35)));
		polyline.Points.Add(new Point(num20, UPpbR6VWMAB(-8.0)));
		canvas_0.Children.Add(polyline);
		double num21 = plateThicknessMm;
		Rectangle element9 = new Rectangle
		{
			Width = num12 * MmObRG7aN6c,
			Height = Math.Max(1.5, beamFlangeThicknessMm * MmObRG7aN6c),
			Fill = new SolidColorBrush(Color.FromArgb(200, 56, 139, 253)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.2
		};
		Canvas.SetLeft(element9, eQwbRQ3uUgq(num21));
		Canvas.SetTop(element9, UPpbR6VWMAB(hJXbRrKOSSi));
		canvas_0.Children.Add(element9);
		Rectangle element10 = new Rectangle
		{
			Width = num12 * MmObRG7aN6c,
			Height = Math.Max(1.5, beamFlangeThicknessMm * MmObRG7aN6c),
			Fill = new SolidColorBrush(Color.FromArgb(200, 56, 139, 253)),
			Stroke = new SolidColorBrush(Color.FromRgb(56, 139, 253)),
			StrokeThickness = 1.2
		};
		Canvas.SetLeft(element10, eQwbRQ3uUgq(num21));
		Canvas.SetTop(element10, UPpbR6VWMAB(beamFlangeThicknessMm));
		canvas_0.Children.Add(element10);
		Rectangle element11 = new Rectangle
		{
			Width = num12 * MmObRG7aN6c,
			Height = num19 * MmObRG7aN6c,
			Fill = new SolidColorBrush(Color.FromArgb(40, 56, 139, 253)),
			Stroke = new SolidColorBrush(Color.FromArgb(100, 56, 139, 253)),
			StrokeThickness = 0.8
		};
		Canvas.SetLeft(element11, eQwbRQ3uUgq(num21));
		Canvas.SetTop(element11, UPpbR6VWMAB(hJXbRrKOSSi - beamFlangeThicknessMm));
		canvas_0.Children.Add(element11);
		Polyline polyline2 = new Polyline
		{
			Stroke = new SolidColorBrush(Color.FromArgb(160, 200, 210, 220)),
			StrokeThickness = 1.2
		};
		double num22 = eQwbRQ3uUgq(num21 + num12);
		polyline2.Points.Add(new Point(num22, UPpbR6VWMAB(hJXbRrKOSSi + 8.0)));
		polyline2.Points.Add(new Point(num22 - 5.0, UPpbR6VWMAB(hJXbRrKOSSi * 0.65)));
		polyline2.Points.Add(new Point(num22 + 5.0, UPpbR6VWMAB(hJXbRrKOSSi * 0.35)));
		polyline2.Points.Add(new Point(num22, UPpbR6VWMAB(-8.0)));
		canvas_0.Children.Add(polyline2);
		Action<double, double, double, bool> action = (double xW, double yW, double leg, bool isLeft) =>
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			Polygon polygon = new Polygon
			{
				Fill = new SolidColorBrush(Color.FromArgb(220, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
				Stroke = Brushes.White,
				StrokeThickness = 0.8
			};
			double num34 = ((!isLeft) ? 1.0 : (-1.0));
			polygon.Points.Add(new Point(eQwbRQ3uUgq(xW), UPpbR6VWMAB(yW)));
			polygon.Points.Add(new Point(eQwbRQ3uUgq(xW + num34 * leg), UPpbR6VWMAB(yW)));
			polygon.Points.Add(new Point(eQwbRQ3uUgq(xW), UPpbR6VWMAB(yW + ((yW <= hJXbRrKOSSi / 2.0) ? leg : (0.0 - leg)))));
			canvas_0.Children.Add(polygon);
		};
		action(0.0 - plateThicknessMm, hJXbRrKOSSi, arg, arg4: true);
		action(0.0 - plateThicknessMm, hJXbRrKOSSi - beamFlangeThicknessMm, arg, arg4: true);
		action(0.0 - plateThicknessMm, beamFlangeThicknessMm, arg, arg4: true);
		action(0.0 - plateThicknessMm, 0.0, arg, arg4: true);
		action(plateThicknessMm, hJXbRrKOSSi, arg, arg4: false);
		action(plateThicknessMm, hJXbRrKOSSi - beamFlangeThicknessMm, arg, arg4: false);
		action(plateThicknessMm, beamFlangeThicknessMm, arg, arg4: false);
		action(plateThicknessMm, 0.0, arg, arg4: false);
		List<BeamSpliceBoltRowResult> list = beamSpliceDesignResult_0?.BoltRows;
		if (list != null && list.Count > 0)
		{
			foreach (BeamSpliceBoltRowResult item in list)
			{
				double yModel = item.YModel;
				double num23 = Math.Max(2.5, num4 * MmObRG7aN6c);
				double num24 = Math.Max(4.0, num4 * 1.6 * MmObRG7aN6c);
				Line element12 = new Line
				{
					X1 = eQwbRQ3uUgq(0.0 - plateThicknessMm - 22.0),
					Y1 = UPpbR6VWMAB(yModel),
					X2 = eQwbRQ3uUgq(plateThicknessMm + 24.0),
					Y2 = UPpbR6VWMAB(yModel),
					Stroke = new SolidColorBrush(Color.FromArgb(140, 240, 136, 62)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 4.0, 2.0, 1.0, 2.0 }
				};
				canvas_0.Children.Add(element12);
				Rectangle element13 = new Rectangle
				{
					Width = (2.0 * plateThicknessMm + 4.0) * MmObRG7aN6c,
					Height = num23,
					Fill = new SolidColorBrush(Color.FromRgb(240, 136, 62)),
					Stroke = Brushes.White,
					StrokeThickness = 0.8
				};
				Canvas.SetLeft(element13, eQwbRQ3uUgq(0.0 - plateThicknessMm - 2.0));
				Canvas.SetTop(element13, UPpbR6VWMAB(yModel) - num23 / 2.0);
				canvas_0.Children.Add(element13);
				Rectangle element14 = new Rectangle
				{
					Width = Math.Max(3.0, 10.0 * MmObRG7aN6c),
					Height = num24,
					Fill = new SolidColorBrush(Color.FromRgb(210, 105, 30)),
					Stroke = Brushes.White,
					StrokeThickness = 0.9,
					RadiusX = 1.5,
					RadiusY = 1.5
				};
				Canvas.SetLeft(element14, eQwbRQ3uUgq(0.0 - plateThicknessMm - 10.0));
				Canvas.SetTop(element14, UPpbR6VWMAB(yModel) - num24 / 2.0);
				canvas_0.Children.Add(element14);
				Rectangle element15 = new Rectangle
				{
					Width = Math.Max(3.5, 12.0 * MmObRG7aN6c),
					Height = num24,
					Fill = new SolidColorBrush(Color.FromRgb(240, 136, 62)),
					Stroke = Brushes.White,
					StrokeThickness = 0.9,
					RadiusX = 1.5,
					RadiusY = 1.5,
					ToolTip = $"Hàng {item.RowIndex}: y={item.DistYMm:F0}mm | Nt={item.TensionForceKn:F1} kN"
				};
				Canvas.SetLeft(element15, eQwbRQ3uUgq(plateThicknessMm + 2.0));
				Canvas.SetTop(element15, UPpbR6VWMAB(yModel) - num24 / 2.0);
				canvas_0.Children.Add(element15);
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
				double num34 = UPpbR6VWMAB(arg7);
				double num35 = UPpbR6VWMAB(arg6);
				Line element16 = new Line
				{
					X1 = cXDim,
					Y1 = num34,
					X2 = cXDim,
					Y2 = num35,
					Stroke = new SolidColorBrush(Color.FromArgb(200, 160, 175, 195)),
					StrokeThickness = 1.0
				};
				canvas_0.Children.Add(element16);
				Line element17 = new Line
				{
					X1 = cXObj,
					Y1 = num34,
					X2 = cXDim - 4.0,
					Y2 = num34,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				Line element18 = new Line
				{
					X1 = cXObj,
					Y1 = num35,
					X2 = cXDim - 4.0,
					Y2 = num35,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				canvas_0.Children.Add(element17);
				canvas_0.Children.Add(element18);
				double num36 = 3.5;
				Line element19 = new Line
				{
					X1 = cXDim - num36,
					Y1 = num34 + num36,
					X2 = cXDim + num36,
					Y2 = num34 - num36,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				Line element20 = new Line
				{
					X1 = cXDim - num36,
					Y1 = num35 + num36,
					X2 = cXDim + num36,
					Y2 = num35 - num36,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				canvas_0.Children.Add(element19);
				canvas_0.Children.Add(element20);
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
				double num37 = (num34 + num35) / 2.0;
				desiredSize2 = textBlock2.DesiredSize;
				Canvas.SetTop(textBlock2, num37 - desiredSize2.Height / 2.0);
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
				double num34 = UPpbR6VWMAB(arg7);
				double num35 = UPpbR6VWMAB(arg6);
				Line element16 = new Line
				{
					X1 = cXDim,
					Y1 = num34,
					X2 = cXDim,
					Y2 = num35,
					Stroke = new SolidColorBrush(Color.FromArgb(200, 160, 175, 195)),
					StrokeThickness = 1.0
				};
				canvas_0.Children.Add(element16);
				Line element17 = new Line
				{
					X1 = cXObj,
					Y1 = num34,
					X2 = cXDim + 4.0,
					Y2 = num34,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				Line element18 = new Line
				{
					X1 = cXObj,
					Y1 = num35,
					X2 = cXDim + 4.0,
					Y2 = num35,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				canvas_0.Children.Add(element17);
				canvas_0.Children.Add(element18);
				double num36 = 3.5;
				Line element19 = new Line
				{
					X1 = cXDim - num36,
					Y1 = num34 + num36,
					X2 = cXDim + num36,
					Y2 = num34 - num36,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				Line element20 = new Line
				{
					X1 = cXDim - num36,
					Y1 = num35 + num36,
					X2 = cXDim + num36,
					Y2 = num35 - num36,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				canvas_0.Children.Add(element19);
				canvas_0.Children.Add(element20);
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
				double num37 = (num34 + num35) / 2.0;
				Size desiredSize2 = textBlock2.DesiredSize;
				Canvas.SetTop(textBlock2, num37 - desiredSize2.Height / 2.0);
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
				double num34 = eQwbRQ3uUgq(arg6);
				double num35 = eQwbRQ3uUgq(arg7);
				Line element16 = new Line
				{
					X1 = num34,
					Y1 = cYDim,
					X2 = num35,
					Y2 = cYDim,
					Stroke = new SolidColorBrush(Color.FromArgb(200, 160, 175, 195)),
					StrokeThickness = 1.0
				};
				canvas_0.Children.Add(element16);
				double num36 = ((cYDim >= cYObj) ? 4 : (-4));
				Line element17 = new Line
				{
					X1 = num34,
					Y1 = cYObj,
					X2 = num34,
					Y2 = cYDim + num36,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				Line element18 = new Line
				{
					X1 = num35,
					Y1 = cYObj,
					X2 = num35,
					Y2 = cYDim + num36,
					Stroke = new SolidColorBrush(Color.FromArgb(130, 140, 155, 175)),
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
				};
				canvas_0.Children.Add(element17);
				canvas_0.Children.Add(element18);
				double num37 = 3.5;
				Line element19 = new Line
				{
					X1 = num34 - num37,
					Y1 = cYDim + num37,
					X2 = num34 + num37,
					Y2 = cYDim - num37,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				Line element20 = new Line
				{
					X1 = num35 - num37,
					Y1 = cYDim + num37,
					X2 = num35 + num37,
					Y2 = cYDim - num37,
					Stroke = new SolidColorBrush(Color.FromArgb(240, 220, 230, 245)),
					StrokeThickness = 1.4
				};
				canvas_0.Children.Add(element19);
				canvas_0.Children.Add(element20);
				TextBlock textBlock2 = new TextBlock
				{
					Text = label,
					Foreground = new SolidColorBrush(Color.FromArgb(240, 230, 240, 250)),
					FontSize = 9.0,
					FontFamily = new FontFamily("Consolas, Segoe UI"),
					FontWeight = FontWeights.SemiBold
				};
				textBlock2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				double num38 = (num34 + num35) / 2.0;
				Size desiredSize2 = textBlock2.DesiredSize;
				Canvas.SetLeft(textBlock2, num38 - desiredSize2.Width / 2.0);
				desiredSize2 = textBlock2.DesiredSize;
				Canvas.SetTop(textBlock2, cYDim - desiredSize2.Height - 3.0);
				canvas_0.Children.Add(textBlock2);
			}
		};
		double num25 = eQwbRQ3uUgq(0.0 - plateThicknessMm) - 20.0;
		List<double> list2 = new List<double> { num9 };
		if (list != null && list.Count > 0)
		{
			foreach (BeamSpliceBoltRowResult item2 in list)
			{
				list2.Add(item2.YModel);
			}
		}
		list2.Add(num8);
		list2 = (from y in list2.Distinct()
			orderby y descending
			select y).ToList();
		for (int num26 = 0; num26 < list2.Count - 1; num26++)
		{
			double num27 = list2[num26];
			double num28 = list2[num26 + 1];
			double num29 = Math.Round(num27 - num28, 0);
			if (num29 >= 2.0)
			{
				action2(num25, num27, num28, eQwbRQ3uUgq(0.0 - plateThicknessMm), $"{num29:0}");
			}
		}
		double arg3 = num25 - 34.0;
		action2(arg3, num9, num8, eQwbRQ3uUgq(0.0 - plateThicknessMm), $"Hmb={num11:0}");
		double arg4 = eQwbRQ3uUgq(num21 + num12) + 20.0;
		action3(arg4, hJXbRrKOSSi, 0.0, eQwbRQ3uUgq(num21 + num12), $"Hb={hJXbRrKOSSi:0}");
		double arg5 = UPpbR6VWMAB(num9) - 20.0;
		action4(arg5, 0.0 - plateThicknessMm, plateThicknessMm, UPpbR6VWMAB(num9), $"2x{plateThicknessMm:0}={2.0 * plateThicknessMm:0}");
		double num30 = (eQwbRQ3uUgq(arg2) + eQwbRQ3uUgq(0.0 - plateThicknessMm)) / 2.0;
		double num31 = UPpbR6VWMAB(hJXbRrKOSSi / 2.0);
		Border border = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(190, 13, 17, 23)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(140, 56, 139, 253)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(6.0, 2.0, 6.0, 2.0),
			Child = new TextBlock
			{
				Text = $"DẦM TRÁI: {beamSplicePlateDesignInput_0.BeamName} ({hJXbRrKOSSi:0}x{beamFlangeWidthMm:0}x{beamWebThicknessMm:0}x{beamFlangeThicknessMm:0})",
				Foreground = new SolidColorBrush(Color.FromRgb(121, 192, byte.MaxValue)),
				FontSize = 10.0,
				FontWeight = FontWeights.Bold,
				FontFamily = new FontFamily("Consolas, Segoe UI")
			}
		};
		border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = border.DesiredSize;
		Canvas.SetLeft(border, num30 - desiredSize.Width / 2.0);
		desiredSize = border.DesiredSize;
		Canvas.SetTop(border, num31 - desiredSize.Height / 2.0);
		canvas_0.Children.Add(border);
		double num32 = (eQwbRQ3uUgq(num21) + eQwbRQ3uUgq(num21 + num12)) / 2.0;
		Border border2 = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(190, 13, 17, 23)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(140, 56, 139, 253)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(6.0, 2.0, 6.0, 2.0),
			Child = new TextBlock
			{
				Text = $"DẦM PHẢI: {beamSplicePlateDesignInput_0.BeamName} ({hJXbRrKOSSi:0}x{beamFlangeWidthMm:0}x{beamWebThicknessMm:0}x{beamFlangeThicknessMm:0})",
				Foreground = new SolidColorBrush(Color.FromRgb(121, 192, byte.MaxValue)),
				FontSize = 10.0,
				FontWeight = FontWeights.Bold,
				FontFamily = new FontFamily("Consolas, Segoe UI")
			}
		};
		border2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		desiredSize = border2.DesiredSize;
		Canvas.SetLeft(border2, num32 - desiredSize.Width / 2.0);
		desiredSize = border2.DesiredSize;
		Canvas.SetTop(border2, num31 - desiredSize.Height / 2.0);
		canvas_0.Children.Add(border2);
		TextBlock textBlock = new TextBlock
		{
			Text = $"2x BẢN BÍCH: {plateWidthMm:0}x{num11:0}x{plateThicknessMm:0} mm (Thép {beamSplicePlateDesignInput_0.SteelGrade})",
			Foreground = new SolidColorBrush(color_0),
			FontSize = 10.0,
			FontWeight = FontWeights.Bold,
			FontFamily = new FontFamily("Consolas, Segoe UI")
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double num33 = eQwbRQ3uUgq(0.0);
		desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, num33 - desiredSize.Width / 2.0);
		Canvas.SetTop(textBlock, UPpbR6VWMAB(num8) + 16.0);
		canvas_0.Children.Add(textBlock);
	}

	internal static bool iO9Q7n6MVuUXXifsZqji()
	{
		return WlSlel6lzLQwFv8OVAta == null;
	}
}

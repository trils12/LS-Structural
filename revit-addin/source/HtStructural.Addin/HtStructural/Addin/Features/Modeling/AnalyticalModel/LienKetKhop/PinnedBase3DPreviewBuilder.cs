using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public static class PinnedBase3DPreviewBuilder
{
	internal static object UPLrEb6ceIsLR8jQrGts;

	public static Model3DGroup eX0xuP5xVvc(PinnedBaseDesignInput pinnedBaseDesignInput_0, PinnedBaseDesignResult pinnedBaseDesignResult_0, Color color_0, Color color_1, Color color_2)
	{
		if (!(pinnedBaseDesignInput_0.PlateLengthMm > 0.0) || pinnedBaseDesignInput_0.PlateWidthMm <= 0.0 || pinnedBaseDesignInput_0.HeightMm <= 0.0 || pinnedBaseDesignInput_0.BoltCountTotal > 400 || pinnedBaseDesignInput_0.WebStiffenerCount > 20 || pinnedBaseDesignInput_0.FlangeStiffenerCount > 20)
		{
			throw new ArgumentException("Hình học chưa hợp lệ.");
		}
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(Color.FromRgb(130, 130, 130)));
		model3DGroup.Children.Add(new DirectionalLight(Colors.White, new Vector3D(-1.0, -2.0, -3.0)));
		double plateThicknessMm = pinnedBaseDesignInput_0.PlateThicknessMm;
		double num = pinnedBaseDesignInput_0.HeightMm * 1.5;
		Box(model3DGroup, 0.0, 0.0, plateThicknessMm / 2.0, pinnedBaseDesignInput_0.PlateWidthMm, pinnedBaseDesignInput_0.PlateLengthMm, plateThicknessMm, color_0);
		Box(model3DGroup, 0.0, 0.0, plateThicknessMm + num / 2.0, pinnedBaseDesignInput_0.WebThicknessMm, pinnedBaseDesignInput_0.HeightMm - 2.0 * pinnedBaseDesignInput_0.FlangeThicknessMm, num, color_0);
		int[] array = new int[2] { -1, 1 };
		foreach (int num2 in array)
		{
			Box(model3DGroup, 0.0, (double)num2 * (pinnedBaseDesignInput_0.HeightMm - pinnedBaseDesignInput_0.FlangeThicknessMm) / 2.0, plateThicknessMm + num / 2.0, pinnedBaseDesignInput_0.FlangeWidthMm, pinnedBaseDesignInput_0.FlangeThicknessMm, num, color_0);
		}
		foreach (double item in pinnedBaseDesignInput_0.GetWebStiffenerPositionsY())
		{
			array = new int[2] { -1, 1 };
			foreach (int num3 in array)
			{
				Box(model3DGroup, (double)num3 * (pinnedBaseDesignInput_0.WebThicknessMm + pinnedBaseDesignInput_0.WebStiffenerWidthMm) / 2.0, item, plateThicknessMm + pinnedBaseDesignInput_0.WebStiffenerHeightMm / 2.0, pinnedBaseDesignInput_0.WebStiffenerWidthMm, pinnedBaseDesignInput_0.WebStiffenerThicknessMm, pinnedBaseDesignInput_0.WebStiffenerHeightMm, color_0);
			}
		}
		foreach (double item2 in pinnedBaseDesignInput_0.GetFlangeStiffenerPositionsX())
		{
			array = new int[2] { -1, 1 };
			foreach (int num4 in array)
			{
				Box(model3DGroup, item2, (double)num4 * (pinnedBaseDesignInput_0.HeightMm + pinnedBaseDesignInput_0.FlangeStiffenerWidthMm) / 2.0, plateThicknessMm + pinnedBaseDesignInput_0.FlangeStiffenerHeightMm / 2.0, pinnedBaseDesignInput_0.FlangeStiffenerThicknessMm, pinnedBaseDesignInput_0.FlangeStiffenerWidthMm, pinnedBaseDesignInput_0.FlangeStiffenerHeightMm, color_0);
			}
		}
		foreach (Tuple<double, double> boltCoordinate in pinnedBaseDesignInput_0.GetBoltCoordinates())
		{
			VdJxuRo54vW(model3DGroup, boltCoordinate.Item1, boltCoordinate.Item2, 0.0 - pinnedBaseDesignInput_0.EmbedmentDepthMm, plateThicknessMm + pinnedBaseDesignInput_0.BoltDiameterMm * 2.0, pinnedBaseDesignInput_0.BoltDiameterMm / 2.0, color_1, 20);
			VdJxuRo54vW(model3DGroup, boltCoordinate.Item1, boltCoordinate.Item2, plateThicknessMm + (pinnedBaseDesignInput_0.HasWasherPlate ? pinnedBaseDesignInput_0.WasherPlateThicknessMm : 0.0), plateThicknessMm + pinnedBaseDesignInput_0.BoltDiameterMm, pinnedBaseDesignInput_0.BoltDiameterMm, color_1, 6);
			if (pinnedBaseDesignInput_0.HasWasherPlate)
			{
				Box(model3DGroup, boltCoordinate.Item1, boltCoordinate.Item2, plateThicknessMm + pinnedBaseDesignInput_0.WasherPlateThicknessMm / 2.0, pinnedBaseDesignInput_0.BoltDiameterMm * 2.5, pinnedBaseDesignInput_0.BoltDiameterMm * 2.5, pinnedBaseDesignInput_0.WasherPlateThicknessMm, color_1);
			}
		}
		if (pinnedBaseDesignInput_0.HasShearKey)
		{
			if (pinnedBaseDesignInput_0.ShearKeyDirection != PinnedBaseShearKeyDirection.ResistY)
			{
				Box(model3DGroup, 0.0, 0.0, (0.0 - pinnedBaseDesignInput_0.ShearKeyDepthMm) / 2.0, pinnedBaseDesignInput_0.ShearKeyThicknessMm, pinnedBaseDesignInput_0.ShearKeyWidthMm, pinnedBaseDesignInput_0.ShearKeyDepthMm, color_0);
			}
			if (pinnedBaseDesignInput_0.ShearKeyDirection != PinnedBaseShearKeyDirection.ResistX)
			{
				Box(model3DGroup, 0.0, 0.0, (0.0 - pinnedBaseDesignInput_0.ShearKeyDepthMm) / 2.0, pinnedBaseDesignInput_0.ShearKeyWidthMm, pinnedBaseDesignInput_0.ShearKeyThicknessMm, pinnedBaseDesignInput_0.ShearKeyDepthMm, color_0);
			}
		}
		if (pinnedBaseDesignResult_0 != null)
		{
			foreach (PinnedBasePlatePanelResult panel in pinnedBaseDesignResult_0.Panels)
			{
				if (panel.IsGoverning)
				{
					Box(model3DGroup, (panel.XMin + panel.XMax) / 2.0, (panel.YMin + panel.YMax) / 2.0, plateThicknessMm + 0.8, panel.XMax - panel.XMin, panel.YMax - panel.YMin, 1.0, color_1);
				}
			}
		}
		color_2.A = 40;
		Box(model3DGroup, 0.0, 0.0, (0.0 - pinnedBaseDesignInput_0.GroutThicknessMm) / 2.0, pinnedBaseDesignInput_0.PlateWidthMm + 30.0, pinnedBaseDesignInput_0.PlateLengthMm + 30.0, pinnedBaseDesignInput_0.GroutThicknessMm, color_2);
		Box(model3DGroup, 0.0, 0.0, 0.0 - pinnedBaseDesignInput_0.GroutThicknessMm - 10.0, Math.Max(pinnedBaseDesignInput_0.FoundationWidthMm, pinnedBaseDesignInput_0.PlateWidthMm + 150.0), Math.Max(pinnedBaseDesignInput_0.FoundationLengthMm, pinnedBaseDesignInput_0.PlateLengthMm + 150.0), 20.0, color_2);
		((Freezable)model3DGroup).Freeze();
		return model3DGroup;
	}

	private static void Box(Model3DGroup g, double x, double y, double z, double b, double l, double h, Color color)
	{
		if (!(b > 0.0) || l <= 0.0 || h <= 0.0)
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
		eghxuJGk6fh(g, meshGeometry3D, color);
	}

	private static void VdJxuRo54vW(Model3DGroup model3DGroup_0, double double_0, double double_1, double double_2, double double_3, double double_4, Color color_0, int int_0)
	{
		if (!(double_4 > 0.0))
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
		eghxuJGk6fh(model3DGroup_0, meshGeometry3D, color_0);
	}

	private static void eghxuJGk6fh(Model3DGroup model3DGroup_0, Geometry3D geometry3D_0, Color color_0)
	{
		DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(color_0));
		model3DGroup_0.Children.Add(new GeometryModel3D(geometry3D_0, diffuseMaterial)
		{
			BackMaterial = diffuseMaterial
		});
	}

	public static void eAhxuD4lcKI(Canvas canvas_0, PerspectiveCamera perspectiveCamera_0, PinnedBaseDesignInput pinnedBaseDesignInput_0, Color color_0, double double_0, double double_1)
	{
		if (!(double_0 > 0.0) || !(double_1 > 0.0))
		{
			return;
		}
		double num = pinnedBaseDesignInput_0.PlateWidthMm / 2.0;
		double num2 = pinnedBaseDesignInput_0.PlateLengthMm / 2.0;
		double plateThicknessMm = pinnedBaseDesignInput_0.PlateThicknessMm;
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
				Canvas.SetLeft(element, (x + value.X) / 2.0 + 3.0);
				value = val.Value;
				double y = value.Y;
				value = val2.Value;
				Canvas.SetTop(element, (y + value.Y) / 2.0 - 16.0);
				canvas_0.Children.Add(element);
			}
		};
		action(new Point3D(0.0 - num, 0.0 - num2 - 35.0, plateThicknessMm), new Point3D(num, 0.0 - num2 - 35.0, plateThicknessMm), $"Bp {pinnedBaseDesignInput_0.PlateWidthMm:0.#}");
		action(new Point3D(num + 35.0, 0.0 - num2, plateThicknessMm), new Point3D(num + 35.0, num2, plateThicknessMm), $"Lp {pinnedBaseDesignInput_0.PlateLengthMm:0.#}");
		action(new Point3D(0.0 - num - 20.0, 0.0 - num2, 0.0), new Point3D(0.0 - num - 20.0, 0.0 - num2, plateThicknessMm), $"tp {plateThicknessMm:0.#}");
		action(new Point3D(num, num2, 0.0), new Point3D(num, num2, 0.0 - pinnedBaseDesignInput_0.EmbedmentDepthMm), $"Neo {pinnedBaseDesignInput_0.EmbedmentDepthMm:0.#}");
		action(new Point3D(0.0 - num, num2, 0.0), new Point3D(0.0 - num, num2, 0.0 - pinnedBaseDesignInput_0.GroutThicknessMm), $"Vữa {pinnedBaseDesignInput_0.GroutThicknessMm:0.#}");
		action(new Point3D((0.0 - pinnedBaseDesignInput_0.BoltSpacingXMm) / 2.0, 0.0, plateThicknessMm + 50.0), new Point3D(pinnedBaseDesignInput_0.BoltSpacingXMm / 2.0, 0.0, plateThicknessMm + 50.0), $"sx {pinnedBaseDesignInput_0.BoltSpacingXMm:0.#}; d {pinnedBaseDesignInput_0.BoltDiameterMm:0.#}");
		if (pinnedBaseDesignInput_0.HasShearKey)
		{
			action(new Point3D(0.0, 0.0, 0.0), new Point3D(0.0, 0.0, 0.0 - pinnedBaseDesignInput_0.ShearKeyDepthMm), $"Then {pinnedBaseDesignInput_0.ShearKeyDepthMm:0.#}");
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

	public static List<Tuple<double, double>> M6UxubTJi6Y(PinnedBaseDesignInput pinnedBaseDesignInput_0)
	{
		List<Tuple<double, double>> list = new List<Tuple<double, double>>();
		if (pinnedBaseDesignInput_0 != null)
		{
			int num = Math.Max(1, pinnedBaseDesignInput_0.BoltCountX);
			int num2 = Math.Max(1, pinnedBaseDesignInput_0.BoltCountY);
			double boltSpacingXMm = pinnedBaseDesignInput_0.BoltSpacingXMm;
			double boltSpacingYMm = pinnedBaseDesignInput_0.BoltSpacingYMm;
			List<double> list2 = new List<double>();
			if (num != 1)
			{
				double num3 = (double)(-(num - 1)) * boltSpacingXMm / 2.0;
				for (int i = 0; i < num; i++)
				{
					list2.Add(num3 + (double)i * boltSpacingXMm);
				}
			}
			else
			{
				list2.Add(0.0);
			}
			List<double> list3 = new List<double>();
			if (num2 != 1)
			{
				double num4 = (double)(-(num2 - 1)) * boltSpacingYMm / 2.0;
				for (int j = 0; j < num2; j++)
				{
					list3.Add(num4 + (double)j * boltSpacingYMm);
				}
			}
			else
			{
				list3.Add(0.0);
			}
			{
				foreach (double item in list2)
				{
					foreach (double item2 in list3)
					{
						list.Add(Tuple.Create(item, item2));
					}
				}
				return list;
			}
		}
		return list;
	}

	public static void Ftyxuvg5Duj(Canvas canvas_0, PinnedBaseDesignInput pinnedBaseDesignInput_0, PinnedBaseDesignResult pinnedBaseDesignResult_0, Color color_0, Color color_1)
	{
		if (canvas_0 == null)
		{
			return;
		}
		canvas_0.Children.Clear();
		if (pinnedBaseDesignInput_0 == null || pinnedBaseDesignResult_0 == null || pinnedBaseDesignInput_0.PlateWidthMm <= 0.0 || pinnedBaseDesignInput_0.PlateLengthMm <= 0.0)
		{
			return;
		}
		double num = canvas_0.ActualWidth;
		double num2 = canvas_0.ActualHeight;
		if (!(num >= 80.0))
		{
			num = 500.0;
		}
		if (num2 < 80.0)
		{
			num2 = 450.0;
		}
		double plateWidthMm = pinnedBaseDesignInput_0.PlateWidthMm;
		double plateLengthMm = pinnedBaseDesignInput_0.PlateLengthMm;
		double mukbvkNbyJm = Math.Max(0.01, Math.Min((num - 100.0) / plateWidthMm, (num2 - 100.0) / plateLengthMm));
		double mrbbvohL4vb = num / 2.0;
		double NWEbvAGXCne = num2 / 2.0;
		Func<double, double> hmCbvFcs2PK = (double x) => mrbbvohL4vb + x * mukbvkNbyJm;
		Func<double, double> NuxbvYSY7CY = (double y) => NWEbvAGXCne - y * mukbvkNbyJm;
		double length = hmCbvFcs2PK((0.0 - plateWidthMm) / 2.0);
		double length2 = NuxbvYSY7CY(plateLengthMm / 2.0);
		double width = plateWidthMm * mukbvkNbyJm;
		double height = plateLengthMm * mukbvkNbyJm;
		Rectangle element = new Rectangle
		{
			Width = width,
			Height = height,
			Fill = new SolidColorBrush(Color.FromArgb(30, 33, 38, 45)),
			Stroke = new SolidColorBrush(Color.FromRgb(110, 118, 129)),
			StrokeThickness = 1.5,
			StrokeDashArray = new DoubleCollection { 4.0, 2.0 }
		};
		Canvas.SetLeft(element, length);
		Canvas.SetTop(element, length2);
		canvas_0.Children.Add(element);
		Action<double, double, double, double, Color, bool, string> action = (double xMin, double xMax, double yMin, double yMax, Color color2, bool isGov, string tip) =>
		{
			double num10 = Math.Max(0.0, (xMax - xMin) * mukbvkNbyJm);
			double num11 = Math.Max(0.0, (yMax - yMin) * mukbvkNbyJm);
			if (num10 > 0.0 && num11 > 0.0)
			{
				Rectangle element8 = new Rectangle
				{
					Width = num10,
					Height = num11,
					Fill = new SolidColorBrush(Color.FromArgb((byte)((!isGov) ? 40 : 75), color2.R, color2.G, color2.B)),
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = ((!isGov) ? 1.2 : 2.2),
					StrokeDashArray = (isGov ? null : new DoubleCollection { 4.0, 2.0 }),
					ToolTip = tip
				};
				Canvas.SetLeft(element8, hmCbvFcs2PK(xMin));
				Canvas.SetTop(element8, NuxbvYSY7CY(yMax));
				canvas_0.Children.Add(element8);
			}
		};
		foreach (PinnedBasePlatePanelResult panel in pinnedBaseDesignResult_0.Panels)
		{
			Color arg;
			if (panel.IsGoverning)
			{
				arg = Color.FromRgb(byte.MaxValue, 202, 40);
			}
			else if (panel.ShortCode.StartsWith("A"))
			{
				arg = Color.FromRgb(56, 139, 253);
			}
			else if (panel.ShortCode.StartsWith("B"))
			{
				arg = Color.FromRgb(46, 160, 67);
			}
			else
			{
				arg = (panel.ShortCode.StartsWith("C") ? Color.FromRgb(163, 113, 247) : Color.FromRgb(240, 136, 62));
			}
			string arg2 = $"{panel.ShortCode}: {panel.TypeName}\n{panel.FormulaText}\nM = {panel.MomentNmmPerMm:F1} N·mm/mm\ntp,req = {panel.RequiredThicknessMm:F2} mm{((!panel.IsGoverning) ? "" : "\n★ Ô NGUY HIỂM KHỐNG CHẾ")}";
			action(panel.XMin, panel.XMax, panel.YMin, panel.YMax, arg, panel.IsGoverning, arg2);
			if (panel.ShortCode.StartsWith("B"))
			{
				action(0.0 - panel.XMax, 0.0 - panel.XMin, panel.YMin, panel.YMax, arg, arg6: false, arg2);
			}
			else if (panel.ShortCode.StartsWith("C"))
			{
				action(panel.XMin, panel.XMax, 0.0 - panel.YMax, 0.0 - panel.YMin, arg, arg6: false, arg2);
				if (panel.XMin > 0.0)
				{
					action(0.0 - panel.XMax, 0.0 - panel.XMin, panel.YMin, panel.YMax, arg, arg6: false, arg2);
					action(0.0 - panel.XMax, 0.0 - panel.XMin, 0.0 - panel.YMax, 0.0 - panel.YMin, arg, arg6: false, arg2);
				}
			}
			else if (!panel.ShortCode.StartsWith("A"))
			{
				if (panel.ShortCode.StartsWith("D"))
				{
					action(0.0 - panel.XMax, 0.0 - panel.XMin, panel.YMin, panel.YMax, arg, arg6: false, arg2);
					action(0.0 - panel.XMax, 0.0 - panel.XMin, 0.0 - panel.YMax, 0.0 - panel.YMin, arg, arg6: false, arg2);
					action(panel.XMin, panel.XMax, 0.0 - panel.YMax, 0.0 - panel.YMin, arg, arg6: false, arg2);
				}
			}
			else
			{
				action(0.0 - panel.XMax, 0.0 - panel.XMin, panel.YMin, panel.YMax, arg, arg6: false, arg2);
			}
		}
		double heightMm = pinnedBaseDesignInput_0.HeightMm;
		double flangeWidthMm = pinnedBaseDesignInput_0.FlangeWidthMm;
		double flangeThicknessMm = pinnedBaseDesignInput_0.FlangeThicknessMm;
		double webThicknessMm = pinnedBaseDesignInput_0.WebThicknessMm;
		SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(160, 56, 139, 253));
		SolidColorBrush stroke = new SolidColorBrush(Color.FromRgb(88, 166, byte.MaxValue));
		Rectangle element2 = new Rectangle
		{
			Width = flangeWidthMm * mukbvkNbyJm,
			Height = Math.Max(1.0, flangeThicknessMm * mukbvkNbyJm),
			Fill = fill,
			Stroke = stroke,
			StrokeThickness = 1.0
		};
		Canvas.SetLeft(element2, hmCbvFcs2PK((0.0 - flangeWidthMm) / 2.0));
		Canvas.SetTop(element2, NuxbvYSY7CY(heightMm / 2.0));
		canvas_0.Children.Add(element2);
		Rectangle element3 = new Rectangle
		{
			Width = flangeWidthMm * mukbvkNbyJm,
			Height = Math.Max(1.0, flangeThicknessMm * mukbvkNbyJm),
			Fill = fill,
			Stroke = stroke,
			StrokeThickness = 1.0
		};
		Canvas.SetLeft(element3, hmCbvFcs2PK((0.0 - flangeWidthMm) / 2.0));
		Canvas.SetTop(element3, NuxbvYSY7CY((0.0 - heightMm) / 2.0 + flangeThicknessMm));
		canvas_0.Children.Add(element3);
		double height2 = Math.Max(1.0, (heightMm - 2.0 * flangeThicknessMm) * mukbvkNbyJm);
		Rectangle element4 = new Rectangle
		{
			Width = Math.Max(1.0, webThicknessMm * mukbvkNbyJm),
			Height = height2,
			Fill = fill,
			Stroke = stroke,
			StrokeThickness = 1.0
		};
		Canvas.SetLeft(element4, hmCbvFcs2PK((0.0 - webThicknessMm) / 2.0));
		Canvas.SetTop(element4, NuxbvYSY7CY(heightMm / 2.0 - flangeThicknessMm));
		canvas_0.Children.Add(element4);
		if (pinnedBaseDesignInput_0.HasWebStiffener && pinnedBaseDesignInput_0.WebStiffenerThicknessMm > 0.0)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(227, 179, 65));
			double webStiffenerWidthMm = pinnedBaseDesignInput_0.WebStiffenerWidthMm;
			double webStiffenerThicknessMm = pinnedBaseDesignInput_0.WebStiffenerThicknessMm;
			Rectangle element5 = new Rectangle
			{
				Width = Math.Max(1.0, webStiffenerWidthMm * mukbvkNbyJm),
				Height = Math.Max(1.0, webStiffenerThicknessMm * mukbvkNbyJm),
				Fill = solidColorBrush,
				Stroke = solidColorBrush,
				StrokeThickness = 1.0
			};
			Canvas.SetLeft(element5, hmCbvFcs2PK(webThicknessMm / 2.0));
			Canvas.SetTop(element5, NuxbvYSY7CY(webStiffenerThicknessMm / 2.0));
			canvas_0.Children.Add(element5);
			Rectangle element6 = new Rectangle
			{
				Width = Math.Max(1.0, webStiffenerWidthMm * mukbvkNbyJm),
				Height = Math.Max(1.0, webStiffenerThicknessMm * mukbvkNbyJm),
				Fill = solidColorBrush,
				Stroke = solidColorBrush,
				StrokeThickness = 1.0
			};
			Canvas.SetLeft(element6, hmCbvFcs2PK((0.0 - webThicknessMm) / 2.0 - webStiffenerWidthMm));
			Canvas.SetTop(element6, NuxbvYSY7CY(webStiffenerThicknessMm / 2.0));
			canvas_0.Children.Add(element6);
		}
		List<Tuple<double, double>> list = M6UxubTJi6Y(pinnedBaseDesignInput_0);
		SolidColorBrush fill2 = new SolidColorBrush(Color.FromRgb(240, 136, 62));
		foreach (Tuple<double, double> item in list)
		{
			double num3 = Math.Max(4.0, pinnedBaseDesignInput_0.BoltDiameterMm / 2.0 * mukbvkNbyJm);
			Ellipse element7 = new Ellipse
			{
				Width = num3 * 2.0,
				Height = num3 * 2.0,
				Fill = fill2,
				Stroke = Brushes.White,
				StrokeThickness = 1.0
			};
			Canvas.SetLeft(element7, hmCbvFcs2PK(item.Item1) - num3);
			Canvas.SetTop(element7, NuxbvYSY7CY(item.Item2) - num3);
			canvas_0.Children.Add(element7);
		}
		foreach (PinnedBasePlatePanelResult panel2 in pinnedBaseDesignResult_0.Panels)
		{
			double num4 = Math.Max(0.0, (panel2.XMax - panel2.XMin) * mukbvkNbyJm);
			double num5 = Math.Max(0.0, (panel2.YMax - panel2.YMin) * mukbvkNbyJm);
			if (!(num4 < 24.0) && !(num5 < 20.0))
			{
				double num6 = hmCbvFcs2PK(panel2.XMin);
				double num7 = NuxbvYSY7CY(panel2.YMax);
				Color color;
				if (panel2.IsGoverning)
				{
					color = Color.FromRgb(byte.MaxValue, 202, 40);
				}
				else if (panel2.ShortCode.StartsWith("A"))
				{
					color = Color.FromRgb(56, 139, 253);
				}
				else if (panel2.ShortCode.StartsWith("B"))
				{
					color = Color.FromRgb(46, 160, 67);
				}
				else
				{
					color = ((!panel2.ShortCode.StartsWith("C")) ? Color.FromRgb(240, 136, 62) : Color.FromRgb(163, 113, 247));
				}
				Border border = new Border
				{
					Background = new SolidColorBrush(panel2.IsGoverning ? Color.FromRgb(byte.MaxValue, 202, 40) : Color.FromArgb(220, 22, 27, 34)),
					BorderBrush = new SolidColorBrush(panel2.IsGoverning ? Colors.White : Color.FromArgb(140, color.R, color.G, color.B)),
					BorderThickness = new Thickness(1.0),
					CornerRadius = new CornerRadius(3.0),
					Padding = new Thickness(3.0, 1.0, 3.0, 1.0),
					ToolTip = $"{panel2.ShortCode}: {panel2.TypeName}\nM = {panel2.MomentNmmPerMm:F1} N·mm/mm\ntp,req = {panel2.RequiredThicknessMm:F2} mm"
				};
				StackPanel stackPanel = new StackPanel
				{
					Orientation = Orientation.Vertical
				};
				stackPanel.Children.Add(new TextBlock
				{
					Text = ((!panel2.IsGoverning) ? "" : "★ ") + panel2.ShortCode,
					FontWeight = FontWeights.Bold,
					FontSize = 9.5,
					Foreground = ((!panel2.IsGoverning) ? Brushes.White : Brushes.Black),
					HorizontalAlignment = HorizontalAlignment.Center
				});
				stackPanel.Children.Add(new TextBlock
				{
					Text = $"M={panel2.MomentNmmPerMm:0}",
					FontSize = 8.0,
					Foreground = ((!panel2.IsGoverning) ? new SolidColorBrush(Color.FromRgb(201, 209, 217)) : Brushes.Black),
					HorizontalAlignment = HorizontalAlignment.Center
				});
				stackPanel.Children.Add(new TextBlock
				{
					Text = $"t={panel2.RequiredThicknessMm:F1}",
					FontSize = 8.0,
					FontWeight = FontWeights.Bold,
					Foreground = (panel2.IsGoverning ? Brushes.Black : new SolidColorBrush(Color.FromRgb(88, 166, byte.MaxValue))),
					HorizontalAlignment = HorizontalAlignment.Center
				});
				border.Child = stackPanel;
				double num8 = 48.0;
				double num9 = 38.0;
				double val = num6 + (num4 - num8) / 2.0;
				double val2 = num7 + (num5 - num9) / 2.0;
				Canvas.SetLeft(border, Math.Max(num6, val));
				Canvas.SetTop(border, Math.Max(num7, val2));
				canvas_0.Children.Add(border);
			}
		}
		Border border2 = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(200, 22, 27, 34)),
			BorderBrush = new SolidColorBrush(Color.FromRgb(48, 54, 61)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(4.0),
			Padding = new Thickness(8.0, 4.0, 8.0, 4.0)
		};
		StackPanel hCZbvp6fRTd = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		Action<string, Color> action2 = (string lbl, Color clr) =>
		{
			StackPanel stackPanel2 = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Margin = new Thickness(0.0, 0.0, 10.0, 0.0)
			};
			stackPanel2.Children.Add(new Rectangle
			{
				Width = 10.0,
				Height = 10.0,
				Fill = new SolidColorBrush(clr),
				Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			});
			stackPanel2.Children.Add(new TextBlock
			{
				Text = lbl,
				FontSize = 10.0,
				Foreground = new SolidColorBrush(Color.FromRgb(139, 148, 158)),
				VerticalAlignment = VerticalAlignment.Center
			});
			hCZbvp6fRTd.Children.Add(stackPanel2);
		};
		action2("A: Kê 3 cạnh", Color.FromRgb(56, 139, 253));
		action2("B: Công-sôn mép cánh", Color.FromRgb(46, 160, 67));
		action2("C: Ngoài mặt cánh", Color.FromRgb(163, 113, 247));
		action2("D: Góc bản đế", Color.FromRgb(240, 136, 62));
		action2("★ Quyết định", Color.FromRgb(byte.MaxValue, 202, 40));
		border2.Child = hCZbvp6fRTd;
		Canvas.SetLeft(border2, 10.0);
		Canvas.SetBottom(border2, 6.0);
		canvas_0.Children.Add(border2);
	}

	internal static bool P6DQ9j6clBfnrt4ACMd1()
	{
		return UPLrEb6ceIsLR8jQrGts == null;
	}
}

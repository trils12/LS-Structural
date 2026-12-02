using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Estimation.Quantity;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarShapeImageRenderer
{
	internal static object P7UPj3QMfvU0HDsFOCUs;

	private static void ihueCuqJhMK(double double_0, double double_1, out double double_2, out double double_3, double double_4 = 280.0, double double_5 = 140.0, double double_6 = 35.0)
	{
		double num = double_4 - double_6 * 2.0;
		double num2 = double_5 - double_6 * 2.0;
		double_2 = num / Math.Max(double_0, 1.0);
		double_3 = num2 / Math.Max(double_1, 1.0);
		if (!(double_2 / Math.Max(double_3, 0.0001) >= 0.25))
		{
			double_2 = double_3 * 0.25;
		}
		if (double_3 / Math.Max(double_2, 0.0001) < 0.25)
		{
			double_3 = double_2 * 0.25;
		}
		double val = double_0 * double_2;
		double val2 = double_1 * double_3;
		double num3 = Math.Min(num / Math.Max(val, 1.0), num2 / Math.Max(val2, 1.0));
		double_2 *= num3;
		double_3 *= num3;
	}

	public static ImageSource p78eC1kFr5p(object object_1, bool bool_0 = false, double double_0 = 18.0)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_091b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_088e: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_070b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			IList<Curve> centerlineCurves = ((Rebar)object_1).GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return null;
			}
			List<double> list = new List<double>();
			string[] array = new string[12]
			{
				"A", "B", "C", "D", "E", "F", "G", "H", "J", "K",
				"O", "R"
			};
			foreach (string name in array)
			{
				Parameter parameter = ((Element)object_1).LookupParameter(name);
				if (parameter != null && parameter.HasValue)
				{
					double num = parameter.AsDouble() * 304.8;
					if (num > 1.0)
					{
						list.Add(num);
					}
				}
			}
			if (((Element)object_1).Document.GetElement(((Element)object_1).GetTypeId()) is RebarBarType rebarBarType)
			{
				ElementId hookTypeId = ((Rebar)object_1).GetHookTypeId(0);
				if (hookTypeId != ElementId.InvalidElementId)
				{
					try
					{
						double num2 = rebarBarType.GetHookLength(hookTypeId) * 304.8;
						if (num2 > 1.0)
						{
							list.Add(num2);
						}
					}
					catch
					{
					}
				}
				ElementId hookTypeId2 = ((Rebar)object_1).GetHookTypeId(1);
				if (hookTypeId2 != ElementId.InvalidElementId)
				{
					try
					{
						double num3 = rebarBarType.GetHookLength(hookTypeId2) * 304.8;
						if (num3 > 1.0)
						{
							list.Add(num3);
						}
					}
					catch
					{
					}
				}
			}
			array = new string[4] { "Hook 1 Length", "Hook 2 Length", "Hook_1_Length", "Hook_2_Length" };
			foreach (string name2 in array)
			{
				Parameter parameter2 = ((Element)object_1).LookupParameter(name2);
				if (parameter2 != null && parameter2.HasValue)
				{
					double num4 = parameter2.AsDouble() * 304.8;
					if (!(num4 <= 1.0))
					{
						list.Add(num4);
					}
				}
			}
			XYZ normal = ((Rebar)object_1).GetShapeDrivenAccessor().Normal;
			XYZ xYZ = ((normal.IsAlmostEqualTo(XYZ.BasisZ) || normal.IsAlmostEqualTo(-XYZ.BasisZ)) ? XYZ.BasisX : XYZ.BasisZ.CrossProduct(normal).Normalize());
			if (xYZ.IsAlmostEqualTo(XYZ.Zero))
			{
				xYZ = XYZ.BasisX;
			}
			XYZ source = normal.CrossProduct(xYZ).Normalize();
			DrawingGroup drawingGroup = new DrawingGroup();
			using (DrawingContext drawingContext = drawingGroup.Open())
			{
				double num5 = 280.0;
				double num6 = 150.0;
				drawingContext.DrawRectangle(Brushes.Transparent, null, new Rect(0.0, 0.0, num5, num6));
				string value = (bool_0 ? "#000000" : "#FFFFFF");
				Pen pen = new Pen(new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString((!bool_0) ? "#FF2741" : "#CC1122")), 2.5);
				pen.StartLineCap = PenLineCap.Round;
				pen.EndLineCap = PenLineCap.Round;
				pen.LineJoin = PenLineJoin.Round;
				List<Point> list2 = new List<Point>();
				List<Tuple<Point, Point, double>> list3 = new List<Tuple<Point, Point, double>>();
				for (int j = 0; j < centerlineCurves.Count; j++)
				{
					Curve curve = centerlineCurves[j];
					IList<XYZ> list4 = curve.Tessellate();
					for (int k = 0; k < list4.Count; k++)
					{
						XYZ xYZ2 = list4[k];
						list2.Add(new Point(xYZ2.DotProduct(xYZ), xYZ2.DotProduct(source) * -1.0));
					}
					if (!(curve is Line line))
					{
						continue;
					}
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					double oiBRY1sqgdx = line.Length * 304.8;
					double item = Math.Round(oiBRY1sqgdx);
					if (list.Count > 0)
					{
						double num7 = list.OrderBy((double d) =>
						{
							double num35 = d - oiBRY1sqgdx;
							return (num35 >= -5.0) ? num35 : (Math.Abs(num35) + 10000.0);
						}).ToList().First();
						double num8 = num7 - oiBRY1sqgdx;
						if (num8 <= 400.0 && num8 >= -5.0)
						{
							item = Math.Round(num7);
						}
					}
					list3.Add(Tuple.Create<Point, Point, double>(new Point(endPoint.DotProduct(xYZ), endPoint.DotProduct(source) * -1.0), new Point(endPoint2.DotProduct(xYZ), endPoint2.DotProduct(source) * -1.0), item));
				}
				if (list2.Count == 0)
				{
					return null;
				}
				if (list3.Count > 0)
				{
					double num9 = -1.0;
					Tuple<Point, Point, double> tuple = null;
					foreach (Tuple<Point, Point, double> item3 in list3)
					{
						if (item3.Item3 > num9)
						{
							num9 = item3.Item3;
							tuple = item3;
						}
					}
					if (tuple != null)
					{
						Point item2 = tuple.Item1;
						Vector val = tuple.Item2 - item2;
						if (val.Length > 0.001)
						{
							double num10 = Math.Atan2(val.Y, val.X);
							if (Math.Abs(num10) > 0.0001)
							{
								double num11 = 0.0 - num10;
								double TCRRYOobBEs = Math.Cos(num11);
								double X9FRYqxrJ0A = Math.Sin(num11);
								Func<Point, Point> func = (Point pt) =>
								{
									//IL_003a: Unknown result type (might be due to invalid IL or missing references)
									return new Point(pt.X * TCRRYOobBEs - pt.Y * X9FRYqxrJ0A, pt.X * X9FRYqxrJ0A + pt.Y * TCRRYOobBEs);
								};
								for (int num12 = 0; num12 < list2.Count; num12++)
								{
									list2[num12] = func(list2[num12]);
								}
								for (int num13 = 0; num13 < list3.Count; num13++)
								{
									Tuple<Point, Point, double> tuple2 = list3[num13];
									list3[num13] = Tuple.Create<Point, Point, double>(func(tuple2.Item1), func(tuple2.Item2), tuple2.Item3);
								}
							}
						}
					}
				}
				double num14 = list2.Min((Point p) => p.X);
				double num15 = list2.Max((Point p) => p.X);
				double num16 = list2.Min((Point p) => p.Y);
				double num17 = list2.Max((Point p) => p.Y);
				double double_1 = Math.Max(35.0, double_0 * 1.6 + 6.0);
				ihueCuqJhMK(num15 - num14, num17 - num16, out var double_2, out var double_3, num5, num6, double_1);
				double num18 = (num14 + num15) / 2.0;
				double num19 = (num16 + num17) / 2.0;
				PathGeometry pathGeometry = new PathGeometry();
				PathFigure pathFigure = null;
				int num20 = 0;
				for (int num21 = 0; num21 < centerlineCurves.Count; num21++)
				{
					IList<XYZ> list5 = centerlineCurves[num21].Tessellate();
					for (int num22 = 0; num22 < list5.Count; num22++)
					{
						Point val2 = list2[num20++];
						Point val3 = new Point(num5 / 2.0 + (val2.X - num18) * double_2, num6 / 2.0 + (val2.Y - num19) * double_3);
						if (num22 == 0 && num21 == 0)
						{
							pathFigure = new PathFigure
							{
								StartPoint = val3,
								IsClosed = false
							};
							pathGeometry.Figures.Add(pathFigure);
						}
						else if (num22 > 0 || (num21 > 0 && num22 == 0))
						{
							pathFigure.Segments.Add(new System.Windows.Media.LineSegment(val3, isStroked: true));
						}
					}
				}
				drawingContext.DrawGeometry(null, pen, pathGeometry);
				foreach (Tuple<Point, Point, double> item4 in list3)
				{
					if (item4.Item3 < 15.0)
					{
						continue;
					}
					double num23 = num5 / 2.0;
					Point val4 = item4.Item1;
					double num24 = num23 + (val4.X - num18) * double_2;
					double num25 = num6 / 2.0;
					val4 = item4.Item1;
					Point val5 = new Point(num24, num25 + (val4.Y - num19) * double_3);
					double num26 = num5 / 2.0;
					val4 = item4.Item2;
					double num27 = num26 + (val4.X - num18) * double_2;
					double num28 = num6 / 2.0;
					val4 = item4.Item2;
					Point val6 = new Point(num27, num28 + (val4.Y - num19) * double_3);
					Vector val7 = val6 - val5;
					if (val7.Length <= 0.0)
					{
						val7 = new Vector(1.0, 0.0);
					}
					else
					{
						val7.Normalize();
					}
					Point val8 = new Point(num5 / 2.0, num6 / 2.0);
					Point val9 = new Point((val5.X + val6.X) / 2.0, (val5.Y + val6.Y) / 2.0);
					Vector val10 = val9 - val8;
					Vector val11 = new Vector(0.0 - val7.Y, val7.X);
					if (!(Vector.Multiply(val11, val10) >= 0.0))
					{
						val11 = -val11;
					}
					double num29 = Math.Atan2(val7.Y, val7.X) * 180.0 / Math.PI;
					if (num29 <= 90.0)
					{
						if (num29 < -90.0)
						{
							num29 += 180.0;
						}
					}
					else
					{
						num29 -= 180.0;
					}
					double num30 = double_0 * 1.0;
					Point val12 = new Point(val9.X + val11.X * num30, val9.Y + val11.Y * num30);
					System.Windows.Media.FormattedText formattedText = new System.Windows.Media.FormattedText(item4.Item3.ToString(), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), double_0, new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(value)));
					double num31 = formattedText.Width;
					double num32 = formattedText.Height;
					if (num31 <= 0.0)
					{
						num31 = (double)item4.Item3.ToString().Length * (double_0 * 0.61);
					}
					if (!(num32 > 0.0))
					{
						num32 = double_0 * 1.22;
					}
					double num33 = num31 + 6.0;
					double num34 = num32 + 4.0;
					Brush brush = ((!bool_0) ? new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#2D2D44")) : Brushes.White);
					drawingContext.PushTransform(new TranslateTransform(val12.X, val12.Y));
					drawingContext.PushTransform(new RotateTransform(num29));
					drawingContext.DrawRectangle(brush, null, new Rect((0.0 - num33) / 2.0, (0.0 - num34) / 2.0, num33, num34));
					drawingContext.DrawText(formattedText, new Point((0.0 - num31) / 2.0, (0.0 - num32) / 2.0));
					drawingContext.Pop();
					drawingContext.Pop();
				}
			}
			return new DrawingImage(drawingGroup);
		}
		catch
		{
			return null;
		}
	}

	public static string L0neC7UgqRr(object object_1)
	{
		return "";
	}

	internal static bool F36JBIQMIQrHIGrrGi2Y()
	{
		return P7UPj3QMfvU0HDsFOCUs == null;
	}
}

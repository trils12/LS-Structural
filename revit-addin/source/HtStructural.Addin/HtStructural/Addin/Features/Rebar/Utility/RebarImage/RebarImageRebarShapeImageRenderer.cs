using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarImage;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarImageRebarShapeImageRenderer
{
	internal static object ITQlDSQe6Fv1NDurCCml;

	public static string OT2eVwVXDGj(string string_0)
	{
		using MD5 mD = MD5.Create();
		byte[] array = mD.ComputeHash(Encoding.UTF8.GetBytes(string_0));
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	private static ElementId tmGeVQQm7Fw(Rebar rebar_0, int int_0)
	{
		try
		{
			return rebar_0.GetHookTypeId(int_0);
		}
		catch
		{
			return ElementId.InvalidElementId;
		}
	}

	private static XYZ AjWeV6eN2DW(Rebar rebar_0, IList<Curve> ilist_0)
	{
		try
		{
			return rebar_0.GetShapeDrivenAccessor().Normal;
		}
		catch
		{
			if (ilist_0 == null || ilist_0.Count <= 0)
			{
				return XYZ.BasisZ;
			}
			XYZ endPoint = ilist_0[0].GetEndPoint(0);
			XYZ xYZ = (ilist_0[0].GetEndPoint(1) - endPoint).Normalize();
			foreach (Curve item in ilist_0)
			{
				XYZ xYZ2 = item.GetEndPoint(0) - endPoint;
				if (!(xYZ2.GetLength() <= 0.001))
				{
					XYZ xYZ3 = xYZ.CrossProduct(xYZ2);
					if (xYZ3.GetLength() > 0.001)
					{
						return xYZ3.Normalize();
					}
				}
				xYZ2 = item.GetEndPoint(1) - endPoint;
				if (xYZ2.GetLength() > 0.001)
				{
					XYZ xYZ4 = xYZ.CrossProduct(xYZ2);
					if (!(xYZ4.GetLength() <= 0.001))
					{
						return xYZ4.Normalize();
					}
				}
			}
			if (Math.Abs(xYZ.DotProduct(XYZ.BasisZ)) >= 0.999)
			{
				return XYZ.BasisX.CrossProduct(xYZ).Normalize();
			}
			return XYZ.BasisZ.CrossProduct(xYZ).Normalize();
		}
	}

	public static string T8heVrrnjU2(object object_1, double double_0, double double_1, string string_0, string string_1, bool bool_0)
	{
		try
		{
			Document document = ((Element)object_1).Document;
			RebarBarType rebarBarType = document.GetElement(((Element)object_1).GetTypeId()) as RebarBarType;
			string value = ((!(document.GetElement(((Rebar)object_1).GetShapeId()) is RebarShape rebarShape)) ? "UnknownShape" : rebarShape.Name);
			List<string> list = new List<string>();
			string[] array = new string[12]
			{
				"A", "B", "C", "D", "E", "F", "G", "H", "J", "K",
				"O", "R"
			};
			foreach (string text in array)
			{
				Parameter parameter = ((Element)object_1).LookupParameter(text);
				if (parameter != null && parameter.HasValue)
				{
					double num = Math.Round(parameter.AsDouble() * 304.8);
					if (num > 1.0)
					{
						list.Add($"{text}={num}");
					}
				}
			}
			string value2 = "";
			string value3 = "";
			if (rebarBarType != null)
			{
				ElementId elementId = tmGeVQQm7Fw((Rebar)object_1, 0);
				if (elementId != ElementId.InvalidElementId)
				{
					double value4 = Math.Round(rebarBarType.GetHookLength(elementId) * 304.8);
					value2 = $"H0={value4}";
				}
				ElementId elementId2 = tmGeVQQm7Fw((Rebar)object_1, 1);
				if (elementId2 != ElementId.InvalidElementId)
				{
					double value5 = Math.Round(rebarBarType.GetHookLength(elementId2) * 304.8);
					value3 = $"H1={value5}";
				}
			}
			return $"{value}|{string.Join(",", list)}|{value2}|{value3}|{double_0:F1}|{double_1:F1}|{string_0}|{string_1}|{bool_0}";
		}
		catch
		{
			return Guid.NewGuid().ToString();
		}
	}

	private static void uYaeVX4UexW(double double_0, double double_1, out double double_2, out double double_3, double double_4, double double_5, double double_6)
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

	private static bool AsxeV0stMdr(object object_1, double double_0, double double_1, double double_2, double double_3, bool bool_0, double double_4, out List<List<Point>> list_0, out List<Tuple<Point, Point, double, bool>> list_1, out double double_5, out double double_6, out double double_7, out double double_8)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		list_0 = new List<List<Point>>();
		list_1 = new List<Tuple<Point, Point, double, bool>>();
		double_5 = 1.0;
		double_6 = 1.0;
		double_7 = 0.0;
		double_8 = 0.0;
		try
		{
			IList<Curve> centerlineCurves = ((Rebar)object_1).GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return false;
			}
			double num = 0.0;
			Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
			if (parameter != null)
			{
				num = parameter.AsDouble() * 304.8;
			}
			int num2 = 0;
			foreach (Curve item3 in centerlineCurves)
			{
				if (item3 is Line)
				{
					num2++;
				}
			}
			List<double> list = new List<double>();
			string[] array = new string[7] { "A", "B", "C", "D", "E", "F", "G" };
			foreach (string name in array)
			{
				Parameter parameter2 = ((Element)object_1).LookupParameter(name);
				if (parameter2 != null && parameter2.HasValue)
				{
					double num3 = parameter2.AsDouble() * 304.8;
					if (num3 > 1.0)
					{
						list.Add(num3);
					}
				}
			}
			bool flag = num2 == list.Count;
			List<double> list2 = new List<double>();
			List<double> list3 = new List<double>();
			array = new string[7] { "A", "B", "C", "D", "E", "F", "G" };
			foreach (string name2 in array)
			{
				Parameter parameter3 = ((Element)object_1).LookupParameter(name2);
				if (parameter3 != null && parameter3.HasValue)
				{
					double num4 = parameter3.AsDouble() * 304.8;
					if (num4 > 1.0)
					{
						list2.Add(num4);
					}
				}
			}
			if (((Element)object_1).Document.GetElement(((Element)object_1).GetTypeId()) is RebarBarType rebarBarType)
			{
				ElementId elementId = tmGeVQQm7Fw((Rebar)object_1, 0);
				if (elementId != ElementId.InvalidElementId)
				{
					try
					{
						double num5 = rebarBarType.GetHookLength(elementId) * 304.8;
						if (num5 > 1.0)
						{
							list2.Add(num5);
						}
					}
					catch
					{
					}
				}
				ElementId elementId2 = tmGeVQQm7Fw((Rebar)object_1, 1);
				if (elementId2 != ElementId.InvalidElementId)
				{
					try
					{
						double num6 = rebarBarType.GetHookLength(elementId2) * 304.8;
						if (num6 > 1.0)
						{
							list2.Add(num6);
						}
					}
					catch
					{
					}
				}
			}
			array = new string[4] { "Hook 1 Length", "Hook 2 Length", "Hook_1_Length", "Hook_2_Length" };
			foreach (string name3 in array)
			{
				Parameter parameter4 = ((Element)object_1).LookupParameter(name3);
				if (parameter4 != null && parameter4.HasValue)
				{
					double num7 = parameter4.AsDouble() * 304.8;
					if (num7 > 1.0)
					{
						list2.Add(num7);
					}
				}
			}
			array = new string[5] { "H", "J", "K", "O", "R" };
			foreach (string name4 in array)
			{
				Parameter parameter5 = ((Element)object_1).LookupParameter(name4);
				if (parameter5 != null && parameter5.HasValue)
				{
					double num8 = parameter5.AsDouble() * 304.8;
					if (num8 > 1.0)
					{
						list3.Add(num8);
					}
				}
			}
			XYZ xYZ = AjWeV6eN2DW((Rebar)object_1, centerlineCurves);
			XYZ xYZ2 = ((!xYZ.IsAlmostEqualTo(XYZ.BasisZ) && !xYZ.IsAlmostEqualTo(-XYZ.BasisZ)) ? XYZ.BasisZ.CrossProduct(xYZ).Normalize() : XYZ.BasisX);
			if (xYZ2.IsAlmostEqualTo(XYZ.Zero))
			{
				xYZ2 = XYZ.BasisX;
			}
			XYZ source = xYZ.CrossProduct(xYZ2).Normalize();
			List<List<Point>> list4 = new List<List<Point>>();
			int num9 = 0;
			for (int j = 0; j < centerlineCurves.Count; j++)
			{
				Curve curve = centerlineCurves[j];
				IList<XYZ> list5 = curve.Tessellate();
				List<Point> list6 = new List<Point>();
				for (int k = 0; k < list5.Count; k++)
				{
					XYZ xYZ3 = list5[k];
					list6.Add(new Point(xYZ3.DotProduct(xYZ2), xYZ3.DotProduct(source) * -1.0));
				}
				list4.Add(list6);
				if (!(curve is Line line))
				{
					continue;
				}
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				double num10 = line.Length * 304.8;
				double num11 = Math.Round(num10, MidpointRounding.AwayFromZero);
				if (!flag || num9 >= list.Count)
				{
					double iONRA6mD3xo = num10 + num;
					bool flag2 = false;
					if (list2.Count > 0)
					{
						double num12 = list2.OrderBy((double d) =>
						{
							double num24 = d - iONRA6mD3xo;
							return (num24 >= -15.0) ? Math.Abs(num24) : (Math.Abs(num24) + 10000.0);
						}).ToList().First();
						if (Math.Abs(num12 - iONRA6mD3xo) <= 150.0)
						{
							num11 = Math.Round(num12, MidpointRounding.AwayFromZero);
							flag2 = true;
						}
					}
					if (!flag2 && list3.Count > 0)
					{
						double num13 = list3.OrderBy((double d) =>
						{
							double num24 = d - iONRA6mD3xo;
							return (num24 >= -15.0) ? Math.Abs(num24) : (Math.Abs(num24) + 10000.0);
						}).ToList().First();
						if (Math.Abs(num13 - iONRA6mD3xo) <= 150.0)
						{
							num11 = Math.Round(num13, MidpointRounding.AwayFromZero);
						}
					}
				}
				else
				{
					num11 = Math.Round(list[num9], MidpointRounding.AwayFromZero);
				}
				if (!(double_4 <= 1.0))
				{
					num11 = Math.Round(num11 / double_4, MidpointRounding.AwayFromZero) * double_4;
				}
				num9++;
				bool item = false;
				if (centerlineCurves.Count > 1)
				{
					bool flag3 = tmGeVQQm7Fw((Rebar)object_1, 0) != ElementId.InvalidElementId;
					bool flag4 = tmGeVQQm7Fw((Rebar)object_1, 1) != ElementId.InvalidElementId;
					if (flag3 && j == 0)
					{
						item = true;
					}
					if (flag4 && j == centerlineCurves.Count - 1)
					{
						item = true;
					}
				}
				list_1.Add(Tuple.Create<Point, Point, double, bool>(new Point(endPoint.DotProduct(xYZ2), endPoint.DotProduct(source) * -1.0), new Point(endPoint2.DotProduct(xYZ2), endPoint2.DotProduct(source) * -1.0), num11, item));
			}
			if (list4.Count == 0 || list4.All((List<Point> l) => l.Count == 0))
			{
				return false;
			}
			list_0.AddRange(list4);
			if (list_1.Count > 0)
			{
				double num14 = -1.0;
				Tuple<Point, Point, double, bool> tuple = null;
				foreach (Tuple<Point, Point, double, bool> item4 in list_1)
				{
					if (item4.Item3 > num14)
					{
						num14 = item4.Item3;
						tuple = item4;
					}
				}
				if (tuple != null)
				{
					Point item2 = tuple.Item1;
					Vector val = tuple.Item2 - item2;
					if (val.Length > 0.001)
					{
						double num15 = Math.Atan2(val.Y, val.X);
						if (Math.Abs(num15) > 0.0001)
						{
							double num16 = 0.0 - num15;
							double XtjRAX9YTfU = Math.Cos(num16);
							double lmdRA06G3pd = Math.Sin(num16);
							Func<Point, Point> func = (Point pt) =>
							{
								//IL_003a: Unknown result type (might be due to invalid IL or missing references)
								return new Point(pt.X * XtjRAX9YTfU - pt.Y * lmdRA06G3pd, pt.X * lmdRA06G3pd + pt.Y * XtjRAX9YTfU);
							};
							for (int num17 = 0; num17 < list_0.Count; num17++)
							{
								for (int num18 = 0; num18 < list_0[num17].Count; num18++)
								{
									list_0[num17][num18] = func(list_0[num17][num18]);
								}
							}
							for (int num19 = 0; num19 < list_1.Count; num19++)
							{
								Tuple<Point, Point, double, bool> tuple2 = list_1[num19];
								list_1[num19] = Tuple.Create<Point, Point, double, bool>(func(tuple2.Item1), func(tuple2.Item2), tuple2.Item3, tuple2.Item4);
							}
						}
					}
				}
			}
			double num20 = list_0.SelectMany((List<Point> l) => l).Min((Point p) => p.X);
			double num21 = list_0.SelectMany((List<Point> l) => l).Max((Point p) => p.X);
			double num22 = list_0.SelectMany((List<Point> l) => l).Min((Point p) => p.Y);
			double num23 = list_0.SelectMany((List<Point> l) => l).Max((Point p) => p.Y);
			double double_9 = Math.Max(35.0 * (double_0 / 280.0), double_3 * 1.6 + 6.0);
			uYaeVX4UexW(num21 - num20, num23 - num22, out double_5, out double_6, double_0, double_1, double_9);
			double_7 = (num20 + num21) / 2.0;
			double_8 = (num22 + num23) / 2.0;
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static DrawingGroup TIteV21PA40(object object_1, double double_0, double double_1, double double_2, double double_3, string string_0, string string_1, bool bool_0, bool bool_1, double double_4 = 5.0)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!AsxeV0stMdr(object_1, double_0, double_1, double_2, double_3, bool_0, double_4, out var list_, out var list_2, out var double_5, out var double_6, out var double_7, out var double_8) || list_.Count == 0)
			{
				return null;
			}
			DrawingGroup drawingGroup = new DrawingGroup();
			using (DrawingContext drawingContext = drawingGroup.Open())
			{
				Brush brush = (bool_1 ? Brushes.White : Brushes.Transparent);
				drawingContext.DrawRectangle(brush, null, new Rect(0.0, 0.0, double_0, double_1));
				Pen pen = new Pen(new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(string_0)), double_2);
				pen.StartLineCap = PenLineCap.Round;
				pen.EndLineCap = PenLineCap.Round;
				pen.LineJoin = PenLineJoin.Round;
				PathGeometry pathGeometry = new PathGeometry();
				foreach (List<Point> item in list_)
				{
					PathFigure pathFigure = null;
					for (int i = 0; i < item.Count; i++)
					{
						Point val = item[i];
						Point val2 = new Point(double_0 / 2.0 + (val.X - double_7) * double_5, double_1 / 2.0 + (val.Y - double_8) * double_6);
						if (i == 0)
						{
							pathFigure = new PathFigure
							{
								StartPoint = val2,
								IsClosed = false
							};
							pathGeometry.Figures.Add(pathFigure);
						}
						else
						{
							pathFigure.Segments.Add(new System.Windows.Media.LineSegment(val2, isStroked: true));
						}
					}
				}
				drawingContext.DrawGeometry(null, pen, pathGeometry);
				foreach (Tuple<Point, Point, double, bool> item2 in list_2)
				{
					if (item2.Item3 < 15.0 || (!bool_0 && item2.Item4))
					{
						continue;
					}
					double num = double_0 / 2.0;
					Point val3 = item2.Item1;
					double num2 = num + (val3.X - double_7) * double_5;
					double num3 = double_1 / 2.0;
					val3 = item2.Item1;
					Point val4 = new Point(num2, num3 + (val3.Y - double_8) * double_6);
					double num4 = double_0 / 2.0;
					val3 = item2.Item2;
					double num5 = num4 + (val3.X - double_7) * double_5;
					double num6 = double_1 / 2.0;
					val3 = item2.Item2;
					Point val5 = new Point(num5, num6 + (val3.Y - double_8) * double_6);
					Vector val6 = val5 - val4;
					if (val6.Length <= 0.0)
					{
						val6 = new Vector(1.0, 0.0);
					}
					else
					{
						val6.Normalize();
					}
					Point val7 = new Point(double_0 / 2.0, double_1 / 2.0);
					Point val8 = new Point((val4.X + val5.X) / 2.0, (val4.Y + val5.Y) / 2.0);
					Vector val9 = val8 - val7;
					Vector val10 = new Vector(0.0 - val6.Y, val6.X);
					if (!(Vector.Multiply(val10, val9) >= 0.0))
					{
						val10 = -val10;
					}
					double num7 = Math.Atan2(val6.Y, val6.X) * 180.0 / Math.PI;
					if (num7 <= 90.0)
					{
						if (num7 < -90.0)
						{
							num7 += 180.0;
						}
					}
					else
					{
						num7 -= 180.0;
					}
					double num8 = double_3 * 0.9;
					Point val11 = new Point(val8.X + val10.X * num8, val8.Y + val10.Y * num8);
					System.Windows.Media.FormattedText formattedText = new System.Windows.Media.FormattedText(item2.Item3.ToString(), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), double_3, new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(string_1)));
					double num9 = formattedText.Width;
					double num10 = formattedText.Height;
					if (num9 <= 0.0)
					{
						num9 = (double)item2.Item3.ToString().Length * (double_3 * 0.61);
					}
					if (!(num10 > 0.0))
					{
						num10 = double_3 * 1.22;
					}
					if (!bool_1)
					{
						new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#2D2D44"));
					}
					else
					{
						_ = Brushes.White;
					}
					drawingContext.PushTransform(new TranslateTransform(val11.X, val11.Y));
					drawingContext.PushTransform(new RotateTransform(num7));
					drawingContext.DrawText(formattedText, new Point((0.0 - num9) / 2.0, (0.0 - num10) / 2.0));
					drawingContext.Pop();
					drawingContext.Pop();
				}
			}
			return drawingGroup;
		}
		catch
		{
			return null;
		}
	}

	public static void okSeVf6Mp7E(object object_1, string string_0, double double_0, double double_1, string string_1, string string_2, bool bool_0, double double_2 = 5.0, double double_3 = 280.0, double double_4 = 150.0)
	{
		double num = 4.0;
		DrawingGroup drawingGroup = TIteV21PA40(object_1, double_3, double_4, double_0, double_1, string_1, string_2, bool_0, bool_1: true, double_2);
		if (drawingGroup != null)
		{
			DrawingVisual drawingVisual = new DrawingVisual();
			using (DrawingContext drawingContext = drawingVisual.RenderOpen())
			{
				drawingContext.DrawDrawing(drawingGroup);
			}
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)(double_3 * num), (int)(double_4 * num), 96.0 * num, 96.0 * num, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
			using FileStream stream = new FileStream(string_0, FileMode.Create, FileAccess.Write);
			pngBitmapEncoder.Save(stream);
		}
	}

	public static string OQEeVIQdvUo(object object_1, double double_0, double double_1, string string_0, string string_1, bool bool_0, double double_2 = 5.0, double double_3 = 280.0, double double_4 = 150.0)
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (AsxeV0stMdr(object_1, double_3, double_4, double_0, double_1, bool_0, double_2, out var list_, out var list_2, out var double_5, out var double_6, out var double_7, out var double_8) && list_.Count != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(75, 4, stringBuilder2);
				handler.AppendLiteral("<svg width=\"");
				handler.AppendFormatted(double_3);
				handler.AppendLiteral("\" height=\"");
				handler.AppendFormatted(double_4);
				handler.AppendLiteral("\" viewBox=\"0 0 ");
				handler.AppendFormatted(double_3);
				handler.AppendLiteral(" ");
				handler.AppendFormatted(double_4);
				handler.AppendLiteral("\" xmlns=\"http://www.w3.org/2000/svg\">");
				stringBuilder3.AppendLine(ref handler);
				stringBuilder.AppendLine("  <!-- Background -->");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(41, 2, stringBuilder2);
				handler.AppendLiteral("  <rect width=\"");
				handler.AppendFormatted(double_3);
				handler.AppendLiteral("\" height=\"");
				handler.AppendFormatted(double_4);
				handler.AppendLiteral("\" fill=\"none\" />");
				stringBuilder4.AppendLine(ref handler);
				stringBuilder.AppendLine("  <!-- Rebar Geometry -->");
				StringBuilder stringBuilder5 = new StringBuilder();
				foreach (List<Point> item in list_)
				{
					for (int i = 0; i < item.Count; i++)
					{
						Point val = item[i];
						double value = double_3 / 2.0 + (val.X - double_7) * double_5;
						double value2 = double_4 / 2.0 + (val.Y - double_8) * double_6;
						if (i != 0)
						{
							stringBuilder2 = stringBuilder5;
							StringBuilder stringBuilder6 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder2);
							handler.AppendLiteral(" L ");
							handler.AppendFormatted(value, "F2");
							handler.AppendLiteral(",");
							handler.AppendFormatted(value2, "F2");
							stringBuilder6.Append(ref handler);
							continue;
						}
						if (stringBuilder5.Length > 0)
						{
							stringBuilder5.Append(" ");
						}
						stringBuilder2 = stringBuilder5;
						StringBuilder stringBuilder7 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(3, 2, stringBuilder2);
						handler.AppendLiteral("M ");
						handler.AppendFormatted(value, "F2");
						handler.AppendLiteral(",");
						handler.AppendFormatted(value2, "F2");
						stringBuilder7.Append(ref handler);
					}
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(100, 3, stringBuilder2);
				handler.AppendLiteral("  <path d=\"");
				handler.AppendFormatted(stringBuilder5);
				handler.AppendLiteral("\" stroke=\"");
				handler.AppendFormatted(string_0);
				handler.AppendLiteral("\" stroke-width=\"");
				handler.AppendFormatted(double_0, "F1");
				handler.AppendLiteral("\" stroke-linecap=\"round\" stroke-linejoin=\"round\" fill=\"none\" />");
				stringBuilder8.AppendLine(ref handler);
				stringBuilder.AppendLine("  <!-- Dimension Labels -->");
				foreach (Tuple<Point, Point, double, bool> item2 in list_2)
				{
					if (item2.Item3 < 15.0 || (!bool_0 && item2.Item4))
					{
						continue;
					}
					double num = double_3 / 2.0;
					Point val2 = item2.Item1;
					double num2 = num + (val2.X - double_7) * double_5;
					double num3 = double_4 / 2.0;
					val2 = item2.Item1;
					Point val3 = new Point(num2, num3 + (val2.Y - double_8) * double_6);
					double num4 = double_3 / 2.0;
					val2 = item2.Item2;
					double num5 = num4 + (val2.X - double_7) * double_5;
					double num6 = double_4 / 2.0;
					val2 = item2.Item2;
					Point val4 = new Point(num5, num6 + (val2.Y - double_8) * double_6);
					Vector val5 = val4 - val3;
					if (val5.Length <= 0.0)
					{
						val5 = new Vector(1.0, 0.0);
					}
					else
					{
						val5.Normalize();
					}
					Point val6 = new Point(double_3 / 2.0, double_4 / 2.0);
					Point val7 = new Point((val3.X + val4.X) / 2.0, (val3.Y + val4.Y) / 2.0);
					Vector val8 = val7 - val6;
					Vector val9 = new Vector(0.0 - val5.Y, val5.X);
					if (!(Vector.Multiply(val9, val8) >= 0.0))
					{
						val9 = -val9;
					}
					double num7 = Math.Atan2(val5.Y, val5.X) * 180.0 / Math.PI;
					if (num7 <= 90.0)
					{
						if (!(num7 >= -90.0))
						{
							num7 += 180.0;
						}
					}
					else
					{
						num7 -= 180.0;
					}
					double num8 = double_1 * 0.9;
					double value3 = val7.X + val9.X * num8;
					double value4 = val7.Y + val9.Y * num8;
					string text = item2.Item3.ToString();
					_ = (double)text.Length * (double_1 * 0.61);
					stringBuilder.AppendLine("  <g>");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(145, 6, stringBuilder2);
					handler.AppendLiteral("    <text font-family=\"Segoe UI\" font-size=\"");
					handler.AppendFormatted(double_1, "F1");
					handler.AppendLiteral("\" fill=\"");
					handler.AppendFormatted(string_1);
					handler.AppendLiteral("\" text-anchor=\"middle\" dominant-baseline=\"central\" transform=\"translate(");
					handler.AppendFormatted(value3, "F2");
					handler.AppendLiteral(", ");
					handler.AppendFormatted(value4, "F2");
					handler.AppendLiteral(") rotate(");
					handler.AppendFormatted(num7, "F2");
					handler.AppendLiteral(")\">");
					handler.AppendFormatted(text);
					handler.AppendLiteral("</text>");
					stringBuilder9.AppendLine(ref handler);
					stringBuilder.AppendLine("  </g>");
				}
				stringBuilder.AppendLine("</svg>");
				return stringBuilder.ToString();
			}
			return "";
		}
		catch
		{
			return "";
		}
	}

	public static void q5OeVy5KKnT(object object_1, string string_0, double double_0, double double_1, string string_1, string string_2, bool bool_0, double double_2 = 5.0, double double_3 = 280.0, double double_4 = 150.0)
	{
		string text = OQEeVIQdvUo(object_1, double_0, double_1, string_1, string_2, bool_0, double_2, double_3, double_4);
		if (!string.IsNullOrEmpty(text))
		{
			File.WriteAllText(string_0, text, Encoding.UTF8);
		}
	}

	public static List<Rebar> HleeVS9JQN5(Document document_0, UIDocument uidocument_0, string string_0, string string_1, string string_2, string string_3, string string_4, string string_5)
	{
		List<Rebar> list = new List<Rebar>();
		if (!(string_0 == "Selection"))
		{
			list = ((string_0 == "ActiveView") ? new FilteredElementCollector(document_0, document_0.ActiveView.Id).OfClass(typeof(Rebar)).Cast<Rebar>().ToList() : new FilteredElementCollector(document_0).OfClass(typeof(Rebar)).Cast<Rebar>().ToList());
		}
		else
		{
			foreach (ElementId elementId in uidocument_0.Selection.GetElementIds())
			{
				Element element = document_0.GetElement(elementId);
				if (!(element is Rebar item))
				{
					if (element == null)
					{
						continue;
					}
					try
					{
						RebarHostData rebarHostData = RebarHostData.GetRebarHostData(element);
						if (rebarHostData != null)
						{
							IList<Rebar> rebarsInHost = rebarHostData.GetRebarsInHost();
							if (rebarsInHost != null)
							{
								list.AddRange(rebarsInHost);
							}
						}
					}
					catch
					{
					}
				}
				else
				{
					list.Add(item);
				}
			}
		}
		List<Rebar> list2 = (from r in list
			group r by r.Id.bqynAg4Pog4() into g
			select g.First()).ToList();
		List<Rebar> list3 = new List<Rebar>();
		foreach (Rebar item2 in list2)
		{
			if (string_1 != "Tất cả")
			{
				Element element2 = null;
				try
				{
					ElementId hostId = item2.GetHostId();
					if (hostId != ElementId.InvalidElementId)
					{
						element2 = document_0.GetElement(hostId);
					}
				}
				catch
				{
				}
				string text = "Khác";
				if (element2 != null)
				{
					string text2 = element2.Category.Name.ToLower();
					if (text2.Contains("beam") || text2.Contains("dầm") || text2.Contains("framing"))
					{
						text = "Dầm (Beam)";
					}
					else if (text2.Contains("column") || text2.Contains("cột"))
					{
						text = "Cột (Column)";
					}
					else if (text2.Contains("foundation") || text2.Contains("móng"))
					{
						text = "Móng (Foundation)";
					}
					else if (text2.Contains("floor") || text2.Contains("sàn"))
					{
						text = "Sàn (Slab)";
					}
				}
				if (text != string_1)
				{
					continue;
				}
			}
			if (string_2 != "Tất cả")
			{
				Parameter parameter = item2.LookupParameter("Partition");
				string text3 = ((parameter == null) ? "" : (parameter.AsString() ?? ""));
				if ((string_2 == "Chưa gán Partition" && !string.IsNullOrEmpty(text3)) || (string_2 != "Chưa gán Partition" && text3 != string_2))
				{
					continue;
				}
			}
			if (!string.IsNullOrEmpty(string_3))
			{
				Element element3 = null;
				try
				{
					ElementId hostId2 = item2.GetHostId();
					if (hostId2 != ElementId.InvalidElementId)
					{
						element3 = document_0.GetElement(hostId2);
					}
				}
				catch
				{
				}
				string text4 = "";
				if (element3 != null)
				{
					Parameter parameter2 = element3.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					text4 = ((parameter2 == null) ? "" : (parameter2.AsString() ?? ""));
				}
				if (!text4.ToLower().Contains(string_3.ToLower()))
				{
					continue;
				}
			}
			if (!string.IsNullOrEmpty(string_4) && !string.IsNullOrEmpty(string_5))
			{
				Parameter parameter3 = item2.LookupParameter(string_4);
				string text5 = "";
				if (parameter3 != null)
				{
					text5 = ((parameter3.StorageType != StorageType.String) ? (parameter3.AsValueString() ?? "") : (parameter3.AsString() ?? ""));
				}
				if (!text5.ToLower().Contains(string_5.ToLower()))
				{
					continue;
				}
			}
			list3.Add(item2);
		}
		return list3;
	}

	public static ElementId JCXeVWYNfyU(Document document_0, string string_0)
	{
		try
		{
			ImageTypeOptions options = new ImageTypeOptions(string_0, useRelativePath: false, ImageTypeSource.Import);
			ImageType imageType = ImageType.Create(document_0, options);
			if (imageType != null)
			{
				return imageType.Id;
			}
		}
		catch (Exception ex)
		{
			throw new Exception("Lỗi ImageType.Create: " + ex.Message, ex);
		}
		return ElementId.InvalidElementId;
	}

	public static HashSet<ElementId> ISQeV8NVFLq(Document document_0)
	{
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (Rebar item in new FilteredElementCollector(document_0).OfClass(typeof(Rebar)).Cast<Rebar>())
		{
			Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_IMAGE);
			if (parameter != null && parameter.HasValue)
			{
				ElementId elementId = parameter.AsElementId();
				if (elementId != ElementId.InvalidElementId)
				{
					hashSet.Add(elementId);
				}
			}
		}
		return hashSet;
	}

	public static int IrUeV56ebwq(Document document_0)
	{
		int num = 0;
		HashSet<ElementId> ciYRAhAdo5u = ISQeV8NVFLq(document_0);
		foreach (ImageType item in (from ImageType it in new FilteredElementCollector(document_0).OfClass(typeof(ImageType))
			where it.Name.StartsWith("HT_Rebar_") && !ciYRAhAdo5u.Contains(it.Id)
			select it).ToList())
		{
			try
			{
				document_0.Delete(item.Id);
				num++;
			}
			catch
			{
			}
		}
		return num;
	}

	internal static bool E0xro2QerggJZkAHnmEC()
	{
		return ITQlDSQe6Fv1NDurCCml == null;
	}
}

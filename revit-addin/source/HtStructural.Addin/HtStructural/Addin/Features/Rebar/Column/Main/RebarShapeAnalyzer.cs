using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class RebarShapeAnalyzer
{
	internal static object wXYQYmwOnyTL5cnEbKdv;

	public static RebarShapeSignature F4lLEMFqEAs(object object_1, Document document_0)
	{
		if (object_1 == null)
		{
			throw new ArgumentNullException("rebar");
		}
		RebarShapeSignature rebarShapeSignature = new RebarShapeSignature
		{
			ElementId = ((Element)object_1).Id.bqynAg4Pog4()
		};
		if (!(document_0.GetElement(((Element)object_1).GetTypeId()) is RebarBarType rebarBarType_))
		{
			rebarShapeSignature.BarDiameterMm = 16.0;
			rebarShapeSignature.BendRadiusMm = 32.0;
		}
		else
		{
			rebarShapeSignature.BarDiameterMm = Math.Round(rebarBarType_.XyyndMBU1Rg() * 304.8, 1);
			double num = rebarBarType_.lvsnd92g55W();
			rebarShapeSignature.BendRadiusMm = Math.Round(((num <= 0.0) ? (rebarBarType_.XyyndMBU1Rg() * 2.0) : (num / 2.0)) * 304.8, 1);
		}
		IList<Curve> list = null;
		try
		{
			list = ((Rebar)object_1).GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
		}
		catch
		{
			list = null;
		}
		if (list == null || list.Count == 0)
		{
			return PQHLENs9Oye((Element)object_1, rebarShapeSignature);
		}
		List<RebarShapeSegment> segments = qZuLExEofR4(thmLE9uMRsD(list));
		rebarShapeSignature.Segments = segments;
		fk6LEmGhl97(rebarShapeSignature);
		QfBLEjG59d4(rebarShapeSignature);
		return rebarShapeSignature;
	}

	private static List<Curve> thmLE9uMRsD(IList<Curve> ilist_0)
	{
		List<Curve> list = new List<Curve>();
		if (ilist_0.Count != 0)
		{
			XYZ xYZ = XYZ.BasisZ;
			if (ilist_0.Count >= 2)
			{
				XYZ xYZ2 = (ilist_0[0].GetEndPoint(1) - ilist_0[0].GetEndPoint(0)).Normalize();
				XYZ source = (ilist_0[1].GetEndPoint(1) - ilist_0[1].GetEndPoint(0)).Normalize();
				XYZ xYZ3 = xYZ2.CrossProduct(source);
				if (xYZ3.GetLength() > 0.001)
				{
					xYZ = xYZ3.Normalize();
				}
			}
			XYZ xYZ4 = xYZ;
			XYZ xYZ5 = (ilist_0[0].GetEndPoint(1) - ilist_0[0].GetEndPoint(0)).Normalize();
			XYZ basisY = xYZ4.CrossProduct(xYZ5).Normalize();
			XYZ endPoint = ilist_0[0].GetEndPoint(0);
			Transform identity = Transform.Identity;
			identity.Origin = endPoint;
			identity.BasisX = xYZ5;
			identity.BasisY = basisY;
			identity.BasisZ = xYZ4;
			Transform inverse = identity.Inverse;
			{
				foreach (Curve item in ilist_0)
				{
					Curve curve = item.CreateTransformed(inverse);
					XYZ xYZ6 = new XYZ(curve.GetEndPoint(0).X, curve.GetEndPoint(0).Y, 0.0);
					XYZ xYZ7 = new XYZ(curve.GetEndPoint(1).X, curve.GetEndPoint(1).Y, 0.0);
					if (!(curve is Line))
					{
						if (!(curve is Arc arc))
						{
							list.Add(Line.CreateBound(xYZ6, xYZ7));
							continue;
						}
						new XYZ(arc.Center.X, arc.Center.Y, 0.0);
						double radius = arc.Radius;
						XYZ pointOnArc = new XYZ(arc.Evaluate(0.5, normalized: true).X, arc.Evaluate(0.5, normalized: true).Y, 0.0);
						if (xYZ6.DistanceTo(xYZ7) > 0.001 && radius > 0.001)
						{
							try
							{
								list.Add(Arc.Create(xYZ6, xYZ7, pointOnArc));
							}
							catch
							{
								list.Add(Line.CreateBound(xYZ6, xYZ7));
							}
						}
					}
					else if (xYZ6.DistanceTo(xYZ7) > 0.001)
					{
						list.Add(Line.CreateBound(xYZ6, xYZ7));
					}
				}
				return list;
			}
		}
		return list;
	}

	private static List<RebarShapeSegment> qZuLExEofR4(List<Curve> list_0)
	{
		List<RebarShapeSegment> list = new List<RebarShapeSegment>();
		int num = 0;
		for (int i = 0; i < list_0.Count; i++)
		{
			Curve curve = list_0[i];
			double num2 = Math.Round(curve.Length * 304.8, 1);
			if (!(curve is Arc) || !(num2 < 10.0))
			{
				XYZ startPointMm = curve.GetEndPoint(0) * 304.8;
				XYZ endPointMm = curve.GetEndPoint(1) * 304.8;
				double angleDeg = 0.0;
				if (curve is Line line)
				{
					XYZ xYZ = (line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize();
					angleDeg = Math.Round(Math.Atan2(xYZ.Y, xYZ.X) * 180.0 / Math.PI, 1);
				}
				list.Add(new RebarShapeSegment
				{
					Index = num++,
					Type = ((!(curve is Arc)) ? "Line" : "Arc"),
					LengthMm = num2,
					StartPointMm = startPointMm,
					EndPointMm = endPointMm,
					AngleDeg = angleDeg
				});
			}
		}
		return list;
	}

	private static void fk6LEmGhl97(RebarShapeSignature rebarShapeSignature_0)
	{
		int count = rebarShapeSignature_0.Segments.Count;
		switch (count)
		{
		case 0:
			rebarShapeSignature_0.ShapeCode = "Shape_00";
			rebarShapeSignature_0.ShapeDescription = "Thanh thep thang";
			rebarShapeSignature_0.Parameters["A"] = 1000.0;
			rebarShapeSignature_0.Formula = "A";
			return;
		case 4:
		case 5:
		{
			rebarShapeSignature_0.ShapeCode = "Shape_51";
			rebarShapeSignature_0.ShapeDescription = "Thep dai chu nhat (Stirrup / Tie)";
			char[] array = new char[5] { 'A', 'B', 'C', 'D', 'E' };
			List<string> list2 = new List<string>();
			for (int j = 0; j < count; j++)
			{
				string text2 = array[Math.Min(j, array.Length - 1)].ToString();
				rebarShapeSignature_0.Segments[j].ParamName = text2;
				rebarShapeSignature_0.Parameters[text2] = rebarShapeSignature_0.Segments[j].LengthMm;
				if (!list2.Contains(text2))
				{
					list2.Add(text2);
				}
			}
			rebarShapeSignature_0.Formula = ((count < 4) ? string.Join(" + ", list2) : "2 * (A + B)");
			break;
		}
		case 2:
			rebarShapeSignature_0.ShapeCode = "Shape_11";
			rebarShapeSignature_0.ShapeDescription = "Thanh thep chu L (2 phan doan uon goc 90 do)";
			rebarShapeSignature_0.Segments[0].ParamName = "A";
			rebarShapeSignature_0.Segments[1].ParamName = "B";
			rebarShapeSignature_0.Parameters["A"] = rebarShapeSignature_0.Segments[0].LengthMm;
			rebarShapeSignature_0.Parameters["B"] = rebarShapeSignature_0.Segments[1].LengthMm;
			rebarShapeSignature_0.Formula = "A + B";
			break;
		case 1:
			rebarShapeSignature_0.ShapeCode = "Shape_00";
			rebarShapeSignature_0.ShapeDescription = "Thanh thep thang (1 phan doan)";
			rebarShapeSignature_0.Segments[0].ParamName = "A";
			rebarShapeSignature_0.Parameters["A"] = rebarShapeSignature_0.Segments[0].LengthMm;
			rebarShapeSignature_0.Formula = "A";
			break;
		default:
		{
			rebarShapeSignature_0.ShapeCode = "Shape_Custom";
			rebarShapeSignature_0.ShapeDescription = $"Thanh thep da phan doan ({count} doan)";
			char c = 'A';
			List<string> list = new List<string>();
			for (int i = 0; i < count; i++)
			{
				string text = ((char)(c + Math.Min(i, 25))).ToString();
				rebarShapeSignature_0.Segments[i].ParamName = text;
				rebarShapeSignature_0.Parameters[text] = rebarShapeSignature_0.Segments[i].LengthMm;
				list.Add(text);
			}
			rebarShapeSignature_0.Formula = string.Join(" + ", list);
			break;
		}
		case 3:
			rebarShapeSignature_0.ShapeCode = "Shape_21";
			rebarShapeSignature_0.ShapeDescription = "Thanh thep chu U (3 phan doan)";
			rebarShapeSignature_0.Segments[0].ParamName = "A";
			rebarShapeSignature_0.Segments[1].ParamName = "B";
			rebarShapeSignature_0.Segments[2].ParamName = "C";
			rebarShapeSignature_0.Parameters["A"] = rebarShapeSignature_0.Segments[0].LengthMm;
			rebarShapeSignature_0.Parameters["B"] = rebarShapeSignature_0.Segments[1].LengthMm;
			rebarShapeSignature_0.Parameters["C"] = rebarShapeSignature_0.Segments[2].LengthMm;
			rebarShapeSignature_0.Formula = "A + B + C";
			break;
		}
		rebarShapeSignature_0.Parameters["d"] = rebarShapeSignature_0.BarDiameterMm;
		rebarShapeSignature_0.Parameters["R"] = rebarShapeSignature_0.BendRadiusMm;
	}

	private static void QfBLEjG59d4(RebarShapeSignature rebarShapeSignature_0)
	{
		double num = 0.0;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(rebarShapeSignature_0.ShapeCode);
		foreach (KeyValuePair<string, double> item in rebarShapeSignature_0.Parameters.OrderBy((KeyValuePair<string, double> p) => p.Key))
		{
			if (item.Key != "d" && item.Key != "R")
			{
				num += item.Value;
			}
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 2, stringBuilder2);
			handler.AppendLiteral("_");
			handler.AppendFormatted(item.Key);
			handler.AppendLiteral(":");
			handler.AppendFormatted(Math.Round(item.Value, 0));
			stringBuilder2.Append(ref handler);
		}
		rebarShapeSignature_0.TotalLengthMm = Math.Round(num, 1);
		rebarShapeSignature_0.Parameters["L_Tong"] = rebarShapeSignature_0.TotalLengthMm;
		using MD5 mD = MD5.Create();
		byte[] array = mD.ComputeHash(Encoding.UTF8.GetBytes(stringBuilder.ToString()));
		StringBuilder stringBuilder3 = new StringBuilder();
		for (int num2 = 0; num2 < Math.Min(4, array.Length); num2++)
		{
			stringBuilder3.Append(array[num2].ToString("X2"));
		}
		rebarShapeSignature_0.SignatureHash = stringBuilder3.ToString();
	}

	private static RebarShapeSignature PQHLENs9Oye(Element element_0, RebarShapeSignature rebarShapeSignature_0)
	{
		rebarShapeSignature_0.ShapeCode = "Shape_Generic";
		rebarShapeSignature_0.ShapeDescription = "Thanh thep co san trong du an";
		string[] array = new string[5] { "A", "B", "C", "D", "E" };
		double num = 0.0;
		List<string> list = new List<string>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			Parameter parameter = element_0.LookupParameter(text);
			if (parameter != null && parameter.HasValue && parameter.AsDouble() > 0.001)
			{
				double num2 = Math.Round(parameter.AsDouble() * 304.8, 1);
				rebarShapeSignature_0.Parameters[text] = num2;
				num += num2;
				list.Add(text);
			}
		}
		if (rebarShapeSignature_0.Parameters.Count == 0)
		{
			rebarShapeSignature_0.Parameters["A"] = 1000.0;
			num = 1000.0;
			list.Add("A");
		}
		rebarShapeSignature_0.Parameters["d"] = rebarShapeSignature_0.BarDiameterMm;
		rebarShapeSignature_0.Parameters["R"] = rebarShapeSignature_0.BendRadiusMm;
		rebarShapeSignature_0.TotalLengthMm = Math.Round(num, 1);
		rebarShapeSignature_0.Parameters["L_Tong"] = rebarShapeSignature_0.TotalLengthMm;
		rebarShapeSignature_0.Formula = string.Join(" + ", list);
		rebarShapeSignature_0.SignatureHash = "PARAM_" + rebarShapeSignature_0.ElementId;
		return rebarShapeSignature_0;
	}

	internal static bool oypRWswOsxk0cNShH508()
	{
		return wXYQYmwOnyTL5cnEbKdv == null;
	}
}

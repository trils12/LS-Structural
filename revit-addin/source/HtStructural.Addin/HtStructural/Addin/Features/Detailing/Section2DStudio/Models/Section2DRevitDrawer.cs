using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.Revit.DB;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

using Parameter = Autodesk.Revit.DB.Parameter;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class Section2DRevitDrawer
{
	private sealed class s3Sj2sRLqCjIT118Uyfa
	{
		private readonly List<double[]> lcZRLKjLLQl = new List<double[]>();

		private readonly double cQQRLEIYcFS;

		private readonly double HFnRL4aLA9K;

		private readonly double fLJRLoaHQif;

		private readonly double gJJRLkjtJFn;

		private double g8gRLA6cUYJ;

		private double ib7RLFvS8lG;

		private double PyMRLYIpNlC;

		private bool aD0RLdM1ooV;

		[CompilerGenerated]
		private int xt9RLpZaTd1;

		[CompilerGenerated]
		private readonly XYZ fP5RLtQUU0u;

		private static object WUlO3P0A2DNLeXx8uOW1;

		public int AllocCount
		{
			[CompilerGenerated]
			get
			{
				return xt9RLpZaTd1;
			}
			[CompilerGenerated]
			private set
			{
				xt9RLpZaTd1 = value;
			}
		}

		public XYZ Center
		{
			[CompilerGenerated]
			get
			{
				return fP5RLtQUU0u;
			}
		}

		public s3Sj2sRLqCjIT118Uyfa(Document document_0, ViewSheet viewSheet_0)
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 1.3779527559055118;
			double num4 = 0.9744094488188976;
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = new FilteredElementCollector(document_0, viewSheet_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().FirstElement()?.get_BoundingBox((View)viewSheet_0);
				if (boundingBoxXYZ != null && !(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X <= 0.1))
				{
					num = boundingBoxXYZ.Min.X;
					num2 = boundingBoxXYZ.Min.Y;
					num3 = boundingBoxXYZ.Max.X;
					num4 = boundingBoxXYZ.Max.Y;
				}
			}
			catch
			{
			}
			double num5 = 0.049212598425196846;
			cQQRLEIYcFS = num + num5 + 25.0 / 762.0;
			HFnRL4aLA9K = num3 - num5;
			fLJRLoaHQif = num4 - num5;
			gJJRLkjtJFn = num2 + 0.19685039370078738;
			fP5RLtQUU0u = new XYZ(0.5 * (cQQRLEIYcFS + HFnRL4aLA9K), 0.5 * (fLJRLoaHQif + gJJRLkjtJFn), 0.0);
			g8gRLA6cUYJ = cQQRLEIYcFS;
			ib7RLFvS8lG = fLJRLoaHQif;
			try
			{
				foreach (ElementId allViewport in viewSheet_0.GetAllViewports())
				{
					if (document_0.GetElement(allViewport) is Viewport viewport)
					{
						Outline boxOutline = viewport.GetBoxOutline();
						lcZRLKjLLQl.Add(new double[4]
						{
							boxOutline.MinimumPoint.X,
							boxOutline.MinimumPoint.Y,
							boxOutline.MaximumPoint.X,
							boxOutline.MaximumPoint.Y
						});
					}
				}
			}
			catch
			{
			}
		}

		public void aAJRLg8JjJF()
		{
			aD0RLdM1ooV = true;
			AllocCount++;
		}

		public bool lg9RLaCrRCF(double double_7, double double_8, out XYZ xyz_1)
		{
			xyz_1 = Center;
			if (!aD0RLdM1ooV)
			{
				int num = 0;
				while (true)
				{
					if (num < 500)
					{
						if (!(g8gRLA6cUYJ + double_7 <= HFnRL4aLA9K + 1E-06))
						{
							ib7RLFvS8lG -= ((PyMRLYIpNlC <= 0.0) ? (double_8 * 0.25) : PyMRLYIpNlC) + 25.0 / 762.0;
							g8gRLA6cUYJ = cQQRLEIYcFS;
							PyMRLYIpNlC = 0.0;
						}
						if (!(ib7RLFvS8lG - double_8 >= gJJRLkjtJFn - 1E-06))
						{
							break;
						}
						double num2 = g8gRLA6cUYJ;
						double num3 = g8gRLA6cUYJ + double_7;
						double num4 = ib7RLFvS8lG;
						double num5 = ib7RLFvS8lG - double_8;
						double[] array = null;
						foreach (double[] item in lcZRLKjLLQl)
						{
							if (num2 < item[2] + 25.0 / 762.0 && num3 > item[0] - 25.0 / 762.0 && num5 < item[3] + 25.0 / 762.0 && !(num4 <= item[1] - 25.0 / 762.0))
							{
								array = item;
								break;
							}
						}
						if (array == null)
						{
							lcZRLKjLLQl.Add(new double[4] { num2, num5, num3, num4 });
							xyz_1 = new XYZ(0.5 * (num2 + num3), 0.5 * (num5 + num4), 0.0);
							g8gRLA6cUYJ = num3 + 25.0 / 762.0;
							PyMRLYIpNlC = Math.Max(PyMRLYIpNlC, double_8);
							AllocCount++;
							return true;
						}
						g8gRLA6cUYJ = array[2] + 25.0 / 762.0;
						num++;
						continue;
					}
					return false;
				}
				return false;
			}
			return false;
		}

		internal static bool MaGpaE0AfOT1TERCiWfE()
		{
			return WUlO3P0A2DNLeXx8uOW1 == null;
		}
	}

	private readonly Document B4SCbveEkCr;

	private readonly Dictionary<string, GraphicsStyle> w9NCbBGv5ry = new Dictionary<string, GraphicsStyle>(StringComparer.OrdinalIgnoreCase);

	private object bK9CbGn3gRI;

	private object KirCbh3NivT;

	private Element TF4CbwdsvHR;

	private Element gpBCbQRNiYc;

	private object TonCb6MwXTH;

	private object ffNCbrVeAoB;

	private static object oss1tNw4iBW4LVbDxTGY;

	public Section2DRevitDrawer(Document document_1)
	{
		B4SCbveEkCr = document_1 ?? throw new ArgumentNullException("doc");
	}

	public void KceCbUAEedN(Section2DPresentationSpec section2DPresentationSpec_0 = null)
	{
		hidCb3SlGPy();
		iMcCbRljBgI();
		e0NCbJPyCeh(section2DPresentationSpec_0);
		DGnCbDTVGXP(section2DPresentationSpec_0);
	}

	public void QpmCbL9tHpZ(View view_0)
	{
		if (view_0 == null)
		{
			return;
		}
		ElementOwnerViewFilter filter = new ElementOwnerViewFilter(view_0.Id);
		IList<Element> list = new FilteredElementCollector(B4SCbveEkCr).WherePasses(filter).WhereElementIsNotElementType().ToElements();
		List<ElementId> list2 = new List<ElementId>();
		foreach (Element item in list)
		{
			if (item != null && item.IsValidObject && (item is CurveElement || item is FilledRegion || item is TextNote || item is Dimension || item is IndependentTag))
			{
				list2.Add(item.Id);
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		foreach (ElementId item2 in list2)
		{
			try
			{
				B4SCbveEkCr.Delete(item2);
			}
			catch
			{
			}
		}
	}

	public void mFaCbCEZHsE(ViewSection viewSection_0, XYZ xyz_0, Section2DScene section2DScene_0, Section2DPresentationSpec section2DPresentationSpec_0)
	{
		vHeCbi0PaGX(viewSection_0, xyz_0, section2DScene_0, section2DPresentationSpec_0);
	}

	public void vHeCbi0PaGX(View view_0, XYZ xyz_0, Section2DScene section2DScene_0, Section2DPresentationSpec section2DPresentationSpec_0)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		if (view_0 == null || section2DScene_0 == null)
		{
			return;
		}
		section2DPresentationSpec_0 = section2DPresentationSpec_0 ?? new Section2DPresentationSpec();
		e0NCbJPyCeh(section2DPresentationSpec_0);
		DGnCbDTVGXP(section2DPresentationSpec_0);
		QpmCbL9tHpZ(view_0);
		bool flag = view_0 is ViewDrafting;
		XYZ C6fRCnGMtmH = ((!flag) ? view_0.RightDirection.Normalize() : XYZ.BasisX);
		XYZ zZGRCsrfsmR = (flag ? XYZ.BasisY : view_0.UpDirection.Normalize());
		XYZ normal = ((!flag) ? view_0.ViewDirection.Normalize() : XYZ.BasisZ);
		if (!flag)
		{
			try
			{
				Plane plane = Plane.CreateByNormalAndOrigin(normal, xyz_0);
				SketchPlane sketchPlane = SketchPlane.Create(B4SCbveEkCr, plane);
				view_0.SketchPlane = sketchPlane;
			}
			catch
			{
			}
		}
		Func<double, double, XYZ> func = (double xMm, double yMm) => xyz_0 + C6fRCnGMtmH * (xMm / 304.8) + zZGRCsrfsmR * (yMm / 304.8);
		bool flag2 = !flag && section2DPresentationSpec_0.ConcreteMode == ConcreteEdgeMode.Use3DSectionCut;
		foreach (Section2DLineSegment line in section2DScene_0.Lines)
		{
			if (!flag2 || !NvaCbliEQ3R(line.Layer))
			{
				Point val = line.A;
				double x = val.X;
				val = line.A;
				XYZ xyz_1 = func(x, val.Y);
				val = line.B;
				double x2 = val.X;
				val = line.B;
				BErCbMQ0ZlH(view_0, xyz_1, func(x2, val.Y), line.Layer, line.Dashed);
			}
		}
		foreach (Section2DPolyline poly in section2DScene_0.Polys)
		{
			if (poly.Points != null && poly.Points.Count >= 2 && (!flag2 || !NvaCbliEQ3R(poly.Layer)))
			{
				for (int num = 0; num < poly.Points.Count - 1; num++)
				{
					Point val2 = poly.Points[num];
					Point val3 = poly.Points[num + 1];
					BErCbMQ0ZlH(view_0, func(val2.X, val2.Y), func(val3.X, val3.Y), poly.Layer, bool_0: false);
				}
			}
		}
		foreach (Section2DCircle circle in section2DScene_0.Circles)
		{
			whBCb9uMpBh(view_0, func, C6fRCnGMtmH, zZGRCsrfsmR, circle);
		}
		foreach (Section2DDimension dim in section2DScene_0.Dims)
		{
			VVJCbxNpAmw(view_0, func, C6fRCnGMtmH, zZGRCsrfsmR, dim);
		}
		foreach (Section2DText text in section2DScene_0.Texts)
		{
			NoXCbmo9pPf(view_0, func, text, section2DScene_0);
		}
		if (view_0 is ViewSection view_1)
		{
			wneCbeMZded(view_1, section2DScene_0);
		}
	}

	private static void wneCbeMZded(View view_0, Section2DScene section2DScene_0)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		if (view_0 == null || section2DScene_0 == null)
		{
			return;
		}
		try
		{
			double i0YRCUtJ7nx = -300.0;
			double DbsRCLvy1uQ = 300.0;
			double kvNRCCuN0fx = -300.0;
			double TUCRCiLa2cN = 300.0;
			Action<Point> action = (Point pt) =>
			{
				if (!(pt.X >= i0YRCUtJ7nx))
				{
					i0YRCUtJ7nx = pt.X;
				}
				if (!(pt.X <= DbsRCLvy1uQ))
				{
					DbsRCLvy1uQ = pt.X;
				}
				if (!(pt.Y >= kvNRCCuN0fx))
				{
					kvNRCCuN0fx = pt.Y;
				}
				if (pt.Y > TUCRCiLa2cN)
				{
					TUCRCiLa2cN = pt.Y;
				}
			};
			foreach (Section2DLineSegment line in section2DScene_0.Lines)
			{
				action(line.A);
				action(line.B);
			}
			foreach (Section2DPolyline poly in section2DScene_0.Polys)
			{
				foreach (Point point in poly.Points)
				{
					action(point);
				}
			}
			Point val;
			foreach (Section2DCircle circle in section2DScene_0.Circles)
			{
				val = circle.Center;
				double num = val.X - circle.Radius;
				val = circle.Center;
				action(new Point(num, val.Y - circle.Radius));
				val = circle.Center;
				double num2 = val.X + circle.Radius;
				val = circle.Center;
				action(new Point(num2, val.Y + circle.Radius));
			}
			foreach (Section2DDimension dim in section2DScene_0.Dims)
			{
				action(dim.P1);
				action(dim.P2);
				action(dim.LinePos);
			}
			foreach (Section2DText text in section2DScene_0.Texts)
			{
				double num3 = Math.Max(80.0, (double)(text.Text?.Length ?? 4) * text.Height * 0.62);
				val = text.Pos;
				double num4 = val.X - num3 * 0.6;
				val = text.Pos;
				action(new Point(num4, val.Y - text.Height * 1.2));
				val = text.Pos;
				double num5 = val.X + num3 * 0.6;
				val = text.Pos;
				action(new Point(num5, val.Y + text.Height * 1.2));
			}
			double num6 = 140.0;
			BoundingBoxXYZ cropBox = view_0.CropBox;
			if (cropBox != null)
			{
				double x = Math.Min(cropBox.Min.X, (i0YRCUtJ7nx - num6) / 304.8);
				double x2 = Math.Max(cropBox.Max.X, (DbsRCLvy1uQ + num6) / 304.8);
				double y = Math.Min(cropBox.Min.Y, (kvNRCCuN0fx - num6) / 304.8);
				double y2 = Math.Max(cropBox.Max.Y, (TUCRCiLa2cN + num6) / 304.8);
				cropBox.Min = new XYZ(x, y, cropBox.Min.Z);
				cropBox.Max = new XYZ(x2, y2, cropBox.Max.Z);
				view_0.CropBox = cropBox;
			}
		}
		catch
		{
		}
	}

	private static bool NvaCbliEQ3R(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return false;
		}
		if (!string.Equals(string_0, "THEP_BE_TONG", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(string_0, "THEP_BE_TONG_PHU", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void BErCbMQ0ZlH(View view_0, XYZ xyz_0, XYZ xyz_1, string string_0, bool bool_0)
	{
		if (!(xyz_0.DistanceTo(xyz_1) > 0.003))
		{
			return;
		}
		try
		{
			Line geometryCurve = Line.CreateBound(xyz_0, xyz_1);
			DetailCurve detailCurve = B4SCbveEkCr.Create.NewDetailCurve(view_0, geometryCurve);
			if (detailCurve != null)
			{
				GraphicsStyle graphicsStyle = cReCbPn4O88(string_0, bool_0);
				if (graphicsStyle != null)
				{
					detailCurve.LineStyle = graphicsStyle;
				}
			}
		}
		catch
		{
		}
	}

	private void whBCb9uMpBh(View view_0, Func<double, double, XYZ> func_0, XYZ xyz_0, XYZ xyz_1, Section2DCircle section2DCircle_0)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(0.012, section2DCircle_0.Radius / 304.8);
		Point center = section2DCircle_0.Center;
		double x = center.X;
		center = section2DCircle_0.Center;
		XYZ xYZ = func_0(x, center.Y);
		XYZ xYZ2 = xYZ - xyz_0 * num;
		XYZ xYZ3 = xYZ + xyz_0 * num;
		XYZ pointOnArc = xYZ + xyz_1 * num;
		XYZ pointOnArc2 = xYZ - xyz_1 * num;
		try
		{
			Arc arc = Arc.Create(xYZ2, xYZ3, pointOnArc);
			Arc arc2 = Arc.Create(xYZ3, xYZ2, pointOnArc2);
			if (!section2DCircle_0.Filled || KirCbh3NivT == null)
			{
				GraphicsStyle graphicsStyle = cReCbPn4O88(section2DCircle_0.Layer, bool_0: false);
				DetailCurve detailCurve = B4SCbveEkCr.Create.NewDetailCurve(view_0, arc);
				DetailCurve detailCurve2 = B4SCbveEkCr.Create.NewDetailCurve(view_0, arc2);
				if (graphicsStyle != null)
				{
					if (detailCurve != null)
					{
						detailCurve.LineStyle = graphicsStyle;
					}
					if (detailCurve2 != null)
					{
						detailCurve2.LineStyle = graphicsStyle;
					}
				}
				return;
			}
			CurveLoop curveLoop = new CurveLoop();
			curveLoop.Append(arc);
			curveLoop.Append(arc2);
			FilledRegion filledRegion = FilledRegion.Create(B4SCbveEkCr, ((Element)KirCbh3NivT).Id, view_0.Id, new List<CurveLoop> { curveLoop });
			if (filledRegion != null)
			{
				GraphicsStyle graphicsStyle2 = cReCbPn4O88(section2DCircle_0.Layer, bool_0: false);
				if (graphicsStyle2 != null)
				{
					filledRegion.SetLineStyleId(graphicsStyle2.Id);
				}
			}
		}
		catch
		{
		}
	}

	private void VVJCbxNpAmw(View view_0, Func<double, double, XYZ> func_0, XYZ xyz_0, XYZ xyz_1, Section2DDimension section2DDimension_0)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Point val = section2DDimension_0.P1;
			double x = val.X;
			val = section2DDimension_0.P1;
			XYZ xYZ = func_0(x, val.Y);
			val = section2DDimension_0.P2;
			double x2 = val.X;
			val = section2DDimension_0.P2;
			XYZ xYZ2 = func_0(x2, val.Y);
			val = section2DDimension_0.LinePos;
			double x3 = val.X;
			val = section2DDimension_0.LinePos;
			XYZ xYZ3 = func_0(x3, val.Y);
			XYZ xYZ4;
			Line line;
			if (section2DDimension_0.Vertical)
			{
				val = section2DDimension_0.P2;
				double y = val.Y;
				val = section2DDimension_0.P1;
				if (!(Math.Abs(y - val.Y) >= 1.0))
				{
					return;
				}
				val = section2DDimension_0.LinePos;
				double x4 = val.X;
				val = section2DDimension_0.P1;
				double x5 = val.X;
				val = section2DDimension_0.P2;
				double num = ((x4 < 0.5 * (x5 + val.X)) ? (-1.0) : 1.0);
				xYZ4 = xyz_0 * num;
				line = Line.CreateBound(xYZ3 - xyz_1 * 1.0, xYZ3 + xyz_1 * 1.0);
			}
			else
			{
				val = section2DDimension_0.P2;
				double x6 = val.X;
				val = section2DDimension_0.P1;
				if (!(Math.Abs(x6 - val.X) >= 1.0))
				{
					return;
				}
				val = section2DDimension_0.LinePos;
				double y2 = val.Y;
				val = section2DDimension_0.P1;
				double y3 = val.Y;
				val = section2DDimension_0.P2;
				double num2 = ((y2 < 0.5 * (y3 + val.Y)) ? (-1.0) : 1.0);
				xYZ4 = xyz_1 * num2;
				line = Line.CreateBound(xYZ3 - xyz_0 * 1.0, xYZ3 + xyz_0 * 1.0);
			}
			double num3 = 0.04;
			DetailCurve detailCurve = B4SCbveEkCr.Create.NewDetailCurve(view_0, Line.CreateBound(xYZ, xYZ + xYZ4 * num3));
			DetailCurve detailCurve2 = B4SCbveEkCr.Create.NewDetailCurve(view_0, Line.CreateBound(xYZ2, xYZ2 + xYZ4 * num3));
			if (detailCurve == null || detailCurve2 == null)
			{
				return;
			}
			if (bK9CbGn3gRI != null)
			{
				try
				{
					detailCurve.LineStyle = (Element)bK9CbGn3gRI;
				}
				catch
				{
				}
				try
				{
					detailCurve2.LineStyle = (Element)bK9CbGn3gRI;
				}
				catch
				{
				}
			}
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(detailCurve.GeometryCurve.Reference);
			referenceArray.Append(detailCurve2.GeometryCurve.Reference);
			Dimension dimension = ((ffNCbrVeAoB == null) ? B4SCbveEkCr.Create.NewDimension(view_0, line, referenceArray) : B4SCbveEkCr.Create.NewDimension(view_0, line, referenceArray, (DimensionType)ffNCbrVeAoB));
			if (dimension == null || string.IsNullOrWhiteSpace(section2DDimension_0.TextOverride))
			{
				return;
			}
			try
			{
				dimension.ValueOverride = section2DDimension_0.TextOverride;
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	private void NoXCbmo9pPf(View view_0, Func<double, double, XYZ> func_0, Section2DText section2DText_0, Section2DScene section2DScene_0)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrWhiteSpace(section2DText_0.Text))
		{
			return;
		}
		try
		{
			double num = ((section2DScene_0 != null && !(section2DScene_0.TextHeightModelMm <= 1.0)) ? section2DScene_0.TextHeightModelMm : 40.0);
			TextNoteType textNoteType;
			if (section2DText_0.Height <= num * 1.12 && !string.Equals(section2DText_0.Layer, "THEP_TRUC", StringComparison.OrdinalIgnoreCase))
			{
				textNoteType = (TextNoteType)(section2DText_0.Bold ? (gpBCbQRNiYc ?? TF4CbwdsvHR ?? TonCb6MwXTH) : (TF4CbwdsvHR ?? gpBCbQRNiYc ?? TonCb6MwXTH));
			}
			else
			{
				textNoteType = (TextNoteType)(TonCb6MwXTH ?? gpBCbQRNiYc ?? TF4CbwdsvHR);
			}
			if (textNoteType == null)
			{
				return;
			}
			HorizontalTextAlignment horizontalAlignment = HorizontalTextAlignment.Left;
			if (section2DText_0.Align != TextAlign.Center)
			{
				if (section2DText_0.Align == TextAlign.Right)
				{
					horizontalAlignment = HorizontalTextAlignment.Right;
				}
			}
			else
			{
				horizontalAlignment = HorizontalTextAlignment.Center;
			}
			TextNoteOptions textNoteOptions = new TextNoteOptions(textNoteType.Id)
			{
				HorizontalAlignment = horizontalAlignment,
				VerticalAlignment = VerticalTextAlignment.Middle
			};
			if (!(Math.Abs(section2DText_0.AngleDeg) <= 0.5))
			{
				textNoteOptions.Rotation = section2DText_0.AngleDeg * Math.PI / 180.0;
			}
			Point pos = section2DText_0.Pos;
			double x = pos.X;
			pos = section2DText_0.Pos;
			XYZ position = func_0(x, pos.Y);
			TextNote.Create(B4SCbveEkCr, view_0.Id, position, section2DText_0.Text, textNoteOptions);
		}
		catch
		{
		}
	}

	public ViewSheet hqACbjle6UL(IReadOnlyList<View> ireadOnlyList_0, ElementId elementId_0, string string_0, string string_1)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			return null;
		}
		ElementId elementId = elementId_0;
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			elementId = new FilteredElementCollector(B4SCbveEkCr).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().FirstElementId();
		}
		ViewSheet viewSheet = ViewSheet.Create(B4SCbveEkCr, elementId ?? ElementId.InvalidElementId);
		viewSheet.Name = ((!string.IsNullOrWhiteSpace(string_1)) ? string_1 : "CHI TIẾT MẶT CẮT KẾT CẤU 2D");
		string text = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0 : "KC-2D");
		for (int i = 1; i <= 99; i++)
		{
			string sheetNumber = ((i != 1) ? $"{text}-{i:D2}" : text);
			try
			{
				viewSheet.SheetNumber = sheetNumber;
			}
			catch
			{
				continue;
			}
			break;
		}
		B4SCbveEkCr.Regenerate();
		double num = 0.25;
		double num2 = 0.72;
		double num3 = 0.36;
		double num4 = 0.38;
		int num5 = 3;
		for (int j = 0; j < ireadOnlyList_0.Count; j++)
		{
			View view = ireadOnlyList_0[j];
			if (view != null && Viewport.CanAddViewToSheet(B4SCbveEkCr, viewSheet.Id, view.Id))
			{
				int num6 = j / num5;
				int num7 = j % num5;
				XYZ point = new XYZ(num + (double)num7 * num3, num2 - (double)num6 * num4, 0.0);
				try
				{
					Viewport.Create(B4SCbveEkCr, viewSheet.Id, view.Id, point);
				}
				catch
				{
				}
			}
		}
		return viewSheet;
	}

	public List<ViewSheet> KUmCbN65duj(IReadOnlyList<View> ireadOnlyList_0, IList<ElementId> ilist_0)
	{
		List<ViewSheet> list = new List<ViewSheet>();
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0 || ilist_0 == null)
		{
			return list;
		}
		List<ViewSheet> list2 = (from elementId_0 in ilist_0
			select B4SCbveEkCr.GetElement(elementId_0) as ViewSheet into s
			where s != null && !s.IsPlaceholder
			select s).ToList();
		if (list2.Count != 0)
		{
			ViewSheet viewSheet_ = list2[list2.Count - 1];
			int num = 0;
			int num2 = 0;
			ViewSheet viewSheet = list2[0];
			s3Sj2sRLqCjIT118Uyfa s3Sj2sRLqCjIT118Uyfa2 = new s3Sj2sRLqCjIT118Uyfa(B4SCbveEkCr, viewSheet);
			{
				foreach (View item in ireadOnlyList_0)
				{
					if (item == null || !item.IsValidObject)
					{
						continue;
					}
					bool flag = false;
					int num3 = 0;
					while (!flag && num3++ < 100 && Viewport.CanAddViewToSheet(B4SCbveEkCr, viewSheet.Id, item.Id))
					{
						Viewport viewport = null;
						try
						{
							viewport = Viewport.Create(B4SCbveEkCr, viewSheet.Id, item.Id, s3Sj2sRLqCjIT118Uyfa2.Center);
							B4SCbveEkCr.Regenerate();
						}
						catch
						{
							viewport = null;
						}
						if (viewport == null)
						{
							break;
						}
						Outline boxOutline = viewport.GetBoxOutline();
						double double_ = boxOutline.MaximumPoint.X - boxOutline.MinimumPoint.X;
						double double_2 = boxOutline.MaximumPoint.Y - boxOutline.MinimumPoint.Y;
						if (!s3Sj2sRLqCjIT118Uyfa2.lg9RLaCrRCF(double_, double_2, out var xyz_))
						{
							if (s3Sj2sRLqCjIT118Uyfa2.AllocCount != 0)
							{
								try
								{
									B4SCbveEkCr.Delete(viewport.Id);
								}
								catch
								{
								}
								num++;
								if (num >= list2.Count)
								{
									num2++;
									viewSheet = Yb8CbcZHW3r(viewSheet_, num2);
									if (viewSheet == null)
									{
										return list;
									}
									list2.Add(viewSheet);
								}
								else
								{
									viewSheet = list2[num];
								}
								s3Sj2sRLqCjIT118Uyfa2 = new s3Sj2sRLqCjIT118Uyfa(B4SCbveEkCr, viewSheet);
							}
							else
							{
								flag = true;
								s3Sj2sRLqCjIT118Uyfa2.aAJRLg8JjJF();
							}
						}
						else
						{
							try
							{
								viewport.SetBoxCenter(xyz_);
							}
							catch
							{
							}
							flag = true;
						}
					}
					if (flag && !list.Contains(viewSheet))
					{
						list.Add(viewSheet);
					}
				}
				return list;
			}
		}
		return list;
	}

	public ViewSheet Yb8CbcZHW3r(ViewSheet viewSheet_0, int int_0)
	{
		try
		{
			Element element = new FilteredElementCollector(B4SCbveEkCr, viewSheet_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().FirstElement();
			ElementId titleBlockTypeId = ((element != null) ? element.GetTypeId() : ElementId.InvalidElementId);
			ViewSheet viewSheet = ViewSheet.Create(B4SCbveEkCr, titleBlockTypeId);
			try
			{
				viewSheet.Name = viewSheet_0.Name;
			}
			catch
			{
			}
			string value = viewSheet_0.SheetNumber ?? "KC";
			for (int i = int_0; i < int_0 + 200; i++)
			{
				try
				{
					viewSheet.SheetNumber = $"{value}.{i}";
				}
				catch
				{
					continue;
				}
				break;
			}
			vCICbT6JAob(viewSheet_0, viewSheet);
			B4SCbveEkCr.Regenerate();
			Element element2 = new FilteredElementCollector(B4SCbveEkCr, viewSheet.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().FirstElement();
			if (element != null && element2 != null)
			{
				vCICbT6JAob(element, element2);
			}
			return viewSheet;
		}
		catch
		{
			return null;
		}
	}

	private static void vCICbT6JAob(Element element_2, Element element_3)
	{
		foreach (Parameter parameter3 in element_2.Parameters)
		{
			try
			{
				if (parameter3 == null || parameter3.IsReadOnly || parameter3.Definition == null || !parameter3.HasValue || (parameter3.Definition is InternalDefinition internalDefinition && (internalDefinition.BuiltInParameter == BuiltInParameter.SHEET_NUMBER || internalDefinition.BuiltInParameter == BuiltInParameter.SHEET_NAME || internalDefinition.BuiltInParameter == BuiltInParameter.VIEW_NAME)))
				{
					continue;
				}
				Parameter parameter2 = element_3.get_Parameter(parameter3.Definition);
				if (parameter2 != null && !parameter2.IsReadOnly && parameter2.StorageType == parameter3.StorageType)
				{
					switch (parameter3.StorageType)
					{
					case StorageType.ElementId:
						parameter2.Set(parameter3.AsElementId());
						break;
					case StorageType.Double:
						parameter2.Set(parameter3.AsDouble());
						break;
					case StorageType.Integer:
						parameter2.Set(parameter3.AsInteger());
						break;
					case StorageType.String:
						parameter2.Set(parameter3.AsString() ?? "");
						break;
					}
				}
			}
			catch
			{
			}
		}
	}

	private void hidCb3SlGPy()
	{
		Category category = B4SCbveEkCr.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		if (category == null)
		{
			return;
		}
		foreach (Category subCategory in category.SubCategories)
		{
			if (subCategory == null)
			{
				continue;
			}
			GraphicsStyle graphicsStyle = subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
			if (graphicsStyle != null && !string.IsNullOrWhiteSpace(subCategory.Name))
			{
				w9NCbBGv5ry[subCategory.Name] = graphicsStyle;
				if (subCategory.Name.IndexOf("Invisible", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					bK9CbGn3gRI = graphicsStyle;
				}
			}
		}
		SGLCbZnSiHf(category, "HT_2D_BeTong", new Color(30, 41, 59), 3);
		SGLCbZnSiHf(category, "HT_2D_NetManh", new Color(100, 116, 139), 1);
		SGLCbZnSiHf(category, "HT_2D_ThepChu", new Color(220, 38, 38), 5);
		SGLCbZnSiHf(category, "HT_2D_ThepDai", new Color(217, 119, 6), 2);
		SGLCbZnSiHf(category, "HT_2D_Dim", new Color(71, 85, 105), 1);
		SGLCbZnSiHf(category, "HT_2D_Truc", new Color(100, 116, 139), 1);
	}

	private void SGLCbZnSiHf(Category category_0, string string_0, Color color_0, int int_0)
	{
		try
		{
			Category category = ((!category_0.SubCategories.Contains(string_0)) ? B4SCbveEkCr.Settings.Categories.NewSubcategory(category_0, string_0) : category_0.SubCategories.get_Item(string_0));
			if (category != null)
			{
				category.LineColor = color_0;
				category.SetLineWeight(int_0, GraphicsStyleType.Projection);
				GraphicsStyle graphicsStyle = category.GetGraphicsStyle(GraphicsStyleType.Projection);
				if (graphicsStyle != null)
				{
					w9NCbBGv5ry[string_0] = graphicsStyle;
				}
			}
		}
		catch
		{
		}
	}

	private GraphicsStyle cReCbPn4O88(string string_0, bool bool_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.ToUpperInvariant();
			if (!text.Contains("THEP_CHINH"))
			{
				if (!text.Contains("THEP_DAI"))
				{
					if (!text.Contains("MANH"))
					{
						if (text.Contains("DIM") || text.Contains("GHI_CHU"))
						{
							if (w9NCbBGv5ry.TryGetValue("HT_2D_Dim", out var value))
							{
								return value;
							}
							return null;
						}
						if (!text.Contains("TRUC"))
						{
							if (w9NCbBGv5ry.TryGetValue("HT_2D_BeTong", out var value2))
							{
								return value2;
							}
							return null;
						}
						if (!w9NCbBGv5ry.TryGetValue("HT_2D_Truc", out var value3))
						{
							return null;
						}
						return value3;
					}
					if (!w9NCbBGv5ry.TryGetValue("HT_2D_NetManh", out var value4))
					{
						return null;
					}
					return value4;
				}
				if (w9NCbBGv5ry.TryGetValue("HT_2D_ThepDai", out var value5))
				{
					return value5;
				}
				return null;
			}
			if (!w9NCbBGv5ry.TryGetValue("HT_2D_ThepChu", out var value6))
			{
				return null;
			}
			return value6;
		}
		if (w9NCbBGv5ry.TryGetValue("HT_2D_BeTong", out var value7))
		{
			return value7;
		}
		return null;
	}

	private void iMcCbRljBgI()
	{
		try
		{
			List<FilledRegionType> source = new FilteredElementCollector(B4SCbveEkCr).OfClass(typeof(FilledRegionType)).Cast<FilledRegionType>().ToList();
			KirCbh3NivT = source.FirstOrDefault((FilledRegionType x) => string.Equals(x.Name, "HT_RebarDot_Solid", StringComparison.OrdinalIgnoreCase));
			if (KirCbh3NivT != null)
			{
				return;
			}
			FilledRegionType filledRegionType = source.FirstOrDefault();
			if (filledRegionType != null)
			{
				FillPatternElement fillPatternElement = new FilteredElementCollector(B4SCbveEkCr).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement fp) => fp.GetFillPattern().IsSolidFill);
				KirCbh3NivT = filledRegionType.Duplicate("HT_RebarDot_Solid") as FilledRegionType;
				if (KirCbh3NivT != null && fillPatternElement != null)
				{
					((FilledRegionType)KirCbh3NivT).ForegroundPatternId = fillPatternElement.Id;
					((FilledRegionType)KirCbh3NivT).ForegroundPatternColor = new Color(220, 38, 38);
					((FilledRegionType)KirCbh3NivT).IsMasking = true;
				}
			}
		}
		catch
		{
		}
	}

	private void e0NCbJPyCeh(Section2DPresentationSpec section2DPresentationSpec_0 = null)
	{
		try
		{
			double num = ((section2DPresentationSpec_0 != null && !(section2DPresentationSpec_0.TextHeightPaperMm <= 0.5)) ? section2DPresentationSpec_0.TextHeightPaperMm : 2.0);
			double num2 = ((section2DPresentationSpec_0 != null && !(section2DPresentationSpec_0.TitleHeightPaperMm <= 0.5)) ? section2DPresentationSpec_0.TitleHeightPaperMm : 2.5);
			string value = ((section2DPresentationSpec_0 != null && !string.IsNullOrWhiteSpace(section2DPresentationSpec_0.FontFamilyName)) ? section2DPresentationSpec_0.FontFamilyName : "Arial");
			List<TextNoteType> list = new FilteredElementCollector(B4SCbveEkCr).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().ToList();
			if (list.Count != 0)
			{
				string nQ5RC9qddVa = $"HT_2D_Text_{num:0.0}mm";
				TF4CbwdsvHR = list.FirstOrDefault((TextNoteType x) => string.Equals(x.Name, nQ5RC9qddVa, StringComparison.OrdinalIgnoreCase)) ?? (list[0].Duplicate(nQ5RC9qddVa) as TextNoteType);
				if (TF4CbwdsvHR != null)
				{
					TF4CbwdsvHR.get_Parameter(BuiltInParameter.TEXT_SIZE)?.Set(num / 304.8);
					TF4CbwdsvHR.get_Parameter(BuiltInParameter.TEXT_FONT)?.Set(value);
					TF4CbwdsvHR.get_Parameter(BuiltInParameter.TEXT_STYLE_BOLD)?.Set(0);
					TF4CbwdsvHR.get_Parameter(BuiltInParameter.TEXT_BACKGROUND)?.Set(1);
					TF4CbwdsvHR.get_Parameter(BuiltInParameter.TEXT_WIDTH_SCALE)?.Set(1.0);
					TF4CbwdsvHR.get_Parameter(BuiltInParameter.LEADER_OFFSET_SHEET)?.Set(0.0016404199475065617);
				}
				string N8CRCxko0wb = $"HT_2D_TextBold_{num:0.0}mm";
				gpBCbQRNiYc = list.FirstOrDefault((TextNoteType x) => string.Equals(x.Name, N8CRCxko0wb, StringComparison.OrdinalIgnoreCase)) ?? (list[0].Duplicate(N8CRCxko0wb) as TextNoteType);
				if (gpBCbQRNiYc != null)
				{
					gpBCbQRNiYc.get_Parameter(BuiltInParameter.TEXT_SIZE)?.Set(num / 304.8);
					gpBCbQRNiYc.get_Parameter(BuiltInParameter.TEXT_FONT)?.Set(value);
					gpBCbQRNiYc.get_Parameter(BuiltInParameter.TEXT_STYLE_BOLD)?.Set(1);
					gpBCbQRNiYc.get_Parameter(BuiltInParameter.TEXT_BACKGROUND)?.Set(1);
					gpBCbQRNiYc.get_Parameter(BuiltInParameter.TEXT_WIDTH_SCALE)?.Set(1.0);
					gpBCbQRNiYc.get_Parameter(BuiltInParameter.LEADER_OFFSET_SHEET)?.Set(0.0016404199475065617);
				}
				string htPRCmGTjBR = $"HT_2D_Title_{num2:0.0}mm";
				TonCb6MwXTH = list.FirstOrDefault((TextNoteType x) => string.Equals(x.Name, htPRCmGTjBR, StringComparison.OrdinalIgnoreCase)) ?? (list[0].Duplicate(htPRCmGTjBR) as TextNoteType);
				if (TonCb6MwXTH != null)
				{
					((Element)TonCb6MwXTH).get_Parameter(BuiltInParameter.TEXT_SIZE)?.Set(num2 / 304.8);
					((Element)TonCb6MwXTH).get_Parameter(BuiltInParameter.TEXT_FONT)?.Set(value);
					((Element)TonCb6MwXTH).get_Parameter(BuiltInParameter.TEXT_STYLE_BOLD)?.Set(1);
					((Element)TonCb6MwXTH).get_Parameter(BuiltInParameter.TEXT_BACKGROUND)?.Set(1);
					((Element)TonCb6MwXTH).get_Parameter(BuiltInParameter.TEXT_WIDTH_SCALE)?.Set(1.0);
				}
			}
		}
		catch
		{
		}
	}

	private void DGnCbDTVGXP(Section2DPresentationSpec section2DPresentationSpec_0 = null)
	{
		try
		{
			double num = ((section2DPresentationSpec_0 == null || section2DPresentationSpec_0.TextHeightPaperMm <= 0.5) ? 2.0 : section2DPresentationSpec_0.TextHeightPaperMm);
			string value = ((section2DPresentationSpec_0 == null || string.IsNullOrWhiteSpace(section2DPresentationSpec_0.FontFamilyName)) ? "Arial" : section2DPresentationSpec_0.FontFamilyName);
			List<DimensionType> list = (from DimensionType d in new FilteredElementCollector(B4SCbveEkCr).OfClass(typeof(DimensionType))
				where d.StyleType == DimensionStyleType.Linear && d.Name != d.FamilyName
				select d).ToList();
			if (list.Count == 0)
			{
				return;
			}
			string NL4RCNy4b4O = $"HT_2D_Dim_{num:0.0}mm";
			ffNCbrVeAoB = list.FirstOrDefault((DimensionType d) => string.Equals(d.Name, NL4RCNy4b4O, StringComparison.OrdinalIgnoreCase));
			if (ffNCbrVeAoB == null)
			{
				DimensionType dimensionType = list.OrderBy((DimensionType d) => (d.Name.IndexOf("HT", StringComparison.OrdinalIgnoreCase) < 0) ? 1 : 0).First();
				ffNCbrVeAoB = (dimensionType.Duplicate(NL4RCNy4b4O) as DimensionType) ?? dimensionType;
			}
			if (ffNCbrVeAoB != null)
			{
				((Element)ffNCbrVeAoB).get_Parameter(BuiltInParameter.TEXT_SIZE)?.Set(num / 304.8);
				((Element)ffNCbrVeAoB).get_Parameter(BuiltInParameter.TEXT_FONT)?.Set(value);
				((Element)ffNCbrVeAoB).get_Parameter(BuiltInParameter.TEXT_WIDTH_SCALE)?.Set(1.0);
			}
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private ViewSheet Lo8CbbVZExX(ElementId elementId_0)
	{
		return B4SCbveEkCr.GetElement(elementId_0) as ViewSheet;
	}

	internal static bool CTwDE3w4eggT2uSnQUSM()
	{
		return oss1tNw4iBW4LVbDxTGY == null;
	}
}

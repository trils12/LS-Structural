using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine.Ktv;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class WallSectionCanvas : FrameworkElement
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass37_0
	{
		public double i06BKVBnBu3;

		public double maGBKnMImJp;

		public double yupBKsu3npK;

		public Dictionary<string, int> Q0ABKHwrUm0;

		public Dictionary<string, (SectionPoint2D, SectionPoint2D)> edTBKU1LpXx;

		internal static _003C_003Ec__DisplayClass37_0 UroGKCIrftFJw8kYEXCQ;

		internal Point YYZBataSsjV(SectionPoint2D pt)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(i06BKVBnBu3 + pt.X * maGBKnMImJp, yupBKsu3npK - pt.Y * maGBKnMImJp);
		}

		internal void iGvBaz9D1my(SectionPoint2D a, SectionPoint2D b)
		{
			int num;
			if (!(a.X <= b.X))
			{
				num = 1;
				goto IL_0014;
			}
			if (Math.Abs(a.X - b.X) >= 0.001)
			{
				num = 0;
			}
			else
			{
				num = ((a.Y > b.Y) ? 1 : 0);
				if (num != 0)
				{
					goto IL_0014;
				}
			}
			SectionPoint2D sectionPoint2D2 = a;
			goto IL_0015;
			IL_0014:
			sectionPoint2D2 = b;
			goto IL_0015;
			IL_0015:
			SectionPoint2D item = sectionPoint2D2;
			SectionPoint2D item2 = ((num != 0) ? a : b);
			string key = $"{Math.Round(item.X, 1)}_{Math.Round(item.Y, 1)}_{Math.Round(item2.X, 1)}_{Math.Round(item2.Y, 1)}";
			if (!Q0ABKHwrUm0.ContainsKey(key))
			{
				Q0ABKHwrUm0[key] = 1;
				edTBKU1LpXx[key] = (item, item2);
			}
			else
			{
				Q0ABKHwrUm0[key]++;
			}
		}

		internal static bool iQYU8dIrI0un1cOO8TcK()
		{
			return UroGKCIrftFJw8kYEXCQ == null;
		}
	}

	private readonly VisualCollection WDXjzo1D9hk;

	private readonly DrawingVisual dixjzkWdt8Z;

	private KtvCanvasMode QZvjzAhd2tm;

	private WallSectionGeometry F2djzFBQo1d = new WallSectionGeometry();

	private MeshedSectionData? k5ojzYLPh9n;

	private List<InteractionPoint>? c8bjzdGuc0n;

	private List<InteractionPoint>? P0PjzpgIsrK;

	private List<SectionTriangle>? VBwjztCcGUR;

	private PierForceDemand? YKQjzzYIN7J;

	private double? LFoNVV7mN6p;

	private double? CnQNVnefVIb;

	private InteractionSurfaceMesh? REgNVsLl9MC;

	private (List<InteractionPoint>, List<InteractionPoint>, List<InteractionPoint>)? iKONVHxiEFo;

	private SectionStrainAnalysisResult? ybKNVUFf37d;

	private double FOZNVLwT0Qa = 1.0;

	private double NRKNVCSjPCr;

	private double HErNViy1kmA;

	private double sWkNVe3YAs6 = 35.0;

	private double HKZNVly1ivl = 25.0;

	private bool rNNNVMnCgcR;

	private bool nUvNV9c6TFE;

	private Point eXONVxH5P2F;

	private bool hKENVmgrC3I = true;

	internal static object KL7Ax967zHPHOeRIIqlF;

	protected override int VisualChildrenCount => WDXjzo1D9hk.Count;

	public WallSectionCanvas()
	{
		WDXjzo1D9hk = new VisualCollection(this);
		dixjzkWdt8Z = new DrawingVisual();
		WDXjzo1D9hk.Add(dixjzkWdt8Z);
		ClipToBounds = true;
		Focusable = true;
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			Render();
		};
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		base.OnMouseWheel(e);
		double num = ((e.Delta <= 0) ? 0.85 : 1.15);
		FOZNVLwT0Qa = Math.Max(0.15, Math.Min(25.0, FOZNVLwT0Qa * num));
		Render();
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		if (e.ClickCount != 2)
		{
			eXONVxH5P2F = e.GetPosition(this);
			if (e.ChangedButton != MouseButton.Left || QZvjzAhd2tm != KtvCanvasMode.Diagram3D)
			{
				if (e.ChangedButton == MouseButton.Right || e.ChangedButton == MouseButton.Middle || (e.ChangedButton == MouseButton.Left && QZvjzAhd2tm != KtvCanvasMode.Diagram3D && Keyboard.IsKeyDown((Key)18)))
				{
					nUvNV9c6TFE = true;
					CaptureMouse();
					Cursor = Cursors.Hand;
				}
			}
			else
			{
				rNNNVMnCgcR = true;
				CaptureMouse();
				Cursor = Cursors.SizeAll;
			}
		}
		else
		{
			vxYjzhfsyQk();
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		Point position = e.GetPosition(this);
		double num = position.X - eXONVxH5P2F.X;
		double num2 = position.Y - eXONVxH5P2F.Y;
		if (!rNNNVMnCgcR)
		{
			if (nUvNV9c6TFE)
			{
				NRKNVCSjPCr += num;
				HErNViy1kmA += num2;
				eXONVxH5P2F = position;
				Render();
			}
		}
		else
		{
			sWkNVe3YAs6 = (sWkNVe3YAs6 + num * 0.6) % 360.0;
			HKZNVly1ivl = Math.Max(-85.0, Math.Min(85.0, HKZNVly1ivl - num2 * 0.5));
			eXONVxH5P2F = position;
			Render();
		}
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		base.OnMouseUp(e);
		if (rNNNVMnCgcR || nUvNV9c6TFE)
		{
			rNNNVMnCgcR = false;
			nUvNV9c6TFE = false;
			ReleaseMouseCapture();
			Cursor = Cursors.Arrow;
		}
	}

	public void vxYjzhfsyQk()
	{
		FOZNVLwT0Qa = 1.0;
		NRKNVCSjPCr = 0.0;
		HErNViy1kmA = 0.0;
		sWkNVe3YAs6 = 35.0;
		HKZNVly1ivl = 25.0;
		Render();
	}

	protected override Visual GetVisualChild(int index)
	{
		return WDXjzo1D9hk[index];
	}

	public void OB6jzwqkjq8(KtvCanvasMode ktvCanvasMode_1)
	{
		QZvjzAhd2tm = ktvCanvasMode_1;
		Render();
	}

	public void W2HjzQS8p53(WallSectionGeometry p, MeshedSectionData? meshedSectionData_1, List<InteractionPoint>? slice, List<InteractionPoint>? horizontalSlice, PierForceDemand? q26oFGNj9C8HLK93aqG7_1, List<SectionTriangle>? compTriangles = null, double? nullable_3 = null, double? nullable_4 = null, InteractionSurfaceMesh? interactionSurfaceMesh_1 = null, (List<InteractionPoint>, List<InteractionPoint>, List<InteractionPoint>)? nullable_5 = null, SectionStrainAnalysisResult? sectionStrainAnalysisResult_1 = null)
	{
		F2djzFBQo1d = p;
		k5ojzYLPh9n = meshedSectionData_1;
		c8bjzdGuc0n = slice;
		P0PjzpgIsrK = horizontalSlice;
		YKQjzzYIN7J = q26oFGNj9C8HLK93aqG7_1;
		VBwjztCcGUR = compTriangles;
		LFoNVV7mN6p = nullable_3;
		CnQNVnefVIb = nullable_4;
		REgNVsLl9MC = interactionSurfaceMesh_1;
		iKONVHxiEFo = nullable_5;
		ybKNVUFf37d = sectionStrainAnalysisResult_1;
		Render();
	}

	public void VvJjz6ISswk(double double_5)
	{
		FOZNVLwT0Qa = double_5;
		Render();
	}

	public void wObjzrsUb0s()
	{
		hKENVmgrC3I = !hKENVmgrC3I;
		Render();
	}

	public void Render()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (!(ActualWidth >= 10.0) || ActualHeight < 10.0)
		{
			return;
		}
		using DrawingContext drawingContext = dixjzkWdt8Z.RenderOpen();
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		drawingContext.DrawRectangle(new SolidColorBrush(Color.FromRgb(10, 12, 16)), null, new Rect(0.0, 0.0, actualWidth, actualHeight));
		if (QZvjzAhd2tm != KtvCanvasMode.PmDiagram)
		{
			if (QZvjzAhd2tm != KtvCanvasMode.SliceMxMy)
			{
				if (QZvjzAhd2tm != KtvCanvasMode.Diagram3D)
				{
					if (QZvjzAhd2tm != KtvCanvasMode.StressStrainContour)
					{
						oaKjzXYqwCD(drawingContext, actualWidth, actualHeight, QZvjzAhd2tm == KtvCanvasMode.NeutralAxisZone);
					}
					else
					{
						jPLjzWYhrXM(drawingContext, actualWidth, actualHeight);
					}
				}
				else
				{
					TM4jzSe8Xum(drawingContext, actualWidth, actualHeight);
				}
			}
			else
			{
				wKrjzyuCaxk(drawingContext, actualWidth, actualHeight);
			}
		}
		else
		{
			yucjz0MBE2L(drawingContext, actualWidth, actualHeight);
		}
	}

	private void oaKjzXYqwCD(DrawingContext drawingContext_0, double double_5, double double_6, bool bool_3)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d62: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0887: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0962: Unknown result type (might be due to invalid IL or missing references)
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_099f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_118d: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac5: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass37_0 CS_0024_003C_003E8__locals53 = new _003C_003Ec__DisplayClass37_0();
		new Pen(new SolidColorBrush(Color.FromRgb(24, 28, 38)), 1.0);
		for (double num = 15.0; !(num >= double_5); num += 25.0)
		{
			for (double num2 = 15.0; num2 < double_6; num2 += 25.0)
			{
				drawingContext_0.DrawRectangle(new SolidColorBrush(Color.FromRgb(24, 28, 38)), null, new Rect(num, num2, 1.2, 1.2));
			}
		}
		if (k5ojzYLPh9n == null || k5ojzYLPh9n.Triangles.Count == 0)
		{
			return;
		}
		double num3 = ((F2djzFBQo1d.ShapeType == WallSectionShapeType.Shape401) ? F2djzFBQo1d.Lx : F2djzFBQo1d.RectL);
		double num4 = ((F2djzFBQo1d.ShapeType == WallSectionShapeType.Shape401) ? F2djzFBQo1d.Ly : F2djzFBQo1d.RectT);
		double num5 = Math.Min((double_5 - 160.0) / Math.Max(100.0, num3), (double_6 - 160.0) / Math.Max(100.0, num4));
		CS_0024_003C_003E8__locals53.maGBKnMImJp = num5 * FOZNVLwT0Qa;
		CS_0024_003C_003E8__locals53.i06BKVBnBu3 = double_5 / 2.0 + NRKNVCSjPCr;
		CS_0024_003C_003E8__locals53.yupBKsu3npK = double_6 / 2.0 + 10.0 + HErNViy1kmA;
		SolidColorBrush brush = new SolidColorBrush(Color.FromRgb(22, 27, 38));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(216, 222, 234)), 1.5);
		((Freezable)pen).Freeze();
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			foreach (SectionTriangle triangle in k5ojzYLPh9n.Triangles)
			{
				Point startPoint = CS_0024_003C_003E8__locals53.YYZBataSsjV(triangle.P1);
				Point point = CS_0024_003C_003E8__locals53.YYZBataSsjV(triangle.P2);
				Point point2 = CS_0024_003C_003E8__locals53.YYZBataSsjV(triangle.P3);
				streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
			}
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(brush, null, streamGeometry);
		CS_0024_003C_003E8__locals53.edTBKU1LpXx = new Dictionary<string, (SectionPoint2D, SectionPoint2D)>();
		CS_0024_003C_003E8__locals53.Q0ABKHwrUm0 = new Dictionary<string, int>();
		foreach (SectionTriangle triangle2 in k5ojzYLPh9n.Triangles)
		{
			CS_0024_003C_003E8__locals53.iGvBaz9D1my(triangle2.P1, triangle2.P2);
			CS_0024_003C_003E8__locals53.iGvBaz9D1my(triangle2.P2, triangle2.P3);
			CS_0024_003C_003E8__locals53.iGvBaz9D1my(triangle2.P3, triangle2.P1);
		}
		foreach (KeyValuePair<string, int> item3 in CS_0024_003C_003E8__locals53.Q0ABKHwrUm0)
		{
			if (item3.Value == 1)
			{
				(SectionPoint2D, SectionPoint2D) tuple = CS_0024_003C_003E8__locals53.edTBKU1LpXx[item3.Key];
				drawingContext_0.DrawLine(pen, CS_0024_003C_003E8__locals53.YYZBataSsjV(tuple.Item1), CS_0024_003C_003E8__locals53.YYZBataSsjV(tuple.Item2));
			}
		}
		double boundaryLengthLb = F2djzFBQo1d.BoundaryLengthLb;
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromArgb(28, 245, 158, 11));
		((Freezable)solidColorBrush).Freeze();
		if (F2djzFBQo1d.ShapeType == WallSectionShapeType.Shape401)
		{
			O1yjz2fGeNO(drawingContext_0, solidColorBrush, null, (SectionPoint2D pt) =>
			{
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals53.i06BKVBnBu3 + pt.X * CS_0024_003C_003E8__locals53.maGBKnMImJp, CS_0024_003C_003E8__locals53.yupBKsu3npK - pt.Y * CS_0024_003C_003E8__locals53.maGBKnMImJp);
			}, 0.0 - k5ojzYLPh9n.Centroid.X, 0.0 - k5ojzYLPh9n.Centroid.Y, F2djzFBQo1d.T1, boundaryLengthLb);
			O1yjz2fGeNO(drawingContext_0, solidColorBrush, null, (SectionPoint2D pt) =>
			{
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals53.i06BKVBnBu3 + pt.X * CS_0024_003C_003E8__locals53.maGBKnMImJp, CS_0024_003C_003E8__locals53.yupBKsu3npK - pt.Y * CS_0024_003C_003E8__locals53.maGBKnMImJp);
			}, 0.0 - k5ojzYLPh9n.Centroid.X, 0.0 - k5ojzYLPh9n.Centroid.Y + num4 - boundaryLengthLb, F2djzFBQo1d.T1, boundaryLengthLb);
			O1yjz2fGeNO(drawingContext_0, solidColorBrush, null, (SectionPoint2D pt) =>
			{
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals53.i06BKVBnBu3 + pt.X * CS_0024_003C_003E8__locals53.maGBKnMImJp, CS_0024_003C_003E8__locals53.yupBKsu3npK - pt.Y * CS_0024_003C_003E8__locals53.maGBKnMImJp);
			}, 0.0 - k5ojzYLPh9n.Centroid.X + num3 - F2djzFBQo1d.T2, 0.0 - k5ojzYLPh9n.Centroid.Y, F2djzFBQo1d.T2, boundaryLengthLb);
			O1yjz2fGeNO(drawingContext_0, solidColorBrush, null, (SectionPoint2D pt) =>
			{
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals53.i06BKVBnBu3 + pt.X * CS_0024_003C_003E8__locals53.maGBKnMImJp, CS_0024_003C_003E8__locals53.yupBKsu3npK - pt.Y * CS_0024_003C_003E8__locals53.maGBKnMImJp);
			}, 0.0 - k5ojzYLPh9n.Centroid.X + num3 - F2djzFBQo1d.T2, 0.0 - k5ojzYLPh9n.Centroid.Y + num4 - boundaryLengthLb, F2djzFBQo1d.T2, boundaryLengthLb);
		}
		if (bool_3 && YKQjzzYIN7J != null)
		{
			double num6 = LFoNVV7mN6p.GetValueOrDefault();
			if (!LFoNVV7mN6p.HasValue)
			{
				double demandMx = YKQjzzYIN7J.DemandMx;
				double demandMy = YKQjzzYIN7J.DemandMy;
				if (!(Math.Sqrt(demandMx * demandMx + demandMy * demandMy) <= 0.0001))
				{
					num6 = Math.Atan2(demandMy, demandMx) * 180.0 / Math.PI;
					if (num6 < 0.0)
					{
						num6 += 360.0;
					}
				}
			}
			double num7 = num6 * Math.PI / 180.0;
			double num8 = Math.Cos(num7);
			double num9 = Math.Sin(num7);
			double num10 = double.MinValue;
			double num11 = double.MaxValue;
			foreach (SectionTriangle triangle3 in k5ojzYLPh9n.Triangles)
			{
				double num12 = triangle3.P1.X * num8 + triangle3.P1.Y * num9;
				double num13 = triangle3.P2.X * num8 + triangle3.P2.Y * num9;
				double num14 = triangle3.P3.X * num8 + triangle3.P3.Y * num9;
				if (!(num12 <= num10))
				{
					num10 = num12;
				}
				if (!(num13 <= num10))
				{
					num10 = num13;
				}
				if (!(num14 <= num10))
				{
					num10 = num14;
				}
				if (!(num12 >= num11))
				{
					num11 = num12;
				}
				if (!(num13 >= num11))
				{
					num11 = num13;
				}
				if (num14 < num11)
				{
					num11 = num14;
				}
			}
			double num15 = Math.Max(100.0, num10 - num11);
			double num16 = CnQNVnefVIb ?? Math.Min(num15 * 0.95, Math.Max(num15 * 0.05, num15 * 0.35));
			List<SectionTriangle> list = VBwjztCcGUR ?? TriangleClipper.PPGNmJH5LXO(k5ojzYLPh9n.Triangles, num8, num9, 0.0 - (num10 - num16));
			if (list.Count > 0)
			{
				SolidColorBrush brush2 = new SolidColorBrush(Color.FromArgb(140, 34, 197, 94));
				Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(74, 222, 128)), 1.8);
				((Freezable)pen2).Freeze();
				StreamGeometry streamGeometry2 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
				{
					foreach (SectionTriangle item4 in list)
					{
						streamGeometryContext2.BeginFigure(CS_0024_003C_003E8__locals53.YYZBataSsjV(item4.P1), isFilled: true, isClosed: true);
						streamGeometryContext2.LineTo(CS_0024_003C_003E8__locals53.YYZBataSsjV(item4.P2), isStroked: true, isSmoothJoin: false);
						streamGeometryContext2.LineTo(CS_0024_003C_003E8__locals53.YYZBataSsjV(item4.P3), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry2).Freeze();
				drawingContext_0.DrawGeometry(brush2, null, streamGeometry2);
				drawingContext_0.PushClip(streamGeometry2);
				Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(170, 134, 239, 172)), 1.2);
				((Freezable)pen3).Freeze();
				double num17 = Math.Max(double_5, double_6) * 3.0;
				for (double num18 = 0.0 - num17; num18 < num17; num18 += 15.0)
				{
					drawingContext_0.DrawLine(pen3, new Point(num18, 0.0), new Point(num18 + double_6 * 2.0, double_6 * 2.0));
				}
				drawingContext_0.Pop();
				Dictionary<string, (SectionPoint2D, SectionPoint2D)> CfaBKL5W9XQ = new Dictionary<string, (SectionPoint2D, SectionPoint2D)>();
				foreach (SectionTriangle item5 in list)
				{
					IvDjz7DbIPB(item5.P1, item5.P2);
					IvDjz7DbIPB(item5.P2, item5.P3);
					IvDjz7DbIPB(item5.P3, item5.P1);
					void IvDjz7DbIPB(SectionPoint2D sectionPoint2D_0, SectionPoint2D sectionPoint2D_1)
					{
						SectionPoint2D item = sectionPoint2D_0;
						SectionPoint2D item2 = sectionPoint2D_1;
						if (!(sectionPoint2D_0.X <= sectionPoint2D_1.X) || (Math.Abs(sectionPoint2D_0.X - sectionPoint2D_1.X) < 0.05 && sectionPoint2D_0.Y > sectionPoint2D_1.Y))
						{
							item = sectionPoint2D_1;
							item2 = sectionPoint2D_0;
						}
						string key = string.Format(CultureInfo.InvariantCulture, "{0:F1}_{1:F1}_{2:F1}_{3:F1}", item.X, item.Y, item2.X, item2.Y);
						if (CfaBKL5W9XQ.ContainsKey(key))
						{
							CfaBKL5W9XQ.Remove(key);
						}
						else
						{
							CfaBKL5W9XQ.Add(key, (item, item2));
						}
					}
				}
				foreach (var value in CfaBKL5W9XQ.Values)
				{
					drawingContext_0.DrawLine(pen2, CS_0024_003C_003E8__locals53.YYZBataSsjV(value.Item1), CS_0024_003C_003E8__locals53.YYZBataSsjV(value.Item2));
				}
			}
			Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 2.2);
			pen4.DashStyle = new DashStyle(new double[2] { 8.0, 4.0 }, 0.0);
			((Freezable)pen4).Freeze();
			double num19 = num10 - num16;
			double num20 = num19 * num8;
			double num21 = num19 * num9;
			double num22 = 0.0 - num9;
			double num23 = num8;
			double num24 = Math.Max(num3, num4) * 0.85 + 160.0;
			Point point3 = CS_0024_003C_003E8__locals53.YYZBataSsjV(new SectionPoint2D(num20 - num22 * num24, num21 - num23 * num24));
			Point point4 = CS_0024_003C_003E8__locals53.YYZBataSsjV(new SectionPoint2D(num20 + num22 * num24, num21 + num23 * num24));
			drawingContext_0.DrawLine(pen4, point3, point4);
			Typeface typeface = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
			FormattedText formattedText = new FormattedText($"NA: ε=0 (c = {num16:F0} mm · θ = {num6:F1}°)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 11.0, new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.25);
			drawingContext_0.DrawRectangle(new SolidColorBrush(Color.FromArgb(220, 10, 14, 22)), new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 0.8), new Rect(point4.X + 4.0, point4.Y - 14.0, formattedText.Width + 8.0, formattedText.Height + 4.0));
			drawingContext_0.DrawText(formattedText, new Point(point4.X + 8.0, point4.Y - 12.0));
			Pen pen5 = new Pen(new SolidColorBrush(Color.FromRgb(244, 63, 94)), 2.0);
			((Freezable)pen5).Freeze();
			double num25 = 70.0;
			Point point5 = CS_0024_003C_003E8__locals53.YYZBataSsjV(new SectionPoint2D(num20, num21));
			Point val = CS_0024_003C_003E8__locals53.YYZBataSsjV(new SectionPoint2D(num20 + num8 * (num25 / CS_0024_003C_003E8__locals53.maGBKnMImJp), num21 + num9 * (num25 / CS_0024_003C_003E8__locals53.maGBKnMImJp)));
			drawingContext_0.DrawLine(pen5, point5, val);
			double num26 = Math.PI / 6.0;
			double num27 = 11.0;
			double num28 = Math.Atan2(point5.Y - val.Y, point5.X - val.X);
			Point point6 = new Point(val.X + num27 * Math.Cos(num28 + num26), val.Y + num27 * Math.Sin(num28 + num26));
			Point point7 = new Point(val.X + num27 * Math.Cos(num28 - num26), val.Y + num27 * Math.Sin(num28 - num26));
			drawingContext_0.DrawLine(pen5, val, point6);
			drawingContext_0.DrawLine(pen5, val, point7);
			FormattedText formattedText2 = new FormattedText($"+φ ({num6:F1}°)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10.5, new SolidColorBrush(Color.FromRgb(244, 63, 94)), 1.25);
			drawingContext_0.DrawRectangle(new SolidColorBrush(Color.FromArgb(200, 10, 14, 22)), null, new Rect(val.X + 6.0, val.Y - 15.0, formattedText2.Width + 6.0, formattedText2.Height + 2.0));
			drawingContext_0.DrawText(formattedText2, new Point(val.X + 9.0, val.Y - 14.0));
		}
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(245, 158, 11));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromRgb(56, 189, 248));
		Pen pen6 = new Pen(Brushes.White, 0.8);
		((Freezable)pen6).Freeze();
		foreach (SectionRebarPoint rebar in k5ojzYLPh9n.Rebars)
		{
			Point center = CS_0024_003C_003E8__locals53.YYZBataSsjV(rebar.Coordinate);
			double num29 = Math.Max(2.5, rebar.Diameter / 2.0 * CS_0024_003C_003E8__locals53.maGBKnMImJp);
			SolidColorBrush brush3 = ((rebar.Group == RebarGroupType.GroupA) ? solidColorBrush2 : solidColorBrush3);
			drawingContext_0.DrawEllipse(brush3, pen6, center, num29, num29);
			drawingContext_0.DrawRectangle(Brushes.Black, null, new Rect(center.X - 0.5, center.Y - 0.5, 1.0, 1.0));
		}
		Pen pen7 = new Pen(new SolidColorBrush(Color.FromRgb(239, 68, 68)), 1.0);
		pen7.DashStyle = new DashStyle(new double[4] { 8.0, 4.0, 2.0, 4.0 }, 0.0);
		((Freezable)pen7).Freeze();
		Point center2 = CS_0024_003C_003E8__locals53.YYZBataSsjV(new SectionPoint2D(0.0, 0.0));
		drawingContext_0.DrawLine(pen7, new Point(center2.X - (num3 / 2.0 + 80.0) * CS_0024_003C_003E8__locals53.maGBKnMImJp, center2.Y), new Point(center2.X + (num3 / 2.0 + 80.0) * CS_0024_003C_003E8__locals53.maGBKnMImJp, center2.Y));
		drawingContext_0.DrawLine(pen7, new Point(center2.X, center2.Y - (num4 / 2.0 + 80.0) * CS_0024_003C_003E8__locals53.maGBKnMImJp), new Point(center2.X, center2.Y + (num4 / 2.0 + 80.0) * CS_0024_003C_003E8__locals53.maGBKnMImJp));
		drawingContext_0.DrawEllipse(null, pen7, center2, 6.0, 6.0);
		if (hKENVmgrC3I)
		{
			Pen pen8 = new Pen(new SolidColorBrush(Color.FromRgb(113, 125, 150)), 1.0);
			((Freezable)pen8).Freeze();
			SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(203, 213, 225));
			Point point_ = CS_0024_003C_003E8__locals53.YYZBataSsjV(new SectionPoint2D(0.0 - k5ojzYLPh9n.Centroid.X, 0.0 - k5ojzYLPh9n.Centroid.Y + num4));
			Point point_2 = CS_0024_003C_003E8__locals53.YYZBataSsjV(new SectionPoint2D(0.0 - k5ojzYLPh9n.Centroid.X + num3, 0.0 - k5ojzYLPh9n.Centroid.Y + num4));
			o32jzfHYHt8(drawingContext_0, pen8, brush_, point_, point_2, -45.0, $"{Math.Round(num3)}", bool_3: false);
			Point point_3 = CS_0024_003C_003E8__locals53.YYZBataSsjV(new SectionPoint2D(0.0 - k5ojzYLPh9n.Centroid.X, 0.0 - k5ojzYLPh9n.Centroid.Y));
			Point point_4 = CS_0024_003C_003E8__locals53.YYZBataSsjV(new SectionPoint2D(0.0 - k5ojzYLPh9n.Centroid.X, 0.0 - k5ojzYLPh9n.Centroid.Y + num4));
			o32jzfHYHt8(drawingContext_0, pen8, brush_, point_3, point_4, -45.0, $"{Math.Round(num4)}", bool_3: true);
		}
		JLwjzII0fgi(drawingContext_0, 45.0, double_6 - 45.0);
	}

	private void yucjz0MBE2L(DrawingContext drawingContext_0, double double_5, double double_6)
	{
		//IL_0c9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff7: Unknown result type (might be due to invalid IL or missing references)
		//IL_106c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_116a: Unknown result type (might be due to invalid IL or missing references)
		//IL_116f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1182: Unknown result type (might be due to invalid IL or missing references)
		//IL_1187: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_11dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_0850: Unknown result type (might be due to invalid IL or missing references)
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e0: Unknown result type (might be due to invalid IL or missing references)
		if (c8bjzdGuc0n == null || c8bjzdGuc0n.Count == 0 || YKQjzzYIN7J == null)
		{
			return;
		}
		Typeface typeface = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		Typeface typeface2 = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		SolidColorBrush foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240));
		double phiDirectionDeg = YKQjzzYIN7J.PhiDirectionDeg;
		FormattedText formattedText = new FormattedText("BIỂU ĐỒ TƯƠNG TÁC P-M 2 NHÁNH ĐỐI XỨNG (TCVN 5574:2018 · KCS KTV) — TỔ HỢP " + YKQjzzYIN7J.ComboName, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 12.0, foreground, 1.25);
		drawingContext_0.DrawText(formattedText, new Point(25.0, 20.0));
		FormattedText formattedText2 = new FormattedText($"Lát cắt theo phương góc uốn: Nhánh phải (+φ = {phiDirectionDeg:F1}°) · Nhánh trái (-φ = {(phiDirectionDeg + 180.0) % 360.0:F1}°)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10.0, new SolidColorBrush(Color.FromRgb(140, 150, 170)), 1.25);
		drawingContext_0.DrawText(formattedText2, new Point(25.0, 40.0));
		double fRQBKCT5dEt = double_5 / 2.0 + NRKNVCSjPCr;
		double gWTBKlLo4vE = double_6 / 2.0 + 20.0 + HErNViy1kmA;
		double QCEBKeRkU3W = Math.Max(50.0, (double_5 / 2.0 - 60.0) * FOZNVLwT0Qa);
		double Ci9BKM9yVHc = Math.Max(50.0, (double_6 - 110.0) * FOZNVLwT0Qa);
		List<InteractionPoint> item = c8bjzdGuc0n;
		List<InteractionPoint> list = new List<InteractionPoint>();
		if (!iKONVHxiEFo.HasValue)
		{
			foreach (InteractionPoint item2 in c8bjzdGuc0n)
			{
				list.Add(new InteractionPoint
				{
					N = item2.N,
					Mx = 0.0 - item2.Mx,
					My = 0.0 - item2.My,
					ThetaDeg = (item2.ThetaDeg + 180.0) % 360.0,
					NeutralAxisDepth = item2.NeutralAxisDepth
				});
			}
		}
		else
		{
			item = iKONVHxiEFo.Value.Item1;
			list = iKONVHxiEFo.Value.Item2;
		}
		double E8hBKifOYMk = 1000.0;
		double num = 5000.0;
		double pnsBK9DnIoj = -1000.0;
		foreach (InteractionPoint item3 in item)
		{
			if (!(item3.Mt <= E8hBKifOYMk))
			{
				E8hBKifOYMk = item3.Mt;
			}
			if (!(item3.N <= num))
			{
				num = item3.N;
			}
			if (item3.N < pnsBK9DnIoj)
			{
				pnsBK9DnIoj = item3.N;
			}
		}
		foreach (InteractionPoint item4 in list)
		{
			double num2 = Math.Abs((item4.Mt <= 0.0001) ? Math.Sqrt(item4.Mx * item4.Mx + item4.My * item4.My) : item4.Mt);
			if (!(num2 <= E8hBKifOYMk))
			{
				E8hBKifOYMk = num2;
			}
			if (!(item4.N <= num))
			{
				num = item4.N;
			}
			if (item4.N < pnsBK9DnIoj)
			{
				pnsBK9DnIoj = item4.N;
			}
		}
		if (!(Math.Abs(YKQjzzYIN7J.DemandMt) * 1.2 <= E8hBKifOYMk))
		{
			E8hBKifOYMk = Math.Abs(YKQjzzYIN7J.DemandMt) * 1.2;
		}
		if (!(YKQjzzYIN7J.DemandN * 1.15 <= num))
		{
			num = YKQjzzYIN7J.DemandN * 1.15;
		}
		if (YKQjzzYIN7J.DemandN < 0.0 && YKQjzzYIN7J.DemandN * 1.15 < pnsBK9DnIoj)
		{
			pnsBK9DnIoj = YKQjzzYIN7J.DemandN * 1.15;
		}
		E8hBKifOYMk *= 1.2;
		num *= 1.1;
		pnsBK9DnIoj *= 1.1;
		double L5XBKxDJOPj = Math.Max(100.0, num - pnsBK9DnIoj);
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(26, 32, 44)), 1.0);
		((Freezable)pen).Freeze();
		SolidColorBrush foreground2 = new SolidColorBrush(Color.FromRgb(140, 148, 170));
		double num3 = 1000.0;
		if (E8hBKifOYMk <= 25000.0)
		{
			if (E8hBKifOYMk <= 12000.0)
			{
				if (E8hBKifOYMk <= 6000.0)
				{
					num3 = ((!(E8hBKifOYMk <= 3000.0)) ? 1000.0 : 500.0);
				}
				else
				{
					num3 = 2000.0;
				}
			}
			else
			{
				num3 = 3000.0;
			}
		}
		else
		{
			num3 = 5000.0;
		}
		for (double num4 = 0.0 - E8hBKifOYMk; num4 <= E8hBKifOYMk + 0.001; num4 += num3)
		{
			if (Math.Abs(num4) >= 0.001)
			{
				Point point = z5pjzOkpu7Z(num4, num);
				Point point2 = z5pjzOkpu7Z(num4, pnsBK9DnIoj);
				drawingContext_0.DrawLine(pen, point, point2);
				FormattedText formattedText3 = new FormattedText($"{num4:0}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.0, foreground2, 1.25);
				drawingContext_0.DrawText(formattedText3, new Point(point2.X - formattedText3.Width / 2.0, point2.Y + 4.0));
			}
		}
		double num5 = 2000.0;
		if (L5XBKxDJOPj > 45000.0)
		{
			num5 = 10000.0;
		}
		else if (L5XBKxDJOPj <= 22000.0)
		{
			num5 = ((!(L5XBKxDJOPj <= 10000.0)) ? 2000.0 : 1000.0);
		}
		else
		{
			num5 = 5000.0;
		}
		for (double num6 = Math.Ceiling(pnsBK9DnIoj / num5) * num5; num6 <= num; num6 += num5)
		{
			Point point3 = z5pjzOkpu7Z(0.0 - E8hBKifOYMk, num6);
			Point point4 = z5pjzOkpu7Z(E8hBKifOYMk, num6);
			drawingContext_0.DrawLine(pen, point3, point4);
			FormattedText formattedText4 = new FormattedText($"{num6:0}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.0, foreground2, 1.25);
			drawingContext_0.DrawText(formattedText4, new Point(fRQBKCT5dEt - formattedText4.Width - 6.0, point3.Y - formattedText4.Height / 2.0));
		}
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(75, 85, 110)), 1.6);
		((Freezable)pen2).Freeze();
		drawingContext_0.DrawLine(pen2, z5pjzOkpu7Z(0.0, pnsBK9DnIoj), z5pjzOkpu7Z(0.0, num));
		drawingContext_0.DrawLine(pen2, z5pjzOkpu7Z(0.0 - E8hBKifOYMk, 0.0), z5pjzOkpu7Z(E8hBKifOYMk, 0.0));
		FormattedText formattedText5 = new FormattedText("N (+Nén / -Kéo)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 10.5, Brushes.White, 1.25);
		FormattedText formattedText6 = new FormattedText("Moment M (kNm)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 10.5, Brushes.White, 1.25);
		Point val = z5pjzOkpu7Z(0.0, num);
		Point val2 = z5pjzOkpu7Z(E8hBKifOYMk, 0.0);
		drawingContext_0.DrawText(formattedText5, new Point(val.X + 8.0, val.Y - 6.0));
		drawingContext_0.DrawText(formattedText6, new Point(val2.X + 8.0, val2.Y - 6.0));
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(z5pjzOkpu7Z(item[0].Mt, item[0].N), isFilled: true, isClosed: true);
			for (int i = 1; i < item.Count; i++)
			{
				streamGeometryContext.LineTo(z5pjzOkpu7Z(item[i].Mt, item[i].N), isStroked: true, isSmoothJoin: false);
			}
			for (int num7 = list.Count - 1; num7 >= 0; num7--)
			{
				double double_7 = 0.0 - Math.Abs((list[num7].Mt <= 0.0001) ? Math.Sqrt(list[num7].Mx * list[num7].Mx + list[num7].My * list[num7].My) : list[num7].Mt);
				streamGeometryContext.LineTo(z5pjzOkpu7Z(double_7, list[num7].N), isStroked: true, isSmoothJoin: false);
			}
		}
		((Freezable)streamGeometry).Freeze();
		SolidColorBrush brush = new SolidColorBrush(Color.FromArgb(28, 20, 125, 135));
		drawingContext_0.DrawGeometry(brush, null, streamGeometry);
		StreamGeometry streamGeometry2 = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
		{
			streamGeometryContext2.BeginFigure(z5pjzOkpu7Z(item[0].Mt, item[0].N), isFilled: false, isClosed: false);
			for (int j = 1; j < item.Count; j++)
			{
				streamGeometryContext2.LineTo(z5pjzOkpu7Z(item[j].Mt, item[j].N), isStroked: true, isSmoothJoin: false);
			}
		}
		((Freezable)streamGeometry2).Freeze();
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(34, 211, 238)), 2.2);
		((Freezable)pen3).Freeze();
		drawingContext_0.DrawGeometry(null, pen3, streamGeometry2);
		StreamGeometry streamGeometry3 = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
		{
			double double_8 = 0.0 - Math.Abs((list[0].Mt <= 0.0001) ? Math.Sqrt(list[0].Mx * list[0].Mx + list[0].My * list[0].My) : list[0].Mt);
			streamGeometryContext3.BeginFigure(z5pjzOkpu7Z(double_8, list[0].N), isFilled: false, isClosed: false);
			for (int k = 1; k < list.Count; k++)
			{
				double double_9 = 0.0 - Math.Abs((list[k].Mt <= 0.0001) ? Math.Sqrt(list[k].Mx * list[k].Mx + list[k].My * list[k].My) : list[k].Mt);
				streamGeometryContext3.LineTo(z5pjzOkpu7Z(double_9, list[k].N), isStroked: true, isSmoothJoin: false);
			}
		}
		((Freezable)streamGeometry3).Freeze();
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(192, 132, 252)), 2.2);
		((Freezable)pen4).Freeze();
		drawingContext_0.DrawGeometry(null, pen4, streamGeometry3);
		double demandN = YKQjzzYIN7J.DemandN;
		Pen pen5 = new Pen(new SolidColorBrush(Color.FromArgb(140, 250, 204, 21)), 1.2);
		pen5.DashStyle = new DashStyle(new double[2] { 4.0, 3.0 }, 0.0);
		((Freezable)pen5).Freeze();
		drawingContext_0.DrawLine(pen5, z5pjzOkpu7Z((0.0 - E8hBKifOYMk) * 0.9, demandN), z5pjzOkpu7Z(E8hBKifOYMk * 0.9, demandN));
		double demandMt = YKQjzzYIN7J.DemandMt;
		Point center = z5pjzOkpu7Z(demandMt, demandN);
		Point val3 = z5pjzOkpu7Z(YKQjzzYIN7J.CapacityMt, YKQjzzYIN7J.CapacityN);
		Point point5 = z5pjzOkpu7Z(0.0, 0.0);
		Pen pen6 = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.5);
		pen6.DashStyle = new DashStyle(new double[2] { 4.0, 3.0 }, 0.0);
		drawingContext_0.DrawLine(pen6, point5, val3);
		drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(250, 204, 21)), new Pen(Brushes.White, 1.5), center, 5.5, 5.5);
		SolidColorBrush solidColorBrush = ((YKQjzzYIN7J.CapacityFactor > 1.0) ? new SolidColorBrush(Color.FromRgb(239, 68, 68)) : new SolidColorBrush(Color.FromRgb(74, 222, 128)));
		drawingContext_0.DrawEllipse(solidColorBrush, null, val3, 4.5, 4.5);
		FormattedText formattedText7 = new FormattedText($"L(M={demandMt:F0}, N={demandN:F0})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10.5, Brushes.White, 1.25);
		drawingContext_0.DrawText(formattedText7, new Point(center.X + 8.0, center.Y - 6.0));
		FormattedText formattedText8 = new FormattedText($"C(M={YKQjzzYIN7J.CapacityMt:F0}, N={YKQjzzYIN7J.CapacityN:F0})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10.5, solidColorBrush, 1.25);
		drawingContext_0.DrawText(formattedText8, new Point(val3.X + 8.0, val3.Y - 6.0));
		double capacityFactor = YKQjzzYIN7J.CapacityFactor;
		string value = ((capacityFactor > 1.0) ? "VƯỢT" : "ĐẠT");
		SolidColorBrush solidColorBrush2 = ((capacityFactor > 1.0) ? new SolidColorBrush(Color.FromRgb(239, 68, 68)) : new SolidColorBrush(Color.FromRgb(74, 222, 128)));
		FormattedText formattedText9 = new FormattedText($"CF = {capacityFactor:F3} — {value}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 12.5, solidColorBrush2, 1.25);
		drawingContext_0.DrawRectangle(new SolidColorBrush(Color.FromArgb(200, 10, 14, 22)), new Pen(solidColorBrush2, 1.2), new Rect(double_5 - 200.0, 20.0, formattedText9.Width + 14.0, formattedText9.Height + 8.0));
		drawingContext_0.DrawText(formattedText9, new Point(double_5 - 193.0, 24.0));
		Point z5pjzOkpu7Z(double num9, double num11)
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			double num8 = fRQBKCT5dEt + num9 / E8hBKifOYMk * QCEBKeRkU3W;
			double num10 = gWTBKlLo4vE + Ci9BKM9yVHc / 2.0 - (num11 - pnsBK9DnIoj) / L5XBKxDJOPj * Ci9BKM9yVHc;
			return new Point(num8, num10);
		}
	}

	private void O1yjz2fGeNO(DrawingContext drawingContext_0, Brush brush_0, Pen pen_0, Func<SectionPoint2D, Point> func_0, double double_5, double double_6, double double_7, double double_8)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		Point startPoint = func_0(new SectionPoint2D(double_5, double_6));
		Point point = func_0(new SectionPoint2D(double_5 + double_7, double_6));
		Point point2 = func_0(new SectionPoint2D(double_5 + double_7, double_6 + double_8));
		Point point3 = func_0(new SectionPoint2D(double_5, double_6 + double_8));
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
			streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(brush_0, pen_0, streamGeometry);
	}

	private void o32jzfHYHt8(DrawingContext drawingContext_0, Pen pen_0, Brush brush_0, Point point_1, Point point_2, double double_5, string string_0, bool bool_3)
	{
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		double num = 5.0;
		Typeface typeface = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		FormattedText formattedText = new FormattedText(string_0, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10.0, brush_0, 1.25);
		if (bool_3)
		{
			double num2 = point_1.X + double_5;
			drawingContext_0.DrawLine(pen_0, new Point(point_1.X, point_1.Y), new Point(num2 + (double)((double_5 <= 0.0) ? (-6) : 6), point_1.Y));
			drawingContext_0.DrawLine(pen_0, new Point(point_2.X, point_2.Y), new Point(num2 + (double)((double_5 <= 0.0) ? (-6) : 6), point_2.Y));
			drawingContext_0.DrawLine(pen_0, new Point(num2, point_1.Y), new Point(num2, point_2.Y));
			drawingContext_0.DrawLine(pen_0, new Point(num2 - num, point_1.Y - num), new Point(num2 + num, point_1.Y + num));
			drawingContext_0.DrawLine(pen_0, new Point(num2 - num, point_2.Y - num), new Point(num2 + num, point_2.Y + num));
			drawingContext_0.DrawText(formattedText, new Point(num2 - formattedText.Width - 6.0, (point_1.Y + point_2.Y) / 2.0 - formattedText.Height / 2.0));
		}
		else
		{
			double num3 = point_1.Y + double_5;
			drawingContext_0.DrawLine(pen_0, new Point(point_1.X, point_1.Y), new Point(point_1.X, num3 + (double)((double_5 <= 0.0) ? (-6) : 6)));
			drawingContext_0.DrawLine(pen_0, new Point(point_2.X, point_2.Y), new Point(point_2.X, num3 + (double)((double_5 <= 0.0) ? (-6) : 6)));
			drawingContext_0.DrawLine(pen_0, new Point(point_1.X, num3), new Point(point_2.X, num3));
			drawingContext_0.DrawLine(pen_0, new Point(point_1.X - num, num3 - num), new Point(point_1.X + num, num3 + num));
			drawingContext_0.DrawLine(pen_0, new Point(point_2.X - num, num3 - num), new Point(point_2.X + num, num3 + num));
			drawingContext_0.DrawText(formattedText, new Point((point_1.X + point_2.X) / 2.0 - formattedText.Width / 2.0, num3 - formattedText.Height - 2.0));
		}
	}

	private void JLwjzII0fgi(DrawingContext drawingContext_0, double double_5, double double_6)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(239, 68, 68)), 1.8);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(34, 197, 94)), 1.8);
		((Freezable)pen).Freeze();
		((Freezable)pen2).Freeze();
		drawingContext_0.DrawLine(pen, new Point(double_5, double_6), new Point(double_5 + 35.0, double_6));
		drawingContext_0.DrawLine(pen2, new Point(double_5, double_6), new Point(double_5, double_6 - 35.0));
		Typeface typeface = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		FormattedText formattedText = new FormattedText("X", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, new SolidColorBrush(Color.FromRgb(239, 68, 68)), 1.25);
		FormattedText formattedText2 = new FormattedText("Y", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, new SolidColorBrush(Color.FromRgb(34, 197, 94)), 1.25);
		drawingContext_0.DrawText(formattedText, new Point(double_5 + 40.0, double_6 - 6.0));
		drawingContext_0.DrawText(formattedText2, new Point(double_5 - 5.0, double_6 - 48.0));
	}

	private void wKrjzyuCaxk(DrawingContext drawingContext_0, double double_5, double double_6)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_08df: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Unknown result type (might be due to invalid IL or missing references)
		//IL_0941: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		Typeface typeface = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		Typeface typeface2 = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		double value = YKQjzzYIN7J?.DemandN ?? 0.0;
		PierForceDemand? yKQjzzYIN7J = YKQjzzYIN7J;
		object obj;
		if (yKQjzzYIN7J == null)
		{
			obj = null;
		}
		else
		{
			obj = yKQjzzYIN7J.ComboName;
			if (obj != null)
			{
				goto IL_0068;
			}
		}
		obj = "CB";
		goto IL_0068;
		IL_0068:
		string value2 = (string)obj;
		SolidColorBrush foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240));
		FormattedText formattedText = new FormattedText($"MẶT BẰNG LÁT CẮT KHẢ NĂNG CHỊU UỐN Mx - My (N = {value:F0} kN | {value2})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 12.5, foreground, 1.25);
		drawingContext_0.DrawText(formattedText, new Point(25.0, 20.0));
		double num = 1200.0;
		if (P0PjzpgIsrK != null && P0PjzpgIsrK.Count > 0)
		{
			foreach (InteractionPoint item in P0PjzpgIsrK)
			{
				double num2 = Math.Abs(item.Mx);
				double num3 = Math.Abs(item.My);
				if (!(num2 <= num))
				{
					num = num2;
				}
				if (num3 > num)
				{
					num = num3;
				}
			}
		}
		if (YKQjzzYIN7J != null)
		{
			if (!(Math.Abs(YKQjzzYIN7J.DemandMx) * 1.2 <= num))
			{
				num = Math.Abs(YKQjzzYIN7J.DemandMx) * 1.2;
			}
			if (!(Math.Abs(YKQjzzYIN7J.DemandMy) * 1.2 <= num))
			{
				num = Math.Abs(YKQjzzYIN7J.DemandMy) * 1.2;
			}
		}
		num *= 1.25;
		double IWnBKmcx6yo = double_5 / 2.0 + NRKNVCSjPCr;
		double OCwBKNQTL5n = double_6 / 2.0 + 15.0 + HErNViy1kmA;
		double num4 = Math.Min(double_5 - 140.0, double_6 - 140.0) / 2.0;
		double KUNBKjY0Vri = num4 / num * FOZNVLwT0Qa;
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(30, 36, 48)), 1.0);
		((Freezable)pen).Freeze();
		SolidColorBrush foreground2 = new SolidColorBrush(Color.FromRgb(140, 150, 170));
		double num5 = 1000.0;
		if (num <= 20000.0)
		{
			if (num <= 8000.0)
			{
				if (num <= 4000.0)
				{
					num5 = ((!(num <= 1500.0)) ? 500.0 : 250.0);
				}
				else
				{
					num5 = 1000.0;
				}
			}
			else
			{
				num5 = 2000.0;
			}
		}
		else
		{
			num5 = 5000.0;
		}
		for (double num6 = num5; num6 <= num; num6 += num5)
		{
			double num7 = num6 * KUNBKjY0Vri;
			drawingContext_0.DrawEllipse(null, pen, new Point(IWnBKmcx6yo, OCwBKNQTL5n), num7, num7);
			FormattedText formattedText2 = new FormattedText($"{num6:0}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.0, foreground2, 1.25);
			drawingContext_0.DrawText(formattedText2, new Point(IWnBKmcx6yo + num7 + 3.0, OCwBKNQTL5n - 6.0));
		}
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(75, 85, 110)), 1.5);
		((Freezable)pen2).Freeze();
		drawingContext_0.DrawLine(pen2, new Point(IWnBKmcx6yo - num4 - 25.0, OCwBKNQTL5n), new Point(IWnBKmcx6yo + num4 + 25.0, OCwBKNQTL5n));
		drawingContext_0.DrawLine(pen2, new Point(IWnBKmcx6yo, OCwBKNQTL5n + num4 + 25.0), new Point(IWnBKmcx6yo, OCwBKNQTL5n - num4 - 25.0));
		FormattedText formattedText3 = new FormattedText("Mx (kNm)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 11.0, Brushes.White, 1.25);
		FormattedText formattedText4 = new FormattedText("My (kNm)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 11.0, Brushes.White, 1.25);
		drawingContext_0.DrawText(formattedText3, new Point(IWnBKmcx6yo + num4 + 32.0, OCwBKNQTL5n - 7.0));
		drawingContext_0.DrawText(formattedText4, new Point(IWnBKmcx6yo - 20.0, OCwBKNQTL5n - num4 - 42.0));
		if (P0PjzpgIsrK != null && P0PjzpgIsrK.Count > 2)
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(hrcjzqHvmFD(P0PjzpgIsrK[0].Mx, P0PjzpgIsrK[0].My), isFilled: true, isClosed: true);
				for (int i = 1; i < P0PjzpgIsrK.Count; i++)
				{
					streamGeometryContext.LineTo(hrcjzqHvmFD(P0PjzpgIsrK[i].Mx, P0PjzpgIsrK[i].My), isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry).Freeze();
			SolidColorBrush brush = new SolidColorBrush(Color.FromArgb(32, 20, 125, 135));
			Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(34, 211, 238)), 2.2);
			drawingContext_0.DrawGeometry(brush, pen3, streamGeometry);
		}
		if (YKQjzzYIN7J != null)
		{
			double demandMx = YKQjzzYIN7J.DemandMx;
			double demandMy = YKQjzzYIN7J.DemandMy;
			Math.Sqrt(demandMx * demandMx + demandMy * demandMy);
			Point center = hrcjzqHvmFD(demandMx, demandMy);
			double num8 = ((!(YKQjzzYIN7J.CapacityFactor <= 0.0001)) ? YKQjzzYIN7J.CapacityFactor : 1.0);
			double num9 = demandMx / num8;
			double num10 = demandMy / num8;
			Point val = hrcjzqHvmFD(num9, num10);
			Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(byte.MaxValue, 202, 40)), 1.5);
			pen4.DashStyle = new DashStyle(new double[2] { 4.0, 3.0 }, 0.0);
			drawingContext_0.DrawLine(pen4, new Point(IWnBKmcx6yo, OCwBKNQTL5n), val);
			drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(byte.MaxValue, 202, 40)), new Pen(Brushes.White, 1.5), center, 5.5, 5.5);
			SolidColorBrush solidColorBrush = ((!(YKQjzzYIN7J.CapacityFactor > 1.0)) ? new SolidColorBrush(Color.FromRgb(74, 222, 128)) : new SolidColorBrush(Color.FromRgb(239, 68, 68)));
			drawingContext_0.DrawEllipse(solidColorBrush, null, val, 4.5, 4.5);
			FormattedText formattedText5 = new FormattedText($"L(Mx={demandMx:F0}, My={demandMy:F0})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10.5, Brushes.White, 1.25);
			drawingContext_0.DrawText(formattedText5, new Point(center.X + 8.0, center.Y - 6.0));
			FormattedText formattedText6 = new FormattedText($"C(Mx={num9:F0}, My={num10:F0})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10.5, solidColorBrush, 1.25);
			drawingContext_0.DrawText(formattedText6, new Point(val.X + 8.0, val.Y - 6.0));
			double capacityFactor = YKQjzzYIN7J.CapacityFactor;
			string value3 = ((capacityFactor > 1.0) ? "VƯỢT" : "ĐẠT");
			SolidColorBrush foreground3 = ((capacityFactor > 1.0) ? new SolidColorBrush(Color.FromRgb(239, 68, 68)) : new SolidColorBrush(Color.FromRgb(74, 222, 128)));
			FormattedText formattedText7 = new FormattedText($"CF = {capacityFactor:F3} — {value3}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 12.0, foreground3, 1.25);
			drawingContext_0.DrawText(formattedText7, new Point(double_5 - 180.0, 22.0));
		}
		Point hrcjzqHvmFD(double num11, double num12)
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			return new Point(IWnBKmcx6yo + num11 * KUNBKjY0Vri, OCwBKNQTL5n - num12 * KUNBKjY0Vri);
		}
	}

	private void TM4jzSe8Xum(DrawingContext drawingContext_0, double double_5, double double_6)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_1543: Unknown result type (might be due to invalid IL or missing references)
		//IL_115f: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0900: Unknown result type (might be due to invalid IL or missing references)
		//IL_0905: Unknown result type (might be due to invalid IL or missing references)
		//IL_0931: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		//IL_099a: Unknown result type (might be due to invalid IL or missing references)
		//IL_119e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_104b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_1301: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		Typeface typeface = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		Typeface typeface2 = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		SolidColorBrush foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240));
		FormattedText formattedText = new FormattedText("BIỂU ĐỒ TƯƠNG TÁC 3D KHÔNG GIAN (N - Mx - My)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 12.5, foreground, 1.25);
		drawingContext_0.DrawText(formattedText, new Point(25.0, 20.0));
		FormattedText formattedText2 = new FormattedText("Mặt bao giới hạn 3 chiều phi tuyến · Phép chiếu trục đo Isometric · Biểu diễn Moment bậc I, bậc II (η) & MRd", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10.0, new SolidColorBrush(Color.FromRgb(140, 150, 170)), 1.25);
		drawingContext_0.DrawText(formattedText2, new Point(25.0, 42.0));
		double num = 15000.0;
		double num2 = -3000.0;
		double num3 = 2500.0;
		if (REgNVsLl9MC == null || REgNVsLl9MC.Meridians.Count <= 0)
		{
			if (c8bjzdGuc0n != null && c8bjzdGuc0n.Count > 0)
			{
				foreach (InteractionPoint item in c8bjzdGuc0n)
				{
					if (!(item.N <= num))
					{
						num = item.N;
					}
					if (!(item.N >= num2))
					{
						num2 = item.N;
					}
					if (item.Mt > num3)
					{
						num3 = item.Mt;
					}
				}
			}
		}
		else
		{
			num = REgNVsLl9MC.MaxN * 1.05;
			num2 = REgNVsLl9MC.MinN * 1.05;
			num3 = REgNVsLl9MC.MaxM * 1.15;
		}
		if (YKQjzzYIN7J != null)
		{
			if (!(YKQjzzYIN7J.DemandN * 1.15 <= num))
			{
				num = YKQjzzYIN7J.DemandN * 1.15;
			}
			if (!(YKQjzzYIN7J.DemandN >= 0.0) && YKQjzzYIN7J.DemandN * 1.15 < num2)
			{
				num2 = YKQjzzYIN7J.DemandN * 1.15;
			}
			double num4 = Math.Max(YKQjzzYIN7J.DemandMt, YKQjzzYIN7J.CapacityMt);
			if (!(num4 * 1.25 <= num3))
			{
				num3 = num4 * 1.25;
			}
		}
		double K6aBK3D6gLA = double_5 / 2.0 + NRKNVCSjPCr;
		double mVlBKPxNpvD = double_6 / 2.0 + 25.0 + HErNViy1kmA;
		double num5 = Math.Max(1000.0, num - num2);
		double LF3BKRXqx98 = (num + num2) / 2.0;
		double cj2BKJ49FSV = double_6 * 0.48 / num5 * FOZNVLwT0Qa;
		double hHgBKZ9h6lw = double_5 * 0.22 / Math.Max(10.0, num3) * FOZNVLwT0Qa;
		double num6 = sWkNVe3YAs6 * Math.PI / 180.0;
		double num7 = HKZNVly1ivl * Math.PI / 180.0;
		double c4YBKcxy3hY = Math.Cos(num6);
		double R0FBKTYeDJG = Math.Sin(num6);
		double uavBKDpAZ1V = Math.Cos(num7);
		double N9PBKbLZeC5 = Math.Sin(num7);
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(75, 85, 110)), 1.5);
		((Freezable)pen).Freeze();
		Point point = vnMjzg4yteq(0.0, 0.0, 0.0);
		Point point2 = vnMjzg4yteq(0.0, 0.0, num * 1.08);
		Point point3 = vnMjzg4yteq(0.0, 0.0, num2 * 1.08);
		Point point4 = vnMjzg4yteq(num3 * 1.15, 0.0, 0.0);
		Point point5 = vnMjzg4yteq(0.0, num3 * 1.15, 0.0);
		drawingContext_0.DrawLine(pen, point3, point2);
		drawingContext_0.DrawLine(pen, point, point4);
		drawingContext_0.DrawLine(pen, point, point5);
		FormattedText formattedText3 = new FormattedText("N (+Nén / -Kéo)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 11.0, Brushes.White, 1.25);
		FormattedText formattedText4 = new FormattedText("Mx (kNm)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 10.5, Brushes.White, 1.25);
		FormattedText formattedText5 = new FormattedText("My (kNm)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 10.5, Brushes.White, 1.25);
		drawingContext_0.DrawText(formattedText3, new Point(point2.X - 25.0, point2.Y - 18.0));
		drawingContext_0.DrawText(formattedText4, new Point(point4.X + 6.0, point4.Y - 6.0));
		drawingContext_0.DrawText(formattedText5, new Point(point5.X - 55.0, point5.Y - 6.0));
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(90, 34, 211, 238)), 1.2);
		((Freezable)pen2).Freeze();
		if (REgNVsLl9MC == null || REgNVsLl9MC.Rings.Count <= 0)
		{
			double num8 = ((F2djzFBQo1d.ShapeType == WallSectionShapeType.Shape401) ? 0.65 : 0.28);
			double[] array = new double[5]
			{
				num * 0.95,
				num * 0.7,
				num * 0.4,
				0.0,
				num2 * 0.7
			};
			foreach (double num9 in array)
			{
				double val = (num9 - num2) / num5;
				double num10 = num3 * Math.Sin(Math.PI * Math.Max(0.05, Math.Min(0.95, val)));
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					int num11 = 36;
					double num12 = Math.PI / 18.0;
					streamGeometryContext.BeginFigure(vnMjzg4yteq(num10 * Math.Cos(0.0), num10 * num8 * Math.Sin(0.0), num9), isFilled: true, isClosed: true);
					for (int j = 1; j <= num11; j++)
					{
						double num13 = (double)j * num12;
						streamGeometryContext.LineTo(vnMjzg4yteq(num10 * Math.Cos(num13), num10 * num8 * Math.Sin(num13), num9), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry).Freeze();
				drawingContext_0.DrawGeometry(null, pen2, streamGeometry);
			}
		}
		else
		{
			foreach (List<InteractionPoint> ring in REgNVsLl9MC.Rings)
			{
				if (ring.Count < 3)
				{
					continue;
				}
				StreamGeometry streamGeometry2 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
				{
					streamGeometryContext2.BeginFigure(vnMjzg4yteq(ring[0].Mx, ring[0].My, ring[0].N), isFilled: true, isClosed: true);
					for (int k = 1; k < ring.Count; k++)
					{
						streamGeometryContext2.LineTo(vnMjzg4yteq(ring[k].Mx, ring[k].My, ring[k].N), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry2).Freeze();
				drawingContext_0.DrawGeometry(null, pen2, streamGeometry2);
			}
			Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(50, 34, 211, 238)), 1.0);
			pen3.DashStyle = new DashStyle(new double[2] { 4.0, 3.0 }, 0.0);
			((Freezable)pen3).Freeze();
			foreach (List<InteractionPoint> meridian in REgNVsLl9MC.Meridians)
			{
				if (meridian.Count < 2)
				{
					continue;
				}
				StreamGeometry streamGeometry3 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
				{
					streamGeometryContext3.BeginFigure(vnMjzg4yteq(meridian[0].Mx, meridian[0].My, meridian[0].N), isFilled: false, isClosed: false);
					for (int l = 1; l < meridian.Count; l++)
					{
						streamGeometryContext3.LineTo(vnMjzg4yteq(meridian[l].Mx, meridian[l].My, meridian[l].N), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry3).Freeze();
				drawingContext_0.DrawGeometry(null, pen3, streamGeometry3);
			}
		}
		if (YKQjzzYIN7J != null)
		{
			double demandN = YKQjzzYIN7J.DemandN;
			if (P0PjzpgIsrK != null && P0PjzpgIsrK.Count > 2)
			{
				StreamGeometry streamGeometry4 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open())
				{
					streamGeometryContext4.BeginFigure(vnMjzg4yteq(P0PjzpgIsrK[0].Mx, P0PjzpgIsrK[0].My, demandN), isFilled: true, isClosed: true);
					for (int m = 1; m < P0PjzpgIsrK.Count; m++)
					{
						streamGeometryContext4.LineTo(vnMjzg4yteq(P0PjzpgIsrK[m].Mx, P0PjzpgIsrK[m].My, demandN), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry4).Freeze();
				Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 2.0);
				((Freezable)pen4).Freeze();
				drawingContext_0.DrawGeometry(new SolidColorBrush(Color.FromArgb(24, 250, 204, 21)), pen4, streamGeometry4);
			}
			double num14 = YKQjzzYIN7J.DemandMx_I;
			double num15 = YKQjzzYIN7J.DemandMy_I;
			if (!(Math.Abs(num14) >= 0.0001) && Math.Abs(num15) < 0.0001)
			{
				num14 = YKQjzzYIN7J.DemandMx / Math.Max(1.0, YKQjzzYIN7J.EtaX);
				num15 = YKQjzzYIN7J.DemandMy / Math.Max(1.0, YKQjzzYIN7J.EtaY);
			}
			Point val2 = vnMjzg4yteq(num14, num15, demandN);
			drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(250, 204, 21)), new Pen(Brushes.White, 1.5), val2, 5.5, 5.5);
			double demandMx = YKQjzzYIN7J.DemandMx;
			double demandMy = YKQjzzYIN7J.DemandMy;
			Point val3 = vnMjzg4yteq(demandMx, demandMy, demandN);
			drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(239, 68, 68)), new Pen(Brushes.White, 1.5), val3, 5.5, 5.5);
			if (!(YKQjzzYIN7J.EtaX <= 1.01) || Math.Abs(demandMx - num14) > 1.0 || Math.Abs(demandMy - num15) > 1.0)
			{
				Pen pen5 = new Pen(new SolidColorBrush(Color.FromRgb(249, 115, 22)), 1.8);
				pen5.DashStyle = new DashStyle(new double[2] { 3.0, 2.0 }, 0.0);
				((Freezable)pen5).Freeze();
				drawingContext_0.DrawLine(pen5, val2, val3);
			}
			Point val4 = vnMjzg4yteq(YKQjzzYIN7J.CapacityMx, YKQjzzYIN7J.CapacityMy, YKQjzzYIN7J.CapacityN);
			drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(34, 197, 94)), new Pen(Brushes.White, 1.5), val4, 5.5, 5.5);
			Point point6 = vnMjzg4yteq(0.0, 0.0, demandN);
			Pen pen6 = new Pen(new SolidColorBrush(Color.FromArgb(160, 250, 204, 21)), 1.2);
			pen6.DashStyle = new DashStyle(new double[2] { 4.0, 3.0 }, 0.0);
			((Freezable)pen6).Freeze();
			drawingContext_0.DrawLine(pen6, point6, val4);
			FormattedText formattedText6 = new FormattedText($"MI({num14:F0}, {num15:F0})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.25);
			FormattedText formattedText7 = new FormattedText($"MII({demandMx:F0}, {demandMy:F0})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, new SolidColorBrush(Color.FromRgb(239, 68, 68)), 1.25);
			FormattedText formattedText8 = new FormattedText($"MRd({YKQjzzYIN7J.CapacityMx:F0}, {YKQjzzYIN7J.CapacityMy:F0})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, new SolidColorBrush(Color.FromRgb(34, 197, 94)), 1.25);
			drawingContext_0.DrawText(formattedText6, new Point(val2.X + 8.0, val2.Y - 6.0));
			drawingContext_0.DrawText(formattedText7, new Point(val3.X + 8.0, val3.Y - 6.0));
			drawingContext_0.DrawText(formattedText8, new Point(val4.X + 8.0, val4.Y - 6.0));
			double num16 = double_5 - 240.0;
			double num17 = 22.0;
			drawingContext_0.DrawRectangle(new SolidColorBrush(Color.FromArgb(220, 10, 14, 22)), new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 1.0), new Rect(num16, num17, 220.0, 95.0));
			drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(250, 204, 21)), null, new Point(num16 + 15.0, 40.0), 4.5, 4.5);
			FormattedText formattedText9 = new FormattedText($"MI : Bậc I ban đầu ({Math.Round(Math.Sqrt(num14 * num14 + num15 * num15))} kNm)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, Brushes.White, 1.25);
			drawingContext_0.DrawText(formattedText9, new Point(num16 + 26.0, 33.0));
			drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(239, 68, 68)), null, new Point(num16 + 15.0, 62.0), 4.5, 4.5);
			FormattedText formattedText10 = new FormattedText($"MII: Bậc II (η={YKQjzzYIN7J.EtaX:F2} → {Math.Round(YKQjzzYIN7J.DemandMt)} kNm)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, Brushes.White, 1.25);
			drawingContext_0.DrawText(formattedText10, new Point(num16 + 26.0, 55.0));
			drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(34, 197, 94)), null, new Point(num16 + 15.0, 84.0), 4.5, 4.5);
			FormattedText formattedText11 = new FormattedText($"MRd: Khả năng kháng uốn ({Math.Round(YKQjzzYIN7J.CapacityMt)} kNm)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.5, Brushes.White, 1.25);
			drawingContext_0.DrawText(formattedText11, new Point(num16 + 26.0, 77.0));
			double capacityFactor = YKQjzzYIN7J.CapacityFactor;
			FormattedText formattedText12 = new FormattedText((!(capacityFactor <= 1.0)) ? $"CF = {capacityFactor:F3} (VƯỢT)" : $"CF = {capacityFactor:F3} (ĐẠT)", foreground: (capacityFactor > 1.0) ? new SolidColorBrush(Color.FromRgb(239, 68, 68)) : new SolidColorBrush(Color.FromRgb(74, 222, 128)), culture: CultureInfo.InvariantCulture, flowDirection: FlowDirection.LeftToRight, typeface: typeface2, emSize: 10.5, pixelsPerDip: 1.25);
			drawingContext_0.DrawText(formattedText12, new Point(num16 + 26.0, num17 + 76.0));
		}
		SolidColorBrush foreground2 = new SolidColorBrush(Color.FromArgb(170, 140, 150, 170));
		FormattedText formattedText13 = new FormattedText("Cuộn chuột: Zoom  •  Chuột trái kéo: Xoay 3D  •  Chuột phải kéo: Pan  •  Nhấp đúp: Reset", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 10.0, foreground2, 1.25);
		drawingContext_0.DrawText(formattedText13, new Point(25.0, double_6 - 25.0));
		Point vnMjzg4yteq(double num19, double num20, double num24)
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			double num18 = num19 * c4YBKcxy3hY - num20 * R0FBKTYeDJG;
			double num21 = num19 * R0FBKTYeDJG + num20 * c4YBKcxy3hY;
			double num22 = K6aBK3D6gLA + num18 * hHgBKZ9h6lw;
			double num23 = mVlBKPxNpvD - (num24 - LF3BKRXqx98) * cj2BKJ49FSV * uavBKDpAZ1V + num21 * hHgBKZ9h6lw * N9PBKbLZeC5;
			return new Point(num22, num23);
		}
	}

	private void jPLjzWYhrXM(DrawingContext drawingContext_0, double double_5, double double_6)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		Typeface typeface = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		Typeface typeface2 = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		SolidColorBrush foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240));
		PierForceDemand? yKQjzzYIN7J = YKQjzzYIN7J;
		object obj;
		if (yKQjzzYIN7J == null)
		{
			obj = null;
		}
		else
		{
			obj = yKQjzzYIN7J.ComboName;
			if (obj != null)
			{
				goto IL_0075;
			}
		}
		obj = "CB";
		goto IL_0075;
		IL_0075:
		FormattedText formattedText = new FormattedText("TRƯỜNG BIẾN DẠNG & ỨNG SUẤT PHI TUYẾN (TCVN 5574:2018) — TỔ HỢP " + (string?)obj, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 12.0, foreground, 1.25);
		drawingContext_0.DrawText(formattedText, new Point(25.0, 18.0));
		if (k5ojzYLPh9n == null || k5ojzYLPh9n.Triangles.Count == 0 || ybKNVUFf37d == null)
		{
			FormattedText formattedText2 = new FormattedText("Đang tính toán trường biến dạng & ứng suất...", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 11.0, Brushes.Gray, 1.25);
			drawingContext_0.DrawText(formattedText2, new Point(double_5 / 2.0 - 150.0, double_6 / 2.0));
			return;
		}
		double num = (double_5 - 60.0) / 2.0;
		double double_7 = double_6 - 140.0;
		hFPjz877o44(drawingContext_0, 25.0, 45.0, num, double_7, ybKNVUFf37d);
		yUqjz56IxfK(drawingContext_0, 35.0 + num, 45.0, num, double_7, ybKNVUFf37d);
		OAljzuysyET(drawingContext_0, 25.0, double_6 - 92.0, double_5 - 50.0, 84.0);
	}

	private void hFPjz877o44(DrawingContext drawingContext_0, double double_5, double double_6, double double_7, double double_8, SectionStrainAnalysisResult sectionStrainAnalysisResult_1)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		Typeface typeface = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		Typeface typeface2 = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		FormattedText formattedText = new FormattedText("1. Biểu Đồ Phân Bố Biến Dạng ε(x, y)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 11.0, new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.25);
		drawingContext_0.DrawText(formattedText, new Point(double_5 + 10.0, double_6 + 5.0));
		double num = ((F2djzFBQo1d.ShapeType != WallSectionShapeType.Shape401) ? F2djzFBQo1d.RectL : F2djzFBQo1d.Lx);
		double val = ((F2djzFBQo1d.ShapeType == WallSectionShapeType.Shape401) ? F2djzFBQo1d.Ly : F2djzFBQo1d.RectT);
		double XPvBKBreDq7 = Math.Min((double_7 - 90.0) / Math.Max(100.0, num), (double_8 - 50.0) / Math.Max(100.0, val)) * FOZNVLwT0Qa;
		double tRvBKvrLDnS = double_5 + (double_7 - 60.0) / 2.0 + NRKNVCSjPCr;
		double fY6BKG5NHaJ = double_6 + double_8 / 2.0 + 10.0 + HErNViy1kmA;
		double LJrBKhJhpmm = 0.0035;
		foreach (var concreteCell in sectionStrainAnalysisResult_1.ConcreteCells)
		{
			Point startPoint = W9tjzaf2vYn(concreteCell.Triangle.P1);
			Point point = W9tjzaf2vYn(concreteCell.Triangle.P2);
			Point point2 = W9tjzaf2vYn(concreteCell.Triangle.P3);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			SolidColorBrush brush = new SolidColorBrush(x1WjzK0UgVv(concreteCell.Strain));
			drawingContext_0.DrawGeometry(brush, null, streamGeometry);
		}
		double num2 = sectionStrainAnalysisResult_1.ThetaDeg * Math.PI / 180.0;
		double num3 = Math.Cos(num2);
		double num4 = Math.Sin(num2);
		double num5 = double.MinValue;
		foreach (SectionTriangle triangle in k5ojzYLPh9n.Triangles)
		{
			double num6 = triangle.P1.X * num3 + triangle.P1.Y * num4;
			double num7 = triangle.P2.X * num3 + triangle.P2.Y * num4;
			double num8 = triangle.P3.X * num3 + triangle.P3.Y * num4;
			if (!(num6 <= num5))
			{
				num5 = num6;
			}
			if (!(num7 <= num5))
			{
				num5 = num7;
			}
			if (num8 > num5)
			{
				num5 = num8;
			}
		}
		double num9 = num5 - sectionStrainAnalysisResult_1.DepthC;
		double num10 = num9 * num3;
		double num11 = num9 * num4;
		double num12 = Math.Max(num, val) * 0.85 + 100.0;
		Point point3 = W9tjzaf2vYn(new SectionPoint2D(num10 + num4 * num12, num11 - num3 * num12));
		Point point4 = W9tjzaf2vYn(new SectionPoint2D(num10 - num4 * num12, num11 + num3 * num12));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 2.0);
		pen.DashStyle = new DashStyle(new double[2] { 6.0, 3.0 }, 0.0);
		drawingContext_0.DrawLine(pen, point3, point4);
		foreach (var steelPoint in sectionStrainAnalysisResult_1.SteelPoints)
		{
			Point center = W9tjzaf2vYn(steelPoint.Coord);
			double num13 = Math.Max(2.5, steelPoint.Dia / 2.0 * XPvBKBreDq7);
			Color color = x1WjzK0UgVv(steelPoint.Strain);
			drawingContext_0.DrawEllipse(new SolidColorBrush(color), new Pen(Brushes.White, 0.8), center, num13, num13);
		}
		double num14 = double_5 + double_7 - 40.0;
		double num15 = double_6 + 35.0;
		double num16 = double_8 - 70.0;
		int num17 = 20;
		double num18 = num16 / 20.0;
		for (int i = 0; i < num17; i++)
		{
			double num19 = 1.0 - (double)i / (double)num17;
			double double_9 = -0.01 + num19 * 0.0135;
			drawingContext_0.DrawRectangle(new SolidColorBrush(x1WjzK0UgVv(double_9)), null, new Rect(num14, num15 + (double)i * num18, 12.0, num18 + 0.5));
		}
		drawingContext_0.DrawRectangle(null, new Pen(new SolidColorBrush(Color.FromRgb(71, 85, 105)), 1.0), new Rect(num14, num15, 12.0, num16));
		FormattedText formattedText2 = new FormattedText("+0.0035", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 8.5, Brushes.White, 1.25);
		FormattedText formattedText3 = new FormattedText(" 0.0000", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 8.5, new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.25);
		FormattedText formattedText4 = new FormattedText("-0.0100", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 8.5, Brushes.White, 1.25);
		drawingContext_0.DrawText(formattedText2, new Point(num14 - 44.0, num15 - 4.0));
		double num20 = num15 + num16 * (7.0 / 27.0);
		drawingContext_0.DrawText(formattedText3, new Point(num14 - 44.0, num20 - 4.0));
		drawingContext_0.DrawText(formattedText4, new Point(num14 - 44.0, num15 + num16 - 8.0));
		Point W9tjzaf2vYn(SectionPoint2D sectionPoint2D_0)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(tRvBKvrLDnS + sectionPoint2D_0.X * XPvBKBreDq7, fY6BKG5NHaJ - sectionPoint2D_0.Y * XPvBKBreDq7);
		}
		Color x1WjzK0UgVv(double num21)
		{
			if (num21 < 0.0)
			{
				double num22 = Math.Min(1.0, Math.Abs(num21) / 0.01);
				byte r = (byte)(14.0 + num22 * 45.0);
				byte g = (byte)(165.0 + num22 * -35.0);
				byte b = (byte)(233.0 + num22 * 13.0);
				return Color.FromArgb(170, r, g, b);
			}
			double num23 = Math.Min(1.0, num21 / LJrBKhJhpmm);
			byte r2 = (byte)(234.0 + num23 * 5.0);
			byte g2 = (byte)(179.0 * (1.0 - num23 * 0.7));
			byte b2 = (byte)(8.0 * (1.0 - num23));
			return Color.FromArgb(200, r2, g2, b2);
		}
	}

	private void yUqjz56IxfK(DrawingContext drawingContext_0, double double_5, double double_6, double double_7, double double_8, SectionStrainAnalysisResult sectionStrainAnalysisResult_1)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		Typeface typeface = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		Typeface typeface2 = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		FormattedText formattedText = new FormattedText("2. Biểu Đồ Phân Bố Ứng Suất σc(x, y) & σs", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 11.0, new SolidColorBrush(Color.FromRgb(244, 63, 94)), 1.25);
		drawingContext_0.DrawText(formattedText, new Point(double_5 + 10.0, double_6 + 5.0));
		double val = ((F2djzFBQo1d.ShapeType != WallSectionShapeType.Shape401) ? F2djzFBQo1d.RectL : F2djzFBQo1d.Lx);
		double val2 = ((F2djzFBQo1d.ShapeType != WallSectionShapeType.Shape401) ? F2djzFBQo1d.RectT : F2djzFBQo1d.Ly);
		double dEXBKQyWTEX = Math.Min((double_7 - 90.0) / Math.Max(100.0, val), (double_8 - 50.0) / Math.Max(100.0, val2)) * FOZNVLwT0Qa;
		double YABBKwZwxIr = double_5 + (double_7 - 60.0) / 2.0 + NRKNVCSjPCr;
		double vgOBK66cW4R = double_6 + double_8 / 2.0 + 10.0 + HErNViy1kmA;
		double kyrBKrk3axG = 17.0;
		foreach (var concreteCell in sectionStrainAnalysisResult_1.ConcreteCells)
		{
			Point startPoint = C7jjzE3BRCe(concreteCell.Triangle.P1);
			Point point = C7jjzE3BRCe(concreteCell.Triangle.P2);
			Point point2 = C7jjzE3BRCe(concreteCell.Triangle.P3);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			SolidColorBrush brush = new SolidColorBrush(ktajz4c8I5X(concreteCell.Stress));
			drawingContext_0.DrawGeometry(brush, null, streamGeometry);
		}
		foreach (var steelPoint in sectionStrainAnalysisResult_1.SteelPoints)
		{
			Point center = C7jjzE3BRCe(steelPoint.Coord);
			double num = Math.Max(2.5, steelPoint.Dia / 2.0 * dEXBKQyWTEX);
			Color color;
			if (steelPoint.Stress <= 0.0)
			{
				color = ((!(steelPoint.Stress >= -1.0)) ? Color.FromRgb(56, 189, 248) : Color.FromRgb(250, 204, 21));
			}
			else
			{
				color = Color.FromRgb(239, 68, 68);
			}
			drawingContext_0.DrawEllipse(new SolidColorBrush(color), new Pen(Brushes.White, 0.8), center, num, num);
		}
		double num2 = double_5 + double_7 - 40.0;
		double num3 = double_6 + 35.0;
		double num4 = double_8 - 70.0;
		int num5 = 20;
		double num6 = num4 / 20.0;
		for (int i = 0; i < num5; i++)
		{
			double double_9 = (1.0 - (double)i / (double)num5) * kyrBKrk3axG;
			drawingContext_0.DrawRectangle(new SolidColorBrush(ktajz4c8I5X(double_9)), null, new Rect(num2, num3 + (double)i * num6, 12.0, num6 + 0.5));
		}
		drawingContext_0.DrawRectangle(null, new Pen(new SolidColorBrush(Color.FromRgb(71, 85, 105)), 1.0), new Rect(num2, num3, 12.0, num4));
		FormattedText formattedText2 = new FormattedText($"Rb={kyrBKrk3axG:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 8.5, Brushes.White, 1.25);
		FormattedText formattedText3 = new FormattedText($"{kyrBKrk3axG / 2.0:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 8.5, Brushes.White, 1.25);
		FormattedText formattedText4 = new FormattedText(" 0.0", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 8.5, Brushes.White, 1.25);
		drawingContext_0.DrawText(formattedText2, new Point(num2 - 44.0, num3 - 4.0));
		drawingContext_0.DrawText(formattedText3, new Point(num2 - 44.0, num3 + num4 * 0.5 - 4.0));
		drawingContext_0.DrawText(formattedText4, new Point(num2 - 44.0, num3 + num4 - 8.0));
		Point C7jjzE3BRCe(SectionPoint2D sectionPoint2D_0)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			return new Point(YABBKwZwxIr + sectionPoint2D_0.X * dEXBKQyWTEX, vgOBK66cW4R - sectionPoint2D_0.Y * dEXBKQyWTEX);
		}
		Color ktajz4c8I5X(double num7)
		{
			if (num7 <= 0.01)
			{
				return Color.FromArgb(120, 30, 41, 59);
			}
			double num8 = Math.Min(1.0, num7 / kyrBKrk3axG);
			byte r = (byte)(220.0 + num8 * 19.0);
			byte g = (byte)(160.0 * (1.0 - num8 * 0.8));
			byte b = (byte)(20.0 * (1.0 - num8));
			return Color.FromArgb(210, r, g, b);
		}
	}

	private void OAljzuysyET(DrawingContext drawingContext_0, double double_5, double double_6, double double_7, double double_8)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		Typeface typeface = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		Typeface typeface2 = new Typeface(new FontFamily("Consolas"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		drawingContext_0.DrawRectangle(new SolidColorBrush(Color.FromArgb(230, 15, 23, 42)), new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 1.0), new Rect(double_5, double_6, double_7, double_8));
		double num = ybKNVUFf37d?.MaxConcreteStrain ?? 0.0028;
		double num2 = ybKNVUFf37d?.MaxSteelStrain ?? 0.0035;
		bool flag = num <= 0.0036750000000000003;
		bool flag2 = num2 <= 0.025;
		string value = (flag ? "≤ εb2=0.0035 (ĐẠT)" : "> 0.0035 (VƯỢT)");
		string value2 = ((!flag2) ? "> 0.0250 (VƯỢT)" : "≤ εsu=0.0250 (ĐẠT)");
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(74, 222, 128));
		FormattedText formattedText = new FormattedText("ĐIỀU KIỆN BIẾN DẠNG DẺO CỰC HẠN ULS (TCVN 5574:2018 MỤC 6.1.4.4)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 10.0, new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.25);
		FormattedText formattedText2 = new FormattedText($"• Bê tông nén: εb,max = {num:F4} {value}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.2, flag ? solidColorBrush : Brushes.Red, 1.25);
		FormattedText formattedText3 = new FormattedText($"• Cốt thép kéo: εs,max = {num2:F4} {value2}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.2, flag2 ? solidColorBrush : Brushes.Red, 1.25);
		bool flag3 = ybKNVUFf37d?.IsEquilibriumConverged ?? true;
		int value3 = ybKNVUFf37d?.EquilibriumIterations ?? 3;
		double value4 = ybKNVUFf37d?.EquilibriumForceResidual ?? 0.0;
		string text;
		if (!flag3)
		{
			text = "Chưa hội tụ hoàn toàn";
			goto IL_0268;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 3);
		defaultInterpolatedStringHandler.AppendLiteral("Hội tụ (");
		SectionStrainAnalysisResult? sectionStrainAnalysisResult2 = ybKNVUFf37d;
		object obj;
		if (sectionStrainAnalysisResult2 == null)
		{
			obj = null;
		}
		else
		{
			obj = sectionStrainAnalysisResult2.ConvergenceMethod;
			if (obj != null)
			{
				goto IL_03c1;
			}
		}
		obj = "Hybrid NR-Bisection";
		goto IL_03c1;
		IL_0268:
		string text2 = text;
		FormattedText formattedText4 = new FormattedText("• Cân bằng trạng thái: " + text2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.2, (!flag3) ? Brushes.Orange : solidColorBrush, 1.25);
		drawingContext_0.DrawText(formattedText, new Point(double_5 + 15.0, double_6 + 6.0));
		drawingContext_0.DrawText(formattedText2, new Point(double_5 + 15.0, double_6 + 24.0));
		drawingContext_0.DrawText(formattedText3, new Point(double_5 + 15.0, double_6 + 42.0));
		drawingContext_0.DrawText(formattedText4, new Point(double_5 + 15.0, double_6 + 60.0));
		double num3 = double_5 + double_7 * 0.52;
		double value5 = YKQjzzYIN7J?.EtaX ?? 1.0;
		_ = YKQjzzYIN7J?.DemandN;
		double d = k5ojzYLPh9n?.TotalArea ?? 1.0;
		double num4 = Math.Max(50.0, Math.Sqrt(d) / Math.Sqrt(12.0));
		double value6 = 2520.0 / num4;
		FormattedText formattedText5 = new FormattedText("KIỂM TOÁN ĐỘ MẢNH & UỐN DỌC η (TCVN 5574:2018 MỤC 8.1.2.4.2)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface2, 10.0, new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.25);
		FormattedText formattedText6 = new FormattedText($"• Độ mảnh λ = l0/i = {value6:F1} (λ > 14: Xét uốn dọc)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.2, Brushes.White, 1.25);
		FormattedText formattedText7 = new FormattedText($"• Hệ số uốn dọc η = 1/(1 - N/Ncr) = {value5:F3} → MII = η · MI", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9.2, Brushes.White, 1.25);
		drawingContext_0.DrawText(formattedText5, new Point(num3, double_6 + 6.0));
		drawingContext_0.DrawText(formattedText6, new Point(num3, double_6 + 24.0));
		drawingContext_0.DrawText(formattedText7, new Point(num3, double_6 + 42.0));
		return;
		IL_03c1:
		defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
		defaultInterpolatedStringHandler.AppendLiteral(" | ");
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		defaultInterpolatedStringHandler.AppendLiteral(" bước | ΔN=");
		defaultInterpolatedStringHandler.AppendFormatted(value4, "F3");
		defaultInterpolatedStringHandler.AppendLiteral("kN)");
		text = defaultInterpolatedStringHandler.ToStringAndClear();
		goto IL_0268;
	}

	[CompilerGenerated]
	private void E04jz1JIVvT(object sender, SizeChangedEventArgs e)
	{
		Render();
	}

	internal static bool JoM2PI6OVskHMTj92hVE()
	{
		return KL7Ax967zHPHOeRIIqlF == null;
	}
}

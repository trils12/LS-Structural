using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class ColumnPlacementPreview : FrameworkElement
{
	public static readonly DependencyProperty wYPMDX7svYn;

	public static readonly DependencyProperty bxeMD0LobTT;

	public static readonly DependencyProperty i58MD2aT01C;

	public static readonly DependencyProperty Cr6MDfkE0C4;

	public static readonly DependencyProperty FZqMDI9r60d;

	public static readonly DependencyProperty RudMDycrbnX;

	public static readonly DependencyProperty l1oMDSMDge5;

	public static readonly DependencyProperty iRZMDWPXAgI;

	public static readonly DependencyProperty CqnMD8hDtSn;

	public static readonly DependencyProperty qujMD5OKJSb;

	private readonly Point[] KGPMDuIQFSB = new Point[9];

	private int uJIMD1FL4l3 = -1;

	internal static object CM8ldYQ8h07Br8OtfKX9;

	public PointCollection? Points
	{
		get
		{
			return (PointCollection)((DependencyObject)this).GetValue(wYPMDX7svYn);
		}
		set
		{
			((DependencyObject)this).SetValue(wYPMDX7svYn, (object)value);
		}
	}

	public int RefIndex
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(bxeMD0LobTT);
		}
		set
		{
			((DependencyObject)this).SetValue(bxeMD0LobTT, (object)value);
		}
	}

	public double Rotation
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(i58MD2aT01C);
		}
		set
		{
			((DependencyObject)this).SetValue(i58MD2aT01C, (object)value);
		}
	}

	public double Ex
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(Cr6MDfkE0C4);
		}
		set
		{
			((DependencyObject)this).SetValue(Cr6MDfkE0C4, (object)value);
		}
	}

	public double Ey
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(FZqMDI9r60d);
		}
		set
		{
			((DependencyObject)this).SetValue(FZqMDI9r60d, (object)value);
		}
	}

	public double SectionH
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RudMDycrbnX);
		}
		set
		{
			((DependencyObject)this).SetValue(RudMDycrbnX, (object)value);
		}
	}

	public double SectionB
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(l1oMDSMDge5);
		}
		set
		{
			((DependencyObject)this).SetValue(l1oMDSMDge5, (object)value);
		}
	}

	public string GridXName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(iRZMDWPXAgI);
		}
		set
		{
			((DependencyObject)this).SetValue(iRZMDWPXAgI, (object)value);
		}
	}

	public string GridYName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(CqnMD8hDtSn);
		}
		set
		{
			((DependencyObject)this).SetValue(CqnMD8hDtSn, (object)value);
		}
	}

	public bool AutoOrient
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(qujMD5OKJSb);
		}
		set
		{
			((DependencyObject)this).SetValue(qujMD5OKJSb, (object)value);
		}
	}

	public ColumnPlacementPreview()
	{
		Cursor = Cursors.Hand;
		ToolTip = "Click vào 1 trong 9 điểm để chọn điểm định vị của tiết diện trùng với giao lưới (+ lệch tâm eX/eY)";
	}

	private void Frame(out Vector w, out Vector d)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		double num = Rotation * Math.PI / 180.0;
		w = new Vector(Math.Cos(num), Math.Sin(num));
		d = new Vector(0.0 - Math.Sin(num), Math.Cos(num));
	}

	private Vector IhwMDwP9mHH()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		Frame(out var w, out var d);
		int num = RefIndex / 3;
		double num2 = (double)(RefIndex % 3 - 1) * SectionB * 0.5;
		double num3 = (double)(1 - num) * SectionH * 0.5;
		if (AutoOrient)
		{
			num2 = 0.0;
			num3 = 0.0;
		}
		return new Vector(Ex, Ey) - (w * num2 + d * num3);
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ActualWidth;
		double actualHeight = ActualHeight;
		dc.DrawRectangle(PreviewDrawingUtils.RsxMDP6urqJ(this, "InputBgBrush", Color.FromRgb(26, 30, 39)), null, new Rect(0.0, 0.0, actualWidth, actualHeight));
		Brush brush = PreviewDrawingUtils.RsxMDP6urqJ(this, "TextSecondaryBrush", Color.FromRgb(154, 163, 178));
		Brush brush2 = PreviewDrawingUtils.RsxMDP6urqJ(this, "TextPrimaryBrush", Color.FromRgb(230, 233, 240));
		Brush brush3 = PreviewDrawingUtils.RsxMDP6urqJ(this, "AccentBrush", Color.FromRgb(94, 156, 214));
		Frame(out var w, out var d);
		Vector val = IhwMDwP9mHH();
		double num = Math.Max(SectionB, SectionH) * 0.75;
		double val2 = Math.Max(Math.Max(Math.Abs(val.X), Math.Abs(val.Y)) + num, Math.Max(Math.Abs(Ex), Math.Abs(Ey)) + 60.0);
		val2 = Math.Max(val2, 150.0);
		double k = (Math.Min(actualWidth, actualHeight) * 0.5 - 22.0) / val2;
		Point IocJ48n0328 = new Point(actualWidth / 2.0, actualHeight / 2.0);
		Pen pen = PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromRgb(200, 90, 90)), 0.9, new DashStyle(new double[4] { 10.0, 3.0, 2.0, 3.0 }, 0.0));
		dc.DrawLine(pen, new Point(IocJ48n0328.X, 14.0), new Point(IocJ48n0328.X, actualHeight - 6.0));
		dc.DrawLine(pen, new Point(6.0, IocJ48n0328.Y), new Point(actualWidth - 14.0, IocJ48n0328.Y));
		E4vMDQSrHCx(dc, new Point(IocJ48n0328.X, 9.0), GridXName, brush2);
		E4vMDQSrHCx(dc, new Point(actualWidth - 9.0, IocJ48n0328.Y), GridYName, brush2);
		PointCollection points = Points;
		if (points != null && points.Count >= 3)
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				for (int i = 0; i < points.Count; i++)
				{
					Vector val3 = val;
					Vector val4 = w;
					Point val5 = points[i];
					Vector val6 = val3 + val4 * val5.X;
					Vector val7 = d;
					val5 = points[i];
					Vector vector_ = val6 + val7 * val5.Y;
					if (i != 0)
					{
						streamGeometryContext.LineTo(xyqMDrOCQF7(vector_), isStroked: true, isSmoothJoin: false);
					}
					else
					{
						streamGeometryContext.BeginFigure(xyqMDrOCQF7(vector_), isFilled: true, isClosed: true);
					}
				}
			}
			((Freezable)streamGeometry).Freeze();
			Brush brush4 = new SolidColorBrush(Color.FromArgb(128, 216, 110, 78));
			((Freezable)brush4).Freeze();
			dc.DrawGeometry(brush4, PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromRgb(240, 154, 122)), 1.1), streamGeometry);
		}
		Pen pen2 = PreviewDrawingUtils.Pen(brush3, 1.2);
		Point val8 = xyqMDrOCQF7(val);
		double num2 = Math.Max(SectionB, SectionH) * 0.62 * k;
		Point val9 = val8 + new Vector(w.X, 0.0 - w.Y) * num2;
		Point val10 = val8 + new Vector(d.X, 0.0 - d.Y) * num2;
		dc.DrawLine(pen2, val8, val9);
		dc.DrawLine(pen2, val8, val10);
		FormattedText formattedText = PreviewDrawingUtils.Text(this, "B", 10.0, brush3, bold: true);
		FormattedText formattedText2 = PreviewDrawingUtils.Text(this, "H (cánh trên)", 9.5, brush3, bold: true);
		dc.DrawText(formattedText, val9 + new Vector(3.0, (0.0 - formattedText.Height) / 2.0));
		dc.DrawText(formattedText2, val10 + new Vector(3.0, 0.0 - formattedText2.Height));
		if (!(Math.Abs(Ex) <= 0.5) || Math.Abs(Ey) > 0.5)
		{
			Pen pen3 = PreviewDrawingUtils.Pen(new SolidColorBrush(Color.FromRgb(124, 224, 106)), 1.1, DashStyles.Dash);
			dc.DrawLine(pen3, IocJ48n0328, xyqMDrOCQF7(new Vector(Ex, 0.0)));
			dc.DrawLine(pen3, xyqMDrOCQF7(new Vector(Ex, 0.0)), xyqMDrOCQF7(new Vector(Ex, Ey)));
		}
		for (int j = 0; j < 9; j++)
		{
			int num3 = j / 3;
			int num4 = j % 3;
			Vector vector_2 = val + w * ((double)(num4 - 1) * SectionB * 0.5) + d * ((double)(1 - num3) * SectionH * 0.5);
			KGPMDuIQFSB[j] = xyqMDrOCQF7(vector_2);
			bool flag;
			Brush brush5;
			if (flag = j == RefIndex && !AutoOrient)
			{
				brush5 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 82, 82));
			}
			else
			{
				brush5 = ((j != uJIMD1FL4l3) ? brush : brush2);
			}
			dc.DrawEllipse((!flag) ? null : brush5, PreviewDrawingUtils.Pen(brush5, flag ? 1.6 : 1.0), KGPMDuIQFSB[j], (!flag) ? 3.2 : 4.5, flag ? 4.5 : 3.2);
		}
		string text = string.Format(CultureInfo.InvariantCulture, "xoay {0:0.#}°   eX {1:0}   eY {2:0}", Rotation, Ex, Ey);
		dc.DrawText(PreviewDrawingUtils.Text(this, text, 10.0, brush), new Point(6.0, actualHeight - 16.0));
		dc.DrawText(PreviewDrawingUtils.Text(this, "X →", 10.0, brush), new Point(actualWidth - 30.0, actualHeight - 16.0));
		if (AutoOrient)
		{
			dc.DrawText(PreviewDrawingUtils.Text(this, "Tự chỉnh trục khoẻ: vị trí do chương trình quyết định", 10.0, brush3), new Point(6.0, 4.0));
		}
		Point xyqMDrOCQF7(Vector val11)
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			return new Point(IocJ48n0328.X + val11.X * k, IocJ48n0328.Y - val11.Y * k);
		}
	}

	private void E4vMDQSrHCx(DrawingContext drawingContext_0, Point point_1, string? label, Brush brush_0)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrWhiteSpace(label))
		{
			FormattedText formattedText = PreviewDrawingUtils.Text(this, label, 9.5, brush_0, bold: true);
			double radiusX = Math.Max(7.0, formattedText.Width / 2.0 + 3.0);
			drawingContext_0.DrawEllipse(PreviewDrawingUtils.RsxMDP6urqJ(this, "BodyBgBrush", Color.FromRgb(34, 38, 48)), PreviewDrawingUtils.Pen(brush_0, 0.8), point_1, radiusX, 7.0);
			drawingContext_0.DrawText(formattedText, new Point(point_1.X - formattedText.Width / 2.0, point_1.Y - formattedText.Height / 2.0));
		}
	}

	private int XbbMD68mUHO(Point point_1)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		int result = -1;
		double num = 14.0;
		for (int i = 0; i < 9; i++)
		{
			Vector val = point_1 - KGPMDuIQFSB[i];
			double length = val.Length;
			if (!(length >= num))
			{
				num = length;
				result = i;
			}
		}
		return result;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		int num = XbbMD68mUHO(e.GetPosition(this));
		if (num != uJIMD1FL4l3)
		{
			uJIMD1FL4l3 = num;
			InvalidateVisual();
		}
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		if (uJIMD1FL4l3 != -1)
		{
			uJIMD1FL4l3 = -1;
			InvalidateVisual();
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseLeftButtonDown(e);
		int num = XbbMD68mUHO(e.GetPosition(this));
		if (num >= 0)
		{
			RefIndex = num;
			e.Handled = true;
		}
	}

	static ColumnPlacementPreview()
	{
		wYPMDX7svYn = DependencyProperty.Register("Points", typeof(PointCollection), typeof(ColumnPlacementPreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, FrameworkPropertyMetadataOptions.AffectsRender));
		bxeMD0LobTT = DependencyProperty.Register("RefIndex", typeof(int), typeof(ColumnPlacementPreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)4, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
		i58MD2aT01C = DependencyProperty.Register("Rotation", typeof(double), typeof(ColumnPlacementPreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)0.0, FrameworkPropertyMetadataOptions.AffectsRender));
		Cr6MDfkE0C4 = DependencyProperty.Register("Ex", typeof(double), typeof(ColumnPlacementPreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)0.0, FrameworkPropertyMetadataOptions.AffectsRender));
		FZqMDI9r60d = DependencyProperty.Register("Ey", typeof(double), typeof(ColumnPlacementPreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)0.0, FrameworkPropertyMetadataOptions.AffectsRender));
		RudMDycrbnX = DependencyProperty.Register("SectionH", typeof(double), typeof(ColumnPlacementPreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)400.0, FrameworkPropertyMetadataOptions.AffectsRender));
		l1oMDSMDge5 = DependencyProperty.Register("SectionB", typeof(double), typeof(ColumnPlacementPreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)200.0, FrameworkPropertyMetadataOptions.AffectsRender));
		iRZMDWPXAgI = DependencyProperty.Register("GridXName", typeof(string), typeof(ColumnPlacementPreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)string.Empty, FrameworkPropertyMetadataOptions.AffectsRender));
		CqnMD8hDtSn = DependencyProperty.Register("GridYName", typeof(string), typeof(ColumnPlacementPreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)string.Empty, FrameworkPropertyMetadataOptions.AffectsRender));
		qujMD5OKJSb = DependencyProperty.Register("AutoOrient", typeof(bool), typeof(ColumnPlacementPreview), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)false, FrameworkPropertyMetadataOptions.AffectsRender));
	}

	internal static bool EHogf5Q8w8IL3IM2B8ZR()
	{
		return CM8ldYQ8h07Br8OtfKX9 == null;
	}
}

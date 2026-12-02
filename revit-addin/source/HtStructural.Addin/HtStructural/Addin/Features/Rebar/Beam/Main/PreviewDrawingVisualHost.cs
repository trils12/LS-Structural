using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

internal sealed class PreviewDrawingVisualHost : FrameworkElement
{
	private readonly DrawingVisual n3Us0x4IbCI = new DrawingVisual();

	private static readonly Dictionary<string, Brush> FFxs0mtF78S;

	private static readonly Dictionary<string, Pen> U6Vs0jgDWFb;

	private static readonly SolidColorBrush gH8s0NaOVwW;

	private static object FmyZyPwMINRi8mHExXCq;

	protected override int VisualChildrenCount => 1;

	public PreviewDrawingVisualHost()
	{
		IsHitTestVisible = false;
		Focusable = false;
		AddVisualChild(n3Us0x4IbCI);
	}

	protected override Visual GetVisualChild(int index)
	{
		return n3Us0x4IbCI;
	}

	public void Render(IEnumerable<PreviewShapeItem> shapes, IEnumerable<PreviewLineItem> lines, IEnumerable<PreviewTextItem> texts, FontFamily fontFamily)
	{
		double pixelsPerDip = 1.0;
		try
		{
			pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
		}
		catch
		{
		}
		Typeface normal = new Typeface(fontFamily ?? new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		Typeface bold = new Typeface(fontFamily ?? new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		using DrawingContext drawingContext = n3Us0x4IbCI.RenderOpen();
		if (shapes != null)
		{
			foreach (PreviewShapeItem shape in shapes)
			{
				try
				{
					mims0ieD3DL(drawingContext, shape);
				}
				catch
				{
				}
			}
		}
		if (lines != null)
		{
			foreach (PreviewLineItem line in lines)
			{
				try
				{
					mh4s0eusGvG(drawingContext, line);
				}
				catch
				{
				}
			}
		}
		if (texts == null)
		{
			return;
		}
		foreach (PreviewTextItem text in texts)
		{
			try
			{
				DrawText(drawingContext, text, normal, bold, pixelsPerDip);
			}
			catch
			{
			}
		}
	}

	private static void mims0ieD3DL(DrawingContext drawingContext_0, PreviewShapeItem previewShapeItem_0)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (previewShapeItem_0 == null || string.IsNullOrEmpty(previewShapeItem_0.Points))
		{
			return;
		}
		string[] array = previewShapeItem_0.Points.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		List<Point> list = new List<Point>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			int num = text.IndexOf(',');
			if (num > 0 && double.TryParse(text.Substring(0, num), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && double.TryParse(text.Substring(num + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && MlXs09gwKHq(result) && MlXs09gwKHq(result2))
			{
				list.Add(new Point(result, result2));
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(list[0], !string.IsNullOrEmpty(previewShapeItem_0.Fill), isClosed: true);
			if (list.Count > 1)
			{
				streamGeometryContext.PolyLineTo(list.GetRange(1, list.Count - 1), isStroked: true, isSmoothJoin: true);
			}
		}
		((Freezable)streamGeometry).Freeze();
		Brush brush = ((!string.IsNullOrEmpty(previewShapeItem_0.Fill)) ? Mr4s0lNfKSf(previewShapeItem_0.Fill, gH8s0NaOVwW) : null);
		Pen pen = yl5s0MIanO0(previewShapeItem_0.Stroke, (previewShapeItem_0.Thickness <= 0.0) ? 1.0 : previewShapeItem_0.Thickness, null);
		drawingContext_0.DrawGeometry(brush, pen, streamGeometry);
	}

	private static void mh4s0eusGvG(DrawingContext drawingContext_0, PreviewLineItem previewLineItem_0)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (previewLineItem_0 != null && MlXs09gwKHq(previewLineItem_0.X1) && MlXs09gwKHq(previewLineItem_0.Y1) && MlXs09gwKHq(previewLineItem_0.X2) && MlXs09gwKHq(previewLineItem_0.Y2))
		{
			Pen pen = yl5s0MIanO0(previewLineItem_0.Stroke, (previewLineItem_0.Thickness <= 0.0) ? 1.0 : previewLineItem_0.Thickness, previewLineItem_0.StrokeDashArray);
			drawingContext_0.DrawLine(pen, new Point(previewLineItem_0.X1, previewLineItem_0.Y1), new Point(previewLineItem_0.X2, previewLineItem_0.Y2));
		}
	}

	private static void DrawText(DrawingContext dc, PreviewTextItem text, object normal, Typeface bold, double pixelsPerDip)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (text == null || string.IsNullOrEmpty(text.Text) || !MlXs09gwKHq(text.X) || !MlXs09gwKHq(text.Y))
		{
			return;
		}
		double emSize = ((text.FontSize <= 0.0) ? 11.0 : text.FontSize);
		FormattedText formattedText = new FormattedText(text.Text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, (Typeface)((!(text.FontWeight == "Bold")) ? normal : bold), emSize, Mr4s0lNfKSf(text.Color, Brushes.Black), null, (TextFormattingMode)0, pixelsPerDip);
		int num;
		if (Math.Abs(text.Rotation) <= 0.001)
		{
			num = 0;
		}
		else
		{
			num = (MlXs09gwKHq(text.Rotation) ? 1 : 0);
			if (num != 0)
			{
				dc.PushTransform(new RotateTransform(text.Rotation, text.X + formattedText.WidthIncludingTrailingWhitespace / 2.0, text.Y + formattedText.Height / 2.0));
			}
		}
		dc.DrawText(formattedText, new Point(text.X, text.Y));
		if (num != 0)
		{
			dc.Pop();
		}
	}

	private static Brush Mr4s0lNfKSf(string string_0, object object_1)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return (Brush)object_1;
		}
		if (!FFxs0mtF78S.TryGetValue(string_0, out var value))
		{
			try
			{
				if (ColorConverter.ConvertFromString(string_0) is Color color)
				{
					SolidColorBrush solidColorBrush = new SolidColorBrush(color);
					((Freezable)solidColorBrush).Freeze();
					FFxs0mtF78S[string_0] = solidColorBrush;
					return solidColorBrush;
				}
			}
			catch
			{
			}
			FFxs0mtF78S[string_0] = (Brush)object_1;
			return (Brush)object_1;
		}
		return value;
	}

	private static Pen yl5s0MIanO0(string string_0, double double_0, string string_1)
	{
		string key = string_0 + "|" + double_0.ToString("R", CultureInfo.InvariantCulture) + "|" + string_1;
		if (!U6Vs0jgDWFb.TryGetValue(key, out var value))
		{
			value = new Pen(Mr4s0lNfKSf(string_0, Brushes.Black), double_0);
			if (!string.IsNullOrEmpty(string_1))
			{
				List<double> list = new List<double>();
				string[] array = string_1.Split(new char[2] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					if (double.TryParse(array[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && MlXs09gwKHq(result))
					{
						list.Add(result);
					}
				}
				if (list.Count > 0)
				{
					value.DashStyle = new DashStyle(list, 0.0);
				}
			}
			((Freezable)value).Freeze();
			U6Vs0jgDWFb[key] = value;
			return value;
		}
		return value;
	}

	private static bool MlXs09gwKHq(double double_0)
	{
		if (double.IsNaN(double_0))
		{
			return false;
		}
		return !double.IsInfinity(double_0);
	}

	static PreviewDrawingVisualHost()
	{
		FFxs0mtF78S = new Dictionary<string, Brush>(StringComparer.OrdinalIgnoreCase);
		U6Vs0jgDWFb = new Dictionary<string, Pen>(StringComparer.Ordinal);
		gH8s0NaOVwW = Brushes.Transparent;
	}

	internal static bool DcjoZQwMyqcXrM7Wxc2C()
	{
		return FmyZyPwMINRi8mHExXCq == null;
	}
}

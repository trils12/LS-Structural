using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public static class PlanImageExportHelper
{
	internal static object X6TCBE6J9SV6LqDcjb9d;

	public static BitmapSource evHmx0c8LCU(double double_0, double double_1, ColumnThemePalette columnThemePalette_0, Action<Canvas, ColumnThemePalette> action_0, int int_0 = 240, bool bool_0 = true)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (columnThemePalette_0 == null)
		{
			columnThemePalette_0 = ColumnThemePalette.YMXmm2YcRFS(new ColumnDisplayThemeSettings(), bool_1: true);
		}
		double num = ((double_0 <= 50.0) ? 1100.0 : double_0);
		double num2 = ((double_1 <= 50.0) ? 720.0 : double_1);
		Canvas canvas = new Canvas
		{
			Width = num,
			Height = num2,
			Background = columnThemePalette_0.CanvasBackground,
			ClipToBounds = true
		};
		canvas.Measure(new Size(num, num2));
		canvas.Arrange(new Rect(0.0, 0.0, num, num2));
		action_0?.Invoke(canvas, columnThemePalette_0);
		canvas.Measure(new Size(num, num2));
		canvas.Arrange(new Rect(0.0, 0.0, num, num2));
		canvas.UpdateLayout();
		Color color_ = ColumnThemePalette.LZ0mmS4T56B(columnThemePalette_0.Colors?.CanvasBackgroundHex, (!columnThemePalette_0.IsWhiteMode) ? Color.FromRgb(20, 21, 27) : Colors.White);
		return W4SmxfYJB0b(canvas, num, num2, color_, int_0, bool_0);
	}

	public static BitmapSource Bblmx2smTf5(object object_1, Color color_0, int int_0 = 240, bool bool_0 = true)
	{
		if (object_1 == null)
		{
			return null;
		}
		double num = ((((FrameworkElement)object_1).ActualWidth <= 10.0) ? ((FrameworkElement)object_1).Width : ((FrameworkElement)object_1).ActualWidth);
		double num2 = ((((FrameworkElement)object_1).ActualHeight <= 10.0) ? ((FrameworkElement)object_1).Height : ((FrameworkElement)object_1).ActualHeight);
		if (double.IsNaN(num) || !(num > 10.0))
		{
			num = 1000.0;
		}
		if (double.IsNaN(num2) || num2 <= 10.0)
		{
			num2 = 700.0;
		}
		((UIElement)object_1).UpdateLayout();
		return W4SmxfYJB0b((Visual)object_1, num, num2, color_0, int_0, bool_0);
	}

	private static BitmapSource W4SmxfYJB0b(Visual visual_0, double double_0, double double_1, Color color_0, int int_0, bool bool_0)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		int num = ((int_0 != 192 && int_0 != 240 && int_0 != 300) ? 240 : int_0);
		double num2 = (double)num / 96.0;
		int num3 = Math.Max(1, (int)Math.Round(double_0 * num2));
		int num4 = Math.Max(1, (int)Math.Round(double_1 * num2));
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(num3, num4, num, num, PixelFormats.Pbgra32);
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
			((Freezable)solidColorBrush).Freeze();
			drawingContext.DrawRectangle(solidColorBrush, null, new Rect(0.0, 0.0, (double)num3 / num2 + 1.0, (double)num4 / num2 + 1.0));
			VisualBrush brush = new VisualBrush(visual_0)
			{
				Stretch = Stretch.None,
				AlignmentX = AlignmentX.Left,
				AlignmentY = AlignmentY.Top
			};
			drawingContext.DrawRectangle(brush, null, new Rect(0.0, 0.0, double_0, double_1));
		}
		renderTargetBitmap.Render(drawingVisual);
		if (bool_0)
		{
			return fkpmxIDrui3(renderTargetBitmap, color_0, num);
		}
		((Freezable)renderTargetBitmap).Freeze();
		return renderTargetBitmap;
	}

	private static BitmapSource fkpmxIDrui3(object object_1, Color color_0, int int_0)
	{
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		int pixelWidth = ((BitmapSource)object_1).PixelWidth;
		int pixelHeight = ((BitmapSource)object_1).PixelHeight;
		if (pixelWidth <= 4 || pixelHeight <= 4)
		{
			((Freezable)object_1).Freeze();
			return (BitmapSource)object_1;
		}
		int num = pixelWidth * 4;
		byte[] array = new byte[num * pixelHeight];
		((BitmapSource)object_1).CopyPixels((Array)array, num, 0);
		int num2 = pixelWidth;
		int num3 = pixelHeight;
		int num4 = -1;
		int num5 = -1;
		for (int i = 0; i < pixelHeight; i++)
		{
			int num6 = i * num;
			for (int j = 0; j < pixelWidth; j++)
			{
				int num7 = num6 + j * 4;
				byte b = array[num7];
				byte b2 = array[num7 + 1];
				byte b3 = array[num7 + 2];
				if (Math.Abs(b - color_0.B) > 4 || Math.Abs(b2 - color_0.G) > 4 || Math.Abs(b3 - color_0.R) > 4)
				{
					if (j < num2)
					{
						num2 = j;
					}
					if (j > num4)
					{
						num4 = j;
					}
					if (i < num3)
					{
						num3 = i;
					}
					if (i > num5)
					{
						num5 = i;
					}
				}
			}
		}
		if (num4 < num2 || num5 < num3)
		{
			((Freezable)object_1).Freeze();
			return (BitmapSource)object_1;
		}
		int num8 = Math.Max(8, (int)Math.Round(16.0 * (double)int_0 / 96.0));
		int num9 = Math.Max(0, num2 - num8);
		int num10 = Math.Max(0, num3 - num8);
		int num11 = Math.Min(pixelWidth, num4 + 1 + num8);
		int num12 = Math.Min(pixelHeight, num5 + 1 + num8);
		int num13 = Math.Max(1, num11 - num9);
		int num14 = Math.Max(1, num12 - num10);
		CroppedBitmap croppedBitmap = new CroppedBitmap((BitmapSource)object_1, new Int32Rect(num9, num10, num13, num14));
		((Freezable)croppedBitmap).Freeze();
		return croppedBitmap;
	}

	public static byte[] MgOmxyR3XUZ(BitmapSource bitmapSource_0)
	{
		if (bitmapSource_0 != null)
		{
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapSource_0));
			using MemoryStream memoryStream = new MemoryStream();
			pngBitmapEncoder.Save(memoryStream);
			return memoryStream.ToArray();
		}
		return Array.Empty<byte>();
	}

	public static string Xo6mxS9cs1e(BitmapSource bitmapSource_0)
	{
		byte[] array = MgOmxyR3XUZ(bitmapSource_0);
		if (array.Length == 0)
		{
			return "";
		}
		return Convert.ToBase64String(array);
	}

	public static void KKMmxWN5a2A(BitmapSource bitmapSource_0, string string_0)
	{
		if (bitmapSource_0 != null && !string.IsNullOrWhiteSpace(string_0))
		{
			string directoryName = Path.GetDirectoryName(string_0);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			byte[] bytes = MgOmxyR3XUZ(bitmapSource_0);
			File.WriteAllBytes(string_0, bytes);
		}
	}

	public static void lsQmx8M83dB(BitmapSource bitmapSource_0)
	{
		if (bitmapSource_0 != null)
		{
			Clipboard.SetImage(bitmapSource_0);
		}
	}

	internal static bool vUl6FE6JxohHpJZkVgUy()
	{
		return X6TCBE6J9SV6LqDcjb9d == null;
	}
}

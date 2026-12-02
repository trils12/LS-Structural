#define TRACE
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HtStructural.Addin;

public static class RibbonIconLoader
{
	private static ImageSource? D1HnYsMQeRU;

	private static ImageSource? zSanYHJPyOc;

	internal static object jCIdiywVQlEITX9NS7pC;

	public static ImageSource FjLnFYi5UNh(string string_0)
	{
		try
		{
			Trace.WriteLine("[ICON] LoadImage called with: " + string_0);
			if (!File.Exists(string_0))
			{
				Trace.WriteLine("[ICON] File NOT FOUND: " + string_0);
				return r7JnFd20K1W();
			}
			Trace.WriteLine("[ICON] File exists, loading: " + string_0);
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.UriSource = new Uri(string_0, UriKind.Absolute);
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.EndInit();
			((Freezable)bitmapImage).Freeze();
			Trace.WriteLine("[ICON] Successfully loaded: " + string_0);
			return bitmapImage;
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[ICON] ERROR loading " + string_0 + ": " + ex.Message);
			return r7JnFd20K1W();
		}
	}

	public static ImageSource r7JnFd20K1W()
	{
		if (D1HnYsMQeRU != null)
		{
			return D1HnYsMQeRU;
		}
		D1HnYsMQeRU = SULnYVPV8Oh() ?? MsonFzdfBjx(32, 32, Colors.SteelBlue);
		return D1HnYsMQeRU;
	}

	public static ImageSource deQnFp2Vp8Q()
	{
		if (zSanYHJPyOc != null)
		{
			return zSanYHJPyOc;
		}
		zSanYHJPyOc = SULnYVPV8Oh() ?? MsonFzdfBjx(16, 16, Colors.SteelBlue);
		return zSanYHJPyOc;
	}

	public static ImageSource GrinFtBrwTb(bool bool_0)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		DrawingGroup drawingGroup = new DrawingGroup
		{
			Children = 
			{
				(Drawing)new GeometryDrawing(new SolidColorBrush(Color.FromRgb(25, 116, 138)), new Pen(new SolidColorBrush(Color.FromRgb(12, 67, 82)), 1.4), new RectangleGeometry(new Rect(2.0, 2.0, 28.0, 28.0), 4.0, 4.0)),
				(Drawing)new GeometryDrawing(new SolidColorBrush(Colors.White), null, Geometry.Parse("M9,6 L23,6 L23,20 L17,20 L13,24 L13,20 L9,20 Z"))
			}
		};
		SolidColorBrush brush = new SolidColorBrush(Color.FromRgb(31, 80, 94));
		drawingGroup.Children.Add(new GeometryDrawing(null, new Pen(brush, 1.5), Geometry.Parse("M12,10 L20,10 M12,13.5 L20,13.5 M12,17 L17,17")));
		SolidColorBrush brush2 = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 111, 48));
		drawingGroup.Children.Add(new GeometryDrawing(null, new Pen(brush2, 2.2), Geometry.Parse("M7,25 L14,20")));
		drawingGroup.Children.Add(new GeometryDrawing(brush2, null, Geometry.Parse("M13,17.5 L18,18.5 L14.5,23 Z")));
		DrawingImage drawingImage = new DrawingImage(drawingGroup);
		((Freezable)drawingImage).Freeze();
		return drawingImage;
	}

	private static ImageSource MsonFzdfBjx(int int_0, int int_1, Color color_0)
	{
		int num = int_0 * 4;
		byte[] array = new byte[int_1 * num];
		for (int i = 0; i < int_1; i++)
		{
			for (int j = 0; j < int_0; j++)
			{
				int num2 = i * num + j * 4;
				array[num2] = color_0.B;
				array[num2 + 1] = color_0.G;
				array[num2 + 2] = color_0.R;
				array[num2 + 3] = byte.MaxValue;
			}
		}
		BitmapSource bitmapSource = BitmapSource.Create(int_0, int_1, 96.0, 96.0, PixelFormats.Bgra32, null, array, num);
		((Freezable)bitmapSource).Freeze();
		return bitmapSource;
	}

	private static ImageSource? SULnYVPV8Oh()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(typeof(RibbonIconLoader).Assembly.Location);
			string text = RpVnYnBYRku(directoryName);
			string[] array = new string[4]
			{
				string.IsNullOrWhiteSpace(directoryName) ? string.Empty : Path.Combine(directoryName, "Resources", "Images", "default_icon.png"),
				string.IsNullOrWhiteSpace(text) ? string.Empty : Path.Combine(text, "Images", "icon32.png"),
				string.IsNullOrWhiteSpace(text) ? string.Empty : Path.Combine(text, "Images", "icon.png"),
				string.IsNullOrWhiteSpace(text) ? string.Empty : Path.Combine(text, "Images", "icon16.png")
			};
			foreach (string text2 in array)
			{
				if (!string.IsNullOrWhiteSpace(text2) && File.Exists(text2))
				{
					BitmapImage bitmapImage = new BitmapImage();
					bitmapImage.BeginInit();
					bitmapImage.UriSource = new Uri(text2, UriKind.Absolute);
					bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
					bitmapImage.EndInit();
					((Freezable)bitmapImage).Freeze();
					return bitmapImage;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static string? RpVnYnBYRku(string? string_0)
	{
		string environmentVariable = Environment.GetEnvironmentVariable("HT_STRUCTURAL_EXT_ROOT");
		if (!string.IsNullOrWhiteSpace(environmentVariable) && Directory.Exists(environmentVariable))
		{
			return environmentVariable;
		}
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			try
			{
				string text = Path.Combine(Path.GetFullPath(Path.Combine(string_0, "..", "..")), "ExtensionData", "HT-Structural.tab");
				if (Directory.Exists(text))
				{
					return text;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	internal static bool Vro0yfwV6ETiF9oNxGTN()
	{
		return jCIdiywVQlEITX9NS7pC == null;
	}
}

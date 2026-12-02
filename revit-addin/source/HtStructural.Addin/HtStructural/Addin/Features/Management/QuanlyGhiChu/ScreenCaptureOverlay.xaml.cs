using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;

using Point = System.Windows.Point;

using Size = System.Windows.Size;

namespace HtStructural.Addin.Features.Management.QuanlyGhiChu;

public partial class ScreenCaptureOverlay : Window, IComponentConnector
{
	private Point MCeL3SYsUOM;

	private readonly Rectangle Xr4L3W9XRXE;

	private object zjjL38bQNrK;

	[CompilerGenerated]
	private byte[] H25L35tLSNI;

	[CompilerGenerated]
	private string QuOL3uwiHo6;

	private bool bZIL31NNnEo;

	internal static object yEgf8fwIz7joyyR2iHKY;

	public byte[] Result
	{
		[CompilerGenerated]
		get
		{
			return H25L35tLSNI;
		}
		[CompilerGenerated]
		private set
		{
			H25L35tLSNI = value;
		}
	}

	public string ErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return QuOL3uwiHo6;
		}
		[CompilerGenerated]
		private set
		{
			QuOL3uwiHo6 = value;
		}
	}

	public ScreenCaptureOverlay()
	{
		InitializeComponent();
		Xr4L3W9XRXE = yO7L3X2Tv6N();
		WindowStartupLocation = WindowStartupLocation.Manual;
		double num = a8sL30PqxML();
		Left = (double)Xr4L3W9XRXE.Left * num;
		Top = (double)Xr4L3W9XRXE.Top * num;
		Width = (double)Xr4L3W9XRXE.Width * num;
		Height = (double)Xr4L3W9XRXE.Height * num;
		zjjL38bQNrK = jPTL32K6QvZ(Xr4L3W9XRXE);
		Closed += (object? sender, EventArgs e) =>
		{
			if (zjjL38bQNrK != null)
			{
				((System.Drawing.Image)zjjL38bQNrK).Dispose();
			}
		};
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			Activate();
			Focus();
			Keyboard.Focus(this);
		};
		PreviewKeyDown += (object sender, System.Windows.Input.KeyEventArgs e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			if ((int)e.Key == 13)
			{
				e.Handled = true;
				Close();
			}
		};
	}

	private void Xt2L3Q1HuEL(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		MCeL3SYsUOM = e.GetPosition((IInputElement)SelectionCanvas);
		((UIElement)SelectionRect).Visibility = Visibility.Visible;
		CaptureMouse();
		e.Handled = true;
	}

	private void naLL36clqZg(object sender, System.Windows.Input.MouseEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			Point position = e.GetPosition((IInputElement)SelectionCanvas);
			Canvas.SetLeft((UIElement)SelectionRect, Math.Min(MCeL3SYsUOM.X, position.X));
			Canvas.SetTop((UIElement)SelectionRect, Math.Min(MCeL3SYsUOM.Y, position.Y));
			((FrameworkElement)SelectionRect).Width = Math.Abs(position.X - MCeL3SYsUOM.X);
			((FrameworkElement)SelectionRect).Height = Math.Abs(position.Y - MCeL3SYsUOM.Y);
			e.Handled = true;
		}
	}

	private void gRGL3rGdrL4(object sender, MouseButtonEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		ReleaseMouseCapture();
		e.Handled = true;
		Point position = e.GetPosition((IInputElement)SelectionCanvas);
		double num = 1.0 / a8sL30PqxML();
		int num2 = (int)Math.Round((Left + Math.Min(MCeL3SYsUOM.X, position.X)) * num);
		int num3 = (int)Math.Round((Top + Math.Min(MCeL3SYsUOM.Y, position.Y)) * num);
		int num4 = (int)Math.Round(Math.Abs(position.X - MCeL3SYsUOM.X) * num);
		int num5 = (int)Math.Round(Math.Abs(position.Y - MCeL3SYsUOM.Y) * num);
		if (num4 < 8 || num5 < 8)
		{
			Close();
			return;
		}
		try
		{
			int num6 = num2 - Xr4L3W9XRXE.Left;
			int num7 = num3 - Xr4L3W9XRXE.Top;
			if (zjjL38bQNrK == null || num6 < 0 || num7 < 0 || num6 + num4 > ((System.Drawing.Image)zjjL38bQNrK).Width || num7 + num5 > ((System.Drawing.Image)zjjL38bQNrK).Height)
			{
				throw new InvalidOperationException("Vùng chọn nằm ngoài phạm vi màn hình hiện tại.");
			}
			using Bitmap bitmap = ((Bitmap)zjjL38bQNrK).Clone(new Rectangle(num6, num7, num4, num5), PixelFormat.Format32bppArgb);
			using MemoryStream memoryStream = new MemoryStream();
			bitmap.Save(memoryStream, ImageFormat.Png);
			Result = memoryStream.ToArray();
		}
		catch (Exception ex)
		{
			ErrorMessage = ex.Message;
		}
		finally
		{
			Close();
		}
	}

	private static Rectangle yO7L3X2Tv6N()
	{
		Rectangle rectangle = Screen.AllScreens[0].Bounds;
		Screen[] allScreens = Screen.AllScreens;
		foreach (Screen screen in allScreens)
		{
			rectangle = Rectangle.Union(rectangle, screen.Bounds);
		}
		return rectangle;
	}

	private static double a8sL30PqxML()
	{
		using Graphics graphics = Graphics.FromHwnd(IntPtr.Zero);
		return 96.0 / (double)graphics.DpiX;
	}

	private static Bitmap jPTL32K6QvZ(Rectangle rectangle_1)
	{
		Bitmap bitmap = new Bitmap(rectangle_1.Width, rectangle_1.Height, PixelFormat.Format32bppArgb);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.CopyFromScreen(rectangle_1.Left, rectangle_1.Top, 0, 0, new System.Drawing.Size(rectangle_1.Width, rectangle_1.Height));
		return bitmap;
	}

	[CompilerGenerated]
	private void yg7L3fXcGEN(object? sender, EventArgs e)
	{
		if (zjjL38bQNrK != null)
		{
			((System.Drawing.Image)zjjL38bQNrK).Dispose();
		}
	}

	[CompilerGenerated]
	private void suxL3IYKnQ1(object sender, RoutedEventArgs e)
	{
		Activate();
		Focus();
		Keyboard.Focus(this);
	}

	[CompilerGenerated]
	private void LLIL3yA54Gx(object sender, System.Windows.Input.KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 13)
		{
			e.Handled = true;
			Close();
		}
	}

	internal static bool CGsIeNwyVsnDO46cY94n()
	{
		return yEgf8fwIz7joyyR2iHKY == null;
	}
}

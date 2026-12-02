using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public static class ScreenCaptureHelper
{
	private static object XRNS3Vw1w6iFeFbSD0P3;

	public static string? kYVL7CMyDwx()
	{
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			System.Drawing.Rectangle virtualScreen = SystemInformation.VirtualScreen;
			int width = virtualScreen.Width;
			int height = virtualScreen.Height;
			if (width <= 0 || height <= 0)
			{
				return null;
			}
			Bitmap eCePBFBDJ5j = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
			using (Graphics graphics = Graphics.FromImage(eCePBFBDJ5j))
			{
				graphics.CopyFromScreen(virtualScreen.X, virtualScreen.Y, 0, 0, virtualScreen.Size, CopyPixelOperation.SourceCopy);
			}
			BitmapSource source;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				eCePBFBDJ5j.Save(memoryStream, ImageFormat.Png);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.StreamSource = memoryStream;
				bitmapImage.EndInit();
				((Freezable)bitmapImage).Freeze();
				source = bitmapImage;
			}
			string VbvPBYWyXta = null;
			Window OUtPBk7rgWL = new Window
			{
				WindowStyle = WindowStyle.None,
				ResizeMode = ResizeMode.NoResize,
				AllowsTransparency = true,
				Topmost = true,
				ShowInTaskbar = false,
				Left = virtualScreen.X,
				Top = virtualScreen.Y,
				Width = width,
				Height = height,
				Cursor = System.Windows.Input.Cursors.Cross,
				Background = System.Windows.Media.Brushes.Transparent
			};
			Canvas XhNPBETpx48 = new Canvas
			{
				Width = width,
				Height = height,
				Background = System.Windows.Media.Brushes.Transparent
			};
			System.Windows.Controls.Image element = new System.Windows.Controls.Image
			{
				Source = source,
				Width = width,
				Height = height,
				Stretch = Stretch.Fill
			};
			XhNPBETpx48.Children.Add(element);
			System.Windows.Shapes.Rectangle element2 = new System.Windows.Shapes.Rectangle
			{
				Width = width,
				Height = height,
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(120, 0, 0, 0))
			};
			XhNPBETpx48.Children.Add(element2);
			System.Windows.Shapes.Rectangle Mx3PB4NqSB2 = new System.Windows.Shapes.Rectangle
			{
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)),
				StrokeThickness = 2.0,
				StrokeDashArray = new DoubleCollection { 4.0, 2.0 },
				Fill = System.Windows.Media.Brushes.Transparent,
				Visibility = Visibility.Collapsed
			};
			XhNPBETpx48.Children.Add(Mx3PB4NqSB2);
			Border border = new Border
			{
				Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 15, 23, 42)),
				BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)),
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(6.0),
				Padding = new Thickness(16.0, 8.0, 16.0, 8.0),
				HorizontalAlignment = System.Windows.HorizontalAlignment.Center
			};
			TextBlock child = new TextBlock
			{
				Text = "Kéo chuột để chọn vùng chụp ảnh • Nhấn ESC hoặc Click phải để hủy",
				Foreground = System.Windows.Media.Brushes.White,
				FontSize = 13.0,
				FontWeight = FontWeights.SemiBold
			};
			border.Child = child;
			Canvas.SetTop(border, 24.0);
			Canvas.SetLeft(border, Math.Max(20, (width - 460) / 2));
			XhNPBETpx48.Children.Add(border);
			Border iWlPBoJq16e = new Border
			{
				Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 15, 23, 42)),
				BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)),
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(4.0),
				Padding = new Thickness(6.0, 2.0, 6.0, 2.0),
				Visibility = Visibility.Collapsed
			};
			TextBlock iIZPBAsMeFP = new TextBlock
			{
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)),
				FontSize = 11.0,
				FontWeight = FontWeights.Bold
			};
			iWlPBoJq16e.Child = iIZPBAsMeFP;
			XhNPBETpx48.Children.Add(iWlPBoJq16e);
			bool uQmPBaEBSnH = false;
			Point f2iPBKQBvll = default;
			XhNPBETpx48.MouseDown += (object sender, MouseButtonEventArgs e) =>
			{
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				if (e.ChangedButton != MouseButton.Left)
				{
					if (e.ChangedButton == MouseButton.Right)
					{
						OUtPBk7rgWL.Close();
					}
				}
				else
				{
					uQmPBaEBSnH = true;
					f2iPBKQBvll = e.GetPosition(XhNPBETpx48);
					Mx3PB4NqSB2.Visibility = Visibility.Visible;
					iWlPBoJq16e.Visibility = Visibility.Visible;
					Canvas.SetLeft(Mx3PB4NqSB2, f2iPBKQBvll.X);
					Canvas.SetTop(Mx3PB4NqSB2, f2iPBKQBvll.Y);
					Mx3PB4NqSB2.Width = 0.0;
					Mx3PB4NqSB2.Height = 0.0;
				}
			};
			XhNPBETpx48.MouseMove += (object sender, System.Windows.Input.MouseEventArgs e) =>
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				if (uQmPBaEBSnH)
				{
					Point position = e.GetPosition(XhNPBETpx48);
					double length = Math.Min(f2iPBKQBvll.X, position.X);
					double num = Math.Min(f2iPBKQBvll.Y, position.Y);
					double num2 = Math.Abs(position.X - f2iPBKQBvll.X);
					double num3 = Math.Abs(position.Y - f2iPBKQBvll.Y);
					Canvas.SetLeft(Mx3PB4NqSB2, length);
					Canvas.SetTop(Mx3PB4NqSB2, num);
					Mx3PB4NqSB2.Width = num2;
					Mx3PB4NqSB2.Height = num3;
					iIZPBAsMeFP.Text = $"{(int)num2} × {(int)num3} px";
					Canvas.SetLeft(iWlPBoJq16e, length);
					Canvas.SetTop(iWlPBoJq16e, Math.Max(0.0, num - 24.0));
				}
			};
			XhNPBETpx48.MouseUp += (object sender, MouseButtonEventArgs e) =>
			{
				//IL_0147: Unknown result type (might be due to invalid IL or missing references)
				//IL_014c: Unknown result type (might be due to invalid IL or missing references)
				if (uQmPBaEBSnH)
				{
					uQmPBaEBSnH = false;
					Point position = e.GetPosition(XhNPBETpx48);
					double num = Math.Min(f2iPBKQBvll.X, position.X);
					double num2 = Math.Min(f2iPBKQBvll.Y, position.Y);
					double num3 = Math.Abs(position.X - f2iPBKQBvll.X);
					double num4 = Math.Abs(position.Y - f2iPBKQBvll.Y);
					if (!(num3 <= 10.0) && num4 > 10.0)
					{
						try
						{
							int num5 = Math.Max(0, (int)num);
							int num6 = Math.Max(0, (int)num2);
							int num7 = Math.Min(eCePBFBDJ5j.Width - num5, (int)num3);
							int num8 = Math.Min(eCePBFBDJ5j.Height - num6, (int)num4);
							if (num7 > 0 && num8 > 0)
							{
								System.Drawing.Rectangle rect = new System.Drawing.Rectangle(num5, num6, num7, num8);
								using Bitmap bitmap = eCePBFBDJ5j.Clone(rect, eCePBFBDJ5j.PixelFormat);
								using MemoryStream memoryStream2 = new MemoryStream();
								bitmap.Save(memoryStream2, ImageFormat.Png);
								byte[] array = memoryStream2.ToArray();
								VbvPBYWyXta = Convert.ToBase64String(array);
								try
								{
									using MemoryStream streamSource = new MemoryStream(array);
									BitmapImage bitmapImage2 = new BitmapImage();
									bitmapImage2.BeginInit();
									bitmapImage2.CacheOption = BitmapCacheOption.OnLoad;
									bitmapImage2.StreamSource = streamSource;
									bitmapImage2.EndInit();
									((Freezable)bitmapImage2).Freeze();
									System.Windows.Clipboard.SetImage(bitmapImage2);
								}
								catch
								{
								}
							}
						}
						catch
						{
						}
					}
					OUtPBk7rgWL.Close();
				}
			};
			OUtPBk7rgWL.KeyDown += (object sender, System.Windows.Input.KeyEventArgs e) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Invalid comparison between Unknown and I4
				if ((int)e.Key == 13)
				{
					OUtPBk7rgWL.Close();
				}
			};
			OUtPBk7rgWL.Content = XhNPBETpx48;
			OUtPBk7rgWL.ShowDialog();
			eCePBFBDJ5j.Dispose();
			return VbvPBYWyXta;
		}
		catch
		{
			return null;
		}
	}

	internal static bool eC3LvVw1QXx9axYejlCA()
	{
		return XRNS3Vw1w6iFeFbSD0P3 == null;
	}
}

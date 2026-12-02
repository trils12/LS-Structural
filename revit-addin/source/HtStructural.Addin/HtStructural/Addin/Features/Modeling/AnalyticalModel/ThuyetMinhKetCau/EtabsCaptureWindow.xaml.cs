using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public partial class EtabsCaptureWindow : Window, IComponentConnector
{
	private delegate bool t09QmRvakHyZtqk139o5(nint hWnd, nint lParam);

	private readonly EtabsCaptureViewModel ddGm62VjjAw;

	private readonly string TtQm6fiTY3g;

	private bool toum6ICO2GH;

	internal static object MqvnsY6veFixsbNvfpSL;

	[DllImport("user32.dll", EntryPoint = "GetDC")]
	private static extern nint k27m6P7CAZn(nint intptr_0);

	[DllImport("user32.dll", EntryPoint = "ReleaseDC")]
	private static extern int GRfm6RxDSm9(nint intptr_0, nint intptr_1);

	[DllImport("gdi32.dll", EntryPoint = "CreateCompatibleDC")]
	private static extern nint zSDm6JtCowF(nint intptr_0);

	[DllImport("gdi32.dll", EntryPoint = "CreateCompatibleBitmap")]
	private static extern nint nKCm6DW0IGb(nint intptr_0, int int_0, int int_1);

	[DllImport("gdi32.dll", EntryPoint = "SelectObject")]
	private static extern nint gDnm6bZbVmM(nint intptr_0, nint intptr_1);

	[DllImport("gdi32.dll", EntryPoint = "BitBlt")]
	private static extern bool gG3m6vZJ4WH(nint intptr_0, int int_0, int int_1, int int_2, int int_3, nint intptr_1, int int_4, int int_5, int int_6);

	[DllImport("gdi32.dll", EntryPoint = "DeleteDC")]
	private static extern bool xlem6BynMfd(nint intptr_0);

	[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
	private static extern bool Pqdm6G7Kx1x(nint intptr_0);

	[DllImport("user32.dll", EntryPoint = "EnumChildWindows")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool JVOm6hWAuYD(nint intptr_0, t09QmRvakHyZtqk139o5 t09QmRvakHyZtqk139o5_0, nint intptr_1);

	[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowText")]
	private static extern int AQam6wcsEXj(nint intptr_0, StringBuilder stringBuilder_0, int int_0);

	[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowTextLength")]
	private static extern int q5km6QNxAFR(nint intptr_0);

	public EtabsCaptureWindow(EtabsCaptureViewModel etabsCaptureViewModel_1, string string_1)
	{
		InitializeComponent();
		ddGm62VjjAw = etabsCaptureViewModel_1;
		TtQm6fiTY3g = string_1;
		if (!Directory.Exists(TtQm6fiTY3g))
		{
			Directory.CreateDirectory(TtQm6fiTY3g);
		}
	}

	private void jcUm66NH2YS(object sender, MouseButtonEventArgs e)
	{
		if (e.ButtonState == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}

	private void Oxtm6rVl0MI(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void gp9m6XUBeCH(object sender, RoutedEventArgs e)
	{
		try
		{
			Process[] processesByName = Process.GetProcessesByName("ETABS");
			if (processesByName.Length != 0)
			{
				nint mainWindowHandle = processesByName[0].MainWindowHandle;
				List<string> k49vaYrcd7A = new List<string>();
				JVOm6hWAuYD(mainWindowHandle, (nint hwnd, nint lParam) =>
				{
					int num = q5km6QNxAFR(hwnd);
					if (num > 0)
					{
						StringBuilder stringBuilder = new StringBuilder(num + 1);
						AQam6wcsEXj(hwnd, stringBuilder, stringBuilder.Capacity);
						string text = stringBuilder.ToString();
						if (text.Length > 8 && (text.Contains("View") || text.Contains("Diagram") || text.Contains("-") || text.Contains("=")) && !text.Contains("ETABS") && !k49vaYrcd7A.Contains(text))
						{
							k49vaYrcd7A.Add(text);
						}
					}
					return true;
				}, IntPtr.Zero);
				if (k49vaYrcd7A.Count > 0)
				{
					ContextMenu contextMenu = new ContextMenu();
					foreach (string mNTvap8KSO2 in k49vaYrcd7A)
					{
						MenuItem menuItem = new MenuItem
						{
							Header = mNTvap8KSO2
						};
						menuItem.Click += (object obj, RoutedEventArgs e2) =>
						{
							ImageNameBox.Text = mNTvap8KSO2;
						};
						contextMenu.Items.Add(menuItem);
					}
					Button placementTarget = sender as Button;
					contextMenu.PlacementTarget = placementTarget;
					contextMenu.IsOpen = true;
				}
				else
				{
					MessageBox.Show("ETABS không sử dụng Standard Window cho View này (Hoặc đang tắt View). Anh đành gõ tay một xí vậy!", "Warning", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			}
			else
			{
				MessageBox.Show("Không tìm thấy Process ETABS đang chạy. Vui lòng bật ETABS.", "Báo lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi quét Handles: " + ex.Message);
		}
	}

	private async void qXBm60SXcXm(object sender, RoutedEventArgs e)
	{
		string imageName = ImageNameBox.Text.Trim();
		if (!string.IsNullOrEmpty(imageName))
		{
			try
			{
				Point screenPos = ((Visual)CaptureArea).PointToScreen(new Point(0.0, 0.0));
				PresentationSource presentationSource = PresentationSource.FromVisual(this);
				double num = 1.0;
				double num2 = 1.0;
				if (presentationSource != null && presentationSource.CompositionTarget != null)
				{
					Matrix transformToDevice = presentationSource.CompositionTarget.TransformToDevice;
					num = transformToDevice.M11;
					transformToDevice = presentationSource.CompositionTarget.TransformToDevice;
					num2 = transformToDevice.M22;
				}
				int XOhvKnDntQe = (int)(((FrameworkElement)CaptureArea).ActualWidth * num);
				int oVIvKsLhQbp = (int)(((FrameworkElement)CaptureArea).ActualHeight * num2);
				if (XOhvKnDntQe <= 0 || oVIvKsLhQbp <= 0)
				{
					return;
				}
				Visibility = Visibility.Hidden;
				await Task.Delay(200);
				string text = string.Join("_", imageName.Split(Path.GetInvalidFileNameChars()));
				string obXvKLjrcoy = Path.Combine(TtQm6fiTY3g, text + "_" + DateTime.Now.ToString("HHmmss") + ".png");
				int VFgvKHu5F0m = (int)screenPos.X;
				int bFWvKUFImg8 = (int)screenPos.Y;
				await Task.Run(() =>
				{
					nint num3 = k27m6P7CAZn(IntPtr.Zero);
					nint intptr_ = zSDm6JtCowF(num3);
					nint NNxvKiyHOme = nKCm6DW0IGb(num3, XOhvKnDntQe, oVIvKsLhQbp);
					nint intptr_2 = gDnm6bZbVmM(intptr_, NNxvKiyHOme);
					gG3m6vZJ4WH(intptr_, 0, 0, XOhvKnDntQe, oVIvKsLhQbp, num3, VFgvKHu5F0m, bFWvKUFImg8, 13369376);
					gDnm6bZbVmM(intptr_, intptr_2);
					xlem6BynMfd(intptr_);
					GRfm6RxDSm9(IntPtr.Zero, num3);
					((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
					{
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						BitmapSource source = Imaging.CreateBitmapSourceFromHBitmap(NNxvKiyHOme, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
						Pqdm6G7Kx1x(NNxvKiyHOme);
						using FileStream stream = new FileStream(obXvKLjrcoy, FileMode.Create);
						PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
						pngBitmapEncoder.Frames.Add(BitmapFrame.Create(source));
						pngBitmapEncoder.Save(stream);
					}));
				});
				Visibility = Visibility.Visible;
				ddGm62VjjAw.RTkmXX3AhTd(imageName, obXvKLjrcoy);
				ImageNameBox.Text = "";
				return;
			}
			catch (Exception ex)
			{
				Visibility = Visibility.Visible;
				MessageBox.Show("Lỗi chụp màn hình: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Vui lòng nhập tên hình ảnh (Ví dụ: Mặt Bằng Tầng 2).", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	internal static bool wAuGOU6vl7oddUshTUpP()
	{
		return MqvnsY6veFixsbNvfpSL == null;
	}
}

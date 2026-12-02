using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

public partial class McpServerWindow : BaseWindow, IComponentConnector
{
	private bool MY2LkYvX5et;

	private static object Bpp8EIwOO80yl0tf5w6P;

	public McpServerWindow()
	{
		InitializeComponent();
		DataContext = new McpServerViewModel();
		kQiLkESj1af();
		McpWebSocketServer.Instance.OnLogMessage += onGLkqD3hZ2;
		McpServerViewModel.YbfLANahvdm = (Action<string>)Delegate.Combine(McpServerViewModel.YbfLANahvdm, new Action<string>(XjSLkgfrfdx));
	}

	private void onGLkqD3hZ2(string string_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			((TextBoxBase)LogTextBox).AppendText(string_0 + "\n");
			((TextBoxBase)LogTextBox).ScrollToEnd();
		}));
	}

	private void XjSLkgfrfdx(string string_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			((TextBoxBase)TerminalLogTextBox).AppendText(string_0 + "\n");
			((TextBoxBase)TerminalLogTextBox).ScrollToEnd();
		}));
	}

	private void goqLkauiU4H(object sender, RoutedEventArgs e)
	{
		((TextBox)LogTextBox).Clear();
	}

	private void sbILkKwnuf4(object sender, RoutedEventArgs e)
	{
		((TextBox)TerminalLogTextBox).Clear();
	}

	private void kQiLkESj1af()
	{
		if (McpWebSocketServer.Instance.IsRunning)
		{
			StatusText.Text = "Đang chạy";
			StatusText.Foreground = (Brush)new BrushConverter().ConvertFromString("#4AF626");
			((Shape)StatusDot).Fill = (Brush)new BrushConverter().ConvertFromString("#4AF626");
			((UIElement)StartBtn).IsEnabled = false;
			((UIElement)StopBtn).IsEnabled = true;
		}
		else
		{
			StatusText.Text = "Đang dừng";
			StatusText.Foreground = (Brush)new BrushConverter().ConvertFromString("#FF4444");
			((Shape)StatusDot).Fill = (Brush)new BrushConverter().ConvertFromString("#FF4444");
			((UIElement)StartBtn).IsEnabled = true;
			((UIElement)StopBtn).IsEnabled = false;
		}
	}

	private void KF6Lk4ioMox(object sender, RoutedEventArgs e)
	{
		try
		{
			McpWebSocketServer.Instance.Start();
			kQiLkESj1af();
			onGLkqD3hZ2($"[Server] Server da khoi dong tai ws://127.0.0.1:{McpWebSocketServer.Instance.RunningPort}");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi khi khoi dong Server.\n\nChi tiet: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void ClgLkohWVue(object sender, RoutedEventArgs e)
	{
		try
		{
			McpWebSocketServer.Instance.BR6LKPK0D6m();
			kQiLkESj1af();
			onGLkqD3hZ2("[Server] Server da ngat ket noi.");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi khi dung Server: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private async void TfkLkkYWE7d(object sender, RoutedEventArgs e)
	{
		onGLkqD3hZ2("[Test] Đang kiểm tra kết nối tới cổng 127.0.0.1:7777...");
		try
		{
			using TcpClient client = new TcpClient();
			IAsyncResult xNjPh6mMPys = client.BeginConnect("127.0.0.1", 7777, null, null);
			if (await Task.Run(() => xNjPh6mMPys.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(2.0))))
			{
				client.EndConnect(xNjPh6mMPys);
				onGLkqD3hZ2("[Test] ✅ KẾT QUẢ: Cổng 7777 đang MỞ và sẵn sàng nhận lệnh từ AI.");
				MessageBox.Show("Kết nối thành công!\n\nCổng 7777 đang mở và sẵn sàng phục vụ AI.", "Kiểm tra kết nối", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				onGLkqD3hZ2("[Test] ❌ LỖI: Không thể kết nối. Cổng 7777 đang ĐÓNG hoặc bị chặn.");
				MessageBox.Show("Không thể kết nối!\n\nCổng 7777 có thể đang bị chặn bởi Firewall, hoặc Server chưa được bật.", "Kiểm tra kết nối", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			onGLkqD3hZ2("[Test] ❌ LỖI: " + ex.Message);
			MessageBox.Show("Kiểm tra thất bại với lỗi:\n" + ex.Message, "Lỗi kết nối", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void gLWLkARiaYl(object sender, RoutedEventArgs e)
	{
		try
		{
			Clipboard.SetText(McpWebSocketServer.evSLKb9OLag(McpWebSocketServer.Instance.RunningPort));
			onGLkqD3hZ2("[MCP] Da copy Prompt mau Revit BIM vao Clipboard.");
			MessageBox.Show("Da copy Prompt mau Revit BIM vao Clipboard!\n\nBan co the dan vao AI de dung hinh BIM truc tiep trong Revit.", "Copy Prompt BIM", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			onGLkqD3hZ2("[MCP] Khong the copy vao Clipboard: " + ex.Message);
			MessageBox.Show("Khong the copy vao Clipboard:\n" + ex.Message, "Loi Clipboard", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void plqLkFI1BJk(object sender, RoutedEventArgs e)
	{
		try
		{
			Clipboard.SetText(McpWebSocketServer.uRALKvRe5L7(McpWebSocketServer.Instance.RunningPort));
			onGLkqD3hZ2("[MCP] Da copy Prompt mau FEM 3D vao Clipboard.");
			MessageBox.Show("Da copy Prompt mau FEM 3D (HT-Analysis) vao Clipboard!\n\nBan co the dan vao AI de dung mo hinh so do tinh FEM 3D truc tiep tren cong 7777.", "Copy Prompt FEM 3D", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			onGLkqD3hZ2("[MCP] Khong the copy vao Clipboard: " + ex.Message);
			MessageBox.Show("Khong the copy vao Clipboard:\n" + ex.Message, "Loi Clipboard", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		McpWebSocketServer.Instance.OnLogMessage -= onGLkqD3hZ2;
		McpServerViewModel.YbfLANahvdm = (Action<string>)Delegate.Remove(McpServerViewModel.YbfLANahvdm, new Action<string>(XjSLkgfrfdx));
		base.OnClosed(e);
	}


	internal static bool qNsg0FwOqMt6eVTPYAjB()
	{
		return Bpp8EIwOO80yl0tf5w6P == null;
	}
}

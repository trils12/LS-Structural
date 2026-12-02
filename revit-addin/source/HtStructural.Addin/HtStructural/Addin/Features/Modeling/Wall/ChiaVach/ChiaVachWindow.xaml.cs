using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.Wall.ChiaVach;

public partial class ChiaVachWindow : BaseWindow, IComponentConnector
{
	private ChiaVachViewModel NmOlhAHUjTu;

	private bool E92lhFF2iUL;

	internal static object KuRejuQQwMQoAYQevgES;

	public ChiaVachWindow(ChiaVachViewModel chiaVachViewModel_1)
	{
		InitializeComponent();
		NmOlhAHUjTu = chiaVachViewModel_1;
		DataContext = NmOlhAHUjTu;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			SelectionPromptBanner.Show("HƯỚNG DẪN CHIA VÁCH KẾT CẤU", "Bước 1: Cấu hình vị trí chia vách bên dưới | Bước 2: Nhấn Thực hiện để chuyển sang quét chọn vách", "Nhấn Đóng để hủy bỏ");
		};
		Closed += (object? sender, EventArgs e) =>
		{
			SelectionPromptBanner.kgo9bEPQU1();
		};
	}

	private void NEplho0op07(object sender, RoutedEventArgs e)
	{
		if (!NmOlhAHUjTu.HasAnyOptionSelected)
		{
			NmOlhAHUjTu.StatusMessage = "Vui long chon it nhat 1 tuy chon chia!";
			return;
		}
		NmOlhAHUjTu.IsConfirmed = true;
		DialogResult = true;
		Close();
	}

	private void XWplhki4GHs(object sender, RoutedEventArgs e)
	{
		NmOlhAHUjTu.IsConfirmed = false;
		DialogResult = false;
		Close();
	}


	internal static bool KCXGFRQQQkSRlChlmUs2()
	{
		return KuRejuQQwMQoAYQevgES == null;
	}
}

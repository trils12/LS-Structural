using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Numbering.RanhDat;

public partial class RanhDatWindow : BaseWindow, IComponentConnector
{
	private bool elUUGFlTC36;

	private static object bHf2nPwvUpCw7MEx4Kea;

	public RanhDatWindow(RanhDatViewModel ranhDatViewModel_0)
	{
		RanhDatWindow o2nPnHBY5Zq = this;
		InitializeComponent();
		DataContext = ranhDatViewModel_0;
		if (ranhDatViewModel_0.CloseAction == null)
		{
			ranhDatViewModel_0.CloseAction = () =>
			{
				try
				{
					o2nPnHBY5Zq.DialogResult = ranhDatViewModel_0.DialogResult;
				}
				catch
				{
				}
				o2nPnHBY5Zq.Close();
			};
		}
		if (ranhDatViewModel_0.ShowHideWindowAction == null)
		{
			ranhDatViewModel_0.ShowHideWindowAction = (bool show) =>
			{
				if (!show)
				{
					o2nPnHBY5Zq.WindowState = WindowState.Minimized;
				}
				else
				{
					o2nPnHBY5Zq.WindowState = WindowState.Normal;
					o2nPnHBY5Zq.Activate();
				}
			};
		}
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			SelectionPromptBanner.Show("HƯỚNG DẪN VẼ RANH ĐẤT", "Bước 1: Copy bảng tọa độ Excel | Bước 2: Chọn bảng bên phải và nhấn Ctrl+V | Bước 3: Chọn gốc và nhấn Thực thi vẽ", "Nhấn Đóng hoặc Hủy bỏ để kết thúc lệnh");
		};
		Closed += (object? sender, EventArgs e) =>
		{
			SelectionPromptBanner.kgo9bEPQU1();
		};
	}

	private void lXAUGAH72Q0(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		if ((int)e.Key == 65 && (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2 && DataContext is RanhDatViewModel w4gKrHUBov8srIY1qgk7)
		{
			w4gKrHUBov8srIY1qgk7.PasteFromExcelCommand.Execute(null);
			e.Handled = true;
		}
	}


	internal static bool tVbSd7wvLBqJWNKi3H7x()
	{
		return bHf2nPwvUpCw7MEx4Kea == null;
	}
}

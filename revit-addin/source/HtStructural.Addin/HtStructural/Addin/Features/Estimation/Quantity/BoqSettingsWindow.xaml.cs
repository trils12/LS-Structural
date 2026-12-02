using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public partial class BoqSettingsWindow : BaseWindow, IComponentConnector
{
	private BoqSettings ffKhUBq9db;

	private bool CsghLEeAy3;

	private static object T3qcxBhu9J7BUloEETHc;

	public BoqSettings Settings => ffKhUBq9db;

	public BoqSettingsWindow()
	{
		InitializeComponent();
		F7IGtXVtPm();
	}

	public BoqSettingsWindow(BoqSettings boqSettings_1)
	{
		InitializeComponent();
		ffKhUBq9db = boqSettings_1;
		tWbGzT9Ote();
	}

	private void F7IGtXVtPm()
	{
		ffKhUBq9db = BoqSettings.Load();
		tWbGzT9Ote();
	}

	private void tWbGzT9Ote()
	{
		((TextBox)maCongTacTextBox).Text = ffKhUBq9db.MaCongTacParameter;
		((TextBox)tenCongTacTextBox).Text = ffKhUBq9db.TenCongTacParameter;
		hangMucTextBox.Text = ffKhUBq9db.HangMucParameter;
		((TextBox)markTextBox).Text = ffKhUBq9db.MarkParameter;
		widthTextBox.Text = ffKhUBq9db.WidthParameter;
		heightTextBox.Text = ffKhUBq9db.HeightParameter;
	}

	private void E8DhV501Sv()
	{
		BoqSettings boqSettings = ffKhUBq9db;
		string text = ((TextBox)maCongTacTextBox).Text;
		object obj;
		if (text == null)
		{
			obj = null;
		}
		else
		{
			obj = text.Trim();
			if (obj != null)
			{
				goto IL_0020;
			}
		}
		obj = "Ma_Cong_Tac";
		goto IL_0020;
		IL_0095:
		BoqSettings boqSettings2;
		object obj2;
		boqSettings2.MarkParameter = (string)obj2;
		BoqSettings boqSettings3 = ffKhUBq9db;
		string text2 = widthTextBox.Text;
		object obj3;
		if (text2 != null)
		{
			obj3 = text2.Trim();
			if (obj3 != null)
			{
				goto IL_00bd;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "b";
		goto IL_00bd;
		IL_0045:
		BoqSettings boqSettings4;
		object obj4;
		boqSettings4.TenCongTacParameter = (string)obj4;
		BoqSettings boqSettings5 = ffKhUBq9db;
		string text3 = hangMucTextBox.Text;
		object obj5;
		if (text3 != null)
		{
			obj5 = text3.Trim();
			if (obj5 != null)
			{
				goto IL_0070;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "Hang_Muc";
		goto IL_0070;
		IL_0124:
		BoqSettings boqSettings6;
		object obj6;
		boqSettings6.HeightParameter = (string)obj6;
		return;
		IL_0020:
		boqSettings.MaCongTacParameter = (string)obj;
		boqSettings4 = ffKhUBq9db;
		string text4 = ((TextBox)tenCongTacTextBox).Text;
		if (text4 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = text4.Trim();
			if (obj4 != null)
			{
				goto IL_0045;
			}
		}
		obj4 = "Ten_Cong_Tac";
		goto IL_0045;
		IL_0070:
		boqSettings5.HangMucParameter = (string)obj5;
		boqSettings2 = ffKhUBq9db;
		string text5 = ((TextBox)markTextBox).Text;
		if (text5 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = text5.Trim();
			if (obj2 != null)
			{
				goto IL_0095;
			}
		}
		obj2 = "Mark";
		goto IL_0095;
		IL_00bd:
		boqSettings3.WidthParameter = (string)obj3;
		boqSettings6 = ffKhUBq9db;
		string text6 = heightTextBox.Text;
		if (text6 == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = text6.Trim();
			if (obj6 != null)
			{
				goto IL_0124;
			}
		}
		obj6 = "h";
		goto IL_0124;
	}

	private void RAJhn4YHhx(object sender, RoutedEventArgs e)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(((TextBox)maCongTacTextBox).Text))
			{
				MessageBox.Show(Strings.Common_Msg_ParamWorkCodeEmpty, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				((UIElement)maCongTacTextBox).Focus();
			}
			else if (!string.IsNullOrWhiteSpace(((TextBox)tenCongTacTextBox).Text))
			{
				if (string.IsNullOrWhiteSpace(((TextBox)markTextBox).Text))
				{
					MessageBox.Show(Strings.Common_Msg_ParamMarkEmpty, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					((UIElement)markTextBox).Focus();
					return;
				}
				E8DhV501Sv();
				ffKhUBq9db.Save();
				DialogResult = true;
				Close();
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_ParamWorkNameEmpty, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				((UIElement)tenCongTacTextBox).Focus();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void alchswOiTr(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void PVahHUCUmI(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show("Bạn có chắc muốn khôi phục về giá trị mặc định?\n\nCác cài đặt hiện tại sẽ bị mất.", Strings.Common_Dialog_Confirm, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			ffKhUBq9db.ResetToDefault();
			F7IGtXVtPm();
		}
	}


	internal static bool NVVm5ehuxWrRVoLGNMh9()
	{
		return T3qcxBhu9J7BUloEETHc == null;
	}
}
